Imports Microsoft.Data.Sqlite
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
    Private ReadOnly AmbitoFisso As AmbitoAggiornamento
    Private Occupato As Boolean
    Private ReadOnly Applica As New Button With {.Text = "Applica modifiche", .Enabled = False}
    Private Anteprima As DataTable
    Private AnnoAnalizzato As Integer
    Private CellAnalizzato As Boolean
    Public Property ModificheApplicate As Boolean
    Public Property ProntoPerPubblicazione As Boolean
    Private ReadOnly PerPubblicazione As Boolean
    Private ReadOnly ScansioneLocale As Boolean
    Private ReadOnly CopiaZip As New CheckBox With {.Text = "Copia ZIP su Dropbox", .Checked = False}
    Public ReadOnly Property CopiaZipPubblicazione As Boolean
        Get
            Return PerPubblicazione AndAlso AnnoAnalizzato <> 0 AndAlso CopiaZip.Checked
        End Get
    End Property
    Public ReadOnly Property AnnoPubblicazione As Integer
        Get
            Return AnnoAnalizzato
        End Get
    End Property

    Public Sub New(AnnoIniziale As Integer, Optional Pubblicazione As Boolean = False, Optional ScansioneFissa As Boolean = False)
        PerPubblicazione = Pubblicazione
        ScansioneLocale = ScansioneFissa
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
        Stato.SetBounds(12, 52, 976, 60)
        Stato.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Griglia.SetBounds(12, 120, 976, 440)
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
        Applica.SetBounds(680, 575, 175, 32)
        Applica.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Controls.Add(Applica)
        AddHandler Applica.Click, AddressOf ApplicaModifiche
        AddHandler Singolo.CheckedChanged, AddressOf Invalida
        AddHandler Anno.SelectedIndexChanged, AddressOf Invalida
        AddHandler SoloCell.CheckedChanged, AddressOf Invalida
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
        If ScansioneLocale Then
            Text = "Scansione locale - anteprima"
            Applica.Text = "Applica e continua"
            Tutto.Checked = AnnoIniziale = 0
            Singolo.Checked = AnnoIniziale <> 0
            Tutto.Enabled = False
            Singolo.Enabled = False
            Anno.Enabled = False
            SoloCell.Visible = False
            AddHandler Shown, Sub() Avvia(Nothing, EventArgs.Empty)
        End If
        If PerPubblicazione Then
            Text = "Pubblica aggiornamento Android - allineamento"
            Analizza.Text = "Pubblica"
            SoloCell.Visible = False
            CopiaZip.SetBounds(405, 12, 170, 28)
            Controls.Add(CopiaZip)
            AddHandler Singolo.CheckedChanged, Sub()
                CopiaZip.Enabled = Singolo.Checked
                If Not Singolo.Checked Then CopiaZip.Checked = False
            End Sub
            If Anno.Items.Count = 0 Then Tutto.Checked = True
            Stato.Text = "Selezionare un anno oppure l'intero archivio, quindi premere Pubblica."
        End If
    End Sub

    Friend Sub New(Ambito As AmbitoAggiornamento)
        Me.New(If(Ambito.Tipo = TipoAggiornamento.Anno, Ambito.Anno, 0), False, True)
        AmbitoFisso = Ambito
        Text = "Aggiornamento - " & Ambito.Descrizione
        Tutto.Visible = False
        Singolo.Visible = False
        Anno.Visible = False
        SoloCell.Visible = False
        Analizza.Text = "Ripeti analisi"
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
        CopiaZip.Enabled = False
        Anteprima = Nothing
        ProntoPerPubblicazione = False
        Applica.Enabled = False
        Griglia.Rows.Clear()
        Stato.Text = "Analisi in corso..."
        Dim ApplicaSubito As Boolean = False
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
                    Case "Senza foto", "Non più presente", "Già assente"
                        Griglia.Rows(I).DefaultCellStyle.ForeColor = Color.Red
                    Case Else
                        Griglia.Rows(I).DefaultCellStyle.ForeColor = Color.DarkOrange
                End Select
            Next
            Dim Riepilogo As New List(Of String)
            For Each Tipo As String In {"Nuova", "Senza foto", "Non più presente", "Modificata", "Ripristinata", "Invariata", "Già assente", "Tag anno mancante"}
                Dim N As Integer = 0
                Contatori.TryGetValue(Tipo, N)
                Riepilogo.Add(Tipo & ": " & N.ToString())
            Next
            Stato.Text = String.Join(" | ", Riepilogo) & Environment.NewLine & "Nessuna modifica applicata."
            Anteprima = Esito
            AnnoAnalizzato = AnnoScelto
            CellAnalizzato = Cell
            Applica.Enabled = Griglia.Rows.Count > 0
            If (PerPubblicazione OrElse ScansioneLocale) AndAlso Griglia.Rows.Count = 0 Then
                ProntoPerPubblicazione = True
            ElseIf ScansioneLocale AndAlso Griglia.Rows.Count > 0 Then
                If ContieneRimozioni(Esito) Then
                    Stato.Text = String.Join(" | ", Riepilogo) & Environment.NewLine &
                        "Applica e continua: elimina le voci senza foto/assenti, i loro dati di catalogazione e gli ZIP locali. Gli originali non saranno toccati."
                Else
                    ' La scansione è già stata autorizzata; applica le variazioni non distruttive.
                    ApplicaSubito = True
                End If
            End If
        Catch ex As Exception
            Griglia.Rows.Clear()
            Stato.Text = "Analisi non completata: " & ex.Message
        Finally
            Occupato = False
            Analizza.Enabled = True
            Chiudi.Enabled = True
            Tutto.Enabled = Not ScansioneLocale
            Singolo.Enabled = Not ScansioneLocale
            Anno.Enabled = Singolo.Checked AndAlso Not ScansioneLocale
            SoloCell.Enabled = Not PerPubblicazione
            CopiaZip.Enabled = PerPubblicazione AndAlso Singolo.Checked
            If (PerPubblicazione OrElse ScansioneLocale) AndAlso ProntoPerPubblicazione Then Close()
        End Try
        If ApplicaSubito Then ApplicaModifiche(Nothing, EventArgs.Empty)
    End Sub

    Private Shared Function ContieneRimozioni(Dati As DataTable) As Boolean
        For Each R As DataRow In Dati.Rows
            Select Case R("Esito").ToString()
                Case "Senza foto", "Non più presente", "Già assente"
                    Return True
            End Select
        Next
        Return False
    End Function

    Private Sub Invalida(sender As Object, e As EventArgs)
        Anteprima = Nothing
        Applica.Enabled = False
        Griglia.Rows.Clear()
        Stato.Text = "Eseguire una nuova analisi."
    End Sub

    Private Async Sub ApplicaModifiche(sender As Object, e As EventArgs)
        If Occupato OrElse Anteprima Is Nothing Then Return
        If Not ScansioneLocale Then
            Dim Conferma As String = "Applicare le differenze visualizzate?"
            If ContieneRimozioni(Anteprima) Then
                Conferma &= Environment.NewLine & "Le voci senza foto o assenti verranno rimosse dal database insieme alle immagini rappresentative e ai relativi ZIP locali. Gli originali non saranno toccati."
            End If
            If MessageBox.Show(Me, Conferma, "Conferma", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        End If
        Occupato = True
        Applica.Enabled = False
        Analizza.Enabled = False
        Chiudi.Enabled = False
        Tutto.Enabled = False
        Singolo.Enabled = False
        Anno.Enabled = False
        SoloCell.Enabled = False
        CopiaZip.Enabled = False
        Stato.Text = "Aggiornamento del database in corso..."
        Try
            Dim Avvisi As New List(Of String)
            Dim N As Integer = Await Task.Run(Function() SalvaDifferenze(Avvisi))
            ModificheApplicate = True
            Griglia.Rows.Clear()
            Stato.Text = "Allineamento completato. Record modificati: " & N.ToString()
            If Avvisi.Count > 0 Then MessageBox.Show("Database aggiornato. ZIP non eliminati:" & Environment.NewLine & String.Join(Environment.NewLine, Avvisi))
            If (PerPubblicazione OrElse ScansioneLocale) AndAlso Avvisi.Count = 0 Then ProntoPerPubblicazione = True
        Catch ex As Exception
            Stato.Text = "Allineamento non eseguito: " & ex.Message
        Finally
            Anteprima = Nothing
            Occupato = False
            Analizza.Enabled = True
            Chiudi.Enabled = True
            Tutto.Enabled = Not ScansioneLocale
            Singolo.Enabled = Not ScansioneLocale
            Anno.Enabled = Singolo.Checked AndAlso Not ScansioneLocale
            SoloCell.Enabled = Not PerPubblicazione
            CopiaZip.Enabled = PerPubblicazione AndAlso Singolo.Checked
            If (PerPubblicazione OrElse ScansioneLocale) AndAlso ProntoPerPubblicazione Then Close()
        End Try
    End Sub

    Private Function SalvaDifferenze(Avvisi As List(Of String)) As Integer
        Dim Attuale As DataTable = Confronta(AnnoAnalizzato, CellAnalizzato)
        Dim Chiavi As New HashSet(Of String)(StringComparer.Ordinal)
        For Each R As DataRow In Anteprima.Rows
            Chiavi.Add(String.Join(ChrW(0), Array.ConvertAll(R.ItemArray, Function(V) V.ToString())))
        Next
        Dim Verifica As New HashSet(Of String)(StringComparer.Ordinal)
        For Each R As DataRow In Attuale.Rows
            Verifica.Add(String.Join(ChrW(0), Array.ConvertAll(R.ItemArray, Function(V) V.ToString())))
        Next
        If Not Chiavi.SetEquals(Verifica) Then Throw New IOException("Archivio o database cambiato dopo l'analisi. Ripetere la scansione.")
        Dim Impostazioni As New SqliteConnectionStringBuilder With {.DataSource = Gbl_PathDatabase, .Mode = SqliteOpenMode.ReadWrite}
        Dim DataScansione As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim N As Integer = 0
        Dim ZipDaEliminare As New HashSet(Of Long)
        Dim RadiceZip As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Gbl_PathMiniature))
        Dim RadiceFoto As String = Path.TrimEndingDirectorySeparator(Path.GetFullPath(Archivio))
        If String.Equals(RadiceZip, RadiceFoto, StringComparison.OrdinalIgnoreCase) OrElse RadiceZip.StartsWith(RadiceFoto & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Cartella ZIP interna all'archivio originale.")
        Dim D As New DirectoryInfo(RadiceZip)
        While D IsNot Nothing
            If (D.Attributes And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Percorso ZIP con collegamento: " & D.FullName)
            D = D.Parent
        End While
        Using C As New SqliteConnection(Impostazioni.ToString())
            C.Open()
            Using T = C.BeginTransaction()
                Dim UltimoZip As Long
                Using Q = C.CreateCommand()
                    Q.Transaction = T
                    Q.CommandText = "SELECT MAX(COALESCE((SELECT MAX(ID_ZIP) FROM MAIN),0), COALESCE((SELECT MAX(ID) FROM MAIN),0))"
                    UltimoZip = Convert.ToInt64(Q.ExecuteScalar())
                End Using
                If Not Directory.Exists(Gbl_PathMiniature) Then Throw New DirectoryNotFoundException("Cartella ZIP non accessibile: " & Gbl_PathMiniature)
                UltimoZip = MotoreAggiornamento.MassimoIDZip(C, T, UltimoZip)
                For Each R As DataRow In Attuale.Rows
                    Dim Tipo As String = R("Esito").ToString()
                    If Tipo = "Invariata" Then Continue For
                    Dim Folder As String = R("Folder").ToString()
                    Using Q = C.CreateCommand()
                        Q.Transaction = T
                        Q.Parameters.AddWithValue("@folder", Folder)
                        Q.Parameters.AddWithValue("@data", DataScansione)
                        Select Case Tipo
                            Case "Nuova"
                                Dim Parti As String() = Folder.Split(New Char() {"\"c, "/"c}, StringSplitOptions.RemoveEmptyEntries)
                                Dim Origine As String = If(Parti.Length >= 2 AndAlso String.Equals(Parti(1), "CELL", StringComparison.OrdinalIgnoreCase), "CELL", "")
                                UltimoZip += 1
                                Q.CommandText = "INSERT INTO MAIN (ANNO,FOLDER,TITOLO,TOT_FOTO,ORIGINE,ULTIMA_SCANSIONE,PRESENTE,CATALOGATO,ID_ZIP,TAG) VALUES (@anno,@folder,@titolo,@foto,@origine,@data,1,0,@zip,CAST(@anno AS TEXT))"
                                Q.Parameters.AddWithValue("@anno", Integer.Parse(Parti(0)))
                                Q.Parameters.AddWithValue("@titolo", Path.GetFileName(Folder))
                                Q.Parameters.AddWithValue("@foto", Integer.Parse(R("Dopo").ToString()))
                                Q.Parameters.AddWithValue("@origine", Origine)
                                Q.Parameters.AddWithValue("@zip", UltimoZip)
                            Case "Senza foto", "Non più presente", "Già assente"
                                Q.Parameters.AddWithValue("@prima", Integer.Parse(R("Prima").ToString()))
                                Q.Parameters.AddWithValue("@presente", If(Tipo = "Già assente", 0, 1))
                                Dim Condizione As String = " WHERE FOLDER=@folder AND COALESCE(PRESENTE,1)=@presente AND COALESCE(TOT_FOTO,0)=@prima"
                                Q.CommandText = "SELECT ID_ZIP FROM MAIN" & Condizione
                                Dim Valore As Object = Q.ExecuteScalar()
                                If Valore Is Nothing Then Throw New IOException("Record cambiato: " & Folder)
                                If Valore IsNot DBNull.Value Then ZipDaEliminare.Add(Convert.ToInt64(Valore))
                                Q.CommandText = "DELETE FROM PICTURES WHERE ID_FOLDER IN (SELECT ID FROM MAIN" & Condizione & ")"
                                Q.ExecuteNonQuery()
                                Q.CommandText = "DELETE FROM MAIN" & Condizione
                            Case "Tag anno mancante"
                                Q.CommandText = "UPDATE MAIN SET TAG=CASE WHEN TRIM(COALESCE(TAG,''))='' THEN CAST(ANNO AS TEXT) ELSE RTRIM(TRIM(TAG),';') || ';' || CAST(ANNO AS TEXT) END WHERE FOLDER=@folder AND INSTR(';' || COALESCE(TAG,'') || ';', ';' || CAST(ANNO AS TEXT) || ';')=0"
                            Case "Modificata", "Ripristinata"
                                Q.CommandText = "UPDATE MAIN SET PRESENTE=1,TOT_FOTO=@foto,ULTIMA_SCANSIONE=@data,TAG=CASE WHEN INSTR(';' || COALESCE(TAG,'') || ';', ';' || CAST(ANNO AS TEXT) || ';')>0 THEN TAG WHEN TRIM(COALESCE(TAG,''))='' THEN CAST(ANNO AS TEXT) ELSE RTRIM(TRIM(TAG),';') || ';' || CAST(ANNO AS TEXT) END WHERE FOLDER=@folder AND COALESCE(TOT_FOTO,0)=@prima AND COALESCE(PRESENTE,1)=@presente"
                                Q.Parameters.AddWithValue("@foto", Integer.Parse(R("Dopo").ToString()))
                                Q.Parameters.AddWithValue("@prima", Integer.Parse(R("Prima").ToString()))
                                Q.Parameters.AddWithValue("@presente", If(Tipo = "Ripristinata", 0, 1))
                            Case Else
                                Throw New InvalidOperationException(Tipo)
                        End Select
                        If Q.ExecuteNonQuery() <> 1 Then Throw New IOException("Record cambiato: " & Folder)
                        N += 1
                    End Using
                Next
                ' Non eliminare ZIP ancora associati ad altri record.
                Using Q = C.CreateCommand()
                    Q.Transaction = T
                    Q.CommandText = "SELECT DISTINCT ID_ZIP FROM MAIN WHERE ID_ZIP IS NOT NULL"
                    Using Lettore = Q.ExecuteReader()
                        While Lettore.Read()
                            ZipDaEliminare.Remove(Lettore.GetInt64(0))
                        End While
                    End Using
                End Using
                T.Commit()
            End Using
        End Using
        ' I file vengono eliminati solo dopo il commit SQLite.
        For Each ID As Long In ZipDaEliminare
            Dim Nome As String = Path.Combine(RadiceZip, ID.ToString(System.Globalization.CultureInfo.InvariantCulture) & ".zip")
            Try
                File.Delete(Nome)
            Catch ex As Exception
                Avvisi.Add(Nome & " | " & ex.Message)
            End Try
        Next
        RegistroModifiche.AggiornaFileLog()
        Return N
    End Function

    Private Function Confronta(AnnoScelto As Integer, Cell As Boolean) As DataTable
        If Not Directory.Exists(Archivio) Then Throw New DirectoryNotFoundException(Archivio)
        Dim Disco As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        If AmbitoFisso IsNot Nothing AndAlso AmbitoFisso.Tipo = TipoAggiornamento.Cartella Then
            Dim Radice As String = AmbitoAggiornamento.PercorsoOriginale(Archivio, AmbitoFisso.Cartella)
            If Not Directory.Exists(Radice) Then Throw New DirectoryNotFoundException(Radice)
            MotoreAggiornamento.VerificaDirectorySenzaLink(Radice)
            Scansiona(Radice, Disco)
        ElseIf AmbitoFisso IsNot Nothing AndAlso AmbitoFisso.Tipo = TipoAggiornamento.Modificate Then
            For Each Folder As String In AmbitoFisso.Pendenti
                Dim P As String = AmbitoAggiornamento.PercorsoOriginale(Archivio, Folder)
                ' Le cartelle assenti saranno mostrate nell'anteprima.
                Dim Attributi As FileAttributes
                Try
                    Attributi = File.GetAttributes(P)
                Catch ex As FileNotFoundException
                    Continue For
                Catch ex As DirectoryNotFoundException
                    Continue For
                End Try
                If (Attributi And FileAttributes.Directory) = 0 OrElse (Attributi And FileAttributes.ReparsePoint) <> 0 Then
                    Throw New IOException("Cartella non scansionabile: " & P)
                End If
                MotoreAggiornamento.VerificaDirectorySenzaLink(P)
                Dim Foto As Integer = Form1.ElencoFotoOriginali(P).Length
                Disco.Add(Path.GetRelativePath(Archivio, P), Foto)
            Next
        Else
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
        End If
        Dim Esito As New DataTable()
        For Each Nome As String In {"Esito", "Folder", "Prima", "Dopo"}
            Esito.Columns.Add(Nome, GetType(String))
        Next
        For Each R As DataRow In CaricaCartelle().Rows
            Dim Folder As String = R("FOLDER").ToString()
            Dim A As Integer = Convert.ToInt32(R("ANNO"))
            If AmbitoFisso IsNot Nothing Then
                If Not AmbitoFisso.Comprende(Folder, A) Then Continue For
            Else
                If AnnoScelto <> 0 AndAlso A <> AnnoScelto Then Continue For
                Dim Parti As String() = Folder.Split(New Char() {"\"c, "/"c}, StringSplitOptions.RemoveEmptyEntries)
                If Cell AndAlso (Parti.Length < 2 OrElse Not String.Equals(Parti(1), "CELL", StringComparison.OrdinalIgnoreCase)) Then Continue For
            End If
            Dim Prima As Integer = If(R.IsNull("TOT_FOTO"), 0, Convert.ToInt32(R("TOT_FOTO")))
            Dim Presente As Boolean = R.IsNull("PRESENTE") OrElse Convert.ToInt32(R("PRESENTE")) <> 0
            Dim Dopo As Integer
            If Disco.TryGetValue(AmbitoAggiornamento.Normalizza(Folder), Dopo) Then
                If Dopo = 0 Then
                    ' La directory esiste, ma non contiene più foto dirette.
                    Esito.Rows.Add(If(Presente, "Senza foto", "Già assente"), Folder, Prima.ToString(), "0")
                Else
                    Esito.Rows.Add(If(Not Presente, "Ripristinata", If(Prima <> Dopo, "Modificata", If((";" & R("TAG").ToString() & ";").Contains(";" & R("ANNO").ToString() & ";"), "Invariata", "Tag anno mancante"))), Folder, Prima.ToString(), Dopo.ToString())
                End If
                Disco.Remove(AmbitoAggiornamento.Normalizza(Folder))
            Else
                Esito.Rows.Add(If(Presente, "Non più presente", "Già assente"), Folder, Prima.ToString(), "")
            End If
        Next
        For Each Coppia In Disco
            ' Un ramo senza foto dirette non ha un record fotografico proprio.
            If Coppia.Value > 0 Then Esito.Rows.Add("Nuova", Coppia.Key, "", Coppia.Value.ToString())
        Next
        Return Esito
    End Function

    Private Sub Scansiona(Cartella As String, Disco As Dictionary(Of String, Integer))
        If (File.GetAttributes(Cartella) And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Collegamento non scansionato: " & Cartella)
        Dim N As Integer = Form1.ElencoFotoOriginali(Cartella).Length
        Disco.Add(Path.GetRelativePath(Archivio, Cartella), N)
        For Each Sotto As String In Directory.GetDirectories(Cartella)
            Scansiona(Sotto, Disco)
        Next
    End Sub
End Class

