import unittest
from checker import check


class CheckerTests(unittest.TestCase):
    def test_clean_code_has_no_problems(self):
        self.assertEqual(check("x = 1"), [])

    def test_finds_eval(self):
        self.assertEqual(check("eval('1')"), ["Line 1: eval can run unsafe code"])

    def test_finds_syntax_error(self):
        self.assertEqual(check("def ("), ["Line 1: syntax error"])


if __name__ == "__main__":
    unittest.main()
