using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentDesignInput : INotifyPropertyChanged
{
	private string _connectionId = "CT1";

	private string _beamName = "B_500x200x6x10";

	private string _columnName = "C_400x400x12x20";

	private string _story = "Story 1";

	private string _location = "(X=0, Y=0)";

	private double _beamHeightMm = 500.0;

	private double _beamFlangeWidthMm = 200.0;

	private double _beamWebThicknessMm = 6.0;

	private double _beamFlangeThicknessMm = 10.0;

	private double _beamRootRadiusMm;

	private double _colHeightMm = 400.0;

	private double _colFlangeWidthMm = 400.0;

	private double _colWebThicknessMm = 12.0;

	private double _colFlangeThicknessMm = 20.0;

	private double _colRootRadiusMm = 16.0;

	private MomentEndPlatePattern _endPlatePattern;

	private double _plateHeightMm = 760.0;

	private double _plateWidthMm = 200.0;

	private double _plateThicknessMm = 25.0;

	private string _steelGrade = "CCT38";

	private double _steelFyMpa = 240.0;

	private double _steelFuMpa = 380.0;

	private double _gammaM = 1.05;

	private double _gammaC = 0.9;

	private double _gammaB = 0.9;

	private string _boltGrade = "8.8";

	private double _boltDiameterMm = 24.0;

	private double _boltGrossAreaMm2 = 452.0;

	private double _boltNetAreaMm2 = 353.0;

	private double _boltFvbMpa = 332.0;

	private double _boltFtbMpa = 448.0;

	private double _boltFcbMpa = 500.0;

	private string _boltLayoutPresetKey = "Ext_8";

	private string _topLayers = "-70 80 2*110";

	private string _bottomLayers = "";

	private int _boltRowCount = 4;

	private double _boltGaugeGMm = 100.0;

	private double _distFMm = 40.0;

	private double _distBMm = 70.0;

	private double _distCMm = 80.0;

	private double _distPMm = 110.0;

	private bool _isInternalSync;

	private MomentStiffenerPattern _stiffenerPattern = MomentStiffenerPattern.TopFlange;

	private double _stiffenerThicknessMm = 10.0;

	private double _stiffenerLengthMm = 150.0;

	private double _stiffenerHeightMm = 100.0;

	private MomentWeldMethod _weldMethod;

	private string _weldElectrode = "N46";

	private double _weldFwunMpa = 450.0;

	private double _weldFwfMpa = 200.0;

	private double _weldFwsMpa = 171.0;

	private double _weldBetaF = 0.7;

	private double _weldBetaS = 1.0;

	private double _weldFlangeLegHwfMm = 8.0;

	private double _weldWebLegHwwMm = 6.0;

	private bool _hasColumnStiffeners = true;

	private double _columnStiffenerThicknessMm = 12.0;

	private double _columnStiffenerWidthMm = 190.0;

	private double _columnStiffenerWeldMm = 6.0;

	internal static object fLKvEt6x6FlCbW91LMTb;

	public string ConnectionId
	{
		get
		{
			return _connectionId;
		}
		set
		{
			if (_connectionId != value)
			{
				_connectionId = value;
				OnPropertyChanged("ConnectionId");
			}
		}
	}

	public string BeamName
	{
		get
		{
			return _beamName;
		}
		set
		{
			if (_beamName != value)
			{
				_beamName = value;
				OnPropertyChanged("BeamName");
			}
		}
	}

	public string ColumnName
	{
		get
		{
			return _columnName;
		}
		set
		{
			if (_columnName != value)
			{
				_columnName = value;
				OnPropertyChanged("ColumnName");
			}
		}
	}

	public string Story
	{
		get
		{
			return _story;
		}
		set
		{
			if (_story != value)
			{
				_story = value;
				OnPropertyChanged("Story");
			}
		}
	}

	public string Location
	{
		get
		{
			return _location;
		}
		set
		{
			if (_location != value)
			{
				_location = value;
				OnPropertyChanged("Location");
			}
		}
	}

	public double BeamHeightMm
	{
		get
		{
			return _beamHeightMm;
		}
		set
		{
			if (Math.Abs(_beamHeightMm - value) > 1E-06)
			{
				_beamHeightMm = value;
				OnPropertyChanged("BeamHeightMm");
			}
		}
	}

	public double BeamFlangeWidthMm
	{
		get
		{
			return _beamFlangeWidthMm;
		}
		set
		{
			if (Math.Abs(_beamFlangeWidthMm - value) > 1E-06)
			{
				_beamFlangeWidthMm = value;
				OnPropertyChanged("BeamFlangeWidthMm");
			}
		}
	}

	public double BeamWebThicknessMm
	{
		get
		{
			return _beamWebThicknessMm;
		}
		set
		{
			if (Math.Abs(_beamWebThicknessMm - value) > 1E-06)
			{
				_beamWebThicknessMm = value;
				OnPropertyChanged("BeamWebThicknessMm");
			}
		}
	}

	public double BeamFlangeThicknessMm
	{
		get
		{
			return _beamFlangeThicknessMm;
		}
		set
		{
			if (Math.Abs(_beamFlangeThicknessMm - value) > 1E-06)
			{
				_beamFlangeThicknessMm = value;
				OnPropertyChanged("BeamFlangeThicknessMm");
			}
		}
	}

	public double BeamRootRadiusMm
	{
		get
		{
			return _beamRootRadiusMm;
		}
		set
		{
			if (Math.Abs(_beamRootRadiusMm - value) > 1E-06)
			{
				_beamRootRadiusMm = value;
				OnPropertyChanged("BeamRootRadiusMm");
			}
		}
	}

	public double ColHeightMm
	{
		get
		{
			return _colHeightMm;
		}
		set
		{
			if (Math.Abs(_colHeightMm - value) > 1E-06)
			{
				_colHeightMm = value;
				OnPropertyChanged("ColHeightMm");
			}
		}
	}

	public double ColFlangeWidthMm
	{
		get
		{
			return _colFlangeWidthMm;
		}
		set
		{
			if (Math.Abs(_colFlangeWidthMm - value) > 1E-06)
			{
				_colFlangeWidthMm = value;
				OnPropertyChanged("ColFlangeWidthMm");
			}
		}
	}

	public double ColWebThicknessMm
	{
		get
		{
			return _colWebThicknessMm;
		}
		set
		{
			if (Math.Abs(_colWebThicknessMm - value) > 1E-06)
			{
				_colWebThicknessMm = value;
				OnPropertyChanged("ColWebThicknessMm");
			}
		}
	}

	public double ColFlangeThicknessMm
	{
		get
		{
			return _colFlangeThicknessMm;
		}
		set
		{
			if (Math.Abs(_colFlangeThicknessMm - value) > 1E-06)
			{
				_colFlangeThicknessMm = value;
				OnPropertyChanged("ColFlangeThicknessMm");
			}
		}
	}

	public double ColRootRadiusMm
	{
		get
		{
			return _colRootRadiusMm;
		}
		set
		{
			if (Math.Abs(_colRootRadiusMm - value) > 1E-06)
			{
				_colRootRadiusMm = value;
				OnPropertyChanged("ColRootRadiusMm");
			}
		}
	}

	public ObservableCollection<MomentForceCombo> Combos { get; set; } = new ObservableCollection<MomentForceCombo>();

	public MomentEndPlatePattern EndPlatePattern
	{
		get
		{
			return _endPlatePattern;
		}
		set
		{
			if (_endPlatePattern != value)
			{
				_endPlatePattern = value;
				OnPropertyChanged("EndPlatePattern");
				SyncTopLayersFromParams();
			}
		}
	}

	public double PlateHeightMm
	{
		get
		{
			return _plateHeightMm;
		}
		set
		{
			if (Math.Abs(_plateHeightMm - value) > 1E-06)
			{
				_plateHeightMm = value;
				OnPropertyChanged("PlateHeightMm");
			}
		}
	}

	public double PlateWidthMm
	{
		get
		{
			return _plateWidthMm;
		}
		set
		{
			if (Math.Abs(_plateWidthMm - value) > 1E-06)
			{
				_plateWidthMm = value;
				OnPropertyChanged("PlateWidthMm");
			}
		}
	}

	public double PlateThicknessMm
	{
		get
		{
			return _plateThicknessMm;
		}
		set
		{
			if (Math.Abs(_plateThicknessMm - value) > 1E-06)
			{
				_plateThicknessMm = value;
				OnPropertyChanged("PlateThicknessMm");
			}
		}
	}

	public string SteelGrade
	{
		get
		{
			return _steelGrade;
		}
		set
		{
			if (_steelGrade != value)
			{
				_steelGrade = value;
				OnPropertyChanged("SteelGrade");
			}
		}
	}

	public double SteelFyMpa
	{
		get
		{
			return _steelFyMpa;
		}
		set
		{
			if (Math.Abs(_steelFyMpa - value) > 1E-06)
			{
				_steelFyMpa = value;
				OnPropertyChanged("SteelFyMpa");
			}
		}
	}

	public double SteelFuMpa
	{
		get
		{
			return _steelFuMpa;
		}
		set
		{
			if (Math.Abs(_steelFuMpa - value) > 1E-06)
			{
				_steelFuMpa = value;
				OnPropertyChanged("SteelFuMpa");
			}
		}
	}

	public double GammaM
	{
		get
		{
			return _gammaM;
		}
		set
		{
			if (Math.Abs(_gammaM - value) > 1E-06)
			{
				_gammaM = value;
				OnPropertyChanged("GammaM");
			}
		}
	}

	public double GammaC
	{
		get
		{
			return _gammaC;
		}
		set
		{
			if (Math.Abs(_gammaC - value) > 1E-06)
			{
				_gammaC = value;
				OnPropertyChanged("GammaC");
			}
		}
	}

	public double GammaB
	{
		get
		{
			return _gammaB;
		}
		set
		{
			if (Math.Abs(_gammaB - value) > 1E-06)
			{
				_gammaB = value;
				OnPropertyChanged("GammaB");
			}
		}
	}

	public string BoltGrade
	{
		get
		{
			return _boltGrade;
		}
		set
		{
			if (_boltGrade != value)
			{
				_boltGrade = value;
				OnPropertyChanged("BoltGrade");
			}
		}
	}

	public double BoltDiameterMm
	{
		get
		{
			return _boltDiameterMm;
		}
		set
		{
			if (Math.Abs(_boltDiameterMm - value) > 1E-06)
			{
				_boltDiameterMm = value;
				OnPropertyChanged("BoltDiameterMm");
			}
		}
	}

	public double BoltGrossAreaMm2
	{
		get
		{
			return _boltGrossAreaMm2;
		}
		set
		{
			if (Math.Abs(_boltGrossAreaMm2 - value) > 1E-06)
			{
				_boltGrossAreaMm2 = value;
				OnPropertyChanged("BoltGrossAreaMm2");
			}
		}
	}

	public double BoltNetAreaMm2
	{
		get
		{
			return _boltNetAreaMm2;
		}
		set
		{
			if (Math.Abs(_boltNetAreaMm2 - value) > 1E-06)
			{
				_boltNetAreaMm2 = value;
				OnPropertyChanged("BoltNetAreaMm2");
			}
		}
	}

	public double BoltFvbMpa
	{
		get
		{
			return _boltFvbMpa;
		}
		set
		{
			if (Math.Abs(_boltFvbMpa - value) > 1E-06)
			{
				_boltFvbMpa = value;
				OnPropertyChanged("BoltFvbMpa");
			}
		}
	}

	public double BoltFtbMpa
	{
		get
		{
			return _boltFtbMpa;
		}
		set
		{
			if (Math.Abs(_boltFtbMpa - value) > 1E-06)
			{
				_boltFtbMpa = value;
				OnPropertyChanged("BoltFtbMpa");
			}
		}
	}

	public double BoltFcbMpa
	{
		get
		{
			return _boltFcbMpa;
		}
		set
		{
			if (Math.Abs(_boltFcbMpa - value) > 1E-06)
			{
				_boltFcbMpa = value;
				OnPropertyChanged("BoltFcbMpa");
			}
		}
	}

	public string BoltLayoutPresetKey
	{
		get
		{
			return _boltLayoutPresetKey;
		}
		set
		{
			if (_boltLayoutPresetKey != value)
			{
				_boltLayoutPresetKey = value;
				OnPropertyChanged("BoltLayoutPresetKey");
			}
		}
	}

	public string TopLayers
	{
		get
		{
			return _topLayers;
		}
		set
		{
			if (_topLayers != value)
			{
				_topLayers = value;
				OnPropertyChanged("TopLayers");
				SyncParamsFromLayers();
			}
		}
	}

	public string BottomLayers
	{
		get
		{
			return _bottomLayers;
		}
		set
		{
			if (_bottomLayers != value)
			{
				_bottomLayers = value;
				OnPropertyChanged("BottomLayers");
				SyncParamsFromLayers();
			}
		}
	}

	public int BoltRowCount
	{
		get
		{
			return _boltRowCount;
		}
		set
		{
			int num = Math.Max(2, value);
			if (_boltRowCount != num)
			{
				_boltRowCount = num;
				OnPropertyChanged("BoltRowCount");
				if (!_isInternalSync)
				{
					SyncTopLayersFromParams();
				}
			}
		}
	}

	public double BoltGaugeGMm
	{
		get
		{
			return _boltGaugeGMm;
		}
		set
		{
			if (Math.Abs(_boltGaugeGMm - value) > 1E-06)
			{
				_boltGaugeGMm = value;
				OnPropertyChanged("BoltGaugeGMm");
			}
		}
	}

	public double DistFMm
	{
		get
		{
			return _distFMm;
		}
		set
		{
			if (Math.Abs(_distFMm - value) > 1E-06)
			{
				_distFMm = value;
				OnPropertyChanged("DistFMm");
			}
		}
	}

	public double DistBMm
	{
		get
		{
			return _distBMm;
		}
		set
		{
			if (Math.Abs(_distBMm - value) > 1E-06)
			{
				_distBMm = value;
				OnPropertyChanged("DistBMm");
				if (!_isInternalSync)
				{
					SyncTopLayersFromParams();
				}
			}
		}
	}

	public double DistCMm
	{
		get
		{
			return _distCMm;
		}
		set
		{
			if (Math.Abs(_distCMm - value) > 1E-06)
			{
				_distCMm = value;
				OnPropertyChanged("DistCMm");
				if (!_isInternalSync)
				{
					SyncTopLayersFromParams();
				}
			}
		}
	}

	public double DistPMm
	{
		get
		{
			return _distPMm;
		}
		set
		{
			if (Math.Abs(_distPMm - value) > 1E-06)
			{
				_distPMm = value;
				OnPropertyChanged("DistPMm");
				OnPropertyChanged("BoltPitchMm");
				if (!_isInternalSync)
				{
					SyncTopLayersFromParams();
				}
			}
		}
	}

	public double BoltPitchMm
	{
		get
		{
			return DistPMm;
		}
		set
		{
			DistPMm = value;
		}
	}

	public string BoltLayoutSummaryText { get; private set; } = "";

	public string BoltMinPlateHeightText { get; private set; } = "";

	public MomentStiffenerPattern StiffenerPattern
	{
		get
		{
			return _stiffenerPattern;
		}
		set
		{
			if (_stiffenerPattern != value)
			{
				_stiffenerPattern = value;
				OnPropertyChanged("StiffenerPattern");
			}
		}
	}

	public double StiffenerThicknessMm
	{
		get
		{
			return _stiffenerThicknessMm;
		}
		set
		{
			if (Math.Abs(_stiffenerThicknessMm - value) > 1E-06)
			{
				_stiffenerThicknessMm = value;
				OnPropertyChanged("StiffenerThicknessMm");
			}
		}
	}

	public double StiffenerLengthMm
	{
		get
		{
			return _stiffenerLengthMm;
		}
		set
		{
			if (Math.Abs(_stiffenerLengthMm - value) > 1E-06)
			{
				_stiffenerLengthMm = value;
				OnPropertyChanged("StiffenerLengthMm");
			}
		}
	}

	public double StiffenerHeightMm
	{
		get
		{
			return _stiffenerHeightMm;
		}
		set
		{
			if (Math.Abs(_stiffenerHeightMm - value) > 1E-06)
			{
				_stiffenerHeightMm = value;
				OnPropertyChanged("StiffenerHeightMm");
			}
		}
	}

	public MomentWeldMethod WeldMethod
	{
		get
		{
			return _weldMethod;
		}
		set
		{
			if (_weldMethod != value)
			{
				_weldMethod = value;
				OnPropertyChanged("WeldMethod");
			}
		}
	}

	public string WeldElectrode
	{
		get
		{
			return _weldElectrode;
		}
		set
		{
			if (_weldElectrode != value)
			{
				_weldElectrode = value;
				OnPropertyChanged("WeldElectrode");
			}
		}
	}

	public double WeldFwunMpa
	{
		get
		{
			return _weldFwunMpa;
		}
		set
		{
			if (Math.Abs(_weldFwunMpa - value) > 1E-06)
			{
				_weldFwunMpa = value;
				OnPropertyChanged("WeldFwunMpa");
			}
		}
	}

	public double WeldFwfMpa
	{
		get
		{
			return _weldFwfMpa;
		}
		set
		{
			if (Math.Abs(_weldFwfMpa - value) > 1E-06)
			{
				_weldFwfMpa = value;
				OnPropertyChanged("WeldFwfMpa");
			}
		}
	}

	public double WeldFwsMpa
	{
		get
		{
			return _weldFwsMpa;
		}
		set
		{
			if (Math.Abs(_weldFwsMpa - value) > 1E-06)
			{
				_weldFwsMpa = value;
				OnPropertyChanged("WeldFwsMpa");
			}
		}
	}

	public double WeldBetaF
	{
		get
		{
			return _weldBetaF;
		}
		set
		{
			if (Math.Abs(_weldBetaF - value) > 1E-06)
			{
				_weldBetaF = value;
				OnPropertyChanged("WeldBetaF");
			}
		}
	}

	public double WeldBetaS
	{
		get
		{
			return _weldBetaS;
		}
		set
		{
			if (Math.Abs(_weldBetaS - value) > 1E-06)
			{
				_weldBetaS = value;
				OnPropertyChanged("WeldBetaS");
			}
		}
	}

	public double WeldFlangeLegHwfMm
	{
		get
		{
			return _weldFlangeLegHwfMm;
		}
		set
		{
			if (Math.Abs(_weldFlangeLegHwfMm - value) > 1E-06)
			{
				_weldFlangeLegHwfMm = value;
				OnPropertyChanged("WeldFlangeLegHwfMm");
			}
		}
	}

	public double WeldWebLegHwwMm
	{
		get
		{
			return _weldWebLegHwwMm;
		}
		set
		{
			if (Math.Abs(_weldWebLegHwwMm - value) > 1E-06)
			{
				_weldWebLegHwwMm = value;
				OnPropertyChanged("WeldWebLegHwwMm");
			}
		}
	}

	public bool HasColumnStiffeners
	{
		get
		{
			return _hasColumnStiffeners;
		}
		set
		{
			if (_hasColumnStiffeners != value)
			{
				_hasColumnStiffeners = value;
				OnPropertyChanged("HasColumnStiffeners");
			}
		}
	}

	public double ColumnStiffenerThicknessMm
	{
		get
		{
			return _columnStiffenerThicknessMm;
		}
		set
		{
			if (Math.Abs(_columnStiffenerThicknessMm - value) > 1E-06)
			{
				_columnStiffenerThicknessMm = value;
				OnPropertyChanged("ColumnStiffenerThicknessMm");
			}
		}
	}

	public double ColumnStiffenerWidthMm
	{
		get
		{
			return _columnStiffenerWidthMm;
		}
		set
		{
			if (Math.Abs(_columnStiffenerWidthMm - value) > 1E-06)
			{
				_columnStiffenerWidthMm = value;
				OnPropertyChanged("ColumnStiffenerWidthMm");
			}
		}
	}

	public double ColumnStiffenerWeldMm
	{
		get
		{
			return _columnStiffenerWeldMm;
		}
		set
		{
			if (Math.Abs(_columnStiffenerWeldMm - value) > 1E-06)
			{
				_columnStiffenerWeldMm = value;
				OnPropertyChanged("ColumnStiffenerWeldMm");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void ApplyBoltPreset(BeamColumnMomentBoltLayoutPreset preset, bool autoFitHeight = true)
	{
		if (preset == null)
		{
			return;
		}
		_boltLayoutPresetKey = preset.Key;
		OnPropertyChanged("BoltLayoutPresetKey");
		if (!(preset.Key == "Custom"))
		{
			_isInternalSync = true;
			try
			{
				EndPlatePattern = preset.Pattern;
				_boltRowCount = preset.RowCount;
				_distBMm = preset.DefaultBMm;
				_distCMm = preset.DefaultCMm;
				_distPMm = preset.DefaultPitchMm;
				_distFMm = preset.DefaultFMm;
				_topLayers = preset.TopLayers;
				_bottomLayers = preset.BottomLayers;
				OnPropertyChanged("EndPlatePattern");
				OnPropertyChanged("BoltRowCount");
				OnPropertyChanged("DistBMm");
				OnPropertyChanged("DistCMm");
				OnPropertyChanged("DistPMm");
				OnPropertyChanged("BoltPitchMm");
				OnPropertyChanged("DistFMm");
				OnPropertyChanged("TopLayers");
				OnPropertyChanged("BottomLayers");
			}
			finally
			{
				_isInternalSync = false;
			}
			UpdateBoltSummary();
			if (autoFitHeight)
			{
				PlateHeightMm = AutoFitPlateHeight();
			}
		}
	}

	public void SyncTopLayersFromParams(bool updatePlateHeight = false)
	{
		if (_isInternalSync)
		{
			return;
		}
		_isInternalSync = true;
		try
		{
			int num = Math.Max(2, _boltRowCount);
			double value = ((_distBMm <= 0.0) ? 70.0 : _distBMm);
			double value2 = ((_distCMm <= 0.0) ? 80.0 : _distCMm);
			double value3 = ((_distPMm <= 0.0) ? 110.0 : _distPMm);
			string bottomLayers = "";
			string topLayers;
			if (EndPlatePattern != MomentEndPlatePattern.Flush)
			{
				if (EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
				{
					int num2 = Math.Max(0, num - 2);
					topLayers = num2 switch
					{
						0 => $"-{value:0} {value2:0}", 
						1 => $"-{value:0} {value2:0} {value3:0}", 
						_ => $"-{value:0} {value2:0} {num2}*{value3:0}", 
					};
				}
				else
				{
					int num3 = Math.Max(1, num - 2);
					if (num3 == 1)
					{
						topLayers = $"-{value:0} {value2:0}";
					}
					else
					{
						topLayers = ((num3 == 2) ? $"-{value:0} {value2:0} {value3:0}" : $"-{value:0} {value2:0} {num3 - 1}*{value3:0}");
					}
					bottomLayers = $"-{value:0}";
				}
			}
			else
			{
				int num4 = num - 1;
				if (num4 <= 0)
				{
					topLayers = $"{value2:0}";
				}
				else
				{
					topLayers = ((num4 == 1) ? $"{value2:0} {value3:0}" : $"{value2:0} {num4}*{value3:0}");
				}
			}
			_topLayers = topLayers;
			_bottomLayers = bottomLayers;
			OnPropertyChanged("TopLayers");
			OnPropertyChanged("BottomLayers");
		}
		finally
		{
			_isInternalSync = false;
		}
		UpdateBoltSummary();
		if (updatePlateHeight)
		{
			PlateHeightMm = AutoFitPlateHeight();
		}
	}

	public void SyncParamsFromLayers()
	{
		if (_isInternalSync)
		{
			return;
		}
		_isInternalSync = true;
		try
		{
			List<double> list = BeamColumnMomentCalculator.xYLx6PEv4QK(_topLayers);
			List<double> list2 = BeamColumnMomentCalculator.xYLx6PEv4QK(_bottomLayers);
			int num = list.Count + list2.Count;
			if (num > 0 && num != _boltRowCount)
			{
				_boltRowCount = num;
				OnPropertyChanged("BoltRowCount");
			}
		}
		finally
		{
			_isInternalSync = false;
		}
		UpdateBoltSummary();
	}

	private void UpdateBoltSummary()
	{
		List<BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew> list = BeamColumnMomentCalculator.gWfx6RY3XDR(this);
		if (list.Count != 0)
		{
			double num = list.Max((BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew r) => r.YModel);
			double num2 = list.Min((BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew r) => r.YModel);
			double num3 = Math.Max(35.0, 1.5 * BoltDiameterMm);
			double num4 = num - num2 + 2.0 * num3;
			BoltLayoutSummaryText = $"{list.Count} hàng ({list.Count * 2} bu lông) | Y = [{string.Join(", ", list.Select((BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew r) => $"{r.YModel:0}"))}] mm";
			string value = ((PlateHeightMm < num4) ? "CHƯA ĐỦ BẢO VỆ CỮ MÉP" : "ĐẠT");
			BoltMinPlateHeightText = $"Bản mã tối thiểu: Hmb ≥ {num4:0} mm (Hiện tại: {PlateHeightMm:0} mm — {value})";
			OnPropertyChanged("BoltLayoutSummaryText");
			OnPropertyChanged("BoltMinPlateHeightText");
		}
		else
		{
			BoltLayoutSummaryText = "Chưa có bu lông nào.";
			BoltMinPlateHeightText = "";
		}
	}

	public double AutoFitPlateHeight()
	{
		List<BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew> list = BeamColumnMomentCalculator.gWfx6RY3XDR(this);
		double beamHeightMm = BeamHeightMm;
		double num = ((DistFMm <= 0.0) ? 40.0 : DistFMm);
		if (list == null || list.Count == 0)
		{
			if (EndPlatePattern == MomentEndPlatePattern.Flush)
			{
				return beamHeightMm;
			}
			return beamHeightMm + 2.0 * num;
		}
		double val = list.Max((BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew r) => r.YModel);
		double num2 = list.Min((BeamColumnMomentCalculator.id0dhSbJ5YxaG2HMfrew r) => r.YModel);
		double num3;
		if (EndPlatePattern == MomentEndPlatePattern.Flush)
		{
			num3 = beamHeightMm;
		}
		else if (EndPlatePattern != MomentEndPlatePattern.ExtendedBothSides)
		{
			double num4 = Math.Max(beamHeightMm, val) + num;
			if (StiffenerPattern != MomentStiffenerPattern.None && !(StiffenerHeightMm <= 0.0))
			{
				num4 = Math.Max(num4, beamHeightMm + StiffenerHeightMm);
			}
			double num5 = ((num2 >= 0.0) ? 0.0 : (num2 - num));
			num3 = num4 - num5;
		}
		else
		{
			double num6 = Math.Max(beamHeightMm, val) + num;
			double num7 = Math.Min(0.0, num2) - num;
			num3 = num6 - num7;
		}
		return Math.Max(Math.Ceiling(num3 / 10.0) * 10.0, Math.Ceiling(beamHeightMm / 10.0) * 10.0);
	}

	public double AutoFitPlateWidth()
	{
		double val = BeamFlangeWidthMm + 12.0;
		double val2 = BoltGaugeGMm + 2.0 * Math.Max(35.0, 1.5 * BoltDiameterMm);
		return Math.Ceiling(Math.Max(val, val2) / 10.0) * 10.0;
	}

	public void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public void ApplyConnectionSettingsFrom(BeamColumnMomentDesignInput src)
	{
		if (src != null && this != src)
		{
			EndPlatePattern = src.EndPlatePattern;
			PlateHeightMm = src.PlateHeightMm;
			PlateWidthMm = src.PlateWidthMm;
			PlateThicknessMm = src.PlateThicknessMm;
			SteelGrade = src.SteelGrade;
			SteelFyMpa = src.SteelFyMpa;
			SteelFuMpa = src.SteelFuMpa;
			GammaM = src.GammaM;
			GammaC = src.GammaC;
			GammaB = src.GammaB;
			BoltGrade = src.BoltGrade;
			BoltDiameterMm = src.BoltDiameterMm;
			BoltGrossAreaMm2 = src.BoltGrossAreaMm2;
			BoltNetAreaMm2 = src.BoltNetAreaMm2;
			BoltFvbMpa = src.BoltFvbMpa;
			BoltFtbMpa = src.BoltFtbMpa;
			BoltFcbMpa = src.BoltFcbMpa;
			TopLayers = src.TopLayers;
			BottomLayers = src.BottomLayers;
			BoltRowCount = src.BoltRowCount;
			BoltGaugeGMm = src.BoltGaugeGMm;
			DistFMm = src.DistFMm;
			DistBMm = src.DistBMm;
			DistCMm = src.DistCMm;
			DistPMm = src.DistPMm;
			StiffenerPattern = src.StiffenerPattern;
			StiffenerThicknessMm = src.StiffenerThicknessMm;
			StiffenerLengthMm = src.StiffenerLengthMm;
			StiffenerHeightMm = src.StiffenerHeightMm;
			WeldMethod = src.WeldMethod;
			WeldElectrode = src.WeldElectrode;
			WeldFwunMpa = src.WeldFwunMpa;
			WeldFwfMpa = src.WeldFwfMpa;
			WeldFwsMpa = src.WeldFwsMpa;
			WeldBetaF = src.WeldBetaF;
			WeldBetaS = src.WeldBetaS;
			WeldFlangeLegHwfMm = src.WeldFlangeLegHwfMm;
			WeldWebLegHwwMm = src.WeldWebLegHwwMm;
			HasColumnStiffeners = src.HasColumnStiffeners;
			ColumnStiffenerThicknessMm = src.ColumnStiffenerThicknessMm;
			ColumnStiffenerWidthMm = src.ColumnStiffenerWidthMm;
			ColumnStiffenerWeldMm = src.ColumnStiffenerWeldMm;
		}
	}

	public BeamColumnMomentDesignInput Clone()
	{
		BeamColumnMomentDesignInput beamColumnMomentDesignInput = new BeamColumnMomentDesignInput();
		beamColumnMomentDesignInput.ConnectionId = ConnectionId;
		beamColumnMomentDesignInput.BeamName = BeamName;
		beamColumnMomentDesignInput.ColumnName = ColumnName;
		beamColumnMomentDesignInput.Story = Story;
		beamColumnMomentDesignInput.Location = Location;
		beamColumnMomentDesignInput.BeamHeightMm = BeamHeightMm;
		beamColumnMomentDesignInput.BeamFlangeWidthMm = BeamFlangeWidthMm;
		beamColumnMomentDesignInput.BeamWebThicknessMm = BeamWebThicknessMm;
		beamColumnMomentDesignInput.BeamFlangeThicknessMm = BeamFlangeThicknessMm;
		beamColumnMomentDesignInput.BeamRootRadiusMm = BeamRootRadiusMm;
		beamColumnMomentDesignInput.ColHeightMm = ColHeightMm;
		beamColumnMomentDesignInput.ColFlangeWidthMm = ColFlangeWidthMm;
		beamColumnMomentDesignInput.ColWebThicknessMm = ColWebThicknessMm;
		beamColumnMomentDesignInput.ColFlangeThicknessMm = ColFlangeThicknessMm;
		beamColumnMomentDesignInput.ColRootRadiusMm = ColRootRadiusMm;
		beamColumnMomentDesignInput.ApplyConnectionSettingsFrom(this);
		beamColumnMomentDesignInput.Combos.Clear();
		foreach (MomentForceCombo combo in Combos)
		{
			beamColumnMomentDesignInput.Combos.Add(combo.Clone());
		}
		return beamColumnMomentDesignInput;
	}

	internal static bool prDZCP6xr38VPBcCRV5q()
	{
		return fLKvEt6x6FlCbW91LMTb == null;
	}
}
