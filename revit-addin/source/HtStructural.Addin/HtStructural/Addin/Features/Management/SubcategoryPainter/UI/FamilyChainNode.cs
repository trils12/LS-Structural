using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.SubcategoryPainter.UI;

internal sealed class FamilyChainNode
{
	public double Volume;

	public double y0tLhJ65AWH;

	public XYZ ERxLhDSupOq;

	public int WTZLhbW626c;

	public int mk2LhvdngnF;

	internal static object M7hcGFwWMGb41kUx3suW;

	public static FamilyChainNode tO0LhRPZQCr(object object_1)
	{
		if ((GeometryObject)object_1 == null)
		{
			return null;
		}
		FamilyChainNode familyChainNode2 = new FamilyChainNode
		{
			Volume = ((Solid)object_1).Volume,
			y0tLhJ65AWH = ((Solid)object_1).SurfaceArea,
			WTZLhbW626c = ((Solid)object_1).Faces.Size,
			mk2LhvdngnF = ((Solid)object_1).Edges.Size
		};
		try
		{
			familyChainNode2.ERxLhDSupOq = ((Solid)object_1).ComputeCentroid();
		}
		catch
		{
			familyChainNode2.ERxLhDSupOq = null;
		}
		return familyChainNode2;
	}

	public override string ToString()
	{
		string text = ((ERxLhDSupOq == null) ? "?" : $"({ERxLhDSupOq.X:F4},{ERxLhDSupOq.Y:F4},{ERxLhDSupOq.Z:F4})");
		return $"V={Volume:F6} A={y0tLhJ65AWH:F4} C={text} nF={WTZLhbW626c} nE={mk2LhvdngnF}";
	}

	internal static bool w2FVuVwW9CvnZWRtcUlb()
	{
		return M7hcGFwWMGb41kUx3suW == null;
	}
}
