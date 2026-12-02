using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairRebarLine : ObservableObject
{
	private bool wAdHp69Jpo8 = true;

	[CompilerGenerated]
	private List<Curve> Uy6HprcAUGa = new List<Curve>();

	[CompilerGenerated]
	private bool CQEHpXGiy7a;

	[CompilerGenerated]
	private bool L8fHp09Lkv0;

	[CompilerGenerated]
	private XYZ IfiHp2aPAEu;

	[CompilerGenerated]
	private XYZ jEQHpfAxDux;

	[CompilerGenerated]
	private int lwHHpIgSNce;

	[CompilerGenerated]
	private double gmfHpy8x13x = 1000.0;

	[CompilerGenerated]
	private XYZ t4xHpSjYrly;

	[CompilerGenerated]
	private XYZ QRrHpW1wPK4;

	[CompilerGenerated]
	private XYZ JA2Hp8By3vi;

	[CompilerGenerated]
	private bool hGsHp52uFW2 = true;

	[CompilerGenerated]
	private bool fKFHpuDrQ18 = true;

	[CompilerGenerated]
	private double? QDAHp1avaof;

	[CompilerGenerated]
	private double? t9VHp7smwZH;

	[CompilerGenerated]
	private bool C2cHpOCKju4;

	[CompilerGenerated]
	private bool O29Hpqf7eGE;

	[CompilerGenerated]
	private string FMxHpgXWc1I;

	private double IcgHpaRDdHA;

	private double X6PHpKqksHB;

	private bool rBfHpEaeHi8;

	private bool njcHp4Qprcc;

	private double? wdyHpo36Hg3;

	private double? hcxHpktJyxo;

	private double? iMfHpAKU2r1;

	private double j2qHpFmBKuq;

	private double u8THpYJXEqa;

	private readonly Dictionary<int, double> YdjHpdMbAJt = new Dictionary<int, double>();

	private readonly Dictionary<int, double> wC9HppwDjpg = new Dictionary<int, double>();

	[CompilerGenerated]
	private int B0iHptYHhuD;

	[CompilerGenerated]
	private string AT6HpzXVYwh;

	[CompilerGenerated]
	private Action PvvHtVE6Eyj;

	private Brush o9eHtn0kigm;

	[CompilerGenerated]
	private Action ruDHtschSP4;

	private static object l7DHwywcMg5TcrIPVsUL;

	public List<Curve> Curves
	{
		[CompilerGenerated]
		get
		{
			return Uy6HprcAUGa;
		}
		[CompilerGenerated]
		set
		{
			Uy6HprcAUGa = value;
		}
	}

	public bool IsTop
	{
		[CompilerGenerated]
		get
		{
			return CQEHpXGiy7a;
		}
		[CompilerGenerated]
		set
		{
			CQEHpXGiy7a = value;
		}
	}

	public bool IsLanding
	{
		[CompilerGenerated]
		get
		{
			return L8fHp09Lkv0;
		}
		[CompilerGenerated]
		set
		{
			L8fHp09Lkv0 = value;
		}
	}

	public XYZ ViewNormal
	{
		[CompilerGenerated]
		get
		{
			return IfiHp2aPAEu;
		}
		[CompilerGenerated]
		set
		{
			IfiHp2aPAEu = value;
		}
	}

	public XYZ ViewUp
	{
		[CompilerGenerated]
		get
		{
			return jEQHpfAxDux;
		}
		[CompilerGenerated]
		set
		{
			jEQHpfAxDux = value;
		}
	}

	public int SectionIndex
	{
		[CompilerGenerated]
		get
		{
			return lwHHpIgSNce;
		}
		[CompilerGenerated]
		set
		{
			lwHHpIgSNce = value;
		}
	}

	public double SectionWidth
	{
		[CompilerGenerated]
		get
		{
			return gmfHpy8x13x;
		}
		[CompilerGenerated]
		set
		{
			gmfHpy8x13x = value;
		}
	}

	public XYZ SectionWidthCenter
	{
		[CompilerGenerated]
		get
		{
			return t4xHpSjYrly;
		}
		[CompilerGenerated]
		set
		{
			t4xHpSjYrly = value;
		}
	}

	public XYZ WidthEdgeStart
	{
		[CompilerGenerated]
		get
		{
			return QRrHpW1wPK4;
		}
		[CompilerGenerated]
		set
		{
			QRrHpW1wPK4 = value;
		}
	}

	public XYZ WidthEdgeEnd
	{
		[CompilerGenerated]
		get
		{
			return JA2Hp8By3vi;
		}
		[CompilerGenerated]
		set
		{
			JA2Hp8By3vi = value;
		}
	}

	public bool HasStartAnchor
	{
		[CompilerGenerated]
		get
		{
			return hGsHp52uFW2;
		}
		[CompilerGenerated]
		set
		{
			hGsHp52uFW2 = value;
		}
	}

	public bool HasEndAnchor
	{
		[CompilerGenerated]
		get
		{
			return fKFHpuDrQ18;
		}
		[CompilerGenerated]
		set
		{
			fKFHpuDrQ18 = value;
		}
	}

	public double? StartSupportAnchorLengthMm
	{
		[CompilerGenerated]
		get
		{
			return QDAHp1avaof;
		}
		[CompilerGenerated]
		set
		{
			QDAHp1avaof = value;
		}
	}

	public double? EndSupportAnchorLengthMm
	{
		[CompilerGenerated]
		get
		{
			return t9VHp7smwZH;
		}
		[CompilerGenerated]
		set
		{
			t9VHp7smwZH = value;
		}
	}

	public bool StartAnchorVerticalDownOnly
	{
		[CompilerGenerated]
		get
		{
			return C2cHpOCKju4;
		}
		[CompilerGenerated]
		set
		{
			C2cHpOCKju4 = value;
		}
	}

	public bool EndAnchorForceDown
	{
		[CompilerGenerated]
		get
		{
			return O29Hpqf7eGE;
		}
		[CompilerGenerated]
		set
		{
			O29Hpqf7eGE = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return FMxHpgXWc1I;
		}
		[CompilerGenerated]
		set
		{
			FMxHpgXWc1I = value;
		}
	}

	public double LenAdjustStart
	{
		get
		{
			return IcgHpaRDdHA;
		}
		set
		{
			IcgHpaRDdHA = value;
			OnPropertyChanged("LenAdjustStart");
			OnChanged?.Invoke();
		}
	}

	public double LenAdjustEnd
	{
		get
		{
			return X6PHpKqksHB;
		}
		set
		{
			X6PHpKqksHB = value;
			OnPropertyChanged("LenAdjustEnd");
			OnChanged?.Invoke();
		}
	}

	public bool BendFlipStart
	{
		get
		{
			return rBfHpEaeHi8;
		}
		set
		{
			rBfHpEaeHi8 = value;
			OnPropertyChanged("BendFlipStart");
			OnChanged?.Invoke();
		}
	}

	public bool BendFlipEnd
	{
		get
		{
			return njcHp4Qprcc;
		}
		set
		{
			njcHp4Qprcc = value;
			OnPropertyChanged("BendFlipEnd");
			OnChanged?.Invoke();
		}
	}

	public double? AnchorLengthOverride
	{
		get
		{
			return wdyHpo36Hg3;
		}
		set
		{
			wdyHpo36Hg3 = value;
			OnPropertyChanged("AnchorLengthOverride");
			OnChanged?.Invoke();
		}
	}

	public double? BendLengthOverride
	{
		get
		{
			return hcxHpktJyxo;
		}
		set
		{
			hcxHpktJyxo = value;
			OnPropertyChanged("BendLengthOverride");
			OnChanged?.Invoke();
		}
	}

	public double? NeoLengthOverride
	{
		get
		{
			return iMfHpAKU2r1;
		}
		set
		{
			iMfHpAKU2r1 = value;
			OnPropertyChanged("NeoLengthOverride");
			OnGeometryChanged?.Invoke();
		}
	}

	public double OffsetRightMm
	{
		get
		{
			return j2qHpFmBKuq;
		}
		set
		{
			j2qHpFmBKuq = value;
			OnPropertyChanged("OffsetRightMm");
			OnPropertyChanged("HasManualOverride");
			OnPropertyChanged("DisplayName");
			OnChanged?.Invoke();
		}
	}

	public double OffsetUpMm
	{
		get
		{
			return u8THpYJXEqa;
		}
		set
		{
			u8THpYJXEqa = value;
			OnPropertyChanged("OffsetUpMm");
			OnPropertyChanged("HasManualOverride");
			OnPropertyChanged("DisplayName");
			OnChanged?.Invoke();
		}
	}

	public IReadOnlyDictionary<int, double> SegmentOffsetsMm => YdjHpdMbAJt;

	[JsonIgnore]
	public IReadOnlyDictionary<int, double> AutoRawOffsetsMm => wC9HppwDjpg;

	public int OrdinalInGroup
	{
		[CompilerGenerated]
		get
		{
			return B0iHptYHhuD;
		}
		[CompilerGenerated]
		set
		{
			B0iHptYHhuD = value;
		}
	}

	public string OverrideKey => $"{SectionIndex}_{((!IsTop) ? "Bot" : "Top")}_{OrdinalInGroup}";

	public bool HasManualOverride
	{
		get
		{
			if (!(Math.Abs(LenAdjustStart) <= 1E-06) || Math.Abs(LenAdjustEnd) > 1E-06 || BendFlipStart || BendFlipEnd || AnchorLengthOverride.HasValue || BendLengthOverride.HasValue || NeoLengthOverride.HasValue || Math.Abs(j2qHpFmBKuq) > 1E-06 || Math.Abs(u8THpYJXEqa) > 1E-06)
			{
				return true;
			}
			return YdjHpdMbAJt.Count > 0;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return wAdHp69Jpo8;
		}
		set
		{
			wAdHp69Jpo8 = value;
			OnPropertyChanged("IsEnabled");
			OnChanged?.Invoke();
		}
	}

	public string CustomName
	{
		[CompilerGenerated]
		get
		{
			return AT6HpzXVYwh;
		}
		[CompilerGenerated]
		set
		{
			AT6HpzXVYwh = value;
		}
	}

	public string Layer
	{
		get
		{
			if (!IsTop)
			{
				return "Dưới";
			}
			return "Trên";
		}
	}

	public string Type
	{
		get
		{
			if (IsLanding)
			{
				return "Chiếu nghỉ";
			}
			return "Bản xiên";
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(CustomName))
			{
				return $"Section {SectionIndex + 1}: {CustomName}" + (HasManualOverride ? " *" : "");
			}
			return $"Section {SectionIndex}: {Type} - {Layer}" + (HasManualOverride ? " *" : "");
		}
	}

	public Action OnChanged
	{
		[CompilerGenerated]
		get
		{
			return PvvHtVE6Eyj;
		}
		[CompilerGenerated]
		set
		{
			PvvHtVE6Eyj = value;
		}
	}

	[JsonIgnore]
	public Brush BarBrush
	{
		get
		{
			return o9eHtn0kigm;
		}
		set
		{
			o9eHtn0kigm = value;
			OnPropertyChanged("BarBrush");
		}
	}

	public Action OnGeometryChanged
	{
		[CompilerGenerated]
		get
		{
			return ruDHtschSP4;
		}
		[CompilerGenerated]
		set
		{
			ruDHtschSP4 = value;
		}
	}

	internal void StRHpTC3pfj()
	{
		wC9HppwDjpg.Clear();
	}

	internal void fmyHp38HxnV(int int_2, double double_5)
	{
		if (Math.Abs(double_5) >= 1E-06)
		{
			wC9HppwDjpg[int_2] = double_5;
		}
		else
		{
			wC9HppwDjpg.Remove(int_2);
		}
	}

	public List<Curve> t0tHpZZmRmE()
	{
		if (wC9HppwDjpg.Count == 0 || Curves == null)
		{
			return Curves;
		}
		return StairCurveHelper.k6THttDdk6s(Curves, wC9HppwDjpg, ViewNormal, ViewUp);
	}

	public double VdWHpP1Ony2(int int_2)
	{
		if (!YdjHpdMbAJt.TryGetValue(int_2, out var value))
		{
			return 0.0;
		}
		return value;
	}

	public void nP9HpRAP1oa(int int_2, double double_5)
	{
		if (int_2 < 0)
		{
			return;
		}
		if (Math.Abs(double_5) >= 0.01)
		{
			if (YdjHpdMbAJt.TryGetValue(int_2, out var value) && Math.Abs(value - double_5) < 0.01)
			{
				return;
			}
			YdjHpdMbAJt[int_2] = double_5;
		}
		else if (!YdjHpdMbAJt.Remove(int_2))
		{
			return;
		}
		OnPropertyChanged("SegmentOffsetsMm");
		OnPropertyChanged("HasManualOverride");
		OnPropertyChanged("DisplayName");
		OnChanged?.Invoke();
	}

	public void qbYHpJsc5i3(double double_5, double double_6)
	{
		if (Math.Abs(j2qHpFmBKuq - double_5) >= 0.01 || !(Math.Abs(u8THpYJXEqa - double_6) < 0.01))
		{
			j2qHpFmBKuq = double_5;
			u8THpYJXEqa = double_6;
			OnPropertyChanged("OffsetRightMm");
			OnPropertyChanged("OffsetUpMm");
			OnPropertyChanged("HasManualOverride");
			OnPropertyChanged("DisplayName");
			OnChanged?.Invoke();
		}
	}

	public XYZ bgXHpDZyJSt()
	{
		if (Math.Abs(j2qHpFmBKuq) >= 1E-06 || !(Math.Abs(u8THpYJXEqa) < 1E-06))
		{
			XYZ xYZ = ViewUp ?? XYZ.BasisZ;
			XYZ source = ViewNormal ?? XYZ.BasisY;
			XYZ xYZ2 = xYZ.CrossProduct(source);
			xYZ2 = ((xYZ2.GetLength() >= 1E-09) ? xYZ2.Normalize() : XYZ.BasisX);
			return (xYZ2 * j2qHpFmBKuq + xYZ.Normalize() * u8THpYJXEqa) / 304.8;
		}
		return XYZ.Zero;
	}

	public double AkKHpbFEVLi(double double_5)
	{
		return wdyHpo36Hg3 ?? double_5;
	}

	public double t2gHpvZ1had(double double_5)
	{
		return wdyHpo36Hg3 ?? StartSupportAnchorLengthMm ?? double_5;
	}

	public double yU5HpBhlZx0(double double_5)
	{
		return wdyHpo36Hg3 ?? EndSupportAnchorLengthMm ?? double_5;
	}

	public double Vb0HpGZEPLt(double double_5)
	{
		return hcxHpktJyxo ?? double_5;
	}

	public double roEHphADNHZ(double double_5)
	{
		return iMfHpAKU2r1 ?? double_5;
	}

	public void tcuHpwU3R1L(StairRebarOverride stairRebarOverride_0)
	{
		IcgHpaRDdHA = stairRebarOverride_0?.LenAdjustStart ?? 0.0;
		X6PHpKqksHB = stairRebarOverride_0?.LenAdjustEnd ?? 0.0;
		rBfHpEaeHi8 = stairRebarOverride_0?.BendFlipStart ?? false;
		njcHp4Qprcc = stairRebarOverride_0?.BendFlipEnd ?? false;
		wdyHpo36Hg3 = stairRebarOverride_0?.AnchorLength;
		hcxHpktJyxo = stairRebarOverride_0?.BendLength;
		iMfHpAKU2r1 = stairRebarOverride_0?.NeoLength;
		j2qHpFmBKuq = stairRebarOverride_0?.OffsetRightMm ?? 0.0;
		u8THpYJXEqa = stairRebarOverride_0?.OffsetUpMm ?? 0.0;
		YdjHpdMbAJt.Clear();
		if (stairRebarOverride_0?.SegmentOffsetsMm != null)
		{
			foreach (KeyValuePair<int, double> item in stairRebarOverride_0.SegmentOffsetsMm)
			{
				YdjHpdMbAJt[item.Key] = item.Value;
			}
		}
		OnPropertyChanged("SegmentOffsetsMm");
		OnPropertyChanged("OffsetRightMm");
		OnPropertyChanged("OffsetUpMm");
		OnPropertyChanged("LenAdjustStart");
		OnPropertyChanged("LenAdjustEnd");
		OnPropertyChanged("BendFlipStart");
		OnPropertyChanged("BendFlipEnd");
		OnPropertyChanged("AnchorLengthOverride");
		OnPropertyChanged("BendLengthOverride");
		OnPropertyChanged("NeoLengthOverride");
		OnPropertyChanged("HasManualOverride");
		OnPropertyChanged("DisplayName");
	}

	public StairRebarOverride CTSHpQHFa2j()
	{
		return new StairRebarOverride
		{
			LenAdjustStart = LenAdjustStart,
			LenAdjustEnd = LenAdjustEnd,
			BendFlipStart = BendFlipStart,
			BendFlipEnd = BendFlipEnd,
			AnchorLength = AnchorLengthOverride,
			BendLength = BendLengthOverride,
			NeoLength = NeoLengthOverride,
			OffsetRightMm = OffsetRightMm,
			OffsetUpMm = OffsetUpMm,
			SegmentOffsetsMm = ((YdjHpdMbAJt.Count <= 0) ? null : new Dictionary<int, double>(YdjHpdMbAJt))
		};
	}

	internal static bool uET7Ubwc9jSx8qULwAFP()
	{
		return l7DHwywcMg5TcrIPVsUL == null;
	}
}
