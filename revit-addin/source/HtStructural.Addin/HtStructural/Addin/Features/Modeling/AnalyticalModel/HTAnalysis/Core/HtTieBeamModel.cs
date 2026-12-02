using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtTieBeamModel : INotifyPropertyChanged
{
	private double _width = 0.3;

	private double _height = 0.6;

	private double _mMax;

	private double _mStart;

	private double _mEnd;

	private double _mMid;

	private double _nAxial;

	private double _vMax;

	private double _asTop;

	private double _asBottom;

	private static object QNuxTh64KRotTYUePND7;

	public int Id { get; set; }

	public string Name { get; set; } = "GM1";

	public int StartCapId { get; set; }

	public int EndCapId { get; set; }

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public double ClearX1 { get; set; }

	public double ClearY1 { get; set; }

	public double ClearX2 { get; set; }

	public double ClearY2 { get; set; }

	public bool HasClearSpan { get; set; }

	public double Width
	{
		get
		{
			return _width;
		}
		set
		{
			if (Math.Abs(_width - value) > 0.0001)
			{
				_width = value;
				OnPropertyChanged("Width");
				OnPropertyChanged("WidthB");
				OnPropertyChanged("WidthText");
				OnPropertyChanged("SectionDisplay");
				OnPropertyChanged("SelectedSection");
			}
		}
	}

	public double Height
	{
		get
		{
			return _height;
		}
		set
		{
			if (Math.Abs(_height - value) > 0.0001)
			{
				_height = value;
				OnPropertyChanged("Height");
				OnPropertyChanged("HeightH");
				OnPropertyChanged("HeightText");
				OnPropertyChanged("SectionDisplay");
				OnPropertyChanged("SelectedSection");
			}
		}
	}

	public double WidthB
	{
		get
		{
			return Width;
		}
		set
		{
			Width = value;
		}
	}

	public double HeightH
	{
		get
		{
			return Height;
		}
		set
		{
			Height = value;
		}
	}

	public string ConcreteGrade { get; set; } = "B25";

	public string WidthText
	{
		get
		{
			return Width.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (HtStripFootingModel.TryParseInvariant(value, out var result) && result > 0.0)
			{
				Width = result;
			}
		}
	}

	public string HeightText
	{
		get
		{
			return Height.ToString("F2", CultureInfo.InvariantCulture);
		}
		set
		{
			if (HtStripFootingModel.TryParseInvariant(value, out var result) && result > 0.0)
			{
				Height = result;
			}
		}
	}

	public string SelectedSection
	{
		get
		{
			return SectionDisplay;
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
			if (array.Length >= 2 && HtStripFootingModel.TryParseInvariant(array[0], out var result) && HtStripFootingModel.TryParseInvariant(array[1], out var result2))
			{
				if (result > 10.0)
				{
					result /= 1000.0;
				}
				if (!(result2 <= 10.0))
				{
					result2 /= 1000.0;
				}
				Width = result;
				Height = result2;
			}
		}
	}

	public double Length => Math.Sqrt((X2 - X1) * (X2 - X1) + (Y2 - Y1) * (Y2 - Y1));

	public double ClearLength
	{
		get
		{
			if (!HasClearSpan)
			{
				return Length;
			}
			return Math.Sqrt((ClearX2 - ClearX1) * (ClearX2 - ClearX1) + (ClearY2 - ClearY1) * (ClearY2 - ClearY1));
		}
	}

	public double MMax
	{
		get
		{
			return _mMax;
		}
		set
		{
			_mMax = value;
			OnPropertyChanged("MMax");
			OnPropertyChanged("AsTop");
			OnPropertyChanged("AsBottom");
			OnPropertyChanged("RebarTopDesc");
			OnPropertyChanged("RebarBottomDesc");
		}
	}

	public double MStart
	{
		get
		{
			return _mStart;
		}
		set
		{
			_mStart = value;
			OnPropertyChanged("MStart");
		}
	}

	public double MEnd
	{
		get
		{
			return _mEnd;
		}
		set
		{
			_mEnd = value;
			OnPropertyChanged("MEnd");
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

	public double NAxial
	{
		get
		{
			return _nAxial;
		}
		set
		{
			_nAxial = value;
			OnPropertyChanged("NAxial");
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

	public double AsTop
	{
		get
		{
			if (!(Math.Max(AsTopStart, Math.Max(AsTopMid, AsTopEnd)) <= 0.0))
			{
				return Math.Max(AsTopStart, Math.Max(AsTopMid, AsTopEnd));
			}
			if (_asTop <= 0.0)
			{
				if (MMax <= 0.0)
				{
					return 0.0;
				}
				return MMax * 1000000.0 / (328.5 * Math.Max(0.1, Height - 0.05) * 1000.0) / 100.0;
			}
			return _asTop;
		}
		set
		{
			_asTop = value;
			OnPropertyChanged("AsTop");
			OnPropertyChanged("RebarTopDesc");
		}
	}

	public double AsBottom
	{
		get
		{
			if (!(Math.Max(AsBotStart, Math.Max(AsBotMid, AsBotEnd)) <= 0.0))
			{
				return Math.Max(AsBotStart, Math.Max(AsBotMid, AsBotEnd));
			}
			if (_asBottom <= 0.0)
			{
				return AsTop;
			}
			return _asBottom;
		}
		set
		{
			_asBottom = value;
			OnPropertyChanged("AsBottom");
			OnPropertyChanged("RebarBottomDesc");
		}
	}

	public double AsTopStart { get; set; }

	public double AsTopMid { get; set; }

	public double AsTopEnd { get; set; }

	public double AsBotStart { get; set; }

	public double AsBotMid { get; set; }

	public double AsBotEnd { get; set; }

	public string RebarTopStart { get; set; } = string.Empty;

	public string RebarTopMid { get; set; } = string.Empty;

	public string RebarTopEnd { get; set; } = string.Empty;

	public string RebarBottomStart { get; set; } = string.Empty;

	public string RebarBottomMid { get; set; } = string.Empty;

	public string RebarBottomEnd { get; set; } = string.Empty;

	public double AsTopLeft
	{
		get
		{
			return AsTopStart;
		}
		set
		{
			AsTopStart = value;
		}
	}

	public double AsTopRight
	{
		get
		{
			return AsTopEnd;
		}
		set
		{
			AsTopEnd = value;
		}
	}

	public double AsBotLeft
	{
		get
		{
			return AsBotStart;
		}
		set
		{
			AsBotStart = value;
		}
	}

	public double AsBotRight
	{
		get
		{
			return AsBotEnd;
		}
		set
		{
			AsBotEnd = value;
		}
	}

	public string RebarTopLeft
	{
		get
		{
			return RebarTopStart;
		}
		set
		{
			RebarTopStart = value;
		}
	}

	public string RebarTopRight
	{
		get
		{
			return RebarTopEnd;
		}
		set
		{
			RebarTopEnd = value;
		}
	}

	public string RebarBottomLeft
	{
		get
		{
			return RebarBottomStart;
		}
		set
		{
			RebarBottomStart = value;
		}
	}

	public string RebarBottomRight
	{
		get
		{
			return RebarBottomEnd;
		}
		set
		{
			RebarBottomEnd = value;
		}
	}

	public string RebarStirrup { get; set; } = string.Empty;

	public string RebarStirrupStart { get; set; } = string.Empty;

	public string RebarStirrupMid { get; set; } = string.Empty;

	public string RebarStirrupEnd { get; set; } = string.Empty;

	public string RebarTopDesc
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarTopStart))
			{
				return RebarTopStart + " / " + RebarTopEnd;
			}
			if (!(AsTop <= 0.0))
			{
				return $"2D18 ({AsTop:F2} cm2)";
			}
			return "-";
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
			if (AsBottom > 0.0)
			{
				return $"2D18 ({AsBottom:F2} cm2)";
			}
			return "-";
		}
	}

	public string RebarSummaryDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(RebarTopStart))
			{
				return $"Gối T: {RebarTopStart} | Nhịp: {RebarBottomMid} | Gối P: {RebarTopEnd} | Đai: {RebarStirrup}";
			}
			return "Chưa tính thép";
		}
	}

	public bool IsManualOverride { get; set; }

	public string SectionDisplay => $"{Width * 1000.0:F0}x{Height * 1000.0:F0}";

	public string StartCapName => $"DC{StartCapId}";

	public string EndCapName => $"DC{EndCapId}";

	public string GoverningCombo { get; set; } = "-";

	public Dictionary<string, (double MMax, double VMax, double MStart, double MEnd, double MMid)> ComboResults { get; } = new Dictionary<string, (double, double, double, double, double)>(StringComparer.OrdinalIgnoreCase);

	public Dictionary<string, List<HtStationForce>> ComboStations { get; } = new Dictionary<string, List<HtStationForce>>(StringComparer.OrdinalIgnoreCase);

	public List<HtStationForce> EnvelopeStations { get; set; } = new List<HtStationForce>();

	public double MaxEnvelopeMMax { get; set; }

	public double MaxEnvelopeVMax { get; set; }

	public double MaxEnvelopeMStart { get; set; }

	public double MaxEnvelopeMEnd { get; set; }

	public double MaxEnvelopeMMid { get; set; }

	public string MaxGoverningCombo { get; set; } = "-";

	public List<(HtVec P, HtVec U)> DeformedPoints { get; set; } = new List<(HtVec, HtVec)>();

	public List<HtStationForce> Stations { get; set; } = new List<HtStationForce>();

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged([CallerMemberName] string? name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool nvySpB64EqKg5ry7klH7()
	{
		return QNuxTh64KRotTYUePND7 == null;
	}
}
