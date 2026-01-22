' ============================================================================
' ASIGH_IW.RCE.DocumentProcessing
' Archivo: IDocumentExtractor.vb
' Propósito: Interfaz común para extractores de documentos
' ============================================================================

Imports System.Collections.Generic

Namespace RCE.DocumentProcessing

    ''' <summary>
    ''' Interfaz común para extractores de documentos
    ''' </summary>
    Public Interface IDocumentExtractor

        ''' <summary>
        ''' Extrae estructura de un documento
        ''' </summary>
        Function Extract(filePath As String) As DocumentStructure

        ''' <summary>
        ''' Obtiene extensiones soportadas
        ''' </summary>
        Function GetSupportedExtensions() As List(Of String)

    End Interface

End Namespace
