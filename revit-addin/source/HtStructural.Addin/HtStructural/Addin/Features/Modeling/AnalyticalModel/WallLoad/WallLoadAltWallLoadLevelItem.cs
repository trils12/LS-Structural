using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.WallLoad;

public class WallLoadAltWallLoadLevelItem : ObservableObject
{
	private bool TTG9R4cGL4t;

	private double v9s9RoAt8BM;

	private double emk9RkrBEvO;

	[CompilerGenerated]
	private string Bsv9RAMWYg6;

	[CompilerGenerated]
	private double OaX9RFKjjDE;

	[CompilerGenerated]
	private double Fmn9RYJbOsF;

	[CompilerGenerated]
	private ElementId mQF9RdilFYj;

	internal static object eTGOEgQYpba3IUnNIJKS;

	public bool IsChecked
	{
		get
		{
			return TTG9R4cGL4t;
		}
		set
		{
			TTG9R4cGL4t = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Bsv9RAMWYg6;
		}
		[CompilerGenerated]
		set
		{
			Bsv9RAMWYg6 = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return OaX9RFKjjDE;
		}
		[CompilerGenerated]
		set
		{
			OaX9RFKjjDE = value;
		}
	}

	public double StoryHeight
	{
		[CompilerGenerated]
		get
		{
			return Fmn9RYJbOsF;
		}
		[CompilerGenerated]
		set
		{
			Fmn9RYJbOsF = value;
		}
	}

	public ElementId LevelId
	{
		[CompilerGenerated]
		get
		{
			return mQF9RdilFYj;
		}
		[CompilerGenerated]
		set
		{
			mQF9RdilFYj = value;
		}
	}

	public double WallHeight
	{
		get
		{
			return v9s9RoAt8BM;
		}
		set
		{
			v9s9RoAt8BM = value;
			OnPropertyChanged("WallHeight");
		}
	}

	public double CalculatedLoad
	{
		get
		{
			return emk9RkrBEvO;
		}
		set
		{
			emk9RkrBEvO = value;
			OnPropertyChanged("CalculatedLoad");
		}
	}

	internal static bool VVJtZ6QYt4PfSFQprdvu()
	{
		return eTGOEgQYpba3IUnNIJKS == null;
	}
}
