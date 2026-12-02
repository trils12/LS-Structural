using System;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DPresentationSpec : ObservableObject
{
	private Section2DTagStyle _tagStyle;

	private ConcreteEdgeMode _concreteMode;

	private int _viewScale = 20;

	private bool _showOuterDims = true;

	private bool _showDetailDims = true;

	private bool _showStirrupCallout;

	private bool _showSlabCut = true;

	private bool _showGridLine = true;

	private double _dimOffsetMm = 140.0;

	private string _fontFamilyName = "Arial";

	private double _textHeightPaperMm = 2.0;

	private double _titleHeightPaperMm = 2.5;

	private string _viewNamePattern = "CHI TIẾT {CATEGORY} {Mark} - {Level}";

	private Section2DBeamSectionMode _beamSectionMode;

	private Section2DBeamNoteStyle _beamNoteStyle;

	private Section2DBeamOutputMode _beamOutputMode;

	private Section2DBeamScheduleMode _beamScheduleMode = Section2DBeamScheduleMode.PerLevel;

	private bool _createAllBeamSubViews = true;

	private bool _placeOnSheetAfterCreate;

	private bool _showRebarScheduleTable = true;

	private static object OQPKKrwo8Lk5UFq29cxn;

	public Section2DTagStyle TagStyle
	{
		get
		{
			return _tagStyle;
		}
		set
		{
			_tagStyle = value;
			OnPropertyChanged("TagStyle");
		}
	}

	public ConcreteEdgeMode ConcreteMode
	{
		get
		{
			return _concreteMode;
		}
		set
		{
			_concreteMode = value;
			OnPropertyChanged("ConcreteMode");
		}
	}

	public int ViewScale
	{
		get
		{
			return _viewScale;
		}
		set
		{
			_viewScale = Math.Max(5, Math.Min(100, value));
			OnPropertyChanged("ViewScale");
		}
	}

	public bool ShowOuterDims
	{
		get
		{
			return _showOuterDims;
		}
		set
		{
			_showOuterDims = value;
			OnPropertyChanged("ShowOuterDims");
		}
	}

	public bool ShowDetailDims
	{
		get
		{
			return _showDetailDims;
		}
		set
		{
			_showDetailDims = value;
			OnPropertyChanged("ShowDetailDims");
		}
	}

	public bool ShowStirrupCallout
	{
		get
		{
			return _showStirrupCallout;
		}
		set
		{
			_showStirrupCallout = value;
			OnPropertyChanged("ShowStirrupCallout");
		}
	}

	public bool ShowSlabCut
	{
		get
		{
			return _showSlabCut;
		}
		set
		{
			_showSlabCut = value;
			OnPropertyChanged("ShowSlabCut");
		}
	}

	public bool ShowGridLine
	{
		get
		{
			return _showGridLine;
		}
		set
		{
			_showGridLine = value;
			OnPropertyChanged("ShowGridLine");
		}
	}

	public double DimOffsetMm
	{
		get
		{
			return _dimOffsetMm;
		}
		set
		{
			_dimOffsetMm = Math.Max(60.0, Math.Min(500.0, value));
			OnPropertyChanged("DimOffsetMm");
		}
	}

	public string FontFamilyName
	{
		get
		{
			return _fontFamilyName;
		}
		set
		{
			_fontFamilyName = (string.IsNullOrWhiteSpace(value) ? "Arial" : value.Trim());
			OnPropertyChanged("FontFamilyName");
		}
	}

	public double TextHeightPaperMm
	{
		get
		{
			return _textHeightPaperMm;
		}
		set
		{
			_textHeightPaperMm = Math.Max(1.2, Math.Min(4.0, value));
			OnPropertyChanged("TextHeightPaperMm");
		}
	}

	public double TitleHeightPaperMm
	{
		get
		{
			return _titleHeightPaperMm;
		}
		set
		{
			_titleHeightPaperMm = Math.Max(1.5, Math.Min(5.0, value));
			OnPropertyChanged("TitleHeightPaperMm");
		}
	}

	public string ViewNamePattern
	{
		get
		{
			return _viewNamePattern;
		}
		set
		{
			string text = ((!string.IsNullOrWhiteSpace(value)) ? value : "CHI TIẾT {CATEGORY} {Mark} - {Level}");
			if (string.Equals(text.Trim(), "MCN - {Category} - {Mark} ({SubView})", StringComparison.OrdinalIgnoreCase) || string.Equals(text.Trim(), "CHI TIẾT {CATEGORY} {Mark} L={L} SCK={Count} TL1-{Scale} ({SubView})", StringComparison.OrdinalIgnoreCase))
			{
				text = "CHI TIẾT {CATEGORY} {Mark} - {Level}";
			}
			_viewNamePattern = text;
			OnPropertyChanged("ViewNamePattern");
		}
	}

	public Section2DBeamSectionMode BeamSectionMode
	{
		get
		{
			return _beamSectionMode;
		}
		set
		{
			_beamSectionMode = value;
			OnPropertyChanged("BeamSectionMode");
			OnPropertyChanged("IsBeamModeAuto");
			OnPropertyChanged("IsBeamModeSingle");
			OnPropertyChanged("IsBeamModeTwo");
		}
	}

	[JsonIgnore]
	public bool IsBeamModeAuto
	{
		get
		{
			return _beamSectionMode == Section2DBeamSectionMode.Auto;
		}
		set
		{
			if (value)
			{
				BeamSectionMode = Section2DBeamSectionMode.Auto;
			}
		}
	}

	[JsonIgnore]
	public bool IsBeamModeSingle
	{
		get
		{
			return _beamSectionMode == Section2DBeamSectionMode.Single;
		}
		set
		{
			if (value)
			{
				BeamSectionMode = Section2DBeamSectionMode.Single;
			}
		}
	}

	[JsonIgnore]
	public bool IsBeamModeTwo
	{
		get
		{
			return _beamSectionMode == Section2DBeamSectionMode.SupportAndSpan;
		}
		set
		{
			if (value)
			{
				BeamSectionMode = Section2DBeamSectionMode.SupportAndSpan;
			}
		}
	}

	public Section2DBeamNoteStyle BeamNoteStyle
	{
		get
		{
			return _beamNoteStyle;
		}
		set
		{
			_beamNoteStyle = value;
			OnPropertyChanged("BeamNoteStyle");
			OnPropertyChanged("IsBeamNoteList");
			OnPropertyChanged("IsBeamNoteTag");
		}
	}

	[JsonIgnore]
	public bool IsBeamNoteList
	{
		get
		{
			return _beamNoteStyle == Section2DBeamNoteStyle.List;
		}
		set
		{
			if (value)
			{
				BeamNoteStyle = Section2DBeamNoteStyle.List;
			}
		}
	}

	[JsonIgnore]
	public bool IsBeamNoteTag
	{
		get
		{
			return _beamNoteStyle == Section2DBeamNoteStyle.Tag;
		}
		set
		{
			if (value)
			{
				BeamNoteStyle = Section2DBeamNoteStyle.Tag;
			}
		}
	}

	public Section2DBeamOutputMode BeamOutputMode
	{
		get
		{
			return _beamOutputMode;
		}
		set
		{
			_beamOutputMode = value;
			OnPropertyChanged("BeamOutputMode");
			OnPropertyChanged("IsBeamOutputPerBeam");
			OnPropertyChanged("IsBeamOutputLevelSheet");
		}
	}

	[JsonIgnore]
	public bool IsBeamOutputPerBeam
	{
		get
		{
			return _beamOutputMode == Section2DBeamOutputMode.PerBeam;
		}
		set
		{
			if (value)
			{
				BeamOutputMode = Section2DBeamOutputMode.PerBeam;
			}
		}
	}

	[JsonIgnore]
	public bool IsBeamOutputLevelSheet
	{
		get
		{
			return _beamOutputMode == Section2DBeamOutputMode.LevelSheet;
		}
		set
		{
			if (value)
			{
				BeamOutputMode = Section2DBeamOutputMode.LevelSheet;
			}
		}
	}

	public Section2DBeamScheduleMode BeamScheduleMode
	{
		get
		{
			return _beamScheduleMode;
		}
		set
		{
			_beamScheduleMode = value;
			OnPropertyChanged("BeamScheduleMode");
		}
	}

	public bool CreateAllBeamSubViews
	{
		get
		{
			return _createAllBeamSubViews;
		}
		set
		{
			_createAllBeamSubViews = value;
			OnPropertyChanged("CreateAllBeamSubViews");
		}
	}

	public bool PlaceOnSheetAfterCreate
	{
		get
		{
			return _placeOnSheetAfterCreate;
		}
		set
		{
			_placeOnSheetAfterCreate = value;
			OnPropertyChanged("PlaceOnSheetAfterCreate");
		}
	}

	public bool ShowRebarScheduleTable
	{
		get
		{
			return _showRebarScheduleTable;
		}
		set
		{
			_showRebarScheduleTable = value;
			OnPropertyChanged("ShowRebarScheduleTable");
		}
	}

	public Section2DPresentationSpec Clone()
	{
		return new Section2DPresentationSpec
		{
			TagStyle = TagStyle,
			ConcreteMode = ConcreteMode,
			ViewScale = ViewScale,
			ShowOuterDims = ShowOuterDims,
			ShowDetailDims = ShowDetailDims,
			ShowStirrupCallout = ShowStirrupCallout,
			ShowSlabCut = ShowSlabCut,
			ShowGridLine = ShowGridLine,
			DimOffsetMm = DimOffsetMm,
			FontFamilyName = FontFamilyName,
			TextHeightPaperMm = TextHeightPaperMm,
			TitleHeightPaperMm = TitleHeightPaperMm,
			ViewNamePattern = ViewNamePattern,
			BeamSectionMode = BeamSectionMode,
			BeamNoteStyle = BeamNoteStyle,
			BeamOutputMode = BeamOutputMode,
			BeamScheduleMode = BeamScheduleMode,
			CreateAllBeamSubViews = CreateAllBeamSubViews,
			PlaceOnSheetAfterCreate = PlaceOnSheetAfterCreate,
			ShowRebarScheduleTable = ShowRebarScheduleTable
		};
	}

	internal static bool jJ5l8Jwo57CZJLYmOJcE()
	{
		return OQPKKrwo8Lk5UFq29cxn == null;
	}
}
