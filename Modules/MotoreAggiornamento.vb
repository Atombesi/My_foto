Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Globalization
Imports System.Security.Cryptography
Imports System.Text

Friend Module MotoreAggiornamento
    Friend Class PianoZip
        Public Tutte As DataTable
        Public Interessate As DataTable
        Public DaRigenerare As DataTable
    End Class

    Friend Class PianoCopia
        Public DaCopiare As New List(Of Long)
        Public MancantiFuoriAmbito As New List(Of String)
        Public DifferentiFuoriAmbito As New List(Of String)
    End Class

    Friend Function PercorsoDropbox() As String
        Return ReadINIString(Path.Combine(Gbl_app_path, "My_foto.ini"), "ANDROID", "PATH_DROPBOX", "")
    End Function

    Private Function Interno(Radice As String, P As String) As Boolean
        Dim R As String = Path.GetRelativePath(Path.GetFullPath(Radice), Path.GetFullPath(P))
        Return Not Path.IsPathRooted(R) AndAlso R <> ".." AndAlso Not R.StartsWith("..\", StringComparison.Ordinal)
    End Function

    Friend Sub VerificaDirectorySenzaLink(Percorso As String)
        Dim D As New DirectoryInfo(Path.GetFullPath(Percorso))
        While D IsNot Nothing
            ' LinkTarget individua junction/link simbolici, senza escludere tutti i
            ' reparse point utilizzati dai servizi di sincronizzazione cloud.
            If D.Exists AndAlso D.LinkTarget IsNot Nothing Then Throw New IOException("Percorso con collegamento: " & D.FullName)
            D = D.Parent
        End While
    End Sub

    Friend Function ControllaPercorsi() As String
        Dim Dropbox As String = PercorsoDropbox()
        For Each P As String In {Gbl_PathArchivio, Gbl_PathMiniature, Dropbox}
            If String.IsNullOrWhiteSpace(P) OrElse Not Directory.Exists(P) Then
                Throw New IOException("Verificare i percorsi ARCHIVIO, MINIATURE e [ANDROID] PATH_DROPBOX nel file INI.")
            End If
        Next
        Dim Archivio As String = Path.GetFullPath(Gbl_PathArchivio)
        Dim Miniature As String = Path.GetFullPath(Gbl_PathMiniature)
        Dropbox = Path.GetFullPath(Dropbox)
        If Interno(Archivio, Miniature) OrElse Interno(Miniature, Archivio) OrElse
           Interno(Archivio, Dropbox) OrElse Interno(Dropbox, Archivio) OrElse
           Interno(Miniature, Dropbox) OrElse Interno(Dropbox, Miniature) Then
            Throw New IOException("I percorsi di archivio, miniature e Dropbox devono essere separati.")
        End If
        VerificaDirectorySenzaLink(Archivio)
        VerificaDirectorySenzaLink(Miniature)
        VerificaDirectorySenzaLink(Dropbox)
        VerificaDirectorySenzaLink(Path.Combine(Dropbox, "Miniature"))
        If String.Equals(Path.GetFullPath(Gbl_PathDatabase), Path.Combine(Dropbox, "MY_foto.db"), StringComparison.OrdinalIgnoreCase) Then
            Throw New IOException("Il database Master non può coincidere con il database pubblicato.")
        End If
        Return Dropbox
    End Function

    Friend Function MassimoIDZip(C As SqliteConnection, T As SqliteTransaction, Attuale As Long) As Long
        Using Q = C.CreateCommand()
            Q.Transaction = T
            Q.CommandText = "SELECT COALESCE(MAX(ID_ZIP),0) FROM " & RegistroModifiche.NomeTabella
            Attuale = Math.Max(Attuale, Convert.ToInt64(Q.ExecuteScalar()))
        End Using
        Dim Dropbox As String = PercorsoDropbox()
        Dim PercorsoRemoto As String = If(String.IsNullOrWhiteSpace(Dropbox), "", Path.Combine(Dropbox, "Miniature"))
        For Each Radice As String In {Gbl_PathMiniature, PercorsoRemoto}
            If Not Directory.Exists(Radice) Then Continue For
            For Each Nome As String In Directory.EnumerateFiles(Radice, "*.zip")
                Dim ID As Long
                If Long.TryParse(Path.GetFileNameWithoutExtension(Nome), ID) Then Attuale = Math.Max(Attuale, ID)
            Next
        Next
        Return Attuale
    End Function

    Private Function Presenti() As DataTable
        Dim Tutte As DataTable = CaricaCartelle()
        Dim Dati As DataTable = Tutte.Clone()
        For Each R As DataRow In Tutte.Rows
            If R.IsNull("PRESENTE") OrElse Convert.ToInt32(R("PRESENTE")) <> 0 Then Dati.ImportRow(R)
        Next
        Return Dati
    End Function

    Private Function Seleziona(Dati As DataTable, Ambito As AmbitoAggiornamento) As DataTable
        ' Un database completo include anche interventi strutturali già fatti in altre
        ' cartelle: i loro ZIP devono essere pronti prima della pubblicazione.
        Dim Strutturali As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each R As DataRow In RegistroModifiche.Carica(True).Rows
            If Convert.ToInt32(R("STRUTTURA")) <> 0 Then Strutturali.Add(AmbitoAggiornamento.Normalizza(R("FOLDER").ToString()))
        Next
        Dim Risultato As DataTable = Dati.Clone()
        For Each R As DataRow In Dati.Rows
            Dim Folder As String = R("FOLDER").ToString()
            If Ambito.Comprende(Folder, Convert.ToInt32(R("ANNO"))) OrElse
                Strutturali.Contains(AmbitoAggiornamento.Normalizza(Folder)) Then Risultato.ImportRow(R)
        Next
        Return Risultato
    End Function

    Private Sub AssociaIDMancanti(Interessate As DataTable)
        Dim Mancanti As New List(Of Long)
        For Each R As DataRow In Interessate.Rows
            If R.IsNull("ID_ZIP") Then Mancanti.Add(Convert.ToInt64(R("ID")))
        Next
        If Mancanti.Count = 0 Then Return
        Using C = RegistroModifiche.ConnessioneMaster()
            C.Open()
            Using T = C.BeginTransaction()
                Dim Massimo As Long
                Using Q = C.CreateCommand()
                    Q.Transaction = T
                    Q.CommandText = "SELECT MAX(COALESCE((SELECT MAX(ID_ZIP) FROM MAIN),0), COALESCE((SELECT MAX(ID) FROM MAIN),0))"
                    Massimo = MassimoIDZip(C, T, Convert.ToInt64(Q.ExecuteScalar()))
                End Using
                For Each ID As Long In Mancanti
                    Massimo += 1
                    Using Q = C.CreateCommand()
                        Q.Transaction = T
                        Q.CommandText = "UPDATE MAIN SET ID_ZIP=@zip WHERE ID=@id AND ID_ZIP IS NULL"
                        Q.Parameters.AddWithValue("@zip", Massimo)
                        Q.Parameters.AddWithValue("@id", ID)
                        If Q.ExecuteNonQuery() <> 1 Then Throw New IOException("Associazione ZIP cambiata durante l'aggiornamento.")
                    End Using
                Next
                T.Commit()
            End Using
        End Using
        RegistroModifiche.AggiornaFileLog()
    End Sub

    Friend Function NomeZip(ID As Long) As String
        If ID <= 0 Then Throw New IOException("ID_ZIP non valido: " & ID)
        Return ID.ToString(CultureInfo.InvariantCulture) & ".zip"
    End Function

    Private Function VerificaZip(R As DataRow) As Integer
        Dim P As String = AmbitoAggiornamento.PercorsoOriginale(Gbl_PathArchivio, R("FOLDER").ToString())
        If Not Directory.Exists(P) Then Throw New DirectoryNotFoundException(P)
        Dim D As New DirectoryInfo(P)
        While D IsNot Nothing
            If (D.Attributes And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Collegamento non scansionabile: " & D.FullName)
            D = D.Parent
        End While
        Return Form1.VerificaContenutoZip(Path.Combine(Gbl_PathMiniature, NomeZip(Convert.ToInt64(R("ID_ZIP")))), P)
    End Function

    Friend Function PreparaZip(Ambito As AmbitoAggiornamento, Progresso As IProgress(Of String)) As PianoZip
        Progresso.Report("Preparazione della verifica ZIP...")
        Dim Dati As DataTable = Presenti()
        AssociaIDMancanti(Seleziona(Dati, Ambito))
        Dati = Presenti()

        Dim Piano As New PianoZip With {.Tutte = Dati, .Interessate = Seleziona(Dati, Ambito)}
        Piano.DaRigenerare = Piano.Interessate.Clone()
        Dim IDs As New HashSet(Of Long)
        For Each R As DataRow In Dati.Rows
            If R.IsNull("ID_ZIP") Then Throw New IOException("Cartella senza ID_ZIP fuori ambito: " & R("FOLDER").ToString() &
                ". Eseguire prima un aggiornamento dell'anno interessato o dell'intero archivio.")
            If Not IDs.Add(Convert.ToInt64(R("ID_ZIP"))) Then Throw New IOException("ID_ZIP duplicato: " & R("ID_ZIP").ToString())
        Next
        Dim N As Integer = 0
        For Each R As DataRow In Piano.Interessate.Rows
            N += 1
            If VerificaZip(R) <> 0 Then Piano.DaRigenerare.ImportRow(R)
            If N Mod 10 = 0 OrElse N = Piano.Interessate.Rows.Count Then
                Progresso.Report("Verifica ZIP: " & N & "/" & Piano.Interessate.Rows.Count)
            End If
        Next
        RegistroModifiche.RegistraZipDaRigenerare(Piano.DaRigenerare)
        Return Piano
    End Function

    Friend Sub VerificaRigenerati(Piano As PianoZip, Progresso As IProgress(Of String), ZipIgnorati As HashSet(Of Long))
        Dim N As Integer = 0
        For Each R As DataRow In Piano.Interessate.Rows
            N += 1
            If Not ZipIgnorati.Contains(Convert.ToInt64(R("ID_ZIP"))) Then
                If VerificaZip(R) <> 0 Then Throw New IOException("ZIP non aggiornato: " & R("FOLDER").ToString())
            End If
            If N Mod 10 = 0 OrElse N = Piano.Interessate.Rows.Count Then Progresso.Report("Controllo finale ZIP: " & N & "/" & Piano.Interessate.Rows.Count)
        Next
    End Sub

    Private Function ZipUguali(A As String, B As String) As Boolean
        Dim Uno As New FileInfo(A)
        Dim Due As New FileInfo(B)
        If Not Uno.Exists OrElse Not Due.Exists OrElse Uno.Length <> Due.Length Then Return False
        If Uno.LastWriteTimeUtc = Due.LastWriteTimeUtc Then Return True
        ' SyncBackFree o Dropbox possono impostare una data diversa pur avendo copiato gli stessi byte.
        Dim HashUno As Byte(), HashDue As Byte()
        Using F As FileStream = File.OpenRead(A)
            HashUno = SHA256.HashData(F)
        End Using
        Using F As FileStream = File.OpenRead(B)
            HashDue = SHA256.HashData(F)
        End Using
        Return HashUno.SequenceEqual(HashDue)
    End Function

    Friend Function PreparaCopia(Piano As PianoZip, Dropbox As String, Progresso As IProgress(Of String), ZipIgnorati As HashSet(Of Long)) As PianoCopia
        Dim Risultato As New PianoCopia
        Dim IDs As New HashSet(Of Long)
        For Each R As DataRow In Piano.Interessate.Rows
            IDs.Add(Convert.ToInt64(R("ID_ZIP")))
        Next
        Dim N As Integer = 0
        For Each R As DataRow In Piano.Tutte.Rows
            N += 1
            Dim ID As Long = Convert.ToInt64(R("ID_ZIP"))
            ' Solo gli ZIP con errori di fotografia esplicitamente autorizzati sono esclusi.
            If ZipIgnorati.Contains(ID) Then Continue For
            Dim Nome As String = NomeZip(ID)
            Dim A As String = Path.Combine(Gbl_PathMiniature, Nome)
            Dim B As String = Path.Combine(Dropbox, "Miniature", Nome)
            If IDs.Contains(ID) Then
                If Not File.Exists(A) Then Throw New FileNotFoundException("ZIP locale mancante: " & Nome)
                If Not ZipUguali(A, B) Then Risultato.DaCopiare.Add(ID)
            ElseIf Not File.Exists(B) Then
                Risultato.MancantiFuoriAmbito.Add(R("FOLDER").ToString())
            ElseIf File.Exists(A) AndAlso Not ZipUguali(A, B) Then
                Risultato.DifferentiFuoriAmbito.Add(R("FOLDER").ToString())
            End If
            If N Mod 25 = 0 OrElse N = Piano.Tutte.Rows.Count Then Progresso.Report("Confronto con Dropbox locale: " & N & "/" & Piano.Tutte.Rows.Count)
        Next
        Return Risultato
    End Function

    Friend Sub CopiaZip(IDs As List(Of Long), Dropbox As String, Progresso As IProgress(Of String))
        Dim Destinazione As String = Path.Combine(Dropbox, "Miniature")
        VerificaDirectorySenzaLink(Destinazione)
        Directory.CreateDirectory(Destinazione)
        Dim N As Integer = 0
        For Each ID As Long In IDs
            Dim Nome As String = NomeZip(ID)
            Dim A As String = Path.Combine(Gbl_PathMiniature, Nome)
            Dim B As String = Path.Combine(Destinazione, Nome)
            Dim Temp As String = B & "." & Guid.NewGuid().ToString("N") & ".tmp"
            Try
                If Not ZipUguali(A, B) Then
                    File.Copy(A, Temp)
                    File.SetLastWriteTimeUtc(Temp, File.GetLastWriteTimeUtc(A))
                    File.Move(Temp, B, True)
                End If
                If Not ZipUguali(A, B) Then Throw New IOException("Copia ZIP non verificata: " & Nome)
            Finally
                If File.Exists(Temp) Then File.Delete(Temp)
            End Try
            N += 1
            Progresso.Report("Copia ZIP su Dropbox: " & N & "/" & IDs.Count)
        Next
    End Sub

    Friend Function PubblicaDatabase(Dropbox As String, UltimoEvento As Long, Progresso As IProgress(Of String), CartelleInAttesa As HashSet(Of String)) As String
        Dim DbDest As String = Path.Combine(Dropbox, "MY_foto.db")
        Dim Manifest As String = Path.Combine(Dropbox, "My_foto_update.txt")
        Dim Suffisso As String = "." & Guid.NewGuid().ToString("N") & ".tmp"
        Dim DbTemp As String = DbDest & Suffisso
        Dim TxtTemp As String = Manifest & Suffisso
        Try
            Progresso.Report("Creazione della copia completa del database...")
            If RegistroModifiche.UltimoEvento() <> UltimoEvento Then Throw New IOException("Il Master è cambiato durante la preparazione. Ripetere l'aggiornamento.")
            Using C As SqliteConnection = RegistroModifiche.ConnessioneMaster(True),
                  D As New SqliteConnection(New SqliteConnectionStringBuilder With {
                      .DataSource = DbTemp, .Mode = SqliteOpenMode.ReadWriteCreate, .Pooling = False
                  }.ToString())
                C.Open()
                D.Open()
                C.BackupDatabase(D)
                Using Q = D.CreateCommand()
                    Q.CommandText = "PRAGMA journal_mode=DELETE"
                    Q.ExecuteScalar()
                End Using
                RegistroModifiche.RimuoviDallaCopia(D)
                Using Q = D.CreateCommand()
                    Q.CommandText = "PRAGMA integrity_check"
                    If Q.ExecuteScalar().ToString() <> "ok" Then Throw New IOException("Copia database non integra.")
                End Using
            End Using
            If RegistroModifiche.UltimoEvento() <> UltimoEvento Then Throw New IOException("Il Master è cambiato durante la copia. Ripetere l'aggiornamento.")
            Dim DataVersione As DateTime = DateTime.Now
            DataVersione = DataVersione.AddTicks(-(DataVersione.Ticks Mod TimeSpan.TicksPerSecond))
            If File.Exists(Manifest) Then
                Dim Precedente As DateTime
                Dim Testo As String = File.ReadAllText(Manifest).Trim()
                If Testo.StartsWith("VERSION=", StringComparison.Ordinal) AndAlso
                   DateTime.TryParseExact(Testo.Substring(8), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, Precedente) AndAlso
                   Precedente >= DataVersione Then
                    DataVersione = Precedente.AddSeconds(1)
                End If
            End If
            Dim Versione As String = DataVersione.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            File.WriteAllText(TxtTemp, "VERSION=" & Versione & Environment.NewLine, New UTF8Encoding(False))
            Progresso.Report("Pubblicazione database e versione...")
            File.Move(DbTemp, DbDest, True)
            File.Move(TxtTemp, Manifest, True)
            RegistroModifiche.SegnaPubblicate(UltimoEvento, Versione, CartelleInAttesa)
            Return Versione
        Finally
            If File.Exists(DbTemp) Then File.Delete(DbTemp)
            If File.Exists(TxtTemp) Then File.Delete(TxtTemp)
        End Try
    End Function
End Module

