using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

public class StairMaterialItem
{
	[CompilerGenerated]
	private ElementId Jxxj32fnfY3;

	[CompilerGenerated]
	private string fnOj3fmui4L;

	private static object VmdJoX6fUDM2McLgqLQY;

	public ElementId MaterialId
	{
		[CompilerGenerated]
		get
		{
			return Jxxj32fnfY3;
		}
		[CompilerGenerated]
		set
		{
			Jxxj32fnfY3 = value;
		}
	}

	public string MaterialName
	{
		[CompilerGenerated]
		get
		{
			return fnOj3fmui4L;
		}
		[CompilerGenerated]
		set
		{
			fnOj3fmui4L = value;
		}
	}

	public override string ToString()
	{
		return MaterialName;
	}

	internal static bool ONh7jd6fL51wrxyx7c0Z()
	{
		return VmdJoX6fUDM2McLgqLQY == null;
	}
}
