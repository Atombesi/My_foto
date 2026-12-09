Imports Microsoft.Data.Sqlite
Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Read_ini()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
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
