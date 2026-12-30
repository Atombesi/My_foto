Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Text

' Il registro e le modifiche a MAIN/PICTURES appartengono alla stessa transazione.
Friend Module RegistroModifiche
    Friend Const NomeTabella As String = "REGISTRO_MODIFICHE_MASTER"

    Friend ReadOnly Property PercorsoLog As String
        Get
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                "MY_foto", "My_foto_modifiche.log")
        End Get
    End Property

    Friend ReadOnly Property PercorsoLogFoto As String
        Get
            Return Path.Combine(Path.GetDirectoryName(PercorsoLog), "Foto_non_leggibili.log")
        End Get
    End Property

    Private ReadOnly BloccoLogFoto As New Object()

    Friend Sub RegistraErroreFoto(Nome As String, Errore As Exception)
        ' Registro cumulativo: ogni tentativo fallito lascia una riga consultabile.
        Dim Riga As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & vbTab &
            Path.GetFullPath(Nome) & vbTab & Errore.GetType().FullName & ": " &
            Errore.Message.Replace(vbCr, " ").Replace(vbLf, " ").Replace(vbTab, " ")
        SyncLock BloccoLogFoto
            Directory.CreateDirectory(Path.GetDirectoryName(PercorsoLogFoto))
            Using W As New StreamWriter(PercorsoLogFoto, True, New UTF8Encoding(False))
                If W.BaseStream.Length = 0 Then W.WriteLine("Data / ora" & vbTab & "Percorso completo fotografia" & vbTab & "Errore")
                W.WriteLine(Riga)
            End Using
        End SyncLock
    End Sub

    Friend Sub ApriLogFoto(Owner As IWin32Window)
        Try
            If Not File.Exists(PercorsoLogFoto) Then
                MessageBox.Show(Owner, "Non sono ancora stati registrati errori sulle fotografie.", "Log foto errate")
                Return
            End If
            Dim Info As New System.Diagnostics.ProcessStartInfo("notepad.exe") With {.UseShellExecute = False}
            Info.ArgumentList.Add(PercorsoLogFoto)
            System.Diagnostics.Process.Start(Info)
        Catch ex As Exception
            MessageBox.Show(Owner, ex.Message, "Log foto errate")
        End Try
    End Sub

    Friend Function ConnessioneMaster(Optional SolaLettura As Boolean = False) As SqliteConnection
        Return New SqliteConnection(New SqliteConnectionStringBuilder With {
            .DataSource = Gbl_PathDatabase,
            .Mode = If(SolaLettura, SqliteOpenMode.ReadOnly, SqliteOpenMode.ReadWrite),
            .Pooling = False
        }.ToString())
    End Function

    Friend Sub Inizializza()
        Using C = ConnessioneMaster()
            C.Open()
            Using T = C.BeginTransaction()
                Using Q = C.CreateCommand()
                    Q.Transaction = T
                    Q.CommandText =
"CREATE TABLE IF NOT EXISTS REGISTRO_MODIFICHE_MASTER (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    DATA TEXT NOT NULL DEFAULT (STRFTIME('%Y-%m-%d %H:%M:%f','now','localtime')),
    FOLDER TEXT NOT NULL,
    ID_ZIP INTEGER,
    TIPO TEXT NOT NULL,
    STRUTTURA INTEGER NOT NULL DEFAULT 0,
    PUBBLICATA TEXT
);
CREATE INDEX IF NOT EXISTS IX_REGISTRO_MASTER_PENDENTI ON REGISTRO_MODIFICHE_MASTER(PUBBLICATA, ID);

CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_MAIN_INS AFTER INSERT ON MAIN
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO, STRUTTURA)
    VALUES (NEW.FOLDER, NEW.ID_ZIP, 'Nuova cartella', 1);
END;
CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_MAIN_DEL AFTER DELETE ON MAIN
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO, STRUTTURA)
    VALUES (OLD.FOLDER, OLD.ID_ZIP, 'Cartella rimossa', 1);
END;
CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_MAIN_UPD AFTER UPDATE ON MAIN
WHEN OLD.FOLDER IS NOT NEW.FOLDER OR OLD.ANNO IS NOT NEW.ANNO
  OR OLD.TOT_FOTO IS NOT NEW.TOT_FOTO OR OLD.PRESENTE IS NOT NEW.PRESENTE
  OR OLD.ID_ZIP IS NOT NEW.ID_ZIP OR OLD.ORIGINE IS NOT NEW.ORIGINE
  OR OLD.TITOLO IS NOT NEW.TITOLO OR OLD.TAG IS NOT NEW.TAG
  OR OLD.NOTE IS NOT NEW.NOTE OR OLD.CATALOGATO IS NOT NEW.CATALOGATO
  OR OLD.PICTURES IS NOT NEW.PICTURES
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO, STRUTTURA)
    VALUES (NEW.FOLDER, NEW.ID_ZIP,
        RTRIM(
          CASE WHEN OLD.FOLDER IS NOT NEW.FOLDER OR OLD.ANNO IS NOT NEW.ANNO
                 OR OLD.TOT_FOTO IS NOT NEW.TOT_FOTO OR OLD.PRESENTE IS NOT NEW.PRESENTE
                 OR OLD.ID_ZIP IS NOT NEW.ID_ZIP OR OLD.ORIGINE IS NOT NEW.ORIGINE
               THEN 'Struttura / ZIP; ' ELSE '' END ||
          CASE WHEN OLD.TITOLO IS NOT NEW.TITOLO THEN 'Titolo; ' ELSE '' END ||
          CASE WHEN OLD.TAG IS NOT NEW.TAG THEN 'TAG; ' ELSE '' END ||
          CASE WHEN OLD.NOTE IS NOT NEW.NOTE THEN 'Note; ' ELSE '' END ||
          CASE WHEN OLD.CATALOGATO IS NOT NEW.CATALOGATO THEN 'Catalogato; ' ELSE '' END ||
          CASE WHEN OLD.PICTURES IS NOT NEW.PICTURES THEN 'Rappresentative; ' ELSE '' END,
          '; '),
        CASE WHEN OLD.FOLDER IS NOT NEW.FOLDER OR OLD.ANNO IS NOT NEW.ANNO
                OR OLD.TOT_FOTO IS NOT NEW.TOT_FOTO OR OLD.PRESENTE IS NOT NEW.PRESENTE
                OR OLD.ID_ZIP IS NOT NEW.ID_ZIP OR OLD.ORIGINE IS NOT NEW.ORIGINE
             THEN 1 ELSE 0 END);
END;
CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_PIC_INS AFTER INSERT ON PICTURES
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO)
    SELECT FOLDER, ID_ZIP, 'Immagine rappresentativa aggiunta' FROM MAIN WHERE ID=NEW.ID_FOLDER;
END;
CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_PIC_DEL AFTER DELETE ON PICTURES
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO)
    SELECT FOLDER, ID_ZIP, 'Immagine rappresentativa rimossa' FROM MAIN WHERE ID=OLD.ID_FOLDER;
END;
CREATE TRIGGER IF NOT EXISTS MYFOTO_REG_PIC_UPD AFTER UPDATE ON PICTURES
WHEN OLD.FILENAME IS NOT NEW.FILENAME OR OLD.IMMAGINE IS NOT NEW.IMMAGINE
BEGIN
    INSERT INTO REGISTRO_MODIFICHE_MASTER (FOLDER, ID_ZIP, TIPO)
    SELECT FOLDER, ID_ZIP, 'Immagine rappresentativa modificata' FROM MAIN WHERE ID=NEW.ID_FOLDER;
END;"
                    Q.ExecuteNonQuery()
                End Using
                T.Commit()
            End Using
        End Using
        AggiornaFileLog()
    End Sub

    Friend Function Carica(Optional SoloPendenti As Boolean = False) As DataTable
        Dim Dati As New DataTable()
        Using C = ConnessioneMaster(True)
            C.Open()
            Using Q = C.CreateCommand()
                Q.CommandText = "SELECT ID, DATA, FOLDER, ID_ZIP, TIPO, STRUTTURA, PUBBLICATA FROM " & NomeTabella &
                    If(SoloPendenti, " WHERE PUBBLICATA IS NULL", "") & " ORDER BY ID DESC"
                Using L = Q.ExecuteReader()
                    Dati.Load(L)
                End Using
            End Using
        End Using
        Return Dati
    End Function

    Friend Sub RegistraZip(Folder As String, IDZip As Long)
        Using C = ConnessioneMaster()
            C.Open()
            Using Q = C.CreateCommand()
                Q.CommandText = "INSERT INTO " & NomeTabella & " (FOLDER,ID_ZIP,TIPO,STRUTTURA) VALUES (@folder,@zip,'ZIP rigenerato',1)"
                Q.Parameters.AddWithValue("@folder", Folder)
                Q.Parameters.AddWithValue("@zip", IDZip)
                Q.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Friend Sub RegistraZipDaRigenerare(Dati As DataTable)
        If Dati.Rows.Count = 0 Then Return
        Using C = ConnessioneMaster()
            C.Open()
            Using T = C.BeginTransaction()
                For Each R As DataRow In Dati.Rows
                    Using Q = C.CreateCommand()
                        Q.Transaction = T
                        Q.CommandText = "INSERT INTO " & NomeTabella &
                            " (FOLDER,ID_ZIP,TIPO,STRUTTURA) SELECT @folder,@zip,'ZIP da rigenerare',1" &
                            " WHERE NOT EXISTS (SELECT 1 FROM " & NomeTabella &
                            " WHERE FOLDER=@folder COLLATE NOCASE AND ID_ZIP=@zip AND TIPO='ZIP da rigenerare' AND PUBBLICATA IS NULL)"
                        Q.Parameters.AddWithValue("@folder", R("FOLDER").ToString())
                        Q.Parameters.AddWithValue("@zip", Convert.ToInt64(R("ID_ZIP")))
                        Q.ExecuteNonQuery()
                    End Using
                Next
                T.Commit()
            End Using
        End Using
        AggiornaFileLog()
    End Sub

    Friend Function UltimoEvento() As Long
        Using C = ConnessioneMaster(True)
            C.Open()
            Using Q = C.CreateCommand()
                Q.CommandText = "SELECT COALESCE(MAX(ID),0) FROM " & NomeTabella
                Return Convert.ToInt64(Q.ExecuteScalar())
            End Using
        End Using
    End Function

    Friend Sub SegnaPubblicate(FinoA As Long, Versione As String, Optional CartelleEscluse As HashSet(Of String) = Nothing)
        Using C = ConnessioneMaster()
            C.Open()
            Using Q = C.CreateCommand()
                Q.CommandText = "UPDATE " & NomeTabella & " SET PUBBLICATA=@versione WHERE ID<=@id AND PUBBLICATA IS NULL"
                If CartelleEscluse IsNot Nothing AndAlso CartelleEscluse.Count > 0 Then
                    Dim Parametri As New List(Of String)
                    For Each Folder As String In CartelleEscluse
                        Dim P As String = "@esclusa" & Parametri.Count
                        Parametri.Add(P)
                        Q.Parameters.AddWithValue(P, AmbitoAggiornamento.Normalizza(Folder))
                    Next
                    Q.CommandText &= " AND RTRIM(REPLACE(FOLDER,'/','\'),'\') COLLATE NOCASE NOT IN (" &
                                     String.Join(",", Parametri) & ")"
                End If
                Q.Parameters.AddWithValue("@versione", Versione)
                Q.Parameters.AddWithValue("@id", FinoA)
                Q.ExecuteNonQuery()
            End Using
        End Using
        AggiornaFileLog()
    End Sub

    Friend Sub AggiornaFileLog()
        ' Il file di testo è una copia consultabile; SQLite rimane la fonte affidabile.
        Dim Temp As String = PercorsoLog & "." & Guid.NewGuid().ToString("N") & ".tmp"
        Try
            Dim Dati = Carica()
            Directory.CreateDirectory(Path.GetDirectoryName(PercorsoLog))
            Using W As New StreamWriter(Temp, False, New UTF8Encoding(False))
                W.WriteLine("Data" & vbTab & "Cartella" & vbTab & "Modifica" & vbTab & "Pubblicata")
                For Each R As DataRow In Dati.Rows
                    W.WriteLine(R("DATA").ToString() & vbTab & R("FOLDER").ToString() & vbTab &
                                R("TIPO").ToString() & vbTab & If(R.IsNull("PUBBLICATA"), "In attesa", R("PUBBLICATA").ToString()))
                Next
            End Using
            File.Move(Temp, PercorsoLog, True)
        Catch ex As Exception
            ' Un errore del file di consultazione non annulla un salvataggio già confermato.
            Diagnostics.Debug.WriteLine("Registro TXT: " & ex.Message)
        Finally
            Try
                If File.Exists(Temp) Then File.Delete(Temp)
            Catch
            End Try
        End Try
    End Sub

    Friend Sub RimuoviDallaCopia(C As SqliteConnection)
        ' Il registro è privato del Master; non serve nell'archivio Android.
        Using Q = C.CreateCommand()
            Q.CommandText = "DROP TRIGGER IF EXISTS MYFOTO_REG_MAIN_INS;" &
                            "DROP TRIGGER IF EXISTS MYFOTO_REG_MAIN_DEL;" &
                            "DROP TRIGGER IF EXISTS MYFOTO_REG_MAIN_UPD;" &
                            "DROP TRIGGER IF EXISTS MYFOTO_REG_PIC_INS;" &
                            "DROP TRIGGER IF EXISTS MYFOTO_REG_PIC_DEL;" &
                            "DROP TRIGGER IF EXISTS MYFOTO_REG_PIC_UPD;" &
                            "DROP TABLE IF EXISTS " & NomeTabella & ";"
            Q.ExecuteNonQuery()
            Q.CommandText = "VACUUM"
            Q.ExecuteNonQuery()
        End Using
    End Sub
End Module

