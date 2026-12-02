using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class BeamSpanStirrupItem : ObservableObject
{
	private int jEBnkpb3h0K;

	private double Shfnktrpr48;

	private bool nRQnkzUwyA6;

	[CompilerGenerated]
	private Dictionary<string, StirrupSpacingConfig> RM7nAVgaLD4 = new Dictionary<string, StirrupSpacingConfig>();

	private StirrupSpacingConfig g3ynAnmej27;

	private string xkYnAsTysmu;

	private double StartX;

	private double StartY;

	private double StartZ;

	private double EndX;

	private double EndY;

	private double EndZ;

	[CompilerGenerated]
	private string mfKnAHdfuaD;

	[CompilerGenerated]
	private static readonly List<string> jXbnAUm6tRO;

	[CompilerGenerated]
	private List<string> P0FnALydomh = new List<string>();

	[CompilerGenerated]
	private List<string> LZ2nACQXNeu = new List<string>();

	private string lxHnAiGJllu;

	private string CTPnAekBO8o;

	private double B2lnAldFy7F = 4.0;

	private double pXDnAMb3UPU = 1.0;

	private double zrXnA9HrxeN = 50.0;

	private static object nTD998hzp5jHSZww4XSy;

	public Dictionary<string, StirrupSpacingConfig> ValidGroups
	{
		[CompilerGenerated]
		get
		{
			return RM7nAVgaLD4;
		}
		[CompilerGenerated]
		set
		{
			RM7nAVgaLD4 = value;
		}
	}

	[JsonIgnore]
	public bool IsSelected
	{
		get
		{
			return nRQnkzUwyA6;
		}
		set
		{
			nRQnkzUwyA6 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	[JsonIgnore]
	public XYZ StartPoint
	{
		get
		{
			return new XYZ(StartX, StartY, StartZ);
		}
		set
		{
			if (value != null)
			{
				StartX = value.X;
				StartY = value.Y;
				StartZ = value.Z;
			}
		}
	}

	[JsonIgnore]
	public XYZ EndPoint
	{
		get
		{
			return new XYZ(EndX, EndY, EndZ);
		}
		set
		{
			if (value != null)
			{
				EndX = value.X;
				EndY = value.Y;
				EndZ = value.Z;
			}
		}
	}

	public int Index
	{
		get
		{
			return jEBnkpb3h0K;
		}
		set
		{
			jEBnkpb3h0K = value;
			OnPropertyChanged("Index");
		}
	}

	public string BeamName
	{
		[CompilerGenerated]
		get
		{
			return mfKnAHdfuaD;
		}
		[CompilerGenerated]
		set
		{
			mfKnAHdfuaD = value;
		}
	}

	public string SpanName => $"Span {Index + 1}";

	public static List<string> AvailableDistributionModes
	{
		[CompilerGenerated]
		get
		{
			return jXbnAUm6tRO;
		}
	}

	public string DistributionMode
	{
		get
		{
			if (IsZoneMode)
			{
				return "Gối - Nhịp - Gối";
			}
			return "Rải đều";
		}
		set
		{
			if (!(value == "Gối - Nhịp - Gối"))
			{
				IsZoneMode = false;
			}
			else
			{
				IsZoneMode = true;
			}
			OnPropertyChanged("DistributionMode");
		}
	}

	public List<string> AvailableBarTypes
	{
		[CompilerGenerated]
		get
		{
			return P0FnALydomh;
		}
		[CompilerGenerated]
		set
		{
			P0FnALydomh = value;
		}
	}

	public List<string> AvailableShapes
	{
		[CompilerGenerated]
		get
		{
			return LZ2nACQXNeu;
		}
		[CompilerGenerated]
		set
		{
			LZ2nACQXNeu = value;
		}
	}

	public string SelectedBarType
	{
		get
		{
			return lxHnAiGJllu;
		}
		set
		{
			lxHnAiGJllu = value;
			OnPropertyChanged("SelectedBarType");
		}
	}

	public string SelectedShape
	{
		get
		{
			return CTPnAekBO8o;
		}
		set
		{
			CTPnAekBO8o = value;
			OnPropertyChanged("SelectedShape");
		}
	}

	public double ZoneDivisor
	{
		get
		{
			return B2lnAldFy7F;
		}
		set
		{
			B2lnAldFy7F = value;
			OnPropertyChanged("ZoneDivisor");
			OnPropertyChanged("LeftSupportLength");
			OnPropertyChanged("RightSupportLength");
			OnPropertyChanged("CenterLength");
		}
	}

	public double SupportRounding
	{
		get
		{
			return pXDnAMb3UPU;
		}
		set
		{
			pXDnAMb3UPU = value;
			OnPropertyChanged("SupportRounding");
			OnPropertyChanged("LeftSupportLength");
			OnPropertyChanged("RightSupportLength");
			OnPropertyChanged("CenterLength");
		}
	}

	public double EndOffset
	{
		get
		{
			return zrXnA9HrxeN;
		}
		set
		{
			zrXnA9HrxeN = value;
			OnPropertyChanged("EndOffset");
			OnPropertyChanged("LeftSupportLength");
			OnPropertyChanged("RightSupportLength");
			OnPropertyChanged("CenterLength");
		}
	}

	private double EffectiveLength => Math.Max(0.0, Length - 2.0 * EndOffset);

	public string LeftSupportLength
	{
		get
		{
			if (IsZoneMode)
			{
				return Round(EffectiveLength / ZoneDivisor).ToString("F0");
			}
			return "";
		}
	}

	public string RightSupportLength
	{
		get
		{
			if (!IsZoneMode)
			{
				return "";
			}
			return Round(EffectiveLength / ZoneDivisor).ToString("F0");
		}
	}

	public string CenterLength
	{
		get
		{
			if (!IsZoneMode)
			{
				return EffectiveLength.ToString("F0");
			}
			return (EffectiveLength - 2.0 * Round(EffectiveLength / ZoneDivisor)).ToString("F0");
		}
	}

	public double Length
	{
		get
		{
			return Shfnktrpr48;
		}
		set
		{
			Shfnktrpr48 = value;
			OnPropertyChanged("Length");
			OnPropertyChanged("LeftSupportLength");
			OnPropertyChanged("RightSupportLength");
			OnPropertyChanged("CenterLength");
		}
	}

	public bool IsZoneMode
	{
		get
		{
			return g3ynAnmej27.IsZoneMode;
		}
		set
		{
			g3ynAnmej27.IsZoneMode = value;
			if (g3ynAnmej27.IsZoneMode)
			{
				if (!(g3ynAnmej27.SpacingSupport > 0.0))
				{
					g3ynAnmej27.SpacingSupport = 100.0;
				}
				if (g3ynAnmej27.SpacingCenter <= 0.0)
				{
					g3ynAnmej27.SpacingCenter = 200.0;
				}
			}
			OnPropertyChanged("IsZoneMode");
			OnPropertyChanged("IsUniformMode");
			OnPropertyChanged("LeftSupportLength");
			OnPropertyChanged("RightSupportLength");
			OnPropertyChanged("CenterLength");
			OnPropertyChanged("DistributionMode");
			OnPropertyChanged("SpacingSupportDisplay");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public bool IsUniformMode
	{
		get
		{
			return !g3ynAnmej27.IsZoneMode;
		}
		set
		{
			IsZoneMode = !value;
		}
	}

	public string SpacingSupportDisplay
	{
		get
		{
			if (IsUniformMode)
			{
				return "";
			}
			return SpacingSupport.ToString();
		}
		set
		{
			if (!IsUniformMode && double.TryParse(value, out var result))
			{
				SpacingSupport = result;
			}
			OnPropertyChanged("SpacingSupportDisplay");
		}
	}

	public string SpacingCenterDisplay
	{
		get
		{
			if (IsUniformMode)
			{
				return SpacingUniform.ToString();
			}
			return SpacingCenter.ToString();
		}
		set
		{
			if (double.TryParse(value, out var result))
			{
				if (IsUniformMode)
				{
					SpacingUniform = result;
				}
				else
				{
					SpacingCenter = result;
				}
			}
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public double SpacingSupport
	{
		get
		{
			return g3ynAnmej27.SpacingSupport;
		}
		set
		{
			g3ynAnmej27.SpacingSupport = value;
			OnPropertyChanged("SpacingSupport");
			OnPropertyChanged("SpacingSupportDisplay");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return g3ynAnmej27.SpacingCenter;
		}
		set
		{
			g3ynAnmej27.SpacingCenter = value;
			OnPropertyChanged("SpacingCenter");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public double SpacingUniform
	{
		get
		{
			return g3ynAnmej27.SpacingUniform;
		}
		set
		{
			g3ynAnmej27.SpacingUniform = value;
			OnPropertyChanged("SpacingUniform");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public void yDRnkd6nMrH(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			string_3 = "All";
		}
		if (!ValidGroups.ContainsKey(string_3))
		{
			if (!ValidGroups.ContainsKey("All"))
			{
				ValidGroups[string_3] = new StirrupSpacingConfig();
			}
			else
			{
				StirrupSpacingConfig uqUF6nkKAoAaCffI0gQ = ValidGroups["All"];
				ValidGroups[string_3] = new StirrupSpacingConfig
				{
					SpacingSupport = uqUF6nkKAoAaCffI0gQ.SpacingSupport,
					SpacingCenter = uqUF6nkKAoAaCffI0gQ.SpacingCenter,
					SpacingUniform = uqUF6nkKAoAaCffI0gQ.SpacingUniform,
					IsZoneMode = uqUF6nkKAoAaCffI0gQ.IsZoneMode
				};
			}
		}
		xkYnAsTysmu = string_3;
		g3ynAnmej27 = ValidGroups[string_3];
		OnPropertyChanged("IsZoneMode");
		OnPropertyChanged("IsUniformMode");
		OnPropertyChanged("SpacingSupport");
		OnPropertyChanged("SpacingCenter");
		OnPropertyChanged("SpacingUniform");
		OnPropertyChanged("DistributionMode");
		OnPropertyChanged("SpacingSupportDisplay");
		OnPropertyChanged("SpacingCenterDisplay");
		OnPropertyChanged("LeftSupportLength");
		OnPropertyChanged("RightSupportLength");
		OnPropertyChanged("CenterLength");
	}

	public BeamSpanStirrupItem()
	{
		yDRnkd6nMrH("All");
	}

	private double Round(double val)
	{
		if (SupportRounding > 0.0)
		{
			return Math.Round(val / SupportRounding) * SupportRounding;
		}
		return val;
	}

	static BeamSpanStirrupItem()
	{
		jXbnAUm6tRO = new List<string> { "Gối - Nhịp - Gối", "Rải đều" };
	}

	internal static bool gFC3TqhztOcblodjL7OV()
	{
		return nTD998hzp5jHSZww4XSy == null;
	}
}
