using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabInfo : ObservableObject
{
	[CompilerGenerated]
	private Element q7HnuJLF4T0;

	private string uJZnuD1LiMS = "RS1";

	private double fG8nubKUGCY = 200.0;

	private double bfLnuvaVYlt = 2500.0;

	private double mFGnuBe5YLS = 8400.0;

	private double UisnuGoBs2s = 7.1;

	[CompilerGenerated]
	private ObservableCollection<RampSlabSegment> KfwnuhFULgx = new ObservableCollection<RampSlabSegment>();

	private string XMZnuwqKrKk = "D14";

	private double fyLnuQmStZj = 150.0;

	private double AMLnu6XykQE = 300.0;

	private string VNDnurFAwii = "D14";

	private double sJLnuXsnbRb = 150.0;

	private double IDnnu0Z2I8W = 300.0;

	private double tkpnu2jplkp = 300.0;

	private double nPPnufCya2n = 600.0;

	private double PSmnuIH76t8 = 400.0;

	private double ygsnuy9HhfG = 500.0;

	private bool NwRnuSbh1fs = true;

	private bool w6anuWVDJ74;

	private bool QMTnu80FrDF;

	private bool N7Jnu5TreFD;

	private string mlsnuu4jryo = "D10";

	private double C86nu17BsN3 = 200.0;

	private RampEdgeSupportType UJ9nu7vaEsq = RampEdgeSupportType.BeamHook;

	private RampEdgeSupportType kFbnuOHsNNn = RampEdgeSupportType.BeamHook;

	private double CGXnuqqmm7B = 300.0;

	private double yaJnuggd4FC = 200.0;

	private double Rx4nuaskoIp = 200.0;

	private double S3BnuKHEdI5 = 300.0;

	private double nNcnuEx7MFK = 300.0;

	private double YLfnu45fkDG = 300.0;

	private double TR9nuoCv9Mg = 300.0;

	private bool pR4nukvll1c = true;

	internal static object lFSE76hdTIKowVj9xPMr;

	[JsonIgnore]
	public Element SlabElement
	{
		[CompilerGenerated]
		get
		{
			return q7HnuJLF4T0;
		}
		[CompilerGenerated]
		set
		{
			q7HnuJLF4T0 = value;
		}
	}

	public string Mark
	{
		get
		{
			return uJZnuD1LiMS;
		}
		set
		{
			uJZnuD1LiMS = value;
			OnPropertyChanged("Mark");
		}
	}

	public double Thickness
	{
		get
		{
			return fG8nubKUGCY;
		}
		set
		{
			fG8nubKUGCY = value;
			OnPropertyChanged("Thickness");
		}
	}

	public double Width
	{
		get
		{
			return bfLnuvaVYlt;
		}
		set
		{
			bfLnuvaVYlt = value;
			OnPropertyChanged("Width");
		}
	}

	public double Length
	{
		get
		{
			return mFGnuBe5YLS;
		}
		set
		{
			mFGnuBe5YLS = value;
			OnPropertyChanged("Length");
		}
	}

	public double SlopeAngle
	{
		get
		{
			return UisnuGoBs2s;
		}
		set
		{
			UisnuGoBs2s = value;
			OnPropertyChanged("SlopeAngle");
		}
	}

	[JsonIgnore]
	public ObservableCollection<RampSlabSegment> Segments
	{
		[CompilerGenerated]
		get
		{
			return KfwnuhFULgx;
		}
		[CompilerGenerated]
		set
		{
			KfwnuhFULgx = value;
		}
	}

	public string TopMainBarDiameter
	{
		get
		{
			return XMZnuwqKrKk;
		}
		set
		{
			XMZnuwqKrKk = value;
			OnPropertyChanged("TopMainBarDiameter");
		}
	}

	public double TopMainBarSpacing
	{
		get
		{
			return fyLnuQmStZj;
		}
		set
		{
			fyLnuQmStZj = value;
			OnPropertyChanged("TopMainBarSpacing");
		}
	}

	public double TopHookLength
	{
		get
		{
			return AMLnu6XykQE;
		}
		set
		{
			AMLnu6XykQE = value;
			OnPropertyChanged("TopHookLength");
		}
	}

	public string BotMainBarDiameter
	{
		get
		{
			return VNDnurFAwii;
		}
		set
		{
			VNDnurFAwii = value;
			OnPropertyChanged("BotMainBarDiameter");
		}
	}

	public double BotMainBarSpacing
	{
		get
		{
			return sJLnuXsnbRb;
		}
		set
		{
			sJLnuXsnbRb = value;
			OnPropertyChanged("BotMainBarSpacing");
		}
	}

	public double BotHookLength
	{
		get
		{
			return IDnnu0Z2I8W;
		}
		set
		{
			IDnnu0Z2I8W = value;
			OnPropertyChanged("BotHookLength");
		}
	}

	public double TopBeamWidth
	{
		get
		{
			return tkpnu2jplkp;
		}
		set
		{
			tkpnu2jplkp = value;
			OnPropertyChanged("TopBeamWidth");
		}
	}

	public double TopBeamHeight
	{
		get
		{
			return nPPnufCya2n;
		}
		set
		{
			nPPnufCya2n = value;
			OnPropertyChanged("TopBeamHeight");
		}
	}

	public double BotFootingWidth
	{
		get
		{
			return PSmnuIH76t8;
		}
		set
		{
			PSmnuIH76t8 = value;
			OnPropertyChanged("BotFootingWidth");
		}
	}

	public double BotFootingHeight
	{
		get
		{
			return ygsnuy9HhfG;
		}
		set
		{
			ygsnuy9HhfG = value;
			OnPropertyChanged("BotFootingHeight");
		}
	}

	public bool AutoCalcLongAnchorage
	{
		get
		{
			return NwRnuSbh1fs;
		}
		set
		{
			NwRnuSbh1fs = value;
			OnPropertyChanged("AutoCalcLongAnchorage");
		}
	}

	public bool InvertBotHookDirection
	{
		get
		{
			return w6anuWVDJ74;
		}
		set
		{
			w6anuWVDJ74 = value;
			OnPropertyChanged("InvertBotHookDirection");
		}
	}

	public bool IsTopLongInside
	{
		get
		{
			return QMTnu80FrDF;
		}
		set
		{
			QMTnu80FrDF = value;
			OnPropertyChanged("IsTopLongInside");
		}
	}

	public bool IsBotLongInside
	{
		get
		{
			return N7Jnu5TreFD;
		}
		set
		{
			N7Jnu5TreFD = value;
			OnPropertyChanged("IsBotLongInside");
		}
	}

	public string DistBarDiameter
	{
		get
		{
			return mlsnuu4jryo;
		}
		set
		{
			mlsnuu4jryo = value;
			OnPropertyChanged("DistBarDiameter");
		}
	}

	public double DistBarSpacing
	{
		get
		{
			return C86nu17BsN3;
		}
		set
		{
			C86nu17BsN3 = value;
			OnPropertyChanged("DistBarSpacing");
		}
	}

	public RampEdgeSupportType LeftEdgeType
	{
		get
		{
			return UJ9nu7vaEsq;
		}
		set
		{
			UJ9nu7vaEsq = value;
			OnPropertyChanged("LeftEdgeType");
		}
	}

	public RampEdgeSupportType RightEdgeType
	{
		get
		{
			return kFbnuOHsNNn;
		}
		set
		{
			kFbnuOHsNNn = value;
			OnPropertyChanged("RightEdgeType");
		}
	}

	public double SideHookLength
	{
		get
		{
			return CGXnuqqmm7B;
		}
		set
		{
			CGXnuqqmm7B = value;
			OnPropertyChanged("SideHookLength");
		}
	}

	public double SideHookTopLength
	{
		get
		{
			return yaJnuggd4FC;
		}
		set
		{
			yaJnuggd4FC = value;
			OnPropertyChanged("SideHookTopLength");
		}
	}

	public double SideHookBotLength
	{
		get
		{
			return Rx4nuaskoIp;
		}
		set
		{
			Rx4nuaskoIp = value;
			OnPropertyChanged("SideHookBotLength");
		}
	}

	public double LeftBeamWidth
	{
		get
		{
			return S3BnuKHEdI5;
		}
		set
		{
			S3BnuKHEdI5 = value;
			OnPropertyChanged("LeftBeamWidth");
		}
	}

	public double LeftBeamHeight
	{
		get
		{
			return nNcnuEx7MFK;
		}
		set
		{
			nNcnuEx7MFK = value;
			OnPropertyChanged("LeftBeamHeight");
		}
	}

	public double RightBeamWidth
	{
		get
		{
			return YLfnu45fkDG;
		}
		set
		{
			YLfnu45fkDG = value;
			OnPropertyChanged("RightBeamWidth");
		}
	}

	public double RightBeamHeight
	{
		get
		{
			return TR9nuoCv9Mg;
		}
		set
		{
			TR9nuoCv9Mg = value;
			OnPropertyChanged("RightBeamHeight");
		}
	}

	public bool AutoCalcSideAnchorage
	{
		get
		{
			return pR4nukvll1c;
		}
		set
		{
			pR4nukvll1c = value;
			OnPropertyChanged("AutoCalcSideAnchorage");
		}
	}

	internal static bool E0OPwghd3bZGOpL8nnXr()
	{
		return lFSE76hdTIKowVj9xPMr == null;
	}
}
