
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RebarLayerRow : ObservableObject
{
	private int jVKn7TlIBmq;

	private string T4wn73eDdkM = "D6";

	private double D3An7Zsw9HJ = 200.0;

	private double rPin7Pxr9su;

	private static object cCfP6khd8KWCPJ8KmMnY;

	public int Index
	{
		get
		{
			return jVKn7TlIBmq;
		}
		set
		{
			jVKn7TlIBmq = value;
			OnPropertyChanged("Index");
		}
	}

	public string Diameter
	{
		get
		{
			return T4wn73eDdkM;
		}
		set
		{
			T4wn73eDdkM = value;
			OnPropertyChanged("Diameter");
		}
	}

	public double Spacing
	{
		get
		{
			return D3An7Zsw9HJ;
		}
		set
		{
			D3An7Zsw9HJ = value;
			OnPropertyChanged("Spacing");
		}
	}

	public double VerticalPosition
	{
		get
		{
			return rPin7Pxr9su;
		}
		set
		{
			rPin7Pxr9su = value;
			OnPropertyChanged("VerticalPosition");
		}
	}

	internal static bool SiXspShd5KZ1UOYBAFPc()
	{
		return cCfP6khd8KWCPJ8KmMnY == null;
	}
}
