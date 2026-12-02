using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class BeamBatchItem : INotifyPropertyChanged
{
	private BeamAnalysisMode _analysisMode;

	private bool _isSelected;

	private string _revitBeamName = string.Empty;

	private string _comboName = string.Empty;

	private string _etabsName = string.Empty;

	private bool _isFirstInGroup;

	private string _groupName = string.Empty;

	private string _groupDetailName = string.Empty;

	private double _b;

	private double _h;

	private string _location = "Mid";

	private double _momentTop;

	private double _momentBot;

	private double _shearQ;

	private double _momentServiceSTop;

	private double _momentServiceSBot;

	private double _momentServiceLTop;

	private double _momentServiceLBot;

	private double _spanLength = 4000.0;

	private double[] _m3_7Points_Sls;

	private double[] _m3_7Points_Long;

	private double _asRequiredTop;

	private double _asRequiredBot;

	private double _qswRequired;

	private string _rebarProvidedTop = "";

	private double _asProvidedTopArea;

	private string _rebarProvidedBot = "";

	private double _asProvidedBotArea;

	private string _stirrupProvided;

	private int _stirrupLegs = 2;

	private int _stirrupDiam = 8;

	private int _stirrupSpacing = 150;

	private double _quProvided;

	private bool _isPassTop;

	private bool _isPassBot;

	private bool _isPassShear;

	private string _serviceabilityStatus = "N/A";

	private double _cover = 30.0;

	private double _aCalcTop = 50.0;

	private EffectiveDepthMethod _depthMethod;

	private double _fixedAValue = 40.0;

	private double _aCalcBot = 50.0;

	private double _crackWidthTop;

	private double _crackWidthBot;

	private bool _isPassCrackTop = true;

	private bool _isPassCrackBot = true;

	private bool _isPassCrack = true;

	private bool _isUpdatingParts;

	[CompilerGenerated]
	private static string DefaultTopAddL1__BackingField;

	[CompilerGenerated]
	private static string DefaultTopAddL2__BackingField;

	[CompilerGenerated]
	private static string DefaultTopAddL3__BackingField;

	[CompilerGenerated]
	private static string DefaultBotAddL1__BackingField;

	[CompilerGenerated]
	private static string DefaultBotAddL2__BackingField;

	[CompilerGenerated]
	private static string DefaultBotAddL3__BackingField;

	private string _topCS = "";

	private string _topAddL1 = "";

	private string _topAddL2 = "";

	private string _topAddL3 = "";

	private string _botCS = "";

	private string _botAddL1 = "";

	private string _botAddL2 = "";

	private string _botAddL3 = "";

	internal static object KFI2AH6ShgBxCsScouA8;

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double Z1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public double Z2 { get; set; }

	public BeamAnalysisMode AnalysisMode
	{
		get
		{
			return _analysisMode;
		}
		set
		{
			if (_analysisMode != value)
			{
				_analysisMode = value;
				OnPropertyChanged("AnalysisMode");
				OnPropertyChanged("AnalysisModeDisplay");
			}
		}
	}

	public string ForceComponentInfo { get; set; } = "";

	public string AnalysisModeDisplay => AnalysisMode switch
	{
		BeamAnalysisMode.FoundationSafe => "Dầm móng / SAFE", 
		BeamAnalysisMode.StandardEtabs => "Dầm thường / ETABS", 
		BeamAnalysisMode.FoundationEtabs => "Dầm móng / ETABS", 
		_ => "Chưa xác định", 
	};

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public string StoryName { get; set; } = "";

	public string RevitBeamName
	{
		get
		{
			return _revitBeamName;
		}
		set
		{
			_revitBeamName = value;
			OnPropertyChanged("RevitBeamName");
		}
	}

	public string ComboName
	{
		get
		{
			return _comboName;
		}
		set
		{
			_comboName = value;
			OnPropertyChanged("ComboName");
		}
	}

	public string EtabsName
	{
		get
		{
			return _etabsName;
		}
		set
		{
			_etabsName = value;
			OnPropertyChanged("EtabsName");
		}
	}

	public bool IsFirstInGroup
	{
		get
		{
			return _isFirstInGroup;
		}
		set
		{
			_isFirstInGroup = value;
			OnPropertyChanged("IsFirstInGroup");
		}
	}

	public string GroupName
	{
		get
		{
			return _groupName;
		}
		set
		{
			_groupName = value;
			OnPropertyChanged("GroupName");
		}
	}

	public string GroupDetailName
	{
		get
		{
			return _groupDetailName;
		}
		set
		{
			_groupDetailName = value;
			OnPropertyChanged("GroupDetailName");
		}
	}

	public double b
	{
		get
		{
			return _b;
		}
		set
		{
			_b = value;
			OnPropertyChanged("b");
		}
	}

	public double h
	{
		get
		{
			return _h;
		}
		set
		{
			_h = value;
			OnPropertyChanged("h");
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
			_location = value;
			OnPropertyChanged("Location");
		}
	}

	public double MomentTop
	{
		get
		{
			return _momentTop;
		}
		set
		{
			_momentTop = value;
			OnPropertyChanged("MomentTop");
			OnPropertyChanged("AsRequiredTopWithMoment");
		}
	}

	public double MomentBot
	{
		get
		{
			return _momentBot;
		}
		set
		{
			_momentBot = value;
			OnPropertyChanged("MomentBot");
			OnPropertyChanged("AsRequiredBotWithMoment");
		}
	}

	public double ShearQ
	{
		get
		{
			return _shearQ;
		}
		set
		{
			if (Math.Abs(_shearQ - value) >= 0.0001)
			{
				_shearQ = value;
				OnPropertyChanged("ShearQ");
				EvaluateStirrupCapacity();
			}
		}
	}

	public double MomentServiceSTop
	{
		get
		{
			return _momentServiceSTop;
		}
		set
		{
			_momentServiceSTop = value;
			OnPropertyChanged("MomentServiceSTop");
		}
	}

	public double MomentServiceSBot
	{
		get
		{
			return _momentServiceSBot;
		}
		set
		{
			_momentServiceSBot = value;
			OnPropertyChanged("MomentServiceSBot");
		}
	}

	public double MomentServiceLTop
	{
		get
		{
			return _momentServiceLTop;
		}
		set
		{
			_momentServiceLTop = value;
			OnPropertyChanged("MomentServiceLTop");
		}
	}

	public double MomentServiceLBot
	{
		get
		{
			return _momentServiceLBot;
		}
		set
		{
			_momentServiceLBot = value;
			OnPropertyChanged("MomentServiceLBot");
		}
	}

	public double SpanLength
	{
		get
		{
			return _spanLength;
		}
		set
		{
			_spanLength = value;
			OnPropertyChanged("SpanLength");
		}
	}

	public double[] M3_7Points_Sls
	{
		get
		{
			return _m3_7Points_Sls;
		}
		set
		{
			_m3_7Points_Sls = value;
			OnPropertyChanged("M3_7Points_Sls");
		}
	}

	public double[] M3_7Points_Long
	{
		get
		{
			return _m3_7Points_Long;
		}
		set
		{
			_m3_7Points_Long = value;
			OnPropertyChanged("M3_7Points_Long");
		}
	}

	public double AsRequiredTop
	{
		get
		{
			return _asRequiredTop;
		}
		set
		{
			_asRequiredTop = value;
			OnPropertyChanged("AsRequiredTop");
			OnPropertyChanged("AsRequiredTopWithMoment");
			EvaluatePassFail();
		}
	}

	public double AsRequiredBot
	{
		get
		{
			return _asRequiredBot;
		}
		set
		{
			_asRequiredBot = value;
			OnPropertyChanged("AsRequiredBot");
			OnPropertyChanged("AsRequiredBotWithMoment");
			EvaluatePassFail();
		}
	}

	public string AsRequiredTopWithMoment => $"{AsRequiredTop:F2} / {Math.Round(MomentTop, 1)}";

	public string AsRequiredBotWithMoment => $"{AsRequiredBot:F2} / {Math.Round(MomentBot, 1)}";

	public double QswRequired
	{
		get
		{
			return _qswRequired;
		}
		set
		{
			_qswRequired = value;
			OnPropertyChanged("QswRequired");
		}
	}

	public string RebarProvidedTop
	{
		get
		{
			return _rebarProvidedTop;
		}
		set
		{
			if (_rebarProvidedTop != value)
			{
				_rebarProvidedTop = value;
				OnPropertyChanged("RebarProvidedTop");
				UpdatePartsFromRebarProvidedTop();
				RecalculateAsProvidedTop();
				ACalcTop = CalculateEffectiveCover(value, isTop: true);
				EvaluatePassFail();
			}
		}
	}

	public double AsProvidedTopArea
	{
		get
		{
			return _asProvidedTopArea;
		}
		set
		{
			_asProvidedTopArea = value;
			OnPropertyChanged("AsProvidedTopArea");
			EvaluatePassFail();
		}
	}

	public string RebarProvidedBot
	{
		get
		{
			return _rebarProvidedBot;
		}
		set
		{
			if (_rebarProvidedBot != value)
			{
				_rebarProvidedBot = value;
				OnPropertyChanged("RebarProvidedBot");
				UpdatePartsFromRebarProvidedBot();
				AsProvidedBotArea = ParseRebarArea(value);
				ACalcBot = CalculateEffectiveCover(value, isTop: false);
				EvaluatePassFail();
			}
		}
	}

	public double AsProvidedBotArea
	{
		get
		{
			return _asProvidedBotArea;
		}
		set
		{
			_asProvidedBotArea = value;
			OnPropertyChanged("AsProvidedBotArea");
			EvaluatePassFail();
		}
	}

	public double Rbt { get; set; } = 1.05;

	public double Rsw { get; set; } = 170.0;

	public string StirrupProvided
	{
		get
		{
			return _stirrupProvided;
		}
		set
		{
			if (_stirrupProvided != value)
			{
				_stirrupProvided = value;
				OnPropertyChanged("StirrupProvided");
				ParseAndUpdateStirrupProperties(value);
			}
		}
	}

	public int StirrupLegs
	{
		get
		{
			return _stirrupLegs;
		}
		set
		{
			if (_stirrupLegs != value)
			{
				_stirrupLegs = value;
				OnPropertyChanged("StirrupLegs");
				EvaluateStirrupCapacity();
			}
		}
	}

	public double MomentMax => Math.Max(Math.Abs(MomentTop), Math.Abs(MomentBot));

	public double AsProvidedMax => Math.Max(AsProvidedTopArea, AsProvidedBotArea);

	public string RebarSummary => "T: " + RebarProvidedTop + " | B: " + RebarProvidedBot;

	public double MomentServiceSMax => Math.Max(Math.Abs(MomentServiceSTop), Math.Abs(MomentServiceSBot));

	public double MomentServiceLMax => Math.Max(Math.Abs(MomentServiceLTop), Math.Abs(MomentServiceLBot));

	public int StirrupDiam
	{
		get
		{
			return _stirrupDiam;
		}
		set
		{
			if (_stirrupDiam != value)
			{
				_stirrupDiam = value;
				OnPropertyChanged("StirrupDiam");
				EvaluateStirrupCapacity();
				RecalculateACalc();
			}
		}
	}

	public int StirrupSpacing
	{
		get
		{
			return _stirrupSpacing;
		}
		set
		{
			if (_stirrupSpacing != value)
			{
				_stirrupSpacing = value;
				OnPropertyChanged("StirrupSpacing");
				EvaluateStirrupCapacity();
			}
		}
	}

	public double QuProvided
	{
		get
		{
			return _quProvided;
		}
		set
		{
			_quProvided = value;
			OnPropertyChanged("QuProvided");
		}
	}

	public bool IsPassTop
	{
		get
		{
			return _isPassTop;
		}
		set
		{
			_isPassTop = value;
			OnPropertyChanged("IsPassTop");
		}
	}

	public bool IsPassBot
	{
		get
		{
			return _isPassBot;
		}
		set
		{
			_isPassBot = value;
			OnPropertyChanged("IsPassBot");
		}
	}

	public bool IsPassShear
	{
		get
		{
			return _isPassShear;
		}
		set
		{
			_isPassShear = value;
			OnPropertyChanged("IsPassShear");
		}
	}

	public string ServiceabilityStatus
	{
		get
		{
			return _serviceabilityStatus;
		}
		set
		{
			_serviceabilityStatus = value;
			OnPropertyChanged("ServiceabilityStatus");
		}
	}

	public double Cover
	{
		get
		{
			return _cover;
		}
		set
		{
			if (!(Math.Abs(_cover - value) <= 0.1))
			{
				_cover = value;
				OnPropertyChanged("Cover");
				ACalcTop = CalculateEffectiveCover(RebarProvidedTop, isTop: true);
				ACalcBot = CalculateEffectiveCover(RebarProvidedBot, isTop: false);
				CoverChanged?.Invoke(this, value);
			}
		}
	}

	public EffectiveDepthMethod DepthMethod
	{
		get
		{
			return _depthMethod;
		}
		set
		{
			if (_depthMethod != value)
			{
				_depthMethod = value;
				OnPropertyChanged("DepthMethod");
				RecalculateACalc();
			}
		}
	}

	public double FixedAValue
	{
		get
		{
			return _fixedAValue;
		}
		set
		{
			if (Math.Abs(_fixedAValue - value) > 0.1)
			{
				_fixedAValue = value;
				OnPropertyChanged("FixedAValue");
				if (_depthMethod == EffectiveDepthMethod.Fixed)
				{
					RecalculateACalc();
				}
			}
		}
	}

	public double ACalcTop
	{
		get
		{
			return _aCalcTop;
		}
		set
		{
			_aCalcTop = value;
			OnPropertyChanged("ACalcTop");
		}
	}

	public double ACalcBot
	{
		get
		{
			return _aCalcBot;
		}
		set
		{
			_aCalcBot = value;
			OnPropertyChanged("ACalcBot");
		}
	}

	public double H0Top => Math.Max(0.0, h - ACalcTop);

	public double H0Bot => Math.Max(0.0, h - ACalcBot);

	public double CrackWidthTop
	{
		get
		{
			return _crackWidthTop;
		}
		set
		{
			_crackWidthTop = value;
			OnPropertyChanged("CrackWidthTop");
			OnPropertyChanged("CrackWidthCombined");
		}
	}

	public double CrackWidthBot
	{
		get
		{
			return _crackWidthBot;
		}
		set
		{
			_crackWidthBot = value;
			OnPropertyChanged("CrackWidthBot");
			OnPropertyChanged("CrackWidthCombined");
		}
	}

	public string CrackWidthCombined => $"{CrackWidthTop:F3} / {CrackWidthBot:F3}";

	public bool IsPassCrackTop
	{
		get
		{
			return _isPassCrackTop;
		}
		set
		{
			_isPassCrackTop = value;
			OnPropertyChanged("IsPassCrackTop");
			UpdateOverallCrackPass();
		}
	}

	public bool IsPassCrackBot
	{
		get
		{
			return _isPassCrackBot;
		}
		set
		{
			_isPassCrackBot = value;
			OnPropertyChanged("IsPassCrackBot");
			UpdateOverallCrackPass();
		}
	}

	public bool IsPassCrack
	{
		get
		{
			return _isPassCrack;
		}
		set
		{
			_isPassCrack = value;
			OnPropertyChanged("IsPassCrack");
		}
	}

	public static string DefaultTopAddL1
	{
		[CompilerGenerated]
		get
		{
			return DefaultTopAddL1__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultTopAddL1__BackingField = value;
		}
	}

	public static string DefaultTopAddL2
	{
		[CompilerGenerated]
		get
		{
			return DefaultTopAddL2__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultTopAddL2__BackingField = value;
		}
	}

	public static string DefaultTopAddL3
	{
		[CompilerGenerated]
		get
		{
			return DefaultTopAddL3__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultTopAddL3__BackingField = value;
		}
	}

	public static string DefaultBotAddL1
	{
		[CompilerGenerated]
		get
		{
			return DefaultBotAddL1__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultBotAddL1__BackingField = value;
		}
	}

	public static string DefaultBotAddL2
	{
		[CompilerGenerated]
		get
		{
			return DefaultBotAddL2__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultBotAddL2__BackingField = value;
		}
	}

	public static string DefaultBotAddL3
	{
		[CompilerGenerated]
		get
		{
			return DefaultBotAddL3__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultBotAddL3__BackingField = value;
		}
	}

	[XmlIgnore]
	public string TopCS
	{
		get
		{
			return _topCS;
		}
		set
		{
			if (_topCS != value)
			{
				_topCS = value;
				OnPropertyChanged("TopCS");
				UpdateRebarProvidedTopFromParts();
			}
		}
	}

	[XmlIgnore]
	public string TopAddL1
	{
		get
		{
			return _topAddL1;
		}
		set
		{
			if (_topAddL1 != value)
			{
				_topAddL1 = value;
				OnPropertyChanged("TopAddL1");
				OnPropertyChanged("HasTopAddL1");
				UpdateRebarProvidedTopFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasTopAddL1
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_topAddL1);
		}
		set
		{
			if (value != HasTopAddL1)
			{
				BeamBatchItem beamBatchItem = this;
				string topAddL;
				if (value)
				{
					topAddL = (string.IsNullOrWhiteSpace(_topAddL1) ? DefaultTopAddL1__BackingField : _topAddL1);
				}
				else
				{
					topAddL = "";
				}
				beamBatchItem.TopAddL1 = topAddL;
			}
		}
	}

	[XmlIgnore]
	public string TopAddL2
	{
		get
		{
			return _topAddL2;
		}
		set
		{
			if (_topAddL2 != value)
			{
				_topAddL2 = value;
				OnPropertyChanged("TopAddL2");
				OnPropertyChanged("HasTopAddL2");
				UpdateRebarProvidedTopFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasTopAddL2
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_topAddL2);
		}
		set
		{
			if (value != HasTopAddL2)
			{
				BeamBatchItem beamBatchItem = this;
				string topAddL;
				if (value)
				{
					topAddL = (string.IsNullOrWhiteSpace(_topAddL2) ? DefaultTopAddL2__BackingField : _topAddL2);
				}
				else
				{
					topAddL = "";
				}
				beamBatchItem.TopAddL2 = topAddL;
			}
		}
	}

	[XmlIgnore]
	public string TopAddL3
	{
		get
		{
			return _topAddL3;
		}
		set
		{
			if (_topAddL3 != value)
			{
				_topAddL3 = value;
				OnPropertyChanged("TopAddL3");
				OnPropertyChanged("HasTopAddL3");
				UpdateRebarProvidedTopFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasTopAddL3
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_topAddL3);
		}
		set
		{
			if (value != HasTopAddL3)
			{
				BeamBatchItem beamBatchItem = this;
				string topAddL;
				if (value)
				{
					topAddL = ((!string.IsNullOrWhiteSpace(_topAddL3)) ? _topAddL3 : DefaultTopAddL3__BackingField);
				}
				else
				{
					topAddL = "";
				}
				beamBatchItem.TopAddL3 = topAddL;
			}
		}
	}

	[XmlIgnore]
	public string BotCS
	{
		get
		{
			return _botCS;
		}
		set
		{
			if (_botCS != value)
			{
				_botCS = value;
				OnPropertyChanged("BotCS");
				UpdateRebarProvidedBotFromParts();
			}
		}
	}

	[XmlIgnore]
	public string BotAddL1
	{
		get
		{
			return _botAddL1;
		}
		set
		{
			if (_botAddL1 != value)
			{
				_botAddL1 = value;
				OnPropertyChanged("BotAddL1");
				OnPropertyChanged("HasBotAddL1");
				UpdateRebarProvidedBotFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasBotAddL1
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_botAddL1);
		}
		set
		{
			if (value != HasBotAddL1)
			{
				BeamBatchItem beamBatchItem = this;
				string botAddL;
				if (value)
				{
					botAddL = (string.IsNullOrWhiteSpace(_botAddL1) ? DefaultBotAddL1__BackingField : _botAddL1);
				}
				else
				{
					botAddL = "";
				}
				beamBatchItem.BotAddL1 = botAddL;
			}
		}
	}

	[XmlIgnore]
	public string BotAddL2
	{
		get
		{
			return _botAddL2;
		}
		set
		{
			if (_botAddL2 != value)
			{
				_botAddL2 = value;
				OnPropertyChanged("BotAddL2");
				OnPropertyChanged("HasBotAddL2");
				UpdateRebarProvidedBotFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasBotAddL2
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_botAddL2);
		}
		set
		{
			if (value != HasBotAddL2)
			{
				BeamBatchItem beamBatchItem = this;
				string botAddL;
				if (value)
				{
					botAddL = ((!string.IsNullOrWhiteSpace(_botAddL2)) ? _botAddL2 : DefaultBotAddL2__BackingField);
				}
				else
				{
					botAddL = "";
				}
				beamBatchItem.BotAddL2 = botAddL;
			}
		}
	}

	[XmlIgnore]
	public string BotAddL3
	{
		get
		{
			return _botAddL3;
		}
		set
		{
			if (_botAddL3 != value)
			{
				_botAddL3 = value;
				OnPropertyChanged("BotAddL3");
				OnPropertyChanged("HasBotAddL3");
				UpdateRebarProvidedBotFromParts();
			}
		}
	}

	[XmlIgnore]
	public bool HasBotAddL3
	{
		get
		{
			return !string.IsNullOrWhiteSpace(_botAddL3);
		}
		set
		{
			if (value != HasBotAddL3)
			{
				BeamBatchItem beamBatchItem = this;
				string botAddL;
				if (value)
				{
					botAddL = ((!string.IsNullOrWhiteSpace(_botAddL3)) ? _botAddL3 : DefaultBotAddL3__BackingField);
				}
				else
				{
					botAddL = "";
				}
				beamBatchItem.BotAddL3 = botAddL;
			}
		}
	}

	public event EventHandler<double> CoverChanged;

	public event EventHandler ShearCheckRequested;

	public event PropertyChangedEventHandler PropertyChanged;

	public void RecalculateACalc()
	{
		ACalcTop = CalculateEffectiveCover(RebarProvidedTop, isTop: true);
		ACalcBot = CalculateEffectiveCover(RebarProvidedBot, isTop: false);
		EvaluatePassFail();
	}

	private void UpdateOverallCrackPass()
	{
		IsPassCrack = IsPassCrackTop && IsPassCrackBot;
	}

	private void RecalculateAsProvidedTop()
	{
		AsProvidedTopArea = ParseRebarArea(RebarProvidedTop);
	}

	private void RecalculateAsProvidedBot()
	{
		AsProvidedBotArea = ParseRebarArea(RebarProvidedBot);
	}

	public static double ParseRebarArea(string input)
	{
		if (!string.IsNullOrWhiteSpace(input))
		{
			double num = 0.0;
			try
			{
				MatchCollection matchCollection = Regex.Matches(input.ToLower(), "(\\d+)\\s*(?:d|ø|phi)\\s*(\\d+)");
				foreach (Match item in matchCollection)
				{
					if (int.TryParse(item.Groups[1].Value, out var result) && int.TryParse(item.Groups[2].Value, out var result2) && result > 0 && result2 > 0)
					{
						num += (double)result * Math.PI * Math.Pow(result2, 2.0) / 4.0;
					}
				}
				if (matchCollection.Count > 0)
				{
					return Math.Round(num / 100.0, 2);
				}
			}
			catch
			{
			}
			return Math.Round(num / 100.0, 2);
		}
		return 0.0;
	}

	private void ParseAndUpdateStirrupProperties(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		int result = 2;
		int result2 = 8;
		int result3 = 150;
		try
		{
			string text2 = text.Trim().ToLower();
			Match match = Regex.Match(text2, "\\((\\d+)\\s*(?:nh[aá]nh|legs?)\\)");
			if (match.Success)
			{
				int.TryParse(match.Groups[1].Value, out result);
				text2 = text2.Replace(match.Value, "").Trim();
			}
			Match match2 = Regex.Match(text2, "^(?:(\\d+)\\s*)?(?:d|ø|o|phi)\\s*(\\d+)\\s*(?:a|a-|a=|-|@)\\s*(\\d+)", RegexOptions.IgnoreCase);
			if (match2.Success)
			{
				if (!match2.Groups[1].Success)
				{
					if (!match.Success)
					{
						result = 2;
					}
				}
				else
				{
					int.TryParse(match2.Groups[1].Value, out result);
				}
				int.TryParse(match2.Groups[2].Value, out result2);
				int.TryParse(match2.Groups[3].Value, out result3);
			}
			else
			{
				int num = text2.IndexOf('a');
				if (num < 0)
				{
					num = text2.IndexOf('@');
				}
				if (num < 0)
				{
					num = text2.IndexOf('-');
				}
				if (num > 0)
				{
					string input = text2.Substring(0, num).Trim();
					Match match3 = Regex.Match(text2.Substring(num + 1).TrimStart('-', '=', ' '), "^\\d+");
					if (match3.Success)
					{
						int.TryParse(match3.Value, out result3);
					}
					Match match4 = Regex.Match(input, "^(?:(\\d+)\\s*(?:d|ø|o|phi))?\\s*(?:d|ø|o|phi)?\\s*(\\d+)$");
					if (match4.Success)
					{
						if (match4.Groups[1].Success)
						{
							int.TryParse(match4.Groups[1].Value, out result);
						}
						else if (!match.Success)
						{
							result = 2;
						}
						int.TryParse(match4.Groups[2].Value, out result2);
					}
				}
			}
		}
		catch
		{
			return;
		}
		if (_stirrupLegs != result || _stirrupDiam != result2 || _stirrupSpacing != result3)
		{
			_stirrupLegs = result;
			_stirrupDiam = result2;
			_stirrupSpacing = result3;
			OnPropertyChanged("StirrupLegs");
			OnPropertyChanged("StirrupDiam");
			OnPropertyChanged("StirrupSpacing");
			EvaluateStirrupCapacity();
			RecalculateACalc();
		}
	}

	public double CalculateEffectiveCover(string input)
	{
		return CalculateEffectiveCover(input, isTop: true);
	}

	public double CalculateEffectiveCover(string input, bool isTop, double customClearSpacing = 0.0)
	{
		if (DepthMethod != EffectiveDepthMethod.Fixed)
		{
			double num = ((DepthMethod != EffectiveDepthMethod.AutoWithoutStirrup) ? ((double)StirrupDiam) : 0.0);
			double result = Cover + num + 10.0;
			if (!string.IsNullOrWhiteSpace(input))
			{
				try
				{
					MatchCollection matchCollection = Regex.Matches(input.ToLower(), "(\\d+)\\s*(?:d|ø|phi)\\s*(\\d+)");
					if (matchCollection.Count == 0)
					{
						return result;
					}
					double num2 = ((b <= 0.0) ? 250.0 : b);
					double num3 = ((!isTop) ? 25.0 : 30.0);
					double num4 = ((customClearSpacing <= 0.0) ? num3 : customClearSpacing);
					List<(int, int, double)> list = new List<(int, int, double)>();
					foreach (Match item2 in matchCollection)
					{
						if (int.TryParse(item2.Groups[1].Value, out var result2) && int.TryParse(item2.Groups[2].Value, out var result3) && result2 > 0 && result3 > 0)
						{
							double item = (double)result2 * Math.PI * Math.Pow(result3, 2.0) / 4.0;
							list.Add((result2, result3, item));
						}
					}
					if (list.Count == 0)
					{
						return result;
					}
					List<int> list2 = new List<int>();
					List<int> list3 = new List<int>();
					List<int> list4 = new List<int>();
					double num5 = 0.0;
					double num6 = 0.0;
					double num7 = 0.0;
					for (int i = 0; i < list[0].Item1; i++)
					{
						list2.Add(list[0].Item2);
					}
					num5 += list[0].Item3;
					for (int j = 1; j < list.Count; j++)
					{
						(int, int, double) tuple = list[j];
						if (CalcRequiredWidth(list2, tuple.Item1, tuple.Item2, num4) > num2)
						{
							if (CalcRequiredWidth(list3, tuple.Item1, tuple.Item2, num4) > num2)
							{
								for (int k = 0; k < tuple.Item1; k++)
								{
									list4.Add(tuple.Item2);
								}
								num7 += tuple.Item3;
							}
							else
							{
								for (int l = 0; l < tuple.Item1; l++)
								{
									list3.Add(tuple.Item2);
								}
								num6 += tuple.Item3;
							}
						}
						else
						{
							for (int m = 0; m < tuple.Item1; m++)
							{
								list2.Add(tuple.Item2);
							}
							num5 += tuple.Item3;
						}
					}
					if (DepthMethod == EffectiveDepthMethod.Empirical)
					{
						bool flag = list3.Count > 0 || list4.Count > 0;
						return Cover + (flag ? 35.0 : 15.0);
					}
					double num8 = ((list2.Count <= 0) ? 16.0 : ((double)list2.Max()));
					double num9 = Cover + num + num8 / 2.0;
					double num10 = ((list3.Count <= 0) ? 0.0 : ((double)list3.Max()));
					double num11 = Math.Max(num4, Math.Max(num8, num10));
					double num12 = num9 + num8 / 2.0 + num11 + num10 / 2.0;
					double num13 = ((list4.Count <= 0) ? 0.0 : ((double)list4.Max()));
					double num14 = Math.Max(num4, Math.Max(num10, num13));
					double num15 = num12 + num10 / 2.0 + num14 + num13 / 2.0;
					double num16 = num5 + num6 + num7;
					if (!(num16 <= 0.0))
					{
						return Math.Round((num5 * num9 + num6 * num12 + num7 * num15) / num16, 1);
					}
				}
				catch
				{
				}
				return result;
			}
			return result;
		}
		if (FixedAValue <= 0.0)
		{
			return 40.0;
		}
		return FixedAValue;
	}

	private double CalcRequiredWidth(List<int> currentBars, int addQty, int addDiam, double minClear)
	{
		int num = currentBars.Count + addQty;
		if (num != 0)
		{
			double num2 = currentBars.Sum() + addQty * addDiam;
			int num3 = ((currentBars.Count <= 0) ? addDiam : Math.Max(currentBars.Max(), addDiam));
			double num4 = Math.Max(minClear, num3);
			double num5 = ((DepthMethod != EffectiveDepthMethod.AutoWithoutStirrup) ? ((double)StirrupDiam) : 0.0);
			return 2.0 * (Cover + num5) + num2 + (double)(num - 1) * num4;
		}
		return 0.0;
	}

	public void EvaluatePassFail()
	{
		IsPassTop = AsProvidedTopArea >= AsRequiredTop;
		IsPassBot = AsProvidedBotArea >= AsRequiredBot;
	}

	public void EvaluateStirrupCapacity()
	{
		ShearCheckRequested?.Invoke(this, EventArgs.Empty);
	}

	private void UpdateRebarProvidedTopFromParts()
	{
		if (_isUpdatingParts)
		{
			return;
		}
		_isUpdatingParts = true;
		try
		{
			List<string> values = (from p in new string[4] { _topCS, _topAddL1, _topAddL2, _topAddL3 }
				select p?.Trim() into p
				where !string.IsNullOrEmpty(p)
				select p).ToList();
			string text = string.Join("+", values);
			if (_rebarProvidedTop != text)
			{
				_rebarProvidedTop = text;
				OnPropertyChanged("RebarProvidedTop");
				RecalculateAsProvidedTop();
				ACalcTop = CalculateEffectiveCover(text, isTop: true);
				EvaluatePassFail();
			}
		}
		finally
		{
			_isUpdatingParts = false;
		}
	}

	private void UpdatePartsFromRebarProvidedTop()
	{
		if (_isUpdatingParts)
		{
			return;
		}
		_isUpdatingParts = true;
		try
		{
			List<string> list = (from p in (_rebarProvidedTop ?? "").Split('+')
				select p.Trim()).ToList();
			_topCS = ((list.Count <= 0) ? "" : list[0]);
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			object obj;
			int num;
			if (config != null)
			{
				obj = config.cuJjSgQwqRd(b);
				if (obj != null)
				{
					num = ((LongitudinalRebarRule)obj).L1_Count;
					goto IL_0087;
				}
			}
			else
			{
				obj = null;
			}
			num = 1;
			goto IL_0087;
			IL_0087:
			int num2 = num;
			if (list.Count != 2)
			{
				if (list.Count != 3)
				{
					if (list.Count <= 3)
					{
						_topAddL1 = "";
						_topAddL2 = "";
						_topAddL3 = "";
					}
					else if (num2 > 0)
					{
						_topAddL1 = list[1];
						_topAddL2 = list[2];
						_topAddL3 = list[3];
					}
					else
					{
						_topAddL1 = "";
						_topAddL2 = list[1];
						_topAddL3 = list[2];
					}
				}
				else
				{
					bool flag = false;
					if (num2 <= 0)
					{
						flag = true;
					}
					else if (!string.IsNullOrEmpty(_topAddL2) && !string.IsNullOrEmpty(_topAddL3) && string.IsNullOrEmpty(_topAddL1))
					{
						flag = true;
					}
					if (flag)
					{
						_topAddL1 = "";
						_topAddL2 = list[1];
						_topAddL3 = list[2];
					}
					else
					{
						_topAddL1 = list[1];
						_topAddL2 = list[2];
						_topAddL3 = "";
					}
				}
			}
			else if (num2 > 0)
			{
				int num3 = 1;
				int num4 = list[1].IndexOf("d", StringComparison.OrdinalIgnoreCase);
				if (num4 > 0 && int.TryParse(list[1].Substring(0, num4).Trim(), out var result))
				{
					num3 = result;
				}
				if (num3 <= num2)
				{
					if (string.IsNullOrEmpty(_topAddL3))
					{
						if (!string.IsNullOrEmpty(_topAddL2))
						{
							_topAddL2 = list[1];
							_topAddL1 = "";
							_topAddL3 = "";
						}
						else
						{
							_topAddL1 = list[1];
							_topAddL2 = "";
							_topAddL3 = "";
						}
					}
					else
					{
						_topAddL3 = list[1];
						_topAddL1 = "";
						_topAddL2 = "";
					}
				}
				else
				{
					_topAddL1 = "";
					if (!string.IsNullOrEmpty(_topAddL3))
					{
						_topAddL3 = list[1];
						_topAddL2 = "";
					}
					else
					{
						_topAddL2 = list[1];
						_topAddL3 = "";
					}
				}
			}
			else
			{
				_topAddL1 = "";
				if (string.IsNullOrEmpty(_topAddL3))
				{
					_topAddL2 = list[1];
					_topAddL3 = "";
				}
				else
				{
					_topAddL3 = list[1];
					_topAddL2 = "";
				}
			}
			OnPropertyChanged("TopCS");
			OnPropertyChanged("TopAddL1");
			OnPropertyChanged("TopAddL2");
			OnPropertyChanged("TopAddL3");
			OnPropertyChanged("HasTopAddL1");
			OnPropertyChanged("HasTopAddL2");
			OnPropertyChanged("HasTopAddL3");
		}
		finally
		{
			_isUpdatingParts = false;
		}
	}

	private void UpdateRebarProvidedBotFromParts()
	{
		if (_isUpdatingParts)
		{
			return;
		}
		_isUpdatingParts = true;
		try
		{
			List<string> values = (from p in new string[4] { _botCS, _botAddL1, _botAddL2, _botAddL3 }
				select p?.Trim() into p
				where !string.IsNullOrEmpty(p)
				select p).ToList();
			string text = string.Join("+", values);
			if (_rebarProvidedBot != text)
			{
				_rebarProvidedBot = text;
				OnPropertyChanged("RebarProvidedBot");
				RecalculateAsProvidedBot();
				ACalcBot = CalculateEffectiveCover(text, isTop: false);
				EvaluatePassFail();
			}
		}
		finally
		{
			_isUpdatingParts = false;
		}
	}

	private void UpdatePartsFromRebarProvidedBot()
	{
		if (_isUpdatingParts)
		{
			return;
		}
		_isUpdatingParts = true;
		try
		{
			List<string> list = (from p in (_rebarProvidedBot ?? "").Split('+')
				select p.Trim()).ToList();
			_botCS = ((list.Count <= 0) ? "" : list[0]);
			BeamRebarConfig config = new BeamRebarConfigViewModel().Config;
			object obj;
			int num;
			if (config == null)
			{
				obj = null;
			}
			else
			{
				obj = config.cuJjSgQwqRd(b);
				if (obj != null)
				{
					num = ((LongitudinalRebarRule)obj).L1_Count;
					goto IL_007e;
				}
			}
			num = 1;
			goto IL_007e;
			IL_007e:
			int num2 = num;
			if (list.Count != 2)
			{
				if (list.Count != 3)
				{
					if (list.Count <= 3)
					{
						_botAddL1 = "";
						_botAddL2 = "";
						_botAddL3 = "";
					}
					else if (num2 <= 0)
					{
						_botAddL1 = "";
						_botAddL2 = list[1];
						_botAddL3 = list[2];
					}
					else
					{
						_botAddL1 = list[1];
						_botAddL2 = list[2];
						_botAddL3 = list[3];
					}
				}
				else
				{
					bool flag = false;
					if (num2 > 0)
					{
						if (!string.IsNullOrEmpty(_botAddL2) && !string.IsNullOrEmpty(_botAddL3) && string.IsNullOrEmpty(_botAddL1))
						{
							flag = true;
						}
					}
					else
					{
						flag = true;
					}
					if (!flag)
					{
						_botAddL1 = list[1];
						_botAddL2 = list[2];
						_botAddL3 = "";
					}
					else
					{
						_botAddL1 = "";
						_botAddL2 = list[1];
						_botAddL3 = list[2];
					}
				}
			}
			else if (num2 <= 0)
			{
				_botAddL1 = "";
				if (string.IsNullOrEmpty(_botAddL3))
				{
					_botAddL2 = list[1];
					_botAddL3 = "";
				}
				else
				{
					_botAddL3 = list[1];
					_botAddL2 = "";
				}
			}
			else
			{
				int num3 = 1;
				int num4 = list[1].IndexOf("d", StringComparison.OrdinalIgnoreCase);
				if (num4 > 0 && int.TryParse(list[1].Substring(0, num4).Trim(), out var result))
				{
					num3 = result;
				}
				if (num3 <= num2)
				{
					if (string.IsNullOrEmpty(_botAddL3))
					{
						if (string.IsNullOrEmpty(_botAddL2))
						{
							_botAddL1 = list[1];
							_botAddL2 = "";
							_botAddL3 = "";
						}
						else
						{
							_botAddL2 = list[1];
							_botAddL1 = "";
							_botAddL3 = "";
						}
					}
					else
					{
						_botAddL3 = list[1];
						_botAddL1 = "";
						_botAddL2 = "";
					}
				}
				else
				{
					_botAddL1 = "";
					if (string.IsNullOrEmpty(_botAddL3))
					{
						_botAddL2 = list[1];
						_botAddL3 = "";
					}
					else
					{
						_botAddL3 = list[1];
						_botAddL2 = "";
					}
				}
			}
			OnPropertyChanged("BotCS");
			OnPropertyChanged("BotAddL1");
			OnPropertyChanged("BotAddL2");
			OnPropertyChanged("BotAddL3");
			OnPropertyChanged("HasBotAddL1");
			OnPropertyChanged("HasBotAddL2");
			OnPropertyChanged("HasBotAddL3");
		}
		finally
		{
			_isUpdatingParts = false;
		}
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static BeamBatchItem()
	{
		DefaultTopAddL1__BackingField = "1d16";
		DefaultTopAddL2__BackingField = "2d16";
		DefaultTopAddL3__BackingField = "2d16";
		DefaultBotAddL1__BackingField = "1d16";
		DefaultBotAddL2__BackingField = "2d16";
		DefaultBotAddL3__BackingField = "2d16";
	}

	internal static bool aq4H2G6SwoAR5HqyrM8E()
	{
		return KFI2AH6ShgBxCsScouA8 == null;
	}
}
