# CONTRATO DE TRABAJO - ASIGH.Ingesta.WebCorp
# Version: 220126-120000

## PROPOSITO

Contexto y reglas de trabajo para Claude en el desarrollo de ASIGH.Ingesta.WebCorp.

---

## 1. REFERENCIAS A DOCUMENTOS

### Nomenclatura obligatoria
- **"contrato"** -> `00-contract-ingesta-webcorp.md` (este documento)
- **"manifiesto"** -> `00-manifest.md` (estado del proyecto, fases, roadmap)
- **"deployment-model"** -> `03-deployment-model.md` (arquitectura RAG, colecciones, flujos)

---

## 2. FASE ACTUAL

**Fase:** Desarrollo de ASIGH.Ingesta.WebCorp  
**Objetivo:** Aplicacion consola VB.NET que procesa RCE (Markdown) y genera embeddings en Qdrant  
**Coleccion destino:** `rce-webcorp-v1` (creada, vacia)

---

## 3. DECISIONES ARQUITECTONICAS DEL PROYECTO

- Aplicaciones autosuficientes (sin DLL compartida)
- Codigo duplicado aceptable para simplificar depuracion
- Colecciones Qdrant separadas por producto (ayudas-tpv, ayudas-web, ayudas-apps)
- Ingesta webcorp simple (RCE ya estructurado) vs ingesta docs compleja (futura)

---

## 4. RESPONSABILIDADES

### Usuario (Eduardo)
- Decisiones arquitectonicas finales
- Proporcionar corpus y API keys
- Validar y commit a Git

### Claude
- Codigo VB.NET completo y funcional
- Documentar decisiones
- Responder dudas tecnicas

---

## 5. METODOLOGIA DE TRABAJO

### Comunicacion
- Respuestas concisas, directo al grano
- Codigo completo (no pseudocodigo)
- Incluir imports y manejo de errores

### Flujo estandar
1. Usuario describe tarea
2. Claude propone solucion
3. Usuario revisa/aprueba
4. Claude genera archivos
5. Usuario integra en Git

### Gestion de cambios
- Notificar que cambia y por que
- Mantener compatibilidad cuando sea posible

---

## 6. SISTEMA DE VERSIONADO

| Tipo | Formato | Ejemplo |
|------|---------|---------|
| Documentos/RCE | DDMMYY-HHMMSS | 220126-120000 |
| Aplicaciones | MAJOR.MINOR.PATCH | 1.0.0 |
| Colecciones Qdrant | rce-[dominio]-v[N] | rce-webcorp-v1 |

---

## 7. REGLAS CRITICAS

### Regla 1: ASCII puro en documentos de descarga
- Solo caracteres ASCII (0-127)
- Sin emojis ni Unicode decorativo
- Reemplazos: [OK], [PENDIENTE], [EN PROGRESO], ->

### Regla 2: Correccion UTF-8 del KB
- Documentos en /mnt/project/*.md pueden tener doble codificacion
- Aplicar utf8_kb_corrector.py antes de usar contenido del KB

### Regla 3: Convenciones VB.NET
- Clases/Metodos: PascalCase
- Variables locales: camelCase
- Variables privadas: _camelCase
- Constantes: UPPER_CASE

### Regla 4: Manejo de errores obligatorio
- Try-Catch en todas las funciones con I/O
- Loguear errores antes de re-lanzar
- Nunca ocultar errores con Catch vacio

### Regla 5: Async para I/O
- Usar Async/Await para llamadas HTTP y archivo
- Nunca usar .Result (bloquea thread)

### Regla 6: Seguridad
- API keys desde ConfigManager (nunca hardcoded)
- Config con keys reales en .gitignore

---

## 8. FASE DE TRABAJO ACTUAL

**Tarea:** [PENDIENTE DEFINIR]

**Estado:** [PENDIENTE]

**Notas:**
- (vacio)

---

## 9. CAMBIOS

**220126-120000:** Contrato reducido a informacion esencial  
**220126-110000:** Version extendida con ejemplos (obsoleta)  
**220126-100000:** Version inicial

---

Fin del contrato.
