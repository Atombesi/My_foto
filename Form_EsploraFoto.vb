Imports System.IO
Imports System.Threading.Tasks

Public Class Form_EsploraFoto
    Private ReadOnly Cartelle As New List(Of (Percorso As String, Titolo As String))
    Private ReadOnly Foto As New List(Of (File As String, Titolo As String, Prima As Boolean))
    Private ReadOnly Cache As New Dictionary(Of Integer, Bitmap)
    Private ReadOnly Fallite As New HashSet(Of Integer)
    Private ReadOnly Vuota As New Bitmap(1, 1)
    Private InCaricamento As Boolean
    Private Chiusura As Boolean
    Private Versione As Integer
    Private AnteprimaAttiva As Boolean
    Private Viewer As Form_Viewer
    Private ReadOnly MenuFoto As New ContextMenuStrip()
    Private FileMenu As String = ""
    Private FileAnteprima As String = ""

    Public Sub New()
        InitializeComponent()
        MenuFoto.Items.Add("Mostra in Esplora file", Nothing, Sub() Form1.MostraFileInExplorer(FileMenu))
        AddHandler Me.Disposed, Sub() MenuFoto.Dispose()
    End Sub

    Public Sub Prepara(Percorsi As String(), Titoli As String(), Ricerca As String)
        For I As Integer = 0 To Percorsi.Length - 1
            Cartelle.Add((Percorsi(I), Titoli(I)))
        Next
        LblRicerca.Text = Ricerca
    End Sub

    Private Async Sub Avvio(sender As Object, e As EventArgs) Handles MyBase.Shown
        LblStato.Text = "Lettura cartelle..."
        Dim Errori As Integer = 0
        Dim Risultati = Await Task.Run(Function()
                                          Dim Elenco As New List(Of (File As String, Titolo As String, Prima As Boolean))
                                          For Each C In Cartelle
                                              Try
                                                  Dim Prima As Boolean = True
                                                  For Each F As String In Form1.ElencoFotoOriginali(C.Percorso)
                                                      Elenco.Add((F, C.Titolo, Prima))
                                                      Prima = False
                                                  Next
                                              Catch ex As IOException
                                                  Errori += 1
                                              Catch ex As UnauthorizedAccessException
                                                  Errori += 1
                                              End Try
                                          Next
                                          Return Elenco
                                      End Function)
        If Chiusura Then Return
        Foto.AddRange(Risultati)
        LblStato.Text = Cartelle.Count & " cartelle - " & Foto.Count & " foto - " & Errori & " cartelle non leggibili"
        Griglia.RowCount = (Foto.Count + 1) \ 2
        If Foto.Count > 0 Then Griglia.CurrentCell = Griglia.Rows(0).Cells(0)
        TimerMiniature.Start()
    End Sub

    Private Sub ValoreCella(sender As Object, e As DataGridViewCellValueEventArgs) Handles Griglia.CellValueNeeded
        Dim I As Integer = e.RowIndex * 2 + e.ColumnIndex
        Dim Img As Bitmap = Nothing
        If I >= 0 AndAlso I < Foto.Count AndAlso Cache.TryGetValue(I, Img) Then
            e.Value = Img
        Else
            e.Value = Vuota
        End If
    End Sub

    Private Async Sub CaricaVisibili(sender As Object, e As EventArgs) Handles TimerMiniature.Tick
        If Chiusura OrElse InCaricamento OrElse Foto.Count = 0 Then Return
        Dim Primo As Integer = Griglia.FirstDisplayedScrollingRowIndex
        If Primo < 0 Then Return
        Dim Ultimo As Integer = Math.Min(Foto.Count - 1, (Primo + Griglia.DisplayedRowCount(True) + 2) * 2 - 1)
        Primo *= 2
        For Each I As Integer In Cache.Keys.ToArray()
            If I < Primo - 20 OrElse I > Ultimo + 20 Then
                Cache(I).Dispose()
                Cache.Remove(I)
            End If
        Next
        For I As Integer = Primo To Ultimo
            If Cache.ContainsKey(I) OrElse Fallite.Contains(I) Then Continue For
            InCaricamento = True
            Dim Nome As String = Foto(I).File
            Dim Img As Bitmap = Await Task.Run(Function() CaricaBitmap(Nome, 150))
            InCaricamento = False
            If Chiusura Then
                If Img IsNot Nothing Then Img.Dispose()
                Return
            End If
            If Img Is Nothing Then
                Fallite.Add(I)
            Else
                Cache.Add(I, Img)
            End If
            Griglia.InvalidateCell(I Mod 2, I \ 2)
            Exit For
        Next
    End Sub

    Private Sub Selezione(sender As Object, e As EventArgs) Handles Griglia.CurrentCellChanged
        Versione += 1
        TimerAnteprima.Stop()
        TimerAnteprima.Start()
    End Sub

    Private Async Sub CaricaAnteprima(sender As Object, e As EventArgs) Handles TimerAnteprima.Tick
        If Chiusura OrElse AnteprimaAttiva Then Return
        TimerAnteprima.Stop()
        If Griglia.CurrentCell Is Nothing Then Return
        Dim I As Integer = Griglia.CurrentCell.RowIndex * 2 + Griglia.CurrentCell.ColumnIndex
        If I < 0 OrElse I >= Foto.Count Then
            Dim Precedente As Image = PicFoto.Image
            PicFoto.Image = Nothing
            FileAnteprima = ""
            If Precedente IsNot Nothing Then Precedente.Dispose()
            LblFoto.Text = ""
            Return
        End If
        Dim V As Integer = Versione
        Dim F = Foto(I)
        Dim Limite As Integer = Math.Max(1, Math.Max(PicFoto.Width, PicFoto.Height))
        AnteprimaAttiva = True
        Dim Img As Bitmap = Await Task.Run(Function() CaricaBitmap(F.File, Limite))
        AnteprimaAttiva = False
        If Chiusura OrElse V <> Versione Then
            If Img IsNot Nothing Then Img.Dispose()
            Return
        End If
        Dim Vecchia As Image = PicFoto.Image
        PicFoto.Image = Img
        FileAnteprima = F.File
        If Vecchia IsNot Nothing Then Vecchia.Dispose()
        LblFoto.Text = (I + 1) & " / " & Foto.Count & " - " & F.Titolo & " - " & Path.GetFileName(F.File)
        If Img Is Nothing Then LblFoto.Text &= " - Immagine non leggibile"
    End Sub

    Private Shared Function CaricaBitmap(Nome As String, Limite As Integer) As Bitmap
        Try
            Using Flusso As New FileStream(Nome, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
                    Form1.CorreggiOrientamento(Originale)
                    Dim Scala As Double = Math.Min(1.0, Limite / CDbl(Math.Max(Originale.Width, Originale.Height)))
                    Return New Bitmap(Originale, Math.Max(1, CInt(Originale.Width * Scala)), Math.Max(1, CInt(Originale.Height * Scala)))
                End Using
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Sub MenuGriglia(sender As Object, e As DataGridViewCellMouseEventArgs) Handles Griglia.CellMouseClick
        If e.Button <> MouseButtons.Right OrElse e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim I As Integer = e.RowIndex * 2 + e.ColumnIndex
        If I >= Foto.Count Then Return
        FileMenu = Foto(I).File
        MenuFoto.Show(Cursor.Position)
    End Sub

    Private Sub MenuAnteprima(sender As Object, e As MouseEventArgs) Handles PicFoto.MouseUp
        If e.Button <> MouseButtons.Right OrElse FileAnteprima = "" Then Return
        FileMenu = FileAnteprima
        MenuFoto.Show(Cursor.Position)
    End Sub

    Private Sub ApriViewer(sender As Object, e As EventArgs) Handles PicFoto.DoubleClick
        If Griglia.CurrentCell Is Nothing OrElse Foto.Count = 0 Then Return
        Dim I As Integer = Griglia.CurrentCell.RowIndex * 2 + Griglia.CurrentCell.ColumnIndex
        If I >= Foto.Count Then Return
        If Viewer Is Nothing OrElse Viewer.IsDisposed Then Viewer = New Form_Viewer()
        Viewer.Apri(Foto.Select(Function(F) F.File).ToArray(), Foto(I).File)
        If Not Viewer.Visible Then Viewer.Show(Me)
        Viewer.Activate()
    End Sub

    Private Sub Ridimensiona(sender As Object, e As EventArgs) Handles PicFoto.SizeChanged
        If Not IsHandleCreated OrElse Chiusura Then Return
        Versione += 1
        TimerAnteprima.Stop()
        TimerAnteprima.Start()
    End Sub

    Private Sub Chiudi(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Chiusura = True
        TimerMiniature.Stop()
        TimerAnteprima.Stop()
        Griglia.RowCount = 0
        For Each Img As Bitmap In Cache.Values
            Img.Dispose()
        Next
        Cache.Clear()
        Vuota.Dispose()
        If PicFoto.Image IsNot Nothing Then
            PicFoto.Image.Dispose()
            PicFoto.Image = Nothing
        End If
    End Sub
End Class
