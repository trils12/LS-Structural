using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnBbsItem
{
	[CompilerGenerated]
	private int ThCC2fJeKyw;

	[CompilerGenerated]
	private string VCKC2IBuxAg = "";

	[CompilerGenerated]
	private string abNC2y9PRZr = "";

	[CompilerGenerated]
	private int BF2C2SFZ1cM;

	[CompilerGenerated]
	private string SehC2Wm1keN = "";

	[CompilerGenerated]
	private string CwLC28PN1oT = "";

	[CompilerGenerated]
	private double NNIC25VibnD;

	[CompilerGenerated]
	private string bOhC2ut7OE6 = "CB400-V";

	[CompilerGenerated]
	private double m8SC21mAA7Q;

	[CompilerGenerated]
	private int vXQC27H9sXO;

	[CompilerGenerated]
	private int uqDC2OFLPWW = 1;

	[CompilerGenerated]
	private bool Y4aC2qcwRNL;

	[CompilerGenerated]
	private UniversalBarShape QP7C2gMPHWJ = new UniversalBarShape();

	[CompilerGenerated]
	private Point yvIC2aoMHom;

	[CompilerGenerated]
	private bool iqtC2KGBsMU;

	[CompilerGenerated]
	private Point W74C2E378Yi;

	[CompilerGenerated]
	private bool eTKC24fWdj3;

	[CompilerGenerated]
	private Point j6GC2oAbL14;

	[CompilerGenerated]
	private bool gvUC2kkvRQt;

	internal static object cb5kUXwAcNFq0Qn2s3ZK;

	public int BarMark
	{
		[CompilerGenerated]
		get
		{
			return ThCC2fJeKyw;
		}
		[CompilerGenerated]
		set
		{
			ThCC2fJeKyw = value;
		}
	}

	public string HostMark
	{
		[CompilerGenerated]
		get
		{
			return VCKC2IBuxAg;
		}
		[CompilerGenerated]
		set
		{
			VCKC2IBuxAg = value;
		}
	}

	public string StoryRangeText
	{
		[CompilerGenerated]
		get
		{
			return abNC2y9PRZr;
		}
		[CompilerGenerated]
		set
		{
			abNC2y9PRZr = value;
		}
	}

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return BF2C2SFZ1cM;
		}
		[CompilerGenerated]
		set
		{
			BF2C2SFZ1cM = value;
		}
	}

	public string Category
	{
		[CompilerGenerated]
		get
		{
			return SehC2Wm1keN;
		}
		[CompilerGenerated]
		set
		{
			SehC2Wm1keN = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return CwLC28PN1oT;
		}
		[CompilerGenerated]
		set
		{
			CwLC28PN1oT = value;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return NNIC25VibnD;
		}
		[CompilerGenerated]
		set
		{
			NNIC25VibnD = value;
		}
	}

	public string SteelGrade
	{
		[CompilerGenerated]
		get
		{
			return bOhC2ut7OE6;
		}
		[CompilerGenerated]
		set
		{
			bOhC2ut7OE6 = value;
		}
	}

	public double BarLengthMm
	{
		[CompilerGenerated]
		get
		{
			return m8SC21mAA7Q;
		}
		[CompilerGenerated]
		set
		{
			m8SC21mAA7Q = value;
		}
	}

	public int QuantityPerColumn
	{
		[CompilerGenerated]
		get
		{
			return vXQC27H9sXO;
		}
		[CompilerGenerated]
		set
		{
			vXQC27H9sXO = value;
		}
	}

	public int ColumnCount
	{
		[CompilerGenerated]
		get
		{
			return uqDC2OFLPWW;
		}
		[CompilerGenerated]
		set
		{
			uqDC2OFLPWW = value;
		}
	}

	public int TotalQuantity => QuantityPerColumn * Math.Max(1, ColumnCount);

	public double TotalLengthM => BarLengthMm * (double)TotalQuantity / 1000.0;

	public double UnitWeightKgPerM => 0.006165 * DiameterMm * DiameterMm;

	public double TotalWeightKg => TotalLengthM * UnitWeightKgPerM;

	public bool IsFrom3DScan
	{
		[CompilerGenerated]
		get
		{
			return Y4aC2qcwRNL;
		}
		[CompilerGenerated]
		set
		{
			Y4aC2qcwRNL = value;
		}
	}

	public UniversalBarShape ShapeSpec
	{
		[CompilerGenerated]
		get
		{
			return QP7C2gMPHWJ;
		}
		[CompilerGenerated]
		set
		{
			QP7C2gMPHWJ = value;
		}
	}

	public Point AnchorScene
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return yvIC2aoMHom;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			yvIC2aoMHom = value;
		}
	}

	public bool HasMcdAnchor
	{
		[CompilerGenerated]
		get
		{
			return iqtC2KGBsMU;
		}
		[CompilerGenerated]
		set
		{
			iqtC2KGBsMU = value;
		}
	}

	public Point McnAnchorScene
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return W74C2E378Yi;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			W74C2E378Yi = value;
		}
	}

	public bool HasMcnAnchor
	{
		[CompilerGenerated]
		get
		{
			return eTKC24fWdj3;
		}
		[CompilerGenerated]
		set
		{
			eTKC24fWdj3 = value;
		}
	}

	public Point ScheduleAnchorScene
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return j6GC2oAbL14;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			j6GC2oAbL14 = value;
		}
	}

	public bool HasScheduleAnchor
	{
		[CompilerGenerated]
		get
		{
			return gvUC2kkvRQt;
		}
		[CompilerGenerated]
		set
		{
			gvUC2kkvRQt = value;
		}
	}

	public RebarScheduleRowItem ierC22puoTM(bool bool_4)
	{
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		UniversalBarShape universalBarShape = ShapeSpec ?? new UniversalBarShape();
		string shapeCode = RebarShapeFormatter.voDsZ1Ajtcs(universalBarShape.ShapeCode);
		List<Point> list = new List<Point>();
		if (universalBarShape.SegmentPointsMm != null && universalBarShape.SegmentPointsMm.Count >= 2)
		{
			foreach (Point item2 in universalBarShape.SegmentPointsMm)
			{
				list.Add(item2);
			}
			if (universalBarShape.IsClosedLoop && list.Count >= 3)
			{
				Point item = list[0];
				Point val = list[list.Count - 1];
				if (Math.Sqrt((val.X - item.X) * (val.X - item.X) + (val.Y - item.Y) * (val.Y - item.Y)) > 1.0)
				{
					list.Add(item);
				}
			}
		}
		RebarScheduleRowItem rebarScheduleRowItem = new RebarScheduleRowItem();
		rebarScheduleRowItem.IsLoading = true;
		rebarScheduleRowItem.CompName = (string.IsNullOrWhiteSpace(HostMark) ? "C1" : HostMark);
		rebarScheduleRowItem.StoryName = StoryRangeText ?? "";
		rebarScheduleRowItem.BarMark = BarMark.ToString();
		rebarScheduleRowItem.ShapeCode = shapeCode;
		rebarScheduleRowItem.DiaMm = (int)Math.Round(DiameterMm);
		rebarScheduleRowItem.LengthMm = Math.Round(BarLengthMm);
		rebarScheduleRowItem.CountPerComp = QuantityPerColumn;
		rebarScheduleRowItem.NumComps = (bool_4 ? 1 : Math.Max(1, ColumnCount));
		rebarScheduleRowItem.L1Mm = universalBarShape.L1Mm;
		rebarScheduleRowItem.L2Mm = universalBarShape.L2Mm;
		rebarScheduleRowItem.L3Mm = universalBarShape.L3Mm;
		rebarScheduleRowItem.L4Mm = universalBarShape.L4Mm;
		rebarScheduleRowItem.L5Mm = universalBarShape.L5Mm;
		rebarScheduleRowItem.L1Text = universalBarShape.L1Text ?? "";
		rebarScheduleRowItem.L2Text = universalBarShape.L2Text ?? "";
		rebarScheduleRowItem.L3Text = universalBarShape.L3Text ?? "";
		rebarScheduleRowItem.L4Text = universalBarShape.L4Text ?? "";
		rebarScheduleRowItem.L5Text = universalBarShape.L5Text ?? "";
		rebarScheduleRowItem.GocText = universalBarShape.GocText ?? "";
		rebarScheduleRowItem.CustomPreviewPoints = list;
		rebarScheduleRowItem.CustomSegmentLengthsMm = ((universalBarShape.SegmentLengthsMm == null) ? new List<double>() : new List<double>(universalBarShape.SegmentLengthsMm));
		rebarScheduleRowItem.IsLoading = false;
		return rebarScheduleRowItem;
	}

	internal static bool UwrbyLwATOgrwsLlMSd3()
	{
		return cb5kUXwAcNFq0Qn2s3ZK == null;
	}
}
