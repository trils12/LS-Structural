using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

public class PierGroupItem : INotifyPropertyChanged
{
	[CompilerGenerated]
	private int vnQm7GQ4XxE;

	private string Vt0m7hRYY3N;

	[CompilerGenerated]
	private double IZcm7wYbUa9;

	[CompilerGenerated]
	private double kQJm7QEuG8M;

	[CompilerGenerated]
	private string gBJm7697MCN;

	[CompilerGenerated]
	private int t99m7rWqBEG;

	[CompilerGenerated]
	private string M88m7XsLb9W;

	[CompilerGenerated]
	private string Lmhm7072TQs;

	[CompilerGenerated]
	private bool hq2m72PvULe = true;

	[CompilerGenerated]
	private List<string> u3Im7f5aE9k = new List<string>();

	private static object VnftCK6hslfX2j1o76CG;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return vnQm7GQ4XxE;
		}
		[CompilerGenerated]
		set
		{
			vnQm7GQ4XxE = value;
		}
	}

	public string PierName
	{
		get
		{
			return Vt0m7hRYY3N;
		}
		set
		{
			Vt0m7hRYY3N = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("PierName"));
		}
	}

	public double CenterX
	{
		[CompilerGenerated]
		get
		{
			return IZcm7wYbUa9;
		}
		[CompilerGenerated]
		set
		{
			IZcm7wYbUa9 = value;
		}
	}

	public double CenterY
	{
		[CompilerGenerated]
		get
		{
			return kQJm7QEuG8M;
		}
		[CompilerGenerated]
		set
		{
			kQJm7QEuG8M = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return gBJm7697MCN;
		}
		[CompilerGenerated]
		set
		{
			gBJm7697MCN = value;
		}
	}

	public int WallCount
	{
		[CompilerGenerated]
		get
		{
			return t99m7rWqBEG;
		}
		[CompilerGenerated]
		set
		{
			t99m7rWqBEG = value;
		}
	}

	public string StoriesText
	{
		[CompilerGenerated]
		get
		{
			return M88m7XsLb9W;
		}
		[CompilerGenerated]
		set
		{
			M88m7XsLb9W = value;
		}
	}

	public string CurrentPier
	{
		[CompilerGenerated]
		get
		{
			return Lmhm7072TQs;
		}
		[CompilerGenerated]
		set
		{
			Lmhm7072TQs = value;
		}
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		get
		{
			return hq2m72PvULe;
		}
		[CompilerGenerated]
		set
		{
			hq2m72PvULe = value;
		}
	}

	public List<string> AreaNames
	{
		[CompilerGenerated]
		get
		{
			return u3Im7f5aE9k;
		}
		[CompilerGenerated]
		set
		{
			u3Im7f5aE9k = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	internal static bool LnChqk6hH4fXWiXD8VOV()
	{
		return VnftCK6hslfX2j1o76CG == null;
	}
}
