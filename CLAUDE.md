## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

Rules:
- When graphify-out/graph.json exists, run `graphify query "<question>"` before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. Read raw files only for lines the graph or an earlier read already located. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.

## Grafos del proyecto (back, front y base de datos)

- **Grafo completo** (back + front + base de datos, con relaciones entre capas): `C:\Users\matia\source\repos\ApiPanelRodriguezZapata\graphify-out\merged-graph.json`. Úsalo para cualquier pregunta que cruce capas o cuando no sepas en qué carpeta está algo: `graphify query "<pregunta>" --graph <esa ruta>`; igual con `path` y `explain`.
- **Grafo del back** (API, `Database/*.sql` y documentos): `graphify-out/graph.json` de esta carpeta; es el que usa `graphify query` sin `--graph`.
- **Grafo del front** (Angular): `C:\Users\matia\ReposVSCode\PanelRodriguezZapataFront\graphify-out\graph.json`; consúltalo con `--graph` y esa ruta.
- **Relaciones que solo existen en el grafo completo**, por el atributo `context` de la arista: `http_api` (servicio Angular → controller), `table_mapping` (entidad y configuración EF → tabla SQL) y `di_registration`, `composition`, `pipeline_order`, `configuration`, `rate_limiting`, `cli_mode` (el cableado de `Program.cs`, que el análisis estructural no ve). Las agrega `tools/project-graph.py`.
- **Decisiones, reglas y plan**: están como nodos del grafo a partir de `docs/PENDIENTES.md`, `docs/ANALISIS_FUNCIONALIDADES.md` y `.ai-style-rules.md`. Para el detalle completo, lee esos archivos.
- **Mantenerlo al día** después de cambiar código (sin costo de modelo), en este orden:
  1. `graphify update .` en esta carpeta.
  2. `graphify update .` en la carpeta del front.
  3. `& (Get-Content graphify-out\.graphify_python) tools\project-graph.py` en esta carpeta, que regenera el grafo completo.
  Si cambian documentos (`.md`, o las plantillas `.html` del front), corre `/graphify . --update` en la carpeta correspondiente y después el paso 3.
