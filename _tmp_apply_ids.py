"""Update Domain entities to use strongly-typed Ids."""
from pathlib import Path
import re

ENTITIES = Path(r"D:/Development/ParcelFlow/src/ParcelFlow.Domain/Entities")

# entity file stem -> primary Id type
PRIMARY = {
    "Customer": "CustomerId",
    "Employee": "EmployeeId",
    "ProductCategory": "ProductCategoryId",
    "Carrier": "CarrierId",
    "PackageType": "PackageTypeId",
    "ConveyorLine": "ConveyorLineId",
    "Product": "ProductId",
    "Order": "OrderId",
    "OrderItem": "OrderItemId",
    "PackingStation": "PackingStationId",
    "Package": "PackageId",
    "PackageItem": "PackageItemId",
    "SortingZone": "SortingZoneId",
    "Shipment": "ShipmentId",
    "ShipmentEvent": "ShipmentEventId",
    "ExceptionCase": "ExceptionCaseId",
    "ExceptionReasonCode": "ExceptionReasonCodeId",
    "AuditEntry": "AuditEntryId",
}

# FK property name -> Id type (nullable variants keep ?)
FK = {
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
    "PackedByEmployeeId": "EmployeeId",
    "AssignedEmployeeId": "EmployeeId",
    "SortingZoneId": "SortingZoneId",
    "ShipmentId": "ShipmentId",
    "ExceptionReasonCodeId": "ExceptionReasonCodeId",
}

for path in ENTITIES.glob("*.cs"):
    stem = path.stem
    if stem not in PRIMARY:
        continue
    text = path.read_text(encoding="utf-8")
    original = text
    primary = PRIMARY[stem]

    # primary key
    text = re.sub(
        r"public Guid Id \{ get; set; \}",
        f"public {primary} Id {{ get; set; }}",
        text,
        count=1,
    )

    for prop, id_type in FK.items():
        text = text.replace(
            f"public Guid {prop} {{ get; set; }}",
            f"public {id_type} {prop} {{ get; set; }}",
        )
        text = text.replace(
            f"public Guid? {prop} {{ get; set; }}",
            f"public {id_type}? {prop} {{ get; set; }}",
        )

    if "using ParcelFlow.Domain.Ids;" not in text and ("Id " in text or "Id?" in text):
        text = "using ParcelFlow.Domain.Ids;\n\n" + text

    if text != original:
        path.write_text(text, encoding="utf-8", newline="\n")
        print("entity", stem)

print("done entities")
