using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class DrawingSheetSettings : INotifyPropertyChanged
{
	private string _paper = "A3";

	private int _frameScale = 10;

	private string _sheetPrefix = "LK";

	private string _targetSheetNumber = "__AUTO__";

	private bool _trimMembers = true;

	private double _trimMargin = 250.0;

	private bool _simpleBolts = true;

	private bool _centerLines = true;

	private string _projection = "E";

	private bool _showBomTable = true;

	private bool _includePlateDetails = true;

	private bool _separatePlateShopSheet;

	private bool _groupIdenticalPlates = true;

	private bool _showSectionCallouts = true;

	private bool _showAutoWeldTags = true;

	private bool _trimDimExtensions = true;

	private double _dimTailMm = 4.0;

	private static object bLe9TLr9DyDFbipL16MH;

	public bool TrimMembers
	{
		get
		{
			return _trimMembers;
		}
		set
		{
			_trimMembers = value;
			OnPropertyChanged("TrimMembers");
		}
	}

	public double TrimMargin
	{
		get
		{
			return _trimMargin;
		}
		set
		{
			_trimMargin = ((value >= 0.0) ? value : 0.0);
			OnPropertyChanged("TrimMargin");
		}
	}

	public bool SimpleBolts
	{
		get
		{
			return _simpleBolts;
		}
		set
		{
			_simpleBolts = value;
			OnPropertyChanged("SimpleBolts");
		}
	}

	public bool CenterLines
	{
		get
		{
			return _centerLines;
		}
		set
		{
			_centerLines = value;
			OnPropertyChanged("CenterLines");
		}
	}

	public string Projection
	{
		get
		{
			return _projection;
		}
		set
		{
			_projection = ((value == "A") ? "A" : "E");
			OnPropertyChanged("Projection");
		}
	}

	public bool ShowBomTable
	{
		get
		{
			return _showBomTable;
		}
		set
		{
			_showBomTable = value;
			OnPropertyChanged("ShowBomTable");
		}
	}

	public bool IncludePlateDetails
	{
		get
		{
			return _includePlateDetails;
		}
		set
		{
			_includePlateDetails = value;
			OnPropertyChanged("IncludePlateDetails");
		}
	}

	public bool SeparatePlateShopSheet
	{
		get
		{
			return _separatePlateShopSheet;
		}
		set
		{
			_separatePlateShopSheet = value;
			OnPropertyChanged("SeparatePlateShopSheet");
		}
	}

	public bool GroupIdenticalPlates
	{
		get
		{
			return _groupIdenticalPlates;
		}
		set
		{
			_groupIdenticalPlates = value;
			OnPropertyChanged("GroupIdenticalPlates");
		}
	}

	public bool ShowSectionCallouts
	{
		get
		{
			return _showSectionCallouts;
		}
		set
		{
			_showSectionCallouts = value;
			OnPropertyChanged("ShowSectionCallouts");
		}
	}

	public bool ShowAutoWeldTags
	{
		get
		{
			return _showAutoWeldTags;
		}
		set
		{
			_showAutoWeldTags = value;
			OnPropertyChanged("ShowAutoWeldTags");
		}
	}

	public bool TrimDimExtensions
	{
		get
		{
			return _trimDimExtensions;
		}
		set
		{
			_trimDimExtensions = value;
			OnPropertyChanged("TrimDimExtensions");
		}
	}

	public double DimTailMm
	{
		get
		{
			return _dimTailMm;
		}
		set
		{
			_dimTailMm = ((value >= 1.0) ? value : 1.0);
			OnPropertyChanged("DimTailMm");
		}
	}

	public Dictionary<string, V2> BlockOffsets { get; set; } = new Dictionary<string, V2>();

	public string Paper
	{
		get
		{
			return _paper;
		}
		set
		{
			_paper = value;
			OnPropertyChanged("Paper");
		}
	}

	public int FrameScale
	{
		get
		{
			return _frameScale;
		}
		set
		{
			_frameScale = ((value < 1) ? 1 : value);
			OnPropertyChanged("FrameScale");
		}
	}

	public string SheetPrefix
	{
		get
		{
			return _sheetPrefix;
		}
		set
		{
			_sheetPrefix = value;
			OnPropertyChanged("SheetPrefix");
		}
	}

	public string TargetSheetNumber
	{
		get
		{
			return _targetSheetNumber;
		}
		set
		{
			_targetSheetNumber = ((!string.IsNullOrWhiteSpace(value)) ? value : "__AUTO__");
			OnPropertyChanged("TargetSheetNumber");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public void GetPaperSize(out double w, out double h)
	{
		switch ((Paper ?? "A3").ToUpperInvariant())
		{
		case "A1":
			w = 841.0;
			h = 594.0;
			break;
		case "A4":
			w = 297.0;
			h = 210.0;
			break;
		default:
			w = 420.0;
			h = 297.0;
			break;
		case "A2":
			w = 594.0;
			h = 420.0;
			break;
		}
	}

	protected void OnPropertyChanged([CallerMemberName] string? n = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
	}

	internal static bool BVWIncr9bLP9IawBvkMg()
	{
		return bLe9TLr9DyDFbipL16MH == null;
	}
}
