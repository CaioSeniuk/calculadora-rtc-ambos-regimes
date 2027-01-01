"""Falha se a cobertura de linhas ficar abaixo do mínimo.

Uso: python3 .github/scripts/cobertura_minima.py <pasta-dos-resultados> 80
"""
import os
import pathlib
import sys
import xml.etree.ElementTree as ET
from typing import NamedTuple


class Cobertura(NamedTuple):
    linhas_cobertas: int
    linhas: int
    desvios_cobertos: int
    desvios: int

    def atinge(self, minimo: int) -> bool:
        """Compara inteiros, para 79,999% não passar por arredondamento. Exemplo: cobertura.atinge(80)."""
        return self.linhas_cobertas * 100 >= minimo * self.linhas

    def resumo(self, minimo: int) -> str:
        """Texto para o log e o resumo do job. Exemplo: print(cobertura.resumo(80))."""
        # os desvios só informam: estão perto demais do mínimo para reprovar por eles
        desvios = 100 * self.desvios_cobertos / self.desvios if self.desvios else 100
        return (f"Cobertura de linhas: {100 * self.linhas_cobertas / self.linhas:.2f}% "
                f"({self.linhas_cobertas}/{self.linhas}), mínimo {minimo}%. Desvios: {desvios:.2f}%.")


def ler_cobertura(pasta: pathlib.Path) -> Cobertura:
    """Lê o único relatório do coverlet na pasta. Exemplo: ler_cobertura(pathlib.Path("resultados"))."""
    relatorios = sorted(pasta.rglob("coverage.cobertura.xml"))
    # um relatório antigo na mesma pasta poderia aprovar ou reprovar a execução errada
    if len(relatorios) != 1:
        raise ValueError(f"Esperado 1 coverage.cobertura.xml em '{pasta}', encontrados {len(relatorios)}.")
    raiz = ET.parse(relatorios[0]).getroot()
    cobertura = Cobertura(*(int(raiz.get(nome, "0")) for nome in (
        "lines-covered", "lines-valid", "branches-covered", "branches-valid")))
    if cobertura.linhas == 0:
        raise ValueError(f"Relatório '{relatorios[0]}' com lines-valid=0; esperado ao menos 1 linha.")
    return cobertura


def main() -> int:
    pasta, minimo = pathlib.Path(sys.argv[1]), int(sys.argv[2])
    cobertura = ler_cobertura(pasta)
    print(cobertura.resumo(minimo))
    if destino := os.environ.get("GITHUB_STEP_SUMMARY"):
        with open(destino, "a", encoding="utf-8") as resumo:
            resumo.write(cobertura.resumo(minimo) + "\n")
    return 0 if cobertura.atinge(minimo) else 1


if __name__ == "__main__":
    sys.exit(main())
