using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using HtStructural.Addin.Views;
using HtStructural.Addin.Features.Rebar.Beam;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class BeamSettingViewModel : ObservableObject
{
	public class XR7FUdZiSiseVBfAeJ2s : ObservableObject
	{
		private bool medZiWLtd8l = true;

		[CompilerGenerated]
		private BeamRebarType GyBZi8IkxDM;

		[CompilerGenerated]
		private string CWkZi5oHGS4;

		private static object FuP7QMXc5xE1RmZUdZuW;

		public bool IsChecked
		{
			get
			{
				return medZiWLtd8l;
			}
			set
			{
				medZiWLtd8l = value;
				OnPropertyChanged("IsChecked");
			}
		}

		public BeamRebarType Type
		{
			[CompilerGenerated]
			get
			{
				return GyBZi8IkxDM;
			}
			[CompilerGenerated]
			set
			{
				GyBZi8IkxDM = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return CWkZi5oHGS4;
			}
			[CompilerGenerated]
			set
			{
				CWkZi5oHGS4 = value;
			}
		}

		internal static bool KDBG4cXcul32UoXBRvnv()
		{
			return FuP7QMXc5xE1RmZUdZuW == null;
		}
	}

	public class EQyHY1ZiuejwlpX50F65
	{
		[CompilerGenerated]
		private int YENZi165ycb;

		[CompilerGenerated]
		private string Uv1Zi7QBeQW;

		[CompilerGenerated]
		private string V5rZiOsRmJx;

		internal static object ClfatRXc7oTwjkkxU0Xv;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return YENZi165ycb;
			}
			[CompilerGenerated]
			set
			{
				YENZi165ycb = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return Uv1Zi7QBeQW;
			}
			[CompilerGenerated]
			set
			{
				Uv1Zi7QBeQW = value;
			}
		}

		public string Section
		{
			[CompilerGenerated]
			get
			{
				return V5rZiOsRmJx;
			}
			[CompilerGenerated]
			set
			{
				V5rZiOsRmJx = value;
			}
		}

		internal static bool mPhsmYXcOhawSvFcCgFa()
		{
			return ClfatRXc7oTwjkkxU0Xv == null;
		}
	}

	public class bQa8hiZiqGXkKydLLLdF
	{
		[CompilerGenerated]
		private SecondaryBeamInfo hZnZigScZYp;

		[CompilerGenerated]
		private string yuNZiabviND;

		[CompilerGenerated]
		private string aeGZiKg3lwe;

		private static object B44GkKXcgrHK0BC3vxoo;

		public SecondaryBeamInfo Reference
		{
			[CompilerGenerated]
			get
			{
				return hZnZigScZYp;
			}
			[CompilerGenerated]
			set
			{
				hZnZigScZYp = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return yuNZiabviND;
			}
			[CompilerGenerated]
			set
			{
				yuNZiabviND = value;
			}
		}

		public string Info
		{
			[CompilerGenerated]
			get
			{
				return aeGZiKg3lwe;
			}
			[CompilerGenerated]
			set
			{
				aeGZiKg3lwe = value;
			}
		}

		internal static bool VdQJH8XcaIrGKG0LSubM()
		{
			return B44GkKXcgrHK0BC3vxoo == null;
		}
	}

	public class rFv2RdZiEbO9PI8dsKtD
	{
		[CompilerGenerated]
		private StirrupDistributionType Qi3Zi490hkn;

		[CompilerGenerated]
		private string zr0ZioYToMD;

		private static object XjbZIwXcE11IKxZjG5oW;

		public StirrupDistributionType Value
		{
			[CompilerGenerated]
			get
			{
				return Qi3Zi490hkn;
			}
			[CompilerGenerated]
			set
			{
				Qi3Zi490hkn = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return zr0ZioYToMD;
			}
			[CompilerGenerated]
			set
			{
				zr0ZioYToMD = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool pTi4WrXc49nZbHcmpCbD()
		{
			return XjbZIwXcE11IKxZjG5oW == null;
		}
	}

	public class AeWSt9ZikmG6GL79daZv
	{
		[CompilerGenerated]
		private BeamStructuralStirrupModel F0GZiAveils;

		[CompilerGenerated]
		private Tuple<int, int> EiEZiFpNQYu;

		[CompilerGenerated]
		private string PXsZiYRTOhI;

		internal static object DwJExaXck2msPg5DHGbr;

		public BeamStructuralStirrupModel ParentModel
		{
			[CompilerGenerated]
			get
			{
				return F0GZiAveils;
			}
			[CompilerGenerated]
			set
			{
				F0GZiAveils = value;
			}
		}

		public Tuple<int, int> Pair
		{
			[CompilerGenerated]
			get
			{
				return EiEZiFpNQYu;
			}
			[CompilerGenerated]
			set
			{
				EiEZiFpNQYu = value;
			}
		}

		public string DisplayText
		{
			[CompilerGenerated]
			get
			{
				return PXsZiYRTOhI;
			}
			[CompilerGenerated]
			set
			{
				PXsZiYRTOhI = value;
			}
		}

		internal static bool UdFFABXcA0CSXt5Qcuoj()
		{
			return DwJExaXck2msPg5DHGbr == null;
		}
	}

	public class WtObZqZidyk3gni3f1EM
	{
		[CompilerGenerated]
		private bool yyJZipmvO6r;

		[CompilerGenerated]
		private string M4PZitatahN;

		private static object bTt97pXcYeqdvHKXqwSi;

		public bool Value
		{
			[CompilerGenerated]
			get
			{
				return yyJZipmvO6r;
			}
			[CompilerGenerated]
			set
			{
				yyJZipmvO6r = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return M4PZitatahN;
			}
			[CompilerGenerated]
			set
			{
				M4PZitatahN = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool hH6CWfXcdRQN96TqyQ4K()
		{
			return bTt97pXcYeqdvHKXqwSi == null;
		}
	}

	private class qL8oS6ZizrfMFwhNcN6w : ISelectionFilter
	{
		internal static object fd4BxEXcttOGCmsvSRuP;

		public bool AllowElement(Element element_0)
		{
			return element_0.Category.Id.bqynAg4Pog4() == -2001320;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool I2VZGEXczcTnYKEZ5Ofm()
		{
			return fd4BxEXcttOGCmsvSRuP == null;
		}
	}

	private object SxxHc4Qm9o9;

	private bool JM4HcoU56Ec;

	private readonly Document f8jHckO8U54;

	private readonly UIDocument ONsHcAYe7FH;

	private BeamDetailingModel rjUHcFxqMRN;

	private bool ixbHcYJhOaI;

	[CompilerGenerated]
	private Action FtkHcdmXagC;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarSetModel> yXyHcp1T19Q = new ObservableCollection<RebarSetModel>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarShape> BXjHctQh1bJ = new ObservableCollection<RebarShape>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> VvXHczuauYx = new ObservableCollection<RebarHookType>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> s1gHTV6qYDj = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> TnRHTndm0xw = new ObservableCollection<RebarHookType>();

	private bool C5aHTsKbRQy = true;

	private bool McJHTHUp1uj = true;

	private bool yC3HTUWvxvY;

	private string R2rHTLrf0sO = "TopMain";

	private BeamRebarType CnkHTCvL5b7;

	private int dxTHTiblDQb = 2;

	private int e4nHTeNZV6s = 16;

	private int W7BHTl7RP34 = 2;

	private int Xr8HTMhTDFj = 16;

	private int o1qHT9o56xE = 2;

	private int FLHHTxJE3ul = 16;

	private int yC9HTmdQnut = 2;

	private int DUjHTjoOJIV = 16;

	[CompilerGenerated]
	private readonly ICommand immHTNAUu2u;

	[CompilerGenerated]
	private readonly ICommand FNMHTc0lddd;

	[CompilerGenerated]
	private readonly ICommand fsWHTTdtt5K;

	[CompilerGenerated]
	private readonly ICommand bEeHT3cwCjh;

	[CompilerGenerated]
	private readonly ICommand TYSHTZsQ9Aq;

	[CompilerGenerated]
	private readonly ICommand PS4HTPF2R7h;

	[CompilerGenerated]
	private readonly ICommand lMvHTR8exAk;

	[CompilerGenerated]
	private readonly ICommand AW4HTJ1lRq6;

	[CompilerGenerated]
	private readonly ICommand EtZHTDBIWOi;

	[CompilerGenerated]
	private readonly ICommand EnVHTbkksM2;

	[CompilerGenerated]
	private readonly ICommand C5HHTveRrip;

	[CompilerGenerated]
	private readonly ICommand KO0HTB4jS7s;

	[CompilerGenerated]
	private readonly ObservableCollection<XR7FUdZiSiseVBfAeJ2s> xwGHTGasMxd = new ObservableCollection<XR7FUdZiSiseVBfAeJ2s>
	{
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.TopMain,
			DisplayName = "Thép chủ trên (Top Main)",
			IsChecked = true
		},
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.BottomMain,
			DisplayName = "Thép chủ dưới (Bottom Main)",
			IsChecked = true
		},
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.TopAdd,
			DisplayName = "Thép gia cường trên (Top Add)",
			IsChecked = true
		},
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.BottomAdd,
			DisplayName = "Thép gia cường dưới (Bottom Add)",
			IsChecked = true
		},
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.Stirrup,
			DisplayName = "Thép đai chính (Stirrup)",
			IsChecked = true
		},
		new XR7FUdZiSiseVBfAeJ2s
		{
			Type = BeamRebarType.SideBar,
			DisplayName = "Thép giá (SideBar)",
			IsChecked = true
		}
	};

	private bool mLaHThcPrCu = true;

	private bool ok3HTwDVGf6 = true;

	private int hL5HTQoUxt9 = 5;

	private double uaDHT6Z3XHM = 50.0;

	private double rA2HTrTa5dR = 50.0;

	private bool AVoHTXMdMbZ = true;

	private double mPPHT04LioQ = 45.0;

	private double OW9HT2IFl2K = 30.0;

	private double NGkHTfP3BvT = 35.0;

	private double NYFHTIMIeTI = 25.0;

	private double CAlHTyFjAZp = 40.0;

	private double cFBHTSHXfcD = 25.0;

	private double H9THTWIBEG6 = 40.0;

	private double A0DHT8Nbk1C = 150.0;

	private bool ScsHT5jUD8R;

	private bool EXNHTuLwkI3;

	private double lApHT1M1pV6 = 200.0;

	private double k5THT7uB7dR = 40.0;

	private double Te2HTOp8isl = 4.0;

	private double IBHHTqS2bRl = 6.0;

	private bool KVPHTgfWiRu;

	private string PaGHTaQd0Su = "X";

	private string IB9HTKNBE2f = "Y";

	private string LodHTELjros = "Other";

	private string wFkHT4nSMBx = "HT_REBAR_DIRECTION";

	private bool VpqHTot0A3R;

	private string pjtHTkR63bx = "Rebar";

	private string gItHTA0juAf = "{Prefix}_{Level}_{Mark}";

	private string oRfHTFskQ4W = "@HT_RebarTag";

	private string XcXHTYp8NWw = "ThepChuTren";

	private string vg1HTdR4OnM = "GiaCuongTrenL1";

	private string FZ7HTpY7huC = "GiaCuongTrenL2";

	private string LcoHTtmDeuf = "GiaCuongTrenL3";

	private string NfXHTzghdjU = "ThepChuDuoi";

	private string CAOH3VyCcvq = "GiaCuongDuoiL1";

	private string o8GH3nadgqH = "GiaCuongDuoiL2";

	private string DCpH3sheVxN = "GiaCuongDuoiL3";

	private string HlpH3HDiJCK = "ThepGia";

	private string X4EH3UE2T1T = "DaiChinh";

	private string YwlH3LAIDy6 = "DaiChinh_CauTao";

	private IList w90H3CdHuyT;

	[CompilerGenerated]
	private ObservableCollection<string> cR3H3igyPoB = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> C3sH3e88cUf = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<EQyHY1ZiuejwlpX50F65> GIvH3lYVKRe = new ObservableCollection<EQyHY1ZiuejwlpX50F65>();

	[CompilerGenerated]
	private readonly ObservableCollection<bQa8hiZiqGXkKydLLLdF> GEGH3MXmbfC = new ObservableCollection<bQa8hiZiqGXkKydLLLdF>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamGroupTreeItem> sDjH390TJUc = new ObservableCollection<BeamGroupTreeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamLevelTreeItem> tdFH3xVheyc = new ObservableCollection<BeamLevelTreeItem>();

	private BeamGroupModel eyfH3m19btJ;

	private BeamGroupTreeItem DjEH3jLfoCs;

	private int HsdH3Np91J1 = -1;

	[CompilerGenerated]
	private ICommand l1HH3cKP7M6;

	[CompilerGenerated]
	private ICommand N54H3TVtfJK;

	[CompilerGenerated]
	private ICommand E1GH33tayZ7;

	[CompilerGenerated]
	private ICommand YaNH3ZQkl2K;

	[CompilerGenerated]
	private readonly List<int> hRBH3PA0CWy = new List<int> { 1, 2, 3 };

	[CompilerGenerated]
	private readonly ObservableCollection<rFv2RdZiEbO9PI8dsKtD> RylH3RkR26E = new ObservableCollection<rFv2RdZiEbO9PI8dsKtD>
	{
		new rFv2RdZiEbO9PI8dsKtD
		{
			Value = StirrupDistributionType.Uniform,
			DisplayName = "Rải đều"
		},
		new rFv2RdZiEbO9PI8dsKtD
		{
			Value = StirrupDistributionType.Files3Zone,
			DisplayName = "Gối - Nhịp - Gối"
		}
	};

	[CompilerGenerated]
	private readonly ObservableCollection<int> SPhH3Jxcpvt = new ObservableCollection<int>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> pxgH3Dbq60S = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> AKtH3bYAq5R = new BeamBulkObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewShapeItem> zhrH3v2yyB5 = new BeamBulkObservableCollection<PreviewShapeItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> yvTH3BGVJB4 = new BeamBulkObservableCollection<PreviewTextItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> T5sH3Gg65iA = new ObservableCollection<string>();

	private string Dg2H3hiS42M;

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewLineItem> DP2H3wSTSiI = new BeamBulkObservableCollection<PreviewLineItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<PreviewTextItem> hjdH3QF4lIp = new BeamBulkObservableCollection<PreviewTextItem>();

	private ObservableCollection<RebarLabelAnchor> ATOH36jk8qS = new ObservableCollection<RebarLabelAnchor>();

	private List<int> JJDH3ru7EqO = new List<int>();

	private List<Tuple<double, bool, int>> CLDH3XOnTcC = new List<Tuple<double, bool, int>>();

	private BeamStructuralStirrupModel kwfH304TEPf;

	private BeamStructuralStirrupModel UINH32o59GF;

	private object DJ3H3fiquEI;

	private bool qPhH3IMmBTM;

	[CompilerGenerated]
	private readonly ObservableCollection<AeWSt9ZikmG6GL79daZv> Iy7H3yIAC8K = new ObservableCollection<AeWSt9ZikmG6GL79daZv>();

	private AeWSt9ZikmG6GL79daZv QyhH3SHtTSI;

	private string eiOH3W2KKOO = string.Empty;

	private bool rhvH38ju3MO = true;

	private bool q0kH353nQ7T = true;

	private bool sFmH3uWONAS = true;

	private bool dsbH31NBwo3 = true;

	private bool yB0H37bF5KT = true;

	[CompilerGenerated]
	private readonly ICommand umHH3OGYlZZ;

	[CompilerGenerated]
	private readonly ICommand N6RH3qX0d1W;

	[CompilerGenerated]
	private readonly ICommand emHH3gKMLRk;

	[CompilerGenerated]
	private readonly ICommand l3oH3aiMH7A;

	[CompilerGenerated]
	private readonly ICommand VpNH3K3K563;

	[CompilerGenerated]
	private readonly ICommand ARqH3ELw8WA;

	[CompilerGenerated]
	private readonly ICommand EB1H34nlma6;

	private bool D5YH3o7guq5;

	private bool oAiH3kRBCGr;

	private bool hTHH3A4yMAN;

	private double zJeH3FCMT0D = 450.0;

	private int HCAH3YbsKyw = 12;

	private int QafH3dYKMop;

	private double uwiH3pubTHu = 200.0;

	private bool OkRH3t45VvQ = true;

	private string q6uH3zbXhiX = "D8";

	private double qL5HZVO82ga = 300.0;

	private RebarHookType MjCHZnocxNn;

	[CompilerGenerated]
	private readonly List<int> BrZHZsfLDEd = new List<int> { 0, 1, 2, 3, 4, 5 };

	[CompilerGenerated]
	private readonly ObservableCollection<WtObZqZidyk3gni3f1EM> YYcHZHsFPNV = new ObservableCollection<WtObZqZidyk3gni3f1EM>
	{
		new WtObZqZidyk3gni3f1EM
		{
			Value = true,
			DisplayName = "Xuyên suốt"
		},
		new WtObZqZidyk3gni3f1EM
		{
			Value = false,
			DisplayName = "Ngắt tại gối"
		}
	};

	private int GQYHZUZgXeN = 1;

	private int qWmHZLufnmc = 1;

	[CompilerGenerated]
	private readonly ObservableCollection<int> CSGHZCNIwZl = new ObservableCollection<int>();

	private List<Rebar> LFYHZiP9bv5 = new List<Rebar>();

	private string LtxHZe468Dg;

	private double KqWHZl3Vl9F = 50.0;

	private double PVnHZMkKn8T = 4.0;

	private double h8tHZ9GYcnU = 50.0;

	private RebarHookType vy2HZxKfmsS;

	private RebarHookType IlXHZmcVyw9;

	private string uxPHZjhdqBf;

	private static object qX113Twm4csIGZVteNKY;

	public RebarSetModel CurrentRebarSet
	{
		get
		{
			return (RebarSetModel)SxxHc4Qm9o9;
		}
		set
		{
			if (value == null && RebarList != null && RebarList.Count > 0)
			{
				return;
			}
			if (SxxHc4Qm9o9 != null)
			{
				((RebarSetModel)SxxHc4Qm9o9).IsSelected = false;
				((ObservableObject)SxxHc4Qm9o9).PropertyChanged -= By1HmXb4DDa;
			}
			SxxHc4Qm9o9 = value;
			if (SxxHc4Qm9o9 != null)
			{
				((RebarSetModel)SxxHc4Qm9o9).IsSelected = true;
				((ObservableObject)SxxHc4Qm9o9).PropertyChanged += By1HmXb4DDa;
				string text = CurrentMode ?? "";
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

	public ICommand ApplySideBarToAllCommand => new BeamRelayCommand((object object_4) =>
	{
		tkjHmdnnvWB();
	});

	public BeamDetailingModel Model => rjUHcFxqMRN;

	public Action FitViewRequested
	{
		[CompilerGenerated]
		get
		{
			return FtkHcdmXagC;
		}
		[CompilerGenerated]
		set
		{
			FtkHcdmXagC = value;
		}
	}

	public ObservableCollection<RebarSetModel> RebarList
	{
		[CompilerGenerated]
		get
		{
			return yXyHcp1T19Q;
		}
	}

	public ObservableCollection<RebarShape> AllRebarShapes
	{
		[CompilerGenerated]
		get
		{
			return BXjHctQh1bJ;
		}
	}

	public ObservableCollection<RebarHookType> AllHookTypes
	{
		[CompilerGenerated]
		get
		{
			return VvXHczuauYx;
		}
	}

	public ObservableCollection<string> RebarParameterList
	{
		[CompilerGenerated]
		get
		{
			return s1gHTV6qYDj;
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return TnRHTndm0xw;
		}
	}

	public bool IsBeamListExpanded
	{
		get
		{
			return C5aHTsKbRQy;
		}
		set
		{
			C5aHTsKbRQy = value;
			OnPropertyChanged("IsBeamListExpanded");
		}
	}

	public bool IsTopTabSelected
	{
		get
		{
			return McJHTHUp1uj;
		}
		set
		{
			if (McJHTHUp1uj != value)
			{
				McJHTHUp1uj = value;
				OnPropertyChanged("IsTopTabSelected");
				if (value && !CurrentMode.Contains("Top"))
				{
					eOGHjXxWFL3("TopMain");
				}
			}
		}
	}

	public bool IsBottomTabSelected
	{
		get
		{
			return yC3HTUWvxvY;
		}
		set
		{
			if (yC3HTUWvxvY != value)
			{
				yC3HTUWvxvY = value;
				OnPropertyChanged("IsBottomTabSelected");
				if (value && !CurrentMode.Contains("Bottom"))
				{
					eOGHjXxWFL3("BottomMain");
				}
			}
		}
	}

	public string CurrentMode
	{
		get
		{
			return R2rHTLrf0sO;
		}
		set
		{
			R2rHTLrf0sO = value;
			OnPropertyChanged("CurrentMode");
		}
	}

	public int TopMainQuantity
	{
		get
		{
			return dxTHTiblDQb;
		}
		set
		{
			dxTHTiblDQb = value;
			OnPropertyChanged("TopMainQuantity");
			if (!ixbHcYJhOaI)
			{
				OciHmySTuCj();
				QqNHmEbdjF1();
			}
		}
	}

	public int TopMainDiameter
	{
		get
		{
			return e4nHTeNZV6s;
		}
		set
		{
			e4nHTeNZV6s = value;
			OnPropertyChanged("TopMainDiameter");
			if (!ixbHcYJhOaI)
			{
				OciHmySTuCj();
				QqNHmEbdjF1();
			}
		}
	}

	public int BottomMainQuantity
	{
		get
		{
			return W7BHTl7RP34;
		}
		set
		{
			W7BHTl7RP34 = value;
			OnPropertyChanged("BottomMainQuantity");
			if (!ixbHcYJhOaI)
			{
				OciHmySTuCj();
				QqNHmEbdjF1();
			}
		}
	}

	public int BottomMainDiameter
	{
		get
		{
			return Xr8HTMhTDFj;
		}
		set
		{
			Xr8HTMhTDFj = value;
			OnPropertyChanged("BottomMainDiameter");
			if (!ixbHcYJhOaI)
			{
				OciHmySTuCj();
				QqNHmEbdjF1();
			}
		}
	}

	public int TopAddQuantity
	{
		get
		{
			return o1qHT9o56xE;
		}
		set
		{
			o1qHT9o56xE = value;
			OnPropertyChanged("TopAddQuantity");
		}
	}

	public int TopAddDiameter
	{
		get
		{
			return FLHHTxJE3ul;
		}
		set
		{
			FLHHTxJE3ul = value;
			OnPropertyChanged("TopAddDiameter");
		}
	}

	public int BottomAddQuantity
	{
		get
		{
			return yC9HTmdQnut;
		}
		set
		{
			yC9HTmdQnut = value;
			OnPropertyChanged("BottomAddQuantity");
		}
	}

	public int BottomAddDiameter
	{
		get
		{
			return DUjHTjoOJIV;
		}
		set
		{
			DUjHTjoOJIV = value;
			OnPropertyChanged("BottomAddDiameter");
		}
	}

	public ICommand SelectModeCommand
	{
		[CompilerGenerated]
		get
		{
			return immHTNAUu2u;
		}
	}

	public ICommand AddRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return FNMHTc0lddd;
		}
	}

	public ICommand AddRebarLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return fsWHTTdtt5K;
		}
	}

	public ICommand RemoveRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return bEeHT3cwCjh;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return TYSHTZsQ9Aq;
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return PS4HTPF2R7h;
		}
	}

	public ICommand SettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return lMvHTR8exAk;
		}
	}

	public ICommand ApplySideBarCommand
	{
		[CompilerGenerated]
		get
		{
			return AW4HTJ1lRq6;
		}
	}

	public ICommand ClearSideBarCommand
	{
		[CompilerGenerated]
		get
		{
			return EtZHTDBIWOi;
		}
	}

	public ICommand ShowRebarTypeListCommand
	{
		[CompilerGenerated]
		get
		{
			return EnVHTbkksM2;
		}
	}

	public ICommand QuickRebarLayoutCommand
	{
		[CompilerGenerated]
		get
		{
			return C5HHTveRrip;
		}
	}

	public ICommand ApplyBottomHookToAllBeamsCommand
	{
		[CompilerGenerated]
		get
		{
			return KO0HTB4jS7s;
		}
	}

	public ObservableCollection<XR7FUdZiSiseVBfAeJ2s> RebarTypeCheckList
	{
		[CompilerGenerated]
		get
		{
			return xwGHTGasMxd;
		}
	}

	public bool CreateStructuralStirrup
	{
		get
		{
			return mLaHThcPrCu;
		}
		set
		{
			mLaHThcPrCu = value;
			OnPropertyChanged("CreateStructuralStirrup");
		}
	}

	public bool EnableHangerStirrups
	{
		get
		{
			return ok3HTwDVGf6;
		}
		set
		{
			ok3HTwDVGf6 = value;
			OnPropertyChanged("EnableHangerStirrups");
		}
	}

	public int HangerStirrupCount
	{
		get
		{
			return hL5HTQoUxt9;
		}
		set
		{
			hL5HTQoUxt9 = value;
			OnPropertyChanged("HangerStirrupCount");
		}
	}

	public double HangerStirrupSpacing
	{
		get
		{
			return uaDHT6Z3XHM;
		}
		set
		{
			uaDHT6Z3XHM = value;
			OnPropertyChanged("HangerStirrupSpacing");
		}
	}

	public double HangerStirrupOffset
	{
		get
		{
			return rA2HTrTa5dR;
		}
		set
		{
			rA2HTrTa5dR = value;
			OnPropertyChanged("HangerStirrupOffset");
		}
	}

	public bool EnableDiagonalBars
	{
		get
		{
			return AVoHTXMdMbZ;
		}
		set
		{
			AVoHTXMdMbZ = value;
			OnPropertyChanged("EnableDiagonalBars");
		}
	}

	public double DiagonalBarAngle
	{
		get
		{
			return mPPHT04LioQ;
		}
		set
		{
			mPPHT04LioQ = value;
			OnPropertyChanged("DiagonalBarAngle");
		}
	}

	public double DiagonalBarBottomMultiplier
	{
		get
		{
			return OW9HT2IFl2K;
		}
		set
		{
			OW9HT2IFl2K = value;
			OnPropertyChanged("DiagonalBarBottomMultiplier");
		}
	}

	public double DiagonalBarTopMultiplier
	{
		get
		{
			return NGkHTfP3BvT;
		}
		set
		{
			NGkHTfP3BvT = value;
			OnPropertyChanged("DiagonalBarTopMultiplier");
		}
	}

	public double ConcreteCover
	{
		get
		{
			return NYFHTIMIeTI;
		}
		set
		{
			NYFHTIMIeTI = value;
			OnPropertyChanged("ConcreteCover");
			UpdateCanvas();
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return CAlHTyFjAZp;
		}
		set
		{
			CAlHTyFjAZp = value;
			OnPropertyChanged("TopAnchorMultiplier");
			OciHmySTuCj();
			UpdateCanvas();
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return cFBHTSHXfcD;
		}
		set
		{
			cFBHTSHXfcD = value;
			OnPropertyChanged("BottomAnchorMultiplier");
			OciHmySTuCj();
			UpdateCanvas();
		}
	}

	public double LayerSpacing
	{
		get
		{
			return H9THTWIBEG6;
		}
		set
		{
			H9THTWIBEG6 = value;
			OnPropertyChanged("LayerSpacing");
			UpdateCanvas();
		}
	}

	public double MinBendLength
	{
		get
		{
			return A0DHT8Nbk1C;
		}
		set
		{
			A0DHT8Nbk1C = value;
			OnPropertyChanged("MinBendLength");
			OciHmySTuCj();
			UpdateCanvas();
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return ScsHT5jUD8R;
		}
		set
		{
			ScsHT5jUD8R = value;
			OnPropertyChanged("AnchorAtBeamHeight");
			OciHmySTuCj();
			if (rjUHcFxqMRN?.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
				{
					RecalculateAnchorage(rebarSet);
				}
			}
			UpdateCanvas();
		}
	}

	public bool ForceBottomBendHook
	{
		get
		{
			return EXNHTuLwkI3;
		}
		set
		{
			if (EXNHTuLwkI3 == value)
			{
				return;
			}
			EXNHTuLwkI3 = value;
			OnPropertyChanged("ForceBottomBendHook");
			OciHmySTuCj();
			if (rjUHcFxqMRN?.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
				{
					RecalculateAnchorage(rebarSet);
				}
			}
			UpdateCanvas();
		}
	}

	public double BottomBendLength
	{
		get
		{
			return lApHT1M1pV6;
		}
		set
		{
			if (!(Math.Abs(lApHT1M1pV6 - value) >= 0.001))
			{
				return;
			}
			lApHT1M1pV6 = value;
			OnPropertyChanged("BottomBendLength");
			OciHmySTuCj();
			if (rjUHcFxqMRN?.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
				{
					RecalculateAnchorage(rebarSet);
				}
			}
			UpdateCanvas();
		}
	}

	public double TopAddEdgeOffset
	{
		get
		{
			return k5THT7uB7dR;
		}
		set
		{
			k5THT7uB7dR = value;
			OnPropertyChanged("TopAddEdgeOffset");
			OciHmySTuCj();
			UpdateCanvas();
		}
	}

	public double SupportReinforcementDivisor
	{
		get
		{
			return Te2HTOp8isl;
		}
		set
		{
			Te2HTOp8isl = value;
			OnPropertyChanged("SupportReinforcementDivisor");
			F3MHm6DT3GE();
			UpdateCanvas();
		}
	}

	public double MidspanReinforcementDivisor
	{
		get
		{
			return IBHHTqS2bRl;
		}
		set
		{
			IBHHTqS2bRl = value;
			OnPropertyChanged("MidspanReinforcementDivisor");
			caYHmriwnHs();
			UpdateCanvas();
		}
	}

	public bool ExtendTopAddAtConsol
	{
		get
		{
			return KVPHTgfWiRu;
		}
		set
		{
			KVPHTgfWiRu = value;
			OnPropertyChanged("ExtendTopAddAtConsol");
			OciHmySTuCj();
			UpdateCanvas();
		}
	}

	public string DirectionXText
	{
		get
		{
			return PaGHTaQd0Su;
		}
		set
		{
			PaGHTaQd0Su = value;
			OnPropertyChanged("DirectionXText");
		}
	}

	public string DirectionYText
	{
		get
		{
			return IB9HTKNBE2f;
		}
		set
		{
			IB9HTKNBE2f = value;
			OnPropertyChanged("DirectionYText");
		}
	}

	public string DirectionOtherText
	{
		get
		{
			return LodHTELjros;
		}
		set
		{
			LodHTELjros = value;
			OnPropertyChanged("DirectionOtherText");
		}
	}

	public string SelectedDirectionParameter
	{
		get
		{
			return wFkHT4nSMBx;
		}
		set
		{
			wFkHT4nSMBx = value;
			OnPropertyChanged("SelectedDirectionParameter");
		}
	}

	public bool GroupRebar
	{
		get
		{
			return VpqHTot0A3R;
		}
		set
		{
			VpqHTot0A3R = value;
			OnPropertyChanged("GroupRebar");
		}
	}

	public string GroupRebarPrefix
	{
		get
		{
			return pjtHTkR63bx;
		}
		set
		{
			pjtHTkR63bx = value;
			OnPropertyChanged("GroupRebarPrefix");
			OnPropertyChanged("GroupRebarPreview");
		}
	}

	public string GroupRebarPattern
	{
		get
		{
			return gItHTA0juAf;
		}
		set
		{
			gItHTA0juAf = value;
			OnPropertyChanged("GroupRebarPattern");
			OnPropertyChanged("GroupRebarPreview");
		}
	}

	public string GroupRebarPreview
	{
		get
		{
			string newValue = ((!string.IsNullOrWhiteSpace(pjtHTkR63bx)) ? pjtHTkR63bx.Trim() : "Rebar");
			return ((!string.IsNullOrWhiteSpace(gItHTA0juAf)) ? gItHTA0juAf.Trim() : "{Prefix}_{Level}_{Mark}").Replace("{Prefix}", newValue).Replace("{Level}", "Mong").Replace("{Mark}", "DM1");
		}
	}

	public string TagParamName
	{
		get
		{
			return oRfHTFskQ4W;
		}
		set
		{
			oRfHTFskQ4W = value;
			OnPropertyChanged("TagParamName");
		}
	}

	public string TagTopMain
	{
		get
		{
			return XcXHTYp8NWw;
		}
		set
		{
			XcXHTYp8NWw = value;
			OnPropertyChanged("TagTopMain");
		}
	}

	public string TagTopAddL1
	{
		get
		{
			return vg1HTdR4OnM;
		}
		set
		{
			vg1HTdR4OnM = value;
			OnPropertyChanged("TagTopAddL1");
		}
	}

	public string TagTopAddL2
	{
		get
		{
			return FZ7HTpY7huC;
		}
		set
		{
			FZ7HTpY7huC = value;
			OnPropertyChanged("TagTopAddL2");
		}
	}

	public string TagTopAddL3
	{
		get
		{
			return LcoHTtmDeuf;
		}
		set
		{
			LcoHTtmDeuf = value;
			OnPropertyChanged("TagTopAddL3");
		}
	}

	public string TagBottomMain
	{
		get
		{
			return NfXHTzghdjU;
		}
		set
		{
			NfXHTzghdjU = value;
			OnPropertyChanged("TagBottomMain");
		}
	}

	public string TagBottomAddL1
	{
		get
		{
			return CAOH3VyCcvq;
		}
		set
		{
			CAOH3VyCcvq = value;
			OnPropertyChanged("TagBottomAddL1");
		}
	}

	public string TagBottomAddL2
	{
		get
		{
			return o8GH3nadgqH;
		}
		set
		{
			o8GH3nadgqH = value;
			OnPropertyChanged("TagBottomAddL2");
		}
	}

	public string TagBottomAddL3
	{
		get
		{
			return DCpH3sheVxN;
		}
		set
		{
			DCpH3sheVxN = value;
			OnPropertyChanged("TagBottomAddL3");
		}
	}

	public string TagSideBar
	{
		get
		{
			return HlpH3HDiJCK;
		}
		set
		{
			HlpH3HDiJCK = value;
			OnPropertyChanged("TagSideBar");
		}
	}

	public string TagStirrup
	{
		get
		{
			return X4EH3UE2T1T;
		}
		set
		{
			X4EH3UE2T1T = value;
			OnPropertyChanged("TagStirrup");
		}
	}

	public string TagStructuralStirrup
	{
		get
		{
			return YwlH3LAIDy6;
		}
		set
		{
			YwlH3LAIDy6 = value;
			OnPropertyChanged("TagStructuralStirrup");
		}
	}

	public IList SelectedRebarSets
	{
		get
		{
			return w90H3CdHuyT;
		}
		set
		{
			w90H3CdHuyT = value;
			OnPropertyChanged("SelectedRebarSets");
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return cR3H3igyPoB;
		}
		[CompilerGenerated]
		set
		{
			cR3H3igyPoB = value;
		}
	}

	public ObservableCollection<string> SupportLabels
	{
		[CompilerGenerated]
		get
		{
			return C3sH3e88cUf;
		}
	}

	public ObservableCollection<EQyHY1ZiuejwlpX50F65> SupportDisplayList
	{
		[CompilerGenerated]
		get
		{
			return GIvH3lYVKRe;
		}
	}

	public ObservableCollection<bQa8hiZiqGXkKydLLLdF> SecondaryBeamList
	{
		[CompilerGenerated]
		get
		{
			return GEGH3MXmbfC;
		}
	}

	public ObservableCollection<BeamGroupTreeItem> BeamListItems
	{
		[CompilerGenerated]
		get
		{
			return sDjH390TJUc;
		}
	}

	public ObservableCollection<BeamLevelTreeItem> BeamLevelItems
	{
		[CompilerGenerated]
		get
		{
			return tdFH3xVheyc;
		}
	}

	public BeamGroupModel SelectedGroup
	{
		get
		{
			return eyfH3m19btJ;
		}
		set
		{
			if (value != eyfH3m19btJ)
			{
				BeamGroupModel otOaq4nbWvBnAVwkP4xe_ = eyfH3m19btJ;
				eyfH3m19btJ = value;
				OnPropertyChanged("SelectedGroup");
				if (value != null)
				{
					q7THjcJWFwi(value, otOaq4nbWvBnAVwkP4xe_);
				}
			}
		}
	}

	public BeamGroupTreeItem SelectedBeamListItem
	{
		get
		{
			return DjEH3jLfoCs;
		}
		set
		{
			DjEH3jLfoCs = value;
			OnPropertyChanged("SelectedBeamListItem");
			if (value != null && value.ItemType == BeamListItemType.Group)
			{
				BeamGroupModel beamGroupModel = rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => g.Index == value.GroupIndex);
				if (beamGroupModel != null && beamGroupModel != eyfH3m19btJ)
				{
					SelectedGroup = beamGroupModel;
				}
			}
		}
	}

	public ICommand PreviousGroupCommand => new BeamRelayCommand((object object_4) =>
	{
		qQsHj36lDYx();
	});

	public ICommand NextGroupCommand => new BeamRelayCommand((object object_4) =>
	{
		WAxHjZMHfWY();
	});

	public ICommand SaveConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		esyHjTnDB3i();
	});

	public ICommand SaveAsConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		iEBHNw8S28y();
	});

	public int SelectedSupportIndex
	{
		get
		{
			return HsdH3Np91J1;
		}
		set
		{
			HsdH3Np91J1 = value;
			OnPropertyChanged("SelectedSupportIndex");
		}
	}

	public ICommand DeleteSelectedSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return l1HH3cKP7M6;
		}
		[CompilerGenerated]
		private set
		{
			l1HH3cKP7M6 = value;
		}
	}

	public ICommand ConvertSupportsToSecondaryCommand
	{
		[CompilerGenerated]
		get
		{
			return N54H3TVtfJK;
		}
		[CompilerGenerated]
		private set
		{
			N54H3TVtfJK = value;
		}
	}

	public ICommand ConvertSelectedSecondaryToSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return E1GH33tayZ7;
		}
		[CompilerGenerated]
		private set
		{
			E1GH33tayZ7 = value;
		}
	}

	public ICommand DeleteSelectedSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return YaNH3ZQkl2K;
		}
		[CompilerGenerated]
		private set
		{
			YaNH3ZQkl2K = value;
		}
	}

	public List<int> LayerOptions
	{
		[CompilerGenerated]
		get
		{
			return hRBH3PA0CWy;
		}
	}

	public double StirrupDiameter
	{
		get
		{
			RebarSetModel rebarSetModel = rjUHcFxqMRN?.RebarSets?.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.Stirrup);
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
					obj = diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
					if (obj != null)
					{
						goto IL_004b;
					}
				}
				obj = "8";
				goto IL_004b;
			}
			goto IL_0054;
			IL_0054:
			return 6.0;
			IL_004b:
			if (double.TryParse((string?)obj, out var result))
			{
				return result;
			}
			goto IL_0054;
		}
	}

	public ObservableCollection<rFv2RdZiEbO9PI8dsKtD> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return RylH3RkR26E;
		}
	}

	public ObservableCollection<int> SpanNumbers
	{
		[CompilerGenerated]
		get
		{
			return SPhH3Jxcpvt;
		}
	}

	public ObservableCollection<string> SpanLabels
	{
		[CompilerGenerated]
		get
		{
			return pxgH3Dbq60S;
		}
	}

	public ObservableCollection<PreviewLineItem> CanvasLines
	{
		[CompilerGenerated]
		get
		{
			return AKtH3bYAq5R;
		}
	}

	public ObservableCollection<PreviewShapeItem> CanvasShapes
	{
		[CompilerGenerated]
		get
		{
			return zhrH3v2yyB5;
		}
	}

	public ObservableCollection<PreviewTextItem> CanvasTexts
	{
		[CompilerGenerated]
		get
		{
			return yvTH3BGVJB4;
		}
	}

	public ObservableCollection<string> SectionViews
	{
		[CompilerGenerated]
		get
		{
			return T5sH3Gg65iA;
		}
	}

	public string SelectedSectionView
	{
		get
		{
			return Dg2H3hiS42M;
		}
		set
		{
			Dg2H3hiS42M = value;
			OnPropertyChanged("SelectedSectionView");
			if (!string.IsNullOrEmpty(value) && value.StartsWith("Span") && rjUHcFxqMRN?.StructuralStirrupList != null && int.TryParse(value.Replace("Span", "").Trim(), out var result))
			{
				int asHZlMHlSsL = result - 1;
				BeamStructuralStirrupModel beamStructuralStirrupModel = rjUHcFxqMRN.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == asHZlMHlSsL);
				if (beamStructuralStirrupModel != null)
				{
					if (DJ3H3fiquEI != beamStructuralStirrupModel)
					{
						DJ3H3fiquEI = beamStructuralStirrupModel;
						OnPropertyChanged("SelectedStructuralStirrup");
					}
					if (kwfH304TEPf != beamStructuralStirrupModel)
					{
						kwfH304TEPf = beamStructuralStirrupModel;
						OnPropertyChanged("SelectedVerticalStirrup");
					}
					if (UINH32o59GF != beamStructuralStirrupModel)
					{
						UINH32o59GF = beamStructuralStirrupModel;
						OnPropertyChanged("SelectedHorizontalStirrup");
					}
				}
			}
			bLvHmOa1mQG();
		}
	}

	public ObservableCollection<PreviewLineItem> CurrentSectionLines
	{
		[CompilerGenerated]
		get
		{
			return DP2H3wSTSiI;
		}
	}

	public ObservableCollection<PreviewTextItem> CurrentSectionTexts
	{
		[CompilerGenerated]
		get
		{
			return hjdH3QF4lIp;
		}
	}

	public BeamStructuralStirrupModel SelectedVerticalStirrup
	{
		get
		{
			return kwfH304TEPf;
		}
		set
		{
			kwfH304TEPf = value;
			OnPropertyChanged("SelectedVerticalStirrup");
			if (value != null)
			{
				SelectedStructuralStirrup = value;
				string text = $"Span {value.SpanIndex + 1}";
				if (!SectionViews.Contains(text) || !(SelectedSectionView != text))
				{
					bLvHmOa1mQG();
				}
				else
				{
					SelectedSectionView = text;
				}
			}
		}
	}

	public BeamStructuralStirrupModel SelectedHorizontalStirrup
	{
		get
		{
			return UINH32o59GF;
		}
		set
		{
			UINH32o59GF = value;
			OnPropertyChanged("SelectedHorizontalStirrup");
			if (value != null)
			{
				SelectedStructuralStirrup = value;
				string text = $"Span {value.SpanIndex + 1}";
				if (!SectionViews.Contains(text) || !(SelectedSectionView != text))
				{
					bLvHmOa1mQG();
				}
				else
				{
					SelectedSectionView = text;
				}
			}
		}
	}

	public BeamStructuralStirrupModel SelectedStructuralStirrup
	{
		get
		{
			return (BeamStructuralStirrupModel)DJ3H3fiquEI;
		}
		set
		{
			if (DJ3H3fiquEI != null)
			{
				((ObservableObject)DJ3H3fiquEI).PropertyChanged -= bKVHjPmV34H;
			}
			DJ3H3fiquEI = value;
			OnPropertyChanged("SelectedStructuralStirrup");
			if (value == null)
			{
				return;
			}
			RebarSetModel rebarSetModel = null;
			if (rjUHcFxqMRN?.RebarSets != null)
			{
				RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
				rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == value.SpanIndex) ?? rebarSetModel2;
				if (rebarSetModel != null)
				{
					value.Diameter = rebarSetModel.Diameter;
					if (value.SelectedHook == null)
					{
						value.SelectedHook = rebarSetModel.SelectedHookStart ?? rebarSetModel.SelectedHookEnd;
					}
				}
			}
			if (value.SelectedHook == null)
			{
				BeamStructuralStirrupModel beamStructuralStirrupModel = rjUHcFxqMRN?.StructuralStirrupList?.FirstOrDefault((BeamStructuralStirrupModel s) => s != value && s.SelectedHook != null);
				if (beamStructuralStirrupModel == null)
				{
					if (!string.IsNullOrEmpty(value.SelectedHookName))
					{
						value.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == value.SelectedHookName);
					}
				}
				else
				{
					value.SelectedHook = beamStructuralStirrupModel.SelectedHook;
				}
				if (value.SelectedHook == null)
				{
					value.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				}
			}
			if (value.HSelectedHook == null)
			{
				BeamStructuralStirrupModel beamStructuralStirrupModel2 = rjUHcFxqMRN?.StructuralStirrupList?.FirstOrDefault((BeamStructuralStirrupModel s) => s != value && s.HSelectedHook != null);
				if (beamStructuralStirrupModel2 != null)
				{
					value.HSelectedHook = beamStructuralStirrupModel2.HSelectedHook;
				}
				else if (!string.IsNullOrEmpty(value.HSelectedHookName))
				{
					value.HSelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == value.HSelectedHookName);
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
			value.PropertyChanged += bKVHjPmV34H;
			string text = $"Span {value.SpanIndex + 1}";
			if (!SectionViews.Contains(text) || !(SelectedSectionView != text))
			{
				bLvHmOa1mQG();
			}
			else
			{
				SelectedSectionView = text;
			}
		}
	}

	public ObservableCollection<BeamStructuralStirrupModel> StructuralStirrupList => rjUHcFxqMRN.StructuralStirrupList;

	public bool IsStructuralStirrupTabSelected => CurrentMode == "StructuralStirrup";

	public ICommand ClearStructuralStirrupPairsCommand => new BeamRelayCommand((object object_4) =>
	{
		SSIHjb4dy7r(object_4);
	});

	public ICommand ClearVerticalStirrupsCommand => new BeamRelayCommand((object object_4) =>
	{
		S34HjveiWr9(object_4);
	});

	public ICommand ClearHorizontalStirrupsCommand => new BeamRelayCommand((object object_4) =>
	{
		BEmHjBVEXjA(object_4);
	});

	public ICommand CopyStructuralStirrupToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		BrKHjQr1ymv(object_4);
	});

	public ICommand CopyVerticalStirrupsToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		FpdHj60mifY(object_4);
	});

	public ICommand CopyHorizontalStirrupsToOtherSpansCommand => new BeamRelayCommand((object object_4) =>
	{
		bvAHjrMTEtd(object_4);
	});

	public ICommand SyncStructuralStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		MO5HjG2DJ3H(object_4);
	});

	public ICommand SyncVerticalStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		pXYHjh0oqlL(object_4);
	});

	public ICommand SyncHorizontalStirrupFromMainCommand => new BeamRelayCommand((object object_4) =>
	{
		A59Hjw6jyLx(object_4);
	});

	public ICommand RemoveSelectedPairCommand => new BeamRelayCommand((object object_4) =>
	{
		RdUHjJYEdbR();
	});

	public ObservableCollection<AeWSt9ZikmG6GL79daZv> StructuralStirrupPairDisplayList
	{
		[CompilerGenerated]
		get
		{
			return Iy7H3yIAC8K;
		}
	}

	public AeWSt9ZikmG6GL79daZv SelectedPairDisplay
	{
		get
		{
			return QyhH3SHtTSI;
		}
		set
		{
			QyhH3SHtTSI = value;
			OnPropertyChanged("SelectedPairDisplay");
			if (value?.ParentModel != null && SelectedStructuralStirrup != value.ParentModel)
			{
				SelectedStructuralStirrup = value.ParentModel;
			}
		}
	}

	public string SearchText
	{
		get
		{
			return eiOH3W2KKOO;
		}
		set
		{
			eiOH3W2KKOO = value;
			OnPropertyChanged("SearchText");
			PopulateBeamListItems();
		}
	}

	public bool IsGroupByLevel
	{
		get
		{
			return rhvH38ju3MO;
		}
		set
		{
			rhvH38ju3MO = value;
			OnPropertyChanged("IsGroupByLevel");
			PopulateBeamListItems();
		}
	}

	public bool Filter1Span2Col
	{
		get
		{
			return q0kH353nQ7T;
		}
		set
		{
			q0kH353nQ7T = value;
			OnPropertyChanged("Filter1Span2Col");
			PopulateBeamListItems();
		}
	}

	public bool Filter1Span2Beam
	{
		get
		{
			return sFmH3uWONAS;
		}
		set
		{
			sFmH3uWONAS = value;
			OnPropertyChanged("Filter1Span2Beam");
			PopulateBeamListItems();
		}
	}

	public bool FilterMultiBeamOnly
	{
		get
		{
			return dsbH31NBwo3;
		}
		set
		{
			dsbH31NBwo3 = value;
			OnPropertyChanged("FilterMultiBeamOnly");
			PopulateBeamListItems();
		}
	}

	public bool FilterMultiMixed
	{
		get
		{
			return yB0H37bF5KT;
		}
		set
		{
			yB0H37bF5KT = value;
			OnPropertyChanged("FilterMultiMixed");
			PopulateBeamListItems();
		}
	}

	public ICommand RemoveSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return umHH3OGYlZZ;
		}
	}

	public ICommand RemoveSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return N6RH3qX0d1W;
		}
	}

	public ICommand ConvertAllBeamSupportsToSecondaryCommand
	{
		[CompilerGenerated]
		get
		{
			return emHH3gKMLRk;
		}
	}

	public ICommand ConvertAllSecondaryBeamsToSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return l3oH3aiMH7A;
		}
	}

	public ICommand PromoteSecondaryToSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return VpNH3K3K563;
		}
	}

	public ICommand PickSupportCommand
	{
		[CompilerGenerated]
		get
		{
			return ARqH3ELw8WA;
		}
	}

	public ICommand PickSecondaryBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return EB1H34nlma6;
		}
	}

	public bool IsStirrupTabSelected
	{
		get
		{
			return D5YH3o7guq5;
		}
		set
		{
			if (D5YH3o7guq5 != value)
			{
				D5YH3o7guq5 = value;
				OnPropertyChanged("IsStirrupTabSelected");
				if (value && CurrentMode != "Stirrup")
				{
					eOGHjXxWFL3("Stirrup");
				}
			}
		}
	}

	public bool IsAddRebarTabSelected
	{
		get
		{
			return oAiH3kRBCGr;
		}
		set
		{
			oAiH3kRBCGr = value;
			OnPropertyChanged("IsAddRebarTabSelected");
		}
	}

	public bool IsSideBarTabSelected
	{
		get
		{
			return hTHH3A4yMAN;
		}
		set
		{
			if (hTHH3A4yMAN != value)
			{
				hTHH3A4yMAN = value;
				OnPropertyChanged("IsSideBarTabSelected");
				if (value && CurrentMode != "Side")
				{
					eOGHjXxWFL3("Side");
				}
			}
		}
	}

	public double SideBarMinHeight
	{
		get
		{
			return zJeH3FCMT0D;
		}
		set
		{
			zJeH3FCMT0D = value;
			OnPropertyChanged("SideBarMinHeight");
			lNOHmp2MvBS();
			UpdateCanvas();
		}
	}

	public int SideBarDiameter
	{
		get
		{
			return HCAH3YbsKyw;
		}
		set
		{
			HCAH3YbsKyw = value;
			OnPropertyChanged("SideBarDiameter");
			lNOHmp2MvBS();
			UpdateCanvas();
		}
	}

	public int SideBarLayers
	{
		get
		{
			return QafH3dYKMop;
		}
		set
		{
			QafH3dYKMop = value;
			OnPropertyChanged("SideBarLayers");
			lNOHmp2MvBS();
			UpdateCanvas();
		}
	}

	public double SideBarAnchor
	{
		get
		{
			return uwiH3pubTHu;
		}
		set
		{
			uwiH3pubTHu = value;
			OnPropertyChanged("SideBarAnchor");
			lNOHmp2MvBS();
			UpdateCanvas();
		}
	}

	public bool SideBarContinuous
	{
		get
		{
			return OkRH3t45VvQ;
		}
		set
		{
			OkRH3t45VvQ = value;
			OnPropertyChanged("SideBarContinuous");
			lNOHmp2MvBS();
			UpdateCanvas();
		}
	}

	public string SideBarTieDiameter
	{
		get
		{
			return q6uH3zbXhiX;
		}
		set
		{
			q6uH3zbXhiX = value;
			OnPropertyChanged("SideBarTieDiameter");
			UpdateCanvas();
		}
	}

	public double SideBarTieSpacing
	{
		get
		{
			return qL5HZVO82ga;
		}
		set
		{
			qL5HZVO82ga = value;
			OnPropertyChanged("SideBarTieSpacing");
			UpdateCanvas();
		}
	}

	public RebarHookType SideBarTieSelectedHook
	{
		get
		{
			return MjCHZnocxNn ?? StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault();
		}
		set
		{
			MjCHZnocxNn = value;
			OnPropertyChanged("SideBarTieSelectedHook");
		}
	}

	public List<int> SideBarLayerOptions
	{
		[CompilerGenerated]
		get
		{
			return BrZHZsfLDEd;
		}
	}

	public ObservableCollection<WtObZqZidyk3gni3f1EM> SideBarLayoutTypes
	{
		[CompilerGenerated]
		get
		{
			return YYcHZHsFPNV;
		}
	}

	public int SideBarStartSpan
	{
		get
		{
			return GQYHZUZgXeN;
		}
		set
		{
			GQYHZUZgXeN = value;
			OnPropertyChanged("SideBarStartSpan");
		}
	}

	public int SideBarEndSpan
	{
		get
		{
			return qWmHZLufnmc;
		}
		set
		{
			qWmHZLufnmc = value;
			OnPropertyChanged("SideBarEndSpan");
		}
	}

	public ObservableCollection<int> SideBarSpanOptions
	{
		[CompilerGenerated]
		get
		{
			return CSGHZCNIwZl;
		}
	}

	public double StirrupOffset
	{
		get
		{
			return KqWHZl3Vl9F;
		}
		set
		{
			KqWHZl3Vl9F = value;
			OnPropertyChanged("StirrupOffset");
			UpdateCanvas();
		}
	}

	public double SupportZoneDivisor
	{
		get
		{
			return PVnHZMkKn8T;
		}
		set
		{
			PVnHZMkKn8T = value;
			OnPropertyChanged("SupportZoneDivisor");
			UpdateCanvas();
		}
	}

	public double SupportRounding
	{
		get
		{
			return h8tHZ9GYcnU;
		}
		set
		{
			h8tHZ9GYcnU = value;
			OnPropertyChanged("SupportRounding");
			UpdateCanvas();
		}
	}

	public RebarHookType SelectedClosedStirrupHook
	{
		get
		{
			return vy2HZxKfmsS;
		}
		set
		{
			vy2HZxKfmsS = value;
			OnPropertyChanged("SelectedClosedStirrupHook");
		}
	}

	public RebarHookType SelectedOpenStirrupHook
	{
		get
		{
			return IlXHZmcVyw9;
		}
		set
		{
			IlXHZmcVyw9 = value;
			OnPropertyChanged("SelectedOpenStirrupHook");
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return uxPHZjhdqBf ?? "";
		}
		set
		{
			uxPHZjhdqBf = value;
			SaveCurrentSettings();
			OnPropertyChanged("ConfigFolderPath");
			OnPropertyChanged("ConfigFolderDisplay");
		}
	}

	public string ConfigFolderDisplay
	{
		get
		{
			if (string.IsNullOrEmpty(ConfigFolderPath))
			{
				return "Chưa chọn thư mục";
			}
			return Path.GetFileName(ConfigFolderPath);
		}
	}

	public ICommand SelectConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		BH0HNNU0FqX();
	});

	public ICommand OpenClearOptionsCommand => new BeamRelayCommand((object object_4) =>
	{
		ELcHNTP64nL();
	});

	public ICommand ClearRebarOnlyCommand => new BeamRelayCommand((object object_4) =>
	{
		ELcHNTP64nL();
	});

	public ICommand ClearCurrentConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		DYEHNZUE5Sv();
	});

	public ICommand ClearAllConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		RCnHNP3JFdh();
	});

	public ICommand DeleteCurrentConfigFileCommand => new BeamRelayCommand((object object_4) =>
	{
		sKMHNRwh0A6();
	});

	public ICommand DeleteAllConfigFilesCommand => new BeamRelayCommand((object object_4) =>
	{
		mbyHNJBcX6J();
	});

	public ICommand SaveToConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		RL3HND6cTtr();
	});

	public ICommand SaveAllToConfigFolderCommand => new BeamRelayCommand((object object_4) =>
	{
		e0EHNbXlipB();
	});

	public ICommand SaveAllGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		sKPHNQuSHBY();
	});

	public ICommand LoadConfigCommand => new BeamRelayCommand((object object_4) =>
	{
		exgHN6KPgQf();
	});

	public ICommand LoadAllGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		kYtHNr8vKdY();
	});

	public ICommand ApplyConfigToSelectedGroupsCommand => new BeamRelayCommand((object object_4) =>
	{
		iHSHNXdNxD2();
	});

	private void h75HmwclwhV(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_20)
	{
		double num = 0.0032808398950131233;
		int startSupportIndex = rebarSetModel_0.StartSupportIndex;
		if (startSupportIndex < 0 || startSupportIndex > rjUHcFxqMRN.Spans.Count)
		{
			return;
		}
		BeamSpanModel beamSpanModel = ((startSupportIndex <= 0) ? null : rjUHcFxqMRN.Spans[startSupportIndex - 1]);
		BeamSpanModel beamSpanModel2 = ((startSupportIndex < rjUHcFxqMRN.Spans.Count) ? rjUHcFxqMRN.Spans[startSupportIndex] : null);
		object obj;
		if (beamSpanModel2 == null)
		{
			obj = null;
		}
		else
		{
			obj = beamSpanModel2.BeamElement;
			if (obj != null)
			{
				goto IL_03bf;
			}
		}
		obj = beamSpanModel?.BeamElement;
		goto IL_03bf;
		IL_03bf:
		Element element = (Element)obj;
		if (element == null)
		{
			return;
		}
		XYZ xYZ;
		double num2;
		XYZ xYZ2;
		double width;
		double num3;
		if (startSupportIndex != 0)
		{
			if (startSupportIndex < rjUHcFxqMRN.Spans.Count)
			{
				BeamSpanModel beamSpanModel3 = beamSpanModel2;
				xYZ = beamSpanModel3.StartPoint;
				num2 = beamSpanModel3.LeftSupportWidth * num;
				xYZ2 = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).Normalize();
				width = beamSpanModel3.Width;
				num3 = ((beamSpanModel3.Height <= 0.0) ? 500.0 : beamSpanModel3.Height);
				element = beamSpanModel3.BeamElement;
			}
			else
			{
				BeamSpanModel beamSpanModel4 = beamSpanModel;
				if (beamSpanModel4 == null)
				{
					System.Windows.MessageBox.Show($"TopAdd: spanLeft is null for supportIdx={startSupportIndex}, Spans.Count={rjUHcFxqMRN.Spans.Count}");
					return;
				}
				if (beamSpanModel4.BeamElement == null)
				{
					System.Windows.MessageBox.Show($"TopAdd: spanLeft.BeamElement is null for supportIdx={startSupportIndex}");
					return;
				}
				xYZ = beamSpanModel4.EndPoint;
				num2 = beamSpanModel4.RightSupportWidth * num;
				xYZ2 = (beamSpanModel4.EndPoint - beamSpanModel4.StartPoint).Normalize();
				width = beamSpanModel4.Width;
				num3 = ((!(beamSpanModel4.Height <= 0.0)) ? beamSpanModel4.Height : 500.0);
				element = beamSpanModel4.BeamElement;
			}
		}
		else
		{
			BeamSpanModel beamSpanModel5 = beamSpanModel2;
			xYZ = beamSpanModel5.StartPoint;
			num2 = beamSpanModel5.LeftSupportWidth * num;
			xYZ2 = (beamSpanModel5.EndPoint - beamSpanModel5.StartPoint).Normalize();
			width = beamSpanModel5.Width;
			num3 = ((!(beamSpanModel5.Height <= 0.0)) ? beamSpanModel5.Height : 500.0);
			element = beamSpanModel5.BeamElement;
		}
		if (xYZ2.IsZeroLength())
		{
			xYZ2 = new XYZ(1.0, 0.0, 0.0);
		}
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ3 = xYZ2.CrossProduct(source).Normalize();
		if (xYZ3.IsZeroLength())
		{
			xYZ3 = new XYZ(1.0, 0.0, 0.0);
		}
		double num4 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(xYZ, xYZ2).Project(xYZ4);
				if (intersectionResult != null)
				{
					num4 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
				}
			}
		}
		catch
		{
		}
		xYZ += xYZ3 * num4;
		double num5 = (ConcreteCover + StirrupDiameter + double_20 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * LayerSpacing) * num;
		double num6 = WluHNHyCCji(element, xYZ, bool_22: false);
		double z = num6 + num5;
		double num7 = width * num;
		double num8 = ConcreteCover * num;
		double num9 = StirrupDiameter * num;
		double num10 = double_20 * num;
		double num11 = num7 - 2.0 * num8 - 2.0 * num9 - num10;
		double num12 = num11 / 2.0;
		double num13 = ConcreteCover * num;
		double num14 = rebarSetModel_0.AnchorLeft * num;
		double num15 = rebarSetModel_0.AnchorRight * num;
		double num16 = BottomAnchorMultiplier * double_20;
		double val = num16 * num;
		double num17 = num2 - num13;
		if (num17 < 0.0)
		{
			num17 = 0.0;
		}
		double num18 = ((!AnchorAtBeamHeight) ? Math.Min(val, num17) : num17);
		double num19 = 0.0;
		if (!(num18 * 304.8 >= num16))
		{
			num19 = num16 - num18 * 304.8;
		}
		XYZ xYZ5 = xYZ - xYZ2 * (num2 / 2.0);
		XYZ xYZ6 = xYZ + xYZ2 * (num2 / 2.0);
		XYZ xYZ7 = xYZ;
		XYZ xYZ8 = xYZ;
		double num20 = 0.0;
		double num21 = 0.0;
		bool num22 = startSupportIndex == 0 && (!(num2 > num13) || (beamSpanModel2 != null && beamSpanModel2.LeftSupportHeight > 0.0));
		bool flag = startSupportIndex >= rjUHcFxqMRN.Spans.Count && (!(num2 > num13) || (beamSpanModel != null && beamSpanModel.RightSupportHeight > 0.0));
		if (!num22)
		{
			if (flag)
			{
				double num23 = (num3 - 2.0 * ConcreteCover) * num;
				double num24 = MinBendLength * num;
				if (!(num23 >= num24))
				{
					num23 = num24;
				}
				xYZ7 = xYZ5 - xYZ2 * num14;
				xYZ8 = xYZ6 - xYZ2 * num13;
				num21 = num23 * 304.8;
				if (!(num21 <= 0.0) && num21 < MinBendLength)
				{
					num21 = MinBendLength;
				}
			}
			else if (startSupportIndex == 0)
			{
				xYZ7 = xYZ6 - xYZ2 * num18;
				xYZ8 = xYZ6 + xYZ2 * num15;
				num20 = num19;
				if (num20 > 0.0 && num20 < MinBendLength)
				{
					num20 = MinBendLength;
				}
			}
			else if (startSupportIndex < rjUHcFxqMRN.Spans.Count)
			{
				num20 = 0.0;
				num21 = 0.0;
				rebarSetModel_0.AnchorXLeft = 0.0;
				rebarSetModel_0.AnchorXRight = 0.0;
				double num25 = num14;
				double num26 = num15;
				xYZ7 = xYZ5 - xYZ2 * num25;
				xYZ8 = xYZ6 + xYZ2 * num26;
				double num27 = num6;
				double num28 = num6;
				if (beamSpanModel?.BeamElement != null)
				{
					XYZ xyz_ = (beamSpanModel.StartPoint + beamSpanModel.EndPoint) / 2.0;
					num27 = WluHNHyCCji(beamSpanModel.BeamElement, xyz_, bool_22: true);
				}
				if (beamSpanModel2?.BeamElement != null)
				{
					XYZ xyz_2 = (beamSpanModel2.StartPoint + beamSpanModel2.EndPoint) / 2.0;
					num28 = WluHNHyCCji(beamSpanModel2.BeamElement, xyz_2, bool_22: true);
				}
				double num29 = num27 - num5;
				double num30 = num28 - num5;
				double num31 = Math.Abs(num29 - num30) * 304.8;
				if (num31 > 5.0)
				{
					if (!(num20 <= 0.0) && rebarSetModel_0.AnchorXLeft < num20)
					{
						rebarSetModel_0.AnchorXLeft = Math.Round(num20 / 50.0) * 50.0;
					}
					if (!(num21 <= 0.0) && rebarSetModel_0.AnchorXRight < num21)
					{
						rebarSetModel_0.AnchorXRight = Math.Round(num21 / 50.0) * 50.0;
					}
					XYZ xYZ9 = new XYZ(xYZ5.X, xYZ5.Y, num29) + xYZ3 * num12;
					XYZ xYZ10 = new XYZ(xYZ6.X, xYZ6.Y, num30) + xYZ3 * num12;
					XYZ xYZ11 = new XYZ(xYZ7.X, xYZ7.Y, num29) + xYZ3 * num12;
					XYZ xYZ12 = new XYZ(xYZ8.X, xYZ8.Y, num30) + xYZ3 * num12;
					XYZ xYZ13 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
					double num32 = ConcreteCover * num;
					double num33 = (num2 - num32) * 304.8;
					double val2 = num16 - num33;
					double num34 = Math.Max(10.0 * double_20, val2);
					if (rebarSetModel_0.SplitSide != RebarSplitSide.Right)
					{
						List<Curve> list_ = new List<Curve>();
						if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
						{
							double z2 = rebarSetModel_0.AnchorXLeft * num;
							XYZ xyz_3 = xYZ11 + new XYZ(0.0, 0.0, z2);
							O7VHNnmdOoH(list_, xyz_3, xYZ11);
						}
						O7VHNnmdOoH(list_, xYZ11, xYZ9);
						if (rebarSetModel_0.SplitSide == RebarSplitSide.Left)
						{
							double num35 = ((!(num34 >= MinBendLength)) ? MinBendLength : num34);
							rebarSetModel_0.AnchorXRight = Math.Round(num35 / 50.0) * 50.0;
							if (rebarSetModel_0.AnchorXRight < MinBendLength)
							{
								rebarSetModel_0.AnchorXRight = MinBendLength;
							}
							XYZ xYZ14 = new XYZ(xYZ6.X, xYZ6.Y, num29) + xYZ3 * num12 - xYZ2 * num32;
							O7VHNnmdOoH(list_, xYZ9, xYZ14);
							XYZ xyz_4 = xYZ14 + new XYZ(0.0, 0.0, num35 * num);
							O7VHNnmdOoH(list_, xYZ14, xyz_4);
							List<Curve> list = uoxHNsDfGgt(list_);
							if (list.Count <= 0)
							{
								return;
							}
							try
							{
								if (xYZ13.IsZeroLength())
								{
									xYZ13 = new XYZ(0.0, 1.0, 0.0);
								}
								Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar != null)
								{
									if (rebarSetModel_0.Quantity > 1)
									{
										rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(rebarSetModel_0.Quantity, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									UOFHNfHPTce(rebar, element);
									LFYHZiP9bv5.Add(rebar);
								}
								return;
							}
							catch (Exception)
							{
								return;
							}
						}
						if (!(num31 <= 51.0))
						{
							XYZ xYZ15 = new XYZ(xYZ6.X, xYZ6.Y, num29) + xYZ3 * num12 - xYZ2 * num32;
							O7VHNnmdOoH(list_, xYZ9, xYZ15);
							XYZ xyz_5 = xYZ15 + new XYZ(0.0, 0.0, num34 * num);
							O7VHNnmdOoH(list_, xYZ15, xyz_5);
							List<Curve> list2 = uoxHNsDfGgt(list_);
							if (list2.Count > 0)
							{
								try
								{
									Rebar rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
									if (rebar2 != null)
									{
										if (rebarSetModel_0.Quantity > 1)
										{
											rebar2.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(rebarSetModel_0.Quantity, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
										}
										UOFHNfHPTce(rebar2, element);
										LFYHZiP9bv5.Add(rebar2);
									}
								}
								catch (Exception ex2)
								{
									System.Windows.MessageBox.Show("TopAdd Legacy Cut Left Error: " + ex2.Message);
								}
							}
							XYZ xYZ16 = new XYZ(xYZ5.X, xYZ5.Y, num30) + xYZ3 * num12 + xYZ2 * num32;
							List<Curve> list_2 = new List<Curve>();
							XYZ xyz_6 = xYZ16 + new XYZ(0.0, 0.0, num34 * num);
							O7VHNnmdOoH(list_2, xyz_6, xYZ16);
							O7VHNnmdOoH(list_2, xYZ16, xYZ10);
							O7VHNnmdOoH(list_2, xYZ10, xYZ12);
							if (!(rebarSetModel_0.AnchorXRight <= 0.0))
							{
								double z3 = rebarSetModel_0.AnchorXRight * num;
								XYZ xyz_7 = xYZ12 + new XYZ(0.0, 0.0, z3);
								O7VHNnmdOoH(list_2, xYZ12, xyz_7);
							}
							List<Curve> list3 = uoxHNsDfGgt(list_2);
							if (list3.Count <= 0)
							{
								return;
							}
							try
							{
								Rebar rebar3 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar3 != null)
								{
									if (rebarSetModel_0.Quantity > 1)
									{
										rebar3.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(rebarSetModel_0.Quantity, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									UOFHNfHPTce(rebar3, element);
									LFYHZiP9bv5.Add(rebar3);
								}
								return;
							}
							catch (Exception ex3)
							{
								System.Windows.MessageBox.Show("TopAdd Legacy Cut Right Error: " + ex3.Message);
								return;
							}
						}
						O7VHNnmdOoH(list_, xYZ9, xYZ10);
						O7VHNnmdOoH(list_, xYZ10, xYZ12);
						if (!(rebarSetModel_0.AnchorXRight <= 0.0))
						{
							double z4 = rebarSetModel_0.AnchorXRight * num;
							XYZ xyz_8 = xYZ12 + new XYZ(0.0, 0.0, z4);
							O7VHNnmdOoH(list_, xYZ12, xyz_8);
						}
						XYZ norm = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
						List<Curve> list4 = uoxHNsDfGgt(list_);
						double num36 = xYZ11.DistanceTo(xYZ12) * 304.8;
						if (num36 >= 100.0)
						{
							if (list4.Count <= 0)
							{
								return;
							}
							try
							{
								Rebar rebar4 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, norm, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								if (rebar4 != null)
								{
									if (rebarSetModel_0.Quantity > 1)
									{
										rebar4.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(rebarSetModel_0.Quantity, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
									}
									UOFHNfHPTce(rebar4, element, rebarSetModel_0);
									LFYHZiP9bv5.Add(rebar4);
								}
								return;
							}
							catch (Exception ex4)
							{
								System.Windows.MessageBox.Show($"TopAdd Error at support {startSupportIndex} (stepped): {ex4.Message}");
								return;
							}
						}
						System.Windows.MessageBox.Show($"TopAdd at support {startSupportIndex} (stepped): Bar too short ({num36:F0}mm)");
						return;
					}
					double num37 = ((num34 >= MinBendLength) ? num34 : MinBendLength);
					rebarSetModel_0.AnchorXLeft = Math.Round(num37 / 50.0) * 50.0;
					if (rebarSetModel_0.AnchorXLeft < MinBendLength)
					{
						rebarSetModel_0.AnchorXLeft = MinBendLength;
					}
					XYZ xYZ17 = new XYZ(xYZ5.X, xYZ5.Y, num30) + xYZ3 * num12 + xYZ2 * num32;
					List<Curve> list_3 = new List<Curve>();
					XYZ xyz_9 = xYZ17 + new XYZ(0.0, 0.0, num34 * num);
					O7VHNnmdOoH(list_3, xyz_9, xYZ17);
					O7VHNnmdOoH(list_3, xYZ17, xYZ10);
					O7VHNnmdOoH(list_3, xYZ10, xYZ12);
					if (!(rebarSetModel_0.AnchorXRight <= 0.0))
					{
						double z5 = rebarSetModel_0.AnchorXRight * num;
						XYZ xyz_10 = xYZ12 + new XYZ(0.0, 0.0, z5);
						O7VHNnmdOoH(list_3, xYZ12, xyz_10);
					}
					List<Curve> list5 = uoxHNsDfGgt(list_3);
					if (list5.Count <= 0)
					{
						return;
					}
					try
					{
						if (xYZ13.IsZeroLength())
						{
							xYZ13 = new XYZ(0.0, 1.0, 0.0);
						}
						Rebar rebar5 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ13, list5, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar5 != null)
						{
							if (rebarSetModel_0.Quantity > 1)
							{
								rebar5.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(rebarSetModel_0.Quantity, num11, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
							}
							UOFHNfHPTce(rebar5, element);
							LFYHZiP9bv5.Add(rebar5);
						}
						return;
					}
					catch (Exception)
					{
						return;
					}
				}
			}
			else
			{
				xYZ7 = xYZ5 - xYZ2 * num14;
				xYZ8 = xYZ5 + xYZ2 * num18;
				num21 = num19;
				if (num21 > 0.0 && num21 < MinBendLength)
				{
					num21 = MinBendLength;
				}
			}
		}
		else
		{
			double num38 = (num3 - 2.0 * ConcreteCover) * num;
			double num39 = MinBendLength * num;
			if (num38 < num39)
			{
				num38 = num39;
			}
			xYZ7 = xYZ5 + xYZ2 * num13;
			xYZ8 = xYZ6 + xYZ2 * num15;
			num20 = num38 * 304.8;
			if (num20 > 0.0 && num20 < MinBendLength)
			{
				num20 = MinBendLength;
			}
		}
		if (!(num20 <= 0.0) && rebarSetModel_0.AnchorXLeft < num20)
		{
			rebarSetModel_0.AnchorXLeft = Math.Round(num20 / 50.0) * 50.0;
		}
		if (!(num21 <= 0.0) && rebarSetModel_0.AnchorXRight < num21)
		{
			rebarSetModel_0.AnchorXRight = Math.Round(num21 / 50.0) * 50.0;
		}
		double arrayLength = num11;
		int num40 = rebarSetModel_0.Quantity;
		if (!(width >= 150.0))
		{
			num40 = 1;
		}
		double num41;
		if (num40 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num41 = num12;
				arrayLength = num11;
			}
			else
			{
				double num42 = num11 / (2.0 * (double)num40);
				num41 = num12 - num42;
				arrayLength = 2.0 * num42;
			}
		}
		else
		{
			num41 = 0.0;
		}
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ3 * num41;
		xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, z) + xYZ3 * num41;
		List<Curve> list6 = new List<Curve>();
		double num43 = rebarSetModel_0.AnchorXLeft;
		double num44 = rebarSetModel_0.AnchorXRight;
		if (AnchorAtBeamHeight)
		{
			double concreteCover = ConcreteCover;
			double num45 = num3 - 2.0 * concreteCover;
			if (!(num45 >= MinBendLength))
			{
				num45 = MinBendLength;
			}
			if (!(num43 <= 0.0))
			{
				num43 = num45;
			}
			if (num44 > 0.0)
			{
				num44 = num45;
			}
		}
		if (!(num43 <= 0.0))
		{
			double z6 = num43 * num;
			XYZ xyz_11 = xYZ7 + new XYZ(0.0, 0.0, z6);
			Line line = RBRHjz5no4r(xyz_11, xYZ7);
			if (line != null)
			{
				list6.Add(line);
			}
		}
		Line line2 = RBRHjz5no4r(xYZ7, xYZ8);
		if (!(line2 != null))
		{
			return;
		}
		list6.Add(line2);
		if (!(num44 <= 0.0))
		{
			double z7 = num44 * num;
			XYZ xyz_12 = xYZ8 + new XYZ(0.0, 0.0, z7);
			Line line3 = RBRHjz5no4r(xYZ8, xyz_12);
			if (line3 != null)
			{
				list6.Add(line3);
			}
		}
		try
		{
			XYZ xYZ18 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ2);
			if (xYZ18.IsZeroLength())
			{
				xYZ18 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ2);
				if (xYZ18.IsZeroLength())
				{
					xYZ18 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ18 = xYZ18.Normalize();
			List<Curve> list7 = uoxHNsDfGgt(list6);
			_ = xYZ7.DistanceTo(xYZ8) * 304.8;
			if (list7.Count <= 0)
			{
				return;
			}
			Rebar rebar6 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ18, list7, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar6 != null)
			{
				if (num40 > 1)
				{
					rebar6.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num40, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				UOFHNfHPTce(rebar6, element, rebarSetModel_0);
				LFYHZiP9bv5.Add(rebar6);
			}
		}
		catch (Exception)
		{
		}
	}

	private void rFyHmQXpSTa(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_20)
	{
		double num = 0.0032808398950131233;
		int startSupportIndex = rebarSetModel_0.StartSupportIndex;
		if (startSupportIndex < 0 || startSupportIndex >= rjUHcFxqMRN.Spans.Count)
		{
			return;
		}
		BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[startSupportIndex];
		Element beamElement = beamSpanModel.BeamElement;
		if (beamElement == null)
		{
			return;
		}
		XYZ startPoint = beamSpanModel.StartPoint;
		XYZ endPoint = beamSpanModel.EndPoint;
		XYZ xYZ = (endPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		double width = beamSpanModel.Width;
		if (!(beamSpanModel.Height <= 0.0))
		{
			_ = beamSpanModel.Height;
		}
		double num2 = beamSpanModel.LeftSupportWidth * num;
		double num3 = beamSpanModel.RightSupportWidth * num;
		XYZ xYZ2 = startPoint + xYZ * (num2 / 2.0);
		XYZ xYZ3 = endPoint - xYZ * (num3 / 2.0);
		XYZ xYZ4 = (xYZ2 + xYZ3) / 2.0;
		XYZ source = new XYZ(0.0, 0.0, 1.0);
		XYZ xYZ5 = xYZ.CrossProduct(source).Normalize();
		if (xYZ5.IsZeroLength())
		{
			xYZ5 = new XYZ(1.0, 0.0, 0.0);
		}
		double num4 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ6 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(xYZ4, xYZ).Project(xYZ6);
				if (intersectionResult != null)
				{
					num4 = (xYZ6 - intersectionResult.XYZPoint).DotProduct(xYZ5);
				}
			}
		}
		catch
		{
		}
		xYZ4 += xYZ5 * num4;
		double num5 = (ConcreteCover + StirrupDiameter + double_20 / 2.0 + (double)(rebarSetModel_0.LayerIndex - 1) * LayerSpacing) * num;
		double z = WluHNHyCCji(beamElement, xYZ4, bool_22: true) - num5;
		double num6 = width * num;
		double num7 = ConcreteCover * num;
		double num8 = StirrupDiameter * num;
		double num9 = double_20 * num;
		double num10 = num6 - 2.0 * num7 - 2.0 * num8 - num9;
		double num11 = num10 / 2.0;
		double num12 = rebarSetModel_0.AnchorLeft * num;
		double num13 = rebarSetModel_0.AnchorRight * num;
		XYZ xYZ7 = xYZ4 - xYZ * num12;
		XYZ xYZ8 = xYZ4 + xYZ * num13;
		double arrayLength = num10;
		int num14 = rebarSetModel_0.Quantity;
		if (!(width >= 150.0))
		{
			num14 = 1;
		}
		double num15;
		if (num14 != 1)
		{
			if (rebarSetModel_0.LayerIndex != 1)
			{
				num15 = num11;
				arrayLength = num10;
			}
			else
			{
				double num16 = num10 / (2.0 * (double)num14);
				num15 = num11 - num16;
				arrayLength = 2.0 * num16;
			}
		}
		else
		{
			num15 = 0.0;
		}
		xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ5 * num15;
		xYZ8 = new XYZ(xYZ8.X, xYZ8.Y, z) + xYZ5 * num15;
		List<Curve> list = new List<Curve>();
		rebarSetModel_0.AnchorXLeft = 0.0;
		rebarSetModel_0.AnchorXRight = 0.0;
		if (!(rebarSetModel_0.AnchorXLeft <= 0.0))
		{
			double anchorXLeft = rebarSetModel_0.AnchorXLeft;
			double z2 = ((anchorXLeft >= MinBendLength) ? anchorXLeft : MinBendLength) * num;
			XYZ xyz_ = xYZ7 + new XYZ(0.0, 0.0, z2);
			Line line = RBRHjz5no4r(xyz_, xYZ7);
			if (line != null)
			{
				list.Add(line);
			}
		}
		Line line2 = RBRHjz5no4r(xYZ7, xYZ8);
		if (!(line2 != null))
		{
			return;
		}
		list.Add(line2);
		if (rebarSetModel_0.AnchorXRight > 0.0)
		{
			double anchorXRight = rebarSetModel_0.AnchorXRight;
			double z3 = ((anchorXRight >= MinBendLength) ? anchorXRight : MinBendLength) * num;
			XYZ xyz_2 = xYZ8 + new XYZ(0.0, 0.0, z3);
			Line line3 = RBRHjz5no4r(xYZ8, xyz_2);
			if (line3 != null)
			{
				list.Add(line3);
			}
		}
		try
		{
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ9 = new XYZ(0.0, 0.0, 1.0).CrossProduct(xYZ);
			if (xYZ9.IsZeroLength())
			{
				xYZ9 = new XYZ(1.0, 0.0, 0.0).CrossProduct(xYZ);
				if (xYZ9.IsZeroLength())
				{
					xYZ9 = new XYZ(0.0, 1.0, 0.0);
				}
			}
			xYZ9 = xYZ9.Normalize();
			List<Curve> list2 = uoxHNsDfGgt(list);
			if (list2.Count <= 0)
			{
				return;
			}
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, beamElement, xYZ9, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num14 > 1)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(num14, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				UOFHNfHPTce(rebar, beamElement, rebarSetModel_0);
				LFYHZiP9bv5.Add(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	private void F3MHm6DT3GE()
	{
		if (rjUHcFxqMRN?.Spans == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		double num = ((SupportReinforcementDivisor <= 0.0) ? 5.0 : SupportReinforcementDivisor);
		int num2 = rjUHcFxqMRN.Spans.Count + 1;
		using (StreamWriter streamWriter = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "DamMong_TopAdd_Debug.log"), append: false))
		{
			streamWriter.WriteLine($"=== RecalculateSupportReinforcement: divisor={num}, numSupports={num2} ===");
			streamWriter.WriteLine($"SupportReinforcementDivisor (L/n setting) = {SupportReinforcementDivisor}");
			foreach (RebarSetModel item in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopAdd))
			{
				int startSupportIndex = item.StartSupportIndex;
				if (startSupportIndex < 0 || startSupportIndex > rjUHcFxqMRN.Spans.Count)
				{
					continue;
				}
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				if (startSupportIndex != 0)
				{
					if (startSupportIndex != num2 - 1)
					{
						BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[startSupportIndex - 1];
						BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[startSupportIndex];
						num5 = Math.Max(0.0, beamSpanModel.Length - beamSpanModel.LeftSupportWidth / 2.0 - beamSpanModel.RightSupportWidth / 2.0);
						num6 = Math.Max(0.0, beamSpanModel2.Length - beamSpanModel2.LeftSupportWidth / 2.0 - beamSpanModel2.RightSupportWidth / 2.0);
						num3 = Math.Round(num5 / num / 50.0) * 50.0;
						num4 = Math.Round(num6 / num / 50.0) * 50.0;
						if (ExtendTopAddAtConsol)
						{
							if (startSupportIndex == 1 && rjUHcFxqMRN.Spans.Count > 0)
							{
								BeamSpanModel beamSpanModel3 = rjUHcFxqMRN.Spans[0];
								if (beamSpanModel3.LeftSupportWidth <= ConcreteCover + 5.0 || beamSpanModel3.LeftSupportHeight > 0.0)
								{
									num3 = beamSpanModel3.Length - beamSpanModel3.LeftSupportWidth / 2.0;
								}
							}
							if (startSupportIndex == num2 - 2 && rjUHcFxqMRN.Spans.Count > 1)
							{
								BeamSpanModel beamSpanModel4 = rjUHcFxqMRN.Spans[rjUHcFxqMRN.Spans.Count - 1];
								if (!(beamSpanModel4.RightSupportWidth > ConcreteCover + 5.0) || beamSpanModel4.RightSupportHeight > 0.0)
								{
									num4 = beamSpanModel4.Length - beamSpanModel4.RightSupportWidth / 2.0;
								}
							}
						}
					}
					else
					{
						BeamSpanModel beamSpanModel5 = rjUHcFxqMRN.Spans[startSupportIndex - 1];
						num5 = Math.Max(0.0, beamSpanModel5.Length - beamSpanModel5.LeftSupportWidth / 2.0 - beamSpanModel5.RightSupportWidth / 2.0);
						num3 = Math.Round(num5 / num / 50.0) * 50.0;
					}
				}
				else
				{
					BeamSpanModel beamSpanModel6 = rjUHcFxqMRN.Spans[0];
					num6 = Math.Max(0.0, beamSpanModel6.Length - beamSpanModel6.LeftSupportWidth / 2.0 - beamSpanModel6.RightSupportWidth / 2.0);
					num4 = Math.Round(num6 / num / 50.0) * 50.0;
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
		RefreshRebarList();
	}

	private void caYHmriwnHs()
	{
		if (rjUHcFxqMRN?.Spans == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		double num = ((MidspanReinforcementDivisor <= 0.0) ? 5.0 : MidspanReinforcementDivisor);
		foreach (RebarSetModel item in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd))
		{
			int startSupportIndex = item.StartSupportIndex;
			if (startSupportIndex >= 0 && startSupportIndex < rjUHcFxqMRN.Spans.Count)
			{
				BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[startSupportIndex];
				double length = beamSpanModel.Length;
				double num2 = length - beamSpanModel.LeftSupportWidth / 2.0 - beamSpanModel.RightSupportWidth / 2.0;
				double num3 = num2 / num;
				double num4 = num2 - 2.0 * num3;
				if (!(num4 >= 0.0))
				{
					num4 = num2 * 0.5;
				}
				num4 = Math.Round(num4 / 50.0) * 50.0;
				double num5 = (length - num4) / 2.0;
				double num6 = (length - num4) / 2.0;
				item.AnchorLeft = Math.Round(num5 / 10.0) * 10.0;
				item.AnchorRight = Math.Round(num6 / 10.0) * 10.0;
				item.AnchorXLeft = 0.0;
				item.AnchorXRight = 0.0;
			}
		}
		RefreshRebarList();
	}

	private void By1HmXb4DDa(object sender, PropertyChangedEventArgs e)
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
					caYHmriwnHs();
				}
			}
			else
			{
				F3MHm6DT3GE();
			}
			if (e.PropertyName == "Diameter")
			{
				RebarSetModel currentRebarSet = CurrentRebarSet;
				if (currentRebarSet != null && currentRebarSet.Type == BeamRebarType.Stirrup)
				{
					mdMHm2F271t(CurrentRebarSet);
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
				jdDHm0nBO84(CurrentRebarSet);
			}
		}
		UpdateCanvas();
	}

	private void jdDHm0nBO84(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null || rjUHcFxqMRN == null)
		{
			return;
		}
		foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
		{
			if (rebarSet.Type == BeamRebarType.Stirrup && rebarSet != rebarSetModel_0)
			{
				rebarSet.PropertyChanged -= By1HmXb4DDa;
				rebarSet.SelectedHookStart = rebarSetModel_0.SelectedHookStart;
				rebarSet.SelectedHookEnd = rebarSetModel_0.SelectedHookEnd;
				rebarSet.PropertyChanged += By1HmXb4DDa;
			}
		}
	}

	private void mdMHm2F271t(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0 == null || rjUHcFxqMRN == null)
		{
			return;
		}
		foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
		{
			if (rebarSet.Type == BeamRebarType.Stirrup && rebarSet != rebarSetModel_0)
			{
				rebarSet.PropertyChanged -= By1HmXb4DDa;
				rebarSet.Diameter = rebarSetModel_0.Diameter;
				rebarSet.PropertyChanged += By1HmXb4DDa;
			}
		}
	}

	private void RecalculateAnchorage(RebarSetModel rb)
	{
		if (rb == null || rjUHcFxqMRN == null || !rb.IsAutoAnchor || !double.TryParse(rb.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
		{
			return;
		}
		if (rb.Type != BeamRebarType.TopAdd)
		{
			if (rb.Type != BeamRebarType.BottomAdd)
			{
				double num = 30.0;
				bool bool_;
				if (bool_ = rb.Type.ToString().Contains("Top"))
				{
					num = TopAnchorMultiplier;
				}
				else if (rb.Type.ToString().Contains("Bottom"))
				{
					num = BottomAnchorMultiplier;
				}
				double num2 = num * result;
				double double_ = num2;
				double double_2 = 0.0;
				vcZHNuHmLHc(ref double_, ref double_2, rb.StartSupportIndex, bool_);
				double double_3 = num2;
				double double_4 = 0.0;
				vcZHNuHmLHc(ref double_3, ref double_4, rb.EndSupportIndex, bool_);
				if (AnchorAtBeamHeight)
				{
					double num3 = rjUHcFxqMRN.BeamHeight;
					if (num3 <= 0.0)
					{
						num3 = 500.0;
					}
					double_ = num2;
					double_3 = num2;
					double num4 = num3 - 2.0 * ConcreteCover - result;
					if (num4 < MinBendLength)
					{
						num4 = MinBendLength;
					}
					double_2 = Math.Round(num4);
					double_4 = Math.Round(num4);
				}
				rb.AnchorLeft = double_;
				rb.AnchorXLeft = double_2;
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
		int startSupportIndex = rb.StartSupportIndex;
		if (rjUHcFxqMRN?.Spans == null || rjUHcFxqMRN.Spans.Count == 0 || startSupportIndex < 0 || startSupportIndex > rjUHcFxqMRN.Spans.Count)
		{
			return;
		}
		if (!AnchorAtBeamHeight)
		{
			double num5 = BottomAnchorMultiplier * result;
			if (rb.StartSupportIndex == 0)
			{
				double double_5 = 0.0;
				double double_6 = num5;
				vcZHNuHmLHc(ref double_6, ref double_5, 0, bool_22: true, TopAddEdgeOffset);
				rb.AnchorLeft += double_6;
				rb.AnchorXLeft = double_5;
				rb.AnchorXRight = 0.0;
			}
			else if (rb.StartSupportIndex < rjUHcFxqMRN.Spans.Count)
			{
				double double_7 = 0.0;
				double double_8 = num5;
				vcZHNuHmLHc(ref double_8, ref double_7, rb.StartSupportIndex, bool_22: true, TopAddEdgeOffset);
				rb.AnchorXLeft = double_7;
				rb.AnchorXRight = double_7;
				if (!ExtendTopAddAtConsol)
				{
					return;
				}
				int num6 = rjUHcFxqMRN.Spans.Count + 1;
				if (startSupportIndex > 0 && startSupportIndex < rjUHcFxqMRN.Spans.Count)
				{
					BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[startSupportIndex - 1];
					BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[startSupportIndex];
					if (startSupportIndex == 1 && (!(beamSpanModel.LeftSupportWidth > ConcreteCover + 5.0) || beamSpanModel.LeftSupportHeight > 0.0))
					{
						double double_9 = 0.0;
						double double_10 = num5;
						vcZHNuHmLHc(ref double_10, ref double_9, 0, bool_22: true, TopAddEdgeOffset);
						rb.AnchorXLeft = double_9;
					}
					if (startSupportIndex == num6 - 2 && (!(beamSpanModel2.RightSupportWidth > ConcreteCover + 5.0) || beamSpanModel2.RightSupportHeight > 0.0))
					{
						double double_11 = 0.0;
						double double_12 = num5;
						vcZHNuHmLHc(ref double_12, ref double_11, num6 - 1, bool_22: true, TopAddEdgeOffset);
						rb.AnchorXRight = double_11;
					}
				}
			}
			else
			{
				double double_13 = 0.0;
				double double_14 = num5;
				vcZHNuHmLHc(ref double_14, ref double_13, rb.StartSupportIndex, bool_22: true, TopAddEdgeOffset);
				rb.AnchorRight += double_14;
				rb.AnchorXLeft = 0.0;
				rb.AnchorXRight = double_13;
			}
		}
		else
		{
			rb.AnchorXLeft = 0.0;
			rb.AnchorXRight = 0.0;
		}
	}

	private double JXSHmfXGCts(int int_14)
	{
		if (rjUHcFxqMRN?.Spans == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return 300.0;
		}
		if (int_14 <= 0)
		{
			return rjUHcFxqMRN.Spans[0].LeftSupportWidth;
		}
		int num = int_14 - 1;
		if (num < 0 || num >= rjUHcFxqMRN.Spans.Count)
		{
			return rjUHcFxqMRN.Spans.Last().RightSupportWidth;
		}
		return rjUHcFxqMRN.Spans[num].RightSupportWidth;
	}

	private double TX7HmIDaNZe(int int_14)
	{
		if (rjUHcFxqMRN?.Spans == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return 0.0;
		}
		if (int_14 <= 0)
		{
			return rjUHcFxqMRN.Spans[0].LeftSupportHeight;
		}
		int num = int_14 - 1;
		if (num < 0 || num >= rjUHcFxqMRN.Spans.Count)
		{
			return rjUHcFxqMRN.Spans.Last().RightSupportHeight;
		}
		return rjUHcFxqMRN.Spans[num].RightSupportHeight;
	}

	private void OciHmySTuCj()
	{
		foreach (RebarSetModel item in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopMain).ToList())
		{
			rjUHcFxqMRN.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		if (TopMainQuantity > 0)
		{
			double double_ = TopAnchorMultiplier * (double)TopMainDiameter;
			int int_ = 0;
			for (int num = 0; num < rjUHcFxqMRN.Spans.Count; num++)
			{
				BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[num];
				bool flag = false;
				if (num > 0)
				{
					BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[num - 1];
					XYZ endPoint = beamSpanModel2.EndPoint;
					double num2 = WluHNHyCCji(beamSpanModel2.BeamElement, endPoint, bool_22: true);
					XYZ startPoint = beamSpanModel.StartPoint;
					if (Math.Abs(WluHNHyCCji(beamSpanModel.BeamElement, startPoint, bool_22: true) - num2) * 304.8 > 51.0)
					{
						flag = true;
					}
				}
				if (flag)
				{
					R5SHmS9I1tG(int_, num, double_, BeamRebarType.TopMain, TopMainQuantity, TopMainDiameter);
					int_ = num;
				}
			}
			R5SHmS9I1tG(int_, rjUHcFxqMRN.Spans.Count, double_, BeamRebarType.TopMain, TopMainQuantity, TopMainDiameter);
		}
		foreach (RebarSetModel item2 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.BottomMain).ToList())
		{
			rjUHcFxqMRN.RebarSets.Remove(item2);
			if (RebarList.Contains(item2))
			{
				RebarList.Remove(item2);
			}
		}
		if (BottomMainQuantity > 0)
		{
			double double_2 = BottomAnchorMultiplier * (double)BottomMainDiameter;
			int int_2 = 0;
			for (int num3 = 0; num3 < rjUHcFxqMRN.Spans.Count; num3++)
			{
				BeamSpanModel beamSpanModel3 = rjUHcFxqMRN.Spans[num3];
				bool flag2 = false;
				if (num3 > 0)
				{
					BeamSpanModel beamSpanModel4 = rjUHcFxqMRN.Spans[num3 - 1];
					XYZ endPoint2 = beamSpanModel4.EndPoint;
					double num4 = WluHNHyCCji(beamSpanModel4.BeamElement, endPoint2, bool_22: false);
					XYZ startPoint2 = beamSpanModel3.StartPoint;
					if (Math.Abs(WluHNHyCCji(beamSpanModel3.BeamElement, startPoint2, bool_22: false) - num4) * 304.8 > 51.0)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					R5SHmS9I1tG(int_2, num3, double_2, BeamRebarType.BottomMain, BottomMainQuantity, BottomMainDiameter);
					int_2 = num3;
				}
			}
			R5SHmS9I1tG(int_2, rjUHcFxqMRN.Spans.Count, double_2, BeamRebarType.BottomMain, BottomMainQuantity, BottomMainDiameter);
		}
		RefreshRebarList();
	}

	private void R5SHmS9I1tG(int int_14, int int_15, double double_20, BeamRebarType beamRebarType_1, int int_16, int int_17)
	{
		if (int_15 <= int_14)
		{
			return;
		}
		double num = JXSHmfXGCts(int_14);
		double num2 = JXSHmfXGCts(int_15);
		bool flag = beamRebarType_1.ToString().Contains("Top");
		double num3 = 0.0;
		double num4 = 0.0;
		BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[int_14];
		bool flag2 = (int_14 == 0 && (!(num > ConcreteCover) || beamSpanModel.LeftSupportHeight > 0.0)) || (int_14 > 0 && (!(rjUHcFxqMRN.Spans[int_14 - 1].RightSupportWidth > ConcreteCover) || rjUHcFxqMRN.Spans[int_14 - 1].RightSupportHeight > 0.0));
		if (flag & flag2)
		{
			num3 = Math.Max(val2: Math.Round((((int_14 == 0) ? beamSpanModel.Height : rjUHcFxqMRN.Spans[int_14 - 1].Height) - 2.0 * ConcreteCover) / 10.0) * 10.0, val1: MinBendLength);
		}
		else
		{
			num3 = double_20 - (num - ConcreteCover);
			if (num3 < 0.0)
			{
				num3 = 0.0;
			}
		}
		BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[int_15 - 1];
		if (flag & ((int_15 == rjUHcFxqMRN.Spans.Count && (!(num2 > ConcreteCover) || beamSpanModel2.RightSupportHeight > 0.0)) || (int_15 < rjUHcFxqMRN.Spans.Count && (!(rjUHcFxqMRN.Spans[int_15 - 1].RightSupportWidth > ConcreteCover) || rjUHcFxqMRN.Spans[int_15 - 1].RightSupportHeight > 0.0))))
		{
			double num5 = ((int_15 != rjUHcFxqMRN.Spans.Count) ? rjUHcFxqMRN.Spans[int_15 - 1].Height : beamSpanModel2.Height);
			num4 = Math.Max(MinBendLength, Math.Round((num5 - 2.0 * ConcreteCover) / 10.0) * 10.0);
		}
		else
		{
			num4 = double_20 - (num2 - ConcreteCover);
			if (num4 < 0.0)
			{
				num4 = 0.0;
			}
		}
		RebarSetModel rebarSetModel = new RebarSetModel
		{
			Type = beamRebarType_1,
			Quantity = int_16,
			Diameter = "D" + int_17,
			StartSupportIndex = int_14,
			EndSupportIndex = int_15,
			AnchorLeft = double_20,
			AnchorRight = double_20,
			AnchorXLeft = num3,
			AnchorXRight = num4,
			LayerIndex = 1
		};
		if (!AnchorAtBeamHeight)
		{
			if (beamRebarType_1 == BeamRebarType.BottomAdd)
			{
				rebarSetModel.AnchorXLeft = 0.0;
				rebarSetModel.AnchorXRight = 0.0;
			}
		}
		else if (beamRebarType_1 == BeamRebarType.TopMain || beamRebarType_1 == BeamRebarType.BottomMain)
		{
			double num6 = rjUHcFxqMRN.BeamHeight;
			if (int_14 < rjUHcFxqMRN.Spans.Count)
			{
				num6 = rjUHcFxqMRN.Spans[int_14].Height;
			}
			if (!(num6 > 0.0))
			{
				num6 = 500.0;
			}
			double num7 = num6 - 2.0 * ConcreteCover - (double)int_17;
			if (num7 < MinBendLength)
			{
				num7 = MinBendLength;
			}
			rebarSetModel.AnchorXLeft = Math.Round(num7);
			rebarSetModel.AnchorXRight = Math.Round(num7);
		}
		else if (beamRebarType_1 == BeamRebarType.TopAdd || beamRebarType_1 == BeamRebarType.BottomAdd)
		{
			rebarSetModel.AnchorXLeft = 0.0;
			rebarSetModel.AnchorXRight = 0.0;
		}
		rjUHcFxqMRN.RebarSets.Add(rebarSetModel);
	}

	private void RecalculateAnchorsForGroup(BeamGroupModel group)
	{
		if (group == null || group.Spans.Count == 0)
		{
			return;
		}
		double num = ((SupportReinforcementDivisor <= 0.0) ? 4.0 : SupportReinforcementDivisor);
		double num2 = ((MidspanReinforcementDivisor <= 0.0) ? 6.0 : MidspanReinforcementDivisor);
		foreach (RebarSetModel rebarSet in group.RebarSets)
		{
			if (!double.TryParse(rebarSet.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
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
					double num3 = (rebarSet.AnchorRight = (rebarSet.AnchorLeft = ((rebarSet.Type == BeamRebarType.TopMain) ? TopAnchorMultiplier : BottomAnchorMultiplier) * result - 0.5 * result));
					BeamSpanModel beamSpanModel = group.Spans[0];
					double num6 = YNFHN9Z9cIa(group, rebarSet.StartSupportIndex);
					if (rebarSet.StartSupportIndex == 0)
					{
						if (beamSpanModel.LeftSupportWidth > ConcreteCover && !(beamSpanModel.LeftSupportHeight > 0.0))
						{
							double num7 = num3 - (num6 - ConcreteCover);
							rebarSet.AnchorXLeft = ((num7 <= 0.0) ? 0.0 : Math.Round(num7));
						}
						else
						{
							double height = beamSpanModel.Height;
							rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round((height - 2.0 * ConcreteCover) / 10.0) * 10.0);
						}
					}
					else if (rebarSet.StartSupportIndex > 0 && rebarSet.StartSupportIndex < group.Spans.Count)
					{
						BeamSpanModel beamSpanModel2 = group.Spans[rebarSet.StartSupportIndex];
						if (!(beamSpanModel2.LeftSupportWidth <= ConcreteCover) || beamSpanModel2.LeftSupportHeight > 0.0)
						{
							if (beamSpanModel2.LeftSupportHeight > 0.0)
							{
								double height2 = beamSpanModel2.Height;
								rebarSet.AnchorXLeft = Math.Max(MinBendLength, Math.Round((height2 - 2.0 * ConcreteCover) / 10.0) * 10.0);
							}
							else
							{
								num6 = beamSpanModel2.LeftSupportWidth;
								double num8 = num3 - (num6 - ConcreteCover);
								rebarSet.AnchorXLeft = ((num8 <= 0.0) ? 0.0 : Math.Round(num8));
							}
						}
						else
						{
							rebarSet.AnchorXLeft = 0.0;
						}
					}
					else
					{
						rebarSet.AnchorXLeft = 0.0;
					}
					BeamSpanModel beamSpanModel3 = group.Spans.Last();
					double num9 = YNFHN9Z9cIa(group, rebarSet.EndSupportIndex);
					if (rebarSet.EndSupportIndex != group.Spans.Count)
					{
						if (rebarSet.EndSupportIndex <= 0 || rebarSet.EndSupportIndex >= group.Spans.Count)
						{
							rebarSet.AnchorXRight = 0.0;
						}
						else
						{
							BeamSpanModel beamSpanModel4 = group.Spans[rebarSet.EndSupportIndex];
							if (!(beamSpanModel4.LeftSupportWidth <= ConcreteCover) || beamSpanModel4.LeftSupportHeight > 0.0)
							{
								if (beamSpanModel4.LeftSupportHeight > 0.0)
								{
									double height3 = beamSpanModel4.Height;
									rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round((height3 - 2.0 * ConcreteCover) / 10.0) * 10.0);
								}
								else
								{
									num9 = beamSpanModel4.LeftSupportWidth;
									double num10 = num3 - (num9 - ConcreteCover);
									rebarSet.AnchorXRight = ((num10 <= 0.0) ? 0.0 : Math.Round(num10));
								}
							}
							else
							{
								rebarSet.AnchorXRight = 0.0;
							}
						}
					}
					else if (!(beamSpanModel3.RightSupportWidth > ConcreteCover) || beamSpanModel3.RightSupportHeight > 0.0)
					{
						double height4 = beamSpanModel3.Height;
						rebarSet.AnchorXRight = Math.Max(MinBendLength, Math.Round((height4 - 2.0 * ConcreteCover) / 10.0) * 10.0);
					}
					else
					{
						double num11 = num3 - (num9 - ConcreteCover);
						rebarSet.AnchorXRight = ((num11 <= 0.0) ? 0.0 : Math.Round(num11));
					}
					if (AnchorAtBeamHeight)
					{
						double anchorRight = (rebarSet.AnchorLeft = ((rebarSet.Type == BeamRebarType.TopMain) ? TopAnchorMultiplier : BottomAnchorMultiplier) * result);
						rebarSet.AnchorRight = anchorRight;
						double num13 = ((group.Spans.Count <= 0) ? 500.0 : group.Spans[0].Height) - 2.0 * ConcreteCover - result;
						if (!(num13 >= MinBendLength))
						{
							num13 = MinBendLength;
						}
						if (rebarSet.Type != BeamRebarType.TopMain)
						{
							rebarSet.AnchorXLeft = 0.0;
							rebarSet.AnchorXRight = 0.0;
						}
						else
						{
							rebarSet.AnchorXLeft = Math.Round(num13);
							rebarSet.AnchorXRight = Math.Round(num13);
						}
					}
					if (ForceBottomBendHook && rebarSet.Type == BeamRebarType.BottomMain && group.Spans.Count > 0)
					{
						double num14 = ((BottomBendLength <= 0.0) ? 200.0 : BottomBendLength);
						if (rebarSet.StartSupportIndex == 0 && !(group.Spans[0].LeftSupportWidth < 10.0))
						{
							rebarSet.AnchorXLeft = num14;
						}
						if (rebarSet.EndSupportIndex == group.Spans.Count && group.Spans.Last().RightSupportWidth >= 10.0)
						{
							rebarSet.AnchorXRight = num14;
						}
					}
				}
				else
				{
					int startSupportIndex = rebarSet.StartSupportIndex;
					if (startSupportIndex >= 0 && startSupportIndex < group.Spans.Count)
					{
						double length = group.Spans[startSupportIndex].Length;
						double anchorRight2 = (rebarSet.AnchorLeft = Math.Round((length - 2.0 * (length / num2)) / 2.0 / 50.0) * 50.0);
						rebarSet.AnchorRight = anchorRight2;
						rebarSet.AnchorXLeft = 0.0;
						rebarSet.AnchorXRight = 0.0;
					}
				}
				continue;
			}
			int startSupportIndex2 = rebarSet.StartSupportIndex;
			if (startSupportIndex2 < 0 || startSupportIndex2 > group.Spans.Count)
			{
				continue;
			}
			double num16 = ((startSupportIndex2 > 0 && startSupportIndex2 <= group.Spans.Count) ? group.Spans[startSupportIndex2 - 1].Length : 0.0);
			double num17 = ((startSupportIndex2 >= 0 && startSupportIndex2 < group.Spans.Count) ? group.Spans[startSupportIndex2].Length : 0.0);
			double num18 = 0.0;
			double num19 = 0.0;
			if (startSupportIndex2 == 0)
			{
				num19 = Math.Round(num17 / num / 50.0) * 50.0;
			}
			else if (startSupportIndex2 != group.Spans.Count)
			{
				num18 = Math.Round(num16 / num / 50.0) * 50.0;
				num19 = Math.Round(num17 / num / 50.0) * 50.0;
			}
			else
			{
				num18 = Math.Round(num16 / num / 50.0) * 50.0;
			}
			if (!AnchorAtBeamHeight)
			{
				double num20 = BottomAnchorMultiplier * result;
				if (startSupportIndex2 != 0)
				{
					if (startSupportIndex2 != group.Spans.Count)
					{
						rebarSet.AnchorLeft = num18;
						rebarSet.AnchorRight = num19;
						rebarSet.AnchorXLeft = 0.0;
						rebarSet.AnchorXRight = 0.0;
						continue;
					}
					BeamSpanModel beamSpanModel5 = group.Spans.Last();
					double rightSupportWidth = beamSpanModel5.RightSupportWidth;
					double rightSupportHeight = beamSpanModel5.RightSupportHeight;
					double num21 = rightSupportWidth - ConcreteCover;
					if (num21 < 0.0)
					{
						num21 = 0.0;
					}
					double num22 = num20;
					double num23 = 0.0;
					if (rightSupportWidth >= 10.0)
					{
						if (rightSupportHeight <= 0.0)
						{
							double num24 = num20 - num21;
							if (!(num24 <= 0.0))
							{
								double num25 = Math.Round(num24);
								num23 = ((num25 >= MinBendLength) ? num25 : MinBendLength);
							}
							else
							{
								num23 = 0.0;
							}
						}
						else
						{
							double num26 = rightSupportHeight - 2.0 * ConcreteCover;
							if (num26 < MinBendLength)
							{
								num26 = MinBendLength;
							}
							double num27 = num20 - num21;
							if (num27 <= 0.0)
							{
								num23 = 0.0;
								num22 = num20;
							}
							else
							{
								if (!(num27 <= num26))
								{
									num27 = num26;
								}
								if (!(num27 >= MinBendLength))
								{
									num27 = MinBendLength;
								}
								if (!(num27 <= num26))
								{
									num27 = num26;
								}
								num23 = Math.Round(num27);
								num22 = num21 + num23;
							}
						}
					}
					else
					{
						double num28 = group.Spans.Last().Height - 2.0 * ConcreteCover;
						if (num28 < MinBendLength)
						{
							num28 = MinBendLength;
						}
						num23 = Math.Round(num28);
						num22 = 0.0;
					}
					rebarSet.AnchorLeft = num18;
					rebarSet.AnchorXLeft = 0.0;
					rebarSet.AnchorRight = num19 + num22;
					rebarSet.AnchorXRight = num23;
					continue;
				}
				BeamSpanModel beamSpanModel6 = group.Spans[0];
				double leftSupportWidth = beamSpanModel6.LeftSupportWidth;
				double leftSupportHeight = beamSpanModel6.LeftSupportHeight;
				double num29 = leftSupportWidth - ConcreteCover;
				if (num29 < 0.0)
				{
					num29 = 0.0;
				}
				double num30 = num20;
				double num31 = 0.0;
				if (leftSupportWidth >= 10.0)
				{
					if (leftSupportHeight <= 0.0)
					{
						double num32 = num20 - num29;
						if (num32 <= 0.0)
						{
							num31 = 0.0;
						}
						else
						{
							double num33 = Math.Round(num32);
							num31 = ((num33 >= MinBendLength) ? num33 : MinBendLength);
						}
					}
					else
					{
						double num34 = leftSupportHeight - 2.0 * ConcreteCover;
						if (num34 < MinBendLength)
						{
							num34 = MinBendLength;
						}
						double num35 = num20 - num29;
						if (!(num35 > 0.0))
						{
							num31 = 0.0;
							num30 = num20;
						}
						else
						{
							if (num35 > num34)
							{
								num35 = num34;
							}
							if (!(num35 >= MinBendLength))
							{
								num35 = MinBendLength;
							}
							if (num35 > num34)
							{
								num35 = num34;
							}
							num31 = Math.Round(num35);
							num30 = num29 + num31;
						}
					}
				}
				else
				{
					double num36 = ((group.Spans.Count <= 0) ? 500.0 : group.Spans[0].Height) - 2.0 * ConcreteCover;
					if (num36 < MinBendLength)
					{
						num36 = MinBendLength;
					}
					num31 = Math.Round(num36);
					num30 = 0.0;
				}
				rebarSet.AnchorLeft = num18 + num30;
				rebarSet.AnchorXLeft = num31;
				rebarSet.AnchorRight = num19;
				rebarSet.AnchorXRight = 0.0;
			}
			else
			{
				rebarSet.AnchorLeft = num18;
				rebarSet.AnchorRight = num19;
				rebarSet.AnchorXLeft = 0.0;
				rebarSet.AnchorXRight = 0.0;
			}
		}
		if (eyfH3m19btJ != null && group == eyfH3m19btJ)
		{
			F3MHm6DT3GE();
			caYHmriwnHs();
		}
	}

	public void vadHmWudvea(double double_20, double double_21)
	{
		if (CurrentMode != "StructuralStirrup" || rjUHcFxqMRN == null || rjUHcFxqMRN.Spans == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		int uZRZeUPN023 = 0;
		if (!string.IsNullOrEmpty(SelectedSectionView) && SelectedSectionView.StartsWith("Span"))
		{
			int.TryParse(SelectedSectionView.Replace("Span", "").Trim(), out var result);
			uZRZeUPN023 = result - 1;
		}
		if (uZRZeUPN023 < 0)
		{
			uZRZeUPN023 = 0;
		}
		if (uZRZeUPN023 >= rjUHcFxqMRN.Spans.Count)
		{
			uZRZeUPN023 = 0;
		}
		BeamStructuralStirrupModel beamStructuralStirrupModel = rjUHcFxqMRN.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == uZRZeUPN023);
		if (beamStructuralStirrupModel == null)
		{
			beamStructuralStirrupModel = new BeamStructuralStirrupModel
			{
				SpanIndex = uZRZeUPN023,
				SpanName = $"Span {uZRZeUPN023 + 1}",
				Diameter = "D8",
				SpacingSupport = 100.0,
				SpacingCenter = 200.0,
				HDiameter = "D8",
				HSpacing = 300.0
			};
			rjUHcFxqMRN.StructuralStirrupList.Add(beamStructuralStirrupModel);
		}
		SelectedStructuralStirrup = beamStructuralStirrupModel;
		if (!(double_21 < 10.0) && double_21 <= 38.0)
		{
			int PuUZeiiB0kZ = (int)Math.Floor(double_20 / 130.0);
			List<IGrouping<double, int>> list = (from i in (from i in Enumerable.Range(0, ATOH36jk8qS.Count)
					where (int)Math.Floor(ATOH36jk8qS[i].X / 130.0) == PuUZeiiB0kZ && i < CLDH3XOnTcC.Count
					select i).ToList()
				where CLDH3XOnTcC[i].Item2 && CLDH3XOnTcC[i].Item3 == 1
				group i by Math.Round(ATOH36jk8qS[i].X) into g
				orderby g.Key
				select g).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				double key = list[num].Key;
				if (Math.Abs(double_20 - key) < 18.0)
				{
					int item = num + 1;
					List<int> list2 = xbwHmuYG7qP(beamStructuralStirrupModel.VerticalIndicesString);
					List<Tuple<int, int>> list_ = FXNHm1ThxPq(beamStructuralStirrupModel.VerticalIndicesString);
					if (list2.Contains(item))
					{
						list2.Remove(item);
					}
					else
					{
						list2.Add(item);
					}
					list2.Sort();
					beamStructuralStirrupModel.VerticalIndicesString = kFQHm7bih4p(list2, list_);
					if (string.IsNullOrEmpty(beamStructuralStirrupModel.Diameter))
					{
						beamStructuralStirrupModel.Diameter = "D8";
					}
					SelectedVerticalStirrup = beamStructuralStirrupModel;
					JJDH3ru7EqO.Clear();
					bLvHmOa1mQG();
					return;
				}
			}
		}
		List<double> list3 = (from pt in ATOH36jk8qS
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
			double num5 = 40 + num4 * 130;
			if (double_20 >= num5 - 35.0 && double_20 <= num5 - 5.0)
			{
				int item2 = num2 + 1;
				List<int> list4 = xbwHmuYG7qP(beamStructuralStirrupModel.HorizontalIndicesString);
				if (!list4.Contains(item2))
				{
					list4.Add(item2);
				}
				else
				{
					list4.Remove(item2);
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
				JJDH3ru7EqO.Clear();
				bLvHmOa1mQG();
				return;
			}
		}
		double num6 = 25.0;
		int num7 = -1;
		double num8 = double.MaxValue;
		for (int num9 = 0; num9 < ATOH36jk8qS.Count; num9++)
		{
			RebarLabelAnchor rebarLabelAnchor = ATOH36jk8qS[num9];
			double num10 = Math.Sqrt(Math.Pow(rebarLabelAnchor.X - double_20, 2.0) + Math.Pow(rebarLabelAnchor.Y - double_21, 2.0));
			if (num10 < num6 && num10 < num8)
			{
				num8 = num10;
				num7 = num9;
			}
		}
		if (num7 == -1)
		{
			return;
		}
		if (JJDH3ru7EqO.Contains(num7))
		{
			JJDH3ru7EqO.Remove(num7);
			bLvHmOa1mQG();
			return;
		}
		JJDH3ru7EqO.Add(num7);
		bLvHmOa1mQG();
		if (JJDH3ru7EqO.Count == 2)
		{
			int int_ = JJDH3ru7EqO[0];
			int int_2 = JJDH3ru7EqO[1];
			JJDH3ru7EqO.Clear();
			bsnHm5P3yy9(beamStructuralStirrupModel, int_, int_2);
			bLvHmOa1mQG();
		}
	}

	private (int, int, int) oqRHm8Y3XAM(int int_14)
	{
		if (int_14 < 0 || int_14 >= ATOH36jk8qS.Count || int_14 >= CLDH3XOnTcC.Count)
		{
			return (-1, -1, -1);
		}
		RebarLabelAnchor p = ATOH36jk8qS[int_14];
		Tuple<double, bool, int> tuple = CLDH3XOnTcC[int_14];
		bool item = tuple.Item2;
		_ = tuple.Item3;
		int kHEZeTKA6GW = (int)Math.Floor(p.X / 130.0);
		int item2 = (from pt in ATOH36jk8qS
			group pt by Math.Round(pt.Y) into g
			orderby g.Key
			select g.Key).ToList().IndexOf(Math.Round(p.Y)) + 1;
		List<int> source = (from i in Enumerable.Range(0, ATOH36jk8qS.Count)
			where (int)Math.Floor(ATOH36jk8qS[i].X / 130.0) == kHEZeTKA6GW && i < CLDH3XOnTcC.Count
			select i).ToList();
		int num = -1;
		num = (item ? ((from i in source
			where CLDH3XOnTcC[i].Item2 && CLDH3XOnTcC[i].Item3 == 1
			group i by Math.Round(ATOH36jk8qS[i].X) into g
			orderby g.Key
			select g).ToList().FindIndex((IGrouping<double, int> g) => Math.Abs(g.Key - p.X) < 3.0) + 1) : ((from i in source
			where !CLDH3XOnTcC[i].Item2 && CLDH3XOnTcC[i].Item3 == 1
			group i by Math.Round(ATOH36jk8qS[i].X) into g
			orderby g.Key
			select g).ToList().FindIndex((IGrouping<double, int> g) => Math.Abs(g.Key - p.X) < 3.0) + 1));
		return (num, item2, kHEZeTKA6GW);
	}

	private void bsnHm5P3yy9(BeamStructuralStirrupModel beamStructuralStirrupModel_2, int int_14, int int_15)
	{
		if (beamStructuralStirrupModel_2 == null)
		{
			return;
		}
		(int, int, int) tuple = oqRHm8Y3XAM(int_14);
		(int, int, int) tuple2 = oqRHm8Y3XAM(int_15);
		if (tuple.Item2 > 0 && tuple.Item2 == tuple2.Item2 && Math.Abs(ATOH36jk8qS[int_14].Y - ATOH36jk8qS[int_15].Y) < 6.0)
		{
			int item = tuple.Item2;
			List<int> list = xbwHmuYG7qP(beamStructuralStirrupModel_2.HorizontalIndicesString);
			if (!list.Contains(item))
			{
				list.Add(item);
			}
			else
			{
				list.Remove(item);
			}
			list.Sort();
			beamStructuralStirrupModel_2.HorizontalIndicesString = string.Join(",", list);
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
			return;
		}
		var (num, _, _) = tuple;
		var (num2, _, _) = tuple2;
		if (num <= 0 || num2 <= 0)
		{
			return;
		}
		if (num == num2)
		{
			List<int> list2 = xbwHmuYG7qP(beamStructuralStirrupModel_2.VerticalIndicesString);
			List<Tuple<int, int>> list_ = FXNHm1ThxPq(beamStructuralStirrupModel_2.VerticalIndicesString);
			if (!list2.Contains(num))
			{
				list2.Add(num);
			}
			else
			{
				list2.Remove(num);
			}
			list2.Sort();
			beamStructuralStirrupModel_2.VerticalIndicesString = kFQHm7bih4p(list2, list_);
		}
		else
		{
			int FewZeZJQqiv = Math.Min(num, num2);
			int kJ8ZeP8VNAY = Math.Max(num, num2);
			List<int> list_2 = xbwHmuYG7qP(beamStructuralStirrupModel_2.VerticalIndicesString);
			List<Tuple<int, int>> list3 = FXNHm1ThxPq(beamStructuralStirrupModel_2.VerticalIndicesString);
			Tuple<int, int> tuple5 = list3.FirstOrDefault((Tuple<int, int> r) => r.Item1 == FewZeZJQqiv && r.Item2 == kJ8ZeP8VNAY);
			if (tuple5 == null)
			{
				list3.Add(Tuple.Create(FewZeZJQqiv, kJ8ZeP8VNAY));
			}
			else
			{
				list3.Remove(tuple5);
			}
			beamStructuralStirrupModel_2.VerticalIndicesString = kFQHm7bih4p(list_2, list3);
		}
		if (string.IsNullOrEmpty(beamStructuralStirrupModel_2.Diameter))
		{
			beamStructuralStirrupModel_2.Diameter = "D8";
		}
		SelectedVerticalStirrup = beamStructuralStirrupModel_2;
		OnPropertyChanged("SelectedVerticalStirrup");
		OnPropertyChanged("StructuralStirrupList");
	}

	private List<int> xbwHmuYG7qP(string string_24)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrWhiteSpace(string_24))
		{
			string[] array = string_24.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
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

	private List<Tuple<int, int>> FXNHm1ThxPq(string string_24)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		if (!string.IsNullOrWhiteSpace(string_24))
		{
			string[] array = string_24.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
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
					Tuple<int, int> swpZeJvpAH9 = Tuple.Create(Math.Min(result, result2), Math.Max(result, result2));
					if (!list.Any((Tuple<int, int> x) => x.Item1 == swpZeJvpAH9.Item1 && x.Item2 == swpZeJvpAH9.Item2))
					{
						list.Add(swpZeJvpAH9);
					}
				}
			}
			return list;
		}
		return list;
	}

	private string kFQHm7bih4p(List<int> list_5, List<Tuple<int, int>> list_6)
	{
		List<string> list = new List<string>();
		if (list_5 != null)
		{
			foreach (int item in list_5.OrderBy((int x) => x))
			{
				list.Add(item.ToString());
			}
		}
		if (list_6 != null)
		{
			foreach (Tuple<int, int> item2 in list_6.OrderBy((Tuple<int, int> x) => x.Item1))
			{
				list.Add($"{item2.Item1}-{item2.Item2}");
			}
		}
		return string.Join(",", list);
	}

	private void UpdateCanvas()
	{
		if (!JM4HcoU56Ec)
		{
			JM4HcoU56Ec = true;
			BeamBulkObservableCollection<PreviewLineItem> beamBulkObservableCollection = CanvasLines as BeamBulkObservableCollection<PreviewLineItem>;
			BeamBulkObservableCollection<PreviewTextItem> beamBulkObservableCollection2 = CanvasTexts as BeamBulkObservableCollection<PreviewTextItem>;
			BeamBulkObservableCollection<PreviewShapeItem> beamBulkObservableCollection3 = CanvasShapes as BeamBulkObservableCollection<PreviewShapeItem>;
			BeamBulkObservableCollection<PreviewLineItem> beamBulkObservableCollection4 = CurrentSectionLines as BeamBulkObservableCollection<PreviewLineItem>;
			BeamBulkObservableCollection<PreviewTextItem> beamBulkObservableCollection5 = CurrentSectionTexts as BeamBulkObservableCollection<PreviewTextItem>;
			beamBulkObservableCollection?.zNnnp4eo7FZ();
			beamBulkObservableCollection2?.zNnnp4eo7FZ();
			beamBulkObservableCollection3?.zNnnp4eo7FZ();
			beamBulkObservableCollection4?.zNnnp4eo7FZ();
			beamBulkObservableCollection5?.zNnnp4eo7FZ();
			try
			{
				QqNHmEbdjF1();
				bLvHmOa1mQG();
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
				JM4HcoU56Ec = false;
			}
		}
	}

	private void bLvHmOa1mQG()
	{
		BeamBulkObservableCollection<PreviewLineItem> beamBulkObservableCollection = CurrentSectionLines as BeamBulkObservableCollection<PreviewLineItem>;
		BeamBulkObservableCollection<PreviewTextItem> beamBulkObservableCollection2 = CurrentSectionTexts as BeamBulkObservableCollection<PreviewTextItem>;
		beamBulkObservableCollection?.zNnnp4eo7FZ();
		beamBulkObservableCollection2?.zNnnp4eo7FZ();
		try
		{
			CurrentSectionLines.Clear();
			CurrentSectionTexts.Clear();
			ATOH36jk8qS.Clear();
			CLDH3XOnTcC.Clear();
			if (string.IsNullOrEmpty(SelectedSectionView))
			{
				return;
			}
			int CpZZerZbeh5 = 0;
			if (SelectedSectionView.StartsWith("Span"))
			{
				int.TryParse(SelectedSectionView.Replace("Span", "").Trim(), out var result);
				CpZZerZbeh5 = result - 1;
			}
			if (CpZZerZbeh5 < 0)
			{
				CpZZerZbeh5 = 0;
			}
			if (CpZZerZbeh5 >= rjUHcFxqMRN.Spans.Count)
			{
				CpZZerZbeh5 = 0;
			}
			double num = 100.0;
			double num2 = 150.0;
			double num3 = 40.0;
			double double_ = num3;
			double double_2 = 170.0;
			double double_3 = 300.0;
			double num4 = rjUHcFxqMRN.Spans[CpZZerZbeh5].Width;
			if (!(num4 >= 100.0))
			{
				num4 = 200.0;
			}
			double num5 = num / num4;
			int bYmZe6iAXUN = CpZZerZbeh5;
			int mXhZeXSStYR = CpZZerZbeh5 + 1;
			string text = ((rjUHcFxqMRN.SupportLabels == null || bYmZe6iAXUN >= rjUHcFxqMRN.SupportLabels.Count) ? $"G{bYmZe6iAXUN + 1}" : rjUHcFxqMRN.SupportLabels[bYmZe6iAXUN]);
			string text2 = ((rjUHcFxqMRN.SupportLabels == null || mXhZeXSStYR >= rjUHcFxqMRN.SupportLabels.Count) ? $"G{mXhZeXSStYR + 1}" : rjUHcFxqMRN.SupportLabels[mXhZeXSStYR]);
			WXmHmg7PGHo(double_, num3, num, num2, text + " (Gối Trái)", num5, "1");
			WXmHmg7PGHo(double_2, num3, num, num2, $"Nhịp {CpZZerZbeh5 + 1}", num5, "2");
			WXmHmg7PGHo(double_3, num3, num, num2, text2 + " (Gối Phải)", num5, "3");
			List<RebarSetModel> source = rjUHcFxqMRN.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.TopMain || rebarSetModel.Type == BeamRebarType.BottomAdd).ToList();
			List<RebarSetModel> source2 = rjUHcFxqMRN.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.BottomMain || rebarSetModel.Type == BeamRebarType.TopAdd).ToList();
			List<RebarSetModel> list_ = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.TopMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex <= bYmZe6iAXUN && rebarSetModel.EndSupportIndex > bYmZe6iAXUN;
			}).ToList();
			List<RebarSetModel> list_2 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type == BeamRebarType.BottomMain)
				{
					if (rebarSetModel.StartSupportIndex > CpZZerZbeh5)
					{
						return false;
					}
					return rebarSetModel.EndSupportIndex > CpZZerZbeh5;
				}
				if (rebarSetModel.Type != BeamRebarType.TopAdd)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex == bYmZe6iAXUN && rebarSetModel.AnchorRight > 0.0;
			}).ToList();
			v8DHmaJDFCQ(list_, double_, num3, num, bool_22: true, num5);
			v8DHmaJDFCQ(list_2, double_, num3 + num2, num, bool_22: false, num5);
			List<RebarSetModel> list_3 = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type == BeamRebarType.TopMain)
				{
					if (rebarSetModel.StartSupportIndex > CpZZerZbeh5)
					{
						return false;
					}
					return rebarSetModel.EndSupportIndex > CpZZerZbeh5;
				}
				return rebarSetModel.Type == BeamRebarType.BottomAdd && rebarSetModel.StartSupportIndex == CpZZerZbeh5;
			}).ToList();
			List<RebarSetModel> list_4 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.BottomMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex <= CpZZerZbeh5 && rebarSetModel.EndSupportIndex > CpZZerZbeh5;
			}).ToList();
			v8DHmaJDFCQ(list_3, double_2, num3, num, bool_22: true, num5);
			v8DHmaJDFCQ(list_4, double_2, num3 + num2, num, bool_22: false, num5);
			List<RebarSetModel> list_5 = source.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type != BeamRebarType.TopMain)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex < mXhZeXSStYR && rebarSetModel.EndSupportIndex >= mXhZeXSStYR;
			}).ToList();
			List<RebarSetModel> list_6 = source2.Where((RebarSetModel rebarSetModel) =>
			{
				if (rebarSetModel.Type == BeamRebarType.BottomMain)
				{
					if (rebarSetModel.StartSupportIndex >= mXhZeXSStYR)
					{
						return false;
					}
					return rebarSetModel.EndSupportIndex >= mXhZeXSStYR;
				}
				if (rebarSetModel.Type != BeamRebarType.TopAdd)
				{
					return false;
				}
				return rebarSetModel.StartSupportIndex == mXhZeXSStYR && rebarSetModel.AnchorLeft > 0.0;
			}).ToList();
			v8DHmaJDFCQ(list_5, double_3, num3, num, bool_22: true, num5);
			v8DHmaJDFCQ(list_6, double_3, num3 + num2, num, bool_22: false, num5);
			List<RebarSetModel> list_7 = rjUHcFxqMRN.RebarSets.Where((RebarSetModel rebarSetModel) => rebarSetModel.Type == BeamRebarType.SideBar && rebarSetModel.StartSupportIndex <= CpZZerZbeh5 && rebarSetModel.EndSupportIndex > CpZZerZbeh5).ToList();
			MIxHmqHMXcY(list_7, double_, num3, num, num2, num5);
			MIxHmqHMXcY(list_7, double_2, num3, num, num2, num5);
			MIxHmqHMXcY(list_7, double_3, num3, num, num2, num5);
			if (!(CurrentMode == "StructuralStirrup"))
			{
				return;
			}
			if (JJDH3ru7EqO.Count == 1 && JJDH3ru7EqO[0] < ATOH36jk8qS.Count)
			{
				RebarLabelAnchor rebarLabelAnchor = ATOH36jk8qS[JJDH3ru7EqO[0]];
				fIcHmAD20jT(rebarLabelAnchor.X, rebarLabelAnchor.Y, 8.0, "Orange", CurrentSectionLines);
			}
			List<double> RcKZe0Ehqyi = (from p in ATOH36jk8qS
				group p by Math.Round(p.Y) into g
				orderby g.Key
				select g.Key).ToList();
			List<IGrouping<double, int>> list = (from int_14 in Enumerable.Range(0, ATOH36jk8qS.Count)
				group int_14 by Math.Floor(ATOH36jk8qS[int_14].X / 130.0)).ToList();
			foreach (IGrouping<double, int> item3 in list)
			{
				List<int> list2 = item3.ToList();
				if (list2.Count == 0)
				{
					continue;
				}
				List<IGrouping<double, int>> list3 = (from int_14 in list2
					where CLDH3XOnTcC[int_14].Item2 && CLDH3XOnTcC[int_14].Item3 == 1
					group int_14 by Math.Round(ATOH36jk8qS[int_14].X) into g
					orderby g.Key
					select g).ToList();
				for (int num6 = 0; num6 < list3.Count; num6++)
				{
					int index = list3[num6].First();
					RebarLabelAnchor rebarLabelAnchor2 = ATOH36jk8qS[index];
					CurrentSectionTexts.Add(new PreviewTextItem
					{
						X = rebarLabelAnchor2.X - 3.0,
						Y = num3 - 18.0,
						Text = (num6 + 1).ToString(),
						Color = "DarkGreen",
						FontSize = 11.0
					});
				}
				foreach (IGrouping<double, int> item4 in (from int_14 in list2
					group int_14 by Math.Round(ATOH36jk8qS[int_14].Y) into g
					orderby g.Key
					select g).ToList())
				{
					double x = item4.ToList().Min((int int_14) => ATOH36jk8qS[int_14].X) - ConcreteCover * num5 - 20.0;
					int num7 = RcKZe0Ehqyi.IndexOf(item4.Key) + 1;
					CurrentSectionTexts.Add(new PreviewTextItem
					{
						X = x,
						Y = item4.Key - 8.0,
						Text = num7.ToString(),
						Color = "DarkGreen",
						FontSize = 11.0
					});
				}
			}
			ObservableCollection<BeamStructuralStirrupModel> structuralStirrupList = rjUHcFxqMRN.StructuralStirrupList;
			object obj;
			if (structuralStirrupList != null)
			{
				obj = structuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => s.SpanIndex == CpZZerZbeh5);
				if (obj != null)
				{
					goto IL_06c8;
				}
			}
			else
			{
				obj = null;
			}
			obj = SelectedStructuralStirrup;
			goto IL_06c8;
			IL_06c8:
			BeamStructuralStirrupModel beamStructuralStirrupModel = (BeamStructuralStirrupModel)obj;
			if (beamStructuralStirrupModel == null)
			{
				return;
			}
			if ((beamStructuralStirrupModel.VerticalIndicesList != null && beamStructuralStirrupModel.VerticalIndicesList.Count > 0) || (beamStructuralStirrupModel.VerticalClosedRanges != null && beamStructuralStirrupModel.VerticalClosedRanges.Count > 0))
			{
				foreach (IGrouping<double, int> item5 in list)
				{
					List<int> source3 = item5.ToList();
					List<IGrouping<double, int>> list4 = (from int_14 in source3
						where CLDH3XOnTcC[int_14].Item2 && CLDH3XOnTcC[int_14].Item3 == 1
						group int_14 by Math.Round(ATOH36jk8qS[int_14].X) into g
						orderby g.Key
						select g).ToList();
					List<IGrouping<double, int>> list5 = (from int_14 in source3
						where !CLDH3XOnTcC[int_14].Item2 && CLDH3XOnTcC[int_14].Item3 == 1
						group int_14 by Math.Round(ATOH36jk8qS[int_14].X) into g
						orderby g.Key
						select g).ToList();
					int count = list4.Count;
					int count2 = list5.Count;
					List<Tuple<int, int>> list6 = new List<Tuple<int, int>>();
					if (beamStructuralStirrupModel.VerticalIndicesList != null)
					{
						foreach (int verticalIndices in beamStructuralStirrupModel.VerticalIndicesList)
						{
							list6.Add(new Tuple<int, int>(verticalIndices, verticalIndices));
						}
					}
					if (beamStructuralStirrupModel.VerticalClosedRanges != null)
					{
						foreach (Tuple<int, int> verticalClosedRange in beamStructuralStirrupModel.VerticalClosedRanges)
						{
							list6.Add(verticalClosedRange);
						}
					}
					foreach (Tuple<int, int> item6 in list6)
					{
						int item = item6.Item1;
						int item2 = item6.Item2;
						int index2 = Math.Min(item, Math.Max(0, count - 1));
						int index3 = Math.Min(item, Math.Max(0, count2 - 1));
						int index4 = Math.Min(item2, Math.Max(0, count - 1));
						int index5 = Math.Min(item2, Math.Max(0, count2 - 1));
						int num8 = ((count <= 0) ? (-1) : list4[index2].First());
						int num9 = ((count2 <= 0) ? (-1) : list5[index3].First());
						int num10 = ((count <= 0) ? (-1) : list4[index4].First());
						int num11 = ((count2 <= 0) ? (-1) : list5[index5].First());
						if (num8 >= 0 && num9 >= 0 && num10 >= 0 && num11 >= 0)
						{
							RebarLabelAnchor rebarLabelAnchor3 = ATOH36jk8qS[num8];
							RebarLabelAnchor rebarLabelAnchor4 = ATOH36jk8qS[num9];
							RebarLabelAnchor rebarLabelAnchor5 = ATOH36jk8qS[num10];
							_ = ATOH36jk8qS[num11];
							if (!beamStructuralStirrupModel.UseClosedStirrup)
							{
								double num12 = (rebarLabelAnchor3.X + rebarLabelAnchor5.X) / 2.0;
								CurrentSectionLines.Add(new PreviewLineItem
								{
									X1 = num12,
									Y1 = rebarLabelAnchor3.Y,
									X2 = num12,
									Y2 = rebarLabelAnchor4.Y,
									Stroke = "Magenta",
									Thickness = 2.0
								});
								continue;
							}
							double num13 = Math.Min(rebarLabelAnchor3.X, rebarLabelAnchor5.X) - 5.0;
							double num14 = Math.Max(rebarLabelAnchor3.X, rebarLabelAnchor5.X) + 5.0;
							double num15 = Math.Min(rebarLabelAnchor3.Y, rebarLabelAnchor4.Y) - 5.0;
							double num16 = Math.Max(rebarLabelAnchor3.Y, rebarLabelAnchor4.Y) + 5.0;
							CurrentSectionLines.Add(new PreviewLineItem
							{
								X1 = num13,
								Y1 = num15,
								X2 = num14,
								Y2 = num15,
								Stroke = "Magenta",
								Thickness = 2.0
							});
							CurrentSectionLines.Add(new PreviewLineItem
							{
								X1 = num14,
								Y1 = num15,
								X2 = num14,
								Y2 = num16,
								Stroke = "Magenta",
								Thickness = 2.0
							});
							CurrentSectionLines.Add(new PreviewLineItem
							{
								X1 = num14,
								Y1 = num16,
								X2 = num13,
								Y2 = num16,
								Stroke = "Magenta",
								Thickness = 2.0
							});
							CurrentSectionLines.Add(new PreviewLineItem
							{
								X1 = num13,
								Y1 = num16,
								X2 = num13,
								Y2 = num15,
								Stroke = "Magenta",
								Thickness = 2.0
							});
						}
					}
				}
			}
			if (beamStructuralStirrupModel.HorizontalIndicesList == null || beamStructuralStirrupModel.HorizontalIndicesList.Count <= 0)
			{
				return;
			}
			foreach (IGrouping<double, int> item7 in list)
			{
				List<IGrouping<double, int>> source4 = (from int_14 in item7.ToList()
					group int_14 by Math.Round(ATOH36jk8qS[int_14].Y) into g
					orderby g.Key
					select g).ToList();
				foreach (int h in beamStructuralStirrupModel.HorizontalIndicesList)
				{
					IGrouping<double, int> grouping = source4.FirstOrDefault((IGrouping<double, int> yg) => RcKZe0Ehqyi.IndexOf(yg.Key) == h);
					if (grouping == null)
					{
						continue;
					}
					List<int> list7 = grouping.ToList();
					if (list7.Count >= 2)
					{
						int index6 = list7.OrderBy((int int_14) => ATOH36jk8qS[int_14].X).First();
						int index7 = list7.OrderByDescending((int int_14) => ATOH36jk8qS[int_14].X).First();
						RebarLabelAnchor rebarLabelAnchor6 = ATOH36jk8qS[index6];
						RebarLabelAnchor rebarLabelAnchor7 = ATOH36jk8qS[index7];
						CurrentSectionLines.Add(new PreviewLineItem
						{
							X1 = rebarLabelAnchor6.X,
							Y1 = rebarLabelAnchor6.Y,
							X2 = rebarLabelAnchor7.X,
							Y2 = rebarLabelAnchor7.Y,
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

	private void MIxHmqHMXcY(List<RebarSetModel> list_5, double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		if (list_5.Count == 0 || SideBarLayers <= 0)
		{
			return;
		}
		double num = (ConcreteCover + StirrupDiameter) * double_24;
		double num2 = double_21 + num;
		double num3 = (double_21 + double_23 - num - num2) / (double)(SideBarLayers + 1);
		foreach (IGrouping<int, RebarSetModel> item in from x in list_5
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
				if (double.TryParse(item2.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
				{
					num6 = result;
				}
				double num7 = (ConcreteCover + StirrupDiameter + num6 / 2.0) * double_24;
				double double_25 = double_20 + num7;
				double double_26 = double_20 + double_22 - num7;
				double num8 = ConcreteCover * double_24;
				double num9 = double_20 + num8;
				double num10 = double_20 + double_22 - num8;
				double num11 = num5 - num6 / 2.0 * double_24;
				CurrentSectionLines.Add(new PreviewLineItem
				{
					X1 = num9,
					Y1 = num11,
					X2 = num10,
					Y2 = num11,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				double num12 = 10.0 * double_24;
				double num13 = num12 * 0.707;
				double num14 = num12 * 0.707;
				CurrentSectionLines.Add(new PreviewLineItem
				{
					X1 = num9,
					Y1 = num11,
					X2 = num9 + num13,
					Y2 = num11 + num14,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				CurrentSectionLines.Add(new PreviewLineItem
				{
					X1 = num10,
					Y1 = num11,
					X2 = num10 - num13,
					Y2 = num11 + num14,
					Stroke = "#64B5F6",
					Thickness = 2.0
				});
				K7aHmKNwTla(double_25, num5, 3.0, string_, CurrentSectionLines);
				K7aHmKNwTla(double_26, num5, 3.0, string_, CurrentSectionLines);
			}
		}
	}

	private void WXmHmg7PGHo(double double_20, double double_21, double double_22, double double_23, string string_24, double double_24, string string_25 = "")
	{
		CurrentSectionLines.Add(new PreviewLineItem
		{
			X1 = double_20,
			Y1 = double_21,
			X2 = double_20 + double_22,
			Y2 = double_21,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItem
		{
			X1 = double_20 + double_22,
			Y1 = double_21,
			X2 = double_20 + double_22,
			Y2 = double_21 + double_23,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItem
		{
			X1 = double_20 + double_22,
			Y1 = double_21 + double_23,
			X2 = double_20,
			Y2 = double_21 + double_23,
			Stroke = "#E0E0E0",
			Thickness = 2.0
		});
		CurrentSectionLines.Add(new PreviewLineItem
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
			CurrentSectionLines.Add(new PreviewLineItem
			{
				X1 = num2,
				Y1 = num3,
				X2 = num2 + num4,
				Y2 = num3,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItem
			{
				X1 = num2 + num4,
				Y1 = num3,
				X2 = num2 + num4,
				Y2 = num3 + num5,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItem
			{
				X1 = num2 + num4,
				Y1 = num3 + num5,
				X2 = num2,
				Y2 = num3 + num5,
				Stroke = "#81C784",
				Thickness = 1.0
			});
			CurrentSectionLines.Add(new PreviewLineItem
			{
				X1 = num2,
				Y1 = num3 + num5,
				X2 = num2,
				Y2 = num3,
				Stroke = "#81C784",
				Thickness = 1.0
			});
		}
		if (!string.IsNullOrEmpty(string_25))
		{
			double y = double_21 + double_23 + 15.0;
			CurrentSectionTexts.Add(new PreviewTextItem
			{
				X = double_20 + double_22 / 2.0 - 5.0,
				Y = y,
				Text = string_25,
				Color = "#E040FB",
				FontSize = 14.0
			});
		}
		if (!string.IsNullOrEmpty(string_24))
		{
			double x = double_20 + double_22 / 2.0 - (double)string_24.Length * 3.5;
			CurrentSectionTexts.Add(new PreviewTextItem
			{
				X = x,
				Y = double_21 + double_23 + 35.0,
				Text = string_24,
				Color = "#B0BEC5",
				FontSize = 11.0
			});
		}
	}

	private void v8DHmaJDFCQ(List<RebarSetModel> list_5, double double_20, double double_21, double double_22, bool bool_22, double double_23)
	{
		if (list_5.Count == 0)
		{
			return;
		}
		double num = (ConcreteCover + StirrupDiameter) * double_23;
		double num2 = LayerSpacing * double_23;
		foreach (IGrouping<int, RebarSetModel> item2 in from x in list_5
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
			double num5 = ((!bool_22) ? (double_21 - num - num4 - (double)(num3 - 1) * num2) : (double_21 + num + num4 + (double)(num3 - 1) * num2));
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
					int count4 = ATOH36jk8qS.Count;
					ATOH36jk8qS.Add(new RebarLabelAnchor
					{
						X = num17,
						Y = num5,
						RebarSet = rebarSetModel
					});
					double item = ((count != 1) ? ((double)num16 / (double)(count - 1)) : 0.5);
					CLDH3XOnTcC.Add(new Tuple<double, bool, int>(item, bool_22, num3));
					string string_ = text;
					if (CurrentMode == "StructuralStirrup" && JJDH3ru7EqO.Contains(count4))
					{
						string_ = "Orange";
					}
					double double_24 = ((num4 <= 0.0) ? 3.0 : num4);
					K7aHmKNwTla(num17, num5, double_24, string_, CurrentSectionLines);
				}
			}
		}
	}

	private void K7aHmKNwTla(double double_20, double double_21, double double_22, string string_24, ObservableCollection<PreviewLineItem> observableCollection_25)
	{
		fIcHmAD20jT(double_20, double_21, double_22, string_24, observableCollection_25);
		double num = 0.5;
		for (double num2 = 0.0 - double_22; num2 <= double_22; num2 += num)
		{
			double num3 = Math.Sqrt(double_22 * double_22 - num2 * num2);
			if (double.IsNaN(num3))
			{
				num3 = 0.0;
			}
			observableCollection_25.Add(new PreviewLineItem
			{
				X1 = double_20 - num3,
				Y1 = double_21 + num2,
				X2 = double_20 + num3,
				Y2 = double_21 + num2,
				Stroke = string_24,
				Thickness = 0.8
			});
		}
	}

	private void QqNHmEbdjF1()
	{
		WnyHje9FW3k();
		CanvasLines.Clear();
		CanvasTexts.Clear();
		CanvasShapes.Clear();
		if (rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		double num = rjUHcFxqMRN.Spans.Sum((BeamSpanModel s) => s.Length);
		if (!(num >= 1.0))
		{
			num = 1000.0;
		}
		double num2 = 1800.0 / num;
		if (!(num2 <= 1.0))
		{
			num2 = 1.0;
		}
		double num3 = rjUHcFxqMRN.Spans.Max((BeamSpanModel s) => s.Height);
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
		if (rjUHcFxqMRN.Spans.Count > 0 && rjUHcFxqMRN.Spans[0].BeamElement != null)
		{
			BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[0];
			XYZ xyz_ = (beamSpanModel.StartPoint + beamSpanModel.EndPoint) / 2.0;
			num15 = WluHNHyCCji(beamSpanModel.BeamElement, xyz_, bool_22: true);
		}
		for (int num16 = 0; num16 < rjUHcFxqMRN.Spans.Count; num16++)
		{
			BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[num16];
			double num17 = beamSpanModel2.Length * num2;
			double num18 = ((beamSpanModel2.Height <= 0.0) ? 500.0 : beamSpanModel2.Height) * num4;
			double num19 = 0.0;
			if (beamSpanModel2.BeamElement != null)
			{
				XYZ xyz_2 = (beamSpanModel2.StartPoint + beamSpanModel2.EndPoint) / 2.0;
				num19 = (WluHNHyCCji(beamSpanModel2.BeamElement, xyz_2, bool_22: true) - num15) * 304.8;
				if (!(Math.Abs(num19) <= 10000.0))
				{
					num19 = 0.0;
				}
			}
			double num20 = num5 - num19 * num4;
			double num21 = num20 + num18;
			double num22 = beamSpanModel2.LeftSupportWidth * num2;
			double num23 = beamSpanModel2.RightSupportWidth * num2;
			double num24 = num7;
			double num25 = num7 + num17;
			double num26 = num24 - num22 / 2.0;
			double num27 = num25 + num23 / 2.0;
			double x = ((num16 != 0) ? (num24 + num22 / 2.0) : num26);
			double x2 = ((num16 != rjUHcFxqMRN.Spans.Count - 1) ? (num25 - num23 / 2.0) : num27);
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = x,
				Y1 = num20,
				X2 = x2,
				Y2 = num20,
				Stroke = "#E0E0E0",
				Thickness = 2.0
			});
			CanvasLines.Add(new PreviewLineItem
			{
				X1 = x,
				Y1 = num21,
				X2 = x2,
				Y2 = num21,
				Stroke = "#E0E0E0",
				Thickness = 2.0
			});
			if (num16 == 0)
			{
				if (beamSpanModel2.LeftSupportWidth > 0.0)
				{
					wusHmo1cE1S(num24, num5, num8, num22, (num16 + 1).ToString(), num12, num16, beamSpanModel2.LeftSupportHeight, num4);
				}
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = num26,
					Y1 = num20,
					X2 = num26,
					Y2 = num21,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
				if (beamSpanModel2.LeftSupportWidth > 0.0)
				{
					gHoHmFCsKrQ(num24 - num22 / 2.0, num24 + num22 / 2.0, num13, Math.Round(beamSpanModel2.LeftSupportWidth).ToString());
				}
			}
			if (beamSpanModel2.RightSupportWidth > 0.0)
			{
				wusHmo1cE1S(num25, num5, num8, num23, (num16 + 2).ToString(), num12, num16 + 1, beamSpanModel2.RightSupportHeight, num4);
			}
			if (num16 == rjUHcFxqMRN.Spans.Count - 1)
			{
				CanvasLines.Add(new PreviewLineItem
				{
					X1 = num27,
					Y1 = num20,
					X2 = num27,
					Y2 = num21,
					Stroke = "#E0E0E0",
					Thickness = 2.0
				});
			}
			double a = beamSpanModel2.Length - beamSpanModel2.LeftSupportWidth / 2.0 - beamSpanModel2.RightSupportWidth / 2.0;
			double double_ = num24 + num22 / 2.0;
			double double_2 = num25 - num23 / 2.0;
			gHoHmFCsKrQ(double_, double_2, num13, Math.Round(a).ToString());
			gHoHmFCsKrQ(num25 - num23 / 2.0, num25 + num23 / 2.0, num13, Math.Round(beamSpanModel2.RightSupportWidth).ToString());
			gHoHmFCsKrQ(num24, num25, num14, Math.Round(beamSpanModel2.Length).ToString());
			beamSpanModel2.DrawX = num24;
			beamSpanModel2.DrawWidth = num17;
			string value = "";
			if (beamSpanModel2.BeamElement != null)
			{
				Parameter parameter = beamSpanModel2.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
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
			string text2 = $"{value} - {beamSpanModel2.Width:F0}x{beamSpanModel2.Height:F0}";
			double num28 = (double)text.Length * 6.5;
			double num29 = (double)text2.Length * 6.5;
			CanvasTexts.Add(new PreviewTextItem
			{
				X = (num24 + num25) / 2.0 - num28 / 2.0,
				Y = num14 + 15.0,
				Text = text,
				Color = "#E0E0F0"
			});
			CanvasTexts.Add(new PreviewTextItem
			{
				X = (num24 + num25) / 2.0 - num29 / 2.0,
				Y = num14 + 30.0,
				Text = text2,
				Color = "#E0E0F0"
			});
			double double_3 = num11 - 50.0;
			double double_4 = num24 + num22 / 2.0 + 20.0;
			oUTHm4SNxPU(double_4, double_3, num21 + 10.0, "1");
			double double_5 = (num24 + num25) / 2.0;
			oUTHm4SNxPU(double_5, double_3, num21 + 10.0, "2");
			double double_6 = num25 - num23 / 2.0 - 20.0;
			oUTHm4SNxPU(double_6, double_3, num21 + 10.0, "3");
			num7 += num17;
		}
		if (rjUHcFxqMRN.SecondaryBeams != null)
		{
			for (int num30 = 0; num30 < rjUHcFxqMRN.SecondaryBeams.Count; num30++)
			{
				SecondaryBeamInfo secondaryBeamInfo = rjUHcFxqMRN.SecondaryBeams[num30];
				double double_7 = num6 + secondaryBeamInfo.CenterParam * 304.8 * num2;
				GwCHmkLt4rJ(secondaryBeamInfo, double_7, num5, num8, num12, num2, num4, num30 + 1);
			}
		}
		foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
		{
			if (rebarSet.Type != BeamRebarType.Stirrup)
			{
				continue;
			}
			int startSupportIndex = rebarSet.StartSupportIndex;
			int num31 = rebarSet.EndSupportIndex - 1;
			_ = CurrentRebarSet;
			for (int num32 = startSupportIndex; num32 <= num31; num32++)
			{
				if (num32 >= rjUHcFxqMRN.Spans.Count)
				{
					continue;
				}
				BeamSpanModel beamSpanModel3 = rjUHcFxqMRN.Spans[num32];
				double num33 = beamSpanModel3.Length * num2;
				double drawX = beamSpanModel3.DrawX;
				double num34 = drawX + num33;
				if (beamSpanModel3.BeamElement != null)
				{
					WluHNHyCCji(xyz_0: (beamSpanModel3.StartPoint + beamSpanModel3.EndPoint) / 2.0, element_0: beamSpanModel3.BeamElement, bool_22: true);
				}
				if (beamSpanModel3.Height <= 0.0)
				{
					_ = 500.0;
				}
				else
					_ = beamSpanModel3.Height;
				double num35 = beamSpanModel3.LeftSupportWidth * num2;
				double num36 = beamSpanModel3.RightSupportWidth * num2;
				double num37 = drawX + num35 / 2.0;
				double num38 = num34 - num36 / 2.0;
				double num39 = StirrupOffset * num2;
				num37 += num39;
				num38 -= num39;
				double num40 = beamSpanModel3.Length - beamSpanModel3.LeftSupportWidth / 2.0 - beamSpanModel3.RightSupportWidth / 2.0 - 2.0 * StirrupOffset;
				if (!(num40 >= 0.0))
				{
					num40 = 0.0;
				}
				double num41 = num40 * num2;
				List<Tuple<double, double, double>> list = new List<Tuple<double, double, double>>();
				if (rebarSet.StirrupDist == StirrupDistributionType.Uniform)
				{
					list.Add(new Tuple<double, double, double>(num37, num38, rebarSet.SpacingSupport));
				}
				else
				{
					double num42 = d2tHNC6jF70(num32, bool_22: false);
					double num43 = d2tHNC6jF70(num32 + 1, bool_22: true);
					if (!(num42 > 0.0))
					{
						num42 = num40 / SupportZoneDivisor;
					}
					if (num43 <= 0.0)
					{
						num43 = num40 / SupportZoneDivisor;
					}
					if (!(SupportRounding <= 0.0))
					{
						num42 = Math.Round(num42 / SupportRounding) * SupportRounding;
						num43 = Math.Round(num43 / SupportRounding) * SupportRounding;
					}
					double num44 = num42 * num2;
					double num45 = num43 * num2;
					if (!(num44 + num45 <= num41))
					{
						double num46 = num41 / (num44 + num45) * 0.9;
						num44 *= num46;
						num45 *= num46;
					}
					list.Add(new Tuple<double, double, double>(num37, num37 + num44, rebarSet.SpacingSupport));
					list.Add(new Tuple<double, double, double>(num37 + num44, num38 - num45, rebarSet.SpacingCenter));
					list.Add(new Tuple<double, double, double>(num38 - num45, num38, rebarSet.SpacingSupport));
				}
				double num47 = num11;
				for (int num48 = 0; num48 < list.Count; num48++)
				{
					Tuple<double, double, double> tuple = list[num48];
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					double item3 = tuple.Item3;
					double num49 = item2 - item;
					if (num49 >= 1.0)
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = item,
							Y1 = num47,
							X2 = item2,
							Y2 = num47,
							Stroke = "#A0A0B0",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = item,
							Y1 = num47 - 5.0,
							X2 = item,
							Y2 = num47 + 5.0,
							Stroke = "#A0A0B0",
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = item2,
							Y1 = num47 - 5.0,
							X2 = item2,
							Y2 = num47 + 5.0,
							Stroke = "#A0A0B0",
							Thickness = 1.0
						});
						double a2 = num49 / num2;
						string text3 = $"{Math.Round(a2)}";
						string text4 = $"{rebarSet.Diameter}@{item3}";
						string color = ((rebarSet == CurrentRebarSet) ? "#E57373" : "#E0E0E0");
						double num50 = (item + item2) / 2.0;
						double num51 = (double)text3.Length * 6.0;
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num50 - num51 / 2.0,
							Y = num47 - 15.0,
							Text = text3,
							Color = color
						});
						double num52 = (double)text4.Length * 6.0;
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num50 - num52 / 2.0,
							Y = num47 + 5.0,
							Text = text4,
							Color = color
						});
					}
				}
			}
		}
		try
		{
			foreach (RebarSetModel XLhZeyAHiX0 in rjUHcFxqMRN.RebarSets)
			{
				if (XLhZeyAHiX0.Type != BeamRebarType.TopAdd)
				{
					continue;
				}
				int startSupportIndex2 = XLhZeyAHiX0.StartSupportIndex;
				if (startSupportIndex2 < 0 || startSupportIndex2 > rjUHcFxqMRN.Spans.Count)
				{
					continue;
				}
				string stroke = "#FFB74D";
				double thickness = 2.0;
				if (XLhZeyAHiX0 == CurrentRebarSet)
				{
					stroke = "#E57373";
					thickness = 4.0;
				}
				double num53 = (XLhZeyAHiX0.LayerIndex - 1) * 9;
				double num54 = 0.0;
				double num55 = 0.0;
				double num56 = num5;
				double num57 = num5;
				double num58 = 500.0 * num4;
				if (startSupportIndex2 == 0)
				{
					BeamSpanModel beamSpanModel4 = rjUHcFxqMRN.Spans[0];
					num54 = beamSpanModel4.DrawX;
					num55 = beamSpanModel4.LeftSupportWidth * num2;
					if (beamSpanModel4.BeamElement != null)
					{
						XYZ xyz_3 = (beamSpanModel4.StartPoint + beamSpanModel4.EndPoint) / 2.0;
						double num59 = WluHNHyCCji(beamSpanModel4.BeamElement, xyz_3, bool_22: true);
						num57 = num5 - (num59 - num15) * 304.8 * num4;
					}
					num56 = num57;
					num58 = ((beamSpanModel4.Height <= 0.0) ? 500.0 : beamSpanModel4.Height) * num4;
				}
				else if (startSupportIndex2 < rjUHcFxqMRN.Spans.Count)
				{
					BeamSpanModel beamSpanModel5 = rjUHcFxqMRN.Spans[startSupportIndex2 - 1];
					BeamSpanModel beamSpanModel6 = rjUHcFxqMRN.Spans[startSupportIndex2];
					num54 = beamSpanModel6.DrawX;
					num55 = beamSpanModel6.LeftSupportWidth * num2;
					if (beamSpanModel5.BeamElement != null)
					{
						XYZ xyz_4 = (beamSpanModel5.StartPoint + beamSpanModel5.EndPoint) / 2.0;
						double num60 = WluHNHyCCji(beamSpanModel5.BeamElement, xyz_4, bool_22: true);
						num56 = num5 - (num60 - num15) * 304.8 * num4;
					}
					if (beamSpanModel6.BeamElement != null)
					{
						XYZ xyz_5 = (beamSpanModel6.StartPoint + beamSpanModel6.EndPoint) / 2.0;
						double num61 = WluHNHyCCji(beamSpanModel6.BeamElement, xyz_5, bool_22: true);
						num57 = num5 - (num61 - num15) * 304.8 * num4;
					}
					num58 = ((beamSpanModel6.Height <= 0.0) ? 500.0 : beamSpanModel6.Height) * num4;
				}
				else
				{
					BeamSpanModel beamSpanModel7 = rjUHcFxqMRN.Spans[rjUHcFxqMRN.Spans.Count - 1];
					num54 = beamSpanModel7.DrawX + beamSpanModel7.DrawWidth;
					num55 = beamSpanModel7.RightSupportWidth * num2;
					if (beamSpanModel7.BeamElement != null)
					{
						XYZ xyz_6 = (beamSpanModel7.StartPoint + beamSpanModel7.EndPoint) / 2.0;
						double num62 = WluHNHyCCji(beamSpanModel7.BeamElement, xyz_6, bool_22: true);
						num56 = num5 - (num62 - num15) * 304.8 * num4;
					}
					num57 = num56;
					num58 = ((beamSpanModel7.Height <= 0.0) ? 500.0 : beamSpanModel7.Height) * num4;
				}
				double num63 = num56 + num58 - 15.0 - num53;
				double num64 = num57 + num58 - 15.0 - num53;
				double num65 = num54 - num55 / 2.0;
				double num66 = num54 + num55 / 2.0;
				double num67 = ConcreteCover * num2;
				double num68 = XLhZeyAHiX0.AnchorLeft * num2;
				double num69 = XLhZeyAHiX0.AnchorRight * num2;
				double num70;
				double num71;
				double num72;
				double num73;
				object obj;
				if (startSupportIndex2 != 0)
				{
					if (startSupportIndex2 < rjUHcFxqMRN.Spans.Count)
					{
						num70 = num65 - num68;
						num71 = num66 + num69;
						goto IL_1a2c;
					}
					num72 = num55 - num67;
					if (num72 < 0.0)
					{
						num72 = 0.0;
					}
					if (AnchorAtBeamHeight)
					{
						num73 = num72;
						goto IL_1c8c;
					}
					string diameter = XLhZeyAHiX0.Diameter;
					if (diameter == null)
					{
						obj = null;
					}
					else
					{
						obj = diameter.Replace("D", "").Replace("d", "");
						if (obj != null)
						{
							goto IL_1e0b;
						}
					}
					obj = "16";
					goto IL_1e0b;
				}
				double num74 = num55 - num67;
				if (!(num74 >= 0.0))
				{
					num74 = 0.0;
				}
				object obj2;
				if (!AnchorAtBeamHeight)
				{
					string diameter2 = XLhZeyAHiX0.Diameter;
					if (diameter2 != null)
					{
						obj2 = diameter2.Replace("D", "").Replace("d", "");
						if (obj2 != null)
						{
							goto IL_2071;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "16";
					goto IL_2071;
				}
				double num75 = num74;
				goto IL_209d;
				IL_2071:
				double num76 = (double.TryParse((string?)obj2, out var result) ? result : 16.0);
				num75 = Math.Min(BottomAnchorMultiplier * num76 * num2, num74);
				goto IL_209d;
				IL_209d:
				num70 = num66 - num75;
				num71 = num66 + num69;
				goto IL_1a2c;
				IL_1e0b:
				double num77 = ((!double.TryParse((string?)obj, out var result2)) ? 16.0 : result2);
				num73 = Math.Min(BottomAnchorMultiplier * num77 * num2, num72);
				goto IL_1c8c;
				IL_1c0a:
				double num78;
				bool flag = startSupportIndex2 > 0 && startSupportIndex2 < rjUHcFxqMRN.Spans.Count && num78 > 5.0 && XLhZeyAHiX0.SplitSide != RebarSplitSide.None;
				if (!(XLhZeyAHiX0.AnchorXLeft <= 0.0) && !flag && startSupportIndex2 == 0)
				{
					double num79 = XLhZeyAHiX0.AnchorXLeft * num4;
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num70,
						Y1 = num63,
						X2 = num70,
						Y2 = num63 - num79,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				if (!(XLhZeyAHiX0.AnchorXRight <= 0.0) && !flag && startSupportIndex2 >= rjUHcFxqMRN.Spans.Count)
				{
					double num80 = XLhZeyAHiX0.AnchorXRight * num4;
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num71,
						Y1 = num64,
						X2 = num71,
						Y2 = num64 - num80,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				if ((from r in rjUHcFxqMRN.RebarSets
					where r.Type == XLhZeyAHiX0.Type && r.StartSupportIndex == XLhZeyAHiX0.StartSupportIndex
					orderby r.LayerIndex
					select r).FirstOrDefault() == XLhZeyAHiX0)
				{
					double num81 = Math.Min(num63, num64) - 10.0;
					string stroke2 = "#A0A0B0";
					string color2 = "#E0E0E0";
					double num82 = num81 - 8.0;
					double y = num82 - 15.0;
					double a3 = num55 / num2;
					if (startSupportIndex2 == 0)
					{
						double a4 = (num66 - num70) / num2;
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82,
							X2 = num66,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82 - 3.0,
							X2 = num70,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num66,
							Y1 = num82 - 3.0,
							X2 = num66,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num70 + num66) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(a4)}",
							Color = color2
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num66,
							Y1 = num82,
							X2 = num71,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num71,
							Y1 = num82 - 3.0,
							X2 = num71,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num66 + num71) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(XLhZeyAHiX0.AnchorRight)}",
							Color = color2
						});
					}
					else if (startSupportIndex2 < rjUHcFxqMRN.Spans.Count)
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82,
							X2 = num65,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82 - 3.0,
							X2 = num70,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num65,
							Y1 = num82 - 3.0,
							X2 = num65,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num70 + num65) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(XLhZeyAHiX0.AnchorLeft)}",
							Color = color2
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num65,
							Y1 = num82,
							X2 = num66,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num66,
							Y1 = num82 - 3.0,
							X2 = num66,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = num54 - 10.0,
							Y = y,
							Text = $"{Math.Round(a3)}",
							Color = color2
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num66,
							Y1 = num82,
							X2 = num71,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num71,
							Y1 = num82 - 3.0,
							X2 = num71,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num66 + num71) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(XLhZeyAHiX0.AnchorRight)}",
							Color = color2
						});
					}
					else
					{
						double a5 = (num71 - num65) / num2;
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82,
							X2 = num65,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num70,
							Y1 = num82 - 3.0,
							X2 = num70,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num65,
							Y1 = num82 - 3.0,
							X2 = num65,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num70 + num65) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(XLhZeyAHiX0.AnchorLeft)}",
							Color = color2
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num65,
							Y1 = num82,
							X2 = num71,
							Y2 = num82,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num71,
							Y1 = num82 - 3.0,
							X2 = num71,
							Y2 = num82 + 3.0,
							Stroke = stroke2,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num65 + num71) / 2.0 - 10.0,
							Y = y,
							Text = $"{Math.Round(a5)}",
							Color = color2
						});
					}
				}
				double y2 = (num63 + num64) / 2.0 + 15.0;
				CanvasTexts.Add(new PreviewTextItem
				{
					X = (num70 + num71) / 2.0 - 20.0,
					Y = y2,
					Text = $"B{XLhZeyAHiX0.LayerIndex}: {XLhZeyAHiX0.Quantity}{XLhZeyAHiX0.Diameter}",
					Color = "#E0E0E0",
					FontWeight = "Bold"
				});
				continue;
				IL_1cdb:
				object obj3;
				double num83 = ((!double.TryParse((string?)obj3, out var result3)) ? 16.0 : result3);
				double num84 = num55 / num2 - ConcreteCover;
				double val2 = BottomAnchorMultiplier * num83 - num84;
				double num85 = Math.Max(10.0 * num83, val2);
				if (!(num85 >= 0.0))
				{
					num85 = 10.0 * num83;
				}
				double num86 = num85 * num2;
				bool flag2;
				if (flag2)
				{
					double num87 = num66 - num67;
					double num88 = num63;
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num70,
						Y1 = num88,
						X2 = num87,
						Y2 = num88,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num87,
						Y1 = num88,
						X2 = num87,
						Y2 = num88 - num86,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				bool flag3;
				if (flag3)
				{
					double num89 = num65 + num67;
					double num90 = num64;
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num89,
						Y1 = num90,
						X2 = num71,
						Y2 = num90,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num89,
						Y1 = num90,
						X2 = num89,
						Y2 = num90 - num86,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				goto IL_1c0a;
				IL_1a2c:
				num78 = Math.Abs(num64 - num63) / num4;
				if (startSupportIndex2 <= 0 || startSupportIndex2 >= rjUHcFxqMRN.Spans.Count || !(num78 > 5.0))
				{
					double num91 = ((startSupportIndex2 != 0 && startSupportIndex2 < rjUHcFxqMRN.Spans.Count) ? num63 : num63);
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num70,
						Y1 = num91,
						X2 = num71,
						Y2 = num91,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				else
				{
					flag2 = XLhZeyAHiX0.SplitSide == RebarSplitSide.Left || XLhZeyAHiX0.SplitSide == RebarSplitSide.None;
					flag3 = XLhZeyAHiX0.SplitSide == RebarSplitSide.Right || XLhZeyAHiX0.SplitSide == RebarSplitSide.None;
					if (num78 > 51.0 || XLhZeyAHiX0.SplitSide != RebarSplitSide.None)
					{
						string diameter3 = XLhZeyAHiX0.Diameter;
						if (diameter3 == null)
						{
							obj3 = null;
						}
						else
						{
							obj3 = diameter3.Replace("D", "").Replace("d", "");
							if (obj3 != null)
							{
								goto IL_1cdb;
							}
						}
						obj3 = "16";
						goto IL_1cdb;
					}
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num70,
						Y1 = num63,
						X2 = num65,
						Y2 = num63,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num65,
						Y1 = num63,
						X2 = num66,
						Y2 = num64,
						Stroke = stroke,
						Thickness = thickness
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num66,
						Y1 = num64,
						X2 = num71,
						Y2 = num64,
						Stroke = stroke,
						Thickness = thickness
					});
				}
				goto IL_1c0a;
				IL_1c8c:
				num70 = num65 - num68;
				num71 = num65 + num73;
				goto IL_1a2c;
			}
		}
		catch (Exception)
		{
		}
		try
		{
			foreach (RebarSetModel WFSZeWC2K95 in rjUHcFxqMRN.RebarSets)
			{
				if (WFSZeWC2K95.Type != BeamRebarType.BottomAdd)
				{
					continue;
				}
				int startSupportIndex3 = WFSZeWC2K95.StartSupportIndex;
				if (startSupportIndex3 >= 0 && startSupportIndex3 < rjUHcFxqMRN.Spans.Count)
				{
					BeamSpanModel beamSpanModel8 = rjUHcFxqMRN.Spans[startSupportIndex3];
					string stroke3 = "#FFB74D";
					double thickness2 = 2.0;
					if (WFSZeWC2K95 == CurrentRebarSet)
					{
						stroke3 = "#E57373";
						thickness2 = 4.0;
					}
					double num92 = (WFSZeWC2K95.LayerIndex - 1) * 9;
					double drawX2 = beamSpanModel8.DrawX;
					double num93 = beamSpanModel8.DrawX + beamSpanModel8.DrawWidth;
					_ = (drawX2 + num93) / 2.0;
					double num94 = beamSpanModel8.LeftSupportWidth * num2;
					double num95 = beamSpanModel8.RightSupportWidth * num2;
					double num96 = drawX2 + num94 / 2.0;
					double num97 = num93 - num95 / 2.0;
					double num98 = (num96 + num97) / 2.0;
					double num99 = num5;
					if (beamSpanModel8.BeamElement != null)
					{
						XYZ xyz_7 = (beamSpanModel8.StartPoint + beamSpanModel8.EndPoint) / 2.0;
						double num100 = WluHNHyCCji(beamSpanModel8.BeamElement, xyz_7, bool_22: true);
						num99 = num5 - (num100 - num15) * 304.8 * num4;
					}
					if (!(beamSpanModel8.Height <= 0.0))
					{
						_ = beamSpanModel8.Height;
					}
					double num101 = num99 + 15.0 + num92;
					double num102 = WFSZeWC2K95.AnchorLeft * num2;
					double num103 = WFSZeWC2K95.AnchorRight * num2;
					double num104 = num98 - num102;
					double num105 = num98 + num103;
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num104,
						Y1 = num101,
						X2 = num105,
						Y2 = num101,
						Stroke = stroke3,
						Thickness = thickness2
					});
					if (WFSZeWC2K95.AnchorXLeft != 0.0)
					{
						WFSZeWC2K95.AnchorXLeft = 0.0;
					}
					if (WFSZeWC2K95.AnchorXRight != 0.0)
					{
						WFSZeWC2K95.AnchorXRight = 0.0;
					}
					if ((from r in rjUHcFxqMRN.RebarSets
						where r.Type == WFSZeWC2K95.Type && r.StartSupportIndex == WFSZeWC2K95.StartSupportIndex
						orderby r.LayerIndex
						select r).FirstOrDefault() == WFSZeWC2K95)
					{
						double num106 = num101 + 10.0;
						string stroke4 = "#A0A0B0";
						string color3 = "#E0E0E0";
						double num107 = num106 + 8.0;
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num104,
							Y1 = num107,
							X2 = num98,
							Y2 = num107,
							Stroke = stroke4,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num104,
							Y1 = num107 - 3.0,
							X2 = num104,
							Y2 = num107 + 3.0,
							Stroke = stroke4,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num98,
							Y1 = num107 - 3.0,
							X2 = num98,
							Y2 = num107 + 3.0,
							Stroke = stroke4,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num104 + num98) / 2.0 - 10.0,
							Y = num107 + 3.0,
							Text = $"{Math.Round(WFSZeWC2K95.AnchorLeft)}",
							Color = color3
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num98,
							Y1 = num107,
							X2 = num105,
							Y2 = num107,
							Stroke = stroke4,
							Thickness = 1.0
						});
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num105,
							Y1 = num107 - 3.0,
							X2 = num105,
							Y2 = num107 + 3.0,
							Stroke = stroke4,
							Thickness = 1.0
						});
						CanvasTexts.Add(new PreviewTextItem
						{
							X = (num98 + num105) / 2.0 - 10.0,
							Y = num107 + 3.0,
							Text = $"{Math.Round(WFSZeWC2K95.AnchorRight)}",
							Color = color3
						});
					}
					double y3 = num101 - 25.0;
					CanvasTexts.Add(new PreviewTextItem
					{
						X = (num104 + num105) / 2.0 - 20.0,
						Y = y3,
						Text = $"T{WFSZeWC2K95.LayerIndex}: {WFSZeWC2K95.Quantity}{WFSZeWC2K95.Diameter}",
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
			foreach (RebarSetModel rebarSet2 in rjUHcFxqMRN.RebarSets)
			{
				if (rebarSet2.Type == BeamRebarType.Stirrup || rebarSet2.Type == BeamRebarType.TopAdd || rebarSet2.Type == BeamRebarType.BottomAdd || rebarSet2.Type == BeamRebarType.SideBar)
				{
					continue;
				}
				int num108 = rebarSet2.StartSupportIndex;
				int num109 = rebarSet2.EndSupportIndex - 1;
				if (num108 < 0)
				{
					num108 = 0;
				}
				if (num109 >= rjUHcFxqMRN.Spans.Count)
				{
					num109 = rjUHcFxqMRN.Spans.Count - 1;
				}
				if (num109 < num108)
				{
					continue;
				}
				string text5 = "#64B5F6";
				if (rebarSet2.Type.ToString().Contains("Add"))
				{
					text5 = "#FFB74D";
				}
				bool flag4 = rebarSet2.Type.ToString().Contains("Top");
				double thickness3 = 2.0;
				if (rebarSet2 == CurrentRebarSet)
				{
					text5 = "#E57373";
					thickness3 = 4.0;
				}
				double num110 = (rebarSet2.LayerIndex - 1) * 9;
				double? num111 = null;
				double? num112 = null;
				double? num113 = null;
				double drawX3 = rjUHcFxqMRN.Spans[num108].DrawX;
				double num114 = rjUHcFxqMRN.Spans[num109].DrawX + rjUHcFxqMRN.Spans[num109].DrawWidth;
				double num115 = 0.0;
				int num116 = num108;
				while (num116 <= num109)
				{
					BeamSpanModel beamSpanModel9 = rjUHcFxqMRN.Spans[num116];
					double num117 = num15;
					if (beamSpanModel9.BeamElement != null)
					{
						XYZ xyz_8 = (beamSpanModel9.StartPoint + beamSpanModel9.EndPoint) / 2.0;
						num117 = WluHNHyCCji(beamSpanModel9.BeamElement, xyz_8, bool_22: true);
					}
					double num118 = (num117 - num15) * 304.8;
					double num119 = num5 - num118 * num4;
					double num120 = ((beamSpanModel9.Height <= 0.0) ? 500.0 : beamSpanModel9.Height) * num4;
					double num121 = ((!flag4) ? (num119 + num120 - 15.0 - num110) : (num119 + 15.0 + num110));
					if (num116 == num108)
					{
						num115 = num121;
					}
					double drawX4 = beamSpanModel9.DrawX;
					double num122 = beamSpanModel9.DrawX + beamSpanModel9.DrawWidth;
					double num123 = beamSpanModel9.LeftSupportWidth * num2;
					double num124 = beamSpanModel9.RightSupportWidth * num2;
					double num125 = drawX4 + num123 / 2.0;
					double num126 = num122 - num124 / 2.0;
					double num127 = num125;
					double num128 = num126;
					if (num116 == num108)
					{
						double num129 = ConcreteCover * num2;
						if (num123 > num129)
						{
							double num130 = num123 - ConcreteCover * num2;
							if (!(num130 >= 0.0))
							{
								num130 = 0.0;
							}
							bool flag5 = rebarSet2.Type == BeamRebarType.TopMain || rebarSet2.Type == BeamRebarType.BottomMain;
							double num131 = ((!(AnchorAtBeamHeight & flag5)) ? ((rebarSet2.AnchorLeft - rebarSet2.AnchorXLeft) * num2) : num130);
							if (!(num131 <= num130))
							{
								num131 = num130;
							}
							if (!(num131 >= 0.0))
							{
								num131 = 0.0;
							}
							num127 -= num131;
						}
						else
						{
							num127 += num129;
						}
					}
					if (num116 == num109)
					{
						double num132 = ConcreteCover * num2;
						if (!(num124 <= num132))
						{
							double num133 = num124 - ConcreteCover * num2;
							if (num133 < 0.0)
							{
								num133 = 0.0;
							}
							bool flag6 = rebarSet2.Type == BeamRebarType.TopMain || rebarSet2.Type == BeamRebarType.BottomMain;
							double num134 = ((AnchorAtBeamHeight & flag6) ? num133 : ((rebarSet2.AnchorRight - rebarSet2.AnchorXRight) * num2));
							if (!(num134 <= num133))
							{
								num134 = num133;
							}
							if (!(num134 >= 0.0))
							{
								num134 = 0.0;
							}
							num128 += num134;
						}
						else
						{
							num128 -= num132;
						}
					}
					double num135 = 0.0;
					if (beamSpanModel9.BeamElement != null)
					{
						XYZ xyz_9 = (beamSpanModel9.StartPoint + beamSpanModel9.EndPoint) / 2.0;
						double num136 = WluHNHyCCji(beamSpanModel9.BeamElement, xyz_9, bool_22: true);
						if (!flag4)
						{
							double num137 = ((beamSpanModel9.Height <= 0.0) ? 500.0 : beamSpanModel9.Height);
							num135 = num136 - num137 / 304.8;
						}
						else
						{
							num135 = num136;
						}
					}
					object obj4;
					if (!num111.HasValue || !num112.HasValue)
					{
						double num138 = ConcreteCover * num2;
						bool flag7 = num123 <= num138;
						if (num116 == num108 && (rebarSet2.AnchorXLeft > 0.0 || (flag7 & flag4)))
						{
							double num139 = 0.0;
							if (flag7 & flag4)
							{
								num139 = (((beamSpanModel9.Height <= 0.0) ? 500.0 : beamSpanModel9.Height) - 2.0 * ConcreteCover) * num4;
								if (!(num139 >= 0.0))
								{
									num139 = 0.0;
								}
							}
							else
							{
								num139 = rebarSet2.AnchorXLeft * num4;
							}
							double y4 = (flag4 ? (num121 + num139) : (num121 - num139));
							CanvasLines.Add(new PreviewLineItem
							{
								X1 = num127,
								Y1 = num121,
								X2 = num127,
								Y2 = y4,
								Stroke = text5,
								Thickness = thickness3
							});
						}
					}
					else
					{
						if (!(Math.Abs(num135 - (num113 ?? num135)) * 304.8 <= 51.0))
						{
							string diameter4 = rebarSet2.Diameter;
							if (diameter4 == null)
							{
								obj4 = null;
							}
							else
							{
								obj4 = diameter4.Replace("D", "").Replace("d", "");
								if (obj4 != null)
								{
									goto IL_0d72;
								}
							}
							obj4 = "16";
							goto IL_0d72;
						}
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num111.Value,
							Y1 = num112.Value,
							X2 = num127,
							Y2 = num121,
							Stroke = text5,
							Thickness = 2.0
						});
					}
					goto IL_0b2f;
					IL_0b2f:
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num127,
						Y1 = num121,
						X2 = num128,
						Y2 = num121,
						Stroke = text5,
						Thickness = thickness3
					});
					double num140 = ConcreteCover * num2;
					bool flag8 = num124 <= num140;
					if (num116 == num109 && (!(rebarSet2.AnchorXRight <= 0.0) || (flag8 & flag4)))
					{
						double num141 = 0.0;
						if (!(flag8 & flag4))
						{
							num141 = rebarSet2.AnchorXRight * num4;
						}
						else
						{
							num141 = (((beamSpanModel9.Height <= 0.0) ? 500.0 : beamSpanModel9.Height) - 2.0 * ConcreteCover) * num4;
							if (num141 < 0.0)
							{
								num141 = 0.0;
							}
						}
						double y5 = (flag4 ? (num121 + num141) : (num121 - num141));
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num128,
							Y1 = num121,
							X2 = num128,
							Y2 = y5,
							Stroke = text5,
							Thickness = thickness3
						});
					}
					num111 = num128;
					num112 = num121;
					num113 = num135;
					num116++;
					continue;
					IL_0d72:
					double num142 = ((!double.TryParse((string?)obj4, out var result4)) ? 16.0 : result4);
					double num143 = ((!flag4) ? BottomAnchorMultiplier : TopAnchorMultiplier);
					if (!(num143 > 0.0))
					{
						num143 = 30.0;
					}
					double num144 = num142 * num143 * num4;
					Math.Abs(num127 - num111.Value);
					double num145 = ConcreteCover * num2;
					double num146 = num127 - num145;
					double num147 = num111.Value + num145;
					double y6 = ((!flag4) ? (num112.Value - num144) : (num112.Value + num144));
					double y7 = ((!flag4) ? (num121 - num144) : (num121 + num144));
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num111.Value,
						Y1 = num112.Value,
						X2 = num146,
						Y2 = num112.Value,
						Stroke = text5,
						Thickness = 3.0
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num146,
						Y1 = num112.Value,
						X2 = num146,
						Y2 = y6,
						Stroke = text5,
						Thickness = 2.0
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num147,
						Y1 = num121,
						X2 = num127,
						Y2 = num121,
						Stroke = text5,
						Thickness = 3.0
					});
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num147,
						Y1 = num121,
						X2 = num147,
						Y2 = y7,
						Stroke = text5,
						Thickness = 2.0
					});
					goto IL_0b2f;
				}
				CanvasTexts.Add(new PreviewTextItem
				{
					X = (drawX3 + num114) / 2.0 - 30.0,
					Y = num115 - (double)(rebarSet2.Type.ToString().Contains("Top") ? 20 : (-10)),
					Text = $"{rebarSet2.Quantity}{rebarSet2.Diameter}",
					Color = text5
				});
			}
		}
		catch (Exception)
		{
		}
		foreach (IGrouping<int, RebarSetModel> item4 in from rebarSetModel2 in rjUHcFxqMRN.RebarSets
			where rebarSetModel2.Type == BeamRebarType.SideBar
			group rebarSetModel2 by rebarSetModel2.LayerIndex into g
			orderby g.Key
			select g)
		{
			int num148 = item4.Key;
			if (num148 < 1)
			{
				num148 = 1;
			}
			RebarSetModel rebarSetModel = item4.First();
			bool flag9 = item4.Any((RebarSetModel rebarSetModel_0) => rebarSetModel_0 == CurrentRebarSet);
			int num149 = item4.Min((RebarSetModel rebarSetModel2) => rebarSetModel2.StartSupportIndex);
			int num150 = item4.Max((RebarSetModel rebarSetModel2) => rebarSetModel2.EndSupportIndex) - 1;
			if (num149 < 0)
			{
				num149 = 0;
			}
			if (num150 >= rjUHcFxqMRN.Spans.Count)
			{
				num150 = rjUHcFxqMRN.Spans.Count - 1;
			}
			if (num150 < num149)
			{
				continue;
			}
			string stroke5 = "#B0BEC5";
			double thickness4 = 1.5;
			if (flag9)
			{
				stroke5 = "#E57373";
				thickness4 = 3.0;
			}
			double? num151 = null;
			double? num152 = null;
			for (int num153 = num149; num153 <= num150; num153++)
			{
				BeamSpanModel beamSpanModel10 = rjUHcFxqMRN.Spans[num153];
				double num154 = beamSpanModel10.Height;
				if (num154 <= 0.0 && beamSpanModel10.BeamElement != null)
				{
					try
					{
						BoundingBoxXYZ boundingBoxXYZ = beamSpanModel10.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
						if (boundingBoxXYZ != null)
						{
							num154 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
						}
					}
					catch
					{
					}
				}
				if (!(num154 < SideBarMinHeight))
				{
					double num155 = num15;
					if (beamSpanModel10.BeamElement != null)
					{
						XYZ xyz_10 = (beamSpanModel10.StartPoint + beamSpanModel10.EndPoint) / 2.0;
						num155 = WluHNHyCCji(beamSpanModel10.BeamElement, xyz_10, bool_22: true);
					}
					double num156 = (num155 - num15) * 304.8;
					double num157 = num5 - num156 * num4;
					double num158 = ((num154 <= 0.0) ? 500.0 : num154) * num4;
					int num159 = ((SideBarLayers <= 0) ? 1 : SideBarLayers);
					double num160 = num157 + 15.0;
					double num161 = (num157 + num158 - 15.0 - num160) / (double)(num159 + 1);
					double num162 = num160 + num161 * (double)num148;
					double num163 = beamSpanModel10.LeftSupportWidth * num2;
					double num164 = beamSpanModel10.RightSupportWidth * num2;
					double num165 = beamSpanModel10.DrawX + num163 / 2.0;
					double num166 = beamSpanModel10.DrawX + beamSpanModel10.DrawWidth - num164 / 2.0;
					if (num153 == num149)
					{
						num165 -= rebarSetModel.AnchorLeft * num2;
					}
					if (num153 == num150)
					{
						num166 += rebarSetModel.AnchorRight * num2;
					}
					if (num151.HasValue)
					{
						CanvasLines.Add(new PreviewLineItem
						{
							X1 = num151.Value,
							Y1 = num152.Value,
							X2 = num165,
							Y2 = num162,
							Stroke = stroke5,
							Thickness = thickness4
						});
					}
					CanvasLines.Add(new PreviewLineItem
					{
						X1 = num165,
						Y1 = num162,
						X2 = num166,
						Y2 = num162,
						Stroke = stroke5,
						Thickness = thickness4
					});
					num151 = num166;
					num152 = num162;
				}
			}
		}
	}

	private void oUTHm4SNxPU(double double_20, double double_21, double double_22, string string_24)
	{
		double y = double_21 - 15.0;
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_20 - 4.0,
			Y = y,
			Text = string_24,
			Color = "#29B6F6",
			FontSize = 12.0
		});
	}

	private void wusHmo1cE1S(double double_20, double double_21, double double_22, double double_23, string string_24, double double_24, int int_14, double double_25 = 0.0, double double_26 = 1.0)
	{
		if (!(double_23 >= 1.0))
		{
			double_23 = 20.0;
		}
		bool flag = double_25 > 0.0;
		string stroke = "#5F7285";
		double thickness = 2.0;
		double num = 0.0;
		double value;
		double num2;
		string fill;
		if (!flag)
		{
			num = (double_22 - double_21) * 0.1;
			if (!(num >= 15.0))
			{
				num = 15.0;
			}
			value = double_21 - num;
			num2 = double_22 + num;
			fill = "#222438";
		}
		else
		{
			double num3 = double_25 * double_26;
			if (!(num3 >= 20.0))
			{
				num3 = 20.0;
			}
			value = double_21;
			num2 = double_21 + num3;
			fill = "#2A3B56";
			stroke = "#8A99AD";
			thickness = 1.5;
			num = 15.0;
		}
		double value2 = double_20 - double_23 / 2.0;
		double value3 = double_20 + double_23 / 2.0;
		string points = $"{value2},{value} {value3},{value} {value3},{num2} {value2},{num2}";
		CanvasShapes.Add(new PreviewShapeItem
		{
			Points = points,
			Fill = fill,
			Stroke = stroke,
			Thickness = thickness,
			Tag = int_14,
			IsSupport = true
		});
		double y = (flag ? (num2 + 20.0) : (num2 + 20.0));
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = double_20,
			Y1 = double_24 + 20.0,
			X2 = double_20,
			Y2 = y,
			Stroke = "#29B6F6",
			Thickness = 1.0
		});
		fIcHmAD20jT(double_20, double_24, 15.0, "#29B6F6", CanvasLines);
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_20 - 5.0,
			Y = double_24 - 8.0,
			Text = string_24,
			Color = "#29B6F6"
		});
	}

	private void GwCHmkLt4rJ(SecondaryBeamInfo secondaryBeamInfo_0, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, int int_14)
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
		CanvasShapes.Add(new PreviewShapeItem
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
		CanvasTexts.Add(new PreviewTextItem
		{
			X = double_20 - 10.0,
			Y = double_23 - 8.0,
			Text = text2,
			Color = "#29B6F6",
			FontSize = 10.0
		});
	}

	private void fIcHmAD20jT(double double_20, double double_21, double double_22, string string_24, ObservableCollection<PreviewLineItem> observableCollection_25)
	{
		int num = 16;
		double num2 = Math.PI / 8.0;
		for (int i = 0; i < num; i++)
		{
			double num3 = (double)i * num2;
			double num4 = (double)(i + 1) * num2;
			observableCollection_25.Add(new PreviewLineItem
			{
				X1 = double_20 + Math.Cos(num3) * double_22,
				Y1 = double_21 + Math.Sin(num3) * double_22,
				X2 = double_20 + Math.Cos(num4) * double_22,
				Y2 = double_21 + Math.Sin(num4) * double_22,
				Stroke = string_24,
				Thickness = 1.0
			});
		}
	}

	private void gHoHmFCsKrQ(double double_20, double double_21, double double_22, string string_24)
	{
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = double_20,
			Y1 = double_22,
			X2 = double_21,
			Y2 = double_22,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = double_20,
			Y1 = double_22 - 5.0,
			X2 = double_20,
			Y2 = double_22 + 5.0,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasLines.Add(new PreviewLineItem
		{
			X1 = double_21,
			Y1 = double_22 - 5.0,
			X2 = double_21,
			Y2 = double_22 + 5.0,
			Stroke = "#A0A0B0",
			Thickness = 1.0
		});
		CanvasTexts.Add(new PreviewTextItem
		{
			X = (double_20 + double_21) / 2.0 - 15.0,
			Y = double_22 - 15.0,
			Text = string_24,
			Color = "#E0E0E0"
		});
	}

	private void ApplySideBar()
	{
		lNOHmp2MvBS();
		RefreshRebarList();
		UpdateCanvas();
		if (eyfH3m19btJ != null)
		{
			SaveGroupConfig(eyfH3m19btJ);
		}
	}

	private void V7ZHmYqf5rU()
	{
		foreach (RebarSetModel item in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
		{
			rjUHcFxqMRN.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		RefreshRebarList();
		UpdateCanvas();
		if (eyfH3m19btJ != null)
		{
			SaveGroupConfig(eyfH3m19btJ);
		}
	}

	private void tkjHmdnnvWB()
	{
		if (SideBarLayers > 0)
		{
			int num = 0;
			int num2 = 0;
			BeamGroupModel beamGroupModel = eyfH3m19btJ;
			foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
			{
				bool flag = false;
				foreach (BeamSpanModel span in beamGroup.Spans)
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
				foreach (BeamSpanModel span2 in beamGroup.Spans)
				{
					double num4 = span2.Height;
					if (num4 <= 0.0 && span2.BeamElement != null)
					{
						try
						{
							BoundingBoxXYZ boundingBoxXYZ2 = span2.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ2 != null)
							{
								num4 = Math.Abs(boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
							}
						}
						catch
						{
						}
					}
					if (!(num4 < SideBarMinHeight) && beamGroup.Spans.IndexOf(span2) <= 0)
					{
						for (int num5 = 1; num5 <= SideBarLayers; num5++)
						{
							RebarSetModel item = new RebarSetModel
							{
								Type = BeamRebarType.SideBar,
								Quantity = 2,
								Diameter = "D" + SideBarDiameter,
								StartSupportIndex = 0,
								EndSupportIndex = beamGroup.Spans.Count,
								AnchorLeft = SideBarAnchor,
								AnchorRight = SideBarAnchor,
								AnchorXLeft = 0.0,
								AnchorXRight = 0.0,
								LayerIndex = num5,
								SectionIndex = "Layer" + num5
							};
							beamGroup.RebarSets.Add(item);
						}
					}
				}
				SaveGroupConfig(beamGroup);
				num++;
			}
			if (beamGroupModel != null)
			{
				eyfH3m19btJ = beamGroupModel;
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			System.Windows.MessageBox.Show($"Da ap dung thep gia cho {num} dam (H >= {SideBarMinHeight}mm).\nBo qua {num2} dam (H < {SideBarMinHeight}mm).", "Thong bao");
		}
		else
		{
			System.Windows.MessageBox.Show(Strings.Common_Msg_SelectLayerGt0, Strings.Common_Dialog_Notice);
		}
	}

	private void lNOHmp2MvBS()
	{
		foreach (RebarSetModel item3 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList())
		{
			rjUHcFxqMRN.RebarSets.Remove(item3);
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
		foreach (BeamSpanModel span in rjUHcFxqMRN.Spans)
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
		foreach (BeamSpanModel span2 in rjUHcFxqMRN.Spans)
		{
			double num3 = span2.Height;
			if (!(num3 > 0.0) && span2.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = span2.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ2 != null)
					{
						num3 = Math.Abs(boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num3 < SideBarMinHeight)
			{
				continue;
			}
			int num4 = rjUHcFxqMRN.Spans.IndexOf(span2);
			double num5 = ConcreteCover + StirrupDiameter + (double)TopMainDiameter / 2.0;
			_ = (span2.Height - ConcreteCover - StirrupDiameter - (double)BottomMainDiameter / 2.0 - num5) / (double)(SideBarLayers + 1);
			double sideBarAnchor = SideBarAnchor;
			double sideBarAnchor2 = SideBarAnchor;
			if (SideBarContinuous)
			{
				if (num4 <= 0)
				{
					for (int num6 = 1; num6 <= SideBarLayers; num6++)
					{
						RebarSetModel item = new RebarSetModel
						{
							Type = BeamRebarType.SideBar,
							Quantity = 2,
							Diameter = "D" + SideBarDiameter,
							StartSupportIndex = 0,
							EndSupportIndex = rjUHcFxqMRN.Spans.Count,
							AnchorLeft = sideBarAnchor,
							AnchorRight = sideBarAnchor2,
							AnchorXLeft = 0.0,
							AnchorXRight = 0.0,
							LayerIndex = num6,
							SectionIndex = "Layer" + num6
						};
						rjUHcFxqMRN.RebarSets.Add(item);
					}
				}
				continue;
			}
			int num7 = SideBarStartSpan - 1;
			int num8 = SideBarEndSpan - 1;
			if (num4 >= num7 && num4 <= num8)
			{
				for (int num9 = 1; num9 <= SideBarLayers; num9++)
				{
					RebarSetModel item2 = new RebarSetModel
					{
						Type = BeamRebarType.SideBar,
						Quantity = 2,
						Diameter = "D" + SideBarDiameter,
						StartSupportIndex = num4,
						EndSupportIndex = num4 + 1,
						AnchorLeft = sideBarAnchor,
						AnchorRight = sideBarAnchor2,
						AnchorXLeft = 0.0,
						AnchorXRight = 0.0,
						LayerIndex = num9,
						SectionIndex = "Span" + (num4 + 1) + "_Layer" + num9
					};
					rjUHcFxqMRN.RebarSets.Add(item2);
				}
			}
		}
		RefreshRebarList();
	}

	private void P0lHmtyEBSW(Document document_1, RebarSetModel rebarSetModel_0, RebarBarType rebarBarType_0, double double_20)
	{
		double num = 0.0032808398950131233;
		int num2 = rebarSetModel_0.StartSupportIndex;
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num3 >= rjUHcFxqMRN.Spans.Count)
		{
			num3 = rjUHcFxqMRN.Spans.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		int layerIndex = rebarSetModel_0.LayerIndex;
		List<Curve> list = new List<Curve>();
		Element element = null;
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		double num4 = 0.0;
		XYZ xYZ3 = null;
		for (int i = num2; i <= num3; i++)
		{
			BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[i];
			double num5 = beamSpanModel.Height;
			if (num5 <= 0.0 && beamSpanModel.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModel.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < SideBarMinHeight || beamSpanModel.BeamElement == null)
			{
				continue;
			}
			if (element == null)
			{
				element = beamSpanModel.BeamElement;
			}
			xYZ = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			if (!(beamSpanModel.BeamElement is FamilyInstance familyInstance))
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ4 = xYZ.CrossProduct(basisZ);
				if (xYZ4.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ4 = xYZ.CrossProduct(basisZ);
				}
				xYZ2 = xYZ4.Normalize();
			}
			else
			{
				xYZ2 = familyInstance.GetTransform().BasisY.Normalize();
			}
			double num6 = beamSpanModel.Width;
			double num7 = 0.0;
			if (!(num6 > 0.0))
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModel.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModel.StartPoint, xYZ).Project(xYZ5);
					if (intersectionResult != null)
					{
						num7 = (xYZ5 - intersectionResult.XYZPoint).DotProduct(xYZ2);
					}
				}
			}
			catch
			{
			}
			LVGHNUHZQjy(beamSpanModel.BeamElement, beamSpanModel.StartPoint, xYZ2, out var double_21, out var double_22);
			if (!(double_22 <= double_21) && double_22 - double_21 > 0.01)
			{
				num6 = (double_22 - double_21) / num;
			}
			double num8 = WluHNHyCCji(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_22: true);
			double num9 = WluHNHyCCji(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_22: false);
			double num10 = (ConcreteCover + StirrupDiameter + (double)TopMainDiameter / 2.0) * num;
			double num11 = (ConcreteCover + StirrupDiameter + (double)BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(SideBarLayers + 1);
			double z = num12 - num14 * (double)layerIndex;
			double num15 = num6 * num;
			double num16 = ConcreteCover * num;
			double result = 8.0;
			double.TryParse(SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out result);
			double num17 = result * num;
			double num18 = double_20 * num;
			double num19 = num16 + num17 + num18 / 2.0;
			num4 = num15 - 2.0 * num19;
			double num20 = beamSpanModel.LeftSupportWidth * num;
			double num21 = beamSpanModel.RightSupportWidth * num;
			XYZ xYZ6 = beamSpanModel.StartPoint + xYZ * (num20 / 2.0);
			XYZ xYZ7 = beamSpanModel.EndPoint - xYZ * (num21 / 2.0);
			if (i == num2)
			{
				xYZ6 -= xYZ * (rebarSetModel_0.AnchorLeft * num);
			}
			if (i == num3)
			{
				xYZ7 += xYZ * (rebarSetModel_0.AnchorRight * num);
			}
			double num22 = num7 - num4 / 2.0;
			xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, z) + xYZ2 * num22;
			xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, z) + xYZ2 * num22;
			if (xYZ3 != null && !(Math.Abs(xYZ6.Z - xYZ3.Z) * 304.8 > 50.5))
			{
				O7VHNnmdOoH(list, xYZ3, xYZ6);
			}
			O7VHNnmdOoH(list, xYZ6, xYZ7);
			xYZ3 = xYZ7;
		}
		if (list.Count == 0 || element == null)
		{
			return;
		}
		XYZ xYZ8 = xYZ2;
		if (xYZ8.IsZeroLength())
		{
			xYZ8 = new XYZ(0.0, 1.0, 0.0);
		}
		List<Curve> list2 = uoxHNsDfGgt(list);
		if (list2.Count <= 0)
		{
			return;
		}
		try
		{
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType_0, null, null, element, xYZ8, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar != null)
			{
				if (num4 > 0.0)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num4, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
				}
				UOFHNfHPTce(rebar, element, rebarSetModel_0);
				LFYHZiP9bv5.Add(rebar);
			}
		}
		catch (Exception)
		{
		}
	}

	private void bZsHmzyHpKr(Document document_1, RebarSetModel rebarSetModel_0, double double_20)
	{
		double num = 0.0032808398950131233;
		string VEfZlxAVREx = SideBarTieDiameter;
		List<RebarBarType> source = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		RebarBarType rebarBarType = source.FirstOrDefault((RebarBarType x) => x.Name == VEfZlxAVREx);
		if (rebarBarType == null)
		{
			double result = 0.0;
			if (double.TryParse(VEfZlxAVREx.Replace("D", "").Replace("T", "").Replace("Φ", "")
				.Trim(), out result) && result > 0.0)
			{
				double b2AZljHJm68 = result * num;
				rebarBarType = source.FirstOrDefault((RebarBarType x) => Math.Abs(x.BarNominalDiameter - b2AZljHJm68) < 0.002);
			}
		}
		if (rebarBarType == null)
		{
			rebarBarType = source.FirstOrDefault();
		}
		if (rebarBarType == null)
		{
			return;
		}
		int num2 = rebarSetModel_0.StartSupportIndex;
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num2 < 0)
		{
			num2 = 0;
		}
		if (num3 >= rjUHcFxqMRN.Spans.Count)
		{
			num3 = rjUHcFxqMRN.Spans.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		int layerIndex = rebarSetModel_0.LayerIndex;
		for (int num4 = num2; num4 <= num3; num4++)
		{
			BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[num4];
			double num5 = beamSpanModel.Height;
			if (num5 <= 0.0 && beamSpanModel.BeamElement != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = beamSpanModel.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						num5 = Math.Abs(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
					}
				}
				catch
				{
				}
			}
			if (num5 < SideBarMinHeight || beamSpanModel.BeamElement == null)
			{
				continue;
			}
			Element beamElement = beamSpanModel.BeamElement;
			XYZ xYZ = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ2 = XYZ.BasisZ;
			XYZ xYZ3 = xYZ.CrossProduct(xYZ2);
			if (xYZ3.IsZeroLength())
			{
				xYZ2 = XYZ.BasisX;
				xYZ3 = xYZ.CrossProduct(xYZ2);
			}
			XYZ xYZ4 = xYZ3.Normalize();
			double num6 = beamSpanModel.Width;
			double num7 = 0.0;
			if (!(num6 > 0.0))
			{
				num6 = 200.0;
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = beamSpanModel.BeamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(beamSpanModel.StartPoint, xYZ).Project(xYZ5);
					if (intersectionResult != null)
					{
						num7 = (xYZ5 - intersectionResult.XYZPoint).DotProduct(xYZ4);
					}
				}
			}
			catch
			{
			}
			LVGHNUHZQjy(beamSpanModel.BeamElement, beamSpanModel.StartPoint, xYZ4, out var double_21, out var double_22);
			if (double_22 > double_21 && !(double_22 - double_21 <= 0.01))
			{
				num6 = (double_22 - double_21) / num;
			}
			double num8 = WluHNHyCCji(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_22: true);
			double num9 = WluHNHyCCji(beamSpanModel.BeamElement, beamSpanModel.StartPoint, bool_22: false);
			double num10 = (ConcreteCover + StirrupDiameter + (double)TopMainDiameter / 2.0) * num;
			double num11 = (ConcreteCover + StirrupDiameter + (double)BottomMainDiameter / 2.0) * num;
			double num12 = num8 - num10;
			double num13 = num9 + num11;
			double num14 = (num12 - num13) / (double)(SideBarLayers + 1);
			double num15 = num12 - num14 * (double)layerIndex;
			double num16 = num6 * num;
			double num17 = ConcreteCover * num;
			double num18 = 0.0;
			if (rebarBarType != null)
			{
				Parameter parameter = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null)
				{
					num18 = parameter.AsDouble();
				}
			}
			if (!(num18 > 0.0))
			{
				num18 = (double.TryParse(SideBarTieDiameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result2) ? (result2 / 304.8) : (10.0 / 381.0));
			}
			double num19 = num17;
			double num20 = beamSpanModel.LeftSupportWidth * num;
			double num21 = beamSpanModel.RightSupportWidth * num;
			XYZ xYZ6 = beamSpanModel.StartPoint + xYZ * (num20 / 2.0);
			XYZ source2 = beamSpanModel.EndPoint - xYZ * (num21 / 2.0);
			double arrayLength = xYZ6.DistanceTo(source2);
			double spacing = SideBarTieSpacing * num;
			XYZ xYZ7 = new XYZ(xYZ6.X, xYZ6.Y, num15) + xYZ4 * num7;
			double num22 = double_20 * num / 2.0 + num18 / 2.0;
			double num23 = (num8 + num9) / 2.0;
			bool flag = num15 > num23;
			XYZ xYZ8 = xYZ2 * (flag ? num22 : (0.0 - num22));
			double num24 = num16 / 2.0 - num19;
			XYZ xYZ9 = xYZ7 - xYZ4 * num24 + xYZ8;
			XYZ xYZ10 = xYZ7 + xYZ4 * num24 + xYZ8;
			XYZ xYZ11 = (flag ? (-xYZ2) : xYZ2);
			if ((-(xYZ10 - xYZ9).Normalize().CrossProduct(xYZ).Normalize()).DotProduct(xYZ11) < 0.0)
			{
				XYZ xYZ12 = xYZ9;
				xYZ9 = xYZ10;
				xYZ10 = xYZ12;
			}
			List<Curve> list = new List<Curve>();
			O7VHNnmdOoH(list, xYZ9, xYZ10);
			RebarHookType rebarHookType = SideBarTieSelectedHook;
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135"));
			}
			if (rebarHookType == null)
			{
				rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			}
			try
			{
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType, beamElement, xYZ, list, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(spacing, arrayLength, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					document_1.Regenerate();
					RebarApiCompat.nY9eVN6TaEe(rebar, xYZ11);
					UOFHNfHPTce(rebar, beamElement, rebarSetModel_0, "ThepGia_Dai");
					LFYHZiP9bv5.Add(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private void GQ8HjVjuKi2(Document document_1, BeamStructuralStirrupModel beamStructuralStirrupModel_2, List<BeamSpanModel> list_5)
	{
		if (rjUHcFxqMRN?.RebarSets != null)
		{
			RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
			RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_2.SpanIndex) ?? rebarSetModel;
			if (rebarSetModel2 != null)
			{
				beamStructuralStirrupModel_2.Diameter = rebarSetModel2.Diameter;
			}
		}
		bool num = beamStructuralStirrupModel_2.DefinedPairs != null && beamStructuralStirrupModel_2.DefinedPairs.Count > 0;
		bool flag = (beamStructuralStirrupModel_2.VerticalIndicesList != null && beamStructuralStirrupModel_2.VerticalIndicesList.Count > 0) || (beamStructuralStirrupModel_2.VerticalClosedRanges != null && beamStructuralStirrupModel_2.VerticalClosedRanges.Count > 0);
		bool flag2 = beamStructuralStirrupModel_2.HorizontalIndicesList != null && beamStructuralStirrupModel_2.HorizontalIndicesList.Count > 0;
		if (!num && !flag && !flag2)
		{
			return;
		}
		int HKnZlbXWD5h = beamStructuralStirrupModel_2.SpanIndex;
		if (HKnZlbXWD5h < 0 || HKnZlbXWD5h >= list_5.Count)
		{
			return;
		}
		BeamSpanModel beamSpanModel = list_5[HKnZlbXWD5h];
		Element beamElement = beamSpanModel.BeamElement;
		if (beamElement == null)
		{
			return;
		}
		string s = (beamStructuralStirrupModel_2.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
		double result = 6.0;
		double.TryParse(s, out result);
		double RXrZlDQacot = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - RXrZlDQacot) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		double num2 = 0.0032808398950131233;
		XYZ startPoint = beamSpanModel.StartPoint;
		XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = new XYZ(1.0, 0.0, 0.0);
		}
		XYZ xYZ3;
		XYZ xYZ4;
		if (!(beamElement is FamilyInstance familyInstance))
		{
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			xYZ3 = xYZ2.Normalize();
			xYZ4 = xYZ.CrossProduct(xYZ3).Normalize();
		}
		else
		{
			Transform transform = familyInstance.GetTransform();
			XYZ xYZ5 = transform.BasisY.Normalize();
			XYZ xYZ6 = transform.BasisZ.Normalize();
			if (Math.Abs(xYZ6.Z) < Math.Abs(xYZ5.Z))
			{
				xYZ3 = xYZ6;
				xYZ4 = xYZ5;
			}
			else
			{
				xYZ3 = xYZ5;
				xYZ4 = xYZ6;
			}
		}
		RebarApiCompat.YcaeVjCEqiq($"[DamMong] CreateStructuralStirrupsForSpan: dir={xYZ}, xVec={xYZ3}, yVec={xYZ4}");
		double num3 = beamSpanModel.Width;
		double num4 = beamSpanModel.Height;
		if (!(num3 > 0.0))
		{
			num3 = 200.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 400.0;
		}
		double num5 = ConcreteCover * num2;
		double num6 = ConcreteCover * num2;
		double num7 = ConcreteCover * num2;
		double num8 = num5 * 304.8;
		double num9 = num6 * 304.8;
		double num10 = num7 * 304.8;
		double num11 = (num10 + StirrupDiameter) * num2;
		double result2 = 16.0;
		IEnumerable<RebarSetModel> source = rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopMain || x.Type == BeamRebarType.BottomMain);
		if (!source.Any())
		{
			goto IL_0393;
		}
		string? text = source.Max((RebarSetModel x) => x.Diameter);
		object obj;
		if (text != null)
		{
			obj = text.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj != null)
			{
				goto IL_184c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "16";
		goto IL_184c;
		IL_0632:
		bool flag3 = true;
		int num12;
		int num13;
		double result3;
		double result4;
		if (num12 <= num13)
		{
			if (num13 == num12)
			{
				flag3 = result3 >= result4;
			}
		}
		else
		{
			flag3 = false;
		}
		List<Tuple<bool, int, int>> list = new List<Tuple<bool, int, int>>();
		if (beamStructuralStirrupModel_2.VerticalIndicesList != null)
		{
			foreach (int verticalIndices in beamStructuralStirrupModel_2.VerticalIndicesList)
			{
				list.Add(new Tuple<bool, int, int>(item1: false, verticalIndices, verticalIndices));
			}
		}
		if (beamStructuralStirrupModel_2.VerticalClosedRanges != null)
		{
			foreach (Tuple<int, int> verticalClosedRange in beamStructuralStirrupModel_2.VerticalClosedRanges)
			{
				list.Add(new Tuple<bool, int, int>(item1: false, verticalClosedRange.Item1, verticalClosedRange.Item2));
			}
		}
		if (beamStructuralStirrupModel_2.HorizontalIndicesList != null)
		{
			foreach (int horizontalIndices in beamStructuralStirrupModel_2.HorizontalIndicesList)
			{
				list.Add(new Tuple<bool, int, int>(item1: true, horizontalIndices, horizontalIndices));
			}
		}
		double num16;
		double num21;
		List<Tuple<double, double, double>> list7;
		XYZ xYZ17;
		RebarHookType rebarHookType2;
		for (int num14 = 0; num14 < list.Count; num14++)
		{
			Tuple<bool, int, int> tuple = list[num14];
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			bool flag4 = beamStructuralStirrupModel_2.UseClosedStirrup && !item;
			XYZ xYZ7 = null;
			XYZ xYZ8 = null;
			double num15 = 0.0;
			if (item)
			{
				HashSet<double> n7gZlXNPhBK = new HashSet<double>();
				Dictionary<double, List<RebarSetModel>> Cj3Zl0kI40K = new Dictionary<double, List<RebarSetModel>>();
				Action<double, RebarSetModel> action = (double yVal, RebarSetModel rb) =>
				{
					double num79 = Math.Round(yVal, 4);
					n7gZlXNPhBK.Add(num79);
					if (!Cj3Zl0kI40K.ContainsKey(num79))
					{
						Cj3Zl0kI40K[num79] = new List<RebarSetModel>();
					}
					Cj3Zl0kI40K[num79].Add(rb);
				};
				foreach (RebarSetModel item8 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type != BeamRebarType.TopMain)
					{
						if (x.Type != BeamRebarType.BottomAdd)
						{
							return false;
						}
						return x.StartSupportIndex == HKnZlbXWD5h;
					}
					return x.StartSupportIndex <= HKnZlbXWD5h && x.EndSupportIndex > HKnZlbXWD5h;
				}))
				{
					double arg = num16 / 2.0 - (double)((item8.LayerIndex > 0) ? (item8.LayerIndex - 1) : 0) * (LayerSpacing / 304.8);
					action(arg, item8);
				}
				foreach (RebarSetModel item9 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) =>
				{
					if (x.Type == BeamRebarType.BottomMain)
					{
						if (x.StartSupportIndex > HKnZlbXWD5h)
						{
							return false;
						}
						return x.EndSupportIndex > HKnZlbXWD5h;
					}
					if (x.Type != BeamRebarType.TopAdd)
					{
						return false;
					}
					return x.StartSupportIndex == HKnZlbXWD5h || x.StartSupportIndex == HKnZlbXWD5h + 1;
				}))
				{
					double arg2 = 0.0 - num16 / 2.0 + (double)((item9.LayerIndex > 0) ? (item9.LayerIndex - 1) : 0) * (LayerSpacing / 304.8);
					action(arg2, item9);
				}
				List<RebarSetModel> list2 = rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar && x.StartSupportIndex <= HKnZlbXWD5h && x.EndSupportIndex > HKnZlbXWD5h).ToList();
				if (list2.Any() && SideBarLayers > 0)
				{
					double num17 = num16 / (double)(SideBarLayers + 1);
					double num18 = num16 / 2.0;
					foreach (RebarSetModel item10 in list2)
					{
						int num19 = ((item10.LayerIndex <= 0) ? 1 : item10.LayerIndex);
						double arg3 = num18 - num17 * (double)num19;
						action(arg3, item10);
					}
				}
				if (n7gZlXNPhBK.Count == 0)
				{
					n7gZlXNPhBK.Add(0.0);
				}
				List<double> list3 = n7gZlXNPhBK.OrderByDescending((double y) => y).ToList();
				int index = Math.Min(item2, Math.Max(0, list3.Count - 1));
				double num20 = list3[index];
				xYZ7 = new XYZ((0.0 - num21) / 2.0 + num11, num20, 0.0);
				xYZ8 = new XYZ(num21 / 2.0 - num11, num20, 0.0);
				List<Tuple<double, double>> list4 = new List<Tuple<double, double>>();
				double leftSupportWidth = beamSpanModel.LeftSupportWidth;
				double rightSupportWidth = beamSpanModel.RightSupportWidth;
				double num22 = leftSupportWidth / 2.0;
				double num23 = beamSpanModel.Length - rightSupportWidth / 2.0;
				if (Cj3Zl0kI40K.ContainsKey(Math.Round(num20, 4)))
				{
					List<RebarSetModel> list5 = Cj3Zl0kI40K[Math.Round(num20, 4)];
					if (!list5.Any((RebarSetModel b) =>
					{
						if ((b.Type == BeamRebarType.TopMain && b.StartSupportIndex <= HKnZlbXWD5h && b.EndSupportIndex > HKnZlbXWD5h) || (b.Type == BeamRebarType.BottomMain && b.StartSupportIndex <= HKnZlbXWD5h && b.EndSupportIndex > HKnZlbXWD5h))
						{
							return true;
						}
						return b.Type == BeamRebarType.SideBar && b.StartSupportIndex <= HKnZlbXWD5h && b.EndSupportIndex > HKnZlbXWD5h && SideBarContinuous;
					}))
					{
						foreach (RebarSetModel item11 in list5)
						{
							if (item11.Type != BeamRebarType.TopAdd)
							{
								if (item11.Type != BeamRebarType.BottomAdd)
								{
									if (item11.Type == BeamRebarType.SideBar && item11.StartSupportIndex == HKnZlbXWD5h && item11.EndSupportIndex == HKnZlbXWD5h + 1)
									{
										double num24 = num22 + item11.AnchorLeft;
										double num25 = num23 - item11.AnchorRight;
										if (!(num24 >= num22))
										{
											num24 = num22;
										}
										if (!(num25 <= num23))
										{
											num25 = num23;
										}
										if (num25 > num24)
										{
											list4.Add(new Tuple<double, double>(num24, num25));
										}
									}
									continue;
								}
								int startSupportIndex = item11.StartSupportIndex;
								int endSupportIndex = item11.EndSupportIndex;
								if (HKnZlbXWD5h >= startSupportIndex && HKnZlbXWD5h < endSupportIndex)
								{
									int index2 = ((startSupportIndex >= 0 && startSupportIndex < rjUHcFxqMRN.Spans.Count) ? startSupportIndex : HKnZlbXWD5h);
									int index3 = ((endSupportIndex - 1 >= 0 && endSupportIndex - 1 < rjUHcFxqMRN.Spans.Count) ? (endSupportIndex - 1) : HKnZlbXWD5h);
									BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[index2];
									BeamSpanModel beamSpanModel3 = rjUHcFxqMRN.Spans[index3];
									XYZ startPoint2 = beamSpanModel2.StartPoint;
									XYZ endPoint = beamSpanModel3.EndPoint;
									double num26 = beamSpanModel2.LeftSupportWidth / 304.8;
									double num27 = beamSpanModel3.RightSupportWidth / 304.8;
									XYZ xYZ9 = (endPoint - startPoint2).Normalize();
									if (xYZ9.IsZeroLength())
									{
										xYZ9 = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
									}
									if (xYZ9.IsZeroLength())
									{
										xYZ9 = new XYZ(1.0, 0.0, 0.0);
									}
									XYZ xYZ10 = startPoint2 + xYZ9 * (num26 / 2.0);
									XYZ xYZ11 = endPoint - xYZ9 * (num27 / 2.0);
									XYZ xYZ12 = (xYZ10 + xYZ11) / 2.0;
									XYZ xYZ13 = xYZ12 - xYZ9 * (item11.AnchorLeft / 304.8);
									XYZ xYZ14 = xYZ12 + xYZ9 * (item11.AnchorRight / 304.8);
									XYZ xYZ15 = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize();
									if (xYZ15.IsZeroLength())
									{
										xYZ15 = new XYZ(1.0, 0.0, 0.0);
									}
									double val = (xYZ13 - beamSpanModel.StartPoint).DotProduct(xYZ15) * 304.8;
									double val2 = (xYZ14 - beamSpanModel.StartPoint).DotProduct(xYZ15) * 304.8;
									double num28 = Math.Min(val, val2);
									double num29 = Math.Max(val, val2);
									if (!(num28 >= num22))
									{
										num28 = num22;
									}
									if (!(num29 <= num23))
									{
										num29 = num23;
									}
									if (num29 > num28)
									{
										list4.Add(new Tuple<double, double>(num28, num29));
									}
								}
								continue;
							}
							if (item11.StartSupportIndex == HKnZlbXWD5h)
							{
								double num30 = num22;
								double num31 = num22 + item11.AnchorRight;
								if (!(num31 <= num23))
								{
									num31 = num23;
								}
								if (num31 > num30)
								{
									list4.Add(new Tuple<double, double>(num30, num31));
								}
							}
							if (item11.StartSupportIndex == HKnZlbXWD5h + 1)
							{
								double num32 = num23;
								double num33 = num23 - item11.AnchorLeft;
								if (!(num33 >= num22))
								{
									num33 = num22;
								}
								if (num32 > num33)
								{
									list4.Add(new Tuple<double, double>(num33, num32));
								}
							}
						}
						if (list4.Count > 1)
						{
							list4 = list4.OrderBy((Tuple<double, double> tuple2) => tuple2.Item1).ToList();
							List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
							double item4 = list4[0].Item1;
							double num34 = list4[0].Item2;
							for (int num35 = 1; num35 < list4.Count; num35++)
							{
								if (list4[num35].Item1 > num34)
								{
									list6.Add(new Tuple<double, double>(item4, num34));
									item4 = list4[num35].Item1;
									num34 = list4[num35].Item2;
								}
								else
								{
									num34 = Math.Max(num34, list4[num35].Item2);
								}
							}
							list6.Add(new Tuple<double, double>(item4, num34));
							list4 = list6;
						}
					}
					else
					{
						list4.Add(new Tuple<double, double>(num22, num23));
					}
				}
				if (list4.Count == 0)
				{
					list4.Add(new Tuple<double, double>(num22, num23));
				}
				list7 = list4.Select((Tuple<double, double> h) => new Tuple<double, double, double>(h.Item1, h.Item2, beamStructuralStirrupModel_2.HSpacing)).ToList();
			}
			else
			{
				int num36 = ((!flag3) ? num12 : num13);
				int num37 = Math.Min(item2, Math.Max(0, num36 - 1));
				double num38 = ((num36 > 1) ? ((double)num37 / (double)(num36 - 1)) : 0.5);
				int num39 = Math.Min(item3, Math.Max(0, num36 - 1));
				double num40 = ((num36 > 1) ? ((double)num39 / (double)(num36 - 1)) : 0.5);
				double double_ = (num38 + num40) / 2.0;
				num15 = Math.Abs(num40 - num38) * num21;
				xYZ7 = hI2HjsoqAdP(double_, bool_22: true, 1, num21, num16, num11);
				xYZ8 = hI2HjsoqAdP(double_, bool_22: false, 1, num21, num16, num11);
			}
			foreach (Tuple<double, double, double> item12 in list7)
			{
				double item5 = item12.Item1;
				double item6 = item12.Item2;
				double item7 = item12.Item3;
				double num41 = item6 - item5;
				if (num41 < 10.0)
				{
					continue;
				}
				XYZ xYZ16 = xYZ17 + xYZ * (item5 * num2);
				double num42 = num4 * num2 - num5 - num6;
				RebarBarType barType = rebarBarType;
				RebarHookType rebarHookType = rebarHookType2;
				double num43 = item7;
				double num44 = num41;
				double num45 = 0.0;
				XYZ xYZ18;
				XYZ xYZ19;
				XYZ xYZ22;
				if (!item)
				{
					string s2 = (beamStructuralStirrupModel_2.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result5 = 6.0;
					double.TryParse(s2, out result5);
					double num46 = (result2 / 2.0 + result5 / 2.0) / 304.8;
					num45 = (xYZ7.X + xYZ8.X) / 2.0;
					double num47 = num42 / 2.0;
					double num48 = 0.0;
					xYZ18 = xYZ16 + xYZ3 * num45 + xYZ4 * (num47 - num48);
					xYZ19 = xYZ16 + xYZ3 * num45 - xYZ4 * (num47 - num48);
					if (!flag4)
					{
						XYZ xYZ20 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
						if (!(Math.Abs(xYZ.X) > Math.Abs(xYZ.Y)))
						{
							if (!(xYZ20.X >= 0.0))
							{
								xYZ20 = -xYZ20;
							}
						}
						else if (xYZ20.Y < 0.0)
						{
							xYZ20 = -xYZ20;
						}
						XYZ xYZ21 = xYZ20 * num46;
						xYZ18 += xYZ21;
						xYZ19 += xYZ21;
					}
					xYZ22 = xYZ;
				}
				else
				{
					string s3 = (beamStructuralStirrupModel_2.HDiameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
					double result6 = 6.0;
					double.TryParse(s3, out result6);
					double num49 = (result2 / 2.0 + result6 / 2.0) / 304.8;
					double num50 = (xYZ7.Y + xYZ8.Y) / 2.0;
					double num51 = (num3 * num2 - 2.0 * num7) / 2.0;
					double num52 = 0.0;
					xYZ18 = xYZ16 + xYZ3 * (0.0 - num51 + num52) + xYZ4 * num50;
					xYZ19 = xYZ16 + xYZ3 * (num51 - num52) + xYZ4 * num50;
					XYZ xYZ23 = xYZ4 * ((num50 <= 0.0) ? num49 : (0.0 - num49));
					xYZ18 += xYZ23;
					xYZ19 += xYZ23;
					xYZ22 = xYZ;
					double rMTZlfkW1L6 = result6 / 304.8;
					RebarBarType rebarBarType2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - rMTZlfkW1L6) < 0.0001);
					if (rebarBarType2 != null)
					{
						barType = rebarBarType2;
					}
					if (beamStructuralStirrupModel_2.HSelectedHook != null)
					{
						rebarHookType = beamStructuralStirrupModel_2.HSelectedHook;
					}
					num43 = beamStructuralStirrupModel_2.HSpacing;
				}
				if (!flag4)
				{
					XYZ xYZ25;
					if (!item)
					{
						XYZ xYZ24 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0).Normalize();
						if (!(Math.Abs(xYZ.X) > Math.Abs(xYZ.Y)))
						{
							if (!(xYZ24.X >= 0.0))
							{
								xYZ24 = -xYZ24;
							}
						}
						else if (xYZ24.Y < 0.0)
						{
							xYZ24 = -xYZ24;
						}
						xYZ25 = (-xYZ24).Normalize();
					}
					else
					{
						xYZ25 = (((xYZ7.Y + xYZ8.Y) / 2.0 <= 0.0) ? (-xYZ4) : xYZ4).Normalize();
					}
					XYZ xYZ26 = (xYZ19 - xYZ18).Normalize().CrossProduct(xYZ22);
					if (!xYZ26.IsZeroLength())
					{
						xYZ26 = xYZ26.Normalize();
					}
					bool flag5 = xYZ26.DotProduct(xYZ25) < 0.0;
					XYZ xyz_ = ((!flag5) ? xYZ18 : xYZ19);
					XYZ xyz_2 = ((!flag5) ? xYZ19 : xYZ18);
					List<Curve> list8 = new List<Curve>();
					O7VHNnmdOoH(list8, xyz_, xyz_2);
					try
					{
						Rebar rebar = null;
						RebarShape rebarShape = new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape x) => x.Name.Equals("M_01", StringComparison.OrdinalIgnoreCase) || x.Name.Equals("M01", StringComparison.OrdinalIgnoreCase));
						rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, barType, null, null, beamElement, xYZ22, list8, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
						if (rebar != null && rebarShape != null)
						{
							try
							{
								rebar.GetShapeDrivenAccessor()?.SetRebarShapeId(rebarShape.Id);
							}
							catch (Exception ex)
							{
								RebarApiCompat.YcaeVjCEqiq("Loi khi set RebarShape M_01: " + ex.Message);
							}
						}
						if (rebar == null)
						{
							continue;
						}
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
						if (rebarHookType != null)
						{
							try
							{
								rebar.SetHookTypeId(0, rebarHookType.Id);
								rebar.SetHookTypeId(1, rebarHookType.Id);
								document_1.Regenerate();
								RebarApiCompat.nY9eVN6TaEe(rebar, xYZ25);
							}
							catch (Exception ex2)
							{
								RebarApiCompat.YcaeVjCEqiq("Loi khi gan moc: " + ex2.Message);
							}
						}
						double arrayLength = num44 * num2;
						double num53 = num43 * num2;
						if (!(num53 >= 0.001))
						{
							num53 = 0.5;
						}
						bool barsOnNormalSide = true;
						XYZ normal = shapeDrivenAccessor.Normal;
						if (!normal.IsZeroLength())
						{
							barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
						}
						shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num53, arrayLength, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
						UOFHNfHPTce(rebar, beamElement, beamStructuralStirrupModel_2);
						LFYHZiP9bv5.Add(rebar);
					}
					catch (Exception)
					{
					}
					continue;
				}
				string s4 = (beamStructuralStirrupModel_2.Diameter ?? "D6").Replace("D", "").Replace("T", "").Replace("Φ", "");
				double result7 = 6.0;
				double.TryParse(s4, out result7);
				double num54 = Math.Round((num15 + (result2 + result7) * num2) * 304.8 / 5.0) * 5.0;
				if (!(num54 >= 50.0))
				{
					num54 = 50.0;
				}
				double num55 = Math.Round(num42 * 304.8);
				if (!(num55 >= 50.0))
				{
					num55 = 50.0;
				}
				double num56 = Math.Max(30.0, num54 - result7);
				double num57 = Math.Max(30.0, num55 - result7);
				double num58 = num56 / 2.0 * num2;
				double num59 = num57 / 2.0 * num2;
				XYZ xYZ27 = xYZ16 + xYZ3 * num45;
				XYZ xYZ28 = xYZ27 - xYZ3 * num58 + xYZ4 * num59;
				XYZ xYZ29 = xYZ27 + xYZ3 * num58 + xYZ4 * num59;
				XYZ xYZ30 = xYZ27 - xYZ3 * num58 - xYZ4 * num59;
				XYZ xYZ31 = xYZ27 + xYZ3 * num58 - xYZ4 * num59;
				List<Curve> list9 = new List<Curve>();
				O7VHNnmdOoH(list9, xYZ28, xYZ30);
				O7VHNnmdOoH(list9, xYZ30, xYZ31);
				O7VHNnmdOoH(list9, xYZ31, xYZ29);
				O7VHNnmdOoH(list9, xYZ29, xYZ28);
				RebarBarType barType2 = rebarBarType;
				double num60 = item7;
				double num61 = num41;
				try
				{
					Rebar rebar2 = null;
					RebarShape rebarShape2 = null;
					RebarSetModel rebarSetModel3 = Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == beamStructuralStirrupModel_2.SpanIndex) ?? Model.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
					if (rebarSetModel3?.SelectedShape != null)
					{
						rebarShape2 = rebarSetModel3.SelectedShape;
					}
					RebarHookType rebarHookType3 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					rebar2 = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, barType2, rebarHookType3, rebarHookType3, beamElement, xYZ, list9, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar2 != null && rebarShape2 != null)
					{
						try
						{
							RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
							XYZ xYZ32;
							double num62;
							double num63;
							Parameter parameter;
							Parameter parameter2;
							Parameter parameter3;
							Parameter parameter4;
							int num64;
							double num65;
							if (shapeDrivenAccessor2 != null)
							{
								BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar2).get_BoundingBox((Autodesk.Revit.DB.View)null);
								xYZ32 = ((boundingBoxXYZ == null) ? null : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0));
								shapeDrivenAccessor2.SetRebarShapeId(rebarShape2.Id);
								num62 = num54 * num2;
								num63 = num55 * num2;
								parameter = rebar2.LookupParameter("A");
								parameter2 = rebar2.LookupParameter("B");
								parameter3 = rebar2.LookupParameter("C");
								parameter4 = rebar2.LookupParameter("D");
								Parameter parameter5 = rebar2.LookupParameter("E");
								if (parameter5 == null)
								{
									if (parameter == null || parameter2 == null)
									{
										num64 = 0;
									}
									else
									{
										num64 = ((Math.Abs(parameter.AsDouble() - num63) < Math.Abs(parameter.AsDouble() - num62)) ? 1 : 0);
										if (num64 != 0)
										{
											num65 = num63;
											goto IL_13a4;
										}
									}
									num65 = num62;
									goto IL_13a4;
								}
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(num63);
								}
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num63);
								}
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num62);
								}
								if (!parameter5.IsReadOnly)
								{
									parameter5.Set(num62);
								}
								goto IL_13cb;
							}
							goto end_IL_12e8;
							IL_13a4:
							double value = num65;
							double value2 = ((num64 == 0) ? num63 : num62);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(value);
							}
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(value2);
							}
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(value);
							}
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(value2);
							}
							goto IL_13cb;
							IL_13cb:
							document_1.Regenerate();
							if (xYZ32 != null)
							{
								BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar2).get_BoundingBox((Autodesk.Revit.DB.View)null);
								if (boundingBoxXYZ2 != null)
								{
									XYZ xYZ33 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
									XYZ xYZ34 = xYZ32 - xYZ33;
									if (xYZ34.GetLength() > 0.001)
									{
										ElementTransformUtils.MoveElement(document_1, rebar2.Id, xYZ34);
									}
								}
							}
							end_IL_12e8:;
						}
						catch (Exception ex4)
						{
							RebarApiCompat.YcaeVjCEqiq("Loi set shape dai kin nhanh (DM): " + ex4.Message);
						}
					}
					if (rebar2 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar2.GetShapeDrivenAccessor();
						double arrayLength2 = num61 * num2;
						double num66 = num60 * num2;
						if (!(num66 >= 0.001))
						{
							num66 = 0.5;
						}
						bool barsOnNormalSide2 = true;
						XYZ normal2 = shapeDrivenAccessor3.Normal;
						if (!normal2.IsZeroLength())
						{
							barsOnNormalSide2 = xYZ.DotProduct(normal2) >= 0.0;
						}
						shapeDrivenAccessor3.SetLayoutAsMaximumSpacing(num66, arrayLength2, barsOnNormalSide2, includeFirstBar: true, includeLastBar: true);
						UOFHNfHPTce(rebar2, beamElement, beamStructuralStirrupModel_2);
						LFYHZiP9bv5.Add(rebar2);
					}
				}
				catch (Exception ex5)
				{
					RebarApiCompat.YcaeVjCEqiq("Loi tao dai kin nhanh (DM): " + ex5.Message);
				}
			}
		}
		return;
		IL_1a63:
		object obj2;
		double.TryParse((string?)obj2, out result4);
		goto IL_0632;
		IL_0393:
		num21 = (num3 - 2.0 * num10 - 2.0 * StirrupDiameter - result2) * num2;
		num16 = (num4 - num8 - num9 - 2.0 * StirrupDiameter - result2) * num2;
		double num67 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: true);
		double num68 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: false);
		double z = (num67 + num68) / 2.0;
		double num69 = 0.0;
		try
		{
			BoundingBoxXYZ boundingBoxXYZ3 = beamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ3 != null)
			{
				XYZ xYZ35 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
				IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ35);
				if (intersectionResult != null)
				{
					num69 = (xYZ35 - intersectionResult.XYZPoint).DotProduct(xYZ3);
				}
			}
		}
		catch
		{
		}
		xYZ17 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num69;
		double num70 = beamSpanModel.LeftSupportWidth / 2.0;
		double num71 = beamSpanModel.Length - beamSpanModel.LeftSupportWidth / 2.0 - beamSpanModel.RightSupportWidth / 2.0;
		double num72 = num70 + num71;
		double num73 = num71 / SupportZoneDivisor;
		double num74 = num71 / SupportZoneDivisor;
		if (!(num73 >= 50.0))
		{
			num73 = 50.0;
		}
		if (!(num74 >= 50.0))
		{
			num74 = 50.0;
		}
		double num75 = num70 + num73;
		double num76 = num72 - num74;
		list7 = new List<Tuple<double, double, double>>
		{
			new Tuple<double, double, double>(num70 + StirrupOffset, num75, beamStructuralStirrupModel_2.SpacingSupport)
		};
		double num77 = num75 + beamStructuralStirrupModel_2.SpacingCenter;
		double num78 = num76 - beamStructuralStirrupModel_2.SpacingCenter;
		if (!(num78 < num77))
		{
			list7.Add(new Tuple<double, double, double>(num77, num78, beamStructuralStirrupModel_2.SpacingCenter));
		}
		list7.Add(new Tuple<double, double, double>(num76, num72 - StirrupOffset, beamStructuralStirrupModel_2.SpacingSupport));
		rebarHookType2 = beamStructuralStirrupModel_2.SelectedHook;
		if (rebarHookType2 == null)
		{
			rebarHookType2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault();
		}
		num13 = 2;
		num12 = 2;
		result3 = 16.0;
		result4 = 16.0;
		RebarSetModel rebarSetModel4 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopMain && r.LayerIndex == 1);
		if (rebarSetModel4 == null || rebarSetModel4.Quantity <= 1)
		{
			goto IL_060e;
		}
		num13 = rebarSetModel4.Quantity;
		string diameter = rebarSetModel4.Diameter;
		object obj4;
		if (diameter != null)
		{
			obj4 = diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj4 != null)
			{
				goto IL_19dc;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "16";
		goto IL_19dc;
		IL_060e:
		RebarSetModel rebarSetModel5 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.BottomMain && r.LayerIndex == 1);
		if (rebarSetModel5 == null || rebarSetModel5.Quantity <= 1)
		{
			goto IL_0632;
		}
		num12 = rebarSetModel5.Quantity;
		string diameter2 = rebarSetModel5.Diameter;
		if (diameter2 != null)
		{
			obj2 = diameter2.Replace("D", "").Replace("T", "").Replace("Φ", "");
			if (obj2 != null)
			{
				goto IL_1a63;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "16";
		goto IL_1a63;
		IL_184c:
		double.TryParse((string?)obj, out result2);
		goto IL_0393;
		IL_19dc:
		double.TryParse((string?)obj4, out result3);
		goto IL_060e;
	}

	private XYZ mgkHjnqN4V8(int int_14, double double_20, double double_21, double double_22)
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

	private XYZ hI2HjsoqAdP(double double_20, bool bool_22, int int_14, double double_21, double double_22, double double_23)
	{
		double num = double_22 / 2.0;
		double num2 = LayerSpacing / 304.8;
		double x = (double_20 - 0.5) * double_21;
		double y = ((!bool_22) ? (0.0 - num + (double)(int_14 - 1) * num2) : (num - (double)(int_14 - 1) * num2));
		return new XYZ(x, y, 0.0);
	}

	private void RefreshRebarList()
	{
		RebarList.Clear();
		if (rjUHcFxqMRN == null)
		{
			return;
		}
		foreach (RebarSetModel item in rjUHcFxqMRN.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type == CnkHTCvL5b7).ToList())
		{
			RebarList.Add(item);
		}
	}

	public void VtyHjHuj8h3(BeamSpanTreeItem beamSpanTreeItem_0)
	{
		if (beamSpanTreeItem_0 != null)
		{
			BeamGroupModel beamGroupModel = rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => g.Index == beamSpanTreeItem_0.GroupIndex);
			if (beamGroupModel != null && beamGroupModel != eyfH3m19btJ)
			{
				SelectedGroup = beamGroupModel;
			}
			string text = $"Span {beamSpanTreeItem_0.SpanIndex + 1}";
			if (SectionViews.Contains(text) && SelectedSectionView != text)
			{
				SelectedSectionView = text;
			}
			else
			{
				bLvHmOa1mQG();
			}
		}
	}

	private void PopulateBeamListItems()
	{
		BeamListItems.Clear();
		BeamLevelItems.Clear();
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count == 0)
		{
			return;
		}
		foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
		{
			string spanInfo = $"{beamGroup.Spans.Count} Span";
			BeamGroupTreeItem beamGroupTreeItem2 = new BeamGroupTreeItem
			{
				ItemType = BeamListItemType.Group,
				GroupIndex = beamGroup.Index,
				DisplayName = (string.IsNullOrEmpty(beamGroup.Name) ? $"Group {beamGroup.Index + 1}" : beamGroup.Name),
				Section = $"{beamGroup.BeamWidth:F0}x{beamGroup.BeamHeight:F0}",
				SpanInfo = spanInfo,
				TopMainInfo = iPlHjlA8sn9(beamGroup.RebarSets, BeamRebarType.TopMain),
				BottomMainInfo = iPlHjlA8sn9(beamGroup.RebarSets, BeamRebarType.BottomMain),
				TopAddInfo = iPlHjlA8sn9(beamGroup.RebarSets, BeamRebarType.BottomAdd),
				BottomAddInfo = iPlHjlA8sn9(beamGroup.RebarSets, BeamRebarType.TopAdd),
				StirrupInfo = wVeHjMiQew1(beamGroup.RebarSets, beamGroup.StructuralStirrupList),
				SideBarInfo = iPlHjlA8sn9(beamGroup.RebarSets, BeamRebarType.SideBar)
			};
			beamGroupTreeItem2.SpanItems.Clear();
			for (int i = 0; i < beamGroup.Spans.Count; i++)
			{
				BeamSpanModel beamSpanModel = beamGroup.Spans[i];
				string text = "";
				if (beamSpanModel.BeamElement != null)
				{
					Parameter parameter = beamSpanModel.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null)
					{
						text = parameter.AsString() ?? "";
					}
				}
				BeamSpanTreeItem item = new BeamSpanTreeItem
				{
					SpanIndex = i,
					GroupIndex = beamGroup.Index,
					DisplayName = $"Span {i + 1}" + ((!string.IsNullOrEmpty(text)) ? (" (" + text + ")") : ""),
					Section = $"{beamSpanModel.Width:F0}x{beamSpanModel.Height:F0}",
					Length = $"L:{beamSpanModel.Length:F0}",
					TopMainInfo = OYiHjUnNEwR(beamGroup.RebarSets, BeamRebarType.TopMain, i),
					BottomMainInfo = OYiHjUnNEwR(beamGroup.RebarSets, BeamRebarType.BottomMain, i),
					TopAddInfo = q0LHjLUXmHo(beamGroup.RebarSets, BeamRebarType.BottomAdd, i),
					BottomAddInfo = q0LHjLUXmHo(beamGroup.RebarSets, BeamRebarType.TopAdd, i),
					StirrupInfo = W5cHjCbGtAL(beamGroup.RebarSets, i),
					StructuralStirrupInfo = XoPHjiQY1kE(beamGroup.StructuralStirrupList, i),
					SideBarInfo = OYiHjUnNEwR(beamGroup.RebarSets, BeamRebarType.SideBar, i)
				};
				beamGroupTreeItem2.SpanItems.Add(item);
			}
			BeamListItems.Add(beamGroupTreeItem2);
			string text2 = OHmHNe4i5tW(beamGroup);
			bool flag = true;
			if (!(text2 == "1S2C") || Filter1Span2Col)
			{
				if (!(text2 == "1S2B") || Filter1Span2Beam)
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
				if (beamGroupTreeItem2.DisplayName != null && beamGroupTreeItem2.DisplayName.IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					flag2 = true;
				}
				if (!flag2)
				{
					foreach (BeamSpanModel span in beamGroup.Spans)
					{
						if (span.BeamElement == null)
						{
							continue;
						}
						Parameter parameter2 = span.BeamElement.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj;
						if (parameter2 == null)
						{
							obj = null;
						}
						else
						{
							obj = parameter2.AsString();
							if (obj != null)
							{
								goto IL_044d;
							}
						}
						obj = "";
						goto IL_044d;
						IL_044d:
						if (((string)obj).IndexOf(SearchText, StringComparison.OrdinalIgnoreCase) >= 0)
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
			string bOVZeOsC7d5 = (IsGroupByLevel ? GetLevelName(beamGroup.HostElement) : "Tất cả dầm");
			beamGroupTreeItem2.LevelName = bOVZeOsC7d5;
			BeamLevelTreeItem beamLevelTreeItem2 = BeamLevelItems.FirstOrDefault((BeamLevelTreeItem x) => x.LevelName == bOVZeOsC7d5);
			if (beamLevelTreeItem2 == null)
			{
				beamLevelTreeItem2 = new BeamLevelTreeItem
				{
					LevelName = bOVZeOsC7d5
				};
				BeamLevelItems.Add(beamLevelTreeItem2);
			}
			beamLevelTreeItem2.BeamGroups.Add(beamGroupTreeItem2);
		}
		if (IsGroupByLevel)
		{
			_ = BeamLevelItems.Count;
		}
		List<BeamLevelTreeItem> list = BeamLevelItems.OrderBy((BeamLevelTreeItem x) => x.LevelName).ToList();
		BeamLevelItems.Clear();
		foreach (BeamLevelTreeItem item2 in list)
		{
			BeamLevelItems.Add(item2);
		}
	}

	private string OYiHjUnNEwR(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1, int int_14)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == beamRebarType_1 && int_14 >= r.StartSupportIndex && int_14 < r.EndSupportIndex).ToList();
			if (list.Count != 0)
			{
				List<string> values = (from x in list.Select((RebarSetModel r) => new { r.Quantity, r.Diameter }).Distinct()
					select $"{x.Quantity}{x.Diameter}").ToList();
				return string.Join("+", values);
			}
			return "";
		}
		return "";
	}

	private string q0LHjLUXmHo(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1, int int_14)
	{
		if (ienumerable_0 != null)
		{
			List<RebarSetModel> list = ienumerable_0.Where((RebarSetModel r) => r.Type == beamRebarType_1 && r.StartSupportIndex == int_14).ToList();
			if (list.Count != 0)
			{
				List<string> values = (from x in list.Select((RebarSetModel r) => new { r.Quantity, r.Diameter }).Distinct()
					select $"{x.Quantity}{x.Diameter}").ToList();
				return string.Join("+", values);
			}
			return "";
		}
		return "";
	}

	private string W5cHjCbGtAL(IEnumerable<RebarSetModel> ienumerable_0, int int_14)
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

	private string XoPHjiQY1kE(IEnumerable<BeamStructuralStirrupModel> ienumerable_0, int int_14)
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

	private void WnyHje9FW3k()
	{
		if (rjUHcFxqMRN != null && BeamListItems.Count != 0)
		{
			int FlxZedPtBoL = ((eyfH3m19btJ != null) ? eyfH3m19btJ.Index : 0);
			BeamGroupTreeItem beamGroupTreeItem2 = BeamListItems.FirstOrDefault((BeamGroupTreeItem x) => x.GroupIndex == FlxZedPtBoL);
			if (beamGroupTreeItem2 != null)
			{
				beamGroupTreeItem2.TopMainInfo = iPlHjlA8sn9(rjUHcFxqMRN.RebarSets, BeamRebarType.TopMain);
				beamGroupTreeItem2.BottomMainInfo = iPlHjlA8sn9(rjUHcFxqMRN.RebarSets, BeamRebarType.BottomMain);
				beamGroupTreeItem2.TopAddInfo = iPlHjlA8sn9(rjUHcFxqMRN.RebarSets, BeamRebarType.BottomAdd);
				beamGroupTreeItem2.BottomAddInfo = iPlHjlA8sn9(rjUHcFxqMRN.RebarSets, BeamRebarType.TopAdd);
				beamGroupTreeItem2.StirrupInfo = wVeHjMiQew1(rjUHcFxqMRN.RebarSets, rjUHcFxqMRN.StructuralStirrupList);
				beamGroupTreeItem2.SpanInfo = $"{rjUHcFxqMRN.Spans.Count} Span";
			}
		}
	}

	private string iPlHjlA8sn9(IEnumerable<RebarSetModel> ienumerable_0, BeamRebarType beamRebarType_1)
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

	private string wVeHjMiQew1(IEnumerable<RebarSetModel> ienumerable_0, IEnumerable<BeamStructuralStirrupModel> ienumerable_1)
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

	public void zIDHj9EFNiT()
	{
		try
		{
			if (eyfH3m19btJ == null)
			{
				return;
			}
			string text = HrDHjmTiX1p(eyfH3m19btJ);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			BeamConfigStorage.BeamConfigData beamConfigData = new BeamConfigStorage.BeamConfigData
			{
				LastSaved = DateTime.Now,
				BeamMark = (eyfH3m19btJ.Name ?? ""),
				SpanCount = (eyfH3m19btJ.Spans?.Count ?? 0),
				BeamWidth = eyfH3m19btJ.BeamWidth,
				BeamHeight = eyfH3m19btJ.BeamHeight,
				Cover = (rjUHcFxqMRN?.Cover ?? 25.0)
			};
			if (eyfH3m19btJ.RebarSets != null)
			{
				beamConfigData.RebarSets = eyfH3m19btJ.RebarSets.Select((RebarSetModel rebarSetModel_0) => zGuHjjD2PVb(rebarSetModel_0)).ToList();
			}
			if (eyfH3m19btJ.StructuralStirrupList != null)
			{
				beamConfigData.StructuralStirrups = eyfH3m19btJ.StructuralStirrupList.Select((BeamStructuralStirrupModel beamStructuralStirrupModel_2) => tTBHjN3MsKL(beamStructuralStirrupModel_2)).ToList();
			}
			if (eyfH3m19btJ.Spans != null)
			{
				for (int num = 0; num < eyfH3m19btJ.Spans.Count; num++)
				{
					BeamSpanModel beamSpanModel = eyfH3m19btJ.Spans[num];
					beamConfigData.Spans.Add(new BeamConfigStorage.SpanConfigData
					{
						Index = num,
						Length = beamSpanModel.Length,
						Width = beamSpanModel.Width,
						Height = beamSpanModel.Height,
						LeftSupportWidth = beamSpanModel.LeftSupportWidth,
						RightSupportWidth = beamSpanModel.RightSupportWidth,
						LeftSupportHeight = beamSpanModel.LeftSupportHeight,
						RightSupportHeight = beamSpanModel.RightSupportHeight,
						X1 = ((beamSpanModel.StartPoint != null) ? (beamSpanModel.StartPoint.X * 0.3048) : 0.0),
						Y1 = ((beamSpanModel.StartPoint == null) ? 0.0 : (beamSpanModel.StartPoint.Y * 0.3048)),
						X2 = ((beamSpanModel.EndPoint == null) ? 0.0 : (beamSpanModel.EndPoint.X * 0.3048)),
						Y2 = ((beamSpanModel.EndPoint != null) ? (beamSpanModel.EndPoint.Y * 0.3048) : 0.0)
					});
				}
			}
			BeamConfigStorage.MtTsUssYJ8M(text, beamConfigData);
		}
		catch (Exception)
		{
		}
	}

	public bool thQHjxASUZ5(BeamGroupModel beamGroupModel_1)
	{
		try
		{
			if (beamGroupModel_1 != null && beamGroupModel_1.Spans != null && beamGroupModel_1.Spans.Count != 0)
			{
				List<RebarSetModel> list = new List<RebarSetModel>();
				List<BeamStructuralStirrupModel> list2 = new List<BeamStructuralStirrupModel>();
				HashSet<string> hashSet = new HashSet<string>();
				bool flag = false;
				BeamConfigStorage.BeamConfigData pfvZlVTcy1c = null;
				for (int i = 0; i < beamGroupModel_1.Spans.Count; i++)
				{
					string text = beamGroupModel_1.Spans[i].BeamElement?.UniqueId;
					if (string.IsNullOrEmpty(text) || hashSet.Contains(text))
					{
						continue;
					}
					BeamConfigStorage.BeamConfigData ofoZlsnCI8w = BeamConfigStorage.mAhsUH2nhSo(text, beamGroupModel_1.Name, beamGroupModel_1.Spans?.Select((BeamSpanModel s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
					if (ofoZlsnCI8w == null)
					{
						continue;
					}
					flag = true;
					hashSet.Add(text);
					if (pfvZlVTcy1c == null)
					{
						pfvZlVTcy1c = ofoZlsnCI8w;
					}
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					bool flag2 = false;
					double num = 0.0;
					double num2 = 0.0;
					if (ofoZlsnCI8w.Spans != null && ofoZlsnCI8w.Spans.Count > 0 && beamGroupModel_1.Spans != null && beamGroupModel_1.Spans.Count > 0)
					{
						BeamConfigStorage.SpanConfigData spanConfigData = ofoZlsnCI8w.Spans.FirstOrDefault((BeamConfigStorage.SpanConfigData s) => s.Index == 0) ?? ofoZlsnCI8w.Spans[0];
						BeamConfigStorage.SpanConfigData spanConfigData2 = ofoZlsnCI8w.Spans.FirstOrDefault((BeamConfigStorage.SpanConfigData s) => s.Index == ofoZlsnCI8w.Spans.Count - 1) ?? ofoZlsnCI8w.Spans[ofoZlsnCI8w.Spans.Count - 1];
						double num3 = (spanConfigData.X1 + spanConfigData.X2) / 2.0;
						double num4 = (spanConfigData.Y1 + spanConfigData.Y2) / 2.0;
						double num5 = (spanConfigData2.X1 + spanConfigData2.X2) / 2.0;
						double num6 = (spanConfigData2.Y1 + spanConfigData2.Y2) / 2.0;
						double num7 = num5 - num3;
						double num8 = num6 - num4;
						BeamSpanModel beamSpanModel = beamGroupModel_1.Spans[0];
						BeamSpanModel beamSpanModel2 = beamGroupModel_1.Spans[beamGroupModel_1.Spans.Count - 1];
						double num9 = (beamSpanModel.StartPoint.X + beamSpanModel.EndPoint.X) / 2.0 * 0.3048;
						double num10 = (beamSpanModel.StartPoint.Y + beamSpanModel.EndPoint.Y) / 2.0 * 0.3048;
						double num11 = (beamSpanModel2.StartPoint.X + beamSpanModel2.EndPoint.X) / 2.0 * 0.3048;
						double num12 = (beamSpanModel2.StartPoint.Y + beamSpanModel2.EndPoint.Y) / 2.0 * 0.3048;
						double num13 = num11 - num9;
						double num14 = num12 - num10;
						if (!(num7 * num13 + num8 * num14 >= 0.0))
						{
							flag2 = true;
						}
						double num15 = beamSpanModel.StartPoint.X * 0.3048;
						double num16 = beamSpanModel.StartPoint.Y * 0.3048;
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
					if (ofoZlsnCI8w.ManualSpanMap == null || ofoZlsnCI8w.ManualSpanMap.Count <= 0)
					{
						if (ofoZlsnCI8w.Spans != null)
						{
							foreach (BeamConfigStorage.SpanConfigData span in ofoZlsnCI8w.Spans)
							{
								if (span.X1 == 0.0 && span.Y1 == 0.0 && span.X2 == 0.0 && span.Y2 == 0.0)
								{
									continue;
								}
								for (int num17 = 0; num17 < beamGroupModel_1.Spans.Count; num17++)
								{
									BeamSpanModel beamSpanModel3 = beamGroupModel_1.Spans[num17];
									double num18 = beamSpanModel3.StartPoint.X * 0.3048;
									double num19 = beamSpanModel3.StartPoint.Y * 0.3048;
									double num20 = beamSpanModel3.EndPoint.X * 0.3048;
									double num21 = beamSpanModel3.EndPoint.Y * 0.3048;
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
						foreach (KeyValuePair<int, int> item in ofoZlsnCI8w.ManualSpanMap)
						{
							dictionary[item.Key] = item.Value;
						}
					}
					if (ofoZlsnCI8w.Spans != null)
					{
						foreach (BeamConfigStorage.SpanConfigData span2 in ofoZlsnCI8w.Spans)
						{
							if (!dictionary.ContainsKey(span2.Index))
							{
								int num30 = (flag2 ? (beamGroupModel_1.Spans.Count - 1 - span2.Index) : (i + span2.Index));
								if (num30 >= 0 && num30 < beamGroupModel_1.Spans.Count)
								{
									dictionary[span2.Index] = num30;
								}
							}
						}
					}
					if (ofoZlsnCI8w.RebarSets != null)
					{
						foreach (RebarSetModel rebarSet in ofoZlsnCI8w.RebarSets)
						{
							RebarSetModel rebarSetModel = zGuHjjD2PVb(rebarSet);
							int num31 = -1;
							int num32 = -1;
							if (rebarSet.Type != BeamRebarType.BottomAdd)
							{
								if (!flag2)
								{
									if (rebarSet.StartSupportIndex == 0)
									{
										if (dictionary.TryGetValue(0, out var value))
										{
											num31 = value;
										}
									}
									else
									{
										int key = rebarSet.StartSupportIndex - 1;
										if (dictionary.TryGetValue(key, out var value2))
										{
											num31 = value2 + 1;
										}
									}
									int value4;
									if (rebarSet.EndSupportIndex != 0)
									{
										int key2 = rebarSet.EndSupportIndex - 1;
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
									if (rebarSet.StartSupportIndex != 0)
									{
										int key3 = rebarSet.StartSupportIndex - 1;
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
									if (rebarSet.EndSupportIndex != 0)
									{
										int key4 = rebarSet.EndSupportIndex - 1;
										if (dictionary.TryGetValue(key4, out var value7))
										{
											num32 = value7;
										}
									}
									else if (dictionary.TryGetValue(0, out value8))
									{
										num32 = value8 + 1;
									}
									rebarSetModel.AnchorLeft = rebarSet.AnchorRight;
									rebarSetModel.AnchorRight = rebarSet.AnchorLeft;
									rebarSetModel.AnchorXLeft = rebarSet.AnchorXRight;
									rebarSetModel.AnchorXRight = rebarSet.AnchorXLeft;
									rebarSetModel.SelectedHookStart = rebarSet.SelectedHookEnd;
									rebarSetModel.SelectedHookEnd = rebarSet.SelectedHookStart;
								}
							}
							else
							{
								if (dictionary.TryGetValue(rebarSet.StartSupportIndex, out var value9))
								{
									num31 = value9;
								}
								int num33 = rebarSet.EndSupportIndex - 1;
								if (num33 < rebarSet.StartSupportIndex)
								{
									num33 = rebarSet.StartSupportIndex;
								}
								if (dictionary.TryGetValue(num33, out var value10))
								{
									num32 = value10 + 1;
								}
								if (flag2)
								{
									rebarSetModel.AnchorLeft = rebarSet.AnchorRight;
									rebarSetModel.AnchorRight = rebarSet.AnchorLeft;
									rebarSetModel.AnchorXLeft = rebarSet.AnchorXRight;
									rebarSetModel.AnchorXRight = rebarSet.AnchorXLeft;
									rebarSetModel.SelectedHookStart = rebarSet.SelectedHookEnd;
									rebarSetModel.SelectedHookEnd = rebarSet.SelectedHookStart;
								}
							}
							if (num31 > num32)
							{
								int num34 = num31;
								num31 = num32;
								num32 = num34;
							}
							if (num31 < 0 || num32 > beamGroupModel_1.Spans.Count || num31 > num32)
							{
								rebarSetModel.StartSupportIndex = i + rebarSet.StartSupportIndex;
								rebarSetModel.EndSupportIndex = i + rebarSet.EndSupportIndex;
								if (rebarSetModel.StartSupportIndex >= 0 && rebarSetModel.EndSupportIndex <= beamGroupModel_1.Spans.Count)
								{
									list.Add(rebarSetModel);
								}
							}
							else
							{
								rebarSetModel.StartSupportIndex = num31;
								rebarSetModel.EndSupportIndex = num32;
								list.Add(rebarSetModel);
							}
						}
					}
					if (ofoZlsnCI8w.StructuralStirrups == null)
					{
						continue;
					}
					foreach (BeamStructuralStirrupModel structuralStirrup in ofoZlsnCI8w.StructuralStirrups)
					{
						BeamStructuralStirrupModel beamStructuralStirrupModel = tTBHjN3MsKL(structuralStirrup);
						if (dictionary.TryGetValue(structuralStirrup.SpanIndex, out var value11))
						{
							beamStructuralStirrupModel.SpanIndex = value11;
							list2.Add(beamStructuralStirrupModel);
							continue;
						}
						beamStructuralStirrupModel.SpanIndex = i + structuralStirrup.SpanIndex;
						if (beamStructuralStirrupModel.SpanIndex >= 0 && beamStructuralStirrupModel.SpanIndex < beamGroupModel_1.Spans.Count)
						{
							list2.Add(beamStructuralStirrupModel);
						}
					}
				}
				if (flag)
				{
					beamGroupModel_1.RebarSets.Clear();
					foreach (RebarSetModel item2 in list)
					{
						beamGroupModel_1.RebarSets.Add(item2);
					}
					beamGroupModel_1.StructuralStirrupList.Clear();
					foreach (BeamStructuralStirrupModel item3 in list2)
					{
						beamGroupModel_1.StructuralStirrupList.Add(item3);
					}
					if (beamGroupModel_1 == eyfH3m19btJ && pfvZlVTcy1c != null)
					{
						int num35 = ((pfvZlVTcy1c.SideBarLayers >= 0) ? pfvZlVTcy1c.SideBarLayers : 0);
						List<RebarSetModel> list3 = list.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList();
						if (list3.Count > 0)
						{
							int num36 = list3.Select((RebarSetModel x) => x.LayerIndex).DefaultIfEmpty(1).Max();
							if (num35 <= 0 || num36 > num35)
							{
								num35 = num36;
							}
						}
						SideBarMinHeight = ((pfvZlVTcy1c.SideBarMinHeight <= 0.0) ? 450.0 : pfvZlVTcy1c.SideBarMinHeight);
						SideBarDiameter = ((pfvZlVTcy1c.SideBarDiameter <= 0) ? 12 : pfvZlVTcy1c.SideBarDiameter);
						SideBarLayers = num35;
						SideBarAnchor = ((pfvZlVTcy1c.SideBarAnchor <= 0.0) ? 200.0 : pfvZlVTcy1c.SideBarAnchor);
						SideBarContinuous = pfvZlVTcy1c.SideBarContinuous;
						SideBarTieDiameter = ((!string.IsNullOrEmpty(pfvZlVTcy1c.SideBarTieDiameter)) ? pfvZlVTcy1c.SideBarTieDiameter : "D8");
						SideBarTieSpacing = ((pfvZlVTcy1c.SideBarTieSpacing <= 0.0) ? 300.0 : pfvZlVTcy1c.SideBarTieSpacing);
						if (!string.IsNullOrEmpty(pfvZlVTcy1c.SideBarTieSelectedHook))
						{
							RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == pfvZlVTcy1c.SideBarTieSelectedHook);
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

	private string HrDHjmTiX1p(BeamGroupModel beamGroupModel_1)
	{
		if (beamGroupModel_1 == null)
		{
			return null;
		}
		if (beamGroupModel_1.HostElement == null || !beamGroupModel_1.HostElement.IsValidObject)
		{
			Element element = beamGroupModel_1.Spans?.FirstOrDefault((BeamSpanModel s) => s.BeamElement != null && s.BeamElement.IsValidObject)?.BeamElement;
			if (element != null)
			{
				return element.UniqueId;
			}
			return beamGroupModel_1.Name;
		}
		return beamGroupModel_1.HostElement.UniqueId;
	}

	private RebarSetModel zGuHjjD2PVb(RebarSetModel rebarSetModel_0)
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
			SpacingSupport = rebarSetModel_0.SpacingSupport,
			SpacingCenter = rebarSetModel_0.SpacingCenter,
			StirrupDist = rebarSetModel_0.StirrupDist,
			SectionIndex = rebarSetModel_0.SectionIndex,
			SelectedShape = rebarSetModel_0.SelectedShape,
			SelectedHookStart = rebarSetModel_0.SelectedHookStart,
			SelectedHookEnd = rebarSetModel_0.SelectedHookEnd,
			ExpansionMode = rebarSetModel_0.ExpansionMode,
			ShapeType = rebarSetModel_0.ShapeType,
			StirrupWidthOffset = rebarSetModel_0.StirrupWidthOffset
		};
	}

	private BeamStructuralStirrupModel tTBHjN3MsKL(BeamStructuralStirrupModel beamStructuralStirrupModel_2)
	{
		BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel
		{
			SpanIndex = beamStructuralStirrupModel_2.SpanIndex,
			SpanName = beamStructuralStirrupModel_2.SpanName,
			Diameter = beamStructuralStirrupModel_2.Diameter,
			SpacingSupport = beamStructuralStirrupModel_2.SpacingSupport,
			SpacingCenter = beamStructuralStirrupModel_2.SpacingCenter,
			DistributionType = beamStructuralStirrupModel_2.DistributionType,
			SelectedShape = beamStructuralStirrupModel_2.SelectedShape,
			SelectedHook = beamStructuralStirrupModel_2.SelectedHook,
			SelectedHookName = beamStructuralStirrupModel_2.SelectedHookName,
			UseClosedStirrup = beamStructuralStirrupModel_2.UseClosedStirrup,
			VerticalIndicesString = beamStructuralStirrupModel_2.VerticalIndicesString,
			HorizontalIndicesString = beamStructuralStirrupModel_2.HorizontalIndicesString,
			HDiameter = beamStructuralStirrupModel_2.HDiameter,
			HSpacing = beamStructuralStirrupModel_2.HSpacing,
			HSelectedHook = beamStructuralStirrupModel_2.HSelectedHook,
			HSelectedHookName = beamStructuralStirrupModel_2.HSelectedHookName
		};
		if (beamStructuralStirrupModel_2.DefinedPairs != null)
		{
			foreach (Tuple<int, int> definedPair in beamStructuralStirrupModel_2.DefinedPairs)
			{
				beamStructuralStirrupModel.TogglePair(definedPair.Item1, definedPair.Item2);
			}
		}
		return beamStructuralStirrupModel;
	}

	private void EnsureStructuralStirrupHooksForGroup(BeamGroupModel group)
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
			if (beamStructuralStirrupModel != null)
			{
				obj = beamStructuralStirrupModel.SelectedHook;
				if (obj != null)
				{
					goto IL_0081;
				}
			}
			else
			{
				obj = null;
			}
			obj = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		goto IL_0081;
		IL_0081:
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
					goto IL_00f6;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
		}
		goto IL_00f6;
		IL_011c:
		object obj3;
		string diameter = (string)obj3;
		BeamStructuralStirrupModel? beamStructuralStirrupModel3 = group.StructuralStirrupList.FirstOrDefault((BeamStructuralStirrupModel s) => !string.IsNullOrEmpty(s.HDiameter));
		object obj4;
		if (beamStructuralStirrupModel3 != null)
		{
			obj4 = beamStructuralStirrupModel3.HDiameter;
			if (obj4 != null)
			{
				goto IL_0148;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "D8";
		goto IL_0148;
		IL_00f6:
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
				goto IL_011c;
			}
		}
		obj3 = "D8";
		goto IL_011c;
		IL_0148:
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

	private void q7THjcJWFwi(BeamGroupModel beamGroupModel_1, BeamGroupModel beamGroupModel_2 = null)
	{
		if (beamGroupModel_1 == null)
		{
			return;
		}
		if (beamGroupModel_1.HostElement != null)
		{
			BeamConfigStorage.InMemoryConfigs.Remove(beamGroupModel_1.HostElement.UniqueId);
		}
		if (beamGroupModel_1.Spans != null)
		{
			foreach (BeamSpanModel span in beamGroupModel_1.Spans)
			{
				if (span.BeamElement != null)
				{
					BeamConfigStorage.InMemoryConfigs.Remove(span.BeamElement.UniqueId);
				}
			}
		}
		BeamPointValueCache.Clear();
		if (beamGroupModel_2 != null)
		{
			SaveGroupConfig(beamGroupModel_2, isCurrentActive: true);
		}
		rjUHcFxqMRN.Spans = beamGroupModel_1.Spans;
		rjUHcFxqMRN.BeamWidth = beamGroupModel_1.BeamWidth;
		rjUHcFxqMRN.BeamHeight = beamGroupModel_1.BeamHeight;
		rjUHcFxqMRN.Cover = beamGroupModel_1.Cover;
		rjUHcFxqMRN.SupportLabels = beamGroupModel_1.SupportLabels;
		rjUHcFxqMRN.RebarSets = beamGroupModel_1.RebarSets;
		rjUHcFxqMRN.StructuralStirrupList = beamGroupModel_1.StructuralStirrupList;
		rjUHcFxqMRN.SecondaryBeams = beamGroupModel_1.SecondaryBeams;
		rjUHcFxqMRN.HostElement = beamGroupModel_1.HostElement;
		rjUHcFxqMRN.HostMark = beamGroupModel_1.Name;
		bool flag = false;
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath) && HnkHNvr5JF6(beamGroupModel_1))
		{
			TryLoadFromConfigFolder(beamGroupModel_1);
			flag = true;
		}
		if (!flag && beamGroupModel_1.HostElement != null)
		{
			if (!thQHjxASUZ5(beamGroupModel_1))
			{
				BeamConfigStorage.BeamConfigData pZQZlUrWbZL = BeamConfigStorage.mAhsUH2nhSo(beamGroupModel_1.HostElement.UniqueId, beamGroupModel_1.Name, beamGroupModel_1.Spans?.Select((BeamSpanModel s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
				if (pZQZlUrWbZL != null)
				{
					SideBarMinHeight = ((pZQZlUrWbZL.SideBarMinHeight <= 0.0) ? 450.0 : pZQZlUrWbZL.SideBarMinHeight);
					SideBarDiameter = ((pZQZlUrWbZL.SideBarDiameter <= 0) ? 12 : pZQZlUrWbZL.SideBarDiameter);
					SideBarLayers = ((pZQZlUrWbZL.SideBarLayers >= 0) ? pZQZlUrWbZL.SideBarLayers : 0);
					SideBarAnchor = ((pZQZlUrWbZL.SideBarAnchor <= 0.0) ? 200.0 : pZQZlUrWbZL.SideBarAnchor);
					SideBarContinuous = pZQZlUrWbZL.SideBarContinuous;
					SideBarTieDiameter = (string.IsNullOrEmpty(pZQZlUrWbZL.SideBarTieDiameter) ? "D8" : pZQZlUrWbZL.SideBarTieDiameter);
					SideBarTieSpacing = ((pZQZlUrWbZL.SideBarTieSpacing <= 0.0) ? 300.0 : pZQZlUrWbZL.SideBarTieSpacing);
					if (string.IsNullOrEmpty(pZQZlUrWbZL.SideBarTieSelectedHook))
					{
						SideBarTieSelectedHook = StirrupHookTypes.FirstOrDefault();
					}
					else
					{
						RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == pZQZlUrWbZL.SideBarTieSelectedHook);
						if (rebarHookType != null)
						{
							SideBarTieSelectedHook = rebarHookType;
						}
					}
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		List<RebarSetModel> list = beamGroupModel_1.RebarSets?.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).ToList();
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
		RecalculateAnchorsForGroup(beamGroupModel_1);
		EnsureStructuralStirrupHooksForGroup(beamGroupModel_1);
		SelectedStructuralStirrup = beamGroupModel_1.StructuralStirrupList?.FirstOrDefault();
		QnyHjpatLlj();
		WnyHje9FW3k();
		SupportLabels.Clear();
		foreach (string supportLabel in beamGroupModel_1.SupportLabels)
		{
			SupportLabels.Add(supportLabel);
		}
		PopulateSupportDisplayList();
		SpanNumbers.Clear();
		SpanLabels.Clear();
		SectionViews.Clear();
		for (int num2 = 0; num2 < beamGroupModel_1.Spans.Count; num2++)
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
		UpdateCanvas();
		FitViewRequested?.Invoke();
		PopulateBeamListItems();
		try
		{
			if (ONsHcAYe7FH != null && beamGroupModel_1.BeamElementIds != null && beamGroupModel_1.BeamElementIds.Count > 0)
			{
				ONsHcAYe7FH.Selection.SetElementIds(beamGroupModel_1.BeamElementIds);
				ONsHcAYe7FH.RefreshActiveView();
			}
		}
		catch
		{
		}
		OnPropertyChanged("SupportLabels");
		OnPropertyChanged("SpanNumbers");
	}

	private void esyHjTnDB3i()
	{
		if (eyfH3m19btJ != null)
		{
			SaveGroupConfig(eyfH3m19btJ);
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_SavedConfigForBeam, eyfH3m19btJ.Name), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void qQsHj36lDYx()
	{
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count <= 1)
		{
			return;
		}
		if (eyfH3m19btJ == null)
		{
			SelectedGroup = rjUHcFxqMRN.BeamGroups.Last();
			return;
		}
		int num = rjUHcFxqMRN.BeamGroups.IndexOf(eyfH3m19btJ) - 1;
		if (num < 0)
		{
			num = rjUHcFxqMRN.BeamGroups.Count - 1;
		}
		BeamGroupModel iNIZlCleGvj = rjUHcFxqMRN.BeamGroups[num];
		SelectedGroup = iNIZlCleGvj;
		BeamGroupTreeItem beamGroupTreeItem2 = BeamListItems.FirstOrDefault((BeamGroupTreeItem x) => x.GroupIndex == iNIZlCleGvj.Index && x.ItemType == BeamListItemType.Group);
		if (beamGroupTreeItem2 != null)
		{
			SelectedBeamListItem = beamGroupTreeItem2;
		}
	}

	private void WAxHjZMHfWY()
	{
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count <= 1)
		{
			return;
		}
		if (eyfH3m19btJ != null)
		{
			int num = rjUHcFxqMRN.BeamGroups.IndexOf(eyfH3m19btJ) + 1;
			if (num >= rjUHcFxqMRN.BeamGroups.Count)
			{
				num = 0;
			}
			BeamGroupModel kfGZleQnSNn = rjUHcFxqMRN.BeamGroups[num];
			SelectedGroup = kfGZleQnSNn;
			BeamGroupTreeItem beamGroupTreeItem2 = BeamListItems.FirstOrDefault((BeamGroupTreeItem x) => x.GroupIndex == kfGZleQnSNn.Index && x.ItemType == BeamListItemType.Group);
			if (beamGroupTreeItem2 != null)
			{
				SelectedBeamListItem = beamGroupTreeItem2;
			}
		}
		else
		{
			SelectedGroup = rjUHcFxqMRN.BeamGroups.First();
		}
	}

	private void bKVHjPmV34H(object sender, PropertyChangedEventArgs e)
	{
		if (qPhH3IMmBTM)
		{
			return;
		}
		if (sender is BeamStructuralStirrupModel beamStructuralStirrupModel && (e.PropertyName == "Diameter" || e.PropertyName == "SelectedHook" || e.PropertyName == "UseClosedStirrup" || e.PropertyName == "HDiameter" || e.PropertyName == "HSelectedHook" || e.PropertyName == "HSpacing"))
		{
			qPhH3IMmBTM = true;
			try
			{
				if (e.PropertyName == "UseClosedStirrup")
				{
					beamStructuralStirrupModel.SelectedHook = (beamStructuralStirrupModel.UseClosedStirrup ? (SelectedClosedStirrupHook ?? beamStructuralStirrupModel.SelectedHook) : (SelectedOpenStirrupHook ?? beamStructuralStirrupModel.SelectedHook));
				}
				foreach (BeamStructuralStirrupModel structuralStirrup in rjUHcFxqMRN.StructuralStirrupList)
				{
					if (structuralStirrup == beamStructuralStirrupModel)
					{
						continue;
					}
					if (e.PropertyName == "Diameter")
					{
						structuralStirrup.Diameter = beamStructuralStirrupModel.Diameter;
					}
					else if (e.PropertyName == "SelectedHook")
					{
						structuralStirrup.SelectedHook = beamStructuralStirrupModel.SelectedHook;
					}
					else if (!(e.PropertyName == "UseClosedStirrup"))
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
						structuralStirrup.SelectedHook = (beamStructuralStirrupModel.UseClosedStirrup ? (SelectedClosedStirrupHook ?? beamStructuralStirrupModel.SelectedHook) : (SelectedOpenStirrupHook ?? beamStructuralStirrupModel.SelectedHook));
					}
				}
			}
			finally
			{
				qPhH3IMmBTM = false;
			}
		}
		if (e.PropertyName == "VerticalIndicesString" || e.PropertyName == "HorizontalIndicesString" || e.PropertyName == "UseClosedStirrup" || e.PropertyName == "Diameter" || e.PropertyName == "HDiameter")
		{
			bLvHmOa1mQG();
			OnPropertyChanged("CurrentSectionLines");
		}
	}

	private void tQ4HjRnJRtK()
	{
		StructuralStirrupPairDisplayList.Clear();
		foreach (BeamStructuralStirrupModel structuralStirrup in rjUHcFxqMRN.StructuralStirrupList)
		{
			if (structuralStirrup.VerticalIndicesList != null && structuralStirrup.VerticalIndicesList.Count > 0)
			{
				foreach (int verticalIndices in structuralStirrup.VerticalIndicesList)
				{
					StructuralStirrupPairDisplayList.Add(new AeWSt9ZikmG6GL79daZv
					{
						ParentModel = structuralStirrup,
						Pair = null,
						DisplayText = $"Auto-Index: {verticalIndices + 1}  (Span {structuralStirrup.SpanIndex + 1})"
					});
				}
			}
			if (structuralStirrup.VerticalClosedRanges != null && structuralStirrup.VerticalClosedRanges.Count > 0)
			{
				foreach (Tuple<int, int> verticalClosedRange in structuralStirrup.VerticalClosedRanges)
				{
					StructuralStirrupPairDisplayList.Add(new AeWSt9ZikmG6GL79daZv
					{
						ParentModel = structuralStirrup,
						Pair = null,
						DisplayText = $"Auto-Range: {verticalClosedRange.Item1 + 1}-{verticalClosedRange.Item2 + 1}  (Span {structuralStirrup.SpanIndex + 1})"
					});
				}
			}
			if (structuralStirrup.DefinedPairs == null)
			{
				continue;
			}
			foreach (Tuple<int, int> definedPair in structuralStirrup.DefinedPairs)
			{
				StructuralStirrupPairDisplayList.Add(new AeWSt9ZikmG6GL79daZv
				{
					ParentModel = structuralStirrup,
					Pair = definedPair,
					DisplayText = $"Thép {definedPair.Item1} ↔ Thép {definedPair.Item2}  (Span {structuralStirrup.SpanIndex + 1})"
				});
			}
		}
		OnPropertyChanged("StructuralStirrupPairDisplayList");
	}

	private void RdUHjJYEdbR()
	{
		if (QyhH3SHtTSI != null)
		{
			BeamStructuralStirrupModel parentModel = QyhH3SHtTSI.ParentModel;
			Tuple<int, int> pair = QyhH3SHtTSI.Pair;
			if (parentModel != null && pair != null)
			{
				parentModel.TogglePair(pair.Item1, pair.Item2);
			}
			tQ4HjRnJRtK();
			OnPropertyChanged("StructuralStirrupList");
			bLvHmOa1mQG();
		}
	}

	private List<BeamStructuralStirrupModel> LcKHjDHf34L(object object_4)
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

	private void SSIHjb4dy7r(object object_4)
	{
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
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
		tQ4HjRnJRtK();
		OnPropertyChanged("StructuralStirrupList");
		bLvHmOa1mQG();
	}

	private void S34HjveiWr9(object object_4)
	{
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
		if (list.Count == 0 && SelectedVerticalStirrup != null)
		{
			list.Add(SelectedVerticalStirrup);
		}
		if (list.Count == 0 && SelectedStructuralStirrup != null)
		{
			list.Add(SelectedStructuralStirrup);
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamStructuralStirrupModel item in list)
		{
			item.ClearPairs();
			item.VerticalIndicesString = "";
		}
		tQ4HjRnJRtK();
		OnPropertyChanged("StructuralStirrupList");
		bLvHmOa1mQG();
	}

	private void BEmHjBVEXjA(object object_4)
	{
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
		if (list.Count == 0 && SelectedHorizontalStirrup != null)
		{
			list.Add(SelectedHorizontalStirrup);
		}
		if (list.Count == 0 && SelectedStructuralStirrup != null)
		{
			list.Add(SelectedStructuralStirrup);
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (BeamStructuralStirrupModel item in list)
		{
			item.HorizontalIndicesString = "";
		}
		tQ4HjRnJRtK();
		OnPropertyChanged("StructuralStirrupList");
		bLvHmOa1mQG();
	}

	private void MO5HjG2DJ3H(object object_4)
	{
		if (rjUHcFxqMRN == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel == null)
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		foreach (BeamStructuralStirrupModel hNyZl1cW5gu in list)
		{
			RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == hNyZl1cW5gu.SpanIndex) ?? rebarSetModel;
			hNyZl1cW5gu.Diameter = rebarSetModel2.Diameter;
			hNyZl1cW5gu.HDiameter = rebarSetModel2.Diameter;
			hNyZl1cW5gu.DistributionType = rebarSetModel2.StirrupDist;
			hNyZl1cW5gu.SelectedHook = rebarSetModel2.SelectedHook;
			hNyZl1cW5gu.HSelectedHook = rebarSetModel2.SelectedHook;
			hNyZl1cW5gu.SpacingCenter = rebarSetModel2.SpacingCenter;
			hNyZl1cW5gu.SpacingSupport = rebarSetModel2.SpacingSupport;
			hNyZl1cW5gu.HSpacing = rebarSetModel2.SpacingCenter;
		}
		OnPropertyChanged("StructuralStirrupList");
		System.Windows.MessageBox.Show($"Đã đồng bộ đường kính và khoảng cách từ thiết lập đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void pXYHjh0oqlL(object object_4)
	{
		if (rjUHcFxqMRN == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
		if (list.Count == 0 && SelectedVerticalStirrup != null)
		{
			list.Add(SelectedVerticalStirrup);
		}
		if (list.Count == 0 && SelectedStructuralStirrup != null)
		{
			list.Add(SelectedStructuralStirrup);
		}
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel != null)
		{
			foreach (BeamStructuralStirrupModel UwOZlOvOmmn in list)
			{
				RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == UwOZlOvOmmn.SpanIndex) ?? rebarSetModel;
				UwOZlOvOmmn.Diameter = rebarSetModel2.Diameter;
				UwOZlOvOmmn.DistributionType = rebarSetModel2.StirrupDist;
				UwOZlOvOmmn.SelectedHook = rebarSetModel2.SelectedHook;
				UwOZlOvOmmn.SpacingCenter = rebarSetModel2.SpacingCenter;
				UwOZlOvOmmn.SpacingSupport = rebarSetModel2.SpacingSupport;
			}
			OnPropertyChanged("StructuralStirrupList");
			System.Windows.MessageBox.Show($"Đã đồng bộ thông số đai đứng từ thiết lập đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void A59Hjw6jyLx(object object_4)
	{
		if (rjUHcFxqMRN == null)
		{
			return;
		}
		List<BeamStructuralStirrupModel> list = LcKHjDHf34L(object_4);
		if (list.Count == 0 && SelectedHorizontalStirrup != null)
		{
			list.Add(SelectedHorizontalStirrup);
		}
		if (list.Count == 0 && SelectedStructuralStirrup != null)
		{
			list.Add(SelectedStructuralStirrup);
		}
		if (list.Count == 0)
		{
			return;
		}
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		if (rebarSetModel != null)
		{
			foreach (BeamStructuralStirrupModel t7JZlgDE2kT in list)
			{
				RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == t7JZlgDE2kT.SpanIndex) ?? rebarSetModel;
				t7JZlgDE2kT.HDiameter = rebarSetModel2.Diameter;
				t7JZlgDE2kT.HSelectedHook = rebarSetModel2.SelectedHook;
				t7JZlgDE2kT.HSpacing = rebarSetModel2.SpacingCenter;
			}
			OnPropertyChanged("StructuralStirrupList");
			System.Windows.MessageBox.Show($"Đã đồng bộ thông số đai ngang từ thiết lập đai chính cho {list.Count} nhịp.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			System.Windows.MessageBox.Show("Dầm chưa có thép đai chính nào để đồng bộ.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void BrKHjQr1ymv(object object_4)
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
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		foreach (BeamStructuralStirrupModel msSZlKcy6sT in rjUHcFxqMRN.StructuralStirrupList)
		{
			if (msSZlKcy6sT.SpanIndex == selectedStructuralStirrup.SpanIndex)
			{
				continue;
			}
			msSZlKcy6sT.ClearPairs();
			if (selectedStructuralStirrup.DefinedPairs != null)
			{
				foreach (Tuple<int, int> definedPair in selectedStructuralStirrup.DefinedPairs)
				{
					msSZlKcy6sT.TogglePair(definedPair.Item1, definedPair.Item2);
				}
			}
			msSZlKcy6sT.VerticalIndicesString = selectedStructuralStirrup.VerticalIndicesString;
			msSZlKcy6sT.HorizontalIndicesString = selectedStructuralStirrup.HorizontalIndicesString;
			msSZlKcy6sT.UseClosedStirrup = selectedStructuralStirrup.UseClosedStirrup;
			msSZlKcy6sT.Diameter = selectedStructuralStirrup.Diameter;
			msSZlKcy6sT.SelectedHook = selectedStructuralStirrup.SelectedHook;
			msSZlKcy6sT.DistributionType = selectedStructuralStirrup.DistributionType;
			msSZlKcy6sT.HDiameter = selectedStructuralStirrup.HDiameter;
			msSZlKcy6sT.HSelectedHook = selectedStructuralStirrup.HSelectedHook;
			msSZlKcy6sT.HSpacing = selectedStructuralStirrup.HSpacing;
			RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == msSZlKcy6sT.SpanIndex) ?? rebarSetModel;
			if (rebarSetModel2 != null)
			{
				msSZlKcy6sT.SpacingSupport = rebarSetModel2.SpacingSupport;
				msSZlKcy6sT.SpacingCenter = rebarSetModel2.SpacingCenter;
			}
		}
		OnPropertyChanged("StructuralStirrupList");
		tQ4HjRnJRtK();
		System.Windows.MessageBox.Show("Đã sao chép cấu hình đai cấu tạo cho các nhịp khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void FpdHj60mifY(object object_4)
	{
		BeamStructuralStirrupModel beamStructuralStirrupModel = SelectedVerticalStirrup ?? SelectedStructuralStirrup;
		if (beamStructuralStirrupModel == null)
		{
			return;
		}
		bool num = beamStructuralStirrupModel.DefinedPairs != null && beamStructuralStirrupModel.DefinedPairs.Count > 0;
		bool flag = !string.IsNullOrEmpty(beamStructuralStirrupModel.VerticalIndicesString);
		if (!num && !flag)
		{
			return;
		}
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup);
		foreach (BeamStructuralStirrupModel OKSZl4VFgBm in rjUHcFxqMRN.StructuralStirrupList)
		{
			if (OKSZl4VFgBm.SpanIndex == beamStructuralStirrupModel.SpanIndex)
			{
				continue;
			}
			OKSZl4VFgBm.ClearPairs();
			if (beamStructuralStirrupModel.DefinedPairs != null)
			{
				foreach (Tuple<int, int> definedPair in beamStructuralStirrupModel.DefinedPairs)
				{
					OKSZl4VFgBm.TogglePair(definedPair.Item1, definedPair.Item2);
				}
			}
			OKSZl4VFgBm.VerticalIndicesString = beamStructuralStirrupModel.VerticalIndicesString;
			OKSZl4VFgBm.UseClosedStirrup = beamStructuralStirrupModel.UseClosedStirrup;
			OKSZl4VFgBm.Diameter = beamStructuralStirrupModel.Diameter;
			OKSZl4VFgBm.SelectedHook = beamStructuralStirrupModel.SelectedHook;
			OKSZl4VFgBm.DistributionType = beamStructuralStirrupModel.DistributionType;
			RebarSetModel rebarSetModel2 = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == OKSZl4VFgBm.SpanIndex) ?? rebarSetModel;
			if (rebarSetModel2 != null)
			{
				OKSZl4VFgBm.SpacingSupport = rebarSetModel2.SpacingSupport;
				OKSZl4VFgBm.SpacingCenter = rebarSetModel2.SpacingCenter;
			}
		}
		OnPropertyChanged("StructuralStirrupList");
		tQ4HjRnJRtK();
		System.Windows.MessageBox.Show("Đã sao chép cấu hình đai đứng cho các nhịp khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void bvAHjrMTEtd(object object_4)
	{
		BeamStructuralStirrupModel beamStructuralStirrupModel = SelectedHorizontalStirrup ?? SelectedStructuralStirrup;
		if (beamStructuralStirrupModel == null || string.IsNullOrEmpty(beamStructuralStirrupModel.HorizontalIndicesString))
		{
			return;
		}
		foreach (BeamStructuralStirrupModel structuralStirrup in rjUHcFxqMRN.StructuralStirrupList)
		{
			if (structuralStirrup.SpanIndex != beamStructuralStirrupModel.SpanIndex)
			{
				structuralStirrup.HorizontalIndicesString = beamStructuralStirrupModel.HorizontalIndicesString;
				structuralStirrup.HDiameter = beamStructuralStirrupModel.HDiameter;
				structuralStirrup.HSelectedHook = beamStructuralStirrupModel.HSelectedHook;
				structuralStirrup.HSpacing = beamStructuralStirrupModel.HSpacing;
			}
		}
		OnPropertyChanged("StructuralStirrupList");
		tQ4HjRnJRtK();
		System.Windows.MessageBox.Show("Đã sao chép cấu hình đai ngang cho các nhịp khác.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	public BeamSettingViewModel(UIDocument uidocument_1, Document document_1, BeamDetailingModel beamDetailingModel_1)
	{
		ONsHcAYe7FH = uidocument_1;
		f8jHckO8U54 = document_1;
		rjUHcFxqMRN = beamDetailingModel_1;
		LoadRebarData();
		LoadSavedSettings();
		if (rjUHcFxqMRN.Spans != null && rjUHcFxqMRN.Spans.Count > 1)
		{
			double num = rjUHcFxqMRN.Spans.Min((BeamSpanModel s) => s.StartPoint.X);
			double num2 = rjUHcFxqMRN.Spans.Max((BeamSpanModel s) => s.StartPoint.X);
			double num3 = rjUHcFxqMRN.Spans.Min((BeamSpanModel s) => s.StartPoint.Y);
			double num4 = rjUHcFxqMRN.Spans.Max((BeamSpanModel s) => s.StartPoint.Y);
			if (num2 - num <= num4 - num3)
			{
				List<BeamSpanModel> collection = rjUHcFxqMRN.Spans.OrderBy((BeamSpanModel s) => (s.StartPoint.Y + s.EndPoint.Y) / 2.0).ToList();
				rjUHcFxqMRN.Spans = new List<BeamSpanModel>(collection);
			}
			else
			{
				List<BeamSpanModel> collection2 = rjUHcFxqMRN.Spans.OrderBy((BeamSpanModel s) => (s.StartPoint.X + s.EndPoint.X) / 2.0).ToList();
				rjUHcFxqMRN.Spans = new List<BeamSpanModel>(collection2);
			}
		}
		immHTNAUu2u = new BeamRelayCommand((object object_4) =>
		{
			eOGHjXxWFL3(object_4?.ToString());
		});
		FNMHTc0lddd = new BeamRelayCommand((object object_4) =>
		{
			ubrHjfCP8ZX();
		});
		fsWHTTdtt5K = new BeamRelayCommand((object object_4) =>
		{
			ubrHjfCP8ZX(object_4);
		});
		bEeHT3cwCjh = new BeamRelayCommand((object object_4) =>
		{
			dGmHjIp9mbB();
		});
		TYSHTZsQ9Aq = new BeamRelayCommand((object object_4) =>
		{
			rjUHcFxqMRN.RebarSets.Clear();
			RefreshRebarList();
		});
		PS4HTPF2R7h = new BeamRelayCommand((object object_4) =>
		{
			CreateReinforcement();
			(object_4 as Window)?.Close();
		});
		lMvHTR8exAk = new BeamRelayCommand((object object_4) =>
		{
			v4pHj0RPf5s();
		});
		KO0HTB4jS7s = new BeamRelayCommand((object object_4) =>
		{
			KZmHjST4Q2w();
		});
		umHH3OGYlZZ = new BeamRelayCommand((object object_4) =>
		{
			yRGHju73ky8(object_4);
		});
		N6RH3qX0d1W = new BeamRelayCommand((object object_4) =>
		{
			nJGHjarnNmY(object_4);
		});
		VpNH3K3K563 = new BeamRelayCommand((object object_4) =>
		{
			PromoteSecondaryToSupport(object_4);
		});
		ARqH3ELw8WA = new BeamRelayCommand((object object_4) =>
		{
			eTVHjErNIXo("Support");
		});
		EB1H34nlma6 = new BeamRelayCommand((object object_4) =>
		{
			eTVHjErNIXo("Secondary");
		});
		C5HHTveRrip = new BeamRelayCommand((object object_4) =>
		{
			ShvHNiEVsj2();
		});
		ConvertSupportsToSecondaryCommand = new BeamRelayCommand(YZ9Hj1yAWo5);
		emHH3gKMLRk = new BeamRelayCommand(tQkHjOHalGl);
		l3oH3aiMH7A = new BeamRelayCommand(j19HjgA9aNX);
		ConvertSelectedSecondaryToSupportCommand = new BeamRelayCommand(fkTHjqGj9JS);
		DeleteSelectedSecondaryBeamCommand = new BeamRelayCommand(bm0HjKL2wU1);
		DeleteSelectedSupportCommand = new BeamRelayCommand((object object_4) =>
		{
			LVsHj7TQdIE();
		});
		ConvertSupportsToSecondaryCommand = new BeamRelayCommand((object object_4) =>
		{
			YZ9Hj1yAWo5(object_4);
		});
		AW4HTJ1lRq6 = new BeamRelayCommand((object object_4) =>
		{
			ApplySideBar();
		});
		EtZHTDBIWOi = new BeamRelayCommand((object object_4) =>
		{
			if (System.Windows.MessageBox.Show(Strings.Common_Msg_ConfirmDeleteAllGia, Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
			{
				V7ZHmYqf5rU();
			}
		});
		EnVHTbkksM2 = new BeamRelayCommand((object object_4) =>
		{
			R7oHj2LeNTx();
		});
		List<string> list = (from RebarBarType x in new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType))
			select x.Name into x
			orderby x
			select x).ToList();
		BarDiameters = new ObservableCollection<string>(list);
		foreach (string supportLabel in beamDetailingModel_1.SupportLabels)
		{
			SupportLabels.Add(supportLabel);
		}
		PopulateSupportDisplayList();
		for (int num5 = 0; num5 < beamDetailingModel_1.Spans.Count; num5++)
		{
			SpanNumbers.Add(num5 + 1);
			SpanLabels.Add($"Span {num5 + 1}");
		}
		PopulateBeamListItems();
		BeamConfigStorage.SharedDetailingGroups = rjUHcFxqMRN.BeamGroups.Cast<object>().ToList();
		if (rjUHcFxqMRN.BeamGroups.Count > 0)
		{
			SelectedGroup = rjUHcFxqMRN.BeamGroups[0];
		}
		for (int num6 = 1; num6 <= beamDetailingModel_1.Spans.Count; num6++)
		{
			SideBarSpanOptions.Add(num6);
		}
		SideBarStartSpan = 1;
		SideBarEndSpan = beamDetailingModel_1.Spans.Count;
		if (rjUHcFxqMRN.RebarSets.Count == 0)
		{
			oJ7Hj8YDbQc();
		}
		if (eyfH3m19btJ != null && eyfH3m19btJ.RebarSets.Count == 0)
		{
			eyfH3m19btJ.RebarSets = rjUHcFxqMRN.RebarSets;
		}
		eOGHjXxWFL3("TopMain");
		SectionViews.Clear();
		for (int num7 = 0; num7 < rjUHcFxqMRN.Spans.Count; num7++)
		{
			SectionViews.Add($"Span {num7 + 1}");
		}
		if (SectionViews.Count > 0)
		{
			SelectedSectionView = SectionViews[0];
		}
		UpdateCanvas();
	}

	private void eOGHjXxWFL3(string string_24)
	{
		if (string.IsNullOrEmpty(string_24))
		{
			return;
		}
		try
		{
			CurrentMode = string_24;
			if (!(string_24 == "StructuralStirrup"))
			{
				BeamRebarType cnkHTCvL5b = BeamRebarType.TopMain;
				switch (string_24)
				{
				case "BottomMain":
					cnkHTCvL5b = BeamRebarType.BottomMain;
					break;
				case "TopMain":
					cnkHTCvL5b = BeamRebarType.TopMain;
					break;
				case "BottomAdd":
					cnkHTCvL5b = BeamRebarType.TopAdd;
					break;
				case "Side":
					cnkHTCvL5b = BeamRebarType.SideBar;
					break;
				case "Stirrup":
					cnkHTCvL5b = BeamRebarType.Stirrup;
					break;
				case "TopAdd":
					cnkHTCvL5b = BeamRebarType.BottomAdd;
					break;
				}
				CnkHTCvL5b7 = cnkHTCvL5b;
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
				switch (string_24)
				{
				case "BottomAdd":
				{
					IsBottomTabSelected = true;
					IsAddRebarTabSelected = true;
					int XDhZlkyxDRM = rjUHcFxqMRN.Spans.Count + 1;
					foreach (RebarSetModel item2 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.StartSupportIndex >= XDhZlkyxDRM).ToList())
					{
						rjUHcFxqMRN.RebarSets.Remove(item2);
					}
					RefreshRebarList();
					if (RebarList.Count > 0)
					{
						CurrentRebarSet = RebarList[0];
					}
					break;
				}
				case "Side":
					IsSideBarTabSelected = true;
					RefreshRebarList();
					if (RebarList.Count > 0)
					{
						CurrentRebarSet = RebarList[0];
					}
					break;
				case "TopAdd":
					try
					{
						IsTopTabSelected = true;
						IsAddRebarTabSelected = true;
						foreach (RebarSetModel item3 in rjUHcFxqMRN.RebarSets.Where((RebarSetModel rebarSetModel_0) => rebarSetModel_0.Type == BeamRebarType.BottomAdd && rebarSetModel_0.StartSupportIndex >= rjUHcFxqMRN.Spans.Count).ToList())
						{
							rjUHcFxqMRN.RebarSets.Remove(item3);
						}
						RefreshRebarList();
						if (RebarList.Count > 0)
						{
							CurrentRebarSet = RebarList[0];
						}
						break;
					}
					catch (Exception ex)
					{
						File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "DamMong_BottomAdd_Crash.log"), $"{DateTime.Now}: BottomAdd ChangeMode EXCEPTION: {ex.Message}\n{ex.StackTrace}\n\n", Encoding.UTF8);
						break;
					}
				case "Stirrup":
					IsStirrupTabSelected = true;
					break;
				default:
					if (string_24.Contains("Top"))
					{
						IsTopTabSelected = true;
					}
					else if (string_24.Contains("Bottom"))
					{
						IsBottomTabSelected = true;
					}
					break;
				}
				return;
			}
			IsStirrupTabSelected = false;
			IsTopTabSelected = false;
			IsBottomTabSelected = false;
			IsAddRebarTabSelected = false;
			IsSideBarTabSelected = false;
			OnPropertyChanged("IsStructuralStirrupTabSelected");
			if (rjUHcFxqMRN.StructuralStirrupList.Count == 0)
			{
				RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
				RebarHookType hSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault() ?? rebarHookType;
				for (int num = 0; num < rjUHcFxqMRN.Spans.Count; num++)
				{
					BeamStructuralStirrupModel item = new BeamStructuralStirrupModel
					{
						SpanIndex = num,
						SpanName = $"Span {num + 1}",
						Diameter = "D8",
						SpacingSupport = 100.0,
						SpacingCenter = 200.0,
						DistributionType = StirrupDistributionType.Files3Zone,
						SelectedHook = rebarHookType,
						HDiameter = "D8",
						HSpacing = 300.0,
						HSelectedHook = hSelectedHook
					};
					rjUHcFxqMRN.StructuralStirrupList.Add(item);
				}
			}
			if (rjUHcFxqMRN.StructuralStirrupList.Count > 0)
			{
				SelectedStructuralStirrup = rjUHcFxqMRN.StructuralStirrupList[0];
			}
			OnPropertyChanged("StructuralStirrupList");
			tQ4HjRnJRtK();
			JJDH3ru7EqO.Clear();
			bLvHmOa1mQG();
		}
		catch (Exception ex2)
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "DamMong_ChangeMode_Crash.log");
			string[] array = new string[9]
			{
				$"{DateTime.Now:HH:mm:ss} ChangeMode('{string_24}') EXCEPTION:\n  Message: {ex2.Message}\n  Source: {ex2.Source}\n  StackTrace:\n{ex2.StackTrace}\n",
				(ex2.InnerException != null) ? $"  InnerException: {ex2.InnerException.Message}\n  Inner StackTrace:\n{ex2.InnerException.StackTrace}\n" : "",
				"  CurrentRebarSet: ",
				null,
				null,
				null,
				null,
				null,
				null
			};
			RebarSetModel currentRebarSet = CurrentRebarSet;
			object obj;
			if (currentRebarSet == null)
			{
				obj = null;
			}
			else
			{
				obj = currentRebarSet.Type.ToString();
				if (obj != null)
				{
					goto IL_06ed;
				}
			}
			obj = "NULL";
			goto IL_06ed;
			IL_06ed:
			array[3] = (string)obj;
			array[4] = "\n";
			array[5] = $"  RebarList.Count: {RebarList?.Count ?? (-1)}\n";
			array[6] = $"  _model.RebarSets.Count: {rjUHcFxqMRN?.RebarSets?.Count ?? (-1)}\n";
			array[7] = $"  _model.Spans.Count: {rjUHcFxqMRN?.Spans?.Count ?? (-1)}\n";
			array[8] = "---\n\n";
			string contents = string.Concat(array);
			File.AppendAllText(path, contents, Encoding.UTF8);
		}
	}

	private void v4pHj0RPf5s()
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
		}.ShowDialog() == true)
		{
			SaveCurrentSettings();
		}
	}

	private void R7oHj2LeNTx()
	{
		Window LH7ZMVKElpd = new Window
		{
			Title = "Danh sách loại thép",
			Width = 350.0,
			Height = 400.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ResizeMode = ResizeMode.NoResize
		};
		StackPanel aTMZlz7kU0G = new StackPanel
		{
			Margin = new Thickness(15.0)
		};
		TextBlock element = new TextBlock
		{
			Text = "Chọn loại thép cần tạo:",
			FontWeight = FontWeights.Bold,
			FontSize = 14.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
		};
		aTMZlz7kU0G.Children.Add(element);
		foreach (XR7FUdZiSiseVBfAeJ2s ekbZMHtpibJ in RebarTypeCheckList)
		{
			System.Windows.Controls.CheckBox checkBox = new System.Windows.Controls.CheckBox
			{
				Content = ekbZMHtpibJ.DisplayName,
				IsChecked = ekbZMHtpibJ.IsChecked,
				Margin = new Thickness(0.0, 5.0, 0.0, 5.0),
				FontSize = 12.0
			};
			checkBox.Checked += (object sender, RoutedEventArgs e) =>
			{
				ekbZMHtpibJ.IsChecked = true;
			};
			checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
			{
				ekbZMHtpibJ.IsChecked = false;
			};
			aTMZlz7kU0G.Children.Add(checkBox);
		}
		aTMZlz7kU0G.Children.Add(new Separator
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 10.0)
		});
		System.Windows.Controls.CheckBox checkBox2 = new System.Windows.Controls.CheckBox
		{
			Content = "Đai cấu tạo (Structural Stirrup)",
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
		aTMZlz7kU0G.Children.Add(checkBox2);
		aTMZlz7kU0G.Children.Add(new Border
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
			Content = Strings.Common_Msg_SelectAll,
			Width = 80.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (XR7FUdZiSiseVBfAeJ2s rebarTypeCheck in RebarTypeCheckList)
			{
				rebarTypeCheck.IsChecked = true;
			}
			CreateStructuralStirrup = true;
			foreach (object child in aTMZlz7kU0G.Children)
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
			Content = Strings.Common_Msg_DeselectAll,
			Width = 80.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button2.Click += (object sender, RoutedEventArgs e) =>
		{
			foreach (XR7FUdZiSiseVBfAeJ2s rebarTypeCheck2 in RebarTypeCheckList)
			{
				rebarTypeCheck2.IsChecked = false;
			}
			CreateStructuralStirrup = false;
			foreach (object child2 in aTMZlz7kU0G.Children)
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
			Content = "Đóng",
			Width = 60.0,
			Height = 28.0,
			Margin = new Thickness(5.0)
		};
		button3.Click += (object sender, RoutedEventArgs e) =>
		{
			LH7ZMVKElpd.Close();
		};
		stackPanel.Children.Add(button3);
		aTMZlz7kU0G.Children.Add(stackPanel);
		LH7ZMVKElpd.Content = aTMZlz7kU0G;
		LH7ZMVKElpd.ShowDialog();
	}

	private void ubrHjfCP8ZX(object object_4 = null)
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
		if (rjUHcFxqMRN?.Spans != null && num >= rjUHcFxqMRN.Spans.Count)
		{
			num = rjUHcFxqMRN.Spans.Count - 1;
		}
		RebarSetModel rebarSetModel;
		if (CurrentRebarSet != null)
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
		else
		{
			int quantity = 2;
			string diameter = BarDiameters.FirstOrDefault() ?? "D20";
			switch (CnkHTCvL5b7)
			{
			case BeamRebarType.BottomMain:
				quantity = ((BottomMainQuantity <= 0) ? 2 : BottomMainQuantity);
				diameter = "D" + BottomMainDiameter;
				break;
			case BeamRebarType.TopAdd:
				quantity = ((TopAddQuantity <= 0) ? 2 : TopAddQuantity);
				diameter = "D" + TopAddDiameter;
				break;
			case BeamRebarType.BottomAdd:
				quantity = ((BottomAddQuantity <= 0) ? 2 : BottomAddQuantity);
				diameter = "D" + BottomAddDiameter;
				break;
			case BeamRebarType.TopMain:
				quantity = ((TopMainQuantity <= 0) ? 2 : TopMainQuantity);
				diameter = "D" + TopMainDiameter;
				break;
			case BeamRebarType.Stirrup:
				diameter = "D" + StirrupDiameter;
				break;
			}
			Math.Max(1, rjUHcFxqMRN.Spans.Count);
			if (CnkHTCvL5b7 == BeamRebarType.TopAdd)
			{
				Math.Min(num + 1, rjUHcFxqMRN.Spans.Count);
			}
			else if (CnkHTCvL5b7 != BeamRebarType.BottomAdd && CnkHTCvL5b7 == BeamRebarType.Stirrup)
			{
			}
			rebarSetModel = new RebarSetModel
			{
				Type = CnkHTCvL5b7,
				Quantity = quantity,
				Diameter = diameter,
				StartSupportIndex = 0,
				EndSupportIndex = ((CnkHTCvL5b7 == BeamRebarType.BottomAdd) ? 1 : Math.Max(1, rjUHcFxqMRN.Spans.Count)),
				AnchorLeft = 0.0,
				AnchorRight = 0.0,
				AnchorXLeft = 0.0,
				AnchorXRight = 0.0,
				SectionIndex = null,
				LayerIndex = 1
			};
			RecalculateAnchorage(rebarSetModel);
		}
		if (object_4 != null && int.TryParse(object_4.ToString(), out var result2))
		{
			rebarSetModel.LayerIndex = result2;
		}
		rjUHcFxqMRN.RebarSets.Add(rebarSetModel);
		if (rebarSetModel.Type != BeamRebarType.TopAdd)
		{
			if (rebarSetModel.Type == BeamRebarType.BottomAdd)
			{
				caYHmriwnHs();
			}
		}
		else
		{
			F3MHm6DT3GE();
		}
		RefreshRebarList();
		if (eyfH3m19btJ != null && !eyfH3m19btJ.RebarSets.Contains(rebarSetModel))
		{
			eyfH3m19btJ.RebarSets.Add(rebarSetModel);
		}
		CurrentRebarSet = rebarSetModel;
		UpdateCanvas();
	}

	private void dGmHjIp9mbB()
	{
		if (CurrentRebarSet != null)
		{
			rjUHcFxqMRN.RebarSets.Remove(CurrentRebarSet);
			if (RebarList.Contains(CurrentRebarSet))
			{
				RebarList.Remove(CurrentRebarSet);
			}
			UpdateCanvas();
		}
	}

	public void J4mHjy2TeSM(IList<RebarSetModel> ilist_1)
	{
		if (ilist_1 == null || ilist_1.Count == 0)
		{
			return;
		}
		foreach (RebarSetModel item in ilist_1)
		{
			rjUHcFxqMRN.RebarSets.Remove(item);
			if (RebarList.Contains(item))
			{
				RebarList.Remove(item);
			}
		}
		CurrentRebarSet = RebarList.FirstOrDefault();
		UpdateCanvas();
	}

	public void KZmHjST4Q2w()
	{
		try
		{
			SaveCurrentSettings();
			if (rjUHcFxqMRN?.BeamGroups != null && rjUHcFxqMRN.BeamGroups.Count != 0)
			{
				int num = 0;
				foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
				{
					RecalculateAnchorsForGroup(beamGroup);
					SaveGroupConfig(beamGroup);
					num++;
				}
				if (eyfH3m19btJ != null)
				{
					RecalculateAnchorsForGroup(eyfH3m19btJ);
				}
				if (rjUHcFxqMRN.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
					{
						RecalculateAnchorage(rebarSet);
					}
				}
				UpdateCanvas();
				PopulateBeamListItems();
				System.Windows.MessageBox.Show($"Da ap dung be ke thep lop duoi ({BottomBendLength}mm) cho {num} dam.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay danh sach dam trong mo hinh.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi khi ap dung be ke: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void LoadRebarData()
	{
		if (f8jHckO8U54 == null)
		{
			return;
		}
		List<RebarShape> list = (from RebarShape x in new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(RebarShape))
			orderby x.Name
			select x).ToList();
		AllRebarShapes.Clear();
		foreach (RebarShape item in list)
		{
			AllRebarShapes.Add(item);
		}
		List<RebarHookType> list2 = (from RebarHookType x in new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(RebarHookType))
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
		HashSet<string> T14ZMUJH0rY = new HashSet<string>();
		Sj5HcXaREJW("HT_REBAR_DIRECTION");
		Sj5HcXaREJW("Comments");
		Sj5HcXaREJW("Mark");
		Sj5HcXaREJW("Partition");
		Sj5HcXaREJW("Image");
		try
		{
			DefinitionBindingMapIterator definitionBindingMapIterator = f8jHckO8U54.ParameterBindings.ForwardIterator();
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
					Sj5HcXaREJW(definitionBindingMapIterator.Key.Name);
				}
			}
		}
		catch
		{
		}
		try
		{
			Rebar rebar = new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(Rebar)).Cast<Rebar>().FirstOrDefault();
			if (rebar == null)
			{
				return;
			}
			foreach (Parameter parameter in rebar.Parameters)
			{
				if (!parameter.IsReadOnly && (parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer || parameter.StorageType == StorageType.Double))
				{
					Sj5HcXaREJW(parameter.Definition.Name);
				}
			}
		}
		catch
		{
		}
		void Sj5HcXaREJW(string string_24)
		{
			if (!string.IsNullOrEmpty(string_24) && !T14ZMUJH0rY.Contains(string_24))
			{
				RebarParameterList.Add(string_24);
				T14ZMUJH0rY.Add(string_24);
			}
		}
	}

	private void PopulateSupportDisplayList()
	{
		SupportDisplayList.Clear();
		if (rjUHcFxqMRN == null || rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		int num = rjUHcFxqMRN.Spans.Count + 1;
		for (int i = 0; i < num; i++)
		{
			double num2 = 0.0;
			double num3 = 0.0;
			if (i != 0)
			{
				BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[i - 1];
				num2 = ((beamSpanModel.RightSupportSectionWidth <= 0.0) ? beamSpanModel.RightSupportWidth : beamSpanModel.RightSupportSectionWidth);
				num3 = ((!(beamSpanModel.RightSupportSectionHeight > 0.0)) ? 0.0 : beamSpanModel.RightSupportSectionHeight);
			}
			else
			{
				BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[0];
				num2 = ((!(beamSpanModel2.LeftSupportSectionWidth <= 0.0)) ? beamSpanModel2.LeftSupportSectionWidth : beamSpanModel2.LeftSupportWidth);
				num3 = ((!(beamSpanModel2.LeftSupportSectionHeight <= 0.0)) ? beamSpanModel2.LeftSupportSectionHeight : 0.0);
			}
			string section = ((num3 <= 0.0) ? $"{num2:F0}" : $"{num2:F0}x{num3:F0}");
			SupportDisplayList.Add(new EQyHY1ZiuejwlpX50F65
			{
				Index = i,
				Name = $"Gối {i + 1}",
				Section = section
			});
		}
		A3qHjWG3GcK();
	}

	private void A3qHjWG3GcK()
	{
		SecondaryBeamList.Clear();
		if (rjUHcFxqMRN?.SecondaryBeams == null)
		{
			return;
		}
		int num = 1;
		foreach (SecondaryBeamInfo item in rjUHcFxqMRN.SecondaryBeams.OrderBy((SecondaryBeamInfo x) => x.CenterParam).ToList())
		{
			SecondaryBeamList.Add(new bQa8hiZiqGXkKydLLLdF
			{
				Reference = item,
				Name = $"DP {num}",
				Info = $"{item.Mark} ({item.Width:F0}x{item.Height:F0})"
			});
			num++;
		}
	}

	private void oJ7Hj8YDbQc()
	{
		if (rjUHcFxqMRN.Spans.Count != 0)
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
				EndSupportIndex = rjUHcFxqMRN.Spans.Count
			};
			if (!double.TryParse(text.Replace("D", ""), out var result))
			{
				rebarSetModel.AnchorLeft = 0.0;
				rebarSetModel.AnchorRight = 0.0;
			}
			else
			{
				rebarSetModel.AnchorLeft = TopAnchorMultiplier * result;
				rebarSetModel.AnchorRight = TopAnchorMultiplier * result;
				double num = JXSHmfXGCts(0);
				double num2 = rebarSetModel.AnchorLeft - (num - ConcreteCover);
				rebarSetModel.AnchorXLeft = ((num2 <= 0.0) ? 0.0 : (Math.Round(num2 / 10.0) * 10.0));
				double num3 = JXSHmfXGCts(rjUHcFxqMRN.Spans.Count);
				double num4 = rebarSetModel.AnchorRight - (num3 - ConcreteCover);
				rebarSetModel.AnchorXRight = ((num4 <= 0.0) ? 0.0 : (Math.Round(num4 / 10.0) * 10.0));
			}
			rjUHcFxqMRN.RebarSets.Add(rebarSetModel);
			RebarSetModel rebarSetModel2 = new RebarSetModel
			{
				Type = BeamRebarType.BottomMain,
				Quantity = 2,
				Diameter = text,
				LayerIndex = 1,
				StartSupportIndex = 0,
				EndSupportIndex = rjUHcFxqMRN.Spans.Count
			};
			if (double.TryParse(text.Replace("D", ""), out var result2))
			{
				rebarSetModel2.AnchorLeft = BottomAnchorMultiplier * result2;
				rebarSetModel2.AnchorRight = BottomAnchorMultiplier * result2;
				double num5 = JXSHmfXGCts(0);
				double num6 = rebarSetModel2.AnchorLeft - (num5 - ConcreteCover);
				rebarSetModel2.AnchorXLeft = ((num6 <= 0.0) ? 0.0 : (Math.Round(num6 / 10.0) * 10.0));
				double num7 = JXSHmfXGCts(rjUHcFxqMRN.Spans.Count);
				double num8 = rebarSetModel2.AnchorRight - (num7 - ConcreteCover);
				rebarSetModel2.AnchorXRight = ((num8 <= 0.0) ? 0.0 : (Math.Round(num8 / 10.0) * 10.0));
			}
			else
			{
				rebarSetModel2.AnchorLeft = 0.0;
				rebarSetModel2.AnchorRight = 0.0;
			}
			rjUHcFxqMRN.RebarSets.Add(rebarSetModel2);
			RebarHookType rebarHookType = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			for (int num9 = 0; num9 < rjUHcFxqMRN.Spans.Count; num9++)
			{
				rjUHcFxqMRN.RebarSets.Add(new RebarSetModel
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

	private double SAGHj5CAcFM(BeamGroupModel beamGroupModel_1, int int_14)
	{
		if (beamGroupModel_1.Spans.Count == 0)
		{
			return 200.0;
		}
		if (int_14 == 0)
		{
			return beamGroupModel_1.Spans[0].LeftSupportWidth;
		}
		if (int_14 >= beamGroupModel_1.Spans.Count)
		{
			return beamGroupModel_1.Spans.Last().RightSupportWidth;
		}
		return beamGroupModel_1.Spans[int_14 - 1].RightSupportWidth;
	}

	private void InitializeDefaultRebarForGroup(BeamGroupModel group)
	{
		if (group != null && group.Spans.Count != 0)
		{
			group.RebarSets.Clear();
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
			if (double.TryParse(text.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
			{
				num = result;
			}
			rebarSetModel.AnchorLeft = TopAnchorMultiplier * num - 0.5 * num;
			rebarSetModel.AnchorRight = TopAnchorMultiplier * num - 0.5 * num;
			double num2 = SAGHj5CAcFM(group, 0);
			double num3 = rebarSetModel.AnchorLeft - (num2 - ConcreteCover);
			rebarSetModel.AnchorXLeft = ((num3 <= 0.0) ? 0.0 : (Math.Round(num3 / 10.0) * 10.0));
			double num4 = SAGHj5CAcFM(group, group.Spans.Count);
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

	private int ConvertSupportsToSecondaryForGroup(BeamGroupModel group)
	{
		if (group != null)
		{
			int num = 0;
			List<int> list = new List<int>();
			for (int i = 1; i < group.Spans.Count; i++)
			{
				if (!(group.Spans[i - 1].RightSupportHeight <= 10.0))
				{
					list.Add(i);
				}
			}
			if (list.Count == 0)
			{
				return 0;
			}
			list.Sort((int a, int b) => b.CompareTo(a));
			foreach (int item in list)
			{
				BeamSpanModel beamSpanModel = group.Spans[item - 1];
				BeamSpanModel beamSpanModel2 = group.Spans[item];
				double num2 = 0.0;
				for (int num3 = 0; num3 < item - 1; num3++)
				{
					num2 += group.Spans[num3].Length / 304.8;
				}
				double centerParam = num2 + beamSpanModel.Length / 304.8;
				group.SecondaryBeams.Add(new SecondaryBeamInfo
				{
					CenterParam = centerParam,
					Width = beamSpanModel.RightSupportWidth,
					Height = beamSpanModel.RightSupportHeight,
					Mark = ""
				});
				beamSpanModel.EndPoint = beamSpanModel2.EndPoint;
				beamSpanModel.Length = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).GetLength() * 304.8;
				beamSpanModel.RightSupportWidth = beamSpanModel2.RightSupportWidth;
				beamSpanModel.RightSupportHeight = beamSpanModel2.RightSupportHeight;
				beamSpanModel.RightSupportSectionWidth = beamSpanModel2.RightSupportSectionWidth;
				beamSpanModel.RightSupportSectionHeight = beamSpanModel2.RightSupportSectionHeight;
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
			if (num > 0)
			{
				InitializeDefaultRebarForGroup(group);
			}
			return num;
		}
		return 0;
	}

	private int ConvertSecondaryToSupportForGroup(BeamGroupModel group)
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
			BeamSpanModel beamSpanModel = null;
			double num3 = 0.0;
			foreach (BeamSpanModel span in group.Spans)
			{
				double num4 = span.Length / 304.8;
				if (item.CenterParam < num2 || !(item.CenterParam <= num2 + num4))
				{
					num2 += num4;
					continue;
				}
				beamSpanModel = span;
				num3 = item.CenterParam - num2;
				break;
			}
			if (beamSpanModel != null)
			{
				group.SecondaryBeams.Remove(item);
				XYZ xYZ = beamSpanModel.StartPoint + (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize() * num3;
				BeamSpanModel beamSpanModel2 = new BeamSpanModel
				{
					Index = beamSpanModel.Index,
					StartPoint = beamSpanModel.StartPoint,
					EndPoint = xYZ,
					LeftSupportWidth = beamSpanModel.LeftSupportWidth,
					RightSupportWidth = item.Width,
					Width = beamSpanModel.Width,
					Height = beamSpanModel.Height
				};
				beamSpanModel2.Length = (beamSpanModel2.EndPoint - beamSpanModel2.StartPoint).GetLength() * 304.8;
				BeamSpanModel beamSpanModel3 = new BeamSpanModel
				{
					Index = beamSpanModel.Index + 1,
					StartPoint = xYZ,
					EndPoint = beamSpanModel.EndPoint,
					LeftSupportWidth = item.Width,
					RightSupportWidth = beamSpanModel.RightSupportWidth,
					Width = beamSpanModel.Width,
					Height = beamSpanModel.Height
				};
				beamSpanModel3.Length = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).GetLength() * 304.8;
				int index = beamSpanModel.Index;
				group.Spans[index] = beamSpanModel2;
				group.Spans.Insert(index + 1, beamSpanModel3);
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
			InitializeDefaultRebarForGroup(group);
		}
		return num;
	}

	private void yRGHju73ky8(object object_4)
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
			_ = rjUHcFxqMRN.Spans.Count;
			if (num <= 0 || num >= rjUHcFxqMRN.Spans.Count)
			{
				System.Windows.MessageBox.Show($"Không thể xóa gối đầu hoặc gối cuối.\nGối {num + 1} nằm ở biên.");
				return;
			}
			int num3 = num;
			double num4 = 0.0;
			for (int i = 0; i < num; i++)
			{
				num4 += rjUHcFxqMRN.Spans[i].Length / 304.8;
			}
			if (eyfH3m19btJ != null && !eyfH3m19btJ.MergedSupportParams.Contains(num4))
			{
				eyfH3m19btJ.MergedSupportParams.Add(num4);
			}
			BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[num - 1];
			BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[num];
			beamSpanModel.EndPoint = beamSpanModel2.EndPoint;
			beamSpanModel.Length = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).GetLength() * 304.8;
			beamSpanModel.RightSupportWidth = beamSpanModel2.RightSupportWidth;
			beamSpanModel.RightSupportHeight = beamSpanModel2.RightSupportHeight;
			beamSpanModel.RightSupportSectionWidth = beamSpanModel2.RightSupportSectionWidth;
			beamSpanModel.RightSupportSectionHeight = beamSpanModel2.RightSupportSectionHeight;
			rjUHcFxqMRN.Spans.RemoveAt(num);
			for (int j = 0; j < rjUHcFxqMRN.Spans.Count; j++)
			{
				rjUHcFxqMRN.Spans[j].Index = j;
			}
			SupportLabels.Clear();
			for (int k = 0; k <= rjUHcFxqMRN.Spans.Count; k++)
			{
				SupportLabels.Add((k + 1).ToString());
			}
			PopulateSupportDisplayList();
			SpanNumbers.Clear();
			SpanLabels.Clear();
			for (int l = 0; l < rjUHcFxqMRN.Spans.Count; l++)
			{
				SpanNumbers.Add(l + 1);
				SpanLabels.Add($"Span {l + 1}");
			}
			eCsHjYvdfPr(num);
			QnyHjpatLlj();
			SelectedSupportIndex = -1;
			OnPropertyChanged("SupportLabels");
			OnPropertyChanged("SpanNumbers");
			OnPropertyChanged("SpanLabels");
			oJ7Hj8YDbQc();
			UpdateCanvas();
			SaveGroupConfig(eyfH3m19btJ);
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_DeletedSupport, num3 + 1), Strings.Common_Dialog_Notice);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void YZ9Hj1yAWo5(object object_4)
	{
		try
		{
			if (!(object_4 is IList { Count: not 0 } list))
			{
				return;
			}
			List<EQyHY1ZiuejwlpX50F65> list2 = (from EQyHY1ZiuejwlpX50F65 x in list
				orderby x.Index descending
				select x).ToList();
			int num = 0;
			foreach (EQyHY1ZiuejwlpX50F65 item in list2)
			{
				int index = item.Index;
				if (index > 0 && index < rjUHcFxqMRN.Spans.Count)
				{
					double num2 = 0.0;
					for (int num3 = 0; num3 < index - 1; num3++)
					{
						num2 += rjUHcFxqMRN.Spans[num3].Length / 304.8;
					}
					BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[index - 1];
					BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[index];
					double centerParam = num2 + beamSpanModel.Length / 304.8;
					rjUHcFxqMRN.SecondaryBeams.Add(new SecondaryBeamInfo
					{
						CenterParam = centerParam,
						Width = beamSpanModel.RightSupportWidth,
						Height = beamSpanModel.RightSupportHeight,
						Mark = ""
					});
					beamSpanModel.EndPoint = beamSpanModel2.EndPoint;
					beamSpanModel.Length = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).GetLength() * 304.8;
					beamSpanModel.RightSupportWidth = beamSpanModel2.RightSupportWidth;
					beamSpanModel.RightSupportHeight = beamSpanModel2.RightSupportHeight;
					beamSpanModel.RightSupportSectionWidth = beamSpanModel2.RightSupportSectionWidth;
					beamSpanModel.RightSupportSectionHeight = beamSpanModel2.RightSupportSectionHeight;
					rjUHcFxqMRN.Spans.RemoveAt(index);
					for (int num4 = 0; num4 < rjUHcFxqMRN.Spans.Count; num4++)
					{
						rjUHcFxqMRN.Spans[num4].Index = num4;
					}
					rjUHcFxqMRN.SupportLabels.Clear();
					for (int num5 = 0; num5 <= rjUHcFxqMRN.Spans.Count; num5++)
					{
						rjUHcFxqMRN.SupportLabels.Add((num5 + 1).ToString());
					}
					num++;
				}
			}
			if (num > 0)
			{
				oJ7Hj8YDbQc();
				QnyHjpatLlj();
				UpdateCanvas();
				SaveGroupConfig(eyfH3m19btJ);
				System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ConvertedSupports, num), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void LVsHj7TQdIE()
	{
		try
		{
			if (SelectedSupportIndex >= 0)
			{
				yRGHju73ky8(SelectedSupportIndex);
			}
			else
			{
				System.Windows.MessageBox.Show(Strings.Common_Msg_NotSelectSupportDelete, Strings.Common_Dialog_Notice);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void tQkHjOHalGl(object object_4)
	{
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Bạn có muốn áp dụng cho TOÀN BỘ các dầm trong dự án không?\n\nYes (Có): Áp dụng cho TOÀN BỘ dầm (Lưu ý: Cốt thép sẽ bị reset về mặc định).\nNo (Không): Chỉ áp dụng cho dầm HIỆN TẠI (Cốt thép cũng sẽ bị reset).\nCancel (Hủy): Hủy bỏ thao tác.", "Xác nhận phạm vi chuyển đổi", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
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
				if (eyfH3m19btJ != null)
				{
					num = ConvertSupportsToSecondaryForGroup(eyfH3m19btJ);
					if (num > 0)
					{
						QnyHjpatLlj();
						UpdateCanvas();
						SaveGroupConfig(eyfH3m19btJ);
						System.Windows.MessageBox.Show($"Đã chuyển {num} gối của dầm hiện tại.", Strings.Common_Dialog_Notice);
					}
					else
					{
						System.Windows.MessageBox.Show("Không tìm thấy gối dầm nào để chuyển đổi cho dầm hiện tại.", Strings.Common_Dialog_Notice);
					}
				}
				return;
			}
			if (rjUHcFxqMRN.BeamGroups != null)
			{
				foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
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
				sKPHNQuSHBY();
				QnyHjpatLlj();
				UpdateCanvas();
				System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ConvertedSupportsProject, num, num2), Strings.Common_Dialog_Notice);
			}
			else
			{
				System.Windows.MessageBox.Show(Strings.Common_Msg_NoSupportToConvert, Strings.Common_Dialog_Notice);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void fkTHjqGj9JS(object object_4)
	{
		try
		{
			List<bQa8hiZiqGXkKydLLLdF> list = new List<bQa8hiZiqGXkKydLLLdF>();
			if (object_4 is IList list2)
			{
				foreach (object item2 in list2)
				{
					if (item2 is bQa8hiZiqGXkKydLLLdF item)
					{
						list.Add(item);
					}
				}
			}
			if (list.Count == 0)
			{
				System.Windows.MessageBox.Show("Chưa chọn dầm phụ nào.", Strings.Common_Dialog_Notice);
				return;
			}
			int num = 0;
			foreach (bQa8hiZiqGXkKydLLLdF item3 in list)
			{
				if (rjUHcFxqMRN.SecondaryBeams.Contains(item3.Reference))
				{
					PromoteSecondaryToSupport(item3.Reference);
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void j19HjgA9aNX(object object_4)
	{
		MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show("Bạn có muốn áp dụng cho TOÀN BỘ các dầm trong dự án không?\n\nYes (Có): Áp dụng cho TOÀN BỘ dầm (Lưu ý: Cốt thép sẽ bị reset về mặc định).\nNo (Không): Chỉ áp dụng cho dầm HIỆN TẠI (Cốt thép cũng sẽ bị reset).\nCancel (Hủy): Hủy bỏ thao tác.", "Xác nhận phạm vi chuyển đổi", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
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
				if (eyfH3m19btJ != null)
				{
					num = ConvertSecondaryToSupportForGroup(eyfH3m19btJ);
					if (num > 0)
					{
						QnyHjpatLlj();
						UpdateCanvas();
						SaveGroupConfig(eyfH3m19btJ);
						System.Windows.MessageBox.Show($"Đã chuyển {num} dầm phụ thành gối cho dầm hiện tại.", Strings.Common_Dialog_Notice);
					}
					else
					{
						System.Windows.MessageBox.Show("Không tìm thấy dầm phụ nào để chuyển đổi cho dầm hiện tại.", Strings.Common_Dialog_Notice);
					}
				}
				return;
			}
			if (rjUHcFxqMRN.BeamGroups != null)
			{
				foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
				{
					int num3 = ConvertSecondaryToSupportForGroup(beamGroup);
					if (num3 > 0)
					{
						num += num3;
						num2++;
					}
				}
			}
			if (num2 <= 0)
			{
				System.Windows.MessageBox.Show("Không tìm thấy dầm phụ nào để chuyển đổi trong cả dự án.", Strings.Common_Dialog_Notice);
				return;
			}
			sKPHNQuSHBY();
			QnyHjpatLlj();
			UpdateCanvas();
			System.Windows.MessageBox.Show($"Đã chuyển tổng cộng {num} dầm phụ thành gối cho {num2} dầm trong dự án.", Strings.Common_Dialog_Notice);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void nJGHjarnNmY(object object_4)
	{
		if (object_4 is SecondaryBeamInfo item)
		{
			rjUHcFxqMRN.SecondaryBeams.Remove(item);
			UpdateCanvas();
			SaveGroupConfig(eyfH3m19btJ);
		}
	}

	private void bm0HjKL2wU1(object object_4)
	{
		try
		{
			List<bQa8hiZiqGXkKydLLLdF> list = new List<bQa8hiZiqGXkKydLLLdF>();
			if (object_4 is IList list2)
			{
				foreach (object item2 in list2)
				{
					if (item2 is bQa8hiZiqGXkKydLLLdF item)
					{
						list.Add(item);
					}
				}
			}
			if (list.Count != 0)
			{
				if (System.Windows.MessageBox.Show($"Bạn có chắc chắn muốn xoá {list.Count} dầm phụ đã chọn?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
				{
					return;
				}
				int num = 0;
				foreach (bQa8hiZiqGXkKydLLLdF item3 in list)
				{
					if (rjUHcFxqMRN.SecondaryBeams.Contains(item3.Reference))
					{
						rjUHcFxqMRN.SecondaryBeams.Remove(item3.Reference);
						num++;
					}
				}
				if (num > 0)
				{
					UpdateCanvas();
					SaveGroupConfig(eyfH3m19btJ);
				}
			}
			else
			{
				System.Windows.MessageBox.Show("Chưa chọn dầm phụ nào để xoá.", Strings.Common_Dialog_Notice);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void PromoteSecondaryToSupport(object param)
	{
		if (!(param is SecondaryBeamInfo secondaryBeamInfo))
		{
			return;
		}
		double num = 0.0;
		BeamSpanModel beamSpanModel = null;
		double num2 = 0.0;
		foreach (BeamSpanModel span in rjUHcFxqMRN.Spans)
		{
			double num3 = span.Length / 304.8;
			if (secondaryBeamInfo.CenterParam < num || !(secondaryBeamInfo.CenterParam <= num + num3))
			{
				num += num3;
				continue;
			}
			beamSpanModel = span;
			num2 = secondaryBeamInfo.CenterParam - num;
			break;
		}
		if (beamSpanModel != null)
		{
			rjUHcFxqMRN.SecondaryBeams.Remove(secondaryBeamInfo);
			XYZ xYZ = beamSpanModel.StartPoint + (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize() * num2;
			BeamSpanModel beamSpanModel2 = new BeamSpanModel
			{
				Index = beamSpanModel.Index,
				StartPoint = beamSpanModel.StartPoint,
				EndPoint = xYZ,
				LeftSupportWidth = beamSpanModel.LeftSupportWidth,
				RightSupportWidth = secondaryBeamInfo.Width,
				Width = beamSpanModel.Width,
				Height = beamSpanModel.Height
			};
			beamSpanModel2.Length = (beamSpanModel2.EndPoint - beamSpanModel2.StartPoint).GetLength() * 304.8;
			BeamSpanModel beamSpanModel3 = new BeamSpanModel
			{
				Index = beamSpanModel.Index + 1,
				StartPoint = xYZ,
				EndPoint = beamSpanModel.EndPoint,
				LeftSupportWidth = secondaryBeamInfo.Width,
				RightSupportWidth = beamSpanModel.RightSupportWidth,
				Width = beamSpanModel.Width,
				Height = beamSpanModel.Height
			};
			beamSpanModel3.Length = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).GetLength() * 304.8;
			int index = beamSpanModel.Index;
			rjUHcFxqMRN.Spans[index] = beamSpanModel2;
			rjUHcFxqMRN.Spans.Insert(index + 1, beamSpanModel3);
			for (int i = 0; i < rjUHcFxqMRN.Spans.Count; i++)
			{
				rjUHcFxqMRN.Spans[i].Index = i;
			}
			rjUHcFxqMRN.SupportLabels.Clear();
			for (int j = 0; j <= rjUHcFxqMRN.Spans.Count; j++)
			{
				rjUHcFxqMRN.SupportLabels.Add((j + 1).ToString());
			}
			PopulateSupportDisplayList();
			oJ7Hj8YDbQc();
			QnyHjpatLlj();
			SaveGroupConfig(eyfH3m19btJ);
		}
		else
		{
			System.Windows.MessageBox.Show($"Không tìm thấy nhịp chứa dầm phụ này (Param: {secondaryBeamInfo.CenterParam}).");
		}
	}

	private void eTVHjErNIXo(object object_4)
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
			UIDocument uIDocument = new UIDocument(f8jHckO8U54);
			string statusPrompt = ((!(object_4 as string == "Support")) ? "Chọn dầm phụ" : "Chọn gối (Cột/Dầm)");
			Reference reference = uIDocument.Selection.PickObject(ObjectType.Element, new qL8oS6ZizrfMFwhNcN6w(), statusPrompt);
			if (f8jHckO8U54.GetElement(reference) is FamilyInstance familyInstance_)
			{
				cs9Hj4jE7fn(familyInstance_, object_4 as string);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			System.Windows.MessageBox.Show("Lỗi khi chọn dầm: " + ex2.Message);
		}
		finally
		{
			window?.Show();
		}
	}

	private void cs9Hj4jE7fn(FamilyInstance familyInstance_0, string string_24)
	{
		if (rjUHcFxqMRN.Spans.Count == 0)
		{
			return;
		}
		XYZ startPoint = rjUHcFxqMRN.Spans.OrderBy((BeamSpanModel x) => x.Index).First().StartPoint;
		XYZ endPoint = rjUHcFxqMRN.Spans.OrderBy((BeamSpanModel x) => x.Index).Last().EndPoint;
		XYZ xYZ = (endPoint - startPoint).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = XYZ.BasisX;
		}
		double num = giYHjoNnJWl(familyInstance_0);
		double num2 = KyQHjkKt6n5(familyInstance_0);
		bool flag = familyInstance_0.Category.Id.bqynAg4Pog4() == -2001320;
		double double_ = num2;
		double num3 = 0.0;
		if (flag)
		{
			num3 = num;
			double_ = num2;
		}
		XYZ xYZ2 = ((!(familyInstance_0.Location is LocationCurve locationCurve)) ? ((((Element)familyInstance_0).get_BoundingBox((Autodesk.Revit.DB.View)null).Min + ((Element)familyInstance_0).get_BoundingBox((Autodesk.Revit.DB.View)null).Max) / 2.0) : ((locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0));
		double num4 = (xYZ2 - startPoint).DotProduct(xYZ);
		double length = (endPoint - startPoint).GetLength();
		if (!(num4 >= -0.5) || num4 > length + 0.5)
		{
			System.Windows.MessageBox.Show("Dầm đã chọn nằm ngoài phạm vi dầm chính (hoặc quá xa).");
		}
		else if (!(string_24 == "Support"))
		{
			if (string_24 == "Secondary")
			{
				Gr9HjdivmsL(familyInstance_0, num4, double_, num3);
			}
			else if (!(num3 >= rjUHcFxqMRN.BeamHeight))
			{
				Gr9HjdivmsL(familyInstance_0, num4, double_, num3);
			}
			else
			{
				T5nHjA9N70a(num4, double_, num3, num2, num);
			}
		}
		else
		{
			T5nHjA9N70a(num4, double_, num3, num2, num);
		}
	}

	private double giYHjoNnJWl(FamilyInstance familyInstance_0)
	{
		Parameter parameter = null;
		parameter = familyInstance_0.LookupParameter("h") ?? familyInstance_0.LookupParameter("H") ?? familyInstance_0.LookupParameter("Depth") ?? familyInstance_0.LookupParameter("Height") ?? familyInstance_0.LookupParameter("Chiều cao");
		if ((parameter == null || !parameter.HasValue) && f8jHckO8U54.GetElement(familyInstance_0.GetTypeId()) is ElementType elementType)
		{
			Parameter parameter2 = null;
			parameter2 = elementType.LookupParameter("h") ?? elementType.LookupParameter("H") ?? elementType.LookupParameter("Depth") ?? elementType.LookupParameter("Height") ?? elementType.LookupParameter("Chiều cao");
			parameter = parameter2;
		}
		if (parameter == null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z).swCnd3aqcXu();
			}
			return 0.0;
		}
		return parameter.AsDouble().swCnd3aqcXu();
	}

	private double KyQHjkKt6n5(FamilyInstance familyInstance_0)
	{
		Parameter parameter = null;
		parameter = familyInstance_0.LookupParameter("b") ?? familyInstance_0.LookupParameter("B") ?? familyInstance_0.LookupParameter("Width") ?? familyInstance_0.LookupParameter("Breadth") ?? familyInstance_0.LookupParameter("Bề rộng");
		if ((parameter == null || !parameter.HasValue) && f8jHckO8U54.GetElement(familyInstance_0.GetTypeId()) is ElementType elementType)
		{
			Parameter parameter2 = null;
			parameter2 = elementType.LookupParameter("b") ?? elementType.LookupParameter("B") ?? elementType.LookupParameter("Width") ?? elementType.LookupParameter("Breadth") ?? elementType.LookupParameter("Bề rộng");
			parameter = parameter2;
		}
		if (parameter == null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return 0.0;
			}
			return Math.Min((boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X).swCnd3aqcXu(), (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y).swCnd3aqcXu());
		}
		return parameter.AsDouble().swCnd3aqcXu();
	}

	private void T5nHjA9N70a(double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		double num = 0.0;
		BeamSpanModel beamSpanModel = null;
		double num2 = 0.0;
		IOrderedEnumerable<BeamSpanModel> orderedEnumerable = rjUHcFxqMRN.Spans.OrderBy((BeamSpanModel s) => s.Index);
		double num3 = 250.0 / 381.0;
		foreach (BeamSpanModel item in orderedEnumerable)
		{
			double length = (item.EndPoint - item.StartPoint).GetLength();
			if (double_20 < num - num3 || !(double_20 <= num + length + num3))
			{
				num += length;
				continue;
			}
			beamSpanModel = item;
			num2 = double_20 - num;
			if (Math.Abs(num2) >= num3)
			{
				if (Math.Abs(num2 - length) >= num3)
				{
					break;
				}
				if (item.Index >= rjUHcFxqMRN.Spans.Count - 1)
				{
					item.RightSupportWidth = double_21;
					item.RightSupportHeight = double_22;
					item.RightSupportSectionWidth = double_23;
					item.RightSupportSectionHeight = double_24;
					QnyHjpatLlj();
				}
				else
				{
					yRGHju73ky8(item.Index + 1);
				}
			}
			else if (item.Index <= 0)
			{
				item.LeftSupportWidth = double_21;
				item.LeftSupportHeight = double_22;
				item.LeftSupportSectionWidth = double_23;
				item.LeftSupportSectionHeight = double_24;
				QnyHjpatLlj();
			}
			else
			{
				yRGHju73ky8(item.Index);
			}
			return;
		}
		if (beamSpanModel != null)
		{
			XYZ xYZ = beamSpanModel.StartPoint + (beamSpanModel.EndPoint - beamSpanModel.StartPoint).Normalize() * num2;
			BeamSpanModel beamSpanModel2 = new BeamSpanModel
			{
				Index = beamSpanModel.Index,
				StartPoint = beamSpanModel.StartPoint,
				EndPoint = xYZ,
				LeftSupportWidth = beamSpanModel.LeftSupportWidth,
				RightSupportWidth = double_21,
				LeftSupportHeight = beamSpanModel.LeftSupportHeight,
				RightSupportHeight = double_22,
				LeftSupportSectionWidth = beamSpanModel.LeftSupportSectionWidth,
				LeftSupportSectionHeight = beamSpanModel.LeftSupportSectionHeight,
				RightSupportSectionWidth = double_23,
				RightSupportSectionHeight = double_24,
				Width = beamSpanModel.Width,
				Height = beamSpanModel.Height,
				BeamElement = beamSpanModel.BeamElement
			};
			beamSpanModel2.Length = (beamSpanModel2.EndPoint - beamSpanModel2.StartPoint).GetLength() * 304.8;
			BeamSpanModel beamSpanModel3 = new BeamSpanModel
			{
				Index = beamSpanModel.Index + 1,
				StartPoint = xYZ,
				EndPoint = beamSpanModel.EndPoint,
				LeftSupportWidth = double_21,
				RightSupportWidth = beamSpanModel.RightSupportWidth,
				LeftSupportHeight = double_22,
				RightSupportHeight = beamSpanModel.RightSupportHeight,
				LeftSupportSectionWidth = double_23,
				LeftSupportSectionHeight = double_24,
				RightSupportSectionWidth = beamSpanModel.RightSupportSectionWidth,
				RightSupportSectionHeight = beamSpanModel.RightSupportSectionHeight,
				Width = beamSpanModel.Width,
				Height = beamSpanModel.Height,
				BeamElement = beamSpanModel.BeamElement
			};
			beamSpanModel3.Length = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).GetLength() * 304.8;
			int num4 = rjUHcFxqMRN.Spans.IndexOf(beamSpanModel);
			if (num4 != -1)
			{
				rjUHcFxqMRN.Spans[num4] = beamSpanModel2;
				rjUHcFxqMRN.Spans.Insert(num4 + 1, beamSpanModel3);
				dKZHjF1UJ06(num4);
				QnyHjpatLlj();
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Không tìm thấy nhịp phù hợp tại vị trí chọn.");
		}
	}

	private void dKZHjF1UJ06(int int_14)
	{
		foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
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

	private void eCsHjYvdfPr(int int_14)
	{
		foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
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

	private void Gr9HjdivmsL(Element element_0, double double_20, double double_21, double double_22)
	{
		if (rjUHcFxqMRN.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - double_20) < 0.1))
		{
			System.Windows.MessageBox.Show("Dầm phụ tại vị trí này đã tồn tại.");
			return;
		}
		List<SecondaryBeamInfo> secondaryBeams = rjUHcFxqMRN.SecondaryBeams;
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
		SaveGroupConfig(eyfH3m19btJ);
	}

	private void QnyHjpatLlj(bool bool_22 = false)
	{
		try
		{
			for (int i = 0; i < rjUHcFxqMRN.Spans.Count; i++)
			{
				rjUHcFxqMRN.Spans[i].Index = i;
			}
			rjUHcFxqMRN.SupportLabels.Clear();
			for (int j = 0; j <= rjUHcFxqMRN.Spans.Count; j++)
			{
				rjUHcFxqMRN.SupportLabels.Add((j + 1).ToString());
			}
			SupportLabels.Clear();
			foreach (string supportLabel in rjUHcFxqMRN.SupportLabels)
			{
				SupportLabels.Add(supportLabel);
			}
			PopulateSupportDisplayList();
			SpanNumbers.Clear();
			SpanLabels.Clear();
			for (int k = 0; k < rjUHcFxqMRN.Spans.Count; k++)
			{
				SpanNumbers.Add(k + 1);
				SpanLabels.Add($"Span {k + 1}");
			}
			SideBarSpanOptions.Clear();
			for (int l = 1; l <= rjUHcFxqMRN.Spans.Count; l++)
			{
				SideBarSpanOptions.Add(l);
			}
			SideBarEndSpan = rjUHcFxqMRN.Spans.Count;
			if (bool_22)
			{
				rjUHcFxqMRN.RebarSets.Clear();
				oJ7Hj8YDbQc();
			}
			RefreshRebarList();
			SelectedSupportIndex = -1;
			OnPropertyChanged("SupportLabels");
			OnPropertyChanged("SpanNumbers");
			OnPropertyChanged("SpanLabels");
			OnPropertyChanged("SideBarSpanOptions");
			UpdateCanvas();
			SaveGroupConfig(eyfH3m19btJ);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error);
		}
	}

	private void jV3HjtjiG80(Document document_1, ObservableCollection<RebarSetModel> observableCollection_25)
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
			foreach (RebarSetModel item in observableCollection_25)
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
			RebarHookType rebarHookType2 = source2.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? source2.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? source2.FirstOrDefault();
			RebarHookType rebarHookType3 = source2.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? rebarHookType2;
			if (rjUHcFxqMRN?.StructuralStirrupList == null)
			{
				return;
			}
			foreach (BeamStructuralStirrupModel rKrZMMqSM7K in rjUHcFxqMRN.StructuralStirrupList)
			{
				if (rKrZMMqSM7K.SelectedHook == null && rebarHookType2 != null)
				{
					if (string.IsNullOrEmpty(rKrZMMqSM7K.SelectedHookName))
					{
						rKrZMMqSM7K.SelectedHook = rebarHookType2;
					}
					else
					{
						rKrZMMqSM7K.SelectedHook = source2.FirstOrDefault((RebarHookType x) => x.Name == rKrZMMqSM7K.SelectedHookName) ?? rebarHookType2;
					}
				}
				if (rKrZMMqSM7K.HSelectedHook != null || rebarHookType3 == null)
				{
					continue;
				}
				if (string.IsNullOrEmpty(rKrZMMqSM7K.HSelectedHookName))
				{
					rKrZMMqSM7K.HSelectedHook = rebarHookType3;
					continue;
				}
				rKrZMMqSM7K.HSelectedHook = source2.FirstOrDefault((RebarHookType x) => x.Name == rKrZMMqSM7K.HSelectedHookName) ?? rebarHookType3;
			}
		}
		catch (Exception)
		{
		}
	}

	public void CreateReinforcement()
	{
		fVtHNV4WQWS();
		if (!string.IsNullOrEmpty(TagParamName))
		{
			using Transaction transaction = new Transaction(f8jHckO8U54, "Add Rebar Tag Parameter");
			transaction.Start();
			SharedParameterHelper.yxWnptTeJ3m(f8jHckO8U54, TagParamName, BuiltInCategory.OST_Rebar);
			transaction.Commit();
		}
		Log("=== Starting CreateReinforcement ===");
		Log($"Model null: {rjUHcFxqMRN == null}");
		if (rjUHcFxqMRN == null)
		{
			return;
		}
		List<BeamGroupModel> list = ((rjUHcFxqMRN.BeamGroups.Count <= 0) ? new List<BeamGroupModel>
		{
			new BeamGroupModel
			{
				Spans = rjUHcFxqMRN.Spans,
				RebarSets = rjUHcFxqMRN.RebarSets,
				StructuralStirrupList = rjUHcFxqMRN.StructuralStirrupList
			}
		} : rjUHcFxqMRN.BeamGroups.ToList());
		Log($"BeamGroups to process: {list.Count}");
		foreach (BeamGroupModel item4 in list)
		{
			rjUHcFxqMRN.Spans = item4.Spans;
			rjUHcFxqMRN.RebarSets = item4.RebarSets;
			rjUHcFxqMRN.StructuralStirrupList = item4.StructuralStirrupList;
			rjUHcFxqMRN.SecondaryBeams = item4.SecondaryBeams;
			rjUHcFxqMRN.SupportLabels = item4.SupportLabels;
			rjUHcFxqMRN.Cover = item4.Cover;
			rjUHcFxqMRN.BeamWidth = item4.BeamWidth;
			rjUHcFxqMRN.BeamHeight = item4.BeamHeight;
			rjUHcFxqMRN.HostElement = item4.HostElement;
			rjUHcFxqMRN.HostMark = item4.Name;
			Log("Processing Group: " + (item4.Name ?? $"Group {item4.Index}"));
			Log($"  Spans count: {rjUHcFxqMRN.Spans.Count}");
			Log($"  RebarSets count: {rjUHcFxqMRN.RebarSets.Count}");
			if (rjUHcFxqMRN.Spans.Count == 0)
			{
				continue;
			}
			if (rjUHcFxqMRN.RebarSets.Count == 0)
			{
				if (!GlhHNjX6QHf(item4) || rjUHcFxqMRN.RebarSets.Count == 0)
				{
					Log("  No config/rebar found. Generating default reinforcement...");
					OciHmySTuCj();
				}
				item4.RebarSets = rjUHcFxqMRN.RebarSets;
				item4.StructuralStirrupList = rjUHcFxqMRN.StructuralStirrupList;
			}
			jV3HjtjiG80(f8jHckO8U54, rjUHcFxqMRN.RebarSets);
			for (int i = 0; i < rjUHcFxqMRN.Spans.Count; i++)
			{
				BeamSpanModel beamSpanModel = rjUHcFxqMRN.Spans[i];
				Log($"  Span[{i}]: Index={beamSpanModel.Index}, Length={beamSpanModel.Length:F0}mm, BeamElement={((beamSpanModel.BeamElement != null) ? beamSpanModel.BeamElement.Id.ToString() : "NULL")}");
			}
			foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
			{
				Log($"  RebarSet: Type={rebarSet.Type}, StartSupport={rebarSet.StartSupportIndex}, EndSupport={rebarSet.EndSupportIndex}, Diameter={rebarSet.Diameter}");
			}
			if (rjUHcFxqMRN.Spans.Count == 0)
			{
				Log("No spans in group - skipping");
				continue;
			}
			Element beamElement = rjUHcFxqMRN.Spans[0].BeamElement;
			if (beamElement != null)
			{
				Log($"Host element ID: {beamElement.Id}");
				Log($"Document null: {f8jHckO8U54 == null}");
				Log($"Document IsModifiable: {f8jHckO8U54?.IsModifiable}");
				Log($"Document IsReadOnly: {f8jHckO8U54?.IsReadOnly}");
				using Transaction transaction2 = new Transaction(f8jHckO8U54, "Create Beam Rebar");
				try
				{
					Log("About to start transaction...");
					FailureHandlingOptions failureHandlingOptions = transaction2.GetFailureHandlingOptions();
					failureHandlingOptions.SetFailuresPreprocessor(new RebarOutsideHostFailureSuppressor());
					transaction2.SetFailureHandlingOptions(failureHandlingOptions);
					transaction2.Start();
					Log("Transaction started successfully");
				}
				catch (Exception ex)
				{
					Log("TRANSACTION START FAILED: " + ex.Message);
					Log("Exception type: " + ex.GetType().FullName);
					Log("Stack trace: " + ex.StackTrace);
					System.Windows.MessageBox.Show("Lỗi bắt đầu transaction: " + ex.Message, Strings.Common_Dialog_Error);
					break;
				}
				try
				{
					bool flag = false;
					bool flag2 = false;
					foreach (RebarSetModel RY6ZMxgbIid in rjUHcFxqMRN.RebarSets)
					{
						try
						{
							Log($"Processing RebarSet: Type={RY6ZMxgbIid.Type}, StartSupport={RY6ZMxgbIid.StartSupportIndex}, EndSupport={RY6ZMxgbIid.EndSupportIndex}");
							XR7FUdZiSiseVBfAeJ2s xR7FUdZiSiseVBfAeJ2s = RebarTypeCheckList.FirstOrDefault((XR7FUdZiSiseVBfAeJ2s c) => c.Type == RY6ZMxgbIid.Type);
							if (xR7FUdZiSiseVBfAeJ2s == null || xR7FUdZiSiseVBfAeJ2s.IsChecked)
							{
								string DHOZMcWYkKo = RY6ZMxgbIid.Diameter;
								string s = DHOZMcWYkKo.Replace("D", "").Replace("T", "").Replace("Φ", "");
								double result = 16.0;
								double.TryParse(s, out result);
								double k8QZMNTDD5f = result / 304.8;
								RebarBarType rebarBarType = new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - k8QZMNTDD5f) < 0.0001);
								if (rebarBarType == null)
								{
									rebarBarType = new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == DHOZMcWYkKo);
								}
								if (rebarBarType == null)
								{
									rebarBarType = new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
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
									if (RY6ZMxgbIid.Type != BeamRebarType.Stirrup)
									{
										if (RY6ZMxgbIid.Type != BeamRebarType.TopAdd)
										{
											if (RY6ZMxgbIid.Type != BeamRebarType.BottomAdd)
											{
												if (RY6ZMxgbIid.Type != BeamRebarType.SideBar)
												{
													Log($"  Creating Main rebar ({RY6ZMxgbIid.Type}): startIdx={RY6ZMxgbIid.StartSupportIndex}, endIdx={RY6ZMxgbIid.EndSupportIndex}, SpansCount={rjUHcFxqMRN.Spans.Count}");
													int num3 = RY6ZMxgbIid.StartSupportIndex;
													int num4 = RY6ZMxgbIid.EndSupportIndex - 1;
													if (num3 < 0)
													{
														num3 = 0;
													}
													if (num4 >= rjUHcFxqMRN.Spans.Count)
													{
														num4 = rjUHcFxqMRN.Spans.Count - 1;
													}
													if (num4 >= num3)
													{
														Log($"  Adjusted indices: startIdx={num3}, endIdx={num4}");
														Element beamElement2 = rjUHcFxqMRN.Spans[num3].BeamElement;
														if (beamElement2 == null)
														{
															Log($"  Warning: BeamElement at span {num3} is null, using span 0");
															beamElement2 = rjUHcFxqMRN.Spans[0].BeamElement;
														}
														XYZ startPoint = rjUHcFxqMRN.Spans[num3].StartPoint;
														XYZ xYZ = rjUHcFxqMRN.Spans[num3].EndPoint - startPoint;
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
														bool flag3 = RY6ZMxgbIid.Type.ToString().Contains("Top");
														if (AnchorAtBeamHeight && (RY6ZMxgbIid.Type == BeamRebarType.TopAdd || RY6ZMxgbIid.Type == BeamRebarType.BottomAdd || RY6ZMxgbIid.Type == BeamRebarType.BottomMain))
														{
															RY6ZMxgbIid.AnchorXLeft = 0.0;
															RY6ZMxgbIid.AnchorXRight = 0.0;
														}
														double num5 = ConcreteCover + StirrupDiameter + num / 2.0 + (double)(RY6ZMxgbIid.LayerIndex - 1) * LayerSpacing;
														_ = rjUHcFxqMRN.Spans[num3].Width - 2.0 * (ConcreteCover + StirrupDiameter) - num;
														List<List<Curve>> list2 = new List<List<Curve>>();
														List<Curve> list3 = new List<Curve>();
														double num6 = 0.0;
														XYZ xYZ3 = null;
														new XYZ(0.0, 0.0, 0.0);
														Element beamElement3 = rjUHcFxqMRN.Spans[num3].BeamElement;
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
															BeamSpanModel beamSpanModel2 = rjUHcFxqMRN.Spans[num7];
															Element beamElement4 = beamSpanModel2.BeamElement;
															if (beamElement4 == null)
															{
																continue;
															}
															XYZ startPoint2 = beamSpanModel2.StartPoint;
															XYZ endPoint = beamSpanModel2.EndPoint;
															XYZ xYZ4 = (endPoint - startPoint2).Normalize();
															if (xYZ4.IsZeroLength())
															{
																xYZ4 = new XYZ(1.0, 0.0, 0.0);
															}
															double num8 = beamSpanModel2.LeftSupportWidth * num2;
															double num9 = beamSpanModel2.RightSupportWidth * num2;
															XYZ xYZ5 = startPoint2 + xYZ4 * (num8 / 2.0);
															XYZ source2 = endPoint - xYZ4 * (num9 / 2.0);
															double num10 = xYZ5.DistanceTo(source2);
															if (!(num10 >= 0.1))
															{
																num10 = 0.1;
															}
															XYZ xYZ6 = xYZ5 + xYZ4 * (num10 * 0.35);
															XYZ xYZ7 = xYZ5 + xYZ4 * (num10 * 0.65);
															double num11 = WluHNHyCCji(beamElement4, xYZ6, flag3);
															double num12 = WluHNHyCCji(beamElement4, xYZ7, flag3);
															double num13 = xYZ6.DistanceTo(xYZ7);
															double num14 = 0.0;
															if (!(num13 <= 0.001))
															{
																num14 = (num12 - num11) / num13;
															}
															double num15 = num11 - num14 * (num10 * 0.35);
															double num16 = num12 + num14 * (num10 * 0.35);
															double num17 = num5 * num2;
															if (!flag3)
															{
																num15 += num17;
																num16 += num17;
															}
															else
															{
																num15 -= num17;
																num16 -= num17;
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
															LVGHNUHZQjy(beamElement4, startPoint2, xYZ9, out var double_, out var double_2);
															if (double_2 <= double_)
															{
															}
															XYZ xYZ11 = startPoint2 + xYZ9 * num18 + xYZ4 * (num8 / 2.0);
															source2 = xYZ11 + xYZ4 * (beamSpanModel2.Length * num2 - num8 / 2.0 - num9 / 2.0);
															double num19 = ((double_2 - double_ <= 0.01) ? (beamSpanModel2.Width * num2) : (double_2 - double_));
															double num20 = ConcreteCover * num2;
															double num21 = StirrupDiameter * num2;
															double num22 = num19 - 2.0 * num20 - 2.0 * num21 - num / 304.8;
															double num23 = ((RY6ZMxgbIid.Quantity <= 1) ? 0.0 : (num22 / 2.0));
															XYZ xYZ12 = xYZ11 + xYZ9 * num23;
															xYZ12 = new XYZ(xYZ12.X, xYZ12.Y, num15);
															XYZ xYZ13 = source2 + xYZ9 * num23;
															xYZ13 = new XYZ(xYZ13.X, xYZ13.Y, num16);
															num6 = num22;
															bool flag4 = false;
															bool flag5 = false;
															if (num3 != 0)
															{
																BeamSpanModel beamSpanModel3 = rjUHcFxqMRN.Spans[num3];
																flag4 = !(beamSpanModel3.LeftSupportWidth <= ConcreteCover) || beamSpanModel3.LeftSupportHeight > 0.0;
															}
															else
															{
																flag4 = true;
															}
															int endSupportIndex = RY6ZMxgbIid.EndSupportIndex;
															if (endSupportIndex != rjUHcFxqMRN.Spans.Count)
															{
																if (endSupportIndex > 0 && endSupportIndex < rjUHcFxqMRN.Spans.Count)
																{
																	BeamSpanModel beamSpanModel4 = rjUHcFxqMRN.Spans[endSupportIndex];
																	flag5 = !(beamSpanModel4.LeftSupportWidth <= ConcreteCover) || beamSpanModel4.LeftSupportHeight > 0.0;
																}
															}
															else
															{
																flag5 = true;
															}
															bool flag6 = false;
															bool flag7 = false;
															if (num3 == 0 && rjUHcFxqMRN.Spans.Count > 0)
															{
																flag6 = rjUHcFxqMRN.Spans[0].LeftSupportHeight > 0.0;
															}
															if (num4 == rjUHcFxqMRN.Spans.Count - 1 && rjUHcFxqMRN.Spans.Count > 0)
															{
																flag7 = rjUHcFxqMRN.Spans[num4].RightSupportHeight > 0.0;
															}
															bool flag8 = RY6ZMxgbIid.Type == BeamRebarType.TopMain || RY6ZMxgbIid.Type == BeamRebarType.BottomMain;
															bool flag9 = ((AnchorAtBeamHeight & flag8 & flag3) && num3 == 0 && num7 == num3) || (flag6 & flag3);
															bool flag10 = ((AnchorAtBeamHeight & flag8 & flag3) && num4 == rjUHcFxqMRN.Spans.Count - 1 && num7 == num4) || (flag7 & flag3);
															if ((num7 == num3 && !flag9) & flag4)
															{
																double num24 = num8 - ConcreteCover * num2;
																if (!(num24 >= 0.0))
																{
																	num24 = 0.0;
																}
																double num25 = (RY6ZMxgbIid.AnchorLeft - RY6ZMxgbIid.AnchorXLeft) * num2;
																if (AnchorAtBeamHeight && !flag3 && num3 == 0)
																{
																	num25 = num24;
																}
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
															if ((num7 == num4 && !flag10) & flag5)
															{
																double num26 = num9 - ConcreteCover * num2;
																if (num26 < 0.0)
																{
																	num26 = 0.0;
																}
																double num27 = (RY6ZMxgbIid.AnchorRight - RY6ZMxgbIid.AnchorXRight) * num2;
																if (AnchorAtBeamHeight && !flag3 && num4 == rjUHcFxqMRN.Spans.Count - 1)
																{
																	num27 = num26;
																}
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
																if ((num7 == num3 && RY6ZMxgbIid.AnchorXLeft > 0.0) & flag4)
																{
																	double anchorXLeft = RY6ZMxgbIid.AnchorXLeft;
																	double num28 = ((anchorXLeft >= MinBendLength) ? anchorXLeft : MinBendLength);
																	if (!flag3 && num28 > 0.0)
																	{
																		num28 = Math.Max(MinBendLength, num28 - 0.5 * num);
																	}
																	double num29 = num28 * num2;
																	XYZ xYZ14 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																	XYZ xYZ15 = xYZ12 + xYZ14 * num29;
																	if (!(xYZ15.DistanceTo(xYZ12) <= 0.001))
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
																bool flag11 = num8 <= num30;
																bool flag12 = beamSpanModel2.LeftSupportHeight > 0.0;
																if ((flag11 | flag12) & flag3)
																{
																	double num31;
																	if (RY6ZMxgbIid.IsAutoAnchor || !(RY6ZMxgbIid.AnchorXLeft > 0.0))
																	{
																		num31 = beamSpanModel2.Height * num2 - 2.0 * num30;
																		double num32 = MinBendLength * num2;
																		if (!(num31 >= num32))
																		{
																			num31 = num32;
																		}
																	}
																	else
																	{
																		num31 = ((RY6ZMxgbIid.AnchorXLeft >= MinBendLength) ? RY6ZMxgbIid.AnchorXLeft : MinBendLength) * num2;
																	}
																	XYZ xYZ16;
																	if (!flag11)
																	{
																		if (flag12)
																		{
																			double num33 = num8 - num30;
																			if (!(num33 >= 0.0))
																			{
																				num33 = 0.0;
																			}
																			xYZ16 = xYZ12 - xYZ4 * num33;
																		}
																		else
																		{
																			xYZ16 = xYZ12;
																		}
																	}
																	else
																	{
																		xYZ16 = xYZ12 + xYZ4 * num30;
																	}
																	XYZ xYZ17 = new XYZ(xYZ16.X, xYZ16.Y, xYZ16.Z - num31);
																	if (!(xYZ16.DistanceTo(xYZ17) <= 0.01))
																	{
																		O7VHNnmdOoH(list3, xYZ17, xYZ16);
																	}
																	if (!flag12 || flag11 || xYZ16.DistanceTo(xYZ12) <= 0.01)
																	{
																		xYZ12 = xYZ16;
																	}
																	else
																	{
																		O7VHNnmdOoH(list3, xYZ16, xYZ12);
																	}
																}
																else if (!(flag11 | flag12) || flag3)
																{
																	if ((AnchorAtBeamHeight & flag3) && !flag11 && !flag12)
																	{
																		double num34 = num8 - num30;
																		if (!(num34 >= 0.0))
																		{
																			num34 = 0.0;
																		}
																		XYZ xYZ18 = new XYZ(xYZ12.X, xYZ12.Y, xYZ12.Z) - xYZ4 * num34;
																		if (flag3)
																		{
																			double num35 = RY6ZMxgbIid.AnchorXLeft * num2;
																			double num36 = MinBendLength * num2;
																			if (!(num35 >= num36))
																			{
																				num35 = num36;
																			}
																			XYZ xYZ19 = xYZ18 + new XYZ(0.0, 0.0, 0.0 - num35);
																			if (xYZ19.DistanceTo(xYZ18) > 0.001)
																			{
																				O7VHNnmdOoH(list3, xYZ19, xYZ18);
																			}
																		}
																		if (xYZ18.DistanceTo(xYZ12) > 0.001)
																		{
																			O7VHNnmdOoH(list3, xYZ18, xYZ12);
																		}
																	}
																	else if (RY6ZMxgbIid.AnchorXLeft > 0.0 && !flag11)
																	{
																		double anchorXLeft2 = RY6ZMxgbIid.AnchorXLeft;
																		double num37 = ((!(anchorXLeft2 >= MinBendLength)) ? MinBendLength : anchorXLeft2);
																		if (!flag3 && !(num37 <= 0.0))
																		{
																			num37 = Math.Max(MinBendLength, num37 - 0.5 * num);
																		}
																		double num38 = num37 * num2;
																		XYZ xYZ20 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																		XYZ xYZ21 = xYZ12 + xYZ20 * num38;
																		if (xYZ21.DistanceTo(xYZ12) > 0.001)
																		{
																			Line item2 = Line.CreateBound(xYZ21, xYZ12);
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
																else if (flag11)
																{
																	xYZ12 += xYZ4 * num30;
																}
															}
															if (xYZ3 != null)
															{
																if (Math.Abs(xYZ12.Z - xYZ3.Z) * 304.8 <= 50.5)
																{
																	XYZ xYZ22 = (xYZ3 + xYZ12) / 2.0;
																	BeamSpanModel beamSpanModel5 = rjUHcFxqMRN.Spans[num7 - 1];
																	BeamSpanModel beamSpanModel6 = rjUHcFxqMRN.Spans[num7];
																	double num39 = (beamSpanModel5.RightSupportWidth + beamSpanModel6.LeftSupportWidth) / 2.0 / 2.0 * num2;
																	XYZ xYZ23 = xYZ22 - xYZ4 * num39;
																	XYZ xYZ24 = xYZ22 + xYZ4 * num39;
																	XYZ xYZ25 = new XYZ(xYZ23.X, xYZ23.Y, xYZ3.Z);
																	if (!(xYZ3.DistanceTo(xYZ25) <= 0.001))
																	{
																		O7VHNnmdOoH(list3, xYZ3, xYZ25);
																	}
																	XYZ xYZ26 = new XYZ(xYZ24.X, xYZ24.Y, xYZ12.Z);
																	if (!(xYZ25.DistanceTo(xYZ26) <= 0.001))
																	{
																		O7VHNnmdOoH(list3, xYZ25, xYZ26);
																	}
																	if (!(xYZ26.DistanceTo(xYZ12) <= 0.001))
																	{
																		O7VHNnmdOoH(list3, xYZ26, xYZ12);
																	}
																}
																else
																{
																	double num40 = ((RY6ZMxgbIid.Type == BeamRebarType.TopMain) ? TopAnchorMultiplier : BottomAnchorMultiplier);
																	if (!(num40 > 0.0))
																	{
																		num40 = 30.0;
																	}
																	double num41 = num40 * num;
																	BeamSpanModel beamSpanModel7 = rjUHcFxqMRN.Spans[num7 - 1];
																	BeamSpanModel beamSpanModel8 = rjUHcFxqMRN.Spans[num7];
																	double num42 = (beamSpanModel7.RightSupportWidth + beamSpanModel8.LeftSupportWidth) / 2.0;
																	if (!(num42 >= ConcreteCover * 2.0))
																	{
																		num42 = Math.Abs((xYZ12 - xYZ3).DotProduct((!xYZ4.IsZeroLength()) ? xYZ4 : new XYZ(1.0, 0.0, 0.0))) * 304.8;
																	}
																	bool flag13 = num42 > ConcreteCover;
																	XYZ xYZ27 = (xYZ3 + xYZ12) / 2.0;
																	double num43 = num42;
																	double num44 = num43 / 2.0 * num2;
																	XYZ xYZ28 = xYZ27 - xYZ4 * num44;
																	XYZ xYZ29 = xYZ27 + xYZ4 * num44;
																	if (flag13 && list3.Any())
																	{
																		XYZ xYZ30 = new XYZ(xYZ28.X, xYZ28.Y, xYZ3.Z);
																		XYZ xYZ31 = new XYZ(xYZ29.X, xYZ29.Y, xYZ3.Z);
																		if (!(xYZ3.DistanceTo(xYZ30) <= 0.001))
																		{
																			O7VHNnmdOoH(list3, xYZ3, xYZ30);
																		}
																		double num45 = ConcreteCover * num2;
																		XYZ xYZ32 = xYZ31 - xYZ4 * num45;
																		if (!(xYZ30.DistanceTo(xYZ32) <= 0.001))
																		{
																			O7VHNnmdOoH(list3, xYZ30, xYZ32);
																		}
																		double num46 = num43 - ConcreteCover;
																		if (!(num46 >= 0.0))
																		{
																			num46 = 0.0;
																		}
																		double num47 = num41 - num46;
																		if (!(num47 >= 0.0))
																		{
																			num47 = 0.0;
																		}
																		double num48 = num47 * num2;
																		if (num47 > 0.0)
																		{
																			XYZ xYZ33 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																			XYZ xYZ34 = xYZ32 + xYZ33 * num48;
																			if (xYZ32.DistanceTo(xYZ34) > 0.001)
																			{
																				O7VHNnmdOoH(list3, xYZ32, xYZ34);
																			}
																		}
																	}
																	if (list3.Any())
																	{
																		list2.Add(new List<Curve>(list3));
																	}
																	list3.Clear();
																	if (flag13)
																	{
																		XYZ xYZ35 = new XYZ(xYZ28.X, xYZ28.Y, xYZ12.Z);
																		XYZ xYZ36 = new XYZ(xYZ29.X, xYZ29.Y, xYZ12.Z);
																		double num49 = ConcreteCover * num2;
																		XYZ xYZ37 = xYZ35 + xYZ4 * num49;
																		double num50 = num43 - ConcreteCover;
																		if (num50 < 0.0)
																		{
																			num50 = 0.0;
																		}
																		double num51 = num41 - num50;
																		if (!(num51 >= 0.0))
																		{
																			num51 = 0.0;
																		}
																		double num52 = num51 * num2;
																		if (!(num51 <= 0.0))
																		{
																			XYZ xYZ38 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																			XYZ xYZ39 = xYZ37 + xYZ38 * num52;
																			if (xYZ39.DistanceTo(xYZ37) > 0.001)
																			{
																				Line item3 = Line.CreateBound(xYZ39, xYZ37);
																				list3.Add(item3);
																			}
																		}
																		if (xYZ37.DistanceTo(xYZ36) > 0.001)
																		{
																			O7VHNnmdOoH(list3, xYZ37, xYZ36);
																		}
																		if (xYZ36.DistanceTo(xYZ12) > 0.001)
																		{
																			O7VHNnmdOoH(list3, xYZ36, xYZ12);
																		}
																	}
																}
															}
															if (!(xYZ12.DistanceTo(xYZ13) <= 0.001))
															{
																O7VHNnmdOoH(list3, xYZ12, xYZ13);
															}
															if (num7 != num4 || num4 != rjUHcFxqMRN.Spans.Count - 1)
															{
																if ((num7 == num4 && RY6ZMxgbIid.AnchorXRight > 0.0) & flag5)
																{
																	double anchorXRight = RY6ZMxgbIid.AnchorXRight;
																	double num53 = ((!(anchorXRight >= MinBendLength)) ? MinBendLength : anchorXRight);
																	if (!flag3 && !(num53 <= 0.0))
																	{
																		num53 = Math.Max(MinBendLength, num53 - 0.5 * num);
																	}
																	double num54 = num53 * num2;
																	XYZ xYZ40 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																	XYZ xYZ41 = xYZ13 + xYZ40 * num54;
																	if (xYZ13.DistanceTo(xYZ41) > 0.001)
																	{
																		O7VHNnmdOoH(list3, xYZ13, xYZ41);
																	}
																}
															}
															else
															{
																double num55 = ConcreteCover * num2;
																bool flag14 = num9 <= num55;
																bool flag15 = beamSpanModel2.RightSupportHeight > 0.0;
																if ((flag14 | flag15) & flag3)
																{
																	double num56 = beamSpanModel2.Height * num2 - 2.0 * num55;
																	double num57 = MinBendLength * num2;
																	if (!(num56 >= num57))
																	{
																		num56 = num57;
																	}
																	XYZ xYZ42;
																	if (flag14)
																	{
																		xYZ42 = xYZ13 - xYZ4 * num55;
																	}
																	else if (flag15)
																	{
																		double num58 = num9 - num55;
																		if (!(num58 >= 0.0))
																		{
																			num58 = 0.0;
																		}
																		xYZ42 = xYZ13 + xYZ4 * num58;
																	}
																	else
																	{
																		xYZ42 = xYZ13;
																	}
																	XYZ xYZ43 = new XYZ(xYZ42.X, xYZ42.Y, xYZ42.Z - num56);
																	if (list3.Count > 0)
																	{
																		list3.RemoveAt(list3.Count - 1);
																		if (xYZ12.DistanceTo(xYZ42) > 0.01)
																		{
																			O7VHNnmdOoH(list3, xYZ12, xYZ42);
																		}
																	}
																	if (xYZ42.DistanceTo(xYZ43) > 0.01)
																	{
																		O7VHNnmdOoH(list3, xYZ42, xYZ43);
																	}
																}
																else if (!(flag14 | flag15) || flag3)
																{
																	if ((AnchorAtBeamHeight & flag3) && !flag14 && !flag15)
																	{
																		double num59 = num9 - num55;
																		if (num59 < 0.0)
																		{
																			num59 = 0.0;
																		}
																		XYZ xYZ44 = new XYZ(xYZ13.X, xYZ13.Y, xYZ13.Z) + xYZ4 * num59;
																		if (!(xYZ13.DistanceTo(xYZ44) <= 0.001))
																		{
																			O7VHNnmdOoH(list3, xYZ13, xYZ44);
																		}
																		if (flag3)
																		{
																			double num60 = RY6ZMxgbIid.AnchorXRight * num2;
																			double num61 = MinBendLength * num2;
																			if (!(num60 >= num61))
																			{
																				num60 = num61;
																			}
																			XYZ xYZ45 = xYZ44 + new XYZ(0.0, 0.0, 0.0 - num60);
																			if (xYZ44.DistanceTo(xYZ45) > 0.001)
																			{
																				O7VHNnmdOoH(list3, xYZ44, xYZ45);
																			}
																		}
																	}
																	else if (RY6ZMxgbIid.AnchorXRight > 0.0 && !flag14)
																	{
																		double anchorXRight2 = RY6ZMxgbIid.AnchorXRight;
																		double num62 = ((anchorXRight2 >= MinBendLength) ? anchorXRight2 : MinBendLength);
																		if (!flag3 && !(num62 <= 0.0))
																		{
																			num62 = Math.Max(MinBendLength, num62 - 0.5 * num);
																		}
																		double num63 = num62 * num2;
																		XYZ xYZ46 = new XYZ(0.0, 0.0, (!flag3) ? 1 : (-1));
																		XYZ xYZ47 = xYZ13 + xYZ46 * num63;
																		if (xYZ13.DistanceTo(xYZ47) > 0.001)
																		{
																			O7VHNnmdOoH(list3, xYZ13, xYZ47);
																		}
																	}
																}
																else
																{
																	XYZ xYZ48;
																	if (flag14)
																	{
																		xYZ48 = xYZ13 - xYZ4 * num55;
																	}
																	else if (flag15)
																	{
																		double num64 = num9 - num55;
																		if (!(num64 >= 0.0))
																		{
																			num64 = 0.0;
																		}
																		xYZ48 = xYZ13 + xYZ4 * num64;
																	}
																	else
																	{
																		xYZ48 = xYZ13;
																	}
																	if (xYZ12.DistanceTo(xYZ48) > 0.01 && xYZ48.DistanceTo(xYZ13) > 0.001 && list3.Count > 0)
																	{
																		list3.RemoveAt(list3.Count - 1);
																		O7VHNnmdOoH(list3, xYZ12, xYZ48);
																	}
																}
															}
															xYZ3 = xYZ13;
														}
														if (list3.Any())
														{
															list2.Add(list3);
														}
														foreach (List<Curve> item5 in list2)
														{
															List<Curve> list4 = uoxHNsDfGgt(item5);
															if (list4.Count <= 0)
															{
																continue;
															}
															bool flag16 = true;
															for (int num65 = 0; num65 < list4.Count - 1; num65++)
															{
																XYZ endPoint2 = list4[num65].GetEndPoint(1);
																XYZ endPoint3 = list4[num65 + 1].GetEndPoint(0);
																if (!(endPoint2.DistanceTo(endPoint3) <= 0.01))
																{
																	flag16 = false;
																	string msg = $"Curve chain has gap at index {num65}: {endPoint2.DistanceTo(endPoint3) * 304.8:F1}mm";
																	Log(msg);
																	break;
																}
															}
															if (!flag16)
															{
																string msg2 = "Skipping rebar creation due to discontinuous curves";
																Log(msg2);
																continue;
															}
															if (xYZ2.IsZeroLength())
															{
																xYZ2 = new XYZ(0.0, 1.0, 0.0);
															}
															bool flag17 = true;
															if (list4.Count == 0)
															{
																flag17 = false;
															}
															else
															{
																for (int num66 = 0; num66 < list4.Count; num66++)
																{
																	if (!(list4[num66] == null))
																	{
																		if (list4[num66].Length >= 0.005)
																		{
																			if (num66 > 0)
																			{
																				double num67 = list4[num66 - 1].GetEndPoint(1).DistanceTo(list4[num66].GetEndPoint(0));
																				if (num67 > 0.005)
																				{
																					flag17 = false;
																					_ = $"Curve Chain Gap at {num66}: {num67 * 304.8:F2}mm";
																					break;
																				}
																			}
																			continue;
																		}
																		flag17 = false;
																		_ = $"Curve {num66} too short: {list4[num66].Length * 304.8:F2}mm";
																		break;
																	}
																	flag17 = false;
																	break;
																}
															}
															if (!flag17)
															{
																continue;
															}
															try
															{
																Rebar rebar = RebarApiCompat.CreateFromCurves(f8jHckO8U54, RebarStyle.Standard, rebarBarType, null, null, beamElement2, xYZ2, list4, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
																if (rebar != null)
																{
																	if (RY6ZMxgbIid.Quantity > 1 && num6 > 0.0)
																	{
																		Log($"  Main Rebar Set {RY6ZMxgbIid.Type}: Qty={RY6ZMxgbIid.Quantity}, distWidth={num6 * 304.8:F1}mm");
																		rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(RY6ZMxgbIid.Quantity, num6, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
																	}
																	UOFHNfHPTce(rebar, beamElement2, RY6ZMxgbIid);
																	WFpHNIGyyTT(rebar, beamElement2, flag3, num5);
																	LFYHZiP9bv5.Add(rebar);
																}
															}
															catch (Exception ex2)
															{
																string msg3 = $"Error creating Main Rebar Set {RY6ZMxgbIid.Type} (Spans {num3}-{num4}): {ex2.Message}";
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
													Log($"  Creating SideBar from support {RY6ZMxgbIid.StartSupportIndex} to {RY6ZMxgbIid.EndSupportIndex}...");
													P0lHmtyEBSW(f8jHckO8U54, RY6ZMxgbIid, rebarBarType, num);
													Log("  SideBar created successfully");
													if (!string.IsNullOrEmpty(SideBarTieDiameter) && !(SideBarTieSpacing <= 0.0))
													{
														Log("  Creating SideBar ties...");
														bZsHmzyHpKr(f8jHckO8U54, RY6ZMxgbIid, num);
														Log("  SideBar ties created successfully");
													}
												}
											}
											else
											{
												Log($"  Creating BottomAdd in span {RY6ZMxgbIid.StartSupportIndex}...");
												rFyHmQXpSTa(f8jHckO8U54, RY6ZMxgbIid, rebarBarType, num);
												Log("  BottomAdd created successfully");
											}
										}
										else
										{
											Log($"  Creating TopAdd at support {RY6ZMxgbIid.StartSupportIndex}...");
											h75HmwclwhV(f8jHckO8U54, RY6ZMxgbIid, rebarBarType, num);
											Log("  TopAdd created successfully");
										}
										continue;
									}
									Log("  Creating Stirrups...");
									QH7HNSR707v(f8jHckO8U54, RY6ZMxgbIid, rjUHcFxqMRN.Spans);
									Log("  Stirrups created successfully");
									if (EnableHangerStirrups)
									{
										List<SecondaryBeamInfo> secondaryBeams = rjUHcFxqMRN.SecondaryBeams;
										if (secondaryBeams != null && secondaryBeams.Count > 0 && !flag)
										{
											Log("  Creating Hanger Stirrups for secondary beams...");
											soKHNWnZ3wY(f8jHckO8U54, RY6ZMxgbIid, rjUHcFxqMRN.Spans);
											Log("  Hanger Stirrups created successfully");
											flag = true;
										}
									}
									if (EnableDiagonalBars)
									{
										List<SecondaryBeamInfo> secondaryBeams2 = rjUHcFxqMRN.SecondaryBeams;
										if (secondaryBeams2 != null && secondaryBeams2.Count > 0 && !flag2)
										{
											Log("  Creating Diagonal Bars for secondary beams...");
											ilUHN5jlULo(f8jHckO8U54, rjUHcFxqMRN.Spans);
											Log("  Diagonal Bars created successfully");
											flag2 = true;
										}
									}
								}
								else
								{
									Log("  No bar type found for " + DHOZMcWYkKo + " - skipping");
								}
							}
							else
							{
								Log($"  Skipping {RY6ZMxgbIid.Type} - not checked");
							}
						}
						catch (Exception)
						{
						}
					}
					if (CreateStructuralStirrup)
					{
						foreach (BeamStructuralStirrupModel structuralStirrup in rjUHcFxqMRN.StructuralStirrupList)
						{
							bool num68 = structuralStirrup.DefinedPairs != null && structuralStirrup.DefinedPairs.Count > 0;
							bool flag18 = (structuralStirrup.VerticalIndicesList != null && structuralStirrup.VerticalIndicesList.Count > 0) || (structuralStirrup.VerticalClosedRanges != null && structuralStirrup.VerticalClosedRanges.Count > 0);
							bool flag19 = structuralStirrup.HorizontalIndicesList != null && structuralStirrup.HorizontalIndicesList.Count > 0;
							if (num68 | flag18 | flag19)
							{
								GQ8HjVjuKi2(f8jHckO8U54, structuralStirrup, rjUHcFxqMRN.Spans);
							}
						}
					}
					if (LFYHZiP9bv5.Count > 0)
					{
						try
						{
							f8jHckO8U54.Regenerate();
						}
						catch
						{
						}
						bmdHN0OgxJ7(LFYHZiP9bv5);
						PapHN2jMw67(f8jHckO8U54, f8jHckO8U54.ActiveView, LFYHZiP9bv5);
						if (GroupRebar)
						{
							RebarApiCompat.TYVeVPIBMKa(f8jHckO8U54, LFYHZiP9bv5, GroupRebarPrefix, item4?.LevelName, item4?.Name, GroupRebarPattern);
						}
						LFYHZiP9bv5.Clear();
					}
					transaction2.Commit();
					SaveGroupConfig(eyfH3m19btJ);
				}
				catch (Exception ex4)
				{
					transaction2.RollBack();
					Log("FATAL ERROR: " + ex4.Message);
					System.Windows.MessageBox.Show(Strings.Common_Msg_RebarCreateError + ": " + ex4.Message);
				}
			}
			else
			{
				Log("First span BeamElement is null - skipping group");
			}
		}
	}

	private Line RBRHjz5no4r(XYZ xyz_0, XYZ xyz_1, double double_20 = 0.001)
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

	private void fVtHNV4WQWS()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			LtxHZe468Dg = Path.Combine(path, "HtStructural_Beam_Debug.txt");
			File.WriteAllText(LtxHZe468Dg, $"=== LOG STARTED AT {DateTime.Now} ===\n");
		}
		catch
		{
		}
	}

	private void Log(string msg)
	{
		if (!string.IsNullOrEmpty(LtxHZe468Dg))
		{
			try
			{
				File.AppendAllText(LtxHZe468Dg, $"{DateTime.Now:HH:mm:ss.fff}: {msg}\n");
			}
			catch
			{
			}
		}
	}

	private void O7VHNnmdOoH(List<Curve> list_5, XYZ xyz_0, XYZ xyz_1, double double_20 = 0.001)
	{
		Line line = RBRHjz5no4r(xyz_0, xyz_1, double_20);
		if (line != null)
		{
			list_5.Add(line);
		}
	}

	private List<Curve> uoxHNsDfGgt(List<Curve> list_5)
	{
		if (list_5 == null || list_5.Count == 0)
		{
			return new List<Curve>();
		}
		if (list_5.Count >= 2)
		{
			List<Curve> list = new List<Curve>();
			Line line = list_5[0] as Line;
			for (int i = 1; i < list_5.Count; i++)
			{
				Line line2 = list_5[i] as Line;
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
				Line line3 = RBRHjz5no4r(line.GetEndPoint(0), line2.GetEndPoint(1));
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
		return list_5;
	}

	private double WluHNHyCCji(Element element_0, XYZ xyz_0, bool bool_22)
	{
		if (element_0 == null)
		{
			return xyz_0.Z;
		}
		return BeamPointValueCache.qV5ntb4a1ZD(element_0.Id, xyz_0, bool_22, () =>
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
						double num = (bool_22 ? (-99999) : 99999);
						bool flag = false;
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace)
							{
								bool flag2 = planarFace.FaceNormal.Z > 0.7;
								bool flag3 = planarFace.FaceNormal.Z < -0.7;
								if ((bool_22 & flag2) || (!bool_22 & flag3))
								{
									try
									{
										IntersectionResult intersectionResult = planarFace.Project(xyz_0);
										if (intersectionResult != null)
										{
											double z = intersectionResult.XYZPoint.Z;
											if (bool_22)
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
											if (bool_22)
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
			double result = ((boundingBoxXYZ != null) ? (bool_22 ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z) : xyz_0.Z);
			return result;
		});
	}

	private void LVGHNUHZQjy(Element element_0, XYZ xyz_0, XYZ xyz_1, out double double_20, out double double_21)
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

	public void gujHNLRFX4m()
	{
		if (rjUHcFxqMRN?.BeamGroups == null)
		{
			return;
		}
		foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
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
					if (structuralStirrup.UseClosedStirrup && SelectedClosedStirrupHook != null)
					{
						structuralStirrup.SelectedHook = SelectedClosedStirrupHook;
					}
					else if (!structuralStirrup.UseClosedStirrup && SelectedOpenStirrupHook != null)
					{
						structuralStirrup.SelectedHook = SelectedOpenStirrupHook;
					}
					if (SelectedOpenStirrupHook != null)
					{
						structuralStirrup.HSelectedHook = SelectedOpenStirrupHook;
					}
				}
			}
			if (SelectedOpenStirrupHook != null && beamGroup == eyfH3m19btJ)
			{
				SideBarTieSelectedHook = SelectedOpenStirrupHook;
			}
		}
	}

	private double d2tHNC6jF70(int int_14, bool bool_22)
	{
		RebarSetModel rebarSetModel = rjUHcFxqMRN.RebarSets.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.TopAdd && r.StartSupportIndex == int_14);
		if (rebarSetModel == null)
		{
			return 0.0;
		}
		if (int_14 == 0)
		{
			if (!bool_22)
			{
				return rebarSetModel.AnchorRight;
			}
			return 0.0;
		}
		if (int_14 >= rjUHcFxqMRN.Spans.Count)
		{
			if (bool_22)
			{
				return rebarSetModel.AnchorLeft;
			}
			return 0.0;
		}
		if (bool_22)
		{
			return rebarSetModel.AnchorLeft;
		}
		return rebarSetModel.AnchorRight;
	}

	private void ShvHNiEVsj2()
	{
		ObservableCollection<BeamDetailingViewModel.baeT453yqVIfaHWqkfWy> observableCollection_ = new ObservableCollection<BeamDetailingViewModel.baeT453yqVIfaHWqkfWy>(StirrupDistributionTypes.Select((rFv2RdZiEbO9PI8dsKtD d) => new BeamDetailingViewModel.baeT453yqVIfaHWqkfWy
		{
			Value = d.Value,
			DisplayName = d.DisplayName
		}));
		BeamQuickLayoutViewModel beamQuickLayoutViewModel = new BeamQuickLayoutViewModel(BarDiameters, StirrupHookTypes, observableCollection_);
		BeamDetailingSettings beamDetailingSettings = BeamConfigStorage.jFEsHpmlxjc();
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
			BeamConfigStorage.Yv9sHdac8VG(beamDetailingSettings);
		}
		beamQuickLayoutViewModel.ConfigFolderPath = text;
		beamQuickLayoutViewModel.AnchorAtBeamHeight = AnchorAtBeamHeight;
		beamQuickLayoutViewModel.TopAnchorMultiplier = TopAnchorMultiplier;
		beamQuickLayoutViewModel.BottomAnchorMultiplier = BottomAnchorMultiplier;
		beamQuickLayoutViewModel.ConcreteCover = ConcreteCover;
		beamQuickLayoutViewModel.SupportReinforcementDivisor = SupportReinforcementDivisor;
		beamQuickLayoutViewModel.MidspanReinforcementDivisor = MidspanReinforcementDivisor;
		string text2 = (string.IsNullOrEmpty(text) ? null : Path.Combine(text, "BeamQuickLayoutSettings.json"));
		if (string.IsNullOrEmpty(text2) || !File.Exists(text2))
		{
			BeamDetailingSettings p6IZMDpFR40 = BeamConfigStorage.jFEsHpmlxjc();
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickTopMainDiameter))
			{
				beamQuickLayoutViewModel.TopMainL1Diameter = p6IZMDpFR40.QuickTopMainDiameter;
			}
			beamQuickLayoutViewModel.TopMainL1Quantity = p6IZMDpFR40.QuickTopMainQuantity;
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickBottomMainDiameter))
			{
				beamQuickLayoutViewModel.BottomMainL1Diameter = p6IZMDpFR40.QuickBottomMainDiameter;
			}
			beamQuickLayoutViewModel.BottomMainL1Quantity = p6IZMDpFR40.QuickBottomMainQuantity;
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickTopAddDiameter))
			{
				beamQuickLayoutViewModel.TopAddL1Diameter = p6IZMDpFR40.QuickTopAddDiameter;
			}
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickBottomAddDiameter))
			{
				beamQuickLayoutViewModel.BottomAddL1Diameter = p6IZMDpFR40.QuickBottomAddDiameter;
			}
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickStirrupDiameter))
			{
				beamQuickLayoutViewModel.StirrupDiameter = p6IZMDpFR40.QuickStirrupDiameter;
			}
			if (!string.IsNullOrEmpty(p6IZMDpFR40.QuickStirrupHook))
			{
				beamQuickLayoutViewModel.StirrupHook = StirrupHookTypes.FirstOrDefault((RebarHookType h) => h.Name == p6IZMDpFR40.QuickStirrupHook);
			}
			beamQuickLayoutViewModel.StirrupDistribution = (StirrupDistributionType)p6IZMDpFR40.QuickStirrupDistribution;
			beamQuickLayoutViewModel.StirrupSpacingSupport = p6IZMDpFR40.QuickStirrupSpacingSupport;
			beamQuickLayoutViewModel.StirrupSpacingCenter = p6IZMDpFR40.QuickStirrupSpacingCenter;
			beamQuickLayoutViewModel.IsSmartStirrup = p6IZMDpFR40.QuickStirrupSmartMethod;
			beamQuickLayoutViewModel.SmartStirrupLimit = p6IZMDpFR40.QuickStirrupSmartLimit;
			beamQuickLayoutViewModel.SmartStirrupSpacing = p6IZMDpFR40.QuickStirrupSmartSpacing;
			beamQuickLayoutViewModel.IsLimitAddRebar = p6IZMDpFR40.QuickAddRebarLimitMethod;
			beamQuickLayoutViewModel.AddRebarLimit = p6IZMDpFR40.QuickAddRebarLimit;
			beamQuickLayoutViewModel.TopAddL1Quantity = p6IZMDpFR40.QuickTopAddQuantity;
			beamQuickLayoutViewModel.BottomAddL1Quantity = p6IZMDpFR40.QuickBottomAddQuantity;
			beamQuickLayoutViewModel.ApplyTopMain = p6IZMDpFR40.QuickApplyTopMain;
			beamQuickLayoutViewModel.ApplyBottomMain = p6IZMDpFR40.QuickApplyBottomMain;
			beamQuickLayoutViewModel.ApplyTopAdd = p6IZMDpFR40.QuickApplyTopAdd;
			beamQuickLayoutViewModel.IsTopAddL1 = p6IZMDpFR40.QuickIsTopAddL1;
			beamQuickLayoutViewModel.TopAddL1Diameter = p6IZMDpFR40.QuickTopAddL1Diameter;
			beamQuickLayoutViewModel.TopAddL1Quantity = p6IZMDpFR40.QuickTopAddL1Quantity;
			beamQuickLayoutViewModel.IsTopAddL2 = p6IZMDpFR40.QuickIsTopAddL2;
			beamQuickLayoutViewModel.TopAddL2Diameter = p6IZMDpFR40.QuickTopAddL2Diameter;
			beamQuickLayoutViewModel.TopAddL2Quantity = p6IZMDpFR40.QuickTopAddL2Quantity;
			beamQuickLayoutViewModel.ApplyBottomAdd = p6IZMDpFR40.QuickApplyBottomAdd;
			beamQuickLayoutViewModel.IsBottomAddL1 = p6IZMDpFR40.QuickIsBottomAddL1;
			beamQuickLayoutViewModel.BottomAddL1Diameter = p6IZMDpFR40.QuickBottomAddL1Diameter;
			beamQuickLayoutViewModel.BottomAddL1Quantity = p6IZMDpFR40.QuickBottomAddL1Quantity;
			beamQuickLayoutViewModel.IsBottomAddL2 = p6IZMDpFR40.QuickIsBottomAddL2;
			beamQuickLayoutViewModel.BottomAddL2Diameter = p6IZMDpFR40.QuickBottomAddL2Diameter;
			beamQuickLayoutViewModel.BottomAddL2Quantity = p6IZMDpFR40.QuickBottomAddL2Quantity;
			beamQuickLayoutViewModel.ApplyStirrup = p6IZMDpFR40.QuickApplyStirrup;
		}
		BeamQuickLayoutWindow ka5iyTsvtJt1PaYIQOW4 = new BeamQuickLayoutWindow
		{
			DataContext = beamQuickLayoutViewModel
		};
		foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
		{
			string filterCategory = "MSM";
			int count = beamGroup.Spans.Count;
			double totalLength = beamGroup.Spans.Sum((BeamSpanModel s) => s.Length);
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
				filterCategory = (flag ? "MSB" : "MSM");
			}
			else if (list.Count >= 2)
			{
				if (!list[0] && !list[1])
				{
					filterCategory = "1S2C";
				}
				else if (list[0] && list[1])
				{
					filterCategory = "1S2B";
				}
			}
			string levelName = GetLevelName(beamGroup.HostElement);
			beamQuickLayoutViewModel.BeamGroups.Add(new BeamQuickLayoutGroupItem
			{
				Name = beamGroup.Name,
				Index = beamGroup.Index,
				IsSelected = (beamGroup == eyfH3m19btJ),
				LevelName = levelName,
				TotalLength = totalLength,
				Width = beamGroup.BeamWidth,
				Height = beamGroup.BeamHeight,
				SpanCount = count,
				FilterCategory = filterCategory,
				HasRebarConfig = (HnkHNvr5JF6(beamGroup) || (beamGroup.RebarSets != null && beamGroup.RebarSets.Count > 0))
			});
		}
		beamQuickLayoutViewModel.Y8hHDWQ6eXQ();
		ka5iyTsvtJt1PaYIQOW4.ShowDialog();
		if (!beamQuickLayoutViewModel.IsConfirmed)
		{
			return;
		}
		beamQuickLayoutViewModel.ApplyBottomMain = beamQuickLayoutViewModel.ApplyTopMain;
		AnchorAtBeamHeight = beamQuickLayoutViewModel.AnchorAtBeamHeight;
		TopAnchorMultiplier = beamQuickLayoutViewModel.TopAnchorMultiplier;
		BottomAnchorMultiplier = beamQuickLayoutViewModel.BottomAnchorMultiplier;
		ConcreteCover = beamQuickLayoutViewModel.ConcreteCover;
		SupportReinforcementDivisor = beamQuickLayoutViewModel.SupportReinforcementDivisor;
		MidspanReinforcementDivisor = beamQuickLayoutViewModel.MidspanReinforcementDivisor;
		BeamDetailingSettings beamDetailingSettings2 = BeamConfigStorage.jFEsHpmlxjc();
		beamDetailingSettings2.QuickLayoutConfigFolderPath = beamQuickLayoutViewModel.ConfigFolderPath;
		beamDetailingSettings2.QuickTopMainDiameter = beamQuickLayoutViewModel.TopMainDiameter;
		beamDetailingSettings2.QuickTopMainQuantity = beamQuickLayoutViewModel.TopMainQuantity;
		beamDetailingSettings2.QuickBottomMainDiameter = beamQuickLayoutViewModel.BottomMainDiameter;
		beamDetailingSettings2.QuickBottomMainQuantity = beamQuickLayoutViewModel.BottomMainQuantity;
		beamDetailingSettings2.QuickApplyTopMain = beamQuickLayoutViewModel.ApplyTopMain;
		beamDetailingSettings2.QuickApplyBottomMain = beamQuickLayoutViewModel.ApplyBottomMain;
		beamDetailingSettings2.QuickApplyTopAdd = beamQuickLayoutViewModel.ApplyTopAdd;
		beamDetailingSettings2.QuickIsTopAddL1 = beamQuickLayoutViewModel.IsTopAddL1;
		beamDetailingSettings2.QuickTopAddL1Diameter = beamQuickLayoutViewModel.TopAddL1Diameter;
		beamDetailingSettings2.QuickTopAddL1Quantity = beamQuickLayoutViewModel.TopAddL1Quantity;
		beamDetailingSettings2.QuickIsTopAddL2 = beamQuickLayoutViewModel.IsTopAddL2;
		beamDetailingSettings2.QuickTopAddL2Diameter = beamQuickLayoutViewModel.TopAddL2Diameter;
		beamDetailingSettings2.QuickTopAddL2Quantity = beamQuickLayoutViewModel.TopAddL2Quantity;
		beamDetailingSettings2.QuickApplyBottomAdd = beamQuickLayoutViewModel.ApplyBottomAdd;
		beamDetailingSettings2.QuickIsBottomAddL1 = beamQuickLayoutViewModel.IsBottomAddL1;
		beamDetailingSettings2.QuickBottomAddL1Diameter = beamQuickLayoutViewModel.BottomAddL1Diameter;
		beamDetailingSettings2.QuickBottomAddL1Quantity = beamQuickLayoutViewModel.BottomAddL1Quantity;
		beamDetailingSettings2.QuickIsBottomAddL2 = beamQuickLayoutViewModel.IsBottomAddL2;
		beamDetailingSettings2.QuickBottomAddL2Diameter = beamQuickLayoutViewModel.BottomAddL2Diameter;
		beamDetailingSettings2.QuickBottomAddL2Quantity = beamQuickLayoutViewModel.BottomAddL2Quantity;
		beamDetailingSettings2.QuickApplyStirrup = beamQuickLayoutViewModel.ApplyStirrup;
		beamDetailingSettings2.QuickStirrupDiameter = beamQuickLayoutViewModel.StirrupDiameter;
		beamDetailingSettings2.QuickStirrupHook = beamQuickLayoutViewModel.StirrupHook?.Name;
		beamDetailingSettings2.QuickStirrupDistribution = (int)beamQuickLayoutViewModel.StirrupDistribution;
		beamDetailingSettings2.QuickStirrupSpacingSupport = beamQuickLayoutViewModel.StirrupSpacingSupport;
		beamDetailingSettings2.QuickStirrupSmartMethod = beamQuickLayoutViewModel.IsSmartStirrup;
		beamDetailingSettings2.QuickStirrupSmartLimit = beamQuickLayoutViewModel.SmartStirrupLimit;
		beamDetailingSettings2.QuickStirrupSmartSpacing = beamQuickLayoutViewModel.SmartStirrupSpacing;
		beamDetailingSettings2.QuickAddRebarLimitMethod = beamQuickLayoutViewModel.IsLimitAddRebar;
		beamDetailingSettings2.QuickAddRebarLimit = beamQuickLayoutViewModel.AddRebarLimit;
		BeamConfigStorage.Yv9sHdac8VG(beamDetailingSettings2);
		ConcreteCover = beamQuickLayoutViewModel.ConcreteCover;
		AnchorAtBeamHeight = beamQuickLayoutViewModel.AnchorAtBeamHeight;
		TopAnchorMultiplier = beamQuickLayoutViewModel.TopAnchorMultiplier;
		BottomAnchorMultiplier = beamQuickLayoutViewModel.BottomAnchorMultiplier;
		SupportReinforcementDivisor = beamQuickLayoutViewModel.SupportReinforcementDivisor;
		MidspanReinforcementDivisor = beamQuickLayoutViewModel.MidspanReinforcementDivisor;
		SaveCurrentSettings();
		List<BeamGroupModel> list2 = (from iqbkLqnvXVwPLQX6p2J4_0 in beamQuickLayoutViewModel.BeamGroups
			where iqbkLqnvXVwPLQX6p2J4_0.IsSelected
			select rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => g.Index == iqbkLqnvXVwPLQX6p2J4_0.Index) into g
			where g != null
			select g).ToList();
		if (list2.Count == 0)
		{
			System.Windows.MessageBox.Show("Vui lòng chọn ít nhất một dầm để áp dụng.", Strings.Common_Dialog_Notice);
			return;
		}
		foreach (BeamGroupModel T0GZMBLgxI5 in list2)
		{
			ApplyQuickLayoutToGroup(T0GZMBLgxI5, beamQuickLayoutViewModel);
			RecalculateAnchorsForGroup(T0GZMBLgxI5);
			SaveGroupConfig(T0GZMBLgxI5);
			BeamQuickLayoutGroupItem qbkLqnvXVwPLQX6p2J = beamQuickLayoutViewModel.BeamGroups.FirstOrDefault((BeamQuickLayoutGroupItem x) => x.Index == T0GZMBLgxI5.Index);
			if (qbkLqnvXVwPLQX6p2J != null)
			{
				qbkLqnvXVwPLQX6p2J.HasRebarConfig = true;
			}
		}
		beamQuickLayoutViewModel.Y8hHDWQ6eXQ();
		if (list2.Contains(eyfH3m19btJ))
		{
			ixbHcYJhOaI = true;
			try
			{
				if (!string.IsNullOrEmpty(beamQuickLayoutViewModel.TopMainDiameter) && int.TryParse(beamQuickLayoutViewModel.TopMainDiameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result))
				{
					TopMainDiameter = result;
				}
				TopMainQuantity = beamQuickLayoutViewModel.TopMainQuantity;
				if (!string.IsNullOrEmpty(beamQuickLayoutViewModel.BottomMainDiameter) && int.TryParse(beamQuickLayoutViewModel.BottomMainDiameter.Replace("D", "").Replace("T", "").Replace("Φ", ""), out var result2))
				{
					BottomMainDiameter = result2;
				}
				BottomMainQuantity = beamQuickLayoutViewModel.BottomMainQuantity;
			}
			finally
			{
				ixbHcYJhOaI = false;
			}
			using (StreamWriter streamWriter = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "MainRebar_Debug.log"), append: true))
			{
				streamWriter.WriteLine("=== BEFORE RefreshRebarList ===");
				streamWriter.WriteLine($"_model.RebarSets.Count = {rjUHcFxqMRN?.RebarSets?.Count ?? (-1)}");
				streamWriter.WriteLine($"_selectedGroup.RebarSets.Count = {eyfH3m19btJ?.RebarSets?.Count ?? (-1)}");
				if (rjUHcFxqMRN?.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in rjUHcFxqMRN.RebarSets)
					{
						streamWriter.WriteLine($"  Type={rebarSet.Type}, Layer={rebarSet.LayerIndex}, Dia={rebarSet.Diameter}, Qty={rebarSet.Quantity}");
					}
				}
			}
			RefreshRebarList();
			if (RebarList.Count > 0)
			{
				CurrentRebarSet = RebarList[0];
			}
			UpdateCanvas();
		}
		PopulateBeamListItems();
		if (list2.Count > 1)
		{
			System.Windows.MessageBox.Show($"Đã áp dụng bố trí nhanh cho {list2.Count} dầm được chọn.", Strings.Common_Dialog_Notice);
		}
	}

	private string OHmHNe4i5tW(BeamGroupModel beamGroupModel_1)
	{
		if (beamGroupModel_1 == null)
		{
			return "MSM";
		}
		string result = "MSM";
		int count = beamGroupModel_1.Spans.Count;
		List<bool> list = new List<bool>();
		if (beamGroupModel_1.Spans.Count > 0)
		{
			list.Add(beamGroupModel_1.Spans[0].LeftSupportHeight > 0.0);
			for (int i = 0; i < beamGroupModel_1.Spans.Count; i++)
			{
				list.Add(beamGroupModel_1.Spans[i].RightSupportHeight > 0.0);
			}
		}
		bool flag = list.All((bool b) => b);
		if (count != 1)
		{
			result = (flag ? "MSB" : "MSM");
		}
		else if (list.Count >= 2)
		{
			if (!list[0] && !list[1])
			{
				result = "1S2C";
			}
			else
			{
				result = ((!list[0] || !list[1]) ? "MSM" : "1S2B");
			}
		}
		return result;
	}

	private string GetLevelName(Element element)
	{
		if (element != null)
		{
			if (element.LevelId != ElementId.InvalidElementId && element.Document.GetElement(element.LevelId) is Level level)
			{
				return level.Name;
			}
			BuiltInParameter[] array = new BuiltInParameter[4]
			{
				BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
				BuiltInParameter.SCHEDULE_LEVEL_PARAM,
				BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM,
				BuiltInParameter.FAMILY_BASE_LEVEL_PARAM
			};
			int num = 0;
			Level level2;
			while (true)
			{
				if (num < array.Length)
				{
					BuiltInParameter parameterId = array[num];
					Parameter parameter = element.get_Parameter(parameterId);
					if (parameter != null && parameter.StorageType == StorageType.ElementId && parameter.AsElementId() != ElementId.InvalidElementId)
					{
						level2 = element.Document.GetElement(parameter.AsElementId()) as Level;
						if (level2 != null)
						{
							break;
						}
					}
					else if (parameter != null && (parameter.StorageType == StorageType.String || parameter.StorageType == StorageType.Integer))
					{
						string text = parameter.AsValueString();
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
					num++;
					continue;
				}
				return "Unknown";
			}
			return level2.Name;
		}
		return "Unknown";
	}

	private void ApplyQuickLayoutToGroup(BeamGroupModel group, BeamQuickLayoutViewModel vm)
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
			if (rebarSet.Type != BeamRebarType.TopMain || !vm.ApplyTopMain)
			{
				if (rebarSet.Type != BeamRebarType.BottomMain || !vm.ApplyBottomMain)
				{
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
							if (!vm.IsSmartStirrup || !(num > 0.0) || !(num < vm.SmartStirrupLimit))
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
						else if (rebarSet.LayerIndex != 1 || !vm.IsBottomAddL1)
						{
							if (rebarSet.LayerIndex >= 2 && vm.IsBottomAddL2)
							{
								rebarSet.Diameter = vm.BottomAddL2Diameter;
								rebarSet.Quantity = vm.BottomAddL2Quantity;
							}
						}
						else
						{
							rebarSet.Diameter = vm.BottomAddL1Diameter;
							rebarSet.Quantity = vm.BottomAddL1Quantity;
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
				else if (rebarSet.LayerIndex != 1 || !vm.IsBottomMainL1)
				{
					if (rebarSet.LayerIndex == 2 && vm.IsBottomMainL2)
					{
						rebarSet.Diameter = vm.BottomMainL2Diameter;
						rebarSet.Quantity = vm.BottomMainL2Quantity;
					}
					else if (rebarSet.LayerIndex == 3 && vm.IsBottomMainL3)
					{
						rebarSet.Diameter = vm.BottomMainL3Diameter;
						rebarSet.Quantity = vm.BottomMainL3Quantity;
					}
				}
				else
				{
					rebarSet.Diameter = vm.BottomMainL1Diameter;
					rebarSet.Quantity = vm.BottomMainL1Quantity;
				}
			}
			else if (rebarSet.LayerIndex != 1 || !vm.IsTopMainL1)
			{
				if (rebarSet.LayerIndex != 2 || !vm.IsTopMainL2)
				{
					if (rebarSet.LayerIndex == 3 && vm.IsTopMainL3)
					{
						rebarSet.Diameter = vm.TopMainL3Diameter;
						rebarSet.Quantity = vm.TopMainL3Quantity;
					}
				}
				else
				{
					rebarSet.Diameter = vm.TopMainL2Diameter;
					rebarSet.Quantity = vm.TopMainL2Quantity;
				}
			}
			else
			{
				rebarSet.Diameter = vm.TopMainL1Diameter;
				rebarSet.Quantity = vm.TopMainL1Quantity;
			}
		}
		if (vm.ApplyTopMain)
		{
			NmmHNlDb2vj(group, vm, bool_22: true);
		}
		if (vm.ApplyBottomMain)
		{
			NmmHNlDb2vj(group, vm, bool_22: false);
		}
		if (vm.ApplyTopAdd)
		{
			int[] array = new int[2] { 1, 2 };
			foreach (int qOAZMhWVxQF in array)
			{
				bool flag;
				if (((flag = qOAZMhWVxQF == 1) && (!vm.IsTopAddL1 || vm.TopAddL1Quantity <= 0)) || (!flag && (!vm.IsTopAddL2 || vm.TopAddL2Quantity <= 0)) || group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.TopAdd && r.LayerIndex == qOAZMhWVxQF))
				{
					continue;
				}
				string text = ((!flag) ? vm.TopAddL2Diameter : vm.TopAddL1Diameter);
				int quantity = ((!flag) ? vm.TopAddL2Quantity : vm.TopAddL1Quantity);
				double num3 = ((SupportReinforcementDivisor <= 0.0) ? 4.0 : SupportReinforcementDivisor);
				int num4 = group.Spans.Count + 1;
				for (int num5 = 0; num5 < num4; num5++)
				{
					bool flag2 = false;
					bool flag3 = false;
					if (num5 != 0)
					{
						if (num5 == num4 - 1)
						{
							BeamSpanModel beamSpanModel = group.Spans.Last();
							flag2 = beamSpanModel.RightSupportWidth <= ConcreteCover + 5.0;
							flag3 = !vm.IsLimitAddRebar || beamSpanModel.Length > vm.AddRebarLimit;
						}
						else
						{
							BeamSpanModel beamSpanModel2 = group.Spans[num5 - 1];
							BeamSpanModel beamSpanModel3 = group.Spans[num5];
							flag3 = !vm.IsLimitAddRebar || beamSpanModel2.Length > vm.AddRebarLimit || beamSpanModel3.Length > vm.AddRebarLimit;
						}
					}
					else
					{
						BeamSpanModel beamSpanModel4 = group.Spans[0];
						flag2 = beamSpanModel4.LeftSupportWidth <= ConcreteCover + 5.0;
						flag3 = !vm.IsLimitAddRebar || beamSpanModel4.Length > vm.AddRebarLimit;
					}
					if (flag2 || !flag3)
					{
						continue;
					}
					double num6 = 0.0;
					double num7 = 0.0;
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "DamMong_TopAdd_Debug.log");
					using (StreamWriter streamWriter = new StreamWriter(path, append: true))
					{
						streamWriter.WriteLine($"--- ApplyQuickLayoutToGroup: supIdx={num5}, numSupports={num4}, supportDivisor={num3} ---");
					}
					if (num5 == 0)
					{
						BeamSpanModel beamSpanModel5 = group.Spans[0];
						double length = beamSpanModel5.Length;
						double num8 = Math.Max(0.0, length - beamSpanModel5.LeftSupportWidth / 2.0 - beamSpanModel5.RightSupportWidth / 2.0);
						num7 = Math.Round(num8 / num3 / 50.0) * 50.0;
						using StreamWriter streamWriter2 = new StreamWriter(path, append: true);
						streamWriter2.WriteLine($"  Goi dau: rightSpanLen={length:F0} (clear={num8:F0}), LeftSupW={beamSpanModel5.LeftSupportWidth:F0}, RightSupW={beamSpanModel5.RightSupportWidth:F0}");
						streamWriter2.WriteLine($"    L/n = {length:F0}/{num3} = {length / num3:F0}, Round50 = {num7:F0}");
					}
					else if (num5 == num4 - 1)
					{
						double length2 = group.Spans[num5 - 1].Length;
						BeamSpanModel beamSpanModel6 = group.Spans[num5 - 1];
						num6 = Math.Round(Math.Max(0.0, length2 - beamSpanModel6.LeftSupportWidth / 2.0 - beamSpanModel6.RightSupportWidth / 2.0) / num3 / 50.0) * 50.0;
						using StreamWriter streamWriter3 = new StreamWriter(path, append: true);
						streamWriter3.WriteLine($"  Goi cuoi: leftSpanLen={length2:F0}, anchorLeft={num6:F0}");
					}
					else
					{
						BeamSpanModel beamSpanModel7 = group.Spans[num5 - 1];
						BeamSpanModel beamSpanModel8 = group.Spans[num5];
						double length3 = beamSpanModel7.Length;
						double length4 = beamSpanModel8.Length;
						double num9 = Math.Max(0.0, length3 - beamSpanModel7.LeftSupportWidth / 2.0 - beamSpanModel7.RightSupportWidth / 2.0);
						double num10 = Math.Max(0.0, length4 - beamSpanModel8.LeftSupportWidth / 2.0 - beamSpanModel8.RightSupportWidth / 2.0);
						num6 = Math.Round(num9 / num3 / 50.0) * 50.0;
						num7 = Math.Round(num10 / num3 / 50.0) * 50.0;
						using StreamWriter streamWriter4 = new StreamWriter(path, append: true);
						streamWriter4.WriteLine($"  Goi giua: leftSpanLen={length3:F0} (SupW: L={beamSpanModel7.LeftSupportWidth:F0}, R={beamSpanModel7.RightSupportWidth:F0})");
						streamWriter4.WriteLine($"            rightSpanLen={length4:F0} (SupW: L={beamSpanModel8.LeftSupportWidth:F0}, R={beamSpanModel8.RightSupportWidth:F0})");
						streamWriter4.WriteLine($"    anchorLeft={num6:F0}, anchorRight={num7:F0}");
					}
					group.RebarSets.Add(new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						Diameter = (text ?? "D20"),
						Quantity = quantity,
						LayerIndex = qOAZMhWVxQF,
						StartSupportIndex = num5,
						EndSupportIndex = num5,
						AnchorLeft = num6,
						AnchorRight = num7
					});
					using StreamWriter streamWriter5 = new StreamWriter(path, append: true);
					streamWriter5.WriteLine($"  => TopAdd added: AnchorLeft={num6:F0}, AnchorRight={num7:F0}");
				}
			}
		}
		if (vm.ApplyBottomAdd)
		{
			int[] array = new int[2] { 1, 2 };
			foreach (int RnfZMQ85gD7 in array)
			{
				bool flag4;
				if (((flag4 = RnfZMQ85gD7 == 1) && (!vm.IsBottomAddL1 || vm.BottomAddL1Quantity <= 0)) || (!flag4 && (!vm.IsBottomAddL2 || vm.BottomAddL2Quantity <= 0)) || group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.BottomAdd && r.LayerIndex == RnfZMQ85gD7))
				{
					continue;
				}
				string text2 = (flag4 ? vm.BottomAddL1Diameter : vm.BottomAddL2Diameter);
				int quantity2 = ((!flag4) ? vm.BottomAddL2Quantity : vm.BottomAddL1Quantity);
				double num11 = ((MidspanReinforcementDivisor <= 0.0) ? 6.0 : MidspanReinforcementDivisor);
				for (int num12 = 0; num12 < group.Spans.Count; num12++)
				{
					BeamSpanModel beamSpanModel9 = group.Spans[num12];
					double length5 = beamSpanModel9.Length;
					bool flag5 = !(beamSpanModel9.LeftSupportWidth > ConcreteCover + 5.0) || beamSpanModel9.RightSupportWidth <= ConcreteCover + 5.0;
					if (!((vm.IsLimitAddRebar && length5 <= vm.AddRebarLimit) | flag5))
					{
						double num13 = Math.Max(0.0, length5 - beamSpanModel9.LeftSupportWidth / 2.0 - beamSpanModel9.RightSupportWidth / 2.0);
						double num14 = Math.Round((num13 - 2.0 * (num13 / num11)) / 2.0 / 50.0) * 50.0;
						group.RebarSets.Add(new RebarSetModel
						{
							Type = BeamRebarType.BottomAdd,
							Diameter = (text2 ?? "D20"),
							Quantity = quantity2,
							LayerIndex = RnfZMQ85gD7,
							StartSupportIndex = num12,
							EndSupportIndex = num12 + 1,
							AnchorLeft = num14,
							AnchorRight = num14
						});
					}
				}
			}
		}
		if (vm.ApplyStirrup && !group.RebarSets.Any((RebarSetModel r) => r.Type == BeamRebarType.Stirrup))
		{
			for (int num15 = 0; num15 < group.Spans.Count; num15++)
			{
				double length6 = group.Spans[num15].Length;
				StirrupDistributionType stirrupDist = vm.StirrupDistribution;
				double spacingSupport = vm.StirrupSpacingSupport;
				double spacingCenter = vm.StirrupSpacingCenter;
				if (vm.IsSmartStirrup && length6 > 0.0 && length6 < vm.SmartStirrupLimit)
				{
					stirrupDist = StirrupDistributionType.Uniform;
					spacingSupport = vm.SmartStirrupSpacing;
					spacingCenter = vm.SmartStirrupSpacing;
				}
				group.RebarSets.Add(new RebarSetModel
				{
					Type = BeamRebarType.Stirrup,
					Diameter = (vm.StirrupDiameter ?? "D8"),
					StirrupDist = stirrupDist,
					SpacingSupport = spacingSupport,
					SpacingCenter = spacingCenter,
					StartSupportIndex = num15,
					EndSupportIndex = num15 + 1,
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
					List<int> list = (from x in vm.VerticalStirrupIndices.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
						select int.Parse(x.Trim())).ToList();
					if (list.Count > 0)
					{
						for (int num16 = 0; num16 < group.Spans.Count; num16++)
						{
							double length7 = group.Spans[num16].Length;
							StirrupDistributionType distributionType = vm.StirrupDistribution;
							double spacingSupport2 = vm.StirrupSpacingSupport;
							double spacingCenter2 = vm.StirrupSpacingCenter;
							if (vm.IsSmartStirrup && length7 > 0.0 && length7 < vm.SmartStirrupLimit)
							{
								distributionType = StirrupDistributionType.Uniform;
								spacingSupport2 = vm.SmartStirrupSpacing;
								spacingCenter2 = vm.SmartStirrupSpacing;
							}
							group.StructuralStirrupList.Add(new BeamStructuralStirrupModel
							{
								SpanIndex = num16,
								SpanName = "Nhịp " + (num16 + 1),
								Diameter = (vm.StirrupDiameter ?? "D8"),
								DistributionType = distributionType,
								SpacingSupport = spacingSupport2,
								SpacingCenter = spacingCenter2,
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
		RecalculateAnchorsForGroup(group);
		tQ4HjRnJRtK();
		WnyHje9FW3k();
	}

	private void NmmHNlDb2vj(BeamGroupModel beamGroupModel_1, BeamQuickLayoutViewModel beamQuickLayoutViewModel_0, bool bool_22)
	{
		BeamRebarType NleZMr0rEax = ((!bool_22) ? BeamRebarType.BottomMain : BeamRebarType.TopMain);
		foreach (RebarSetModel item in beamGroupModel_1.RebarSets.Where((RebarSetModel r) => r.Type == NleZMr0rEax).ToList())
		{
			beamGroupModel_1.RebarSets.Remove(item);
		}
		for (int num = 1; num <= 3; num++)
		{
			bool flag;
			string text;
			int num2;
			if (bool_22)
			{
				switch (num)
				{
				case 3:
					flag = beamQuickLayoutViewModel_0.IsTopMainL3;
					text = beamQuickLayoutViewModel_0.TopMainL3Diameter;
					num2 = beamQuickLayoutViewModel_0.TopMainL3Quantity;
					break;
				default:
					continue;
				case 2:
					flag = beamQuickLayoutViewModel_0.IsTopMainL2;
					text = beamQuickLayoutViewModel_0.TopMainL2Diameter;
					num2 = beamQuickLayoutViewModel_0.TopMainL2Quantity;
					break;
				case 1:
					flag = beamQuickLayoutViewModel_0.IsTopMainL1;
					text = beamQuickLayoutViewModel_0.TopMainL1Diameter;
					num2 = beamQuickLayoutViewModel_0.TopMainL1Quantity;
					break;
				}
			}
			else
			{
				switch (num)
				{
				default:
					continue;
				case 3:
					flag = beamQuickLayoutViewModel_0.IsBottomMainL3;
					text = beamQuickLayoutViewModel_0.BottomMainL3Diameter;
					num2 = beamQuickLayoutViewModel_0.BottomMainL3Quantity;
					break;
				case 2:
					flag = beamQuickLayoutViewModel_0.IsBottomMainL2;
					text = beamQuickLayoutViewModel_0.BottomMainL2Diameter;
					num2 = beamQuickLayoutViewModel_0.BottomMainL2Quantity;
					break;
				case 1:
					flag = beamQuickLayoutViewModel_0.IsBottomMainL1;
					text = beamQuickLayoutViewModel_0.BottomMainL1Diameter;
					num2 = beamQuickLayoutViewModel_0.BottomMainL1Quantity;
					break;
				}
			}
			if (!flag || string.IsNullOrEmpty(text) || num2 <= 0)
			{
				using (StreamWriter streamWriter = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "MainRebar_Debug.log"), append: true))
				{
					streamWriter.WriteLine($"[DamMong] Layer={num} isTop={bool_22} SKIP: isEnabled={flag}, diameter='{text}', quantity={num2}");
				}
				continue;
			}
			using (StreamWriter streamWriter2 = new StreamWriter(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "MainRebar_Debug.log"), append: true))
			{
				streamWriter2.WriteLine($"[DamMong] Layer={num} isTop={bool_22} CREATING: diameter='{text}', quantity={num2}");
			}
			int int_ = 0;
			for (int num3 = 0; num3 < beamGroupModel_1.Spans.Count; num3++)
			{
				BeamSpanModel beamSpanModel = beamGroupModel_1.Spans[num3];
				bool flag2 = false;
				if (num3 > 0)
				{
					BeamSpanModel beamSpanModel2 = beamGroupModel_1.Spans[num3 - 1];
					XYZ endPoint = beamSpanModel2.EndPoint;
					double num4 = WluHNHyCCji(beamSpanModel2.BeamElement, endPoint, bool_22);
					XYZ startPoint = beamSpanModel.StartPoint;
					if (Math.Abs(WluHNHyCCji(beamSpanModel.BeamElement, startPoint, bool_22) - num4) * 304.8 > 50.5)
					{
						flag2 = true;
					}
				}
				if (flag2)
				{
					gC2HNMr6jqB(beamGroupModel_1, int_, num3, NleZMr0rEax, text, num2, num);
					int_ = num3;
				}
			}
			gC2HNMr6jqB(beamGroupModel_1, int_, beamGroupModel_1.Spans.Count, NleZMr0rEax, text, num2, num);
		}
	}

	private void gC2HNMr6jqB(BeamGroupModel beamGroupModel_1, int int_14, int int_15, BeamRebarType beamRebarType_1, string string_24, int int_16, int int_17 = 1)
	{
		if (int_15 > int_14)
		{
			beamGroupModel_1.RebarSets.Add(new RebarSetModel
			{
				Type = beamRebarType_1,
				Diameter = string_24,
				Quantity = int_16,
				StartSupportIndex = int_14,
				EndSupportIndex = int_15,
				LayerIndex = int_17
			});
		}
	}

	private double YNFHN9Z9cIa(BeamGroupModel beamGroupModel_1, int int_14)
	{
		if (beamGroupModel_1 == null || beamGroupModel_1.Spans.Count == 0)
		{
			return 300.0;
		}
		if (int_14 == 0)
		{
			return beamGroupModel_1.Spans[0].LeftSupportWidth;
		}
		int num = int_14 - 1;
		if (num < 0 || num >= beamGroupModel_1.Spans.Count)
		{
			return beamGroupModel_1.Spans.Last().RightSupportWidth;
		}
		return beamGroupModel_1.Spans[num].RightSupportWidth;
	}

	private void SaveGroupConfig(BeamGroupModel group, bool isCurrentActive = false)
	{
		if (group == null || group.HostElement == null)
		{
			return;
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamConfig_Debug.txt");
		File.AppendAllText(path, $"{DateTime.Now:HH:mm:ss} SaveGroupConfig: {group.Name}, RebarCount={group.RebarSets?.Count ?? 0}, Folder={ConfigFolderPath}\n");
		File.AppendAllText(path, $"{DateTime.Now:HH:mm:ss} -> SaveGroupConfig started\n");
		try
		{
			BeamConfigStorage.BeamConfigData beamConfigData = new BeamConfigStorage.BeamConfigData
			{
				BeamMark = group.Name,
				SpanCount = group.Spans.Count,
				Spans = group.Spans.Select((BeamSpanModel s) => new BeamConfigStorage.SpanConfigData
				{
					Index = s.Index,
					Length = s.Length,
					Width = s.Width,
					Height = s.Height,
					LeftSupportWidth = s.LeftSupportWidth,
					RightSupportWidth = s.RightSupportWidth,
					LeftSupportHeight = s.LeftSupportHeight,
					RightSupportHeight = s.RightSupportHeight,
					X1 = ((s.StartPoint != null) ? (s.StartPoint.X * 0.3048) : 0.0),
					Y1 = ((s.StartPoint != null) ? (s.StartPoint.Y * 0.3048) : 0.0),
					X2 = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.X * 0.3048)),
					Y2 = ((s.EndPoint == null) ? 0.0 : (s.EndPoint.Y * 0.3048))
				}).ToList(),
				RebarSets = group.RebarSets.ToList(),
				StructuralStirrups = group.StructuralStirrupList.ToList(),
				SecondaryBeams = ((group.SecondaryBeams != null) ? new List<SecondaryBeamInfo>(group.SecondaryBeams) : new List<SecondaryBeamInfo>()),
				MergedSupportParams = ((group.MergedSupportParams != null) ? new List<double>(group.MergedSupportParams) : new List<double>())
			};
			int num = group.RebarSets?.Where((RebarSetModel x) => x.Type == BeamRebarType.SideBar).Select((RebarSetModel x) => x.LayerIndex).DefaultIfEmpty(0)
				.Max() ?? 0;
			RebarSetModel rebarSetModel = group.RebarSets?.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.SideBar);
			bool num2 = isCurrentActive || group == eyfH3m19btJ;
			BeamConfigStorage.BeamConfigData beamConfigData2 = BeamConfigStorage.mAhsUH2nhSo(group.HostElement.UniqueId, group.Name, group.Spans?.Select((BeamSpanModel s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
			object obj;
			if (num2)
			{
				beamConfigData.SideBarMinHeight = SideBarMinHeight;
				beamConfigData.SideBarDiameter = SideBarDiameter;
				beamConfigData.SideBarLayers = ((SideBarLayers <= 0) ? num : SideBarLayers);
				beamConfigData.SideBarAnchor = SideBarAnchor;
				beamConfigData.SideBarContinuous = SideBarContinuous;
				beamConfigData.SideBarTieDiameter = SideBarTieDiameter;
				beamConfigData.SideBarTieSpacing = SideBarTieSpacing;
				RebarHookType sideBarTieSelectedHook = SideBarTieSelectedHook;
				if (sideBarTieSelectedHook == null)
				{
					obj = null;
				}
				else
				{
					obj = sideBarTieSelectedHook.Name;
					if (obj != null)
					{
						goto IL_02c4;
					}
				}
				obj = "";
				goto IL_02c4;
			}
			if (beamConfigData2 != null)
			{
				beamConfigData.SideBarMinHeight = beamConfigData2.SideBarMinHeight;
				beamConfigData.SideBarDiameter = beamConfigData2.SideBarDiameter;
				beamConfigData.SideBarLayers = ((beamConfigData2.SideBarLayers <= 0) ? num : beamConfigData2.SideBarLayers);
				beamConfigData.SideBarAnchor = beamConfigData2.SideBarAnchor;
				beamConfigData.SideBarContinuous = beamConfigData2.SideBarContinuous;
				beamConfigData.SideBarTieDiameter = beamConfigData2.SideBarTieDiameter;
				beamConfigData.SideBarTieSpacing = beamConfigData2.SideBarTieSpacing;
				beamConfigData.SideBarTieSelectedHook = beamConfigData2.SideBarTieSelectedHook;
			}
			else
			{
				beamConfigData.SideBarMinHeight = 450.0;
				beamConfigData.SideBarDiameter = 12;
				beamConfigData.SideBarLayers = num;
				beamConfigData.SideBarAnchor = 200.0;
				beamConfigData.SideBarContinuous = true;
				beamConfigData.SideBarTieDiameter = "D8";
				beamConfigData.SideBarTieSpacing = 300.0;
				beamConfigData.SideBarTieSelectedHook = "";
			}
			goto IL_02c9;
			IL_02c9:
			if (rebarSetModel != null)
			{
				if (beamConfigData.SideBarAnchor <= 0.0 && !(rebarSetModel.AnchorLeft <= 0.0))
				{
					beamConfigData.SideBarAnchor = rebarSetModel.AnchorLeft;
				}
				if (beamConfigData.SideBarDiameter <= 0 && int.TryParse(rebarSetModel.Diameter.Replace("D", "").Replace("T", "").Replace("F", "")
					.Replace("d", ""), out var result))
				{
					beamConfigData.SideBarDiameter = result;
				}
			}
			BeamConfigStorage.MtTsUssYJ8M(group.HostElement.UniqueId, beamConfigData);
			return;
			IL_02c4:
			beamConfigData.SideBarTieSelectedHook = (string)obj;
			goto IL_02c9;
		}
		catch (Exception)
		{
		}
	}

	private string xWpHNxtCRRr(string string_24)
	{
		if (string.IsNullOrEmpty(string_24))
		{
			return "Beam";
		}
		List<string> values = (from p in string_24.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
			select Regex.Replace(p.Trim(), "\\.\\d+$", "")).Distinct().ToList();
		string text = string.Join(", ", values);
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		foreach (char c in invalidFileNameChars)
		{
			text = text.Replace(c.ToString(), "");
		}
		return text.Trim();
	}

	private void iyBHNmFy2lf(BeamGroupModel beamGroupModel_1)
	{
		if (beamGroupModel_1 == null || string.IsNullOrEmpty(ConfigFolderPath))
		{
			return;
		}
		try
		{
			try
			{
				string[] files = Directory.GetFiles(ConfigFolderPath, "*" + beamGroupModel_1.HostElement.UniqueId + "*");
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
			string text = xWpHNxtCRRr(beamGroupModel_1.Name);
			string path2 = ((string.IsNullOrEmpty(text) || string.Equals(text, "Beam", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "Group", StringComparison.OrdinalIgnoreCase)) ? (text + "_" + beamGroupModel_1.HostElement.UniqueId + ".dmcfg") : (text + ".dmcfg"));
			string path3 = Path.Combine(ConfigFolderPath, path2);
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			if (beamGroupModel_1.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in beamGroupModel_1.RebarSets)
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
			if (beamGroupModel_1.StructuralStirrupList != null)
			{
				using IEnumerator<BeamStructuralStirrupModel> enumerator2 = beamGroupModel_1.StructuralStirrupList.GetEnumerator();
				Dictionary<string, object> dictionary;
				object obj4;
				for (; enumerator2.MoveNext(); dictionary["HSelectedHook"] = obj4, list2.Add(dictionary))
				{
					BeamStructuralStirrupModel current2 = enumerator2.Current;
					List<Tuple<int, int>> definedPairs = current2.DefinedPairs;
					object obj2;
					if (definedPairs == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
						if (obj2 != null)
						{
							goto IL_02ac;
						}
					}
					obj2 = new List<int[]>();
					goto IL_02ac;
					IL_040b:
					object obj3;
					dictionary["SelectedHook"] = obj3;
					RebarHookType hSelectedHook = current2.HSelectedHook;
					if (hSelectedHook == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = hSelectedHook.Name;
						if (obj4 != null)
						{
							continue;
						}
					}
					obj4 = current2.HSelectedHookName ?? "";
					continue;
					IL_02ac:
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
						["HDiameter"] = current2.HDiameter ?? "D8",
						["HSpacing"] = current2.HSpacing,
						["UseClosedStirrup"] = current2.UseClosedStirrup,
						["VerticalIndicesString"] = current2.VerticalIndicesString ?? "",
						["HorizontalIndicesString"] = current2.HorizontalIndicesString ?? ""
					};
					RebarHookType selectedHook = current2.SelectedHook;
					if (selectedHook != null)
					{
						obj3 = selectedHook.Name;
						if (obj3 != null)
						{
							goto IL_040b;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = current2.SelectedHookName ?? "";
					goto IL_040b;
				}
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["BeamMark"] = beamGroupModel_1.Name ?? "",
				["SpanCount"] = beamGroupModel_1.Spans?.Count ?? 0,
				["BeamWidth"] = beamGroupModel_1.BeamWidth,
				["BeamHeight"] = beamGroupModel_1.BeamHeight,
				["Cover"] = beamGroupModel_1.Cover,
				["RebarSets"] = list,
				["StructuralStirrups"] = list2,
				["SecondaryBeams"] = beamGroupModel_1.SecondaryBeams?.Select((SecondaryBeamInfo s) => new { s.CenterParam, s.Width, s.Height, s.Mark }).ToList(),
				["MergedSupportParams"] = beamGroupModel_1.MergedSupportParams,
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

	private bool GlhHNjX6QHf(BeamGroupModel beamGroupModel_1)
	{
		if (beamGroupModel_1 == null || beamGroupModel_1.HostElement == null)
		{
			return false;
		}
		try
		{
			BeamConfigStorage.BeamConfigData WSPZM0PCl4x = BeamConfigStorage.mAhsUH2nhSo(beamGroupModel_1.HostElement.UniqueId, beamGroupModel_1.Name, beamGroupModel_1.Spans?.Select((BeamSpanModel s) => s.Mark).Where((string m) => !string.IsNullOrEmpty(m)));
			if (WSPZM0PCl4x != null)
			{
				bool flag = false;
				if (WSPZM0PCl4x.MergedSupportParams != null)
				{
					foreach (double mergedSupportParam in WSPZM0PCl4x.MergedSupportParams)
					{
						if (!beamGroupModel_1.MergedSupportParams.Contains(mergedSupportParam))
						{
							beamGroupModel_1.MergedSupportParams.Add(mergedSupportParam);
						}
						double num = 0.0;
						int num2 = -1;
						for (int num3 = 0; num3 < beamGroupModel_1.Spans.Count; num3++)
						{
							num += beamGroupModel_1.Spans[num3].Length / 304.8;
							if (!(Math.Abs(num - mergedSupportParam) >= 0.5))
							{
								num2 = num3 + 1;
								break;
							}
						}
						if (num2 > 0 && num2 < beamGroupModel_1.Spans.Count)
						{
							BeamSpanModel beamSpanModel = beamGroupModel_1.Spans[num2 - 1];
							BeamSpanModel beamSpanModel2 = beamGroupModel_1.Spans[num2];
							beamSpanModel.EndPoint = beamSpanModel2.EndPoint;
							beamSpanModel.Length = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).GetLength() * 304.8;
							beamSpanModel.RightSupportWidth = beamSpanModel2.RightSupportWidth;
							beamSpanModel.RightSupportHeight = beamSpanModel2.RightSupportHeight;
							beamGroupModel_1.Spans.RemoveAt(num2);
							flag = true;
						}
					}
				}
				if (WSPZM0PCl4x.SecondaryBeams != null)
				{
					foreach (SecondaryBeamInfo H0BZMfZiQJA in WSPZM0PCl4x.SecondaryBeams)
					{
						if (beamGroupModel_1.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - H0BZMfZiQJA.CenterParam) < 0.1))
						{
							continue;
						}
						double num4 = 0.0;
						int num5 = -1;
						for (int num6 = 0; num6 < beamGroupModel_1.Spans.Count; num6++)
						{
							num4 += beamGroupModel_1.Spans[num6].Length / 304.8;
							if (!(Math.Abs(num4 - H0BZMfZiQJA.CenterParam) >= 0.5))
							{
								num5 = num6 + 1;
								break;
							}
						}
						if (num5 > 0 && num5 < beamGroupModel_1.Spans.Count)
						{
							beamGroupModel_1.SecondaryBeams.Add(H0BZMfZiQJA);
							BeamSpanModel beamSpanModel3 = beamGroupModel_1.Spans[num5 - 1];
							BeamSpanModel beamSpanModel4 = beamGroupModel_1.Spans[num5];
							beamSpanModel3.EndPoint = beamSpanModel4.EndPoint;
							beamSpanModel3.Length = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).GetLength() * 304.8;
							beamSpanModel3.RightSupportWidth = beamSpanModel4.RightSupportWidth;
							beamSpanModel3.RightSupportHeight = beamSpanModel4.RightSupportHeight;
							beamGroupModel_1.Spans.RemoveAt(num5);
							flag = true;
						}
					}
				}
				if (flag)
				{
					for (int num7 = 0; num7 < beamGroupModel_1.Spans.Count; num7++)
					{
						beamGroupModel_1.Spans[num7].Index = num7;
					}
					beamGroupModel_1.SupportLabels.Clear();
					for (int num8 = 0; num8 <= beamGroupModel_1.Spans.Count; num8++)
					{
						beamGroupModel_1.SupportLabels.Add((num8 + 1).ToString());
					}
				}
				beamGroupModel_1.RebarSets.Clear();
				if (WSPZM0PCl4x.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in WSPZM0PCl4x.RebarSets)
					{
						beamGroupModel_1.RebarSets.Add(rebarSet);
					}
				}
				beamGroupModel_1.StructuralStirrupList.Clear();
				if (WSPZM0PCl4x.StructuralStirrups != null)
				{
					foreach (BeamStructuralStirrupModel ancZMWj0DBM in WSPZM0PCl4x.StructuralStirrups)
					{
						if (ancZMWj0DBM.SelectedHook == null && !string.IsNullOrEmpty(ancZMWj0DBM.SelectedHookName))
						{
							ancZMWj0DBM.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ancZMWj0DBM.SelectedHookName);
						}
						if (ancZMWj0DBM.SelectedHook == null)
						{
							ancZMWj0DBM.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
						}
						if (ancZMWj0DBM.HSelectedHook == null && !string.IsNullOrEmpty(ancZMWj0DBM.HSelectedHookName))
						{
							ancZMWj0DBM.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ancZMWj0DBM.HSelectedHookName) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ancZMWj0DBM.HSelectedHookName);
						}
						if (ancZMWj0DBM.HSelectedHook == null)
						{
							ancZMWj0DBM.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault() ?? AllHookTypes.FirstOrDefault();
						}
						beamGroupModel_1.StructuralStirrupList.Add(ancZMWj0DBM);
					}
				}
				if (beamGroupModel_1 == eyfH3m19btJ)
				{
					SideBarMinHeight = ((WSPZM0PCl4x.SideBarMinHeight <= 0.0) ? 450.0 : WSPZM0PCl4x.SideBarMinHeight);
					SideBarDiameter = ((WSPZM0PCl4x.SideBarDiameter <= 0) ? 12 : WSPZM0PCl4x.SideBarDiameter);
					SideBarLayers = ((WSPZM0PCl4x.SideBarLayers >= 0) ? WSPZM0PCl4x.SideBarLayers : 0);
					SideBarAnchor = ((WSPZM0PCl4x.SideBarAnchor <= 0.0) ? 200.0 : WSPZM0PCl4x.SideBarAnchor);
					SideBarContinuous = WSPZM0PCl4x.SideBarContinuous;
					SideBarTieDiameter = ((!string.IsNullOrEmpty(WSPZM0PCl4x.SideBarTieDiameter)) ? WSPZM0PCl4x.SideBarTieDiameter : "D8");
					SideBarTieSpacing = ((WSPZM0PCl4x.SideBarTieSpacing <= 0.0) ? 300.0 : WSPZM0PCl4x.SideBarTieSpacing);
					if (!string.IsNullOrEmpty(WSPZM0PCl4x.SideBarTieSelectedHook))
					{
						RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == WSPZM0PCl4x.SideBarTieSelectedHook);
						if (rebarHookType != null)
						{
							SideBarTieSelectedHook = rebarHookType;
						}
					}
					else
					{
						SideBarTieSelectedHook = StirrupHookTypes.FirstOrDefault();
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

	private void BH0HNNU0FqX()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục chứa file cấu hình thép dầm";
		folderBrowserDialog.ShowNewFolderButton = true;
		if (!string.IsNullOrEmpty(uxPHZjhdqBf) && Directory.Exists(uxPHZjhdqBf))
		{
			folderBrowserDialog.SelectedPath = uxPHZjhdqBf;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			jJXHNcO8gG4();
		}
	}

	private void jJXHNcO8gG4()
	{
		if (rjUHcFxqMRN?.BeamGroups == null)
		{
			return;
		}
		BeamConfigStorage.InMemoryConfigs.Clear();
		foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
		{
			beamGroup.RebarSets?.Clear();
			beamGroup.StructuralStirrupList?.Clear();
			beamGroup.MergedSupportParams?.Clear();
			beamGroup.SecondaryBeams?.Clear();
		}
		if (string.IsNullOrEmpty(ConfigFolderPath))
		{
			return;
		}
		int num = 0;
		foreach (BeamGroupModel beamGroup2 in rjUHcFxqMRN.BeamGroups)
		{
			if (TryLoadFromConfigFolder(beamGroup2))
			{
				num++;
			}
		}
		if (eyfH3m19btJ != null)
		{
			rjUHcFxqMRN.RebarSets = eyfH3m19btJ.RebarSets;
			rjUHcFxqMRN.StructuralStirrupList = eyfH3m19btJ.StructuralStirrupList;
			RefreshRebarList();
			UpdateCanvas();
		}
		PopulateBeamListItems();
	}

	private void ELcHNTP64nL()
	{
		if (rjUHcFxqMRN == null || rjUHcFxqMRN.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count == 0)
		{
			System.Windows.MessageBox.Show("Khong co dam nao trong danh sach.", Strings.Common_Dialog_Notice);
			return;
		}
		HashSet<int> q9YZM5xGMdC = new HashSet<int>();
		if (BeamListItems != null)
		{
			foreach (BeamGroupTreeItem beamListItem in BeamListItems)
			{
				if (beamListItem.ItemType == BeamListItemType.Group && beamListItem.IsChecked)
				{
					q9YZM5xGMdC.Add(beamListItem.GroupIndex);
				}
			}
		}
		List<BeamGroupModel> list = rjUHcFxqMRN.BeamGroups.Where((BeamGroupModel g) => q9YZM5xGMdC.Contains(g.Index)).ToList();
		string text = eyfH3m19btJ?.LevelName;
		if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "Unknown", StringComparison.OrdinalIgnoreCase))
		{
			goto IL_0043;
		}
		BeamGroupModel? beamGroupModel = rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => !string.IsNullOrWhiteSpace(g.LevelName) && !string.Equals(g.LevelName, "Unknown", StringComparison.OrdinalIgnoreCase));
		object obj;
		if (beamGroupModel != null)
		{
			obj = beamGroupModel.LevelName;
			if (obj != null)
			{
				goto IL_0138;
			}
		}
		else
		{
			obj = null;
		}
		obj = "Unknown";
		goto IL_0138;
		IL_0138:
		text = (string)obj;
		goto IL_0043;
		IL_0043:
		BeamRebarClearWindow ow1GSVsGOybZpEPYIUv5 = new BeamRebarClearWindow(eyfH3m19btJ, rjUHcFxqMRN.BeamGroups.ToList(), list, text);
		if (ow1GSVsGOybZpEPYIUv5.ShowDialog() == true && ow1GSVsGOybZpEPYIUv5.Result != null)
		{
			fepHN3Ag9yY(ow1GSVsGOybZpEPYIUv5.Result, list, text);
		}
	}

	private void fepHN3Ag9yY(BeamRebarClearOptions beamRebarClearOptions_0, List<BeamGroupModel> list_5, string string_24)
	{
		if (beamRebarClearOptions_0 == null)
		{
			return;
		}
		List<BeamGroupModel> list = new List<BeamGroupModel>();
		switch (beamRebarClearOptions_0.Scope)
		{
		case ClearScope.AllBeams:
			list.AddRange(rjUHcFxqMRN.BeamGroups);
			break;
		case ClearScope.CurrentBeam:
			if (eyfH3m19btJ != null)
			{
				list.Add(eyfH3m19btJ);
			}
			break;
		case ClearScope.CheckedInTree:
			if (list_5 != null)
			{
				list.AddRange(list_5);
			}
			break;
		case ClearScope.CurrentStory:
			list.AddRange(rjUHcFxqMRN.BeamGroups.Where((BeamGroupModel g) => string.Equals(g.LevelName, string_24, StringComparison.OrdinalIgnoreCase)));
			break;
		}
		if (list.Count != 0)
		{
			int num = 0;
			int num2 = 0;
			foreach (BeamGroupModel item in list)
			{
				if (beamRebarClearOptions_0.ClearRebar)
				{
					item.RebarSets?.Clear();
					item.StructuralStirrupList?.Clear();
					if (item == eyfH3m19btJ)
					{
						rjUHcFxqMRN.RebarSets?.Clear();
						rjUHcFxqMRN.StructuralStirrupList?.Clear();
					}
				}
				if (beamRebarClearOptions_0.ResetGeometry)
				{
					item.SecondaryBeams?.Clear();
					item.MergedSupportParams?.Clear();
					if (item.Spans != null)
					{
						foreach (BeamSpanModel span in item.Spans)
						{
							span.AdditionalBeamElements?.Clear();
							span.VirtualSupports?.Clear();
						}
					}
				}
				string text = HrDHjmTiX1p(item);
				if (!string.IsNullOrEmpty(text))
				{
					BeamConfigStorage.InMemoryConfigs.Remove(text);
					if (item.Spans != null)
					{
						foreach (BeamSpanModel span2 in item.Spans)
						{
							if (span2.BeamElement != null)
							{
								BeamConfigStorage.InMemoryConfigs.Remove(span2.BeamElement.UniqueId);
							}
						}
					}
				}
				if (!beamRebarClearOptions_0.ClearDiskFiles || string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
				{
					continue;
				}
				try
				{
					string text2 = xWpHNxtCRRr(item.Name);
					string[] array = new string[6]
					{
						Path.Combine(ConfigFolderPath, text2 + ".dmcfg"),
						Path.Combine(ConfigFolderPath, item.Name + ".dmcfg"),
						Path.Combine(ConfigFolderPath, item.Name?.Replace(",", "_").Replace(" ", "_") + ".dmcfg"),
						Path.Combine(ConfigFolderPath, text2 + ".beamcfg"),
						Path.Combine(ConfigFolderPath, item.Name + ".beamcfg"),
						Path.Combine(ConfigFolderPath, item.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
					};
					foreach (string path in array)
					{
						if (File.Exists(path))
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
					if (item.HostElement == null)
					{
						continue;
					}
					array = Directory.GetFiles(ConfigFolderPath, "*" + item.HostElement.UniqueId + "*");
					foreach (string path2 in array)
					{
						try
						{
							File.Delete(path2);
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
			if (beamRebarClearOptions_0.ClearExtensibleStorage)
			{
				List<Element> list2 = new List<Element>();
				foreach (BeamGroupModel item2 in list)
				{
					List<BeamSpanModel> spans = item2.Spans;
					object obj4;
					if (spans != null)
					{
						obj4 = (from s in spans
							select s.BeamElement into e
							where e?.IsValidObject ?? false
							select e).ToList();
						if (obj4 != null)
						{
							goto IL_0523;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = new List<Element>();
					goto IL_0523;
					IL_0523:
					List<Element> list3 = (List<Element>)obj4;
					if (list3.Count == 0 && item2.HostElement != null && item2.HostElement.IsValidObject)
					{
						list3.Add(item2.HostElement);
					}
					foreach (Element item3 in list3)
					{
						if (!list2.Contains(item3))
						{
							list2.Add(item3);
						}
					}
				}
				if (list2.Count > 0 && f8jHckO8U54 != null)
				{
					try
					{
						using (Transaction transaction = new Transaction(f8jHckO8U54, "Clear Beam Rebar Storage"))
						{
							transaction.Start();
							BeamRebarElementStorage.E8ReTRiHTdy(f8jHckO8U54, list2);
							transaction.Commit();
						}
						num2 = list2.Count;
					}
					catch (Exception)
					{
					}
				}
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
			string text3 = $"Da thuc hien xoa cho {list.Count} dam.";
			if (beamRebarClearOptions_0.ClearDiskFiles && num > 0)
			{
				text3 += $"\n- Da xoa {num} file cau hinh.";
			}
			if (beamRebarClearOptions_0.ClearExtensibleStorage && num2 > 0)
			{
				text3 += $"\n- Da lam sach Extensible Storage tren {num2} doi tuong Revit.";
			}
			System.Windows.MessageBox.Show(text3, Strings.Common_Dialog_Notice);
		}
		else
		{
			System.Windows.MessageBox.Show("Khong co dam nao thoa man pham vi da chon de xoa.", Strings.Common_Dialog_Notice);
		}
	}

	private void DYEHNZUE5Sv()
	{
		if (eyfH3m19btJ == null)
		{
			System.Windows.MessageBox.Show("Chưa chọn dầm nào.", Strings.Common_Dialog_Notice);
		}
		else
		{
			if (System.Windows.MessageBox.Show("Bạn có chắc muốn xoá cấu hình thép cho dầm " + eyfH3m19btJ.Name + "?", Strings.Common_Msg_ConfirmDeleteText, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			eyfH3m19btJ.RebarSets.Clear();
			eyfH3m19btJ.StructuralStirrupList.Clear();
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				try
				{
					string text = xWpHNxtCRRr(eyfH3m19btJ.Name);
					string[] array = new string[6]
					{
						Path.Combine(ConfigFolderPath, text + ".dmcfg"),
						Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name + ".dmcfg"),
						Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name?.Replace(",", "_").Replace(" ", "_") + ".dmcfg"),
						Path.Combine(ConfigFolderPath, text + ".beamcfg"),
						Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name + ".beamcfg"),
						Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
					};
					foreach (string path in array)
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
			}
			RefreshRebarList();
			UpdateCanvas();
			PopulateBeamListItems();
		}
	}

	private void RCnHNP3JFdh()
	{
		if (rjUHcFxqMRN.BeamGroups.Count != 0)
		{
			if (System.Windows.MessageBox.Show($"Bạn có chắc muốn xoá cấu hình thép cho TẤT CẢ {rjUHcFxqMRN.BeamGroups.Count} dầm?", Strings.Common_Msg_ConfirmDeleteText, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
			{
				beamGroup.RebarSets.Clear();
				beamGroup.StructuralStirrupList.Clear();
			}
			int num = 0;
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				try
				{
					string[] array = Directory.GetFiles(ConfigFolderPath, "*.dmcfg").Concat(Directory.GetFiles(ConfigFolderPath, "*.beamcfg")).ToArray();
					foreach (string path in array)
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
			string text = $"Da xoa cau hinh cho {rjUHcFxqMRN.BeamGroups.Count} dam.";
			if (num > 0)
			{
				text += $"\nDa xoa {num} file cau hinh (.dmcfg / .beamcfg).";
			}
			System.Windows.MessageBox.Show(text, "Thong bao");
		}
		else
		{
			System.Windows.MessageBox.Show("Không có dầm nào trong danh sách.", Strings.Common_Dialog_Notice);
		}
	}

	private void sKMHNRwh0A6()
	{
		if (eyfH3m19btJ != null)
		{
			if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
			{
				System.Windows.MessageBox.Show("Chua chon thu muc cau hinh.", "Thong bao");
				return;
			}
			string text = xWpHNxtCRRr(eyfH3m19btJ.Name);
			string text2 = new string[6]
			{
				Path.Combine(ConfigFolderPath, text + ".dmcfg"),
				Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name + ".dmcfg"),
				Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name?.Replace(",", "_").Replace(" ", "_") + ".dmcfg"),
				Path.Combine(ConfigFolderPath, text + ".beamcfg"),
				Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name + ".beamcfg"),
				Path.Combine(ConfigFolderPath, eyfH3m19btJ.Name?.Replace(",", "_").Replace(" ", "_") + ".beamcfg")
			}.FirstOrDefault((string f) => File.Exists(f));
			if (text2 != null)
			{
				if (System.Windows.MessageBox.Show("Ban co chac muon xoa file cau hinh:\n" + Path.GetFileName(text2) + "?", "Xac nhan xoa file", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					try
					{
						File.Delete(text2);
						eyfH3m19btJ.RebarSets.Clear();
						eyfH3m19btJ.StructuralStirrupList.Clear();
						RefreshRebarList();
						UpdateCanvas();
						PopulateBeamListItems();
						System.Windows.MessageBox.Show("Da xoa file: " + Path.GetFileName(text2), "Thong bao");
					}
					catch (Exception ex)
					{
						System.Windows.MessageBox.Show("Loi xoa file: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
					}
				}
			}
			else
			{
				System.Windows.MessageBox.Show("Khong tim thay file cau hinh cho dam " + eyfH3m19btJ.Name + ".", "Thong bao");
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Chua chon dam nao.", "Thong bao");
		}
	}

	private void mbyHNJBcX6J()
	{
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			string[] array = Directory.GetFiles(ConfigFolderPath, "*.dmcfg").Concat(Directory.GetFiles(ConfigFolderPath, "*.beamcfg")).ToArray();
			if (array.Length == 0)
			{
				System.Windows.MessageBox.Show("Khong co file cau hinh (.dmcfg / .beamcfg) nao trong thu muc.", "Thong bao");
			}
			else
			{
				if (System.Windows.MessageBox.Show($"Ban co chac muon xoa TAT CA {array.Length} file cau hinh trong thu muc?\n{ConfigFolderPath}", "Xac nhan xoa TAT CA file", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
				{
					return;
				}
				int num = 0;
				int num2 = 0;
				string[] array2 = array;
				foreach (string path in array2)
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
				foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
				{
					beamGroup.RebarSets.Clear();
					beamGroup.StructuralStirrupList.Clear();
				}
				RefreshRebarList();
				UpdateCanvas();
				PopulateBeamListItems();
				string text = $"Da xoa {num} file cau hinh.";
				if (num2 > 0)
				{
					text += $"\n{num2} file khong xoa duoc.";
				}
				System.Windows.MessageBox.Show(text, "Thong bao");
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Chua chon thu muc cau hinh.", "Thong bao");
		}
	}

	private void RL3HND6cTtr()
	{
		if (eyfH3m19btJ == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(ConfigFolderPath))
		{
			BH0HNNU0FqX();
			if (string.IsNullOrEmpty(ConfigFolderPath))
			{
				return;
			}
		}
		try
		{
			string name = eyfH3m19btJ.Name;
			object obj;
			if (name == null)
			{
				obj = null;
			}
			else
			{
				obj = name.Replace(",", "_").Replace(" ", "_");
				if (obj != null)
				{
					goto IL_0036;
				}
			}
			obj = "Beam";
			goto IL_0036;
			IL_0036:
			string path = (string?)obj + ".dmcfg";
			string text = Path.Combine(ConfigFolderPath, path);
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			if (eyfH3m19btJ.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in eyfH3m19btJ.RebarSets)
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
			if (eyfH3m19btJ.StructuralStirrupList != null)
			{
				using IEnumerator<BeamStructuralStirrupModel> enumerator2 = eyfH3m19btJ.StructuralStirrupList.GetEnumerator();
				Dictionary<string, object> dictionary;
				object obj4;
				for (; enumerator2.MoveNext(); dictionary["HSelectedHook"] = obj4, list2.Add(dictionary))
				{
					BeamStructuralStirrupModel current2 = enumerator2.Current;
					List<Tuple<int, int>> definedPairs = current2.DefinedPairs;
					object obj2;
					if (definedPairs != null)
					{
						obj2 = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
						if (obj2 != null)
						{
							goto IL_0393;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = new List<int[]>();
					goto IL_0393;
					IL_04eb:
					object obj3;
					dictionary["SelectedHook"] = obj3;
					RebarHookType hSelectedHook = current2.HSelectedHook;
					if (hSelectedHook == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = hSelectedHook.Name;
						if (obj4 != null)
						{
							continue;
						}
					}
					obj4 = current2.HSelectedHookName ?? "";
					continue;
					IL_0393:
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
						["HDiameter"] = current2.HDiameter ?? "D8",
						["HSpacing"] = current2.HSpacing,
						["UseClosedStirrup"] = current2.UseClosedStirrup,
						["VerticalIndicesString"] = current2.VerticalIndicesString ?? "",
						["HorizontalIndicesString"] = current2.HorizontalIndicesString ?? ""
					};
					RebarHookType selectedHook = current2.SelectedHook;
					if (selectedHook == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = selectedHook.Name;
						if (obj3 != null)
						{
							goto IL_04eb;
						}
					}
					obj3 = current2.SelectedHookName ?? "";
					goto IL_04eb;
				}
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["BeamMark"] = eyfH3m19btJ.Name ?? "",
				["SpanCount"] = eyfH3m19btJ.Spans?.Count ?? 0,
				["BeamWidth"] = eyfH3m19btJ.BeamWidth,
				["BeamHeight"] = eyfH3m19btJ.BeamHeight,
				["Cover"] = rjUHcFxqMRN?.Cover ?? 25.0,
				["RebarSets"] = list,
				["StructuralStirrups"] = list2,
				["SecondaryBeams"] = eyfH3m19btJ.SecondaryBeams?.Select((SecondaryBeamInfo s) => new { s.CenterParam, s.Width, s.Height, s.Mark }).ToList(),
				["MergedSupportParams"] = eyfH3m19btJ.MergedSupportParams
			});
			File.WriteAllText(text, contents);
			System.Windows.MessageBox.Show("Đã lưu:\n" + text, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void e0EHNbXlipB()
	{
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count == 0)
		{
			return;
		}
		if (string.IsNullOrEmpty(ConfigFolderPath))
		{
			BH0HNNU0FqX();
			if (string.IsNullOrEmpty(ConfigFolderPath))
			{
				return;
			}
		}
		try
		{
			foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
			{
				SaveGroupConfig(beamGroup);
			}
			System.Windows.MessageBox.Show($"Đã lưu cấu hình cho {rjUHcFxqMRN.BeamGroups.Count} nhóm dầm vào thư mục dự án.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private bool HnkHNvr5JF6(BeamGroupModel beamGroupModel_1)
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || beamGroupModel_1 == null)
		{
			return false;
		}
		try
		{
			string text = xWpHNxtCRRr(beamGroupModel_1.Name);
			if (new string[4]
			{
				Path.Combine(ConfigFolderPath, text + ".dmcfg"),
				Path.Combine(ConfigFolderPath, beamGroupModel_1.Name + ".dmcfg"),
				Path.Combine(ConfigFolderPath, text + ".beamcfg"),
				Path.Combine(ConfigFolderPath, beamGroupModel_1.Name + ".beamcfg")
			}.Any((string f) => File.Exists(f)))
			{
				return true;
			}
			string[] array = Directory.GetFiles(ConfigFolderPath, "*.dmcfg").Concat(Directory.GetFiles(ConfigFolderPath, "*.beamcfg")).ToArray();
			string L7fZMqL8Amu = dc0HNGO5fIZ(beamGroupModel_1.Name);
			string[] array2 = array;
			foreach (string path in array2)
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
						if (list != null && list.Any((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && dc0HNGO5fIZ(g["BeamMark"]?.ToString()) == L7fZMqL8Amu))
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

	private bool TryLoadFromConfigFolder(BeamGroupModel group)
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || group == null)
		{
			return false;
		}
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "BeamConfig_Debug.txt");
		File.AppendAllText(path, $"\n{DateTime.Now:HH:mm:ss} TryLoad: {group.Name}, Folder={ConfigFolderPath}\n");
		try
		{
			string text = xWpHNxtCRRr(group.Name);
			string text2 = Regex.Replace(group.Name.Replace(",", "_").Replace(" ", "").Replace("-", "-"), "_+", "_").Trim('_');
			string text3 = new string[7]
			{
				Path.Combine(ConfigFolderPath, text + ".dmcfg"),
				Path.Combine(ConfigFolderPath, group.Name + ".dmcfg"),
				Path.Combine(ConfigFolderPath, text2 + ".dmcfg"),
				Path.Combine(ConfigFolderPath, text + ".beamcfg"),
				Path.Combine(ConfigFolderPath, group.Name + ".beamcfg"),
				Path.Combine(ConfigFolderPath, text2 + ".beamcfg"),
				Path.Combine(ConfigFolderPath, text + ".json")
			}.FirstOrDefault((string f) => File.Exists(f));
			File.AppendAllText(path, $"  Looking for: {text}.dmcfg/.beamcfg -> {((text3 != null) ? ("FOUND: " + text3) : "not found")}\n");
			if (text3 != null)
			{
				Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(text3));
				if (dictionary != null)
				{
					if (!dictionary.ContainsKey("Groups"))
					{
						Dictionary<string, object> idictionary_ = ((IEnumerable<KeyValuePair<string, JsonElement>>)dictionary).ToDictionary((Func<KeyValuePair<string, JsonElement>, string>)((KeyValuePair<string, JsonElement> kvp) => kvp.Key), (Func<KeyValuePair<string, JsonElement>, object>)((KeyValuePair<string, JsonElement> kvp) => kvp.Value));
						return b3wHNh9q5Vd(group, idictionary_);
					}
					return rP1HNBcfexl(text3, group);
				}
				return false;
			}
			string[] array = Directory.GetFiles(ConfigFolderPath, "*.dmcfg").Concat(Directory.GetFiles(ConfigFolderPath, "*.beamcfg")).ToArray();
			foreach (string string_ in array)
			{
				if (rP1HNBcfexl(string_, group))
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

	private bool rP1HNBcfexl(string string_24, BeamGroupModel beamGroupModel_1)
	{
		try
		{
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(string_24));
			if (dictionary == null || !dictionary.ContainsKey("Groups"))
			{
				return false;
			}
			List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
			if (list == null)
			{
				return false;
			}
			string HJHZMED9f70 = dc0HNGO5fIZ(beamGroupModel_1.Name);
			Dictionary<string, object> dictionary2 = list.FirstOrDefault((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && dc0HNGO5fIZ(g["BeamMark"]?.ToString()) == HJHZMED9f70);
			if (dictionary2 == null)
			{
				return false;
			}
			return b3wHNh9q5Vd(beamGroupModel_1, dictionary2);
		}
		catch
		{
			return false;
		}
	}

	private string dc0HNGO5fIZ(string string_24)
	{
		if (!string.IsNullOrEmpty(string_24))
		{
			return string_24.Replace(" ", "").Replace("-", "").Replace("_", "")
				.Replace(",", "")
				.ToLowerInvariant();
		}
		return "";
	}

	private bool b3wHNh9q5Vd(BeamGroupModel beamGroupModel_1, IDictionary<string, object> idictionary_0)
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
						if (!beamGroupModel_1.MergedSupportParams.Contains(item))
						{
							beamGroupModel_1.MergedSupportParams.Add(item);
						}
						double num = 0.0;
						int num2 = -1;
						for (int i = 0; i < beamGroupModel_1.Spans.Count; i++)
						{
							num += beamGroupModel_1.Spans[i].Length / 304.8;
							if (!(Math.Abs(num - item) >= 0.5))
							{
								num2 = i + 1;
								break;
							}
						}
						if (num2 > 0 && num2 < beamGroupModel_1.Spans.Count + 1 && num2 > 0 && num2 < beamGroupModel_1.Spans.Count)
						{
							BeamSpanModel beamSpanModel = beamGroupModel_1.Spans[num2 - 1];
							BeamSpanModel beamSpanModel2 = beamGroupModel_1.Spans[num2];
							beamSpanModel.EndPoint = beamSpanModel2.EndPoint;
							beamSpanModel.Length = (beamSpanModel.EndPoint - beamSpanModel.StartPoint).GetLength() * 304.8;
							beamSpanModel.RightSupportWidth = beamSpanModel2.RightSupportWidth;
							beamSpanModel.RightSupportHeight = beamSpanModel2.RightSupportHeight;
							beamGroupModel_1.Spans.RemoveAt(num2);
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
						if (p < 0.0 || beamGroupModel_1.SecondaryBeams.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - p) < 0.1))
						{
							continue;
						}
						double num3 = 0.0;
						int num4 = -1;
						for (int num5 = 0; num5 < beamGroupModel_1.Spans.Count; num5++)
						{
							num3 += beamGroupModel_1.Spans[num5].Length / 304.8;
							if (!(Math.Abs(num3 - p) >= 0.5))
							{
								num4 = num5 + 1;
								break;
							}
						}
						if (num4 <= 0 || num4 >= beamGroupModel_1.Spans.Count)
						{
							continue;
						}
						List<SecondaryBeamInfo> secondaryBeams = beamGroupModel_1.SecondaryBeams;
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
									goto IL_045a;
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
						goto IL_045a;
						IL_045a:
						secondaryBeamInfo.Mark = (string)obj2;
						secondaryBeams.Add(secondaryBeamInfo);
						BeamSpanModel beamSpanModel3 = beamGroupModel_1.Spans[num4 - 1];
						BeamSpanModel beamSpanModel4 = beamGroupModel_1.Spans[num4];
						beamSpanModel3.EndPoint = beamSpanModel4.EndPoint;
						beamSpanModel3.Length = (beamSpanModel3.EndPoint - beamSpanModel3.StartPoint).GetLength() * 304.8;
						beamSpanModel3.RightSupportWidth = beamSpanModel4.RightSupportWidth;
						beamSpanModel3.RightSupportHeight = beamSpanModel4.RightSupportHeight;
						beamGroupModel_1.Spans.RemoveAt(num4);
						flag = true;
					}
				}
			}
			if (flag)
			{
				for (int num6 = 0; num6 < beamGroupModel_1.Spans.Count; num6++)
				{
					beamGroupModel_1.Spans[num6].Index = num6;
				}
				beamGroupModel_1.SupportLabels.Clear();
				for (int num7 = 0; num7 <= beamGroupModel_1.Spans.Count; num7++)
				{
					beamGroupModel_1.SupportLabels.Add((num7 + 1).ToString());
				}
			}
			beamGroupModel_1.RebarSets.Clear();
			if (idictionary_0.ContainsKey("RebarSets"))
			{
				List<Dictionary<string, object>> list3 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["RebarSets"].ToString());
				if (list3 != null && list3.Count > 0)
				{
					using List<Dictionary<string, object>>.Enumerator enumerator2 = list3.GetEnumerator();
					RebarSetModel rebarSetModel;
					object obj7;
					for (; enumerator2.MoveNext(); rebarSetModel.SectionIndex = (string)obj7, beamGroupModel_1.RebarSets.Add(rebarSetModel))
					{
						Dictionary<string, object> current3 = enumerator2.Current;
						rebarSetModel = new RebarSetModel();
						object obj4;
						if (current3.ContainsKey("Type"))
						{
							object obj3 = current3["Type"];
							if (obj3 != null)
							{
								obj4 = obj3.ToString();
								if (obj4 != null)
								{
									goto IL_0625;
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
						goto IL_0625;
						IL_085e:
						object obj5;
						rebarSetModel.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj5, out var result)) ? StirrupDistributionType.Files3Zone : result);
						if (current3.ContainsKey("SectionIndex"))
						{
							object obj6 = current3["SectionIndex"];
							if (obj6 != null)
							{
								obj7 = obj6.ToString();
								if (obj7 != null)
								{
									continue;
								}
							}
							else
							{
								obj7 = null;
							}
							obj7 = "";
						}
						else
						{
							obj7 = "";
						}
						continue;
						IL_0625:
						rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj4, out var result2) ? result2 : BeamRebarType.TopMain);
						object obj9;
						if (current3.ContainsKey("Diameter"))
						{
							object obj8 = current3["Diameter"];
							if (obj8 != null)
							{
								obj9 = obj8.ToString();
								if (obj9 != null)
								{
									goto IL_066a;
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
						goto IL_066a;
						IL_066a:
						rebarSetModel.Diameter = (string)obj9;
						rebarSetModel.Quantity = ((!current3.ContainsKey("Quantity")) ? 2 : Convert.ToInt32(current3["Quantity"]));
						rebarSetModel.LayerIndex = ((!current3.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(current3["LayerIndex"]));
						rebarSetModel.StartSupportIndex = (current3.ContainsKey("StartSupportIndex") ? Convert.ToInt32(current3["StartSupportIndex"]) : 0);
						rebarSetModel.EndSupportIndex = (current3.ContainsKey("EndSupportIndex") ? Convert.ToInt32(current3["EndSupportIndex"]) : 0);
						rebarSetModel.AnchorLeft = ((!current3.ContainsKey("AnchorLeft")) ? 0.0 : Convert.ToDouble(current3["AnchorLeft"]));
						rebarSetModel.AnchorRight = ((!current3.ContainsKey("AnchorRight")) ? 0.0 : Convert.ToDouble(current3["AnchorRight"]));
						rebarSetModel.AnchorXLeft = ((!current3.ContainsKey("AnchorXLeft")) ? 0.0 : Convert.ToDouble(current3["AnchorXLeft"]));
						rebarSetModel.AnchorXRight = ((!current3.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(current3["AnchorXRight"]));
						if (rebarSetModel.Type == BeamRebarType.BottomAdd)
						{
							rebarSetModel.AnchorXLeft = 0.0;
							rebarSetModel.AnchorXRight = 0.0;
						}
						rebarSetModel.SpacingSupport = ((!current3.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(current3["SpacingSupport"]));
						rebarSetModel.SpacingCenter = ((!current3.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(current3["SpacingCenter"]));
						if (current3.ContainsKey("StirrupDist"))
						{
							object obj10 = current3["StirrupDist"];
							if (obj10 != null)
							{
								obj5 = obj10.ToString();
								if (obj5 != null)
								{
									goto IL_085e;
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
						goto IL_085e;
					}
				}
			}
			beamGroupModel_1.StructuralStirrupList.Clear();
			if (idictionary_0.ContainsKey("StructuralStirrups"))
			{
				List<Dictionary<string, object>> list4 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(idictionary_0["StructuralStirrups"].ToString());
				if (list4 != null)
				{
					foreach (Dictionary<string, object> item3 in list4)
					{
						BeamStructuralStirrupModel beamStructuralStirrupModel = new BeamStructuralStirrupModel();
						beamStructuralStirrupModel.SpanIndex = (item3.ContainsKey("SpanIndex") ? Convert.ToInt32(item3["SpanIndex"]) : 0);
						object obj12;
						if (item3.ContainsKey("Diameter"))
						{
							object obj11 = item3["Diameter"];
							if (obj11 != null)
							{
								obj12 = obj11.ToString();
								if (obj12 != null)
								{
									goto IL_0a68;
								}
							}
							else
							{
								obj12 = null;
							}
							obj12 = "D6";
						}
						else
						{
							obj12 = "D6";
						}
						goto IL_0a68;
						IL_0af5:
						object obj13;
						beamStructuralStirrupModel.DistributionType = ((!Enum.TryParse<StirrupDistributionType>((string?)obj13, out var result3)) ? StirrupDistributionType.Files3Zone : result3);
						if (item3.ContainsKey("VerticalIndicesList"))
						{
							List<int> list5 = JsonConvert.DeserializeObject<List<int>>(item3["VerticalIndicesList"].ToString());
							if (list5 != null)
							{
								beamStructuralStirrupModel.VerticalIndicesList = list5;
							}
						}
						if (!item3.ContainsKey("HDiameter"))
						{
							goto IL_0b2c;
						}
						object obj14 = item3["HDiameter"];
						object obj15;
						if (obj14 != null)
						{
							obj15 = obj14.ToString();
							if (obj15 != null)
							{
								goto IL_0c74;
							}
						}
						else
						{
							obj15 = null;
						}
						obj15 = "D8";
						goto IL_0c74;
						IL_0ce5:
						object obj16;
						beamStructuralStirrupModel.VerticalIndicesString = (string)obj16;
						goto IL_0b62;
						IL_0c74:
						beamStructuralStirrupModel.HDiameter = (string)obj15;
						goto IL_0b2c;
						IL_0a68:
						beamStructuralStirrupModel.Diameter = (string)obj12;
						beamStructuralStirrupModel.SpacingSupport = ((!item3.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(item3["SpacingSupport"]));
						beamStructuralStirrupModel.SpacingCenter = ((!item3.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item3["SpacingCenter"]));
						if (item3.ContainsKey("DistributionType"))
						{
							object obj17 = item3["DistributionType"];
							if (obj17 != null)
							{
								obj13 = obj17.ToString();
								if (obj13 != null)
								{
									goto IL_0af5;
								}
							}
							else
							{
								obj13 = null;
							}
							obj13 = "";
						}
						else
						{
							obj13 = "";
						}
						goto IL_0af5;
						IL_0b2c:
						if (item3.ContainsKey("HSpacing"))
						{
							try
							{
								beamStructuralStirrupModel.HSpacing = Convert.ToDouble(item3["HSpacing"]);
							}
							catch
							{
							}
						}
						if (item3.ContainsKey("UseClosedStirrup"))
						{
							beamStructuralStirrupModel.UseClosedStirrup = Convert.ToBoolean(item3["UseClosedStirrup"]);
						}
						if (!item3.ContainsKey("VerticalIndicesString"))
						{
							goto IL_0b62;
						}
						object obj19 = item3["VerticalIndicesString"];
						if (obj19 != null)
						{
							obj16 = obj19.ToString();
							if (obj16 != null)
							{
								goto IL_0ce5;
							}
						}
						else
						{
							obj16 = null;
						}
						obj16 = "";
						goto IL_0ce5;
						IL_0b74:
						if (item3.ContainsKey("SelectedHook") && !string.IsNullOrEmpty(item3["SelectedHook"]?.ToString()))
						{
							string b72ZMktZ0mw = item3["SelectedHook"].ToString();
							beamStructuralStirrupModel.SelectedHookName = b72ZMktZ0mw;
							beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == b72ZMktZ0mw);
						}
						if (beamStructuralStirrupModel.SelectedHook == null)
						{
							beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
						}
						if (item3.ContainsKey("HSelectedHook") && !string.IsNullOrEmpty(item3["HSelectedHook"]?.ToString()))
						{
							string JH2ZMYnLQMy = item3["HSelectedHook"].ToString();
							beamStructuralStirrupModel.HSelectedHookName = JH2ZMYnLQMy;
							beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == JH2ZMYnLQMy) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == JH2ZMYnLQMy);
						}
						if (beamStructuralStirrupModel.HSelectedHook == null)
						{
							beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault() ?? AllHookTypes.FirstOrDefault();
						}
						if (item3.ContainsKey("DefinedPairs"))
						{
							List<int[]> list6 = JsonConvert.DeserializeObject<List<int[]>>(item3["DefinedPairs"].ToString());
							if (list6 != null)
							{
								foreach (int[] item4 in list6)
								{
									if (item4.Length >= 2)
									{
										beamStructuralStirrupModel.TogglePair(item4[0], item4[1]);
									}
								}
							}
						}
						beamGroupModel_1.StructuralStirrupList.Add(beamStructuralStirrupModel);
						continue;
						IL_0d13:
						object obj20;
						beamStructuralStirrupModel.HorizontalIndicesString = (string)obj20;
						goto IL_0b74;
						IL_0b62:
						if (!item3.ContainsKey("HorizontalIndicesString"))
						{
							goto IL_0b74;
						}
						object obj21 = item3["HorizontalIndicesString"];
						if (obj21 != null)
						{
							obj20 = obj21.ToString();
							if (obj20 != null)
							{
								goto IL_0d13;
							}
						}
						else
						{
							obj20 = null;
						}
						obj20 = "";
						goto IL_0d13;
					}
				}
			}
			rjUHcFxqMRN.RebarSets = beamGroupModel_1.RebarSets;
			rjUHcFxqMRN.StructuralStirrupList = beamGroupModel_1.StructuralStirrupList;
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
				goto IL_00ea;
			}
			object obj22 = idictionary_0["SideBarTieDiameter"];
			object obj23;
			if (obj22 != null)
			{
				obj23 = obj22.ToString();
				if (obj23 != null)
				{
					goto IL_101e;
				}
			}
			else
			{
				obj23 = null;
			}
			obj23 = "D8";
			goto IL_101e;
			IL_101e:
			SideBarTieDiameter = (string)obj23;
			goto IL_00ea;
			IL_00ea:
			if (idictionary_0.ContainsKey("SideBarTieSpacing"))
			{
				SideBarTieSpacing = Convert.ToDouble(idictionary_0["SideBarTieSpacing"]);
			}
			UpdateCanvas();
			return beamGroupModel_1.RebarSets.Count > 0;
		}
		catch
		{
			return false;
		}
	}

	private void iEBHNw8S28y()
	{
		if (eyfH3m19btJ == null)
		{
			return;
		}
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Lưu cấu hình thép dầm móng",
				Filter = "Dam Mong Config (*.dmcfg)|*.dmcfg|Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json",
				DefaultExt = ".dmcfg"
			};
			string text = eyfH3m19btJ.Name;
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
			if (eyfH3m19btJ.RebarSets != null)
			{
				foreach (RebarSetModel rebarSet in eyfH3m19btJ.RebarSets)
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
			if (eyfH3m19btJ.StructuralStirrupList != null)
			{
				using IEnumerator<BeamStructuralStirrupModel> enumerator2 = eyfH3m19btJ.StructuralStirrupList.GetEnumerator();
				Dictionary<string, object> dictionary;
				object obj3;
				for (; enumerator2.MoveNext(); dictionary["HSelectedHook"] = obj3, list2.Add(dictionary))
				{
					BeamStructuralStirrupModel current2 = enumerator2.Current;
					List<Tuple<int, int>> definedPairs = current2.DefinedPairs;
					object obj;
					if (definedPairs == null)
					{
						obj = null;
					}
					else
					{
						obj = definedPairs.Select((Tuple<int, int> p) => new int[2] { p.Item1, p.Item2 }).ToList();
						if (obj != null)
						{
							goto IL_028b;
						}
					}
					obj = new List<int[]>();
					goto IL_028b;
					IL_03ed:
					object obj2;
					dictionary["SelectedHook"] = obj2;
					RebarHookType hSelectedHook = current2.HSelectedHook;
					if (hSelectedHook == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = hSelectedHook.Name;
						if (obj3 != null)
						{
							continue;
						}
					}
					obj3 = current2.HSelectedHookName ?? "";
					continue;
					IL_028b:
					List<int[]> value = (List<int[]>)obj;
					dictionary = new Dictionary<string, object>
					{
						["SpanIndex"] = current2.SpanIndex,
						["Diameter"] = current2.Diameter ?? "",
						["SpacingSupport"] = current2.SpacingSupport,
						["SpacingCenter"] = current2.SpacingCenter,
						["DistributionType"] = current2.DistributionType.ToString(),
						["DefinedPairs"] = value,
						["VerticalIndicesList"] = current2.VerticalIndicesList ?? new List<int>(),
						["HDiameter"] = current2.HDiameter ?? "D8",
						["HSpacing"] = current2.HSpacing,
						["UseClosedStirrup"] = current2.UseClosedStirrup,
						["VerticalIndicesString"] = current2.VerticalIndicesString ?? "",
						["HorizontalIndicesString"] = current2.HorizontalIndicesString ?? ""
					};
					RebarHookType selectedHook = current2.SelectedHook;
					if (selectedHook != null)
					{
						obj2 = selectedHook.Name;
						if (obj2 != null)
						{
							goto IL_03ed;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = current2.SelectedHookName ?? "";
					goto IL_03ed;
				}
			}
			string contents = JsonSerializerHelper.McUnYeWLV6q(new Dictionary<string, object>
			{
				["LastSaved"] = DateTime.Now.ToString("o"),
				["BeamMark"] = eyfH3m19btJ.Name ?? "",
				["SpanCount"] = eyfH3m19btJ.Spans?.Count ?? 0,
				["BeamWidth"] = eyfH3m19btJ.BeamWidth,
				["BeamHeight"] = eyfH3m19btJ.BeamHeight,
				["Cover"] = rjUHcFxqMRN?.Cover ?? 25.0,
				["RebarSets"] = list,
				["StructuralStirrups"] = list2
			});
			File.WriteAllText(saveFileDialog2.FileName, contents);
			System.Windows.MessageBox.Show("Đã lưu cấu hình ra file:\n" + saveFileDialog2.FileName, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
			IL_0051:
			text = "";
			goto IL_0057;
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void sKPHNQuSHBY()
	{
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count == 0)
		{
			System.Windows.MessageBox.Show("Không có group dầm nào để lưu.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Lưu cấu hình tất cả dầm móng",
				Filter = "Dam Mong Config File (*.dmcfg)|*.dmcfg|Beam Config File (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json",
				DefaultExt = ".dmcfg",
				FileName = "AllBeamConfigs"
			};
			if (saveFileDialog.ShowDialog() != true)
			{
				return;
			}
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (BeamGroupModel beamGroup in rjUHcFxqMRN.BeamGroups)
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
						["HSpacing"] = current3.HSpacing,
						["UseClosedStirrup"] = current3.UseClosedStirrup,
						["VerticalIndicesString"] = current3.VerticalIndicesString ?? "",
						["HorizontalIndicesString"] = current3.HorizontalIndicesString ?? ""
					}))
					{
						current3 = enumerator3.Current;
						List<Tuple<int, int>> definedPairs = current3.DefinedPairs;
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
			System.Windows.MessageBox.Show($"Đã lưu cấu hình {list.Count} group dầm ra file:\n{saveFileDialog.FileName}", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void exgHN6KPgQf()
	{
		if (eyfH3m19btJ == null)
		{
			return;
		}
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Tải cấu hình thép dầm móng",
				Filter = "Dam Mong Config (*.dmcfg)|*.dmcfg|Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".dmcfg"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(openFileDialog.FileName));
			if (dictionary != null && dictionary.Count != 0)
			{
				Dictionary<string, object> dictionary2 = null;
				bool flag;
				if (!(flag = dictionary.ContainsKey("Groups")))
				{
					dictionary2 = new Dictionary<string, object>();
					foreach (KeyValuePair<string, JsonElement> item in dictionary)
					{
						dictionary2[item.Key] = item.Value;
					}
				}
				else
				{
					List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
					if (list != null)
					{
						dictionary2 = list.FirstOrDefault((Dictionary<string, object> dictionary_0) => dictionary_0.ContainsKey("BeamMark") && dictionary_0["BeamMark"]?.ToString() == eyfH3m19btJ.Name);
						if (dictionary2 == null)
						{
							dictionary2 = list.FirstOrDefault((Dictionary<string, object> dictionary_0) => dictionary_0.ContainsKey("GroupIndex") && Convert.ToInt32(dictionary_0["GroupIndex"]) == eyfH3m19btJ.Index);
						}
						if (dictionary2 == null)
						{
							List<string> values = list.Select((Dictionary<string, object> g) => g.ContainsKey("BeamMark") ? g["BeamMark"]?.ToString() : "?").ToList();
							System.Windows.MessageBox.Show("Không tìm thấy dầm '" + eyfH3m19btJ.Name + "' trong file.\n\nCác dầm có trong file:\n" + string.Join(", ", values), "Không tìm thấy", MessageBoxButton.OK, MessageBoxImage.Exclamation);
							return;
						}
					}
				}
				if (dictionary2 == null)
				{
					System.Windows.MessageBox.Show("Không thể đọc dữ liệu từ file.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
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
				if (num != eyfH3m19btJ.Spans?.Count && System.Windows.MessageBox.Show($"Số nhịp trong file ({num}) khác với dầm hiện tại ({eyfH3m19btJ.Spans?.Count}).\nBạn có muốn tiếp tục load không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
				{
					return;
				}
				eyfH3m19btJ.RebarSets.Clear();
				if (dictionary2.ContainsKey("RebarSets"))
				{
					List<Dictionary<string, object>> list2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["RebarSets"].ToString());
					if (list2 != null)
					{
						using List<Dictionary<string, object>>.Enumerator enumerator2 = list2.GetEnumerator();
						RebarSetModel rebarSetModel;
						object obj8;
						for (; enumerator2.MoveNext(); rebarSetModel.SectionIndex = (string)obj8, eyfH3m19btJ.RebarSets.Add(rebarSetModel))
						{
							Dictionary<string, object> current2 = enumerator2.Current;
							rebarSetModel = new RebarSetModel();
							object obj2;
							if (!current2.ContainsKey("Type"))
							{
								obj2 = "";
							}
							else
							{
								object obj3 = current2["Type"];
								if (obj3 != null)
								{
									obj2 = obj3.ToString();
									if (obj2 != null)
									{
										goto IL_08ab;
									}
								}
								else
								{
									obj2 = null;
								}
								obj2 = "";
							}
							goto IL_08ab;
							IL_08ef:
							object obj4;
							rebarSetModel.Diameter = (string)obj4;
							rebarSetModel.Quantity = (current2.ContainsKey("Quantity") ? Convert.ToInt32(current2["Quantity"]) : 2);
							rebarSetModel.LayerIndex = ((!current2.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(current2["LayerIndex"]));
							rebarSetModel.StartSupportIndex = (current2.ContainsKey("StartSupportIndex") ? Convert.ToInt32(current2["StartSupportIndex"]) : 0);
							rebarSetModel.EndSupportIndex = (current2.ContainsKey("EndSupportIndex") ? Convert.ToInt32(current2["EndSupportIndex"]) : 0);
							rebarSetModel.AnchorLeft = ((!current2.ContainsKey("AnchorLeft")) ? 0.0 : Convert.ToDouble(current2["AnchorLeft"]));
							rebarSetModel.AnchorRight = (current2.ContainsKey("AnchorRight") ? Convert.ToDouble(current2["AnchorRight"]) : 0.0);
							rebarSetModel.AnchorXLeft = ((!current2.ContainsKey("AnchorXLeft")) ? 0.0 : Convert.ToDouble(current2["AnchorXLeft"]));
							rebarSetModel.AnchorXRight = (current2.ContainsKey("AnchorXRight") ? Convert.ToDouble(current2["AnchorXRight"]) : 0.0);
							if (rebarSetModel.Type == BeamRebarType.BottomAdd)
							{
								rebarSetModel.AnchorXLeft = 0.0;
								rebarSetModel.AnchorXRight = 0.0;
							}
							rebarSetModel.SpacingSupport = (current2.ContainsKey("SpacingSupport") ? Convert.ToDouble(current2["SpacingSupport"]) : 100.0);
							rebarSetModel.SpacingCenter = (current2.ContainsKey("SpacingCenter") ? Convert.ToDouble(current2["SpacingCenter"]) : 200.0);
							object obj5;
							if (!current2.ContainsKey("StirrupDist"))
							{
								obj5 = "";
							}
							else
							{
								object obj6 = current2["StirrupDist"];
								if (obj6 == null)
								{
									obj5 = null;
								}
								else
								{
									obj5 = obj6.ToString();
									if (obj5 != null)
									{
										goto IL_0a73;
									}
								}
								obj5 = "";
							}
							goto IL_0a73;
							IL_08ab:
							rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj2, out var result) ? result : BeamRebarType.TopMain);
							if (current2.ContainsKey("Diameter"))
							{
								object obj7 = current2["Diameter"];
								if (obj7 != null)
								{
									obj4 = obj7.ToString();
									if (obj4 != null)
									{
										goto IL_08ef;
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
							goto IL_08ef;
							IL_0a73:
							rebarSetModel.StirrupDist = ((!Enum.TryParse<StirrupDistributionType>((string?)obj5, out var result2)) ? StirrupDistributionType.Files3Zone : result2);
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
				eyfH3m19btJ.StructuralStirrupList.Clear();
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
								if (obj10 == null)
								{
									obj11 = null;
								}
								else
								{
									obj11 = obj10.ToString();
									if (obj11 != null)
									{
										goto IL_01e3;
									}
								}
								obj11 = "D6";
							}
							else
							{
								obj11 = "D6";
							}
							goto IL_01e3;
							IL_0245:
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
							if (!item2.ContainsKey("HDiameter"))
							{
								goto IL_027b;
							}
							object obj13 = item2["HDiameter"];
							object obj14;
							if (obj13 == null)
							{
								obj14 = null;
							}
							else
							{
								obj14 = obj13.ToString();
								if (obj14 != null)
								{
									goto IL_051b;
								}
							}
							obj14 = "D8";
							goto IL_051b;
							IL_027b:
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
							object obj17;
							if (item2.ContainsKey("VerticalIndicesString"))
							{
								object obj16 = item2["VerticalIndicesString"];
								if (obj16 != null)
								{
									obj17 = obj16.ToString();
									if (obj17 != null)
									{
										goto IL_02e4;
									}
								}
								else
								{
									obj17 = null;
								}
								obj17 = "";
								goto IL_02e4;
							}
							goto IL_02e9;
							IL_02e4:
							beamStructuralStirrupModel.VerticalIndicesString = (string)obj17;
							goto IL_02e9;
							IL_01e3:
							beamStructuralStirrupModel.Diameter = (string)obj11;
							beamStructuralStirrupModel.SpacingSupport = (item2.ContainsKey("SpacingSupport") ? Convert.ToDouble(item2["SpacingSupport"]) : 100.0);
							beamStructuralStirrupModel.SpacingCenter = (item2.ContainsKey("SpacingCenter") ? Convert.ToDouble(item2["SpacingCenter"]) : 200.0);
							if (!item2.ContainsKey("DistributionType"))
							{
								obj12 = "";
							}
							else
							{
								object obj18 = item2["DistributionType"];
								if (obj18 != null)
								{
									obj12 = obj18.ToString();
									if (obj12 != null)
									{
										goto IL_0245;
									}
								}
								else
								{
									obj12 = null;
								}
								obj12 = "";
							}
							goto IL_0245;
							IL_031d:
							if (item2.ContainsKey("SelectedHook") && !string.IsNullOrEmpty(item2["SelectedHook"]?.ToString()))
							{
								string YlOZMpnXfGb = item2["SelectedHook"].ToString();
								beamStructuralStirrupModel.SelectedHookName = YlOZMpnXfGb;
								beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == YlOZMpnXfGb);
							}
							if (beamStructuralStirrupModel.SelectedHook == null)
							{
								beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
							}
							if (item2.ContainsKey("HSelectedHook") && !string.IsNullOrEmpty(item2["HSelectedHook"]?.ToString()))
							{
								string dDmZ9VbYpES = item2["HSelectedHook"].ToString();
								beamStructuralStirrupModel.HSelectedHookName = dDmZ9VbYpES;
								beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == dDmZ9VbYpES) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == dDmZ9VbYpES);
							}
							if (beamStructuralStirrupModel.HSelectedHook == null)
							{
								beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault() ?? AllHookTypes.FirstOrDefault();
							}
							if (item2.ContainsKey("DefinedPairs"))
							{
								List<int[]> list5 = JsonConvert.DeserializeObject<List<int[]>>(item2["DefinedPairs"].ToString());
								if (list5 != null)
								{
									foreach (int[] item3 in list5)
									{
										if (item3.Length >= 2)
										{
											beamStructuralStirrupModel.TogglePair(item3[0], item3[1]);
										}
									}
								}
							}
							eyfH3m19btJ.StructuralStirrupList.Add(beamStructuralStirrupModel);
							continue;
							IL_051b:
							beamStructuralStirrupModel.HDiameter = (string)obj14;
							goto IL_027b;
							IL_0318:
							object obj19;
							beamStructuralStirrupModel.HorizontalIndicesString = (string)obj19;
							goto IL_031d;
							IL_02e9:
							if (item2.ContainsKey("HorizontalIndicesString"))
							{
								object obj20 = item2["HorizontalIndicesString"];
								if (obj20 != null)
								{
									obj19 = obj20.ToString();
									if (obj19 != null)
									{
										goto IL_0318;
									}
								}
								else
								{
									obj19 = null;
								}
								obj19 = "";
								goto IL_0318;
							}
							goto IL_031d;
						}
					}
				}
				rjUHcFxqMRN.RebarSets = eyfH3m19btJ.RebarSets;
				rjUHcFxqMRN.StructuralStirrupList = eyfH3m19btJ.StructuralStirrupList;
				RefreshRebarList();
				UpdateCanvas();
				PopulateBeamListItems();
				string value = ((!flag) ? "" : " (file đa dầm)");
				System.Windows.MessageBox.Show($"Đã tải cấu hình từ file{value}:\n{openFileDialog.FileName}\n\nThép chủ: {eyfH3m19btJ.RebarSets.Count} loại\nĐai cấu tạo: {eyfH3m19btJ.StructuralStirrupList.Count} nhịp", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				System.Windows.MessageBox.Show("Không thể đọc file cấu hình.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void kYtHNr8vKdY()
	{
		if (rjUHcFxqMRN?.BeamGroups == null || rjUHcFxqMRN.BeamGroups.Count == 0)
		{
			return;
		}
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Tải cấu hình tất cả dầm móng",
				Filter = "Dam Mong Config (*.dmcfg)|*.dmcfg|Beam Config (*.beamcfg)|*.beamcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".dmcfg"
			};
			if (openFileDialog.ShowDialog() != true)
			{
				return;
			}
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(openFileDialog.FileName));
			if (dictionary == null || !dictionary.ContainsKey("Groups"))
			{
				System.Windows.MessageBox.Show("File không phải định dạng đa dầm.\nSử dụng 'Tải file' để load file đơn dầm.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			List<Dictionary<string, object>> list = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary["Groups"].ToString());
			if (list == null || list.Count == 0)
			{
				System.Windows.MessageBox.Show("Không tìm thấy dữ liệu trong file.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (BeamGroupModel w4MZ9sBX7wN in rjUHcFxqMRN.BeamGroups)
			{
				Dictionary<string, object> dictionary2 = list.FirstOrDefault((Dictionary<string, object> g) => g.ContainsKey("BeamMark") && g["BeamMark"]?.ToString() == w4MZ9sBX7wN.Name);
				if (dictionary2 == null)
				{
					continue;
				}
				num2++;
				w4MZ9sBX7wN.RebarSets.Clear();
				if (dictionary2.ContainsKey("RebarSets"))
				{
					List<Dictionary<string, object>> list2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(dictionary2["RebarSets"].ToString());
					if (list2 != null && list2.Count > 0)
					{
						using (List<Dictionary<string, object>>.Enumerator enumerator2 = list2.GetEnumerator())
						{
							RebarSetModel rebarSetModel;
							object obj7;
							for (; enumerator2.MoveNext(); rebarSetModel.SectionIndex = (string)obj7, w4MZ9sBX7wN.RebarSets.Add(rebarSetModel))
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
											goto IL_07df;
										}
									}
									obj2 = "";
								}
								else
								{
									obj2 = "";
								}
								goto IL_07df;
								IL_080b:
								object obj3;
								rebarSetModel.Diameter = (string)obj3;
								rebarSetModel.Quantity = (current.ContainsKey("Quantity") ? Convert.ToInt32(current["Quantity"]) : 2);
								rebarSetModel.LayerIndex = ((!current.ContainsKey("LayerIndex")) ? 1 : Convert.ToInt32(current["LayerIndex"]));
								rebarSetModel.StartSupportIndex = (current.ContainsKey("StartSupportIndex") ? Convert.ToInt32(current["StartSupportIndex"]) : 0);
								rebarSetModel.EndSupportIndex = (current.ContainsKey("EndSupportIndex") ? Convert.ToInt32(current["EndSupportIndex"]) : 0);
								rebarSetModel.AnchorLeft = ((!current.ContainsKey("AnchorLeft")) ? 0.0 : Convert.ToDouble(current["AnchorLeft"]));
								rebarSetModel.AnchorRight = (current.ContainsKey("AnchorRight") ? Convert.ToDouble(current["AnchorRight"]) : 0.0);
								rebarSetModel.AnchorXLeft = ((!current.ContainsKey("AnchorXLeft")) ? 0.0 : Convert.ToDouble(current["AnchorXLeft"]));
								rebarSetModel.AnchorXRight = ((!current.ContainsKey("AnchorXRight")) ? 0.0 : Convert.ToDouble(current["AnchorXRight"]));
								if (rebarSetModel.Type == BeamRebarType.BottomAdd)
								{
									rebarSetModel.AnchorXLeft = 0.0;
									rebarSetModel.AnchorXRight = 0.0;
								}
								rebarSetModel.SpacingSupport = ((!current.ContainsKey("SpacingSupport")) ? 100.0 : Convert.ToDouble(current["SpacingSupport"]));
								rebarSetModel.SpacingCenter = (current.ContainsKey("SpacingCenter") ? Convert.ToDouble(current["SpacingCenter"]) : 200.0);
								object obj5;
								if (current.ContainsKey("StirrupDist"))
								{
									object obj4 = current["StirrupDist"];
									if (obj4 == null)
									{
										obj5 = null;
									}
									else
									{
										obj5 = obj4.ToString();
										if (obj5 != null)
										{
											goto IL_09b7;
										}
									}
									obj5 = "";
								}
								else
								{
									obj5 = "";
								}
								goto IL_09b7;
								IL_07df:
								rebarSetModel.Type = (Enum.TryParse<BeamRebarType>((string?)obj2, out var result) ? result : BeamRebarType.TopMain);
								if (!current.ContainsKey("Diameter"))
								{
									obj3 = "";
								}
								else
								{
									object obj6 = current["Diameter"];
									if (obj6 != null)
									{
										obj3 = obj6.ToString();
										if (obj3 != null)
										{
											goto IL_080b;
										}
									}
									else
									{
										obj3 = null;
									}
									obj3 = "";
								}
								goto IL_080b;
								IL_09b7:
								rebarSetModel.StirrupDist = (Enum.TryParse<StirrupDistributionType>((string?)obj5, out var result2) ? result2 : StirrupDistributionType.Files3Zone);
								if (!current.ContainsKey("SectionIndex"))
								{
									obj7 = "";
									continue;
								}
								object obj8 = current["SectionIndex"];
								if (obj8 == null)
								{
									obj7 = null;
								}
								else
								{
									obj7 = obj8.ToString();
									if (obj7 != null)
									{
										continue;
									}
								}
								obj7 = "";
							}
						}
						num++;
					}
				}
				w4MZ9sBX7wN.StructuralStirrupList.Clear();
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
						if (obj10 != null)
						{
							obj9 = obj10.ToString();
							if (obj9 != null)
							{
								goto IL_021b;
							}
						}
						else
						{
							obj9 = null;
						}
						obj9 = "D6";
					}
					goto IL_021b;
					IL_033b:
					object obj12;
					if (item.ContainsKey("HorizontalIndicesString"))
					{
						object obj11 = item["HorizontalIndicesString"];
						if (obj11 == null)
						{
							obj12 = null;
						}
						else
						{
							obj12 = obj11.ToString();
							if (obj12 != null)
							{
								goto IL_0367;
							}
						}
						obj12 = "";
						goto IL_0367;
					}
					goto IL_036c;
					IL_02e0:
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
					object obj15;
					if (item.ContainsKey("VerticalIndicesString"))
					{
						object obj14 = item["VerticalIndicesString"];
						if (obj14 != null)
						{
							obj15 = obj14.ToString();
							if (obj15 != null)
							{
								goto IL_0336;
							}
						}
						else
						{
							obj15 = null;
						}
						obj15 = "";
						goto IL_0336;
					}
					goto IL_033b;
					IL_0336:
					beamStructuralStirrupModel.VerticalIndicesString = (string)obj15;
					goto IL_033b;
					IL_021b:
					beamStructuralStirrupModel.Diameter = (string)obj9;
					beamStructuralStirrupModel.SpacingSupport = (item.ContainsKey("SpacingSupport") ? Convert.ToDouble(item["SpacingSupport"]) : 100.0);
					beamStructuralStirrupModel.SpacingCenter = ((!item.ContainsKey("SpacingCenter")) ? 200.0 : Convert.ToDouble(item["SpacingCenter"]));
					object obj16;
					if (!item.ContainsKey("DistributionType"))
					{
						obj16 = "";
					}
					else
					{
						object obj17 = item["DistributionType"];
						if (obj17 != null)
						{
							obj16 = obj17.ToString();
							if (obj16 != null)
							{
								goto IL_0286;
							}
						}
						else
						{
							obj16 = null;
						}
						obj16 = "";
					}
					goto IL_0286;
					IL_036c:
					if (item.ContainsKey("SelectedHook") && !string.IsNullOrEmpty(item["SelectedHook"]?.ToString()))
					{
						string Tf7Z9UbWMmY = item["SelectedHook"].ToString();
						beamStructuralStirrupModel.SelectedHookName = Tf7Z9UbWMmY;
						beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == Tf7Z9UbWMmY);
					}
					if (beamStructuralStirrupModel.SelectedHook == null)
					{
						beamStructuralStirrupModel.SelectedHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
					}
					if (item.ContainsKey("HSelectedHook") && !string.IsNullOrEmpty(item["HSelectedHook"]?.ToString()))
					{
						string ym6Z9iOQtfi = item["HSelectedHook"].ToString();
						beamStructuralStirrupModel.HSelectedHookName = ym6Z9iOQtfi;
						beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ym6Z9iOQtfi) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == ym6Z9iOQtfi);
					}
					if (beamStructuralStirrupModel.HSelectedHook == null)
					{
						beamStructuralStirrupModel.HSelectedHook = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? StirrupHookTypes.FirstOrDefault() ?? AllHookTypes.FirstOrDefault();
					}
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
					w4MZ9sBX7wN.StructuralStirrupList.Add(beamStructuralStirrupModel);
					continue;
					IL_0286:
					beamStructuralStirrupModel.DistributionType = ((!Enum.TryParse<StirrupDistributionType>((string?)obj16, out var result3)) ? StirrupDistributionType.Files3Zone : result3);
					if (item.ContainsKey("VerticalIndicesList"))
					{
						List<int> list5 = JsonConvert.DeserializeObject<List<int>>(item["VerticalIndicesList"].ToString());
						if (list5 != null)
						{
							beamStructuralStirrupModel.VerticalIndicesList = list5;
						}
					}
					if (!item.ContainsKey("HDiameter"))
					{
						goto IL_02e0;
					}
					object obj18 = item["HDiameter"];
					object obj19;
					if (obj18 == null)
					{
						obj19 = null;
					}
					else
					{
						obj19 = obj18.ToString();
						if (obj19 != null)
						{
							goto IL_0518;
						}
					}
					obj19 = "D8";
					goto IL_0518;
					IL_0518:
					beamStructuralStirrupModel.HDiameter = (string)obj19;
					goto IL_02e0;
					IL_0367:
					beamStructuralStirrupModel.HorizontalIndicesString = (string)obj12;
					goto IL_036c;
				}
			}
			if (eyfH3m19btJ != null)
			{
				rjUHcFxqMRN.RebarSets = eyfH3m19btJ.RebarSets;
				rjUHcFxqMRN.StructuralStirrupList = eyfH3m19btJ.StructuralStirrupList;
				RefreshRebarList();
				UpdateCanvas();
			}
			PopulateBeamListItems();
			System.Windows.MessageBox.Show($"Đã tải cấu hình từ file:\n{openFileDialog.FileName}\n\nKhớp: {num2}/{rjUHcFxqMRN.BeamGroups.Count} dầm\nCó dữ liệu: {num} dầm", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void iHSHNXdNxD2()
	{
		if (eyfH3m19btJ == null)
		{
			return;
		}
		SaveGroupConfig(eyfH3m19btJ);
		List<BeamGroupTreeItem> list = BeamListItems.Where((BeamGroupTreeItem beamGroupTreeItem_1) => beamGroupTreeItem_1.IsSelected && beamGroupTreeItem_1.ItemType == BeamListItemType.Group && beamGroupTreeItem_1.GroupIndex != eyfH3m19btJ.Index).ToList();
		if (list.Count != 0)
		{
			BeamConfigStorage.BeamConfigData beamConfigData = new BeamConfigStorage.BeamConfigData
			{
				SpanCount = eyfH3m19btJ.Spans.Count,
				RebarSets = eyfH3m19btJ.RebarSets.ToList(),
				StructuralStirrups = eyfH3m19btJ.StructuralStirrupList.ToList()
			};
			string string_ = JsonSerializerHelper.McUnYeWLV6q(beamConfigData);
			int num = 0;
			foreach (BeamGroupTreeItem jrUZ9lRiQh4 in list)
			{
				BeamGroupModel beamGroupModel = rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => g.Index == jrUZ9lRiQh4.GroupIndex);
				if (beamGroupModel == null || beamGroupModel.Spans.Count != beamConfigData.SpanCount)
				{
					continue;
				}
				BeamConfigStorage.BeamConfigData beamConfigData2 = JsonSerializerHelper.cGBnYC0I6N9<BeamConfigStorage.BeamConfigData>(string_);
				beamGroupModel.RebarSets.Clear();
				if (beamConfigData2.RebarSets != null)
				{
					foreach (RebarSetModel rebarSet in beamConfigData2.RebarSets)
					{
						beamGroupModel.RebarSets.Add(rebarSet);
					}
				}
				beamGroupModel.StructuralStirrupList.Clear();
				if (beamConfigData2.StructuralStirrups != null)
				{
					foreach (BeamStructuralStirrupModel structuralStirrup in beamConfigData2.StructuralStirrups)
					{
						beamGroupModel.StructuralStirrupList.Add(structuralStirrup);
					}
				}
				SaveGroupConfig(beamGroupModel);
				jrUZ9lRiQh4.TopMainInfo = iPlHjlA8sn9(beamGroupModel.RebarSets, BeamRebarType.TopMain);
				jrUZ9lRiQh4.BottomMainInfo = iPlHjlA8sn9(beamGroupModel.RebarSets, BeamRebarType.BottomMain);
				jrUZ9lRiQh4.TopAddInfo = iPlHjlA8sn9(beamGroupModel.RebarSets, BeamRebarType.BottomAdd);
				jrUZ9lRiQh4.BottomAddInfo = iPlHjlA8sn9(beamGroupModel.RebarSets, BeamRebarType.TopAdd);
				jrUZ9lRiQh4.StirrupInfo = wVeHjMiQew1(beamGroupModel.RebarSets, beamGroupModel.StructuralStirrupList);
				num++;
			}
			System.Windows.MessageBox.Show($"Đã áp dụng cấu hình cho {num} dầm.");
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng chọn các dầm đích trong danh sách (giữ Ctrl hoặc Shift để chọn nhiều).");
		}
	}

	private void bmdHN0OgxJ7(IList<Rebar> ilist_1)
	{
		if (ilist_1 == null || ilist_1.Count == 0 || f8jHckO8U54 == null)
		{
			return;
		}
		foreach (View3D item in (from View3D v in new FilteredElementCollector(f8jHckO8U54).OfClass(typeof(View3D))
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

	private void PapHN2jMw67(Document document_1, Autodesk.Revit.DB.View view_0, List<Rebar> list_5)
	{
		if (view_0 == null || list_5 == null || list_5.Count == 0 || !view_0.AreGraphicsOverridesAllowed())
		{
			return;
		}
		List<double> list = list_5.Select((Rebar r) =>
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
			string vUBZ9NXBS85 = $"Rebar_D{num}";
			if (new FilteredElementCollector(document_1).OfClass(typeof(ParameterFilterElement)).Cast<ParameterFilterElement>().FirstOrDefault((ParameterFilterElement x) => x.Name == vUBZ9NXBS85) == null)
			{
				new ElementId(BuiltInCategory.OST_Rebar);
			}
			List<Rebar> list2 = list_5.Where((Rebar rIn) =>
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

	private void UOFHNfHPTce(Rebar rebar_0, Element element_0, object object_4 = null, string string_24 = null)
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
			if (levelId != ElementId.InvalidElementId && f8jHckO8U54.GetElement(levelId) is Level level)
			{
				text = level.Name;
			}
			string text2 = DirectionOtherText;
			if (element_0 is FamilyInstance { Location: LocationCurve { Curve: Line { Direction: var direction } } })
			{
				if (!(Math.Abs(direction.DotProduct(XYZ.BasisX)) > 0.9))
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
							if (string.IsNullOrEmpty(text3))
							{
								parameter4.Set(text2);
							}
							else if (!text3.Contains(text2))
							{
								parameter4.Set(text3 + " - " + text2);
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
							if (!(SelectedDirectionParameter == "Comments") || string.IsNullOrEmpty(text4))
							{
								parameter5.Set(text2);
							}
							else if (!text4.Contains(text2))
							{
								parameter5.Set(text4 + " - " + text2);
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
						if (string.IsNullOrEmpty(text5))
						{
							parameter6.Set(text);
						}
						else if (!text5.Contains(text))
						{
							parameter6.Set(text5 + " - " + text);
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
					if (string.IsNullOrEmpty(text6))
					{
						parameter7.Set(text);
					}
					else if (!text6.Contains(text))
					{
						parameter7.Set(text6 + " - " + text);
					}
				}
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(TagParamName) || (object_4 == null && string.IsNullOrEmpty(string_24)))
		{
			return;
		}
		try
		{
			string value2 = "";
			if (string.IsNullOrEmpty(string_24))
			{
				if (object_4 is RebarSetModel rebarSetModel)
				{
					if (rebarSetModel.Type != BeamRebarType.TopMain)
					{
						if (rebarSetModel.Type != BeamRebarType.BottomMain)
						{
							if (rebarSetModel.Type != BeamRebarType.SideBar)
							{
								if (rebarSetModel.Type != BeamRebarType.Stirrup)
								{
									if (rebarSetModel.Type == BeamRebarType.TopAdd)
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
									else if (rebarSetModel.Type == BeamRebarType.BottomAdd)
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
							value2 = ((!TagBottomMain.EndsWith("L1", StringComparison.OrdinalIgnoreCase)) ? (TagBottomMain + "L" + rebarSetModel.LayerIndex) : (TagBottomMain.Substring(0, TagBottomMain.Length - 2) + "L" + rebarSetModel.LayerIndex));
						}
					}
					else
					{
						value2 = ((!TagTopMain.EndsWith("L1", StringComparison.OrdinalIgnoreCase)) ? (TagTopMain + "L" + rebarSetModel.LayerIndex) : (TagTopMain.Substring(0, TagTopMain.Length - 2) + "L" + rebarSetModel.LayerIndex));
					}
				}
				else if (object_4 is BeamStructuralStirrupModel)
				{
					value2 = TagStructuralStirrup;
				}
			}
			else
			{
				value2 = string_24;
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

	private void WFpHNIGyyTT(Rebar rebar_0, Element element_0, bool bool_22, double double_20)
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
			BeamDetailingSettings xhhZ93iOjAL = BeamConfigStorage.jFEsHpmlxjc();
			if (xhhZ93iOjAL != null && !string.IsNullOrEmpty(xhhZ93iOjAL.ConfigFolderPath) && Directory.Exists(xhhZ93iOjAL.ConfigFolderPath))
			{
				BeamDetailingSettings beamDetailingSettings = BeamConfigStorage.o9msUVxBHyZ(xhhZ93iOjAL.ConfigFolderPath);
				if (beamDetailingSettings != null)
				{
					beamDetailingSettings.ConfigFolderPath = xhhZ93iOjAL.ConfigFolderPath;
					xhhZ93iOjAL = beamDetailingSettings;
				}
			}
			if (xhhZ93iOjAL == null)
			{
				return;
			}
			ConcreteCover = xhhZ93iOjAL.ConcreteCover;
			TopAnchorMultiplier = xhhZ93iOjAL.TopAnchorMultiplier;
			BottomAnchorMultiplier = xhhZ93iOjAL.BottomAnchorMultiplier;
			LayerSpacing = xhhZ93iOjAL.LayerSpacing;
			MinBendLength = xhhZ93iOjAL.MinBendLength;
			AnchorAtBeamHeight = xhhZ93iOjAL.AnchorAtBeamHeight;
			ForceBottomBendHook = xhhZ93iOjAL.ForceBottomBendHook;
			BottomBendLength = ((xhhZ93iOjAL.BottomBendLength <= 0.0) ? 200.0 : xhhZ93iOjAL.BottomBendLength);
			TopAddEdgeOffset = xhhZ93iOjAL.TopAddEdgeOffset;
			SupportReinforcementDivisor = xhhZ93iOjAL.SupportReinforcementDivisor;
			MidspanReinforcementDivisor = xhhZ93iOjAL.MidspanReinforcementDivisor;
			ExtendTopAddAtConsol = xhhZ93iOjAL.ExtendTopAddAtConsol;
			StirrupOffset = xhhZ93iOjAL.StirrupOffset;
			SupportZoneDivisor = xhhZ93iOjAL.SupportZoneDivisor;
			SupportRounding = xhhZ93iOjAL.SupportRounding;
			if (!string.IsNullOrEmpty(xhhZ93iOjAL.ClosedStirrupHook))
			{
				SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == xhhZ93iOjAL.ClosedStirrupHook);
			}
			if (SelectedClosedStirrupHook == null)
			{
				SelectedClosedStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup") && !x.Name.Contains("135") && !x.Name.Contains("Seismic")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			}
			if (!string.IsNullOrEmpty(xhhZ93iOjAL.OpenStirrupHook))
			{
				SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name == xhhZ93iOjAL.OpenStirrupHook);
			}
			if (SelectedOpenStirrupHook == null)
			{
				SelectedOpenStirrupHook = AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135")) ?? AllHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("Stirrup")) ?? AllHookTypes.FirstOrDefault();
			}
			EnableHangerStirrups = xhhZ93iOjAL.EnableHangerStirrups;
			HangerStirrupCount = xhhZ93iOjAL.HangerStirrupCount;
			HangerStirrupSpacing = xhhZ93iOjAL.HangerStirrupSpacing;
			HangerStirrupOffset = xhhZ93iOjAL.HangerStirrupOffset;
			EnableDiagonalBars = xhhZ93iOjAL.EnableDiagonalBars;
			DiagonalBarAngle = xhhZ93iOjAL.DiagonalBarAngle;
			DiagonalBarBottomMultiplier = xhhZ93iOjAL.DiagonalBarBottomMultiplier;
			DiagonalBarTopMultiplier = xhhZ93iOjAL.DiagonalBarTopMultiplier;
			DirectionXText = xhhZ93iOjAL.DirectionXText;
			DirectionYText = xhhZ93iOjAL.DirectionYText;
			DirectionOtherText = xhhZ93iOjAL.DirectionOtherText;
			SelectedDirectionParameter = xhhZ93iOjAL.SelectedDirectionParameter;
			GroupRebar = xhhZ93iOjAL.GroupRebar;
			GroupRebarPrefix = ((!string.IsNullOrEmpty(xhhZ93iOjAL.GroupRebarPrefix)) ? xhhZ93iOjAL.GroupRebarPrefix : "Rebar");
			GroupRebarPattern = ((!string.IsNullOrEmpty(xhhZ93iOjAL.GroupRebarPattern)) ? xhhZ93iOjAL.GroupRebarPattern : "{Prefix}_{Level}_{Mark}");
			uxPHZjhdqBf = xhhZ93iOjAL.ConfigFolderPath ?? "";
		}
		catch (Exception)
		{
		}
	}

	public void SaveCurrentSettings()
	{
		try
		{
			BeamDetailingSettings beamDetailingSettings = BeamConfigStorage.jFEsHpmlxjc();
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
			beamDetailingSettings.ExtendTopAddAtConsol = ExtendTopAddAtConsol;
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
					goto IL_00d6;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_00d6;
			IL_00f6:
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
			BeamConfigStorage.Yv9sHdac8VG(beamDetailingSettings);
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				BeamConfigStorage.UwJsHzo049e(beamDetailingSettings, ConfigFolderPath);
			}
			gujHNLRFX4m();
			return;
			IL_00d6:
			beamDetailingSettings.ClosedStirrupHook = (string)obj;
			RebarHookType selectedOpenStirrupHook = SelectedOpenStirrupHook;
			if (selectedOpenStirrupHook != null)
			{
				obj2 = selectedOpenStirrupHook.Name;
				if (obj2 != null)
				{
					goto IL_00f6;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_00f6;
		}
		catch (Exception)
		{
		}
	}

	public void yQVHNyPTcBb()
	{
		BeamDetailingSettings beamDetailingSettings = BeamConfigStorage.XdZsHthQ4US();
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
		ExtendTopAddAtConsol = beamDetailingSettings.ExtendTopAddAtConsol;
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

	private void QH7HNSR707v(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModel> list_5)
	{
		string HgEZ9J1pVyy = rebarSetModel_0.Diameter;
		string s = HgEZ9J1pVyy.Replace("D", "").Replace("T", "").Replace("Φ", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double lt1Z9RsGJuk = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - lt1Z9RsGJuk) < 0.0001);
		if (rebarBarType == null)
		{
			rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => x.Name == HgEZ9J1pVyy);
		}
		if (rebarBarType == null)
		{
			rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		}
		if (rebarBarType == null)
		{
			return;
		}
		double num = 0.0032808398950131233;
		int num2 = rebarSetModel_0.StartSupportIndex;
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = rebarSetModel_0.EndSupportIndex - 1;
		if (num3 >= list_5.Count)
		{
			num3 = list_5.Count - 1;
		}
		if (num3 < num2)
		{
			return;
		}
		for (int num4 = num2; num4 <= num3; num4++)
		{
			if (num4 < 0 || num4 >= list_5.Count)
			{
				continue;
			}
			BeamSpanModel beamSpanModel = list_5[num4];
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double concreteCover = ConcreteCover;
			double concreteCover2 = ConcreteCover;
			double concreteCover3 = ConcreteCover;
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ3;
			XYZ xYZ4;
			if (!(beamElement is FamilyInstance familyInstance))
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ2 = xYZ.CrossProduct(basisZ);
				if (xYZ2.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ2 = xYZ.CrossProduct(basisZ);
				}
				xYZ3 = xYZ2.Normalize();
				xYZ4 = xYZ.CrossProduct(xYZ3).Normalize();
			}
			else
			{
				Transform transform = familyInstance.GetTransform();
				xYZ3 = transform.BasisY.Normalize();
				xYZ4 = transform.BasisZ.Normalize();
			}
			double num5 = beamSpanModel.Width;
			double num6 = 0.0;
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = beamElement.get_Geometry(options);
			double num7 = 9999.0;
			double num8 = -9999.0;
			bool flag = false;
			if (geometryElement != null)
			{
				foreach (GeometryObject item19 in geometryElement)
				{
					if (!(item19 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (!(face is PlanarFace planarFace))
						{
							continue;
						}
						double num9 = planarFace.FaceNormal.DotProduct(xYZ3);
						if (!(Math.Abs(num9) > 0.8))
						{
							continue;
						}
						double num10 = (planarFace.Origin - startPoint).DotProduct(xYZ3);
						if (num9 <= 0.0)
						{
							if (!(num10 >= num7))
							{
								num7 = num10;
							}
						}
						else if (num10 > num8)
						{
							num8 = num10;
						}
						flag = true;
					}
				}
			}
			if (flag && num8 > num7)
			{
				double num11 = num8 - num7;
				if (num11 > 0.01)
				{
					num5 = num11 / num;
					num6 = (num8 + num7) / 2.0;
				}
			}
			double num12 = beamSpanModel.Height;
			if (!(num12 >= 10.0))
			{
				num12 = 500.0;
			}
			double num13 = beamSpanModel.Length * num * 0.5;
			if (!(num13 >= 0.5))
			{
				num13 = 0.5;
			}
			XYZ xyz_ = startPoint + xYZ * num13;
			double num14 = WluHNHyCCji(beamElement, xyz_, bool_22: true);
			double num15 = num14 - num12 * num;
			double num16 = Math.Abs(num14 - num15);
			if (!(num16 <= 0.05))
			{
				double num17 = num16 / num;
				num12 = ((!(Math.Abs(num17 - beamSpanModel.Height) >= 40.0)) ? beamSpanModel.Height : num17);
			}
			double z = (num14 + num15) / 2.0;
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num6;
			double num18 = num5 - 2.0 * concreteCover3;
			double num19 = num12 - concreteCover - concreteCover2;
			if (!(num18 >= 0.0))
			{
				num18 = 100.0;
			}
			if (!(num19 >= 0.0))
			{
				num19 = 200.0;
			}
			double num20 = beamSpanModel.LeftSupportWidth;
			double num21 = beamSpanModel.RightSupportWidth;
			if (num4 > 0)
			{
				num20 = (list_5[num4 - 1].RightSupportWidth + num20) / 2.0;
			}
			if (num4 < list_5.Count - 1)
			{
				double leftSupportWidth = list_5[num4 + 1].LeftSupportWidth;
				num21 = (num21 + leftSupportWidth) / 2.0;
			}
			double num22 = 0.0;
			if (num4 > 0)
			{
				XYZ endPoint = list_5[num4 - 1].EndPoint;
				num22 = Math.Abs((beamSpanModel.StartPoint - endPoint).DotProduct(xYZ)) / num;
			}
			double num23 = ((!(num22 <= num20 + 10.0)) ? ((0.0 - (num22 - num20)) / 2.0) : (num20 / 2.0));
			double num24 = 0.0;
			if (num4 < list_5.Count - 1)
			{
				XYZ endPoint2 = beamSpanModel.EndPoint;
				num24 = Math.Abs((list_5[num4 + 1].StartPoint - endPoint2).DotProduct(xYZ)) / num;
			}
			double length = beamSpanModel.Length;
			double num25 = ((!(num24 <= num21 + 10.0)) ? (length + (num24 - num21) / 2.0) : (length - num21 / 2.0));
			double num26 = num25 - num23;
			List<Tuple<double, double, double, bool, bool, string>> list = new List<Tuple<double, double, double, bool, bool, string>>();
			if (rebarSetModel_0.StirrupDist != StirrupDistributionType.Uniform)
			{
				double num27 = d2tHNC6jF70(num4, bool_22: false);
				double num28 = d2tHNC6jF70(num4 + 1, bool_22: true);
				if (!(num27 > 0.0))
				{
					num27 = num26 / SupportZoneDivisor;
				}
				if (!(num28 > 0.0))
				{
					num28 = num26 / SupportZoneDivisor;
				}
				if (!(SupportRounding <= 0.0))
				{
					num27 = Math.Round(num27 / SupportRounding) * SupportRounding;
					num28 = Math.Round(num28 / SupportRounding) * SupportRounding;
				}
				if (!(num27 >= 50.0))
				{
					num27 = 50.0;
				}
				if (!(num28 >= 50.0))
				{
					num28 = 50.0;
				}
				if (!(num27 + num28 <= num26))
				{
					double num29 = num26 / (num27 + num28) * 0.9;
					num27 *= num29;
					num28 *= num29;
				}
				double num30 = num23 + num27;
				double num31 = num25 - num28;
				List<Tuple<double, double, double, bool, bool, string>> list2 = new List<Tuple<double, double, double, bool, bool, string>>();
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num23 + StirrupOffset, num30, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				double num32 = num30 + rebarSetModel_0.SpacingCenter;
				double num33 = num31 - rebarSetModel_0.SpacingCenter;
				if (!(num33 < num32))
				{
					list2.Add(new Tuple<double, double, double, bool, bool, string>(num32, num33, rebarSetModel_0.SpacingCenter, item4: true, item5: true, "DaiChinh_Nhip"));
				}
				list2.Add(new Tuple<double, double, double, bool, bool, string>(num31, num25 - StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_Goi"));
				List<Tuple<double, double>> list3 = new List<Tuple<double, double>>();
				if (EnableHangerStirrups)
				{
					double FV1Z9GR38rW = 0.0;
					for (int num34 = 0; num34 < num4; num34++)
					{
						FV1Z9GR38rW += list_5[num34].Length;
					}
					double RxvZ9hRhh0S = FV1Z9GR38rW + beamSpanModel.Length;
					List<SecondaryBeamInfo> list4 = rjUHcFxqMRN.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num59 = sb.CenterParam * 304.8;
						return !(num59 < FV1Z9GR38rW) && num59 <= RxvZ9hRhh0S;
					}).ToList();
					if (list4 != null)
					{
						foreach (SecondaryBeamInfo item20 in list4)
						{
							double num35 = item20.CenterParam * 304.8 - FV1Z9GR38rW;
							double num36 = item20.Width / 2.0;
							double num37 = HangerStirrupOffset + (double)(HangerStirrupCount - 1) * HangerStirrupSpacing;
							double item = num35 - num36 - num37;
							double item2 = num35 + num36 + num37;
							list3.Add(new Tuple<double, double>(item, item2));
						}
					}
				}
				foreach (Tuple<double, double, double, bool, bool, string> item21 in list2)
				{
					List<Tuple<double, double>> list5 = new List<Tuple<double, double>>();
					if (!(item21.Item2 <= item21.Item1))
					{
						list5.Add(new Tuple<double, double>(item21.Item1, item21.Item2));
					}
					foreach (Tuple<double, double> item22 in list3)
					{
						List<Tuple<double, double>> list6 = new List<Tuple<double, double>>();
						foreach (Tuple<double, double> item23 in list5)
						{
							double item3 = item23.Item1;
							double item4 = item23.Item2;
							double item5 = item22.Item1;
							double item6 = item22.Item2;
							double num38 = Math.Max(item3, item5);
							double num39 = Math.Min(item4, item6);
							if (num38 >= num39)
							{
								list6.Add(item23);
								continue;
							}
							if (!(num38 - item3 <= 10.0))
							{
								list6.Add(new Tuple<double, double>(item3, num38));
							}
							if (item4 - num39 > 10.0)
							{
								list6.Add(new Tuple<double, double>(num39, item4));
							}
						}
						list5 = list6;
					}
					foreach (Tuple<double, double> item24 in list5)
					{
						bool item7 = !(Math.Abs(item24.Item1 - item21.Item1) >= 1.0) && item21.Item4;
						bool item8 = !(Math.Abs(item24.Item2 - item21.Item2) >= 1.0) && item21.Item5;
						list.Add(new Tuple<double, double, double, bool, bool, string>(item24.Item1, item24.Item2, item21.Item3, item7, item8, item21.Item6));
					}
				}
			}
			else
			{
				Tuple<double, double, double, bool, bool, string> tuple = new Tuple<double, double, double, bool, bool, string>(num23 + StirrupOffset, num25 - StirrupOffset, rebarSetModel_0.SpacingSupport, item4: true, item5: true, "DaiChinh_CauTao");
				List<Tuple<double, double>> list7 = new List<Tuple<double, double>>();
				if (EnableHangerStirrups)
				{
					double XOXZ9bu2n6h = 0.0;
					for (int num40 = 0; num40 < num4; num40++)
					{
						XOXZ9bu2n6h += list_5[num40].Length;
					}
					double MK6Z9vNV5D1 = XOXZ9bu2n6h + beamSpanModel.Length;
					List<SecondaryBeamInfo> list8 = rjUHcFxqMRN.SecondaryBeams?.Where((SecondaryBeamInfo sb) =>
					{
						double num59 = sb.CenterParam * 304.8;
						return !(num59 < XOXZ9bu2n6h) && num59 <= MK6Z9vNV5D1;
					}).ToList();
					if (list8 != null)
					{
						foreach (SecondaryBeamInfo item25 in list8)
						{
							double num41 = item25.CenterParam * 304.8 - XOXZ9bu2n6h;
							double num42 = item25.Width / 2.0;
							double num43 = HangerStirrupOffset + (double)(HangerStirrupCount - 1) * HangerStirrupSpacing;
							double item9 = num41 - num42 - num43;
							double item10 = num41 + num42 + num43;
							list7.Add(new Tuple<double, double>(item9, item10));
						}
					}
				}
				List<Tuple<double, double>> list9 = new List<Tuple<double, double>>();
				if (!(tuple.Item2 <= tuple.Item1))
				{
					list9.Add(new Tuple<double, double>(tuple.Item1, tuple.Item2));
				}
				foreach (Tuple<double, double> item26 in list7)
				{
					List<Tuple<double, double>> list10 = new List<Tuple<double, double>>();
					foreach (Tuple<double, double> item27 in list9)
					{
						double num44 = Math.Max(item27.Item1, item26.Item1);
						double num45 = Math.Min(item27.Item2, item26.Item2);
						if (num44 >= num45)
						{
							list10.Add(item27);
							continue;
						}
						if (!(num44 - item27.Item1 <= 10.0))
						{
							list10.Add(new Tuple<double, double>(item27.Item1, num44));
						}
						if (item27.Item2 - num45 > 10.0)
						{
							list10.Add(new Tuple<double, double>(num45, item27.Item2));
						}
					}
					list9 = list10;
				}
				foreach (Tuple<double, double> item28 in list9)
				{
					bool item11 = Math.Abs(item28.Item1 - tuple.Item1) < 1.0;
					bool item12 = Math.Abs(item28.Item2 - tuple.Item2) < 1.0;
					list.Add(new Tuple<double, double, double, bool, bool, string>(item28.Item1, item28.Item2, rebarSetModel_0.SpacingSupport, item11, item12, "DaiChinh_CauTao"));
				}
			}
			foreach (Tuple<double, double, double, bool, bool, string> item29 in list)
			{
				double item13 = item29.Item1;
				double item14 = item29.Item2;
				double item15 = item29.Item3;
				bool item16 = item29.Item4;
				bool item17 = item29.Item5;
				string item18 = item29.Item6;
				double num46 = item14 - item13;
				if (num46 < 0.0)
				{
					continue;
				}
				XYZ xYZ6 = xYZ5 + xYZ * (item13 * num);
				try
				{
					double num47 = ((rebarBarType == null) ? 8.0 : (rebarBarType.XyyndMBU1Rg() / num));
					if (!(num47 > 0.0))
					{
						num47 = 8.0;
					}
					double num48 = Math.Max(50.0, num18 - num47);
					double num49 = Math.Max(50.0, num19 - num47);
					double num50 = num48 / 2.0 * num;
					double num51 = num49 / 2.0 * num;
					XYZ xYZ7 = xYZ6 - xYZ3 * num50 - xYZ4 * num51;
					XYZ xYZ8 = xYZ6 + xYZ3 * num50 - xYZ4 * num51;
					XYZ xYZ9 = xYZ6 + xYZ3 * num50 + xYZ4 * num51;
					XYZ xYZ10 = xYZ6 - xYZ3 * num50 + xYZ4 * num51;
					List<Curve> list11 = new List<Curve>();
					if (num5 >= 150.0)
					{
						O7VHNnmdOoH(list11, xYZ10, xYZ7);
						O7VHNnmdOoH(list11, xYZ7, xYZ8);
						O7VHNnmdOoH(list11, xYZ8, xYZ9);
						O7VHNnmdOoH(list11, xYZ9, xYZ10);
					}
					else
					{
						XYZ xyz_2 = xYZ6 + xYZ4 * num51;
						XYZ xyz_3 = xYZ6 - xYZ4 * num51;
						O7VHNnmdOoH(list11, xyz_2, xyz_3);
					}
					RebarHookType rebarHookType = rebarSetModel_0.SelectedHookStart;
					RebarHookType rebarHookType2 = rebarSetModel_0.SelectedHookEnd;
					if (rebarHookType == null)
					{
						rebarHookType = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					}
					if (rebarHookType2 == null)
					{
						rebarHookType2 = new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
					}
					bool flag2 = true;
					bool flag3;
					int num52 = ((flag3 = num5 < 150.0) ? 1 : 3);
					if (list11.Count >= num52)
					{
						for (int num53 = 0; num53 < list11.Count; num53++)
						{
							if (list11[num53].Length >= 0.005)
							{
								if (list11.Count <= 1 || num53 >= list11.Count - 1)
								{
									if (!flag3 && list11.Count > 1 && list11[num53].GetEndPoint(1).DistanceTo(list11[0].GetEndPoint(0)) > 0.005)
									{
										flag2 = false;
										break;
									}
									continue;
								}
								Curve curve = list11[num53 + 1];
								if (list11[num53].GetEndPoint(1).DistanceTo(curve.GetEndPoint(0)) > 0.005)
								{
									flag2 = false;
									break;
								}
								continue;
							}
							flag2 = false;
							break;
						}
					}
					else
					{
						flag2 = false;
					}
					if (!flag2)
					{
						continue;
					}
					Rebar rebar = null;
					rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, rebarHookType, rebarHookType2, beamElement, xYZ, list11, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: false);
					if (rebar == null)
					{
						rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType, null, null, beamElement, xYZ, list11, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
					}
					if (rebar != null && !flag3)
					{
						try
						{
							document_1.Regenerate();
							RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
							XYZ xYZ11;
							BoundingBoxXYZ boundingBoxXYZ;
							double num54;
							double num55;
							Parameter parameter;
							Parameter parameter2;
							Parameter parameter3;
							Parameter parameter4;
							int num56;
							double num57;
							if (shapeDrivenAccessor != null)
							{
								xYZ11 = XYZ.Zero;
								boundingBoxXYZ = ((Element)rebar).get_BoundingBox((Autodesk.Revit.DB.View)null);
								if (boundingBoxXYZ != null)
								{
									xYZ11 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
								}
								RebarShape rebarShape = rebarSetModel_0.SelectedShape ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape rebarShape2) => rebarShape2.Name.Contains("M_T1") || rebarShape2.Name.Contains("T1"));
								if (rebarShape != null)
								{
									try
									{
										shapeDrivenAccessor.SetRebarShapeId(rebarShape.Id);
									}
									catch
									{
									}
								}
								num54 = num18 * num;
								num55 = num19 * num;
								parameter = rebar.LookupParameter("A");
								parameter2 = rebar.LookupParameter("B");
								parameter3 = rebar.LookupParameter("C");
								parameter4 = rebar.LookupParameter("D");
								Parameter parameter5 = rebar.LookupParameter("E");
								if (parameter5 == null)
								{
									if (parameter == null || parameter2 == null)
									{
										num56 = 0;
									}
									else
									{
										num56 = ((Math.Abs(parameter.AsDouble() - num55) < Math.Abs(parameter.AsDouble() - num54)) ? 1 : 0);
										if (num56 != 0)
										{
											num57 = num55;
											goto IL_0cc5;
										}
									}
									num57 = num54;
									goto IL_0cc5;
								}
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(num55);
								}
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num55);
								}
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num54);
								}
								if (!parameter5.IsReadOnly)
								{
									parameter5.Set(num54);
								}
								goto IL_0cec;
							}
							goto end_IL_0c1a;
							IL_0cec:
							document_1.Regenerate();
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar).get_BoundingBox((Autodesk.Revit.DB.View)null);
							if (boundingBoxXYZ != null && boundingBoxXYZ2 != null)
							{
								XYZ xYZ12 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
								XYZ xYZ13 = xYZ11 - xYZ12;
								if (!xYZ13.IsZeroLength())
								{
									ElementTransformUtils.MoveElement(document_1, rebar.Id, xYZ13);
								}
							}
							goto end_IL_0c1a;
							IL_0cc5:
							double value = num57;
							double value2 = ((num56 == 0) ? num55 : num54);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(value);
							}
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(value2);
							}
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(value);
							}
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(value2);
							}
							goto IL_0cec;
							end_IL_0c1a:;
						}
						catch
						{
						}
					}
					if (rebar == null)
					{
						continue;
					}
					if (rebarHookType != null)
					{
						Parameter parameter6 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
						if (parameter6 != null && !parameter6.IsReadOnly && parameter6.AsElementId() == ElementId.InvalidElementId)
						{
							parameter6.Set(rebarHookType.Id);
						}
					}
					if (rebarHookType2 != null)
					{
						Parameter parameter7 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
						if (parameter7 != null && !parameter7.IsReadOnly && parameter7.AsElementId() == ElementId.InvalidElementId)
						{
							parameter7.Set(rebarHookType2.Id);
						}
					}
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
					double arrayLength = num46 * num;
					double num58 = item15 * num;
					if (!(num58 >= 0.001))
					{
						num58 = 0.5;
					}
					XYZ normal = shapeDrivenAccessor2.Normal;
					bool barsOnNormalSide = true;
					if (!normal.IsZeroLength())
					{
						barsOnNormalSide = xYZ.DotProduct(normal) >= 0.0;
					}
					shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(num58, arrayLength, barsOnNormalSide, item16, item17);
					try
					{
						rebar.IncludeFirstBar = item16;
					}
					catch
					{
					}
					try
					{
						rebar.IncludeLastBar = item17;
					}
					catch
					{
					}
					UOFHNfHPTce(rebar, beamElement, rebarSetModel_0, item18);
					LFYHZiP9bv5.Add(rebar);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private void soKHNWnZ3wY(Document document_1, RebarSetModel rebarSetModel_0, List<BeamSpanModel> list_5)
	{
		if (!EnableHangerStirrups || rjUHcFxqMRN.SecondaryBeams == null || rjUHcFxqMRN.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		string s = rebarSetModel_0.Diameter.Replace("D", "").Replace("T", "").Replace("Φ", "");
		double result = 8.0;
		double.TryParse(s, out result);
		double w4yZ9QwqVut = result / 304.8;
		RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - w4yZ9QwqVut) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
		if (rebarBarType == null)
		{
			return;
		}
		foreach (SecondaryBeamInfo secondaryBeam in rjUHcFxqMRN.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModel beamSpanModel = null;
			int num4 = -1;
			double num5 = 0.0;
			for (int num6 = 0; num6 < list_5.Count; num6++)
			{
				double num7 = num3 + list_5[num6].Length;
				if (num2 < num3 || !(num2 <= num7))
				{
					num3 = num7;
					continue;
				}
				beamSpanModel = list_5[num6];
				num4 = num6;
				num5 = num2 - num3;
				break;
			}
			if (beamSpanModel == null)
			{
				continue;
			}
			if (num4 == list_5.Count - 1 && beamSpanModel.RightSupportHeight > 0.0)
			{
				double num8 = secondaryBeam.Width;
				if (!(num8 > 0.0))
				{
					num8 = 200.0;
				}
				if (beamSpanModel.Length - num5 <= num8 * 0.6)
				{
					continue;
				}
			}
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ basisZ = XYZ.BasisZ;
			XYZ xYZ2 = xYZ.CrossProduct(basisZ);
			if (xYZ2.IsZeroLength())
			{
				basisZ = XYZ.BasisX;
				xYZ2 = xYZ.CrossProduct(basisZ);
			}
			XYZ xYZ3 = xYZ2.Normalize();
			XYZ xyz_ = xYZ.CrossProduct(xYZ3).Normalize();
			double num9 = beamSpanModel.Width;
			double num10 = beamSpanModel.Height;
			if (!(num9 > 0.0))
			{
				num9 = 200.0;
			}
			if (!(num10 > 0.0))
			{
				num10 = 400.0;
			}
			double concreteCover = ConcreteCover;
			double concreteCover2 = ConcreteCover;
			double concreteCover3 = ConcreteCover;
			double double_ = num9 - 2.0 * concreteCover3;
			double double_2 = num10 - concreteCover - concreteCover2;
			double num11 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: true);
			double num12 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: false);
			double z = (num11 + num12) / 2.0;
			double num13 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num13 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, z) + xYZ3 * num13;
			double num14 = num5;
			double num15 = secondaryBeam.Width / 2.0;
			double double_3 = HangerStirrupSpacing * num;
			RebarHookType rebarHookType_ = rebarSetModel_0.SelectedHookStart ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
			double num16 = num14 - num15 - HangerStirrupOffset;
			if (!(num16 <= 0.0))
			{
				XYZ xyz_2 = xYZ5 + xYZ * (num16 * num);
				LvXHN8GcgMq(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_2, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, HangerStirrupCount, double_3, bool_22: false);
			}
			double num17 = num14 + num15 + HangerStirrupOffset;
			if (num17 < beamSpanModel.Length)
			{
				XYZ xyz_3 = xYZ5 + xYZ * (num17 * num);
				LvXHN8GcgMq(document_1, beamElement, rebarBarType, rebarSetModel_0, xyz_3, xYZ, xYZ3, xyz_, double_, double_2, num9, num, rebarHookType_, HangerStirrupCount, double_3, bool_22: true);
			}
		}
	}

	private Rebar LvXHN8GcgMq(Document document_1, Element element_0, RebarBarType rebarBarType_0, RebarSetModel rebarSetModel_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_20, double double_21, double double_22, double double_23, RebarHookType rebarHookType_3, int int_14, double double_24, bool bool_22)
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
				O7VHNnmdOoH(list, xYZ4, xYZ);
				O7VHNnmdOoH(list, xYZ, xYZ2);
				O7VHNnmdOoH(list, xYZ2, xYZ3);
				O7VHNnmdOoH(list, xYZ3, xYZ4);
			}
			else
			{
				XYZ xyz_4 = xyz_0 + xyz_3 * num2;
				XYZ xyz_5 = xyz_0 - xyz_3 * num2;
				O7VHNnmdOoH(list, xyz_4, xyz_5);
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
					bool barsOnNormalSide = (bool_22 ? flag2 : (!flag2));
					shapeDrivenAccessor2.SetLayoutAsNumberWithSpacing(int_14, double_24, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
				}
				UOFHNfHPTce(rebar, element_0, rebarSetModel_0);
				LFYHZiP9bv5.Add(rebar);
				return rebar;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	private void ilUHN5jlULo(Document document_1, List<BeamSpanModel> list_5)
	{
		if (!EnableDiagonalBars || rjUHcFxqMRN.SecondaryBeams == null || rjUHcFxqMRN.SecondaryBeams.Count == 0)
		{
			return;
		}
		double num = 0.0032808398950131233;
		foreach (SecondaryBeamInfo secondaryBeam in rjUHcFxqMRN.SecondaryBeams)
		{
			double num2 = secondaryBeam.CenterParam * 304.8;
			double num3 = 0.0;
			BeamSpanModel beamSpanModel = null;
			double num4 = 0.0;
			for (int i = 0; i < list_5.Count; i++)
			{
				double num5 = num3 + list_5[i].Length;
				if (num2 < num3 || !(num2 <= num5))
				{
					num3 = num5;
					continue;
				}
				beamSpanModel = list_5[i];
				num4 = num2 - num3;
				break;
			}
			if (beamSpanModel == null)
			{
				continue;
			}
			Element beamElement = beamSpanModel.BeamElement;
			if (beamElement == null)
			{
				continue;
			}
			double num6 = beamSpanModel.Height;
			if (!(num6 > 0.0))
			{
				num6 = 500.0;
			}
			double num8;
			if (num6 < 800.0)
			{
				if (num6 > 600.0)
				{
					double num7 = (num6 - 600.0) / 200.0;
					num8 = 18.0 + num7 * 4.0;
					num8 = ((!(((num8 < 20.0) ? "D18" : "D22") == "D22")) ? 18 : 22);
				}
				else
				{
					num8 = 18.0;
				}
			}
			else
			{
				num8 = 22.0;
			}
			double ztIZ9rCr29i = num8 / 304.8;
			RebarBarType rebarBarType = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType x) => Math.Abs(x.XyyndMBU1Rg() - ztIZ9rCr29i) < 0.0001) ?? new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault();
			if (rebarBarType == null)
			{
				continue;
			}
			XYZ startPoint = beamSpanModel.StartPoint;
			XYZ xYZ = (beamSpanModel.EndPoint - startPoint).Normalize();
			if (xYZ.IsZeroLength())
			{
				xYZ = new XYZ(1.0, 0.0, 0.0);
			}
			XYZ xYZ3;
			if (!(beamElement is FamilyInstance familyInstance))
			{
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ2 = xYZ.CrossProduct(basisZ);
				if (xYZ2.IsZeroLength())
				{
					basisZ = XYZ.BasisX;
					xYZ2 = xYZ.CrossProduct(basisZ);
				}
				xYZ3 = xYZ2.Normalize();
			}
			else
			{
				xYZ3 = familyInstance.GetTransform().BasisY.Normalize();
			}
			double num9 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: true);
			double num10 = WluHNHyCCji(beamElement, startPoint + xYZ * 0.1, bool_22: false);
			double concreteCover = ConcreteCover;
			double concreteCover2 = ConcreteCover;
			double num11 = num9 - (concreteCover + 8.0 + num8 / 2.0) * num;
			double num12 = num10 + (concreteCover2 + 8.0 + num8 / 2.0) * num;
			double num13 = 0.0;
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = beamElement.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ4 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					IntersectionResult intersectionResult = Line.CreateUnbound(startPoint, xYZ).Project(xYZ4);
					if (intersectionResult != null)
					{
						num13 = (xYZ4 - intersectionResult.XYZPoint).DotProduct(xYZ3);
					}
				}
			}
			catch
			{
			}
			double num14 = DiagonalBarBottomMultiplier * num8;
			double a = DiagonalBarAngle * Math.PI / 180.0;
			double num15 = Math.Abs(num11 - num12) * 304.8 / Math.Tan(a);
			double num16 = num4;
			double num17 = secondaryBeam.Width / 2.0;
			double num18 = num16 - num17 - num15 - num14;
			double num19 = num16 - num17 - num15;
			double num20 = num16 - num17;
			double num21 = num16 + num17;
			double num22 = num16 + num17 + num15;
			double num23 = num16 + num17 + num15 + num14;
			double num24 = ((beamSpanModel.Width <= 0.0) ? 200.0 : beamSpanModel.Width);
			double concreteCover3 = ConcreteCover;
			double num25 = 8.0;
			double num26 = (0.0 - num24 / 2.0 + concreteCover3 + num25 + num8 / 2.0) * num;
			XYZ xyz_ = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num18 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ5 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num19 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ6 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num20 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ7 = new XYZ(startPoint.X, startPoint.Y, num12) + xYZ * (num21 * num) + xYZ3 * (num13 + num26);
			XYZ xYZ8 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num22 * num) + xYZ3 * (num13 + num26);
			XYZ xyz_2 = new XYZ(startPoint.X, startPoint.Y, num11) + xYZ * (num23 * num) + xYZ3 * (num13 + num26);
			List<Curve> list = new List<Curve>();
			O7VHNnmdOoH(list, xyz_, xYZ5);
			O7VHNnmdOoH(list, xYZ5, xYZ6);
			O7VHNnmdOoH(list, xYZ6, xYZ7);
			O7VHNnmdOoH(list, xYZ7, xYZ8);
			O7VHNnmdOoH(list, xYZ8, xyz_2);
			if (list.Count < 5)
			{
				continue;
			}
			XYZ norm = xYZ3;
			try
			{
				List<Curve> list2 = uoxHNsDfGgt(list);
				if (list2.Count <= 0)
				{
					continue;
				}
				Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType, null, null, beamElement, norm, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					double num27 = (num24 - 2.0 * concreteCover3 - 2.0 * num25 - num8) * num;
					if (!(num27 <= 0.01))
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(2, num27, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					UOFHNfHPTce(rebar, beamElement);
					LFYHZiP9bv5.Add(rebar);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private void vcZHNuHmLHc(ref double double_20, ref double double_21, int int_14, bool bool_22, double double_22 = 0.0)
	{
		double num = TX7HmIDaNZe(int_14);
		double num2 = JXSHmfXGCts(int_14);
		if (num2 >= 10.0)
		{
			double num3 = ((double_22 <= 0.0) ? ConcreteCover : double_22);
			double num4 = num2 - num3;
			int num5 = ((rjUHcFxqMRN.Spans == null) ? 2 : (rjUHcFxqMRN.Spans.Count + 1));
			bool flag = int_14 == 0 || int_14 >= num5 - 1;
			if (!(!bool_22 & flag) || !ForceBottomBendHook || !(num2 >= 10.0))
			{
				if (num <= 0.0)
				{
					double num6 = double_20 - num4;
					if (num6 <= 0.0)
					{
						double_21 = 0.0;
						return;
					}
					double num7 = Math.Round(num6);
					double_21 = ((num7 >= MinBendLength) ? num7 : MinBendLength);
					return;
				}
				double num8 = num - 2.0 * ConcreteCover;
				if (!(num8 >= MinBendLength))
				{
					num8 = MinBendLength;
				}
				if (!bool_22)
				{
					double num9 = double_20 - num4;
					if (!(num9 > 0.0))
					{
						double_21 = 0.0;
					}
					else
					{
						if (num9 > num8)
						{
							num9 = num8;
						}
						if (!(num9 >= MinBendLength))
						{
							num9 = MinBendLength;
						}
						if (!(num9 <= num8))
						{
							num9 = num8;
						}
						double_21 = Math.Round(num9);
					}
					double_20 = num4 + double_21;
					return;
				}
				double num10 = double_20 - num4;
				if (!(num10 > 0.0))
				{
					double_21 = 0.0;
				}
				else
				{
					if (num10 > num8)
					{
						num10 = num8;
					}
					if (!(num10 >= MinBendLength))
					{
						num10 = MinBendLength;
					}
					if (!(num10 <= num8))
					{
						num10 = num8;
					}
					double_21 = Math.Round(num10);
				}
				double_20 = num4 + double_21;
			}
			else
			{
				double_21 = ((BottomBendLength <= 0.0) ? 200.0 : BottomBendLength);
				double_20 = num4 + double_21;
			}
			return;
		}
		double num11 = rjUHcFxqMRN.BeamHeight;
		if (int_14 >= rjUHcFxqMRN.Spans.Count)
		{
			if (int_14 > 0)
			{
				num11 = rjUHcFxqMRN.Spans[int_14 - 1].Height;
			}
		}
		else
		{
			num11 = rjUHcFxqMRN.Spans[int_14].Height;
		}
		double num12 = num11 - 2.0 * ConcreteCover;
		if (!(num12 >= MinBendLength))
		{
			num12 = MinBendLength;
		}
		double_21 = ((!bool_22) ? 0.0 : Math.Round(num12));
		double_20 = 0.0;
	}

	[CompilerGenerated]
	private double R2qHN14YXcq(int int_14)
	{
		return Math.Floor(ATOH36jk8qS[int_14].X / 130.0);
	}

	[CompilerGenerated]
	private bool GCqHN7woCkO(int int_14)
	{
		if (!CLDH3XOnTcC[int_14].Item2)
		{
			return false;
		}
		return CLDH3XOnTcC[int_14].Item3 == 1;
	}

	[CompilerGenerated]
	private double E0EHNOIDvQc(int int_14)
	{
		return Math.Round(ATOH36jk8qS[int_14].X);
	}

	[CompilerGenerated]
	private double xIYHNqaKXmk(int int_14)
	{
		return Math.Round(ATOH36jk8qS[int_14].Y);
	}

	[CompilerGenerated]
	private double dDSHNg0R76y(int int_14)
	{
		return ATOH36jk8qS[int_14].X;
	}

	[CompilerGenerated]
	private bool vIQHNaaQW4B(int int_14)
	{
		if (CLDH3XOnTcC[int_14].Item2)
		{
			return CLDH3XOnTcC[int_14].Item3 == 1;
		}
		return false;
	}

	[CompilerGenerated]
	private double paMHNKmknja(int int_14)
	{
		return Math.Round(ATOH36jk8qS[int_14].X);
	}

	[CompilerGenerated]
	private bool kliHNE5DtZF(int int_14)
	{
		if (CLDH3XOnTcC[int_14].Item2)
		{
			return false;
		}
		return CLDH3XOnTcC[int_14].Item3 == 1;
	}

	[CompilerGenerated]
	private double w3HHN49Vacu(int int_14)
	{
		return Math.Round(ATOH36jk8qS[int_14].X);
	}

	[CompilerGenerated]
	private double XX5HNoGt9RJ(int int_14)
	{
		return Math.Round(ATOH36jk8qS[int_14].Y);
	}

	[CompilerGenerated]
	private double U0LHNkw8VrB(int int_14)
	{
		return ATOH36jk8qS[int_14].X;
	}

	[CompilerGenerated]
	private double SZFHNAAlymU(int int_14)
	{
		return ATOH36jk8qS[int_14].X;
	}

	[CompilerGenerated]
	private bool LbgHNFoW3DU(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0 == CurrentRebarSet;
	}

	[CompilerGenerated]
	private void calHNYdTHL9(object object_4)
	{
		tkjHmdnnvWB();
	}

	[CompilerGenerated]
	private bool PiPHNdqcxnn(RebarSetModel rebarSetModel_0)
	{
		return rebarSetModel_0.Type == CnkHTCvL5b7;
	}

	[CompilerGenerated]
	private RebarSetModel B9cHNp1NR0d(RebarSetModel rebarSetModel_0)
	{
		return zGuHjjD2PVb(rebarSetModel_0);
	}

	[CompilerGenerated]
	private BeamStructuralStirrupModel JXTHNtbNl3Z(BeamStructuralStirrupModel beamStructuralStirrupModel_2)
	{
		return tTBHjN3MsKL(beamStructuralStirrupModel_2);
	}

	[CompilerGenerated]
	private void t9gHNz4ukUS(object object_4)
	{
		qQsHj36lDYx();
	}

	[CompilerGenerated]
	private void Jg8HcVCmdnA(object object_4)
	{
		WAxHjZMHfWY();
	}

	[CompilerGenerated]
	private void JCsHcnmr5W9(object object_4)
	{
		esyHjTnDB3i();
	}

	[CompilerGenerated]
	private void UMAHcsJeiUt(object object_4)
	{
		iEBHNw8S28y();
	}

	[CompilerGenerated]
	private void oRAHcH0LE3K(object object_4)
	{
		SSIHjb4dy7r(object_4);
	}

	[CompilerGenerated]
	private void OUPHcUIwRAH(object object_4)
	{
		S34HjveiWr9(object_4);
	}

	[CompilerGenerated]
	private void HwnHcLVWnZy(object object_4)
	{
		BEmHjBVEXjA(object_4);
	}

	[CompilerGenerated]
	private void USsHcCL505T(object object_4)
	{
		BrKHjQr1ymv(object_4);
	}

	[CompilerGenerated]
	private void ctSHciK6NcR(object object_4)
	{
		FpdHj60mifY(object_4);
	}

	[CompilerGenerated]
	private void wQHHce54KFU(object object_4)
	{
		bvAHjrMTEtd(object_4);
	}

	[CompilerGenerated]
	private void TJlHclUhSyJ(object object_4)
	{
		MO5HjG2DJ3H(object_4);
	}

	[CompilerGenerated]
	private void sDtHcMAVCc2(object object_4)
	{
		pXYHjh0oqlL(object_4);
	}

	[CompilerGenerated]
	private void Uw4Hc95PtFO(object object_4)
	{
		A59Hjw6jyLx(object_4);
	}

	[CompilerGenerated]
	private void WufHcxeaHg9(object object_4)
	{
		RdUHjJYEdbR();
	}

	[CompilerGenerated]
	private void E9EHcmsVuHQ(object object_4)
	{
		eOGHjXxWFL3(object_4?.ToString());
	}

	[CompilerGenerated]
	private void fBxHcjK0MoX(object object_4)
	{
		ubrHjfCP8ZX();
	}

	[CompilerGenerated]
	private void wW1HcNr0vW4(object object_4)
	{
		ubrHjfCP8ZX(object_4);
	}

	[CompilerGenerated]
	private void mu0Hccs3BxT(object object_4)
	{
		dGmHjIp9mbB();
	}

	[CompilerGenerated]
	private void PUlHcTIBkig(object object_4)
	{
		rjUHcFxqMRN.RebarSets.Clear();
		RefreshRebarList();
	}

	[CompilerGenerated]
	private void IhlHc3KTXs8(object object_4)
	{
		CreateReinforcement();
		(object_4 as Window)?.Close();
	}

	[CompilerGenerated]
	private void GgWHcZx6nVA(object object_4)
	{
		v4pHj0RPf5s();
	}

	[CompilerGenerated]
	private void P9hHcPVuBbW(object object_4)
	{
		KZmHjST4Q2w();
	}

	[CompilerGenerated]
	private void hLBHcRCQG8O(object object_4)
	{
		yRGHju73ky8(object_4);
	}

	[CompilerGenerated]
	private void YemHcJsb1aH(object object_4)
	{
		nJGHjarnNmY(object_4);
	}

	[CompilerGenerated]
	private void qt7HcDdvCIR(object object_4)
	{
		PromoteSecondaryToSupport(object_4);
	}

	[CompilerGenerated]
	private void MueHcbavquP(object object_4)
	{
		eTVHjErNIXo("Support");
	}

	[CompilerGenerated]
	private void UgdHcvoxmDT(object object_4)
	{
		eTVHjErNIXo("Secondary");
	}

	[CompilerGenerated]
	private void P0JHcBXjJf6(object object_4)
	{
		ShvHNiEVsj2();
	}

	[CompilerGenerated]
	private void FWhHcGeXonf(object object_4)
	{
		LVsHj7TQdIE();
	}

	[CompilerGenerated]
	private void sFeHchotS9m(object object_4)
	{
		YZ9Hj1yAWo5(object_4);
	}

	[CompilerGenerated]
	private void qnZHcwPTnoV(object object_4)
	{
		ApplySideBar();
	}

	[CompilerGenerated]
	private void gpRHcQejI6o(object object_4)
	{
		if (System.Windows.MessageBox.Show(Strings.Common_Msg_ConfirmDeleteAllGia, Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo) == MessageBoxResult.Yes)
		{
			V7ZHmYqf5rU();
		}
	}

	[CompilerGenerated]
	private void fuqHc6queJx(object object_4)
	{
		R7oHj2LeNTx();
	}

	[CompilerGenerated]
	private bool Ud1HcrtHwty(RebarSetModel rebarSetModel_0)
	{
		if (rebarSetModel_0.Type != BeamRebarType.BottomAdd)
		{
			return false;
		}
		return rebarSetModel_0.StartSupportIndex >= rjUHcFxqMRN.Spans.Count;
	}

	[CompilerGenerated]
	private bool jWhHc0cqqAb(Window window_0)
	{
		return window_0.DataContext == this;
	}

	[CompilerGenerated]
	private BeamGroupModel yIdHc2E8oBe(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0)
	{
		return rjUHcFxqMRN.BeamGroups.FirstOrDefault((BeamGroupModel g) => g.Index == iqbkLqnvXVwPLQX6p2J4_0.Index);
	}

	[CompilerGenerated]
	private void RQSHcfOu5Rx(object object_4)
	{
		BH0HNNU0FqX();
	}

	[CompilerGenerated]
	private void EDrHcIB2aiL(object object_4)
	{
		ELcHNTP64nL();
	}

	[CompilerGenerated]
	private void hVaHcyQF0KI(object object_4)
	{
		ELcHNTP64nL();
	}

	[CompilerGenerated]
	private void wuMHcShCKfK(object object_4)
	{
		DYEHNZUE5Sv();
	}

	[CompilerGenerated]
	private void V9mHcWoDRaS(object object_4)
	{
		RCnHNP3JFdh();
	}

	[CompilerGenerated]
	private void m19Hc8yfhSG(object object_4)
	{
		sKMHNRwh0A6();
	}

	[CompilerGenerated]
	private void wJiHc54LQ3g(object object_4)
	{
		mbyHNJBcX6J();
	}

	[CompilerGenerated]
	private void jlRHcu1tTDK(object object_4)
	{
		RL3HND6cTtr();
	}

	[CompilerGenerated]
	private void POqHc1VdBjl(object object_4)
	{
		e0EHNbXlipB();
	}

	[CompilerGenerated]
	private void mECHc73SGMX(object object_4)
	{
		sKPHNQuSHBY();
	}

	[CompilerGenerated]
	private void rnyHcO2ZpXe(object object_4)
	{
		exgHN6KPgQf();
	}

	[CompilerGenerated]
	private bool GqRHcqUfn3x(Dictionary<string, object> dictionary_0)
	{
		if (!dictionary_0.ContainsKey("BeamMark"))
		{
			return false;
		}
		return dictionary_0["BeamMark"]?.ToString() == eyfH3m19btJ.Name;
	}

	[CompilerGenerated]
	private bool Yf2HcgNp9di(Dictionary<string, object> dictionary_0)
	{
		if (!dictionary_0.ContainsKey("GroupIndex"))
		{
			return false;
		}
		return Convert.ToInt32(dictionary_0["GroupIndex"]) == eyfH3m19btJ.Index;
	}

	[CompilerGenerated]
	private void pkCHcaL5K9Q(object object_4)
	{
		kYtHNr8vKdY();
	}

	[CompilerGenerated]
	private void TvXHcKofUZI(object object_4)
	{
		iHSHNXdNxD2();
	}

	[CompilerGenerated]
	private bool IlsHcEZdODg(BeamGroupTreeItem beamGroupTreeItem_1)
	{
		if (!beamGroupTreeItem_1.IsSelected || beamGroupTreeItem_1.ItemType != BeamListItemType.Group)
		{
			return false;
		}
		return beamGroupTreeItem_1.GroupIndex != eyfH3m19btJ.Index;
	}

	internal static bool mjt4BrwmoITCASg6j2o6()
	{
		return qX113Twm4csIGZVteNKY == null;
	}
}
