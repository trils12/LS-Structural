using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Models;

public class Material : ObservableObject
{
	private string AZunZxDOKUf = string.Empty;

	private double a37nZmeExCL;

	private double BEYnZjvTQev;

	private string JaRnZNCXi9d = string.Empty;

	private static object AJYcXghEArvpij79LvrM;

	public string Name
	{
		get
		{
			return AZunZxDOKUf;
		}
		set
		{
			AZunZxDOKUf = value;
			OnPropertyChanged("Name");
		}
	}

	public double UnitWeight
	{
		get
		{
			return a37nZmeExCL;
		}
		set
		{
			a37nZmeExCL = value;
			OnPropertyChanged("UnitWeight");
		}
	}

	public double LoadFactor
	{
		get
		{
			return BEYnZjvTQev;
		}
		set
		{
			BEYnZjvTQev = value;
			OnPropertyChanged("LoadFactor");
		}
	}

	public string Category
	{
		get
		{
			return JaRnZNCXi9d;
		}
		set
		{
			JaRnZNCXi9d = value;
			OnPropertyChanged("Category");
		}
	}

	internal static bool EUGQjXhEFjitdgk7WX1K()
	{
		return AJYcXghEArvpij79LvrM == null;
	}
}
