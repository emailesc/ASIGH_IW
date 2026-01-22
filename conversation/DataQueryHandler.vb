' ============================================================================
' ASIGH_IW.Conversation
' Archivo: DataQueryHandler.vb
' Propósito: Manejador de preguntas sobre datos operativos
' ============================================================================

Imports System.Data
Imports ASIGH_IW.DataAccess.Executors
Imports ASIGH_IW.RAG

Namespace Conversation

    ''' <summary>
    ''' Maneja preguntas sobre datos operativos
    ''' </summary>
    Public Class DataQueryHandler

        Private _queryExecutor As SafeQueryExecutor
        Private _claudeClient As RAG.ExternalServices.ClaudeClient

        Public Sub New()
            _queryExecutor = New SafeQueryExecutor()
            ' TODO: Inicializar ClaudeClient
        End Sub

        ''' <summary>
        ''' Procesa pregunta sobre datos
        ''' </summary>
        Public Async Function ProcessQuestion(
            userQuestion As String,
            clienteId As Integer,
            userId As Integer
        ) As Task(Of DataQueryResponse)
            ' TODO: Implementar flujo datos
            ' 1. Identificar query apropiada
            ' 2. Ejecutar query segura (SafeQueryExecutor)
            ' 3. Formatear resultados (ClaudeClient)
            ' 4. Return respuesta comprensible
            Throw New NotImplementedException()
        End Function

    End Class

    Public Class DataQueryResponse
        Public Property Answer As String
        Public Property QueryExecuted As String
        Public Property ResultCount As Integer
        Public Property RawData As DataTable
    End Class

End Namespace
