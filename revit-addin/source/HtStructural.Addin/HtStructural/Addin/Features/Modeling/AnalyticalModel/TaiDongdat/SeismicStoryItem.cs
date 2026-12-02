using System.ComponentModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class SeismicStoryItem : INotifyPropertyChanged
{
	private string acRxe67Y51v;

	private double kmqxercimXB;

	private double h7jxeXBKGu4;

	private double SXTxe0qxwZY;

	private double R4Uxe2cxfK6;

	private double y5nxefdX3Ve;

	private double YN6xeI1aZlU;

	private double TOGxeyTPLCn;

	private bool oOWxeSt2YZX = true;

	private static object Uddr1f6C6r6wjX0p6eRq;

	public string StoryName
	{
		get
		{
			return acRxe67Y51v;
		}
		set
		{
			acRxe67Y51v = value;
			FISxeQcUCob("StoryName");
		}
	}

	public double Elevation
	{
		get
		{
			return kmqxercimXB;
		}
		set
		{
			kmqxercimXB = value;
			FISxeQcUCob("Elevation");
		}
	}

	public double StoryHeight
	{
		get
		{
			return h7jxeXBKGu4;
		}
		set
		{
			h7jxeXBKGu4 = value;
			FISxeQcUCob("StoryHeight");
		}
	}

	public double Mass
	{
		get
		{
			return SXTxe0qxwZY;
		}
		set
		{
			SXTxe0qxwZY = value;
			FISxeQcUCob("Mass");
		}
	}

	public double Lx
	{
		get
		{
			return R4Uxe2cxfK6;
		}
		set
		{
			R4Uxe2cxfK6 = value;
			FISxeQcUCob("Lx");
		}
	}

	public double Ly
	{
		get
		{
			return y5nxefdX3Ve;
		}
		set
		{
			y5nxefdX3Ve = value;
			FISxeQcUCob("Ly");
		}
	}

	public double CenterX
	{
		get
		{
			return YN6xeI1aZlU;
		}
		set
		{
			YN6xeI1aZlU = value;
			FISxeQcUCob("CenterX");
		}
	}

	public double CenterY
	{
		get
		{
			return TOGxeyTPLCn;
		}
		set
		{
			TOGxeyTPLCn = value;
			FISxeQcUCob("CenterY");
		}
	}

	public bool IsIncluded
	{
		get
		{
			return oOWxeSt2YZX;
		}
		set
		{
			oOWxeSt2YZX = value;
			FISxeQcUCob("IsIncluded");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void FISxeQcUCob(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	internal static bool r7XJET6CrvnWjdf0aHr0()
	{
		return Uddr1f6C6r6wjX0p6eRq == null;
	}
}
