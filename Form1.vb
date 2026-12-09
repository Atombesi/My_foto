Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Public Class Form1
    Private Miniature As New List(Of MiniaturaCatalogo)
    Private MiniatureCaricate As Boolean
    Private RigaCorrente As DataRow
    Private InModifica As Boolean
    Private CaricamentoFoto As CancellationTokenSource
    Private PercorsoFotoCorrente As String = ""
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            VisualizzaDettaglio(Nothing)
            Read_ini()
            If Not String.IsNullOrWhiteSpace(Gbl_PathDatabase) Then
                CaricaElenco()
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub CaricaElenco()

        Dim Tabella As DataTable = CaricaCartelle()

        DgvCartelle.AutoGenerateColumns = False
        DgvCartelle.Columns.Clear()

        ColAnno = New DataGridViewTextBoxColumn With {.Name = "ColAnno", .HeaderText = "Anno", .DataPropertyName = "ANNO", .FillWeight = 15}
        ColTitolo = New DataGridViewTextBoxColumn With {.Name = "ColTitolo", .HeaderText = "Titolo", .DataPropertyName = "TITOLO", .FillWeight = 60}
        ColFoto = New DataGridViewTextBoxColumn With {.Name = "ColFoto", .HeaderText = "Foto", .DataPropertyName = "TOT_FOTO", .FillWeight = 15}
        ColCatalogato = New DataGridViewTextBoxColumn With {.Name = "ColCatalogato", .HeaderText = "Cat.", .DataPropertyName = "CATALOGATO", .FillWeight = 10}

        DgvCartelle.Columns.AddRange(ColAnno, ColTitolo, ColFoto, ColCatalogato)
        DgvCartelle.DataSource = Tabella
        CaricaAlbero(Tabella)

        Dim TotFoto As Long = 0
        Dim TotCatalogate As Integer = 0

        For Each Riga As DataRow In Tabella.Rows
            If Not Riga.IsNull("TOT_FOTO") Then
                TotFoto += Convert.ToInt64(Riga("TOT_FOTO"))
            End If
            If Not Riga.IsNull("CATALOGATO") Then
                If Convert.ToInt64(Riga("CATALOGATO")) = 1 Then
                    TotCatalogate += 1
                End If
            End If
        Next

        StatoCartelle.Text = "Cartelle: " & Tabella.Rows.Count.ToString("N0")
        StatoFoto.Text = "Foto: " & TotFoto.ToString("N0")
        StatoCatalogate.Text = "Catalogate: " & TotCatalogate.ToString("N0")

    End Sub

    Private Sub CaricaAlbero(Tabella As DataTable)

        TrvCartelle.BeginUpdate()
        Try
            TrvCartelle.Nodes.Clear()

            Dim Anni As New Dictionary(Of Integer, TreeNode)

            For Each Riga As DataRow In Tabella.Rows
                Dim Anno As Integer = Convert.ToInt32(Riga("ANNO"))
                Dim NodoAnno As TreeNode = Nothing

                If Not Anni.TryGetValue(Anno, NodoAnno) Then
                    NodoAnno = TrvCartelle.Nodes.Add(Anno.ToString())
                    Anni.Add(Anno, NodoAnno)
                End If

                Dim TotFoto As Long = 0
                If Not Riga.IsNull("TOT_FOTO") Then
                    TotFoto = Convert.ToInt64(Riga("TOT_FOTO"))
                End If

                Dim Nodo As TreeNode = NodoAnno.Nodes.Add(Riga("TITOLO").ToString() &
                                                          " (" & TotFoto.ToString("N0") & " foto)")
                Nodo.Tag = Riga

                If Not Riga.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Riga("CATALOGATO")) = 1 Then
                    Nodo.Text = "✓ " & Nodo.Text
                End If
            Next

            For Each Coppia In Anni
                Coppia.Value.Text = Coppia.Key.ToString() & " (" & Coppia.Value.Nodes.Count.ToString() & " cartelle)"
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
        If InModifica OrElse Not TrvCartelle.Visible Then Return
        VisualizzaDettaglio(TryCast(e.Node.Tag, DataRow))
    End Sub

    Private Sub DgvCartelle_SelectionChanged(sender As Object, e As EventArgs) Handles DgvCartelle.SelectionChanged
        If InModifica OrElse Not DgvCartelle.Visible Then Return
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

    Private Sub VisualizzaDettaglio(Riga As DataRow)

        RigaCorrente = Riga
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
            CaricaFotoOriginali("")
            TxtTitolo.Clear()
            TxtTag.Clear()
            TxtNote.Clear()
            ChkCatalogato.Checked = False
            PnlDettaglio.Enabled = False
            Return
        End If

        LblFolder.Text = Path.GetFullPath(Path.Combine(Gbl_PathArchivio, Riga("FOLDER").ToString()))
        CaricaFotoOriginali(LblFolder.Text)
        TxtTitolo.Text = Riga("TITOLO").ToString()
        TxtTag.Text = Riga("TAG").ToString()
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

    Private Async Sub CaricaFotoOriginali(Percorso As String)
        If Percorso = PercorsoFotoCorrente Then Return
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
                FlpFotoOriginali.Controls.Add(Foto)
                Totale += 1
                LblFotoOriginali.Text = "Fotografie originali: " & Totale & "/" & Files.Length
            Next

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

    Private Function ElencoFotoOriginali(Percorso As String) As String()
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

    Private Function CreaMiniaturaOriginale(NomeFile As String) As Bitmap
        Try
            ' Archivio originale: apertura esclusivamente in lettura.
            Using Flusso As New FileStream(NomeFile, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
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

            Dim Indirizzo As String = "ms-photos:viewer?fileName=" & Uri.EscapeDataString(NomeFile)

            Dim Impostazioni As New System.Diagnostics.ProcessStartInfo With {
                .FileName = Indirizzo,
                .UseShellExecute = True,
                .WindowStyle = System.Diagnostics.ProcessWindowStyle.Maximized
            }

            Using Processo As System.Diagnostics.Process = System.Diagnostics.Process.Start(Impostazioni)
            End Using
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

    Private Sub ImpostaModifica(Attiva As Boolean)
        InModifica = Attiva
        PnlDettaglio.BackColor = If(Attiva, Color.LightYellow, Color.White)
        TxtTitolo.ReadOnly = Not Attiva
        TxtTag.ReadOnly = Not Attiva
        TxtNote.ReadOnly = Not Attiva
        ChkCatalogato.Enabled = Attiva
        BtnEdit.Enabled = Not Attiva AndAlso RigaCorrente IsNot Nothing
        BtnSalva.Enabled = Attiva
        BtnAnnulla.Enabled = Attiva
        BtnAggiungiImmagine.Visible = False
        FlpMiniature.Height = 158
        PnlElenco.Enabled = Not Attiva
        PnlFiltri.Enabled = Not Attiva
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

        Dim Riga As DataRow = RigaCorrente
        Try
            Riga("PICTURES") = SalvaCartella(Convert.ToInt64(Riga("ID")), Titolo, TxtTag.Text, TxtNote.Text, ChkCatalogato.Checked, Miniature)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return
        End Try

        Riga("TITOLO") = Titolo
        Riga("TAG") = TxtTag.Text
        Riga("NOTE") = TxtNote.Text
        Riga("CATALOGATO") = If(ChkCatalogato.Checked, 1, 0)

        Dim TotFoto As Long = 0
        If Not Riga.IsNull("TOT_FOTO") Then TotFoto = Convert.ToInt64(Riga("TOT_FOTO"))

        For Each NodoAnno As TreeNode In TrvCartelle.Nodes
            For Each Nodo As TreeNode In NodoAnno.Nodes
                If Object.ReferenceEquals(Nodo.Tag, Riga) Then
                    Nodo.Text = If(ChkCatalogato.Checked, "✓ ", "") & Titolo & " (" & TotFoto.ToString("N0") & " foto)"
                    Exit For
                End If
            Next
        Next

        Dim TotCatalogate As Integer = 0
        For Each Record As DataRow In Riga.Table.Rows
            If Not Record.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Record("CATALOGATO")) = 1 Then
                TotCatalogate += 1
            End If
        Next
        StatoCatalogate.Text = "Catalogate: " & TotCatalogate.ToString("N0")

        VisualizzaDettaglio(Riga)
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim Totale As Integer

            If String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
                MessageBox.Show("Configurare il percorso ARCHIVIO nel file INI.")
                Return
            End If

            Totale = ScansionaArchivio(Gbl_PathArchivio, IO.Path.Combine(Gbl_app_path, "Scansione.csv"))

            MessageBox.Show("Cartelle rilevate: " & Totale.ToString())

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class
