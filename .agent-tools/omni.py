"""Optional client for a shared OmniRoute server. No Codex configuration writes."""
import http.client
import json
import os
import sys
from urllib.parse import urlsplit


def main():
    url = urlsplit(os.getenv("OMNIROUTE_BASE_URL", "http://127.0.0.1:20128/v1"))
    local = url.hostname in {"127.0.0.1", "::1"}
    if (not url.hostname or url.username is not None or url.query or url.fragment
            or url.path.rstrip("/") != "/v1"
            or not (url.scheme == "https" or (local and url.scheme == "http"))):
        sys.exit("Use HTTPS ou HTTP em loopback, com caminho /v1 e sem credenciais na URL.")
    connection = http.client.HTTPSConnection if url.scheme == "https" else http.client.HTTPConnection
    client = connection(url.hostname, url.port, timeout=30)
    key = os.getenv("OMNIROUTE_API_KEY")
    headers = {"Content-Type": "application/json"}
    args = sys.argv[1:]
    if args == ["health"]:
        method, path, body = "GET", "/api/monitoring/health", None
    elif args in (["models"], ["responses"]):
        if not key:
            sys.exit("Defina OMNIROUTE_API_KEY no ambiente seguro.")
        headers["Authorization"] = "Bearer " + key
        method, path, body = "GET", "/v1/models", None
        if args == ["responses"]:
            data = json.load(sys.stdin)
            if not isinstance(data, dict) or not data.get("model") or "input" not in data:
                sys.exit("Forneça model e input em JSON via stdin.")
            data["stream"] = False
            method, path, body = "POST", "/v1/responses", json.dumps(data)
    else:
        sys.exit("Uso: python3 .agent-tools/omni.py health|models|responses")
    try:
        client.request(method, path, body, headers)
        response = client.getresponse()
        if response.status != 200:
            sys.exit(f"OmniRoute HTTP {response.status}")
        result = json.load(response)
        if not isinstance(result, dict) or result.get("error"):
            sys.exit("Resposta inesperada do OmniRoute.")
        if args == ["models"] and not isinstance(result.get("data"), list):
            sys.exit("Lista de modelos inválida.")
        print("HTTP 200" if args == ["health"] else json.dumps(result, ensure_ascii=False))
    finally:
        client.close()


if __name__ == "__main__":
    try:
        main()
    except (OSError, ValueError, http.client.HTTPException):
        sys.exit("Falha na conexão ou JSON inválido. Confira o servidor e a entrada.")
