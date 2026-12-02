using System;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileSpiralZone : ObservableObject
{
	private string _id = Guid.NewGuid().ToString("N");

	private string _name = "Đai";

	private double _startMm;

	private double _endMm = 10000.0;

	private double _diameterMm = 10.0;

	private double _spacingMm = 150.0;

	private int _baseFinishingTurns = 1;

	private int _topFinishingTurns = 1;

	internal static object KsvbmGwdM6KIBRfvFgie;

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
		}
	}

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

	public int BaseFinishingTurns
	{
		get
		{
			return _baseFinishingTurns;
		}
		set
		{
			_baseFinishingTurns = Math.Max(0, value);
			OnPropertyChanged("BaseFinishingTurns");
		}
	}

	public int TopFinishingTurns
	{
		get
		{
			return _topFinishingTurns;
		}
		set
		{
			_topFinishingTurns = Math.Max(0, value);
			OnPropertyChanged("TopFinishingTurns");
		}
	}

	public string Display => $"Ø{DiameterMm:0}a{SpacingMm:0}";

	internal static bool by7Zp1wd9C42LNnddgPV()
	{
		return KsvbmGwdM6KIBRfvFgie == null;
	}
}
