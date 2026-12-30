Imports System.IO
Imports System.Data

Friend Enum TipoAggiornamento
    Modificate
    Cartella
    Anno
    Tutto
End Enum

Friend Class AmbitoAggiornamento
    Friend ReadOnly Tipo As TipoAggiornamento
    Friend ReadOnly Anno As Integer
    Friend ReadOnly Cartella As String
    Friend ReadOnly Pendenti As HashSet(Of String)

    Friend Sub New(Scelta As TipoAggiornamento, AnnoScelto As Integer, CartellaScelta As String, DatiPendenti As DataTable)
        Tipo = Scelta
        Anno = AnnoScelto
        Cartella = Normalizza(CartellaScelta)
        Pendenti = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each R As DataRow In DatiPendenti.Rows
            Dim P As String = Normalizza(R("FOLDER").ToString())
            If P <> "" Then Pendenti.Add(P)
        Next
    End Sub

    Friend ReadOnly Property Descrizione As String
        Get
            Select Case Tipo
                Case TipoAggiornamento.Modificate
                    Return "Cartelle modificate (" & Pendenti.Count & ")"
                Case TipoAggiornamento.Cartella
                    Return Cartella & " e sottocartelle"
                Case TipoAggiornamento.Anno
                    Return "Anno " & Anno
                Case Else
                    Return "Intero archivio"
            End Select
        End Get
    End Property

    Friend Shared Function Normalizza(Percorso As String) As String
        Return If(Percorso, "").Replace("/"c, "\"c).TrimEnd("\"c)
    End Function

    Friend Function Comprende(Folder As String, A As Integer) As Boolean
        Dim P As String = Normalizza(Folder)
        Select Case Tipo
            Case TipoAggiornamento.Modificate
                Return Pendenti.Contains(P)
            Case TipoAggiornamento.Cartella
                Return String.Equals(P, Cartella, StringComparison.OrdinalIgnoreCase) OrElse
                    P.StartsWith(Cartella & "\", StringComparison.OrdinalIgnoreCase)
            Case TipoAggiornamento.Anno
                Return A = Anno
            Case Else
                Return True
        End Select
    End Function

    Friend Shared Function PercorsoOriginale(Radice As String, Relativo As String) As String
        If String.IsNullOrWhiteSpace(Relativo) OrElse Path.IsPathRooted(Relativo) Then Throw New IOException("Percorso relativo non valido: " & Relativo)
        Dim P As String = Path.GetFullPath(Path.Combine(Radice, Relativo))
        Dim R As String = Path.GetRelativePath(Path.GetFullPath(Radice), P)
        If R = "." OrElse R = ".." OrElse R.StartsWith("..\", StringComparison.Ordinal) OrElse Path.IsPathRooted(R) Then
            Throw New IOException("Percorso esterno all'archivio: " & Relativo)
        End If
        Return P
    End Function
End Class
