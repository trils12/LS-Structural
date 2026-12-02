using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.Management;

public class RampSlabSegment : ObservableObject
{
	private int ymLnujpKCvr = 1;

	private string aVqnuNfDNhe = "Doan doc";

	private double iR4nucMg4EP = 5000.0;

	private double gmEnuTV3NMg = 7.1;

	private double IDGnu3NW70M = 200.0;

	private bool C47nuZyTuKD;

	internal static object tfA9ZyhdjIWbkJwQwBmT;

	public int Index
	{
		get
		{
			return ymLnujpKCvr;
		}
		set
		{
			ymLnujpKCvr = value;
			OnPropertyChanged("Index");
		}
	}

	public string Name
	{
		get
		{
			return aVqnuNfDNhe;
		}
		set
		{
			aVqnuNfDNhe = value;
			OnPropertyChanged("Name");
		}
	}

	public double Length
	{
		get
		{
			return iR4nucMg4EP;
		}
		set
		{
			iR4nucMg4EP = value;
			OnPropertyChanged("Length");
		}
	}

	public double SlopeDegree
	{
		get
		{
			return gmEnuTV3NMg;
		}
		set
		{
			gmEnuTV3NMg = value;
			OnPropertyChanged("SlopeDegree");
		}
	}

	public double Thickness
	{
		get
		{
			return IDGnu3NW70M;
		}
		set
		{
			IDGnu3NW70M = value;
			OnPropertyChanged("Thickness");
		}
	}

	public bool IsLanding
	{
		get
		{
			return C47nuZyTuKD;
		}
		set
		{
			C47nuZyTuKD = value;
			OnPropertyChanged("IsLanding");
		}
	}

	internal static bool NDfHvuhdNNJpECFVvepU()
	{
		return tfA9ZyhdjIWbkJwQwBmT == null;
	}
}
