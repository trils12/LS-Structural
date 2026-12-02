using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetFinPlate;

public sealed class FinPlateDesignResult
{
	[CompilerGenerated]
	private FinPlateInput XQ1xvR7C1vw;

	[CompilerGenerated]
	private List<FinPlateCombo> IplxvJ4ov3O = new List<FinPlateCombo>();

	[CompilerGenerated]
	private List<FinPlateCheckItem> hC5xvDoZL93 = new List<FinPlateCheckItem>();

	[CompilerGenerated]
	private List<FinPlateComboResult> SAMxvbQEwVw = new List<FinPlateComboResult>();

	[CompilerGenerated]
	private string oV2xvvAx394 = "";

	[CompilerGenerated]
	private double qK8xvB3CXCg;

	[CompilerGenerated]
	private double g5dxvGE7V3N;

	[CompilerGenerated]
	private double afAxvhKxiAf;

	private static object WuvNR36MoDglT8DpcTc6;

	public FinPlateInput Input
	{
		[CompilerGenerated]
		get
		{
			return XQ1xvR7C1vw;
		}
		[CompilerGenerated]
		set
		{
			XQ1xvR7C1vw = value;
		}
	}

	public List<FinPlateCombo> Loads
	{
		[CompilerGenerated]
		get
		{
			return IplxvJ4ov3O;
		}
		[CompilerGenerated]
		set
		{
			IplxvJ4ov3O = value;
		}
	}

	public List<FinPlateCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return hC5xvDoZL93;
		}
		[CompilerGenerated]
		set
		{
			hC5xvDoZL93 = value;
		}
	}

	public List<FinPlateComboResult> Combos
	{
		[CompilerGenerated]
		get
		{
			return SAMxvbQEwVw;
		}
		[CompilerGenerated]
		set
		{
			SAMxvbQEwVw = value;
		}
	}

	public string State => GcUxvPu7pqB(Checks);

	public double MaxStressRatio => (from x in Checks
		where x.Combo != "Cấu tạo" && x.Ratio.HasValue
		select x.Ratio.Value).DefaultIfEmpty(0.0).Max();

	public double MaxGeometryRatio => (from x in Checks
		where x.Combo == "Cấu tạo" && x.Ratio.HasValue
		select x.Ratio.Value).DefaultIfEmpty(0.0).Max();

	public double MaxRatio => Math.Max(MaxStressRatio, MaxGeometryRatio);

	public string MaxStressRatioPercent
	{
		get
		{
			if (!(MaxStressRatio <= 0.0))
			{
				return $"{MaxStressRatio:P1}";
			}
			if (Checks.Any((FinPlateCheckItem x) => x.Ratio.HasValue))
			{
				return $"{MaxRatio:P1}";
			}
			return "—";
		}
	}

	public string MaxRatioPercent => $"{MaxRatio:P1}";

	public string GovCombo
	{
		get
		{
			FinPlateCheckItem? d7dayjxbSp0HK1yj4O25 = (from x in Checks
				where x.Combo != "Cấu tạo" && x.Ratio.HasValue
				orderby x.Ratio.Value descending
				select x).FirstOrDefault();
			object obj;
			if (d7dayjxbSp0HK1yj4O25 == null)
			{
				obj = null;
			}
			else
			{
				obj = d7dayjxbSp0HK1yj4O25.Combo;
				if (obj != null)
				{
					goto IL_00d0;
				}
			}
			FinPlateCheckItem? d7dayjxbSp0HK1yj4O26 = (from x in Checks
				where x.Ratio.HasValue
				orderby x.Ratio.Value descending
				select x).FirstOrDefault();
			if (d7dayjxbSp0HK1yj4O26 == null)
			{
				obj = null;
			}
			else
			{
				obj = d7dayjxbSp0HK1yj4O26.Combo;
				if (obj != null)
				{
					goto IL_00d0;
				}
			}
			obj = "—";
			goto IL_00d0;
			IL_00d0:
			return (string)obj;
		}
	}

	public string GovCheckTitle
	{
		get
		{
			FinPlateCheckItem? d7dayjxbSp0HK1yj4O25 = (from x in Checks
				where x.Combo != "Cấu tạo" && x.Ratio.HasValue
				orderby x.Ratio.Value descending
				select x).FirstOrDefault();
			object obj;
			if (d7dayjxbSp0HK1yj4O25 != null)
			{
				obj = d7dayjxbSp0HK1yj4O25.Title;
				if (obj != null)
				{
					goto IL_00e0;
				}
			}
			else
			{
				obj = null;
			}
			FinPlateCheckItem? d7dayjxbSp0HK1yj4O26 = (from x in Checks
				where x.Ratio.HasValue
				orderby x.Ratio.Value descending
				select x).FirstOrDefault();
			if (d7dayjxbSp0HK1yj4O26 == null)
			{
				obj = null;
			}
			else
			{
				obj = d7dayjxbSp0HK1yj4O26.Title;
				if (obj != null)
				{
					goto IL_00e0;
				}
			}
			obj = "—";
			goto IL_00e0;
			IL_00e0:
			return (string)obj;
		}
	}

	public string GeometryStateText
	{
		get
		{
			if (Checks.Where((FinPlateCheckItem x) => x.Combo == "Cấu tạo").All((FinPlateCheckItem x) => x.State == "Đạt"))
			{
				return "ĐẠT";
			}
			return "KHÔNG ĐẠT";
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return oV2xvvAx394;
		}
		[CompilerGenerated]
		set
		{
			oV2xvvAx394 = value;
		}
	}

	public double SingleBoltNvbKn
	{
		[CompilerGenerated]
		get
		{
			return qK8xvB3CXCg;
		}
		[CompilerGenerated]
		set
		{
			qK8xvB3CXCg = value;
		}
	}

	public double SingleBoltNcbPlateKn
	{
		[CompilerGenerated]
		get
		{
			return g5dxvGE7V3N;
		}
		[CompilerGenerated]
		set
		{
			g5dxvGE7V3N = value;
		}
	}

	public double SingleBoltNcbWebKn
	{
		[CompilerGenerated]
		get
		{
			return afAxvhKxiAf;
		}
		[CompilerGenerated]
		set
		{
			afAxvhKxiAf = value;
		}
	}

	public static string GcUxvPu7pqB(IEnumerable<FinPlateCheckItem> ienumerable_0)
	{
		List<FinPlateCheckItem> list = ienumerable_0.ToList();
		if (!list.Any((FinPlateCheckItem x) => x.State == "Không đạt"))
		{
			if (!list.Any((FinPlateCheckItem x) => x.State == "Ngoài phạm vi"))
			{
				if (list.Count == 0 || list.Any((FinPlateCheckItem x) => x.State == "Chưa đủ dữ liệu"))
				{
					return "Chưa đủ dữ liệu";
				}
				return "Đạt";
			}
			return "Ngoài phạm vi";
		}
		return "Không đạt";
	}

	internal static bool XRfhuO6MkwMQialLgbCU()
	{
		return WuvNR36MoDglT8DpcTc6 == null;
	}
}
