' ============================================================================
' ASIGH_IW.RCE.Configuration
' Archivo: Logger.vb
' Propósito: Sistema de logging estructurado
' ============================================================================

Imports System.IO
Imports Newtonsoft.Json

Namespace RCE.Configuration

    ''' <summary>
    ''' Sistema de logging estructurado en JSON
    ''' </summary>
    Public Class Logger

        Private Shared _logPath As String = "~/Assistant/Logs/"

        ''' <summary>
        ''' Log de información
        ''' </summary>
        Public Shared Sub Info(message As String, Optional context As Dictionary(Of String, Object) = Nothing)
            Log("INFO", message, context)
        End Sub

        ''' <summary>
        ''' Log de warning
        ''' </summary>
        Public Shared Sub Warning(message As String, Optional context As Dictionary(Of String, Object) = Nothing)
            Log("WARNING", message, context)
        End Sub

        ''' <summary>
        ''' Log de error
        ''' </summary>
        Public Shared Sub [Error](message As String, Optional ex As Exception = Nothing, Optional context As Dictionary(Of String, Object) = Nothing)
            If context Is Nothing Then context = New Dictionary(Of String, Object)
            If ex IsNot Nothing Then
                context("exception") = ex.Message
                context("stacktrace") = ex.StackTrace
            End If
            Log("ERROR", message, context)
        End Sub

        ''' <summary>
        ''' Log genérico
        ''' </summary>
        Private Shared Sub Log(level As String, message As String, context As Dictionary(Of String, Object))
            ' TODO: Implementar logging estructurado a archivo JSON
            ' Estructura: timestamp, level, message, context
            Throw New NotImplementedException()
        End Sub

    End Class

End Namespace
