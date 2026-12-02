using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Stirrup;

public class ColumnWallStirrupSpan : ObservableObject
{
	private int VdWn0XwDGYr;

	private double Yk3n00CRfIB;

	private bool aX2n02beXID = true;

	private string YySn0fN5vJT = "All";

	private bool Xstn0Im6VZb;

	[CompilerGenerated]
	private Dictionary<string, ColumnWallSpacingData> DsJn0y63wJJ = new Dictionary<string, ColumnWallSpacingData>();

	[CompilerGenerated]
	private XYZ eFCn0SS0SAB;

	[CompilerGenerated]
	private XYZ lywn0WQYvCt;

	[CompilerGenerated]
	private double sBtn08uIFk9;

	[CompilerGenerated]
	private double yI6n05kaiXO;

	[CompilerGenerated]
	private string V64n0uEjS3B;

	[CompilerGenerated]
	private static readonly List<string> Coun01XVWvO;

	private double BSUn07qfttE = 4.0;

	private double s45n0OpCyy7 = 50.0;

	private double Oryn0qBV8Km = 50.0;

	internal static object kBJtI2hFQVu31R0LuTql;

	[JsonIgnore]
	public bool IsSelected
	{
		get
		{
			return Xstn0Im6VZb;
		}
		set
		{
			Xstn0Im6VZb = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public Dictionary<string, ColumnWallSpacingData> ValidGroups
	{
		[CompilerGenerated]
		get
		{
			return DsJn0y63wJJ;
		}
		[CompilerGenerated]
		set
		{
			DsJn0y63wJJ = value;
		}
	}

	private ColumnWallSpacingData CurrentData
	{
		get
		{
			if (ValidGroups.ContainsKey(YySn0fN5vJT))
			{
				return ValidGroups[YySn0fN5vJT];
			}
			return ValidGroups["All"];
		}
	}

	[JsonIgnore]
	public XYZ StartPoint
	{
		[CompilerGenerated]
		get
		{
			return eFCn0SS0SAB;
		}
		[CompilerGenerated]
		set
		{
			eFCn0SS0SAB = value;
		}
	}

	[JsonIgnore]
	public XYZ EndPoint
	{
		[CompilerGenerated]
		get
		{
			return lywn0WQYvCt;
		}
		[CompilerGenerated]
		set
		{
			lywn0WQYvCt = value;
		}
	}

	public double StartZ
	{
		[CompilerGenerated]
		get
		{
			return sBtn08uIFk9;
		}
		[CompilerGenerated]
		set
		{
			sBtn08uIFk9 = value;
		}
	}

	public double EndZ
	{
		[CompilerGenerated]
		get
		{
			return yI6n05kaiXO;
		}
		[CompilerGenerated]
		set
		{
			yI6n05kaiXO = value;
		}
	}

	public int Index
	{
		get
		{
			return VdWn0XwDGYr;
		}
		set
		{
			VdWn0XwDGYr = value;
			OnPropertyChanged("Index");
		}
	}

	public string ElementName
	{
		[CompilerGenerated]
		get
		{
			return V64n0uEjS3B;
		}
		[CompilerGenerated]
		set
		{
			V64n0uEjS3B = value;
		}
	}

	public string SpanName => $"Đoạn {Index + 1}";

	public static List<string> AvailableDistributionModes
	{
		[CompilerGenerated]
		get
		{
			return Coun01XVWvO;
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
			return "Đai C - L - C";
		}
		set
		{
			if (!(value == "Đai C - L - C"))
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

	public double ZoneDivisor
	{
		get
		{
			return BSUn07qfttE;
		}
		set
		{
			BSUn07qfttE = value;
			OnPropertyChanged("ZoneDivisor");
			S3Tn0647MBt();
		}
	}

	public double SupportRounding
	{
		get
		{
			return s45n0OpCyy7;
		}
		set
		{
			s45n0OpCyy7 = value;
			OnPropertyChanged("SupportRounding");
			S3Tn0647MBt();
		}
	}

	public double EndOffset
	{
		get
		{
			return Oryn0qBV8Km;
		}
		set
		{
			Oryn0qBV8Km = value;
			OnPropertyChanged("EndOffset");
			S3Tn0647MBt();
		}
	}

	private double EffectiveLength => Math.Max(0.0, Length - 2.0 * EndOffset);

	public string BottomZoneLength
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

	public string TopZoneLength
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

	public string CenterZoneLength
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
			return Yk3n00CRfIB;
		}
		set
		{
			Yk3n00CRfIB = value;
			OnPropertyChanged("Length");
			S3Tn0647MBt();
		}
	}

	public bool IsZoneMode
	{
		get
		{
			return !CurrentData.IsUniformMode;
		}
		set
		{
			CurrentData.IsUniformMode = !value;
			OnPropertyChanged("IsZoneMode");
			OnPropertyChanged("IsUniformMode");
			S3Tn0647MBt();
			OnPropertyChanged("DistributionMode");
			OnPropertyChanged("SpacingSupportDisplay");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public bool IsUniformMode
	{
		get
		{
			return CurrentData.IsUniformMode;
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
			return CurrentData.SpacingSupport;
		}
		set
		{
			CurrentData.SpacingSupport = value;
			OnPropertyChanged("SpacingSupport");
			OnPropertyChanged("SpacingSupportDisplay");
		}
	}

	public double SpacingCenter
	{
		get
		{
			return CurrentData.SpacingCenter;
		}
		set
		{
			CurrentData.SpacingCenter = value;
			OnPropertyChanged("SpacingCenter");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public double SpacingUniform
	{
		get
		{
			return CurrentData.SpacingUniform;
		}
		set
		{
			CurrentData.SpacingUniform = value;
			OnPropertyChanged("SpacingUniform");
			OnPropertyChanged("SpacingCenterDisplay");
		}
	}

	public ColumnWallStirrupSpan()
	{
		ValidGroups["All"] = new ColumnWallSpacingData
		{
			IsUniformMode = false,
			SpacingSupport = 100.0,
			SpacingCenter = 200.0,
			SpacingUniform = 150.0
		};
		XhQn0QjDTHh("All");
	}

	public void XhQn0QjDTHh(string string_2)
	{
		if (!string.IsNullOrEmpty(string_2))
		{
			YySn0fN5vJT = string_2;
			if (!ValidGroups.ContainsKey(YySn0fN5vJT))
			{
				ColumnWallSpacingData columnWallSpacingData = (ValidGroups.ContainsKey("All") ? ValidGroups["All"] : new ColumnWallSpacingData());
				ValidGroups[YySn0fN5vJT] = new ColumnWallSpacingData
				{
					IsUniformMode = columnWallSpacingData.IsUniformMode,
					SpacingSupport = columnWallSpacingData.SpacingSupport,
					SpacingCenter = columnWallSpacingData.SpacingCenter,
					SpacingUniform = columnWallSpacingData.SpacingUniform
				};
			}
			J1Rn0rZ9aYA();
		}
	}

	private double Round(double val)
	{
		if (SupportRounding > 0.0)
		{
			return Math.Round(val / SupportRounding) * SupportRounding;
		}
		return val;
	}

	private void S3Tn0647MBt()
	{
		OnPropertyChanged("BottomZoneLength");
		OnPropertyChanged("TopZoneLength");
		OnPropertyChanged("CenterZoneLength");
	}

	private void J1Rn0rZ9aYA()
	{
		OnPropertyChanged("IsZoneMode");
		OnPropertyChanged("IsUniformMode");
		OnPropertyChanged("DistributionMode");
		OnPropertyChanged("SpacingSupport");
		OnPropertyChanged("SpacingCenter");
		OnPropertyChanged("SpacingUniform");
		OnPropertyChanged("SpacingSupportDisplay");
		OnPropertyChanged("SpacingCenterDisplay");
		S3Tn0647MBt();
	}

	static ColumnWallStirrupSpan()
	{
		Coun01XVWvO = new List<string> { "Đai C - L - C", "Rải đều" };
	}

	internal static bool luY4e8hF6QbQZPrn9Gt0()
	{
		return kBJtI2hFQVu31R0LuTql == null;
	}
}
