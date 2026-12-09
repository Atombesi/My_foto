<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PnlFiltri = New Panel()
        LblAnno = New Label()
        CmbAnno = New ComboBox()
        LblRicerca = New Label()
        TxtRicerca = New TextBox()
        LblOrigine = New Label()
        CmbOrigine = New ComboBox()
        LblCatalogazione = New Label()
        CmbCatalogazione = New ComboBox()
        BtnCerca = New Button()
        Button1 = New Button()
        SplitArchivio = New SplitContainer()
        DgvCartelle = New DataGridView()
        PnlDettaglio = New Panel()
        LblDettaglio = New Label()
        LblFolder = New Label()
        LblTitolo = New Label()
        TxtTitolo = New TextBox()
        LblTag = New Label()
        TxtTag = New TextBox()
        LblNote = New Label()
        TxtNote = New TextBox()
        LblMiniature = New Label()
        FlpMiniature = New FlowLayoutPanel()
        BtnAggiungiImmagine = New Button()
        ChkCatalogato = New CheckBox()
        BtnApriFolder = New Button()
        BtnSalva = New Button()
        BarraStato = New StatusStrip()
        ColAnno = New DataGridViewTextBoxColumn()
        ColTitolo = New DataGridViewTextBoxColumn()
        ColFoto = New DataGridViewTextBoxColumn()
        ColCatalogato = New DataGridViewTextBoxColumn()
        StatoCartelle = New ToolStripStatusLabel()
        StatoFoto = New ToolStripStatusLabel()
        StatoCatalogate = New ToolStripStatusLabel()
        CType(SplitArchivio, System.ComponentModel.ISupportInitialize).BeginInit()
        SplitArchivio.Panel1.SuspendLayout()
        SplitArchivio.Panel2.SuspendLayout()
        SplitArchivio.SuspendLayout()
        CType(DgvCartelle, System.ComponentModel.ISupportInitialize).BeginInit()
        PnlFiltri.SuspendLayout()
        PnlDettaglio.SuspendLayout()
        BarraStato.SuspendLayout()
        SuspendLayout()
        ' PnlFiltri
        PnlFiltri.Name = "PnlFiltri"
        PnlFiltri.Dock = DockStyle.Top
        PnlFiltri.Height = 94
        PnlFiltri.BackColor = Color.FromArgb(230, 235, 241)
        ' LblAnno
        LblAnno.Name = "LblAnno"
        LblAnno.Location = New Point(16, 12)
        LblAnno.Size = New Size(100, 20)
        LblAnno.Text = "Anno"
        ' CmbAnno
        CmbAnno.Name = "CmbAnno"
        CmbAnno.Location = New Point(16, 36)
        CmbAnno.Size = New Size(100, 28)
        CmbAnno.DropDownStyle = ComboBoxStyle.DropDownList
        CmbAnno.Items.AddRange(New Object() {"Tutti"})
        ' LblRicerca
        LblRicerca.Name = "LblRicerca"
        LblRicerca.Location = New Point(132, 12)
        LblRicerca.Size = New Size(340, 20)
        LblRicerca.Text = "Ricerca titolo, tag, note"
        ' TxtRicerca
        TxtRicerca.Name = "TxtRicerca"
        TxtRicerca.Location = New Point(132, 36)
        TxtRicerca.Size = New Size(340, 28)
        ' LblOrigine
        LblOrigine.Name = "LblOrigine"
        LblOrigine.Location = New Point(488, 12)
        LblOrigine.Size = New Size(140, 20)
        LblOrigine.Text = "Origine"
        ' CmbOrigine
        CmbOrigine.Name = "CmbOrigine"
        CmbOrigine.Location = New Point(488, 36)
        CmbOrigine.Size = New Size(140, 28)
        CmbOrigine.DropDownStyle = ComboBoxStyle.DropDownList
        CmbOrigine.Items.AddRange(New Object() {"Tutte", "Archivio", "Cell"})
        ' LblCatalogazione
        LblCatalogazione.Name = "LblCatalogazione"
        LblCatalogazione.Location = New Point(644, 12)
        LblCatalogazione.Size = New Size(150, 20)
        LblCatalogazione.Text = "Catalogazione"
        ' CmbCatalogazione
        CmbCatalogazione.Name = "CmbCatalogazione"
        CmbCatalogazione.Location = New Point(644, 36)
        CmbCatalogazione.Size = New Size(150, 28)
        CmbCatalogazione.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCatalogazione.Items.AddRange(New Object() {"Tutte", "Catalogate", "Da catalogare"})
        ' BtnCerca
        BtnCerca.Name = "BtnCerca"
        BtnCerca.Location = New Point(810, 33)
        BtnCerca.Size = New Size(100, 34)
        BtnCerca.Text = "Cerca"
        BtnCerca.UseVisualStyleBackColor = True
        ' Button1
        Button1.Name = "Button1"
        Button1.Location = New Point(926, 33)
        Button1.Size = New Size(160, 34)
        Button1.Text = "Scansiona archivio"
        Button1.UseVisualStyleBackColor = True
        ' SplitArchivio
        SplitArchivio.Name = "SplitArchivio"
        SplitArchivio.Dock = DockStyle.Fill
        SplitArchivio.Size = New Size(1400, 730)
        SplitArchivio.SplitterDistance = 800
        SplitArchivio.Panel1MinSize = 400
        SplitArchivio.Panel2MinSize = 430
        SplitArchivio.SplitterWidth = 6
        ' DgvCartelle
        DgvCartelle.Name = "DgvCartelle"
        DgvCartelle.Dock = DockStyle.Fill
        DgvCartelle.BackgroundColor = Color.White
        DgvCartelle.AllowUserToAddRows = False
        DgvCartelle.AllowUserToDeleteRows = False
        DgvCartelle.ReadOnly = True
        DgvCartelle.MultiSelect = False
        DgvCartelle.RowHeadersVisible = False
        DgvCartelle.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvCartelle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvCartelle.AutoGenerateColumns = False
        ' PnlDettaglio
        PnlDettaglio.Name = "PnlDettaglio"
        PnlDettaglio.Dock = DockStyle.Fill
        PnlDettaglio.AutoScroll = True
        PnlDettaglio.BackColor = Color.White
        ' LblDettaglio
        LblDettaglio.Name = "LblDettaglio"
        LblDettaglio.Location = New Point(16, 16)
        LblDettaglio.Size = New Size(360, 20)
        LblDettaglio.Text = "Dettaglio cartella"
        LblDettaglio.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        LblDettaglio.Height = 30
        ' LblFolder
        LblFolder.Name = "LblFolder"
        LblFolder.Location = New Point(16, 56)
        LblFolder.Size = New Size(400, 20)
        LblFolder.Text = "Percorso cartella"
        ' LblTitolo
        LblTitolo.Name = "LblTitolo"
        LblTitolo.Location = New Point(16, 90)
        LblTitolo.Size = New Size(300, 20)
        LblTitolo.Text = "Titolo"
        ' TxtTitolo
        TxtTitolo.Name = "TxtTitolo"
        TxtTitolo.Location = New Point(16, 114)
        TxtTitolo.Size = New Size(540, 28)
        TxtTitolo.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ' LblTag
        LblTag.Name = "LblTag"
        LblTag.Location = New Point(16, 158)
        LblTag.Size = New Size(300, 20)
        LblTag.Text = "Tag"
        ' TxtTag
        TxtTag.Name = "TxtTag"
        TxtTag.Location = New Point(16, 182)
        TxtTag.Size = New Size(540, 28)
        TxtTag.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        ' LblNote
        LblNote.Name = "LblNote"
        LblNote.Location = New Point(16, 226)
        LblNote.Size = New Size(300, 20)
        LblNote.Text = "Note"
        ' TxtNote
        TxtNote.Name = "TxtNote"
        TxtNote.Location = New Point(16, 250)
        TxtNote.Size = New Size(540, 110)
        TxtNote.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        TxtNote.Multiline = True
        TxtNote.ScrollBars = ScrollBars.Vertical
        ' LblMiniature
        LblMiniature.Name = "LblMiniature"
        LblMiniature.Location = New Point(16, 378)
        LblMiniature.Size = New Size(350, 20)
        LblMiniature.Text = "Immagini rappresentative"
        ' FlpMiniature
        FlpMiniature.Name = "FlpMiniature"
        FlpMiniature.Location = New Point(16, 404)
        FlpMiniature.Size = New Size(540, 120)
        FlpMiniature.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        FlpMiniature.AutoScroll = True
        FlpMiniature.BorderStyle = BorderStyle.FixedSingle
        ' BtnAggiungiImmagine
        BtnAggiungiImmagine.Name = "BtnAggiungiImmagine"
        BtnAggiungiImmagine.Location = New Point(16, 536)
        BtnAggiungiImmagine.Size = New Size(120, 34)
        BtnAggiungiImmagine.Text = "+ Immagine"
        BtnAggiungiImmagine.UseVisualStyleBackColor = True
        ' ChkCatalogato
        ChkCatalogato.Name = "ChkCatalogato"
        ChkCatalogato.Location = New Point(16, 594)
        ChkCatalogato.Size = New Size(150, 28)
        ChkCatalogato.Text = "Catalogato"
        ' BtnApriFolder
        BtnApriFolder.Name = "BtnApriFolder"
        BtnApriFolder.Location = New Point(176, 590)
        BtnApriFolder.Size = New Size(120, 34)
        BtnApriFolder.Text = "Apri folder"
        BtnApriFolder.UseVisualStyleBackColor = True
        ' BtnSalva
        BtnSalva.Name = "BtnSalva"
        BtnSalva.Location = New Point(310, 590)
        BtnSalva.Size = New Size(100, 34)
        BtnSalva.Text = "Salva"
        BtnSalva.UseVisualStyleBackColor = True
        ' BarraStato
        BarraStato.Name = "BarraStato"
        BarraStato.Dock = DockStyle.Bottom
        ColAnno.Name = "ColAnno"
        ColAnno.HeaderText = "Anno"
        ColAnno.DataPropertyName = "ANNO"
        ColAnno.FillWeight = 15F
        ColTitolo.Name = "ColTitolo"
        ColTitolo.HeaderText = "Titolo"
        ColTitolo.DataPropertyName = "TITOLO"
        ColTitolo.FillWeight = 60F
        ColFoto.Name = "ColFoto"
        ColFoto.HeaderText = "Foto"
        ColFoto.DataPropertyName = "TOT_FOTO"
        ColFoto.FillWeight = 15F
        ColCatalogato.Name = "ColCatalogato"
        ColCatalogato.HeaderText = "Cat."
        ColCatalogato.DataPropertyName = "CATALOGATO"
        ColCatalogato.FillWeight = 10F
        DgvCartelle.Columns.AddRange(New DataGridViewColumn() {ColAnno, ColTitolo, ColFoto, ColCatalogato})
        StatoCartelle.Name = "StatoCartelle"
        StatoCartelle.Text = "Cartelle: 0"
        StatoFoto.Name = "StatoFoto"
        StatoFoto.Text = "Foto: 0"
        StatoCatalogate.Name = "StatoCatalogate"
        StatoCatalogate.Text = "Catalogate: 0"
        BarraStato.Items.AddRange(New ToolStripItem() {StatoCartelle, StatoFoto, StatoCatalogate})
        PnlFiltri.Controls.Add(LblAnno)
        PnlFiltri.Controls.Add(CmbAnno)
        PnlFiltri.Controls.Add(LblRicerca)
        PnlFiltri.Controls.Add(TxtRicerca)
        PnlFiltri.Controls.Add(LblOrigine)
        PnlFiltri.Controls.Add(CmbOrigine)
        PnlFiltri.Controls.Add(LblCatalogazione)
        PnlFiltri.Controls.Add(CmbCatalogazione)
        PnlFiltri.Controls.Add(BtnCerca)
        PnlFiltri.Controls.Add(Button1)
        SplitArchivio.Panel1.Controls.Add(DgvCartelle)
        SplitArchivio.Panel2.Controls.Add(PnlDettaglio)
        PnlDettaglio.Controls.Add(LblDettaglio)
        PnlDettaglio.Controls.Add(LblFolder)
        PnlDettaglio.Controls.Add(LblTitolo)
        PnlDettaglio.Controls.Add(TxtTitolo)
        PnlDettaglio.Controls.Add(LblTag)
        PnlDettaglio.Controls.Add(TxtTag)
        PnlDettaglio.Controls.Add(LblNote)
        PnlDettaglio.Controls.Add(TxtNote)
        PnlDettaglio.Controls.Add(LblMiniature)
        PnlDettaglio.Controls.Add(FlpMiniature)
        PnlDettaglio.Controls.Add(BtnAggiungiImmagine)
        PnlDettaglio.Controls.Add(ChkCatalogato)
        PnlDettaglio.Controls.Add(BtnApriFolder)
        PnlDettaglio.Controls.Add(BtnSalva)
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1400, 850)
        MinimumSize = New Size(1120, 760)
        Controls.Add(SplitArchivio)
        Controls.Add(PnlFiltri)
        Controls.Add(BarraStato)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MY_foto - Archivio fotografico"
        SplitArchivio.Panel1.ResumeLayout(False)
        SplitArchivio.Panel2.ResumeLayout(False)
        CType(SplitArchivio, System.ComponentModel.ISupportInitialize).EndInit()
        SplitArchivio.ResumeLayout(False)
        CType(DgvCartelle, System.ComponentModel.ISupportInitialize).EndInit()
        PnlFiltri.ResumeLayout(False)
        PnlFiltri.PerformLayout()
        PnlDettaglio.ResumeLayout(False)
        PnlDettaglio.PerformLayout()
        BarraStato.ResumeLayout(False)
        BarraStato.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PnlFiltri As Panel
    Friend WithEvents LblAnno As Label
    Friend WithEvents CmbAnno As ComboBox
    Friend WithEvents LblRicerca As Label
    Friend WithEvents TxtRicerca As TextBox
    Friend WithEvents LblOrigine As Label
    Friend WithEvents CmbOrigine As ComboBox
    Friend WithEvents LblCatalogazione As Label
    Friend WithEvents CmbCatalogazione As ComboBox
    Friend WithEvents BtnCerca As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents SplitArchivio As SplitContainer
    Friend WithEvents DgvCartelle As DataGridView
    Friend WithEvents PnlDettaglio As Panel
    Friend WithEvents LblDettaglio As Label
    Friend WithEvents LblFolder As Label
    Friend WithEvents LblTitolo As Label
    Friend WithEvents TxtTitolo As TextBox
    Friend WithEvents LblTag As Label
    Friend WithEvents TxtTag As TextBox
    Friend WithEvents LblNote As Label
    Friend WithEvents TxtNote As TextBox
    Friend WithEvents LblMiniature As Label
    Friend WithEvents FlpMiniature As FlowLayoutPanel
    Friend WithEvents BtnAggiungiImmagine As Button
    Friend WithEvents ChkCatalogato As CheckBox
    Friend WithEvents BtnApriFolder As Button
    Friend WithEvents BtnSalva As Button
    Friend WithEvents BarraStato As StatusStrip
    Friend WithEvents ColAnno As DataGridViewTextBoxColumn
    Friend WithEvents ColTitolo As DataGridViewTextBoxColumn
    Friend WithEvents ColFoto As DataGridViewTextBoxColumn
    Friend WithEvents ColCatalogato As DataGridViewTextBoxColumn
    Friend WithEvents StatoCartelle As ToolStripStatusLabel
    Friend WithEvents StatoFoto As ToolStripStatusLabel
    Friend WithEvents StatoCatalogate As ToolStripStatusLabel

End Class
