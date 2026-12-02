using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class QuickBeamSpanResult : ObservableObject
{
	private string gmmjaV0oXeZ = "";

	private string VeXjantSOTc = "";

	private string sEFjasSFEQc = "0.0";

	private string AbEjaH8EjvZ = "0.0";

	private double BhEjaUlZKuT;

	private string WDLjaLsit9x = "";

	private string acBjaCTSirZ = "";

	private string JZcjaigbGaq = "";

	private string E2PjaeLfXUO = "";

	private string EWvjaloJGGq = "";

	private bool YZdjaMY8EBQ;

	[CompilerGenerated]
	private double GCNja9ljOou = 250.0;

	[CompilerGenerated]
	private double lXCjaxvJxfD = 500.0;

	[CompilerGenerated]
	private double Cs6jamVIp1f;

	[CompilerGenerated]
	private double LlgjajBmK4H = 0.392;

	[CompilerGenerated]
	private double po3jaNSIvZU;

	[CompilerGenerated]
	private static readonly List<string> QevjacXkcoM;

	[CompilerGenerated]
	private readonly ObservableCollection<string> s4VjaTx75X0 = new ObservableCollection<string>(QevjacXkcoM);

	[CompilerGenerated]
	private static readonly List<string> MOxja31GKHP;

	[CompilerGenerated]
	private Action jbIjaZjew2x;

	internal static object TXsAr96uBEqTvlBAbS3n;

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return GCNja9ljOou;
		}
		[CompilerGenerated]
		set
		{
			GCNja9ljOou = value;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return lXCjaxvJxfD;
		}
		[CompilerGenerated]
		set
		{
			lXCjaxvJxfD = value;
		}
	}

	public double EffectiveDepth => Math.Max(50.0, BeamHeight - 35.0);

	public double AlphaM
	{
		[CompilerGenerated]
		get
		{
			return Cs6jamVIp1f;
		}
		[CompilerGenerated]
		set
		{
			Cs6jamVIp1f = value;
		}
	}

	public double AlphaR
	{
		[CompilerGenerated]
		get
		{
			return LlgjajBmK4H;
		}
		[CompilerGenerated]
		set
		{
			LlgjajBmK4H = value;
		}
	}

	public double Mu
	{
		[CompilerGenerated]
		get
		{
			return po3jaNSIvZU;
		}
		[CompilerGenerated]
		set
		{
			po3jaNSIvZU = value;
		}
	}

	public bool IsOverAlphaR => AlphaM > AlphaR + 0.001;

	public string AsCellTooltip
	{
		get
		{
			if (!IsOverAlphaR)
			{
				return $"αm = {AlphaM:F3} ≤ αR = {AlphaR:F3} (Cốt đơn bình thường, an toàn)";
			}
			return $"⚠ BÊ TÔNG VÙNG NÉN QUÁ TẢI (αm = {AlphaM:F3} > αR = {AlphaR:F3})!\nKhuyến nghị: Tăng chiều cao h dầm (hoặc b), tăng mác bê tông, hoặc bố trí cốt thép kép A's.";
		}
	}

	public string AsCellBorderBrush
	{
		get
		{
			if (!IsOverAlphaR)
			{
				return "#252838";
			}
			return "#EF4444";
		}
	}

	public string AsCellBackgroundBrush
	{
		get
		{
			if (IsOverAlphaR)
			{
				return "#2E1518";
			}
			return "#10121A";
		}
	}

	public string AsTextBrush
	{
		get
		{
			if (!IsOverAlphaR)
			{
				return "#E2E8F0";
			}
			return "#F87171";
		}
	}

	public static List<string> CommonPatterns
	{
		[CompilerGenerated]
		get
		{
			return QevjacXkcoM;
		}
	}

	public ObservableCollection<string> AvailablePatterns
	{
		[CompilerGenerated]
		get
		{
			return s4VjaTx75X0;
		}
	}

	public string HeaderTitle
	{
		get
		{
			return gmmjaV0oXeZ;
		}
		set
		{
			gmmjaV0oXeZ = value;
			OnPropertyChanged("HeaderTitle");
		}
	}

	public string SpanTitle
	{
		get
		{
			return VeXjantSOTc;
		}
		set
		{
			VeXjantSOTc = value;
			OnPropertyChanged("SpanTitle");
		}
	}

	public string MomentText
	{
		get
		{
			return sEFjasSFEQc;
		}
		set
		{
			sEFjasSFEQc = value;
			OnPropertyChanged("MomentText");
		}
	}

	public string AsText
	{
		get
		{
			return AbEjaH8EjvZ;
		}
		set
		{
			AbEjaH8EjvZ = value;
			OnPropertyChanged("AsText");
		}
	}

	public double AsRequired
	{
		get
		{
			return BhEjaUlZKuT;
		}
		set
		{
			BhEjaUlZKuT = value;
			OnPropertyChanged("AsRequired");
		}
	}

	public string TopRebar
	{
		get
		{
			return WDLjaLsit9x;
		}
		set
		{
			if (WDLjaLsit9x != value)
			{
				WDLjaLsit9x = value;
				KG6jgd1fOSv(value);
				OnPropertyChanged("TopRebar");
				JIyjgphYOtm();
			}
		}
	}

	public string BotRebar
	{
		get
		{
			return acBjaCTSirZ;
		}
		set
		{
			if (acBjaCTSirZ != value)
			{
				acBjaCTSirZ = value;
				KG6jgd1fOSv(value);
				OnPropertyChanged("BotRebar");
				iqfjgtjIA9u();
			}
		}
	}

	public static List<string> CommonStirrupPatterns
	{
		[CompilerGenerated]
		get
		{
			return MOxja31GKHP;
		}
	}

	public List<string> AvailableStirrupPatterns => MOxja31GKHP;

	public string StirrupText
	{
		get
		{
			return JZcjaigbGaq;
		}
		set
		{
			if (JZcjaigbGaq != value)
			{
				JZcjaigbGaq = value;
				OnPropertyChanged("StirrupText");
				OnRebarChanged?.Invoke();
			}
		}
	}

	public string AsTopChosenText
	{
		get
		{
			return E2PjaeLfXUO;
		}
		set
		{
			E2PjaeLfXUO = value;
			OnPropertyChanged("AsTopChosenText");
		}
	}

	public string AsBotChosenText
	{
		get
		{
			return EWvjaloJGGq;
		}
		set
		{
			EWvjaloJGGq = value;
			OnPropertyChanged("AsBotChosenText");
		}
	}

	public bool IsSupport
	{
		get
		{
			return YZdjaMY8EBQ;
		}
		set
		{
			YZdjaMY8EBQ = value;
			OnPropertyChanged("IsSupport");
		}
	}

	public Action OnRebarChanged
	{
		[CompilerGenerated]
		get
		{
			return jbIjaZjew2x;
		}
		[CompilerGenerated]
		set
		{
			jbIjaZjew2x = value;
		}
	}

	public double AsTopChosen => QuickBeam2DViewModel.ejNjaOQWISW(WDLjaLsit9x);

	public double AsBotChosen => QuickBeam2DViewModel.ejNjaOQWISW(acBjaCTSirZ);

	public double MuTop
	{
		get
		{
			if (BeamWidth <= 0.0 || EffectiveDepth <= 0.0)
			{
				return 0.0;
			}
			return AsTopChosen * 100.0 / (BeamWidth * EffectiveDepth) * 100.0;
		}
	}

	public double MuBot
	{
		get
		{
			if (BeamWidth <= 0.0 || EffectiveDepth <= 0.0)
			{
				return 0.0;
			}
			return AsBotChosen * 100.0 / (BeamWidth * EffectiveDepth) * 100.0;
		}
	}

	public bool IsTopInsufficient
	{
		get
		{
			if (!IsSupport || AsRequired <= 0.1)
			{
				return false;
			}
			return AsTopChosen < AsRequired - 0.05;
		}
	}

	public bool IsTopOverMuMax
	{
		get
		{
			if (!IsSupport)
			{
				return false;
			}
			return MuTop > 2.5;
		}
	}

	public bool IsTopWarning
	{
		get
		{
			if (IsTopInsufficient || IsTopOverMuMax)
			{
				return true;
			}
			if (!IsSupport)
			{
				return false;
			}
			return IsOverAlphaR;
		}
	}

	public bool IsBotInsufficient
	{
		get
		{
			if (IsSupport || !(AsRequired > 0.1))
			{
				return false;
			}
			return AsBotChosen < AsRequired - 0.05;
		}
	}

	public bool IsBotOverMuMax
	{
		get
		{
			if (!IsSupport)
			{
				return MuBot > 2.5;
			}
			return false;
		}
	}

	public bool IsBotWarning
	{
		get
		{
			if (IsBotInsufficient || IsBotOverMuMax)
			{
				return true;
			}
			if (IsSupport)
			{
				return false;
			}
			return IsOverAlphaR;
		}
	}

	public bool HasAnyWarning
	{
		get
		{
			if (!IsTopWarning && !IsBotWarning)
			{
				return IsOverAlphaR;
			}
			return true;
		}
	}

	public string TopCellBorderBrush
	{
		get
		{
			if (!IsTopWarning)
			{
				return "#252838";
			}
			return "#EF4444";
		}
	}

	public string TopCellBackgroundBrush
	{
		get
		{
			if (!IsTopWarning)
			{
				return "#10121A";
			}
			return "#2D1217";
		}
	}

	public string TopTextBrush
	{
		get
		{
			if (!IsTopInsufficient)
			{
				if (!IsTopOverMuMax)
				{
					return "#94A3B8";
				}
				return "#F59E0B";
			}
			return "#EF4444";
		}
	}

	public string BotCellBorderBrush
	{
		get
		{
			if (IsBotWarning)
			{
				return "#EF4444";
			}
			return "#252838";
		}
	}

	public string BotCellBackgroundBrush
	{
		get
		{
			if (IsBotWarning)
			{
				return "#2E1217";
			}
			return "#10121A";
		}
	}

	public string BotTextBrush
	{
		get
		{
			if (IsBotInsufficient)
			{
				return "#EF4444";
			}
			if (!IsBotOverMuMax)
			{
				return "#94A3B8";
			}
			return "#F59E0B";
		}
	}

	public string TopWarningTooltip
	{
		get
		{
			if (!IsTopInsufficient)
			{
				if (!IsTopOverMuMax)
				{
					if (IsSupport && IsOverAlphaR)
					{
						return $"⚠ CẢNH BÁO VÙNG NÉN: αm = {AlphaM:F3} > αR = {AlphaR:F3}!\nBê tông quá tải, cần tăng h dầm hoặc đặt thép kép A's.";
					}
					return $"✔ ĐẠT AN TOÀN: As chọn = {AsTopChosen:F2} cm² (yc = {AsRequired:F2} cm²), μ = {MuTop:F2}%";
				}
				return $"⚠ CẢNH BÁO HÀM LƯỢNG CAO: μ = {MuTop:F2}% > 2.5% (Vượt hàm lượng kinh tế)!\nThép quá dày, khó đầm bê tông. Nên tăng kích thước dầm.";
			}
			double num = AsRequired - AsTopChosen;
			double value = ((!(AsRequired <= 0.0)) ? (num / AsRequired * 100.0) : 0.0);
			return $"⚠ CẢNH BÁO THIẾU THÉP: As chọn ({AsTopChosen:F2} cm²) < As yêu cầu ({AsRequired:F2} cm²)!\nThiếu {num:F2} cm² (-{value:F1}%). Cần tăng số thanh hoặc đường kính!";
		}
	}

	public string BotWarningTooltip
	{
		get
		{
			if (!IsBotInsufficient)
			{
				if (!IsBotOverMuMax)
				{
					if (!IsSupport && IsOverAlphaR)
					{
						return $"⚠ CẢNH BÁO VÙNG NÉN: αm = {AlphaM:F3} > αR = {AlphaR:F3}!\nBê tông quá tải, cần tăng h dầm hoặc đặt thép kép A's.";
					}
					return $"✔ ĐẠT AN TOÀN: As chọn = {AsBotChosen:F2} cm² (yc = {AsRequired:F2} cm²), μ = {MuBot:F2}%";
				}
				return $"⚠ CẢNH BÁO HÀM LƯỢNG CAO: μ = {MuBot:F2}% > 2.5% (Vượt hàm lượng kinh tế)!\nThép quá dày, khó đầm bê tông. Nên tăng kích thước dầm.";
			}
			double num = AsRequired - AsBotChosen;
			double value = ((!(AsRequired <= 0.0)) ? (num / AsRequired * 100.0) : 0.0);
			return $"⚠ CẢNH BÁO THIẾU THÉP: As chọn ({AsBotChosen:F2} cm²) < As yêu cầu ({AsRequired:F2} cm²)!\nThiếu {num:F2} cm² (-{value:F1}%). Cần tăng số thanh hoặc đường kính!";
		}
	}

	private void KG6jgd1fOSv(string string_9)
	{
		if (!string.IsNullOrWhiteSpace(string_9) && !AvailablePatterns.Contains(string_9))
		{
			AvailablePatterns.Add(string_9);
		}
	}

	public void JIyjgphYOtm()
	{
		double num = QuickBeam2DViewModel.ejNjaOQWISW(WDLjaLsit9x);
		if (num <= 0.0)
		{
			AsTopChosenText = ((!IsTopInsufficient) ? "" : "⚠ Chưa đủ thép");
		}
		else if (!IsTopInsufficient)
		{
			if (IsTopOverMuMax)
			{
				AsTopChosenText = $"{num:F2} cm² (μ={MuTop:F1}%)";
			}
			else
			{
				AsTopChosenText = $"{num:F2} cm²";
			}
		}
		else
		{
			AsTopChosenText = $"{num:F2} cm² (Thiếu {AsRequired - num:F2})";
		}
		nCHjgzgyYSJ();
		OnRebarChanged?.Invoke();
	}

	public void iqfjgtjIA9u()
	{
		double num = QuickBeam2DViewModel.ejNjaOQWISW(acBjaCTSirZ);
		if (num <= 0.0)
		{
			AsBotChosenText = ((!IsBotInsufficient) ? "" : "⚠ Chưa đủ thép");
		}
		else if (!IsBotInsufficient)
		{
			if (!IsBotOverMuMax)
			{
				AsBotChosenText = $"{num:F2} cm²";
			}
			else
			{
				AsBotChosenText = $"{num:F2} cm² (μ={MuBot:F1}%)";
			}
		}
		else
		{
			AsBotChosenText = $"{num:F2} cm² (Thiếu {AsRequired - num:F2})";
		}
		nCHjgzgyYSJ();
		OnRebarChanged?.Invoke();
	}

	public void nCHjgzgyYSJ()
	{
		OnPropertyChanged("AsTopChosen");
		OnPropertyChanged("AsBotChosen");
		OnPropertyChanged("MuTop");
		OnPropertyChanged("MuBot");
		OnPropertyChanged("IsTopInsufficient");
		OnPropertyChanged("IsBotInsufficient");
		OnPropertyChanged("IsTopWarning");
		OnPropertyChanged("IsBotWarning");
		OnPropertyChanged("HasAnyWarning");
		OnPropertyChanged("TopCellBorderBrush");
		OnPropertyChanged("TopCellBackgroundBrush");
		OnPropertyChanged("TopTextBrush");
		OnPropertyChanged("BotCellBorderBrush");
		OnPropertyChanged("BotCellBackgroundBrush");
		OnPropertyChanged("BotTextBrush");
		OnPropertyChanged("TopWarningTooltip");
		OnPropertyChanged("BotWarningTooltip");
		OnPropertyChanged("IsOverAlphaR");
		OnPropertyChanged("AsCellTooltip");
		OnPropertyChanged("AsCellBorderBrush");
		OnPropertyChanged("AsCellBackgroundBrush");
		OnPropertyChanged("AsTextBrush");
	}

	static QuickBeamSpanResult()
	{
		QevjacXkcoM = new List<string>
		{
			"2Φ12", "2Φ14", "3Φ14", "4Φ14", "2Φ16", "3Φ16", "4Φ16", "2Φ16 + 1Φ14", "2Φ16 + 2Φ16", "2Φ18",
			"3Φ18", "4Φ18", "2Φ18 + 1Φ16", "2Φ18 + 2Φ16", "2Φ18 + 2Φ18", "2Φ20", "3Φ20", "4Φ20", "5Φ20", "2Φ20 + 1Φ18",
			"2Φ20 + 2Φ18", "2Φ20 + 2Φ20", "3Φ20 + 2Φ20", "2Φ22", "3Φ22", "4Φ22", "5Φ22", "2Φ22 + 1Φ20", "2Φ22 + 2Φ20", "2Φ22 + 2Φ22",
			"3Φ22 + 2Φ20", "3Φ22 + 2Φ22", "2Φ25", "3Φ25", "4Φ25", "5Φ25", "2Φ25 + 1Φ22", "2Φ25 + 2Φ20", "2Φ25 + 2Φ22", "2Φ25 + 2Φ25",
			"3Φ25 + 2Φ22", "3Φ25 + 2Φ25", "2Φ28", "3Φ28", "4Φ28", "2Φ28 + 2Φ25", "2Φ32", "3Φ32", "4Φ32"
		};
		MOxja31GKHP = new List<string>
		{
			"Φ6 a100", "Φ6 a120", "Φ6 a150", "Φ6 a200", "Φ8 a100", "Φ8 a120", "Φ8 a150", "Φ8 a180", "Φ8 a200", "Φ10 a100",
			"Φ10 a120", "Φ10 a150", "Φ10 a200", "4Φ8 a100", "4Φ8 a150", "4Φ8 a200"
		};
	}

	internal static bool sOobS86uGDGDO4c0VPo0()
	{
		return TXsAr96uBEqTvlBAbS3n == null;
	}
}
