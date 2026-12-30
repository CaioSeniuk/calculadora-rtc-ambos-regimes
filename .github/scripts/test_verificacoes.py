"""Testes das verificações do CI. Uso: python3 -m unittest discover -s .github/scripts"""
import pathlib
import tempfile
import unittest

from api_publicada import problemas_do_calculo
from cobertura_minima import Cobertura, ler_cobertura


class CoberturaMinimaTest(unittest.TestCase):
    def setUp(self) -> None:
        pasta = tempfile.TemporaryDirectory()
        self.addCleanup(pasta.cleanup)
        self.pasta = pathlib.Path(pasta.name)

    def gravar(self, execucao: str, cobertas: int, total: int) -> None:
        destino = self.pasta / execucao
        destino.mkdir()
        (destino / "coverage.cobertura.xml").write_text(
            f'<coverage lines-covered="{cobertas}" lines-valid="{total}" '
            'branches-covered="1" branches-valid="2"/>', encoding="utf-8")

    def test_aceita_exatamente_o_minimo(self) -> None:
        self.gravar("a", 80, 100)
        self.assertTrue(ler_cobertura(self.pasta).atinge(80))

    def test_recusa_abaixo_do_minimo_sem_arredondar(self) -> None:
        self.gravar("a", 79999, 100000)
        self.assertFalse(ler_cobertura(self.pasta).atinge(80))

    def test_os_desvios_nao_reprovam(self) -> None:
        self.assertTrue(Cobertura(90, 100, 10, 100).atinge(80))

    def test_recusa_relatorio_ausente(self) -> None:
        with self.assertRaisesRegex(ValueError, "encontrados 0"):
            ler_cobertura(self.pasta)

    def test_recusa_mais_de_um_relatorio(self) -> None:
        self.gravar("a", 90, 100)
        self.gravar("b", 10, 100)
        with self.assertRaisesRegex(ValueError, "encontrados 2"):
            ler_cobertura(self.pasta)

    def test_recusa_relatorio_sem_linhas(self) -> None:
        self.gravar("a", 0, 0)
        with self.assertRaisesRegex(ValueError, "lines-valid=0"):
            ler_cobertura(self.pasta)


class CalculoPublicadoTest(unittest.TestCase):
    def test_aceita_item_calculado(self) -> None:
        self.assertEqual([], problemas_do_calculo({"objetos": [{"nObj": 1, "estadoItem": "CALCULADO"}]}))

    def test_recusa_erro_de_item_que_vem_com_http_200(self) -> None:
        item = {"nObj": 1, "estadoItem": "INCONSISTENCIA_ENTRADA", "erros": [{"code": "VSN-050"}]}
        problemas = problemas_do_calculo({"objetos": [item]})
        self.assertEqual(1, len(problemas))
        self.assertIn("VSN-050", problemas[0])

    def test_recusa_resposta_sem_itens(self) -> None:
        self.assertEqual(1, len(problemas_do_calculo({"objetos": []})))


if __name__ == "__main__":
    unittest.main()
