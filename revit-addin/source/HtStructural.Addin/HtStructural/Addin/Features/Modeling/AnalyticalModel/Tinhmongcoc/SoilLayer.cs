using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class SoilLayer : MongCocBindableBase
{
	private object _name;

	private string _type = "Sét pha";

	private double _thickness = 2.0;

	private double _averageDepth = 1.0;

	private double _il = 0.5;

	private double _spt = 15.0;

	private double _cu = 50.0;

	private bool _isCohesive;

	private static object HZgfdG6U9XQQrmoE6KJT;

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

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			LWC9A8iJWmY(ref _type, value, "Type");
		}
	}

	public double Thickness
	{
		get
		{
			return _thickness;
		}
		set
		{
			LWC9A8iJWmY(ref _thickness, value, "Thickness");
		}
	}

	public double AverageDepth
	{
		get
		{
			return _averageDepth;
		}
		set
		{
			LWC9A8iJWmY(ref _averageDepth, value, "AverageDepth");
		}
	}

	public double IL
	{
		get
		{
			return _il;
		}
		set
		{
			LWC9A8iJWmY(ref _il, value, "IL");
		}
	}

	public double SPT
	{
		get
		{
			return _spt;
		}
		set
		{
			LWC9A8iJWmY(ref _spt, value, "SPT");
		}
	}

	public double Cu
	{
		get
		{
			return _cu;
		}
		set
		{
			LWC9A8iJWmY(ref _cu, value, "Cu");
		}
	}

	public bool IsCohesive
	{
		get
		{
			return _isCohesive;
		}
		set
		{
			LWC9A8iJWmY(ref _isCohesive, value, "IsCohesive");
		}
	}

	internal static bool OJYoZb6Uxw9wqQWvaomP()
	{
		return HZgfdG6U9XQQrmoE6KJT == null;
	}
}
