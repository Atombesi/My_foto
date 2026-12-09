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

        If String.IsNullOrWhiteSpace(Gbl_PathDatabase) OrElse
           String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
            MessageBox.Show("Configurare DATABASE e ARCHIVIO nel file:" &
                            Environment.NewLine & FileINI)
        End If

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
                Comando.CommandText = "SELECT ID, ANNO, FOLDER, TITOLO, TOT_FOTO, TAG, NOTE, PICTURES, ULTIMA_SCANSIONE, CATALOGATO, PRESENTE, ORIGINE FROM MAIN ORDER BY ANNO DESC, TITOLO COLLATE NOCASE"

                Using Lettore As SqliteDataReader = Comando.ExecuteReader()
                    Tabella.Load(Lettore)
                End Using
            End Using
        End Using

        Return Tabella

    End Function

    Public Sub SalvaCartella(ID As Long, Titolo As String, Tag As String, Note As String, Catalogato As Boolean)

        Dim Impostazioni As New SqliteConnectionStringBuilder With {
            .DataSource = Gbl_PathDatabase,
            .Mode = SqliteOpenMode.ReadWrite
        }

        Using Connessione As New SqliteConnection(Impostazioni.ToString())
            Connessione.Open()
            Using Comando As SqliteCommand = Connessione.CreateCommand()
                Comando.CommandText = "UPDATE MAIN SET TITOLO = @Titolo, TAG = @Tag, NOTE = @Note, CATALOGATO = @Catalogato WHERE ID = @ID"
                Comando.Parameters.AddWithValue("@Titolo", Titolo)
                Comando.Parameters.AddWithValue("@Tag", Tag)
                Comando.Parameters.AddWithValue("@Note", Note)
                Comando.Parameters.AddWithValue("@Catalogato", If(Catalogato, 1, 0))
                Comando.Parameters.AddWithValue("@ID", ID)

                If Comando.ExecuteNonQuery() <> 1 Then
                    Throw New InvalidOperationException("Cartella non trovata nel database.")
                End If
            End Using
        End Using

    End Sub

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
