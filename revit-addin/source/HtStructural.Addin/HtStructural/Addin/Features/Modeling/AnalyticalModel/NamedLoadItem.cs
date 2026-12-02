
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class NamedLoadItem : ObservableObject
{
	private string IBumqVwAZBh;

	private double s8xmqn8RUdZ;

	private static object NaWLOd6hrW4uIuGl7q2m;

	public string Name
	{
		get
		{
			return IBumqVwAZBh;
		}
		set
		{
			IBumqVwAZBh = value;
			OnPropertyChanged("Name");
		}
	}

	public double LoadValue
	{
		get
		{
			return s8xmqn8RUdZ;
		}
		set
		{
			s8xmqn8RUdZ = value;
			OnPropertyChanged("LoadValue");
		}
	}

	internal static bool AaoC2Q6hXLXrXmCB4JX1()
	{
		return NaWLOd6hrW4uIuGl7q2m == null;
	}
}
