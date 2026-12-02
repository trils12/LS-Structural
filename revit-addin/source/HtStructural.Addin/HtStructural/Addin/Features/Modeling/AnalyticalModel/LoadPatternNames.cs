
namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LoadPatternNames : ObservableObject
{
	private string XU3mOkjSyrf = "DEAD";

	private string r9LmOA8Kf7w = "SDL";

	private string CLsmOF4kqp9 = "LIVE";

	private string amVmOYMQNl6 = "WALL";

	private string bvBmOdWsAmL = "WINX";

	private string txXmOp5Uq9N = "WINY";

	internal static object rjr6Lw6hwgj0dFqETAZV;

	public string DeadName
	{
		get
		{
			return XU3mOkjSyrf;
		}
		set
		{
			XU3mOkjSyrf = value;
			OnPropertyChanged("DeadName");
		}
	}

	public string SdlName
	{
		get
		{
			return r9LmOA8Kf7w;
		}
		set
		{
			r9LmOA8Kf7w = value;
			OnPropertyChanged("SdlName");
		}
	}

	public string LiveName
	{
		get
		{
			return CLsmOF4kqp9;
		}
		set
		{
			CLsmOF4kqp9 = value;
			OnPropertyChanged("LiveName");
		}
	}

	public string WallName
	{
		get
		{
			return amVmOYMQNl6;
		}
		set
		{
			amVmOYMQNl6 = value;
			OnPropertyChanged("WallName");
		}
	}

	public string WindXName
	{
		get
		{
			return bvBmOdWsAmL;
		}
		set
		{
			bvBmOdWsAmL = value;
			OnPropertyChanged("WindXName");
		}
	}

	public string WindYName
	{
		get
		{
			return txXmOp5Uq9N;
		}
		set
		{
			txXmOp5Uq9N = value;
			OnPropertyChanged("WindYName");
		}
	}

	internal static bool v73Re46hQ4yjjErURTED()
	{
		return rjr6Lw6hwgj0dFqETAZV == null;
	}
}
