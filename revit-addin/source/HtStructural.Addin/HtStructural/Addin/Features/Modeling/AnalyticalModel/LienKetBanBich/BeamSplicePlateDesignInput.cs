using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetBanBich;

public sealed class BeamSplicePlateDesignInput : INotifyPropertyChanged
{
	private string _connectionId = "SP1";

	private string _beamName = "B_310x200x6x10";

	private string _story = "Story 1";

	private string _location = "(X=0, Y=0)";

	private double _beamHeightMm = 310.0;

	private double _beamFlangeWidthMm = 200.0;

	private double _beamWebThicknessMm = 6.0;

	private double _beamFlangeThicknessMm = 10.0;

	private double _beamRootRadiusMm;

	private double _beamSlopePercent = 10.0;

	private BeamSpliceEndPlatePattern _endPlatePattern;

	private double _plateHeightMm = 512.0;

	private double _plateWidthMm = 212.0;

	private double _plateThicknessMm = 20.0;

	private string _steelGrade = "CCT38";

	private double _steelFyMpa = 240.0;

	private double _steelFuMpa = 380.0;

	private double _gammaM = 1.05;

	private double _gammaC = 0.9;

	private double _gammaB = 0.9;

	private string _boltGrade = "8.8";

	private double _boltDiameterMm = 16.0;

	private double _boltGrossAreaMm2 = 201.0;

	private double _boltNetAreaMm2 = 157.0;

	private double _boltFvbMpa = 332.0;

	private double _boltFtbMpa = 448.0;

	private double _boltFcbMpa = 513.0;

	private string _topLayers = "-70 80 3*110";

	private string _bottomLayers = "";

	private string _topLayersStr = "50 -70";

	private string _webLayersStr = "120";

	private string _bottomLayersStr = "-70";

	private string _boltLayoutSummaryText = "";

	private string _boltMinPlateHeightText = "";

	private bool _isUpdatingLayers;

	private string _boltLayoutPresetKey = "Ext_8";

	private int _boltRowCount = 4;

	private double _boltGaugeGMm = 120.0;

	private double _distFMm = 50.0;

	private double _distBMm = 50.0;

	private double _distCMm = 60.0;

	private double _distPMm = 120.0;

	private double _distEQMm = 191.5;

	private BeamSpliceWeldMethod _weldMethod;

	private string _weldRodGrade = "N46";

	private double _weldFwunMpa = 450.0;

	private double _weldFwfMpa = 200.0;

	private double _weldFwsMpa = 171.0;

	private double _weldFlangeLegHwfMm = 8.0;

	private double _weldWebLegHwwMm = 6.0;

	internal static object ImOtST6laPhSlqQgRhvu;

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
				UpdateBoltPositionsFromLayers();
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
				UpdateBoltPositionsFromLayers();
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

	public double BeamSlopePercent
	{
		get
		{
			return _beamSlopePercent;
		}
		set
		{
			if (Math.Abs(_beamSlopePercent - value) > 1E-06)
			{
				_beamSlopePercent = value;
				OnPropertyChanged("BeamSlopePercent");
				UpdateBoltPositionsFromLayers();
			}
		}
	}

	public ObservableCollection<BeamSpliceForceCombo> Combos { get; set; } = new ObservableCollection<BeamSpliceForceCombo>();

	public BeamSpliceEndPlatePattern EndPlatePattern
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
				UpdateBoltPositionsFromLayers();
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
				UpdateBoltPositionsFromLayers();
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
				UpdateBoltPositionsFromLayers();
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
				UpdateBoltPositionsFromLayers();
			}
		}
	}

	public string TopLayersStr
	{
		get
		{
			return _topLayersStr;
		}
		set
		{
			if (_topLayersStr != value)
			{
				_topLayersStr = value;
				OnPropertyChanged("TopLayersStr");
				UpdateBoltPositionsFromLayers();
			}
		}
	}

	public string WebLayersStr
	{
		get
		{
			return _webLayersStr;
		}
		set
		{
			if (_webLayersStr != value)
			{
				_webLayersStr = value;
				OnPropertyChanged("WebLayersStr");
				UpdateBoltPositionsFromLayers();
			}
		}
	}

	public string BottomLayersStr
	{
		get
		{
			return _bottomLayersStr;
		}
		set
		{
			if (_bottomLayersStr != value)
			{
				_bottomLayersStr = value;
				OnPropertyChanged("BottomLayersStr");
				UpdateBoltPositionsFromLayers();
			}
		}
	}

	public string BoltLayoutSummaryText
	{
		get
		{
			return _boltLayoutSummaryText;
		}
		private set
		{
			if (_boltLayoutSummaryText != value)
			{
				_boltLayoutSummaryText = value;
				OnPropertyChanged("BoltLayoutSummaryText");
			}
		}
	}

	public string BoltMinPlateHeightText
	{
		get
		{
			return _boltMinPlateHeightText;
		}
		private set
		{
			if (_boltMinPlateHeightText != value)
			{
				_boltMinPlateHeightText = value;
				OnPropertyChanged("BoltMinPlateHeightText");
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

	public double BoltPitchMm
	{
		get
		{
			return _distPMm;
		}
		set
		{
			DistPMm = value;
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
			if (_boltRowCount != value && value >= 2 && value <= 12)
			{
				_boltRowCount = value;
				OnPropertyChanged("BoltRowCount");
				if (!_isUpdatingLayers)
				{
					SyncIdeaLayersFromStandardInputs();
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

	public double DistGMm
	{
		get
		{
			return BoltGaugeGMm;
		}
		set
		{
			BoltGaugeGMm = value;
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
				UpdateBoltPositionsFromLayers();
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
				if (!_isUpdatingLayers)
				{
					SyncIdeaLayersFromStandardInputs();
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
				if (!_isUpdatingLayers)
				{
					SyncIdeaLayersFromStandardInputs();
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
				if (!_isUpdatingLayers)
				{
					SyncIdeaLayersFromStandardInputs();
				}
			}
		}
	}

	public double DistEQMm
	{
		get
		{
			return _distEQMm;
		}
		set
		{
			if (Math.Abs(_distEQMm - value) > 1E-06)
			{
				_distEQMm = value;
				OnPropertyChanged("DistEQMm");
			}
		}
	}

	public BeamSpliceWeldMethod WeldMethod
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

	public string WeldRodGrade
	{
		get
		{
			return _weldRodGrade;
		}
		set
		{
			if (_weldRodGrade != value)
			{
				_weldRodGrade = value;
				OnPropertyChanged("WeldRodGrade");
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

	public event PropertyChangedEventHandler PropertyChanged;

	public BeamSplicePlateDesignInput()
	{
		UpdateBoltPositionsFromLayers();
	}

	public void UpdateBoltPositionsFromLayers()
	{
		List<BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T> list = BeamSpliceCalculator.uTRxRSlj9La(this);
		double d = Math.Atan(Math.Abs(BeamSlopePercent) / 100.0);
		double FQ1bPgwNqgU = BeamHeightMm / Math.Cos(d);
		List<double> list2 = ((list.Count > 0) ? (from r in list
			select r.YModel - FQ1bPgwNqgU / 2.0 into z
			orderby z descending
			select z).ToList() : BeamSpliceSpacingParser.dIixRhgjomo(BeamHeightMm, BeamSlopePercent, TopLayersStr, WebLayersStr, BottomLayersStr));
		if (list2.Count == 0)
		{
			BoltLayoutSummaryText = "Chưa có bu lông nào được định nghĩa.";
			BoltMinPlateHeightText = "";
			return;
		}
		_isUpdatingLayers = true;
		try
		{
			_boltRowCount = list2.Count;
			OnPropertyChanged("BoltRowCount");
			double num = FQ1bPgwNqgU / 2.0;
			double num2 = list2.First();
			list2.Last();
			if (!(num2 <= num))
			{
				_distBMm = num2 - num;
				OnPropertyChanged("DistBMm");
			}
			if (list2.Count > 1 && list2[1] < num)
			{
				_distCMm = Math.Max(20.0, num - BeamFlangeThicknessMm - list2[1]);
				OnPropertyChanged("DistCMm");
			}
			if (list2.Count > 2)
			{
				_distPMm = Math.Max(30.0, list2[1] - list2[2]);
				OnPropertyChanged("DistPMm");
				OnPropertyChanged("BoltPitchMm");
			}
		}
		finally
		{
			_isUpdatingLayers = false;
		}
		double num3 = list2.First();
		double num4 = list2.Last();
		double num5 = Math.Max(35.0, 1.5 * BoltDiameterMm);
		double num6 = num3 - num4 + 2.0 * num5;
		BoltLayoutSummaryText = $"{list2.Count} hàng ({list2.Count * 2} bu lông) | Z = [{string.Join(", ", list2.Select((double z) => $"{z:0}"))}] mm";
		string value = ((PlateHeightMm < num6) ? "CHƯA ĐỦ BẢO VỆ CỮ MÉP" : "ĐẠT");
		BoltMinPlateHeightText = $"Bản mã tối thiểu: Hmb ≥ {num6:0} mm (Hiện tại: {PlateHeightMm:0} mm — {value})";
		OnPropertyChanged("BoltLayoutSummaryText");
		OnPropertyChanged("BoltMinPlateHeightText");
	}

	public void SyncIdeaLayersFromStandardInputs(bool updatePlateHeight = false)
	{
		if (_isUpdatingLayers)
		{
			return;
		}
		_isUpdatingLayers = true;
		try
		{
			int num = Math.Max(2, _boltRowCount);
			double value = ((_distBMm <= 0.0) ? 70.0 : _distBMm);
			double value2 = ((_distCMm <= 0.0) ? 80.0 : _distCMm);
			double value3 = ((_distPMm <= 0.0) ? 110.0 : _distPMm);
			string bottomLayers = "";
			string topLayers;
			if (EndPlatePattern != BeamSpliceEndPlatePattern.Flush)
			{
				if (EndPlatePattern != BeamSpliceEndPlatePattern.ExtendedBothSides)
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
					if (num3 != 1)
					{
						topLayers = ((num3 == 2) ? $"-{value:0} {value2:0} {value3:0}" : $"-{value:0} {value2:0} {num3 - 1}*{value3:0}");
					}
					else
					{
						topLayers = $"-{value:0} {value2:0}";
					}
					bottomLayers = $"-{value:0}";
				}
			}
			else
			{
				topLayers = ((num == 2) ? $"{value2:0} {value3:0}" : $"{value2:0} {num - 1}*{value3:0}");
			}
			_topLayers = topLayers;
			_bottomLayers = bottomLayers;
			OnPropertyChanged("TopLayers");
			OnPropertyChanged("BottomLayers");
		}
		finally
		{
			_isUpdatingLayers = false;
		}
		UpdateBoltPositionsFromLayers();
		if (updatePlateHeight)
		{
			PlateHeightMm = AutoFitPlateHeight();
		}
	}

	public double AutoFitPlateHeight()
	{
		List<BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T> list = BeamSpliceCalculator.uTRxRSlj9La(this);
		double d = Math.Atan(Math.Abs(BeamSlopePercent) / 100.0);
		double num = BeamHeightMm / Math.Cos(d);
		double num2 = ((DistFMm <= 0.0) ? 50.0 : DistFMm);
		if (list == null || list.Count == 0)
		{
			return Math.Max(BeamHeightMm, Math.Ceiling((num + 2.0 * num2) / 10.0) * 10.0);
		}
		double val = list.Max((BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T r) => r.YModel);
		double num3 = list.Min((BeamSpliceCalculator.vnpOvObPaKptGIFg3d3T r) => r.YModel);
		double num4;
		if (EndPlatePattern == BeamSpliceEndPlatePattern.Flush)
		{
			num4 = num;
		}
		else if (EndPlatePattern != BeamSpliceEndPlatePattern.ExtendedBothSides)
		{
			double num5 = Math.Max(num, val) + num2;
			double num6 = ((num3 >= 0.0) ? 0.0 : (num3 - num2));
			num4 = num5 - num6;
		}
		else
		{
			double num7 = Math.Max(num, val) + num2;
			double num8 = Math.Min(0.0, num3) - num2;
			num4 = num7 - num8;
		}
		return Math.Max(Math.Ceiling(num4 / 10.0) * 10.0, Math.Ceiling(num / 10.0) * 10.0);
	}

	public double AutoFitPlateWidth()
	{
		double val = BeamFlangeWidthMm + 12.0;
		double val2 = BoltGaugeGMm + 2.0 * Math.Max(35.0, 1.5 * BoltDiameterMm);
		return Math.Ceiling(Math.Max(val, val2) / 10.0) * 10.0;
	}

	public void ApplyBoltPreset(BeamSpliceBoltLayoutPreset preset, bool autoFitHeight = true)
	{
		if (preset == null)
		{
			return;
		}
		_boltLayoutPresetKey = preset.Key;
		OnPropertyChanged("BoltLayoutPresetKey");
		if (!(preset.Key == "Custom"))
		{
			_isUpdatingLayers = true;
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
				_isUpdatingLayers = false;
			}
			UpdateBoltPositionsFromLayers();
			if (autoFitHeight)
			{
				PlateHeightMm = AutoFitPlateHeight();
			}
		}
	}

	private void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public void ApplyConnectionSettingsFrom(BeamSplicePlateDesignInput src)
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
			BoltLayoutPresetKey = src.BoltLayoutPresetKey;
			BoltRowCount = src.BoltRowCount;
			BoltGaugeGMm = src.BoltGaugeGMm;
			TopLayers = src.TopLayers;
			BottomLayers = src.BottomLayers;
			TopLayersStr = src.TopLayersStr;
			WebLayersStr = src.WebLayersStr;
			BottomLayersStr = src.BottomLayersStr;
			DistFMm = src.DistFMm;
			DistBMm = src.DistBMm;
			DistCMm = src.DistCMm;
			DistPMm = src.DistPMm;
			DistEQMm = src.DistEQMm;
			UpdateBoltPositionsFromLayers();
			WeldMethod = src.WeldMethod;
			WeldRodGrade = src.WeldRodGrade;
			WeldFwunMpa = src.WeldFwunMpa;
			WeldFwfMpa = src.WeldFwfMpa;
			WeldFwsMpa = src.WeldFwsMpa;
			WeldFlangeLegHwfMm = src.WeldFlangeLegHwfMm;
			WeldWebLegHwwMm = src.WeldWebLegHwwMm;
		}
	}

	public BeamSplicePlateDesignInput Clone()
	{
		BeamSplicePlateDesignInput beamSplicePlateDesignInput = new BeamSplicePlateDesignInput
		{
			ConnectionId = ConnectionId,
			BeamName = BeamName,
			Story = Story,
			Location = Location,
			BeamHeightMm = BeamHeightMm,
			BeamFlangeWidthMm = BeamFlangeWidthMm,
			BeamWebThicknessMm = BeamWebThicknessMm,
			BeamFlangeThicknessMm = BeamFlangeThicknessMm,
			BeamRootRadiusMm = BeamRootRadiusMm,
			BeamSlopePercent = BeamSlopePercent
		};
		beamSplicePlateDesignInput.ApplyConnectionSettingsFrom(this);
		foreach (BeamSpliceForceCombo combo in Combos)
		{
			beamSplicePlateDesignInput.Combos.Add(combo.Clone());
		}
		return beamSplicePlateDesignInput;
	}

	internal static bool yOPBGd6lKmCmJrHXuOmT()
	{
		return ImOtST6laPhSlqQgRhvu == null;
	}
}
