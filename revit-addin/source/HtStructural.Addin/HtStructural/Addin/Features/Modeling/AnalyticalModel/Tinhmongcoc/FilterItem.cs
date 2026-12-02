using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class FilterItem : MongCocBindableBase
{
	private object _name;

	private bool _isChecked = true;

	internal static object AaQuh46UwCVruNlk4WUy;

	public string Name
	{
		get
		{
			return (string)_name;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _name), value, "Name");
		}
	}

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			LWC9A8iJWmY(ref _isChecked, value, "IsChecked");
		}
	}

	internal static bool Bsi6q66UQv6uI06HPALp()
	{
		return AaQuh46UwCVruNlk4WUy == null;
	}
}
