using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSanRobot;

public class TinhSanRobotViewModel : INotifyPropertyChanged
{
	public class B1lbywDcivVfcnCnvNX9 : ICommand
	{
		private Action CDmDce3J8W6;

		[CompilerGenerated]
		private EventHandler k36DclaT6we;

		private static object DF7oMmfWNZA0RVn1jmjw;

		public event EventHandler CanExecuteChanged
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = k36DclaT6we;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref k36DclaT6we, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = k36DclaT6we;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange(ref k36DclaT6we, value2, eventHandler2);
				}
				while ((object)eventHandler != eventHandler2);
			}
		}

		public B1lbywDcivVfcnCnvNX9(Action action_1)
		{
			CDmDce3J8W6 = action_1;
		}

		public bool CanExecute(object parameter)
		{
			return true;
		}

		public void Execute(object parameter)
		{
			CDmDce3J8W6();
		}

		internal static bool DSawUKfWcKe8rZujYmBm()
		{
			return DF7oMmfWNZA0RVn1jmjw == null;
		}
	}

	public class mSaAOXDcMB66bpOfk6g6 : INotifyPropertyChanged
	{
		[CompilerGenerated]
		private string hf3Dc9e6uKi;

		private bool sJ4DcxkfWvI;

		internal static object NnLUWbfW3N3gOOEQ1JTP;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return hf3Dc9e6uKi;
			}
			[CompilerGenerated]
			set
			{
				hf3Dc9e6uKi = value;
			}
		}

		public bool IsSelected
		{
			get
			{
				return sJ4DcxkfWvI;
			}
			set
			{
				sJ4DcxkfWvI = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		internal static bool dRNIfIfWZP6BOBweMImj()
		{
			return NnLUWbfW3N3gOOEQ1JTP == null;
		}
	}

	private ExternalCommandData jRK9GLvg7tj;

	private RobotApplicationConnector TpN9GChs52L;

	private RobotSlabResultExtractor lic9Ginkf5K;

	private string Hxj9GeguHmg = "Đang tải...";

	private string XxC9Glfmp1r = "Chưa kết nối Robot";

	[CompilerGenerated]
	private RobotSlabMaterialConfig lD69GMj3pd5 = new RobotSlabMaterialConfig();

	[CompilerGenerated]
	private RobotSlabDetailingConfig iLg9G9IkQH0 = new RobotSlabDetailingConfig();

	[CompilerGenerated]
	private SlabRebarConfig oK39GxBAKrY = new SlabRebarConfig();

	[CompilerGenerated]
	private ObservableCollection<string> nt39Gm77wQl = new ObservableCollection<string>();

	private string z4y9GjucfRV;

	[CompilerGenerated]
	private ObservableCollection<string> hHM9GN8QlmX = new ObservableCollection<string>();

	private string sg29Gc6VRcB;

	[CompilerGenerated]
	private ObservableCollection<RobotSlabPanelResult> MUR9GTPPEi4 = new ObservableCollection<RobotSlabPanelResult>();

	[CompilerGenerated]
	private ObservableCollection<RobotSlabNodeResult> Wpp9G3MJw8H = new ObservableCollection<RobotSlabNodeResult>();

	private string JOL9GZTN4j0 = "Sẵn sàng";

	[CompilerGenerated]
	private List<double> CG89GPPUoQf = new List<double>();

	[CompilerGenerated]
	private List<double> zss9GRNFFkj = new List<double>();

	[CompilerGenerated]
	private List<RobotColumnGeometry> bJg9GJCFd5R = new List<RobotColumnGeometry>();

	[CompilerGenerated]
	private List<RobotBeamGeometry> Au99GDCsEid = new List<RobotBeamGeometry>();

	private bool nMl9GbZlrUI;

	private bool NMg9Gvt1gDh;

	private bool TTP9GBmHs6A;

	private bool rYI9GGXo1AT;

	private bool cLX9GhZgv0G;

	private bool OPj9Gw6pyoB;

	private bool Rbn9GQibnXh = true;

	private bool B469G6bMIHi = true;

	private bool wrf9GrWWyKX;

	private bool ats9GX7wDo8;

	private bool AKA9G0FbAt7;

	private bool A929G2KVgUV;

	private bool nIn9GfdkVK6;

	private string o6A9GIjZfoZ = "8";

	private string c1q9Gy1Rpjp = "10";

	private string pDY9GSRZSBl = "10";

	[CompilerGenerated]
	private ObservableCollection<mSaAOXDcMB66bpOfk6g6> XOG9GWxL1Sv = new ObservableCollection<mSaAOXDcMB66bpOfk6g6>();

	[CompilerGenerated]
	private readonly ICommand OC69G82K58m;

	[CompilerGenerated]
	private readonly ICommand bJa9G5V4rea;

	private static object b82eo7QdYJGK8T7EklYY;

	public string ProjectName
	{
		get
		{
			return Hxj9GeguHmg;
		}
		set
		{
			Hxj9GeguHmg = value;
			h4X9GsdZO2t("ProjectName");
		}
	}

	public string ConnectionStatus
	{
		get
		{
			return XxC9Glfmp1r;
		}
		set
		{
			XxC9Glfmp1r = value;
			h4X9GsdZO2t("ConnectionStatus");
		}
	}

	public RobotSlabMaterialConfig MaterialConfig
	{
		[CompilerGenerated]
		get
		{
			return lD69GMj3pd5;
		}
		[CompilerGenerated]
		set
		{
			lD69GMj3pd5 = value;
		}
	}

	public RobotSlabDetailingConfig DetailingConfig
	{
		[CompilerGenerated]
		get
		{
			return iLg9G9IkQH0;
		}
		[CompilerGenerated]
		set
		{
			iLg9G9IkQH0 = value;
		}
	}

	public SlabRebarConfig RebarConfig
	{
		[CompilerGenerated]
		get
		{
			return oK39GxBAKrY;
		}
		[CompilerGenerated]
		set
		{
			oK39GxBAKrY = value;
		}
	}

	public ObservableCollection<string> Storeys
	{
		[CompilerGenerated]
		get
		{
			return nt39Gm77wQl;
		}
		[CompilerGenerated]
		set
		{
			nt39Gm77wQl = value;
		}
	}

	public string SelectedStory
	{
		get
		{
			return z4y9GjucfRV;
		}
		set
		{
			z4y9GjucfRV = value;
			h4X9GsdZO2t("SelectedStory");
		}
	}

	public ObservableCollection<string> PlanStoreys
	{
		[CompilerGenerated]
		get
		{
			return hHM9GN8QlmX;
		}
		[CompilerGenerated]
		set
		{
			hHM9GN8QlmX = value;
		}
	}

	public string SelectedPlanStory
	{
		get
		{
			return sg29Gc6VRcB;
		}
		set
		{
			sg29Gc6VRcB = value;
			h4X9GsdZO2t("SelectedPlanStory");
		}
	}

	public ObservableCollection<RobotSlabPanelResult> Results
	{
		[CompilerGenerated]
		get
		{
			return MUR9GTPPEi4;
		}
		[CompilerGenerated]
		set
		{
			MUR9GTPPEi4 = value;
		}
	}

	public ObservableCollection<RobotSlabNodeResult> NodeResults
	{
		[CompilerGenerated]
		get
		{
			return Wpp9G3MJw8H;
		}
		[CompilerGenerated]
		set
		{
			Wpp9G3MJw8H = value;
		}
	}

	public string StatusText
	{
		get
		{
			return JOL9GZTN4j0;
		}
		set
		{
			JOL9GZTN4j0 = value;
			h4X9GsdZO2t("StatusText");
		}
	}

	public List<double> GridXs
	{
		[CompilerGenerated]
		get
		{
			return CG89GPPUoQf;
		}
		[CompilerGenerated]
		set
		{
			CG89GPPUoQf = value;
		}
	}

	public List<double> GridYs
	{
		[CompilerGenerated]
		get
		{
			return zss9GRNFFkj;
		}
		[CompilerGenerated]
		set
		{
			zss9GRNFFkj = value;
		}
	}

	public List<RobotColumnGeometry> ColumnGeometries
	{
		[CompilerGenerated]
		get
		{
			return bJg9GJCFd5R;
		}
		[CompilerGenerated]
		set
		{
			bJg9GJCFd5R = value;
		}
	}

	public List<RobotBeamGeometry> BeamGeometries
	{
		[CompilerGenerated]
		get
		{
			return Au99GDCsEid;
		}
		[CompilerGenerated]
		set
		{
			Au99GDCsEid = value;
		}
	}

	public bool ShowGrid
	{
		get
		{
			return nMl9GbZlrUI;
		}
		set
		{
			nMl9GbZlrUI = value;
			h4X9GsdZO2t("ShowGrid");
		}
	}

	public bool ShowMoment
	{
		get
		{
			return NMg9Gvt1gDh;
		}
		set
		{
			NMg9Gvt1gDh = value;
			h4X9GsdZO2t("ShowMoment");
		}
	}

	public bool ShowTopRebarX
	{
		get
		{
			return TTP9GBmHs6A;
		}
		set
		{
			TTP9GBmHs6A = value;
			h4X9GsdZO2t("ShowTopRebarX");
		}
	}

	public bool ShowTopRebarY
	{
		get
		{
			return rYI9GGXo1AT;
		}
		set
		{
			rYI9GGXo1AT = value;
			h4X9GsdZO2t("ShowTopRebarY");
		}
	}

	public bool ShowBotRebarX
	{
		get
		{
			return cLX9GhZgv0G;
		}
		set
		{
			cLX9GhZgv0G = value;
			h4X9GsdZO2t("ShowBotRebarX");
		}
	}

	public bool ShowBotRebarY
	{
		get
		{
			return OPj9Gw6pyoB;
		}
		set
		{
			OPj9Gw6pyoB = value;
			h4X9GsdZO2t("ShowBotRebarY");
		}
	}

	public bool ShowRebarDiameter
	{
		get
		{
			return Rbn9GQibnXh;
		}
		set
		{
			Rbn9GQibnXh = value;
			h4X9GsdZO2t("ShowRebarDiameter");
		}
	}

	public bool ShowRebarSpacing
	{
		get
		{
			return B469G6bMIHi;
		}
		set
		{
			B469G6bMIHi = value;
			h4X9GsdZO2t("ShowRebarSpacing");
		}
	}

	public bool ShowAsReq
	{
		get
		{
			return wrf9GrWWyKX;
		}
		set
		{
			wrf9GrWWyKX = value;
			h4X9GsdZO2t("ShowAsReq");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return ats9GX7wDo8;
		}
		set
		{
			ats9GX7wDo8 = value;
			h4X9GsdZO2t("ShowColumns");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return AKA9G0FbAt7;
		}
		set
		{
			AKA9G0FbAt7 = value;
			h4X9GsdZO2t("ShowBeams");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return A929G2KVgUV;
		}
		set
		{
			A929G2KVgUV = value;
			h4X9GsdZO2t("ShowSlabs");
		}
	}

	public bool ShowNodeDots
	{
		get
		{
			return nIn9GfdkVK6;
		}
		set
		{
			nIn9GfdkVK6 = value;
			h4X9GsdZO2t("ShowNodeDots");
		}
	}

	public string PlanFontSize
	{
		get
		{
			return o6A9GIjZfoZ;
		}
		set
		{
			o6A9GIjZfoZ = value;
			h4X9GsdZO2t("PlanFontSize");
		}
	}

	public string TextOffsetTop
	{
		get
		{
			return c1q9Gy1Rpjp;
		}
		set
		{
			c1q9Gy1Rpjp = value;
			h4X9GsdZO2t("TextOffsetTop");
		}
	}

	public string TextOffsetBot
	{
		get
		{
			return pDY9GSRZSBl;
		}
		set
		{
			pDY9GSRZSBl = value;
			h4X9GsdZO2t("TextOffsetBot");
		}
	}

	public ObservableCollection<mSaAOXDcMB66bpOfk6g6> UlsCases
	{
		[CompilerGenerated]
		get
		{
			return XOG9GWxL1Sv;
		}
		[CompilerGenerated]
		set
		{
			XOG9GWxL1Sv = value;
		}
	}

	public ICommand GetForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return OC69G82K58m;
		}
	}

	public ICommand RefreshRobotDataCommand
	{
		[CompilerGenerated]
		get
		{
			return bJa9G5V4rea;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void h4X9GsdZO2t([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public TinhSanRobotViewModel(ExternalCommandData externalCommandData_1, RobotApplicationConnector robotApplicationConnector_1)
	{
		jRK9GLvg7tj = externalCommandData_1;
		TpN9GChs52L = robotApplicationConnector_1;
		lic9Ginkf5K = new RobotSlabResultExtractor(robotApplicationConnector_1);
		OC69G82K58m = new B1lbywDcivVfcnCnvNX9(rh89GUYqVXQ);
		bJa9G5V4rea = new B1lbywDcivVfcnCnvNX9(RNh9GH5ty3d);
	}

	private void RNh9GH5ty3d()
	{
		if (TpN9GChs52L.Connect())
		{
			RobotBeamConnector robotBeamConnector = new RobotBeamConnector(TpN9GChs52L);
			string text = robotBeamConnector.TZnms9RwnfF();
			if (string.IsNullOrWhiteSpace(text))
			{
				ConnectionStatus = "Đã kết nối Robot thành công! (Dự án trống)";
			}
			else
			{
				ConnectionStatus = "Đã kết nối Robot: " + text;
			}
			List<string> list = robotBeamConnector.QtKmsmBW449();
			Storeys.Clear();
			PlanStoreys.Clear();
			Storeys.Add("Tất cả");
			Storeys.Add("Cấu kiện đang chọn");
			PlanStoreys.Add("Tất cả");
			PlanStoreys.Add("Cấu kiện đang chọn");
			foreach (string item in list)
			{
				Storeys.Add(item);
				PlanStoreys.Add(item);
			}
			if (Storeys.Any())
			{
				SelectedStory = Storeys[0];
			}
			if (PlanStoreys.Any())
			{
				SelectedPlanStory = PlanStoreys[0];
			}
			List<string> list2 = robotBeamConnector.VQwmsxAxuJd();
			UlsCases.Clear();
			{
				foreach (string item2 in list2)
				{
					bool isSelected = item2.Contains("THCB") || item2.ToUpper().Contains("BAO");
					UlsCases.Add(new mSaAOXDcMB66bpOfk6g6
					{
						Name = item2,
						IsSelected = isSelected
					});
				}
				return;
			}
		}
		ConnectionStatus = "Mở khóa thất bại: " + (TpN9GChs52L.LastError ?? "Không tìm thấy Robot đang mở");
	}

	private void rh89GUYqVXQ()
	{
		Results.Clear();
		NodeResults.Clear();
		List<string> list = (from c in UlsCases
			where c.IsSelected
			select c.Name).ToList();
		if (list.Count != 0)
		{
			List<RobotSlabPanelResult> list2 = lic9Ginkf5K.hce9vS7ji27(SelectedStory, list, MaterialConfig, DetailingConfig);
			RobotSlabRebarCalculator robotSlabRebarCalculator = new RobotSlabRebarCalculator();
			foreach (RobotSlabPanelResult item in list2)
			{
				foreach (RobotSlabNodeResult node in item.Nodes)
				{
					robotSlabRebarCalculator.wiE9v1PGnqp(node.Mx, node.My, node.Mxy, out var double_, out var double_2, out var double_3, out var double_4);
					node.MxTop_Design = double_3;
					node.MyTop_Design = double_4;
					node.MxBot_Design = double_;
					node.MyBot_Design = double_2;
					node.AsX_Top = robotSlabRebarCalculator.L6i9v7OL460(node.MxTop_Design, item.Thickness, DetailingConfig.CoverTop, MaterialConfig.ConcreteGrade, MaterialConfig.SteelGradeMain, MaterialConfig.GammaB);
					node.AsY_Top = robotSlabRebarCalculator.L6i9v7OL460(node.MyTop_Design, item.Thickness, DetailingConfig.CoverTop, MaterialConfig.ConcreteGrade, MaterialConfig.SteelGradeMain, MaterialConfig.GammaB);
					node.AsX_Bot = robotSlabRebarCalculator.L6i9v7OL460(node.MxBot_Design, item.Thickness, DetailingConfig.CoverBot, MaterialConfig.ConcreteGrade, MaterialConfig.SteelGradeMain, MaterialConfig.GammaB);
					node.AsY_Bot = robotSlabRebarCalculator.L6i9v7OL460(node.MyBot_Design, item.Thickness, DetailingConfig.CoverBot, MaterialConfig.ConcreteGrade, MaterialConfig.SteelGradeMain, MaterialConfig.GammaB);
				}
				if (item.Nodes.Count > 0)
				{
					item.MaxAsX_Top = item.Nodes.Max((RobotSlabNodeResult n) => n.AsX_Top);
					item.MaxAsY_Top = item.Nodes.Max((RobotSlabNodeResult n) => n.AsY_Top);
					item.MaxAsX_Bot = item.Nodes.Max((RobotSlabNodeResult n) => n.AsX_Bot);
					item.MaxAsY_Bot = item.Nodes.Max((RobotSlabNodeResult n) => n.AsY_Bot);
					SlabRebarOptimizer slabRebarOptimizer2 = new SlabRebarOptimizer();
					SlabDesignResult slabDesignResult = new SlabDesignResult();
					foreach (RobotSlabNodeResult node2 in item.Nodes)
					{
						node2.StoryName = item.StoryName;
						slabDesignResult.As_req = node2.AsX_Top;
						node2.LayoutX_Top = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult, RebarConfig.TopLayer).LayoutName;
						slabDesignResult.As_req = node2.AsY_Top;
						node2.LayoutY_Top = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult, RebarConfig.TopLayer).LayoutName;
						slabDesignResult.As_req = node2.AsX_Bot;
						node2.LayoutX_Bot = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult, RebarConfig.BottomLayer).LayoutName;
						slabDesignResult.As_req = node2.AsY_Bot;
						node2.LayoutY_Bot = slabRebarOptimizer2.uPw9hk5f84u(slabDesignResult, RebarConfig.BottomLayer).LayoutName;
						NodeResults.Add(node2);
					}
				}
				if (item.Nodes.Count == 0)
				{
					item.MaxAsX_Bot = 0.0;
				}
				else
				{
					SlabRebarOptimizer slabRebarOptimizer3 = new SlabRebarOptimizer();
					SlabDesignResult slabDesignResult2 = new SlabDesignResult();
					slabDesignResult2.As_req = item.MaxAsX_Top;
					item.LayoutX_Top = slabRebarOptimizer3.uPw9hk5f84u(slabDesignResult2, RebarConfig.TopLayer).LayoutName;
					slabDesignResult2.As_req = item.MaxAsY_Top;
					item.LayoutY_Top = slabRebarOptimizer3.uPw9hk5f84u(slabDesignResult2, RebarConfig.TopLayer).LayoutName;
					slabDesignResult2.As_req = item.MaxAsX_Bot;
					item.LayoutX_Bot = slabRebarOptimizer3.uPw9hk5f84u(slabDesignResult2, RebarConfig.BottomLayer).LayoutName;
					slabDesignResult2.As_req = item.MaxAsY_Bot;
					item.LayoutY_Bot = slabRebarOptimizer3.uPw9hk5f84u(slabDesignResult2, RebarConfig.BottomLayer).LayoutName;
				}
				Results.Add(item);
			}
			lic9Ginkf5K.byV9vWU1ZQi(SelectedStory, out var list_, out var list_2, out var list_3, out var list_4);
			GridXs = list_;
			GridYs = list_2;
			ColumnGeometries = list_3;
			BeamGeometries = list_4;
			h4X9GsdZO2t("GridXs");
			h4X9GsdZO2t("GridYs");
			h4X9GsdZO2t("ColumnGeometries");
			h4X9GsdZO2t("BeamGeometries");
			StatusText = $"Đã lấy dữ liệu nội lực và tính xong thép cho {Results.Count} tấm sàn.";
		}
		else
		{
			StatusText = "Lỗi: Vui lòng tick chọn ít nhất 1 Tổ hợp nội lực để thiết kế!";
		}
	}

	internal static bool VKc63xQddgeoVnWN5Xwf()
	{
		return b82eo7QdYJGK8T7EklYY == null;
	}
}
