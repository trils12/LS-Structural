using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetNgam;

public sealed class FixedBaseDesignInput : INotifyPropertyChanged
{
	private string _columnName = "CT1";

	private string _story = "Base";

	private string _sectionPresetName = "H450x200x6x12";

	private double _heightMm = 450.0;

	private double _flangeWidthMm = 200.0;

	private double _webThicknessMm = 6.0;

	private double _flangeThicknessMm = 12.0;

	private bool _isTapered;

	private double _plateLengthMm = 710.0;

	private double _plateWidthMm = 212.0;

	private double _plateThicknessMm = 25.0;

	private bool _isEndMilled;

	private double _groutThicknessMm = 50.0;

	private double _forceOffsetZMm;

	private bool _hasWebStiffener;

	private int _webStiffenerCount = 1;

	private double _webStiffenerSpacingMm = 150.0;

	private double _webStiffenerThicknessMm = 6.0;

	private double _webStiffenerHeightMm = 200.0;

	private double _webStiffenerWidthMm = 97.0;

	private bool _hasFlangeStiffener = true;

	private int _flangeStiffenerCount = 2;

	private double _flangeStiffenerSpacingMm = 130.0;

	private double _flangeStiffenerThicknessMm = 6.0;

	private double _flangeStiffenerHeightMm = 200.0;

	private double _flangeStiffenerWidthMm = 130.0;

	private double _flangeStiffenerWeldSizeMm = 6.0;

	private FixedBaseAnchorType _anchorType;

	private string _boltSizeName = "M24";

	private double _boltDiameterMm = 24.0;

	private double _boltAsaMm2 = 353.0;

	private string _anchorSteelName = "5.6";

	private double _anchorFyMpa = 300.0;

	private int _boltCountPerSide = 4;

	private int _boltRowCountPerSide = 2;

	private double _boltRow1OffsetMm = 145.0;

	private double _boltRow2OffsetMm = 295.0;

	private double _boltSpacingTransverseMm = 120.0;

	private double _boltHoleDiameterMm = 30.0;

	private double _embedmentDepthMm = 600.0;

	private double _foundationEdgeDistanceMm = 250.0;

	private bool _hasWasherPlate = true;

	private double _washerPlateThicknessMm = 14.0;

	private FixedBaseLoadNature _loadNature;

	private double _loadCyclesMillions = 2.0;

	private bool _hasShearKey;

	private FixedBaseShearKeyDirection _shearKeyDirection;

	private double _shearKeyWidthMm = 150.0;

	private double _shearKeyThicknessMm = 12.0;

	private double _shearKeyDepthMm = 120.0;

	private double _shearKeyWeldSizeMm = 8.0;

	private bool _shearKeyIgnoreFriction = true;

	private FixedBaseWeldMethod _weldMethod;

	private string _weldRodName = "N42";

	private double _fwunMpa = 410.0;

	private double _weldSizeFlangeMm = 8.0;

	private double _weldSizeWebMm = 8.0;

	private double _weldSizeStiffenerMm = 6.0;

	private string _materialPresetName = "CCT38";

	private double _fyMpa = 240.0;

	private double _fuMpa = 380.0;

	private double _gammaM = 1.05;

	private double _gammaCColumn = 1.0;

	private string _concreteName = "B22.5";

	private double _rbMpa = 13.0;

	private double _rbtMpa = 0.975;

	private double _psiBearing = 0.75;

	private double _rBlocMpa = 14.5;

	private double _foundationWidthMm = 1000.0;

	private double _foundationLengthMm = 1200.0;

	private static object msJKPH6mK3tetC96m9CT;

	public string ColumnName
	{
		get
		{
			return _columnName;
		}
		set
		{
			_columnName = value;
			OnPropertyChanged("ColumnName");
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
			_story = value;
			OnPropertyChanged("Story");
		}
	}

	public string SectionPresetName
	{
		get
		{
			return _sectionPresetName;
		}
		set
		{
			_sectionPresetName = value;
			OnPropertyChanged("SectionPresetName");
		}
	}

	public double HeightMm
	{
		get
		{
			return _heightMm;
		}
		set
		{
			_heightMm = value;
			OnPropertyChanged("HeightMm");
		}
	}

	public double FlangeWidthMm
	{
		get
		{
			return _flangeWidthMm;
		}
		set
		{
			_flangeWidthMm = value;
			OnPropertyChanged("FlangeWidthMm");
		}
	}

	public double WebThicknessMm
	{
		get
		{
			return _webThicknessMm;
		}
		set
		{
			_webThicknessMm = value;
			OnPropertyChanged("WebThicknessMm");
		}
	}

	public double FlangeThicknessMm
	{
		get
		{
			return _flangeThicknessMm;
		}
		set
		{
			_flangeThicknessMm = value;
			OnPropertyChanged("FlangeThicknessMm");
		}
	}

	public bool IsTapered
	{
		get
		{
			return _isTapered;
		}
		set
		{
			_isTapered = value;
			OnPropertyChanged("IsTapered");
		}
	}

	public double PlateLengthMm
	{
		get
		{
			return _plateLengthMm;
		}
		set
		{
			_plateLengthMm = value;
			OnPropertyChanged("PlateLengthMm");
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
			_plateWidthMm = value;
			OnPropertyChanged("PlateWidthMm");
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
			_plateThicknessMm = value;
			OnPropertyChanged("PlateThicknessMm");
		}
	}

	public bool IsEndMilled
	{
		get
		{
			return _isEndMilled;
		}
		set
		{
			_isEndMilled = value;
			OnPropertyChanged("IsEndMilled");
		}
	}

	public double GroutThicknessMm
	{
		get
		{
			return _groutThicknessMm;
		}
		set
		{
			_groutThicknessMm = value;
			OnPropertyChanged("GroutThicknessMm");
		}
	}

	public double ForceOffsetZMm
	{
		get
		{
			return _forceOffsetZMm;
		}
		set
		{
			_forceOffsetZMm = value;
			OnPropertyChanged("ForceOffsetZMm");
		}
	}

	public bool HasWebStiffener
	{
		get
		{
			return _hasWebStiffener;
		}
		set
		{
			_hasWebStiffener = value;
			OnPropertyChanged("HasWebStiffener");
		}
	}

	public int WebStiffenerCount
	{
		get
		{
			return _webStiffenerCount;
		}
		set
		{
			_webStiffenerCount = value;
			OnPropertyChanged("WebStiffenerCount");
		}
	}

	public double WebStiffenerSpacingMm
	{
		get
		{
			return _webStiffenerSpacingMm;
		}
		set
		{
			_webStiffenerSpacingMm = value;
			OnPropertyChanged("WebStiffenerSpacingMm");
		}
	}

	public double WebStiffenerThicknessMm
	{
		get
		{
			return _webStiffenerThicknessMm;
		}
		set
		{
			_webStiffenerThicknessMm = value;
			OnPropertyChanged("WebStiffenerThicknessMm");
		}
	}

	public double WebStiffenerHeightMm
	{
		get
		{
			return _webStiffenerHeightMm;
		}
		set
		{
			_webStiffenerHeightMm = value;
			OnPropertyChanged("WebStiffenerHeightMm");
		}
	}

	public double WebStiffenerWidthMm
	{
		get
		{
			return _webStiffenerWidthMm;
		}
		set
		{
			_webStiffenerWidthMm = value;
			OnPropertyChanged("WebStiffenerWidthMm");
		}
	}

	public bool HasFlangeStiffener
	{
		get
		{
			return _hasFlangeStiffener;
		}
		set
		{
			_hasFlangeStiffener = value;
			OnPropertyChanged("HasFlangeStiffener");
		}
	}

	public int FlangeStiffenerCount
	{
		get
		{
			return _flangeStiffenerCount;
		}
		set
		{
			_flangeStiffenerCount = value;
			OnPropertyChanged("FlangeStiffenerCount");
		}
	}

	public double FlangeStiffenerSpacingMm
	{
		get
		{
			return _flangeStiffenerSpacingMm;
		}
		set
		{
			_flangeStiffenerSpacingMm = value;
			OnPropertyChanged("FlangeStiffenerSpacingMm");
		}
	}

	public double FlangeStiffenerThicknessMm
	{
		get
		{
			return _flangeStiffenerThicknessMm;
		}
		set
		{
			_flangeStiffenerThicknessMm = value;
			OnPropertyChanged("FlangeStiffenerThicknessMm");
		}
	}

	public double FlangeStiffenerHeightMm
	{
		get
		{
			return _flangeStiffenerHeightMm;
		}
		set
		{
			_flangeStiffenerHeightMm = value;
			OnPropertyChanged("FlangeStiffenerHeightMm");
		}
	}

	public double FlangeStiffenerWidthMm
	{
		get
		{
			return _flangeStiffenerWidthMm;
		}
		set
		{
			_flangeStiffenerWidthMm = value;
			OnPropertyChanged("FlangeStiffenerWidthMm");
		}
	}

	public double FlangeStiffenerWeldSizeMm
	{
		get
		{
			return _flangeStiffenerWeldSizeMm;
		}
		set
		{
			_flangeStiffenerWeldSizeMm = value;
			OnPropertyChanged("FlangeStiffenerWeldSizeMm");
		}
	}

	public FixedBaseAnchorType AnchorType
	{
		get
		{
			return _anchorType;
		}
		set
		{
			_anchorType = value;
			OnPropertyChanged("AnchorType");
		}
	}

	public string BoltSizeName
	{
		get
		{
			return _boltSizeName;
		}
		set
		{
			_boltSizeName = value;
			OnPropertyChanged("BoltSizeName");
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
			_boltDiameterMm = value;
			OnPropertyChanged("BoltDiameterMm");
		}
	}

	public double BoltAsaMm2
	{
		get
		{
			return _boltAsaMm2;
		}
		set
		{
			_boltAsaMm2 = value;
			OnPropertyChanged("BoltAsaMm2");
		}
	}

	public string AnchorSteelName
	{
		get
		{
			return _anchorSteelName;
		}
		set
		{
			_anchorSteelName = value;
			OnPropertyChanged("AnchorSteelName");
		}
	}

	public double AnchorFyMpa
	{
		get
		{
			return _anchorFyMpa;
		}
		set
		{
			_anchorFyMpa = value;
			OnPropertyChanged("AnchorFyMpa");
		}
	}

	public int BoltCountPerSide
	{
		get
		{
			return _boltCountPerSide;
		}
		set
		{
			_boltCountPerSide = value;
			OnPropertyChanged("BoltCountPerSide");
		}
	}

	public int BoltRowCountPerSide
	{
		get
		{
			return _boltRowCountPerSide;
		}
		set
		{
			_boltRowCountPerSide = value;
			OnPropertyChanged("BoltRowCountPerSide");
		}
	}

	public double BoltRow1OffsetMm
	{
		get
		{
			return _boltRow1OffsetMm;
		}
		set
		{
			_boltRow1OffsetMm = value;
			OnPropertyChanged("BoltRow1OffsetMm");
		}
	}

	public double BoltRow2OffsetMm
	{
		get
		{
			return _boltRow2OffsetMm;
		}
		set
		{
			_boltRow2OffsetMm = value;
			OnPropertyChanged("BoltRow2OffsetMm");
		}
	}

	public double BoltSpacingTransverseMm
	{
		get
		{
			return _boltSpacingTransverseMm;
		}
		set
		{
			_boltSpacingTransverseMm = value;
			OnPropertyChanged("BoltSpacingTransverseMm");
		}
	}

	public double BoltHoleDiameterMm
	{
		get
		{
			return _boltHoleDiameterMm;
		}
		set
		{
			_boltHoleDiameterMm = value;
			OnPropertyChanged("BoltHoleDiameterMm");
		}
	}

	public double EmbedmentDepthMm
	{
		get
		{
			return _embedmentDepthMm;
		}
		set
		{
			_embedmentDepthMm = value;
			OnPropertyChanged("EmbedmentDepthMm");
		}
	}

	public double FoundationEdgeDistanceMm
	{
		get
		{
			return _foundationEdgeDistanceMm;
		}
		set
		{
			_foundationEdgeDistanceMm = value;
			OnPropertyChanged("FoundationEdgeDistanceMm");
		}
	}

	public bool HasWasherPlate
	{
		get
		{
			return _hasWasherPlate;
		}
		set
		{
			_hasWasherPlate = value;
			OnPropertyChanged("HasWasherPlate");
		}
	}

	public double WasherPlateThicknessMm
	{
		get
		{
			return _washerPlateThicknessMm;
		}
		set
		{
			_washerPlateThicknessMm = value;
			OnPropertyChanged("WasherPlateThicknessMm");
		}
	}

	public FixedBaseLoadNature LoadNature
	{
		get
		{
			return _loadNature;
		}
		set
		{
			_loadNature = value;
			OnPropertyChanged("LoadNature");
		}
	}

	public double LoadCyclesMillions
	{
		get
		{
			return _loadCyclesMillions;
		}
		set
		{
			_loadCyclesMillions = value;
			OnPropertyChanged("LoadCyclesMillions");
		}
	}

	public bool HasShearKey
	{
		get
		{
			return _hasShearKey;
		}
		set
		{
			_hasShearKey = value;
			OnPropertyChanged("HasShearKey");
		}
	}

	public FixedBaseShearKeyDirection ShearKeyDirection
	{
		get
		{
			return _shearKeyDirection;
		}
		set
		{
			_shearKeyDirection = value;
			OnPropertyChanged("ShearKeyDirection");
		}
	}

	public double ShearKeyWidthMm
	{
		get
		{
			return _shearKeyWidthMm;
		}
		set
		{
			_shearKeyWidthMm = value;
			OnPropertyChanged("ShearKeyWidthMm");
		}
	}

	public double ShearKeyThicknessMm
	{
		get
		{
			return _shearKeyThicknessMm;
		}
		set
		{
			_shearKeyThicknessMm = value;
			OnPropertyChanged("ShearKeyThicknessMm");
		}
	}

	public double ShearKeyDepthMm
	{
		get
		{
			return _shearKeyDepthMm;
		}
		set
		{
			_shearKeyDepthMm = value;
			OnPropertyChanged("ShearKeyDepthMm");
		}
	}

	public double ShearKeyWeldSizeMm
	{
		get
		{
			return _shearKeyWeldSizeMm;
		}
		set
		{
			_shearKeyWeldSizeMm = value;
			OnPropertyChanged("ShearKeyWeldSizeMm");
		}
	}

	public bool ShearKeyIgnoreFriction
	{
		get
		{
			return _shearKeyIgnoreFriction;
		}
		set
		{
			_shearKeyIgnoreFriction = value;
			OnPropertyChanged("ShearKeyIgnoreFriction");
		}
	}

	public FixedBaseWeldMethod WeldMethod
	{
		get
		{
			return _weldMethod;
		}
		set
		{
			_weldMethod = value;
			OnPropertyChanged("WeldMethod");
		}
	}

	public string WeldRodName
	{
		get
		{
			return _weldRodName;
		}
		set
		{
			_weldRodName = value;
			OnPropertyChanged("WeldRodName");
		}
	}

	public double FwunMpa
	{
		get
		{
			return _fwunMpa;
		}
		set
		{
			_fwunMpa = value;
			OnPropertyChanged("FwunMpa");
		}
	}

	public double WeldSizeFlangeMm
	{
		get
		{
			return _weldSizeFlangeMm;
		}
		set
		{
			_weldSizeFlangeMm = value;
			OnPropertyChanged("WeldSizeFlangeMm");
		}
	}

	public double WeldSizeWebMm
	{
		get
		{
			return _weldSizeWebMm;
		}
		set
		{
			_weldSizeWebMm = value;
			OnPropertyChanged("WeldSizeWebMm");
		}
	}

	public double WeldSizeStiffenerMm
	{
		get
		{
			return _weldSizeStiffenerMm;
		}
		set
		{
			_weldSizeStiffenerMm = value;
			OnPropertyChanged("WeldSizeStiffenerMm");
		}
	}

	public string MaterialPresetName
	{
		get
		{
			return _materialPresetName;
		}
		set
		{
			_materialPresetName = value;
			OnPropertyChanged("MaterialPresetName");
		}
	}

	public double FyMpa
	{
		get
		{
			return _fyMpa;
		}
		set
		{
			_fyMpa = value;
			OnPropertyChanged("FyMpa");
		}
	}

	public double FuMpa
	{
		get
		{
			return _fuMpa;
		}
		set
		{
			_fuMpa = value;
			OnPropertyChanged("FuMpa");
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
			_gammaM = value;
			OnPropertyChanged("GammaM");
		}
	}

	public double GammaCColumn
	{
		get
		{
			return _gammaCColumn;
		}
		set
		{
			_gammaCColumn = value;
			OnPropertyChanged("GammaCColumn");
		}
	}

	public string ConcreteName
	{
		get
		{
			return _concreteName;
		}
		set
		{
			_concreteName = value;
			OnPropertyChanged("ConcreteName");
		}
	}

	public double RbMpa
	{
		get
		{
			return _rbMpa;
		}
		set
		{
			_rbMpa = value;
			OnPropertyChanged("RbMpa");
		}
	}

	public double RbtMpa
	{
		get
		{
			return _rbtMpa;
		}
		set
		{
			_rbtMpa = value;
			OnPropertyChanged("RbtMpa");
		}
	}

	public double PsiBearing
	{
		get
		{
			return _psiBearing;
		}
		set
		{
			_psiBearing = value;
			OnPropertyChanged("PsiBearing");
		}
	}

	public double RBlocMpa
	{
		get
		{
			return _rBlocMpa;
		}
		set
		{
			_rBlocMpa = value;
			OnPropertyChanged("RBlocMpa");
		}
	}

	public double FoundationWidthMm
	{
		get
		{
			return _foundationWidthMm;
		}
		set
		{
			_foundationWidthMm = value;
			OnPropertyChanged("FoundationWidthMm");
		}
	}

	public double FoundationLengthMm
	{
		get
		{
			return _foundationLengthMm;
		}
		set
		{
			_foundationLengthMm = value;
			OnPropertyChanged("FoundationLengthMm");
		}
	}

	public double AnchorGroupCentroidC
	{
		get
		{
			if (_boltRowCountPerSide > 1)
			{
				return (_boltRow1OffsetMm + _boltRow2OffsetMm) / 2.0;
			}
			return _boltRow1OffsetMm;
		}
	}

	public int TotalBoltCount => _boltCountPerSide * 2;

	public ObservableCollection<FixedBaseComboForce> Combos { get; } = new ObservableCollection<FixedBaseComboForce>();

	public event PropertyChangedEventHandler PropertyChanged;

	private void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public FixedBaseDesignInput Clone()
	{
		return (FixedBaseDesignInput)MemberwiseClone();
	}

	internal static bool SlxFFn6mEhlT6K3pegud()
	{
		return msJKPH6mK3tetC96m9CT == null;
	}
}
