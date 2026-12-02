using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class CrackCheckRow : INotifyPropertyChanged
{
	private string zlNjXqqaDoV = "";

	private string gsKjXgQ0bDT = "";

	private double D72jXaqxiY9;

	private double BtjjXK8JhLj;

	private double WmHjXEW5l99;

	private double v3MjX4Fomta;

	private double h27jXo1nu31;

	private bool JIqjXk4gaFl;

	private double wUSjXAIuTue;

	private double P8JjXFKcx6b;

	private double t28jXYNg5I3;

	private double xdJjXdEeftD;

	private double KqHjXpxOdvO;

	private double dm7jXtGTdhb;

	private double WmZjXze5uAw;

	private double hM3j0VVYwMN;

	private double DPoj0n7ELoq;

	internal static object yTV24g6WFF92rC4uKJjc;

	public string TopRebar
	{
		get
		{
			return zlNjXqqaDoV;
		}
		set
		{
			zlNjXqqaDoV = value;
			mbIjXO35kJb("TopRebar");
		}
	}

	public string BotRebar
	{
		get
		{
			return gsKjXgQ0bDT;
		}
		set
		{
			gsKjXgQ0bDT = value;
			mbIjXO35kJb("BotRebar");
		}
	}

	public double M1
	{
		get
		{
			return D72jXaqxiY9;
		}
		set
		{
			D72jXaqxiY9 = value;
			mbIjXO35kJb("M1");
		}
	}

	public double M2
	{
		get
		{
			return BtjjXK8JhLj;
		}
		set
		{
			BtjjXK8JhLj = value;
			mbIjXO35kJb("M2");
		}
	}

	public double M_crc
	{
		get
		{
			return WmHjXEW5l99;
		}
		set
		{
			WmHjXEW5l99 = value;
			mbIjXO35kJb("M_crc");
		}
	}

	public double I_red
	{
		get
		{
			return v3MjX4Fomta;
		}
		set
		{
			v3MjX4Fomta = value;
			mbIjXO35kJb("I_red");
			mbIjXO35kJb("IredVal");
		}
	}

	public double Curvature
	{
		get
		{
			return h27jXo1nu31;
		}
		set
		{
			h27jXo1nu31 = value;
			mbIjXO35kJb("Curvature");
			mbIjXO35kJb("CurvatureVal");
		}
	}

	public bool IsCracked
	{
		get
		{
			return JIqjXk4gaFl;
		}
		set
		{
			JIqjXk4gaFl = value;
			mbIjXO35kJb("IsCracked");
			mbIjXO35kJb("StatusVal");
		}
	}

	public string StatusVal
	{
		get
		{
			if (IsCracked)
			{
				return "Bi nut";
			}
			return "Khong nut";
		}
	}

	public double Curvature_1
	{
		get
		{
			return wUSjXAIuTue;
		}
		set
		{
			wUSjXAIuTue = value;
			mbIjXO35kJb("Curvature_1");
			mbIjXO35kJb("Curvature1Val");
		}
	}

	public double Curvature_2
	{
		get
		{
			return P8JjXFKcx6b;
		}
		set
		{
			P8JjXFKcx6b = value;
			mbIjXO35kJb("Curvature_2");
			mbIjXO35kJb("Curvature2Val");
		}
	}

	public double Curvature_3
	{
		get
		{
			return t28jXYNg5I3;
		}
		set
		{
			t28jXYNg5I3 = value;
			mbIjXO35kJb("Curvature_3");
			mbIjXO35kJb("Curvature3Val");
		}
	}

	public double AsTensionVal
	{
		get
		{
			return xdJjXdEeftD;
		}
		set
		{
			xdJjXdEeftD = value;
			mbIjXO35kJb("AsTensionVal");
			mbIjXO35kJb("AsVal");
		}
	}

	public double AsCompressVal
	{
		get
		{
			return KqHjXpxOdvO;
		}
		set
		{
			KqHjXpxOdvO = value;
			mbIjXO35kJb("AsCompressVal");
			mbIjXO35kJb("AsPrimeVal");
		}
	}

	public double h0
	{
		get
		{
			return dm7jXtGTdhb;
		}
		set
		{
			dm7jXtGTdhb = value;
			mbIjXO35kJb("h0");
		}
	}

	public string AsVal => $"{AsTensionVal / 100.0:F2}";

	public string AsPrimeVal => $"{AsCompressVal / 100.0:F2}";

	public string Curvature1Val => Curvature_1.ToString("E3");

	public string Curvature2Val => Curvature_2.ToString("E3");

	public string Curvature3Val => Curvature_3.ToString("E3");

	public string CurvatureVal => Curvature.ToString("E3");

	public string IredVal => I_red.ToString("E2");

	public double Ic
	{
		get
		{
			return WmZjXze5uAw;
		}
		set
		{
			WmZjXze5uAw = value;
			mbIjXO35kJb("Ic");
			mbIjXO35kJb("IcVal");
		}
	}

	public double D_short
	{
		get
		{
			return hM3j0VVYwMN;
		}
		set
		{
			hM3j0VVYwMN = value;
			mbIjXO35kJb("D_short");
			mbIjXO35kJb("DShortVal");
		}
	}

	public double D_long
	{
		get
		{
			return DPoj0n7ELoq;
		}
		set
		{
			DPoj0n7ELoq = value;
			mbIjXO35kJb("D_long");
			mbIjXO35kJb("DLongVal");
		}
	}

	public string IcVal
	{
		get
		{
			if (!(Ic <= 0.0))
			{
				return Ic.ToString("E2");
			}
			return "-";
		}
	}

	public string DShortVal
	{
		get
		{
			if (!(D_short <= 0.0))
			{
				return (D_short / 1000000000.0).ToString("F1");
			}
			return "-";
		}
	}

	public string DLongVal
	{
		get
		{
			if (!(D_long <= 0.0))
			{
				return (D_long / 1000000000.0).ToString("F1");
			}
			return "-";
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void mbIjXO35kJb([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool Xksjon6WYPkkG27g3FfC()
	{
		return yTV24g6WFF92rC4uKJjc == null;
	}
}
