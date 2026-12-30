Imports System.IO
Imports System.Data

Partial Public Class Form1
    Private Sub OrganizzaMenuAggiornamento(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' Mantiene le voci e i relativi gestori esistenti negli strumenti manuali.
        Dim MenuManutenzione As New ToolStripMenuItem("Strumenti di manutenzione")
        For Each Voce As ToolStripItem In New ToolStripItem() {Scansione, AllineaDatabase, CreaMiniature, VerificaZip}
            MenuArchivio.DropDownItems.Remove(Voce)
            MenuManutenzione.DropDownItems.Add(Voce)
        Next
        For I As Integer = MenuArchivio.DropDownItems.Count - 1 To 0 Step -1
            Dim Voce As ToolStripItem = MenuArchivio.DropDownItems(I)
            If Voce.Text = "Pubblica aggiornamento Android" Then
                MenuArchivio.DropDownItems.Remove(Voce)
                Voce.Dispose()
            End If
        Next
        Dim Aggiorna As New ToolStripMenuItem("Aggiorna e pubblica")
        Dim Registro As New ToolStripMenuItem("Registro modifiche")
        AddHandler Aggiorna.Click, AddressOf ApriAggiornamentoMaster
        AddHandler Registro.Click, AddressOf ApriRegistroMaster
        MenuArchivio.DropDownItems.Insert(0, Aggiorna)
        MenuArchivio.DropDownItems.Insert(1, Registro)
        MenuArchivio.DropDownItems.Insert(2, MenuManutenzione)
    End Sub

    Private Sub ApriAggiornamentoMaster(sender As Object, e As EventArgs)
        If InModifica Then Return
        Try
            Dim Cartella As String = ""
            Dim A As Integer = 0
            If RigaCorrente IsNot Nothing Then
                Cartella = RigaCorrente("FOLDER").ToString()
                A = Convert.ToInt32(RigaCorrente("ANNO"))
            ElseIf TrvCartelle.Visible AndAlso TrvCartelle.SelectedNode IsNot Nothing Then
                Cartella = TrvCartelle.SelectedNode.Name.TrimEnd("\"c)
                Integer.TryParse(Cartella.Split("\"c)(0), A)
            End If
            If String.IsNullOrWhiteSpace(Gbl_PathDatabase) OrElse Not File.Exists(Gbl_PathDatabase) Then
                Throw New IOException("Configurare il database Master.")
            End If
            RegistroModifiche.Inizializza()
            Using F As New Form_AggiornaArchivio(Cartella, A)
                F.ShowDialog(Me)
            End Using
            ' Anche una pubblicazione annullata può avere completato l'allineamento locale.
            AggiornaDimensioneArchivio()
            CaricaElenco(True)
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "Aggiornamento Master")
        End Try
    End Sub

    Private Sub ApriRegistroMaster(sender As Object, e As EventArgs)
        If InModifica Then Return
        Try
            RegistroModifiche.Inizializza()
            Using F As New Form_RegistroModifiche()
                F.ShowDialog(Me)
            End Using
        Catch ex As Exception
            MessageBox.Show(Me, ex.Message, "Registro modifiche")
        End Try
    End Sub
End Class
