Imports System.IO
Imports System.IO.Compression
Imports System.Drawing.Imaging
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Diagnostics
Imports System.Data

Public Class Form_CreaMiniature
    Inherits Form

    Private ReadOnly Stato As New Label()
    Private ReadOnly Dettaglio As New Label()
    Private ReadOnly BarraCartelle As New ProgressBar()
    Private ReadOnly BarraFoto As New ProgressBar()
    Private ReadOnly BtnStop As New Button()
    Private ReadOnly LogErrori As New TextBox()
    Private ReadOnly BtnCopiaLog As New Button()
    Private ReadOnly BtnLogFoto As New Button With {.Text = "Apri log foto errate", .Enabled = False}
    Private ReadOnly Annullamento As New CancellationTokenSource()
    Private ReadOnly Dati As DataTable
    Private ReadOnly Destinazione As String
    Private ReadOnly Archivio As String
    Private ReadOnly Dimensione As Integer
    Private ReadOnly Qualita As Integer
    Private Attivo As Boolean = True

    Private ReadOnly Forza As Boolean
    Private ReadOnly ChiudiAutomaticamente As Boolean
    Private Successo As Boolean
    Private Terminata As Boolean
    Private NumeroFotoErrate As Integer
    Private ErroriNonFoto As Integer
    Private ReadOnly ZipNonAggiornati As New HashSet(Of Long)

    Friend ReadOnly Property CompletataConErroriFoto As Boolean
        Get
            Return Terminata AndAlso ErroriNonFoto = 0 AndAlso NumeroFotoErrate > 0 AndAlso ZipNonAggiornati.Count > 0
        End Get
    End Property

    Friend ReadOnly Property FotoErrate As Integer
        Get
            Return NumeroFotoErrate
        End Get
    End Property

    Friend ReadOnly Property ZipConErroriFoto As HashSet(Of Long)
        Get
            Return New HashSet(Of Long)(ZipNonAggiornati)
        End Get
    End Property

    Friend ReadOnly Property Completata As Boolean
        Get
            Return Successo
        End Get
    End Property

    Public Sub New(Tabella As DataTable, Optional Rigenera As Boolean = False, Optional DimensioneTemporanea As Integer = 0, Optional ChiudiAlTermine As Boolean = False)
        Forza = Rigenera
        ChiudiAutomaticamente = ChiudiAlTermine
        Dati = Tabella.Copy()
        Destinazione = Path.GetFullPath(Gbl_PathMiniature)
        Archivio = Path.GetFullPath(Gbl_PathArchivio)
        If DimensioneTemporanea < 0 OrElse DimensioneTemporanea > 4096 Then Throw New ArgumentOutOfRangeException(NameOf(DimensioneTemporanea))
        Dimensione = If(DimensioneTemporanea = 0, Gbl_MiniatureSize, DimensioneTemporanea)
        Qualita = Gbl_MiniatureQuality
        Text = "Crea miniature"
        ClientSize = New Size(850, 460)
        StartPosition = FormStartPosition.CenterParent
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Stato.SetBounds(15, 15, 820, 45)
        BarraCartelle.SetBounds(15, 65, 820, 22)
        BarraFoto.SetBounds(15, 100, 820, 22)
        Dettaglio.SetBounds(15, 130, 820, 55)
        Dim TitoloLog As New Label With {.Text = "Log errori"}
        TitoloLog.SetBounds(15, 185, 820, 22)
        LogErrori.SetBounds(15, 210, 820, 195)
        LogErrori.Multiline = True
        LogErrori.ReadOnly = True
        LogErrori.ScrollBars = ScrollBars.Both
        LogErrori.WordWrap = False
        LogErrori.BackColor = Color.White
        LogErrori.ForeColor = Color.DarkRed
        BtnLogFoto.SetBounds(15, 418, 160, 32)
        AddHandler BtnLogFoto.Click, Sub() RegistroModifiche.ApriLogFoto(Me)
        BtnCopiaLog.SetBounds(545, 418, 140, 32)
        BtnCopiaLog.Text = "Copia log"
        AddHandler BtnCopiaLog.Click, Sub()
                                         If LogErrori.TextLength > 0 Then Clipboard.SetText(LogErrori.Text)
                                     End Sub
        BtnStop.SetBounds(695, 418, 140, 32)
        Controls.AddRange(New Control() {TitoloLog, LogErrori, BtnCopiaLog, BtnLogFoto})
        BtnStop.Text = "Interrompi"
        Controls.AddRange(New Control() {Stato, BarraCartelle, BarraFoto, Dettaglio, BtnStop})
        AddHandler BtnStop.Click, AddressOf Interrompi
    End Sub

    Private Sub Interrompi(sender As Object, e As EventArgs)
        If Attivo Then
            Annullamento.Cancel()
            BtnStop.Enabled = False
        Else
            Close()
        End If
    End Sub

    Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
        If Attivo Then
            e.Cancel = True
            Annullamento.Cancel()
            BtnStop.Enabled = False
        End If
        MyBase.OnFormClosing(e)
    End Sub

    Private Class Avanzamento
        Public Titolo As String
        Public Cartelle As Integer
        Public Foto As Integer
        Public Errori As Integer
        Public Saltate As Integer
        Public Bytes As Long
        Public Tempo As TimeSpan
    End Class

    Private Async Sub Avvia(sender As Object, e As EventArgs) Handles MyBase.Shown
        BarraCartelle.Maximum = Math.Max(1, Dati.Rows.Count)
        Dim Totale As Long = 0
        For Each R As DataRow In Dati.Rows
            If Not R.IsNull("TOT_FOTO") Then Totale += Convert.ToInt64(R("TOT_FOTO"))
        Next
        BarraFoto.Maximum = CInt(Math.Max(1L, Math.Min(Integer.MaxValue, Totale)))
        Dim Progresso As New Progress(Of Avanzamento)(AddressOf MostraAvanzamento)
        Dim Log As New Progress(Of String)(AddressOf MostraErrore)
        Try
            Dim Esito As String = Await Task.Run(Function() Genera(Progresso, Log, Annullamento.Token))
            Stato.Text = Esito
        Catch ex As OperationCanceledException
            Stato.Text = "Operazione interrotta. Gli ZIP completati sono conservati."
        Catch ex As Exception
            Stato.Text = "Errore: " & ex.Message
            MostraErrore(ex.GetType().FullName & ": " & ex.Message)
        Finally
            Attivo = False
            RegistroModifiche.AggiornaFileLog()
            BtnStop.Text = "Chiudi"
            BtnStop.Enabled = True
            BtnLogFoto.Enabled = File.Exists(RegistroModifiche.PercorsoLogFoto)
            ' Durante la pubblicazione, passa direttamente alla conferma degli errori foto.
            ' In caso di interruzione o errore bloccante, lascia il riepilogo consultabile.
            If ChiudiAutomaticamente AndAlso (Successo OrElse CompletataConErroriFoto) Then Close()
        End Try
    End Sub

    Private Sub MostraErrore(Messaggio As String)
        If IsDisposed Then Return
        LogErrori.AppendText(Messaggio & Environment.NewLine & Environment.NewLine)
    End Sub

    Private Sub RegistraErrore(Registro As StreamWriter, Log As IProgress(Of String), Messaggio As String)
        Registro.WriteLine(Messaggio)
        Registro.Flush()
        Log.Report(Messaggio)
    End Sub

    Private Sub MostraAvanzamento(A As Avanzamento)
        If Not Attivo Then Return
        Stato.Text = A.Titolo
        BarraCartelle.Value = Math.Min(BarraCartelle.Maximum, A.Cartelle)
        BarraFoto.Value = Math.Min(BarraFoto.Maximum, A.Foto)
        Dettaglio.Text = $"Cartelle: {A.Cartelle}/{Dati.Rows.Count} (già presenti: {A.Saltate}) - Foto esaminate: {A.Foto} - Errori: {A.Errori}" &
            Environment.NewLine & $"ZIP: {A.Bytes / 1048576.0:N1} MB - Tempo: {A.Tempo:hh\:mm\:ss}"
    End Sub

    Private Function Genera(Progresso As IProgress(Of Avanzamento), Log As IProgress(Of String), Token As CancellationToken) As String
        If Not Directory.Exists(Archivio) Then Throw New DirectoryNotFoundException(Archivio)
        ' Non consentire output nell'archivio originale.
        Dim Radice As String = Path.TrimEndingDirectorySeparator(Archivio)
        Dim Uscita As String = Path.TrimEndingDirectorySeparator(Destinazione)
        If String.Equals(Radice, Uscita, StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException("Destinazione interna all'archivio originale.")
        End If
        Dim Prefisso As String = If(Path.EndsInDirectorySeparator(Radice), Radice, Radice & Path.DirectorySeparatorChar)
        If Uscita.StartsWith(Prefisso, StringComparison.OrdinalIgnoreCase) Then Throw New InvalidOperationException("Destinazione interna all'archivio originale.")
        ' Rifiuta destinazioni raggiunte tramite junction o link simbolici.
        Dim Verifica As New DirectoryInfo(Uscita)
        While Verifica IsNot Nothing
            If Verifica.Exists AndAlso (Verifica.Attributes And FileAttributes.ReparsePoint) <> 0 Then
                Throw New InvalidOperationException("La destinazione contiene un collegamento o junction.")
            End If
            Verifica = Verifica.Parent
        End While
        Directory.CreateDirectory(Uscita)
        Dim Crono As Stopwatch = Stopwatch.StartNew()
        Dim Elaborate As Integer = 0, Fotografie As Integer = 0, Errori As Integer = 0, Saltate As Integer = 0
        Dim Bytes As Long = 0
        Dim Ultimo As Long = -200
        Dim Codec = Array.Find(ImageCodecInfo.GetImageEncoders(), Function(C) C.MimeType = "image/jpeg")
        Using Registro As New StreamWriter(Path.Combine(Uscita, "Errori_miniature.log"), True)
            Registro.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            For Each R As DataRow In Dati.Rows
                Token.ThrowIfCancellationRequested()
                Dim Titolo As String = R("ANNO").ToString() & " - " & R("TITOLO").ToString()
                If R.IsNull("ID_ZIP") Then
                    ErroriNonFoto += 1
                    Errori += 1
                    Elaborate += 1
                    RegistraErrore(Registro, Log, Titolo & " | ID_ZIP non associato.")
                    Continue For
                End If
                Dim ZipFile As String = Path.Combine(Uscita, Convert.ToInt64(R("ID_ZIP")).ToString(Globalization.CultureInfo.InvariantCulture) & ".zip")
                Dim Temporaneo As String = ZipFile & ".tmp"
                Try
                    If File.Exists(ZipFile) AndAlso Not Forza Then
                        Saltate += 1
                        If Not R.IsNull("TOT_FOTO") Then Fotografie += Convert.ToInt32(R("TOT_FOTO"))
                        Bytes += New FileInfo(ZipFile).Length
                    Else
                        Dim Sorgente As String = Path.GetFullPath(Path.Combine(Archivio, R("FOLDER").ToString()))
                        If Not Sorgente.StartsWith(Prefisso, StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Percorso originale non valido.")
                        Dim Files As String() = Form1.ElencoFotoPerZip(Sorgente)
                        Dim ErroriPrima As Integer = Errori
                        Using Flusso As New FileStream(Temporaneo, FileMode.Create, FileAccess.Write, FileShare.None)
                            Using Zip As New ZipArchive(Flusso, ZipArchiveMode.Create)
                                For Each Nome As String In Files
                                    Token.ThrowIfCancellationRequested()
                                    Dim DatiFoto As Byte() = Nothing
                                    Try
                                        DatiFoto = CreaJPEG(Nome, Codec)
                                    Catch ex As OperationCanceledException
                                        Throw
                                    Catch ex As Exception
                                        Errori += 1
                                        NumeroFotoErrate += 1
                                        RegistraErrore(Registro, Log, Nome & Environment.NewLine & ex.GetType().FullName & ": " & ex.Message)
                                        RegistroModifiche.RegistraErroreFoto(Nome, ex)
                                    End Try
                                    If DatiFoto IsNot Nothing Then
                                        ' Mantiene anche l'estensione originale per evitare omonimie.
                                        Dim Voce = Zip.CreateEntry(Path.GetFileName(Nome) & ".jpg", CompressionLevel.NoCompression)
                                        Using Dest = Voce.Open()
                                            Dest.Write(DatiFoto, 0, DatiFoto.Length)
                                        End Using
                                    End If
                                    Fotografie += 1
                                    If Crono.ElapsedMilliseconds - Ultimo >= 200 Then
                                        Progresso.Report(New Avanzamento With {.Titolo = Titolo, .Cartelle = Elaborate, .Foto = Fotografie, .Errori = Errori, .Saltate = Saltate, .Bytes = Bytes, .Tempo = Crono.Elapsed})
                                        Ultimo = Crono.ElapsedMilliseconds
                                    End If
                                Next
                            End Using
                        End Using
                        Token.ThrowIfCancellationRequested()
                        If Forza AndAlso Errori > ErroriPrima Then
                            ' Non sostituire un archivio esistente con una generazione incompleta.
                            ZipNonAggiornati.Add(Convert.ToInt64(R("ID_ZIP")))
                            RegistraErrore(Registro, Log, R("FOLDER").ToString() & " | " & ZipFile & Environment.NewLine &
                                If(File.Exists(ZipFile), "Rigenerazione incompleta: ZIP precedente conservato.", "Rigenerazione incompleta: nessuno ZIP disponibile."))
                        Else
                            File.Move(Temporaneo, ZipFile, Forza)
                            RegistroModifiche.RegistraZip(R("FOLDER").ToString(), Convert.ToInt64(R("ID_ZIP")))
                            Bytes += New FileInfo(ZipFile).Length
                        End If
                    End If
                Catch ex As OperationCanceledException
                    Throw
                Catch ex As Exception
                    ErroriNonFoto += 1
                    Errori += 1
                    RegistraErrore(Registro, Log, R("FOLDER").ToString() & " | " & ZipFile & Environment.NewLine & ex.GetType().FullName & ": " & ex.Message)
                Finally
                    If File.Exists(Temporaneo) Then File.Delete(Temporaneo)
                End Try
                Elaborate += 1
                Registro.Flush()
                Progresso.Report(New Avanzamento With {.Titolo = Titolo, .Cartelle = Elaborate, .Foto = Fotografie, .Errori = Errori, .Saltate = Saltate, .Bytes = Bytes, .Tempo = Crono.Elapsed})
            Next
        End Using
        Token.ThrowIfCancellationRequested()
        Terminata = True
        Successo = (Errori = 0)
        Return $"Operazione terminata. Cartelle: {Elaborate}, già presenti: {Saltate}, foto con errori: {NumeroFotoErrate}, altri errori: {ErroriNonFoto}." &
            If(ZipNonAggiornati.Count > 0, Environment.NewLine & "ZIP non rigenerati: " & ZipNonAggiornati.Count, "")
    End Function

    Private Function CreaJPEG(Nome As String, Codec As ImageCodecInfo) As Byte()
        Using Flusso As New FileStream(Nome, FileMode.Open, FileAccess.Read, FileShare.Read)
            Using Originale As Image = Image.FromStream(Flusso)
                Form1.CorreggiOrientamento(Originale)
                Dim Scala As Double = Math.Min(1.0, Dimensione / CDbl(Math.Max(Originale.Width, Originale.Height)))
                Using BMP As New Bitmap(Math.Max(1, CInt(Originale.Width * Scala)), Math.Max(1, CInt(Originale.Height * Scala)), PixelFormat.Format24bppRgb)
                    Using G As Graphics = Graphics.FromImage(BMP)
                        G.Clear(Color.White)
                        G.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
                        G.DrawImage(Originale, 0, 0, BMP.Width, BMP.Height)
                    End Using
                    Using Parametri As New EncoderParameters(1)
                        Parametri.Param(0) = New EncoderParameter(System.Drawing.Imaging.Encoder.Quality, CLng(Qualita))
                        Using Memoria As New MemoryStream()
                            BMP.Save(Memoria, Codec, Parametri)
                            Return Memoria.ToArray()
                        End Using
                    End Using
                End Using
            End Using
        End Using
    End Function
End Class


