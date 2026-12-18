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
        L1 = New Label()
        L2 = New Label()
        CercaInclusi = New TextBox()
        CercaEsclusi = New TextBox()
        BtnInclusi = New Button()
        BtnEsclusi = New Button()
        ModoOR = New CheckBox()
        Advanced = New CheckBox()
        ResetFiltri = New Button()
        BtnEsploraFoto = New Button()
        BtnEsportaFoto = New Button()
        NascondiCell = New CheckBox()
        SoloDaCatalogare = New CheckBox()
        SoloZipMancanti = New CheckBox()
        AnniCrescenti = New CheckBox()
        Periodo = New CheckBox()
        Dal = New ComboBox()
        LAl = New Label()
        Al = New ComboBox()
        NoteFiltro = New CheckBox()
        TestoNote = New TextBox()
        ElencoTag = New Button()
        Barra = New MenuStrip()
        MenuArchivio = New ToolStripMenuItem()
        Scansione = New ToolStripMenuItem()
        CreaMiniature = New ToolStripMenuItem()
        VerificaZip = New ToolStripMenuItem()
        AllineaDatabase = New ToolStripMenuItem()
        Esci = New ToolStripMenuItem()
        Visualizzazione = New ToolStripMenuItem()
        Espandi = New ToolStripMenuItem()
        Comprimi = New ToolStripMenuItem()
        PnlFiltri = New Panel()
        PnlElenco = New Panel()
        TrvCartelle = New TreeView()
        DgvCartelle = New DataGridView()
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
        ChkCatalogato = New CheckBox()
        LblZip = New Label()
        BtnCreaZip = New Button()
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
        StatoDimensione = New Label()
        Barra.SuspendLayout()
        PnlFiltri.SuspendLayout()
        PnlElenco.SuspendLayout()
        CType(DgvCartelle, ComponentModel.ISupportInitialize).BeginInit()
        PnlDettaglio.SuspendLayout()
        PnlFoto.SuspendLayout()
        PnlStato.SuspendLayout()
        SuspendLayout()
        ' 
        ' L1
        ' 
        L1.Location = New Point(8, 8)
        L1.Name = "L1"
        L1.Size = New Size(390, 20)
        L1.TabIndex = 0
        L1.Text = "Tag da cercare"
        ' 
        ' L2
        ' 
        L2.Location = New Point(500, 8)
        L2.Name = "L2"
        L2.Size = New Size(300, 20)
        L2.TabIndex = 1
        L2.Text = "Tag da escludere"
        ' 
        ' CercaInclusi
        ' 
        CercaInclusi.CharacterCasing = CharacterCasing.Upper
        CercaInclusi.Location = New Point(8, 30)
        CercaInclusi.Name = "CercaInclusi"
        CercaInclusi.Size = New Size(390, 23)
        CercaInclusi.TabIndex = 2
        ' 
        ' CercaEsclusi
        ' 
        CercaEsclusi.CharacterCasing = CharacterCasing.Upper
        CercaEsclusi.Location = New Point(500, 30)
        CercaEsclusi.Name = "CercaEsclusi"
        CercaEsclusi.Size = New Size(300, 23)
        CercaEsclusi.TabIndex = 3
        ' 
        ' BtnInclusi
        ' 
        BtnInclusi.Location = New Point(402, 29)
        BtnInclusi.Name = "BtnInclusi"
        BtnInclusi.Size = New Size(34, 26)
        BtnInclusi.TabIndex = 4
        BtnInclusi.Text = "..."
        ' 
        ' BtnEsclusi
        ' 
        BtnEsclusi.Location = New Point(804, 29)
        BtnEsclusi.Name = "BtnEsclusi"
        BtnEsclusi.Size = New Size(34, 26)
        BtnEsclusi.TabIndex = 5
        BtnEsclusi.Text = "..."
        ' 
        ' ModoOR
        ' 
        ModoOR.Location = New Point(440, 30)
        ModoOR.Name = "ModoOR"
        ModoOR.Size = New Size(58, 25)
        ModoOR.TabIndex = 6
        ModoOR.Text = "OR"
        ' 
        ' Advanced
        ' 
        Advanced.Location = New Point(850, 8)
        Advanced.Name = "Advanced"
        Advanced.Size = New Size(110, 25)
        Advanced.TabIndex = 7
        Advanced.Text = "Advanced"
        ' 
        ' ResetFiltri
        ' 
        ResetFiltri.Location = New Point(850, 35)
        ResetFiltri.Name = "ResetFiltri"
        ResetFiltri.Size = New Size(110, 28)
        ResetFiltri.TabIndex = 8
        ResetFiltri.Text = "Azzera filtri"
        ' 
        ' BtnEsploraFoto
        ' 
        BtnEsploraFoto.Location = New Point(975, 29)
        BtnEsploraFoto.Name = "BtnEsploraFoto"
        BtnEsploraFoto.Size = New Size(140, 32)
        BtnEsploraFoto.TabIndex = 9
        BtnEsploraFoto.Text = "Esplora foto"
        BtnEsploraFoto.UseVisualStyleBackColor = True
        ' 
        ' BtnEsportaFoto
        '
        BtnEsportaFoto.Location = New Point(1120, 29)
        BtnEsportaFoto.Name = "BtnEsportaFoto"
        BtnEsportaFoto.Size = New Size(70, 32)
        BtnEsportaFoto.TabIndex = 10
        BtnEsportaFoto.Text = "Esporta"
        BtnEsportaFoto.UseVisualStyleBackColor = True
        '
        ' NascondiCell
        ' 
        NascondiCell.Location = New Point(7, 6)
        NascondiCell.Name = "NascondiCell"
        NascondiCell.Size = New Size(121, 24)
        NascondiCell.TabIndex = 9
        NascondiCell.Text = "Nascondi CELL"
        ' 
        ' SoloDaCatalogare
        ' 
        SoloDaCatalogare.Location = New Point(139, 5)
        SoloDaCatalogare.Name = "SoloDaCatalogare"
        SoloDaCatalogare.Size = New Size(136, 24)
        SoloDaCatalogare.TabIndex = 10
        SoloDaCatalogare.Text = "Solo da catalogare"
        SoloZipMancanti.Location = New Point(278, 5)
        SoloZipMancanti.Name = "SoloZipMancanti"
        SoloZipMancanti.Size = New Size(120, 24)
        SoloZipMancanti.TabIndex = 12
        SoloZipMancanti.Text = "ZIP mancanti"
        ' 
        ' AnniCrescenti
        ' 
        AnniCrescenti.Location = New Point(176, 40)
        AnniCrescenti.Name = "AnniCrescenti"
        AnniCrescenti.Size = New Size(205, 24)
        AnniCrescenti.TabIndex = 11
        AnniCrescenti.Text = "Anni crescenti"
        ' 
        ' Periodo
        ' 
        Periodo.Location = New Point(8, 86)
        Periodo.Name = "Periodo"
        Periodo.Size = New Size(105, 25)
        Periodo.TabIndex = 12
        Periodo.Text = "Periodo dal"
        ' 
        ' Dal
        ' 
        Dal.DropDownStyle = ComboBoxStyle.DropDownList
        Dal.Location = New Point(115, 86)
        Dal.Name = "Dal"
        Dal.Size = New Size(80, 23)
        Dal.TabIndex = 13
        ' 
        ' LAl
        ' 
        LAl.Location = New Point(202, 90)
        LAl.Name = "LAl"
        LAl.Size = New Size(23, 20)
        LAl.TabIndex = 14
        LAl.Text = "Al"
        ' 
        ' Al
        ' 
        Al.DropDownStyle = ComboBoxStyle.DropDownList
        Al.Location = New Point(225, 86)
        Al.Name = "Al"
        Al.Size = New Size(80, 23)
        Al.TabIndex = 15
        ' 
        ' NoteFiltro
        ' 
        NoteFiltro.Location = New Point(330, 86)
        NoteFiltro.Name = "NoteFiltro"
        NoteFiltro.Size = New Size(145, 25)
        NoteFiltro.TabIndex = 16
        NoteFiltro.Text = "Cerca nelle note"
        ' 
        ' TestoNote
        ' 
        TestoNote.Location = New Point(480, 86)
        TestoNote.Name = "TestoNote"
        TestoNote.Size = New Size(480, 23)
        TestoNote.TabIndex = 17
        ' 
        ' ElencoTag
        ' 
        ElencoTag.Location = New Point(302, 382)
        ElencoTag.Name = "ElencoTag"
        ElencoTag.Size = New Size(34, 23)
        ElencoTag.TabIndex = 18
        ElencoTag.Text = "..."
        ' 
        ' Barra
        ' 
        Barra.Dock = DockStyle.None
        Barra.Items.AddRange(New ToolStripItem() {MenuArchivio, Visualizzazione})
        Barra.Location = New Point(0, 0)
        Barra.Name = "Barra"
        Barra.Size = New Size(168, 24)
        Barra.TabIndex = 0
        ' 
        ' MenuArchivio
        ' 
        MenuArchivio.DropDownItems.AddRange(New ToolStripItem() {Scansione, AllineaDatabase, CreaMiniature, VerificaZip, Esci})
        MenuArchivio.Name = "MenuArchivio"
        MenuArchivio.Size = New Size(63, 20)
        MenuArchivio.Text = "Archivio"
        ' 
        ' Scansione
        ' 
        Scansione.Name = "Scansione"
        Scansione.Size = New Size(172, 22)
        Scansione.Text = "Scansiona archivio"
        ' 
        ' CreaMiniature
        ' 
        CreaMiniature.Name = "CreaMiniature"
        CreaMiniature.Size = New Size(172, 22)
        CreaMiniature.Text = "Crea miniature"
        VerificaZip.Name = "VerificaZip"
        VerificaZip.Text = "Verifica globale ZIP"
        AllineaDatabase.Name = "AllineaDatabase"
        AllineaDatabase.Text = "Allinea database"
        ' 
        ' Esci
        ' 
        Esci.Name = "Esci"
        Esci.Size = New Size(172, 22)
        Esci.Text = "Esci"
        ' 
        ' Visualizzazione
        ' 
        Visualizzazione.DropDownItems.AddRange(New ToolStripItem() {Espandi, Comprimi})
        Visualizzazione.Name = "Visualizzazione"
        Visualizzazione.Size = New Size(97, 20)
        Visualizzazione.Text = "Visualizzazione"
        ' 
        ' Espandi
        ' 
        Espandi.Name = "Espandi"
        Espandi.Size = New Size(164, 22)
        Espandi.Text = "Espandi albero"
        ' 
        ' Comprimi
        ' 
        Comprimi.Name = "Comprimi"
        Comprimi.Size = New Size(164, 22)
        Comprimi.Text = "Comprimi albero"
        ' 
        ' PnlFiltri
        ' 
        PnlFiltri.BackColor = Color.FromArgb(CByte(230), CByte(235), CByte(241))
        PnlFiltri.Controls.Add(L1)
        PnlFiltri.Controls.Add(L2)
        PnlFiltri.Controls.Add(CercaInclusi)
        PnlFiltri.Controls.Add(CercaEsclusi)
        PnlFiltri.Controls.Add(BtnInclusi)
        PnlFiltri.Controls.Add(BtnEsclusi)
        PnlFiltri.Controls.Add(ModoOR)
        PnlFiltri.Controls.Add(Advanced)
        PnlFiltri.Controls.Add(ResetFiltri)
        PnlFiltri.Controls.Add(BtnEsploraFoto)
        PnlFiltri.Controls.Add(BtnEsportaFoto)
        PnlFiltri.Controls.Add(Periodo)
        PnlFiltri.Controls.Add(Dal)
        PnlFiltri.Controls.Add(LAl)
        PnlFiltri.Controls.Add(Al)
        PnlFiltri.Controls.Add(NoteFiltro)
        PnlFiltri.Controls.Add(TestoNote)
        PnlFiltri.Location = New Point(12, 36)
        PnlFiltri.Name = "PnlFiltri"
        PnlFiltri.Size = New Size(1197, 120)
        PnlFiltri.TabIndex = 2
        ' 
        ' PnlElenco
        ' 
        PnlElenco.BorderStyle = BorderStyle.FixedSingle
        PnlElenco.Controls.Add(AnniCrescenti)
        PnlElenco.Controls.Add(TrvCartelle)
        PnlElenco.Controls.Add(DgvCartelle)
        PnlElenco.Controls.Add(BtnVisualizzazione)
        PnlElenco.Controls.Add(NascondiCell)
        PnlElenco.Controls.Add(SoloDaCatalogare)
        PnlElenco.Controls.Add(SoloZipMancanti)
        PnlElenco.Location = New Point(12, 166)
        PnlElenco.Name = "PnlElenco"
        PnlElenco.Size = New Size(400, 696)
        PnlElenco.TabIndex = 0
        ' 
        ' TrvCartelle
        ' 
        TrvCartelle.HideSelection = False
        TrvCartelle.Location = New Point(4, 74)
        TrvCartelle.Name = "TrvCartelle"
        TrvCartelle.Size = New Size(388, 611)
        TrvCartelle.TabIndex = 1
        ' 
        ' DgvCartelle
        ' 
        DgvCartelle.AllowUserToAddRows = False
        DgvCartelle.AllowUserToDeleteRows = False
        DgvCartelle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DgvCartelle.BackgroundColor = Color.White
        DgvCartelle.Location = New Point(4, 74)
        DgvCartelle.MultiSelect = False
        DgvCartelle.Name = "DgvCartelle"
        DgvCartelle.ReadOnly = True
        DgvCartelle.RowHeadersVisible = False
        DgvCartelle.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvCartelle.Size = New Size(388, 612)
        DgvCartelle.TabIndex = 0
        DgvCartelle.Visible = False
        ' 
        ' BtnVisualizzazione
        ' 
        BtnVisualizzazione.Location = New Point(4, 36)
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
        PnlDettaglio.Controls.Add(ElencoTag)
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
        PnlDettaglio.Controls.Add(ChkCatalogato)
        PnlDettaglio.Controls.Add(LblZip)
        PnlDettaglio.Controls.Add(BtnCreaZip)
        PnlDettaglio.Controls.Add(BtnSalva)
        PnlDettaglio.Controls.Add(BtnEdit)
        PnlDettaglio.Controls.Add(BtnAnnulla)
        PnlDettaglio.Location = New Point(420, 166)
        PnlDettaglio.Name = "PnlDettaglio"
        PnlDettaglio.Size = New Size(350, 696)
        PnlDettaglio.TabIndex = 1
        ' 
        ' LblDettaglio
        ' 
        LblDettaglio.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        LblDettaglio.Location = New Point(12, 12)
        LblDettaglio.Name = "LblDettaglio"
        LblDettaglio.Size = New Size(171, 30)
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
        TxtTag.CharacterCasing = CharacterCasing.Upper
        TxtTag.Location = New Point(12, 382)
        TxtTag.Name = "TxtTag"
        TxtTag.Size = New Size(286, 23)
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
        FlpMiniature.Size = New Size(324, 158)
        FlpMiniature.TabIndex = 9
        ' 
        ' ChkCatalogato
        ' 
        ChkCatalogato.Location = New Point(12, 560)
        ChkCatalogato.Name = "ChkCatalogato"
        ChkCatalogato.Size = New Size(150, 28)
        ChkCatalogato.TabIndex = 11
        ChkCatalogato.Text = "Catalogato"
        ' 
        ' LblZip
        ' 
        LblZip.ForeColor = Color.Red
        LblZip.Font = New Font(LblZip.Font, FontStyle.Bold)
        LblZip.Location = New Point(189, 18)
        LblZip.Name = "LblZip"
        LblZip.Size = New Size(115, 18)
        BtnCreaZip.Location = New Point(306, 12)
        BtnCreaZip.Size = New Size(30, 28)
        BtnCreaZip.Name = "BtnCreaZip"
        BtnCreaZip.Text = "↻"
        BtnCreaZip.UseVisualStyleBackColor = True
        LblZip.TabIndex = 19
        LblZip.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' BtnSalva
        ' 
        BtnSalva.Location = New Point(102, 600)
        BtnSalva.Name = "BtnSalva"
        BtnSalva.Size = New Size(100, 34)
        BtnSalva.TabIndex = 13
        BtnSalva.Text = "Salva"
        BtnSalva.UseVisualStyleBackColor = True
        ' 
        ' BtnEdit
        ' 
        BtnEdit.Location = New Point(12, 600)
        BtnEdit.Name = "BtnEdit"
        BtnEdit.Size = New Size(80, 34)
        BtnEdit.TabIndex = 14
        BtnEdit.Text = "Edit"
        BtnEdit.UseVisualStyleBackColor = True
        ' 
        ' BtnAnnulla
        ' 
        BtnAnnulla.Location = New Point(212, 600)
        BtnAnnulla.Name = "BtnAnnulla"
        BtnAnnulla.Size = New Size(100, 34)
        BtnAnnulla.TabIndex = 15
        BtnAnnulla.Text = "Annulla"
        BtnAnnulla.UseVisualStyleBackColor = True
        ' 
        ' PnlFoto
        ' 
        PnlFoto.BorderStyle = BorderStyle.FixedSingle
        PnlFoto.Controls.Add(LblFotoOriginali)
        PnlFoto.Controls.Add(FlpFotoOriginali)
        PnlFoto.Location = New Point(778, 166)
        PnlFoto.Name = "PnlFoto"
        PnlFoto.Size = New Size(431, 696)
        PnlFoto.TabIndex = 4
        ' 
        ' LblFotoOriginali
        ' 
        LblFotoOriginali.Location = New Point(8, 8)
        LblFotoOriginali.Name = "LblFotoOriginali"
        LblFotoOriginali.Size = New Size(413, 28)
        LblFotoOriginali.TabIndex = 0
        LblFotoOriginali.Text = "Fotografie originali"
        ' 
        ' FlpFotoOriginali
        ' 
        FlpFotoOriginali.AutoScroll = True
        FlpFotoOriginali.BackColor = Color.White
        FlpFotoOriginali.Location = New Point(4, 42)
        FlpFotoOriginali.Name = "FlpFotoOriginali"
        FlpFotoOriginali.Size = New Size(421, 648)
        FlpFotoOriginali.TabIndex = 1
        ' 
        ' PnlStato
        ' 
        PnlStato.BackColor = Color.FromArgb(CByte(230), CByte(235), CByte(241))
        PnlStato.Controls.Add(StatoCartelle)
        PnlStato.Controls.Add(StatoFoto)
        PnlStato.Controls.Add(StatoCatalogate)
        PnlStato.Controls.Add(StatoDimensione)
        PnlStato.Location = New Point(12, 872)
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
        StatoDimensione.Location = New Point(524, 5)
        StatoDimensione.Name = "StatoDimensione"
        StatoDimensione.Size = New Size(350, 20)
        StatoDimensione.TabIndex = 3
        StatoDimensione.Text = "Spazio archivio: -"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1217, 912)
        Controls.Add(Barra)
        Controls.Add(PnlElenco)
        Controls.Add(PnlDettaglio)
        Controls.Add(PnlFiltri)
        Controls.Add(PnlStato)
        Controls.Add(PnlFoto)
        MainMenuStrip = Barra
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MY_foto - Archivio fotografico"
        Barra.ResumeLayout(False)
        Barra.PerformLayout()
        PnlFiltri.ResumeLayout(False)
        PnlFiltri.PerformLayout()
        PnlElenco.ResumeLayout(False)
        CType(DgvCartelle, ComponentModel.ISupportInitialize).EndInit()
        PnlDettaglio.ResumeLayout(False)
        PnlDettaglio.PerformLayout()
        PnlFoto.ResumeLayout(False)
        PnlStato.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents L1 As Label
    Friend WithEvents L2 As Label
    Friend WithEvents CercaInclusi As TextBox
    Friend WithEvents CercaEsclusi As TextBox
    Friend WithEvents BtnInclusi As Button
    Friend WithEvents BtnEsclusi As Button
    Friend WithEvents ModoOR As CheckBox
    Friend WithEvents Advanced As CheckBox
    Friend WithEvents ResetFiltri As Button
    Friend WithEvents BtnEsploraFoto As Button
    Friend WithEvents BtnEsportaFoto As Button
    Friend WithEvents NascondiCell As CheckBox
    Friend WithEvents SoloDaCatalogare As CheckBox
    Friend WithEvents SoloZipMancanti As CheckBox
    Friend WithEvents AnniCrescenti As CheckBox
    Friend WithEvents Periodo As CheckBox
    Friend WithEvents Dal As ComboBox
    Friend WithEvents LAl As Label
    Friend WithEvents Al As ComboBox
    Friend WithEvents NoteFiltro As CheckBox
    Friend WithEvents TestoNote As TextBox
    Friend WithEvents ElencoTag As Button
    Friend WithEvents Barra As MenuStrip
    Friend WithEvents MenuArchivio As ToolStripMenuItem
    Friend WithEvents Scansione As ToolStripMenuItem
    Friend WithEvents CreaMiniature As ToolStripMenuItem
    Friend WithEvents VerificaZip As ToolStripMenuItem
    Friend WithEvents AllineaDatabase As ToolStripMenuItem
    Friend WithEvents Esci As ToolStripMenuItem
    Friend WithEvents Visualizzazione As ToolStripMenuItem
    Friend WithEvents Espandi As ToolStripMenuItem
    Friend WithEvents Comprimi As ToolStripMenuItem
    Friend WithEvents PnlFiltri As Panel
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
    Friend WithEvents ChkCatalogato As CheckBox
    Friend WithEvents LblZip As Label
    Friend WithEvents BtnCreaZip As Button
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
    Friend WithEvents StatoDimensione As Label

End Class

