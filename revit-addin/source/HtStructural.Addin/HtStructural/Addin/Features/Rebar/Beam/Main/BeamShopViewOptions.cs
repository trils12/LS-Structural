using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamShopViewOptions
{
	[CompilerGenerated]
	private double OlXUyaMtk4K = 200.0;

	[CompilerGenerated]
	private double by6UyKOLpfJ = 200.0;

	[CompilerGenerated]
	private double ONfUyEw03F5 = 200.0;

	[CompilerGenerated]
	private double B0hUy4ZaYfM = 300.0;

	[CompilerGenerated]
	private int emxUyo53J9p = 50;

	[CompilerGenerated]
	private string HS9UykXGM4Z = "CHI TIẾT DẦM {Mark}";

	[CompilerGenerated]
	private string KDJUyAWcqCu;

	[CompilerGenerated]
	private double? cOZUyFknUM6;

	[CompilerGenerated]
	private HashSet<string> akrUyYlphDH;

	[CompilerGenerated]
	private bool tM1UydULVNl;

	[CompilerGenerated]
	private bool L2NUypMvNCS;

	[CompilerGenerated]
	private ViewFamilyType KaJUytdcYf3;

	[CompilerGenerated]
	private ViewFamilyType IiXUyzWoU5P;

	[CompilerGenerated]
	private ElementId BWfUSV0oTMZ = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId zigUSnxiNLc = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId LDqUSsTVm7P = ElementId.InvalidElementId;

	[CompilerGenerated]
	private bool oeJUSHm3AiQ = true;

	internal static object NK0yHqwGY9qOkn3g9Qoc;

	public double McdOffsetTop
	{
		[CompilerGenerated]
		get
		{
			return OlXUyaMtk4K;
		}
		[CompilerGenerated]
		set
		{
			OlXUyaMtk4K = value;
		}
	}

	public double McdOffsetBottom
	{
		[CompilerGenerated]
		get
		{
			return by6UyKOLpfJ;
		}
		[CompilerGenerated]
		set
		{
			by6UyKOLpfJ = value;
		}
	}

	public double McdOffsetSide
	{
		[CompilerGenerated]
		get
		{
			return ONfUyEw03F5;
		}
		[CompilerGenerated]
		set
		{
			ONfUyEw03F5 = value;
		}
	}

	public double McdFarClipOffset
	{
		[CompilerGenerated]
		get
		{
			return B0hUy4ZaYfM;
		}
		[CompilerGenerated]
		set
		{
			B0hUy4ZaYfM = value;
		}
	}

	public int ScaleMCD
	{
		[CompilerGenerated]
		get
		{
			return emxUyo53J9p;
		}
		[CompilerGenerated]
		set
		{
			emxUyo53J9p = value;
		}
	}

	public string NamingRule
	{
		[CompilerGenerated]
		get
		{
			return HS9UykXGM4Z;
		}
		[CompilerGenerated]
		set
		{
			HS9UykXGM4Z = value;
		}
	}

	public string GroupMarkOverride
	{
		[CompilerGenerated]
		get
		{
			return KDJUyAWcqCu;
		}
		[CompilerGenerated]
		set
		{
			KDJUyAWcqCu = value;
		}
	}

	public double? BeamWidthOverride
	{
		[CompilerGenerated]
		get
		{
			return cOZUyFknUM6;
		}
		[CompilerGenerated]
		set
		{
			cOZUyFknUM6 = value;
		}
	}

	public HashSet<string> ExistingViewNames
	{
		[CompilerGenerated]
		get
		{
			return akrUyYlphDH;
		}
		[CompilerGenerated]
		set
		{
			akrUyYlphDH = value;
		}
	}

	public bool ReverseMcdX
	{
		[CompilerGenerated]
		get
		{
			return tM1UydULVNl;
		}
		[CompilerGenerated]
		set
		{
			tM1UydULVNl = value;
		}
	}

	public bool ReverseMcdY
	{
		[CompilerGenerated]
		get
		{
			return L2NUypMvNCS;
		}
		[CompilerGenerated]
		set
		{
			L2NUypMvNCS = value;
		}
	}

	public ViewFamilyType SelectedViewTypeX
	{
		[CompilerGenerated]
		get
		{
			return KaJUytdcYf3;
		}
		[CompilerGenerated]
		set
		{
			KaJUytdcYf3 = value;
		}
	}

	public ViewFamilyType SelectedViewTypeY
	{
		[CompilerGenerated]
		get
		{
			return IiXUyzWoU5P;
		}
		[CompilerGenerated]
		set
		{
			IiXUyzWoU5P = value;
		}
	}

	public ElementId McdViewTemplateId
	{
		[CompilerGenerated]
		get
		{
			return BWfUSV0oTMZ;
		}
		[CompilerGenerated]
		set
		{
			BWfUSV0oTMZ = value;
		}
	}

	public ElementId McdViewTemplateIdX
	{
		[CompilerGenerated]
		get
		{
			return zigUSnxiNLc;
		}
		[CompilerGenerated]
		set
		{
			zigUSnxiNLc = value;
		}
	}

	public ElementId McdViewTemplateIdY
	{
		[CompilerGenerated]
		get
		{
			return LDqUSsTVm7P;
		}
		[CompilerGenerated]
		set
		{
			LDqUSsTVm7P = value;
		}
	}

	public bool ApplyViewTemplate
	{
		[CompilerGenerated]
		get
		{
			return oeJUSHm3AiQ;
		}
		[CompilerGenerated]
		set
		{
			oeJUSHm3AiQ = value;
		}
	}

	internal static bool U8f8VKwGdQ0O07QKTCH9()
	{
		return NK0yHqwGY9qOkn3g9Qoc == null;
	}
}
