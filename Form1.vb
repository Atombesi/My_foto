Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Public Class Form1
    Private IconeAlbero As ImageList
    Private ReadOnly SuggerimentiTag As New ListBox()
    Private AggiornamentoTag As Boolean
    Private TagPrimaModifica As String = ""
    Private CatalogatoSceltoManualmente As Boolean

    Private Sub SpuntaCatalogatoAutomaticamente()
        If InModifica AndAlso Not CatalogatoSceltoManualmente Then
            ChkCatalogato.Checked = True
        End If
    End Sub

    Private Sub ChkCatalogato_Click(sender As Object, e As EventArgs) Handles ChkCatalogato.Click
        If InModifica Then CatalogatoSceltoManualmente = True
    End Sub

    Private Sub TxtNote_TextChanged(sender As Object, e As EventArgs) Handles TxtNote.TextChanged
        SpuntaCatalogatoAutomaticamente()
    End Sub

    Private Sub VerificaInserimentoTag()
        If Not InModifica Then Return
        Dim Precedente As String = TagPrimaModifica
        Dim Attuale As String = TxtTag.Text
        TagPrimaModifica = Attuale

        ' Una semplice cancellazione di caratteri non costituisce un nuovo tag.
        Dim Posizione As Integer = 0
        For Each C As Char In Precedente
            If Posizione < Attuale.Length AndAlso C = Attuale(Posizione) Then Posizione += 1
        Next
        If Posizione = Attuale.Length Then Return

        Dim TagsPrecedenti As List(Of String) = SeparaTag(Precedente)
        For Each T As String In SeparaTag(Attuale)
            If Not TagsPrecedenti.Contains(T) Then
                SpuntaCatalogatoAutomaticamente()
                Exit For
            End If
        Next
    End Sub
    Private ReadOnly SuggerimentiRicerca As New ListBox()
    Private CampoRicercaAttivo As TextBox
    Private BloccoSuggerimentiRicerca As Boolean
    Private ReadOnly ColoriFuoco As New Dictionary(Of TextBox, Color)
    Private PreferenzeCaricate As Boolean
    Private ArchivioCompleto As DataTable
    Private AggiornaFiltri As Boolean
    Private ReadOnly TagInclusi As New CheckedListBox()
    Private ReadOnly TagEsclusi As New CheckedListBox()
    Private ReadOnly TimerFiltri As New System.Windows.Forms.Timer With {.Interval = 300}
    Private ReadOnly Inclusi As New HashSet(Of String)(StringComparer.Ordinal)
    Private ReadOnly Esclusi As New HashSet(Of String)(StringComparer.Ordinal)
    Private AltezzaBase As Integer
    Private AltezzaFiltriBase As Integer
    Private Viewer As Form_Viewer
    Private Miniature As New List(Of MiniaturaCatalogo)
    Private MiniatureCaricate As Boolean
    Private RigaCorrente As DataRow
    Private InModifica As Boolean
    Private CaricamentoFoto As CancellationTokenSource
    Private PercorsoFotoCorrente As String = ""
    Private Sub ChiudiViewer(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Viewer IsNot Nothing AndAlso Not Viewer.IsDisposed Then Viewer.Close()
        If FinestraVerificaZip IsNot Nothing AndAlso Not FinestraVerificaZip.IsDisposed Then FinestraVerificaZip.Close()
        If IconeAlbero IsNot Nothing Then IconeAlbero.Dispose()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InizializzaTag()
            InizializzaIconeAlbero()
            InizializzaMenu()
            InizializzaFiltri()
            CollegaColoriFuoco(Me)
            VisualizzaDettaglio(Nothing)
            Read_ini()
            AggiornaDimensioneArchivio()
            CaricaPreferenzeVisualizzazione()
            If Not String.IsNullOrWhiteSpace(Gbl_PathDatabase) Then
                CaricaElenco()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private VersioneDimensioneArchivio As Integer

    Private Async Sub AggiornaDimensioneArchivio()
        VersioneDimensioneArchivio += 1
        Dim Versione As Integer = VersioneDimensioneArchivio
        Dim Radice As String = Gbl_PathArchivio
        StatoDimensione.Text = "Spazio archivio: calcolo..."
        Try
            Dim Bytes As Long = Await Task.Run(Function() CalcolaDimensioneArchivio(Radice))
            If IsDisposed OrElse Disposing OrElse Versione <> VersioneDimensioneArchivio Then Return
            StatoDimensione.Text = "Spazio archivio: " & (Bytes / 1000000000.0).ToString("N2") & " GB"
        Catch ex As Exception
            If IsDisposed OrElse Disposing OrElse Versione <> VersioneDimensioneArchivio Then Return
            StatoDimensione.Text = "Spazio archivio: non disponibile"
        End Try
    End Sub

    Private Shared Function CalcolaDimensioneArchivio(Radice As String) As Long
        If String.IsNullOrWhiteSpace(Radice) OrElse Not Directory.Exists(Radice) Then Throw New DirectoryNotFoundException(Radice)
        Dim Totale As Long = 0
        Dim Cartelle As New Stack(Of String)
        Cartelle.Push(Radice)
        While Cartelle.Count > 0
            Dim Cartella As String = Cartelle.Pop()
            For Each Nome As String In Directory.EnumerateFiles(Cartella)
                Dim Info As New FileInfo(Nome)
                If (Info.Attributes And FileAttributes.ReparsePoint) = 0 Then Totale += Info.Length
            Next
            For Each Sotto As String In Directory.EnumerateDirectories(Cartella)
                If (File.GetAttributes(Sotto) And FileAttributes.ReparsePoint) = 0 Then Cartelle.Push(Sotto)
            Next
        End While
        Return Totale
    End Function

    Private Sub CaricaElenco(Optional MantieniPosizione As Boolean = False)

        AggiornaZipPresenti()
        Dim Tabella As DataTable = CaricaCartelle()
        ' Colonna di ordinamento locale: non viene salvata nel database.
        Tabella.Columns.Add("ORDINE_CELL", GetType(Integer))
        For Each Riga As DataRow In Tabella.Rows
            Riga("ORDINE_CELL") = If(AppartieneRamoCell(Riga), 1, 0)
        Next
        ArchivioCompleto = Tabella
        CaricaAnniFiltro(MantieniPosizione)

        AggiornaFiltri = True
        Try
            DgvCartelle.AutoGenerateColumns = False
            DgvCartelle.Columns.Clear()

            ColAnno = New DataGridViewTextBoxColumn With {.Name = "ColAnno", .HeaderText = "Anno", .DataPropertyName = "ANNO", .FillWeight = 15}
            ColTitolo = New DataGridViewTextBoxColumn With {.Name = "ColTitolo", .HeaderText = "Titolo", .DataPropertyName = "TITOLO", .FillWeight = 60}
            ColFoto = New DataGridViewTextBoxColumn With {.Name = "ColFoto", .HeaderText = "Foto", .DataPropertyName = "TOT_FOTO", .FillWeight = 15}
            ColCatalogato = New DataGridViewTextBoxColumn With {.Name = "ColCatalogato", .HeaderText = "Cat.", .DataPropertyName = "CATALOGATO", .FillWeight = 10}

            DgvCartelle.Columns.AddRange(ColAnno, ColTitolo, ColFoto, ColCatalogato)
        Finally
            AggiornaFiltri = False
        End Try
        ApplicaFiltri(MantieniPosizione, True)
    End Sub

    Private Sub InizializzaMenu()
        AddHandler Scansione.Click, AddressOf Button1_Click
        AddHandler CreaMiniature.Click, AddressOf AvviaCreaMiniature
        Dim PubblicaAndroid As New ToolStripMenuItem("Pubblica aggiornamento Android")
        Dim MenuOperazioni = CreaMiniature.Owner
        MenuOperazioni.Items.Insert(MenuOperazioni.Items.IndexOf(CreaMiniature) + 1, PubblicaAndroid)
        AddHandler PubblicaAndroid.Click, AddressOf PreparaPubblicazioneAndroid
        AddHandler VerificaZip.Click, AddressOf AvviaVerificaZip
        AddHandler AllineaDatabase.Click, AddressOf AvviaAllineamento
        AddHandler Esci.Click, Sub() Close()
        AddHandler Espandi.Click, Sub() TrvCartelle.ExpandAll()
        AddHandler Comprimi.Click, Sub() TrvCartelle.CollapseAll()
        AddHandler BtnEsploraFoto.Click, AddressOf ApriEsploraFoto
    End Sub

    Private Sub BtnCreaZip_Click(sender As Object, e As EventArgs) Handles BtnCreaZip.Click
        If InModifica OrElse RigaCorrente Is Nothing Then Return
        If String.IsNullOrWhiteSpace(Gbl_PathMiniature) OrElse String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
            MessageBox.Show("Configurare i percorsi nel file INI.")
            Return
        End If
        Dim Riga As DataRow = RigaCorrente
        If MessageBox.Show("Creare o rigenerare lo ZIP della cartella selezionata?", "Crea ZIP",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            If Riga.IsNull("ID_ZIP") Then
                Dim Massimo As Long = 0
                If Directory.Exists(Gbl_PathMiniature) Then
                    For Each Nome As String In Directory.EnumerateFiles(Gbl_PathMiniature, "*.zip")
                        Dim Numero As Long
                        If Long.TryParse(Path.GetFileNameWithoutExtension(Nome), Numero) Then Massimo = Math.Max(Massimo, Numero)
                    Next
                End If
                Using Connessione As New SqliteConnection(New SqliteConnectionStringBuilder With {.DataSource = Gbl_PathDatabase, .Mode = SqliteOpenMode.ReadWrite}.ToString())
                    Connessione.Open()
                    Using Transazione = Connessione.BeginTransaction()
                        Using Comando = Connessione.CreateCommand()
                            Comando.Transaction = Transazione
                            Comando.CommandText = "SELECT MAX(COALESCE(ID_ZIP, 0), ID) FROM MAIN ORDER BY MAX(COALESCE(ID_ZIP, 0), ID) DESC LIMIT 1"
                            Dim Valore = Comando.ExecuteScalar()
                            If Valore IsNot Nothing AndAlso Valore IsNot DBNull.Value Then Massimo = Math.Max(Massimo, Convert.ToInt64(Valore))
                            Dim Nuovo As Long = Massimo + 1
                            Comando.CommandText = "UPDATE MAIN SET ID_ZIP = @ZIP WHERE ID = @ID AND ID_ZIP IS NULL"
                            Comando.Parameters.AddWithValue("@ZIP", Nuovo)
                            Comando.Parameters.AddWithValue("@ID", Riga("ID"))
                            If Comando.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Associazione ZIP non aggiornata.")
                            Transazione.Commit()
                            Riga("ID_ZIP") = Nuovo
                        End Using
                    End Using
                End Using
            End If
            Dim Tabella As DataTable = Riga.Table.Clone()
            Tabella.ImportRow(Riga)
            Using F As New Form_CreaMiniature(Tabella, True)
                F.ShowDialog(Me)
            End Using
            If FinestraVerificaZip IsNot Nothing AndAlso Not FinestraVerificaZip.IsDisposed Then
                Dim IDZip As String = Riga("ID_ZIP").ToString()
                Dim Esito As Integer = VerificaContenutoZip(Path.Combine(Gbl_PathMiniature, IDZip & ".zip"), Path.Combine(Gbl_PathArchivio, Riga("FOLDER").ToString()))
                FinestraVerificaZip.AggiornaCartella(Convert.ToInt64(Riga("ID")), IDZip, Esito)
            End If
            AggiornaZipPresenti()
            ApplicaFiltri(True)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private FinestraVerificaZip As Form_VerificaZip

    Private Sub ApriCartellaDaVerifica(ID As Long)
        If InModifica Then
            MessageBox.Show("Terminare prima la modifica in corso.")
            Return
        End If
        Dim Nodo As TreeNode = TrovaNodoVerifica(ID)
        If Nodo Is Nothing Then
            If MessageBox.Show("Cartella esclusa dai filtri. Azzerare i filtri per visualizzarla?", "Verifica ZIP",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            ResetFiltri.PerformClick()
            NascondiCell.Checked = False
            SoloDaCatalogare.Checked = False
            SoloZipMancanti.Checked = False
            ApplicaFiltri()
            Nodo = TrovaNodoVerifica(ID)
        End If
        If Nodo Is Nothing Then
            MessageBox.Show("Cartella non trovata nell'elenco.")
            Return
        End If
        TrvCartelle.Visible = True
        DgvCartelle.Visible = False
        BtnVisualizzazione.Text = "Mostra elenco"
        AggiornaFiltri = True
        Try
            Nodo.Parent.Expand()
            TrvCartelle.SelectedNode = Nodo
            Nodo.EnsureVisible()
        Finally
            AggiornaFiltri = False
        End Try
        VisualizzaDettaglio(DirectCast(Nodo.Tag, DataRow))
        Activate()
        TrvCartelle.Focus()
    End Sub

    Private Function TrovaNodoVerifica(ID As Long) As TreeNode
        For Each Nodo As TreeNode In TuttiNodi(TrvCartelle.Nodes)
            Dim Riga As DataRow = TryCast(Nodo.Tag, DataRow)
            If Riga IsNot Nothing AndAlso Convert.ToInt64(Riga("ID")) = ID Then Return Nodo
        Next
        Return Nothing
    End Function

    Private Sub AvviaAllineamento(sender As Object, e As EventArgs)
        If InModifica Then Return
        Try
            Dim Anno As Integer = If(RigaCorrente Is Nothing, 0, Convert.ToInt32(RigaCorrente("ANNO")))
            RegistroModifiche.Inizializza()
            Using F As New Form_AllineaDatabase(Anno)
                F.ShowDialog(Me)
                If F.ModificheApplicate Then
                    AggiornaDimensioneArchivio()
                    CaricaElenco(True)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub AvviaVerificaZip(sender As Object, e As EventArgs)
        If InModifica Then Return
        Try
            If FinestraVerificaZip IsNot Nothing AndAlso Not FinestraVerificaZip.IsDisposed Then
                FinestraVerificaZip.Activate()
                Return
            End If
            FinestraVerificaZip = New Form_VerificaZip(CaricaCartelle())
            AddHandler FinestraVerificaZip.ApriCartella, AddressOf ApriCartellaDaVerifica
            FinestraVerificaZip.Show()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Function AggiornaZipLocali(AnnoScansione As Integer, Pubblicazione As Boolean, ByRef Tabella As DataTable) As Boolean
            Dim Dati As DataTable = CaricaCartelle()
            If AnnoScansione <> 0 Then
                Dim Filtrata As DataTable = Dati.Clone()
                For Each R As DataRow In Dati.Rows
                    If Convert.ToInt32(R("ANNO")) = AnnoScansione Then Filtrata.ImportRow(R)
                Next
                Dati = Filtrata
            End If
            Dim DaGenerare As DataTable = Dati.Clone()
            Dim Mancanti As Integer = 0
            Dim Obsoleti As Integer = 0
            Dim SenzaID As Integer = 0
            Dim StatiZip As New List(Of Integer)
            Using Attesa As New Form With {.Text = "Verifica ZIP locali", .ClientSize = New Size(420, 90), .StartPosition = FormStartPosition.CenterParent, .ControlBox = False, .FormBorderStyle = FormBorderStyle.FixedDialog}
                Dim Barra As New ProgressBar With {.Left = 15, .Top = 45, .Width = 390, .Maximum = Math.Max(1, Dati.Rows.Count)}
                Dim Stato As New Label With {.Left = 15, .Top = 15, .Width = 390, .Text = "Verifica ZIP in corso..."}
                Attesa.Controls.AddRange(New Control() {Stato, Barra})
                Dim Errore As Exception = Nothing
                AddHandler Attesa.Shown, Async Sub()
                    Try
                        Dim Progresso As IProgress(Of Integer) = New Progress(Of Integer)(Sub(N) 
                            If Not Attesa.IsDisposed Then Barra.Value = Math.Min(N, Barra.Maximum)
                        End Sub)
                        Await Task.Run(Sub()
                            Dim N As Integer = 0
                            For Each R As DataRow In Dati.Rows
                                If R.IsNull("ID_ZIP") Then
                                    SenzaID += 1
                                Else
                                    Dim Nome As String = Convert.ToInt64(R("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip"
                                    Dim Risultato As Integer = VerificaContenutoZip(Path.Combine(Gbl_PathMiniature, Nome), Path.Combine(Gbl_PathArchivio, R("FOLDER").ToString()))
                                    If Risultato <> 0 Then
                                        DaGenerare.ImportRow(R)
                                        StatiZip.Add(Risultato)
                                        If Risultato = 2 Then
                                            Mancanti += 1
                                        Else
                                            Obsoleti += 1
                                        End If
                                    End If
                                End If
                                N += 1
                                If N Mod 10 = 0 Then Progresso.Report(N)
                            Next
                        End Sub)
                    Catch ex As Exception
                        Errore = ex
                    Finally
                        Attesa.Close()
                    End Try
                End Sub
                Attesa.ShowDialog(Me)
                If Errore IsNot Nothing Then Throw Errore
            End Using
        If SenzaID > 0 Then
            MessageBox.Show("Cartelle senza ID_ZIP: " & SenzaID & ". Allineare il database prima di continuare.")
            Return False
        End If
        If Not Pubblicazione Then RegistroModifiche.RegistraZipDaRigenerare(DaGenerare)
        Dim Selezionati As DataTable = DaGenerare.Clone()
        If DaGenerare.Rows.Count > 0 Then
            Using F As New Form With {.Text = "Verifica ZIP locali", .ClientSize = New Size(920, 480), .MinimumSize = New Size(800, 350), .StartPosition = FormStartPosition.CenterParent}
                Dim Riepilogo As New Label With {.Text = "ZIP mancanti: " & Mancanti & "   |   ZIP da rigenerare: " & Obsoleti, .Dock = DockStyle.Top, .Height = 32}
                Dim Griglia As New DataGridView With {.Dock = DockStyle.Fill, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .RowHeadersVisible = False, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill}
                Griglia.Columns.Add(New DataGridViewCheckBoxColumn With {.Name = "Sel", .HeaderText = "Sel.", .FillWeight = 8})
                Griglia.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "ZIP", .ReadOnly = True, .FillWeight = 15})
                Griglia.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Cartella", .ReadOnly = True, .FillWeight = 52})
                Griglia.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Stato", .ReadOnly = True, .FillWeight = 25})
                For N As Integer = 0 To DaGenerare.Rows.Count - 1
                    Dim R As DataRow = DaGenerare.Rows(N)
                    Dim Indice As Integer = Griglia.Rows.Add(True, R("ID_ZIP").ToString() & ".zip", R("FOLDER").ToString(), If(StatiZip(N) = 2, "Mancante", "Non aggiornato / non verificabile"))
                    Griglia.Rows(Indice).Tag = R
                Next
                Dim Pulsanti As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .Height = 80, .WrapContents = True}
                Dim Tutti As New Button With {.Text = "Seleziona tutto", .AutoSize = True}
                Dim Nessuno As New Button With {.Text = "Deseleziona tutto", .AutoSize = True}
                Dim Genera As New Button With {.Text = "Rigenera selezionati", .AutoSize = True}
                Dim Salta As New Button With {.Text = "Prosegui senza rigenerare", .AutoSize = True}
                Dim Annulla As New Button With {.Text = "Annulla", .AutoSize = True, .DialogResult = DialogResult.Cancel}
                AddHandler Tutti.Click, Sub()
                    Griglia.EndEdit()
                    For Each Riga As DataGridViewRow In Griglia.Rows
                        Riga.Cells(0).Value = True
                    Next
                End Sub
                AddHandler Nessuno.Click, Sub()
                    Griglia.EndEdit()
                    For Each Riga As DataGridViewRow In Griglia.Rows
                        Riga.Cells(0).Value = False
                    Next
                End Sub
                AddHandler Genera.Click, Sub()
                    Griglia.EndEdit()
                    For Each Riga As DataGridViewRow In Griglia.Rows
                        If Convert.ToBoolean(Riga.Cells(0).Value) Then Selezionati.ImportRow(DirectCast(Riga.Tag, DataRow))
                    Next
                    F.DialogResult = DialogResult.OK
                End Sub
                AddHandler Salta.Click, Sub() F.DialogResult = DialogResult.OK
                Pulsanti.Controls.AddRange(New Control() {Tutti, Nessuno, Genera, Salta, Annulla})
                F.Controls.Add(Griglia)
                F.Controls.Add(Riepilogo)
                F.Controls.Add(Pulsanti)
                F.CancelButton = Annulla
                If F.ShowDialog(Me) <> DialogResult.OK Then Return False
            End Using
            End If
            If Selezionati.Rows.Count > 0 Then
                Using F As New Form_CreaMiniature(Selezionati, True)
                    F.ShowDialog(Me)
                End Using
                ' La scansione locale ricarica il catalogo dal database al termine.
                If Pubblicazione Then
                    AggiornaZipPresenti()
                    ApplicaFiltri(True)
                End If
            End If
            Dim Residui As New List(Of String)
            For Each R As DataRow In DaGenerare.Rows
                Dim Nome As String = Convert.ToInt64(R("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip"
                Dim Risultato As Integer = VerificaContenutoZip(Path.Combine(Gbl_PathMiniature, Nome), Path.Combine(Gbl_PathArchivio, R("FOLDER").ToString()))
                If Risultato <> 0 Then Residui.Add(Nome & " - " & R("FOLDER").ToString() & If(Risultato = 2, " (mancante)", " (non aggiornato / non verificabile)"))
            Next
            If Residui.Count > 0 Then
                If Not Pubblicazione Then
                    MessageBox.Show("ZIP ancora da aggiornare: " & Residui.Count & Environment.NewLine & String.Join(Environment.NewLine, Residui), "Riepilogo verifica ZIP", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return False
                End If
                If MessageBox.Show("ZIP ancora da aggiornare: " & Residui.Count & Environment.NewLine & String.Join(Environment.NewLine, Residui) & Environment.NewLine & "Pubblicare comunque?", "Riepilogo verifica ZIP", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return False
            End If
            Tabella = Dati
            Return True
    End Function

    Private Async Sub PreparaPubblicazioneAndroid(sender As Object, e As EventArgs)
        If InModifica Then Return
        Dim VoceMenu As ToolStripMenuItem = DirectCast(sender, ToolStripMenuItem)
        VoceMenu.Enabled = False
        Try
            If Not Directory.Exists(Gbl_PathArchivio) OrElse Not Directory.Exists(Gbl_PathMiniature) Then
                Throw New IOException("Verificare i percorsi ARCHIVIO e MINIATURE nel file INI.")
            End If
            Dim Dropbox As String = ReadINIString(Path.Combine(Gbl_app_path, "My_foto.ini"), "ANDROID", "PATH_DROPBOX", "")
            If String.IsNullOrWhiteSpace(Dropbox) OrElse Not Directory.Exists(Dropbox) Then
                Throw New IOException("Configurare [ANDROID] PATH_DROPBOX nel file My_foto.ini.")
            End If
            Dim AnnoPubblicazione As Integer
            Dim CopiaZip As Boolean
            Using F As New Form_AllineaDatabase(0, True)
                F.ShowDialog(Me)
                If F.ModificheApplicate Then
                    AggiornaDimensioneArchivio()
                    CaricaElenco(True)
                End If
                If Not F.ProntoPerPubblicazione Then Return
                AnnoPubblicazione = F.AnnoPubblicazione
                CopiaZip = F.CopiaZipPubblicazione
            End Using
            Dim Tabella As DataTable = Nothing
            If Not AggiornaZipLocali(AnnoPubblicazione, True, Tabella) Then Return
            If Not CopiaZip Then
                If MessageBox.Show("Gli ZIP non saranno copiati da MY_foto. Sincronizzarli con SyncBackFree prima di utilizzare il nuovo database su Android." & Environment.NewLine & "Pubblicare database e versione?", "Pubblicazione Android", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            End If
            Dim RigheDaCopiare As DataTable = If(CopiaZip AndAlso AnnoPubblicazione <> 0, Tabella, Tabella.Clone())
            Dim EsitoPubblicazione As String = ""
            Using Attesa As New Form With {.Text = "Pubblicazione Android", .ClientSize = New Size(480, 90), .StartPosition = FormStartPosition.CenterParent, .ControlBox = False, .FormBorderStyle = FormBorderStyle.FixedDialog}
                Dim Stato As New Label With {.Left = 15, .Top = 15, .Width = 450, .Height = 55, .Text = "Preparazione pubblicazione..."}
                Dim Barra As New ProgressBar With {.Left = 15, .Top = 65, .Width = 450, .Height = 18, .Maximum = RigheDaCopiare.Rows.Count + 3}
                Attesa.Controls.AddRange(New Control() {Stato, Barra})
                Dim Errore As Exception = Nothing
                AddHandler Attesa.Shown, Async Sub()
                    Try
                        Dim Progresso As IProgress(Of Integer) = New Progress(Of Integer)(Sub(N)
                            If Attesa.IsDisposed Then Return
                            Barra.Value = Math.Min(N, Barra.Maximum)
                            If N <= RigheDaCopiare.Rows.Count Then
                                Stato.Text = "Verifica e copia ZIP: " & N & " / " & RigheDaCopiare.Rows.Count
                            ElseIf N = RigheDaCopiare.Rows.Count + 1 Then
                                Stato.Text = "Creazione e verifica copia database..."
                            ElseIf N = RigheDaCopiare.Rows.Count + 2 Then
                                Stato.Text = "Pubblicazione database e versione..."
                            Else
                                Stato.Text = "Pubblicazione completata."
                            End If
                        End Sub)
                        EsitoPubblicazione = Await Task.Run(Function() PubblicaFileAndroid(Dropbox, RigheDaCopiare, CopiaZip, Progresso))
                    Catch ex As Exception
                        Errore = ex
                    Finally
                        Attesa.Close()
                    End Try
                End Sub
                Attesa.ShowDialog(Me)
                If Errore IsNot Nothing Then Throw Errore
            End Using
            MessageBox.Show(EsitoPubblicazione, "Pubblicazione Android")

        Catch ex As Exception
            MessageBox.Show(ex.Message, "Pubblica aggiornamento Android")
        Finally
            VoceMenu.Enabled = True
        End Try
    End Sub

    Private Function PubblicaFileAndroid(Destinazione As String, Tabella As DataTable, CopiaZip As Boolean, Progresso As IProgress(Of Integer)) As String
        Dim Radice As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Destinazione))
        Dim Origine As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Gbl_PathMiniature))
        Dim Archivio As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Gbl_PathArchivio))
        For Each P As String In New String() {Origine, Archivio}
            If String.Equals(Radice, P, StringComparison.OrdinalIgnoreCase) OrElse Radice.StartsWith(P & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) OrElse P.StartsWith(Radice & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Percorsi di pubblicazione sovrapposti.")
        Next
        Dim CartellaZip As String = Path.Combine(Radice, "Miniature")
        If CopiaZip AndAlso Not Directory.Exists(CartellaZip) Then Throw New DirectoryNotFoundException(CartellaZip)
        Dim DbDest As String = Path.Combine(Radice, "MY_foto.db")
        If String.Equals(Path.GetFullPath(Gbl_PathDatabase), DbDest, StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Database sorgente e destinazione coincidono.")
        Dim Manifest As String = Path.Combine(Radice, "My_foto_update.txt")
        Dim Suffisso As String = "." & Guid.NewGuid().ToString("N") & ".tmp"
        Dim DbTemp As String = DbDest & Suffisso
        Dim TxtTemp As String = Manifest & Suffisso
        Dim Copiati As Integer = 0
        Dim Mancanti As Integer = 0
        Dim Elaborati As Integer = 0
        Try
            For Each R As DataRow In Tabella.Rows
                If R.IsNull("ID_ZIP") Then Throw New IOException("Cartella senza ID_ZIP: " & R("FOLDER").ToString())
                Dim Nome As String = Convert.ToInt64(R("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip"
                Elaborati += 1
                Progresso.Report(Elaborati)
                Dim Sorgente As New FileInfo(Path.Combine(Origine, Nome))
                Dim Arrivo As New FileInfo(Path.Combine(CartellaZip, Nome))
                If Not Sorgente.Exists Then
                    Mancanti += 1
                    Continue For
                End If
                If Arrivo.Exists AndAlso Arrivo.Length = Sorgente.Length AndAlso Arrivo.LastWriteTimeUtc = Sorgente.LastWriteTimeUtc Then Continue For
                Dim Temp As String = Arrivo.FullName & Suffisso
                Try
                    File.Copy(Sorgente.FullName, Temp)
                    File.SetLastWriteTimeUtc(Temp, Sorgente.LastWriteTimeUtc)
                    File.Move(Temp, Arrivo.FullName, True)
                    Copiati += 1
                Finally
                    If File.Exists(Temp) Then File.Delete(Temp)
                End Try
            Next
            Progresso.Report(Tabella.Rows.Count + 1)
            Dim Impostazioni As New SqliteConnectionStringBuilder With {.DataSource = Gbl_PathDatabase, .Mode = SqliteOpenMode.ReadOnly, .Pooling = False}
            Dim ImpostazioniCopia As New SqliteConnectionStringBuilder With {.DataSource = DbTemp, .Mode = SqliteOpenMode.ReadWriteCreate, .Pooling = False}
            Using C As New SqliteConnection(Impostazioni.ToString()), D As New SqliteConnection(ImpostazioniCopia.ToString())
                C.Open()
                D.Open()
                C.BackupDatabase(D)
                Using Q = D.CreateCommand()
                    Q.CommandText = "PRAGMA journal_mode=DELETE"
                    Q.ExecuteScalar()
                    Q.CommandText = "PRAGMA integrity_check"
                    If Q.ExecuteScalar().ToString() <> "ok" Then Throw New IOException("Copia database non integra.")
                End Using
            End Using
            Dim Versione As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture)
            File.WriteAllText(TxtTemp, "VERSION=" & Versione & Environment.NewLine, New System.Text.UTF8Encoding(False))
            Progresso.Report(Tabella.Rows.Count + 2)
            File.Move(DbTemp, DbDest, True)
            File.Move(TxtTemp, Manifest, True)
            Progresso.Report(Tabella.Rows.Count + 3)
            Dim RiepilogoZip As String = If(CopiaZip, "ZIP copiati: " & Copiati & Environment.NewLine & "ZIP locali mancanti nell'anno: " & Mancanti, "ZIP: sincronizzazione demandata a SyncBackFree.")
            Return "Pubblicazione locale completata." & Environment.NewLine & RiepilogoZip & Environment.NewLine & "Versione: " & Versione & Environment.NewLine & "Attendere il completamento della sincronizzazione Dropbox."
        Finally
            If File.Exists(DbTemp) Then File.Delete(DbTemp)
            If File.Exists(TxtTemp) Then File.Delete(TxtTemp)
        End Try
    End Function

    Private Sub AvviaCreaMiniature(sender As Object, e As EventArgs)
        If InModifica Then Return
        If String.IsNullOrWhiteSpace(Gbl_PathMiniature) OrElse String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
            MessageBox.Show("Configurare PATH delle miniature e ARCHIVIO nel file INI.")
            Return
        End If
        Try
            Dim Tabella As DataTable = CaricaCartelle()
            Dim Selezionate As DataTable = Tabella.Clone()
            Dim Rigenera As Boolean
            Dim Dimensione As Integer
            Dim FileINI As String = Path.Combine(Gbl_app_path, "My_foto.ini")
            Dim DimensioneINI As Integer
            If Not Integer.TryParse(ReadINIString(FileINI, "MINIATURE", "SIZE", "200"), DimensioneINI) OrElse DimensioneINI < 1 OrElse DimensioneINI > 4096 Then
                Throw New IOException("Parametro MINIATURE SIZE non valido nel file INI.")
            End If
            Using F As New Form With {.Text = "Crea miniature", .ClientSize = New Size(570, 300), .StartPosition = FormStartPosition.CenterParent, .FormBorderStyle = FormBorderStyle.FixedDialog, .MaximizeBox = False, .MinimizeBox = False}
                Dim Tutto As New RadioButton With {.Text = "Intero archivio"}
                Dim Singolo As New RadioButton With {.Text = "Singolo anno", .Checked = True}
                Dim Anno As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList}
                Dim Anni As New SortedSet(Of Integer)(Comparer(Of Integer).Create(Function(A, B) B.CompareTo(A)))
                For Each R As DataRow In Tabella.Rows
                    Anni.Add(Convert.ToInt32(R("ANNO")))
                Next
                For Each A As Integer In Anni
                    Anno.Items.Add(A)
                Next
                If Anno.Items.Count > 0 Then
                    Anno.SelectedIndex = 0
                Else
                    Tutto.Checked = True
                    Anno.Enabled = False
                End If
                Tutto.SetBounds(15, 15, 180, 28)
                Singolo.SetBounds(15, 48, 180, 28)
                Anno.SetBounds(200, 48, 100, 28)
                AddHandler Singolo.CheckedChanged, Sub() Anno.Enabled = Singolo.Checked
                Dim Forza As New CheckBox With {.Text = "Rigenera anche gli ZIP già esistenti"}
                Forza.SetBounds(15, 88, 520, 28)
                Dim Etichetta As New Label With {.Text = "Risoluzione INI: " & DimensioneINI & " px (lato lungo)"}
                Etichetta.SetBounds(15, 125, 530, 24)
                Dim EtichettaDim As New Label With {.Text = "Risoluzione per questa operazione (px):"}
                EtichettaDim.SetBounds(15, 155, 330, 25)
                Dim Valore As New NumericUpDown With {.Minimum = 1, .Maximum = 4096, .Value = DimensioneINI}
                Valore.SetBounds(350, 152, 100, 28)
                Dim Info As New Label With {.Text = "Qualità JPEG: " & Gbl_MiniatureQuality & "% - Il file INI non sarà modificato."}
                Info.SetBounds(15, 190, 540, 25)
                Dim Avvia As New Button With {.Text = "Avvia", .DialogResult = DialogResult.OK}
                Avvia.SetBounds(330, 250, 105, 32)
                Dim Annulla As New Button With {.Text = "Annulla", .DialogResult = DialogResult.Cancel}
                Annulla.SetBounds(445, 250, 105, 32)
                F.Controls.AddRange(New Control() {Tutto, Singolo, Anno, Forza, Etichetta, EtichettaDim, Valore, Info, Avvia, Annulla})
                F.AcceptButton = Avvia
                F.CancelButton = Annulla
                If F.ShowDialog(Me) <> DialogResult.OK Then Return
                Rigenera = Forza.Checked
                Dimensione = CInt(Valore.Value)
                For Each R As DataRow In Tabella.Rows
                    If Tutto.Checked OrElse Convert.ToInt32(R("ANNO")) = Convert.ToInt32(Anno.SelectedItem) Then Selezionate.ImportRow(R)
                Next
            End Using
            If Selezionate.Rows.Count = 0 Then Return
            Using F As New Form_CreaMiniature(Selezionate, Rigenera, Dimensione)
                F.ShowDialog(Me)
            End Using
            AggiornaZipPresenti()
            ApplicaFiltri(True)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ApriEsploraFoto(sender As Object, e As EventArgs)
        If InModifica OrElse ArchivioCompleto Is Nothing Then Return
        Dim Percorsi As New List(Of String)
        Dim Titoli As New List(Of String)
        For Each R As DataRowView In ArchivioCompleto.DefaultView
            Percorsi.Add(Path.GetFullPath(Path.Combine(Gbl_PathArchivio, R("FOLDER").ToString())))
            Titoli.Add(R("ANNO").ToString() & " - " & R("TITOLO").ToString())
        Next
        If Percorsi.Count = 0 Then
            MessageBox.Show("Nessuna cartella da visualizzare.")
            Return
        End If
        Dim F As New Form_EsploraFoto()
        F.Prepara(Percorsi.ToArray(), Titoli.ToArray(), "Inclusi: " & String.Join("; ", Inclusi) & " | Esclusi: " & String.Join("; ", Esclusi))
        F.Show(Me)
    End Sub

    Private Sub CaricaPreferenzeVisualizzazione()
        Dim FileINI As String = Path.Combine(Gbl_app_path, "My_foto.ini")
        NascondiCell.Checked = ReadINIString(FileINI, "VISUALIZZAZIONE", "NASCONDI_CELL", "0") = "1"
        AnniCrescenti.Checked = ReadINIString(FileINI, "VISUALIZZAZIONE", "ANNI_CRESCENTI", "0") = "1"
        SoloDaCatalogare.Checked = ReadINIString(FileINI, "VISUALIZZAZIONE", "SOLO_DA_CATALOGARE", "0") = "1"
        PreferenzeCaricate = True
    End Sub

    Private Sub PreferenzeVisualizzazioneChanged(sender As Object, e As EventArgs)
        If Not PreferenzeCaricate Then Return
        Try
            Dim FileINI As String = Path.Combine(Gbl_app_path, "My_foto.ini")
            WriteINIString(FileINI, "VISUALIZZAZIONE", "NASCONDI_CELL", If(NascondiCell.Checked, "1", "0"), True)
            WriteINIString(FileINI, "VISUALIZZAZIONE", "ANNI_CRESCENTI", If(AnniCrescenti.Checked, "1", "0"), True)
            WriteINIString(FileINI, "VISUALIZZAZIONE", "SOLO_DA_CATALOGARE", If(SoloDaCatalogare.Checked, "1", "0"), True)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        ApplicaFiltri(True)
    End Sub

    Private Sub InizializzaFiltri()
        AltezzaBase = ClientSize.Height - 38
        AltezzaFiltriBase = PnlFiltri.Height - 38
        For Each C As Control In New Control() {PnlElenco, PnlDettaglio, PnlFoto, PnlStato}
            C.Top -= 38
        Next
        PnlFiltri.Height = AltezzaFiltriBase
        ClientSize = New Size(ClientSize.Width, AltezzaBase)
        For Each C As CheckBox In New CheckBox() {NascondiCell, AnniCrescenti, SoloDaCatalogare}
            AddHandler C.CheckedChanged, AddressOf PreferenzeVisualizzazioneChanged
        Next
        AddHandler Advanced.CheckedChanged, Sub()
                                                Dim Delta As Integer = If(Advanced.Checked, 38, 0)
                                                Dim Spostamento As Integer = AltezzaFiltriBase + Delta - PnlFiltri.Height
                                                PnlFiltri.Height = AltezzaFiltriBase + Delta
                                                For Each C As Control In New Control() {PnlElenco, PnlDettaglio, PnlFoto, PnlStato}
                                                    C.Top += Spostamento
                                                Next
                                                ClientSize = New Size(ClientSize.Width, AltezzaBase + Delta)
                                                LAl.Visible = Advanced.Checked
                                                AggiornaAdvanced()
                                                ApplicaFiltri()
                                            End Sub
        AddHandler BtnInclusi.Click, Sub() SelezionaTagFiltro(Inclusi, CercaInclusi)
        AddHandler BtnEsclusi.Click, Sub() SelezionaTagFiltro(Esclusi, CercaEsclusi)
        AddHandler ModoOR.CheckedChanged, Sub() ApplicaFiltri()
        AddHandler Periodo.CheckedChanged, Sub()
                                              AggiornaAdvanced()
                                              ApplicaFiltri()
                                          End Sub
        AddHandler NoteFiltro.CheckedChanged, Sub()
                                                 AggiornaAdvanced()
                                                 ApplicaFiltri()
                                             End Sub
        AddHandler Dal.SelectedIndexChanged, Sub() ApplicaFiltri()
        AddHandler Al.SelectedIndexChanged, Sub() ApplicaFiltri()
        AddHandler TestoNote.TextChanged, Sub()
                                             TimerFiltri.Stop()
                                             TimerFiltri.Start()
                                         End Sub
        AddHandler TimerFiltri.Tick, Sub()
                                        TimerFiltri.Stop()
                                        ApplicaFiltri()
                                    End Sub
        AddHandler ResetFiltri.Click, Sub()
                                         Inclusi.Clear()
                                         Esclusi.Clear()
                                         CercaInclusi.Clear()
                                         CercaEsclusi.Clear()
                                         ModoOR.Checked = False
                                         Periodo.Checked = False
                                         NoteFiltro.Checked = False
                                         TestoNote.Clear()
                                         Advanced.Checked = False
                                         CaricaAnniFiltro()
                                         ApplicaFiltri()
                                     End Sub
        LAl.Visible = False
        InizializzaSuggerimentiRicerca()
        AggiornaAdvanced()
    End Sub

    Private Sub CollegaColoriFuoco(Contenitore As Control)
        For Each C As Control In Contenitore.Controls
            Dim T As TextBox = TryCast(C, TextBox)
            If T IsNot Nothing Then
                AddHandler T.Enter, AddressOf CampoEntra
                AddHandler T.Leave, AddressOf CampoEsce
            End If
            If C.HasChildren Then CollegaColoriFuoco(C)
        Next
    End Sub

    Private Sub CampoEntra(sender As Object, e As EventArgs)
        Dim T As TextBox = DirectCast(sender, TextBox)
        If T.ReadOnly OrElse Not T.Enabled Then Return
        If Not ColoriFuoco.ContainsKey(T) Then ColoriFuoco.Add(T, T.BackColor)
        T.BackColor = Color.LightYellow
    End Sub

    Private Sub CampoEsce(sender As Object, e As EventArgs)
        Dim T As TextBox = DirectCast(sender, TextBox)
        Dim Colore As Color
        If ColoriFuoco.TryGetValue(T, Colore) Then
            T.BackColor = Colore
            ColoriFuoco.Remove(T)
        End If
    End Sub

    Private Sub InizializzaSuggerimentiRicerca()
        SuggerimentiRicerca.Visible = False
        SuggerimentiRicerca.IntegralHeight = False
        SuggerimentiRicerca.Height = 150
        Controls.Add(SuggerimentiRicerca)
        For Each T As TextBox In New TextBox() {CercaInclusi, CercaEsclusi}
            AddHandler T.Enter, Sub(o, e)
                                    Dim Nuovo As TextBox = DirectCast(o, TextBox)
                                    If CampoRicercaAttivo IsNot Nothing AndAlso CampoRicercaAttivo IsNot Nuovo Then ConfermaTagRicerca(CampoRicercaAttivo)
                                    CampoRicercaAttivo = Nuovo
                                End Sub
            AddHandler T.TextChanged, AddressOf RicercaTag_TextChanged
            AddHandler T.KeyDown, AddressOf RicercaTag_KeyDown
            AddHandler T.Leave, AddressOf RicercaTag_Leave
        Next
        AddHandler SuggerimentiRicerca.MouseClick, Sub(o, e)
                                                       If SuggerimentiRicerca.IndexFromPoint(e.Location) >= 0 Then ApplicaSuggerimentoRicerca()
                                                   End Sub
        AddHandler SuggerimentiRicerca.KeyDown, Sub(o, e)
                                                   If e.KeyCode = Keys.Enter Then
                                                       ApplicaSuggerimentoRicerca()
                                                       e.SuppressKeyPress = True
                                                   ElseIf e.KeyCode = Keys.Escape Then
                                                       SuggerimentiRicerca.Visible = False
                                                       If CampoRicercaAttivo IsNot Nothing Then CampoRicercaAttivo.Focus()
                                                       e.SuppressKeyPress = True
                                                   End If
                                               End Sub

    End Sub

    Private Sub LimitiRicercaTag(T As TextBox, ByRef Inizio As Integer, ByRef Fine As Integer)
        Inizio = T.SelectionStart
        Fine = Inizio
        While Inizio > 0 AndAlso T.Text(Inizio - 1) <> ";"c AndAlso T.Text(Inizio - 1) <> ","c
            Inizio -= 1
        End While
        While Fine < T.TextLength AndAlso T.Text(Fine) <> ";"c AndAlso T.Text(Fine) <> ","c
            Fine += 1
        End While
    End Sub

    Private Sub RicercaTag_TextChanged(sender As Object, e As EventArgs)
        If BloccoSuggerimentiRicerca Then Return
        Dim T As TextBox = DirectCast(sender, TextBox)
        AggiornaTagConfermati(T)
        If Not T.Focused Then Return
        CampoRicercaAttivo = T
        Dim Inizio As Integer
        Dim Fine As Integer
        LimitiRicercaTag(T, Inizio, Fine)
        Dim Cerca As String = T.Text.Substring(Inizio, Fine - Inizio).Trim()
        SuggerimentiRicerca.Items.Clear()
        If Cerca.Length >= 2 Then
            For Each Coppia In DizionarioTag()
                If Coppia.Key.Contains(Cerca, StringComparison.OrdinalIgnoreCase) AndAlso Coppia.Key <> Cerca Then
                    SuggerimentiRicerca.Items.Add(Coppia.Key)
                End If
            Next
        End If
        SuggerimentiRicerca.Visible = SuggerimentiRicerca.Items.Count > 0
        If SuggerimentiRicerca.Visible Then
            SuggerimentiRicerca.Location = PointToClient(T.PointToScreen(New Point(0, T.Height)))
            SuggerimentiRicerca.Width = T.Width
            SuggerimentiRicerca.BringToFront()
            SuggerimentiRicerca.SelectedIndex = 0
        End If
    End Sub

    Private Sub AggiornaTagConfermati(T As TextBox)
        Dim Esistenti = DizionarioTag()
        Dim Destinazione = If(T Is CercaInclusi, Inclusi, Esclusi)
        Dim Nuovi As New HashSet(Of String)(StringComparer.Ordinal)
        For Each Tag As String In SeparaTag(T.Text)
            If Esistenti.ContainsKey(Tag) Then Nuovi.Add(Tag)
        Next
        If Destinazione.SetEquals(Nuovi) Then Return
        Destinazione.Clear()
        Destinazione.UnionWith(Nuovi)
        ApplicaFiltri()
    End Sub

    Private Sub ConfermaTagRicerca(T As TextBox)
        SuggerimentiRicerca.Visible = False
        AggiornaTagConfermati(T)
        Dim Destinazione = If(T Is CercaInclusi, Inclusi, Esclusi)
        BloccoSuggerimentiRicerca = True
        Try
            T.Text = String.Join(";", Destinazione)
            T.SelectionStart = T.TextLength
        Finally
            BloccoSuggerimentiRicerca = False
        End Try
    End Sub

    Private Sub RicercaTag_Leave(sender As Object, e As EventArgs)
        Dim T As TextBox = DirectCast(sender, TextBox)
        If IsDisposed OrElse Not IsHandleCreated Then Return
        BeginInvoke(New Action(Sub()
                                   If IsDisposed OrElse T.Focused OrElse SuggerimentiRicerca.Focused Then Return
                                   If CampoRicercaAttivo Is T Then ConfermaTagRicerca(T)
                               End Sub))
    End Sub

    Private Sub RicercaTag_KeyDown(sender As Object, e As KeyEventArgs)
        Dim T As TextBox = DirectCast(sender, TextBox)
        Select Case e.KeyCode
            Case Keys.Down
                If Not SuggerimentiRicerca.Visible Then Return
                SuggerimentiRicerca.SelectedIndex = Math.Min(SuggerimentiRicerca.Items.Count - 1, SuggerimentiRicerca.SelectedIndex + 1)
            Case Keys.Up
                If Not SuggerimentiRicerca.Visible Then Return
                SuggerimentiRicerca.SelectedIndex = Math.Max(0, SuggerimentiRicerca.SelectedIndex - 1)
            Case Keys.Enter
                If SuggerimentiRicerca.Visible Then
                    ApplicaSuggerimentoRicerca()
                Else
                    ConfermaTagRicerca(T)
                    T.AppendText(";")
                End If
            Case Keys.Escape
                SuggerimentiRicerca.Visible = False
            Case Else
                Return
        End Select
        e.SuppressKeyPress = True
    End Sub

    Private Sub ApplicaSuggerimentoRicerca()
        Dim T As TextBox = CampoRicercaAttivo
        If T Is Nothing OrElse SuggerimentiRicerca.SelectedItem Is Nothing Then Return
        Dim Inizio As Integer
        Dim Fine As Integer
        LimitiRicercaTag(T, Inizio, Fine)
        Dim Tag As String = CStr(SuggerimentiRicerca.SelectedItem)
        Dim Dopo As String = T.Text.Substring(Fine)
        If Dopo = "" Then Dopo = ";"
        BloccoSuggerimentiRicerca = True
        Try
            T.Text = T.Text.Substring(0, Inizio) & Tag & Dopo
            T.Focus()
            T.SelectionStart = Math.Min(T.TextLength, Inizio + Tag.Length + 1)
            SuggerimentiRicerca.Visible = False
        Finally
            BloccoSuggerimentiRicerca = False
        End Try
        AggiornaTagConfermati(T)
    End Sub

    Private Sub AggiornaAdvanced()
        For Each C As Control In New Control() {Periodo, Dal, Al, NoteFiltro, TestoNote}
            C.Visible = Advanced.Checked
        Next
        Dal.Enabled = Periodo.Checked
        Al.Enabled = Periodo.Checked
        TestoNote.Enabled = NoteFiltro.Checked
    End Sub

    Private Sub CaricaAnniFiltro(Optional MantieniPosizione As Boolean = False)
        Dim DalPrima As Object = Dal.SelectedItem
        Dim AlPrima As Object = Al.SelectedItem
        AggiornaFiltri = True
        Try
            Dim Anni As New SortedSet(Of Integer)
            For Each R As DataRow In ArchivioCompleto.Rows
                Anni.Add(Convert.ToInt32(R("ANNO")))
            Next
            Dal.Items.Clear()
            Al.Items.Clear()
            For Each A As Integer In Anni
                Dal.Items.Add(A)
                Al.Items.Add(A)
            Next
            If Anni.Count > 0 Then
                Dal.SelectedIndex = 0
                Al.SelectedIndex = Al.Items.Count - 1
                If MantieniPosizione Then
                    If DalPrima IsNot Nothing AndAlso Dal.Items.Contains(DalPrima) Then Dal.SelectedItem = DalPrima
                    If AlPrima IsNot Nothing AndAlso Al.Items.Contains(AlPrima) Then Al.SelectedItem = AlPrima
                End If
            End If
        Finally
            AggiornaFiltri = False
        End Try
    End Sub

    Private Sub SelezionaTagFiltro(Scelti As HashSet(Of String), Campo As TextBox)
        ConfermaTagRicerca(Campo)
        Dim Tags = DizionarioTag()
        Dim Temporanei As New HashSet(Of String)(Scelti, StringComparer.Ordinal)
        Using F As New Form With {.Text = "Seleziona tag", .ClientSize = New Size(420, 440), .StartPosition = FormStartPosition.CenterParent}
            Dim Cerca As New TextBox With {.Location = New Point(10, 10), .Width = 400, .CharacterCasing = CharacterCasing.Upper}
            Dim Lista As New CheckedListBox With {.Location = New Point(10, 42), .Size = New Size(400, 350), .CheckOnClick = True}
            Dim OK As New Button With {.Text = "Applica", .Location = New Point(240, 400), .DialogResult = DialogResult.OK}
            Dim Annulla As New Button With {.Text = "Annulla", .Location = New Point(325, 400), .DialogResult = DialogResult.Cancel}
            Dim Nomi As New List(Of String)
            Dim Caricamento As Boolean
            Dim Aggiorna As Action = Sub()
                                         Caricamento = True
                                         Lista.Items.Clear()
                                         Nomi.Clear()
                                         For Each T In Tags
                                             If T.Key.Contains(Cerca.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then
                                                 Nomi.Add(T.Key)
                                                 Lista.Items.Add(T.Key & " (" & T.Value.ToString() & ")", Temporanei.Contains(T.Key))
                                             End If
                                         Next
                                         Caricamento = False
                                     End Sub
            AddHandler Lista.ItemCheck, Sub(o, e)
                                           If Caricamento Then Return
                                           If e.NewValue = CheckState.Checked Then
                                               Temporanei.Add(Nomi(e.Index))
                                           Else
                                               Temporanei.Remove(Nomi(e.Index))
                                           End If
                                       End Sub
            AddHandler Cerca.TextChanged, Sub() Aggiorna()
            F.Controls.AddRange(New Control() {Cerca, Lista, OK, Annulla})
            CollegaColoriFuoco(F)
            F.AcceptButton = OK
            F.CancelButton = Annulla
            Aggiorna()
            If F.ShowDialog(Me) <> DialogResult.OK Then Return
        End Using
        Scelti.Clear()
        Scelti.UnionWith(Temporanei)
        Campo.Text = String.Join(";", Scelti)
        ApplicaFiltri()
    End Sub

    Private Sub ApplicaFiltri(Optional MantieniPosizione As Boolean = False, Optional ForzaRicaricaFoto As Boolean = False)
        If AggiornaFiltri OrElse InModifica OrElse ArchivioCompleto Is Nothing Then Return
        Dim Espansi As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim IDSelezionato As Long = -1
        Dim AnnoSelezionato As Integer = -1
        Dim Successivi As New List(Of Long)
        Dim Precedenti As New List(Of Long)
        Dim ChiaveSuperiore As String = ""
        If MantieniPosizione Then
            If RigaCorrente IsNot Nothing Then
                IDSelezionato = Convert.ToInt64(RigaCorrente("ID"))
                AnnoSelezionato = Convert.ToInt32(RigaCorrente("ANNO"))
            End If
            Dim Trovato As Boolean = False
            For Each N As TreeNode In TuttiNodi(TrvCartelle.Nodes)
                If N.IsExpanded Then Espansi.Add(N.Name)
                Dim R As DataRow = TryCast(N.Tag, DataRow)
                If R Is Nothing Then Continue For
                Dim ID As Long = Convert.ToInt64(R("ID"))
                If ID = IDSelezionato Then
                    Trovato = True
                ElseIf Trovato Then
                    Successivi.Add(ID)
                Else
                    Precedenti.Insert(0, ID)
                End If
            Next
            If TrvCartelle.TopNode IsNot Nothing Then ChiaveSuperiore = TrvCartelle.TopNode.Name
        End If
        Dim Righe As New List(Of DataRow)
        Dim Vista As DataView = ArchivioCompleto.DefaultView
        Dim IDs As New List(Of String)
        For Each R As DataRow In ArchivioCompleto.Rows
            If Not R.IsNull("PRESENTE") AndAlso Convert.ToInt64(R("PRESENTE")) = 0 Then Continue For
            If NascondiCell.Checked AndAlso String.Equals(R("ORIGINE").ToString(), "CELL", StringComparison.OrdinalIgnoreCase) Then Continue For
            If SoloZipMancanti.Checked AndAlso StatoZip(R) = "" Then Continue For
            If SoloDaCatalogare.Checked AndAlso Not R.IsNull("CATALOGATO") AndAlso Convert.ToInt64(R("CATALOGATO")) = 1 Then Continue For
            Dim Tags As New HashSet(Of String)(SeparaTag(R("TAG").ToString()), StringComparer.Ordinal)
            If Inclusi.Count > 0 Then
                If ModoOR.Checked Then
                    If Not Tags.Overlaps(Inclusi) Then Continue For
                Else
                    If Not Inclusi.IsSubsetOf(Tags) Then Continue For
                End If
            End If
            If Tags.Overlaps(Esclusi) Then Continue For
            If Advanced.Checked AndAlso Periodo.Checked AndAlso Dal.SelectedItem IsNot Nothing AndAlso Al.SelectedItem IsNot Nothing Then
                Dim A As Integer = Convert.ToInt32(R("ANNO"))
                Dim Minimo As Integer = Convert.ToInt32(Dal.SelectedItem)
                Dim Massimo As Integer = Convert.ToInt32(Al.SelectedItem)
                If A < Minimo OrElse A > Massimo Then Continue For
            End If
            If Advanced.Checked AndAlso NoteFiltro.Checked AndAlso Not R("NOTE").ToString().Contains(TestoNote.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then Continue For
            Righe.Add(R)
            IDs.Add(Convert.ToInt64(R("ID")).ToString(System.Globalization.CultureInfo.InvariantCulture))
        Next
        Dim RicercaAttiva As Boolean = Inclusi.Count > 0 OrElse Esclusi.Count > 0 OrElse
            (Advanced.Checked AndAlso Periodo.Checked) OrElse
            (Advanced.Checked AndAlso NoteFiltro.Checked AndAlso TestoNote.Text.Trim() <> "")
        Dim PrimaRiga As DataRow = Nothing
        AggiornaFiltri = True
        Try
            Vista.Sort = If(AnniCrescenti.Checked, "ANNO ASC, ORDINE_CELL ASC, TITOLO ASC", "ANNO DESC, ORDINE_CELL ASC, TITOLO ASC")
            Vista.RowFilter = If(IDs.Count = 0, "1 = 0", "ID IN (" & String.Join(",", IDs) & ")")
            If DgvCartelle.DataSource IsNot Vista Then DgvCartelle.DataSource = Vista
            DgvCartelle.ClearSelection()
            DgvCartelle.CurrentCell = Nothing
            Righe.Clear()
            For Each RV As DataRowView In Vista
                Righe.Add(RV.Row)
            Next
            CaricaAlbero(Righe)
            ContaRisultati(Righe)
            Dim NodoScelto As TreeNode = Nothing
            Dim NodoSuperiore As TreeNode = Nothing
            Dim Nodi As New Dictionary(Of Long, TreeNode)
            For Each N As TreeNode In TuttiNodi(TrvCartelle.Nodes)
                If MantieniPosizione AndAlso Espansi.Contains(N.Name) Then N.Expand()
                If MantieniPosizione AndAlso String.Equals(N.Name, ChiaveSuperiore, StringComparison.OrdinalIgnoreCase) Then NodoSuperiore = N
                Dim R As DataRow = TryCast(N.Tag, DataRow)
                If R Is Nothing Then Continue For
                Dim ID As Long = Convert.ToInt64(R("ID"))
                Nodi.Add(ID, N)
                If MantieniPosizione AndAlso ID = IDSelezionato Then NodoScelto = N
                If Not MantieniPosizione AndAlso RicercaAttiva AndAlso NodoScelto Is Nothing Then NodoScelto = N
            Next
            If Not MantieniPosizione AndAlso RicercaAttiva Then TrvCartelle.ExpandAll()
            If MantieniPosizione AndAlso NodoScelto Is Nothing AndAlso IDSelezionato >= 0 AndAlso (SoloDaCatalogare.Checked OrElse SoloZipMancanti.Checked) Then
                Dim Candidati As New List(Of Long)(Successivi)
                Candidati.AddRange(Precedenti)
                For Each ID As Long In Candidati
                    Dim N As TreeNode = Nothing
                    If Nodi.TryGetValue(ID, N) AndAlso Convert.ToInt32(DirectCast(N.Tag, DataRow)("ANNO")) = AnnoSelezionato Then
                        NodoScelto = N
                        Exit For
                    End If
                Next
                If NodoScelto Is Nothing Then
                    For Each ID As Long In Candidati
                        If Nodi.TryGetValue(ID, NodoScelto) Then Exit For
                    Next
                End If
                If NodoScelto Is Nothing AndAlso Nodi.Count > 0 Then NodoScelto = Nodi.Values.First()
            End If
            If NodoScelto IsNot Nothing Then
                TrvCartelle.SelectedNode = NodoScelto
                NodoScelto.EnsureVisible()
                PrimaRiga = DirectCast(NodoScelto.Tag, DataRow)
                For Each RigaGriglia As DataGridViewRow In DgvCartelle.Rows
                    Dim RigaVista As DataRowView = TryCast(RigaGriglia.DataBoundItem, DataRowView)
                    If RigaVista IsNot Nothing AndAlso RigaVista.Row Is PrimaRiga Then
                        DgvCartelle.CurrentCell = RigaGriglia.Cells(0)
                        RigaGriglia.Selected = True
                        Exit For
                    End If
                Next
            End If
            If NodoSuperiore IsNot Nothing AndAlso (NodoSuperiore.Parent Is Nothing OrElse NodoSuperiore.Parent.IsExpanded) Then TrvCartelle.TopNode = NodoSuperiore
        Finally
            AggiornaFiltri = False
        End Try
        VisualizzaDettaglio(PrimaRiga, ForzaRicaricaFoto)
    End Sub

    Private Sub ContaRisultati(Righe As List(Of DataRow))

        Dim TotFoto As Long = 0
        Dim TotCatalogate As Integer = 0

        For Each Riga As DataRow In Righe
            If Not Riga.IsNull("TOT_FOTO") Then
                TotFoto += Convert.ToInt64(Riga("TOT_FOTO"))
            End If
            If Not Riga.IsNull("CATALOGATO") Then
                If Convert.ToInt64(Riga("CATALOGATO")) = 1 Then
                    TotCatalogate += 1
                End If
            End If
        Next

        StatoCartelle.Text = "Cartelle: " & Righe.Count.ToString("N0")
        StatoFoto.Text = "Foto: " & TotFoto.ToString("N0")
        StatoCatalogate.Text = "Catalogate: " & TotCatalogate.ToString("N0")

    End Sub

    Private ReadOnly ZipPresenti As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    Private Sub AggiornaZipPresenti()
        ZipPresenti.Clear()
        If String.IsNullOrWhiteSpace(Gbl_PathMiniature) OrElse Not Directory.Exists(Gbl_PathMiniature) Then Return
        Try
            For Each Nome As String In Directory.EnumerateFiles(Gbl_PathMiniature, "*.zip")
                ZipPresenti.Add(Path.GetFileName(Nome))
            Next
        Catch ex As IOException
            ZipPresenti.Clear()
        Catch ex As UnauthorizedAccessException
            ZipPresenti.Clear()
        End Try
    End Sub

    Private VersioneVerificaZip As Integer

    Private Async Sub VerificaZipDettaglio(Riga As DataRow)
        VersioneVerificaZip += 1
        Dim Versione As Integer = VersioneVerificaZip
        LblZip.Visible = Riga IsNot Nothing
        If Riga Is Nothing Then
            LblZip.Text = ""
            Return
        End If

        Dim Identificativo As String = If(Riga.IsNull("ID_ZIP"), "—", Riga("ID_ZIP").ToString())
        Dim Testo As String = "ID_ZIP: " & Identificativo
        LblZip.Text = Testo & "  …"
        LblZip.ForeColor = Color.DimGray
        If Riga.IsNull("ID_ZIP") Then
            LblZip.Text = Testo & "  ✗"
            LblZip.ForeColor = Color.Red
            Return
        End If

        Dim NomeZip As String = Convert.ToInt64(Riga("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip"
        Dim Folder As String = Riga("FOLDER").ToString()
        Dim PercorsoZip As String = Path.Combine(Gbl_PathMiniature, NomeZip)
        Dim PercorsoOriginali As String = Path.Combine(Gbl_PathArchivio, Folder)
        Dim Esito As Integer = Await Task.Run(Function() VerificaContenutoZip(PercorsoZip, PercorsoOriginali))

        If IsDisposed OrElse Versione <> VersioneVerificaZip Then Return
        Select Case Esito
            Case 0
                LblZip.Text = Testo & "  ✓"
                LblZip.ForeColor = Color.ForestGreen
            Case 1
                LblZip.Text = Testo & "  ⚠"
                LblZip.ForeColor = Color.DarkOrange
            Case Else
                LblZip.Text = Testo & "  ✗"
                LblZip.ForeColor = Color.Red
        End Select
    End Sub

    Public Shared Function VerificaContenutoZip(PercorsoZip As String, PercorsoOriginali As String) As Integer
        ' 0 = corrispondente; 1 = diverso o non verificabile; 2 = assente.
        If Not File.Exists(PercorsoZip) Then Return 2
        Try
            Dim DataZip As DateTime = File.GetLastWriteTimeUtc(PercorsoZip)
            Dim Attesi As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each Nome As String In ElencoFotoPerZip(PercorsoOriginali)
                If File.GetLastWriteTimeUtc(Nome) > DataZip Then Return 1
                Attesi.Add(Path.GetFileName(Nome) & ".jpg")
            Next
            Using Zip As System.IO.Compression.ZipArchive = System.IO.Compression.ZipFile.OpenRead(PercorsoZip)
                Dim Presenti As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                For Each Voce As System.IO.Compression.ZipArchiveEntry In Zip.Entries
                    If Not Presenti.Add(Voce.FullName) Then Return 1
                Next
                Return If(Attesi.SetEquals(Presenti), 0, 1)
            End Using
        Catch ex As Exception
            Return 1
        End Try
    End Function

    Private Sub SoloZipMancanti_CheckedChanged(sender As Object, e As EventArgs) Handles SoloZipMancanti.CheckedChanged
        If ArchivioCompleto Is Nothing Then Return
        AggiornaZipPresenti()
        ApplicaFiltri(True)
    End Sub

    Private Function StatoZip(Riga As DataRow) As String
        If Riga Is Nothing Then Return ""
        If Riga.IsNull("ID_ZIP") Then Return "ZIP non associato"
        Dim Nome As String = Convert.ToInt64(Riga("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip"
        Return If(ZipPresenti.Contains(Nome), "", "ZIP mancante")
    End Function

    Private Sub InizializzaIconeAlbero()
        IconeAlbero = New ImageList With {
            .ImageSize = New Size(24, 16),
            .ColorDepth = ColorDepth.Depth32Bit
        }
        For Each Cell As Boolean In New Boolean() {False, True}
            For Each Stato As String In New String() {"NON_CATALOGATA", "PARZIALE", "COMPLETA", "COMPLETA_SENZA_IMMAGINI"}
                For Each ZipMancante As Boolean In New Boolean() {False, True}
                    Dim Chiave As String = If(Cell, "CELL_", "") & Stato & If(ZipMancante, "_ZIP_MANCANTE", "")
                    Dim Immagine As New Bitmap(24, 16)
                    Using G As Graphics = Graphics.FromImage(Immagine)
                        G.Clear(Color.Transparent)
                        G.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias
                        If Cell Then
                            Using P As New Pen(Color.FromArgb(57, 122, 197), 1.5F)
                                G.DrawRectangle(P, 1, 2, 6, 11)
                                G.DrawLine(P, 3, 11, 5, 11)
                            End Using
                        End If
                        If Stato = "COMPLETA" OrElse Stato = "COMPLETA_SENZA_IMMAGINI" Then
                            Dim ColoreSpunta As Color = If(Stato = "COMPLETA", Color.FromArgb(39, 155, 72), Color.FromArgb(36, 117, 208))
                            Using P As New Pen(ColoreSpunta, 2.2F)
                                G.DrawLines(P, New Point() {New Point(10, 8), New Point(13, 11), New Point(19, 4)})
                            End Using
                        ElseIf Stato = "PARZIALE" Then
                            Using P As New Pen(Color.FromArgb(225, 145, 15), 1.5F)
                                G.DrawEllipse(P, 10, 3, 9, 9)
                                Using B As New SolidBrush(P.Color)
                                    G.FillPie(B, 10, 3, 9, 9, -90, 180)
                                End Using
                            End Using
                        End If
                        If ZipMancante Then G.FillEllipse(Brushes.Red, 19, 0, 5, 5)
                    End Using
                    IconeAlbero.Images.Add(Chiave, Immagine)
                Next
            Next
        Next
        IconeAlbero.Images.Add("VUOTA", New Bitmap(24, 16))
        TrvCartelle.ImageList = IconeAlbero
        TrvCartelle.ImageKey = "VUOTA"
        TrvCartelle.SelectedImageKey = "VUOTA"
    End Sub

    Private Function AppartieneRamoCell(Riga As DataRow) As Boolean
        Dim PartiFolder As String() = Riga("FOLDER").ToString().Split(New Char() {"\"c, "/"c}, StringSplitOptions.RemoveEmptyEntries)
        Return PartiFolder.Length >= 2 AndAlso String.Equals(PartiFolder(1), "CELL", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Iterator Function TuttiNodi(Nodi As TreeNodeCollection) As IEnumerable(Of TreeNode)
        For Each Nodo As TreeNode In Nodi
            Yield Nodo
            For Each Figlio As TreeNode In TuttiNodi(Nodo.Nodes)
                Yield Figlio
            Next
        Next
    End Function

    Private Function PercorsoAlbero(Riga As DataRow) As String
        Return Riga("FOLDER").ToString().Replace("/"c, "\"c).TrimEnd("\"c)
    End Function

    Private Function PrefissoCatalogazione(Totale As Integer, Catalogate As Integer) As String
        If Totale > 0 AndAlso Totale = Catalogate Then Return "✓ "
        If Catalogate > 0 Then Return "◐ "
        Return ""
    End Function

    Private Sub CaricaAlbero(Righe As IEnumerable(Of DataRow))
        TrvCartelle.BeginUpdate()
        Try
            TrvCartelle.Nodes.Clear()
            Dim Totali As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim Fatte As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            Dim ConImmagini As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
            For Each Riga As DataRow In ArchivioCompleto.Rows
                If Not Riga.IsNull("PRESENTE") AndAlso Convert.ToInt64(Riga("PRESENTE")) = 0 Then Continue For
                Dim Parti = PercorsoAlbero(Riga).Split("\"c)
                Dim Chiave As String = ""
                For Each Parte As String In Parti
                    Chiave = If(Chiave = "", Parte, Chiave & "\" & Parte)
                    If Not Totali.ContainsKey(Chiave) Then
                        Totali.Add(Chiave, 0)
                        Fatte.Add(Chiave, 0)
                        ConImmagini.Add(Chiave, 0)
                    End If
                    Totali(Chiave) += 1
                    If Not Riga.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Riga("CATALOGATO")) = 1 Then
                        Fatte(Chiave) += 1
                        If Not String.IsNullOrWhiteSpace(Riga("PICTURES").ToString()) Then ConImmagini(Chiave) += 1
                    End If
                Next
            Next
            Dim Anni As New Dictionary(Of Integer, TreeNode)
            Dim Mappa As New Dictionary(Of String, TreeNode)(StringComparer.OrdinalIgnoreCase)
            For Each Riga As DataRow In Righe.OrderBy(Function(R) If(AnniCrescenti.Checked, Convert.ToInt32(R("ANNO")), -Convert.ToInt32(R("ANNO")))).ThenBy(Function(R) If(AppartieneRamoCell(R), 1, 0)).ThenBy(Function(R) PercorsoAlbero(R), StringComparer.OrdinalIgnoreCase)
                Dim Anno As Integer = Convert.ToInt32(Riga("ANNO"))
                Dim NodoAnno As TreeNode = Nothing
                If Not Anni.TryGetValue(Anno, NodoAnno) Then
                    NodoAnno = TrvCartelle.Nodes.Add(Anno.ToString(), Anno.ToString())
                    NodoAnno.Tag = Anno
                    NodoAnno.ImageKey = "VUOTA"
                    NodoAnno.SelectedImageKey = "VUOTA"
                    Anni.Add(Anno, NodoAnno)
                End If
                Dim Chiave As String = PercorsoAlbero(Riga)
                Dim Nodo As TreeNode = Nothing
                Dim Parti = Chiave.Split("\"c)
                Dim Padre As TreeNode = NodoAnno
                Dim Parziale As String = Parti(0)
                Dim PrimoLivello As Integer = 1
                If AppartieneRamoCell(Riga) AndAlso Parti.Length > 2 Then
                    Parziale &= "\" & Parti(1)
                    PrimoLivello = 2
                End If
                For I As Integer = PrimoLivello To Parti.Length - 1
                    Parziale &= "\" & Parti(I)
                    If Not Mappa.TryGetValue(Parziale, Nodo) Then
                        Nodo = Padre.Nodes.Add(Parziale, Parti(I))
                        Nodo.ImageKey = "VUOTA"
                        Nodo.SelectedImageKey = "VUOTA"
                        Mappa.Add(Parziale, Nodo)
                    End If
                    Padre = Nodo
                Next
                If Nodo Is Nothing Then Nodo = NodoAnno.Nodes.Add(Chiave & "\", Riga("TITOLO").ToString())
                Nodo.Tag = Riga
                Nodo.Text = Riga("TITOLO").ToString() & " (" & Convert.ToInt64(If(Riga.IsNull("TOT_FOTO"), 0, Riga("TOT_FOTO"))).ToString("N0") & " foto)"
            Next
            For Each Nodo As TreeNode In TuttiNodi(TrvCartelle.Nodes)
                Dim Riga As DataRow = TryCast(Nodo.Tag, DataRow)
                Dim Chiave As String = If(Riga Is Nothing, Nodo.Name, PercorsoAlbero(Riga))
                If Totali.ContainsKey(Chiave) Then
                    Dim Totale As Integer = Totali(Chiave)
                    Dim Catalogate As Integer = Fatte(Chiave)
                    If Nodo.Parent Is Nothing OrElse Nodo.Nodes.Count > 0 OrElse Totale > 1 Then Nodo.Text &= " [" & Catalogate & "/" & Totale & "]"
                End If
                Dim Icona As String = "NON_CATALOGATA"
                If Totali.ContainsKey(Chiave) Then
                    If Fatte(Chiave) = Totali(Chiave) Then
                        Icona = If(ConImmagini(Chiave) = Totali(Chiave), "COMPLETA", "COMPLETA_SENZA_IMMAGINI")
                    ElseIf Fatte(Chiave) > 0 Then
                        Icona = "PARZIALE"
                    End If
                End If
                Dim PartiNodo = Chiave.Split("\"c)
                If PartiNodo.Length >= 2 AndAlso PartiNodo.Length <= 3 AndAlso String.Equals(PartiNodo(1), "CELL", StringComparison.OrdinalIgnoreCase) Then
                    Icona = "CELL_" & Icona
                End If
                If Riga IsNot Nothing AndAlso StatoZip(Riga) <> "" Then Icona &= "_ZIP_MANCANTE"
                Nodo.ImageKey = Icona
                Nodo.SelectedImageKey = Icona
            Next
            TrvCartelle.CollapseAll()
        Finally
            TrvCartelle.EndUpdate()
        End Try
    End Sub

    Private Sub BtnVisualizzazione_Click(sender As Object, e As EventArgs) Handles BtnVisualizzazione.Click

        Dim MostraElenco As Boolean = TrvCartelle.Visible

        TrvCartelle.Visible = Not MostraElenco
        DgvCartelle.Visible = MostraElenco

        If MostraElenco Then
            BtnVisualizzazione.Text = "Mostra anni"
            VisualizzaSelezioneElenco()
        Else
            BtnVisualizzazione.Text = "Mostra elenco"
            VisualizzaDettaglio(TryCast(TrvCartelle.SelectedNode?.Tag, DataRow))
        End If

    End Sub

    Private Sub TrvCartelle_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles TrvCartelle.AfterSelect
        If AggiornaFiltri OrElse InModifica OrElse Not TrvCartelle.Visible Then Return
        VisualizzaDettaglio(TryCast(e.Node.Tag, DataRow))
    End Sub

    Private Sub DgvCartelle_SelectionChanged(sender As Object, e As EventArgs) Handles DgvCartelle.SelectionChanged
        If AggiornaFiltri OrElse InModifica OrElse Not DgvCartelle.Visible Then Return
        VisualizzaSelezioneElenco()
    End Sub

    Private Sub VisualizzaSelezioneElenco()
        Dim Riga As DataRow = Nothing

        If DgvCartelle.CurrentRow IsNot Nothing Then
            Dim Vista As DataRowView = TryCast(DgvCartelle.CurrentRow.DataBoundItem, DataRowView)
            If Vista IsNot Nothing Then Riga = Vista.Row
        End If

        VisualizzaDettaglio(Riga)
    End Sub

    Private Sub VisualizzaDettaglio(Riga As DataRow, Optional ForzaRicaricaFoto As Boolean = False)

        RigaCorrente = Riga
        VerificaZipDettaglio(Riga)
        ImpostaModifica(False)
        Miniature.Clear()
        MiniatureCaricate = False
        If Riga IsNot Nothing Then
            Try
                Miniature = CaricaMiniature(Convert.ToInt64(Riga("ID")), Riga("PICTURES").ToString())
                MiniatureCaricate = True
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End If
        MostraMiniature()
        BtnEdit.Enabled = MiniatureCaricate

        If Riga Is Nothing Then
            LblFolder.Text = ""
            CaricaFotoOriginali("", ForzaRicaricaFoto)
            TxtTitolo.Clear()
            TxtTag.Clear()
            TxtNote.Clear()
            ChkCatalogato.Checked = False
            PnlDettaglio.Enabled = False
            Return
        End If

        LblFolder.Text = Path.GetFullPath(Path.Combine(Gbl_PathArchivio, Riga("FOLDER").ToString()))
        CaricaFotoOriginali(LblFolder.Text, ForzaRicaricaFoto)
        TxtTitolo.Text = Riga("TITOLO").ToString()
        TxtTag.Text = String.Join(";", SeparaTag(Riga("TAG").ToString()))
        TxtNote.Text = Riga("NOTE").ToString()
        ChkCatalogato.Checked = Not Riga.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Riga("CATALOGATO")) = 1

        PnlDettaglio.Enabled = True

    End Sub

    Private Sub SvuotaFotoOriginali()
        While FlpFotoOriginali.Controls.Count > 0
            Dim Controllo As Control = FlpFotoOriginali.Controls(0)
            FlpFotoOriginali.Controls.Remove(Controllo)
            Dim Foto As PictureBox = TryCast(Controllo, PictureBox)
            If Foto IsNot Nothing AndAlso Foto.Image IsNot Nothing Then Foto.Image.Dispose()
            Controllo.Dispose()
        End While
    End Sub

    Private MenuFotoOriginali As ContextMenuStrip

    Private ReadOnly Property MenuOriginali As ContextMenuStrip
        Get
            If MenuFotoOriginali Is Nothing Then
                MenuFotoOriginali = New ContextMenuStrip()
                MenuFotoOriginali.Items.Add("Mostra in Esplora file", Nothing, Sub()
                    Dim Foto As PictureBox = TryCast(MenuFotoOriginali.SourceControl, PictureBox)
                    If Foto IsNot Nothing Then MostraFileInExplorer(CStr(Foto.Tag))
                End Sub)
                AddHandler Me.Disposed, Sub() MenuFotoOriginali.Dispose()
            End If
            Return MenuFotoOriginali
        End Get
    End Property

    Public Shared Sub MostraFileInExplorer(NomeFile As String)
        Try
            If Not File.Exists(NomeFile) Then Throw New FileNotFoundException("Fotografia non trovata.", NomeFile)
            Dim Argomenti As String = "/select," & ChrW(34) & Path.GetFullPath(NomeFile) & ChrW(34)
            Using Processo As System.Diagnostics.Process = System.Diagnostics.Process.Start("explorer.exe", Argomenti)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Esplora file", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Async Sub CaricaFotoOriginali(Percorso As String, Optional ForzaRicarica As Boolean = False)
        If Not ForzaRicarica AndAlso Percorso = PercorsoFotoCorrente Then Return
        PercorsoFotoCorrente = Percorso

        If CaricamentoFoto IsNot Nothing Then CaricamentoFoto.Cancel()
        SvuotaFotoOriginali()
        LblFotoOriginali.Text = "Fotografie originali"
        If Percorso = "" Then Return

        Dim Richiesta As New CancellationTokenSource()
        CaricamentoFoto = Richiesta
        Dim Token As CancellationToken = Richiesta.Token
        Dim Totale As Integer = 0
        Dim NonLeggibili As Integer = 0

        Try
            LblFotoOriginali.Text = "Caricamento fotografie..."
            Dim Files As String() = Await Task.Run(Function() ElencoFotoOriginali(Percorso), Token)

            For Each NomeFile As String In Files
                Token.ThrowIfCancellationRequested()
                Dim Miniatura As Bitmap = Await Task.Run(Function() CreaMiniaturaOriginale(NomeFile), Token)

                If Token.IsCancellationRequested OrElse IsDisposed Then
                    If Miniatura IsNot Nothing Then Miniatura.Dispose()
                    Return
                End If

                Dim Foto As New PictureBox With {
                    .Size = New Size(120, 120),
                    .SizeMode = PictureBoxSizeMode.Zoom,
                    .Margin = New Padding(4),
                    .Image = Miniatura,
                    .Tag = NomeFile,
                    .BorderStyle = BorderStyle.FixedSingle
                }

                If Miniatura Is Nothing Then
                    NonLeggibili += 1
                    Foto.BackColor = Color.Gainsboro
                End If

                AddHandler Foto.DoubleClick, AddressOf ApriFotoOriginale
                Foto.ContextMenuStrip = MenuOriginali
                FlpFotoOriginali.Controls.Add(Foto)
                Totale += 1
                LblFotoOriginali.Text = "Fotografie originali: " & Totale & "/" & Files.Length
            Next

            Token.ThrowIfCancellationRequested()
            If IsDisposed Then Return
            LblFotoOriginali.Text = "Fotografie originali: " & Totale & "/" & Files.Length
            If NonLeggibili > 0 Then LblFotoOriginali.Text &= " (" & NonLeggibili & " senza anteprima)"
        Catch ex As OperationCanceledException
            ' Selezione cambiata.
        Catch ex As Exception
            If Not Token.IsCancellationRequested AndAlso Not IsDisposed Then
                LblFotoOriginali.Text = "Errore: " & ex.Message
            End If
        Finally
            If Object.ReferenceEquals(CaricamentoFoto, Richiesta) Then CaricamentoFoto = Nothing
            Richiesta.Dispose()
        End Try
    End Sub

    Public Shared Function ElencoFotoPerZip(Percorso As String) As String()
        Dim Files As New List(Of String)
        For Each Nome As String In ElencoFotoOriginali(Percorso)
            If Not Gbl_MiniatureExcludeExtensions.Contains(Path.GetExtension(Nome)) Then Files.Add(Nome)
        Next
        Return Files.ToArray()
    End Function

    Public Shared Function ElencoFotoOriginali(Percorso As String) As String()
        Dim Estensioni As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff", ".psd", ".heic", ".webp"
        }
        Dim Files As New List(Of String)
        For Each NomeFile As String In Directory.EnumerateFiles(Percorso)
            If Estensioni.Contains(Path.GetExtension(NomeFile)) Then Files.Add(NomeFile)
        Next
        Files.Sort(StringComparer.OrdinalIgnoreCase)
        Return Files.ToArray()
    End Function

    Public Shared Sub CorreggiOrientamento(Img As Image)
        Const OrientamentoEXIF As Integer = &H112
        Try
            If Array.IndexOf(Img.PropertyIdList, OrientamentoEXIF) < 0 Then Return
            Dim Proprieta = Img.GetPropertyItem(OrientamentoEXIF)
            If Proprieta Is Nothing OrElse Proprieta.Value Is Nothing OrElse Proprieta.Value.Length < 2 Then Return
            Dim Valore As Integer = BitConverter.ToUInt16(Proprieta.Value, 0)
            If Valore > 8 Then Valore = CInt(Proprieta.Value(0)) * 256 + CInt(Proprieta.Value(1))
            Select Case Valore
                Case 2 : Img.RotateFlip(RotateFlipType.RotateNoneFlipX)
                Case 3 : Img.RotateFlip(RotateFlipType.Rotate180FlipNone)
                Case 4 : Img.RotateFlip(RotateFlipType.Rotate180FlipX)
                Case 5 : Img.RotateFlip(RotateFlipType.Rotate90FlipX)
                Case 6 : Img.RotateFlip(RotateFlipType.Rotate90FlipNone)
                Case 7 : Img.RotateFlip(RotateFlipType.Rotate270FlipX)
                Case 8 : Img.RotateFlip(RotateFlipType.Rotate270FlipNone)
            End Select
        Catch ex As ArgumentException
            ' Metadato assente o non valido: mantieni l'orientamento originale.
        End Try
    End Sub

    Private Sub RuotaMiniatura(M As MiniaturaCatalogo, Rotazione As RotateFlipType)
        If Not InModifica Then Return
        Try
            Dim Dati As Byte()
            Using Memoria As New MemoryStream(M.Dati)
                Using Img As Image = Image.FromStream(Memoria)
                    Using BMP As New Bitmap(Img)
                        BMP.RotateFlip(Rotazione)
                        Dim Codec As Imaging.ImageCodecInfo = Array.Find(Imaging.ImageCodecInfo.GetImageEncoders(), Function(C) C.MimeType = "image/jpeg")
                        Using Parametri As New Imaging.EncoderParameters(1)
                            Parametri.Param(0) = New Imaging.EncoderParameter(Imaging.Encoder.Quality, CLng(Gbl_PictureQuality))
                            Using Uscita As New MemoryStream()
                                BMP.Save(Uscita, Codec, Parametri)
                                Dati = Uscita.ToArray()
                            End Using
                        End Using
                    End Using
                End Using
            End Using
            M.Dati = Dati
            M.Modificata = True
            MostraMiniature()
        Catch ex As Exception
            MessageBox.Show("Impossibile ruotare la miniatura: " & ex.Message)
        End Try
    End Sub

    Private Function CreaMiniaturaOriginale(NomeFile As String) As Bitmap
        Try
            ' Archivio originale: apertura esclusivamente in lettura.
            Using Flusso As New FileStream(NomeFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
                    CorreggiOrientamento(Originale)
                    Dim Scala As Double = Math.Min(120.0 / Originale.Width, 120.0 / Originale.Height)
                    Dim Larghezza As Integer = Math.Max(1, CInt(Originale.Width * Scala))
                    Dim Altezza As Integer = Math.Max(1, CInt(Originale.Height * Scala))
                    Return New Bitmap(Originale, Larghezza, Altezza)
                End Using
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Private Sub ApriFotoOriginale(sender As Object, e As EventArgs)
        Dim Foto As PictureBox = DirectCast(sender, PictureBox)
        Dim NomeFile As String = CStr(Foto.Tag)
        If InModifica Then
            AggiungiMiniatura(NomeFile)
            Return
        End If

        Try
            If Not File.Exists(NomeFile) Then
                Throw New FileNotFoundException("Fotografia non trovata.", NomeFile)
            End If

            Dim Fotografie As String() = ElencoFotoOriginali(Path.GetDirectoryName(NomeFile))
            If Viewer Is Nothing OrElse Viewer.IsDisposed Then
                Viewer = New Form_Viewer()
            End If
            Viewer.Apri(Fotografie, NomeFile)
            If Not Viewer.Visible Then Viewer.Show()
            If Viewer.WindowState = FormWindowState.Minimized Then Viewer.WindowState = FormWindowState.Normal
            Viewer.Activate()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub AggiungiMiniatura(NomeFile As String)
        Dim Nome As String = Path.GetFileName(NomeFile)
        If Miniature.Exists(Function(M) String.Equals(M.Nome, Nome, StringComparison.OrdinalIgnoreCase)) Then
            MessageBox.Show("Fotografia già presente.")
            Return
        End If
        If Gbl_MaxPictures > 0 AndAlso Miniature.Count >= Gbl_MaxPictures Then
            MessageBox.Show("Numero massimo di immagini raggiunto.")
            Return
        End If
        If MessageBox.Show("Aggiungere questa fotografia alle immagini rappresentative?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            Dim Dati As Byte()
            Using Flusso As New FileStream(NomeFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
                    CorreggiOrientamento(Originale)
                    Dim Scala As Double = Math.Min(1.0, Gbl_PictureSize / CDbl(Math.Max(Originale.Width, Originale.Height)))
                    Using Miniatura As New Bitmap(Math.Max(1, CInt(Originale.Width * Scala)), Math.Max(1, CInt(Originale.Height * Scala)))
                        Using G As Graphics = Graphics.FromImage(Miniatura)
                            G.Clear(Color.White)
                            G.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                            G.DrawImage(Originale, 0, 0, Miniatura.Width, Miniatura.Height)
                        End Using
                        Dim Codec As Imaging.ImageCodecInfo = Array.Find(Imaging.ImageCodecInfo.GetImageEncoders(), Function(C) C.MimeType = "image/jpeg")
                        Using Parametri As New Imaging.EncoderParameters(1)
                            Parametri.Param(0) = New Imaging.EncoderParameter(Imaging.Encoder.Quality, CLng(Gbl_PictureQuality))
                            Using Memoria As New MemoryStream()
                                Miniatura.Save(Memoria, Codec, Parametri)
                                Dati = Memoria.ToArray()
                            End Using
                        End Using
                    End Using
                End Using
            End Using
            Miniature.Add(New MiniaturaCatalogo With {.Nome = Nome, .Dati = Dati})
            SpuntaCatalogatoAutomaticamente()
            MostraMiniature()
        Catch ex As Exception
            MessageBox.Show("Impossibile creare la miniatura: " & ex.Message)
        End Try
    End Sub

    Private Sub SvuotaMiniature()
        While FlpMiniature.Controls.Count > 0
            Dim Foto As PictureBox = DirectCast(FlpMiniature.Controls(0), PictureBox)
            FlpMiniature.Controls.Remove(Foto)
            If Foto.Image IsNot Nothing Then Foto.Image.Dispose()
            If Foto.ContextMenuStrip IsNot Nothing Then Foto.ContextMenuStrip.Dispose()
            Foto.Dispose()
        End While
    End Sub

    Private Sub MostraMiniature()
        SvuotaMiniature()
        LblMiniature.Text = "Immagini rappresentative: " & Miniature.Count.ToString()
        If Gbl_MaxPictures > 0 Then LblMiniature.Text &= " / " & Gbl_MaxPictures.ToString()
        For Each M As MiniaturaCatalogo In Miniature
            Dim Foto As New PictureBox With {.Size = New Size(100, 100), .SizeMode = PictureBoxSizeMode.Zoom, .BorderStyle = BorderStyle.FixedSingle, .Tag = M}
            Try
                Using Memoria As New MemoryStream(M.Dati)
                    Using Img As Image = Image.FromStream(Memoria)
                        Foto.Image = New Bitmap(Img)
                    End Using
                End Using
            Catch
                Foto.BackColor = Color.Gainsboro
            End Try
            AddHandler Foto.DoubleClick, AddressOf RimuoviMiniatura
            Dim Menu As New ContextMenuStrip()
            Dim Prima = Menu.Items.Add("Sposta a sinistra")
            Dim Dopo = Menu.Items.Add("Sposta a destra")
            AddHandler Menu.Opening, Sub(sender, e) e.Cancel = Not InModifica
            AddHandler Prima.Click, Sub(sender, e) SpostaMiniatura(M, -1)
            AddHandler Dopo.Click, Sub(sender, e) SpostaMiniatura(M, 1)
            Menu.Items.Add(New ToolStripSeparator())
            Dim Sinistra = Menu.Items.Add("Ruota 90° a sinistra")
            Dim Destra = Menu.Items.Add("Ruota 90° a destra")
            AddHandler Sinistra.Click, Sub(sender, e) RuotaMiniatura(M, RotateFlipType.Rotate270FlipNone)
            AddHandler Destra.Click, Sub(sender, e) RuotaMiniatura(M, RotateFlipType.Rotate90FlipNone)
            Foto.ContextMenuStrip = Menu
            FlpMiniature.Controls.Add(Foto)
        Next
    End Sub

    Private Sub RimuoviMiniatura(sender As Object, e As EventArgs)
        If Not InModifica Then Return
        Dim M As MiniaturaCatalogo = DirectCast(DirectCast(sender, PictureBox).Tag, MiniaturaCatalogo)
        If MessageBox.Show("Rimuovere questa immagine rappresentativa?", "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Miniature.Remove(M)
        MostraMiniature()
    End Sub

    Private Sub SpostaMiniatura(M As MiniaturaCatalogo, Direzione As Integer)
        If Not InModifica Then Return
        Dim Indice As Integer = Miniature.IndexOf(M)
        Dim Destinazione As Integer = Indice + Direzione
        If Indice < 0 OrElse Destinazione < 0 OrElse Destinazione >= Miniature.Count Then Return
        Miniature.RemoveAt(Indice)
        Miniature.Insert(Destinazione, M)
        MostraMiniature()
    End Sub

    Private Sub InizializzaTag()
        ElencoTag.Enabled = False
        SuggerimentiTag.Visible = False
        SuggerimentiTag.IntegralHeight = False
        SuggerimentiTag.Size = New Size(TxtTag.Width, 130)
        SuggerimentiTag.Location = New Point(TxtTag.Left, TxtTag.Bottom)
        PnlDettaglio.Controls.Add(SuggerimentiTag)
        AddHandler ElencoTag.Click, AddressOf ApriElencoTag
        AddHandler SuggerimentiTag.DoubleClick, Sub() ApplicaSuggerimento()
        AddHandler SuggerimentiTag.KeyDown, AddressOf SuggerimentiTag_KeyDown
    End Sub

    Private Function SeparaTag(Testo As String) As List(Of String)
        Dim Risultato As New List(Of String)
        Dim Visti As New HashSet(Of String)(StringComparer.Ordinal)
        For Each Parte As String In Testo.Split(New Char() {","c, ";"c}, StringSplitOptions.RemoveEmptyEntries Or StringSplitOptions.TrimEntries)
            Dim T As String = Parte.ToUpperInvariant()
            If Visti.Add(T) Then Risultato.Add(T)
        Next
        Return Risultato
    End Function

    Private Function DizionarioTag() As SortedDictionary(Of String, Integer)
        Dim Risultato As New SortedDictionary(Of String, Integer)(StringComparer.CurrentCulture)
        If ArchivioCompleto Is Nothing Then Return Risultato
        For Each Riga As DataRow In ArchivioCompleto.Rows
            For Each T As String In SeparaTag(Riga("TAG").ToString())
                If Not Risultato.ContainsKey(T) Then Risultato.Add(T, 0)
                Risultato(T) += 1
            Next
        Next
        Return Risultato
    End Function

    Private Sub LimitiTag(ByRef Inizio As Integer, ByRef Fine As Integer)
        Dim Testo As String = TxtTag.Text
        Inizio = TxtTag.SelectionStart
        Fine = Inizio
        While Inizio > 0 AndAlso Testo(Inizio - 1) <> ","c AndAlso Testo(Inizio - 1) <> ";"c
            Inizio -= 1
        End While
        While Fine < Testo.Length AndAlso Testo(Fine) <> ","c AndAlso Testo(Fine) <> ";"c
            Fine += 1
        End While
    End Sub

    Private Sub TxtTag_TextChanged(sender As Object, e As EventArgs) Handles TxtTag.TextChanged
        VerificaInserimentoTag()
        If Not InModifica OrElse AggiornamentoTag OrElse Not TxtTag.Focused Then Return
        Dim Inizio As Integer
        Dim Fine As Integer
        LimitiTag(Inizio, Fine)
        Dim Cerca As String = TxtTag.Text.Substring(Inizio, Fine - Inizio).Trim()
        SuggerimentiTag.Items.Clear()
        If Cerca.Length >= 2 Then
            For Each Coppia In DizionarioTag()
                If Coppia.Key.StartsWith(Cerca, StringComparison.OrdinalIgnoreCase) AndAlso Not String.Equals(Coppia.Key, Cerca, StringComparison.OrdinalIgnoreCase) Then
                    SuggerimentiTag.Items.Add(Coppia.Key)
                End If
            Next
        End If
        SuggerimentiTag.Visible = SuggerimentiTag.Items.Count > 0
        If SuggerimentiTag.Visible Then
            SuggerimentiTag.BringToFront()
            SuggerimentiTag.SelectedIndex = 0
        End If
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Tab AndAlso InModifica AndAlso TxtTag.Focused AndAlso
            SuggerimentiTag.Visible AndAlso SuggerimentiTag.SelectedItem IsNot Nothing Then
            ApplicaSuggerimento()
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub TxtTag_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtTag.KeyDown
        If Not SuggerimentiTag.Visible Then Return
        Select Case e.KeyCode
            Case Keys.Down
                SuggerimentiTag.SelectedIndex = Math.Min(SuggerimentiTag.Items.Count - 1, SuggerimentiTag.SelectedIndex + 1)
            Case Keys.Up
                SuggerimentiTag.SelectedIndex = Math.Max(0, SuggerimentiTag.SelectedIndex - 1)
            Case Keys.Enter
                ApplicaSuggerimento()
            Case Keys.Escape
                SuggerimentiTag.Visible = False
            Case Else
                Return
        End Select
        e.SuppressKeyPress = True
    End Sub

    Private Sub SuggerimentiTag_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            ApplicaSuggerimento()
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Escape Then
            SuggerimentiTag.Visible = False
            TxtTag.Focus()
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub ApplicaSuggerimento()
        If Not InModifica OrElse SuggerimentiTag.SelectedItem Is Nothing Then Return
        Dim Inizio As Integer
        Dim Fine As Integer
        LimitiTag(Inizio, Fine)
        Dim T As String = CStr(SuggerimentiTag.SelectedItem)
        Dim Prima As String = TxtTag.Text.Substring(0, Inizio)
        Dim Dopo As String = TxtTag.Text.Substring(Fine)
        If Dopo = "" Then Dopo = ";"
        AggiornamentoTag = True
        Try
            TxtTag.Text = Prima & T & Dopo
            TxtTag.Focus()
            TxtTag.SelectionStart = Math.Min(TxtTag.TextLength, Prima.Length + T.Length + 1)
            SuggerimentiTag.Visible = False
        Finally
            AggiornamentoTag = False
        End Try
    End Sub

    Private Sub ApriElencoTag(sender As Object, e As EventArgs)
        If Not InModifica Then Return
        SuggerimentiTag.Visible = False
        Dim Tags = DizionarioTag()
        Using Finestra As New Form With {.Text = "Tag utilizzati", .Size = New Size(380, 450), .StartPosition = FormStartPosition.CenterParent}
            Dim Cerca As New TextBox With {.Location = New Point(12, 12), .Width = 340, .CharacterCasing = CharacterCasing.Upper}
            Dim Lista As New ListBox With {.Location = New Point(12, 44), .Size = New Size(340, 340)}
            Dim Aggiorna As Action = Sub()
                                         Lista.Items.Clear()
                                         For Each Coppia In Tags
                                             If Coppia.Key.Contains(Cerca.Text.Trim(), StringComparison.OrdinalIgnoreCase) Then Lista.Items.Add(Coppia.Key & "  (" & Coppia.Value.ToString() & ")")
                                         Next
                                     End Sub
            Dim Scelto As String = Nothing
            Dim Scegli As Action = Sub()
                                       If Lista.SelectedItem Is Nothing Then Return
                                       Dim Voce As String = CStr(Lista.SelectedItem)
                                       Scelto = Voce.Substring(0, Voce.LastIndexOf("  (", StringComparison.Ordinal))
                                       Finestra.DialogResult = DialogResult.OK
                                   End Sub
            AddHandler Cerca.TextChanged, Sub() Aggiorna()
            AddHandler Lista.DoubleClick, Sub() Scegli()
            AddHandler Lista.KeyDown, Sub(o, args)
                                          If args.KeyCode = Keys.Enter Then Scegli()
                                      End Sub
            Finestra.Controls.Add(Cerca)
            Finestra.Controls.Add(Lista)
            Aggiorna()
            If Finestra.ShowDialog(Me) = DialogResult.OK AndAlso Scelto IsNot Nothing Then
                Dim Attuali = SeparaTag(TxtTag.Text)
                If Not Attuali.Contains(Scelto) Then Attuali.Add(Scelto)
                AggiornamentoTag = True
                Try
                    TxtTag.Text = String.Join(";", Attuali) & ";"
                    TxtTag.Focus()
                    TxtTag.SelectionStart = TxtTag.TextLength
                Finally
                    AggiornamentoTag = False
                End Try
            End If
        End Using
    End Sub

    Private Sub ImpostaModifica(Attiva As Boolean)
        InModifica = Attiva
        If Attiva Then
            TagPrimaModifica = TxtTag.Text
            CatalogatoSceltoManualmente = False
        End If
        SuggerimentiTag.Visible = False
        ElencoTag.Enabled = Attiva
        PnlDettaglio.BackColor = If(Attiva, Color.LightYellow, Color.White)
        TxtTitolo.ReadOnly = Not Attiva
        TxtTag.ReadOnly = Not Attiva
        TxtNote.ReadOnly = Not Attiva
        ChkCatalogato.Enabled = Attiva
        BtnEdit.Enabled = Not Attiva AndAlso RigaCorrente IsNot Nothing
        BtnSalva.Enabled = Attiva
        BtnAnnulla.Enabled = Attiva
        PnlElenco.Enabled = Not Attiva
        PnlFiltri.Enabled = Not Attiva
        If MainMenuStrip IsNot Nothing Then MainMenuStrip.Enabled = Not Attiva
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        If RigaCorrente Is Nothing OrElse Not MiniatureCaricate Then Return
        ImpostaModifica(True)
        TxtTitolo.Focus()
    End Sub

    Private Sub BtnAnnulla_Click(sender As Object, e As EventArgs) Handles BtnAnnulla.Click
        VisualizzaDettaglio(RigaCorrente)
    End Sub

    Private Sub BtnSalva_Click(sender As Object, e As EventArgs) Handles BtnSalva.Click
        If Not InModifica OrElse RigaCorrente Is Nothing Then Return

        Dim Titolo As String = TxtTitolo.Text.Trim()
        If Titolo = "" Then
            MessageBox.Show("Inserire un titolo.")
            TxtTitolo.Focus()
            Return
        End If

        Dim TagsSalvataggio As List(Of String) = SeparaTag(TxtTag.Text)
        Dim TagAnno As String = Convert.ToInt32(RigaCorrente("ANNO")).ToString(System.Globalization.CultureInfo.InvariantCulture)
        If Not TagsSalvataggio.Contains(TagAnno) Then TagsSalvataggio.Add(TagAnno)
        Dim CellAutomatico As Boolean = ChkCatalogato.Checked AndAlso AppartieneRamoCell(RigaCorrente)
        If CellAutomatico AndAlso Not TagsSalvataggio.Contains("CELL") Then TagsSalvataggio.Add("CELL")
        Dim TagNormalizzati As String = String.Join(";", TagsSalvataggio)
        Dim Esistenti = DizionarioTag()
        Dim Nuovi As New List(Of String)
        For Each T As String In SeparaTag(TagNormalizzati)
            If T <> TagAnno AndAlso Not Esistenti.ContainsKey(T) AndAlso Not (CellAutomatico AndAlso T = "CELL") Then Nuovi.Add(T)
        Next
        If Nuovi.Count > 0 AndAlso MessageBox.Show("Creare i nuovi tag?" & Environment.NewLine & String.Join(Environment.NewLine, Nuovi), "Nuovi tag", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Dim Riga As DataRow = RigaCorrente
        Dim TagEreditati As New Dictionary(Of Long, String)
        Dim RigheEreditarie As New Dictionary(Of Long, DataRow)
        Dim RadiceAnno As Boolean = String.Equals(PercorsoAlbero(Riga), TagAnno, StringComparison.OrdinalIgnoreCase)
        If Not RadiceAnno AndAlso TagsSalvataggio.Any(Function(T) T <> TagAnno AndAlso Not SeparaTag(Riga("TAG").ToString()).Contains(T)) Then
            Dim Prefisso As String = Riga("FOLDER").ToString().Replace("/"c, "\"c).TrimEnd("\"c) & "\"
            For Each Record As DataRow In ArchivioCompleto.Rows
                If Record.IsNull("PRESENTE") OrElse Convert.ToInt64(Record("PRESENTE")) = 0 Then Continue For
                Dim Folder As String = Record("FOLDER").ToString().Replace("/"c, "\"c)
                If Not Folder.StartsWith(Prefisso, StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim TagsFiglio As List(Of String) = SeparaTag(Record("TAG").ToString())
                Dim NumeroPrima As Integer = TagsFiglio.Count
                For Each T As String In TagsSalvataggio
                    If Not TagsFiglio.Contains(T) Then TagsFiglio.Add(T)
                Next
                If TagsFiglio.Count = NumeroPrima Then Continue For
                Dim IDFiglio As Long = Convert.ToInt64(Record("ID"))
                TagEreditati.Add(IDFiglio, String.Join(";", TagsFiglio))
                RigheEreditarie.Add(IDFiglio, Record)
            Next
            If TagEreditati.Count > 0 Then
                Dim Messaggio As String = "Aggiungere i tag della cartella genitore a " & TagEreditati.Count.ToString() & " sottocartelle?" & Environment.NewLine & Environment.NewLine & TagNormalizzati & Environment.NewLine & Environment.NewLine & "I tag esistenti saranno conservati e le sottocartelle saranno segnate come catalogate."
                If MessageBox.Show(Messaggio, "Ereditarietà dei tag", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                    TagEreditati.Clear()
                    RigheEreditarie.Clear()
                End If
            End If
        End If
        Try
            Riga("PICTURES") = SalvaCartella(Convert.ToInt64(Riga("ID")), Titolo, TagNormalizzati, TxtNote.Text, ChkCatalogato.Checked, Miniature, TagEreditati)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return
        End Try

        For Each Voce In TagEreditati
            RigheEreditarie(Voce.Key)("TAG") = Voce.Value
            RigheEreditarie(Voce.Key)("CATALOGATO") = 1
        Next

        Riga("TITOLO") = Titolo
        Riga("TAG") = TagNormalizzati
        Riga("NOTE") = TxtNote.Text
        Riga("CATALOGATO") = If(ChkCatalogato.Checked, 1, 0)

        Dim TotCatalogate As Integer = 0
        For Each Record As DataRow In Riga.Table.Rows
            If Not Record.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Record("CATALOGATO")) = 1 Then
                TotCatalogate += 1
            End If
        Next
        StatoCatalogate.Text = "Catalogate: " & TotCatalogate.ToString("N0")

        VisualizzaDettaglio(Riga)
        ApplicaFiltri(True)
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If InModifica AndAlso MessageBox.Show("Uscire senza salvare le modifiche?", "Modifica in corso",
                                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            e.Cancel = True
        End If
        If Not e.Cancel Then
            If CaricamentoFoto IsNot Nothing Then CaricamentoFoto.Cancel()
            SvuotaFotoOriginali()
            SvuotaMiniature()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        ScansionaLocale(0)
    End Sub

    Private Sub TrvCartelle_ScansioneAnno(sender As Object, e As TreeNodeMouseClickEventArgs) Handles TrvCartelle.NodeMouseClick
        If e.Button <> MouseButtons.Right OrElse e.Node.Parent IsNot Nothing OrElse InModifica Then Return
        If Not TypeOf e.Node.Tag Is Integer Then Return
        Dim Anno As Integer = CInt(e.Node.Tag)
        Dim Menu As New ContextMenuStrip()
        Menu.Items.Add("Scansiona anno " & Anno.ToString(), Nothing, Sub() ScansionaLocale(Anno))
        AddHandler Menu.Closed, Sub() Menu.Dispose()
        Menu.Show(TrvCartelle, e.Location)
    End Sub

    Private Sub ScansionaLocale(Anno As Integer)
        If InModifica Then Return
        Dim Ambito As String = If(Anno = 0, "l'intero archivio fotografico", "l'anno " & Anno.ToString())
        If MessageBox.Show("La scansione verrà effettuata su " & Ambito & ". Continuare?", "Conferma scansione", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Dim Ricarica As Boolean = False
        Dim Completata As Boolean = False
        Try
            If Not Directory.Exists(Gbl_PathArchivio) OrElse Not Directory.Exists(Gbl_PathMiniature) Then Throw New IOException("Verificare i percorsi ARCHIVIO e MINIATURE nel file INI.")
            RegistroModifiche.Inizializza()
            Using F As New Form_AllineaDatabase(Anno, False, True)
                F.ShowDialog(Me)
                Ricarica = F.ModificheApplicate OrElse F.ProntoPerPubblicazione
                If Not F.ProntoPerPubblicazione Then Return
            End Using
            Dim Tabella As DataTable = Nothing
            Completata = AggiornaZipLocali(Anno, False, Tabella)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If Ricarica Then
                Try
                    AggiornaDimensioneArchivio()
                    CaricaElenco(True)
                Catch ex As Exception
                    Completata = False
                    MessageBox.Show(Me, "Impossibile ricaricare il catalogo: " & ex.Message)
                End Try
            End If
        End Try
        If Completata Then MessageBox.Show("Scansione locale completata. Nessuna pubblicazione effettuata.")
    End Sub
End Class

