using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class SlabDesignStrip
{
	[CompilerGenerated]
	private int h3gN0s8CYhN;

	[CompilerGenerated]
	private string XydN0H9BjS9 = "CSA1";

	[CompilerGenerated]
	private int LX7N0UDXt5F = 1;

	[CompilerGenerated]
	private string u6YN0L8M8Oq = "A";

	[CompilerGenerated]
	private string BryN0CyyKxI = "Column";

	[CompilerGenerated]
	private double dV7N0iD5X5h;

	[CompilerGenerated]
	private double FMaN0e4qIcf;

	[CompilerGenerated]
	private double YafN0llTu73;

	[CompilerGenerated]
	private double IGEN0MG43be;

	[CompilerGenerated]
	private double ckKN09Sfxag = 1.0;

	[CompilerGenerated]
	private double ldgN0xN1luJ = 1.0;

	[CompilerGenerated]
	private double P2VN0mvEXMO;

	[CompilerGenerated]
	private double HhCN0jFLxjf;

	[CompilerGenerated]
	private double oh6N0NcmA0p;

	[CompilerGenerated]
	private double RLfN0cTVN0O;

	[CompilerGenerated]
	private List<(double, double, double)> AHGN0TD5LnU = new List<(double, double, double)>();

	[CompilerGenerated]
	private List<StripSpanResult> lEmN03eaoUQ = new List<StripSpanResult>();

	[CompilerGenerated]
	private List<StripStationResult> YhDN0ZAdC3l = new List<StripStationResult>();

	[CompilerGenerated]
	private double f1XN0PqbYec;

	[CompilerGenerated]
	private double qI2N0ROVFe5;

	[CompilerGenerated]
	private double f4hN0J5r5oB;

	[CompilerGenerated]
	private string YJ7N0DFU8NL = string.Empty;

	[CompilerGenerated]
	private string pq1N0bke1rY = string.Empty;

	[CompilerGenerated]
	private string M52N0v9ght8 = string.Empty;

	[CompilerGenerated]
	private double NcgN0B0Je1S = 1.0;

	[CompilerGenerated]
	private double SsxN0GxsPPt = 1.0;

	[CompilerGenerated]
	private double DXpN0htGSbi = 1.0;

	[CompilerGenerated]
	private string EgvN0wA1PrI = string.Empty;

	[CompilerGenerated]
	private string a3tN0Qh7fT3 = string.Empty;

	[CompilerGenerated]
	private string bq2N06KPFMb = string.Empty;

	[CompilerGenerated]
	private string gxWN0rYX1jy = string.Empty;

	[CompilerGenerated]
	private string xx6N0XBan7T = "ĐẠT";

	[CompilerGenerated]
	private double HyeN00m2jyY;

	[CompilerGenerated]
	private double EFGN0206VAe;

	[CompilerGenerated]
	private string rcjN0fcl2ao = "-";

	[CompilerGenerated]
	private string kngN0IKLq84 = "ĐẠT";

	[CompilerGenerated]
	private double FHUN0yIt8Jt;

	[CompilerGenerated]
	private double tsDN0SnRpqh;

	[CompilerGenerated]
	private double VOlN0Wr8xOy;

	[CompilerGenerated]
	private double pMsN085Q4MY;

	[CompilerGenerated]
	private double VoLN05SrfDW;

	[CompilerGenerated]
	private double aAnN0udbCef;

	[CompilerGenerated]
	private double aZ7N01O9vUV = 0.4;

	[CompilerGenerated]
	private double g1xN07ZIVHA = 0.3;

	[CompilerGenerated]
	private string DNxN0OL4HTW = "-";

	[CompilerGenerated]
	private string vTXN0qSC5GD = "-";

	[CompilerGenerated]
	private string BwNN0grIV6d = "-";

	[CompilerGenerated]
	private double L5YN0axx3DB = 120.0;

	[CompilerGenerated]
	private double g0ON0KqRrJQ = 3.0;

	[CompilerGenerated]
	private readonly ObservableCollection<CheckResult> WrkN0EWSBDj = new ObservableCollection<CheckResult>();

	private static object RdIr5m6AeBLeQkb919fQ;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return h3gN0s8CYhN;
		}
		[CompilerGenerated]
		set
		{
			h3gN0s8CYhN = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return XydN0H9BjS9;
		}
		[CompilerGenerated]
		set
		{
			XydN0H9BjS9 = value;
		}
	}

	public int Story
	{
		[CompilerGenerated]
		get
		{
			return LX7N0UDXt5F;
		}
		[CompilerGenerated]
		set
		{
			LX7N0UDXt5F = value;
		}
	}

	public string Layer
	{
		[CompilerGenerated]
		get
		{
			return u6YN0L8M8Oq;
		}
		[CompilerGenerated]
		set
		{
			u6YN0L8M8Oq = value;
		}
	}

	public string StripType
	{
		[CompilerGenerated]
		get
		{
			return BryN0CyyKxI;
		}
		[CompilerGenerated]
		set
		{
			BryN0CyyKxI = value;
		}
	}

	public double StartX
	{
		[CompilerGenerated]
		get
		{
			return dV7N0iD5X5h;
		}
		[CompilerGenerated]
		set
		{
			dV7N0iD5X5h = value;
		}
	}

	public double StartY
	{
		[CompilerGenerated]
		get
		{
			return FMaN0e4qIcf;
		}
		[CompilerGenerated]
		set
		{
			FMaN0e4qIcf = value;
		}
	}

	public double EndX
	{
		[CompilerGenerated]
		get
		{
			return YafN0llTu73;
		}
		[CompilerGenerated]
		set
		{
			YafN0llTu73 = value;
		}
	}

	public double EndY
	{
		[CompilerGenerated]
		get
		{
			return IGEN0MG43be;
		}
		[CompilerGenerated]
		set
		{
			IGEN0MG43be = value;
		}
	}

	public double WidthLeft
	{
		[CompilerGenerated]
		get
		{
			return ckKN09Sfxag;
		}
		[CompilerGenerated]
		set
		{
			ckKN09Sfxag = value;
		}
	}

	public double WidthRight
	{
		[CompilerGenerated]
		get
		{
			return ldgN0xN1luJ;
		}
		[CompilerGenerated]
		set
		{
			ldgN0xN1luJ = value;
		}
	}

	public double TotalWidth => WidthLeft + WidthRight;

	public double MnegStart
	{
		[CompilerGenerated]
		get
		{
			return P2VN0mvEXMO;
		}
		[CompilerGenerated]
		set
		{
			P2VN0mvEXMO = value;
		}
	}

	public double MposMid
	{
		[CompilerGenerated]
		get
		{
			return HhCN0jFLxjf;
		}
		[CompilerGenerated]
		set
		{
			HhCN0jFLxjf = value;
		}
	}

	public double MnegEnd
	{
		[CompilerGenerated]
		get
		{
			return oh6N0NcmA0p;
		}
		[CompilerGenerated]
		set
		{
			oh6N0NcmA0p = value;
		}
	}

	public double Vmax
	{
		[CompilerGenerated]
		get
		{
			return RLfN0cTVN0O;
		}
		[CompilerGenerated]
		set
		{
			RLfN0cTVN0O = value;
		}
	}

	public List<(double s, double M, double V)> Stations
	{
		[CompilerGenerated]
		get
		{
			return AHGN0TD5LnU;
		}
		[CompilerGenerated]
		set
		{
			AHGN0TD5LnU = value;
		}
	}

	public List<StripSpanResult> Spans
	{
		[CompilerGenerated]
		get
		{
			return lEmN03eaoUQ;
		}
		[CompilerGenerated]
		set
		{
			lEmN03eaoUQ = value;
		}
	}

	public List<StripStationResult> Extrema
	{
		[CompilerGenerated]
		get
		{
			return YhDN0ZAdC3l;
		}
		[CompilerGenerated]
		set
		{
			YhDN0ZAdC3l = value;
		}
	}

	public double AsTopStart
	{
		[CompilerGenerated]
		get
		{
			return f1XN0PqbYec;
		}
		[CompilerGenerated]
		set
		{
			f1XN0PqbYec = value;
		}
	}

	public double AsBotMid
	{
		[CompilerGenerated]
		get
		{
			return qI2N0ROVFe5;
		}
		[CompilerGenerated]
		set
		{
			qI2N0ROVFe5 = value;
		}
	}

	public double AsTopEnd
	{
		[CompilerGenerated]
		get
		{
			return f4hN0J5r5oB;
		}
		[CompilerGenerated]
		set
		{
			f4hN0J5r5oB = value;
		}
	}

	public string RebarTopStart
	{
		[CompilerGenerated]
		get
		{
			return YJ7N0DFU8NL;
		}
		[CompilerGenerated]
		set
		{
			YJ7N0DFU8NL = value;
		}
	}

	public string RebarBotMid
	{
		[CompilerGenerated]
		get
		{
			return pq1N0bke1rY;
		}
		[CompilerGenerated]
		set
		{
			pq1N0bke1rY = value;
		}
	}

	public string RebarTopEnd
	{
		[CompilerGenerated]
		get
		{
			return M52N0v9ght8;
		}
		[CompilerGenerated]
		set
		{
			M52N0v9ght8 = value;
		}
	}

	public double FsTopStart
	{
		[CompilerGenerated]
		get
		{
			return NcgN0B0Je1S;
		}
		[CompilerGenerated]
		set
		{
			NcgN0B0Je1S = value;
		}
	}

	public double FsBotMid
	{
		[CompilerGenerated]
		get
		{
			return SsxN0GxsPPt;
		}
		[CompilerGenerated]
		set
		{
			SsxN0GxsPPt = value;
		}
	}

	public double FsTopEnd
	{
		[CompilerGenerated]
		get
		{
			return DXpN0htGSbi;
		}
		[CompilerGenerated]
		set
		{
			DXpN0htGSbi = value;
		}
	}

	public string RebarAddTop
	{
		[CompilerGenerated]
		get
		{
			return EgvN0wA1PrI;
		}
		[CompilerGenerated]
		set
		{
			EgvN0wA1PrI = value;
		}
	}

	public string RebarAddBot
	{
		[CompilerGenerated]
		get
		{
			return a3tN0Qh7fT3;
		}
		[CompilerGenerated]
		set
		{
			a3tN0Qh7fT3 = value;
		}
	}

	public string CrackShort
	{
		[CompilerGenerated]
		get
		{
			return bq2N06KPFMb;
		}
		[CompilerGenerated]
		set
		{
			bq2N06KPFMb = value;
		}
	}

	public string CrackLong
	{
		[CompilerGenerated]
		get
		{
			return gxWN0rYX1jy;
		}
		[CompilerGenerated]
		set
		{
			gxWN0rYX1jy = value;
		}
	}

	public string CrackStatus
	{
		[CompilerGenerated]
		get
		{
			return xx6N0XBan7T;
		}
		[CompilerGenerated]
		set
		{
			xx6N0XBan7T = value;
		}
	}

	public double DeflectionVal
	{
		[CompilerGenerated]
		get
		{
			return HyeN00m2jyY;
		}
		[CompilerGenerated]
		set
		{
			HyeN00m2jyY = value;
		}
	}

	public double DeflectionLimit
	{
		[CompilerGenerated]
		get
		{
			return EFGN0206VAe;
		}
		[CompilerGenerated]
		set
		{
			EFGN0206VAe = value;
		}
	}

	public string DeflectionDisplay
	{
		[CompilerGenerated]
		get
		{
			return rcjN0fcl2ao;
		}
		[CompilerGenerated]
		set
		{
			rcjN0fcl2ao = value;
		}
	}

	public string DeflectionStatus
	{
		[CompilerGenerated]
		get
		{
			return kngN0IKLq84;
		}
		[CompilerGenerated]
		set
		{
			kngN0IKLq84 = value;
		}
	}

	public double CrackTopVal
	{
		[CompilerGenerated]
		get
		{
			return FHUN0yIt8Jt;
		}
		[CompilerGenerated]
		set
		{
			FHUN0yIt8Jt = value;
		}
	}

	public double CrackBotVal
	{
		[CompilerGenerated]
		get
		{
			return tsDN0SnRpqh;
		}
		[CompilerGenerated]
		set
		{
			tsDN0SnRpqh = value;
		}
	}

	public double CrackTopShortVal
	{
		[CompilerGenerated]
		get
		{
			return VOlN0Wr8xOy;
		}
		[CompilerGenerated]
		set
		{
			VOlN0Wr8xOy = value;
		}
	}

	public double CrackTopLongVal
	{
		[CompilerGenerated]
		get
		{
			return pMsN085Q4MY;
		}
		[CompilerGenerated]
		set
		{
			pMsN085Q4MY = value;
		}
	}

	public double CrackBotShortVal
	{
		[CompilerGenerated]
		get
		{
			return VoLN05SrfDW;
		}
		[CompilerGenerated]
		set
		{
			VoLN05SrfDW = value;
		}
	}

	public double CrackBotLongVal
	{
		[CompilerGenerated]
		get
		{
			return aAnN0udbCef;
		}
		[CompilerGenerated]
		set
		{
			aAnN0udbCef = value;
		}
	}

	public double CrackLimitShort
	{
		[CompilerGenerated]
		get
		{
			return aZ7N01O9vUV;
		}
		[CompilerGenerated]
		set
		{
			aZ7N01O9vUV = value;
		}
	}

	public double CrackLimitLong
	{
		[CompilerGenerated]
		get
		{
			return g1xN07ZIVHA;
		}
		[CompilerGenerated]
		set
		{
			g1xN07ZIVHA = value;
		}
	}

	public string CrackTopDisplay
	{
		[CompilerGenerated]
		get
		{
			return DNxN0OL4HTW;
		}
		[CompilerGenerated]
		set
		{
			DNxN0OL4HTW = value;
		}
	}

	public string CrackBotDisplay
	{
		[CompilerGenerated]
		get
		{
			return vTXN0qSC5GD;
		}
		[CompilerGenerated]
		set
		{
			vTXN0qSC5GD = value;
		}
	}

	public string CrackDisplay
	{
		[CompilerGenerated]
		get
		{
			return BwNN0grIV6d;
		}
		[CompilerGenerated]
		set
		{
			BwNN0grIV6d = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return L5YN0axx3DB;
		}
		[CompilerGenerated]
		set
		{
			L5YN0axx3DB = value;
		}
	}

	public double SpanLengthM
	{
		[CompilerGenerated]
		get
		{
			return g0ON0KqRrJQ;
		}
		[CompilerGenerated]
		set
		{
			g0ON0KqRrJQ = value;
		}
	}

	public ObservableCollection<CheckResult> Checklist
	{
		[CompilerGenerated]
		get
		{
			return WrkN0EWSBDj;
		}
	}

	public string DisplaySummary => $"{Name} ({Layer}, {StripType} Strip, W={TotalWidth:F2}m): Mneg={Math.Min(MnegStart, MnegEnd):F1}, Mpos=+{MposMid:F1} kNm";

	internal static bool kwK8b86AlhPSUnioI8OF()
	{
		return RdIr5m6AeBLeQkb919fQ == null;
	}
}
