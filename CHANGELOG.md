# CHANGELOG - ASIGH.Assistant

## [1.0.0] - 2026-01-12

### Estructura Inicial Creada

#### Carpetas
- ✅ `/RCE/` - Repositorio de Conocimiento Estructurado
  - Core, DocumentProcessing, Chunking, Configuration
- ✅ `/RAG/` - Sistema RAG
  - Ingestion, Retrieval, ExternalServices
- ✅ `/DataAccess/` - Acceso a datos operativos
  - QueryCatalog, Executors, Catalogs (JSONs)
- ✅ `/Conversation/` - Lógica conversacional
- ✅ `/UI/` - Interfaz de usuario (placeholder)
- ✅ `/Admin/` - Herramientas admin (placeholder)
- ✅ `/Logs/` - Sistema de logs
- ✅ `/Data/` - Datos estáticos (placeholder)
- ✅ `/Scripts/` - Scripts Python auxiliares

#### Archivos de Configuración
- ✅ `AssistantConstants.vb` - Constantes del sistema
- ✅ `assistant.config.json` - Configuración centralizada

#### Archivos Stub VB.NET (29 archivos)
**RCE.Core:**
- RCEValidator.vb
- ConceptsCatalog.vb

**RCE.DocumentProcessing:**
- IDocumentExtractor.vb
- DocumentStructure.vb
- AspxExtractor.vb
- WordExtractor.vb

**RCE.Chunking:**
- ChunkGenerator.vb

**RCE.Configuration:**
- ConfigManager.vb
- Logger.vb

**RAG.Ingestion:**
- AspxIngestionEngine.vb
- WordIngestionEngine.vb

**RAG.Retrieval:**
- VectorSearchEngine.vb
- ContextBuilder.vb

**RAG.ExternalServices:**
- VoyageClient.vb
- QdrantClient.vb
- ClaudeClient.vb

**DataAccess.QueryCatalog:**
- QueryCatalogManager.vb

**DataAccess.Executors:**
- SafeQueryExecutor.vb
- PermissionValidator.vb

**Conversation:**
- IntentClassifier.vb
- ConversationManager.vb
- RAGHandler.vb
- DataQueryHandler.vb
- ResponseFormatter.vb

#### Catálogos de Queries (5 JSONs)
- ✅ ventas_queries.json (7 queries de ejemplo)
- ✅ compras_queries.json
- ✅ rrhh_queries.json
- ✅ inventario_queries.json
- ✅ finanzas_queries.json

#### Scripts Python
- ✅ extract_word.py - Extractor de documentos Word
- ✅ test_voyage_api.py - Script de prueba Voyage AI
- ✅ requirements.txt - Dependencias Python

#### Documentación
- ✅ README.md - Documentación completa del proyecto
- ✅ CHANGELOG.md - Este archivo

### Próximos Pasos

#### Fase 1: Implementación Core
- [ ] Implementar RCEValidator completo
- [ ] Implementar ConceptsCatalog con carga JSON
- [ ] Implementar ConfigManager con deserialización
- [ ] Implementar Logger con escritura a archivos

#### Fase 2A: Ingesta ASPX
- [ ] Implementar AspxExtractor
- [ ] Implementar AspxIngestionEngine
- [ ] Integrar VoyageClient
- [ ] Integrar QdrantClient
- [ ] Probar ingesta end-to-end

#### Fase 2B: Ingesta Word
- [ ] Implementar WordExtractor
- [ ] Implementar WordIngestionEngine
- [ ] Probar extract_word.py
- [ ] Probar ingesta end-to-end

#### Fase 3: Data Access + Conversation
- [ ] Implementar SafeQueryExecutor
- [ ] Implementar QueryCatalogManager
- [ ] Implementar IntentClassifier
- [ ] Implementar ConversationManager
- [ ] Crear interfaz de usuario básica

### Notas Técnicas

#### Dependencias Requeridas
**NuGet (.NET):**
- Newtonsoft.Json
- System.Net.Http

**Python:**
- python-docx >= 0.8.11
- requests >= 2.31.0

#### APIs Externas Requeridas
- Voyage AI (embeddings)
- Qdrant Cloud (vector database)
- Claude API (LLM)

#### Configuración Inicial
1. Copiar estructura a proyecto ASIGH.WEB
2. Configurar API keys en `assistant.config.json`
3. Agregar archivos .vb al proyecto en Visual Studio
4. Instalar dependencias NuGet
5. Configurar namespaces

---

**Mantenido por:** Advanced Business Consulting Systems SL  
**Proyecto:** ASIGH.WEB  
**Versión:** 1.0.0
