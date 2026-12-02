using System;
using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LoadPatternItem : INotifyPropertyChanged
{
	private string gU2xjG4GJ63;

	private int yfoxjhuDey6;

	private double kVsxjw7aANM;

	private bool gdfxjQcfm87;

	internal static object PY4CfO6iq9QwypfQN8ix;

	public string Name
	{
		get
		{
			return gU2xjG4GJ63;
		}
		set
		{
			gU2xjG4GJ63 = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Name"));
		}
	}

	public int Type
	{
		get
		{
			return yfoxjhuDey6;
		}
		set
		{
			yfoxjhuDey6 = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Type"));
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("TypeName"));
		}
	}

	public string TypeName => yfoxjhuDey6 switch
	{
		8 => "Other", 
		1 => "Dead (Tinh tai)", 
		2 => "SuperDead (Tinh tai them)", 
		3 => "Live (Hoat tai)", 
		4 => "Red. Live", 
		5 => "Seismic (Dong dat)", 
		6 => "Wind (Gio)", 
		7 => "Snow (Tuyet)", 
		_ => $"Type {yfoxjhuDey6}", 
	};

	public double Multiplier
	{
		get
		{
			return kVsxjw7aANM;
		}
		set
		{
			kVsxjw7aANM = Math.Round(value, 4);
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Multiplier"));
			if (kVsxjw7aANM <= 0.0 || gdfxjQcfm87)
			{
				if (kVsxjw7aANM == 0.0 && gdfxjQcfm87)
				{
					gdfxjQcfm87 = false;
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
				}
			}
			else
			{
				gdfxjQcfm87 = true;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return gdfxjQcfm87;
		}
		set
		{
			if (gdfxjQcfm87 == value)
			{
				return;
			}
			gdfxjQcfm87 = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
			if (gdfxjQcfm87)
			{
				if (kVsxjw7aANM == 0.0)
				{
					string text = gU2xjG4GJ63.ToLower();
					if (yfoxjhuDey6 != 3 && !text.StartsWith("live") && !text.Contains("hoat") && !text.Contains("ht"))
					{
						kVsxjw7aANM = 1.0;
					}
					else
					{
						kVsxjw7aANM = 0.3;
					}
					PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Multiplier"));
				}
			}
			else
			{
				kVsxjw7aANM = 0.0;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Multiplier"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LoadPatternItem(string string_1, int int_0)
	{
		gU2xjG4GJ63 = string_1;
		yfoxjhuDey6 = int_0;
		kVsxjw7aANM = 0.0;
		gdfxjQcfm87 = false;
	}

	internal static bool oitL7X6igjIgQ8HPaZQE()
	{
		return PY4CfO6iq9QwypfQN8ix == null;
	}
}
