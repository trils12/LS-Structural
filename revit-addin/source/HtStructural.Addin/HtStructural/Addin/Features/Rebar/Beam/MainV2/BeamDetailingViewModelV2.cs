using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Services.V2;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class BeamDetailingViewModelV2 : ObservableObject
{
	public class PvepsZZaFIeYnmLQ0xGP
	{
		[CompilerGenerated]
		private StirrupDistributionType Ie1ZaY3RNo5;

		[CompilerGenerated]
		private string NC9ZadaUL8E;

		internal static object xYevpvXu7XMxIy9lSAnT;

		public StirrupDistributionType Value
		{
			[CompilerGenerated]
			get
			{
				return Ie1ZaY3RNo5;
			}
			[CompilerGenerated]
			set
			{
				Ie1ZaY3RNo5 = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return NC9ZadaUL8E;
			}
			[CompilerGenerated]
			set
			{
				NC9ZadaUL8E = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool u22TaEXuOvby1iQJTsPR()
		{
			return xYevpvXu7XMxIy9lSAnT == null;
		}
	}

	public class NYbFYZZapN3hs2QrhfwJ
	{
		[CompilerGenerated]
		private bool B9TZatT6IFh;

		[CompilerGenerated]
		private string zrBZaz4dYOj;

		private static object wfypYsXugZUegWn5IxfK;

		public bool Value
		{
			[CompilerGenerated]
			get
			{
				return B9TZatT6IFh;
			}
			[CompilerGenerated]
			set
			{
				B9TZatT6IFh = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return zrBZaz4dYOj;
			}
			[CompilerGenerated]
			set
			{
				zrBZaz4dYOj = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool x98NRhXuaHiwq2H45sn2()
		{
			return wfypYsXugZUegWn5IxfK == null;
		}
	}

	private class pjY82SZKVBwHwtq5ByCu : ISelectionFilter
	{
		private readonly string clkZKnYuGPM;

		private static object qxjubgXuEbHgrvnAVfWb;

		public pjY82SZKVBwHwtq5ByCu(string string_1)
		{
			clkZKnYuGPM = string_1;
		}

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category != null)
			{
				int num = element_0.Category.Id.bqynAg4Pog4();
				if (clkZKnYuGPM == "Support")
				{
					if (num == -2001320 || num == -2001330 || num == -2000100)
					{
						return true;
					}
					return num == -2000011;
				}
				return num == -2001320;
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool G36c3uXu4K4QcrZmLU0F()
		{
			return qxjubgXuEbHgrvnAVfWb == null;
		}
	}

	public class JesDmlZKsjsL3jpK9UJI : ObservableObject
	{
		private bool llUZKHflq5h = true;

		[CompilerGenerated]
		private BeamRebarType BpcZKUsfq3O;

		[CompilerGenerated]
		private string FVnZKLEQCjI;

		private static object Rm3TnoXukmijWp6AqVC1;

		public bool IsChecked
		{
			get
			{
				return llUZKHflq5h;
			}
			set
			{
				llUZKHflq5h = value;
				OnPropertyChanged("IsChecked");
			}
		}

		public BeamRebarType Type
		{
			[CompilerGenerated]
			get
			{
				return BpcZKUsfq3O;
			}
			[CompilerGenerated]
			set
			{
				BpcZKUsfq3O = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return FVnZKLEQCjI;
			}
			[CompilerGenerated]
			set
			{
				FVnZKLEQCjI = value;
			}
		}

		internal static bool CbdhQpXuA7acG0iFophQ()
		{
			return Rm3TnoXukmijWp6AqVC1 == null;
		}
	}

	public class Bjh8bcZKC4OyWWjyHhJg
	{
		[CompilerGenerated]
		private int YZGZKiy1Rhn;

		[CompilerGenerated]
		private string OkGZKearlvB;

		[CompilerGenerated]
		private string ppAZKly5kKT;

		private static object D6ZvpyXuY0IvvoZbJRgZ;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return YZGZKiy1Rhn;
			}
			[CompilerGenerated]
			set
			{
				YZGZKiy1Rhn = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return OkGZKearlvB;
			}
			[CompilerGenerated]
			set
			{
				OkGZKearlvB = value;
			}
		}

		public string Section
		{
			[CompilerGenerated]
			get
			{
				return ppAZKly5kKT;
			}
			[CompilerGenerated]
			set
			{
				ppAZKly5kKT = value;
			}
		}

		internal static bool Cp6sx3XudtkNMycHBArW()
		{
			return D6ZvpyXuY0IvvoZbJRgZ == null;
		}
	}

	public class EQIQXkZKMPYgF6qKicej
	{
		[CompilerGenerated]
		private SecondaryBeamInfo RuAZK9co0gM;

		[CompilerGenerated]
		private string cdoZKxnMqDZ;

		[CompilerGenerated]
		private string Vd5ZKmZWr6U;

		internal static object n2OidwXutRMOy5oyQlAS;

		public SecondaryBeamInfo Reference
		{
			[CompilerGenerated]
			get
			{
				return RuAZK9co0gM;
			}
			[CompilerGenerated]
			set
			{
				RuAZK9co0gM = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return cdoZKxnMqDZ;
			}
			[CompilerGenerated]
			set
			{
				cdoZKxnMqDZ = value;
			}
		}

		public string Info
		{
			[CompilerGenerated]
			get
			{
				return Vd5ZKmZWr6U;
			}
			[CompilerGenerated]
			set
			{
				Vd5ZKmZWr6U = value;
			}
		}

		internal static bool lDmO6oXuzhPQxryPDYqv()
		{
			return n2OidwXutRMOy5oyQlAS == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass414_0
	{
		public BeamGroupModelV2 pKnZ4FSTU5x;

		internal static _003C_003Ec__DisplayClass414_0 BsHtRxXOk8XmUE4rvLjj;

		internal bool xxgZ4A3TA5w(BeamConfigExcelRow r)
		{
			return string.Equals(r.BeamMark, pKnZ4FSTU5x.Name, StringComparison.OrdinalIgnoreCase);
		}

		internal static bool X1eqspXOAKcV2MutmoE7()
		{
			return BsHtRxXOk8XmUE4rvLjj == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass414_1
	{
		public string uEdZoV9l0K4;

		public string LmbZont4fVV;

		public List<RebarSetModel> npLZosd1sPf;

		public _003C_003Ec__DisplayClass414_0 hprZoHmPf8N;

		private static _003C_003Ec__DisplayClass414_1 s0goyEXOYvDmMAnSYwnx;

		internal bool GQEZ4YNxCLG(BeamConfigExcelRow r)
		{
			if (!string.IsNullOrEmpty(r.UniqueId))
			{
				return string.Equals(r.UniqueId, uEdZoV9l0K4, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		internal bool L6tZ4dxdQXw(BeamConfigExcelRow r)
		{
			return string.Equals(r.BeamMark, LmbZont4fVV, StringComparison.OrdinalIgnoreCase);
		}

		internal void ePPZ4pqb0JC(string text, BeamRebarType type, int layer)
		{
			if (!string.IsNullOrWhiteSpace(text) && !(text == "-"))
			{
				Match match = Regex.Match(text, "(?i)(\\d+)(d\\d+)");
				if (match.Success)
				{
					int quantity = int.Parse(match.Groups[1].Value);
					string value = match.Groups[2].Value;
					RebarSetModel item = new RebarSetModel
					{
						Type = type,
						StartSupportIndex = 0,
						EndSupportIndex = hprZoHmPf8N.pKnZ4FSTU5x.Spans.Count,
						LayerIndex = layer,
						Quantity = quantity,
						Diameter = value
					};
					npLZosd1sPf.Add(item);
				}
			}
		}

		internal static bool i03dyHXOd7HnKHa2C3mp()
		{
			return s0goyEXOYvDmMAnSYwnx == null;
		}
	}

	private int m2uU9aJX7qG = -1;

	[CompilerGenerated]
	private ICommand j8wU9KN1Z3L;

	[CompilerGenerated]
	private ICommand c8KU9ExRZT7;

	[CompilerGenerated]
	private ICommand e0IU940Xo9w;

	[CompilerGenerated]
	private ICommand LLdU9oNkvhq;

	[CompilerGenerated]
	private ICommand IGeU9k7gJHA;

	[CompilerGenerated]
	private readonly List<int> O6DU9AjSmHk = new List<int> { 1, 2, 3 };

	[CompilerGenerated]
	private readonly ObservableCollection<PvepsZZaFIeYnmLQ0xGP> gk3U9FYAL27 = new ObservableCollection<PvepsZZaFIeYnmLQ0xGP>
	{
		new PvepsZZaFIeYnmLQ0xGP
		{
			Value = StirrupDistributionType.Uniform,
			DisplayName = "Rai deu"
		},
		new PvepsZZaFIeYnmLQ0xGP
		{
			Value = StirrupDistributionType.Files3Zone,
			DisplayName = "Goi - Nhip - Goi"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<int> MoLU9YOk37m = new ObservableCollection<int>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItemV2> K5VU9dIIZS1 = new BeamBulkObservableCollection<PreviewLineItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItemV2> WWxU9p2A43N = new BeamBulkObservableCollection<PreviewShapeItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItemV2> S4wU9tue9sL = new BeamBulkObservableCollection<PreviewTextItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> ouJU9zF3pcO = new ObservableCollection<string>();

	private string MDsUxVAYbSc;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItemV2> sPPUxnaPV3c = new BeamBulkObservableCollection<PreviewLineItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItemV2> QqHUxs2GGSW = new BeamBulkObservableCollection<PreviewTextItemV2>();

	private ObservableCollection<RebarLabelAnchorV2> uVfUxH9rF1k = new ObservableCollection<RebarLabelAnchorV2>();

	private List<int> d25UxUVFIMl = new List<int>();

	public List<Tuple<double, bool, int>> DsDUxL2MvUs = new List<Tuple<double, bool, int>>();

	private BeamStructuralStirrupModel RQZUxCVKHul;

	private BeamStructuralStirrupModel X0KUxi39EEB;

	private object jPTUxeK8Cxs;

	private bool EpFUxl7VsXu;

	private string lxhUxMgfRLa = string.Empty;

	private bool quLUx9YqaYN = true;

	private bool x2XUxxHyHT3 = true;

	private bool tMvUxmPTAtv = true;

	private bool HDtUxjtsWyP = true;

	private bool JljUxNKoKra = true;

	[CompilerGenerated]
	private ExternalEvent uHUUxcPSB8P;

	[CompilerGenerated]
	private BeamDetailingHandlerV2 CZjUxTOEtxx;

	[CompilerGenerated]
	private readonly ICommand zbrUx3W6X9Z;

	[CompilerGenerated]
	private readonly ICommand ELXUxZO9SYK;

	[CompilerGenerated]
	private readonly ICommand Jk9UxPFtYRc;

	[CompilerGenerated]
	private readonly ICommand aqFUxREiP9J;

	[CompilerGenerated]
	private readonly ICommand rN2UxJAGcPy;

	[CompilerGenerated]
	private readonly ICommand tQIUxDnrD1G;

	[CompilerGenerated]
	private readonly ICommand x3JUxbayZK4;

	private bool WACUxvPncZQ;

	private bool f27UxBRZYtP;

	private bool oMeUxG4remY;

	private double PIDUxhyiCqC = 450.0;

	private int x8wUxwC1HyP = 12;

	private int q6tUxQQ4FLF;

	private double YY0Ux6BZqfO = 200.0;

	private bool du0UxruSwxG = true;

	private string OUJUxX8l5R1 = "D8";

	private double aeHUx0jmUPd = 300.0;

	private RebarHookType BoxUx2fIdhO;

	[CompilerGenerated]
	private readonly List<int> bZWUxfciNfU = new List<int> { 0, 1, 2, 3, 4, 5 };

	[CompilerGenerated]
	private readonly ObservableCollection<NYbFYZZapN3hs2QrhfwJ> wgAUxITd4pV = new ObservableCollection<NYbFYZZapN3hs2QrhfwJ>
	{
		new NYbFYZZapN3hs2QrhfwJ
		{
			Value = true,
			DisplayName = "Continuous"
		},
		new NYbFYZZapN3hs2QrhfwJ
		{
			Value = false,
			DisplayName = "Stop at support"
		}
	};

	private int WK9Uxybb0md = 1;

	private int xjTUxSwCM5o = 1;

	[CompilerGenerated]
	private readonly ObservableCollection<int> sLIUxWISRIY = new ObservableCollection<int>();

	private List<Rebar> OnRUx80jCa4 = new List<Rebar>();

	private string KBAUx5GjFkv;

	private double sJPUxu67Su8 = 50.0;

	private double A02Ux1Crd9I = 4.0;

	private double eUSUx74u3OS = 50.0;

	private RebarHookType wqOUxOeg7f3;

	private RebarHookType fylUxq3UmLd;

	private Document hGhUxgniLsZ;

	private UIDocument yNEUxawihVN;

	[CompilerGenerated]
	private string fpNUxKCSWK1;

	private BeamDetailingModelV2 jM4UxEaMSmm;

	[CompilerGenerated]
	private Action e3pUx4LJUIs;

	private bool TNxUxookfTL;

	internal readonly BeamAddRebarCreatorV2 mV1UxkAVJMe;

	internal readonly BeamStirrupRebarCreatorV2 J7jUxAaJIau;

	internal readonly BeamSideBarRebarCreatorV2 ap5UxFcJeuR;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarSetModel> RScUxYcdgIZ = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarShape> T7AUxdloSdo = new ObservableCollection<RebarShape>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> IF5UxpmoowI = new ObservableCollection<RebarHookType>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> BylUxtUrbUS = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> a6JUxzYvmK6 = new ObservableCollection<RebarHookType>();

	private bool xA4UmV3InqS = true;

	private bool CwQUmnffGT3 = true;

	private bool Ac0UmsEsmxL;

	private string gwLUmHAHLcu = "TopMain";

	private BeamRebarType R9UUmUTD2t1;

	[CompilerGenerated]
	private readonly ObservableCollection<JesDmlZKsjsL3jpK9UJI> uZVUmL1hqD5 = new ObservableCollection<JesDmlZKsjsL3jpK9UJI>
	{
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.TopMain,
			DisplayName = "Thep chu tren (Top Main)",
			IsChecked = true
		},
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.BottomMain,
			DisplayName = "Thep chu duoi (Bottom Main)",
			IsChecked = true
		},
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.TopAdd,
			DisplayName = "Thep gia cuong tren (Top Add)",
			IsChecked = true
		},
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.BottomAdd,
			DisplayName = "Thep gia cuong duoi (Bottom Add)",
			IsChecked = true
		},
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.Stirrup,
			DisplayName = "Thep dai chinh (Stirrup)",
			IsChecked = true
		},
		new JesDmlZKsjsL3jpK9UJI
		{
			Type = BeamRebarType.SideBar,
			DisplayName = "Thep gia (SideBar)",
			IsChecked = true
		}
	};

	private bool BkqUmCqb0Q7 = true;

	private bool uDUUmiAP3yH = true;

	private int PEnUmeLFs1p = 5;

	private double BlZUmlncB1r = 50.0;

	private double cMPUmMKiFDU = 50.0;

	private bool QJ1Um9vffSl = true;

	private double cJ8UmxMv7eK = 45.0;

	private double LEaUmmgxwg9 = 30.0;

	private double RkSUmjSMkdX = 35.0;

	private double sVqUmN0gYK6 = 25.0;

	private double lyhUmc7VE9i = 40.0;

	private double d4SUmTXtZ3X = 40.0;

	private double SEyUm3Tvqbk = 25.0;

	private double WoaUmZipGBy = 40.0;

	private double rKCUmPT2W1E = 150.0;

	private bool UvPUmRerpKV;

	private bool vrfUmJPtyuG;

	private double N5fUmDqaInV = 200.0;

	private double mV6UmbRrlXq = 4.0;

	private double Wu0UmvYmMU9 = 6.0;

	private string blLUmBOHWdT = "X";

	private string VoUUmG0YItl = "Y";

	private string lZPUmhWELMN = "Other";

	private string iGpUmwDhUTZ = "HT_REBAR_DIRECTION";

	private bool TlfUmQms5j7;

	private string WXkUm65eA7H = "Rebar";

	private string GQ6UmrVfVcg = "{Prefix}_{Level}_{Mark}";

	private string GK3UmXmsQgK = "@HT_RebarTag";

	private string qsWUm06jSNg = "ThepChuTren";

	private string x6QUm28I1RU = "GiaCuongTrenL1";

	private string CcKUmfFHrpK = "GiaCuongTrenL2";

	private string l4VUmImJQkp = "GiaCuongTrenL3";

	private string iBvUmy4uRnH = "ThepChuDuoi";

	private string hLcUmSsV9mc = "GiaCuongDuoiL1";

	private string dSIUmWv6G0V = "GiaCuongDuoiL2";

	private string PxnUm8H4r6w = "GiaCuongDuoiL3";

	private string tGYUm5Q3pvP = "ThepGia";

	private string DIJUmuqAVZK = "DaiChinh";

	private string R0uUm1lYHJ2 = "DaiChinh_CauTao";

	private IList O5tUm7e1rJK;

	[CompilerGenerated]
	private ObservableCollection<string> AgqUmOhVj0p = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> osVUmqIIc3o = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> bJhUmgWNYUB = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<Bjh8bcZKC4OyWWjyHhJg> lQjUmahbN9e = new ObservableCollection<Bjh8bcZKC4OyWWjyHhJg>();

	[CompilerGenerated]
	private readonly ObservableCollection<EQIQXkZKMPYgF6qKicej> iByUmKsIFkE = new ObservableCollection<EQIQXkZKMPYgF6qKicej>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamGroupTreeItemV2> lbkUmEdglED = new ObservableCollection<BeamGroupTreeItemV2>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamLevelTreeItemV2> jNwUm49Lu3g = new ObservableCollection<BeamLevelTreeItemV2>();

	private BeamGroupModelV2 A1qUmoeWtJt;

	private BeamGroupTreeItemV2 It3UmkLgk9S;

	private string hFsUmA9pcc5;

	[CompilerGenerated]
	private readonly ObservableCollection<StoryMapItem> H6OUmF9heX5 = new ObservableCollection<StoryMapItem>();

	private List<string> z0QUmYuEM2f = new List<string>();

	[CompilerGenerated]
	private ICommand MRjUmd6b0DI;

	[CompilerGenerated]
	private ICommand FtoUmpRhWle;

	[CompilerGenerated]
	private ICommand QxoUmt5V2gd;

	private int P9XUmzk9MZt = 2;

	private int caZUjVf8BvP = 16;

	private int tlrUjn3kB3B = 2;

	private int XCxUjsOsSmY = 16;

	private int yRxUjHPSGdS = 2;

	private int TgXUjUKtt8s = 16;

	private int dtvUjLUvIe1 = 2;

	private int DXsUjCxua9J = 16;

	[CompilerGenerated]
	private readonly ICommand dH6UjixB7EA;

	[CompilerGenerated]
	private readonly ICommand OmMUjetRREW;

	[CompilerGenerated]
	private readonly ICommand MJmUjln9fAH;

	[CompilerGenerated]
	private readonly ICommand l6OUjMjSVwG;

	[CompilerGenerated]
	private readonly ICommand desUj9SOehT;

	[CompilerGenerated]
	private readonly ICommand H1nUjxRQYod;

	[CompilerGenerated]
	private readonly ICommand lrpUjmf5iBU;

	[CompilerGenerated]
	private readonly ICommand k1aUjjVi56v;

	[CompilerGenerated]
	private readonly ICommand MePUjNbRuyg;

	[CompilerGenerated]
	private readonly ICommand W3tUjcQoGOb;

	[CompilerGenerated]
	private readonly ICommand hGHUjTxaga5;

	[CompilerGenerated]
	private readonly ICommand BJgUj3bnDjt;

	[CompilerGenerated]
	private readonly ICommand m5kUjZPLaVi;

	private object EtRUjPZtyvZ;

	private static object mZWOqEwTrUk43mHcotJY;

	public ICommand SelectConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		B5xUenaTe7w();
	});

	public ICommand ExportExcelCommand => new BeamRelayCommand((object object_4) =>
	{
		WYdUlYXNcHL();
	});

	public ICommand ImportExcelCommand => new BeamRelayCommand((object object_4) =>
	{
		spkUldJNRE6();
	});

	public ICommand RefreshRebarsCommand => new BeamRelayCommand((object object_4) =>
	{
		zKWUlpDgC1q();
	});

	public ICommand ClearCurrentConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		raBUeHHer02();
	});

	public ICommand ClearAllConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		tPmUeUR0EPe();
	});

	public ICommand ClearRebarOnlyCommand => new BeamRelayCommand((object object_4) =>
	{
		lMYUeLuOXxO();
	});

	public ICommand DeleteCurrentConfigFileCommand => new BeamRelayCommand((object object_4) =>
	{
		JMdUei5ycsy();
	});

	public ICommand DeleteAllConfigFilesCommand => new BeamRelayCommand((object object_4) =>
	{
		UQHUeedsLu7();
	});

	public ICommand SaveToConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		Fb0Uely9OJt();
	});

	public ICommand SaveAllToConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		VcVUeMrsD2b();
	});

	public ICommand PreviousGroupCommand => new BeamRelayCommand((object object_4) =>
	{
		bh4UeTXH1fU();
	});

	public ICommand NextGroupCommand => new BeamRelayCommand((object object_4) =>
	{
		oAOUe3WNHJ4();
	});

	public ICommand SaveConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		s3DUecd77AO();
	});

	public ICommand SaveAsConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		od5UeZWaQsJ();
	});

	public ICommand SaveAllGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		B7TUePP4HNS();
	});

	public ICommand LoadConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		kHnUeRp0NSJ();
	});

	public ICommand LoadAllGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		lgBUeJUX7Aw();
	});

	public ICommand ApplyConfigToSelectedGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		GtBUeDOLlfa();
	});

	public int SelectedSupportIndex
	{
		get
		{
			return m2uU9aJX7qG;
		}
		set
		{
			m2uU9aJX7qG = value;
			OnPropertyChanged("SelectedSupportIndex");
		}
	}

	public ICommand DeleteSelectedSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return j8wU9KN1Z3L;
		}
		[CompilerGenerated]
		private set
		{
			j8wU9KN1Z3L = value;
		}
	}

	public ICommand ConvertSupportsToVirtualCommand
	{
		[CompilerGenerated]
		get
		{
			return c8KU9ExRZT7;
		}
		[CompilerGenerated]
		private set
		{
			c8KU9ExRZT7 = value;
		}
	}

	public ICommand ConvertSupportsToSecondaryCommand
	{
		[CompilerGenerated]
		get
		{
			return e0IU940Xo9w;
		}
		[CompilerGenerated]
		private set
		{
			e0IU940Xo9w = value;
		}
	}

	public ICommand ConvertSelectedSecondaryToSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return LLdU9oNkvhq;
		}
		[CompilerGenerated]
		private set
		{
			LLdU9oNkvhq = value;
		}
	}

	public ICommand DeleteSelectedSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return IGeU9k7gJHA;
		}
		[CompilerGenerated]
		private set
		{
			IGeU9k7gJHA = value;
		}
	}

	public List<int> LayerOptions
	{
		[CompilerGenerated]
		get
		{
			return O6DU9AjSmHk;
		}
	}

	public double StirrupDiameter
	{
		get
		{
			RebarSetModel rebarSetModel = jM4UxEaMSmm?.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.Stirrup);
			object obj;
			if (rebarSetModel != null)
			{
				string diameter = rebarSetModel.Diameter;
				if (diameter == null)
				{
					obj = null;
				}
				else
				{
					obj = diameter.Replace("D", "").Replace("T", "").Replace("F", "");
					if (obj != null)
					{
						goto IL_0029;
					}
				}
				obj = "8";
				goto IL_0029;
			}
			goto IL_0032;
			IL_0029:
			if (double.TryParse((string?)obj, out var result))
			{
				return result;
			}
			goto IL_0032;
			IL_0032:
			return 6.0;
		}
	}

	public ObservableCollection<PvepsZZaFIeYnmLQ0xGP> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return gk3U9FYAL27;
		}
	}

	public ObservableCollection<int> SpanNumbers
	{
		[CompilerGenerated]
		get
		{
			return MoLU9YOk37m;
		}
	}

	public ObservableCollection<PreviewLineItemV2> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return K5VU9dIIZS1;
		}
	}

	public ObservableCollection<PreviewShapeItemV2> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return WWxU9p2A43N;
		}
	}

	public ObservableCollection<PreviewTextItemV2> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return S4wU9tue9sL;
		}
	}

	public ObservableCollection<string> SectionViews
	{
		[CompilerGenerated]
		get
		{
			return ouJU9zF3pcO;
		}
	}

	public string SelectedSectionView
	{
		get
		{
			return MDsUxVAYbSc;
		}
		set
		{
			if (MDsUxVAYbSc == value)
			{
				return;
			}
			MDsUxVAYbSc = value;
			OnPropertyChanged("SelectedSectionView");
			if (value != null && value.StartsWith("Span"))
			{
				int.TryParse(value.Replace("Span", "").Trim(), out var result);
				int vvQZKcwFwS8 = result - 1;
				if (vvQZKcwFwS8 >= 0 && jM4UxEaMSmm != null && jM4UxEaMSmm.StructuralStirrupList != null)
				{
					BeamStructuralStirrupModel beamStructuralStirrupModel = jM4UxEaMSmm.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel x) => x.SpanIndex == vvQZKcwFwS8);
					if (beamStructuralStirrupModel != null && beamStructuralStirrupModel != jPTUxeK8Cxs)
					{
						SelectedStructuralStirrup = beamStructuralStirrupModel;
						return;
					}
				}
			}
			FbRUlitQF4q();
		}
	}

	public ICommand PrevSectionCommand => new BeamRelayCommand((object object_4) =>
	{
		DXrUev9mcSQ();
	});

	public ICommand NextSectionCommand => new BeamRelayCommand((object object_4) =>
	{
		IE5UeBcxsAt();
	});

	public ObservableCollection<PreviewLineItemV2> CurrentSectionLines
	{
		[CompilerGenerated]
		get
		{
			return sPPUxnaPV3c;
		}
	}

	public ObservableCollection<PreviewTextItemV2> CurrentSectionTexts
	{
		[CompilerGenerated]
		get
		{
			return QqHUxs2GGSW;
		}
	}

	public BeamStructuralStirrupModel SelectedVerticalStirrup
	{
		get
		{
			return (BeamStructuralStirrupModel)(RQZUxCVKHul ?? jPTUxeK8Cxs);
		}
		set
		{
			RQZUxCVKHul = value;
			OnPropertyChanged("SelectedVerticalStirrup");
			if (value != null && value != jPTUxeK8Cxs)
			{
				SelectedStructuralStirrup = value;
			}
		}
	}

	public BeamStructuralStirrupModel SelectedHorizontalStirrup
	{
		get
		{
			return (BeamStructuralStirrupModel)(X0KUxi39EEB ?? jPTUxeK8Cxs);
		}
		set
		{
			X0KUxi39EEB = value;
			OnPropertyChanged("SelectedHorizontalStirrup");
			if (value != null && value != jPTUxeK8Cxs)
			{
				SelectedStructuralStirrup = value;
			}
		}
	}

	public BeamStructuralStirrupModel SelectedStructuralStirrup
	{
		get
		{
			return (BeamStructuralStirrupModel)jPTUxeK8Cxs;
		}
		set
		{
			if (jPTUxeK8Cxs != null)
			{
				((ObservableObject)jPTUxeK8Cxs).PropertyChanged -= tJ7UeGXKf4L;
			}
			jPTUxeK8Cxs = value;
			RQZUxCVKHul = value;
			X0KUxi39EEB = value;
			OnPropertyChanged("SelectedStructuralStirrup");
			OnPropertyChanged("SelectedVerticalStirrup");
			OnPropertyChanged("SelectedHorizontalStirrup");
			if (value == null)
			{
				return;
			}
			if (jM4UxEaMSmm?.RebarSets != null)
			{
				RebarSetModel rebarSetModel = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
				RebarSetModel rebarSetModel2 = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == value.SpanIndex) ?? rebarSetModel;
				if (rebarSetModel2 != null)
				{
					value.Diameter = rebarSetModel2.Diameter;
					if (value.SelectedHook == null)
					{
						value.SelectedHook = rebarSetModel2.SelectedHook;
					}
				}
			}
			if (value.SelectedHook == null)
			{
				BeamStructuralStirrupModel beamStructuralStirrupModel = jM4UxEaMSmm?.StructuralStirrupList?.FirstOrDefault((BeamStructuralStirrupModel s) => s != value && s.SelectedHook != null);
				if (beamStructuralStirrupModel != null)
				{
					value.SelectedHook = beamStructuralStirrupModel.SelectedHook;
				}
				else if (!string.IsNullOrEmpty(value.SelectedHookName))
				{
					value.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == value.SelectedHookName);
				}
				if (value.SelectedHook == null)
				{
					value.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				}
			}
			if (value.HSelectedHook == null)
			{
				BeamStructuralStirrupModel beamStructuralStirrupModel2 = jM4UxEaMSmm?.StructuralStirrupList?.FirstOrDefault((BeamStructuralStirrupModel s) => s != value && s.HSelectedHook != null);
				if (beamStructuralStirrupModel2 == null)
				{
					if (!string.IsNullOrEmpty(value.HSelectedHookName))
					{
						value.HSelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == value.HSelectedHookName);
					}
				}
				else
				{
					value.HSelectedHook = beamStructuralStirrupModel2.HSelectedHook;
				}
				if (value.HSelectedHook == null)
				{
					value.HSelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				}
			}
			if (string.IsNullOrEmpty(value.HDiameter))
			{
				value.HDiameter = value.Diameter ?? "D8";
			}
			if (!(value.HSpacing > 0.0))
			{
				value.HSpacing = 300.0;
			}
			value.PropertyChanged += tJ7UeGXKf4L;
			string text = $"Span {value.SpanIndex + 1}";
			if (!SectionViews.Contains(text) || !(SelectedSectionView != text))
			{
				FbRUlitQF4q();
			}
			else
			{
				SelectedSectionView = text;
			}
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList => jM4UxEaMSmm.StructuralStirrupList;

	public bool IsStructuralStirrupTabSelected => CurrentMode == "StructuralStirrup";

	public ICommand ClearStructuralStirrupPairsCommand => new BeamRelayCommand((object object_4) =>
	{
		kpuUewxHlQG(object_4);
	});

	public ICommand CopyStructuralStirrupToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		EYvUe2uKCBb(object_4);
	});

	public ICommand SyncStructuralStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		EbwUerqHoHG(object_4);
	});

	public ICommand ClearVerticalStirrupsCommand => new BeamRelayCommand((object object_4) =>
	{
		UluUeQvmrIJ(object_4);
	});

	public ICommand ClearHorizontalStirrupsCommand => new BeamRelayCommand((object object_4) =>
	{
		r6qUe6vQvJH(object_4);
	});

	public ICommand SyncVerticalStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		isXUeXdteuy(object_4);
	});

	public ICommand SyncHorizontalStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		HnHUe0S65mJ(object_4);
	});

	public ICommand CopyVerticalStirrupsToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		maTUefEgGyO(object_4);
	});

	public ICommand CopyHorizontalStirrupsToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		hURUeIdZkO5(object_4);
	});

	public string SearchText
	{
		get
		{
			return lxhUxMgfRLa;
		}
		set
		{
			lxhUxMgfRLa = value;
			OnPropertyChanged("SearchText");
			PopulateBeamListItems();
		}
	}

	public bool IsGroupByLevel
	{
		get
		{
			return quLUx9YqaYN;
		}
		set
		{
			quLUx9YqaYN = value;
			OnPropertyChanged("IsGroupByLevel");
			PopulateBeamListItems();
		}
	}

	public bool Filter1Span2Col
	{
		get
		{
			return x2XUxxHyHT3;
		}
		set
		{
			x2XUxxHyHT3 = value;
			OnPropertyChanged("Filter1Span2Col");
			PopulateBeamListItems();
		}
	}

	public bool Filter1Span2Beam
	{
		get
		{
			return tMvUxmPTAtv;
		}
		set
		{
			tMvUxmPTAtv = value;
			OnPropertyChanged("Filter1Span2Beam");
			PopulateBeamListItems();
		}
	}

	public bool FilterMultiBeamOnly
	{
		get
		{
			return HDtUxjtsWyP;
		}
		set
		{
			HDtUxjtsWyP = value;
			OnPropertyChanged("FilterMultiBeamOnly");
			PopulateBeamListItems();
		}
	}

	public bool FilterMultiMixed
	{
		get
		{
			return JljUxNKoKra;
		}
		set
		{
			JljUxNKoKra = value;
			OnPropertyChanged("FilterMultiMixed");
			PopulateBeamListItems();
		}
	}

	public ExternalEvent ExEvent
	{
		[CompilerGenerated]
		get
		{
			return uHUUxcPSB8P;
		}
		[CompilerGenerated]
		set
		{
			uHUUxcPSB8P = value;
		}
	}

	public BeamDetailingHandlerV2 Handler
	{
		[CompilerGenerated]
		get
		{
			return CZjUxTOEtxx;
		}
		[CompilerGenerated]
		set
		{
			CZjUxTOEtxx = value;
		}
	}

	public ICommand RemoveSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return zbrUx3W6X9Z;
		}
	}

	public ICommand RemoveSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return ELXUxZO9SYK;
		}
	}

	public ICommand ConvertAllBeamSupportsToSecondaryCommand
	{
		[CompilerGenerated]
		get
		{
			return Jk9UxPFtYRc;
		}
	}

	public ICommand ConvertAllSecondaryBeamsToSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return aqFUxREiP9J;
		}
	}

	public ICommand PromoteSecondaryToSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return rN2UxJAGcPy;
		}
	}

	public ICommand PickSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return tQIUxDnrD1G;
		}
	}

	public ICommand PickSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return x3JUxbayZK4;
		}
	}

	public bool IsStirrupTabSelected
	{
		get
		{
			return WACUxvPncZQ;
		}
		set
		{
			if (WACUxvPncZQ != value)
			{
				WACUxvPncZQ = value;
				OnPropertyChanged("IsStirrupTabSelected");
				if (value && CurrentMode != "Stirrup")
				{
					qVoUe4RLbgb("Stirrup");
				}
			}
		}
	}

	public bool IsAddRebarTabSelected
	{
		get
		{
			return f27UxBRZYtP;
		}
		set
		{
			f27UxBRZYtP = value;
			OnPropertyChanged("IsAddRebarTabSelected");
		}
	}

	public bool IsSideBarTabSelected
	{
		get
		{
			return oMeUxG4remY;
		}
		set
		{
			if (oMeUxG4remY != value)
			{
				oMeUxG4remY = value;
				OnPropertyChanged("IsSideBarTabSelected");
				if (value && CurrentMode != "Side")
				{
					qVoUe4RLbgb("Side");
				}
			}
		}
	}

	public double SideBarMinHeight
	{
		get
		{
			return PIDUxhyiCqC;
		}
		set
		{
			PIDUxhyiCqC = value;
			OnPropertyChanged("SideBarMinHeight");
			mXKUeYXjc3O();
			UpdateCanvas();
		}
	}

	public int SideBarDiameter
	{
		get
		{
			return x8wUxwC1HyP;
		}
		set
		{
			x8wUxwC1HyP = value;
			OnPropertyChanged("SideBarDiameter");
			mXKUeYXjc3O();
			UpdateCanvas();
		}
	}

	public int SideBarLayers
	{
		get
		{
			return q6tUxQQ4FLF;
		}
		set
		{
			q6tUxQQ4FLF = value;
			OnPropertyChanged("SideBarLayers");
			mXKUeYXjc3O();
			UpdateCanvas();
		}
	}

	public double SideBarAnchor
	{
		get
		{
			return YY0Ux6BZqfO;
		}
		set
		{
			YY0Ux6BZqfO = value;
			OnPropertyChanged("SideBarAnchor");
			mXKUeYXjc3O();
			UpdateCanvas();
		}
	}

	public bool SideBarContinuous
	{
		get
		{
			return du0UxruSwxG;
		}
		set
		{
			du0UxruSwxG = value;
			OnPropertyChanged("SideBarContinuous");
			mXKUeYXjc3O();
			UpdateCanvas();
		}
	}

	public string SideBarTieDiameter
	{
		get
		{
			return OUJUxX8l5R1;
		}
		set
		{
			OUJUxX8l5R1 = value;
			OnPropertyChanged("SideBarTieDiameter");
			UpdateCanvas();
		}
	}

	public double SideBarTieSpacing
	{
		get
		{
			return aeHUx0jmUPd;
		}
		set
		{
			aeHUx0jmUPd = value;
			OnPropertyChanged("SideBarTieSpacing");
			UpdateCanvas();
		}
	}

	public RebarHookType SideBarTieSelectedHook
	{
		get
		{
			return BoxUx2fIdhO ?? StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault();
		}
		set
		{
			BoxUx2fIdhO = value;
			OnPropertyChanged("SideBarTieSelectedHook");
		}
	}

	public List<int> SideBarLayerOptions
	{
		[CompilerGenerated]
		get
		{
			return bZWUxfciNfU;
		}
	}

	public ObservableCollection<NYbFYZZapN3hs2QrhfwJ> SideBarLayoutTypes
	{
		[CompilerGenerated]
		get
		{
			return wgAUxITd4pV;
		}
	}

	public int SideBarStartSpan
	{
		get
		{
			return WK9Uxybb0md;
		}
		set
		{
			WK9Uxybb0md = value;
			OnPropertyChanged("SideBarStartSpan");
		}
	}

	public int SideBarEndSpan
	{
		get
		{
			return xjTUxSwCM5o;
		}
		set
		{
			xjTUxSwCM5o = value;
			OnPropertyChanged("SideBarEndSpan");
		}
	}

	public ObservableCollection<int> SideBarSpanOptions
	{
		[CompilerGenerated]
		get
		{
			return sLIUxWISRIY;
		}
	}

	public ICommand ApplySideBarToAllCommand => new BeamRelayCommand((object object_4) =>
	{
		dCKUeF9ylDB();
	});

	public double StirrupOffset
	{
		get
		{
			return sJPUxu67Su8;
		}
		set
		{
			sJPUxu67Su8 = value;
			OnPropertyChanged("StirrupOffset");
			UpdateCanvas();
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return A02Ux1Crd9I;
		}
		set
		{
			A02Ux1Crd9I = value;
			OnPropertyChanged("SupportZoneDivisor");
			UpdateCanvas();
		}
	}

	public double SupportRounding
	{
		get
		{
			return eUSUx74u3OS;
		}
		set
		{
			eUSUx74u3OS = value;
			OnPropertyChanged("SupportRounding");
			UpdateCanvas();
		}
	}

	public RebarHookType SelectedClosedStirrupHook
	{
		get
		{
			return wqOUxOeg7f3;
		}
		set
		{
			wqOUxOeg7f3 = value;
			OnPropertyChanged("SelectedClosedStirrupHook");
		}
	}

	public RebarHookType SelectedOpenStirrupHook
	{
		get
		{
			return fylUxq3UmLd;
		}
		set
		{
			fylUxq3UmLd = value;
			OnPropertyChanged("SelectedOpenStirrupHook");
		}
	}

	public string PendingAction
	{
		[CompilerGenerated]
		get
		{
			return fpNUxKCSWK1;
		}
		[CompilerGenerated]
		set
		{
			fpNUxKCSWK1 = value;
		}
	}

	public UIDocument UIDoc => yNEUxawihVN;

	public Document Doc => hGhUxgniLsZ;

	public Action FitViewRequested
	{
		[CompilerGenerated]
		get
		{
			return e3pUx4LJUIs;
		}
		[CompilerGenerated]
		set
		{
			e3pUx4LJUIs = value;
		}
	}

	public BeamDetailingModelV2 Model => jM4UxEaMSmm;

	public ObservableCollection<RebarSetModel> RebarList
	{
		[CompilerGenerated]
		get
		{
			return RScUxYcdgIZ;
		}
	}

	public ObservableCollection<RebarShape> AllRebarShapes
	{
		[CompilerGenerated]
		get
		{
			return T7AUxdloSdo;
		}
	}

	public ObservableCollection<RebarHookType> AllHookTypes
	{
		[CompilerGenerated]
		get
		{
			return IF5UxpmoowI;
		}
	}

	public ObservableCollection<string> RebarParameterList
	{
		[CompilerGenerated]
		get
		{
			return BylUxtUrbUS;
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return a6JUxzYvmK6;
		}
	}

	public bool IsBeamListExpanded
	{
		get
		{
			return xA4UmV3InqS;
		}
		set
		{
			xA4UmV3InqS = value;
			OnPropertyChanged("IsBeamListExpanded");
		}
	}

	public bool IsTopTabSelected
	{
		get
		{
			return CwQUmnffGT3;
		}
		set
		{
			if (CwQUmnffGT3 != value)
			{
				CwQUmnffGT3 = value;
				OnPropertyChanged("IsTopTabSelected");
				if (value && !CurrentMode.Contains("Top"))
				{
					qVoUe4RLbgb("TopMain");
				}
			}
		}
	}

	public bool IsBottomTabSelected
	{
		get
		{
			return Ac0UmsEsmxL;
		}
		set
		{
			if (Ac0UmsEsmxL != value)
			{
				Ac0UmsEsmxL = value;
				OnPropertyChanged("IsBottomTabSelected");
				if (value && !CurrentMode.Contains("Bottom"))
				{
					qVoUe4RLbgb("BottomMain");
				}
			}
		}
	}

	public string CurrentMode
	{
		get
		{
			return gwLUmHAHLcu;
		}
		set
		{
			gwLUmHAHLcu = value;
			OnPropertyChanged("CurrentMode");
		}
	}

	public ObservableCollection<JesDmlZKsjsL3jpK9UJI> RebarTypeCheckList
	{
		[CompilerGenerated]
		get
		{
			return uZVUmL1hqD5;
		}
	}

	public bool CreateStructuralStirrup
	{
		get
		{
			return BkqUmCqb0Q7;
		}
		set
		{
			BkqUmCqb0Q7 = value;
			OnPropertyChanged("CreateStructuralStirrup");
		}
	}

	public bool EnableHangerStirrups
	{
		get
		{
			return uDUUmiAP3yH;
		}
		set
		{
			uDUUmiAP3yH = value;
			OnPropertyChanged("EnableHangerStirrups");
		}
	}

	public int HangerStirrupCount
	{
		get
		{
			return PEnUmeLFs1p;
		}
		set
		{
			PEnUmeLFs1p = value;
			OnPropertyChanged("HangerStirrupCount");
		}
	}

	public double HangerStirrupSpacing
	{
		get
		{
			return BlZUmlncB1r;
		}
		set
		{
			BlZUmlncB1r = value;
			OnPropertyChanged("HangerStirrupSpacing");
		}
	}

	public double HangerStirrupOffset
	{
		get
		{
			return cMPUmMKiFDU;
		}
		set
		{
			cMPUmMKiFDU = value;
			OnPropertyChanged("HangerStirrupOffset");
		}
	}

	public bool EnableDiagonalBars
	{
		get
		{
			return QJ1Um9vffSl;
		}
		set
		{
			QJ1Um9vffSl = value;
			OnPropertyChanged("EnableDiagonalBars");
		}
	}

	public double DiagonalBarAngle
	{
		get
		{
			return cJ8UmxMv7eK;
		}
		set
		{
			cJ8UmxMv7eK = value;
			OnPropertyChanged("DiagonalBarAngle");
		}
	}

	public double DiagonalBarBottomMultiplier
	{
		get
		{
			return LEaUmmgxwg9;
		}
		set
		{
			LEaUmmgxwg9 = value;
			OnPropertyChanged("DiagonalBarBottomMultiplier");
		}
	}

	public double DiagonalBarTopMultiplier
	{
		get
		{
			return RkSUmjSMkdX;
		}
		set
		{
			RkSUmjSMkdX = value;
			OnPropertyChanged("DiagonalBarTopMultiplier");
		}
	}

	public double ConcreteCover
	{
		get
		{
			return sVqUmN0gYK6;
		}
		set
		{
			sVqUmN0gYK6 = value;
			OnPropertyChanged("ConcreteCover");
			UpdateCanvas();
		}
	}

	public double TopAddEdgeOffset
	{
		get
		{
			return lyhUmc7VE9i;
		}
		set
		{
			lyhUmc7VE9i = value;
			OnPropertyChanged("TopAddEdgeOffset");
			UpdateCanvas();
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return d4SUmTXtZ3X;
		}
		set
		{
			d4SUmTXtZ3X = value;
			OnPropertyChanged("TopAnchorMultiplier");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return SEyUm3Tvqbk;
		}
		set
		{
			SEyUm3Tvqbk = value;
			OnPropertyChanged("BottomAnchorMultiplier");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
		}
	}

	public double LayerSpacing
	{
		get
		{
			return WoaUmZipGBy;
		}
		set
		{
			WoaUmZipGBy = value;
			OnPropertyChanged("LayerSpacing");
			UpdateCanvas();
		}
	}

	public double MinBendLength
	{
		get
		{
			return rKCUmPT2W1E;
		}
		set
		{
			rKCUmPT2W1E = value;
			OnPropertyChanged("MinBendLength");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return UvPUmRerpKV;
		}
		set
		{
			UvPUmRerpKV = value;
			OnPropertyChanged("AnchorAtBeamHeight");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
			FbRUlitQF4q();
		}
	}

	public bool ForceBottomBendHook
	{
		get
		{
			return vrfUmJPtyuG;
		}
		set
		{
			if (vrfUmJPtyuG == value)
			{
				return;
			}
			vrfUmJPtyuG = value;
			OnPropertyChanged("ForceBottomBendHook");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
			FbRUlitQF4q();
		}
	}

	public double BottomBendLength
	{
		get
		{
			return N5fUmDqaInV;
		}
		set
		{
			if (!(Math.Abs(N5fUmDqaInV - value) >= 0.001))
			{
				return;
			}
			N5fUmDqaInV = value;
			OnPropertyChanged("BottomBendLength");
			if (TNxUxookfTL || jM4UxEaMSmm?.RebarSets == null)
			{
				return;
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
			aFnUl34aE3a();
			FbRUlitQF4q();
		}
	}

	public double SupportReinforcementDivisor
	{
		get
		{
			return mV6UmbRrlXq;
		}
		set
		{
			mV6UmbRrlXq = value;
			OnPropertyChanged("SupportReinforcementDivisor");
			cbgUMP2jFuU();
			UpdateCanvas();
		}
	}

	public double MidspanReinforcementDivisor
	{
		get
		{
			return Wu0UmvYmMU9;
		}
		set
		{
			Wu0UmvYmMU9 = value;
			OnPropertyChanged("MidspanReinforcementDivisor");
			n70UMRAHWk9();
			UpdateCanvas();
		}
	}

	public string DirectionXText
	{
		get
		{
			return blLUmBOHWdT;
		}
		set
		{
			blLUmBOHWdT = value;
			OnPropertyChanged("DirectionXText");
		}
	}

	public string DirectionYText
	{
		get
		{
			return VoUUmG0YItl;
		}
		set
		{
			VoUUmG0YItl = value;
			OnPropertyChanged("DirectionYText");
		}
	}

	public string DirectionOtherText
	{
		get
		{
			return lZPUmhWELMN;
		}
		set
		{
			lZPUmhWELMN = value;
			OnPropertyChanged("DirectionOtherText");
		}
	}

	public string SelectedDirectionParameter
	{
		get
		{
			return iGpUmwDhUTZ;
		}
		set
		{
			iGpUmwDhUTZ = value;
			OnPropertyChanged("SelectedDirectionParameter");
		}
	}

	public bool GroupRebar
	{
		get
		{
			return TlfUmQms5j7;
		}
		set
		{
			TlfUmQms5j7 = value;
			OnPropertyChanged("GroupRebar");
		}
	}

	public string GroupRebarPrefix
	{
		get
		{
			return WXkUm65eA7H;
		}
		set
		{
			WXkUm65eA7H = value;
			OnPropertyChanged("GroupRebarPrefix");
			OnPropertyChanged("GroupRebarPreview");
		}
	}

	public string GroupRebarPattern
	{
		get
		{
			return GQ6UmrVfVcg;
		}
		set
		{
			GQ6UmrVfVcg = value;
			OnPropertyChanged("GroupRebarPattern");
			OnPropertyChanged("GroupRebarPreview");
		}
	}

	public string GroupRebarPreview
	{
		get
		{
			string newValue = ((!string.IsNullOrWhiteSpace(WXkUm65eA7H)) ? WXkUm65eA7H.Trim() : "Rebar");
			return ((!string.IsNullOrWhiteSpace(GQ6UmrVfVcg)) ? GQ6UmrVfVcg.Trim() : "{Prefix}_{Level}_{Mark}").Replace("{Prefix}", newValue).Replace("{Level}", "Tang 2").Replace("{Mark}", "D1");
		}
	}

	public string TagParamName
	{
		get
		{
			return GK3UmXmsQgK;
		}
		set
		{
			GK3UmXmsQgK = value;
			OnPropertyChanged("TagParamName");
		}
	}

	public string TagTopMain
	{
		get
		{
			return qsWUm06jSNg;
		}
		set
		{
			qsWUm06jSNg = value;
			OnPropertyChanged("TagTopMain");
		}
	}

	public string TagTopAddL1
	{
		get
		{
			return x6QUm28I1RU;
		}
		set
		{
			x6QUm28I1RU = value;
			OnPropertyChanged("TagTopAddL1");
		}
	}

	public string TagTopAddL2
	{
		get
		{
			return CcKUmfFHrpK;
		}
		set
		{
			CcKUmfFHrpK = value;
			OnPropertyChanged("TagTopAddL2");
		}
	}

	public string TagTopAddL3
	{
		get
		{
			return l4VUmImJQkp;
		}
		set
		{
			l4VUmImJQkp = value;
			OnPropertyChanged("TagTopAddL3");
		}
	}

	public string TagBottomMain
	{
		get
		{
			return iBvUmy4uRnH;
		}
		set
		{
			iBvUmy4uRnH = value;
			OnPropertyChanged("TagBottomMain");
		}
	}

	public string TagBottomAddL1
	{
		get
		{
			return hLcUmSsV9mc;
		}
		set
		{
			hLcUmSsV9mc = value;
			OnPropertyChanged("TagBottomAddL1");
		}
	}

	public string TagBottomAddL2
	{
		get
		{
			return dSIUmWv6G0V;
		}
		set
		{
			dSIUmWv6G0V = value;
			OnPropertyChanged("TagBottomAddL2");
		}
	}

	public string TagBottomAddL3
	{
		get
		{
			return PxnUm8H4r6w;
		}
		set
		{
			PxnUm8H4r6w = value;
			OnPropertyChanged("TagBottomAddL3");
		}
	}

	public string TagSideBar
	{
		get
		{
			return tGYUm5Q3pvP;
		}
		set
		{
			tGYUm5Q3pvP = value;
			OnPropertyChanged("TagSideBar");
		}
	}

	public string TagStirrup
	{
		get
		{
			return DIJUmuqAVZK;
		}
		set
		{
			DIJUmuqAVZK = value;
			OnPropertyChanged("TagStirrup");
		}
	}

	public string TagStructuralStirrup
	{
		get
		{
			return R0uUm1lYHJ2;
		}
		set
		{
			R0uUm1lYHJ2 = value;
			OnPropertyChanged("TagStructuralStirrup");
		}
	}

	public IList SelectedRebarSets
	{
		get
		{
			return O5tUm7e1rJK;
		}
		set
		{
			O5tUm7e1rJK = value;
			OnPropertyChanged("SelectedRebarSets");
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return AgqUmOhVj0p;
		}
		[CompilerGenerated]
		set
		{
			AgqUmOhVj0p = value;
		}
	}

	public ObservableCollection<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return osVUmqIIc3o;
		}
	}

	public ObservableCollection<string> SpanLabels
	{
		[CompilerGenerated]
		get
		{
			return bJhUmgWNYUB;
		}
	}

	public ObservableCollection<Bjh8bcZKC4OyWWjyHhJg> SupportDisplayList
	{
		[CompilerGenerated]
		get
		{
			return lQjUmahbN9e;
		}
	}

	public ObservableCollection<EQIQXkZKMPYgF6qKicej> SecondaryBeamList
	{
		[CompilerGenerated]
		get
		{
			return iByUmKsIFkE;
		}
	}

	public ObservableCollection<BeamGroupTreeItemV2> BeamListItems
	{
		[CompilerGenerated]
		get
		{
			return lbkUmEdglED;
		}
	}

	public ObservableCollection<BeamLevelTreeItemV2> BeamLevelItems
	{
		[CompilerGenerated]
		get
		{
			return jNwUm49Lu3g;
		}
	}

	public BeamGroupModelV2 SelectedGroup
	{
		get
		{
			return A1qUmoeWtJt;
		}
		set
		{
			if (value == A1qUmoeWtJt)
			{
				return;
			}
			BeamGroupModelV2 a1qUmoeWtJt = A1qUmoeWtJt;
			A1qUmoeWtJt = value;
			OnPropertyChanged("SelectedGroup");
			if (value == null)
			{
				return;
			}
			bool tNxUxookfTL = TNxUxookfTL;
			TNxUxookfTL = true;
			try
			{
				qB3UMlsyVCS(value, a1qUmoeWtJt);
			}
			finally
			{
				TNxUxookfTL = tNxUxookfTL;
			}
		}
	}

	public BeamGroupTreeItemV2 SelectedBeamListItem
	{
		get
		{
			return It3UmkLgk9S;
		}
		set
		{
			It3UmkLgk9S = value;
			OnPropertyChanged("SelectedBeamListItem");
			if (value != null && value.ItemType == BeamListItemType.Group)
			{
				BeamGroupModelV2 beamGroupModelV2 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 g) => g.Index == value.GroupIndex);
				if (beamGroupModelV2 != null && beamGroupModelV2 != A1qUmoeWtJt)
				{
					SelectedGroup = beamGroupModelV2;
				}
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return hFsUmA9pcc5 ?? "";
		}
		set
		{
			hFsUmA9pcc5 = value;
			SaveCurrentSettings();
			OnPropertyChanged("ConfigFolderPath");
			OnPropertyChanged("ConfigFolderDisplay");
		}
	}

	public string ConfigFolderDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(ConfigFolderPath))
			{
				return Path.GetFileName(ConfigFolderPath);
			}
			return "Chua chon thu muc";
		}
	}

	public ObservableCollection<StoryMapItem> StoryMappings
	{
		[CompilerGenerated]
		get
		{
			return H6OUmF9heX5;
		}
	}

	public List<string> RevitLevelNames
	{
		get
		{
			return z0QUmYuEM2f;
		}
		set
		{
			z0QUmYuEM2f = value;
			OnPropertyChanged("RevitLevelNames");
		}
	}

	public ICommand OpenStoryMappingCommand
	{
		[CompilerGenerated]
		get
		{
			return MRjUmd6b0DI;
		}
		[CompilerGenerated]
		set
		{
			MRjUmd6b0DI = value;
		}
	}

	public ICommand SelectFolderForStoryCommand
	{
		[CompilerGenerated]
		get
		{
			return FtoUmpRhWle;
		}
		[CompilerGenerated]
		set
		{
			FtoUmpRhWle = value;
		}
	}

	public ICommand RefreshLevelsFromRevitCommand
	{
		[CompilerGenerated]
		get
		{
			return QxoUmt5V2gd;
		}
		[CompilerGenerated]
		set
		{
			QxoUmt5V2gd = value;
		}
	}

	public int TopMainQuantity
	{
		get
		{
			return P9XUmzk9MZt;
		}
		set
		{
			P9XUmzk9MZt = value;
			OnPropertyChanged("TopMainQuantity");
			if (!TNxUxookfTL)
			{
				lJ8UeoWWnqg();
				aFnUl34aE3a();
			}
		}
	}

	public int TopMainDiameter
	{
		get
		{
			return caZUjVf8BvP;
		}
		set
		{
			caZUjVf8BvP = value;
			OnPropertyChanged("TopMainDiameter");
			if (!TNxUxookfTL)
			{
				lJ8UeoWWnqg();
				aFnUl34aE3a();
			}
		}
	}

	public int BottomMainQuantity
	{
		get
		{
			return tlrUjn3kB3B;
		}
		set
		{
			tlrUjn3kB3B = value;
			OnPropertyChanged("BottomMainQuantity");
			if (!TNxUxookfTL)
			{
				lJ8UeoWWnqg();
				aFnUl34aE3a();
			}
		}
	}

	public int BottomMainDiameter
	{
		get
		{
			return XCxUjsOsSmY;
		}
		set
		{
			XCxUjsOsSmY = value;
			OnPropertyChanged("BottomMainDiameter");
			if (!TNxUxookfTL)
			{
				lJ8UeoWWnqg();
				aFnUl34aE3a();
			}
		}
	}

	public int TopAddQuantity
	{
		get
		{
			return yRxUjHPSGdS;
		}
		set
		{
			yRxUjHPSGdS = value;
			OnPropertyChanged("TopAddQuantity");
		}
	}

	public int TopAddDiameter
	{
		get
		{
			return TgXUjUKtt8s;
		}
		set
		{
			TgXUjUKtt8s = value;
			OnPropertyChanged("TopAddDiameter");
		}
	}

	public int BottomAddQuantity
	{
		get
		{
			return dtvUjLUvIe1;
		}
		set
		{
			dtvUjLUvIe1 = value;
			OnPropertyChanged("BottomAddQuantity");
		}
	}

	public int BottomAddDiameter
	{
		get
		{
			return DXsUjCxua9J;
		}
		set
		{
			DXsUjCxua9J = value;
			OnPropertyChanged("BottomAddDiameter");
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return dH6UjixB7EA;
		}
	}

	public ICommand AddRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return OmMUjetRREW;
		}
	}

	public ICommand AddRebarLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return MJmUjln9fAH;
		}
	}

	public ICommand RemoveRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return l6OUjMjSVwG;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return desUj9SOehT;
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return H1nUjxRQYod;
		}
	}

	public ICommand SettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return lrpUjmf5iBU;
		}
	}

	public ICommand ApplyBottomHookToAllBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return k1aUjjVi56v;
		}
	}

	public ICommand ApplySideBarCommand
	{
		[CompilerGenerated]
		get
		{
			return MePUjNbRuyg;
		}
	}

	public ICommand ClearSideBarCommand
	{
		[CompilerGenerated]
		get
		{
			return W3tUjcQoGOb;
		}
	}

	public ICommand ShowRebarTypeListCommand
	{
		[CompilerGenerated]
		get
		{
			return hGHUjTxaga5;
		}
	}

	public ICommand QuickRebarLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return BJgUj3bnDjt;
		}
	}

	public ICommand SplitCollinearGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return m5kUjZPLaVi;
		}
	}

	public RebarSetModel CurrentRebarSet
	{
		get
		{
			return (RebarSetModel)EtRUjPZtyvZ;
		}
		set
		{
			if (value == null && RebarList != null && RebarList.Count > 0)
			{
				return;
			}
			if (EtRUjPZtyvZ != null)
			{
				((RebarSetModel)EtRUjPZtyvZ).IsSelected = false;
				((ObservableObject)EtRUjPZtyvZ).PropertyChanged -= sVJUMJHbV7U;
			}
			EtRUjPZtyvZ = value;
			if (EtRUjPZtyvZ != null)
			{
				((RebarSetModel)EtRUjPZtyvZ).IsSelected = true;
				((ObservableObject)EtRUjPZtyvZ).PropertyChanged += sVJUMJHbV7U;
				string text = ((RebarSetModel)EtRUjPZtyvZ).Type.ToString();
				if (text.Contains("Top"))
				{
					IsTopTabSelected = true;
					IsBottomTabSelected = false;
				}
				else if (text.Contains("Bottom"))
				{
					IsTopTabSelected = false;
					IsBottomTabSelected = true;
				}
			}
			OnPropertyChanged("CurrentRebarSet");
			UpdateCanvas();
		}
	}

	private void B5xUenaTe7w()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chon thu muc chua file cau hinh thep dam cua du an (Project Folder)";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(hFsUmA9pcc5) && Directory.Exists(hFsUmA9pcc5))
		{
			folderBrowserDialog.SelectedPath = hFsUmA9pcc5;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			ehhUes0n5Mf();
		}
	}

	private void ehhUes0n5Mf()
	{
		if (jM4UxEaMSmm?.BeamGroups == null)
		{
			return;
		}
		BeamDetailingSettingsStorage.InMemoryConfigs.Clear();
		foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
		{
			beamGroup.RebarSets?.Clear();
			beamGroup.StructuralStirrupList?.Clear();
			beamGroup.MergedSupportParams?.Clear();
			beamGroup.SecondaryBeams?.Clear();
		}
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		string[] allFiles = null;
		Dictionary<string, List<Dictionary<string, object>>> multiGroupCache = null;
		try
		{
			allFiles = (from f in Directory.GetFiles(ConfigFolderPath, "*.*")
				where f.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
				select f).ToArray();
			multiGroupCache = new Dictionary<string, List<Dictionary<string, object>>>();
		}
		catch
		{
		}
		int num = 0;
		foreach (BeamGroupModelV2 beamGroup2 in jM4UxEaMSmm.BeamGroups)
		{
			if (TryLoadFromConfigFolder(beamGroup2, allFiles, multiGroupCache))
			{
				num++;
			}
		}
		if (A1qUmoeWtJt != null)
		{
			jM4UxEaMSmm.RebarSets = A1qUmoeWtJt.RebarSets;
			jM4UxEaMSmm.StructuralStirrupList = A1qUmoeWtJt.StructuralStirrupList;
			RefreshRebarList();
			UpdateCanvas();
		}
		PopulateBeamListItems();
	}

	private void raBUeHHer02()
	{
		if (A1qUmoeWtJt == null)
		{
			System.Windows.MessageBox.Show("Chua chon dam nao.", "Thong bao");
		}
		else
		{
			if (System.Windows.MessageBox.Show("Ban co chac muon xoa cau hinh thep cho dam " + A1qUmoeWtJt.Name + "?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			A1qUmoeWtJt.RebarSets.Clear();
			A1qUmoeWtJt.StructuralStirrupList.Clear();
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				try
				{
					string text = DuZUMMIjDch(A1qUmoeWtJt.Name);
					string[] array = new string[3]
					{
						Path.Combine(ConfigFolderPath, text + ".beamcfg"),
						Path.Combine(ConfigFolderPath, A1qUmoeWtJt.Name + ".beamcfg"),
						Path.Combine(ConfigFolderPath, A1qUmoeWtJt.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
					};
					foreach (string path in array)
					{
						if (File.Exists(path))
						{
							File.Delete(path);
							break;
						}
					}
				}
				catch
				{
				}
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
		}
	}

	private void tPmUeUR0EPe()
	{
		if (jM4UxEaMSmm.BeamGroups.Count != 0)
		{
			if (System.Windows.MessageBox.Show($"Ban co chac muon xoa cau hinh thep cho TAT CA {jM4UxEaMSmm.BeamGroups.Count} beam?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				beamGroup.RebarSets.Clear();
				beamGroup.StructuralStirrupList.Clear();
			}
			int num = 0;
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				try
				{
					string[] files = Directory.GetFiles(ConfigFolderPath, "*.beamcfg");
					foreach (string path in files)
					{
						try
						{
							File.Delete(path);
							num++;
						}
						catch
						{
						}
					}
				}
				catch
				{
				}
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			string text = $"Da xoa cau hinh cho {jM4UxEaMSmm.BeamGroups.Count} dam.";
			if (num > 0)
			{
				text += $"\nDa xoa {num} file .beamcfg.";
			}
			System.Windows.MessageBox.Show(text, "Notification");
		}
		else
		{
			System.Windows.MessageBox.Show("Khong co beam nao trong danh sach.", "Thong bao");
		}
	}

	private void lMYUeLuOXxO()
	{
		if (jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			System.Windows.MessageBox.Show("Khong co dam nao trong danh sach.", "Thong bao");
			return;
		}
		List<BeamGroupModelV2> X0fZKQlCZwo = null;
		if (new BeamRebarClearWindow(jM4UxEaMSmm.BeamGroups.ToList(), (List<BeamGroupModelV2> selectedGroups) =>
		{
			X0fZKQlCZwo = selectedGroups;
		}).ShowDialog() == true && X0fZKQlCZwo != null && X0fZKQlCZwo.Count > 0)
		{
			ctNUeCTB5bl(X0fZKQlCZwo);
		}
	}

	private void ctNUeCTB5bl(List<BeamGroupModelV2> list_6)
	{
		if (list_6 == null || list_6.Count == 0)
		{
			return;
		}
		foreach (BeamGroupModelV2 item in list_6)
		{
			if (item.RebarSets != null)
			{
				item.RebarSets.Clear();
			}
			if (item.StructuralStirrupList != null)
			{
				item.StructuralStirrupList.Clear();
			}
			if (item == A1qUmoeWtJt)
			{
				jM4UxEaMSmm.RebarSets?.Clear();
				jM4UxEaMSmm.StructuralStirrupList?.Clear();
			}
			string text = item.HostElement?.UniqueId;
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			BeamDetailingSettingsStorage.InMemoryConfigs.Remove(text);
			if (item.Spans != null)
			{
				foreach (BeamSpanModelV2 span in item.Spans)
				{
					if (span.BeamElement != null)
					{
						BeamDetailingSettingsStorage.InMemoryConfigs.Remove(span.BeamElement.UniqueId);
					}
				}
			}
			List<BeamSpanModelV2> spans = item.Spans;
			object obj;
			if (spans != null)
			{
				obj = (from s in spans
					select s.BeamElement into e
					where e != null
					select e).ToList();
				if (obj != null)
				{
					goto IL_00b4;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Element>();
			goto IL_00b4;
			IL_00b4:
			List<Element> list = (List<Element>)obj;
			if (list.Count == 0 && item.HostElement != null)
			{
				list.Add(item.HostElement);
			}
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData = BeamDetailingSettingsStorage.A57sxcSqFhc(item.HostElement, text, item.Name, item.Spans?.Select((BeamSpanModelV2 s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
			if (beamConfigData != null)
			{
				beamConfigData.RebarSets?.Clear();
				beamConfigData.StructuralStirrups?.Clear();
				BeamDetailingSettingsStorage.kkesxjE0p9R(text, beamConfigData, item.Name, null, list);
			}
		}
		RefreshRebarList();
		UpdateCanvas();
		PopulateBeamListItems();
		System.Windows.MessageBox.Show($"Da xoa thong tin thep bo tri cua {list_6.Count} dam.", "Notification");
	}

	private void JMdUei5ycsy()
	{
		if (A1qUmoeWtJt != null)
		{
			if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
			{
				System.Windows.MessageBox.Show("Chua chon thu muc cau hinh.", "Notification");
				return;
			}
			string text = DuZUMMIjDch(A1qUmoeWtJt.Name);
			string text2 = new string[3]
			{
				Path.Combine(ConfigFolderPath, text + ".beamcfg"),
				Path.Combine(ConfigFolderPath, A1qUmoeWtJt.Name + ".beamcfg"),
				Path.Combine(ConfigFolderPath, A1qUmoeWtJt.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
			}.FirstOrDefault((string f) => File.Exists(f));
			if (text2 != null)
			{
				if (System.Windows.MessageBox.Show("Ban co chac muon xoa file cau hinh:\n" + Path.GetFileName(text2) + "?", "Xac nhan xoa file", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					try
					{
						File.Delete(text2);
						A1qUmoeWtJt.RebarSets.Clear();
						A1qUmoeWtJt.StructuralStirrupList.Clear();
						RefreshRebarList();
						UpdateCanvas();
						PopulateBeamListItems();
						System.Windows.MessageBox.Show("Da xoa file: " + Path.GetFileName(text2), "Notification");
					}
					catch (Exception ex)
					{
						System.Windows.MessageBox.Show("Loi xoa file: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay file cau hinh cho dam " + A1qUmoeWtJt.Name + ".", "Notification");
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Chua chon dam nao.", "Notification");
		}
	}

	private void UQHUeedsLu7()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Chua chon thu muc cau hinh.", "Notification");
			return;
		}
		string[] files = Directory.GetFiles(ConfigFolderPath, "*.beamcfg");
		if (files.Length != 0)
		{
			if (System.Windows.MessageBox.Show($"Ban co chac muon xoa TAT CA {files.Length} file .beamcfg trong thu muc?\n{ConfigFolderPath}", "Xac nhan xoa TAT CA file", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					File.Delete(path);
					num++;
				}
				catch
				{
					num2++;
				}
			}
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				beamGroup.RebarSets.Clear();
				beamGroup.StructuralStirrupList.Clear();
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			string text = $"Da xoa {num} file .beamcfg.";
			if (num2 > 0)
			{
				text += $"\n{num2} file khong xoa duoc.";
			}
			System.Windows.MessageBox.Show(text, "Notification");
		}
		else
		{
			System.Windows.MessageBox.Show("Khong co file .beamcfg nao trong thu muc.", "Notification");
		}
	}

	private void Fb0Uely9OJt()
	{
		if (A1qUmoeWtJt == null)
		{
			return;
		}
		string text = mNlUMTOR0Q2(A1qUmoeWtJt);
		if (string.IsNullOrEmpty(text))
		{
			B5xUenaTe7w();
			text = ConfigFolderPath;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		try
		{
			SaveGroupConfig(A1qUmoeWtJt, isCurrentActive: true);
			string path = DuZUMMIjDch(A1qUmoeWtJt.Name) + ".beamcfg";
			string text2 = Path.Combine(text, path);
			System.Windows.MessageBox.Show("Da luu:\n" + text2, "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void VcVUeMrsD2b()
	{
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			return;
		}
		if (string.IsNullOrEmpty(ConfigFolderPath))
		{
			B5xUenaTe7w();
			if (string.IsNullOrEmpty(ConfigFolderPath))
			{
				return;
			}
		}
		try
		{
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				SaveGroupConfig(beamGroup);
			}
			System.Windows.MessageBox.Show($"Da luu cau hinh cho {jM4UxEaMSmm.BeamGroups.Count} nhom dam vao thu muc du an.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private string nm6Ue93mA7T(string string_25, string string_26, string string_27 = null, string[] string_28 = null)
	{
		if (string.IsNullOrEmpty(string_25) || !Directory.Exists(string_25))
		{
			return null;
		}
		string text = DuZUMMIjDch(string_26 ?? "");
		bool flag;
		if (!(flag = string.IsNullOrEmpty(text) || string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrEmpty(string_26))
		{
			string text2 = Regex.Replace(string_26.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
			string[] array = new string[5]
			{
				Path.Combine(string_25, text + ".beamcfg"),
				Path.Combine(string_25, string_26 + ".beamcfg"),
				Path.Combine(string_25, text2 + ".beamcfg"),
				Path.Combine(string_25, text + ".json"),
				Path.Combine(string_25, text2 + ".json")
			};
			foreach (string text3 in array)
			{
				if (File.Exists(text3))
				{
					return text3;
				}
			}
		}
		if (!flag && !string.IsNullOrEmpty(string_26))
		{
			string text4 = Regex.Replace(string_26, "\\.\\d+$", "").Replace(" ", "").Replace("-", "")
				.Replace("_", "")
				.Replace(",", "")
				.ToLower();
			try
			{
				string[] array = ((string_28 == null) ? (from f in Directory.GetFiles(string_25, "*.*")
					where f.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
					select f).ToArray() : string_28);
				foreach (string text5 in array)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text5);
					string input = fileNameWithoutExtension;
					int num = fileNameWithoutExtension.LastIndexOf('_');
					if (num > 0)
					{
						string text6 = fileNameWithoutExtension.Substring(num + 1);
						if (text6.Length >= 20 || text6.Contains("-"))
						{
							input = fileNameWithoutExtension.Substring(0, num);
						}
					}
					input = Regex.Replace(input, "\\.\\d+$", "");
					if (input.Replace(" ", "").Replace("-", "").Replace("_", "")
						.Replace(",", "")
						.ToLower() == text4)
					{
						return text5;
					}
				}
			}
			catch
			{
			}
		}
		if (!string.IsNullOrEmpty(string_27))
		{
			try
			{
				string[] array = ((string_28 == null) ? (from f in Directory.GetFiles(string_25, "*.*")
					where f.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
					select f).ToArray() : string_28);
				foreach (string text7 in array)
				{
					string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(text7);
					if (fileNameWithoutExtension2.EndsWith(string_27, StringComparison.OrdinalIgnoreCase) || fileNameWithoutExtension2.Contains(string_27))
					{
						return text7;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private bool LvFUexITFLE(BeamGroupModelV2 beamGroupModelV2_1, string string_25 = null)
	{
		string text = string_25;
		if (string.IsNullOrEmpty(text))
		{
			text = mNlUMTOR0Q2(beamGroupModelV2_1);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ConfigFolderPath;
		}
		if (string.IsNullOrEmpty(text) || beamGroupModelV2_1 == null)
		{
			return false;
		}
		try
		{
			if (nm6Ue93mA7T(text, beamGroupModelV2_1.Name, beamGroupModelV2_1.HostElement?.UniqueId) != null)
			{
				return true;
			}
			if (beamGroupModelV2_1.Spans != null)
			{
				foreach (string item in (from s in beamGroupModelV2_1.Spans
					select s.Mark into m
					where !string.IsNullOrEmpty(m)
					select m).Distinct().ToList())
				{
					if (nm6Ue93mA7T(text, item) != null)
					{
						return true;
					}
				}
			}
			string[] files = Directory.GetFiles(text, "*.beamcfg");
			string jGPZEvMFwCj = EQ2UejWJFLb(beamGroupModelV2_1.Name);
			string[] array = files;
			foreach (string path in array)
			{
				try
				{
					string text2 = File.ReadAllText(path);
					if (!text2.Contains("\"Groups\""))
					{
						continue;
					}
					Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(text2);
					if (dictionary != null && dictionary.ContainsKey("Groups"))
					{
						List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
						if (list != null && list.Any((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && EQ2UejWJFLb(g["BeamMark"]?.ToString()) == jGPZEvMFwCj))
						{
							return true;
						}
					}
				}
				catch
				{
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private bool TryLoadFromConfigFolder(BeamGroupModelV2 group, string[] allFiles = null, Dictionary<string, List<Dictionary<string, object>>> multiGroupCache = null, string folderPath = null)
	{
		string text = folderPath;
		if (string.IsNullOrEmpty(text))
		{
			text = mNlUMTOR0Q2(group);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = ConfigFolderPath;
		}
		if (string.IsNullOrEmpty(text) || group == null)
		{
			return false;
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamConfig_Debug.txt");
		File.AppendAllText(path, $"\n{DateTime.Now:HH:mm:ss} TryLoad: {group.Name}, Folder={text}\n");
		try
		{
			string text2 = nm6Ue93mA7T(text, group.Name, group.HostElement?.UniqueId, allFiles);
			if (text2 == null && group.Spans != null)
			{
				foreach (string item in (from s in @group.Spans
					select s.Mark into m
					where !string.IsNullOrEmpty(m)
					select m).Distinct().ToList())
				{
					string text3 = nm6Ue93mA7T(text, item, null, allFiles);
					if (text3 != null)
					{
						text2 = text3;
						break;
					}
				}
			}
			File.AppendAllText(path, $"  Looking for: {group.Name} -> {((text2 == null) ? "not found" : ("FOUND: " + Path.GetFileName(text2)))}\n");
			if (text2 != null)
			{
				string text4 = File.ReadAllText(text2);
				if (text2.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase))
				{
					string text5 = text4.Trim();
					if (!text5.StartsWith("{") && !text5.StartsWith("["))
					{
						try
						{
							byte[] bytes = Convert.FromBase64String(text5);
							text4 = Encoding.UTF8.GetString(bytes);
						}
						catch
						{
						}
					}
				}
				Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(text4);
				if (dictionary != null)
				{
					if (!dictionary.ContainsKey("Groups"))
					{
						Dictionary<string, object> idictionary_ = ((IEnumerable<KeyValuePair<string, JsonElement>>)dictionary).ToDictionary((Func<KeyValuePair<string, JsonElement>, string>)((KeyValuePair<string, JsonElement> kvp) => kvp.Key), (Func<KeyValuePair<string, JsonElement>, object>)((KeyValuePair<string, JsonElement> kvp) => kvp.Value));
						return oE2UeNByJUA(group, idictionary_);
					}
					return GTaUemV1RQf(text2, group, multiGroupCache);
				}
				return false;
			}
			string[] array = ((allFiles == null) ? Directory.GetFiles(text, "*.beamcfg") : allFiles.Where((string f) => f.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase)).ToArray());
			foreach (string string_ in array)
			{
				if (GTaUemV1RQf(string_, group, multiGroupCache))
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private bool GTaUemV1RQf(string string_25, BeamGroupModelV2 beamGroupModelV2_1, Dictionary<string, List<Dictionary<string, object>>> dictionary_0 = null)
	{
		try
		{
			List<Dictionary<string, object>> list = null;
			if (dictionary_0 == null || !dictionary_0.ContainsKey(string_25))
			{
				Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(string_25));
				if (dictionary != null && dictionary.ContainsKey("Groups"))
				{
					list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
				}
				if (dictionary_0 != null)
				{
					dictionary_0[string_25] = list;
				}
			}
			else
			{
				list = dictionary_0[string_25];
			}
			if (list != null)
			{
				string CfsZESlWDOa = EQ2UejWJFLb(beamGroupModelV2_1.Name);
				Dictionary<string, object> dictionary2 = list.FirstOrDefault((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && EQ2UejWJFLb(g["BeamMark"]?.ToString()) == CfsZESlWDOa);
				if (dictionary2 != null)
				{
					return oE2UeNByJUA(beamGroupModelV2_1, dictionary2);
				}
				return false;
			}
			return false;
		}
		catch
		{
			if (dictionary_0 != null)
			{
				dictionary_0[string_25] = null;
			}
			return false;
		}
	}

	private string EQ2UejWJFLb(string string_25)
	{
		if (string.IsNullOrEmpty(string_25))
		{
			return "";
		}
		return string_25.Replace(" ", "").Replace("-", "").Replace("_", "")
			.Replace(",", "")
			.ToLowerInvariant();
	}

	private bool oE2UeNByJUA(BeamGroupModelV2 beamGroupModelV2_1, IDictionary<string, object> idictionary_0)
	{
		try
		{
			bool flag = false;
			if (idictionary_0.ContainsKey("MergedSupportParams"))
			{
				List<double> list = JsonConvert.DeserializeObject<List<double>>(idictionary_0["MergedSupportParams"].ToString());
				if (list != null)
				{
					foreach (double item in list)
					{
						if (!beamGroupModelV2_1.MergedSupportParams.Contains(item))
						{
							beamGroupModelV2_1.MergedSupportParams.Add(item);
						}
						double num = 0.0;
						int num2 = -1;
						for (int i = 0; i < beamGroupModelV2_1.Spans.Count; i++)
						{
							num += beamGroupModelV2_1.Spans[i].Length / 304.8;
							if (!(Math.Abs(num - item) >= 0.5))
							{
								num2 = i + 1;
								break;
							}
						}
						if (num2 > 0 && num2 < beamGroupModelV2_1.Spans.Count + 1 && num2 > 0 && num2 < beamGroupModelV2_1.Spans.Count)
						{
							BeamSpanModelV2 beamSpanModelV22 = beamGroupModelV2_1.Spans[num2 - 1];
							BeamSpanModelV2 beamSpanModelV23 = beamGroupModelV2_1.Spans[num2];
							beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
							beamSpanModelV22.Length = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).GetLength() * 304.8;
							beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
							beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
							beamGroupModelV2_1.Spans.RemoveAt(num2);
							flag = true;
						}
					}
				}
			}
			if (idictionary_0.ContainsKey("SecondaryBeams"))
			{
				List<Dictionary<string, object>> list2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["SecondaryBeams"].ToString());
				if (list2 != null)
				{
					foreach (Dictionary<string, object> item2 in list2)
					{
						double p = ((!item2.ContainsKey("CenterParam")) ? (-1.0) : Convert.ToDouble(item2["CenterParam"]));
						if (p < 0.0 || beamGroupModelV2_1.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - p) < 0.1))
						{
							continue;
						}
						double num3 = 0.0;
						int num4 = -1;
						for (int num5 = 0; num5 < beamGroupModelV2_1.Spans.Count; num5++)
						{
							num3 += beamGroupModelV2_1.Spans[num5].Length / 304.8;
							if (!(Math.Abs(num3 - p) >= 0.5))
							{
								num4 = num5 + 1;
								break;
							}
						}
						if (num4 <= 0 || num4 >= beamGroupModelV2_1.Spans.Count)
						{
							continue;
						}
						List<SecondaryBeamInfo> secondaryBeams = beamGroupModelV2_1.SecondaryBeams;
						SecondaryBeamInfo secondaryBeamInfo = new SecondaryBeamInfo
						{
							CenterParam = p,
							Width = ((!item2.ContainsKey("Width")) ? 200.0 : Convert.ToDouble(item2["Width"])),
							Height = ((!item2.ContainsKey("Height")) ? 400.0 : Convert.ToDouble(item2["Height"]))
						};
						object obj2;
						if (item2.ContainsKey("Mark"))
						{
							object obj = item2["Mark"];
							if (obj != null)
							{
								obj2 = obj.ToString();
								if (obj2 != null)
								{
									goto IL_080c;
								}
							}
							else
							{
								obj2 = null;
							}
							obj2 = "";
						}
						else
						{
							obj2 = "";
						}
						goto IL_080c;
						IL_080c:
						secondaryBeamInfo.Mark = (string)obj2;
						secondaryBeams.Add(secondaryBeamInfo);
						BeamSpanModelV2 beamSpanModelV24 = beamGroupModelV2_1.Spans[num4 - 1];
						BeamSpanModelV2 beamSpanModelV25 = beamGroupModelV2_1.Spans[num4];
						beamSpanModelV24.EndPoint = beamSpanModelV25.EndPoint;
						beamSpanModelV24.Length = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).GetLength() * 304.8;
						beamSpanModelV24.RightSupportWidth = beamSpanModelV25.RightSupportWidth;
						beamSpanModelV24.RightSupportHeight = beamSpanModelV25.RightSupportHeight;
						beamGroupModelV2_1.Spans.RemoveAt(num4);
						flag = true;
					}
				}
			}
			if (flag)
			{
				for (int num6 = 0; num6 < beamGroupModelV2_1.Spans.Count; num6++)
				{
					beamGroupModelV2_1.Spans[num6].Index = num6;
				}
				beamGroupModelV2_1.SupportLabels.Clear();
				for (int num7 = 0; num7 <= beamGroupModelV2_1.Spans.Count; num7++)
				{
					beamGroupModelV2_1.SupportLabels.Add((num7 + 1).ToString());
				}
			}
			beamGroupModelV2_1.RebarSets.Clear();
			beamGroupModelV2_1.StructuralStirrupList.Clear();
			bool flag2 = false;
			if (idictionary_0.ContainsKey("RebarInRevitSpace"))
			{
				try
				{
					flag2 = Convert.ToBoolean(idictionary_0["RebarInRevitSpace"]);
				}
				catch
				{
				}
			}
			if (!flag2)
			{
				List<RebarSetModel> list3 = new List<RebarSetModel>();
				if (idictionary_0.ContainsKey("RebarSets"))
				{
					List<Dictionary<string, object>> list4 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["RebarSets"].ToString());
					if (list4 != null && list4.Count > 0)
					{
						foreach (Dictionary<string, object> item3 in list4)
						{
							RebarSetModel rebarSetModel = new RebarSetModel();
							object obj5;
							if (item3.ContainsKey("Type"))
							{
								object obj4 = item3["Type"];
								if (obj4 != null)
								{
									obj5 = obj4.ToString();
									if (obj5 != null)
									{
										goto IL_1599;
									}
								}
								else
								{
									obj5 = null;
								}
								obj5 = "";
							}
							else
							{
								obj5 = "";
							}
							goto IL_1599;
							IL_1833:
							object obj6;
							rebarSetModel.SectionIndex = (string)obj6;
							if (item3.ContainsKey("SelectedShapeName") || item3.ContainsKey("SelectedShape"))
							{
								string KYKZEzhK7ak = (item3.ContainsKey("SelectedShapeName") ? item3["SelectedShapeName"]?.ToString() : item3["SelectedShape"]?.ToString());
								rebarSetModel.SelectedShapeName = KYKZEzhK7ak;
								rebarSetModel.SelectedShape = AllRebarShapes.FirstOrDefault((RebarShape x) => x.Name == KYKZEzhK7ak);
							}
							if (item3.ContainsKey("SelectedHookStartName") || item3.ContainsKey("SelectedHookStart"))
							{
								string RMVZ4na2v4m = (item3.ContainsKey("SelectedHookStartName") ? item3["SelectedHookStartName"]?.ToString() : item3["SelectedHookStart"]?.ToString());
								rebarSetModel.SelectedHookStartName = RMVZ4na2v4m;
								rebarSetModel.SelectedHookStart = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == RMVZ4na2v4m);
							}
							if (item3.ContainsKey("SelectedHookEndName") || item3.ContainsKey("SelectedHookEnd"))
							{
								string nkTZ4HK9SUb = (item3.ContainsKey("SelectedHookEndName") ? item3["SelectedHookEndName"]?.ToString() : item3["SelectedHookEnd"]?.ToString());
								rebarSetModel.SelectedHookEndName = nkTZ4HK9SUb;
								rebarSetModel.SelectedHookEnd = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == nkTZ4HK9SUb);
							}
							list3.Add(rebarSetModel);
							continue;
							IL_1599:
							rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj5, out var result) ? result : BeamRebarType.TopMain);
							object obj8;
							if (item3.ContainsKey("Diameter"))
							{
								object obj7 = item3["Diameter"];
								if (obj7 != null)
								{
									obj8 = obj7.ToString();
									if (obj8 != null)
									{
										goto IL_15de;
									}
								}
								else
								{
									obj8 = null;
								}
								obj8 = "";
							}
							else
							{
								obj8 = "";
							}
							goto IL_15de;
							IL_17ee:
							object obj9;
							rebarSetModel.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj9, out var result2)) ? StirrupDistributionType.Files3Zone : result2);
							if (item3.ContainsKey("SectionIndex"))
							{
								object obj10 = item3["SectionIndex"];
								if (obj10 != null)
								{
									obj6 = obj10.ToString();
									if (obj6 != null)
									{
										goto IL_1833;
									}
								}
								else
								{
									obj6 = null;
								}
								obj6 = "";
							}
							else
							{
								obj6 = "";
							}
							goto IL_1833;
							IL_15de:
							rebarSetModel.Diameter = (string)obj8;
							rebarSetModel.Quantity = ((!item3.ContainsKey("Quantity")) ? 2 : Convert.ToInt32(item3["Quantity"]));
							rebarSetModel.LayerIndex = ((!item3.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(item3["LayerIndex"]));
							rebarSetModel.StartSupportIndex = (item3.ContainsKey("StartSupportIndex") ? Convert.ToInt32(item3["StartSupportIndex"]) : 0);
							rebarSetModel.EndSupportIndex = (item3.ContainsKey("EndSupportIndex") ? Convert.ToInt32(item3["EndSupportIndex"]) : 0);
							rebarSetModel.AnchorLeft = ((!item3.ContainsKey("AnchorLeft")) ? 0.0 : Convert.ToDouble(item3["AnchorLeft"]));
							rebarSetModel.AnchorRight = ((!item3.ContainsKey("AnchorRight")) ? 0.0 : Convert.ToDouble(item3["AnchorRight"]));
							rebarSetModel.AnchorXLeft = ((!item3.ContainsKey("AnchorXLeft")) ? 0.0 : Convert.ToDouble(item3["AnchorXLeft"]));
							rebarSetModel.AnchorXRight = ((!item3.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(item3["AnchorXRight"]));
							rebarSetModel.IsAutoAnchor = !item3.ContainsKey("IsAutoAnchor") || Convert.ToBoolean(item3["IsAutoAnchor"]);
							rebarSetModel.SpacingSupport = ((!item3.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(item3["SpacingSupport"]));
							rebarSetModel.SpacingCenter = ((!item3.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item3["SpacingCenter"]));
							if (item3.ContainsKey("StirrupDist"))
							{
								object obj11 = item3["StirrupDist"];
								if (obj11 != null)
								{
									obj9 = obj11.ToString();
									if (obj9 != null)
									{
										goto IL_17ee;
									}
								}
								else
								{
									obj9 = null;
								}
								obj9 = "";
							}
							else
							{
								obj9 = "";
							}
							goto IL_17ee;
						}
					}
				}
				List<BeamStructuralStirrupModel> list5 = new List<BeamStructuralStirrupModel>();
				if (idictionary_0.ContainsKey("StructuralStirrups"))
				{
					List<Dictionary<string, object>> list6 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["StructuralStirrups"].ToString());
					if (list6 != null)
					{
						foreach (Dictionary<string, object> item4 in list6)
						{
							BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel();
							beamStructuralStirrupModel.SpanIndex = (item4.ContainsKey("SpanIndex") ? Convert.ToInt32(item4["SpanIndex"]) : 0);
							object obj13;
							if (item4.ContainsKey("Diameter"))
							{
								object obj12 = item4["Diameter"];
								if (obj12 != null)
								{
									obj13 = obj12.ToString();
									if (obj13 != null)
									{
										goto IL_1c01;
									}
								}
								else
								{
									obj13 = null;
								}
								obj13 = "D6";
							}
							else
							{
								obj13 = "D6";
							}
							goto IL_1c01;
							IL_1c8e:
							object obj14;
							beamStructuralStirrupModel.DistributionType = ((!Enum.TryParse<StirrupDistributionType>((string?)obj14, out var result3)) ? StirrupDistributionType.Files3Zone : result3);
							if (item4.ContainsKey("VerticalIndicesList"))
							{
								List<int> list7 = JsonConvert.DeserializeObject<List<int>>(item4["VerticalIndicesList"].ToString());
								if (list7 != null)
								{
									beamStructuralStirrupModel.VerticalIndicesList = list7;
								}
							}
							if (item4.ContainsKey("HorizontalIndicesList"))
							{
								List<int> list8 = JsonConvert.DeserializeObject<List<int>>(item4["HorizontalIndicesList"].ToString());
								if (list8 != null)
								{
									beamStructuralStirrupModel.HorizontalIndicesList = list8;
								}
							}
							if (!item4.ContainsKey("HDiameter"))
							{
								goto IL_1cd7;
							}
							object obj15 = item4["HDiameter"];
							object obj16;
							if (obj15 != null)
							{
								obj16 = obj15.ToString();
								if (obj16 != null)
								{
									goto IL_1e31;
								}
							}
							else
							{
								obj16 = null;
							}
							obj16 = "D6";
							goto IL_1e31;
							IL_1d1f:
							if (item4.ContainsKey("DefinedPairs"))
							{
								List<int[]> list9 = JsonConvert.DeserializeObject<List<int[]>>(item4["DefinedPairs"].ToString());
								if (list9 != null)
								{
									foreach (int[] item5 in list9)
									{
										if (item5.Length >= 2)
										{
											beamStructuralStirrupModel.TogglePair(item5[0], item5[1]);
										}
									}
								}
							}
							if (item4.ContainsKey("SelectedHook") && !string.IsNullOrEmpty(item4["SelectedHook"]?.ToString()))
							{
								string EQvZEqSu2nT = item4["SelectedHook"].ToString();
								beamStructuralStirrupModel.SelectedHookName = EQvZEqSu2nT;
								beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == EQvZEqSu2nT);
							}
							if (item4.ContainsKey("HSelectedHook") && !string.IsNullOrEmpty(item4["HSelectedHook"]?.ToString()))
							{
								string ayAZEaEexmK = item4["HSelectedHook"].ToString();
								beamStructuralStirrupModel.HSelectedHookName = ayAZEaEexmK;
								beamStructuralStirrupModel.HSelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ayAZEaEexmK);
							}
							list5.Add(beamStructuralStirrupModel);
							continue;
							IL_1d0d:
							if (!item4.ContainsKey("HorizontalIndicesString"))
							{
								goto IL_1d1f;
							}
							object obj17 = item4["HorizontalIndicesString"];
							object obj18;
							if (obj17 != null)
							{
								obj18 = obj17.ToString();
								if (obj18 != null)
								{
									goto IL_1ed0;
								}
							}
							else
							{
								obj18 = null;
							}
							obj18 = "";
							goto IL_1ed0;
							IL_1c01:
							beamStructuralStirrupModel.Diameter = (string)obj13;
							beamStructuralStirrupModel.SpacingSupport = ((!item4.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(item4["SpacingSupport"]));
							beamStructuralStirrupModel.SpacingCenter = ((!item4.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item4["SpacingCenter"]));
							if (item4.ContainsKey("DistributionType"))
							{
								object obj19 = item4["DistributionType"];
								if (obj19 != null)
								{
									obj14 = obj19.ToString();
									if (obj14 != null)
									{
										goto IL_1c8e;
									}
								}
								else
								{
									obj14 = null;
								}
								obj14 = "";
							}
							else
							{
								obj14 = "";
							}
							goto IL_1c8e;
							IL_1ed0:
							beamStructuralStirrupModel.HorizontalIndicesString = (string)obj18;
							goto IL_1d1f;
							IL_1e31:
							beamStructuralStirrupModel.HDiameter = (string)obj16;
							goto IL_1cd7;
							IL_1ea2:
							object obj20;
							beamStructuralStirrupModel.VerticalIndicesString = (string)obj20;
							goto IL_1d0d;
							IL_1cd7:
							if (item4.ContainsKey("HSpacing"))
							{
								try
								{
									beamStructuralStirrupModel.HSpacing = Convert.ToDouble(item4["HSpacing"]);
								}
								catch
								{
								}
							}
							if (item4.ContainsKey("UseClosedStirrup"))
							{
								beamStructuralStirrupModel.UseClosedStirrup = Convert.ToBoolean(item4["UseClosedStirrup"]);
							}
							if (!item4.ContainsKey("VerticalIndicesString"))
							{
								goto IL_1d0d;
							}
							object obj22 = item4["VerticalIndicesString"];
							if (obj22 != null)
							{
								obj20 = obj22.ToString();
								if (obj20 != null)
								{
									goto IL_1ea2;
								}
							}
							else
							{
								obj20 = null;
							}
							obj20 = "";
							goto IL_1ea2;
						}
					}
				}
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
				if (idictionary_0.ContainsKey("ManualSpanMap"))
				{
					try
					{
						Dictionary<int, int> dictionary3 = JsonConvert.DeserializeObject<Dictionary<int, int>>(idictionary_0["ManualSpanMap"].ToString());
						if (dictionary3 != null)
						{
							dictionary2 = dictionary3;
						}
					}
					catch
					{
					}
				}
				List<BeamDetailingSettingsStorage.SpanConfigData> E2eZEp0yA4p = new List<BeamDetailingSettingsStorage.SpanConfigData>();
				if (idictionary_0.ContainsKey("Spans"))
				{
					try
					{
						List<BeamDetailingSettingsStorage.SpanConfigData> list10 = JsonConvert.DeserializeObject<List<BeamDetailingSettingsStorage.SpanConfigData>>(idictionary_0["Spans"].ToString());
						if (list10 != null)
						{
							E2eZEp0yA4p = list10;
						}
					}
					catch
					{
					}
				}
				bool flag3 = false;
				double num8 = 0.0;
				double num9 = 0.0;
				if (E2eZEp0yA4p.Count > 0 && beamGroupModelV2_1.Spans != null && beamGroupModelV2_1.Spans.Count > 0)
				{
					BeamDetailingSettingsStorage.SpanConfigData spanConfigData = E2eZEp0yA4p.FirstOrDefault((BeamDetailingSettingsStorage.SpanConfigData s) => s.Index == 0) ?? E2eZEp0yA4p[0];
					BeamDetailingSettingsStorage.SpanConfigData spanConfigData2 = E2eZEp0yA4p.FirstOrDefault((BeamDetailingSettingsStorage.SpanConfigData s) => s.Index == E2eZEp0yA4p.Count - 1) ?? E2eZEp0yA4p[E2eZEp0yA4p.Count - 1];
					double num10 = (spanConfigData.X1 + spanConfigData.X2) / 2.0;
					double num11 = (spanConfigData.Y1 + spanConfigData.Y2) / 2.0;
					double num12 = (spanConfigData2.X1 + spanConfigData2.X2) / 2.0;
					double num13 = (spanConfigData2.Y1 + spanConfigData2.Y2) / 2.0;
					double num14 = num12 - num10;
					double num15 = num13 - num11;
					BeamSpanModelV2 beamSpanModelV26 = beamGroupModelV2_1.Spans[0];
					BeamSpanModelV2 beamSpanModelV27 = beamGroupModelV2_1.Spans[beamGroupModelV2_1.Spans.Count - 1];
					double num16 = (beamSpanModelV26.StartPoint.X + beamSpanModelV26.EndPoint.X) / 2.0 * 0.3048;
					double num17 = (beamSpanModelV26.StartPoint.Y + beamSpanModelV26.EndPoint.Y) / 2.0 * 0.3048;
					double num18 = (beamSpanModelV27.StartPoint.X + beamSpanModelV27.EndPoint.X) / 2.0 * 0.3048;
					double num19 = (beamSpanModelV27.StartPoint.Y + beamSpanModelV27.EndPoint.Y) / 2.0 * 0.3048;
					double num20 = num18 - num16;
					double num21 = num19 - num17;
					if (!(num14 * num20 + num15 * num21 >= 0.0))
					{
						flag3 = true;
					}
					double num22 = beamSpanModelV26.StartPoint.X * 0.3048;
					double num23 = beamSpanModelV26.StartPoint.Y * 0.3048;
					if (!flag3)
					{
						num8 = num22 - spanConfigData.X1;
						num9 = num23 - spanConfigData.Y1;
					}
					else
					{
						num8 = num22 - spanConfigData2.X2;
						num9 = num23 - spanConfigData2.Y2;
					}
				}
				if (dictionary2.Count <= 0)
				{
					if (E2eZEp0yA4p.Count > 0)
					{
						foreach (BeamDetailingSettingsStorage.SpanConfigData item6 in E2eZEp0yA4p)
						{
							if (item6.X1 == 0.0 && item6.Y1 == 0.0 && item6.X2 == 0.0 && item6.Y2 == 0.0)
							{
								continue;
							}
							for (int num24 = 0; num24 < beamGroupModelV2_1.Spans.Count; num24++)
							{
								BeamSpanModelV2 beamSpanModelV28 = beamGroupModelV2_1.Spans[num24];
								double num25 = beamSpanModelV28.StartPoint.X * 0.3048;
								double num26 = beamSpanModelV28.StartPoint.Y * 0.3048;
								double num27 = beamSpanModelV28.EndPoint.X * 0.3048;
								double num28 = beamSpanModelV28.EndPoint.Y * 0.3048;
								double num29 = item6.X1 + num8;
								double num30 = item6.Y1 + num9;
								double num31 = item6.X2 + num8;
								double num32 = item6.Y2 + num9;
								double num33 = Math.Sqrt(Math.Pow(num25 - num29, 2.0) + Math.Pow(num26 - num30, 2.0));
								double num34 = Math.Sqrt(Math.Pow(num27 - num31, 2.0) + Math.Pow(num28 - num32, 2.0));
								double num35 = Math.Sqrt(Math.Pow(num25 - num31, 2.0) + Math.Pow(num26 - num32, 2.0));
								double num36 = Math.Sqrt(Math.Pow(num27 - num29, 2.0) + Math.Pow(num28 - num30, 2.0));
								if ((!(num33 >= 0.8) && !(num34 >= 0.8)) || (!(num35 >= 0.8) && num36 < 0.8))
								{
									dictionary[item6.Index] = num24;
									break;
								}
							}
						}
					}
				}
				else
				{
					foreach (KeyValuePair<int, int> item7 in dictionary2)
					{
						dictionary[item7.Key] = item7.Value;
					}
				}
				if (E2eZEp0yA4p.Count > 0)
				{
					foreach (BeamDetailingSettingsStorage.SpanConfigData item8 in E2eZEp0yA4p)
					{
						if (!dictionary.ContainsKey(item8.Index))
						{
							int num37 = ((!flag3) ? item8.Index : (beamGroupModelV2_1.Spans.Count - 1 - item8.Index));
							if (num37 >= 0 && num37 < beamGroupModelV2_1.Spans.Count)
							{
								dictionary[item8.Index] = num37;
							}
						}
					}
				}
				foreach (RebarSetModel item9 in list3)
				{
					int num38 = -1;
					int num39 = -1;
					if (item9.Type != BeamRebarType.BottomAdd)
					{
						if (!flag3)
						{
							int value2;
							if (item9.StartSupportIndex != 0)
							{
								int key = item9.StartSupportIndex - 1;
								if (dictionary.TryGetValue(key, out var value))
								{
									num38 = value + 1;
								}
							}
							else if (dictionary.TryGetValue(0, out value2))
							{
								num38 = value2;
							}
							int value4;
							if (item9.EndSupportIndex != 0)
							{
								int key2 = item9.EndSupportIndex - 1;
								if (dictionary.TryGetValue(key2, out var value3))
								{
									num39 = value3 + 1;
								}
							}
							else if (dictionary.TryGetValue(0, out value4))
							{
								num39 = value4;
							}
						}
						else
						{
							int value6;
							if (item9.StartSupportIndex != 0)
							{
								int key3 = item9.StartSupportIndex - 1;
								if (dictionary.TryGetValue(key3, out var value5))
								{
									num38 = value5;
								}
							}
							else if (dictionary.TryGetValue(0, out value6))
							{
								num38 = value6 + 1;
							}
							int value8;
							if (item9.EndSupportIndex != 0)
							{
								int key4 = item9.EndSupportIndex - 1;
								if (dictionary.TryGetValue(key4, out var value7))
								{
									num39 = value7;
								}
							}
							else if (dictionary.TryGetValue(0, out value8))
							{
								num39 = value8 + 1;
							}
							double anchorLeft = item9.AnchorLeft;
							item9.AnchorLeft = item9.AnchorRight;
							item9.AnchorRight = anchorLeft;
							double anchorXLeft = item9.AnchorXLeft;
							item9.AnchorXLeft = item9.AnchorXRight;
							item9.AnchorXRight = anchorXLeft;
						}
					}
					else
					{
						if (dictionary.TryGetValue(item9.StartSupportIndex, out var value9))
						{
							num38 = value9;
						}
						int num40 = item9.EndSupportIndex - 1;
						if (num40 < item9.StartSupportIndex)
						{
							num40 = item9.StartSupportIndex;
						}
						if (dictionary.TryGetValue(num40, out var value10))
						{
							num39 = value10 + 1;
						}
						if (flag3)
						{
							double anchorLeft2 = item9.AnchorLeft;
							item9.AnchorLeft = item9.AnchorRight;
							item9.AnchorRight = anchorLeft2;
							double anchorXLeft2 = item9.AnchorXLeft;
							item9.AnchorXLeft = item9.AnchorXRight;
							item9.AnchorXRight = anchorXLeft2;
						}
					}
					if (num38 > num39)
					{
						int num41 = num38;
						num38 = num39;
						num39 = num41;
					}
					if (num38 >= 0 && num39 <= beamGroupModelV2_1.Spans.Count && num38 <= num39)
					{
						item9.StartSupportIndex = num38;
						item9.EndSupportIndex = num39;
						beamGroupModelV2_1.RebarSets.Add(item9);
					}
				}
				foreach (BeamStructuralStirrupModel item10 in list5)
				{
					if (dictionary.TryGetValue(item10.SpanIndex, out var value11))
					{
						item10.SpanIndex = value11;
						beamGroupModelV2_1.StructuralStirrupList.Add(item10);
					}
				}
			}
			else
			{
				if (idictionary_0.ContainsKey("RebarSets"))
				{
					List<Dictionary<string, object>> list11 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["RebarSets"].ToString());
					if (list11 != null && list11.Count > 0)
					{
						foreach (Dictionary<string, object> item11 in list11)
						{
							RebarSetModel rebarSetModel2 = new RebarSetModel();
							object obj26;
							if (item11.ContainsKey("Type"))
							{
								object obj25 = item11["Type"];
								if (obj25 != null)
								{
									obj26 = obj25.ToString();
									if (obj26 != null)
									{
										goto IL_0f27;
									}
								}
								else
								{
									obj26 = null;
								}
								obj26 = "";
							}
							else
							{
								obj26 = "";
							}
							goto IL_0f27;
							IL_11c1:
							object obj27;
							rebarSetModel2.SectionIndex = (string)obj27;
							if (item11.ContainsKey("SelectedShapeName") || item11.ContainsKey("SelectedShape"))
							{
								string S3gZE7UhBfC = (item11.ContainsKey("SelectedShapeName") ? item11["SelectedShapeName"]?.ToString() : item11["SelectedShape"]?.ToString());
								rebarSetModel2.SelectedShapeName = S3gZE7UhBfC;
								rebarSetModel2.SelectedShape = AllRebarShapes.FirstOrDefault((RebarShape x) => x.Name == S3gZE7UhBfC);
							}
							if (item11.ContainsKey("SelectedHookStartName") || item11.ContainsKey("SelectedHookStart"))
							{
								string nMkZEEU1KZ3 = (item11.ContainsKey("SelectedHookStartName") ? item11["SelectedHookStartName"]?.ToString() : item11["SelectedHookStart"]?.ToString());
								rebarSetModel2.SelectedHookStartName = nMkZEEU1KZ3;
								rebarSetModel2.SelectedHookStart = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == nMkZEEU1KZ3);
							}
							if (item11.ContainsKey("SelectedHookEndName") || item11.ContainsKey("SelectedHookEnd"))
							{
								string q3QZEoAIFPW = (item11.ContainsKey("SelectedHookEndName") ? item11["SelectedHookEndName"]?.ToString() : item11["SelectedHookEnd"]?.ToString());
								rebarSetModel2.SelectedHookEndName = q3QZEoAIFPW;
								rebarSetModel2.SelectedHookEnd = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == q3QZEoAIFPW);
							}
							if (rebarSetModel2.StartSupportIndex >= 0 && rebarSetModel2.EndSupportIndex <= beamGroupModelV2_1.Spans.Count)
							{
								beamGroupModelV2_1.RebarSets.Add(rebarSetModel2);
							}
							continue;
							IL_0f27:
							rebarSetModel2.Type = (Enum.TryParse<BeamRebarType>((string?)obj26, out var result4) ? result4 : BeamRebarType.TopMain);
							object obj29;
							if (item11.ContainsKey("Diameter"))
							{
								object obj28 = item11["Diameter"];
								if (obj28 != null)
								{
									obj29 = obj28.ToString();
									if (obj29 != null)
									{
										goto IL_0f6c;
									}
								}
								else
								{
									obj29 = null;
								}
								obj29 = "";
							}
							else
							{
								obj29 = "";
							}
							goto IL_0f6c;
							IL_117c:
							object obj30;
							rebarSetModel2.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj30, out var result5)) ? StirrupDistributionType.Files3Zone : result5);
							if (item11.ContainsKey("SectionIndex"))
							{
								object obj31 = item11["SectionIndex"];
								if (obj31 != null)
								{
									obj27 = obj31.ToString();
									if (obj27 != null)
									{
										goto IL_11c1;
									}
								}
								else
								{
									obj27 = null;
								}
								obj27 = "";
							}
							else
							{
								obj27 = "";
							}
							goto IL_11c1;
							IL_0f6c:
							rebarSetModel2.Diameter = (string)obj29;
							rebarSetModel2.Quantity = ((!item11.ContainsKey("Quantity")) ? 2 : Convert.ToInt32(item11["Quantity"]));
							rebarSetModel2.LayerIndex = ((!item11.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(item11["LayerIndex"]));
							rebarSetModel2.StartSupportIndex = (item11.ContainsKey("StartSupportIndex") ? Convert.ToInt32(item11["StartSupportIndex"]) : 0);
							rebarSetModel2.EndSupportIndex = (item11.ContainsKey("EndSupportIndex") ? Convert.ToInt32(item11["EndSupportIndex"]) : 0);
							rebarSetModel2.AnchorLeft = ((!item11.ContainsKey("AnchorLeft")) ? 0.0 : Convert.ToDouble(item11["AnchorLeft"]));
							rebarSetModel2.AnchorRight = ((!item11.ContainsKey("AnchorRight")) ? 0.0 : Convert.ToDouble(item11["AnchorRight"]));
							rebarSetModel2.AnchorXLeft = ((!item11.ContainsKey("AnchorXLeft")) ? 0.0 : Convert.ToDouble(item11["AnchorXLeft"]));
							rebarSetModel2.AnchorXRight = ((!item11.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(item11["AnchorXRight"]));
							rebarSetModel2.IsAutoAnchor = !item11.ContainsKey("IsAutoAnchor") || Convert.ToBoolean(item11["IsAutoAnchor"]);
							rebarSetModel2.SpacingSupport = ((!item11.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(item11["SpacingSupport"]));
							rebarSetModel2.SpacingCenter = ((!item11.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item11["SpacingCenter"]));
							if (item11.ContainsKey("StirrupDist"))
							{
								object obj32 = item11["StirrupDist"];
								if (obj32 != null)
								{
									obj30 = obj32.ToString();
									if (obj30 != null)
									{
										goto IL_117c;
									}
								}
								else
								{
									obj30 = null;
								}
								obj30 = "";
							}
							else
							{
								obj30 = "";
							}
							goto IL_117c;
						}
					}
				}
				if (idictionary_0.ContainsKey("StructuralStirrups"))
				{
					List<Dictionary<string, object>> list12 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["StructuralStirrups"].ToString());
					if (list12 != null)
					{
						foreach (Dictionary<string, object> item12 in list12)
						{
							BeamStructuralStirrupModel beamStructuralStirrupModel2 = new BeamStructuralStirrupModel();
							beamStructuralStirrupModel2.SpanIndex = (item12.ContainsKey("SpanIndex") ? Convert.ToInt32(item12["SpanIndex"]) : 0);
							object obj34;
							if (item12.ContainsKey("Diameter"))
							{
								object obj33 = item12["Diameter"];
								if (obj33 != null)
								{
									obj34 = obj33.ToString();
									if (obj34 != null)
									{
										goto IL_0a34;
									}
								}
								else
								{
									obj34 = null;
								}
								obj34 = "D6";
							}
							else
							{
								obj34 = "D6";
							}
							goto IL_0a34;
							IL_0ac1:
							object obj35;
							beamStructuralStirrupModel2.DistributionType = ((!Enum.TryParse<StirrupDistributionType>((string?)obj35, out var result6)) ? StirrupDistributionType.Files3Zone : result6);
							if (item12.ContainsKey("VerticalIndicesList"))
							{
								List<int> list13 = JsonConvert.DeserializeObject<List<int>>(item12["VerticalIndicesList"].ToString());
								if (list13 != null)
								{
									beamStructuralStirrupModel2.VerticalIndicesList = list13;
								}
							}
							if (item12.ContainsKey("HorizontalIndicesList"))
							{
								List<int> list14 = JsonConvert.DeserializeObject<List<int>>(item12["HorizontalIndicesList"].ToString());
								if (list14 != null)
								{
									beamStructuralStirrupModel2.HorizontalIndicesList = list14;
								}
							}
							if (!item12.ContainsKey("HDiameter"))
							{
								goto IL_0b0a;
							}
							object obj36 = item12["HDiameter"];
							object obj37;
							if (obj36 != null)
							{
								obj37 = obj36.ToString();
								if (obj37 != null)
								{
									goto IL_0c8c;
								}
							}
							else
							{
								obj37 = null;
							}
							obj37 = "D6";
							goto IL_0c8c;
							IL_0b76:
							if (item12.ContainsKey("DefinedPairs"))
							{
								List<int[]> list15 = JsonConvert.DeserializeObject<List<int[]>>(item12["DefinedPairs"].ToString());
								if (list15 != null)
								{
									foreach (int[] item13 in list15)
									{
										if (item13.Length >= 2)
										{
											beamStructuralStirrupModel2.TogglePair(item13[0], item13[1]);
										}
									}
								}
							}
							if (beamStructuralStirrupModel2.SpanIndex >= 0 && beamStructuralStirrupModel2.SpanIndex < beamGroupModelV2_1.Spans.Count)
							{
								beamGroupModelV2_1.StructuralStirrupList.Add(beamStructuralStirrupModel2);
							}
							continue;
							IL_0b64:
							if (!item12.ContainsKey("HorizontalIndicesString"))
							{
								goto IL_0b76;
							}
							object obj38 = item12["HorizontalIndicesString"];
							object obj39;
							if (obj38 != null)
							{
								obj39 = obj38.ToString();
								if (obj39 != null)
								{
									goto IL_0e15;
								}
							}
							else
							{
								obj39 = null;
							}
							obj39 = "";
							goto IL_0e15;
							IL_0a34:
							beamStructuralStirrupModel2.Diameter = (string)obj34;
							beamStructuralStirrupModel2.SpacingSupport = ((!item12.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(item12["SpacingSupport"]));
							beamStructuralStirrupModel2.SpacingCenter = ((!item12.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item12["SpacingCenter"]));
							if (item12.ContainsKey("DistributionType"))
							{
								object obj40 = item12["DistributionType"];
								if (obj40 != null)
								{
									obj35 = obj40.ToString();
									if (obj35 != null)
									{
										goto IL_0ac1;
									}
								}
								else
								{
									obj35 = null;
								}
								obj35 = "";
							}
							else
							{
								obj35 = "";
							}
							goto IL_0ac1;
							IL_0e15:
							beamStructuralStirrupModel2.HorizontalIndicesString = (string)obj39;
							goto IL_0b76;
							IL_0c8c:
							beamStructuralStirrupModel2.HDiameter = (string)obj37;
							goto IL_0b0a;
							IL_0de7:
							object obj41;
							beamStructuralStirrupModel2.VerticalIndicesString = (string)obj41;
							goto IL_0b64;
							IL_0b0a:
							if (item12.ContainsKey("HSpacing"))
							{
								try
								{
									beamStructuralStirrupModel2.HSpacing = Convert.ToDouble(item12["HSpacing"]);
								}
								catch
								{
								}
							}
							if (item12.ContainsKey("UseClosedStirrup"))
							{
								beamStructuralStirrupModel2.UseClosedStirrup = Convert.ToBoolean(item12["UseClosedStirrup"]);
							}
							if (item12.ContainsKey("SelectedHook") && !string.IsNullOrEmpty(item12["SelectedHook"]?.ToString()))
							{
								string v6TZEAj7IJd = item12["SelectedHook"].ToString();
								beamStructuralStirrupModel2.SelectedHookName = v6TZEAj7IJd;
								beamStructuralStirrupModel2.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == v6TZEAj7IJd);
							}
							if (item12.ContainsKey("HSelectedHook") && !string.IsNullOrEmpty(item12["HSelectedHook"]?.ToString()))
							{
								string jvVZEYlGKBF = item12["HSelectedHook"].ToString();
								beamStructuralStirrupModel2.HSelectedHookName = jvVZEYlGKBF;
								beamStructuralStirrupModel2.HSelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == jvVZEYlGKBF);
							}
							if (!item12.ContainsKey("VerticalIndicesString"))
							{
								goto IL_0b64;
							}
							object obj43 = item12["VerticalIndicesString"];
							if (obj43 != null)
							{
								obj41 = obj43.ToString();
								if (obj41 != null)
								{
									goto IL_0de7;
								}
							}
							else
							{
								obj41 = null;
							}
							obj41 = "";
							goto IL_0de7;
						}
					}
				}
			}
			jM4UxEaMSmm.RebarSets = beamGroupModelV2_1.RebarSets;
			jM4UxEaMSmm.StructuralStirrupList = beamGroupModelV2_1.StructuralStirrupList;
			if (idictionary_0.ContainsKey("SideBarMinHeight"))
			{
				SideBarMinHeight = Convert.ToDouble(idictionary_0["SideBarMinHeight"]);
			}
			if (idictionary_0.ContainsKey("SideBarDiameter"))
			{
				SideBarDiameter = Convert.ToInt32(idictionary_0["SideBarDiameter"]);
			}
			if (idictionary_0.ContainsKey("SideBarLayers"))
			{
				SideBarLayers = Convert.ToInt32(idictionary_0["SideBarLayers"]);
			}
			if (idictionary_0.ContainsKey("SideBarAnchor"))
			{
				SideBarAnchor = Convert.ToDouble(idictionary_0["SideBarAnchor"]);
			}
			if (idictionary_0.ContainsKey("SideBarContinuous"))
			{
				SideBarContinuous = Convert.ToBoolean(idictionary_0["SideBarContinuous"]);
			}
			if (!idictionary_0.ContainsKey("SideBarTieDiameter"))
			{
				goto IL_0498;
			}
			object obj44 = idictionary_0["SideBarTieDiameter"];
			object obj45;
			if (obj44 != null)
			{
				obj45 = obj44.ToString();
				if (obj45 != null)
				{
					goto IL_2713;
				}
			}
			else
			{
				obj45 = null;
			}
			obj45 = "D8";
			goto IL_2713;
			IL_2713:
			SideBarTieDiameter = (string)obj45;
			goto IL_0498;
			IL_0498:
			if (idictionary_0.ContainsKey("SideBarTieSpacing"))
			{
				SideBarTieSpacing = Convert.ToDouble(idictionary_0["SideBarTieSpacing"]);
			}
			UpdateCanvas();
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void s3DUecd77AO()
	{
		if (A1qUmoeWtJt != null)
		{
			SaveGroupConfig(A1qUmoeWtJt);
			System.Windows.MessageBox.Show("Da luu cau hinh cho beam " + A1qUmoeWtJt.Name + ".", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void bh4UeTXH1fU()
	{
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count <= 1)
		{
			return;
		}
		if (A1qUmoeWtJt != null)
		{
			int num = jM4UxEaMSmm.BeamGroups.IndexOf(A1qUmoeWtJt) - 1;
			if (num < 0)
			{
				num = jM4UxEaMSmm.BeamGroups.Count - 1;
			}
			BeamGroupModelV2 eW5Zoh3mHxv = jM4UxEaMSmm.BeamGroups[num];
			SelectedGroup = eW5Zoh3mHxv;
			BeamGroupTreeItemV2 beamGroupTreeItemV2 = BeamListItems.FirstOrDefault((BeamGroupTreeItemV2 x) => x.GroupIndex == eW5Zoh3mHxv.Index && x.ItemType == BeamListItemType.Group);
			if (beamGroupTreeItemV2 != null)
			{
				SelectedBeamListItem = beamGroupTreeItemV2;
			}
		}
		else
		{
			SelectedGroup = jM4UxEaMSmm.BeamGroups.Last();
		}
	}

	private void oAOUe3WNHJ4()
	{
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count <= 1)
		{
			return;
		}
		if (A1qUmoeWtJt == null)
		{
			SelectedGroup = jM4UxEaMSmm.BeamGroups.First();
			return;
		}
		int num = jM4UxEaMSmm.BeamGroups.IndexOf(A1qUmoeWtJt) + 1;
		if (num >= jM4UxEaMSmm.BeamGroups.Count)
		{
			num = 0;
		}
		BeamGroupModelV2 fCFZorgFXk0 = jM4UxEaMSmm.BeamGroups[num];
		SelectedGroup = fCFZorgFXk0;
		BeamGroupTreeItemV2 beamGroupTreeItemV2 = BeamListItems.FirstOrDefault((BeamGroupTreeItemV2 x) => x.GroupIndex == fCFZorgFXk0.Index && x.ItemType == BeamListItemType.Group);
		if (beamGroupTreeItemV2 != null)
		{
			SelectedBeamListItem = beamGroupTreeItemV2;
		}
	}

	private void od5UeZWaQsJ()
	{
		if (A1qUmoeWtJt == null)
		{
			return;
		}
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Luu cau hinh thep beam",
				Filter = "Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json",
				DefaultExt = ".beamcfg"
			};
			string text = A1qUmoeWtJt.Name;
			if (text == null)
			{
				text = "BeamConfig";
				if (text == null)
				{
					goto IL_0051;
				}
			}
			else if (text == null)
			{
				goto IL_0051;
			}
			goto IL_0057;
			IL_0057:
			saveFileDialog.FileName = text;
			Microsoft.Win32.SaveFileDialog saveFileDialog2 = saveFileDialog;
			if (saveFileDialog2.ShowDialog() != true)
			{
				return;
			}
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			if (A1qUmoeWtJt.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in A1qUmoeWtJt.RebarSets)
				{
					list.Add(new Dictionary<string, object>
					{
						["Type"] = rebarSet.Type.ToString(),
						["Diameter"] = rebarSet.Diameter ?? "",
						["Quantity"] = rebarSet.Quantity,
						["LayerIndex"] = rebarSet.LayerIndex,
						["StartSupportIndex"] = rebarSet.StartSupportIndex,
						["EndSupportIndex"] = rebarSet.EndSupportIndex,
						["AnchorLeft"] = rebarSet.AnchorLeft,
						["AnchorRight"] = rebarSet.AnchorRight,
						["AnchorXLeft"] = rebarSet.AnchorXLeft,
						["AnchorXRight"] = rebarSet.AnchorXRight,
						["IsAutoAnchor"] = rebarSet.IsAutoAnchor,
						["SpacingSupport"] = rebarSet.SpacingSupport,
						["SpacingCenter"] = rebarSet.SpacingCenter,
						["StirrupDist"] = rebarSet.StirrupDist.ToString(),
						["SectionIndex"] = rebarSet.SectionIndex ?? ""
					});
				}
			}
			List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
			if (A1qUmoeWtJt.StructuralStirrupList != null)
			{
				using IEnumerator<BeamStructuralStirrupModel> enumerator2 = A1qUmoeWtJt.StructuralStirrupList.GetEnumerator();
				List<int[]> value;
				object obj;
				BeamStructuralStirrupModel current2;
				for (; enumerator2.MoveNext(); value = (List<int[]>)obj, list2.Add(new Dictionary<string, object>
				{
					["SpanIndex"] = current2.SpanIndex,
					["Diameter"] = current2.Diameter ?? "",
					["SpacingSupport"] = current2.SpacingSupport,
					["SpacingCenter"] = current2.SpacingCenter,
					["DistributionType"] = current2.DistributionType.ToString(),
					["DefinedPairs"] = value,
					["VerticalIndicesList"] = current2.VerticalIndicesList ?? new List<int>(),
					["HDiameter"] = current2.HDiameter ?? "D6",
					["HSpacing"] = current2.HSpacing
				}))
				{
					current2 = enumerator2.Current;
					List<Tuple<int, int>> definedPairs = current2.DefinedPairs;
					if (definedPairs == null)
					{
						obj = null;
					}
					else
					{
						obj = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
						if (obj != null)
						{
							continue;
						}
					}
					obj = new List<int[]>();
				}
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["BeamMark"] = A1qUmoeWtJt.Name ?? "",
				["SpanCount"] = A1qUmoeWtJt.Spans?.Count ?? 0,
				["BeamWidth"] = A1qUmoeWtJt.BeamWidth,
				["BeamHeight"] = A1qUmoeWtJt.BeamHeight,
				["Cover"] = jM4UxEaMSmm?.Cover ?? 25.0,
				["RebarSets"] = list,
				["StructuralStirrups"] = list2
			});
			File.WriteAllText(saveFileDialog2.FileName, contents);
			System.Windows.MessageBox.Show("Da luu cau hinh ra file:\n" + saveFileDialog2.FileName, "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
			IL_0051:
			text = "";
			goto IL_0057;
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi luu file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void B7TUePP4HNS()
	{
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			System.Windows.MessageBox.Show("Khong co group beam nao de luu.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Luu cau hinh all beam",
				Filter = "Beam Config File (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json",
				DefaultExt = ".beamcfg",
				FileName = "AllBeamConfigs"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
				if (beamGroup.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in beamGroup.RebarSets)
					{
						list2.Add(new Dictionary<string, object>
						{
							["Type"] = rebarSet.Type.ToString(),
							["Diameter"] = rebarSet.Diameter ?? "",
							["Quantity"] = rebarSet.Quantity,
							["LayerIndex"] = rebarSet.LayerIndex,
							["StartSupportIndex"] = rebarSet.StartSupportIndex,
							["EndSupportIndex"] = rebarSet.EndSupportIndex,
							["AnchorLeft"] = rebarSet.AnchorLeft,
							["AnchorRight"] = rebarSet.AnchorRight,
							["AnchorXLeft"] = rebarSet.AnchorXLeft,
							["AnchorXRight"] = rebarSet.AnchorXRight,
							["IsAutoAnchor"] = rebarSet.IsAutoAnchor,
							["SpacingSupport"] = rebarSet.SpacingSupport,
							["SpacingCenter"] = rebarSet.SpacingCenter,
							["StirrupDist"] = rebarSet.StirrupDist.ToString(),
							["SectionIndex"] = rebarSet.SectionIndex ?? ""
						});
					}
				}
				List<Dictionary<string, object>> list3 = new List<Dictionary<string, object>>();
				if (beamGroup.StructuralStirrupList != null)
				{
					using IEnumerator<BeamStructuralStirrupModel> enumerator3 = beamGroup.StructuralStirrupList.GetEnumerator();
					List<int[]> value;
					object obj;
					BeamStructuralStirrupModel current3;
					for (; enumerator3.MoveNext(); value = (List<int[]>)obj, list3.Add(new Dictionary<string, object>
					{
						["SpanIndex"] = current3.SpanIndex,
						["Diameter"] = current3.Diameter ?? "",
						["SpacingSupport"] = current3.SpacingSupport,
						["SpacingCenter"] = current3.SpacingCenter,
						["DistributionType"] = current3.DistributionType.ToString(),
						["DefinedPairs"] = value,
						["VerticalIndicesList"] = current3.VerticalIndicesList ?? new List<int>(),
						["HDiameter"] = current3.HDiameter ?? "D6",
						["HSpacing"] = current3.HSpacing
					}))
					{
						current3 = enumerator3.Current;
						List<Tuple<int, int>> definedPairs = current3.DefinedPairs;
						if (definedPairs != null)
						{
							obj = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
							if (obj != null)
							{
								continue;
							}
						}
						else
						{
							obj = null;
						}
						obj = new List<int[]>();
					}
				}
				list.Add(new Dictionary<string, object>
				{
					["GroupIndex"] = beamGroup.Index,
					["BeamMark"] = beamGroup.Name ?? "",
					["SpanCount"] = beamGroup.Spans?.Count ?? 0,
					["BeamWidth"] = beamGroup.BeamWidth,
					["BeamHeight"] = beamGroup.BeamHeight,
					["Cover"] = beamGroup.Cover,
					["RebarSets"] = list2,
					["StructuralStirrups"] = list3
				});
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["TotalGroups"] = list.Count,
				["Groups"] = list
			});
			File.WriteAllText(saveFileDialog.FileName, contents);
			System.Windows.MessageBox.Show($"Da luu cau hinh {list.Count} group beam ra file:\n{saveFileDialog.FileName}", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi luu file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void kHnUeRp0NSJ()
	{
		if (A1qUmoeWtJt == null)
		{
			return;
		}
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Tai cau hinh thep beam",
				Filter = "Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".beamcfg"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(openFileDialog.FileName));
			if (dictionary == null || dictionary.Count == 0)
			{
				System.Windows.MessageBox.Show("Khong the doc file cau hinh.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			Dictionary<string, object> dictionary2 = null;
			bool flag;
			if (flag = dictionary.ContainsKey("Groups"))
			{
				List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
				if (list != null)
				{
					dictionary2 = list.FirstOrDefault((Dictionary<string, object> dictionary_0) => dictionary_0.ContainsKey("BeamMark") && dictionary_0["BeamMark"]?.ToString() == A1qUmoeWtJt.Name);
					if (dictionary2 == null)
					{
						dictionary2 = list.FirstOrDefault((Dictionary<string, object> dictionary_0) => dictionary_0.ContainsKey("GroupIndex") && Convert.ToInt32(dictionary_0["GroupIndex"]) == A1qUmoeWtJt.Index);
					}
					if (dictionary2 == null)
					{
						List<string> values = list.Select((Dictionary<string, object> g) => g.ContainsKey("BeamMark") ? g["BeamMark"]?.ToString() : "?").ToList();
						System.Windows.MessageBox.Show("Khong tim thay beam '" + A1qUmoeWtJt.Name + "' trong file.\n\nCac beam co trong file:\n" + string.Join(", ", values), "Khong tim thay", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						return;
					}
				}
			}
			else
			{
				dictionary2 = new Dictionary<string, object>();
				foreach (KeyValuePair<string, JsonElement> item in dictionary)
				{
					dictionary2[item.Key] = item.Value;
				}
			}
			if (dictionary2 == null)
			{
				System.Windows.MessageBox.Show("Khong the doc du lieu tu file.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			int num = 0;
			if (dictionary2.ContainsKey("SpanCount"))
			{
				try
				{
					num = Convert.ToInt32(dictionary2["SpanCount"].ToString());
				}
				catch
				{
				}
			}
			if (num != A1qUmoeWtJt.Spans?.Count && System.Windows.MessageBox.Show($"So span trong file ({num}) khac voi beam hien tai ({A1qUmoeWtJt.Spans?.Count}).\nBan co muon tiep tuc load khong?", "Canh bao", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			A1qUmoeWtJt.RebarSets.Clear();
			if (dictionary2.ContainsKey("RebarSets"))
			{
				List<Dictionary<string, object>> list2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["RebarSets"].ToString());
				if (list2 != null)
				{
					using List<Dictionary<string, object>>.Enumerator enumerator2 = list2.GetEnumerator();
					RebarSetModel rebarSetModel;
					object obj8;
					for (; enumerator2.MoveNext(); rebarSetModel.SectionIndex = (string)obj8, A1qUmoeWtJt.RebarSets.Add(rebarSetModel))
					{
						Dictionary<string, object> current2 = enumerator2.Current;
						rebarSetModel = new RebarSetModel();
						object obj3;
						if (current2.ContainsKey("Type"))
						{
							object obj2 = current2["Type"];
							if (obj2 != null)
							{
								obj3 = obj2.ToString();
								if (obj3 != null)
								{
									goto IL_0166;
								}
							}
							else
							{
								obj3 = null;
							}
							obj3 = "";
						}
						else
						{
							obj3 = "";
						}
						goto IL_0166;
						IL_0191:
						object obj4;
						rebarSetModel.Diameter = (string)obj4;
						rebarSetModel.Quantity = ((!current2.ContainsKey("Quantity")) ? 2 : Convert.ToInt32(current2["Quantity"]));
						rebarSetModel.LayerIndex = ((!current2.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(current2["LayerIndex"]));
						rebarSetModel.StartSupportIndex = (current2.ContainsKey("StartSupportIndex") ? Convert.ToInt32(current2["StartSupportIndex"]) : 0);
						rebarSetModel.EndSupportIndex = (current2.ContainsKey("EndSupportIndex") ? Convert.ToInt32(current2["EndSupportIndex"]) : 0);
						rebarSetModel.AnchorLeft = (current2.ContainsKey("AnchorLeft") ? Convert.ToDouble(current2["AnchorLeft"]) : 0.0);
						rebarSetModel.AnchorRight = ((!current2.ContainsKey("AnchorRight")) ? 0.0 : Convert.ToDouble(current2["AnchorRight"]));
						rebarSetModel.AnchorXLeft = (current2.ContainsKey("AnchorXLeft") ? Convert.ToDouble(current2["AnchorXLeft"]) : 0.0);
						rebarSetModel.AnchorXRight = ((!current2.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(current2["AnchorXRight"]));
						rebarSetModel.IsAutoAnchor = !current2.ContainsKey("IsAutoAnchor") || Convert.ToBoolean(current2["IsAutoAnchor"]);
						rebarSetModel.SpacingSupport = (current2.ContainsKey("SpacingSupport") ? Convert.ToDouble(current2["SpacingSupport"]) : 100.0);
						rebarSetModel.SpacingCenter = ((!current2.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(current2["SpacingCenter"]));
						object obj6;
						if (current2.ContainsKey("StirrupDist"))
						{
							object obj5 = current2["StirrupDist"];
							if (obj5 == null)
							{
								obj6 = null;
							}
							else
							{
								obj6 = obj5.ToString();
								if (obj6 != null)
								{
									goto IL_0361;
								}
							}
							obj6 = "";
						}
						else
						{
							obj6 = "";
						}
						goto IL_0361;
						IL_0166:
						rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj3, out var result) ? result : BeamRebarType.TopMain);
						if (!current2.ContainsKey("Diameter"))
						{
							obj4 = "";
						}
						else
						{
							object obj7 = current2["Diameter"];
							if (obj7 != null)
							{
								obj4 = obj7.ToString();
								if (obj4 != null)
								{
									goto IL_0191;
								}
							}
							else
							{
								obj4 = null;
							}
							obj4 = "";
						}
						goto IL_0191;
						IL_0361:
						rebarSetModel.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj6, out var result2)) ? StirrupDistributionType.Files3Zone : result2);
						if (!current2.ContainsKey("SectionIndex"))
						{
							obj8 = "";
							continue;
						}
						object obj9 = current2["SectionIndex"];
						if (obj9 != null)
						{
							obj8 = obj9.ToString();
							if (obj8 != null)
							{
								continue;
							}
						}
						else
						{
							obj8 = null;
						}
						obj8 = "";
					}
				}
			}
			A1qUmoeWtJt.StructuralStirrupList.Clear();
			if (dictionary2.ContainsKey("StructuralStirrups"))
			{
				List<Dictionary<string, object>> list3 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["StructuralStirrups"].ToString());
				if (list3 != null)
				{
					foreach (Dictionary<string, object> item2 in list3)
					{
						BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel();
						beamStructuralStirrupModel.SpanIndex = (item2.ContainsKey("SpanIndex") ? Convert.ToInt32(item2["SpanIndex"]) : 0);
						object obj11;
						if (item2.ContainsKey("Diameter"))
						{
							object obj10 = item2["Diameter"];
							if (obj10 != null)
							{
								obj11 = obj10.ToString();
								if (obj11 != null)
								{
									goto IL_0750;
								}
							}
							else
							{
								obj11 = null;
							}
							obj11 = "D6";
						}
						else
						{
							obj11 = "D6";
						}
						goto IL_0750;
						IL_07d4:
						object obj12;
						beamStructuralStirrupModel.DistributionType = (Enum.TryParse<StirrupDistributionType>((string?)obj12, out var result3) ? result3 : StirrupDistributionType.Files3Zone);
						if (item2.ContainsKey("VerticalIndicesList"))
						{
							List<int> list4 = JsonConvert.DeserializeObject<List<int>>(item2["VerticalIndicesList"].ToString());
							if (list4 != null)
							{
								beamStructuralStirrupModel.VerticalIndicesList = list4;
							}
						}
						if (item2.ContainsKey("HorizontalIndicesList"))
						{
							List<int> list5 = JsonConvert.DeserializeObject<List<int>>(item2["HorizontalIndicesList"].ToString());
							if (list5 != null)
							{
								beamStructuralStirrupModel.HorizontalIndicesList = list5;
							}
						}
						object obj14;
						if (item2.ContainsKey("HDiameter"))
						{
							object obj13 = item2["HDiameter"];
							if (obj13 == null)
							{
								obj14 = null;
							}
							else
							{
								obj14 = obj13.ToString();
								if (obj14 != null)
								{
									goto IL_085a;
								}
							}
							obj14 = "D6";
							goto IL_085a;
						}
						goto IL_085f;
						IL_08fe:
						if (item2.ContainsKey("DefinedPairs"))
						{
							List<int[]> list6 = JsonConvert.DeserializeObject<List<int[]>>(item2["DefinedPairs"].ToString());
							if (list6 != null)
							{
								foreach (int[] item3 in list6)
								{
									if (item3.Length >= 2)
									{
										beamStructuralStirrupModel.TogglePair(item3[0], item3[1]);
									}
								}
							}
						}
						A1qUmoeWtJt.StructuralStirrupList.Add(beamStructuralStirrupModel);
						continue;
						IL_08ca:
						object obj16;
						if (item2.ContainsKey("HorizontalIndicesString"))
						{
							object obj15 = item2["HorizontalIndicesString"];
							if (obj15 != null)
							{
								obj16 = obj15.ToString();
								if (obj16 != null)
								{
									goto IL_08f9;
								}
							}
							else
							{
								obj16 = null;
							}
							obj16 = "";
							goto IL_08f9;
						}
						goto IL_08fe;
						IL_0750:
						beamStructuralStirrupModel.Diameter = (string)obj11;
						beamStructuralStirrupModel.SpacingSupport = (item2.ContainsKey("SpacingSupport") ? Convert.ToDouble(item2["SpacingSupport"]) : 100.0);
						beamStructuralStirrupModel.SpacingCenter = ((!item2.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item2["SpacingCenter"]));
						if (item2.ContainsKey("DistributionType"))
						{
							object obj17 = item2["DistributionType"];
							if (obj17 != null)
							{
								obj12 = obj17.ToString();
								if (obj12 != null)
								{
									goto IL_07d4;
								}
							}
							else
							{
								obj12 = null;
							}
							obj12 = "";
						}
						else
						{
							obj12 = "";
						}
						goto IL_07d4;
						IL_08f9:
						beamStructuralStirrupModel.HorizontalIndicesString = (string)obj16;
						goto IL_08fe;
						IL_085a:
						beamStructuralStirrupModel.HDiameter = (string)obj14;
						goto IL_085f;
						IL_08c5:
						object obj18;
						beamStructuralStirrupModel.VerticalIndicesString = (string)obj18;
						goto IL_08ca;
						IL_085f:
						if (item2.ContainsKey("HSpacing"))
						{
							try
							{
								beamStructuralStirrupModel.HSpacing = Convert.ToDouble(item2["HSpacing"]);
							}
							catch
							{
							}
						}
						if (item2.ContainsKey("UseClosedStirrup"))
						{
							beamStructuralStirrupModel.UseClosedStirrup = Convert.ToBoolean(item2["UseClosedStirrup"]);
						}
						if (item2.ContainsKey("VerticalIndicesString"))
						{
							object obj20 = item2["VerticalIndicesString"];
							if (obj20 == null)
							{
								obj18 = null;
							}
							else
							{
								obj18 = obj20.ToString();
								if (obj18 != null)
								{
									goto IL_08c5;
								}
							}
							obj18 = "";
							goto IL_08c5;
						}
						goto IL_08ca;
					}
				}
			}
			jM4UxEaMSmm.RebarSets = A1qUmoeWtJt.RebarSets;
			jM4UxEaMSmm.StructuralStirrupList = A1qUmoeWtJt.StructuralStirrupList;
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			string value = ((!flag) ? "" : " (file da beam)");
			System.Windows.MessageBox.Show($"Da tai cau hinh tu file{value}:\n{openFileDialog.FileName}\n\nThep chu: {A1qUmoeWtJt.RebarSets.Count} loai\nStirrup structural: {A1qUmoeWtJt.StructuralStirrupList.Count} span", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi tai file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void lgBUeJUX7Aw()
	{
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			return;
		}
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Tai cau hinh all beam",
				Filter = "Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".beamcfg"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(openFileDialog.FileName));
			if (dictionary == null || !dictionary.ContainsKey("Groups"))
			{
				System.Windows.MessageBox.Show("File khong dung dinh dang da beam.\nSu dung 'Tai file' de load file don beam.", "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
			if (list != null && list.Count != 0)
			{
				int num = 0;
				int num2 = 0;
				foreach (BeamGroupModelV2 wYLZo0gT4Xr in jM4UxEaMSmm.BeamGroups)
				{
					Dictionary<string, object> dictionary2 = list.FirstOrDefault((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && g["BeamMark"]?.ToString() == wYLZo0gT4Xr.Name);
					if (dictionary2 == null)
					{
						continue;
					}
					num2++;
					wYLZo0gT4Xr.RebarSets.Clear();
					if (dictionary2.ContainsKey("RebarSets"))
					{
						List<Dictionary<string, object>> list2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["RebarSets"].ToString());
						if (list2 != null && list2.Count > 0)
						{
							using (List<Dictionary<string, object>>.Enumerator enumerator2 = list2.GetEnumerator())
							{
								RebarSetModel rebarSetModel;
								object obj6;
								for (; enumerator2.MoveNext(); rebarSetModel.SectionIndex = (string)obj6, wYLZo0gT4Xr.RebarSets.Add(rebarSetModel))
								{
									Dictionary<string, object> current = enumerator2.Current;
									rebarSetModel = new RebarSetModel();
									object obj2;
									if (current.ContainsKey("Type"))
									{
										object obj = current["Type"];
										if (obj == null)
										{
											obj2 = null;
										}
										else
										{
											obj2 = obj.ToString();
											if (obj2 != null)
											{
												goto IL_05ed;
											}
										}
										obj2 = "";
									}
									else
									{
										obj2 = "";
									}
									goto IL_05ed;
									IL_05ed:
									rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj2, out var result) ? result : BeamRebarType.TopMain);
									object obj4;
									if (current.ContainsKey("Diameter"))
									{
										object obj3 = current["Diameter"];
										if (obj3 != null)
										{
											obj4 = obj3.ToString();
											if (obj4 != null)
											{
												goto IL_0635;
											}
										}
										else
										{
											obj4 = null;
										}
										obj4 = "";
									}
									else
									{
										obj4 = "";
									}
									goto IL_0635;
									IL_0813:
									object obj5;
									rebarSetModel.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj5, out var result2)) ? StirrupDistributionType.Files3Zone : result2);
									if (!current.ContainsKey("SectionIndex"))
									{
										obj6 = "";
										continue;
									}
									object obj7 = current["SectionIndex"];
									if (obj7 == null)
									{
										obj6 = null;
									}
									else
									{
										obj6 = obj7.ToString();
										if (obj6 != null)
										{
											continue;
										}
									}
									obj6 = "";
									continue;
									IL_0635:
									rebarSetModel.Diameter = (string)obj4;
									rebarSetModel.Quantity = ((!current.ContainsKey("Quantity")) ? 2 : Convert.ToInt32(current["Quantity"]));
									rebarSetModel.LayerIndex = ((!current.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(current["LayerIndex"]));
									rebarSetModel.StartSupportIndex = (current.ContainsKey("StartSupportIndex") ? Convert.ToInt32(current["StartSupportIndex"]) : 0);
									rebarSetModel.EndSupportIndex = (current.ContainsKey("EndSupportIndex") ? Convert.ToInt32(current["EndSupportIndex"]) : 0);
									rebarSetModel.AnchorLeft = (current.ContainsKey("AnchorLeft") ? Convert.ToDouble(current["AnchorLeft"]) : 0.0);
									rebarSetModel.AnchorRight = (current.ContainsKey("AnchorRight") ? Convert.ToDouble(current["AnchorRight"]) : 0.0);
									rebarSetModel.AnchorXLeft = (current.ContainsKey("AnchorXLeft") ? Convert.ToDouble(current["AnchorXLeft"]) : 0.0);
									rebarSetModel.AnchorXRight = ((!current.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(current["AnchorXRight"]));
									rebarSetModel.IsAutoAnchor = !current.ContainsKey("IsAutoAnchor") || Convert.ToBoolean(current["IsAutoAnchor"]);
									rebarSetModel.SpacingSupport = (current.ContainsKey("SpacingSupport") ? Convert.ToDouble(current["SpacingSupport"]) : 100.0);
									rebarSetModel.SpacingCenter = ((!current.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(current["SpacingCenter"]));
									if (current.ContainsKey("StirrupDist"))
									{
										object obj8 = current["StirrupDist"];
										if (obj8 != null)
										{
											obj5 = obj8.ToString();
											if (obj5 != null)
											{
												goto IL_0813;
											}
										}
										else
										{
											obj5 = null;
										}
										obj5 = "";
									}
									else
									{
										obj5 = "";
									}
									goto IL_0813;
								}
							}
							num++;
						}
					}
					wYLZo0gT4Xr.StructuralStirrupList.Clear();
					if (!dictionary2.ContainsKey("StructuralStirrups"))
					{
						continue;
					}
					List<Dictionary<string, object>> list3 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["StructuralStirrups"].ToString());
					if (list3 == null)
					{
						continue;
					}
					foreach (Dictionary<string, object> item in list3)
					{
						BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel();
						beamStructuralStirrupModel.SpanIndex = (item.ContainsKey("SpanIndex") ? Convert.ToInt32(item["SpanIndex"]) : 0);
						object obj9;
						if (!item.ContainsKey("Diameter"))
						{
							obj9 = "D6";
						}
						else
						{
							object obj10 = item["Diameter"];
							if (obj10 == null)
							{
								obj9 = null;
							}
							else
							{
								obj9 = obj10.ToString();
								if (obj9 != null)
								{
									goto IL_0215;
								}
							}
							obj9 = "D6";
						}
						goto IL_0215;
						IL_02f2:
						if (item.ContainsKey("HSpacing"))
						{
							try
							{
								beamStructuralStirrupModel.HSpacing = Convert.ToDouble(item["HSpacing"]);
							}
							catch
							{
							}
						}
						if (item.ContainsKey("UseClosedStirrup"))
						{
							beamStructuralStirrupModel.UseClosedStirrup = Convert.ToBoolean(item["UseClosedStirrup"]);
						}
						if (!item.ContainsKey("VerticalIndicesString"))
						{
							goto IL_0328;
						}
						object obj12 = item["VerticalIndicesString"];
						object obj13;
						if (obj12 == null)
						{
							obj13 = null;
						}
						else
						{
							obj13 = obj12.ToString();
							if (obj13 != null)
							{
								goto IL_04bf;
							}
						}
						obj13 = "";
						goto IL_04bf;
						IL_033a:
						if (item.ContainsKey("DefinedPairs"))
						{
							List<int[]> list4 = JsonConvert.DeserializeObject<List<int[]>>(item["DefinedPairs"].ToString());
							if (list4 != null)
							{
								foreach (int[] item2 in list4)
								{
									if (item2.Length >= 2)
									{
										beamStructuralStirrupModel.TogglePair(item2[0], item2[1]);
									}
								}
							}
						}
						wYLZo0gT4Xr.StructuralStirrupList.Add(beamStructuralStirrupModel);
						continue;
						IL_0328:
						if (!item.ContainsKey("HorizontalIndicesString"))
						{
							goto IL_033a;
						}
						object obj14 = item["HorizontalIndicesString"];
						object obj15;
						if (obj14 == null)
						{
							obj15 = null;
						}
						else
						{
							obj15 = obj14.ToString();
							if (obj15 != null)
							{
								goto IL_0441;
							}
						}
						obj15 = "";
						goto IL_0441;
						IL_0215:
						beamStructuralStirrupModel.Diameter = (string)obj9;
						beamStructuralStirrupModel.SpacingSupport = (item.ContainsKey("SpacingSupport") ? Convert.ToDouble(item["SpacingSupport"]) : 100.0);
						beamStructuralStirrupModel.SpacingCenter = (item.ContainsKey("SpacingCenter") ? Convert.ToDouble(item["SpacingCenter"]) : 200.0);
						object obj17;
						if (item.ContainsKey("DistributionType"))
						{
							object obj16 = item["DistributionType"];
							if (obj16 == null)
							{
								obj17 = null;
							}
							else
							{
								obj17 = obj16.ToString();
								if (obj17 != null)
								{
									goto IL_028d;
								}
							}
							obj17 = "";
						}
						else
						{
							obj17 = "";
						}
						goto IL_028d;
						IL_0441:
						beamStructuralStirrupModel.HorizontalIndicesString = (string)obj15;
						goto IL_033a;
						IL_028d:
						beamStructuralStirrupModel.DistributionType = (Enum.TryParse<StirrupDistributionType>((string?)obj17, out var result3) ? result3 : StirrupDistributionType.Files3Zone);
						if (item.ContainsKey("VerticalIndicesList"))
						{
							List<int> list5 = JsonConvert.DeserializeObject<List<int>>(item["VerticalIndicesList"].ToString());
							if (list5 != null)
							{
								beamStructuralStirrupModel.VerticalIndicesList = list5;
							}
						}
						if (item.ContainsKey("HorizontalIndicesList"))
						{
							List<int> list6 = JsonConvert.DeserializeObject<List<int>>(item["HorizontalIndicesList"].ToString());
							if (list6 != null)
							{
								beamStructuralStirrupModel.HorizontalIndicesList = list6;
							}
						}
						if (!item.ContainsKey("HDiameter"))
						{
							goto IL_02f2;
						}
						object obj18 = item["HDiameter"];
						object obj19;
						if (obj18 != null)
						{
							obj19 = obj18.ToString();
							if (obj19 != null)
							{
								goto IL_03b3;
							}
						}
						else
						{
							obj19 = null;
						}
						obj19 = "D6";
						goto IL_03b3;
						IL_03b3:
						beamStructuralStirrupModel.HDiameter = (string)obj19;
						goto IL_02f2;
						IL_04bf:
						beamStructuralStirrupModel.VerticalIndicesString = (string)obj13;
						goto IL_0328;
					}
				}
				if (A1qUmoeWtJt != null)
				{
					jM4UxEaMSmm.RebarSets = A1qUmoeWtJt.RebarSets;
					jM4UxEaMSmm.StructuralStirrupList = A1qUmoeWtJt.StructuralStirrupList;
					RefreshRebarList();
					UpdateCanvas();
				}
				PopulateBeamListItems();
				System.Windows.MessageBox.Show($"Da tai cau hinh tu file:\n{openFileDialog.FileName}\n\nKhop: {num2}/{jM4UxEaMSmm.BeamGroups.Count} beam\nCo du lieu: {num} beam", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay du lieu trong file.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi tai file: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void GtBUeDOLlfa()
	{
		if (A1qUmoeWtJt == null)
		{
			return;
		}
		SaveGroupConfig(A1qUmoeWtJt);
		List<BeamGroupTreeItemV2> list = BeamListItems.Where((BeamGroupTreeItemV2 beamGroupTreeItemV2_1) => beamGroupTreeItemV2_1.IsSelected && beamGroupTreeItemV2_1.ItemType == BeamListItemType.Group && beamGroupTreeItemV2_1.GroupIndex != A1qUmoeWtJt.Index).ToList();
		if (list.Count != 0)
		{
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData = new BeamDetailingSettingsStorage.BeamConfigData
			{
				SpanCount = A1qUmoeWtJt.Spans.Count,
				RebarSets = A1qUmoeWtJt.RebarSets.ToList(),
				StructuralStirrups = A1qUmoeWtJt.StructuralStirrupList.ToList()
			};
			string string_ = JsonSerializerHelper.McUnYeWLV6q(beamConfigData);
			int num = 0;
			foreach (BeamGroupTreeItemV2 kk4ZofbtJm7 in list)
			{
				BeamGroupModelV2 beamGroupModelV2 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 g) => g.Index == kk4ZofbtJm7.GroupIndex);
				if (beamGroupModelV2 == null || beamGroupModelV2.Spans.Count != beamConfigData.SpanCount)
				{
					continue;
				}
				BeamDetailingSettingsStorage.BeamConfigData beamConfigData2 = JsonSerializerHelper.cGBnYC0I6N9<BeamDetailingSettingsStorage.BeamConfigData>(string_);
				beamGroupModelV2.RebarSets.Clear();
				if (beamConfigData2.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in beamConfigData2.RebarSets)
					{
						beamGroupModelV2.RebarSets.Add(rebarSet);
					}
				}
				beamGroupModelV2.StructuralStirrupList.Clear();
				if (beamConfigData2.StructuralStirrups != null)
				{
					foreach (BeamStructuralStirrupModel structuralStirrup in beamConfigData2.StructuralStirrups)
					{
						beamGroupModelV2.StructuralStirrupList.Add(structuralStirrup);
					}
				}
				SaveGroupConfig(beamGroupModelV2);
				PvOUMwpTxa5(kk4ZofbtJm7, beamGroupModelV2.RebarSets, beamGroupModelV2.StructuralStirrupList);
				num++;
			}
			System.Windows.MessageBox.Show($"Da ap dung cau hinh cho {num} beam.");
		}
		else
		{
			System.Windows.MessageBox.Show("Vui long select cac beam dich trong danh sach (su dung Ctrl hoac Shift de select nhieu).");
		}
	}

	private void jJgUebEkVtZ(IList<Rebar> ilist_1)
	{
		if (ilist_1 == null || ilist_1.Count == 0 || hGhUxgniLsZ == null)
		{
			return;
		}
		foreach (View3D item in (from View3D v in new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(View3D))
			where !v.IsTemplate
			select v).ToList())
		{
			try
			{
				if (item.DetailLevel != ViewDetailLevel.Fine)
				{
					item.DetailLevel = ViewDetailLevel.Fine;
				}
				foreach (Rebar item2 in ilist_1)
				{
					if (!item2.IsUnobscuredInView(item))
					{
						item2.SetUnobscuredInView(item, unobscured: true);
					}
					Type type = item2.GetType();
					MethodInfo method = type.GetMethod("SetSolidInView", new Type[2]
					{
						typeof(View3D),
						typeof(bool)
					});
					if (method != null)
					{
						MethodInfo method2 = type.GetMethod("IsSolidInView", new Type[1] { typeof(View3D) });
						bool flag = false;
						if (method2 != null)
						{
							flag = (bool)method2.Invoke(item2, new object[1] { item });
						}
						if (!flag)
						{
							method.Invoke(item2, new object[2] { item, true });
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void DXrUev9mcSQ()
	{
		if (SectionViews != null && SectionViews.Count != 0)
		{
			int num = SectionViews.IndexOf(SelectedSectionView);
			if (num > 0)
			{
				SelectedSectionView = SectionViews[num - 1];
			}
		}
	}

	private void IE5UeBcxsAt()
	{
		if (SectionViews != null && SectionViews.Count != 0)
		{
			int num = SectionViews.IndexOf(SelectedSectionView);
			if (num >= 0 && num < SectionViews.Count - 1)
			{
				SelectedSectionView = SectionViews[num + 1];
			}
		}
	}

	private void tJ7UeGXKf4L(object sender, PropertyChangedEventArgs e)
	{
		if (EpFUxl7VsXu)
		{
			return;
		}
		if (sender is BeamStructuralStirrupModel beamStructuralStirrupModel && (e.PropertyName == "Diameter" || e.PropertyName == "SelectedHook" || e.PropertyName == "UseClosedStirrup" || e.PropertyName == "HDiameter" || e.PropertyName == "HSelectedHook" || e.PropertyName == "HSpacing"))
		{
			EpFUxl7VsXu = true;
			try
			{
				if (e.PropertyName == "UseClosedStirrup")
				{
					beamStructuralStirrupModel.SelectedHook = (beamStructuralStirrupModel.UseClosedStirrup ? (SelectedClosedStirrupHook ?? beamStructuralStirrupModel.SelectedHook) : (SelectedOpenStirrupHook ?? beamStructuralStirrupModel.SelectedHook));
				}
				foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
				{
					if (structuralStirrup == beamStructuralStirrupModel)
					{
						continue;
					}
					if (!(e.PropertyName == "Diameter"))
					{
						if (!(e.PropertyName == "SelectedHook"))
						{
							if (!(e.PropertyName == "UseClosedStirrup"))
							{
								if (!(e.PropertyName == "HDiameter"))
								{
									if (!(e.PropertyName == "HSelectedHook"))
									{
										if (e.PropertyName == "HSpacing")
										{
											structuralStirrup.HSpacing = beamStructuralStirrupModel.HSpacing;
										}
									}
									else
									{
										structuralStirrup.HSelectedHook = beamStructuralStirrupModel.HSelectedHook;
									}
								}
								else
								{
									structuralStirrup.HDiameter = beamStructuralStirrupModel.HDiameter;
								}
							}
							else
							{
								structuralStirrup.UseClosedStirrup = beamStructuralStirrupModel.UseClosedStirrup;
								structuralStirrup.SelectedHook = ((!beamStructuralStirrupModel.UseClosedStirrup) ? (SelectedOpenStirrupHook ?? beamStructuralStirrupModel.SelectedHook) : (SelectedClosedStirrupHook ?? beamStructuralStirrupModel.SelectedHook));
							}
						}
						else
						{
							structuralStirrup.SelectedHook = beamStructuralStirrupModel.SelectedHook;
						}
					}
					else
					{
						structuralStirrup.Diameter = beamStructuralStirrupModel.Diameter;
					}
				}
			}
			finally
			{
				EpFUxl7VsXu = false;
			}
		}
		if (e.PropertyName == "VerticalIndicesString" || e.PropertyName == "HorizontalIndicesString" || e.PropertyName == "UseClosedStirrup")
		{
			FbRUlitQF4q();
			OnPropertyChanged("CurrentSectionLines");
		}
	}

	private List<BeamStructuralStirrupModel> iVHUehEAkEl(object object_4)
	{
		List<BeamStructuralStirrupModel> list = new List<BeamStructuralStirrupModel>();
		if (object_4 is IList { Count: >0 } list2)
		{
			foreach (object item2 in list2)
			{
				if (item2 is BeamStructuralStirrupModel item)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count == 0 && SelectedStructuralStirrup != null)
		{
			list.Add(SelectedStructuralStirrup);
		}
		return list;
	}

	private void kpuUewxHlQG(object object_4)
	{
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamStructuralStirrupModel item in list)
		{
			item.ClearPairs();
			item.VerticalIndicesString = "";
			item.HorizontalIndicesString = "";
		}
		OnPropertyChanged("StructuralStirrupList");
		FbRUlitQF4q();
	}

	private void UluUeQvmrIJ(object object_4)
	{
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamStructuralStirrupModel item in list)
		{
			item.ClearPairs();
			item.VerticalIndicesString = "";
		}
		OnPropertyChanged("StructuralStirrupList");
		FbRUlitQF4q();
	}

	private void r6qUe6vQvJH(object object_4)
	{
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamStructuralStirrupModel item in list)
		{
			item.HorizontalIndicesString = "";
		}
		OnPropertyChanged("StructuralStirrupList");
		FbRUlitQF4q();
	}

	private void EbwUerqHoHG(object object_4)
	{
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel != null)
		{
			foreach (BeamStructuralStirrupModel O0yZKbG84Gb in list)
			{
				RebarSetModel rebarSetModel2 = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == O0yZKbG84Gb.SpanIndex) ?? rebarSetModel;
				O0yZKbG84Gb.Diameter = rebarSetModel2.Diameter;
				O0yZKbG84Gb.HDiameter = rebarSetModel2.Diameter;
				O0yZKbG84Gb.DistributionType = rebarSetModel2.StirrupDist;
				O0yZKbG84Gb.SelectedHook = rebarSetModel2.SelectedHook;
				O0yZKbG84Gb.HSelectedHook = rebarSetModel2.SelectedHook;
				O0yZKbG84Gb.SpacingCenter = rebarSetModel2.SpacingCenter;
				O0yZKbG84Gb.SpacingSupport = rebarSetModel2.SpacingSupport;
				O0yZKbG84Gb.HSpacing = rebarSetModel2.SpacingCenter;
			}
			OnPropertyChanged("StructuralStirrupList");
			System.Windows.MessageBox.Show($"Đã đồng bộ đường kính và khoảng cách từ thiết lập đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void isXUeXdteuy(object object_4)
	{
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel == null)
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		foreach (BeamStructuralStirrupModel cOxZKBGTYlx in list)
		{
			RebarSetModel rebarSetModel2 = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == cOxZKBGTYlx.SpanIndex) ?? rebarSetModel;
			cOxZKBGTYlx.Diameter = rebarSetModel2.Diameter;
			cOxZKBGTYlx.DistributionType = rebarSetModel2.StirrupDist;
			cOxZKBGTYlx.SelectedHook = rebarSetModel2.SelectedHook;
			cOxZKBGTYlx.SpacingCenter = rebarSetModel2.SpacingCenter;
			cOxZKBGTYlx.SpacingSupport = rebarSetModel2.SpacingSupport;
		}
		OnPropertyChanged("StructuralStirrupList");
		System.Windows.MessageBox.Show($"Đã đồng bộ thông số đai đứng từ đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void HnHUe0S65mJ(object object_4)
	{
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = iVHUehEAkEl(object_4);
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel == null)
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		foreach (BeamStructuralStirrupModel aqeZKh1DOV4 in list)
		{
			RebarSetModel rebarSetModel2 = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == aqeZKh1DOV4.SpanIndex) ?? rebarSetModel;
			aqeZKh1DOV4.HDiameter = rebarSetModel2.Diameter;
			aqeZKh1DOV4.HSelectedHook = rebarSetModel2.SelectedHook;
			aqeZKh1DOV4.HSpacing = rebarSetModel2.SpacingCenter;
		}
		OnPropertyChanged("StructuralStirrupList");
		System.Windows.MessageBox.Show($"Đã đồng bộ thông số đai ngang từ đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void EYvUe2uKCBb(object object_4)
	{
		if (SelectedStructuralStirrup == null)
		{
			return;
		}
		BeamStructuralStirrupModel selectedStructuralStirrup = SelectedStructuralStirrup;
		bool num = selectedStructuralStirrup.DefinedPairs != null && selectedStructuralStirrup.DefinedPairs.Count > 0;
		bool flag = !string.IsNullOrEmpty(selectedStructuralStirrup.VerticalIndicesString);
		bool flag2 = !string.IsNullOrEmpty(selectedStructuralStirrup.HorizontalIndicesString);
		if (!num && !flag && !flag2)
		{
			return;
		}
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Bạn muốn copy Toàn bộ cấu hình đai cấu tạo, hay CHỈ copy sơ đồ bố trí nhánh đai?\n\n- Chọn Yes: Copy TOÀN BỘ (Sơ đồ nhánh + Đường kính + Khoảng cách rải đai).\n- Chọn No: Chỉ copy SỐ NHÁNH ĐAI (gồm đai cặp, Cột đai đứng, Hàng đai ngang). Giữ nguyên Đường kính và Khoảng cách hiện tại của các nhịp khác để tránh làm hỏng cấu hình đã đồng bộ đúng.", "Tuỳ chọn sao chép đai cấu tạo", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult == MessageBoxResult.Cancel)
		{
			return;
		}
		bool flag3 = messageBoxResult == MessageBoxResult.Yes;
		foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
		{
			if (structuralStirrup.SpanIndex == selectedStructuralStirrup.SpanIndex)
			{
				continue;
			}
			structuralStirrup.ClearPairs();
			if (selectedStructuralStirrup.DefinedPairs != null)
			{
				foreach (Tuple<int, int> definedPair in selectedStructuralStirrup.DefinedPairs)
				{
					structuralStirrup.TogglePair(definedPair.Item1, definedPair.Item2);
				}
			}
			structuralStirrup.VerticalIndicesString = selectedStructuralStirrup.VerticalIndicesString;
			structuralStirrup.HorizontalIndicesString = selectedStructuralStirrup.HorizontalIndicesString;
			structuralStirrup.UseClosedStirrup = selectedStructuralStirrup.UseClosedStirrup;
			if (flag3)
			{
				structuralStirrup.Diameter = selectedStructuralStirrup.Diameter;
				structuralStirrup.SpacingSupport = selectedStructuralStirrup.SpacingSupport;
				structuralStirrup.SpacingCenter = selectedStructuralStirrup.SpacingCenter;
				structuralStirrup.SelectedHook = selectedStructuralStirrup.SelectedHook;
				structuralStirrup.DistributionType = selectedStructuralStirrup.DistributionType;
				structuralStirrup.HDiameter = selectedStructuralStirrup.HDiameter;
				structuralStirrup.HSpacing = selectedStructuralStirrup.HSpacing;
				structuralStirrup.HSelectedHook = selectedStructuralStirrup.HSelectedHook;
			}
		}
		System.Windows.MessageBox.Show($"Đã sao chép cấu hình đai cấu tạo cho {jM4UxEaMSmm.StructuralStirrupList.Count - 1} nhịp khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void maTUefEgGyO(object object_4)
	{
		if (SelectedStructuralStirrup == null)
		{
			return;
		}
		BeamStructuralStirrupModel selectedStructuralStirrup = SelectedStructuralStirrup;
		bool num = selectedStructuralStirrup.DefinedPairs != null && selectedStructuralStirrup.DefinedPairs.Count > 0;
		bool flag = !string.IsNullOrEmpty(selectedStructuralStirrup.VerticalIndicesString);
		if (!num && !flag)
		{
			return;
		}
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Bạn muốn copy Toàn bộ cấu hình đai đứng, hay CHỈ copy sơ đồ nhánh đai đứng?\n\n- Chọn Yes: Copy TOÀN BỘ (Sơ đồ nhánh + Đường kính + Khoảng cách).\n- Chọn No: Chỉ copy SỐ NHÁNH ĐAI ĐỨNG.", "Sao chép đai đứng", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult == MessageBoxResult.Cancel)
		{
			return;
		}
		bool flag2 = messageBoxResult == MessageBoxResult.Yes;
		foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
		{
			if (structuralStirrup.SpanIndex == selectedStructuralStirrup.SpanIndex)
			{
				continue;
			}
			structuralStirrup.ClearPairs();
			if (selectedStructuralStirrup.DefinedPairs != null)
			{
				foreach (Tuple<int, int> definedPair in selectedStructuralStirrup.DefinedPairs)
				{
					structuralStirrup.TogglePair(definedPair.Item1, definedPair.Item2);
				}
			}
			structuralStirrup.VerticalIndicesString = selectedStructuralStirrup.VerticalIndicesString;
			structuralStirrup.UseClosedStirrup = selectedStructuralStirrup.UseClosedStirrup;
			if (flag2)
			{
				structuralStirrup.Diameter = selectedStructuralStirrup.Diameter;
				structuralStirrup.SpacingSupport = selectedStructuralStirrup.SpacingSupport;
				structuralStirrup.SpacingCenter = selectedStructuralStirrup.SpacingCenter;
				structuralStirrup.SelectedHook = selectedStructuralStirrup.SelectedHook;
				structuralStirrup.DistributionType = selectedStructuralStirrup.DistributionType;
			}
		}
		OnPropertyChanged("StructuralStirrupList");
		FbRUlitQF4q();
	}

	private void hURUeIdZkO5(object object_4)
	{
		if (SelectedStructuralStirrup == null)
		{
			return;
		}
		BeamStructuralStirrupModel selectedStructuralStirrup = SelectedStructuralStirrup;
		if (string.IsNullOrEmpty(selectedStructuralStirrup.HorizontalIndicesString))
		{
			return;
		}
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Bạn muốn copy Toàn bộ cấu hình đai ngang, hay CHỈ copy hàng đai ngang?\n\n- Chọn Yes: Copy TOÀN BỘ (Hàng đai + Đường kính + Khoảng cách).\n- Chọn No: Chỉ copy HÀNG ĐAI NGANG.", "Sao chép đai ngang", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult == MessageBoxResult.Cancel)
		{
			return;
		}
		bool flag = messageBoxResult == MessageBoxResult.Yes;
		foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
		{
			if (structuralStirrup.SpanIndex != selectedStructuralStirrup.SpanIndex)
			{
				structuralStirrup.HorizontalIndicesString = selectedStructuralStirrup.HorizontalIndicesString;
				if (flag)
				{
					structuralStirrup.HDiameter = selectedStructuralStirrup.HDiameter;
					structuralStirrup.HSpacing = selectedStructuralStirrup.HSpacing;
					structuralStirrup.HSelectedHook = selectedStructuralStirrup.HSelectedHook;
				}
			}
		}
		OnPropertyChanged("StructuralStirrupList");
		FbRUlitQF4q();
	}

	public void jPxUeyIJj2V(UIDocument uidocument_1)
	{
		yNEUxawihVN = uidocument_1;
		hGhUxgniLsZ = uidocument_1.Document;
	}

	public BeamDetailingViewModelV2(UIDocument uidocument_1, Document document_1, BeamDetailingModelV2 beamDetailingModelV2_1)
	{
		yNEUxawihVN = uidocument_1;
		hGhUxgniLsZ = document_1;
		jM4UxEaMSmm = beamDetailingModelV2_1;
		mV1UxkAVJMe = new BeamAddRebarCreatorV2(this);
		J7jUxAaJIau = new BeamStirrupRebarCreatorV2(this);
		ap5UxFcJeuR = new BeamSideBarRebarCreatorV2(this);
		Handler = new BeamDetailingHandlerV2();
		Handler.afnTvUZx16(this);
		ExEvent = ExternalEvent.Create(Handler);
		LoadRebarData();
		LoadSavedSettings();
		InitializeStoryMappings();
		if (jM4UxEaMSmm.Spans != null && jM4UxEaMSmm.Spans.Count > 1)
		{
			double num = jM4UxEaMSmm.Spans.Min((BeamSpanModelV2 s) => s.StartPoint.X);
			double num2 = jM4UxEaMSmm.Spans.Max((BeamSpanModelV2 s) => s.StartPoint.X);
			double num3 = jM4UxEaMSmm.Spans.Min((BeamSpanModelV2 s) => s.StartPoint.Y);
			double num4 = jM4UxEaMSmm.Spans.Max((BeamSpanModelV2 s) => s.StartPoint.Y);
			if (num2 - num <= num4 - num3)
			{
				List<BeamSpanModelV2> collection = jM4UxEaMSmm.Spans.OrderBy((BeamSpanModelV2 s) => (s.StartPoint.Y + s.EndPoint.Y) / 2.0).ToList();
				jM4UxEaMSmm.Spans = new List<BeamSpanModelV2>(collection);
			}
			else
			{
				List<BeamSpanModelV2> collection2 = jM4UxEaMSmm.Spans.OrderBy((BeamSpanModelV2 s) => (s.StartPoint.X + s.EndPoint.X) / 2.0).ToList();
				jM4UxEaMSmm.Spans = new List<BeamSpanModelV2>(collection2);
			}
		}
		dH6UjixB7EA = new BeamRelayCommand((object object_4) =>
		{
			qVoUe4RLbgb(object_4?.ToString());
		});
		OmMUjetRREW = new BeamRelayCommand((object object_4) =>
		{
			R4PUetJD5nq();
		});
		MJmUjln9fAH = new BeamRelayCommand((object object_4) =>
		{
			R4PUetJD5nq(object_4);
		});
		l6OUjMjSVwG = new BeamRelayCommand((object object_4) =>
		{
			EXjUeztp3AW();
		});
		desUj9SOehT = new BeamRelayCommand((object object_4) =>
		{
			jM4UxEaMSmm.RebarSets.Clear();
			RefreshRebarList();
		});
		H1nUjxRQYod = new BeamRelayCommand((object object_4) =>
		{
			PendingAction = "CreateReinforcement";
			ExEvent.Raise();
		});
		lrpUjmf5iBU = new BeamRelayCommand((object object_4) =>
		{
			dtoUed7WDHV();
		});
		k1aUjjVi56v = new BeamRelayCommand((object object_4) =>
		{
			Q0WUlt8pIbX();
		});
		zbrUx3W6X9Z = new BeamRelayCommand((object object_4) =>
		{
			x7pUeu8wk9y(object_4);
		});
		ELXUxZO9SYK = new BeamRelayCommand((object object_4) =>
		{
			s0YUeKS2w8q(object_4);
		});
		rN2UxJAGcPy = new BeamRelayCommand((object object_4) =>
		{
			PromoteSecondaryToSupport(object_4);
		});
		tQIUxDnrD1G = new BeamRelayCommand((object object_4) =>
		{
			RqLUlO6tD9N("Support");
		});
		x3JUxbayZK4 = new BeamRelayCommand((object object_4) =>
		{
			RqLUlO6tD9N("Secondary");
		});
		BJgUj3bnDjt = new BeamRelayCommand((object object_4) =>
		{
			A9HUl8lp0WB();
		});
		m5kUjZPLaVi = new BeamRelayCommand((object object_4) =>
		{
			ExecuteSplitCollinearGroup(object_4);
		});
		ConvertSupportsToSecondaryCommand = new BeamRelayCommand(Gp7Ue7gHuaN);
		Jk9UxPFtYRc = new BeamRelayCommand(ysWUeqXVWKC);
		aqFUxREiP9J = new BeamRelayCommand(crHUea7nPtf);
		ConvertSelectedSecondaryToSupportCommand = new BeamRelayCommand(AUHUegfPJym);
		DeleteSelectedSecondaryBeamCommand = new BeamRelayCommand(pSAUeERGjnw);
		DeleteSelectedSupportCommand = new BeamRelayCommand((object object_4) =>
		{
			EccUeOA4dEu();
		});
		ConvertSupportsToSecondaryCommand = new BeamRelayCommand((object object_4) =>
		{
			Gp7Ue7gHuaN(object_4);
		});
		ConvertSupportsToVirtualCommand = new BeamRelayCommand((object object_4) =>
		{
			ConvertSupportsToVirtual(object_4);
		});
		MePUjNbRuyg = new BeamRelayCommand((object object_4) =>
		{
			ApplySideBar();
		});
		W3tUjcQoGOb = new BeamRelayCommand((object object_4) =>
		{
			if (System.Windows.MessageBox.Show("Ban co chac muon xoa all thep side?", "Xac nhan", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				jAZUeA4EgBP();
			}
		});
		hGHUjTxaga5 = new BeamRelayCommand((object object_4) =>
		{
			TjmUepMD7kv();
		});
		List<string> list = (from RebarBarType x in new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType))
			select x.Name into x
			orderby x
			select x).ToList();
		BarDiameters = new ObservableCollection<string>(list);
		foreach (string supportLabel in beamDetailingModelV2_1.SupportLabels)
		{
			SupportLabels.Add(supportLabel);
		}
		PopulateSupportDisplayList();
		for (int num5 = 0; num5 < beamDetailingModelV2_1.Spans.Count; num5++)
		{
			SpanNumbers.Add(num5 + 1);
			SpanLabels.Add($"Span {num5 + 1}");
		}
		PopulateBeamListItems();
		BeamDetailingSettingsStorage.SharedDetailingGroups = jM4UxEaMSmm.BeamGroups.Cast<object>().ToList();
		if (jM4UxEaMSmm.BeamGroups.Count > 0)
		{
			SelectedGroup = jM4UxEaMSmm.BeamGroups[0];
		}
		for (int num6 = 1; num6 <= beamDetailingModelV2_1.Spans.Count; num6++)
		{
			SideBarSpanOptions.Add(num6);
		}
		SideBarStartSpan = 1;
		SideBarEndSpan = beamDetailingModelV2_1.Spans.Count;
		if (jM4UxEaMSmm.RebarSets.Count == 0)
		{
			SpLUe8SUMuD();
		}
		if (A1qUmoeWtJt != null && A1qUmoeWtJt.RebarSets.Count == 0)
		{
			A1qUmoeWtJt.RebarSets = jM4UxEaMSmm.RebarSets;
		}
		qVoUe4RLbgb("TopMain");
		SectionViews.Clear();
		for (int num7 = 0; num7 < jM4UxEaMSmm.Spans.Count; num7++)
		{
			SectionViews.Add($"Span {num7 + 1}");
		}
		if (SectionViews.Count > 0)
		{
			SelectedSectionView = SectionViews[0];
		}
		UpdateCanvas();
	}

	private void PopulateSupportDisplayList()
	{
		SupportDisplayList.Clear();
		if (jM4UxEaMSmm == null || jM4UxEaMSmm.Spans.Count == 0)
		{
			return;
		}
		int num = jM4UxEaMSmm.Spans.Count + 1;
		for (int i = 0; i < num; i++)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			if (i == 0)
			{
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[0];
				num2 = ((beamSpanModelV22.LeftSupportSectionWidth <= 0.0) ? beamSpanModelV22.LeftSupportWidth : beamSpanModelV22.LeftSupportSectionWidth);
				num3 = ((beamSpanModelV22.LeftSupportSectionHeight <= 0.0) ? 0.0 : beamSpanModelV22.LeftSupportSectionHeight);
			}
			else
			{
				BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[i - 1];
				num2 = ((!(beamSpanModelV23.RightSupportSectionWidth <= 0.0)) ? beamSpanModelV23.RightSupportSectionWidth : beamSpanModelV23.RightSupportWidth);
				num3 = ((beamSpanModelV23.RightSupportSectionHeight <= 0.0) ? 0.0 : beamSpanModelV23.RightSupportSectionHeight);
			}
			string section = ((num3 <= 0.0) ? $"{num2:F0}" : $"{num2:F0}x{num3:F0}");
			SupportDisplayList.Add(new Bjh8bcZKC4OyWWjyHhJg
			{
				Index = i,
				Name = $"Support {i + 1}",
				Section = section
			});
		}
		tmNUeSNl5uX();
	}

	private void tmNUeSNl5uX()
	{
		SecondaryBeamList.Clear();
		if (jM4UxEaMSmm?.SecondaryBeams == null)
		{
			return;
		}
		int num = 1;
		foreach (SecondaryBeamInfo item in jM4UxEaMSmm.SecondaryBeams.OrderBy((SecondaryBeamInfo x) => x.CenterParam).ToList())
		{
			SecondaryBeamList.Add(new EQIQXkZKMPYgF6qKicej
			{
				Reference = item,
				Name = $"DP {num}",
				Info = $"{item.Mark} ({item.Width:F0}x{item.Height:F0})"
			});
			num++;
		}
	}

	private void aG2UeWDpS0h(BeamGroupModelV2 beamGroupModelV2_1)
	{
		if (beamGroupModelV2_1 == null || string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string text = DuZUMMIjDch(beamGroupModelV2_1.Name);
			string[] array = new string[3]
			{
				Path.Combine(ConfigFolderPath, text + ".beamcfg"),
				Path.Combine(ConfigFolderPath, beamGroupModelV2_1.Name + ".beamcfg"),
				Path.Combine(ConfigFolderPath, beamGroupModelV2_1.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
			};
			foreach (string path in array)
			{
				if (File.Exists(path))
				{
					File.Delete(path);
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void SpLUe8SUMuD()
	{
		jM4UxEaMSmm.RebarSets.Clear();
		jM4UxEaMSmm.StructuralStirrupList.Clear();
		if (A1qUmoeWtJt != null)
		{
			A1qUmoeWtJt.RebarSets.Clear();
			A1qUmoeWtJt.StructuralStirrupList.Clear();
		}
		if (jM4UxEaMSmm.Spans.Count != 0)
		{
			string text = BarDiameters.FirstOrDefault((string x) => x.Contains("16")) ?? BarDiameters.FirstOrDefault() ?? "D16";
			string diameter = BarDiameters.FirstOrDefault((string x) => x.Contains("6")) ?? BarDiameters.FirstOrDefault() ?? "D6";
			RebarSetModel rebarSetModel = new RebarSetModel
			{
				Type = BeamRebarType.TopMain,
				Quantity = 2,
				Diameter = text,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = jM4UxEaMSmm.Spans.Count
			};
			if (double.TryParse(text.Replace("D", ""), out var result))
			{
				rebarSetModel.AnchorLeft = TopAnchorMultiplier * result;
				rebarSetModel.AnchorRight = TopAnchorMultiplier * result;
				double num = mqZUM3Ehi3L(0);
				double num2 = rebarSetModel.AnchorLeft - (num - ConcreteCover);
				rebarSetModel.AnchorXLeft = ((num2 <= 0.0) ? 0.0 : (Math.Round(num2 / 10.0) * 10.0));
				double num3 = mqZUM3Ehi3L(jM4UxEaMSmm.Spans.Count);
				double num4 = rebarSetModel.AnchorRight - (num3 - ConcreteCover);
				rebarSetModel.AnchorXRight = ((num4 <= 0.0) ? 0.0 : (Math.Round(num4 / 10.0) * 10.0));
			}
			else
			{
				rebarSetModel.AnchorLeft = 0.0;
				rebarSetModel.AnchorRight = 0.0;
			}
			jM4UxEaMSmm.RebarSets.Add(rebarSetModel);
			RebarSetModel rebarSetModel2 = new RebarSetModel
			{
				Type = BeamRebarType.BottomMain,
				Quantity = 2,
				Diameter = text,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = jM4UxEaMSmm.Spans.Count
			};
			if (double.TryParse(text.Replace("D", ""), out var result2))
			{
				rebarSetModel2.AnchorLeft = BottomAnchorMultiplier * result2;
				rebarSetModel2.AnchorRight = BottomAnchorMultiplier * result2;
				double num5 = mqZUM3Ehi3L(0);
				double num6 = rebarSetModel2.AnchorLeft - (num5 - ConcreteCover);
				rebarSetModel2.AnchorXLeft = ((num6 <= 0.0) ? 0.0 : (Math.Round(num6 / 10.0) * 10.0));
				double num7 = mqZUM3Ehi3L(jM4UxEaMSmm.Spans.Count);
				double num8 = rebarSetModel2.AnchorRight - (num7 - ConcreteCover);
				rebarSetModel2.AnchorXRight = ((num8 <= 0.0) ? 0.0 : (Math.Round(num8 / 10.0) * 10.0));
			}
			else
			{
				rebarSetModel2.AnchorLeft = 0.0;
				rebarSetModel2.AnchorRight = 0.0;
			}
			jM4UxEaMSmm.RebarSets.Add(rebarSetModel2);
			RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			for (int num9 = 0; num9 < jM4UxEaMSmm.Spans.Count; num9++)
			{
				jM4UxEaMSmm.RebarSets.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					Diameter = diameter,
					SpacingSupport = 100.0,
					SpacingCenter = 200.0,
					StirrupDist = StirrupDistributionType.Files3Zone,
					StartSupportIndex = num9,
					EndSupportIndex = num9 + 1,
					SelectedHookStart = rebarHookType,
					SelectedHookEnd = rebarHookType
				});
			}
		}
	}

	private double U4jUe5IvuDa(BeamGroupModelV2 beamGroupModelV2_1, int int_14)
	{
		if (beamGroupModelV2_1.Spans.Count == 0)
		{
			return 200.0;
		}
		if (int_14 == 0)
		{
			return beamGroupModelV2_1.Spans[0].LeftSupportWidth;
		}
		if (int_14 < beamGroupModelV2_1.Spans.Count)
		{
			return beamGroupModelV2_1.Spans[int_14 - 1].RightSupportWidth;
		}
		return beamGroupModelV2_1.Spans.Last().RightSupportWidth;
	}

	private void InitializeDefaultRebarForGroup(BeamGroupModelV2 group)
	{
		if (group != null && group.Spans.Count != 0)
		{
			group.RebarSets.Clear();
			group.StructuralStirrupList.Clear();
			string text = BarDiameters.FirstOrDefault((string x) => x.Contains("16")) ?? BarDiameters.FirstOrDefault() ?? "D16";
			string diameter = BarDiameters.FirstOrDefault((string x) => x.Contains("6")) ?? BarDiameters.FirstOrDefault() ?? "D6";
			RebarSetModel rebarSetModel = new RebarSetModel
			{
				Type = BeamRebarType.TopMain,
				Quantity = 2,
				Diameter = text,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = group.Spans.Count
			};
			double num = 16.0;
			if (double.TryParse(text.Replace("D", "").Replace("T", "").Replace("F", ""), out var result))
			{
				num = result;
			}
			rebarSetModel.AnchorLeft = TopAnchorMultiplier * num - 0.5 * num;
			rebarSetModel.AnchorRight = TopAnchorMultiplier * num - 0.5 * num;
			double num2 = U4jUe5IvuDa(group, 0);
			double num3 = rebarSetModel.AnchorLeft - (num2 - ConcreteCover);
			rebarSetModel.AnchorXLeft = ((num3 <= 0.0) ? 0.0 : (Math.Round(num3 / 10.0) * 10.0));
			double num4 = U4jUe5IvuDa(group, group.Spans.Count);
			double num5 = rebarSetModel.AnchorRight - (num4 - ConcreteCover);
			rebarSetModel.AnchorXRight = ((num5 <= 0.0) ? 0.0 : (Math.Round(num5 / 10.0) * 10.0));
			group.RebarSets.Add(rebarSetModel);
			RebarSetModel rebarSetModel2 = new RebarSetModel
			{
				Type = BeamRebarType.BottomMain,
				Quantity = 2,
				Diameter = text,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = group.Spans.Count
			};
			rebarSetModel2.AnchorLeft = BottomAnchorMultiplier * num - 0.5 * num;
			rebarSetModel2.AnchorRight = BottomAnchorMultiplier * num - 0.5 * num;
			double num6 = rebarSetModel2.AnchorLeft - (num2 - ConcreteCover);
			rebarSetModel2.AnchorXLeft = ((num6 <= 0.0) ? 0.0 : (Math.Round(num6 / 10.0) * 10.0));
			double num7 = rebarSetModel2.AnchorRight - (num4 - ConcreteCover);
			rebarSetModel2.AnchorXRight = ((num7 <= 0.0) ? 0.0 : (Math.Round(num7 / 10.0) * 10.0));
			group.RebarSets.Add(rebarSetModel2);
			RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			for (int num8 = 0; num8 < group.Spans.Count; num8++)
			{
				group.RebarSets.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					Diameter = diameter,
					SpacingSupport = 100.0,
					SpacingCenter = 200.0,
					StirrupDist = StirrupDistributionType.Files3Zone,
					StartSupportIndex = num8,
					EndSupportIndex = num8 + 1,
					SelectedHookStart = rebarHookType,
					SelectedHookEnd = rebarHookType
				});
			}
		}
	}

	private int ConvertSupportsToSecondaryForGroup(BeamGroupModelV2 group)
	{
		if (group == null)
		{
			return 0;
		}
		int num = 0;
		List<int> list = new List<int>();
		for (int i = 1; i < group.Spans.Count; i++)
		{
			if (group.Spans[i - 1].RightSupportHeight > 10.0)
			{
				list.Add(i);
			}
		}
		if (list.Count != 0)
		{
			list.Sort((int a, int b) => b.CompareTo(a));
			foreach (int item in list)
			{
				BeamSpanModelV2 beamSpanModelV22 = group.Spans[item - 1];
				BeamSpanModelV2 beamSpanModelV23 = group.Spans[item];
				if (!(Math.Abs(beamSpanModelV22.Height - beamSpanModelV23.Height) > 1.0) && Math.Abs(beamSpanModelV22.Width - beamSpanModelV23.Width) <= 1.0)
				{
					double num2 = 0.0;
					for (int num3 = 0; num3 < item - 1; num3++)
					{
						num2 += group.Spans[num3].Length / 304.8;
					}
					double centerParam = num2 + beamSpanModelV22.Length / 304.8;
					group.SecondaryBeams.Add(new SecondaryBeamInfo
					{
						CenterParam = centerParam,
						Width = beamSpanModelV22.RightSupportWidth,
						Height = beamSpanModelV22.RightSupportHeight,
						Mark = ""
					});
					beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
					beamSpanModelV22.Length = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).GetLength() * 304.8;
					beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
					beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
					beamSpanModelV22.RightSupportSectionWidth = beamSpanModelV23.RightSupportSectionWidth;
					beamSpanModelV22.RightSupportSectionHeight = beamSpanModelV23.RightSupportSectionHeight;
					group.Spans.RemoveAt(item);
					for (int num4 = 0; num4 < group.Spans.Count; num4++)
					{
						group.Spans[num4].Index = num4;
					}
					group.SupportLabels.Clear();
					for (int num5 = 0; num5 <= group.Spans.Count; num5++)
					{
						group.SupportLabels.Add((num5 + 1).ToString());
					}
					num++;
				}
			}
			if (num > 0)
			{
				aG2UeWDpS0h(group);
				group.RebarSets.Clear();
				group.StructuralStirrupList.Clear();
			}
			return num;
		}
		return 0;
	}

	private int ConvertSecondaryToSupportForGroup(BeamGroupModelV2 group)
	{
		if (group == null || group.SecondaryBeams.Count == 0)
		{
			return 0;
		}
		List<SecondaryBeamInfo> list = group.SecondaryBeams.ToList();
		int num = 0;
		foreach (SecondaryBeamInfo item in list)
		{
			double num2 = 0.0;
			BeamSpanModelV2 beamSpanModelV22 = null;
			double num3 = 0.0;
			foreach (BeamSpanModelV2 span in group.Spans)
			{
				double num4 = span.Length / 304.8;
				if (item.CenterParam < num2 || !(item.CenterParam <= num2 + num4))
				{
					num2 += num4;
					continue;
				}
				beamSpanModelV22 = span;
				num3 = item.CenterParam - num2;
				break;
			}
			if (beamSpanModelV22 != null)
			{
				group.SecondaryBeams.Remove(item);
				XYZ xYZ = beamSpanModelV22.StartPoint + (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize() * num3;
				BeamSpanModelV2 beamSpanModelV23 = new BeamSpanModelV2
				{
					Index = beamSpanModelV22.Index,
					StartPoint = beamSpanModelV22.StartPoint,
					EndPoint = xYZ,
					LeftSupportWidth = beamSpanModelV22.LeftSupportWidth,
					RightSupportWidth = item.Width,
					Width = beamSpanModelV22.Width,
					Height = beamSpanModelV22.Height,
					Mark = beamSpanModelV22.Mark,
					BeamElement = beamSpanModelV22.BeamElement
				};
				beamSpanModelV23.Length = (beamSpanModelV23.EndPoint - beamSpanModelV23.StartPoint).GetLength() * 304.8;
				BeamSpanModelV2 beamSpanModelV24 = new BeamSpanModelV2
				{
					Index = beamSpanModelV22.Index + 1,
					StartPoint = xYZ,
					EndPoint = beamSpanModelV22.EndPoint,
					LeftSupportWidth = item.Width,
					RightSupportWidth = beamSpanModelV22.RightSupportWidth,
					Width = beamSpanModelV22.Width,
					Height = beamSpanModelV22.Height,
					Mark = beamSpanModelV22.Mark,
					BeamElement = beamSpanModelV22.BeamElement
				};
				beamSpanModelV24.Length = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).GetLength() * 304.8;
				int index = beamSpanModelV22.Index;
				group.Spans[index] = beamSpanModelV23;
				group.Spans.Insert(index + 1, beamSpanModelV24);
				for (int i = 0; i < group.Spans.Count; i++)
				{
					group.Spans[i].Index = i;
				}
				group.SupportLabels.Clear();
				for (int j = 0; j <= group.Spans.Count; j++)
				{
					group.SupportLabels.Add((j + 1).ToString());
				}
				num++;
			}
		}
		if (num > 0)
		{
			aG2UeWDpS0h(group);
			group.RebarSets.Clear();
			group.StructuralStirrupList.Clear();
		}
		return num;
	}

	private void x7pUeu8wk9y(object object_4)
	{
		try
		{
			if (object_4 == null)
			{
				return;
			}
			int num = -1;
			if (!(object_4 is int num2))
			{
				if (int.TryParse(object_4.ToString(), out var result))
				{
					num = result;
				}
			}
			else
			{
				num = num2;
			}
			_ = jM4UxEaMSmm.Spans.Count;
			if (num <= 0 || num >= jM4UxEaMSmm.Spans.Count)
			{
				System.Windows.MessageBox.Show($"Khong the xoa support start hoac support end.\nGoi {num + 1} nam o bien.");
				return;
			}
			aG2UeWDpS0h(A1qUmoeWtJt);
			int num3 = num;
			double num4 = 0.0;
			for (int i = 0; i < num; i++)
			{
				num4 += jM4UxEaMSmm.Spans[i].Length / 304.8;
			}
			if (A1qUmoeWtJt != null && !A1qUmoeWtJt.MergedSupportParams.Contains(num4))
			{
				A1qUmoeWtJt.MergedSupportParams.Add(num4);
			}
			BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[num - 1];
			BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[num];
			if (!(Math.Abs(beamSpanModelV22.Height - beamSpanModelV23.Height) <= 1.0) || !(Math.Abs(beamSpanModelV22.Width - beamSpanModelV23.Width) <= 1.0))
			{
				System.Windows.MessageBox.Show($"Khong the xoa goi {num + 1} vi 2 nhip ke ben co tiet dien khac nhau ({beamSpanModelV22.Width}x{beamSpanModelV22.Height} va {beamSpanModelV23.Width}x{beamSpanModelV23.Height}).\nDieu nay se lam mat thong tin giat bac be tong.", "Loi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
			beamSpanModelV22.Length = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).GetLength() * 304.8;
			beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
			beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
			beamSpanModelV22.RightSupportSectionWidth = beamSpanModelV23.RightSupportSectionWidth;
			beamSpanModelV22.RightSupportSectionHeight = beamSpanModelV23.RightSupportSectionHeight;
			jM4UxEaMSmm.Spans.RemoveAt(num);
			for (int j = 0; j < jM4UxEaMSmm.Spans.Count; j++)
			{
				jM4UxEaMSmm.Spans[j].Index = j;
			}
			SupportLabels.Clear();
			for (int k = 0; k <= jM4UxEaMSmm.Spans.Count; k++)
			{
				SupportLabels.Add((k + 1).ToString());
			}
			PopulateSupportDisplayList();
			SpanNumbers.Clear();
			SpanLabels.Clear();
			for (int l = 0; l < jM4UxEaMSmm.Spans.Count; l++)
			{
				SpanNumbers.Add(l + 1);
				SpanLabels.Add($"Span {l + 1}");
			}
			cIYUloU6kW3(num);
			gkVUlA4fg0L();
			SelectedSupportIndex = -1;
			jM4UxEaMSmm.RebarSets.Clear();
			jM4UxEaMSmm.StructuralStirrupList.Clear();
			if (A1qUmoeWtJt != null)
			{
				A1qUmoeWtJt.RebarSets.Clear();
				A1qUmoeWtJt.StructuralStirrupList.Clear();
			}
			OnPropertyChanged("SupportLabels");
			OnPropertyChanged("SpanNumbers");
			OnPropertyChanged("SpanLabels");
			UpdateCanvas();
			SkoUe1TUDlW();
			SaveGroupConfig(A1qUmoeWtJt);
			System.Windows.MessageBox.Show($"Da xoa Support {num3 + 1}. Cau hinh thep da duoc xoa sach.", "Thong bao");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi xoa support: " + ex.Message, "Error");
		}
	}

	private void SkoUe1TUDlW()
	{
		if (A1qUmoeWtJt == null)
		{
			return;
		}
		if (A1qUmoeWtJt.Spans != jM4UxEaMSmm.Spans)
		{
			A1qUmoeWtJt.Spans.Clear();
			foreach (BeamSpanModelV2 span in jM4UxEaMSmm.Spans)
			{
				A1qUmoeWtJt.Spans.Add(span);
			}
		}
		if (A1qUmoeWtJt.SupportLabels == jM4UxEaMSmm.SupportLabels)
		{
			return;
		}
		A1qUmoeWtJt.SupportLabels.Clear();
		foreach (string supportLabel in jM4UxEaMSmm.SupportLabels)
		{
			A1qUmoeWtJt.SupportLabels.Add(supportLabel);
		}
	}

	private void ConvertSupportsToVirtual(object param)
	{
		try
		{
			if (!(param is IList { Count: not 0 } list))
			{
				return;
			}
			List<int> list2 = (from x in (from x in list.Cast<Bjh8bcZKC4OyWWjyHhJg>().ToList()
					select x.Index into int_14
					where int_14 > 0 && int_14 < jM4UxEaMSmm.Spans.Count
					select int_14).Distinct()
				orderby x descending
				select x).ToList();
			if (list2.Count == 0)
			{
				return;
			}
			foreach (int PKMZKro2LyJ in list2)
			{
				int cCXZK0bfBZ7 = PKMZKro2LyJ - 1;
				int PyUZK23RTOk = PKMZKro2LyJ;
				if (cCXZK0bfBZ7 < 0 || PyUZK23RTOk >= jM4UxEaMSmm.Spans.Count)
				{
					continue;
				}
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[cCXZK0bfBZ7];
				BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[PyUZK23RTOk];
				BeamSectionChangePointV2 item = new BeamSectionChangePointV2
				{
					DistanceFromStart = beamSpanModelV22.Length,
					Position = beamSpanModelV22.EndPoint,
					WidthBefore = beamSpanModelV22.Width,
					HeightBefore = beamSpanModelV22.Height,
					WidthAfter = beamSpanModelV23.Width,
					HeightAfter = beamSpanModelV23.Height,
					SupportWidth = beamSpanModelV22.RightSupportWidth
				};
				List<BeamSectionChangePointV2> list3 = new List<BeamSectionChangePointV2>(beamSpanModelV22.VirtualSupports);
				list3.Add(item);
				double length = beamSpanModelV22.Length;
				foreach (BeamSectionChangePointV2 virtualSupport in beamSpanModelV23.VirtualSupports)
				{
					list3.Add(new BeamSectionChangePointV2
					{
						DistanceFromStart = length + virtualSupport.DistanceFromStart,
						Position = virtualSupport.Position,
						WidthBefore = virtualSupport.WidthBefore,
						HeightBefore = virtualSupport.HeightBefore,
						WidthAfter = virtualSupport.WidthAfter,
						HeightAfter = virtualSupport.HeightAfter,
						SupportWidth = virtualSupport.SupportWidth
					});
				}
				beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
				beamSpanModelV22.Length += beamSpanModelV23.Length;
				beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
				beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
				beamSpanModelV22.RightSupportSectionWidth = beamSpanModelV23.RightSupportSectionWidth;
				beamSpanModelV22.RightSupportSectionHeight = beamSpanModelV23.RightSupportSectionHeight;
				beamSpanModelV22.VirtualSupports = list3;
				if (beamSpanModelV23.BeamElement != null)
				{
					beamSpanModelV22.AdditionalBeamElements.Add(beamSpanModelV23.BeamElement);
				}
				foreach (Element additionalBeamElement in beamSpanModelV23.AdditionalBeamElements)
				{
					beamSpanModelV22.AdditionalBeamElements.Add(additionalBeamElement);
				}
				jM4UxEaMSmm.Spans.RemoveAt(PyUZK23RTOk);
				if (PKMZKro2LyJ < jM4UxEaMSmm.SupportLabels.Count)
				{
					jM4UxEaMSmm.SupportLabels.RemoveAt(PKMZKro2LyJ);
				}
				foreach (RebarSetModel item2 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.StartSupportIndex == PKMZKro2LyJ).ToList())
				{
					jM4UxEaMSmm.RebarSets.Remove(item2);
				}
				foreach (RebarSetModel item3 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd).ToList())
				{
					jM4UxEaMSmm.RebarSets.Remove(item3);
				}
				foreach (RebarSetModel item4 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type != BeamRebarType.Stirrup)
					{
						return false;
					}
					return x.StartSupportIndex == cCXZK0bfBZ7 || x.StartSupportIndex == PyUZK23RTOk;
				}).ToList())
				{
					jM4UxEaMSmm.RebarSets.Remove(item4);
				}
				foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
				{
					if (rebarSet.StartSupportIndex > PKMZKro2LyJ)
					{
						rebarSet.StartSupportIndex--;
					}
					if (rebarSet.EndSupportIndex > PKMZKro2LyJ)
					{
						rebarSet.EndSupportIndex--;
					}
				}
				for (int num = 0; num < jM4UxEaMSmm.Spans.Count; num++)
				{
					jM4UxEaMSmm.Spans[num].Index = num;
				}
			}
			if (A1qUmoeWtJt != null)
			{
				A1qUmoeWtJt.Spans = new List<BeamSpanModelV2>(jM4UxEaMSmm.Spans);
				A1qUmoeWtJt.SupportLabels = new List<string>(jM4UxEaMSmm.SupportLabels);
				A1qUmoeWtJt.RebarSets = jM4UxEaMSmm.RebarSets;
			}
			SupportLabels.Clear();
			foreach (string supportLabel in jM4UxEaMSmm.SupportLabels)
			{
				SupportLabels.Add(supportLabel);
			}
			OnPropertyChanged("SupportLabels");
			SpanNumbers.Clear();
			SpanLabels.Clear();
			for (int num2 = 0; num2 < jM4UxEaMSmm.Spans.Count; num2++)
			{
				SpanNumbers.Add(num2);
				SpanLabels.Add($"Span {num2 + 1}");
			}
			OnPropertyChanged("SpanLabels");
			PopulateSupportDisplayList();
			UpdateCanvas();
			RefreshRebarList();
			SkoUe1TUDlW();
			SaveGroupConfig(A1qUmoeWtJt);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi chuyen thanh goi ao: " + ex.Message + "\n" + ex.StackTrace, "Error");
		}
	}

	private void Gp7Ue7gHuaN(object object_4)
	{
		try
		{
			if (!(object_4 is IList { Count: not 0 } list))
			{
				return;
			}
			aG2UeWDpS0h(A1qUmoeWtJt);
			List<Bjh8bcZKC4OyWWjyHhJg> list2 = (from Bjh8bcZKC4OyWWjyHhJg x in list
				orderby x.Index descending
				select x).ToList();
			int num = 0;
			foreach (Bjh8bcZKC4OyWWjyHhJg item in list2)
			{
				int index = item.Index;
				if (index <= 0 || index >= jM4UxEaMSmm.Spans.Count)
				{
					continue;
				}
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[index - 1];
				BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[index];
				if (!(Math.Abs(beamSpanModelV22.Height - beamSpanModelV23.Height) <= 1.0) || Math.Abs(beamSpanModelV22.Width - beamSpanModelV23.Width) > 1.0)
				{
					System.Windows.MessageBox.Show($"Khong the chuyen goi {index + 1} thanh dam phu vi 2 nhip ke ben co tiet dien khac nhau ({beamSpanModelV22.Width}x{beamSpanModelV22.Height} va {beamSpanModelV23.Width}x{beamSpanModelV23.Height}).\nDieu nay se lam mat thong tin giat bac be tong. Vui long giu nguyen lam goi.", "Loi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
					continue;
				}
				double num2 = 0.0;
				for (int num3 = 0; num3 < index - 1; num3++)
				{
					num2 += jM4UxEaMSmm.Spans[num3].Length / 304.8;
				}
				double centerParam = num2 + beamSpanModelV22.Length / 304.8;
				jM4UxEaMSmm.SecondaryBeams.Add(new SecondaryBeamInfo
				{
					CenterParam = centerParam,
					Width = beamSpanModelV22.RightSupportWidth,
					Height = beamSpanModelV22.RightSupportHeight,
					Mark = ""
				});
				beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
				beamSpanModelV22.Length = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).GetLength() * 304.8;
				beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
				beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
				beamSpanModelV22.RightSupportSectionWidth = beamSpanModelV23.RightSupportSectionWidth;
				beamSpanModelV22.RightSupportSectionHeight = beamSpanModelV23.RightSupportSectionHeight;
				jM4UxEaMSmm.Spans.RemoveAt(index);
				for (int num4 = 0; num4 < jM4UxEaMSmm.Spans.Count; num4++)
				{
					jM4UxEaMSmm.Spans[num4].Index = num4;
				}
				jM4UxEaMSmm.SupportLabels.Clear();
				for (int num5 = 0; num5 <= jM4UxEaMSmm.Spans.Count; num5++)
				{
					jM4UxEaMSmm.SupportLabels.Add((num5 + 1).ToString());
				}
				num++;
			}
			if (num > 0)
			{
				jM4UxEaMSmm.RebarSets.Clear();
				jM4UxEaMSmm.StructuralStirrupList.Clear();
				if (A1qUmoeWtJt != null)
				{
					A1qUmoeWtJt.RebarSets.Clear();
					A1qUmoeWtJt.StructuralStirrupList.Clear();
				}
				gkVUlA4fg0L();
				UpdateCanvas();
				SkoUe1TUDlW();
				SaveGroupConfig(A1qUmoeWtJt);
				System.Windows.MessageBox.Show($"Da chuyen {num} support thanh beam phu. Cau hinh thep da duoc xoa sach.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi chuyen doi: " + ex.Message, "Error");
		}
	}

	private void EccUeOA4dEu()
	{
		try
		{
			if (SelectedSupportIndex < 0)
			{
				System.Windows.MessageBox.Show("Chua select support de xoa.", "Thong bao");
			}
			else
			{
				x7pUeu8wk9y(SelectedSupportIndex);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi xoa support: " + ex.Message, "Error");
		}
	}

	private void ysWUeqXVWKC(object object_4)
	{
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Ban co muon ap dung cho TOAN BO cac beam trong du an khong?\n\nYes (Co): Ap dung cho TOAN BO beam (Luu y: Cau hinh thep se duoc reset ve mac dinh).\nNo (Khong): Chi ap dung cho beam HIEN TAI (Cau hinh thep cung se duoc reset).\nCancel (Huy): Huy bo thao tac.", "Xac nhan pham vi chuyen doi", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult == MessageBoxResult.Cancel)
		{
			return;
		}
		try
		{
			int num = 0;
			int num2 = 0;
			if (messageBoxResult != MessageBoxResult.Yes)
			{
				if (A1qUmoeWtJt != null)
				{
					num = ConvertSupportsToSecondaryForGroup(A1qUmoeWtJt);
					if (num > 0)
					{
						gkVUlA4fg0L();
						UpdateCanvas();
						SaveGroupConfig(A1qUmoeWtJt);
						System.Windows.MessageBox.Show($"Da chuyen {num} support cua beam hien tai.", "Thong bao");
					}
					else
					{
						System.Windows.MessageBox.Show("Khong tim thay support beam nao de chuyen doi cho beam hien tai.", "Thong bao");
					}
				}
				return;
			}
			if (jM4UxEaMSmm.BeamGroups != null)
			{
				foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
				{
					int num3 = ConvertSupportsToSecondaryForGroup(beamGroup);
					if (num3 > 0)
					{
						num += num3;
						num2++;
					}
				}
			}
			if (num2 > 0)
			{
				B7TUePP4HNS();
				gkVUlA4fg0L();
				UpdateCanvas();
				System.Windows.MessageBox.Show($"Da chuyen tong cong {num} support cua {num2} beam trong du an.", "Thong bao");
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay support beam nao de chuyen doi trong ca du an.", "Thong bao");
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error chuyen doi: " + ex.Message, "Error");
		}
	}

	private void AUHUegfPJym(object object_4)
	{
		try
		{
			List<EQIQXkZKMPYgF6qKicej> list = new List<EQIQXkZKMPYgF6qKicej>();
			if (object_4 is IList list2)
			{
				foreach (object item2 in list2)
				{
					if (item2 is EQIQXkZKMPYgF6qKicej item)
					{
						list.Add(item);
					}
				}
			}
			if (list.Count != 0)
			{
				int num = 0;
				{
					foreach (EQIQXkZKMPYgF6qKicej item3 in list)
					{
						if (jM4UxEaMSmm.SecondaryBeams.Contains(item3.Reference))
						{
							PromoteSecondaryToSupport(item3.Reference);
							num++;
						}
					}
					return;
				}
			}
			System.Windows.MessageBox.Show("Chua select beam phu nao.", "Thong bao");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error chuyen doi beam phu: " + ex.Message);
		}
	}

	private void crHUea7nPtf(object object_4)
	{
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Ban co muon ap dung cho TOAN BO cac beam trong du an khong?\n\nYes (Co): Ap dung cho TOAN BO beam (Luu y: Cau hinh thep se duoc reset ve mac dinh).\nNo (Khong): Chi ap dung cho beam HIEN TAI (Cau hinh thep cung se duoc reset).\nCancel (Huy): Huy bo thao tac.", "Xac nhan pham vi chuyen doi", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
		if (messageBoxResult == MessageBoxResult.Cancel)
		{
			return;
		}
		try
		{
			int num = 0;
			int num2 = 0;
			if (messageBoxResult != MessageBoxResult.Yes)
			{
				if (A1qUmoeWtJt != null)
				{
					num = ConvertSecondaryToSupportForGroup(A1qUmoeWtJt);
					if (num <= 0)
					{
						System.Windows.MessageBox.Show("Khong tim thay beam phu nao de chuyen doi cho beam hien tai.", "Thong bao");
						return;
					}
					gkVUlA4fg0L();
					UpdateCanvas();
					SaveGroupConfig(A1qUmoeWtJt);
					System.Windows.MessageBox.Show($"Da chuyen {num} beam phu thanh support cho beam hien tai.", "Thong bao");
				}
				return;
			}
			if (jM4UxEaMSmm.BeamGroups != null)
			{
				foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
				{
					int num3 = ConvertSecondaryToSupportForGroup(beamGroup);
					if (num3 > 0)
					{
						num += num3;
						num2++;
					}
				}
			}
			if (num2 > 0)
			{
				B7TUePP4HNS();
				gkVUlA4fg0L();
				UpdateCanvas();
				System.Windows.MessageBox.Show($"Da chuyen tong cong {num} beam phu thanh support cho {num2} beam trong du an.", "Thong bao");
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay beam phu nao de chuyen doi trong ca du an.", "Thong bao");
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error chuyen doi: " + ex.Message, "Error");
		}
	}

	private void s0YUeKS2w8q(object object_4)
	{
		if (object_4 is SecondaryBeamInfo item)
		{
			jM4UxEaMSmm.SecondaryBeams.Remove(item);
			UpdateCanvas();
			SaveGroupConfig(A1qUmoeWtJt);
		}
	}

	private void pSAUeERGjnw(object object_4)
	{
		try
		{
			List<EQIQXkZKMPYgF6qKicej> list = new List<EQIQXkZKMPYgF6qKicej>();
			if (object_4 is IList list2)
			{
				foreach (object item2 in list2)
				{
					if (item2 is EQIQXkZKMPYgF6qKicej item)
					{
						list.Add(item);
					}
				}
			}
			if (list.Count == 0)
			{
				System.Windows.MessageBox.Show("Chua chon dam phu nao de xoa.", "Thong bao");
			}
			else
			{
				if (System.Windows.MessageBox.Show($"Ban co chac muon xoa {list.Count} dam phu da chon?", "Xac nhan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
				{
					return;
				}
				int num = 0;
				foreach (EQIQXkZKMPYgF6qKicej item3 in list)
				{
					if (jM4UxEaMSmm.SecondaryBeams.Contains(item3.Reference))
					{
						jM4UxEaMSmm.SecondaryBeams.Remove(item3.Reference);
						num++;
					}
				}
				if (num > 0)
				{
					UpdateCanvas();
					SaveGroupConfig(A1qUmoeWtJt);
				}
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error xoï¿½ beam ph?: " + ex.Message);
		}
	}

	private void PromoteSecondaryToSupport(object param)
	{
		if (!(param is SecondaryBeamInfo secondaryBeamInfo))
		{
			return;
		}
		aG2UeWDpS0h(A1qUmoeWtJt);
		double num = 0.0;
		BeamSpanModelV2 beamSpanModelV22 = null;
		double num2 = 0.0;
		foreach (BeamSpanModelV2 span in jM4UxEaMSmm.Spans)
		{
			double num3 = span.Length / 304.8;
			if (secondaryBeamInfo.CenterParam < num || !(secondaryBeamInfo.CenterParam <= num + num3))
			{
				num += num3;
				continue;
			}
			beamSpanModelV22 = span;
			num2 = secondaryBeamInfo.CenterParam - num;
			break;
		}
		if (beamSpanModelV22 == null)
		{
			System.Windows.MessageBox.Show($"Khï¿½ng tï¿½m th?y span ch?a beam ph? nï¿½y (Param: {secondaryBeamInfo.CenterParam}).");
			return;
		}
		jM4UxEaMSmm.SecondaryBeams.Remove(secondaryBeamInfo);
		XYZ xYZ = beamSpanModelV22.StartPoint + (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize() * num2;
		BeamSpanModelV2 beamSpanModelV23 = new BeamSpanModelV2
		{
			Index = beamSpanModelV22.Index,
			StartPoint = beamSpanModelV22.StartPoint,
			EndPoint = xYZ,
			LeftSupportWidth = beamSpanModelV22.LeftSupportWidth,
			RightSupportWidth = secondaryBeamInfo.Width,
			Width = beamSpanModelV22.Width,
			Height = beamSpanModelV22.Height,
			Mark = beamSpanModelV22.Mark,
			BeamElement = beamSpanModelV22.BeamElement
		};
		beamSpanModelV23.Length = (beamSpanModelV23.EndPoint - beamSpanModelV23.StartPoint).GetLength() * 304.8;
		BeamSpanModelV2 beamSpanModelV24 = new BeamSpanModelV2
		{
			Index = beamSpanModelV22.Index + 1,
			StartPoint = xYZ,
			EndPoint = beamSpanModelV22.EndPoint,
			LeftSupportWidth = secondaryBeamInfo.Width,
			RightSupportWidth = beamSpanModelV22.RightSupportWidth,
			Width = beamSpanModelV22.Width,
			Height = beamSpanModelV22.Height,
			Mark = beamSpanModelV22.Mark,
			BeamElement = beamSpanModelV22.BeamElement
		};
		beamSpanModelV24.Length = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).GetLength() * 304.8;
		int index = beamSpanModelV22.Index;
		jM4UxEaMSmm.Spans[index] = beamSpanModelV23;
		jM4UxEaMSmm.Spans.Insert(index + 1, beamSpanModelV24);
		for (int i = 0; i < jM4UxEaMSmm.Spans.Count; i++)
		{
			jM4UxEaMSmm.Spans[i].Index = i;
		}
		jM4UxEaMSmm.SupportLabels.Clear();
		for (int j = 0; j <= jM4UxEaMSmm.Spans.Count; j++)
		{
			jM4UxEaMSmm.SupportLabels.Add((j + 1).ToString());
		}
		PopulateSupportDisplayList();
		jM4UxEaMSmm.RebarSets.Clear();
		jM4UxEaMSmm.StructuralStirrupList.Clear();
		if (A1qUmoeWtJt != null)
		{
			A1qUmoeWtJt.RebarSets.Clear();
			A1qUmoeWtJt.StructuralStirrupList.Clear();
		}
		gkVUlA4fg0L();
		SaveGroupConfig(A1qUmoeWtJt);
	}

	private void qVoUe4RLbgb(string string_25)
	{
		if (string.IsNullOrEmpty(string_25))
		{
			return;
		}
		CurrentMode = string_25;
		if (string_25 == "StructuralStirrup")
		{
			IsStirrupTabSelected = false;
			IsTopTabSelected = false;
			IsBottomTabSelected = false;
			IsAddRebarTabSelected = false;
			IsSideBarTabSelected = false;
			OnPropertyChanged("IsStructuralStirrupTabSelected");
			if (jM4UxEaMSmm.StructuralStirrupList.Count == 0)
			{
				RebarHookType selectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				for (int num = 0; num < jM4UxEaMSmm.Spans.Count; num++)
				{
					BeamStructuralStirrupModel item = new BeamStructuralStirrupModel
					{
						SpanIndex = num,
						SpanName = $"Span {num + 1}",
						Diameter = "D6",
						SpacingSupport = 100.0,
						SpacingCenter = 200.0,
						DistributionType = StirrupDistributionType.Files3Zone,
						SelectedHook = selectedHook
					};
					jM4UxEaMSmm.StructuralStirrupList.Add(item);
				}
			}
			if (jM4UxEaMSmm.StructuralStirrupList.Count > 0)
			{
				SelectedStructuralStirrup = jM4UxEaMSmm.StructuralStirrupList[0];
			}
			OnPropertyChanged("StructuralStirrupList");
			d25UxUVFIMl.Clear();
			FbRUlitQF4q();
			return;
		}
		BeamRebarType r9UUmUTD2t = BeamRebarType.TopMain;
		switch (string_25)
		{
		case "Stirrup":
			r9UUmUTD2t = BeamRebarType.Stirrup;
			break;
		case "BottomAdd":
			r9UUmUTD2t = BeamRebarType.BottomAdd;
			break;
		case "BottomMain":
			r9UUmUTD2t = BeamRebarType.BottomMain;
			break;
		case "TopMain":
			r9UUmUTD2t = BeamRebarType.TopMain;
			break;
		case "Side":
			r9UUmUTD2t = BeamRebarType.SideBar;
			break;
		case "TopAdd":
			r9UUmUTD2t = BeamRebarType.TopAdd;
			break;
		}
		R9UUmUTD2t1 = r9UUmUTD2t;
		int count = jM4UxEaMSmm.Spans.Count;
		foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
		{
			if (rebarSet.StartSupportIndex < 0)
			{
				rebarSet.StartSupportIndex = 0;
			}
			if (rebarSet.StartSupportIndex > count)
			{
				rebarSet.StartSupportIndex = count;
			}
			if (rebarSet.EndSupportIndex < 0)
			{
				rebarSet.EndSupportIndex = 0;
			}
			if (rebarSet.EndSupportIndex > count)
			{
				rebarSet.EndSupportIndex = count;
			}
		}
		RefreshRebarList();
		if (RebarList.Count <= 0)
		{
			CurrentRebarSet = null;
		}
		else
		{
			CurrentRebarSet = RebarList[0];
		}
		IsStirrupTabSelected = false;
		IsTopTabSelected = false;
		IsBottomTabSelected = false;
		IsAddRebarTabSelected = false;
		IsSideBarTabSelected = false;
		OnPropertyChanged("IsStructuralStirrupTabSelected");
		switch (string_25)
		{
		case "TopAdd":
		{
			IsTopTabSelected = true;
			IsAddRebarTabSelected = true;
			int kZYZKI5x3ga = jM4UxEaMSmm.Spans.Count + 1;
			foreach (RebarSetModel item2 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.StartSupportIndex >= kZYZKI5x3ga).ToList())
			{
				jM4UxEaMSmm.RebarSets.Remove(item2);
			}
			RefreshRebarList();
			if (RebarList.Count > 0)
			{
				CurrentRebarSet = RebarList[0];
			}
			break;
		}
		case "BottomAdd":
			IsBottomTabSelected = true;
			IsAddRebarTabSelected = true;
			foreach (RebarSetModel item3 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type == BeamRebarType.BottomAdd && rebarSetModel_0.StartSupportIndex >= jM4UxEaMSmm.Spans.Count).ToList())
			{
				jM4UxEaMSmm.RebarSets.Remove(item3);
			}
			RefreshRebarList();
			if (RebarList.Count > 0)
			{
				CurrentRebarSet = RebarList[0];
			}
			break;
		default:
			if (string_25.Contains("Top"))
			{
				IsTopTabSelected = true;
			}
			else if (string_25.Contains("Bottom"))
			{
				IsBottomTabSelected = true;
			}
			break;
		case "Side":
			IsSideBarTabSelected = true;
			RefreshRebarList();
			if (RebarList.Count > 0)
			{
				CurrentRebarSet = RebarList[0];
			}
			break;
		case "Stirrup":
			IsStirrupTabSelected = true;
			break;
		}
	}

	private void lJ8UeoWWnqg()
	{
		foreach (RebarSetModel item in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex <= 1).ToList())
		{
			jM4UxEaMSmm.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		if (TopMainQuantity > 0)
		{
			double double_ = TopAnchorMultiplier * (double)TopMainDiameter;
			int int_ = 0;
			for (int num = 0; num < jM4UxEaMSmm.Spans.Count; num++)
			{
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[num];
				bool flag = false;
				if (num > 0)
				{
					BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[num - 1];
					XYZ endPoint = beamSpanModelV23.EndPoint;
					double num2 = tyeUlQjguT5(beamSpanModelV23.BeamElement, endPoint, true);
					XYZ startPoint = beamSpanModelV22.StartPoint;
					if (!(Math.Abs(tyeUlQjguT5(beamSpanModelV22.BeamElement, startPoint, true) - num2) * 304.8 <= 51.0))
					{
						flag = true;
					}
				}
				if (flag)
				{
					FeYUekwrvC5(int_, num, double_, BeamRebarType.TopMain, TopMainQuantity, TopMainDiameter);
					int_ = num;
				}
			}
			FeYUekwrvC5(int_, jM4UxEaMSmm.Spans.Count, double_, BeamRebarType.TopMain, TopMainQuantity, TopMainDiameter);
		}
		foreach (RebarSetModel item2 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex <= 1).ToList())
		{
			jM4UxEaMSmm.RebarSets.Remove(item2);
			if (RebarList.Contains(item2))
			{
				RebarList.Remove(item2);
			}
		}
		if (BottomMainQuantity > 0)
		{
			double double_2 = BottomAnchorMultiplier * (double)BottomMainDiameter;
			int int_2 = 0;
			for (int num3 = 0; num3 < jM4UxEaMSmm.Spans.Count; num3++)
			{
				BeamSpanModelV2 beamSpanModelV24 = jM4UxEaMSmm.Spans[num3];
				bool flag2 = false;
				if (num3 > 0)
				{
					BeamSpanModelV2 beamSpanModelV25 = jM4UxEaMSmm.Spans[num3 - 1];
					XYZ endPoint2 = beamSpanModelV25.EndPoint;
					double num4 = tyeUlQjguT5(beamSpanModelV25.BeamElement, endPoint2, false);
					XYZ startPoint2 = beamSpanModelV24.StartPoint;
					if (Math.Abs(tyeUlQjguT5(beamSpanModelV24.BeamElement, startPoint2, false) - num4) * 304.8 > 51.0)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					FeYUekwrvC5(int_2, num3, double_2, BeamRebarType.BottomMain, BottomMainQuantity, BottomMainDiameter);
					int_2 = num3;
				}
			}
			FeYUekwrvC5(int_2, jM4UxEaMSmm.Spans.Count, double_2, BeamRebarType.BottomMain, BottomMainQuantity, BottomMainDiameter);
		}
		RefreshRebarList();
	}

	private void FeYUekwrvC5(int int_14, int int_15, double double_20, BeamRebarType beamRebarType_1, int int_16, int int_17)
	{
		if (int_15 <= int_14)
		{
			return;
		}
		double num = mqZUM3Ehi3L(int_14);
		double num2 = mqZUM3Ehi3L(int_15);
		bool flag = beamRebarType_1.ToString().Contains("Top");
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = double_20;
		double num6 = double_20;
		BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[int_14];
		bool flag2 = (int_14 == 0 && (!(num > ConcreteCover) || beamSpanModelV22.LeftSupportHeight > 0.0)) || (int_14 > 0 && (jM4UxEaMSmm.Spans[int_14 - 1].RightSupportWidth <= ConcreteCover || jM4UxEaMSmm.Spans[int_14 - 1].RightSupportHeight > 0.0));
		if (flag & flag2)
		{
			double num7 = ((int_14 == 0) ? beamSpanModelV22.Height : jM4UxEaMSmm.Spans[int_14 - 1].Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
			if (!(num7 >= MinBendLength))
			{
				num7 = MinBendLength;
			}
			num3 = Math.Max(MinBendLength, Math.Round(num7 / 10.0) * 10.0);
			num5 = num - ConcreteCover + num3;
		}
		else if (flag && AnchorAtBeamHeight)
		{
			double num8 = ((int_14 == 0) ? beamSpanModelV22.Height : jM4UxEaMSmm.Spans[int_14 - 1].Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
			if (!(num8 >= MinBendLength))
			{
				num8 = MinBendLength;
			}
			num3 = Math.Max(MinBendLength, Math.Round(num8 / 10.0) * 10.0);
			num5 = num - ConcreteCover + num3;
		}
		else if (!flag && AnchorAtBeamHeight)
		{
			num3 = 0.0;
			num5 = ((!(num >= 10.0)) ? 0.0 : (num - ConcreteCover));
		}
		else if (num >= 10.0)
		{
			double num9 = double_20 - (num - ConcreteCover);
			if (num9 > 0.0)
			{
				double num10 = ((int_14 != 0) ? jM4UxEaMSmm.Spans[int_14 - 1].Height : beamSpanModelV22.Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
				double num11 = Math.Round(num9);
				if (!(num11 >= MinBendLength))
				{
					num11 = MinBendLength;
				}
				if (!(num11 <= num10))
				{
					num11 = num10;
				}
				num3 = num11;
				num5 = num - ConcreteCover + num3;
			}
			else
			{
				num3 = 0.0;
				num5 = double_20;
			}
		}
		else
		{
			num3 = 0.0;
			num5 = 0.0;
		}
		BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[int_15 - 1];
		bool flag3 = (int_15 == jM4UxEaMSmm.Spans.Count && (!(num2 > ConcreteCover) || beamSpanModelV23.RightSupportHeight > 0.0)) || (int_15 < jM4UxEaMSmm.Spans.Count && (jM4UxEaMSmm.Spans[int_15 - 1].RightSupportWidth <= ConcreteCover || jM4UxEaMSmm.Spans[int_15 - 1].RightSupportHeight > 0.0));
		if (!(flag & flag3))
		{
			if (!flag || !AnchorAtBeamHeight)
			{
				if (!flag && AnchorAtBeamHeight)
				{
					num4 = 0.0;
					num6 = ((num2 >= 10.0) ? (num2 - ConcreteCover) : 0.0);
				}
				else if (!(num2 < 10.0))
				{
					double num12 = double_20 - (num2 - ConcreteCover);
					if (num12 > 0.0)
					{
						double num13 = ((int_15 == jM4UxEaMSmm.Spans.Count) ? beamSpanModelV23.Height : jM4UxEaMSmm.Spans[int_15 - 1].Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
						double num14 = Math.Round(num12);
						if (num14 < MinBendLength)
						{
							num14 = MinBendLength;
						}
						if (num14 > num13)
						{
							num14 = num13;
						}
						num4 = num14;
						num6 = num2 - ConcreteCover + num4;
					}
					else
					{
						num4 = 0.0;
						num6 = double_20;
					}
				}
				else
				{
					num4 = 0.0;
					num6 = 0.0;
				}
			}
			else
			{
				double num15 = ((int_15 != jM4UxEaMSmm.Spans.Count) ? jM4UxEaMSmm.Spans[int_15 - 1].Height : beamSpanModelV23.Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
				if (num15 < MinBendLength)
				{
					num15 = MinBendLength;
				}
				num4 = Math.Max(MinBendLength, Math.Round(num15 / 10.0) * 10.0);
				num6 = num2 - ConcreteCover + num4;
			}
		}
		else
		{
			double num16 = ((int_15 == jM4UxEaMSmm.Spans.Count) ? beamSpanModelV23.Height : jM4UxEaMSmm.Spans[int_15 - 1].Height) - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - (double)(2 * int_17);
			if (num16 < MinBendLength)
			{
				num16 = MinBendLength;
			}
			num4 = Math.Max(MinBendLength, Math.Round(num16 / 10.0) * 10.0);
			num6 = num2 - ConcreteCover + num4;
		}
		RebarSetModel item = new RebarSetModel
		{
			Type = beamRebarType_1,
			Quantity = int_16,
			Diameter = "D" + int_17,
			StartSupportIndex = int_14,
			EndSupportIndex = int_15,
			AnchorLeft = num5,
			AnchorRight = num6,
			AnchorXLeft = num3,
			AnchorXRight = num4,
			LayerIndex = 1
		};
		jM4UxEaMSmm.RebarSets.Add(item);
	}

	private void ApplySideBar()
	{
		mXKUeYXjc3O();
		RefreshRebarList();
		UpdateCanvas();
		if (A1qUmoeWtJt != null)
		{
			SaveGroupConfig(A1qUmoeWtJt);
		}
	}

	private void jAZUeA4EgBP()
	{
		foreach (RebarSetModel item in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
		{
			jM4UxEaMSmm.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		RefreshRebarList();
		UpdateCanvas();
		if (A1qUmoeWtJt != null)
		{
			SaveGroupConfig(A1qUmoeWtJt);
		}
	}

	private void dCKUeF9ylDB()
	{
		if (SideBarLayers > 0)
		{
			int num = 0;
			int num2 = 0;
			BeamGroupModelV2 a1qUmoeWtJt = A1qUmoeWtJt;
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				bool flag = false;
				foreach (BeamSpanModelV2 span in beamGroup.Spans)
				{
					double num3 = span.Height;
					if (!(num3 > 0.0) && span.BeamElement != null)
					{
						try
						{
							BoundingBoxXYZ boundingBoxXYZ = span.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ != null)
							{
								num3 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
							}
						}
						catch
						{
						}
					}
					if (num3 >= SideBarMinHeight)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					num2++;
					continue;
				}
				foreach (RebarSetModel item2 in beamGroup.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
				{
					beamGroup.RebarSets.Remove(item2);
				}
				List<Tuple<int, int>> list = new List<Tuple<int, int>>();
				int num4 = -1;
				for (int num5 = 0; num5 < beamGroup.Spans.Count; num5++)
				{
					double num6 = beamGroup.Spans[num5].Height;
					if (num6 <= 0.0 && beamGroup.Spans[num5].BeamElement != null)
					{
						try
						{
							BoundingBoxXYZ boundingBoxXYZ2 = beamGroup.Spans[num5].BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ2 != null)
							{
								num6 = Math.Abs(boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
							}
						}
						catch
						{
						}
					}
					if (!(num6 >= SideBarMinHeight))
					{
						if (num4 != -1)
						{
							list.Add(new Tuple<int, int>(num4, num5 - 1));
							num4 = -1;
						}
					}
					else if (num4 == -1)
					{
						num4 = num5;
					}
				}
				if (num4 != -1)
				{
					list.Add(new Tuple<int, int>(num4, beamGroup.Spans.Count - 1));
				}
				foreach (Tuple<int, int> item3 in list)
				{
					for (int num7 = 1; num7 <= SideBarLayers; num7++)
					{
						RebarSetModel item = new RebarSetModel
						{
							Type = BeamRebarType.SideBar,
							Quantity = 2,
							Diameter = "D" + SideBarDiameter,
							StartSupportIndex = item3.Item1,
							EndSupportIndex = item3.Item2 + 1,
							AnchorLeft = SideBarAnchor,
							AnchorRight = SideBarAnchor,
							AnchorXLeft = 0.0,
							AnchorXRight = 0.0,
							LayerIndex = num7,
							SectionIndex = "Layer" + num7
						};
						beamGroup.RebarSets.Add(item);
					}
				}
				SaveGroupConfig(beamGroup);
				num++;
			}
			if (a1qUmoeWtJt != null)
			{
				A1qUmoeWtJt = a1qUmoeWtJt;
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			System.Windows.MessageBox.Show($"Applied sidebar reinforcement to {num} beams (H >= {SideBarMinHeight}mm).\nSkipped {num2} beams (H < {SideBarMinHeight}mm).", "Notification");
		}
		else
		{
			System.Windows.MessageBox.Show("Please select sidebar layers > 0", "Notification");
		}
	}

	private void mXKUeYXjc3O()
	{
		foreach (RebarSetModel item3 in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
		{
			jM4UxEaMSmm.RebarSets.Remove(item3);
			if (RebarList.Contains(item3))
			{
				RebarList.Remove(item3);
			}
		}
		if (SideBarLayers <= 0)
		{
			return;
		}
		bool flag = false;
		double num = 0.0;
		foreach (BeamSpanModelV2 span in jM4UxEaMSmm.Spans)
		{
			double num2 = span.Height;
			if (num2 <= 0.0 && span.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = span.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						num2 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num2 > num)
			{
				num = num2;
			}
			if (num2 >= SideBarMinHeight)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		int num3 = -1;
		for (int num4 = 0; num4 < jM4UxEaMSmm.Spans.Count; num4++)
		{
			double num5 = jM4UxEaMSmm.Spans[num4].Height;
			if (num5 <= 0.0 && jM4UxEaMSmm.Spans[num4].BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = jM4UxEaMSmm.Spans[num4].BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ2 != null)
					{
						num5 = Math.Abs(boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (!(num5 >= SideBarMinHeight))
			{
				if (num3 != -1)
				{
					list.Add(new Tuple<int, int>(num3, num4 - 1));
					num3 = -1;
				}
			}
			else if (num3 == -1)
			{
				num3 = num4;
			}
		}
		if (num3 != -1)
		{
			list.Add(new Tuple<int, int>(num3, jM4UxEaMSmm.Spans.Count - 1));
		}
		double sideBarAnchor = SideBarAnchor;
		double sideBarAnchor2 = SideBarAnchor;
		if (SideBarContinuous)
		{
			foreach (Tuple<int, int> item4 in list)
			{
				for (int num6 = 1; num6 <= SideBarLayers; num6++)
				{
					RebarSetModel item = new RebarSetModel
					{
						Type = BeamRebarType.SideBar,
						Quantity = 2,
						Diameter = "D" + SideBarDiameter,
						StartSupportIndex = item4.Item1,
						EndSupportIndex = item4.Item2 + 1,
						AnchorLeft = sideBarAnchor,
						AnchorRight = sideBarAnchor2,
						AnchorXLeft = 0.0,
						AnchorXRight = 0.0,
						LayerIndex = num6,
						SectionIndex = "Layer" + num6
					};
					jM4UxEaMSmm.RebarSets.Add(item);
				}
			}
		}
		else
		{
			int num7 = SideBarStartSpan - 1;
			int num8 = SideBarEndSpan - 1;
			for (int num9 = num7; num9 <= num8; num9++)
			{
				if (num9 < 0 || num9 >= jM4UxEaMSmm.Spans.Count)
				{
					continue;
				}
				bool flag2 = false;
				foreach (Tuple<int, int> item5 in list)
				{
					if (num9 >= item5.Item1 && num9 <= item5.Item2)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					for (int num10 = 1; num10 <= SideBarLayers; num10++)
					{
						RebarSetModel item2 = new RebarSetModel
						{
							Type = BeamRebarType.SideBar,
							Quantity = 2,
							Diameter = "D" + SideBarDiameter,
							StartSupportIndex = num9,
							EndSupportIndex = num9 + 1,
							AnchorLeft = sideBarAnchor,
							AnchorRight = sideBarAnchor2,
							AnchorXLeft = 0.0,
							AnchorXRight = 0.0,
							LayerIndex = num10,
							SectionIndex = "Span" + (num9 + 1) + "_Layer" + num10
						};
						jM4UxEaMSmm.RebarSets.Add(item2);
					}
				}
			}
		}
		RefreshRebarList();
	}

	private void dtoUed7WDHV()
	{
		if (SelectedClosedStirrupHook == null && AllHookTypes.Count > 0)
		{
			SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		if (SelectedOpenStirrupHook == null && AllHookTypes.Count > 0)
		{
			SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		if (new BeamSettingWindow
		{
			DataContext = this
		}.ShowDialog() != true)
		{
			return;
		}
		SaveCurrentSettings();
		if (jM4UxEaMSmm?.BeamGroups != null)
		{
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				RecalculateAnchorsForGroup(beamGroup);
			}
		}
		if (A1qUmoeWtJt != null)
		{
			RecalculateAnchorsForGroup(A1qUmoeWtJt);
		}
		if (jM4UxEaMSmm?.RebarSets != null)
		{
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				RecalculateAnchorage(rebarSet);
			}
		}
		RefreshRebarList();
		aFnUl34aE3a();
		FbRUlitQF4q();
	}

	private void TjmUepMD7kv()
	{
		Window wDSZK71aiYP = new Window
		{
			Title = "Rebar Type List",
			Width = 350.0,
			Height = 400.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ResizeMode = ResizeMode.NoResize
		};
		StackPanel e1KZK1IeLXe = new StackPanel
		{
			Margin = new Thickness(15.0)
		};
		TextBlock element = new TextBlock
		{
			Text = "Select rebar types to create:",
			FontWeight = FontWeights.Bold,
			FontSize = 14.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
		};
		e1KZK1IeLXe.Children.Add(element);
		foreach (JesDmlZKsjsL3jpK9UJI OBlZKgB5s6G in RebarTypeCheckList)
		{
			System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox
			{
				Content = OBlZKgB5s6G.DisplayName,
				IsChecked = OBlZKgB5s6G.IsChecked,
				Margin = new Thickness(0.0, 5.0, 0.0, 5.0),
				FontSize = 12.0
			};
			checkBox.Checked += (object sender, RoutedEventArgs e) =>
			{
				OBlZKgB5s6G.IsChecked = true;
			};
			checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
			{
				OBlZKgB5s6G.IsChecked = false;
			};
			e1KZK1IeLXe.Children.Add(checkBox);
		}
		e1KZK1IeLXe.Children.Add(new Separator
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 10.0)
		});
		System.Windows.Controls.CheckBox checkBox2 = new System.Windows.Controls.CheckBox
		{
			Content = "Structural Stirrup",
			IsChecked = CreateStructuralStirrup,
			Margin = new Thickness(0.0, 5.0, 0.0, 5.0),
			FontSize = 12.0
		};
		checkBox2.Checked += (object sender, RoutedEventArgs e) =>
		{
			CreateStructuralStirrup = true;
		};
		checkBox2.Unchecked += (object sender, RoutedEventArgs e) =>
		{
			CreateStructuralStirrup = false;
		};
		e1KZK1IeLXe.Children.Add(checkBox2);
		e1KZK1IeLXe.Children.Add(new Border
		{
			Height = 20.0
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = System.Windows.Controls.Orientation.Horizontal,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center
		};
		System.Windows.Controls.Button button = new System.Windows.Controls.Button
		{
			Content = "Select all",
			Width = 80.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (JesDmlZKsjsL3jpK9UJI rebarTypeCheck in RebarTypeCheckList)
			{
				rebarTypeCheck.IsChecked = true;
			}
			CreateStructuralStirrup = true;
			foreach (object child in e1KZK1IeLXe.Children)
			{
				if (child is System.Windows.Controls.CheckBox checkBox3)
				{
					checkBox3.IsChecked = true;
				}
			}
		};
		stackPanel.Children.Add(button);
		System.Windows.Controls.Button button2 = new System.Windows.Controls.Button
		{
			Content = "Deselect all",
			Width = 80.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (JesDmlZKsjsL3jpK9UJI rebarTypeCheck2 in RebarTypeCheckList)
			{
				rebarTypeCheck2.IsChecked = false;
			}
			CreateStructuralStirrup = false;
			foreach (object child2 in e1KZK1IeLXe.Children)
			{
				if (child2 is System.Windows.Controls.CheckBox checkBox3)
				{
					checkBox3.IsChecked = false;
				}
			}
		};
		stackPanel.Children.Add(button2);
		System.Windows.Controls.Button button3 = new System.Windows.Controls.Button
		{
			Content = "Close",
			Width = 60.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			wDSZK71aiYP.Close();
		};
		stackPanel.Children.Add(button3);
		e1KZK1IeLXe.Children.Add(stackPanel);
		wDSZK71aiYP.Content = e1KZK1IeLXe;
		wDSZK71aiYP.ShowDialog();
	}

	private void R4PUetJD5nq(object object_4 = null)
	{
		int num = 0;
		if (!string.IsNullOrEmpty(SelectedSectionView) && SelectedSectionView.StartsWith("Span") && int.TryParse(SelectedSectionView.Replace("Span", "").Trim(), out var result))
		{
			num = result - 1;
		}
		if (num < 0)
		{
			num = 0;
		}
		if (jM4UxEaMSmm?.Spans != null && num >= jM4UxEaMSmm.Spans.Count)
		{
			num = jM4UxEaMSmm.Spans.Count - 1;
		}
		RebarSetModel rebarSetModel;
		if (CurrentRebarSet == null)
		{
			int quantity = 2;
			string diameter = BarDiameters.FirstOrDefault() ?? "D20";
			switch (R9UUmUTD2t1)
			{
			case BeamRebarType.Stirrup:
				diameter = "D" + StirrupDiameter;
				break;
			case BeamRebarType.BottomMain:
				quantity = ((BottomMainQuantity <= 0) ? 2 : BottomMainQuantity);
				diameter = "D" + BottomMainDiameter;
				break;
			case BeamRebarType.TopMain:
				quantity = ((TopMainQuantity <= 0) ? 2 : TopMainQuantity);
				diameter = "D" + TopMainDiameter;
				break;
			case BeamRebarType.TopAdd:
				quantity = ((TopAddQuantity <= 0) ? 2 : TopAddQuantity);
				diameter = "D" + TopAddDiameter;
				break;
			case BeamRebarType.BottomAdd:
				quantity = ((BottomAddQuantity <= 0) ? 2 : BottomAddQuantity);
				diameter = "D" + BottomAddDiameter;
				break;
			}
			int startSupportIndex = 0;
			int endSupportIndex = Math.Max(1, jM4UxEaMSmm.Spans.Count);
			if (R9UUmUTD2t1 != BeamRebarType.TopAdd)
			{
				if (R9UUmUTD2t1 == BeamRebarType.BottomAdd || R9UUmUTD2t1 == BeamRebarType.Stirrup || R9UUmUTD2t1 == BeamRebarType.SideBar)
				{
					startSupportIndex = num;
					endSupportIndex = num + 1;
				}
			}
			else
			{
				startSupportIndex = num;
				endSupportIndex = Math.Min(num + 1, jM4UxEaMSmm.Spans.Count);
			}
			rebarSetModel = new RebarSetModel
			{
				Type = R9UUmUTD2t1,
				Quantity = quantity,
				Diameter = diameter,
				StartSupportIndex = startSupportIndex,
				EndSupportIndex = endSupportIndex,
				AnchorLeft = 0.0,
				AnchorRight = 0.0,
				AnchorXLeft = 0.0,
				AnchorXRight = 0.0,
				SectionIndex = null,
				LayerIndex = 1
			};
			RecalculateAnchorage(rebarSetModel);
		}
		else
		{
			rebarSetModel = new RebarSetModel
			{
				Type = CurrentRebarSet.Type,
				Quantity = CurrentRebarSet.Quantity,
				Diameter = CurrentRebarSet.Diameter,
				StartSupportIndex = CurrentRebarSet.StartSupportIndex,
				EndSupportIndex = CurrentRebarSet.EndSupportIndex,
				AnchorLeft = CurrentRebarSet.AnchorLeft,
				AnchorRight = CurrentRebarSet.AnchorRight,
				AnchorXLeft = CurrentRebarSet.AnchorXLeft,
				AnchorXRight = CurrentRebarSet.AnchorXRight,
				SectionIndex = CurrentRebarSet.SectionIndex,
				LayerIndex = CurrentRebarSet.LayerIndex
			};
		}
		if (object_4 != null && int.TryParse(object_4.ToString(), out var result2))
		{
			rebarSetModel.LayerIndex = result2;
		}
		jM4UxEaMSmm.RebarSets.Add(rebarSetModel);
		if (rebarSetModel.Type != BeamRebarType.TopAdd)
		{
			if (rebarSetModel.Type == BeamRebarType.BottomAdd)
			{
				n70UMRAHWk9();
			}
		}
		else
		{
			cbgUMP2jFuU();
		}
		RefreshRebarList();
		if (A1qUmoeWtJt != null && !A1qUmoeWtJt.RebarSets.Contains(rebarSetModel))
		{
			A1qUmoeWtJt.RebarSets.Add(rebarSetModel);
		}
		CurrentRebarSet = rebarSetModel;
		UpdateCanvas();
	}

	private void EXjUeztp3AW()
	{
		if (CurrentRebarSet != null)
		{
			jM4UxEaMSmm.RebarSets.Remove(CurrentRebarSet);
			if (RebarList.Contains(CurrentRebarSet))
			{
				RebarList.Remove(CurrentRebarSet);
			}
			UpdateCanvas();
		}
	}

	public void IjSUlVumCN1(IList<RebarSetModel> ilist_1)
	{
		if (ilist_1 == null || ilist_1.Count == 0)
		{
			return;
		}
		foreach (RebarSetModel item in ilist_1)
		{
			jM4UxEaMSmm.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		CurrentRebarSet = RebarList.FirstOrDefault();
		UpdateCanvas();
	}

	public void lQaUln5nFsG(double double_20, double double_21)
	{
		if (CurrentMode != "StructuralStirrup" || jM4UxEaMSmm == null || jM4UxEaMSmm.Spans == null || jM4UxEaMSmm.Spans.Count == 0)
		{
			return;
		}
		int dZLZK4uGWHt = 0;
		if (!string.IsNullOrEmpty(SelectedSectionView) && SelectedSectionView.StartsWith("Span"))
		{
			int.TryParse(SelectedSectionView.Replace("Span", "").Trim(), out var result);
			dZLZK4uGWHt = result - 1;
		}
		if (dZLZK4uGWHt < 0)
		{
			dZLZK4uGWHt = 0;
		}
		if (dZLZK4uGWHt >= jM4UxEaMSmm.Spans.Count)
		{
			dZLZK4uGWHt = 0;
		}
		BeamStructuralStirrupModel beamStructuralStirrupModel = jM4UxEaMSmm.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == dZLZK4uGWHt);
		if (beamStructuralStirrupModel == null)
		{
			beamStructuralStirrupModel = new BeamStructuralStirrupModel
			{
				SpanIndex = dZLZK4uGWHt,
				SpanName = $"Span {dZLZK4uGWHt + 1}",
				Diameter = "D8",
				SpacingSupport = 100.0,
				SpacingCenter = 200.0,
				HDiameter = "D8",
				HSpacing = 300.0
			};
			jM4UxEaMSmm.StructuralStirrupList.Add(beamStructuralStirrupModel);
		}
		SelectedStructuralStirrup = beamStructuralStirrupModel;
		if (!(double_21 < 10.0) && double_21 <= 38.0)
		{
			int P2FZKAk8Mgu = (int)Math.Floor(double_20 / 130.0);
			List<IGrouping<double, int>> list = (from i in (from i in Enumerable.Range(0, uVfUxH9rF1k.Count)
					where (int)Math.Floor(uVfUxH9rF1k[i].X / 130.0) == P2FZKAk8Mgu && i < DsDUxL2MvUs.Count
					select i).ToList()
				where DsDUxL2MvUs[i].Item2 && DsDUxL2MvUs[i].Item3 == 1
				group i by Math.Round(uVfUxH9rF1k[i].X) into g
				orderby g.Key
				select g).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				double key = list[num].Key;
				if (Math.Abs(double_20 - key) < 18.0)
				{
					int item = num + 1;
					List<int> list2 = CwSUlUYpavq(beamStructuralStirrupModel.VerticalIndicesString);
					List<Tuple<int, int>> list_ = VLVUlL0JkH7(beamStructuralStirrupModel.VerticalIndicesString);
					if (list2.Contains(item))
					{
						list2.Remove(item);
					}
					else
					{
						list2.Add(item);
					}
					list2.Sort();
					beamStructuralStirrupModel.VerticalIndicesString = t7IUlCGe18s(list2, list_);
					if (string.IsNullOrEmpty(beamStructuralStirrupModel.Diameter))
					{
						beamStructuralStirrupModel.Diameter = "D8";
					}
					SelectedVerticalStirrup = beamStructuralStirrupModel;
					d25UxUVFIMl.Clear();
					FbRUlitQF4q();
					return;
				}
			}
		}
		List<double> list3 = (from pt in uVfUxH9rF1k
			group pt by Math.Round(pt.Y) into g
			orderby g.Key
			select g.Key).ToList();
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			double num3 = list3[num2];
			if (Math.Abs(double_21 - num3) >= 15.0)
			{
				continue;
			}
			int num4 = (int)Math.Floor(double_20 / 130.0);
			double num5 = 20 + num4 * 130;
			if (double_20 >= num5 - 35.0 && double_20 <= num5 - 5.0)
			{
				int item2 = num2 + 1;
				List<int> list4 = CwSUlUYpavq(beamStructuralStirrupModel.HorizontalIndicesString);
				if (list4.Contains(item2))
				{
					list4.Remove(item2);
				}
				else
				{
					list4.Add(item2);
				}
				list4.Sort();
				beamStructuralStirrupModel.HorizontalIndicesString = string.Join(",", list4);
				if (string.IsNullOrEmpty(beamStructuralStirrupModel.HDiameter))
				{
					beamStructuralStirrupModel.HDiameter = "D8";
				}
				if (!(beamStructuralStirrupModel.HSpacing > 0.0))
				{
					beamStructuralStirrupModel.HSpacing = 300.0;
				}
				SelectedHorizontalStirrup = beamStructuralStirrupModel;
				d25UxUVFIMl.Clear();
				FbRUlitQF4q();
				return;
			}
		}
		double num6 = 25.0;
		int num7 = -1;
		double num8 = double.MaxValue;
		for (int num9 = 0; num9 < uVfUxH9rF1k.Count; num9++)
		{
			RebarLabelAnchorV2 rebarLabelAnchorV2 = uVfUxH9rF1k[num9];
			double num10 = Math.Sqrt(Math.Pow(rebarLabelAnchorV2.X - double_20, 2.0) + Math.Pow(rebarLabelAnchorV2.Y - double_21, 2.0));
			if (!(num10 >= num6) && num10 < num8)
			{
				num8 = num10;
				num7 = num9;
			}
		}
		if (num7 == -1)
		{
			return;
		}
		if (d25UxUVFIMl.Contains(num7))
		{
			d25UxUVFIMl.Remove(num7);
			FbRUlitQF4q();
			return;
		}
		d25UxUVFIMl.Add(num7);
		FbRUlitQF4q();
		if (d25UxUVFIMl.Count == 2)
		{
			int int_ = d25UxUVFIMl[0];
			int int_2 = d25UxUVFIMl[1];
			d25UxUVFIMl.Clear();
			eUqUlHwVaYo(beamStructuralStirrupModel, int_, int_2);
			FbRUlitQF4q();
		}
	}

	private (int, int, int) mAFUls5iSH3(int int_14)
	{
		if (int_14 < 0 || int_14 >= uVfUxH9rF1k.Count || int_14 >= DsDUxL2MvUs.Count)
		{
			return (-1, -1, -1);
		}
		RebarLabelAnchorV2 p = uVfUxH9rF1k[int_14];
		Tuple<double, bool, int> tuple = DsDUxL2MvUs[int_14];
		bool item = tuple.Item2;
		_ = tuple.Item3;
		int iQxZEHmBR3M = (int)Math.Floor(p.X / 130.0);
		int item2 = (from pt in uVfUxH9rF1k
			group pt by Math.Round(pt.Y) into g
			orderby g.Key
			select g.Key).ToList().IndexOf(Math.Round(p.Y)) + 1;
		List<int> source = (from i in Enumerable.Range(0, uVfUxH9rF1k.Count)
			where (int)Math.Floor(uVfUxH9rF1k[i].X / 130.0) == iQxZEHmBR3M && i < DsDUxL2MvUs.Count
			select i).ToList();
		int num = -1;
		num = (item ? ((from i in source
			where DsDUxL2MvUs[i].Item2 && DsDUxL2MvUs[i].Item3 == 1
			group i by Math.Round(uVfUxH9rF1k[i].X) into g
			orderby g.Key
			select g).ToList().FindIndex((IGrouping<double, int> g) => Math.Abs(g.Key - p.X) < 3.0) + 1) : ((from i in source
			where !DsDUxL2MvUs[i].Item2 && DsDUxL2MvUs[i].Item3 == 1
			group i by Math.Round(uVfUxH9rF1k[i].X) into g
			orderby g.Key
			select g).ToList().FindIndex((IGrouping<double, int> g) => Math.Abs(g.Key - p.X) < 3.0) + 1));
		return (num, item2, iQxZEHmBR3M);
	}

	private void eUqUlHwVaYo(BeamStructuralStirrupModel beamStructuralStirrupModel_2, int int_14, int int_15)
	{
		if (beamStructuralStirrupModel_2 == null)
		{
			return;
		}
		(int, int, int) tuple = mAFUls5iSH3(int_14);
		(int, int, int) tuple2 = mAFUls5iSH3(int_15);
		if (tuple.Item2 <= 0 || tuple.Item2 != tuple2.Item2 || !(Math.Abs(uVfUxH9rF1k[int_14].Y - uVfUxH9rF1k[int_15].Y) < 6.0))
		{
			var (num, _, _) = tuple;
			var (num2, _, _) = tuple2;
			if (num <= 0 || num2 <= 0)
			{
				return;
			}
			if (num != num2)
			{
				int LXyZELniZ7A = Math.Min(num, num2);
				int wCGZECsxkGn = Math.Max(num, num2);
				List<int> list_ = CwSUlUYpavq(beamStructuralStirrupModel_2.VerticalIndicesString);
				List<Tuple<int, int>> list = VLVUlL0JkH7(beamStructuralStirrupModel_2.VerticalIndicesString);
				Tuple<int, int> tuple5 = list.FirstOrDefault((Tuple<int, int> r) => r.Item1 == LXyZELniZ7A && r.Item2 == wCGZECsxkGn);
				if (tuple5 == null)
				{
					list.Add(Tuple.Create(LXyZELniZ7A, wCGZECsxkGn));
				}
				else
				{
					list.Remove(tuple5);
				}
				beamStructuralStirrupModel_2.VerticalIndicesString = t7IUlCGe18s(list_, list);
			}
			else
			{
				List<int> list2 = CwSUlUYpavq(beamStructuralStirrupModel_2.VerticalIndicesString);
				List<Tuple<int, int>> list_2 = VLVUlL0JkH7(beamStructuralStirrupModel_2.VerticalIndicesString);
				if (list2.Contains(num))
				{
					list2.Remove(num);
				}
				else
				{
					list2.Add(num);
				}
				list2.Sort();
				beamStructuralStirrupModel_2.VerticalIndicesString = t7IUlCGe18s(list2, list_2);
			}
			if (string.IsNullOrEmpty(beamStructuralStirrupModel_2.Diameter))
			{
				beamStructuralStirrupModel_2.Diameter = "D8";
			}
			SelectedVerticalStirrup = beamStructuralStirrupModel_2;
			OnPropertyChanged("SelectedVerticalStirrup");
			OnPropertyChanged("StructuralStirrupList");
		}
		else
		{
			int item = tuple.Item2;
			List<int> list3 = CwSUlUYpavq(beamStructuralStirrupModel_2.HorizontalIndicesString);
			if (list3.Contains(item))
			{
				list3.Remove(item);
			}
			else
			{
				list3.Add(item);
			}
			list3.Sort();
			beamStructuralStirrupModel_2.HorizontalIndicesString = string.Join(",", list3);
			if (string.IsNullOrEmpty(beamStructuralStirrupModel_2.HDiameter))
			{
				beamStructuralStirrupModel_2.HDiameter = "D8";
			}
			if (beamStructuralStirrupModel_2.HSpacing <= 0.0)
			{
				beamStructuralStirrupModel_2.HSpacing = 300.0;
			}
			SelectedHorizontalStirrup = beamStructuralStirrupModel_2;
			OnPropertyChanged("SelectedHorizontalStirrup");
			OnPropertyChanged("StructuralStirrupList");
		}
	}

	private List<int> CwSUlUYpavq(string string_25)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrWhiteSpace(string_25))
		{
			string[] array = string_25.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("-") && int.TryParse(new string(text.Where(char.IsDigit).ToArray()), out var result) && !list.Contains(result))
				{
					list.Add(result);
				}
			}
			list.Sort();
			return list;
		}
		return list;
	}

	private List<Tuple<int, int>> VLVUlL0JkH7(string string_25)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		if (!string.IsNullOrWhiteSpace(string_25))
		{
			string[] array = string_25.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("-"))
				{
					continue;
				}
				string[] array2 = text.Split('-');
				if (array2.Length != 2)
				{
					continue;
				}
				string s = new string(array2[0].Where(char.IsDigit).ToArray());
				string s2 = new string(array2[1].Where(char.IsDigit).ToArray());
				if (int.TryParse(s, out var result) && int.TryParse(s2, out var result2))
				{
					Tuple<int, int> eB2ZEejwTHh = Tuple.Create(Math.Min(result, result2), Math.Max(result, result2));
					if (!list.Any((Tuple<int, int> x) => x.Item1 == eB2ZEejwTHh.Item1 && x.Item2 == eB2ZEejwTHh.Item2))
					{
						list.Add(eB2ZEejwTHh);
					}
				}
			}
			return list;
		}
		return list;
	}

	private string t7IUlCGe18s(List<int> list_6, List<Tuple<int, int>> list_7)
	{
		List<string> list = new List<string>();
		if (list_6 != null)
		{
			foreach (int item in list_6.OrderBy((int x) => x))
			{
				list.Add(item.ToString());
			}
		}
		if (list_7 != null)
		{
			foreach (Tuple<int, int> item2 in list_7.OrderBy((Tuple<int, int> x) => x.Item1))
			{
				list.Add($"{item2.Item1}-{item2.Item2}");
			}
		}
		return string.Join(",", list);
	}

	private void UpdateCanvas()
	{
		BeamBulkObservableCollection<PreviewLineItemV2> beamBulkObservableCollection = CanvasLines as BeamBulkObservableCollection<PreviewLineItemV2>;
		BeamBulkObservableCollection<PreviewTextItemV2> beamBulkObservableCollection2 = CanvasTexts as BeamBulkObservableCollection<PreviewTextItemV2>;
		BeamBulkObservableCollection<PreviewShapeItemV2> beamBulkObservableCollection3 = CanvasShapes as BeamBulkObservableCollection<PreviewShapeItemV2>;
		BeamBulkObservableCollection<PreviewLineItemV2> beamBulkObservableCollection4 = CurrentSectionLines as BeamBulkObservableCollection<PreviewLineItemV2>;
		BeamBulkObservableCollection<PreviewTextItemV2> beamBulkObservableCollection5 = CurrentSectionTexts as BeamBulkObservableCollection<PreviewTextItemV2>;
		beamBulkObservableCollection?.zNnnp4eo7FZ();
		beamBulkObservableCollection2?.zNnnp4eo7FZ();
		beamBulkObservableCollection3?.zNnnp4eo7FZ();
		beamBulkObservableCollection4?.zNnnp4eo7FZ();
		beamBulkObservableCollection5?.zNnnp4eo7FZ();
		try
		{
			aFnUl34aE3a();
			FbRUlitQF4q();
		}
		finally
		{
			beamBulkObservableCollection?.H4fnponLkPa();
			beamBulkObservableCollection2?.H4fnponLkPa();
			beamBulkObservableCollection3?.H4fnponLkPa();
			beamBulkObservableCollection4?.H4fnponLkPa();
			beamBulkObservableCollection5?.H4fnponLkPa();
			OnPropertyChanged("CanvasLines");
			OnPropertyChanged("CanvasTexts");
			OnPropertyChanged("CanvasShapes");
			OnPropertyChanged("CurrentSectionLines");
			OnPropertyChanged("CurrentSectionTexts");
		}
	}

	private void FbRUlitQF4q()
	{
		BeamBulkObservableCollection<PreviewLineItemV2> beamBulkObservableCollection = CurrentSectionLines as BeamBulkObservableCollection<PreviewLineItemV2>;
		BeamBulkObservableCollection<PreviewTextItemV2> beamBulkObservableCollection2 = CurrentSectionTexts as BeamBulkObservableCollection<PreviewTextItemV2>;
		beamBulkObservableCollection?.zNnnp4eo7FZ();
		beamBulkObservableCollection2?.zNnnp4eo7FZ();
		try
		{
			CurrentSectionLines.Clear();
			CurrentSectionTexts.Clear();
			uVfUxH9rF1k.Clear();
			DsDUxL2MvUs.Clear();
			if (string.IsNullOrEmpty(SelectedSectionView) || jM4UxEaMSmm == null || jM4UxEaMSmm.Spans == null || jM4UxEaMSmm.Spans.Count == 0)
			{
				return;
			}
			int suoZE3ZwVPE = 0;
			if (SelectedSectionView.StartsWith("Span"))
			{
				int.TryParse(SelectedSectionView.Replace("Span", "").Trim(), out var result);
				suoZE3ZwVPE = result - 1;
			}
			if (suoZE3ZwVPE < 0)
			{
				suoZE3ZwVPE = 0;
			}
			if (suoZE3ZwVPE >= jM4UxEaMSmm.Spans.Count)
			{
				suoZE3ZwVPE = 0;
			}
			double num = 100.0;
			double num2 = 150.0;
			double num3 = 20.0;
			double double_ = num3;
			double double_2 = 150.0;
			double double_3 = 280.0;
			double num4 = jM4UxEaMSmm.Spans[suoZE3ZwVPE].Width;
			_ = jM4UxEaMSmm.Spans[suoZE3ZwVPE].Height;
			if (!(num4 >= 100.0))
			{
				num4 = 200.0;
			}
			double num5 = num / num4;
			int qh6ZETyd7IT = suoZE3ZwVPE;
			int FkCZEZbs2mD = suoZE3ZwVPE + 1;
			string text = ((jM4UxEaMSmm.SupportLabels == null || qh6ZETyd7IT >= jM4UxEaMSmm.SupportLabels.Count) ? $"G{qh6ZETyd7IT + 1}" : jM4UxEaMSmm.SupportLabels[qh6ZETyd7IT]);
			string text2 = ((jM4UxEaMSmm.SupportLabels != null && FkCZEZbs2mD < jM4UxEaMSmm.SupportLabels.Count) ? jM4UxEaMSmm.SupportLabels[FkCZEZbs2mD] : $"G{FkCZEZbs2mD + 1}");
			nNxUl9xja2F(double_, num3, num, num2, text + " (Gối Trái)", num5, "1");
			nNxUl9xja2F(double_2, num3, num, num2, $"Nhịp {suoZE3ZwVPE + 1}", num5, "2");
			nNxUl9xja2F(double_3, num3, num, num2, text2 + " (Gối Phải)", num5, "3");
			List<RebarSetModel> source = jM4UxEaMSmm.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.TopMain || rebarSetModel.Type == BeamRebarType.TopAdd).ToList();
			List<RebarSetModel> source2 = jM4UxEaMSmm.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.BottomMain || rebarSetModel.Type == BeamRebarType.BottomAdd).ToList();
			List<RebarSetModel> list_ = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type == BeamRebarType.TopMain)
				{
					if (rebarSetModel.StartSupportIndex > qh6ZETyd7IT)
					{
						return false;
					}
					return rebarSetModel.EndSupportIndex > qh6ZETyd7IT;
				}
				if (rebarSetModel.Type != BeamRebarType.TopAdd)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex == qh6ZETyd7IT && rebarSetModel.AnchorRight > 0.0;
			}).ToList();
			List<RebarSetModel> list_2 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.BottomMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex <= suoZE3ZwVPE && rebarSetModel.EndSupportIndex > suoZE3ZwVPE;
			}).ToList();
			LR0UlxF9PPi(list_, double_, num3, num, true, num5);
			LR0UlxF9PPi(list_2, double_, num3 + num2, num, false, num5);
			List<RebarSetModel> list_3 = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.TopMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex <= suoZE3ZwVPE && rebarSetModel.EndSupportIndex > suoZE3ZwVPE;
			}).ToList();
			List<RebarSetModel> list_4 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.BottomMain)
				{
					if (rebarSetModel.Type != BeamRebarType.BottomAdd)
					{
						return false;
					}
					return rebarSetModel.StartSupportIndex == suoZE3ZwVPE;
				}
				return rebarSetModel.StartSupportIndex <= suoZE3ZwVPE && rebarSetModel.EndSupportIndex > suoZE3ZwVPE;
			}).ToList();
			LR0UlxF9PPi(list_3, double_2, num3, num, true, num5);
			LR0UlxF9PPi(list_4, double_2, num3 + num2, num, false, num5);
			List<RebarSetModel> list_5 = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.TopMain)
				{
					if (rebarSetModel.Type != BeamRebarType.TopAdd)
					{
						return false;
					}
					if (rebarSetModel.StartSupportIndex != FkCZEZbs2mD)
					{
						return false;
					}
					return rebarSetModel.AnchorLeft > 0.0;
				}
				return rebarSetModel.StartSupportIndex < FkCZEZbs2mD && rebarSetModel.EndSupportIndex >= FkCZEZbs2mD;
			}).ToList();
			List<RebarSetModel> list_6 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.BottomMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex < FkCZEZbs2mD && rebarSetModel.EndSupportIndex >= FkCZEZbs2mD;
			}).ToList();
			LR0UlxF9PPi(list_5, double_3, num3, num, true, num5);
			LR0UlxF9PPi(list_6, double_3, num3 + num2, num, false, num5);
			List<RebarSetModel> list_7 = jM4UxEaMSmm.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.SideBar && rebarSetModel.StartSupportIndex <= suoZE3ZwVPE && rebarSetModel.EndSupportIndex > suoZE3ZwVPE).ToList();
			m5OUlel6X5W(list_7, double_, num3, num, num2, num5);
			m5OUlel6X5W(list_7, double_2, num3, num, num2, num5);
			m5OUlel6X5W(list_7, double_3, num3, num, num2, num5);
			if (!(CurrentMode == "StructuralStirrup"))
			{
				return;
			}
			List<double> N9eZEPiObd2 = (from p in uVfUxH9rF1k
				group p by Math.Round(p.Y) into g
				orderby g.Key
				select g.Key).ToList();
			foreach (IGrouping<double, int> item3 in (from int_14 in Enumerable.Range(0, uVfUxH9rF1k.Count)
				group int_14 by Math.Floor(uVfUxH9rF1k[int_14].X / 130.0)).ToList())
			{
				List<int> list = item3.ToList();
				if (list.Count == 0)
				{
					continue;
				}
				List<IGrouping<double, int>> list2 = (from int_14 in list
					where DsDUxL2MvUs[int_14].Item2 && DsDUxL2MvUs[int_14].Item3 == 1
					group int_14 by Math.Round(uVfUxH9rF1k[int_14].X) into g
					orderby g.Key
					select g).ToList();
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					int index = list2[num6].First();
					RebarLabelAnchorV2 rebarLabelAnchorV2 = uVfUxH9rF1k[index];
					CurrentSectionTexts.Add(new PreviewTextItemV2
					{
						X = rebarLabelAnchorV2.X - 3.0,
						Y = num3 - 18.0,
						Text = (num6 + 1).ToString(),
						Color = "DarkGreen",
						FontSize = 11.0
					});
				}
				foreach (IGrouping<double, int> item4 in (from int_14 in list
					group int_14 by Math.Round(uVfUxH9rF1k[int_14].Y) into g
					orderby g.Key
					select g).ToList())
				{
					double x = item4.ToList().Min((int int_14) => uVfUxH9rF1k[int_14].X) - ConcreteCover * num5 - 20.0;
					int num7 = N9eZEPiObd2.IndexOf(item4.Key) + 1;
					CurrentSectionTexts.Add(new PreviewTextItemV2
					{
						X = x,
						Y = item4.Key - 8.0,
						Text = num7.ToString(),
						Color = "DarkGreen",
						FontSize = 11.0
					});
				}
			}
			if (d25UxUVFIMl.Count == 1 && d25UxUVFIMl[0] < uVfUxH9rF1k.Count)
			{
				RebarLabelAnchorV2 rebarLabelAnchorV22 = uVfUxH9rF1k[d25UxUVFIMl[0]];
				cLCUlJd2h6N(rebarLabelAnchorV22.X, rebarLabelAnchorV22.Y, 8.0, "Orange", CurrentSectionLines);
			}
			ObservableCollection<BeamStructuralStirrupModel> structuralStirrupList = jM4UxEaMSmm.StructuralStirrupList;
			object obj;
			if (structuralStirrupList != null)
			{
				obj = structuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == suoZE3ZwVPE);
				if (obj != null)
				{
					goto IL_0393;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedStructuralStirrup;
			goto IL_0393;
			IL_0393:
			BeamStructuralStirrupModel beamStructuralStirrupModel = (BeamStructuralStirrupModel)obj;
			if (beamStructuralStirrupModel == null)
			{
				return;
			}
			if ((beamStructuralStirrupModel.VerticalIndicesList != null && beamStructuralStirrupModel.VerticalIndicesList.Count > 0) || (beamStructuralStirrupModel.VerticalClosedRanges != null && beamStructuralStirrupModel.VerticalClosedRanges.Count > 0))
			{
				foreach (IGrouping<double, int> item5 in (from int_14 in Enumerable.Range(0, uVfUxH9rF1k.Count)
					group int_14 by Math.Floor(uVfUxH9rF1k[int_14].X / 130.0)).ToList())
				{
					List<int> source3 = item5.ToList();
					List<IGrouping<double, int>> list3 = (from int_14 in source3
						where DsDUxL2MvUs[int_14].Item2 && DsDUxL2MvUs[int_14].Item3 == 1
						group int_14 by Math.Round(uVfUxH9rF1k[int_14].X) into g
						orderby g.Key
						select g).ToList();
					List<IGrouping<double, int>> list4 = (from int_14 in source3
						where !DsDUxL2MvUs[int_14].Item2 && DsDUxL2MvUs[int_14].Item3 == 1
						group int_14 by Math.Round(uVfUxH9rF1k[int_14].X) into g
						orderby g.Key
						select g).ToList();
					int count = list3.Count;
					int count2 = list4.Count;
					List<Tuple<int, int>> list5 = new List<Tuple<int, int>>();
					if (beamStructuralStirrupModel.VerticalIndicesList != null)
					{
						foreach (int verticalIndices in beamStructuralStirrupModel.VerticalIndicesList)
						{
							list5.Add(new Tuple<int, int>(verticalIndices, verticalIndices));
						}
					}
					if (beamStructuralStirrupModel.VerticalClosedRanges != null)
					{
						foreach (Tuple<int, int> verticalClosedRange in beamStructuralStirrupModel.VerticalClosedRanges)
						{
							list5.Add(verticalClosedRange);
						}
					}
					foreach (Tuple<int, int> item6 in list5)
					{
						int item = item6.Item1;
						int item2 = item6.Item2;
						int index2 = Math.Min(item, Math.Max(0, count - 1));
						int index3 = Math.Min(item, Math.Max(0, count2 - 1));
						int index4 = Math.Min(item2, Math.Max(0, count - 1));
						int index5 = Math.Min(item2, Math.Max(0, count2 - 1));
						int num8 = ((count <= 0) ? (-1) : list3[index2].First());
						int num9 = ((count2 <= 0) ? (-1) : list4[index3].First());
						int num10 = ((count <= 0) ? (-1) : list3[index4].First());
						int num11 = ((count2 <= 0) ? (-1) : list4[index5].First());
						if (num8 >= 0 && num9 >= 0 && num10 >= 0 && num11 >= 0)
						{
							RebarLabelAnchorV2 rebarLabelAnchorV23 = uVfUxH9rF1k[num8];
							RebarLabelAnchorV2 rebarLabelAnchorV24 = uVfUxH9rF1k[num9];
							RebarLabelAnchorV2 rebarLabelAnchorV25 = uVfUxH9rF1k[num10];
							_ = uVfUxH9rF1k[num11];
							if (beamStructuralStirrupModel.UseClosedStirrup)
							{
								double num12 = Math.Min(rebarLabelAnchorV23.X, rebarLabelAnchorV25.X) - 5.0;
								double num13 = Math.Max(rebarLabelAnchorV23.X, rebarLabelAnchorV25.X) + 5.0;
								double num14 = Math.Min(rebarLabelAnchorV23.Y, rebarLabelAnchorV24.Y) - 5.0;
								double num15 = Math.Max(rebarLabelAnchorV23.Y, rebarLabelAnchorV24.Y) + 5.0;
								CurrentSectionLines.Add(new PreviewLineItemV2
								{
									X1 = num12,
									Y1 = num14,
									X2 = num13,
									Y2 = num14,
									Stroke = "Magenta",
									Thickness = 2.0
								});
								CurrentSectionLines.Add(new PreviewLineItemV2
								{
									X1 = num13,
									Y1 = num14,
									X2 = num13,
									Y2 = num15,
									Stroke = "Magenta",
									Thickness = 2.0
								});
								CurrentSectionLines.Add(new PreviewLineItemV2
								{
									X1 = num13,
									Y1 = num15,
									X2 = num12,
									Y2 = num15,
									Stroke = "Magenta",
									Thickness = 2.0
								});
								CurrentSectionLines.Add(new PreviewLineItemV2
								{
									X1 = num12,
									Y1 = num15,
									X2 = num12,
									Y2 = num14,
									Stroke = "Magenta",
									Thickness = 2.0
								});
							}
							else
							{
								double num16 = (rebarLabelAnchorV23.X + rebarLabelAnchorV25.X) / 2.0;
								CurrentSectionLines.Add(new PreviewLineItemV2
								{
									X1 = num16,
									Y1 = rebarLabelAnchorV23.Y,
									X2 = num16,
									Y2 = rebarLabelAnchorV24.Y,
									Stroke = "Magenta",
									Thickness = 2.0
								});
							}
						}
					}
				}
			}
			if (beamStructuralStirrupModel.HorizontalIndicesList == null || beamStructuralStirrupModel.HorizontalIndicesList.Count <= 0)
			{
				return;
			}
			foreach (IGrouping<double, int> item7 in (from int_14 in Enumerable.Range(0, uVfUxH9rF1k.Count)
				group int_14 by Math.Floor(uVfUxH9rF1k[int_14].X / 130.0)).ToList())
			{
				List<IGrouping<double, int>> source4 = (from int_14 in item7.ToList()
					group int_14 by Math.Round(uVfUxH9rF1k[int_14].Y) into g
					orderby g.Key
					select g).ToList();
				foreach (int h in beamStructuralStirrupModel.HorizontalIndicesList)
				{
					IGrouping<double, int> grouping = source4.FirstOrDefault((IGrouping<double, int> yg) => N9eZEPiObd2.IndexOf(yg.Key) == h);
					if (grouping == null)
					{
						continue;
					}
					List<int> list6 = grouping.ToList();
					if (list6.Count >= 2)
					{
						int index6 = list6.OrderBy((int int_14) => uVfUxH9rF1k[int_14].X).First();
						int index7 = list6.OrderByDescending((int int_14) => uVfUxH9rF1k[int_14].X).First();
						RebarLabelAnchorV2 rebarLabelAnchorV26 = uVfUxH9rF1k[index6];
						RebarLabelAnchorV2 rebarLabelAnchorV27 = uVfUxH9rF1k[index7];
						CurrentSectionLines.Add(new PreviewLineItemV2
						{
							X1 = rebarLabelAnchorV26.X,
							Y1 = rebarLabelAnchorV26.Y,
							X2 = rebarLabelAnchorV27.X,
							Y2 = rebarLabelAnchorV27.Y,
							Stroke = "#4DD0E1",
							Thickness = 2.0
						});
					}
				}
			}
		}
		finally
		{
			beamBulkObservableCollection?.H4fnponLkPa();
			beamBulkObservableCollection2?.H4fnponLkPa();
		}
	}

	private void m5OUlel6X5W(List<RebarSetModel> list_6, double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		if (list_6.Count == 0 || SideBarLayers <= 0)
		{
			return;
		}
		double num = (ConcreteCover + StirrupDiameter) * double_24;
		double num2 = double_21 + num;
		double num3 = (double_21 + double_23 - num - num2) / (double)(SideBarLayers + 1);
		foreach (IGrouping<int, RebarSetModel> item in from x in list_6
			group x by x.LayerIndex into g
			orderby g.Key
			select g)
		{
			int num4 = item.Key;
			if (num4 < 1)
			{
				num4 = 1;
			}
			double num5 = num2 + num3 * (double)num4;
			foreach (RebarSetModel item2 in item)
			{
				string string_ = "#B0BEC5";
				if (item2 == CurrentRebarSet)
				{
					string_ = "#E57373";
				}
				double num6 = 10.0;
				if (double.TryParse(item2.Diameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result))
				{
					num6 = result;
				}
				double num7 = (ConcreteCover + StirrupDiameter + num6 / 2.0) * double_24;
				double num8 = double_20 + num7;
				double num9 = double_20 + double_22 - num7;
				double num10 = ConcreteCover * double_24;
				double num11 = double_20 + num10;
				double num12 = double_20 + double_22 - num10;
				double num13 = num5 - num6 / 2.0 * double_24;
				CurrentSectionLines.Add(new PreviewLineItemV2
				{
					X1 = num11,
					Y1 = num13,
					X2 = num12,
					Y2 = num13,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				double num14 = 10.0 * double_24;
				double num15 = num14 * 0.707;
				double num16 = num14 * 0.707;
				CurrentSectionLines.Add(new PreviewLineItemV2
				{
					X1 = num11,
					Y1 = num13,
					X2 = num11 + num15,
					Y2 = num13 + num16,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				CurrentSectionLines.Add(new PreviewLineItemV2
				{
					X1 = num12,
					Y1 = num13,
					X2 = num12 - num15,
					Y2 = num13 + num16,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				QAiUlm25WU8(num8, num5, 3.0, string_, CurrentSectionLines);
				QAiUlm25WU8(num9, num5, 3.0, string_, CurrentSectionLines);
				uVfUxH9rF1k.Add(new RebarLabelAnchorV2
				{
					X = num8,
					Y = num5,
					RebarSet = item2
				});
				DsDUxL2MvUs.Add(new Tuple<double, bool, int>(0.0, item2: false, num4));
				uVfUxH9rF1k.Add(new RebarLabelAnchorV2
				{
					X = num9,
					Y = num5,
					RebarSet = item2
				});
				DsDUxL2MvUs.Add(new Tuple<double, bool, int>(1.0, item2: false, num4));
			}
		}
	}

	private void EucUll6KrCf(RebarLabelAnchorV2 rebarLabelAnchorV2_0, RebarLabelAnchorV2 rebarLabelAnchorV2_1, string string_25)
	{
		RebarLabelAnchorV2 rebarLabelAnchorV2 = ((rebarLabelAnchorV2_0.Y >= rebarLabelAnchorV2_1.Y) ? rebarLabelAnchorV2_1 : rebarLabelAnchorV2_0);
		RebarLabelAnchorV2 rebarLabelAnchorV22 = ((rebarLabelAnchorV2_0.Y >= rebarLabelAnchorV2_1.Y) ? rebarLabelAnchorV2_0 : rebarLabelAnchorV2_1);
		double num = 4.0;
		double x = rebarLabelAnchorV2.X - num - 1.0;
		double num2 = rebarLabelAnchorV22.X - num - 1.0;
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = x,
			Y1 = rebarLabelAnchorV2.Y,
			X2 = num2,
			Y2 = rebarLabelAnchorV22.Y,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = x,
			Y1 = rebarLabelAnchorV2.Y,
			X2 = rebarLabelAnchorV2.X,
			Y2 = rebarLabelAnchorV2.Y - num - 1.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X,
			Y1 = rebarLabelAnchorV2.Y - num - 1.0,
			X2 = rebarLabelAnchorV2.X + num + 1.0,
			Y2 = rebarLabelAnchorV2.Y,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X + num + 1.0,
			Y1 = rebarLabelAnchorV2.Y,
			X2 = rebarLabelAnchorV2.X - 2.0,
			Y2 = rebarLabelAnchorV2.Y + num + 3.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = num2,
			Y1 = rebarLabelAnchorV22.Y,
			X2 = rebarLabelAnchorV22.X,
			Y2 = rebarLabelAnchorV22.Y + num + 1.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV22.X,
			Y1 = rebarLabelAnchorV22.Y + num + 1.0,
			X2 = rebarLabelAnchorV22.X + num + 1.0,
			Y2 = rebarLabelAnchorV22.Y,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV22.X + num + 1.0,
			Y1 = rebarLabelAnchorV22.Y,
			X2 = rebarLabelAnchorV22.X - 2.0,
			Y2 = rebarLabelAnchorV22.Y - num - 3.0,
			Stroke = string_25,
			Thickness = 2.0
		});
	}

	private void zkRUlMcoZal(RebarLabelAnchorV2 rebarLabelAnchorV2_0, RebarLabelAnchorV2 rebarLabelAnchorV2_1, string string_25)
	{
		RebarLabelAnchorV2 rebarLabelAnchorV2 = ((rebarLabelAnchorV2_0.X >= rebarLabelAnchorV2_1.X) ? rebarLabelAnchorV2_1 : rebarLabelAnchorV2_0);
		RebarLabelAnchorV2 rebarLabelAnchorV22 = ((rebarLabelAnchorV2_0.X >= rebarLabelAnchorV2_1.X) ? rebarLabelAnchorV2_0 : rebarLabelAnchorV2_1);
		double num = 4.0;
		double y = rebarLabelAnchorV2.Y - num - 1.0;
		double num2 = rebarLabelAnchorV22.Y - num - 1.0;
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X,
			Y1 = y,
			X2 = rebarLabelAnchorV22.X,
			Y2 = num2,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X,
			Y1 = y,
			X2 = rebarLabelAnchorV2.X - num - 1.0,
			Y2 = rebarLabelAnchorV2.Y,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X - num - 1.0,
			Y1 = rebarLabelAnchorV2.Y,
			X2 = rebarLabelAnchorV2.X,
			Y2 = rebarLabelAnchorV2.Y + num + 1.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV2.X,
			Y1 = rebarLabelAnchorV2.Y + num + 1.0,
			X2 = rebarLabelAnchorV2.X + num + 3.0,
			Y2 = rebarLabelAnchorV2.Y - 2.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV22.X,
			Y1 = num2,
			X2 = rebarLabelAnchorV22.X + num + 1.0,
			Y2 = rebarLabelAnchorV22.Y,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV22.X + num + 1.0,
			Y1 = rebarLabelAnchorV22.Y,
			X2 = rebarLabelAnchorV22.X,
			Y2 = rebarLabelAnchorV22.Y + num + 1.0,
			Stroke = string_25,
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = rebarLabelAnchorV22.X,
			Y1 = rebarLabelAnchorV22.Y + num + 1.0,
			X2 = rebarLabelAnchorV22.X - num - 3.0,
			Y2 = rebarLabelAnchorV22.Y - 2.0,
			Stroke = string_25,
			Thickness = 2.0
		});
	}

	private void nNxUl9xja2F(double double_20, double double_21, double double_22, double double_23, string string_25, double double_24, string string_26 = "")
	{
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = double_20,
			Y1 = double_21,
			X2 = double_20 + double_22,
			Y2 = double_21,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = double_20 + double_22,
			Y1 = double_21,
			X2 = double_20 + double_22,
			Y2 = double_21 + double_23,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = double_20 + double_22,
			Y1 = double_21 + double_23,
			X2 = double_20,
			Y2 = double_21 + double_23,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItemV2
		{
			X1 = double_20,
			Y1 = double_21 + double_23,
			X2 = double_20,
			Y2 = double_21,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		double num = ConcreteCover * double_24;
		if (!(num >= 1.0))
		{
			num = 1.0;
		}
		double num2 = double_20 + num;
		double num3 = double_21 + num;
		double num4 = double_22 - 2.0 * num;
		double num5 = double_23 - 2.0 * num;
		if (!(num4 <= 0.0) && num5 > 0.0)
		{
			CurrentSectionLines.Add(new PreviewLineItemV2
			{
				X1 = num2,
				Y1 = num3,
				X2 = num2 + num4,
				Y2 = num3,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItemV2
			{
				X1 = num2 + num4,
				Y1 = num3,
				X2 = num2 + num4,
				Y2 = num3 + num5,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItemV2
			{
				X1 = num2 + num4,
				Y1 = num3 + num5,
				X2 = num2,
				Y2 = num3 + num5,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItemV2
			{
				X1 = num2,
				Y1 = num3 + num5,
				X2 = num2,
				Y2 = num3,
				Stroke = "#81C784",
				Thickness = 1.0
			});
		}
		if (!string.IsNullOrEmpty(string_26))
		{
			double y = double_21 + double_23 + 15.0;
			CurrentSectionTexts.Add(new PreviewTextItemV2
			{
				X = double_20 + double_22 / 2.0 - 5.0,
				Y = y,
				Text = string_26,
				Color = "#E040FB",
				FontSize = 14.0
			});
		}
		if (!string.IsNullOrEmpty(string_25))
		{
			double y2 = double_21 + double_23 + 35.0;
			CurrentSectionTexts.Add(new PreviewTextItemV2
			{
				X = double_20 + double_22 / 2.0 - 25.0,
				Y = y2,
				Text = string_25,
				Color = "#B0BEC5",
				FontSize = 11.0
			});
		}
	}

	private void LR0UlxF9PPi(List<RebarSetModel> list_6, double double_20, double double_21, double double_22, bool bool_20, double double_23)
	{
		if (list_6.Count == 0)
		{
			return;
		}
		double num = (ConcreteCover + StirrupDiameter) * double_23;
		double num2 = LayerSpacing * double_23;
		foreach (IGrouping<int, RebarSetModel> item2 in from x in list_6
			group x by x.LayerIndex into g
			orderby g.Key
			select g)
		{
			int num3 = item2.Key;
			if (num3 < 1)
			{
				num3 = 1;
			}
			double num4 = item2.Max((RebarSetModel x) =>
			{
				double.TryParse(x.Diameter.Replace("D", ""), out var result);
				return result;
			}) * double_23 / 2.0;
			double num5 = ((!bool_20) ? (double_21 - num - num4 - (double)(num3 - 1) * num2) : (double_21 + num + num4 + (double)(num3 - 1) * num2));
			int num6 = item2.Sum((RebarSetModel x) => x.Quantity);
			if (num6 == 0)
			{
				continue;
			}
			double num7 = double_20 + num + num4;
			double num8 = double_20 + double_22 - num - num4;
			double num9 = 0.0;
			if (num6 > 1)
			{
				num9 = (num8 - num7) / (double)(num6 - 1);
			}
			List<RebarSetModel> list = new List<RebarSetModel>();
			foreach (RebarSetModel item3 in item2)
			{
				for (int num10 = 0; num10 < item3.Quantity; num10++)
				{
					list.Add(item3);
				}
			}
			List<RebarSetModel> list2 = list.Where((RebarSetModel t) => t.Type.ToString().Contains("Main")).ToList();
			List<RebarSetModel> list3 = list.Where((RebarSetModel t) => !t.Type.ToString().Contains("Main")).ToList();
			int count = list.Count;
			int count2 = list2.Count;
			int count3 = list3.Count;
			RebarSetModel[] array = new RebarSetModel[count];
			int num11 = 0;
			for (int num12 = 0; num12 < count; num12 += 2)
			{
				if (num11 >= count2)
				{
					break;
				}
				array[num12] = list2[num11++];
			}
			int num13 = 0;
			for (int num14 = 1; num14 < count; num14 += 2)
			{
				if (num13 >= count3)
				{
					break;
				}
				array[num14] = list3[num13++];
			}
			for (int num15 = 0; num15 < count; num15++)
			{
				if (array[num15] != null)
				{
					continue;
				}
				if (num11 >= count2)
				{
					if (num13 < count3)
					{
						array[num15] = list3[num13++];
					}
				}
				else
				{
					array[num15] = list2[num11++];
				}
			}
			for (int num16 = 0; num16 < count; num16++)
			{
				RebarSetModel rebarSetModel = array[num16];
				if (rebarSetModel != null)
				{
					double num17 = ((count != 1) ? (num7 + (double)num16 * num9) : ((num7 + num8) / 2.0));
					string text = (rebarSetModel.Type.ToString().Contains("Add") ? "#FFB74D" : "#64B5F6");
					if (rebarSetModel == CurrentRebarSet)
					{
						text = "#E57373";
					}
					int count4 = uVfUxH9rF1k.Count;
					uVfUxH9rF1k.Add(new RebarLabelAnchorV2
					{
						X = num17,
						Y = num5,
						RebarSet = rebarSetModel
					});
					double item = ((count != 1) ? ((double)num16 / (double)(count - 1)) : 0.5);
					DsDUxL2MvUs.Add(new Tuple<double, bool, int>(item, bool_20, num3));
					string string_ = text;
					if (CurrentMode == "StructuralStirrup" && d25UxUVFIMl.Contains(count4))
					{
						string_ = "Orange";
					}
					double double_24 = ((num4 <= 0.0) ? 3.0 : num4);
					QAiUlm25WU8(num17, num5, double_24, string_, CurrentSectionLines);
				}
			}
		}
	}

	private void QAiUlm25WU8(double double_20, double double_21, double double_22, string string_25, ObservableCollection<PreviewLineItemV2> observableCollection_23)
	{
		cLCUlJd2h6N(double_20, double_21, double_22, string_25, observableCollection_23);
		double num = 0.5;
		for (double num2 = 0.0 - double_22; num2 <= double_22; num2 += num)
		{
			double num3 = Math.Sqrt(double_22 * double_22 - num2 * num2);
			if (double.IsNaN(num3))
			{
				num3 = 0.0;
			}
			observableCollection_23.Add(new PreviewLineItemV2
			{
				X1 = double_20 - num3,
				Y1 = double_21 + num2,
				X2 = double_20 + num3,
				Y2 = double_21 + num2,
				Stroke = string_25,
				Thickness = 0.8
			});
		}
	}

	private double VuFUljakiZc(int int_14)
	{
		if (int_14 <= 0 || int_14 > jM4UxEaMSmm.Spans.Count)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int num2 = int_14 - 1; num2 >= 0; num2--)
		{
			num += jM4UxEaMSmm.Spans[num2].Length;
			if (num2 == 0 || jM4UxEaMSmm.SupportLabels.Count <= num2 || jM4UxEaMSmm.SupportLabels[num2] != "Gối ảo")
			{
				break;
			}
		}
		return num;
	}

	private double kqjUlNML2wy(BeamGroupModelV2 beamGroupModelV2_1, int int_14)
	{
		if (int_14 <= 0 || int_14 > beamGroupModelV2_1.Spans.Count)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int num2 = int_14 - 1; num2 >= 0; num2--)
		{
			num += beamGroupModelV2_1.Spans[num2].Length;
			if (num2 == 0 || beamGroupModelV2_1.SupportLabels.Count <= num2 || beamGroupModelV2_1.SupportLabels[num2] != "Gối ảo")
			{
				break;
			}
		}
		return num;
	}

	private double VvKUlc28Gov(int int_14)
	{
		if (int_14 < 0 || int_14 >= jM4UxEaMSmm.Spans.Count)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = int_14; i < jM4UxEaMSmm.Spans.Count; i++)
		{
			num += jM4UxEaMSmm.Spans[i].Length;
			if (i == jM4UxEaMSmm.Spans.Count - 1 || jM4UxEaMSmm.SupportLabels.Count <= i + 1 || jM4UxEaMSmm.SupportLabels[i + 1] != "Gối ảo")
			{
				break;
			}
		}
		return num;
	}

	private double kJEUlT4bCFB(BeamGroupModelV2 beamGroupModelV2_1, int int_14)
	{
		if (int_14 < 0 || int_14 >= beamGroupModelV2_1.Spans.Count)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = int_14; i < beamGroupModelV2_1.Spans.Count; i++)
		{
			num += beamGroupModelV2_1.Spans[i].Length;
			if (i == beamGroupModelV2_1.Spans.Count - 1 || beamGroupModelV2_1.SupportLabels.Count <= i + 1 || beamGroupModelV2_1.SupportLabels[i + 1] != "Gối ảo")
			{
				break;
			}
		}
		return num;
	}

	private void aFnUl34aE3a()
	{
		aQWUMQ4mvC1();
		CanvasLines.Clear();
		CanvasTexts.Clear();
		CanvasShapes.Clear();
		if (jM4UxEaMSmm.Spans.Count == 0)
		{
			return;
		}
		double num = jM4UxEaMSmm.Spans.Sum((BeamSpanModelV2 s) => s.Length);
		if (!(num >= 1.0))
		{
			num = 1000.0;
		}
		double num2 = 1800.0 / num;
		if (!(num2 <= 1.0))
		{
			num2 = 1.0;
		}
		double num3 = jM4UxEaMSmm.Spans.Max((BeamSpanModelV2 s) => s.Height);
		if (!(num3 >= 100.0))
		{
			num3 = 500.0;
		}
		double num4 = num2;
		if (!(num3 * num4 >= 120.0))
		{
			num4 = 120.0 / num3;
		}
		double num5 = 300.0 - num3 * num4 / 2.0;
		double num6 = 100.0;
		double num7 = num6;
		double num8 = num5 + num3 * num4;
		double num9 = num3 * num4 * 0.1;
		if (!(num9 >= 15.0))
		{
			num9 = 15.0;
		}
		double num10 = Math.Max(num9 + 10.0, 60.0);
		double num11 = num5 - num10;
		double num12 = num11 - 40.0;
		double val = 60.0;
		double num13 = num8 + Math.Max(num9 + 20.0, val);
		double num14 = num13 + 24.0;
		double num15 = 0.0;
		if (jM4UxEaMSmm.Spans.Count > 0 && jM4UxEaMSmm.Spans[0].BeamElement != null)
		{
			BeamSpanModelV2 jU89WnnoV5Xg4a2mJKqF_ = jM4UxEaMSmm.Spans[0];
			num15 = AZGUlwI6k17(jU89WnnoV5Xg4a2mJKqF_);
		}
		for (int num16 = 0; num16 < jM4UxEaMSmm.Spans.Count; num16++)
		{
			BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[num16];
			double num17 = beamSpanModelV22.Length * num2;
			double num18 = ((beamSpanModelV22.Height <= 0.0) ? 500.0 : beamSpanModelV22.Height);
			double num19 = num18 * num4;
			double num20 = 0.0;
			if (beamSpanModelV22.BeamElement != null)
			{
				num20 = (AZGUlwI6k17(beamSpanModelV22) - num15) * 304.8;
				if (!(Math.Abs(num20) <= 10000.0))
				{
					num20 = 0.0;
				}
			}
			double num21 = num5 - num20 * num4;
			double num22 = num21 + num19;
			double num23 = beamSpanModelV22.LeftSupportWidth * num2;
			double num24 = beamSpanModelV22.RightSupportWidth * num2;
			double num25 = num7;
			double num26 = num7 + num17;
			double num27 = num25 - num23 / 2.0;
			double num28 = num26 + num24 / 2.0;
			double num29 = ((num16 != 0) ? (num25 + num23 / 2.0) : num27);
			double num30 = ((num16 != jM4UxEaMSmm.Spans.Count - 1) ? (num26 - num24 / 2.0) : num28);
			if (beamSpanModelV22.VirtualSupports == null || beamSpanModelV22.VirtualSupports.Count <= 0)
			{
				CanvasLines.Add(new PreviewLineItemV2
				{
					X1 = num29,
					Y1 = num21,
					X2 = num30,
					Y2 = num21,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
				CanvasLines.Add(new PreviewLineItemV2
				{
					X1 = num29,
					Y1 = num22,
					X2 = num30,
					Y2 = num22,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
			}
			else
			{
				List<Tuple<double, double, double, Element>> list = new List<Tuple<double, double, double, Element>>();
				double item = num29;
				double num31 = num18;
				Element item2 = beamSpanModelV22.BeamElement;
				int num32 = 0;
				foreach (BeamSectionChangePointV2 item18 in beamSpanModelV22.VirtualSupports.OrderBy((BeamSectionChangePointV2 v) => v.DistanceFromStart))
				{
					double num33 = num25 + item18.DistanceFromStart * num2;
					list.Add(Tuple.Create(item, num33, num31, item2));
					num31 = ((item18.HeightAfter <= 0.0) ? num31 : item18.HeightAfter);
					item = num33;
					if (num32 < beamSpanModelV22.AdditionalBeamElements.Count)
					{
						item2 = beamSpanModelV22.AdditionalBeamElements[num32];
						num32++;
					}
				}
				list.Add(Tuple.Create(item, num30, num31, item2));
				List<Tuple<double, double, double, double>> list2 = new List<Tuple<double, double, double, double>>();
				for (int num34 = 0; num34 < list.Count; num34++)
				{
					Tuple<double, double, double, Element> tuple = list[num34];
					double item3 = tuple.Item1;
					double item4 = tuple.Item2;
					double num35 = ((tuple.Item3 <= 0.0) ? 500.0 : tuple.Item3);
					Element element = tuple.Item4 ?? beamSpanModelV22.BeamElement;
					double num36 = num21;
					if (element != null)
					{
						double num37 = ((item3 + item4) / 2.0 - num25) / num2 / 304.8;
						XYZ xYZ = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize();
						if (xYZ.IsZeroLength())
						{
							xYZ = XYZ.BasisX;
						}
						XYZ xyz_ = beamSpanModelV22.StartPoint + xYZ * num37;
						double num38 = (tyeUlQjguT5(element, xyz_, true) - num15) * 304.8;
						num36 = num5 - num38 * num4;
					}
					double num39 = num36 + num35 * num4;
					list2.Add(Tuple.Create(item3, item4, num36, num39));
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = item3,
						Y1 = num36,
						X2 = item4,
						Y2 = num36,
						Stroke = "#E0E0E0",
						Thickness = 2.0
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = item3,
						Y1 = num39,
						X2 = item4,
						Y2 = num39,
						Stroke = "#E0E0E0",
						Thickness = 2.0
					});
					if (num34 > 0)
					{
						Tuple<double, double, double, double> tuple2 = list2[num34 - 1];
						double item5 = tuple2.Item3;
						double item6 = tuple2.Item4;
						if (!(Math.Abs(item5 - num36) <= 0.5))
						{
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = item3,
								Y1 = item5,
								X2 = item3,
								Y2 = num36,
								Stroke = "#E0E0E0",
								Thickness = 2.0
							});
						}
						if (Math.Abs(item6 - num39) > 0.5)
						{
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = item3,
								Y1 = item6,
								X2 = item3,
								Y2 = num39,
								Stroke = "#E0E0E0",
								Thickness = 2.0
							});
						}
					}
				}
				num22 = list2.Max((Tuple<double, double, double, double> s) => s.Item4);
			}
			if (num16 == 0)
			{
				bool bool_ = jM4UxEaMSmm.SupportLabels.Count > num16 && jM4UxEaMSmm.SupportLabels[num16] == "Gối ảo";
				if (!(beamSpanModelV22.LeftSupportWidth <= 0.0))
				{
					JvWUlPc3Tdw(num25, num5, num8, num23, (num16 + 1).ToString(), num12, num16, beamSpanModelV22.LeftSupportHeight, num4, bool_);
				}
				CanvasLines.Add(new PreviewLineItemV2
				{
					X1 = num27,
					Y1 = num21,
					X2 = num27,
					Y2 = num22,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
				if (!(beamSpanModelV22.LeftSupportWidth <= 0.0))
				{
					ejOUlD3eJfd(num25 - num23 / 2.0, num25 + num23 / 2.0, num13, Math.Round(beamSpanModelV22.LeftSupportWidth).ToString());
				}
			}
			bool bool_2 = jM4UxEaMSmm.SupportLabels.Count > num16 + 1 && jM4UxEaMSmm.SupportLabels[num16 + 1] == "Gối ảo";
			if (!(beamSpanModelV22.RightSupportWidth <= 0.0))
			{
				JvWUlPc3Tdw(num26, num5, num8, num24, (num16 + 2).ToString(), num12, num16 + 1, beamSpanModelV22.RightSupportHeight, num4, bool_2);
			}
			if (num16 == jM4UxEaMSmm.Spans.Count - 1)
			{
				CanvasLines.Add(new PreviewLineItemV2
				{
					X1 = num28,
					Y1 = num21,
					X2 = num28,
					Y2 = num22,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
			}
			double a = beamSpanModelV22.Length - beamSpanModelV22.LeftSupportWidth / 2.0 - beamSpanModelV22.RightSupportWidth / 2.0;
			double double_ = num25 + num23 / 2.0;
			double double_2 = num26 - num24 / 2.0;
			ejOUlD3eJfd(double_, double_2, num13, Math.Round(a).ToString());
			ejOUlD3eJfd(num26 - num24 / 2.0, num26 + num24 / 2.0, num13, Math.Round(beamSpanModelV22.RightSupportWidth).ToString());
			ejOUlD3eJfd(num25, num26, num14, Math.Round(beamSpanModelV22.Length).ToString());
			beamSpanModelV22.DrawX = num25;
			beamSpanModelV22.DrawWidth = num17;
			string value = "";
			if (beamSpanModelV22.BeamElement != null)
			{
				Parameter parameter = beamSpanModelV22.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter != null)
				{
					value = parameter.AsString();
				}
			}
			if (string.IsNullOrEmpty(value))
			{
				value = "Bm";
			}
			string text = $"Span {num16 + 1}";
			string text2 = $"{value} - {beamSpanModelV22.Width:F0}x{beamSpanModelV22.Height:F0}";
			if (beamSpanModelV22.VirtualSupports != null && beamSpanModelV22.VirtualSupports.Count > 0)
			{
				BeamSectionChangePointV2 beamSectionChangePointV2 = beamSpanModelV22.VirtualSupports.Last();
				if (Math.Abs(beamSectionChangePointV2.HeightAfter - beamSpanModelV22.Height) > 1.0 || Math.Abs(beamSectionChangePointV2.WidthAfter - beamSpanModelV22.Width) > 1.0)
				{
					text2 += $" > {beamSectionChangePointV2.WidthAfter:F0}x{beamSectionChangePointV2.HeightAfter:F0}";
				}
			}
			double num40 = (double)text.Length * 6.5;
			double num41 = (double)text2.Length * 6.5;
			CanvasTexts.Add(new PreviewTextItemV2
			{
				X = (num25 + num26) / 2.0 - num40 / 2.0,
				Y = num14 + 15.0,
				Text = text,
				Color = "#E0E0F0"
			});
			CanvasTexts.Add(new PreviewTextItemV2
			{
				X = (num25 + num26) / 2.0 - num41 / 2.0,
				Y = num14 + 30.0,
				Text = text2,
				Color = "#E0E0F0"
			});
			double double_3 = num11 - 30.0;
			double double_4 = num25 + num23 / 2.0 + 20.0;
			WgDUlZHapC8(double_4, double_3, num22 + 10.0, "1");
			double double_5 = (num25 + num26) / 2.0;
			WgDUlZHapC8(double_5, double_3, num22 + 10.0, "2");
			double double_6 = num26 - num24 / 2.0 - 20.0;
			WgDUlZHapC8(double_6, double_3, num22 + 10.0, "3");
			if (beamSpanModelV22.VirtualSupports != null && beamSpanModelV22.VirtualSupports.Count > 0)
			{
				foreach (BeamSectionChangePointV2 virtualSupport in beamSpanModelV22.VirtualSupports)
				{
					double num42 = num25 + virtualSupport.DistanceFromStart * num2;
					_ = virtualSupport.SupportWidth * num2;
					double num43 = 6.0;
					double num44 = 3.0;
					double num45 = num21 - 10.0;
					double num46 = num22 + 10.0;
					double num47 = num45;
					while (num47 < num46)
					{
						double num48 = Math.Min(num47 + num43, num46);
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num42,
							Y1 = num47,
							X2 = num42,
							Y2 = num48,
							Stroke = "Gray",
							Thickness = 1.5
						});
						num47 = num48 + num44;
					}
					CanvasTexts.Add(new PreviewTextItemV2
					{
						X = num42 - 15.0,
						Y = num12 + 5.0,
						Text = "Gối ảo",
						Color = "Gray",
						FontSize = 9.0
					});
				}
			}
			num7 += num17;
		}
		if (jM4UxEaMSmm.SecondaryBeams != null)
		{
			for (int num49 = 0; num49 < jM4UxEaMSmm.SecondaryBeams.Count; num49++)
			{
				SecondaryBeamInfo secondaryBeamInfo = jM4UxEaMSmm.SecondaryBeams[num49];
				double double_7 = num6 + secondaryBeamInfo.CenterParam * 304.8 * num2;
				jxXUlRDSj8F(secondaryBeamInfo, double_7, num5, num8, num12, num2, num4, num49 + 1);
			}
		}
		try
		{
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				if (rebarSet.Type != BeamRebarType.Stirrup)
				{
					continue;
				}
				int startSupportIndex = rebarSet.StartSupportIndex;
				int num50 = rebarSet.EndSupportIndex - 1;
				_ = CurrentRebarSet;
				for (int num51 = startSupportIndex; num51 <= num50; num51++)
				{
					if (num51 >= jM4UxEaMSmm.Spans.Count)
					{
						continue;
					}
					BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[num51];
					double num52 = beamSpanModelV23.Length * num2;
					double drawX = beamSpanModelV23.DrawX;
					double num53 = drawX + num52;
					if (beamSpanModelV23.BeamElement != null)
					{
						AZGUlwI6k17(beamSpanModelV23);
					}
					if (beamSpanModelV23.Height <= 0.0)
					{
						_ = 500.0;
					}
					else
						_ = beamSpanModelV23.Height;
					double num54 = beamSpanModelV23.LeftSupportWidth * num2;
					double num55 = beamSpanModelV23.RightSupportWidth * num2;
					double num56 = drawX + num54 / 2.0;
					double num57 = num53 - num55 / 2.0;
					double num58 = StirrupOffset * num2;
					num56 += num58;
					num57 -= num58;
					double num59 = beamSpanModelV23.Length - beamSpanModelV23.LeftSupportWidth / 2.0 - beamSpanModelV23.RightSupportWidth / 2.0 - 2.0 * StirrupOffset;
					if (num59 < 0.0)
					{
						num59 = 0.0;
					}
					double num60 = num59 * num2;
					List<Tuple<double, double, double>> list3 = new List<Tuple<double, double, double>>();
					if (rebarSet.StirrupDist != StirrupDistributionType.Uniform)
					{
						double num61 = aNCUlXTvllN(num51, false);
						double num62 = aNCUlXTvllN(num51 + 1, true);
						if (!(num61 > 0.0))
						{
							num61 = num59 / SupportZoneDivisor;
						}
						if (!(num62 > 0.0))
						{
							num62 = num59 / SupportZoneDivisor;
						}
						if (!(SupportRounding <= 0.0))
						{
							num61 = Math.Round(num61 / SupportRounding) * SupportRounding;
							num62 = Math.Round(num62 / SupportRounding) * SupportRounding;
						}
						double num63 = num61 * num2;
						double num64 = num62 * num2;
						if (!(num63 + num64 <= num60))
						{
							double num65 = num60 / (num63 + num64) * 0.9;
							num63 *= num65;
							num64 *= num65;
						}
						list3.Add(new Tuple<double, double, double>(num56, num56 + num63, rebarSet.SpacingSupport));
						list3.Add(new Tuple<double, double, double>(num56 + num63, num57 - num64, rebarSet.SpacingCenter));
						list3.Add(new Tuple<double, double, double>(num57 - num64, num57, rebarSet.SpacingSupport));
					}
					else
					{
						list3.Add(new Tuple<double, double, double>(num56, num57, rebarSet.SpacingSupport));
					}
					double num66 = num11;
					for (int num67 = 0; num67 < list3.Count; num67++)
					{
						Tuple<double, double, double> tuple3 = list3[num67];
						double item7 = tuple3.Item1;
						double item8 = tuple3.Item2;
						double item9 = tuple3.Item3;
						double num68 = item8 - item7;
						if (num68 >= 1.0)
						{
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = item7,
								Y1 = num66,
								X2 = item8,
								Y2 = num66,
								Stroke = "#A0A0B0",
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = item7,
								Y1 = num66 - 5.0,
								X2 = item7,
								Y2 = num66 + 5.0,
								Stroke = "#A0A0B0",
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = item8,
								Y1 = num66 - 5.0,
								X2 = item8,
								Y2 = num66 + 5.0,
								Stroke = "#A0A0B0",
								Thickness = 1.0
							});
							double a2 = num68 / num2;
							string text3 = $"{rebarSet.Diameter.Replace("D", "D")}@{item9}";
							string text4 = $"{Math.Round(a2)}";
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (item7 + item8) / 2.0 - (double)(text3.Length * 3),
								Y = num66 - 24.0,
								Text = text3,
								Color = ((rebarSet != CurrentRebarSet) ? "#E0E0E0" : "#E57373"),
								FontSize = 10.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (item7 + item8) / 2.0 - (double)(text4.Length * 3),
								Y = num66 - 12.0,
								Text = text4,
								Color = ((rebarSet != CurrentRebarSet) ? "#E0E0E0" : "#E57373"),
								FontSize = 10.0
							});
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			foreach (RebarSetModel djyZEhblu2N in jM4UxEaMSmm.RebarSets)
			{
				if (djyZEhblu2N.Type != BeamRebarType.TopAdd)
				{
					continue;
				}
				int startSupportIndex2 = djyZEhblu2N.StartSupportIndex;
				if (startSupportIndex2 < 0 || startSupportIndex2 > jM4UxEaMSmm.Spans.Count)
				{
					continue;
				}
				string stroke = "#FFB74D";
				double thickness = 2.0;
				if (djyZEhblu2N == CurrentRebarSet)
				{
					stroke = "#E57373";
					thickness = 4.0;
				}
				double num69 = (djyZEhblu2N.LayerIndex - 1) * 9;
				double num70 = 0.0;
				double num71 = 0.0;
				double num72 = num5;
				double num73 = num5;
				if (startSupportIndex2 != 0)
				{
					if (startSupportIndex2 != jM4UxEaMSmm.Spans.Count)
					{
						BeamSpanModelV2 beamSpanModelV24 = jM4UxEaMSmm.Spans[startSupportIndex2 - 1];
						BeamSpanModelV2 beamSpanModelV25 = jM4UxEaMSmm.Spans[startSupportIndex2];
						num70 = beamSpanModelV25.DrawX;
						num71 = beamSpanModelV25.LeftSupportWidth * num2;
						if (beamSpanModelV24.BeamElement != null)
						{
							Element element_ = beamSpanModelV24.BeamElement;
							if (beamSpanModelV24.VirtualSupports != null && beamSpanModelV24.VirtualSupports.Count > 0 && beamSpanModelV24.VirtualSupports.Count <= beamSpanModelV24.AdditionalBeamElements?.Count)
							{
								element_ = beamSpanModelV24.AdditionalBeamElements[beamSpanModelV24.VirtualSupports.Count - 1] ?? beamSpanModelV24.BeamElement;
							}
							XYZ xYZ2 = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).Normalize();
							if (xYZ2.IsZeroLength())
							{
								xYZ2 = XYZ.BasisX;
							}
							double num74 = tyeUlQjguT5(element_, beamSpanModelV24.EndPoint - xYZ2 * 0.1, true);
							num72 = num5 - (num74 - num15) * 304.8 * num4;
						}
						if (beamSpanModelV25.BeamElement != null)
						{
							XYZ xYZ3 = (beamSpanModelV25.EndPoint - beamSpanModelV25.StartPoint).Normalize();
							if (xYZ3.IsZeroLength())
							{
								xYZ3 = XYZ.BasisX;
							}
							double num75 = tyeUlQjguT5(beamSpanModelV25.BeamElement, beamSpanModelV25.StartPoint + xYZ3 * 0.1, true);
							num73 = num5 - (num75 - num15) * 304.8 * num4;
						}
						if (beamSpanModelV25.Height > 0.0)
						{
							_ = beamSpanModelV25.Height;
						}
					}
					else
					{
						BeamSpanModelV2 beamSpanModelV26 = jM4UxEaMSmm.Spans[jM4UxEaMSmm.Spans.Count - 1];
						num70 = beamSpanModelV26.DrawX + beamSpanModelV26.DrawWidth;
						num71 = beamSpanModelV26.RightSupportWidth * num2;
						if (beamSpanModelV26.BeamElement != null)
						{
							Element element_2 = beamSpanModelV26.BeamElement;
							if (beamSpanModelV26.VirtualSupports != null && beamSpanModelV26.VirtualSupports.Count > 0 && beamSpanModelV26.VirtualSupports.Count <= beamSpanModelV26.AdditionalBeamElements?.Count)
							{
								element_2 = beamSpanModelV26.AdditionalBeamElements[beamSpanModelV26.VirtualSupports.Count - 1] ?? beamSpanModelV26.BeamElement;
							}
							XYZ xYZ4 = (beamSpanModelV26.EndPoint - beamSpanModelV26.StartPoint).Normalize();
							if (xYZ4.IsZeroLength())
							{
								xYZ4 = XYZ.BasisX;
							}
							double num76 = tyeUlQjguT5(element_2, beamSpanModelV26.EndPoint - xYZ4 * 0.1, true);
							num72 = num5 - (num76 - num15) * 304.8 * num4;
						}
						num73 = num72;
						if (beamSpanModelV26.Height > 0.0)
						{
							_ = beamSpanModelV26.Height;
						}
					}
				}
				else
				{
					BeamSpanModelV2 beamSpanModelV27 = jM4UxEaMSmm.Spans[0];
					num70 = beamSpanModelV27.DrawX;
					num71 = beamSpanModelV27.LeftSupportWidth * num2;
					if (beamSpanModelV27.BeamElement != null)
					{
						XYZ xYZ5 = (beamSpanModelV27.EndPoint - beamSpanModelV27.StartPoint).Normalize();
						if (xYZ5.IsZeroLength())
						{
							xYZ5 = XYZ.BasisX;
						}
						double num77 = tyeUlQjguT5(beamSpanModelV27.BeamElement, beamSpanModelV27.StartPoint + xYZ5 * 0.1, true);
						num73 = num5 - (num77 - num15) * 304.8 * num4;
					}
					num72 = num73;
					if (beamSpanModelV27.Height > 0.0)
					{
						_ = beamSpanModelV27.Height;
					}
				}
				double num78 = num72 + 15.0 + num69;
				double num79 = num73 + 15.0 + num69;
				double num80 = num70 - num71 / 2.0;
				double num81 = num70 + num71 / 2.0;
				double num82 = ConcreteCover * num2;
				double num83 = djyZEhblu2N.AnchorLeft * num2;
				double num84 = djyZEhblu2N.AnchorRight * num2;
				double num86;
				double num87;
				if (startSupportIndex2 == 0)
				{
					double num85 = Math.Min(num71 - num82, djyZEhblu2N.AnchorLeft * num2);
					num86 = num81 - num85;
					num87 = num81 + num84;
				}
				else if (startSupportIndex2 < jM4UxEaMSmm.Spans.Count)
				{
					num86 = num80 - num83;
					num87 = num81 + num84;
				}
				else
				{
					double num88 = Math.Min(num71 - num82, djyZEhblu2N.AnchorRight * num2);
					num86 = num80 - num83;
					num87 = num80 + num88;
				}
				double num89 = Math.Abs(num79 - num78) / num4;
				bool flag;
				bool flag2;
				object obj;
				if (startSupportIndex2 <= 0 || startSupportIndex2 >= jM4UxEaMSmm.Spans.Count || !(num89 > 5.0))
				{
					double num90 = ((startSupportIndex2 != 0 && startSupportIndex2 < jM4UxEaMSmm.Spans.Count) ? num78 : num78);
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num86,
						Y1 = num90,
						X2 = num87,
						Y2 = num90,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				else
				{
					flag = djyZEhblu2N.SplitSide == RebarSplitSide.Left || djyZEhblu2N.SplitSide == RebarSplitSide.None;
					flag2 = djyZEhblu2N.SplitSide == RebarSplitSide.Right || djyZEhblu2N.SplitSide == RebarSplitSide.None;
					if (num89 > 51.0 || djyZEhblu2N.SplitSide != RebarSplitSide.None)
					{
						string diameter = djyZEhblu2N.Diameter;
						if (diameter != null)
						{
							obj = diameter.Replace("D", "").Replace("d", "");
							if (obj != null)
							{
								goto IL_0f2e;
							}
						}
						else
						{
							obj = null;
						}
						obj = "16";
						goto IL_0f2e;
					}
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num86,
						Y1 = num78,
						X2 = num80,
						Y2 = num78,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num80,
						Y1 = num78,
						X2 = num81,
						Y2 = num79,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num81,
						Y1 = num79,
						X2 = num87,
						Y2 = num79,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				goto IL_0c9b;
				IL_0f2e:
				double num91 = ((!double.TryParse((string?)obj, out var result)) ? 16.0 : result);
				double num92 = num71 / num2 - ConcreteCover;
				double val2 = TopAnchorMultiplier * num91 - num92;
				double num93 = Math.Max(10.0 * num91, val2);
				if (!(num93 >= 0.0))
				{
					num93 = 10.0 * num91;
				}
				double num94 = num93 * num2;
				if (flag)
				{
					double num95 = num81 - num82;
					double num96 = num78;
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num86,
						Y1 = num96,
						X2 = num95,
						Y2 = num96,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num95,
						Y1 = num96,
						X2 = num95,
						Y2 = num96 + num94,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				if (flag2)
				{
					double num97 = num80 + num82;
					double num98 = num79;
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num97,
						Y1 = num98,
						X2 = num87,
						Y2 = num98,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num97,
						Y1 = num98,
						X2 = num97,
						Y2 = num98 + num94,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				goto IL_0c9b;
				IL_0c9b:
				bool flag3 = startSupportIndex2 > 0 && startSupportIndex2 < jM4UxEaMSmm.Spans.Count && num89 > 5.0 && djyZEhblu2N.SplitSide != RebarSplitSide.None;
				if (!(djyZEhblu2N.AnchorXLeft <= 0.0) && !flag3)
				{
					double num99 = djyZEhblu2N.AnchorXLeft * num4;
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num86,
						Y1 = num78,
						X2 = num86,
						Y2 = num78 + num99,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				if (!(djyZEhblu2N.AnchorXRight <= 0.0) && !flag3)
				{
					double num100 = djyZEhblu2N.AnchorXRight * num4;
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num87,
						Y1 = num79,
						X2 = num87,
						Y2 = num79 + num100,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				if ((from r in jM4UxEaMSmm.RebarSets
					where r.Type == djyZEhblu2N.Type && r.StartSupportIndex == djyZEhblu2N.StartSupportIndex
					orderby r.LayerIndex
					select r).FirstOrDefault() == djyZEhblu2N)
				{
					double num101 = Math.Min(num78, num79) - 25.0;
					string text5 = "#E0E0E0";
					double num102 = num101 - 20.0;
					double y = num102 - 25.0;
					double a3 = num71 / num2;
					if (startSupportIndex2 != 0)
					{
						if (startSupportIndex2 >= jM4UxEaMSmm.Spans.Count)
						{
							double a4 = (num87 - num80) / num2;
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num86,
								Y1 = num102,
								X2 = num80,
								Y2 = num102,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num86,
								Y1 = num102 - 3.0,
								X2 = num86,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num80,
								Y1 = num102 - 3.0,
								X2 = num80,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (num86 + num80) / 2.0 - 10.0,
								Y = y,
								Text = $"{Math.Round(djyZEhblu2N.AnchorLeft)}",
								Color = text5
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num80,
								Y1 = num102,
								X2 = num87,
								Y2 = num102,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num87,
								Y1 = num102 - 3.0,
								X2 = num87,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (num80 + num87) / 2.0 - 10.0,
								Y = y,
								Text = $"{Math.Round(a4)}",
								Color = text5
							});
						}
						else
						{
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num86,
								Y1 = num102,
								X2 = num80,
								Y2 = num102,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num86,
								Y1 = num102 - 3.0,
								X2 = num86,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num80,
								Y1 = num102 - 3.0,
								X2 = num80,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (num86 + num80) / 2.0 - 10.0,
								Y = y,
								Text = $"{Math.Round(djyZEhblu2N.AnchorLeft)}",
								Color = text5
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num80,
								Y1 = num102,
								X2 = num81,
								Y2 = num102,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num81,
								Y1 = num102 - 3.0,
								X2 = num81,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = num70 - 10.0,
								Y = y,
								Text = $"{Math.Round(a3)}",
								Color = text5
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num81,
								Y1 = num102,
								X2 = num87,
								Y2 = num102,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num87,
								Y1 = num102 - 3.0,
								X2 = num87,
								Y2 = num102 + 3.0,
								Stroke = text5,
								Thickness = 1.0
							});
							CanvasTexts.Add(new PreviewTextItemV2
							{
								X = (num81 + num87) / 2.0 - 10.0,
								Y = y,
								Text = $"{Math.Round(djyZEhblu2N.AnchorRight)}",
								Color = text5
							});
						}
					}
					else
					{
						double a5 = (num81 - num86) / num2;
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num86,
							Y1 = num102,
							X2 = num81,
							Y2 = num102,
							Stroke = text5,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num86,
							Y1 = num102 - 3.0,
							X2 = num86,
							Y2 = num102 + 3.0,
							Stroke = text5,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num81,
							Y1 = num102 - 3.0,
							X2 = num81,
							Y2 = num102 + 3.0,
							Stroke = text5,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItemV2
						{
							X = (num86 + num81) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(a5)}",
							Color = text5
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num81,
							Y1 = num102,
							X2 = num87,
							Y2 = num102,
							Stroke = text5,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num87,
							Y1 = num102 - 3.0,
							X2 = num87,
							Y2 = num102 + 3.0,
							Stroke = text5,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItemV2
						{
							X = (num81 + num87) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(djyZEhblu2N.AnchorRight)}",
							Color = text5
						});
					}
				}
				double y2 = (num78 + num79) / 2.0 + 5.0;
				CanvasTexts.Add(new PreviewTextItemV2
				{
					X = (num86 + num87) / 2.0 - 20.0,
					Y = y2,
					Text = $"T{djyZEhblu2N.LayerIndex}: {djyZEhblu2N.Quantity}{djyZEhblu2N.Diameter}",
					Color = "#E0E0E0",
					FontWeight = "Bold"
				});
			}
		}
		catch (Exception)
		{
		}
		try
		{
			foreach (RebarSetModel KuYZEQKBXfV in jM4UxEaMSmm.RebarSets)
			{
				if (KuYZEQKBXfV.Type != BeamRebarType.BottomAdd)
				{
					continue;
				}
				int startSupportIndex3 = KuYZEQKBXfV.StartSupportIndex;
				if (startSupportIndex3 >= 0 && startSupportIndex3 < jM4UxEaMSmm.Spans.Count)
				{
					BeamSpanModelV2 beamSpanModelV28 = jM4UxEaMSmm.Spans[startSupportIndex3];
					string stroke2 = "#FFB74D";
					double thickness2 = 2.0;
					if (KuYZEQKBXfV == CurrentRebarSet)
					{
						stroke2 = "#E57373";
						thickness2 = 4.0;
					}
					double num103 = (KuYZEQKBXfV.LayerIndex - 1) * 9;
					double drawX2 = beamSpanModelV28.DrawX;
					double num104 = 0.0;
					if (KuYZEQKBXfV.EndSupportIndex - 1 < 0 || KuYZEQKBXfV.EndSupportIndex - 1 >= jM4UxEaMSmm.Spans.Count)
					{
						num104 = drawX2 + beamSpanModelV28.DrawWidth;
					}
					else
					{
						BeamSpanModelV2 beamSpanModelV29 = jM4UxEaMSmm.Spans[KuYZEQKBXfV.EndSupportIndex - 1];
						num104 = beamSpanModelV29.DrawX + beamSpanModelV29.DrawWidth;
					}
					double num105 = beamSpanModelV28.LeftSupportWidth * num2;
					int index = Math.Max(0, Math.Min(KuYZEQKBXfV.EndSupportIndex - 1, jM4UxEaMSmm.Spans.Count - 1));
					double num106 = jM4UxEaMSmm.Spans[index].RightSupportWidth * num2;
					double num107 = drawX2 + num105 / 2.0;
					double num108 = num104 - num106 / 2.0;
					double num109 = (num107 + num108) / 2.0;
					double num110 = num5;
					if (beamSpanModelV28.BeamElement != null)
					{
						double num111 = AZGUlwI6k17(beamSpanModelV28);
						num110 = num5 - (num111 - num15) * 304.8 * num4;
					}
					double num112 = ((beamSpanModelV28.Height <= 0.0) ? 500.0 : beamSpanModelV28.Height) * num4;
					double num113 = num110 + num112 - 15.0 - num103;
					double num114 = KuYZEQKBXfV.AnchorLeft * num2;
					double num115 = KuYZEQKBXfV.AnchorRight * num2;
					double num116 = num109 - num114;
					double num117 = num109 + num115;
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = num116,
						Y1 = num113,
						X2 = num117,
						Y2 = num113,
						Stroke = stroke2,
						Thickness = thickness2
					});
					if (!(KuYZEQKBXfV.AnchorXLeft <= 0.0))
					{
						double num118 = KuYZEQKBXfV.AnchorXLeft * num4;
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num116,
							Y1 = num113,
							X2 = num116,
							Y2 = num113 - num118,
							Stroke = stroke2,
							Thickness = thickness2
						});
					}
					if (!(KuYZEQKBXfV.AnchorXRight <= 0.0))
					{
						double num119 = KuYZEQKBXfV.AnchorXRight * num4;
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num117,
							Y1 = num113,
							X2 = num117,
							Y2 = num113 - num119,
							Stroke = stroke2,
							Thickness = thickness2
						});
					}
					if ((from r in jM4UxEaMSmm.RebarSets
						where r.Type == KuYZEQKBXfV.Type && r.StartSupportIndex == KuYZEQKBXfV.StartSupportIndex
						orderby r.LayerIndex
						select r).FirstOrDefault() == KuYZEQKBXfV)
					{
						double num120 = num113 + 25.0;
						string text6 = "#E0E0E0";
						double num121 = num120 + 20.0;
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num116,
							Y1 = num121,
							X2 = num109,
							Y2 = num121,
							Stroke = text6,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num116,
							Y1 = num121 - 3.0,
							X2 = num116,
							Y2 = num121 + 3.0,
							Stroke = text6,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num109,
							Y1 = num121 - 3.0,
							X2 = num109,
							Y2 = num121 + 3.0,
							Stroke = text6,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItemV2
						{
							X = (num116 + num109) / 2.0 - 10.0,
							Y = num121 + 3.0,
							Text = $"{Math.Round(KuYZEQKBXfV.AnchorLeft)}",
							Color = text6
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num109,
							Y1 = num121,
							X2 = num117,
							Y2 = num121,
							Stroke = text6,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num117,
							Y1 = num121 - 3.0,
							X2 = num117,
							Y2 = num121 + 3.0,
							Stroke = text6,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItemV2
						{
							X = (num109 + num117) / 2.0 - 10.0,
							Y = num121 + 3.0,
							Text = $"{Math.Round(KuYZEQKBXfV.AnchorRight)}",
							Color = text6
						});
					}
					double y3 = num113 - 17.0;
					CanvasTexts.Add(new PreviewTextItemV2
					{
						X = (num116 + num117) / 2.0 - 20.0,
						Y = y3,
						Text = $"B{KuYZEQKBXfV.LayerIndex}: {KuYZEQKBXfV.Quantity}{KuYZEQKBXfV.Diameter}",
						Color = "#E0E0E0",
						FontWeight = "Bold"
					});
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			foreach (RebarSetModel rebarSet2 in jM4UxEaMSmm.RebarSets)
			{
				if (rebarSet2.Type == BeamRebarType.Stirrup || rebarSet2.Type == BeamRebarType.TopAdd || rebarSet2.Type == BeamRebarType.BottomAdd || rebarSet2.Type == BeamRebarType.SideBar)
				{
					continue;
				}
				int num122 = rebarSet2.StartSupportIndex;
				int num123 = rebarSet2.EndSupportIndex - 1;
				if (num122 < 0)
				{
					num122 = 0;
				}
				if (num123 >= jM4UxEaMSmm.Spans.Count)
				{
					num123 = jM4UxEaMSmm.Spans.Count - 1;
				}
				if (num123 < num122)
				{
					continue;
				}
				string text7 = "#64B5F6";
				if (rebarSet2.Type.ToString().Contains("Add"))
				{
					text7 = "#FFB74D";
				}
				bool flag4 = rebarSet2.Type.ToString().Contains("Top");
				double thickness3 = 2.0;
				if (rebarSet2 == CurrentRebarSet)
				{
					text7 = "#E57373";
					thickness3 = 4.0;
				}
				double num124 = (rebarSet2.LayerIndex - 1) * 9;
				double? num125 = null;
				double? num126 = null;
				double? num127 = null;
				double drawX3 = jM4UxEaMSmm.Spans[num122].DrawX;
				double num128 = jM4UxEaMSmm.Spans[num123].DrawX + jM4UxEaMSmm.Spans[num123].DrawWidth;
				double num129 = 0.0;
				for (int num130 = num122; num130 <= num123; num130++)
				{
					BeamSpanModelV2 beamSpanModelV210 = jM4UxEaMSmm.Spans[num130];
					double num131 = num15;
					if (beamSpanModelV210.BeamElement != null)
					{
						num131 = AZGUlwI6k17(beamSpanModelV210);
					}
					double num132 = (num131 - num15) * 304.8;
					double num133 = num5 - num132 * num4;
					if (num130 == num122)
					{
						num129 = (flag4 ? (num133 + 15.0 + num124) : (num133 + ((beamSpanModelV210.Height <= 0.0) ? 500.0 : beamSpanModelV210.Height) * num4 - 15.0 - num124));
					}
					double drawX4 = beamSpanModelV210.DrawX;
					double num134 = beamSpanModelV210.DrawX + beamSpanModelV210.DrawWidth;
					double num135 = beamSpanModelV210.LeftSupportWidth * num2;
					double num136 = beamSpanModelV210.RightSupportWidth * num2;
					double num137 = drawX4 + num135 / 2.0;
					double num138 = num134 - num136 / 2.0;
					double num139 = num137;
					double num140 = num138;
					if (num130 == num122)
					{
						double num141 = ConcreteCover * num2;
						if (num135 > num141)
						{
							double num142 = num135 - ConcreteCover * num2;
							if (!(num142 >= 0.0))
							{
								num142 = 0.0;
							}
							double num143 = (rebarSet2.AnchorLeft - rebarSet2.AnchorXLeft) * num2;
							if (!(num143 <= num142))
							{
								num143 = num142;
							}
							if (!(num143 >= 0.0))
							{
								num143 = 0.0;
							}
							num139 -= num143;
						}
						else
						{
							num139 += num141;
						}
					}
					if (num130 == num123)
					{
						double num144 = ConcreteCover * num2;
						if (!(num136 <= num144))
						{
							double num145 = num136 - ConcreteCover * num2;
							if (!(num145 >= 0.0))
							{
								num145 = 0.0;
							}
							double num146 = (rebarSet2.AnchorRight - rebarSet2.AnchorXRight) * num2;
							if (!(num146 <= num145))
							{
								num146 = num145;
							}
							if (!(num146 >= 0.0))
							{
								num146 = 0.0;
							}
							num140 += num146;
						}
						else
						{
							num140 -= num144;
						}
					}
					List<Tuple<double, double, double, Element>> list4 = new List<Tuple<double, double, double, Element>>();
					double item10 = num139;
					double num147 = ((beamSpanModelV210.Height <= 0.0) ? 500.0 : beamSpanModelV210.Height);
					Element item11 = beamSpanModelV210.BeamElement;
					int num148 = 0;
					if (beamSpanModelV210.VirtualSupports != null && beamSpanModelV210.VirtualSupports.Count > 0)
					{
						foreach (BeamSectionChangePointV2 item19 in beamSpanModelV210.VirtualSupports.OrderBy((BeamSectionChangePointV2 v) => v.DistanceFromStart))
						{
							double num149 = beamSpanModelV210.DrawX + item19.DistanceFromStart * num2;
							if (num149 > num139)
							{
								if (num149 >= num140)
								{
									break;
								}
								list4.Add(Tuple.Create(item10, num149, num147, item11));
								num147 = ((!(item19.HeightAfter <= 0.0)) ? item19.HeightAfter : num147);
								item10 = num149;
								if (num148 < beamSpanModelV210.AdditionalBeamElements.Count)
								{
									item11 = beamSpanModelV210.AdditionalBeamElements[num148];
									num148++;
								}
							}
							else
							{
								num147 = ((item19.HeightAfter <= 0.0) ? num147 : item19.HeightAfter);
								if (num148 < beamSpanModelV210.AdditionalBeamElements.Count)
								{
									item11 = beamSpanModelV210.AdditionalBeamElements[num148];
									num148++;
								}
							}
						}
					}
					list4.Add(Tuple.Create(item10, num140, num147, item11));
					double? num150 = null;
					double? num151 = null;
					for (int num152 = 0; num152 < list4.Count; num152++)
					{
						Tuple<double, double, double, Element> tuple4 = list4[num152];
						double item12 = tuple4.Item1;
						double item13 = tuple4.Item2;
						double item14 = tuple4.Item3;
						Element element2 = tuple4.Item4 ?? beamSpanModelV210.BeamElement;
						double num153 = item14 * num4;
						double num154 = num133;
						double num155 = 0.0;
						if (element2 != null)
						{
							double num156 = ((item12 + item13) / 2.0 - beamSpanModelV210.DrawX) / num2 / 304.8;
							XYZ xYZ6 = (beamSpanModelV210.EndPoint - beamSpanModelV210.StartPoint).Normalize();
							if (xYZ6.IsZeroLength())
							{
								xYZ6 = XYZ.BasisX;
							}
							XYZ xyz_2 = beamSpanModelV210.StartPoint + xYZ6 * num156;
							double num157 = tyeUlQjguT5(element2, xyz_2, true);
							double num158 = (num157 - num15) * 304.8;
							num154 = num5 - num158 * num4;
							num155 = (flag4 ? num157 : (num157 - item14 / 304.8));
						}
						double num159 = (flag4 ? (num154 + 15.0 + num124) : (num154 + num153 - 15.0 - num124));
						double num160 = item12;
						double num161 = item13;
						object obj2;
						if (num152 != 0)
						{
							if (num150.HasValue && num151.HasValue && Math.Abs(num151.Value - num159) > 0.5)
							{
								double num162 = Math.Abs(num159 - num151.Value) * 2.0;
								num160 = item12 + num162 / 2.0;
								CanvasLines.Add(new PreviewLineItemV2
								{
									X1 = item12 - num162 / 2.0,
									Y1 = num151.Value,
									X2 = num160,
									Y2 = num159,
									Stroke = text7,
									Thickness = 2.0
								});
							}
						}
						else if (!num125.HasValue || !num126.HasValue)
						{
							double num163 = ConcreteCover * num2;
							bool flag5 = num135 <= num163;
							if (num130 == num122 && (!(rebarSet2.AnchorXLeft <= 0.0) || (flag5 & flag4)))
							{
								double num164 = 0.0;
								if (!(flag5 & flag4))
								{
									num164 = rebarSet2.AnchorXLeft * num4;
								}
								else
								{
									num164 = (((beamSpanModelV210.Height <= 0.0) ? 500.0 : beamSpanModelV210.Height) - 2.0 * ConcreteCover) * num4;
									if (num164 < 0.0)
									{
										num164 = 0.0;
									}
								}
								double y4 = ((!flag4) ? (num159 - num164) : (num159 + num164));
								CanvasLines.Add(new PreviewLineItemV2
								{
									X1 = item12,
									Y1 = num159,
									X2 = item12,
									Y2 = y4,
									Stroke = text7,
									Thickness = thickness3
								});
							}
						}
						else
						{
							if (!(Math.Abs(num155 - (num127 ?? num155)) * 304.8 <= 51.0))
							{
								string diameter2 = rebarSet2.Diameter;
								if (diameter2 == null)
								{
									obj2 = null;
								}
								else
								{
									obj2 = diameter2.Replace("D", "").Replace("d", "");
									if (obj2 != null)
									{
										goto IL_36ff;
									}
								}
								obj2 = "16";
								goto IL_36ff;
							}
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num125.Value,
								Y1 = num126.Value,
								X2 = item12,
								Y2 = num159,
								Stroke = text7,
								Thickness = 2.0
							});
						}
						goto IL_2c2a;
						IL_36ff:
						double num165 = (double.TryParse((string?)obj2, out var result2) ? result2 : 16.0);
						double num166 = (flag4 ? TopAnchorMultiplier : BottomAnchorMultiplier);
						if (!(num166 > 0.0))
						{
							num166 = 30.0;
						}
						double num167 = num165 * num166 * num4;
						double num168 = item12 - ConcreteCover * num2;
						double num169 = num125.Value + ConcreteCover * num2;
						double y5 = (flag4 ? (num126.Value + num167) : (num126.Value - num167));
						double y6 = ((!flag4) ? (num159 - num167) : (num159 + num167));
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num125.Value,
							Y1 = num126.Value,
							X2 = num168,
							Y2 = num126.Value,
							Stroke = text7,
							Thickness = 3.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num168,
							Y1 = num126.Value,
							X2 = num168,
							Y2 = y5,
							Stroke = text7,
							Thickness = 2.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num169,
							Y1 = num159,
							X2 = item12,
							Y2 = num159,
							Stroke = text7,
							Thickness = 3.0
						});
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num169,
							Y1 = num159,
							X2 = num169,
							Y2 = y6,
							Stroke = text7,
							Thickness = 2.0
						});
						goto IL_2c2a;
						IL_2c2a:
						if (num152 < list4.Count - 1)
						{
							Tuple<double, double, double, Element> tuple5 = list4[num152 + 1];
							Element element3 = tuple5.Item4 ?? beamSpanModelV210.BeamElement;
							double num170 = num133;
							if (element3 != null)
							{
								double num171 = ((tuple5.Item1 + tuple5.Item2) / 2.0 - beamSpanModelV210.DrawX) / num2 / 304.8;
								XYZ xYZ7 = (beamSpanModelV210.EndPoint - beamSpanModelV210.StartPoint).Normalize();
								if (xYZ7.IsZeroLength())
								{
									xYZ7 = XYZ.BasisX;
								}
								XYZ xyz_3 = beamSpanModelV210.StartPoint + xYZ7 * num171;
								double num172 = (tyeUlQjguT5(element3, xyz_3, true) - num15) * 304.8;
								num170 = num5 - num172 * num4;
							}
							double num173 = ((!flag4) ? (num170 + tuple5.Item3 * num4 - 15.0 - num124) : (num170 + 15.0 + num124));
							if (Math.Abs(num173 - num159) > 0.5)
							{
								double num174 = Math.Abs(num173 - num159) * 2.0;
								num161 = item13 - num174 / 2.0;
							}
						}
						if (!(num161 <= num160))
						{
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num160 - 0.5,
								Y1 = num159,
								X2 = num161 + 0.5,
								Y2 = num159,
								Stroke = text7,
								Thickness = thickness3
							});
						}
						num150 = num161;
						num151 = num159;
						if (num152 == list4.Count - 1)
						{
							if (num130 == num123 && (rebarSet2.AnchorXRight > 0.0 || ((num136 <= ConcreteCover * num2) & flag4)))
							{
								double num175 = 0.0;
								if (!((num136 <= ConcreteCover * num2) & flag4))
								{
									num175 = rebarSet2.AnchorXRight * num4;
								}
								else
								{
									num175 = (((beamSpanModelV210.Height <= 0.0) ? 500.0 : beamSpanModelV210.Height) - 2.0 * ConcreteCover) * num4;
									if (num175 < 0.0)
									{
										num175 = 0.0;
									}
								}
								double y7 = ((!flag4) ? (num159 - num175) : (num159 + num175));
								CanvasLines.Add(new PreviewLineItemV2
								{
									X1 = item13,
									Y1 = num159,
									X2 = item13,
									Y2 = y7,
									Stroke = text7,
									Thickness = thickness3
								});
							}
							num125 = item13;
							num126 = num159;
							num127 = num155;
						}
					}
				}
				CanvasTexts.Add(new PreviewTextItemV2
				{
					X = (drawX3 + num128) / 2.0 - 30.0,
					Y = num129 - (double)((!rebarSet2.Type.ToString().Contains("Top")) ? (-10) : 20),
					Text = $"{rebarSet2.Quantity}{rebarSet2.Diameter}",
					Color = text7
				});
			}
		}
		catch (Exception)
		{
		}
		IOrderedEnumerable<IGrouping<int, RebarSetModel>> orderedEnumerable = from x in jM4UxEaMSmm.RebarSets
			where x.Type == BeamRebarType.SideBar
			group x by x.LayerIndex into g
			orderby g.Key
			select g;
		try
		{
			foreach (IGrouping<int, RebarSetModel> item20 in orderedEnumerable)
			{
				int num176 = item20.Key;
				if (num176 < 1)
				{
					num176 = 1;
				}
				bool flag6 = item20.Any((RebarSetModel rebarSetModel_0) => rebarSetModel_0 == CurrentRebarSet);
				string stroke3 = "#B0BEC5";
				double thickness4 = 1.5;
				if (flag6)
				{
					stroke3 = "#E57373";
					thickness4 = 3.0;
				}
				foreach (RebarSetModel item21 in item20)
				{
					int num177 = item21.StartSupportIndex;
					int num178 = item21.EndSupportIndex - 1;
					if (num177 < 0)
					{
						num177 = 0;
					}
					if (num178 >= jM4UxEaMSmm.Spans.Count)
					{
						num178 = jM4UxEaMSmm.Spans.Count - 1;
					}
					if (num178 < num177)
					{
						continue;
					}
					double? num179 = null;
					double? num180 = null;
					for (int num181 = num177; num181 <= num178; num181++)
					{
						BeamSpanModelV2 beamSpanModelV211 = jM4UxEaMSmm.Spans[num181];
						double num182 = beamSpanModelV211.Height;
						if (num182 <= 0.0 && beamSpanModelV211.BeamElement != null)
						{
							try
							{
								BoundingBoxXYZ boundingBoxXYZ = beamSpanModelV211.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
								if (boundingBoxXYZ != null)
								{
									num182 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
								}
							}
							catch
							{
							}
						}
						if (!(num182 < SideBarMinHeight))
						{
							double num183 = num15;
							if (beamSpanModelV211.BeamElement != null)
							{
								num183 = AZGUlwI6k17(beamSpanModelV211);
							}
							double num184 = (num183 - num15) * 304.8;
							double num185 = num5 - num184 * num4;
							double num186 = ((num182 <= 0.0) ? 500.0 : num182) * num4;
							int num187 = ((SideBarLayers <= 0) ? 1 : SideBarLayers);
							double num188 = num185 + 15.0;
							double num189 = (num185 + num186 - 15.0 - num188) / (double)(num187 + 1);
							double num190 = num188 + num189 * (double)num176;
							double num191 = beamSpanModelV211.LeftSupportWidth * num2;
							double num192 = beamSpanModelV211.RightSupportWidth * num2;
							double num193 = beamSpanModelV211.DrawX + num191 / 2.0;
							double num194 = beamSpanModelV211.DrawX + beamSpanModelV211.DrawWidth - num192 / 2.0;
							if (num181 == num177)
							{
								num193 -= item21.AnchorLeft * num2;
							}
							if (num181 == num178)
							{
								num194 += item21.AnchorRight * num2;
							}
							if (num179.HasValue)
							{
								CanvasLines.Add(new PreviewLineItemV2
								{
									X1 = num179.Value,
									Y1 = num180.Value,
									X2 = num193,
									Y2 = num190,
									Stroke = stroke3,
									Thickness = thickness4
								});
							}
							CanvasLines.Add(new PreviewLineItemV2
							{
								X1 = num193,
								Y1 = num190,
								X2 = num194,
								Y2 = num190,
								Stroke = stroke3,
								Thickness = thickness4
							});
							num179 = num194;
							num180 = num190;
						}
					}
				}
			}
			if (jM4UxEaMSmm.StructuralStirrupList == null || jM4UxEaMSmm.StructuralStirrupList.Count <= 0)
			{
				return;
			}
			foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
			{
				int spanIndex = structuralStirrup.SpanIndex;
				if (spanIndex < 0 || spanIndex >= jM4UxEaMSmm.Spans.Count || structuralStirrup.DefinedPairs == null || structuralStirrup.DefinedPairs.Count == 0)
				{
					continue;
				}
				BeamSpanModelV2 beamSpanModelV212 = jM4UxEaMSmm.Spans[spanIndex];
				double num195 = beamSpanModelV212.Length * num2;
				double drawX5 = beamSpanModelV212.DrawX;
				double num196 = drawX5 + num195;
				double num197 = num5;
				if (beamSpanModelV212.BeamElement != null)
				{
					double num198 = AZGUlwI6k17(beamSpanModelV212);
					num197 = num5 - (num198 - num15) * 304.8 * num4;
				}
				double num199 = ((beamSpanModelV212.Height <= 0.0) ? 500.0 : beamSpanModelV212.Height);
				double num200 = num197 + num199 * num4;
				double num201 = beamSpanModelV212.LeftSupportWidth * num2;
				double num202 = beamSpanModelV212.RightSupportWidth * num2;
				double num203 = drawX5 + num201 / 2.0 + StirrupOffset * num2;
				double num204 = num196 - num202 / 2.0 - StirrupOffset * num2;
				double num205 = beamSpanModelV212.Length - beamSpanModelV212.LeftSupportWidth / 2.0 - beamSpanModelV212.RightSupportWidth / 2.0 - 2.0 * StirrupOffset;
				if (!(num205 >= 0.0))
				{
					num205 = 0.0;
				}
				double num206 = num205 * num2;
				List<Tuple<double, double, double>> list5 = new List<Tuple<double, double, double>>();
				if (structuralStirrup.DistributionType != StirrupDistributionType.Uniform)
				{
					double num207 = aNCUlXTvllN(spanIndex, false);
					double num208 = aNCUlXTvllN(spanIndex + 1, true);
					if (!(num207 > 0.0))
					{
						num207 = num205 / SupportZoneDivisor;
					}
					if (!(num208 > 0.0))
					{
						num208 = num205 / SupportZoneDivisor;
					}
					if (!(SupportRounding <= 0.0))
					{
						num207 = Math.Round(num207 / SupportRounding) * SupportRounding;
						num208 = Math.Round(num208 / SupportRounding) * SupportRounding;
					}
					double num209 = num207 * num2;
					double num210 = num208 * num2;
					if (!(num209 + num210 <= num206))
					{
						double num211 = num206 / (num209 + num210) * 0.9;
						num209 *= num211;
						num210 *= num211;
					}
					list5.Add(new Tuple<double, double, double>(num203, num203 + num209, structuralStirrup.SpacingSupport));
					list5.Add(new Tuple<double, double, double>(num203 + num209, num204 - num210, structuralStirrup.SpacingCenter));
					list5.Add(new Tuple<double, double, double>(num204 - num210, num204, structuralStirrup.SpacingSupport));
				}
				else
				{
					list5.Add(new Tuple<double, double, double>(num203, num204, structuralStirrup.SpacingSupport));
				}
				double num212 = num200 + 30.0;
				string text8 = "Teal";
				for (int num213 = 0; num213 < list5.Count; num213++)
				{
					Tuple<double, double, double> tuple6 = list5[num213];
					double item15 = tuple6.Item1;
					double item16 = tuple6.Item2;
					double item17 = tuple6.Item3;
					double num214 = item16 - item15;
					if (!(num214 >= 1.0))
					{
						continue;
					}
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = item15,
						Y1 = num212,
						X2 = item16,
						Y2 = num212,
						Stroke = text8,
						Thickness = 1.0
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = item15,
						Y1 = num212 - 5.0,
						X2 = item15,
						Y2 = num212 + 5.0,
						Stroke = text8,
						Thickness = 1.0
					});
					CanvasLines.Add(new PreviewLineItemV2
					{
						X1 = item16,
						Y1 = num212 - 5.0,
						X2 = item16,
						Y2 = num212 + 5.0,
						Stroke = text8,
						Thickness = 1.0
					});
					double a6 = num214 / num2;
					string text9 = $"CT: {structuralStirrup.Diameter}@{item17}";
					string text10 = $"{Math.Round(a6)}";
					CanvasTexts.Add(new PreviewTextItemV2
					{
						X = (item15 + item16) / 2.0 - (double)(text9.Length * 3),
						Y = num212 - 24.0,
						Text = text9,
						Color = text8,
						FontSize = 10.0
					});
					CanvasTexts.Add(new PreviewTextItemV2
					{
						X = (item15 + item16) / 2.0 - (double)(text10.Length * 3),
						Y = num212 - 12.0,
						Text = text10,
						Color = text8,
						FontSize = 10.0
					});
					double num215 = item17 * num2;
					if (!(num215 >= 1.0))
					{
						num215 = 1.0;
					}
					int num216 = (int)(num214 / num215);
					if (num216 < 1)
					{
						num216 = 1;
					}
					for (int num217 = ((num213 != 0) ? 1 : 0); num217 <= num216; num217++)
					{
						double num218 = item15 + (double)num217 * num215;
						if (num218 > item16 + 1.0)
						{
							break;
						}
						double y8 = num197 + 15.0;
						double y9 = num200 - 15.0;
						CanvasLines.Add(new PreviewLineItemV2
						{
							X1 = num218,
							Y1 = y8,
							X2 = num218,
							Y2 = y9,
							Stroke = text8,
							Thickness = 0.7
						});
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void WgDUlZHapC8(double double_20, double double_21, double double_22, string string_25)
	{
		double y = double_21 - 15.0;
		CanvasTexts.Add(new PreviewTextItemV2
		{
			X = double_20 - 4.0,
			Y = y,
			Text = string_25,
			Color = "#29B6F6",
			FontSize = 12.0
		});
	}

	private void JvWUlPc3Tdw(double double_20, double double_21, double double_22, double double_23, string string_25, double double_24, int int_14, double double_25 = 0.0, double double_26 = 1.0, bool bool_20 = false)
	{
		if (!(double_23 >= 1.0))
		{
			double_23 = 20.0;
		}
		bool flag = double_25 > 0.0;
		string stroke = "#5F7285";
		double thickness = 2.0;
		string strokeDashArray = null;
		double num = 0.0;
		double value;
		double num3;
		string fill;
		if (!bool_20)
		{
			if (flag)
			{
				double num2 = double_25 * double_26;
				if (!(num2 >= 20.0))
				{
					num2 = 20.0;
				}
				value = double_21;
				num3 = double_21 + num2;
				fill = "#2A3B56";
				stroke = "#8A99AD";
				thickness = 1.5;
				num = 15.0;
			}
			else
			{
				num = (double_22 - double_21) * 0.1;
				if (num < 15.0)
				{
					num = 15.0;
				}
				value = double_21 - num;
				num3 = double_22 + num;
				fill = "#222438";
			}
		}
		else
		{
			num = 15.0;
			value = double_21 - num;
			num3 = double_22 + num;
			fill = "Transparent";
			stroke = "Gray";
			thickness = 1.5;
			strokeDashArray = "4 2";
		}
		double value2 = double_20 - double_23 / 2.0;
		double value3 = double_20 + double_23 / 2.0;
		string points = $"{value2},{value} {value3},{value} {value3},{num3} {value2},{num3}";
		CanvasShapes.Add(new PreviewShapeItemV2
		{
			Points = points,
			Fill = fill,
			Stroke = stroke,
			Thickness = thickness,
			StrokeDashArray = strokeDashArray,
			Tag = int_14,
			IsSupport = true
		});
		double y = (flag ? (num3 + 20.0) : (num3 + 20.0));
		CanvasLines.Add(new PreviewLineItemV2
		{
			X1 = double_20,
			Y1 = double_24 + 20.0,
			X2 = double_20,
			Y2 = y,
			Stroke = "#29B6F6",
			Thickness = 1.0
		});
		cLCUlJd2h6N(double_20, double_24, 15.0, "#29B6F6", CanvasLines);
		CanvasTexts.Add(new PreviewTextItemV2
		{
			X = double_20 - 5.0,
			Y = double_24 - 8.0,
			Text = string_25,
			Color = "#29B6F6"
		});
	}

	private void jxXUlRDSj8F(SecondaryBeamInfo secondaryBeamInfo_0, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, int int_14)
	{
		double num = secondaryBeamInfo_0.Width * double_24;
		if (!(num >= 5.0))
		{
			num = 5.0;
		}
		string text = "";
		double num2 = secondaryBeamInfo_0.Height * double_25;
		if (num2 <= 0.0)
		{
			double num3 = (double_22 - double_21) * 0.4;
			if (!(num3 >= 30.0))
			{
				num3 = 30.0;
			}
			double value = double_20 - num / 2.0;
			double value2 = double_20 + num / 2.0;
			text = $"{value},{double_21 - num3} {value2},{double_21 - num3} {value2},{double_22 + num3} {value},{double_22 + num3}";
		}
		else
		{
			double value3 = double_21 + num2;
			double value4 = double_20 - num / 2.0;
			double value5 = double_20 + num / 2.0;
			text = $"{value4},{double_21} {value5},{double_21} {value5},{value3} {value4},{value3}";
		}
		CanvasShapes.Add(new PreviewShapeItemV2
		{
			Points = text,
			Fill = "#2000BFFF",
			Stroke = "#29B6F6",
			Thickness = 1.0,
			StrokeDashArray = "4 2",
			Tag = secondaryBeamInfo_0,
			IsSecondaryBeam = true
		});
		string text2 = $"DP{int_14}";
		CanvasTexts.Add(new PreviewTextItemV2
		{
			X = double_20 - 10.0,
			Y = double_23 - 8.0,
			Text = text2,
			Color = "#29B6F6",
			FontSize = 10.0
		});
	}

	private void cLCUlJd2h6N(double double_20, double double_21, double double_22, string string_25, ObservableCollection<PreviewLineItemV2> observableCollection_23)
	{
		int num = 16;
		double num2 = Math.PI / 8.0;
		for (int i = 0; i < num; i++)
		{
			double num3 = (double)i * num2;
			double num4 = (double)(i + 1) * num2;
			observableCollection_23.Add(new PreviewLineItemV2
			{
				X1 = double_20 + Math.Cos(num3) * double_22,
				Y1 = double_21 + Math.Sin(num3) * double_22,
				X2 = double_20 + Math.Cos(num4) * double_22,
				Y2 = double_21 + Math.Sin(num4) * double_22,
				Stroke = string_25,
				Thickness = 1.0
			});
		}
	}

	private void ejOUlD3eJfd(double double_20, double double_21, double double_22, string string_25)
	{
		CanvasLines.Add(new PreviewLineItemV2
		{
			X1 = double_20,
			Y1 = double_22,
			X2 = double_21,
			Y2 = double_22,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasLines.Add(new PreviewLineItemV2
		{
			X1 = double_20,
			Y1 = double_22 - 5.0,
			X2 = double_20,
			Y2 = double_22 + 5.0,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasLines.Add(new PreviewLineItemV2
		{
			X1 = double_21,
			Y1 = double_22 - 5.0,
			X2 = double_21,
			Y2 = double_22 + 5.0,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasTexts.Add(new PreviewTextItemV2
		{
			X = (double_20 + double_21) / 2.0 - 15.0,
			Y = double_22 - 15.0,
			Text = string_25,
			Color = "#E0E0E0"
		});
	}

	private void GHeUlbXaWME(Document document_1, ObservableCollection<RebarSetModel> observableCollection_23)
	{
		try
		{
			List<RebarShape> source = new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().ToList();
			List<RebarHookType> source2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
			RebarShape rebarShape = source.FirstOrDefault((RebarShape x) => x.Name == "M_T1");
			if (rebarShape == null)
			{
				rebarShape = source.FirstOrDefault((RebarShape x) => x.Name == "M_00");
			}
			if (rebarShape == null)
			{
				rebarShape = source.FirstOrDefault((RebarShape x) => x.RebarStyle == RebarStyle.StirrupTie);
			}
			RebarHookType rebarHookType = source2.FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			foreach (RebarSetModel item in observableCollection_23)
			{
				if (item.Type == BeamRebarType.Stirrup)
				{
					if (item.SelectedShape == null && rebarShape != null)
					{
						item.SelectedShape = rebarShape;
					}
					if (item.SelectedHookStart == null && rebarHookType != null)
					{
						item.SelectedHookStart = rebarHookType;
					}
					if (item.SelectedHookEnd == null && rebarHookType != null)
					{
						item.SelectedHookEnd = rebarHookType;
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void CreateReinforcement()
	{
		nn2UlBncI0w();
		if (!string.IsNullOrEmpty(TagParamName))
		{
			using Transaction transaction = new Transaction(hGhUxgniLsZ, "Add Rebar Tag Parameter");
			transaction.Start();
			SharedParameterHelper.yxWnptTeJ3m(hGhUxgniLsZ, TagParamName, BuiltInCategory.OST_Rebar);
			transaction.Commit();
		}
		Log("=== Starting CreateReinforcement ===");
		Log($"Model null: {jM4UxEaMSmm == null}");
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		List<BeamGroupModelV2> list = ((jM4UxEaMSmm.BeamGroups.Count <= 0) ? new List<BeamGroupModelV2>
		{
			new BeamGroupModelV2
			{
				Spans = jM4UxEaMSmm.Spans,
				RebarSets = jM4UxEaMSmm.RebarSets,
				StructuralStirrupList = jM4UxEaMSmm.StructuralStirrupList
			}
		} : jM4UxEaMSmm.BeamGroups.ToList());
		Log($"BeamGroups to process: {list.Count}");
		foreach (BeamGroupModelV2 item9 in list)
		{
			jM4UxEaMSmm.Spans = item9.Spans;
			jM4UxEaMSmm.RebarSets = item9.RebarSets;
			jM4UxEaMSmm.StructuralStirrupList = item9.StructuralStirrupList;
			jM4UxEaMSmm.SecondaryBeams = item9.SecondaryBeams;
			jM4UxEaMSmm.SupportLabels = item9.SupportLabels;
			jM4UxEaMSmm.Cover = item9.Cover;
			jM4UxEaMSmm.BeamWidth = item9.BeamWidth;
			jM4UxEaMSmm.BeamHeight = item9.BeamHeight;
			jM4UxEaMSmm.HostElement = item9.HostElement;
			jM4UxEaMSmm.HostMark = item9.Name;
			Log("Processing Group: " + (item9.Name ?? $"Group {item9.Index}"));
			Log($"  Spans count: {jM4UxEaMSmm.Spans.Count}");
			Log($"  RebarSets count: {jM4UxEaMSmm.RebarSets.Count}");
			if (jM4UxEaMSmm.Spans.Count == 0)
			{
				continue;
			}
			if (jM4UxEaMSmm.RebarSets.Count == 0)
			{
				if (!SNkUMxA9tKB(item9) || jM4UxEaMSmm.RebarSets.Count == 0)
				{
					Log("  No config/rebar found. Generating default reinforcement...");
					InitializeDefaultRebarForGroup(item9);
				}
				jM4UxEaMSmm.RebarSets = item9.RebarSets;
				jM4UxEaMSmm.StructuralStirrupList = item9.StructuralStirrupList;
			}
			GHeUlbXaWME(hGhUxgniLsZ, jM4UxEaMSmm.RebarSets);
			for (int i = 0; i < jM4UxEaMSmm.Spans.Count; i++)
			{
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[i];
				Log($"  Span[{i}]: Index={beamSpanModelV22.Index}, Length={beamSpanModelV22.Length:F0}mm, BeamElement={((beamSpanModelV22.BeamElement == null) ? "NULL" : beamSpanModelV22.BeamElement.Id.ToString())}");
			}
			foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
			{
				Log($"  RebarSet: Type={rebarSet.Type}, StartSupport={rebarSet.StartSupportIndex}, EndSupport={rebarSet.EndSupportIndex}, Diameter={rebarSet.Diameter}");
			}
			if (jM4UxEaMSmm.Spans.Count != 0)
			{
				Element beamElement = jM4UxEaMSmm.Spans[0].BeamElement;
				if (beamElement == null)
				{
					Log("First span BeamElement is null - skipping group");
					continue;
				}
				Log($"Host element ID: {beamElement.Id}");
				Log($"Document null: {hGhUxgniLsZ == null}");
				Log($"Document IsModifiable: {hGhUxgniLsZ?.IsModifiable}");
				Log($"Document IsReadOnly: {hGhUxgniLsZ?.IsReadOnly}");
				using Transaction transaction2 = new Transaction(hGhUxgniLsZ, "Create Beam Rebar");
				try
				{
					Log("About to start transaction...");
					FailureHandlingOptions failureHandlingOptions = transaction2.GetFailureHandlingOptions();
					failureHandlingOptions.SetFailuresPreprocessor(new RebarOutsideHostFailureSuppressorV2());
					transaction2.SetFailureHandlingOptions(failureHandlingOptions);
					transaction2.Start();
					Log("Transaction started successfully");
				}
				catch (Exception ex)
				{
					Log("TRANSACTION START FAILED: " + ex.Message);
					Log("Exception type: " + ex.GetType().FullName);
					Log("Stack trace: " + ex.StackTrace);
					System.Windows.MessageBox.Show("Error starting transaction: " + ex.Message, "Error");
					break;
				}
				try
				{
					bool flag = false;
					bool flag2 = false;
					foreach (RebarSetModel p0qZErlbjGV in jM4UxEaMSmm.RebarSets)
					{
						try
						{
							Log($"Processing RebarSet: Type={p0qZErlbjGV.Type}, StartSupport={p0qZErlbjGV.StartSupportIndex}, EndSupport={p0qZErlbjGV.EndSupportIndex}");
							JesDmlZKsjsL3jpK9UJI jesDmlZKsjsL3jpK9UJI = RebarTypeCheckList.FirstOrDefault((JesDmlZKsjsL3jpK9UJI c) => c.Type == p0qZErlbjGV.Type);
							if (jesDmlZKsjsL3jpK9UJI != null && !jesDmlZKsjsL3jpK9UJI.IsChecked)
							{
								Log($"  Skipping {p0qZErlbjGV.Type} - not checked");
								continue;
							}
							string vrtZEf2tO2V = p0qZErlbjGV.Diameter;
							string s = vrtZEf2tO2V.Replace("D", "").Replace("T", "").Replace("F", "");
							double result = 16.0;
							double.TryParse(s, out result);
							double q3HZE2mB592 = result / 304.8;
							RebarBarType rebarBarType = new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - q3HZE2mB592) < 0.0001);
							if (rebarBarType == null)
							{
								rebarBarType = new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == vrtZEf2tO2V);
							}
							if (rebarBarType == null)
							{
								rebarBarType = new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
							}
							if (rebarBarType != null)
							{
								Log("  BarType found: " + rebarBarType.Name);
								double num = 16.0;
								if (double.TryParse(s, out var result2))
								{
									num = result2;
								}
								double num2 = 0.0032808398950131233;
								if (p0qZErlbjGV.Type != BeamRebarType.Stirrup)
								{
									if (p0qZErlbjGV.Type != BeamRebarType.TopAdd)
									{
										if (p0qZErlbjGV.Type != BeamRebarType.BottomAdd)
										{
											if (p0qZErlbjGV.Type != BeamRebarType.SideBar)
											{
												Log($"  Creating Main rebar ({p0qZErlbjGV.Type}): startIdx={p0qZErlbjGV.StartSupportIndex}, endIdx={p0qZErlbjGV.EndSupportIndex}, SpansCount={jM4UxEaMSmm.Spans.Count}");
												int num3 = p0qZErlbjGV.StartSupportIndex;
												int num4 = p0qZErlbjGV.EndSupportIndex - 1;
												if (num3 < 0)
												{
													num3 = 0;
												}
												if (num4 >= jM4UxEaMSmm.Spans.Count)
												{
													num4 = jM4UxEaMSmm.Spans.Count - 1;
												}
												if (num4 >= num3)
												{
													Log($"  Adjusted indices: startIdx={num3}, endIdx={num4}");
													Element beamElement2 = jM4UxEaMSmm.Spans[num3].BeamElement;
													if (beamElement2 == null)
													{
														Log($"  Warning: BeamElement at span {num3} is null, using span 0");
														beamElement2 = jM4UxEaMSmm.Spans[0].BeamElement;
													}
													XYZ startPoint = jM4UxEaMSmm.Spans[num3].StartPoint;
													XYZ xYZ = jM4UxEaMSmm.Spans[num3].EndPoint - startPoint;
													if (xYZ.IsZeroLength())
													{
														xYZ = new XYZ(1.0, 0.0, 0.0);
													}
													XYZ source = xYZ.Normalize();
													XYZ xYZ2 = new XYZ(0.0, 0.0, 1.0).CrossProduct(source);
													if (xYZ2.IsZeroLength())
													{
														xYZ2 = new XYZ(1.0, 0.0, 0.0).CrossProduct(source);
														if (xYZ2.IsZeroLength())
														{
															xYZ2 = new XYZ(0.0, 1.0, 0.0);
														}
													}
													xYZ2 = xYZ2.Normalize();
													bool flag3 = p0qZErlbjGV.Type.ToString().Contains("Top");
													double num5 = ConcreteCover + StirrupDiameter + num / 2.0 + (double)(p0qZErlbjGV.LayerIndex - 1) * LayerSpacing;
													_ = jM4UxEaMSmm.Spans[num3].Width - 2.0 * (ConcreteCover + StirrupDiameter) - num;
													List<List<Curve>> list2 = new List<List<Curve>>();
													List<Curve> list3 = new List<Curve>();
													double num6 = 0.0;
													XYZ xYZ3 = null;
													new XYZ(0.0, 0.0, 0.0);
													Element beamElement3 = jM4UxEaMSmm.Spans[num3].BeamElement;
													if (beamElement3 != null)
													{
														BoundingBoxXYZ boundingBoxXYZ = beamElement3.get_BoundingBox((Autodesk.Revit.DB.View)null);
														if (boundingBoxXYZ != null)
														{
															_ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
														}
													}
													for (int num7 = num3; num7 <= num4; num7++)
													{
														BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[num7];
														Element beamElement4 = beamSpanModelV23.BeamElement;
														if (beamElement4 == null)
														{
															continue;
														}
														XYZ startPoint2 = beamSpanModelV23.StartPoint;
														XYZ endPoint = beamSpanModelV23.EndPoint;
														XYZ xYZ4 = (endPoint - startPoint2).Normalize();
														if (xYZ4.IsZeroLength())
														{
															xYZ4 = new XYZ(1.0, 0.0, 0.0);
														}
														double num8 = beamSpanModelV23.LeftSupportWidth * num2;
														double num9 = beamSpanModelV23.RightSupportWidth * num2;
														XYZ xYZ5 = startPoint2 + xYZ4 * (num8 / 2.0);
														XYZ source2 = endPoint - xYZ4 * (num9 / 2.0);
														double num10 = xYZ5.DistanceTo(source2);
														if (!(num10 >= 0.1))
														{
															num10 = 0.1;
														}
														XYZ xYZ6 = xYZ5 + xYZ4 * (num10 * 0.35);
														XYZ xYZ7 = xYZ5 + xYZ4 * (num10 * 0.65);
														double num11 = tyeUlQjguT5(beamElement4, xYZ6, flag3);
														double num12 = tyeUlQjguT5(beamElement4, xYZ7, flag3);
														double num13 = xYZ6.DistanceTo(xYZ7);
														double num14 = 0.0;
														if (!(num13 <= 0.001))
														{
															num14 = (num12 - num11) / num13;
														}
														double num15 = num11 - num14 * (num10 * 0.35);
														double num16 = num12 + num14 * (num10 * 0.35);
														double num17 = num5 * num2;
														if (flag3)
														{
															num15 -= num17;
															num16 -= num17;
														}
														else
														{
															num15 += num17;
															num16 += num17;
														}
														XYZ source3 = new XYZ(0.0, 0.0, 1.0);
														XYZ xYZ8 = xYZ4.CrossProduct(source3);
														if (!(Math.Abs(xYZ4.Z) <= 0.9))
														{
															source3 = new XYZ(1.0, 0.0, 0.0);
															xYZ8 = xYZ4.CrossProduct(source3);
														}
														XYZ xYZ9 = xYZ8.Normalize();
														double num18 = 0.0;
														try
														{
															BoundingBoxXYZ boundingBoxXYZ2 = beamElement4.get_BoundingBox((Autodesk.Revit.DB.View)null);
															if (boundingBoxXYZ2 != null)
															{
																XYZ xYZ10 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
																IntersectionResult intersectionResult = Line.CreateUnbound(startPoint2, xYZ4).Project(xYZ10);
																if (intersectionResult != null)
																{
																	num18 = (xYZ10 - intersectionResult.XYZPoint).DotProduct(xYZ9);
																}
															}
														}
														catch
														{
														}
														fgYUl6Ijm52(beamElement4, startPoint2, xYZ9, out var double_, out var double_2);
														if (double_2 <= double_)
														{
														}
														XYZ xYZ11 = startPoint2 + xYZ9 * num18;
														xYZ5 = xYZ11 + xYZ4 * (num8 / 2.0);
														source2 = xYZ11 + xYZ4 * (beamSpanModelV23.Length * num2 - num9 / 2.0);
														double num19 = ((double_2 - double_ <= 0.01) ? (beamSpanModelV23.Width * num2) : (double_2 - double_));
														double num20 = ConcreteCover * num2;
														double num21 = StirrupDiameter * num2;
														double num22 = num19 - 2.0 * num20 - 2.0 * num21 - num / 304.8;
														double num23 = num22 / 2.0;
														XYZ xYZ12 = xYZ5 + xYZ9 * num23;
														xYZ12 = new XYZ(xYZ12.X, xYZ12.Y, num15);
														XYZ xYZ13 = source2 + xYZ9 * num23;
														xYZ13 = new XYZ(xYZ13.X, xYZ13.Y, num16);
														num6 = num22;
														bool flag4 = false;
														bool flag5 = false;
														if (num3 == 0)
														{
															flag4 = true;
														}
														else
														{
															BeamSpanModelV2 beamSpanModelV24 = jM4UxEaMSmm.Spans[num3];
															flag4 = !(beamSpanModelV24.LeftSupportWidth <= ConcreteCover) || beamSpanModelV24.LeftSupportHeight > 0.0;
														}
														int endSupportIndex = p0qZErlbjGV.EndSupportIndex;
														if (endSupportIndex != jM4UxEaMSmm.Spans.Count)
														{
															if (endSupportIndex > 0 && endSupportIndex < jM4UxEaMSmm.Spans.Count)
															{
																BeamSpanModelV2 beamSpanModelV25 = jM4UxEaMSmm.Spans[endSupportIndex];
																flag5 = !(beamSpanModelV25.LeftSupportWidth <= ConcreteCover) || beamSpanModelV25.LeftSupportHeight > 0.0;
															}
														}
														else
														{
															flag5 = true;
														}
														bool flag6 = false;
														bool flag7 = false;
														if (num3 == 0 && jM4UxEaMSmm.Spans.Count > 0)
														{
															flag6 = jM4UxEaMSmm.Spans[0].LeftSupportHeight > 0.0;
														}
														if (num4 == jM4UxEaMSmm.Spans.Count - 1 && jM4UxEaMSmm.Spans.Count > 0)
														{
															flag7 = jM4UxEaMSmm.Spans[num4].RightSupportHeight > 0.0;
														}
														bool flag8 = ((AnchorAtBeamHeight & flag3) && num3 == 0 && num7 == num3) | flag6;
														bool flag9 = ((AnchorAtBeamHeight & flag3) && num4 == jM4UxEaMSmm.Spans.Count - 1 && num7 == num4) | flag7;
														if ((num7 == num3 && !flag8) & flag4)
														{
															double num24 = num8 - ConcreteCover * num2;
															if (!(num24 >= 0.0))
															{
																num24 = 0.0;
															}
															double num25 = (p0qZErlbjGV.AnchorLeft - p0qZErlbjGV.AnchorXLeft) * num2;
															if (!(num25 <= num24))
															{
																num25 = num24;
															}
															if (!(num25 >= 0.0))
															{
																num25 = 0.0;
															}
															xYZ12 -= xYZ4 * num25;
														}
														if ((num7 == num4 && !flag9) & flag5)
														{
															double num26 = num9 - ConcreteCover * num2;
															if (!(num26 >= 0.0))
															{
																num26 = 0.0;
															}
															double num27 = (p0qZErlbjGV.AnchorRight - p0qZErlbjGV.AnchorXRight) * num2;
															if (!(num27 <= num26))
															{
																num27 = num26;
															}
															if (!(num27 >= 0.0))
															{
																num27 = 0.0;
															}
															xYZ13 += xYZ4 * num27;
														}
														if (num7 != num3 || num3 != 0)
														{
															if ((num7 == num3 && p0qZErlbjGV.AnchorXLeft > 0.0) & flag4)
															{
																double anchorXLeft = p0qZErlbjGV.AnchorXLeft;
																double num28 = ((!(anchorXLeft >= MinBendLength)) ? MinBendLength : anchorXLeft);
																if (!flag3 && num28 > 0.0)
																{
																	num28 = Math.Max(MinBendLength, num28 - 0.5 * num);
																}
																double num29 = num28 * num2;
																XYZ xYZ14 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																XYZ xYZ15 = xYZ12 + xYZ14 * num29;
																if (xYZ15.DistanceTo(xYZ12) > 0.001)
																{
																	Line item = Line.CreateBound(xYZ15, xYZ12);
																	if (list3.Count != 0)
																	{
																		list3.Insert(0, item);
																	}
																	else
																	{
																		list3.Add(item);
																	}
																}
															}
														}
														else
														{
															double num30 = ConcreteCover * num2;
															bool flag10 = num8 <= num30;
															bool flag11 = beamSpanModelV23.LeftSupportHeight > 0.0;
															if (!((flag10 | flag11) & flag3))
															{
																if ((flag10 | flag11) && !flag3)
																{
																	if (flag10)
																	{
																		xYZ12 += xYZ4 * num30;
																	}
																	else if (flag11)
																	{
																		double num31 = num8 - num30;
																		if (!(num31 >= 0.0))
																		{
																			num31 = 0.0;
																		}
																		xYZ12 -= xYZ4 * num31;
																	}
																}
																else if ((AnchorAtBeamHeight & flag3) && !flag10 && !flag11)
																{
																	double num32 = num8 - num30;
																	if (!(num32 >= 0.0))
																	{
																		num32 = 0.0;
																	}
																	double num33 = p0qZErlbjGV.AnchorLeft * num2 - num32;
																	double num34 = beamSpanModelV23.Height * num2;
																	if (num34 <= 0.0)
																	{
																		try
																		{
																			BoundingBoxXYZ boundingBoxXYZ3 = beamElement4.get_BoundingBox((Autodesk.Revit.DB.View)null);
																			if (boundingBoxXYZ3 != null)
																			{
																				num34 = Math.Abs(boundingBoxXYZ3.Max.Z - boundingBoxXYZ3.Min.Z);
																			}
																		}
																		catch
																		{
																			num34 = 500.0 * num2;
																		}
																	}
																	double num35 = num34 - 2.0 * num30 - 2.0 * num21 - 2.0 * (num * num2);
																	double num36 = MinBendLength * num2;
																	double num37 = num33;
																	if (!(num37 >= num36))
																	{
																		num37 = num36;
																	}
																	if (!(num37 <= num35))
																	{
																		num37 = num35;
																	}
																	double z = xYZ12.Z;
																	XYZ xYZ16 = new XYZ(xYZ12.X, xYZ12.Y, z) - xYZ4 * num32;
																	XYZ xYZ17 = xYZ16 + new XYZ(0.0, 0.0, 0.0 - num37);
																	if (!(xYZ17.DistanceTo(xYZ16) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ17, xYZ16);
																	}
																	if (xYZ16.DistanceTo(xYZ12) > 0.001)
																	{
																		h5sUlG7x3IY(list3, xYZ16, xYZ12);
																	}
																}
																else if (p0qZErlbjGV.AnchorXLeft > 0.0 && !flag10)
																{
																	double anchorXLeft2 = p0qZErlbjGV.AnchorXLeft;
																	double num38 = ((anchorXLeft2 >= MinBendLength) ? anchorXLeft2 : MinBendLength);
																	if (!flag3 && num38 > 0.0)
																	{
																		num38 = Math.Max(MinBendLength, num38 - 0.5 * num);
																	}
																	double num39 = num38 * num2;
																	XYZ xYZ18 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																	XYZ xYZ19 = xYZ12 + xYZ18 * num39;
																	if (xYZ19.DistanceTo(xYZ12) > 0.001)
																	{
																		Line item2 = Line.CreateBound(xYZ19, xYZ12);
																		if (list3.Count == 0)
																		{
																			list3.Add(item2);
																		}
																		else
																		{
																			list3.Insert(0, item2);
																		}
																	}
																}
															}
															else
															{
																double num40;
																if (p0qZErlbjGV.IsAutoAnchor || p0qZErlbjGV.AnchorXLeft <= 0.0)
																{
																	num40 = beamSpanModelV23.Height * num2 - 2.0 * num30 - 2.0 * num21 - 2.0 * (num * num2);
																	double num41 = MinBendLength * num2;
																	if (!(num40 >= num41))
																	{
																		num40 = num41;
																	}
																}
																else
																{
																	num40 = ((p0qZErlbjGV.AnchorXLeft >= MinBendLength) ? p0qZErlbjGV.AnchorXLeft : MinBendLength) * num2;
																}
																XYZ xYZ20;
																if (flag10)
																{
																	xYZ20 = xYZ12 + xYZ4 * num30;
																}
																else if (flag11)
																{
																	double num42 = num8 - num30;
																	if (!(num42 >= 0.0))
																	{
																		num42 = 0.0;
																	}
																	xYZ20 = xYZ12 - xYZ4 * num42;
																}
																else
																{
																	xYZ20 = xYZ12;
																}
																XYZ xYZ21 = new XYZ(xYZ20.X, xYZ20.Y, xYZ20.Z - num40);
																if (!(xYZ20.DistanceTo(xYZ21) <= 0.01))
																{
																	h5sUlG7x3IY(list3, xYZ21, xYZ20);
																}
																if (!flag11 || flag10 || !(xYZ20.DistanceTo(xYZ12) > 0.01))
																{
																	xYZ12 = xYZ20;
																}
																else
																{
																	h5sUlG7x3IY(list3, xYZ20, xYZ12);
																}
															}
														}
														if (xYZ3 != null)
														{
															if (!(Math.Abs(xYZ12.Z - xYZ3.Z) * 304.8 <= 50.5))
															{
																double num43 = ((p0qZErlbjGV.Type != BeamRebarType.TopMain) ? BottomAnchorMultiplier : TopAnchorMultiplier);
																if (!(num43 > 0.0))
																{
																	num43 = 30.0;
																}
																double num44 = num43 * num;
																BeamSpanModelV2 beamSpanModelV26 = jM4UxEaMSmm.Spans[num7 - 1];
																BeamSpanModelV2 beamSpanModelV27 = jM4UxEaMSmm.Spans[num7];
																double num45 = (beamSpanModelV26.RightSupportWidth + beamSpanModelV27.LeftSupportWidth) / 2.0;
																if (!(num45 >= ConcreteCover * 2.0))
																{
																	num45 = Math.Abs((xYZ12 - xYZ3).DotProduct((!xYZ4.IsZeroLength()) ? xYZ4 : new XYZ(1.0, 0.0, 0.0))) * 304.8;
																}
																bool flag12 = num45 > ConcreteCover;
																XYZ xYZ22 = (xYZ3 + xYZ12) / 2.0;
																double num46 = num45;
																double num47 = num46 / 2.0 * num2;
																XYZ xYZ23 = xYZ22 - xYZ4 * num47;
																XYZ xYZ24 = xYZ22 + xYZ4 * num47;
																if (flag12 && list3.Any())
																{
																	XYZ xYZ25 = new XYZ(xYZ23.X, xYZ23.Y, xYZ3.Z);
																	XYZ xYZ26 = new XYZ(xYZ24.X, xYZ24.Y, xYZ3.Z);
																	if (!(xYZ3.DistanceTo(xYZ25) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ3, xYZ25);
																	}
																	double num48 = ConcreteCover * num2;
																	XYZ xYZ27 = xYZ26 - xYZ4 * num48;
																	if (!(xYZ25.DistanceTo(xYZ27) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ25, xYZ27);
																	}
																	double num49 = num46 - ConcreteCover;
																	if (!(num49 >= 0.0))
																	{
																		num49 = 0.0;
																	}
																	double num50 = num44 - num49;
																	if (!(num50 >= 0.0))
																	{
																		num50 = 0.0;
																	}
																	double num51 = num50 * num2;
																	if (num50 > 0.0)
																	{
																		XYZ xYZ28 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																		XYZ xYZ29 = xYZ27 + xYZ28 * num51;
																		if (xYZ27.DistanceTo(xYZ29) > 0.001)
																		{
																			h5sUlG7x3IY(list3, xYZ27, xYZ29);
																		}
																	}
																}
																if (list3.Any())
																{
																	list2.Add(new List<Curve>(list3));
																}
																list3.Clear();
																if (flag12)
																{
																	XYZ xYZ30 = new XYZ(xYZ23.X, xYZ23.Y, xYZ12.Z);
																	XYZ xYZ31 = new XYZ(xYZ24.X, xYZ24.Y, xYZ12.Z);
																	double num52 = ConcreteCover * num2;
																	XYZ xYZ32 = xYZ30 + xYZ4 * num52;
																	double num53 = num46 - ConcreteCover;
																	if (!(num53 >= 0.0))
																	{
																		num53 = 0.0;
																	}
																	double num54 = num44 - num53;
																	if (!(num54 >= 0.0))
																	{
																		num54 = 0.0;
																	}
																	double num55 = num54 * num2;
																	if (!(num54 <= 0.0))
																	{
																		XYZ xYZ33 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																		XYZ xYZ34 = xYZ32 + xYZ33 * num55;
																		if (xYZ34.DistanceTo(xYZ32) > 0.001)
																		{
																			Line item3 = Line.CreateBound(xYZ34, xYZ32);
																			list3.Add(item3);
																		}
																	}
																	if (!(xYZ32.DistanceTo(xYZ31) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ32, xYZ31);
																	}
																	if (xYZ31.DistanceTo(xYZ12) > 0.001)
																	{
																		h5sUlG7x3IY(list3, xYZ31, xYZ12);
																	}
																}
															}
															else
															{
																XYZ xYZ35 = (xYZ3 + xYZ12) / 2.0;
																BeamSpanModelV2 beamSpanModelV28 = jM4UxEaMSmm.Spans[num7 - 1];
																BeamSpanModelV2 beamSpanModelV29 = jM4UxEaMSmm.Spans[num7];
																double num56 = (beamSpanModelV28.RightSupportWidth + beamSpanModelV29.LeftSupportWidth) / 2.0 / 2.0 * num2;
																XYZ xYZ36 = xYZ35 - xYZ4 * num56;
																XYZ xYZ37 = xYZ35 + xYZ4 * num56;
																XYZ xYZ38 = new XYZ(xYZ36.X, xYZ36.Y, xYZ3.Z);
																if (xYZ3.DistanceTo(xYZ38) > 0.001)
																{
																	h5sUlG7x3IY(list3, xYZ3, xYZ38);
																}
																XYZ xYZ39 = new XYZ(xYZ37.X, xYZ37.Y, xYZ12.Z);
																if (!(xYZ38.DistanceTo(xYZ39) <= 0.001))
																{
																	h5sUlG7x3IY(list3, xYZ38, xYZ39);
																}
																if (xYZ39.DistanceTo(xYZ12) > 0.001)
																{
																	h5sUlG7x3IY(list3, xYZ39, xYZ12);
																}
															}
														}
														if (beamSpanModelV23.VirtualSupports != null && beamSpanModelV23.VirtualSupports.Count > 0)
														{
															List<Tuple<XYZ, XYZ, Element>> list4 = new List<Tuple<XYZ, XYZ, Element>>();
															XYZ item4 = xYZ12;
															for (int num57 = 0; num57 < beamSpanModelV23.VirtualSupports.Count; num57++)
															{
																XYZ xYZ40 = beamSpanModelV23.VirtualSupports[num57].Position + xYZ9 * num18 + xYZ9 * num23;
																XYZ xYZ41 = new XYZ(xYZ40.X, xYZ40.Y, xYZ12.Z);
																Element item5;
																if (num57 != 0)
																{
																	item5 = ((num57 - 1 >= beamSpanModelV23.AdditionalBeamElements.Count) ? beamSpanModelV23.BeamElement : beamSpanModelV23.AdditionalBeamElements[num57 - 1]);
																}
																else
																{
																	item5 = beamSpanModelV23.BeamElement;
																}
																list4.Add(Tuple.Create(item4, xYZ41, item5));
																item4 = xYZ41;
															}
															Element item6 = ((beamSpanModelV23.VirtualSupports.Count - 1 >= beamSpanModelV23.AdditionalBeamElements.Count) ? beamSpanModelV23.BeamElement : beamSpanModelV23.AdditionalBeamElements[beamSpanModelV23.VirtualSupports.Count - 1]);
															list4.Add(Tuple.Create(item4, xYZ13, item6));
															XYZ xYZ42 = null;
															for (int num58 = 0; num58 < list4.Count; num58++)
															{
																Tuple<XYZ, XYZ, Element> tuple = list4[num58];
																XYZ item7 = tuple.Item1;
																XYZ item8 = tuple.Item2;
																Element element_ = tuple.Item3 ?? beamSpanModelV23.BeamElement;
																if (!(item7.DistanceTo(item8) >= 0.001))
																{
																	continue;
																}
																double num59 = item7.DistanceTo(item8);
																XYZ xYZ43 = (item8 - item7).Normalize();
																if (xYZ43.IsZeroLength())
																{
																	xYZ43 = xYZ4;
																}
																XYZ xyz_ = item7 + xYZ43 * (num59 * 0.35);
																XYZ xyz_2 = item7 + xYZ43 * (num59 * 0.65);
																double num60 = tyeUlQjguT5(element_, xyz_, flag3);
																double num61 = tyeUlQjguT5(element_, xyz_2, flag3);
																double num62 = 0.0;
																if (!(num59 <= 0.001))
																{
																	num62 = (num61 - num60) / (num59 * 0.3);
																}
																double num63 = num60 - num62 * (num59 * 0.35);
																double num64 = num61 + num62 * (num59 * 0.35);
																if (!flag3)
																{
																	num63 += num17;
																	num64 += num17;
																}
																else
																{
																	num63 -= num17;
																	num64 -= num17;
																}
																XYZ xYZ44 = new XYZ(item7.X, item7.Y, num63);
																XYZ xYZ45 = new XYZ(item8.X, item8.Y, num64);
																if (num58 == 0)
																{
																	xYZ44 = new XYZ(xYZ44.X, xYZ44.Y, xYZ12.Z);
																}
																if (num58 > 0 && xYZ42 != null)
																{
																	double value = xYZ44.Z - xYZ42.Z;
																	if (!(Math.Abs(value) <= 0.001))
																	{
																		double num65 = Math.Abs(value) * 6.0;
																		XYZ xYZ46 = xYZ42 - xYZ4 * (num65 / 2.0);
																		XYZ xYZ47 = xYZ44 + xYZ4 * (num65 / 2.0);
																		if (list3.Count > 0)
																		{
																			XYZ endPoint2 = list3.Last().GetEndPoint(0);
																			if (endPoint2.DistanceTo(xYZ46) > 0.01)
																			{
																				list3.RemoveAt(list3.Count - 1);
																				h5sUlG7x3IY(list3, endPoint2, xYZ46);
																			}
																		}
																		h5sUlG7x3IY(list3, xYZ46, xYZ47);
																		xYZ44 = xYZ47;
																	}
																	else if (xYZ42.DistanceTo(xYZ44) > 0.001)
																	{
																		h5sUlG7x3IY(list3, xYZ42, xYZ44);
																	}
																}
																if (xYZ44.DistanceTo(xYZ45) > 0.001)
																{
																	h5sUlG7x3IY(list3, xYZ44, xYZ45);
																}
																xYZ42 = xYZ45;
															}
															if (xYZ42 != null)
															{
																xYZ13 = xYZ42;
															}
														}
														else if (!(xYZ12.DistanceTo(xYZ13) <= 0.001))
														{
															h5sUlG7x3IY(list3, xYZ12, xYZ13);
														}
														if (num7 != num4 || num4 != jM4UxEaMSmm.Spans.Count - 1)
														{
															if ((num7 == num4 && p0qZErlbjGV.AnchorXRight > 0.0) & flag5)
															{
																double anchorXRight = p0qZErlbjGV.AnchorXRight;
																double num66 = ((anchorXRight >= MinBendLength) ? anchorXRight : MinBendLength);
																if (!flag3 && !(num66 <= 0.0))
																{
																	num66 = Math.Max(MinBendLength, num66 - 0.5 * num);
																}
																double num67 = num66 * num2;
																XYZ xYZ48 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																XYZ xYZ49 = xYZ13 + xYZ48 * num67;
																if (xYZ13.DistanceTo(xYZ49) > 0.001)
																{
																	h5sUlG7x3IY(list3, xYZ13, xYZ49);
																}
															}
														}
														else
														{
															double num68 = ConcreteCover * num2;
															bool flag13 = num9 <= num68;
															bool flag14 = beamSpanModelV23.RightSupportHeight > 0.0;
															if ((flag13 | flag14) & flag3)
															{
																double num69;
																if (p0qZErlbjGV.IsAutoAnchor || p0qZErlbjGV.AnchorXRight <= 0.0)
																{
																	num69 = beamSpanModelV23.Height * num2 - 2.0 * num68 - 2.0 * num21 - 2.0 * (num * num2);
																	double num70 = MinBendLength * num2;
																	if (num69 < num70)
																	{
																		num69 = num70;
																	}
																}
																else
																{
																	num69 = ((p0qZErlbjGV.AnchorXRight >= MinBendLength) ? p0qZErlbjGV.AnchorXRight : MinBendLength) * num2;
																}
																XYZ xYZ50;
																if (flag13)
																{
																	xYZ50 = xYZ13 - xYZ4 * num68;
																}
																else if (flag14)
																{
																	double num71 = num9 - num68;
																	if (!(num71 >= 0.0))
																	{
																		num71 = 0.0;
																	}
																	xYZ50 = xYZ13 + xYZ4 * num71;
																}
																else
																{
																	xYZ50 = xYZ13;
																}
																XYZ xYZ51 = new XYZ(xYZ50.X, xYZ50.Y, xYZ50.Z - num69);
																if (list3.Count > 0)
																{
																	list3.RemoveAt(list3.Count - 1);
																	if (xYZ12.DistanceTo(xYZ50) > 0.01)
																	{
																		h5sUlG7x3IY(list3, xYZ12, xYZ50);
																	}
																}
																if (xYZ50.DistanceTo(xYZ51) > 0.01)
																{
																	h5sUlG7x3IY(list3, xYZ50, xYZ51);
																}
															}
															else if (!(flag13 | flag14) || flag3)
															{
																if ((AnchorAtBeamHeight & flag3) && !flag13 && !flag14)
																{
																	double num72 = num9 - num68;
																	if (!(num72 >= 0.0))
																	{
																		num72 = 0.0;
																	}
																	double num73 = beamSpanModelV23.Height * num2;
																	if (num73 <= 0.0)
																	{
																		try
																		{
																			BoundingBoxXYZ boundingBoxXYZ4 = beamElement4.get_BoundingBox((Autodesk.Revit.DB.View)null);
																			if (boundingBoxXYZ4 != null)
																			{
																				num73 = Math.Abs(boundingBoxXYZ4.Max.Z - boundingBoxXYZ4.Min.Z);
																			}
																		}
																		catch
																		{
																			num73 = 500.0 * num2;
																		}
																	}
																	double num74 = p0qZErlbjGV.AnchorRight * num2 - num72;
																	double num75 = num73 - 2.0 * num68 - 2.0 * num21 - 2.0 * (num * num2);
																	double num76 = MinBendLength * num2;
																	double num77 = num74;
																	if (!(num77 >= num76))
																	{
																		num77 = num76;
																	}
																	if (!(num77 <= num75))
																	{
																		num77 = num75;
																	}
																	double z2 = xYZ13.Z;
																	XYZ xYZ52 = new XYZ(xYZ13.X, xYZ13.Y, z2) + xYZ4 * num72;
																	XYZ xYZ53 = xYZ52 + new XYZ(0.0, 0.0, 0.0 - num77);
																	if (!(xYZ13.DistanceTo(xYZ52) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ13, xYZ52);
																	}
																	if (!(xYZ52.DistanceTo(xYZ53) <= 0.001))
																	{
																		h5sUlG7x3IY(list3, xYZ52, xYZ53);
																	}
																}
																else if (p0qZErlbjGV.AnchorXRight > 0.0 && !flag13)
																{
																	double anchorXRight2 = p0qZErlbjGV.AnchorXRight;
																	double num78 = ((anchorXRight2 >= MinBendLength) ? anchorXRight2 : MinBendLength);
																	if (!flag3 && num78 > 0.0)
																	{
																		num78 = Math.Max(MinBendLength, num78 - 0.5 * num);
																	}
																	double num79 = num78 * num2;
																	XYZ xYZ54 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																	XYZ xYZ55 = xYZ13 + xYZ54 * num79;
																	if (xYZ13.DistanceTo(xYZ55) > 0.001)
																	{
																		h5sUlG7x3IY(list3, xYZ13, xYZ55);
																	}
																}
															}
															else
															{
																XYZ xYZ56;
																if (flag13)
																{
																	xYZ56 = xYZ13 - xYZ4 * num68;
																}
																else if (flag14)
																{
																	double num80 = num9 - num68;
																	if (!(num80 >= 0.0))
																	{
																		num80 = 0.0;
																	}
																	xYZ56 = xYZ13 + xYZ4 * num80;
																}
																else
																{
																	xYZ56 = xYZ13;
																}
																if (xYZ12.DistanceTo(xYZ56) > 0.01 && xYZ56.DistanceTo(xYZ13) > 0.001 && list3.Count > 0)
																{
																	list3.RemoveAt(list3.Count - 1);
																	h5sUlG7x3IY(list3, xYZ12, xYZ56);
																}
															}
														}
														xYZ3 = xYZ13;
													}
													if (list3.Any())
													{
														list2.Add(list3);
													}
													foreach (List<Curve> item10 in list2)
													{
														List<Curve> list5 = Vg7UlhCOYKr(item10);
														if (list5.Count <= 0)
														{
															continue;
														}
														bool flag15 = true;
														for (int num81 = 0; num81 < list5.Count - 1; num81++)
														{
															XYZ endPoint3 = list5[num81].GetEndPoint(1);
															XYZ endPoint4 = list5[num81 + 1].GetEndPoint(0);
															if (!(endPoint3.DistanceTo(endPoint4) <= 0.01))
															{
																flag15 = false;
																string msg = $"Curve chain has gap at index {num81}: {endPoint3.DistanceTo(endPoint4) * 304.8:F1}mm";
																Log(msg);
																break;
															}
														}
														if (flag15)
														{
															if (xYZ2.IsZeroLength())
															{
																xYZ2 = new XYZ(0.0, 1.0, 0.0);
															}
															bool flag16 = true;
															if (list5.Count != 0)
															{
																for (int num82 = 0; num82 < list5.Count; num82++)
																{
																	if (list5[num82] == null)
																	{
																		flag16 = false;
																		break;
																	}
																	if (list5[num82].Length < 0.005)
																	{
																		flag16 = false;
																		_ = $"Curve {num82} too short: {list5[num82].Length * 304.8:F2}mm";
																		break;
																	}
																	if (num82 > 0)
																	{
																		double num83 = list5[num82 - 1].GetEndPoint(1).DistanceTo(list5[num82].GetEndPoint(0));
																		if (num83 > 0.005)
																		{
																			flag16 = false;
																			_ = $"Curve Chain Gap at {num82}: {num83 * 304.8:F2}mm";
																			break;
																		}
																	}
																}
															}
															else
															{
																flag16 = false;
															}
															if (!flag16)
															{
																continue;
															}
															try
															{
																Rebar rebar = RebarApiCompat.CreateFromCurves(hGhUxgniLsZ, RebarStyle.Standard, rebarBarType, null, null, beamElement2, xYZ2, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
																if (rebar != null)
																{
																	if (p0qZErlbjGV.Quantity > 1 && !(num6 <= 0.0))
																	{
																		rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(p0qZErlbjGV.Quantity, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
																	}
																	yvAUlyP0d2L(rebar, beamElement2, p0qZErlbjGV);
																	gUZUlSdBp55(rebar, beamElement2, flag3, num5);
																	OnRUx80jCa4.Add(rebar);
																}
															}
															catch (Exception ex2)
															{
																string msg2 = $"Error creating Main Rebar Set {p0qZErlbjGV.Type} (Spans {num3}-{num4}): {ex2.Message}";
																Log(msg2);
															}
														}
														else
														{
															string msg3 = "Skipping rebar creation due to discontinuous curves";
															Log(msg3);
														}
													}
												}
												else
												{
													Log($"  Skipping - endIdx ({num4}) < startIdx ({num3})");
												}
											}
											else
											{
												Log($"  Creating SideBar from support {p0qZErlbjGV.StartSupportIndex} to {p0qZErlbjGV.EndSupportIndex}...");
												ap5UxFcJeuR.zY3smmsuf7F(hGhUxgniLsZ, p0qZErlbjGV, rebarBarType, num);
												Log("  SideBar created successfully");
												if (!string.IsNullOrEmpty(SideBarTieDiameter) && SideBarTieSpacing > 0.0)
												{
													Log("  Creating SideBar ties...");
													ap5UxFcJeuR.HtJsmjShUwH(hGhUxgniLsZ, p0qZErlbjGV, num);
													Log("  SideBar ties created successfully");
												}
											}
										}
										else
										{
											Log($"  Creating BottomAdd in span {p0qZErlbjGV.StartSupportIndex}...");
											mV1UxkAVJMe.M2ZsmiJcRBI(hGhUxgniLsZ, p0qZErlbjGV, rebarBarType, num);
											Log("  BottomAdd created successfully");
										}
									}
									else
									{
										Log($"  Creating TopAdd at support {p0qZErlbjGV.StartSupportIndex}...");
										mV1UxkAVJMe.W8PsmCTIB9M(hGhUxgniLsZ, p0qZErlbjGV, rebarBarType, num);
										Log("  TopAdd created successfully");
									}
									continue;
								}
								Log("  Creating Stirrups...");
								J7jUxAaJIau.vmFsmRZkF5P(hGhUxgniLsZ, p0qZErlbjGV, jM4UxEaMSmm.Spans);
								Log("  Stirrups created successfully");
								if (EnableHangerStirrups)
								{
									List<SecondaryBeamInfo> secondaryBeams = jM4UxEaMSmm.SecondaryBeams;
									if (secondaryBeams != null && secondaryBeams.Count > 0 && !flag)
									{
										Log("  Creating Hanger Stirrups for secondary beams...");
										J7jUxAaJIau.IWJsmJRCLrT(hGhUxgniLsZ, p0qZErlbjGV, jM4UxEaMSmm.Spans);
										Log("  Hanger Stirrups created successfully");
										flag = true;
									}
								}
								if (EnableDiagonalBars)
								{
									List<SecondaryBeamInfo> secondaryBeams2 = jM4UxEaMSmm.SecondaryBeams;
									if (secondaryBeams2 != null && secondaryBeams2.Count > 0 && !flag2)
									{
										Log("  Creating Diagonal Bars for secondary beams...");
										J7jUxAaJIau.l3ksmDRwLGD(hGhUxgniLsZ, jM4UxEaMSmm.Spans);
										Log("  Diagonal Bars created successfully");
										flag2 = true;
									}
								}
							}
							else
							{
								Log("  No bar type found for " + vrtZEf2tO2V + " - skipping");
							}
						}
						catch (Exception)
						{
						}
					}
					if (CreateStructuralStirrup)
					{
						foreach (BeamStructuralStirrupModel structuralStirrup in jM4UxEaMSmm.StructuralStirrupList)
						{
							bool num84 = structuralStirrup.DefinedPairs != null && structuralStirrup.DefinedPairs.Count > 0;
							bool flag17 = (structuralStirrup.VerticalIndicesList != null && structuralStirrup.VerticalIndicesList.Count > 0) || (structuralStirrup.VerticalClosedRanges != null && structuralStirrup.VerticalClosedRanges.Count > 0);
							bool flag18 = structuralStirrup.HorizontalIndicesList != null && structuralStirrup.HorizontalIndicesList.Count > 0;
							if (num84 | flag17 | flag18)
							{
								J7jUxAaJIau.IdfsmbRpHAa(hGhUxgniLsZ, structuralStirrup, jM4UxEaMSmm.Spans);
							}
						}
					}
					if (OnRUx80jCa4.Count > 0)
					{
						jJgUebEkVtZ(OnRUx80jCa4);
						tNWUlIFxGVq(hGhUxgniLsZ, hGhUxgniLsZ.ActiveView, OnRUx80jCa4);
						if (GroupRebar)
						{
							RebarApiCompat.TYVeVPIBMKa(hGhUxgniLsZ, OnRUx80jCa4, GroupRebarPrefix, item9?.LevelName, item9?.Name, GroupRebarPattern);
						}
						OnRUx80jCa4.Clear();
					}
					transaction2.Commit();
				}
				catch (Exception ex4)
				{
					transaction2.RollBack();
					Log("FATAL ERROR: " + ex4.Message);
					System.Windows.MessageBox.Show("Error khi t?o thp: " + ex4.Message);
				}
				if (transaction2.GetStatus() == TransactionStatus.Committed)
				{
					try
					{
						SaveGroupConfig(item9);
					}
					catch (Exception ex5)
					{
						Log("SaveGroupConfig error (non-fatal): " + ex5.Message);
					}
				}
			}
			else
			{
				Log("No spans in group - skipping");
			}
		}
	}

	public Line MpkUlvfpe31(XYZ xyz_0, XYZ xyz_1, double double_20 = 0.001)
	{
		if (xyz_0 == null || xyz_1 == null)
		{
			return null;
		}
		if (!(xyz_0.DistanceTo(xyz_1) <= double_20))
		{
			try
			{
				return Line.CreateBound(xyz_0, xyz_1);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private void nn2UlBncI0w()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			KBAUx5GjFkv = Path.Combine(path, "HtStructural_Beam_Debug.txt");
			File.WriteAllText(KBAUx5GjFkv, $"=== LOG STARTED AT {DateTime.Now} ===\n");
		}
		catch
		{
		}
	}

	private void Log(string msg)
	{
		if (string.IsNullOrEmpty(KBAUx5GjFkv))
		{
			return;
		}
		try
		{
			File.AppendAllText(KBAUx5GjFkv, $"{DateTime.Now:HH:mm:ss.fff}: {msg}\n");
		}
		catch
		{
		}
	}

	public void h5sUlG7x3IY(List<Curve> list_6, XYZ xyz_0, XYZ xyz_1, double double_20 = 0.001)
	{
		Line line = MpkUlvfpe31(xyz_0, xyz_1, double_20);
		if (line != null)
		{
			list_6.Add(line);
		}
	}

	public List<Curve> Vg7UlhCOYKr(List<Curve> list_6)
	{
		if (list_6 == null || list_6.Count == 0)
		{
			return new List<Curve>();
		}
		if (list_6.Count >= 2)
		{
			List<Curve> list = new List<Curve>();
			Line line = list_6[0] as Line;
			for (int i = 1; i < list_6.Count; i++)
			{
				Line line2 = list_6[i] as Line;
				if (!(line != null) || !(line2 != null))
				{
					if (line != null)
					{
						list.Add(line);
					}
					line = line2;
					continue;
				}
				if (!line.Direction.IsAlmostEqualTo(line2.Direction))
				{
					list.Add(line);
					line = line2;
					continue;
				}
				Line line3 = MpkUlvfpe31(line.GetEndPoint(0), line2.GetEndPoint(1));
				if (!(line3 != null))
				{
					list.Add(line);
					line = line2;
				}
				else
				{
					line = line3;
				}
			}
			if (line != null)
			{
				list.Add(line);
			}
			return list;
		}
		return list_6;
	}

	public double AZGUlwI6k17(BeamSpanModelV2 beamSpanModelV2_0, bool bool_20 = true)
	{
		if (beamSpanModelV2_0.BeamElement == null)
		{
			return 0.0;
		}
		return tyeUlQjguT5(beamSpanModelV2_0.BeamElement, (beamSpanModelV2_0.VirtualSupports != null && beamSpanModelV2_0.VirtualSupports.Count > 0 && beamSpanModelV2_0.VirtualSupports[0].Position != null) ? ((beamSpanModelV2_0.StartPoint + beamSpanModelV2_0.VirtualSupports[0].Position) / 2.0) : ((beamSpanModelV2_0.StartPoint + beamSpanModelV2_0.EndPoint) / 2.0), bool_20);
	}

	public double tyeUlQjguT5(Element element_0, XYZ xyz_0, bool bool_20)
	{
		if (element_0 == null)
		{
			return xyz_0.Z;
		}
		return BeamPointValueCache.qV5ntb4a1ZD(element_0.Id, xyz_0, bool_20, () =>
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Solid { Volume: >0.0 } solid)
					{
						double num = (bool_20 ? (-99999) : 99999);
						bool flag = false;
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace)
							{
								bool flag2 = planarFace.FaceNormal.Z > 0.7;
								bool flag3 = planarFace.FaceNormal.Z < -0.7;
								if ((bool_20 & flag2) || (!bool_20 & flag3))
								{
									try
									{
										IntersectionResult intersectionResult = planarFace.Project(xyz_0);
										if (intersectionResult != null)
										{
											double z = intersectionResult.XYZPoint.Z;
											if (bool_20)
											{
												if (z > num)
												{
													num = z;
													flag = true;
												}
											}
											else if (z < num)
											{
												num = z;
												flag = true;
											}
										}
										else
										{
											double num2 = xyz_0.X - planarFace.Origin.X;
											double num3 = xyz_0.Y - planarFace.Origin.Y;
											double num4 = planarFace.Origin.Z - (planarFace.FaceNormal.X * num2 + planarFace.FaceNormal.Y * num3) / planarFace.FaceNormal.Z;
											if (bool_20)
											{
												if (num4 > num)
												{
													num = num4;
													flag = true;
												}
											}
											else if (num4 < num)
											{
												num = num4;
												flag = true;
											}
										}
									}
									catch
									{
									}
								}
							}
						}
						if (flag && !(Math.Abs(num) >= 10000.0))
						{
							return num;
						}
					}
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			double result = ((boundingBoxXYZ != null) ? (bool_20 ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) : xyz_0.Z);
			return result;
		});
	}

	public void fgYUl6Ijm52(Element element_0, XYZ xyz_0, XYZ xyz_1, out double double_20, out double double_21)
	{
		double_20 = 99999.0;
		double_21 = -99999.0;
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					if (!(face is PlanarFace planarFace))
					{
						continue;
					}
					double num = planarFace.FaceNormal.DotProduct(xyz_1);
					if (!(Math.Abs(num) > 0.8))
					{
						continue;
					}
					double num2 = (planarFace.Origin - xyz_0).DotProduct(xyz_1);
					if (num <= 0.0)
					{
						(planarFace.Origin - xyz_0).DotProduct(xyz_1);
						if (num > 0.5)
						{
							(planarFace.Origin - xyz_0).DotProduct(xyz_1);
						}
					}
					else if (num2 > double_21)
					{
						double_21 = num2;
					}
				}
			}
		}
		double_20 = 0.0;
		double_21 = 0.0;
		element_0?.get_BoundingBox((Autodesk.Revit.DB.View)null);
	}

	public void YahUlr4lai9()
	{
		if (jM4UxEaMSmm?.BeamGroups == null)
		{
			return;
		}
		foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
		{
			if (beamGroup.RebarSets != null)
			{
				foreach (RebarSetModel item in beamGroup.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.Stirrup))
				{
					if (SelectedClosedStirrupHook != null)
					{
						item.SelectedHook = SelectedClosedStirrupHook;
						item.SelectedHookStart = SelectedClosedStirrupHook;
						item.SelectedHookEnd = SelectedClosedStirrupHook;
					}
				}
			}
			if (beamGroup.StructuralStirrupList != null)
			{
				foreach (BeamStructuralStirrupModel structuralStirrup in beamGroup.StructuralStirrupList)
				{
					if (!structuralStirrup.UseClosedStirrup || SelectedClosedStirrupHook == null)
					{
						if (!structuralStirrup.UseClosedStirrup && SelectedOpenStirrupHook != null)
						{
							structuralStirrup.SelectedHook = SelectedOpenStirrupHook;
						}
					}
					else
					{
						structuralStirrup.SelectedHook = SelectedClosedStirrupHook;
					}
					if (SelectedOpenStirrupHook != null)
					{
						structuralStirrup.HSelectedHook = SelectedOpenStirrupHook;
					}
				}
			}
			if (SelectedOpenStirrupHook != null && beamGroup == A1qUmoeWtJt)
			{
				SideBarTieSelectedHook = SelectedOpenStirrupHook;
			}
		}
	}

	public double aNCUlXTvllN(int int_14, bool bool_20)
	{
		RebarSetModel rebarSetModel = jM4UxEaMSmm.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopAdd && r.StartSupportIndex == int_14);
		if (rebarSetModel == null)
		{
			return 0.0;
		}
		if (int_14 == 0)
		{
			if (bool_20)
			{
				return 0.0;
			}
			return rebarSetModel.AnchorRight;
		}
		if (int_14 < jM4UxEaMSmm.Spans.Count)
		{
			if (bool_20)
			{
				return rebarSetModel.AnchorLeft;
			}
			return rebarSetModel.AnchorRight;
		}
		if (!bool_20)
		{
			return 0.0;
		}
		return rebarSetModel.AnchorLeft;
	}

	public Rebar Ye3Ul0tniLG(Document document_1, Element element_0, RebarBarType rebarBarType_0, RebarSetModel rebarSetModel_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_20, double double_21, double double_22, double double_23, RebarHookType rebarHookType_3, int int_14, double double_24, bool bool_20)
	{
		try
		{
			double num = double_20 / 2.0 * double_23;
			double num2 = double_21 / 2.0 * double_23;
			XYZ xYZ = xyz_0 - xyz_2 * num - xyz_3 * num2;
			XYZ xYZ2 = xyz_0 + xyz_2 * num - xyz_3 * num2;
			XYZ xYZ3 = xyz_0 + xyz_2 * num + xyz_3 * num2;
			XYZ xYZ4 = xyz_0 - xyz_2 * num + xyz_3 * num2;
			List<Curve> list = new List<Curve>();
			if (double_22 >= 150.0)
			{
				h5sUlG7x3IY(list, xYZ4, xYZ);
				h5sUlG7x3IY(list, xYZ, xYZ2);
				h5sUlG7x3IY(list, xYZ2, xYZ3);
				h5sUlG7x3IY(list, xYZ3, xYZ4);
			}
			else
			{
				XYZ xyz_4 = xyz_0 + xyz_3 * num2;
				XYZ xyz_5 = xyz_0 - xyz_3 * num2;
				h5sUlG7x3IY(list, xyz_4, xyz_5);
			}
			if (list.Count == 0)
			{
				return null;
			}
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, xyz_1, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				bool flag = double_22 < 150.0;
				if (rebarSetModel_0.SelectedShape != null && !flag)
				{
					try
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor != null)
						{
							shapeDrivenAccessor.SetRebarShapeId(rebarSetModel_0.SelectedShape.Id);
							double value = double_20 * double_23;
							double value2 = double_21 * double_23;
							Parameter parameter = rebar.LookupParameter("A");
							Parameter parameter2 = rebar.LookupParameter("B");
							Parameter parameter3 = rebar.LookupParameter("C");
							Parameter parameter4 = rebar.LookupParameter("D");
							parameter?.Set(value);
							parameter2?.Set(value2);
							parameter3?.Set(value);
							parameter4?.Set(value2);
							document_1.Regenerate();
							BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar).get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ != null)
							{
								XYZ xYZ5 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
								XYZ xYZ6 = xyz_0 - xYZ5;
								if (!xYZ6.IsZeroLength())
								{
									ElementTransformUtils.MoveElement(document_1, rebar.Id, xYZ6);
								}
							}
						}
					}
					catch
					{
					}
				}
				if (rebarHookType_3 != null)
				{
					Parameter parameter5 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						parameter5.Set(rebarHookType_3.Id);
					}
					parameter5 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						parameter5.Set(rebarHookType_3.Id);
					}
				}
				if (int_14 > 1 && double_24 > 0.001)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
					XYZ normal = shapeDrivenAccessor2.Normal;
					bool flag2 = true;
					if (!normal.IsZeroLength())
					{
						flag2 = xyz_1.DotProduct(normal) >= 0.0;
					}
					bool barsOnNormalSide = (bool_20 ? flag2 : (!flag2));
					shapeDrivenAccessor2.SetLayoutAsNumberWithSpacing(int_14, double_24, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
				}
				yvAUlyP0d2L(rebar, element_0, rebarSetModel_0);
				OnRUx80jCa4.Add(rebar);
				return rebar;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public XYZ OisUl2dFdZu(int int_14, double double_20, double double_21, double double_22)
	{
		double num = double_20 / 2.0;
		double num2 = double_21 / 2.0;
		return int_14 switch
		{
			10 => new XYZ(num / 2.0, 0.0 - num2, 0.0), 
			1 => new XYZ(0.0 - num, num2, 0.0), 
			2 => new XYZ(num, num2, 0.0), 
			3 => new XYZ(0.0 - num, 0.0 - num2, 0.0), 
			4 => new XYZ(num, 0.0 - num2, 0.0), 
			5 => new XYZ((0.0 - num) / 2.0, num2, 0.0), 
			6 => new XYZ(0.0, num2, 0.0), 
			7 => new XYZ(num / 2.0, num2, 0.0), 
			8 => new XYZ((0.0 - num) / 2.0, 0.0 - num2, 0.0), 
			9 => new XYZ(0.0, 0.0 - num2, 0.0), 
			_ => new XYZ(0.0, 0.0, 0.0), 
		};
	}

	public XYZ RXGUlfoKffA(double double_20, bool bool_20, int int_14, double double_21, double double_22, double double_23)
	{
		double num = double_22 / 2.0;
		double num2 = LayerSpacing / 304.8;
		double x = (double_20 - 0.5) * double_21;
		double y = ((!bool_20) ? (0.0 - num + (double)(int_14 - 1) * num2) : (num - (double)(int_14 - 1) * num2));
		return new XYZ(x, y, 0.0);
	}

	private void tNWUlIFxGVq(Document document_1, Autodesk.Revit.DB.View view_0, List<Rebar> list_6)
	{
		if (view_0 == null || list_6 == null || list_6.Count == 0 || !view_0.AreGraphicsOverridesAllowed())
		{
			return;
		}
		List<double> list = list_6.Select((Rebar r) =>
		{
			if (r.GetShapeDrivenAccessor() != null)
			{
				ElementId typeId = r.GetTypeId();
				if (typeId != ElementId.InvalidElementId && document_1.GetElement(typeId) is RebarBarType rebarBarType)
				{
					Parameter parameter = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter != null)
					{
						return parameter.AsDouble();
					}
				}
			}
			return 0.0;
		}).Distinct().ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (double d in list)
		{
			if (d <= 0.0)
			{
				continue;
			}
			double num = Math.Round(d * 304.8);
			string gbsZ49e3uuf = $"Rebar_D{num}";
			if (new FilteredElementCollector(document_1).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().FirstOrDefault((ParameterFilterElement x) => x.Name == gbsZ49e3uuf) == null)
			{
				new ElementId(BuiltInCategory.OST_Rebar);
			}
			List<Rebar> list2 = list_6.Where((Rebar rIn) =>
			{
				double num2 = 0.0;
				ElementId typeId = rIn.GetTypeId();
				if (typeId != ElementId.InvalidElementId && document_1.GetElement(typeId) is RebarBarType rebarBarType)
				{
					Parameter parameter = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter != null)
					{
						num2 = parameter.AsDouble();
					}
				}
				return Math.Abs(num2 - d) < 0.001;
			}).ToList();
			if (list2.Count == 0)
			{
				continue;
			}
			Random random = new Random((int)num * 100);
			byte red = (byte)random.Next(50, 255);
			byte green = (byte)random.Next(50, 255);
			byte blue = (byte)random.Next(50, 255);
			Color color = new Color(red, green, blue);
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
			FillPatternElement fillPatternElement = new FilteredElementCollector(document_1).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement x) => x.GetFillPattern().IsSolidFill);
			if (fillPatternElement != null)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetCutForegroundPatternId(fillPatternElement.Id);
				overrideGraphicSettings.SetCutForegroundPatternColor(color);
			}
			foreach (Rebar item in list2)
			{
				view_0.SetElementOverrides(item.Id, overrideGraphicSettings);
			}
		}
	}

	public void yvAUlyP0d2L(Rebar rebar_0, Element element_0, object object_4 = null, string string_25 = null)
	{
		if (rebar_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			string value = "";
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null && parameter.HasValue)
			{
				value = parameter.AsString();
			}
			if (!string.IsNullOrEmpty(value))
			{
				Parameter parameter2 = rebar_0.LookupParameter("Partition");
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(value);
				}
			}
		}
		catch
		{
		}
		try
		{
			string text = "";
			ElementId levelId = element_0.LevelId;
			if (levelId != ElementId.InvalidElementId && hGhUxgniLsZ.GetElement(levelId) is Level level)
			{
				text = level.Name;
			}
			string text2 = DirectionOtherText;
			if (element_0 is FamilyInstance { Location: LocationCurve { Curve: Line { Direction: var direction } } })
			{
				if (Math.Abs(direction.DotProduct(XYZ.BasisX)) <= 0.9)
				{
					if (Math.Abs(direction.DotProduct(XYZ.BasisY)) > 0.9)
					{
						text2 = DirectionYText;
					}
				}
				else
				{
					text2 = DirectionXText;
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				bool flag = false;
				Parameter parameter3 = rebar_0.LookupParameter("HT_REBAR_DIRECTION");
				if (parameter3 != null && !parameter3.IsReadOnly)
				{
					parameter3.Set(text2);
					flag = true;
				}
				if (string.IsNullOrEmpty(SelectedDirectionParameter) || !(SelectedDirectionParameter != "HT_REBAR_DIRECTION"))
				{
					if (!flag && SelectedDirectionParameter == "HT_REBAR_DIRECTION")
					{
						Parameter parameter4 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter4 != null && !parameter4.IsReadOnly)
						{
							string text3 = parameter4.AsString();
							if (!string.IsNullOrEmpty(text3))
							{
								if (!text3.Contains(text2))
								{
									parameter4.Set(text3 + " - " + text2);
								}
							}
							else
							{
								parameter4.Set(text2);
							}
						}
					}
				}
				else
				{
					Parameter parameter5 = null;
					if (SelectedDirectionParameter == "Mark")
					{
						parameter5 = ((Element)rebar_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					}
					else if (SelectedDirectionParameter == "Comments")
					{
						parameter5 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					}
					else
					{
						parameter5 = ((!(SelectedDirectionParameter == "Partition")) ? rebar_0.LookupParameter(SelectedDirectionParameter) : ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM));
					}
					if (parameter5 != null && !parameter5.IsReadOnly)
					{
						string text4 = parameter5.AsString();
						if (parameter5.StorageType == StorageType.String)
						{
							if (SelectedDirectionParameter == "Comments" && !string.IsNullOrEmpty(text4))
							{
								if (!text4.Contains(text2))
								{
									parameter5.Set(text4 + " - " + text2);
								}
							}
							else
							{
								parameter5.Set(text2);
							}
						}
					}
				}
			}
			if (string.IsNullOrEmpty(text) || !(SelectedDirectionParameter != "Comments"))
			{
				if (!string.IsNullOrEmpty(text) && SelectedDirectionParameter == "Comments")
				{
					Parameter parameter6 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
					if (parameter6 != null && !parameter6.IsReadOnly)
					{
						string text5 = parameter6.AsString();
						if (!string.IsNullOrEmpty(text5))
						{
							if (!text5.Contains(text))
							{
								parameter6.Set(text5 + " - " + text);
							}
						}
						else
						{
							parameter6.Set(text);
						}
					}
				}
			}
			else
			{
				Parameter parameter7 = ((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter7 != null && !parameter7.IsReadOnly)
				{
					string text6 = parameter7.AsString();
					if (!string.IsNullOrEmpty(text6))
					{
						if (!text6.Contains(text))
						{
							parameter7.Set(text6 + " - " + text);
						}
					}
					else
					{
						parameter7.Set(text);
					}
				}
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(TagParamName) || (object_4 == null && string.IsNullOrEmpty(string_25)))
		{
			return;
		}
		try
		{
			string value2 = "";
			if (!string.IsNullOrEmpty(string_25))
			{
				value2 = string_25;
			}
			else if (!(object_4 is RebarSetModel rebarSetModel))
			{
				if (object_4 is BeamStructuralStirrupModel)
				{
					value2 = TagStructuralStirrup;
				}
			}
			else if (rebarSetModel.Type != BeamRebarType.TopMain)
			{
				if (rebarSetModel.Type == BeamRebarType.BottomMain)
				{
					value2 = ((!TagBottomMain.EndsWith("L1", StringComparison.OrdinalIgnoreCase)) ? (TagBottomMain + "L" + rebarSetModel.LayerIndex) : (TagBottomMain.Substring(0, TagBottomMain.Length - 2) + "L" + rebarSetModel.LayerIndex));
				}
				else if (rebarSetModel.Type != BeamRebarType.SideBar)
				{
					if (rebarSetModel.Type != BeamRebarType.Stirrup)
					{
						if (rebarSetModel.Type == BeamRebarType.TopAdd)
						{
							if (rebarSetModel.LayerIndex == 1)
							{
								value2 = TagTopAddL1;
							}
							else if (rebarSetModel.LayerIndex == 2)
							{
								value2 = TagTopAddL2;
							}
							else
							{
								value2 = ((rebarSetModel.LayerIndex == 3) ? TagTopAddL3 : ("GiaCuongTrenL" + rebarSetModel.LayerIndex));
							}
						}
						else if (rebarSetModel.Type == BeamRebarType.BottomAdd)
						{
							if (rebarSetModel.LayerIndex == 1)
							{
								value2 = TagBottomAddL1;
							}
							else if (rebarSetModel.LayerIndex == 2)
							{
								value2 = TagBottomAddL2;
							}
							else
							{
								value2 = ((rebarSetModel.LayerIndex == 3) ? TagBottomAddL3 : ("GiaCuongDuoiL" + rebarSetModel.LayerIndex));
							}
						}
					}
					else
					{
						value2 = TagStirrup;
					}
				}
				else
				{
					value2 = TagSideBar;
				}
			}
			else
			{
				value2 = ((!TagTopMain.EndsWith("L1", StringComparison.OrdinalIgnoreCase)) ? (TagTopMain + "L" + rebarSetModel.LayerIndex) : (TagTopMain.Substring(0, TagTopMain.Length - 2) + "L" + rebarSetModel.LayerIndex));
			}
			if (!string.IsNullOrEmpty(value2))
			{
				Parameter parameter8 = rebar_0.LookupParameter(TagParamName);
				if (parameter8 != null && !parameter8.IsReadOnly)
				{
					parameter8.Set(value2);
				}
			}
		}
		catch
		{
		}
	}

	public void gUZUlSdBp55(Rebar rebar_0, Element element_0, bool bool_20, double double_20)
	{
		if (rebar_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			RebarConstraintsManager rebarConstraintsManager = rebar_0.GetRebarConstraintsManager();
			if (rebarConstraintsManager == null)
			{
				return;
			}
			IList<RebarConstrainedHandle> allConstrainedHandles = rebarConstraintsManager.GetAllConstrainedHandles();
			if (allConstrainedHandles == null)
			{
				return;
			}
			foreach (RebarConstrainedHandle item in allConstrainedHandles)
			{
				MethodInfo methodInfo = rebarConstraintsManager.GetType().GetMethod("GetConstraintCandidatesForHandle") ?? rebarConstraintsManager.GetType().GetMethod("GetPotentialConstraintsOnHandle");
				if (methodInfo == null || !(methodInfo.Invoke(rebarConstraintsManager, new object[1] { item }) is IList { Count: not 0 } list))
				{
					continue;
				}
				object obj = null;
				foreach (object item2 in list)
				{
					if (item2 == null)
					{
						continue;
					}
					try
					{
						MethodInfo method = item2.GetType().GetMethod("GetTargetElementId");
						if (method != null)
						{
							ElementId elementId = method.Invoke(item2, null) as ElementId;
							if (elementId != null && elementId == element_0.Id)
							{
								obj = item2;
								break;
							}
						}
					}
					catch
					{
					}
					if (obj != null)
					{
						break;
					}
					try
					{
						MethodInfo method2 = item2.GetType().GetMethod("GetTargetHostFaceAndTransform");
						if (method2 != null)
						{
							object[] array = new object[2];
							method2.Invoke(item2, array);
							Face face = array[0] as Face;
							if (face != null && face.Reference != null && face.Reference.ElementId == element_0.Id)
							{
								obj = item2;
								break;
							}
						}
					}
					catch
					{
					}
				}
				if (obj != null)
				{
					MethodInfo method3 = rebarConstraintsManager.GetType().GetMethod("SetPreferredConstraint", new Type[2]
					{
						item.GetType(),
						obj.GetType()
					});
					if (method3 != null)
					{
						method3.Invoke(rebarConstraintsManager, new object[2] { item, obj });
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void LoadSavedSettings()
	{
		try
		{
			BeamDetailingSettings xh7Z4j4KMgU = BeamDetailingSettingsStorage.xrasxCF7ngf();
			if (xh7Z4j4KMgU != null && !string.IsNullOrEmpty(xh7Z4j4KMgU.ConfigFolderPath) && Directory.Exists(xh7Z4j4KMgU.ConfigFolderPath))
			{
				BeamDetailingSettings beamDetailingSettings = BeamDetailingSettingsStorage.XMwsxlY0Wwb(xh7Z4j4KMgU.ConfigFolderPath);
				if (beamDetailingSettings != null)
				{
					beamDetailingSettings.ConfigFolderPath = xh7Z4j4KMgU.ConfigFolderPath;
					xh7Z4j4KMgU = beamDetailingSettings;
				}
			}
			if (xh7Z4j4KMgU == null)
			{
				return;
			}
			ConcreteCover = xh7Z4j4KMgU.ConcreteCover;
			TopAnchorMultiplier = xh7Z4j4KMgU.TopAnchorMultiplier;
			BottomAnchorMultiplier = xh7Z4j4KMgU.BottomAnchorMultiplier;
			LayerSpacing = xh7Z4j4KMgU.LayerSpacing;
			MinBendLength = xh7Z4j4KMgU.MinBendLength;
			AnchorAtBeamHeight = xh7Z4j4KMgU.AnchorAtBeamHeight;
			ForceBottomBendHook = xh7Z4j4KMgU.ForceBottomBendHook;
			BottomBendLength = ((xh7Z4j4KMgU.BottomBendLength <= 0.0) ? 200.0 : xh7Z4j4KMgU.BottomBendLength);
			TopAddEdgeOffset = xh7Z4j4KMgU.TopAddEdgeOffset;
			SupportReinforcementDivisor = xh7Z4j4KMgU.SupportReinforcementDivisor;
			MidspanReinforcementDivisor = xh7Z4j4KMgU.MidspanReinforcementDivisor;
			StirrupOffset = xh7Z4j4KMgU.StirrupOffset;
			SupportZoneDivisor = xh7Z4j4KMgU.SupportZoneDivisor;
			SupportRounding = xh7Z4j4KMgU.SupportRounding;
			if (!string.IsNullOrEmpty(xh7Z4j4KMgU.ClosedStirrupHook))
			{
				SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == xh7Z4j4KMgU.ClosedStirrupHook);
			}
			if (SelectedClosedStirrupHook == null)
			{
				SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			}
			if (!string.IsNullOrEmpty(xh7Z4j4KMgU.OpenStirrupHook))
			{
				SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == xh7Z4j4KMgU.OpenStirrupHook);
			}
			if (SelectedOpenStirrupHook == null)
			{
				SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			}
			EnableHangerStirrups = xh7Z4j4KMgU.EnableHangerStirrups;
			HangerStirrupCount = xh7Z4j4KMgU.HangerStirrupCount;
			HangerStirrupSpacing = xh7Z4j4KMgU.HangerStirrupSpacing;
			HangerStirrupOffset = xh7Z4j4KMgU.HangerStirrupOffset;
			EnableDiagonalBars = xh7Z4j4KMgU.EnableDiagonalBars;
			DiagonalBarAngle = xh7Z4j4KMgU.DiagonalBarAngle;
			DiagonalBarBottomMultiplier = xh7Z4j4KMgU.DiagonalBarBottomMultiplier;
			DiagonalBarTopMultiplier = xh7Z4j4KMgU.DiagonalBarTopMultiplier;
			DirectionXText = xh7Z4j4KMgU.DirectionXText;
			DirectionYText = xh7Z4j4KMgU.DirectionYText;
			DirectionOtherText = xh7Z4j4KMgU.DirectionOtherText;
			SelectedDirectionParameter = xh7Z4j4KMgU.SelectedDirectionParameter;
			GroupRebar = xh7Z4j4KMgU.GroupRebar;
			GroupRebarPrefix = (string.IsNullOrEmpty(xh7Z4j4KMgU.GroupRebarPrefix) ? "Rebar" : xh7Z4j4KMgU.GroupRebarPrefix);
			GroupRebarPattern = (string.IsNullOrEmpty(xh7Z4j4KMgU.GroupRebarPattern) ? "{Prefix}_{Level}_{Mark}" : xh7Z4j4KMgU.GroupRebarPattern);
			hFsUmA9pcc5 = xh7Z4j4KMgU.ConfigFolderPath ?? "";
		}
		catch (Exception)
		{
		}
	}

	public void SaveCurrentSettings()
	{
		try
		{
			BeamDetailingSettings beamDetailingSettings = BeamDetailingSettingsStorage.xrasxCF7ngf();
			beamDetailingSettings.ConcreteCover = ConcreteCover;
			beamDetailingSettings.TopAnchorMultiplier = TopAnchorMultiplier;
			beamDetailingSettings.BottomAnchorMultiplier = BottomAnchorMultiplier;
			beamDetailingSettings.LayerSpacing = LayerSpacing;
			beamDetailingSettings.MinBendLength = MinBendLength;
			beamDetailingSettings.AnchorAtBeamHeight = AnchorAtBeamHeight;
			beamDetailingSettings.ForceBottomBendHook = ForceBottomBendHook;
			beamDetailingSettings.BottomBendLength = BottomBendLength;
			beamDetailingSettings.TopAddEdgeOffset = TopAddEdgeOffset;
			beamDetailingSettings.SupportReinforcementDivisor = SupportReinforcementDivisor;
			beamDetailingSettings.MidspanReinforcementDivisor = MidspanReinforcementDivisor;
			beamDetailingSettings.StirrupOffset = StirrupOffset;
			beamDetailingSettings.SupportZoneDivisor = SupportZoneDivisor;
			beamDetailingSettings.SupportRounding = SupportRounding;
			RebarHookType selectedClosedStirrupHook = SelectedClosedStirrupHook;
			object obj;
			if (selectedClosedStirrupHook != null)
			{
				obj = selectedClosedStirrupHook.Name;
				if (obj != null)
				{
					goto IL_00ca;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_00ca;
			IL_00ea:
			object obj2;
			beamDetailingSettings.OpenStirrupHook = (string)obj2;
			beamDetailingSettings.EnableHangerStirrups = EnableHangerStirrups;
			beamDetailingSettings.HangerStirrupCount = HangerStirrupCount;
			beamDetailingSettings.HangerStirrupSpacing = HangerStirrupSpacing;
			beamDetailingSettings.HangerStirrupOffset = HangerStirrupOffset;
			beamDetailingSettings.EnableDiagonalBars = EnableDiagonalBars;
			beamDetailingSettings.DiagonalBarAngle = DiagonalBarAngle;
			beamDetailingSettings.DiagonalBarBottomMultiplier = DiagonalBarBottomMultiplier;
			beamDetailingSettings.DiagonalBarTopMultiplier = DiagonalBarTopMultiplier;
			beamDetailingSettings.DirectionXText = DirectionXText;
			beamDetailingSettings.DirectionYText = DirectionYText;
			beamDetailingSettings.DirectionOtherText = DirectionOtherText;
			beamDetailingSettings.SelectedDirectionParameter = SelectedDirectionParameter;
			beamDetailingSettings.GroupRebar = GroupRebar;
			beamDetailingSettings.GroupRebarPrefix = GroupRebarPrefix;
			beamDetailingSettings.GroupRebarPattern = GroupRebarPattern;
			beamDetailingSettings.ConfigFolderPath = ConfigFolderPath;
			BeamDetailingSettingsStorage.U7DsxLKKFxN(beamDetailingSettings);
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				BeamDetailingSettingsStorage.JGnsxeyEeJ8(beamDetailingSettings, ConfigFolderPath);
			}
			YahUlr4lai9();
			return;
			IL_00ca:
			beamDetailingSettings.ClosedStirrupHook = (string)obj;
			RebarHookType selectedOpenStirrupHook = SelectedOpenStirrupHook;
			if (selectedOpenStirrupHook != null)
			{
				obj2 = selectedOpenStirrupHook.Name;
				if (obj2 != null)
				{
					goto IL_00ea;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_00ea;
		}
		catch (Exception)
		{
		}
	}

	public void PdCUlWgKvuV()
	{
		BeamDetailingSettings beamDetailingSettings = BeamDetailingSettingsStorage.I4Osxi9mjhB();
		ConcreteCover = beamDetailingSettings.ConcreteCover;
		TopAnchorMultiplier = beamDetailingSettings.TopAnchorMultiplier;
		BottomAnchorMultiplier = beamDetailingSettings.BottomAnchorMultiplier;
		LayerSpacing = beamDetailingSettings.LayerSpacing;
		MinBendLength = beamDetailingSettings.MinBendLength;
		AnchorAtBeamHeight = beamDetailingSettings.AnchorAtBeamHeight;
		ForceBottomBendHook = beamDetailingSettings.ForceBottomBendHook;
		BottomBendLength = ((beamDetailingSettings.BottomBendLength <= 0.0) ? 200.0 : beamDetailingSettings.BottomBendLength);
		TopAddEdgeOffset = beamDetailingSettings.TopAddEdgeOffset;
		SupportReinforcementDivisor = beamDetailingSettings.SupportReinforcementDivisor;
		MidspanReinforcementDivisor = beamDetailingSettings.MidspanReinforcementDivisor;
		StirrupOffset = beamDetailingSettings.StirrupOffset;
		SupportZoneDivisor = beamDetailingSettings.SupportZoneDivisor;
		SupportRounding = beamDetailingSettings.SupportRounding;
		SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		EnableHangerStirrups = beamDetailingSettings.EnableHangerStirrups;
		HangerStirrupCount = beamDetailingSettings.HangerStirrupCount;
		HangerStirrupSpacing = beamDetailingSettings.HangerStirrupSpacing;
		HangerStirrupOffset = beamDetailingSettings.HangerStirrupOffset;
		EnableDiagonalBars = beamDetailingSettings.EnableDiagonalBars;
		DiagonalBarAngle = beamDetailingSettings.DiagonalBarAngle;
		DiagonalBarBottomMultiplier = beamDetailingSettings.DiagonalBarBottomMultiplier;
		DiagonalBarTopMultiplier = beamDetailingSettings.DiagonalBarTopMultiplier;
		DirectionXText = beamDetailingSettings.DirectionXText;
		DirectionYText = beamDetailingSettings.DirectionYText;
		DirectionOtherText = beamDetailingSettings.DirectionOtherText;
		SelectedDirectionParameter = beamDetailingSettings.SelectedDirectionParameter;
		GroupRebar = beamDetailingSettings.GroupRebar;
		GroupRebarPrefix = beamDetailingSettings.GroupRebarPrefix;
		GroupRebarPattern = beamDetailingSettings.GroupRebarPattern;
	}

	private void A9HUl8lp0WB()
	{
		BeamQuickLayoutViewModelV2 Er4Z43gZEx5 = new BeamQuickLayoutViewModelV2(BarDiameters, StirrupHookTypes, StirrupDistributionTypes);
		BeamDetailingSettings beamDetailingSettings = BeamDetailingSettingsStorage.xrasxCF7ngf();
		string text = beamDetailingSettings.QuickLayoutConfigFolderPath;
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "BeamQuickLayoutConfigs");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			beamDetailingSettings.QuickLayoutConfigFolderPath = text;
			BeamDetailingSettingsStorage.U7DsxLKKFxN(beamDetailingSettings);
		}
		Er4Z43gZEx5.ConfigFolderPath = text;
		string text2 = (string.IsNullOrEmpty(text) ? null : Path.Combine(text, "BeamQuickLayoutSettings.json"));
		if (string.IsNullOrEmpty(text2) || !File.Exists(text2))
		{
			BeamDetailingSettings ylwZ4JGcVbF = BeamDetailingSettingsStorage.xrasxCF7ngf();
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickTopMainDiameter))
			{
				Er4Z43gZEx5.TopMainL1Diameter = ylwZ4JGcVbF.QuickTopMainDiameter;
			}
			Er4Z43gZEx5.TopMainL1Quantity = ylwZ4JGcVbF.QuickTopMainQuantity;
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickBottomMainDiameter))
			{
				Er4Z43gZEx5.BottomMainL1Diameter = ylwZ4JGcVbF.QuickBottomMainDiameter;
			}
			Er4Z43gZEx5.BottomMainL1Quantity = ylwZ4JGcVbF.QuickBottomMainQuantity;
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickTopAddDiameter))
			{
				Er4Z43gZEx5.TopAddL1Diameter = ylwZ4JGcVbF.QuickTopAddDiameter;
			}
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickBottomAddDiameter))
			{
				Er4Z43gZEx5.BottomAddL1Diameter = ylwZ4JGcVbF.QuickBottomAddDiameter;
			}
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickStirrupDiameter))
			{
				Er4Z43gZEx5.StirrupDiameter = ylwZ4JGcVbF.QuickStirrupDiameter;
			}
			if (!string.IsNullOrEmpty(ylwZ4JGcVbF.QuickStirrupHook))
			{
				Er4Z43gZEx5.StirrupHook = StirrupHookTypes.FirstOrDefault((RebarHookType h) => h.Name == ylwZ4JGcVbF.QuickStirrupHook);
			}
			Er4Z43gZEx5.StirrupDistribution = (StirrupDistributionType)ylwZ4JGcVbF.QuickStirrupDistribution;
			Er4Z43gZEx5.StirrupSpacingSupport = ylwZ4JGcVbF.QuickStirrupSpacingSupport;
			Er4Z43gZEx5.StirrupSpacingCenter = ylwZ4JGcVbF.QuickStirrupSpacingCenter;
			Er4Z43gZEx5.IsSmartStirrup = ylwZ4JGcVbF.QuickStirrupSmartMethod;
			Er4Z43gZEx5.SmartStirrupLimit = ylwZ4JGcVbF.QuickStirrupSmartLimit;
			Er4Z43gZEx5.SmartStirrupSpacing = ylwZ4JGcVbF.QuickStirrupSmartSpacing;
			Er4Z43gZEx5.IsLimitAddRebar = ylwZ4JGcVbF.QuickAddRebarLimitMethod;
			Er4Z43gZEx5.AddRebarLimit = ylwZ4JGcVbF.QuickAddRebarLimit;
			Er4Z43gZEx5.TopAddL1Quantity = ylwZ4JGcVbF.QuickTopAddQuantity;
			Er4Z43gZEx5.BottomAddL1Quantity = ylwZ4JGcVbF.QuickBottomAddQuantity;
			Er4Z43gZEx5.ApplyTopMain = ylwZ4JGcVbF.QuickApplyTopMain;
			Er4Z43gZEx5.ApplyBottomMain = ylwZ4JGcVbF.QuickApplyBottomMain;
			Er4Z43gZEx5.ApplyTopAdd = ylwZ4JGcVbF.QuickApplyTopAdd;
			Er4Z43gZEx5.IsTopAddL1 = ylwZ4JGcVbF.QuickIsTopAddL1;
			Er4Z43gZEx5.TopAddL1Diameter = ylwZ4JGcVbF.QuickTopAddL1Diameter;
			Er4Z43gZEx5.TopAddL1Quantity = ylwZ4JGcVbF.QuickTopAddL1Quantity;
			Er4Z43gZEx5.IsTopAddL2 = ylwZ4JGcVbF.QuickIsTopAddL2;
			Er4Z43gZEx5.TopAddL2Diameter = ylwZ4JGcVbF.QuickTopAddL2Diameter;
			Er4Z43gZEx5.TopAddL2Quantity = ylwZ4JGcVbF.QuickTopAddL2Quantity;
			Er4Z43gZEx5.ApplyBottomAdd = ylwZ4JGcVbF.QuickApplyBottomAdd;
			Er4Z43gZEx5.IsBottomAddL1 = ylwZ4JGcVbF.QuickIsBottomAddL1;
			Er4Z43gZEx5.BottomAddL1Diameter = ylwZ4JGcVbF.QuickBottomAddL1Diameter;
			Er4Z43gZEx5.BottomAddL1Quantity = ylwZ4JGcVbF.QuickBottomAddL1Quantity;
			Er4Z43gZEx5.IsBottomAddL2 = ylwZ4JGcVbF.QuickIsBottomAddL2;
			Er4Z43gZEx5.BottomAddL2Diameter = ylwZ4JGcVbF.QuickBottomAddL2Diameter;
			Er4Z43gZEx5.BottomAddL2Quantity = ylwZ4JGcVbF.QuickBottomAddL2Quantity;
			Er4Z43gZEx5.ApplyStirrup = ylwZ4JGcVbF.QuickApplyStirrup;
		}
		Er4Z43gZEx5.ConcreteCover = ConcreteCover;
		Er4Z43gZEx5.AnchorAtBeamHeight = AnchorAtBeamHeight;
		Er4Z43gZEx5.TopAnchorMultiplier = TopAnchorMultiplier;
		Er4Z43gZEx5.BottomAnchorMultiplier = BottomAnchorMultiplier;
		Er4Z43gZEx5.SupportReinforcementDivisor = SupportReinforcementDivisor;
		Er4Z43gZEx5.MidspanReinforcementDivisor = MidspanReinforcementDivisor;
		BeamQuickLayoutWindow beamQuickLayoutWindow2 = new BeamQuickLayoutWindow
		{
			DataContext = Er4Z43gZEx5
		};
		foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
		{
			string filterCategory = "MSM";
			int count = beamGroup.Spans.Count;
			double totalLength = beamGroup.Spans.Sum((BeamSpanModelV2 s) => s.Length);
			List<bool> list = new List<bool>();
			if (beamGroup.Spans.Count > 0)
			{
				list.Add(beamGroup.Spans[0].LeftSupportHeight > 0.0);
				for (int num = 0; num < beamGroup.Spans.Count; num++)
				{
					list.Add(beamGroup.Spans[num].RightSupportHeight > 0.0);
				}
			}
			bool flag = list.All((bool b) => b);
			if (count != 1)
			{
				filterCategory = ((!flag) ? "MSM" : "MSB");
			}
			else if (list.Count >= 2)
			{
				if (list[0] || list[1])
				{
					if (list[0] && list[1])
					{
						filterCategory = "1S2B";
					}
				}
				else
				{
					filterCategory = "1S2C";
				}
			}
			string levelName = beamGroup.LevelName;
			Er4Z43gZEx5.BeamGroups.Add(new BeamQuickLayoutGroupItemV2
			{
				Name = beamGroup.Name,
				Index = beamGroup.Index,
				IsSelected = (beamGroup == A1qUmoeWtJt),
				LevelName = levelName,
				TotalLength = totalLength,
				Width = beamGroup.BeamWidth,
				SpanCount = count,
				FilterCategory = filterCategory,
				HasRebarConfig = (LvFUexITFLE(beamGroup) || (beamGroup.RebarSets != null && beamGroup.RebarSets.Count > 0))
			});
		}
		Er4Z43gZEx5.OnSelectionChanged = () =>
		{
			try
			{
				List<int> list2 = (from grp in Er4Z43gZEx5.BeamGroups
					where grp.IsSelected
					select grp.Index).ToList();
				List<ElementId> list3 = new List<ElementId>();
				foreach (int feFZ4BCqI84 in list2)
				{
					BeamGroupModelV2 beamGroupModelV2 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 grp) => grp.Index == feFZ4BCqI84);
					if (beamGroupModelV2 != null && beamGroupModelV2.BeamElementIds != null)
					{
						list3.AddRange(beamGroupModelV2.BeamElementIds);
					}
				}
				object activeSelectedItem = Er4Z43gZEx5.ActiveSelectedItem;
				BeamQuickLayoutGroupItemV2 GNKZ4b7hDwC = activeSelectedItem as BeamQuickLayoutGroupItemV2;
				if (GNKZ4b7hDwC == null)
				{
					if (Er4Z43gZEx5.ActiveSelectedItem is BeamQuickLayoutLevelItemV2 beamQuickLayoutLevelItemV2)
					{
						foreach (BeamQuickLayoutGroupItemV2 R6QZ4hPbyFG in beamQuickLayoutLevelItemV2.Groups)
						{
							BeamGroupModelV2 beamGroupModelV22 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 grp) => grp.Index == R6QZ4hPbyFG.Index);
							if (beamGroupModelV22 != null && beamGroupModelV22.BeamElementIds != null)
							{
								foreach (ElementId beamElementId in beamGroupModelV22.BeamElementIds)
								{
									if (!list3.Contains(beamElementId))
									{
										list3.Add(beamElementId);
									}
								}
							}
						}
					}
				}
				else
				{
					BeamGroupModelV2 beamGroupModelV23 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 grp) => grp.Index == GNKZ4b7hDwC.Index);
					if (beamGroupModelV23 != null && beamGroupModelV23.BeamElementIds != null)
					{
						foreach (ElementId beamElementId2 in beamGroupModelV23.BeamElementIds)
						{
							if (!list3.Contains(beamElementId2))
							{
								list3.Add(beamElementId2);
							}
						}
					}
				}
				if (list3.Count <= 0)
				{
					yNEUxawihVN.Selection.SetElementIds(new List<ElementId>());
				}
				else
				{
					yNEUxawihVN.Selection.SetElementIds(list3);
				}
			}
			catch (Exception)
			{
			}
		};
		Er4Z43gZEx5.rIfUjDFMvIB();
		Er4Z43gZEx5.OnApply = (BeamQuickLayoutViewModelV2 quickVm) =>
		{
			Handler.CustomAction = () =>
			{
				quickVm.ApplyBottomMain = quickVm.ApplyTopMain;
				BeamDetailingSettings beamDetailingSettings2 = BeamDetailingSettingsStorage.xrasxCF7ngf();
				beamDetailingSettings2.QuickLayoutConfigFolderPath = quickVm.ConfigFolderPath;
				beamDetailingSettings2.QuickTopMainDiameter = quickVm.TopMainDiameter;
				beamDetailingSettings2.QuickTopMainQuantity = quickVm.TopMainQuantity;
				beamDetailingSettings2.QuickBottomMainDiameter = quickVm.BottomMainDiameter;
				beamDetailingSettings2.QuickBottomMainQuantity = quickVm.BottomMainQuantity;
				beamDetailingSettings2.QuickApplyTopMain = quickVm.ApplyTopMain;
				beamDetailingSettings2.QuickApplyBottomMain = quickVm.ApplyBottomMain;
				beamDetailingSettings2.QuickApplyTopAdd = quickVm.ApplyTopAdd;
				beamDetailingSettings2.QuickIsTopAddL1 = quickVm.IsTopAddL1;
				beamDetailingSettings2.QuickTopAddL1Diameter = quickVm.TopAddL1Diameter;
				beamDetailingSettings2.QuickTopAddL1Quantity = quickVm.TopAddL1Quantity;
				beamDetailingSettings2.QuickIsTopAddL2 = quickVm.IsTopAddL2;
				beamDetailingSettings2.QuickTopAddL2Diameter = quickVm.TopAddL2Diameter;
				beamDetailingSettings2.QuickTopAddL2Quantity = quickVm.TopAddL2Quantity;
				beamDetailingSettings2.QuickApplyBottomAdd = quickVm.ApplyBottomAdd;
				beamDetailingSettings2.QuickIsBottomAddL1 = quickVm.IsBottomAddL1;
				beamDetailingSettings2.QuickBottomAddL1Diameter = quickVm.BottomAddL1Diameter;
				beamDetailingSettings2.QuickBottomAddL1Quantity = quickVm.BottomAddL1Quantity;
				beamDetailingSettings2.QuickIsBottomAddL2 = quickVm.IsBottomAddL2;
				beamDetailingSettings2.QuickBottomAddL2Diameter = quickVm.BottomAddL2Diameter;
				beamDetailingSettings2.QuickBottomAddL2Quantity = quickVm.BottomAddL2Quantity;
				beamDetailingSettings2.QuickApplyStirrup = quickVm.ApplyStirrup;
				beamDetailingSettings2.QuickStirrupDiameter = quickVm.StirrupDiameter;
				beamDetailingSettings2.QuickStirrupHook = quickVm.StirrupHook?.Name;
				beamDetailingSettings2.QuickStirrupDistribution = (int)quickVm.StirrupDistribution;
				beamDetailingSettings2.QuickStirrupSpacingSupport = quickVm.StirrupSpacingSupport;
				beamDetailingSettings2.QuickStirrupSmartMethod = quickVm.IsSmartStirrup;
				beamDetailingSettings2.QuickStirrupSmartLimit = quickVm.SmartStirrupLimit;
				beamDetailingSettings2.QuickStirrupSmartSpacing = quickVm.SmartStirrupSpacing;
				beamDetailingSettings2.QuickAddRebarLimitMethod = quickVm.IsLimitAddRebar;
				beamDetailingSettings2.QuickAddRebarLimit = quickVm.AddRebarLimit;
				BeamDetailingSettingsStorage.U7DsxLKKFxN(beamDetailingSettings2);
				List<BeamGroupModelV2> list2 = (from x in quickVm.BeamGroups
					where x.IsSelected
					select jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 g) => g.Index == x.Index) into g
					where g != null
					select g).ToList();
				if (list2.Count != 0)
				{
					ConcreteCover = quickVm.ConcreteCover;
					AnchorAtBeamHeight = quickVm.AnchorAtBeamHeight;
					TopAnchorMultiplier = quickVm.TopAnchorMultiplier;
					BottomAnchorMultiplier = quickVm.BottomAnchorMultiplier;
					SupportReinforcementDivisor = quickVm.SupportReinforcementDivisor;
					MidspanReinforcementDivisor = quickVm.MidspanReinforcementDivisor;
					foreach (BeamGroupModelV2 oj8Z40asWFb in list2)
					{
						ApplyQuickLayoutToGroup(oj8Z40asWFb, quickVm);
						RecalculateAnchorsForGroup(oj8Z40asWFb);
						SaveGroupConfig(oj8Z40asWFb);
						BeamQuickLayoutGroupItemV2 beamQuickLayoutGroupItemV2 = quickVm.BeamGroups.FirstOrDefault((BeamQuickLayoutGroupItemV2 x) => x.Index == oj8Z40asWFb.Index);
						if (beamQuickLayoutGroupItemV2 != null)
						{
							beamQuickLayoutGroupItemV2.HasRebarConfig = true;
						}
					}
					quickVm.rIfUjDFMvIB();
					if (list2.Contains(A1qUmoeWtJt))
					{
						ConcreteCover = quickVm.ConcreteCover;
						AnchorAtBeamHeight = quickVm.AnchorAtBeamHeight;
						TopAnchorMultiplier = quickVm.TopAnchorMultiplier;
						BottomAnchorMultiplier = quickVm.BottomAnchorMultiplier;
						SupportReinforcementDivisor = quickVm.SupportReinforcementDivisor;
						MidspanReinforcementDivisor = quickVm.MidspanReinforcementDivisor;
						if (!string.IsNullOrEmpty(quickVm.TopMainDiameter) && int.TryParse(quickVm.TopMainDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result))
						{
							TopMainDiameter = result;
						}
						TopMainQuantity = quickVm.TopMainQuantity;
						if (!string.IsNullOrEmpty(quickVm.BottomMainDiameter) && int.TryParse(quickVm.BottomMainDiameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result2))
						{
							BottomMainDiameter = result2;
						}
						BottomMainQuantity = quickVm.BottomMainQuantity;
						lJ8UeoWWnqg();
						RefreshRebarList();
						if (RebarList.Count > 0)
						{
							CurrentRebarSet = RebarList[0];
						}
						UpdateCanvas();
					}
					PopulateBeamListItems();
				}
			};
			ExEvent.Raise();
		};
		new WindowInteropHelper(beamQuickLayoutWindow2).Owner = Process.GetCurrentProcess().MainWindowHandle;
		beamQuickLayoutWindow2.Show();
	}

	private void ExecuteSplitCollinearGroup(object parameter)
	{
		BeamSpanTreeItemV2 fJpZ4S3Su6L = parameter as BeamSpanTreeItemV2;
		if (fJpZ4S3Su6L == null)
		{
			return;
		}
		Handler.CustomAction = () =>
		{
			try
			{
				BeamGroupModelV2 beamGroupModelV2 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 g) => g.Index == fJpZ4S3Su6L.GroupIndex);
				if (beamGroupModelV2 != null)
				{
					int spanIndex = fJpZ4S3Su6L.SpanIndex;
					if (spanIndex <= 0 || spanIndex >= beamGroupModelV2.Spans.Count)
					{
						Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khong the tach tai nhip dau tien hoac chi so nhip khong hop le.");
					}
					else
					{
						List<ElementId> beamElementIds = beamGroupModelV2.BeamElementIds;
						if (beamElementIds != null && beamElementIds.Count != 0)
						{
							(from id in beamElementIds
								select hGhUxgniLsZ.GetElement(id) as FamilyInstance into b
								where b != null
								select b).ToList();
							List<BeamSpanModelV2> source = beamGroupModelV2.Spans.Take(spanIndex).ToList();
							List<BeamSpanModelV2> source2 = beamGroupModelV2.Spans.Skip(spanIndex).ToList();
							List<FamilyInstance> list = (from e in source.SelectMany((BeamSpanModelV2 s) => new Element[1] { s.BeamElement }.Concat(s.AdditionalBeamElements))
								where e != null
								select e).Distinct().Cast<FamilyInstance>().ToList();
							List<FamilyInstance> list2 = (from e in source2.SelectMany((BeamSpanModelV2 s) => new Element[1] { s.BeamElement }.Concat(s.AdditionalBeamElements))
								where e != null
								select e).Distinct().Cast<FamilyInstance>().ToList();
							if (list.Count == 0 || list2.Count == 0)
							{
								Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Khong the phan tach cac doan dam vat ly tuong ung.");
							}
							else
							{
								BeamDetailingV2Command beamDetailingV2Command = new BeamDetailingV2Command();
								beamDetailingV2Command.GMmUve8gNw6(hGhUxgniLsZ, list, false, out var list_, out var _);
								BeamDetailingModelV2 beamDetailingModelV22 = beamDetailingV2Command.DDSUvxLaby0(hGhUxgniLsZ, list, list_);
								beamDetailingV2Command.GMmUve8gNw6(hGhUxgniLsZ, list2, false, out var list_3, out var _);
								BeamDetailingModelV2 beamDetailingModelV23 = beamDetailingV2Command.DDSUvxLaby0(hGhUxgniLsZ, list2, list_3);
								if (beamDetailingModelV22 != null && beamDetailingModelV23 != null)
								{
									int num = jM4UxEaMSmm.BeamGroups.IndexOf(beamGroupModelV2);
									if (num >= 0)
									{
										int count = jM4UxEaMSmm.BeamGroups.Count;
										BeamGroupModelV2 P2RZ41kXWqY = new BeamGroupModelV2
										{
											Index = count,
											Name = beamGroupModelV2.Name + "a",
											Direction = beamGroupModelV2.Direction,
											BeamWidth = beamDetailingModelV22.BeamWidth,
											BeamHeight = beamDetailingModelV22.BeamHeight,
											Cover = beamDetailingModelV22.Cover,
											LevelName = beamGroupModelV2.LevelName,
											Spans = beamDetailingModelV22.Spans,
											SupportLabels = beamDetailingModelV22.SupportLabels,
											RebarSets = beamDetailingModelV22.RebarSets,
											StructuralStirrupList = beamDetailingModelV22.StructuralStirrupList,
											SecondaryBeams = beamDetailingModelV22.SecondaryBeams,
											HostElement = list.First(),
											BeamElementIds = list.Select((FamilyInstance b) => b.Id).ToList()
										};
										P2RZ41kXWqY.hPAnob1k5ne();
										int index = jM4UxEaMSmm.BeamGroups.Count + 1;
										BeamGroupModelV2 beamGroupModelV22 = new BeamGroupModelV2
										{
											Index = index,
											Name = beamGroupModelV2.Name + "b",
											Direction = beamGroupModelV2.Direction,
											BeamWidth = beamDetailingModelV23.BeamWidth,
											BeamHeight = beamDetailingModelV23.BeamHeight,
											Cover = beamDetailingModelV23.Cover,
											LevelName = beamGroupModelV2.LevelName,
											Spans = beamDetailingModelV23.Spans,
											SupportLabels = beamDetailingModelV23.SupportLabels,
											RebarSets = beamDetailingModelV23.RebarSets,
											StructuralStirrupList = beamDetailingModelV23.StructuralStirrupList,
											SecondaryBeams = beamDetailingModelV23.SecondaryBeams,
											HostElement = list2.First(),
											BeamElementIds = list2.Select((FamilyInstance b) => b.Id).ToList()
										};
										beamGroupModelV22.hPAnob1k5ne();
										jM4UxEaMSmm.BeamGroups.RemoveAt(num);
										jM4UxEaMSmm.BeamGroups.Insert(num, P2RZ41kXWqY);
										jM4UxEaMSmm.BeamGroups.Insert(num + 1, beamGroupModelV22);
										for (int num2 = 0; num2 < jM4UxEaMSmm.BeamGroups.Count; num2++)
										{
											jM4UxEaMSmm.BeamGroups[num2].Index = num2;
										}
										((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
										{
											PopulateBeamListItems();
											BeamGroupTreeItemV2 beamGroupTreeItemV2 = BeamListItems.FirstOrDefault((BeamGroupTreeItemV2 item) => item.GroupIndex == P2RZ41kXWqY.Index);
											if (beamGroupTreeItemV2 != null)
											{
												SelectedBeamListItem = beamGroupTreeItemV2;
											}
										}));
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Error", "Loi khi tach nhom dam: " + ex.Message);
			}
		};
		ExEvent.Raise();
	}

	private string JW8Ul5r0cVv(BeamGroupModelV2 beamGroupModelV2_1)
	{
		if (beamGroupModelV2_1 == null)
		{
			return "MSM";
		}
		string result = "MSM";
		int count = beamGroupModelV2_1.Spans.Count;
		List<bool> list = new List<bool>();
		if (beamGroupModelV2_1.Spans.Count > 0)
		{
			list.Add(beamGroupModelV2_1.Spans[0].LeftSupportHeight > 0.0);
			for (int i = 0; i < beamGroupModelV2_1.Spans.Count; i++)
			{
				list.Add(beamGroupModelV2_1.Spans[i].RightSupportHeight > 0.0);
			}
		}
		bool flag = list.All((bool b) => b);
		if (count != 1)
		{
			result = ((!flag) ? "MSM" : "MSB");
		}
		else if (list.Count >= 2)
		{
			if (!list[0] && !list[1])
			{
				result = "1S2C";
			}
			else
			{
				result = ((list[0] && list[1]) ? "1S2B" : "MSM");
			}
		}
		return result;
	}

	private void ApplyQuickLayoutToGroup(BeamGroupModelV2 group, BeamQuickLayoutViewModelV2 vm)
	{
		if (group == null || vm == null)
		{
			return;
		}
		if (group.RebarSets.Count == 0)
		{
			InitializeDefaultRebarForGroup(group);
		}
		foreach (RebarSetModel rebarSet in group.RebarSets)
		{
			if ((rebarSet.Type == BeamRebarType.TopMain && vm.ApplyTopMain) || (rebarSet.Type == BeamRebarType.BottomMain && vm.ApplyBottomMain))
			{
				continue;
			}
			if (rebarSet.Type != BeamRebarType.TopAdd || !vm.ApplyTopAdd)
			{
				if (rebarSet.Type != BeamRebarType.BottomAdd || !vm.ApplyBottomAdd)
				{
					if (rebarSet.Type != BeamRebarType.Stirrup || !vm.ApplyStirrup)
					{
						continue;
					}
					rebarSet.Diameter = vm.StirrupDiameter;
					if (vm.StirrupHook != null)
					{
						rebarSet.SelectedHook = vm.StirrupHook;
					}
					if (rebarSet.SelectedShape == null)
					{
						rebarSet.SelectedShape = AllRebarShapes.FirstOrDefault((RebarShape x) => x.Name.Contains("M_T1")) ?? AllRebarShapes.FirstOrDefault();
					}
					double num = 0.0;
					if (rebarSet.StartSupportIndex >= 0 && rebarSet.StartSupportIndex < group.Spans.Count)
					{
						num = group.Spans[rebarSet.StartSupportIndex].Length;
					}
					if (!vm.IsSmartStirrup || num <= 0.0 || !(num < vm.SmartStirrupLimit))
					{
						rebarSet.StirrupDist = vm.StirrupDistribution;
						rebarSet.SpacingSupport = vm.StirrupSpacingSupport;
						rebarSet.SpacingCenter = vm.StirrupSpacingCenter;
					}
					else
					{
						rebarSet.StirrupDist = StirrupDistributionType.Uniform;
						rebarSet.SpacingSupport = vm.SmartStirrupSpacing;
						rebarSet.SpacingCenter = vm.SmartStirrupSpacing;
					}
				}
				else if (rebarSet.LayerIndex == 1 && vm.IsBottomAddL1)
				{
					rebarSet.Diameter = vm.BottomAddL1Diameter;
					rebarSet.Quantity = vm.BottomAddL1Quantity;
				}
				else if (rebarSet.LayerIndex >= 2 && vm.IsBottomAddL2)
				{
					rebarSet.Diameter = vm.BottomAddL2Diameter;
					rebarSet.Quantity = vm.BottomAddL2Quantity;
				}
			}
			else if (rebarSet.LayerIndex != 1 || !vm.IsTopAddL1)
			{
				if (rebarSet.LayerIndex >= 2 && vm.IsTopAddL2)
				{
					rebarSet.Diameter = vm.TopAddL2Diameter;
					rebarSet.Quantity = vm.TopAddL2Quantity;
				}
			}
			else
			{
				rebarSet.Diameter = vm.TopAddL1Diameter;
				rebarSet.Quantity = vm.TopAddL1Quantity;
			}
		}
		if (vm.ApplyStirrup)
		{
			group.StructuralStirrupList.Clear();
			if (!string.IsNullOrWhiteSpace(vm.VerticalStirrupIndices))
			{
				try
				{
					List<int> list = (from x in vm.VerticalStirrupIndices.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
						select int.Parse(x.Trim())).ToList();
					if (list.Count > 0)
					{
						for (int num2 = 0; num2 < group.Spans.Count; num2++)
						{
							double length = group.Spans[num2].Length;
							StirrupDistributionType distributionType = vm.StirrupDistribution;
							double spacingSupport = vm.StirrupSpacingSupport;
							double spacingCenter = vm.StirrupSpacingCenter;
							if (vm.IsSmartStirrup && length > 0.0 && length < vm.SmartStirrupLimit)
							{
								distributionType = StirrupDistributionType.Uniform;
								spacingSupport = vm.SmartStirrupSpacing;
								spacingCenter = vm.SmartStirrupSpacing;
							}
							group.StructuralStirrupList.Add(new BeamStructuralStirrupModel
							{
								SpanIndex = num2,
								SpanName = "Nhịp " + (num2 + 1),
								Diameter = (vm.StirrupDiameter ?? "D8"),
								DistributionType = distributionType,
								SpacingSupport = spacingSupport,
								SpacingCenter = spacingCenter,
								VerticalIndicesList = list,
								SelectedHook = vm.StructuralStirrupHook
							});
						}
					}
				}
				catch
				{
				}
			}
		}
		if (vm.ApplyTopMain)
		{
			GwcUlu6aD8P(group, vm, true);
		}
		if (vm.ApplyBottomMain)
		{
			GwcUlu6aD8P(group, vm, false);
		}
		if (vm.ApplyTopAdd)
		{
			int[] array = new int[2] { 1, 2 };
			foreach (int r8wZ4gCrtyl in array)
			{
				bool flag;
				if (((flag = r8wZ4gCrtyl == 1) && (!vm.IsTopAddL1 || vm.TopAddL1Quantity <= 0)) || (!flag && (!vm.IsTopAddL2 || vm.TopAddL2Quantity <= 0)) || group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.TopAdd && r.LayerIndex == r8wZ4gCrtyl))
				{
					continue;
				}
				string text = (flag ? vm.TopAddL1Diameter : vm.TopAddL2Diameter);
				int quantity = (flag ? vm.TopAddL1Quantity : vm.TopAddL2Quantity);
				double num4 = ((SupportReinforcementDivisor <= 0.0) ? 4.0 : SupportReinforcementDivisor);
				int num5 = group.Spans.Count + 1;
				for (int num6 = 0; num6 < num5; num6++)
				{
					if (num6 < group.SupportLabels.Count && group.SupportLabels[num6] == "Gối ảo")
					{
						continue;
					}
					bool flag2 = false;
					bool flag3 = false;
					double num7 = kqjUlNML2wy(group, num6);
					double num8 = kJEUlT4bCFB(group, num6);
					if (num6 != 0)
					{
						if (num6 != num5 - 1)
						{
							flag3 = !vm.IsLimitAddRebar || num7 > vm.AddRebarLimit || num8 > vm.AddRebarLimit;
						}
						else
						{
							flag2 = group.Spans.Last().RightSupportWidth <= ConcreteCover + 5.0;
							flag3 = !vm.IsLimitAddRebar || num7 > vm.AddRebarLimit;
						}
					}
					else
					{
						flag2 = group.Spans[0].LeftSupportWidth <= ConcreteCover + 5.0;
						flag3 = !vm.IsLimitAddRebar || num8 > vm.AddRebarLimit;
					}
					if (flag2 || !flag3)
					{
						continue;
					}
					double num9 = 0.0;
					double num10 = 0.0;
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TopAdd_Debug.log");
					using (StreamWriter streamWriter = new StreamWriter(path, append: true))
					{
						streamWriter.WriteLine($"--- ApplyQuickLayoutToGroup: supIdx={num6}, numSupports={num5}, supportDivisor={num4} ---");
					}
					if (num6 == 0)
					{
						BeamSpanModelV2 beamSpanModelV22 = group.Spans[0];
						double num11 = Math.Max(0.0, num8 - beamSpanModelV22.LeftSupportWidth / 2.0 - beamSpanModelV22.RightSupportWidth / 2.0);
						num10 = Math.Round(num11 / num4 / 50.0) * 50.0;
						using StreamWriter streamWriter2 = new StreamWriter(path, append: true);
						streamWriter2.WriteLine($"  Start support: rightSpanLen={num8:F0} (clear={num11:F0}), LeftSupW={beamSpanModelV22.LeftSupportWidth:F0}, RightSupW={beamSpanModelV22.RightSupportWidth:F0}");
						streamWriter2.WriteLine($"    L/n = {num8:F0}/{num4} = {num8 / num4:F0}, Round50 = {num10:F0}");
					}
					else if (num6 == num5 - 1)
					{
						BeamSpanModelV2 beamSpanModelV23 = group.Spans[num6 - 1];
						num9 = Math.Round(Math.Max(0.0, num7 - beamSpanModelV23.LeftSupportWidth / 2.0 - beamSpanModelV23.RightSupportWidth / 2.0) / num4 / 50.0) * 50.0;
						using StreamWriter streamWriter3 = new StreamWriter(path, append: true);
						streamWriter3.WriteLine($"  End support: leftSpanLen={num7:F0}, anchorLeft={num9:F0}");
					}
					else
					{
						BeamSpanModelV2 beamSpanModelV24 = group.Spans[num6 - 1];
						BeamSpanModelV2 beamSpanModelV25 = group.Spans[num6];
						double num12 = Math.Max(0.0, num7 - beamSpanModelV24.LeftSupportWidth / 2.0 - beamSpanModelV24.RightSupportWidth / 2.0);
						double num13 = Math.Max(0.0, num8 - beamSpanModelV25.LeftSupportWidth / 2.0 - beamSpanModelV25.RightSupportWidth / 2.0);
						num9 = Math.Round(num12 / num4 / 50.0) * 50.0;
						num10 = Math.Round(num13 / num4 / 50.0) * 50.0;
						using StreamWriter streamWriter4 = new StreamWriter(path, append: true);
						streamWriter4.WriteLine($"  Middle support: leftSpanLen={num7:F0} (SupW: L={beamSpanModelV24.LeftSupportWidth:F0}, R={beamSpanModelV24.RightSupportWidth:F0})");
						streamWriter4.WriteLine($"            rightSpanLen={num8:F0} (SupW: L={beamSpanModelV25.LeftSupportWidth:F0}, R={beamSpanModelV25.RightSupportWidth:F0})");
						streamWriter4.WriteLine($"    anchorLeft={num9:F0}, anchorRight={num10:F0}");
					}
					group.RebarSets.Add(new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						Diameter = (text ?? "D20"),
						Quantity = quantity,
						LayerIndex = r8wZ4gCrtyl,
						StartSupportIndex = num6,
						EndSupportIndex = num6,
						AnchorLeft = num9,
						AnchorRight = num10
					});
					using StreamWriter streamWriter5 = new StreamWriter(path, append: true);
					streamWriter5.WriteLine($"  => TopAdd added: AnchorLeft={num9:F0}, AnchorRight={num10:F0}");
				}
			}
		}
		if (vm.ApplyBottomAdd)
		{
			int[] array = new int[2] { 1, 2 };
			foreach (int pyMZ4Kk1cUb in array)
			{
				bool flag4;
				if (((flag4 = pyMZ4Kk1cUb == 1) && (!vm.IsBottomAddL1 || vm.BottomAddL1Quantity <= 0)) || (!flag4 && (!vm.IsBottomAddL2 || vm.BottomAddL2Quantity <= 0)) || group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.BottomAdd && r.LayerIndex == pyMZ4Kk1cUb))
				{
					continue;
				}
				string text2 = (flag4 ? vm.BottomAddL1Diameter : vm.BottomAddL2Diameter);
				int quantity2 = (flag4 ? vm.BottomAddL1Quantity : vm.BottomAddL2Quantity);
				double num14 = ((MidspanReinforcementDivisor <= 0.0) ? 6.0 : MidspanReinforcementDivisor);
				int num15;
				for (num15 = 0; num15 < group.Spans.Count; num15++)
				{
					int num16;
					for (num16 = num15; num16 < group.Spans.Count - 1 && group.SupportLabels.Count > num16 + 1 && group.SupportLabels[num16 + 1] == "Gối ảo"; num16++)
					{
					}
					double num17 = 0.0;
					for (int num18 = num15; num18 <= num16; num18++)
					{
						num17 += group.Spans[num18].Length;
					}
					bool flag5 = !(group.Spans[num15].LeftSupportWidth > ConcreteCover + 5.0) || group.Spans[num16].RightSupportWidth <= ConcreteCover + 5.0;
					if (!((vm.IsLimitAddRebar && num17 <= vm.AddRebarLimit) | flag5))
					{
						double num19 = Math.Max(0.0, num17 - group.Spans[num15].LeftSupportWidth / 2.0 - group.Spans[num16].RightSupportWidth / 2.0);
						double num20 = Math.Round((num19 - 2.0 * (num19 / num14)) / 2.0 / 50.0) * 50.0;
						group.RebarSets.Add(new RebarSetModel
						{
							Type = BeamRebarType.BottomAdd,
							Diameter = (text2 ?? "D20"),
							Quantity = quantity2,
							LayerIndex = pyMZ4Kk1cUb,
							StartSupportIndex = num15,
							EndSupportIndex = num16 + 1,
							AnchorLeft = num20,
							AnchorRight = num20
						});
						num15 = num16;
					}
					else
					{
						num15 = num16;
					}
				}
			}
		}
		if (vm.ApplyStirrup && !group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.Stirrup))
		{
			for (int num21 = 0; num21 < group.Spans.Count; num21++)
			{
				double length2 = group.Spans[num21].Length;
				StirrupDistributionType stirrupDist = vm.StirrupDistribution;
				double spacingSupport2 = vm.StirrupSpacingSupport;
				double spacingCenter2 = vm.StirrupSpacingCenter;
				if (vm.IsSmartStirrup && length2 > 0.0 && length2 < vm.SmartStirrupLimit)
				{
					stirrupDist = StirrupDistributionType.Uniform;
					spacingSupport2 = vm.SmartStirrupSpacing;
					spacingCenter2 = vm.SmartStirrupSpacing;
				}
				group.RebarSets.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					Diameter = (vm.StirrupDiameter ?? "D8"),
					StirrupDist = stirrupDist,
					SpacingSupport = spacingSupport2,
					SpacingCenter = spacingCenter2,
					StartSupportIndex = num21,
					EndSupportIndex = num21 + 1,
					SelectedHook = vm.StirrupHook
				});
			}
		}
		if (vm.ApplyStirrup)
		{
			group.StructuralStirrupList.Clear();
			if (!string.IsNullOrWhiteSpace(vm.VerticalStirrupIndices))
			{
				try
				{
					List<int> list2 = (from x in vm.VerticalStirrupIndices.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
						select int.Parse(x.Trim())).ToList();
					if (list2.Count > 0)
					{
						for (int num22 = 0; num22 < group.Spans.Count; num22++)
						{
							double length3 = group.Spans[num22].Length;
							StirrupDistributionType distributionType2 = vm.StirrupDistribution;
							double spacingSupport3 = vm.StirrupSpacingSupport;
							double spacingCenter3 = vm.StirrupSpacingCenter;
							if (vm.IsSmartStirrup && !(length3 <= 0.0) && length3 < vm.SmartStirrupLimit)
							{
								distributionType2 = StirrupDistributionType.Uniform;
								spacingSupport3 = vm.SmartStirrupSpacing;
								spacingCenter3 = vm.SmartStirrupSpacing;
							}
							group.StructuralStirrupList.Add(new BeamStructuralStirrupModel
							{
								SpanIndex = num22,
								SpanName = "Nhịp " + (num22 + 1),
								Diameter = (vm.StirrupDiameter ?? "D8"),
								DistributionType = distributionType2,
								SpacingSupport = spacingSupport3,
								SpacingCenter = spacingCenter3,
								VerticalIndicesList = list2,
								SelectedHook = vm.StructuralStirrupHook
							});
						}
					}
				}
				catch
				{
				}
			}
		}
		RecalculateAnchorsForGroup(group);
	}

	private void RecalculateAnchorsForGroup(BeamGroupModelV2 group)
	{
		if (group == null || group.Spans.Count == 0)
		{
			return;
		}
		double num = ((SupportReinforcementDivisor <= 0.0) ? 4.0 : SupportReinforcementDivisor);
		double num2 = ((MidspanReinforcementDivisor <= 0.0) ? 6.0 : MidspanReinforcementDivisor);
		foreach (RebarSetModel rebarSet in group.RebarSets)
		{
			if (!double.TryParse(rebarSet.Diameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var result))
			{
				continue;
			}
			if (rebarSet.Type != BeamRebarType.TopAdd)
			{
				if (rebarSet.Type != BeamRebarType.BottomAdd)
				{
					if (rebarSet.Type != BeamRebarType.TopMain && rebarSet.Type != BeamRebarType.BottomMain)
					{
						continue;
					}
					bool flag;
					double num3 = (rebarSet.AnchorRight = (rebarSet.AnchorLeft = ((flag = rebarSet.Type == BeamRebarType.TopMain) ? TopAnchorMultiplier : BottomAnchorMultiplier) * result - 0.5 * result));
					BeamSpanModelV2 beamSpanModelV22 = group.Spans[0];
					double num6 = oY2Ul78fPW0(group, rebarSet.StartSupportIndex);
					if (rebarSet.StartSupportIndex != 0)
					{
						if (rebarSet.StartSupportIndex >= group.Spans.Count)
						{
							rebarSet.AnchorXLeft = 0.0;
						}
						else
						{
							BeamSpanModelV2 beamSpanModelV23 = group.Spans[rebarSet.StartSupportIndex];
							if (beamSpanModelV23.LeftSupportWidth <= ConcreteCover && !(beamSpanModelV23.LeftSupportHeight > 0.0))
							{
								rebarSet.AnchorXLeft = 0.0;
							}
							else
							{
								bool flag2 = beamSpanModelV23.LeftSupportHeight > 0.0;
								if (flag & flag2)
								{
									double num7 = beamSpanModelV23.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
									if (num7 < MinBendLength)
									{
										num7 = MinBendLength;
									}
									rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round(num7 / 10.0) * 10.0);
									rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
								}
								else if (flag && AnchorAtBeamHeight)
								{
									double num8 = beamSpanModelV23.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
									if (!(num8 >= MinBendLength))
									{
										num8 = MinBendLength;
									}
									rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round(num8 / 10.0) * 10.0);
									rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
								}
								else if (!flag && AnchorAtBeamHeight)
								{
									rebarSet.AnchorXLeft = 0.0;
									rebarSet.AnchorLeft = ((num6 >= 10.0) ? (num6 - ConcreteCover) : 0.0);
								}
								else
								{
									num6 = beamSpanModelV23.LeftSupportWidth;
									if (!(num6 >= 10.0))
									{
										rebarSet.AnchorXLeft = 0.0;
										rebarSet.AnchorLeft = 0.0;
									}
									else
									{
										double num9 = num3 - (num6 - ConcreteCover);
										if (!(num9 > 0.0))
										{
											rebarSet.AnchorXLeft = 0.0;
											rebarSet.AnchorLeft = num3;
										}
										else
										{
											double num10 = beamSpanModelV23.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
											if (num10 < MinBendLength)
											{
												num10 = MinBendLength;
											}
											double num11 = Math.Round(num9);
											if (num11 < MinBendLength)
											{
												num11 = MinBendLength;
											}
											if (!(num11 <= num10))
											{
												num11 = num10;
											}
											rebarSet.AnchorXLeft = num11;
											rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag3 = !(beamSpanModelV22.LeftSupportWidth > ConcreteCover) || beamSpanModelV22.LeftSupportHeight > 0.0;
						if (flag & flag3)
						{
							double num12 = beamSpanModelV22.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (!(num12 >= MinBendLength))
							{
								num12 = MinBendLength;
							}
							rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round(num12 / 10.0) * 10.0);
							rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
						}
						else if (!flag || !AnchorAtBeamHeight)
						{
							if (flag || !ForceBottomBendHook || !(num6 >= 10.0))
							{
								if (!flag && AnchorAtBeamHeight)
								{
									rebarSet.AnchorXLeft = 0.0;
									rebarSet.AnchorLeft = ((num6 >= 10.0) ? (num6 - ConcreteCover) : 0.0);
								}
								else if (num6 >= 10.0)
								{
									double num13 = num3 - (num6 - ConcreteCover);
									if (num13 <= 0.0)
									{
										rebarSet.AnchorXLeft = 0.0;
										rebarSet.AnchorLeft = num3;
									}
									else
									{
										double num14 = beamSpanModelV22.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
										if (num14 < MinBendLength)
										{
											num14 = MinBendLength;
										}
										double num15 = Math.Round(num13);
										if (num15 < MinBendLength)
										{
											num15 = MinBendLength;
										}
										if (!(num15 <= num14))
										{
											num15 = num14;
										}
										rebarSet.AnchorXLeft = num15;
										rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
									}
								}
								else
								{
									rebarSet.AnchorXLeft = 0.0;
									rebarSet.AnchorLeft = 0.0;
								}
							}
							else
							{
								double num16 = ((BottomBendLength <= 0.0) ? 200.0 : BottomBendLength);
								if (flag3)
								{
									double num17 = beamSpanModelV22.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
									if (num16 > num17)
									{
										num16 = num17;
									}
								}
								if (!(num16 >= MinBendLength))
								{
									num16 = MinBendLength;
								}
								rebarSet.AnchorXLeft = Math.Round(num16);
								rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
							}
						}
						else
						{
							double num18 = beamSpanModelV22.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (!(num18 >= MinBendLength))
							{
								num18 = MinBendLength;
							}
							rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round(num18 / 10.0) * 10.0);
							rebarSet.AnchorLeft = num6 - ConcreteCover + rebarSet.AnchorXLeft;
						}
					}
					BeamSpanModelV2 beamSpanModelV24 = group.Spans.Last();
					double num19 = oY2Ul78fPW0(group, rebarSet.EndSupportIndex);
					if (rebarSet.EndSupportIndex != group.Spans.Count)
					{
						if (rebarSet.EndSupportIndex <= 0)
						{
							continue;
						}
						if (rebarSet.EndSupportIndex >= group.Spans.Count)
						{
							rebarSet.AnchorXRight = 0.0;
							continue;
						}
						BeamSpanModelV2 beamSpanModelV25 = group.Spans[rebarSet.EndSupportIndex];
						if (beamSpanModelV25.LeftSupportWidth <= ConcreteCover && !(beamSpanModelV25.LeftSupportHeight > 0.0))
						{
							rebarSet.AnchorXRight = 0.0;
							continue;
						}
						bool flag4 = beamSpanModelV25.LeftSupportHeight > 0.0;
						if (flag & flag4)
						{
							double num20 = beamSpanModelV25.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (!(num20 >= MinBendLength))
							{
								num20 = MinBendLength;
							}
							rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round(num20 / 10.0) * 10.0);
							rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
						}
						else if (!flag || !AnchorAtBeamHeight)
						{
							if (flag || !AnchorAtBeamHeight)
							{
								num19 = beamSpanModelV25.LeftSupportWidth;
								if (num19 >= 10.0)
								{
									double num21 = num3 - (num19 - ConcreteCover);
									if (num21 <= 0.0)
									{
										rebarSet.AnchorXRight = 0.0;
										rebarSet.AnchorRight = num3;
										continue;
									}
									double num22 = beamSpanModelV25.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
									if (num22 < MinBendLength)
									{
										num22 = MinBendLength;
									}
									double num23 = Math.Round(num21);
									if (!(num23 >= MinBendLength))
									{
										num23 = MinBendLength;
									}
									if (num23 > num22)
									{
										num23 = num22;
									}
									rebarSet.AnchorXRight = num23;
									rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
								}
								else
								{
									rebarSet.AnchorXRight = 0.0;
									rebarSet.AnchorRight = 0.0;
								}
							}
							else
							{
								rebarSet.AnchorXRight = 0.0;
								rebarSet.AnchorRight = ((num19 >= 10.0) ? (num19 - ConcreteCover) : 0.0);
							}
						}
						else
						{
							double num24 = beamSpanModelV25.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (num24 < MinBendLength)
							{
								num24 = MinBendLength;
							}
							rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round(num24 / 10.0) * 10.0);
							rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
						}
						continue;
					}
					bool flag5 = !(beamSpanModelV24.RightSupportWidth > ConcreteCover) || beamSpanModelV24.RightSupportHeight > 0.0;
					if (flag & flag5)
					{
						double num25 = beamSpanModelV24.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
						if (!(num25 >= MinBendLength))
						{
							num25 = MinBendLength;
						}
						rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round(num25 / 10.0) * 10.0);
						rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
					}
					else if (!flag || !AnchorAtBeamHeight)
					{
						if (!flag && ForceBottomBendHook && num19 >= 10.0)
						{
							double num26 = ((BottomBendLength <= 0.0) ? 200.0 : BottomBendLength);
							if (flag5)
							{
								double num27 = beamSpanModelV24.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
								if (num26 > num27)
								{
									num26 = num27;
								}
							}
							if (!(num26 >= MinBendLength))
							{
								num26 = MinBendLength;
							}
							rebarSet.AnchorXRight = Math.Round(num26);
							rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
						}
						else if (!flag && AnchorAtBeamHeight)
						{
							rebarSet.AnchorXRight = 0.0;
							rebarSet.AnchorRight = ((num19 >= 10.0) ? (num19 - ConcreteCover) : 0.0);
						}
						else if (!(num19 < 10.0))
						{
							double num28 = num3 - (num19 - ConcreteCover);
							if (!(num28 > 0.0))
							{
								rebarSet.AnchorXRight = 0.0;
								rebarSet.AnchorRight = num3;
								continue;
							}
							double num29 = beamSpanModelV24.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (!(num29 >= MinBendLength))
							{
								num29 = MinBendLength;
							}
							double num30 = Math.Round(num28);
							if (!(num30 >= MinBendLength))
							{
								num30 = MinBendLength;
							}
							if (!(num30 <= num29))
							{
								num30 = num29;
							}
							rebarSet.AnchorXRight = num30;
							rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
						}
						else
						{
							rebarSet.AnchorXRight = 0.0;
							rebarSet.AnchorRight = 0.0;
						}
					}
					else
					{
						double num31 = beamSpanModelV24.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
						if (num31 < MinBendLength)
						{
							num31 = MinBendLength;
						}
						rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round(num31 / 10.0) * 10.0);
						rebarSet.AnchorRight = num19 - ConcreteCover + rebarSet.AnchorXRight;
					}
					continue;
				}
				int startSupportIndex = rebarSet.StartSupportIndex;
				int num32 = rebarSet.EndSupportIndex - 1;
				if (startSupportIndex >= 0 && num32 < group.Spans.Count && startSupportIndex <= num32)
				{
					double num33 = 0.0;
					for (int i = startSupportIndex; i <= num32; i++)
					{
						num33 += group.Spans[i].Length;
					}
					double num34 = Math.Max(0.0, num33 - group.Spans[startSupportIndex].LeftSupportWidth / 2.0 - group.Spans[num32].RightSupportWidth / 2.0);
					double anchorRight = (rebarSet.AnchorLeft = Math.Round((num34 - 2.0 * (num34 / num2)) / 2.0 / 50.0) * 50.0);
					rebarSet.AnchorRight = anchorRight;
					rebarSet.AnchorXLeft = 0.0;
					rebarSet.AnchorXRight = 0.0;
				}
				continue;
			}
			int startSupportIndex2 = rebarSet.StartSupportIndex;
			double num36 = kqjUlNML2wy(group, startSupportIndex2);
			double num37 = kJEUlT4bCFB(group, startSupportIndex2);
			double anchorLeft = 0.0;
			double anchorRight2 = 0.0;
			if (startSupportIndex2 == 0)
			{
				anchorRight2 = Math.Round(num37 / num / 50.0) * 50.0;
			}
			else if (startSupportIndex2 != group.Spans.Count)
			{
				anchorLeft = Math.Round(num36 / num / 50.0) * 50.0;
				anchorRight2 = Math.Round(num37 / num / 50.0) * 50.0;
			}
			else
			{
				anchorLeft = Math.Round(num36 / num / 50.0) * 50.0;
			}
			double num38 = TopAnchorMultiplier * result;
			if (startSupportIndex2 == 0)
			{
				BeamSpanModelV2 beamSpanModelV26 = group.Spans[0];
				double leftSupportWidth = beamSpanModelV26.LeftSupportWidth;
				double leftSupportHeight = beamSpanModelV26.LeftSupportHeight;
				double num39 = leftSupportWidth - TopAddEdgeOffset;
				if (!(num39 >= 0.0))
				{
					num39 = 0.0;
				}
				double num40 = num38;
				double num41 = 0.0;
				if (leftSupportWidth >= 10.0)
				{
					if (leftSupportHeight <= 0.0)
					{
						if (!AnchorAtBeamHeight)
						{
							double num42 = num38 - num39;
							if (num42 <= 0.0)
							{
								num41 = 0.0;
								num40 = num38;
							}
							else
							{
								double num43 = Math.Round(num42);
								num41 = ((num43 >= MinBendLength) ? num43 : MinBendLength);
								num40 = num39 + num41;
							}
						}
						else
						{
							double num44 = beamSpanModelV26.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (num44 < MinBendLength)
							{
								num44 = MinBendLength;
							}
							num41 = Math.Round(num44 / 10.0) * 10.0;
							num40 = num39 + num41;
						}
					}
					else
					{
						double num45 = leftSupportHeight - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
						if (num45 < MinBendLength)
						{
							num45 = MinBendLength;
						}
						double num46 = num38 - num39;
						if (num46 <= 0.0)
						{
							num41 = 0.0;
							num40 = num38;
						}
						else
						{
							if (!(num46 <= num45))
							{
								num46 = num45;
							}
							if (num46 < MinBendLength)
							{
								num46 = MinBendLength;
							}
							if (num46 > num45)
							{
								num46 = num45;
							}
							num41 = Math.Round(num46);
							num40 = num39 + num41;
						}
					}
				}
				else
				{
					double num47 = beamSpanModelV26.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
					if (num47 < MinBendLength)
					{
						num47 = MinBendLength;
					}
					num41 = Math.Round(num47);
					num40 = 0.0;
				}
				rebarSet.AnchorLeft = num40;
				rebarSet.AnchorXLeft = num41;
				rebarSet.AnchorRight = anchorRight2;
				rebarSet.AnchorXRight = 0.0;
			}
			else if (startSupportIndex2 == group.Spans.Count)
			{
				BeamSpanModelV2 beamSpanModelV27 = group.Spans.Last();
				double rightSupportWidth = beamSpanModelV27.RightSupportWidth;
				double rightSupportHeight = beamSpanModelV27.RightSupportHeight;
				double num48 = rightSupportWidth - TopAddEdgeOffset;
				if (!(num48 >= 0.0))
				{
					num48 = 0.0;
				}
				double num49 = num38;
				double num50 = 0.0;
				if (rightSupportWidth >= 10.0)
				{
					if (rightSupportHeight <= 0.0)
					{
						if (AnchorAtBeamHeight)
						{
							double num51 = beamSpanModelV27.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
							if (num51 < MinBendLength)
							{
								num51 = MinBendLength;
							}
							num50 = Math.Round(num51 / 10.0) * 10.0;
							num49 = num48 + num50;
						}
						else
						{
							double num52 = num38 - num48;
							if (num52 <= 0.0)
							{
								num50 = 0.0;
								num49 = num38;
							}
							else
							{
								double num53 = Math.Round(num52);
								num50 = ((num53 >= MinBendLength) ? num53 : MinBendLength);
								num49 = num48 + num50;
							}
						}
					}
					else
					{
						double num54 = rightSupportHeight - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
						if (num54 < MinBendLength)
						{
							num54 = MinBendLength;
						}
						double num55 = num38 - num48;
						if (num55 > 0.0)
						{
							if (num55 > num54)
							{
								num55 = num54;
							}
							if (!(num55 >= MinBendLength))
							{
								num55 = MinBendLength;
							}
							if (!(num55 <= num54))
							{
								num55 = num54;
							}
							num50 = Math.Round(num55);
							num49 = num48 + num50;
						}
						else
						{
							num50 = 0.0;
							num49 = num38;
						}
					}
				}
				else
				{
					double num56 = beamSpanModelV27.Height - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * result;
					if (num56 < MinBendLength)
					{
						num56 = MinBendLength;
					}
					num50 = Math.Round(num56);
					num49 = 0.0;
				}
				rebarSet.AnchorLeft = anchorLeft;
				rebarSet.AnchorXLeft = 0.0;
				rebarSet.AnchorRight = num49;
				rebarSet.AnchorXRight = num50;
			}
			else
			{
				rebarSet.AnchorLeft = anchorLeft;
				rebarSet.AnchorRight = anchorRight2;
				rebarSet.AnchorXLeft = 0.0;
				rebarSet.AnchorXRight = 0.0;
			}
		}
		if (A1qUmoeWtJt != null && group == A1qUmoeWtJt)
		{
			cbgUMP2jFuU();
			n70UMRAHWk9();
		}
	}

	private void GwcUlu6aD8P(BeamGroupModelV2 beamGroupModelV2_1, BeamQuickLayoutViewModelV2 beamQuickLayoutViewModelV2_0, bool bool_20)
	{
		BeamRebarType QfvZ448dogs = ((!bool_20) ? BeamRebarType.BottomMain : BeamRebarType.TopMain);
		foreach (RebarSetModel item in beamGroupModelV2_1.RebarSets.Where((RebarSetModel r) => r.Type == QfvZ448dogs).ToList())
		{
			beamGroupModelV2_1.RebarSets.Remove(item);
		}
		int[] array = new int[3] { 1, 2, 3 };
		foreach (int num2 in array)
		{
			bool flag = false;
			string text = "";
			int num3 = 0;
			if (bool_20)
			{
				if (num2 != 1 || !beamQuickLayoutViewModelV2_0.IsTopMainL1)
				{
					if (num2 != 2 || !beamQuickLayoutViewModelV2_0.IsTopMainL2)
					{
						if (num2 == 3 && beamQuickLayoutViewModelV2_0.IsTopMainL3)
						{
							flag = true;
							text = beamQuickLayoutViewModelV2_0.TopMainL3Diameter;
							num3 = beamQuickLayoutViewModelV2_0.TopMainL3Quantity;
						}
					}
					else
					{
						flag = true;
						text = beamQuickLayoutViewModelV2_0.TopMainL2Diameter;
						num3 = beamQuickLayoutViewModelV2_0.TopMainL2Quantity;
					}
				}
				else
				{
					flag = true;
					text = beamQuickLayoutViewModelV2_0.TopMainL1Diameter;
					num3 = beamQuickLayoutViewModelV2_0.TopMainL1Quantity;
				}
			}
			else if (num2 != 1 || !beamQuickLayoutViewModelV2_0.IsBottomMainL1)
			{
				if (num2 != 2 || !beamQuickLayoutViewModelV2_0.IsBottomMainL2)
				{
					if (num2 == 3 && beamQuickLayoutViewModelV2_0.IsBottomMainL3)
					{
						flag = true;
						text = beamQuickLayoutViewModelV2_0.BottomMainL3Diameter;
						num3 = beamQuickLayoutViewModelV2_0.BottomMainL3Quantity;
					}
				}
				else
				{
					flag = true;
					text = beamQuickLayoutViewModelV2_0.BottomMainL2Diameter;
					num3 = beamQuickLayoutViewModelV2_0.BottomMainL2Quantity;
				}
			}
			else
			{
				flag = true;
				text = beamQuickLayoutViewModelV2_0.BottomMainL1Diameter;
				num3 = beamQuickLayoutViewModelV2_0.BottomMainL1Quantity;
			}
			if (!flag || string.IsNullOrEmpty(text) || num3 <= 0)
			{
				continue;
			}
			int int_ = 0;
			for (int num4 = 0; num4 < beamGroupModelV2_1.Spans.Count; num4++)
			{
				BeamSpanModelV2 beamSpanModelV22 = beamGroupModelV2_1.Spans[num4];
				bool flag2 = false;
				if (num4 > 0)
				{
					BeamSpanModelV2 beamSpanModelV23 = beamGroupModelV2_1.Spans[num4 - 1];
					XYZ endPoint = beamSpanModelV23.EndPoint;
					double num5 = tyeUlQjguT5(beamSpanModelV23.BeamElement, endPoint, bool_20);
					XYZ startPoint = beamSpanModelV22.StartPoint;
					if (Math.Abs(tyeUlQjguT5(beamSpanModelV22.BeamElement, startPoint, bool_20) - num5) * 304.8 > 50.5)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					VwtUl12A8Xg(beamGroupModelV2_1, int_, num4, QfvZ448dogs, text, num3, num2);
					int_ = num4;
				}
			}
			VwtUl12A8Xg(beamGroupModelV2_1, int_, beamGroupModelV2_1.Spans.Count, QfvZ448dogs, text, num3, num2);
		}
	}

	private void VwtUl12A8Xg(BeamGroupModelV2 beamGroupModelV2_1, int int_14, int int_15, BeamRebarType beamRebarType_1, string string_25, int int_16, int int_17 = 1)
	{
		if (int_15 > int_14)
		{
			beamGroupModelV2_1.RebarSets.Add(new RebarSetModel
			{
				Type = beamRebarType_1,
				Diameter = string_25,
				Quantity = int_16,
				StartSupportIndex = int_14,
				EndSupportIndex = int_15,
				LayerIndex = int_17
			});
		}
	}

	private double oY2Ul78fPW0(BeamGroupModelV2 beamGroupModelV2_1, int int_14)
	{
		if (beamGroupModelV2_1 == null || beamGroupModelV2_1.Spans.Count == 0)
		{
			return 300.0;
		}
		if (int_14 != 0)
		{
			int num = int_14 - 1;
			if (num < 0 || num >= beamGroupModelV2_1.Spans.Count)
			{
				return beamGroupModelV2_1.Spans.Last().RightSupportWidth;
			}
			return beamGroupModelV2_1.Spans[num].RightSupportWidth;
		}
		return beamGroupModelV2_1.Spans[0].LeftSupportWidth;
	}

	private void RqLUlO6tD9N(object object_4)
	{
		Window window = object_4 as Window;
		if (window == null)
		{
			window = System.Windows.Application.Current.Windows.OfType<Window>().SingleOrDefault((Window x) => x.IsActive);
		}
		if (window == null)
		{
			window = System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window window_0) => window_0.DataContext == this);
		}
		window?.Hide();
		try
		{
			UIDocument uIDocument = new UIDocument(hGhUxgniLsZ);
			string text = object_4 as string;
			string statusPrompt = ((!(text == "Support")) ? "Select beam ph?" : "Select support (Column/Wall/Beam)");
			Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new pjY82SZKVBwHwtq5ByCu(text), statusPrompt);
			Element element = hGhUxgniLsZ.GetElement(reference);
			if (element != null && element.Category != null)
			{
				Nc8UlgliPL2(element, text);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			System.Windows.MessageBox.Show("Loi khi chon: " + ex2.Message);
		}
		finally
		{
			window?.Show();
		}
	}

	private (double, double) EpEUlqciwyA(Element element_0, XYZ xyz_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		if (!(element_0 is Wall wall))
		{
			Parameter parameter = element_0.LookupParameter("Width") ?? element_0.LookupParameter("Thickness") ?? element_0.LookupParameter("b") ?? element_0.LookupParameter("B");
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble().swCnd3aqcXu();
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH) ?? element_0.LookupParameter("Length") ?? element_0.LookupParameter("h") ?? element_0.LookupParameter("H");
			if (parameter2 != null && parameter2.HasValue)
			{
				num2 = parameter2.AsDouble().swCnd3aqcXu();
			}
			if (!(num > 0.0) || num2 <= 0.0)
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
					if (!xYZ.IsZeroLength())
					{
						xYZ = xYZ.Normalize();
					}
					XYZ source = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
					List<XYZ> list = new List<XYZ>
					{
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
					};
					double num3 = double.MaxValue;
					double num4 = double.MinValue;
					double num5 = double.MaxValue;
					double num6 = double.MinValue;
					foreach (XYZ item in list)
					{
						XYZ xYZ2 = new XYZ(item.X, item.Y, 0.0);
						double num7 = xYZ2.DotProduct(xYZ);
						double num8 = xYZ2.DotProduct(source);
						if (!(num7 >= num3))
						{
							num3 = num7;
						}
						if (!(num7 <= num4))
						{
							num4 = num7;
						}
						if (!(num8 >= num5))
						{
							num5 = num8;
						}
						if (num8 > num6)
						{
							num6 = num8;
						}
					}
					double val = (num4 - num3).swCnd3aqcXu();
					double val2 = (num6 - num5).swCnd3aqcXu();
					num = Math.Min(val, val2);
					num2 = Math.Max(val, val2);
				}
			}
		}
		else
		{
			num = wall.Width.swCnd3aqcXu();
			if (!(wall.Location is LocationCurve locationCurve))
			{
				Parameter parameter3 = ((Element)wall).get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH);
				if (parameter3 != null && parameter3.HasValue)
				{
					num2 = parameter3.AsDouble().swCnd3aqcXu();
				}
			}
			else
			{
				num2 = locationCurve.Curve.Length.swCnd3aqcXu();
			}
		}
		if (!(num > 0.0))
		{
			num = 400.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 2000.0;
		}
		XYZ basisX = XYZ.BasisX;
		if (!(element_0.Location is LocationCurve locationCurve2) || !(locationCurve2.Curve != null))
		{
			BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ2 == null)
			{
				basisX = new XYZ(0.0 - xyz_0.Y, xyz_0.X, 0.0).Normalize();
			}
			else
			{
				double num9 = boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X;
				double num10 = boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y;
				basisX = ((!(num9 <= num10)) ? XYZ.BasisX : XYZ.BasisY);
			}
		}
		else
		{
			XYZ endPoint = locationCurve2.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve2.Curve.GetEndPoint(1);
			basisX = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
			if (!basisX.IsZeroLength())
			{
				basisX = basisX.Normalize();
			}
		}
		XYZ xYZ3 = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		if (!xYZ3.IsZeroLength())
		{
			xYZ3 = xYZ3.Normalize();
		}
		if (Math.Abs(basisX.DotProduct(xYZ3)) <= 0.707)
		{
			return (num, num2);
		}
		return (num2, num);
	}

	private void Nc8UlgliPL2(Element element_0, string string_25)
	{
		if (jM4UxEaMSmm.Spans.Count == 0)
		{
			return;
		}
		XYZ startPoint = jM4UxEaMSmm.Spans.OrderBy((BeamSpanModelV2 x) => x.Index).First().StartPoint;
		XYZ endPoint = jM4UxEaMSmm.Spans.OrderBy((BeamSpanModelV2 x) => x.Index).Last().EndPoint;
		XYZ xYZ = (endPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = XYZ.BasisX;
		}
		double num;
		double num2;
		if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2000011)
		{
			num = ORaUlaDxHEe(element_0);
			num2 = MUbUlKdpjef(element_0);
		}
		else
		{
			(num2, num) = EpEUlqciwyA(element_0, xYZ);
		}
		bool flag = element_0.Category.Id.bqynAg4Pog4() == -2001320;
		double double_ = num2;
		double num3 = 0.0;
		if (flag)
		{
			num3 = num;
			double_ = num2;
		}
		else if (element_0.Category == null || element_0.Category.Id.bqynAg4Pog4() != -2000011)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				double num4 = double.MaxValue;
				double num5 = double.MinValue;
				XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
				double length = xYZ2.GetLength();
				if (!(length <= 0.001))
				{
					xYZ2 = xYZ2.Normalize();
				}
				XYZ xYZ3 = new XYZ(startPoint.X, startPoint.Y, 0.0);
				foreach (XYZ item in new List<XYZ>
				{
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
				})
				{
					double num6 = (new XYZ(item.X, item.Y, 0.0) - xYZ3).DotProduct(xYZ2);
					double num7 = ((length <= 0.001) ? num6 : (num6 / length));
					if (!(num7 >= num4))
					{
						num4 = num7;
					}
					if (num7 > num5)
					{
						num5 = num7;
					}
				}
				double num8 = (num5 - num4).swCnd3aqcXu();
				if (num8 > 0.0)
				{
					if (!(num8 <= 4000.0))
					{
						num8 = 4000.0;
					}
					double_ = num8;
					num2 = num8;
				}
			}
		}
		else
		{
			double_ = num2;
		}
		XYZ xYZ4 = ((element_0.Location is LocationCurve locationCurve) ? ((locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0) : ((element_0.get_BoundingBox((Autodesk.Revit.DB.View)null).Min + element_0.get_BoundingBox((Autodesk.Revit.DB.View)null).Max) / 2.0));
		double num9 = (xYZ4 - startPoint).DotProduct(xYZ);
		double length2 = (endPoint - startPoint).GetLength();
		if (!(num9 >= -0.5) || num9 > length2 + 0.5)
		{
			System.Windows.MessageBox.Show("Beam da chon nam ngoai pham vi beam chinh (hoac qua xa).");
		}
		else if (!(string_25 == "Support"))
		{
			if (string_25 == "Secondary")
			{
				sBvUlkED75f(element_0, num9, double_, num3);
			}
			else if (!(num3 >= jM4UxEaMSmm.BeamHeight))
			{
				sBvUlkED75f(element_0, num9, double_, num3);
			}
			else
			{
				SCvUlEY2IpX(num9, double_, num3, num2, num);
			}
		}
		else
		{
			SCvUlEY2IpX(num9, double_, num3, num2, num);
		}
	}

	private double ORaUlaDxHEe(Element element_0)
	{
		if (element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2000011)
		{
			if (element_0 is Wall { Location: LocationCurve location })
			{
				return location.Curve.Length.swCnd3aqcXu();
			}
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH) ?? element_0.LookupParameter("Length") ?? element_0.LookupParameter("h") ?? element_0.LookupParameter("H");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble().swCnd3aqcXu();
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
				return Math.Max(val, val2);
			}
		}
		Parameter parameter2 = null;
		parameter2 = element_0.LookupParameter("h") ?? element_0.LookupParameter("H") ?? element_0.LookupParameter("Depth") ?? element_0.LookupParameter("Height") ?? element_0.LookupParameter("Height");
		if ((parameter2 == null || !parameter2.HasValue) && hGhUxgniLsZ.GetElement(element_0.GetTypeId()) is ElementType elementType)
		{
			Parameter parameter3 = null;
			parameter3 = elementType.LookupParameter("h") ?? elementType.LookupParameter("H") ?? elementType.LookupParameter("Depth") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Height");
			parameter2 = parameter3;
		}
		if (parameter2 != null)
		{
			return parameter2.AsDouble().swCnd3aqcXu();
		}
		BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ2 == null)
		{
			return 0.0;
		}
		return (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z).swCnd3aqcXu();
	}

	private double MUbUlKdpjef(Element element_0)
	{
		if (element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2000011)
		{
			if (element_0 is Wall wall)
			{
				return wall.Width.swCnd3aqcXu();
			}
			Parameter parameter = element_0.LookupParameter("Width") ?? element_0.LookupParameter("Thickness") ?? element_0.LookupParameter("b") ?? element_0.LookupParameter("B");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble().swCnd3aqcXu();
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				double val = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu();
				double val2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu();
				return Math.Min(val, val2);
			}
		}
		Parameter parameter2 = null;
		parameter2 = element_0.LookupParameter("b") ?? element_0.LookupParameter("B") ?? element_0.LookupParameter("Width") ?? element_0.LookupParameter("Breadth") ?? element_0.LookupParameter("Width");
		if ((parameter2 == null || !parameter2.HasValue) && hGhUxgniLsZ.GetElement(element_0.GetTypeId()) is ElementType elementType)
		{
			Parameter parameter3 = null;
			parameter3 = elementType.LookupParameter("b") ?? elementType.LookupParameter("B") ?? elementType.LookupParameter("Width") ?? elementType.LookupParameter("Breadth") ?? elementType.LookupParameter("Width");
			parameter2 = parameter3;
		}
		if (parameter2 != null)
		{
			return parameter2.AsDouble().swCnd3aqcXu();
		}
		BoundingBoxXYZ boundingBoxXYZ2 = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ2 == null)
		{
			return 0.0;
		}
		return Math.Min((boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X).swCnd3aqcXu(), (boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y).swCnd3aqcXu());
	}

	private void SCvUlEY2IpX(double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		double num = 0.0;
		BeamSpanModelV2 beamSpanModelV22 = null;
		double num2 = 0.0;
		IOrderedEnumerable<BeamSpanModelV2> orderedEnumerable = jM4UxEaMSmm.Spans.OrderBy((BeamSpanModelV2 s) => s.Index);
		double num3 = 250.0 / 381.0;
		foreach (BeamSpanModelV2 item in orderedEnumerable)
		{
			double length = (item.EndPoint - item.StartPoint).GetLength();
			if (double_20 < num - num3 || !(double_20 <= num + length + num3))
			{
				num += length;
				continue;
			}
			beamSpanModelV22 = item;
			num2 = double_20 - num;
			if (Math.Abs(num2) >= num3)
			{
				if (Math.Abs(num2 - length) >= num3)
				{
					break;
				}
				if (item.Index >= jM4UxEaMSmm.Spans.Count - 1)
				{
					item.RightSupportWidth = double_21;
					item.RightSupportHeight = double_22;
					item.RightSupportSectionWidth = double_23;
					item.RightSupportSectionHeight = double_24;
					gkVUlA4fg0L();
				}
				else
				{
					x7pUeu8wk9y(item.Index + 1);
				}
			}
			else if (item.Index <= 0)
			{
				item.LeftSupportWidth = double_21;
				item.LeftSupportHeight = double_22;
				item.LeftSupportSectionWidth = double_23;
				item.LeftSupportSectionHeight = double_24;
				gkVUlA4fg0L();
			}
			else
			{
				x7pUeu8wk9y(item.Index);
			}
			return;
		}
		if (beamSpanModelV22 != null)
		{
			XYZ xYZ = beamSpanModelV22.StartPoint + (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).Normalize() * num2;
			BeamSpanModelV2 beamSpanModelV23 = new BeamSpanModelV2
			{
				Index = beamSpanModelV22.Index,
				StartPoint = beamSpanModelV22.StartPoint,
				EndPoint = xYZ,
				LeftSupportWidth = beamSpanModelV22.LeftSupportWidth,
				RightSupportWidth = double_21,
				LeftSupportHeight = beamSpanModelV22.LeftSupportHeight,
				RightSupportHeight = double_22,
				LeftSupportSectionWidth = beamSpanModelV22.LeftSupportSectionWidth,
				LeftSupportSectionHeight = beamSpanModelV22.LeftSupportSectionHeight,
				RightSupportSectionWidth = double_23,
				RightSupportSectionHeight = double_24,
				Width = beamSpanModelV22.Width,
				Height = beamSpanModelV22.Height,
				Mark = beamSpanModelV22.Mark,
				BeamElement = beamSpanModelV22.BeamElement
			};
			beamSpanModelV23.Length = (beamSpanModelV23.EndPoint - beamSpanModelV23.StartPoint).GetLength() * 304.8;
			BeamSpanModelV2 beamSpanModelV24 = new BeamSpanModelV2
			{
				Index = beamSpanModelV22.Index + 1,
				StartPoint = xYZ,
				EndPoint = beamSpanModelV22.EndPoint,
				LeftSupportWidth = double_21,
				RightSupportWidth = beamSpanModelV22.RightSupportWidth,
				LeftSupportHeight = double_22,
				RightSupportHeight = beamSpanModelV22.RightSupportHeight,
				LeftSupportSectionWidth = double_23,
				LeftSupportSectionHeight = double_24,
				RightSupportSectionWidth = beamSpanModelV22.RightSupportSectionWidth,
				RightSupportSectionHeight = beamSpanModelV22.RightSupportSectionHeight,
				Width = beamSpanModelV22.Width,
				Height = beamSpanModelV22.Height,
				Mark = beamSpanModelV22.Mark,
				BeamElement = beamSpanModelV22.BeamElement
			};
			beamSpanModelV24.Length = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).GetLength() * 304.8;
			int num4 = jM4UxEaMSmm.Spans.IndexOf(beamSpanModelV22);
			if (num4 != -1)
			{
				jM4UxEaMSmm.Spans[num4] = beamSpanModelV23;
				jM4UxEaMSmm.Spans.Insert(num4 + 1, beamSpanModelV24);
				nSPUl4YoRYA(num4);
				gkVUlA4fg0L();
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Khï¿½ng tï¿½m th?y span phï¿½ h?p t?i v? trï¿½ select.");
		}
	}

	private void nSPUl4YoRYA(int int_14)
	{
		foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
		{
			if (rebarSet.StartSupportIndex > int_14)
			{
				rebarSet.StartSupportIndex++;
				rebarSet.EndSupportIndex++;
			}
			else if (rebarSet.EndSupportIndex > int_14)
			{
				rebarSet.EndSupportIndex++;
			}
		}
	}

	private void cIYUloU6kW3(int int_14)
	{
		foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
		{
			if (rebarSet.StartSupportIndex <= int_14)
			{
				if (rebarSet.EndSupportIndex > int_14)
				{
					rebarSet.EndSupportIndex--;
				}
			}
			else
			{
				rebarSet.StartSupportIndex--;
				rebarSet.EndSupportIndex--;
			}
		}
	}

	private void sBvUlkED75f(Element element_0, double double_20, double double_21, double double_22)
	{
		if (jM4UxEaMSmm.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - double_20) < 0.1))
		{
			System.Windows.MessageBox.Show("Beam ph? t?i v? trï¿½ nï¿½y dï¿½ t?n t?i.");
			return;
		}
		List<SecondaryBeamInfo> secondaryBeams = jM4UxEaMSmm.SecondaryBeams;
		SecondaryBeamInfo secondaryBeamInfo = new SecondaryBeamInfo
		{
			Element = element_0,
			CenterParam = double_20,
			Width = double_21,
			Height = double_22
		};
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_008f;
			}
		}
		obj = "";
		goto IL_008f;
		IL_008f:
		secondaryBeamInfo.Mark = (string)obj;
		secondaryBeams.Add(secondaryBeamInfo);
		UpdateCanvas();
		SaveGroupConfig(A1qUmoeWtJt);
	}

	private void gkVUlA4fg0L(bool bool_20 = false)
	{
		try
		{
			for (int i = 0; i < jM4UxEaMSmm.Spans.Count; i++)
			{
				jM4UxEaMSmm.Spans[i].Index = i;
			}
			jM4UxEaMSmm.SupportLabels.Clear();
			for (int j = 0; j <= jM4UxEaMSmm.Spans.Count; j++)
			{
				jM4UxEaMSmm.SupportLabels.Add((j + 1).ToString());
			}
			SupportLabels.Clear();
			foreach (string supportLabel in jM4UxEaMSmm.SupportLabels)
			{
				SupportLabels.Add(supportLabel);
			}
			PopulateSupportDisplayList();
			SpanNumbers.Clear();
			SpanLabels.Clear();
			for (int k = 0; k < jM4UxEaMSmm.Spans.Count; k++)
			{
				SpanNumbers.Add(k + 1);
				SpanLabels.Add($"Span {k + 1}");
			}
			SideBarSpanOptions.Clear();
			for (int l = 1; l <= jM4UxEaMSmm.Spans.Count; l++)
			{
				SideBarSpanOptions.Add(l);
			}
			SideBarEndSpan = jM4UxEaMSmm.Spans.Count;
			if (bool_20)
			{
				jM4UxEaMSmm.RebarSets.Clear();
				SpLUe8SUMuD();
			}
			RefreshRebarList();
			SelectedSupportIndex = -1;
			OnPropertyChanged("SupportLabels");
			OnPropertyChanged("SpanNumbers");
			OnPropertyChanged("SpanLabels");
			OnPropertyChanged("SideBarSpanOptions");
			UpdateCanvas();
			SaveGroupConfig(A1qUmoeWtJt);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Error khi c?p nh?t c?u trï¿½c: " + ex.Message, "Error");
		}
	}

	public void ER9UlFRlvya()
	{
		OnPropertyChanged("PairDisplayList");
	}

	private void WYdUlYXNcHL()
	{
		if (jM4UxEaMSmm == null || jM4UxEaMSmm.BeamGroups == null)
		{
			return;
		}
		Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
		{
			Title = "Xuat cau hinh Thep Dam ra Excel",
			Filter = "Excel file (*.xlsx;*.xls)|*.xlsx;*.xls",
			FileName = $"BeamConfig_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			try
			{
				BeamConfigExcelExporterV2.l01sx4PZ4hS(jM4UxEaMSmm, saveFileDialog.FileName);
				System.Windows.MessageBox.Show("Da xuat cau hinh Thep Dam ra Excel thanh cong!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Process.Start(new ProcessStartInfo(saveFileDialog.FileName)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Loi xay ra khi xuat Excel: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void spkUldJNRE6()
	{
		if (jM4UxEaMSmm == null || jM4UxEaMSmm.BeamGroups == null)
		{
			return;
		}
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Nhap cau hinh Thep Dam tu Excel",
				Filter = "Excel file (*.xlsx;*.xls)|*.xlsx;*.xls"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			List<BeamConfigExcelRow> list = BeamConfigExcelExporterV2.isnsxAeyomD(openFileDialog.FileName);
			if (list.Count != 0)
			{
				using (IEnumerator<BeamGroupModelV2> enumerator = jM4UxEaMSmm.BeamGroups.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						_003C_003Ec__DisplayClass414_0 obj = new _003C_003Ec__DisplayClass414_0();
						obj.pKnZ4FSTU5x = enumerator.Current;
						_003C_003Ec__DisplayClass414_1 CS_0024_003C_003E8__locals28 = new _003C_003Ec__DisplayClass414_1();
						CS_0024_003C_003E8__locals28.hprZoHmPf8N = obj;
						string[] array = (CS_0024_003C_003E8__locals28.LmbZont4fVV = CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Name)?.Split(new char[2] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
						if (array != null && array.Length != 0)
						{
							string text = array[0];
							int num = text.LastIndexOf('-');
							CS_0024_003C_003E8__locals28.LmbZont4fVV = ((num <= 0) ? text : text.Substring(0, num));
						}
						List<BeamConfigExcelRow> list2 = new List<BeamConfigExcelRow>();
						CS_0024_003C_003E8__locals28.uEdZoV9l0K4 = CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.HostElement?.UniqueId;
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals28.uEdZoV9l0K4))
						{
							list2 = list.Where((BeamConfigExcelRow r) => !string.IsNullOrEmpty(r.UniqueId) && string.Equals(r.UniqueId, CS_0024_003C_003E8__locals28.uEdZoV9l0K4, StringComparison.OrdinalIgnoreCase)).ToList();
						}
						if (list2.Count == 0)
						{
							list2 = list.Where((BeamConfigExcelRow r) => string.Equals(r.BeamMark, CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Name, StringComparison.OrdinalIgnoreCase)).ToList();
						}
						if (list2.Count == 0)
						{
							list2 = list.Where((BeamConfigExcelRow r) => string.Equals(r.BeamMark, CS_0024_003C_003E8__locals28.LmbZont4fVV, StringComparison.OrdinalIgnoreCase)).ToList();
							if (list2.Count > CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Spans.Count)
							{
								List<string> ObCZoL5EBQw = (from s in CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Spans
									select s.Mark into m
									where !string.IsNullOrEmpty(m)
									select m).ToList();
								if (ObCZoL5EBQw.Count > 0)
								{
									List<BeamConfigExcelRow> list3 = list2.Where((BeamConfigExcelRow r) => ObCZoL5EBQw.Any((string sm) => string.Equals(sm, r.STT, StringComparison.OrdinalIgnoreCase))).ToList();
									if (list3.Count > 0)
									{
										list2 = list3;
									}
								}
							}
						}
						if (list2.Count == 0)
						{
							continue;
						}
						CS_0024_003C_003E8__locals28.npLZosd1sPf = new List<RebarSetModel>();
						int DwtZoe6yxHl;
						for (DwtZoe6yxHl = 0; DwtZoe6yxHl < list2.Count; DwtZoe6yxHl++)
						{
							if (CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Spans == null)
							{
								break;
							}
							if (DwtZoe6yxHl >= CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.Spans.Count)
							{
								break;
							}
							BeamConfigExcelRow beamConfigExcelRow = list2[DwtZoe6yxHl];
							if (DwtZoe6yxHl == 0)
							{
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main1Top, BeamRebarType.TopMain, 1);
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main2Top, BeamRebarType.TopMain, 2);
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main3Top, BeamRebarType.TopMain, 3);
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main1Bot, BeamRebarType.BottomMain, 1);
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main2Bot, BeamRebarType.BottomMain, 2);
								CS_0024_003C_003E8__locals28.ePPZ4pqb0JC(beamConfigExcelRow.Main3Bot, BeamRebarType.BottomMain, 3);
							}
							AZ2Z4zoW8aF(beamConfigExcelRow.StirrupLeft, beamConfigExcelRow.StirrupMiddle);
							LbcZ4tenE60(beamConfigExcelRow.AddL1LeftTop, BeamRebarType.TopAdd, 1, isLeft: true);
							LbcZ4tenE60(beamConfigExcelRow.AddL1RightTop, BeamRebarType.TopAdd, 1, isLeft: false);
							LbcZ4tenE60(beamConfigExcelRow.AddL2LeftTop, BeamRebarType.TopAdd, 2, isLeft: true);
							LbcZ4tenE60(beamConfigExcelRow.AddL2RightTop, BeamRebarType.TopAdd, 2, isLeft: false);
							LbcZ4tenE60(beamConfigExcelRow.AddL3LeftTop, BeamRebarType.TopAdd, 3, isLeft: true);
							LbcZ4tenE60(beamConfigExcelRow.AddL3RightTop, BeamRebarType.TopAdd, 3, isLeft: false);
							LbcZ4tenE60(beamConfigExcelRow.AddL1MidBot, BeamRebarType.BottomAdd, 1, isLeft: false);
							LbcZ4tenE60(beamConfigExcelRow.AddL2MidBot, BeamRebarType.BottomAdd, 2, isLeft: false);
							LbcZ4tenE60(beamConfigExcelRow.AddL3MidBot, BeamRebarType.BottomAdd, 3, isLeft: false);
						}
						List<RebarSetModel> list4 = new List<RebarSetModel>();
						foreach (RebarSetModel xgdZoMOOTYQ in CS_0024_003C_003E8__locals28.npLZosd1sPf)
						{
							if (xgdZoMOOTYQ.Type != BeamRebarType.TopAdd)
							{
								list4.Add(xgdZoMOOTYQ);
							}
							else if (!list4.Any((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.StartSupportIndex == xgdZoMOOTYQ.StartSupportIndex && x.LayerIndex == xgdZoMOOTYQ.LayerIndex))
							{
								list4.Add(xgdZoMOOTYQ);
							}
						}
						ObservableCollection<RebarSetModel> observableCollection = new ObservableCollection<RebarSetModel>();
						foreach (RebarSetModel yL8Zomr20dY in list4)
						{
							RebarSetModel rebarSetModel = CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == yL8Zomr20dY.Type && x.StartSupportIndex == yL8Zomr20dY.StartSupportIndex && x.EndSupportIndex == yL8Zomr20dY.EndSupportIndex && x.LayerIndex == yL8Zomr20dY.LayerIndex);
							if (rebarSetModel == null)
							{
								RebarSetModel rebarSetModel2 = CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == yL8Zomr20dY.Type);
								if (rebarSetModel2 != null)
								{
									yL8Zomr20dY.AnchorLeft = rebarSetModel2.AnchorLeft;
									yL8Zomr20dY.AnchorRight = rebarSetModel2.AnchorRight;
									yL8Zomr20dY.SelectedHookStart = rebarSetModel2.SelectedHookStart;
									yL8Zomr20dY.SelectedHookEnd = rebarSetModel2.SelectedHookEnd;
									yL8Zomr20dY.SelectedShape = rebarSetModel2.SelectedShape;
								}
								else
								{
									yL8Zomr20dY.AnchorLeft = ((yL8Zomr20dY.Type == BeamRebarType.TopMain || yL8Zomr20dY.Type == BeamRebarType.BottomMain) ? 40 : 0);
									yL8Zomr20dY.AnchorRight = ((yL8Zomr20dY.Type == BeamRebarType.TopMain || yL8Zomr20dY.Type == BeamRebarType.BottomMain) ? 40 : 0);
								}
								observableCollection.Add(yL8Zomr20dY);
							}
							else
							{
								rebarSetModel.Quantity = yL8Zomr20dY.Quantity;
								rebarSetModel.Diameter = yL8Zomr20dY.Diameter;
								if (yL8Zomr20dY.Type == BeamRebarType.Stirrup)
								{
									rebarSetModel.SpacingSupport = yL8Zomr20dY.SpacingSupport;
									rebarSetModel.SpacingCenter = yL8Zomr20dY.SpacingCenter;
								}
								observableCollection.Add(rebarSetModel);
							}
						}
						foreach (RebarSetModel item2 in CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
						{
							observableCollection.Add(item2);
						}
						CS_0024_003C_003E8__locals28.hprZoHmPf8N.pKnZ4FSTU5x.RebarSets = observableCollection;
						void AZ2Z4zoW8aF(string lText, string mText)
						{
							if (!string.IsNullOrWhiteSpace(lText) || !string.IsNullOrWhiteSpace(mText))
							{
								Match match = Regex.Match(lText ?? "", "(?i)(d\\d+)a(\\d+)(?:\\((\\d+)s\\))?");
								Match match2 = Regex.Match(mText ?? "", "(?i)(d\\d+)a(\\d+)(?:\\((\\d+)s\\))?");
								if (match.Success || match2.Success)
								{
									Match match3 = (match.Success ? match : match2);
									string value = match3.Groups[1].Value;
									double num2 = (match.Success ? double.Parse(match.Groups[2].Value) : double.Parse(match2.Groups[2].Value));
									double spacingCenter = ((!match2.Success) ? num2 : double.Parse(match2.Groups[2].Value));
									int quantity = 2;
									if (match3.Groups[3].Success)
									{
										quantity = int.Parse(match3.Groups[3].Value);
									}
									RebarSetModel item = new RebarSetModel
									{
										Type = BeamRebarType.Stirrup,
										StartSupportIndex = DwtZoe6yxHl,
										EndSupportIndex = DwtZoe6yxHl + 1,
										Diameter = value,
										SpacingSupport = num2,
										SpacingCenter = spacingCenter,
										Quantity = quantity,
										StirrupDist = StirrupDistributionType.Files3Zone
									};
									CS_0024_003C_003E8__locals28.npLZosd1sPf.Add(item);
								}
							}
						}
						void LbcZ4tenE60(string text2, BeamRebarType type, int layer, bool isLeft)
						{
							if (!string.IsNullOrWhiteSpace(text2) && !(text2 == "-"))
							{
								Match match = Regex.Match(text2, "(?i)(\\d+)(d\\d+)");
								if (match.Success)
								{
									int quantity = int.Parse(match.Groups[1].Value);
									string value = match.Groups[2].Value;
									RebarSetModel item = new RebarSetModel
									{
										Type = type,
										StartSupportIndex = ((type != BeamRebarType.TopAdd) ? DwtZoe6yxHl : ((!isLeft) ? (DwtZoe6yxHl + 1) : DwtZoe6yxHl)),
										EndSupportIndex = ((type != BeamRebarType.TopAdd) ? DwtZoe6yxHl : (isLeft ? DwtZoe6yxHl : (DwtZoe6yxHl + 1))),
										LayerIndex = layer,
										Quantity = quantity,
										Diameter = value
									};
									CS_0024_003C_003E8__locals28.npLZosd1sPf.Add(item);
								}
							}
						}
					}
				}
				if (A1qUmoeWtJt != null)
				{
					jM4UxEaMSmm.RebarSets = A1qUmoeWtJt.RebarSets;
					RefreshRebarList();
					UpdateCanvas();
					SaveGroupConfig(A1qUmoeWtJt);
				}
				System.Windows.MessageBox.Show("Nhap cau hinh tu Excel thanh cong!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				System.Windows.MessageBox.Show("Khong doc duoc du lieu hoac file trong.", "Thong bao");
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi nhap Excel: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void zKWUlpDgC1q()
	{
		if (jM4UxEaMSmm == null || jM4UxEaMSmm.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			return;
		}
		BeamDetailingSettingsStorage.InMemoryConfigs.Clear();
		BeamGroupModelV2 a1qUmoeWtJt = A1qUmoeWtJt;
		int num = 0;
		bool flag = !string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath);
		string[] allFiles = null;
		Dictionary<string, List<Dictionary<string, object>>> multiGroupCache = null;
		if (flag)
		{
			try
			{
				allFiles = (from f in Directory.GetFiles(ConfigFolderPath, "*.*")
					where f.EndsWith(".beamcfg", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
					select f).ToArray();
				multiGroupCache = new Dictionary<string, List<Dictionary<string, object>>>();
			}
			catch
			{
			}
		}
		foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
		{
			bool flag2 = false;
			if (flag)
			{
				flag2 = TryLoadFromConfigFolder(beamGroup, allFiles, multiGroupCache);
			}
			if (!flag2 && !flag)
			{
				flag2 = rSSUMVwCcOB(beamGroup);
			}
			if (flag2)
			{
				num++;
			}
			if (beamGroup.RebarSets == null || beamGroup.RebarSets.Count == 0)
			{
				continue;
			}
			jM4UxEaMSmm.RebarSets = beamGroup.RebarSets;
			jM4UxEaMSmm.Spans = beamGroup.Spans;
			jM4UxEaMSmm.BeamWidth = beamGroup.BeamWidth;
			jM4UxEaMSmm.BeamHeight = beamGroup.BeamHeight;
			jM4UxEaMSmm.Cover = beamGroup.Cover;
			try
			{
				n70UMRAHWk9();
				cbgUMP2jFuU();
				foreach (RebarSetModel rebarSet in beamGroup.RebarSets)
				{
					if (rebarSet.Type == BeamRebarType.TopMain || rebarSet.Type == BeamRebarType.BottomMain)
					{
						RecalculateAnchorage(rebarSet);
					}
				}
				SaveGroupConfig(beamGroup);
			}
			catch (Exception)
			{
			}
		}
		if (a1qUmoeWtJt != null)
		{
			A1qUmoeWtJt = a1qUmoeWtJt;
			jM4UxEaMSmm.RebarSets = a1qUmoeWtJt.RebarSets;
			jM4UxEaMSmm.Spans = a1qUmoeWtJt.Spans;
			jM4UxEaMSmm.BeamWidth = a1qUmoeWtJt.BeamWidth;
			jM4UxEaMSmm.BeamHeight = a1qUmoeWtJt.BeamHeight;
			jM4UxEaMSmm.Cover = a1qUmoeWtJt.Cover;
			RefreshRebarList();
			UpdateCanvas();
		}
		PopulateBeamListItems();
		System.Windows.MessageBox.Show($"Đã đồng bộ và cập nhật thành công {num} nhóm dầm từ Tool Tính Toán đang mở!", "Đồng bộ trực tiếp", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	public void Q0WUlt8pIbX()
	{
		try
		{
			SaveCurrentSettings();
			if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
			{
				System.Windows.MessageBox.Show("Khong tim thay danh sach dam trong mo hinh.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			int num = 0;
			foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
			{
				RecalculateAnchorsForGroup(beamGroup);
				SaveGroupConfig(beamGroup);
				num++;
			}
			if (A1qUmoeWtJt != null)
			{
				RecalculateAnchorsForGroup(A1qUmoeWtJt);
			}
			if (jM4UxEaMSmm.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
				{
					RecalculateAnchorage(rebarSet);
				}
			}
			aFnUl34aE3a();
			FbRUlitQF4q();
			PopulateBeamListItems();
			System.Windows.MessageBox.Show($"Da ap dung be ke thep lop duoi ({BottomBendLength}mm) cho {num} dam.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi khi ap dung be ke: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	public void jmKUlz5YRKU()
	{
		try
		{
			if (A1qUmoeWtJt == null)
			{
				return;
			}
			string text = hwVUMn1oTwy(A1qUmoeWtJt);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData = new BeamDetailingSettingsStorage.BeamConfigData
			{
				LastSaved = DateTime.Now,
				BeamMark = (A1qUmoeWtJt.Name ?? ""),
				SpanCount = (A1qUmoeWtJt.Spans?.Count ?? 0),
				BeamWidth = A1qUmoeWtJt.BeamWidth,
				BeamHeight = A1qUmoeWtJt.BeamHeight,
				Cover = (jM4UxEaMSmm?.Cover ?? 25.0),
				RebarInRevitSpace = true,
				SideBarMinHeight = SideBarMinHeight,
				SideBarDiameter = SideBarDiameter,
				SideBarLayers = SideBarLayers,
				SideBarAnchor = SideBarAnchor,
				SideBarContinuous = SideBarContinuous,
				SideBarTieDiameter = SideBarTieDiameter,
				SideBarTieSpacing = SideBarTieSpacing
			};
			RebarHookType sideBarTieSelectedHook = SideBarTieSelectedHook;
			object obj;
			if (sideBarTieSelectedHook == null)
			{
				obj = null;
			}
			else
			{
				obj = sideBarTieSelectedHook.Name;
				if (obj != null)
				{
					goto IL_0323;
				}
			}
			obj = "";
			goto IL_0323;
			IL_0323:
			beamConfigData.SideBarTieSelectedHook = (string)obj;
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData2 = beamConfigData;
			if (A1qUmoeWtJt.RebarSets != null)
			{
				beamConfigData2.RebarSets = A1qUmoeWtJt.RebarSets.Select((RebarSetModel rebarSetModel_0) => SdAUMsm97s0(rebarSetModel_0)).ToList();
			}
			if (A1qUmoeWtJt.StructuralStirrupList != null)
			{
				beamConfigData2.StructuralStirrups = A1qUmoeWtJt.StructuralStirrupList.Select((BeamStructuralStirrupModel beamStructuralStirrupModel_2) => DdhUMHGQikN(beamStructuralStirrupModel_2)).ToList();
			}
			if (A1qUmoeWtJt.Spans != null)
			{
				for (int num = 0; num < A1qUmoeWtJt.Spans.Count; num++)
				{
					BeamSpanModelV2 beamSpanModelV22 = A1qUmoeWtJt.Spans[num];
					beamConfigData2.Spans.Add(new BeamDetailingSettingsStorage.SpanConfigData
					{
						Index = num,
						Length = beamSpanModelV22.Length,
						Width = beamSpanModelV22.Width,
						Height = beamSpanModelV22.Height,
						LeftSupportWidth = beamSpanModelV22.LeftSupportWidth,
						RightSupportWidth = beamSpanModelV22.RightSupportWidth,
						LeftSupportHeight = beamSpanModelV22.LeftSupportHeight,
						RightSupportHeight = beamSpanModelV22.RightSupportHeight,
						X1 = ((beamSpanModelV22.StartPoint != null) ? (beamSpanModelV22.StartPoint.X * 0.3048) : 0.0),
						Y1 = ((beamSpanModelV22.StartPoint != null) ? (beamSpanModelV22.StartPoint.Y * 0.3048) : 0.0),
						X2 = ((beamSpanModelV22.EndPoint == null) ? 0.0 : (beamSpanModelV22.EndPoint.X * 0.3048)),
						Y2 = ((beamSpanModelV22.EndPoint != null) ? (beamSpanModelV22.EndPoint.Y * 0.3048) : 0.0)
					});
				}
			}
			string string_ = mNlUMTOR0Q2(A1qUmoeWtJt);
			List<BeamSpanModelV2> spans = A1qUmoeWtJt.Spans;
			object obj2;
			if (spans != null)
			{
				obj2 = (from s in spans
					select s.BeamElement into e
					where e != null
					select e).ToList();
				if (obj2 != null)
				{
					goto IL_00af;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = new List<Element>();
			goto IL_00af;
			IL_00af:
			List<Element> list = (List<Element>)obj2;
			if (list.Count == 0 && A1qUmoeWtJt.HostElement != null)
			{
				list.Add(A1qUmoeWtJt.HostElement);
			}
			BeamDetailingSettingsStorage.kkesxjE0p9R(text, beamConfigData2, A1qUmoeWtJt.Name, string_, list);
		}
		catch (Exception)
		{
		}
	}

	public bool rSSUMVwCcOB(BeamGroupModelV2 beamGroupModelV2_1)
	{
		try
		{
			if (beamGroupModelV2_1 != null && beamGroupModelV2_1.Spans != null && beamGroupModelV2_1.Spans.Count != 0)
			{
				List<RebarSetModel> list = new List<RebarSetModel>();
				List<BeamStructuralStirrupModel> list2 = new List<BeamStructuralStirrupModel>();
				HashSet<string> hashSet = new HashSet<string>();
				bool flag = false;
				BeamDetailingSettingsStorage.BeamConfigData JhKZoNsFqh7 = null;
				for (int i = 0; i < beamGroupModelV2_1.Spans.Count; i++)
				{
					BeamSpanModelV2 beamSpanModelV22 = beamGroupModelV2_1.Spans[i];
					string text = beamSpanModelV22.BeamElement?.UniqueId;
					if (string.IsNullOrEmpty(text) || hashSet.Contains(text))
					{
						continue;
					}
					string string_ = mNlUMTOR0Q2(beamGroupModelV2_1);
					BeamDetailingSettingsStorage.BeamConfigData avcZoTmfnYX = BeamDetailingSettingsStorage.A57sxcSqFhc(beamSpanModelV22.BeamElement, text, beamGroupModelV2_1.Name, beamGroupModelV2_1.Spans?.Select((BeamSpanModelV2 s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)), string_);
					if (avcZoTmfnYX == null)
					{
						continue;
					}
					flag = true;
					hashSet.Add(text);
					if (JhKZoNsFqh7 == null)
					{
						JhKZoNsFqh7 = avcZoTmfnYX;
					}
					if (avcZoTmfnYX.RebarInRevitSpace)
					{
						if (avcZoTmfnYX.RebarSets != null)
						{
							foreach (RebarSetModel rebarSet in avcZoTmfnYX.RebarSets)
							{
								RebarSetModel rebarSetModel = SdAUMsm97s0(rebarSet);
								xLMUMUYMIHQ(rebarSetModel);
								if (rebarSetModel.StartSupportIndex >= 0 && rebarSetModel.EndSupportIndex <= beamGroupModelV2_1.Spans.Count)
								{
									list.Add(rebarSetModel);
								}
							}
						}
						if (avcZoTmfnYX.StructuralStirrups != null)
						{
							foreach (BeamStructuralStirrupModel structuralStirrup in avcZoTmfnYX.StructuralStirrups)
							{
								BeamStructuralStirrupModel beamStructuralStirrupModel = DdhUMHGQikN(structuralStirrup);
								n33UMLbxQwi(beamStructuralStirrupModel);
								if (beamStructuralStirrupModel.SpanIndex >= 0 && beamStructuralStirrupModel.SpanIndex < beamGroupModelV2_1.Spans.Count)
								{
									list2.Add(beamStructuralStirrupModel);
								}
							}
						}
						if (avcZoTmfnYX.SpanCount == beamGroupModelV2_1.Spans.Count)
						{
							break;
						}
						continue;
					}
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					bool flag2 = false;
					double num = 0.0;
					double num2 = 0.0;
					if (avcZoTmfnYX.Spans != null && avcZoTmfnYX.Spans.Count > 0 && beamGroupModelV2_1.Spans != null && beamGroupModelV2_1.Spans.Count > 0)
					{
						BeamDetailingSettingsStorage.SpanConfigData spanConfigData = avcZoTmfnYX.Spans.FirstOrDefault((BeamDetailingSettingsStorage.SpanConfigData s) => s.Index == 0) ?? avcZoTmfnYX.Spans[0];
						BeamDetailingSettingsStorage.SpanConfigData spanConfigData2 = avcZoTmfnYX.Spans.FirstOrDefault((BeamDetailingSettingsStorage.SpanConfigData s) => s.Index == avcZoTmfnYX.Spans.Count - 1) ?? avcZoTmfnYX.Spans[avcZoTmfnYX.Spans.Count - 1];
						double num3 = (spanConfigData.X1 + spanConfigData.X2) / 2.0;
						double num4 = (spanConfigData.Y1 + spanConfigData.Y2) / 2.0;
						double num5 = (spanConfigData2.X1 + spanConfigData2.X2) / 2.0;
						double num6 = (spanConfigData2.Y1 + spanConfigData2.Y2) / 2.0;
						double num7 = num5 - num3;
						double num8 = num6 - num4;
						BeamSpanModelV2 beamSpanModelV23 = beamGroupModelV2_1.Spans[0];
						BeamSpanModelV2 beamSpanModelV24 = beamGroupModelV2_1.Spans[beamGroupModelV2_1.Spans.Count - 1];
						double num9 = (beamSpanModelV23.StartPoint.X + beamSpanModelV23.EndPoint.X) / 2.0 * 0.3048;
						double num10 = (beamSpanModelV23.StartPoint.Y + beamSpanModelV23.EndPoint.Y) / 2.0 * 0.3048;
						double num11 = (beamSpanModelV24.StartPoint.X + beamSpanModelV24.EndPoint.X) / 2.0 * 0.3048;
						double num12 = (beamSpanModelV24.StartPoint.Y + beamSpanModelV24.EndPoint.Y) / 2.0 * 0.3048;
						double num13 = num11 - num9;
						double num14 = num12 - num10;
						if (!(num7 * num13 + num8 * num14 >= 0.0))
						{
							flag2 = true;
						}
						double num15 = beamSpanModelV23.StartPoint.X * 0.3048;
						double num16 = beamSpanModelV23.StartPoint.Y * 0.3048;
						if (flag2)
						{
							num = num15 - spanConfigData2.X2;
							num2 = num16 - spanConfigData2.Y2;
						}
						else
						{
							num = num15 - spanConfigData.X1;
							num2 = num16 - spanConfigData.Y1;
						}
					}
					if (avcZoTmfnYX.ManualSpanMap == null || avcZoTmfnYX.ManualSpanMap.Count <= 0)
					{
						if (avcZoTmfnYX.Spans != null)
						{
							foreach (BeamDetailingSettingsStorage.SpanConfigData span in avcZoTmfnYX.Spans)
							{
								if (span.X1 == 0.0 && span.Y1 == 0.0 && span.X2 == 0.0 && span.Y2 == 0.0)
								{
									continue;
								}
								for (int num17 = 0; num17 < beamGroupModelV2_1.Spans.Count; num17++)
								{
									BeamSpanModelV2 beamSpanModelV25 = beamGroupModelV2_1.Spans[num17];
									double num18 = beamSpanModelV25.StartPoint.X * 0.3048;
									double num19 = beamSpanModelV25.StartPoint.Y * 0.3048;
									double num20 = beamSpanModelV25.EndPoint.X * 0.3048;
									double num21 = beamSpanModelV25.EndPoint.Y * 0.3048;
									double num22 = span.X1 + num;
									double num23 = span.Y1 + num2;
									double num24 = span.X2 + num;
									double num25 = span.Y2 + num2;
									double num26 = Math.Sqrt(Math.Pow(num18 - num22, 2.0) + Math.Pow(num19 - num23, 2.0));
									double num27 = Math.Sqrt(Math.Pow(num20 - num24, 2.0) + Math.Pow(num21 - num25, 2.0));
									double num28 = Math.Sqrt(Math.Pow(num18 - num24, 2.0) + Math.Pow(num19 - num25, 2.0));
									double num29 = Math.Sqrt(Math.Pow(num20 - num22, 2.0) + Math.Pow(num21 - num23, 2.0));
									if ((!(num26 >= 0.8) && num27 < 0.8) || (!(num28 >= 0.8) && num29 < 0.8))
									{
										dictionary[span.Index] = num17;
										break;
									}
								}
							}
						}
					}
					else
					{
						foreach (KeyValuePair<int, int> item in avcZoTmfnYX.ManualSpanMap)
						{
							dictionary[item.Key] = item.Value;
						}
					}
					if (avcZoTmfnYX.Spans != null)
					{
						foreach (BeamDetailingSettingsStorage.SpanConfigData span2 in avcZoTmfnYX.Spans)
						{
							if (!dictionary.ContainsKey(span2.Index))
							{
								int num30 = (flag2 ? (beamGroupModelV2_1.Spans.Count - 1 - span2.Index) : (i + span2.Index));
								if (num30 >= 0 && num30 < beamGroupModelV2_1.Spans.Count)
								{
									dictionary[span2.Index] = num30;
								}
							}
						}
					}
					if (avcZoTmfnYX.RebarSets != null)
					{
						foreach (RebarSetModel rebarSet2 in avcZoTmfnYX.RebarSets)
						{
							RebarSetModel rebarSetModel2 = SdAUMsm97s0(rebarSet2);
							xLMUMUYMIHQ(rebarSetModel2);
							int num31 = -1;
							int num32 = -1;
							if (rebarSet2.Type != BeamRebarType.BottomAdd)
							{
								if (!flag2)
								{
									if (rebarSet2.StartSupportIndex == 0)
									{
										if (dictionary.TryGetValue(0, out var value))
										{
											num31 = value;
										}
									}
									else
									{
										int key = rebarSet2.StartSupportIndex - 1;
										if (dictionary.TryGetValue(key, out var value2))
										{
											num31 = value2 + 1;
										}
									}
									int value4;
									if (rebarSet2.EndSupportIndex != 0)
									{
										int key2 = rebarSet2.EndSupportIndex - 1;
										if (dictionary.TryGetValue(key2, out var value3))
										{
											num32 = value3 + 1;
										}
									}
									else if (dictionary.TryGetValue(0, out value4))
									{
										num32 = value4;
									}
								}
								else
								{
									int value6;
									if (rebarSet2.StartSupportIndex != 0)
									{
										int key3 = rebarSet2.StartSupportIndex - 1;
										if (dictionary.TryGetValue(key3, out var value5))
										{
											num31 = value5;
										}
									}
									else if (dictionary.TryGetValue(0, out value6))
									{
										num31 = value6 + 1;
									}
									int value8;
									if (rebarSet2.EndSupportIndex != 0)
									{
										int key4 = rebarSet2.EndSupportIndex - 1;
										if (dictionary.TryGetValue(key4, out var value7))
										{
											num32 = value7;
										}
									}
									else if (dictionary.TryGetValue(0, out value8))
									{
										num32 = value8 + 1;
									}
									rebarSetModel2.AnchorLeft = rebarSet2.AnchorRight;
									rebarSetModel2.AnchorRight = rebarSet2.AnchorLeft;
									rebarSetModel2.AnchorXLeft = rebarSet2.AnchorXRight;
									rebarSetModel2.AnchorXRight = rebarSet2.AnchorXLeft;
									rebarSetModel2.SelectedHookStart = rebarSet2.SelectedHookEnd;
									rebarSetModel2.SelectedHookEnd = rebarSet2.SelectedHookStart;
									rebarSetModel2.SelectedHookStartName = rebarSet2.SelectedHookEndName;
									rebarSetModel2.SelectedHookEndName = rebarSet2.SelectedHookStartName;
								}
							}
							else
							{
								if (dictionary.TryGetValue(rebarSet2.StartSupportIndex, out var value9))
								{
									num31 = value9;
								}
								int num33 = rebarSet2.EndSupportIndex - 1;
								if (num33 < rebarSet2.StartSupportIndex)
								{
									num33 = rebarSet2.StartSupportIndex;
								}
								if (dictionary.TryGetValue(num33, out var value10))
								{
									num32 = value10 + 1;
								}
								if (flag2)
								{
									rebarSetModel2.AnchorLeft = rebarSet2.AnchorRight;
									rebarSetModel2.AnchorRight = rebarSet2.AnchorLeft;
									rebarSetModel2.AnchorXLeft = rebarSet2.AnchorXRight;
									rebarSetModel2.AnchorXRight = rebarSet2.AnchorXLeft;
									rebarSetModel2.SelectedHookStart = rebarSet2.SelectedHookEnd;
									rebarSetModel2.SelectedHookEnd = rebarSet2.SelectedHookStart;
									rebarSetModel2.SelectedHookStartName = rebarSet2.SelectedHookEndName;
									rebarSetModel2.SelectedHookEndName = rebarSet2.SelectedHookStartName;
								}
							}
							if (num31 > num32)
							{
								int num34 = num31;
								num31 = num32;
								num32 = num34;
							}
							if (num31 < 0 || num32 > beamGroupModelV2_1.Spans.Count || num31 > num32)
							{
								rebarSetModel2.StartSupportIndex = i + rebarSet2.StartSupportIndex;
								rebarSetModel2.EndSupportIndex = i + rebarSet2.EndSupportIndex;
								if (rebarSetModel2.StartSupportIndex >= 0 && rebarSetModel2.EndSupportIndex <= beamGroupModelV2_1.Spans.Count)
								{
									list.Add(rebarSetModel2);
								}
							}
							else
							{
								rebarSetModel2.StartSupportIndex = num31;
								rebarSetModel2.EndSupportIndex = num32;
								list.Add(rebarSetModel2);
							}
						}
					}
					if (avcZoTmfnYX.StructuralStirrups != null)
					{
						foreach (BeamStructuralStirrupModel structuralStirrup2 in avcZoTmfnYX.StructuralStirrups)
						{
							BeamStructuralStirrupModel beamStructuralStirrupModel2 = DdhUMHGQikN(structuralStirrup2);
							n33UMLbxQwi(beamStructuralStirrupModel2);
							if (dictionary.TryGetValue(structuralStirrup2.SpanIndex, out var value11))
							{
								beamStructuralStirrupModel2.SpanIndex = value11;
								list2.Add(beamStructuralStirrupModel2);
								continue;
							}
							beamStructuralStirrupModel2.SpanIndex = i + structuralStirrup2.SpanIndex;
							if (beamStructuralStirrupModel2.SpanIndex >= 0 && beamStructuralStirrupModel2.SpanIndex < beamGroupModelV2_1.Spans.Count)
							{
								list2.Add(beamStructuralStirrupModel2);
							}
						}
					}
					if (avcZoTmfnYX.SpanCount == beamGroupModelV2_1.Spans.Count)
					{
						break;
					}
				}
				if (flag)
				{
					beamGroupModelV2_1.RebarSets.Clear();
					foreach (RebarSetModel item2 in list)
					{
						beamGroupModelV2_1.RebarSets.Add(item2);
					}
					beamGroupModelV2_1.StructuralStirrupList.Clear();
					foreach (BeamStructuralStirrupModel item3 in list2)
					{
						beamGroupModelV2_1.StructuralStirrupList.Add(item3);
					}
					if (beamGroupModelV2_1 == A1qUmoeWtJt && JhKZoNsFqh7 != null)
					{
						int num35 = ((JhKZoNsFqh7.SideBarLayers >= 0) ? JhKZoNsFqh7.SideBarLayers : 0);
						List<RebarSetModel> list3 = list.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList();
						if (list3.Count > 0)
						{
							int num36 = list3.Select((RebarSetModel x) => x.LayerIndex).DefaultIfEmpty(1).Max();
							if (num35 <= 0 || num36 > num35)
							{
								num35 = num36;
							}
						}
						SideBarMinHeight = ((JhKZoNsFqh7.SideBarMinHeight <= 0.0) ? 450.0 : JhKZoNsFqh7.SideBarMinHeight);
						SideBarDiameter = ((JhKZoNsFqh7.SideBarDiameter <= 0) ? 12 : JhKZoNsFqh7.SideBarDiameter);
						SideBarLayers = num35;
						SideBarAnchor = ((JhKZoNsFqh7.SideBarAnchor <= 0.0) ? 200.0 : JhKZoNsFqh7.SideBarAnchor);
						SideBarContinuous = JhKZoNsFqh7.SideBarContinuous;
						SideBarTieDiameter = ((!string.IsNullOrEmpty(JhKZoNsFqh7.SideBarTieDiameter)) ? JhKZoNsFqh7.SideBarTieDiameter : "D8");
						SideBarTieSpacing = ((JhKZoNsFqh7.SideBarTieSpacing <= 0.0) ? 300.0 : JhKZoNsFqh7.SideBarTieSpacing);
						if (!string.IsNullOrEmpty(JhKZoNsFqh7.SideBarTieSelectedHook))
						{
							RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == JhKZoNsFqh7.SideBarTieSelectedHook);
							if (rebarHookType != null)
							{
								SideBarTieSelectedHook = rebarHookType;
							}
						}
					}
					return true;
				}
				return false;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private string hwVUMn1oTwy(BeamGroupModelV2 beamGroupModelV2_1)
	{
		if (beamGroupModelV2_1?.Spans == null || beamGroupModelV2_1.Spans.Count == 0)
		{
			return null;
		}
		return beamGroupModelV2_1.Spans[0].BeamElement?.UniqueId;
	}

	private RebarSetModel SdAUMsm97s0(RebarSetModel rebarSetModel_0)
	{
		return new RebarSetModel
		{
			Type = rebarSetModel_0.Type,
			Diameter = rebarSetModel_0.Diameter,
			Quantity = rebarSetModel_0.Quantity,
			LayerIndex = rebarSetModel_0.LayerIndex,
			StartSupportIndex = rebarSetModel_0.StartSupportIndex,
			EndSupportIndex = rebarSetModel_0.EndSupportIndex,
			AnchorLeft = rebarSetModel_0.AnchorLeft,
			AnchorRight = rebarSetModel_0.AnchorRight,
			AnchorXLeft = rebarSetModel_0.AnchorXLeft,
			AnchorXRight = rebarSetModel_0.AnchorXRight,
			IsAutoAnchor = rebarSetModel_0.IsAutoAnchor,
			SpacingSupport = rebarSetModel_0.SpacingSupport,
			SpacingCenter = rebarSetModel_0.SpacingCenter,
			StirrupDist = rebarSetModel_0.StirrupDist,
			SectionIndex = rebarSetModel_0.SectionIndex,
			SelectedShape = rebarSetModel_0.SelectedShape,
			SelectedHookStart = rebarSetModel_0.SelectedHookStart,
			SelectedHookEnd = rebarSetModel_0.SelectedHookEnd,
			SelectedShapeName = (rebarSetModel_0.SelectedShapeName ?? rebarSetModel_0.SelectedShape?.Name),
			SelectedHookStartName = (rebarSetModel_0.SelectedHookStartName ?? rebarSetModel_0.SelectedHookStart?.Name),
			SelectedHookEndName = (rebarSetModel_0.SelectedHookEndName ?? rebarSetModel_0.SelectedHookEnd?.Name),
			ExpansionMode = rebarSetModel_0.ExpansionMode,
			ShapeType = rebarSetModel_0.ShapeType,
			StirrupWidthOffset = rebarSetModel_0.StirrupWidthOffset
		};
	}

	private BeamStructuralStirrupModel DdhUMHGQikN(BeamStructuralStirrupModel beamStructuralStirrupModel_2)
	{
		BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel
		{
			SpanIndex = beamStructuralStirrupModel_2.SpanIndex,
			Diameter = beamStructuralStirrupModel_2.Diameter,
			DistributionType = beamStructuralStirrupModel_2.DistributionType,
			SpacingSupport = beamStructuralStirrupModel_2.SpacingSupport,
			SpacingCenter = beamStructuralStirrupModel_2.SpacingCenter,
			SelectedHook = beamStructuralStirrupModel_2.SelectedHook,
			SelectedHookName = (beamStructuralStirrupModel_2.SelectedHookName ?? beamStructuralStirrupModel_2.SelectedHook?.Name),
			HDiameter = beamStructuralStirrupModel_2.HDiameter,
			HSpacing = beamStructuralStirrupModel_2.HSpacing,
			HSelectedHook = beamStructuralStirrupModel_2.HSelectedHook,
			HSelectedHookName = (beamStructuralStirrupModel_2.HSelectedHookName ?? beamStructuralStirrupModel_2.HSelectedHook?.Name),
			UseClosedStirrup = beamStructuralStirrupModel_2.UseClosedStirrup,
			VerticalIndicesString = beamStructuralStirrupModel_2.VerticalIndicesString,
			HorizontalIndicesString = beamStructuralStirrupModel_2.HorizontalIndicesString
		};
		if (beamStructuralStirrupModel_2.DefinedPairs != null)
		{
			foreach (Tuple<int, int> definedPair in beamStructuralStirrupModel_2.DefinedPairs)
			{
				beamStructuralStirrupModel.TogglePair(definedPair.Item1, definedPair.Item2);
			}
		}
		if (beamStructuralStirrupModel_2.VerticalIndicesList != null)
		{
			beamStructuralStirrupModel.VerticalIndicesList = new List<int>(beamStructuralStirrupModel_2.VerticalIndicesList);
		}
		return beamStructuralStirrupModel;
	}

	private void xLMUMUYMIHQ(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null)
		{
			return;
		}
		if (rebarSetModel_0.SelectedHookStart == null && !string.IsNullOrEmpty(rebarSetModel_0.SelectedHookStartName))
		{
			rebarSetModel_0.SelectedHookStart = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == rebarSetModel_0.SelectedHookStartName);
		}
		if (rebarSetModel_0.SelectedHookEnd == null && !string.IsNullOrEmpty(rebarSetModel_0.SelectedHookEndName))
		{
			rebarSetModel_0.SelectedHookEnd = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == rebarSetModel_0.SelectedHookEndName);
		}
		if (rebarSetModel_0.SelectedShape == null && !string.IsNullOrEmpty(rebarSetModel_0.SelectedShapeName))
		{
			rebarSetModel_0.SelectedShape = AllRebarShapes.FirstOrDefault((RebarShape x) => x.Name == rebarSetModel_0.SelectedShapeName);
		}
	}

	private void n33UMLbxQwi(BeamStructuralStirrupModel beamStructuralStirrupModel_2)
	{
		if (beamStructuralStirrupModel_2 == null)
		{
			return;
		}
		if (beamStructuralStirrupModel_2.SelectedHook == null && !string.IsNullOrEmpty(beamStructuralStirrupModel_2.SelectedHookName))
		{
			beamStructuralStirrupModel_2.SelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == beamStructuralStirrupModel_2.SelectedHookName) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == beamStructuralStirrupModel_2.SelectedHookName);
		}
		if (beamStructuralStirrupModel_2.HSelectedHook == null && !string.IsNullOrEmpty(beamStructuralStirrupModel_2.HSelectedHookName))
		{
			beamStructuralStirrupModel_2.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == beamStructuralStirrupModel_2.HSelectedHookName) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == beamStructuralStirrupModel_2.HSelectedHookName);
		}
	}

	public void w9TUMCwg9Vv(Rebar rebar_0)
	{
		if (rebar_0 != null)
		{
			OnRUx80jCa4.Add(rebar_0);
		}
	}

	public void uICUMiXHoRl(string string_25 = "")
	{
		OnPropertyChanged(string_25);
	}

	private void LoadRebarData()
	{
		if (hGhUxgniLsZ == null)
		{
			return;
		}
		List<RebarShape> list = (from RebarShape x in new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(RebarShape))
			orderby x.Name
			select x).ToList();
		AllRebarShapes.Clear();
		foreach (RebarShape item in list)
		{
			AllRebarShapes.Add(item);
		}
		List<RebarHookType> list2 = (from RebarHookType x in new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(RebarHookType))
			orderby x.Name
			select x).ToList();
		AllHookTypes.Clear();
		StirrupHookTypes.Clear();
		foreach (RebarHookType item2 in list2)
		{
			AllHookTypes.Add(item2);
			if (item2.Name.Contains("Stirrup"))
			{
				StirrupHookTypes.Add(item2);
			}
		}
		if (StirrupHookTypes.Count == 0)
		{
			foreach (RebarHookType allHookType in AllHookTypes)
			{
				StirrupHookTypes.Add(allHookType);
			}
		}
		RebarParameterList.Clear();
		HashSet<string> iARZowDqvrJ = new HashSet<string>();
		dENU9Os58D7("HT_REBAR_DIRECTION");
		dENU9Os58D7("Comments");
		dENU9Os58D7("Mark");
		dENU9Os58D7("Partition");
		dENU9Os58D7("Image");
		try
		{
			DefinitionBindingMapIterator definitionBindingMapIterator = hGhUxgniLsZ.ParameterBindings.ForwardIterator();
			while (definitionBindingMapIterator.MoveNext())
			{
				if (!(definitionBindingMapIterator.Current is InstanceBinding instanceBinding))
				{
					continue;
				}
				bool flag = false;
				foreach (Category category in instanceBinding.Categories)
				{
					if (category.Id.bqynAg4Pog4() == -2009000)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					dENU9Os58D7(definitionBindingMapIterator.Key.Name);
				}
			}
		}
		catch
		{
		}
		try
		{
			Rebar rebar = new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(Rebar)).Cast<Rebar>().FirstOrDefault();
			if (rebar == null)
			{
				return;
			}
			foreach (Parameter parameter in rebar.Parameters)
			{
				if (!parameter.IsReadOnly && (parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer || parameter.StorageType == StorageType.Double))
				{
					dENU9Os58D7(parameter.Definition.Name);
				}
			}
		}
		catch
		{
		}
		void dENU9Os58D7(string string_25)
		{
			if (!string.IsNullOrEmpty(string_25) && !iARZowDqvrJ.Contains(string_25))
			{
				RebarParameterList.Add(string_25);
				iARZowDqvrJ.Add(string_25);
			}
		}
	}

	private void RefreshRebarList()
	{
		RebarList.Clear();
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		foreach (RebarSetModel item in jM4UxEaMSmm.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type == R9UUmUTD2t1).ToList())
		{
			RebarList.Add(item);
		}
	}

	public void TjAUMeqVrS0(BeamSpanTreeItemV2 beamSpanTreeItemV2_0)
	{
		if (beamSpanTreeItemV2_0 != null)
		{
			BeamGroupModelV2 beamGroupModelV2 = jM4UxEaMSmm.BeamGroups.FirstOrDefault((BeamGroupModelV2 g) => g.Index == beamSpanTreeItemV2_0.GroupIndex);
			if (beamGroupModelV2 != null && beamGroupModelV2 != A1qUmoeWtJt)
			{
				SelectedGroup = beamGroupModelV2;
			}
			string text = $"Span {beamSpanTreeItemV2_0.SpanIndex + 1}";
			if (SectionViews.Contains(text) && SelectedSectionView != text)
			{
				SelectedSectionView = text;
			}
			else
			{
				FbRUlitQF4q();
			}
		}
	}

	private void EnsureStructuralStirrupHooksForGroup(BeamGroupModelV2 group)
	{
		if (group == null || group.Spans == null)
		{
			return;
		}
		if (group.StructuralStirrupList == null)
		{
			group.StructuralStirrupList = new ObservableCollection<BeamStructuralStirrupModel>();
		}
		object obj = SelectedClosedStirrupHook;
		if (obj == null)
		{
			BeamStructuralStirrupModel? beamStructuralStirrupModel = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SelectedHook != null);
			if (beamStructuralStirrupModel == null)
			{
				obj = null;
			}
			else
			{
				obj = beamStructuralStirrupModel.SelectedHook;
				if (obj != null)
				{
					goto IL_0099;
				}
			}
			obj = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		goto IL_0099;
		IL_0099:
		RebarHookType rebarHookType = (RebarHookType)obj;
		object obj2 = SelectedOpenStirrupHook;
		if (obj2 == null)
		{
			BeamStructuralStirrupModel? beamStructuralStirrupModel2 = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.HSelectedHook != null);
			if (beamStructuralStirrupModel2 != null)
			{
				obj2 = beamStructuralStirrupModel2.HSelectedHook;
				if (obj2 != null)
				{
					goto IL_0100;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		goto IL_0100;
		IL_0126:
		object obj3;
		string diameter = (string)obj3;
		BeamStructuralStirrupModel? beamStructuralStirrupModel3 = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => !string.IsNullOrEmpty(s.HDiameter));
		object obj4;
		if (beamStructuralStirrupModel3 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = beamStructuralStirrupModel3.HDiameter;
			if (obj4 != null)
			{
				goto IL_014d;
			}
		}
		obj4 = "D8";
		goto IL_014d;
		IL_0100:
		RebarHookType rebarHookType2 = (RebarHookType)obj2;
		BeamStructuralStirrupModel? beamStructuralStirrupModel4 = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => !string.IsNullOrEmpty(s.Diameter));
		if (beamStructuralStirrupModel4 == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = beamStructuralStirrupModel4.Diameter;
			if (obj3 != null)
			{
				goto IL_0126;
			}
		}
		obj3 = "D8";
		goto IL_0126;
		IL_014d:
		string hDiameter = (string)obj4;
		double hSpacing = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.HSpacing > 0.0)?.HSpacing ?? 300.0;
		foreach (BeamStructuralStirrupModel structuralStirrup in group.StructuralStirrupList)
		{
			if (structuralStirrup.SelectedHook == null)
			{
				structuralStirrup.SelectedHook = ((!structuralStirrup.UseClosedStirrup) ? rebarHookType2 : rebarHookType);
			}
			if (structuralStirrup.HSelectedHook == null)
			{
				structuralStirrup.HSelectedHook = rebarHookType2;
			}
			if (string.IsNullOrEmpty(structuralStirrup.Diameter))
			{
				structuralStirrup.Diameter = diameter;
			}
			if (string.IsNullOrEmpty(structuralStirrup.HDiameter))
			{
				structuralStirrup.HDiameter = hDiameter;
			}
			if (structuralStirrup.HSpacing <= 0.0)
			{
				structuralStirrup.HSpacing = hSpacing;
			}
		}
	}

	private void qB3UMlsyVCS(BeamGroupModelV2 beamGroupModelV2_1, BeamGroupModelV2 beamGroupModelV2_2 = null)
	{
		if (beamGroupModelV2_1 == null)
		{
			return;
		}
		if (beamGroupModelV2_1.HostElement != null)
		{
			BeamDetailingSettingsStorage.InMemoryConfigs.Remove(beamGroupModelV2_1.HostElement.UniqueId);
		}
		if (beamGroupModelV2_1.Spans != null)
		{
			foreach (BeamSpanModelV2 span in beamGroupModelV2_1.Spans)
			{
				if (span.BeamElement != null)
				{
					BeamDetailingSettingsStorage.InMemoryConfigs.Remove(span.BeamElement.UniqueId);
				}
			}
		}
		BeamPointValueCache.Clear();
		if (beamGroupModelV2_2 != null)
		{
			SaveGroupConfig(beamGroupModelV2_2, isCurrentActive: true);
		}
		jM4UxEaMSmm.Spans = beamGroupModelV2_1.Spans;
		jM4UxEaMSmm.BeamWidth = beamGroupModelV2_1.BeamWidth;
		jM4UxEaMSmm.BeamHeight = beamGroupModelV2_1.BeamHeight;
		jM4UxEaMSmm.Cover = beamGroupModelV2_1.Cover;
		jM4UxEaMSmm.SupportLabels = beamGroupModelV2_1.SupportLabels;
		jM4UxEaMSmm.RebarSets = beamGroupModelV2_1.RebarSets;
		jM4UxEaMSmm.StructuralStirrupList = beamGroupModelV2_1.StructuralStirrupList;
		jM4UxEaMSmm.SecondaryBeams = beamGroupModelV2_1.SecondaryBeams;
		jM4UxEaMSmm.HostElement = beamGroupModelV2_1.HostElement;
		jM4UxEaMSmm.HostMark = beamGroupModelV2_1.Name;
		bool flag = false;
		string text = mNlUMTOR0Q2(beamGroupModelV2_1);
		if (!string.IsNullOrEmpty(text) && Directory.Exists(text) && LvFUexITFLE(beamGroupModelV2_1, text) && TryLoadFromConfigFolder(beamGroupModelV2_1, null, null, text))
		{
			flag = true;
		}
		if (!flag && beamGroupModelV2_1.HostElement != null)
		{
			if (rSSUMVwCcOB(beamGroupModelV2_1))
			{
				flag = true;
			}
			else
			{
				BeamDetailingSettingsStorage.BeamConfigData hcyZo5xavIG = BeamDetailingSettingsStorage.A57sxcSqFhc(beamGroupModelV2_1.HostElement, beamGroupModelV2_1.HostElement.UniqueId, beamGroupModelV2_1.Name, beamGroupModelV2_1.Spans?.Select((BeamSpanModelV2 s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)), text);
				if (hcyZo5xavIG != null)
				{
					SideBarMinHeight = ((hcyZo5xavIG.SideBarMinHeight <= 0.0) ? 450.0 : hcyZo5xavIG.SideBarMinHeight);
					SideBarDiameter = ((hcyZo5xavIG.SideBarDiameter <= 0) ? 12 : hcyZo5xavIG.SideBarDiameter);
					SideBarLayers = ((hcyZo5xavIG.SideBarLayers >= 0) ? hcyZo5xavIG.SideBarLayers : 0);
					SideBarAnchor = ((hcyZo5xavIG.SideBarAnchor <= 0.0) ? 200.0 : hcyZo5xavIG.SideBarAnchor);
					SideBarContinuous = hcyZo5xavIG.SideBarContinuous;
					SideBarTieDiameter = ((!string.IsNullOrEmpty(hcyZo5xavIG.SideBarTieDiameter)) ? hcyZo5xavIG.SideBarTieDiameter : "D8");
					SideBarTieSpacing = ((hcyZo5xavIG.SideBarTieSpacing <= 0.0) ? 300.0 : hcyZo5xavIG.SideBarTieSpacing);
					if (string.IsNullOrEmpty(hcyZo5xavIG.SideBarTieSelectedHook))
					{
						SideBarTieSelectedHook = StirrupHookTypes.FirstOrDefault();
					}
					else
					{
						RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == hcyZo5xavIG.SideBarTieSelectedHook);
						if (rebarHookType != null)
						{
							SideBarTieSelectedHook = rebarHookType;
						}
					}
					flag = true;
				}
			}
		}
		List<RebarSetModel> list = beamGroupModelV2_1.RebarSets?.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList();
		if (list != null && list.Count > 0)
		{
			int num = list.Select((RebarSetModel x) => x.LayerIndex).DefaultIfEmpty(1).Max();
			if (SideBarLayers <= 0 || num > SideBarLayers)
			{
				SideBarLayers = num;
			}
			RebarSetModel rebarSetModel = list.FirstOrDefault();
			if (rebarSetModel != null)
			{
				if (int.TryParse(rebarSetModel.Diameter.Replace("D", "").Replace("T", "").Replace("F", "")
					.Replace("d", ""), out var result))
				{
					SideBarDiameter = result;
				}
				if (!(rebarSetModel.AnchorLeft <= 0.0))
				{
					SideBarAnchor = (int)rebarSetModel.AnchorLeft;
				}
			}
			flag = true;
		}
		if (!flag)
		{
			SideBarMinHeight = 450.0;
			SideBarDiameter = 12;
			SideBarLayers = 0;
			SideBarAnchor = 200.0;
			SideBarContinuous = true;
			SideBarTieDiameter = "D8";
			SideBarTieSpacing = 300.0;
			SideBarTieSelectedHook = SelectedOpenStirrupHook ?? StirrupHookTypes.FirstOrDefault();
		}
		RecalculateAnchorsForGroup(beamGroupModelV2_1);
		EnsureStructuralStirrupHooksForGroup(beamGroupModelV2_1);
		SelectedStructuralStirrup = beamGroupModelV2_1.StructuralStirrupList?.FirstOrDefault();
		gkVUlA4fg0L();
		aQWUMQ4mvC1();
		SupportLabels.Clear();
		foreach (string supportLabel in beamGroupModelV2_1.SupportLabels)
		{
			SupportLabels.Add(supportLabel);
		}
		PopulateSupportDisplayList();
		SpanNumbers.Clear();
		SpanLabels.Clear();
		SectionViews.Clear();
		for (int num2 = 0; num2 < beamGroupModelV2_1.Spans.Count; num2++)
		{
			SpanNumbers.Add(num2 + 1);
			SpanLabels.Add($"Span {num2 + 1}");
			SectionViews.Add($"Span {num2 + 1}");
		}
		if (SectionViews.Count > 0)
		{
			SelectedSectionView = SectionViews[0];
		}
		RefreshRebarList();
		if (RebarList.Count <= 0)
		{
			CurrentRebarSet = null;
		}
		else
		{
			CurrentRebarSet = RebarList[0];
		}
		RebarSetModel rebarSetModel2 = beamGroupModelV2_1.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain && r.LayerIndex <= 1);
		if (rebarSetModel2 != null)
		{
			if (int.TryParse(rebarSetModel2.Diameter.Replace("D", "").Replace("d", "").Replace("T", "")
				.Replace("F", "")
				.Trim(), out var result2) && result2 > 0)
			{
				caZUjVf8BvP = result2;
				OnPropertyChanged("TopMainDiameter");
			}
			if (rebarSetModel2.Quantity > 0)
			{
				P9XUmzk9MZt = rebarSetModel2.Quantity;
				OnPropertyChanged("TopMainQuantity");
			}
		}
		RebarSetModel rebarSetModel3 = beamGroupModelV2_1.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain && r.LayerIndex <= 1);
		if (rebarSetModel3 != null)
		{
			if (int.TryParse(rebarSetModel3.Diameter.Replace("D", "").Replace("d", "").Replace("T", "")
				.Replace("F", "")
				.Trim(), out var result3) && result3 > 0)
			{
				XCxUjsOsSmY = result3;
				OnPropertyChanged("BottomMainDiameter");
			}
			if (rebarSetModel3.Quantity > 0)
			{
				tlrUjn3kB3B = rebarSetModel3.Quantity;
				OnPropertyChanged("BottomMainQuantity");
			}
		}
		UpdateCanvas();
		FitViewRequested?.Invoke();
		PopulateBeamListItems();
		try
		{
			if (yNEUxawihVN != null && beamGroupModelV2_1.BeamElementIds != null && beamGroupModelV2_1.BeamElementIds.Count > 0)
			{
				yNEUxawihVN.Selection.SetElementIds(beamGroupModelV2_1.BeamElementIds);
				yNEUxawihVN.RefreshActiveView();
			}
		}
		catch
		{
		}
		OnPropertyChanged("SupportLabels");
		OnPropertyChanged("SpanNumbers");
	}

	private void SaveGroupConfig(BeamGroupModelV2 group, bool isCurrentActive = false)
	{
		if (group == null || group.HostElement == null)
		{
			return;
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamConfig_Debug.txt");
		File.AppendAllText(path, $"{DateTime.Now:HH:mm:ss} SaveGroupConfig: {group.Name}, RebarCount={group.RebarSets?.Count ?? 0}, Folder={ConfigFolderPath}\n");
		Dictionary<int, int> dictionary = null;
		try
		{
			string text = mNlUMTOR0Q2(group);
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData = BeamDetailingSettingsStorage.A57sxcSqFhc(group.HostElement, group.HostElement.UniqueId, group.Name, group.Spans?.Select((BeamSpanModelV2 s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)), text);
			if (beamConfigData != null && beamConfigData.ManualSpanMap != null)
			{
				dictionary = beamConfigData.ManualSpanMap;
			}
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData2 = new BeamDetailingSettingsStorage.BeamConfigData
			{
				BeamMark = group.Name,
				SpanCount = group.Spans.Count,
				Spans = group.Spans.Select((BeamSpanModelV2 s) => new BeamDetailingSettingsStorage.SpanConfigData
				{
					Index = s.Index,
					Length = s.Length,
					Width = s.Width,
					Height = s.Height,
					LeftSupportWidth = s.LeftSupportWidth,
					RightSupportWidth = s.RightSupportWidth,
					LeftSupportHeight = s.LeftSupportHeight,
					RightSupportHeight = s.RightSupportHeight,
					X1 = ((s.StartPoint == null) ? 0.0 : (s.StartPoint.X * 0.3048)),
					Y1 = ((s.StartPoint == null) ? 0.0 : (s.StartPoint.Y * 0.3048)),
					X2 = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.X * 0.3048)),
					Y2 = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.Y * 0.3048))
				}).ToList(),
				RebarSets = group.RebarSets.ToList(),
				StructuralStirrups = group.StructuralStirrupList.ToList(),
				RebarInRevitSpace = true,
				SecondaryBeams = ((group.SecondaryBeams != null) ? new List<SecondaryBeamInfo>(group.SecondaryBeams) : new List<SecondaryBeamInfo>()),
				MergedSupportParams = ((group.MergedSupportParams != null) ? new List<double>(group.MergedSupportParams) : new List<double>())
			};
			if (dictionary != null)
			{
				beamConfigData2.ManualSpanMap = dictionary;
			}
			int num = group.RebarSets?.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).Select((RebarSetModel x) => x.LayerIndex).DefaultIfEmpty(0)
				.Max() ?? 0;
			RebarSetModel rebarSetModel = group.RebarSets?.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.SideBar);
			object obj;
			if (isCurrentActive || group == A1qUmoeWtJt)
			{
				beamConfigData2.SideBarMinHeight = SideBarMinHeight;
				beamConfigData2.SideBarDiameter = SideBarDiameter;
				beamConfigData2.SideBarLayers = ((SideBarLayers <= 0) ? num : SideBarLayers);
				beamConfigData2.SideBarAnchor = SideBarAnchor;
				beamConfigData2.SideBarContinuous = SideBarContinuous;
				beamConfigData2.SideBarTieDiameter = SideBarTieDiameter;
				beamConfigData2.SideBarTieSpacing = SideBarTieSpacing;
				RebarHookType sideBarTieSelectedHook = SideBarTieSelectedHook;
				if (sideBarTieSelectedHook != null)
				{
					obj = sideBarTieSelectedHook.Name;
					if (obj != null)
					{
						goto IL_0230;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_0230;
			}
			if (beamConfigData == null)
			{
				beamConfigData2.SideBarMinHeight = 450.0;
				beamConfigData2.SideBarDiameter = 12;
				beamConfigData2.SideBarLayers = num;
				beamConfigData2.SideBarAnchor = 200.0;
				beamConfigData2.SideBarContinuous = true;
				beamConfigData2.SideBarTieDiameter = "D8";
				beamConfigData2.SideBarTieSpacing = 300.0;
				beamConfigData2.SideBarTieSelectedHook = "";
			}
			else
			{
				beamConfigData2.SideBarMinHeight = beamConfigData.SideBarMinHeight;
				beamConfigData2.SideBarDiameter = beamConfigData.SideBarDiameter;
				beamConfigData2.SideBarLayers = ((beamConfigData.SideBarLayers <= 0) ? num : beamConfigData.SideBarLayers);
				beamConfigData2.SideBarAnchor = beamConfigData.SideBarAnchor;
				beamConfigData2.SideBarContinuous = beamConfigData.SideBarContinuous;
				beamConfigData2.SideBarTieDiameter = beamConfigData.SideBarTieDiameter;
				beamConfigData2.SideBarTieSpacing = beamConfigData.SideBarTieSpacing;
				beamConfigData2.SideBarTieSelectedHook = beamConfigData.SideBarTieSelectedHook;
			}
			goto IL_0235;
			IL_02a6:
			object obj2;
			List<Element> list = (List<Element>)obj2;
			if (list.Count == 0 && group.HostElement != null)
			{
				list.Add(group.HostElement);
			}
			BeamDetailingSettingsStorage.kkesxjE0p9R(group.HostElement.UniqueId, beamConfigData2, group.Name, text, list);
			File.AppendAllText(path, $"{DateTime.Now:HH:mm:ss} -> SaveGroupConfig completed to folder {text}\n");
			return;
			IL_0235:
			if (rebarSetModel != null)
			{
				if (!(beamConfigData2.SideBarAnchor > 0.0) && rebarSetModel.AnchorLeft > 0.0)
				{
					beamConfigData2.SideBarAnchor = rebarSetModel.AnchorLeft;
				}
				if (beamConfigData2.SideBarDiameter <= 0 && int.TryParse(rebarSetModel.Diameter.Replace("D", "").Replace("T", "").Replace("F", "")
					.Replace("d", ""), out var result))
				{
					beamConfigData2.SideBarDiameter = result;
				}
			}
			List<BeamSpanModelV2> spans = group.Spans;
			if (spans != null)
			{
				obj2 = (from s in spans
					select s.BeamElement into e
					where e != null
					select e).ToList();
				if (obj2 != null)
				{
					goto IL_02a6;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = new List<Element>();
			goto IL_02a6;
			IL_0230:
			beamConfigData2.SideBarTieSelectedHook = (string)obj;
			goto IL_0235;
		}
		catch (Exception)
		{
		}
	}

	private string DuZUMMIjDch(string string_25)
	{
		if (!string.IsNullOrEmpty(string_25))
		{
			List<string> values = (from p in string_25.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
				select Regex.Replace(p.Trim(), "\\.\\d+$", "")).Distinct().ToList();
			string text = string.Join(", ", values);
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char c in invalidFileNameChars)
			{
				text = text.Replace(c.ToString(), "");
			}
			return text.Trim();
		}
		return "Beam";
	}

	private void eVaUM9DYLme(BeamGroupModelV2 beamGroupModelV2_1, Dictionary<int, int> dictionary_0 = null)
	{
		if (beamGroupModelV2_1 == null || string.IsNullOrEmpty(ConfigFolderPath))
		{
			return;
		}
		try
		{
			try
			{
				string[] files = Directory.GetFiles(ConfigFolderPath, "*" + beamGroupModelV2_1.HostElement.UniqueId + "*");
				foreach (string path in files)
				{
					if (File.Exists(path))
					{
						File.Delete(path);
					}
				}
			}
			catch
			{
			}
			string text = DuZUMMIjDch(beamGroupModelV2_1.Name);
			string path2 = ((!string.IsNullOrEmpty(text) && !string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase)) ? (text + ".beamcfg") : (text + "_" + beamGroupModelV2_1.HostElement.UniqueId + ".beamcfg"));
			string path3 = Path.Combine(ConfigFolderPath, path2);
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			if (beamGroupModelV2_1.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in beamGroupModelV2_1.RebarSets)
				{
					list.Add(new Dictionary<string, object>
					{
						["Type"] = rebarSet.Type.ToString(),
						["Diameter"] = rebarSet.Diameter ?? "",
						["Quantity"] = rebarSet.Quantity,
						["LayerIndex"] = rebarSet.LayerIndex,
						["StartSupportIndex"] = rebarSet.StartSupportIndex,
						["EndSupportIndex"] = rebarSet.EndSupportIndex,
						["AnchorLeft"] = rebarSet.AnchorLeft,
						["AnchorRight"] = rebarSet.AnchorRight,
						["AnchorXLeft"] = rebarSet.AnchorXLeft,
						["AnchorXRight"] = rebarSet.AnchorXRight,
						["SpacingSupport"] = rebarSet.SpacingSupport,
						["SpacingCenter"] = rebarSet.SpacingCenter,
						["StirrupDist"] = rebarSet.StirrupDist.ToString(),
						["SectionIndex"] = rebarSet.SectionIndex ?? ""
					});
				}
			}
			List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
			if (beamGroupModelV2_1.StructuralStirrupList != null)
			{
				using IEnumerator<BeamStructuralStirrupModel> enumerator2 = beamGroupModelV2_1.StructuralStirrupList.GetEnumerator();
				Dictionary<string, object> dictionary;
				object obj4;
				BeamStructuralStirrupModel current2;
				for (; enumerator2.MoveNext(); dictionary["HSelectedHook"] = obj4, dictionary["UseClosedStirrup"] = current2.UseClosedStirrup, dictionary["VerticalIndicesString"] = current2.VerticalIndicesString ?? "", dictionary["HorizontalIndicesString"] = current2.HorizontalIndicesString ?? "", list2.Add(dictionary))
				{
					current2 = enumerator2.Current;
					List<Tuple<int, int>> definedPairs = current2.DefinedPairs;
					object obj2;
					if (definedPairs != null)
					{
						obj2 = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
						if (obj2 != null)
						{
							goto IL_0466;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = new List<int[]>();
					goto IL_0466;
					IL_0466:
					List<int[]> value = (List<int[]>)obj2;
					dictionary = new Dictionary<string, object>
					{
						["SpanIndex"] = current2.SpanIndex,
						["Diameter"] = current2.Diameter ?? "",
						["SpacingSupport"] = current2.SpacingSupport,
						["SpacingCenter"] = current2.SpacingCenter,
						["DistributionType"] = current2.DistributionType.ToString(),
						["DefinedPairs"] = value,
						["VerticalIndicesList"] = current2.VerticalIndicesList ?? new List<int>(),
						["HorizontalIndicesList"] = current2.HorizontalIndicesList ?? new List<int>(),
						["HDiameter"] = current2.HDiameter ?? "D6",
						["HSpacing"] = current2.HSpacing
					};
					RebarHookType selectedHook = current2.SelectedHook;
					object obj3;
					if (selectedHook != null)
					{
						obj3 = selectedHook.Name;
						if (obj3 != null)
						{
							goto IL_0582;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = current2.SelectedHookName ?? "";
					goto IL_0582;
					IL_0582:
					dictionary["SelectedHook"] = obj3;
					RebarHookType hSelectedHook = current2.HSelectedHook;
					if (hSelectedHook != null)
					{
						obj4 = hSelectedHook.Name;
						if (obj4 != null)
						{
							continue;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = current2.HSelectedHookName ?? "";
				}
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["BeamMark"] = beamGroupModelV2_1.Name ?? "",
				["SpanCount"] = beamGroupModelV2_1.Spans?.Count ?? 0,
				["Spans"] = beamGroupModelV2_1.Spans?.Select((BeamSpanModelV2 s) => new Dictionary<string, object>
				{
					["Index"] = s.Index,
					["Length"] = s.Length,
					["Width"] = s.Width,
					["Height"] = s.Height,
					["LeftSupportWidth"] = s.LeftSupportWidth,
					["RightSupportWidth"] = s.RightSupportWidth,
					["LeftSupportHeight"] = s.LeftSupportHeight,
					["RightSupportHeight"] = s.RightSupportHeight,
					["X1"] = ((s.StartPoint == null) ? 0.0 : (s.StartPoint.X * 0.3048)),
					["Y1"] = ((s.StartPoint == null) ? 0.0 : (s.StartPoint.Y * 0.3048)),
					["X2"] = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.X * 0.3048)),
					["Y2"] = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.Y * 0.3048))
				}).ToList(),
				["BeamWidth"] = beamGroupModelV2_1.BeamWidth,
				["BeamHeight"] = beamGroupModelV2_1.BeamHeight,
				["Cover"] = beamGroupModelV2_1.Cover,
				["RebarSets"] = list,
				["StructuralStirrups"] = list2,
				["SecondaryBeams"] = beamGroupModelV2_1.SecondaryBeams?.Select((SecondaryBeamInfo s) => new { s.CenterParam, s.Width, s.Height, s.Mark }).ToList(),
				["MergedSupportParams"] = beamGroupModelV2_1.MergedSupportParams,
				["RebarInRevitSpace"] = true,
				["ManualSpanMap"] = dictionary_0 ?? new Dictionary<int, int>(),
				["SideBarMinHeight"] = SideBarMinHeight,
				["SideBarDiameter"] = SideBarDiameter,
				["SideBarLayers"] = SideBarLayers,
				["SideBarAnchor"] = SideBarAnchor,
				["SideBarContinuous"] = SideBarContinuous,
				["SideBarTieDiameter"] = SideBarTieDiameter,
				["SideBarTieSpacing"] = SideBarTieSpacing
			});
			File.WriteAllText(path3, contents);
		}
		catch (Exception)
		{
		}
	}

	private bool SNkUMxA9tKB(BeamGroupModelV2 beamGroupModelV2_1)
	{
		if (beamGroupModelV2_1 == null || beamGroupModelV2_1.HostElement == null)
		{
			return false;
		}
		try
		{
			BeamDetailingSettingsStorage.BeamConfigData qlsZo146HEp = BeamDetailingSettingsStorage.A57sxcSqFhc(beamGroupModelV2_1.HostElement, beamGroupModelV2_1.HostElement.UniqueId, beamGroupModelV2_1.Name, beamGroupModelV2_1.Spans?.Select((BeamSpanModelV2 s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
			if (qlsZo146HEp != null)
			{
				bool flag = false;
				if (qlsZo146HEp.MergedSupportParams != null)
				{
					foreach (double mergedSupportParam in qlsZo146HEp.MergedSupportParams)
					{
						if (!beamGroupModelV2_1.MergedSupportParams.Contains(mergedSupportParam))
						{
							beamGroupModelV2_1.MergedSupportParams.Add(mergedSupportParam);
						}
						double num = 0.0;
						int num2 = -1;
						for (int num3 = 0; num3 < beamGroupModelV2_1.Spans.Count; num3++)
						{
							num += beamGroupModelV2_1.Spans[num3].Length / 304.8;
							if (!(Math.Abs(num - mergedSupportParam) >= 0.5))
							{
								num2 = num3 + 1;
								break;
							}
						}
						if (num2 > 0 && num2 < beamGroupModelV2_1.Spans.Count)
						{
							BeamSpanModelV2 beamSpanModelV22 = beamGroupModelV2_1.Spans[num2 - 1];
							BeamSpanModelV2 beamSpanModelV23 = beamGroupModelV2_1.Spans[num2];
							beamSpanModelV22.EndPoint = beamSpanModelV23.EndPoint;
							beamSpanModelV22.Length = (beamSpanModelV22.EndPoint - beamSpanModelV22.StartPoint).GetLength() * 304.8;
							beamSpanModelV22.RightSupportWidth = beamSpanModelV23.RightSupportWidth;
							beamSpanModelV22.RightSupportHeight = beamSpanModelV23.RightSupportHeight;
							beamGroupModelV2_1.Spans.RemoveAt(num2);
							flag = true;
						}
					}
				}
				if (qlsZo146HEp.SecondaryBeams != null)
				{
					foreach (SecondaryBeamInfo WyuZoOagNNX in qlsZo146HEp.SecondaryBeams)
					{
						if (beamGroupModelV2_1.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - WyuZoOagNNX.CenterParam) < 0.1))
						{
							continue;
						}
						double num4 = 0.0;
						int num5 = -1;
						for (int num6 = 0; num6 < beamGroupModelV2_1.Spans.Count; num6++)
						{
							num4 += beamGroupModelV2_1.Spans[num6].Length / 304.8;
							if (!(Math.Abs(num4 - WyuZoOagNNX.CenterParam) >= 0.5))
							{
								num5 = num6 + 1;
								break;
							}
						}
						if (num5 > 0 && num5 < beamGroupModelV2_1.Spans.Count)
						{
							beamGroupModelV2_1.SecondaryBeams.Add(WyuZoOagNNX);
							BeamSpanModelV2 beamSpanModelV24 = beamGroupModelV2_1.Spans[num5 - 1];
							BeamSpanModelV2 beamSpanModelV25 = beamGroupModelV2_1.Spans[num5];
							beamSpanModelV24.EndPoint = beamSpanModelV25.EndPoint;
							beamSpanModelV24.Length = (beamSpanModelV24.EndPoint - beamSpanModelV24.StartPoint).GetLength() * 304.8;
							beamSpanModelV24.RightSupportWidth = beamSpanModelV25.RightSupportWidth;
							beamSpanModelV24.RightSupportHeight = beamSpanModelV25.RightSupportHeight;
							beamGroupModelV2_1.Spans.RemoveAt(num5);
							flag = true;
						}
					}
				}
				if (flag)
				{
					for (int num7 = 0; num7 < beamGroupModelV2_1.Spans.Count; num7++)
					{
						beamGroupModelV2_1.Spans[num7].Index = num7;
					}
					beamGroupModelV2_1.SupportLabels.Clear();
					for (int num8 = 0; num8 <= beamGroupModelV2_1.Spans.Count; num8++)
					{
						beamGroupModelV2_1.SupportLabels.Add((num8 + 1).ToString());
					}
				}
				beamGroupModelV2_1.RebarSets.Clear();
				if (qlsZo146HEp.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in qlsZo146HEp.RebarSets)
					{
						beamGroupModelV2_1.RebarSets.Add(rebarSet);
					}
				}
				beamGroupModelV2_1.StructuralStirrupList.Clear();
				if (qlsZo146HEp.StructuralStirrups != null)
				{
					foreach (BeamStructuralStirrupModel structuralStirrup in qlsZo146HEp.StructuralStirrups)
					{
						beamGroupModelV2_1.StructuralStirrupList.Add(structuralStirrup);
					}
				}
				if (beamGroupModelV2_1 == A1qUmoeWtJt)
				{
					SideBarMinHeight = ((qlsZo146HEp.SideBarMinHeight <= 0.0) ? 450.0 : qlsZo146HEp.SideBarMinHeight);
					SideBarDiameter = ((qlsZo146HEp.SideBarDiameter <= 0) ? 12 : qlsZo146HEp.SideBarDiameter);
					SideBarLayers = ((qlsZo146HEp.SideBarLayers >= 0) ? qlsZo146HEp.SideBarLayers : 0);
					SideBarAnchor = ((qlsZo146HEp.SideBarAnchor <= 0.0) ? 200.0 : qlsZo146HEp.SideBarAnchor);
					SideBarContinuous = qlsZo146HEp.SideBarContinuous;
					SideBarTieDiameter = (string.IsNullOrEmpty(qlsZo146HEp.SideBarTieDiameter) ? "D8" : qlsZo146HEp.SideBarTieDiameter);
					SideBarTieSpacing = ((qlsZo146HEp.SideBarTieSpacing <= 0.0) ? 300.0 : qlsZo146HEp.SideBarTieSpacing);
					if (string.IsNullOrEmpty(qlsZo146HEp.SideBarTieSelectedHook))
					{
						SideBarTieSelectedHook = StirrupHookTypes.FirstOrDefault();
					}
					else
					{
						RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == qlsZo146HEp.SideBarTieSelectedHook);
						if (rebarHookType != null)
						{
							SideBarTieSelectedHook = rebarHookType;
						}
					}
				}
				return true;
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public void InitializeStoryMappings()
	{
		OpenStoryMappingCommand = new BeamRelayCommand(IOZUMm3O4rJ);
		SelectFolderForStoryCommand = new BeamRelayCommand(WmBUMNbAeEb);
		RefreshLevelsFromRevitCommand = new BeamRelayCommand(dB6UMjl3ZCH);
		hbMUMc7aNPc(hGhUxgniLsZ);
	}

	private void IOZUMm3O4rJ(object object_4)
	{
		try
		{
			hbMUMc7aNPc(hGhUxgniLsZ);
			StoryMappingWindow storyMappingWindow = new StoryMappingWindow(this);
			new WindowInteropHelper(storyMappingWindow).Owner = Process.GetCurrentProcess().MainWindowHandle;
			storyMappingWindow.ShowDialog();
			if (SelectedGroup != null)
			{
				string text = mNlUMTOR0Q2(SelectedGroup);
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					hFsUmA9pcc5 = text;
					OnPropertyChanged("ConfigFolderPath");
					OnPropertyChanged("ConfigFolderDisplay");
				}
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi mo bang map tang: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void dB6UMjl3ZCH(object object_4)
	{
		try
		{
			if (hGhUxgniLsZ == null)
			{
				return;
			}
			List<Level> list = (from Level l in new FilteredElementCollector(hGhUxgniLsZ).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			RevitLevelNames = list.Select((Level l) => l.Name).ToList();
			OnPropertyChanged("RevitLevelNames");
			StoryMappings.Clear();
			foreach (Level item in list)
			{
				StoryMappings.Add(new StoryMapItem
				{
					EtabsStory = item.Name,
					RevitLevelName = item.Name,
					BeamConfigFolderPath = ""
				});
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi lam moi level: " + ex.Message, "HT Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void WmBUMNbAeEb(object object_4)
	{
		if (!(object_4 is StoryMapItem storyMapItem))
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
				if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
				{
					folderBrowserDialog.SelectedPath = ConfigFolderPath;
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

	public void hbMUMc7aNPc(Document document_1)
	{
		if (document_1 == null)
		{
			return;
		}
		List<Level> list = (from Level l in new FilteredElementCollector(document_1).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		RevitLevelNames = list.Select((Level l) => l.Name).ToList();
		OnPropertyChanged("RevitLevelNames");
		List<StoryMapItem> source = BeamDetailingSettingsStorage.xrasxCF7ngf().StoryMappings ?? new List<StoryMapItem>();
		StoryMappings.Clear();
		foreach (Level item in list)
		{
			string fxHZogvdjZf = item.Name?.Trim().Normalize(NormalizationForm.FormC);
			StoryMapItem storyMapItem = source.FirstOrDefault((StoryMapItem sm) => string.Equals(sm.RevitLevelName?.Trim().Normalize(NormalizationForm.FormC), fxHZogvdjZf, StringComparison.OrdinalIgnoreCase) || string.Equals(sm.EtabsStory?.Trim().Normalize(NormalizationForm.FormC), fxHZogvdjZf, StringComparison.OrdinalIgnoreCase));
			if (storyMapItem != null)
			{
				StoryMappings.Add(new StoryMapItem
				{
					EtabsStory = ((!string.IsNullOrEmpty(storyMapItem.EtabsStory)) ? storyMapItem.EtabsStory : item.Name),
					RevitLevelName = item.Name,
					BeamConfigFolderPath = (storyMapItem.BeamConfigFolderPath ?? "")
				});
			}
			else
			{
				StoryMappings.Add(new StoryMapItem
				{
					EtabsStory = item.Name,
					RevitLevelName = item.Name,
					BeamConfigFolderPath = ""
				});
			}
		}
	}

	public string mNlUMTOR0Q2(BeamGroupModelV2 beamGroupModelV2_1)
	{
		if (beamGroupModelV2_1 == null)
		{
			return ConfigFolderPath;
		}
		try
		{
			string levelName = beamGroupModelV2_1.LevelName;
			if (!string.IsNullOrEmpty(levelName))
			{
				string fG9ZoKMoV1r = levelName.Trim().Normalize(NormalizationForm.FormC);
				StoryMapItem storyMapItem = StoryMappings.FirstOrDefault((StoryMapItem m) => string.Equals(m.RevitLevelName?.Trim().Normalize(NormalizationForm.FormC), fG9ZoKMoV1r, StringComparison.OrdinalIgnoreCase) || string.Equals(m.EtabsStory?.Trim().Normalize(NormalizationForm.FormC), fG9ZoKMoV1r, StringComparison.OrdinalIgnoreCase));
				if (storyMapItem != null && !string.IsNullOrEmpty(storyMapItem.BeamConfigFolderPath) && Directory.Exists(storyMapItem.BeamConfigFolderPath))
				{
					return storyMapItem.BeamConfigFolderPath;
				}
			}
		}
		catch
		{
		}
		return ConfigFolderPath;
	}

	private double mqZUM3Ehi3L(int int_14)
	{
		if (jM4UxEaMSmm.Spans.Count != 0)
		{
			if (int_14 != 0)
			{
				int num = int_14 - 1;
				if (num < 0 || num >= jM4UxEaMSmm.Spans.Count)
				{
					return jM4UxEaMSmm.Spans.Last().RightSupportWidth;
				}
				return jM4UxEaMSmm.Spans[num].RightSupportWidth;
			}
			return jM4UxEaMSmm.Spans[0].LeftSupportWidth;
		}
		return 300.0;
	}

	private double eJJUMZpmbIE(int int_14)
	{
		if (jM4UxEaMSmm.Spans.Count != 0)
		{
			if (int_14 != 0)
			{
				int num = int_14 - 1;
				if (num < 0 || num >= jM4UxEaMSmm.Spans.Count)
				{
					return jM4UxEaMSmm.Spans.Last().RightSupportHeight;
				}
				return jM4UxEaMSmm.Spans[num].RightSupportHeight;
			}
			return jM4UxEaMSmm.Spans[0].LeftSupportHeight;
		}
		return 0.0;
	}

	private void cbgUMP2jFuU()
	{
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		double num = ((SupportReinforcementDivisor <= 0.0) ? 5.0 : SupportReinforcementDivisor);
		int num2 = jM4UxEaMSmm.Spans.Count + 1;
		using (StreamWriter streamWriter = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "TopAdd_Debug.log"), append: false))
		{
			streamWriter.WriteLine($"=== RecalculateTopAddReinforcement: divisor={num}, numSupports={num2} ===");
			streamWriter.WriteLine($"SupportReinforcementDivisor (L/n setting) = {SupportReinforcementDivisor}");
			foreach (RebarSetModel item in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopAdd))
			{
				int startSupportIndex = item.StartSupportIndex;
				if (startSupportIndex >= 0 && startSupportIndex <= jM4UxEaMSmm.Spans.Count)
				{
					double num3 = 0.0;
					double num4 = 0.0;
					double num5 = 0.0;
					double num6 = 0.0;
					if (startSupportIndex == 0)
					{
						BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[0];
						num6 = Math.Max(0.0, beamSpanModelV22.Length - beamSpanModelV22.LeftSupportWidth / 2.0 - beamSpanModelV22.RightSupportWidth / 2.0);
						num4 = Math.Round(num6 / num / 50.0) * 50.0;
					}
					else if (startSupportIndex != num2 - 1)
					{
						BeamSpanModelV2 beamSpanModelV23 = jM4UxEaMSmm.Spans[startSupportIndex - 1];
						BeamSpanModelV2 beamSpanModelV24 = jM4UxEaMSmm.Spans[startSupportIndex];
						num5 = Math.Max(0.0, beamSpanModelV23.Length - beamSpanModelV23.LeftSupportWidth / 2.0 - beamSpanModelV23.RightSupportWidth / 2.0);
						num6 = Math.Max(0.0, beamSpanModelV24.Length - beamSpanModelV24.LeftSupportWidth / 2.0 - beamSpanModelV24.RightSupportWidth / 2.0);
						num3 = Math.Round(num5 / num / 50.0) * 50.0;
						num4 = Math.Round(num6 / num / 50.0) * 50.0;
					}
					else
					{
						BeamSpanModelV2 beamSpanModelV25 = jM4UxEaMSmm.Spans[startSupportIndex - 1];
						num5 = Math.Max(0.0, beamSpanModelV25.Length - beamSpanModelV25.LeftSupportWidth / 2.0 - beamSpanModelV25.RightSupportWidth / 2.0);
						num3 = Math.Round(num5 / num / 50.0) * 50.0;
					}
					streamWriter.WriteLine($"TopAdd supIdx={startSupportIndex}: spanLenLeft={num5:F0}, spanLenRight={num6:F0}, extendLeft={num3:F0}, extendRight={num4:F0}");
					item.AnchorLeft = num3;
					item.AnchorRight = num4;
					streamWriter.WriteLine($"TopAdd supIdx={startSupportIndex} BEFORE RecalculateAnchorage: AnchorLeft={item.AnchorLeft:F0}, AnchorRight={item.AnchorRight:F0}");
					RecalculateAnchorage(item);
					streamWriter.WriteLine($"TopAdd supIdx={startSupportIndex} AFTER RecalculateAnchorage: AnchorLeft={item.AnchorLeft:F0}, AnchorRight={item.AnchorRight:F0}, AnchorXLeft={item.AnchorXLeft:F0}, AnchorXRight={item.AnchorXRight:F0}");
					streamWriter.WriteLine("---");
				}
			}
		}
		RefreshRebarList();
	}

	private void n70UMRAHWk9()
	{
		if (jM4UxEaMSmm == null)
		{
			return;
		}
		double num = ((MidspanReinforcementDivisor <= 0.0) ? 5.0 : MidspanReinforcementDivisor);
		foreach (RebarSetModel item in jM4UxEaMSmm.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd))
		{
			int startSupportIndex = item.StartSupportIndex;
			if (startSupportIndex >= 0 && startSupportIndex < jM4UxEaMSmm.Spans.Count)
			{
				BeamSpanModelV2 beamSpanModelV22 = jM4UxEaMSmm.Spans[startSupportIndex];
				double num2 = Math.Max(0.0, beamSpanModelV22.Length - beamSpanModelV22.LeftSupportWidth / 2.0 - beamSpanModelV22.RightSupportWidth / 2.0);
				double anchorRight = (item.AnchorLeft = Math.Round((num2 - 2.0 * (num2 / num)) / 2.0 / 50.0) * 50.0);
				item.AnchorRight = anchorRight;
			}
		}
		RefreshRebarList();
	}

	private void sVJUMJHbV7U(object sender, PropertyChangedEventArgs e)
	{
		if (SelectedRebarSets != null && SelectedRebarSets.Count > 1 && CurrentRebarSet != null && SelectedRebarSets.Contains(CurrentRebarSet))
		{
			foreach (object selectedRebarSet in SelectedRebarSets)
			{
				if (selectedRebarSet is RebarSetModel rebarSetModel && rebarSetModel != CurrentRebarSet)
				{
					if (e.PropertyName == "Diameter")
					{
						rebarSetModel.Diameter = CurrentRebarSet.Diameter;
					}
					if (e.PropertyName == "Quantity")
					{
						rebarSetModel.Quantity = CurrentRebarSet.Quantity;
					}
					if (e.PropertyName == "SpacingSupport")
					{
						rebarSetModel.SpacingSupport = CurrentRebarSet.SpacingSupport;
					}
					if (e.PropertyName == "SpacingCenter")
					{
						rebarSetModel.SpacingCenter = CurrentRebarSet.SpacingCenter;
					}
				}
			}
		}
		if (e.PropertyName == "StartSupportIndex" && CurrentRebarSet != null && (CurrentRebarSet.Type == BeamRebarType.BottomAdd || CurrentRebarSet.Type == BeamRebarType.TopAdd || CurrentRebarSet.Type == BeamRebarType.Stirrup) && CurrentRebarSet.EndSupportIndex != CurrentRebarSet.StartSupportIndex + 1)
		{
			CurrentRebarSet.EndSupportIndex = CurrentRebarSet.StartSupportIndex + 1;
		}
		if (e.PropertyName == "Diameter" || e.PropertyName.Contains("SupportIndex") || e.PropertyName == "Type" || e.PropertyName == "IsAutoAnchor")
		{
			RecalculateAnchorage(CurrentRebarSet);
			if (CurrentRebarSet == null || CurrentRebarSet.Type != BeamRebarType.TopAdd)
			{
				if (CurrentRebarSet != null && CurrentRebarSet.Type == BeamRebarType.BottomAdd)
				{
					n70UMRAHWk9();
				}
			}
			else
			{
				cbgUMP2jFuU();
			}
			if (e.PropertyName == "Diameter")
			{
				RebarSetModel currentRebarSet = CurrentRebarSet;
				if (currentRebarSet != null && currentRebarSet.Type == BeamRebarType.Stirrup)
				{
					fsrUMbJOWq6(CurrentRebarSet);
					OnPropertyChanged("StirrupDiameter");
				}
			}
			if ((e.PropertyName == "Diameter" || e.PropertyName.Contains("SupportIndex") || e.PropertyName == "IsAutoAnchor") && CurrentRebarSet != null)
			{
				OnPropertyChanged("CurrentRebarSet");
			}
		}
		if (e.PropertyName == "SelectedHook" || e.PropertyName == "SelectedHookStart" || e.PropertyName == "SelectedHookEnd")
		{
			RebarSetModel currentRebarSet2 = CurrentRebarSet;
			if (currentRebarSet2 != null && currentRebarSet2.Type == BeamRebarType.Stirrup)
			{
				NVmUMDYrmdH(CurrentRebarSet);
			}
		}
		UpdateCanvas();
	}

	private void NVmUMDYrmdH(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null || jM4UxEaMSmm == null)
		{
			return;
		}
		foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
		{
			if (rebarSet.Type == BeamRebarType.Stirrup && rebarSet != rebarSetModel_0)
			{
				rebarSet.PropertyChanged -= sVJUMJHbV7U;
				rebarSet.SelectedHookStart = rebarSetModel_0.SelectedHookStart;
				rebarSet.SelectedHookEnd = rebarSetModel_0.SelectedHookEnd;
				rebarSet.PropertyChanged += sVJUMJHbV7U;
			}
		}
	}

	private void fsrUMbJOWq6(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null || jM4UxEaMSmm == null)
		{
			return;
		}
		foreach (RebarSetModel rebarSet in jM4UxEaMSmm.RebarSets)
		{
			if (rebarSet.Type == BeamRebarType.Stirrup && rebarSet != rebarSetModel_0)
			{
				rebarSet.PropertyChanged -= sVJUMJHbV7U;
				rebarSet.Diameter = rebarSetModel_0.Diameter;
				rebarSet.PropertyChanged += sVJUMJHbV7U;
			}
		}
	}

	private void RecalculateAnchorage(RebarSetModel rb)
	{
		if (rb == null || jM4UxEaMSmm == null || !rb.IsAutoAnchor || !double.TryParse(rb.Diameter.Replace("D", "").Replace("T", "").Replace("F", ""), out var d))
		{
			return;
		}
		if (rb.Type != BeamRebarType.TopAdd)
		{
			if (rb.Type != BeamRebarType.BottomAdd)
			{
				double num = 30.0;
				bool bool_;
				if (!(bool_ = rb.Type.ToString().Contains("Top")))
				{
					if (rb.Type.ToString().Contains("Bottom"))
					{
						num = BottomAnchorMultiplier;
					}
				}
				else
				{
					num = TopAnchorMultiplier;
				}
				double double_;
				double num2 = (double_ = num * d);
				double double_2 = 0.0;
				U4RU9gpo3vf(ref double_, ref double_2, rb.StartSupportIndex, bool_, ConcreteCover);
				rb.AnchorLeft = double_;
				rb.AnchorXLeft = double_2;
				double double_3 = num2;
				double double_4 = 0.0;
				U4RU9gpo3vf(ref double_3, ref double_4, rb.EndSupportIndex, bool_, ConcreteCover);
				rb.AnchorRight = double_3;
				rb.AnchorXRight = double_4;
			}
			else
			{
				rb.AnchorXLeft = 0.0;
				rb.AnchorXRight = 0.0;
			}
			return;
		}
		double num3 = TopAnchorMultiplier * d;
		if (rb.StartSupportIndex != 0)
		{
			if (rb.StartSupportIndex < jM4UxEaMSmm.Spans.Count)
			{
				rb.AnchorXLeft = 0.0;
				rb.AnchorXRight = 0.0;
				return;
			}
			double double_5 = 0.0;
			double double_6 = num3;
			U4RU9gpo3vf(ref double_6, ref double_5, rb.StartSupportIndex, true, TopAddEdgeOffset);
			rb.AnchorRight += double_6;
			rb.AnchorXLeft = 0.0;
			rb.AnchorXRight = double_5;
		}
		else
		{
			double double_7 = 0.0;
			double double_8 = num3;
			U4RU9gpo3vf(ref double_8, ref double_7, 0, true, TopAddEdgeOffset);
			rb.AnchorLeft += double_8;
			rb.AnchorXLeft = double_7;
			rb.AnchorXRight = 0.0;
		}
		void U4RU9gpo3vf(ref double reference2, ref double reference, int int_14, bool flag2, double num7)
		{
			double num4 = eJJUMZpmbIE(int_14);
			double num5 = mqZUM3Ehi3L(int_14);
			if (num5 >= 10.0)
			{
				double num6 = num5 - num7;
				int num8 = ((jM4UxEaMSmm.Spans == null) ? 2 : (jM4UxEaMSmm.Spans.Count + 1));
				bool flag = int_14 == 0 || int_14 >= num8 - 1;
				if (!(!flag2 & flag) || !ForceBottomBendHook || num5 < 10.0)
				{
					if (num4 <= 0.0)
					{
						if (!flag2 && AnchorAtBeamHeight)
						{
							reference = 0.0;
							reference2 = num6;
						}
						else if (flag2 && AnchorAtBeamHeight)
						{
							double num9 = jM4UxEaMSmm.BeamHeight;
							if (int_14 >= jM4UxEaMSmm.Spans.Count)
							{
								if (int_14 > 0)
								{
									num9 = jM4UxEaMSmm.Spans[int_14 - 1].Height;
								}
							}
							else
							{
								num9 = jM4UxEaMSmm.Spans[int_14].Height;
							}
							double num10 = num9 - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * d;
							if (!(num10 >= MinBendLength))
							{
								num10 = MinBendLength;
							}
							reference = Math.Round(num10);
							reference2 = num6 + reference;
						}
						else
						{
							double num11 = reference2;
							double num12 = num11 - num6;
							if (num12 > 0.0)
							{
								double num13 = Math.Round(num12);
								reference = ((num13 >= MinBendLength) ? num13 : MinBendLength);
								reference2 = num6 + reference;
							}
							else
							{
								reference = 0.0;
								reference2 = num11;
							}
						}
					}
					else
					{
						double num14 = num4 - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * d;
						if (!(num14 >= MinBendLength))
						{
							num14 = MinBendLength;
						}
						if (flag2)
						{
							if (AnchorAtBeamHeight)
							{
								reference = Math.Round(num14);
								reference2 = num6 + reference;
							}
							else
							{
								double num15 = reference2;
								double num16 = num15 - num6;
								if (num16 > 0.0)
								{
									if (!(num16 <= num14))
									{
										num16 = num14;
									}
									if (!(num16 >= MinBendLength))
									{
										num16 = MinBendLength;
									}
									if (num16 > num14)
									{
										num16 = num14;
									}
									reference = Math.Round(num16);
									reference2 = num6 + reference;
								}
								else
								{
									reference = 0.0;
									reference2 = num15;
								}
							}
						}
						else if (AnchorAtBeamHeight)
						{
							reference = 0.0;
							reference2 = num6;
						}
						else
						{
							double num17 = reference2;
							double num18 = num17 - num6;
							if (num18 > 0.0)
							{
								if (num18 > num14)
								{
									num18 = num14;
								}
								if (!(num18 >= MinBendLength))
								{
									num18 = MinBendLength;
								}
								if (!(num18 <= num14))
								{
									num18 = num14;
								}
								reference = Math.Round(num18);
								reference2 = num6 + reference;
							}
							else
							{
								reference = 0.0;
								reference2 = num17;
							}
						}
					}
				}
				else
				{
					reference = ((BottomBendLength <= 0.0) ? 200.0 : BottomBendLength);
					reference2 = num6 + reference;
				}
			}
			else if (flag2)
			{
				double num19 = jM4UxEaMSmm.BeamHeight;
				if (int_14 < jM4UxEaMSmm.Spans.Count)
				{
					num19 = jM4UxEaMSmm.Spans[int_14].Height;
				}
				else if (int_14 > 0)
				{
					num19 = jM4UxEaMSmm.Spans[int_14 - 1].Height;
				}
				double num20 = num19 - 2.0 * ConcreteCover - 2.0 * StirrupDiameter - 2.0 * d;
				if (!(num20 >= MinBendLength))
				{
					num20 = MinBendLength;
				}
				reference = Math.Round(num20);
				reference2 = 0.0;
			}
			else
			{
				reference = 0.0;
				reference2 = 0.0;
			}
		}
	}

	private void PopulateBeamListItems()
	{
		BeamListItems.Clear();
		BeamLevelItems.Clear();
		if (jM4UxEaMSmm?.BeamGroups == null || jM4UxEaMSmm.BeamGroups.Count == 0)
		{
			return;
		}
		foreach (BeamGroupModelV2 beamGroup in jM4UxEaMSmm.BeamGroups)
		{
			string spanInfo = $"{beamGroup.Spans.Count} Span";
			BeamGroupTreeItemV2 beamGroupTreeItemV2 = new BeamGroupTreeItemV2
			{
				ItemType = BeamListItemType.Group,
				GroupIndex = beamGroup.Index,
				DisplayName = ((!string.IsNullOrEmpty(beamGroup.Name)) ? beamGroup.Name : $"Group {beamGroup.Index + 1}"),
				Section = $"{beamGroup.BeamWidth:F0}x{beamGroup.BeamHeight:F0}",
				SpanInfo = spanInfo,
				TopMainInfo = WVbUM6E3qCp(beamGroup.RebarSets, BeamRebarType.TopMain),
				BottomMainInfo = WVbUM6E3qCp(beamGroup.RebarSets, BeamRebarType.BottomMain),
				TopAddInfo = WVbUM6E3qCp(beamGroup.RebarSets, BeamRebarType.TopAdd),
				BottomAddInfo = WVbUM6E3qCp(beamGroup.RebarSets, BeamRebarType.BottomAdd),
				StirrupInfo = rRFUMrYWcY3(beamGroup.RebarSets, beamGroup.StructuralStirrupList),
				SideBarInfo = WVbUM6E3qCp(beamGroup.RebarSets, BeamRebarType.SideBar)
			};
			beamGroupTreeItemV2.SpanItems.Clear();
			for (int i = 0; i < beamGroup.Spans.Count; i++)
			{
				BeamSpanModelV2 beamSpanModelV22 = beamGroup.Spans[i];
				string text = beamSpanModelV22.Mark ?? "";
				BeamSpanTreeItemV2 item = new BeamSpanTreeItemV2
				{
					SpanIndex = i,
					GroupIndex = beamGroup.Index,
					DisplayName = $"Span {i + 1}" + ((!string.IsNullOrEmpty(text)) ? (" (" + text + ")") : ""),
					Section = $"{beamSpanModelV22.Width:F0}x{beamSpanModelV22.Height:F0}",
					Length = $"L:{beamSpanModelV22.Length:F0}",
					TopMainInfo = CFUUMvDWSf8(beamGroup.RebarSets, BeamRebarType.TopMain, i),
					BottomMainInfo = CFUUMvDWSf8(beamGroup.RebarSets, BeamRebarType.BottomMain, i),
					TopAddInfo = pFbUMBrHDoC(beamGroup.RebarSets, BeamRebarType.TopAdd, i),
					BottomAddInfo = pFbUMBrHDoC(beamGroup.RebarSets, BeamRebarType.BottomAdd, i),
					StirrupInfo = o0EUMGKRddD(beamGroup.RebarSets, i),
					StructuralStirrupInfo = DYOUMhW9g4P(beamGroup.StructuralStirrupList, i),
					SideBarInfo = CFUUMvDWSf8(beamGroup.RebarSets, BeamRebarType.SideBar, i)
				};
				beamGroupTreeItemV2.SpanItems.Add(item);
			}
			BeamListItems.Add(beamGroupTreeItemV2);
			string text2 = JW8Ul5r0cVv(beamGroup);
			bool flag = true;
			if (text2 == "1S2C" && !Filter1Span2Col)
			{
				flag = false;
			}
			else if (!(text2 == "1S2B") || Filter1Span2Beam)
			{
				if (text2 == "MSB" && !FilterMultiBeamOnly)
				{
					flag = false;
				}
				else if (text2 == "MSM" && !FilterMultiMixed)
				{
					flag = false;
				}
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				continue;
			}
			if (!string.IsNullOrEmpty(SearchText))
			{
				bool flag2 = false;
				if (beamGroupTreeItemV2.DisplayName != null && beamGroupTreeItemV2.DisplayName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					foreach (BeamSpanModelV2 span in beamGroup.Spans)
					{
						if ((span.Mark ?? "").IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					continue;
				}
			}
			string Kj1ZoofQdKI = ((!IsGroupByLevel) ? "Tất cả dầm" : beamGroup.LevelName);
			beamGroupTreeItemV2.LevelName = Kj1ZoofQdKI;
			BeamLevelTreeItemV2 beamLevelTreeItemV2 = BeamLevelItems.FirstOrDefault((BeamLevelTreeItemV2 x) => x.LevelName == Kj1ZoofQdKI);
			if (beamLevelTreeItemV2 == null)
			{
				beamLevelTreeItemV2 = new BeamLevelTreeItemV2
				{
					LevelName = Kj1ZoofQdKI
				};
				BeamLevelItems.Add(beamLevelTreeItemV2);
			}
			beamLevelTreeItemV2.BeamGroups.Add(beamGroupTreeItemV2);
		}
		if (IsGroupByLevel)
		{
			_ = BeamLevelItems.Count;
		}
		List<BeamLevelTreeItemV2> list = BeamLevelItems.OrderBy((BeamLevelTreeItemV2 x) => x.LevelName).ToList();
		BeamLevelItems.Clear();
		foreach (BeamLevelTreeItemV2 item2 in list)
		{
			BeamLevelItems.Add(item2);
		}
	}

	private string CFUUMvDWSf8(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1, int int_14)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == beamRebarType_1 && int_14 >= r.StartSupportIndex && int_14 < r.EndSupportIndex).ToList();
			if (list.Count != 0)
			{
				List<string> values = (from x in list
					orderby x.LayerIndex
					select $"{x.Quantity}{x.Diameter.ToLower()}").ToList();
				return string.Join(" + ", values);
			}
			return "";
		}
		return "";
	}

	private string pFbUMBrHDoC(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1, int int_14)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == beamRebarType_1 && r.StartSupportIndex == int_14).ToList();
			if (list.Count != 0)
			{
				List<string> values = (from x in list
					orderby x.LayerIndex
					select $"{x.Quantity}{x.Diameter.ToLower()}").ToList();
				return string.Join(" + ", values);
			}
			return "";
		}
		return "";
	}

	private string o0EUMGKRddD(IEnumerable<RebarSetModel> ienumerable_0, int int_14)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == BeamRebarType.Stirrup && int_14 >= r.StartSupportIndex && int_14 < r.EndSupportIndex).ToList();
			if (list.Count != 0)
			{
				List<string> list2 = new List<string>();
				foreach (RebarSetModel item in list)
				{
					string text = ((item.StirrupDist != StirrupDistributionType.Uniform) ? $"a{item.SpacingSupport}/{item.SpacingCenter}" : $"a{item.SpacingSupport}");
					list2.Add(item.Diameter + text);
				}
				return string.Join("; ", list2.Distinct());
			}
			return "";
		}
		return "";
	}

	private string DYOUMhW9g4P(IEnumerable<BeamStructuralStirrupModel> ienumerable_0, int int_14)
	{
		if (ienumerable_0 != null)
		{
			BeamStructuralStirrupModel beamStructuralStirrupModel = ienumerable_0.FirstOrDefault((BeamStructuralStirrupModel s) =>
			{
				if (s.SpanIndex != int_14)
				{
					return false;
				}
				if ((s.DefinedPairs != null && s.DefinedPairs.Count > 0) || (s.VerticalIndicesList != null && s.VerticalIndicesList.Count > 0) || (s.VerticalClosedRanges != null && s.VerticalClosedRanges.Count > 0))
				{
					return true;
				}
				return s.HorizontalIndicesList != null && s.HorizontalIndicesList.Count > 0;
			});
			if (beamStructuralStirrupModel != null)
			{
				return $"CT:{beamStructuralStirrupModel.Diameter}a{beamStructuralStirrupModel.SpacingSupport}/{beamStructuralStirrupModel.SpacingCenter}";
			}
			return "";
		}
		return "";
	}

	public void PvOUMwpTxa5(BeamGroupTreeItemV2 beamGroupTreeItemV2_1, IEnumerable<RebarSetModel> ienumerable_0, IEnumerable<BeamStructuralStirrupModel> ienumerable_1)
	{
		if (beamGroupTreeItemV2_1 == null)
		{
			return;
		}
		beamGroupTreeItemV2_1.TopMainInfo = WVbUM6E3qCp(ienumerable_0, BeamRebarType.TopMain);
		beamGroupTreeItemV2_1.BottomMainInfo = WVbUM6E3qCp(ienumerable_0, BeamRebarType.BottomMain);
		beamGroupTreeItemV2_1.TopAddInfo = WVbUM6E3qCp(ienumerable_0, BeamRebarType.TopAdd);
		beamGroupTreeItemV2_1.BottomAddInfo = WVbUM6E3qCp(ienumerable_0, BeamRebarType.BottomAdd);
		beamGroupTreeItemV2_1.StirrupInfo = rRFUMrYWcY3(ienumerable_0, ienumerable_1);
		beamGroupTreeItemV2_1.SideBarInfo = WVbUM6E3qCp(ienumerable_0, BeamRebarType.SideBar);
		if (beamGroupTreeItemV2_1.SpanItems != null)
		{
			for (int i = 0; i < beamGroupTreeItemV2_1.SpanItems.Count; i++)
			{
				BeamSpanTreeItemV2 beamSpanTreeItemV2 = beamGroupTreeItemV2_1.SpanItems[i];
				beamSpanTreeItemV2.TopMainInfo = CFUUMvDWSf8(ienumerable_0, BeamRebarType.TopMain, i);
				beamSpanTreeItemV2.BottomMainInfo = CFUUMvDWSf8(ienumerable_0, BeamRebarType.BottomMain, i);
				beamSpanTreeItemV2.TopAddInfo = pFbUMBrHDoC(ienumerable_0, BeamRebarType.TopAdd, i);
				beamSpanTreeItemV2.BottomAddInfo = pFbUMBrHDoC(ienumerable_0, BeamRebarType.BottomAdd, i);
				beamSpanTreeItemV2.StirrupInfo = o0EUMGKRddD(ienumerable_0, i);
				beamSpanTreeItemV2.StructuralStirrupInfo = DYOUMhW9g4P(ienumerable_1, i);
				beamSpanTreeItemV2.SideBarInfo = CFUUMvDWSf8(ienumerable_0, BeamRebarType.SideBar, i);
			}
		}
	}

	private void aQWUMQ4mvC1()
	{
		if (jM4UxEaMSmm != null && BeamListItems.Count != 0)
		{
			int ubuZkH8DH7a = ((A1qUmoeWtJt != null) ? A1qUmoeWtJt.Index : 0);
			BeamGroupTreeItemV2 beamGroupTreeItemV2 = BeamListItems.FirstOrDefault((BeamGroupTreeItemV2 x) => x.GroupIndex == ubuZkH8DH7a);
			if (beamGroupTreeItemV2 != null)
			{
				PvOUMwpTxa5(beamGroupTreeItemV2, jM4UxEaMSmm.RebarSets, jM4UxEaMSmm.StructuralStirrupList);
				beamGroupTreeItemV2.SpanInfo = $"{jM4UxEaMSmm.Spans.Count} Span";
			}
		}
	}

	private string WVbUM6E3qCp(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == beamRebarType_1).ToList();
			if (list.Count != 0)
			{
				List<string> values = (from x in list.Select((RebarSetModel r) => new { r.Quantity, r.Diameter }).Distinct()
					select $"{x.Quantity}{x.Diameter}").ToList();
				return string.Join(" + ", values);
			}
			return "";
		}
		return "";
	}

	private string rRFUMrYWcY3(IEnumerable<RebarSetModel> ienumerable_0, IEnumerable<BeamStructuralStirrupModel> ienumerable_1)
	{
		List<string> list = new List<string>();
		if (ienumerable_0 != null)
		{
			foreach (RebarSetModel item in ienumerable_0.Where((RebarSetModel r) => r.Type == BeamRebarType.Stirrup).ToList())
			{
				string text = ((item.StirrupDist != StirrupDistributionType.Uniform) ? $"a{item.SpacingSupport}/{item.SpacingCenter}" : $"a{item.SpacingSupport}");
				list.Add(item.Diameter + text);
			}
		}
		return string.Join("; ", list.Distinct());
	}

	[CompilerGenerated]
	private void roaUMX4qThL(object object_4)
	{
		B5xUenaTe7w();
	}

	[CompilerGenerated]
	private void hUEUM0rbc0I(object object_4)
	{
		WYdUlYXNcHL();
	}

	[CompilerGenerated]
	private void YHnUM2SsWoT(object object_4)
	{
		spkUldJNRE6();
	}

	[CompilerGenerated]
	private void gX9UMfjB5R5(object object_4)
	{
		zKWUlpDgC1q();
	}

	[CompilerGenerated]
	private void jaLUMIIfi8j(object object_4)
	{
		raBUeHHer02();
	}

	[CompilerGenerated]
	private void pP2UMy7pVjZ(object object_4)
	{
		tPmUeUR0EPe();
	}

	[CompilerGenerated]
	private void GWTUMSa7iIk(object object_4)
	{
		lMYUeLuOXxO();
	}

	[CompilerGenerated]
	private void SsWUMWfchmF(object object_4)
	{
		JMdUei5ycsy();
	}

	[CompilerGenerated]
	private void F2nUM8uo8Ra(object object_4)
	{
		UQHUeedsLu7();
	}

	[CompilerGenerated]
	private void YXpUM575E8o(object object_4)
	{
		Fb0Uely9OJt();
	}

	[CompilerGenerated]
	private void fUQUMuBOsED(object object_4)
	{
		VcVUeMrsD2b();
	}

	[CompilerGenerated]
	private void HXTUM1igtt1(object object_4)
	{
		bh4UeTXH1fU();
	}

	[CompilerGenerated]
	private void Q2BUM7i29uY(object object_4)
	{
		oAOUe3WNHJ4();
	}

	[CompilerGenerated]
	private void eS3UMO3NiuY(object object_4)
	{
		s3DUecd77AO();
	}

	[CompilerGenerated]
	private void x6pUMqZXJXO(object object_4)
	{
		od5UeZWaQsJ();
	}

	[CompilerGenerated]
	private void TRdUMgVLZoL(object object_4)
	{
		B7TUePP4HNS();
	}

	[CompilerGenerated]
	private void gX0UMaKHitS(object object_4)
	{
		kHnUeRp0NSJ();
	}

	[CompilerGenerated]
	private bool fxOUMKAUh5Z(Dictionary<string, object> dictionary_0)
	{
		if (!dictionary_0.ContainsKey("BeamMark"))
		{
			return false;
		}
		return dictionary_0["BeamMark"]?.ToString() == A1qUmoeWtJt.Name;
	}

	[CompilerGenerated]
	private bool xS4UME6yaTE(Dictionary<string, object> dictionary_0)
	{
		if (!dictionary_0.ContainsKey("GroupIndex"))
		{
			return false;
		}
		return Convert.ToInt32(dictionary_0["GroupIndex"]) == A1qUmoeWtJt.Index;
	}

	[CompilerGenerated]
	private void hchUM4TrpYw(object object_4)
	{
		lgBUeJUX7Aw();
	}

	[CompilerGenerated]
	private void m36UMo7XMfi(object object_4)
	{
		GtBUeDOLlfa();
	}

	[CompilerGenerated]
	private bool kNtUMkcQOAr(BeamGroupTreeItemV2 beamGroupTreeItemV2_1)
	{
		if (!beamGroupTreeItemV2_1.IsSelected || beamGroupTreeItemV2_1.ItemType != BeamListItemType.Group)
		{
			return false;
		}
		return beamGroupTreeItemV2_1.GroupIndex != A1qUmoeWtJt.Index;
	}

	[CompilerGenerated]
	private void cmaUMA32ZgO(object object_4)
	{
		DXrUev9mcSQ();
	}

	[CompilerGenerated]
	private void VLNUMFZJoiL(object object_4)
	{
		IE5UeBcxsAt();
	}

	[CompilerGenerated]
	private void gDTUMY8JCKi(object object_4)
	{
		kpuUewxHlQG(object_4);
	}

	[CompilerGenerated]
	private void AVNUMdnqN96(object object_4)
	{
		EYvUe2uKCBb(object_4);
	}

	[CompilerGenerated]
	private void x8CUMptsICd(object object_4)
	{
		EbwUerqHoHG(object_4);
	}

	[CompilerGenerated]
	private void zYDUMtGFTgN(object object_4)
	{
		UluUeQvmrIJ(object_4);
	}

	[CompilerGenerated]
	private void xVbUMzDNKPA(object object_4)
	{
		r6qUe6vQvJH(object_4);
	}

	[CompilerGenerated]
	private void L2AU9V8x3pf(object object_4)
	{
		isXUeXdteuy(object_4);
	}

	[CompilerGenerated]
	private void D5AU9nIe6rM(object object_4)
	{
		HnHUe0S65mJ(object_4);
	}

	[CompilerGenerated]
	private void BSfU9sx354O(object object_4)
	{
		maTUefEgGyO(object_4);
	}

	[CompilerGenerated]
	private void hf4U9H3tk7B(object object_4)
	{
		hURUeIdZkO5(object_4);
	}

	[CompilerGenerated]
	private void ATJU9UZZNWq(object object_4)
	{
		qVoUe4RLbgb(object_4?.ToString());
	}

	[CompilerGenerated]
	private void mAhU9LZeQSi(object object_4)
	{
		R4PUetJD5nq();
	}

	[CompilerGenerated]
	private void WCQU9CB7J9a(object object_4)
	{
		R4PUetJD5nq(object_4);
	}

	[CompilerGenerated]
	private void gI3U9idp8Mv(object object_4)
	{
		EXjUeztp3AW();
	}

	[CompilerGenerated]
	private void IxtU9eIYgZX(object object_4)
	{
		jM4UxEaMSmm.RebarSets.Clear();
		RefreshRebarList();
	}

	[CompilerGenerated]
	private void z9MU9lxlXBm(object object_4)
	{
		PendingAction = "CreateReinforcement";
		ExEvent.Raise();
	}

	[CompilerGenerated]
	private void klPU9MPnox4(object object_4)
	{
		dtoUed7WDHV();
	}

	[CompilerGenerated]
	private void yyAU99pxKIs(object object_4)
	{
		Q0WUlt8pIbX();
	}

	[CompilerGenerated]
	private void dWUU9xdH9Fd(object object_4)
	{
		x7pUeu8wk9y(object_4);
	}

	[CompilerGenerated]
	private void XvDU9mBXCni(object object_4)
	{
		s0YUeKS2w8q(object_4);
	}

	[CompilerGenerated]
	private void NnsU9jvuR16(object object_4)
	{
		PromoteSecondaryToSupport(object_4);
	}

	[CompilerGenerated]
	private void dNqU9NDQItG(object object_4)
	{
		RqLUlO6tD9N("Support");
	}

	[CompilerGenerated]
	private void WQCU9cyEZHG(object object_4)
	{
		RqLUlO6tD9N("Secondary");
	}

	[CompilerGenerated]
	private void ixYU9TlLF4i(object object_4)
	{
		A9HUl8lp0WB();
	}

	[CompilerGenerated]
	private void qTsU93p4dZd(object object_4)
	{
		ExecuteSplitCollinearGroup(object_4);
	}

	[CompilerGenerated]
	private void g3SU9ZVWCS4(object object_4)
	{
		EccUeOA4dEu();
	}

	[CompilerGenerated]
	private void YQ5U9PXGfTr(object object_4)
	{
		Gp7Ue7gHuaN(object_4);
	}

	[CompilerGenerated]
	private void qEWU9RiVRfd(object object_4)
	{
		ConvertSupportsToVirtual(object_4);
	}

	[CompilerGenerated]
	private void sKyU9Jd89SL(object object_4)
	{
		ApplySideBar();
	}

	[CompilerGenerated]
	private void OgOU9D1MLlm(object object_4)
	{
		if (System.Windows.MessageBox.Show("Ban co chac muon xoa all thep side?", "Xac nhan", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			jAZUeA4EgBP();
		}
	}

	[CompilerGenerated]
	private void n0qU9b2JaDo(object object_4)
	{
		TjmUepMD7kv();
	}

	[CompilerGenerated]
	private bool q2yU9v1TQpm(int int_14)
	{
		if (int_14 > 0)
		{
			return int_14 < jM4UxEaMSmm.Spans.Count;
		}
		return false;
	}

	[CompilerGenerated]
	private bool ecfU9BaKuau(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0.Type != BeamRebarType.BottomAdd)
		{
			return false;
		}
		return rebarSetModel_0.StartSupportIndex >= jM4UxEaMSmm.Spans.Count;
	}

	[CompilerGenerated]
	private void aTPU9GDXC1S(object object_4)
	{
		dCKUeF9ylDB();
	}

	[CompilerGenerated]
	private double MCYU9hjSgtk(int int_14)
	{
		return Math.Floor(uVfUxH9rF1k[int_14].X / 130.0);
	}

	[CompilerGenerated]
	private bool gjFU9wCfy9Q(int int_14)
	{
		if (!DsDUxL2MvUs[int_14].Item2)
		{
			return false;
		}
		return DsDUxL2MvUs[int_14].Item3 == 1;
	}

	[CompilerGenerated]
	private double jOfU9QFgnJu(int int_14)
	{
		return Math.Round(uVfUxH9rF1k[int_14].X);
	}

	[CompilerGenerated]
	private double VlLU96qvEK0(int int_14)
	{
		return Math.Round(uVfUxH9rF1k[int_14].Y);
	}

	[CompilerGenerated]
	private double e8BU9rh1nn9(int int_14)
	{
		return uVfUxH9rF1k[int_14].X;
	}

	[CompilerGenerated]
	private double itKU9Xn181l(int int_14)
	{
		return Math.Floor(uVfUxH9rF1k[int_14].X / 130.0);
	}

	[CompilerGenerated]
	private bool y8KU90F5gB3(int int_14)
	{
		if (DsDUxL2MvUs[int_14].Item2)
		{
			return DsDUxL2MvUs[int_14].Item3 == 1;
		}
		return false;
	}

	[CompilerGenerated]
	private double sG1U92DsMWR(int int_14)
	{
		return Math.Round(uVfUxH9rF1k[int_14].X);
	}

	[CompilerGenerated]
	private bool VXhU9f5SmTE(int int_14)
	{
		if (!DsDUxL2MvUs[int_14].Item2)
		{
			return DsDUxL2MvUs[int_14].Item3 == 1;
		}
		return false;
	}

	[CompilerGenerated]
	private double P4QU9I4rT3H(int int_14)
	{
		return Math.Round(uVfUxH9rF1k[int_14].X);
	}

	[CompilerGenerated]
	private double dJxU9yUaYB8(int int_14)
	{
		return Math.Floor(uVfUxH9rF1k[int_14].X / 130.0);
	}

	[CompilerGenerated]
	private double kgDU9SBp4Ad(int int_14)
	{
		return Math.Round(uVfUxH9rF1k[int_14].Y);
	}

	[CompilerGenerated]
	private double wB8U9WFEbvY(int int_14)
	{
		return uVfUxH9rF1k[int_14].X;
	}

	[CompilerGenerated]
	private double DNIU98rLSm4(int int_14)
	{
		return uVfUxH9rF1k[int_14].X;
	}

	[CompilerGenerated]
	private bool rJOU95VsRjo(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0 == CurrentRebarSet;
	}

	[CompilerGenerated]
	private bool rdiU9uAsfq9(Window window_0)
	{
		return window_0.DataContext == this;
	}

	[CompilerGenerated]
	private RebarSetModel vDXU91ggYtH(RebarSetModel rebarSetModel_0)
	{
		return SdAUMsm97s0(rebarSetModel_0);
	}

	[CompilerGenerated]
	private BeamStructuralStirrupModel pC1U97TQXAI(BeamStructuralStirrupModel beamStructuralStirrupModel_2)
	{
		return DdhUMHGQikN(beamStructuralStirrupModel_2);
	}

	[CompilerGenerated]
	private bool fNpU9qtRZnL(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0.Type == R9UUmUTD2t1;
	}

	internal static bool mQ5EijwTXS6NGfokPdfe()
	{
		return mZWOqEwTrUk43mHcotJY == null;
	}
}
