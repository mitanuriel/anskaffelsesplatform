import importlib.util
import json
import tempfile
import unittest
from pathlib import Path


SCRIPT_PATH = Path(__file__).parents[1] / "verify_spec_consistency.py"
SPEC = importlib.util.spec_from_file_location("verify_spec_consistency", SCRIPT_PATH)
CHECKER = importlib.util.module_from_spec(SPEC)
assert SPEC.loader is not None
SPEC.loader.exec_module(CHECKER)


class SpecificationConsistencyTests(unittest.TestCase):
    def write_valid_fixture(self, root: Path) -> None:
        increment = root / "specs" / "001-demo"
        increment.mkdir(parents=True)
        (increment / "spec.md").write_text(
            "# Demo\n\n## Summary\n\nDemo.\n\n## User story\n\nStory.\n\n## Non-functional requirements\n\n- Read-only.\n\n## Scope\n\nScope.\n\n## Requirements\n\n| ID | Requirement |\n|---|---|\n| DM-01 | Demo |\n\n## Acceptance\n\nPass.\n",
            encoding="utf-8",
        )
        (increment / "plan.md").write_text("# Plan\n", encoding="utf-8")
        (increment / "tasks.md").write_text("- [ ] DM-T01 Demo\n", encoding="utf-8")
        (root / "docs").mkdir()
        (root / "docs" / "evidence.md").write_text("Evidence\n", encoding="utf-8")
        contract = {
            "version": 1,
            "trackedIncrements": [
                {
                    "id": "001-demo",
                    "status": "active",
                    "requirementPrefix": "DM",
                    "taskPrefix": "DM-T",
                    "requiredHeadings": [
                        "Summary",
                        "User story",
                        "Non-functional requirements",
                        "Scope",
                        "Requirements",
                        "Acceptance",
                    ],
                    "references": [
                        {"document": "spec.md", "path": "docs/evidence.md", "text": "Demo"}
                    ],
                }
            ],
        }
        (root / "specs" / "consistency-contract.json").write_text(
            json.dumps(contract), encoding="utf-8"
        )

    def test_valid_fixture_passes(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)

            self.assertEqual([], CHECKER.validate(root))

    def test_missing_declared_reference_fails_with_actionable_message(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            (root / "docs" / "evidence.md").unlink()

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: missing declared reference 'docs/evidence.md'", errors)

    def test_missing_required_file_fails_with_increment_and_file(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            (root / "specs" / "001-demo" / "plan.md").unlink()

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: missing required file plan.md", errors)

    def test_undeclared_task_requirement_fails_with_identifier(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            (root / "specs" / "001-demo" / "tasks.md").write_text(
                "- [ ] DM-T01 Invalid reference. (DM-99)\n", encoding="utf-8"
            )

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: tasks.md references undeclared requirement DM-99", errors)

    def test_parent_reference_path_is_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract_path = root / "specs" / "consistency-contract.json"
            contract = json.loads(contract_path.read_text(encoding="utf-8"))
            contract["trackedIncrements"][0]["references"][0]["path"] = "../outside"
            contract_path.write_text(json.dumps(contract), encoding="utf-8")

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: invalid declared reference path '../outside'", errors)


if __name__ == "__main__":
    unittest.main()
