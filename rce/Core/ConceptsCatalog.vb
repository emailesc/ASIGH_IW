' ============================================================================
' ASIGH_IW.RCE.Core
' Archivo: ConceptsCatalog.vb
' Propósito: Gestión del catálogo de conceptos del RCE
' ============================================================================

Imports System.Collections.Generic

Namespace RCE.Core

    ''' <summary>
    ''' Gestiona el catálogo de conceptos del RCE
    ''' </summary>
    Public Class ConceptsCatalog

        Private _concepts As Dictionary(Of String, ConceptDefinition)
        Private _isLoaded As Boolean = False

        ''' <summary>
        ''' Carga el catálogo desde archivo JSON
        ''' </summary>
        Public Sub LoadFromFile(filePath As String)
            ' TODO: Implementar carga desde JSON
            Throw New NotImplementedException()
        End Sub

        ''' <summary>
        ''' Obtiene un concepto por nombre
        ''' </summary>
        Public Function GetConcept(name As String) As ConceptDefinition
            ' TODO: Implementar búsqueda
            Throw New NotImplementedException()
        End Function

        ''' <summary>
        ''' Obtiene conceptos por tipo
        ''' </summary>
        Public Function GetByType(conceptType As String) As List(Of ConceptDefinition)
            ' TODO: Implementar filtrado por tipo
            Throw New NotImplementedException()
        End Function

        ''' <summary>
        ''' Verifica si el catálogo está cargado
        ''' </summary>
        Public ReadOnly Property IsLoaded As Boolean
            Get
                Return _isLoaded
            End Get
        End Property

    End Class

    ''' <summary>
    ''' Definición de un concepto
    ''' </summary>
    Public Class ConceptDefinition
        Public Property Name As String
        Public Property CanonicalId As String
        Public Property Type As String
        Public Property Description As String
        Public Property State As String
        Public Property Aliases As List(Of String)
    End Class

End Namespace
