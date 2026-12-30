Imports System.Data
Imports System.IO
Imports System.Threading.Tasks

Friend Class Form_AggiornaArchivio
    Inherits Form

    Private ReadOnly OptModificate As New RadioButton With {.Text = "Solo cartelle modificate", .Checked = True}
    Private ReadOnly OptCartella As New RadioButton With {.Text = "Cartella selezionata e relative sottocartelle"}
    Private ReadOnly OptAnno As New RadioButton With {.Text = "Singolo anno"}
    Private ReadOnly OptTutto As New RadioButton With {.Text = "Intero archivio"}
    Private ReadOnly CmbAnno As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList}
    Private ReadOnly LblCartella As New Label With {.AutoEllipsis = True}
    Private ReadOnly LblModalita As New Label()
    Private ReadOnly LblStato As New Label()
    Private ReadOnly Barra As New ProgressBar()
    Private ReadOnly BtnAvvia As New Button With {.Text = "Avvia aggiornamento"}
    Private ReadOnly BtnChiudi As New Button With {.Text = "Chiudi"}
    Private ReadOnly CartellaSelezionata As String
    Private Occupato As Boolean

    Friend Sub New(Cartella As String, AnnoSelezionato As Integer)
        CartellaSelezionata = Cartella
        Text = "Aggiorna e pubblica"
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(650, 352)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False

        OptModificate.SetBounds(14, 14, 620, 25)
        OptCartella.SetBounds(14, 43, 620, 25)
        LblCartella.SetBounds(35, 69, 595, 22)
        LblCartella.Text = If(String.IsNullOrWhiteSpace(Cartella), "Nessuna cartella selezionata", Cartella)
        OptAnno.SetBounds(14, 95, 155, 25)
        CmbAnno.SetBounds(178, 95, 100, 25)
        OptTutto.SetBounds(14, 128, 620, 25)
        LblModalita.SetBounds(14, 167, 622, 47)
        LblStato.SetBounds(14, 221, 622, 64)
        Barra.SetBounds(14, 290, 622, 18)
        BtnAvvia.SetBounds(337, 317, 194, 27)
        BtnChiudi.SetBounds(538, 317, 98, 27)
        Controls.AddRange(New Control() {OptModificate, OptCartella, LblCartella, OptAnno, CmbAnno, OptTutto,
                                         LblModalita, LblStato, Barra, BtnAvvia, BtnChiudi})

        Dim Anni As New SortedSet(Of Integer)(Comparer(Of Integer).Create(Function(A, B) B.CompareTo(A)))
        For Each R As DataRow In CaricaCartelle().Rows
            Anni.Add(Convert.ToInt32(R("ANNO")))
        Next
        If Directory.Exists(Gbl_PathArchivio) Then
            For Each P As String In Directory.GetDirectories(Gbl_PathArchivio)
                Dim A As Integer
                If Path.GetFileName(P).Length = 4 AndAlso Integer.TryParse(Path.GetFileName(P), A) AndAlso A >= 1000 AndAlso A <= 9999 Then Anni.Add(A)
            Next
        End If
        For Each A As Integer In Anni
            CmbAnno.Items.Add(A)
        Next
        If CmbAnno.Items.Contains(AnnoSelezionato) Then
            CmbAnno.SelectedItem = AnnoSelezionato
        ElseIf CmbAnno.Items.Count > 0 Then
            CmbAnno.SelectedIndex = 0
        End If
        For Each R As RadioButton In {OptModificate, OptCartella, OptAnno, OptTutto}
            AddHandler R.CheckedChanged, AddressOf AggiornaControlli
        Next
        AddHandler BtnAvvia.Click, AddressOf Avvia
        AddHandler BtnChiudi.Click, Sub() Close()
        AggiornaConteggio()
        AggiornaControlli(Nothing, EventArgs.Empty)
    End Sub

    Private Sub AggiornaConteggio()
        Dim Percorsi As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each R As DataRow In RegistroModifiche.Carica(True).Rows
            Percorsi.Add(AmbitoAggiornamento.Normalizza(R("FOLDER").ToString()))
        Next
        OptModificate.Text = "Solo cartelle modificate (" & Percorsi.Count & ")"
    End Sub

    Private Sub AggiornaControlli(sender As Object, e As EventArgs)
        OptModificate.Enabled = Not Occupato
        OptCartella.Enabled = Not Occupato AndAlso Not String.IsNullOrWhiteSpace(CartellaSelezionata)
        OptAnno.Enabled = Not Occupato AndAlso CmbAnno.Items.Count > 0
        OptTutto.Enabled = Not Occupato
        CmbAnno.Enabled = Not Occupato AndAlso OptAnno.Checked
        BtnAvvia.Enabled = Not Occupato
        BtnChiudi.Enabled = Not Occupato
        LblModalita.Text = "Database completo e file di versione: pubblicazione automatica." & Environment.NewLine &
            If(OptTutto.Checked, "ZIP: sincronizzazione esterna tramite SyncBackFree.",
               "ZIP: copia automatica dei file nuovi o modificati nell'ambito e delle modifiche strutturali pendenti.")
    End Sub

    Private Function AmbitoScelto() As AmbitoAggiornamento
        Dim Tipo As TipoAggiornamento = TipoAggiornamento.Modificate
        Dim A As Integer = 0
        If OptCartella.Checked Then
            Tipo = TipoAggiornamento.Cartella
        ElseIf OptAnno.Checked Then
            If CmbAnno.SelectedItem Is Nothing Then Throw New InvalidOperationException("Selezionare un anno.")
            Tipo = TipoAggiornamento.Anno
            A = Convert.ToInt32(CmbAnno.SelectedItem)
        ElseIf OptTutto.Checked Then
            Tipo = TipoAggiornamento.Tutto
        End If
        Return New AmbitoAggiornamento(Tipo, A, CartellaSelezionata, RegistroModifiche.Carica(True))
    End Function

    Private Function ConfermaPubblicazioneConErrori(FotoErrate As Integer, ZipNonRigenerati As Integer, MancantiDropbox As Integer) As Boolean
        Dim Avviso As String = "Fotografie con errori: " & FotoErrate & Environment.NewLine &
            "ZIP non rigenerati: " & ZipNonRigenerati & Environment.NewLine & Environment.NewLine &
            "Gli ZIP precedenti, se presenti, saranno conservati." & Environment.NewLine &
            "Le cartelle interessate rimarranno in attesa di aggiornamento."
        If MancantiDropbox > 0 Then
            Avviso &= Environment.NewLine & Environment.NewLine &
                "ATTENZIONE: per " & MancantiDropbox & " cartelle non esiste uno ZIP su Dropbox. " &
                "Le relative gallerie non saranno disponibili su Android."
        End If
        Avviso &= Environment.NewLine & Environment.NewLine &
            "Pubblicare comunque il database completo e gli altri ZIP?"

        Using F As New Form With {
            .Text = "Fotografie con errori",
            .AutoScaleDimensions = New SizeF(7.0F, 15.0F),
            .AutoScaleMode = AutoScaleMode.Font,
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False, .MinimizeBox = False,
            .ShowInTaskbar = False,
            .ClientSize = New Size(530, 220)
        }
            Dim Testo As New Label With {
                .Text = Avviso, .AutoSize = True,
                .MaximumSize = New Size(502, 0), .Location = New Point(14, 14)
            }
            F.Controls.Add(Testo)
            F.PerformLayout()

            Dim Y As Integer = Testo.Bottom + 18
            Dim ApriLog As New Button With {.Text = "Apri log foto errate"}
            Dim Pubblica As New Button With {.Text = "Pubblica comunque", .DialogResult = DialogResult.Yes}
            Dim Annulla As New Button With {.Text = "Annulla", .DialogResult = DialogResult.Cancel}
            ApriLog.SetBounds(14, Y, 160, 30)
            Pubblica.SetBounds(262, Y, 150, 30)
            Annulla.SetBounds(420, Y, 96, 30)
            AddHandler ApriLog.Click, Sub() RegistroModifiche.ApriLogFoto(F)
            F.Controls.AddRange(New Control() {ApriLog, Pubblica, Annulla})
            F.ClientSize = New Size(530, Y + 44)
            F.CancelButton = Annulla
            F.AcceptButton = Annulla
            F.ActiveControl = Annulla
            Return F.ShowDialog(Me) = DialogResult.Yes
        End Using
    End Function

    Private Async Sub Avvia(sender As Object, e As EventArgs)
        If Occupato Then Return
        Try
            Dim Dropbox As String = MotoreAggiornamento.ControllaPercorsi()
            Dim Ambito As AmbitoAggiornamento = AmbitoScelto()
            If Ambito.Tipo = TipoAggiornamento.Modificate AndAlso Ambito.Pendenti.Count = 0 Then
                LblStato.Text = "Nessuna modifica registrata. Per controllare modifiche esterne, selezionare cartella, anno o intero archivio."
                Return
            End If
            If MessageBox.Show(Me, "Ambito: " & Ambito.Descrizione & Environment.NewLine &
                               LblModalita.Text & Environment.NewLine & Environment.NewLine &
                               "Avviare l'aggiornamento?", "Conferma aggiornamento", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
            Occupato = True
            AggiornaControlli(Nothing, EventArgs.Empty)
            Barra.Style = ProgressBarStyle.Marquee
            LblStato.Text = "1. Scansione e allineamento del database..."
            Dim Progresso As IProgress(Of String) = New Progress(Of String)(Sub(Msg)
                If Not IsDisposed AndAlso Occupato Then LblStato.Text = Msg
            End Sub)

            ' Riutilizza la finestra di anteprima; si chiude subito se nulla è cambiato.
            ' In caso di cartelle assenti, mantiene la conferma prima delle eliminazioni.
            Using F As New Form_AllineaDatabase(Ambito)
                F.ShowDialog(Me)
                If Not F.ProntoPerPubblicazione Then
                    LblStato.Text = "Aggiornamento interrotto. Nessuna nuova versione pubblicata."
                    Return
                End If
            End Using

            LblStato.Text = "2. Verifica e rigenerazione ZIP..."
            Dim Piano As MotoreAggiornamento.PianoZip = Await Task.Run(Function() MotoreAggiornamento.PreparaZip(Ambito, Progresso))
            Dim Rigenerati As Integer = Piano.DaRigenerare.Rows.Count
            Dim ZipIgnorati As New HashSet(Of Long)
            Dim CartelleInAttesa As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If Rigenerati > 0 Then
                Dim FotoErrate As Integer = 0
                Dim Falliti As New HashSet(Of Long)
                Using F As New Form_CreaMiniature(Piano.DaRigenerare, True, 0, True)
                    F.ShowDialog(Me)
                    If Not F.Completata Then
                        If Not F.CompletataConErroriFoto Then
                            LblStato.Text = "Generazione interrotta o incompleta. Nessuna nuova versione pubblicata."
                            Return
                        End If
                        FotoErrate = F.FotoErrate
                        Falliti = F.ZipConErroriFoto
                    End If
                End Using

                If Falliti.Count > 0 Then
                    Dim MancantiDropbox As Integer = 0
                    For Each ID As Long In Falliti
                        If Not File.Exists(Path.Combine(Dropbox, "Miniature", MotoreAggiornamento.NomeZip(ID))) Then
                            MancantiDropbox += 1
                        End If
                    Next
                    LblStato.Text = "In attesa di conferma: " & FotoErrate & " fotografie con errori."
                    If Not ConfermaPubblicazioneConErrori(FotoErrate, Falliti.Count, MancantiDropbox) Then
                        LblStato.Text = "Pubblicazione annullata. Gli ZIP già rigenerati localmente sono conservati."
                        Return
                    End If
                    ZipIgnorati = Falliti
                    For Each R As DataRow In Piano.DaRigenerare.Rows
                        If ZipIgnorati.Contains(Convert.ToInt64(R("ID_ZIP"))) Then
                            CartelleInAttesa.Add(AmbitoAggiornamento.Normalizza(R("FOLDER").ToString()))
                        End If
                    Next
                    Rigenerati -= ZipIgnorati.Count
                End If
            End If
            Await Task.Run(Sub() MotoreAggiornamento.VerificaRigenerati(Piano, Progresso, ZipIgnorati))

            Dim UltimoEvento As Long = RegistroModifiche.UltimoEvento()
            LblStato.Text = "3. Verifica Dropbox..."
            Dim Copia As MotoreAggiornamento.PianoCopia = Await Task.Run(Function() MotoreAggiornamento.PreparaCopia(Piano, Dropbox, Progresso, ZipIgnorati))
            Dim Copiati As Integer = 0

            If Ambito.Tipo = TipoAggiornamento.Tutto Then
                ' NESSUNA copia ZIP in modalità intero archivio.
                While Copia.DaCopiare.Count > 0
                    LblStato.Text = "In attesa di SyncBackFree: " & Copia.DaCopiare.Count & " ZIP da sincronizzare."
                    If MessageBox.Show(Me, "ZIP mancanti o differenti su Dropbox: " & Copia.DaCopiare.Count & Environment.NewLine &
                        "Eseguire SyncBackFree e attendere che abbia completato la copia." & Environment.NewLine &
                        "Premere Riprova per controllare nuovamente i file locali, oppure Annulla per non pubblicare.",
                        "Sincronizzazione intero archivio", MessageBoxButtons.RetryCancel, MessageBoxIcon.Information) <> DialogResult.Retry Then
                        LblStato.Text = "Sincronizzazione non completata. Nessuna nuova versione pubblicata."
                        Return
                    End If
                    Copia = Await Task.Run(Function() MotoreAggiornamento.PreparaCopia(Piano, Dropbox, Progresso, ZipIgnorati))
                End While
            Else
                If Copia.MancantiFuoriAmbito.Count > 0 Then
                    Throw New IOException("ZIP mancanti fuori dall'ambito scelto: " & Copia.MancantiFuoriAmbito.Count &
                        ". Aggiornare le cartelle interessate o scegliere intero archivio." & Environment.NewLine &
                        String.Join(Environment.NewLine, Copia.MancantiFuoriAmbito.Take(8)))
                End If
                If Copia.DifferentiFuoriAmbito.Count > 0 Then
                    Throw New IOException("ZIP locali differenti da Dropbox fuori dall'ambito scelto: " & Copia.DifferentiFuoriAmbito.Count &
                        ". Aggiornare le cartelle interessate prima della pubblicazione completa." &
                        Environment.NewLine & String.Join(Environment.NewLine, Copia.DifferentiFuoriAmbito.Take(8)))
                End If
                Copiati = Copia.DaCopiare.Count
                Await Task.Run(Sub() MotoreAggiornamento.CopiaZip(Copia.DaCopiare, Dropbox, Progresso))
                Dim Verifica As MotoreAggiornamento.PianoCopia = Await Task.Run(Function() MotoreAggiornamento.PreparaCopia(Piano, Dropbox, Progresso, ZipIgnorati))
                If Verifica.DaCopiare.Count > 0 OrElse Verifica.MancantiFuoriAmbito.Count > 0 OrElse Verifica.DifferentiFuoriAmbito.Count > 0 Then
                    Throw New IOException("Verifica finale Dropbox non riuscita. Nessuna nuova versione pubblicata.")
                End If
            End If

            LblStato.Text = "4. Pubblicazione completa del database..."
            Dim Versione As String = Await Task.Run(Function() MotoreAggiornamento.PubblicaDatabase(Dropbox, UltimoEvento, Progresso, CartelleInAttesa))
            Barra.Style = ProgressBarStyle.Continuous
            Barra.Value = Barra.Maximum
            LblStato.Text = If(ZipIgnorati.Count > 0, "Pubblicazione completata con avvisi. Versione: ", "Pubblicazione locale completata. Versione: ") &
                            Versione & Environment.NewLine &
                            "ZIP verificati: " & (Piano.Interessate.Rows.Count - ZipIgnorati.Count) &
                            " | rigenerati: " & Rigenerati & " | copiati: " & Copiati &
                            If(ZipIgnorati.Count > 0, " | da riprovare: " & ZipIgnorati.Count, "") &
                            Environment.NewLine &
                            If(Ambito.Tipo = TipoAggiornamento.Tutto,
                               "Attendere il caricamento online di Dropbox prima di aggiornare Android.",
                               "Copia locale automatica conclusa. Attendere solo il caricamento online di Dropbox.")
        Catch ex As Exception
            LblStato.Text = "Aggiornamento non completato. Verificare il messaggio."
            MessageBox.Show(Me, ex.Message, "Aggiornamento", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Occupato = False
            Barra.Style = ProgressBarStyle.Continuous
            AggiornaControlli(Nothing, EventArgs.Empty)
            Try
                AggiornaConteggio()
            Catch
            End Try
        End Try
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If Occupato Then e.Cancel = True
        MyBase.OnFormClosing(e)
    End Sub
End Class

