using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public class BeamQuickLayoutViewModel : ObservableObject
{
	public class QNkkx0Zx6OILWOZyEwt0
	{
		[CompilerGenerated]
		private string wupZxryG2aB;

		[CompilerGenerated]
		private string pOcZxXrjP8d;

		private static object FyPUWpXRPEeKAkBh9d3i;

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return wupZxryG2aB;
			}
			[CompilerGenerated]
			set
			{
				wupZxryG2aB = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return pOcZxXrjP8d;
			}
			[CompilerGenerated]
			set
			{
				pOcZxXrjP8d = value;
			}
		}

		internal static bool p4y5jRXRRa3auqyBqX3i()
		{
			return FyPUWpXRPEeKAkBh9d3i == null;
		}
	}

	[CompilerGenerated]
	private readonly ObservableCollection<string> CH3HbxSiGso;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarHookType> vhBHbmx08Ny;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamDetailingViewModel.baeT453yqVIfaHWqkfWy> KClHbjZAQg6;

	private bool C3nHbNQQii9 = true;

	private string bKLHbcc7aT7;

	private int UdhHbTXtVVg = 4;

	private bool mpGHb3thCqf;

	private string Ae5HbZqLZoM;

	private int cmXHbP8YTTu = 4;

	private bool JTfHbRakpm6;

	private string pcQHbJuC5lo;

	private int kMYHbDygDPs = 4;

	private LayerBarDistributionMode cgbHbb5GU5D;

	private string hSxHbvECS2Y = "";

	private bool VxOHbBmKNVZ = true;

	private string OTdHbGVd0TI;

	private int lO2HbhHAw9V = 4;

	private bool sK6HbwNBEoJ;

	private string w7LHbQO5loc;

	private int kQjHb6a6TjA = 4;

	private bool qDeHbrw8gJb;

	private string ITfHbXmhRTK;

	private int xDNHb0g6Qcf = 4;

	private LayerBarDistributionMode DRVHb28kKY3;

	private string GJxHbfxuddp = "";

	private bool ciLHbI40erX = true;

	private string XoeHby1aUh8;

	private int j5CHbSj4tyY = 2;

	private bool ScdHbW4Wlsj;

	private string dAqHb8PZGMM;

	private int t0KHb5sXR51 = 2;

	private bool kEiHbuOWkLn = true;

	private string eHAHb1sq64p;

	private int S6wHb72Fwjm = 2;

	private bool uC7HbOFb6eq;

	private string nxDHbqpTcwR;

	private int DUMHbg4o6ZN = 2;

	private bool xq9HbaHYSwd = true;

	private double YgYHbKMoUdL = 2000.0;

	private bool kQMHbEnZNBZ = true;

	private bool qXfHb4F5LiN = true;

	private bool DqEHboIoag4 = true;

	private bool P69HbktHUqZ = true;

	private bool TRwHbAXGrpV = true;

	private bool jjpHbFBGgXv;

	private double LAQHbYdQwOH = 40.0;

	private double vFvHbdHSmK2 = 40.0;

	private double rSrHbp7LtIc = 50.0;

	private double qhGHbtWIulN = 4.0;

	private double cwvHbzWAilj = 6.0;

	private string B0cHvV8knJp;

	private RebarHookType rcOHvneDF60;

	private StirrupDistributionType NrgHvsq7cFI = StirrupDistributionType.Files3Zone;

	private double ecMHvHC7kCc = 100.0;

	private double icyHvUTlwjO = 200.0;

	private bool QPbHvLNuhEt = true;

	private double V8AHvC4Zx7Z = 2000.0;

	private double KuSHvi5HQRC = 150.0;

	private bool uCAHveobaGX = true;

	private string bCpHvlkQgGD = "";

	private bool dAXHvMiAt83;

	private RebarHookType OdUHv9XoTUq;

	private bool xvoHvx4uVB1;

	private string KjfHvmgubQ6 = "2";

	private string YiAHvjFN9Ag;

	private double F7VHvNrmewI = 300.0;

	private bool TfyHvcBBcDP;

	private double HJuHvTiAOV4 = 450.0;

	private double Dm2Hv3kyHBa = 200.0;

	private string MxqHvZDFO8S;

	private int piHHvP4hU8d = 1;

	[CompilerGenerated]
	private readonly ObservableCollection<int> pGJHvRJ30cV = new ObservableCollection<int> { 1, 2, 3 };

	private bool FwuHvJZpuaf = true;

	private bool mVqHvDqnY9q;

	private string eG6Hvbhm7UW;

	private double EnrHvvgWFPm = 300.0;

	[CompilerGenerated]
	private Action HJPHvBXtxHY;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamQuickLayoutGroupItem> LfXHvGpZgEo = new ObservableCollection<BeamQuickLayoutGroupItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<BeamQuickLayoutLevelItem> Bb0Hvh0yDT5 = new ObservableCollection<BeamQuickLayoutLevelItem>();

	private string NhVHvwZPIP3 = "All";

	[CompilerGenerated]
	private readonly ObservableCollection<QNkkx0Zx6OILWOZyEwt0> bTxHvQ5GpuI = new ObservableCollection<QNkkx0Zx6OILWOZyEwt0>
	{
		new QNkkx0Zx6OILWOZyEwt0
		{
			Value = "McdFirst",
			DisplayName = "Ưu tiên: MCD + MCN lên đầu"
		},
		new QNkkx0Zx6OILWOZyEwt0
		{
			Value = "McnFirst",
			DisplayName = "Ưu tiên: Chỉ MCN (Dầm phụ) lên đầu"
		},
		new QNkkx0Zx6OILWOZyEwt0
		{
			Value = "SectionDesc",
			DisplayName = "Theo Tiết diện (Lớn → Nhỏ)"
		},
		new QNkkx0Zx6OILWOZyEwt0
		{
			Value = "NameAsc",
			DisplayName = "Theo Tên dầm (A → Z)"
		}
	};

	private string XtBHv6a19Su = "McdFirst";

	private bool uPcHvrCZDko = true;

	private bool tRvHvX0159C = true;

	private bool TuOHv0rOR4W = true;

	private bool FkoHv2BWHcF = true;

	private bool BNxHvfnbB2a;

	private double GwpHvI2i5XD = 100.0;

	private bool J5CHvykJeNV;

	private double LhhHvS8Oegu = 100.0;

	private bool GXfHvWHjlMv;

	private double rMyHv8BrE3i = 1000.0;

	private double NFeHv50mITP = 5000.0;

	private bool vkhHvuqT1t5;

	private bool rKXHv1pnoWB;

	private bool Yu6Hv7B8XMs;

	private string RhNHvOFJCFH = "Chế độ: 1 Dầm đại diện / Tên dầm";

	private bool HDNHvqSZBqp;

	private string BAPHvgeQEXt = "";

	[CompilerGenerated]
	private readonly ICommand memHvaicQSA;

	[CompilerGenerated]
	private readonly ICommand LJqHvKpKH44;

	[CompilerGenerated]
	private readonly ICommand O08HvEHaZO7;

	[CompilerGenerated]
	private readonly ICommand c9XHv4lU3NO;

	[CompilerGenerated]
	private readonly ICommand D1VHvoZEv9p;

	[CompilerGenerated]
	private Action PqAHvkTTEby;

	[CompilerGenerated]
	private Action<BeamQuickLayoutViewModel> W3FHvAMWWlF;

	[CompilerGenerated]
	private Action<int, BeamShopDetailMode> zO9HvFHEy7P;

	[CompilerGenerated]
	private readonly ICommand JaaHvYexXbj;

	[CompilerGenerated]
	private readonly ICommand visHvdIiGZ2;

	[CompilerGenerated]
	private readonly ICommand wJKHvpROCsJ;

	[CompilerGenerated]
	private readonly ICommand XJaHvtdiPJf;

	[CompilerGenerated]
	private readonly ICommand T7ZHvztGcgX;

	[CompilerGenerated]
	private readonly ICommand HgbHBV20cLZ;

	[CompilerGenerated]
	private readonly ICommand gd5HBnoYZX0;

	private object LyJHBsOuYwI;

	[CompilerGenerated]
	private bool pt4HBHXVhQU;

	[CompilerGenerated]
	private readonly ICommand toPHBUxWs5v;

	[CompilerGenerated]
	private readonly ICommand tipHBLSKWka;

	private string npwHBC0Tn4a;

	[CompilerGenerated]
	private readonly ObservableCollection<string> srDHBi9h1Pb = new ObservableCollection<string>();

	private string HtXHBe6F5eF;

	private string q3fHBl4C6vG;

	private bool tvaHBMeXpgQ;

	[CompilerGenerated]
	private readonly ICommand a0bHB9UuM8r;

	[CompilerGenerated]
	private readonly ICommand zFsHBx17g1P;

	[CompilerGenerated]
	private readonly ICommand DORHBmHAIvv;

	private static object a235qewj2Vtfwoj66uIh;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return CH3HbxSiGso;
		}
	}

	public ObservableCollection<RebarHookType> StirrupHookTypes
	{
		[CompilerGenerated]
		get
		{
			return vhBHbmx08Ny;
		}
	}

	public ObservableCollection<BeamDetailingViewModel.baeT453yqVIfaHWqkfWy> StirrupDistributionTypes
	{
		[CompilerGenerated]
		get
		{
			return KClHbjZAQg6;
		}
	}

	public bool IsTopMainL1
	{
		get
		{
			return C3nHbNQQii9;
		}
		set
		{
			C3nHbNQQii9 = value;
			OnPropertyChanged("IsTopMainL1");
			LcyHDXwTdJh();
		}
	}

	public string TopMainL1Diameter
	{
		get
		{
			return bKLHbcc7aT7;
		}
		set
		{
			bKLHbcc7aT7 = value;
			OnPropertyChanged("TopMainL1Diameter");
			OnPropertyChanged("TopMainDiameter");
			LcyHDXwTdJh();
		}
	}

	public int TopMainL1Quantity
	{
		get
		{
			return UdhHbTXtVVg;
		}
		set
		{
			UdhHbTXtVVg = value;
			OnPropertyChanged("TopMainL1Quantity");
			OnPropertyChanged("TopMainQuantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsTopMainL2
	{
		get
		{
			return mpGHb3thCqf;
		}
		set
		{
			mpGHb3thCqf = value;
			OnPropertyChanged("IsTopMainL2");
			LcyHDXwTdJh();
		}
	}

	public string TopMainL2Diameter
	{
		get
		{
			return Ae5HbZqLZoM;
		}
		set
		{
			Ae5HbZqLZoM = value;
			OnPropertyChanged("TopMainL2Diameter");
			LcyHDXwTdJh();
		}
	}

	public int TopMainL2Quantity
	{
		get
		{
			return cmXHbP8YTTu;
		}
		set
		{
			cmXHbP8YTTu = value;
			OnPropertyChanged("TopMainL2Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsTopMainL3
	{
		get
		{
			return JTfHbRakpm6;
		}
		set
		{
			JTfHbRakpm6 = value;
			OnPropertyChanged("IsTopMainL3");
			LcyHDXwTdJh();
		}
	}

	public string TopMainL3Diameter
	{
		get
		{
			return pcQHbJuC5lo;
		}
		set
		{
			pcQHbJuC5lo = value;
			OnPropertyChanged("TopMainL3Diameter");
			LcyHDXwTdJh();
		}
	}

	public int TopMainL3Quantity
	{
		get
		{
			return kMYHbDygDPs;
		}
		set
		{
			kMYHbDygDPs = value;
			OnPropertyChanged("TopMainL3Quantity");
			LcyHDXwTdJh();
		}
	}

	public string TopMainDiameter => TopMainL1Diameter;

	public int TopMainQuantity => TopMainL1Quantity;

	public LayerBarDistributionMode TopLayer2DistributionMode
	{
		get
		{
			return cgbHbb5GU5D;
		}
		set
		{
			if (cgbHbb5GU5D != value)
			{
				cgbHbb5GU5D = value;
				OnPropertyChanged("TopLayer2DistributionMode");
				OnPropertyChanged("TopLayer2ModeShortText");
				OnPropertyChanged("TopLayer2ModeTooltip");
				LcyHDXwTdJh();
			}
		}
	}

	public string TopLayer2CustomCols
	{
		get
		{
			return hSxHbvECS2Y;
		}
		set
		{
			if (!(hSxHbvECS2Y == value))
			{
				hSxHbvECS2Y = value ?? "";
				OnPropertyChanged("TopLayer2CustomCols");
				OnPropertyChanged("TopLayer2ModeTooltip");
				LcyHDXwTdJh();
			}
		}
	}

	public string TopLayer2ModeShortText => cgbHbb5GU5D switch
	{
		LayerBarDistributionMode.EvenColumns => "Đều", 
		LayerBarDistributionMode.CustomPick => "Pick", 
		_ => "2B", 
	};

	public string TopLayer2ModeTooltip
	{
		get
		{
			int int_ = Math.Max(2, TopMainL1Quantity);
			int int_2;
			if (ApplyTopMain && IsTopMainL2)
			{
				int_2 = TopMainL2Quantity;
			}
			else
			{
				int_2 = ((!ApplyTopAdd || !IsTopAddL2) ? TopMainL2Quantity : TopAddL2Quantity);
			}
			string value = LayerBarDistributionHelper.ushnD5Q2iyc(LayerBarDistributionHelper.C6NnDWvBwBM(int_, int_2, cgbHbb5GU5D, hSxHbvECS2Y));
			return $"Kiểu rải thép Lớp trên L2/L3: {LayerBarDistributionHelper.EHUnDu51s2o(cgbHbb5GU5D)}\nVị trí cột hiện tại: [{value}]\n(Bấm để chuyển: Dồn 2 phía → Chia đều → Chọn vị trí trên mặt cắt)";
		}
	}

	public bool IsBottomMainL1
	{
		get
		{
			return VxOHbBmKNVZ;
		}
		set
		{
			VxOHbBmKNVZ = value;
			OnPropertyChanged("IsBottomMainL1");
			LcyHDXwTdJh();
		}
	}

	public string BottomMainL1Diameter
	{
		get
		{
			return OTdHbGVd0TI;
		}
		set
		{
			OTdHbGVd0TI = value;
			OnPropertyChanged("BottomMainL1Diameter");
			OnPropertyChanged("BottomMainDiameter");
			LcyHDXwTdJh();
		}
	}

	public int BottomMainL1Quantity
	{
		get
		{
			return lO2HbhHAw9V;
		}
		set
		{
			lO2HbhHAw9V = value;
			OnPropertyChanged("BottomMainL1Quantity");
			OnPropertyChanged("BottomMainQuantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsBottomMainL2
	{
		get
		{
			return sK6HbwNBEoJ;
		}
		set
		{
			sK6HbwNBEoJ = value;
			OnPropertyChanged("IsBottomMainL2");
			LcyHDXwTdJh();
		}
	}

	public string BottomMainL2Diameter
	{
		get
		{
			return w7LHbQO5loc;
		}
		set
		{
			w7LHbQO5loc = value;
			OnPropertyChanged("BottomMainL2Diameter");
			LcyHDXwTdJh();
		}
	}

	public int BottomMainL2Quantity
	{
		get
		{
			return kQjHb6a6TjA;
		}
		set
		{
			kQjHb6a6TjA = value;
			OnPropertyChanged("BottomMainL2Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsBottomMainL3
	{
		get
		{
			return qDeHbrw8gJb;
		}
		set
		{
			qDeHbrw8gJb = value;
			OnPropertyChanged("IsBottomMainL3");
			LcyHDXwTdJh();
		}
	}

	public string BottomMainL3Diameter
	{
		get
		{
			return ITfHbXmhRTK;
		}
		set
		{
			ITfHbXmhRTK = value;
			OnPropertyChanged("BottomMainL3Diameter");
			LcyHDXwTdJh();
		}
	}

	public int BottomMainL3Quantity
	{
		get
		{
			return xDNHb0g6Qcf;
		}
		set
		{
			xDNHb0g6Qcf = value;
			OnPropertyChanged("BottomMainL3Quantity");
			LcyHDXwTdJh();
		}
	}

	public string BottomMainDiameter => BottomMainL1Diameter;

	public int BottomMainQuantity => BottomMainL1Quantity;

	public LayerBarDistributionMode BottomLayer2DistributionMode
	{
		get
		{
			return DRVHb28kKY3;
		}
		set
		{
			if (DRVHb28kKY3 != value)
			{
				DRVHb28kKY3 = value;
				OnPropertyChanged("BottomLayer2DistributionMode");
				OnPropertyChanged("BottomLayer2ModeShortText");
				OnPropertyChanged("BottomLayer2ModeTooltip");
				LcyHDXwTdJh();
			}
		}
	}

	public string BottomLayer2CustomCols
	{
		get
		{
			return GJxHbfxuddp;
		}
		set
		{
			if (!(GJxHbfxuddp == value))
			{
				GJxHbfxuddp = value ?? "";
				OnPropertyChanged("BottomLayer2CustomCols");
				OnPropertyChanged("BottomLayer2ModeTooltip");
				LcyHDXwTdJh();
			}
		}
	}

	public string BottomLayer2ModeShortText => DRVHb28kKY3 switch
	{
		LayerBarDistributionMode.EvenColumns => "Đều", 
		LayerBarDistributionMode.CustomPick => "Pick", 
		_ => "2B", 
	};

	public string BottomLayer2ModeTooltip
	{
		get
		{
			int int_ = Math.Max(2, BottomMainL1Quantity);
			int int_2;
			if (ApplyBottomMain && IsBottomMainL2)
			{
				int_2 = BottomMainL2Quantity;
			}
			else
			{
				int_2 = ((!ApplyBottomAdd || !IsBottomAddL2) ? BottomMainL2Quantity : BottomAddL2Quantity);
			}
			string value = LayerBarDistributionHelper.ushnD5Q2iyc(LayerBarDistributionHelper.C6NnDWvBwBM(int_, int_2, DRVHb28kKY3, GJxHbfxuddp));
			return $"Kiểu rải thép Lớp dưới L2/L3: {LayerBarDistributionHelper.EHUnDu51s2o(DRVHb28kKY3)}\nVị trí cột hiện tại: [{value}]\n(Bấm để chuyển: Dồn 2 phía → Chia đều → Chọn vị trí trên mặt cắt)";
		}
	}

	public bool IsTopAddL1
	{
		get
		{
			return ciLHbI40erX;
		}
		set
		{
			ciLHbI40erX = value;
			OnPropertyChanged("IsTopAddL1");
			LcyHDXwTdJh();
		}
	}

	public string TopAddL1Diameter
	{
		get
		{
			return XoeHby1aUh8;
		}
		set
		{
			XoeHby1aUh8 = value;
			OnPropertyChanged("TopAddL1Diameter");
			LcyHDXwTdJh();
		}
	}

	public int TopAddL1Quantity
	{
		get
		{
			return j5CHbSj4tyY;
		}
		set
		{
			j5CHbSj4tyY = value;
			OnPropertyChanged("TopAddL1Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsTopAddL2
	{
		get
		{
			return ScdHbW4Wlsj;
		}
		set
		{
			ScdHbW4Wlsj = value;
			OnPropertyChanged("IsTopAddL2");
			LcyHDXwTdJh();
		}
	}

	public string TopAddL2Diameter
	{
		get
		{
			return dAqHb8PZGMM;
		}
		set
		{
			dAqHb8PZGMM = value;
			OnPropertyChanged("TopAddL2Diameter");
			LcyHDXwTdJh();
		}
	}

	public int TopAddL2Quantity
	{
		get
		{
			return t0KHb5sXR51;
		}
		set
		{
			t0KHb5sXR51 = value;
			OnPropertyChanged("TopAddL2Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsBottomAddL1
	{
		get
		{
			return kEiHbuOWkLn;
		}
		set
		{
			kEiHbuOWkLn = value;
			OnPropertyChanged("IsBottomAddL1");
			LcyHDXwTdJh();
		}
	}

	public string BottomAddL1Diameter
	{
		get
		{
			return eHAHb1sq64p;
		}
		set
		{
			eHAHb1sq64p = value;
			OnPropertyChanged("BottomAddL1Diameter");
			LcyHDXwTdJh();
		}
	}

	public int BottomAddL1Quantity
	{
		get
		{
			return S6wHb72Fwjm;
		}
		set
		{
			S6wHb72Fwjm = value;
			OnPropertyChanged("BottomAddL1Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsBottomAddL2
	{
		get
		{
			return uC7HbOFb6eq;
		}
		set
		{
			uC7HbOFb6eq = value;
			OnPropertyChanged("IsBottomAddL2");
			LcyHDXwTdJh();
		}
	}

	public string BottomAddL2Diameter
	{
		get
		{
			return nxDHbqpTcwR;
		}
		set
		{
			nxDHbqpTcwR = value;
			OnPropertyChanged("BottomAddL2Diameter");
			LcyHDXwTdJh();
		}
	}

	public int BottomAddL2Quantity
	{
		get
		{
			return DUMHbg4o6ZN;
		}
		set
		{
			DUMHbg4o6ZN = value;
			OnPropertyChanged("BottomAddL2Quantity");
			LcyHDXwTdJh();
		}
	}

	public bool IsLimitAddRebar
	{
		get
		{
			return xq9HbaHYSwd;
		}
		set
		{
			xq9HbaHYSwd = value;
			OnPropertyChanged("IsLimitAddRebar");
		}
	}

	public double AddRebarLimit
	{
		get
		{
			return YgYHbKMoUdL;
		}
		set
		{
			YgYHbKMoUdL = value;
			OnPropertyChanged("AddRebarLimit");
		}
	}

	public bool ApplyTopMain
	{
		get
		{
			return kQMHbEnZNBZ;
		}
		set
		{
			kQMHbEnZNBZ = value;
			OnPropertyChanged("ApplyTopMain");
			LcyHDXwTdJh();
		}
	}

	public bool ApplyBottomMain
	{
		get
		{
			return qXfHb4F5LiN;
		}
		set
		{
			qXfHb4F5LiN = value;
			OnPropertyChanged("ApplyBottomMain");
			LcyHDXwTdJh();
		}
	}

	public bool ApplyTopAdd
	{
		get
		{
			return DqEHboIoag4;
		}
		set
		{
			DqEHboIoag4 = value;
			OnPropertyChanged("ApplyTopAdd");
			LcyHDXwTdJh();
		}
	}

	public bool ApplyBottomAdd
	{
		get
		{
			return P69HbktHUqZ;
		}
		set
		{
			P69HbktHUqZ = value;
			OnPropertyChanged("ApplyBottomAdd");
			LcyHDXwTdJh();
		}
	}

	public bool ApplyStirrup
	{
		get
		{
			return TRwHbAXGrpV;
		}
		set
		{
			TRwHbAXGrpV = value;
			OnPropertyChanged("ApplyStirrup");
			LcyHDXwTdJh();
		}
	}

	public bool AnchorAtBeamHeight
	{
		get
		{
			return jjpHbFBGgXv;
		}
		set
		{
			jjpHbFBGgXv = value;
			OnPropertyChanged("AnchorAtBeamHeight");
		}
	}

	public double TopAnchorMultiplier
	{
		get
		{
			return LAQHbYdQwOH;
		}
		set
		{
			LAQHbYdQwOH = value;
			OnPropertyChanged("TopAnchorMultiplier");
		}
	}

	public double BottomAnchorMultiplier
	{
		get
		{
			return vFvHbdHSmK2;
		}
		set
		{
			vFvHbdHSmK2 = value;
			OnPropertyChanged("BottomAnchorMultiplier");
		}
	}

	public double ConcreteCover
	{
		get
		{
			return rSrHbp7LtIc;
		}
		set
		{
			rSrHbp7LtIc = value;
			OnPropertyChanged("ConcreteCover");
			LcyHDXwTdJh();
		}
	}

	public double SupportReinforcementDivisor
	{
		get
		{
			return qhGHbtWIulN;
		}
		set
		{
			qhGHbtWIulN = value;
			OnPropertyChanged("SupportReinforcementDivisor");
		}
	}

	public double MidspanReinforcementDivisor
	{
		get
		{
			return cwvHbzWAilj;
		}
		set
		{
			cwvHbzWAilj = value;
			OnPropertyChanged("MidspanReinforcementDivisor");
		}
	}

	public string StirrupDiameter
	{
		get
		{
			return B0cHvV8knJp;
		}
		set
		{
			B0cHvV8knJp = value;
			OnPropertyChanged("StirrupDiameter");
		}
	}

	public RebarHookType StirrupHook
	{
		get
		{
			return rcOHvneDF60;
		}
		set
		{
			rcOHvneDF60 = value;
			OnPropertyChanged("StirrupHook");
		}
	}

	public StirrupDistributionType StirrupDistribution
	{
		get
		{
			return NrgHvsq7cFI;
		}
		set
		{
			NrgHvsq7cFI = value;
			OnPropertyChanged("StirrupDistribution");
		}
	}

	public double StirrupSpacingSupport
	{
		get
		{
			return ecMHvHC7kCc;
		}
		set
		{
			ecMHvHC7kCc = value;
			OnPropertyChanged("StirrupSpacingSupport");
		}
	}

	public double StirrupSpacingCenter
	{
		get
		{
			return icyHvUTlwjO;
		}
		set
		{
			icyHvUTlwjO = value;
			OnPropertyChanged("StirrupSpacingCenter");
		}
	}

	public bool IsSmartStirrup
	{
		get
		{
			return QPbHvLNuhEt;
		}
		set
		{
			QPbHvLNuhEt = value;
			OnPropertyChanged("IsSmartStirrup");
		}
	}

	public double SmartStirrupLimit
	{
		get
		{
			return V8AHvC4Zx7Z;
		}
		set
		{
			V8AHvC4Zx7Z = value;
			OnPropertyChanged("SmartStirrupLimit");
		}
	}

	public double SmartStirrupSpacing
	{
		get
		{
			return KuSHvi5HQRC;
		}
		set
		{
			KuSHvi5HQRC = value;
			OnPropertyChanged("SmartStirrupSpacing");
		}
	}

	public bool ApplyStructuralStirrup
	{
		get
		{
			return uCAHveobaGX;
		}
		set
		{
			uCAHveobaGX = value;
			OnPropertyChanged("ApplyStructuralStirrup");
			LcyHDXwTdJh();
		}
	}

	public string VerticalStirrupIndices
	{
		get
		{
			return bCpHvlkQgGD;
		}
		set
		{
			bCpHvlkQgGD = value;
			OnPropertyChanged("VerticalStirrupIndices");
			LcyHDXwTdJh();
		}
	}

	public bool UseClosedStirrup
	{
		get
		{
			return dAXHvMiAt83;
		}
		set
		{
			dAXHvMiAt83 = value;
			OnPropertyChanged("UseClosedStirrup");
			LcyHDXwTdJh();
		}
	}

	public RebarHookType StructuralStirrupHook
	{
		get
		{
			return OdUHv9XoTUq;
		}
		set
		{
			OdUHv9XoTUq = value;
			OnPropertyChanged("StructuralStirrupHook");
		}
	}

	public bool ApplyHorizontalStirrup
	{
		get
		{
			return xvoHvx4uVB1;
		}
		set
		{
			xvoHvx4uVB1 = value;
			OnPropertyChanged("ApplyHorizontalStirrup");
			LcyHDXwTdJh();
		}
	}

	public string HorizontalStirrupIndices
	{
		get
		{
			return KjfHvmgubQ6;
		}
		set
		{
			KjfHvmgubQ6 = value;
			OnPropertyChanged("HorizontalStirrupIndices");
			LcyHDXwTdJh();
		}
	}

	public string HorizontalStirrupDiameter
	{
		get
		{
			return YiAHvjFN9Ag;
		}
		set
		{
			YiAHvjFN9Ag = value;
			OnPropertyChanged("HorizontalStirrupDiameter");
		}
	}

	public double HorizontalStirrupSpacing
	{
		get
		{
			return F7VHvNrmewI;
		}
		set
		{
			F7VHvNrmewI = value;
			OnPropertyChanged("HorizontalStirrupSpacing");
		}
	}

	public bool ApplySideBar
	{
		get
		{
			return TfyHvcBBcDP;
		}
		set
		{
			TfyHvcBBcDP = value;
			OnPropertyChanged("ApplySideBar");
			LcyHDXwTdJh();
		}
	}

	public double SideBarMinHeight
	{
		get
		{
			return HJuHvTiAOV4;
		}
		set
		{
			HJuHvTiAOV4 = value;
			OnPropertyChanged("SideBarMinHeight");
		}
	}

	public double SideBarAnchor
	{
		get
		{
			return Dm2Hv3kyHBa;
		}
		set
		{
			Dm2Hv3kyHBa = value;
			OnPropertyChanged("SideBarAnchor");
		}
	}

	public string SideBarDiameter
	{
		get
		{
			return MxqHvZDFO8S;
		}
		set
		{
			MxqHvZDFO8S = value;
			OnPropertyChanged("SideBarDiameter");
			LcyHDXwTdJh();
		}
	}

	public int SideBarLayers
	{
		get
		{
			return piHHvP4hU8d;
		}
		set
		{
			piHHvP4hU8d = Math.Max(1, Math.Min(3, value));
			OnPropertyChanged("SideBarLayers");
			LcyHDXwTdJh();
		}
	}

	public ObservableCollection<int> SideBarLayerOptions
	{
		[CompilerGenerated]
		get
		{
			return pGJHvRJ30cV;
		}
	}

	public bool ApplySideBarTie
	{
		get
		{
			return FwuHvJZpuaf;
		}
		set
		{
			FwuHvJZpuaf = value;
			OnPropertyChanged("ApplySideBarTie");
			LcyHDXwTdJh();
		}
	}

	public bool SideBarSplitPerSpan
	{
		get
		{
			return mVqHvDqnY9q;
		}
		set
		{
			mVqHvDqnY9q = value;
			OnPropertyChanged("SideBarSplitPerSpan");
		}
	}

	public string SideBarTieDiameter
	{
		get
		{
			return eG6Hvbhm7UW;
		}
		set
		{
			eG6Hvbhm7UW = value;
			OnPropertyChanged("SideBarTieDiameter");
		}
	}

	public double SideBarTieSpacing
	{
		get
		{
			return EnrHvvgWFPm;
		}
		set
		{
			EnrHvvgWFPm = value;
			OnPropertyChanged("SideBarTieSpacing");
		}
	}

	public Action OnSectionPreviewInvalidated
	{
		[CompilerGenerated]
		get
		{
			return HJPHvBXtxHY;
		}
		[CompilerGenerated]
		set
		{
			HJPHvBXtxHY = value;
		}
	}

	public ObservableCollection<BeamQuickLayoutGroupItem> BeamGroups
	{
		[CompilerGenerated]
		get
		{
			return LfXHvGpZgEo;
		}
	}

	public ObservableCollection<BeamQuickLayoutLevelItem> LevelGroups
	{
		[CompilerGenerated]
		get
		{
			return Bb0Hvh0yDT5;
		}
	}

	public string DrawModeFilter
	{
		get
		{
			return NhVHvwZPIP3;
		}
		set
		{
			if (NhVHvwZPIP3 != value)
			{
				NhVHvwZPIP3 = value ?? "All";
				OnPropertyChanged("DrawModeFilter");
				OnPropertyChanged("IsDrawFilterAll");
				OnPropertyChanged("IsDrawFilterMcdMcn");
				OnPropertyChanged("IsDrawFilterMcnOnly");
				Y8hHDWQ6eXQ();
			}
		}
	}

	public bool IsDrawFilterAll => string.Equals(NhVHvwZPIP3, "All", StringComparison.OrdinalIgnoreCase);

	public bool IsDrawFilterMcdMcn => string.Equals(NhVHvwZPIP3, "McdMcn", StringComparison.OrdinalIgnoreCase);

	public bool IsDrawFilterMcnOnly => string.Equals(NhVHvwZPIP3, "McnOnly", StringComparison.OrdinalIgnoreCase);

	public ObservableCollection<QNkkx0Zx6OILWOZyEwt0> SortOptions
	{
		[CompilerGenerated]
		get
		{
			return bTxHvQ5GpuI;
		}
	}

	public string SelectedSortMode
	{
		get
		{
			return XtBHv6a19Su;
		}
		set
		{
			if (XtBHv6a19Su != value && !string.IsNullOrEmpty(value))
			{
				XtBHv6a19Su = value;
				OnPropertyChanged("SelectedSortMode");
				Y8hHDWQ6eXQ();
			}
		}
	}

	public bool Filter1Span2Col
	{
		get
		{
			return uPcHvrCZDko;
		}
		set
		{
			uPcHvrCZDko = value;
			OnPropertyChanged("Filter1Span2Col");
			Y8hHDWQ6eXQ();
		}
	}

	public bool Filter1Span2Beam
	{
		get
		{
			return tRvHvX0159C;
		}
		set
		{
			tRvHvX0159C = value;
			OnPropertyChanged("Filter1Span2Beam");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterMultiBeamOnly
	{
		get
		{
			return TuOHv0rOR4W;
		}
		set
		{
			TuOHv0rOR4W = value;
			OnPropertyChanged("FilterMultiBeamOnly");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterMultiMixed
	{
		get
		{
			return FkoHv2BWHcF;
		}
		set
		{
			FkoHv2BWHcF = value;
			OnPropertyChanged("FilterMultiMixed");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterWidthMinEnabled
	{
		get
		{
			return BNxHvfnbB2a;
		}
		set
		{
			BNxHvfnbB2a = value;
			OnPropertyChanged("FilterWidthMinEnabled");
			Y8hHDWQ6eXQ();
		}
	}

	public double FilterWidthMin
	{
		get
		{
			return GwpHvI2i5XD;
		}
		set
		{
			GwpHvI2i5XD = value;
			OnPropertyChanged("FilterWidthMin");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterWidthMaxEnabled
	{
		get
		{
			return J5CHvykJeNV;
		}
		set
		{
			J5CHvykJeNV = value;
			OnPropertyChanged("FilterWidthMaxEnabled");
			Y8hHDWQ6eXQ();
		}
	}

	public double FilterWidthMax
	{
		get
		{
			return LhhHvS8Oegu;
		}
		set
		{
			LhhHvS8Oegu = value;
			OnPropertyChanged("FilterWidthMax");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterLengthRangeEnabled
	{
		get
		{
			return GXfHvWHjlMv;
		}
		set
		{
			GXfHvWHjlMv = value;
			OnPropertyChanged("FilterLengthRangeEnabled");
			Y8hHDWQ6eXQ();
		}
	}

	public double FilterLengthMin
	{
		get
		{
			return rMyHv8BrE3i;
		}
		set
		{
			rMyHv8BrE3i = value;
			OnPropertyChanged("FilterLengthMin");
			Y8hHDWQ6eXQ();
		}
	}

	public double FilterLengthMax
	{
		get
		{
			return NFeHv50mITP;
		}
		set
		{
			NFeHv50mITP = value;
			OnPropertyChanged("FilterLengthMax");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterAlreadyConfigured
	{
		get
		{
			return vkhHvuqT1t5;
		}
		set
		{
			vkhHvuqT1t5 = value;
			OnPropertyChanged("FilterAlreadyConfigured");
			Y8hHDWQ6eXQ();
		}
	}

	public bool FilterNotConfigured
	{
		get
		{
			return rKXHv1pnoWB;
		}
		set
		{
			rKXHv1pnoWB = value;
			OnPropertyChanged("FilterNotConfigured");
			Y8hHDWQ6eXQ();
		}
	}

	public bool ApplyAllIdenticalBeams
	{
		get
		{
			return Yu6Hv7B8XMs;
		}
		set
		{
			if (Yu6Hv7B8XMs != value)
			{
				Yu6Hv7B8XMs = value;
				if (Yu6Hv7B8XMs)
				{
					LC7HD2kC8pu();
				}
				OnPropertyChanged("ApplyAllIdenticalBeams");
				OnPropertyChanged("RepresentativeModeHintText");
				Y8hHDWQ6eXQ();
			}
		}
	}

	public string RepresentativeModeHintText
	{
		get
		{
			if (!Yu6Hv7B8XMs)
			{
				return "Đang bật chế độ 1 dầm đại diện: Gom các dầm trùng tên (VD: D2Y-3 có 6 dầm chỉ hiện 1 dầm đại diện). Tích chọn nếu muốn bố trí hết tất cả dầm giống nhau.";
			}
			return "Đang bật Bố trí hết các dầm giống nhau: Hiển thị và áp dụng cốt thép cho toàn bộ các dầm trùng tên trên mặt bằng.";
		}
	}

	public string ModeBadgeHeaderText
	{
		get
		{
			return RhNHvOFJCFH;
		}
		set
		{
			RhNHvOFJCFH = value;
			OnPropertyChanged("ModeBadgeHeaderText");
		}
	}

	public string QuickRebarSummaryText => $"Thép chủ: {TopMainL1Quantity}{TopMainL1Diameter} + {BottomMainL1Quantity}{BottomMainL1Diameter} • Đai: {StirrupDiameter}a{StirrupSpacingSupport:F0}/{StirrupSpacingCenter:F0}";

	public string BeamCountText
	{
		get
		{
			return BAPHvgeQEXt;
		}
		set
		{
			BAPHvgeQEXt = value;
			OnPropertyChanged("BeamCountText");
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return memHvaicQSA;
		}
	}

	public ICommand UnselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return LJqHvKpKH44;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return O08HvEHaZO7;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return c9XHv4lU3NO;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return D1VHvoZEv9p;
		}
	}

	public Action OnSelectionChanged
	{
		[CompilerGenerated]
		get
		{
			return PqAHvkTTEby;
		}
		[CompilerGenerated]
		set
		{
			PqAHvkTTEby = value;
		}
	}

	public Action<BeamQuickLayoutViewModel> OnApply
	{
		[CompilerGenerated]
		get
		{
			return W3FHvAMWWlF;
		}
		[CompilerGenerated]
		set
		{
			W3FHvAMWWlF = value;
		}
	}

	public Action<int, BeamShopDetailMode> OnDetailModeChanged
	{
		[CompilerGenerated]
		get
		{
			return zO9HvFHEy7P;
		}
		[CompilerGenerated]
		set
		{
			zO9HvFHEy7P = value;
		}
	}

	public ICommand SetSelectedDrawModeMcdMcnCommand
	{
		[CompilerGenerated]
		get
		{
			return JaaHvYexXbj;
		}
	}

	public ICommand SetSelectedDrawModeMcnOnlyCommand
	{
		[CompilerGenerated]
		get
		{
			return visHvdIiGZ2;
		}
	}

	public ICommand SetSelectedDrawModeNoneCommand
	{
		[CompilerGenerated]
		get
		{
			return wJKHvpROCsJ;
		}
	}

	public ICommand CycleRowDrawModeCommand
	{
		[CompilerGenerated]
		get
		{
			return XJaHvtdiPJf;
		}
	}

	public ICommand SetDrawFilterAllCommand
	{
		[CompilerGenerated]
		get
		{
			return T7ZHvztGcgX;
		}
	}

	public ICommand SetDrawFilterMcdMcnCommand
	{
		[CompilerGenerated]
		get
		{
			return HgbHBV20cLZ;
		}
	}

	public ICommand SetDrawFilterMcnOnlyCommand
	{
		[CompilerGenerated]
		get
		{
			return gd5HBnoYZX0;
		}
	}

	public object ActiveSelectedItem
	{
		get
		{
			return LyJHBsOuYwI;
		}
		set
		{
			LyJHBsOuYwI = value;
			if (!HDNHvqSZBqp)
			{
				OnSelectionChanged?.Invoke();
			}
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return pt4HBHXVhQU;
		}
		[CompilerGenerated]
		private set
		{
			pt4HBHXVhQU = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return toPHBUxWs5v;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return tipHBLSKWka;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return npwHBC0Tn4a;
		}
		set
		{
			npwHBC0Tn4a = value;
			OnPropertyChanged("ConfigFolderPath");
			IZTHD5UJ1tt();
			C9HHDgKO0SR();
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return srDHBi9h1Pb;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return HtXHBe6F5eF;
		}
		set
		{
			if (!(HtXHBe6F5eF != value))
			{
				return;
			}
			HtXHBe6F5eF = value;
			OnPropertyChanged("SelectedConfigItem");
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
			SelectedConfigName = value;
			if (!tvaHBMeXpgQ && !string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				string text = Path.Combine(ConfigFolderPath, value + ".quickcfg");
				if (File.Exists(text))
				{
					cdkHDaFCKIH(text, bool_37: false);
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return q3fHBl4C6vG;
		}
		set
		{
			if (q3fHBl4C6vG != value)
			{
				q3fHBl4C6vG = value;
				OnPropertyChanged("SelectedConfigName");
			}
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return a0bHB9UuM8r;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return zFsHBx17g1P;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return DORHBmHAIvv;
		}
	}

	public void RxpHD6kxnlO()
	{
		int int_ = Math.Max(2, TopMainL1Quantity);
		int int_2;
		if (ApplyTopMain && IsTopMainL2)
		{
			int_2 = TopMainL2Quantity;
		}
		else
		{
			int_2 = ((ApplyTopAdd && IsTopAddL2) ? TopAddL2Quantity : TopMainL2Quantity);
		}
		if (cgbHbb5GU5D != LayerBarDistributionMode.BunchedSides)
		{
			if (cgbHbb5GU5D != LayerBarDistributionMode.EvenColumns)
			{
				TopLayer2DistributionMode = LayerBarDistributionMode.BunchedSides;
				return;
			}
			if (string.IsNullOrWhiteSpace(hSxHbvECS2Y))
			{
				List<int> ilist_ = LayerBarDistributionHelper.C6NnDWvBwBM(int_, int_2, LayerBarDistributionMode.EvenColumns);
				hSxHbvECS2Y = LayerBarDistributionHelper.ushnD5Q2iyc(ilist_);
				OnPropertyChanged("TopLayer2CustomCols");
			}
			TopLayer2DistributionMode = LayerBarDistributionMode.CustomPick;
		}
		else
		{
			TopLayer2DistributionMode = LayerBarDistributionMode.EvenColumns;
		}
	}

	public void lxMHDri3ImT()
	{
		int int_ = Math.Max(2, BottomMainL1Quantity);
		int int_2;
		if (ApplyBottomMain && IsBottomMainL2)
		{
			int_2 = BottomMainL2Quantity;
		}
		else
		{
			int_2 = ((ApplyBottomAdd && IsBottomAddL2) ? BottomAddL2Quantity : BottomMainL2Quantity);
		}
		if (DRVHb28kKY3 == LayerBarDistributionMode.BunchedSides)
		{
			BottomLayer2DistributionMode = LayerBarDistributionMode.EvenColumns;
		}
		else if (DRVHb28kKY3 == LayerBarDistributionMode.EvenColumns)
		{
			if (string.IsNullOrWhiteSpace(GJxHbfxuddp))
			{
				List<int> ilist_ = LayerBarDistributionHelper.C6NnDWvBwBM(int_, int_2, LayerBarDistributionMode.EvenColumns);
				GJxHbfxuddp = LayerBarDistributionHelper.ushnD5Q2iyc(ilist_);
				OnPropertyChanged("BottomLayer2CustomCols");
			}
			BottomLayer2DistributionMode = LayerBarDistributionMode.CustomPick;
		}
		else
		{
			BottomLayer2DistributionMode = LayerBarDistributionMode.BunchedSides;
		}
	}

	public void LcyHDXwTdJh()
	{
		OnPropertyChanged("TopLayer2ModeTooltip");
		OnPropertyChanged("BottomLayer2ModeTooltip");
		OnSectionPreviewInvalidated?.Invoke();
	}

	internal static string qFYHD0CosrM(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0)
	{
		if (iqbkLqnvXVwPLQX6p2J4_0 != null)
		{
			string text = (iqbkLqnvXVwPLQX6p2J4_0.LevelName ?? "").Trim();
			string text2 = (iqbkLqnvXVwPLQX6p2J4_0.Name ?? "").Trim();
			return text + "||" + text2;
		}
		return "";
	}

	private void LC7HD2kC8pu()
	{
		HashSet<string> hashSet = new HashSet<string>(BeamGroups.Where((BeamQuickLayoutGroupItem x) => x?.IsSelected ?? false).Select(qFYHD0CosrM), StringComparer.OrdinalIgnoreCase);
		foreach (BeamQuickLayoutGroupItem beamGroup in BeamGroups)
		{
			if (beamGroup != null)
			{
				string text = qFYHD0CosrM(beamGroup);
				if (!string.IsNullOrEmpty(text) && hashSet.Contains(text))
				{
					beamGroup.t8nnv2549dl(bool_4: true);
				}
			}
		}
	}

	public void tl3HDfMa0w5(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0, BeamShopDetailMode beamShopDetailMode_0)
	{
		if (iqbkLqnvXVwPLQX6p2J4_0 == null)
		{
			return;
		}
		string b = qFYHD0CosrM(iqbkLqnvXVwPLQX6p2J4_0);
		foreach (BeamQuickLayoutGroupItem beamGroup in BeamGroups)
		{
			if (beamGroup != null && string.Equals(qFYHD0CosrM(beamGroup), b, StringComparison.OrdinalIgnoreCase))
			{
				beamGroup.LnZnvf6Iq8R(beamShopDetailMode_0);
				OnDetailModeChanged?.Invoke(beamGroup.Index, beamShopDetailMode_0);
			}
		}
		foreach (BeamQuickLayoutLevelItem levelGroup in LevelGroups)
		{
			levelGroup.ukxnvpRQGAs();
		}
	}

	public void iCCHDIXoyVC(BeamShopDetailMode beamShopDetailMode_0)
	{
		List<BeamQuickLayoutGroupItem> list = (from g in LevelGroups.SelectMany((BeamQuickLayoutLevelItem lg) => lg.Groups)
			where g.IsSelected
			select g).ToList();
		if (list.Count == 0 && ActiveSelectedItem is BeamQuickLayoutGroupItem item)
		{
			list.Add(item);
		}
		foreach (BeamQuickLayoutGroupItem item2 in list)
		{
			item2.LnZnvf6Iq8R(beamShopDetailMode_0);
			tl3HDfMa0w5(item2, beamShopDetailMode_0);
		}
		if (!IsDrawFilterAll)
		{
			Y8hHDWQ6eXQ();
		}
	}

	public void cTvHDyEG73m(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0)
	{
		if (iqbkLqnvXVwPLQX6p2J4_0 != null)
		{
			BeamShopDetailMode beamShopDetailMode = ((iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode == BeamShopDetailMode.McdAndMcn) ? BeamShopDetailMode.McnOnly : ((iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode == BeamShopDetailMode.McnOnly) ? BeamShopDetailMode.None : BeamShopDetailMode.McdAndMcn));
			iqbkLqnvXVwPLQX6p2J4_0.LnZnvf6Iq8R(beamShopDetailMode);
			tl3HDfMa0w5(iqbkLqnvXVwPLQX6p2J4_0, beamShopDetailMode);
			if (!IsDrawFilterAll)
			{
				Y8hHDWQ6eXQ();
			}
		}
	}

	private List<BeamQuickLayoutGroupItem> UNuHDSv26BZ(IEnumerable<BeamQuickLayoutGroupItem> ienumerable_0, BeamNaturalStringComparer jq9eSNUkApKxZnwih9c7_0)
	{
		string a = XtBHv6a19Su ?? "McdFirst";
		if (!string.Equals(a, "McnFirst", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.Equals(a, "SectionDesc", StringComparison.OrdinalIgnoreCase))
			{
				if (!string.Equals(a, "NameAsc", StringComparison.OrdinalIgnoreCase))
				{
					return ienumerable_0.OrderBy((BeamQuickLayoutGroupItem x) => (x.ShopDetailMode != BeamShopDetailMode.McdAndMcn) ? ((x.ShopDetailMode == BeamShopDetailMode.McnOnly) ? 1 : 2) : 0).ThenBy((BeamQuickLayoutGroupItem x) => x.Name, jq9eSNUkApKxZnwih9c7_0).ThenBy((BeamQuickLayoutGroupItem x) => x.SameNameOrderIndex)
						.ToList();
				}
				return ienumerable_0.OrderBy((BeamQuickLayoutGroupItem x) => x.Name, jq9eSNUkApKxZnwih9c7_0).ThenBy((BeamQuickLayoutGroupItem x) => x.SameNameOrderIndex).ToList();
			}
			return (from x in ienumerable_0
				orderby x.Width * x.Height descending, x.Height descending
				select x).ThenBy((BeamQuickLayoutGroupItem x) => x.Name, jq9eSNUkApKxZnwih9c7_0).ThenBy((BeamQuickLayoutGroupItem x) => x.SameNameOrderIndex).ToList();
		}
		return ienumerable_0.OrderBy((BeamQuickLayoutGroupItem x) =>
		{
			if (x.ShopDetailMode == BeamShopDetailMode.McnOnly)
			{
				return 0;
			}
			return (x.ShopDetailMode == BeamShopDetailMode.McdAndMcn) ? 1 : 2;
		}).ThenBy((BeamQuickLayoutGroupItem x) => x.Name, jq9eSNUkApKxZnwih9c7_0).ThenBy((BeamQuickLayoutGroupItem x) => x.SameNameOrderIndex)
			.ToList();
	}

	public void Y8hHDWQ6eXQ()
	{
		HDNHvqSZBqp = true;
		try
		{
			LevelGroups.Clear();
			foreach (IGrouping<string, BeamQuickLayoutGroupItem> item in BeamGroups.Where((BeamQuickLayoutGroupItem x) => x != null).GroupBy(qFYHD0CosrM, StringComparer.OrdinalIgnoreCase))
			{
				List<BeamQuickLayoutGroupItem> list = item.OrderBy((BeamQuickLayoutGroupItem x) => x.Index).ToList();
				int count = list.Count;
				for (int num = 0; num < count; num++)
				{
					list[num].SameNameCount = count;
					list[num].SameNameOrderIndex = num + 1;
					list[num].IsRepresentativeMode = !Yu6Hv7B8XMs;
					list[num].DetailModeChangedCallback = (BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0, BeamShopDetailMode beamShopDetailMode_0) =>
					{
						tl3HDfMa0w5(iqbkLqnvXVwPLQX6p2J4_0, beamShopDetailMode_0);
					};
				}
			}
			foreach (IGrouping<string, BeamQuickLayoutGroupItem> item2 in from g in BeamGroups.Where((BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0) =>
				{
					if (iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "1S2C" && !Filter1Span2Col)
					{
						return false;
					}
					if (iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "1S2B" && !Filter1Span2Beam)
					{
						return false;
					}
					if (iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "MSB" && !FilterMultiBeamOnly)
					{
						return false;
					}
					if (iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "MSM" && !FilterMultiMixed)
					{
						return false;
					}
					if (IsDrawFilterMcdMcn && iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode != BeamShopDetailMode.McdAndMcn)
					{
						return false;
					}
					if (!IsDrawFilterMcnOnly || iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode == BeamShopDetailMode.McnOnly)
					{
						if (FilterWidthMinEnabled && !(iqbkLqnvXVwPLQX6p2J4_0.Width >= FilterWidthMin))
						{
							return false;
						}
						if (FilterWidthMaxEnabled && !(iqbkLqnvXVwPLQX6p2J4_0.Width <= FilterWidthMax))
						{
							return false;
						}
						if (FilterLengthRangeEnabled && (iqbkLqnvXVwPLQX6p2J4_0.TotalLength <= FilterLengthMin || iqbkLqnvXVwPLQX6p2J4_0.TotalLength >= FilterLengthMax))
						{
							return false;
						}
						if (FilterAlreadyConfigured && iqbkLqnvXVwPLQX6p2J4_0.HasRebarConfig)
						{
							return false;
						}
						if (FilterNotConfigured && !iqbkLqnvXVwPLQX6p2J4_0.HasRebarConfig)
						{
							return false;
						}
						return true;
					}
					return false;
				}).ToList()
				group g by g.LevelName ?? "Unknown" into g
				orderby g.Key
				select g)
			{
				BeamQuickLayoutLevelItem yxtpLnvYVGo9bRElfMc = new BeamQuickLayoutLevelItem
				{
					LevelName = item2.Key,
					TotalRawCount = item2.Count(),
					IsRepresentativeMode = !Yu6Hv7B8XMs
				};
				yxtpLnvYVGo9bRElfMc.SelectionChangedCallback = () =>
				{
					XMjHD8KUHnQ();
					OnSelectionChanged?.Invoke();
				};
				BeamNaturalStringComparer jq9eSNUkApKxZnwih9c7_ = new BeamNaturalStringComparer();
				List<BeamQuickLayoutGroupItem> ienumerable_ = (Yu6Hv7B8XMs ? item2.ToList() : item2.GroupBy(qFYHD0CosrM, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, BeamQuickLayoutGroupItem> bucket) =>
				{
					BeamQuickLayoutGroupItem qbkLqnvXVwPLQX6p2J = (from x in bucket
						orderby x.HasRebarConfig ? 1 : 0 descending, x.IsSelected ? 1 : 0 descending, x.Index
						select x).First();
					bool flag = bucket.Any((BeamQuickLayoutGroupItem x) => x.IsSelected);
					foreach (BeamQuickLayoutGroupItem item3 in bucket)
					{
						item3.t8nnv2549dl((item3 == qbkLqnvXVwPLQX6p2J) & flag);
					}
					return qbkLqnvXVwPLQX6p2J;
				}).ToList());
				foreach (BeamQuickLayoutGroupItem item4 in UNuHDSv26BZ(ienumerable_, jq9eSNUkApKxZnwih9c7_))
				{
					item4.SelectionChangedCallback = () =>
					{
						XMjHD8KUHnQ();
						OnSelectionChanged?.Invoke();
					};
					yxtpLnvYVGo9bRElfMc.Groups.Add(item4);
				}
				LevelGroups.Add(yxtpLnvYVGo9bRElfMc);
			}
			XMjHD8KUHnQ();
		}
		finally
		{
			HDNHvqSZBqp = false;
		}
	}

	public void XMjHD8KUHnQ()
	{
		int num = 0;
		int num2 = 0;
		foreach (BeamQuickLayoutLevelItem levelGroup in LevelGroups)
		{
			foreach (BeamQuickLayoutGroupItem group in levelGroup.Groups)
			{
				num++;
				if (group.IsSelected)
				{
					num2++;
				}
			}
		}
		int count = BeamGroups.Count;
		if (Yu6Hv7B8XMs)
		{
			BeamCountText = $"Đã chọn {num2} / {num} dầm";
			ModeBadgeHeaderText = $"Chế độ: Tất cả dầm trùng tên ({num} dầm)";
		}
		else
		{
			BeamCountText = $"Đã chọn {num2} / {num} dầm đại diện (Tổng {count} CK)";
			ModeBadgeHeaderText = $"Chế độ: 1 Dầm đại diện / Tên dầm ({num} nhóm)";
		}
		OnPropertyChanged("QuickRebarSummaryText");
	}

	public BeamQuickLayoutViewModel(ObservableCollection<string> observableCollection_8, ObservableCollection<RebarHookType> observableCollection_9, ObservableCollection<BeamDetailingViewModel.baeT453yqVIfaHWqkfWy> observableCollection_10)
	{
		CH3HbxSiGso = observableCollection_8;
		vhBHbmx08Ny = observableCollection_9;
		KClHbjZAQg6 = observableCollection_10;
		TopMainL1Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		TopMainL2Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		TopMainL3Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		BottomMainL1Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		BottomMainL2Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		BottomMainL3Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		TopAddL1Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		BottomAddL1Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		TopAddL2Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		BottomAddL2Diameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("20")) ?? observableCollection_8.FirstOrDefault();
		StirrupDiameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("8") || d.Contains("6")) ?? observableCollection_8.FirstOrDefault();
		HorizontalStirrupDiameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("8") || d.Contains("6")) ?? StirrupDiameter;
		SideBarDiameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("12") || d.Contains("14") || d.Contains("10")) ?? observableCollection_8.FirstOrDefault();
		SideBarTieDiameter = observableCollection_8.FirstOrDefault((string d) => d.Contains("8") || d.Contains("6")) ?? StirrupDiameter;
		memHvaicQSA = new BeamRelayCommand((object object_3) =>
		{
			foreach (BeamQuickLayoutLevelItem levelGroup in LevelGroups)
			{
				Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
				levelGroup.SelectionChangedCallback = null;
				foreach (BeamQuickLayoutGroupItem group in levelGroup.Groups)
				{
					if (group.IsVisible)
					{
						group.IsSelected = true;
					}
				}
				levelGroup.IsSelected = true;
				levelGroup.SelectionChangedCallback = selectionChangedCallback;
			}
			XMjHD8KUHnQ();
			OnSelectionChanged?.Invoke();
		});
		LJqHvKpKH44 = new BeamRelayCommand((object object_3) =>
		{
			foreach (BeamQuickLayoutLevelItem levelGroup2 in LevelGroups)
			{
				Action selectionChangedCallback = levelGroup2.SelectionChangedCallback;
				levelGroup2.SelectionChangedCallback = null;
				foreach (BeamQuickLayoutGroupItem group2 in levelGroup2.Groups)
				{
					if (group2.IsVisible)
					{
						group2.IsSelected = false;
					}
				}
				levelGroup2.IsSelected = false;
				levelGroup2.SelectionChangedCallback = selectionChangedCallback;
			}
			XMjHD8KUHnQ();
			OnSelectionChanged?.Invoke();
		});
		toPHBUxWs5v = new BeamRelayCommand((object object_3) =>
		{
			IsConfirmed = true;
			pTpHDOFa92C();
			if (OnApply == null)
			{
				(object_3 as Window)?.Close();
			}
			else
			{
				OnApply(this);
			}
		});
		tipHBLSKWka = new BeamRelayCommand((object object_3) =>
		{
			IsConfirmed = false;
			(object_3 as Window)?.Close();
		});
		O08HvEHaZO7 = new BeamRelayCommand((object object_3) =>
		{
			JrMHDKSqnlo();
		});
		c9XHv4lU3NO = new BeamRelayCommand((object object_3) =>
		{
			DlJHDEK3JLG();
		});
		D1VHvoZEv9p = new BeamRelayCommand((object object_3) =>
		{
			gtpHD4psnJW();
		});
		a0bHB9UuM8r = new BeamRelayCommand((object object_3) =>
		{
			NieHDuSLqw3();
		});
		zFsHBx17g1P = new BeamRelayCommand((object object_3) =>
		{
			xE0HD1DaKle();
		});
		JaaHvYexXbj = new BeamRelayCommand((object object_3) =>
		{
			iCCHDIXoyVC(BeamShopDetailMode.McdAndMcn);
		});
		visHvdIiGZ2 = new BeamRelayCommand((object object_3) =>
		{
			iCCHDIXoyVC(BeamShopDetailMode.McnOnly);
		});
		wJKHvpROCsJ = new BeamRelayCommand((object object_3) =>
		{
			iCCHDIXoyVC(BeamShopDetailMode.None);
		});
		XJaHvtdiPJf = new BeamRelayCommand((object object_3) =>
		{
			cTvHDyEG73m(object_3 as BeamQuickLayoutGroupItem);
		});
		T7ZHvztGcgX = new BeamRelayCommand((object object_3) =>
		{
			DrawModeFilter = "All";
		});
		HgbHBV20cLZ = new BeamRelayCommand((object object_3) =>
		{
			DrawModeFilter = "McdMcn";
		});
		gd5HBnoYZX0 = new BeamRelayCommand((object object_3) =>
		{
			DrawModeFilter = "McnOnly";
		});
		DORHBmHAIvv = new BeamRelayCommand((object object_3) =>
		{
			jXJHD7j9n5x();
		});
	}

	public void IZTHD5UJ1tt()
	{
		tvaHBMeXpgQ = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
			{
				string[] files = Directory.GetFiles(ConfigFolderPath, "*.quickcfg");
				foreach (string path in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path));
				}
			}
			if (!SavedConfigs.Contains(selectedConfigName))
			{
				if (SavedConfigs.Count > 0)
				{
					SelectedConfigName = SavedConfigs[0];
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		catch
		{
		}
		finally
		{
			tvaHBMeXpgQ = false;
		}
	}

	private void NieHDuSLqw3()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Vui long chon thu muc cau hinh hop le truoc.", "Thong bao");
			return;
		}
		if (!string.IsNullOrWhiteSpace(SelectedConfigName))
		{
			try
			{
				string string_ = Path.Combine(ConfigFolderPath, SelectedConfigName + ".quickcfg");
				RemHDqusLft(string_, bool_37: false);
				IZTHD5UJ1tt();
				SelectedConfigItem = SelectedConfigName;
				System.Windows.MessageBox.Show("Da them cau hinh '" + SelectedConfigName + "' thanh cong.", "Thong bao");
				return;
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Loi: " + ex.Message);
				return;
			}
		}
		System.Windows.MessageBox.Show("Vui long nhap ten template.", "Thong bao");
	}

	private void xE0HD1DaKle()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			System.Windows.MessageBox.Show("Vui long chon thu muc cau hinh hop le truoc.", "Thong bao");
			return;
		}
		string text = SelectedConfigItem;
		if (string.IsNullOrEmpty(text))
		{
			text = SelectedConfigName;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			System.Windows.MessageBox.Show("Vui long chon hoac nhap ten template can cap nhat.", "Thong bao");
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, text + ".quickcfg");
			RemHDqusLft(string_, bool_37: false);
			IZTHD5UJ1tt();
			SelectedConfigItem = text;
			System.Windows.MessageBox.Show("Da cap nhat cau hinh '" + text + "' thanh cong.", "Thong bao");
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi: " + ex.Message);
		}
	}

	private void jXJHD7j9n5x()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath) || string.IsNullOrEmpty(SelectedConfigItem) || System.Windows.MessageBox.Show("Ban co chac muon xoa cau hinh '" + SelectedConfigItem + "'?", "Xac nhan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			string path = Path.Combine(ConfigFolderPath, SelectedConfigItem + ".quickcfg");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			IZTHD5UJ1tt();
			SelectedConfigItem = SavedConfigs.FirstOrDefault();
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show("Loi: " + ex.Message);
		}
	}

	public void pTpHDOFa92C()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			return;
		}
		try
		{
			string string_ = Path.Combine(ConfigFolderPath, "BeamQuickLayoutSettings.json");
			RemHDqusLft(string_, bool_37: true);
		}
		catch
		{
		}
	}

	public void RemHDqusLft(string string_25, bool bool_37)
	{
		try
		{
			if (File.Exists(string_25))
			{
				File.Delete(string_25);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				["ApplyTopMain"] = ApplyTopMain,
				["IsTopMainL1"] = IsTopMainL1,
				["TopMainL1Diameter"] = TopMainL1Diameter ?? "",
				["TopMainL1Quantity"] = TopMainL1Quantity,
				["IsTopMainL2"] = IsTopMainL2,
				["TopMainL2Diameter"] = TopMainL2Diameter ?? "",
				["TopMainL2Quantity"] = TopMainL2Quantity,
				["IsTopMainL3"] = IsTopMainL3,
				["TopMainL3Diameter"] = TopMainL3Diameter ?? "",
				["TopMainL3Quantity"] = TopMainL3Quantity,
				["ApplyBottomMain"] = ApplyBottomMain,
				["IsBottomMainL1"] = IsBottomMainL1,
				["BottomMainL1Diameter"] = BottomMainL1Diameter ?? "",
				["BottomMainL1Quantity"] = BottomMainL1Quantity,
				["IsBottomMainL2"] = IsBottomMainL2,
				["BottomMainL2Diameter"] = BottomMainL2Diameter ?? "",
				["BottomMainL2Quantity"] = BottomMainL2Quantity,
				["IsBottomMainL3"] = IsBottomMainL3,
				["BottomMainL3Diameter"] = BottomMainL3Diameter ?? "",
				["BottomMainL3Quantity"] = BottomMainL3Quantity,
				["ApplyTopAdd"] = ApplyTopAdd,
				["IsTopAddL1"] = IsTopAddL1,
				["TopAddL1Diameter"] = TopAddL1Diameter ?? "",
				["TopAddL1Quantity"] = TopAddL1Quantity,
				["IsTopAddL2"] = IsTopAddL2,
				["TopAddL2Diameter"] = TopAddL2Diameter ?? "",
				["TopAddL2Quantity"] = TopAddL2Quantity,
				["ApplyBottomAdd"] = ApplyBottomAdd,
				["IsBottomAddL1"] = IsBottomAddL1,
				["BottomAddL1Diameter"] = BottomAddL1Diameter ?? "",
				["BottomAddL1Quantity"] = BottomAddL1Quantity,
				["IsBottomAddL2"] = IsBottomAddL2,
				["BottomAddL2Diameter"] = BottomAddL2Diameter ?? "",
				["BottomAddL2Quantity"] = BottomAddL2Quantity,
				["TopLayer2DistributionMode"] = TopLayer2DistributionMode.ToString(),
				["TopLayer2CustomCols"] = TopLayer2CustomCols ?? "",
				["BottomLayer2DistributionMode"] = BottomLayer2DistributionMode.ToString(),
				["BottomLayer2CustomCols"] = BottomLayer2CustomCols ?? "",
				["IsLimitAddRebar"] = IsLimitAddRebar,
				["AddRebarLimit"] = AddRebarLimit,
				["ApplyStirrup"] = ApplyStirrup,
				["StirrupDiameter"] = StirrupDiameter ?? ""
			};
			RebarHookType stirrupHook = StirrupHook;
			object obj;
			if (stirrupHook == null)
			{
				obj = null;
			}
			else
			{
				obj = stirrupHook.Name;
				if (obj != null)
				{
					goto IL_0432;
				}
			}
			obj = "";
			goto IL_0432;
			IL_052c:
			object obj2;
			dictionary["StructuralStirrupHook"] = obj2;
			dictionary["ApplyHorizontalStirrup"] = ApplyHorizontalStirrup;
			dictionary["HorizontalStirrupIndices"] = HorizontalStirrupIndices ?? "";
			dictionary["HorizontalStirrupDiameter"] = HorizontalStirrupDiameter ?? "";
			dictionary["HorizontalStirrupSpacing"] = HorizontalStirrupSpacing;
			dictionary["ApplySideBar"] = ApplySideBar;
			dictionary["SideBarMinHeight"] = SideBarMinHeight;
			dictionary["SideBarAnchor"] = SideBarAnchor;
			dictionary["SideBarDiameter"] = SideBarDiameter ?? "";
			dictionary["SideBarLayers"] = SideBarLayers;
			dictionary["ApplySideBarTie"] = ApplySideBarTie;
			dictionary["SideBarSplitPerSpan"] = SideBarSplitPerSpan;
			dictionary["SideBarTieDiameter"] = SideBarTieDiameter ?? "";
			dictionary["SideBarTieSpacing"] = SideBarTieSpacing;
			dictionary["SelectedSortMode"] = SelectedSortMode ?? "McdFirst";
			dictionary["AnchorAtBeamHeight"] = AnchorAtBeamHeight;
			dictionary["TopAnchorMultiplier"] = TopAnchorMultiplier;
			dictionary["BottomAnchorMultiplier"] = BottomAnchorMultiplier;
			dictionary["ConcreteCover"] = ConcreteCover;
			dictionary["SupportReinforcementDivisor"] = SupportReinforcementDivisor;
			dictionary["MidspanReinforcementDivisor"] = MidspanReinforcementDivisor;
			Dictionary<string, object> dictionary2 = dictionary;
			if (bool_37)
			{
				dictionary2["Filter1Span2Col"] = Filter1Span2Col;
				dictionary2["Filter1Span2Beam"] = Filter1Span2Beam;
				dictionary2["FilterMultiBeamOnly"] = FilterMultiBeamOnly;
				dictionary2["FilterMultiMixed"] = FilterMultiMixed;
				dictionary2["FilterWidthMinEnabled"] = FilterWidthMinEnabled;
				dictionary2["FilterWidthMin"] = FilterWidthMin;
				dictionary2["FilterWidthMaxEnabled"] = FilterWidthMaxEnabled;
				dictionary2["FilterWidthMax"] = FilterWidthMax;
				dictionary2["FilterAlreadyConfigured"] = FilterAlreadyConfigured;
				dictionary2["FilterNotConfigured"] = FilterNotConfigured;
				dictionary2["FilterLengthRangeEnabled"] = FilterLengthRangeEnabled;
				dictionary2["FilterLengthMin"] = FilterLengthMin;
				dictionary2["FilterLengthMax"] = FilterLengthMax;
			}
			dictionary2["LastSaved"] = DateTime.Now.ToString("o");
			string contents = JsonSerializerHelper.McUnYeWLV6q(dictionary2);
			File.WriteAllText(string_25, contents);
			return;
			IL_0432:
			dictionary["StirrupHook"] = obj;
			dictionary["StirrupSpacingSupport"] = StirrupSpacingSupport;
			dictionary["StirrupSpacingCenter"] = StirrupSpacingCenter;
			dictionary["StirrupDistribution"] = StirrupDistribution.ToString();
			dictionary["IsSmartStirrup"] = IsSmartStirrup;
			dictionary["SmartStirrupLimit"] = SmartStirrupLimit;
			dictionary["SmartStirrupSpacing"] = SmartStirrupSpacing;
			dictionary["ApplyStructuralStirrup"] = ApplyStructuralStirrup;
			dictionary["VerticalStirrupIndices"] = VerticalStirrupIndices ?? "";
			dictionary["UseClosedStirrup"] = UseClosedStirrup;
			RebarHookType structuralStirrupHook = StructuralStirrupHook;
			if (structuralStirrupHook == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = structuralStirrupHook.Name;
				if (obj2 != null)
				{
					goto IL_052c;
				}
			}
			obj2 = "";
			goto IL_052c;
		}
		catch
		{
		}
	}

	public void C9HHDgKO0SR()
	{
		if (!string.IsNullOrEmpty(ConfigFolderPath) && Directory.Exists(ConfigFolderPath))
		{
			try
			{
				string string_ = Path.Combine(ConfigFolderPath, "BeamQuickLayoutSettings.json");
				cdkHDaFCKIH(string_, bool_37: true);
			}
			catch
			{
			}
		}
	}

	public void cdkHDaFCKIH(string string_25, bool bool_37)
	{
		if (!File.Exists(string_25))
		{
			return;
		}
		try
		{
			Dictionary<string, JsonElement> dictionary = JsonSerializerHelper.CwHnY9x7SMF(File.ReadAllText(string_25));
			if (dictionary == null)
			{
				return;
			}
			if (dictionary.ContainsKey("ApplyTopMain"))
			{
				ApplyTopMain = dictionary["ApplyTopMain"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsTopMainL1"))
			{
				IsTopMainL1 = dictionary["IsTopMainL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL1Diameter"))
			{
				string text = dictionary["TopMainL1Diameter"].ToString();
				if (BarDiameters.Contains(text))
				{
					TopMainL1Diameter = text;
				}
			}
			if (dictionary.ContainsKey("TopMainL1Quantity"))
			{
				int.TryParse(dictionary["TopMainL1Quantity"].ToString(), out UdhHbTXtVVg);
			}
			if (dictionary.ContainsKey("IsTopMainL2"))
			{
				IsTopMainL2 = dictionary["IsTopMainL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL2Diameter"))
			{
				string text2 = dictionary["TopMainL2Diameter"].ToString();
				if (BarDiameters.Contains(text2))
				{
					TopMainL2Diameter = text2;
				}
			}
			if (dictionary.ContainsKey("TopMainL2Quantity"))
			{
				int.TryParse(dictionary["TopMainL2Quantity"].ToString(), out cmXHbP8YTTu);
			}
			if (dictionary.ContainsKey("IsTopMainL3"))
			{
				IsTopMainL3 = dictionary["IsTopMainL3"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopMainL3Diameter"))
			{
				string text3 = dictionary["TopMainL3Diameter"].ToString();
				if (BarDiameters.Contains(text3))
				{
					TopMainL3Diameter = text3;
				}
			}
			if (dictionary.ContainsKey("TopMainL3Quantity"))
			{
				int.TryParse(dictionary["TopMainL3Quantity"].ToString(), out kMYHbDygDPs);
			}
			if (!dictionary.ContainsKey("IsTopMainL1") && dictionary.ContainsKey("TopMainDiameter"))
			{
				string text4 = dictionary["TopMainDiameter"].ToString();
				if (BarDiameters.Contains(text4))
				{
					TopMainL1Diameter = text4;
				}
				if (dictionary.ContainsKey("TopMainQuantity"))
				{
					int.TryParse(dictionary["TopMainQuantity"].ToString(), out UdhHbTXtVVg);
				}
			}
			if (dictionary.ContainsKey("ApplyBottomMain"))
			{
				ApplyBottomMain = dictionary["ApplyBottomMain"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsBottomMainL1"))
			{
				IsBottomMainL1 = dictionary["IsBottomMainL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL1Diameter"))
			{
				string text5 = dictionary["BottomMainL1Diameter"].ToString();
				if (BarDiameters.Contains(text5))
				{
					BottomMainL1Diameter = text5;
				}
			}
			if (dictionary.ContainsKey("BottomMainL1Quantity"))
			{
				int.TryParse(dictionary["BottomMainL1Quantity"].ToString(), out lO2HbhHAw9V);
			}
			if (dictionary.ContainsKey("IsBottomMainL2"))
			{
				IsBottomMainL2 = dictionary["IsBottomMainL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL2Diameter"))
			{
				string text6 = dictionary["BottomMainL2Diameter"].ToString();
				if (BarDiameters.Contains(text6))
				{
					BottomMainL2Diameter = text6;
				}
			}
			if (dictionary.ContainsKey("BottomMainL2Quantity"))
			{
				int.TryParse(dictionary["BottomMainL2Quantity"].ToString(), out kQjHb6a6TjA);
			}
			if (dictionary.ContainsKey("IsBottomMainL3"))
			{
				IsBottomMainL3 = dictionary["IsBottomMainL3"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomMainL3Diameter"))
			{
				string text7 = dictionary["BottomMainL3Diameter"].ToString();
				if (BarDiameters.Contains(text7))
				{
					BottomMainL3Diameter = text7;
				}
			}
			if (dictionary.ContainsKey("BottomMainL3Quantity"))
			{
				int.TryParse(dictionary["BottomMainL3Quantity"].ToString(), out xDNHb0g6Qcf);
			}
			if (!dictionary.ContainsKey("IsBottomMainL1") && dictionary.ContainsKey("BottomMainDiameter"))
			{
				string text8 = dictionary["BottomMainDiameter"].ToString();
				if (BarDiameters.Contains(text8))
				{
					BottomMainL1Diameter = text8;
				}
				if (dictionary.ContainsKey("BottomMainQuantity"))
				{
					int.TryParse(dictionary["BottomMainQuantity"].ToString(), out lO2HbhHAw9V);
				}
			}
			if (dictionary.ContainsKey("ApplyTopAdd"))
			{
				ApplyTopAdd = dictionary["ApplyTopAdd"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsTopAddL1"))
			{
				IsTopAddL1 = dictionary["IsTopAddL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAddL1Diameter"))
			{
				string text9 = dictionary["TopAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text9))
				{
					TopAddL1Diameter = text9;
				}
			}
			if (dictionary.ContainsKey("TopAddL1Quantity"))
			{
				int.TryParse(dictionary["TopAddL1Quantity"].ToString(), out j5CHbSj4tyY);
			}
			if (dictionary.ContainsKey("IsTopAddL2"))
			{
				IsTopAddL2 = dictionary["IsTopAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAddL2Diameter"))
			{
				string text10 = dictionary["TopAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text10))
				{
					TopAddL2Diameter = text10;
				}
			}
			if (dictionary.ContainsKey("TopAddL2Quantity"))
			{
				int.TryParse(dictionary["TopAddL2Quantity"].ToString(), out t0KHb5sXR51);
			}
			if (string.IsNullOrEmpty(TopAddL1Diameter) && dictionary.ContainsKey("TopAddDiameter"))
			{
				string text11 = dictionary["TopAddDiameter"].ToString();
				if (BarDiameters.Contains(text11))
				{
					TopAddL1Diameter = text11;
				}
				if (dictionary.ContainsKey("TopAddQuantity"))
				{
					int.TryParse(dictionary["TopAddQuantity"].ToString(), out j5CHbSj4tyY);
				}
			}
			if (dictionary.ContainsKey("ApplyBottomAdd"))
			{
				ApplyBottomAdd = dictionary["ApplyBottomAdd"].ToString() == "True";
			}
			if (dictionary.ContainsKey("IsBottomAddL1"))
			{
				IsBottomAddL1 = dictionary["IsBottomAddL1"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomAddL1Diameter"))
			{
				string text12 = dictionary["BottomAddL1Diameter"].ToString();
				if (BarDiameters.Contains(text12))
				{
					BottomAddL1Diameter = text12;
				}
			}
			if (dictionary.ContainsKey("BottomAddL1Quantity"))
			{
				int.TryParse(dictionary["BottomAddL1Quantity"].ToString(), out S6wHb72Fwjm);
			}
			if (dictionary.ContainsKey("IsBottomAddL2"))
			{
				IsBottomAddL2 = dictionary["IsBottomAddL2"].ToString() == "True";
			}
			if (dictionary.ContainsKey("BottomAddL2Diameter"))
			{
				string text13 = dictionary["BottomAddL2Diameter"].ToString();
				if (BarDiameters.Contains(text13))
				{
					BottomAddL2Diameter = text13;
				}
			}
			if (dictionary.ContainsKey("BottomAddL2Quantity"))
			{
				int.TryParse(dictionary["BottomAddL2Quantity"].ToString(), out DUMHbg4o6ZN);
			}
			if (dictionary.ContainsKey("TopLayer2DistributionMode") && Enum.TryParse<LayerBarDistributionMode>(dictionary["TopLayer2DistributionMode"].ToString(), out var result))
			{
				TopLayer2DistributionMode = result;
			}
			if (dictionary.ContainsKey("TopLayer2CustomCols"))
			{
				TopLayer2CustomCols = dictionary["TopLayer2CustomCols"].ToString();
			}
			if (dictionary.ContainsKey("BottomLayer2DistributionMode") && Enum.TryParse<LayerBarDistributionMode>(dictionary["BottomLayer2DistributionMode"].ToString(), out var result2))
			{
				BottomLayer2DistributionMode = result2;
			}
			if (dictionary.ContainsKey("BottomLayer2CustomCols"))
			{
				BottomLayer2CustomCols = dictionary["BottomLayer2CustomCols"].ToString();
			}
			if (string.IsNullOrEmpty(BottomAddL1Diameter) && dictionary.ContainsKey("BottomAddDiameter"))
			{
				string text14 = dictionary["BottomAddDiameter"].ToString();
				if (BarDiameters.Contains(text14))
				{
					BottomAddL1Diameter = text14;
				}
				if (dictionary.ContainsKey("BottomAddQuantity"))
				{
					int.TryParse(dictionary["BottomAddQuantity"].ToString(), out S6wHb72Fwjm);
				}
			}
			if (dictionary.ContainsKey("IsLimitAddRebar"))
			{
				IsLimitAddRebar = dictionary["IsLimitAddRebar"].ToString() == "True";
			}
			if (dictionary.ContainsKey("AddRebarLimit"))
			{
				double.TryParse(dictionary["AddRebarLimit"].ToString(), out YgYHbKMoUdL);
			}
			if (dictionary.ContainsKey("ApplyStirrup"))
			{
				ApplyStirrup = dictionary["ApplyStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("StirrupDiameter"))
			{
				string text15 = dictionary["StirrupDiameter"].ToString();
				if (BarDiameters.Contains(text15))
				{
					StirrupDiameter = text15;
				}
			}
			if (dictionary.ContainsKey("StirrupHook"))
			{
				string h = dictionary["StirrupHook"].ToString();
				RebarHookType rebarHookType = StirrupHookTypes.FirstOrDefault((RebarHookType x) => x.Name == h);
				if (rebarHookType != null)
				{
					StirrupHook = rebarHookType;
				}
			}
			if (dictionary.ContainsKey("StirrupSpacingSupport"))
			{
				double.TryParse(dictionary["StirrupSpacingSupport"].ToString(), out ecMHvHC7kCc);
			}
			if (dictionary.ContainsKey("StirrupSpacingCenter"))
			{
				double.TryParse(dictionary["StirrupSpacingCenter"].ToString(), out icyHvUTlwjO);
			}
			if (dictionary.ContainsKey("StirrupDistribution"))
			{
				Enum.TryParse<StirrupDistributionType>(dictionary["StirrupDistribution"].ToString(), out NrgHvsq7cFI);
			}
			if (dictionary.ContainsKey("IsSmartStirrup"))
			{
				IsSmartStirrup = dictionary["IsSmartStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("ApplyStructuralStirrup"))
			{
				ApplyStructuralStirrup = dictionary["ApplyStructuralStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("VerticalStirrupIndices"))
			{
				VerticalStirrupIndices = dictionary["VerticalStirrupIndices"].ToString();
			}
			if (dictionary.ContainsKey("UseClosedStirrup"))
			{
				UseClosedStirrup = dictionary["UseClosedStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("ApplyHorizontalStirrup"))
			{
				ApplyHorizontalStirrup = dictionary["ApplyHorizontalStirrup"].ToString() == "True";
			}
			if (dictionary.ContainsKey("HorizontalStirrupIndices"))
			{
				HorizontalStirrupIndices = dictionary["HorizontalStirrupIndices"].ToString();
			}
			if (dictionary.ContainsKey("HorizontalStirrupDiameter"))
			{
				string text16 = dictionary["HorizontalStirrupDiameter"].ToString();
				if (BarDiameters.Contains(text16))
				{
					HorizontalStirrupDiameter = text16;
				}
			}
			if (dictionary.ContainsKey("HorizontalStirrupSpacing"))
			{
				double.TryParse(dictionary["HorizontalStirrupSpacing"].ToString(), out F7VHvNrmewI);
			}
			if (dictionary.ContainsKey("ApplySideBar"))
			{
				ApplySideBar = dictionary["ApplySideBar"].ToString() == "True";
			}
			if (dictionary.ContainsKey("SideBarMinHeight"))
			{
				double.TryParse(dictionary["SideBarMinHeight"].ToString(), out HJuHvTiAOV4);
			}
			if (dictionary.ContainsKey("SideBarAnchor"))
			{
				double.TryParse(dictionary["SideBarAnchor"].ToString(), out Dm2Hv3kyHBa);
			}
			if (dictionary.ContainsKey("SideBarDiameter"))
			{
				string text17 = dictionary["SideBarDiameter"].ToString();
				if (BarDiameters.Contains(text17))
				{
					SideBarDiameter = text17;
				}
			}
			if (dictionary.ContainsKey("SideBarLayers") && int.TryParse(dictionary["SideBarLayers"].ToString(), out var result3))
			{
				SideBarLayers = result3;
			}
			if (dictionary.ContainsKey("ApplySideBarTie"))
			{
				ApplySideBarTie = dictionary["ApplySideBarTie"].ToString() == "True";
			}
			if (dictionary.ContainsKey("SideBarSplitPerSpan"))
			{
				SideBarSplitPerSpan = dictionary["SideBarSplitPerSpan"].ToString() == "True";
			}
			if (dictionary.ContainsKey("SideBarTieDiameter"))
			{
				string text18 = dictionary["SideBarTieDiameter"].ToString();
				if (BarDiameters.Contains(text18))
				{
					SideBarTieDiameter = text18;
				}
			}
			if (dictionary.ContainsKey("SideBarTieSpacing"))
			{
				double.TryParse(dictionary["SideBarTieSpacing"].ToString(), out EnrHvvgWFPm);
			}
			if (dictionary.ContainsKey("SelectedSortMode"))
			{
				string text19 = dictionary["SelectedSortMode"].ToString();
				if (!string.IsNullOrEmpty(text19))
				{
					XtBHv6a19Su = text19;
				}
			}
			if (dictionary.ContainsKey("StructuralStirrupHook"))
			{
				string hgiZxIwsgma = dictionary["StructuralStirrupHook"].ToString();
				RebarHookType rebarHookType2 = StirrupHookTypes.FirstOrDefault((RebarHookType rebarHookType3) => rebarHookType3.Name == hgiZxIwsgma);
				if (rebarHookType2 != null)
				{
					StructuralStirrupHook = rebarHookType2;
				}
			}
			if (dictionary.ContainsKey("SmartStirrupLimit"))
			{
				double.TryParse(dictionary["SmartStirrupLimit"].ToString(), out V8AHvC4Zx7Z);
			}
			if (dictionary.ContainsKey("SmartStirrupSpacing"))
			{
				double.TryParse(dictionary["SmartStirrupSpacing"].ToString(), out KuSHvi5HQRC);
			}
			if (dictionary.ContainsKey("AnchorAtBeamHeight"))
			{
				AnchorAtBeamHeight = dictionary["AnchorAtBeamHeight"].ToString() == "True";
			}
			if (dictionary.ContainsKey("TopAnchorMultiplier"))
			{
				double.TryParse(dictionary["TopAnchorMultiplier"].ToString(), out LAQHbYdQwOH);
			}
			if (dictionary.ContainsKey("BottomAnchorMultiplier"))
			{
				double.TryParse(dictionary["BottomAnchorMultiplier"].ToString(), out vFvHbdHSmK2);
			}
			if (dictionary.ContainsKey("ConcreteCover"))
			{
				double.TryParse(dictionary["ConcreteCover"].ToString(), out rSrHbp7LtIc);
			}
			if (dictionary.ContainsKey("SupportReinforcementDivisor"))
			{
				double.TryParse(dictionary["SupportReinforcementDivisor"].ToString(), out qhGHbtWIulN);
			}
			if (dictionary.ContainsKey("MidspanReinforcementDivisor"))
			{
				double.TryParse(dictionary["MidspanReinforcementDivisor"].ToString(), out cwvHbzWAilj);
			}
			if (bool_37)
			{
				if (dictionary.ContainsKey("Filter1Span2Col"))
				{
					Filter1Span2Col = dictionary["Filter1Span2Col"].ToString() == "True";
				}
				if (dictionary.ContainsKey("Filter1Span2Beam"))
				{
					Filter1Span2Beam = dictionary["Filter1Span2Beam"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterMultiBeamOnly"))
				{
					FilterMultiBeamOnly = dictionary["FilterMultiBeamOnly"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterMultiMixed"))
				{
					FilterMultiMixed = dictionary["FilterMultiMixed"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMinEnabled"))
				{
					FilterWidthMinEnabled = dictionary["FilterWidthMinEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMin"))
				{
					double.TryParse(dictionary["FilterWidthMin"].ToString(), out GwpHvI2i5XD);
				}
				if (dictionary.ContainsKey("FilterWidthMaxEnabled"))
				{
					FilterWidthMaxEnabled = dictionary["FilterWidthMaxEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterWidthMax"))
				{
					double.TryParse(dictionary["FilterWidthMax"].ToString(), out LhhHvS8Oegu);
				}
				if (dictionary.ContainsKey("FilterAlreadyConfigured"))
				{
					FilterAlreadyConfigured = dictionary["FilterAlreadyConfigured"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterNotConfigured"))
				{
					FilterNotConfigured = dictionary["FilterNotConfigured"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterLengthRangeEnabled"))
				{
					FilterLengthRangeEnabled = dictionary["FilterLengthRangeEnabled"].ToString() == "True";
				}
				if (dictionary.ContainsKey("FilterLengthMin"))
				{
					double.TryParse(dictionary["FilterLengthMin"].ToString(), out rMyHv8BrE3i);
				}
				if (dictionary.ContainsKey("FilterLengthMax"))
				{
					double.TryParse(dictionary["FilterLengthMax"].ToString(), out NFeHv50mITP);
				}
			}
			OnPropertyChanged("TopMainL1Quantity");
			OnPropertyChanged("TopMainL2Quantity");
			OnPropertyChanged("TopMainL3Quantity");
			OnPropertyChanged("BottomMainL1Quantity");
			OnPropertyChanged("BottomMainL2Quantity");
			OnPropertyChanged("BottomMainL3Quantity");
			if (bool_37)
			{
				OnPropertyChanged("FilterWidthMinEnabled");
				OnPropertyChanged("FilterWidthMin");
				OnPropertyChanged("FilterWidthMaxEnabled");
				OnPropertyChanged("FilterWidthMax");
			}
			OnPropertyChanged("TopAddL1Quantity");
			OnPropertyChanged("TopAddL2Quantity");
			OnPropertyChanged("BottomAddL1Quantity");
			OnPropertyChanged("BottomAddL2Quantity");
			OnPropertyChanged("AddRebarLimit");
			OnPropertyChanged("StirrupSpacingSupport");
			OnPropertyChanged("StirrupSpacingCenter");
			OnPropertyChanged("StirrupDistribution");
			OnPropertyChanged("SmartStirrupLimit");
			OnPropertyChanged("SmartStirrupSpacing");
			OnPropertyChanged("HorizontalStirrupSpacing");
			OnPropertyChanged("SideBarMinHeight");
			OnPropertyChanged("SideBarAnchor");
			OnPropertyChanged("SideBarLayers");
			OnPropertyChanged("SideBarTieSpacing");
			OnPropertyChanged("SelectedSortMode");
			OnPropertyChanged("AnchorAtBeamHeight");
			OnPropertyChanged("TopAnchorMultiplier");
			OnPropertyChanged("BottomAnchorMultiplier");
			OnPropertyChanged("ConcreteCover");
			OnPropertyChanged("SupportReinforcementDivisor");
			OnPropertyChanged("MidspanReinforcementDivisor");
			Y8hHDWQ6eXQ();
			LcyHDXwTdJh();
		}
		catch
		{
		}
	}

	private void JrMHDKSqnlo()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		if (Directory.Exists(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			try
			{
				BeamDetailingSettings beamDetailingSettings = BeamConfigRepository.xnynzv35fun();
				beamDetailingSettings.QuickLayoutConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamConfigRepository.c3enzbkihmH(beamDetailingSettings);
			}
			catch
			{
			}
			try
			{
				BeamDetailingSettings beamDetailingSettings2 = BeamConfigStorage.jFEsHpmlxjc();
				beamDetailingSettings2.QuickLayoutConfigFolderPath = folderBrowserDialog.SelectedPath;
				BeamConfigStorage.Yv9sHdac8VG(beamDetailingSettings2);
				return;
			}
			catch
			{
				return;
			}
		}
	}

	private void DlJHDEK3JLG()
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Title = "Chọn file cấu hình bố trí dầm",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				openFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (openFileDialog.ShowDialog() == true)
			{
				cdkHDaFCKIH(openFileDialog.FileName, bool_37: false);
			}
		}
		catch
		{
		}
	}

	private void gtpHD4psnJW()
	{
		try
		{
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Title = "Lưu file cấu hình bố trí dầm",
				Filter = "Cấu hình dầm (*.quickcfg)|*.quickcfg|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
				DefaultExt = ".quickcfg",
				FileName = "BeamQuickLayout"
			};
			if (Directory.Exists(ConfigFolderPath))
			{
				saveFileDialog.InitialDirectory = ConfigFolderPath;
			}
			if (saveFileDialog.ShowDialog() == true)
			{
				RemHDqusLft(saveFileDialog.FileName, bool_37: false);
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private void P2THDorFR6U(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0, BeamShopDetailMode beamShopDetailMode_0)
	{
		tl3HDfMa0w5(iqbkLqnvXVwPLQX6p2J4_0, beamShopDetailMode_0);
	}

	[CompilerGenerated]
	private bool Nt0HDkTAvJq(BeamQuickLayoutGroupItem iqbkLqnvXVwPLQX6p2J4_0)
	{
		if (!(iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "1S2C") || Filter1Span2Col)
		{
			if (!(iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "1S2B") || Filter1Span2Beam)
			{
				if (!(iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "MSB") || FilterMultiBeamOnly)
				{
					if (!(iqbkLqnvXVwPLQX6p2J4_0.FilterCategory == "MSM") || FilterMultiMixed)
					{
						if (!IsDrawFilterMcdMcn || iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode == BeamShopDetailMode.McdAndMcn)
						{
							if (!IsDrawFilterMcnOnly || iqbkLqnvXVwPLQX6p2J4_0.ShopDetailMode == BeamShopDetailMode.McnOnly)
							{
								if (!FilterWidthMinEnabled || iqbkLqnvXVwPLQX6p2J4_0.Width >= FilterWidthMin)
								{
									if (!FilterWidthMaxEnabled || iqbkLqnvXVwPLQX6p2J4_0.Width <= FilterWidthMax)
									{
										if (!FilterLengthRangeEnabled || (!(iqbkLqnvXVwPLQX6p2J4_0.TotalLength <= FilterLengthMin) && !(iqbkLqnvXVwPLQX6p2J4_0.TotalLength >= FilterLengthMax)))
										{
											if (!FilterAlreadyConfigured || !iqbkLqnvXVwPLQX6p2J4_0.HasRebarConfig)
											{
												if (FilterNotConfigured && !iqbkLqnvXVwPLQX6p2J4_0.HasRebarConfig)
												{
													return false;
												}
												return true;
											}
											return false;
										}
										return false;
									}
									return false;
								}
								return false;
							}
							return false;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private void u9NHDAPIccm()
	{
		XMjHD8KUHnQ();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void Lh7HDFhtj8W()
	{
		XMjHD8KUHnQ();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void CtYHDYjCrud(object object_3)
	{
		foreach (BeamQuickLayoutLevelItem levelGroup in LevelGroups)
		{
			Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
			levelGroup.SelectionChangedCallback = null;
			foreach (BeamQuickLayoutGroupItem group in levelGroup.Groups)
			{
				if (group.IsVisible)
				{
					group.IsSelected = true;
				}
			}
			levelGroup.IsSelected = true;
			levelGroup.SelectionChangedCallback = selectionChangedCallback;
		}
		XMjHD8KUHnQ();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void TrXHDdPwIVj(object object_3)
	{
		foreach (BeamQuickLayoutLevelItem levelGroup in LevelGroups)
		{
			Action selectionChangedCallback = levelGroup.SelectionChangedCallback;
			levelGroup.SelectionChangedCallback = null;
			foreach (BeamQuickLayoutGroupItem group in levelGroup.Groups)
			{
				if (group.IsVisible)
				{
					group.IsSelected = false;
				}
			}
			levelGroup.IsSelected = false;
			levelGroup.SelectionChangedCallback = selectionChangedCallback;
		}
		XMjHD8KUHnQ();
		OnSelectionChanged?.Invoke();
	}

	[CompilerGenerated]
	private void tFZHDpqVmHD(object object_3)
	{
		IsConfirmed = true;
		pTpHDOFa92C();
		if (OnApply == null)
		{
			(object_3 as Window)?.Close();
		}
		else
		{
			OnApply(this);
		}
	}

	[CompilerGenerated]
	private void py1HDtKd1Tn(object object_3)
	{
		IsConfirmed = false;
		(object_3 as Window)?.Close();
	}

	[CompilerGenerated]
	private void oKIHDze9qaJ(object object_3)
	{
		JrMHDKSqnlo();
	}

	[CompilerGenerated]
	private void grSHbVRSktN(object object_3)
	{
		DlJHDEK3JLG();
	}

	[CompilerGenerated]
	private void dVNHbnXoFYG(object object_3)
	{
		gtpHD4psnJW();
	}

	[CompilerGenerated]
	private void frGHbstRQBx(object object_3)
	{
		NieHDuSLqw3();
	}

	[CompilerGenerated]
	private void HpmHbHC854I(object object_3)
	{
		xE0HD1DaKle();
	}

	[CompilerGenerated]
	private void CM2HbUTDHhx(object object_3)
	{
		iCCHDIXoyVC(BeamShopDetailMode.McdAndMcn);
	}

	[CompilerGenerated]
	private void fXqHbLqidbx(object object_3)
	{
		iCCHDIXoyVC(BeamShopDetailMode.McnOnly);
	}

	[CompilerGenerated]
	private void RnOHbCDpwv4(object object_3)
	{
		iCCHDIXoyVC(BeamShopDetailMode.None);
	}

	[CompilerGenerated]
	private void A1IHbiYoRfk(object object_3)
	{
		cTvHDyEG73m(object_3 as BeamQuickLayoutGroupItem);
	}

	[CompilerGenerated]
	private void SgyHbeLVhsG(object object_3)
	{
		DrawModeFilter = "All";
	}

	[CompilerGenerated]
	private void qeiHbl3gJxm(object object_3)
	{
		DrawModeFilter = "McdMcn";
	}

	[CompilerGenerated]
	private void GBEHbMUNAQ1(object object_3)
	{
		DrawModeFilter = "McnOnly";
	}

	[CompilerGenerated]
	private void wYoHb9UhunV(object object_3)
	{
		jXJHD7j9n5x();
	}

	internal static bool tFqTHUwjfGTpmxHATJ5y()
	{
		return a235qewj2Vtfwoj66uIh == null;
	}
}
