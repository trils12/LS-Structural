using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public sealed class SquarePileStirrupZone : ObservableObject
{
	private string _id = Guid.NewGuid().ToString("N");

	private string _name = "Phân vùng đai";

	private double _startMm;

	private double _endMm;

	private double _diameterMm = 6.0;

	private double _spacingMm = 150.0;

	internal static object v2Tx5uQUSUMgSyW4FZKN;

	public string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value ?? "";
			OnPropertyChanged("Id");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value ?? "";
			OnPropertyChanged("Name");
		}
	}

	public double StartMm
	{
		get
		{
			return _startMm;
		}
		set
		{
			_startMm = Math.Max(0.0, value);
			OnPropertyChanged("StartMm");
			OnPropertyChanged("LengthMm");
		}
	}

	public double EndMm
	{
		get
		{
			return _endMm;
		}
		set
		{
			_endMm = Math.Max(0.0, value);
			OnPropertyChanged("EndMm");
			OnPropertyChanged("LengthMm");
		}
	}

	public double LengthMm => Math.Max(0.0, EndMm - StartMm);

	public double DiameterMm
	{
		get
		{
			return _diameterMm;
		}
		set
		{
			_diameterMm = Math.Max(6.0, value);
			OnPropertyChanged("DiameterMm");
			OnPropertyChanged("Display");
		}
	}

	public double SpacingMm
	{
		get
		{
			return _spacingMm;
		}
		set
		{
			_spacingMm = Math.Max(25.0, value);
			OnPropertyChanged("SpacingMm");
			OnPropertyChanged("Display");
		}
	}

	public string Display => $"Ø{DiameterMm:0}a{SpacingMm:0}";

	internal static bool dj2liOQUWOwoxvRBuuxZ()
	{
		return v2Tx5uQUSUMgSyW4FZKN == null;
	}
}
