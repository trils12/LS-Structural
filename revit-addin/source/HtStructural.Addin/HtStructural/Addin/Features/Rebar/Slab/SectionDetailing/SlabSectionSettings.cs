using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Slab.SectionDetailing;

public class SlabSectionSettings : ObservableObject
{
	private string _selectedDimTypeName = "";

	private string _selectedLeftTagTypeName = "";

	private string _selectedRightTagTypeName = "";

	private bool _isDoubleLayerMode;

	private double _topTagOffsetMM = 150.0;

	private double _bottomTagOffsetMM = 200.0;

	private double _hatTagOffsetMM = 150.0;

	private double _topMainTagOffsetMM = 150.0;

	private double _bottomMainTagOffsetMM = 200.0;

	private double _longitudinalTagShiftMM = 150.0;

	private double _bottomDimOffsetMM = 1000.0;

	private double _topDimOffsetMM = 800.0;

	private double _shoulderLengthMM = 8.0;

	private double _minSpanLimitMM = 100.0;

	private string _levelParameterName = "Partition";

	private string _tagBottomX = "Lop duoi X";

	private string _tagBottomY = "Lop duoi Y";

	private string _tagTopX = "Lop tren X";

	private string _tagTopY = "Lop tren Y";

	private string _tagHatX = "Mu X";

	private string _tagHatY = "Mu Y";

	private string _tagDist = "Cau tao";

	private string _selectedCreateSectionTypeName = "";

	private string _selectedCreateViewTemplateName = "";

	private int _selectedCreateScale = 50;

	private double _createFarClipOffsetMM = 1000.0;

	private double _createCropAboveMM = 1200.0;

	private double _createCropBelowMM = 1200.0;

	private bool _isPlaceOnSheet;

	private string _selectedCreateSheetNumber = "";

	private static object WBYgD4QL08X4Jhri9wac;

	public string SelectedDimTypeName
	{
		get
		{
			return _selectedDimTypeName;
		}
		set
		{
			_selectedDimTypeName = value;
			OnPropertyChanged("SelectedDimTypeName");
		}
	}

	public string SelectedLeftTagTypeName
	{
		get
		{
			return _selectedLeftTagTypeName;
		}
		set
		{
			_selectedLeftTagTypeName = value;
			OnPropertyChanged("SelectedLeftTagTypeName");
		}
	}

	public string SelectedRightTagTypeName
	{
		get
		{
			return _selectedRightTagTypeName;
		}
		set
		{
			_selectedRightTagTypeName = value;
			OnPropertyChanged("SelectedRightTagTypeName");
		}
	}

	public bool IsDoubleLayerMode
	{
		get
		{
			return _isDoubleLayerMode;
		}
		set
		{
			_isDoubleLayerMode = value;
			OnPropertyChanged("IsDoubleLayerMode");
		}
	}

	public double TopTagOffsetMM
	{
		get
		{
			return _topTagOffsetMM;
		}
		set
		{
			_topTagOffsetMM = value;
			OnPropertyChanged("TopTagOffsetMM");
		}
	}

	public double BottomTagOffsetMM
	{
		get
		{
			return _bottomTagOffsetMM;
		}
		set
		{
			_bottomTagOffsetMM = value;
			OnPropertyChanged("BottomTagOffsetMM");
		}
	}

	public double HatTagOffsetMM
	{
		get
		{
			return _hatTagOffsetMM;
		}
		set
		{
			_hatTagOffsetMM = value;
			OnPropertyChanged("HatTagOffsetMM");
		}
	}

	public double TopMainTagOffsetMM
	{
		get
		{
			return _topMainTagOffsetMM;
		}
		set
		{
			_topMainTagOffsetMM = value;
			OnPropertyChanged("TopMainTagOffsetMM");
		}
	}

	public double BottomMainTagOffsetMM
	{
		get
		{
			return _bottomMainTagOffsetMM;
		}
		set
		{
			_bottomMainTagOffsetMM = value;
			OnPropertyChanged("BottomMainTagOffsetMM");
		}
	}

	public double LongitudinalTagShiftMM
	{
		get
		{
			return _longitudinalTagShiftMM;
		}
		set
		{
			_longitudinalTagShiftMM = value;
			OnPropertyChanged("LongitudinalTagShiftMM");
		}
	}

	public double BottomDimOffsetMM
	{
		get
		{
			return _bottomDimOffsetMM;
		}
		set
		{
			_bottomDimOffsetMM = value;
			OnPropertyChanged("BottomDimOffsetMM");
		}
	}

	public double TopDimOffsetMM
	{
		get
		{
			return _topDimOffsetMM;
		}
		set
		{
			_topDimOffsetMM = value;
			OnPropertyChanged("TopDimOffsetMM");
		}
	}

	public double ShoulderLengthMM
	{
		get
		{
			return _shoulderLengthMM;
		}
		set
		{
			_shoulderLengthMM = value;
			OnPropertyChanged("ShoulderLengthMM");
		}
	}

	public double MinSpanLimitMM
	{
		get
		{
			return _minSpanLimitMM;
		}
		set
		{
			_minSpanLimitMM = value;
			OnPropertyChanged("MinSpanLimitMM");
		}
	}

	public string LevelParameterName
	{
		get
		{
			return _levelParameterName;
		}
		set
		{
			_levelParameterName = value;
			OnPropertyChanged("LevelParameterName");
		}
	}

	public string TagBottomX
	{
		get
		{
			return _tagBottomX;
		}
		set
		{
			_tagBottomX = value;
			OnPropertyChanged("TagBottomX");
		}
	}

	public string TagBottomY
	{
		get
		{
			return _tagBottomY;
		}
		set
		{
			_tagBottomY = value;
			OnPropertyChanged("TagBottomY");
		}
	}

	public string TagTopX
	{
		get
		{
			return _tagTopX;
		}
		set
		{
			_tagTopX = value;
			OnPropertyChanged("TagTopX");
		}
	}

	public string TagTopY
	{
		get
		{
			return _tagTopY;
		}
		set
		{
			_tagTopY = value;
			OnPropertyChanged("TagTopY");
		}
	}

	public string TagHatX
	{
		get
		{
			return _tagHatX;
		}
		set
		{
			_tagHatX = value;
			OnPropertyChanged("TagHatX");
		}
	}

	public string TagHatY
	{
		get
		{
			return _tagHatY;
		}
		set
		{
			_tagHatY = value;
			OnPropertyChanged("TagHatY");
		}
	}

	public string TagDist
	{
		get
		{
			return _tagDist;
		}
		set
		{
			_tagDist = value;
			OnPropertyChanged("TagDist");
		}
	}

	public string SelectedCreateSectionTypeName
	{
		get
		{
			return _selectedCreateSectionTypeName;
		}
		set
		{
			_selectedCreateSectionTypeName = value;
			OnPropertyChanged("SelectedCreateSectionTypeName");
		}
	}

	public string SelectedCreateViewTemplateName
	{
		get
		{
			return _selectedCreateViewTemplateName;
		}
		set
		{
			_selectedCreateViewTemplateName = value;
			OnPropertyChanged("SelectedCreateViewTemplateName");
		}
	}

	public int SelectedCreateScale
	{
		get
		{
			return _selectedCreateScale;
		}
		set
		{
			_selectedCreateScale = value;
			OnPropertyChanged("SelectedCreateScale");
		}
	}

	public double CreateFarClipOffsetMM
	{
		get
		{
			return _createFarClipOffsetMM;
		}
		set
		{
			_createFarClipOffsetMM = value;
			OnPropertyChanged("CreateFarClipOffsetMM");
		}
	}

	public double CreateCropAboveMM
	{
		get
		{
			return _createCropAboveMM;
		}
		set
		{
			_createCropAboveMM = value;
			OnPropertyChanged("CreateCropAboveMM");
		}
	}

	public double CreateCropBelowMM
	{
		get
		{
			return _createCropBelowMM;
		}
		set
		{
			_createCropBelowMM = value;
			OnPropertyChanged("CreateCropBelowMM");
		}
	}

	public bool IsPlaceOnSheet
	{
		get
		{
			return _isPlaceOnSheet;
		}
		set
		{
			_isPlaceOnSheet = value;
			OnPropertyChanged("IsPlaceOnSheet");
		}
	}

	public string SelectedCreateSheetNumber
	{
		get
		{
			return _selectedCreateSheetNumber;
		}
		set
		{
			_selectedCreateSheetNumber = value;
			OnPropertyChanged("SelectedCreateSheetNumber");
		}
	}

	public void CopyFrom(SlabSectionSettings source)
	{
		if (source != null)
		{
			SelectedDimTypeName = source.SelectedDimTypeName ?? "";
			SelectedLeftTagTypeName = source.SelectedLeftTagTypeName ?? "";
			SelectedRightTagTypeName = source.SelectedRightTagTypeName ?? "";
			IsDoubleLayerMode = source.IsDoubleLayerMode;
			TopTagOffsetMM = source.TopTagOffsetMM;
			BottomTagOffsetMM = source.BottomTagOffsetMM;
			HatTagOffsetMM = source.HatTagOffsetMM;
			TopMainTagOffsetMM = source.TopMainTagOffsetMM;
			BottomMainTagOffsetMM = source.BottomMainTagOffsetMM;
			LongitudinalTagShiftMM = source.LongitudinalTagShiftMM;
			BottomDimOffsetMM = source.BottomDimOffsetMM;
			TopDimOffsetMM = source.TopDimOffsetMM;
			ShoulderLengthMM = source.ShoulderLengthMM;
			MinSpanLimitMM = source.MinSpanLimitMM;
			LevelParameterName = source.LevelParameterName ?? "Partition";
			TagBottomX = source.TagBottomX ?? "Lop duoi X";
			TagBottomY = source.TagBottomY ?? "Lop duoi Y";
			TagTopX = source.TagTopX ?? "Lop tren X";
			TagTopY = source.TagTopY ?? "Lop tren Y";
			TagHatX = source.TagHatX ?? "Mu X";
			TagHatY = source.TagHatY ?? "Mu Y";
			TagDist = source.TagDist ?? "Cau tao";
			SelectedCreateSectionTypeName = source.SelectedCreateSectionTypeName ?? "";
			SelectedCreateViewTemplateName = source.SelectedCreateViewTemplateName ?? "";
			SelectedCreateScale = ((source.SelectedCreateScale <= 0) ? 50 : source.SelectedCreateScale);
			CreateFarClipOffsetMM = source.CreateFarClipOffsetMM;
			CreateCropAboveMM = source.CreateCropAboveMM;
			CreateCropBelowMM = source.CreateCropBelowMM;
			IsPlaceOnSheet = source.IsPlaceOnSheet;
			SelectedCreateSheetNumber = source.SelectedCreateSheetNumber ?? "";
		}
	}

	internal static bool nYVj6kQL2GD5c3fN5ObI()
	{
		return WBYgD4QL08X4Jhri9wac == null;
	}
}
