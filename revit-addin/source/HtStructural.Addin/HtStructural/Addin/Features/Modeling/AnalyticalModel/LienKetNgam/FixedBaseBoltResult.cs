using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseBoltResult : INotifyPropertyChanged
{
	private int oowx21Fg3Du;

	private double WCZx273xmBU;

	private double iwIx2OfXJMY;

	private double ulex2qrbexZ;

	private double c8jx2gtAI5A;

	private double H39x2atmIU9;

	private FixedBaseCheckState TyJx2KfJL3b;

	private static object yAL3Br6mp6NpcXQhDXnG;

	public int BoltIndex
	{
		get
		{
			return oowx21Fg3Du;
		}
		set
		{
			oowx21Fg3Du = value;
			IDGx2uxMZS6("BoltIndex");
		}
	}

	public double CoordX
	{
		get
		{
			return WCZx273xmBU;
		}
		set
		{
			WCZx273xmBU = value;
			IDGx2uxMZS6("CoordX");
		}
	}

	public double CoordY
	{
		get
		{
			return iwIx2OfXJMY;
		}
		set
		{
			iwIx2OfXJMY = value;
			IDGx2uxMZS6("CoordY");
		}
	}

	public double TensionKn
	{
		get
		{
			return ulex2qrbexZ;
		}
		set
		{
			ulex2qrbexZ = value;
			IDGx2uxMZS6("TensionKn");
		}
	}

	public double ShearKn
	{
		get
		{
			return c8jx2gtAI5A;
		}
		set
		{
			c8jx2gtAI5A = value;
			IDGx2uxMZS6("ShearKn");
		}
	}

	public double Ratio
	{
		get
		{
			return H39x2atmIU9;
		}
		set
		{
			H39x2atmIU9 = value;
			IDGx2uxMZS6("Ratio");
		}
	}

	public FixedBaseCheckState State
	{
		get
		{
			return TyJx2KfJL3b;
		}
		set
		{
			TyJx2KfJL3b = value;
			IDGx2uxMZS6("State");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void IDGx2uxMZS6([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool M6YReO6mt7uQ5bUjwqTc()
	{
		return yAL3Br6mp6NpcXQhDXnG == null;
	}
}
