using System.Collections.ObjectModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public class StairDetailingModel : ObservableObject
{
	private ObservableCollection<StairInfo> jUNn129agaS = new ObservableCollection<StairInfo>();

	private StairInfo J1an1fK8bU3;

	private double mE4n1IwMxG6 = 20.0;

	private double CoYn1yIOGys = 20.0;

	private double tPJn1S8XYZj = 15.0;

	private double DZxn1W5P6mY = 300.0;

	private string KPEn18aisvs = "HT_StairRebar";

	private double eVYn15rplIC = 150.0;

	internal static object kXixnWhdBYdwCoF3DqpT;

	public ObservableCollection<StairInfo> SelectedStairs
	{
		get
		{
			return jUNn129agaS;
		}
		set
		{
			jUNn129agaS = value;
			OnPropertyChanged("SelectedStairs");
		}
	}

	public StairInfo CurrentStair
	{
		get
		{
			return J1an1fK8bU3;
		}
		set
		{
			J1an1fK8bU3 = value;
			OnPropertyChanged("CurrentStair");
		}
	}

	public double TopCover
	{
		get
		{
			return mE4n1IwMxG6;
		}
		set
		{
			mE4n1IwMxG6 = value;
			OnPropertyChanged("TopCover");
		}
	}

	public double BottomCover
	{
		get
		{
			return CoYn1yIOGys;
		}
		set
		{
			CoYn1yIOGys = value;
			OnPropertyChanged("BottomCover");
		}
	}

	public double SideCover
	{
		get
		{
			return tPJn1S8XYZj;
		}
		set
		{
			tPJn1S8XYZj = value;
			OnPropertyChanged("SideCover");
		}
	}

	public string Comments
	{
		get
		{
			return KPEn18aisvs;
		}
		set
		{
			KPEn18aisvs = value;
			OnPropertyChanged("Comments");
		}
	}

	public double NeoLength
	{
		get
		{
			return DZxn1W5P6mY;
		}
		set
		{
			DZxn1W5P6mY = value;
			OnPropertyChanged("NeoLength");
		}
	}

	public double MinVerticalHeight
	{
		get
		{
			return eVYn15rplIC;
		}
		set
		{
			eVYn15rplIC = value;
			OnPropertyChanged("MinVerticalHeight");
		}
	}

	internal static bool VnylbmhdG0ux36dsTF5m()
	{
		return kXixnWhdBYdwCoF3DqpT == null;
	}
}
