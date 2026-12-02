using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Wall.ChiaVach;

public class ChiaVachViewModel : INotifyPropertyChanged
{
	private bool xOplhu4WOZX = true;

	private bool fG3lh1FxT6F = true;

	private bool sHMlh757Yve = true;

	private bool hYllhOdXRrG;

	private bool IuHlhqxR0hN = true;

	private bool Emulhg4WAT2 = true;

	private string pfklhaLf8Il = "";

	[CompilerGenerated]
	private bool M2XlhKmxvZV;

	internal static object XSwekPQQBWfA1jY1s0R0;

	public bool SplitAtGrid
	{
		get
		{
			return xOplhu4WOZX;
		}
		set
		{
			xOplhu4WOZX = value;
			iPNlh5NODUy("SplitAtGrid");
		}
	}

	public bool SplitAtLevel
	{
		get
		{
			return fG3lh1FxT6F;
		}
		set
		{
			fG3lh1FxT6F = value;
			iPNlh5NODUy("SplitAtLevel");
		}
	}

	public bool SplitAtColumnEdge
	{
		get
		{
			return sHMlh757Yve;
		}
		set
		{
			if (sHMlh757Yve != value)
			{
				sHMlh757Yve = value;
				iPNlh5NODUy("SplitAtColumnEdge");
				if (value && hYllhOdXRrG)
				{
					SplitAtColumnCenter = false;
				}
				iPNlh5NODUy("IsColumnCenterEnabled");
			}
		}
	}

	public bool SplitAtColumnCenter
	{
		get
		{
			return hYllhOdXRrG;
		}
		set
		{
			if (hYllhOdXRrG != value)
			{
				hYllhOdXRrG = value;
				iPNlh5NODUy("SplitAtColumnCenter");
				if (value && sHMlh757Yve)
				{
					SplitAtColumnEdge = false;
				}
				iPNlh5NODUy("IsColumnEdgeEnabled");
			}
		}
	}

	public bool SplitAtBeamBottom
	{
		get
		{
			return IuHlhqxR0hN;
		}
		set
		{
			IuHlhqxR0hN = value;
			iPNlh5NODUy("SplitAtBeamBottom");
		}
	}

	public bool SplitAtBeamTop
	{
		get
		{
			return Emulhg4WAT2;
		}
		set
		{
			Emulhg4WAT2 = value;
			iPNlh5NODUy("SplitAtBeamTop");
		}
	}

	public bool IsColumnEdgeEnabled => !hYllhOdXRrG;

	public bool IsColumnCenterEnabled => !sHMlh757Yve;

	public string StatusMessage
	{
		get
		{
			return pfklhaLf8Il;
		}
		set
		{
			pfklhaLf8Il = value;
			iPNlh5NODUy("StatusMessage");
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return M2XlhKmxvZV;
		}
		[CompilerGenerated]
		set
		{
			M2XlhKmxvZV = value;
		}
	}

	public bool HasAnyOptionSelected
	{
		get
		{
			if (SplitAtGrid || SplitAtColumnEdge || SplitAtColumnCenter || SplitAtBeamBottom)
			{
				return true;
			}
			return SplitAtBeamTop;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ChiaVachOptions wCKlh8YuSJw()
	{
		return new ChiaVachOptions
		{
			SplitAtGrid = SplitAtGrid,
			SplitAtLevel = false,
			SplitAtColumnEdge = SplitAtColumnEdge,
			SplitAtColumnCenter = SplitAtColumnCenter,
			SplitAtBeamBottom = SplitAtBeamBottom,
			SplitAtBeamTop = SplitAtBeamTop
		};
	}

	protected void iPNlh5NODUy([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool B7AYMCQQGKOZsBDPk9TW()
	{
		return XSwekPQQBWfA1jY1s0R0 == null;
	}
}
