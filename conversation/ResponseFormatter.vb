' ============================================================================
' ASIGH_IW.Conversation
' Archivo: ResponseFormatter.vb
' Propósito: Formateador de respuestas del asistente
' ============================================================================

Namespace Conversation

    ''' <summary>
    ''' Formatea respuestas del asistente
    ''' </summary>
    Public Class ResponseFormatter

        ''' <summary>
        ''' Formatea respuesta RAG con trazabilidad
        ''' </summary>
        Public Function FormatRAGResponse(response As RAGResponse) As String
            ' TODO: Formatear respuesta con fuentes
            Throw New NotImplementedException()
        End Function

        ''' <summary>
        ''' Formatea respuesta de datos
        ''' </summary>
        Public Function FormatDataResponse(response As DataQueryResponse) As String
            ' TODO: Formatear datos en lenguaje natural
            Throw New NotImplementedException()
        End Function

        ''' <summary>
        ''' Formatea mensaje de error amigable
        ''' </summary>
        Public Function FormatError(errorMessage As String) As String
            ' TODO: Convertir error técnico en mensaje amigable
            Throw New NotImplementedException()
        End Function

    End Class

End Namespace
