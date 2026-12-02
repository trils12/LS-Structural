using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class WallTypeLoadConfig : ObservableObject
{
	private bool klL9vwsrvd0 = true;

	private double fvG9vQ0f6x4;

	[CompilerGenerated]
	private string FLY9v685YXl;

	[CompilerGenerated]
	private double DOK9vrDOt78;

	[CompilerGenerated]
	private double dJb9vXSUbPa;

	private int xlT9v0WG2kD;

	private string w0Z9v23MFYP;

	internal static object TklpMUQdGm50Q3faDQZo;

	public bool IsChecked
	{
		get
		{
			return klL9vwsrvd0;
		}
		set
		{
			klL9vwsrvd0 = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string WallTypeName
	{
		[CompilerGenerated]
		get
		{
			return FLY9v685YXl;
		}
		[CompilerGenerated]
		set
		{
			FLY9v685YXl = value;
		}
	}

	public double Thickness
	{
		[CompilerGenerated]
		get
		{
			return DOK9vrDOt78;
		}
		[CompilerGenerated]
		set
		{
			DOK9vrDOt78 = value;
		}
	}

	public double DefaultHeight
	{
		[CompilerGenerated]
		get
		{
			return dJb9vXSUbPa;
		}
		[CompilerGenerated]
		set
		{
			dJb9vXSUbPa = value;
		}
	}

	public int Count
	{
		get
		{
			return xlT9v0WG2kD;
		}
		set
		{
			xlT9v0WG2kD = value;
			OnPropertyChanged("Count");
		}
	}

	public string MatchedConfigName
	{
		get
		{
			return w0Z9v23MFYP;
		}
		set
		{
			w0Z9v23MFYP = value;
			OnPropertyChanged("MatchedConfigName");
		}
	}

	public double MappedAreaLoad
	{
		get
		{
			return fvG9vQ0f6x4;
		}
		set
		{
			fvG9vQ0f6x4 = value;
			OnPropertyChanged("MappedAreaLoad");
		}
	}

	public double zmL9vhWfa4h(double double_3, double double_4 = 1.0)
	{
		return Math.Round(MappedAreaLoad * (double_3 / 1000.0) * double_4, 2);
	}

	public override string ToString()
	{
		return $"{WallTypeName} ({Thickness}mm) x{Count}";
	}

	internal static bool VnxWqFQdhIb5AgWDPagI()
	{
		return TklpMUQdGm50Q3faDQZo == null;
	}
}
