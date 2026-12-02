using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Beam.FromCad;

public class AlignmentTransformResult
{
	[CompilerGenerated]
	private XYZ yoysCe0UCIc;

	[CompilerGenerated]
	private double peMsCl85nbc;

	[CompilerGenerated]
	private XYZ LrJsCMHdegk;

	[CompilerGenerated]
	private XYZ DhPsC9mG7Uk;

	[CompilerGenerated]
	private bool IZusCxgfbH1;

	internal static object eAnC5IwUvW1HM6DrEsJX;

	public XYZ Translation
	{
		[CompilerGenerated]
		get
		{
			return yoysCe0UCIc;
		}
		[CompilerGenerated]
		set
		{
			yoysCe0UCIc = value;
		}
	}

	public double RotationAngle
	{
		[CompilerGenerated]
		get
		{
			return peMsCl85nbc;
		}
		[CompilerGenerated]
		set
		{
			peMsCl85nbc = value;
		}
	}

	public XYZ RotationAxis
	{
		[CompilerGenerated]
		get
		{
			return LrJsCMHdegk;
		}
		[CompilerGenerated]
		set
		{
			LrJsCMHdegk = value;
		}
	}

	public XYZ RotationCenter
	{
		[CompilerGenerated]
		get
		{
			return DhPsC9mG7Uk;
		}
		[CompilerGenerated]
		set
		{
			DhPsC9mG7Uk = value;
		}
	}

	public bool IsAligned
	{
		[CompilerGenerated]
		get
		{
			return IZusCxgfbH1;
		}
		[CompilerGenerated]
		set
		{
			IZusCxgfbH1 = value;
		}
	}

	internal static bool eHAmkOwUBquL633aCvEL()
	{
		return eAnC5IwUvW1HM6DrEsJX == null;
	}
}
