# MANIFIESTO - ASIGH.Assistant
# Version: 220126-130000

## QUE ES ESTE PROYECTO

Sistema de asistentes conversacionales con RAG y acceso a datos para la suite ASIGH (software de gestion para hosteleria de Abc.Systems).

### Componentes del sistema

| Componente | Descripcion | Estado |
|------------|-------------|--------|
| ASIGH.Ingesta.WebCorp | Ingesta RCE webcorp -> Qdrant | [EN DESARROLLO] |
| ASIGH.Assistant.WebCorp | Chat publico en web corporativa | [PENDIENTE] |
| ASIGH.Ingesta.Docs | Ingesta ayudas/formacion -> Qdrant | [PENDIENTE] |
| ASIGH.Assistant.ASIGH | Chat para clientes autenticados | [PENDIENTE] |

---

## DOMINIOS DE CONOCIMIENTO

| Dominio | Contenido | Fuente | Coleccion Qdrant |
|---------|-----------|--------|------------------|
| webcorp | Web corporativa, blog, productos | RCE (MD estructurado) | rce-webcorp-v1 |
| ayudas-tpv | Ayuda ASIGH.TPV | ASPX/HTML | rce-ayudas-tpv-v1 |
| ayudas-web | Ayuda ASIGH.WEB | ASPX/HTML | rce-ayudas-web-v1 |
| ayudas-apps | Ayuda ASIGH.APPS | ASPX/HTML | rce-ayudas-apps-v1 |
| formacion | Guias, manuales, cursos | Word/PDF | rce-formacion-v1 |
| datos | KPIs, metricas | SQL Server (directo) | No aplica |

---

## FASE ACTUAL

**Fase 2:** Desarrollo de ASIGH.Ingesta.WebCorp  
**Inicio:** 2026-01-22  
**Objetivo:** Aplicacion consola que procesa RCE y puebla rce-webcorp-v1

---

## ROADMAP DE FASES

| Fase | Descripcion | Estado |
|------|-------------|--------|
| 1 | Infraestructura (APIs, Qdrant, Git) | [COMPLETADO] |
| 2 | Ingesta WebCorp | [EN DESARROLLO] |
| 3 | Asistente Conversacional WebCorp | [PENDIENTE] |
| 4 | Ingesta Ayudas y Formacion | [PENDIENTE] |
| 5 | Capa Acceso Datos SQL | [PENDIENTE] |
| 6 | Asistente Conversacional ASIGH | [PENDIENTE] |
| 7 | Produccion (Docker, monitoreo) | [PENDIENTE] |

---

## DECISIONES TECNICAS TOMADAS

### Arquitectura
- Aplicaciones autosuficientes (sin DLL compartida)
- Codigo duplicado aceptable para simplificar depuracion
- Futura extraccion a biblioteca comun si es necesario

### Colecciones Qdrant
- Separadas por producto en ayudas (tpv, web, apps)
- Cada programa consulta solo su coleccion
- Nomenclatura: rce-[dominio]-v[N]

### Ingesta
- WebCorp: Simple (RCE ya tiene metadata extraida)
- Ayudas/Formacion: Compleja (requiere extraccion de conceptos)
- Dos aplicaciones de ingesta separadas

### Stack
- Lenguaje: VB.NET (.NET Framework 4.7.2+)
- Embeddings: Voyage AI (voyage-3, 1024d)
- Vector DB: Qdrant Cloud (dev) -> Docker (prod)
- LLM: Claude API (sonnet-4)

---

## ESTADO DE COLECCIONES QDRANT

| Coleccion | Estado | Puntos |
|-----------|--------|--------|
| rce-webcorp-v1 | Creada | 0 (vacia) |
| rce-ayudas-tpv-v1 | No creada | - |
| rce-ayudas-web-v1 | No creada | - |
| rce-ayudas-apps-v1 | No creada | - |
| rce-formacion-v1 | No creada | - |

---

## APIS CONFIGURADAS

| API | Modelo | Estado |
|-----|--------|--------|
| Voyage AI | voyage-3 (1024d) | [OK] |
| Qdrant Cloud | - | [OK] |
| Claude API | sonnet-4 | [OK] |

---

## DOCUMENTOS DEL PROYECTO

| Archivo | Proposito |
|---------|-----------|
| 00-manifest.md | Este documento - indice maestro |
| 00-contract-ingesta-webcorp.md | Reglas de trabajo fase actual |
| 01-structure.md | Estructura fisica de aplicaciones |
| 02-inventory.md | Listado de archivos (pendiente) |
| 03-deployment-model.md | Arquitectura tecnica RAG |

---

## CAMBIOS

**220126-130000:** Reorganizado como indice maestro del proyecto

---

Fin del manifiesto.
