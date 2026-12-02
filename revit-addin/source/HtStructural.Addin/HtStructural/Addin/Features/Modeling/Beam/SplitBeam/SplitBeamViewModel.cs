using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.Beam.SplitBeam;

public class SplitBeamViewModel : INotifyPropertyChanged
{
	private bool S5PlQYpeHUx = true;

	private bool JtXlQd5rTaU;

	private bool JFIlQpUswAX;

	private bool T9dlQtnfZJO;

	private bool D8OlQz2dgWb;

	private string NUDl6Vn9LDt = "";

	[CompilerGenerated]
	private bool thCl6nco4cf;

	internal static object FRFWpSQ6ReQ8OZK9QWdb;

	public bool SplitAtColumnEdge
	{
		get
		{
			return S5PlQYpeHUx;
		}
		set
		{
			if (S5PlQYpeHUx != value)
			{
				S5PlQYpeHUx = value;
				SkFlQFP5bCn("SplitAtColumnEdge");
				if (value && JtXlQd5rTaU)
				{
					SplitAtColumnCenter = false;
				}
				SkFlQFP5bCn("IsColumnCenterEnabled");
			}
		}
	}

	public bool SplitAtColumnCenter
	{
		get
		{
			return JtXlQd5rTaU;
		}
		set
		{
			if (JtXlQd5rTaU != value)
			{
				JtXlQd5rTaU = value;
				SkFlQFP5bCn("SplitAtColumnCenter");
				if (value && S5PlQYpeHUx)
				{
					SplitAtColumnEdge = false;
				}
				SkFlQFP5bCn("IsColumnEdgeEnabled");
			}
		}
	}

	public bool SplitWithIntersectingBeam
	{
		get
		{
			return JFIlQpUswAX;
		}
		set
		{
			JFIlQpUswAX = value;
			SkFlQFP5bCn("SplitWithIntersectingBeam");
		}
	}

	public bool SplitAtWallEdge
	{
		get
		{
			return T9dlQtnfZJO;
		}
		set
		{
			T9dlQtnfZJO = value;
			SkFlQFP5bCn("SplitAtWallEdge");
		}
	}

	public bool SplitAtFoundationEdge
	{
		get
		{
			return D8OlQz2dgWb;
		}
		set
		{
			D8OlQz2dgWb = value;
			SkFlQFP5bCn("SplitAtFoundationEdge");
		}
	}

	public bool IsColumnEdgeEnabled => !JtXlQd5rTaU;

	public bool IsColumnCenterEnabled => !S5PlQYpeHUx;

	public string StatusMessage
	{
		get
		{
			return NUDl6Vn9LDt;
		}
		set
		{
			NUDl6Vn9LDt = value;
			SkFlQFP5bCn("StatusMessage");
		}
	}

	public bool IsConfirmed
	{
		[CompilerGenerated]
		get
		{
			return thCl6nco4cf;
		}
		[CompilerGenerated]
		set
		{
			thCl6nco4cf = value;
		}
	}

	public bool HasAnyOptionSelected
	{
		get
		{
			if (SplitAtColumnEdge || SplitAtColumnCenter || SplitWithIntersectingBeam || SplitAtWallEdge)
			{
				return true;
			}
			return SplitAtFoundationEdge;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SplitBeamOptions Uc8lQA8xLcp()
	{
		return new SplitBeamOptions
		{
			SplitAtColumnEdge = SplitAtColumnEdge,
			SplitAtColumnCenter = SplitAtColumnCenter,
			SplitWithIntersectingBeam = SplitWithIntersectingBeam,
			SplitAtWallEdge = SplitAtWallEdge,
			SplitAtFoundationEdge = SplitAtFoundationEdge
		};
	}

	protected void SkFlQFP5bCn([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool jQ7r23Q6JR4ZwWRAr0TJ()
	{
		return FRFWpSQ6ReQ8OZK9QWdb == null;
	}
}
