using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class RebarHookTypeItem
{
	[CompilerGenerated]
	private ElementId hxtngmwm2qG;

	[CompilerGenerated]
	private string GppngjmomTh;

	[CompilerGenerated]
	private RebarHookType xMsngNRDMWV;

	private static object L8O55NhpRpkg5U1OuQ3Z;

	[Bindable(false)]
	internal ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return hxtngmwm2qG;
		}
		[CompilerGenerated]
		set
		{
			hxtngmwm2qG = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return GppngjmomTh;
		}
		[CompilerGenerated]
		set
		{
			GppngjmomTh = value;
		}
	}

	[Bindable(false)]
	internal RebarHookType RawType
	{
		[CompilerGenerated]
		get
		{
			return xMsngNRDMWV;
		}
		[CompilerGenerated]
		set
		{
			xMsngNRDMWV = value;
		}
	}

	internal static bool uOKpighpJgMIaoMHXZn3()
	{
		return L8O55NhpRpkg5U1OuQ3Z == null;
	}
}
