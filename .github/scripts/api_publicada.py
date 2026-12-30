"""Sobe a API publicada, faz um cálculo e a encerra.

Os testes usam um servidor em memória; só aqui passam o publish, o Kestrel e o caminho do banco publicado.
Uso: python3 .github/scripts/api_publicada.py <pasta-do-publish>
"""
import json
import pathlib
import socket
import subprocess
import sys
import tempfile
import time
import urllib.error
import urllib.request

SEGUNDOS_PARA_SUBIR = 60
NAO_ASSISTIDO = "/api/calculadora/observabilidade/simples-nacional/nao-assistido"
NOTA_FISCAL = {
    "id": "ci-1", "versao": "3.0.0", "data": "2027-03-15", "tpDoc": "55", "CRT": "1",
    "aliquotasEfetivas": {"fatorR": True, "impedimentoSublimite": False,
                          "anexoI": {"pCBSSN": "1.1612", "pIBSSN": "0.0129"}},
    "itens": [{"numero": 1, "cAtivSN": "01", "cClassTrib": "000001", "baseCalculo": "1000.00",
               "valorImpostoSeletivo": "0.00"}],
}


def problemas_do_calculo(resposta: dict) -> list[str]:
    """Itens não calculados; o erro de item vem com HTTP 200. Exemplo: problemas_do_calculo({"objetos": []})."""
    itens = resposta.get("objetos") or []
    if not itens:
        return [f"Resposta sem itens; esperado 1 em 'objetos': {json.dumps(resposta, ensure_ascii=False)}"]
    return [f"Item não calculado; esperado CALCULADO sem erros: {json.dumps(item, ensure_ascii=False)}"
            for item in itens if item.get("estadoItem") != "CALCULADO" or item.get("erros")]


def chamar(url: str, corpo: dict | None = None) -> dict:
    """GET, ou POST quando há corpo. Exemplo: chamar("http://127.0.0.1:5000/api/versao")."""
    dados = json.dumps(corpo).encode() if corpo else None
    pedido = urllib.request.Request(url, dados, {"Content-Type": "application/json"})
    with urllib.request.urlopen(pedido, timeout=10) as resposta:
        return json.load(resposta)


def esperar_subir(servidor: subprocess.Popen, base: str) -> dict:
    """Devolve a versão assim que a API responde. Exemplo: esperar_subir(servidor, "http://127.0.0.1:5000")."""
    limite = time.monotonic() + SEGUNDOS_PARA_SUBIR
    while time.monotonic() < limite:
        if servidor.poll() is not None:
            raise RuntimeError(f"A API encerrou com código {servidor.returncode}; esperado continuar no ar.")
        try:
            return chamar(base + "/api/versao")
        except urllib.error.HTTPError:
            raise
        except OSError:
            time.sleep(0.5)
    raise RuntimeError(f"A API não respondeu em {SEGUNDOS_PARA_SUBIR} s; esperado 200 em {base}/api/versao.")


def porta_livre() -> int:
    """Porta livre em loopback. Exemplo: f"http://127.0.0.1:{porta_livre()}"."""
    with socket.socket() as reserva:
        reserva.bind(("127.0.0.1", 0))
        return reserva.getsockname()[1]


def verificar(servidor: subprocess.Popen, base: str) -> list[str]:
    """Problemas encontrados na API no ar. Exemplo: verificar(servidor, "http://127.0.0.1:5000")."""
    try:
        print("Versão:", json.dumps(esperar_subir(servidor, base), ensure_ascii=False))
        resposta = chamar(base + NAO_ASSISTIDO, NOTA_FISCAL)
        print("Cálculo:", json.dumps(resposta.get("total"), ensure_ascii=False))
        return problemas_do_calculo(resposta)
    except urllib.error.HTTPError as erro:
        return [f"HTTP {erro.code} em {erro.url}; esperado 200: {erro.read().decode(errors='replace')}"]
    except (RuntimeError, OSError, ValueError) as erro:
        return [str(erro)]


def main() -> int:
    pasta, base = pathlib.Path(sys.argv[1]), f"http://127.0.0.1:{porta_livre()}"
    with tempfile.TemporaryFile() as log:
        # o caminho do banco é relativo: a API só o acha de dentro da pasta publicada
        servidor = subprocess.Popen(["dotnet", "CalculadoraRtc.Api.dll", "--urls", base],
                                    cwd=pasta, stdout=log, stderr=log)
        try:
            problemas = verificar(servidor, base)
        finally:
            servidor.kill()
            servidor.wait()
        if problemas:
            log.seek(0)
            print(*problemas, "--- log da API", log.read().decode(errors="replace"), sep="\n")
    return 1 if problemas else 0


if __name__ == "__main__":
    sys.exit(main())
