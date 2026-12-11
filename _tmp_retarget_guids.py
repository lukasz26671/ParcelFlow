"""Retarget Guid id properties to strongly-typed Ids across Application/Api/Infrastructure/Tests."""
from __future__ import annotations

import re
from pathlib import Path

ROOT = Path(r"D:/Development/ParcelFlow")

# property name -> id type (without nullable)
PROP_TO_ID = {
    "CustomerId": "CustomerId",
    "EmployeeId": "EmployeeId",
    "ProductCategoryId": "ProductCategoryId",
    "CarrierId": "CarrierId",
    "PackageTypeId": "PackageTypeId",
    "ConveyorLineId": "ConveyorLineId",
    "ProductId": "ProductId",
    "OrderId": "OrderId",
    "OrderItemId": "OrderItemId",
    "PackingStationId": "PackingStationId",
    "PackageId": "PackageId",
    "PackageItemId": "PackageItemId",
    "PackedByEmployeeId": "EmployeeId",
    "AssignedEmployeeId": "EmployeeId",
    "SortingZoneId": "SortingZoneId",
    "ShipmentId": "ShipmentId",
    "ShipmentEventId": "ShipmentEventId",
    "ExceptionCaseId": "ExceptionCaseId",
    "ExceptionReasonCodeId": "ExceptionReasonCodeId",
    "AuditEntryId": "AuditEntryId",
}

# DTO/query name hints for primary Id property named "Id"
ID_CONTEXT = [
    (re.compile(r"Order"), "OrderId"),
    (re.compile(r"Package(?!Type|Item)"), "PackageId"),
    (re.compile(r"PackageItem"), "PackageItemId"),
    (re.compile(r"PackageType"), "PackageTypeId"),
    (re.compile(r"Shipment(?!Event)"), "ShipmentId"),
    (re.compile(r"ShipmentEvent"), "ShipmentEventId"),
    (re.compile(r"ExceptionCase|ExceptionReason"), "ExceptionCaseId"),
    (re.compile(r"ExceptionReason"), "ExceptionReasonCodeId"),
    (re.compile(r"Customer"), "CustomerId"),
    (re.compile(r"Product(?!Category)"), "ProductId"),
    (re.compile(r"ProductCategory|Category"), "ProductCategoryId"),
    (re.compile(r"Employee"), "EmployeeId"),
    (re.compile(r"Carrier"), "CarrierId"),
    (re.compile(r"Conveyor"), "ConveyorLineId"),
    (re.compile(r"SortingZone|Zone"), "SortingZoneId"),
    (re.compile(r"PackingStation|Station"), "PackingStationId"),
    (re.compile(r"Audit"), "AuditEntryId"),
]

SCOPES = [
    ROOT / "src/ParcelFlow.Application",
    ROOT / "src/ParcelFlow.Api",
    ROOT / "src/ParcelFlow.Infrastructure",
    ROOT / "tests",
]


def ensure_using(text: str) -> str:
    if "using ParcelFlow.Domain.Ids;" in text:
        return text
    if "ParcelFlow.Domain.Ids" in text or any(f" {n} " in text or f"<{n}>" in text or f"({n}" in text for n in PROP_TO_ID.values()):
        # add after other usings
        lines = text.splitlines(keepends=True)
        insert = 0
        for i, line in enumerate(lines):
            if line.startswith("using "):
                insert = i + 1
        lines.insert(insert, "using ParcelFlow.Domain.Ids;\n")
        return "".join(lines)
    return text


def replace_props(text: str) -> str:
    for prop, id_type in PROP_TO_ID.items():
        text = text.replace(f"Guid {prop}", f"{id_type} {prop}")
        text = text.replace(f"Guid? {prop}", f"{id_type}? {prop}")
    return text


def replace_primary_id(text: str, path: Path) -> str:
    # Replace `Guid Id` in type declarations based on file/type name
    name = path.stem
    id_type = None
    for rx, tid in ID_CONTEXT:
        if rx.search(name):
            id_type = tid
            break
    if id_type is None:
        return text

    # record/class primary Id properties commonly appear as Guid Id
    text = re.sub(
        rf"\bGuid Id\b",
        f"{id_type} Id",
        text,
    )
    # careful: Guid? Id rare
    text = text.replace("Guid? Id", f"{id_type}? Id")
    return text


def fix_new_guid_assignments(text: str, path: Path) -> str:
    # Id = Guid.NewGuid() inside known entity constructors - use contextual New()
    # Broad replacements for common patterns in handlers
    replacements = [
        ("Id = Guid.NewGuid()", None),  # context-dependent
    ]
    # Common handler local vars
    text = text.replace("var orderId = Guid.NewGuid();", "var orderId = OrderId.New();")
    text = text.replace("var packageId = Guid.NewGuid();", "var packageId = PackageId.New();")
    text = text.replace("var shipmentId = Guid.NewGuid();", "var shipmentId = ShipmentId.New();")
    text = text.replace("Id = Guid.NewGuid(),\n            OrderId = orderId", "Id = OrderItemId.New(),\n            OrderId = orderId")
    text = text.replace("Id = Guid.NewGuid(),\n                OrderId = orderId", "Id = OrderItemId.New(),\n                OrderId = orderId")
    text = text.replace("Id = Guid.NewGuid(),\n            PackageId = packageId", "Id = PackageItemId.New(),\n            PackageId = packageId")
    text = text.replace("Id = Guid.NewGuid(),\n                PackageId = packageId", "Id = PackageItemId.New(),\n                PackageId = packageId")
    text = text.replace(
        "Id = Guid.NewGuid(),\n                ShipmentId = shipment.Id",
        "Id = ShipmentEventId.New(),\n                ShipmentId = shipment.Id",
    )
    text = text.replace(
        "Id = Guid.NewGuid(),\n            ShipmentId = shipmentId",
        "Id = ShipmentEventId.New(),\n            ShipmentId = shipmentId",
    )
    text = text.replace(
        "Id = Guid.NewGuid(),\n                ShipmentId = shipmentId",
        "Id = ShipmentEventId.New(),\n                ShipmentId = shipmentId",
    )
    # generic entity Id = Guid.NewGuid() remaining
    for entity, idt in [
        ("Customer", "CustomerId"),
        ("Product", "ProductId"),
        ("ProductCategory", "ProductCategoryId"),
        ("ExceptionCase", "ExceptionCaseId"),
        ("Shipment", "ShipmentId"),
        ("Package", "PackageId"),
        ("Order", "OrderId"),
    ]:
        pass

    # Remaining bare Id = Guid.NewGuid() in object initializers - map by following type heuristics in same block is hard;
    # replace remaining with contextual file-based guess
    if "CreateCustomer" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = CustomerId.New()")
    elif "CreateProductCategory" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = ProductCategoryId.New()")
    elif "CreateProduct" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = ProductId.New()")
    elif "CreateExceptionCase" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = ExceptionCaseId.New()")
    elif "CreateShipment" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = ShipmentId.New()")  # may over-replace event - already handled
    elif "CreatePackage" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = PackageId.New()")
    elif "CreateOrder" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = OrderId.New()")
    elif "AssignPackageSorting" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = ShipmentEventId.New()")
    elif "EfAuditWriter" in path.name:
        text = text.replace("Id = Guid.NewGuid()", "Id = AuditEntryId.New()")

    return text


def fix_audit_writes(text: str) -> str:
    # audit.WriteAsync(..., something.Id, ...) where Id is typed -> .Value
    # Too broad; do specific known patterns
    text = re.sub(
        r"audit\.WriteAsync\(\s*\n(\s*)nameof\((\w+)\),\s*\n\1(\w+)\.Id,",
        r"audit.WriteAsync(\n\1nameof(\2),\n\1\3.Id.Value,",
        text,
    )
    text = re.sub(
        r"NotifyChangedAsync\(\s*nameof\((\w+)\),\s*(\w+)\.Id,",
        r"NotifyChangedAsync(nameof(\1), \2.Id.Value,",
        text,
    )
    text = re.sub(
        r"NotifyChangedAsync\(\s*\n(\s*)nameof\((\w+)\),\s*\n\1(\w+)\.Id,",
        r"NotifyChangedAsync(\n\1nameof(\2),\n\1\3.Id.Value,",
        text,
    )
    return text


def fix_demo_seeder(text: str) -> str:
    # public static readonly Guid CustomerId = Guid.Parse("...");
    def repl(m: re.Match[str]) -> str:
        name = m.group(1)
        guid = m.group(2)
        id_type = PROP_TO_ID.get(name, name)
        return f"public static readonly {id_type} {name} = {id_type}.From(Guid.Parse(\"{guid}\"));"

    text = re.sub(
        r'public static readonly Guid (\w+) = Guid\.Parse\("([^"]+)"\);',
        repl,
        text,
    )
    return text


def process_file(path: Path) -> bool:
    text = path.read_text(encoding="utf-8")
    original = text
    if "DemoDataSeeder" in path.name:
        text = fix_demo_seeder(text)
    text = replace_props(text)
    text = replace_primary_id(text, path)
    text = fix_new_guid_assignments(text, path)
    text = fix_audit_writes(text)
    if text != original:
        # only add using if typed ids appear
        if any(x in text for x in PROP_TO_ID.values()):
            text = ensure_using(text)
        path.write_text(text, encoding="utf-8", newline="\n")
        return True
    return False


changed = 0
for scope in SCOPES:
    for path in scope.rglob("*.cs"):
        if "Migrations" in path.parts or "obj" in path.parts or "bin" in path.parts:
            continue
        if "Domain" in path.parts and "Ids" in path.parts:
            continue
        if process_file(path):
            changed += 1
            print(path.relative_to(ROOT))
print("changed", changed)
