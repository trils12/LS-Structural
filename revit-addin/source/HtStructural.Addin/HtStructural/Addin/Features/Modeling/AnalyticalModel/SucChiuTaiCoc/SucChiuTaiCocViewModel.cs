using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.SucChiuTaiCoc;

public class SucChiuTaiCocViewModel : PileObservableBase
{
	private string Abe9K7TnSyc = "To hop Hon Hop & TTTM HtTower";

	private ObservableCollection<PileTypeDefinition> igq9KOU3nCp = new ObservableCollection<PileTypeDefinition>();

	private PileTypeDefinition fNa9KqlYyqw;

	private ObservableCollection<BoreholeData> WGm9KgPpI3J = new ObservableCollection<BoreholeData>();

	private BoreholeData lHE9KaI8Vyw;

	private double e8e9KKMiyjr = 14.0;

	private double qqr9KED18xf = 1.5;

	private double XUk9K4ENXuB = 2.0;

	private string b519KosDj5v = "2_SEG";

	private double OyQ9Kkt26Th = 1425.0;

	private double edA9KA5AR1Y = 713.0;

	private double J2F9KFsSRse = 1425.0;

	private double N0r9KYI7rHZ = 2351.0;

	private string tvU9KdxH6J0 = "Rk = 2,138 kN";

	private string EQ09Kpvr9i0 = "Mui: 330 • Than: 1,095";

	private string M3e9KtbRUZE = "Cz = 712.5 kN/cm";

	private string MJF9KzJ0VvR = "φ = 0.78 • λ = 56.6";

	private bool sP89EVwlBYo = true;

	private string jXA9EnQqlDk = "Pvl = 2,351 kN";

	private string emb9EsB8cs6 = "20.4 cm²";

	private string OgT9EHwepBJ = "L = 14.0 m";

	[CompilerGenerated]
	private ObservableCollection<PileCapacityByDepthRow> Y7F9EUcgySi = new ObservableCollection<PileCapacityByDepthRow>();

	[CompilerGenerated]
	private ObservableCollection<PileLengthOptimizationItem> ml39ELMdBtf = new ObservableCollection<PileLengthOptimizationItem>();

	[CompilerGenerated]
	private ObservableCollection<PileBomItem> PBr9ECYhVao = new ObservableCollection<PileBomItem>();

	[CompilerGenerated]
	private ObservableCollection<PileMethodComparisonItem> rgc9Ei4eiK1 = new ObservableCollection<PileMethodComparisonItem>();

	[CompilerGenerated]
	private ObservableCollection<PileEconomicComparisonItem> mU79EejnM94 = new ObservableCollection<PileEconomicComparisonItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> hTm9ElCi31H = new ObservableCollection<string> { "B20", "B25", "B30", "B35", "B40", "B45", "B50", "B60" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> OJi9EMMb755 = new ObservableCollection<string> { "CB240-T", "CB300-V", "CB400-V", "CB500-V" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> dRE9E9AiRRl = new ObservableCollection<string> { "CocDongEp", "CocNhoi" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> bm79ExLPh4o = new ObservableCollection<string> { "Vuong", "Tron", "OngLyTam" };

	[CompilerGenerated]
	private readonly ObservableCollection<int> gKl9EmLlgQQ = new ObservableCollection<int> { 10, 12, 14, 16, 18, 20, 22, 25, 28, 32 };

	[CompilerGenerated]
	private readonly ObservableCollection<int> H9Z9EjwVoNp = new ObservableCollection<int> { 4, 6, 8, 10, 12, 14, 16, 18, 20 };

	private bool Pci9ENpynts;

	private bool TFH9EcmfL9L;

	private bool OlI9ETsEuCj;

	private bool TKl9E3q2YT4;

	private bool Yyo9EZIekKu;

	private string OqO9EP1Hfoc = "Thu gon bang";

	private string SsG9ERBjQUI = "tabMeter";

	[CompilerGenerated]
	private Action I4T9EJuPuHf;

	private static object SKwNtR6sgcKr3bffV723;

	public ObservableCollection<PileCapacityByDepthRow> DetailedMeterList
	{
		[CompilerGenerated]
		get
		{
			return Y7F9EUcgySi;
		}
		[CompilerGenerated]
		set
		{
			Y7F9EUcgySi = value;
		}
	}

	public ObservableCollection<PileLengthOptimizationItem> OptimizationList
	{
		[CompilerGenerated]
		get
		{
			return ml39ELMdBtf;
		}
		[CompilerGenerated]
		set
		{
			ml39ELMdBtf = value;
		}
	}

	public ObservableCollection<PileBomItem> BomList
	{
		[CompilerGenerated]
		get
		{
			return PBr9ECYhVao;
		}
		[CompilerGenerated]
		set
		{
			PBr9ECYhVao = value;
		}
	}

	public ObservableCollection<PileMethodComparisonItem> MethodComparisonList
	{
		[CompilerGenerated]
		get
		{
			return rgc9Ei4eiK1;
		}
		[CompilerGenerated]
		set
		{
			rgc9Ei4eiK1 = value;
		}
	}

	public ObservableCollection<PileEconomicComparisonItem> EconomicComparisonList
	{
		[CompilerGenerated]
		get
		{
			return mU79EejnM94;
		}
		[CompilerGenerated]
		set
		{
			mU79EejnM94 = value;
		}
	}

	public ObservableCollection<string> ConcreteList
	{
		[CompilerGenerated]
		get
		{
			return hTm9ElCi31H;
		}
	}

	public ObservableCollection<string> SteelGradeList
	{
		[CompilerGenerated]
		get
		{
			return OJi9EMMb755;
		}
	}

	public ObservableCollection<string> PileTypeList
	{
		[CompilerGenerated]
		get
		{
			return dRE9E9AiRRl;
		}
	}

	public ObservableCollection<string> PileShapeList
	{
		[CompilerGenerated]
		get
		{
			return bm79ExLPh4o;
		}
	}

	public ObservableCollection<int> RebarDiaList
	{
		[CompilerGenerated]
		get
		{
			return gKl9EmLlgQQ;
		}
	}

	public ObservableCollection<int> RebarCountList
	{
		[CompilerGenerated]
		get
		{
			return H9Z9EjwVoNp;
		}
	}

	public string ProjectName
	{
		get
		{
			return Abe9K7TnSyc;
		}
		set
		{
			Jg19gEEACcY(ref Abe9K7TnSyc, value, "ProjectName");
		}
	}

	public ObservableCollection<PileTypeDefinition> Piles
	{
		get
		{
			return igq9KOU3nCp;
		}
		set
		{
			Jg19gEEACcY(ref igq9KOU3nCp, value, "Piles");
		}
	}

	public PileTypeDefinition ActivePile
	{
		get
		{
			return fNa9KqlYyqw;
		}
		set
		{
			if (Jg19gEEACcY(ref fNa9KqlYyqw, value, "ActivePile") && value != null)
			{
				e8e9KKMiyjr = value.L;
				OnPropertyChanged("SelectedL");
				AWf9KhB94d3();
				Ud89KGakG6B();
			}
		}
	}

	public ObservableCollection<BoreholeData> Boreholes
	{
		get
		{
			return WGm9KgPpI3J;
		}
		set
		{
			Jg19gEEACcY(ref WGm9KgPpI3J, value, "Boreholes");
		}
	}

	public BoreholeData CurrentBorehole
	{
		get
		{
			return lHE9KaI8Vyw;
		}
		set
		{
			if (Jg19gEEACcY(ref lHE9KaI8Vyw, value, "CurrentBorehole") && value != null)
			{
				PileCapacityCalculator.n0U9KToJ0EN(value);
				Ud89KGakG6B();
			}
		}
	}

	public double SelectedL
	{
		get
		{
			return e8e9KKMiyjr;
		}
		set
		{
			if (Jg19gEEACcY(ref e8e9KKMiyjr, value, "SelectedL"))
			{
				if (ActivePile != null)
				{
					ActivePile.L = value;
				}
				AWf9KhB94d3();
				Ud89KGakG6B();
			}
		}
	}

	public double GammaK
	{
		get
		{
			return qqr9KED18xf;
		}
		set
		{
			if (Jg19gEEACcY(ref qqr9KED18xf, value, "GammaK"))
			{
				Ud89KGakG6B();
			}
		}
	}

	public double SettlementS
	{
		get
		{
			return XUk9K4ENXuB;
		}
		set
		{
			if (Jg19gEEACcY(ref XUk9K4ENXuB, value, "SettlementS"))
			{
				Ud89KGakG6B();
			}
		}
	}

	public string SegmentConfig
	{
		get
		{
			return b519KosDj5v;
		}
		set
		{
			if (Jg19gEEACcY(ref b519KosDj5v, value, "SegmentConfig"))
			{
				crF9K6skFUA();
			}
		}
	}

	public double RtkNen
	{
		get
		{
			return OyQ9Kkt26Th;
		}
		set
		{
			Jg19gEEACcY(ref OyQ9Kkt26Th, value, "RtkNen");
		}
	}

	public double RtkKeo
	{
		get
		{
			return edA9KA5AR1Y;
		}
		set
		{
			Jg19gEEACcY(ref edA9KA5AR1Y, value, "RtkKeo");
		}
	}

	public double RdDat
	{
		get
		{
			return J2F9KFsSRse;
		}
		set
		{
			Jg19gEEACcY(ref J2F9KFsSRse, value, "RdDat");
		}
	}

	public double RcVatLieu
	{
		get
		{
			return N0r9KYI7rHZ;
		}
		set
		{
			Jg19gEEACcY(ref N0r9KYI7rHZ, value, "RcVatLieu");
		}
	}

	public string RkText
	{
		get
		{
			return tvU9KdxH6J0;
		}
		set
		{
			Jg19gEEACcY(ref tvU9KdxH6J0, value, "RkText");
		}
	}

	public string SoilDetailText
	{
		get
		{
			return EQ09Kpvr9i0;
		}
		set
		{
			Jg19gEEACcY(ref EQ09Kpvr9i0, value, "SoilDetailText");
		}
	}

	public string CzText
	{
		get
		{
			return M3e9KtbRUZE;
		}
		set
		{
			Jg19gEEACcY(ref M3e9KtbRUZE, value, "CzText");
		}
	}

	public string MatDetailText
	{
		get
		{
			return MJF9KzJ0VvR;
		}
		set
		{
			Jg19gEEACcY(ref MJF9KzJ0VvR, value, "MatDetailText");
		}
	}

	public bool IsSoilGov
	{
		get
		{
			return sP89EVwlBYo;
		}
		set
		{
			if (Jg19gEEACcY(ref sP89EVwlBYo, value, "IsSoilGov"))
			{
				OnPropertyChanged("GovBadgeText");
			}
		}
	}

	public string GovBadgeText
	{
		get
		{
			if (!IsSoilGov)
			{
				return "VẬT LIỆU";
			}
			return "ĐẤT NỀN";
		}
	}

	public string SideRcBadgeText
	{
		get
		{
			return jXA9EnQqlDk;
		}
		set
		{
			Jg19gEEACcY(ref jXA9EnQqlDk, value, "SideRcBadgeText");
		}
	}

	public string SideAsTagText
	{
		get
		{
			return emb9EsB8cs6;
		}
		set
		{
			Jg19gEEACcY(ref emb9EsB8cs6, value, "SideAsTagText");
		}
	}

	public string SliderValDisplayText
	{
		get
		{
			return OgT9EHwepBJ;
		}
		set
		{
			Jg19gEEACcY(ref OgT9EHwepBJ, value, "SliderValDisplayText");
		}
	}

	public bool IsPileModalOpen
	{
		get
		{
			return Pci9ENpynts;
		}
		set
		{
			Jg19gEEACcY(ref Pci9ENpynts, value, "IsPileModalOpen");
		}
	}

	public bool IsGeoModalOpen
	{
		get
		{
			return TFH9EcmfL9L;
		}
		set
		{
			Jg19gEEACcY(ref TFH9EcmfL9L, value, "IsGeoModalOpen");
		}
	}

	public bool IsCompareModalOpen
	{
		get
		{
			return OlI9ETsEuCj;
		}
		set
		{
			Jg19gEEACcY(ref OlI9ETsEuCj, value, "IsCompareModalOpen");
		}
	}

	public bool IsExcelModalOpen
	{
		get
		{
			return TKl9E3q2YT4;
		}
		set
		{
			Jg19gEEACcY(ref TKl9E3q2YT4, value, "IsExcelModalOpen");
		}
	}

	public bool IsBottomCollapsed
	{
		get
		{
			return Yyo9EZIekKu;
		}
		set
		{
			if (Jg19gEEACcY(ref Yyo9EZIekKu, value, "IsBottomCollapsed"))
			{
				BottomToggleText = ((!value) ? "Thu gọn bảng" : "Mở rộng bảng");
			}
		}
	}

	public string BottomToggleText
	{
		get
		{
			return OqO9EP1Hfoc;
		}
		set
		{
			Jg19gEEACcY(ref OqO9EP1Hfoc, value, "BottomToggleText");
		}
	}

	public string ActiveBottomTab
	{
		get
		{
			return SsG9ERBjQUI;
		}
		set
		{
			Jg19gEEACcY(ref SsG9ERBjQUI, value, "ActiveBottomTab");
		}
	}

	public int CheckedCompareCount => Enumerable.Count(Piles, (PileTypeDefinition p) => p.Checked);

	public event Action RequestRedraw
	{
		[CompilerGenerated]
		add
		{
			Action action = I4T9EJuPuHf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref I4T9EJuPuHf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = I4T9EJuPuHf;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref I4T9EJuPuHf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public SucChiuTaiCocViewModel()
	{
		AyQ9KBgPv7P();
		Ud89KGakG6B();
	}

	private void AyQ9KBgPv7P()
	{
		Piles = new ObservableCollection<PileTypeDefinition>
		{
			new PileTypeDefinition
			{
				Id = "P1",
				Name = "C25x25",
				Checked = true,
				Type = "CocDongEp",
				Shape = "Vuong",
				D = 250.0,
				L = 12.0,
				Conc = "B20",
				SteelGrade = "CB300-V",
				RebarCount = 4,
				RebarDia = 16,
				UnitPrice = 290000.0
			},
			new PileTypeDefinition
			{
				Id = "P2",
				Name = "C30x30",
				Checked = true,
				Type = "CocDongEp",
				Shape = "Vuong",
				D = 300.0,
				L = 14.0,
				Conc = "B25",
				SteelGrade = "CB300-V",
				RebarCount = 4,
				RebarDia = 18,
				UnitPrice = 390000.0
			},
			new PileTypeDefinition
			{
				Id = "P3",
				Name = "C35x35",
				Checked = true,
				Type = "CocDongEp",
				Shape = "Vuong",
				D = 350.0,
				L = 14.0,
				Conc = "B25",
				SteelGrade = "CB400-V",
				RebarCount = 4,
				RebarDia = 20,
				UnitPrice = 510000.0
			},
			new PileTypeDefinition
			{
				Id = "P4",
				Name = "C40x40",
				Checked = true,
				Type = "CocDongEp",
				Shape = "Vuong",
				D = 400.0,
				L = 14.0,
				Conc = "B25",
				SteelGrade = "CB400-V",
				RebarCount = 8,
				RebarDia = 18,
				UnitPrice = 650000.0
			},
			new PileTypeDefinition
			{
				Id = "P5",
				Name = "PHC-D400",
				Checked = true,
				Type = "CocDongEp",
				Shape = "OngLyTam",
				D = 400.0,
				L = 16.0,
				Conc = "B60",
				SteelGrade = "CB500-V",
				RebarCount = 10,
				RebarDia = 10,
				UnitPrice = 590000.0
			},
			new PileTypeDefinition
			{
				Id = "P6",
				Name = "D800 Nhoi",
				Checked = false,
				Type = "CocNhoi",
				Shape = "Tron",
				D = 800.0,
				L = 22.0,
				Conc = "B30",
				SteelGrade = "CB400-V",
				RebarCount = 14,
				RebarDia = 20,
				UnitPrice = 2400000.0
			}
		};
		fNa9KqlYyqw = Piles[2];
		BoreholeData boreholeData2 = new BoreholeData
		{
			Id = "HK1",
			Name = "HK1 - Sét dẻo cứng 14m",
			TopZ = 0.0,
			GWT = 2.5,
			Layers = new ObservableCollection<PileSoilLayer>
			{
				new PileSoilLayer
				{
					Name = "Lớp 1: Sét dẻo mềm",
					Thickness = 3.5,
					SPT = 6,
					IL = 0.55,
					IsCohesive = true,
					ColorHex = "#7B341E"
				},
				new PileSoilLayer
				{
					Name = "Lớp 2: Sét dẻo cứng",
					Thickness = 7.5,
					SPT = 18,
					IL = 0.25,
					IsCohesive = true,
					ColorHex = "#9C4221"
				},
				new PileSoilLayer
				{
					Name = "Lớp 3: Sét pha cứng",
					Thickness = 6.0,
					SPT = 58,
					IL = 0.05,
					IsCohesive = true,
					ColorHex = "#D69E2E"
				},
				new PileSoilLayer
				{
					Name = "Lớp 4: Đá bột kết phong hóa",
					Thickness = 8.0,
					SPT = 85,
					IL = 0.0,
					IsCohesive = false,
					ColorHex = "#2D3748"
				}
			}
		};
		PileCapacityCalculator.n0U9KToJ0EN(boreholeData2);
		BoreholeData boreholeData3 = new BoreholeData
		{
			Id = "HK2",
			Name = "HK2 - Cát thô 11m",
			TopZ = 0.0,
			GWT = 1.8,
			Layers = new ObservableCollection<PileSoilLayer>
			{
				new PileSoilLayer
				{
					Name = "Lớp 1: Bùn sét chảy",
					Thickness = 4.0,
					SPT = 2,
					IL = 0.85,
					IsCohesive = true,
					ColorHex = "#4A5568"
				},
				new PileSoilLayer
				{
					Name = "Lớp 2: Cát pha chặt vừa",
					Thickness = 6.0,
					SPT = 15,
					IL = 0.0,
					IsCohesive = false,
					ColorHex = "#D69E2E"
				},
				new PileSoilLayer
				{
					Name = "Lớp 3: Cát thô cuội sỏi chặt",
					Thickness = 12.0,
					SPT = 42,
					IL = 0.0,
					IsCohesive = false,
					ColorHex = "#C05621"
				}
			}
		};
		PileCapacityCalculator.n0U9KToJ0EN(boreholeData3);
		BoreholeData boreholeData4 = new BoreholeData
		{
			Id = "HK3",
			Name = "HK3 - Đá bột kết 22m",
			TopZ = 0.0,
			GWT = 3.0,
			Layers = new ObservableCollection<PileSoilLayer>
			{
				new PileSoilLayer
				{
					Name = "Lớp 1: Đất lấp san nền",
					Thickness = 2.0,
					SPT = 4,
					IL = 0.6,
					IsCohesive = true,
					ColorHex = "#744210"
				},
				new PileSoilLayer
				{
					Name = "Lớp 2: Sét dẻo mềm",
					Thickness = 8.0,
					SPT = 10,
					IL = 0.45,
					IsCohesive = true,
					ColorHex = "#975A16"
				},
				new PileSoilLayer
				{
					Name = "Lớp 3: Đá phong hóa nứt nẻ",
					Thickness = 15.0,
					SPT = 65,
					IL = 0.0,
					IsCohesive = false,
					ColorHex = "#2D3748"
				}
			}
		};
		PileCapacityCalculator.n0U9KToJ0EN(boreholeData4);
		Boreholes = new ObservableCollection<BoreholeData> { boreholeData2, boreholeData3, boreholeData4 };
		lHE9KaI8Vyw = boreholeData2;
		e8e9KKMiyjr = fNa9KqlYyqw.L;
		AWf9KhB94d3();
	}

	public void Ud89KGakG6B()
	{
		if (ActivePile == null || CurrentBorehole == null)
		{
			return;
		}
		PileCapacityCalculator.JwP9KNZ8nuM(ActivePile, out var double_, out var double_2, out var double_3, out var double_4);
		RcVatLieu = Math.Round(double_);
		SideRcBadgeText = $"Pvl = {RcVatLieu:N0} kN";
		SideAsTagText = $"{ActivePile.AsCm2:F1} cm²";
		MatDetailText = $"φ = {double_3:F2} • λ = {double_4:F1}";
		List<PileCapacityByDepthRow> list = PileCapacityCalculator.MCg9KchrrxO(CurrentBorehole, ActivePile, GammaK);
		DetailedMeterList.Clear();
		foreach (PileCapacityByDepthRow item in list)
		{
			DetailedMeterList.Add(item);
		}
		int index = Math.Min(list.Count - 1, (int)Math.Round(SelectedL));
		PileCapacityByDepthRow pileCapacityByDepthRow = list[index];
		RdDat = pileCapacityByDepthRow.Rd;
		RtkNen = Math.Min(RdDat, RcVatLieu);
		RtkKeo = Math.Min(pileCapacityByDepthRow.RdPull, double_2);
		IsSoilGov = RdDat < RcVatLieu;
		RkText = $"Rk = {Math.Round(pileCapacityByDepthRow.Ru):N0} kN";
		SoilDetailText = $"Mui: {Math.Round(pileCapacityByDepthRow.Rub):N0} • Than: {Math.Round(pileCapacityByDepthRow.CumRuf):N0}";
		double value = ((!(SettlementS > 0.0)) ? 0.0 : (RtkNen / SettlementS));
		CzText = $"Cz = {value:F1} kN/cm";
		nDq9KwrjE4o(list);
		a739KQBPAbG(pileCapacityByDepthRow);
		crF9K6skFUA();
		BG09Kri1v7R();
		OnPropertyChanged("CheckedCompareCount");
		I4T9EJuPuHf?.Invoke();
	}

	private void AWf9KhB94d3()
	{
		SliderValDisplayText = $"L = {SelectedL:F1} m";
	}

	private void nDq9KwrjE4o(List<PileCapacityByDepthRow> list_0)
	{
		OptimizationList.Clear();
		foreach (PileLengthOptimizationItem item in PileCapacityCalculator.fwE9KPhdCcV(list_0, ActivePile.D / 1000.0))
		{
			OptimizationList.Add(item);
		}
	}

	private void a739KQBPAbG(PileCapacityByDepthRow pileCapacityByDepthRow_0)
	{
		MethodComparisonList.Clear();
		foreach (PileMethodComparisonItem item in PileCapacityCalculator.ps99KRIuUyC(pileCapacityByDepthRow_0))
		{
			MethodComparisonList.Add(item);
		}
	}

	private void crF9K6skFUA()
	{
		if (ActivePile == null)
		{
			return;
		}
		BomList.Clear();
		foreach (PileBomItem item in PileCapacityCalculator.HO29KJVv6cg(ActivePile))
		{
			BomList.Add(item);
		}
	}

	public void BG09Kri1v7R()
	{
		if (CurrentBorehole == null)
		{
			return;
		}
		EconomicComparisonList.Clear();
		foreach (PileEconomicComparisonItem item in PileCapacityCalculator.fI89KD7ma4W(Piles.ToList(), CurrentBorehole, GammaK))
		{
			EconomicComparisonList.Add(item);
		}
	}

	public void IGb9KX5Asjr(double double_7)
	{
		double num = SelectedL + double_7;
		if (!(num >= 2.0))
		{
			num = 2.0;
		}
		if (num > 25.0)
		{
			num = 25.0;
		}
		SelectedL = num;
	}

	public void IgJ9K0c9kI3(double double_7)
	{
		SelectedL = double_7;
	}

	public void UVj9K2PtuAm()
	{
		int value = Piles.Count + 1;
		PileTypeDefinition pileTypeDefinition = new PileTypeDefinition
		{
			Id = "P" + DateTime.Now.Ticks,
			Name = $"Coc #{value}",
			Checked = true,
			Type = "CocDongEp",
			Shape = "Vuong",
			D = 350.0,
			L = 14.0,
			Conc = "B25",
			SteelGrade = "CB400-V",
			RebarCount = 4,
			RebarDia = 20,
			UnitPrice = 500000.0
		};
		Piles.Add(pileTypeDefinition);
		ActivePile = pileTypeDefinition;
	}

	public void PuP9KfYrXS8()
	{
		if (ActivePile != null)
		{
			PileTypeDefinition pileTypeDefinition = ActivePile.YAi9ab9MOHy();
			Piles.Add(pileTypeDefinition);
			ActivePile = pileTypeDefinition;
		}
	}

	public void nFi9KISVo4M()
	{
		if (Piles.Count > 1)
		{
			PileTypeDefinition activePile = ActivePile;
			int num = Piles.IndexOf(activePile);
			Piles.Remove(activePile);
			ActivePile = Piles[Math.Max(0, num - 1)];
		}
	}

	public void jPw9Kyml96y(bool bool_6)
	{
		foreach (PileTypeDefinition pile in Piles)
		{
			pile.Checked = bool_6;
		}
		OnPropertyChanged("CheckedCompareCount");
		BG09Kri1v7R();
	}

	public void LVw9KSGTbYD()
	{
		string text = "HK" + (Boreholes.Count + 1);
		BoreholeData boreholeData2 = new BoreholeData
		{
			Id = text,
			Name = text + " - Hố khoan mới",
			TopZ = 0.0,
			GWT = 2.5,
			Layers = new ObservableCollection<PileSoilLayer>
			{
				new PileSoilLayer
				{
					Name = "Lớp 1: Sét dẻo mềm",
					Thickness = 4.0,
					SPT = 8,
					IL = 0.5,
					IsCohesive = true,
					ColorHex = "#7B341E"
				},
				new PileSoilLayer
				{
					Name = "Lớp 2: Cát chặt vừa",
					Thickness = 8.0,
					SPT = 22,
					IL = 0.0,
					IsCohesive = false,
					ColorHex = "#C05621"
				},
				new PileSoilLayer
				{
					Name = "Lớp 3: Sét cứng phong hóa",
					Thickness = 10.0,
					SPT = 50,
					IL = 0.1,
					IsCohesive = true,
					ColorHex = "#D69E2E"
				}
			}
		};
		PileCapacityCalculator.n0U9KToJ0EN(boreholeData2);
		Boreholes.Add(boreholeData2);
		CurrentBorehole = boreholeData2;
	}

	public void lg69KWAuPKF()
	{
		if (Boreholes.Count > 1)
		{
			BoreholeData currentBorehole = CurrentBorehole;
			int num = Boreholes.IndexOf(currentBorehole);
			Boreholes.Remove(currentBorehole);
			CurrentBorehole = Boreholes[Math.Max(0, num - 1)];
		}
	}

	public void OyZ9K8fNw35()
	{
		if (CurrentBorehole != null)
		{
			CurrentBorehole.Layers.Add(new PileSoilLayer
			{
				Name = $"Lớp {CurrentBorehole.Layers.Count + 1}: Cát pha",
				Thickness = 4.0,
				SPT = 20,
				IL = 0.0,
				IsCohesive = false,
				ColorHex = "#C05621"
			});
			CurrentBorehole.SptMeters.Clear();
			PileCapacityCalculator.n0U9KToJ0EN(CurrentBorehole);
			Ud89KGakG6B();
		}
	}

	public void q1q9K5qN52E(PileSoilLayer pileSoilLayer_0)
	{
		if (CurrentBorehole != null && CurrentBorehole.Layers.Count > 1)
		{
			CurrentBorehole.Layers.Remove(pileSoilLayer_0);
			CurrentBorehole.SptMeters.Clear();
			PileCapacityCalculator.n0U9KToJ0EN(CurrentBorehole);
			Ud89KGakG6B();
		}
	}

	public void xUc9Ku8m2nB(string string_11)
	{
		if (string.IsNullOrWhiteSpace(string_11) || CurrentBorehole == null)
		{
			return;
		}
		string[] array = string_11.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		ObservableCollection<PileSoilLayer> observableCollection = new ObservableCollection<PileSoilLayer>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('\t');
			if (array2.Length >= 2)
			{
				string text = array2[0].Trim();
				if (string.IsNullOrEmpty(text))
				{
					text = $"Lop {i + 1}";
				}
				double.TryParse(array2[1], out var result);
				if (result <= 0.0)
				{
					result = 4.0;
				}
				int result2 = 10;
				if (array2.Length > 2)
				{
					int.TryParse(array2[2], out result2);
				}
				double result3 = 0.3;
				if (array2.Length > 3)
				{
					double.TryParse(array2[3], out result3);
				}
				bool flag = true;
				if (array2.Length > 4)
				{
					string text2 = array2[4].Trim().ToLower();
					flag = text2 == "1" || text2.Contains("dinh") || text2.Contains("cohesive");
				}
				observableCollection.Add(new PileSoilLayer
				{
					Name = text,
					Thickness = result,
					SPT = result2,
					IL = result3,
					IsCohesive = flag,
					ColorHex = (flag ? "#7B341E" : "#C05621")
				});
			}
		}
		if (observableCollection.Count > 0)
		{
			CurrentBorehole.Layers = observableCollection;
			CurrentBorehole.SptMeters.Clear();
			PileCapacityCalculator.n0U9KToJ0EN(CurrentBorehole);
			Ud89KGakG6B();
		}
	}

	public void tCN9K1rC1sV()
	{
		IsBottomCollapsed = !IsBottomCollapsed;
	}

	internal static bool HuJNfv6sa5OXuyEmJiDA()
	{
		return SKwNtR6sgcKr3bffV723 == null;
	}
}
