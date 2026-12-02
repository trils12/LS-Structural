using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamSpanMatchRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private string KcsNr6HdIUk = string.Empty;

	[CompilerGenerated]
	private string HjqNrr9Tgua = string.Empty;

	[CompilerGenerated]
	private string uboNrXtePXM = string.Empty;

	[CompilerGenerated]
	private int OLrNr0qEOws = -1;

	[CompilerGenerated]
	private int GNyNr2UKqg2;

	[CompilerGenerated]
	private int johNrf97cBp = 1;

	[CompilerGenerated]
	private double rEsNrIpp5AK;

	[CompilerGenerated]
	private int cY2Nry1Imdk;

	[CompilerGenerated]
	private string M1JNrSujed6 = string.Empty;

	[CompilerGenerated]
	private string PwNNrWvjwhA = string.Empty;

	[CompilerGenerated]
	private double VSqNr8OFIMH = 0.22;

	[CompilerGenerated]
	private double rcxNr5lbJHV = 0.4;

	[CompilerGenerated]
	private int eWgNruKmfuD;

	[CompilerGenerated]
	private string kJbNr1nUHXF = string.Empty;

	[CompilerGenerated]
	private string oaPNr7ufphE = string.Empty;

	[CompilerGenerated]
	private string BMENrOEsIfm = string.Empty;

	[CompilerGenerated]
	private string QTcNrqGeqSB = string.Empty;

	[CompilerGenerated]
	private bool NRuNrgTWm6j;

	[CompilerGenerated]
	private string Op3NraIbKRm = string.Empty;

	[CompilerGenerated]
	private string kaHNrKNsHdp = "MATCHED_1TO1";

	[CompilerGenerated]
	private string ReUNrEGevwf = string.Empty;

	[CompilerGenerated]
	private List<double> jXLNr4dKrxY = new List<double>();

	[CompilerGenerated]
	private double g1oNroeRkOC;

	[CompilerGenerated]
	private double UD8NrkrTZM2;

	[CompilerGenerated]
	private double IehNrATCmMm;

	[CompilerGenerated]
	private double NlXNrFAy9bb;

	private static object Sawkea6kAeWWFNm2kc3p;

	public string ChainId
	{
		[CompilerGenerated]
		get
		{
			return KcsNr6HdIUk;
		}
		[CompilerGenerated]
		set
		{
			KcsNr6HdIUk = value;
		}
	}

	public string ChainName
	{
		[CompilerGenerated]
		get
		{
			return HjqNrr9Tgua;
		}
		[CompilerGenerated]
		set
		{
			HjqNrr9Tgua = value;
		}
	}

	public string Story
	{
		[CompilerGenerated]
		get
		{
			return uboNrXtePXM;
		}
		[CompilerGenerated]
		set
		{
			uboNrXtePXM = value;
		}
	}

	public int StoryIndex
	{
		[CompilerGenerated]
		get
		{
			return OLrNr0qEOws;
		}
		[CompilerGenerated]
		set
		{
			OLrNr0qEOws = value;
		}
	}

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return GNyNr2UKqg2;
		}
		[CompilerGenerated]
		set
		{
			GNyNr2UKqg2 = value;
		}
	}

	public int TotalSpansInChain
	{
		[CompilerGenerated]
		get
		{
			return johNrf97cBp;
		}
		[CompilerGenerated]
		set
		{
			johNrf97cBp = value;
		}
	}

	public string SpanDisplay => $"Nhịp {SpanIndex + 1}/{TotalSpansInChain}";

	public double SpanLengthM
	{
		[CompilerGenerated]
		get
		{
			return rEsNrIpp5AK;
		}
		[CompilerGenerated]
		set
		{
			rEsNrIpp5AK = value;
		}
	}

	public int RevitElementId
	{
		[CompilerGenerated]
		get
		{
			return cY2Nry1Imdk;
		}
		[CompilerGenerated]
		set
		{
			cY2Nry1Imdk = value;
		}
	}

	public string RevitElementName
	{
		[CompilerGenerated]
		get
		{
			return M1JNrSujed6;
		}
		[CompilerGenerated]
		set
		{
			M1JNrSujed6 = value;
		}
	}

	public string Section
	{
		[CompilerGenerated]
		get
		{
			return PwNNrWvjwhA;
		}
		[CompilerGenerated]
		set
		{
			PwNNrWvjwhA = value;
		}
	}

	public double BeamWidthM
	{
		[CompilerGenerated]
		get
		{
			return VSqNr8OFIMH;
		}
		[CompilerGenerated]
		set
		{
			VSqNr8OFIMH = value;
		}
	}

	public double BeamHeightM
	{
		[CompilerGenerated]
		get
		{
			return rcxNr5lbJHV;
		}
		[CompilerGenerated]
		set
		{
			rcxNr5lbJHV = value;
		}
	}

	public int FemSegmentsCount
	{
		[CompilerGenerated]
		get
		{
			return eWgNruKmfuD;
		}
		[CompilerGenerated]
		set
		{
			eWgNruKmfuD = value;
		}
	}

	public string FemNames
	{
		[CompilerGenerated]
		get
		{
			return kJbNr1nUHXF;
		}
		[CompilerGenerated]
		set
		{
			kJbNr1nUHXF = value;
		}
	}

	public string TopRebar
	{
		[CompilerGenerated]
		get
		{
			return oaPNr7ufphE;
		}
		[CompilerGenerated]
		set
		{
			oaPNr7ufphE = value;
		}
	}

	public string BotRebar
	{
		[CompilerGenerated]
		get
		{
			return BMENrOEsIfm;
		}
		[CompilerGenerated]
		set
		{
			BMENrOEsIfm = value;
		}
	}

	public string Stirrup
	{
		[CompilerGenerated]
		get
		{
			return QTcNrqGeqSB;
		}
		[CompilerGenerated]
		set
		{
			QTcNrqGeqSB = value;
		}
	}

	public bool HasSectionMismatch
	{
		[CompilerGenerated]
		get
		{
			return NRuNrgTWm6j;
		}
		[CompilerGenerated]
		set
		{
			NRuNrgTWm6j = value;
		}
	}

	public string FemSection
	{
		[CompilerGenerated]
		get
		{
			return Op3NraIbKRm;
		}
		[CompilerGenerated]
		set
		{
			Op3NraIbKRm = value;
		}
	}

	public string SectionDisplay
	{
		get
		{
			if (HasSectionMismatch)
			{
				return Section + " ⚠ (E: " + FemSection + ")";
			}
			return Section;
		}
	}

	public string MatchStatus
	{
		[CompilerGenerated]
		get
		{
			return kaHNrKNsHdp;
		}
		[CompilerGenerated]
		set
		{
			kaHNrKNsHdp = value;
		}
	}

	public string StatusDisplay
	{
		get
		{
			if (!(MatchStatus == "UNMATCHED"))
			{
				if (!HasSectionMismatch)
				{
					if (MatchStatus == "MATCHED_1TO1")
					{
						return "✓ Khớp 1:1";
					}
					return $"✓ Gộp {FemSegmentsCount} FEM";
				}
				return "⚠ Khác TD";
			}
			return "⚠ Chưa khớp";
		}
	}

	public string ChainSummary => $"{ChainName} ({TotalSpansInChain} nhịp)";

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return ReUNrEGevwf;
		}
		[CompilerGenerated]
		set
		{
			ReUNrEGevwf = value;
		}
	}

	public List<double> InnerFemDivisions
	{
		[CompilerGenerated]
		get
		{
			return jXLNr4dKrxY;
		}
		[CompilerGenerated]
		set
		{
			jXLNr4dKrxY = value;
		}
	}

	public double X1
	{
		[CompilerGenerated]
		get
		{
			return g1oNroeRkOC;
		}
		[CompilerGenerated]
		set
		{
			g1oNroeRkOC = value;
		}
	}

	public double Y1
	{
		[CompilerGenerated]
		get
		{
			return UD8NrkrTZM2;
		}
		[CompilerGenerated]
		set
		{
			UD8NrkrTZM2 = value;
		}
	}

	public double X2
	{
		[CompilerGenerated]
		get
		{
			return IehNrATCmMm;
		}
		[CompilerGenerated]
		set
		{
			IehNrATCmMm = value;
		}
	}

	public double Y2
	{
		[CompilerGenerated]
		get
		{
			return NlXNrFAy9bb;
		}
		[CompilerGenerated]
		set
		{
			NlXNrFAy9bb = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void Nl2NrQcjAEw([CallerMemberName] string? propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool RxnhiT6kFjq3ubBZfohr()
	{
		return Sawkea6kAeWWFNm2kc3p == null;
	}
}
