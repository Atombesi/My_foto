Imports System.Data
Imports System.IO
Imports System.Diagnostics

Friend Class Form_RegistroModifiche
    Inherits Form

    Private ReadOnly Griglia As New DataGridView()
    Private ReadOnly SoloPendenti As New CheckBox With {.Text = "Solo da pubblicare", .Checked = True, .AutoSize = True}
    Private ReadOnly Riepilogo As New Label With {.AutoSize = True}
    Private ReadOnly LogTxt As New Button With {.Text = "Apri file log", .AutoSize = True}
    Private ReadOnly LogFoto As New Button With {.Text = "Log foto errate", .AutoSize = True}
    Private ReadOnly Chiudi As New Button With {.Text = "Chiudi", .AutoSize = True}

    Friend Sub New()
        Text = "Registro modifiche"
        ClientSize = New Size(920, 480)
        MinimumSize = New Size(700, 300)
        StartPosition = FormStartPosition.CenterParent
        Griglia.Dock = DockStyle.Fill
        Griglia.ReadOnly = True
        Griglia.AllowUserToAddRows = False
        Griglia.AllowUserToDeleteRows = False
        Griglia.RowHeadersVisible = False
        Griglia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Dim Superiore As New FlowLayoutPanel With {.Dock = DockStyle.Top, .Height = 38, .Padding = New Padding(6)}
        Superiore.Controls.AddRange(New Control() {SoloPendenti, Riepilogo})
        Dim Inferiore As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .Height = 42, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(6)}
        Inferiore.Controls.AddRange(New Control() {Chiudi, LogTxt, LogFoto})
        Controls.Add(Griglia)
        Controls.Add(Superiore)
        Controls.Add(Inferiore)
        AddHandler SoloPendenti.CheckedChanged, Sub() CaricaRegistro()
        AddHandler Chiudi.Click, Sub() Close()
        AddHandler LogTxt.Click, AddressOf ApriLog
        AddHandler LogFoto.Click, Sub() RegistroModifiche.ApriLogFoto(Me)
        CaricaRegistro()
    End Sub

    Private Sub CaricaRegistro()
        Dim Dati As DataTable = RegistroModifiche.Carica(SoloPendenti.Checked)
        Griglia.DataSource = Dati
        For Each Nome As String In {"ID", "ID_ZIP", "STRUTTURA"}
            Griglia.Columns(Nome).Visible = False
        Next
        Griglia.Columns("DATA").HeaderText = "Data / ora"
        Griglia.Columns("FOLDER").HeaderText = "Cartella"
        Griglia.Columns("TIPO").HeaderText = "Modifica"
        Griglia.Columns("PUBBLICATA").HeaderText = "Pubblicata"
        Griglia.Columns("PUBBLICATA").DefaultCellStyle.NullValue = "In attesa"
        Griglia.Columns("FOLDER").FillWeight = 155
        Griglia.Columns("TIPO").FillWeight = 125
        Riepilogo.Text = "Eventi: " & Dati.Rows.Count
    End Sub

    Private Sub ApriLog(sender As Object, e As EventArgs)
        RegistroModifiche.AggiornaFileLog()
        Try
            If Not File.Exists(RegistroModifiche.PercorsoLog) Then Throw New IOException("File log non disponibile.")
            Process.Start(New ProcessStartInfo(RegistroModifiche.PercorsoLog) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "File log")
        End Try
    End Sub
End Class

