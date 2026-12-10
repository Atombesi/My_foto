Imports System.Data
Imports System.IO
Imports System.Threading.Tasks

Public Class Form_AllineaDatabase
    Inherits Form

    Private ReadOnly Tutto As New RadioButton With {.Text = "Intero archivio"}
    Private ReadOnly Singolo As New RadioButton With {.Text = "Singolo anno", .Checked = True}
    Private ReadOnly Anno As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList}
    Private ReadOnly SoloCell As New CheckBox With {.Text = "Solo ramo CELL"}
    Private ReadOnly Analizza As New Button With {.Text = "Analizza archivio"}
    Private ReadOnly Stato As New Label()
    Private ReadOnly Griglia As New DataGridView()
    Private ReadOnly Chiudi As New Button With {.Text = "Chiudi"}
    Private ReadOnly Archivio As String
    Private Occupato As Boolean

    Public Sub New(AnnoIniziale As Integer)
        Archivio = Gbl_PathArchivio
        Text = "Allineamento database - anteprima"
        ClientSize = New Size(1000, 620)
        StartPosition = FormStartPosition.CenterParent
        MinimumSize = New Size(800, 450)
        Tutto.SetBounds(12, 12, 150, 28)
        Singolo.SetBounds(170, 12, 125, 28)
        Anno.SetBounds(300, 12, 90, 28)
        SoloCell.SetBounds(405, 12, 160, 28)
        Analizza.SetBounds(580, 10, 160, 32)
        Stato.SetBounds(12, 52, 976, 45)
        Stato.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Griglia.SetBounds(12, 105, 976, 455)
        Griglia.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Griglia.ReadOnly = True
        Griglia.AllowUserToAddRows = False
        Griglia.AllowUserToDeleteRows = False
        Griglia.RowHeadersVisible = False
        Griglia.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Griglia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Griglia.Columns.Add("Esito", "Situazione")
        Griglia.Columns.Add("Folder", "Cartella")
        Griglia.Columns.Add("Prima", "Foto DB")
        Griglia.Columns.Add("Dopo", "Foto disco")
        Griglia.Columns(0).FillWeight = 25
        Griglia.Columns(1).FillWeight = 55
        Griglia.Columns(2).FillWeight = 10
        Griglia.Columns(3).FillWeight = 10
        Chiudi.SetBounds(868, 575, 120, 32)
        Chiudi.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Controls.AddRange(New Control() {Tutto, Singolo, Anno, SoloCell, Analizza, Stato, Griglia, Chiudi})
        AddHandler Singolo.CheckedChanged, Sub() Anno.Enabled = Singolo.Checked
        AddHandler Analizza.Click, AddressOf Avvia
        AddHandler Chiudi.Click, Sub() Close()
        If Not Directory.Exists(Archivio) Then Throw New DirectoryNotFoundException(Archivio)
        Dim Anni As New SortedSet(Of Integer)(Comparer(Of Integer).Create(Function(A, B) B.CompareTo(A)))
        For Each Cartella As String In Directory.GetDirectories(Archivio)
            Dim A As Integer
            Dim Nome As String = Path.GetFileName(Cartella)
            If Nome.Length = 4 AndAlso Integer.TryParse(Nome, A) AndAlso A >= 1000 AndAlso A <= 9999 Then Anni.Add(A)
        Next
        For Each R As DataRow In CaricaCartelle().Rows
            Anni.Add(Convert.ToInt32(R("ANNO")))
        Next
        For Each A As Integer In Anni
            Anno.Items.Add(A)
        Next
        If Anno.Items.Contains(AnnoIniziale) Then
            Anno.SelectedItem = AnnoIniziale
        ElseIf Anno.Items.Count > 0 Then
            Anno.SelectedIndex = 0
        End If
        Stato.Text = "Anteprima in sola lettura. Nessuna modifica al database."
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If Occupato Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub

    Private Async Sub Avvia(sender As Object, e As EventArgs)
        If Occupato OrElse (Singolo.Checked AndAlso Anno.SelectedItem Is Nothing) Then Return
        Dim AnnoScelto As Integer = If(Singolo.Checked, Convert.ToInt32(Anno.SelectedItem), 0)
        Dim Cell As Boolean = SoloCell.Checked
        Occupato = True
        Analizza.Enabled = False
        Chiudi.Enabled = False
        Tutto.Enabled = False
        Singolo.Enabled = False
        Anno.Enabled = False
        SoloCell.Enabled = False
        Griglia.Rows.Clear()
        Stato.Text = "Analisi in corso..."
        Try
            Dim Esito As DataTable = Await Task.Run(Function() Confronta(AnnoScelto, Cell))
            Dim Contatori As New Dictionary(Of String, Integer)
            For Each R As DataRow In Esito.Rows
                Dim Tipo As String = R("Esito").ToString()
                If Not Contatori.ContainsKey(Tipo) Then Contatori.Add(Tipo, 0)
                Contatori(Tipo) += 1
                If Tipo = "Invariata" Then Continue For
                Dim I As Integer = Griglia.Rows.Add(Tipo, R("Folder"), R("Prima"), R("Dopo"))
                Select Case Tipo
                    Case "Nuova", "Ripristinata"
                        Griglia.Rows(I).DefaultCellStyle.ForeColor = Color.ForestGreen
                    Case "Non più presente"
                        Griglia.Rows(I).DefaultCellStyle.ForeColor = Color.Red
                    Case Else
                        Griglia.Rows(I).DefaultCellStyle.ForeColor = Color.DarkOrange
                End Select
            Next
            Dim Riepilogo As New List(Of String)
            For Each Tipo As String In {"Nuova", "Non più presente", "Modificata", "Ripristinata", "Invariata", "Già assente"}
                Dim N As Integer = 0
                Contatori.TryGetValue(Tipo, N)
                Riepilogo.Add(Tipo & ": " & N.ToString())
            Next
            Stato.Text = String.Join(" | ", Riepilogo) & Environment.NewLine & "Nessuna modifica applicata."
        Catch ex As Exception
            Griglia.Rows.Clear()
            Stato.Text = "Analisi non completata: " & ex.Message
        Finally
            Occupato = False
            Analizza.Enabled = True
            Chiudi.Enabled = True
            Tutto.Enabled = True
            Singolo.Enabled = True
            Anno.Enabled = Singolo.Checked
            SoloCell.Enabled = True
        End Try
    End Sub

    Private Function Confronta(AnnoScelto As Integer, Cell As Boolean) As DataTable
        If Not Directory.Exists(Archivio) Then Throw New DirectoryNotFoundException(Archivio)
        Dim Disco As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim Anni As New List(Of String)
        If AnnoScelto <> 0 Then
            Dim Radice As String = Path.Combine(Archivio, AnnoScelto.ToString("0000"))
            If Not Directory.Exists(Radice) Then Throw New DirectoryNotFoundException(Radice)
            Anni.Add(Radice)
        Else
            For Each Radice As String In Directory.GetDirectories(Archivio)
                Dim A As Integer
                Dim Nome As String = Path.GetFileName(Radice)
                If Nome.Length = 4 AndAlso Integer.TryParse(Nome, A) AndAlso A >= 1000 AndAlso A <= 9999 Then Anni.Add(Radice)
            Next
        End If
        For Each Radice As String In Anni
            If Cell Then
                Dim Ramo As String = Path.Combine(Radice, "CELL")
                If Directory.Exists(Ramo) Then Scansiona(Ramo, Disco)
            Else
                Scansiona(Radice, Disco)
            End If
        Next
        Dim Esito As New DataTable()
        For Each Nome As String In {"Esito", "Folder", "Prima", "Dopo"}
            Esito.Columns.Add(Nome, GetType(String))
        Next
        For Each R As DataRow In CaricaCartelle().Rows
            If AnnoScelto <> 0 AndAlso Convert.ToInt32(R("ANNO")) <> AnnoScelto Then Continue For
            Dim Folder As String = R("FOLDER").ToString()
            Dim Parti As String() = Folder.Split(New Char() {"\"c, "/"c}, StringSplitOptions.RemoveEmptyEntries)
            If Cell AndAlso (Parti.Length < 2 OrElse Not String.Equals(Parti(1), "CELL", StringComparison.OrdinalIgnoreCase)) Then Continue For
            Dim Prima As Integer = If(R.IsNull("TOT_FOTO"), 0, Convert.ToInt32(R("TOT_FOTO")))
            Dim Presente As Boolean = R.IsNull("PRESENTE") OrElse Convert.ToInt32(R("PRESENTE")) <> 0
            Dim Dopo As Integer
            If Disco.TryGetValue(Folder, Dopo) Then
                Esito.Rows.Add(If(Not Presente, "Ripristinata", If(Prima <> Dopo, "Modificata", "Invariata")), Folder, Prima.ToString(), Dopo.ToString())
                Disco.Remove(Folder)
            Else
                Esito.Rows.Add(If(Presente, "Non più presente", "Già assente"), Folder, Prima.ToString(), "")
            End If
        Next
        For Each Coppia In Disco
            Esito.Rows.Add("Nuova", Coppia.Key, "", Coppia.Value.ToString())
        Next
        Return Esito
    End Function

    Private Sub Scansiona(Cartella As String, Disco As Dictionary(Of String, Integer))
        If (File.GetAttributes(Cartella) And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Collegamento non scansionato: " & Cartella)
        Dim N As Integer = Form1.ElencoFotoOriginali(Cartella).Length
        If N > 0 Then Disco.Add(Path.GetRelativePath(Archivio, Cartella), N)
        For Each Sotto As String In Directory.GetDirectories(Cartella)
            If (File.GetAttributes(Sotto) And FileAttributes.ReparsePoint) = 0 Then Scansiona(Sotto, Disco)
        Next
    End Sub
End Class
