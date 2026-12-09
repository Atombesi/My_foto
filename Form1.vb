Imports Microsoft.Data.Sqlite
Imports System.Data
Public Class Form1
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
        If Not TrvCartelle.Visible Then Return
        VisualizzaDettaglio(TryCast(e.Node.Tag, DataRow))
    End Sub

    Private Sub DgvCartelle_SelectionChanged(sender As Object, e As EventArgs) Handles DgvCartelle.SelectionChanged
        If Not DgvCartelle.Visible Then Return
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

        If Riga Is Nothing Then
            LblFolder.Text = ""
            TxtTitolo.Clear()
            TxtTag.Clear()
            TxtNote.Clear()
            ChkCatalogato.Checked = False
            PnlDettaglio.Enabled = False
            Return
        End If

        LblFolder.Text = Riga("FOLDER").ToString()
        TxtTitolo.Text = Riga("TITOLO").ToString()
        TxtTag.Text = Riga("TAG").ToString()
        TxtNote.Text = Riga("NOTE").ToString()
        ChkCatalogato.Checked = Not Riga.IsNull("CATALOGATO") AndAlso Convert.ToInt64(Riga("CATALOGATO")) = 1

        PnlDettaglio.Enabled = True

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim Totale As Integer

            If String.IsNullOrWhiteSpace(Gbl_PathArchivio) Then
                MessageBox.Show("Configurare il percorso ARCHIVIO nel file INI.")
                Return
            End If

            Totale = ScansionaArchivio(Gbl_PathArchivio, IO.Path.Combine(Gbl_PathArchivio, "Scansione.csv"))

            MessageBox.Show("Cartelle rilevate: " & Totale.ToString())

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class
