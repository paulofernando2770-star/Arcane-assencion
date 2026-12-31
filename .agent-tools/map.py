# /// script
# requires-python = ">=3.12"
# dependencies = ["graphifyy==0.9.139"]
# ///
"""Run from the repository root with uv run --script .agent-tools/map.py."""
import hashlib
import sys
import json
from graphify.watch import _rebuild_code
import subprocess
from collections import Counter
from pathlib import Path

import networkx as nx
from graphify.build import build_from_json
from graphify.extract import extract

root = Path.cwd()
out = Path("graphify-out")
out.mkdir(exist_ok=True)
tracked = subprocess.check_output(["git", "ls-files", "-z"]).decode().split("\0")
files = [Path(f) for f in tracked if f and Path(f).is_file()
         and not Path(f).is_symlink() and not f.startswith((".agents/", ".agent-tools/", "graphify-out/", "baseline/", "entregas/", "dist/", "node_modules/"))]
sources = sorted(p for p in files if p.suffix.lower() in {
    ".js", ".mjs", ".cjs", ".ts", ".tsx", ".jsx", ".cs", ".py", ".go", ".rs", ".java", ".cpp", ".c", ".gd", ".lua"})
target = out / "graph.json"
hashes = {str(p): hashlib.sha256(p.read_bytes()).hexdigest() for p in sources}
previous = json.loads(target.read_text()) if target.exists() else {}
old = previous.get("graph", {}).get("source_sha256", {})
changed = [root / p for p in hashes if hashes[p] != old.get(p)]
if sources and old and old.keys() <= hashes.keys() and "--full" not in sys.argv:
    if changed:
        print(f"Incremental: {len(changed)} arquivo(s) alterado(s)")
        if not _rebuild_code(root, changed_paths=changed, no_cluster=True, force=True):
            raise RuntimeError("Reexecute com --full")
    payload = json.loads(target.read_text())
    graph = nx.node_link_graph(payload, edges="links")
else:
    # Full rebuild after deletions/renames to drop stale references.
    data = extract([root / p for p in sources], root=root, cache_root=root, parallel=False) if sources else {}
    graph = build_from_json(data, directed=True, root=root) if sources else nx.DiGraph()
graph.graph.clear()
graph.graph["source_sha256"] = hashes
if sources and not graph:
    raise RuntimeError("Graphify returned no nodes")
counts = Counter(d.get("source_file") for _, d in graph.nodes(data=True))
paths = sources or sorted(p for p in files if p.suffix in {".md", ".json"})
if not sources:
    # Inventory only. No invented semantic relationships.
    for p in paths:
        for part in [p, *p.parents]:
            graph.add_node(str(part), label=part.name or ".", source_file=str(part), file_type="document")
            if part != Path("."):
                graph.add_edge(str(part.parent), str(part), relation="contains", confidence="EXTRACTED")
payload = nx.node_link_data(graph, edges="links")
payload["nodes"].sort(key=lambda n: n["id"])
payload["links"].sort(key=lambda e: (e["source"], e["target"]))
summary = "Graphify AST" if sources else "Inventário documental (sem código de aplicação)"
lines = [f"# {summary}", "", f"{len(graph)} nós, {graph.number_of_edges()} relações.", ""]
lines += [f"- `{p}`" + (f" (nós: {counts[str(p)]})" if sources else "") for p in paths]
for name, content in [("graph.json", json.dumps(payload, ensure_ascii=False, sort_keys=True, indent=1)),
                      ("INDEX.md", "\n".join(lines))]:
    tmp = out / (name + ".tmp")
    tmp.write_text(content + "\n", encoding="utf-8")
    tmp.replace(out / name)
print(lines[2])
