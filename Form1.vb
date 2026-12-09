Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Public Class Form1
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
        ' Visualizzazione interna: nessun programma esterno e nessuna scrittura.
        Try
            Using Flusso As New FileStream(CStr(Foto.Tag), FileMode.Open, FileAccess.Read, FileShare.Read)
                Using Originale As Image = Image.FromStream(Flusso)
                    Using Finestra As New Form With {.Text = Path.GetFileName(CStr(Foto.Tag)), .WindowState = FormWindowState.Maximized}
                        Using Anteprima As New PictureBox With {.Dock = DockStyle.Fill, .SizeMode = PictureBoxSizeMode.Zoom, .Image = Originale}
                            Finestra.Controls.Add(Anteprima)
                            Finestra.ShowDialog(Me)
                            Anteprima.Image = Nothing
                        End Using
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ImpostaModifica(Attiva As Boolean)
        InModifica = Attiva
        TxtTitolo.ReadOnly = Not Attiva
        TxtTag.ReadOnly = Not Attiva
        TxtNote.ReadOnly = Not Attiva
        ChkCatalogato.Enabled = Attiva
        BtnEdit.Enabled = Not Attiva AndAlso RigaCorrente IsNot Nothing
        BtnSalva.Enabled = Attiva
        BtnAnnulla.Enabled = Attiva
        BtnAggiungiImmagine.Enabled = False
        PnlElenco.Enabled = Not Attiva
        PnlFiltri.Enabled = Not Attiva
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        If RigaCorrente Is Nothing Then Return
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
            SalvaCartella(Convert.ToInt64(Riga("ID")), Titolo, TxtTag.Text, TxtNote.Text, ChkCatalogato.Checked)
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
