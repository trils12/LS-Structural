using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility;

public class BeamStirrupSpan : ObservableObject
{
	private int NQqnBYBg0Zj;

	private double xPwnBdFLEgA;

	private bool PIGnBpBmHZp;

	[CompilerGenerated]
	private Dictionary<string, StirrupSpacingGroup> qUNnBt7B0jj = new Dictionary<string, StirrupSpacingGroup>();

	private StirrupSpacingGroup lnLnBzucwYF;

	private string OY5nGVgC8wl;

	private double StartX;

	private double StartY;

	private double StartZ;

	private double EndX;

	private double EndY;

	private double EndZ;

	[CompilerGenerated]
	private string nulnGnTsUcx;

	[CompilerGenerated]
	private static readonly List<string> K82nGsROtOd;

	[CompilerGenerated]
	private List<string> SounGHqhnYX = new List<string>();

	[CompilerGenerated]
	private List<string> rxpnGUU0S8T = new List<string>();

	private string krvnGLsL4cj;

	private string CUbnGCdkhrt;

	private double ytMnGipCkiA = 4.0;

	private double XdWnGe85pW5 = 1.0;

	private double MEmnGlkvSCt = 50.0;

	internal static object WHBSpshAe4l1D2xIQZ9W;

	public Dictionary<string, StirrupSpacingGroup> ValidGroups
	{
		[CompilerGenerated]
		get
		{
			return qUNnBt7B0jj;
		}
		[CompilerGenerated]
		set
		{
			qUNnBt7B0jj = value;
		}
	}

	[JsonIgnore]
	public bool IsSelected
	{
		get
		{
			return PIGnBpBmHZp;
		}
		set
		{
			PIGnBpBmHZp = value;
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
			return NQqnBYBg0Zj;
		}
		set
		{
			NQqnBYBg0Zj = value;
			OnPropertyChanged("Index");
		}
	}

	public string BeamName
	{
		[CompilerGenerated]
		get
		{
			return nulnGnTsUcx;
		}
		[CompilerGenerated]
		set
		{
			nulnGnTsUcx = value;
		}
	}

	public string SpanName => $"Span {Index + 1}";

	public static List<string> AvailableDistributionModes
	{
		[CompilerGenerated]
		get
		{
			return K82nGsROtOd;
		}
	}

	public string DistributionMode
	{
		get
		{
			if (!IsZoneMode)
			{
				return "Rải đều";
			}
			return "Gối - Nhịp - Gối";
		}
		set
		{
			if (value == "Gối - Nhịp - Gối")
			{
				IsZoneMode = true;
			}
			else
			{
				IsZoneMode = false;
			}
			OnPropertyChanged("DistributionMode");
		}
	}

	public List<string> AvailableBarTypes
	{
		[CompilerGenerated]
		get
		{
			return SounGHqhnYX;
		}
		[CompilerGenerated]
		set
		{
			SounGHqhnYX = value;
		}
	}

	public List<string> AvailableShapes
	{
		[CompilerGenerated]
		get
		{
			return rxpnGUU0S8T;
		}
		[CompilerGenerated]
		set
		{
			rxpnGUU0S8T = value;
		}
	}

	public string SelectedBarType
	{
		get
		{
			return krvnGLsL4cj;
		}
		set
		{
			krvnGLsL4cj = value;
			OnPropertyChanged("SelectedBarType");
		}
	}

	public string SelectedShape
	{
		get
		{
			return CUbnGCdkhrt;
		}
		set
		{
			CUbnGCdkhrt = value;
			OnPropertyChanged("SelectedShape");
		}
	}

	public double ZoneDivisor
	{
		get
		{
			return ytMnGipCkiA;
		}
		set
		{
			ytMnGipCkiA = value;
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
			return XdWnGe85pW5;
		}
		set
		{
			XdWnGe85pW5 = value;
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
			return MEmnGlkvSCt;
		}
		set
		{
			MEmnGlkvSCt = value;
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
			if (!IsZoneMode)
			{
				return "";
			}
			return Round(EffectiveLength / ZoneDivisor).ToString("F0");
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
			if (IsZoneMode)
			{
				return (EffectiveLength - 2.0 * Round(EffectiveLength / ZoneDivisor)).ToString("F0");
			}
			return EffectiveLength.ToString("F0");
		}
	}

	public double Length
	{
		get
		{
			return xPwnBdFLEgA;
		}
		set
		{
			xPwnBdFLEgA = value;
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
			return lnLnBzucwYF.IsZoneMode;
		}
		set
		{
			lnLnBzucwYF.IsZoneMode = value;
			if (lnLnBzucwYF.IsZoneMode)
			{
				if (lnLnBzucwYF.SpacingSupport <= 0.0)
				{
					lnLnBzucwYF.SpacingSupport = 100.0;
				}
				if (lnLnBzucwYF.SpacingCenter <= 0.0)
				{
					lnLnBzucwYF.SpacingCenter = 200.0;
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
			return !lnLnBzucwYF.IsZoneMode;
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
			if (!IsUniformMode)
			{
				return SpacingCenter.ToString();
			}
			return SpacingUniform.ToString();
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
			return lnLnBzucwYF.SpacingSupport;
		}
		set
		{
			lnLnBzucwYF.SpacingSupport = value;
			OnPropertyChanged("SpacingSupport");
			OnPropertyChanged("SpacingSupportDisplay");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return lnLnBzucwYF.SpacingCenter;
		}
		set
		{
			lnLnBzucwYF.SpacingCenter = value;
			OnPropertyChanged("SpacingCenter");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public double SpacingUniform
	{
		get
		{
			return lnLnBzucwYF.SpacingUniform;
		}
		set
		{
			lnLnBzucwYF.SpacingUniform = value;
			OnPropertyChanged("SpacingUniform");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public void I7FnBFKSf6E(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			string_3 = "All";
		}
		if (!ValidGroups.ContainsKey(string_3))
		{
			if (!ValidGroups.ContainsKey("All"))
			{
				ValidGroups[string_3] = new StirrupSpacingGroup();
			}
			else
			{
				StirrupSpacingGroup stirrupSpacingGroup2 = ValidGroups["All"];
				ValidGroups[string_3] = new StirrupSpacingGroup
				{
					SpacingSupport = stirrupSpacingGroup2.SpacingSupport,
					SpacingCenter = stirrupSpacingGroup2.SpacingCenter,
					SpacingUniform = stirrupSpacingGroup2.SpacingUniform,
					IsZoneMode = stirrupSpacingGroup2.IsZoneMode
				};
			}
		}
		OY5nGVgC8wl = string_3;
		lnLnBzucwYF = ValidGroups[string_3];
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

	public BeamStirrupSpan()
	{
		I7FnBFKSf6E("All");
	}

	private double Round(double val)
	{
		if (SupportRounding > 0.0)
		{
			return Math.Round(val / SupportRounding) * SupportRounding;
		}
		return val;
	}

	static BeamStirrupSpan()
	{
		K82nGsROtOd = new List<string> { "Gối - Nhịp - Gối", "Rải đều" };
	}

	internal static bool SCi6DuhAlSKIkobHxuj0()
	{
		return WHBSpshAe4l1D2xIQZ9W == null;
	}
}
