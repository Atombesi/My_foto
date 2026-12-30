Imports System.Globalization
Imports System.IO
Imports System.Text
Imports Microsoft.Data.Sqlite
Imports System.Data
Module Codice

    Public Gbl_app_path As String
    Public Gbl_PathDatabase As String
    Public Gbl_PathArchivio As String
    Public Gbl_MaxPictures As Integer = 5
    Public Gbl_PictureSize As Integer = 100
    Public Gbl_PictureQuality As Integer = 80
    Public Gbl_PathMiniature As String
    Public Gbl_MiniatureSize As Integer = 200
    Public Gbl_MiniatureQuality As Integer = 80
    Public Gbl_MiniatureExcludeExtensions As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {".psd"}

    Public Sub Read_ini()

        Gbl_app_path = AppContext.BaseDirectory

        ' In sviluppo risale dalla cartella bin alla cartella del progetto.
        Dim Cartella As New DirectoryInfo(Gbl_app_path)

        While Cartella IsNot Nothing
            If String.Equals(Cartella.Name, "bin", StringComparison.OrdinalIgnoreCase) Then
                If Cartella.Parent IsNot Nothing Then
                    Gbl_app_path = Cartella.Parent.FullName
                End If
                Exit While
            End If
            Cartella = Cartella.Parent
        End While

        Dim FileINI As String = Path.Combine(Gbl_app_path, "My_foto.ini")
        Dim K As String = "GENERAL"

        If Not File.Exists(FileINI) Then
            File.WriteAllText(FileINI, "[GENERAL]" & Environment.NewLine &
                              "DATABASE=" & Environment.NewLine &
                              "ARCHIVIO=" & Environment.NewLine)
        End If

        Gbl_PathDatabase = ReadINIString(FileINI, K, "DATABASE", "")
        Gbl_PathArchivio = ReadINIString(FileINI, K, "ARCHIVIO", "")
        Gbl_MaxPictures = LeggiInteroINI(FileINI, K, "MAX_PICTURES", 5, 0, Integer.MaxValue)
        Gbl_PictureSize = LeggiInteroINI(FileINI, K, "PICTURE_SIZE", 100, 1, 4096)
        Gbl_PictureQuality = LeggiInteroINI(FileINI, K, "PICTURE_QUALITY", 80, 1, 100)

        Gbl_PathMiniature = ReadINIString(FileINI, "MINIATURE", "PATH", Path.Combine(Gbl_app_path, "Miniature"))
        Gbl_MiniatureSize = LeggiInteroINI(FileINI, "MINIATURE", "SIZE", 200, 1, 4096)
        Gbl_MiniatureQuality = LeggiInteroINI(FileINI, "MINIATURE", "QUALITY", 80, 1, 100)
        Dim Escluse As String = ReadINIString(FileINI, "MINIATURE", "EXCLUDE_EXTENSIONS", "PSD")
        Gbl_MiniatureExcludeExtensions.Clear()
        For Each Voce As String In Escluse.Split(New Char() {";"c, ","c}, StringSplitOptions.RemoveEmptyEntries)
            Dim Estensione As String = Voce.Trim().TrimStart("."c)
            If Estensione <> "" Then Gbl_MiniatureExcludeExtensions.Add("." & Estensione)
        Next

        If String.IsNullOrWhiteSpace(Gbl_PathDatabase) OrElse
           String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
            MessageBox.Show("Configurare DATABASE e ARCHIVIO nel file:" &
                            Environment.NewLine & FileINI)
        End If

        If File.Exists(Gbl_PathDatabase) Then RegistroModifiche.Inizializza()

    End Sub
    Private Function LeggiInteroINI(FileINI As String, Sezione As String, Chiave As String, DefaultValue As Integer, Minimo As Integer, Massimo As Integer) As Integer
        Dim Valore As Integer
        If Integer.TryParse(ReadINIString(FileINI, Sezione, Chiave, DefaultValue.ToString()), Valore) AndAlso
            Valore >= Minimo AndAlso Valore <= Massimo Then
            Return Valore
        End If
        MessageBox.Show("Parametro INI non valido: " & Chiave & ". Utilizzato valore " & DefaultValue.ToString())
        Return DefaultValue
    End Function

    Public Function CaricaCartelle() As DataTable

        If Not File.Exists(Gbl_PathDatabase) Then
            Throw New FileNotFoundException("Database non trovato: " & Gbl_PathDatabase)
        End If

        Dim Impostazioni As New SqliteConnectionStringBuilder With {
            .DataSource = Gbl_PathDatabase,
            .Mode = SqliteOpenMode.ReadOnly
        }

        Dim Tabella As New DataTable()

        Using Connessione As New SqliteConnection(Impostazioni.ToString())
            Connessione.Open()

            Using Comando As SqliteCommand = Connessione.CreateCommand()
                Comando.CommandText = "SELECT ID, ANNO, FOLDER, TITOLO, TOT_FOTO, TAG, NOTE, PICTURES, ULTIMA_SCANSIONE, CATALOGATO, PRESENTE, ORIGINE, ID_ZIP FROM MAIN ORDER BY ANNO DESC, TITOLO COLLATE NOCASE"

                Using Lettore As SqliteDataReader = Comando.ExecuteReader()
                    Tabella.Load(Lettore)
                End Using
            End Using
        End Using

        Return Tabella

    End Function

    Public Class MiniaturaCatalogo
        Public Property ID As Long
        Public Property Nome As String
        Public Property Dati As Byte()
        Public Property Modificata As Boolean
    End Class

    Public Function CaricaMiniature(ID As Long, Ordine As String) As List(Of MiniaturaCatalogo)
        Dim Risultato As New List(Of MiniaturaCatalogo)
        Dim Impostazioni As New SqliteConnectionStringBuilder With {.DataSource = Gbl_PathDatabase, .Mode = SqliteOpenMode.ReadOnly}
        Using Connessione As New SqliteConnection(Impostazioni.ToString())
            Connessione.Open()
            Using Comando = Connessione.CreateCommand()
                Comando.CommandText = "SELECT ID, FILENAME, IMMAGINE FROM PICTURES WHERE ID_FOLDER = @ID"
                Comando.Parameters.AddWithValue("@ID", ID)
                Dim Immagini As New Dictionary(Of Long, MiniaturaCatalogo)
                Using Lettore = Comando.ExecuteReader()
                    While Lettore.Read()
                        Dim M As New MiniaturaCatalogo With {.ID = Lettore.GetInt64(0), .Nome = If(Lettore.IsDBNull(1), "", Lettore.GetString(1)), .Dati = DirectCast(Lettore.GetValue(2), Byte())}
                        Immagini.Add(M.ID, M)
                    End While
                End Using
                For Each Parte As String In Ordine.Split(","c)
                    Dim Chiave As Long
                    If Long.TryParse(Parte, Chiave) AndAlso Immagini.ContainsKey(Chiave) Then
                        Risultato.Add(Immagini(Chiave))
                        Immagini.Remove(Chiave)
                    End If
                Next
                For Each M In Immagini.Values
                    Risultato.Add(M)
                Next
            End Using
        End Using
        Return Risultato
    End Function

    Public Function SalvaCartella(ID As Long, Titolo As String, Tag As String, Note As String, Catalogato As Boolean, Miniature As List(Of MiniaturaCatalogo), Optional TagEreditati As Dictionary(Of Long, String) = Nothing) As String
        Dim Impostazioni As New SqliteConnectionStringBuilder With {.DataSource = Gbl_PathDatabase, .Mode = SqliteOpenMode.ReadWrite, .ForeignKeys = True}
        Dim IDs As New List(Of Long)
        Using Connessione As New SqliteConnection(Impostazioni.ToString())
            Connessione.Open()
            Using Transazione = Connessione.BeginTransaction()
                For Each M In Miniature
                    If M.ID > 0 Then
                        IDs.Add(M.ID)
                        If M.Modificata Then
                            Using Comando = Connessione.CreateCommand()
                                Comando.Transaction = Transazione
                                Comando.CommandText = "UPDATE PICTURES SET IMMAGINE=@Dati WHERE ID=@PictureID AND ID_FOLDER=@ID"
                                Comando.Parameters.Add("@Dati", SqliteType.Blob).Value = M.Dati
                                Comando.Parameters.AddWithValue("@PictureID", M.ID)
                                Comando.Parameters.AddWithValue("@ID", ID)
                                If Comando.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Immagine rappresentativa non trovata.")
                            End Using
                        End If
                    Else
                        Using Comando = Connessione.CreateCommand()
                            Comando.Transaction = Transazione
                            Comando.CommandText = "INSERT INTO PICTURES (ID_FOLDER,FILENAME,IMMAGINE) VALUES (@ID,@Nome,@Dati)"
                            Comando.Parameters.AddWithValue("@ID", ID)
                            Comando.Parameters.AddWithValue("@Nome", M.Nome)
                            Comando.Parameters.Add("@Dati", SqliteType.Blob).Value = M.Dati
                            Comando.ExecuteNonQuery()
                            Comando.Parameters.Clear()
                            Comando.CommandText = "SELECT last_insert_rowid()"
                            IDs.Add(Convert.ToInt64(Comando.ExecuteScalar()))
                        End Using
                    End If
                Next
                Dim Ordine As String = String.Join(",", IDs)
                Using Comando = Connessione.CreateCommand()
                    Comando.Transaction = Transazione
                    Comando.CommandText = "DELETE FROM PICTURES WHERE ID_FOLDER = @ID"
                    If IDs.Count > 0 Then Comando.CommandText &= " AND ID NOT IN (" & Ordine & ")"
                    Comando.Parameters.AddWithValue("@ID", ID)
                    Comando.ExecuteNonQuery()
                    Comando.Parameters.Clear()
                    Comando.CommandText = "UPDATE MAIN SET TITOLO=@Titolo, TAG=@Tag, NOTE=@Note, CATALOGATO=@Catalogato, PICTURES=@Pictures WHERE ID=@ID"
                    Comando.Parameters.AddWithValue("@Titolo", Titolo)
                    Comando.Parameters.AddWithValue("@Tag", Tag)
                    Comando.Parameters.AddWithValue("@Note", Note)
                    Comando.Parameters.AddWithValue("@Catalogato", If(Catalogato, 1, 0))
                    Comando.Parameters.AddWithValue("@Pictures", Ordine)
                    Comando.Parameters.AddWithValue("@ID", ID)
                    If Comando.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Cartella non trovata.")
                End Using
                If TagEreditati IsNot Nothing Then
                    For Each Voce In TagEreditati
                        Using Comando = Connessione.CreateCommand()
                            Comando.Transaction = Transazione
                            Comando.CommandText = "UPDATE MAIN SET TAG=@Tag, CATALOGATO=1 WHERE ID=@ID"
                            Comando.Parameters.AddWithValue("@Tag", Voce.Value)
                            Comando.Parameters.AddWithValue("@ID", Voce.Key)
                            If Comando.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Sottocartella non trovata.")
                        End Using
                    Next
                End If
                Transazione.Commit()
                RegistroModifiche.AggiornaFileLog()
                Return Ordine
            End Using
        End Using
    End Function

    Private ReadOnly Estensioni As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase) From {
            ".tif", ".tiff",
            ".bmp",
            ".jpg", ".jpeg",
            ".gif",
            ".png",
            ".psd",
            ".heic",
            ".webp"
        }

    Public Function ScansionaArchivio(PercorsoArchivio As String, PercorsoCSV As String, Optional Anno As Integer = 0) As Integer

        If Not Directory.Exists(PercorsoArchivio) Then
            Throw New DirectoryNotFoundException(PercorsoArchivio)
        End If

        Dim CartelleAnni As New List(Of String)
        Dim TotaleCartelle As Integer = 0

        Dim DataScansione As String =
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss",
                                      CultureInfo.InvariantCulture)

        ' Individua le cartelle annuali da scansionare
        If Anno = 0 Then

            For Each Cartella As String In Directory.GetDirectories(PercorsoArchivio)

                Dim Nome As String = Path.GetFileName(Cartella)
                Dim AnnoCartella As Integer

                If Nome.Length = 4 AndAlso
                       Integer.TryParse(Nome, AnnoCartella) AndAlso
                       AnnoCartella >= 1000 AndAlso AnnoCartella <= 9999 Then

                    CartelleAnni.Add(Cartella)

                End If

            Next

        Else

            Dim Cartella As String =
                    Path.Combine(PercorsoArchivio, Anno.ToString("0000"))

            If Not Directory.Exists(Cartella) Then
                Throw New DirectoryNotFoundException(Cartella)
            End If

            CartelleAnni.Add(Cartella)

        End If

        CartelleAnni.Sort()

        ' Utilizza un file temporaneo per evitare CSV incompleti
        Dim FileTemporaneo As String = PercorsoCSV & ".tmp"

        Try

            Using Writer As New StreamWriter(
                    FileTemporaneo, False, New UTF8Encoding(True))

                Writer.WriteLine("ANNO;FOLDER;TITOLO;TOT_FOTO;ULTIMA_SCANSIONE;ORIGINE")

                For Each Cartella As String In CartelleAnni

                    Dim AnnoCorrente As Integer =
                            Integer.Parse(Path.GetFileName(Cartella))

                    TotaleCartelle += ScansionaCartella(
                            PercorsoArchivio,
                            Cartella,
                            AnnoCorrente,
                            DataScansione,
                            Writer)

                Next

            End Using

            ' Sostituisce il CSV solo a scansione completata
            File.Move(FileTemporaneo, PercorsoCSV, True)

        Catch

            If File.Exists(FileTemporaneo) Then
                File.Delete(FileTemporaneo)
            End If

            Throw

        End Try

        Return TotaleCartelle

    End Function


    Private Function ScansionaCartella(PercorsoArchivio As String, Cartella As String, Anno As Integer, DataScansione As String, Writer As StreamWriter) As Integer

        Dim TotFoto As Integer = 0
        Dim TotaleCartelle As Integer = 0

        ' Conta le immagini presenti direttamente nella cartella
        For Each NomeFile As String In Directory.EnumerateFiles(Cartella)

            Dim Estensione As String = Path.GetExtension(NomeFile)

            If Estensioni.Contains(Estensione) Then
                TotFoto += 1
            End If

        Next

        ' Registra solo le cartelle contenenti immagini
        If TotFoto > 0 Then

            Dim Folder As String =
            Path.GetRelativePath(PercorsoArchivio, Cartella)

            Dim Titolo As String = Path.GetFileName(Cartella)

            ' Determina l'origine delle fotografie
            Dim Origine As String = ""

            Dim Parti() As String =
            Folder.Split(Path.DirectorySeparatorChar)

            If Parti.Length >= 2 Then

                If String.Equals(Parti(1), "Cell",
                             StringComparison.OrdinalIgnoreCase) Then

                    Origine = "CELL"

                End If

            End If

            Dim Riga As String = String.Join(";", {
            Anno.ToString(),
            CampoCSV(Folder),
            CampoCSV(Titolo),
            TotFoto.ToString(),
            DataScansione,
            CampoCSV(Origine)
        })

            Writer.WriteLine(Riga)

            TotaleCartelle += 1

        End If

        ' Scansiona ricorsivamente le sottocartelle
        For Each SottoCartella As String In Directory.GetDirectories(Cartella)

            ' Evita collegamenti simbolici e junction
            Dim Attributi As FileAttributes =
            File.GetAttributes(SottoCartella)

            If (Attributi And FileAttributes.ReparsePoint) = 0 Then

                TotaleCartelle += ScansionaCartella(
                PercorsoArchivio,
                SottoCartella,
                Anno,
                DataScansione,
                Writer)

            End If

        Next

        Return TotaleCartelle

    End Function

    Private Function CampoCSV(Valore As String) As String

        Return """" & Valore.Replace("""", """""") & """"

    End Function

End Module

