using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class TitleBlockMetrics : ObservableObject
{
	[CompilerGenerated]
	private ElementId JBxs8bsjAUa = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string Jk3s8v9j3cb = "";

	[CompilerGenerated]
	private string BCTs8Bg6MRE = "";

	[CompilerGenerated]
	private double sJts8GdSMl3 = 420.0;

	[CompilerGenerated]
	private double eVqs8hmGUAn = 297.0;

	[CompilerGenerated]
	private double lEXs8whlvDX = 380.0;

	[CompilerGenerated]
	private double Hshs8Qn2qOu = 267.0;

	[CompilerGenerated]
	private double skjs86XJXbq = 0.045;

	[CompilerGenerated]
	private double SHxs8rhL2ht = 0.145;

	[CompilerGenerated]
	private double rhQs8X3ZgSn = 0.835;

	[CompilerGenerated]
	private double A1Qs80ErldA = 0.955;

	[CompilerGenerated]
	private double PHMs82wXGEi = 0.045;

	[CompilerGenerated]
	private double txZs8ftGAta = 0.145;

	[CompilerGenerated]
	private double P7Es8IGPCfU = 0.835;

	[CompilerGenerated]
	private double Qegs8ytXZBZ = 0.955;

	[CompilerGenerated]
	private bool up8s8S9cuad;

	[CompilerGenerated]
	private bool SWes8WNoEje;

	[CompilerGenerated]
	private readonly List<(double, double, double, double)> Dyks88KSwu0 = new List<(double, double, double, double)>();

	internal static object JaJRu9w92Xx3VR0o31xO;

	public ElementId SymbolId
	{
		[CompilerGenerated]
		get
		{
			return JBxs8bsjAUa;
		}
		[CompilerGenerated]
		set
		{
			JBxs8bsjAUa = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return Jk3s8v9j3cb;
		}
		[CompilerGenerated]
		set
		{
			Jk3s8v9j3cb = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return BCTs8Bg6MRE;
		}
		[CompilerGenerated]
		set
		{
			BCTs8Bg6MRE = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return sJts8GdSMl3;
		}
		[CompilerGenerated]
		set
		{
			sJts8GdSMl3 = value;
		}
	}

	public double HeightMm
	{
		[CompilerGenerated]
		get
		{
			return eVqs8hmGUAn;
		}
		[CompilerGenerated]
		set
		{
			eVqs8hmGUAn = value;
		}
	}

	public double InnerWidthMm
	{
		[CompilerGenerated]
		get
		{
			return lEXs8whlvDX;
		}
		[CompilerGenerated]
		set
		{
			lEXs8whlvDX = value;
		}
	}

	public double InnerHeightMm
	{
		[CompilerGenerated]
		get
		{
			return Hshs8Qn2qOu;
		}
		[CompilerGenerated]
		set
		{
			Hshs8Qn2qOu = value;
		}
	}

	public double InnerMinXRatio
	{
		[CompilerGenerated]
		get
		{
			return skjs86XJXbq;
		}
		[CompilerGenerated]
		set
		{
			skjs86XJXbq = value;
		}
	}

	public double InnerMinYRatio
	{
		[CompilerGenerated]
		get
		{
			return SHxs8rhL2ht;
		}
		[CompilerGenerated]
		set
		{
			SHxs8rhL2ht = value;
		}
	}

	public double InnerMaxXRatio
	{
		[CompilerGenerated]
		get
		{
			return rhQs8X3ZgSn;
		}
		[CompilerGenerated]
		set
		{
			rhQs8X3ZgSn = value;
		}
	}

	public double InnerMaxYRatio
	{
		[CompilerGenerated]
		get
		{
			return A1Qs80ErldA;
		}
		[CompilerGenerated]
		set
		{
			A1Qs80ErldA = value;
		}
	}

	public double DefaultInnerMinXRatio
	{
		[CompilerGenerated]
		get
		{
			return PHMs82wXGEi;
		}
		[CompilerGenerated]
		set
		{
			PHMs82wXGEi = value;
		}
	}

	public double DefaultInnerMinYRatio
	{
		[CompilerGenerated]
		get
		{
			return txZs8ftGAta;
		}
		[CompilerGenerated]
		set
		{
			txZs8ftGAta = value;
		}
	}

	public double DefaultInnerMaxXRatio
	{
		[CompilerGenerated]
		get
		{
			return P7Es8IGPCfU;
		}
		[CompilerGenerated]
		set
		{
			P7Es8IGPCfU = value;
		}
	}

	public double DefaultInnerMaxYRatio
	{
		[CompilerGenerated]
		get
		{
			return Qegs8ytXZBZ;
		}
		[CompilerGenerated]
		set
		{
			Qegs8ytXZBZ = value;
		}
	}

	public bool HasCustomPickedRegion
	{
		[CompilerGenerated]
		get
		{
			return up8s8S9cuad;
		}
		[CompilerGenerated]
		set
		{
			up8s8S9cuad = value;
		}
	}

	public bool IsMetricsMeasured
	{
		[CompilerGenerated]
		get
		{
			return SWes8WNoEje;
		}
		[CompilerGenerated]
		set
		{
			SWes8WNoEje = value;
		}
	}

	public List<(double X1, double Y1, double X2, double Y2)> PreviewLinesMm
	{
		[CompilerGenerated]
		get
		{
			return Dyks88KSwu0;
		}
	}

	public string DisplayName
	{
		get
		{
			if (string.IsNullOrEmpty(FamilyName))
			{
				return TypeName;
			}
			return $"{FamilyName} : {TypeName} ({WidthMm:F0}x{HeightMm:F0}mm)";
		}
	}

	public void Nlxs8D2MhLs()
	{
		OnPropertyChanged("DisplayName");
	}

	internal static bool JhPhSQw9fylJnGPi1BjM()
	{
		return JaJRu9w92Xx3VR0o31xO == null;
	}
}
