using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class TinhVachDonViewModel : INotifyPropertyChanged
{
	private readonly UIApplication uyHjt5bflu6;

	private int GBwjtuuU5LV;

	private ObservableCollection<PierSectionItem> PLXjt10A6WI;

	private ObservableCollection<PierForceInputItem> TVGjt7h0NFY;

	private ObservableCollection<PierDcResultItem> EZSjtO9BrI7;

	private WallSectionGeometry HwNjtqIMmiE;

	private ObservableCollection<StoryRebarRule> XgAjtguocmy;

	private ObservableCollection<PierForceDemand> nqWjtaXy3pk;

	private PierForceDemand? hGfjtKodXPu;

	private MeshedSectionData? jsHjtE3UlBT;

	private List<InteractionPoint>? CbMjt4Aal4O;

	private List<InteractionPoint>? Ogpjto1Oq5R;

	private List<SectionTriangle>? WXcjtkmc4TH;

	private string UqRjtAQ8lhL = "CB6 (Động Đất EQX)";

	private double B1fjtFqWmhp = 0.812;

	private double pfAjtYdFHwQ = 0.376;

	private bool venjtdQ4cPd = true;

	private bool cHRjtpUBhao = true;

	private string FUmjttrpecA = "CORE1";

	private string eSZjtzTR0gk = "Story 01";

	private double SFkjzVSNyL7;

	private double GfojznYDk7Z = 150.0;

	private InteractionSurfaceMesh? aUhjzs8sCcE;

	private (List<InteractionPoint>, List<InteractionPoint>, List<InteractionPoint>)? cY2jzHpv9kJ;

	private SectionStrainAnalysisResult? XNpjzU2STTw;

	private PierSectionItem? tH6jzLIW9PO;

	private PierForceInputItem? gE8jzCREwPi;

	private int UdtjziMsZWw;

	private ObservableCollection<PierCheckResultItem> LkJjzehKZ0x = new ObservableCollection<PierCheckResultItem>();

	private static object H1ZdS1674KbwLFif3CZH;

	public WallSectionGeometry KtvParams
	{
		get
		{
			return HwNjtqIMmiE;
		}
		set
		{
			HwNjtqIMmiE = value;
			OnPropertyChanged("KtvParams");
		}
	}

	public ObservableCollection<StoryRebarRule> StoryRules
	{
		get
		{
			return XgAjtguocmy;
		}
		set
		{
			XgAjtguocmy = value;
			OnPropertyChanged("StoryRules");
		}
	}

	public ObservableCollection<PierForceDemand> KtvResults
	{
		get
		{
			return nqWjtaXy3pk;
		}
		set
		{
			nqWjtaXy3pk = value;
			OnPropertyChanged("KtvResults");
		}
	}

	public PierForceDemand? SelectedKtvResult
	{
		get
		{
			return hGfjtKodXPu;
		}
		set
		{
			hGfjtKodXPu = value;
			OnPropertyChanged("SelectedKtvResult");
			sG2jt0sVQal();
		}
	}

	public MeshedSectionData? CurrentMesh
	{
		get
		{
			return jsHjtE3UlBT;
		}
		private set
		{
			jsHjtE3UlBT = value;
			OnPropertyChanged("CurrentMesh");
		}
	}

	public List<InteractionPoint>? CurrentSlice
	{
		get
		{
			return CbMjt4Aal4O;
		}
		private set
		{
			CbMjt4Aal4O = value;
			OnPropertyChanged("CurrentSlice");
		}
	}

	public string GoverningComboText
	{
		get
		{
			return UqRjtAQ8lhL;
		}
		set
		{
			UqRjtAQ8lhL = value;
			OnPropertyChanged("GoverningComboText");
		}
	}

	public double MaxCapacityFactor
	{
		get
		{
			return B1fjtFqWmhp;
		}
		set
		{
			B1fjtFqWmhp = value;
			OnPropertyChanged("MaxCapacityFactor");
			OnPropertyChanged("OverallStatusText");
		}
	}

	public double MaxSeismicNu
	{
		get
		{
			return pfAjtYdFHwQ;
		}
		set
		{
			pfAjtYdFHwQ = value;
			OnPropertyChanged("MaxSeismicNu");
			OnPropertyChanged("OverallStatusText");
		}
	}

	public bool CheckSeismicNu
	{
		get
		{
			return cHRjtpUBhao;
		}
		set
		{
			if (cHRjtpUBhao != value)
			{
				cHRjtpUBhao = value;
				OnPropertyChanged("CheckSeismicNu");
				OnPropertyChanged("OverallStatusText");
				aCXjtXwFP48();
			}
		}
	}

	public bool IsCurrentPassed
	{
		get
		{
			return venjtdQ4cPd;
		}
		set
		{
			venjtdQ4cPd = value;
			OnPropertyChanged("IsCurrentPassed");
			OnPropertyChanged("OverallStatusText");
		}
	}

	public string OverallStatusText
	{
		get
		{
			bool flag = MaxCapacityFactor <= 1.0;
			bool flag2 = !cHRjtpUBhao || MaxSeismicNu <= 0.4;
			if (flag & flag2)
			{
				return "ĐẠT";
			}
			if (flag || flag2)
			{
				if (flag2)
				{
					return "VƯỢT CF (Uốn Nén)";
				}
				return "VƯỢT ν (Nén Động Đất)";
			}
			return "VƯỢT CẢ 2 (CF & ν)";
		}
	}

	public List<InteractionPoint>? CurrentHorizontalSlice
	{
		get
		{
			return Ogpjto1Oq5R;
		}
		set
		{
			Ogpjto1Oq5R = value;
			OnPropertyChanged("CurrentHorizontalSlice");
		}
	}

	public List<SectionTriangle>? CurrentCompressionTriangles
	{
		get
		{
			return WXcjtkmc4TH;
		}
		set
		{
			WXcjtkmc4TH = value;
			OnPropertyChanged("CurrentCompressionTriangles");
		}
	}

	public double CurrentNeutralAxisTheta
	{
		get
		{
			return SFkjzVSNyL7;
		}
		set
		{
			SFkjzVSNyL7 = value;
			OnPropertyChanged("CurrentNeutralAxisTheta");
		}
	}

	public double CurrentNeutralAxisDepth
	{
		get
		{
			return GfojznYDk7Z;
		}
		set
		{
			GfojznYDk7Z = value;
			OnPropertyChanged("CurrentNeutralAxisDepth");
		}
	}

	public InteractionSurfaceMesh? Current3DHull
	{
		get
		{
			return aUhjzs8sCcE;
		}
		set
		{
			aUhjzs8sCcE = value;
			OnPropertyChanged("Current3DHull");
		}
	}

	public (List<InteractionPoint> Pos, List<InteractionPoint> Neg, List<InteractionPoint> Closed)? CurrentFullSlice2Branches
	{
		get
		{
			return cY2jzHpv9kJ;
		}
		set
		{
			cY2jzHpv9kJ = value;
			OnPropertyChanged("CurrentFullSlice2Branches");
		}
	}

	public SectionStrainAnalysisResult? CurrentStrainStressResult
	{
		get
		{
			return XNpjzU2STTw;
		}
		set
		{
			XNpjzU2STTw = value;
			OnPropertyChanged("CurrentStrainStressResult");
		}
	}

	public ObservableCollection<PierSectionItem> Walls
	{
		get
		{
			return PLXjt10A6WI;
		}
		set
		{
			PLXjt10A6WI = value;
			OnPropertyChanged("Walls");
		}
	}

	public PierSectionItem? SelectedWall
	{
		get
		{
			return tH6jzLIW9PO;
		}
		set
		{
			tH6jzLIW9PO = value;
			OnPropertyChanged("SelectedWall");
			if (value != null)
			{
				cCEjtQlayhT(value);
			}
		}
	}

	public ObservableCollection<PierForceInputItem> Forces
	{
		get
		{
			return TVGjt7h0NFY;
		}
		set
		{
			TVGjt7h0NFY = value;
			OnPropertyChanged("Forces");
		}
	}

	public PierForceInputItem? SelectedForce
	{
		get
		{
			return gE8jzCREwPi;
		}
		set
		{
			gE8jzCREwPi = value;
			OnPropertyChanged("SelectedForce");
		}
	}

	public ObservableCollection<PierDcResultItem> Results
	{
		get
		{
			return EZSjtO9BrI7;
		}
		set
		{
			EZSjtO9BrI7 = value;
			OnPropertyChanged("Results");
		}
	}

	public int SelectedBottomTabIndex
	{
		get
		{
			return UdtjziMsZWw;
		}
		set
		{
			if (UdtjziMsZWw != value)
			{
				UdtjziMsZWw = value;
				OnPropertyChanged("SelectedBottomTabIndex");
			}
		}
	}

	public string SelectedPier
	{
		get
		{
			return FUmjttrpecA;
		}
		set
		{
			if (FUmjttrpecA != value)
			{
				FUmjttrpecA = value;
				OnPropertyChanged("SelectedPier");
				OnPropertyChanged("CurrentPierStoryText");
				ek0jtrvhWpp(value);
			}
		}
	}

	public string SelectedStory
	{
		get
		{
			return eSZjtzTR0gk;
		}
		set
		{
			if (eSZjtzTR0gk != value)
			{
				eSZjtzTR0gk = value;
				OnPropertyChanged("SelectedStory");
				OnPropertyChanged("CurrentPierStoryText");
			}
		}
	}

	public string CurrentPierStoryText => SelectedPier + " (" + SelectedStory + ")";

	public int MeshElementsCount => (CurrentMesh?.Triangles?.Count).GetValueOrDefault();

	public int SelectedTabIndex
	{
		get
		{
			return GBwjtuuU5LV;
		}
		set
		{
			if (GBwjtuuU5LV != value)
			{
				GBwjtuuU5LV = value;
				OnPropertyChanged("SelectedTabIndex");
			}
		}
	}

	public ObservableCollection<PierCheckResultItem> BatchSummaryResults
	{
		get
		{
			return LkJjzehKZ0x;
		}
		set
		{
			LkJjzehKZ0x = value;
			OnPropertyChanged("BatchSummaryResults");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public TinhVachDonViewModel(UIApplication uiapplication_1)
	{
		uyHjt5bflu6 = uiapplication_1;
		GBwjtuuU5LV = 0;
		HwNjtqIMmiE = new WallSectionGeometry
		{
			ShapeType = WallSectionShapeType.Shape401,
			Lx = 2800.0,
			Ly = 2400.0,
			T1 = 300.0,
			T2 = 300.0,
			T3 = 300.0,
			T4 = 300.0,
			L1 = 600.0,
			L2 = 600.0,
			Cover = 30.0,
			BoundaryLengthLb = 600.0,
			DiameterGroupA = 25.0,
			BarsPerBoundaryCorner = 8,
			DiameterGroupB = 16.0,
			SpacingGroupB = 200.0
		};
		XgAjtguocmy = new ObservableCollection<StoryRebarRule>
		{
			new StoryRebarRule
			{
				RuleId = 1,
				RuleName = "Tầng 1 → Tầng 5 (Hầm & Khối Đế)",
				DiameterGroupA = 25.0,
				DiameterGroupB = 16.0,
				SpacingGroupB = 200.0,
				BoundaryLengthLb = 600.0,
				Note = "Chịu lực lớn nhất, ngàm móng",
				AppliedStories = new List<string> { "Tầng 1", "Tầng 2", "Tầng 3", "Tầng 4", "Tầng 5", "Story 01", "Story 02", "Story 03", "Story 04", "Story 05" }
			},
			new StoryRebarRule
			{
				RuleId = 2,
				RuleName = "Tầng 6 → Tầng 15 (Thân Tháp Dưới)",
				DiameterGroupA = 22.0,
				DiameterGroupB = 14.0,
				SpacingGroupB = 200.0,
				BoundaryLengthLb = 500.0,
				Note = "Nội lực giảm dần",
				AppliedStories = new List<string> { "Tầng 6", "Tầng 7", "Tầng 8", "Tầng 9", "Tầng 10", "Tầng 11", "Tầng 12", "Tầng 13", "Tầng 14", "Tầng 15" }
			},
			new StoryRebarRule
			{
				RuleId = 3,
				RuleName = "Tầng 16 → Tầng 28 (Thân Tháp Trên)",
				DiameterGroupA = 20.0,
				DiameterGroupB = 12.0,
				SpacingGroupB = 200.0,
				BoundaryLengthLb = 400.0,
				Note = "Cấu tạo & tải trọng gió đỉnh",
				AppliedStories = new List<string> { "Tầng 16", "Tầng 17", "Tầng 18", "Tầng 19", "Tầng 20", "Tầng 25", "Tầng 28" }
			}
		};
		nqWjtaXy3pk = new ObservableCollection<PierForceDemand>();
		PLXjt10A6WI = new ObservableCollection<PierSectionItem>
		{
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				Shape = "Lõi thang (Shape 401)",
				Length = 2800.0,
				Thickness = 300.0,
				FlangeWidth = 2400.0,
				ConcreteGrade = "B30",
				SteelGrade = "CB400-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 30.0,
				BoundaryRebarCount = 8.0,
				BoundaryRebarDia = 25.0,
				BoundaryLength = 600.0,
				DistributedRebarCount = 12.0,
				DistributedRebarDia = 16.0,
				RebarSpacing = 200.0,
				ConsiderSlenderness = false,
				StoryHeight = 3600.0
			},
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 06",
				Shape = "Lõi thang (Shape 401)",
				Length = 2800.0,
				Thickness = 300.0,
				FlangeWidth = 2400.0,
				ConcreteGrade = "B30",
				SteelGrade = "CB400-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 30.0,
				BoundaryRebarCount = 8.0,
				BoundaryRebarDia = 22.0,
				BoundaryLength = 500.0,
				DistributedRebarCount = 12.0,
				DistributedRebarDia = 14.0,
				RebarSpacing = 200.0,
				ConsiderSlenderness = false,
				StoryHeight = 3300.0
			},
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "W1",
				Story = "Story 01",
				Shape = "Chữ nhật",
				Length = 2000.0,
				Thickness = 300.0,
				ConcreteGrade = "B30",
				SteelGrade = "CB400-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 30.0,
				BoundaryRebarCount = 6.0,
				BoundaryRebarDia = 22.0,
				BoundaryLength = 500.0,
				DistributedRebarCount = 10.0,
				DistributedRebarDia = 14.0,
				RebarSpacing = 200.0,
				ConsiderSlenderness = false,
				StoryHeight = 3600.0
			},
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "W1",
				Story = "Story 06",
				Shape = "Chữ nhật",
				Length = 2000.0,
				Thickness = 300.0,
				ConcreteGrade = "B30",
				SteelGrade = "CB400-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 30.0,
				BoundaryRebarCount = 6.0,
				BoundaryRebarDia = 20.0,
				BoundaryLength = 400.0,
				DistributedRebarCount = 10.0,
				DistributedRebarDia = 12.0,
				RebarSpacing = 200.0,
				ConsiderSlenderness = false,
				StoryHeight = 3300.0
			},
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "WL",
				Story = "Story 01",
				Shape = "Chữ L",
				Length = 2500.0,
				Thickness = 300.0,
				FlangeWidth = 1800.0,
				ConcreteGrade = "B35",
				SteelGrade = "CB500-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 30.0,
				BoundaryRebarCount = 10.0,
				BoundaryRebarDia = 25.0,
				BoundaryLength = 600.0,
				DistributedRebarCount = 14.0,
				DistributedRebarDia = 16.0,
				RebarSpacing = 150.0,
				ConsiderSlenderness = false,
				StoryHeight = 3600.0
			},
			new PierSectionItem
			{
				IsChecked = true,
				PierName = "WC",
				Story = "Story 01",
				Shape = "Chữ C",
				Length = 3200.0,
				Thickness = 350.0,
				FlangeWidth = 2200.0,
				ConcreteGrade = "B40",
				SteelGrade = "CB500-V",
				RebarArrangementType = "Tập trung 2 vùng biên",
				Cover = 35.0,
				BoundaryRebarCount = 12.0,
				BoundaryRebarDia = 28.0,
				BoundaryLength = 700.0,
				DistributedRebarCount = 18.0,
				DistributedRebarDia = 18.0,
				RebarSpacing = 150.0,
				ConsiderSlenderness = false,
				StoryHeight = 3600.0
			}
		};
		TVGjt7h0NFY = new ObservableCollection<PierForceInputItem>
		{
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB1 (1.2DL+1.6LL)",
				P = -22500.0,
				M3 = 4500.0,
				M2 = 1800.0,
				V2 = 1200.0,
				V3 = 650.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB2 (DL+LL+WX)",
				P = -16800.0,
				M3 = 8500.0,
				M2 = 2200.0,
				V2 = 1850.0,
				V3 = 550.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB3 (DL+LL-WX)",
				P = -15200.0,
				M3 = -8100.0,
				M2 = -1900.0,
				V2 = -1750.0,
				V3 = -500.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB4 (DL+LL+WY)",
				P = -17400.0,
				M3 = 2600.0,
				M2 = 6800.0,
				V2 = 600.0,
				V3 = 1600.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB5 (0.9DL+WX)",
				P = -9500.0,
				M3 = 8200.0,
				M2 = 2100.0,
				V2 = 1800.0,
				V3 = 520.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB6 (Động Đất EQX)",
				P = -18500.0,
				M3 = 9600.0,
				M2 = 2800.0,
				V2 = 2100.0,
				V3 = 700.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB7 (Động Đất EQY)",
				P = -18200.0,
				M3 = 3100.0,
				M2 = 7900.0,
				V2 = 750.0,
				V3 = 1950.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "CORE1",
				Story = "Story 01",
				LoadCombo = "CB8 (Tối Hạn Nén Max)",
				P = -26500.0,
				M3 = 2800.0,
				M2 = 1200.0,
				V2 = 550.0,
				V3 = 280.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "W1",
				Story = "Story 01",
				LoadCombo = "CB1 (1.2DL+1.6LL)",
				P = -4200.0,
				M3 = 1200.0,
				M2 = 150.0,
				V2 = 450.0,
				V3 = 80.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "W1",
				Story = "Story 01",
				LoadCombo = "CB2 (DL+LL+WX)",
				P = -3500.0,
				M3 = 1850.0,
				M2 = 220.0,
				V2 = 680.0,
				V3 = 90.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "W1",
				Story = "Story 01",
				LoadCombo = "CB6 (Động Đất EQX)",
				P = -3800.0,
				M3 = 2100.0,
				M2 = 280.0,
				V2 = 750.0,
				V3 = 110.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "WL",
				Story = "Story 01",
				LoadCombo = "CB2 (DL+LL+WX)",
				P = -6500.0,
				M3 = 2800.0,
				M2 = 1900.0,
				V2 = 850.0,
				V3 = 620.0,
				Location = "Bottom"
			},
			new PierForceInputItem
			{
				IsChecked = true,
				PierName = "WC",
				Story = "Story 01",
				LoadCombo = "CB6 (Động Đất EQX)",
				P = -21000.0,
				M3 = 8500.0,
				M2 = 6200.0,
				V2 = 1900.0,
				V3 = 1450.0,
				Location = "Bottom"
			}
		};
		EZSjtO9BrI7 = new ObservableCollection<PierDcResultItem>();
		aCXjtXwFP48();
	}

	public void cCEjtQlayhT(PierSectionItem pierSectionItem_1)
	{
		if (pierSectionItem_1 == null)
		{
			return;
		}
		FUmjttrpecA = pierSectionItem_1.PierName;
		eSZjtzTR0gk = pierSectionItem_1.Story;
		OnPropertyChanged("SelectedPier");
		OnPropertyChanged("SelectedStory");
		OnPropertyChanged("CurrentPierStoryText");
		string text = (pierSectionItem_1.Shape ?? "").ToUpperInvariant();
		if (text.Contains("401") || text.Contains("LÕI") || text.Contains("THANG"))
		{
			HwNjtqIMmiE.ShapeType = WallSectionShapeType.Shape401;
			HwNjtqIMmiE.Lx = ((pierSectionItem_1.Length <= 0.0) ? 2800.0 : pierSectionItem_1.Length);
			HwNjtqIMmiE.Ly = ((pierSectionItem_1.FlangeWidth <= 0.0) ? 2400.0 : pierSectionItem_1.FlangeWidth);
			HwNjtqIMmiE.T1 = ((pierSectionItem_1.Thickness <= 0.0) ? 300.0 : pierSectionItem_1.Thickness);
			HwNjtqIMmiE.T2 = ((pierSectionItem_1.Thickness <= 0.0) ? 300.0 : pierSectionItem_1.Thickness);
			HwNjtqIMmiE.T3 = ((pierSectionItem_1.Thickness <= 0.0) ? 300.0 : pierSectionItem_1.Thickness);
			HwNjtqIMmiE.T4 = ((pierSectionItem_1.Thickness <= 0.0) ? 300.0 : pierSectionItem_1.Thickness);
			HwNjtqIMmiE.L1 = 600.0;
			HwNjtqIMmiE.L2 = 600.0;
		}
		else if (!text.Contains("L") || text.Contains("LÕI"))
		{
			if (text.Contains("C"))
			{
				HwNjtqIMmiE.ShapeType = WallSectionShapeType.ShapeC;
			}
			else
			{
				HwNjtqIMmiE.ShapeType = WallSectionShapeType.Rect;
				HwNjtqIMmiE.RectL = ((pierSectionItem_1.Length <= 0.0) ? 2000.0 : pierSectionItem_1.Length);
				HwNjtqIMmiE.RectT = ((pierSectionItem_1.Thickness <= 0.0) ? 300.0 : pierSectionItem_1.Thickness);
			}
		}
		else
		{
			HwNjtqIMmiE.ShapeType = WallSectionShapeType.ShapeL;
		}
		if (pierSectionItem_1.BoundaryRebarDia > 0.0)
		{
			HwNjtqIMmiE.DiameterGroupA = pierSectionItem_1.BoundaryRebarDia;
		}
		if (!(pierSectionItem_1.DistributedRebarDia <= 0.0))
		{
			HwNjtqIMmiE.DiameterGroupB = pierSectionItem_1.DistributedRebarDia;
		}
		if (!(pierSectionItem_1.RebarSpacing <= 0.0))
		{
			HwNjtqIMmiE.SpacingGroupB = pierSectionItem_1.RebarSpacing;
		}
		if (!(pierSectionItem_1.BoundaryLength <= 0.0))
		{
			HwNjtqIMmiE.BoundaryLengthLb = pierSectionItem_1.BoundaryLength;
		}
		if (pierSectionItem_1.Cover > 0.0)
		{
			HwNjtqIMmiE.Cover = pierSectionItem_1.Cover;
		}
		OnPropertyChanged("KtvParams");
		aCXjtXwFP48();
	}

	public int HKtjt6jGPl1(string string_3)
	{
		if (!string.IsNullOrWhiteSpace(string_3))
		{
			int num = 0;
			string[] array = string_3.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				string[] array2 = text.Split('\t');
				if (array2.Length < 3)
				{
					continue;
				}
				string text2 = array2[0].Trim();
				if (text2.Equals("Pier", StringComparison.OrdinalIgnoreCase) || text2.Equals("Story", StringComparison.OrdinalIgnoreCase) || text2.Equals("Combo", StringComparison.OrdinalIgnoreCase) || text2.Equals("LoadCombo", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					PierForceInputItem pierForceInputItem2 = new PierForceInputItem
					{
						IsChecked = true,
						Location = "Bottom"
					};
					if (array2.Length < 8)
					{
						if (array2.Length >= 6)
						{
							pierForceInputItem2.PierName = FUmjttrpecA;
							pierForceInputItem2.Story = eSZjtzTR0gk;
							pierForceInputItem2.LoadCombo = array2[0].Trim();
							if (double.TryParse(array2[1].Trim(), out var result))
							{
								pierForceInputItem2.P = result;
							}
							if (double.TryParse(array2[2].Trim(), out var result2))
							{
								pierForceInputItem2.M3 = result2;
							}
							if (double.TryParse(array2[3].Trim(), out var result3))
							{
								pierForceInputItem2.M2 = result3;
							}
							if (double.TryParse(array2[4].Trim(), out var result4))
							{
								pierForceInputItem2.V2 = result4;
							}
							if (double.TryParse(array2[5].Trim(), out var result5))
							{
								pierForceInputItem2.V3 = result5;
							}
						}
					}
					else
					{
						pierForceInputItem2.PierName = array2[0].Trim();
						pierForceInputItem2.Story = array2[1].Trim();
						pierForceInputItem2.LoadCombo = array2[2].Trim();
						if (double.TryParse(array2[3].Trim(), out var result6))
						{
							pierForceInputItem2.P = result6;
						}
						if (double.TryParse(array2[4].Trim(), out var result7))
						{
							pierForceInputItem2.M3 = result7;
						}
						if (double.TryParse(array2[5].Trim(), out var result8))
						{
							pierForceInputItem2.M2 = result8;
						}
						if (double.TryParse(array2[6].Trim(), out var result9))
						{
							pierForceInputItem2.V2 = result9;
						}
						if (double.TryParse(array2[7].Trim(), out var result10))
						{
							pierForceInputItem2.V3 = result10;
						}
					}
					TVGjt7h0NFY.Add(pierForceInputItem2);
					num++;
				}
				catch
				{
				}
			}
			if (num > 0)
			{
				aCXjtXwFP48();
			}
			return num;
		}
		return 0;
	}

	public void ek0jtrvhWpp(string? string_3)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			return;
		}
		string text = string_3.ToUpperInvariant();
		if (text.Contains("CORE") || text.Contains("THANG") || text.Contains("401"))
		{
			HwNjtqIMmiE.ShapeType = WallSectionShapeType.Shape401;
			HwNjtqIMmiE.Lx = 2800.0;
			HwNjtqIMmiE.Ly = 2400.0;
			HwNjtqIMmiE.T1 = 300.0;
			HwNjtqIMmiE.T2 = 300.0;
			HwNjtqIMmiE.T3 = 300.0;
			HwNjtqIMmiE.T4 = 300.0;
			HwNjtqIMmiE.L1 = 600.0;
			HwNjtqIMmiE.L2 = 600.0;
			HwNjtqIMmiE.BoundaryLengthLb = 600.0;
			HwNjtqIMmiE.DiameterGroupA = 25.0;
			HwNjtqIMmiE.DiameterGroupB = 16.0;
		}
		else if (!text.Contains("WL") && !text.Contains("L-") && !text.Contains("_L"))
		{
			if (text.Contains("WC") || text.Contains("C-") || text.Contains("_C"))
			{
				HwNjtqIMmiE.ShapeType = WallSectionShapeType.ShapeC;
			}
			else
			{
				HwNjtqIMmiE.ShapeType = WallSectionShapeType.Rect;
				HwNjtqIMmiE.RectL = 2000.0;
				HwNjtqIMmiE.RectT = 300.0;
				HwNjtqIMmiE.BoundaryLengthLb = 400.0;
				HwNjtqIMmiE.DiameterGroupA = 20.0;
				HwNjtqIMmiE.DiameterGroupB = 14.0;
			}
		}
		else
		{
			HwNjtqIMmiE.ShapeType = WallSectionShapeType.ShapeL;
		}
		OnPropertyChanged("KtvParams");
		aCXjtXwFP48();
	}

	public void aCXjtXwFP48()
	{
		PierSectionItem? pierSectionItem2 = PLXjt10A6WI.FirstOrDefault();
		object obj;
		if (pierSectionItem2 != null)
		{
			obj = pierSectionItem2.ConcreteGrade;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B30";
		goto IL_0026;
		IL_004d:
		object obj2;
		SteelGradeInfo wIWiAANx8TOu1f0IVHqU_ = SteelGradeInfo.EBdNxu6Jj2q((string)obj2);
		CurrentMesh = WallSectionMesher.oZ8NmcayNkx(HwNjtqIMmiE);
		ConcreteGradeInfo concreteGradeInfo;
		InteractionDiagramCalculator etgs8GNmYRsyVyPMCJGB_ = new InteractionDiagramCalculator(CurrentMesh, concreteGradeInfo, wIWiAANx8TOu1f0IVHqU_);
		nqWjtaXy3pk.Clear();
		EZSjtO9BrI7.Clear();
		double lp5BaK6R9q2 = 0.0;
		double num = 0.0;
		string governingComboText = "—";
		bool flag = TVGjt7h0NFY.Select((PierForceInputItem f) => f.PierName).Distinct().Count() > 1;
		foreach (PierForceInputItem item in TVGjt7h0NFY)
		{
			if (item.IsChecked && (!flag || string.IsNullOrEmpty(FUmjttrpecA) || item.PierName.Equals(FUmjttrpecA, StringComparison.OrdinalIgnoreCase)))
			{
				double double_ = 0.0 - item.P;
				double m = item.M3;
				double m2 = item.M2;
				double v = item.V2;
				double v2 = item.V3;
				PierForceDemand pierForceDemand = PierDemandBuilder.CwjNj1ummtF(item.Story, item.PierName, item.LoadCombo, item.Location, double_, m, m2, v, v2, etgs8GNmYRsyVyPMCJGB_, concreteGradeInfo, CurrentMesh.TotalArea);
				nqWjtaXy3pk.Add(pierForceDemand);
				EZSjtO9BrI7.Add(new PierDcResultItem
				{
					PierName = item.PierName,
					Story = item.Story,
					LoadCombo = item.LoadCombo,
					P = item.P,
					M3 = item.M3,
					M2 = item.M2,
					Nu = pierForceDemand.CapacityN,
					Mxu = pierForceDemand.CapacityMx,
					Myu = pierForceDemand.CapacityMy,
					DCRatio = Math.Round(pierForceDemand.CapacityFactor, 3),
					Status = (pierForceDemand.IsOverallPassed ? "OK" : "NG")
				});
				if (!(pierForceDemand.CapacityFactor <= lp5BaK6R9q2))
				{
					lp5BaK6R9q2 = pierForceDemand.CapacityFactor;
					string comboName = pierForceDemand.ComboName;
					string station = pierForceDemand.Station;
					governingComboText = ((!string.IsNullOrEmpty(station) && comboName.IndexOf(station, StringComparison.OrdinalIgnoreCase) < 0) ? (comboName + " (" + station + ")") : comboName);
				}
				if (pierForceDemand.SeismicAxialRatio > num)
				{
					num = pierForceDemand.SeismicAxialRatio;
				}
			}
		}
		MaxCapacityFactor = Math.Round(lp5BaK6R9q2, 3);
		MaxSeismicNu = Math.Round(num, 3);
		GoverningComboText = governingComboText;
		IsCurrentPassed = !(MaxCapacityFactor > 1.0) && (!cHRjtpUBhao || MaxSeismicNu <= 0.4);
		if (hGfjtKodXPu != null || nqWjtaXy3pk.Count <= 0)
		{
			sG2jt0sVQal();
		}
		else
		{
			SelectedKtvResult = nqWjtaXy3pk.FirstOrDefault((PierForceDemand r) => r.CapacityFactor >= lp5BaK6R9q2 - 0.0001) ?? nqWjtaXy3pk[0];
		}
		OnPropertyChanged("MeshElementsCount");
		return;
		IL_0026:
		concreteGradeInfo = ConcreteGradeInfo.ihPNx0EvAOQ((string)obj);
		PierSectionItem? pierSectionItem3 = PLXjt10A6WI.FirstOrDefault();
		if (pierSectionItem3 != null)
		{
			obj2 = pierSectionItem3.SteelGrade;
			if (obj2 != null)
			{
				goto IL_004d;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CB400-V";
		goto IL_004d;
	}

	private void sG2jt0sVQal()
	{
		if (CurrentMesh == null || SelectedKtvResult == null)
		{
			return;
		}
		PierSectionItem? pierSectionItem2 = PLXjt10A6WI.FirstOrDefault();
		object obj;
		if (pierSectionItem2 != null)
		{
			obj = pierSectionItem2.ConcreteGrade;
			if (obj != null)
			{
				goto IL_0036;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B30";
		goto IL_0036;
		IL_0056:
		object obj2;
		SteelGradeInfo wIWiAANx8TOu1f0IVHqU_ = SteelGradeInfo.EBdNxu6Jj2q((string)obj2);
		ConcreteGradeInfo e0ZIJmNxrudvLlZGFiu2_;
		InteractionDiagramCalculator interactionDiagramCalculator = new InteractionDiagramCalculator(CurrentMesh, e0ZIJmNxrudvLlZGFiu2_, wIWiAANx8TOu1f0IVHqU_);
		interactionDiagramCalculator.y23Njnmu3oZ(SelectedKtvResult.DemandN, SelectedKtvResult.DemandMx, SelectedKtvResult.DemandMy, out var double_, out var double_2);
		CurrentNeutralAxisTheta = double_;
		CurrentNeutralAxisDepth = double_2;
		CurrentSlice = interactionDiagramCalculator.t2yNmtSRK92(double_, 35);
		CurrentFullSlice2Branches = interactionDiagramCalculator.ofCNjCiFdiA(double_, 35);
		CurrentHorizontalSlice = interactionDiagramCalculator.bfRNjVvFixi(SelectedKtvResult.DemandN);
		CurrentCompressionTriangles = interactionDiagramCalculator.SkXNjURIKs9(double_, double_2);
		Current3DHull = interactionDiagramCalculator.hGgNjLFTDuX();
		CurrentStrainStressResult = interactionDiagramCalculator.XQgNji2SALg(SelectedKtvResult.DemandN, SelectedKtvResult.DemandMx, SelectedKtvResult.DemandMy);
		return;
		IL_0036:
		e0ZIJmNxrudvLlZGFiu2_ = ConcreteGradeInfo.ihPNx0EvAOQ((string)obj);
		PierSectionItem? pierSectionItem3 = PLXjt10A6WI.FirstOrDefault();
		if (pierSectionItem3 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = pierSectionItem3.SteelGrade;
			if (obj2 != null)
			{
				goto IL_0056;
			}
		}
		obj2 = "CB400-V";
		goto IL_0056;
	}

	public int gLYjt2TGn8u()
	{
		int num = 0;
		if (PLXjt10A6WI == null || PLXjt10A6WI.Count == 0 || string.IsNullOrEmpty(FUmjttrpecA))
		{
			return 0;
		}
		foreach (PierSectionItem item in PLXjt10A6WI)
		{
			if (item.PierName.Equals(FUmjttrpecA, StringComparison.OrdinalIgnoreCase))
			{
				item.Length = ((HwNjtqIMmiE.ShapeType == WallSectionShapeType.Shape401) ? HwNjtqIMmiE.Lx : HwNjtqIMmiE.RectL);
				item.Thickness = ((HwNjtqIMmiE.ShapeType == WallSectionShapeType.Shape401) ? HwNjtqIMmiE.T1 : HwNjtqIMmiE.RectT);
				item.FlangeWidth = ((HwNjtqIMmiE.ShapeType != WallSectionShapeType.Shape401) ? 0.0 : HwNjtqIMmiE.Ly);
				item.Cover = HwNjtqIMmiE.Cover;
				item.BoundaryLength = HwNjtqIMmiE.BoundaryLengthLb;
				item.BoundaryRebarDia = HwNjtqIMmiE.DiameterGroupA;
				item.BoundaryRebarCount = HwNjtqIMmiE.BarsPerBoundaryCorner;
				item.DistributedRebarDia = HwNjtqIMmiE.DiameterGroupB;
				item.RebarSpacing = HwNjtqIMmiE.SpacingGroupB;
				num++;
			}
		}
		aCXjtXwFP48();
		return num;
	}

	public int WFijtfvmIb8(List<string> list_3)
	{
		if (list_3 == null || list_3.Count == 0 || string.IsNullOrEmpty(FUmjttrpecA))
		{
			return 0;
		}
		int num = 0;
		foreach (PierSectionItem item in PLXjt10A6WI)
		{
			if (item.PierName.Equals(FUmjttrpecA, StringComparison.OrdinalIgnoreCase) && list_3.Contains(item.Story))
			{
				item.Length = ((HwNjtqIMmiE.ShapeType != WallSectionShapeType.Shape401) ? HwNjtqIMmiE.RectL : HwNjtqIMmiE.Lx);
				item.Thickness = ((HwNjtqIMmiE.ShapeType != WallSectionShapeType.Shape401) ? HwNjtqIMmiE.RectT : HwNjtqIMmiE.T1);
				item.FlangeWidth = ((HwNjtqIMmiE.ShapeType != WallSectionShapeType.Shape401) ? 0.0 : HwNjtqIMmiE.Ly);
				item.Cover = HwNjtqIMmiE.Cover;
				item.BoundaryLength = HwNjtqIMmiE.BoundaryLengthLb;
				item.BoundaryRebarDia = HwNjtqIMmiE.DiameterGroupA;
				item.BoundaryRebarCount = HwNjtqIMmiE.BarsPerBoundaryCorner;
				item.DistributedRebarDia = HwNjtqIMmiE.DiameterGroupB;
				item.RebarSpacing = HwNjtqIMmiE.SpacingGroupB;
				num++;
			}
		}
		aCXjtXwFP48();
		return num;
	}

	public void KaDjtIhFqJL()
	{
		LkJjzehKZ0x.Clear();
		var list = (from f in TVGjt7h0NFY
			where f.IsChecked && !string.IsNullOrEmpty(f.PierName)
			group f by new { f.PierName, f.Story } into g
			orderby g.Key.PierName, g.Key.Story
			select g).ToList();
		if (list.Count == 0)
		{
			return;
		}
		PierSectionItem? pierSectionItem2 = PLXjt10A6WI.FirstOrDefault();
		object obj;
		if (pierSectionItem2 != null)
		{
			obj = pierSectionItem2.ConcreteGrade;
			if (obj != null)
			{
				goto IL_00aa;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B30";
		goto IL_00aa;
		IL_00aa:
		ConcreteGradeInfo concreteGradeInfo = ConcreteGradeInfo.ihPNx0EvAOQ((string)obj);
		PierSectionItem? pierSectionItem3 = PLXjt10A6WI.FirstOrDefault();
		object obj2;
		if (pierSectionItem3 != null)
		{
			obj2 = pierSectionItem3.SteelGrade;
			if (obj2 != null)
			{
				goto IL_00cc;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CB400-V";
		goto IL_00cc;
		IL_00cc:
		SteelGradeInfo wIWiAANx8TOu1f0IVHqU_ = SteelGradeInfo.EBdNxu6Jj2q((string)obj2);
		foreach (var item in list)
		{
			string zPvBao2HgqX = item.Key.PierName;
			string bElBakIvNoF = item.Key.Story;
			PierSectionItem pierSectionItem4 = PLXjt10A6WI.FirstOrDefault((PierSectionItem w) => w.PierName.Equals(zPvBao2HgqX, StringComparison.OrdinalIgnoreCase));
			WallSectionGeometry wallSectionGeometry = new WallSectionGeometry();
			if (!zPvBao2HgqX.Equals(FUmjttrpecA, StringComparison.OrdinalIgnoreCase))
			{
				string text = zPvBao2HgqX.ToUpperInvariant();
				if (text.Contains("CORE") || text.Contains("THANG") || text.Contains("401"))
				{
					wallSectionGeometry.ShapeType = WallSectionShapeType.Shape401;
					wallSectionGeometry.Lx = 2800.0;
					wallSectionGeometry.Ly = 2400.0;
					double t = 300.0;
					wallSectionGeometry.T4 = 300.0;
					double t2 = 300.0;
					wallSectionGeometry.T3 = t;
					double t3 = 300.0;
					wallSectionGeometry.T2 = t2;
					wallSectionGeometry.T1 = t3;
					t3 = 600.0;
					wallSectionGeometry.L2 = 600.0;
					wallSectionGeometry.L1 = t3;
					wallSectionGeometry.BoundaryLengthLb = 600.0;
				}
				else
				{
					wallSectionGeometry.ShapeType = WallSectionShapeType.Rect;
					wallSectionGeometry.RectL = ((pierSectionItem4 != null && !(pierSectionItem4.Length <= 0.0)) ? pierSectionItem4.Length : 2000.0);
					wallSectionGeometry.RectT = ((pierSectionItem4 != null && !(pierSectionItem4.Thickness <= 0.0)) ? pierSectionItem4.Thickness : 300.0);
					wallSectionGeometry.BoundaryLengthLb = Math.Min(400.0, wallSectionGeometry.RectL * 0.2);
				}
			}
			else
			{
				wallSectionGeometry.ShapeType = HwNjtqIMmiE.ShapeType;
				wallSectionGeometry.Lx = HwNjtqIMmiE.Lx;
				wallSectionGeometry.Ly = HwNjtqIMmiE.Ly;
				wallSectionGeometry.T1 = HwNjtqIMmiE.T1;
				wallSectionGeometry.T2 = HwNjtqIMmiE.T2;
				wallSectionGeometry.T3 = HwNjtqIMmiE.T3;
				wallSectionGeometry.T4 = HwNjtqIMmiE.T4;
				wallSectionGeometry.L1 = HwNjtqIMmiE.L1;
				wallSectionGeometry.L2 = HwNjtqIMmiE.L2;
				wallSectionGeometry.RectL = HwNjtqIMmiE.RectL;
				wallSectionGeometry.RectT = HwNjtqIMmiE.RectT;
				wallSectionGeometry.BoundaryLengthLb = HwNjtqIMmiE.BoundaryLengthLb;
				wallSectionGeometry.DiameterGroupA = HwNjtqIMmiE.DiameterGroupA;
				wallSectionGeometry.DiameterGroupB = HwNjtqIMmiE.DiameterGroupB;
				wallSectionGeometry.SpacingGroupB = HwNjtqIMmiE.SpacingGroupB;
				wallSectionGeometry.Cover = HwNjtqIMmiE.Cover;
			}
			if (XgAjtguocmy != null && XgAjtguocmy.Count > 0)
			{
				StoryRebarRule storyRebarRule2 = XgAjtguocmy.FirstOrDefault((StoryRebarRule r) => r.s1JNxJeJdBo(bElBakIvNoF));
				if (storyRebarRule2 != null)
				{
					wallSectionGeometry.DiameterGroupA = storyRebarRule2.DiameterGroupA;
					wallSectionGeometry.DiameterGroupB = storyRebarRule2.DiameterGroupB;
					wallSectionGeometry.SpacingGroupB = storyRebarRule2.SpacingGroupB;
					wallSectionGeometry.BoundaryLengthLb = storyRebarRule2.BoundaryLengthLb;
				}
			}
			MeshedSectionData meshedSectionData = WallSectionMesher.oZ8NmcayNkx(wallSectionGeometry);
			InteractionDiagramCalculator etgs8GNmYRsyVyPMCJGB_ = new InteractionDiagramCalculator(meshedSectionData, concreteGradeInfo, wIWiAANx8TOu1f0IVHqU_);
			double num = 0.0;
			double num2 = 0.0;
			string governingCombo = "—";
			PierForceDemand pierForceDemand = null;
			foreach (PierForceInputItem item2 in item)
			{
				double double_ = 0.0 - item2.P;
				PierForceDemand pierForceDemand2 = PierDemandBuilder.CwjNj1ummtF(item2.Story, item2.PierName, item2.LoadCombo, item2.Location, double_, item2.M3, item2.M2, item2.V2, item2.V3, etgs8GNmYRsyVyPMCJGB_, concreteGradeInfo, meshedSectionData.TotalArea);
				if (!(pierForceDemand2.CapacityFactor <= num))
				{
					num = pierForceDemand2.CapacityFactor;
					string comboName = pierForceDemand2.ComboName;
					string station = pierForceDemand2.Station;
					governingCombo = ((string.IsNullOrEmpty(station) || comboName.IndexOf(station, StringComparison.OrdinalIgnoreCase) >= 0) ? comboName : (comboName + " (" + station + ")"));
					pierForceDemand = pierForceDemand2;
				}
				if (pierForceDemand2.SeismicAxialRatio > num2)
				{
					num2 = pierForceDemand2.SeismicAxialRatio;
				}
			}
			bool flag = num <= 1.0;
			bool flag2 = !cHRjtpUBhao || num2 <= 0.4;
			bool isOverallPassed = flag & flag2;
			string shapeName;
			if (wallSectionGeometry.ShapeType != WallSectionShapeType.Shape401)
			{
				shapeName = ((wallSectionGeometry.ShapeType != WallSectionShapeType.Rect) ? wallSectionGeometry.ShapeType.ToString() : "Chữ Nhật");
			}
			else
			{
				shapeName = "Shape 401";
			}
			string rebarInfo = $"A: Ø{wallSectionGeometry.DiameterGroupA}, B: Ø{wallSectionGeometry.DiameterGroupB}a{wallSectionGeometry.SpacingGroupB}";
			LkJjzehKZ0x.Add(new PierCheckResultItem
			{
				PierName = zPvBao2HgqX,
				Story = bElBakIvNoF,
				ShapeName = shapeName,
				RebarInfo = rebarInfo,
				GoverningCombo = governingCombo,
				DemandN = (pierForceDemand?.DemandN ?? 0.0),
				DemandMx = (pierForceDemand?.DemandMx ?? 0.0),
				DemandMy = (pierForceDemand?.DemandMy ?? 0.0),
				CapacityN = (pierForceDemand?.CapacityN ?? 0.0),
				CapacityMt = (pierForceDemand?.CapacityMt ?? 0.0),
				MaxCapacityFactor = Math.Round(num, 3),
				MaxSeismicNu = Math.Round(num2, 3),
				IsOverallPassed = isOverallPassed,
				IsCfPassed = flag,
				IsNuPassed = flag2
			});
		}
	}

	public (bool, double, double, int, double) or8jtyesF7l(WallSectionGeometry wallSectionGeometry_1, string string_3, string string_4, double double_4 = 0.95)
	{
		List<(double, double, int)> list = new List<(double, double, int)>
		{
			(20.0, 12.0, 200),
			(20.0, 14.0, 200),
			(22.0, 14.0, 200),
			(22.0, 16.0, 200),
			(25.0, 16.0, 200),
			(25.0, 18.0, 200),
			(28.0, 16.0, 200),
			(28.0, 18.0, 200),
			(32.0, 18.0, 200),
			(32.0, 20.0, 150)
		};
		PierSectionItem? pierSectionItem2 = PLXjt10A6WI.FirstOrDefault();
		object obj;
		if (pierSectionItem2 != null)
		{
			obj = pierSectionItem2.ConcreteGrade;
			if (obj != null)
			{
				goto IL_0189;
			}
		}
		else
		{
			obj = null;
		}
		obj = "B30";
		goto IL_0189;
		IL_01ab:
		object obj2;
		SteelGradeInfo wIWiAANx8TOu1f0IVHqU_ = SteelGradeInfo.EBdNxu6Jj2q((string)obj2);
		List<PierForceInputItem> list2 = TVGjt7h0NFY.Where((PierForceInputItem f) => f.IsChecked && (string.IsNullOrEmpty(string_3) || f.PierName.Equals(string_3, StringComparison.OrdinalIgnoreCase)) && (string.IsNullOrEmpty(string_4) || f.Story.Equals(string_4, StringComparison.OrdinalIgnoreCase))).ToList();
		if (list2.Count == 0)
		{
			list2 = TVGjt7h0NFY.Where((PierForceInputItem f) => f.IsChecked).ToList();
		}
		double num = wallSectionGeometry_1.DiameterGroupA;
		double num2 = wallSectionGeometry_1.DiameterGroupB;
		int num3 = (int)wallSectionGeometry_1.SpacingGroupB;
		double item = double.MaxValue;
		bool item2 = false;
		ConcreteGradeInfo concreteGradeInfo;
		foreach (var item3 in list)
		{
			wallSectionGeometry_1.DiameterGroupA = item3.Item1;
			wallSectionGeometry_1.DiameterGroupB = item3.Item2;
			wallSectionGeometry_1.SpacingGroupB = item3.Item3;
			MeshedSectionData meshedSectionData = WallSectionMesher.oZ8NmcayNkx(wallSectionGeometry_1);
			InteractionDiagramCalculator etgs8GNmYRsyVyPMCJGB_ = new InteractionDiagramCalculator(meshedSectionData, concreteGradeInfo, wIWiAANx8TOu1f0IVHqU_);
			double num4 = 0.0;
			foreach (PierForceInputItem item4 in list2)
			{
				double double_5 = 0.0 - item4.P;
				PierForceDemand pierForceDemand = PierDemandBuilder.CwjNj1ummtF(item4.Story, item4.PierName, item4.LoadCombo, item4.Location, double_5, item4.M3, item4.M2, item4.V2, item4.V3, etgs8GNmYRsyVyPMCJGB_, concreteGradeInfo, meshedSectionData.TotalArea);
				if (pierForceDemand.CapacityFactor > num4)
				{
					num4 = pierForceDemand.CapacityFactor;
				}
			}
			if (num4 > double_4)
			{
				num = item3.Item1;
				num2 = item3.Item2;
				num3 = item3.Item3;
				item = num4;
				continue;
			}
			num = item3.Item1;
			num2 = item3.Item2;
			num3 = item3.Item3;
			item = num4;
			item2 = true;
			break;
		}
		wallSectionGeometry_1.DiameterGroupA = num;
		wallSectionGeometry_1.DiameterGroupB = num2;
		wallSectionGeometry_1.SpacingGroupB = num3;
		return (item2, num, num2, num3, item);
		IL_0189:
		concreteGradeInfo = ConcreteGradeInfo.ihPNx0EvAOQ((string)obj);
		PierSectionItem? pierSectionItem3 = PLXjt10A6WI.FirstOrDefault();
		if (pierSectionItem3 != null)
		{
			obj2 = pierSectionItem3.SteelGrade;
			if (obj2 != null)
			{
				goto IL_01ab;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CB400-V";
		goto IL_01ab;
	}

	public (bool, double, double, int, double) zumjtSsKq50()
	{
		(bool, double, double, int, double) result = or8jtyesF7l(HwNjtqIMmiE, FUmjttrpecA, eSZjtzTR0gk);
		aCXjtXwFP48();
		return result;
	}

	public int KdXjtWmcKkv()
	{
		int num = 0;
		if (XgAjtguocmy == null || XgAjtguocmy.Count == 0)
		{
			return 0;
		}
		foreach (StoryRebarRule item in XgAjtguocmy)
		{
			WallSectionGeometry o4ts5PNxao7jkLO10wjB_ = new WallSectionGeometry
			{
				ShapeType = HwNjtqIMmiE.ShapeType,
				Lx = HwNjtqIMmiE.Lx,
				Ly = HwNjtqIMmiE.Ly,
				T1 = HwNjtqIMmiE.T1,
				T2 = HwNjtqIMmiE.T2,
				T3 = HwNjtqIMmiE.T3,
				T4 = HwNjtqIMmiE.T4,
				L1 = HwNjtqIMmiE.L1,
				L2 = HwNjtqIMmiE.L2,
				RectL = HwNjtqIMmiE.RectL,
				RectT = HwNjtqIMmiE.RectT,
				BoundaryLengthLb = item.BoundaryLengthLb,
				Cover = HwNjtqIMmiE.Cover
			};
			string string_ = item.AppliedStories.FirstOrDefault() ?? "";
			(bool, double, double, int, double) tuple = or8jtyesF7l(o4ts5PNxao7jkLO10wjB_, FUmjttrpecA, string_);
			item.DiameterGroupA = tuple.Item2;
			item.DiameterGroupB = tuple.Item3;
			item.SpacingGroupB = tuple.Item4;
			num++;
		}
		aCXjtXwFP48();
		return num;
	}

	public (int, int) Gbmjt8oDqHH()
	{
		KaDjtIhFqJL();
		List<PierCheckResultItem> list = LkJjzehKZ0x.Where((PierCheckResultItem r) => !r.IsOverallPassed).ToList();
		int count = list.Count;
		int num = 0;
		if (count != 0)
		{
			foreach (PierCheckResultItem JlYBapjK3lL in list)
			{
				StoryRebarRule storyRebarRule2 = XgAjtguocmy.FirstOrDefault((StoryRebarRule r) => r.s1JNxJeJdBo(JlYBapjK3lL.Story));
				if (storyRebarRule2 != null)
				{
					if (!(storyRebarRule2.DiameterGroupA >= 32.0))
					{
						storyRebarRule2.DiameterGroupA += 3.0;
					}
					if (!(storyRebarRule2.DiameterGroupB >= 20.0))
					{
						storyRebarRule2.DiameterGroupB += 2.0;
					}
					num++;
				}
			}
			KaDjtIhFqJL();
			return (count, num);
		}
		return (0, 0);
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool CcQ95467ouY2CqfDEHsP()
	{
		return H1ZdS1674KbwLFif3CZH == null;
	}
}
