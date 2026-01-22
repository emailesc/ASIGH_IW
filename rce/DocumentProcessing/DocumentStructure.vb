' ============================================================================
' ASIGH_IW.RCE.DocumentProcessing
' Archivo: DocumentStructure.vb
' Propósito: Modelo de estructura de documento
' ============================================================================

Imports System.Collections.Generic

Namespace RCE.DocumentProcessing

    ''' <summary>
    ''' Estructura de un documento extraído
    ''' </summary>
    Public Class DocumentStructure
        Public Property FileName As String
        Public Property FileType As String
        Public Property Title As String
        Public Property Sections As List(Of DocumentSection)
        Public Property RawText As String
        Public Property Metadata As Dictionary(Of String, Object)
        Public Property EstimatedTokens As Integer
    End Class

    ''' <summary>
    ''' Sección de un documento
    ''' </summary>
    Public Class DocumentSection
        Public Property Id As String
        Public Property Title As String
        Public Property Level As Integer
        Public Property Content As String
        Public Property Order As Integer
        Public Property ParentId As String
    End Class

End Namespace
