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
        increment = root / "specs" / "changes" / "001-demo"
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

    def read_contract(self, root: Path) -> dict[str, object]:
        contract_path = root / "specs" / "consistency-contract.json"
        return json.loads(contract_path.read_text(encoding="utf-8"))

    def write_contract(self, root: Path, contract: dict[str, object]) -> None:
        contract_path = root / "specs" / "consistency-contract.json"
        contract_path.write_text(json.dumps(contract), encoding="utf-8")

    def test_valid_fixture_passes(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)

            self.assertEqual([], CHECKER.validate(root))

    def test_completed_increment_is_checked_in_archive(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            contract["trackedIncrements"][0]["status"] = "complete"
            self.write_contract(root, contract)

            errors = CHECKER.validate(root)
            self.assertIn("untracked specification increment: specs/changes/001-demo", errors)
            self.assertIn("declared specification increment is missing: specs/archive/001-demo", errors)

            archived = root / "specs" / "archive"
            archived.mkdir()
            (root / "specs" / "changes" / "001-demo").rename(archived / "001-demo")
            (archived / "mvp").mkdir()
            self.assertIn("001-demo: completed increment has unchecked tasks", CHECKER.validate(root))
            (archived / "001-demo" / "tasks.md").write_text("- [x] DM-T01 Demo\n", encoding="utf-8")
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
            (root / "specs" / "changes" / "001-demo" / "plan.md").unlink()

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: missing required file plan.md", errors)

    def test_undeclared_task_requirement_fails_with_identifier(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            (root / "specs" / "changes" / "001-demo" / "tasks.md").write_text(
                "- [ ] DM-T01 Invalid reference. (DM-99)\n", encoding="utf-8"
            )

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: tasks.md references undeclared requirement DM-99", errors)

    def test_parent_reference_path_is_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            contract["trackedIncrements"][0]["references"][0]["path"] = "../outside"
            self.write_contract(root, contract)

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: invalid declared reference path '../outside'", errors)

    def test_missing_contract_and_invalid_json_fail_with_actionable_messages(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.assertEqual(
                ["Missing consistency contract: specs/consistency-contract.json"],
                CHECKER.validate(root),
            )

            (root / "specs").mkdir()
            (root / "specs" / "consistency-contract.json").write_text("{", encoding="utf-8")

            self.assertIn("Invalid JSON in specs/consistency-contract.json", CHECKER.validate(root)[0])

    def test_invalid_contract_version_and_increment_list_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            self.write_contract(root, {"version": 2, "trackedIncrements": {}})

            errors = CHECKER.validate(root)

            self.assertIn("consistency contract must declare version 1", errors)
            self.assertIn(
                "consistency contract must declare trackedIncrements as a list", errors
            )

    def test_invalid_and_duplicate_increment_identifiers_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            increment = contract["trackedIncrements"][0]
            contract["trackedIncrements"] = [None, {"id": "invalid"}, increment, increment]
            self.write_contract(root, contract)

            errors = CHECKER.validate(root)

            self.assertIn("each tracked increment must be an object", errors)
            self.assertIn(
                "each tracked increment must declare an id in the form NNN-name", errors
            )
            self.assertIn("duplicate tracked increment: 001-demo", errors)

    def test_invalid_increment_settings_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            increment = contract["trackedIncrements"][0]
            increment.update(
                {
                    "status": "unknown",
                    "requiredHeadings": ["Summary", 42],
                    "requirementPrefix": 42,
                    "taskPrefix": 42,
                    "references": {},
                }
            )
            self.write_contract(root, contract)

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: invalid status 'unknown'", errors)
            self.assertIn("001-demo: requiredHeadings must be a list of strings", errors)
            self.assertIn("001-demo: requirementPrefix must be a string", errors)
            self.assertIn("001-demo: tasks.md has no 42 task identifier", errors)
            self.assertIn("001-demo: references must be a list", errors)

    def test_missing_heading_and_identifiers_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            increment = contract["trackedIncrements"][0]
            increment["requiredHeadings"] = ["Missing"]
            increment["references"] = []
            self.write_contract(root, contract)
            (root / "specs" / "changes" / "001-demo" / "spec.md").write_text("# Demo\n", encoding="utf-8")
            (root / "specs" / "changes" / "001-demo" / "tasks.md").write_text("None\n", encoding="utf-8")

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: spec.md is missing heading 'Missing'", errors)
            self.assertIn("001-demo: spec.md has no 'DM' requirement identifier", errors)
            self.assertIn("001-demo: tasks.md has no 'DM-T' task identifier", errors)

    def test_invalid_reference_shapes_and_missing_text_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            increment = contract["trackedIncrements"][0]
            increment["references"] = [
                None,
                {"document": "unknown", "path": "docs/evidence.md", "text": "Demo"},
                {"document": "plan.md", "path": "docs/evidence.md", "text": "Demo"},
                {"document": "spec.md", "path": "docs/evidence.md", "text": None},
            ]
            self.write_contract(root, contract)
            (root / "specs" / "changes" / "001-demo" / "plan.md").unlink()

            errors = CHECKER.validate(root)

            self.assertIn("001-demo: each reference must be an object", errors)
            self.assertIn("001-demo: invalid reference document 'unknown'", errors)
            self.assertIn("001-demo: reference document 'plan.md' is unavailable", errors)
            self.assertIn(
                "001-demo: spec.md is missing declared reference text None", errors
            )

    def test_untracked_and_missing_declared_increments_are_rejected(self) -> None:
        with tempfile.TemporaryDirectory() as temporary_directory:
            root = Path(temporary_directory)
            self.write_valid_fixture(root)
            contract = self.read_contract(root)
            contract["trackedIncrements"][0]["id"] = "002-other"
            self.write_contract(root, contract)

            errors = CHECKER.validate(root)

            self.assertIn("untracked specification increment: specs/changes/001-demo", errors)
            self.assertIn("declared specification increment is missing: specs/changes/002-other", errors)

    def test_safe_relative_path_rejects_non_string_empty_and_absolute_values(self) -> None:
        self.assertFalse(CHECKER.is_safe_relative_path(None))
        self.assertFalse(CHECKER.is_safe_relative_path(""))
        self.assertFalse(CHECKER.is_safe_relative_path("/absolute/path"))


if __name__ == "__main__":
    unittest.main()
