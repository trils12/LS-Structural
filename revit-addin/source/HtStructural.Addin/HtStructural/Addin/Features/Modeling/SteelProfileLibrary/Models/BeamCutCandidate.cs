using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

public class BeamCutCandidate
{
	[CompilerGenerated]
	private FamilyInstance HIFlwHghfSx;

	[CompilerGenerated]
	private XYZ QtplwUQxiyP = XYZ.Zero;

	[CompilerGenerated]
	private XYZ jDLlwL8AE7u = XYZ.Zero;

	[CompilerGenerated]
	private double uB9lwC2yKPy;

	[CompilerGenerated]
	private double WXBlwiTfcTH = 1.0;

	[CompilerGenerated]
	private double k2Blweh2mmu;

	[CompilerGenerated]
	private double HfxlwlN2quV = 200.0;

	[CompilerGenerated]
	private double XwAlwMZtejG = 350.0;

	[CompilerGenerated]
	private double trRlw94CGvo;

	[CompilerGenerated]
	private XYZ hnHlwxENvTq = XYZ.BasisX;

	private static object zqfukSQQyIFtyq3I8QB7;

	public FamilyInstance Beam
	{
		[CompilerGenerated]
		get
		{
			return HIFlwHghfSx;
		}
		[CompilerGenerated]
		set
		{
			HIFlwHghfSx = value;
		}
	}

	public ElementId BeamId
	{
		get
		{
			FamilyInstance beam = Beam;
			object obj;
			if (beam == null)
			{
				obj = null;
			}
			else
			{
				obj = beam.Id;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_001b;
			IL_001b:
			return (ElementId)obj;
		}
	}

	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return QtplwUQxiyP;
		}
		[CompilerGenerated]
		set
		{
			QtplwUQxiyP = value;
		}
	}

	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return jDLlwL8AE7u;
		}
		[CompilerGenerated]
		set
		{
			jDLlwL8AE7u = value;
		}
	}

	public XYZ MidPoint => (StartPoint + EndPoint) * 0.5;

	public double T0
	{
		[CompilerGenerated]
		get
		{
			return uB9lwC2yKPy;
		}
		[CompilerGenerated]
		set
		{
			uB9lwC2yKPy = value;
		}
	}

	public double T1
	{
		[CompilerGenerated]
		get
		{
			return WXBlwiTfcTH;
		}
		[CompilerGenerated]
		set
		{
			WXBlwiTfcTH = value;
		}
	}

	public double CutLengthMm
	{
		[CompilerGenerated]
		get
		{
			return k2Blweh2mmu;
		}
		[CompilerGenerated]
		set
		{
			k2Blweh2mmu = value;
		}
	}

	public double BeamWidthMm
	{
		[CompilerGenerated]
		get
		{
			return HfxlwlN2quV;
		}
		[CompilerGenerated]
		set
		{
			HfxlwlN2quV = value;
		}
	}

	public double BeamHeightMm
	{
		[CompilerGenerated]
		get
		{
			return XwAlwMZtejG;
		}
		[CompilerGenerated]
		set
		{
			XwAlwMZtejG = value;
		}
	}

	public double TopZ
	{
		[CompilerGenerated]
		get
		{
			return trRlw94CGvo;
		}
		[CompilerGenerated]
		set
		{
			trRlw94CGvo = value;
		}
	}

	public XYZ Direction
	{
		[CompilerGenerated]
		get
		{
			return hnHlwxENvTq;
		}
		[CompilerGenerated]
		set
		{
			hnHlwxENvTq = value;
		}
	}

	internal static bool pmpK2tQQSmac2r9FlOpa()
	{
		return zqfukSQQyIFtyq3I8QB7 == null;
	}
}
