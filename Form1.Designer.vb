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
        PnlElenco = New Panel()
        DgvCartelle = New DataGridView()
        TrvCartelle = New TreeView()
        BtnVisualizzazione = New Button()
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
        BtnEdit = New Button()
        BtnAnnulla = New Button()
        PnlFoto = New Panel()
        LblFotoOriginali = New Label()
        FlpFotoOriginali = New FlowLayoutPanel()
        PnlStato = New Panel()
        StatoCartelle = New Label()
        StatoFoto = New Label()
        StatoCatalogate = New Label()
        PnlFiltri.SuspendLayout()
        PnlElenco.SuspendLayout()
        CType(DgvCartelle, ComponentModel.ISupportInitialize).BeginInit()
        PnlDettaglio.SuspendLayout()
        PnlFoto.SuspendLayout()
        PnlStato.SuspendLayout()
        SuspendLayout()
        ' 
        ' PnlFiltri
        ' 
        PnlFiltri.BackColor = Color.FromArgb(CByte(230), CByte(235), CByte(241))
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
        PnlFiltri.Location = New Point(12, 12)
        PnlFiltri.Name = "PnlFiltri"
        PnlFiltri.Size = New Size(1197, 82)
        PnlFiltri.TabIndex = 2
        ' 
        ' LblAnno
        ' 
        LblAnno.Location = New Point(16, 12)
        LblAnno.Name = "LblAnno"
        LblAnno.Size = New Size(100, 20)
        LblAnno.TabIndex = 0
        LblAnno.Text = "Anno"
        ' 
        ' CmbAnno
        ' 
        CmbAnno.DropDownStyle = ComboBoxStyle.DropDownList
        CmbAnno.Items.AddRange(New Object() {"Tutti"})
        CmbAnno.Location = New Point(16, 36)
        CmbAnno.Name = "CmbAnno"
        CmbAnno.Size = New Size(100, 23)
        CmbAnno.TabIndex = 1
        ' 
        ' LblRicerca
        ' 
        LblRicerca.Location = New Point(132, 12)
        LblRicerca.Name = "LblRicerca"
        LblRicerca.Size = New Size(340, 20)
        LblRicerca.TabIndex = 2
        LblRicerca.Text = "Ricerca titolo, tag, note"
        ' 
        ' TxtRicerca
        ' 
        TxtRicerca.Location = New Point(132, 36)
        TxtRicerca.Name = "TxtRicerca"
        TxtRicerca.Size = New Size(340, 23)
        TxtRicerca.TabIndex = 3
        ' 
        ' LblOrigine
        ' 
        LblOrigine.Location = New Point(488, 12)
        LblOrigine.Name = "LblOrigine"
        LblOrigine.Size = New Size(140, 20)
        LblOrigine.TabIndex = 4
        LblOrigine.Text = "Origine"
        ' 
        ' CmbOrigine
        ' 
        CmbOrigine.DropDownStyle = ComboBoxStyle.DropDownList
        CmbOrigine.Items.AddRange(New Object() {"Tutte", "Archivio", "Cell"})
        CmbOrigine.Location = New Point(488, 36)
        CmbOrigine.Name = "CmbOrigine"
        CmbOrigine.Size = New Size(140, 23)
        CmbOrigine.TabIndex = 5
        ' 
        ' LblCatalogazione
        ' 
        LblCatalogazione.Location = New Point(644, 12)
        LblCatalogazione.Name = "LblCatalogazione"
        LblCatalogazione.Size = New Size(150, 20)
        LblCatalogazione.TabIndex = 6
        LblCatalogazione.Text = "Catalogazione"
        ' 
        ' CmbCatalogazione
        ' 
        CmbCatalogazione.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCatalogazione.Items.AddRange(New Object() {"Tutte", "Catalogate", "Da catalogare"})
        CmbCatalogazione.Location = New Point(644, 36)
        CmbCatalogazione.Name = "CmbCatalogazione"
        CmbCatalogazione.Size = New Size(150, 23)
        CmbCatalogazione.TabIndex = 7
        ' 
        ' BtnCerca
        ' 
        BtnCerca.Location = New Point(810, 33)
        BtnCerca.Name = "BtnCerca"
        BtnCerca.Size = New Size(100, 34)
        BtnCerca.TabIndex = 8
        BtnCerca.Text = "Cerca"
        BtnCerca.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(926, 33)
        Button1.Name = "Button1"
        Button1.Size = New Size(160, 34)
        Button1.TabIndex = 9
        Button1.Text = "Scansiona archivio"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' PnlElenco
        ' 
        PnlElenco.BorderStyle = BorderStyle.FixedSingle
        PnlElenco.Controls.Add(TrvCartelle)
        PnlElenco.Controls.Add(DgvCartelle)
        PnlElenco.Controls.Add(BtnVisualizzazione)
        PnlElenco.Location = New Point(12, 104)
        PnlElenco.Name = "PnlElenco"
        PnlElenco.Size = New Size(400, 696)
        PnlElenco.TabIndex = 0
        ' 
        ' DgvCartelle
        ' 
        DgvCartelle.AllowUserToAddRows = False
        DgvCartelle.AllowUserToDeleteRows = False
        DgvCartelle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvCartelle.BackgroundColor = Color.White
        DgvCartelle.Location = New Point(4, 42)
        DgvCartelle.MultiSelect = False
        DgvCartelle.Name = "DgvCartelle"
        DgvCartelle.ReadOnly = True
        DgvCartelle.RowHeadersVisible = False
        DgvCartelle.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvCartelle.Size = New Size(388, 648)
        DgvCartelle.TabIndex = 0
        DgvCartelle.Visible = False
        ' TrvCartelle
        TrvCartelle.Location = New Point(4, 42)
        TrvCartelle.Name = "TrvCartelle"
        TrvCartelle.Size = New Size(388, 648)
        TrvCartelle.TabIndex = 1
        TrvCartelle.HideSelection = False
        ' BtnVisualizzazione
        BtnVisualizzazione.Location = New Point(4, 4)
        BtnVisualizzazione.Name = "BtnVisualizzazione"
        BtnVisualizzazione.Size = New Size(160, 32)
        BtnVisualizzazione.TabIndex = 2
        BtnVisualizzazione.Text = "Mostra elenco"
        BtnVisualizzazione.UseVisualStyleBackColor = True
        ' 
        ' PnlDettaglio
        ' 
        PnlDettaglio.AutoScroll = True
        PnlDettaglio.BackColor = Color.White
        PnlDettaglio.BorderStyle = BorderStyle.FixedSingle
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
        PnlDettaglio.Controls.Add(BtnEdit)
        PnlDettaglio.Controls.Add(BtnAnnulla)
        PnlDettaglio.Location = New Point(420, 104)
        PnlDettaglio.Name = "PnlDettaglio"
        PnlDettaglio.Size = New Size(350, 696)
        PnlDettaglio.TabIndex = 1
        ' 
        ' LblDettaglio
        ' 
        LblDettaglio.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        LblDettaglio.Location = New Point(12, 12)
        LblDettaglio.Name = "LblDettaglio"
        LblDettaglio.Size = New Size(324, 30)
        LblDettaglio.TabIndex = 0
        LblDettaglio.Text = "Dettaglio cartella"
        ' 
        ' LblFolder
        ' 
        LblFolder.Location = New Point(12, 48)
        LblFolder.Name = "LblFolder"
        LblFolder.Size = New Size(324, 58)
        LblFolder.TabIndex = 1
        LblFolder.Text = "Percorso cartella"
        ' 
        ' LblTitolo
        ' 
        LblTitolo.Location = New Point(12, 300)
        LblTitolo.Name = "LblTitolo"
        LblTitolo.Size = New Size(324, 20)
        LblTitolo.TabIndex = 2
        LblTitolo.Text = "Titolo"
        ' 
        ' TxtTitolo
        ' 
        TxtTitolo.Location = New Point(12, 324)
        TxtTitolo.Name = "TxtTitolo"
        TxtTitolo.Size = New Size(324, 23)
        TxtTitolo.TabIndex = 3
        ' 
        ' LblTag
        ' 
        LblTag.Location = New Point(12, 358)
        LblTag.Name = "LblTag"
        LblTag.Size = New Size(324, 20)
        LblTag.TabIndex = 4
        LblTag.Text = "Tag"
        ' 
        ' TxtTag
        ' 
        TxtTag.Location = New Point(12, 382)
        TxtTag.Name = "TxtTag"
        TxtTag.Size = New Size(324, 23)
        TxtTag.TabIndex = 5
        ' 
        ' LblNote
        ' 
        LblNote.Location = New Point(12, 416)
        LblNote.Name = "LblNote"
        LblNote.Size = New Size(324, 20)
        LblNote.TabIndex = 6
        LblNote.Text = "Note"
        ' 
        ' TxtNote
        ' 
        TxtNote.Location = New Point(12, 440)
        TxtNote.Multiline = True
        TxtNote.Name = "TxtNote"
        TxtNote.ScrollBars = ScrollBars.Vertical
        TxtNote.Size = New Size(324, 110)
        TxtNote.TabIndex = 7
        ' 
        ' LblMiniature
        ' 
        LblMiniature.Location = New Point(12, 110)
        LblMiniature.Name = "LblMiniature"
        LblMiniature.Size = New Size(324, 20)
        LblMiniature.TabIndex = 8
        LblMiniature.Text = "Immagini rappresentative"
        ' 
        ' FlpMiniature
        ' 
        FlpMiniature.AutoScroll = True
        FlpMiniature.BorderStyle = BorderStyle.FixedSingle
        FlpMiniature.Location = New Point(12, 134)
        FlpMiniature.Name = "FlpMiniature"
        FlpMiniature.Size = New Size(324, 120)
        FlpMiniature.TabIndex = 9
        ' 
        ' BtnAggiungiImmagine
        ' 
        BtnAggiungiImmagine.Location = New Point(12, 260)
        BtnAggiungiImmagine.Name = "BtnAggiungiImmagine"
        BtnAggiungiImmagine.Size = New Size(120, 32)
        BtnAggiungiImmagine.TabIndex = 10
        BtnAggiungiImmagine.Text = "+ Immagine"
        BtnAggiungiImmagine.UseVisualStyleBackColor = True
        ' 
        ' ChkCatalogato
        ' 
        ChkCatalogato.Location = New Point(12, 560)
        ChkCatalogato.Name = "ChkCatalogato"
        ChkCatalogato.Size = New Size(150, 28)
        ChkCatalogato.TabIndex = 11
        ChkCatalogato.Text = "Catalogato"
        ' 
        ' BtnApriFolder
        ' 
        BtnApriFolder.Location = New Point(12, 646)
        BtnApriFolder.Name = "BtnApriFolder"
        BtnApriFolder.Size = New Size(120, 34)
        BtnApriFolder.TabIndex = 12
        BtnApriFolder.Text = "Apri folder"
        BtnApriFolder.UseVisualStyleBackColor = True
        BtnApriFolder.Visible = False
        ' 
        ' BtnSalva
        ' 
        BtnSalva.Location = New Point(102, 600)
        BtnSalva.Name = "BtnSalva"
        BtnSalva.Size = New Size(100, 34)
        BtnSalva.TabIndex = 13
        BtnSalva.Text = "Salva"
        BtnSalva.UseVisualStyleBackColor = True
        BtnEdit.Location = New Point(12, 600)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(80, 34)
        BtnEdit.Text = "Edit"
        BtnEdit.TabIndex = 14
        BtnEdit.UseVisualStyleBackColor = True
        BtnAnnulla.Location = New Point(212, 600)
        BtnAnnulla.Name = "BtnAnnulla"
        BtnAnnulla.Size = New Size(100, 34)
        BtnAnnulla.Text = "Annulla"
        BtnAnnulla.TabIndex = 15
        BtnAnnulla.UseVisualStyleBackColor = True
        ' 
        ' PnlStato
        ' 
        PnlFoto.BorderStyle = BorderStyle.FixedSingle
        PnlFoto.Controls.Add(LblFotoOriginali)
        PnlFoto.Controls.Add(FlpFotoOriginali)
        PnlFoto.Location = New Point(778, 104)
        PnlFoto.Name = "PnlFoto"
        PnlFoto.Size = New Size(431, 696)
        PnlFoto.TabIndex = 4
        LblFotoOriginali.Location = New Point(8, 8)
        LblFotoOriginali.Name = "LblFotoOriginali"
        LblFotoOriginali.Size = New Size(413, 28)
        LblFotoOriginali.Text = "Fotografie originali"
        FlpFotoOriginali.Location = New Point(4, 42)
        FlpFotoOriginali.Name = "FlpFotoOriginali"
        FlpFotoOriginali.Size = New Size(421, 648)
        FlpFotoOriginali.AutoScroll = True
        FlpFotoOriginali.BackColor = Color.White
        PnlStato.BackColor = Color.FromArgb(CByte(230), CByte(235), CByte(241))
        PnlStato.Controls.Add(StatoCartelle)
        PnlStato.Controls.Add(StatoFoto)
        PnlStato.Controls.Add(StatoCatalogate)
        PnlStato.Location = New Point(12, 810)
        PnlStato.Name = "PnlStato"
        PnlStato.Size = New Size(1197, 28)
        PnlStato.TabIndex = 3
        ' 
        ' StatoCartelle
        ' 
        StatoCartelle.Location = New Point(8, 5)
        StatoCartelle.Name = "StatoCartelle"
        StatoCartelle.Size = New Size(165, 20)
        StatoCartelle.TabIndex = 0
        StatoCartelle.Text = "Cartelle: 0"
        ' 
        ' StatoFoto
        ' 
        StatoFoto.Location = New Point(180, 5)
        StatoFoto.Name = "StatoFoto"
        StatoFoto.Size = New Size(165, 20)
        StatoFoto.TabIndex = 1
        StatoFoto.Text = "Foto: 0"
        ' 
        ' StatoCatalogate
        ' 
        StatoCatalogate.Location = New Point(352, 5)
        StatoCatalogate.Name = "StatoCatalogate"
        StatoCatalogate.Size = New Size(165, 20)
        StatoCatalogate.TabIndex = 2
        StatoCatalogate.Text = "Catalogate: 0"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1217, 850)
        Controls.Add(PnlElenco)
        Controls.Add(PnlDettaglio)
        Controls.Add(PnlFiltri)
        Controls.Add(PnlStato)
        Controls.Add(PnlFoto)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MY_foto - Archivio fotografico"
        PnlFiltri.ResumeLayout(False)
        PnlFiltri.PerformLayout()
        PnlElenco.ResumeLayout(False)
        CType(DgvCartelle, ComponentModel.ISupportInitialize).EndInit()
        PnlDettaglio.ResumeLayout(False)
        PnlDettaglio.PerformLayout()
        PnlFoto.ResumeLayout(False)
        PnlStato.ResumeLayout(False)
        ResumeLayout(False)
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
    Friend WithEvents PnlElenco As Panel
    Friend WithEvents DgvCartelle As DataGridView
    Friend WithEvents TrvCartelle As TreeView
    Friend WithEvents BtnVisualizzazione As Button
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
    Friend WithEvents BtnEdit As Button
    Friend WithEvents BtnAnnulla As Button
    Friend WithEvents PnlFoto As Panel
    Friend WithEvents LblFotoOriginali As Label
    Friend WithEvents FlpFotoOriginali As FlowLayoutPanel
    Friend WithEvents PnlStato As Panel
    Friend WithEvents ColAnno As DataGridViewTextBoxColumn
    Friend WithEvents ColTitolo As DataGridViewTextBoxColumn
    Friend WithEvents ColFoto As DataGridViewTextBoxColumn
    Friend WithEvents ColCatalogato As DataGridViewTextBoxColumn
    Friend WithEvents StatoCartelle As Label
    Friend WithEvents StatoFoto As Label
    Friend WithEvents StatoCatalogate As Label

End Class
