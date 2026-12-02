using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public class QuickBeam2DViewModel : ObservableObject
{
	private class P0crJPBqtAc7IRGy4BVk
	{
		[CompilerGenerated]
		private FamilyInstance KXQBqzg8iB9;

		[CompilerGenerated]
		private XYZ rhaBgViZjip;

		[CompilerGenerated]
		private XYZ uhGBgnqLvJy;

		[CompilerGenerated]
		private double P9TBgsrajG2;

		[CompilerGenerated]
		private double GT2BgHaxOce;

		[CompilerGenerated]
		private double tckBgU56Oq3;

		[CompilerGenerated]
		private double wWGBgLMwe9i;

		[CompilerGenerated]
		private double wrhBgCsZmV4;

		private static object Ojh2kxIwS9nSvoS0mbUL;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return KXQBqzg8iB9;
			}
			[CompilerGenerated]
			set
			{
				KXQBqzg8iB9 = value;
			}
		}

		public XYZ P0
		{
			[CompilerGenerated]
			get
			{
				return rhaBgViZjip;
			}
			[CompilerGenerated]
			set
			{
				rhaBgViZjip = value;
			}
		}

		public XYZ P1
		{
			[CompilerGenerated]
			get
			{
				return uhGBgnqLvJy;
			}
			[CompilerGenerated]
			set
			{
				uhGBgnqLvJy = value;
			}
		}

		public double LengthM
		{
			[CompilerGenerated]
			get
			{
				return P9TBgsrajG2;
			}
			[CompilerGenerated]
			set
			{
				P9TBgsrajG2 = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return GT2BgHaxOce;
			}
			[CompilerGenerated]
			set
			{
				GT2BgHaxOce = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return tckBgU56Oq3;
			}
			[CompilerGenerated]
			set
			{
				tckBgU56Oq3 = value;
			}
		}

		public double TStart
		{
			[CompilerGenerated]
			get
			{
				return wWGBgLMwe9i;
			}
			[CompilerGenerated]
			set
			{
				wWGBgLMwe9i = value;
			}
		}

		public double TEnd
		{
			[CompilerGenerated]
			get
			{
				return wrhBgCsZmV4;
			}
			[CompilerGenerated]
			set
			{
				wrhBgCsZmV4 = value;
			}
		}

		internal static bool MnU3drIwWfTqD355VlB4()
		{
			return Ojh2kxIwS9nSvoS0mbUL == null;
		}
	}

	private class Jqpub3BgiSpQdnFHBJSM
	{
		[CompilerGenerated]
		private double w66BgeElW1L;

		[CompilerGenerated]
		private string ehIBglGnSxx;

		[CompilerGenerated]
		private int nCFBgMWS6wn;

		internal static object IWbxjIIw5BhuoI8udl7f;

		public double T
		{
			[CompilerGenerated]
			get
			{
				return w66BgeElW1L;
			}
			[CompilerGenerated]
			set
			{
				w66BgeElW1L = value;
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return ehIBglGnSxx;
			}
			[CompilerGenerated]
			set
			{
				ehIBglGnSxx = value;
			}
		}

		public int Priority
		{
			[CompilerGenerated]
			get
			{
				return nCFBgMWS6wn;
			}
			[CompilerGenerated]
			set
			{
				nCFBgMWS6wn = value;
			}
		}

		internal static bool wXkk59Iwum2PmO5FrRKc()
		{
			return IWbxjIIw5BhuoI8udl7f == null;
		}
	}

	private class zi5n03Bg9f8pgibryAFS : ISelectionFilter
	{
		internal static object JrrRUjIw7RhjxUlbQKrL;

		public bool AllowElement(Element element_0)
		{
			if (!(element_0 is FamilyInstance { Category: not null } familyInstance))
			{
				return false;
			}
			return familyInstance.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool F07uChIwOu40EDuvWxpr()
		{
			return JrrRUjIw7RhjxUlbQKrL == null;
		}
	}

	private readonly UIDocument y6djKhFkxl4;

	private readonly QuickBeam2DHandler OEvjKwLZe4J;

	private readonly ExternalEvent DHMjKQYxDnD;

	private readonly ContinuousBeamSolver PnAjK6ZLO9F = new ContinuousBeamSolver();

	private readonly Frame2DSolver ouLjKrU61eX = new Frame2DSolver();

	[CompilerGenerated]
	private readonly ObservableCollection<QuickBeamSpanItem> hHTjKXItFna = new ObservableCollection<QuickBeamSpanItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<QuickBeamLoadRow> hXsjK0ikqRb = new ObservableCollection<QuickBeamLoadRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<QuickBeamSpanResult> FcmjK2lfNwc = new ObservableCollection<QuickBeamSpanResult>();

	[CompilerGenerated]
	private readonly ObservableCollection<FrameNode> RbTjKfk9Ps8 = new ObservableCollection<FrameNode>();

	[CompilerGenerated]
	private readonly ObservableCollection<FrameElement2D> s9WjKIfpj71 = new ObservableCollection<FrameElement2D>();

	private FrameAnalysisResult kIxjKyIY5W8;

	private string L6rjKSEL9Bs = "select";

	private FrameSupportType OEcjKWnOGyt = FrameSupportType.Pin;

	private double iDDjK85ldph = 15.0;

	private bool mIEjK5ZL8m6;

	private bool S77jKuZqJPU = true;

	[CompilerGenerated]
	private readonly List<ConcreteGrade> kfojK15jMfH = new List<ConcreteGrade>
	{
		ConcreteGrade.B20,
		ConcreteGrade.B25,
		ConcreteGrade.B30,
		ConcreteGrade.B35,
		ConcreteGrade.B40
	};

	[CompilerGenerated]
	private readonly List<RebarGrade> v50jK7VTV34 = new List<RebarGrade>
	{
		RebarGrade.CB300V,
		RebarGrade.CB400V,
		RebarGrade.CB500V
	};

	[CompilerGenerated]
	private readonly List<string> s47jKOIIXiR = new List<string> { "Ngàm", "Khớp", "Lăn", "Console" };

	[CompilerGenerated]
	private readonly List<string> gZNjKqDbXfV = new List<string> { "q đều", "P điểm" };

	private double k7mjKgTQD16 = 15.0;

	private bool nBFjKaIZ8Dq;

	private double wlsjKKFGgvl = 3.5;

	private double PAhjKE18iBT = 4.5;

	private string DKLjK4kfOdu = "Tường 100 (6.0 kN/m)";

	[CompilerGenerated]
	private readonly List<string> IIajKo0irDC = new List<string> { "Không tường (0 kN/m)", "Tường 100 (6.0 kN/m)", "Tường 200 (12.0 kN/m)", "Tường 100 cao (8.0 kN/m)", "Tường 200 cao (15.0 kN/m)" };

	private ConcreteGrade YF8jKk7EgNG = ConcreteGrade.B25;

	private RebarGrade Q2FjKA8McHK = RebarGrade.CB400V;

	private bool sIwjKFSnPx4 = true;

	private string X2YjKYPJhJv = "Thời gian giải: 0.08 ms (Neq = 3 DOFs)";

	private ContinuousBeamResult UOxjKdRxLlm;

	private string DQyjKpaqkkA = "";

	[CompilerGenerated]
	private readonly List<string> Br4jKt0PT8k = new List<string> { "Tự động", "Φ14", "Φ16", "Φ18", "Φ20", "Φ22", "Φ25" };

	[CompilerGenerated]
	private readonly List<string> GV5jKzoO6ib = new List<string> { "Tự động", "Φ6", "Φ8", "Φ10" };

	private string NJkjEVSMva8 = "Tự động";

	private string oQXjEnYiKFp = "Tự động";

	[CompilerGenerated]
	private Action bd0jEs74SNB;

	[CompilerGenerated]
	private Action sbjjEHE5oWM;

	[CompilerGenerated]
	private Action U6sjEUWqWTE;

	[CompilerGenerated]
	private Action lvkjELyK1X0;

	[CompilerGenerated]
	private readonly ICommand O3YjECucpiB;

	[CompilerGenerated]
	private readonly ICommand BPJjEiD5Hwo;

	[CompilerGenerated]
	private readonly ICommand AKNjEeTSPdV;

	[CompilerGenerated]
	private readonly ICommand lg4jElAt0nR;

	[CompilerGenerated]
	private readonly ICommand MZIjEM7lQEm;

	[CompilerGenerated]
	private readonly ICommand oNXjE9g1Jpc;

	[CompilerGenerated]
	private readonly ICommand DHDjEx3C9yu;

	[CompilerGenerated]
	private readonly ICommand YNDjEm8rhK5;

	[CompilerGenerated]
	private readonly ICommand iwojEj5TLI9;

	[CompilerGenerated]
	private readonly ICommand K8JjENnLwv4;

	[CompilerGenerated]
	private readonly ICommand NNWjEcaipFN;

	[CompilerGenerated]
	private readonly ICommand yCxjETAycE3;

	[CompilerGenerated]
	private readonly ICommand nOijE3mtq2r;

	[CompilerGenerated]
	private readonly ICommand bLPjEZ7oA0V;

	[CompilerGenerated]
	private readonly ICommand I1bjEPcQxec;

	[CompilerGenerated]
	private readonly ICommand wY8jER3EsLV;

	[CompilerGenerated]
	private readonly ICommand absjEJFcfrr;

	[CompilerGenerated]
	private readonly ICommand jLfjEDimdYa;

	[CompilerGenerated]
	private readonly ICommand e5EjEblgULj;

	[CompilerGenerated]
	private readonly ICommand QW5jEvxYlWL;

	[CompilerGenerated]
	private readonly ICommand rdMjEBZN4t2;

	[CompilerGenerated]
	private readonly ICommand gPxjEGluVge;

	[CompilerGenerated]
	private readonly ICommand TOyjEhJyCHA;

	[CompilerGenerated]
	private readonly ICommand nBIjEw4Cl1T;

	[CompilerGenerated]
	private readonly ICommand h4ijEQNBc1w;

	internal static object YT8Hhn6uw87G7TIc7g7b;

	public ObservableCollection<QuickBeamSpanItem> Spans
	{
		[CompilerGenerated]
		get
		{
			return hHTjKXItFna;
		}
	}

	public ObservableCollection<QuickBeamLoadRow> Loads
	{
		[CompilerGenerated]
		get
		{
			return hXsjK0ikqRb;
		}
	}

	public ObservableCollection<QuickBeamSpanResult> ScheduleColumns
	{
		[CompilerGenerated]
		get
		{
			return FcmjK2lfNwc;
		}
	}

	public bool HasAnyDesignWarning => ScheduleColumns.Any((QuickBeamSpanResult c) => c.HasAnyWarning);

	public string DesignWarningSummaryText
	{
		get
		{
			int num = Enumerable.Count(ScheduleColumns, (QuickBeamSpanResult c) => c.HasAnyWarning);
			if (num != 0)
			{
				IEnumerable<string> values = from c in ScheduleColumns
					where c.HasAnyWarning
					select c.HeaderTitle;
				return $"Có {num} vị trí cảnh báo ({string.Join(", ", values)})";
			}
			return "Tất cả vị trí ĐẠT (TCVN 5574:2018)";
		}
	}

	public string DesignWarningTooltip
	{
		get
		{
			List<QuickBeamSpanResult> list = ScheduleColumns.Where((QuickBeamSpanResult c) => c.HasAnyWarning).ToList();
			if (list.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("DANH SÁCH MẶT CẮT CẦN LƯU Ý / ĐIỀU CHỈNH:");
				foreach (QuickBeamSpanResult item in list)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 2, stringBuilder2);
					handler.AppendLiteral("• ");
					handler.AppendFormatted(item.HeaderTitle);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(item.SpanTitle.Split(':')[0]);
					handler.AppendLiteral("):");
					stringBuilder3.AppendLine(ref handler);
					if (item.IsOverAlphaR)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(91, 2, stringBuilder2);
						handler.AppendLiteral("  - Vùng nén bê tông: αm = ");
						handler.AppendFormatted(item.AlphaM, "F3");
						handler.AppendLiteral(" > αR = ");
						handler.AppendFormatted(item.AlphaR, "F3");
						handler.AppendLiteral(" (Bê tông quá tải, cần tăng h dầm hoặc đặt thép kép A's)");
						stringBuilder4.AppendLine(ref handler);
					}
					if (item.IsTopInsufficient)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
						handler.AppendLiteral("  - Thép Trên: As chọn ");
						handler.AppendFormatted(item.AsTopChosen, "F2");
						handler.AppendLiteral(" cm² < As yc ");
						handler.AppendFormatted(item.AsRequired, "F2");
						handler.AppendLiteral(" cm² (Thiếu ");
						handler.AppendFormatted(item.AsRequired - item.AsTopChosen, "F2");
						handler.AppendLiteral(" cm²)");
						stringBuilder5.AppendLine(ref handler);
					}
					if (item.IsBotInsufficient)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 3, stringBuilder2);
						handler.AppendLiteral("  - Thép Dưới: As chọn ");
						handler.AppendFormatted(item.AsBotChosen, "F2");
						handler.AppendLiteral(" cm² < As yc ");
						handler.AppendFormatted(item.AsRequired, "F2");
						handler.AppendLiteral(" cm² (Thiếu ");
						handler.AppendFormatted(item.AsRequired - item.AsBotChosen, "F2");
						handler.AppendLiteral(" cm²)");
						stringBuilder6.AppendLine(ref handler);
					}
					if (item.IsTopOverMuMax)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
						handler.AppendLiteral("  - Thép Trên: μ = ");
						handler.AppendFormatted(item.MuTop, "F2");
						handler.AppendLiteral("% > 2.5% (Vượt hàm lượng kinh tế)");
						stringBuilder7.AppendLine(ref handler);
					}
					if (item.IsBotOverMuMax)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
						handler.AppendLiteral("  - Thép Dưới: μ = ");
						handler.AppendFormatted(item.MuBot, "F2");
						handler.AppendLiteral("% > 2.5% (Vượt hàm lượng kinh tế)");
						stringBuilder8.AppendLine(ref handler);
					}
				}
				return stringBuilder.ToString().TrimEnd();
			}
			return "Tất cả các vị trí đều thỏa mãn điều kiện chịu uốn và hàm lượng cốt thép theo TCVN 5574:2018.";
		}
	}

	public ObservableCollection<FrameNode> FrameNodes
	{
		[CompilerGenerated]
		get
		{
			return RbTjKfk9Ps8;
		}
	}

	public ObservableCollection<FrameElement2D> FrameElements
	{
		[CompilerGenerated]
		get
		{
			return s9WjKIfpj71;
		}
	}

	public FrameAnalysisResult FrameResult
	{
		get
		{
			return kIxjKyIY5W8;
		}
		private set
		{
			kIxjKyIY5W8 = value;
			OnPropertyChanged("FrameResult");
		}
	}

	public string CadToolMode
	{
		get
		{
			return L6rjKSEL9Bs;
		}
		set
		{
			L6rjKSEL9Bs = value;
			OnPropertyChanged("CadToolMode");
		}
	}

	public FrameSupportType SelectedSupportTypeToAssign
	{
		get
		{
			return OEcjKWnOGyt;
		}
		set
		{
			OEcjKWnOGyt = value;
			OnPropertyChanged("SelectedSupportTypeToAssign");
		}
	}

	public double SelectedLoadValueToAssign
	{
		get
		{
			return iDDjK85ldph;
		}
		set
		{
			iDDjK85ldph = value;
			OnPropertyChanged("SelectedLoadValueToAssign");
		}
	}

	public bool IsOrthoEnabled
	{
		get
		{
			return mIEjK5ZL8m6;
		}
		set
		{
			mIEjK5ZL8m6 = value;
			OnPropertyChanged("IsOrthoEnabled");
		}
	}

	public bool IsSnapEnabled
	{
		get
		{
			return S77jKuZqJPU;
		}
		set
		{
			S77jKuZqJPU = value;
			OnPropertyChanged("IsSnapEnabled");
		}
	}

	public List<ConcreteGrade> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return kfojK15jMfH;
		}
	}

	public List<RebarGrade> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return v50jK7VTV34;
		}
	}

	public List<string> SupportTypes
	{
		[CompilerGenerated]
		get
		{
			return s47jKOIIXiR;
		}
	}

	public List<string> LoadTypes
	{
		[CompilerGenerated]
		get
		{
			return gZNjKqDbXfV;
		}
	}

	public double QuickUniformValue
	{
		get
		{
			return k7mjKgTQD16;
		}
		set
		{
			k7mjKgTQD16 = value;
			OnPropertyChanged("QuickUniformValue");
		}
	}

	public bool IsSlabCalcVisible
	{
		get
		{
			return nBFjKaIZ8Dq;
		}
		set
		{
			nBFjKaIZ8Dq = value;
			OnPropertyChanged("IsSlabCalcVisible");
		}
	}

	public double SlabTributaryWidth
	{
		get
		{
			return wlsjKKFGgvl;
		}
		set
		{
			wlsjKKFGgvl = value;
			OnPropertyChanged("SlabTributaryWidth");
		}
	}

	public double SlabLoadPerM2
	{
		get
		{
			return PAhjKE18iBT;
		}
		set
		{
			PAhjKE18iBT = value;
			OnPropertyChanged("SlabLoadPerM2");
		}
	}

	public string SelectedWallType
	{
		get
		{
			return DKLjK4kfOdu;
		}
		set
		{
			DKLjK4kfOdu = value;
			OnPropertyChanged("SelectedWallType");
		}
	}

	public List<string> WallTypes
	{
		[CompilerGenerated]
		get
		{
			return IIajKo0irDC;
		}
	}

	public ConcreteGrade SelectedConcrete
	{
		get
		{
			return YF8jKk7EgNG;
		}
		set
		{
			if (YF8jKk7EgNG != value)
			{
				YF8jKk7EgNG = value;
				OnPropertyChanged("SelectedConcrete");
				KDAjauIPudJ();
			}
		}
	}

	public RebarGrade SelectedRebar
	{
		get
		{
			return Q2FjKA8McHK;
		}
		set
		{
			if (Q2FjKA8McHK != value)
			{
				Q2FjKA8McHK = value;
				OnPropertyChanged("SelectedRebar");
				KDAjauIPudJ();
			}
		}
	}

	public bool IncludeSelfWeight
	{
		get
		{
			return sIwjKFSnPx4;
		}
		set
		{
			if (sIwjKFSnPx4 != value)
			{
				sIwjKFSnPx4 = value;
				OnPropertyChanged("IncludeSelfWeight");
				KDAjauIPudJ();
			}
		}
	}

	public string FemTimeLog
	{
		get
		{
			return X2YjKYPJhJv;
		}
		set
		{
			X2YjKYPJhJv = value;
			OnPropertyChanged("FemTimeLog");
		}
	}

	public ContinuousBeamResult AnalysisResult
	{
		get
		{
			return UOxjKdRxLlm;
		}
		private set
		{
			UOxjKdRxLlm = value;
			OnPropertyChanged("AnalysisResult");
		}
	}

	public string CalculationReport
	{
		get
		{
			return DQyjKpaqkkA;
		}
		set
		{
			DQyjKpaqkkA = value;
			OnPropertyChanged("CalculationReport");
		}
	}

	public List<string> MainDiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return Br4jKt0PT8k;
		}
	}

	public List<string> StirrupDiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return GV5jKzoO6ib;
		}
	}

	public string SelectedMainDiameter
	{
		get
		{
			return NJkjEVSMva8;
		}
		set
		{
			if (NJkjEVSMva8 != value)
			{
				NJkjEVSMva8 = value;
				OnPropertyChanged("SelectedMainDiameter");
				rQrjaqOVFcV();
				e8Qjaowrwlw();
			}
		}
	}

	public string SelectedStirrupDiameter
	{
		get
		{
			return oQXjEnYiKFp;
		}
		set
		{
			if (oQXjEnYiKFp != value)
			{
				oQXjEnYiKFp = value;
				OnPropertyChanged("SelectedStirrupDiameter");
				rQrjaqOVFcV();
				e8Qjaowrwlw();
			}
		}
	}

	public Action OnAnalysisUpdated
	{
		[CompilerGenerated]
		get
		{
			return bd0jEs74SNB;
		}
		[CompilerGenerated]
		set
		{
			bd0jEs74SNB = value;
		}
	}

	public Action HideAction
	{
		[CompilerGenerated]
		get
		{
			return sbjjEHE5oWM;
		}
		[CompilerGenerated]
		set
		{
			sbjjEHE5oWM = value;
		}
	}

	public Action ShowAction
	{
		[CompilerGenerated]
		get
		{
			return U6sjEUWqWTE;
		}
		[CompilerGenerated]
		set
		{
			U6sjEUWqWTE = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return lvkjELyK1X0;
		}
		[CompilerGenerated]
		set
		{
			lvkjELyK1X0 = value;
		}
	}

	public ICommand AddSpanCommand
	{
		[CompilerGenerated]
		get
		{
			return O3YjECucpiB;
		}
	}

	public ICommand RemoveSpanCommand
	{
		[CompilerGenerated]
		get
		{
			return BPJjEiD5Hwo;
		}
	}

	public ICommand AddLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return AKNjEeTSPdV;
		}
	}

	public ICommand RemoveLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return lg4jElAt0nR;
		}
	}

	public ICommand RunSolverCommand
	{
		[CompilerGenerated]
		get
		{
			return MZIjEM7lQEm;
		}
	}

	public ICommand PickBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return oNXjE9g1Jpc;
		}
	}

	public ICommand Create3DRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return DHDjEx3C9yu;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return YNDjEm8rhK5;
		}
	}

	public ICommand RebuildRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return iwojEj5TLI9;
		}
	}

	public ICommand ApplyQuickUniformAllCommand
	{
		[CompilerGenerated]
		get
		{
			return K8JjENnLwv4;
		}
	}

	public ICommand ApplyPresetLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return NNWjEcaipFN;
		}
	}

	public ICommand ClearAllLoadsCommand
	{
		[CompilerGenerated]
		get
		{
			return yCxjETAycE3;
		}
	}

	public ICommand ToggleSlabCalcCommand
	{
		[CompilerGenerated]
		get
		{
			return nOijE3mtq2r;
		}
	}

	public ICommand ApplySlabWallLoadCommand
	{
		[CompilerGenerated]
		get
		{
			return bLPjEZ7oA0V;
		}
	}

	public ICommand SetCadToolModeCommand
	{
		[CompilerGenerated]
		get
		{
			return I1bjEPcQxec;
		}
	}

	public ICommand SetSupportTypeToAssignCommand
	{
		[CompilerGenerated]
		get
		{
			return wY8jER3EsLV;
		}
	}

	public ICommand ToggleOrthoCommand
	{
		[CompilerGenerated]
		get
		{
			return absjEJFcfrr;
		}
	}

	public ICommand ToggleSnapCommand
	{
		[CompilerGenerated]
		get
		{
			return jLfjEDimdYa;
		}
	}

	public ICommand LoadPresetContinuousBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return e5EjEblgULj;
		}
	}

	public ICommand LoadPresetSlopedBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return QW5jEvxYlWL;
		}
	}

	public ICommand LoadPresetPortalFrameCommand
	{
		[CompilerGenerated]
		get
		{
			return rdMjEBZN4t2;
		}
	}

	public ICommand LoadPresetConsoleCommand
	{
		[CompilerGenerated]
		get
		{
			return gPxjEGluVge;
		}
	}

	public ICommand ClearCadModelCommand
	{
		[CompilerGenerated]
		get
		{
			return TOyjEhJyCHA;
		}
	}

	public ICommand ExportEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return nBIjEw4Cl1T;
		}
	}

	public ICommand ExportRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return h4ijEQNBc1w;
		}
	}

	public void lqQjaJYxoxd()
	{
		OnPropertyChanged("HasAnyDesignWarning");
		OnPropertyChanged("DesignWarningSummaryText");
		OnPropertyChanged("DesignWarningTooltip");
	}

	public QuickBeam2DViewModel(UIDocument uidocument_1 = null, QuickBeam2DHandler quickBeam2DHandler_1 = null, ExternalEvent externalEvent_1 = null)
	{
		y6djKhFkxl4 = uidocument_1;
		OEvjKwLZe4J = quickBeam2DHandler_1;
		DHMjKQYxDnD = externalEvent_1;
		O3YjECucpiB = new RelayCommand((object object_2) =>
		{
			CYbja2TQu1c();
		});
		BPJjEiD5Hwo = new RelayCommand((object object_2) =>
		{
			DsOjaf7fDkX();
		});
		AKNjEeTSPdV = new RelayCommand((object object_2) =>
		{
			glSjaIYJkl1();
		});
		lg4jElAt0nR = new RelayCommand((object object_2) =>
		{
			lmhjayA8xMv(object_2 as QuickBeamLoadRow);
		});
		MZIjEM7lQEm = new RelayCommand((object object_2) =>
		{
			KDAjauIPudJ();
		});
		oNXjE9g1Jpc = new RelayCommand((object object_2) =>
		{
			YajjakT9Hxx();
		});
		DHDjEx3C9yu = new RelayCommand((object object_2) =>
		{
			Afdjadp5MWr();
		});
		YNDjEm8rhK5 = new RelayCommand((object object_2) =>
		{
			vxbja1FvsyT();
		});
		iwojEj5TLI9 = new RelayCommand((object object_2) =>
		{
			rQrjaqOVFcV();
			e8Qjaowrwlw();
		});
		K8JjENnLwv4 = new RelayCommand((object object_2) =>
		{
			bMxjaSXoS3L(QuickUniformValue);
		});
		NNWjEcaipFN = new RelayCommand((object object_2) =>
		{
			if (object_2 != null && double.TryParse(object_2.ToString(), out var result))
			{
				QuickUniformValue = result;
				bMxjaSXoS3L(result);
			}
		});
		yCxjETAycE3 = new RelayCommand((object object_2) =>
		{
			Loads.Clear();
			foreach (FrameElement2D frameElement in FrameElements)
			{
				frameElement.Q = 0.0;
				frameElement.PointLoadP = null;
			}
			KDAjauIPudJ();
		});
		nOijE3mtq2r = new RelayCommand((object object_2) =>
		{
			IsSlabCalcVisible = !IsSlabCalcVisible;
		});
		bLPjEZ7oA0V = new RelayCommand((object object_2) =>
		{
			xWVjaWZ21Dl();
		});
		I1bjEPcQxec = new RelayCommand((object object_2) =>
		{
			if (object_2 is string cadToolMode)
			{
				CadToolMode = cadToolMode;
			}
		});
		wY8jER3EsLV = new RelayCommand((object object_2) =>
		{
			if (!(object_2 is FrameSupportType selectedSupportTypeToAssign))
			{
				if (object_2 is string value && Enum.TryParse<FrameSupportType>(value, out var result))
				{
					SelectedSupportTypeToAssign = result;
				}
			}
			else
			{
				SelectedSupportTypeToAssign = selectedSupportTypeToAssign;
			}
		});
		absjEJFcfrr = new RelayCommand((object object_2) =>
		{
			IsOrthoEnabled = !IsOrthoEnabled;
		});
		jLfjEDimdYa = new RelayCommand((object object_2) =>
		{
			IsSnapEnabled = !IsSnapEnabled;
		});
		e5EjEblgULj = new RelayCommand((object object_2) =>
		{
			P81jaDOxfJF();
		});
		QW5jEvxYlWL = new RelayCommand((object object_2) =>
		{
			P2ajabLrIuS();
		});
		rdMjEBZN4t2 = new RelayCommand((object object_2) =>
		{
			nPBjavxpJaj();
		});
		gPxjEGluVge = new RelayCommand((object object_2) =>
		{
			bbtjaBv6Tqx();
		});
		TOyjEhJyCHA = new RelayCommand((object object_2) =>
		{
			l74jaGZUixg();
		});
		nBIjEw4Cl1T = new RelayCommand((object object_2) =>
		{
			VQ6japrt8x2();
		});
		h4ijEQNBc1w = new RelayCommand((object object_2) =>
		{
			HSSjat2J9Ot();
		});
		P81jaDOxfJF();
	}

	public void P81jaDOxfJF()
	{
		FrameNodes.Clear();
		FrameElements.Clear();
		Spans.Clear();
		Loads.Clear();
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 1,
			Length = 6.0,
			Width = 250.0,
			Height = 500.0,
			Support = "Ngàm"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 2,
			Length = 5.5,
			Width = 250.0,
			Height = 500.0,
			Support = "Khớp"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 3,
			Length = 4.5,
			Width = 220.0,
			Height = 400.0,
			Support = "Lăn"
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 1,
			Type = "q đều",
			Value = 18.5,
			Position = 0.0
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 2,
			Type = "P điểm",
			Value = 35.0,
			Position = 2.75
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 3,
			Type = "q đều",
			Value = 14.0,
			Position = 0.0
		});
		FrameNode item = new FrameNode(1, 0.0, 0.0, FrameSupportType.Fixed);
		FrameNode item2 = new FrameNode(2, 6.0, 0.0, FrameSupportType.Pin);
		FrameNode item3 = new FrameNode(3, 11.5, 0.0, FrameSupportType.Pin);
		FrameNode item4 = new FrameNode(4, 16.0, 0.0, FrameSupportType.RollerY);
		FrameNodes.Add(item);
		FrameNodes.Add(item2);
		FrameNodes.Add(item3);
		FrameNodes.Add(item4);
		FrameElement2D item5 = new FrameElement2D(1, 1, 2, 0.25, 0.5, 30000000.0)
		{
			Q = 18.5
		};
		FrameElement2D item6 = new FrameElement2D(2, 2, 3, 0.25, 0.5, 30000000.0)
		{
			Q = 0.0,
			PointLoadP = 35.0,
			PointLoadPos = 2.75
		};
		FrameElement2D item7 = new FrameElement2D(3, 3, 4, 0.22, 0.4, 30000000.0)
		{
			Q = 14.0
		};
		FrameElements.Add(item5);
		FrameElements.Add(item6);
		FrameElements.Add(item7);
		KDAjauIPudJ();
	}

	public void P2ajabLrIuS()
	{
		FrameNodes.Clear();
		FrameElements.Clear();
		Spans.Clear();
		Loads.Clear();
		FrameNode item = new FrameNode(1, 0.0, 0.0, FrameSupportType.Pin);
		FrameNode item2 = new FrameNode(2, 5.0, 2.0, FrameSupportType.RollerY);
		FrameNode item3 = new FrameNode(3, 11.0, 2.0, FrameSupportType.RollerY);
		FrameNodes.Add(item);
		FrameNodes.Add(item2);
		FrameNodes.Add(item3);
		FrameElement2D item4 = new FrameElement2D(1, 1, 2, 0.25, 0.5, 30000000.0)
		{
			Q = 16.0
		};
		FrameElement2D item5 = new FrameElement2D(2, 2, 3, 0.25, 0.5, 30000000.0)
		{
			Q = 16.0
		};
		FrameElements.Add(item4);
		FrameElements.Add(item5);
		double value = Math.Sqrt(29.0);
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 1,
			Length = Math.Round(value, 2),
			Width = 250.0,
			Height = 500.0,
			Support = "Khớp"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 2,
			Length = 6.0,
			Width = 250.0,
			Height = 500.0,
			Support = "Lăn"
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 1,
			Type = "q đều",
			Value = 16.0,
			Position = 0.0
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 2,
			Type = "q đều",
			Value = 16.0,
			Position = 0.0
		});
		KDAjauIPudJ();
	}

	public void nPBjavxpJaj()
	{
		FrameNodes.Clear();
		FrameElements.Clear();
		Spans.Clear();
		Loads.Clear();
		FrameNode item = new FrameNode(1, 0.0, 0.0, FrameSupportType.Fixed);
		FrameNode item2 = new FrameNode(2, 0.0, 3.8);
		FrameNode item3 = new FrameNode(3, 6.0, 3.8);
		FrameNode item4 = new FrameNode(4, 6.0, 0.0, FrameSupportType.Fixed);
		FrameNodes.Add(item);
		FrameNodes.Add(item2);
		FrameNodes.Add(item3);
		FrameNodes.Add(item4);
		FrameElement2D item5 = new FrameElement2D(1, 1, 2, 0.3, 0.3, 30000000.0)
		{
			Q = 0.0
		};
		FrameElement2D item6 = new FrameElement2D(2, 2, 3, 0.25, 0.5, 30000000.0)
		{
			Q = 20.0
		};
		FrameElement2D item7 = new FrameElement2D(3, 4, 3, 0.3, 0.3, 30000000.0)
		{
			Q = 0.0
		};
		FrameElements.Add(item5);
		FrameElements.Add(item6);
		FrameElements.Add(item7);
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 1,
			Length = 3.8,
			Width = 300.0,
			Height = 300.0,
			Support = "Ngàm"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 2,
			Length = 6.0,
			Width = 250.0,
			Height = 500.0,
			Support = "Khớp"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 3,
			Length = 3.8,
			Width = 300.0,
			Height = 300.0,
			Support = "Ngàm"
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 2,
			Type = "q đều",
			Value = 20.0,
			Position = 0.0
		});
		KDAjauIPudJ();
	}

	public void bbtjaBv6Tqx()
	{
		FrameNodes.Clear();
		FrameElements.Clear();
		Spans.Clear();
		Loads.Clear();
		FrameNode item = new FrameNode(1, 0.0, 0.0, FrameSupportType.Fixed);
		FrameNode item2 = new FrameNode(2, 4.0, 0.0);
		FrameNode item3 = new FrameNode(3, 6.5, -1.2);
		FrameNodes.Add(item);
		FrameNodes.Add(item2);
		FrameNodes.Add(item3);
		FrameElement2D item4 = new FrameElement2D(1, 1, 2, 0.25, 0.5, 30000000.0)
		{
			Q = 18.0
		};
		FrameElement2D item5 = new FrameElement2D(2, 2, 3, 0.22, 0.4, 30000000.0)
		{
			Q = 12.0
		};
		FrameElements.Add(item4);
		FrameElements.Add(item5);
		double value = Math.Sqrt(7.6899999999999995);
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 1,
			Length = 4.0,
			Width = 250.0,
			Height = 500.0,
			Support = "Ngàm"
		});
		Spans.Add(new QuickBeamSpanItem
		{
			Id = 2,
			Length = Math.Round(value, 2),
			Width = 220.0,
			Height = 400.0,
			Support = "Console"
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 1,
			Type = "q đều",
			Value = 18.0,
			Position = 0.0
		});
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 2,
			Type = "q đều",
			Value = 12.0,
			Position = 0.0
		});
		KDAjauIPudJ();
	}

	public void l74jaGZUixg()
	{
		FrameNodes.Clear();
		FrameElements.Clear();
		Spans.Clear();
		Loads.Clear();
		AnalysisResult = null;
		FrameResult = null;
		ScheduleColumns.Clear();
		CalculationReport = "";
		FemTimeLog = "Mô hình trống. Hãy click chuột để vẽ kết cấu dầm / khung mới.";
		OnAnalysisUpdated?.Invoke();
	}

	public FrameNode fUsjah7Wa4j(double double_4, double double_5, FrameSupportType frameSupportType_1 = FrameSupportType.Free, double double_6 = 0.15)
	{
		foreach (FrameNode frameNode in FrameNodes)
		{
			if (!(Math.Sqrt(Math.Pow(frameNode.X - double_4, 2.0) + Math.Pow(frameNode.Y - double_5, 2.0)) > double_6))
			{
				return frameNode;
			}
		}
		FrameNode newFrameNode = new FrameNode((FrameNodes.Count <= 0) ? 1 : (FrameNodes.Max((FrameNode n) => n.Id) + 1), double_4, double_5, frameSupportType_1);
		FrameNodes.Add(newFrameNode);
		return newFrameNode;
	}

	public FrameElement2D SGljawXIDh4(FrameNode frameNode_0, FrameNode frameNode_1, double double_4 = 250.0, double double_5 = 500.0, double double_6 = 15.0)
	{
		if (frameNode_0 == null || frameNode_1 == null || frameNode_0.Id == frameNode_1.Id)
		{
			return null;
		}
		foreach (FrameElement2D frameElement in FrameElements)
		{
			if ((frameElement.NodeIId == frameNode_0.Id && frameElement.NodeJId == frameNode_1.Id) || (frameElement.NodeIId == frameNode_1.Id && frameElement.NodeJId == frameNode_0.Id))
			{
				return frameElement;
			}
		}
		FrameElement2D frameElement2D2 = new FrameElement2D((FrameElements.Count <= 0) ? 1 : (FrameElements.Max((FrameElement2D e) => e.Id) + 1), frameNode_0.Id, frameNode_1.Id, double_4 / 1000.0, double_5 / 1000.0, 30000000.0)
		{
			Q = double_6
		};
		FrameElements.Add(frameElement2D2);
		KDAjauIPudJ();
		return frameElement2D2;
	}

	public void nujjaQ8FE88(int int_0, FrameSupportType frameSupportType_1)
	{
		FrameNode frameNode = FrameNodes.FirstOrDefault((FrameNode n) => n.Id == int_0);
		if (frameNode != null)
		{
			frameNode.SupportType = frameSupportType_1;
			KDAjauIPudJ();
		}
	}

	public void hoGja6cnPDE(int int_0)
	{
		FrameElement2D frameElement2D2 = FrameElements.FirstOrDefault((FrameElement2D e) => e.Id == int_0);
		if (frameElement2D2 != null)
		{
			FrameElements.Remove(frameElement2D2);
			KDAjauIPudJ();
		}
	}

	public void iJEjar5fKog(int int_0)
	{
		foreach (FrameElement2D item in FrameElements.Where((FrameElement2D e) => e.NodeIId == int_0 || e.NodeJId == int_0).ToList())
		{
			FrameElements.Remove(item);
		}
		FrameNode frameNode = FrameNodes.FirstOrDefault((FrameNode n) => n.Id == int_0);
		if (frameNode != null)
		{
			FrameNodes.Remove(frameNode);
		}
		KDAjauIPudJ();
	}

	public void LVjjaXIhcQc(int int_0, double double_4, double? nullable_0 = null, double? nullable_1 = null)
	{
		FrameElement2D frameElement2D2 = FrameElements.FirstOrDefault((FrameElement2D e) => e.Id == int_0);
		if (frameElement2D2 == null)
		{
			return;
		}
		frameElement2D2.Q = double_4;
		if (nullable_0.HasValue && nullable_0.Value > 0.0)
		{
			frameElement2D2.PointLoadP = nullable_0.Value;
			frameElement2D2.PointLoadPos = nullable_1 ?? (frameElement2D2.Length / 2.0);
		}
		QuickBeamLoadRow quickBeamLoadRow2 = Loads.FirstOrDefault((QuickBeamLoadRow l) => l.SpanId == int_0 && l.Type.Contains("q"));
		if (double_4 <= 0.0)
		{
			if (quickBeamLoadRow2 != null)
			{
				Loads.Remove(quickBeamLoadRow2);
			}
		}
		else if (quickBeamLoadRow2 == null)
		{
			Loads.Add(new QuickBeamLoadRow
			{
				SpanId = int_0,
				Type = "q đều",
				Value = double_4,
				Position = 0.0
			});
		}
		else
		{
			quickBeamLoadRow2.Value = double_4;
		}
		if (nullable_0.HasValue && nullable_0.Value > 0.0)
		{
			QuickBeamLoadRow quickBeamLoadRow3 = Loads.FirstOrDefault((QuickBeamLoadRow l) => l.SpanId == int_0 && l.Type.Contains("P"));
			if (quickBeamLoadRow3 == null)
			{
				Loads.Add(new QuickBeamLoadRow
				{
					SpanId = int_0,
					Type = "P điểm",
					Value = nullable_0.Value,
					Position = (nullable_1 ?? (frameElement2D2.Length / 2.0))
				});
			}
			else
			{
				quickBeamLoadRow3.Value = nullable_0.Value;
				quickBeamLoadRow3.Position = nullable_1 ?? (frameElement2D2.Length / 2.0);
			}
		}
		KDAjauIPudJ();
		OnAnalysisUpdated?.Invoke();
	}

	public void JQwja0lypyn(int int_0)
	{
		FrameElement2D frameElement2D2 = FrameElements.FirstOrDefault((FrameElement2D e) => e.Id == int_0);
		if (frameElement2D2 == null)
		{
			return;
		}
		frameElement2D2.Q = 0.0;
		frameElement2D2.PointLoadP = null;
		frameElement2D2.PointLoadPos = null;
		foreach (QuickBeamLoadRow item in Loads.Where((QuickBeamLoadRow l) => l.SpanId == int_0).ToList())
		{
			Loads.Remove(item);
		}
		KDAjauIPudJ();
		OnAnalysisUpdated?.Invoke();
	}

	public void CYbja2TQu1c()
	{
		int id = Spans.Count + 1;
		Spans.Add(new QuickBeamSpanItem
		{
			Id = id,
			Length = 5.0,
			Width = 250.0,
			Height = 500.0,
			Support = "Lăn"
		});
		B1Uja8fHevj();
		KDAjauIPudJ();
	}

	public void DsOjaf7fDkX()
	{
		if (Spans.Count > 1)
		{
			Spans.RemoveAt(Spans.Count - 1);
			B1Uja8fHevj();
			KDAjauIPudJ();
		}
	}

	public void glSjaIYJkl1()
	{
		Loads.Add(new QuickBeamLoadRow
		{
			SpanId = 1,
			Type = "q đều",
			Value = 12.0,
			Position = 0.0
		});
		B1Uja8fHevj();
		KDAjauIPudJ();
	}

	public void lmhjayA8xMv(QuickBeamLoadRow quickBeamLoadRow_0)
	{
		if (quickBeamLoadRow_0 != null && Loads.Contains(quickBeamLoadRow_0))
		{
			Loads.Remove(quickBeamLoadRow_0);
			B1Uja8fHevj();
			KDAjauIPudJ();
		}
	}

	public void bMxjaSXoS3L(double double_4)
	{
		if (Spans == null || Spans.Count == 0)
		{
			return;
		}
		Loads.Clear();
		for (int i = 0; i < Spans.Count; i++)
		{
			Loads.Add(new QuickBeamLoadRow
			{
				SpanId = i + 1,
				Type = "q đều",
				Value = Math.Round(double_4, 1),
				Position = 0.0
			});
		}
		foreach (FrameElement2D frameElement in FrameElements)
		{
			frameElement.Q = Math.Round(double_4, 1);
		}
		KDAjauIPudJ();
	}

	public void xWVjaWZ21Dl()
	{
		if (Spans == null || Spans.Count == 0)
		{
			return;
		}
		double num = 0.0;
		if (SelectedWallType != null)
		{
			if (SelectedWallType.Contains("100 (6.0"))
			{
				num = 6.0;
			}
			else if (!SelectedWallType.Contains("200 (12.0"))
			{
				if (!SelectedWallType.Contains("100 cao"))
				{
					if (SelectedWallType.Contains("200 cao"))
					{
						num = 15.0;
					}
				}
				else
				{
					num = 8.0;
				}
			}
			else
			{
				num = 12.0;
			}
		}
		double num2 = SlabTributaryWidth * SlabLoadPerM2 + num;
		QuickUniformValue = Math.Round(num2, 1);
		bMxjaSXoS3L(num2);
	}

	private void B1Uja8fHevj()
	{
		if (Spans.Count == 0)
		{
			return;
		}
		FrameNodes.Clear();
		FrameElements.Clear();
		double num = 0.0;
		for (int i = 0; i <= Spans.Count; i++)
		{
			FrameSupportType frameSupportType_;
			if (i != 0)
			{
				if (i != Spans.Count)
				{
					string text = Spans[i].Support ?? "";
					frameSupportType_ = (text.Equals("Ngàm", StringComparison.OrdinalIgnoreCase) ? FrameSupportType.Fixed : ((!text.Equals("Lăn", StringComparison.OrdinalIgnoreCase)) ? FrameSupportType.Pin : FrameSupportType.RollerY));
				}
				else
				{
					string text2 = Spans[Spans.Count - 1].Support ?? "";
					frameSupportType_ = (text2.Equals("Ngàm", StringComparison.OrdinalIgnoreCase) ? FrameSupportType.Fixed : ((!text2.Equals("Console", StringComparison.OrdinalIgnoreCase) && !text2.Equals("Tự do", StringComparison.OrdinalIgnoreCase)) ? (text2.Equals("Lăn", StringComparison.OrdinalIgnoreCase) ? FrameSupportType.RollerY : FrameSupportType.Pin) : FrameSupportType.Free));
				}
			}
			else
			{
				string text3 = Spans[0].Support ?? "";
				frameSupportType_ = (text3.Equals("Ngàm", StringComparison.OrdinalIgnoreCase) ? FrameSupportType.Fixed : ((!text3.Equals("Console", StringComparison.OrdinalIgnoreCase) && !text3.Equals("Tự do", StringComparison.OrdinalIgnoreCase)) ? ((!text3.Equals("Lăn", StringComparison.OrdinalIgnoreCase)) ? FrameSupportType.Pin : FrameSupportType.RollerY) : FrameSupportType.Free));
			}
			FrameNodes.Add(new FrameNode(i + 1, num, 0.0, frameSupportType_));
			if (i < Spans.Count)
			{
				num += Spans[i].Length;
			}
		}
		int Vs8BghoLWra;
		for (Vs8BghoLWra = 0; Vs8BghoLWra < Spans.Count; Vs8BghoLWra++)
		{
			QuickBeamSpanItem quickBeamSpanItem = Spans[Vs8BghoLWra];
			FrameElement2D frameElement2D2 = new FrameElement2D(Vs8BghoLWra + 1, Vs8BghoLWra + 1, Vs8BghoLWra + 2, quickBeamSpanItem.Width / 1000.0, quickBeamSpanItem.Height / 1000.0, 30000000.0);
			QuickBeamLoadRow quickBeamLoadRow2 = Loads.FirstOrDefault((QuickBeamLoadRow l) => l.SpanId == Vs8BghoLWra + 1 && l.Type.Contains("q"));
			if (quickBeamLoadRow2 != null)
			{
				frameElement2D2.Q = quickBeamLoadRow2.Value;
			}
			QuickBeamLoadRow quickBeamLoadRow3 = Loads.FirstOrDefault((QuickBeamLoadRow l) => l.SpanId == Vs8BghoLWra + 1 && l.Type.Contains("P"));
			if (quickBeamLoadRow3 != null)
			{
				frameElement2D2.PointLoadP = quickBeamLoadRow3.Value;
				frameElement2D2.PointLoadPos = quickBeamLoadRow3.Position;
			}
			FrameElements.Add(frameElement2D2);
		}
	}

	public void gm7ja5vbwVn()
	{
		B1Uja8fHevj();
		KDAjauIPudJ();
	}

	public void KDAjauIPudJ()
	{
		double double_ = MaterialPropertyTables.GetConcrete(SelectedConcrete).Eb * 1000.0;
		if (FrameNodes.Count < 2 || FrameElements.Count < 1)
		{
			if (Spans == null || Spans.Count == 0)
			{
				return;
			}
			List<BeamSpan> list = new List<BeamSpan>();
			for (int i = 0; i < Spans.Count; i++)
			{
				QuickBeamSpanItem quickBeamSpanItem = Spans[i];
				quickBeamSpanItem.Id = i + 1;
				BeamSupportType support = BeamSupportType.Pin;
				if (!string.Equals(quickBeamSpanItem.Support, "Ngàm", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(quickBeamSpanItem.Support, "Lăn", StringComparison.OrdinalIgnoreCase))
					{
						support = BeamSupportType.Roller;
					}
					else if (string.Equals(quickBeamSpanItem.Support, "Console", StringComparison.OrdinalIgnoreCase) || string.Equals(quickBeamSpanItem.Support, "Tự do", StringComparison.OrdinalIgnoreCase))
					{
						support = BeamSupportType.Free;
					}
				}
				else
				{
					support = BeamSupportType.Fixed;
				}
				list.Add(new BeamSpan
				{
					Id = quickBeamSpanItem.Id,
					L = Math.Max(0.5, quickBeamSpanItem.Length),
					B = Math.Max(0.1, quickBeamSpanItem.Width / 1000.0),
					H = Math.Max(0.1, quickBeamSpanItem.Height / 1000.0),
					Support = support
				});
			}
			List<QuickBeamLoadItem> list2 = new List<QuickBeamLoadItem>();
			foreach (QuickBeamLoadRow load in Loads)
			{
				string type = ((!load.Type.Contains("P")) ? "q" : "P");
				list2.Add(new QuickBeamLoadItem
				{
					SpanId = load.SpanId,
					Type = type,
					Value = load.Value,
					Position = load.Position
				});
			}
			AnalysisResult = PnAjK6ZLO9F.q9VjkPWHyrQ(list, list2, IncludeSelfWeight, double_);
			FemTimeLog = $"Thời gian giải: {AnalysisResult.SolveTimeMs:F2} ms (Neq = {AnalysisResult.TotalDofs} DOFs)";
		}
		else
		{
			FrameResult = ouLjKrU61eX.ftxjAgbLp5X(FrameNodes.ToList(), FrameElements.ToList(), IncludeSelfWeight, double_);
			FemTimeLog = $"Thời gian giải: {FrameResult.SolveTimeMs:F2} ms (Neq = {FrameResult.TotalDofs} DOFs - Khung 2D)";
			ContinuousBeamResult continuousBeamResult = new ContinuousBeamResult
			{
				TotalDofs = FrameResult.TotalDofs,
				M_Max = FrameResult.M_Max,
				M_Min = FrameResult.M_Min,
				V_Max = FrameResult.V_Max,
				U_Max = FrameResult.U_Max,
				SolveTimeMs = FrameResult.SolveTimeMs
			};
			if (Spans.Count != FrameResult.MemberDiagrams.Count)
			{
				Spans.Clear();
				for (int j = 0; j < FrameResult.MemberDiagrams.Count; j++)
				{
					FrameMemberDiagram frameMemberDiagram = FrameResult.MemberDiagrams[j];
					Spans.Add(new QuickBeamSpanItem
					{
						Id = j + 1,
						Length = Math.Round(frameMemberDiagram.L, 2),
						Width = Math.Round(frameMemberDiagram.B * 1000.0),
						Height = Math.Round(frameMemberDiagram.H * 1000.0),
						Support = "Khớp"
					});
				}
			}
			for (int k = 0; k < FrameResult.MemberDiagrams.Count; k++)
			{
				FrameMemberDiagram frameMemberDiagram2 = FrameResult.MemberDiagrams[k];
				BeamSpanDiagram item = new BeamSpanDiagram
				{
					SpanIndex = k,
					L = frameMemberDiagram2.L,
					B = frameMemberDiagram2.B,
					H = frameMemberDiagram2.H,
					Xs = frameMemberDiagram2.Xs,
					Ms = frameMemberDiagram2.Ms,
					Vs = frameMemberDiagram2.Vs,
					Us = frameMemberDiagram2.Us_defl,
					M_Left = frameMemberDiagram2.M_Left,
					M_Right = frameMemberDiagram2.M_Right,
					M_MidMax = frameMemberDiagram2.M_MidMax,
					M_MidX = frameMemberDiagram2.M_MidX,
					V_Left = frameMemberDiagram2.V_Left,
					V_Right = frameMemberDiagram2.V_Right,
					V_MaxSpan = frameMemberDiagram2.V_MaxSpan,
					U_MaxSpan = frameMemberDiagram2.U_MaxSpan,
					U_MaxX = frameMemberDiagram2.U_MaxX,
					U_Longterm = frameMemberDiagram2.U_Longterm,
					U_Limit = frameMemberDiagram2.U_Limit,
					PointLoadVal = frameMemberDiagram2.PointLoadVal,
					PointLoadPos = frameMemberDiagram2.PointLoadPos
				};
				continuousBeamResult.SpanDiagrams.Add(item);
				continuousBeamResult.Spans.Add(new BeamSpan
				{
					Id = k + 1,
					L = frameMemberDiagram2.L,
					B = frameMemberDiagram2.B,
					H = frameMemberDiagram2.H,
					Support = BeamSupportType.Pin
				});
			}
			AnalysisResult = continuousBeamResult;
		}
		rQrjaqOVFcV();
		e8Qjaowrwlw();
		OnAnalysisUpdated?.Invoke();
	}

	private void vxbja1FvsyT()
	{
		try
		{
			RebarConfigWindow rebarConfigWindow2 = new RebarConfigWindow();
			Application current = Application.Current;
			object obj;
			if (current != null)
			{
				obj = current.Windows.OfType<Window>().FirstOrDefault((Window w) => w.IsActive);
				if (obj != null)
				{
					goto IL_0037;
				}
			}
			else
			{
				obj = null;
			}
			obj = Application.Current?.MainWindow;
			goto IL_0037;
			IL_0037:
			Window window = (Window)obj;
			if (window != null)
			{
				rebarConfigWindow2.Owner = window;
			}
			rebarConfigWindow2.ShowDialog();
			rQrjaqOVFcV();
			e8Qjaowrwlw();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Lỗi", "Không thể mở bảng cấu hình thép: " + ex.Message);
		}
	}

	private BeamRebarConfig PdCja7EgYcj()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path = Path.Combine(folderPath, "HtStructural", "Revit", "Config", "beam_rebar_layout_v1.xml");
			if (File.Exists(path))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(BeamRebarConfig));
				using FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
				return (BeamRebarConfig)xmlSerializer.Deserialize(stream);
			}
		}
		catch
		{
		}
		return null;
	}

	public static double ejNjaOQWISW(string string_6)
	{
		if (string.IsNullOrWhiteSpace(string_6))
		{
			return 0.0;
		}
		string text = string_6.Replace("d", "Φ").Replace("D", "Φ").Replace("Ф", "Φ")
			.Replace("Ø", "Φ");
		int num = text.IndexOf('(');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		double num2 = 0.0;
		string[] array = text.Split('+');
		for (int i = 0; i < array.Length; i++)
		{
			Match match = Regex.Match(array[i], "(\\d+)\\s*Φ\\s*(\\d+)");
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result) && int.TryParse(match.Groups[2].Value, out var result2))
			{
				double num3 = (double)result2 / 10.0;
				double num4 = Math.PI * num3 * num3 / 4.0;
				num2 += (double)result * num4;
			}
		}
		return num2;
	}

	public void rQrjaqOVFcV()
	{
		ScheduleColumns.Clear();
		if (AnalysisResult == null)
		{
			return;
		}
		BeamRebarConfig ejAkJLjSO6ud8Afp6Q9s_ = PdCja7EgYcj();
		for (int i = 0; i < AnalysisResult.SpanDiagrams.Count; i++)
		{
			BeamSpanDiagram beamSpanDiagram = AnalysisResult.SpanDiagrams[i];
			QuickBeamSpanItem quickBeamSpanItem = Spans[i];
			string spanTitle = $"Nhịp {i + 1}: L = {beamSpanDiagram.L:F1}m ({quickBeamSpanItem.Width}x{quickBeamSpanItem.Height}mm)";
			char value = (char)(65 + i);
			char value2 = (char)(65 + i + 1);
			string stirrupText = n2Ijagg2lMY(quickBeamSpanItem.Width, quickBeamSpanItem.Height, beamSpanDiagram.V_Left, "Start", ejAkJLjSO6ud8Afp6Q9s_);
			string stirrupText2 = n2Ijagg2lMY(quickBeamSpanItem.Width, quickBeamSpanItem.Height, beamSpanDiagram.V_MaxSpan, "Mid", ejAkJLjSO6ud8Afp6Q9s_);
			string stirrupText3 = n2Ijagg2lMY(quickBeamSpanItem.Width, quickBeamSpanItem.Height, beamSpanDiagram.V_Right, "End", ejAkJLjSO6ud8Afp6Q9s_);
			double m_Left = beamSpanDiagram.M_Left;
			BeamFlexureResult beamFlexureResult2 = qxbjaafXRmP(m_Left, quickBeamSpanItem.Width, quickBeamSpanItem.Height, SelectedConcrete, SelectedRebar);
			QuickBeamSpanResult quickBeamSpanResult = new QuickBeamSpanResult
			{
				SpanTitle = spanTitle,
				HeaderTitle = $"Gối {value}",
				MomentText = $"{m_Left:F1}",
				AsText = $"{beamFlexureResult2.AsRequired:F1}",
				AsRequired = beamFlexureResult2.AsRequired,
				AlphaM = beamFlexureResult2.AlphaM,
				AlphaR = beamFlexureResult2.AlphaR,
				Mu = beamFlexureResult2.Mu,
				BeamWidth = quickBeamSpanItem.Width,
				BeamHeight = quickBeamSpanItem.Height,
				TopRebar = WWcjaE2EBvO(beamFlexureResult2.AsRequired, bool_4: true, quickBeamSpanItem.Width, ejAkJLjSO6ud8Afp6Q9s_),
				BotRebar = "2Φ14 (neo)",
				StirrupText = stirrupText,
				IsSupport = true
			};
			quickBeamSpanResult.JIyjgphYOtm();
			quickBeamSpanResult.iqfjgtjIA9u();
			quickBeamSpanResult.OnRebarChanged = () =>
			{
				lqQjaJYxoxd();
				e8Qjaowrwlw();
			};
			ScheduleColumns.Add(quickBeamSpanResult);
			double m_MidMax = beamSpanDiagram.M_MidMax;
			BeamFlexureResult beamFlexureResult3 = qxbjaafXRmP(m_MidMax, quickBeamSpanItem.Width, quickBeamSpanItem.Height, SelectedConcrete, SelectedRebar);
			QuickBeamSpanResult quickBeamSpanResult2 = new QuickBeamSpanResult
			{
				SpanTitle = spanTitle,
				HeaderTitle = $"Bụng {i + 1}",
				MomentText = $"+{m_MidMax:F1}",
				AsText = $"{beamFlexureResult3.AsRequired:F1}",
				AsRequired = beamFlexureResult3.AsRequired,
				AlphaM = beamFlexureResult3.AlphaM,
				AlphaR = beamFlexureResult3.AlphaR,
				Mu = beamFlexureResult3.Mu,
				BeamWidth = quickBeamSpanItem.Width,
				BeamHeight = quickBeamSpanItem.Height,
				TopRebar = "2Φ12 (giá)",
				BotRebar = WWcjaE2EBvO(beamFlexureResult3.AsRequired, bool_4: false, quickBeamSpanItem.Width, ejAkJLjSO6ud8Afp6Q9s_),
				StirrupText = stirrupText2,
				IsSupport = false
			};
			quickBeamSpanResult2.JIyjgphYOtm();
			quickBeamSpanResult2.iqfjgtjIA9u();
			quickBeamSpanResult2.OnRebarChanged = () =>
			{
				lqQjaJYxoxd();
				e8Qjaowrwlw();
			};
			ScheduleColumns.Add(quickBeamSpanResult2);
			double m_Right = beamSpanDiagram.M_Right;
			BeamFlexureResult beamFlexureResult4 = qxbjaafXRmP(m_Right, quickBeamSpanItem.Width, quickBeamSpanItem.Height, SelectedConcrete, SelectedRebar);
			QuickBeamSpanResult quickBeamSpanResult3 = new QuickBeamSpanResult
			{
				SpanTitle = spanTitle,
				HeaderTitle = $"Gối {value2}",
				MomentText = $"{m_Right:F1}",
				AsText = $"{beamFlexureResult4.AsRequired:F1}",
				AsRequired = beamFlexureResult4.AsRequired,
				AlphaM = beamFlexureResult4.AlphaM,
				AlphaR = beamFlexureResult4.AlphaR,
				Mu = beamFlexureResult4.Mu,
				BeamWidth = quickBeamSpanItem.Width,
				BeamHeight = quickBeamSpanItem.Height,
				TopRebar = WWcjaE2EBvO(beamFlexureResult4.AsRequired, bool_4: true, quickBeamSpanItem.Width, ejAkJLjSO6ud8Afp6Q9s_),
				BotRebar = "2Φ14 (neo)",
				StirrupText = stirrupText3,
				IsSupport = true
			};
			quickBeamSpanResult3.JIyjgphYOtm();
			quickBeamSpanResult3.iqfjgtjIA9u();
			quickBeamSpanResult3.OnRebarChanged = () =>
			{
				lqQjaJYxoxd();
				e8Qjaowrwlw();
			};
			ScheduleColumns.Add(quickBeamSpanResult3);
		}
		lqQjaJYxoxd();
	}

	private string n2Ijagg2lMY(double double_4, double double_5, double double_6, string string_6, BeamRebarConfig beamRebarConfig_0 = null)
	{
		try
		{
			beamRebarConfig_0 = beamRebarConfig_0 ?? PdCja7EgYcj();
			RebarProperties b05F6bjIu0jYBC0XB7u3;
			BeamRebarConfig beamRebarConfig2;
			List<int> list;
			if (beamRebarConfig_0 != null)
			{
				int? num = null;
				if (!string.IsNullOrEmpty(SelectedStirrupDiameter) && SelectedStirrupDiameter.StartsWith("Φ") && int.TryParse(SelectedStirrupDiameter.Replace("Φ", "").Trim(), out var result))
				{
					num = result;
				}
				b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(SelectedRebar);
				beamRebarConfig2 = new BeamRebarConfig();
				if (!num.HasValue)
				{
					list = beamRebarConfig_0.AvailableStirrupRebars;
					if (list != null)
					{
						goto IL_0072;
					}
				}
				else
				{
					list = new List<int> { num.Value };
					if (list != null)
					{
						goto IL_0072;
					}
				}
				list = new List<int> { 6, 8, 10 };
				goto IL_0072;
			}
			goto end_IL_0001;
			IL_0072:
			beamRebarConfig2.AvailableStirrupRebars = list;
			beamRebarConfig2.StirrupSpacingSupport = beamRebarConfig_0.StirrupSpacingSupport;
			beamRebarConfig2.AvailableStirrupSupportSpacings = beamRebarConfig_0.AvailableStirrupSupportSpacings;
			beamRebarConfig2.AvailableStirrupSpacings = beamRebarConfig_0.AvailableStirrupSpacings;
			beamRebarConfig2.StirrupRules = beamRebarConfig_0.StirrupRules;
			beamRebarConfig2.StirrupRsw = ((!(beamRebarConfig_0.StirrupRsw <= 0.0)) ? beamRebarConfig_0.StirrupRsw : (b05F6bjIu0jYBC0XB7u3?.Rsw ?? 170.0));
			BeamRebarConfig beamRebarConfig_1 = beamRebarConfig2;
			BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(double_4, double_5, Math.Abs(double_6), beamRebarConfig_1, string_6);
			string value = ((ihEFFOBcapKuAA1X8AH.wIcBcKCwBUx <= 2) ? "Φ" : $"{ihEFFOBcapKuAA1X8AH.wIcBcKCwBUx}Φ");
			return $"{value}{ihEFFOBcapKuAA1X8AH.Diameter} a{ihEFFOBcapKuAA1X8AH.Spacing}";
			end_IL_0001:;
		}
		catch
		{
		}
		string text = ((string.IsNullOrEmpty(SelectedStirrupDiameter) || SelectedStirrupDiameter == "Tự động") ? "Φ8" : SelectedStirrupDiameter);
		if (string_6 == "Start" || string_6 == "End")
		{
			if (!(Math.Abs(double_6) <= 70.0))
			{
				return text + " a100";
			}
			return text + " a120";
		}
		return text + " a180";
	}

	private BeamFlexureResult qxbjaafXRmP(double double_4, double double_5, double double_6, ConcreteGrade concreteGrade_1, RebarGrade rebarGrade_1)
	{
		double num = Math.Abs(double_4);
		MaterialPropertyTables.yBfjIkkTI0I(rebarGrade_1);
		double alphaR = MaterialPropertyTables.uBYjIYi7kRQ(rebarGrade_1);
		if (num >= 0.1)
		{
			return BeamFlexureCalculator.Calculate(new BeamDesignInput
			{
				Width = double_5,
				Height = double_6,
				Cover = 35.0,
				ConcreteGrade = concreteGrade_1,
				LongitudinalRebarGrade = rebarGrade_1,
				MomentM = num
			});
		}
		return new BeamFlexureResult
		{
			Ho = Math.Max(50.0, double_6 - 35.0),
			AlphaM = 0.0,
			AlphaR = alphaR,
			Xi = 0.0,
			IsSingleReinforcement = true,
			AsRequired = 0.0,
			Mu = 0.0,
			IsPass = true
		};
	}

	private double dRhjaKmvsju(double double_4, double double_5, double double_6, ConcreteGrade concreteGrade_1, RebarGrade rebarGrade_1)
	{
		return qxbjaafXRmP(double_4, double_5, double_6, concreteGrade_1, rebarGrade_1).AsRequired;
	}

	private string WWcjaE2EBvO(double double_4, bool bool_4, double double_5 = 250.0, BeamRebarConfig beamRebarConfig_0 = null)
	{
		if (double_4 >= 0.5)
		{
			int? nullable_ = null;
			if (!string.IsNullOrEmpty(SelectedMainDiameter) && SelectedMainDiameter.StartsWith("Φ") && int.TryParse(SelectedMainDiameter.Replace("Φ", "").Trim(), out var result))
			{
				nullable_ = result;
			}
			try
			{
				beamRebarConfig_0 = beamRebarConfig_0 ?? PdCja7EgYcj();
				if (beamRebarConfig_0 != null)
				{
					string text = BeamRebarArranger.TKhjwy4WyQH(double_5, double_4, beamRebarConfig_0, nullable_);
					if (!string.IsNullOrEmpty(text) && text != "OverLimit")
					{
						string text2 = text.Replace("d", "Φ").Replace("+", " + ");
						if (ejNjaOQWISW(text2) >= double_4 - 0.05)
						{
							return text2;
						}
					}
				}
			}
			catch
			{
			}
			return oN0ja4fOfHD(double_4, double_5, nullable_);
		}
		if (!bool_4)
		{
			return "2Φ14 (neo)";
		}
		return "2Φ12 (giá)";
	}

	private string oN0ja4fOfHD(double double_4, double double_5, int? nullable_0)
	{
		int num;
		if (double_5 > 250.0)
		{
			num = ((double_5 > 350.0) ? 5 : 4);
		}
		else
		{
			num = 3;
		}
		int num2;
		if (double_5 > 250.0)
		{
			num2 = ((double_5 > 350.0) ? 4 : 3);
		}
		else
		{
			num2 = 2;
		}
		if (!nullable_0.HasValue)
		{
			List<int> list = new List<int> { 14, 16, 18, 20, 22, 25, 28, 32 };
			string text = null;
			double num3 = double.MaxValue;
			foreach (int item in list)
			{
				double num4 = Math.PI * Math.Pow((double)item / 10.0, 2.0) / 4.0;
				for (int i = 2; i <= num; i++)
				{
					double num5 = (double)i * num4;
					if (!(num5 < double_4 - 0.01))
					{
						double num6 = num5 - double_4;
						if (num6 < num3)
						{
							num3 = num6;
							text = $"{i}Φ{item}";
						}
						break;
					}
				}
			}
			if (text == null || num3 > 3.0)
			{
				foreach (int item2 in list)
				{
					double num7 = Math.PI * Math.Pow((double)item2 / 10.0, 2.0) / 4.0;
					foreach (int item3 in list)
					{
						if (Math.Abs(item2 - item3) > 4 || item3 > item2)
						{
							continue;
						}
						double num8 = Math.PI * Math.Pow((double)item3 / 10.0, 2.0) / 4.0;
						for (int j = 2; j <= num; j++)
						{
							for (int k = 1; k <= num2; k++)
							{
								double num9 = (double)j * num7 + (double)k * num8;
								if (!(num9 < double_4 - 0.01))
								{
									double num10 = num9 - double_4;
									if (!(num10 >= num3))
									{
										num3 = num10;
										text = $"{j}Φ{item2} + {k}Φ{item3}";
									}
									break;
								}
							}
						}
					}
				}
			}
			if (text == null)
			{
				int value = 25;
				double num11 = Math.PI * Math.Pow(2.5, 2.0) / 4.0;
				int num12 = Math.Max(2, (int)Math.Ceiling(double_4 / num11));
				int num13 = Math.Min(num, (int)Math.Ceiling((double)num12 / 2.0));
				int num14 = num12 - num13;
				if (num14 <= 0)
				{
					return $"{num13}Φ{value}";
				}
				return $"{num13}Φ{value} + {num14}Φ{value}";
			}
			return text;
		}
		int value2 = nullable_0.Value;
		double num15 = Math.PI * Math.Pow((double)value2 / 10.0, 2.0) / 4.0;
		int num16 = Math.Max(2, (int)Math.Ceiling((double_4 - 0.001) / num15));
		if (num16 > num)
		{
			int num17 = Math.Min(num, (int)Math.Ceiling((double)num16 / 2.0));
			int value3 = num16 - num17;
			return $"{num17}Φ{value2} + {value3}Φ{value2}";
		}
		return $"{num16}Φ{value2}";
	}

	private void e8Qjaowrwlw()
	{
		if (AnalysisResult == null || AnalysisResult.SpanDiagrams.Count == 0)
		{
			return;
		}
		ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(SelectedConcrete);
		RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(SelectedRebar);
		double num = b05F6bjIu0jYBC0XB7u3.XiR * (1.0 - 0.5 * b05F6bjIu0jYBC0XB7u3.XiR);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("==========================================================================================================");
		stringBuilder.AppendLine("                     THUYẾT MINH TÍNH TOÁN KẾT CẤU DẦM BÊ TÔNG CỐT THÉP 2D");
		stringBuilder.AppendLine("                             Tiêu chuẩn: TCVN 5574:2018 & TCVN 2737:2023");
		stringBuilder.AppendLine("==========================================================================================================");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("1. THÔNG TIN VẬT LIỆU & TIÊU CHUẨN TÍNH TOÁN:");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
		handler.AppendLiteral("   • Bê tông: ");
		handler.AppendFormatted(SelectedConcrete);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Cường độ chịu nén tính toán:  Rb  = ");
		handler.AppendFormatted(concrete.Rb, "F1");
		handler.AppendLiteral(" MPa");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Cường độ chịu kéo tính toán:  Rbt = ");
		handler.AppendFormatted(concrete.Rbt, "F2");
		handler.AppendLiteral(" MPa");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(56, 2, stringBuilder2);
		handler.AppendLiteral("     - Mô đun đàn hồi bê tông:       Eb  = ");
		handler.AppendFormatted(concrete.Eb, "F0");
		handler.AppendLiteral(" MPa (");
		handler.AppendFormatted(concrete.Eb * 1000.0, "N0");
		handler.AppendLiteral(" kN/m²)");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
		handler.AppendLiteral("     - Hệ số từ biến bê tông:        φ_b,cr = ");
		handler.AppendFormatted(concrete.PhiCreep, "F1");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
		handler.AppendLiteral("   • Cốt thép dọc: ");
		handler.AppendFormatted(SelectedRebar);
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Cường độ chịu kéo tính toán:  Rs  = ");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rs, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Cường độ chịu nén tính toán:  Rsc = ");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsc, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Cường độ cốt thép đai:        Rsw = ");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Rsw, "F0");
		handler.AppendLiteral(" MPa");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral("     - Mô đun đàn hồi cốt thép:      Es  = ");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.Es, "N0");
		handler.AppendLiteral(" MPa");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 2, stringBuilder2);
		handler.AppendLiteral("     - Chiều cao vùng nén giới hạn:  ξR  = ");
		handler.AppendFormatted(b05F6bjIu0jYBC0XB7u3.XiR, "F3");
		handler.AppendLiteral("  =>  αR = ");
		handler.AppendFormatted(num, "F3");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("   • Phương pháp giải kết cấu: Giải tích phần tử hữu hạn 2D (FEM Euler-Bernoulli 4 DOFs)");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
		handler.AppendLiteral("     - Thuật toán giải hệ phương trình: Skyline LDLᵀ Solver (");
		handler.AppendFormatted(FemTimeLog);
		handler.AppendLiteral(")");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("     - Tự trọng bản thân dầm (TLBT): ");
		handler.AppendFormatted((!IncludeSelfWeight) ? "Không xét" : "Có xét (hệ số vượt tải n = 1.1)");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("==========================================================================================================");
		stringBuilder.AppendLine("2. KẾT QUẢ PHÂN TÍCH NỘI LỰC & TÍNH TOÁN CỐT THÉP CHO TỪNG NHỊP:");
		stringBuilder.AppendLine("==========================================================================================================");
		for (int i = 0; i < AnalysisResult.SpanDiagrams.Count; i++)
		{
			BeamSpanDiagram beamSpanDiagram = AnalysisResult.SpanDiagrams[i];
			QuickBeamSpanItem quickBeamSpanItem = Spans[i];
			double width = quickBeamSpanItem.Width;
			double height = quickBeamSpanItem.Height;
			double num2 = 35.0;
			double num3 = height - num2;
			char value = (char)(65 + i);
			char value2 = (char)(65 + i + 1);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(64, 5, stringBuilder2);
			handler.AppendLiteral("▶ NHỊP ");
			handler.AppendFormatted(i + 1);
			handler.AppendLiteral(": Chiều dài L = ");
			handler.AppendFormatted(beamSpanDiagram.L, "F2");
			handler.AppendLiteral(" m | Tiết diện: b x h = ");
			handler.AppendFormatted(width, "F0");
			handler.AppendLiteral(" x ");
			handler.AppendFormatted(height, "F0");
			handler.AppendLiteral(" mm (h0 = ");
			handler.AppendFormatted(num3, "F0");
			handler.AppendLiteral(" mm)");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
			handler.AppendLiteral("   Gối trái: ");
			handler.AppendFormatted(value);
			handler.AppendLiteral(" (");
			handler.AppendFormatted(quickBeamSpanItem.Support);
			handler.AppendLiteral(")  <-------------------->  Gối phải: ");
			handler.AppendFormatted(value2);
			stringBuilder17.AppendLine(ref handler);
			stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------");
			double num4 = Math.Abs(beamSpanDiagram.M_Left);
			double num5 = num4 * 1000000.0 / (concrete.Rb * width * num3 * num3);
			double num6 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num5)));
			double num7 = ((!(num4 >= 0.1)) ? 0.0 : (num4 * 1000000.0 / (b05F6bjIu0jYBC0XB7u3.Rs * num6 * num3) / 100.0));
			string text = ((ScheduleColumns.Count <= i * 3) ? "2Φ14" : ScheduleColumns[i * 3].TopRebar);
			double num8 = ejNjaOQWISW(text);
			double num9 = ((!(width <= 0.0) && !(num3 <= 0.0)) ? (num8 * 100.0 / (width * num3) * 100.0) : 0.0);
			bool flag = !(num7 >= 0.1) || num8 >= num7 - 0.05;
			bool flag2 = num5 <= num;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("  A. TÍNH TOÁN CỐT THÉP GỐI TRÁI (");
			handler.AppendFormatted(value);
			handler.AppendLiteral(") - MÔ MEN ÂM (LỚP TRÊN):");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
			handler.AppendLiteral("     • Mô men uốn gối trái:       M_gối = -");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral(" kNm");
			stringBuilder19.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder20 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("     • Hệ số mô men tương đối:    αm = M / (Rb * b * h0²) = (");
			handler.AppendFormatted(num4, "F2");
			handler.AppendLiteral("×10⁶) / (");
			handler.AppendFormatted(concrete.Rb, "F1");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(width, "F0");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(num3, "F0");
			handler.AppendLiteral("²)");
			stringBuilder20.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder21 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("                                  αm = ");
			handler.AppendFormatted(num5, "F3");
			handler.AppendLiteral("  ");
			handler.AppendFormatted(flag2 ? ("<= αR = " + num.ToString("F3") + " (Thỏa điều kiện dẻo)") : "> αR (Cần tăng tiết diện hoặc đặt thép kép)");
			stringBuilder21.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder22 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
			handler.AppendLiteral("     • Hệ số cánh tay đòn nội lực: ζ = 0.5*(1 + √(1 - 2αm)) = ");
			handler.AppendFormatted(num6, "F3");
			stringBuilder22.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder23 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
			handler.AppendLiteral("     • Diện tích cốt thép yêu cầu: As,yc = M / (Rs * ζ * h0) = ");
			handler.AppendFormatted(num7, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder23.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder24 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
			handler.AppendLiteral("     => CHỌN BỐ TRÍ THÉP GỐI TRÁI: ");
			handler.AppendFormatted(text);
			handler.AppendLiteral(" (Thực tế: ");
			handler.AppendFormatted(num8, "F2");
			handler.AppendLiteral(" cm²)");
			stringBuilder24.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder25 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
			handler.AppendLiteral("     • So sánh kiểm toán diện tích: As,chọn = ");
			handler.AppendFormatted(num8, "F2");
			handler.AppendLiteral(" cm² vs As,yc = ");
			handler.AppendFormatted(num7, "F2");
			handler.AppendLiteral(" cm²  =>  ");
			handler.AppendFormatted(flag ? "✔ ĐẠT" : $"⚠ THIẾU {num7 - num8:F2} cm² (-{(num7 - num8) / num7 * 100.0:F1}%)");
			stringBuilder25.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder26 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
			handler.AppendLiteral("     • Hàm lượng cốt thép:       μ = ");
			handler.AppendFormatted(num9, "F2");
			handler.AppendLiteral("% (μ_min = 0.1% ≤ μ ≤ μ_max = 2.5%)  =>  ");
			string value3;
			if (num9 <= 2.5)
			{
				value3 = ((!(num9 >= 0.1) && !(num7 <= 0.1)) ? "⚠ Dưới hàm lượng tối thiểu!" : "✔ ĐẠT");
			}
			else
			{
				value3 = "⚠ CẢNH BÁO: Vượt hàm lượng kinh tế 2.5%!";
			}
			handler.AppendFormatted(value3);
			stringBuilder26.AppendLine(ref handler);
			stringBuilder.AppendLine();
			double num10 = Math.Abs(beamSpanDiagram.M_MidMax);
			double num11 = num10 * 1000000.0 / (concrete.Rb * width * num3 * num3);
			double num12 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num11)));
			double num13 = ((!(num10 < 0.1)) ? (num10 * 1000000.0 / (b05F6bjIu0jYBC0XB7u3.Rs * num12 * num3) / 100.0) : 0.0);
			string text2 = ((ScheduleColumns.Count <= i * 3 + 1) ? "2Φ16" : ScheduleColumns[i * 3 + 1].BotRebar);
			double num14 = ejNjaOQWISW(text2);
			double num15 = ((!(width <= 0.0) && !(num3 <= 0.0)) ? (num14 * 100.0 / (width * num3) * 100.0) : 0.0);
			bool flag3 = !(num13 >= 0.1) || num14 >= num13 - 0.05;
			bool flag4 = num11 <= num;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder27 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(61, 1, stringBuilder2);
			handler.AppendLiteral("  B. TÍNH TOÁN CỐT THÉP BỤNG NHỊP ");
			handler.AppendFormatted(i + 1);
			handler.AppendLiteral(" - MÔ MEN DƯƠNG (LỚP DƯỚI):");
			stringBuilder27.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder28 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(61, 2, stringBuilder2);
			handler.AppendLiteral("     • Mô men lớn nhất giữa nhịp: M_bụng = +");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral(" kNm (tại x = ");
			handler.AppendFormatted(beamSpanDiagram.M_MidX, "F2");
			handler.AppendLiteral(" m)");
			stringBuilder28.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder29 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("     • Hệ số mô men tương đối:    αm = M / (Rb * b * h0²) = (");
			handler.AppendFormatted(num10, "F2");
			handler.AppendLiteral("×10⁶) / (");
			handler.AppendFormatted(concrete.Rb, "F1");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(width, "F0");
			handler.AppendLiteral(" × ");
			handler.AppendFormatted(num3, "F0");
			handler.AppendLiteral("²)");
			stringBuilder29.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder30 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("                                  αm = ");
			handler.AppendFormatted(num11, "F3");
			handler.AppendLiteral("  ");
			handler.AppendFormatted((!flag4) ? "> αR" : ("<= αR = " + num.ToString("F3") + " (Đạt)"));
			stringBuilder30.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder31 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
			handler.AppendLiteral("     • Hệ số cánh tay đòn nội lực: ζ = 0.5*(1 + √(1 - 2αm)) = ");
			handler.AppendFormatted(num12, "F3");
			stringBuilder31.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder32 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(67, 1, stringBuilder2);
			handler.AppendLiteral("     • Diện tích cốt thép yêu cầu: As,yc = M / (Rs * ζ * h0) = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder32.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder33 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 2, stringBuilder2);
			handler.AppendLiteral("     => CHỌN BỐ TRÍ THÉP BỤNG NHỊP: ");
			handler.AppendFormatted(text2);
			handler.AppendLiteral(" (Thực tế: ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" cm²)");
			stringBuilder33.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder34 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
			handler.AppendLiteral("     • So sánh kiểm toán diện tích: As,chọn = ");
			handler.AppendFormatted(num14, "F2");
			handler.AppendLiteral(" cm² vs As,yc = ");
			handler.AppendFormatted(num13, "F2");
			handler.AppendLiteral(" cm²  =>  ");
			handler.AppendFormatted(flag3 ? "✔ ĐẠT" : $"⚠ THIẾU {num13 - num14:F2} cm² (-{(num13 - num14) / num13 * 100.0:F1}%)");
			stringBuilder34.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder35 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
			handler.AppendLiteral("     • Hàm lượng cốt thép:       μ = ");
			handler.AppendFormatted(num15, "F2");
			handler.AppendLiteral("% (μ_min = 0.1% ≤ μ ≤ μ_max = 2.5%)  =>  ");
			string value4;
			if (num15 <= 2.5)
			{
				value4 = ((!(num15 >= 0.1) && !(num13 <= 0.1)) ? "⚠ Dưới hàm lượng tối thiểu!" : "✔ ĐẠT");
			}
			else
			{
				value4 = "⚠ CẢNH BÁO: Vượt hàm lượng kinh tế 2.5%!";
			}
			handler.AppendFormatted(value4);
			stringBuilder35.AppendLine(ref handler);
			stringBuilder.AppendLine();
			double num16 = Math.Abs(beamSpanDiagram.M_Right);
			double num17 = num16 * 1000000.0 / (concrete.Rb * width * num3 * num3);
			double num18 = 0.5 * (1.0 + Math.Sqrt(Math.Max(0.0, 1.0 - 2.0 * num17)));
			double num19 = ((num16 >= 0.1) ? (num16 * 1000000.0 / (b05F6bjIu0jYBC0XB7u3.Rs * num18 * num3) / 100.0) : 0.0);
			string text3 = ((ScheduleColumns.Count <= i * 3 + 2) ? "2Φ14" : ScheduleColumns[i * 3 + 2].TopRebar);
			double num20 = ejNjaOQWISW(text3);
			double num21 = ((!(width <= 0.0) && !(num3 <= 0.0)) ? (num20 * 100.0 / (width * num3) * 100.0) : 0.0);
			bool flag5 = !(num19 >= 0.1) || num20 >= num19 - 0.05;
			bool flag6 = num17 <= num;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder36 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("  C. TÍNH TOÁN CỐT THÉP GỐI PHẢI (");
			handler.AppendFormatted(value2);
			handler.AppendLiteral(") - MÔ MEN ÂM (LỚP TRÊN):");
			stringBuilder36.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder37 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
			handler.AppendLiteral("     • Mô men uốn gối phải:       M_gối = -");
			handler.AppendFormatted(num16, "F2");
			handler.AppendLiteral(" kNm");
			stringBuilder37.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder38 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(41, 2, stringBuilder2);
			handler.AppendLiteral("     • Hệ số mô men tương đối:    αm = ");
			handler.AppendFormatted(num17, "F3");
			handler.AppendLiteral("  ");
			handler.AppendFormatted((!flag6) ? "> αR" : "<= αR (Đạt)");
			stringBuilder38.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder39 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
			handler.AppendLiteral("     • Diện tích cốt thép yêu cầu: As,yc = ");
			handler.AppendFormatted(num19, "F2");
			handler.AppendLiteral(" cm²");
			stringBuilder39.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder40 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
			handler.AppendLiteral("     => CHỌN BỐ TRÍ THÉP GỐI PHẢI: ");
			handler.AppendFormatted(text3);
			handler.AppendLiteral(" (Thực tế: ");
			handler.AppendFormatted(num20, "F2");
			handler.AppendLiteral(" cm²)");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder41 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 3, stringBuilder2);
			handler.AppendLiteral("     • So sánh kiểm toán diện tích: As,chọn = ");
			handler.AppendFormatted(num20, "F2");
			handler.AppendLiteral(" cm² vs As,yc = ");
			handler.AppendFormatted(num19, "F2");
			handler.AppendLiteral(" cm²  =>  ");
			handler.AppendFormatted(flag5 ? "✔ ĐẠT" : $"⚠ THIẾU {num19 - num20:F2} cm² (-{(num19 - num20) / num19 * 100.0:F1}%)");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder42 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 2, stringBuilder2);
			handler.AppendLiteral("     • Hàm lượng cốt thép:       μ = ");
			handler.AppendFormatted(num21, "F2");
			handler.AppendLiteral("% (μ_min = 0.1% ≤ μ ≤ μ_max = 2.5%)  =>  ");
			string value5;
			if (num21 <= 2.5)
			{
				value5 = ((!(num21 >= 0.1) && !(num19 <= 0.1)) ? "⚠ Dưới hàm lượng tối thiểu!" : "✔ ĐẠT");
			}
			else
			{
				value5 = "⚠ CẢNH BÁO: Vượt hàm lượng kinh tế 2.5%!";
			}
			handler.AppendFormatted(value5);
			stringBuilder42.AppendLine(ref handler);
			stringBuilder.AppendLine();
			double v_MaxSpan = beamSpanDiagram.V_MaxSpan;
			double num22 = 0.5 * concrete.Rbt * width * num3 * 0.001;
			string value6 = ((ScheduleColumns.Count <= i * 3) ? "Φ8 a100" : ScheduleColumns[i * 3].StirrupText);
			string value7 = ((ScheduleColumns.Count <= i * 3 + 1) ? "Φ8 a180" : ScheduleColumns[i * 3 + 1].StirrupText);
			string value8 = ((ScheduleColumns.Count <= i * 3 + 2) ? "Φ8 a100" : ScheduleColumns[i * 3 + 2].StirrupText);
			stringBuilder.AppendLine("  D. TÍNH TOÁN CỐT ĐAI CHỊU CẮT (Mục 8.1.5 - TCVN 5574:2018):");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder43 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
			handler.AppendLiteral("     • Lực cắt tính toán lớn nhất: V_max = ");
			handler.AppendFormatted(v_MaxSpan, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder43.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder44 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
			handler.AppendLiteral("     • Khả năng chịu cắt của dải bê tông nghiêng: Vb1 = 0.5 * Rbt * b * h0 = ");
			handler.AppendFormatted(num22, "F2");
			handler.AppendLiteral(" kN");
			stringBuilder44.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder45 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
			handler.AppendLiteral("       ");
			handler.AppendFormatted((v_MaxSpan > num22) ? "V_max > Vb1: Bê tông không đủ chịu cắt, cần cốt đai tính toán." : "V_max <= Vb1: Bê tông đủ khả năng chịu cắt, bố trí cốt đai theo cấu tạo.");
			stringBuilder45.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(71, 5, stringBuilder2);
			handler.AppendLiteral("     • Quy cách đai bố trí: Gối trái (");
			handler.AppendFormatted(value);
			handler.AppendLiteral("): ");
			handler.AppendFormatted(value6);
			handler.AppendLiteral(" | Bụng nhịp: ");
			handler.AppendFormatted(value7);
			handler.AppendLiteral(" | Gối phải (");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("): ");
			handler.AppendFormatted(value8);
			stringBuilder46.AppendLine(ref handler);
			stringBuilder.AppendLine();
			double value9 = Math.Abs(beamSpanDiagram.U_MaxSpan);
			double num23 = Math.Abs(beamSpanDiagram.U_Longterm);
			double u_Limit = beamSpanDiagram.U_Limit;
			bool flag7 = num23 <= u_Limit;
			stringBuilder.AppendLine("  E. KIỂM TRA ĐỘ VÕNG DÀI HẠN (Mục 8.2.3 - TCVN 5574:2018):");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder47 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 2, stringBuilder2);
			handler.AppendLiteral("     • Độ võng đàn hồi tức thời (FEM Elastic): f_elastic = ");
			handler.AppendFormatted(value9, "F2");
			handler.AppendLiteral(" mm (tại x = ");
			handler.AppendFormatted(beamSpanDiagram.U_MaxX, "F2");
			handler.AppendLiteral(" m)");
			stringBuilder47.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder48 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
			handler.AppendLiteral("     • Độ võng toàn phần dài hạn (xét nứt & từ biến): f_longterm = ");
			handler.AppendFormatted(num23, "F2");
			handler.AppendLiteral(" mm");
			stringBuilder48.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder49 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(73, 1, stringBuilder2);
			handler.AppendLiteral("     • Giới hạn độ võng cho phép:                     [f] = L / 400 = ");
			handler.AppendFormatted(u_Limit, "F2");
			handler.AppendLiteral(" mm");
			stringBuilder49.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder50 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("     => KẾT LUẬN ĐỘ VÕNG: ");
			handler.AppendFormatted(flag7 ? "ĐẠT (f_longterm <= [f])" : "KHÔNG ĐẠT (f_longterm > [f] - Cần tăng chiều cao h hoặc tăng thép)");
			stringBuilder50.AppendLine(ref handler);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("==========================================================================================================");
		stringBuilder.AppendLine("3. TỔNG HỢP KIỂM TOÁN CỐT THÉP & ĐÁNH GIÁ AN TOÀN (TCVN 5574:2018):");
		stringBuilder.AppendLine("==========================================================================================================");
		stringBuilder.AppendLine(string.Format("{0,-10} | {1,-10} | {2,-10} | {3,-11} | {4,-18} | {5,-10} | {6,-8} | {7}", "Vị trí", "Nhịp", "M (kNm)", "As,yc (cm²)", "Thép chọn", "As,chọn", "μ (%)", "Đánh giá an toàn"));
		stringBuilder.AppendLine("----------------------------------------------------------------------------------------------------------");
		int num24 = 0;
		foreach (QuickBeamSpanResult scheduleColumn in ScheduleColumns)
		{
			string text4 = (scheduleColumn.IsSupport ? scheduleColumn.TopRebar : scheduleColumn.BotRebar);
			double value10 = (scheduleColumn.IsSupport ? scheduleColumn.AsTopChosen : scheduleColumn.AsBotChosen);
			double value11 = (scheduleColumn.IsSupport ? scheduleColumn.MuTop : scheduleColumn.MuBot);
			string text5;
			if (!scheduleColumn.HasAnyWarning)
			{
				text5 = "✔ ĐẠT AN TOÀN";
			}
			else
			{
				num24++;
				List<string> list = new List<string>();
				if (scheduleColumn.IsTopInsufficient || scheduleColumn.IsBotInsufficient)
				{
					list.Add("Thiếu As");
				}
				if (scheduleColumn.IsOverAlphaR)
				{
					list.Add("Vượt αR");
				}
				if (scheduleColumn.IsTopOverMuMax || scheduleColumn.IsBotOverMuMax)
				{
					list.Add("Vượt μmax");
				}
				text5 = "⚠ CẢNH BÁO (" + string.Join(", ", list) + ")";
			}
			stringBuilder.AppendLine($"{scheduleColumn.HeaderTitle,-10} | {scheduleColumn.SpanTitle.Split(':')[0],-10} | {scheduleColumn.MomentText,-10} | {scheduleColumn.AsText,-11} | {text4,-18} | {$"{value10:F2}",-10} | {$"{value11:F2}%",-8} | {text5}");
		}
		stringBuilder.AppendLine("==========================================================================================================");
		if (num24 != 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder51 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(125, 1, stringBuilder2);
			handler.AppendLiteral("▶ KẾT LUẬN CHUNG: ⚠ PHÁT HIỆN ");
			handler.AppendFormatted(num24);
			handler.AppendLiteral(" VỊ TRÍ CẦN ĐIỀU CHỈNH: Kỹ sư cần tăng tiết diện dầm bxh hoặc tăng số lượng thép theo cảnh báo!");
			stringBuilder51.AppendLine(ref handler);
		}
		else
		{
			stringBuilder.AppendLine("▶ KẾT LUẬN CHUNG: TOÀN BỘ CÁC VỊ TRÍ ĐỀU ĐẠT YÊU CẦU CHỊU UỐN VÀ HÀM LƯỢNG CỐT THÉP THEO TCVN 5574:2018.");
		}
		stringBuilder.AppendLine("==========================================================================================================");
		CalculationReport = stringBuilder.ToString();
	}

	private void YajjakT9Hxx()
	{
		if (DHMjKQYxDnD == null || OEvjKwLZe4J == null)
		{
			TaskDialog.Show("Thông báo", "Tính năng Pick Dầm Revit: Vui lòng mở công cụ trong môi trường Revit để chọn dầm trực tiếp.");
			return;
		}
		OEvjKwLZe4J.Kmaj4pC5CUP((UIApplication uiapplication_0) =>
		{
			HideAction?.Invoke();
			SelectionPromptBanner.Show("TÍNH NHANH DẦM 2D", "Quét chọn một hoặc nhiều dầm liên tục trên mặt bằng...", "Nhấn ESC hoặc Finish để hoàn tất");
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				if (activeUIDocument == null)
				{
					return;
				}
				Document document = activeUIDocument.Document;
				zi5n03Bg9f8pgibryAFS selectionFilter = new zi5n03Bg9f8pgibryAFS();
				IList<Reference> list;
				try
				{
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, "Quét chọn các dầm liên tục cần tính");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return;
				}
				if (list == null || list.Count == 0)
				{
					return;
				}
				List<P0crJPBqtAc7IRGy4BVk> list2 = new List<P0crJPBqtAc7IRGy4BVk>();
				foreach (Reference item in list)
				{
					if (document.GetElement(item) is FamilyInstance { Location: LocationCurve location } familyInstance && location.Curve != null)
					{
						double value = UnitUtils.ConvertFromInternalUnits(location.Curve.Length, UnitTypeId.Meters);
						double num = 250.0;
						double num2 = 500.0;
						Parameter parameter = familyInstance.Symbol.LookupParameter("b") ?? ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
						Parameter parameter2 = familyInstance.Symbol.LookupParameter("h") ?? ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
						if (parameter != null && parameter.HasValue)
						{
							num = Math.Round(UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters), 0);
						}
						if (parameter2 != null && parameter2.HasValue)
						{
							num2 = Math.Round(UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters), 0);
						}
						list2.Add(new P0crJPBqtAc7IRGy4BVk
						{
							Instance = familyInstance,
							P0 = location.Curve.GetEndPoint(0),
							P1 = location.Curve.GetEndPoint(1),
							LengthM = Math.Round(value, 2),
							WidthMm = ((num <= 50.0) ? 250.0 : num),
							HeightMm = ((num2 <= 50.0) ? 500.0 : num2)
						});
					}
				}
				if (list2.Count == 0)
				{
					return;
				}
				List<P0crJPBqtAc7IRGy4BVk> list_ = h5qjaAC9LLY(list2);
				List<QuickBeamSpanItem> kkYBgQmO68C = k5VjaFNbWeB(document, list_);
				if (kkYBgQmO68C == null || kkYBgQmO68C.Count == 0)
				{
					return;
				}
				Application current2 = Application.Current;
				object obj;
				if (current2 == null)
				{
					obj = null;
				}
				else
				{
					obj = ((DispatcherObject)current2).Dispatcher;
					if (obj != null)
					{
						goto IL_00a3;
					}
				}
				obj = Dispatcher.CurrentDispatcher;
				goto IL_00a3;
				IL_00a3:
				((Dispatcher)obj).Invoke((Action)(() =>
				{
					Spans.Clear();
					foreach (QuickBeamSpanItem item2 in kkYBgQmO68C)
					{
						Spans.Add(item2);
					}
					if (Loads.Count == kkYBgQmO68C.Count)
					{
						for (int i = 0; i < Loads.Count; i++)
						{
							Loads[i].SpanId = i + 1;
						}
					}
					else
					{
						Loads.Clear();
						for (int j = 0; j < kkYBgQmO68C.Count; j++)
						{
							Loads.Add(new QuickBeamLoadRow
							{
								SpanId = j + 1,
								Type = "q đều",
								Value = 15.0,
								Position = 0.0
							});
						}
					}
					KDAjauIPudJ();
				}));
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex3)
			{
				TaskDialog.Show("Thông báo", "Lỗi khi nhận diện dầm và gối: " + ex3.Message);
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
				ShowAction?.Invoke();
			}
		});
		DHMjKQYxDnD.Raise();
	}

	private List<P0crJPBqtAc7IRGy4BVk> h5qjaAC9LLY(List<P0crJPBqtAc7IRGy4BVk> list_7)
	{
		if (list_7 == null || list_7.Count == 0)
		{
			return list_7;
		}
		P0crJPBqtAc7IRGy4BVk p0crJPBqtAc7IRGy4BVk = list_7.OrderByDescending((P0crJPBqtAc7IRGy4BVk b) => b.LengthM).First();
		XYZ xYZ = p0crJPBqtAc7IRGy4BVk.P1 - p0crJPBqtAc7IRGy4BVk.P0;
		XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
		if (!(xYZ2.GetLength() >= 0.0001))
		{
			xYZ2 = xYZ;
		}
		XYZ xYZ3 = xYZ2.Normalize();
		if (!(xYZ3.X >= -0.0001) || (Math.Abs(xYZ3.X) <= 0.0001 && xYZ3.Y < -0.0001))
		{
			xYZ3 = -xYZ3;
		}
		foreach (P0crJPBqtAc7IRGy4BVk item in list_7)
		{
			double num = item.P0.X * xYZ3.X + item.P0.Y * xYZ3.Y;
			double num2 = item.P1.X * xYZ3.X + item.P1.Y * xYZ3.Y;
			if (!(num <= num2))
			{
				XYZ p = item.P0;
				item.P0 = item.P1;
				item.P1 = p;
				double num3 = num;
				num = num2;
				num2 = num3;
			}
			item.TStart = num;
			item.TEnd = num2;
		}
		return list_7.OrderBy((P0crJPBqtAc7IRGy4BVk b) => b.TStart).ToList();
	}

	private List<QuickBeamSpanItem> k5VjaFNbWeB(Document document_0, List<P0crJPBqtAc7IRGy4BVk> list_7)
	{
		List<QuickBeamSpanItem> list = new List<QuickBeamSpanItem>();
		if (list_7 == null || list_7.Count == 0)
		{
			return list;
		}
		try
		{
			P0crJPBqtAc7IRGy4BVk p0crJPBqtAc7IRGy4BVk = list_7.OrderByDescending((P0crJPBqtAc7IRGy4BVk b) => b.LengthM).First();
			XYZ xYZ = p0crJPBqtAc7IRGy4BVk.P1 - p0crJPBqtAc7IRGy4BVk.P0;
			XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
			if (!(xYZ2.GetLength() >= 0.0001))
			{
				xYZ2 = xYZ;
			}
			XYZ xYZ3 = xYZ2.Normalize();
			if (!(xYZ3.X >= -0.0001) || (Math.Abs(xYZ3.X) <= 0.0001 && xYZ3.Y < -0.0001))
			{
				xYZ3 = -xYZ3;
			}
			double H6iBg0cBJaq = list_7.Min((P0crJPBqtAc7IRGy4BVk b) => b.TStart);
			double num = Math.Round(UnitUtils.ConvertFromInternalUnits(list_7.Max((P0crJPBqtAc7IRGy4BVk b) => b.TEnd) - H6iBg0cBJaq, UnitTypeId.Meters), 2);
			if (!(num >= 0.2))
			{
				num = 0.2;
			}
			double num2 = list_7.Average((P0crJPBqtAc7IRGy4BVk b) => (b.P0.Z + b.P1.Z) * 0.5);
			P0crJPBqtAc7IRGy4BVk p0crJPBqtAc7IRGy4BVk2 = list_7.OrderBy((P0crJPBqtAc7IRGy4BVk b) => b.TStart).First();
			XYZ xYZ4 = p0crJPBqtAc7IRGy4BVk2.P0 - (p0crJPBqtAc7IRGy4BVk2.TStart - H6iBg0cBJaq) * xYZ3;
			xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, num2);
			double x = list_7.Min((P0crJPBqtAc7IRGy4BVk b) => Math.Min(b.P0.X, b.P1.X)) - 4.0;
			double x2 = list_7.Max((P0crJPBqtAc7IRGy4BVk b) => Math.Max(b.P0.X, b.P1.X)) + 4.0;
			double y = list_7.Min((P0crJPBqtAc7IRGy4BVk b) => Math.Min(b.P0.Y, b.P1.Y)) - 4.0;
			double y2 = list_7.Max((P0crJPBqtAc7IRGy4BVk b) => Math.Max(b.P0.Y, b.P1.Y)) + 4.0;
			double z = num2 - 14.0;
			double z2 = num2 + 6.0;
			BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(new XYZ(x, y, z), new XYZ(x2, y2, z2)));
			List<Jqpub3BgiSpQdnFHBJSM> list2 = new List<Jqpub3BgiSpQdnFHBJSM>();
			LogicalOrFilter filter2 = new LogicalOrFilter(new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns), new ElementCategoryFilter(BuiltInCategory.OST_Columns));
			foreach (Element item in new FilteredElementCollector(document_0).WherePasses(filter).WherePasses(filter2).WhereElementIsNotElementType()
				.ToElements())
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null && (boundingBoxXYZ.Min.Z > num2 + 2.5 || boundingBoxXYZ.Max.Z < num2 - 2.5))
				{
					continue;
				}
				XYZ xYZ5 = null;
				if (boundingBoxXYZ == null)
				{
					if (item.Location is LocationPoint locationPoint)
					{
						xYZ5 = locationPoint.Point;
					}
				}
				else
				{
					xYZ5 = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5, num2);
				}
				if (xYZ5 != null)
				{
					double num3 = xYZ5.X - xYZ4.X;
					double num4 = xYZ5.Y - xYZ4.Y;
					double value = num3 * xYZ3.X + num4 * xYZ3.Y;
					double value2 = Math.Abs(num3 * xYZ3.Y - num4 * xYZ3.X);
					double num5 = UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Meters);
					if (UnitUtils.ConvertFromInternalUnits(value2, UnitTypeId.Meters) <= 0.8 && num5 >= -0.6 && num5 <= num + 0.6)
					{
						list2.Add(new Jqpub3BgiSpQdnFHBJSM
						{
							T = Math.Round(num5, 2),
							Type = "Cột",
							Priority = 1
						});
					}
				}
			}
			foreach (Wall item2 in (from Wall w in new FilteredElementCollector(document_0).OfClass(typeof(Wall)).OfCategory(BuiltInCategory.OST_Walls).WherePasses(filter)
				where w.StructuralUsage != StructuralWallUsage.NonBearing
				select w).ToList())
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2).get_BoundingBox((View)null);
				if ((boundingBoxXYZ2 != null && (boundingBoxXYZ2.Min.Z > num2 + 2.5 || boundingBoxXYZ2.Max.Z < num2 - 2.5)) || !(item2.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
				{
					continue;
				}
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
				if (pDjjaYDGEPT(xYZ4, xYZ3, endPoint, endPoint2, out var double_, out var double_2) && double_2 >= -0.1 && double_2 <= 1.1)
				{
					double num6 = UnitUtils.ConvertFromInternalUnits(double_, UnitTypeId.Meters);
					if (num6 >= -0.6 && num6 <= num + 0.6)
					{
						list2.Add(new Jqpub3BgiSpQdnFHBJSM
						{
							T = Math.Round(num6, 2),
							Type = "Vách",
							Priority = 2
						});
					}
				}
			}
			foreach (FamilyInstance item3 in (from FamilyInstance b in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter)
				where !list_7.Any((P0crJPBqtAc7IRGy4BVk sb) => sb.Instance.Id.bqynAg4Pog4() == b.Id.bqynAg4Pog4())
				select b).ToList())
			{
				BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item3).get_BoundingBox((View)null);
				if ((boundingBoxXYZ3 != null && (boundingBoxXYZ3.Min.Z > num2 + 2.5 || boundingBoxXYZ3.Max.Z < num2 - 2.5)) || !(item3.Location is LocationCurve locationCurve2) || !(locationCurve2.Curve != null))
				{
					continue;
				}
				XYZ endPoint3 = locationCurve2.Curve.GetEndPoint(0);
				XYZ endPoint4 = locationCurve2.Curve.GetEndPoint(1);
				if (pDjjaYDGEPT(xYZ4, xYZ3, endPoint3, endPoint4, out var double_3, out var double_4) && double_4 >= -0.05 && double_4 <= 1.05)
				{
					double num7 = UnitUtils.ConvertFromInternalUnits(double_3, UnitTypeId.Meters);
					if (num7 >= -0.4 && num7 <= num + 0.4)
					{
						list2.Add(new Jqpub3BgiSpQdnFHBJSM
						{
							T = Math.Round(num7, 2),
							Type = "Dầm",
							Priority = 3
						});
					}
				}
			}
			if (list_7.Count > 1)
			{
				foreach (P0crJPBqtAc7IRGy4BVk item4 in list_7)
				{
					double t = Math.Round(UnitUtils.ConvertFromInternalUnits(item4.TStart - H6iBg0cBJaq, UnitTypeId.Meters), 2);
					double t2 = Math.Round(UnitUtils.ConvertFromInternalUnits(item4.TEnd - H6iBg0cBJaq, UnitTypeId.Meters), 2);
					list2.Add(new Jqpub3BgiSpQdnFHBJSM
					{
						T = t,
						Type = "Nối",
						Priority = 4
					});
					list2.Add(new Jqpub3BgiSpQdnFHBJSM
					{
						T = t2,
						Type = "Nối",
						Priority = 4
					});
				}
			}
			list2 = list2.OrderBy((Jqpub3BgiSpQdnFHBJSM c) => c.T).ToList();
			List<Jqpub3BgiSpQdnFHBJSM> list3 = new List<Jqpub3BgiSpQdnFHBJSM>();
			foreach (Jqpub3BgiSpQdnFHBJSM item5 in list2)
			{
				if (list3.Count != 0)
				{
					Jqpub3BgiSpQdnFHBJSM jqpub3BgiSpQdnFHBJSM = list3[list3.Count - 1];
					if (Math.Abs(item5.T - jqpub3BgiSpQdnFHBJSM.T) > 0.5)
					{
						list3.Add(item5);
					}
					else if (item5.Priority < jqpub3BgiSpQdnFHBJSM.Priority)
					{
						list3[list3.Count - 1] = item5;
					}
				}
				else
				{
					list3.Add(item5);
				}
			}
			List<double> list4 = new List<double>();
			List<string> list5 = new List<string>();
			if (list3.Count != 0)
			{
				if (list3.Count != 1)
				{
					Jqpub3BgiSpQdnFHBJSM jqpub3BgiSpQdnFHBJSM2 = list3[0];
					if (jqpub3BgiSpQdnFHBJSM2.T > 0.6)
					{
						list4.Add(0.0);
						list5.Add("Console");
						list4.Add(jqpub3BgiSpQdnFHBJSM2.T);
						list5.Add("Khớp");
					}
					else
					{
						list4.Add(0.0);
						list5.Add((!(jqpub3BgiSpQdnFHBJSM2.Type == "Dầm")) ? "Ngàm" : "Khớp");
					}
					for (int num8 = 1; num8 < list3.Count - 1; num8++)
					{
						list4.Add(list3[num8].T);
						list5.Add("Khớp");
					}
					Jqpub3BgiSpQdnFHBJSM jqpub3BgiSpQdnFHBJSM3 = list3[list3.Count - 1];
					if (num - jqpub3BgiSpQdnFHBJSM3.T > 0.6)
					{
						list4.Add(jqpub3BgiSpQdnFHBJSM3.T);
						list5.Add("Khớp");
						list4.Add(num);
						list5.Add("Console");
					}
					else
					{
						list4.Add(num);
						list5.Add((!(jqpub3BgiSpQdnFHBJSM3.Type == "Dầm")) ? "Ngàm" : "Lăn");
					}
				}
				else
				{
					Jqpub3BgiSpQdnFHBJSM jqpub3BgiSpQdnFHBJSM4 = list3[0];
					if (jqpub3BgiSpQdnFHBJSM4.T > 0.6)
					{
						if (num - jqpub3BgiSpQdnFHBJSM4.T > 0.6)
						{
							list4.Add(0.0);
							list5.Add("Console");
							list4.Add(jqpub3BgiSpQdnFHBJSM4.T);
							list5.Add("Khớp");
							list4.Add(num);
							list5.Add("Console");
						}
						else
						{
							list4.Add(0.0);
							list5.Add("Ngàm");
							list4.Add(num);
							list5.Add("Ngàm");
						}
					}
					else
					{
						list4.Add(0.0);
						list5.Add("Ngàm");
						list4.Add(num);
						list5.Add("Ngàm");
					}
				}
			}
			else
			{
				list4.Add(0.0);
				list5.Add("Ngàm");
				list4.Add(num);
				list5.Add("Ngàm");
			}
			int num9 = list4.Count - 1;
			for (int num10 = 0; num10 < num9; num10++)
			{
				double num11 = Math.Round(list4[num10 + 1] - list4[num10], 2);
				if (!(num11 >= 0.2))
				{
					num11 = 0.2;
				}
				double qbwBgIYTcLA = (list4[num10] + list4[num10 + 1]) * 0.5;
				double num12 = 250.0;
				double num13 = 500.0;
				P0crJPBqtAc7IRGy4BVk? obj = list_7.FirstOrDefault((P0crJPBqtAc7IRGy4BVk b) =>
				{
					double num15 = UnitUtils.ConvertFromInternalUnits(b.TStart - H6iBg0cBJaq, UnitTypeId.Meters);
					double num16 = UnitUtils.ConvertFromInternalUnits(b.TEnd - H6iBg0cBJaq, UnitTypeId.Meters);
					return !(qbwBgIYTcLA < num15 - 0.2) && qbwBgIYTcLA <= num16 + 0.2;
				}) ?? list_7[0];
				num12 = obj.WidthMm;
				num13 = obj.HeightMm;
				string text = "Khớp";
				if (num10 != 0)
				{
					text = ((num10 == num9 - 1) ? list5[list5.Count - 1] : "Khớp");
				}
				else
				{
					text = list5[0];
				}
				list.Add(new QuickBeamSpanItem
				{
					Id = num10 + 1,
					Length = num11,
					Width = ((num12 <= 50.0) ? 250.0 : num12),
					Height = ((num13 <= 50.0) ? 500.0 : num13),
					Support = text
				});
			}
		}
		catch
		{
			list.Clear();
			for (int num14 = 0; num14 < list_7.Count; num14++)
			{
				P0crJPBqtAc7IRGy4BVk p0crJPBqtAc7IRGy4BVk3 = list_7[num14];
				list.Add(new QuickBeamSpanItem
				{
					Id = num14 + 1,
					Length = p0crJPBqtAc7IRGy4BVk3.LengthM,
					Width = p0crJPBqtAc7IRGy4BVk3.WidthMm,
					Height = p0crJPBqtAc7IRGy4BVk3.HeightMm,
					Support = ((num14 != 0) ? ((num14 != list_7.Count - 1) ? "Khớp" : "Ngàm") : "Ngàm")
				});
			}
		}
		return list;
	}

	private bool pDjjaYDGEPT(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_4, out double double_5)
	{
		double_4 = 0.0;
		double_5 = 0.0;
		double num = xyz_3.X - xyz_2.X;
		double num2 = xyz_3.Y - xyz_2.Y;
		double num3 = xyz_1.X * num2 - xyz_1.Y * num;
		if (Math.Abs(num3) >= 1E-06)
		{
			double num4 = xyz_2.X - xyz_0.X;
			double num5 = xyz_2.Y - xyz_0.Y;
			double_4 = (num4 * num2 - num5 * num) / num3;
			double_5 = (num4 * xyz_1.Y - num5 * xyz_1.X) / num3;
			return true;
		}
		return false;
	}

	private void Afdjadp5MWr()
	{
		TaskDialog.Show("Thông báo", "Đã đồng bộ thông số và sẵn sàng sinh lồng cốt thép 3D vào mô hình Revit!");
	}

	public void VQ6japrt8x2()
	{
		if (FrameNodes.Count < 2 || FrameElements.Count < 1)
		{
			TaskDialog.Show("Xuất ETABS", "Chưa có dữ liệu sơ đồ khung 2D để xuất sang ETABS.");
			return;
		}
		FemTimeLog = "Đang kết nối và xuất mô hình sang ETABS...";
		if (QuickBeamEtabsExporter.b1qjon8OBxi(FrameNodes, FrameElements, SelectedConcrete, IncludeSelfWeight, out var string_))
		{
			FemTimeLog = $"Đã xuất thành công {FrameElements.Count} thanh sang ETABS!";
			TaskDialog.Show("Xuất ETABS", $"Đã xuất thành công mô hình khung 2D ({FrameElements.Count} thanh, {FrameNodes.Count} nút) sang ETABS!\n\nETABS đã nhận diện mặt phẳng X-Z, tiết diện, gối tựa và tải trọng.");
		}
		else
		{
			FemTimeLog = "Xuất ETABS thất bại.";
			TaskDialog.Show("Lỗi Xuất ETABS", string_);
		}
	}

	public void HSSjat2J9Ot()
	{
		if (FrameNodes.Count >= 2 && FrameElements.Count >= 1)
		{
			FemTimeLog = "Đang kết nối và xuất mô hình sang Autodesk Robot...";
			if (QuickBeamEtabsExporter.ojVjoLVFTUn(FrameNodes, FrameElements, SelectedConcrete, IncludeSelfWeight, out var string_))
			{
				FemTimeLog = $"Đã xuất thành công {FrameElements.Count} thanh sang Robot!";
				TaskDialog.Show("Xuất Robot", $"Đã xuất thành công mô hình khung 2D ({FrameElements.Count} thanh, {FrameNodes.Count} nút) sang Autodesk Robot Structural Analysis!\n\nRobot đã nhận diện bài toán 2D Frame (X-Z), tiết diện, gối tựa và tải trọng.");
			}
			else
			{
				FemTimeLog = "Xuất Robot thất bại.";
				TaskDialog.Show("Lỗi Xuất Robot", string_);
			}
		}
		else
		{
			TaskDialog.Show("Xuất Robot", "Chưa có dữ liệu sơ đồ khung 2D để xuất sang Robot.");
		}
	}

	[CompilerGenerated]
	private void LAXjazcfK5l(object object_2)
	{
		CYbja2TQu1c();
	}

	[CompilerGenerated]
	private void IZyjKVACEEF(object object_2)
	{
		DsOjaf7fDkX();
	}

	[CompilerGenerated]
	private void jHqjKnhjwLD(object object_2)
	{
		glSjaIYJkl1();
	}

	[CompilerGenerated]
	private void CaMjKs5Q0hu(object object_2)
	{
		lmhjayA8xMv(object_2 as QuickBeamLoadRow);
	}

	[CompilerGenerated]
	private void bLljKHE0uki(object object_2)
	{
		KDAjauIPudJ();
	}

	[CompilerGenerated]
	private void KtdjKUXdExg(object object_2)
	{
		YajjakT9Hxx();
	}

	[CompilerGenerated]
	private void ESIjKLpskas(object object_2)
	{
		Afdjadp5MWr();
	}

	[CompilerGenerated]
	private void TYQjKCHg8Bn(object object_2)
	{
		vxbja1FvsyT();
	}

	[CompilerGenerated]
	private void mBijKiO0mdx(object object_2)
	{
		rQrjaqOVFcV();
		e8Qjaowrwlw();
	}

	[CompilerGenerated]
	private void AOujKeHuX4e(object object_2)
	{
		bMxjaSXoS3L(QuickUniformValue);
	}

	[CompilerGenerated]
	private void LYkjKlpKKDa(object object_2)
	{
		if (object_2 != null && double.TryParse(object_2.ToString(), out var result))
		{
			QuickUniformValue = result;
			bMxjaSXoS3L(result);
		}
	}

	[CompilerGenerated]
	private void llHjKMIlsih(object object_2)
	{
		Loads.Clear();
		foreach (FrameElement2D frameElement in FrameElements)
		{
			frameElement.Q = 0.0;
			frameElement.PointLoadP = null;
		}
		KDAjauIPudJ();
	}

	[CompilerGenerated]
	private void hFdjK93yH5X(object object_2)
	{
		IsSlabCalcVisible = !IsSlabCalcVisible;
	}

	[CompilerGenerated]
	private void XiUjKxVCa2v(object object_2)
	{
		xWVjaWZ21Dl();
	}

	[CompilerGenerated]
	private void ePujKmWoU32(object object_2)
	{
		if (object_2 is string cadToolMode)
		{
			CadToolMode = cadToolMode;
		}
	}

	[CompilerGenerated]
	private void ubPjKjxBHXJ(object object_2)
	{
		if (!(object_2 is FrameSupportType selectedSupportTypeToAssign))
		{
			if (object_2 is string value && Enum.TryParse<FrameSupportType>(value, out var result))
			{
				SelectedSupportTypeToAssign = result;
			}
		}
		else
		{
			SelectedSupportTypeToAssign = selectedSupportTypeToAssign;
		}
	}

	[CompilerGenerated]
	private void N5ijKNbs3T2(object object_2)
	{
		IsOrthoEnabled = !IsOrthoEnabled;
	}

	[CompilerGenerated]
	private void mwxjKcdTnDp(object object_2)
	{
		IsSnapEnabled = !IsSnapEnabled;
	}

	[CompilerGenerated]
	private void vYcjKTVjwrt(object object_2)
	{
		P81jaDOxfJF();
	}

	[CompilerGenerated]
	private void ziTjK3BofFk(object object_2)
	{
		P2ajabLrIuS();
	}

	[CompilerGenerated]
	private void j0SjKZYsjNV(object object_2)
	{
		nPBjavxpJaj();
	}

	[CompilerGenerated]
	private void tHxjKPtChGW(object object_2)
	{
		bbtjaBv6Tqx();
	}

	[CompilerGenerated]
	private void bj1jKR6DygX(object object_2)
	{
		l74jaGZUixg();
	}

	[CompilerGenerated]
	private void Ck0jKJjgn9b(object object_2)
	{
		VQ6japrt8x2();
	}

	[CompilerGenerated]
	private void hEhjKDQudBd(object object_2)
	{
		HSSjat2J9Ot();
	}

	[CompilerGenerated]
	private void jNyjKbUZQ0C()
	{
		lqQjaJYxoxd();
		e8Qjaowrwlw();
	}

	[CompilerGenerated]
	private void FKijKvuo5G2()
	{
		lqQjaJYxoxd();
		e8Qjaowrwlw();
	}

	[CompilerGenerated]
	private void XPQjKBxT36L()
	{
		lqQjaJYxoxd();
		e8Qjaowrwlw();
	}

	[CompilerGenerated]
	private void MdwjKG2yQhg(UIApplication uiapplication_0)
	{
		HideAction?.Invoke();
		SelectionPromptBanner.Show("TÍNH NHANH DẦM 2D", "Quét chọn một hoặc nhiều dầm liên tục trên mặt bằng...", "Nhấn ESC hoặc Finish để hoàn tất");
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Document document = activeUIDocument.Document;
			zi5n03Bg9f8pgibryAFS selectionFilter = new zi5n03Bg9f8pgibryAFS();
			IList<Reference> list;
			try
			{
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, selectionFilter, "Quét chọn các dầm liên tục cần tính");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return;
			}
			if (list == null || list.Count == 0)
			{
				return;
			}
			List<P0crJPBqtAc7IRGy4BVk> list2 = new List<P0crJPBqtAc7IRGy4BVk>();
			foreach (Reference item in list)
			{
				if (document.GetElement(item) is FamilyInstance { Location: LocationCurve location } familyInstance && location.Curve != null)
				{
					double value = UnitUtils.ConvertFromInternalUnits(location.Curve.Length, UnitTypeId.Meters);
					double num = 250.0;
					double num2 = 500.0;
					Parameter parameter = familyInstance.Symbol.LookupParameter("b") ?? ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
					Parameter parameter2 = familyInstance.Symbol.LookupParameter("h") ?? ((Element)familyInstance.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
					if (parameter != null && parameter.HasValue)
					{
						num = Math.Round(UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters), 0);
					}
					if (parameter2 != null && parameter2.HasValue)
					{
						num2 = Math.Round(UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters), 0);
					}
					list2.Add(new P0crJPBqtAc7IRGy4BVk
					{
						Instance = familyInstance,
						P0 = location.Curve.GetEndPoint(0),
						P1 = location.Curve.GetEndPoint(1),
						LengthM = Math.Round(value, 2),
						WidthMm = ((num <= 50.0) ? 250.0 : num),
						HeightMm = ((num2 <= 50.0) ? 500.0 : num2)
					});
				}
			}
			if (list2.Count == 0)
			{
				return;
			}
			List<P0crJPBqtAc7IRGy4BVk> list_ = h5qjaAC9LLY(list2);
			List<QuickBeamSpanItem> kkYBgQmO68C = k5VjaFNbWeB(document, list_);
			if (kkYBgQmO68C == null || kkYBgQmO68C.Count == 0)
			{
				return;
			}
			Application current2 = Application.Current;
			object obj;
			if (current2 == null)
			{
				obj = null;
			}
			else
			{
				obj = ((DispatcherObject)current2).Dispatcher;
				if (obj != null)
				{
					goto IL_00a3;
				}
			}
			obj = Dispatcher.CurrentDispatcher;
			goto IL_00a3;
			IL_00a3:
			((Dispatcher)obj).Invoke((Action)(() =>
			{
				Spans.Clear();
				foreach (QuickBeamSpanItem item2 in kkYBgQmO68C)
				{
					Spans.Add(item2);
				}
				if (Loads.Count == kkYBgQmO68C.Count)
				{
					for (int i = 0; i < Loads.Count; i++)
					{
						Loads[i].SpanId = i + 1;
					}
				}
				else
				{
					Loads.Clear();
					for (int j = 0; j < kkYBgQmO68C.Count; j++)
					{
						Loads.Add(new QuickBeamLoadRow
						{
							SpanId = j + 1,
							Type = "q đều",
							Value = 15.0,
							Position = 0.0
						});
					}
				}
				KDAjauIPudJ();
			}));
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			TaskDialog.Show("Thông báo", "Lỗi khi nhận diện dầm và gối: " + ex3.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			ShowAction?.Invoke();
		}
	}

	internal static bool POGXhY6uQfWtNGCDM0Nv()
	{
		return YT8Hhn6uw87G7TIc7g7b == null;
	}
}
