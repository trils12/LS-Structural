using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ThuyetMinhKetCau;

public class SoilLayerItem : INotifyPropertyChanged
{
	private string oyimXCDGgnG = "";

	private double gDGmXiGCfVA;

	private double oF1mXeLT5ap;

	private double rSkmXl4TclZ;

	private double oGWmXMV6osj;

	private double YhqmX9kUHtw;

	private int YrTmXx9fMpU;

	private static object Lm3hWP6v1ypxJyw4420i;

	public string TenLop
	{
		get
		{
			return oyimXCDGgnG;
		}
		set
		{
			oyimXCDGgnG = value ?? "";
			U4rmXLX03k0("TenLop");
		}
	}

	public double ChieuDay
	{
		get
		{
			return gDGmXiGCfVA;
		}
		set
		{
			gDGmXiGCfVA = value;
			U4rmXLX03k0("ChieuDay");
		}
	}

	public double Gamma
	{
		get
		{
			return oF1mXeLT5ap;
		}
		set
		{
			oF1mXeLT5ap = value;
			U4rmXLX03k0("Gamma");
		}
	}

	public double Phi
	{
		get
		{
			return rSkmXl4TclZ;
		}
		set
		{
			rSkmXl4TclZ = value;
			U4rmXLX03k0("Phi");
		}
	}

	public double Cohesion
	{
		get
		{
			return oGWmXMV6osj;
		}
		set
		{
			oGWmXMV6osj = value;
			U4rmXLX03k0("Cohesion");
		}
	}

	public double E
	{
		get
		{
			return YhqmX9kUHtw;
		}
		set
		{
			YhqmX9kUHtw = value;
			U4rmXLX03k0("E");
		}
	}

	public int SPT
	{
		get
		{
			return YrTmXx9fMpU;
		}
		set
		{
			YrTmXx9fMpU = value;
			U4rmXLX03k0("SPT");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void U4rmXLX03k0([CallerMemberName] string p = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
	}

	internal static bool U1pPIu6v7vWYSHlZNqmS()
	{
		return Lm3hWP6v1ypxJyw4420i == null;
	}
}
