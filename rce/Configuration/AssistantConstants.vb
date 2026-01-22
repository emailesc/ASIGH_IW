' ============================================================================
' ASIGH.Assistant - Constantes del Sistema
' Archivo: AssistantConstants.vb
' Ubicación: /Assistant/RCE/Configuration/
' Fecha: 2026-01-12
' ============================================================================

Namespace Core

    ''' <summary>
    ''' Constantes globales del sistema ASIGH.Assistant
    ''' </summary>
    Public Class AssistantConstants

        ' ====================================================================
        ' VERSIÓN Y METADATOS
        ' ====================================================================
        Public Const VERSION As String = "1.0.0"
        Public Const BUILD_DATE As String = "2026-01-12"
        Public Const SYSTEM_NAME As String = "ASIGH.Assistant"

        ' ====================================================================
        ' RCE - REPOSITORIO DE CONOCIMIENTO ESTRUCTURADO
        ' ====================================================================
        Public Const RCE_VERSION As String = "120126-132011"

        ' Tipos de conceptos
        Public Const CONCEPT_TYPE_TEMA As String = "tema"
        Public Const CONCEPT_TYPE_PROCESO As String = "proceso"
        Public Const CONCEPT_TYPE_ENTIDAD As String = "entidad"
        Public Const CONCEPT_TYPE_ROL As String = "rol"

        ' Estados de concepto
        Public Const CONCEPT_STATE_ACTIVE As String = "activo"
        Public Const CONCEPT_STATE_DEPRECATED As String = "deprecated"

        ' ====================================================================
        ' DOMINIOS DE CONOCIMIENTO
        ' ====================================================================
        Public Const DOMAIN_WEBCORP As String = "webcorp"
        Public Const DOMAIN_AYUDAS As String = "ayudas"
        Public Const DOMAIN_FORMACION As String = "formacion"
        Public Const DOMAIN_DATOS As String = "datos"
        Public Const DOMAIN_SHARED As String = "shared"

        ' ====================================================================
        ' COLECCIONES QDRANT
        ' ====================================================================
        Public Const COLLECTION_AYUDAS As String = "rce_ayudas_v1"
        Public Const COLLECTION_FORMACION As String = "rce_formacion_v1"
        Public Const COLLECTION_WEBCORP As String = "rce_webcorp_v1"

        ' ====================================================================
        ' ESTRATEGIAS DE CHUNKING
        ' ====================================================================
        Public Const CHUNK_STRATEGY_FULL_DOCUMENT As String = "full_document"
        Public Const CHUNK_STRATEGY_BY_SECTION As String = "by_section"
        Public Const CHUNK_STRATEGY_BY_SECTION_LEVEL As String = "by_section_level"

        ' Límites de chunking
        Public Const MAX_CHUNK_TOKENS As Integer = 2000
        Public Const MIN_CHUNK_TOKENS As Integer = 100

        ' ====================================================================
        ' TIPOS DE CONTENIDO
        ' ====================================================================
        Public Const CONTENT_TYPE_ARTICLE As String = "article"
        Public Const CONTENT_TYPE_SECTION As String = "section"
        Public Const CONTENT_TYPE_CONCEPT As String = "concept"
        Public Const CONTENT_TYPE_GUIDE As String = "guide"
        Public Const CONTENT_TYPE_PROCESS As String = "process"

        ' ====================================================================
        ' AUDIENCIAS
        ' ====================================================================
        Public Const AUDIENCE_PUBLIC As String = "publico"
        Public Const AUDIENCE_CLIENTE As String = "cliente"
        Public Const AUDIENCE_INTERNO As String = "interno"

        ' ====================================================================
        ' LENGUAJES
        ' ====================================================================
        Public Const LANGUAGE_ES As String = "es"
        Public Const LANGUAGE_EN As String = "en"

        ' ====================================================================
        ' APIS EXTERNAS
        ' ====================================================================
        Public Const API_VOYAGE_ENDPOINT As String = "https://api.voyageai.com/v1/embeddings"
        Public Const API_VOYAGE_MODEL As String = "voyage-3"
        Public Const API_VOYAGE_DIMENSIONS As Integer = 1024

        Public Const API_CLAUDE_ENDPOINT As String = "https://api.anthropic.com/v1/messages"
        Public Const API_CLAUDE_MODEL As String = "claude-sonnet-4-20250514"
        Public Const API_CLAUDE_MAX_TOKENS As Integer = 4096

        ' Timeouts (en segundos)
        Public Const API_TIMEOUT_DEFAULT As Integer = 30
        Public Const API_TIMEOUT_EMBEDDINGS As Integer = 60
        Public Const API_TIMEOUT_LLM As Integer = 120

        ' ====================================================================
        ' BÚSQUEDA Y RETRIEVAL
        ' ====================================================================
        Public Const SEARCH_DEFAULT_LIMIT As Integer = 5
        Public Const SEARCH_MIN_SCORE As Double = 0.5
        Public Const SEARCH_HIGH_SCORE As Double = 0.75

        ' ====================================================================
        ' INTENCIONES DE CONVERSACIÓN
        ' ====================================================================
        Public Const INTENT_RAG_AYUDAS As String = "rag_ayudas"
        Public Const INTENT_RAG_FORMACION As String = "rag_formacion"
        Public Const INTENT_DATOS_OPERATIVOS As String = "datos_operativos"
        Public Const INTENT_AMBIGUA As String = "ambigua"

        ' ====================================================================
        ' ROLES Y PERMISOS
        ' ====================================================================
        Public Const ROLE_ADMIN As String = "Admin"
        Public Const ROLE_USUARIO As String = "Usuario"
        Public Const ROLE_CONSULTA As String = "Consulta"
        Public Const ROLE_SOPORTE As String = "Soporte"

        ' ====================================================================
        ' LOGGING
        ' ====================================================================
        Public Const LOG_LEVEL_INFO As String = "INFO"
        Public Const LOG_LEVEL_WARNING As String = "WARNING"
        Public Const LOG_LEVEL_ERROR As String = "ERROR"
        Public Const LOG_LEVEL_DEBUG As String = "DEBUG"

        Public Const LOG_RETENTION_DAYS As Integer = 30

        ' ====================================================================
        ' LÍMITES DEL SISTEMA
        ' ====================================================================
        Public Const MAX_QUERY_RESULTS As Integer = 1000
        Public Const MAX_CONVERSATION_HISTORY As Integer = 10
        Public Const MAX_BATCH_SIZE As Integer = 100

        ' ====================================================================
        ' MENSAJES DE ERROR
        ' ====================================================================
        Public Const ERROR_CONFIG_NOT_FOUND As String = "Archivo de configuración no encontrado"
        Public Const ERROR_API_KEY_MISSING As String = "API Key no configurada"
        Public Const ERROR_COLLECTION_NOT_FOUND As String = "Colección Qdrant no encontrada"
        Public Const ERROR_INVALID_QUERY As String = "Query no autorizada o inválida"
        Public Const ERROR_PERMISSION_DENIED As String = "Permisos insuficientes"
        Public Const ERROR_TENANT_ISOLATION As String = "Error de aislamiento de tenant"

    End Class

End Namespace
