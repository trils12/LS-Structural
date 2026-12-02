using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ModelEtabs;

public class SectionItemData : ObservableObject
{
	private string _name;

	private string _category = "Dam";

	private double _b;

	private double _h;

	private string _material = "B25";

	private static object MEDhea6wXWNaJX5YXG8t;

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

	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
			OnPropertyChanged("Category");
		}
	}

	public double B
	{
		get
		{
			return _b;
		}
		set
		{
			_b = value;
			OnPropertyChanged("B");
		}
	}

	public double H
	{
		get
		{
			return _h;
		}
		set
		{
			_h = value;
			OnPropertyChanged("H");
		}
	}

	public string Material
	{
		get
		{
			return _material;
		}
		set
		{
			_material = value;
			OnPropertyChanged("Material");
		}
	}

	internal static bool RL1eWk6w0XvocO3HwiVX()
	{
		return MEDhea6wXWNaJX5YXG8t == null;
	}
}
