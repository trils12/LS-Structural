using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Setup.HtMCP.UI;

public class WorkflowLevelItem : INotifyPropertyChanged
{
	private readonly Action IkTLk3IAVfi;

	[CompilerGenerated]
	private long LZVLkZDCM6M;

	[CompilerGenerated]
	private string Lm2LkPMCKVx;

	[CompilerGenerated]
	private double PYiLkRa1oE8;

	[CompilerGenerated]
	private string DMOLkJ8QNqh;

	[CompilerGenerated]
	private long tdTLkD8gLSZ = -1L;

	[CompilerGenerated]
	private string h6ULkbj4Vfc;

	[CompilerGenerated]
	private string I6jLkvnrcby;

	private bool PhhLkBPpg9x;

	internal static object vmPfd4wO0R0aXG7Vi2s1;

	public long LevelId
	{
		[CompilerGenerated]
		get
		{
			return LZVLkZDCM6M;
		}
		[CompilerGenerated]
		set
		{
			LZVLkZDCM6M = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Lm2LkPMCKVx;
		}
		[CompilerGenerated]
		set
		{
			Lm2LkPMCKVx = value;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return PYiLkRa1oE8;
		}
		[CompilerGenerated]
		set
		{
			PYiLkRa1oE8 = value;
		}
	}

	public string ElevationDisplay
	{
		[CompilerGenerated]
		get
		{
			return DMOLkJ8QNqh;
		}
		[CompilerGenerated]
		set
		{
			DMOLkJ8QNqh = value;
		}
	}

	public long ExistingViewId
	{
		[CompilerGenerated]
		get
		{
			return tdTLkD8gLSZ;
		}
		[CompilerGenerated]
		set
		{
			tdTLkD8gLSZ = value;
		}
	}

	public string ExistingViewName
	{
		[CompilerGenerated]
		get
		{
			return h6ULkbj4Vfc;
		}
		[CompilerGenerated]
		set
		{
			h6ULkbj4Vfc = value;
		}
	}

	public string ViewStatusText
	{
		[CompilerGenerated]
		get
		{
			return I6jLkvnrcby;
		}
		[CompilerGenerated]
		set
		{
			I6jLkvnrcby = value;
		}
	}

	public Brush StatusColor
	{
		get
		{
			if (ExistingViewId <= 0L)
			{
				return new SolidColorBrush(Color.FromRgb(96, 165, 250));
			}
			return new SolidColorBrush(Color.FromRgb(74, 222, 128));
		}
	}

	public bool IsSelected
	{
		get
		{
			return PhhLkBPpg9x;
		}
		set
		{
			if (PhhLkBPpg9x != value)
			{
				PhhLkBPpg9x = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsSelected"));
				IkTLk3IAVfi?.Invoke();
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public WorkflowLevelItem(Action action_1 = null)
	{
		IkTLk3IAVfi = action_1;
	}

	internal static bool LXoB8YwO2M2GsG68VJXb()
	{
		return vmPfd4wO0R0aXG7Vi2s1 == null;
	}
}
