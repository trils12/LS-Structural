using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

public sealed class ConstraintFaceInfo
{
	internal static object slcpyNQleJX9hBqBvruJ;

	public Face Face { get; set; }

	public Transform Transform { get; set; } = Transform.Identity;

	public ElementId HostElementId { get; set; }

	public BoundingBoxXYZ HostBoundingBox { get; set; }

	public bool IsFloorFace { get; set; }

	public string Source { get; set; }

	internal static bool wJv7sDQllLHKLTFv6oSs()
	{
		return slcpyNQleJX9hBqBvruJ == null;
	}
}
