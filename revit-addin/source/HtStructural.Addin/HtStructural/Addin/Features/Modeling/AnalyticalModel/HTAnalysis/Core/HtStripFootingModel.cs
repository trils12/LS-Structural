using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtStripFootingModel : INotifyPropertyChanged
{
	private bool _isCentric = true;

	private string _boundarySide = "None";

	private double _beamWidth = 0.3;

	private double _beamHeight = 0.7;

	private double _flangeWidth = 1.2;

	private double _wingLeft = -1.0;

	private double _wingRight = -1.0;

	private double _flangeThickness = 0.3;

	private double _settlementGeoMm;

	private bool _isConverged;

	private int _iterationCount;

	private double _convergenceError;

	private string? _direction;

	private double _asFlange;

	private double _mLeft;

	private double _mMid;

	private double _mRight;

	private double _vMax;

	private double _pMax;

	private double _pMin;

	private double _pAvg;

	private string _governingCombo = "-";

	private double _settlementMm;

	private static object GDJyHM64qJU3gjIvLb1B;

	public int Id { get; set; }

	public string Name { get; set; } = "MB1";

	public string AxisName { get; set; } = "";

	public int StartColumnId { get; set; }

	public int EndColumnId { get; set; }

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public bool IsCentric
	{
		get
		{
			return _isCentric;
		}
		set
		{
			if (_isCentric != value)
			{
				_isCentric = value;
				SlabBoundary?.Clear();
				ResetWingsToDefault();
				OnPropertyChanged("IsCentric");
				OnPropertyChanged("EccentricityDisplay");
			}
		}
	}

	public string EccentricityDisplay
	{
		get
		{
			if (IsCentric)
			{
				return "Dung tam (Chu T)";
			}
			return "Lech tam (Chu L)";
		}
	}

	public string BoundarySide
	{
		get
		{
			return _boundarySide;
		}
		set
		{
			string text = value ?? "None";
			if (_boundarySide != text)
			{
				_boundarySide = text;
				SlabBoundary?.Clear();
				ResetWingsToDefault();
				OnPropertyChanged("BoundarySide");
			}
		}
	}

	public double OverhangStart { get; set; }

	public double OverhangEnd { get; set; }

	public double BeamWidth
	{
		get
		{
			return _beamWidth;
		}
		set
		{
			if (Math.Abs(_beamWidth - value) > 0.0001)
			{
				_beamWidth = Math.Max(0.1, value);
				SlabBoundary?.Clear();
				OnPropertyChanged("BeamWidth");
				OnPropertyChanged("BeamB");
				OnPropertyChanged("BeamWidthB");
				OnPropertyChanged("BeamWidthText");
				OnPropertyChanged("WingWidth");
				OnPropertyChanged("BeamSectionDisplay");
			}
		}
	}

	public double BeamHeight
	{
		get
		{
			return _beamHeight;
		}
		set
		{
			if (Math.Abs(_beamHeight - value) > 0.0001)
			{
				_beamHeight = Math.Max(0.1, value);
				OnPropertyChanged("BeamHeight");
				OnPropertyChanged("BeamH");
				OnPropertyChanged("BeamHeightH");
				OnPropertyChanged("BeamHeightText");
				OnPropertyChanged("BeamSectionDisplay");
			}
		}
	}

	public double FlangeWidth
	{
		get
		{
			return _flangeWidth;
		}
		set
		{
			if (Math.Abs(_flangeWidth - value) > 0.0001)
			{
				_flangeWidth = Math.Max(0.1, value);
				SlabBoundary?.Clear();
				if (_wingLeft >= 0.0 || !(_wingRight < 0.0))
				{
					double num = Math.Max(0.01, WingLeft + WingRight);
					double num2 = _flangeWidth / num;
					_wingLeft = Math.Round(WingLeft * num2, 3);
					_wingRight = Math.Round(_flangeWidth - _wingLeft, 3);
				}
				else
				{
					ComputeDefaultWings(out _wingLeft, out _wingRight);
				}
				OnPropertyChanged("FlangeWidth");
				OnPropertyChanged("FlangeB");
				OnPropertyChanged("WingWidth");
				OnPropertyChanged("WingLeft");
				OnPropertyChanged("WingRight");
				OnPropertyChanged("WingLeftDisplay");
				OnPropertyChanged("WingRightDisplay");
			}
		}
	}

	public double WingLeft
	{
		get
		{
			if (_wingLeft >= 0.0)
			{
				return _wingLeft;
			}
			ComputeDefaultWings(out var wl, out var _);
			return wl;
		}
		set
		{
			_wingLeft = Math.Max(0.0, value);
			_flangeWidth = _wingLeft + WingRight;
			SlabBoundary?.Clear();
			OnPropertyChanged("WingLeft");
			OnPropertyChanged("FlangeWidth");
			OnPropertyChanged("FlangeB");
			OnPropertyChanged("WingWidth");
			OnPropertyChanged("WingLeftDisplay");
			OnPropertyChanged("WingRightDisplay");
		}
	}

	public double WingRight
	{
		get
		{
			if (_wingRight >= 0.0)
			{
				return _wingRight;
			}
			ComputeDefaultWings(out var _, out var wr);
			return wr;
		}
		set
		{
			_wingRight = Math.Max(0.0, value);
			_flangeWidth = WingLeft + _wingRight;
			SlabBoundary?.Clear();
			OnPropertyChanged("WingRight");
			OnPropertyChanged("FlangeWidth");
			OnPropertyChanged("FlangeB");
			OnPropertyChanged("WingWidth");
			OnPropertyChanged("WingLeftDisplay");
			OnPropertyChanged("WingRightDisplay");
		}
	}

	public double WingLeftM
	{
		get
		{
			return WingLeft;
		}
		set
		{
			WingLeft = value;
		}
	}

	public double WingRightM
	{
		get
		{
			return WingRight;
		}
		set
		{
			WingRight = value;
		}
	}

	public string WingLeftDisplay => $"{WingLeft * 1000.0:F0} mm";

	public string WingRightDisplay => $"{WingRight * 1000.0:F0} mm";

	public double FlangeThickness
	{
		get
		{
			return _flangeThickness;
		}
		set
		{
			if (Math.Abs(_flangeThickness - value) > 0.0001)
			{
				_flangeThickness = Math.Max(0.05, value);
				OnPropertyChanged("FlangeThickness");
				OnPropertyChanged("FlangeT");
				OnPropertyChanged("FlangeThicknessText");
				OnPropertyChanged("FlangeDimensionsDisplay");
			}
		}
	}

	public string BeamWidthText
	{
		get
		{
			return BeamWidth.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result > 0.0)
			{
				BeamWidth = result;
			}
		}
	}

	public string BeamHeightText
	{
		get
		{
			return BeamHeight.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && !(result <= 0.0))
			{
				BeamHeight = result;
			}
		}
	}

	public string FlangeWidthText
	{
		get
		{
			return FlangeWidth.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result > 0.0)
			{
				FlangeWidth = result;
			}
		}
	}

	public string WingLeftText
	{
		get
		{
			return WingLeft.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result >= 0.0)
			{
				WingLeft = result;
			}
		}
	}

	public string WingRightText
	{
		get
		{
			return WingRight.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result >= 0.0)
			{
				WingRight = result;
			}
		}
	}

	public string FlangeThicknessText
	{
		get
		{
			return FlangeThickness.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && !(result <= 0.0))
			{
				FlangeThickness = result;
			}
		}
	}

	public double SoilModulusCz { get; set; } = 30000.0;

	public double SoilCapacityRtc { get; set; } = 180.0;

	public string ConcreteGrade { get; set; } = "B25";

	public double SoilE0 { get; set; } = 20.0;

	public double SoilNu { get; set; } = 0.28;

	public double SoilGamma { get; set; } = 18.5;

	public double SoilPhi { get; set; } = 30.0;

	public double SoilCohesion { get; set; }

	public string SoilE0Text
	{
		get
		{
			return SoilE0.ToString("F1", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result > 0.0)
			{
				SoilE0 = result;
			}
		}
	}

	public string SoilNuText
	{
		get
		{
			return SoilNu.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result >= 0.0 && result < 0.5)
			{
				SoilNu = result;
			}
		}
	}

	public string SoilGammaText
	{
		get
		{
			return SoilGamma.ToString("F1", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && !(result <= 0.0))
			{
				SoilGamma = result;
			}
		}
	}

	public string SoilCzText
	{
		get
		{
			return SoilModulusCz.ToString("F0", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result > 0.0)
			{
				SoilModulusCz = result;
				SoilCz = result;
			}
		}
	}

	public string SoilRtcText
	{
		get
		{
			return SoilCapacityRtc.ToString("F0", CultureInfo.InvariantCulture);
		}
		set
		{
			if (TryParseInvariant(value, out var result) && result > 0.0)
			{
				SoilCapacityRtc = result;
				Rtc = result;
			}
		}
	}

	public double SettlementGeoMm
	{
		get
		{
			return _settlementGeoMm;
		}
		set
		{
			_settlementGeoMm = value;
			OnPropertyChanged("SettlementGeoMm");
		}
	}

	public bool IsConverged
	{
		get
		{
			return _isConverged;
		}
		set
		{
			_isConverged = value;
			OnPropertyChanged("IsConverged");
		}
	}

	public int IterationCount
	{
		get
		{
			return _iterationCount;
		}
		set
		{
			_iterationCount = value;
			OnPropertyChanged("IterationCount");
		}
	}

	public double ConvergenceError
	{
		get
		{
			return _convergenceError;
		}
		set
		{
			_convergenceError = value;
			OnPropertyChanged("ConvergenceError");
		}
	}

	public string ConvergenceDisplay
	{
		get
		{
			if (IsConverged)
			{
				return $"Hoi tu ({IterationCount} buoc, e={ConvergenceError:F1}%)";
			}
			if (IterationCount > 0)
			{
				return $"Chua ({IterationCount} buoc, e={ConvergenceError:F1}%)";
			}
			return "-";
		}
	}

	public string Direction
	{
		get
		{
			string text = _direction;
			if (text == null)
			{
				if (Math.Abs(Y2 - Y1) >= Math.Abs(X2 - X1))
				{
					return "Y";
				}
				text = "X";
			}
			return text;
		}
		set
		{
			_direction = value;
			OnPropertyChanged("Direction");
		}
	}

	public double Length => Math.Sqrt((X2 - X1) * (X2 - X1) + (Y2 - Y1) * (Y2 - Y1));

	public double WingWidth => Math.Max(0.05, (FlangeWidth - BeamWidth) / 2.0);

	public double BeamB
	{
		get
		{
			return BeamWidth;
		}
		set
		{
			BeamWidth = value;
			OnPropertyChanged("BeamB");
			OnPropertyChanged("WingWidth");
		}
	}

	public double BeamH
	{
		get
		{
			return BeamHeight;
		}
		set
		{
			BeamHeight = value;
			OnPropertyChanged("BeamH");
		}
	}

	public double FlangeB
	{
		get
		{
			return FlangeWidth;
		}
		set
		{
			FlangeWidth = value;
			OnPropertyChanged("FlangeB");
			OnPropertyChanged("WingWidth");
		}
	}

	public double FlangeT
	{
		get
		{
			return FlangeThickness;
		}
		set
		{
			FlangeThickness = value;
			OnPropertyChanged("FlangeT");
		}
	}

	public double BeamWidthB
	{
		get
		{
			return BeamWidth;
		}
		set
		{
			BeamWidth = value;
		}
	}

	public double BeamHeightH
	{
		get
		{
			return BeamHeight;
		}
		set
		{
			BeamHeight = value;
		}
	}

	public double FlangeWidthB
	{
		get
		{
			return FlangeWidth;
		}
		set
		{
			FlangeWidth = value;
		}
	}

	public double SoilCz
	{
		get
		{
			return SoilModulusCz;
		}
		set
		{
			SoilModulusCz = value;
			OnPropertyChanged("SoilCz");
		}
	}

	public double Rtc
	{
		get
		{
			return SoilCapacityRtc;
		}
		set
		{
			SoilCapacityRtc = value;
			OnPropertyChanged("Rtc");
		}
	}

	public double Ratio
	{
		get
		{
			if (!(SoilCapacityRtc <= 0.0))
			{
				return PMax / (1.2 * SoilCapacityRtc);
			}
			return 0.0;
		}
	}

	public double MomentSpan
	{
		get
		{
			return MMid;
		}
		set
		{
			MMid = value;
			OnPropertyChanged("MomentSpan");
		}
	}

	public double MomentSupport => Math.Max(Math.Abs(MLeft), Math.Abs(MRight));

	public double AsTopLeft { get; set; }

	public double AsTopMid { get; set; }

	public double AsTopRight { get; set; }

	public double AsBotLeft { get; set; }

	public double AsBotMid { get; set; }

	public double AsBotRight { get; set; }

	public string RebarTopLeft { get; set; } = string.Empty;

	public string RebarTopMid { get; set; } = string.Empty;

	public string RebarTopRight { get; set; } = string.Empty;

	public string RebarBottomLeft { get; set; } = string.Empty;

	public string RebarBottomMid { get; set; } = string.Empty;

	public string RebarBottomRight { get; set; } = string.Empty;

	public string RebarStirrup { get; set; } = string.Empty;

	public string RebarStirrupLeft { get; set; } = string.Empty;

	public string RebarStirrupMid { get; set; } = string.Empty;

	public string RebarStirrupRight { get; set; } = string.Empty;

	public double FlangeM { get; set; }

	public string RebarFlangeChosen { get; set; } = string.Empty;

	public double AsSpanBottom
	{
		get
		{
			if (!(AsBotMid <= 0.0))
			{
				return AsBotMid;
			}
			if (MomentSpan <= 0.0)
			{
				return 0.0;
			}
			return MomentSpan * 1000000.0 / (328.5 * Math.Max(0.1, BeamHeight - 0.05) * 1000.0) / 100.0;
		}
	}

	public double AsSupportTop
	{
		get
		{
			if (!(Math.Max(AsTopLeft, AsTopRight) <= 0.0))
			{
				return Math.Max(AsTopLeft, AsTopRight);
			}
			if (MomentSupport > 0.0)
			{
				return MomentSupport * 1000000.0 / (328.5 * Math.Max(0.1, BeamHeight - 0.05) * 1000.0) / 100.0;
			}
			return 0.0;
		}
	}

	public double AsFlange
	{
		get
		{
			if (!(_asFlange <= 0.0))
			{
				return _asFlange;
			}
			if (PMax > 0.0)
			{
				return PMax * Math.Pow(Math.Max(0.1, (FlangeWidth - BeamWidth) / 2.0), 2.0) / 2.0 * 1000000.0 / (328.5 * Math.Max(0.05, FlangeThickness - 0.035) * 1000.0) / 100.0;
			}
			return 0.0;
		}
		set
		{
			_asFlange = value;
			OnPropertyChanged("AsFlange");
			OnPropertyChanged("RebarFlangeDesc");
		}
	}

	public string RebarBottomDesc
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarBottomMid))
			{
				return RebarBottomMid;
			}
			if (AsSpanBottom > 0.0)
			{
				return $"{AsSpanBottom:F1} cm²";
			}
			return "-";
		}
	}

	public string RebarTopDesc
	{
		get
		{
			if (string.IsNullOrEmpty(RebarTopLeft))
			{
				if (!(AsSupportTop <= 0.0))
				{
					return $"{AsSupportTop:F1} cm²";
				}
				return "-";
			}
			return RebarTopLeft + " / " + RebarTopRight;
		}
	}

	public string RebarFlangeDesc
	{
		get
		{
			if (string.IsNullOrEmpty(RebarFlangeChosen))
			{
				if (!(AsFlange <= 0.0))
				{
					return $"{AsFlange:F1} cm²";
				}
				return "-";
			}
			return RebarFlangeChosen;
		}
	}

	public string RebarSummaryDisplay
	{
		get
		{
			if (string.IsNullOrEmpty(RebarTopLeft))
			{
				return "Chưa tính thép";
			}
			return $"Gối T: {RebarTopLeft} | Nhịp: {RebarBottomMid} | Gối P: {RebarTopRight} | Đai: {RebarStirrup}";
		}
	}

	public bool IsManualOverride { get; set; }

	public string BeamSectionDisplay => $"{BeamWidth * 1000.0:F0}x{BeamHeight * 1000.0:F0}";

	public string SelectedSection
	{
		get
		{
			return BeamSectionDisplay;
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			string text = value.Trim();
			char[] separator = new char[4] { 'x', 'X', '*', ' ' };
			string[] array = text.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2 && TryParseInvariant(array[0], out var result) && TryParseInvariant(array[1], out var result2))
			{
				if (result > 10.0)
				{
					result /= 1000.0;
				}
				if (result2 > 10.0)
				{
					result2 /= 1000.0;
				}
				BeamWidth = result;
				BeamHeight = result2;
				OnPropertyChanged("SelectedSection");
				OnPropertyChanged("BeamWidthText");
				OnPropertyChanged("BeamHeightText");
				OnPropertyChanged("BeamSectionDisplay");
			}
		}
	}

	public string FlangeDimensionsDisplay => $"{FlangeWidth * 1000.0:F0}x{FlangeThickness * 1000.0:F0}";

	public string WingWidthDisplay => $"{WingWidth * 1000.0:F0} mm";

	public string RebarStirrupDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarStirrupLeft))
			{
				return $"{RebarStirrupLeft} / {RebarStirrupMid} / {RebarStirrupRight}";
			}
			if (!string.IsNullOrEmpty(RebarStirrup))
			{
				return RebarStirrup;
			}
			return "-";
		}
	}

	public double MLeft
	{
		get
		{
			return _mLeft;
		}
		set
		{
			_mLeft = value;
			OnPropertyChanged("MLeft");
		}
	}

	public double MMid
	{
		get
		{
			return _mMid;
		}
		set
		{
			_mMid = value;
			OnPropertyChanged("MMid");
		}
	}

	public double MRight
	{
		get
		{
			return _mRight;
		}
		set
		{
			_mRight = value;
			OnPropertyChanged("MRight");
		}
	}

	public double VMax
	{
		get
		{
			return _vMax;
		}
		set
		{
			_vMax = value;
			OnPropertyChanged("VMax");
		}
	}

	public double PMax
	{
		get
		{
			return _pMax;
		}
		set
		{
			_pMax = value;
			OnPropertyChanged("PMax");
		}
	}

	public double PMin
	{
		get
		{
			return _pMin;
		}
		set
		{
			_pMin = value;
			OnPropertyChanged("PMin");
		}
	}

	public double PAvg
	{
		get
		{
			return _pAvg;
		}
		set
		{
			_pAvg = value;
			OnPropertyChanged("PAvg");
		}
	}

	public string GoverningCombo
	{
		get
		{
			return _governingCombo;
		}
		set
		{
			_governingCombo = value;
			OnPropertyChanged("GoverningCombo");
		}
	}

	public string Status
	{
		get
		{
			if (!(PMax <= 1.2 * SoilCapacityRtc))
			{
				return "VUOT QUA RTC";
			}
			if (!(PMin >= 0.0))
			{
				return "TACH MAT NEN";
			}
			return "DAT";
		}
	}

	public List<HtStationForce> Stations { get; set; } = new List<HtStationForce>();

	public List<HtVec> SlabBoundary { get; set; } = new List<HtVec>();

	public Dictionary<string, (double MMid, double MLeft, double MRight, double VMax, double PAvg, double PMax, double PMin, double Uz)> ComboResults { get; } = new Dictionary<string, (double, double, double, double, double, double, double, double)>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, List<HtStationForce>> ComboStations { get; } = new Dictionary<string, List<HtStationForce>>(StringComparer.OrdinalIgnoreCase);

	public List<HtStationForce>? EnvelopeStations { get; set; }

	public double MaxEnvelopeMMid { get; set; }

	public double MaxEnvelopeMLeft { get; set; }

	public double MaxEnvelopeMRight { get; set; }

	public double MaxEnvelopeVMax { get; set; }

	public double MaxEnvelopePMax { get; set; }

	public double MaxEnvelopePMin { get; set; }

	public double MaxEnvelopePAvg { get; set; }

	public string MaxGoverningCombo { get; set; } = "-";

	public double SettlementMm
	{
		get
		{
			return _settlementMm;
		}
		set
		{
			_settlementMm = value;
			OnPropertyChanged("SettlementMm");
		}
	}

	public double MaxEnvelopeSettlementMm { get; set; }

	public event PropertyChangedEventHandler? PropertyChanged;

	public void ComputeDefaultWings(out double wl, out double wr)
	{
		double num = Math.Max(0.05, BeamWidth * 0.5);
		double num2 = Math.Max(BeamWidth, _flangeWidth);
		if (IsCentric)
		{
			wl = num2 * 0.5;
			wr = num2 * 0.5;
		}
		else if (!(BoundarySide == "Top") && !(BoundarySide == "Left"))
		{
			if (BoundarySide == "Bottom" || BoundarySide == "Right")
			{
				wl = Math.Max(num, num2 - num);
				wr = num;
			}
			else
			{
				wl = num;
				wr = Math.Max(num, num2 - num);
			}
		}
		else
		{
			wl = num;
			wr = Math.Max(num, num2 - num);
		}
	}

	public void ResetWingsToDefault()
	{
		ComputeDefaultWings(out var wl, out var wr);
		_wingLeft = wl;
		_wingRight = wr;
		_flangeWidth = _wingLeft + _wingRight;
		SlabBoundary?.Clear();
		OnPropertyChanged("WingLeft");
		OnPropertyChanged("WingRight");
		OnPropertyChanged("FlangeWidth");
		OnPropertyChanged("FlangeB");
		OnPropertyChanged("WingWidth");
		OnPropertyChanged("WingLeftDisplay");
		OnPropertyChanged("WingRightDisplay");
	}

	public void FlipWings()
	{
		double wingLeft = WingLeft;
		double wingRight = WingRight;
		_wingLeft = wingRight;
		_wingRight = wingLeft;
		_flangeWidth = _wingLeft + _wingRight;
		SlabBoundary?.Clear();
		OnPropertyChanged("WingLeft");
		OnPropertyChanged("WingRight");
		OnPropertyChanged("WingLeftText");
		OnPropertyChanged("WingRightText");
		OnPropertyChanged("FlangeWidth");
		OnPropertyChanged("FlangeB");
		OnPropertyChanged("WingWidth");
		OnPropertyChanged("WingLeftDisplay");
		OnPropertyChanged("WingRightDisplay");
	}

	public static bool TryParseInvariant(string? input, out double result)
	{
		result = 0.0;
		if (!string.IsNullOrWhiteSpace(input))
		{
			return double.TryParse(input.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		}
		return false;
	}

	public void NotifyForcesUpdated()
	{
		OnPropertyChanged("MLeft");
		OnPropertyChanged("MMid");
		OnPropertyChanged("MRight");
		OnPropertyChanged("VMax");
		OnPropertyChanged("PMax");
		OnPropertyChanged("PMin");
		OnPropertyChanged("PAvg");
		OnPropertyChanged("Ratio");
		OnPropertyChanged("Status");
		OnPropertyChanged("SettlementMm");
		OnPropertyChanged("SettlementGeoMm");
		OnPropertyChanged("IsConverged");
		OnPropertyChanged("IterationCount");
		OnPropertyChanged("ConvergenceError");
		OnPropertyChanged("ConvergenceDisplay");
		OnPropertyChanged("GoverningCombo");
		OnPropertyChanged("MomentSpan");
		OnPropertyChanged("MomentSupport");
		OnPropertyChanged("AsSpanBottom");
		OnPropertyChanged("AsSupportTop");
		OnPropertyChanged("AsFlange");
		OnPropertyChanged("RebarBottomDesc");
		OnPropertyChanged("RebarTopDesc");
		OnPropertyChanged("RebarFlangeDesc");
		OnPropertyChanged("RebarSummaryDisplay");
	}

	public void CalculatePointForces(double s, double w, double len, double ux, double uy, double nx, double ny, out double mxx, out double myy, out double mxy, out double uz)
	{
		double num = Math.Max(0.1, FlangeWidth * 0.5);
		double num2 = Math.Min(1.0, Math.Abs(w) / num);
		double num3;
		if (SettlementMm <= 0.001)
		{
			if (SoilModulusCz <= 0.0)
			{
				num3 = 2.5;
			}
			else
			{
				num3 = ((PAvg <= 0.0) ? 2.5 : (PAvg / SoilModulusCz * 1000.0));
			}
		}
		else
		{
			num3 = SettlementMm;
		}
		if (!(num3 > 0.001))
		{
			num3 = 2.5;
		}
		double num4 = ((len <= 0.01) ? 0.5 : Math.Max(0.0, Math.Min(1.0, s / len)));
		double num5 = 1.0 + 0.15 * Math.Sin(num4 * Math.PI);
		uz = num3 * num5 * (1.0 - 0.1 * num2);
		double num6;
		if (SoilModulusCz <= 0.0)
		{
			if (PAvg <= 0.0)
			{
				num6 = ((!(PMax <= 0.0)) ? (PMax * 0.8) : 100.0);
			}
			else
			{
				num6 = PAvg;
			}
		}
		else
		{
			num6 = uz / 1000.0 * SoilModulusCz;
		}
		if (!(num6 > 1.0))
		{
			num6 = 100.0;
		}
		double num7 = 0.0;
		if (Stations == null || Stations.Count < 2)
		{
			if (s < 0.0 || !(s <= len) || !(len > 0.01))
			{
				if (s >= 0.0)
				{
					double num8 = Math.Max(len + 0.1, len + num);
					double num9 = Math.Max(0.0, (num8 - s) / Math.Max(0.01, num8 - len));
					num7 = MRight * num9 * num9;
				}
				else
				{
					double num10 = Math.Min(-0.1, 0.0 - num);
					double num11 = Math.Max(0.0, (s - num10) / Math.Max(0.01, 0.0 - num10));
					num7 = MLeft * num11 * num11;
				}
			}
			else
			{
				double num12 = s / len;
				num7 = (1.0 - num12) * (1.0 - 2.0 * num12) * MLeft + 4.0 * num12 * (1.0 - num12) * MMid + num12 * (2.0 * num12 - 1.0) * MRight;
			}
		}
		else
		{
			int num13 = -1;
			for (int i = 0; i < Stations.Count - 1; i++)
			{
				if (s >= Stations[i].X - 0.0001 && s <= Stations[i + 1].X + 0.0001)
				{
					num13 = i;
					break;
				}
			}
			if (num13 < 0)
			{
				if (s >= Stations[0].X)
				{
					double x = Stations[Stations.Count - 1].X;
					double num14 = Math.Max(x + 0.1, x + num);
					double num15 = Math.Max(0.0, (num14 - s) / Math.Max(0.01, num14 - x));
					num7 = Stations[Stations.Count - 1].M * num15 * num15;
				}
				else
				{
					double num16 = Math.Min(-0.1, 0.0 - num);
					double num17 = Math.Max(0.0, (s - num16) / Math.Max(0.01, 0.0 - num16));
					num7 = Stations[0].M * num17 * num17;
				}
			}
			else
			{
				double num18 = Stations[num13 + 1].X - Stations[num13].X;
				double num19 = ((!(num18 <= 1E-05)) ? ((s - Stations[num13].X) / num18) : 0.0);
				num7 = Stations[num13].M + num19 * (Stations[num13 + 1].M - Stations[num13].M);
			}
		}
		if (!(Math.Abs(num7) >= 0.001) && Math.Abs(MMid) > 0.001)
		{
			num7 = MMid;
		}
		double num20 = Math.Max(0.5, FlangeWidth);
		double num21 = num7 / num20 * (1.0 - 0.25 * num2 * num2);
		double num22 = ((BeamWidth <= 0.0) ? 0.3 : BeamWidth) * 0.5;
		double num23 = Math.Abs(w);
		double num24 = ((num23 < num22) ? Math.Max(0.0, num - num22) : Math.Max(0.0, num - num23));
		double num25 = num6 * num24 * num24 / 2.0;
		mxx = num21 * (ux * ux) + num25 * (nx * nx);
		myy = num21 * (uy * uy) + num25 * (ny * ny);
		mxy = (num21 - num25) * (ux * uy);
	}

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool pDKEIE64g2HbvU6E1UMF()
	{
		return GDJyHM64qJU3gjIvLb1B == null;
	}
}
