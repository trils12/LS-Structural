using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

public class SeismicComboItem : SeismicObservableBase
{
	private bool eyxNcytAwWP;

	[CompilerGenerated]
	private string r79NcSirWI9 = "";

	[CompilerGenerated]
	private string xm4NcWEfSXF = "Linear Add";

	[CompilerGenerated]
	private List<ComboComponentItem> n7iNc8cgNZH = new List<ComboComponentItem>();

	[CompilerGenerated]
	private List<DecomposedLoadCase> LnuNc5ljddd = new List<DecomposedLoadCase>();

	[CompilerGenerated]
	private string HEfNcuZolsn = "Có thể dùng";

	[CompilerGenerated]
	private string QY7Nc1ypLOI = "";

	[CompilerGenerated]
	private string zudNc7w2vpg = "";

	[CompilerGenerated]
	private string WRiNcOcRJ4g = "";

	[CompilerGenerated]
	private string xd7NcqdJcuE = "";

	internal static object XTsR7j6KfdEYnCIVRMPf;

	public bool Selected
	{
		get
		{
			return eyxNcytAwWP;
		}
		set
		{
			Set(ref eyxNcytAwWP, value, "Selected");
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return r79NcSirWI9;
		}
		[CompilerGenerated]
		set
		{
			r79NcSirWI9 = value;
		}
	}

	public string ComboType
	{
		[CompilerGenerated]
		get
		{
			return xm4NcWEfSXF;
		}
		[CompilerGenerated]
		set
		{
			xm4NcWEfSXF = value;
		}
	}

	public List<ComboComponentItem> Components
	{
		[CompilerGenerated]
		get
		{
			return n7iNc8cgNZH;
		}
		[CompilerGenerated]
		set
		{
			n7iNc8cgNZH = value;
		}
	}

	public List<DecomposedLoadCase> DecomposedCases
	{
		[CompilerGenerated]
		get
		{
			return LnuNc5ljddd;
		}
		[CompilerGenerated]
		set
		{
			LnuNc5ljddd = value;
		}
	}

	public string Status
	{
		[CompilerGenerated]
		get
		{
			return HEfNcuZolsn;
		}
		[CompilerGenerated]
		set
		{
			HEfNcuZolsn = value;
		}
	}

	public string EvaluationReason
	{
		[CompilerGenerated]
		get
		{
			return QY7Nc1ypLOI;
		}
		[CompilerGenerated]
		set
		{
			QY7Nc1ypLOI = value;
		}
	}

	public string SeismicCheckSuitability
	{
		[CompilerGenerated]
		get
		{
			return zudNc7w2vpg;
		}
		[CompilerGenerated]
		set
		{
			zudNc7w2vpg = value;
		}
	}

	public string PtotSuitability
	{
		[CompilerGenerated]
		get
		{
			return WRiNcOcRJ4g;
		}
		[CompilerGenerated]
		set
		{
			WRiNcOcRJ4g = value;
		}
	}

	public string LateralSuitability
	{
		[CompilerGenerated]
		get
		{
			return xd7NcqdJcuE;
		}
		[CompilerGenerated]
		set
		{
			xd7NcqdJcuE = value;
		}
	}

	public bool IsSeismicCandidate => SeismicCheckSuitability.StartsWith("Hợp lệ", StringComparison.OrdinalIgnoreCase);

	public bool IsPtotCandidate => PtotSuitability.StartsWith("Hợp lệ", StringComparison.OrdinalIgnoreCase);

	public bool IsEXCandidate => LateralSuitability.IndexOf("EX", StringComparison.OrdinalIgnoreCase) >= 0;

	public bool IsEYCandidate => LateralSuitability.IndexOf("EY", StringComparison.OrdinalIgnoreCase) >= 0;

	public override string ToString()
	{
		return Name;
	}

	internal static bool KlotiO6KIOuGvthFHFyX()
	{
		return XTsR7j6KfdEYnCIVRMPf == null;
	}
}
