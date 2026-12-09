Imports Microsoft.Data.Sqlite
Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            Dim Totale As Integer

            Totale = ScansionaArchivio("G:\My\MY_foto", "G:\My\MY_foto\Scansione.csv")

            MessageBox.Show("Cartelle rilevate: " & Totale.ToString())

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try
    End Sub
End Class
