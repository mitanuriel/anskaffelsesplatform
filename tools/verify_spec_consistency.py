#!/usr/bin/env python3
"""Validate deterministic relationships declared in specs/consistency-contract.json."""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path
from typing import Any


CONTRACT_PATH = Path("specs/consistency-contract.json")
REQUIRED_DOCUMENTS = ("spec.md", "plan.md", "tasks.md")
VALID_STATUSES = {"active", "planned", "complete"}


def has_heading(content: str, heading: str) -> bool:
    pattern = rf"^##\s+{re.escape(heading)}\s*$"
    return re.search(pattern, content, flags=re.MULTILINE) is not None


def read_contract(path: Path) -> dict[str, Any]:
    with path.open(encoding="utf-8") as contract_file:
        return json.load(contract_file)


def is_safe_relative_path(value: object) -> bool:
    if not isinstance(value, str) or not value:
        return False
    path = Path(value)
    return not path.is_absolute() and ".." not in path.parts


def validate(root: Path) -> list[str]:
    contract_path = root / CONTRACT_PATH
    if not contract_path.is_file():
        return [f"Missing consistency contract: {CONTRACT_PATH}"]

    try:
        contract = read_contract(contract_path)
    except json.JSONDecodeError as error:
        return [f"Invalid JSON in {CONTRACT_PATH}: {error.msg}"]

    errors: list[str] = []
    if contract.get("version") != 1:
        errors.append("consistency contract must declare version 1")

    increments = contract.get("trackedIncrements")
    if not isinstance(increments, list):
        return [*errors, "consistency contract must declare trackedIncrements as a list"]

    declared_ids: set[str] = set()
    for increment in increments:
        if not isinstance(increment, dict):
            errors.append("each tracked increment must be an object")
            continue

        increment_id = increment.get("id")
        if not isinstance(increment_id, str) or not re.fullmatch(r"\d{3}-.+", increment_id):
            errors.append("each tracked increment must declare an id in the form NNN-name")
            continue

        if increment_id in declared_ids:
            errors.append(f"duplicate tracked increment: {increment_id}")
            continue
        declared_ids.add(increment_id)

        increment_path = root / "specs" / increment_id
        status = increment.get("status")
        if status not in VALID_STATUSES:
            errors.append(f"{increment_id}: invalid status {status!r}")

        documents: dict[str, str] = {}
        for document_name in REQUIRED_DOCUMENTS:
            document_path = increment_path / document_name
            if not document_path.is_file():
                errors.append(f"{increment_id}: missing required file {document_name}")
                continue
            documents[document_name] = document_path.read_text(encoding="utf-8")

        specification = documents.get("spec.md")
        if specification is None:
            continue

        headings = increment.get("requiredHeadings")
        if not isinstance(headings, list) or not all(isinstance(heading, str) for heading in headings):
            errors.append(f"{increment_id}: requiredHeadings must be a list of strings")
        else:
            for heading in headings:
                if not has_heading(specification, heading):
                    errors.append(f"{increment_id}: spec.md is missing heading '{heading}'")

        requirement_prefix = increment.get("requirementPrefix")
        if not isinstance(requirement_prefix, str):
            errors.append(f"{increment_id}: requirementPrefix must be a string")
        else:
            requirement_pattern = rf"\b{re.escape(requirement_prefix)}-\d+\b"
            requirement_identifiers = set(re.findall(requirement_pattern, specification))
            if not requirement_identifiers:
                errors.append(f"{increment_id}: spec.md has no {requirement_prefix!r} requirement identifier")
            else:
                task_requirements = set(re.findall(requirement_pattern, documents.get("tasks.md", "")))
                for task_requirement in sorted(task_requirements - requirement_identifiers):
                    errors.append(
                        f"{increment_id}: tasks.md references undeclared requirement {task_requirement}"
                    )

        task_prefix = increment.get("taskPrefix")
        tasks = documents.get("tasks.md", "")
        if not isinstance(task_prefix, str) or not re.search(rf"\b{re.escape(task_prefix)}\d+\b", tasks):
            errors.append(f"{increment_id}: tasks.md has no {task_prefix!r} task identifier")

        references = increment.get("references", [])
        if not isinstance(references, list):
            errors.append(f"{increment_id}: references must be a list")
            continue

        for reference in references:
            if not isinstance(reference, dict):
                errors.append(f"{increment_id}: each reference must be an object")
                continue
            document_name = reference.get("document")
            reference_path = reference.get("path")
            expected_text = reference.get("text")
            if document_name not in REQUIRED_DOCUMENTS:
                errors.append(f"{increment_id}: invalid reference document {document_name!r}")
                continue
            document = documents.get(document_name)
            if document is None:
                errors.append(f"{increment_id}: reference document {document_name!r} is unavailable")
                continue
            if not is_safe_relative_path(reference_path):
                errors.append(f"{increment_id}: invalid declared reference path {reference_path!r}")
            elif not (root / reference_path).exists():
                errors.append(f"{increment_id}: missing declared reference {reference_path!r}")
            if not isinstance(expected_text, str) or expected_text not in document:
                errors.append(f"{increment_id}: {document_name} is missing declared reference text {expected_text!r}")

    specification_directory = root / "specs"
    discovered_ids = {
        path.name
        for path in specification_directory.iterdir()
        if path.is_dir() and re.fullmatch(r"\d{3}-.+", path.name)
    }
    for increment_id in sorted(discovered_ids - declared_ids):
        errors.append(f"untracked specification increment: specs/{increment_id}")
    for increment_id in sorted(declared_ids - discovered_ids):
        errors.append(f"declared specification increment is missing: specs/{increment_id}")

    return errors


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1])
    arguments = parser.parse_args()

    errors = validate(arguments.root.resolve())
    if errors:
        print("Specification consistency check failed:")
        for error in errors:
            print(f"- {error}")
        return 1

    print("Specification consistency check passed.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
