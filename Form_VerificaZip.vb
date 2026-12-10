Imports System.Data
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks

Public Class Form_VerificaZip
    Inherits Form

    Private ReadOnly Dati As DataTable
    Private ReadOnly Archivio As String
    Private ReadOnly Miniature As String
    Private ReadOnly StopVerifica As New CancellationTokenSource()
    Private ReadOnly Stato As New Label()
    Private ReadOnly Barra As New ProgressBar()
    Private ReadOnly Risultati As New DataGridView()
    Private ReadOnly BtnChiudi As New Button()
    Private Attivo As Boolean = True
    Public Event ApriCartella(ID As Long)

    Public Sub New(Tabella As DataTable)
        Dati = Tabella.Copy()
        Archivio = Gbl_PathArchivio
        Miniature = Gbl_PathMiniature
        Text = "Verifica globale ZIP"
        ClientSize = New Size(900, 550)
        StartPosition = FormStartPosition.CenterParent
        MinimumSize = New Size(650, 400)
        Stato.SetBounds(12, 12, 876, 42)
        Stato.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Barra.SetBounds(12, 58, 876, 20)
        Barra.Anchor = Stato.Anchor
        Barra.Maximum = Math.Max(1, Dati.Rows.Count)
        Risultati.SetBounds(12, 88, 876, 410)
        Risultati.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Risultati.ReadOnly = True
        Risultati.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        AddHandler Risultati.CellClick, AddressOf SelezionaCartella
        Risultati.AllowUserToAddRows = False
        Risultati.AllowUserToDeleteRows = False
        Risultati.RowHeadersVisible = False
        Risultati.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Risultati.Columns.Add("ZIP", "ID_ZIP")
        Risultati.Columns.Add("Folder", "Cartella")
        Risultati.Columns.Add("Esito", "Anomalia")
        Risultati.Columns(0).FillWeight = 15
        Risultati.Columns(1).FillWeight = 55
        Risultati.Columns(2).FillWeight = 30
        BtnChiudi.SetBounds(768, 508, 120, 32)
        BtnChiudi.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        BtnChiudi.Text = "Interrompi"
        Controls.AddRange(New Control() {Stato, Barra, Risultati, BtnChiudi})
        AddHandler BtnChiudi.Click, AddressOf Chiudi
    End Sub

    Private Sub SelezionaCartella(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim ID = Risultati.Rows(e.RowIndex).Tag
        If ID IsNot Nothing Then RaiseEvent ApriCartella(Convert.ToInt64(ID))
    End Sub

    Public Sub AggiornaCartella(ID As Long, IDZip As String, Esito As Integer)
        For Each R As DataGridViewRow In Risultati.Rows
            If R.Tag Is Nothing OrElse Convert.ToInt64(R.Tag) <> ID Then Continue For
            R.Cells(0).Value = IDZip
            If Esito = 0 Then
                R.Cells(2).Value = "Risolto"
                R.DefaultCellStyle.ForeColor = Color.ForestGreen
            Else
                R.Cells(2).Value = If(Esito = 1, "Contenuto diverso o non verificabile", "ZIP mancante")
            End If
        Next
    End Sub

    Private Sub Chiudi(sender As Object, e As EventArgs)
        If Attivo Then
            StopVerifica.Cancel()
            BtnChiudi.Enabled = False
        Else
            Close()
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If Attivo Then
            e.Cancel = True
            StopVerifica.Cancel()
        End If
        MyBase.OnFormClosing(e)
    End Sub

    Private Class Avanzamento
        Public ID As Nullable(Of Long)
        Public Numero As Integer
        Public IDZip As String
        Public Folder As String
        Public Anomalia As String
    End Class

    Private Async Sub Avvia(sender As Object, e As EventArgs) Handles MyBase.Shown
        Stato.Text = "Verifica in corso..."
        Dim P As New Progress(Of Avanzamento)(Sub(A)
            Barra.Value = Math.Min(Barra.Maximum, A.Numero)
            If A.Anomalia <> "" Then
                Dim Indice As Integer = Risultati.Rows.Add(A.IDZip, A.Folder, A.Anomalia)
                Risultati.Rows(Indice).Tag = If(A.ID.HasValue, CObj(A.ID.Value), Nothing)
            End If
        End Sub)
        Try
            Stato.Text = Await Task.Run(Function() Verifica(P, StopVerifica.Token))
        Catch ex As OperationCanceledException
            Stato.Text = "Verifica interrotta. Risultati parziali."
        Catch ex As Exception
            Stato.Text = "Verifica incompleta: " & ex.Message
        Finally
            Attivo = False
            BtnChiudi.Text = "Chiudi"
            BtnChiudi.Enabled = True
        End Try
    End Sub

    Private Function Verifica(P As IProgress(Of Avanzamento), Token As CancellationToken) As String
        If Not Directory.Exists(Archivio) Then Throw New DirectoryNotFoundException(Archivio)
        If Not Directory.Exists(Miniature) Then Throw New DirectoryNotFoundException(Miniature)
        Dim Associati As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim Numero As Integer = 0, Corretti As Integer = 0, Mancanti As Integer = 0
        Dim NonAssociati As Integer = 0, Differenti As Integer = 0, Orfani As Integer = 0
        For Each R As DataRow In Dati.Rows
            Token.ThrowIfCancellationRequested()
            Numero += 1
            Dim A As New Avanzamento With {.ID = Convert.ToInt64(R("ID")), .Numero = Numero, .Folder = R("FOLDER").ToString(), .IDZip = "", .Anomalia = ""}
            If R.IsNull("ID_ZIP") Then
                NonAssociati += 1
                A.Anomalia = "ZIP non associato"
            Else
                A.IDZip = Convert.ToInt64(R("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture)
                Dim Nome As String = A.IDZip & ".zip"
                Associati.Add(Nome)
                Select Case Form1.VerificaContenutoZip(Path.Combine(Miniature, Nome), Path.Combine(Archivio, A.Folder))
                    Case 0
                        Corretti += 1
                    Case 1
                        Differenti += 1
                        A.Anomalia = "Contenuto diverso o non verificabile"
                    Case Else
                        Mancanti += 1
                        A.Anomalia = "ZIP mancante"
                End Select
            End If
            P.Report(A)
        Next
        For Each Nome As String In Directory.EnumerateFiles(Miniature, "*.zip")
            Token.ThrowIfCancellationRequested()
            If Not Associati.Contains(Path.GetFileName(Nome)) Then
                Orfani += 1
                P.Report(New Avanzamento With {.Numero = Numero, .IDZip = Path.GetFileNameWithoutExtension(Nome), .Folder = "", .Anomalia = "ZIP senza record"})
            End If
        Next
        Return $"Cartelle: {Numero} - OK: {Corretti} - Mancanti: {Mancanti} - Non associati: {NonAssociati} - Differenti: {Differenti} - ZIP senza record: {Orfani}"
    End Function
End Class
