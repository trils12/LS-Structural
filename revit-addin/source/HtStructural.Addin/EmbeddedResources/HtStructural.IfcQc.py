"""Read-only IFC QC. Requires IfcOpenShell 0.8.5 (LGPL-3.0-or-later)."""
import collections
import itertools
import json
import math
import sys
import time
from pathlib import Path


def audit(path):
    import ifcopenshell
    import ifcopenshell.geom
    import ifcopenshell.util.geolocation
    import ifcopenshell.util.unit

    started = time.monotonic()
    model = ifcopenshell.open(str(path))
    def entities(name):
        try:
            return model.by_type(name)
        except RuntimeError:
            return []
    counts = {name: len(entities(name)) for name in (
        "IfcProject", "IfcSite", "IfcBuilding", "IfcBuildingStorey", "IfcElement", "IfcProduct")}
    guids = collections.defaultdict(list)
    for entity in model.by_type("IfcRoot"):
        guids[entity.GlobalId].append(entity.id())
    duplicates = {k: v for k, v in guids.items() if not k or len(v) > 1}
    maps = [x.get_info(recursive=False) for x in entities("IfcMapConversion")]
    crs = [x.get_info(recursive=False) for x in entities("IfcProjectedCRS")]
    settings = ifcopenshell.geom.settings()
    settings.set("use-world-coords", True)
    settings.set("convert-back-units", False)
    minimum, maximum = [math.inf] * 3, [-math.inf] * 3
    candidates = [p for p in model.by_type("IfcProduct") if p.Representation]
    failed, processed = [], 0
    for product in candidates:
        try:
            shape = ifcopenshell.geom.create_shape(settings, product)
            vertices = shape.geometry.verts
            if not vertices:
                raise ValueError("No vertices")
            product_min, product_max = [math.inf] * 3, [-math.inf] * 3
            for i in range(0, len(vertices), 3):
                for a in range(3):
                    value = float(vertices[i + a])
                    if not math.isfinite(value):
                        raise ValueError("Non-finite vertex")
                    product_min[a] = min(product_min[a], value)
                    product_max[a] = max(product_max[a], value)
            minimum = [min(a, b) for a, b in zip(minimum, product_min)]
            maximum = [max(a, b) for a, b in zip(maximum, product_max)]
            processed += 1
        except Exception as ex:
            failed.append({"id": product.id(), "guid": product.GlobalId, "error": str(ex)})
    bounds = {"min": minimum, "max": maximum} if processed else None
    mapped_bounds = None
    if bounds and maps:
        scale = ifcopenshell.util.unit.calculate_unit_scale(model)
        points = [ifcopenshell.util.geolocation.auto_xyz2enh(model, *[v / scale for v in p])
                  for p in itertools.product(*zip(minimum, maximum))]
        mapped_bounds = {"min": [min(p[a] for p in points) for a in range(3)],
                         "max": [max(p[a] for p in points) for a in range(3)]}
    issues = []
    if counts["IfcProject"] != 1:
        issues.append("Expected exactly one IfcProject")
    if duplicates:
        issues.append("Duplicate or empty GlobalId")
    if not counts["IfcElement"]:
        issues.append("No IfcElement in output")
    if not processed:
        issues.append("No measurable geometry")
    if failed:
        issues.append("Some product geometry could not be measured; bounding box is incomplete")
    if bounds and max(abs(v) for v in minimum + maximum) > 1e6:
        issues.append("Engineering coordinates exceed 1,000 km; check local origin")
    return {
        "status": "issues" if issues else "checked",
        "engine": "IfcOpenShell " + ifcopenshell.version, "schema": model.schema,
        "counts": counts, "duplicateGuids": duplicates,
        "mapConversion": maps, "projectedCrs": crs,
        "engineeringBoundsMetres": bounds, "mapBoundsInCrsUnits": mapped_bounds,
        "geometryCandidates": len(candidates), "geometryMeasured": processed,
        "geometryFailureCount": len(failed), "geometryFailures": failed[:100],
        "issues": issues, "seconds": time.monotonic() - started,
        "scope": "Engineering bbox uses IFC placements in metres; map coordinates are reported separately. This is not a full IFC schema validation or proof of Revit/link coverage or handedness."
    }


def main():
    output = Path(sys.argv[2])
    try:
        result = audit(Path(sys.argv[1]))
    except Exception as ex:
        result = {"status": "failed", "error": str(ex),
                  "action": "Use a Python environment with ifcopenshell==0.8.5 installed"}
    # Entity references in georeference metadata are retained as readable IFC strings.
    output.write_text(json.dumps(result, ensure_ascii=False, indent=2, default=str, allow_nan=False), encoding="utf-8")
    return 0 if result["status"] != "failed" else 2


if __name__ == "__main__":
    sys.exit(main())
