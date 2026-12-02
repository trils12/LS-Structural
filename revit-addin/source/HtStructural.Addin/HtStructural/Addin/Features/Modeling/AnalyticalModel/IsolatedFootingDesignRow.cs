using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDon.Core.Models;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class IsolatedFootingDesignRow : INotifyPropertyChanged
{
	private bool aLbNbGDKO8v = true;

	[CompilerGenerated]
	private int gtQNbhVXtbK;

	[CompilerGenerated]
	private string naBNbwBnPmb = "";

	[CompilerGenerated]
	private double j2ONbQxGB8R;

	[CompilerGenerated]
	private double Y6RNb6xKTH6;

	[CompilerGenerated]
	private double QonNbr1HXkk;

	[CompilerGenerated]
	private double j1FNbXsKh5A = 0.22;

	[CompilerGenerated]
	private double PUqNb0WUc5R = 0.35;

	[CompilerGenerated]
	private double VpTNb2JxhrS;

	private double pWyNbfvIfFa = 1.8;

	private double kOBNbInfcJh = 1.8;

	private double TV3Nbyn9D1w = 0.6;

	private double AE5NbSTqjJF = 1.5;

	private double yeINbWhehLL = 50.0;

	private string GpYNb8eA9w2 = "B20";

	private string BS5Nb59qgsY = "CB300-V";

	private double gYINbu4FFwf = 180.0;

	[CompilerGenerated]
	private bool ejVNb1iFOAd = true;

	private double a5jNb7heJ8E = 18.5;

	private double kFxNbOJc71x = 18.0;

	private double rtONbq22yDs = 15.0;

	[CompilerGenerated]
	private string KQMNbgAAbR5 = "-";

	[CompilerGenerated]
	private string UfuNbax9OFs = "-";

	[CompilerGenerated]
	private string zpiNbKyF1NU = "-";

	[CompilerGenerated]
	private double qjrNbEroMqW = 15000.0;

	[CompilerGenerated]
	private double ph7Nb4kpHji = 8.0;

	[CompilerGenerated]
	private readonly ObservableCollection<CheckResult> D50NboxPTOB = new ObservableCollection<CheckResult>();

	[CompilerGenerated]
	private double W23Nbk2kYp8;

	[CompilerGenerated]
	private double PgRNbA6RNHI;

	[CompilerGenerated]
	private double uSiNbFEngJ8;

	[CompilerGenerated]
	private double CJWNbYamT40;

	[CompilerGenerated]
	private double u3uNbd5OxBX;

	[CompilerGenerated]
	private double KjMNbpXFT4J;

	private double CCMNbtP4kpC;

	private double u3uNbzcTM10;

	private double OI9NvV7wsD3;

	private double WHONvnSFGxd;

	private double ySRNvspvu0x;

	private double n4QNvHg5Ypb;

	private double CSoNvUWd1Q6;

	private double zNNNvL33Mol;

	private double PJQNvC7e5dT;

	private double KcuNvi9AUKB;

	private double D2lNveL0mmK;

	private double Vm2NvlK9MCf;

	private string XJSNvMAEvK0 = "-";

	private string Fj0Nv9Pq23f = "-";

	private bool m6fNvxMY6GC;

	private string frrNvmxF6h5 = "CHUA TINH";

	[CompilerGenerated]
	private FootingResult? bNLNvjhPnfk;

	[CompilerGenerated]
	private FootingConfig? mNnNvNHaMfV;

	private static object G4Ost764o7NXUq9uj6Yh;

	public bool IsSelected
	{
		get
		{
			return aLbNbGDKO8v;
		}
		set
		{
			aLbNbGDKO8v = value;
			Q4BNbBKYM87("IsSelected");
		}
	}

	public int ColumnId
	{
		[CompilerGenerated]
		get
		{
			return gtQNbhVXtbK;
		}
		[CompilerGenerated]
		set
		{
			gtQNbhVXtbK = value;
		}
	}

	public string ColumnName
	{
		[CompilerGenerated]
		get
		{
			return naBNbwBnPmb;
		}
		[CompilerGenerated]
		set
		{
			naBNbwBnPmb = value;
		}
	}

	public string Name
	{
		get
		{
			return "MD-" + ColumnName;
		}
		set
		{
		}
	}

	public double X
	{
		[CompilerGenerated]
		get
		{
			return j2ONbQxGB8R;
		}
		[CompilerGenerated]
		set
		{
			j2ONbQxGB8R = value;
		}
	}

	public double Y
	{
		[CompilerGenerated]
		get
		{
			return Y6RNb6xKTH6;
		}
		[CompilerGenerated]
		set
		{
			Y6RNb6xKTH6 = value;
		}
	}

	public double Z
	{
		[CompilerGenerated]
		get
		{
			return QonNbr1HXkk;
		}
		[CompilerGenerated]
		set
		{
			QonNbr1HXkk = value;
		}
	}

	public double ColWidth
	{
		[CompilerGenerated]
		get
		{
			return j1FNbXsKh5A;
		}
		[CompilerGenerated]
		set
		{
			j1FNbXsKh5A = value;
		}
	}

	public double ColHeight
	{
		[CompilerGenerated]
		get
		{
			return PUqNb0WUc5R;
		}
		[CompilerGenerated]
		set
		{
			PUqNb0WUc5R = value;
		}
	}

	public double ColRotationDeg
	{
		[CompilerGenerated]
		get
		{
			return VpTNb2JxhrS;
		}
		[CompilerGenerated]
		set
		{
			VpTNb2JxhrS = value;
		}
	}

	public double Lx
	{
		get
		{
			return pWyNbfvIfFa;
		}
		set
		{
			if (Math.Abs(pWyNbfvIfFa - value) > 0.0001)
			{
				pWyNbfvIfFa = value;
				Q4BNbBKYM87("Lx");
				Q4BNbBKYM87("DimensionDisplay");
			}
		}
	}

	public double Ly
	{
		get
		{
			return kOBNbInfcJh;
		}
		set
		{
			if (Math.Abs(kOBNbInfcJh - value) > 0.0001)
			{
				kOBNbInfcJh = value;
				Q4BNbBKYM87("Ly");
				Q4BNbBKYM87("DimensionDisplay");
			}
		}
	}

	public double ThicknessH
	{
		get
		{
			return TV3Nbyn9D1w;
		}
		set
		{
			if (Math.Abs(TV3Nbyn9D1w - value) > 0.0001)
			{
				TV3Nbyn9D1w = value;
				Q4BNbBKYM87("ThicknessH");
				Q4BNbBKYM87("DimensionDisplay");
			}
		}
	}

	public double DepthDf
	{
		get
		{
			return AE5NbSTqjJF;
		}
		set
		{
			if (Math.Abs(AE5NbSTqjJF - value) > 0.0001)
			{
				AE5NbSTqjJF = value;
				Q4BNbBKYM87("DepthDf");
			}
		}
	}

	public double CoverMm
	{
		get
		{
			return yeINbWhehLL;
		}
		set
		{
			if (Math.Abs(yeINbWhehLL - value) > 0.0001)
			{
				yeINbWhehLL = value;
				Q4BNbBKYM87("CoverMm");
			}
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return GpYNb8eA9w2;
		}
		set
		{
			if (GpYNb8eA9w2 != value)
			{
				GpYNb8eA9w2 = value;
				Q4BNbBKYM87("ConcreteGrade");
			}
		}
	}

	public string SteelGrade
	{
		get
		{
			return BS5Nb59qgsY;
		}
		set
		{
			if (BS5Nb59qgsY != value)
			{
				BS5Nb59qgsY = value;
				Q4BNbBKYM87("SteelGrade");
			}
		}
	}

	public double SoilCapacityRtc
	{
		get
		{
			return gYINbu4FFwf;
		}
		set
		{
			if (Math.Abs(gYINbu4FFwf - value) > 0.0001)
			{
				gYINbu4FFwf = value;
				Q4BNbBKYM87("SoilCapacityRtc");
			}
		}
	}

	public bool UseAssumedRtc
	{
		[CompilerGenerated]
		get
		{
			return ejVNb1iFOAd;
		}
		[CompilerGenerated]
		set
		{
			ejVNb1iFOAd = value;
		}
	}

	public double SoilGamma
	{
		get
		{
			return a5jNb7heJ8E;
		}
		set
		{
			if (Math.Abs(a5jNb7heJ8E - value) > 0.0001)
			{
				a5jNb7heJ8E = value;
				Q4BNbBKYM87("SoilGamma");
			}
		}
	}

	public double SoilPhi
	{
		get
		{
			return kFxNbOJc71x;
		}
		set
		{
			if (Math.Abs(kFxNbOJc71x - value) > 0.0001)
			{
				kFxNbOJc71x = value;
				Q4BNbBKYM87("SoilPhi");
			}
		}
	}

	public double SoilC
	{
		get
		{
			return rtONbq22yDs;
		}
		set
		{
			if (Math.Abs(rtONbq22yDs - value) > 0.0001)
			{
				rtONbq22yDs = value;
				Q4BNbBKYM87("SoilC");
			}
		}
	}

	public string DimensionDisplay
	{
		get
		{
			return $"{Lx:F2}x{Ly:F2}x{ThicknessH:F2}m";
		}
		set
		{
		}
	}

	public string GoverningCombo
	{
		[CompilerGenerated]
		get
		{
			return KQMNbgAAbR5;
		}
		[CompilerGenerated]
		set
		{
			KQMNbgAAbR5 = value;
		}
	}

	public string GoverningCombo_ULS
	{
		[CompilerGenerated]
		get
		{
			return UfuNbax9OFs;
		}
		[CompilerGenerated]
		set
		{
			UfuNbax9OFs = value;
		}
	}

	public string GoverningCombo_SLS
	{
		[CompilerGenerated]
		get
		{
			return zpiNbKyF1NU;
		}
		[CompilerGenerated]
		set
		{
			zpiNbKyF1NU = value;
		}
	}

	public double SoilModulusE
	{
		[CompilerGenerated]
		get
		{
			return qjrNbEroMqW;
		}
		[CompilerGenerated]
		set
		{
			qjrNbEroMqW = value;
		}
	}

	public double SLimitCm
	{
		[CompilerGenerated]
		get
		{
			return ph7Nb4kpHji;
		}
		[CompilerGenerated]
		set
		{
			ph7Nb4kpHji = value;
		}
	}

	public ObservableCollection<CheckResult> Checklist
	{
		[CompilerGenerated]
		get
		{
			return D50NboxPTOB;
		}
	}

	public double N_ULS
	{
		[CompilerGenerated]
		get
		{
			return W23Nbk2kYp8;
		}
		[CompilerGenerated]
		set
		{
			W23Nbk2kYp8 = value;
		}
	}

	public double Mx_ULS
	{
		[CompilerGenerated]
		get
		{
			return PgRNbA6RNHI;
		}
		[CompilerGenerated]
		set
		{
			PgRNbA6RNHI = value;
		}
	}

	public double My_ULS
	{
		[CompilerGenerated]
		get
		{
			return uSiNbFEngJ8;
		}
		[CompilerGenerated]
		set
		{
			uSiNbFEngJ8 = value;
		}
	}

	public double N_SLS
	{
		[CompilerGenerated]
		get
		{
			return CJWNbYamT40;
		}
		[CompilerGenerated]
		set
		{
			CJWNbYamT40 = value;
		}
	}

	public double Mx_SLS
	{
		[CompilerGenerated]
		get
		{
			return u3uNbd5OxBX;
		}
		[CompilerGenerated]
		set
		{
			u3uNbd5OxBX = value;
		}
	}

	public double My_SLS
	{
		[CompilerGenerated]
		get
		{
			return KjMNbpXFT4J;
		}
		[CompilerGenerated]
		set
		{
			KjMNbpXFT4J = value;
		}
	}

	public double Ptb
	{
		get
		{
			return CCMNbtP4kpC;
		}
		set
		{
			CCMNbtP4kpC = value;
			Q4BNbBKYM87("Ptb");
		}
	}

	public double Pmax
	{
		get
		{
			return u3uNbzcTM10;
		}
		set
		{
			u3uNbzcTM10 = value;
			Q4BNbBKYM87("Pmax");
		}
	}

	public double Pmin
	{
		get
		{
			return OI9NvV7wsD3;
		}
		set
		{
			OI9NvV7wsD3 = value;
			Q4BNbBKYM87("Pmin");
		}
	}

	public double R12
	{
		get
		{
			return WHONvnSFGxd;
		}
		set
		{
			WHONvnSFGxd = value;
			Q4BNbBKYM87("R12");
		}
	}

	public double PunchRatioTH1
	{
		get
		{
			return ySRNvspvu0x;
		}
		set
		{
			ySRNvspvu0x = value;
			Q4BNbBKYM87("PunchRatioTH1");
		}
	}

	public double PunchRatioTH2
	{
		get
		{
			return n4QNvHg5Ypb;
		}
		set
		{
			n4QNvHg5Ypb = value;
			Q4BNbBKYM87("PunchRatioTH2");
		}
	}

	public double SlideSafety
	{
		get
		{
			return CSoNvUWd1Q6;
		}
		set
		{
			CSoNvUWd1Q6 = value;
			Q4BNbBKYM87("SlideSafety");
		}
	}

	public double OverturnSafetyX
	{
		get
		{
			return zNNNvL33Mol;
		}
		set
		{
			zNNNvL33Mol = value;
			Q4BNbBKYM87("OverturnSafetyX");
		}
	}

	public double OverturnSafetyY
	{
		get
		{
			return PJQNvC7e5dT;
		}
		set
		{
			PJQNvC7e5dT = value;
			Q4BNbBKYM87("OverturnSafetyY");
		}
	}

	public double SettlementMm
	{
		get
		{
			return KcuNvi9AUKB;
		}
		set
		{
			KcuNvi9AUKB = value;
			Q4BNbBKYM87("SettlementMm");
		}
	}

	public double AsReqX
	{
		get
		{
			return D2lNveL0mmK;
		}
		set
		{
			D2lNveL0mmK = value;
			Q4BNbBKYM87("AsReqX");
		}
	}

	public double AsReqY
	{
		get
		{
			return Vm2NvlK9MCf;
		}
		set
		{
			Vm2NvlK9MCf = value;
			Q4BNbBKYM87("AsReqY");
		}
	}

	public string RebarChosenX
	{
		get
		{
			return XJSNvMAEvK0;
		}
		set
		{
			XJSNvMAEvK0 = value;
			Q4BNbBKYM87("RebarChosenX");
		}
	}

	public string RebarChosenY
	{
		get
		{
			return Fj0Nv9Pq23f;
		}
		set
		{
			Fj0Nv9Pq23f = value;
			Q4BNbBKYM87("RebarChosenY");
		}
	}

	public bool IsPass
	{
		get
		{
			return m6fNvxMY6GC;
		}
		set
		{
			m6fNvxMY6GC = value;
			Q4BNbBKYM87("IsPass");
			Q4BNbBKYM87("StatusDisplay");
		}
	}

	public string Status
	{
		get
		{
			return frrNvmxF6h5;
		}
		set
		{
			frrNvmxF6h5 = value;
			Q4BNbBKYM87("Status");
			Q4BNbBKYM87("StatusDisplay");
		}
	}

	public string StatusDisplay
	{
		get
		{
			return Status;
		}
		set
		{
		}
	}

	public FootingResult? LastResult
	{
		[CompilerGenerated]
		get
		{
			return bNLNvjhPnfk;
		}
		[CompilerGenerated]
		set
		{
			bNLNvjhPnfk = value;
		}
	}

	public FootingConfig? LastConfig
	{
		[CompilerGenerated]
		get
		{
			return mNnNvNHaMfV;
		}
		[CompilerGenerated]
		set
		{
			mNnNvNHaMfV = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void Q4BNbBKYM87([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool UE2m7c64kr7haURZqaEO()
	{
		return G4Ost764o7NXUq9uj6Yh == null;
	}
}
