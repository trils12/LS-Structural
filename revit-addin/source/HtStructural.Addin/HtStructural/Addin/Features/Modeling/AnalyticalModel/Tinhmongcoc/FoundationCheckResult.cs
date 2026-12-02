using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

public class FoundationCheckResult : MongCocBindableBase
{
	private bool _isSelected;

	private double _colGroupWidth = 300.0;

	private double _colGroupHeight = 300.0;

	private double _ndMax;

	private double _ndMin;

	private double _efficiency;

	private bool _isPass;

	private object _punchingStatus;

	private double _fs;

	private double _momentX;

	private double _momentY;

	private double _asX;

	private double _asY;

	private object _rebarX;

	private object _rebarY;

	private double _pux;

	private double _qbtx;

	private double _puy;

	private double _qbty;

	private object _beamShearStatus;

	private double _asTopX;

	private double _asTopY;

	private object _rebarTopX;

	private object _rebarTopY;

	private double _capVolume;

	private double _totalSteelWeight;

	private double _steelRatioKgM3;

	private double _hmin;

	private bool _isHminPass;

	private double _x;

	private double _y;

	private double _z;

	private double _rotationZ;

	private double _offsetX;

	private double _offsetY;

	private double _userOffsetX;

	private double _userOffsetY;

	private bool _isOffsetMode;

	private int _selectedEdgeIndex;

	private int _selectedPositionIndex = 1;

	private object _details;

	private double _windMultiplier = 1.0;

	private double _userRotation;

	private bool _isMirrored;

	private int _selectedLayoutId;

	private static object TdV6eI6UBCRHPQIfP4Gy;

	public string Label { get; set; }

	public string EtabsUniqueName { get; set; }

	public string EtabsLabel { get; set; }

	public string Combo { get; set; }

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			LWC9A8iJWmY(ref _isSelected, value, "IsSelected");
		}
	}

	public int PileCount { get; set; }

	public double ReactionP { get; set; }

	public string Layout { get; set; }

	public double Ld { get; set; }

	public double Bd { get; set; }

	public double SlabArea { get; set; }

	public double ColWidth { get; set; } = 300.0;

	public double ColHeight { get; set; } = 300.0;

	public ObservableCollection<EtabsColumnReaction> SubColumns { get; set; } = new ObservableCollection<EtabsColumnReaction>();

	public double ColGroupWidth
	{
		get
		{
			return _colGroupWidth;
		}
		set
		{
			LWC9A8iJWmY(ref _colGroupWidth, value, "ColGroupWidth");
		}
	}

	public double ColGroupHeight
	{
		get
		{
			return _colGroupHeight;
		}
		set
		{
			LWC9A8iJWmY(ref _colGroupHeight, value, "ColGroupHeight");
		}
	}

	public bool IsGrouped
	{
		get
		{
			if (SubColumns == null)
			{
				return false;
			}
			return SubColumns.Count > 1;
		}
	}

	public double NdMax
	{
		get
		{
			return _ndMax;
		}
		set
		{
			LWC9A8iJWmY(ref _ndMax, value, "NdMax");
		}
	}

	public double NdMin
	{
		get
		{
			return _ndMin;
		}
		set
		{
			LWC9A8iJWmY(ref _ndMin, value, "NdMin");
		}
	}

	public double Efficiency
	{
		get
		{
			return _efficiency;
		}
		set
		{
			LWC9A8iJWmY(ref _efficiency, value, "Efficiency");
		}
	}

	public bool IsPass
	{
		get
		{
			return _isPass;
		}
		set
		{
			if (LWC9A8iJWmY(ref _isPass, value, "IsPass"))
			{
				OnPropertyChanged("StatusText");
			}
		}
	}

	public string PunchingStatus
	{
		get
		{
			return (string)_punchingStatus;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _punchingStatus), value, "PunchingStatus");
		}
	}

	public double Fs
	{
		get
		{
			return _fs;
		}
		set
		{
			LWC9A8iJWmY(ref _fs, value, "Fs");
		}
	}

	public double MomentX
	{
		get
		{
			return _momentX;
		}
		set
		{
			LWC9A8iJWmY(ref _momentX, value, "MomentX");
		}
	}

	public double MomentY
	{
		get
		{
			return _momentY;
		}
		set
		{
			LWC9A8iJWmY(ref _momentY, value, "MomentY");
		}
	}

	public double AsX
	{
		get
		{
			return _asX;
		}
		set
		{
			LWC9A8iJWmY(ref _asX, value, "AsX");
		}
	}

	public double AsY
	{
		get
		{
			return _asY;
		}
		set
		{
			LWC9A8iJWmY(ref _asY, value, "AsY");
		}
	}

	public string RebarX
	{
		get
		{
			return (string)_rebarX;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _rebarX), value, "RebarX");
		}
	}

	public string RebarY
	{
		get
		{
			return (string)_rebarY;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _rebarY), value, "RebarY");
		}
	}

	public double Pux
	{
		get
		{
			return _pux;
		}
		set
		{
			LWC9A8iJWmY(ref _pux, value, "Pux");
		}
	}

	public double Qbtx
	{
		get
		{
			return _qbtx;
		}
		set
		{
			LWC9A8iJWmY(ref _qbtx, value, "Qbtx");
		}
	}

	public double Puy
	{
		get
		{
			return _puy;
		}
		set
		{
			LWC9A8iJWmY(ref _puy, value, "Puy");
		}
	}

	public double Qbty
	{
		get
		{
			return _qbty;
		}
		set
		{
			LWC9A8iJWmY(ref _qbty, value, "Qbty");
		}
	}

	public string BeamShearStatus
	{
		get
		{
			return (string)_beamShearStatus;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _beamShearStatus), value, "BeamShearStatus");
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
			LWC9A8iJWmY(ref _asTopX, value, "AsTopX");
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
			LWC9A8iJWmY(ref _asTopY, value, "AsTopY");
		}
	}

	public string RebarTopX
	{
		get
		{
			return (string)_rebarTopX;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _rebarTopX), value, "RebarTopX");
		}
	}

	public string RebarTopY
	{
		get
		{
			return (string)_rebarTopY;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _rebarTopY), value, "RebarTopY");
		}
	}

	public double CapVolume
	{
		get
		{
			return _capVolume;
		}
		set
		{
			LWC9A8iJWmY(ref _capVolume, value, "CapVolume");
		}
	}

	public double TotalSteelWeight
	{
		get
		{
			return _totalSteelWeight;
		}
		set
		{
			LWC9A8iJWmY(ref _totalSteelWeight, value, "TotalSteelWeight");
		}
	}

	public double SteelRatioKgM3
	{
		get
		{
			return _steelRatioKgM3;
		}
		set
		{
			LWC9A8iJWmY(ref _steelRatioKgM3, value, "SteelRatioKgM3");
		}
	}

	public double Hmin
	{
		get
		{
			return _hmin;
		}
		set
		{
			LWC9A8iJWmY(ref _hmin, value, "Hmin");
		}
	}

	public bool IsHminPass
	{
		get
		{
			return _isHminPass;
		}
		set
		{
			LWC9A8iJWmY(ref _isHminPass, value, "IsHminPass");
		}
	}

	public double X
	{
		get
		{
			return _x;
		}
		set
		{
			LWC9A8iJWmY(ref _x, value, "X");
		}
	}

	public double Y
	{
		get
		{
			return _y;
		}
		set
		{
			LWC9A8iJWmY(ref _y, value, "Y");
		}
	}

	public double Z
	{
		get
		{
			return _z;
		}
		set
		{
			LWC9A8iJWmY(ref _z, value, "Z");
		}
	}

	public double RotationZ
	{
		get
		{
			return _rotationZ;
		}
		set
		{
			LWC9A8iJWmY(ref _rotationZ, value, "RotationZ");
		}
	}

	public double OffsetX
	{
		get
		{
			return _offsetX;
		}
		set
		{
			LWC9A8iJWmY(ref _offsetX, value, "OffsetX");
		}
	}

	public double OffsetY
	{
		get
		{
			return _offsetY;
		}
		set
		{
			LWC9A8iJWmY(ref _offsetY, value, "OffsetY");
		}
	}

	public double UserOffsetX
	{
		get
		{
			return _userOffsetX;
		}
		set
		{
			LWC9A8iJWmY(ref _userOffsetX, value, "UserOffsetX");
		}
	}

	public double UserOffsetY
	{
		get
		{
			return _userOffsetY;
		}
		set
		{
			LWC9A8iJWmY(ref _userOffsetY, value, "UserOffsetY");
		}
	}

	public bool IsOffsetMode
	{
		get
		{
			return _isOffsetMode;
		}
		set
		{
			LWC9A8iJWmY(ref _isOffsetMode, value, "IsOffsetMode");
		}
	}

	public int SelectedEdgeIndex
	{
		get
		{
			return _selectedEdgeIndex;
		}
		set
		{
			LWC9A8iJWmY(ref _selectedEdgeIndex, value, "SelectedEdgeIndex");
		}
	}

	public int SelectedPositionIndex
	{
		get
		{
			return _selectedPositionIndex;
		}
		set
		{
			LWC9A8iJWmY(ref _selectedPositionIndex, value, "SelectedPositionIndex");
		}
	}

	public string Details
	{
		get
		{
			return (string)_details;
		}
		set
		{
			LWC9A8iJWmY(ref Unsafe.As<object, string>(ref _details), value, "Details");
		}
	}

	public double WindMultiplier
	{
		get
		{
			return _windMultiplier;
		}
		set
		{
			LWC9A8iJWmY(ref _windMultiplier, value, "WindMultiplier");
		}
	}

	public double UserRotation
	{
		get
		{
			return _userRotation;
		}
		set
		{
			LWC9A8iJWmY(ref _userRotation, value, "UserRotation");
		}
	}

	public bool IsMirrored
	{
		get
		{
			return _isMirrored;
		}
		set
		{
			LWC9A8iJWmY(ref _isMirrored, value, "IsMirrored");
		}
	}

	public FoundationLayout FoundationLayout { get; set; }

	public double FoundationOffsetX { get; set; }

	public double FoundationOffsetY { get; set; }

	public double FoundationRotation { get; set; }

	public ObservableCollection<KeyValuePair<int, string>> AvailableLayouts { get; set; } = new ObservableCollection<KeyValuePair<int, string>>();

	public int SelectedLayoutId
	{
		get
		{
			return _selectedLayoutId;
		}
		set
		{
			LWC9A8iJWmY(ref _selectedLayoutId, value, "SelectedLayoutId");
		}
	}

	public string LdBdText => $"{Ld:F1}×{Bd:F1}";

	public string StatusText
	{
		get
		{
			if (!IsPass)
			{
				return "FAIL ✗";
			}
			return "ĐẠT ✓";
		}
	}

	public void BuildAvailableLayouts(int n, int currentLayoutId = 0)
	{
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		list.Add(new KeyValuePair<int, string>(0, "Mặc định (TCVN)"));
		if (n != 3)
		{
			if (n == 4)
			{
				list.Add(new KeyValuePair<int, string>(0, "Hình vuông"));
				list.Add(new KeyValuePair<int, string>(8, "Hình chữ T"));
			}
		}
		else
		{
			list.Add(new KeyValuePair<int, string>(4, "Tam giác cân"));
			list.Add(new KeyValuePair<int, string>(5, "Hình chữ L"));
		}
		List<KeyValuePair<int, string>> list2 = (from x in list
			group x by x.Key into g
			select g.First()).ToList();
		AvailableLayouts.Clear();
		foreach (KeyValuePair<int, string> item in list2)
		{
			AvailableLayouts.Add(item);
		}
		_selectedLayoutId = currentLayoutId;
		OnPropertyChanged("SelectedLayoutId");
	}

	internal static bool P3wif76UG4n94x1XBEpn()
	{
		return TdV6eI6UBCRHPQIfP4Gy == null;
	}
}
