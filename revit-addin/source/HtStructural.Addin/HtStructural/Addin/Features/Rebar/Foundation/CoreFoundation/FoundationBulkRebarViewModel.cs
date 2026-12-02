using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public class FoundationBulkRebarViewModel : ObservableObject
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> PHuH7EUlxJ1;

	private bool SAiH74VcEdX = true;

	private string JL8H7oWx6hu;

	private double rGLH7k640Qk = 200.0;

	private string qEcH7A13lqG;

	private double gD7H7FyHLlo = 200.0;

	private bool gK3H7Yr5NE7 = true;

	private string rsCH7djfpa3;

	private double wfaH7pIOO2g = 200.0;

	private string h8TH7tKlkAj;

	private double XwGH7zRuGIn = 200.0;

	private bool mFAHOVcpMPr;

	private string g9dHOnmIXVY;

	private double XLsHOsuH9P1 = 150.0;

	private bool r0SHOHn77Hv;

	private string D6tHOUJWvMa;

	private double YgpHOLotOcI = 200.0;

	private double VV0HOCtpKoM = 200.0;

	private bool pfXHOil9YRH;

	private string mBYHOesLu37;

	private int ytGHOlaWWmf = 3;

	private double LGDHOM2wWOw;

	private bool gB7HO9LVwNK;

	private string PFKHOxOuEI1;

	private double F6aHOmCGPE2 = 1000.0;

	private string rNcHOjgxHIm = "Ghế";

	private double WRaHON6l1T3 = 100.0;

	[CompilerGenerated]
	private static readonly ObservableCollection<string> Jo0HOchgqA7;

	private bool Xo7HOTJmWSD;

	private string eC0HO3yAkJA;

	private string VjRHOZNL9fu;

	private double YQGHOPWf8DG = 200.0;

	private double JY6HORcElMD;

	private double eMDHOJ95lhD;

	private double a1DHODPVrSQ;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationSelectableItem> t6SHObHM5Hd = new ObservableCollection<FoundationSelectableItem>();

	[CompilerGenerated]
	private readonly ICommand v87HOvsuSNp;

	[CompilerGenerated]
	private readonly ICommand msUHOBUgAKD;

	[CompilerGenerated]
	private bool xbfHOGk9DW5;

	[CompilerGenerated]
	private readonly ICommand whIHOh3O1b6;

	[CompilerGenerated]
	private readonly ICommand YjSHOwMXKoA;

	private static object ltNqpTwN5LWY3D9WDnLk;

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return PHuH7EUlxJ1;
		}
	}

	public bool ApplyTop
	{
		get
		{
			return SAiH74VcEdX;
		}
		set
		{
			SAiH74VcEdX = value;
			OnPropertyChanged("ApplyTop");
		}
	}

	public string TopXDiameter
	{
		get
		{
			return JL8H7oWx6hu;
		}
		set
		{
			JL8H7oWx6hu = value;
			OnPropertyChanged("TopXDiameter");
		}
	}

	public double TopXSpacing
	{
		get
		{
			return rGLH7k640Qk;
		}
		set
		{
			rGLH7k640Qk = value;
			OnPropertyChanged("TopXSpacing");
		}
	}

	public string TopYDiameter
	{
		get
		{
			return qEcH7A13lqG;
		}
		set
		{
			qEcH7A13lqG = value;
			OnPropertyChanged("TopYDiameter");
		}
	}

	public double TopYSpacing
	{
		get
		{
			return gD7H7FyHLlo;
		}
		set
		{
			gD7H7FyHLlo = value;
			OnPropertyChanged("TopYSpacing");
		}
	}

	public bool ApplyBottom
	{
		get
		{
			return gK3H7Yr5NE7;
		}
		set
		{
			gK3H7Yr5NE7 = value;
			OnPropertyChanged("ApplyBottom");
		}
	}

	public string BottomXDiameter
	{
		get
		{
			return rsCH7djfpa3;
		}
		set
		{
			rsCH7djfpa3 = value;
			OnPropertyChanged("BottomXDiameter");
		}
	}

	public double BottomXSpacing
	{
		get
		{
			return wfaH7pIOO2g;
		}
		set
		{
			wfaH7pIOO2g = value;
			OnPropertyChanged("BottomXSpacing");
		}
	}

	public string BottomYDiameter
	{
		get
		{
			return h8TH7tKlkAj;
		}
		set
		{
			h8TH7tKlkAj = value;
			OnPropertyChanged("BottomYDiameter");
		}
	}

	public double BottomYSpacing
	{
		get
		{
			return XwGH7zRuGIn;
		}
		set
		{
			XwGH7zRuGIn = value;
			OnPropertyChanged("BottomYSpacing");
		}
	}

	public bool ApplyReinforce
	{
		get
		{
			return mFAHOVcpMPr;
		}
		set
		{
			mFAHOVcpMPr = value;
			OnPropertyChanged("ApplyReinforce");
		}
	}

	public string ReinforceDiameter
	{
		get
		{
			return g9dHOnmIXVY;
		}
		set
		{
			g9dHOnmIXVY = value;
			OnPropertyChanged("ReinforceDiameter");
		}
	}

	public double ReinforceSpacing
	{
		get
		{
			return XLsHOsuH9P1;
		}
		set
		{
			XLsHOsuH9P1 = value;
			OnPropertyChanged("ReinforceSpacing");
		}
	}

	public bool ApplySideV
	{
		get
		{
			return r0SHOHn77Hv;
		}
		set
		{
			r0SHOHn77Hv = value;
			OnPropertyChanged("ApplySideV");
		}
	}

	public string SideVDiameter
	{
		get
		{
			return D6tHOUJWvMa;
		}
		set
		{
			D6tHOUJWvMa = value;
			OnPropertyChanged("SideVDiameter");
		}
	}

	public double SideVSpacing
	{
		get
		{
			return YgpHOLotOcI;
		}
		set
		{
			YgpHOLotOcI = value;
			OnPropertyChanged("SideVSpacing");
		}
	}

	public double SideVBendLength
	{
		get
		{
			return VV0HOCtpKoM;
		}
		set
		{
			VV0HOCtpKoM = value;
			OnPropertyChanged("SideVBendLength");
		}
	}

	public bool ApplySideH
	{
		get
		{
			return pfXHOil9YRH;
		}
		set
		{
			pfXHOil9YRH = value;
			OnPropertyChanged("ApplySideH");
		}
	}

	public string SideHDiameter
	{
		get
		{
			return mBYHOesLu37;
		}
		set
		{
			mBYHOesLu37 = value;
			OnPropertyChanged("SideHDiameter");
		}
	}

	public int SideHQuantity
	{
		get
		{
			return ytGHOlaWWmf;
		}
		set
		{
			ytGHOlaWWmf = value;
			OnPropertyChanged("SideHQuantity");
		}
	}

	public double SideHBendLength
	{
		get
		{
			return LGDHOM2wWOw;
		}
		set
		{
			LGDHOM2wWOw = value;
			OnPropertyChanged("SideHBendLength");
		}
	}

	public bool ApplyConst
	{
		get
		{
			return gB7HO9LVwNK;
		}
		set
		{
			gB7HO9LVwNK = value;
			OnPropertyChanged("ApplyConst");
		}
	}

	public string ConstDiameter
	{
		get
		{
			return PFKHOxOuEI1;
		}
		set
		{
			PFKHOxOuEI1 = value;
			OnPropertyChanged("ConstDiameter");
		}
	}

	public double ConstSpacing
	{
		get
		{
			return F6aHOmCGPE2;
		}
		set
		{
			F6aHOmCGPE2 = value;
			OnPropertyChanged("ConstSpacing");
		}
	}

	public string ConstShape
	{
		get
		{
			return rNcHOjgxHIm;
		}
		set
		{
			rNcHOjgxHIm = value;
			OnPropertyChanged("ConstShape");
		}
	}

	public double ConstBendLength
	{
		get
		{
			return WRaHON6l1T3;
		}
		set
		{
			WRaHON6l1T3 = value;
			OnPropertyChanged("ConstBendLength");
		}
	}

	public static ObservableCollection<string> ShapeTypes
	{
		[CompilerGenerated]
		get
		{
			return Jo0HOchgqA7;
		}
	}

	public ObservableCollection<string> ShapeTypeList => Jo0HOchgqA7;

	public bool ApplyOtherConst
	{
		get
		{
			return Xo7HOTJmWSD;
		}
		set
		{
			Xo7HOTJmWSD = value;
			OnPropertyChanged("ApplyOtherConst");
		}
	}

	public string OtherConstDiameterX
	{
		get
		{
			return eC0HO3yAkJA;
		}
		set
		{
			eC0HO3yAkJA = value;
			OnPropertyChanged("OtherConstDiameterX");
		}
	}

	public string OtherConstDiameterY
	{
		get
		{
			return VjRHOZNL9fu;
		}
		set
		{
			VjRHOZNL9fu = value;
			OnPropertyChanged("OtherConstDiameterY");
		}
	}

	public double OtherConstSpacing
	{
		get
		{
			return YQGHOPWf8DG;
		}
		set
		{
			YQGHOPWf8DG = value;
			OnPropertyChanged("OtherConstSpacing");
		}
	}

	public double OtherConstBendLength
	{
		get
		{
			return JY6HORcElMD;
		}
		set
		{
			JY6HORcElMD = value;
			OnPropertyChanged("OtherConstBendLength");
		}
	}

	public double TopBendLength
	{
		get
		{
			return eMDHOJ95lhD;
		}
		set
		{
			eMDHOJ95lhD = value;
			OnPropertyChanged("TopBendLength");
		}
	}

	public double BottomBendLength
	{
		get
		{
			return a1DHODPVrSQ;
		}
		set
		{
			a1DHODPVrSQ = value;
			OnPropertyChanged("BottomBendLength");
		}
	}

	public ObservableCollection<FoundationSelectableItem> FoundationGroups
	{
		[CompilerGenerated]
		get
		{
			return t6SHObHM5Hd;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return v87HOvsuSNp;
		}
	}

	public ICommand UnselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return msUHOBUgAKD;
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return xbfHOGk9DW5;
		}
		[CompilerGenerated]
		private set
		{
			xbfHOGk9DW5 = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return whIHOh3O1b6;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return YjSHOwMXKoA;
		}
	}

	public FoundationBulkRebarViewModel(ObservableCollection<string> observableCollection_3)
	{
		PHuH7EUlxJ1 = observableCollection_3;
		TopXDiameter = observableCollection_3.FirstOrDefault((string d) => d.Contains("16")) ?? observableCollection_3.FirstOrDefault();
		TopYDiameter = TopXDiameter;
		BottomXDiameter = TopXDiameter;
		BottomYDiameter = TopXDiameter;
		ReinforceDiameter = TopXDiameter;
		SideVDiameter = observableCollection_3.FirstOrDefault((string d) => d.Contains("12")) ?? observableCollection_3.FirstOrDefault();
		SideHDiameter = SideVDiameter;
		ConstDiameter = observableCollection_3.FirstOrDefault((string d) => d.Contains("10")) ?? observableCollection_3.FirstOrDefault();
		OtherConstDiameterX = SideVDiameter;
		OtherConstDiameterY = SideVDiameter;
		v87HOvsuSNp = new BeamRelayCommand((object object_2) =>
		{
			foreach (FoundationSelectableItem foundationGroup in FoundationGroups)
			{
				foundationGroup.IsSelected = true;
			}
		});
		msUHOBUgAKD = new BeamRelayCommand((object object_2) =>
		{
			foreach (FoundationSelectableItem foundationGroup2 in FoundationGroups)
			{
				foundationGroup2.IsSelected = false;
			}
		});
		whIHOh3O1b6 = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = true;
			(object_2 as Window)?.Close();
		});
		YjSHOwMXKoA = new BeamRelayCommand((object object_2) =>
		{
			IsConfirmed = false;
			(object_2 as Window)?.Close();
		});
	}

	static FoundationBulkRebarViewModel()
	{
		Jo0HOchgqA7 = new ObservableCollection<string> { "Ghế", "U", "L", "Đai" };
	}

	[CompilerGenerated]
	private void sQbH7qY35YP(object object_2)
	{
		foreach (FoundationSelectableItem foundationGroup in FoundationGroups)
		{
			foundationGroup.IsSelected = true;
		}
	}

	[CompilerGenerated]
	private void fRKH7g9Rv2Q(object object_2)
	{
		foreach (FoundationSelectableItem foundationGroup in FoundationGroups)
		{
			foundationGroup.IsSelected = false;
		}
	}

	[CompilerGenerated]
	private void rs8H7a5bGAP(object object_2)
	{
		IsConfirmed = true;
		(object_2 as Window)?.Close();
	}

	[CompilerGenerated]
	private void ibFH7KWCH4o(object object_2)
	{
		IsConfirmed = false;
		(object_2 as Window)?.Close();
	}

	internal static bool PyQT3owNubRARHuhiDPJ()
	{
		return ltNqpTwN5LWY3D9WDnLk == null;
	}
}
