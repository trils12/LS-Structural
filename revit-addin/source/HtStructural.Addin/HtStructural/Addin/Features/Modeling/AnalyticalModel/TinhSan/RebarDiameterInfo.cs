using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

public class RebarDiameterInfo : ObservableObject
{
	private bool _isSelected;

	private int _diameter;

	private int? _spacing;

	internal static object AxM76XQpWRHWWnIBa3w6;

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public int Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			_diameter = value;
			OnPropertyChanged("Diameter");
		}
	}

	public int? Spacing
	{
		get
		{
			return _spacing;
		}
		set
		{
			_spacing = value;
			OnPropertyChanged("Spacing");
		}
	}

	internal static bool DvmH0LQp80dG2SCh7YYg()
	{
		return AxM76XQpWRHWWnIBa3w6 == null;
	}
}
