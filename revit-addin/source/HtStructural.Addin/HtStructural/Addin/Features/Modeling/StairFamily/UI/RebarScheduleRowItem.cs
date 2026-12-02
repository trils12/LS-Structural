using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public class RebarScheduleRowItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private Action aj2sTbMar5G;

	[CompilerGenerated]
	private Action<RebarScheduleRowItem> f5ssTvWxi89;

	private bool VF8sTBajhr5;

	private bool tebsTGM295m;

	[CompilerGenerated]
	private string JE2sTh5xwVL = "";

	[CompilerGenerated]
	private string N3PsTwPDPR4 = "";

	private bool Q9JsTQuRL0k;

	private bool Cf2sT6PCIFT;

	private bool e28sTrhLxEF;

	private bool clysTX9pFq7 = true;

	[CompilerGenerated]
	private bool gcEsT0fY2os;

	[CompilerGenerated]
	private string eo8sT2ShAsy;

	[CompilerGenerated]
	private bool PF0sTfH1Gx6;

	[CompilerGenerated]
	private string mZRsTIIRfCj;

	private string k5CsTycyKRV = "";

	private string VQBsTS9AY8l = "";

	private string zYasTWbdnMx = "";

	private string jhwsT8g5CT6 = "01";

	private int G8DsT5A1UtJ;

	private double unhsTuv2rXT;

	private int svhsT12v0y4 = 1;

	private int BAksT7plPDM = 1;

	private string HAisTOVZEn7 = "";

	private string Tq0sTqHIFmT = "";

	private string fAhsTgnH97y = "";

	private string JBlsTahyEdd = "";

	private string n6rsTKp45d7 = "";

	private string j0HsTEPlanV = "";

	[CompilerGenerated]
	private List<Point> qSssT4ultQU = new List<Point>();

	[CompilerGenerated]
	private List<double> BfvsToQpAf4 = new List<double>();

	private ImageSource tp4sTkSlUe7;

	private static object i6O93xwiWy7EXsu8Sy68;

	public bool IsLoading
	{
		get
		{
			return VF8sTBajhr5;
		}
		set
		{
			VF8sTBajhr5 = value;
			if (value)
			{
				tebsTGM295m = false;
			}
		}
	}

	public string OriginKey
	{
		[CompilerGenerated]
		get
		{
			return JE2sTh5xwVL;
		}
		[CompilerGenerated]
		set
		{
			JE2sTh5xwVL = value;
		}
	}

	public string OriginBarMark
	{
		[CompilerGenerated]
		get
		{
			return N3PsTwPDPR4;
		}
		[CompilerGenerated]
		set
		{
			N3PsTwPDPR4 = value;
		}
	}

	public bool IsLocked
	{
		get
		{
			return Q9JsTQuRL0k;
		}
		set
		{
			if (Q9JsTQuRL0k != value)
			{
				Q9JsTQuRL0k = value;
				NrDsTRJZqdG("IsLocked");
				if (!IsLoading)
				{
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public bool IsCustomRow
	{
		get
		{
			return Cf2sT6PCIFT;
		}
		set
		{
			if (Cf2sT6PCIFT != value)
			{
				Cf2sT6PCIFT = value;
				NrDsTRJZqdG("IsCustomRow");
			}
		}
	}

	public bool HasManualEdit
	{
		get
		{
			return e28sTrhLxEF;
		}
		set
		{
			if (e28sTrhLxEF != value)
			{
				e28sTrhLxEF = value;
				NrDsTRJZqdG("HasManualEdit");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return clysTX9pFq7;
		}
		set
		{
			if (clysTX9pFq7 != value)
			{
				clysTX9pFq7 = value;
				NrDsTRJZqdG("IsSelected");
				if (!IsLoading)
				{
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public bool IsGroupHeaderRow
	{
		[CompilerGenerated]
		get
		{
			return gcEsT0fY2os;
		}
		[CompilerGenerated]
		set
		{
			gcEsT0fY2os = value;
		}
	}

	public string GroupTitle
	{
		[CompilerGenerated]
		get
		{
			return eo8sT2ShAsy;
		}
		[CompilerGenerated]
		set
		{
			eo8sT2ShAsy = value;
		}
	}

	public bool IsSubtotalRow
	{
		[CompilerGenerated]
		get
		{
			return PF0sTfH1Gx6;
		}
		[CompilerGenerated]
		set
		{
			PF0sTfH1Gx6 = value;
		}
	}

	public string SubtotalLabel
	{
		[CompilerGenerated]
		get
		{
			return mZRsTIIRfCj;
		}
		[CompilerGenerated]
		set
		{
			mZRsTIIRfCj = value;
		}
	}

	public string CompName
	{
		get
		{
			return k5CsTycyKRV;
		}
		set
		{
			string text = value ?? "";
			if (k5CsTycyKRV != text)
			{
				k5CsTycyKRV = text;
				NrDsTRJZqdG("CompName");
				if (!IsLoading)
				{
					agJsTJfS6en();
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public string StoryName
	{
		get
		{
			return VQBsTS9AY8l;
		}
		set
		{
			string text = value ?? "";
			if (VQBsTS9AY8l != text)
			{
				VQBsTS9AY8l = text;
				NrDsTRJZqdG("StoryName");
				if (!IsLoading)
				{
					agJsTJfS6en();
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public string BarMark
	{
		get
		{
			return zYasTWbdnMx;
		}
		set
		{
			string text = value ?? "";
			if (zYasTWbdnMx != text)
			{
				if (!IsLoading && string.IsNullOrEmpty(OriginBarMark) && !string.IsNullOrEmpty(zYasTWbdnMx))
				{
					OriginBarMark = zYasTWbdnMx;
				}
				zYasTWbdnMx = text;
				NrDsTRJZqdG("BarMark");
				if (!IsLoading)
				{
					agJsTJfS6en();
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public string ShapeCode
	{
		get
		{
			return jhwsT8g5CT6;
		}
		set
		{
			string text = ((!IsLoading) ? RebarShapeFormatter.voDsZ1Ajtcs(value) : (value ?? "01"));
			if (jhwsT8g5CT6 != text)
			{
				jhwsT8g5CT6 = text;
				NrDsTRJZqdG("ShapeCode");
				NrDsTRJZqdG("DimensionsSummary");
				if (!IsLoading)
				{
					agJsTJfS6en();
					f5ssTvWxi89?.Invoke(this);
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public int DiaMm
	{
		get
		{
			return G8DsT5A1UtJ;
		}
		set
		{
			int num = ((value >= 0) ? value : 0);
			if (G8DsT5A1UtJ != num)
			{
				G8DsT5A1UtJ = num;
				NrDsTRJZqdG("DiaMm");
				NrDsTRJZqdG("DiaDisplay");
				NrDsTRJZqdG("UnitWeightKgPerM");
				NrDsTRJZqdG("TotalWeightKg");
				if (!IsLoading)
				{
					agJsTJfS6en();
					f5ssTvWxi89?.Invoke(this);
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public string DiaDisplay => $"{DiaMm} mm";

	public double LengthMm
	{
		get
		{
			return unhsTuv2rXT;
		}
		set
		{
			double num = ((value >= 0.0) ? value : 0.0);
			if (Math.Abs(unhsTuv2rXT - num) <= 0.01)
			{
				return;
			}
			unhsTuv2rXT = num;
			NrDsTRJZqdG("LengthMm");
			NrDsTRJZqdG("TotalLengthM");
			NrDsTRJZqdG("TotalWeightKg");
			if (!IsLoading)
			{
				tebsTGM295m = true;
				if (RebarShapeFormatter.voDsZ1Ajtcs(ShapeCode) == "01" && (string.IsNullOrWhiteSpace(HAisTOVZEn7) || double.TryParse(HAisTOVZEn7.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var _)))
				{
					HAisTOVZEn7 = ((num <= 0.0) ? "" : $"{Math.Round(num):0}");
					NrDsTRJZqdG("L1Text");
					NrDsTRJZqdG("DimensionsSummary");
				}
				agJsTJfS6en();
				f5ssTvWxi89?.Invoke(this);
				aj2sTbMar5G?.Invoke();
			}
		}
	}

	public int NumComps
	{
		get
		{
			return svhsT12v0y4;
		}
		set
		{
			int num = Math.Max(1, value);
			if (svhsT12v0y4 != num)
			{
				svhsT12v0y4 = num;
				NrDsTRJZqdG("NumComps");
				NrDsTRJZqdG("TotalCount");
				NrDsTRJZqdG("TotalLengthM");
				NrDsTRJZqdG("TotalWeightKg");
				if (!IsLoading)
				{
					agJsTJfS6en();
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public int CountPerComp
	{
		get
		{
			return BAksT7plPDM;
		}
		set
		{
			int num = Math.Max(0, value);
			if (BAksT7plPDM != num)
			{
				BAksT7plPDM = num;
				NrDsTRJZqdG("CountPerComp");
				NrDsTRJZqdG("TotalCount");
				NrDsTRJZqdG("TotalLengthM");
				NrDsTRJZqdG("TotalWeightKg");
				if (!IsLoading)
				{
					agJsTJfS6en();
					aj2sTbMar5G?.Invoke();
				}
			}
		}
	}

	public int TotalCount => Math.Max(1, NumComps) * Math.Max(0, CountPerComp);

	public double TotalLengthM => Math.Round((double)TotalCount * LengthMm / 1000.0, 2);

	public double UnitWeightKgPerM => Math.Round(RebarShapeFormatter.S8UsZuwgRj6(DiaMm), 3);

	public double TotalWeightKg => Math.Round(TotalLengthM * UnitWeightKgPerM, 2);

	public string L1Text
	{
		get
		{
			return HAisTOVZEn7;
		}
		set
		{
			string text = value ?? "";
			if (HAisTOVZEn7 != text)
			{
				HAisTOVZEn7 = text;
				NrDsTRJZqdG("L1Text");
				olhsTD1LScn(bool_8: true);
			}
		}
	}

	public string L2Text
	{
		get
		{
			return Tq0sTqHIFmT;
		}
		set
		{
			string text = value ?? "";
			if (Tq0sTqHIFmT != text)
			{
				Tq0sTqHIFmT = text;
				NrDsTRJZqdG("L2Text");
				olhsTD1LScn(bool_8: true);
			}
		}
	}

	public string L3Text
	{
		get
		{
			return fAhsTgnH97y;
		}
		set
		{
			string text = value ?? "";
			if (fAhsTgnH97y != text)
			{
				fAhsTgnH97y = text;
				NrDsTRJZqdG("L3Text");
				olhsTD1LScn(bool_8: true);
			}
		}
	}

	public string L4Text
	{
		get
		{
			return JBlsTahyEdd;
		}
		set
		{
			string text = value ?? "";
			if (JBlsTahyEdd != text)
			{
				JBlsTahyEdd = text;
				NrDsTRJZqdG("L4Text");
				olhsTD1LScn(bool_8: true);
			}
		}
	}

	public string L5Text
	{
		get
		{
			return n6rsTKp45d7;
		}
		set
		{
			string text = value ?? "";
			if (n6rsTKp45d7 != text)
			{
				n6rsTKp45d7 = text;
				NrDsTRJZqdG("L5Text");
				olhsTD1LScn(bool_8: true);
			}
		}
	}

	public string GocText
	{
		get
		{
			return j0HsTEPlanV;
		}
		set
		{
			string text = value ?? "";
			if (j0HsTEPlanV != text)
			{
				j0HsTEPlanV = text;
				NrDsTRJZqdG("GocText");
				olhsTD1LScn(bool_8: false);
			}
		}
	}

	public double L1Mm
	{
		get
		{
			if (!double.TryParse(L1Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return 0.0;
			}
			return result;
		}
		set
		{
			L1Text = ((value <= 0.0) ? "" : $"{Math.Round(value):0}");
		}
	}

	public double L2Mm
	{
		get
		{
			if (double.TryParse(L2Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 0.0;
		}
		set
		{
			L2Text = ((value <= 0.0) ? "" : $"{Math.Round(value):0}");
		}
	}

	public double L3Mm
	{
		get
		{
			if (!double.TryParse(L3Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return 0.0;
			}
			return result;
		}
		set
		{
			L3Text = ((value <= 0.0) ? "" : $"{Math.Round(value):0}");
		}
	}

	public double L4Mm
	{
		get
		{
			if (double.TryParse(L4Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 0.0;
		}
		set
		{
			L4Text = ((value <= 0.0) ? "" : $"{Math.Round(value):0}");
		}
	}

	public double L5Mm
	{
		get
		{
			if (double.TryParse(L5Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
			return 0.0;
		}
		set
		{
			L5Text = ((value <= 0.0) ? "" : $"{Math.Round(value):0}");
		}
	}

	public string DimensionsSummary => RebarShapeFormatter.elnsZq2Geps(this);

	public List<Point> CustomPreviewPoints
	{
		[CompilerGenerated]
		get
		{
			return qSssT4ultQU;
		}
		[CompilerGenerated]
		set
		{
			qSssT4ultQU = value;
		}
	}

	public List<double> CustomSegmentLengthsMm
	{
		[CompilerGenerated]
		get
		{
			return BfvsToQpAf4;
		}
		[CompilerGenerated]
		set
		{
			BfvsToQpAf4 = value;
		}
	}

	public ImageSource ShapeImage
	{
		get
		{
			return tp4sTkSlUe7;
		}
		set
		{
			tp4sTkSlUe7 = value;
			NrDsTRJZqdG("ShapeImage");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public event Action RowDataChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = aj2sTbMar5G;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref aj2sTbMar5G, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = aj2sTbMar5G;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref aj2sTbMar5G, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<RebarScheduleRowItem> ShapeEditChanged
	{
		[CompilerGenerated]
		add
		{
			Action<RebarScheduleRowItem> action = f5ssTvWxi89;
			Action<RebarScheduleRowItem> action2;
			do
			{
				action2 = action;
				Action<RebarScheduleRowItem> value2 = (Action<RebarScheduleRowItem>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref f5ssTvWxi89, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RebarScheduleRowItem> action = f5ssTvWxi89;
			Action<RebarScheduleRowItem> action2;
			do
			{
				action2 = action;
				Action<RebarScheduleRowItem> value2 = (Action<RebarScheduleRowItem>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref f5ssTvWxi89, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected void NrDsTRJZqdG([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	private void agJsTJfS6en()
	{
		if (!e28sTrhLxEF)
		{
			e28sTrhLxEF = true;
			NrDsTRJZqdG("HasManualEdit");
		}
		if (!Q9JsTQuRL0k)
		{
			Q9JsTQuRL0k = true;
			NrDsTRJZqdG("IsLocked");
		}
	}

	private void olhsTD1LScn(bool bool_8)
	{
		NrDsTRJZqdG("DimensionsSummary");
		if (IsLoading)
		{
			return;
		}
		if (bool_8)
		{
			if (CustomSegmentLengthsMm != null && CustomSegmentLengthsMm.Count > 0)
			{
				CustomSegmentLengthsMm.Clear();
			}
			bool flag = !string.Equals(RebarShapeFormatter.voDsZ1Ajtcs(ShapeCode), "22", StringComparison.OrdinalIgnoreCase);
			double num = L1Mm + L2Mm + L3Mm + L4Mm + L5Mm;
			if ((!tebsTGM295m & flag) && num > 0.0)
			{
				double num2 = Math.Round(num);
				if (Math.Abs(unhsTuv2rXT - num2) > 0.5)
				{
					unhsTuv2rXT = num2;
					NrDsTRJZqdG("LengthMm");
					NrDsTRJZqdG("TotalLengthM");
					NrDsTRJZqdG("TotalWeightKg");
				}
			}
		}
		agJsTJfS6en();
		f5ssTvWxi89?.Invoke(this);
		aj2sTbMar5G?.Invoke();
	}

	internal static bool NLdnyfwi8AvlJbKoZT0c()
	{
		return i6O93xwiWy7EXsu8Sy68 == null;
	}
}
