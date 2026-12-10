<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_EsploraFoto
    Inherits System.Windows.Forms.Form
    Private components As System.ComponentModel.IContainer

    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Griglia = New DataGridView()
        ColMiniatura = New DataGridViewImageColumn()
        ColMiniatura2 = New DataGridViewImageColumn()
        PicFoto = New PictureBox()
        LblRicerca = New Label()
        LblStato = New Label()
        LblFoto = New Label()
        TimerMiniature = New System.Windows.Forms.Timer(components)
        TimerAnteprima = New System.Windows.Forms.Timer(components)
        CType(Griglia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(PicFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        Griglia.Location = New Point(12, 42)
        Griglia.Size = New Size(320, 650)
        Griglia.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        Griglia.AllowUserToAddRows = False
        Griglia.AllowUserToDeleteRows = False
        Griglia.AllowUserToResizeRows = False
        Griglia.AllowUserToResizeColumns = False
        Griglia.ReadOnly = True
        Griglia.MultiSelect = False
        Griglia.VirtualMode = True
        Griglia.RowHeadersVisible = False
        Griglia.ColumnHeadersVisible = False
        Griglia.SelectionMode = DataGridViewSelectionMode.CellSelect
        Griglia.RowTemplate.Height = 158
        Griglia.Columns.AddRange(New DataGridViewColumn() {ColMiniatura, ColMiniatura2})
        ColMiniatura.Name = "ColMiniatura"
        ColMiniatura.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        ColMiniatura.FillWeight = 50
        ColMiniatura.ImageLayout = DataGridViewImageCellLayout.Zoom
        ColMiniatura2.Name = "ColMiniatura2"
        ColMiniatura2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        ColMiniatura2.FillWeight = 50
        ColMiniatura2.ImageLayout = DataGridViewImageCellLayout.Zoom
        ColMiniatura2.SortMode = DataGridViewColumnSortMode.NotSortable
        PicFoto.Location = New Point(342, 42)
        PicFoto.Size = New Size(746, 650)
        PicFoto.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        PicFoto.BackColor = Color.FromArgb(32, 32, 32)
        PicFoto.SizeMode = PictureBoxSizeMode.Zoom
        LblRicerca.Location = New Point(12, 10)
        LblRicerca.Size = New Size(1076, 25)
        LblRicerca.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        LblRicerca.AutoEllipsis = True
        LblStato.Location = New Point(12, 700)
        LblStato.Size = New Size(320, 35)
        LblStato.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        LblFoto.Location = New Point(342, 700)
        LblFoto.Size = New Size(746, 35)
        LblFoto.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        LblFoto.AutoEllipsis = True
        TimerMiniature.Interval = 35
        TimerAnteprima.Interval = 100
        ClientSize = New Size(1100, 740)
        MinimumSize = New Size(700, 450)
        Controls.AddRange(New Control() {Griglia, PicFoto, LblRicerca, LblStato, LblFoto})
        Text = "MY_foto - Esplora foto"
        StartPosition = FormStartPosition.CenterScreen
        CType(Griglia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(PicFoto, System.ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Griglia As DataGridView
    Friend WithEvents PicFoto As PictureBox
    Friend WithEvents LblRicerca As Label
    Friend WithEvents LblStato As Label
    Friend WithEvents LblFoto As Label
    Friend WithEvents TimerMiniature As System.Windows.Forms.Timer
    Friend WithEvents TimerAnteprima As System.Windows.Forms.Timer
    Friend WithEvents ColMiniatura As DataGridViewImageColumn
    Friend WithEvents ColMiniatura2 As DataGridViewImageColumn
End Class
