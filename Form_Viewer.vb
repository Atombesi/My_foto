Imports System.IO

Public Class Form_Viewer
    Inherits Form

    Private ReadOnly Foto As New PictureBox()
    Private ReadOnly Barra As New FlowLayoutPanel()
    Private ReadOnly Prima As New Button()
    Private ReadOnly Precedente As New Button()
    Private ReadOnly Successiva As New Button()
    Private ReadOnly Ultima As New Button()
    Private ReadOnly ApriFolder As New Button()
    Private ReadOnly Posizione As New Label()
    Private ReadOnly Info As New Label()
    Private Files As String() = Array.Empty(Of String)()
    Private Indice As Integer = -1

    Public Sub New()
        Text = "MY_foto - Visualizzatore"
        ClientSize = New Size(850, 620)
        MinimumSize = New Size(520, 300)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.Sizable
        KeyPreview = True

        Foto.Location = New Point(8, 8)
        Foto.Size = New Size(834, 530)
        Foto.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Foto.SizeMode = PictureBoxSizeMode.Zoom
        Foto.BackColor = Color.FromArgb(32, 32, 32)

        Barra.Location = New Point(8, 546)
        Barra.Size = New Size(834, 36)
        Barra.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Barra.WrapContents = False
        Prima.Text = "|<"
        Precedente.Text = "<"
        Successiva.Text = ">"
        Ultima.Text = ">|"
        For Each B As Button In New Button() {Prima, Precedente, Successiva, Ultima}
            B.Size = New Size(48, 30)
        Next
        Posizione.Size = New Size(110, 30)
        Posizione.TextAlign = ContentAlignment.MiddleCenter
        ApriFolder.Text = "Open in folder"
        ApriFolder.Size = New Size(125, 30)
        ApriFolder.Enabled = False
        Barra.Controls.AddRange(New Control() {Prima, Precedente, Posizione, Successiva, Ultima, ApriFolder})
        AddHandler ApriFolder.Click, Sub()
            If Indice >= 0 AndAlso Indice < Files.Length Then Form1.MostraFileInExplorer(Files(Indice))
        End Sub
        Info.Location = New Point(8, 588)
        Info.Size = New Size(834, 24)
        Info.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Info.AutoEllipsis = True
        Controls.AddRange(New Control() {Foto, Barra, Info})

        AddHandler Prima.Click, Sub() Visualizza(0)
        AddHandler Precedente.Click, Sub() Visualizza(Indice - 1)
        AddHandler Successiva.Click, Sub() Visualizza(Indice + 1)
        AddHandler Ultima.Click, Sub() Visualizza(Files.Length - 1)
    End Sub

    Public Sub Apri(Fotografie As String(), NomeFile As String)
        Files = Fotografie
        Dim NuovoIndice As Integer = Array.FindIndex(Files, Function(F) String.Equals(F, NomeFile, StringComparison.OrdinalIgnoreCase))
        If NuovoIndice < 0 Then Throw New FileNotFoundException("Fotografia non trovata.", NomeFile)
        Visualizza(NuovoIndice)
    End Sub

    Private Sub Visualizza(NuovoIndice As Integer)
        If NuovoIndice < 0 OrElse NuovoIndice >= Files.Length Then Return
        Indice = NuovoIndice
        ApriFolder.Enabled = True
        LiberaImmagine()
        Dim NomeFile As String = Files(Indice)
        Posizione.Text = (Indice + 1).ToString() & " / " & Files.Length.ToString()
        Prima.Enabled = Indice > 0
        Precedente.Enabled = Indice > 0
        Successiva.Enabled = Indice < Files.Length - 1
        Ultima.Enabled = Successiva.Enabled
        Info.Text = Path.GetFileName(NomeFile)
        Try
            Using Flusso As New FileStream(NomeFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
                    Form1.CorreggiOrientamento(Originale)
                    Foto.Image = New Bitmap(Originale)
                    Info.Text &= "   |   " & Originale.Width.ToString() & " × " & Originale.Height.ToString() & " px"
                End Using
            End Using
        Catch ex As Exception
            Info.Text &= "   |   Immagine non visualizzabile: " & ex.Message
        End Try
    End Sub

    Private Sub LiberaImmagine()
        Dim Vecchia As Image = Foto.Image
        Foto.Image = Nothing
        If Vecchia IsNot Nothing Then Vecchia.Dispose()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Left
                Visualizza(Indice - 1)
            Case Keys.Right
                Visualizza(Indice + 1)
            Case Keys.Home
                Visualizza(0)
            Case Keys.End
                Visualizza(Files.Length - 1)
            Case Else
                Return MyBase.ProcessCmdKey(msg, keyData)
        End Select
        Return True
    End Function

    Protected Overrides Sub OnFormClosed(e As FormClosedEventArgs)
        LiberaImmagine()
        MyBase.OnFormClosed(e)
    End Sub
End Class
