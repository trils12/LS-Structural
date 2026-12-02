using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class MaterialItemData : ObservableObject
{
	private string _name;

	private string _type = "Be tong";

	private double _elasticModulus;

	private double _unitWeight = 25.0;

	private double _poisson = 0.2;

	private static object Tm6eke6wfRqOVihT5Xs2;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
			OnPropertyChanged("Type");
		}
	}

	public double ElasticModulus
	{
		get
		{
			return _elasticModulus;
		}
		set
		{
			_elasticModulus = value;
			OnPropertyChanged("ElasticModulus");
		}
	}

	public double UnitWeight
	{
		get
		{
			return _unitWeight;
		}
		set
		{
			_unitWeight = value;
			OnPropertyChanged("UnitWeight");
		}
	}

	public double Poisson
	{
		get
		{
			return _poisson;
		}
		set
		{
			_poisson = value;
			OnPropertyChanged("Poisson");
		}
	}

	public double PoissonRatio
	{
		get
		{
			return Poisson;
		}
		set
		{
			Poisson = value;
		}
	}

	internal static bool AZHM3E6wIh2MZLDuCfFc()
	{
		return Tm6eke6wfRqOVihT5Xs2 == null;
	}
}
