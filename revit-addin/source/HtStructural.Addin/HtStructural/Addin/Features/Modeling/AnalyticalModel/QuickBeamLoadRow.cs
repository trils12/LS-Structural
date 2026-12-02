
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class QuickBeamLoadRow : ObservableObject
{
	private int onQjg4MtLAb = 1;

	private string uINjgoneUqC = "q đều";

	private double wVxjgkgkP9L = 15.0;

	private double sWujgAeVrbB;

	private static object dig20a6uD2aPiKEdxnBt;

	public int SpanId
	{
		get
		{
			return onQjg4MtLAb;
		}
		set
		{
			onQjg4MtLAb = value;
			OnPropertyChanged("SpanId");
		}
	}

	public string Type
	{
		get
		{
			return uINjgoneUqC;
		}
		set
		{
			uINjgoneUqC = value;
			OnPropertyChanged("Type");
		}
	}

	public double Value
	{
		get
		{
			return wVxjgkgkP9L;
		}
		set
		{
			wVxjgkgkP9L = value;
			OnPropertyChanged("Value");
		}
	}

	public double Position
	{
		get
		{
			return sWujgAeVrbB;
		}
		set
		{
			sWujgAeVrbB = value;
			OnPropertyChanged("Position");
		}
	}

	internal static bool gwV8P26ubTWGfueoVO31()
	{
		return dig20a6uD2aPiKEdxnBt == null;
	}
}
