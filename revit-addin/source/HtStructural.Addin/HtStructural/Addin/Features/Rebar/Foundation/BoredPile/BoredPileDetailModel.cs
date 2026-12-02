using System;
using System.Collections.ObjectModel;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public sealed class BoredPileDetailModel : ObservableObject
{
	private string _hostMark = "CN-01";

	private long _hostElementId;

	private double _diameterMm = 1000.0;

	private double _lengthMm = 52000.0;

	private double _coverMm = 70.0;

	private double _stockLengthMm = 11700.0;

	private double _lapMultiplier = 40.0;

	private double _dowelLengthMm = 1400.0;

	private double _cageBottomClearanceMm = 100.0;

	private double _sectionStationMm = 12000.0;

	private double _stiffenerRingDiameterMm = 20.0;

	private double _stiffenerRingSpacingMm = 2000.0;

	private double _spacerSpacingMm = 2000.0;

	private bool _hasConcreteSpacers = true;

	private int _concreteSpacerCountPerLevel = 4;

	private double _concreteSpacerDiameterMm = 160.0;

	private double _concreteSpacerHoleDiameterMm = 40.0;

	private double _concreteSpacerThicknessMm = 40.0;

	private bool _hasUltrasonicTubes = true;

	private int _ultrasonicTubeCount = 3;

	private double _ultrasonicTubeDiameterMm = 59.9;

	private bool _hasTipTube = true;

	private int _tipTubeCount = 1;

	private double _tipTubeDiameterMm = 113.5;

	private double _ultrasonicTubeTopOffsetMm = 600.0;

	private double _ultrasonicTubeBottomOffsetMm = 300.0;

	private bool _hasTubeRetainingBars = true;

	private double _tubeRetainingBarDiameterMm = 8.0;

	private double _tubeRetainingBarWeldLengthMm = 100.0;

	private bool _hasHangingBars = true;

	private int _hangingBarQuantity = 4;

	private double _hangingBarDiameterMm = 14.0;

	private double _hangingBarLengthMm = 3600.0;

	private double _hangingBarWeldLengthMm = 600.0;

	private double _hangingBarHookLengthMm = 150.0;

	internal static object nv1CRYwdZnh1f4IfptCq;

	public string HostMark
	{
		get
		{
			return _hostMark;
		}
		set
		{
			_hostMark = (string.IsNullOrWhiteSpace(value) ? "Cọc khoan nhồi" : value.Trim());
			OnPropertyChanged("HostMark");
		}
	}

	public long HostElementId
	{
		get
		{
			return _hostElementId;
		}
		set
		{
			_hostElementId = value;
			OnPropertyChanged("HostElementId");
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
			_diameterMm = Math.Max(300.0, value);
			OnPropertyChanged("DiameterMm");
		}
	}

	public double LengthMm
	{
		get
		{
			return _lengthMm;
		}
		set
		{
			_lengthMm = Math.Max(1000.0, value);
			OnPropertyChanged("LengthMm");
		}
	}

	public double CoverMm
	{
		get
		{
			return _coverMm;
		}
		set
		{
			_coverMm = Math.Max(0.0, value);
			OnPropertyChanged("CoverMm");
		}
	}

	public double StockLengthMm
	{
		get
		{
			return _stockLengthMm;
		}
		set
		{
			_stockLengthMm = Math.Max(1000.0, value);
			OnPropertyChanged("StockLengthMm");
		}
	}

	public double LapMultiplier
	{
		get
		{
			return _lapMultiplier;
		}
		set
		{
			_lapMultiplier = Math.Max(0.0, value);
			OnPropertyChanged("LapMultiplier");
		}
	}

	public double DowelLengthMm
	{
		get
		{
			return _dowelLengthMm;
		}
		set
		{
			_dowelLengthMm = Math.Max(0.0, value);
			OnPropertyChanged("DowelLengthMm");
		}
	}

	public double CageBottomClearanceMm
	{
		get
		{
			return _cageBottomClearanceMm;
		}
		set
		{
			_cageBottomClearanceMm = Math.Max(0.0, value);
			OnPropertyChanged("CageBottomClearanceMm");
		}
	}

	public double SectionStationMm
	{
		get
		{
			return _sectionStationMm;
		}
		set
		{
			_sectionStationMm = Math.Max(0.0, value);
			OnPropertyChanged("SectionStationMm");
		}
	}

	public double StiffenerRingDiameterMm
	{
		get
		{
			return _stiffenerRingDiameterMm;
		}
		set
		{
			_stiffenerRingDiameterMm = Math.Max(6.0, value);
			OnPropertyChanged("StiffenerRingDiameterMm");
		}
	}

	public double StiffenerRingSpacingMm
	{
		get
		{
			return _stiffenerRingSpacingMm;
		}
		set
		{
			_stiffenerRingSpacingMm = Math.Max(200.0, value);
			OnPropertyChanged("StiffenerRingSpacingMm");
		}
	}

	public double SpacerSpacingMm
	{
		get
		{
			return _spacerSpacingMm;
		}
		set
		{
			_spacerSpacingMm = Math.Max(200.0, value);
			OnPropertyChanged("SpacerSpacingMm");
		}
	}

	public bool HasConcreteSpacers
	{
		get
		{
			return _hasConcreteSpacers;
		}
		set
		{
			_hasConcreteSpacers = value;
			OnPropertyChanged("HasConcreteSpacers");
		}
	}

	public int ConcreteSpacerCountPerLevel
	{
		get
		{
			return _concreteSpacerCountPerLevel;
		}
		set
		{
			_concreteSpacerCountPerLevel = Math.Max(1, value);
			OnPropertyChanged("ConcreteSpacerCountPerLevel");
		}
	}

	public double ConcreteSpacerDiameterMm
	{
		get
		{
			return _concreteSpacerDiameterMm;
		}
		set
		{
			_concreteSpacerDiameterMm = Math.Max(20.0, value);
			OnPropertyChanged("ConcreteSpacerDiameterMm");
		}
	}

	public double ConcreteSpacerHoleDiameterMm
	{
		get
		{
			return _concreteSpacerHoleDiameterMm;
		}
		set
		{
			_concreteSpacerHoleDiameterMm = Math.Max(5.0, value);
			OnPropertyChanged("ConcreteSpacerHoleDiameterMm");
		}
	}

	public double ConcreteSpacerThicknessMm
	{
		get
		{
			return _concreteSpacerThicknessMm;
		}
		set
		{
			_concreteSpacerThicknessMm = Math.Max(10.0, value);
			OnPropertyChanged("ConcreteSpacerThicknessMm");
		}
	}

	public bool HasUltrasonicTubes
	{
		get
		{
			return _hasUltrasonicTubes;
		}
		set
		{
			_hasUltrasonicTubes = value;
			OnPropertyChanged("HasUltrasonicTubes");
		}
	}

	public int UltrasonicTubeCount
	{
		get
		{
			return _ultrasonicTubeCount;
		}
		set
		{
			_ultrasonicTubeCount = Math.Max(0, value);
			OnPropertyChanged("UltrasonicTubeCount");
		}
	}

	public double UltrasonicTubeDiameterMm
	{
		get
		{
			return _ultrasonicTubeDiameterMm;
		}
		set
		{
			_ultrasonicTubeDiameterMm = Math.Max(0.0, value);
			OnPropertyChanged("UltrasonicTubeDiameterMm");
		}
	}

	public bool HasTipTube
	{
		get
		{
			return _hasTipTube;
		}
		set
		{
			_hasTipTube = value;
			OnPropertyChanged("HasTipTube");
		}
	}

	public int TipTubeCount
	{
		get
		{
			return _tipTubeCount;
		}
		set
		{
			_tipTubeCount = Math.Max(0, value);
			OnPropertyChanged("TipTubeCount");
		}
	}

	public double TipTubeDiameterMm
	{
		get
		{
			return _tipTubeDiameterMm;
		}
		set
		{
			_tipTubeDiameterMm = Math.Max(0.0, value);
			OnPropertyChanged("TipTubeDiameterMm");
		}
	}

	public double UltrasonicTubeTopOffsetMm
	{
		get
		{
			return _ultrasonicTubeTopOffsetMm;
		}
		set
		{
			_ultrasonicTubeTopOffsetMm = Math.Max(0.0, value);
			OnPropertyChanged("UltrasonicTubeTopOffsetMm");
		}
	}

	public double UltrasonicTubeBottomOffsetMm
	{
		get
		{
			return _ultrasonicTubeBottomOffsetMm;
		}
		set
		{
			_ultrasonicTubeBottomOffsetMm = Math.Max(0.0, value);
			OnPropertyChanged("UltrasonicTubeBottomOffsetMm");
		}
	}

	public bool HasTubeRetainingBars
	{
		get
		{
			return _hasTubeRetainingBars;
		}
		set
		{
			_hasTubeRetainingBars = value;
			OnPropertyChanged("HasTubeRetainingBars");
		}
	}

	public double TubeRetainingBarDiameterMm
	{
		get
		{
			return _tubeRetainingBarDiameterMm;
		}
		set
		{
			_tubeRetainingBarDiameterMm = Math.Max(6.0, value);
			OnPropertyChanged("TubeRetainingBarDiameterMm");
		}
	}

	public double TubeRetainingBarWeldLengthMm
	{
		get
		{
			return _tubeRetainingBarWeldLengthMm;
		}
		set
		{
			_tubeRetainingBarWeldLengthMm = Math.Max(0.0, value);
			OnPropertyChanged("TubeRetainingBarWeldLengthMm");
		}
	}

	public bool HasHangingBars
	{
		get
		{
			return _hasHangingBars;
		}
		set
		{
			_hasHangingBars = value;
			OnPropertyChanged("HasHangingBars");
		}
	}

	public int HangingBarQuantity
	{
		get
		{
			return _hangingBarQuantity;
		}
		set
		{
			_hangingBarQuantity = Math.Max(1, value);
			OnPropertyChanged("HangingBarQuantity");
		}
	}

	public double HangingBarDiameterMm
	{
		get
		{
			return _hangingBarDiameterMm;
		}
		set
		{
			_hangingBarDiameterMm = Math.Max(6.0, value);
			OnPropertyChanged("HangingBarDiameterMm");
		}
	}

	public double HangingBarLengthMm
	{
		get
		{
			return _hangingBarLengthMm;
		}
		set
		{
			_hangingBarLengthMm = Math.Max(0.0, value);
			OnPropertyChanged("HangingBarLengthMm");
		}
	}

	public double HangingBarWeldLengthMm
	{
		get
		{
			return _hangingBarWeldLengthMm;
		}
		set
		{
			_hangingBarWeldLengthMm = Math.Max(0.0, value);
			OnPropertyChanged("HangingBarWeldLengthMm");
		}
	}

	public double HangingBarHookLengthMm
	{
		get
		{
			return _hangingBarHookLengthMm;
		}
		set
		{
			_hangingBarHookLengthMm = Math.Max(0.0, value);
			OnPropertyChanged("HangingBarHookLengthMm");
		}
	}

	public ObservableCollection<BoredPileMainBarLayer> MainBarLayers { get; set; } = new ObservableCollection<BoredPileMainBarLayer>();

	public ObservableCollection<BoredPileSpiralZone> SpiralZones { get; set; } = new ObservableCollection<BoredPileSpiralZone>();

	public static BoredPileDetailModel CreateDefault(string hostMark = "CN-01")
	{
		BoredPileDetailModel boredPileDetailModel = new BoredPileDetailModel
		{
			HostMark = hostMark,
			MainBarLayers = 
			{
				new BoredPileMainBarLayer
				{
					Id = "BASE",
					Name = "Cơ sở",
					Kind = BoredPileLayerKind.Base,
					Quantity = 9,
					DiameterMm = 16.0,
					StartMm = 0.0,
					EndMm = 52000.0,
					Arrangement = "Chia đều toàn vòng"
				},
				new BoredPileMainBarLayer
				{
					Id = "TC1",
					Name = "Tăng cường TC1",
					Kind = BoredPileLayerKind.Additional,
					Quantity = 9,
					DiameterMm = 16.0,
					StartMm = 0.0,
					EndMm = 22360.0,
					AngleOffsetDeg = 20.0,
					Arrangement = "Xen giữa thép cơ sở"
				},
				new BoredPileMainBarLayer
				{
					Id = "TC2",
					Name = "Tăng cường TC2",
					Kind = BoredPileLayerKind.Additional,
					Quantity = 18,
					DiameterMm = 18.0,
					StartMm = 0.0,
					EndMm = 2500.0,
					AngleOffsetDeg = 10.0,
					Arrangement = "Chia đều theo mặt cắt đầu"
				}
			}
		};
		BoredPileCageCalculator.eAXC7y2ipSL(boredPileDetailModel);
		return boredPileDetailModel;
	}

	internal static bool RTJWZDwdPkpMuo9bee70()
	{
		return nv1CRYwdZnh1f4IfptCq == null;
	}
}
