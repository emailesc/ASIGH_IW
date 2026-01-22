# MODELO DE DESPLIEGUE - ASIGH.Assistant
# Version: 220126-130000

## PROPOSITO

Arquitectura tecnica completa del sistema RAG: stack, chunking, payloads, flujos y seguridad.

---

## 1. STACK TECNOLOGICO

### Embeddings
- Proveedor: Voyage AI
- Modelo: voyage-3
- Dimensiones: 1024
- Endpoint: https://api.voyageai.com/v1/embeddings

### Vector Database
- Producto: Qdrant
- Desarrollo: Qdrant Cloud
- Produccion: Docker self-hosted (Windows Server 2022)

### LLM
- Proveedor: Anthropic
- Modelo: claude-sonnet-4-20250514
- Uso: Respuestas conversacionales (no en ingesta)

### Desarrollo
- Lenguaje: VB.NET
- Framework: .NET Framework 4.7.2+
- HTTP: System.Net.Http
- JSON: Newtonsoft.Json

---

## 2. COLECCIONES QDRANT

### Configuracion comun

```json
{
  "vectors": {
    "size": 1024,
    "distance": "Cosine"
  }
}
```

### Colecciones planificadas

| Coleccion | Dominio | Volumen estimado |
|-----------|---------|------------------|
| rce-webcorp-v1 | webcorp | ~500 docs |
| rce-ayudas-tpv-v1 | ayudas | ~200 docs |
| rce-ayudas-web-v1 | ayudas | ~200 docs |
| rce-ayudas-apps-v1 | ayudas | ~100 docs |
| rce-formacion-v1 | formacion | ~1000 docs |

---

## 3. ESTRATEGIA DE CHUNKING

### WebCorp (RCE)
- 1 chunk = 1 articulo completo
- Metadata ya extraida en RCE
- Sin procesamiento adicional

### Ayudas/Formacion (futuro)
- Chunking por seccion para documentos largos (>3000 tokens)
- Articulo completo para documentos cortos
- Requiere extraccion de conceptos

---

## 4. PAYLOAD DE CHUNKS

```json
{
  "id": "source-id",
  "text": "contenido del chunk",
  "metadata": {
    "source_file": "archivo.md",
    "source_id": "ID-documento",
    "rce_version": "DDMMYY-HHMMSS",
    "content_type": "article|section|concept",
    "title": "titulo",
    "domain": "webcorp|ayudas|formacion",
    "product": "tpv|web|apps|null",
    "concepts": ["concepto1", "concepto2"],
    "topics": ["tema1", "tema2"],
    "audience": "publico|cliente|interno",
    "date_published": "YYYY-MM-DD",
    "language": "es"
  }
}
```

**Campos obligatorios:** id, text, source_file, content_type, domain

---

## 5. FLUJO DE INGESTA

### Ingesta WebCorp (simple)

```
RCE WebCorp (MD)
    |
    v
MarkdownExtractor (lee estructura)
    |
    v
ChunkGenerator (1 chunk = 1 articulo)
    |
    v
VoyageClient (embedding 1024d)
    |
    v
QdrantClient (upsert)
    |
    v
rce-webcorp-v1
```

### Ingesta Ayudas/Formacion (compleja, futura)

```
Documentos (ASPX, Word, PDF)
    |
    v
Extractores especializados
    |
    v
Pipeline extraccion conceptos
    |
    v
ChunkGenerator (por seccion si largo)
    |
    v
VoyageClient (embedding 1024d)
    |
    v
QdrantClient (upsert)
    |
    v
Coleccion correspondiente
```

---

## 6. FLUJO DE CONSULTA RAG

```
Usuario -> Pregunta
    |
    v
IntentClassifier
    |
    +-> Si RAG:
    |       VoyageClient (embedding pregunta)
    |           |
    |           v
    |       QdrantClient.Search (Top 5)
    |           |
    |           v
    |       ClaudeClient (respuesta con contexto)
    |
    +-> Si Datos:
            DataQueryHandler
                |
                v
            SafeQueryExecutor (SQL Server)
                |
                v
            ClaudeClient (respuesta formateada)
```

---

## 7. CAPA DE DATOS (dominio datos)

### Seguridad obligatoria
- Queries whitelist (solo pre-aprobadas)
- Tenant isolation (toda query incluye ClienteId)
- Validacion de permisos antes de ejecutar
- Audit log de queries ejecutadas

### Flujo

```
Pregunta sobre datos
    |
    v
IntentClassifier -> tipo "datos"
    |
    v
QueryCatalog (identifica query por key)
    |
    v
SafeQueryExecutor
    +-- Valida permisos
    +-- Aplica ClienteId
    +-- Ejecuta query whitelist
    |
    v
SQL Server -> Resultados
    |
    v
ClaudeClient -> Respuesta natural
```

---

## 8. SEGURIDAD POR CAPAS

### Capa 1: Separacion fisica de colecciones
- Asistente WebCorp solo accede a rce-webcorp-v1
- Asistente ASIGH accede a ayudas + formacion + datos

### Capa 2: Filtros en Qdrant
- domain, product, audience
- Aplicados en cada busqueda

### Capa 3: Permisos de aplicacion
- Usuario autenticado
- Roles y planes contratados

### Capa 4: Capa de datos
- Queries whitelist
- Tenant isolation
- Rate limiting

---

## 9. ENTORNOS

### Desarrollo
- Qdrant: Qdrant Cloud (free tier)
- APIs: Cuentas desarrollo

### Produccion (futuro)
- Qdrant: Docker self-hosted
- Servidor: Windows Server 2022

### Migracion Cloud -> Docker
1. Crear snapshots de colecciones
2. Descargar snapshots
3. Restaurar en Qdrant local
4. Actualizar endpoints en config

---

## 10. DIAGRAMAS

### Arquitectura general

```mermaid
graph TB
    subgraph "APLICACIONES"
        IW[ASIGH.Ingesta.WebCorp]
        ID[ASIGH.Ingesta.Docs]
        AW[ASIGH.Assistant.WebCorp]
        AA[ASIGH.Assistant.ASIGH]
    end
    
    subgraph "SERVICIOS EXTERNOS"
        VOYAGE[Voyage AI]
        QDRANT[Qdrant]
        CLAUDE[Claude API]
        SQL[SQL Server]
    end
    
    IW -->|embeddings| VOYAGE
    IW -->|upsert| QDRANT
    ID -->|embeddings| VOYAGE
    ID -->|upsert| QDRANT
    
    AW -->|search| QDRANT
    AW -->|respuesta| CLAUDE
    
    AA -->|search| QDRANT
    AA -->|respuesta| CLAUDE
    AA -->|queries| SQL
```

### Flujo de ingesta

```mermaid
sequenceDiagram
    participant User as Usuario
    participant App as Ingesta
    participant Voyage as Voyage AI
    participant Qdrant as Qdrant

    User->>App: Ejecutar ingesta
    App->>App: Leer documentos
    App->>App: Generar chunks
    App->>Voyage: POST /embeddings
    Voyage-->>App: vectors[1024]
    App->>Qdrant: PUT /points
    Qdrant-->>App: OK
    App->>User: Log completado
```

### Flujo de consulta

```mermaid
sequenceDiagram
    participant User as Usuario
    participant App as Asistente
    participant Voyage as Voyage AI
    participant Qdrant as Qdrant
    participant Claude as Claude API

    User->>App: Pregunta
    App->>Voyage: POST /embeddings (pregunta)
    Voyage-->>App: vector[1024]
    App->>Qdrant: POST /search
    Qdrant-->>App: Top 5 chunks
    App->>Claude: POST /messages (contexto + pregunta)
    Claude-->>App: Respuesta
    App->>User: Respuesta
```

---

## 11. CAMBIOS

**220126-130000:** Reorganizado como documento tecnico de referencia, añadidos diagramas Mermaid

---

Fin del documento.
