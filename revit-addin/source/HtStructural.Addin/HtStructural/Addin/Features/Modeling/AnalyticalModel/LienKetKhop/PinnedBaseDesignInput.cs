using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetKhop;

public sealed class PinnedBaseDesignInput : INotifyPropertyChanged
{
	private string _columnName = "CT1";

	private string _story = "Base";

	private string _sectionPresetName = "H318x248x5x10";

	private double _heightMm = 318.0;

	private double _flangeWidthMm = 248.0;

	private double _webThicknessMm = 5.0;

	private double _flangeThicknessMm = 10.0;

	private bool _isTapered;

	private double _plateLengthMm = 348.0;

	private double _plateWidthMm = 298.0;

	private double _plateThicknessMm = 20.0;

	private bool _isEndMilled;

	private double _groutThicknessMm = 50.0;

	private double _forceOffsetZMm;

	private bool _hasWebStiffener = true;

	private int _webStiffenerCount = 1;

	private double _webStiffenerSpacingMm = 150.0;

	private double _webStiffenerThicknessMm = 5.0;

	private double _webStiffenerHeightMm = 200.0;

	private double _webStiffenerWidthMm = 121.5;

	private bool _hasFlangeStiffener;

	private int _flangeStiffenerCount = 2;

	private double _flangeStiffenerSpacingMm = 150.0;

	private double _flangeStiffenerThicknessMm = 8.0;

	private double _flangeStiffenerHeightMm = 150.0;

	private double _flangeStiffenerWidthMm = 15.0;

	private PinnedBaseAnchorType _anchorType;

	private string _boltSizeName = "M20";

	private double _boltDiameterMm = 20.0;

	private double _boltAsaMm2 = 245.0;

	private string _anchorSteelName = "5.6";

	private double _anchorFyMpa = 300.0;

	private int _boltCountX = 2;

	private int _boltCountY = 2;

	private double _boltSpacingXMm = 150.0;

	private double _boltSpacingYMm = 100.0;

	private double _boltHoleDiameterMm = 26.0;

	private double _embedmentDepthMm = 500.0;

	private double _foundationEdgeDistanceMm = 250.0;

	private bool _hasWasherPlate = true;

	private double _washerPlateThicknessMm = 12.0;

	private int _boltsCompressionSideCount = 2;

	private PinnedBaseLoadNature _loadNature;

	private double _loadCyclesMillions = 2.0;

	private bool _useSp43ShearCheck;

	private bool _hasShearKey;

	private PinnedBaseShearKeyDirection _shearKeyDirection = PinnedBaseShearKeyDirection.Cross;

	private double _shearKeyWidthMm = 150.0;

	private double _shearKeyThicknessMm = 12.0;

	private double _shearKeyDepthMm = 120.0;

	private double _shearKeyWeldSizeMm = 8.0;

	private bool _shearKeyIgnoreFriction = true;

	private PinnedBaseWeldMethod _weldMethod;

	private string _weldRodName = "N42";

	private double _fwunMpa = 410.0;

	private double _weldSizeFlangeMm = 6.0;

	private double _weldSizeWebMm = 6.0;

	private double _weldSizeStiffenerMm = 4.0;

	private string _materialPresetName = "CCT38";

	private double _fyMpa = 240.0;

	private double _fuMpa = 380.0;

	private double _gammaM = 1.05;

	private double _gammaCColumn = 1.0;

	private string _concreteName = "B22.5";

	private double _rbMpa = 13.0;

	private double _rbtMpa = 0.975;

	private double _psiBearing = 1.0;

	private double _foundationWidthMm;

	private double _foundationLengthMm;

	private double _frictionCoefficient = 0.25;

	private double _gammaB = 1.0;

	private double _minPlateThicknessMm = 16.0;

	internal static object g2iYI86NJfXvFUjlhpTs;

	public ObservableCollection<PinnedBaseComboForce> Combos { get; private set; } = new ObservableCollection<PinnedBaseComboForce>();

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
			OnPropertyChanged("SectionText");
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
			OnPropertyChanged("SectionText");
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
			OnPropertyChanged("SectionText");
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
			OnPropertyChanged("SectionText");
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
			_webStiffenerCount = Math.Max(1, value);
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
			_flangeStiffenerCount = Math.Max(1, value);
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

	public PinnedBaseAnchorType AnchorType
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

	public int BoltCountX
	{
		get
		{
			return _boltCountX;
		}
		set
		{
			_boltCountX = Math.Max(1, value);
			OnPropertyChanged("BoltCountX");
			OnPropertyChanged("BoltCountTotal");
		}
	}

	public int BoltCountY
	{
		get
		{
			return _boltCountY;
		}
		set
		{
			_boltCountY = Math.Max(1, value);
			OnPropertyChanged("BoltCountY");
			OnPropertyChanged("BoltCountTotal");
		}
	}

	public int BoltCountTotal => _boltCountX * _boltCountY;

	public double BoltSpacingXMm
	{
		get
		{
			return _boltSpacingXMm;
		}
		set
		{
			_boltSpacingXMm = value;
			OnPropertyChanged("BoltSpacingXMm");
		}
	}

	public double BoltSpacingYMm
	{
		get
		{
			return _boltSpacingYMm;
		}
		set
		{
			_boltSpacingYMm = value;
			OnPropertyChanged("BoltSpacingYMm");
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

	public int BoltsCompressionSideCount
	{
		get
		{
			return _boltsCompressionSideCount;
		}
		set
		{
			_boltsCompressionSideCount = Math.Max(1, value);
			OnPropertyChanged("BoltsCompressionSideCount");
		}
	}

	public PinnedBaseLoadNature LoadNature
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

	public bool UseSp43ShearCheck
	{
		get
		{
			return _useSp43ShearCheck;
		}
		set
		{
			_useSp43ShearCheck = value;
			OnPropertyChanged("UseSp43ShearCheck");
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

	public PinnedBaseShearKeyDirection ShearKeyDirection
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

	public PinnedBaseWeldMethod WeldMethod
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

	public double FrictionCoefficient
	{
		get
		{
			return _frictionCoefficient;
		}
		set
		{
			_frictionCoefficient = value;
			OnPropertyChanged("FrictionCoefficient");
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
			_gammaB = value;
			OnPropertyChanged("GammaB");
		}
	}

	public double MinPlateThicknessMm
	{
		get
		{
			return _minPlateThicknessMm;
		}
		set
		{
			_minPlateThicknessMm = value;
			OnPropertyChanged("MinPlateThicknessMm");
		}
	}

	public string SectionText => $"H{HeightMm:0}x{FlangeWidthMm:0}x{WebThicknessMm:0.##}x{FlangeThicknessMm:0.##}";

	public string PlateText => $"{PlateLengthMm:0}x{PlateWidthMm:0}x{PlateThicknessMm:0}";

	public string BoltText => $"{BoltCountTotal}-{BoltSizeName}";

	public event PropertyChangedEventHandler PropertyChanged;

	public List<Tuple<double, double>> GetBoltCoordinates()
	{
		List<Tuple<double, double>> list = new List<Tuple<double, double>>();
		for (int i = 0; i < BoltCountX; i++)
		{
			double item = ((double)i - (double)(BoltCountX - 1) / 2.0) * BoltSpacingXMm;
			for (int j = 0; j < BoltCountY; j++)
			{
				double item2 = ((double)j - (double)(BoltCountY - 1) / 2.0) * BoltSpacingYMm;
				list.Add(Tuple.Create(item, item2));
			}
		}
		return list;
	}

	public List<double> GetWebStiffenerPositionsY()
	{
		List<double> list = new List<double>();
		if (HasWebStiffener)
		{
			for (int i = 0; i < WebStiffenerCount; i++)
			{
				list.Add(((double)i - (double)(WebStiffenerCount - 1) / 2.0) * WebStiffenerSpacingMm);
			}
			return list;
		}
		return list;
	}

	public List<double> GetFlangeStiffenerPositionsX()
	{
		List<double> list = new List<double>();
		if (HasFlangeStiffener)
		{
			for (int i = 0; i < FlangeStiffenerCount; i++)
			{
				list.Add(((double)i - (double)(FlangeStiffenerCount - 1) / 2.0) * FlangeStiffenerSpacingMm);
			}
			return list;
		}
		return list;
	}

	public void ApplyConnectionSettingsFrom(PinnedBaseDesignInput src)
	{
		if (src != null && this != src)
		{
			PlateLengthMm = src.PlateLengthMm;
			PlateWidthMm = src.PlateWidthMm;
			PlateThicknessMm = src.PlateThicknessMm;
			IsEndMilled = src.IsEndMilled;
			GroutThicknessMm = src.GroutThicknessMm;
			ForceOffsetZMm = src.ForceOffsetZMm;
			MinPlateThicknessMm = src.MinPlateThicknessMm;
			HasWebStiffener = src.HasWebStiffener;
			WebStiffenerCount = src.WebStiffenerCount;
			WebStiffenerSpacingMm = src.WebStiffenerSpacingMm;
			WebStiffenerThicknessMm = src.WebStiffenerThicknessMm;
			WebStiffenerHeightMm = src.WebStiffenerHeightMm;
			WebStiffenerWidthMm = src.WebStiffenerWidthMm;
			HasFlangeStiffener = src.HasFlangeStiffener;
			FlangeStiffenerCount = src.FlangeStiffenerCount;
			FlangeStiffenerSpacingMm = src.FlangeStiffenerSpacingMm;
			FlangeStiffenerThicknessMm = src.FlangeStiffenerThicknessMm;
			FlangeStiffenerHeightMm = src.FlangeStiffenerHeightMm;
			FlangeStiffenerWidthMm = src.FlangeStiffenerWidthMm;
			AnchorType = src.AnchorType;
			BoltSizeName = src.BoltSizeName;
			BoltDiameterMm = src.BoltDiameterMm;
			BoltAsaMm2 = src.BoltAsaMm2;
			AnchorSteelName = src.AnchorSteelName;
			AnchorFyMpa = src.AnchorFyMpa;
			BoltCountX = src.BoltCountX;
			BoltCountY = src.BoltCountY;
			BoltSpacingXMm = src.BoltSpacingXMm;
			BoltSpacingYMm = src.BoltSpacingYMm;
			BoltHoleDiameterMm = src.BoltHoleDiameterMm;
			EmbedmentDepthMm = src.EmbedmentDepthMm;
			FoundationEdgeDistanceMm = src.FoundationEdgeDistanceMm;
			HasWasherPlate = src.HasWasherPlate;
			WasherPlateThicknessMm = src.WasherPlateThicknessMm;
			BoltsCompressionSideCount = src.BoltsCompressionSideCount;
			LoadNature = src.LoadNature;
			LoadCyclesMillions = src.LoadCyclesMillions;
			UseSp43ShearCheck = src.UseSp43ShearCheck;
			HasShearKey = src.HasShearKey;
			ShearKeyDirection = src.ShearKeyDirection;
			ShearKeyWidthMm = src.ShearKeyWidthMm;
			ShearKeyThicknessMm = src.ShearKeyThicknessMm;
			ShearKeyDepthMm = src.ShearKeyDepthMm;
			ShearKeyWeldSizeMm = src.ShearKeyWeldSizeMm;
			ShearKeyIgnoreFriction = src.ShearKeyIgnoreFriction;
			WeldMethod = src.WeldMethod;
			WeldRodName = src.WeldRodName;
			FwunMpa = src.FwunMpa;
			WeldSizeFlangeMm = src.WeldSizeFlangeMm;
			WeldSizeWebMm = src.WeldSizeWebMm;
			WeldSizeStiffenerMm = src.WeldSizeStiffenerMm;
			MaterialPresetName = src.MaterialPresetName;
			FyMpa = src.FyMpa;
			FuMpa = src.FuMpa;
			GammaM = src.GammaM;
			GammaCColumn = src.GammaCColumn;
			ConcreteName = src.ConcreteName;
			RbMpa = src.RbMpa;
			RbtMpa = src.RbtMpa;
			PsiBearing = src.PsiBearing;
			FoundationWidthMm = src.FoundationWidthMm;
			FoundationLengthMm = src.FoundationLengthMm;
			FrictionCoefficient = src.FrictionCoefficient;
			GammaB = src.GammaB;
		}
	}

	public PinnedBaseDesignInput Clone()
	{
		PinnedBaseDesignInput pinnedBaseDesignInput = (PinnedBaseDesignInput)MemberwiseClone();
		pinnedBaseDesignInput.PropertyChanged = null;
		pinnedBaseDesignInput.Combos = new ObservableCollection<PinnedBaseComboForce>(Combos.Select((PinnedBaseComboForce f) => new PinnedBaseComboForce
		{
			ComboName = f.ComboName,
			AxialKn = f.AxialKn,
			ShearXKn = f.ShearXKn,
			ShearYKn = f.ShearYKn,
			MomentXKnm = f.MomentXKnm,
			MomentYKnm = f.MomentYKnm,
			TorsionKnm = f.TorsionKnm
		}));
		return pinnedBaseDesignInput;
	}

	private void OnPropertyChanged([CallerMemberName] string propName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	internal static bool vNhrZ66NDrcpaX7YR14X()
	{
		return g2iYI86NJfXvFUjlhpTs == null;
	}
}
