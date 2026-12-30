import ast
import re

SECRET = re.compile(r"password|secret|api_key|token", re.IGNORECASE)


def check(code):
    try:
        tree = ast.parse(code)
    except SyntaxError as error:
        return [f"Line {error.lineno}: syntax error"]

    found = []
    for node in ast.walk(tree):
        if isinstance(node, ast.ExceptHandler) and node.type is None:
            found.append((node.lineno, "bare except hides errors"))
        if isinstance(node, ast.Call) and isinstance(node.func, ast.Name) and node.func.id in ("eval", "exec"):
            found.append((node.lineno, f"{node.func.id} can run unsafe code"))
        if isinstance(node, (ast.FunctionDef, ast.AsyncFunctionDef)):
            for default in node.args.defaults + node.args.kw_defaults:
                if isinstance(default, (ast.List, ast.Dict, ast.Set)):
                    found.append((node.lineno, "mutable default argument"))
        if isinstance(node, ast.Compare):
            for op, right in zip(node.ops, node.comparators):
                if isinstance(op, (ast.Eq, ast.NotEq)) and isinstance(right, ast.Constant) and right.value is None:
                    found.append((node.lineno, "use 'is None' or 'is not None'"))
        if isinstance(node, ast.Assign) and isinstance(node.value, ast.Constant) and isinstance(node.value.value, str) and node.value.value:
            if any(isinstance(t, ast.Name) and SECRET.search(t.id) for t in node.targets):
                found.append((node.lineno, "secret written in the code"))
    return [f"Line {line}: {message}" for line, message in sorted(found)]


if __name__ == "__main__":
    import json
    import sys

    print(json.dumps(check(sys.stdin.buffer.read().decode("utf-8"))))
