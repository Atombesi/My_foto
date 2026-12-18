Imports System.Data
Imports System.IO

Partial Public Class Form1
    Private FinestraEsportazione As Form_EsportaFoto

    Private Sub BtnEsportaFoto_Click(sender As Object, e As EventArgs) Handles BtnEsportaFoto.Click
        If InModifica OrElse ArchivioCompleto Is Nothing Then Return
        If FinestraEsportazione IsNot Nothing AndAlso Not FinestraEsportazione.IsDisposed Then
            FinestraEsportazione.Activate()
            Return
        End If

        ' Aggiorna anche un eventuale filtro Note ancora in attesa del timer.
        If TimerFiltri.Enabled Then
            TimerFiltri.Stop()
            ApplicaFiltri()
        End If

        ' Copia soltanto i percorsi dei record filtrati, non i nodi dell'albero.
        Dim Cartelle As New List(Of String)
        For Each R As DataRowView In ArchivioCompleto.DefaultView
            Cartelle.Add(R("FOLDER").ToString())
        Next
        If Cartelle.Count = 0 Then
            MessageBox.Show(Me, "Nessuna cartella da esportare.", "Esporta foto")
            Return
        End If
        If String.IsNullOrWhiteSpace(Gbl_PathArchivio) OrElse Not Directory.Exists(Gbl_PathArchivio) Then
            MessageBox.Show(Me, "Verificare il percorso dell'archivio.", "Esporta foto")
            Return
        End If

        FinestraEsportazione = New Form_EsportaFoto(Gbl_PathArchivio, Cartelle.ToArray())
        BtnEsportaFoto.Enabled = False
        AddHandler FinestraEsportazione.FormClosed, AddressOf EsportazioneChiusa
        FinestraEsportazione.Show(Me)
    End Sub

    Private Sub EsportazioneChiusa(sender As Object, e As FormClosedEventArgs)
        FinestraEsportazione = Nothing
        If Not IsDisposed AndAlso Not Disposing Then BtnEsportaFoto.Enabled = True
    End Sub
End Class
