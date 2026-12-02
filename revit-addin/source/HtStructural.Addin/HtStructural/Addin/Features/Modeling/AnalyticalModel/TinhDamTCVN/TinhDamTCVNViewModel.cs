using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Xml.Serialization;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

using Parameter = Autodesk.Revit.DB.Parameter;

public class TinhDamTCVNViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass378_0
	{
		public string rwLBuYXGn3M;

		internal static _003C_003Ec__DisplayClass378_0 YIVVj8IGUrs5rCXByN3M;

		internal bool DZPBuFkyLaP(StoryMapItem m)
		{
			if (!string.Equals(m.EtabsStory?.Trim().Normalize(NormalizationForm.FormC), rwLBuYXGn3M, StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(m.RevitLevelName?.Trim().Normalize(NormalizationForm.FormC), rwLBuYXGn3M, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}

		internal static bool kmSnJcIGLh7W16VceF3P()
		{
			return YIVVj8IGUrs5rCXByN3M == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass384_0
	{
		public TinhDamTCVNViewModel WYeBupn61JZ;

		public List<BeamChainMatchRow> uYEButPGw7h;

		internal static _003C_003Ec__DisplayClass384_0 zcTCZNIGiT3ZAM0jYpJg;

		internal void bI0Bud2Simu()
		{
			WYeBupn61JZ.BeamChainMappingGroups.Clear();
			if (uYEButPGw7h != null)
			{
				foreach (BeamChainMatchRow item in uYEButPGw7h)
				{
					WYeBupn61JZ.BeamChainMappingGroups.Add(item);
				}
			}
			if (WYeBupn61JZ.BeamChainMappingGroups.Count > 0)
			{
				WYeBupn61JZ.SelectedBeamChainMappingGroup = WYeBupn61JZ.BeamChainMappingGroups[0];
			}
			WYeBupn61JZ.OnPropertyChanged("BeamChainMappingGroups");
		}

		internal static bool CXfAvvIGetYnNAmX0rQm()
		{
			return zcTCZNIGiT3ZAM0jYpJg == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass869_0
	{
		public TinhDamTCVNViewModel NHYB1SF7stY;

		public List<BeamCheckDetailRow> vDrB1WDGVKm;

		internal static _003C_003Ec__DisplayClass869_0 WKc7YnIGAGWXaVPxripk;

		internal void mgfB1yfPdjC()
		{
			NHYB1SF7stY.flZj17uH5YI.Clear();
			foreach (BeamCheckDetailRow item in vDrB1WDGVKm)
			{
				NHYB1SF7stY.flZj17uH5YI.Add(item);
			}
			BeamCheckDetailRow beamCheckDetailRow = vDrB1WDGVKm.OrderByDescending((BeamCheckDetailRow x) => x.Ratio).FirstOrDefault();
			if (beamCheckDetailRow == null)
			{
				NHYB1SF7stY.MaxAuditRatio = 0.0;
				NHYB1SF7stY.MaxAuditRatioText = "0.0%";
				NHYB1SF7stY.GoverningCheckSummary = "";
			}
			else
			{
				NHYB1SF7stY.MaxAuditRatio = beamCheckDetailRow.Ratio;
				NHYB1SF7stY.MaxAuditRatioText = $"{beamCheckDetailRow.RatioPercentText} ({beamCheckDetailRow.Category} - {beamCheckDetailRow.Location})";
				NHYB1SF7stY.GoverningCheckSummary = $"{beamCheckDetailRow.Category} ({beamCheckDetailRow.Location}): {beamCheckDetailRow.Substitution}";
			}
			NHYB1SF7stY.IsOverallAuditPass = vDrB1WDGVKm.All((BeamCheckDetailRow x) => x.State == BeamCheckState.Pass || x.State == BeamCheckState.Info);
			NHYB1SF7stY.OverallAuditStatusText = ((!NHYB1SF7stY.IsOverallAuditPass) ? "KHÔNG ĐẠT - CẦN ĐIỀU CHỈNH TIẾT DIỆN HOẶC CỐT THÉP" : "ĐẠT TOÀN DIỆN (TCVN 5574:2018)");
		}

		internal static bool oN4JvGIGFbHG02EICMDM()
		{
			return WKc7YnIGAGWXaVPxripk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass892_0
	{
		public List<List<string>> dPMB1uXEKqn;

		private static _003C_003Ec__DisplayClass892_0 b2MeY1IGdmwAq2Na5vCn;

		internal int D1aB18k6uZK(string etabsName)
		{
			if (!string.IsNullOrEmpty(etabsName))
			{
				int num = 0;
				int num2;
				while (true)
				{
					if (num >= dPMB1uXEKqn.Count)
					{
						return 0;
					}
					num2 = dPMB1uXEKqn[num].IndexOf(etabsName);
					if (num2 != -1)
					{
						break;
					}
					num++;
				}
				return num2;
			}
			return 0;
		}

		internal dynamic l8iB15LyhG8(BeamBatchItem it)
		{
			return new
			{
				SpanIndex = D1aB18k6uZK(it.EtabsName),
				Location = (it.Location ?? "Mid")
			};
		}

		internal static bool uTMKyiIGpG51IgiaHA4m()
		{
			return b2MeY1IGdmwAq2Na5vCn == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass933_0
	{
		public TinhDamTCVNViewModel It5B7SCjpOy;

		public BeamChainMatchRow X3eB7W3Tb6K;

		public RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW GLsB789VKDe;

		internal static _003C_003Ec__DisplayClass933_0 DkmYeFIhqndLyOqNtwjg;

		internal void ABEB7yN7lbP()
		{
			It5B7SCjpOy.sHDj5uUSRXY(X3eB7W3Tb6K, GLsB789VKDe);
			X3eB7W3Tb6K.HasSectionMismatch = false;
			X3eB7W3Tb6K.MatchStatus = "MATCHED";
			X3eB7W3Tb6K.Reason = "";
			It5B7SCjpOy.wB7j1UMQqoQ?.Invoke(It5B7SCjpOy, EventArgs.Empty);
		}

		internal static bool zNKXjYIhgYN0BY7aYYeb()
		{
			return DkmYeFIhqndLyOqNtwjg == null;
		}
	}

	private UIDocument gMsj1VbO2xT;

	private Document nsEj1no8fjg;

	private TinhDamTCVNHandler njSj1s5ZDqq;

	private ExternalEvent YnUj1H1NTte;

	[CompilerGenerated]
	private EventHandler wB7j1UMQqoQ;

	private bool cE5j1LwZthC;

	private BeamAnalysisMode a9sj1CN0GYn;

	private bool GlTj1iTAhPt;

	private bool Q9mj1e4mtMZ;

	private bool goqj1lcvpj3 = true;

	private bool gpHj1MHb9s3 = true;

	private bool pfCj19BdyVD;

	private bool rwqj1xKX8Py;

	private int Vdlj1mK2aoQ;

	private bool tKBj1jXpbPh;

	private bool MoPj1NJtx2l;

	private bool Gsgj1cicQOy;

	private bool zunj1TUPtT3;

	private bool dLXj13f9ACG;

	private XYZ dxyj1ZaBMvA;

	private string c4Hj1PQOmwL = "2";

	private string IEEj1Rg0QGi = "5";

	private string Fpjj1Jtlvl4 = "5";

	private string BuQj1DHPxV4 = "10";

	private string CdRj1bPpTDf = "1.1";

	private bool XANj1vOvImr;

	private double ck6j1BkJsZH = 0.4;

	private double xPBj1GlRNn2 = 25.0;

	private double yFGj1hQTGM5 = 30.0;

	private double qUOj1wEVnog = 25.0;

	private int ztVj1Q2vx7r;

	private double QHoj16FcnbN = 40.0;

	private int muXj1rD0TYV;

	private int VG0j1XV0wkp;

	private bool WyFj10SXTjX = true;

	private BeamSpanSummaryRow yCfj12kNL6H;

	private BeamFlexureResult zuuj1fWHmDZ;

	private BeamFlexureResult krqj1If6aXL;

	private BeamFlexureResult Jd2j1yLqpt0;

	private BeamShearResult VnXj1SnKTm8;

	private BeamShearResult YRQj1WYu9Yv;

	private BeamShearResult Fp9j18TkveJ;

	private CrackCheckResult Dhaj15UD8x0;

	private CrackCheckResult xqVj1ubg7ns;

	private CrackCheckResult uuIj117ttrc;

	private readonly ObservableCollection<BeamCheckDetailRow> flZj17uH5YI = new ObservableCollection<BeamCheckDetailRow>();

	private bool VTij1Os57Mi = true;

	private string zIdj1qGcaFx = "CHƯA KIỂM TOÁN";

	private double kAvj1gq1ODm;

	private string cyWj1a2Q6gv = "0.0%";

	private string SE5j1KLHV6v = "";

	private BeamDesignInput xmCj1E4wBFp = new BeamDesignInput();

	private BeamBatchItem eZ1j145PNca;

	[CompilerGenerated]
	private CrackDeflectionViewModel b9fj1oBB3jT = new CrackDeflectionViewModel();

	[CompilerGenerated]
	private ObservableCollection<BeamBatchItem> NPnj1kMBKOU = new ObservableCollection<BeamBatchItem>();

	private ObservableCollection<BeamSpanSummaryRow> zwqj1ABjdtZ = new ObservableCollection<BeamSpanSummaryRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> YTGj1FjoSbC = new ObservableCollection<string> { "d10", "d12", "d14", "d16", "d18", "d20", "d22", "d25", "d28", "d32" };

	[CompilerGenerated]
	private readonly ObservableCollection<int> kgBj1YGgMhc = new ObservableCollection<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

	private int xTTj1dV74Xl = 1;

	private string fqEj1pgV0AC = "d16";

	private bool jZTj1tPjg5i;

	private int dakj1zpJ3fA = 2;

	private string Kymj7VOgkpk = "d16";

	private bool twIj7n1BlIK;

	private int h41j7stkVIs = 2;

	private string ed4j7HMUwUt = "d16";

	private bool Srrj7U8Mswv;

	private int cHwj7L2dpPl = 1;

	private string fU2j7CP1IAr = "d16";

	private bool du6j7iQY1P4;

	private int ypej7eQPfx5 = 2;

	private string uDZj7lfhNBR = "d16";

	private bool kI4j7MDmsXa;

	private int UcMj79obWxI = 2;

	private string NQoj7xURgUn = "d16";

	private bool oGmj7mLohjt;

	private bool lgDj7jT0bDS;

	private ICollectionView OdRj7NgTZcu;

	[CompilerGenerated]
	private ObservableCollection<PlanColumnItem> ikNj7cKI38P = new ObservableCollection<PlanColumnItem>();

	[CompilerGenerated]
	private ObservableCollection<PlanSlabItem> bYtj7T9uEJo = new ObservableCollection<PlanSlabItem>();

	private bool SnTj733R5iV;

	[CompilerGenerated]
	private List<double> qU6j7ZSNvwv = new List<double>();

	[CompilerGenerated]
	private List<string> qYRj7Paiv80 = new List<string>();

	[CompilerGenerated]
	private List<double> WDJj7RFckye = new List<double>();

	[CompilerGenerated]
	private List<string> CGAj7JAglAF = new List<string>();

	[CompilerGenerated]
	private ObservableCollection<string> dkWj7Djm8dI = new ObservableCollection<string>();

	private List<ElementId> agUj7bI2heQ = new List<ElementId>();

	[CompilerGenerated]
	private bool Kg1j7vBORE5;

	[CompilerGenerated]
	private readonly ObservableCollection<string> pxjj7B3XyjX = new ObservableCollection<string>();

	private string a5Bj7GY052A;

	[CompilerGenerated]
	private readonly ObservableCollection<StoryMapItem> t6Wj7hRHOQv = new ObservableCollection<StoryMapItem>();

	private List<string> uKrj7weOqba = new List<string>();

	private readonly Dictionary<string, List<BeamChainMatchRow>> cv4j7QCkL0C = new Dictionary<string, List<BeamChainMatchRow>>(StringComparer.OrdinalIgnoreCase);

	private string awSj76P4a71;

	private string qWkj7rwuRxX = "Tất cả";

	private string Vsrj7XESIlq = "Tất cả";

	[CompilerGenerated]
	private ObservableCollection<string> Wt8j70BFt1P = new ObservableCollection<string>();

	private string P4Bj7263X1O = "Sẵn sàng nhập danh sách dầm ETABS rùi tải dữ liệu...";

	private string TZVj7fbnX2C;

	[CompilerGenerated]
	private ObservableCollection<string> P86j7IXxuql = new ObservableCollection<string>();

	private string P00j7y4mSZ4;

	private string TFVj7SlX2jP;

	private string BoEj7WcZGKn;

	private bool wNqj78uD6IJ = true;

	private bool u5Ej75gmiCB = true;

	private bool DnVj7uR2TRK = true;

	private bool xibj71jvqvh;

	private int CQej77v73D7;

	[CompilerGenerated]
	private readonly ObservableCollection<PlanBeamItem> h3Gj7Obn35X = new ObservableCollection<PlanBeamItem>();

	private PlanBeamItem WKuj7qYCCpH;

	private double d2Bj7gjfNR1;

	private double fIpj7aJHxlM;

	private bool nc0j7KjygZd;

	private double YXgj7EK8ebQ;

	private double DuEj74uGFMe;

	private string BK4j7oIdVHM;

	private string uLIj7kC6Fna;

	private string Qpoj7ARwG2W;

	private string Gq9j7FHVPy9 = "";

	private bool jlgj7YnK0Pq;

	[CompilerGenerated]
	private readonly ICommand RTwj7dRYhqx;

	[CompilerGenerated]
	private readonly ICommand WHVj7p5PJIe;

	[CompilerGenerated]
	private readonly ICommand HsEj7tYCIBc;

	[CompilerGenerated]
	private readonly ICommand tsdj7z6Y0Kc;

	[CompilerGenerated]
	private readonly ICommand sO4jOVkyKg9;

	[CompilerGenerated]
	private ICollection<string> CKOjOn96f7v;

	[CompilerGenerated]
	private readonly ICommand OmfjOs29src;

	[CompilerGenerated]
	private readonly ICommand NbAjOH0V9YP;

	[CompilerGenerated]
	private readonly ICommand fBrjOURhJty;

	[CompilerGenerated]
	private readonly ICommand t5AjOLAJXab;

	[CompilerGenerated]
	private readonly ICommand ESZjOCs3Zgk;

	[CompilerGenerated]
	private readonly ICommand rHgjOiHu3fx;

	[CompilerGenerated]
	private readonly ICommand rtEjOeGhd4G;

	[CompilerGenerated]
	private readonly ICommand if2jOlGTPvW;

	[CompilerGenerated]
	private readonly ICommand LIJjOMxkZ1k;

	[CompilerGenerated]
	private readonly ICommand em8jO9Zl1Fx;

	[CompilerGenerated]
	private readonly ICommand rZFjOxhtkcI;

	[CompilerGenerated]
	private readonly ICommand CB2jOmOqCYS;

	[CompilerGenerated]
	private readonly ICommand bwajOjcF3I7;

	[CompilerGenerated]
	private readonly ICommand vckjONrc4mE;

	[CompilerGenerated]
	private readonly ICommand knjjOcVub1d;

	[CompilerGenerated]
	private readonly ICommand cxsjOTEEpYO;

	[CompilerGenerated]
	private readonly ICommand m9qjO3CZAAg;

	[CompilerGenerated]
	private readonly ICommand XnZjOZs1bZP;

	[CompilerGenerated]
	private readonly ICommand aHXjOPuDqdO;

	[CompilerGenerated]
	private readonly ICommand X5VjORGfaQh;

	[CompilerGenerated]
	private readonly ICommand CsYjOJ9yjm1;

	[CompilerGenerated]
	private readonly ICommand MhxjODfemjP;

	[CompilerGenerated]
	private readonly ICommand xawjObt89xF;

	[CompilerGenerated]
	private readonly ICommand C8ZjOvOBDD8;

	[CompilerGenerated]
	private readonly ICommand QhajOBHOBgL;

	private string vxtjOG1sD7I = "COMBINE";

	private string oMZjOh4Prf1 = "PLAN";

	private ObservableCollection<string> dEKjOwF9Bpx = new ObservableCollection<string>();

	private string UecjOQvQUAW = "(Dầm đang chọn)";

	private bool dBUjO6BnfvR = true;

	private string e0FjOrCEN2X = "X";

	private bool h0kjOXW1ZJe = true;

	private bool qBjjO0jl9kM = true;

	private bool F4OjO2oDRL0 = true;

	private bool AOKjOfMhK8L = true;

	[CompilerGenerated]
	private Action<string> TDcjOI5qe6u;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamChainMatchRow> Q1NjOyiOwox = new ObservableCollection<BeamChainMatchRow>();

	private BeamChainMatchRow FE3jOSmT08q;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSupportNode> u5QjOW7ymXG = new ObservableCollection<BeamSupportNode>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSpanMatchRow> v8EjO8cxP45 = new ObservableCollection<BeamSpanMatchRow>();

	private BeamSpanMatchRow BLnjO5pmIg9;

	private string UyUjOuPQAvq = "nodes";

	[CompilerGenerated]
	private readonly ICommand lwwjO19oURw;

	[CompilerGenerated]
	private readonly ICommand xMkjO79KrIF;

	[CompilerGenerated]
	private readonly ICommand jNrjOORuP5d;

	[CompilerGenerated]
	private readonly ICommand jvdjOq319eo;

	[CompilerGenerated]
	private readonly ICommand VsojOgrSLqS;

	[CompilerGenerated]
	private readonly ICommand GLtjOaYDC4a;

	[CompilerGenerated]
	private readonly ICommand GgCjOK16p0L;

	[CompilerGenerated]
	private readonly ICommand qZDjOEV0JNJ;

	[CompilerGenerated]
	private readonly ICommand EkYjO43mOFQ;

	[CompilerGenerated]
	private readonly ICommand AZvjOoMXEFS;

	[CompilerGenerated]
	private readonly ICommand d5YjOkNVUMo;

	[CompilerGenerated]
	private readonly ICommand yBvjOA3Xtyw;

	[CompilerGenerated]
	private readonly ICommand ebWjOFymTdn;

	[CompilerGenerated]
	private readonly ICommand fDijOYjQKoq;

	[CompilerGenerated]
	private readonly ICommand OqJjOdINqep;

	[CompilerGenerated]
	private readonly ICommand GTJjOph0NXX;

	[CompilerGenerated]
	private readonly ICommand bpqjOtIUKh8;

	private int C4ajOzyFaqn;

	private int H9cjqVYWyi5;

	private int X07jqnlkx8I = 2;

	private string GxijqsuVEij = "d18";

	[CompilerGenerated]
	private readonly ObservableCollection<string> auajqHf2IEP = new ObservableCollection<string> { "Gối (Thớ Trên)", "Nhịp (Thớ Dưới)", "Cả Gối & Nhịp" };

	[CompilerGenerated]
	private readonly ObservableCollection<string> wIfjqUYPBVv = new ObservableCollection<string> { "Lớp 1", "Lớp 2", "Lớp 3" };

	[CompilerGenerated]
	private readonly ObservableCollection<int> mn2jqLkUhnY = new ObservableCollection<int> { 1, 2, 3, 4 };

	[CompilerGenerated]
	private readonly ObservableCollection<string> seEjqC15gqw = new ObservableCollection<string> { "d14", "d16", "d18", "d20", "d22", "d25", "d28", "d32", "(Theo Phi Chủ)" };

	[CompilerGenerated]
	private readonly ICommand UXGjqiGsZAD;

	[CompilerGenerated]
	private readonly ICommand SuTjqePCUWd;

	[CompilerGenerated]
	private readonly ICommand uGIjqlBk7Jf;

	private BeamChainMatchRow YSWjqMsq8lG;

	private HtFemEngine kcrjq9MbUxH;

	private List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> tI2jqxs7lUI = new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW>();

	private bool yAmjqmySNax;

	private string DdGjqjbqBHI;

	[CompilerGenerated]
	private readonly ICommand LbIjqNha8ic;

	[CompilerGenerated]
	private readonly ObservableCollection<EtabsInstanceItem> c0LjqcJEUoI = new ObservableCollection<EtabsInstanceItem>();

	private EtabsInstanceItem B99jqTHoyX0;

	[CompilerGenerated]
	private readonly ICommand gqcjq3xjWik;

	private string Y6pjqZNppaV = "";

	[CompilerGenerated]
	private readonly ObservableCollection<SafeProcessInfo> l5fjqPiPVVk = new ObservableCollection<SafeProcessInfo>();

	private SafeProcessInfo YSjjqRT8aQr;

	[CompilerGenerated]
	private readonly ICommand UJYjqJv3Vq4;

	[CompilerGenerated]
	private readonly ICommand NddjqDJIQTT;

	[CompilerGenerated]
	private readonly ICommand qnFjqb1wj1N;

	private bool KRejqvspDEA;

	private bool NK3jqB656Ge;

	private static object PEhxQW6uLeLvrXH8sWin;

	public Document RevitDoc => nsEj1no8fjg;

	public BeamAnalysisMode AnalysisMode
	{
		get
		{
			return a9sj1CN0GYn;
		}
		private set
		{
			if (a9sj1CN0GYn != value)
			{
				a9sj1CN0GYn = value;
				if (Input != null)
				{
					Input.AnalysisMode = value;
				}
				OnPropertyChanged("AnalysisMode");
				OnPropertyChanged("IsStandardEtabsMode");
				OnPropertyChanged("IsFoundationEtabsMode");
				OnPropertyChanged("IsFoundationSafeMode");
				OnPropertyChanged("IsEtabsMode");
				OnPropertyChanged("IsSafeMode");
				OnPropertyChanged("AnalysisModeLabel");
			}
		}
	}

	public bool IsStandardEtabsMode
	{
		get
		{
			return AnalysisMode == BeamAnalysisMode.StandardEtabs;
		}
		set
		{
			if (value)
			{
				SayjWKN2dlY(BeamAnalysisMode.StandardEtabs);
			}
		}
	}

	public bool IsFoundationEtabsMode
	{
		get
		{
			return AnalysisMode == BeamAnalysisMode.FoundationEtabs;
		}
		set
		{
			if (value)
			{
				SayjWKN2dlY(BeamAnalysisMode.FoundationEtabs);
			}
		}
	}

	public bool IsFoundationSafeMode
	{
		get
		{
			return AnalysisMode == BeamAnalysisMode.FoundationSafe;
		}
		set
		{
			if (value)
			{
				SayjWKN2dlY(BeamAnalysisMode.FoundationSafe);
			}
		}
	}

	public bool IsEtabsMode
	{
		get
		{
			if (AnalysisMode == BeamAnalysisMode.StandardEtabs)
			{
				return true;
			}
			return AnalysisMode == BeamAnalysisMode.FoundationEtabs;
		}
	}

	public bool IsSafeMode => AnalysisMode == BeamAnalysisMode.FoundationSafe;

	public string AnalysisModeLabel => AnalysisMode switch
	{
		BeamAnalysisMode.FoundationSafe => "Dầm móng - SAFE", 
		BeamAnalysisMode.StandardEtabs => "Dầm thường - ETABS", 
		BeamAnalysisMode.FoundationEtabs => "Dầm móng - ETABS", 
		_ => "Chưa chọn chế độ", 
	};

	public bool ShowBeamName
	{
		get
		{
			return GlTj1iTAhPt;
		}
		set
		{
			GlTj1iTAhPt = value;
			OnPropertyChanged("ShowBeamName");
		}
	}

	public bool ShowSection
	{
		get
		{
			return Q9mj1e4mtMZ;
		}
		set
		{
			Q9mj1e4mtMZ = value;
			OnPropertyChanged("ShowSection");
		}
	}

	public bool ShowTopRebar
	{
		get
		{
			return goqj1lcvpj3;
		}
		set
		{
			goqj1lcvpj3 = value;
			OnPropertyChanged("ShowTopRebar");
		}
	}

	public bool ShowBotRebar
	{
		get
		{
			return gpHj1MHb9s3;
		}
		set
		{
			gpHj1MHb9s3 = value;
			OnPropertyChanged("ShowBotRebar");
		}
	}

	public bool ShowStirrup
	{
		get
		{
			return pfCj19BdyVD;
		}
		set
		{
			pfCj19BdyVD = value;
			OnPropertyChanged("ShowStirrup");
		}
	}

	public bool ShowGroupName
	{
		get
		{
			return rwqj1xKX8Py;
		}
		set
		{
			rwqj1xKX8Py = value;
			OnPropertyChanged("ShowGroupName");
		}
	}

	public int GroupNameSourceIndex
	{
		get
		{
			return Vdlj1mK2aoQ;
		}
		set
		{
			Vdlj1mK2aoQ = value;
			OnPropertyChanged("GroupNameSourceIndex");
		}
	}

	public bool ShowDetailName
	{
		get
		{
			return tKBj1jXpbPh;
		}
		set
		{
			tKBj1jXpbPh = value;
			OnPropertyChanged("ShowDetailName");
		}
	}

	public bool ShowCrackCheck
	{
		get
		{
			return MoPj1NJtx2l;
		}
		set
		{
			MoPj1NJtx2l = value;
			OnPropertyChanged("ShowCrackCheck");
		}
	}

	public bool ShowStirrupCheck
	{
		get
		{
			return Gsgj1cicQOy;
		}
		set
		{
			Gsgj1cicQOy = value;
			OnPropertyChanged("ShowStirrupCheck");
		}
	}

	public bool ShowRebarArea
	{
		get
		{
			return zunj1TUPtT3;
		}
		set
		{
			zunj1TUPtT3 = value;
			OnPropertyChanged("ShowRebarArea");
		}
	}

	public bool UseManualPick
	{
		get
		{
			return dLXj13f9ACG;
		}
		set
		{
			dLXj13f9ACG = value;
			OnPropertyChanged("UseManualPick");
		}
	}

	public HtFemEngine BridgeEngine => kcrjq9MbUxH;

	public double GridOffsetDxMeters
	{
		get
		{
			if (dxyj1ZaBMvA != null)
			{
				return (0.0 - dxyj1ZaBMvA.X) * 0.3048;
			}
			return 0.0;
		}
	}

	public double GridOffsetDyMeters
	{
		get
		{
			if (dxyj1ZaBMvA != null)
			{
				return (0.0 - dxyj1ZaBMvA.Y) * 0.3048;
			}
			return 0.0;
		}
	}

	public string MinBeamLength
	{
		get
		{
			return c4Hj1PQOmwL;
		}
		set
		{
			c4Hj1PQOmwL = value;
			OnPropertyChanged("MinBeamLength");
		}
	}

	public string TextOffsetTop
	{
		get
		{
			return IEEj1Rg0QGi;
		}
		set
		{
			IEEj1Rg0QGi = value;
			OnPropertyChanged("TextOffsetTop");
		}
	}

	public string TextOffsetBot
	{
		get
		{
			return Fpjj1Jtlvl4;
		}
		set
		{
			Fpjj1Jtlvl4 = value;
			OnPropertyChanged("TextOffsetBot");
		}
	}

	public string PlanFontSize
	{
		get
		{
			return BuQj1DHPxV4;
		}
		set
		{
			BuQj1DHPxV4 = value;
			OnPropertyChanged("PlanFontSize");
		}
	}

	public string RebarSafetyFactor
	{
		get
		{
			return CdRj1bPpTDf;
		}
		set
		{
			CdRj1bPpTDf = value;
			OnPropertyChanged("RebarSafetyFactor");
		}
	}

	public bool UseAhLimit
	{
		get
		{
			return XANj1vOvImr;
		}
		set
		{
			if (XANj1vOvImr != value)
			{
				XANj1vOvImr = value;
				OnPropertyChanged("UseAhLimit");
				if (Input != null)
				{
					Input.UseAhLimit = value;
				}
			}
		}
	}

	public double AhLimitValue
	{
		get
		{
			return ck6j1BkJsZH;
		}
		set
		{
			if (Math.Abs(ck6j1BkJsZH - value) > 0.001)
			{
				ck6j1BkJsZH = value;
				OnPropertyChanged("AhLimitValue");
				if (Input != null)
				{
					Input.AhLimit = value;
				}
			}
		}
	}

	public double DefaultCover
	{
		get
		{
			return xPBj1GlRNn2;
		}
		set
		{
			if (Math.Abs(xPBj1GlRNn2 - value) > 0.1)
			{
				xPBj1GlRNn2 = value;
				OnPropertyChanged("DefaultCover");
				if (Input != null)
				{
					Input.Cover = value;
				}
				JShjWkNwbZm(value);
			}
		}
	}

	public double ClearSpacingTop
	{
		get
		{
			return yFGj1hQTGM5;
		}
		set
		{
			if (Math.Abs(yFGj1hQTGM5 - value) > 0.1)
			{
				yFGj1hQTGM5 = value;
				OnPropertyChanged("ClearSpacingTop");
				Ld8jWA0sexT();
			}
		}
	}

	public double ClearSpacingBot
	{
		get
		{
			return qUOj1wEVnog;
		}
		set
		{
			if (Math.Abs(qUOj1wEVnog - value) > 0.1)
			{
				qUOj1wEVnog = value;
				OnPropertyChanged("ClearSpacingBot");
				Ld8jWA0sexT();
			}
		}
	}

	public int EffectiveDepthMethodIndex
	{
		get
		{
			return ztVj1Q2vx7r;
		}
		set
		{
			if (ztVj1Q2vx7r != value)
			{
				ztVj1Q2vx7r = value;
				OnPropertyChanged("EffectiveDepthMethodIndex");
				OnPropertyChanged("IsFixedAMethod");
				kbXjWF0NDGo();
			}
		}
	}

	public bool IsFixedAMethod => ztVj1Q2vx7r == 3;

	public double FixedAValue
	{
		get
		{
			return QHoj16FcnbN;
		}
		set
		{
			if (Math.Abs(QHoj16FcnbN - value) > 0.1)
			{
				QHoj16FcnbN = value;
				OnPropertyChanged("FixedAValue");
				if (IsFixedAMethod)
				{
					kbXjWF0NDGo();
				}
			}
		}
	}

	public int MainTabSelectedIndex
	{
		get
		{
			return muXj1rD0TYV;
		}
		set
		{
			muXj1rD0TYV = value;
			OnPropertyChanged("MainTabSelectedIndex");
		}
	}

	public int BottomDrawerActiveTabIndex
	{
		get
		{
			return VG0j1XV0wkp;
		}
		set
		{
			VG0j1XV0wkp = value;
			OnPropertyChanged("BottomDrawerActiveTabIndex");
			if (!IsBottomDrawerExpanded)
			{
				IsBottomDrawerExpanded = true;
			}
		}
	}

	public bool IsBottomDrawerExpanded
	{
		get
		{
			return WyFj10SXTjX;
		}
		set
		{
			if (WyFj10SXTjX != value)
			{
				WyFj10SXTjX = value;
				OnPropertyChanged("IsBottomDrawerExpanded");
				OnPropertyChanged("BottomDrawerToggleText");
			}
		}
	}

	public string BottomDrawerToggleText
	{
		get
		{
			if (IsBottomDrawerExpanded)
			{
				return "Thu gọn";
			}
			return "Mở rộng";
		}
	}

	public BeamSpanSummaryRow SelectedSpanForDetail
	{
		get
		{
			return yCfj12kNL6H;
		}
		set
		{
			yCfj12kNL6H = value;
			OnPropertyChanged("SelectedSpanForDetail");
		}
	}

	public BeamFlexureResult DetailFlexureStart
	{
		get
		{
			return zuuj1fWHmDZ;
		}
		set
		{
			zuuj1fWHmDZ = value;
			OnPropertyChanged("DetailFlexureStart");
		}
	}

	public BeamFlexureResult DetailFlexureMid
	{
		get
		{
			return krqj1If6aXL;
		}
		set
		{
			krqj1If6aXL = value;
			OnPropertyChanged("DetailFlexureMid");
		}
	}

	public BeamFlexureResult DetailFlexureEnd
	{
		get
		{
			return Jd2j1yLqpt0;
		}
		set
		{
			Jd2j1yLqpt0 = value;
			OnPropertyChanged("DetailFlexureEnd");
		}
	}

	public BeamShearResult DetailShearStart
	{
		get
		{
			return VnXj1SnKTm8;
		}
		set
		{
			VnXj1SnKTm8 = value;
			OnPropertyChanged("DetailShearStart");
		}
	}

	public BeamShearResult DetailShearMid
	{
		get
		{
			return YRQj1WYu9Yv;
		}
		set
		{
			YRQj1WYu9Yv = value;
			OnPropertyChanged("DetailShearMid");
		}
	}

	public BeamShearResult DetailShearEnd
	{
		get
		{
			return Fp9j18TkveJ;
		}
		set
		{
			Fp9j18TkveJ = value;
			OnPropertyChanged("DetailShearEnd");
		}
	}

	public CrackCheckResult DetailCrackStart
	{
		get
		{
			return Dhaj15UD8x0;
		}
		set
		{
			Dhaj15UD8x0 = value;
			OnPropertyChanged("DetailCrackStart");
		}
	}

	public CrackCheckResult DetailCrackMid
	{
		get
		{
			return xqVj1ubg7ns;
		}
		set
		{
			xqVj1ubg7ns = value;
			OnPropertyChanged("DetailCrackMid");
		}
	}

	public CrackCheckResult DetailCrackEnd
	{
		get
		{
			return uuIj117ttrc;
		}
		set
		{
			uuIj117ttrc = value;
			OnPropertyChanged("DetailCrackEnd");
		}
	}

	public ObservableCollection<BeamCheckDetailRow> AuditChecks => flZj17uH5YI;

	public bool IsOverallAuditPass
	{
		get
		{
			return VTij1Os57Mi;
		}
		set
		{
			if (VTij1Os57Mi != value)
			{
				VTij1Os57Mi = value;
				OnPropertyChanged("IsOverallAuditPass");
			}
		}
	}

	public string OverallAuditStatusText
	{
		get
		{
			return zIdj1qGcaFx;
		}
		set
		{
			if (zIdj1qGcaFx != value)
			{
				zIdj1qGcaFx = value;
				OnPropertyChanged("OverallAuditStatusText");
			}
		}
	}

	public double MaxAuditRatio
	{
		get
		{
			return kAvj1gq1ODm;
		}
		set
		{
			if (Math.Abs(kAvj1gq1ODm - value) > 1E-06)
			{
				kAvj1gq1ODm = value;
				OnPropertyChanged("MaxAuditRatio");
			}
		}
	}

	public string MaxAuditRatioText
	{
		get
		{
			return cyWj1a2Q6gv;
		}
		set
		{
			if (cyWj1a2Q6gv != value)
			{
				cyWj1a2Q6gv = value;
				OnPropertyChanged("MaxAuditRatioText");
			}
		}
	}

	public string GoverningCheckSummary
	{
		get
		{
			return SE5j1KLHV6v;
		}
		set
		{
			if (SE5j1KLHV6v != value)
			{
				SE5j1KLHV6v = value;
				OnPropertyChanged("GoverningCheckSummary");
			}
		}
	}

	public BeamDesignInput Input
	{
		get
		{
			return xmCj1E4wBFp;
		}
		set
		{
			BeamDesignInput beamDesignInput = value ?? new BeamDesignInput();
			if (xmCj1E4wBFp != beamDesignInput)
			{
				if (xmCj1E4wBFp != null)
				{
					xmCj1E4wBFp.PropertyChanged -= f4Fj5Lwfk4H;
				}
				xmCj1E4wBFp = beamDesignInput;
				xmCj1E4wBFp.PropertyChanged += f4Fj5Lwfk4H;
				OnPropertyChanged("Input");
			}
		}
	}

	public BeamBatchItem SelectedBatchItem
	{
		get
		{
			return eZ1j145PNca;
		}
		set
		{
			eZ1j145PNca = value;
			OnPropertyChanged("SelectedBatchItem");
			BKRjWYNF7OC();
		}
	}

	public CrackDeflectionViewModel DeflectionVM
	{
		[CompilerGenerated]
		get
		{
			return b9fj1oBB3jT;
		}
		[CompilerGenerated]
		set
		{
			b9fj1oBB3jT = value;
		}
	}

	public ObservableCollection<BeamBatchItem> BatchItems
	{
		[CompilerGenerated]
		get
		{
			return NPnj1kMBKOU;
		}
		[CompilerGenerated]
		set
		{
			NPnj1kMBKOU = value;
		}
	}

	public ObservableCollection<BeamSpanSummaryRow> SelectedBeamSpans
	{
		get
		{
			return zwqj1ABjdtZ;
		}
		set
		{
			zwqj1ABjdtZ = value;
			OnPropertyChanged("SelectedBeamSpans");
		}
	}

	public ObservableCollection<string> AvailableDiameters
	{
		[CompilerGenerated]
		get
		{
			return YTGj1FjoSbC;
		}
	}

	public ObservableCollection<int> AvailableCounts
	{
		[CompilerGenerated]
		get
		{
			return kgBj1YGgMhc;
		}
	}

	public int TopL1Count
	{
		get
		{
			return xTTj1dV74Xl;
		}
		set
		{
			if (xTTj1dV74Xl != value)
			{
				xTTj1dV74Xl = value;
				OnPropertyChanged("TopL1Count");
				BeamBatchItem.DefaultTopAddL1 = $"{xTTj1dV74Xl}{TopL1Diam}";
				if (IsTopL1RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 1, bool_39: true);
				}
			}
		}
	}

	public string TopL1Diam
	{
		get
		{
			return fqEj1pgV0AC;
		}
		set
		{
			if (fqEj1pgV0AC != value)
			{
				fqEj1pgV0AC = value;
				OnPropertyChanged("TopL1Diam");
				BeamBatchItem.DefaultTopAddL1 = $"{TopL1Count}{fqEj1pgV0AC}";
				if (IsTopL1RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 1, bool_39: true);
				}
			}
		}
	}

	public bool IsTopL1RowChecked
	{
		get
		{
			return jZTj1tPjg5i;
		}
		set
		{
			if (jZTj1tPjg5i != value)
			{
				jZTj1tPjg5i = value;
				OnPropertyChanged("IsTopL1RowChecked");
				fLqjWdHA3bl(bool_38: true, 1, value);
			}
		}
	}

	public int TopL2Count
	{
		get
		{
			return dakj1zpJ3fA;
		}
		set
		{
			if (dakj1zpJ3fA != value)
			{
				dakj1zpJ3fA = value;
				OnPropertyChanged("TopL2Count");
				BeamBatchItem.DefaultTopAddL2 = $"{dakj1zpJ3fA}{TopL2Diam}";
				if (IsTopL2RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 2, bool_39: true);
				}
			}
		}
	}

	public string TopL2Diam
	{
		get
		{
			return Kymj7VOgkpk;
		}
		set
		{
			if (Kymj7VOgkpk != value)
			{
				Kymj7VOgkpk = value;
				OnPropertyChanged("TopL2Diam");
				BeamBatchItem.DefaultTopAddL2 = $"{TopL2Count}{Kymj7VOgkpk}";
				if (IsTopL2RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 2, bool_39: true);
				}
			}
		}
	}

	public bool IsTopL2RowChecked
	{
		get
		{
			return twIj7n1BlIK;
		}
		set
		{
			if (twIj7n1BlIK != value)
			{
				twIj7n1BlIK = value;
				OnPropertyChanged("IsTopL2RowChecked");
				fLqjWdHA3bl(bool_38: true, 2, value);
			}
		}
	}

	public int TopL3Count
	{
		get
		{
			return h41j7stkVIs;
		}
		set
		{
			if (h41j7stkVIs != value)
			{
				h41j7stkVIs = value;
				OnPropertyChanged("TopL3Count");
				BeamBatchItem.DefaultTopAddL3 = $"{h41j7stkVIs}{TopL3Diam}";
				if (IsTopL3RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 3, bool_39: true);
				}
			}
		}
	}

	public string TopL3Diam
	{
		get
		{
			return ed4j7HMUwUt;
		}
		set
		{
			if (ed4j7HMUwUt != value)
			{
				ed4j7HMUwUt = value;
				OnPropertyChanged("TopL3Diam");
				BeamBatchItem.DefaultTopAddL3 = $"{TopL3Count}{ed4j7HMUwUt}";
				if (IsTopL3RowChecked)
				{
					fLqjWdHA3bl(bool_38: true, 3, bool_39: true);
				}
			}
		}
	}

	public bool IsTopL3RowChecked
	{
		get
		{
			return Srrj7U8Mswv;
		}
		set
		{
			if (Srrj7U8Mswv != value)
			{
				Srrj7U8Mswv = value;
				OnPropertyChanged("IsTopL3RowChecked");
				fLqjWdHA3bl(bool_38: true, 3, value);
			}
		}
	}

	public int BotL1Count
	{
		get
		{
			return cHwj7L2dpPl;
		}
		set
		{
			if (cHwj7L2dpPl != value)
			{
				cHwj7L2dpPl = value;
				OnPropertyChanged("BotL1Count");
				BeamBatchItem.DefaultBotAddL1 = $"{cHwj7L2dpPl}{BotL1Diam}";
				if (IsBotL1RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 1, bool_39: true);
				}
			}
		}
	}

	public string BotL1Diam
	{
		get
		{
			return fU2j7CP1IAr;
		}
		set
		{
			if (fU2j7CP1IAr != value)
			{
				fU2j7CP1IAr = value;
				OnPropertyChanged("BotL1Diam");
				BeamBatchItem.DefaultBotAddL1 = $"{BotL1Count}{fU2j7CP1IAr}";
				if (IsBotL1RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 1, bool_39: true);
				}
			}
		}
	}

	public bool IsBotL1RowChecked
	{
		get
		{
			return du6j7iQY1P4;
		}
		set
		{
			if (du6j7iQY1P4 != value)
			{
				du6j7iQY1P4 = value;
				OnPropertyChanged("IsBotL1RowChecked");
				fLqjWdHA3bl(bool_38: false, 1, value);
			}
		}
	}

	public int BotL2Count
	{
		get
		{
			return ypej7eQPfx5;
		}
		set
		{
			if (ypej7eQPfx5 != value)
			{
				ypej7eQPfx5 = value;
				OnPropertyChanged("BotL2Count");
				BeamBatchItem.DefaultBotAddL2 = $"{ypej7eQPfx5}{BotL2Diam}";
				if (IsBotL2RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 2, bool_39: true);
				}
			}
		}
	}

	public string BotL2Diam
	{
		get
		{
			return uDZj7lfhNBR;
		}
		set
		{
			if (uDZj7lfhNBR != value)
			{
				uDZj7lfhNBR = value;
				OnPropertyChanged("BotL2Diam");
				BeamBatchItem.DefaultBotAddL2 = $"{BotL2Count}{uDZj7lfhNBR}";
				if (IsBotL2RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 2, bool_39: true);
				}
			}
		}
	}

	public bool IsBotL2RowChecked
	{
		get
		{
			return kI4j7MDmsXa;
		}
		set
		{
			if (kI4j7MDmsXa != value)
			{
				kI4j7MDmsXa = value;
				OnPropertyChanged("IsBotL2RowChecked");
				fLqjWdHA3bl(bool_38: false, 2, value);
			}
		}
	}

	public int BotL3Count
	{
		get
		{
			return UcMj79obWxI;
		}
		set
		{
			if (UcMj79obWxI != value)
			{
				UcMj79obWxI = value;
				OnPropertyChanged("BotL3Count");
				BeamBatchItem.DefaultBotAddL3 = $"{UcMj79obWxI}{BotL3Diam}";
				if (IsBotL3RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 3, bool_39: true);
				}
			}
		}
	}

	public string BotL3Diam
	{
		get
		{
			return NQoj7xURgUn;
		}
		set
		{
			if (NQoj7xURgUn != value)
			{
				NQoj7xURgUn = value;
				OnPropertyChanged("BotL3Diam");
				BeamBatchItem.DefaultBotAddL3 = $"{BotL3Count}{NQoj7xURgUn}";
				if (IsBotL3RowChecked)
				{
					fLqjWdHA3bl(bool_38: false, 3, bool_39: true);
				}
			}
		}
	}

	public bool IsBotL3RowChecked
	{
		get
		{
			return oGmj7mLohjt;
		}
		set
		{
			if (oGmj7mLohjt != value)
			{
				oGmj7mLohjt = value;
				OnPropertyChanged("IsBotL3RowChecked");
				fLqjWdHA3bl(bool_38: false, 3, value);
			}
		}
	}

	public bool ShowBeamDetailPanel
	{
		get
		{
			return lgDj7jT0bDS;
		}
		set
		{
			lgDj7jT0bDS = value;
			OnPropertyChanged("ShowBeamDetailPanel");
		}
	}

	public ICollectionView BatchItemsView
	{
		get
		{
			if (OdRj7NgTZcu == null)
			{
				OdRj7NgTZcu = CollectionViewSource.GetDefaultView(BatchItems);
				OdRj7NgTZcu.Filter = rQwj8nPdi9f;
			}
			return OdRj7NgTZcu;
		}
	}

	public ObservableCollection<PlanColumnItem> ColumnPlanItems
	{
		[CompilerGenerated]
		get
		{
			return ikNj7cKI38P;
		}
		[CompilerGenerated]
		set
		{
			ikNj7cKI38P = value;
		}
	}

	public ObservableCollection<PlanSlabItem> PlanSlabs
	{
		[CompilerGenerated]
		get
		{
			return bYtj7T9uEJo;
		}
		[CompilerGenerated]
		set
		{
			bYtj7T9uEJo = value;
		}
	}

	public bool ShowSlab
	{
		get
		{
			return SnTj733R5iV;
		}
		set
		{
			SnTj733R5iV = value;
			OnPropertyChanged("ShowSlab");
		}
	}

	public List<double> GridXs
	{
		[CompilerGenerated]
		get
		{
			return qU6j7ZSNvwv;
		}
		[CompilerGenerated]
		set
		{
			qU6j7ZSNvwv = value;
		}
	}

	public List<string> GridXNames
	{
		[CompilerGenerated]
		get
		{
			return qYRj7Paiv80;
		}
		[CompilerGenerated]
		set
		{
			qYRj7Paiv80 = value;
		}
	}

	public List<double> GridYs
	{
		[CompilerGenerated]
		get
		{
			return WDJj7RFckye;
		}
		[CompilerGenerated]
		set
		{
			WDJj7RFckye = value;
		}
	}

	public List<string> GridYNames
	{
		[CompilerGenerated]
		get
		{
			return CGAj7JAglAF;
		}
		[CompilerGenerated]
		set
		{
			CGAj7JAglAF = value;
		}
	}

	public ObservableCollection<string> StoryList
	{
		[CompilerGenerated]
		get
		{
			return dkWj7Djm8dI;
		}
		[CompilerGenerated]
		set
		{
			dkWj7Djm8dI = value;
		}
	}

	public bool IsManualScanRequested
	{
		[CompilerGenerated]
		get
		{
			return Kg1j7vBORE5;
		}
		[CompilerGenerated]
		set
		{
			Kg1j7vBORE5 = value;
		}
	}

	public ObservableCollection<string> PlanStoryList
	{
		[CompilerGenerated]
		get
		{
			return pxjj7B3XyjX;
		}
	}

	public string PlanStory
	{
		get
		{
			return a5Bj7GY052A;
		}
		set
		{
			a5Bj7GY052A = value;
			OnPropertyChanged("PlanStory");
			MI9jWzLTFF1();
			System.Windows.Application current = System.Windows.Application.Current;
			object obj;
			if (current != null)
			{
				obj = ((DispatcherObject)current).Dispatcher;
				if (obj != null)
				{
					goto IL_002f;
				}
			}
			else
			{
				obj = null;
			}
			obj = Dispatcher.CurrentDispatcher;
			goto IL_002f;
			IL_002f:
			Dispatcher val = (Dispatcher)obj;
			if (val.CheckAccess())
			{
				PlanBeams.Clear();
				return;
			}
			val.Invoke((Action)(() =>
			{
				PlanBeams.Clear();
			}));
		}
	}

	public ObservableCollection<StoryMapItem> StoryMappings
	{
		[CompilerGenerated]
		get
		{
			return t6Wj7hRHOQv;
		}
	}

	public List<string> RevitLevelNames
	{
		get
		{
			return uKrj7weOqba;
		}
		set
		{
			uKrj7weOqba = value;
			OnPropertyChanged("RevitLevelNames");
		}
	}

	public string SelectedStory
	{
		get
		{
			return awSj76P4a71;
		}
		set
		{
			if (!(awSj76P4a71 != value))
			{
				return;
			}
			awSj76P4a71 = value;
			OnPropertyChanged("SelectedStory");
			if (!string.IsNullOrEmpty(value) && value != "Tất cả")
			{
				PlanStory = value;
				bool flag;
				if (!(flag = cv4j7QCkL0C.TryGetValue(value, out var value2) && value2 != null && value2.Count > 0))
				{
					string text = IFSj5F702kh(value);
					if (!string.IsNullOrEmpty(text) && cv4j7QCkL0C.TryGetValue(text, out var value3) && value3 != null && value3.Count > 0)
					{
						value2 = value3;
						flag = true;
					}
				}
				if (!flag || value2 == null)
				{
					if (IsPlanModeRevit || IsPlanModeCombine)
					{
						RcAj5hFnyx2(BatchBeamRequestId.ScanRevitBeamSpans);
					}
				}
				else
				{
					AT3j8VC6mUg(value2);
				}
			}
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	public string FilterStory
	{
		get
		{
			return qWkj7rwuRxX;
		}
		set
		{
			qWkj7rwuRxX = value;
			OnPropertyChanged("FilterStory");
			jXbj8s0bRCc();
		}
	}

	public string FilterGroupName
	{
		get
		{
			return Vsrj7XESIlq;
		}
		set
		{
			Vsrj7XESIlq = value;
			OnPropertyChanged("FilterGroupName");
			jXbj8s0bRCc();
		}
	}

	public ObservableCollection<string> GroupNameList
	{
		[CompilerGenerated]
		get
		{
			return Wt8j70BFt1P;
		}
		[CompilerGenerated]
		set
		{
			Wt8j70BFt1P = value;
		}
	}

	public string StatusMessage
	{
		get
		{
			return P4Bj7263X1O;
		}
		set
		{
			P4Bj7263X1O = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public string EtabsBeamListInput
	{
		get
		{
			return TZVj7fbnX2C;
		}
		set
		{
			TZVj7fbnX2C = value;
			OnPropertyChanged("EtabsBeamListInput");
		}
	}

	public ObservableCollection<string> EtabsLoadCombos
	{
		[CompilerGenerated]
		get
		{
			return P86j7IXxuql;
		}
		[CompilerGenerated]
		set
		{
			P86j7IXxuql = value;
		}
	}

	public string SelectedUlsCombo
	{
		get
		{
			return P00j7y4mSZ4;
		}
		set
		{
			P00j7y4mSZ4 = value;
			OnPropertyChanged("SelectedUlsCombo");
		}
	}

	public string SelectedSlsCombo
	{
		get
		{
			return TFVj7SlX2jP;
		}
		set
		{
			TFVj7SlX2jP = value;
			OnPropertyChanged("SelectedSlsCombo");
		}
	}

	public string SelectedSlsLongCombo
	{
		get
		{
			return BoEj7WcZGKn;
		}
		set
		{
			BoEj7WcZGKn = value;
			OnPropertyChanged("SelectedSlsLongCombo");
		}
	}

	public ConcreteGrade[] ConcreteGrades => (ConcreteGrade[])Enum.GetValues(typeof(ConcreteGrade));

	public RebarGrade[] RebarGrades => (RebarGrade[])Enum.GetValues(typeof(RebarGrade));

	public bool AutoCheckFlexure
	{
		get
		{
			return wNqj78uD6IJ;
		}
		set
		{
			wNqj78uD6IJ = value;
			OnPropertyChanged("AutoCheckFlexure");
		}
	}

	public bool AutoCheckShear
	{
		get
		{
			return u5Ej75gmiCB;
		}
		set
		{
			u5Ej75gmiCB = value;
			OnPropertyChanged("AutoCheckShear");
		}
	}

	public bool AutoCheckCrack
	{
		get
		{
			return DnVj7uR2TRK;
		}
		set
		{
			DnVj7uR2TRK = value;
			OnPropertyChanged("AutoCheckCrack");
		}
	}

	public bool AutoRebarPopupOpen
	{
		get
		{
			return xibj71jvqvh;
		}
		set
		{
			xibj71jvqvh = value;
			OnPropertyChanged("AutoRebarPopupOpen");
		}
	}

	public int MapMethodIndex
	{
		get
		{
			return CQej77v73D7;
		}
		set
		{
			CQej77v73D7 = value;
			OnPropertyChanged("MapMethodIndex");
		}
	}

	public ObservableCollection<PlanBeamItem> PlanBeams
	{
		[CompilerGenerated]
		get
		{
			return h3Gj7Obn35X;
		}
	}

	public PlanBeamItem SelectedPlanBeam
	{
		get
		{
			return WKuj7qYCCpH;
		}
		set
		{
			WKuj7qYCCpH = value;
			OnPropertyChanged("SelectedPlanBeam");
			OnPropertyChanged("ShowPlanPopup");
		}
	}

	public bool ShowPlanPopup => false;

	public double PopupLeft
	{
		get
		{
			return d2Bj7gjfNR1;
		}
		set
		{
			d2Bj7gjfNR1 = value;
			OnPropertyChanged("PopupLeft");
		}
	}

	public double PopupTop
	{
		get
		{
			return fIpj7aJHxlM;
		}
		set
		{
			fIpj7aJHxlM = value;
			OnPropertyChanged("PopupTop");
		}
	}

	public bool ShowBatchRebarPopup
	{
		get
		{
			return nc0j7KjygZd;
		}
		set
		{
			nc0j7KjygZd = value;
			OnPropertyChanged("ShowBatchRebarPopup");
		}
	}

	public double BatchPopupLeft
	{
		get
		{
			return YXgj7EK8ebQ;
		}
		set
		{
			YXgj7EK8ebQ = value;
			OnPropertyChanged("BatchPopupLeft");
		}
	}

	public double BatchPopupTop
	{
		get
		{
			return DuEj74uGFMe;
		}
		set
		{
			DuEj74uGFMe = value;
			OnPropertyChanged("BatchPopupTop");
		}
	}

	public string BatchTopRebar
	{
		get
		{
			return BK4j7oIdVHM;
		}
		set
		{
			BK4j7oIdVHM = value;
			OnPropertyChanged("BatchTopRebar");
		}
	}

	public string BatchBotRebar
	{
		get
		{
			return uLIj7kC6Fna;
		}
		set
		{
			uLIj7kC6Fna = value;
			OnPropertyChanged("BatchBotRebar");
		}
	}

	public string BatchStirrup
	{
		get
		{
			return Qpoj7ARwG2W;
		}
		set
		{
			Qpoj7ARwG2W = value;
			OnPropertyChanged("BatchStirrup");
		}
	}

	public string ManualGroupName
	{
		get
		{
			return Gq9j7FHVPy9;
		}
		set
		{
			Gq9j7FHVPy9 = value;
			OnPropertyChanged("ManualGroupName");
		}
	}

	public bool IsRebarLayoutView
	{
		get
		{
			return jlgj7YnK0Pq;
		}
		set
		{
			if (jlgj7YnK0Pq != value)
			{
				jlgj7YnK0Pq = value;
				OnPropertyChanged("IsRebarLayoutView");
				OnPropertyChanged("BatchColumnViewButtonText");
			}
		}
	}

	public string BatchColumnViewButtonText
	{
		get
		{
			if (IsRebarLayoutView)
			{
				return "Xem đầy đủ";
			}
			return "Xem bố trí thép";
		}
	}

	public ICommand ApplyBatchRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return RTwj7dRYhqx;
		}
	}

	public ICommand CloseBatchRebarPopupCommand
	{
		[CompilerGenerated]
		get
		{
			return WHVj7p5PJIe;
		}
	}

	public ICommand ViewDetailedDeflectionCommand
	{
		[CompilerGenerated]
		get
		{
			return HsEj7tYCIBc;
		}
	}

	public ICommand ViewDetailedCalculationCommand
	{
		[CompilerGenerated]
		get
		{
			return tsdj7z6Y0Kc;
		}
	}

	public ICommand RecalculateDetailCommand
	{
		[CompilerGenerated]
		get
		{
			return sO4jOVkyKg9;
		}
	}

	public ICollection<string> PendingPushGroups
	{
		[CompilerGenerated]
		get
		{
			return CKOjOn96f7v;
		}
		[CompilerGenerated]
		set
		{
			CKOjOn96f7v = value;
		}
	}

	public ICommand LoadEtabsCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return OmfjOs29src;
		}
	}

	public ICommand CreateBatchFromEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return NbAjOH0V9YP;
		}
	}

	public ICommand CalculateBatchCommand
	{
		[CompilerGenerated]
		get
		{
			return fBrjOURhJty;
		}
	}

	public ICommand OpenRebarConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return t5AjOLAJXab;
		}
	}

	public ICommand OpenGroupConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ESZjOCs3Zgk;
		}
	}

	public ICommand OpenNamingToolCommand
	{
		[CompilerGenerated]
		get
		{
			return rHgjOiHu3fx;
		}
	}

	public ICommand ExportDesignResultCommand
	{
		[CompilerGenerated]
		get
		{
			return rtEjOeGhd4G;
		}
	}

	public ICommand ExportExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return if2jOlGTPvW;
		}
	}

	public ICommand ExportHtmlCommand
	{
		[CompilerGenerated]
		get
		{
			return LIJjOMxkZ1k;
		}
	}

	public ICommand ExportRebarConfigExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return em8jO9Zl1Fx;
		}
	}

	public ICommand ToggleAutoRebarPopupCommand
	{
		[CompilerGenerated]
		get
		{
			return rZFjOxhtkcI;
		}
	}

	public ICommand ToggleBatchColumnViewCommand
	{
		[CompilerGenerated]
		get
		{
			return CB2jOmOqCYS;
		}
	}

	public ICommand AutoRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return bwajOjcF3I7;
		}
	}

	public ICommand ExportDetailCrackCommand
	{
		[CompilerGenerated]
		get
		{
			return vckjONrc4mE;
		}
	}

	public ICommand SaveSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return knjjOcVub1d;
		}
	}

	public ICommand LoadSessionCommand
	{
		[CompilerGenerated]
		get
		{
			return cxsjOTEEpYO;
		}
	}

	public ICommand RefreshPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return m9qjO3CZAAg;
		}
	}

	public ICommand SelectAllMatchedPlanBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return XnZjOZs1bZP;
		}
	}

	public ICommand PushSelectedPlanBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return aHXjOPuDqdO;
		}
	}

	public ICommand MapBeamSpansCommand
	{
		[CompilerGenerated]
		get
		{
			return X5VjORGfaQh;
		}
	}

	public ICommand ApplyManualGroupNameCommand
	{
		[CompilerGenerated]
		get
		{
			return CsYjOJ9yjm1;
		}
	}

	public ICommand ApplyRevitNameAsGroupNameCommand
	{
		[CompilerGenerated]
		get
		{
			return MhxjODfemjP;
		}
	}

	public ICommand SplitEtabsGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return xawjObt89xF;
		}
	}

	public ICommand OpenStoryMappingCommand
	{
		[CompilerGenerated]
		get
		{
			return C8ZjOvOBDD8;
		}
	}

	public ICommand SelectFolderForStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return QhajOBHOBgL;
		}
	}

	public string PlanViewMode
	{
		get
		{
			return vxtjOG1sD7I;
		}
		set
		{
			if (!(vxtjOG1sD7I != value))
			{
				return;
			}
			vxtjOG1sD7I = value;
			OnPropertyChanged("PlanViewMode");
			OnPropertyChanged("IsPlanModeEtabs");
			OnPropertyChanged("IsPlanModeRevit");
			OnPropertyChanged("IsPlanModeCombine");
			if (vxtjOG1sD7I == "REVIT" || vxtjOG1sD7I == "COMBINE")
			{
				BottomDrawerActiveTabIndex = 1;
				if (BeamChainMappingGroups == null || BeamChainMappingGroups.Count == 0)
				{
					RcAj5hFnyx2(BatchBeamRequestId.ScanRevitBeamSpans);
				}
			}
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	public bool IsPlanModeEtabs
	{
		get
		{
			return PlanViewMode == "ETABS";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "ETABS";
			}
		}
	}

	public bool IsPlanModeRevit
	{
		get
		{
			return PlanViewMode == "REVIT";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "REVIT";
			}
		}
	}

	public bool IsPlanModeCombine
	{
		get
		{
			return PlanViewMode == "COMBINE";
		}
		set
		{
			if (value)
			{
				PlanViewMode = "COMBINE";
			}
		}
	}

	public string DisplayViewMode
	{
		get
		{
			return oMZjOh4Prf1;
		}
		set
		{
			if (oMZjOh4Prf1 != value)
			{
				oMZjOh4Prf1 = value;
				OnPropertyChanged("DisplayViewMode");
				OnPropertyChanged("IsViewModePlan");
				OnPropertyChanged("IsViewModeElevation");
				OnPropertyChanged("IsViewMode3D");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool IsViewModePlan
	{
		get
		{
			return DisplayViewMode == "PLAN";
		}
		set
		{
			if (value)
			{
				DisplayViewMode = "PLAN";
			}
		}
	}

	public bool IsViewModeElevation
	{
		get
		{
			return DisplayViewMode == "ELEVATION";
		}
		set
		{
			if (value)
			{
				DisplayViewMode = "ELEVATION";
			}
		}
	}

	public bool IsViewMode3D
	{
		get
		{
			return DisplayViewMode == "3D";
		}
		set
		{
			if (value)
			{
				DisplayViewMode = "3D";
			}
		}
	}

	public ObservableCollection<string> ElevationAxisList => dEKjOwF9Bpx;

	public string SelectedElevationAxis
	{
		get
		{
			return UecjOQvQUAW;
		}
		set
		{
			if (UecjOQvQUAW != value)
			{
				UecjOQvQUAW = value;
				OnPropertyChanged("SelectedElevationAxis");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool ShowJointNodes
	{
		get
		{
			return dBUjO6BnfvR;
		}
		set
		{
			if (dBUjO6BnfvR != value)
			{
				dBUjO6BnfvR = value;
				OnPropertyChanged("ShowJointNodes");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public string ElevationDirection
	{
		get
		{
			return e0FjOrCEN2X;
		}
		set
		{
			if (e0FjOrCEN2X != value)
			{
				e0FjOrCEN2X = value;
				OnPropertyChanged("ElevationDirection");
				OnPropertyChanged("IsElevationDirectionX");
				OnPropertyChanged("IsElevationDirectionY");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool IsElevationDirectionX
	{
		get
		{
			return ElevationDirection == "X";
		}
		set
		{
			if (value)
			{
				ElevationDirection = "X";
			}
		}
	}

	public bool IsElevationDirectionY
	{
		get
		{
			return ElevationDirection == "Y";
		}
		set
		{
			if (value)
			{
				ElevationDirection = "Y";
			}
		}
	}

	public bool ShowAllStoriesIn3D
	{
		get
		{
			return h0kjOXW1ZJe;
		}
		set
		{
			if (h0kjOXW1ZJe != value)
			{
				h0kjOXW1ZJe = value;
				OnPropertyChanged("ShowAllStoriesIn3D");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool ShowRevitIn3D
	{
		get
		{
			return qBjjO0jl9kM;
		}
		set
		{
			if (qBjjO0jl9kM != value)
			{
				qBjjO0jl9kM = value;
				OnPropertyChanged("ShowRevitIn3D");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool ShowEtabsIn3D
	{
		get
		{
			return F4OjO2oDRL0;
		}
		set
		{
			if (F4OjO2oDRL0 != value)
			{
				F4OjO2oDRL0 = value;
				OnPropertyChanged("ShowEtabsIn3D");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public bool ShowColumnsIn3D
	{
		get
		{
			return AOKjOfMhK8L;
		}
		set
		{
			if (AOKjOfMhK8L != value)
			{
				AOKjOfMhK8L = value;
				OnPropertyChanged("ShowColumnsIn3D");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public ObservableCollection<BeamChainMatchRow> BeamChainMappingGroups
	{
		[CompilerGenerated]
		get
		{
			return Q1NjOyiOwox;
		}
	}

	public BeamChainMatchRow SelectedBeamChainMappingGroup
	{
		get
		{
			return FE3jOSmT08q;
		}
		set
		{
			if (FE3jOSmT08q == value)
			{
				return;
			}
			FE3jOSmT08q = value;
			OnPropertyChanged("SelectedBeamChainMappingGroup");
			SelectedChainNodes.Clear();
			SelectedChainSpans.Clear();
			if (value != null)
			{
				foreach (BeamSupportNode node in value.Nodes)
				{
					SelectedChainNodes.Add(node);
				}
				RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW = value.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
				if (tEVBk5Gb89e7Wet6HiBW == null)
				{
					foreach (BeamSpanMatchRow span in value.Spans)
					{
						SelectedChainSpans.Add(span);
					}
				}
				else
				{
					sHDj5uUSRXY(value, tEVBk5Gb89e7Wet6HiBW);
				}
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				if (tEVBk5Gb89e7Wet6HiBW != null && tEVBk5Gb89e7Wet6HiBW.Spans != null)
				{
					foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span2 in tEVBk5Gb89e7Wet6HiBW.Spans)
					{
						if (span2.FemSegments == null)
						{
							continue;
						}
						foreach (HtBeam femSegment in span2.FemSegments)
						{
							if (!string.IsNullOrEmpty(femSegment.Name))
							{
								hashSet.Add(femSegment.Name);
							}
						}
					}
				}
				if (hashSet.Count == 0 && value.Spans != null)
				{
					foreach (BeamSpanMatchRow span3 in value.Spans)
					{
						if (!string.IsNullOrEmpty(span3.FemNames))
						{
							string[] array = span3.FemNames.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string item in array)
							{
								hashSet.Add(item);
							}
						}
					}
				}
				if (hashSet.Count > 0)
				{
					bool flag = false;
					foreach (BeamBatchItem batchItem in BatchItems)
					{
						if (batchItem.IsSelected = hashSet.Contains(batchItem.EtabsName))
						{
							flag = true;
						}
					}
					if (flag)
					{
						RAMjWt8Molr();
					}
				}
			}
			OnPropertyChanged("SelectedChainNodes");
			OnPropertyChanged("SelectedChainSpans");
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	public ObservableCollection<BeamSupportNode> SelectedChainNodes
	{
		[CompilerGenerated]
		get
		{
			return u5QjOW7ymXG;
		}
	}

	public ObservableCollection<BeamSpanMatchRow> SelectedChainSpans
	{
		[CompilerGenerated]
		get
		{
			return v8EjO8cxP45;
		}
	}

	public BeamSpanMatchRow SelectedChainSpan
	{
		get
		{
			return BLnjO5pmIg9;
		}
		set
		{
			if (BLnjO5pmIg9 != value)
			{
				BLnjO5pmIg9 = value;
				OnPropertyChanged("SelectedChainSpan");
				OnPropertyChanged("SelectedBeamSpanMappingResult");
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			}
		}
	}

	public BeamSpanMatchRow SelectedBeamSpanMappingResult
	{
		get
		{
			return BLnjO5pmIg9;
		}
		set
		{
			SelectedChainSpan = value;
		}
	}

	public bool IsMappingDetailNodesActive => UyUjOuPQAvq == "nodes";

	public bool IsMappingDetailSpansActive => UyUjOuPQAvq == "spans";

	public ICommand ScanRevitBeamSpansCommand
	{
		[CompilerGenerated]
		get
		{
			return lwwjO19oURw;
		}
	}

	public ICommand PushMappedRebarToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return xMkjO79KrIF;
		}
	}

	public ICommand ToggleNodeRoleCommand
	{
		[CompilerGenerated]
		get
		{
			return jNrjOORuP5d;
		}
	}

	public ICommand ResetChainTopologyCommand
	{
		[CompilerGenerated]
		get
		{
			return jvdjOq319eo;
		}
	}

	public ICommand SyncTopologyAndPushRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return VsojOgrSLqS;
		}
	}

	public ICommand SelectMappingDetailTabCommand
	{
		[CompilerGenerated]
		get
		{
			return GLtjOaYDC4a;
		}
	}

	public ICommand SyncEtabsSectionToRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return GgCjOK16p0L;
		}
	}

	public ICommand SyncRevitSectionToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return qZDjOEV0JNJ;
		}
	}

	public ICommand ToggleBottomDrawerCommand
	{
		[CompilerGenerated]
		get
		{
			return EkYjO43mOFQ;
		}
	}

	public ICommand ApplySupportPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return AZvjOoMXEFS;
		}
	}

	public ICommand ApplyDynamicSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return d5YjOkNVUMo;
		}
	}

	public ICommand AutoSuggestSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return yBvjOA3Xtyw;
		}
	}

	public ICommand ClearSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return ebWjOFymTdn;
		}
	}

	public ICommand ApplySpanPresetCommand
	{
		[CompilerGenerated]
		get
		{
			return fDijOYjQKoq;
		}
	}

	public ICommand ApplyDynamicSpanCommand
	{
		[CompilerGenerated]
		get
		{
			return OqJjOdINqep;
		}
	}

	public ICommand AutoSuggestSpanCommand
	{
		[CompilerGenerated]
		get
		{
			return GTJjOph0NXX;
		}
	}

	public ICommand ClearSpanCommand
	{
		[CompilerGenerated]
		get
		{
			return bpqjOtIUKh8;
		}
	}

	public int QuickTargetIndex
	{
		get
		{
			return C4ajOzyFaqn;
		}
		set
		{
			C4ajOzyFaqn = value;
			OnPropertyChanged("QuickTargetIndex");
		}
	}

	public int QuickLayerIndex
	{
		get
		{
			return H9cjqVYWyi5;
		}
		set
		{
			H9cjqVYWyi5 = value;
			OnPropertyChanged("QuickLayerIndex");
		}
	}

	public int QuickRebarCount
	{
		get
		{
			return X07jqnlkx8I;
		}
		set
		{
			X07jqnlkx8I = value;
			OnPropertyChanged("QuickRebarCount");
		}
	}

	public string QuickRebarDiam
	{
		get
		{
			return GxijqsuVEij;
		}
		set
		{
			GxijqsuVEij = value;
			OnPropertyChanged("QuickRebarDiam");
		}
	}

	public ObservableCollection<string> QuickTargetList
	{
		[CompilerGenerated]
		get
		{
			return auajqHf2IEP;
		}
	}

	public ObservableCollection<string> QuickLayerList
	{
		[CompilerGenerated]
		get
		{
			return wIfjqUYPBVv;
		}
	}

	public ObservableCollection<int> QuickCountList
	{
		[CompilerGenerated]
		get
		{
			return mn2jqLkUhnY;
		}
	}

	public ObservableCollection<string> QuickDiamList
	{
		[CompilerGenerated]
		get
		{
			return seEjqC15gqw;
		}
	}

	public ICommand ApplyQuickRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return UXGjqiGsZAD;
		}
	}

	public ICommand AutoSuggestQuickRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return SuTjqePCUWd;
		}
	}

	public ICommand ClearQuickRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return uGIjqlBk7Jf;
		}
	}

	public string CustomConfigFolderPath
	{
		get
		{
			return DdGjqjbqBHI;
		}
		set
		{
			DdGjqjbqBHI = value;
			OnPropertyChanged("CustomConfigFolderPath");
		}
	}

	public ICommand SelectConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return LbIjqNha8ic;
		}
	}

	public ObservableCollection<EtabsInstanceItem> EtabsInstances
	{
		[CompilerGenerated]
		get
		{
			return c0LjqcJEUoI;
		}
	}

	public EtabsInstanceItem SelectedEtabsInstance
	{
		get
		{
			return B99jqTHoyX0;
		}
		set
		{
			B99jqTHoyX0 = value;
			OnPropertyChanged("SelectedEtabsInstance");
			if (value != null)
			{
				ConnectedEtabsStatusText = value.Display;
			}
		}
	}

	public ICommand ScanEtabsInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return gqcjq3xjWik;
		}
	}

	public string ConnectedEtabsStatusText
	{
		get
		{
			return Y6pjqZNppaV;
		}
		set
		{
			Y6pjqZNppaV = value;
			OnPropertyChanged("ConnectedEtabsStatusText");
			OnPropertyChanged("HasConnectedEtabs");
		}
	}

	public bool HasConnectedEtabs => !string.IsNullOrEmpty(ConnectedEtabsStatusText);

	public ObservableCollection<SafeProcessInfo> SafeInstances
	{
		[CompilerGenerated]
		get
		{
			return l5fjqPiPVVk;
		}
	}

	public SafeProcessInfo SelectedSafeInstance
	{
		get
		{
			return YSjjqRT8aQr;
		}
		set
		{
			YSjjqRT8aQr = value;
			OnPropertyChanged("SelectedSafeInstance");
		}
	}

	public ICommand ScanSafeInstancesCommand
	{
		[CompilerGenerated]
		get
		{
			return UJYjqJv3Vq4;
		}
	}

	public ICommand ConnectSafeCommand
	{
		[CompilerGenerated]
		get
		{
			return NddjqDJIQTT;
		}
	}

	public ICommand LoadSafeForcesCommand
	{
		[CompilerGenerated]
		get
		{
			return qnFjqb1wj1N;
		}
	}

	public event EventHandler RequestRedrawPlanCanvas
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = wB7j1UMQqoQ;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref wB7j1UMQqoQ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = wB7j1UMQqoQ;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref wB7j1UMQqoQ, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event Action<string> RequestQuickView3D
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = TDcjOI5qe6u;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref TDcjOI5qe6u, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = TDcjOI5qe6u;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref TDcjOI5qe6u, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void SayjWKN2dlY(BeamAnalysisMode beamAnalysisMode_1)
	{
		if (BatchItems.Count <= 0 || AnalysisMode == beamAnalysisMode_1 || !BatchItems.Any((BeamBatchItem item) => item.AnalysisMode != BeamAnalysisMode.None))
		{
			AnalysisMode = beamAnalysisMode_1;
			foreach (BeamBatchItem item in BatchItems.Where((BeamBatchItem item) => item.AnalysisMode == BeamAnalysisMode.None))
			{
				item.AnalysisMode = beamAnalysisMode_1;
			}
			StatusMessage = "Che do tinh: " + AnalysisModeLabel + ".";
		}
		else
		{
			StatusMessage = "Khong the doi che do khi bang dang co du lieu. Hay mo phien moi hoac nap lai noi luc.";
			OnPropertyChanged("IsStandardEtabsMode");
			OnPropertyChanged("IsFoundationEtabsMode");
			OnPropertyChanged("IsFoundationSafeMode");
		}
	}

	private bool WhmjWEn1hxv(bool bool_38, string string_35)
	{
		bool num;
		if (!bool_38)
		{
			if (AnalysisMode == BeamAnalysisMode.StandardEtabs)
			{
				goto IL_0011;
			}
			num = AnalysisMode == BeamAnalysisMode.FoundationEtabs;
		}
		else
		{
			num = AnalysisMode == BeamAnalysisMode.FoundationSafe;
		}
		if (!num)
		{
			string value = (bool_38 ? "Dầm móng - SAFE" : "Dầm thường - ETABS hoặc Dầm móng - ETABS");
			StatusMessage = $"Khong the {string_35}: hay chon che do {value}.";
			System.Windows.MessageBox.Show($"Hãy chọn đúng chế độ {value} trước khi {string_35}.\nThao tác đã dừng để tránh lấy nhầm nguồn nội lực.", "Kiểm tra chế độ tính dầm", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		goto IL_0011;
		IL_0011:
		return true;
	}

	private bool EBNjW47GHDn()
	{
		if (AnalysisMode != BeamAnalysisMode.None)
		{
			if (BatchItems.Any((BeamBatchItem beamBatchItem_1) => beamBatchItem_1.AnalysisMode != AnalysisMode))
			{
				StatusMessage = "Da dung tinh: du lieu trong bang khong cung che do voi lua chon hien tai.";
				System.Windows.MessageBox.Show("Nguồn/chế độ của dữ liệu trong bảng không khớp lựa chọn hiện tại. Hãy nạp lại nội lực trước khi tính toán.", "Dừng tính toán", MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			return true;
		}
		StatusMessage = "Da dung tinh: chua chon che do noi luc.";
		System.Windows.MessageBox.Show("Hãy chọn một trong ba chế độ nội lực trước khi tính toán.", "Chưa chọn chế độ", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		return false;
	}

	private double nKvjWo8xqB8()
	{
		if (!double.TryParse(CdRj1bPpTDf, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !(result >= 1.0) || !(result <= 2.0))
		{
			return 1.1;
		}
		return result;
	}

	public void JShjWkNwbZm(double double_10)
	{
		if (NK3jqB656Ge)
		{
			return;
		}
		NK3jqB656Ge = true;
		try
		{
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				batchItem.Cover = double_10;
				batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
				batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
			}
		}
		finally
		{
			NK3jqB656Ge = false;
		}
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	public void Ld8jWA0sexT()
	{
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
			batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
		}
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	public void kbXjWF0NDGo()
	{
		EffectiveDepthMethod effectiveDepthMethodIndex = (EffectiveDepthMethod)EffectiveDepthMethodIndex;
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			batchItem.DepthMethod = effectiveDepthMethodIndex;
			batchItem.FixedAValue = FixedAValue;
			batchItem.ACalcTop = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedTop, isTop: true, ClearSpacingTop);
			batchItem.ACalcBot = batchItem.CalculateEffectiveCover(batchItem.RebarProvidedBot, isTop: false, ClearSpacingBot);
		}
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	private void BKRjWYNF7OC()
	{
		if (eZ1j145PNca == null)
		{
			return;
		}
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem beamBatchItem_1) => beamBatchItem_1.EtabsName == eZ1j145PNca.EtabsName && beamBatchItem_1.StoryName == eZ1j145PNca.StoryName).ToList();
		if (list.Count < 3)
		{
			return;
		}
		BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem x) => x.Location == "Start");
		BeamBatchItem beamBatchItem2 = list.FirstOrDefault((BeamBatchItem x) => x.Location == "Mid");
		BeamBatchItem beamBatchItem3 = list.FirstOrDefault((BeamBatchItem x) => x.Location == "End");
		if (beamBatchItem == null || beamBatchItem2 == null || beamBatchItem3 == null)
		{
			return;
		}
		DeflectionVM.BeamName = eZ1j145PNca.RevitBeamName;
		DeflectionVM.b = eZ1j145PNca.b;
		DeflectionVM.h = eZ1j145PNca.h;
		DeflectionVM.L = eZ1j145PNca.SpanLength / 1000.0;
		DeflectionVM.abv = eZ1j145PNca.Cover;
		DeflectionVM.a_prime_bv = eZ1j145PNca.Cover;
		DeflectionVM.ConcreteGrade = Input.ConcreteGrade.ToString();
		DeflectionVM.RebarGrade = Input.LongitudinalRebarGrade.ToString();
		double l = DeflectionVM.L;
		double num = l / 6.0;
		double double_ = zlYjusDPnuG(beamBatchItem, bool_38: false);
		double double_2 = zlYjusDPnuG(beamBatchItem2, bool_38: false);
		double double_3 = zlYjusDPnuG(beamBatchItem3, bool_38: false);
		double double_4 = zlYjusDPnuG(beamBatchItem, bool_38: true);
		double double_5 = zlYjusDPnuG(beamBatchItem2, bool_38: true);
		double double_6 = zlYjusDPnuG(beamBatchItem3, bool_38: true);
		double[] m3_7Points_Sls = beamBatchItem.M3_7Points_Sls;
		double[] m3_7Points_Long = beamBatchItem.M3_7Points_Long;
		for (int num2 = 0; num2 < 7; num2++)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			num3 = ((m3_7Points_Sls == null || m3_7Points_Sls.Length != 7) ? Math.Round(BuijunIYd14((double)num2 * num, l, double_, double_2, double_3), 2) : Math.Round(m3_7Points_Sls[num2], 2));
			num4 = ((m3_7Points_Long != null && m3_7Points_Long.Length == 7) ? Math.Round(m3_7Points_Long[num2], 2) : Math.Round(BuijunIYd14((double)num2 * num, l, double_4, double_5, double_6), 2));
			DeflectionVM.Points[num2].M1 = num3;
			DeflectionVM.Points[num2].M2 = num4;
			BeamBatchItem beamBatchItem4 = beamBatchItem2;
			if (num2 > 1)
			{
				if (num2 >= 5)
				{
					beamBatchItem4 = beamBatchItem3;
				}
			}
			else
			{
				beamBatchItem4 = beamBatchItem;
			}
			DeflectionVM.Points[num2].TopRebar = beamBatchItem4.RebarProvidedTop ?? "";
			DeflectionVM.Points[num2].BotRebar = beamBatchItem4.RebarProvidedBot ?? "";
		}
	}

	private void fLqjWdHA3bl(bool bool_38, int int_14, bool bool_39)
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		string text = "";
		if (bool_39)
		{
			if (!bool_38)
			{
				if (int_14 != 1)
				{
					if (int_14 != 2)
					{
						if (int_14 == 3)
						{
							text = $"{BotL3Count}{BotL3Diam}";
						}
					}
					else
					{
						text = $"{BotL2Count}{BotL2Diam}";
					}
				}
				else
				{
					text = $"{BotL1Count}{BotL1Diam}";
				}
			}
			else if (int_14 != 1)
			{
				if (int_14 != 2)
				{
					if (int_14 == 3)
					{
						text = $"{TopL3Count}{TopL3Diam}";
					}
				}
				else
				{
					text = $"{TopL2Count}{TopL2Diam}";
				}
			}
			else
			{
				text = $"{TopL1Count}{TopL1Diam}";
			}
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (!bool_38)
			{
				switch (int_14)
				{
				case 3:
					if (selectedBeamSpan.MidItem != null)
					{
						selectedBeamSpan.MidItem.BotAddL3 = text;
					}
					if (!bool_39 && selectedBeamSpan.StartItem != null)
					{
						selectedBeamSpan.StartItem.BotAddL3 = "";
					}
					if (!bool_39 && selectedBeamSpan.EndItem != null)
					{
						selectedBeamSpan.EndItem.BotAddL3 = "";
					}
					break;
				case 1:
					if (selectedBeamSpan.MidItem != null)
					{
						selectedBeamSpan.MidItem.BotAddL1 = text;
					}
					if (!bool_39 && selectedBeamSpan.StartItem != null)
					{
						selectedBeamSpan.StartItem.BotAddL1 = "";
					}
					if (!bool_39 && selectedBeamSpan.EndItem != null)
					{
						selectedBeamSpan.EndItem.BotAddL1 = "";
					}
					break;
				case 2:
					if (selectedBeamSpan.MidItem != null)
					{
						selectedBeamSpan.MidItem.BotAddL2 = text;
					}
					if (!bool_39 && selectedBeamSpan.StartItem != null)
					{
						selectedBeamSpan.StartItem.BotAddL2 = "";
					}
					if (!bool_39 && selectedBeamSpan.EndItem != null)
					{
						selectedBeamSpan.EndItem.BotAddL2 = "";
					}
					break;
				}
				continue;
			}
			switch (int_14)
			{
			case 1:
				if (selectedBeamSpan.StartItem != null)
				{
					selectedBeamSpan.StartItem.TopAddL1 = text;
				}
				if (selectedBeamSpan.EndItem != null)
				{
					selectedBeamSpan.EndItem.TopAddL1 = text;
				}
				if (!bool_39 && selectedBeamSpan.MidItem != null)
				{
					selectedBeamSpan.MidItem.TopAddL1 = "";
				}
				break;
			case 3:
				if (selectedBeamSpan.StartItem != null)
				{
					selectedBeamSpan.StartItem.TopAddL3 = text;
				}
				if (selectedBeamSpan.EndItem != null)
				{
					selectedBeamSpan.EndItem.TopAddL3 = text;
				}
				if (!bool_39 && selectedBeamSpan.MidItem != null)
				{
					selectedBeamSpan.MidItem.TopAddL3 = "";
				}
				break;
			case 2:
				if (selectedBeamSpan.StartItem != null)
				{
					selectedBeamSpan.StartItem.TopAddL2 = text;
				}
				if (selectedBeamSpan.EndItem != null)
				{
					selectedBeamSpan.EndItem.TopAddL2 = text;
				}
				if (!bool_39 && selectedBeamSpan.MidItem != null)
				{
					selectedBeamSpan.MidItem.TopAddL2 = "";
				}
				break;
			}
		}
		wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
	}

	private void sG8jWpOePAh()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			jZTj1tPjg5i = false;
			twIj7n1BlIK = false;
			Srrj7U8Mswv = false;
			du6j7iQY1P4 = false;
			kI4j7MDmsXa = false;
			oGmj7mLohjt = false;
		}
		else
		{
			jZTj1tPjg5i = SelectedBeamSpans.Any((BeamSpanSummaryRow s) =>
			{
				BeamBatchItem startItem = s.StartItem;
				return (startItem != null && startItem.HasTopAddL1) || (s.EndItem?.HasTopAddL1 ?? false);
			});
			twIj7n1BlIK = SelectedBeamSpans.Any((BeamSpanSummaryRow s) =>
			{
				BeamBatchItem startItem = s.StartItem;
				return (startItem != null && startItem.HasTopAddL2) || (s.EndItem?.HasTopAddL2 ?? false);
			});
			Srrj7U8Mswv = SelectedBeamSpans.Any((BeamSpanSummaryRow s) =>
			{
				BeamBatchItem startItem = s.StartItem;
				return (startItem != null && startItem.HasTopAddL3) || (s.EndItem?.HasTopAddL3 ?? false);
			});
			du6j7iQY1P4 = SelectedBeamSpans.Any((BeamSpanSummaryRow s) => s.MidItem?.HasBotAddL1 ?? false);
			kI4j7MDmsXa = SelectedBeamSpans.Any((BeamSpanSummaryRow s) => s.MidItem?.HasBotAddL2 ?? false);
			oGmj7mLohjt = SelectedBeamSpans.Any((BeamSpanSummaryRow s) => s.MidItem?.HasBotAddL3 ?? false);
		}
		OnPropertyChanged("IsTopL1RowChecked");
		OnPropertyChanged("IsTopL2RowChecked");
		OnPropertyChanged("IsTopL3RowChecked");
		OnPropertyChanged("IsBotL1RowChecked");
		OnPropertyChanged("IsBotL2RowChecked");
		OnPropertyChanged("IsBotL3RowChecked");
	}

	public void RAMjWt8Molr()
	{
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem b) => b.IsSelected).ToList();
		if (list.Count == 0)
		{
			ShowBeamDetailPanel = false;
			SelectedBeamSpans.Clear();
			return;
		}
		List<BeamBatchItem> list2;
		if (list.Select((BeamBatchItem b) => b.EtabsName).Distinct().ToList()
			.Count != 1)
		{
			list2 = list;
		}
		else
		{
			BeamBatchItem mn6BuEM11Qv = list.First();
			list2 = ((!string.IsNullOrEmpty(mn6BuEM11Qv.GroupName)) ? BatchItems.Where((BeamBatchItem b) => b.GroupName == mn6BuEM11Qv.GroupName && b.StoryName == mn6BuEM11Qv.StoryName).ToList() : list);
		}
		if ((from b in list2
			where !string.IsNullOrEmpty(b.GroupName)
			select b.GroupName).Distinct().ToList().Count != 1)
		{
			goto IL_005c;
		}
		List<List<string>> source = BeamDesignToRevitMapper.hC5j24mFAQZ(list2);
		BeamBatchItem aUUBuoBa6m0 = list.FirstOrDefault();
		object obj;
		if (aUUBuoBa6m0 == null)
		{
			obj = null;
		}
		else
		{
			obj = source.FirstOrDefault((List<string> c) => c.Contains(aUUBuoBa6m0.EtabsName));
			if (obj != null)
			{
				goto IL_0321;
			}
		}
		obj = source.OrderByDescending((List<string> c) => c.Count).FirstOrDefault();
		goto IL_0321;
		IL_005c:
		List<IGrouping<string, BeamBatchItem>> list3 = (from b in list2
			group b by b.EtabsName into g
			select new
			{
				Group = g,
				MidX = g.Average((BeamBatchItem b) => (b.X1 + b.X2) / 2.0),
				MidY = g.Average((BeamBatchItem b) => (b.Y1 + b.Y2) / 2.0)
			} into s
			orderby s.MidY, s.MidX
			select s.Group).ToList();
		SelectedBeamSpans.Clear();
		int num = 1;
		foreach (IGrouping<string, BeamBatchItem> item in list3)
		{
			BeamBatchItem beamBatchItem = item.FirstOrDefault((BeamBatchItem x) => x.Location == "Start");
			BeamBatchItem beamBatchItem2 = item.FirstOrDefault((BeamBatchItem x) => x.Location == "Mid");
			BeamBatchItem beamBatchItem3 = item.FirstOrDefault((BeamBatchItem x) => x.Location == "End");
			BeamBatchItem beamBatchItem4 = beamBatchItem ?? beamBatchItem2 ?? beamBatchItem3;
			if (beamBatchItem4 != null)
			{
				string value;
				if (string.IsNullOrEmpty(beamBatchItem4.GroupName))
				{
					value = (string.IsNullOrEmpty(beamBatchItem4.RevitBeamName) ? ("ID " + beamBatchItem4.EtabsName) : beamBatchItem4.RevitBeamName);
				}
				else
				{
					value = beamBatchItem4.GroupName;
				}
				SelectedBeamSpans.Add(new BeamSpanSummaryRow
				{
					SpanHeader = $"{value} (Nhịp {num}): {beamBatchItem4.b}x{beamBatchItem4.h}, L={Math.Round(beamBatchItem4.SpanLength)}",
					StartItem = beamBatchItem,
					MidItem = beamBatchItem2,
					EndItem = beamBatchItem3
				});
				num++;
			}
		}
		if (SelectedBeamSpans != null)
		{
			foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
			{
				I7Zj84f2Tdy(selectedBeamSpan);
			}
		}
		ShowBeamDetailPanel = SelectedBeamSpans.Count > 0;
		sG8jWpOePAh();
		return;
		IL_0321:
		List<string> list4 = (List<string>)obj;
		if (list4 != null && list4.Count > 0)
		{
			HashSet<string> U5HBuAN6Ast = new HashSet<string>(list4);
			list2 = list2.Where((BeamBatchItem b) => U5HBuAN6Ast.Contains(b.EtabsName)).ToList();
		}
		goto IL_005c;
	}

	public void MI9jWzLTFF1()
	{
		if (string.IsNullOrEmpty(PlanStory))
		{
			return;
		}
		try
		{
			new _003C_003Ec__DisplayClass378_0();
			if (string.IsNullOrEmpty(DdGjqjbqBHI))
			{
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				DdGjqjbqBHI = beamDetailingSettings.ConfigFolderPath;
				OnPropertyChanged("CustomConfigFolderPath");
			}
		}
		catch
		{
		}
	}

	public void AT3j8VC6mUg(List<BeamChainMatchRow> list_7)
	{
		_003C_003Ec__DisplayClass384_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass384_0();
		CS_0024_003C_003E8__locals11.WYeBupn61JZ = this;
		CS_0024_003C_003E8__locals11.uYEButPGw7h = list_7;
		System.Windows.Application current = System.Windows.Application.Current;
		object obj;
		if (current != null)
		{
			obj = ((DispatcherObject)current).Dispatcher;
			if (obj != null)
			{
				goto IL_0024;
			}
		}
		else
		{
			obj = null;
		}
		obj = Dispatcher.CurrentDispatcher;
		goto IL_0024;
		IL_0024:
		Dispatcher val = (Dispatcher)obj;
		if (!val.CheckAccess())
		{
			val.Invoke((Action)(() =>
			{
				CS_0024_003C_003E8__locals11.WYeBupn61JZ.BeamChainMappingGroups.Clear();
				if (CS_0024_003C_003E8__locals11.uYEButPGw7h != null)
				{
					foreach (BeamChainMatchRow item in CS_0024_003C_003E8__locals11.uYEButPGw7h)
					{
						CS_0024_003C_003E8__locals11.WYeBupn61JZ.BeamChainMappingGroups.Add(item);
					}
				}
				if (CS_0024_003C_003E8__locals11.WYeBupn61JZ.BeamChainMappingGroups.Count > 0)
				{
					CS_0024_003C_003E8__locals11.WYeBupn61JZ.SelectedBeamChainMappingGroup = CS_0024_003C_003E8__locals11.WYeBupn61JZ.BeamChainMappingGroups[0];
				}
				CS_0024_003C_003E8__locals11.WYeBupn61JZ.OnPropertyChanged("BeamChainMappingGroups");
			}));
		}
		else
		{
			CS_0024_003C_003E8__locals11.bI0Bud2Simu();
		}
	}

	private bool rQwj8nPdi9f(object object_1)
	{
		if (!(object_1 is BeamBatchItem beamBatchItem))
		{
			return false;
		}
		if (string.IsNullOrEmpty(FilterStory) || !(FilterStory != "Tất cả") || oeHj5dgLJPh(beamBatchItem.StoryName, FilterStory))
		{
			if (string.IsNullOrEmpty(FilterGroupName) || !(FilterGroupName != "Tất cả") || !(beamBatchItem.GroupName != FilterGroupName))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private void jXbj8s0bRCc()
	{
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	public void DlIj8HLppSh()
	{
		string filterGroupName = FilterGroupName;
		GroupNameList.Clear();
		GroupNameList.Add("Tất cả");
		foreach (string item in (from n in (from b in BatchItems
				where !string.IsNullOrEmpty(b.GroupName)
				select b.GroupName).Distinct()
			orderby n
			select n).ToList())
		{
			GroupNameList.Add(item);
		}
		FilterGroupName = ((!GroupNameList.Contains(filterGroupName)) ? "Tất cả" : filterGroupName);
	}

	public void cgfj8UbQxXo()
	{
		System.Windows.Application current = System.Windows.Application.Current;
		object obj;
		if (current == null)
		{
			obj = null;
		}
		else
		{
			obj = ((DispatcherObject)current).Dispatcher;
			if (obj != null)
			{
				goto IL_0010;
			}
		}
		obj = Dispatcher.CurrentDispatcher;
		goto IL_0010;
		IL_0010:
		Dispatcher val = (Dispatcher)obj;
		if (val.CheckAccess())
		{
			yTTjuU7DKf9();
			return;
		}
		val.Invoke((Action)(() =>
		{
			string selectedElevationAxis = SelectedElevationAxis;
			List<string> list = new List<string> { "(Dầm đang chọn)", "(Tất cả - X-Z)", "(Tất cả - Y-Z)" };
			if (nsEj1no8fjg != null)
			{
				try
				{
					foreach (Grid item5 in (from Grid g in new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(Grid))
						where g.Curve is Line
						orderby g.Name
						select g).ToList())
					{
						string item = "Trục " + item5.Name;
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				catch
				{
				}
			}
			if (GridXNames != null && GridXNames.Count > 0)
			{
				foreach (string gridXName in GridXNames)
				{
					string item2 = "Trục " + gridXName;
					if (!list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			if (GridYNames != null && GridYNames.Count > 0)
			{
				foreach (string gridYName in GridYNames)
				{
					string item3 = "Trục " + gridYName;
					if (!list.Contains(item3))
					{
						list.Add(item3);
					}
				}
			}
			if (BeamChainMappingGroups != null && BeamChainMappingGroups.Count > 0)
			{
				foreach (BeamChainMatchRow beamChainMappingGroup in BeamChainMappingGroups)
				{
					string item4 = "Khung " + beamChainMappingGroup.ChainName;
					if (!list.Contains(item4))
					{
						list.Add(item4);
					}
				}
			}
			dEKjOwF9Bpx.Clear();
			foreach (string item6 in list)
			{
				dEKjOwF9Bpx.Add(item6);
			}
			if (string.IsNullOrEmpty(selectedElevationAxis) || !dEKjOwF9Bpx.Contains(selectedElevationAxis))
			{
				SelectedElevationAxis = dEKjOwF9Bpx.FirstOrDefault((string x) => x.StartsWith("Trục")) ?? "(Dầm đang chọn)";
			}
			else
			{
				SelectedElevationAxis = selectedElevationAxis;
			}
			OnPropertyChanged("ElevationAxisList");
		}));
	}

	public void dfDj8LgZuKt(string string_35)
	{
		TDcjOI5qe6u?.Invoke(string_35);
	}

	public TinhDamTCVNViewModel(UIDocument uidocument_1 = null)
	{
		Input.PropertyChanged += f4Fj5Lwfk4H;
		if (uidocument_1 != null)
		{
			gMsj1VbO2xT = uidocument_1;
			nsEj1no8fjg = uidocument_1.Document;
		}
		njSj1s5ZDqq = new TinhDamTCVNHandler(this);
		YnUj1H1NTte = ExternalEvent.Create(njSj1s5ZDqq);
		AppDomain.CurrentDomain.AssemblyResolve += euhj52RiJPM;
		OmfjOs29src = new RelayCommand(Op5j8GmYmwy);
		NbAjOH0V9YP = new RelayCommand(mi3j8wKxTI3, (object object_1) => EtabsLoadCombos.Count > 0);
		fBrjOURhJty = new RelayCommand(hUMj5NBujn2, (object object_1) => BatchItems.Count > 0);
		t5AjOLAJXab = new RelayCommand(Fk5j8Z7kEGW);
		ESZjOCs3Zgk = new RelayCommand(cj5j8vFbCeF);
		rHgjOiHu3fx = new RelayCommand(nxjj8RUucPZ);
		knjjOcVub1d = new RelayCommand(I6jj8xWXRO5, (object object_1) => BatchItems.Count > 0);
		cxsjOTEEpYO = new RelayCommand(p1Lj8mdySGh);
		rtEjOeGhd4G = new RelayCommand(V8Vj5RjsYF6, (object object_1) => BatchItems.Count > 0);
		if2jOlGTPvW = new RelayCommand(Onij8NQTcpy, (object object_1) => BatchItems.Count > 0);
		LIJjOMxkZ1k = new RelayCommand(R09j8jxw1hm, (object object_1) => BatchItems.Count > 0);
		em8jO9Zl1Fx = new RelayCommand(ML8j8cwi5Ox, (object object_1) => BatchItems.Count > 0);
		vckjONrc4mE = new RelayCommand(Hooj83930uO, (object object_1) => SelectedBatchItem != null);
		rZFjOxhtkcI = new RelayCommand((object object_1) =>
		{
			AutoRebarPopupOpen = !AutoRebarPopupOpen;
		});
		CB2jOmOqCYS = new RelayCommand((object object_1) =>
		{
			IsRebarLayoutView = !IsRebarLayoutView;
		});
		bwajOjcF3I7 = new RelayCommand(nCPj8PEs37p, (object object_1) => BatchItems.Count > 0);
		HsEj7tYCIBc = new RelayCommand(QThj8oGMiVw);
		tsdj7z6Y0Kc = new RelayCommand(kMtj8kilTpI);
		sO4jOVkyKg9 = new RelayCommand((object object_1) =>
		{
			if (SelectedSpanForDetail != null)
			{
				FaNj8ApmCFB(SelectedSpanForDetail);
				I7Zj84f2Tdy(SelectedSpanForDetail);
				Vksj5iFqYqb(SelectedSpanForDetail);
			}
		}, (object object_1) => SelectedSpanForDetail != null);
		gqcjq3xjWik = new RelayCommand(qjMj5eW6Xql);
		qjMj5eW6Xql(null);
		UJYjqJv3Vq4 = new RelayCommand(AS8j5lTUamC);
		NddjqDJIQTT = new RelayCommand(oTvj5Mt1JDh);
		qnFjqb1wj1N = new RelayCommand(Qg1j5xcpkaq);
		m9qjO3CZAAg = new RelayCommand((object object_1) =>
		{
			IsManualScanRequested = true;
			RcAj5hFnyx2(BatchBeamRequestId.RefreshPlanCanvas);
		}, (object object_1) => BatchItems.Count > 0);
		XnZjOZs1bZP = new RelayCommand((object object_1) =>
		{
			w28j5wc7gaC();
		});
		aHXjOPuDqdO = new RelayCommand((object object_1) =>
		{
			RcAj5hFnyx2(BatchBeamRequestId.PushDesignToRevit);
		}, (object object_1) => PlanBeams.Any((PlanBeamItem b) => b.IsSelected && b.CanPush));
		X5VjORGfaQh = new RelayCommand((object object_1) =>
		{
			CkRj5r6h05Q(object_1);
		});
		RTwj7dRYhqx = new RelayCommand(pIKj8MnK9ph);
		WHVj7p5PJIe = new RelayCommand((object object_1) =>
		{
			ShowBatchRebarPopup = false;
		});
		CsYjOJ9yjm1 = new RelayCommand(p2Bj8ilY9Iq, (object object_1) => BatchItems.Count > 0);
		MhxjODfemjP = new RelayCommand(CgOj8eA2FW6, (object object_1) => BatchItems.Count > 0);
		xawjObt89xF = new RelayCommand(s9sj8lcc9UM);
		C8ZjOvOBDD8 = new RelayCommand(jaNj8DHP2Ed, (object object_1) => BatchItems.Count > 0);
		QhajOBHOBgL = new RelayCommand(o12j8JQhV6M);
		GLtjOaYDC4a = new RelayCommand((object object_1) =>
		{
			object obj2;
			if (object_1 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = object_1.ToString();
				if (obj2 != null)
				{
					goto IL_0017;
				}
			}
			obj2 = "nodes";
			goto IL_0017;
			IL_0017:
			UyUjOuPQAvq = (string)obj2;
			OnPropertyChanged("IsMappingDetailNodesActive");
			OnPropertyChanged("IsMappingDetailSpansActive");
		});
		jNrjOORuP5d = new RelayCommand((object object_1) =>
		{
			cpBj57hsqOt(object_1 as BeamSupportNode);
		});
		jvdjOq319eo = new RelayCommand((object object_1) =>
		{
			FZBj5On4gJJ();
		}, (object object_1) => SelectedBeamChainMappingGroup != null);
		VsojOgrSLqS = new RelayCommand((object object_1) =>
		{
			R0Zj5gUwmad();
		}, (object object_1) => SelectedBeamChainMappingGroup != null);
		lwwjO19oURw = new RelayCommand((object object_1) =>
		{
			yAmjqmySNax = true;
			if (!string.IsNullOrEmpty((!string.IsNullOrEmpty(SelectedStory) && SelectedStory != "Tất cả") ? SelectedStory : PlanStory))
			{
				cv4j7QCkL0C.Clear();
			}
			RcAj5hFnyx2(BatchBeamRequestId.ScanRevitBeamSpans);
		});
		xMkjO79KrIF = new RelayCommand((object object_1) =>
		{
			RcAj5hFnyx2(BatchBeamRequestId.PushMappedRebarToRevit);
		}, (object object_1) => BeamChainMappingGroups.Count > 0);
		GgCjOK16p0L = new RelayCommand((object object_1) =>
		{
			fbRj5KibsYh(object_1);
		});
		EkYjO43mOFQ = new RelayCommand((object object_1) =>
		{
			IsBottomDrawerExpanded = !IsBottomDrawerExpanded;
		});
		AZvjOoMXEFS = new RelayCommand((object object_1) =>
		{
			nIaj8fNkfjw(object_1?.ToString());
		});
		d5YjOkNVUMo = new RelayCommand((object object_1) =>
		{
			if (int.TryParse(object_1?.ToString(), out var result))
			{
				PKOj8I08dH6(result);
			}
		});
		yBvjOA3Xtyw = new RelayCommand((object object_1) =>
		{
			ymej8yyQxML();
		});
		ebWjOFymTdn = new RelayCommand((object object_1) =>
		{
			YuRj8WfLmw6();
		});
		fDijOYjQKoq = new RelayCommand((object object_1) =>
		{
			MSoj88X9FE3(object_1?.ToString());
		});
		OqJjOdINqep = new RelayCommand((object object_1) =>
		{
			string text = object_1?.ToString();
			int result;
			if (text == "1,-1")
			{
				QLxj85gQgb5(1, -1);
			}
			else if (int.TryParse(text, out result))
			{
				QLxj85gQgb5(result, 0);
			}
		});
		GTJjOph0NXX = new RelayCommand((object object_1) =>
		{
			sjdj8uWDy9w();
		});
		bpqjOtIUKh8 = new RelayCommand((object object_1) =>
		{
			Lpgj87Qw79F();
		});
		UXGjqiGsZAD = new RelayCommand((object object_1) =>
		{
			JxHj8OAAnOo();
		});
		SuTjqePCUWd = new RelayCommand((object object_1) =>
		{
			yyqj8gJ8j79();
		});
		uGIjqlBk7Jf = new RelayCommand((object object_1) =>
		{
			LVdj8q9E9Bj();
		});
		try
		{
			BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
			DdGjqjbqBHI = beamDetailingSettings.ConfigFolderPath;
			if (beamDetailingSettings.StoryMappings != null && beamDetailingSettings.StoryMappings.Count > 0)
			{
				StoryMappings.Clear();
				foreach (StoryMapItem storyMapping in beamDetailingSettings.StoryMappings)
				{
					StoryMappings.Add(storyMapping);
				}
			}
		}
		catch
		{
		}
		LbIjqNha8ic = new RelayCommand(Gt9j8CKF37U);
		DeflectionVM.OnCalculated = (double double_10, double double_11, bool bool_38) =>
		{
			if (SelectedSpanForDetail != null)
			{
				SelectedSpanForDetail.Deflection = double_10;
				SelectedSpanForDetail.DeflectionLimit = double_11;
				SelectedSpanForDetail.IsPassDeflection = bool_38;
			}
		};
		fHqj5Imoh44();
		cgfj8UbQxXo();
		AnalysisMode = BeamAnalysisMode.StandardEtabs;
	}

	private void Gt9j8CKF37U(object object_1)
	{
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chọn thư mục lưu cấu hình dầm (.beamcfg)";
			folderBrowserDialog.ShowNewFolderButton = true;
			if (!string.IsNullOrEmpty(CustomConfigFolderPath) && Directory.Exists(CustomConfigFolderPath))
			{
				folderBrowserDialog.SelectedPath = CustomConfigFolderPath;
			}
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				CustomConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				beamDetailingSettings.ConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi chọn thư mục: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void p2Bj8ilY9Iq(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(ManualGroupName))
		{
			List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem beamBatchItem) => beamBatchItem.IsSelected).ToList();
			if (list.Count == 0)
			{
				System.Windows.MessageBox.Show("Vui long chon dam tren mat bang truoc!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			var list2 = list.Select((BeamBatchItem beamBatchItem) => new { beamBatchItem.EtabsName, beamBatchItem.StoryName }).Distinct().ToList();
			foreach (var b in list2)
			{
				foreach (BeamBatchItem item in BatchItems.Where((BeamBatchItem item) => item.EtabsName == b.EtabsName && item.StoryName == b.StoryName).ToList())
				{
					item.GroupName = ManualGroupName.Trim();
					item.GroupDetailName = ManualGroupName.Trim();
				}
			}
			Dictionary<string, int> EhNB1V6pf0o = new Dictionary<string, int>
			{
				{ "Start", 0 },
				{ "Mid", 1 },
				{ "End", 2 }
			};
			List<BeamBatchItem> list3 = (from i in BatchItems
				orderby i.GroupName ?? "", i.EtabsName, (!EhNB1V6pf0o.ContainsKey(i.Location)) ? 9 : EhNB1V6pf0o[i.Location]
				select i).ToList();
			BatchItems.Clear();
			foreach (BeamBatchItem item2 in list3)
			{
				BatchItems.Add(item2);
			}
			YeIj86mNTGH();
			DlIj8HLppSh();
			jXbj8s0bRCc();
			OnPropertyChanged("ShowGroupName");
			StatusMessage = $"Da dat ten nhom thu cong '{ManualGroupName.Trim()}' cho {list2.Count} dam.";
		}
		else
		{
			System.Windows.MessageBox.Show("Vui long nhap ten nhom!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void CgOj8eA2FW6(object object_1)
	{
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem beamBatchItem) => beamBatchItem.IsSelected).ToList();
		if (list.Count == 0)
		{
			if (System.Windows.MessageBox.Show("Bạn chưa chọn dầm nào. Bạn có muốn đặt tên nhóm theo tên dầm Revit cho TOÀN BỘ các dầm trên mặt bằng không?", "Đồng bộ tên Revit", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			list = BatchItems.ToList();
		}
		var list2 = (from beamBatchItem in list
			where !string.IsNullOrEmpty(beamBatchItem.RevitBeamName)
			select new { beamBatchItem.EtabsName, beamBatchItem.StoryName, beamBatchItem.RevitBeamName }).Distinct().ToList();
		if (list2.Count == 0)
		{
			System.Windows.MessageBox.Show("Không tìm thấy dầm nào có tên Revit (Mark/Label) hợp lệ để đồng bộ!", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		foreach (var b in list2)
		{
			foreach (BeamBatchItem item in BatchItems.Where((BeamBatchItem item) => item.EtabsName == b.EtabsName && item.StoryName == b.StoryName).ToList())
			{
				item.GroupName = b.RevitBeamName.Trim();
				item.GroupDetailName = b.RevitBeamName.Trim();
			}
		}
		Dictionary<string, int> kCTB1H6HMBU = new Dictionary<string, int>
		{
			{ "Start", 0 },
			{ "Mid", 1 },
			{ "End", 2 }
		};
		List<BeamBatchItem> list3 = (from i in BatchItems
			orderby i.GroupName ?? "", i.EtabsName, kCTB1H6HMBU.ContainsKey(i.Location) ? kCTB1H6HMBU[i.Location] : 9
			select i).ToList();
		BatchItems.Clear();
		foreach (BeamBatchItem item2 in list3)
		{
			BatchItems.Add(item2);
		}
		YeIj86mNTGH();
		DlIj8HLppSh();
		jXbj8s0bRCc();
		OnPropertyChanged("ShowGroupName");
		StatusMessage = $"Đã đồng bộ tên nhóm theo Revit cho {list2.Count} dầm.";
	}

	private void s9sj8lcc9UM(object object_1)
	{
		if (!(object_1 is PlanBeamSpanDetail planBeamSpanDetail) || SelectedPlanBeam == null)
		{
			return;
		}
		string oOWB1CEPxol = SelectedPlanBeam.EtabsGroupName;
		string vSdB1iPJrr1 = SelectedPlanBeam.StoryName;
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem b) => string.Equals(b.GroupName, oOWB1CEPxol, StringComparison.OrdinalIgnoreCase) && string.Equals(b.StoryName, vSdB1iPJrr1, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<string> ienumerable_ = (from b in list
			select b.EtabsName into n
			where !string.IsNullOrEmpty(n)
			select n).Distinct().ToList();
		List<string> list2 = BeamGroupSpatialSorter.pmujwoMY94D(list, ienumerable_);
		int num = list2.IndexOf(planBeamSpanDetail.EtabsFrameName);
		if (num > 0)
		{
			List<string> list3 = list2.Take(num).ToList();
			List<string> list4 = list2.Skip(num).ToList();
			string text = oOWB1CEPxol + "a";
			string text2 = oOWB1CEPxol + "b";
			foreach (BeamBatchItem item in list)
			{
				if (list3.Contains(item.EtabsName))
				{
					item.GroupName = text;
					item.GroupDetailName = item.GroupDetailName.Replace(oOWB1CEPxol, text);
				}
				else if (list4.Contains(item.EtabsName))
				{
					item.GroupName = text2;
					item.GroupDetailName = item.GroupDetailName.Replace(oOWB1CEPxol, text2);
				}
			}
			RcAj5hFnyx2(BatchBeamRequestId.RefreshPlanCanvas);
			StatusMessage = $"Da tach nhom '{oOWB1CEPxol}' tai frame '{planBeamSpanDetail.EtabsFrameName}' thanh '{text}' va '{text2}'.";
		}
		else
		{
			System.Windows.MessageBox.Show("Khong the tach tai nhip dau tien hoac khong tim thay nhip!", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void pIKj8MnK9ph(object object_1)
	{
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem b) => b.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamBatchItem item in list)
		{
			if (!string.IsNullOrEmpty(BatchTopRebar))
			{
				item.RebarProvidedTop = BatchTopRebar;
			}
			if (!string.IsNullOrEmpty(BatchBotRebar))
			{
				item.RebarProvidedBot = BatchBotRebar;
			}
			if (!string.IsNullOrEmpty(BatchStirrup))
			{
				item.StirrupProvided = BatchStirrup;
			}
			item.RecalculateACalc();
			item.AsProvidedTopArea = BeamBatchItem.ParseRebarArea(item.RebarProvidedTop);
			item.AsProvidedBotArea = BeamBatchItem.ParseRebarArea(item.RebarProvidedBot);
			item.EvaluatePassFail();
			VNaj5HG7ZCg(item);
		}
		if (AutoCheckCrack)
		{
			FRPj89nloJp();
		}
		if (SelectedBatchItem != null && SelectedBatchItem.IsSelected)
		{
			BKRjWYNF7OC();
		}
		ICollectionView batchItemsView = BatchItemsView;
		if (batchItemsView != null)
		{
			batchItemsView.Refresh();
		}
	}

	private void FRPj89nloJp()
	{
		foreach (BeamBatchItem item in BatchItems.Where((BeamBatchItem b) => b.IsSelected).ToList())
		{
			if (Math.Abs(item.MomentTop) <= 0.0 || !(item.AsProvidedTopArea > 0.0))
			{
				item.CrackWidthTop = 0.0;
				item.IsPassCrackTop = true;
			}
			else
			{
				BeamDesignInput beamDesignInput = JCpj5ZFaSwl(item, item.MomentTop, item.ACalcTop, item.MomentServiceSTop, item.MomentServiceLTop);
				beamDesignInput.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedTop);
				CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, item.AsProvidedTopArea, item.AsProvidedBotArea, item.ACalcTop, item.ACalcBot);
				item.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
				item.IsPassCrackTop = crackCheckResult.IsPass;
			}
			if (Math.Abs(item.MomentBot) <= 0.0 || !(item.AsProvidedBotArea > 0.0))
			{
				item.CrackWidthBot = 0.0;
				item.IsPassCrackBot = true;
				continue;
			}
			BeamDesignInput beamDesignInput2 = JCpj5ZFaSwl(item, item.MomentBot, item.ACalcBot, item.MomentServiceSBot, item.MomentServiceLBot);
			beamDesignInput2.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedBot);
			CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, item.AsProvidedBotArea, item.AsProvidedTopArea, item.ACalcBot, item.ACalcTop);
			item.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
			item.IsPassCrackBot = crackCheckResult2.IsPass;
		}
	}

	private void I6jj8xWXRO5(object object_1)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Filter = "HT Structural Beam Database (*.htbeam)|*.htbeam|ETABS Beam Session (*.etabsbeam)|*.etabsbeam",
			DefaultExt = ".htbeam",
			FileName = $"PhienDamEtabs_{DateTime.Now:yyyyMMdd_HHmmss}.htbeam",
			Title = "Lưu Phiên Tính Thiết Kế Dầm"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			BeamDesignInput beamDesignInput = null;
			if (Input != null)
			{
				beamDesignInput = Input.Clone();
				beamDesignInput.UseAhLimit = UseAhLimit;
				beamDesignInput.AhLimit = AhLimitValue;
			}
			TinhDamProjectData tinhDamProjectData2 = new TinhDamProjectData
			{
				SelectedConcreteGrade = Input.ConcreteGrade.ToString(),
				SelectedRebarGrade = Input.LongitudinalRebarGrade.ToString(),
				AnalysisMode = AnalysisMode,
				FilterStory = FilterStory,
				FilterGroupName = FilterGroupName,
				ShowBeamName = ShowBeamName,
				ShowSection = ShowSection,
				ShowTopRebar = ShowTopRebar,
				ShowBotRebar = ShowBotRebar,
				ShowStirrup = ShowStirrup,
				ShowGroupName = ShowGroupName,
				ShowDetailName = ShowDetailName,
				ShowCrackCheck = ShowCrackCheck,
				ShowStirrupCheck = ShowStirrupCheck,
				ShowRebarArea = ShowRebarArea,
				MinBeamLength = MinBeamLength,
				RebarSafetyFactor = RebarSafetyFactor,
				TextOffsetTop = TextOffsetTop,
				TextOffsetBot = TextOffsetBot,
				PlanFontSize = PlanFontSize,
				Input = beamDesignInput,
				BatchItems = BatchItems.ToList(),
				GridXs = GridXs.ToList(),
				GridXNames = GridXNames.ToList(),
				GridYs = GridYs.ToList(),
				GridYNames = GridYNames.ToList(),
				ColumnPlanItems = ColumnPlanItems.ToList(),
				PlanSlabs = PlanSlabs.ToList(),
				PlanBeams = PlanBeams.ToList(),
				StoryList = StoryList.ToList(),
				PlanStoryList = PlanStoryList.ToList(),
				SelectedStory = SelectedStory,
				PlanStory = PlanStory,
				StoryMappings = StoryMappings.ToList()
			};
			if (Path.GetExtension(saveFileDialog.FileName)?.ToLowerInvariant() == ".etabsbeam")
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhDamProjectData));
				using StreamWriter textWriter = new StreamWriter(saveFileDialog.FileName);
				xmlSerializer.Serialize(textWriter, tinhDamProjectData2);
			}
			else
			{
				TinhDamProjectSqliteStore.WM8j2SAxBZ4(saveFileDialog.FileName, tinhDamProjectData2);
			}
			System.Windows.MessageBox.Show("Đã lưu phiên làm việc Tính Dầm ETABS thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			string text = ex.Message;
			if (ex.InnerException != null)
			{
				text = text + "\nINNER: " + ex.InnerException.Message;
			}
			if (ex.InnerException?.InnerException != null)
			{
				text = text + "\nINNER 2: " + ex.InnerException.InnerException.Message;
			}
			System.Windows.MessageBox.Show("Lỗi khi lưu phiên: " + text, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void p1Lj8mdySGh(object object_1)
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
		{
			Filter = "Tất cả phiên tính dầm (*.htbeam;*.etabsbeam)|*.htbeam;*.etabsbeam|HT Structural Beam Database (*.htbeam)|*.htbeam|ETABS Beam Session (*.etabsbeam)|*.etabsbeam",
			DefaultExt = ".htbeam",
			Title = "Nạp Phiên Tính Thiết Kế Dầm"
		};
		if (openFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			TinhDamProjectData tinhDamProjectData2 = null;
			if (TinhDamProjectSqliteStore.uCnj2I9n63N(openFileDialog.FileName))
			{
				tinhDamProjectData2 = TinhDamProjectSqliteStore.hggj2WteI48(openFileDialog.FileName);
			}
			else
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TinhDamProjectData));
				using StreamReader textReader = new StreamReader(openFileDialog.FileName);
				tinhDamProjectData2 = (TinhDamProjectData)xmlSerializer.Deserialize(textReader);
			}
			if (tinhDamProjectData2 == null)
			{
				return;
			}
			AnalysisMode = tinhDamProjectData2.AnalysisMode;
			FilterStory = tinhDamProjectData2.FilterStory;
			FilterGroupName = tinhDamProjectData2.FilterGroupName;
			ShowBeamName = tinhDamProjectData2.ShowBeamName;
			ShowSection = tinhDamProjectData2.ShowSection;
			ShowTopRebar = tinhDamProjectData2.ShowTopRebar;
			ShowBotRebar = tinhDamProjectData2.ShowBotRebar;
			ShowStirrup = tinhDamProjectData2.ShowStirrup;
			ShowGroupName = tinhDamProjectData2.ShowGroupName;
			ShowDetailName = tinhDamProjectData2.ShowDetailName;
			ShowCrackCheck = tinhDamProjectData2.ShowCrackCheck;
			ShowStirrupCheck = tinhDamProjectData2.ShowStirrupCheck;
			ShowRebarArea = tinhDamProjectData2.ShowRebarArea;
			MinBeamLength = tinhDamProjectData2.MinBeamLength;
			RebarSafetyFactor = tinhDamProjectData2.RebarSafetyFactor;
			TextOffsetTop = tinhDamProjectData2.TextOffsetTop;
			TextOffsetBot = tinhDamProjectData2.TextOffsetBot;
			PlanFontSize = tinhDamProjectData2.PlanFontSize;
			if (tinhDamProjectData2.Input != null)
			{
				Input = tinhDamProjectData2.Input;
				Input.AnalysisMode = AnalysisMode;
				UseAhLimit = tinhDamProjectData2.Input.UseAhLimit;
				AhLimitValue = ((tinhDamProjectData2.Input.AhLimit <= 0.0) ? 0.4 : tinhDamProjectData2.Input.AhLimit);
				OnPropertyChanged("Input");
			}
			cv4j7QCkL0C.Clear();
			if (tinhDamProjectData2.BatchItems != null)
			{
				BatchItems.Clear();
				foreach (BeamBatchItem batchItem in tinhDamProjectData2.BatchItems)
				{
					if (batchItem.AnalysisMode == BeamAnalysisMode.None && tinhDamProjectData2.AnalysisMode != BeamAnalysisMode.None)
					{
						batchItem.AnalysisMode = tinhDamProjectData2.AnalysisMode;
					}
					BatchItems.Add(batchItem);
				}
			}
			if (tinhDamProjectData2.GridXs != null)
			{
				GridXs = tinhDamProjectData2.GridXs.ToList();
			}
			if (tinhDamProjectData2.GridXNames != null)
			{
				GridXNames = tinhDamProjectData2.GridXNames.ToList();
			}
			if (tinhDamProjectData2.GridYs != null)
			{
				GridYs = tinhDamProjectData2.GridYs.ToList();
			}
			if (tinhDamProjectData2.GridYNames != null)
			{
				GridYNames = tinhDamProjectData2.GridYNames.ToList();
			}
			if (tinhDamProjectData2.ColumnPlanItems != null)
			{
				ColumnPlanItems.Clear();
				foreach (PlanColumnItem columnPlanItem in tinhDamProjectData2.ColumnPlanItems)
				{
					ColumnPlanItems.Add(columnPlanItem);
				}
			}
			if (tinhDamProjectData2.PlanSlabs != null)
			{
				PlanSlabs.Clear();
				foreach (PlanSlabItem planSlab in tinhDamProjectData2.PlanSlabs)
				{
					PlanSlabs.Add(planSlab);
				}
			}
			if (tinhDamProjectData2.PlanBeams != null)
			{
				PlanBeams.Clear();
				foreach (PlanBeamItem planBeam in tinhDamProjectData2.PlanBeams)
				{
					PlanBeams.Add(planBeam);
				}
			}
			if (tinhDamProjectData2.StoryList != null)
			{
				StoryList.Clear();
				foreach (string story in tinhDamProjectData2.StoryList)
				{
					StoryList.Add(story);
				}
			}
			if (tinhDamProjectData2.PlanStoryList != null)
			{
				PlanStoryList.Clear();
				foreach (string planStory in tinhDamProjectData2.PlanStoryList)
				{
					PlanStoryList.Add(planStory);
				}
			}
			SelectedStory = tinhDamProjectData2.SelectedStory;
			PlanStory = tinhDamProjectData2.PlanStory;
			if (tinhDamProjectData2.StoryMappings != null && tinhDamProjectData2.StoryMappings.Count > 0)
			{
				StoryMappings.Clear();
				foreach (StoryMapItem storyMapping in tinhDamProjectData2.StoryMappings)
				{
					StoryMappings.Add(storyMapping);
				}
			}
			DlIj8HLppSh();
			jXbj8s0bRCc();
			Eqmj8biZJJm(nsEj1no8fjg);
			fHqj5Imoh44();
			System.Windows.MessageBox.Show("Đã nạp phiên làm việc Tính Dầm ETABS thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi khi nạp phiên: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void R09j8jxw1hm(object object_1)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Filter = "HTML Files|*.html",
			FileName = "ThuyetMinh_TinhDam.html",
			Title = "Chọn thư mục lưu HTML Phụ lục Dầm (Không đổi tên file)"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			bool bool_ = System.Windows.MessageBox.Show("Bạn có muốn tính và xuất kết quả kiểm tra bề rộng vết nứt không?", "Tùy chọn Xuất Nứt", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			try
			{
				StatusMessage = "Đang xuất báo cáo HTML Phụ lục Dầm...";
				string? directoryName = Path.GetDirectoryName(saveFileDialog.FileName);
				BeamCalcHtmlReport.WhojW671Zvg(directoryName, "Dự Án Structural", this, bool_);
				StatusMessage = "Xuất HTML thành công!";
				string fileName = Path.Combine(directoryName, "ThuyetMinh_TinhDam.html");
				Process.Start(new ProcessStartInfo
				{
					FileName = fileName,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi xuất HTML: " + ex.Message;
				System.Windows.MessageBox.Show(ex.Message, "Lỗi xuất HTML", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void Onij8NQTcpy(object object_1)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls",
			FileName = $"PhuLucTinhDam_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
			Title = "Lưu báo cáo tính dầm"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			bool exportCrack = System.Windows.MessageBox.Show("Bạn có muốn tính và xuất kết quả kiểm tra bề rộng vết nứt không?", "Tùy chọn Xuất Nứt", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			try
			{
				StatusMessage = "Đang xuất báo cáo Excel...";
				List<BeamRebarTableRow> rebarConfigRows = Cv4j8TPS4nN();
				BeamCalcExcelReport.Export(saveFileDialog.FileName, BatchItems, Input, exportCrack, rebarConfigRows);
				StatusMessage = "Xuất Excel thành công!";
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi xuất Excel: " + ex.Message;
				System.Windows.MessageBox.Show(ex.Message, "Lỗi xuất Excel", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void ML8j8cwi5Ox(object object_1)
	{
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls",
			FileName = $"DataVeThepDam_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
			Title = "Lưu Data Vẽ Thép Dầm (Excel)"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			StatusMessage = "Đang xuất data vẽ thép dầm...";
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			config.AutoCheckCrack = AutoCheckCrack;
			config.StirrupRsw = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade).Rsw;
			new BeamDesignToRevitMapper();
			List<BeamRebarTableRow> list = Cv4j8TPS4nN();
			if (list.Count != 0)
			{
				BeamConfigExcelExporter.IeNsezpqibx(saveFileDialog.FileName, list);
				StatusMessage = "Xuất Excel thành công! Định dạng tương thích Tool Vẽ Thép Dầm.";
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			else
			{
				StatusMessage = "Không có dữ liệu dầm hợp lệ để xuất Excel.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi xuất Excel cấu hình thép: " + ex.Message;
			System.Windows.MessageBox.Show(ex.Message, "Lỗi xuất Excel", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<BeamRebarTableRow> Cv4j8TPS4nN()
	{
		try
		{
			if (kcrjq9MbUxH != null && tI2jqxs7lUI != null && tI2jqxs7lUI.Count > 0)
			{
				L9Rj5qb1TLv();
				List<BeamDetailingSettingsStorage.BeamConfigData> list = new List<BeamDetailingSettingsStorage.BeamConfigData>();
				foreach (RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW item in tI2jqxs7lUI)
				{
					if (item != null && item.Spans != null && item.Spans.Count != 0 && item.RevitElements != null && item.RevitElements.Count != 0)
					{
						BeamDetailingSettingsStorage.BeamConfigData beamConfigData = RevitDesignDataPusher.dDfN7hNRjGf(item, kcrjq9MbUxH);
						if (beamConfigData != null)
						{
							list.Add(beamConfigData);
						}
					}
				}
				List<BeamRebarTableRow> list2 = BeamConfigExcelExporter.E3dsetqqPpX(list);
				if (list2 != null && list2.Count > 0)
				{
					return list2;
				}
			}
		}
		catch
		{
		}
		BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
		config.AutoCheckCrack = AutoCheckCrack;
		config.StirrupRsw = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade).Rsw;
		return new BeamDesignToRevitMapper().g8Xj2a14lGY(BatchItems, config, Input);
	}

	private void Hooj83930uO(object object_1)
	{
		if (SelectedBatchItem == null)
		{
			return;
		}
		List<BeamBatchItem> source = BatchItems.Where((BeamBatchItem beamBatchItem_1) => beamBatchItem_1.EtabsName == SelectedBatchItem.EtabsName && beamBatchItem_1.StoryName == SelectedBatchItem.StoryName).ToList();
		BeamBatchItem startItem = source.FirstOrDefault((BeamBatchItem x) => x.Location == "Start");
		BeamBatchItem midItem = source.FirstOrDefault((BeamBatchItem x) => x.Location == "Mid");
		BeamBatchItem endItem = source.FirstOrDefault((BeamBatchItem x) => x.Location == "End");
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Filter = "Excel Workbook (*.xlsx)|*.xlsx|Excel 97-2003 Workbook (*.xls)|*.xls",
			FileName = $"PhuLucNut_{SelectedBatchItem.RevitBeamName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx",
			Title = "Lưu báo cáo tính nứt chi tiết"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			try
			{
				StatusMessage = "Đang xuất báo cáo chi tiết nứt...";
				CrackCheckExcelReport.Export(saveFileDialog.FileName, Input, startItem, midItem, endItem);
				StatusMessage = "Xuất Excel thành công!";
				Process.Start(new ProcessStartInfo
				{
					FileName = saveFileDialog.FileName,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				StatusMessage = "Lỗi xuất Excel: " + ex.Message;
				System.Windows.MessageBox.Show(ex.Message, "Lỗi xuất Excel", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void Fk5j8Z7kEGW(object object_1)
	{
		new RebarConfigWindow((BatchItems == null || BatchItems.Count <= 0) ? new List<double>() : (from b in (from x in BatchItems
				select x.b into b
				where b > 50.0
				select b).Distinct()
			orderby b
			select b).ToList()).ShowDialog();
	}

	private void nCPj8PEs37p(object object_1)
	{
		if (!EBNjW47GHDn())
		{
			return;
		}
		AutoRebarPopupOpen = false;
		System.Windows.Application current = System.Windows.Application.Current;
		if (current != null)
		{
			((DispatcherObject)current).Dispatcher.Invoke((DispatcherPriority)7, (Delegate)(Action)(() =>
			{
			}));
		}
		try
		{
			cE5j1LwZthC = true;
			StatusMessage = "Auto Rebar: Dang tinh toan...";
			y0Cj5c68kuA(null);
			if (AutoCheckCrack)
			{
				BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
				config.AutoCheckCrack = AutoCheckCrack;
				config.StirrupRsw = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade).Rsw;
				double num = nKvjWo8xqB8();
				List<BeamBatchItem> list = BatchItems.ToList();
				bool flag = false;
				foreach (BeamBatchItem item in list)
				{
					if (!item.IsPassCrackTop && Math.Abs(item.MomentTop) > 0.0 && (Math.Abs(item.MomentServiceSTop) > 0.0 || Math.Abs(item.MomentServiceLTop) > 0.0))
					{
						BeamDesignInput beamDesignInput = JCpj5ZFaSwl(item, item.MomentTop, item.ACalcTop, item.MomentServiceSTop, item.MomentServiceLTop);
						double num2 = BeamCrackCalculator.tjNjXSBWgV1(beamDesignInput, item.AsRequiredTop, item.ACalcTop, item.ACalcBot);
						if (num2 > item.AsRequiredTop + 0.01)
						{
							item.AsRequiredTop = Math.Round(num2, 2);
							item.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item.b, num2 * num, config);
							beamDesignInput.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedTop);
							CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, item.AsProvidedTopArea, item.AsProvidedBotArea, item.ACalcTop, item.ACalcBot);
							item.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
							item.IsPassCrackTop = crackCheckResult.IsPass;
							item.EvaluatePassFail();
							flag = true;
						}
					}
					if (!item.IsPassCrackBot && Math.Abs(item.MomentBot) > 0.0 && (!(Math.Abs(item.MomentServiceSBot) <= 0.0) || Math.Abs(item.MomentServiceLBot) > 0.0))
					{
						BeamDesignInput beamDesignInput2 = JCpj5ZFaSwl(item, item.MomentBot, item.ACalcBot, item.MomentServiceSBot, item.MomentServiceLBot);
						double num3 = BeamCrackCalculator.tjNjXSBWgV1(beamDesignInput2, item.AsRequiredBot, item.ACalcBot, item.ACalcTop);
						if (num3 > item.AsRequiredBot + 0.01)
						{
							item.AsRequiredBot = Math.Round(num3, 2);
							item.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item.b, num3 * num, config);
							beamDesignInput2.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedBot);
							CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, item.AsProvidedBotArea, item.AsProvidedTopArea, item.ACalcBot, item.ACalcTop);
							item.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
							item.IsPassCrackBot = crackCheckResult2.IsPass;
							item.EvaluatePassFail();
							flag = true;
						}
					}
				}
				if (flag)
				{
					foreach (IGrouping<string, BeamBatchItem> item2 in from i in list
						where !string.IsNullOrEmpty(i.GroupName)
						group i by i.StoryName + "||" + i.GroupName)
					{
						List<BeamBatchItem> list2 = item2.ToList();
						if (list2.Count <= 1)
						{
							continue;
						}
						double num4 = list2.Max((BeamBatchItem i) => i.AsRequiredTop);
						double double_ = list2.Min((BeamBatchItem i) => i.b);
						string text = Rlaj5T3dD8U(BeamRebarArranger.TKhjwy4WyQH(double_, num4 * num, config));
						double num5 = BeamBatchItem.ParseRebarArea(text);
						foreach (BeamBatchItem item3 in list2)
						{
							double num6 = item3.AsRequiredTop * num;
							item3.RebarProvidedTop = ((num6 > 0.0 && !(num6 <= num5)) ? BeamRebarArranger.TKhjwy4WyQH(item3.b, num6, config) : text);
						}
						double num7 = list2.Max((BeamBatchItem i) => i.AsRequiredBot);
						string text2 = Rlaj5T3dD8U(BeamRebarArranger.TKhjwy4WyQH(double_, num7 * num, config));
						double num8 = BeamBatchItem.ParseRebarArea(text2);
						foreach (BeamBatchItem item4 in list2)
						{
							double num9 = item4.AsRequiredBot * num;
							item4.RebarProvidedBot = ((num9 > 0.0 && !(num9 <= num8)) ? BeamRebarArranger.TKhjwy4WyQH(item4.b, num9, config) : text2);
						}
					}
				}
			}
			IEnumerable<BeamSpanSummaryRow> enumerable;
			if (!(SelectedStory == "Tất cả"))
			{
				enumerable = SelectedBeamSpans.Where((BeamSpanSummaryRow beamSpanSummaryRow_1) => oeHj5dgLJPh(beamSpanSummaryRow_1.StartItem.StoryName, SelectedStory));
			}
			else
			{
				IEnumerable<BeamSpanSummaryRow> selectedBeamSpans = SelectedBeamSpans;
				enumerable = selectedBeamSpans;
			}
			foreach (BeamSpanSummaryRow item5 in enumerable)
			{
				I7Zj84f2Tdy(item5);
			}
			if (SelectedSpanForDetail != null)
			{
				Vksj5iFqYqb(SelectedSpanForDetail);
			}
			int num10 = Enumerable.Count(BatchItems, (BeamBatchItem i) => !i.IsPassCrackTop || !i.IsPassCrackBot);
			StatusMessage = ((num10 == 0) ? "Auto Rebar hoan thanh. Tat ca dam dat nut." : $"Auto Rebar hoan thanh. Con {num10} dam chua dat nut (As vuot gioi han cho phep).");
		}
		catch (Exception ex)
		{
			StatusMessage = "Auto Rebar loi: " + ex.Message;
		}
		finally
		{
			cE5j1LwZthC = false;
			if (SelectedSpanForDetail != null)
			{
				FaNj8ApmCFB(SelectedSpanForDetail);
				I7Zj84f2Tdy(SelectedSpanForDetail);
				Vksj5iFqYqb(SelectedSpanForDetail);
			}
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	private void nxjj8RUucPZ(object object_1)
	{
		new EtabsNamingWindow().Show();
	}

	private void o12j8JQhV6M(object object_1)
	{
		if (!(object_1 is StoryMapItem storyMapItem))
		{
			return;
		}
		try
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Chọn thư mục lưu cấu hình dầm (.beamcfg) cho tầng " + storyMapItem.EtabsStory;
			folderBrowserDialog.ShowNewFolderButton = true;
			if (string.IsNullOrEmpty(storyMapItem.BeamConfigFolderPath) || !Directory.Exists(storyMapItem.BeamConfigFolderPath))
			{
				if (!string.IsNullOrEmpty(CustomConfigFolderPath) && Directory.Exists(CustomConfigFolderPath))
				{
					folderBrowserDialog.SelectedPath = CustomConfigFolderPath;
				}
			}
			else
			{
				folderBrowserDialog.SelectedPath = storyMapItem.BeamConfigFolderPath;
			}
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				storyMapItem.BeamConfigFolderPath = folderBrowserDialog.SelectedPath;
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi chọn thư mục: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void jaNj8DHP2Ed(object object_1)
	{
		try
		{
			if (StoryMappings.Count == 0)
			{
				Eqmj8biZJJm(nsEj1no8fjg);
			}
			StoryMappingWindow storyMappingWindow = new StoryMappingWindow(this);
			new WindowInteropHelper(storyMappingWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (storyMappingWindow.ShowDialog() == true)
			{
				MI9jWzLTFF1();
				try
				{
					BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
					beamDetailingSettings.StoryMappings = StoryMappings.ToList();
					BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
				}
				catch
				{
				}
				cv4j7QCkL0C.Clear();
				RcAj5hFnyx2(BatchBeamRequestId.ScanRevitBeamSpans);
				wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
				StatusMessage = "Da cap nhat anh xa tang. Dang dong bo lai he dam Revit...";
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi mo bang map tang: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void Eqmj8biZJJm(Document document_1)
	{
		if (document_1 == null || BatchItems.Count == 0)
		{
			return;
		}
		List<Level> cbUB1enI25L = (from Level l in new FilteredElementCollector(document_1).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		RevitLevelNames = cbUB1enI25L.Select((Level l) => l.Name).ToList();
		OnPropertyChanged("RevitLevelNames");
		Dictionary<string, StoryMapItem> dictionary = StoryMappings.Where((StoryMapItem m) => !string.IsNullOrEmpty(m.EtabsStory)).ToDictionary((StoryMapItem m) => m.EtabsStory.Trim(), (StoryMapItem m) => m, StringComparer.OrdinalIgnoreCase);
		StoryMappings.Clear();
		var list = (from b in BatchItems
			where !string.IsNullOrEmpty(b.StoryName)
			group b by b.StoryName.Trim() into g
			select new
			{
				StoryName = g.Key,
				AvgZ = g.Average((BeamBatchItem b) => (b.Z1 + b.Z2) / 2.0)
			} into g
			orderby g.AvgZ
			select g).ToList();
		StoryMapItem storyMapItem;
		object obj;
		Level level;
		string beamConfigFolderPath;
		StoryMapItem FFrB1cgsLuZ;
		for (int num = 0; num < list.Count; storyMapItem.RevitLevelName = (string)obj, storyMapItem.RevitElevation = ((level != null) ? Math.Round(level.Elevation * 0.3048, 2) : 0.0), storyMapItem.BeamConfigFolderPath = beamConfigFolderPath, FFrB1cgsLuZ = storyMapItem, FFrB1cgsLuZ.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "RevitLevelName")
			{
				Level level2 = cbUB1enI25L.FirstOrDefault((Level l) => string.Equals(l.Name?.Trim(), FFrB1cgsLuZ.RevitLevelName?.Trim(), StringComparison.OrdinalIgnoreCase));
				if (level2 != null)
				{
					FFrB1cgsLuZ.RevitElevation = Math.Round(level2.Elevation * 0.3048, 2);
				}
			}
		}, StoryMappings.Add(FFrB1cgsLuZ), num++)
		{
			var anon = list[num];
			string storyName = anon.StoryName;
			double trLB1Nk5vph = anon.AvgZ;
			level = null;
			beamConfigFolderPath = "";
			if (dictionary.TryGetValue(storyName, out var KetB1jRR5B0) && !string.IsNullOrWhiteSpace(KetB1jRR5B0.RevitLevelName))
			{
				beamConfigFolderPath = KetB1jRR5B0.BeamConfigFolderPath ?? "";
				level = cbUB1enI25L.FirstOrDefault((Level l) => string.Equals(l.Name?.Trim(), KetB1jRR5B0.RevitLevelName.Trim(), StringComparison.OrdinalIgnoreCase));
			}
			if (level == null && Math.Abs(trLB1Nk5vph) > 0.001)
			{
				level = cbUB1enI25L.OrderBy((Level l) => Math.Abs(l.Elevation * 0.3048 - trLB1Nk5vph)).FirstOrDefault((Level l) => Math.Abs(l.Elevation * 0.3048 - trLB1Nk5vph) <= 0.85);
			}
			if (level == null && cbUB1enI25L.Count > 0 && num >= 0 && num < cbUB1enI25L.Count)
			{
				level = cbUB1enI25L[num];
			}
			if (level == null)
			{
				string b93B1PlZimj = storyName.Normalize(NormalizationForm.FormC);
				level = cbUB1enI25L.FirstOrDefault((Level l) =>
				{
					string text = l.Name?.Trim().Normalize(NormalizationForm.FormC);
					return string.Equals(text, b93B1PlZimj, StringComparison.OrdinalIgnoreCase) || (text != null && text.EndsWith(b93B1PlZimj, StringComparison.OrdinalIgnoreCase)) || (b93B1PlZimj != null && b93B1PlZimj.EndsWith(text, StringComparison.OrdinalIgnoreCase)) || Xiyj5pEXtVI(text, b93B1PlZimj);
				});
				if (level == null)
				{
					int i4GB1Jt8n4L = EtabsNamingConnector.lRqjfO5angh(b93B1PlZimj);
					if (i4GB1Jt8n4L > 0)
					{
						level = cbUB1enI25L.FirstOrDefault((Level l) => EtabsNamingConnector.lRqjfO5angh(l.Name) == i4GB1Jt8n4L);
					}
				}
			}
			storyMapItem = new StoryMapItem
			{
				EtabsStory = storyName,
				EtabsElevation = Math.Round(trLB1Nk5vph, 2)
			};
			if (level != null)
			{
				obj = level.Name;
				if (obj != null)
				{
					continue;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
	}

	private void cj5j8vFbCeF(object object_1)
	{
		BeamGroupConfigViewModel m7OB1BCe3e5 = new BeamGroupConfigViewModel();
		IEnumerable<string> ienumerable_ = (from b in BatchItems
			where !string.IsNullOrEmpty(b.StoryName)
			select b.StoryName).Distinct();
		m7OB1BCe3e5.vddjQ6DiDNo(ienumerable_);
		m7OB1BCe3e5.AqFjQ1CWTOy = () =>
		{
			Xggj8B0dsX6(m7OB1BCe3e5.Config, m7OB1BCe3e5);
		};
		m7OB1BCe3e5.pXSjQ7NaH0c = () =>
		{
			StatusMessage = "Da bo nhom tat ca dam.";
		};
		new BeamGroupConfigWindow(m7OB1BCe3e5).Show();
	}

	private void Xggj8B0dsX6(BeamGroupConfig beamGroupConfig_0, BeamGroupConfigViewModel beamGroupConfigViewModel_0 = null)
	{
		try
		{
			StatusMessage = "Dang chay thuat toan gom nhom dam Etabs...";
			EtabsConnection etabsConnection = ((SelectedEtabsInstance != null) ? new EtabsConnection(SelectedEtabsInstance.Pid) : new EtabsConnection());
			List<BeamBatchItem> list = (from b in BatchItems
				group b by b.EtabsName into g
				select g.First()).ToList();
			List<BeamGroupingSegment> list2 = new List<BeamGroupingSegment>();
			foreach (BeamBatchItem item in list)
			{
				if (etabsConnection.ydoj0EbJ1Hh(item.EtabsName, out var double_, out var double_2))
				{
					list2.Add(new BeamGroupingSegment(item, double_, double_2));
				}
			}
			BeamGroupingEngine beamGroupingEngine = new BeamGroupingEngine();
			if (beamGroupConfig_0.MultiStoryGrouping)
			{
				beamGroupingEngine.fv2jQsxoq2f(list2, beamGroupConfig_0);
			}
			else
			{
				foreach (IGrouping<string, BeamGroupingSegment> item2 in from g in list2
					group g by g.Item.StoryName)
				{
					List<BeamGroupingSegment> list_ = item2.ToList();
					string string_ = ((beamGroupConfigViewModel_0 == null) ? (item2.Key ?? "") : beamGroupConfigViewModel_0.hJpjQrKBScT(item2.Key ?? ""));
					beamGroupingEngine.fv2jQsxoq2f(list_, beamGroupConfig_0, string_);
				}
			}
			foreach (BeamBatchItem mDIB1Q38b4H in BatchItems)
			{
				BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem b) => b.EtabsName == mDIB1Q38b4H.EtabsName);
				if (beamBatchItem != null)
				{
					mDIB1Q38b4H.GroupName = beamBatchItem.GroupName;
					mDIB1Q38b4H.GroupDetailName = beamBatchItem.GroupDetailName;
				}
			}
			Dictionary<string, int> FgUB1h5KGMn = new Dictionary<string, int>
			{
				{ "Start", 0 },
				{ "Mid", 1 },
				{ "End", 2 }
			};
			List<BeamBatchItem> list3 = (from i in BatchItems
				orderby i.GroupName ?? "", i.EtabsName, FgUB1h5KGMn.ContainsKey(i.Location) ? FgUB1h5KGMn[i.Location] : 9
				select i).ToList();
			BatchItems.Clear();
			foreach (BeamBatchItem item3 in list3)
			{
				BatchItems.Add(item3);
			}
			YeIj86mNTGH();
			DlIj8HLppSh();
			StatusMessage = $"Da gom xong {list2.Count} dam theo quy tac nhom.";
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(ex.Message, "Loi gom nhom", MessageBoxButton.OK, MessageBoxImage.Hand);
			StatusMessage = "Loi thuat toan gom nhom.";
		}
	}

	private void Op5j8GmYmwy(object object_1)
	{
		if (AnalysisMode == BeamAnalysisMode.None)
		{
			AnalysisMode = BeamAnalysisMode.StandardEtabs;
		}
		if (WhmjWEn1hxv(bool_38: false, "kết nối ETABS"))
		{
			StatusMessage = "Dang ket noi ETABS...";
			njSj1s5ZDqq.Request = BatchBeamRequestId.LoadEtabsCombos;
			YnUj1H1NTte.Raise();
		}
	}

	public void uRxj8hDYc3n(UIApplication uiapplication_0)
	{
		try
		{
			EtabsConnection etabsConnection = ((SelectedEtabsInstance != null) ? new EtabsConnection(SelectedEtabsInstance.Pid) : new EtabsConnection());
			List<string> list = etabsConnection.QUDj0q859rj();
			if (SelectedEtabsInstance == null)
			{
				ConnectedEtabsStatusText = "ETABS (Mặc định)";
			}
			else
			{
				ConnectedEtabsStatusText = SelectedEtabsInstance.Display;
			}
			EtabsLoadCombos.Clear();
			foreach (string item5 in list)
			{
				EtabsLoadCombos.Add(item5);
			}
			if (EtabsLoadCombos.Count > 0)
			{
				SelectedUlsCombo = EtabsLoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO")) ?? EtabsLoadCombos[0];
				SelectedSlsCombo = EtabsLoadCombos.FirstOrDefault((string c) =>
				{
					if (c.ToUpper().Contains("SLS1"))
					{
						return true;
					}
					return c.ToUpper().Contains("SLS") && !c.ToUpper().Contains("LONG");
				});
				SelectedSlsLongCombo = EtabsLoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("LONG") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("DH"));
			}
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = etabsConnection.GkQj0osKeIR();
				List<double> item = tuple.Item1;
				List<string> item2 = tuple.Item2;
				List<double> item3 = tuple.Item3;
				List<string> item4 = tuple.Item4;
				GridXs = item;
				GridXNames = item2;
				GridYs = item3;
				GridYNames = item4;
				StatusMessage = $"Da tai {EtabsLoadCombos.Count} Combos. Luoi: {item.Count}X + {item3.Count}Y.";
			}
			catch
			{
				StatusMessage = $"Da tai {EtabsLoadCombos.Count} Combos.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi ket noi ETABS: " + ex.Message;
		}
	}

	private void mi3j8wKxTI3(object object_1)
	{
		if (WhmjWEn1hxv(bool_38: false, "lấy nội lực ETABS"))
		{
			StatusMessage = "Dang quet dam tren ETABS...";
			njSj1s5ZDqq.Request = BatchBeamRequestId.CreateBatch;
			YnUj1H1NTte.Raise();
		}
	}

	public void Undj8QrW7mk(UIApplication uiapplication_0)
	{
		try
		{
			if (IsEtabsMode)
			{
				EtabsConnection etabsConnection = ((SelectedEtabsInstance != null) ? new EtabsConnection(SelectedEtabsInstance.Pid) : new EtabsConnection());
				if (SelectedEtabsInstance != null)
				{
					ConnectedEtabsStatusText = SelectedEtabsInstance.Display;
				}
				if (etabsConnection.IsConnected)
				{
					if (!etabsConnection.IsModelLocked)
					{
						StatusMessage = "Mo hinh ETABS chua Run Analysis (F5) hoac bi Unlock.";
						System.Windows.MessageBox.Show("Mô hình ETABS hiện đang MỞ KHÓA (chưa Run Analysis hoặc vừa bị chỉnh sửa làm mất kết quả nội lực)!\n\nVui lòng nhấn Run Analysis (F5) trong ETABS rồi bấm 'Tải Nội Lực Dầm' lại.", "Mô hình chưa có kết quả phân tích", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
					List<string> list = etabsConnection.idkj0gSSXL6();
					if (list.Count != 0)
					{
						BatchItems.Clear();
						ColumnPlanItems.Clear();
						PlanSlabs.Clear();
						StoryList.Clear();
						HashSet<string> hashSet = new HashSet<string>();
						List<string> list2 = new List<string>();
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						string text = null;
						foreach (string item5 in list)
						{
							if (!etabsConnection.ydoj0EbJ1Hh(item5, out var double_, out var double_2))
							{
								continue;
							}
							double num4 = Math.Abs(double_2[0] - double_[0]);
							double num5 = Math.Abs(double_2[1] - double_[1]);
							double num6 = Math.Abs(double_2[2] - double_[2]);
							double double_3 = Math.Round(Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6) * 1000.0, 0);
							string text2 = etabsConnection.btbj0aWiKNx(item5);
							string text3 = "";
							try
							{
								string Label = "";
								string Story = "";
								etabsConnection.SapModel?.FrameObj.GetLabelFromName(item5, ref Label, ref Story);
								text3 = Story ?? "";
							}
							catch
							{
							}
							if (!string.IsNullOrEmpty(text3))
							{
								hashSet.Add(text3);
							}
							if (num6 <= 0.3 || !(num4 + num5 < 0.3))
							{
								if (!etabsConnection.VyVj04Gvhcl(item5, out var double_4, out var double_5, out var _))
								{
									double_4 = 200.0;
									double_5 = 400.0;
								}
								try
								{
									EtabsBeamForceItem etabsBeamForceItem = null;
									try
									{
										if (!string.IsNullOrEmpty(SelectedUlsCombo))
										{
											etabsBeamForceItem = etabsConnection.YvHj0KwEfN8(item5, SelectedUlsCombo);
											if (etabsBeamForceItem != null)
											{
												num3++;
											}
										}
									}
									catch (Exception ex)
									{
										if (text == null)
										{
											text = ex.Message;
										}
									}
									EtabsBeamForceItem etabsBeamForceItem_ = null;
									try
									{
										if (!string.IsNullOrEmpty(SelectedSlsCombo))
										{
											etabsBeamForceItem_ = etabsConnection.YvHj0KwEfN8(item5, SelectedSlsCombo);
										}
									}
									catch
									{
									}
									EtabsBeamForceItem etabsBeamForceItem_2 = null;
									try
									{
										if (!string.IsNullOrEmpty(SelectedSlsLongCombo))
										{
											etabsBeamForceItem_2 = etabsConnection.YvHj0KwEfN8(item5, SelectedSlsLongCombo);
										}
									}
									catch
									{
									}
									iyoj5ffUuor(ref double_, ref double_2, etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2);
									BeamBatchItem beamBatchItem = R0Sj8ry2Qg7(text2, item5, double_4, double_5, double_3, "Start", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2);
									BeamBatchItem beamBatchItem2 = R0Sj8ry2Qg7(text2, item5, double_4, double_5, double_3, "Mid", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2);
									BeamBatchItem beamBatchItem3 = R0Sj8ry2Qg7(text2, item5, double_4, double_5, double_3, "End", etabsBeamForceItem, etabsBeamForceItem_, etabsBeamForceItem_2);
									BeamBatchItem[] array = new BeamBatchItem[3] { beamBatchItem, beamBatchItem2, beamBatchItem3 };
									foreach (BeamBatchItem obj4 in array)
									{
										obj4.X1 = double_[0];
										obj4.Y1 = double_[1];
										obj4.Z1 = double_[2];
										obj4.X2 = double_2[0];
										obj4.Y2 = double_2[1];
										obj4.Z2 = double_2[2];
										obj4.StoryName = text3;
									}
									BatchItems.Add(beamBatchItem);
									BatchItems.Add(beamBatchItem2);
									BatchItems.Add(beamBatchItem3);
									num++;
								}
								catch
								{
									list2.Add(text2 + " (ID:" + item5 + ")");
								}
								continue;
							}
							double centerX = (double_[0] + double_2[0]) / 2.0;
							double centerY = (double_[1] + double_2[1]) / 2.0;
							double double_7 = 0.0;
							double double_8 = 0.0;
							double double_9 = 0.0;
							etabsConnection.VyVj04Gvhcl(item5, out double_7, out double_8, out double_9);
							if (double_7 <= 0.0)
							{
								double_7 = 300.0;
							}
							if (double_8 <= 0.0)
							{
								double_8 = 300.0;
							}
							double Ang = 0.0;
							bool Advanced = false;
							cSapModel sapModel = etabsConnection.SapModel;
							if (sapModel != null)
							{
								try
								{
									sapModel.FrameObj.GetLocalAxes(item5, ref Ang, ref Advanced);
								}
								catch
								{
								}
							}
							ColumnPlanItems.Add(new PlanColumnItem
							{
								Name = item5,
								Label = text2,
								StoryName = text3,
								CenterX = centerX,
								CenterY = centerY,
								ZMin = Math.Min(double_[2], double_2[2]),
								ZMax = Math.Max(double_[2], double_2[2]),
								Width = double_7,
								Depth = double_8,
								Rotation = Ang
							});
							num2++;
						}
						foreach (string item6 in hashSet.OrderByDescending((string s) => s))
						{
							StoryList.Add(item6);
						}
						StoryList.Insert(0, "Tất cả");
						SelectedStory = "Tất cả";
						PlanStoryList.Clear();
						foreach (string item7 in hashSet.OrderByDescending((string s) => s))
						{
							PlanStoryList.Add(item7);
						}
						if (PlanStoryList.Count > 0)
						{
							PlanStory = PlanStoryList[0];
						}
						YeIj86mNTGH();
						DlIj8HLppSh();
						Eqmj8biZJJm(uiapplication_0.ActiveUIDocument.Document);
						foreach (PlanSlabItem item8 in etabsConnection.Kf3j0AdQZ6B())
						{
							if (hashSet.Contains(item8.StoryName))
							{
								PlanSlabs.Add(item8);
							}
						}
						try
						{
							(List<double>, List<string>, List<double>, List<string>) tuple = etabsConnection.GkQj0osKeIR();
							List<double> item = tuple.Item1;
							List<string> item2 = tuple.Item2;
							List<double> item3 = tuple.Item3;
							List<string> item4 = tuple.Item4;
							GridXs = item;
							GridXNames = item2;
							GridYs = item3;
							GridYNames = item4;
							if (list2.Count <= 0)
							{
								StatusMessage = $"Đã quét {num} dầm + {num2} cột từ {list.Count} frame. Lưới: {item.Count}X + {item3.Count}Y.";
							}
							else
							{
								StatusMessage = $"Đã quét {num} dầm, {num2} cột. Bỏ qua {list2.Count} dầm lỗi ({string.Join(", ", list2.Take(3))}). Lưới: {item.Count}X, {item3.Count}Y.";
							}
						}
						catch
						{
							if (list2.Count <= 0)
							{
								StatusMessage = $"Đã quét {num} dầm + {num2} cột từ {list.Count} frame.";
							}
							else
							{
								StatusMessage = $"Đã quét {num} dầm, {num2} cột. Bỏ qua {list2.Count} dầm lỗi ({string.Join(", ", list2.Take(3))}).";
							}
						}
						fHqj5Imoh44();
						if (num > 0 && num3 == 0 && !string.IsNullOrEmpty(SelectedUlsCombo))
						{
							System.Windows.MessageBox.Show($"Đã quét được {num} dầm nhưng KHÔNG lấy được nội lực từ combo '{SelectedUlsCombo}'.\n\n" + (string.IsNullOrEmpty(text) ? "" : ("Chi tiết: " + text + "\n\n")) + "Hãy kiểm tra lại trong ETABS: Đã Run Analysis cho Combo này chưa?", "Cảnh báo nội lực ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
					}
					else
					{
						StatusMessage = "Khong co frame nao duoc chon tren ETABS!";
						System.Windows.MessageBox.Show("Không tìm thấy dầm/cột nào đang được chọn trên mô hình ETABS!\n\nVui lòng quay sang cửa sổ ETABS, quét chọn các dầm cần tính rồi bấm nút lại.", "Chưa chọn đối tượng ETABS", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
				}
				else
				{
					StatusMessage = "Khong the ket noi voi ETABS.";
					System.Windows.MessageBox.Show("Không thể kết nối đến ETABS API. Vui lòng đảm bảo phần mềm ETABS đang mở.", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				StatusMessage = "Da dung lay noi luc ETABS: che do da thay doi.";
			}
		}
		catch (Exception ex2)
		{
			StatusMessage = "Lỗi trích xuất ETABS: " + ex2.Message;
		}
	}

	private void YeIj86mNTGH()
	{
		string text = null;
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			if (!(batchItem.GroupName != text))
			{
				batchItem.IsFirstInGroup = false;
				continue;
			}
			batchItem.IsFirstInGroup = true;
			text = batchItem.GroupName;
		}
	}

	private BeamBatchItem R0Sj8ry2Qg7(string string_35, string string_36, double double_10, double double_11, double double_12, string string_37, EtabsBeamForceItem etabsBeamForceItem_0, EtabsBeamForceItem etabsBeamForceItem_1, EtabsBeamForceItem etabsBeamForceItem_2)
	{
		BeamBatchItem beamBatchItem = new BeamBatchItem
		{
			RevitBeamName = string_35,
			EtabsName = string_36
		};
		string text;
		if (GroupNameSourceIndex == 0)
		{
			if (string.IsNullOrEmpty(string_35))
			{
				text = tSVj5PewKUP(string_36);
				if (text != null)
				{
					goto IL_0037;
				}
			}
			else
			{
				text = string_35;
				if (text != null)
				{
					goto IL_0037;
				}
			}
		}
		else
		{
			text = tSVj5PewKUP(string_36);
			if (text != null)
			{
				goto IL_0037;
			}
		}
		object groupName = null;
		goto IL_003e;
		IL_003e:
		beamBatchItem.GroupName = (string)groupName;
		beamBatchItem.b = double_10;
		beamBatchItem.h = double_11;
		beamBatchItem.Cover = DefaultCover;
		beamBatchItem.DepthMethod = (EffectiveDepthMethod)EffectiveDepthMethodIndex;
		beamBatchItem.FixedAValue = FixedAValue;
		beamBatchItem.SpanLength = double_12;
		beamBatchItem.Location = string_37;
		beamBatchItem.AnalysisMode = AnalysisMode;
		beamBatchItem.ForceComponentInfo = ((etabsBeamForceItem_0 == null) ? "" : $"{etabsBeamForceItem_0.MomentComponent}/{etabsBeamForceItem_0.ShearComponent}; axis={etabsBeamForceItem_0.LocalAxisAngle:F1}°");
		BeamBatchItem beamBatchItem2 = beamBatchItem;
		if (etabsBeamForceItem_0 != null)
		{
			if (string_37 == "Start")
			{
				beamBatchItem2.MomentTop = Math.Round(etabsBeamForceItem_0.M3_Start_Top, 2);
				beamBatchItem2.MomentBot = Math.Round(etabsBeamForceItem_0.M3_Start_Bot, 2);
				beamBatchItem2.ShearQ = Math.Round(etabsBeamForceItem_0.V2_Start, 2);
			}
			else if (!(string_37 == "End"))
			{
				beamBatchItem2.MomentTop = Math.Round(etabsBeamForceItem_0.M3_Mid_Top, 2);
				beamBatchItem2.MomentBot = Math.Round(etabsBeamForceItem_0.M3_Mid_Bot, 2);
				beamBatchItem2.ShearQ = Math.Round(etabsBeamForceItem_0.V2_Mid, 2);
			}
			else
			{
				beamBatchItem2.MomentTop = Math.Round(etabsBeamForceItem_0.M3_End_Top, 2);
				beamBatchItem2.MomentBot = Math.Round(etabsBeamForceItem_0.M3_End_Bot, 2);
				beamBatchItem2.ShearQ = Math.Round(etabsBeamForceItem_0.V2_End, 2);
			}
		}
		if (etabsBeamForceItem_1 != null)
		{
			if (!(string_37 == "Start"))
			{
				if (!(string_37 == "End"))
				{
					beamBatchItem2.MomentServiceSTop = Math.Round(etabsBeamForceItem_1.M3_Mid_Top, 2);
					beamBatchItem2.MomentServiceSBot = Math.Round(etabsBeamForceItem_1.M3_Mid_Bot, 2);
				}
				else
				{
					beamBatchItem2.MomentServiceSTop = Math.Round(etabsBeamForceItem_1.M3_End_Top, 2);
					beamBatchItem2.MomentServiceSBot = Math.Round(etabsBeamForceItem_1.M3_End_Bot, 2);
				}
			}
			else
			{
				beamBatchItem2.MomentServiceSTop = Math.Round(etabsBeamForceItem_1.M3_Start_Top, 2);
				beamBatchItem2.MomentServiceSBot = Math.Round(etabsBeamForceItem_1.M3_Start_Bot, 2);
			}
		}
		if (etabsBeamForceItem_2 != null)
		{
			if (string_37 == "Start")
			{
				beamBatchItem2.MomentServiceLTop = Math.Round(etabsBeamForceItem_2.M3_Start_Top, 2);
				beamBatchItem2.MomentServiceLBot = Math.Round(etabsBeamForceItem_2.M3_Start_Bot, 2);
			}
			else if (!(string_37 == "End"))
			{
				beamBatchItem2.MomentServiceLTop = Math.Round(etabsBeamForceItem_2.M3_Mid_Top, 2);
				beamBatchItem2.MomentServiceLBot = Math.Round(etabsBeamForceItem_2.M3_Mid_Bot, 2);
			}
			else
			{
				beamBatchItem2.MomentServiceLTop = Math.Round(etabsBeamForceItem_2.M3_End_Top, 2);
				beamBatchItem2.MomentServiceLBot = Math.Round(etabsBeamForceItem_2.M3_End_Bot, 2);
			}
		}
		if (etabsBeamForceItem_1 != null)
		{
			beamBatchItem2.M3_7Points_Sls = etabsBeamForceItem_1.M3_7Points;
		}
		if (etabsBeamForceItem_2 != null)
		{
			beamBatchItem2.M3_7Points_Long = etabsBeamForceItem_2.M3_7Points;
		}
		beamBatchItem2.CoverChanged += iKcj5jhYECr;
		beamBatchItem2.PropertyChanged += iB3j8XyAhBW;
		beamBatchItem2.ShearCheckRequested += beej5UKp89x;
		return beamBatchItem2;
		IL_0037:
		groupName = text.TrimEnd('-');
		goto IL_003e;
	}

	private void iB3j8XyAhBW(object sender, PropertyChangedEventArgs e)
	{
		if (cE5j1LwZthC)
		{
			return;
		}
		if (e.PropertyName == "RebarProvidedTop" || e.PropertyName == "RebarProvidedBot")
		{
			BeamBatchItem IMSB1XeLm88 = sender as BeamBatchItem;
			if (IMSB1XeLm88 == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(IMSB1XeLm88.GroupName))
			{
				cE5j1LwZthC = true;
				try
				{
					List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem x) => x.GroupName == IMSB1XeLm88.GroupName && x.StoryName == IMSB1XeLm88.StoryName).ToList();
					List<List<string>> list2 = BeamDesignToRevitMapper.hC5j24mFAQZ(list);
					int num = -1;
					foreach (List<string> item in list2)
					{
						int num2 = item.IndexOf(IMSB1XeLm88.EtabsName);
						if (num2 >= 0)
						{
							num = num2;
							break;
						}
					}
					if (num >= 0)
					{
						foreach (List<string> item2 in list2)
						{
							if (num >= item2.Count)
							{
								continue;
							}
							string IAcB1253fjb = item2[num];
							foreach (BeamBatchItem item3 in list.Where((BeamBatchItem x) => x.EtabsName == IAcB1253fjb && x.Location == IMSB1XeLm88.Location).ToList())
							{
								if (e.PropertyName == "RebarProvidedTop")
								{
									if (item3.TopCS != IMSB1XeLm88.TopCS)
									{
										item3.TopCS = IMSB1XeLm88.TopCS;
									}
									if (item3.TopAddL1 != IMSB1XeLm88.TopAddL1)
									{
										item3.TopAddL1 = IMSB1XeLm88.TopAddL1;
									}
									if (item3.TopAddL2 != IMSB1XeLm88.TopAddL2)
									{
										item3.TopAddL2 = IMSB1XeLm88.TopAddL2;
									}
									if (item3.TopAddL3 != IMSB1XeLm88.TopAddL3)
									{
										item3.TopAddL3 = IMSB1XeLm88.TopAddL3;
									}
									if (item3.RebarProvidedTop != IMSB1XeLm88.RebarProvidedTop)
									{
										item3.RebarProvidedTop = IMSB1XeLm88.RebarProvidedTop;
									}
								}
								else
								{
									if (item3.BotCS != IMSB1XeLm88.BotCS)
									{
										item3.BotCS = IMSB1XeLm88.BotCS;
									}
									if (item3.BotAddL1 != IMSB1XeLm88.BotAddL1)
									{
										item3.BotAddL1 = IMSB1XeLm88.BotAddL1;
									}
									if (item3.BotAddL2 != IMSB1XeLm88.BotAddL2)
									{
										item3.BotAddL2 = IMSB1XeLm88.BotAddL2;
									}
									if (item3.BotAddL3 != IMSB1XeLm88.BotAddL3)
									{
										item3.BotAddL3 = IMSB1XeLm88.BotAddL3;
									}
									if (item3.RebarProvidedBot != IMSB1XeLm88.RebarProvidedBot)
									{
										item3.RebarProvidedBot = IMSB1XeLm88.RebarProvidedBot;
									}
								}
							}
						}
					}
				}
				finally
				{
					cE5j1LwZthC = false;
				}
			}
			if (e.PropertyName == "RebarProvidedTop")
			{
				BCcj58dAXMC(IMSB1XeLm88);
				if (!(Math.Abs(IMSB1XeLm88.MomentServiceLTop) <= 0.0) || !(Math.Abs(IMSB1XeLm88.MomentServiceSTop) <= 0.0))
				{
					BeamDesignInput beamDesignInput = JCpj5ZFaSwl(IMSB1XeLm88, IMSB1XeLm88.MomentTop, IMSB1XeLm88.ACalcTop, IMSB1XeLm88.MomentServiceSTop, IMSB1XeLm88.MomentServiceLTop);
					beamDesignInput.LongitudinalBarDiameter = Qolj53nbrry(IMSB1XeLm88.RebarProvidedTop);
					CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, IMSB1XeLm88.AsProvidedTopArea, IMSB1XeLm88.AsProvidedBotArea, IMSB1XeLm88.ACalcTop, IMSB1XeLm88.ACalcBot);
					IMSB1XeLm88.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
					IMSB1XeLm88.IsPassCrackTop = crackCheckResult.IsPass;
				}
				else
				{
					IMSB1XeLm88.CrackWidthTop = 0.0;
					IMSB1XeLm88.IsPassCrackTop = true;
				}
			}
			if (e.PropertyName == "RebarProvidedBot")
			{
				if (!(Math.Abs(IMSB1XeLm88.MomentServiceLBot) <= 0.0) || !(Math.Abs(IMSB1XeLm88.MomentServiceSBot) <= 0.0))
				{
					BeamDesignInput beamDesignInput2 = JCpj5ZFaSwl(IMSB1XeLm88, IMSB1XeLm88.MomentBot, IMSB1XeLm88.ACalcBot, IMSB1XeLm88.MomentServiceSBot, IMSB1XeLm88.MomentServiceLBot);
					beamDesignInput2.LongitudinalBarDiameter = Qolj53nbrry(IMSB1XeLm88.RebarProvidedBot);
					CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, IMSB1XeLm88.AsProvidedBotArea, IMSB1XeLm88.AsProvidedTopArea, IMSB1XeLm88.ACalcBot, IMSB1XeLm88.ACalcTop);
					IMSB1XeLm88.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
					IMSB1XeLm88.IsPassCrackBot = crackCheckResult2.IsPass;
				}
				else
				{
					IMSB1XeLm88.CrackWidthBot = 0.0;
					IMSB1XeLm88.IsPassCrackBot = true;
				}
			}
			if (SelectedBeamSpans != null)
			{
				BeamSpanSummaryRow beamSpanSummaryRow = SelectedBeamSpans.FirstOrDefault((BeamSpanSummaryRow s) => s.StartItem == IMSB1XeLm88 || s.MidItem == IMSB1XeLm88 || s.EndItem == IMSB1XeLm88);
				if (beamSpanSummaryRow != null)
				{
					I7Zj84f2Tdy(beamSpanSummaryRow);
				}
			}
		}
		else if (e.PropertyName == "TopCS")
		{
			if (sender is BeamBatchItem beamBatchItem)
			{
				VY3j80DewmT(beamBatchItem.TopCS);
			}
		}
		else if (e.PropertyName == "BotCS" && sender is BeamBatchItem beamBatchItem2)
		{
			HkDj82yRkWW(beamBatchItem2.BotCS);
		}
	}

	public void VY3j80DewmT(string string_35)
	{
		if (KRejqvspDEA || SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		KRejqvspDEA = true;
		try
		{
			string text = string_35 ?? "";
			foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
			{
				if (selectedBeamSpan.StartItem != null && selectedBeamSpan.StartItem.TopCS != text)
				{
					selectedBeamSpan.StartItem.TopCS = text;
				}
				if (selectedBeamSpan.MidItem != null && selectedBeamSpan.MidItem.TopCS != text)
				{
					selectedBeamSpan.MidItem.TopCS = text;
				}
				if (selectedBeamSpan.EndItem != null && selectedBeamSpan.EndItem.TopCS != text)
				{
					selectedBeamSpan.EndItem.TopCS = text;
				}
			}
		}
		finally
		{
			KRejqvspDEA = false;
		}
	}

	public void HkDj82yRkWW(string string_35)
	{
		if (KRejqvspDEA || SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		KRejqvspDEA = true;
		try
		{
			string text = string_35 ?? "";
			foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
			{
				if (selectedBeamSpan.StartItem != null && selectedBeamSpan.StartItem.BotCS != text)
				{
					selectedBeamSpan.StartItem.BotCS = text;
				}
				if (selectedBeamSpan.MidItem != null && selectedBeamSpan.MidItem.BotCS != text)
				{
					selectedBeamSpan.MidItem.BotCS = text;
				}
				if (selectedBeamSpan.EndItem != null && selectedBeamSpan.EndItem.BotCS != text)
				{
					selectedBeamSpan.EndItem.BotCS = text;
				}
			}
		}
		finally
		{
			KRejqvspDEA = false;
		}
	}

	public void nIaj8fNkfjw(string string_35)
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		string n2jB1IOvgXX = string_35 ?? "";
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			AHojuknQZv9(selectedBeamSpan.StartItem);
			AHojuknQZv9(selectedBeamSpan.EndItem);
			I7Zj84f2Tdy(selectedBeamSpan);
		}
		void AHojuknQZv9(BeamBatchItem beamBatchItem_1)
		{
			if (beamBatchItem_1 == null)
			{
				return;
			}
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			object obj;
			int num;
			if (config == null)
			{
				obj = null;
			}
			else
			{
				obj = config.cuJjSgQwqRd(beamBatchItem_1.b);
				if (obj != null)
				{
					num = ((LongitudinalRebarRule)obj).L1_Count;
					goto IL_0015;
				}
			}
			num = 1;
			goto IL_0015;
			IL_0015:
			if (num > 0)
			{
				beamBatchItem_1.TopAddL1 = n2jB1IOvgXX;
			}
			else
			{
				beamBatchItem_1.TopAddL1 = "";
				beamBatchItem_1.TopAddL2 = n2jB1IOvgXX;
			}
		}
	}

	public void PKOj8I08dH6(int int_14)
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		BeamSpanSummaryRow beamSpanSummaryRow = SelectedBeamSpans.FirstOrDefault();
		object obj;
		if (beamSpanSummaryRow == null)
		{
			obj = null;
		}
		else
		{
			BeamBatchItem startItem = beamSpanSummaryRow.StartItem;
			if (startItem != null)
			{
				obj = startItem.TopCS;
				if (obj != null)
				{
					goto IL_0040;
				}
			}
			else
			{
				obj = null;
			}
		}
		if (beamSpanSummaryRow == null)
		{
			obj = null;
		}
		else
		{
			BeamBatchItem midItem = beamSpanSummaryRow.MidItem;
			if (midItem == null)
			{
				obj = null;
			}
			else
			{
				obj = midItem.TopCS;
				if (obj != null)
				{
					goto IL_0040;
				}
			}
		}
		obj = "";
		goto IL_0040;
		IL_0040:
		int value = 18;
		Match match = Regex.Match((string)obj, "[dD](\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			value = result;
		}
		nIaj8fNkfjw($"{int_14}d{value}");
	}

	public void ymej8yyQxML()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			uEmj8SkG1UJ(selectedBeamSpan.StartItem);
			uEmj8SkG1UJ(selectedBeamSpan.EndItem);
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	private void uEmj8SkG1UJ(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 == null)
		{
			return;
		}
		BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
		object obj;
		int num;
		if (config == null)
		{
			obj = null;
		}
		else
		{
			obj = config.cuJjSgQwqRd(beamBatchItem_1.b);
			if (obj != null)
			{
				num = ((LongitudinalRebarRule)obj).L1_Count;
				goto IL_00f5;
			}
		}
		num = 1;
		goto IL_00f5;
		IL_00f5:
		int num2 = num;
		double num3 = BeamBatchItem.ParseRebarArea(beamBatchItem_1.TopCS);
		if (beamBatchItem_1.AsRequiredTop <= num3)
		{
			beamBatchItem_1.TopAddL1 = "";
			beamBatchItem_1.TopAddL2 = "";
			return;
		}
		double num4 = beamBatchItem_1.AsRequiredTop - num3;
		string text;
		if (num4 <= BeamBatchItem.ParseRebarArea("1d16"))
		{
			text = "1d16";
		}
		else if (num4 > BeamBatchItem.ParseRebarArea("1d18"))
		{
			if (num4 <= BeamBatchItem.ParseRebarArea("2d16"))
			{
				text = "2d16";
			}
			else if (num4 > BeamBatchItem.ParseRebarArea("2d18"))
			{
				text = ((!(num4 > BeamBatchItem.ParseRebarArea("2d20"))) ? "2d20" : "2d22");
			}
			else
			{
				text = "2d18";
			}
		}
		else
		{
			text = "1d18";
		}
		if (num2 > 0)
		{
			int num5 = 1;
			int num6 = text.IndexOf("d", StringComparison.OrdinalIgnoreCase);
			if (num6 > 0 && int.TryParse(text.Substring(0, num6).Trim(), out var result))
			{
				num5 = result;
			}
			if (num5 <= num2)
			{
				beamBatchItem_1.TopAddL1 = text;
				beamBatchItem_1.TopAddL2 = "";
			}
			else
			{
				beamBatchItem_1.TopAddL1 = "";
				beamBatchItem_1.TopAddL2 = text;
			}
		}
		else
		{
			beamBatchItem_1.TopAddL1 = "";
			beamBatchItem_1.TopAddL2 = text;
		}
	}

	public void YuRj8WfLmw6()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (selectedBeamSpan.StartItem != null)
			{
				selectedBeamSpan.StartItem.TopAddL1 = "";
				selectedBeamSpan.StartItem.TopAddL2 = "";
				selectedBeamSpan.StartItem.TopAddL3 = "";
			}
			if (selectedBeamSpan.EndItem != null)
			{
				selectedBeamSpan.EndItem.TopAddL1 = "";
				selectedBeamSpan.EndItem.TopAddL2 = "";
				selectedBeamSpan.EndItem.TopAddL3 = "";
			}
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	public void MSoj88X9FE3(string string_35)
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		string text = string_35 ?? "";
		using IEnumerator<BeamSpanSummaryRow> enumerator = SelectedBeamSpans.GetEnumerator();
		BeamSpanSummaryRow current;
		for (; enumerator.MoveNext(); I7Zj84f2Tdy(current))
		{
			current = enumerator.Current;
			if (current.MidItem == null)
			{
				continue;
			}
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			object obj;
			int num;
			if (config == null)
			{
				obj = null;
			}
			else
			{
				obj = config.cuJjSgQwqRd(current.MidItem.b);
				if (obj != null)
				{
					num = ((LongitudinalRebarRule)obj).L1_Count;
					goto IL_0053;
				}
			}
			num = 1;
			goto IL_0053;
			IL_0053:
			if (num > 0)
			{
				current.MidItem.BotAddL1 = text;
				continue;
			}
			current.MidItem.BotAddL1 = "";
			current.MidItem.BotAddL2 = text;
		}
	}

	public void QLxj85gQgb5(int int_14, int int_15)
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		BeamSpanSummaryRow beamSpanSummaryRow = SelectedBeamSpans.FirstOrDefault();
		object obj;
		if (beamSpanSummaryRow != null)
		{
			BeamBatchItem midItem = beamSpanSummaryRow.MidItem;
			if (midItem == null)
			{
				obj = null;
			}
			else
			{
				obj = midItem.BotCS;
				if (obj != null)
				{
					goto IL_00b0;
				}
			}
		}
		else
		{
			obj = null;
		}
		if (beamSpanSummaryRow != null)
		{
			BeamBatchItem startItem = beamSpanSummaryRow.StartItem;
			if (startItem == null)
			{
				obj = null;
			}
			else
			{
				obj = startItem.BotCS;
				if (obj != null)
				{
					goto IL_00b0;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_00b0;
		IL_00b0:
		int num = 18;
		Match match = Regex.Match((string)obj, "[dD](\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			num = result;
		}
		int[] array = new int[8] { 14, 16, 18, 20, 22, 25, 28, 32 };
		string text = "";
		if (int_15 != -1)
		{
			text = $"{int_14}d{num}";
		}
		else
		{
			int num2 = Array.IndexOf(array, num);
			int value = ((num2 <= 0) ? num : array[num2 - 1]);
			text = $"1d{value}";
		}
		MSoj88X9FE3(text);
	}

	public void sjdj8uWDy9w()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			XMIj814rBQA(selectedBeamSpan.MidItem);
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	private void XMIj814rBQA(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 == null)
		{
			return;
		}
		BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
		object obj;
		int num;
		if (config == null)
		{
			obj = null;
		}
		else
		{
			obj = config.cuJjSgQwqRd(beamBatchItem_1.b);
			if (obj != null)
			{
				num = ((LongitudinalRebarRule)obj).L1_Count;
				goto IL_001b;
			}
		}
		num = 1;
		goto IL_001b;
		IL_001b:
		int num2 = num;
		double num3 = BeamBatchItem.ParseRebarArea(beamBatchItem_1.BotCS);
		if (beamBatchItem_1.AsRequiredBot <= num3)
		{
			beamBatchItem_1.BotAddL1 = "";
			beamBatchItem_1.BotAddL2 = "";
			return;
		}
		double num4 = beamBatchItem_1.AsRequiredBot - num3;
		string text;
		if (num4 <= BeamBatchItem.ParseRebarArea("1d16"))
		{
			text = "1d16";
		}
		else if (num4 > BeamBatchItem.ParseRebarArea("1d18"))
		{
			if (num4 > BeamBatchItem.ParseRebarArea("2d16"))
			{
				if (num4 <= BeamBatchItem.ParseRebarArea("2d18"))
				{
					text = "2d18";
				}
				else
				{
					text = ((!(num4 > BeamBatchItem.ParseRebarArea("2d20"))) ? "2d20" : "2d22");
				}
			}
			else
			{
				text = "2d16";
			}
		}
		else
		{
			text = "1d18";
		}
		if (num2 > 0)
		{
			int num5 = 1;
			int num6 = text.IndexOf("d", StringComparison.OrdinalIgnoreCase);
			if (num6 > 0 && int.TryParse(text.Substring(0, num6).Trim(), out var result))
			{
				num5 = result;
			}
			if (num5 <= num2)
			{
				beamBatchItem_1.BotAddL1 = text;
				beamBatchItem_1.BotAddL2 = "";
			}
			else
			{
				beamBatchItem_1.BotAddL1 = "";
				beamBatchItem_1.BotAddL2 = text;
			}
		}
		else
		{
			beamBatchItem_1.BotAddL1 = "";
			beamBatchItem_1.BotAddL2 = text;
		}
	}

	public void Lpgj87Qw79F()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (selectedBeamSpan.MidItem != null)
			{
				selectedBeamSpan.MidItem.BotAddL1 = "";
				selectedBeamSpan.MidItem.BotAddL2 = "";
				selectedBeamSpan.MidItem.BotAddL3 = "";
			}
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	public void JxHj8OAAnOo()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (QuickTargetIndex == 0 || QuickTargetIndex == 2)
			{
				string string_ = VGLj8aX97KS(selectedBeamSpan, bool_38: true);
				DItj8K6Zuty(selectedBeamSpan.StartItem, bool_38: true, QuickLayerIndex, string_);
				DItj8K6Zuty(selectedBeamSpan.EndItem, bool_38: true, QuickLayerIndex, string_);
			}
			if (QuickTargetIndex == 1 || QuickTargetIndex == 2)
			{
				string string_2 = VGLj8aX97KS(selectedBeamSpan, bool_38: false);
				DItj8K6Zuty(selectedBeamSpan.MidItem, bool_38: false, QuickLayerIndex, string_2);
			}
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	public void LVdj8q9E9Bj()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (QuickTargetIndex == 0 || QuickTargetIndex == 2)
			{
				DItj8K6Zuty(selectedBeamSpan.StartItem, bool_38: true, QuickLayerIndex, "");
				DItj8K6Zuty(selectedBeamSpan.EndItem, bool_38: true, QuickLayerIndex, "");
			}
			if (QuickTargetIndex == 1 || QuickTargetIndex == 2)
			{
				DItj8K6Zuty(selectedBeamSpan.MidItem, bool_38: false, QuickLayerIndex, "");
			}
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	public void yyqj8gJ8j79()
	{
		if (SelectedBeamSpans == null || SelectedBeamSpans.Count == 0)
		{
			return;
		}
		foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
		{
			if (QuickTargetIndex == 0 || QuickTargetIndex == 2)
			{
				XC8j8EErMT3(selectedBeamSpan.StartItem, bool_38: true, QuickLayerIndex);
				XC8j8EErMT3(selectedBeamSpan.EndItem, bool_38: true, QuickLayerIndex);
			}
			if (QuickTargetIndex == 1 || QuickTargetIndex == 2)
			{
				XC8j8EErMT3(selectedBeamSpan.MidItem, bool_38: false, QuickLayerIndex);
			}
			I7Zj84f2Tdy(selectedBeamSpan);
		}
	}

	private string VGLj8aX97KS(BeamSpanSummaryRow beamSpanSummaryRow_1, bool bool_38)
	{
		int value = ((QuickRebarCount <= 0) ? 2 : QuickRebarCount);
		string text = QuickRebarDiam ?? "d18";
		if (!(text == "(Theo Phi Chủ)"))
		{
			return $"{value}{text}";
		}
		object obj;
		if (bool_38)
		{
			if (beamSpanSummaryRow_1 != null)
			{
				BeamBatchItem startItem = beamSpanSummaryRow_1.StartItem;
				if (startItem == null)
				{
					obj = null;
				}
				else
				{
					obj = startItem.TopCS;
					if (obj != null)
					{
						goto IL_0079;
					}
				}
			}
			else
			{
				obj = null;
			}
			if (beamSpanSummaryRow_1 != null)
			{
				BeamBatchItem midItem = beamSpanSummaryRow_1.MidItem;
				if (midItem == null)
				{
					obj = null;
				}
				else
				{
					obj = midItem.TopCS;
					if (obj != null)
					{
						goto IL_0079;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
		else
		{
			if (beamSpanSummaryRow_1 != null)
			{
				BeamBatchItem midItem2 = beamSpanSummaryRow_1.MidItem;
				if (midItem2 == null)
				{
					obj = null;
				}
				else
				{
					obj = midItem2.BotCS;
					if (obj != null)
					{
						goto IL_0079;
					}
				}
			}
			else
			{
				obj = null;
			}
			if (beamSpanSummaryRow_1 != null)
			{
				BeamBatchItem startItem2 = beamSpanSummaryRow_1.StartItem;
				if (startItem2 == null)
				{
					obj = null;
				}
				else
				{
					obj = startItem2.BotCS;
					if (obj != null)
					{
						goto IL_0079;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
		goto IL_0079;
		IL_0079:
		int value2 = 18;
		Match match = Regex.Match((string)obj, "[dD](\\d+)");
		if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
		{
			value2 = result;
		}
		return $"{value}d{value2}";
	}

	private void DItj8K6Zuty(BeamBatchItem beamBatchItem_1, bool bool_38, int int_14, string string_35)
	{
		if (beamBatchItem_1 == null)
		{
			return;
		}
		string text = string_35 ?? "";
		if (bool_38)
		{
			switch (int_14)
			{
			case 2:
				beamBatchItem_1.TopAddL3 = text;
				break;
			case 0:
				beamBatchItem_1.TopAddL1 = text;
				break;
			case 1:
				beamBatchItem_1.TopAddL2 = text;
				break;
			}
		}
		else
		{
			switch (int_14)
			{
			case 2:
				beamBatchItem_1.BotAddL3 = text;
				break;
			case 0:
				beamBatchItem_1.BotAddL1 = text;
				break;
			case 1:
				beamBatchItem_1.BotAddL2 = text;
				break;
			}
		}
	}

	private void XC8j8EErMT3(BeamBatchItem beamBatchItem_1, bool bool_38, int int_14)
	{
		if (beamBatchItem_1 == null)
		{
			return;
		}
		double num = ((!bool_38) ? beamBatchItem_1.AsRequiredBot : beamBatchItem_1.AsRequiredTop);
		double num2 = 0.0;
		if (bool_38)
		{
			num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.TopCS);
			if (int_14 != 0)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.TopAddL1);
			}
			if (int_14 != 1)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.TopAddL2);
			}
			if (int_14 != 2)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.TopAddL3);
			}
		}
		else
		{
			num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.BotCS);
			if (int_14 != 0)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.BotAddL1);
			}
			if (int_14 != 1)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.BotAddL2);
			}
			if (int_14 != 2)
			{
				num2 += BeamBatchItem.ParseRebarArea(beamBatchItem_1.BotAddL3);
			}
		}
		double num3 = num - num2;
		if (num3 > 0.05)
		{
			string text = "2d18";
			if (num3 > BeamBatchItem.ParseRebarArea("1d16"))
			{
				if (num3 > BeamBatchItem.ParseRebarArea("1d18"))
				{
					if (num3 > BeamBatchItem.ParseRebarArea("2d16"))
					{
						if (num3 > BeamBatchItem.ParseRebarArea("2d18"))
						{
							if (num3 > BeamBatchItem.ParseRebarArea("2d20"))
							{
								if (num3 > BeamBatchItem.ParseRebarArea("2d22"))
								{
									text = ((!(num3 > BeamBatchItem.ParseRebarArea("3d20"))) ? "3d20" : "3d22");
								}
								else
								{
									text = "2d22";
								}
							}
							else
							{
								text = "2d20";
							}
						}
						else
						{
							text = "2d18";
						}
					}
					else
					{
						text = "2d16";
					}
				}
				else
				{
					text = "1d18";
				}
			}
			else
			{
				text = "1d16";
			}
			DItj8K6Zuty(beamBatchItem_1, bool_38, int_14, text);
		}
		else
		{
			DItj8K6Zuty(beamBatchItem_1, bool_38, int_14, "");
		}
	}

	public void I7Zj84f2Tdy(BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		if (beamSpanSummaryRow_1 == null || beamSpanSummaryRow_1.StartItem == null || beamSpanSummaryRow_1.MidItem == null || beamSpanSummaryRow_1.EndItem == null)
		{
			return;
		}
		try
		{
			BeamBatchItem startItem = beamSpanSummaryRow_1.StartItem;
			BeamBatchItem midItem = beamSpanSummaryRow_1.MidItem;
			BeamBatchItem endItem = beamSpanSummaryRow_1.EndItem;
			DeflectionInput deflectionInput = new DeflectionInput();
			deflectionInput.b = midItem.b;
			deflectionInput.h = midItem.h;
			deflectionInput.L = startItem.SpanLength;
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(Input.ConcreteGrade);
			deflectionInput.Rb = concrete.Rb;
			deflectionInput.Rbt_ser = concrete.RbtSer;
			deflectionInput.Eb = concrete.Eb;
			deflectionInput.Rb_ser = concrete.Rbn;
			deflectionInput.Es = 200000.0;
			deflectionInput.PhiB_short = 0.176;
			deflectionInput.PhiB = 2.8;
			deflectionInput.NSections = 6;
			deflectionInput.M_nh = new double[7];
			deflectionInput.M_dh = new double[7];
			deflectionInput.X_pos = new double[7];
			deflectionInput.Rebar = new SectionRebarArea[7];
			double num = deflectionInput.L / 6.0;
			double[] m3_7Points_Sls = startItem.M3_7Points_Sls;
			double[] m3_7Points_Long = startItem.M3_7Points_Long;
			double double_ = startItem.SpanLength / 1000.0;
			double double_2 = b4UjuFv4QQC(startItem, bool_38: false);
			double double_3 = b4UjuFv4QQC(midItem, bool_38: false);
			double double_4 = b4UjuFv4QQC(endItem, bool_38: false);
			double double_5 = b4UjuFv4QQC(startItem, bool_38: true);
			double double_6 = b4UjuFv4QQC(midItem, bool_38: true);
			double double_7 = b4UjuFv4QQC(endItem, bool_38: true);
			for (int i = 0; i < 7; i++)
			{
				deflectionInput.X_pos[i] = (double)i * num;
				if (m3_7Points_Sls == null || m3_7Points_Sls.Length < 7)
				{
					deflectionInput.M_nh[i] = Math.Round(puTjuAPb2xR((double)i * (num / 1000.0), double_, double_2, double_3, double_4), 2);
				}
				else
				{
					deflectionInput.M_nh[i] = m3_7Points_Sls[i];
				}
				if (m3_7Points_Long == null || m3_7Points_Long.Length < 7)
				{
					deflectionInput.M_dh[i] = Math.Round(puTjuAPb2xR((double)i * (num / 1000.0), double_, double_5, double_6, double_7), 2);
				}
				else
				{
					deflectionInput.M_dh[i] = m3_7Points_Long[i];
				}
				BeamBatchItem beamBatchItem = midItem;
				if (i > 1)
				{
					if (i >= 5)
					{
						beamBatchItem = endItem;
					}
				}
				else
				{
					beamBatchItem = startItem;
				}
				bool flag = deflectionInput.M_nh[i] < 0.0;
				deflectionInput.Rebar[i] = new SectionRebarArea
				{
					As_compress = (flag ? (BeamBatchItem.ParseRebarArea(beamBatchItem.RebarProvidedBot) * 100.0) : (BeamBatchItem.ParseRebarArea(beamBatchItem.RebarProvidedTop) * 100.0)),
					As_tension = ((!flag) ? (BeamBatchItem.ParseRebarArea(beamBatchItem.RebarProvidedBot) * 100.0) : (BeamBatchItem.ParseRebarArea(beamBatchItem.RebarProvidedTop) * 100.0)),
					a = ((!flag) ? beamBatchItem.ACalcBot : beamBatchItem.ACalcTop),
					a_prime = (flag ? beamBatchItem.ACalcBot : beamBatchItem.ACalcTop)
				};
			}
			DeflectionResult rX5HZKjhddnLFD5y5nb3 = TinhDamTCVNBeamDeflectionCalculator.Calculate(deflectionInput);
			beamSpanSummaryRow_1.Deflection = Math.Round(rX5HZKjhddnLFD5y5nb3.Deflection, 2);
			beamSpanSummaryRow_1.DeflectionLimit = Math.Round(rX5HZKjhddnLFD5y5nb3.DeflectionLimit, 2);
			beamSpanSummaryRow_1.IsPassDeflection = rX5HZKjhddnLFD5y5nb3.IsOk;
		}
		catch
		{
			beamSpanSummaryRow_1.Deflection = 0.0;
			beamSpanSummaryRow_1.DeflectionLimit = 0.0;
			beamSpanSummaryRow_1.IsPassDeflection = true;
		}
	}

	private void QThj8oGMiVw(object object_1)
	{
		if (object_1 is BeamSpanSummaryRow beamSpanSummaryRow)
		{
			Vksj5iFqYqb(beamSpanSummaryRow);
			if (beamSpanSummaryRow.StartItem != null)
			{
				SelectedBatchItem = beamSpanSummaryRow.StartItem;
			}
			MainTabSelectedIndex = 2;
		}
	}

	private void kMtj8kilTpI(object object_1)
	{
		if (object_1 is BeamSpanSummaryRow beamSpanSummaryRow)
		{
			SelectedSpanForDetail = beamSpanSummaryRow;
			FaNj8ApmCFB(beamSpanSummaryRow);
			if (beamSpanSummaryRow.StartItem != null)
			{
				SelectedBatchItem = beamSpanSummaryRow.StartItem;
			}
			ShowBeamDetailPanel = true;
			MainTabSelectedIndex = 3;
		}
	}

	public void FaNj8ApmCFB(BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		if (beamSpanSummaryRow_1 == null || beamSpanSummaryRow_1.StartItem == null || beamSpanSummaryRow_1.MidItem == null || beamSpanSummaryRow_1.EndItem == null)
		{
			return;
		}
		try
		{
			DetailFlexureStart = PbHj5nqaRZ6(beamSpanSummaryRow_1.StartItem);
			DetailFlexureMid = PbHj5nqaRZ6(beamSpanSummaryRow_1.MidItem);
			DetailFlexureEnd = PbHj5nqaRZ6(beamSpanSummaryRow_1.EndItem);
			DetailShearStart = aQ9j5suyFBS(beamSpanSummaryRow_1.StartItem);
			DetailShearMid = aQ9j5suyFBS(beamSpanSummaryRow_1.MidItem);
			DetailShearEnd = aQ9j5suyFBS(beamSpanSummaryRow_1.EndItem);
			DetailCrackStart = yJtj5C4r4UF(beamSpanSummaryRow_1.StartItem);
			DetailCrackMid = yJtj5C4r4UF(beamSpanSummaryRow_1.MidItem);
			DetailCrackEnd = yJtj5C4r4UF(beamSpanSummaryRow_1.EndItem);
			p9yj8FZo8PD(beamSpanSummaryRow_1);
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi khi tinh toan chi tiet: " + ex.Message;
		}
	}

	public void p9yj8FZo8PD(BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		_003C_003Ec__DisplayClass869_0 CS_0024_003C_003E8__locals29 = new _003C_003Ec__DisplayClass869_0();
		CS_0024_003C_003E8__locals29.NHYB1SF7stY = this;
		if (beamSpanSummaryRow_1 == null || beamSpanSummaryRow_1.StartItem == null || beamSpanSummaryRow_1.MidItem == null || beamSpanSummaryRow_1.EndItem == null)
		{
			return;
		}
		try
		{
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(Input.ConcreteGrade);
			RebarProperties b05F6bjIu0jYBC0XB7u2_ = MaterialPropertyTables.yBfjIkkTI0I(Input.LongitudinalRebarGrade);
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm = new List<BeamCheckDetailRow>();
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(OK5j8Ykv67h(1, "Gối trái", beamSpanSummaryRow_1.StartItem, DetailFlexureStart, concrete, b05F6bjIu0jYBC0XB7u2_));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(OK5j8Ykv67h(2, "Giữa nhịp", beamSpanSummaryRow_1.MidItem, DetailFlexureMid, concrete, b05F6bjIu0jYBC0XB7u2_));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(OK5j8Ykv67h(3, "Gối phải", beamSpanSummaryRow_1.EndItem, DetailFlexureEnd, concrete, b05F6bjIu0jYBC0XB7u2_));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(bgJj8dKAFDg(4, "Gối trái", beamSpanSummaryRow_1.StartItem, concrete));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(bgJj8dKAFDg(5, "Gối phải", beamSpanSummaryRow_1.EndItem, concrete));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(XHsj8pO1L4m(6, "Gối trái", beamSpanSummaryRow_1.StartItem, DetailShearStart));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(XHsj8pO1L4m(7, "Gối phải", beamSpanSummaryRow_1.EndItem, DetailShearEnd));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(UJej8tM2CMw(8, "Gối trái", beamSpanSummaryRow_1.StartItem, DetailCrackStart));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(UJej8tM2CMw(9, "Giữa nhịp", beamSpanSummaryRow_1.MidItem, DetailCrackMid));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(UJej8tM2CMw(10, "Gối phải", beamSpanSummaryRow_1.EndItem, DetailCrackEnd));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(AhBj8zSFsqQ(11, beamSpanSummaryRow_1));
			CS_0024_003C_003E8__locals29.vDrB1WDGVKm.Add(fYrj5V732ZP(12, "Giữa nhịp", beamSpanSummaryRow_1.MidItem));
			System.Windows.Application current = System.Windows.Application.Current;
			object obj;
			if (current != null)
			{
				obj = ((DispatcherObject)current).Dispatcher;
				if (obj != null)
				{
					goto IL_01f9;
				}
			}
			else
			{
				obj = null;
			}
			obj = Dispatcher.CurrentDispatcher;
			goto IL_01f9;
			IL_01f9:
			Dispatcher val = (Dispatcher)obj;
			if (!val.CheckAccess())
			{
				val.Invoke((Action)(() =>
				{
					CS_0024_003C_003E8__locals29.NHYB1SF7stY.flZj17uH5YI.Clear();
					foreach (BeamCheckDetailRow item in CS_0024_003C_003E8__locals29.vDrB1WDGVKm)
					{
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.flZj17uH5YI.Add(item);
					}
					BeamCheckDetailRow beamCheckDetailRow = CS_0024_003C_003E8__locals29.vDrB1WDGVKm.OrderByDescending((BeamCheckDetailRow x) => x.Ratio).FirstOrDefault();
					if (beamCheckDetailRow == null)
					{
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.MaxAuditRatio = 0.0;
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.MaxAuditRatioText = "0.0%";
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.GoverningCheckSummary = "";
					}
					else
					{
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.MaxAuditRatio = beamCheckDetailRow.Ratio;
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.MaxAuditRatioText = $"{beamCheckDetailRow.RatioPercentText} ({beamCheckDetailRow.Category} - {beamCheckDetailRow.Location})";
						CS_0024_003C_003E8__locals29.NHYB1SF7stY.GoverningCheckSummary = $"{beamCheckDetailRow.Category} ({beamCheckDetailRow.Location}): {beamCheckDetailRow.Substitution}";
					}
					CS_0024_003C_003E8__locals29.NHYB1SF7stY.IsOverallAuditPass = CS_0024_003C_003E8__locals29.vDrB1WDGVKm.All((BeamCheckDetailRow x) => x.State == BeamCheckState.Pass || x.State == BeamCheckState.Info);
					CS_0024_003C_003E8__locals29.NHYB1SF7stY.OverallAuditStatusText = ((!CS_0024_003C_003E8__locals29.NHYB1SF7stY.IsOverallAuditPass) ? "KHÔNG ĐẠT - CẦN ĐIỀU CHỈNH TIẾT DIỆN HOẶC CỐT THÉP" : "ĐẠT TOÀN DIỆN (TCVN 5574:2018)");
				}));
			}
			else
			{
				CS_0024_003C_003E8__locals29.mgfB1yfPdjC();
			}
		}
		catch (Exception)
		{
		}
	}

	private BeamCheckDetailRow OK5j8Ykv67h(int int_14, string string_35, BeamBatchItem beamBatchItem_1, BeamFlexureResult beamFlexureResult_3, ConcreteProperties concreteProperties_0, RebarProperties rebarProperties_0)
	{
		double value = Math.Max(Math.Abs(beamBatchItem_1.MomentTop), Math.Abs(beamBatchItem_1.MomentBot));
		bool flag = Math.Abs(beamBatchItem_1.MomentTop) >= Math.Abs(beamBatchItem_1.MomentBot);
		double num = ((!flag) ? beamBatchItem_1.AsProvidedBotArea : beamBatchItem_1.AsProvidedTopArea) * 100.0;
		double num2 = ((!flag) ? beamBatchItem_1.AsProvidedTopArea : beamBatchItem_1.AsProvidedBotArea) * 100.0;
		double num3 = ((!flag) ? beamBatchItem_1.ACalcBot : beamBatchItem_1.ACalcTop);
		double num4 = ((!flag) ? beamBatchItem_1.ACalcTop : beamBatchItem_1.ACalcBot);
		double num5 = ((beamBatchItem_1.b <= 0.0) ? 200.0 : beamBatchItem_1.b);
		double num6 = ((beamBatchItem_1.h <= 0.0) ? 400.0 : beamBatchItem_1.h);
		double num7 = Math.Max(10.0, num6 - num3);
		double rb = concreteProperties_0.Rb;
		double rs = rebarProperties_0.Rs;
		double rsc = rebarProperties_0.Rsc;
		double xiR = rebarProperties_0.XiR;
		double num8 = ((rb * num5 <= 0.0) ? 0.0 : ((rs * num - rsc * num2) / (rb * num5)));
		if (!(num8 >= 0.0))
		{
			num8 = 0.0;
		}
		double num9 = xiR * num7;
		if (!(num8 <= num9))
		{
			num8 = num9;
		}
		double num10 = 0.0;
		if (!(num <= 0.0))
		{
			num10 = (rb * num5 * num8 * (num7 - 0.5 * num8) + rsc * num2 * Math.Max(0.0, num7 - num4)) / 1000000.0;
		}
		if (!(num10 >= 0.0001) && num > 0.0)
		{
			num10 = rs * num * (num7 - 0.5 * Math.Min(num7 * 0.1, 40.0)) / 1000000.0;
		}
		double num11 = Math.Round(value, 2);
		double num12 = Math.Round(num10, 2);
		double num13;
		if (num12 <= 0.0001)
		{
			num13 = ((num11 <= 0.0) ? 0.0 : 9.99);
		}
		else
		{
			num13 = num11 / num12;
		}
		bool flag2 = num13 <= 1.0;
		string value2 = (flag ? beamBatchItem_1.RebarProvidedTop : beamBatchItem_1.RebarProvidedBot);
		string formula = "M ≤ M_u = R_b·b·x·(h₀ - 0.5x) + R_sc·A'_s·(h₀ - a')";
		string substitution = $"M = {num11:F1} kNm ≤ Mu = {num12:F1} kNm ({value2}, As={num / 100.0:F2}cm², b={num5:F0}, h₀={num7:F0})";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "FLEX_" + string_35.ToUpperInvariant(),
			Category = "Khả năng chịu uốn (TTGH 1)",
			Clause = "Mục 8.1.2.2",
			Location = string_35,
			Formula = formula,
			Substitution = substitution,
			Demand = num11,
			Capacity = num12,
			Unit = "kNm",
			Ratio = num13,
			State = ((!flag2) ? BeamCheckState.Fail : BeamCheckState.Pass),
			StatusText = ((!flag2) ? "KHÔNG ĐẠT" : "ĐẠT"),
			GoverningCombo = (SelectedUlsCombo ?? "ULS")
		};
	}

	private BeamCheckDetailRow bgJj8dKAFDg(int int_14, string string_35, BeamBatchItem beamBatchItem_1, ConcreteProperties concreteProperties_0)
	{
		double value = Math.Abs(beamBatchItem_1.ShearQ);
		double num = ((beamBatchItem_1.b <= 0.0) ? 200.0 : beamBatchItem_1.b);
		double num2 = ((beamBatchItem_1.h <= 0.0) ? 400.0 : beamBatchItem_1.h);
		double num3 = Math.Max(10.0, num2 - Math.Max(beamBatchItem_1.ACalcTop, beamBatchItem_1.ACalcBot));
		double rb = concreteProperties_0.Rb;
		double value2 = 0.3 * rb * num * num3 / 1000.0;
		double num4 = Math.Round(value, 2);
		double num5 = Math.Round(value2, 2);
		double num6 = ((num5 <= 0.0001) ? 0.0 : (num4 / num5));
		bool flag = num6 <= 1.0;
		string formula = "Q ≤ Q_max = 0.3·R_b·b·h₀";
		string substitution = $"Q = {num4:F1} kN ≤ Qmax = {num5:F1} kN (Rb={rb:F2} MPa, b={num:F0}, h₀={num3:F0})";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "CRUSH_" + string_35.ToUpperInvariant(),
			Category = "Nén dải bê tông xiên (TTGH 1)",
			Clause = "Mục 8.1.5.1",
			Location = string_35,
			Formula = formula,
			Substitution = substitution,
			Demand = num4,
			Capacity = num5,
			Unit = "kN",
			Ratio = num6,
			State = ((!flag) ? BeamCheckState.Fail : BeamCheckState.Pass),
			StatusText = ((!flag) ? "KHÔNG ĐẠT" : "ĐẠT"),
			GoverningCombo = (SelectedUlsCombo ?? "ULS")
		};
	}

	private BeamCheckDetailRow XHsj8pO1L4m(int int_14, string string_35, BeamBatchItem beamBatchItem_1, BeamShearResult beamShearResult_3)
	{
		double value = Math.Abs(beamBatchItem_1.ShearQ);
		double num;
		if (beamBatchItem_1.QuProvided <= 0.0)
		{
			num = ((beamShearResult_3 != null) ? Math.Round(beamShearResult_3.Qb + beamShearResult_3.QswProvided, 2) : 0.0);
		}
		else
		{
			num = beamBatchItem_1.QuProvided;
		}
		if (!(num > 0.0) && beamShearResult_3 != null && beamShearResult_3.QbMin > 0.0)
		{
			num = beamShearResult_3.QbMin;
		}
		double num2 = Math.Round(value, 2);
		double num3 = Math.Round(num, 2);
		double num4;
		if (num3 <= 0.0001)
		{
			num4 = ((!(num2 <= 0.0)) ? 9.99 : 0.0);
		}
		else
		{
			num4 = num2 / num3;
		}
		bool flag = num4 <= 1.0;
		string value2 = (string.IsNullOrEmpty(beamBatchItem_1.StirrupProvided) ? "d8a150" : beamBatchItem_1.StirrupProvided);
		string formula = "Q ≤ Q_u = Q_b + Q_sw";
		string substitution = $"Q = {num2:F1} kN ≤ Qu = {num3:F1} kN (Đai {value2}, Qb={beamShearResult_3?.Qb:F1}kN, Qsw={beamShearResult_3?.QswProvided:F1}kN)";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "SHEAR_" + string_35.ToUpperInvariant(),
			Category = "Cắt tiết diện nghiêng (TTGH 1)",
			Clause = "Mục 8.1.5.2",
			Location = string_35,
			Formula = formula,
			Substitution = substitution,
			Demand = num2,
			Capacity = num3,
			Unit = "kN",
			Ratio = num4,
			State = ((!flag) ? BeamCheckState.Fail : BeamCheckState.Pass),
			StatusText = ((!flag) ? "KHÔNG ĐẠT" : "ĐẠT"),
			GoverningCombo = (SelectedUlsCombo ?? "ULS")
		};
	}

	private BeamCheckDetailRow UJej8tM2CMw(int int_14, string string_35, BeamBatchItem beamBatchItem_1, CrackCheckResult crackCheckResult_3)
	{
		double value = crackCheckResult_3?.AcrcLong ?? Math.Max(beamBatchItem_1.CrackWidthTop, beamBatchItem_1.CrackWidthBot);
		double value2 = ((crackCheckResult_3 == null || crackCheckResult_3.AcrcLimitLong <= 0.0) ? 0.3 : crackCheckResult_3.AcrcLimitLong);
		double num = Math.Round(value, 3);
		double num2 = Math.Round(value2, 2);
		double num3 = ((num2 <= 0.0001) ? 0.0 : (num / num2));
		bool flag = num3 <= 1.0;
		string formula = "a_crc,long ≤ [a_crc] = 0.30 mm";
		string substitution = $"acrc = {num:F3} mm ≤ [acrc] = {num2:F2} mm (tác dụng dài hạn)";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "CRACK_" + string_35.ToUpperInvariant(),
			Category = "Bề rộng vết nứt dài hạn (TTGH 2)",
			Clause = "Mục 8.2.2",
			Location = string_35,
			Formula = formula,
			Substitution = substitution,
			Demand = num,
			Capacity = num2,
			Unit = "mm",
			Ratio = num3,
			State = ((!flag) ? BeamCheckState.Fail : BeamCheckState.Pass),
			StatusText = (flag ? "ĐẠT" : "KHÔNG ĐẠT"),
			GoverningCombo = (SelectedSlsLongCombo ?? "SLS")
		};
	}

	private BeamCheckDetailRow AhBj8zSFsqQ(int int_14, BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		double deflection = beamSpanSummaryRow_1.Deflection;
		double value = ((beamSpanSummaryRow_1.DeflectionLimit <= 0.0) ? (beamSpanSummaryRow_1.SpanLength / 250.0) : beamSpanSummaryRow_1.DeflectionLimit);
		double num = Math.Round(deflection, 2);
		double num2 = Math.Round(value, 2);
		double num3 = ((num2 <= 0.0001) ? 0.0 : (num / num2));
		bool flag = num3 <= 1.0;
		string formula = "f ≤ [f] = L / 250 (Simpson TCVN)";
		string substitution = $"f = {num:F2} mm ≤ [f] = {num2:F2} mm (L = {beamSpanSummaryRow_1.SpanLength:F0} mm)";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "DEFLECTION",
			Category = "Độ võng dài hạn (TTGH 2)",
			Clause = "Mục 8.2.3",
			Location = "Toàn nhịp",
			Formula = formula,
			Substitution = substitution,
			Demand = num,
			Capacity = num2,
			Unit = "mm",
			Ratio = num3,
			State = ((!flag) ? BeamCheckState.Fail : BeamCheckState.Pass),
			StatusText = ((!flag) ? "KHÔNG ĐẠT" : "ĐẠT"),
			GoverningCombo = (SelectedSlsLongCombo ?? "SLS")
		};
	}

	private BeamCheckDetailRow fYrj5V732ZP(int int_14, string string_35, BeamBatchItem beamBatchItem_1)
	{
		double num = ((beamBatchItem_1.b <= 0.0) ? 200.0 : beamBatchItem_1.b);
		double num2 = ((beamBatchItem_1.h <= 0.0) ? 400.0 : beamBatchItem_1.h);
		double num3 = Math.Max(10.0, num2 - Math.Max(beamBatchItem_1.ACalcTop, beamBatchItem_1.ACalcBot));
		double num4 = Math.Max(beamBatchItem_1.AsProvidedTopArea, beamBatchItem_1.AsProvidedBotArea) * 100.0;
		double num5 = Math.Round((!(num3 <= 0.0) && !(num <= 0.0)) ? (num4 / (num * num3) * 100.0) : 0.0, 2);
		double num6 = 2.5;
		double ratio = num5 / num6;
		bool flag = !(num5 < 0.1) && num5 <= num6;
		string formula = "μ_min = 0.1% ≤ μ = A_s / (b·h₀) ≤ μ_max = 2.5%";
		string substitution = $"μ = {num5:F2}% (As={num4 / 100.0:F2} cm², b={num:F0}, h₀={num3:F0})";
		return new BeamCheckDetailRow
		{
			Index = int_14,
			Key = "RATIO_" + string_35.ToUpperInvariant(),
			Category = "Hàm lượng cốt thép",
			Clause = "Mục 10.3",
			Location = string_35,
			Formula = formula,
			Substitution = substitution,
			Demand = num5,
			Capacity = num6,
			Unit = "%",
			Ratio = ratio,
			State = ((!flag) ? ((!(num5 <= num6)) ? BeamCheckState.Fail : BeamCheckState.Review) : BeamCheckState.Pass),
			StatusText = (flag ? "ĐẠT" : ((num5 <= num6) ? "DƯỚI MIN" : "VƯỢT MAX")),
			GoverningCombo = "-"
		};
	}

	private BeamFlexureResult PbHj5nqaRZ6(BeamBatchItem beamBatchItem_1)
	{
		double double_ = Math.Max(Math.Abs(beamBatchItem_1.MomentTop), Math.Abs(beamBatchItem_1.MomentBot));
		double double_2 = ((Math.Abs(beamBatchItem_1.MomentTop) <= Math.Abs(beamBatchItem_1.MomentBot)) ? beamBatchItem_1.ACalcBot : beamBatchItem_1.ACalcTop);
		BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(JCpj5ZFaSwl(beamBatchItem_1, double_, double_2));
		beamFlexureResult2.Message = $"Thép y/c: {beamFlexureResult2.AsRequired:F2} cm2 | Bố trí: Top: {beamBatchItem_1.RebarProvidedTop} ({beamBatchItem_1.AsProvidedTopArea:F2} cm2), Bot: {beamBatchItem_1.RebarProvidedBot} ({beamBatchItem_1.AsProvidedBotArea:F2} cm2)\n\n" + beamFlexureResult2.Message;
		beamFlexureResult2.RebarVal = "T: " + beamBatchItem_1.RebarProvidedTop + " | B: " + beamBatchItem_1.RebarProvidedBot;
		beamFlexureResult2.AsProvVal = $"T: {beamBatchItem_1.AsProvidedTopArea:F2} | B: {beamBatchItem_1.AsProvidedBotArea:F2}";
		return beamFlexureResult2;
	}

	private BeamShearResult aQ9j5suyFBS(BeamBatchItem beamBatchItem_1)
	{
		BeamDesignInput beamDesignInput = JCpj5ZFaSwl(beamBatchItem_1, 0.0, Math.Max(beamBatchItem_1.ACalcTop, beamBatchItem_1.ACalcBot));
		beamDesignInput.ShearQ = beamBatchItem_1.ShearQ;
		return BeamShearCalculator.Calculate(beamDesignInput);
	}

	private void VNaj5HG7ZCg(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 != null && Input != null)
		{
			try
			{
				BeamShearResult beamShearResult = aQ9j5suyFBS(beamBatchItem_1);
				beamBatchItem_1.QuProvided = Math.Round(beamShearResult.Qb + beamShearResult.QswProvided, 2);
				beamBatchItem_1.QswRequired = beamShearResult.QswRequired;
				beamBatchItem_1.IsPassShear = beamShearResult.IsPass;
			}
			catch
			{
				beamBatchItem_1.QuProvided = 0.0;
				beamBatchItem_1.IsPassShear = false;
			}
		}
	}

	private void beej5UKp89x(object sender, EventArgs e)
	{
		if (!cE5j1LwZthC)
		{
			VNaj5HG7ZCg(sender as BeamBatchItem);
		}
	}

	private void f4Fj5Lwfk4H(object sender, PropertyChangedEventArgs e)
	{
		if (cE5j1LwZthC || (e.PropertyName != "ConcreteGrade" && e.PropertyName != "StirrupRebarGrade"))
		{
			return;
		}
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			VNaj5HG7ZCg(batchItem);
		}
		if (SelectedSpanForDetail != null)
		{
			FaNj8ApmCFB(SelectedSpanForDetail);
		}
		wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
	}

	private CrackCheckResult yJtj5C4r4UF(BeamBatchItem beamBatchItem_1)
	{
		if (!(Math.Abs(beamBatchItem_1.MomentServiceLTop) <= 0.0) || Math.Abs(beamBatchItem_1.MomentServiceSTop) > 0.0 || Math.Abs(beamBatchItem_1.MomentServiceLBot) > 0.0 || Math.Abs(beamBatchItem_1.MomentServiceSBot) > 0.0)
		{
			bool flag;
			double double_ = ((!(flag = Math.Max(Math.Abs(beamBatchItem_1.MomentServiceSTop), Math.Abs(beamBatchItem_1.MomentServiceLTop)) > Math.Max(Math.Abs(beamBatchItem_1.MomentServiceSBot), Math.Abs(beamBatchItem_1.MomentServiceLBot)))) ? beamBatchItem_1.MomentBot : beamBatchItem_1.MomentTop);
			double double_2 = ((!flag) ? beamBatchItem_1.ACalcBot : beamBatchItem_1.ACalcTop);
			double double_3 = ((!flag) ? beamBatchItem_1.MomentServiceSBot : beamBatchItem_1.MomentServiceSTop);
			double double_4 = ((!flag) ? beamBatchItem_1.MomentServiceLBot : beamBatchItem_1.MomentServiceLTop);
			string string_ = ((!flag) ? beamBatchItem_1.RebarProvidedBot : beamBatchItem_1.RebarProvidedTop);
			double asProvided = (flag ? beamBatchItem_1.AsProvidedTopArea : beamBatchItem_1.AsProvidedBotArea);
			double aspProvided = ((!flag) ? beamBatchItem_1.AsProvidedTopArea : beamBatchItem_1.AsProvidedBotArea);
			double a = ((!flag) ? beamBatchItem_1.ACalcBot : beamBatchItem_1.ACalcTop);
			double a_p = ((!flag) ? beamBatchItem_1.ACalcTop : beamBatchItem_1.ACalcBot);
			BeamDesignInput beamDesignInput = JCpj5ZFaSwl(beamBatchItem_1, double_, double_2, double_3, double_4);
			beamDesignInput.LongitudinalBarDiameter = Qolj53nbrry(string_);
			CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, asProvided, aspProvided, a, a_p);
			crackCheckResult.RebarVal = ((!flag) ? ("Lớp kéo (Bot): " + beamBatchItem_1.RebarProvidedBot) : ("Lớp kéo (Top): " + beamBatchItem_1.RebarProvidedTop));
			return crackCheckResult;
		}
		return new CrackCheckResult
		{
			IsPass = true,
			Message = "Khong co moment SLS, khong nut.",
			AcrcShort = 0.0,
			AcrcLong = 0.0
		};
	}

	public void Vksj5iFqYqb(BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		if (beamSpanSummaryRow_1 == null || beamSpanSummaryRow_1.StartItem == null || beamSpanSummaryRow_1.MidItem == null || beamSpanSummaryRow_1.EndItem == null)
		{
			return;
		}
		BeamBatchItem startItem = beamSpanSummaryRow_1.StartItem;
		BeamBatchItem midItem = beamSpanSummaryRow_1.MidItem;
		BeamBatchItem endItem = beamSpanSummaryRow_1.EndItem;
		DeflectionVM.BeamName = startItem.RevitBeamName;
		DeflectionVM.b = startItem.b;
		DeflectionVM.h = startItem.h;
		DeflectionVM.L = startItem.SpanLength / 1000.0;
		DeflectionVM.abv = startItem.Cover;
		DeflectionVM.a_prime_bv = startItem.Cover;
		DeflectionVM.StirrupDiam = startItem.StirrupDiam;
		DeflectionVM.ConcreteGrade = Input.ConcreteGrade.ToString();
		DeflectionVM.RebarGrade = Input.LongitudinalRebarGrade.ToString();
		double l = DeflectionVM.L;
		double num = l / 6.0;
		double double_ = U18jud6HrKb(startItem, bool_38: false);
		double double_2 = U18jud6HrKb(midItem, bool_38: false);
		double double_3 = U18jud6HrKb(endItem, bool_38: false);
		double double_4 = U18jud6HrKb(startItem, bool_38: true);
		double double_5 = U18jud6HrKb(midItem, bool_38: true);
		double double_6 = U18jud6HrKb(endItem, bool_38: true);
		double[] m3_7Points_Sls = startItem.M3_7Points_Sls;
		double[] m3_7Points_Long = startItem.M3_7Points_Long;
		for (int i = 0; i < 7; i++)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			num2 = ((m3_7Points_Sls != null && m3_7Points_Sls.Length == 7) ? Math.Round(m3_7Points_Sls[i], 2) : Math.Round(osMjuYiKPcd((double)i * num, l, double_, double_2, double_3), 2));
			num3 = ((m3_7Points_Long != null && m3_7Points_Long.Length == 7) ? Math.Round(m3_7Points_Long[i], 2) : Math.Round(osMjuYiKPcd((double)i * num, l, double_4, double_5, double_6), 2));
			DeflectionVM.Points[i].M1 = num2;
			DeflectionVM.Points[i].M2 = num3;
			BeamBatchItem beamBatchItem = midItem;
			if (i > 1)
			{
				if (i >= 5)
				{
					beamBatchItem = endItem;
				}
			}
			else
			{
				beamBatchItem = startItem;
			}
			DeflectionVM.Points[i].TopRebar = beamBatchItem.RebarProvidedTop ?? "";
			DeflectionVM.Points[i].BotRebar = beamBatchItem.RebarProvidedBot ?? "";
		}
		if (DeflectionVM.CalculateCommand != null && DeflectionVM.CalculateCommand.CanExecute(null))
		{
			DeflectionVM.CalculateCommand.Execute(null);
		}
	}

	private void qjMj5eW6Xql(object object_1)
	{
		EtabsInstances.Clear();
		foreach (EtabsInstanceItem item in EtabsConnection.Sohj07dGpD9())
		{
			EtabsInstances.Add(item);
		}
		if (EtabsInstances.Count > 0)
		{
			SelectedEtabsInstance = EtabsInstances[0];
		}
		StatusMessage = $"Đã quét thấy {EtabsInstances.Count} cửa sổ ETABS.";
	}

	private void AS8j5lTUamC(object object_1)
	{
		SafeInstances.Clear();
		foreach (SafeProcessInfo item in SafeConnector.dLAjWmoBfZc())
		{
			SafeInstances.Add(item);
		}
		if (SafeInstances.Count > 0)
		{
			SelectedSafeInstance = SafeInstances[0];
		}
		StatusMessage = $"Đã quét thấy {SafeInstances.Count} cửa sổ SAFE.";
	}

	private void oTvj5Mt1JDh(object object_1)
	{
		if (WhmjWEn1hxv(bool_38: true, "kết nối SAFE"))
		{
			StatusMessage = "Dang ket noi SAFE...";
			njSj1s5ZDqq.Request = BatchBeamRequestId.LoadSafeCombos;
			YnUj1H1NTte.Raise();
		}
	}

	public void O9vj59kF69O(UIApplication uiapplication_0)
	{
		try
		{
			SafeConnector safeConnector = ((YSjjqRT8aQr == null) ? new SafeConnector() : new SafeConnector(YSjjqRT8aQr.Pid));
			List<string> list = safeConnector.kpejWN53ERY();
			EtabsLoadCombos.Clear();
			foreach (string item5 in list)
			{
				EtabsLoadCombos.Add(item5);
			}
			if (EtabsLoadCombos.Count > 0)
			{
				SelectedUlsCombo = EtabsLoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("ULS") || c.ToUpper().Contains("BAO")) ?? EtabsLoadCombos[0];
				SelectedSlsCombo = EtabsLoadCombos.FirstOrDefault((string c) =>
				{
					if (c.ToUpper().Contains("SLS1"))
					{
						return true;
					}
					return c.ToUpper().Contains("SLS") && !c.ToUpper().Contains("LONG");
				});
				SelectedSlsLongCombo = EtabsLoadCombos.FirstOrDefault((string c) => c.ToUpper().Contains("LONG") || c.ToUpper().Contains("SLS2") || c.ToUpper().Contains("DH"));
			}
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = safeConnector.cJfjWRQdjMG();
				List<double> item = tuple.Item1;
				List<string> item2 = tuple.Item2;
				List<double> item3 = tuple.Item3;
				List<string> item4 = tuple.Item4;
				GridXs = item;
				GridXNames = item2;
				GridYs = item3;
				GridYNames = item4;
				StatusMessage = $"Da tai {EtabsLoadCombos.Count} Combos. Luoi: {item.Count}X + {item3.Count}Y.";
			}
			catch
			{
				StatusMessage = $"Da tai {EtabsLoadCombos.Count} Combos.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi ket noi SAFE: " + ex.Message;
		}
	}

	private void Qg1j5xcpkaq(object object_1)
	{
		if (WhmjWEn1hxv(bool_38: true, "lấy nội lực SAFE"))
		{
			StatusMessage = "Dang quet dam tren SAFE...";
			njSj1s5ZDqq.Request = BatchBeamRequestId.CreateSafeBatch;
			YnUj1H1NTte.Raise();
		}
	}

	public void M2wj5m9NFyB(UIApplication uiapplication_0)
	{
		try
		{
			if (!IsSafeMode)
			{
				StatusMessage = "Da dung lay noi luc SAFE: che do da thay doi.";
				return;
			}
			SafeConnector safeConnector = ((YSjjqRT8aQr == null) ? new SafeConnector() : new SafeConnector(YSjjqRT8aQr.Pid));
			List<string> list = safeConnector.wM4jWclPL8v();
			if (list.Count == 0)
			{
				StatusMessage = "Khong co frame nao duoc chon tren SAFE!";
				System.Windows.MessageBox.Show("Không tìm thấy dầm/móng nào đang được chọn trên mô hình SAFE!\n\nVui lòng quay sang cửa sổ SAFE, quét chọn các dầm cần tính rồi bấm nút lại.", "Chưa chọn đối tượng SAFE", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			BatchItems.Clear();
			ColumnPlanItems.Clear();
			PlanSlabs.Clear();
			StoryList.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			List<string> list2 = new List<string>();
			int num = 0;
			int num2 = 0;
			foreach (string item5 in list)
			{
				if (!safeConnector.r3PjWZdYxL1(item5, out var double_, out var double_2))
				{
					continue;
				}
				double num3 = Math.Abs(double_2[0] - double_[0]);
				double num4 = Math.Abs(double_2[1] - double_[1]);
				double num5 = Math.Abs(double_2[2] - double_[2]);
				double double_3 = Math.Round(Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5) * 1000.0, 0);
				string text = safeConnector.L1ajWTiMuxY(item5);
				string text2 = "";
				try
				{
					string Label = "";
					string Story = "";
					safeConnector.SapModel?.FrameObj.GetLabelFromName(item5, ref Label, ref Story);
					text2 = Story ?? "";
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(text2))
				{
					hashSet.Add(text2);
				}
				if (!(num5 <= 0.3) && num3 + num4 < 0.3)
				{
					double centerX = (double_[0] + double_2[0]) / 2.0;
					double centerY = (double_[1] + double_2[1]) / 2.0;
					double double_4 = 0.0;
					double double_5 = 0.0;
					double double_6 = 0.0;
					safeConnector.Y8mjWPETiZP(item5, out double_4, out double_5, out double_6);
					if (!(double_4 > 0.0))
					{
						double_4 = 300.0;
					}
					if (!(double_5 > 0.0))
					{
						double_5 = 300.0;
					}
					double Ang = 0.0;
					bool Advanced = false;
					cSapModel sapModel = safeConnector.SapModel;
					if (sapModel != null)
					{
						try
						{
							sapModel.FrameObj.GetLocalAxes(item5, ref Ang, ref Advanced);
						}
						catch
						{
						}
					}
					ColumnPlanItems.Add(new PlanColumnItem
					{
						Name = item5,
						Label = text,
						StoryName = text2,
						CenterX = centerX,
						CenterY = centerY,
						ZMin = Math.Min(double_[2], double_2[2]),
						ZMax = Math.Max(double_[2], double_2[2]),
						Width = double_4,
						Depth = double_5,
						Rotation = Ang
					});
					num2++;
					continue;
				}
				if (!safeConnector.Y8mjWPETiZP(item5, out var double_7, out var double_8, out var _))
				{
					double_7 = 200.0;
					double_8 = 400.0;
				}
				try
				{
					EtabsBeamForceItem etabsBeamForceItem_ = null;
					try
					{
						if (!string.IsNullOrEmpty(SelectedUlsCombo))
						{
							etabsBeamForceItem_ = safeConnector.PDejW3CoKtG(item5, SelectedUlsCombo);
						}
					}
					catch
					{
					}
					EtabsBeamForceItem etabsBeamForceItem_2 = null;
					try
					{
						if (!string.IsNullOrEmpty(SelectedSlsCombo))
						{
							etabsBeamForceItem_2 = safeConnector.PDejW3CoKtG(item5, SelectedSlsCombo);
						}
					}
					catch
					{
					}
					EtabsBeamForceItem etabsBeamForceItem_3 = null;
					try
					{
						if (!string.IsNullOrEmpty(SelectedSlsLongCombo))
						{
							etabsBeamForceItem_3 = safeConnector.PDejW3CoKtG(item5, SelectedSlsLongCombo);
						}
					}
					catch
					{
					}
					iyoj5ffUuor(ref double_, ref double_2, etabsBeamForceItem_, etabsBeamForceItem_2, etabsBeamForceItem_3);
					BeamBatchItem beamBatchItem = R0Sj8ry2Qg7(text, item5, double_7, double_8, double_3, "Start", etabsBeamForceItem_, etabsBeamForceItem_2, etabsBeamForceItem_3);
					BeamBatchItem beamBatchItem2 = R0Sj8ry2Qg7(text, item5, double_7, double_8, double_3, "Mid", etabsBeamForceItem_, etabsBeamForceItem_2, etabsBeamForceItem_3);
					BeamBatchItem beamBatchItem3 = R0Sj8ry2Qg7(text, item5, double_7, double_8, double_3, "End", etabsBeamForceItem_, etabsBeamForceItem_2, etabsBeamForceItem_3);
					BeamBatchItem[] array = new BeamBatchItem[3] { beamBatchItem, beamBatchItem2, beamBatchItem3 };
					foreach (BeamBatchItem obj6 in array)
					{
						obj6.X1 = double_[0];
						obj6.Y1 = double_[1];
						obj6.Z1 = double_[2];
						obj6.X2 = double_2[0];
						obj6.Y2 = double_2[1];
						obj6.Z2 = double_2[2];
						obj6.StoryName = text2;
					}
					BatchItems.Add(beamBatchItem);
					BatchItems.Add(beamBatchItem2);
					BatchItems.Add(beamBatchItem3);
					num++;
				}
				catch
				{
					list2.Add(text + " (ID:" + item5 + ")");
				}
			}
			foreach (string item6 in hashSet.OrderByDescending((string s) => s))
			{
				StoryList.Add(item6);
			}
			StoryList.Insert(0, "Tất cả");
			SelectedStory = "Tất cả";
			PlanStoryList.Clear();
			foreach (string item7 in hashSet.OrderByDescending((string s) => s))
			{
				PlanStoryList.Add(item7);
			}
			if (PlanStoryList.Count > 0)
			{
				PlanStory = PlanStoryList[0];
			}
			YeIj86mNTGH();
			DlIj8HLppSh();
			Eqmj8biZJJm(uiapplication_0.ActiveUIDocument.Document);
			foreach (PlanSlabItem item8 in safeConnector.dncjWDCOlo7())
			{
				if (hashSet.Contains(item8.StoryName))
				{
					PlanSlabs.Add(item8);
				}
			}
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = safeConnector.cJfjWRQdjMG();
				List<double> item = tuple.Item1;
				List<string> item2 = tuple.Item2;
				List<double> item3 = tuple.Item3;
				List<string> item4 = tuple.Item4;
				GridXs = item;
				GridXNames = item2;
				GridYs = item3;
				GridYNames = item4;
				if (list2.Count <= 0)
				{
					StatusMessage = $"Đã quét {num} dầm + {num2} cột từ {list.Count} frame. Lưới: {item.Count}X + {item3.Count}Y.";
				}
				else
				{
					StatusMessage = $"Đã quét {num} dầm, {num2} cột. Bỏ qua {list2.Count} dầm lỗi ({string.Join(", ", list2.Take(3))}). Lưới: {item.Count}X, {item3.Count}Y.";
				}
			}
			catch
			{
				if (list2.Count <= 0)
				{
					StatusMessage = $"Đã quét {num} dầm + {num2} cột từ {list.Count} frame.";
				}
				else
				{
					StatusMessage = $"Đã quét {num} dầm, {num2} cột. Bỏ qua {list2.Count} dầm lỗi ({string.Join(", ", list2.Take(3))}).";
				}
			}
			fHqj5Imoh44();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi trích xuất SAFE: " + ex.Message;
		}
	}

	private void iKcj5jhYECr(object object_1, double double_10)
	{
		if (NK3jqB656Ge || !(object_1 is BeamBatchItem beamBatchItem))
		{
			return;
		}
		NK3jqB656Ge = true;
		try
		{
			foreach (BeamBatchItem batchItem in BatchItems)
			{
				if (batchItem != beamBatchItem && Math.Abs(batchItem.Cover - double_10) > 0.1)
				{
					batchItem.Cover = double_10;
				}
			}
		}
		finally
		{
			NK3jqB656Ge = false;
		}
	}

	private void hUMj5NBujn2(object object_1)
	{
		if (EBNjW47GHDn())
		{
			y0Cj5c68kuA(null);
		}
	}

	public void y0Cj5c68kuA(UIApplication uiapplication_0)
	{
		try
		{
			cE5j1LwZthC = true;
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			config.AutoCheckCrack = AutoCheckCrack;
			double num = nKvjWo8xqB8();
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(Input.ConcreteGrade);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(Input.StirrupRebarGrade);
			double rbt = concrete.Rbt;
			double rsw = (config.StirrupRsw = b05F6bjIu0jYBC0XB7u3.Rsw);
			List<BeamBatchItem> list = BatchItems.ToList();
			foreach (BeamBatchItem item in list)
			{
				item.Rbt = rbt;
				item.Rsw = rsw;
				BeamDesignInput input = JCpj5ZFaSwl(item, item.MomentTop, item.Cover);
				if (Math.Abs(item.MomentTop) <= 0.0)
				{
					item.AsRequiredTop = 0.0;
					item.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item.b, 0.0, config);
				}
				else
				{
					BeamFlexureResult beamFlexureResult2 = BeamFlexureCalculator.Calculate(input);
					item.AsRequiredTop = Math.Round(beamFlexureResult2.AsRequired, 2);
					item.RebarProvidedTop = BeamRebarArranger.TKhjwy4WyQH(item.b, item.AsRequiredTop * num, config);
				}
				if (!(Math.Abs(item.MomentTop) <= 0.0))
				{
					BeamFlexureResult beamFlexureResult3 = BeamFlexureCalculator.Calculate(JCpj5ZFaSwl(item, item.MomentTop, item.ACalcTop));
					item.AsRequiredTop = Math.Round(beamFlexureResult3.AsRequired, 2);
					item.EvaluatePassFail();
				}
				BeamDesignInput input2 = JCpj5ZFaSwl(item, item.MomentBot, item.Cover);
				if (Math.Abs(item.MomentBot) <= 0.0)
				{
					item.AsRequiredBot = 0.0;
					item.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item.b, 0.0, config);
				}
				else
				{
					BeamFlexureResult beamFlexureResult4 = BeamFlexureCalculator.Calculate(input2);
					item.AsRequiredBot = Math.Round(beamFlexureResult4.AsRequired, 2);
					item.RebarProvidedBot = BeamRebarArranger.TKhjwy4WyQH(item.b, item.AsRequiredBot * num, config);
				}
				if (!(Math.Abs(item.MomentBot) <= 0.0))
				{
					BeamFlexureResult beamFlexureResult5 = BeamFlexureCalculator.Calculate(JCpj5ZFaSwl(item, item.MomentBot, item.ACalcBot));
					item.AsRequiredBot = Math.Round(beamFlexureResult5.AsRequired, 2);
					item.EvaluatePassFail();
				}
				if (!(Math.Abs(item.MomentServiceLTop) <= 0.0) || !(Math.Abs(item.MomentServiceSTop) <= 0.0))
				{
					BeamDesignInput beamDesignInput = JCpj5ZFaSwl(item, item.MomentTop, item.ACalcTop, item.MomentServiceSTop, item.MomentServiceLTop);
					beamDesignInput.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedTop);
					CrackCheckResult crackCheckResult = BeamCrackCalculator.Calculate(beamDesignInput, item.AsProvidedTopArea, item.AsProvidedBotArea, item.ACalcTop, item.ACalcBot);
					item.CrackWidthTop = Math.Round(Math.Max(crackCheckResult.AcrcLong, crackCheckResult.AcrcShort), 3);
					item.IsPassCrackTop = crackCheckResult.IsPass;
				}
				else
				{
					item.CrackWidthTop = 0.0;
					item.IsPassCrackTop = true;
				}
				if (!(Math.Abs(item.MomentServiceLBot) <= 0.0) || !(Math.Abs(item.MomentServiceSBot) <= 0.0))
				{
					BeamDesignInput beamDesignInput2 = JCpj5ZFaSwl(item, item.MomentBot, item.ACalcBot, item.MomentServiceSBot, item.MomentServiceLBot);
					beamDesignInput2.LongitudinalBarDiameter = Qolj53nbrry(item.RebarProvidedBot);
					CrackCheckResult crackCheckResult2 = BeamCrackCalculator.Calculate(beamDesignInput2, item.AsProvidedBotArea, item.AsProvidedTopArea, item.ACalcBot, item.ACalcTop);
					item.CrackWidthBot = Math.Round(Math.Max(crackCheckResult2.AcrcLong, crackCheckResult2.AcrcShort), 3);
					item.IsPassCrackBot = crackCheckResult2.IsPass;
				}
				else
				{
					item.CrackWidthBot = 0.0;
					item.IsPassCrackBot = true;
				}
				BeamDesignInput beamDesignInput3 = JCpj5ZFaSwl(item, 0.0, Math.Max(item.ACalcTop, item.ACalcBot));
				beamDesignInput3.ShearQ = item.ShearQ;
				BeamShearCalculator.Calculate(beamDesignInput3);
				item.QswRequired = 0.0;
				BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH = BeamRebarArranger.u5bjwWiO0qa(item.b, item.h, item.ShearQ, config, item.Location);
				item.StirrupLegs = ihEFFOBcapKuAA1X8AH.wIcBcKCwBUx;
				item.StirrupDiam = ihEFFOBcapKuAA1X8AH.Diameter;
				item.StirrupSpacing = ihEFFOBcapKuAA1X8AH.Spacing;
				item.StirrupProvided = ihEFFOBcapKuAA1X8AH.ToString();
				item.EvaluatePassFail();
			}
			foreach (IGrouping<string, BeamBatchItem> item2 in from i in list
				where !string.IsNullOrEmpty(i.GroupName)
				group i by i.StoryName + "||" + i.GroupName)
			{
				_003C_003Ec__DisplayClass892_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass892_0();
				List<BeamBatchItem> list2 = item2.ToList();
				if (list2.Count <= 1)
				{
					continue;
				}
				double num2 = 0.0;
				double num3 = double.MaxValue;
				foreach (BeamBatchItem item3 in list2)
				{
					if (!(item3.AsRequiredTop <= num2))
					{
						num2 = item3.AsRequiredTop;
					}
					if (item3.b < num3)
					{
						num3 = item3.b;
					}
				}
				string text = Rlaj5T3dD8U(BeamRebarArranger.TKhjwy4WyQH(num3, num2 * num, config));
				double num4 = BeamBatchItem.ParseRebarArea(text);
				int value = Qolj53nbrry(text);
				double num5 = 0.0;
				foreach (BeamBatchItem item4 in list2)
				{
					if (item4.AsRequiredBot > num5)
					{
						num5 = item4.AsRequiredBot;
					}
				}
				string text2 = Rlaj5T3dD8U(BeamRebarArranger.TKhjwy4WyQH(num3, num5 * num, config));
				double num6 = BeamBatchItem.ParseRebarArea(text2);
				int value2 = Qolj53nbrry(text2);
				CS_0024_003C_003E8__locals2.dPMB1uXEKqn = BeamDesignToRevitMapper.hC5j24mFAQZ(list2);
				foreach (var item5 in from it in list2
					group it by new
					{
						SpanIndex = CS_0024_003C_003E8__locals2.D1aB18k6uZK(it.EtabsName),
						Location = (it.Location ?? "Mid")
					})
				{
					List<BeamBatchItem> list3 = item5.ToList();
					double num7 = list3.Max((BeamBatchItem it) => it.AsRequiredTop);
					double num8 = list3.Max((BeamBatchItem it) => it.AsRequiredBot);
					double double_ = list3.Max((BeamBatchItem it) => Math.Abs(it.ShearQ));
					double num9 = num7 * num;
					string rebarProvidedTop = ((num9 > 0.0 && num9 > num4) ? BeamRebarArranger.TKhjwy4WyQH(list3.First().b, num9, config, value) : text);
					double num10 = num8 * num;
					string rebarProvidedBot = ((num10 > 0.0 && num10 > num6) ? BeamRebarArranger.TKhjwy4WyQH(list3.First().b, num10, config, value2) : text2);
					BeamRebarArranger.ihEFFOBcapKuAA1X8AH8 ihEFFOBcapKuAA1X8AH2 = BeamRebarArranger.u5bjwWiO0qa(list3.First().b, list3.First().h, double_, config, item5.Key.Location);
					foreach (BeamBatchItem item6 in list3)
					{
						item6.RebarProvidedTop = rebarProvidedTop;
						item6.RebarProvidedBot = rebarProvidedBot;
						item6.StirrupLegs = ihEFFOBcapKuAA1X8AH2.wIcBcKCwBUx;
						item6.StirrupDiam = ihEFFOBcapKuAA1X8AH2.Diameter;
						item6.StirrupSpacing = ihEFFOBcapKuAA1X8AH2.Spacing;
						item6.StirrupProvided = ihEFFOBcapKuAA1X8AH2.ToString();
						item6.EvaluatePassFail();
					}
				}
				foreach (BeamBatchItem item7 in list2)
				{
					if (!(Math.Abs(item7.MomentServiceLTop) <= 0.0) || Math.Abs(item7.MomentServiceSTop) > 0.0)
					{
						BeamDesignInput beamDesignInput4 = JCpj5ZFaSwl(item7, item7.MomentTop, item7.ACalcTop, item7.MomentServiceSTop, item7.MomentServiceLTop);
						beamDesignInput4.LongitudinalBarDiameter = Qolj53nbrry(item7.RebarProvidedTop);
						CrackCheckResult crackCheckResult3 = BeamCrackCalculator.Calculate(beamDesignInput4, item7.AsProvidedTopArea, item7.AsProvidedBotArea, item7.ACalcTop, item7.ACalcBot);
						item7.CrackWidthTop = Math.Round(Math.Max(crackCheckResult3.AcrcLong, crackCheckResult3.AcrcShort), 3);
						item7.IsPassCrackTop = crackCheckResult3.IsPass;
					}
					if (!(Math.Abs(item7.MomentServiceLBot) <= 0.0) || Math.Abs(item7.MomentServiceSBot) > 0.0)
					{
						BeamDesignInput beamDesignInput5 = JCpj5ZFaSwl(item7, item7.MomentBot, item7.ACalcBot, item7.MomentServiceSBot, item7.MomentServiceLBot);
						beamDesignInput5.LongitudinalBarDiameter = Qolj53nbrry(item7.RebarProvidedBot);
						CrackCheckResult crackCheckResult4 = BeamCrackCalculator.Calculate(beamDesignInput5, item7.AsProvidedBotArea, item7.AsProvidedTopArea, item7.ACalcBot, item7.ACalcTop);
						item7.CrackWidthBot = Math.Round(Math.Max(crackCheckResult4.AcrcLong, crackCheckResult4.AcrcShort), 3);
						item7.IsPassCrackBot = crackCheckResult4.IsPass;
					}
					item7.EvaluatePassFail();
				}
			}
			foreach (BeamBatchItem item8 in list)
			{
				VNaj5HG7ZCg(item8);
			}
			if (SelectedBeamSpans != null)
			{
				foreach (BeamSpanSummaryRow selectedBeamSpan in SelectedBeamSpans)
				{
					I7Zj84f2Tdy(selectedBeamSpan);
				}
			}
			StatusMessage = "Da tinh toan ULS xong cho tat ca dam.";
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi tinh toan: " + ex.Message;
		}
		finally
		{
			cE5j1LwZthC = false;
			L9Rj5qb1TLv();
			if (SelectedSpanForDetail != null)
			{
				FaNj8ApmCFB(SelectedSpanForDetail);
				I7Zj84f2Tdy(SelectedSpanForDetail);
				Vksj5iFqYqb(SelectedSpanForDetail);
			}
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	private static string Rlaj5T3dD8U(string string_35)
	{
		if (!string.IsNullOrWhiteSpace(string_35))
		{
			return string_35.Split('+')[0].Trim();
		}
		return string_35;
	}

	private static int Qolj53nbrry(string string_35)
	{
		if (!string.IsNullOrWhiteSpace(string_35))
		{
			try
			{
				string[] array = string_35.ToLower().Split('+')[0].Trim().Split('d');
				if (array.Length == 2 && int.TryParse(array[1], out var result))
				{
					return result;
				}
			}
			catch
			{
			}
			return 0;
		}
		return 0;
	}

	private BeamDesignInput JCpj5ZFaSwl(BeamBatchItem beamBatchItem_1, double double_10, double double_11, double double_12 = 0.0, double double_13 = 0.0)
	{
		return new BeamDesignInput
		{
			ConcreteGrade = Input.ConcreteGrade,
			LongitudinalRebarGrade = Input.LongitudinalRebarGrade,
			StirrupRebarGrade = Input.StirrupRebarGrade,
			Width = beamBatchItem_1.b,
			Height = beamBatchItem_1.h,
			Cover = double_11,
			MomentM = double_10,
			MomentServiceS = double_12,
			MomentServiceL = double_13,
			AnalysisMode = beamBatchItem_1.AnalysisMode,
			SpanLength = beamBatchItem_1.SpanLength,
			BoundaryCondition = Input.BoundaryCondition,
			CrackLimitShort = Input.CrackLimitShort,
			CrackLimitLong = Input.CrackLimitLong,
			StirrupDiameter = beamBatchItem_1.StirrupDiam,
			StirrupSpacing = beamBatchItem_1.StirrupSpacing,
			StirrupLegs = beamBatchItem_1.StirrupLegs,
			Location = beamBatchItem_1.Location,
			UseAhLimit = UseAhLimit,
			AhLimit = AhLimitValue
		};
	}

	private string tSVj5PewKUP(string string_35)
	{
		if (!string.IsNullOrEmpty(string_35))
		{
			int num = string_35.LastIndexOf('.');
			if (num <= 0)
			{
				if (string_35.IndexOf('-') <= 0)
				{
					return "";
				}
				return string_35.TrimEnd('-');
			}
			return string_35.Substring(0, num);
		}
		return "";
	}

	private void V8Vj5RjsYF6(object object_1)
	{
		if (ShowBeamName || ShowSection || ShowTopRebar || ShowBotRebar || ShowStirrup)
		{
			StatusMessage = "Dang gui lenh chen TextNote len Revit...";
			njSj1s5ZDqq.Request = BatchBeamRequestId.ExportToRevit;
			YnUj1H1NTte.Raise();
		}
		else
		{
			System.Windows.MessageBox.Show("Vui long chon it nhat 1 loai thong tin de chen.", "Thong Bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void SGRj5JgkHca(UIApplication uiapplication_0)
	{
		try
		{
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			Autodesk.Revit.DB.View activeView = nsEj1no8fjg.ActiveView;
			if (!(activeView is ViewPlan))
			{
				StatusMessage = "Loi: Vui long chuyen sang Plan View truoc.";
				return;
			}
			XYZ xYZ = XYZ.Zero;
			if (UseManualPick)
			{
				StatusMessage = "Pick 1 diem goc toa do (tuong ung goc ETABS)...";
				try
				{
					xYZ = gMsj1VbO2xT.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Pick diem goc toa do (tuong ung goc 0,0 ETABS). ESC de huy.");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					StatusMessage = "Da huy pick diem.";
					return;
				}
			}
			StatusMessage = "Dang chen ket qua thep len Revit...";
			EtabsConnection etabsConnection = new EtabsConnection();
			List<IGrouping<string, BeamBatchItem>> list = (from b in BatchItems
				group b by b.EtabsName).ToList();
			int num = 0;
			using (Transaction transaction = new Transaction(nsEj1no8fjg, "Import Ket Qua Thep Dam"))
			{
				transaction.Start();
				ElementId elementId_ = ds3j5vqe7FV(nsEj1no8fjg);
				foreach (IGrouping<string, BeamBatchItem> item in list)
				{
					string key = item.Key;
					if (!etabsConnection.ydoj0EbJ1Hh(key, out var double_, out var double_2))
					{
						continue;
					}
					double num2 = double_[0] * 3.28084 + xYZ.X;
					double num3 = double_[1] * 3.28084 + xYZ.Y;
					double num4 = double_2[0] * 3.28084 + xYZ.X;
					double num5 = double_2[1] * 3.28084 + xYZ.Y;
					double num6 = Math.Sqrt(Math.Pow(double_2[0] - double_[0], 2.0) + Math.Pow(double_2[1] - double_[1], 2.0));
					double double_3 = Math.Atan2(num5 - num3, num4 - num2);
					BeamBatchItem beamBatchItem_ = item.FirstOrDefault((BeamBatchItem r) => r.Location == "Start");
					BeamBatchItem beamBatchItem_2 = item.FirstOrDefault((BeamBatchItem r) => r.Location == "Mid");
					BeamBatchItem beamBatchItem_3 = item.FirstOrDefault((BeamBatchItem r) => r.Location == "End");
					BeamBatchItem beamBatchItem_4 = item.First();
					double result = 2.0;
					double.TryParse(MinBeamLength, NumberStyles.Float, CultureInfo.InvariantCulture, out result);
					bool flag = num6 <= result;
					XYZ xyz_ = new XYZ((num2 + num4) / 2.0, (num3 + num5) / 2.0, 0.0);
					if (!flag)
					{
						XYZ xyz_2 = new XYZ(num2 + (num4 - num2) / 6.0, num3 + (num5 - num3) / 6.0, 0.0);
						XYZ xyz_3 = new XYZ(num2 + 5.0 * (num4 - num2) / 6.0, num3 + 5.0 * (num5 - num3) / 6.0, 0.0);
						string text = dhWj5D947Jh(key, beamBatchItem_4, beamBatchItem_, "Start");
						string text2 = dhWj5D947Jh(key, beamBatchItem_4, beamBatchItem_2, "Mid");
						string text3 = dhWj5D947Jh(key, beamBatchItem_4, beamBatchItem_3, "End");
						if (!string.IsNullOrWhiteSpace(text))
						{
							WV8j5bv5owL(nsEj1no8fjg, activeView.Id, xyz_2, text, elementId_, double_3);
						}
						if (!string.IsNullOrWhiteSpace(text2))
						{
							WV8j5bv5owL(nsEj1no8fjg, activeView.Id, xyz_, text2, elementId_, double_3);
						}
						if (!string.IsNullOrWhiteSpace(text3))
						{
							WV8j5bv5owL(nsEj1no8fjg, activeView.Id, xyz_3, text3, elementId_, double_3);
						}
					}
					else
					{
						string text4 = dhWj5D947Jh(key, beamBatchItem_4, beamBatchItem_2, "Mid");
						if (!string.IsNullOrWhiteSpace(text4))
						{
							WV8j5bv5owL(nsEj1no8fjg, activeView.Id, xyz_, text4, elementId_, double_3);
						}
					}
					num++;
				}
				transaction.Commit();
			}
			StatusMessage = $"Da chen ket qua cho {num} dam len mat bang!";
		}
		catch (Exception ex2)
		{
			StatusMessage = "Loi chen TextNote: " + ex2.Message;
		}
	}

	private string dhWj5D947Jh(string string_35, BeamBatchItem beamBatchItem_1, BeamBatchItem beamBatchItem_2, string string_36)
	{
		List<string> list = new List<string>();
		if (ShowBeamName && string_36 == "Mid")
		{
			list.Add(string_35);
		}
		if (ShowSection && string_36 == "Mid")
		{
			list.Add($"{beamBatchItem_1.b}x{beamBatchItem_1.h}");
		}
		if (ShowTopRebar && beamBatchItem_2 != null)
		{
			string text = (string.IsNullOrEmpty(beamBatchItem_2.RebarProvidedTop) ? "" : beamBatchItem_2.RebarProvidedTop);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
		}
		if (ShowBotRebar && beamBatchItem_2 != null)
		{
			string text2 = ((!string.IsNullOrEmpty(beamBatchItem_2.RebarProvidedBot)) ? beamBatchItem_2.RebarProvidedBot : "");
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(text2);
			}
		}
		if (ShowStirrup && beamBatchItem_2 != null)
		{
			list.Add(mZMj5G3mhRB(beamBatchItem_2));
		}
		return string.Join("\n", list);
	}

	private void WV8j5bv5owL(Document document_1, ElementId elementId_0, XYZ xyz_1, string string_35, ElementId elementId_1, double double_10)
	{
		TextNoteOptions options = new TextNoteOptions(elementId_1)
		{
			Rotation = double_10
		};
		TextNote.Create(document_1, elementId_0, xyz_1, string_35, options);
	}

	private ElementId ds3j5vqe7FV(Document document_1)
	{
		foreach (TextNoteType item in new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)))
		{
			if (item.Name == "HT_RebarNote")
			{
				return item.Id;
			}
		}
		if (!(document_1.GetElement(new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).FirstElementId()) is TextNoteType textNoteType2))
		{
			return new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).FirstElementId();
		}
		TextNoteType obj = textNoteType2.Duplicate("HT_RebarNote") as TextNoteType;
		((Element)obj).get_Parameter(BuiltInParameter.TEXT_SIZE)?.Set(0.00492);
		return obj.Id;
	}

	private bool Vsbj5BL40EF(BeamBatchItem beamBatchItem_1, BeamBatchItem beamBatchItem_2, BeamBatchItem beamBatchItem_3)
	{
		if (beamBatchItem_1 == null || beamBatchItem_2 == null || beamBatchItem_3 == null)
		{
			return true;
		}
		bool num = (beamBatchItem_1.RebarProvidedTop ?? "") == (beamBatchItem_2.RebarProvidedTop ?? "") && (beamBatchItem_2.RebarProvidedTop ?? "") == (beamBatchItem_3.RebarProvidedTop ?? "");
		bool flag = (beamBatchItem_1.RebarProvidedBot ?? "") == (beamBatchItem_2.RebarProvidedBot ?? "") && (beamBatchItem_2.RebarProvidedBot ?? "") == (beamBatchItem_3.RebarProvidedBot ?? "");
		bool flag2 = beamBatchItem_1.StirrupDiam == beamBatchItem_2.StirrupDiam && beamBatchItem_2.StirrupDiam == beamBatchItem_3.StirrupDiam && beamBatchItem_1.StirrupSpacing == beamBatchItem_2.StirrupSpacing && beamBatchItem_2.StirrupSpacing == beamBatchItem_3.StirrupSpacing;
		return num & flag & flag2;
	}

	private string mZMj5G3mhRB(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 != null)
		{
			return $"d{beamBatchItem_1.StirrupDiam}a{beamBatchItem_1.StirrupSpacing}";
		}
		return "-";
	}

	private void RcAj5hFnyx2(BatchBeamRequestId batchBeamRequestId_0)
	{
		njSj1s5ZDqq.Request = batchBeamRequestId_0;
		YnUj1H1NTte.Raise();
	}

	private void w28j5wc7gaC()
	{
		foreach (PlanBeamItem planBeam in PlanBeams)
		{
			planBeam.IsSelected = planBeam.CanPush;
		}
	}

	public void CARj5Qv6CEp(UIApplication uiapplication_0)
	{
		try
		{
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			StatusMessage = "Dang cap nhat mat bang thiet ke...";
			XYZ xYZ = dxyj1ZaBMvA;
			if (UseManualPick || ((MapMethodIndex == 2 || MapMethodIndex == 3) && (xYZ == null || xYZ.GetLength() < 1E-06)))
			{
				bool flag = false;
				if (!UseManualPick)
				{
					XYZ xYZ2 = auaj5SBMHOf();
					if (xYZ2 != null)
					{
						xYZ = xYZ2;
						dxyj1ZaBMvA = xYZ2;
						flag = true;
						double num = 3.280839895013123;
						double value = (0.0 - xYZ2.X) / num;
						double value2 = (0.0 - xYZ2.Y) / num;
						StatusMessage = $"Tu dong dong bo he luoi thanh cong! Lech X = {value:F3}m, Y = {value2:F3}m.";
					}
				}
				if (!flag)
				{
					StatusMessage = "Pick diem goc toa do ETABS (0,0) tren Revit...";
					try
					{
						SelectionPromptBanner.Show("Pick goc toa do", "Hay pick diem goc toa do tuong ung (0,0) cua ETABS...");
						xYZ = (dxyj1ZaBMvA = gMsj1VbO2xT.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Pick diem goc toa do tuong ung (0,0) cua ETABS. ESC de huy."));
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						StatusMessage = "Da huy pick diem.";
						return;
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
				}
			}
			BeamConfigRepository.InMemoryConfigs.Clear();
			if (BeamConfigRepository.SharedDetailingGroups != null)
			{
				BeamConfigRepository.SharedDetailingGroups.Clear();
			}
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			config.AutoCheckCrack = AutoCheckCrack;
			if (string.IsNullOrEmpty(PlanStory))
			{
				StatusMessage = "Vui long chon tang truoc khi Quet Revit.";
				return;
			}
			string Hc0B1qjZalA = PlanStory;
			List<string> list = new List<string>();
			list.Add("--- NHAT KY SO KHOP DAM ETABS - REVIT ---");
			list.Add($"Thoi gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
			list.Add("Story dang chon: " + Hc0B1qjZalA);
			list.Add($"Che do map: {MapMethodIndex}");
			list.Add($"Tong so BatchItems: {BatchItems.Count}");
			if (BatchItems.Count > 0)
			{
				List<string> values = BatchItems.Select((BeamBatchItem b) => b.StoryName ?? "NULL").Distinct().ToList();
				list.Add("Cac Story co trong BatchItems: " + string.Join(", ", values));
				List<string> source = BatchItems.Select((BeamBatchItem b) => b.GroupName ?? "NULL").Distinct().ToList();
				list.Add("Cac GroupName co trong BatchItems (top 10): " + string.Join(", ", source.Take(10)));
			}
			string dd3B1gPewh6 = Hc0B1qjZalA?.Trim().Normalize(NormalizationForm.FormC);
			List<IGrouping<string, BeamBatchItem>> list2 = (from b in BatchItems.Where((BeamBatchItem b) =>
				{
					if (string.IsNullOrEmpty(b.GroupName))
					{
						return false;
					}
					return string.IsNullOrEmpty(Hc0B1qjZalA) || Hc0B1qjZalA == "Tất cả" || oeHj5dgLJPh(b.StoryName, dd3B1gPewh6);
				})
				group b by b.GroupName).ToList();
			BeamDesignToRevitMapper beamDesignToRevitMapper = new BeamDesignToRevitMapper();
			List<PlanBeamItem> KAYB1aDwJFm = new List<PlanBeamItem>();
			ElementId elementId = null;
			if (!string.IsNullOrEmpty(Hc0B1qjZalA))
			{
				string text = IFSj5F702kh(Hc0B1qjZalA);
				string UolB1EtfDkX = ((!string.IsNullOrEmpty(text)) ? text : Hc0B1qjZalA).Trim().Normalize(NormalizationForm.FormC);
				elementId = new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(Level)).Cast<Level>().ToList()
					.FirstOrDefault((Level l) => string.Equals(l.Name?.Trim().Normalize(NormalizationForm.FormC), UolB1EtfDkX, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(l.Name, UolB1EtfDkX) || oeHj5dgLJPh(l.Name, Hc0B1qjZalA))?.Id;
			}
			IList<Element> list3 = new List<Element>();
			if (IsManualScanRequested)
			{
				StatusMessage = "Quet chon dam tren Revit roi an Finish...";
				try
				{
					SelectionPromptBanner.Show("Quet chon dam", "Hay quet chon cac dam can khop voi ETABS...");
					IList<Reference> list4 = gMsj1VbO2xT.Selection.PickObjects(ObjectType.Element, new StructuralFramingSelectionFilter(), "Quet chon cac dam can khop voi ETABS. Nhan Finish khi xong.");
					agUj7bI2heQ.Clear();
					foreach (Reference item3 in list4)
					{
						Element element = nsEj1no8fjg.GetElement(item3);
						if (element != null)
						{
							list3.Add(element);
							agUj7bI2heQ.Add(element.Id);
						}
					}
					StatusMessage = $"Da chon {list3.Count} dam. Dang khop Revit...";
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					StatusMessage = "Da huy quet chon dam.";
					IsManualScanRequested = false;
					return;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				IsManualScanRequested = false;
			}
			else
			{
				foreach (ElementId item4 in agUj7bI2heQ)
				{
					Element element2 = nsEj1no8fjg.GetElement(item4);
					if (element2 != null)
					{
						list3.Add(element2);
					}
				}
			}
			Dictionary<string, Element> dictionary_ = beamDesignToRevitMapper.BWVj2ocji6c(nsEj1no8fjg, elementId, list3);
			IList<Element> list5 = list3;
			if (list5.Count == 0)
			{
				FilteredElementCollector filteredElementCollector = new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming);
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					filteredElementCollector = filteredElementCollector.WherePasses(new ElementLevelFilter(elementId));
				}
				list5 = filteredElementCollector.Cast<Element>().ToList();
			}
			list.Add("Offset cache (Feet): X=" + ((xYZ != null) ? xYZ.X.ToString("F6") : "NULL") + ", Y=" + ((xYZ != null) ? xYZ.Y.ToString("F6") : "NULL"));
			list.Add($"Tong so group ETABS: {list2.Count}");
			list.Add($"Tong so dam Revit so khop: {list5.Count}");
			list.Add("==================================================\n");
			using (List<IGrouping<string, BeamBatchItem>>.Enumerator enumerator3 = list2.GetEnumerator())
			{
				string key;
				BeamBatchItem beamBatchItem;
				int count;
				string text2;
				int revitSpanCount;
				string botCSRebar;
				string topCSRebar;
				string stirrupSummary;
				MultiSpanDesignResult multiSpanDesignResult;
				PlanMatchStatus item;
				string item2;
				List<BeamBatchItem> list6;
				BeamConfigRepository.BeamConfigData beamConfigData;
				for (; enumerator3.MoveNext(); KAYB1aDwJFm.Add(new PlanBeamItem
				{
					EtabsGroupName = key,
					StoryName = beamBatchItem.StoryName,
					EtabsSpanCount = count,
					RevitBeamMark = text2,
					RevitSpanCount = revitSpanCount,
					BotCSRebar = botCSRebar,
					TopCSRebar = topCSRebar,
					StirrupSummary = stirrupSummary,
					DesignResult = multiSpanDesignResult,
					Status = item,
					RevitUniqueId = item2,
					X1 = beamBatchItem.X1,
					Y1 = beamBatchItem.Y1,
					X2 = beamBatchItem.X2,
					Y2 = beamBatchItem.Y2,
					SpanItems = list6.ToList(),
					DiskConfig = beamConfigData
				}))
				{
					IGrouping<string, BeamBatchItem> current3 = enumerator3.Current;
					key = current3.Key;
					list6 = current3.ToList();
					beamBatchItem = list6.FirstOrDefault((BeamBatchItem b) => b.X1 != 0.0 || b.Y1 != 0.0 || b.X2 != 0.0 || b.Y2 != 0.0) ?? list6.First();
					List<string> list7 = (from c in BeamDesignToRevitMapper.hC5j24mFAQZ(list6)
						orderby c.Count descending
						select c).FirstOrDefault() ?? new List<string>();
					count = list7.Count;
					botCSRebar = "—";
					topCSRebar = "—";
					stirrupSummary = "—";
					multiSpanDesignResult = null;
					try
					{
						if (e5Oj504EWeo(list6, list7, config).Count > 0)
						{
							multiSpanDesignResult = MultiSpanBeamDesigner.sfpjy5ORPiu(list6, list7);
							botCSRebar = DesignResultRebarMapper.DQfjfi8gWDh(multiSpanDesignResult);
							topCSRebar = DesignResultRebarMapper.yAujfe0HXyI(multiSpanDesignResult);
							stirrupSummary = DesignResultRebarMapper.PAvjflP84Gp(multiSpanDesignResult);
						}
					}
					catch
					{
					}
					(PlanMatchStatus, string) tuple = beamDesignToRevitMapper.IeOj2Yar5Sw(key, list6, dictionary_, list5, xYZ, MapMethodIndex, list, CustomConfigFolderPath);
					item = tuple.Item1;
					item2 = tuple.Item2;
					revitSpanCount = 0;
					text2 = "";
					beamConfigData = null;
					if (string.IsNullOrEmpty(item2))
					{
						continue;
					}
					string WMNB1kv4J5b = item2.Split(';').FirstOrDefault() ?? "";
					Element element3 = null;
					try
					{
						element3 = nsEj1no8fjg.GetElement(WMNB1kv4J5b);
						object obj2;
						if (element3 != null)
						{
							Parameter parameter = element3.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							if (parameter != null)
							{
								obj2 = parameter.AsString();
								if (obj2 != null)
								{
									goto IL_02d4;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = "";
							goto IL_02d4;
						}
						goto end_IL_02a1;
						IL_02d4:
						text2 = (string)obj2;
						end_IL_02a1:;
					}
					catch
					{
					}
					beamConfigData = beamDesignToRevitMapper.O2cj2zRGZnB(element3, list5, list, CustomConfigFolderPath);
					dynamic val;
					object val3;
					if (beamConfigData == null || beamConfigData.Spans == null || beamConfigData.Spans.Count <= 0)
					{
						List<object> sharedDetailingGroups = BeamConfigRepository.SharedDetailingGroups;
						if (sharedDetailingGroups != null)
						{
							object obj4 = sharedDetailingGroups.FirstOrDefault((object g) =>
							{
								if (string.Equals(((dynamic)g).HostElement?.UniqueId, WMNB1kv4J5b, StringComparison.OrdinalIgnoreCase))
								{
									return true;
								}
								if (((dynamic)g).Spans != null)
								{
									foreach (dynamic item5 in ((dynamic)g).Spans)
									{
										if (!((item5 == null) ? true : false))
										{
											if (string.Equals(item5.BeamElement?.UniqueId, WMNB1kv4J5b, StringComparison.OrdinalIgnoreCase))
											{
												return true;
											}
											if (item5.AdditionalBeamElements != null)
											{
												foreach (object item6 in item5.AdditionalBeamElements)
												{
													if (string.Equals(((dynamic)item6)?.UniqueId, WMNB1kv4J5b, StringComparison.OrdinalIgnoreCase))
													{
														return true;
													}
												}
											}
										}
									}
								}
								return false;
							});
							if (obj4 != null)
							{
								val = obj4;
								dynamic val2 = val.Spans;
								if ((object)val2 != null)
								{
									val3 = val2.Count;
									if ((object)val3 != null)
									{
										goto IL_0506;
									}
								}
								else
								{
									val3 = null;
								}
								val3 = 0;
								goto IL_0506;
							}
						}
					}
					else
					{
						revitSpanCount = beamConfigData.Spans.Count;
						if (!string.IsNullOrEmpty(beamConfigData.BeamMark))
						{
							text2 = beamConfigData.BeamMark;
						}
					}
					goto IL_040c;
					IL_040c:
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					foreach (BeamBatchItem item7 in list6)
					{
						item7.RevitBeamName = text2;
					}
					continue;
					IL_0506:
					revitSpanCount = (dynamic)val3;
					if ((!string.IsNullOrEmpty(val.Name)))
					{
						text2 = val.Name;
					}
					goto IL_040c;
				}
			}
			int value3 = Enumerable.Count(KAYB1aDwJFm, (PlanBeamItem x) => x.Status == PlanMatchStatus.Matched || x.Status == PlanMatchStatus.NoConfig);
			int value4 = Enumerable.Count(KAYB1aDwJFm, (PlanBeamItem x) => x.Status == PlanMatchStatus.NoRevitMatch);
			System.Windows.Application current4 = System.Windows.Application.Current;
			object obj5;
			if (current4 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = ((DispatcherObject)current4).Dispatcher;
				if (obj5 != null)
				{
					goto IL_0824;
				}
			}
			obj5 = Dispatcher.CurrentDispatcher;
			goto IL_0824;
			IL_0824:
			((Dispatcher)obj5).Invoke((Action)(() =>
			{
				PlanBeams.Clear();
				foreach (PlanBeamItem item8 in KAYB1aDwJFm)
				{
					PlanBeams.Add(item8);
				}
				OnPropertyChanged("PlanBeams");
			}));
			StatusMessage = $"Mat bang: {KAYB1aDwJFm.Count} phan tu ({value3} khop Revit, {value4} chua khop).";
			try
			{
				File.WriteAllLines(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "HtStructural_MatchBeamLog.txt"), list, Encoding.UTF8);
				StatusMessage += " (Da ghi log ra Desktop)";
			}
			catch
			{
			}
		}
		catch (Exception ex3)
		{
			StatusMessage = "Loi cap nhat mat bang: " + ex3.Message;
		}
	}

	public void hj4j569xG1U(UIApplication uiapplication_0)
	{
		try
		{
			if (AnalysisMode == BeamAnalysisMode.FoundationEtabs || AnalysisMode == BeamAnalysisMode.FoundationSafe)
			{
				StatusMessage = "Da dung day Revit: cau hinh thep dam mong can nhanh detailing rieng.";
				System.Windows.MessageBox.Show("Dữ liệu và tính toán dầm móng đã được phân nhánh, nhưng thao tác đẩy cấu hình thép sang Revit đang bị khóa để tránh dùng nhầm quy tắc dầm tầng (thép trên gối - thép dưới nhịp).", "Chốt an toàn dầm móng", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (string.IsNullOrEmpty(CustomConfigFolderPath) || !Directory.Exists(CustomConfigFolderPath))
			{
				System.Windows.MessageBox.Show("Vui lòng chọn 'Thư mục lưu cấu hình tầng hiện tại (.beamcfg)' ở thanh trên cùng trước khi thực hiện Đẩy Lên Revit!", "Cảnh báo chưa chọn thư mục lưu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				StatusMessage = "Chưa chọn thư mục lưu cấu hình dầm hợp lệ. Đã hủy tác vụ.";
				return;
			}
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			XYZ xyz_ = dxyj1ZaBMvA;
			List<PlanBeamItem> list = PlanBeams.Where((PlanBeamItem b) => b.IsSelected && b.CanPush && !string.IsNullOrEmpty(b.RevitUniqueId)).ToList();
			if (list.Count != 0)
			{
				Dictionary<string, string> dictionary_ = list.ToDictionary((PlanBeamItem b) => b.EtabsGroupName, (PlanBeamItem b) => b.RevitUniqueId);
				StatusMessage = $"Dang push {list.Count} nhom dam len Revit...";
				BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
				config.AutoCheckCrack = AutoCheckCrack;
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (StoryMapItem storyMapping in StoryMappings)
				{
					if (!string.IsNullOrEmpty(storyMapping.EtabsStory))
					{
						string value;
						if (string.IsNullOrWhiteSpace(CustomConfigFolderPath))
						{
							value = ((string.IsNullOrEmpty(storyMapping.BeamConfigFolderPath) || !Directory.Exists(storyMapping.BeamConfigFolderPath)) ? CustomConfigFolderPath : storyMapping.BeamConfigFolderPath);
						}
						else
						{
							value = CustomConfigFolderPath;
						}
						dictionary[storyMapping.EtabsStory.Trim().Normalize(NormalizationForm.FormC)] = value;
					}
				}
				BeamDesignToRevitMapper.btGd1FBZ7In3EuSRZVhY btGd1FBZ7In3EuSRZVhY = new BeamDesignToRevitMapper().QyKj2qW0bqT(nsEj1no8fjg, BatchItems, config, Input, dictionary_, xyz_, MapMethodIndex, dictionary, CustomConfigFolderPath);
				StatusMessage = btGd1FBZ7In3EuSRZVhY.AIGBZOg0UIy();
				if (btGd1FBZ7In3EuSRZVhY.Errors.Count > 0)
				{
					System.Windows.MessageBox.Show("Có lỗi khi tạo Config cho một số dầm:\n\n" + string.Join("\n", btGd1FBZ7In3EuSRZVhY.Errors), "Cảnh báo đẩy lên Revit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				CARj5Qv6CEp(uiapplication_0);
			}
			else
			{
				StatusMessage = "Khong co nhom nao duoc chon (hoac chua Quet Revit). Hay bam 'Quet Revit' truoc.";
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi push thiet ke: " + ex.Message;
		}
	}

	public void CkRj5r6h05Q(object object_1 = null)
	{
		try
		{
			if (AnalysisMode == BeamAnalysisMode.FoundationEtabs || AnalysisMode == BeamAnalysisMode.FoundationSafe)
			{
				StatusMessage = "Da dung day thep: chi tiet nhieu nhip hien chi ho tro dam thuong ETABS.";
				System.Windows.MessageBox.Show("Chế độ dầm móng không dùng quy tắc thép trên tại gối và thép dưới giữa nhịp của dầm thường.\n\nCó thể tính và kiểm tra nội lực trong bảng, nhưng chức năng map nhịp/đẩy thép sang Revit được khóa để tránh bố trí sai mặt thép.", "Dừng đẩy thép dầm móng", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string NvEB1dPWrbo = null;
			if (object_1 is PlanBeamItem planBeamItem)
			{
				NvEB1dPWrbo = planBeamItem.EtabsGroupName;
			}
			else if (object_1 is string text)
			{
				NvEB1dPWrbo = text;
			}
			object obj;
			if (string.IsNullOrEmpty(NvEB1dPWrbo))
			{
				PlanBeamItem selectedPlanBeam = SelectedPlanBeam;
				if (selectedPlanBeam == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedPlanBeam.EtabsGroupName;
					if (obj != null)
					{
						goto IL_00a2;
					}
				}
				PlanBeamItem? planBeamItem2 = PlanBeams.FirstOrDefault((PlanBeamItem b) => b.IsSelected);
				if (planBeamItem2 != null)
				{
					obj = planBeamItem2.EtabsGroupName;
					if (obj != null)
					{
						goto IL_00a2;
					}
				}
				else
				{
					obj = null;
				}
				obj = SelectedBatchItem?.GroupName;
				goto IL_00a2;
			}
			goto IL_00a7;
			IL_00a7:
			if (string.IsNullOrEmpty(NvEB1dPWrbo))
			{
				System.Windows.MessageBox.Show("Vui lòng chọn dầm thiết kế trên mặt bằng hoặc trong bảng trước khi map nhịp!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string text2 = null;
			if (!(object_1 is PlanBeamItem planBeamItem3))
			{
				PlanBeamItem planBeamItem4 = PlanBeams.FirstOrDefault((PlanBeamItem b) => b.EtabsGroupName == NvEB1dPWrbo) ?? SelectedPlanBeam;
				if (planBeamItem4 != null)
				{
					text2 = planBeamItem4.RevitUniqueId;
				}
			}
			else
			{
				text2 = planBeamItem3.RevitUniqueId;
			}
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = text2.Split(';').FirstOrDefault() ?? "";
			}
			List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem b) => b.GroupName == NvEB1dPWrbo).ToList();
			List<string> ienumerable_ = (from b in list
				select b.EtabsName into n
				where !string.IsNullOrEmpty(n)
				select n).Distinct().ToList();
			List<string> list_ = BeamGroupSpatialSorter.pmujwoMY94D(list, ienumerable_);
			BeamBatchItem? beamBatchItem = list.FirstOrDefault();
			object obj2;
			if (beamBatchItem == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = beamBatchItem.StoryName;
				if (obj2 != null)
				{
					goto IL_0183;
				}
			}
			obj2 = PlanStory;
			goto IL_0183;
			IL_0183:
			string string_ = (string)obj2;
			string string_2 = IFSj5F702kh(string_);
			ObservableCollection<BeamChainMatchRow> beamChainMappingGroups = BeamChainMappingGroups;
			List<object> ienumerable_2 = ((beamChainMappingGroups == null) ? null : beamChainMappingGroups.Cast<object>().ToList());
			SpanMappingViewModel spanMappingViewModel = new SpanMappingViewModel(NvEB1dPWrbo, list, list_, text2, string_2, ienumerable_2);
			SpanMappingWindow spanMappingWindow = new SpanMappingWindow(spanMappingViewModel);
			new WindowInteropHelper(spanMappingWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			if (spanMappingWindow.ShowDialog() != true)
			{
				return;
			}
			spanMappingViewModel.OL2jQFNeAXf();
			string text3 = spanMappingViewModel.HbejQYM0u1K();
			spanMappingViewModel.pWJjQdifchA();
			if (!string.IsNullOrEmpty(text3))
			{
				PlanBeamItem planBeamItem5 = PlanBeams.FirstOrDefault((PlanBeamItem b) => b.EtabsGroupName == NvEB1dPWrbo);
				if (planBeamItem5 != null)
				{
					planBeamItem5.RevitUniqueId = text3;
					planBeamItem5.Status = PlanMatchStatus.Matched;
				}
				rc5j5XoLos3(NvEB1dPWrbo, text3);
				System.Windows.MessageBox.Show("Đã lưu bản đồ map nhịp và đẩy cấu hình dầm " + NvEB1dPWrbo + " thành công lên Revit!\n\nHãy nhấn nút 'Làm mới ⟳' trên Tool Vẽ Thép để cập nhật ngay hình vẽ thép.", "Đồng bộ thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			return;
			IL_00a2:
			NvEB1dPWrbo = (string)obj;
			goto IL_00a7;
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Lỗi khi map nhịp dầm: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void rc5j5XoLos3(string string_35, string string_36)
	{
		try
		{
			if (AnalysisMode == BeamAnalysisMode.FoundationEtabs || AnalysisMode == BeamAnalysisMode.FoundationSafe)
			{
				StatusMessage = "Da dung day thep: chi tiet nhieu nhip hien chi ho tro dam thuong ETABS.";
				return;
			}
			Dictionary<string, string> dictionary_ = new Dictionary<string, string> { { string_35, string_36 } };
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			config.AutoCheckCrack = AutoCheckCrack;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (StoryMapItem storyMapping in StoryMappings)
			{
				if (!string.IsNullOrEmpty(storyMapping.EtabsStory))
				{
					string value;
					if (string.IsNullOrWhiteSpace(CustomConfigFolderPath))
					{
						value = ((!string.IsNullOrEmpty(storyMapping.BeamConfigFolderPath) && Directory.Exists(storyMapping.BeamConfigFolderPath)) ? storyMapping.BeamConfigFolderPath : CustomConfigFolderPath);
					}
					else
					{
						value = CustomConfigFolderPath;
					}
					dictionary[storyMapping.EtabsStory.Trim().Normalize(NormalizationForm.FormC)] = value;
				}
			}
			XYZ xyz_ = dxyj1ZaBMvA;
			new BeamDesignToRevitMapper().QyKj2qW0bqT(nsEj1no8fjg, BatchItems, config, Input, dictionary_, xyz_, MapMethodIndex, dictionary, CustomConfigFolderPath);
		}
		catch (Exception)
		{
		}
	}

	private List<BeamSpanDesignInput> e5Oj504EWeo(List<BeamBatchItem> list_7, List<string> list_8, BeamRebarConfig beamRebarConfig_0)
	{
		List<BeamSpanDesignInput> list = new List<BeamSpanDesignInput>();
		List<List<string>> list2 = BeamDesignToRevitMapper.hC5j24mFAQZ(list_7);
		for (int i = 0; i < list_8.Count; i++)
		{
			HashSet<string> RFgB1tZemJ9 = new HashSet<string>();
			foreach (List<string> item in list2)
			{
				if (i < item.Count)
				{
					RFgB1tZemJ9.Add(item[i]);
				}
			}
			if (i < list_8.Count && !RFgB1tZemJ9.Contains(list_8[i]))
			{
				RFgB1tZemJ9.Add(list_8[i]);
			}
			List<BeamBatchItem> source = list_7.Where((BeamBatchItem b) => RFgB1tZemJ9.Contains(b.EtabsName)).ToList();
			List<BeamBatchItem> list3 = source.Where((BeamBatchItem b) => b.Location == "Start").ToList();
			List<BeamBatchItem> list4 = source.Where((BeamBatchItem b) => b.Location == "Mid").ToList();
			List<BeamBatchItem> list5 = source.Where((BeamBatchItem b) => b.Location == "End").ToList();
			BeamBatchItem beamBatchItem = list3.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem2 = list4.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentBot)).FirstOrDefault();
			BeamBatchItem beamBatchItem3 = list5.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem4 = beamBatchItem2 ?? beamBatchItem ?? beamBatchItem3 ?? source.FirstOrDefault();
			if (beamBatchItem4 != null)
			{
				double m_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentTop)) : (beamBatchItem?.MomentTop ?? 0.0));
				double m_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentBot)) : (beamBatchItem2?.MomentBot ?? 0.0));
				double m_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentTop)) : (beamBatchItem3?.MomentTop ?? 0.0));
				double q_left = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem?.ShearQ ?? 0.0));
				double q_mid = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem2?.ShearQ ?? 0.0));
				double q_right = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem3?.ShearQ ?? 0.0));
				double m_ser_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSBot)) : (beamBatchItem2?.MomentServiceSBot ?? 0.0));
				double m_dh_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLBot)) : (beamBatchItem2?.MomentServiceLBot ?? 0.0));
				double m_ser_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSTop)) : (beamBatchItem?.MomentServiceSTop ?? 0.0));
				double m_dh_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLTop)) : (beamBatchItem?.MomentServiceLTop ?? 0.0));
				double m_ser_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSTop)) : (beamBatchItem3?.MomentServiceSTop ?? 0.0));
				double m_dh_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLTop)) : (beamBatchItem3?.MomentServiceLTop ?? 0.0));
				list.Add(new BeamSpanDesignInput
				{
					SpanIndex = i + 1,
					SpanLength = ((beamBatchItem4.SpanLength <= 0.0) ? 4000.0 : beamBatchItem4.SpanLength),
					Width = ((beamBatchItem4.b <= 0.0) ? 200.0 : beamBatchItem4.b),
					Height = ((beamBatchItem4.h <= 0.0) ? 500.0 : beamBatchItem4.h),
					Cover = ((beamBatchItem4.Cover <= 0.0) ? 30.0 : beamBatchItem4.Cover),
					AnalysisMode = beamBatchItem4.AnalysisMode,
					ConcreteGrade = (Input?.ConcreteGrade ?? ConcreteGrade.B25),
					LongitudinalRebarGrade = (Input?.LongitudinalRebarGrade ?? RebarGrade.CB400V),
					StirrupRebarGrade = (Input?.StirrupRebarGrade ?? RebarGrade.CB240T),
					M_supLeft = m_supLeft,
					M_span = m_span,
					M_supRight = m_supRight,
					Q_left = q_left,
					Q_mid = q_mid,
					Q_right = q_right,
					M_ser_span = m_ser_span,
					M_dh_span = m_dh_span,
					M_ser_supLeft = m_ser_supLeft,
					M_dh_supLeft = m_dh_supLeft,
					M_ser_supRight = m_ser_supRight,
					M_dh_supRight = m_dh_supRight,
					CrackLimitShort = 0.4,
					CrackLimitLong = 0.3
				});
			}
		}
		return list;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private static Assembly euhj52RiJPM(object object_1, ResolveEventArgs resolveEventArgs_0)
	{
		try
		{
			AssemblyName assemblyName = new AssemblyName(resolveEventArgs_0.Name);
			if (assemblyName.Name.Equals("CSiAPIv1", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			string text = Path.Combine(Path.GetDirectoryName(typeof(TinhDamTCVNViewModel).Assembly.Location), assemblyName.Name + ".dll");
			if (File.Exists(text))
			{
				return Assembly.LoadFrom(text);
			}
		}
		catch
		{
		}
		return null;
	}

	private void iyoj5ffUuor(ref double[] double_10, ref double[] double_11, EtabsBeamForceItem etabsBeamForceItem_0, EtabsBeamForceItem etabsBeamForceItem_1, EtabsBeamForceItem etabsBeamForceItem_2)
	{
		bool flag = false;
		if (Math.Abs(double_10[0] - double_11[0]) <= Math.Abs(double_10[1] - double_11[1]))
		{
			if (!(double_10[1] <= double_11[1]))
			{
				flag = true;
			}
		}
		else if (double_10[0] > double_11[0])
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		double[] array = double_10;
		double_10 = double_11;
		double_11 = array;
		if (etabsBeamForceItem_0 != null)
		{
			double m3_Start_Top = etabsBeamForceItem_0.M3_Start_Top;
			etabsBeamForceItem_0.M3_Start_Top = etabsBeamForceItem_0.M3_End_Top;
			etabsBeamForceItem_0.M3_End_Top = m3_Start_Top;
			double m3_Start_Bot = etabsBeamForceItem_0.M3_Start_Bot;
			etabsBeamForceItem_0.M3_Start_Bot = etabsBeamForceItem_0.M3_End_Bot;
			etabsBeamForceItem_0.M3_End_Bot = m3_Start_Bot;
			double v2_Start = etabsBeamForceItem_0.V2_Start;
			etabsBeamForceItem_0.V2_Start = etabsBeamForceItem_0.V2_End;
			etabsBeamForceItem_0.V2_End = v2_Start;
			if (etabsBeamForceItem_0.M3_7Points != null)
			{
				Array.Reverse(etabsBeamForceItem_0.M3_7Points);
			}
		}
		if (etabsBeamForceItem_1 != null)
		{
			double m3_Start_Top2 = etabsBeamForceItem_1.M3_Start_Top;
			etabsBeamForceItem_1.M3_Start_Top = etabsBeamForceItem_1.M3_End_Top;
			etabsBeamForceItem_1.M3_End_Top = m3_Start_Top2;
			double m3_Start_Bot2 = etabsBeamForceItem_1.M3_Start_Bot;
			etabsBeamForceItem_1.M3_Start_Bot = etabsBeamForceItem_1.M3_End_Bot;
			etabsBeamForceItem_1.M3_End_Bot = m3_Start_Bot2;
			if (etabsBeamForceItem_1.M3_7Points != null)
			{
				Array.Reverse(etabsBeamForceItem_1.M3_7Points);
			}
		}
		if (etabsBeamForceItem_2 != null)
		{
			double m3_Start_Top3 = etabsBeamForceItem_2.M3_Start_Top;
			etabsBeamForceItem_2.M3_Start_Top = etabsBeamForceItem_2.M3_End_Top;
			etabsBeamForceItem_2.M3_End_Top = m3_Start_Top3;
			double m3_Start_Bot3 = etabsBeamForceItem_2.M3_Start_Bot;
			etabsBeamForceItem_2.M3_Start_Bot = etabsBeamForceItem_2.M3_End_Bot;
			etabsBeamForceItem_2.M3_End_Bot = m3_Start_Bot3;
			if (etabsBeamForceItem_2.M3_7Points != null)
			{
				Array.Reverse(etabsBeamForceItem_2.M3_7Points);
			}
		}
	}

	private void fHqj5Imoh44()
	{
		if (BatchItems == null)
		{
			return;
		}
		foreach (BeamBatchItem batchItem in BatchItems)
		{
			batchItem.PropertyChanged -= P0Yj5ydsLuI;
			batchItem.PropertyChanged += P0Yj5ydsLuI;
			batchItem.ShearCheckRequested -= beej5UKp89x;
			batchItem.ShearCheckRequested += beej5UKp89x;
			VNaj5HG7ZCg(batchItem);
		}
	}

	private void P0Yj5ydsLuI(object sender, PropertyChangedEventArgs e)
	{
		if (!cE5j1LwZthC && sender is BeamBatchItem beamBatchItem && (e.PropertyName == "RebarProvidedTop" || e.PropertyName == "RebarProvidedBot" || e.PropertyName == "StirrupProvided" || e.PropertyName == "StirrupLegs" || e.PropertyName == "StirrupDiam" || e.PropertyName == "StirrupSpacing" || e.PropertyName == "ShearQ" || e.PropertyName == "b" || e.PropertyName == "h" || e.PropertyName == "Location" || e.PropertyName == "Cover"))
		{
			VNaj5HG7ZCg(beamBatchItem);
			if (SelectedSpanForDetail != null && (SelectedSpanForDetail.StartItem == beamBatchItem || SelectedSpanForDetail.MidItem == beamBatchItem || SelectedSpanForDetail.EndItem == beamBatchItem))
			{
				FaNj8ApmCFB(SelectedSpanForDetail);
				I7Zj84f2Tdy(SelectedSpanForDetail);
				Vksj5iFqYqb(SelectedSpanForDetail);
			}
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	private XYZ auaj5SBMHOf()
	{
		if (nsEj1no8fjg != null)
		{
			if (GridXs == null || GridXs.Count == 0 || GridYs == null || GridYs.Count == 0)
			{
				return null;
			}
			if (GridXNames == null || GridYNames == null)
			{
				return null;
			}
			List<Grid> list = new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list.Count == 0)
			{
				return null;
			}
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			List<string> list4 = new List<string>();
			foreach (Grid item in list)
			{
				Line line = item.Curve as Line;
				if (line == null)
				{
					continue;
				}
				string name = item.Name;
				object obj;
				if (name == null)
				{
					obj = null;
				}
				else
				{
					obj = name.Trim().ToUpper();
					if (obj != null)
					{
						goto IL_025f;
					}
				}
				obj = "";
				goto IL_025f;
				IL_025f:
				string mORB7nVpO1H = (string)obj;
				if (string.IsNullOrEmpty(mORB7nVpO1H))
				{
					continue;
				}
				XYZ direction = line.Direction;
				double num = UnitUtils.ConvertFromInternalUnits(line.Origin.X, UnitTypeId.Meters);
				double num2 = UnitUtils.ConvertFromInternalUnits(line.Origin.Y, UnitTypeId.Meters);
				string eLiB7sqkkV6 = bKsj5W1NDdq(mORB7nVpO1H);
				if (Math.Abs(direction.X) >= 0.1 || !(Math.Abs(direction.Y) > 0.9))
				{
					if (!(Math.Abs(direction.Y) < 0.1) || !(Math.Abs(direction.X) > 0.9))
					{
						continue;
					}
					int num3 = GridYNames.FindIndex((string n) =>
					{
						if (string.IsNullOrEmpty(n))
						{
							return false;
						}
						return n.Trim().ToUpper() == mORB7nVpO1H || bKsj5W1NDdq(n) == eLiB7sqkkV6;
					});
					if (num3 != -1 && num3 < GridYs.Count)
					{
						double num4 = GridYs[num3];
						list3.Add(num4 - num2);
						list4.Add($"[Y] Luoi {mORB7nVpO1H}: ETABS={num4:F3}m, Revit={num2:F3}m, Lech={num4 - num2:F3}m");
					}
					continue;
				}
				int num5 = GridXNames.FindIndex((string n) =>
				{
					if (string.IsNullOrEmpty(n))
					{
						return false;
					}
					return n.Trim().ToUpper() == mORB7nVpO1H || bKsj5W1NDdq(n) == eLiB7sqkkV6;
				});
				if (num5 != -1 && num5 < GridXs.Count)
				{
					double num6 = GridXs[num5];
					list2.Add(num6 - num);
					list4.Add($"[X] Luoi {mORB7nVpO1H}: ETABS={num6:F3}m, Revit={num:F3}m, Lech={num6 - num:F3}m");
				}
			}
			if (list2.Count == 0 || list3.Count == 0)
			{
				try
				{
					if (BatchItems != null && BatchItems.Count > 0)
					{
						List<BeamBatchItem> list5 = BatchItems.Where((BeamBatchItem b) => b != null && Math.Abs(b.X1) + Math.Abs(b.Y1) + Math.Abs(b.X2) + Math.Abs(b.Y2) > 0.001).ToList();
						if (list5.Count > 0)
						{
							List<FamilyInstance> list6 = (from FamilyInstance fi in new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming)
								where fi.Location is LocationCurve locationCurve && locationCurve.Curve is Line
								select fi).ToList();
							if (list6.Count > 0)
							{
								double num7 = list5.Average((BeamBatchItem b) => (b.X1 + b.X2) * 0.5);
								double num8 = list5.Average((BeamBatchItem b) => (b.Y1 + b.Y2) * 0.5);
								double num9 = list6.Average((FamilyInstance fi) =>
								{
									LocationCurve locationCurve = (LocationCurve)fi.Location;
									return (locationCurve.Curve.GetEndPoint(0).X + locationCurve.Curve.GetEndPoint(1).X) * 0.5 * 0.3048;
								});
								double num10 = list6.Average((FamilyInstance fi) =>
								{
									LocationCurve locationCurve = (LocationCurve)fi.Location;
									return (locationCurve.Curve.GetEndPoint(0).Y + locationCurve.Curve.GetEndPoint(1).Y) * 0.5 * 0.3048;
								});
								double num11 = num7 - num9;
								double num12 = num8 - num10;
								double num13 = 3.280839895013123;
								return new XYZ((0.0 - num11) * num13, (0.0 - num12) * num13, 0.0);
							}
						}
					}
				}
				catch
				{
				}
				return null;
			}
			double num14 = list2.Average();
			double num15 = list3.Average();
			double num16 = 3.280839895013123;
			double x = (0.0 - num14) * num16;
			double y = (0.0 - num15) * num16;
			return new XYZ(x, y, 0.0);
		}
		return null;
	}

	private static string bKsj5W1NDdq(string string_35)
	{
		if (!string.IsNullOrWhiteSpace(string_35))
		{
			return string_35.Trim().ToUpper().Replace("TRỤC", "")
				.Replace("TRUC", "")
				.Replace("GRID", "")
				.Replace("AXIS", "")
				.Replace(" ", "");
		}
		return string.Empty;
	}

	private void BCcj58dAXMC(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1 == null || string.IsNullOrEmpty(beamBatchItem_1.GroupName))
		{
			return;
		}
		List<BeamBatchItem> list = BatchItems.Where((BeamBatchItem x) => x.GroupName == beamBatchItem_1.GroupName && x.StoryName == beamBatchItem_1.StoryName).ToList();
		List<List<string>> list2 = BeamDesignToRevitMapper.hC5j24mFAQZ(list);
		List<string> list3 = null;
		foreach (List<string> item in list2)
		{
			if (item.Contains(beamBatchItem_1.EtabsName))
			{
				list3 = item;
				break;
			}
		}
		if (list3 == null || list3.Count <= 1)
		{
			return;
		}
		int num = list3.IndexOf(beamBatchItem_1.EtabsName);
		if (num < 0)
		{
			return;
		}
		if (beamBatchItem_1.Location == "Start")
		{
			if (num <= 0)
			{
				return;
			}
			string VZ9B7CvGVNA = list3[num - 1];
			BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem x) => x.EtabsName == VZ9B7CvGVNA && x.Location == "End");
			if (beamBatchItem != null)
			{
				if (beamBatchItem.TopCS != beamBatchItem_1.TopCS)
				{
					beamBatchItem.TopCS = beamBatchItem_1.TopCS;
				}
				if (beamBatchItem.TopAddL1 != beamBatchItem_1.TopAddL1)
				{
					beamBatchItem.TopAddL1 = beamBatchItem_1.TopAddL1;
				}
				if (beamBatchItem.TopAddL2 != beamBatchItem_1.TopAddL2)
				{
					beamBatchItem.TopAddL2 = beamBatchItem_1.TopAddL2;
				}
				if (beamBatchItem.TopAddL3 != beamBatchItem_1.TopAddL3)
				{
					beamBatchItem.TopAddL3 = beamBatchItem_1.TopAddL3;
				}
				if (beamBatchItem.RebarProvidedTop != beamBatchItem_1.RebarProvidedTop)
				{
					beamBatchItem.RebarProvidedTop = beamBatchItem_1.RebarProvidedTop;
				}
			}
		}
		else
		{
			if (!(beamBatchItem_1.Location == "End") || num >= list3.Count - 1)
			{
				return;
			}
			string qw5B7eK9kkE = list3[num + 1];
			BeamBatchItem beamBatchItem2 = list.FirstOrDefault((BeamBatchItem x) => x.EtabsName == qw5B7eK9kkE && x.Location == "Start");
			if (beamBatchItem2 != null)
			{
				if (beamBatchItem2.TopCS != beamBatchItem_1.TopCS)
				{
					beamBatchItem2.TopCS = beamBatchItem_1.TopCS;
				}
				if (beamBatchItem2.TopAddL1 != beamBatchItem_1.TopAddL1)
				{
					beamBatchItem2.TopAddL1 = beamBatchItem_1.TopAddL1;
				}
				if (beamBatchItem2.TopAddL2 != beamBatchItem_1.TopAddL2)
				{
					beamBatchItem2.TopAddL2 = beamBatchItem_1.TopAddL2;
				}
				if (beamBatchItem2.TopAddL3 != beamBatchItem_1.TopAddL3)
				{
					beamBatchItem2.TopAddL3 = beamBatchItem_1.TopAddL3;
				}
				if (beamBatchItem2.RebarProvidedTop != beamBatchItem_1.RebarProvidedTop)
				{
					beamBatchItem2.RebarProvidedTop = beamBatchItem_1.RebarProvidedTop;
				}
			}
		}
	}

	public void na2j55TMhtt(UIApplication uiapplication_0)
	{
		try
		{
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			bool flag = yAmjqmySNax;
			yAmjqmySNax = false;
			List<Element> list = null;
			ICollection<ElementId> elementIds = gMsj1VbO2xT.Selection.GetElementIds();
			if (elementIds != null && elementIds.Count > 0)
			{
				List<Element> list2 = (from elementId_0 in elementIds
					select nsEj1no8fjg.GetElement(elementId_0) into e
					where e != null && e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320
					select e).ToList();
				if (list2.Count > 0)
				{
					list = list2;
				}
			}
			if (flag && list == null)
			{
				try
				{
					SelectionPromptBanner.Show("QUÉT CHỌN DẦM REVIT", "Quét chọn các dầm cần tính toán trên mặt bằng Revit", "Nhấn Finish để xác nhận, hoặc nhấn ESC để quét tự động toàn bộ tầng");
					IList<Reference> list3 = gMsj1VbO2xT.Selection.PickObjects(ObjectType.Element, new StructuralFramingSelectionFilter(), "Quet chon cac dam tren man hinh Revit (Nhan Finish hoac ESC de quet ca tang)");
					if (list3 != null && list3.Count > 0)
					{
						list = (from reference_0 in list3
							select nsEj1no8fjg.GetElement(reference_0) into e
							where e != null && e.Category != null && e.Category.Id.bqynAg4Pog4() == -2001320
							select e).ToList();
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					list = null;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			}
			string statusMessage = ((list == null || list.Count <= 0) ? "Dang quet chuoi dam Revit va phan tich topology..." : $"Dang nap {list.Count} dam duoc chon va phan tich topology...");
			StatusMessage = statusMessage;
			HtFemEngine htFemEngine = new HtFemEngine();
			htFemEngine.IsBenchmarkModel = false;
			List<Level> qXLB7TsMOtV = (from Level l in new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			for (int num = 0; num < qXLB7TsMOtV.Count; num++)
			{
				htFemEngine.Levels.Add(new HtLevel
				{
					Id = num,
					Name = qXLB7TsMOtV[num].Name,
					Elevation = qXLB7TsMOtV[num].Elevation * 0.3048,
					StoryIndex = num,
					RevitId = qXLB7TsMOtV[num].Id.bqynAg4Pog4()
				});
			}
			string KYxB7jvtOTZ = ((!string.IsNullOrEmpty(SelectedStory) && SelectedStory != "Tất cả") ? SelectedStory : PlanStory);
			int? yKJB73pfvI7 = null;
			Level X9RB7NxT9NG = null;
			if (string.IsNullOrEmpty(KYxB7jvtOTZ) || !(KYxB7jvtOTZ != "Tất cả"))
			{
				goto IL_1246;
			}
			string text = IFSj5F702kh(KYxB7jvtOTZ);
			string text2;
			if (!string.IsNullOrEmpty(text))
			{
				text2 = text;
				if (text2 == null)
				{
					goto IL_14bd;
				}
			}
			else
			{
				text2 = KYxB7jvtOTZ;
				if (text2 == null)
				{
					goto IL_14bd;
				}
			}
			object obj = text2.Trim();
			goto IL_14bf;
			IL_1246:
			if (list != null && list.Count > 0 && X9RB7NxT9NG != null)
			{
				List<Element> list4 = list.Where((Element e) =>
				{
					if (e is FamilyInstance familyInstance)
					{
						if (familyInstance.LevelId != null && familyInstance.LevelId.bqynAg4Pog4() == X9RB7NxT9NG.Id.bqynAg4Pog4())
						{
							return true;
						}
						Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
						if (parameter != null && parameter.HasValue)
						{
							if (parameter.AsElementId()?.bqynAg4Pog4() == X9RB7NxT9NG.Id.bqynAg4Pog4())
							{
								return true;
							}
							string text7 = parameter.AsValueString();
							if (!string.IsNullOrEmpty(text7) && oeHj5dgLJPh(text7, KYxB7jvtOTZ))
							{
								return true;
							}
						}
						if (familyInstance.Location is LocationCurve locationCurve && locationCurve.Curve != null && Math.Abs((locationCurve.Curve.GetEndPoint(0).Z + locationCurve.Curve.GetEndPoint(1).Z) / 2.0 - X9RB7NxT9NG.Elevation) < 4.0)
						{
							return true;
						}
					}
					return false;
				}).ToList();
				list = ((list4.Count <= 0) ? null : list4);
			}
			XYZ xYZ = dxyj1ZaBMvA ?? auaj5SBMHOf();
			if (xYZ != null)
			{
				dxyj1ZaBMvA = xYZ;
			}
			double num2 = ((xYZ != null) ? ((0.0 - xYZ.X) * 0.3048) : 0.0);
			double num3 = ((xYZ == null) ? 0.0 : ((0.0 - xYZ.Y) * 0.3048));
			int value = 1;
			int K6iB7cWFyvi = yKJB73pfvI7.GetValueOrDefault();
			Func<string, int> func = (string sName) =>
			{
				if (string.IsNullOrEmpty(sName) || sName == "Tất cả")
				{
					return K6iB7cWFyvi;
				}
				string text7 = IFSj5F702kh(sName);
				string text8;
				if (string.IsNullOrEmpty(text7))
				{
					text8 = sName;
					if (text8 == null)
					{
						goto IL_0058;
					}
				}
				else
				{
					text8 = text7;
					if (text8 == null)
					{
						goto IL_0058;
					}
				}
				object obj3 = text8.Trim();
				goto IL_005a;
				IL_005a:
				string bujB7bwu6R1 = (string)obj3;
				Level level = qXLB7TsMOtV.FirstOrDefault((Level l) => string.Equals(l.Name?.Trim(), bujB7bwu6R1, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(l.Name, bujB7bwu6R1) || oeHj5dgLJPh(l.Name, sName));
				if (level == null)
				{
					return K6iB7cWFyvi;
				}
				return qXLB7TsMOtV.IndexOf(level);
				IL_0058:
				obj3 = null;
				goto IL_005a;
			};
			Func<int, double> func2 = (int idx) => (idx < 0 || idx >= qXLB7TsMOtV.Count) ? 0.0 : (qXLB7TsMOtV[idx].Elevation * 0.3048);
			if (yKJB73pfvI7.HasValue && yKJB73pfvI7.Value >= 0 && yKJB73pfvI7.Value < qXLB7TsMOtV.Count)
			{
				_ = qXLB7TsMOtV[yKJB73pfvI7.Value].Elevation;
			}
			List<BeamBatchItem> list5 = BatchItems.Where((BeamBatchItem beamBatchItem5) =>
			{
				if (beamBatchItem5 != null)
				{
					if (!string.IsNullOrEmpty(KYxB7jvtOTZ) && KYxB7jvtOTZ != "Tất cả" && !oeHj5dgLJPh(beamBatchItem5.StoryName, KYxB7jvtOTZ))
					{
						return false;
					}
					if (Math.Abs(beamBatchItem5.X1) + Math.Abs(beamBatchItem5.Y1) + Math.Abs(beamBatchItem5.X2) + Math.Abs(beamBatchItem5.Y2) >= 0.001)
					{
						return true;
					}
					return false;
				}
				return false;
			}).ToList();
			if (list5.Count == 0 && BatchItems.Count > 0)
			{
				list5 = BatchItems.Where((BeamBatchItem beamBatchItem5) => beamBatchItem5 != null && Math.Abs(beamBatchItem5.X1) + Math.Abs(beamBatchItem5.Y1) + Math.Abs(beamBatchItem5.X2) + Math.Abs(beamBatchItem5.Y2) > 0.001).ToList();
			}
			List<BeamBatchItem> list6 = BatchItems.Where((BeamBatchItem beamBatchItem5) => beamBatchItem5 != null && Math.Abs(beamBatchItem5.X1) + Math.Abs(beamBatchItem5.Y1) + Math.Abs(beamBatchItem5.X2) + Math.Abs(beamBatchItem5.Y2) >= 0.001).ToList();
			foreach (IGrouping<string, BeamBatchItem> item2 in ((list6.Count <= 0) ? list5 : list6).GroupBy((BeamBatchItem b) =>
			{
				string storyName = b.StoryName;
				string text7 = ((!string.IsNullOrEmpty(b.EtabsName)) ? b.EtabsName : (string.IsNullOrEmpty(b.GroupName) ? Guid.NewGuid().ToString() : b.GroupName));
				return storyName + "||" + text7;
			}, StringComparer.OrdinalIgnoreCase).ToList())
			{
				BeamBatchItem beamBatchItem = item2.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "Start", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem2 = item2.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "Mid", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem3 = item2.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "End", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem4 = beamBatchItem ?? beamBatchItem2 ?? beamBatchItem3 ?? item2.First();
				double num4 = Math.Sqrt(Math.Pow(beamBatchItem4.X2 - beamBatchItem4.X1, 2.0) + Math.Pow(beamBatchItem4.Y2 - beamBatchItem4.Y1, 2.0));
				if (!(num4 >= 0.001))
				{
					num4 = ((!(beamBatchItem4.SpanLength <= 0.0)) ? (beamBatchItem4.SpanLength / 1000.0) : 1.0);
				}
				string rebarTopLeft;
				if (string.IsNullOrWhiteSpace(beamBatchItem?.RebarProvidedTop))
				{
					rebarTopLeft = ((!string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedTop)) ? beamBatchItem4.RebarProvidedTop : "");
				}
				else
				{
					rebarTopLeft = beamBatchItem.RebarProvidedTop;
				}
				string rebarTopMid = ((!string.IsNullOrWhiteSpace(beamBatchItem2?.RebarProvidedTop)) ? beamBatchItem2.RebarProvidedTop : "");
				string rebarTopRight;
				if (string.IsNullOrWhiteSpace(beamBatchItem3?.RebarProvidedTop))
				{
					rebarTopRight = ((!string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedTop)) ? beamBatchItem4.RebarProvidedTop : "");
				}
				else
				{
					rebarTopRight = beamBatchItem3.RebarProvidedTop;
				}
				string rebarBottomMid;
				if (string.IsNullOrWhiteSpace(beamBatchItem2?.RebarProvidedBot))
				{
					rebarBottomMid = (string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedBot) ? "" : beamBatchItem4.RebarProvidedBot);
				}
				else
				{
					rebarBottomMid = beamBatchItem2.RebarProvidedBot;
				}
				string rebarBottomLeft = (string.IsNullOrWhiteSpace(beamBatchItem?.RebarProvidedBot) ? "" : beamBatchItem.RebarProvidedBot);
				string rebarBottomRight = ((!string.IsNullOrWhiteSpace(beamBatchItem3?.RebarProvidedBot)) ? beamBatchItem3.RebarProvidedBot : "");
				string text3;
				if (string.IsNullOrWhiteSpace(beamBatchItem4.StirrupProvided))
				{
					text3 = ((beamBatchItem4.StirrupDiam <= 0) ? "" : $"D{beamBatchItem4.StirrupDiam}a{beamBatchItem4.StirrupSpacing}");
				}
				else
				{
					text3 = beamBatchItem4.StirrupProvided;
				}
				HtBeam item = new HtBeam
				{
					Id = value++,
					Name = (string.IsNullOrEmpty(beamBatchItem4.EtabsName) ? ((!string.IsNullOrEmpty(beamBatchItem4.GroupName)) ? beamBatchItem4.GroupName : $"B{value}") : beamBatchItem4.EtabsName),
					Story = func(beamBatchItem4.StoryName),
					Width = ((beamBatchItem4.b <= 0.0) ? 0.22 : (beamBatchItem4.b / 1000.0)),
					Height = ((beamBatchItem4.h <= 0.0) ? 0.4 : (beamBatchItem4.h / 1000.0)),
					L = num4,
					Dir = ((Math.Abs(beamBatchItem4.X2 - beamBatchItem4.X1) < Math.Abs(beamBatchItem4.Y2 - beamBatchItem4.Y1)) ? "Y" : "X"),
					N1 = new HtNode
					{
						X = beamBatchItem4.X1 - num2,
						Y = beamBatchItem4.Y1 - num3,
						Z = func2(func(beamBatchItem4.StoryName))
					},
					N2 = new HtNode
					{
						X = beamBatchItem4.X2 - num2,
						Y = beamBatchItem4.Y2 - num3,
						Z = func2(func(beamBatchItem4.StoryName))
					},
					RebarTopLeft = rebarTopLeft,
					RebarTopMid = rebarTopMid,
					RebarTopRight = rebarTopRight,
					RebarBottomMid = rebarBottomMid,
					RebarBottomLeft = rebarBottomLeft,
					RebarBottomRight = rebarBottomRight,
					RebarStirrup = text3,
					RebarStirrupLeft = text3,
					RebarStirrupRight = text3,
					Mmid = (beamBatchItem2?.MomentBot ?? beamBatchItem4.MomentBot)
				};
				htFemEngine.Beams.Add(item);
			}
			List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> list7 = RevitDesignDataPusher.pSIN7cNkHFE(nsEj1no8fjg, htFemEngine, yKJB73pfvI7, list);
			kcrjq9MbUxH = htFemEngine;
			tI2jqxs7lUI = list7;
			List<BeamChainMatchRow> list8 = RevitDesignDataPusher.dVfN7R7wLeh(list7, htFemEngine);
			if (!string.IsNullOrEmpty(KYxB7jvtOTZ) && KYxB7jvtOTZ != "Tất cả")
			{
				list8 = list8.Where((BeamChainMatchRow g) =>
				{
					if (!(g.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2))
					{
						return false;
					}
					if (yKJB73pfvI7.HasValue && tEVBk5Gb89e7Wet6HiBW2.Story == yKJB73pfvI7.Value)
					{
						return true;
					}
					if (X9RB7NxT9NG != null && string.Equals(tEVBk5Gb89e7Wet6HiBW2.LevelName?.Trim(), X9RB7NxT9NG.Name?.Trim(), StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return (!string.IsNullOrEmpty(tEVBk5Gb89e7Wet6HiBW2.LevelName) && oeHj5dgLJPh(tEVBk5Gb89e7Wet6HiBW2.LevelName, KYxB7jvtOTZ)) ? true : false;
				}).ToList();
			}
			foreach (BeamChainMatchRow item3 in list8)
			{
				item3.X1 += num2;
				item3.Y1 += num3;
				item3.X2 += num2;
				item3.Y2 += num3;
				if (item3.Spans == null)
				{
					continue;
				}
				foreach (BeamSpanMatchRow span in item3.Spans)
				{
					span.X1 += num2;
					span.Y1 += num3;
					span.X2 += num2;
					span.Y2 += num3;
				}
			}
			if (!string.IsNullOrEmpty(KYxB7jvtOTZ))
			{
				cv4j7QCkL0C[KYxB7jvtOTZ] = list8.ToList();
			}
			if (list == null)
			{
				List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> list9 = new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW>(list7 ?? new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW>());
				HashSet<int> hashSet = new HashSet<int>();
				if (yKJB73pfvI7.HasValue)
				{
					hashSet.Add(yKJB73pfvI7.Value);
				}
				IEnumerable<string> first = from b in BatchItems
					where b != null && !string.IsNullOrEmpty(b.StoryName) && b.StoryName != "Tất cả"
					select b.StoryName;
				IEnumerable<string> planStoryList = PlanStoryList;
				foreach (string MVmB7hTggHb in (from s in first.Concat(planStoryList ?? Enumerable.Empty<string>())
					where !string.IsNullOrEmpty(s) && s != "Tất cả"
					select s).Distinct(StringComparer.OrdinalIgnoreCase).ToList())
				{
					if (!string.IsNullOrEmpty(KYxB7jvtOTZ) && string.Equals(MVmB7hTggHb, KYxB7jvtOTZ, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					int MKOB7wIRYb0 = func(MVmB7hTggHb);
					if (MKOB7wIRYb0 < 0 || MKOB7wIRYb0 >= qXLB7TsMOtV.Count)
					{
						continue;
					}
					List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> list10 = RevitDesignDataPusher.pSIN7cNkHFE(nsEj1no8fjg, htFemEngine, MKOB7wIRYb0);
					if (list10 == null || list10.Count == 0)
					{
						continue;
					}
					if (hashSet.Add(MKOB7wIRYb0))
					{
						list9.AddRange(list10);
					}
					List<BeamChainMatchRow> source = RevitDesignDataPusher.dVfN7R7wLeh(list10, htFemEngine);
					source = source.Where((BeamChainMatchRow g) =>
					{
						if (!(g.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2))
						{
							return false;
						}
						return tEVBk5Gb89e7Wet6HiBW2.Story == MKOB7wIRYb0 || oeHj5dgLJPh(tEVBk5Gb89e7Wet6HiBW2.LevelName, MVmB7hTggHb);
					}).ToList();
					foreach (BeamChainMatchRow item4 in source)
					{
						item4.X1 += num2;
						item4.Y1 += num3;
						item4.X2 += num2;
						item4.Y2 += num3;
						if (item4.Spans == null)
						{
							continue;
						}
						foreach (BeamSpanMatchRow span2 in item4.Spans)
						{
							span2.X1 += num2;
							span2.Y1 += num3;
							span2.X2 += num2;
							span2.Y2 += num3;
						}
					}
					cv4j7QCkL0C[MVmB7hTggHb] = source.ToList();
				}
				tI2jqxs7lUI = list9;
			}
			AT3j8VC6mUg(list8);
			int value2 = Enumerable.Count(list8, (BeamChainMatchRow g) => g.MatchStatus == "MATCHED");
			string text4 = ((list != null && list.Count > 0) ? $"tu {list.Count} dam chon" : "toan tang");
			StatusMessage = $"Da quet {list7.Count} chuoi dam Revit ({text4}). Khop: {value2}/{list7.Count} chuoi.";
			try
			{
				string text5 = ((!string.IsNullOrEmpty(KYxB7jvtOTZ)) ? KYxB7jvtOTZ : "(Tat ca)");
				string text6 = ((yKJB73pfvI7.HasValue && yKJB73pfvI7.Value < qXLB7TsMOtV.Count) ? qXLB7TsMOtV[yKJB73pfvI7.Value].Name : "Chua xac dinh");
				List<string> list11 = new List<string>();
				list11.Add("=== NHAT KY QUET VA SO KHOP CHUOI DAM REVIT - ETABS ===");
				list11.Add($"Thoi gian: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
				list11.Add("Story ETABS: " + text5);
				list11.Add("Level Revit: " + text6);
				list11.Add($"Origin Offset: dx={num2:F4}m, dy={num3:F4}m");
				list11.Add("Che do: " + text4);
				list11.Add($"Tong chuoi dam Revit: {list7.Count} chuoi. Khop hoan hao: {value2} chuoi.");
				list11.Add("-------------------------------------------------------");
				for (int num5 = 0; num5 < list8.Count; num5++)
				{
					BeamChainMatchRow beamChainMatchRow2 = list8[num5];
					string value3 = ((!(beamChainMatchRow2.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW)) ? "?" : tEVBk5Gb89e7Wet6HiBW.Dir);
					list11.Add($"[{num5 + 1}] Chuoi: {beamChainMatchRow2.ChainName} | Huong: {value3} | So nhip Revit: {beamChainMatchRow2.RevitSpansCount} | FEM: {beamChainMatchRow2.FemChainName} ({beamChainMatchRow2.FemSpansCount} thanh)");
					list11.Add("    Trang thai: " + beamChainMatchRow2.MatchStatus + " | Ly do: " + beamChainMatchRow2.Reason);
					list11.Add($"    Toa do: ({beamChainMatchRow2.X1:F3}, {beamChainMatchRow2.Y1:F3}) -> ({beamChainMatchRow2.X2:F3}, {beamChainMatchRow2.Y2:F3})");
					if (beamChainMatchRow2.Spans != null && beamChainMatchRow2.Spans.Count > 0)
					{
						for (int num6 = 0; num6 < beamChainMatchRow2.Spans.Count; num6++)
						{
							BeamSpanMatchRow beamSpanMatchRow2 = beamChainMatchRow2.Spans[num6];
							string value4 = (string.IsNullOrWhiteSpace(beamSpanMatchRow2.FemNames) ? "(Khong co FEM)" : beamSpanMatchRow2.FemNames);
							list11.Add($"      - Nhip {num6 + 1}: L={beamSpanMatchRow2.SpanLengthM:F2}m [{beamSpanMatchRow2.SpanDisplay}] => FEM: {value4}");
						}
					}
				}
				File.WriteAllLines(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "HtStructural_RevitBeamMapLog.txt"), list11, Encoding.UTF8);
				StatusMessage += " (Da ghi log ra Desktop)";
			}
			catch
			{
			}
			cgfj8UbQxXo();
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
			return;
			IL_14bd:
			obj = null;
			goto IL_14bf;
			IL_14bf:
			string mkLB7RJneUN = (string)obj;
			X9RB7NxT9NG = qXLB7TsMOtV.FirstOrDefault((Level l) => string.Equals(l.Name?.Trim(), mkLB7RJneUN, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(l.Name, mkLB7RJneUN) || oeHj5dgLJPh(l.Name, KYxB7jvtOTZ));
			if (X9RB7NxT9NG != null)
			{
				yKJB73pfvI7 = qXLB7TsMOtV.IndexOf(X9RB7NxT9NG);
			}
			goto IL_1246;
		}
		catch (Exception ex2)
		{
			StatusMessage = "Loi quet dam Revit: " + ex2.Message;
			wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
		}
	}

	private void sHDj5uUSRXY(BeamChainMatchRow beamChainMatchRow_2, RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0)
	{
		if (beamChainMatchRow_2 == null || tEVBk5Gb89e7Wet6HiBW_0 == null)
		{
			return;
		}
		if (kcrjq9MbUxH != null)
		{
			RevitDesignDataPusher.iVSN7BMVGle(new List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> { tEVBk5Gb89e7Wet6HiBW_0 }, kcrjq9MbUxH.Beams);
		}
		beamChainMatchRow_2.Spans.Clear();
		SelectedChainSpans.Clear();
		double gridOffsetDxMeters = GridOffsetDxMeters;
		double gridOffsetDyMeters = GridOffsetDyMeters;
		for (int num = 0; num < tEVBk5Gb89e7Wet6HiBW_0.Spans.Count; num++)
		{
			RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI s = tEVBk5Gb89e7Wet6HiBW_0.Spans[num];
			RevitDesignDataPusher.wKAN7G87Jh6(s);
			BeamSpanMatchRow beamSpanMatchRow2 = new BeamSpanMatchRow
			{
				ChainId = tEVBk5Gb89e7Wet6HiBW_0.Id,
				ChainName = tEVBk5Gb89e7Wet6HiBW_0.Name,
				Story = (tEVBk5Gb89e7Wet6HiBW_0.Story + 1).ToString(),
				SpanIndex = num,
				TotalSpansInChain = tEVBk5Gb89e7Wet6HiBW_0.Spans.Count,
				SpanLengthM = Math.Round(s.LengthMm / 1000.0, 2),
				RevitElementId = ((s.HostElement != null) ? s.HostElement.Id.bqynAg4Pog4() : 0)
			};
			Element hostElement = s.HostElement;
			object obj;
			if (hostElement != null)
			{
				obj = hostElement.Name;
				if (obj != null)
				{
					goto IL_017a;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_017a;
			IL_017a:
			beamSpanMatchRow2.RevitElementName = (string)obj;
			beamSpanMatchRow2.Section = $"{s.WidthMm:F0}x{s.HeightMm:F0}";
			beamSpanMatchRow2.BeamWidthM = s.WidthMm / 1000.0;
			beamSpanMatchRow2.BeamHeightM = s.HeightMm / 1000.0;
			beamSpanMatchRow2.FemSegmentsCount = s.FemSegments.Count;
			beamSpanMatchRow2.FemNames = string.Join(", ", s.FemSegments.Select((HtBeam b) => b.Name));
			beamSpanMatchRow2.TopRebar = s.TopRebarText ?? "";
			beamSpanMatchRow2.BotRebar = s.BotRebarText ?? "";
			beamSpanMatchRow2.Stirrup = s.StirrupText ?? "";
			BeamSpanMatchRow beamSpanMatchRow3 = beamSpanMatchRow2;
			string matchStatus;
			if (s.FemSegments.Count != 0)
			{
				matchStatus = ((s.FemSegments.Count != 1) ? "MATCHED_MERGED" : "MATCHED_1TO1");
			}
			else
			{
				matchStatus = "UNMATCHED";
			}
			beamSpanMatchRow3.MatchStatus = matchStatus;
			beamSpanMatchRow2.X1 = (s.StartPointFeet?.X ?? 0.0) * 0.3048 + gridOffsetDxMeters;
			beamSpanMatchRow2.Y1 = (s.StartPointFeet?.Y ?? 0.0) * 0.3048 + gridOffsetDyMeters;
			beamSpanMatchRow2.X2 = (s.EndPointFeet?.X ?? 0.0) * 0.3048 + gridOffsetDxMeters;
			beamSpanMatchRow2.Y2 = (s.EndPointFeet?.Y ?? 0.0) * 0.3048 + gridOffsetDyMeters;
			beamSpanMatchRow2.InnerFemDivisions = new List<double>(s.InnerDivisions);
			BeamSpanMatchRow beamSpanMatchRow4 = beamSpanMatchRow2;
			if (s.FemSegments.Count > 0)
			{
				List<string> values = s.FemSegments.Select((HtBeam b) => $"{Math.Round(b.Width * 1000.0):F0}x{Math.Round(b.Height * 1000.0):F0}").Distinct().ToList();
				beamSpanMatchRow4.FemSection = string.Join(", ", values);
				if (s.FemSegments.Any((HtBeam b) => !(Math.Abs(Math.Round(b.Width * 1000.0) - s.WidthMm) <= 10.0) || Math.Abs(Math.Round(b.Height * 1000.0) - s.HeightMm) > 10.0))
				{
					beamSpanMatchRow4.HasSectionMismatch = true;
					beamSpanMatchRow4.Note = $"Khác tiết diện: Revit {s.WidthMm:F0}x{s.HeightMm:F0} ≠ ETABS {beamSpanMatchRow4.FemSection}";
				}
			}
			beamChainMatchRow_2.Spans.Add(beamSpanMatchRow4);
			SelectedChainSpans.Add(beamSpanMatchRow4);
		}
		beamChainMatchRow_2.RevitSpansCount = tEVBk5Gb89e7Wet6HiBW_0.Spans.Count;
		List<BeamSpanMatchRow> list = beamChainMatchRow_2.Spans.Where((BeamSpanMatchRow sp) => sp.HasSectionMismatch).ToList();
		if (list.Count > 0)
		{
			beamChainMatchRow_2.HasSectionMismatch = true;
			if (beamChainMatchRow_2.MatchStatus == "MATCHED")
			{
				string value = string.Join(", ", list.Select((BeamSpanMatchRow sp) => $"N{sp.SpanIndex + 1} ({sp.Section} ≠ E:{sp.FemSection})"));
				beamChainMatchRow_2.Reason = $"Khớp {beamChainMatchRow_2.RevitSpansCount} nhịp nhưng khác tiết diện tại: {value}";
			}
		}
		OnPropertyChanged("SelectedChainSpans");
		wB7j1UMQqoQ?.Invoke(this, EventArgs.Empty);
	}

	public void vV9j51Zbitb(BeamSupportNode beamSupportNode_0, string string_35)
	{
		if (beamSupportNode_0 != null && !beamSupportNode_0.IsLocked && SelectedBeamChainMappingGroup != null && SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
		{
			if (string_35 == "DEFAULT")
			{
				beamSupportNode_0.Role = beamSupportNode_0.DefaultRole;
			}
			else
			{
				beamSupportNode_0.Role = string_35;
			}
			RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW_);
			sHDj5uUSRXY(SelectedBeamChainMappingGroup, tEVBk5Gb89e7Wet6HiBW_);
		}
	}

	public void cpBj57hsqOt(BeamSupportNode beamSupportNode_0)
	{
		if (beamSupportNode_0 != null && !beamSupportNode_0.IsLocked && SelectedBeamChainMappingGroup != null && SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
		{
			beamSupportNode_0.Role = ((!(beamSupportNode_0.Role == "SUPPORT")) ? "SUPPORT" : "SECONDARY");
			RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW_);
			sHDj5uUSRXY(SelectedBeamChainMappingGroup, tEVBk5Gb89e7Wet6HiBW_);
		}
	}

	public void FZBj5On4gJJ()
	{
		if (SelectedBeamChainMappingGroup == null || !(SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_))
		{
			return;
		}
		foreach (BeamSupportNode node in SelectedBeamChainMappingGroup.Nodes)
		{
			if (!node.IsLocked)
			{
				node.Role = node.DefaultRole;
			}
		}
		RevitDesignDataPusher.GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW_);
		sHDj5uUSRXY(SelectedBeamChainMappingGroup, tEVBk5Gb89e7Wet6HiBW_);
	}

	public void L9Rj5qb1TLv()
	{
		if (kcrjq9MbUxH == null || kcrjq9MbUxH.Beams == null || kcrjq9MbUxH.Beams.Count == 0 || BatchItems == null || BatchItems.Count == 0)
		{
			return;
		}
		Dictionary<string, List<BeamBatchItem>> dictionary = (from b in BatchItems
			where !string.IsNullOrEmpty(b.EtabsName)
			group b by b.EtabsName).ToDictionary((IGrouping<string, BeamBatchItem> g) => g.Key, (IGrouping<string, BeamBatchItem> g) => g.ToList(), StringComparer.OrdinalIgnoreCase);
		Dictionary<string, List<BeamBatchItem>> dictionary2 = (from b in BatchItems
			where !string.IsNullOrEmpty(b.GroupName)
			group b by b.GroupName).ToDictionary((IGrouping<string, BeamBatchItem> g) => g.Key, (IGrouping<string, BeamBatchItem> g) => g.ToList(), StringComparer.OrdinalIgnoreCase);
		foreach (HtBeam oxQB7XtFh7d in kcrjq9MbUxH.Beams)
		{
			List<BeamBatchItem> list = null;
			string EAIB70qjh5j = ((kcrjq9MbUxH.Levels != null && oxQB7XtFh7d.Story >= 0 && oxQB7XtFh7d.Story < kcrjq9MbUxH.Levels.Count) ? kcrjq9MbUxH.Levels[oxQB7XtFh7d.Story].Name : null);
			if (!string.IsNullOrEmpty(oxQB7XtFh7d.Name) && !string.IsNullOrEmpty(EAIB70qjh5j))
			{
				List<BeamBatchItem> list2 = BatchItems.Where((BeamBatchItem b) =>
				{
					if (b == null || (!string.Equals(b.EtabsName, oxQB7XtFh7d.Name, StringComparison.OrdinalIgnoreCase) && !string.Equals(b.GroupName, oxQB7XtFh7d.Name, StringComparison.OrdinalIgnoreCase)))
					{
						return false;
					}
					return oeHj5dgLJPh(b.StoryName, EAIB70qjh5j) || string.Equals(IFSj5F702kh(b.StoryName), EAIB70qjh5j, StringComparison.OrdinalIgnoreCase);
				}).ToList();
				if (list2.Count > 0)
				{
					list = list2;
				}
			}
			if (list == null)
			{
				if (string.IsNullOrEmpty(oxQB7XtFh7d.Name) || !dictionary.TryGetValue(oxQB7XtFh7d.Name, out var value))
				{
					if (!string.IsNullOrEmpty(oxQB7XtFh7d.Name) && dictionary2.TryGetValue(oxQB7XtFh7d.Name, out var value2))
					{
						list = value2;
					}
				}
				else
				{
					list = value;
				}
			}
			if (list != null && list.Count != 0)
			{
				BeamBatchItem beamBatchItem = list.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "Start", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem2 = list.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "Mid", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem3 = list.FirstOrDefault((BeamBatchItem x) => string.Equals(x.Location, "End", StringComparison.OrdinalIgnoreCase));
				BeamBatchItem beamBatchItem4 = beamBatchItem ?? beamBatchItem2 ?? beamBatchItem3 ?? list.First();
				string rebarTopLeft;
				if (string.IsNullOrWhiteSpace(beamBatchItem?.RebarProvidedTop))
				{
					rebarTopLeft = ((!string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedTop)) ? beamBatchItem4.RebarProvidedTop : "");
				}
				else
				{
					rebarTopLeft = beamBatchItem.RebarProvidedTop;
				}
				string rebarTopMid = ((!string.IsNullOrWhiteSpace(beamBatchItem2?.RebarProvidedTop)) ? beamBatchItem2.RebarProvidedTop : "");
				string rebarTopRight;
				if (string.IsNullOrWhiteSpace(beamBatchItem3?.RebarProvidedTop))
				{
					rebarTopRight = (string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedTop) ? "" : beamBatchItem4.RebarProvidedTop);
				}
				else
				{
					rebarTopRight = beamBatchItem3.RebarProvidedTop;
				}
				string rebarBottomMid;
				if (string.IsNullOrWhiteSpace(beamBatchItem2?.RebarProvidedBot))
				{
					rebarBottomMid = ((!string.IsNullOrWhiteSpace(beamBatchItem4.RebarProvidedBot)) ? beamBatchItem4.RebarProvidedBot : "");
				}
				else
				{
					rebarBottomMid = beamBatchItem2.RebarProvidedBot;
				}
				string rebarBottomLeft = ((!string.IsNullOrWhiteSpace(beamBatchItem?.RebarProvidedBot)) ? beamBatchItem.RebarProvidedBot : "");
				string rebarBottomRight = (string.IsNullOrWhiteSpace(beamBatchItem3?.RebarProvidedBot) ? "" : beamBatchItem3.RebarProvidedBot);
				string text;
				if (string.IsNullOrWhiteSpace(beamBatchItem4.StirrupProvided))
				{
					text = ((beamBatchItem4.StirrupDiam <= 0) ? "" : $"D{beamBatchItem4.StirrupDiam}a{beamBatchItem4.StirrupSpacing}");
				}
				else
				{
					text = beamBatchItem4.StirrupProvided;
				}
				oxQB7XtFh7d.RebarTopLeft = rebarTopLeft;
				oxQB7XtFh7d.RebarTopMid = rebarTopMid;
				oxQB7XtFh7d.RebarTopRight = rebarTopRight;
				oxQB7XtFh7d.RebarBottomMid = rebarBottomMid;
				oxQB7XtFh7d.RebarBottomLeft = rebarBottomLeft;
				oxQB7XtFh7d.RebarBottomRight = rebarBottomRight;
				oxQB7XtFh7d.RebarStirrup = text;
				oxQB7XtFh7d.RebarStirrupLeft = text;
				oxQB7XtFh7d.RebarStirrupRight = text;
				oxQB7XtFh7d.Mmid = beamBatchItem2?.MomentBot ?? beamBatchItem4.MomentBot;
			}
		}
		if (tI2jqxs7lUI != null)
		{
			foreach (RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW item in tI2jqxs7lUI)
			{
				if (item?.Spans == null)
				{
					continue;
				}
				foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span in item.Spans)
				{
					RevitDesignDataPusher.wKAN7G87Jh6(span);
				}
			}
		}
		if (cv4j7QCkL0C != null)
		{
			foreach (List<BeamChainMatchRow> value3 in cv4j7QCkL0C.Values)
			{
				if (value3 == null)
				{
					continue;
				}
				foreach (BeamChainMatchRow item2 in value3)
				{
					RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW = item2?.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
					if (tEVBk5Gb89e7Wet6HiBW?.Spans == null)
					{
						continue;
					}
					for (int num = 0; num < tEVBk5Gb89e7Wet6HiBW.Spans.Count; num++)
					{
						RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI = tEVBk5Gb89e7Wet6HiBW.Spans[num];
						RevitDesignDataPusher.wKAN7G87Jh6(fgcbYdGbRSuMprIevHQI);
						if (item2.Spans != null && num < item2.Spans.Count)
						{
							item2.Spans[num].TopRebar = fgcbYdGbRSuMprIevHQI.TopRebarText ?? "";
							item2.Spans[num].BotRebar = fgcbYdGbRSuMprIevHQI.BotRebarText ?? "";
							item2.Spans[num].Stirrup = fgcbYdGbRSuMprIevHQI.StirrupText ?? "";
						}
					}
				}
			}
		}
		if (BeamChainMappingGroups == null || BeamChainMappingGroups.Count <= 0)
		{
			return;
		}
		foreach (BeamChainMatchRow beamChainMappingGroup in BeamChainMappingGroups)
		{
			if (!(beamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW { Spans: not null } tEVBk5Gb89e7Wet6HiBW2))
			{
				continue;
			}
			foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span2 in tEVBk5Gb89e7Wet6HiBW2.Spans)
			{
				RevitDesignDataPusher.wKAN7G87Jh6(span2);
			}
		}
		if (SelectedBeamChainMappingGroup != null && SelectedBeamChainMappingGroup.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_)
		{
			sHDj5uUSRXY(SelectedBeamChainMappingGroup, tEVBk5Gb89e7Wet6HiBW_);
		}
	}

	public void R0Zj5gUwmad()
	{
		if (SelectedBeamChainMappingGroup != null)
		{
			L9Rj5qb1TLv();
			RcAj5hFnyx2(BatchBeamRequestId.PushMappedRebarToRevit);
		}
	}

	public void xwPj5adYMvn(UIApplication uiapplication_0)
	{
		try
		{
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			L9Rj5qb1TLv();
			if (!string.IsNullOrWhiteSpace(CustomConfigFolderPath))
			{
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				if (beamDetailingSettings != null && !string.Equals(beamDetailingSettings.ConfigFolderPath, CustomConfigFolderPath, StringComparison.OrdinalIgnoreCase))
				{
					beamDetailingSettings.ConfigFolderPath = CustomConfigFolderPath;
					BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
				}
			}
			else
			{
				BeamDetailingSettings beamDetailingSettings2 = BeamConfigRepository.xnynzv35fun();
				if (!string.IsNullOrWhiteSpace(beamDetailingSettings2?.ConfigFolderPath))
				{
					CustomConfigFolderPath = beamDetailingSettings2.ConfigFolderPath;
				}
			}
			if (BatchItems != null && BatchItems.Count > 0 && BatchItems.Any((BeamBatchItem b) => b != null && string.IsNullOrWhiteSpace(b.RebarProvidedTop) && string.IsNullOrWhiteSpace(b.RebarProvidedBot)))
			{
				y0Cj5c68kuA(uiapplication_0);
			}
			if (kcrjq9MbUxH == null || tI2jqxs7lUI == null || tI2jqxs7lUI.Count == 0)
			{
				na2j55TMhtt(uiapplication_0);
			}
			L9Rj5qb1TLv();
			if (kcrjq9MbUxH == null || tI2jqxs7lUI == null || tI2jqxs7lUI.Count == 0)
			{
				StatusMessage = "Chua co du lieu chuoi dam Revit. Hay an 'Quet Revit' truoc.";
				System.Windows.MessageBox.Show("Chưa có dữ liệu chuỗi dầm Revit. Vui lòng bấm 'Quét Revit' trước khi đẩy thép.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			int num = 0;
			List<string> list = new List<string>();
			List<RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW> list2 = tI2jqxs7lUI.Where((RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW c) => c.Spans.Count > 0 && c.RevitElements.Count > 0).ToList();
			foreach (RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW item in list2)
			{
				string string_ = (string.IsNullOrEmpty(item.LevelName) ? Convert.ToString(item.Story) : item.LevelName);
				if (RevitDesignDataPusher.jK4N7bFElhr(CustomConfigFolderPath, string_, item, nsEj1no8fjg, kcrjq9MbUxH, out var string_2))
				{
					num++;
				}
				else if (!string.IsNullOrEmpty(string_2))
				{
					list.Add(item.Name + ": " + string_2);
				}
			}
			StatusMessage = $"Da luu thanh cong {num}/{list2.Count} chuoi dam vao Revit Storage!";
			int value = list2.Select((RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW c) => (!string.IsNullOrEmpty(c.LevelName)) ? c.LevelName : c.Story.ToString()).Distinct(StringComparer.OrdinalIgnoreCase).Count();
			string value2 = ((!string.IsNullOrWhiteSpace(CustomConfigFolderPath)) ? CustomConfigFolderPath : "(Revit Storage / Mặc định)");
			string text = $"Đã đẩy thành công cấu hình {num} chuỗi dầm (trên {value} tầng)!\nThư mục cấu hình: {value2}\nTrong Tool Vẽ Thép Dầm, nhấn nút Xoay (↻) để chọn file cấu hình HtBeamRebar.htrebar và cập nhật toàn bộ dầm.";
			if (list.Count > 0)
			{
				text = text + $"\nCảnh báo ({list.Count} lỗi):\n" + string.Join("\n", list.Take(3));
			}
			System.Windows.MessageBox.Show(text, "Đẩy thép sang Revit thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi day thep vao Revit: " + ex.Message;
			System.Windows.MessageBox.Show("Lỗi: " + ex.Message, "Lỗi đẩy thép", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void fbRj5KibsYh(object object_1)
	{
		BeamChainMatchRow beamChainMatchRow2 = (object_1 as BeamChainMatchRow) ?? SelectedBeamChainMappingGroup;
		if (beamChainMatchRow2 == null)
		{
			return;
		}
		if (beamChainMatchRow2.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW { Spans: not null } tEVBk5Gb89e7Wet6HiBW && tEVBk5Gb89e7Wet6HiBW.Spans.Count != 0)
		{
			try
			{
				StatusMessage = "Dang ket noi ETABS de dong bo tiet dien chuoi " + beamChainMatchRow2.ChainName + "...";
				CsiApiAssemblyResolver.Dq7MaVQPbYH();
				cSapModel sapModel = ((SelectedEtabsInstance != null) ? new EtabsConnection(SelectedEtabsInstance.Pid) : new EtabsConnection()).SapModel;
				if (sapModel == null)
				{
					StatusMessage = "Khong the ket noi ETABS.";
					System.Windows.MessageBox.Show("Không thể kết nối đến ETABS. Vui lòng đảm bảo ETABS đang mở mô hình.", "Lỗi kết nối", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
				bool flag = false;
				try
				{
					if (flag = sapModel.GetModelIsLocked())
					{
						sapModel.SetModelIsLocked(Lockit: false);
					}
				}
				catch
				{
				}
				sapModel.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				sapModel.PropFrame.GetNameList(ref NumberNames, ref MyName);
				HashSet<string> hashSet = new HashSet<string>(MyName ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
				int NumberNames2 = 0;
				string[] MyName2 = null;
				try
				{
					sapModel.PropMaterial.GetNameList(ref NumberNames2, ref MyName2);
				}
				catch
				{
				}
				object obj3;
				if (MyName2 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = MyName2.FirstOrDefault((string m) => m.StartsWith("B", StringComparison.OrdinalIgnoreCase) || m.StartsWith("C", StringComparison.OrdinalIgnoreCase));
					if (obj3 != null)
					{
						goto IL_0332;
					}
				}
				obj3 = ((MyName2 != null && MyName2.Length != 0) ? MyName2[0] : "B20");
				goto IL_0332;
				IL_0332:
				string matProp = (string)obj3;
				int num = 0;
				foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span in tEVBk5Gb89e7Wet6HiBW.Spans)
				{
					if (span.FemSegments == null || span.FemSegments.Count == 0)
					{
						continue;
					}
					double widthMm = span.WidthMm;
					double heightMm = span.HeightMm;
					double num2 = widthMm / 1000.0;
					double num3 = heightMm / 1000.0;
					string text = $"{widthMm:F0}x{heightMm:F0}";
					if (!hashSet.Contains(text))
					{
						sapModel.PropFrame.SetRectangle(text, matProp, num3, num2);
						hashSet.Add(text);
					}
					foreach (HtBeam femSegment in span.FemSegments)
					{
						if (!string.IsNullOrEmpty(femSegment.Name))
						{
							sapModel.FrameObj.SetSection(femSegment.Name, text);
							femSegment.Width = num2;
							femSegment.Height = num3;
							femSegment.SectionName = text;
							num++;
						}
					}
					foreach (HtBeam oc9B7IxrF7i in span.FemSegments)
					{
						foreach (BeamBatchItem item in BatchItems.Where((BeamBatchItem bi) => string.Equals(bi.EtabsName, oc9B7IxrF7i.Name, StringComparison.OrdinalIgnoreCase)))
						{
							item.b = widthMm;
							item.h = heightMm;
						}
					}
				}
				sHDj5uUSRXY(beamChainMatchRow2, tEVBk5Gb89e7Wet6HiBW);
				beamChainMatchRow2.HasSectionMismatch = false;
				beamChainMatchRow2.MatchStatus = "MATCHED";
				beamChainMatchRow2.Reason = "";
				StatusMessage = $"Da dong bo ETABS theo Revit thanh cong cho {beamChainMatchRow2.ChainName} ({num} phan tu frame).";
				string value = (flag ? "\n(Mô hình ETABS đã được mở khóa tự động để cập nhật tiết diện)" : "");
				System.Windows.MessageBox.Show($"Đã đồng bộ tiết diện ETABS theo Revit cho chuỗi {beamChainMatchRow2.ChainName} thành công!{value}\nCác frame ETABS đã được gán tiết diện dầm tương ứng.", "Đồng bộ ETABS thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				StatusMessage = "Loi dong bo ETABS: " + ex.Message;
				System.Windows.MessageBox.Show("Lỗi khi đồng bộ ETABS: " + ex.Message, "Lỗi đồng bộ", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		StatusMessage = "Khong tim thay du lieu chuoi dam Revit.";
		System.Windows.MessageBox.Show("Không tìm thấy dữ liệu hình học chuỗi dầm Revit.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void OK9j5E0QR48(object object_1)
	{
		BeamChainMatchRow beamChainMatchRow2 = (object_1 as BeamChainMatchRow) ?? SelectedBeamChainMappingGroup;
		if (beamChainMatchRow2 != null)
		{
			if (!(beamChainMatchRow2.Chain is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW { Spans: not null } tEVBk5Gb89e7Wet6HiBW) || tEVBk5Gb89e7Wet6HiBW.Spans.Count == 0)
			{
				StatusMessage = "Khong tim thay du lieu chuoi dam Revit.";
				System.Windows.MessageBox.Show("Không tìm thấy dữ liệu hình học chuỗi dầm Revit.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				YSWjqMsq8lG = beamChainMatchRow2;
				StatusMessage = "Dang gui yeu cau dong bo tiet dien Revit cho chuoi " + beamChainMatchRow2.ChainName + "...";
				RcAj5hFnyx2(BatchBeamRequestId.SyncSectionEtabsToRevit);
			}
		}
	}

	public void dSxj54NPhNh(UIApplication uiapplication_0)
	{
		_003C_003Ec__DisplayClass933_0 CS_0024_003C_003E8__locals20 = new _003C_003Ec__DisplayClass933_0();
		CS_0024_003C_003E8__locals20.It5B7SCjpOy = this;
		CS_0024_003C_003E8__locals20.X3eB7W3Tb6K = YSWjqMsq8lG ?? SelectedBeamChainMappingGroup;
		YSWjqMsq8lG = null;
		if (CS_0024_003C_003E8__locals20.X3eB7W3Tb6K == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals20.GLsB789VKDe = CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
		if (CS_0024_003C_003E8__locals20.GLsB789VKDe == null || CS_0024_003C_003E8__locals20.GLsB789VKDe.Spans == null || CS_0024_003C_003E8__locals20.GLsB789VKDe.Spans.Count == 0)
		{
			return;
		}
		try
		{
			gMsj1VbO2xT = uiapplication_0.ActiveUIDocument;
			nsEj1no8fjg = gMsj1VbO2xT.Document;
			int num = 0;
			using (Transaction transaction = new Transaction(nsEj1no8fjg, "Dong bo tiet dien Revit theo ETABS"))
			{
				transaction.Start();
				foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span in CS_0024_003C_003E8__locals20.GLsB789VKDe.Spans)
				{
					if (span.FemSegments == null || span.FemSegments.Count == 0)
					{
						continue;
					}
					HtBeam htBeam = span.FemSegments[0];
					double num2 = Math.Round(htBeam.Width * 1000.0);
					double num3 = Math.Round(htBeam.Height * 1000.0);
					if (num2 <= 0.0 || num3 <= 0.0 || (!(Math.Abs(span.WidthMm - num2) > 10.0) && Math.Abs(span.HeightMm - num3) <= 10.0) || !(span.HostElement is FamilyInstance familyInstance))
					{
						continue;
					}
					FamilySymbol familySymbol = ltcj5o0gb7e(nsEj1no8fjg, familyInstance, num2, num3);
					if (familySymbol != null)
					{
						if (familyInstance.Symbol.Id.bqynAg4Pog4() != familySymbol.Id.bqynAg4Pog4())
						{
							familyInstance.Symbol = familySymbol;
						}
						span.WidthMm = num2;
						span.HeightMm = num3;
						num++;
					}
				}
				transaction.Commit();
			}
			System.Windows.Application current2 = System.Windows.Application.Current;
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
					goto IL_01e3;
				}
			}
			obj = Dispatcher.CurrentDispatcher;
			goto IL_01e3;
			IL_01e3:
			Dispatcher val = (Dispatcher)obj;
			if (val.CheckAccess())
			{
				CS_0024_003C_003E8__locals20.ABEB7yN7lbP();
			}
			else
			{
				val.Invoke((Action)(() =>
				{
					CS_0024_003C_003E8__locals20.It5B7SCjpOy.sHDj5uUSRXY(CS_0024_003C_003E8__locals20.X3eB7W3Tb6K, CS_0024_003C_003E8__locals20.GLsB789VKDe);
					CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.HasSectionMismatch = false;
					CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.MatchStatus = "MATCHED";
					CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.Reason = "";
					CS_0024_003C_003E8__locals20.It5B7SCjpOy.wB7j1UMQqoQ?.Invoke(CS_0024_003C_003E8__locals20.It5B7SCjpOy, EventArgs.Empty);
				}));
			}
			StatusMessage = $"Da dong bo {num} nhip dam Revit theo ETABS cho chuoi {CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.ChainName}.";
			System.Windows.MessageBox.Show($"Đã đồng bộ thành công {num} nhịp dầm Revit theo ETABS cho chuỗi {CS_0024_003C_003E8__locals20.X3eB7W3Tb6K.ChainName}!", "Đồng bộ Revit thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			StatusMessage = "Loi dong bo dam Revit: " + ex.Message;
			System.Windows.MessageBox.Show("Lỗi khi đồng bộ dầm Revit: " + ex.Message, "Lỗi đồng bộ", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static FamilySymbol ltcj5o0gb7e(Document document_1, FamilyInstance familyInstance_0, double double_10, double double_11)
	{
		if (familyInstance_0 == null || familyInstance_0.Symbol == null)
		{
			return null;
		}
		FamilySymbol symbol = familyInstance_0.Symbol;
		Family family = symbol.Family;
		double num = double_10 / 304.8;
		double num2 = double_11 / 304.8;
		double num3 = 5.0 / 762.0;
		foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
		{
			if (!(document_1.GetElement(familySymbolId) is FamilySymbol familySymbol))
			{
				continue;
			}
			double num4 = dJej5kcc5e0(familySymbol, bool_38: true);
			double num5 = dJej5kcc5e0(familySymbol, bool_38: false);
			if (Math.Abs(num4 - num) <= num3 && !(Math.Abs(num5 - num2) > num3))
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				return familySymbol;
			}
		}
		string text = ((!(symbol.Name ?? "").Trim().EndsWith("mm", StringComparison.OrdinalIgnoreCase)) ? $"{double_10:F0}x{double_11:F0}" : $"{double_10:F0}x{double_11:F0}mm");
		int num6 = 1;
		string text2 = text;
		HashSet<string> hashSet = new HashSet<string>(from id in family.GetFamilySymbolIds()
			select document_1.GetElement(id)?.Name into n
			where !string.IsNullOrEmpty(n)
			select n, StringComparer.OrdinalIgnoreCase);
		while (hashSet.Contains(text2))
		{
			text2 = $"{text}_{num6++}";
		}
		if (!(symbol.Duplicate(text2) is FamilySymbol familySymbol2))
		{
			return null;
		}
		MK3j5AE5NEZ(familySymbol2, bool_38: true, num);
		MK3j5AE5NEZ(familySymbol2, bool_38: false, num2);
		if (!familySymbol2.IsActive)
		{
			familySymbol2.Activate();
		}
		return familySymbol2;
	}

	private static double dJej5kcc5e0(Element element_0, bool bool_38)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		BuiltInParameter parameterId = (bool_38 ? BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH : BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
		Parameter parameter = element_0.get_Parameter(parameterId);
		if (parameter != null && parameter.HasValue)
		{
			return parameter.AsDouble();
		}
		string[] array = (bool_38 ? new string[7] { "b", "B", "Width", "b_mm", "ChieuRong", "Bề rộng", "Chiều rộng" } : new string[7] { "h", "H", "Height", "h_mm", "ChieuCao", "Chiều cao", "Chieu Cao" });
		foreach (string name in array)
		{
			parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				return parameter.AsDouble();
			}
		}
		return 0.0;
	}

	private static void MK3j5AE5NEZ(Element element_0, bool bool_38, double double_10)
	{
		if (element_0 == null)
		{
			return;
		}
		BuiltInParameter parameterId = (bool_38 ? BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH : BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
		Parameter parameter = element_0.get_Parameter(parameterId);
		if (parameter == null || parameter.IsReadOnly)
		{
			string[] array = (bool_38 ? new string[7] { "b", "B", "Width", "b_mm", "ChieuRong", "Bề rộng", "Chiều rộng" } : new string[7] { "h", "H", "Height", "h_mm", "ChieuCao", "Chiều cao", "Chieu Cao" });
			foreach (string name in array)
			{
				parameter = element_0.LookupParameter(name);
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Double)
				{
					parameter.Set(double_10);
					break;
				}
			}
		}
		else
		{
			parameter.Set(double_10);
		}
	}

	public string IFSj5F702kh(string string_35)
	{
		if (!string.IsNullOrWhiteSpace(string_35))
		{
			string s = string_35.Trim().Normalize(NormalizationForm.FormC);
			if (StoryMappings != null && StoryMappings.Count > 0)
			{
				StoryMapItem storyMapItem = StoryMappings.FirstOrDefault((StoryMapItem x) => string.Equals(x.EtabsStory?.Trim().Normalize(NormalizationForm.FormC), s, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(x.EtabsStory, s));
				if (storyMapItem != null && !string.IsNullOrWhiteSpace(storyMapItem.RevitLevelName))
				{
					return storyMapItem.RevitLevelName.Trim().Normalize(NormalizationForm.FormC);
				}
			}
			return s;
		}
		return string.Empty;
	}

	public string V33j5YuQyA6(string string_35)
	{
		if (string.IsNullOrWhiteSpace(string_35))
		{
			return string.Empty;
		}
		string s = string_35.Trim().Normalize(NormalizationForm.FormC);
		if (StoryMappings != null && StoryMappings.Count > 0)
		{
			StoryMapItem storyMapItem = StoryMappings.FirstOrDefault((StoryMapItem x) => string.Equals(x.RevitLevelName?.Trim().Normalize(NormalizationForm.FormC), s, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(x.RevitLevelName, s));
			if (storyMapItem != null && !string.IsNullOrWhiteSpace(storyMapItem.EtabsStory))
			{
				return storyMapItem.EtabsStory.Trim().Normalize(NormalizationForm.FormC);
			}
		}
		return s;
	}

	public bool oeHj5dgLJPh(string string_35, string string_36)
	{
		if (string.IsNullOrWhiteSpace(string_35) || string.IsNullOrWhiteSpace(string_36))
		{
			return false;
		}
		string text = string_35.Trim();
		string text2 = string_36.Trim();
		if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			if (!Xiyj5pEXtVI(text, text2))
			{
				if (StoryMappings != null && StoryMappings.Count > 0)
				{
					foreach (StoryMapItem storyMapping in StoryMappings)
					{
						if ((string.Equals(storyMapping.EtabsStory?.Trim(), text, StringComparison.OrdinalIgnoreCase) || string.Equals(storyMapping.RevitLevelName?.Trim(), text, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(storyMapping.EtabsStory, text) || Xiyj5pEXtVI(storyMapping.RevitLevelName, text)) & (string.Equals(storyMapping.EtabsStory?.Trim(), text2, StringComparison.OrdinalIgnoreCase) || string.Equals(storyMapping.RevitLevelName?.Trim(), text2, StringComparison.OrdinalIgnoreCase) || Xiyj5pEXtVI(storyMapping.EtabsStory, text2) || Xiyj5pEXtVI(storyMapping.RevitLevelName, text2)))
						{
							return true;
						}
					}
				}
				return false;
			}
			return true;
		}
		return true;
	}

	private static bool Xiyj5pEXtVI(string string_35, string string_36)
	{
		if (!string.IsNullOrWhiteSpace(string_35) && !string.IsNullOrWhiteSpace(string_36))
		{
			string text = YgPj5ttOGMS(string_35.Trim()).Replace(" ", "").ToLowerInvariant();
			string text2 = YgPj5ttOGMS(string_36.Trim()).Replace(" ", "").ToLowerInvariant();
			if (text == text2)
			{
				return true;
			}
			if (!text.EndsWith(text2) && !text2.EndsWith(text))
			{
				if (text.Contains(text2) || text2.Contains(text))
				{
					return true;
				}
				int num = EtabsNamingConnector.lRqjfO5angh(string_35);
				int num2 = EtabsNamingConnector.lRqjfO5angh(string_36);
				if (num <= 0 || num != num2)
				{
					return false;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	private static string YgPj5ttOGMS(string string_35)
	{
		if (!string.IsNullOrWhiteSpace(string_35))
		{
			string text = string_35.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
		}
		return string_35 ?? string.Empty;
	}

	[CompilerGenerated]
	private bool PsAj5zA3Kks(BeamBatchItem beamBatchItem_1)
	{
		return beamBatchItem_1.AnalysisMode != AnalysisMode;
	}

	[CompilerGenerated]
	private bool SQcjuVHxtll(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1.EtabsName == eZ1j145PNca.EtabsName)
		{
			return beamBatchItem_1.StoryName == eZ1j145PNca.StoryName;
		}
		return false;
	}

	[CompilerGenerated]
	internal static double BuijunIYd14(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		if (double_11 > 0.0)
		{
			double num = 2.0 * (double_14 - 2.0 * double_13 + double_12) / (double_11 * double_11);
			double num2 = (double_14 - double_12 - num * double_11 * double_11) / double_11;
			return num * double_10 * double_10 + num2 * double_10 + double_12;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double zlYjusDPnuG(BeamBatchItem beamBatchItem_1, bool bool_38)
	{
		double value = (bool_38 ? beamBatchItem_1.MomentServiceLTop : beamBatchItem_1.MomentServiceSTop);
		double value2 = ((!bool_38) ? beamBatchItem_1.MomentServiceSBot : beamBatchItem_1.MomentServiceLBot);
		value = 0.0 - Math.Abs(value);
		value2 = Math.Abs(value2);
		if (!(Math.Abs(value) <= Math.Abs(value2)))
		{
			return value;
		}
		return value2;
	}

	[CompilerGenerated]
	private void gKejuHKtB4C()
	{
		PlanBeams.Clear();
	}

	[CompilerGenerated]
	private void yTTjuU7DKf9()
	{
		string selectedElevationAxis = SelectedElevationAxis;
		List<string> list = new List<string> { "(Dầm đang chọn)", "(Tất cả - X-Z)", "(Tất cả - Y-Z)" };
		if (nsEj1no8fjg != null)
		{
			try
			{
				foreach (Grid item5 in (from Grid g in new FilteredElementCollector(nsEj1no8fjg).OfClass(typeof(Grid))
					where g.Curve is Line
					orderby g.Name
					select g).ToList())
				{
					string item = "Trục " + item5.Name;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			catch
			{
			}
		}
		if (GridXNames != null && GridXNames.Count > 0)
		{
			foreach (string gridXName in GridXNames)
			{
				string item2 = "Trục " + gridXName;
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		if (GridYNames != null && GridYNames.Count > 0)
		{
			foreach (string gridYName in GridYNames)
			{
				string item3 = "Trục " + gridYName;
				if (!list.Contains(item3))
				{
					list.Add(item3);
				}
			}
		}
		if (BeamChainMappingGroups != null && BeamChainMappingGroups.Count > 0)
		{
			foreach (BeamChainMatchRow beamChainMappingGroup in BeamChainMappingGroups)
			{
				string item4 = "Khung " + beamChainMappingGroup.ChainName;
				if (!list.Contains(item4))
				{
					list.Add(item4);
				}
			}
		}
		dEKjOwF9Bpx.Clear();
		foreach (string item6 in list)
		{
			dEKjOwF9Bpx.Add(item6);
		}
		if (string.IsNullOrEmpty(selectedElevationAxis) || !dEKjOwF9Bpx.Contains(selectedElevationAxis))
		{
			SelectedElevationAxis = dEKjOwF9Bpx.FirstOrDefault((string x) => x.StartsWith("Trục")) ?? "(Dầm đang chọn)";
		}
		else
		{
			SelectedElevationAxis = selectedElevationAxis;
		}
		OnPropertyChanged("ElevationAxisList");
	}

	[CompilerGenerated]
	private bool HyUjuLWoqPZ(object object_1)
	{
		return EtabsLoadCombos.Count > 0;
	}

	[CompilerGenerated]
	private bool Q15juCS2icV(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool eTEjui77iFd(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool xbijueblXvS(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool SkwjulKKiQ7(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool RwGjuMVEovV(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool JMAju9dEBMe(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool gNyjuxiLJwI(object object_1)
	{
		return SelectedBatchItem != null;
	}

	[CompilerGenerated]
	private void qEAjumNFYdv(object object_1)
	{
		AutoRebarPopupOpen = !AutoRebarPopupOpen;
	}

	[CompilerGenerated]
	private void Mhhjujnv0Ii(object object_1)
	{
		IsRebarLayoutView = !IsRebarLayoutView;
	}

	[CompilerGenerated]
	private bool yBVjuNWic5k(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private void INGjucvbvCG(object object_1)
	{
		if (SelectedSpanForDetail != null)
		{
			FaNj8ApmCFB(SelectedSpanForDetail);
			I7Zj84f2Tdy(SelectedSpanForDetail);
			Vksj5iFqYqb(SelectedSpanForDetail);
		}
	}

	[CompilerGenerated]
	private bool DHejuT0nUTw(object object_1)
	{
		return SelectedSpanForDetail != null;
	}

	[CompilerGenerated]
	private void U2Bju3ys6Oj(object object_1)
	{
		IsManualScanRequested = true;
		RcAj5hFnyx2(BatchBeamRequestId.RefreshPlanCanvas);
	}

	[CompilerGenerated]
	private bool SZgjuZBuLZO(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private void pLqjuPBNmQS(object object_1)
	{
		w28j5wc7gaC();
	}

	[CompilerGenerated]
	private void gtgjuRd35ll(object object_1)
	{
		RcAj5hFnyx2(BatchBeamRequestId.PushDesignToRevit);
	}

	[CompilerGenerated]
	private bool t7KjuJKRecS(object object_1)
	{
		return PlanBeams.Any((PlanBeamItem b) => b.IsSelected && b.CanPush);
	}

	[CompilerGenerated]
	private void u6RjuDEvxAO(object object_1)
	{
		CkRj5r6h05Q(object_1);
	}

	[CompilerGenerated]
	private void iMPjubxrHtX(object object_1)
	{
		ShowBatchRebarPopup = false;
	}

	[CompilerGenerated]
	private bool S2HjuvFK8Om(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool sZMjuBjCklr(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private bool cEsjuGtQD2R(object object_1)
	{
		return BatchItems.Count > 0;
	}

	[CompilerGenerated]
	private void KMKjuhaMxtn(object object_1)
	{
		object obj;
		if (object_1 == null)
		{
			obj = null;
		}
		else
		{
			obj = object_1.ToString();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		obj = "nodes";
		goto IL_0017;
		IL_0017:
		UyUjOuPQAvq = (string)obj;
		OnPropertyChanged("IsMappingDetailNodesActive");
		OnPropertyChanged("IsMappingDetailSpansActive");
	}

	[CompilerGenerated]
	private void cACjuwTVRBw(object object_1)
	{
		cpBj57hsqOt(object_1 as BeamSupportNode);
	}

	[CompilerGenerated]
	private void CJrjuQcslwR(object object_1)
	{
		FZBj5On4gJJ();
	}

	[CompilerGenerated]
	private bool EFQju6cUtrf(object object_1)
	{
		return SelectedBeamChainMappingGroup != null;
	}

	[CompilerGenerated]
	private void y1NjurCfr19(object object_1)
	{
		R0Zj5gUwmad();
	}

	[CompilerGenerated]
	private bool BGcjuXDkTH9(object object_1)
	{
		return SelectedBeamChainMappingGroup != null;
	}

	[CompilerGenerated]
	private void nISju0lW1Og(object object_1)
	{
		yAmjqmySNax = true;
		if (!string.IsNullOrEmpty((!string.IsNullOrEmpty(SelectedStory) && SelectedStory != "Tất cả") ? SelectedStory : PlanStory))
		{
			cv4j7QCkL0C.Clear();
		}
		RcAj5hFnyx2(BatchBeamRequestId.ScanRevitBeamSpans);
	}

	[CompilerGenerated]
	private void GLKju2kTAxg(object object_1)
	{
		RcAj5hFnyx2(BatchBeamRequestId.PushMappedRebarToRevit);
	}

	[CompilerGenerated]
	private bool aQJjufSCPih(object object_1)
	{
		return BeamChainMappingGroups.Count > 0;
	}

	[CompilerGenerated]
	private void y1VjuIxXqLZ(object object_1)
	{
		fbRj5KibsYh(object_1);
	}

	[CompilerGenerated]
	private void PU8juydFidQ(object object_1)
	{
		IsBottomDrawerExpanded = !IsBottomDrawerExpanded;
	}

	[CompilerGenerated]
	private void nPqjuSnLPQ7(object object_1)
	{
		nIaj8fNkfjw(object_1?.ToString());
	}

	[CompilerGenerated]
	private void p5XjuWBBmYs(object object_1)
	{
		if (int.TryParse(object_1?.ToString(), out var result))
		{
			PKOj8I08dH6(result);
		}
	}

	[CompilerGenerated]
	private void QKnju8nTFWy(object object_1)
	{
		ymej8yyQxML();
	}

	[CompilerGenerated]
	private void koDju53vygB(object object_1)
	{
		YuRj8WfLmw6();
	}

	[CompilerGenerated]
	private void bY1juui9ARK(object object_1)
	{
		MSoj88X9FE3(object_1?.ToString());
	}

	[CompilerGenerated]
	private void Gcuju1hYpO8(object object_1)
	{
		string text = object_1?.ToString();
		int result;
		if (text == "1,-1")
		{
			QLxj85gQgb5(1, -1);
		}
		else if (int.TryParse(text, out result))
		{
			QLxj85gQgb5(result, 0);
		}
	}

	[CompilerGenerated]
	private void PNWju7NdMJc(object object_1)
	{
		sjdj8uWDy9w();
	}

	[CompilerGenerated]
	private void daojuOS1022(object object_1)
	{
		Lpgj87Qw79F();
	}

	[CompilerGenerated]
	private void wehjuqBX3t7(object object_1)
	{
		JxHj8OAAnOo();
	}

	[CompilerGenerated]
	private void kTkjugTNjp3(object object_1)
	{
		yyqj8gJ8j79();
	}

	[CompilerGenerated]
	private void si6jualR0d9(object object_1)
	{
		LVdj8q9E9Bj();
	}

	[CompilerGenerated]
	private void XsHjuKJfd9Q(double double_10, double double_11, bool bool_38)
	{
		if (SelectedSpanForDetail != null)
		{
			SelectedSpanForDetail.Deflection = double_10;
			SelectedSpanForDetail.DeflectionLimit = double_11;
			SelectedSpanForDetail.IsPassDeflection = bool_38;
		}
	}

	[CompilerGenerated]
	private bool Q3kjuE79MZt(BeamBatchItem beamBatchItem_1)
	{
		if (beamBatchItem_1.EtabsName == SelectedBatchItem.EtabsName)
		{
			return beamBatchItem_1.StoryName == SelectedBatchItem.StoryName;
		}
		return false;
	}

	[CompilerGenerated]
	private bool SMCju4jUFfq(BeamBatchItem beamBatchItem_1)
	{
		return oeHj5dgLJPh(beamBatchItem_1.StoryName, SelectedStory);
	}

	[CompilerGenerated]
	private bool bU2juo8vCso(BeamSpanSummaryRow beamSpanSummaryRow_1)
	{
		return oeHj5dgLJPh(beamSpanSummaryRow_1.StartItem.StoryName, SelectedStory);
	}

	[CompilerGenerated]
	internal static double puTjuAPb2xR(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		if (double_11 > 0.0)
		{
			double num = 2.0 * (double_14 - 2.0 * double_13 + double_12) / (double_11 * double_11);
			double num2 = (double_14 - double_12 - num * double_11 * double_11) / double_11;
			return num * double_10 * double_10 + num2 * double_10 + double_12;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double b4UjuFv4QQC(BeamBatchItem beamBatchItem_1, bool bool_38)
	{
		double value = ((!bool_38) ? beamBatchItem_1.MomentServiceSTop : beamBatchItem_1.MomentServiceLTop);
		double value2 = (bool_38 ? beamBatchItem_1.MomentServiceLBot : beamBatchItem_1.MomentServiceSBot);
		value = 0.0 - Math.Abs(value);
		value2 = Math.Abs(value2);
		if (!(Math.Abs(value) <= Math.Abs(value2)))
		{
			return value;
		}
		return value2;
	}

	[CompilerGenerated]
	internal static double osMjuYiKPcd(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		if (double_11 > 0.0)
		{
			double num = 2.0 * (double_14 - 2.0 * double_13 + double_12) / (double_11 * double_11);
			double num2 = (double_14 - double_12 - num * double_11 * double_11) / double_11;
			return num * double_10 * double_10 + num2 * double_10 + double_12;
		}
		return 0.0;
	}

	[CompilerGenerated]
	internal static double U18jud6HrKb(BeamBatchItem beamBatchItem_1, bool bool_38)
	{
		double value = (bool_38 ? beamBatchItem_1.MomentServiceLTop : beamBatchItem_1.MomentServiceSTop);
		double value2 = ((!bool_38) ? beamBatchItem_1.MomentServiceSBot : beamBatchItem_1.MomentServiceLBot);
		value = 0.0 - Math.Abs(value);
		value2 = Math.Abs(value2);
		if (!(Math.Abs(value) <= Math.Abs(value2)))
		{
			return value;
		}
		return value2;
	}

	[CompilerGenerated]
	private bool jh3jupCBrZ9(BeamBatchItem beamBatchItem_1)
	{
		return oeHj5dgLJPh(beamBatchItem_1.StoryName, SelectedStory);
	}

	[CompilerGenerated]
	private Element eJPjutdfx3N(ElementId elementId_0)
	{
		return nsEj1no8fjg.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private Element WUejuzeZvty(Reference reference_0)
	{
		return nsEj1no8fjg.GetElement(reference_0);
	}

	internal static bool tIkjQo6uCP3Sw7S516Gt()
	{
		return PEhxQW6uLeLvrXH8sWin == null;
	}
}
