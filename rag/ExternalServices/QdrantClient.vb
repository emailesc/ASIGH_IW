' ASIGH_IW.RAG.ExternalServices - QdrantClient.vb
Namespace RAG.ExternalServices
    Public Class QdrantClient
        Public Async Function Search(collection As String, vector As Single(), limit As Integer) As Task(Of List(Of SearchResult))
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class SearchResult
        Public Property Id As String
        Public Property Score As Single
        Public Property Payload As Object
    End Class
End Namespace
