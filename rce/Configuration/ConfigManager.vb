' ============================================================================
' ASIGH_IW.RCE.Configuration
' Archivo: ConfigManager.vb
' Propósito: Gestor de configuración centralizada
' ============================================================================

Imports System.IO
Imports Newtonsoft.Json

Namespace RCE.Configuration

    ''' <summary>
    ''' Gestor de configuración del sistema
    ''' </summary>
    Public Class ConfigManager

        Private Shared _instance As ConfigManager
        Private _config As AssistantConfig

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Singleton
        ''' </summary>
        Public Shared ReadOnly Property Instance As ConfigManager
            Get
                If _instance Is Nothing Then
                    _instance = New ConfigManager()
                End If
                Return _instance
            End Get
        End Property

        ''' <summary>
        ''' Carga configuración desde archivo JSON
        ''' </summary>
        Public Sub LoadFromFile(filePath As String)
            ' TODO: Cargar JSON y deserializar
            Dim json = File.ReadAllText(filePath)
            _config = JsonConvert.DeserializeObject(Of AssistantConfig)(json)
        End Sub

        ''' <summary>
        ''' Obtiene configuración
        ''' </summary>
        Public ReadOnly Property Config As AssistantConfig
            Get
                Return _config
            End Get
        End Property

    End Class

    Public Class AssistantConfig
        Public Property Version As String
        Public Property Environment As String
        Public Property APIs As APIConfiguration
        Public Property Collections As Dictionary(Of String, String)
        Public Property RCE As RCEConfiguration
        Public Property Chunking As ChunkingConfiguration
        Public Property Search As SearchConfiguration
    End Class

    Public Class APIConfiguration
        Public Property Voyage As VoyageConfig
        Public Property Qdrant As QdrantConfig
        Public Property Claude As ClaudeConfig
    End Class

    Public Class VoyageConfig
        Public Property ApiKey As String
        Public Property Endpoint As String
        Public Property Model As String
        Public Property Dimensions As Integer
    End Class

    Public Class QdrantConfig
        Public Property Endpoint As String
        Public Property ApiKey As String
    End Class

    Public Class ClaudeConfig
        Public Property ApiKey As String
        Public Property Endpoint As String
        Public Property Model As String
        Public Property MaxTokens As Integer
    End Class

    Public Class RCEConfiguration
        Public Property ConceptsCatalogPath As String
        Public Property Version As String
        Public Property AutoValidate As Boolean
    End Class

    Public Class ChunkingConfiguration
        Public Property ASPX As ChunkingStrategy
        Public Property Word As ChunkingStrategy
    End Class

    Public Class ChunkingStrategy
        Public Property Strategy As String
        Public Property MaxTokens As Integer
        Public Property MinTokens As Integer
    End Class

    Public Class SearchConfiguration
        Public Property DefaultLimit As Integer
        Public Property MinScore As Double
        Public Property HighScoreThreshold As Double
    End Class

End Namespace
