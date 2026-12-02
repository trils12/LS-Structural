using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamGroupModel : ObservableObject
{
	[CompilerGenerated]
	private int TjinbaHUySJ;

	[CompilerGenerated]
	private string clRnbKwa49A;

	[CompilerGenerated]
	private string hZTnbEM8RlF;

	[CompilerGenerated]
	private double EOnnb4HLnct;

	[CompilerGenerated]
	private double djtnboLU2X1;

	[CompilerGenerated]
	private double lsbnbkTxlo0 = 25.0;

	[CompilerGenerated]
	private string xLtnbA3uxbl = "Unknown";

	[CompilerGenerated]
	private List<BeamSpanModel> FqLnbFfshEf = new List<BeamSpanModel>();

	[CompilerGenerated]
	private List<string> unZnbYH9qP5 = new List<string>();

	[CompilerGenerated]
	private ObservableCollection<RebarSetModel> akYnbdsBkhi = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private ObservableCollection<BeamStructuralStirrupModel> SAOnbpso5kw = new ObservableCollection<BeamStructuralStirrupModel>();

	[CompilerGenerated]
	private List<SecondaryBeamInfo> egFnbtb2Zmn = new List<SecondaryBeamInfo>();

	[CompilerGenerated]
	private List<double> S5anbz07W6H = new List<double>();

	[CompilerGenerated]
	private List<BeamSpanModel> pFRnvV10roE;

	[CompilerGenerated]
	private List<string> r4mnvnbrODb;

	[CompilerGenerated]
	private bool BdBnvs9BClS;

	private bool mZanvHNFdG2;

	private double? xdinvUU46Ch;

	private double zHbnvLs5iNn;

	private BeamShopDetailMode dYlnvCNNgOt;

	private bool AEgnvivvmhU = true;

	private string SHwnveVOGdN = "";

	private string f1OnvlmKr0n = "";

	private bool A1pnvMy5qhj;

	private bool sVBnv9TGGx8;

	private string uc1nvxJSea5 = "";

	private int CCDnvm2wdJ5 = 1;

	private bool mxlnvjAISIJ;

	[CompilerGenerated]
	private Element iLynvNg4lXl;

	[CompilerGenerated]
	private List<ElementId> KsgnvcINXMw = new List<ElementId>();

	[CompilerGenerated]
	private bool PPsnvTWTgte;

	[CompilerGenerated]
	private bool icenv3Yqp7d;

	[CompilerGenerated]
	private double mmhnvZPKI5m;

	private static object KevrJFhkWqY2aWahvOaW;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return TjinbaHUySJ;
		}
		[CompilerGenerated]
		set
		{
			TjinbaHUySJ = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return clRnbKwa49A;
		}
		[CompilerGenerated]
		set
		{
			clRnbKwa49A = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return hZTnbEM8RlF;
		}
		[CompilerGenerated]
		set
		{
			hZTnbEM8RlF = value;
		}
	}

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return EOnnb4HLnct;
		}
		[CompilerGenerated]
		set
		{
			EOnnb4HLnct = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return djtnboLU2X1;
		}
		[CompilerGenerated]
		set
		{
			djtnboLU2X1 = value;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return lsbnbkTxlo0;
		}
		[CompilerGenerated]
		set
		{
			lsbnbkTxlo0 = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return xLtnbA3uxbl;
		}
		[CompilerGenerated]
		set
		{
			xLtnbA3uxbl = value;
		}
	}

	public List<BeamSpanModel> Spans
	{
		[CompilerGenerated]
		get
		{
			return FqLnbFfshEf;
		}
		[CompilerGenerated]
		set
		{
			FqLnbFfshEf = value;
		}
	}

	public List<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return unZnbYH9qP5;
		}
		[CompilerGenerated]
		set
		{
			unZnbYH9qP5 = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarSets
	{
		[CompilerGenerated]
		get
		{
			return akYnbdsBkhi;
		}
		[CompilerGenerated]
		set
		{
			akYnbdsBkhi = value;
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList
	{
		[CompilerGenerated]
		get
		{
			return SAOnbpso5kw;
		}
		[CompilerGenerated]
		set
		{
			SAOnbpso5kw = value;
		}
	}

	public List<SecondaryBeamInfo> SecondaryBeams
	{
		[CompilerGenerated]
		get
		{
			return egFnbtb2Zmn;
		}
		[CompilerGenerated]
		set
		{
			egFnbtb2Zmn = value;
		}
	}

	public List<double> MergedSupportParams
	{
		[CompilerGenerated]
		get
		{
			return S5anbz07W6H;
		}
		[CompilerGenerated]
		set
		{
			S5anbz07W6H = value;
		}
	}

	public List<BeamSpanModel> OriginalSpans
	{
		[CompilerGenerated]
		get
		{
			return pFRnvV10roE;
		}
		[CompilerGenerated]
		set
		{
			pFRnvV10roE = value;
		}
	}

	public List<string> OriginalSupportLabels
	{
		[CompilerGenerated]
		get
		{
			return r4mnvnbrODb;
		}
		[CompilerGenerated]
		set
		{
			r4mnvnbrODb = value;
		}
	}

	public bool SecondaryBeamsMergedInShop
	{
		[CompilerGenerated]
		get
		{
			return BdBnvs9BClS;
		}
		[CompilerGenerated]
		set
		{
			BdBnvs9BClS = value;
		}
	}

	public bool IsSpanReversed
	{
		get
		{
			return mZanvHNFdG2;
		}
		set
		{
			if (mZanvHNFdG2 != value)
			{
				mZanvHNFdG2 = value;
				OnPropertyChanged("IsSpanReversed");
			}
		}
	}

	public double? CustomOuterLengthMm
	{
		get
		{
			return xdinvUU46Ch;
		}
		set
		{
			double? num = ((value.HasValue && !(value.Value <= 10.0)) ? new double?(Math.Round(value.Value)) : ((double?)null));
			if (xdinvUU46Ch != num)
			{
				xdinvUU46Ch = num;
				OnPropertyChanged("CustomOuterLengthMm");
				OnPropertyChanged("HasCustomOuterLength");
				OnPropertyChanged("EffectiveOuterLengthMm");
				OnPropertyChanged("DisplayOuterLengthText");
				OnPropertyChanged("DisplayOuterLengthForeground");
			}
		}
	}

	public double AutoOuterLengthMm
	{
		get
		{
			return zHbnvLs5iNn;
		}
		set
		{
			double num = ((value <= 10.0) ? 0.0 : Math.Round(value));
			if (Math.Abs(zHbnvLs5iNn - num) > 0.5)
			{
				zHbnvLs5iNn = num;
				OnPropertyChanged("AutoOuterLengthMm");
				OnPropertyChanged("EffectiveOuterLengthMm");
				OnPropertyChanged("DisplayOuterLengthText");
			}
		}
	}

	public bool HasCustomOuterLength
	{
		get
		{
			if (!xdinvUU46Ch.HasValue)
			{
				return false;
			}
			return xdinvUU46Ch.Value > 10.0;
		}
	}

	public double EffectiveOuterLengthMm
	{
		get
		{
			if (HasCustomOuterLength)
			{
				return xdinvUU46Ch.Value;
			}
			if (zHbnvLs5iNn <= 10.0)
			{
				return BFknb5dhfK1();
			}
			return zHbnvLs5iNn;
		}
	}

	public string DisplayOuterLengthText
	{
		get
		{
			double effectiveOuterLengthMm = EffectiveOuterLengthMm;
			if (!(effectiveOuterLengthMm <= 10.0))
			{
				return Math.Round(effectiveOuterLengthMm).ToString("0", CultureInfo.InvariantCulture);
			}
			return "";
		}
		set
		{
			string text = (value ?? "").Trim();
			if (string.IsNullOrEmpty(text))
			{
				CustomOuterLengthMm = null;
				return;
			}
			bool flag = false;
			if (!text.EndsWith("m", StringComparison.OrdinalIgnoreCase) || text.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
			{
				if (text.EndsWith("mm", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - 2).Trim();
				}
			}
			else
			{
				flag = true;
				text = text.Substring(0, text.Length - 1).Trim();
			}
			text = text.Replace(",", ".").Replace(" ", "");
			if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && result > 0.0)
			{
				double num = (flag ? (result * 1000.0) : result);
				if (num > 10.0)
				{
					double num2 = ((zHbnvLs5iNn <= 10.0) ? BFknb5dhfK1() : zHbnvLs5iNn);
					if (!(num2 > 10.0) || !(Math.Abs(num - num2) < 1.0))
					{
						CustomOuterLengthMm = Math.Round(num);
					}
					else
					{
						CustomOuterLengthMm = null;
					}
				}
			}
			else
			{
				OnPropertyChanged("DisplayOuterLengthText");
			}
		}
	}

	public string DisplayOuterLengthForeground
	{
		get
		{
			if (!HasCustomOuterLength)
			{
				return "#93A1B2";
			}
			return "#D4B475";
		}
	}

	public BeamShopDetailMode ShopDetailMode
	{
		get
		{
			return dYlnvCNNgOt;
		}
		set
		{
			if (dYlnvCNNgOt != value)
			{
				dYlnvCNNgOt = value;
				OnPropertyChanged("ShopDetailMode");
				OnPropertyChanged("ShopDetailModeShortText");
				OnPropertyChanged("ShopDetailModeBadgeBg");
				OnPropertyChanged("ShopDetailModeBadgeFg");
			}
		}
	}

	public string ShopDetailModeShortText
	{
		get
		{
			if (dYlnvCNNgOt == BeamShopDetailMode.McnOnly)
			{
				return "Chỉ MCN";
			}
			if (dYlnvCNNgOt == BeamShopDetailMode.None)
			{
				return "Bỏ qua";
			}
			return "MCD+MCN";
		}
	}

	public string ShopDetailModeBadgeBg
	{
		get
		{
			if (dYlnvCNNgOt == BeamShopDetailMode.McnOnly)
			{
				return "#3A2E18";
			}
			if (dYlnvCNNgOt == BeamShopDetailMode.None)
			{
				return "#252834";
			}
			return "#1A3848";
		}
	}

	public string ShopDetailModeBadgeFg
	{
		get
		{
			if (dYlnvCNNgOt == BeamShopDetailMode.McnOnly)
			{
				return "#FFB74D";
			}
			if (dYlnvCNNgOt == BeamShopDetailMode.None)
			{
				return "#7C8498";
			}
			return "#4FC3F7";
		}
	}

	public bool IsSelectedForDrawing
	{
		get
		{
			return AEgnvivvmhU;
		}
		set
		{
			if (AEgnvivvmhU != value)
			{
				AEgnvivvmhU = value;
				OnPropertyChanged("IsSelectedForDrawing");
			}
		}
	}

	public string BoundSheetNumber
	{
		get
		{
			return SHwnveVOGdN;
		}
		set
		{
			string text = value ?? "";
			if (!string.Equals(SHwnveVOGdN, text, StringComparison.Ordinal))
			{
				SHwnveVOGdN = text;
				OnPropertyChanged("BoundSheetNumber");
				GODnbqrXFZG();
			}
		}
	}

	public string BoundSheetUniqueId
	{
		get
		{
			return f1OnvlmKr0n;
		}
		set
		{
			string b = value ?? "";
			if (!string.Equals(f1OnvlmKr0n, b, StringComparison.Ordinal))
			{
				f1OnvlmKr0n = b;
				OnPropertyChanged("BoundSheetUniqueId");
				GODnbqrXFZG();
			}
		}
	}

	public bool HasBoundSheet
	{
		get
		{
			return A1pnvMy5qhj;
		}
		set
		{
			if (A1pnvMy5qhj != value)
			{
				A1pnvMy5qhj = value;
				OnPropertyChanged("HasBoundSheet");
				GODnbqrXFZG();
			}
		}
	}

	public bool IsSheetOutOfSync
	{
		get
		{
			return sVBnv9TGGx8;
		}
		set
		{
			if (sVBnv9TGGx8 != value)
			{
				sVBnv9TGGx8 = value;
				OnPropertyChanged("IsSheetOutOfSync");
				GODnbqrXFZG();
			}
		}
	}

	public string SheetSyncBadgeText
	{
		get
		{
			if (!HasBoundSheet)
			{
				return "";
			}
			string text = ((!string.IsNullOrWhiteSpace(BoundSheetNumber)) ? BoundSheetNumber.Trim() : "Sheet");
			if (!IsSheetOutOfSync)
			{
				return text;
			}
			return text + " • Sửa";
		}
	}

	public string SheetSyncBadgeBg
	{
		get
		{
			if (HasBoundSheet)
			{
				if (!IsSheetOutOfSync)
				{
					return "#1B3B2B";
				}
				return "#3D2C12";
			}
			return "#282A34";
		}
	}

	public string SheetSyncBadgeFg
	{
		get
		{
			if (!HasBoundSheet)
			{
				return "#9BA8C0";
			}
			if (!IsSheetOutOfSync)
			{
				return "#69F0AE";
			}
			return "#FFB74D";
		}
	}

	public string SheetSyncTooltip
	{
		get
		{
			string text;
			if (!HasBoundSheet)
			{
				text = "Chưa xuất lên Sheet Revit 2D";
			}
			else
			{
				string text2 = (string.IsNullOrWhiteSpace(BoundSheetNumber) ? "(không rõ số)" : BoundSheetNumber.Trim());
				text = (IsSheetOutOfSync ? ("Sheet " + text2 + ": Dữ liệu dầm/thép đã thay đổi, cần nhấn 'Cập nhật Sheet'") : ("Đã đồng bộ với Sheet " + text2));
			}
			if (string.IsNullOrWhiteSpace(uc1nvxJSea5))
			{
				return text;
			}
			return text + "\n" + uc1nvxJSea5;
		}
	}

	public int RepresentativeCount
	{
		get
		{
			return CCDnvm2wdJ5;
		}
		set
		{
			int num = Math.Max(1, value);
			if (CCDnvm2wdJ5 != num)
			{
				CCDnvm2wdJ5 = num;
				OnPropertyChanged("RepresentativeCount");
				OnPropertyChanged("RepresentativeCountText");
				OnPropertyChanged("HasMultipleRepresentatives");
			}
		}
	}

	public string RepresentativeCountText => $"({CCDnvm2wdJ5} CK)";

	public bool HasMultipleRepresentatives => CCDnvm2wdJ5 > 1;

	public string SectionDisplayText => $"{Math.Round(BeamWidth):0}x{Math.Round(BeamHeight):0}";

	public string SpanCountDisplayText => $"{Spans?.Count ?? 0}N";

	public string SupportSummaryText
	{
		get
		{
			if (Spans == null || Spans.Count == 0)
			{
				return "Gối Cột";
			}
			if (!Spans.Any((BeamSpanModel s) =>
			{
				if (s == null)
				{
					return false;
				}
				if (!(s.LeftSupportWidth <= 1.0) && s.LeftSupportType != BeamDetailSupportType.Beam && s.LeftSupportType != BeamDetailSupportType.Cantilever)
				{
					return true;
				}
				return !(s.RightSupportWidth <= 1.0) && s.RightSupportType != BeamDetailSupportType.Beam && s.RightSupportType != BeamDetailSupportType.Cantilever;
			}))
			{
				return "Gối Dầm";
			}
			return "Gối Cột/Vách";
		}
	}

	public bool IsSelected
	{
		get
		{
			return mxlnvjAISIJ;
		}
		set
		{
			mxlnvjAISIJ = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public Element HostElement
	{
		[CompilerGenerated]
		get
		{
			return iLynvNg4lXl;
		}
		[CompilerGenerated]
		set
		{
			iLynvNg4lXl = value;
		}
	}

	public List<ElementId> BeamElementIds
	{
		[CompilerGenerated]
		get
		{
			return KsgnvcINXMw;
		}
		[CompilerGenerated]
		set
		{
			KsgnvcINXMw = value;
		}
	}

	public bool IsCurved
	{
		[CompilerGenerated]
		get
		{
			return PPsnvTWTgte;
		}
		[CompilerGenerated]
		set
		{
			PPsnvTWTgte = value;
		}
	}

	public bool IsSpline
	{
		[CompilerGenerated]
		get
		{
			return icenv3Yqp7d;
		}
		[CompilerGenerated]
		set
		{
			icenv3Yqp7d = value;
		}
	}

	public double ArcRadiusMm
	{
		[CompilerGenerated]
		get
		{
			return mmhnvZPKI5m;
		}
		[CompilerGenerated]
		set
		{
			mmhnvZPKI5m = value;
		}
	}

	private double BFknb5dhfK1()
	{
		if (Spans == null || Spans.Count == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		foreach (BeamSpanModel span in Spans)
		{
			if (span != null && span.Length > 0.0)
			{
				num += span.Length;
			}
		}
		double num2 = Math.Max(0.0, Spans[0]?.LeftSupportWidth ?? 0.0) * 0.5;
		double num3 = Math.Max(0.0, Spans[Spans.Count - 1]?.RightSupportWidth ?? 0.0) * 0.5;
		return Math.Round(num + num2 + num3);
	}

	public void eAUnbu0d0oI()
	{
		if (OriginalSpans == null && Spans != null && Spans.Count > 0)
		{
			OriginalSpans = Spans.Select(iCpnb7fMSl3).ToList();
			OriginalSupportLabels = ((SupportLabels != null) ? new List<string>(SupportLabels) : new List<string>());
		}
	}

	public void RtUnb1Thv0Z()
	{
		if (OriginalSpans != null && OriginalSpans.Count > 0)
		{
			Spans = OriginalSpans.Select(iCpnb7fMSl3).ToList();
			SupportLabels = ((OriginalSupportLabels == null) ? new List<string>() : new List<string>(OriginalSupportLabels));
			MergedSupportParams?.Clear();
			SecondaryBeams?.Clear();
			SecondaryBeamsMergedInShop = false;
		}
	}

	private static BeamSpanModel iCpnb7fMSl3(BeamSpanModel beamSpanModel_0)
	{
		if (beamSpanModel_0 == null)
		{
			return null;
		}
		return new BeamSpanModel
		{
			Index = beamSpanModel_0.Index,
			BeamElement = beamSpanModel_0.BeamElement,
			StartPoint = beamSpanModel_0.StartPoint,
			EndPoint = beamSpanModel_0.EndPoint,
			Mark = beamSpanModel_0.Mark,
			LeftSupportWidth = beamSpanModel_0.LeftSupportWidth,
			RightSupportWidth = beamSpanModel_0.RightSupportWidth,
			LeftSupportHeight = beamSpanModel_0.LeftSupportHeight,
			RightSupportHeight = beamSpanModel_0.RightSupportHeight,
			DrawLeftSupportWidth = beamSpanModel_0.DrawLeftSupportWidth,
			DrawRightSupportWidth = beamSpanModel_0.DrawRightSupportWidth,
			LeftSupportType = beamSpanModel_0.LeftSupportType,
			RightSupportType = beamSpanModel_0.RightSupportType,
			LeftTopColumnWidth = beamSpanModel_0.LeftTopColumnWidth,
			RightTopColumnWidth = beamSpanModel_0.RightTopColumnWidth,
			LeftTopColumnOffset = beamSpanModel_0.LeftTopColumnOffset,
			RightTopColumnOffset = beamSpanModel_0.RightTopColumnOffset,
			LeftSupportSectionWidth = beamSpanModel_0.LeftSupportSectionWidth,
			RightSupportSectionWidth = beamSpanModel_0.RightSupportSectionWidth,
			LeftSupportSectionHeight = beamSpanModel_0.LeftSupportSectionHeight,
			RightSupportSectionHeight = beamSpanModel_0.RightSupportSectionHeight,
			Width = beamSpanModel_0.Width,
			Height = beamSpanModel_0.Height,
			Length = beamSpanModel_0.Length,
			DrawX = beamSpanModel_0.DrawX,
			DrawWidth = beamSpanModel_0.DrawWidth,
			AdditionalBeamElements = ((beamSpanModel_0.AdditionalBeamElements != null) ? new List<Element>(beamSpanModel_0.AdditionalBeamElements) : new List<Element>()),
			VirtualSupports = ((beamSpanModel_0.VirtualSupports != null) ? new List<BeamSectionChangePoint>(beamSpanModel_0.VirtualSupports) : new List<BeamSectionChangePoint>()),
			DropInfos = ((beamSpanModel_0.DropInfos == null) ? new List<BeamDropInfo>() : new List<BeamDropInfo>(beamSpanModel_0.DropInfos)),
			IsCurved = beamSpanModel_0.IsCurved,
			IsSpline = beamSpanModel_0.IsSpline,
			ArcRadiusMm = beamSpanModel_0.ArcRadiusMm,
			SweepAngleDeg = beamSpanModel_0.SweepAngleDeg,
			ArcCenterFt = beamSpanModel_0.ArcCenterFt,
			PlanTessellatedPointsFt = ((beamSpanModel_0.PlanTessellatedPointsFt == null) ? new List<XYZ>() : new List<XYZ>(beamSpanModel_0.PlanTessellatedPointsFt)),
			SpanCenterlineCurvesFt = ((beamSpanModel_0.SpanCenterlineCurvesFt != null) ? new List<Curve>(beamSpanModel_0.SpanCenterlineCurvesFt) : new List<Curve>())
		};
	}

	public void KKnnbO6SdrQ(string string_6, string string_7, bool bool_8, bool bool_9, string string_8 = "")
	{
		bool num = !string.Equals(SHwnveVOGdN, string_6 ?? "", StringComparison.Ordinal) || !string.Equals(f1OnvlmKr0n, string_7 ?? "", StringComparison.Ordinal) || A1pnvMy5qhj != bool_8 || sVBnv9TGGx8 != bool_9 || !string.Equals(uc1nvxJSea5, string_8 ?? "", StringComparison.Ordinal);
		SHwnveVOGdN = string_6 ?? "";
		f1OnvlmKr0n = string_7 ?? "";
		A1pnvMy5qhj = bool_8;
		sVBnv9TGGx8 = bool_9;
		uc1nvxJSea5 = string_8 ?? "";
		if (num)
		{
			OnPropertyChanged("BoundSheetNumber");
			OnPropertyChanged("BoundSheetUniqueId");
			OnPropertyChanged("HasBoundSheet");
			OnPropertyChanged("IsSheetOutOfSync");
			GODnbqrXFZG();
		}
	}

	private void GODnbqrXFZG()
	{
		OnPropertyChanged("SheetSyncBadgeText");
		OnPropertyChanged("SheetSyncBadgeBg");
		OnPropertyChanged("SheetSyncBadgeFg");
		OnPropertyChanged("SheetSyncTooltip");
	}

	public void puenbgQ8S64()
	{
		if (Spans == null || Spans.Count <= 1)
		{
			return;
		}
		if (!IsCurved && !Spans.Any((BeamSpanModel s) => s?.IsCurved ?? false))
		{
			if (!string.Equals(Direction, "Y", StringComparison.OrdinalIgnoreCase))
			{
				List<BeamSpanModel> collection = Spans.OrderBy((BeamSpanModel s) => (s.StartPoint.X + s.EndPoint.X) / 2.0).ToList();
				Spans.Clear();
				Spans.AddRange(collection);
			}
			else
			{
				List<BeamSpanModel> collection2 = Spans.OrderBy((BeamSpanModel s) => (s.StartPoint.Y + s.EndPoint.Y) / 2.0).ToList();
				Spans.Clear();
				Spans.AddRange(collection2);
			}
			for (int num = 0; num < Spans.Count; num++)
			{
				Spans[num].Index = num;
			}
			return;
		}
		for (int num2 = 0; num2 < Spans.Count; num2++)
		{
			if (Spans[num2] != null)
			{
				Spans[num2].Index = num2;
			}
		}
	}

	internal static bool wwIfvdhk8H3uOocPwi3N()
	{
		return KevrJFhkWqY2aWahvOaW == null;
	}
}
