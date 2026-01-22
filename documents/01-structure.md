# ESTRUCTURA DE APLICACIONES - ASIGH.Assistant
# Version: 220126-130000

## PROPOSITO

Organizacion fisica de las aplicaciones de ingesta y asistentes conversacionales.

---

## 1. ASIGH.Ingesta.WebCorp

Aplicacion consola para ingesta del RCE webcorp.

```
ASIGH.Ingesta.WebCorp/
|
+-- Program.vb
+-- Config/
|   +-- ConfigManager.vb
|   +-- ingesta.config.json
+-- RCE/
|   +-- MarkdownExtractor.vb
|   +-- DocumentStructure.vb
+-- Chunking/
|   +-- ChunkGenerator.vb
|   +-- DocumentChunk.vb
+-- ExternalServices/
|   +-- VoyageClient.vb
|   +-- QdrantClient.vb
+-- Engine/
|   +-- IngestionEngine.vb
+-- Logging/
|   +-- Logger.vb
```

**Estado:** [EN DESARROLLO]

---

## 2. ASIGH.Assistant.WebCorp

Asistente conversacional para web corporativa.

```
(Estructura pendiente de definir en Fase 3)
```

**Estado:** [PENDIENTE]

---

## 3. ASIGH.Ingesta.Docs

Aplicacion consola para ingesta de ayudas y formacion.

```
(Estructura pendiente de definir en Fase 4)
```

**Estado:** [PENDIENTE]

---

## 4. ASIGH.Assistant.ASIGH

Asistente conversacional para clientes autenticados.

```
(Estructura pendiente de definir en Fase 6)
```

**Estado:** [PENDIENTE]

---

## CAMBIOS

**220126-130000:** Documento inicial con estructura de ASIGH.Ingesta.WebCorp

---

Fin del documento.
