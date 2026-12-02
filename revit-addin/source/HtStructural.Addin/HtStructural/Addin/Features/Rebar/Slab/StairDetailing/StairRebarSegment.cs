using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.ViewModels;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairRebarSegment : ObservableObject
{
	[CompilerGenerated]
	private int D00Ht5Ucl37;

	[CompilerGenerated]
	private string r8RHtuEDMJH;

	[CompilerGenerated]
	private bool ilmHt1DjQBa;

	[CompilerGenerated]
	private Curve iJxHt7TMMOh;

	[CompilerGenerated]
	private string E8pHtO3fsFI;

	private bool fLSHtqUYU3B = true;

	[CompilerGenerated]
	private bool pkHHtgNu4du;

	[CompilerGenerated]
	private LandingLinkKind j8fHta2VAGn;

	[CompilerGenerated]
	private int koTHtKbcvhW = -1;

	[CompilerGenerated]
	private string bbVHtETfxoA = "";

	[CompilerGenerated]
	private string wY6Ht4Jy4mT = "Không dùng chung với vế khác";

	[CompilerGenerated]
	private StairDirectionRange nbmHtolYMLh;

	private double M1oHtko9ZL1;

	private double nyEHtAaVptK;

	[CompilerGenerated]
	private Action jeWHtFGfpNy;

	internal static object WF7VsRwcvyWwrDdNoyqW;

	public int SectionIndex
	{
		[CompilerGenerated]
		get
		{
			return D00Ht5Ucl37;
		}
		[CompilerGenerated]
		set
		{
			D00Ht5Ucl37 = value;
		}
	}

	public string SegmentType
	{
		[CompilerGenerated]
		get
		{
			return r8RHtuEDMJH;
		}
		[CompilerGenerated]
		set
		{
			r8RHtuEDMJH = value;
		}
	}

	public bool IsTop
	{
		[CompilerGenerated]
		get
		{
			return ilmHt1DjQBa;
		}
		[CompilerGenerated]
		set
		{
			ilmHt1DjQBa = value;
		}
	}

	public Curve ReferenceCurve
	{
		[CompilerGenerated]
		get
		{
			return iJxHt7TMMOh;
		}
		[CompilerGenerated]
		set
		{
			iJxHt7TMMOh = value;
		}
	}

	public string SegmentName => SegmentType;

	public string Layer
	{
		get
		{
			if (IsTop)
			{
				return "Trên";
			}
			return "Dưới";
		}
	}

	public string UniqueKey => $"{SectionIndex}_{SegmentType}_{(IsTop ? "Top" : "Bot")}";

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return E8pHtO3fsFI;
		}
		[CompilerGenerated]
		set
		{
			E8pHtO3fsFI = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return fLSHtqUYU3B;
		}
		set
		{
			if (fLSHtqUYU3B != value)
			{
				fLSHtqUYU3B = value;
				IsUserOverridden = true;
				OnPropertyChanged("IsEnabled");
				OnPropertyChanged("IsUserOverridden");
				OnPropertyChanged("LinkDisplay");
				OnChanged?.Invoke();
			}
		}
	}

	public bool IsUserOverridden
	{
		[CompilerGenerated]
		get
		{
			return pkHHtgNu4du;
		}
		[CompilerGenerated]
		private set
		{
			pkHHtgNu4du = value;
		}
	}

	public LandingLinkKind LinkKind
	{
		[CompilerGenerated]
		get
		{
			return j8fHta2VAGn;
		}
		[CompilerGenerated]
		private set
		{
			j8fHta2VAGn = value;
		}
	}

	public int LinkedSectionIndex
	{
		[CompilerGenerated]
		get
		{
			return koTHtKbcvhW;
		}
		[CompilerGenerated]
		private set
		{
			koTHtKbcvhW = value;
		}
	}

	public string LinkNote
	{
		[CompilerGenerated]
		get
		{
			return bbVHtETfxoA;
		}
		[CompilerGenerated]
		private set
		{
			bbVHtETfxoA = value;
		}
	}

	public string LinkTooltip
	{
		[CompilerGenerated]
		get
		{
			return wY6Ht4Jy4mT;
		}
		[CompilerGenerated]
		private set
		{
			wY6Ht4Jy4mT = value;
		}
	}

	public string LinkDisplay
	{
		get
		{
			if (string.IsNullOrEmpty(LinkNote))
			{
				if (!IsUserOverridden)
				{
					return "";
				}
				return "tay";
			}
			return LinkNote + ((!IsUserOverridden) ? "" : " *");
		}
	}

	public bool IsLinked => LinkKind != LandingLinkKind.None;

	[JsonIgnore]
	internal StairDirectionRange MergedSpan
	{
		[CompilerGenerated]
		get
		{
			return nbmHtolYMLh;
		}
		[CompilerGenerated]
		set
		{
			nbmHtolYMLh = value;
		}
	}

	public double TrimStartMm
	{
		get
		{
			return M1oHtko9ZL1;
		}
		set
		{
			M1oHtko9ZL1 = Math.Max(0.0, value);
			OnPropertyChanged("TrimStartMm");
			OnPropertyChanged("HasTrim");
			OnChanged?.Invoke();
		}
	}

	public double TrimEndMm
	{
		get
		{
			return nyEHtAaVptK;
		}
		set
		{
			nyEHtAaVptK = Math.Max(0.0, value);
			OnPropertyChanged("TrimEndMm");
			OnPropertyChanged("HasTrim");
			OnChanged?.Invoke();
		}
	}

	public bool HasTrim
	{
		get
		{
			if (!(M1oHtko9ZL1 <= 1E-06))
			{
				return true;
			}
			return nyEHtAaVptK > 1E-06;
		}
	}

	[JsonIgnore]
	public Action OnChanged
	{
		[CompilerGenerated]
		get
		{
			return jeWHtFGfpNy;
		}
		[CompilerGenerated]
		set
		{
			jeWHtFGfpNy = value;
		}
	}

	internal void lO2Ht2HLiwa(double double_2, double double_3)
	{
		double_2 = Math.Max(0.0, double_2);
		double_3 = Math.Max(0.0, double_3);
		if (Math.Abs(M1oHtko9ZL1 - double_2) >= 0.01 || !(Math.Abs(nyEHtAaVptK - double_3) < 0.01))
		{
			M1oHtko9ZL1 = double_2;
			nyEHtAaVptK = double_3;
			OnPropertyChanged("TrimStartMm");
			OnPropertyChanged("TrimEndMm");
			OnPropertyChanged("HasTrim");
			OnChanged?.Invoke();
		}
	}

	internal bool FcuHtfkOy1Y(Curve curve_1, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = curve_1.GetEndPoint(0);
		xyz_1 = curve_1.GetEndPoint(1);
		double num = xyz_0.DistanceTo(xyz_1);
		if (num >= 1E-06)
		{
			XYZ xYZ = (xyz_1 - xyz_0) / num;
			double num2 = M1oHtko9ZL1 / 304.8;
			double num3 = num - nyEHtAaVptK / 304.8;
			if (num3 - num2 >= 0.09842519685039369)
			{
				XYZ xYZ2 = xyz_0 + xYZ * num2;
				xyz_1 = xyz_0 + xYZ * num3;
				xyz_0 = xYZ2;
				return true;
			}
			return false;
		}
		return false;
	}

	internal void qAXHtISEqbk()
	{
		LinkKind = LandingLinkKind.None;
		LinkedSectionIndex = -1;
		LinkNote = "";
		LinkTooltip = "Không dùng chung với vế khác";
		MergedSpan = null;
		FVWHt83T37w();
	}

	internal void oBnHtyASa8u(LandingLinkKind landingLinkKind_1, int int_2, string string_4, string string_5)
	{
		LinkKind = landingLinkKind_1;
		LinkedSectionIndex = int_2;
		LinkNote = string_4 ?? "";
		LinkTooltip = string_5 ?? "";
		FVWHt83T37w();
	}

	internal void UhjHtSBbItr(bool bool_3)
	{
		if (fLSHtqUYU3B != bool_3)
		{
			fLSHtqUYU3B = bool_3;
			OnPropertyChanged("IsEnabled");
		}
	}

	internal void Eh2HtWoStSv()
	{
		IsUserOverridden = false;
		OnPropertyChanged("IsUserOverridden");
		OnPropertyChanged("LinkDisplay");
	}

	private void FVWHt83T37w()
	{
		OnPropertyChanged("LinkKind");
		OnPropertyChanged("LinkNote");
		OnPropertyChanged("LinkTooltip");
		OnPropertyChanged("LinkDisplay");
		OnPropertyChanged("IsLinked");
	}

	internal static bool xisMmJwcB7tIF1ATj8BT()
	{
		return WF7VsRwcvyWwrDdNoyqW == null;
	}
}
