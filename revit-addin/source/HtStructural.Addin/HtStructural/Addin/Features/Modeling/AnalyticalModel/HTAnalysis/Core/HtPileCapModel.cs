using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtPileCapModel : INotifyPropertyChanged
{
	private double _angleDeg;

	private string _capShapeType = "Chamfered";

	private bool _isAlignWithBeamEdge = true;

	private double _beamWidthForAlign = 0.3;

	private bool _isFlippedX;

	private bool _isFlippedY;

	private double _columnCenterX;

	private double _columnCenterY;

	private string _presetType = string.Empty;

	private string _eccentricityType = "Centric";

	private double _eccentricityX;

	private double _eccentricityY;

	private double _edgeDistanceC0 = 0.25;

	private double _pileSpacing = 0.9;

	private double _pileDiameter = 0.3;

	private string _pileShape = "Round";

	private double _pileKz = 25000.0;

	private double _pileRallow = 400.0;

	private double _mxx;

	private double _myy;

	private double _asBotX;

	private double _asTopX;

	private double _asBotY;

	private double _asTopY;

	private double _asX;

	private double _asY;

	private double _settlementMm;

	internal static object OTe2c564yhixtr0FY4tg;

	public int Id { get; set; }

	public string Name { get; set; } = "DC1";

	public int ColumnId { get; set; }

	public string ColumnName { get; set; } = "";

	public double Cx { get; set; }

	public double Cy { get; set; }

	public double Width { get; set; } = 1.2;

	public double Length { get; set; } = 1.2;

	public double Thickness { get; set; } = 0.7;

	public double AngleDeg
	{
		get
		{
			return _angleDeg;
		}
		set
		{
			if (Math.Abs(_angleDeg - value) > 0.0001)
			{
				_angleDeg = value;
				OnPropertyChanged("AngleDeg");
				RecomputeGeometry();
			}
		}
	}

	public string CapShapeType
	{
		get
		{
			return _capShapeType;
		}
		set
		{
			if (_capShapeType != value)
			{
				_capShapeType = value ?? "Chamfered";
				OnPropertyChanged("CapShapeType");
				RecomputeGeometry();
			}
		}
	}

	public bool IsAlignWithBeamEdge
	{
		get
		{
			return _isAlignWithBeamEdge;
		}
		set
		{
			if (_isAlignWithBeamEdge != value)
			{
				_isAlignWithBeamEdge = value;
				OnPropertyChanged("IsAlignWithBeamEdge");
				ApplyEccentricityPreset();
				RecomputeGeometry();
			}
		}
	}

	public double BeamWidthForAlign
	{
		get
		{
			return _beamWidthForAlign;
		}
		set
		{
			if (Math.Abs(_beamWidthForAlign - value) > 0.0001)
			{
				_beamWidthForAlign = value;
				OnPropertyChanged("BeamWidthForAlign");
				if (IsAlignWithBeamEdge)
				{
					ApplyEccentricityPreset();
					RecomputeGeometry();
				}
			}
		}
	}

	public bool IsFlippedX
	{
		get
		{
			return _isFlippedX;
		}
		set
		{
			if (_isFlippedX != value)
			{
				_isFlippedX = value;
				OnPropertyChanged("IsFlippedX");
				RecomputeGeometry();
			}
		}
	}

	public bool IsFlippedY
	{
		get
		{
			return _isFlippedY;
		}
		set
		{
			if (_isFlippedY != value)
			{
				_isFlippedY = value;
				OnPropertyChanged("IsFlippedY");
				RecomputeGeometry();
			}
		}
	}

	public string ConcreteGrade { get; set; } = "B25";

	public double ColumnCenterX
	{
		get
		{
			return _columnCenterX;
		}
		set
		{
			if (Math.Abs(_columnCenterX - value) > 0.0001)
			{
				_columnCenterX = value;
				OnPropertyChanged("ColumnCenterX");
				RecomputeGeometry();
			}
		}
	}

	public double ColumnCenterY
	{
		get
		{
			return _columnCenterY;
		}
		set
		{
			if (Math.Abs(_columnCenterY - value) > 0.0001)
			{
				_columnCenterY = value;
				OnPropertyChanged("ColumnCenterY");
				RecomputeGeometry();
			}
		}
	}

	public double ColumnWidth { get; set; } = 0.22;

	public double ColumnHeight { get; set; } = 0.35;

	public string PresetType
	{
		get
		{
			return _presetType;
		}
		set
		{
			if (_presetType != value)
			{
				_presetType = value ?? "1P";
				OnPropertyChanged("PresetType");
				RecomputeGeometry();
			}
		}
	}

	public string EccentricityType
	{
		get
		{
			return _eccentricityType;
		}
		set
		{
			if (_eccentricityType != value)
			{
				_eccentricityType = value ?? "Centric";
				OnPropertyChanged("EccentricityType");
				ApplyEccentricityPreset();
				RecomputeGeometry();
			}
		}
	}

	public double EccentricityX
	{
		get
		{
			return _eccentricityX;
		}
		set
		{
			if (Math.Abs(_eccentricityX - value) > 0.0001)
			{
				_eccentricityX = value;
				OnPropertyChanged("EccentricityX");
				RecomputeGeometry();
			}
		}
	}

	public double EccentricityY
	{
		get
		{
			return _eccentricityY;
		}
		set
		{
			if (Math.Abs(_eccentricityY - value) > 0.0001)
			{
				_eccentricityY = value;
				OnPropertyChanged("EccentricityY");
				RecomputeGeometry();
			}
		}
	}

	public double EdgeDistanceC0
	{
		get
		{
			return _edgeDistanceC0;
		}
		set
		{
			if (Math.Abs(_edgeDistanceC0 - value) > 0.0001)
			{
				_edgeDistanceC0 = value;
				OnPropertyChanged("EdgeDistanceC0");
				RecomputeGeometry();
			}
		}
	}

	public double PileSpacing
	{
		get
		{
			return _pileSpacing;
		}
		set
		{
			if (Math.Abs(_pileSpacing - value) > 0.0001)
			{
				_pileSpacing = value;
				OnPropertyChanged("PileSpacing");
				RecomputeGeometry();
			}
		}
	}

	public double PileDiameter
	{
		get
		{
			return _pileDiameter;
		}
		set
		{
			if (Math.Abs(_pileDiameter - value) > 0.0001)
			{
				_pileDiameter = value;
				OnPropertyChanged("PileDiameter");
				RecomputeGeometry();
			}
		}
	}

	public string PileShape
	{
		get
		{
			return _pileShape;
		}
		set
		{
			if (_pileShape != value)
			{
				_pileShape = value ?? "Round";
				OnPropertyChanged("PileShape");
			}
		}
	}

	public double PileKz
	{
		get
		{
			return _pileKz;
		}
		set
		{
			if (_pileKz != value)
			{
				_pileKz = value;
				OnPropertyChanged("PileKz");
			}
		}
	}

	public double PileRallow
	{
		get
		{
			return _pileRallow;
		}
		set
		{
			if (_pileRallow != value)
			{
				_pileRallow = value;
				OnPropertyChanged("PileRallow");
			}
		}
	}

	public ObservableCollection<HtPileModel> Piles { get; } = new ObservableCollection<HtPileModel>();

	public double LengthX
	{
		get
		{
			return Length;
		}
		set
		{
			Length = value;
			OnPropertyChanged("LengthX");
		}
	}

	public double LengthY
	{
		get
		{
			return Width;
		}
		set
		{
			Width = value;
			OnPropertyChanged("LengthY");
		}
	}

	public double ThicknessH
	{
		get
		{
			return Thickness;
		}
		set
		{
			Thickness = value;
			OnPropertyChanged("ThicknessH");
		}
	}

	public int PileCount => Piles.Count;

	public double MaxRatio
	{
		get
		{
			if (Piles.Count > 0)
			{
				return Piles.Max((HtPileModel p) => p.Ratio);
			}
			return 0.0;
		}
	}

	public double MomentMx
	{
		get
		{
			return Mxx;
		}
		set
		{
			Mxx = value;
			OnPropertyChanged("MomentMx");
		}
	}

	public double MomentMy
	{
		get
		{
			return Myy;
		}
		set
		{
			Myy = value;
			OnPropertyChanged("MomentMy");
		}
	}

	public string RebarDescBotX
	{
		get
		{
			if (string.IsNullOrEmpty(RebarChosenBotX))
			{
				if (!(AsBotX <= 0.0))
				{
					return $"D16a150 ({AsBotX:F2} cm2)";
				}
				return "-";
			}
			return RebarChosenBotX;
		}
	}

	public string RebarDescBotY
	{
		get
		{
			if (string.IsNullOrEmpty(RebarChosenBotY))
			{
				if (!(AsBotY <= 0.0))
				{
					return $"D16a150 ({AsBotY:F2} cm2)";
				}
				return "-";
			}
			return RebarChosenBotY;
		}
	}

	public string RebarDescTopX
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarChosenTopX))
			{
				return RebarChosenTopX;
			}
			if (!(AsTopX <= 0.0))
			{
				return $"D14a150 ({AsTopX:F2} cm2)";
			}
			return "-";
		}
	}

	public string RebarDescTopY
	{
		get
		{
			if (string.IsNullOrEmpty(RebarChosenTopY))
			{
				if (!(AsTopY <= 0.0))
				{
					return $"D14a150 ({AsTopY:F2} cm2)";
				}
				return "-";
			}
			return RebarChosenTopY;
		}
	}

	public string RebarDescX => RebarDescBotX;

	public string RebarDescY => RebarDescBotY;

	public double MaxPileForce
	{
		get
		{
			if (Piles.Count > 0)
			{
				return Piles.Max((HtPileModel p) => p.ActualForce);
			}
			return 0.0;
		}
	}

	public double MinPileForce
	{
		get
		{
			if (Piles.Count > 0)
			{
				return Piles.Min((HtPileModel p) => p.ActualForce);
			}
			return 0.0;
		}
	}

	public double AvgPileForce
	{
		get
		{
			if (Piles.Count > 0)
			{
				return Piles.Average((HtPileModel p) => p.ActualForce);
			}
			return 0.0;
		}
	}

	public double Mxx
	{
		get
		{
			return _mxx;
		}
		set
		{
			_mxx = value;
			OnPropertyChanged("Mxx");
			OnPropertyChanged("MomentMx");
		}
	}

	public double Myy
	{
		get
		{
			return _myy;
		}
		set
		{
			_myy = value;
			OnPropertyChanged("Myy");
			OnPropertyChanged("MomentMy");
		}
	}

	public double MxxBot { get; set; }

	public double MxxTop { get; set; }

	public double MyyBot { get; set; }

	public double MyyTop { get; set; }

	public double AsBotX
	{
		get
		{
			return _asBotX;
		}
		set
		{
			_asBotX = value;
			_asX = value;
			OnPropertyChanged("AsBotX");
			OnPropertyChanged("AsX");
			OnPropertyChanged("RebarDescBotX");
			OnPropertyChanged("RebarDescX");
		}
	}

	public double AsTopX
	{
		get
		{
			return _asTopX;
		}
		set
		{
			_asTopX = value;
			OnPropertyChanged("AsTopX");
			OnPropertyChanged("RebarDescTopX");
		}
	}

	public double AsBotY
	{
		get
		{
			return _asBotY;
		}
		set
		{
			_asBotY = value;
			_asY = value;
			OnPropertyChanged("AsBotY");
			OnPropertyChanged("AsY");
			OnPropertyChanged("RebarDescBotY");
			OnPropertyChanged("RebarDescY");
		}
	}

	public double AsTopY
	{
		get
		{
			return _asTopY;
		}
		set
		{
			_asTopY = value;
			OnPropertyChanged("AsTopY");
			OnPropertyChanged("RebarDescTopY");
		}
	}

	public string RebarChosenBotX { get; set; } = string.Empty;

	public string RebarChosenTopX { get; set; } = string.Empty;

	public string RebarChosenBotY { get; set; } = string.Empty;

	public string RebarChosenTopY { get; set; } = string.Empty;

	public double AsX
	{
		get
		{
			if (!(_asX <= 0.0))
			{
				return _asX;
			}
			return _asBotX;
		}
		set
		{
			_asX = value;
			_asBotX = value;
			OnPropertyChanged("AsX");
			OnPropertyChanged("AsBotX");
			OnPropertyChanged("RebarDescX");
		}
	}

	public double AsY
	{
		get
		{
			if (!(_asY <= 0.0))
			{
				return _asY;
			}
			return _asBotY;
		}
		set
		{
			_asY = value;
			_asBotY = value;
			OnPropertyChanged("AsY");
			OnPropertyChanged("AsBotY");
			OnPropertyChanged("RebarDescY");
		}
	}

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

	public string GoverningCombo { get; set; } = "-";

	public Dictionary<string, (double Mxx, double Myy, double AsX, double AsY, double Uz)> ComboResults { get; } = new Dictionary<string, (double, double, double, double, double)>(StringComparer.OrdinalIgnoreCase);

	public double MaxEnvelopeMxx { get; set; }

	public double MaxEnvelopeMyy { get; set; }

	public double MaxEnvelopeAsX { get; set; }

	public double MaxEnvelopeAsY { get; set; }

	public double MaxEnvelopeSettlementMm { get; set; }

	public string MaxGoverningCombo { get; set; } = "-";

	public string Status
	{
		get
		{
			if (!Piles.Any((HtPileModel p) => p.Status != "DAT"))
			{
				return "DAT";
			}
			return "CANH BAO";
		}
	}

	public string DimensionsDisplay => $"{LengthX:F2}x{LengthY:F2}x{ThicknessH:F2}m";

	public event PropertyChangedEventHandler? PropertyChanged;

	public void FlipX()
	{
		IsFlippedX = !IsFlippedX;
		_eccentricityX = 0.0 - _eccentricityX;
		OnPropertyChanged("EccentricityX");
		RecomputeGeometry();
	}

	public void FlipY()
	{
		IsFlippedY = !IsFlippedY;
		_eccentricityY = 0.0 - _eccentricityY;
		OnPropertyChanged("EccentricityY");
		RecomputeGeometry();
	}

	public void Rotate90()
	{
		AngleDeg = (_angleDeg + 90.0) % 360.0;
	}

	public void SetAngle(double angle)
	{
		AngleDeg = angle % 360.0;
	}

	public void NotifyForcesUpdated()
	{
		OnPropertyChanged("MaxPileForce");
		OnPropertyChanged("MinPileForce");
		OnPropertyChanged("AvgPileForce");
		OnPropertyChanged("MaxRatio");
		OnPropertyChanged("Status");
		OnPropertyChanged("SettlementMm");
		OnPropertyChanged("Mxx");
		OnPropertyChanged("Myy");
		OnPropertyChanged("MomentMx");
		OnPropertyChanged("MomentMy");
		OnPropertyChanged("MxxBot");
		OnPropertyChanged("MxxTop");
		OnPropertyChanged("MyyBot");
		OnPropertyChanged("MyyTop");
		OnPropertyChanged("AsBotX");
		OnPropertyChanged("AsTopX");
		OnPropertyChanged("AsBotY");
		OnPropertyChanged("AsTopY");
		OnPropertyChanged("AsX");
		OnPropertyChanged("AsY");
		OnPropertyChanged("RebarDescBotX");
		OnPropertyChanged("RebarDescTopX");
		OnPropertyChanged("RebarDescBotY");
		OnPropertyChanged("RebarDescTopY");
		OnPropertyChanged("RebarDescX");
		OnPropertyChanged("RebarDescY");
	}

	public void ApplyEccentricityPreset()
	{
		double num = ((PileDiameter <= 0.0) ? 0.3 : PileDiameter);
		double s = ((PileSpacing <= 0.0) ? (3.0 * num) : PileSpacing);
		double c = ((EdgeDistanceC0 <= 0.0) ? 0.25 : EdgeDistanceC0);
		GetBaseDimensions(PresetType, s, num, c, out var L, out var B);
		double num2 = ((!IsAlignWithBeamEdge || BeamWidthForAlign <= 0.0) ? (ColumnWidth * 0.5) : (BeamWidthForAlign * 0.5));
		double num3 = ((IsAlignWithBeamEdge && !(BeamWidthForAlign <= 0.0)) ? (BeamWidthForAlign * 0.5) : (ColumnHeight * 0.5));
		switch (EccentricityType)
		{
		case "Centric":
			_eccentricityX = 0.0;
			_eccentricityY = 0.0;
			break;
		case "Corner":
			_eccentricityX = L * 0.5 - num2;
			_eccentricityY = B * 0.5 - num3;
			break;
		case "EdgeTop":
			_eccentricityX = 0.0;
			_eccentricityY = 0.0 - (B * 0.5 - num3);
			break;
		case "EdgeBottom":
			_eccentricityX = 0.0;
			_eccentricityY = B * 0.5 - num3;
			break;
		case "EdgeRight":
			_eccentricityX = 0.0 - (L * 0.5 - num2);
			_eccentricityY = 0.0;
			break;
		case "EdgeLeft":
			_eccentricityX = L * 0.5 - num2;
			_eccentricityY = 0.0;
			break;
		}
		if (IsFlippedX)
		{
			_eccentricityX = 0.0 - _eccentricityX;
		}
		if (IsFlippedY)
		{
			_eccentricityY = 0.0 - _eccentricityY;
		}
		OnPropertyChanged("EccentricityX");
		OnPropertyChanged("EccentricityY");
	}

	private static void GetBaseDimensions(string preset, double s, double d, double c0, out double L, out double B)
	{
		if (preset != null)
		{
			int length = preset.Length;
			if (length != 2)
			{
				if (length == 3)
				{
					char c1 = preset[2];
					if ((uint)c1 > 76u)
					{
						if (c1 == 'X')
						{
							if (!(preset == "2PX"))
							{
								if (!(preset == "3PX"))
								{
									goto IL_0006;
								}
								goto IL_0126;
							}
							L = s + d + 2.0 * c0;
							B = d + 2.0 * c0;
						}
						else
						{
							if (c1 != 'Y')
							{
								goto IL_0006;
							}
							if (!(preset == "2PY"))
							{
								if (!(preset == "3PY"))
								{
									goto IL_0006;
								}
								L = d + 2.0 * c0;
								B = 2.0 * s + d + 2.0 * c0;
							}
							else
							{
								L = d + 2.0 * c0;
								B = s + d + 2.0 * c0;
							}
						}
						goto IL_002a;
					}
					if (c1 == 'C')
					{
						if (preset == "3PC")
						{
							L = s + d + 2.0 * c0;
							B = s + d + 2.0 * c0;
							goto IL_002a;
						}
					}
					else if (c1 == 'L' && preset == "3PL")
					{
						goto IL_0126;
					}
				}
			}
			else
			{
				switch (preset[0])
				{
				case '5':
					goto IL_0113;
				case '4':
					goto IL_0212;
				case '1':
					goto IL_02a1;
				case '3':
					goto IL_030d;
				case '6':
					goto IL_0334;
				}
			}
		}
		goto IL_0006;
		IL_0113:
		if (preset == "5P")
		{
			L = s + d + 2.0 * c0;
			B = s + d + 2.0 * c0;
			goto IL_002a;
		}
		goto IL_0006;
		IL_0334:
		if (!(preset == "6P"))
		{
			goto IL_0006;
		}
		L = 2.0 * s + d + 2.0 * c0;
		B = s + d + 2.0 * c0;
		goto IL_002a;
		IL_02a1:
		if (!(preset == "1P"))
		{
			goto IL_0006;
		}
		L = d + 2.0 * c0;
		B = d + 2.0 * c0;
		goto IL_002a;
		IL_002a:
		L = Math.Round(L * 20.0) / 20.0;
		B = Math.Round(B * 20.0) / 20.0;
		if (!(L >= 0.6))
		{
			L = 0.6;
		}
		if (B < 0.6)
		{
			B = 0.6;
		}
		return;
		IL_030d:
		if (preset == "3P")
		{
			L = s + d + 2.0 * c0;
			B = s * Math.Sqrt(3.0) / 2.0 + d + 2.0 * c0;
			goto IL_002a;
		}
		goto IL_0006;
		IL_0126:
		L = 2.0 * s + d + 2.0 * c0;
		B = d + 2.0 * c0;
		goto IL_002a;
		IL_0212:
		if (preset == "4P")
		{
			L = s + d + 2.0 * c0;
			B = s + d + 2.0 * c0;
			goto IL_002a;
		}
		goto IL_0006;
		IL_0006:
		L = s + d + 2.0 * c0;
		B = s + d + 2.0 * c0;
		goto IL_002a;
	}

	public List<HtVec> GetBoundaryPolygon()
	{
		double num = AngleDeg * Math.PI / 180.0;
		double M96GxJChJFj = Math.Cos(num);
		double hduGxDfqKP8 = Math.Sin(num);
		if (!(PresetType == "3P") || !(CapShapeType == "Chamfered"))
		{
			if (!(PresetType == "3PC") || !(CapShapeType == "Chamfered"))
			{
				double num2 = Length * 0.5;
				double num3 = Width * 0.5;
				return new List<HtVec>
				{
					LocalToGlobal(0.0 - num2, 0.0 - num3),
					LocalToGlobal(num2, 0.0 - num3),
					LocalToGlobal(num2, num3),
					LocalToGlobal(0.0 - num2, num3)
				};
			}
			double num4 = ((PileDiameter <= 0.0) ? 0.3 : PileDiameter);
			double num5 = ((PileSpacing <= 0.0) ? (3.0 * num4) : PileSpacing);
			double num6 = ((EdgeDistanceC0 <= 0.0) ? 0.25 : EdgeDistanceC0);
			double num7 = num4 * 0.5 + num6;
			double lx = (0.0 - num5) / 3.0 - num7;
			double lx2 = 2.0 * num5 / 3.0 + num7;
			double ly = (0.0 - num5) / 3.0 - num7;
			double ly2 = 2.0 * num5 / 3.0 + num7;
			double lx3 = (0.0 - num5) / 3.0 + num7;
			double ly3 = (0.0 - num5) / 3.0 + num7;
			return new List<HtVec>
			{
				LocalToGlobal(lx, ly),
				LocalToGlobal(lx2, ly),
				LocalToGlobal(lx2, ly3),
				LocalToGlobal(lx3, ly2),
				LocalToGlobal(lx, ly2)
			};
		}
		double num8 = ((PileDiameter <= 0.0) ? 0.3 : PileDiameter);
		double num9 = ((PileSpacing <= 0.0) ? (3.0 * num8) : PileSpacing);
		double num10 = ((EdgeDistanceC0 <= 0.0) ? 0.25 : EdgeDistanceC0);
		double num11 = num8 * 0.5 + num10;
		double num12 = num9 * Math.Sqrt(3.0) / 2.0;
		double num13 = 2.0 / 3.0 * num12;
		double num14 = -1.0 / 3.0 * num12;
		double num15 = num11;
		double ly4 = num14 + num10 * 0.5;
		return new List<HtVec>
		{
			LocalToGlobal(0.0 - num15, num13 + num11),
			LocalToGlobal(num15, num13 + num11),
			LocalToGlobal(num9 * 0.5 + num11, ly4),
			LocalToGlobal(num9 * 0.5 + num11, num14 - num11),
			LocalToGlobal((0.0 - num9) * 0.5 - num11, num14 - num11),
			LocalToGlobal((0.0 - num9) * 0.5 - num11, ly4)
		};
		HtVec LocalToGlobal(double num16, double num17)
		{
			if (IsFlippedX)
			{
				num16 = 0.0 - num16;
			}
			if (IsFlippedY)
			{
				num17 = 0.0 - num17;
			}
			double x = Cx + num16 * M96GxJChJFj - num17 * hduGxDfqKP8;
			double y = Cy + num16 * hduGxDfqKP8 + num17 * M96GxJChJFj;
			return new HtVec(x, y);
		}
	}

	public void RecomputeGeometry()
	{
		double num = ((PileDiameter <= 0.0) ? 0.3 : PileDiameter);
		double num2 = ((PileSpacing <= 0.0) ? (3.0 * num) : PileSpacing);
		double c = ((EdgeDistanceC0 <= 0.0) ? 0.25 : EdgeDistanceC0);
		GetBaseDimensions(PresetType, num2, num, c, out var L, out var B);
		Length = L;
		Width = B;
		Cx = ColumnCenterX + EccentricityX;
		Cy = ColumnCenterY + EccentricityY;
		List<(double, double)> list = new List<(double, double)>();
		string presetType = PresetType;
		if (presetType != null)
		{
			int length = presetType.Length;
			if (length == 2)
			{
				switch (presetType[0])
				{
				case '6':
					goto IL_029f;
				case '3':
					goto IL_0376;
				case '4':
					goto IL_04e8;
				case '5':
					goto IL_054c;
				case '1':
					goto IL_05cd;
				}
			}
			else if (length == 3)
			{
				char c2 = presetType[2];
				if ((uint)c2 > 76u)
				{
					if (c2 != 'X')
					{
						if (c2 != 'Y')
						{
							goto IL_00b2;
						}
						if (presetType == "2PY")
						{
							list.Add((0.0, (0.0 - num2) * 0.5));
							list.Add((0.0, num2 * 0.5));
						}
						else
						{
							if (!(presetType == "3PY"))
							{
								goto IL_00b2;
							}
							list.Add((0.0, 0.0 - num2));
							list.Add((0.0, 0.0));
							list.Add((0.0, num2));
						}
					}
					else
					{
						if (!(presetType == "2PX"))
						{
							if (!(presetType == "3PX"))
							{
								goto IL_00b2;
							}
							goto IL_0499;
						}
						list.Add(((0.0 - num2) * 0.5, 0.0));
						list.Add((num2 * 0.5, 0.0));
					}
					goto IL_00cf;
				}
				if (c2 == 'C')
				{
					if (presetType == "3PC")
					{
						double num3 = num2 / 3.0;
						list.Add((0.0 - num3, 0.0 - num3));
						list.Add((0.0 - num3, 2.0 * num3));
						list.Add((2.0 * num3, 0.0 - num3));
						goto IL_00cf;
					}
				}
				else if (c2 == 'L' && presetType == "3PL")
				{
					goto IL_0499;
				}
			}
		}
		goto IL_00b2;
		IL_029f:
		if (!(presetType == "6P"))
		{
			goto IL_00b2;
		}
		double num4 = num2 * 0.5;
		list.Add((0.0 - num2, 0.0 - num4));
		list.Add((0.0, 0.0 - num4));
		list.Add((num2, 0.0 - num4));
		list.Add((0.0 - num2, num4));
		list.Add((0.0, num4));
		list.Add((num2, num4));
		goto IL_00cf;
		IL_054c:
		if (!(presetType == "5P"))
		{
			goto IL_00b2;
		}
		double num5 = num2 * 0.5;
		list.Add((0.0 - num5, 0.0 - num5));
		list.Add((num5, 0.0 - num5));
		list.Add((num5, num5));
		list.Add((0.0 - num5, num5));
		list.Add((0.0, 0.0));
		goto IL_00cf;
		IL_00b2:
		list.Add((0.0, 0.0));
		goto IL_00cf;
		IL_0376:
		if (!(presetType == "3P"))
		{
			goto IL_00b2;
		}
		double num6 = num2 * Math.Sqrt(3.0) / 2.0;
		double item = 2.0 / 3.0 * num6;
		double item2 = -1.0 / 3.0 * num6;
		list.Add((0.0, item));
		list.Add(((0.0 - num2) * 0.5, item2));
		list.Add((num2 * 0.5, item2));
		goto IL_00cf;
		IL_00cf:
		Piles.Clear();
		int num7 = 1;
		double num8 = AngleDeg * Math.PI / 180.0;
		double num9 = Math.Cos(num8);
		double num10 = Math.Sin(num8);
		foreach (var item3 in list)
		{
			var (num11, num12) = item3;
			if (IsFlippedX)
			{
				num11 = 0.0 - num11;
			}
			if (IsFlippedY)
			{
				num12 = 0.0 - num12;
			}
			double num13 = num11 * num9 - num12 * num10;
			double num14 = num11 * num10 + num12 * num9;
			Piles.Add(new HtPileModel
			{
				Id = num7++,
				PileCapId = Id,
				X = Cx + num13,
				Y = Cy + num14,
				Diameter = num,
				Rallow = PileRallow,
				Kz = PileKz
			});
		}
		OnPropertyChanged("Cx");
		OnPropertyChanged("Cy");
		OnPropertyChanged("Length");
		OnPropertyChanged("Width");
		OnPropertyChanged("LengthX");
		OnPropertyChanged("LengthY");
		OnPropertyChanged("PileCount");
		return;
		IL_05cd:
		if (!(presetType == "1P"))
		{
			goto IL_00b2;
		}
		list.Add((0.0, 0.0));
		goto IL_00cf;
		IL_0499:
		list.Add((0.0 - num2, 0.0));
		list.Add((0.0, 0.0));
		list.Add((num2, 0.0));
		goto IL_00cf;
		IL_04e8:
		if (!(presetType == "4P"))
		{
			goto IL_00b2;
		}
		double num15 = num2 * 0.5;
		list.Add((0.0 - num15, 0.0 - num15));
		list.Add((num15, 0.0 - num15));
		list.Add((num15, num15));
		list.Add((0.0 - num15, num15));
		goto IL_00cf;
	}

	public void UpdateConnectedTieBeams(FoundationWorkspace? fEngine)
	{
		if (fEngine == null)
		{
			return;
		}
		foreach (HtTieBeamModel TSyGxB4Wr4E in fEngine.TieBeams)
		{
			if (TSyGxB4Wr4E.StartCapId != Id)
			{
				if (TSyGxB4Wr4E.EndCapId == Id)
				{
					TSyGxB4Wr4E.X2 = ColumnCenterX;
					TSyGxB4Wr4E.Y2 = ColumnCenterY;
					HtPileCapModel htPileCapModel = fEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == TSyGxB4Wr4E.StartCapId);
					if (htPileCapModel != null)
					{
						TSyGxB4Wr4E.X1 = htPileCapModel.ColumnCenterX;
						TSyGxB4Wr4E.Y1 = htPileCapModel.ColumnCenterY;
					}
				}
			}
			else
			{
				TSyGxB4Wr4E.X1 = ColumnCenterX;
				TSyGxB4Wr4E.Y1 = ColumnCenterY;
				HtPileCapModel htPileCapModel2 = fEngine.PileCaps.FirstOrDefault((HtPileCapModel c) => c.Id == TSyGxB4Wr4E.EndCapId);
				if (htPileCapModel2 != null)
				{
					TSyGxB4Wr4E.X2 = htPileCapModel2.ColumnCenterX;
					TSyGxB4Wr4E.Y2 = htPileCapModel2.ColumnCenterY;
				}
			}
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool QjuwF164Sh89Sie8ytt6()
	{
		return OTe2c564yhixtr0FY4tg == null;
	}
}
