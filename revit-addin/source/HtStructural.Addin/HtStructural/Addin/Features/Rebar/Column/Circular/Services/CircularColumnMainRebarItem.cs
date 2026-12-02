using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Column.Circular.Services;

public class CircularColumnMainRebarItem : ObservableObject
{
	private string dLvnhNxameW;

	private int J3AnhcQq13e;

	private string G6knhTDoSNP = "D20";

	private int LGBnh3pdK1c = 6;

	[CompilerGenerated]
	private double k4EnhZhQueF;

	private bool btknhPANJ4I;

	private bool GuhnhRsEHdm;

	private double rwFnhJ5JtsU = 400.0;

	private double jjjnhDSGoC2 = 25.0;

	private static object NfN2bvhADrAxyIkdAteA;

	public string StoryName
	{
		get
		{
			return dLvnhNxameW;
		}
		set
		{
			dLvnhNxameW = value;
			OnPropertyChanged("StoryName");
		}
	}

	public int StoryIndex
	{
		get
		{
			return J3AnhcQq13e;
		}
		set
		{
			J3AnhcQq13e = value;
			OnPropertyChanged("StoryIndex");
		}
	}

	public string Diameter
	{
		get
		{
			return G6knhTDoSNP;
		}
		set
		{
			if (G6knhTDoSNP != value)
			{
				G6knhTDoSNP = value;
				OnPropertyChanged("Diameter");
				OnPropertyChanged("ReinforcementRatioPercent");
				OnPropertyChanged("ReinforcementRatioText");
			}
		}
	}

	public int TotalQuantity
	{
		get
		{
			return LGBnh3pdK1c;
		}
		set
		{
			if (LGBnh3pdK1c != value)
			{
				LGBnh3pdK1c = value;
				OnPropertyChanged("TotalQuantity");
				OnPropertyChanged("ReinforcementRatioPercent");
				OnPropertyChanged("ReinforcementRatioText");
			}
		}
	}

	public double SectionDiameter
	{
		[CompilerGenerated]
		get
		{
			return k4EnhZhQueF;
		}
		[CompilerGenerated]
		set
		{
			k4EnhZhQueF = value;
		}
	}

	public double ReinforcementRatioPercent
	{
		get
		{
			double sectionDiameter = SectionDiameter;
			double num = eLPnhjjCEq1(Diameter);
			if (!(sectionDiameter > 10.0) || num <= 0.0 || TotalQuantity <= 0)
			{
				return 0.0;
			}
			double num2 = (double)TotalQuantity * Math.PI * 0.25 * num * num;
			double num3 = Math.PI / 4.0 * sectionDiameter * sectionDiameter;
			if (!(num3 <= 0.0))
			{
				return num2 / num3 * 100.0;
			}
			return 0.0;
		}
	}

	public string ReinforcementRatioText => $"{ReinforcementRatioPercent:0.00}%";

	public bool HasTopAnchor
	{
		get
		{
			return btknhPANJ4I;
		}
		set
		{
			btknhPANJ4I = value;
			OnPropertyChanged("HasTopAnchor");
		}
	}

	public bool IsDowel
	{
		get
		{
			return GuhnhRsEHdm;
		}
		set
		{
			GuhnhRsEHdm = value;
			OnPropertyChanged("IsDowel");
		}
	}

	public double BeamDepth
	{
		get
		{
			return rwFnhJ5JtsU;
		}
		set
		{
			rwFnhJ5JtsU = value;
			OnPropertyChanged("BeamDepth");
		}
	}

	public double Cover
	{
		get
		{
			return jjjnhDSGoC2;
		}
		set
		{
			jjjnhDSGoC2 = value;
			OnPropertyChanged("Cover");
		}
	}

	public void pQvnhmgfMaV()
	{
		OnPropertyChanged("SectionDiameter");
		OnPropertyChanged("ReinforcementRatioPercent");
		OnPropertyChanged("ReinforcementRatioText");
	}

	private static double eLPnhjjCEq1(string string_2)
	{
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return 0.0;
		}
		if (double.TryParse(new string(string_2.Where((char c) => char.IsDigit(c) || c == '.').ToArray()), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return 0.0;
	}

	internal static bool r8Pm0KhAbKqLbTxdDJWv()
	{
		return NfN2bvhADrAxyIkdAteA == null;
	}
}
