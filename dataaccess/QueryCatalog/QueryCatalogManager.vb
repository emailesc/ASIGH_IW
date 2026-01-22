' ASIGH_IW.DataAccess.QueryCatalog - QueryCatalogManager.vb
Namespace ASIGH_IW.DataAccess.QueryCatalog
    Public Class QueryCatalogManager
        Public Sub LoadFromFolder(folderPath As String)
            Throw New NotImplementedException()
        End Sub
        Public Function GetQuery(key As String) As QueryDefinition
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class QueryDefinition
        Public Property Key As String
        Public Property SqlTemplate As String
        Public Property MaxResults As Integer
    End Class
End Namespace
