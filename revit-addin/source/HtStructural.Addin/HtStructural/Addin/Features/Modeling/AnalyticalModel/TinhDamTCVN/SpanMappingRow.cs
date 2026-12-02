using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class SpanMappingRow : INotifyPropertyChanged
{
	[CompilerGenerated]
	private int t1fj6bK15bH;

	[CompilerGenerated]
	private string FUBj6vKlmD2;

	[CompilerGenerated]
	private double q9yj6BC3mM1;

	[CompilerGenerated]
	private string VTIj6GqLE4T;

	[CompilerGenerated]
	private string FLKj6hCUGSX;

	[CompilerGenerated]
	private string o0Rj6wXNPQr;

	[CompilerGenerated]
	private string zb1j6Qafi7C;

	[CompilerGenerated]
	private string VLDj668aCEP;

	[CompilerGenerated]
	private List<RevitSpanOption> gfwj6r9UlX3;

	[CompilerGenerated]
	private object OfOj6XwxoAy;

	[CompilerGenerated]
	private string Iwcj60x8Rgh;

	private int rvIj62l3KD3;

	internal static object pkKtPp6WPe02rp1My7Yr;

	public int DesignedSpanIndex
	{
		[CompilerGenerated]
		get
		{
			return t1fj6bK15bH;
		}
		[CompilerGenerated]
		set
		{
			t1fj6bK15bH = value;
		}
	}

	public string DesignedSpanName
	{
		[CompilerGenerated]
		get
		{
			return FUBj6vKlmD2;
		}
		[CompilerGenerated]
		set
		{
			FUBj6vKlmD2 = value;
		}
	}

	public double EtabsLength
	{
		[CompilerGenerated]
		get
		{
			return q9yj6BC3mM1;
		}
		[CompilerGenerated]
		set
		{
			q9yj6BC3mM1 = value;
		}
	}

	public string TopMainInfo
	{
		[CompilerGenerated]
		get
		{
			return VTIj6GqLE4T;
		}
		[CompilerGenerated]
		set
		{
			VTIj6GqLE4T = value;
		}
	}

	public string TopAddInfo
	{
		[CompilerGenerated]
		get
		{
			return FLKj6hCUGSX;
		}
		[CompilerGenerated]
		set
		{
			FLKj6hCUGSX = value;
		}
	}

	public string BottomMainInfo
	{
		[CompilerGenerated]
		get
		{
			return o0Rj6wXNPQr;
		}
		[CompilerGenerated]
		set
		{
			o0Rj6wXNPQr = value;
		}
	}

	public string BottomAddInfo
	{
		[CompilerGenerated]
		get
		{
			return zb1j6Qafi7C;
		}
		[CompilerGenerated]
		set
		{
			zb1j6Qafi7C = value;
		}
	}

	public string StirrupInfo
	{
		[CompilerGenerated]
		get
		{
			return VLDj668aCEP;
		}
		[CompilerGenerated]
		set
		{
			VLDj668aCEP = value;
		}
	}

	public List<RevitSpanOption> RevitSpansList
	{
		[CompilerGenerated]
		get
		{
			return gfwj6r9UlX3;
		}
		[CompilerGenerated]
		set
		{
			gfwj6r9UlX3 = value;
		}
	}

	public object RevitSpansReference
	{
		[CompilerGenerated]
		get
		{
			return OfOj6XwxoAy;
		}
		[CompilerGenerated]
		set
		{
			OfOj6XwxoAy = value;
		}
	}

	public string RevitSection
	{
		[CompilerGenerated]
		get
		{
			return Iwcj60x8Rgh;
		}
		[CompilerGenerated]
		set
		{
			Iwcj60x8Rgh = value;
		}
	}

	public int SelectedRevitSpanIndex
	{
		get
		{
			return rvIj62l3KD3;
		}
		set
		{
			rvIj62l3KD3 = value;
			C9cj6DySOXx("SelectedRevitSpanIndex");
			C9cj6DySOXx("SelectedRevitLength");
			C9cj6DySOXx("SelectedRevitSection");
		}
	}

	public string SelectedRevitLength
	{
		get
		{
			if (RevitSpansReference != null && rvIj62l3KD3 >= 0)
			{
				try
				{
					dynamic revitSpansReference = RevitSpansReference;
					if (rvIj62l3KD3 < revitSpansReference.Count)
					{
						dynamic val = revitSpansReference[rvIj62l3KD3];
						return $"{Math.Round((double)val.Length)} mm";
					}
				}
				catch
				{
				}
				return "-";
			}
			return "-";
		}
	}

	public string SelectedRevitSection
	{
		get
		{
			if (RevitSpansReference == null || rvIj62l3KD3 < 0)
			{
				return "-";
			}
			return RevitSection ?? "-";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void C9cj6DySOXx([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool X3o6b36WRDicgDwrXvPY()
	{
		return pkKtPp6WPe02rp1My7Yr == null;
	}
}
