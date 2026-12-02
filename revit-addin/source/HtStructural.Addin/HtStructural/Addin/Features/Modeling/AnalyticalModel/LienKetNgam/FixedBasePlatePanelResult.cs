using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBasePlatePanelResult : INotifyPropertyChanged
{
	private string tCCx2DrpdVM;

	private string E22x2bT8cTb = "O 1";

	private string vAkx2vtwlsM = "Cong-xon";

	private FixedBasePanelType EuEx2BBJAeP;

	private double XcUx2GpyDZ4;

	private double SmKx2hPhMAp;

	private double JUrx2wC3rnV;

	private double qPFx2QrlohF;

	private double sxPx26mEO4u;

	private double n79x2rLSFls;

	private double fJQx2XICRfH;

	private FixedBaseCheckState Drcx20HraWn;

	private bool R43x22YSr15;

	private double fRMx2f3vQtb;

	private double yNux2IU3mja;

	private double uXNx2yfKmAe;

	private double iL4x2SPpNLd;

	private string pffx2Wvcaoa;

	internal static object vwFpQn6mFRb32DX4Ulcn;

	public string PanelId
	{
		get
		{
			return tCCx2DrpdVM;
		}
		set
		{
			tCCx2DrpdVM = value;
			Rxdx2JWRD8m("PanelId");
		}
	}

	public string ShortCode
	{
		get
		{
			return E22x2bT8cTb;
		}
		set
		{
			E22x2bT8cTb = value;
			Rxdx2JWRD8m("ShortCode");
		}
	}

	public string TypeName
	{
		get
		{
			return vAkx2vtwlsM;
		}
		set
		{
			vAkx2vtwlsM = value;
			Rxdx2JWRD8m("TypeName");
		}
	}

	public FixedBasePanelType PanelType
	{
		get
		{
			return EuEx2BBJAeP;
		}
		set
		{
			EuEx2BBJAeP = value;
			Rxdx2JWRD8m("PanelType");
		}
	}

	public double DimA
	{
		get
		{
			return XcUx2GpyDZ4;
		}
		set
		{
			XcUx2GpyDZ4 = value;
			Rxdx2JWRD8m("DimA");
		}
	}

	public double DimD
	{
		get
		{
			return SmKx2hPhMAp;
		}
		set
		{
			SmKx2hPhMAp = value;
			Rxdx2JWRD8m("DimD");
		}
	}

	public double Ratio
	{
		get
		{
			return JUrx2wC3rnV;
		}
		set
		{
			JUrx2wC3rnV = value;
			Rxdx2JWRD8m("Ratio");
		}
	}

	public double Alpha
	{
		get
		{
			return qPFx2QrlohF;
		}
		set
		{
			qPFx2QrlohF = value;
			Rxdx2JWRD8m("Alpha");
		}
	}

	public double StressSigma
	{
		get
		{
			return sxPx26mEO4u;
		}
		set
		{
			sxPx26mEO4u = value;
			Rxdx2JWRD8m("StressSigma");
		}
	}

	public double MomentM
	{
		get
		{
			return n79x2rLSFls;
		}
		set
		{
			n79x2rLSFls = value;
			Rxdx2JWRD8m("MomentM");
		}
	}

	public double ThicknessReq
	{
		get
		{
			return fJQx2XICRfH;
		}
		set
		{
			fJQx2XICRfH = value;
			Rxdx2JWRD8m("ThicknessReq");
		}
	}

	public FixedBaseCheckState State
	{
		get
		{
			return Drcx20HraWn;
		}
		set
		{
			Drcx20HraWn = value;
			Rxdx2JWRD8m("State");
		}
	}

	public bool IsGoverning
	{
		get
		{
			return R43x22YSr15;
		}
		set
		{
			R43x22YSr15 = value;
			Rxdx2JWRD8m("IsGoverning");
		}
	}

	public double XMin
	{
		get
		{
			return fRMx2f3vQtb;
		}
		set
		{
			fRMx2f3vQtb = value;
			Rxdx2JWRD8m("XMin");
		}
	}

	public double XMax
	{
		get
		{
			return yNux2IU3mja;
		}
		set
		{
			yNux2IU3mja = value;
			Rxdx2JWRD8m("XMax");
		}
	}

	public double YMin
	{
		get
		{
			return uXNx2yfKmAe;
		}
		set
		{
			uXNx2yfKmAe = value;
			Rxdx2JWRD8m("YMin");
		}
	}

	public double YMax
	{
		get
		{
			return iL4x2SPpNLd;
		}
		set
		{
			iL4x2SPpNLd = value;
			Rxdx2JWRD8m("YMax");
		}
	}

	public string FormulaText
	{
		get
		{
			return pffx2Wvcaoa;
		}
		set
		{
			pffx2Wvcaoa = value;
			Rxdx2JWRD8m("FormulaText");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void Rxdx2JWRD8m([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool yMpiUC6mYYYvHDgxJUV9()
	{
		return vwFpQn6mFRb32DX4Ulcn == null;
	}
}
