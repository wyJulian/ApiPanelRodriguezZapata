import json
import re
import shutil
import subprocess
import sys
from pathlib import Path

BACK = Path(__file__).resolve().parents[1]
FRONT = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(r"C:\Users\matia\ReposVSCode\PanelRodriguezZapataFront")
OUT = BACK / "graphify-out" / "merged-graph.json"
BACK_REPO = BACK.name
FRONT_REPO = FRONT.name


def norm(path):
    return str(path or "").replace("\\", "/")


def main():
    graphify = shutil.which("graphify")
    if not graphify:
        sys.exit("graphify is not on PATH")
    subprocess.run(
        [graphify, "merge-graphs", str(BACK / "graphify-out" / "graph.json"), str(FRONT / "graphify-out" / "graph.json"), "--out", str(OUT)],
        check=True,
    )

    graph = json.loads(OUT.read_text(encoding="utf-8"))
    key = "links" if "links" in graph else "edges"
    nodes = graph["nodes"]

    def find(repo, label, suffix):
        return [n["id"] for n in nodes if n.get("repo") == repo and n.get("label") == label and norm(n.get("source_file")).endswith(suffix)]

    added = []
    missing = []

    def link(sources, targets, context, source_file):
        for s in sources:
            for t in targets:
                added.append({
                    "source": s,
                    "target": t,
                    "relation": "references",
                    "confidence": "INFERRED",
                    "confidence_score": 0.95,
                    "context": context,
                    "source_file": source_file,
                    "weight": 1.0,
                    "_origin": "project_bridge",
                })

    for file in sorted((FRONT / "src" / "app" / "services").glob("*.api.ts")):
        text = file.read_text(encoding="utf-8")
        rel = norm(file.relative_to(FRONT))
        pairs = re.findall(r"class (\w+) extends CrudApi<[^{]*\{\s*protected readonly resource = '(\w+)'", text)
        for cls, url in re.findall(r"class (\w+) \{[^}]*?inject\(API_URL\) \+ '/(\w+)'", text, re.S):
            pairs.append((cls, url))
        for cls, resource in pairs:
            controllers = [n["id"] for n in nodes if n.get("repo") == BACK_REPO and str(n.get("label", "")).lower() == resource.lower() + "controller" and "/Controllers/" in norm(n.get("source_file"))]
            services = find(FRONT_REPO, cls, rel)
            if controllers and services:
                link(services, controllers, "http_api", rel)
            else:
                missing.append(f"{cls} -> {resource}Controller")

    tables = [n for n in nodes if n.get("repo") == BACK_REPO and norm(n.get("source_file")).endswith(".sql") and re.fullmatch(r"\w+\.\w+", str(n.get("label", ""))) and not str(n.get("label", "")).endswith(".sql")]
    for table in tables:
        name = table["label"].split(".")[1]
        entities = find(BACK_REPO, name, f"/{name}.cs")
        configs = find(BACK_REPO, name + "Configuration", f"/{name}Configuration.cs")
        if entities or configs:
            link(entities + configs, [table["id"]], "table_mapping", norm(table.get("source_file")))
        else:
            missing.append(f"table {table['label']} -> entity {name}")

    program = BACK / "ApiPanelRodriguezZapata" / "Program.cs"
    text = program.read_text(encoding="utf-8")
    prog_file = norm(program.relative_to(BACK))
    root_id = f"{BACK_REPO}::program_composition_root"
    new_nodes = [{"id": root_id, "label": "Program.cs (composition root)", "file_type": "code", "source_file": prog_file, "repo": BACK_REPO}]

    def concept(name, label, rationale=None):
        node_id = f"{BACK_REPO}::program_{re.sub(r'[^a-z0-9]+', '_', name.lower()).strip('_')}"
        new_nodes.append({"id": node_id, "label": label, "file_type": "concept", "source_file": prog_file, "repo": BACK_REPO, "rationale": rationale})
        return node_id

    def edge(source, target, relation, context):
        added.append({
            "source": source,
            "target": target,
            "relation": relation,
            "confidence": "EXTRACTED",
            "confidence_score": 1.0,
            "context": context,
            "source_file": prog_file,
            "weight": 1.0,
            "_origin": "project_bridge",
        })

    di = {name for pair in re.findall(r"AddScoped<(\w+), (\w+)>", text) for name in pair}
    for name in sorted(set(re.findall(r"\b([A-Z]\w+)\b", text))):
        for target in find(BACK_REPO, name, f"/{name}.cs"):
            edge(root_id, target, "references", "di_registration" if name in di else "composition")

    previous = root_id
    for step in re.findall(r"^app\.(\w+)\(", text, re.M):
        if step == "Use":
            node = concept("pipeline_unique_violation", "Pipeline: unique-index violation returns 400", "Catches SQL errors 2601/2627 and answers 400 instead of 500." if "SqlException" in text else None)
        else:
            node = concept(f"pipeline_{step}", f"Pipeline: {step}")
        edge(previous, node, "conceptually_related_to", "pipeline_order")
        previous = node

    for section in sorted(set(re.findall(r'GetSection\("([\w:]+)"\)', text)) | set(re.findall(r'GetConnectionString\("(\w+)"\)', text))):
        edge(root_id, concept(f"config_{section}", f"Config: {section}"), "references", "configuration")

    for policy in re.findall(r'AddPolicy\("(\w+)"', text):
        edge(root_id, concept(f"ratelimit_{policy}", f"Rate limit policy: {policy}"), "references", "rate_limiting")

    mechanisms = {
        "AddJwtBearer": ("auth_jwt", "Auth: JWT bearer (token version check, 401 with code)"),
        "AddCors": ("cors", "CORS default policy from Cors:Origins"),
        "AddSwaggerGen": ("swagger", "Swagger with Bearer security"),
        "AddValidatorsFromAssembly": ("fluentvalidation", "FluentValidation validators from Application"),
        "AddMediatR": ("mediatr", "MediatR handlers from Application"),
    }
    for marker, (name, label) in mechanisms.items():
        if marker in text:
            edge(root_id, concept(name, label), "references", "composition")

    for flag, runner in re.findall(r'args\[0\] == "(--[\w-]+)"\)\s*\{\s*await (\w+)\.RunAsync', text, re.S):
        mode = concept(f"cli_{flag}", f"CLI mode: {flag}")
        edge(root_id, mode, "references", "cli_mode")
        for target in find(BACK_REPO, runner, f"/{runner}.cs"):
            edge(mode, target, "references", "cli_mode")

    nodes.extend(new_nodes)
    graph[key].extend(added)
    OUT.write_text(json.dumps(graph, ensure_ascii=False), encoding="utf-8")

    by_context = {}
    for edge in added:
        by_context[edge["context"]] = by_context.get(edge["context"], 0) + 1
    print(f"Project graph: {len(nodes)} nodes, {len(graph[key])} edges -> {OUT}")
    print(f"Bridge edges added: {by_context}")
    if missing:
        print("Not linked:")
        for item in missing:
            print("  " + item)
    assert by_context.get("http_api", 0) > 0, "no front-to-back links were created"


if __name__ == "__main__":
    main()
