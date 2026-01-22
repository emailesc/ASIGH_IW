' ============================================================================
' ASIGH_IW.RAG.Retrieval
' Archivo: ContextBuilder.vb
' Propósito: Constructor de contexto para LLM
' ============================================================================

Imports ASIGH_IW.RAG.ExternalServices

Namespace RAG.Retrieval

    ''' <summary>
    ''' Construye contexto para el LLM desde resultados de búsqueda
    ''' </summary>
    Public Class ContextBuilder

        ''' <summary>
        ''' Construye contexto desde resultados de búsqueda
        ''' </summary>
        Public Function BuildContext(searchResults As List(Of SearchResult)) As String
            ' TODO: Formatear resultados en contexto para Claude
            ' Incluir: texto, metadata, trazabilidad
            Throw New NotImplementedException()
        End Function

        ''' <summary>
        ''' Construye prompt completo
        ''' </summary>
        Public Function BuildPrompt(context As String, userQuestion As String) As String
            ' TODO: Construir prompt para Claude API
            Throw New NotImplementedException()
        End Function

    End Class

End Namespace
