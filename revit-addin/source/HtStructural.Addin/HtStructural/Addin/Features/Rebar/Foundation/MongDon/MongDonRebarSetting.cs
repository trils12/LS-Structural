
namespace HtStructural.Addin.Features.Rebar.Foundation.MongDon;

public class MongDonRebarSetting : MongDonObservableObject
{
	private bool _isEnabled = true;

	private string _diameter = "D12";

	private double _spacing = 150.0;

	private bool _hasLeftHook = true;

	private bool _hasRightHook = true;

	private double _leftHookLength = 200.0;

	private double _rightHookLength = 200.0;

	private static object WPVopLwdIYxv6XDr0ds7;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
			CPmCanLAX3m("IsEnabled");
		}
	}

	public string Name { get; set; }

	public string Mark { get; set; }

	public string Diameter
	{
		get
		{
			return _diameter;
		}
		set
		{
			_diameter = value;
			CPmCanLAX3m("Diameter");
		}
	}

	public double Spacing
	{
		get
		{
			return _spacing;
		}
		set
		{
			_spacing = value;
			CPmCanLAX3m("Spacing");
		}
	}

	public bool HasLeftHook
	{
		get
		{
			return _hasLeftHook;
		}
		set
		{
			_hasLeftHook = value;
			CPmCanLAX3m("HasLeftHook");
		}
	}

	public bool HasRightHook
	{
		get
		{
			return _hasRightHook;
		}
		set
		{
			_hasRightHook = value;
			CPmCanLAX3m("HasRightHook");
		}
	}

	public double LeftHookLength
	{
		get
		{
			return _leftHookLength;
		}
		set
		{
			_leftHookLength = value;
			CPmCanLAX3m("LeftHookLength");
		}
	}

	public double RightHookLength
	{
		get
		{
			return _rightHookLength;
		}
		set
		{
			_rightHookLength = value;
			CPmCanLAX3m("RightHookLength");
		}
	}

	public MongDonRebarSetting(string name, string defaultDiameter, double defaultSpacing)
	{
		Name = name;
		Diameter = defaultDiameter;
		Spacing = defaultSpacing;
	}

	internal static bool cdEwT4wdy6jHbttZrFlZ()
	{
		return WPVopLwdIYxv6XDr0ds7 == null;
	}
}
