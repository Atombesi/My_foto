Imports System.IO
Imports System.Diagnostics
Imports System.Threading
Imports System.Threading.Tasks

Public Class Form_EsportaFoto
    Inherits Form

    Private ReadOnly RadiceArchivio As String
    Private ReadOnly CartelleRichieste As String()
    Private ReadOnly Annullamento As New CancellationTokenSource()
    Private InCorso As Boolean
    Private CopiaAttiva As Boolean

    Private ReadOnly LblDestinazione As New Label With {.AutoEllipsis = True}
    Private ReadOnly LblStato As New Label()
    Private ReadOnly LblAvanzamento As New Label()
    Private ReadOnly LblCartella As New Label With {.AutoEllipsis = True}
    Private ReadOnly BarraAvanzamento As New ProgressBar()
    Private ReadOnly BtnInterrompi As New Button With {.Text = "Interrompi"}
    Private ReadOnly BtnChiudi As New Button With {.Text = "Chiudi", .Enabled = False}
    Private ReadOnly BtnDettagli As New Button With {.Text = "Dettagli", .Visible = False}
    Private Anomalie As String() = Array.Empty(Of String)()

    Public Sub New(Radice As String, Cartelle As String())
        RadiceArchivio = Radice
        CartelleRichieste = Cartelle

        Text = "Esporta foto"
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(490, 190)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent

        LblDestinazione.SetBounds(12, 12, 466, 22)
        LblStato.SetBounds(12, 38, 466, 22)
        LblAvanzamento.SetBounds(12, 64, 466, 22)
        BarraAvanzamento.SetBounds(12, 90, 466, 20)
        LblCartella.SetBounds(12, 118, 466, 22)
        BtnDettagli.SetBounds(12, 150, 88, 30)
        BtnInterrompi.SetBounds(276, 150, 108, 30)
        BtnChiudi.SetBounds(390, 150, 88, 30)
        Controls.AddRange(New Control() {LblDestinazione, LblStato, LblAvanzamento,
                                         BarraAvanzamento, LblCartella, BtnDettagli,
                                         BtnInterrompi, BtnChiudi})
        AddHandler BtnInterrompi.Click, AddressOf Interrompi
        AddHandler BtnChiudi.Click, Sub() Close()
        AddHandler BtnDettagli.Click, AddressOf MostraDettagli
    End Sub

    Private Class CartellaExport
        Public Relativa As String
        Public Origine As String
        Public Files As New List(Of String)
    End Class

    Private Class PianoExport
        Public Radice As String
        Public Cartelle As New List(Of CartellaExport)
        Public NumeroFiles As Integer
        Public Dimensione As Long
    End Class

    Private Class EsitoExport
        Public Cartelle As Integer
        Public Elaborati As Integer
        Public Copiati As Integer
        Public Saltati As Integer
        Public Errori As New List(Of String)
        Public Interrotto As Boolean
    End Class

    Private Class StatoExport
        Public Cartelle As Integer
        Public Elaborati As Integer
        Public Copiati As Integer
        Public Saltati As Integer
        Public Cartella As String
    End Class

    Private Async Sub Form_EsportaFoto_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        InCorso = True
        LblStato.Text = "Calcolo delle cartelle, dei file e dello spazio necessario..."
        BarraAvanzamento.Style = ProgressBarStyle.Marquee
        Dim Token As CancellationToken = Annullamento.Token

        Try
            Dim Piano As PianoExport = Await Task.Run(Function() PreparaPiano(Token))
            Token.ThrowIfCancellationRequested()
            BarraAvanzamento.Style = ProgressBarStyle.Continuous
            LblStato.Text = Piano.Cartelle.Count.ToString("N0") & " cartelle | " &
                            Piano.NumeroFiles.ToString("N0") & " file | " & FormattaDimensione(Piano.Dimensione)

            If Piano.Cartelle.Count = 0 Then
                LblAvanzamento.Text = "Nessuna cartella da esportare."
                Return
            End If

            Dim Messaggio As String = "Cartelle corrispondenti: " & Piano.Cartelle.Count.ToString("N0") & vbCrLf &
                                      "File fotografici: " & Piano.NumeroFiles.ToString("N0") & vbCrLf &
                                      "Dimensione totale: " & FormattaDimensione(Piano.Dimensione) & vbCrLf &
                                      "(" & Piano.Dimensione.ToString("N0") & " byte)" & vbCrLf & vbCrLf &
                                      "Verrà mantenuta la struttura delle cartelle." & vbCrLf &
                                      "I file già esistenti non saranno sovrascritti." & vbCrLf & vbCrLf &
                                      "Proseguire con l'esportazione?"
            If MessageBox.Show(Me, Messaggio, "Conferma esportazione", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
                LblStato.Text = "Esportazione annullata."
                Return
            End If

            Dim Destinazione As String
            Using Dialogo As New FolderBrowserDialog With {
                .Description = "Selezionare la cartella di destinazione delle foto",
                .UseDescriptionForTitle = True,
                .ShowNewFolderButton = True}
                If Dialogo.ShowDialog(Me) <> DialogResult.OK Then
                    LblStato.Text = "Esportazione annullata."
                    Return
                End If
                Destinazione = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Dialogo.SelectedPath))
            End Using
            If PercorsoInterno(Piano.Radice, Destinazione) OrElse PercorsoInterno(Destinazione, Piano.Radice) Then
                Throw New IOException("La destinazione deve essere esterna e non sovrapposta all'archivio originale.")
            End If
            VerificaPercorso(Destinazione)

            LblDestinazione.Text = "Destinazione: " & Destinazione
            BarraAvanzamento.Maximum = If(Piano.NumeroFiles > 0, Piano.NumeroFiles, Piano.Cartelle.Count)
            CopiaAttiva = True
            AggiornaAvanzamento(New StatoExport(), Piano)

            Dim Progresso As IProgress(Of StatoExport) =
                New Progress(Of StatoExport)(Sub(Stato) AggiornaAvanzamento(Stato, Piano))
            Dim Esito As EsitoExport = Await Task.Run(Function() EseguiCopia(Piano, Destinazione, Progresso, Token))

            BarraAvanzamento.Value = If(Piano.NumeroFiles > 0, Esito.Elaborati, Esito.Cartelle)
            LblStato.Text = If(Esito.Interrotto, "Esportazione interrotta.",
                               If(Esito.Errori.Count > 0, "Esportazione completata con anomalie.", "Esportazione completata."))
            LblAvanzamento.Text = "File copiati: " & Esito.Copiati.ToString("N0") & "/" & Piano.NumeroFiles.ToString("N0") &
                                  " | Già esistenti: " & Esito.Saltati.ToString("N0")
            LblCartella.Text = "Cartelle elaborate: " & Esito.Cartelle.ToString("N0") & "/" &
                               Piano.Cartelle.Count.ToString("N0") & " | Anomalie: " & Esito.Errori.Count.ToString("N0")
            Anomalie = Esito.Errori.ToArray()
            BtnDettagli.Visible = Anomalie.Length > 0
        Catch ex As OperationCanceledException
            LblStato.Text = "Esportazione interrotta."
        Catch ex As Exception
            LblStato.Text = "Impossibile completare l'esportazione."
            Anomalie = New String() {ex.Message}
            BtnDettagli.Visible = True
            MessageBox.Show(Me, ex.Message, "Esporta foto", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            CopiaAttiva = False
            InCorso = False
            BarraAvanzamento.Style = ProgressBarStyle.Continuous
            BtnInterrompi.Enabled = False
            BtnChiudi.Enabled = True
            Annullamento.Dispose()
        End Try
    End Sub

    Private Sub Interrompi(sender As Object, e As EventArgs)
        If Not InCorso Then Return
        Annullamento.Cancel()
        BtnInterrompi.Enabled = False
        LblStato.Text = "Interruzione in corso..."
    End Sub

    Private Sub Form_EsportaFoto_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Non distruggere la finestra mentre il thread di copia la sta aggiornando.
        If InCorso Then e.Cancel = True
    End Sub

    Private Sub MostraDettagli(sender As Object, e As EventArgs)
        Using F As New Form With {.Text = "Anomalie esportazione", .ClientSize = New Size(700, 300),
                                  .StartPosition = FormStartPosition.CenterParent}
            Dim Elenco As New TextBox With {.Multiline = True, .ReadOnly = True, .ScrollBars = ScrollBars.Both,
                                           .WordWrap = False, .Dock = DockStyle.Fill, .Lines = Anomalie}
            F.Controls.Add(Elenco)
            F.ShowDialog(Me)
        End Using
    End Sub

    Private Shared Function FormattaDimensione(Bytes As Long) As String
        If Bytes >= 1000000000L Then Return (Bytes / 1000000000.0).ToString("N2") & " GB"
        If Bytes >= 1000000L Then Return (Bytes / 1000000.0).ToString("N2") & " MB"
        If Bytes >= 1000L Then Return (Bytes / 1000.0).ToString("N2") & " KB"
        Return Bytes.ToString("N0") & " byte"
    End Function

    ' Controlla i confini delle directory, evitando confronti per semplice prefisso.
    Private Shared Function PercorsoInterno(Radice As String, Percorso As String) As Boolean
        Dim Relativo As String = Path.GetRelativePath(Radice, Percorso)
        Return Not Path.IsPathRooted(Relativo) AndAlso Relativo <> ".." AndAlso
               Not Relativo.StartsWith(".." & Path.DirectorySeparatorChar, StringComparison.Ordinal)
    End Function

    ' Non seguire junction o link: potrebbero portare fuori dal percorso selezionato.
    Private Shared Sub VerificaPercorso(Percorso As String)
        Dim Cartella As New DirectoryInfo(Percorso)
        While Cartella IsNot Nothing
            If Not Cartella.Exists Then Throw New DirectoryNotFoundException(Cartella.FullName)
            If (Cartella.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                Throw New IOException("Collegamento o junction non consentito: " & Cartella.FullName)
            End If
            Cartella = Cartella.Parent
        End While
    End Sub

    Private Function PreparaPiano(Token As CancellationToken) As PianoExport
        Dim Piano As New PianoExport With {
            .Radice = Path.TrimEndingDirectorySeparator(Path.GetFullPath(RadiceArchivio))}
        VerificaPercorso(Piano.Radice)
        Dim GiaInserite As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        For Each Relativa As String In CartelleRichieste
            Token.ThrowIfCancellationRequested()
            If String.IsNullOrWhiteSpace(Relativa) OrElse Path.IsPathRooted(Relativa) Then
                Throw New IOException("Percorso relativo non valido: " & Relativa)
            End If
            Dim Origine As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.Combine(Piano.Radice, Relativa)))
            If Not PercorsoInterno(Piano.Radice, Origine) OrElse String.Equals(Origine, Piano.Radice, StringComparison.OrdinalIgnoreCase) Then
                Throw New IOException("Cartella non valida: " & Origine)
            End If
            If Not GiaInserite.Add(Origine) Then Continue For

            VerificaPercorso(Origine)
            Dim Cartella As New CartellaExport With {
                .Origine = Origine, .Relativa = Path.GetRelativePath(Piano.Radice, Origine)}
            ' Solo i file direttamente presenti in questa cartella, senza ricorsione.
            For Each Nome As String In Form1.ElencoFotoOriginali(Origine)
                Token.ThrowIfCancellationRequested()
                Dim Info As New FileInfo(Nome)
                If (Info.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                    Throw New IOException("File collegato non consentito: " & Nome)
                End If
                Piano.Dimensione += Info.Length
                Cartella.Files.Add(Nome)
                Piano.NumeroFiles += 1
            Next
            Piano.Cartelle.Add(Cartella)
        Next
        Return Piano
    End Function

    Private Sub AggiornaAvanzamento(Stato As StatoExport, Piano As PianoExport)
        If Not CopiaAttiva Then Return
        BarraAvanzamento.Value = If(Piano.NumeroFiles > 0, Stato.Elaborati, Stato.Cartelle)
        Dim Percentuale As Integer = CInt(Math.Floor(BarraAvanzamento.Value * 100.0 / BarraAvanzamento.Maximum))
        LblAvanzamento.Text = "Cartelle: " & Stato.Cartelle.ToString("N0") & "/" & Piano.Cartelle.Count.ToString("N0") &
                              " | File copiati: " & Stato.Copiati.ToString("N0") & "/" & Piano.NumeroFiles.ToString("N0") &
                              " | " & Percentuale & "%"
        LblCartella.Text = Stato.Cartella
    End Sub

    Private Shared Sub Notifica(Progresso As IProgress(Of StatoExport), Esito As EsitoExport, Cartella As String)
        Progresso.Report(New StatoExport With {.Cartelle = Esito.Cartelle, .Elaborati = Esito.Elaborati,
                                                .Copiati = Esito.Copiati, .Saltati = Esito.Saltati, .Cartella = Cartella})
    End Sub

    Private Shared Function EseguiCopia(Piano As PianoExport, Destinazione As String,
                                       Progresso As IProgress(Of StatoExport), Token As CancellationToken) As EsitoExport
        Dim Esito As New EsitoExport
        Dim Cronometro As Stopwatch = Stopwatch.StartNew()
        Dim Buffer(1024 * 1024 - 1) As Byte
        Try
            For Each Cartella As CartellaExport In Piano.Cartelle
                Token.ThrowIfCancellationRequested()
                Notifica(Progresso, Esito, Cartella.Relativa)
                Dim Arrivo As String = Path.GetFullPath(Path.Combine(Destinazione, Cartella.Relativa))
                Try
                    VerificaPercorso(Cartella.Origine)
                    CreaCartellaSicura(Destinazione, Cartella.Relativa)
                Catch ex As Exception
                    Esito.Errori.Add(Cartella.Relativa & ": " & ex.Message)
                    Esito.Elaborati += Cartella.Files.Count
                    Esito.Cartelle += 1
                    Notifica(Progresso, Esito, Cartella.Relativa)
                    Continue For
                End Try

                For Each Origine As String In Cartella.Files
                    Token.ThrowIfCancellationRequested()
                    Dim NomeDest As String = Path.Combine(Arrivo, Path.GetFileName(Origine))
                    Try
                        If File.Exists(NomeDest) Then
                            Esito.Saltati += 1
                        Else
                            CopiaFile(Origine, NomeDest, Buffer, Token)
                            Esito.Copiati += 1
                        End If
                    Catch ex As OperationCanceledException
                        Throw
                    Catch ex As Exception
                        Esito.Errori.Add(Origine & ": " & ex.Message)
                    End Try
                    Esito.Elaborati += 1
                    If Cronometro.ElapsedMilliseconds >= 100 Then
                        Notifica(Progresso, Esito, Cartella.Relativa)
                        Cronometro.Restart()
                    End If
                Next
                Esito.Cartelle += 1
                Notifica(Progresso, Esito, Cartella.Relativa)
            Next
        Catch ex As OperationCanceledException
            Esito.Interrotto = True
        End Try
        If Token.IsCancellationRequested Then Esito.Interrotto = True
        Return Esito
    End Function

    Private Shared Sub CreaCartellaSicura(Radice As String, Relativa As String)
        VerificaPercorso(Radice)
        Dim Corrente As String = Radice
        For Each Parte As String In Relativa.Split(Path.DirectorySeparatorChar)
            Corrente = Path.Combine(Corrente, Parte)
            Dim Info As New DirectoryInfo(Corrente)
            If Not Info.Exists Then Info.Create()
            VerificaPercorso(Corrente)
        Next
    End Sub

    Private Shared Sub CopiaFile(Origine As String, Destinazione As String, Buffer As Byte(), Token As CancellationToken)
        If (File.GetAttributes(Origine) And FileAttributes.ReparsePoint) <> 0 Then
            Throw New IOException("File collegato non consentito: " & Origine)
        End If
        Dim Temporaneo As String = Path.Combine(Path.GetDirectoryName(Destinazione), Guid.NewGuid().ToString("N") & ".tmp")
        Dim Creato As Boolean = False
        Try
            Using Lettura As New FileStream(Origine, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Scrittura As New FileStream(Temporaneo, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                    Creato = True
                    Do
                        Token.ThrowIfCancellationRequested()
                        Dim Letti As Integer = Lettura.Read(Buffer, 0, Buffer.Length)
                        If Letti = 0 Then Exit Do
                        Scrittura.Write(Buffer, 0, Letti)
                    Loop
                End Using
            End Using
            File.SetLastWriteTimeUtc(Temporaneo, File.GetLastWriteTimeUtc(Origine))
            Token.ThrowIfCancellationRequested()
            ' Il file definitivo compare solo a copia completata; mai sovrascrivere.
            File.Move(Temporaneo, Destinazione, False)
            Creato = False
        Finally
            If Creato Then File.Delete(Temporaneo)
        End Try
    End Sub
End Class
