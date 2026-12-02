using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Detailing.Section2DStudio.Models;

public class Section2DRebarSpec : ObservableObject
{
	private double _coverMm = 30.0;

	private string _concreteGrade = "B25";

	private string _steelGrade = "CB400-V";

	private bool _anchorUseTcvn = true;

	private double _anchorFactorK = 40.0;

	private double _lapFactorK = 45.0;

	private double _anchorFactorBotK = 30.0;

	private double _lapFactorBotK = 40.0;

	private double _anchorAlphaBot = 0.75;

	private int _beamSupportBarRatio = 4;

	private double _stockBarLengthMm = 11700.0;

	private int _beamTopMainCount = 3;

	private int _beamTopMainDia = 20;

	private int _beamTopAddLeftCount = 2;

	private int _beamTopAddRightCount = 2;

	private int _beamTopAddDia = 20;

	private int _beamBotMainCount = 3;

	private int _beamBotMainDia = 20;

	private int _beamBotAddMidCount = 2;

	private int _beamBotAddDia = 20;

	private int _beamSideBarPairs = 1;

	private int _beamSideBarDia = 12;

	private int _beamStirrupDia = 8;

	private int _beamStirrupSupportSpacing = 100;

	private int _beamStirrupMidSpacing = 200;

	private int _beamStirrupLegs = 2;

	private bool _useCustomPickedStirrups;

	private int _colBarsX = 3;

	private int _colBarsY = 3;

	private int _colCornerDia = 20;

	private int _colSideDia = 20;

	private int _colTieDia = 8;

	private int _colTieSpacing = 150;

	private ColumnTiePattern _colTiePattern;

	private double _wallBoundaryLengthMm = 400.0;

	private int _wallBoundaryPairs = 3;

	private int _wallBoundaryDia = 18;

	private int _wallBoundaryTieDia = 8;

	private int _wallBoundaryTieSpacing = 150;

	private int _wallWebVertDia = 12;

	private int _wallWebVertSpacing = 200;

	private int _wallWebHorizDia = 10;

	private int _wallWebHorizSpacing = 200;

	private int _wallCTieDia = 8;

	private int _wallCTieSpacing = 400;

	private int _foundBotXDia = 14;

	private int _foundBotXSpacing = 150;

	private int _foundBotYDia = 14;

	private int _foundBotYSpacing = 150;

	private bool _foundHasTopMesh;

	private int _foundTopXDia = 12;

	private int _foundTopXSpacing = 200;

	private double _foundHookHeightMm = 200.0;

	private int _foundColStarterCount = 6;

	private int _foundColStarterDia = 18;

	private int _foundColTieDia = 8;

	private int _foundColTieSpacing = 150;

	private double _foundLeanConcreteThickMm = 100.0;

	private double _foundStripBeamWidthMm = 350.0;

	private double _foundStripBeamHeightMm = 700.0;

	private int _foundStripTopCount = 4;

	private int _foundStripTopDia = 20;

	private int _foundStripBotCount = 4;

	private int _foundStripBotDia = 20;

	private int _foundStripStirrupDia = 8;

	private int _foundStripStirrupSpacing = 150;

	private int _foundPileCount = 4;

	private double _foundPileDiaMm = 350.0;

	private double _foundPileSpacingMm = 1050.0;

	private double _foundPileEmbedMm = 100.0;

	private int _foundPileAnchorDia = 18;

	private static object ABDqhAwoypcZcytm7oj4;

	public double CoverMm
	{
		get
		{
			return _coverMm;
		}
		set
		{
			_coverMm = Math.Max(15.0, Math.Min(120.0, value));
			OnPropertyChanged("CoverMm");
		}
	}

	public string ConcreteGrade
	{
		get
		{
			return _concreteGrade;
		}
		set
		{
			_concreteGrade = (string.IsNullOrWhiteSpace(value) ? "B25" : value);
			OnPropertyChanged("ConcreteGrade");
		}
	}

	public string SteelGrade
	{
		get
		{
			return _steelGrade;
		}
		set
		{
			_steelGrade = (string.IsNullOrWhiteSpace(value) ? "CB400-V" : value);
			OnPropertyChanged("SteelGrade");
		}
	}

	public bool AnchorUseTcvn
	{
		get
		{
			return _anchorUseTcvn;
		}
		set
		{
			_anchorUseTcvn = value;
			OnPropertyChanged("AnchorUseTcvn");
			OnPropertyChanged("AnchorUseFactor");
		}
	}

	public bool AnchorUseFactor
	{
		get
		{
			return !_anchorUseTcvn;
		}
		set
		{
			AnchorUseTcvn = !value;
		}
	}

	public double AnchorFactorK
	{
		get
		{
			return _anchorFactorK;
		}
		set
		{
			_anchorFactorK = Math.Max(15.0, Math.Min(80.0, value));
			OnPropertyChanged("AnchorFactorK");
		}
	}

	public double LapFactorK
	{
		get
		{
			return _lapFactorK;
		}
		set
		{
			_lapFactorK = Math.Max(20.0, Math.Min(100.0, value));
			OnPropertyChanged("LapFactorK");
		}
	}

	public double AnchorFactorBotK
	{
		get
		{
			return _anchorFactorBotK;
		}
		set
		{
			_anchorFactorBotK = Math.Max(10.0, Math.Min(80.0, value));
			OnPropertyChanged("AnchorFactorBotK");
		}
	}

	public double LapFactorBotK
	{
		get
		{
			return _lapFactorBotK;
		}
		set
		{
			_lapFactorBotK = Math.Max(20.0, Math.Min(100.0, value));
			OnPropertyChanged("LapFactorBotK");
		}
	}

	public double AnchorAlphaBot
	{
		get
		{
			return _anchorAlphaBot;
		}
		set
		{
			_anchorAlphaBot = ((value > 0.8) ? 1.0 : 0.75);
			OnPropertyChanged("AnchorAlphaBot");
		}
	}

	public int BeamSupportBarRatio
	{
		get
		{
			return _beamSupportBarRatio;
		}
		set
		{
			_beamSupportBarRatio = ((value > 3) ? 4 : 3);
			OnPropertyChanged("BeamSupportBarRatio");
		}
	}

	public double StockBarLengthMm
	{
		get
		{
			return _stockBarLengthMm;
		}
		set
		{
			_stockBarLengthMm = Math.Max(6000.0, Math.Min(12000.0, value));
			OnPropertyChanged("StockBarLengthMm");
		}
	}

	public int BeamTopMainCount
	{
		get
		{
			return _beamTopMainCount;
		}
		set
		{
			_beamTopMainCount = Math.Max(2, Math.Min(12, value));
			OnPropertyChanged("BeamTopMainCount");
		}
	}

	public int BeamTopMainDia
	{
		get
		{
			return _beamTopMainDia;
		}
		set
		{
			_beamTopMainDia = Math.Max(10, Math.Min(40, value));
			OnPropertyChanged("BeamTopMainDia");
		}
	}

	public int BeamTopAddLeftCount
	{
		get
		{
			return _beamTopAddLeftCount;
		}
		set
		{
			_beamTopAddLeftCount = Math.Max(0, Math.Min(10, value));
			OnPropertyChanged("BeamTopAddLeftCount");
		}
	}

	public int BeamTopAddRightCount
	{
		get
		{
			return _beamTopAddRightCount;
		}
		set
		{
			_beamTopAddRightCount = Math.Max(0, Math.Min(10, value));
			OnPropertyChanged("BeamTopAddRightCount");
		}
	}

	public int BeamTopAddDia
	{
		get
		{
			return _beamTopAddDia;
		}
		set
		{
			_beamTopAddDia = Math.Max(10, Math.Min(40, value));
			OnPropertyChanged("BeamTopAddDia");
		}
	}

	public int BeamBotMainCount
	{
		get
		{
			return _beamBotMainCount;
		}
		set
		{
			_beamBotMainCount = Math.Max(2, Math.Min(12, value));
			OnPropertyChanged("BeamBotMainCount");
		}
	}

	public int BeamBotMainDia
	{
		get
		{
			return _beamBotMainDia;
		}
		set
		{
			_beamBotMainDia = Math.Max(10, Math.Min(40, value));
			OnPropertyChanged("BeamBotMainDia");
		}
	}

	public int BeamBotAddMidCount
	{
		get
		{
			return _beamBotAddMidCount;
		}
		set
		{
			_beamBotAddMidCount = Math.Max(0, Math.Min(10, value));
			OnPropertyChanged("BeamBotAddMidCount");
		}
	}

	public int BeamBotAddDia
	{
		get
		{
			return _beamBotAddDia;
		}
		set
		{
			_beamBotAddDia = Math.Max(10, Math.Min(40, value));
			OnPropertyChanged("BeamBotAddDia");
		}
	}

	public int BeamSideBarPairs
	{
		get
		{
			return _beamSideBarPairs;
		}
		set
		{
			_beamSideBarPairs = Math.Max(0, Math.Min(5, value));
			OnPropertyChanged("BeamSideBarPairs");
		}
	}

	public int BeamSideBarDia
	{
		get
		{
			return _beamSideBarDia;
		}
		set
		{
			_beamSideBarDia = Math.Max(8, Math.Min(25, value));
			OnPropertyChanged("BeamSideBarDia");
		}
	}

	public int BeamStirrupDia
	{
		get
		{
			return _beamStirrupDia;
		}
		set
		{
			_beamStirrupDia = Math.Max(6, Math.Min(16, value));
			OnPropertyChanged("BeamStirrupDia");
		}
	}

	public int BeamStirrupSupportSpacing
	{
		get
		{
			return _beamStirrupSupportSpacing;
		}
		set
		{
			_beamStirrupSupportSpacing = Math.Max(50, Math.Min(300, value));
			OnPropertyChanged("BeamStirrupSupportSpacing");
		}
	}

	public int BeamStirrupMidSpacing
	{
		get
		{
			return _beamStirrupMidSpacing;
		}
		set
		{
			_beamStirrupMidSpacing = Math.Max(50, Math.Min(400, value));
			OnPropertyChanged("BeamStirrupMidSpacing");
		}
	}

	public int BeamStirrupLegs
	{
		get
		{
			return _beamStirrupLegs;
		}
		set
		{
			int num = Math.Max(2, Math.Min(8, value));
			if (_beamStirrupLegs != num)
			{
				_beamStirrupLegs = num;
				_useCustomPickedStirrups = false;
				CustomStirrupLinks?.Clear();
			}
			OnPropertyChanged("BeamStirrupLegs");
		}
	}

	public bool UseCustomPickedStirrups
	{
		get
		{
			return _useCustomPickedStirrups;
		}
		set
		{
			_useCustomPickedStirrups = value;
			OnPropertyChanged("UseCustomPickedStirrups");
		}
	}

	public List<CustomStirrupLink> CustomStirrupLinks { get; set; } = new List<CustomStirrupLink>();

	public int ColBarsX
	{
		get
		{
			return _colBarsX;
		}
		set
		{
			_colBarsX = Math.Max(2, Math.Min(14, value));
			OnPropertyChanged("ColBarsX");
		}
	}

	public int ColBarsY
	{
		get
		{
			return _colBarsY;
		}
		set
		{
			_colBarsY = Math.Max(2, Math.Min(14, value));
			OnPropertyChanged("ColBarsY");
		}
	}

	public int ColCornerDia
	{
		get
		{
			return _colCornerDia;
		}
		set
		{
			_colCornerDia = Math.Max(12, Math.Min(40, value));
			OnPropertyChanged("ColCornerDia");
		}
	}

	public int ColSideDia
	{
		get
		{
			return _colSideDia;
		}
		set
		{
			_colSideDia = Math.Max(12, Math.Min(40, value));
			OnPropertyChanged("ColSideDia");
		}
	}

	public int ColTieDia
	{
		get
		{
			return _colTieDia;
		}
		set
		{
			_colTieDia = Math.Max(6, Math.Min(16, value));
			OnPropertyChanged("ColTieDia");
		}
	}

	public int ColTieSpacing
	{
		get
		{
			return _colTieSpacing;
		}
		set
		{
			_colTieSpacing = Math.Max(50, Math.Min(300, value));
			OnPropertyChanged("ColTieSpacing");
		}
	}

	public ColumnTiePattern ColTiePattern
	{
		get
		{
			return _colTiePattern;
		}
		set
		{
			if (_colTiePattern != value)
			{
				_colTiePattern = value;
				_useCustomPickedStirrups = false;
				CustomStirrupLinks?.Clear();
			}
			OnPropertyChanged("ColTiePattern");
		}
	}

	public double WallBoundaryLengthMm
	{
		get
		{
			return _wallBoundaryLengthMm;
		}
		set
		{
			_wallBoundaryLengthMm = Math.Max(150.0, Math.Min(1500.0, value));
			OnPropertyChanged("WallBoundaryLengthMm");
		}
	}

	public int WallBoundaryPairs
	{
		get
		{
			return _wallBoundaryPairs;
		}
		set
		{
			_wallBoundaryPairs = Math.Max(2, Math.Min(8, value));
			OnPropertyChanged("WallBoundaryPairs");
		}
	}

	public int WallBoundaryDia
	{
		get
		{
			return _wallBoundaryDia;
		}
		set
		{
			_wallBoundaryDia = Math.Max(12, Math.Min(36, value));
			OnPropertyChanged("WallBoundaryDia");
		}
	}

	public int WallBoundaryTieDia
	{
		get
		{
			return _wallBoundaryTieDia;
		}
		set
		{
			_wallBoundaryTieDia = Math.Max(6, Math.Min(16, value));
			OnPropertyChanged("WallBoundaryTieDia");
		}
	}

	public int WallBoundaryTieSpacing
	{
		get
		{
			return _wallBoundaryTieSpacing;
		}
		set
		{
			_wallBoundaryTieSpacing = Math.Max(50, Math.Min(300, value));
			OnPropertyChanged("WallBoundaryTieSpacing");
		}
	}

	public int WallWebVertDia
	{
		get
		{
			return _wallWebVertDia;
		}
		set
		{
			_wallWebVertDia = Math.Max(8, Math.Min(28, value));
			OnPropertyChanged("WallWebVertDia");
		}
	}

	public int WallWebVertSpacing
	{
		get
		{
			return _wallWebVertSpacing;
		}
		set
		{
			_wallWebVertSpacing = Math.Max(75, Math.Min(400, value));
			OnPropertyChanged("WallWebVertSpacing");
		}
	}

	public int WallWebHorizDia
	{
		get
		{
			return _wallWebHorizDia;
		}
		set
		{
			_wallWebHorizDia = Math.Max(8, Math.Min(25, value));
			OnPropertyChanged("WallWebHorizDia");
		}
	}

	public int WallWebHorizSpacing
	{
		get
		{
			return _wallWebHorizSpacing;
		}
		set
		{
			_wallWebHorizSpacing = Math.Max(75, Math.Min(400, value));
			OnPropertyChanged("WallWebHorizSpacing");
		}
	}

	public int WallCTieDia
	{
		get
		{
			return _wallCTieDia;
		}
		set
		{
			_wallCTieDia = Math.Max(6, Math.Min(14, value));
			OnPropertyChanged("WallCTieDia");
		}
	}

	public int WallCTieSpacing
	{
		get
		{
			return _wallCTieSpacing;
		}
		set
		{
			_wallCTieSpacing = Math.Max(150, Math.Min(600, value));
			OnPropertyChanged("WallCTieSpacing");
		}
	}

	public int FoundBotXDia
	{
		get
		{
			return _foundBotXDia;
		}
		set
		{
			_foundBotXDia = Math.Max(10, Math.Min(32, value));
			OnPropertyChanged("FoundBotXDia");
		}
	}

	public int FoundBotXSpacing
	{
		get
		{
			return _foundBotXSpacing;
		}
		set
		{
			_foundBotXSpacing = Math.Max(75, Math.Min(300, value));
			OnPropertyChanged("FoundBotXSpacing");
		}
	}

	public int FoundBotYDia
	{
		get
		{
			return _foundBotYDia;
		}
		set
		{
			_foundBotYDia = Math.Max(10, Math.Min(32, value));
			OnPropertyChanged("FoundBotYDia");
		}
	}

	public int FoundBotYSpacing
	{
		get
		{
			return _foundBotYSpacing;
		}
		set
		{
			_foundBotYSpacing = Math.Max(75, Math.Min(300, value));
			OnPropertyChanged("FoundBotYSpacing");
		}
	}

	public bool FoundHasTopMesh
	{
		get
		{
			return _foundHasTopMesh;
		}
		set
		{
			_foundHasTopMesh = value;
			OnPropertyChanged("FoundHasTopMesh");
		}
	}

	public int FoundTopXDia
	{
		get
		{
			return _foundTopXDia;
		}
		set
		{
			_foundTopXDia = Math.Max(10, Math.Min(28, value));
			OnPropertyChanged("FoundTopXDia");
		}
	}

	public int FoundTopXSpacing
	{
		get
		{
			return _foundTopXSpacing;
		}
		set
		{
			_foundTopXSpacing = Math.Max(75, Math.Min(300, value));
			OnPropertyChanged("FoundTopXSpacing");
		}
	}

	public double FoundHookHeightMm
	{
		get
		{
			return _foundHookHeightMm;
		}
		set
		{
			_foundHookHeightMm = Math.Max(0.0, Math.Min(800.0, value));
			OnPropertyChanged("FoundHookHeightMm");
		}
	}

	public int FoundColStarterCount
	{
		get
		{
			return _foundColStarterCount;
		}
		set
		{
			_foundColStarterCount = Math.Max(4, Math.Min(24, value));
			OnPropertyChanged("FoundColStarterCount");
		}
	}

	public int FoundColStarterDia
	{
		get
		{
			return _foundColStarterDia;
		}
		set
		{
			_foundColStarterDia = Math.Max(12, Math.Min(36, value));
			OnPropertyChanged("FoundColStarterDia");
		}
	}

	public int FoundColTieDia
	{
		get
		{
			return _foundColTieDia;
		}
		set
		{
			_foundColTieDia = Math.Max(6, Math.Min(14, value));
			OnPropertyChanged("FoundColTieDia");
		}
	}

	public int FoundColTieSpacing
	{
		get
		{
			return _foundColTieSpacing;
		}
		set
		{
			_foundColTieSpacing = Math.Max(50, Math.Min(300, value));
			OnPropertyChanged("FoundColTieSpacing");
		}
	}

	public double FoundLeanConcreteThickMm
	{
		get
		{
			return _foundLeanConcreteThickMm;
		}
		set
		{
			_foundLeanConcreteThickMm = Math.Max(0.0, Math.Min(250.0, value));
			OnPropertyChanged("FoundLeanConcreteThickMm");
		}
	}

	public double FoundStripBeamWidthMm
	{
		get
		{
			return _foundStripBeamWidthMm;
		}
		set
		{
			_foundStripBeamWidthMm = Math.Max(150.0, Math.Min(1500.0, value));
			OnPropertyChanged("FoundStripBeamWidthMm");
		}
	}

	public double FoundStripBeamHeightMm
	{
		get
		{
			return _foundStripBeamHeightMm;
		}
		set
		{
			_foundStripBeamHeightMm = Math.Max(250.0, Math.Min(2500.0, value));
			OnPropertyChanged("FoundStripBeamHeightMm");
		}
	}

	public int FoundStripTopCount
	{
		get
		{
			return _foundStripTopCount;
		}
		set
		{
			_foundStripTopCount = Math.Max(2, Math.Min(12, value));
			OnPropertyChanged("FoundStripTopCount");
		}
	}

	public int FoundStripTopDia
	{
		get
		{
			return _foundStripTopDia;
		}
		set
		{
			_foundStripTopDia = Math.Max(12, Math.Min(36, value));
			OnPropertyChanged("FoundStripTopDia");
		}
	}

	public int FoundStripBotCount
	{
		get
		{
			return _foundStripBotCount;
		}
		set
		{
			_foundStripBotCount = Math.Max(2, Math.Min(12, value));
			OnPropertyChanged("FoundStripBotCount");
		}
	}

	public int FoundStripBotDia
	{
		get
		{
			return _foundStripBotDia;
		}
		set
		{
			_foundStripBotDia = Math.Max(12, Math.Min(36, value));
			OnPropertyChanged("FoundStripBotDia");
		}
	}

	public int FoundStripStirrupDia
	{
		get
		{
			return _foundStripStirrupDia;
		}
		set
		{
			_foundStripStirrupDia = Math.Max(6, Math.Min(16, value));
			OnPropertyChanged("FoundStripStirrupDia");
		}
	}

	public int FoundStripStirrupSpacing
	{
		get
		{
			return _foundStripStirrupSpacing;
		}
		set
		{
			_foundStripStirrupSpacing = Math.Max(50, Math.Min(300, value));
			OnPropertyChanged("FoundStripStirrupSpacing");
		}
	}

	public int FoundPileCount
	{
		get
		{
			return _foundPileCount;
		}
		set
		{
			_foundPileCount = Math.Max(1, Math.Min(25, value));
			OnPropertyChanged("FoundPileCount");
		}
	}

	public double FoundPileDiaMm
	{
		get
		{
			return _foundPileDiaMm;
		}
		set
		{
			_foundPileDiaMm = Math.Max(200.0, Math.Min(1200.0, value));
			OnPropertyChanged("FoundPileDiaMm");
		}
	}

	public double FoundPileSpacingMm
	{
		get
		{
			return _foundPileSpacingMm;
		}
		set
		{
			_foundPileSpacingMm = Math.Max(400.0, Math.Min(4000.0, value));
			OnPropertyChanged("FoundPileSpacingMm");
		}
	}

	public double FoundPileEmbedMm
	{
		get
		{
			return _foundPileEmbedMm;
		}
		set
		{
			_foundPileEmbedMm = Math.Max(50.0, Math.Min(300.0, value));
			OnPropertyChanged("FoundPileEmbedMm");
		}
	}

	public int FoundPileAnchorDia
	{
		get
		{
			return _foundPileAnchorDia;
		}
		set
		{
			_foundPileAnchorDia = Math.Max(12, Math.Min(32, value));
			OnPropertyChanged("FoundPileAnchorDia");
		}
	}

	public void NotifyCustomStirrupLinksChanged()
	{
		_useCustomPickedStirrups = true;
		int num = 0;
		if (CustomStirrupLinks != null)
		{
			foreach (CustomStirrupLink customStirrupLink in CustomStirrupLinks)
			{
				if (!string.Equals(customStirrupLink.LinkType, "BOX", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(customStirrupLink.LinkType, "CTIE_V", StringComparison.OrdinalIgnoreCase))
					{
						num++;
					}
				}
				else
				{
					num += 2;
				}
			}
		}
		_beamStirrupLegs = Math.Max(2, Math.Min(10, 2 + num));
		OnPropertyChanged("UseCustomPickedStirrups");
		OnPropertyChanged("BeamStirrupLegs");
		OnPropertyChanged("CustomStirrupLinks");
	}

	public Section2DRebarSpec Clone()
	{
		return new Section2DRebarSpec
		{
			CoverMm = CoverMm,
			ConcreteGrade = ConcreteGrade,
			SteelGrade = SteelGrade,
			AnchorUseTcvn = AnchorUseTcvn,
			AnchorFactorK = AnchorFactorK,
			LapFactorK = LapFactorK,
			AnchorFactorBotK = AnchorFactorBotK,
			LapFactorBotK = LapFactorBotK,
			AnchorAlphaBot = AnchorAlphaBot,
			BeamSupportBarRatio = BeamSupportBarRatio,
			StockBarLengthMm = StockBarLengthMm,
			BeamTopMainCount = BeamTopMainCount,
			BeamTopMainDia = BeamTopMainDia,
			BeamTopAddLeftCount = BeamTopAddLeftCount,
			BeamTopAddRightCount = BeamTopAddRightCount,
			BeamTopAddDia = BeamTopAddDia,
			BeamBotMainCount = BeamBotMainCount,
			BeamBotMainDia = BeamBotMainDia,
			BeamBotAddMidCount = BeamBotAddMidCount,
			BeamBotAddDia = BeamBotAddDia,
			BeamSideBarPairs = BeamSideBarPairs,
			BeamSideBarDia = BeamSideBarDia,
			BeamStirrupDia = BeamStirrupDia,
			BeamStirrupSupportSpacing = BeamStirrupSupportSpacing,
			BeamStirrupMidSpacing = BeamStirrupMidSpacing,
			BeamStirrupLegs = BeamStirrupLegs,
			UseCustomPickedStirrups = UseCustomPickedStirrups,
			CustomStirrupLinks = ((CustomStirrupLinks == null) ? new List<CustomStirrupLink>() : CustomStirrupLinks.Select((CustomStirrupLink x) => x.Clone()).ToList()),
			ColBarsX = ColBarsX,
			ColBarsY = ColBarsY,
			ColCornerDia = ColCornerDia,
			ColSideDia = ColSideDia,
			ColTieDia = ColTieDia,
			ColTieSpacing = ColTieSpacing,
			ColTiePattern = ColTiePattern,
			WallBoundaryLengthMm = WallBoundaryLengthMm,
			WallBoundaryPairs = WallBoundaryPairs,
			WallBoundaryDia = WallBoundaryDia,
			WallBoundaryTieDia = WallBoundaryTieDia,
			WallBoundaryTieSpacing = WallBoundaryTieSpacing,
			WallWebVertDia = WallWebVertDia,
			WallWebVertSpacing = WallWebVertSpacing,
			WallWebHorizDia = WallWebHorizDia,
			WallWebHorizSpacing = WallWebHorizSpacing,
			WallCTieDia = WallCTieDia,
			WallCTieSpacing = WallCTieSpacing,
			FoundBotXDia = FoundBotXDia,
			FoundBotXSpacing = FoundBotXSpacing,
			FoundBotYDia = FoundBotYDia,
			FoundBotYSpacing = FoundBotYSpacing,
			FoundHasTopMesh = FoundHasTopMesh,
			FoundTopXDia = FoundTopXDia,
			FoundTopXSpacing = FoundTopXSpacing,
			FoundHookHeightMm = FoundHookHeightMm,
			FoundColStarterCount = FoundColStarterCount,
			FoundColStarterDia = FoundColStarterDia,
			FoundColTieDia = FoundColTieDia,
			FoundColTieSpacing = FoundColTieSpacing,
			FoundLeanConcreteThickMm = FoundLeanConcreteThickMm,
			FoundStripBeamWidthMm = FoundStripBeamWidthMm,
			FoundStripBeamHeightMm = FoundStripBeamHeightMm,
			FoundStripTopCount = FoundStripTopCount,
			FoundStripTopDia = FoundStripTopDia,
			FoundStripBotCount = FoundStripBotCount,
			FoundStripBotDia = FoundStripBotDia,
			FoundStripStirrupDia = FoundStripStirrupDia,
			FoundStripStirrupSpacing = FoundStripStirrupSpacing,
			FoundPileCount = FoundPileCount,
			FoundPileDiaMm = FoundPileDiaMm,
			FoundPileSpacingMm = FoundPileSpacingMm,
			FoundPileEmbedMm = FoundPileEmbedMm,
			FoundPileAnchorDia = FoundPileAnchorDia
		};
	}

	public string GetSummaryText(Section2DCategory category, FoundationSubType subType = FoundationSubType.IsolatedFooting)
	{
		switch (category)
		{
		case Section2DCategory.Foundation:
			return subType switch
			{
				FoundationSubType.PileCapFooting => $"Đài {FoundPileCount} cọc D{FoundPileDiaMm:F0}: Đáy Ø{FoundBotXDia}a{FoundBotXSpacing}/Ø{FoundBotYDia}a{FoundBotYSpacing} | Cổ: {FoundColStarterCount}Ø{FoundColStarterDia}", 
				FoundationSubType.StripFooting => $"Móng băng: Cánh Ø{FoundBotXDia}a{FoundBotXSpacing} | Dầm {FoundStripBeamWidthMm:F0}x{FoundStripBeamHeightMm:F0} (T:{FoundStripTopCount}Ø{FoundStripTopDia} D:{FoundStripBotCount}Ø{FoundStripBotDia} Đ:Ø{FoundStripStirrupDia}a{FoundStripStirrupSpacing})", 
				_ => $"Móng đơn: Đáy Ø{FoundBotXDia}a{FoundBotXSpacing}/Ø{FoundBotYDia}a{FoundBotYSpacing} | Cổ: {FoundColStarterCount}Ø{FoundColStarterDia}", 
			};
		case Section2DCategory.Wall:
		{
			int value4 = WallBoundaryPairs * 2;
			return $"Biên: {value4}Ø{WallBoundaryDia} (Ø{WallBoundaryTieDia}a{WallBoundaryTieSpacing}) | Thân: ĐØ{WallWebVertDia}a{WallWebVertSpacing} - NØ{WallWebHorizDia}a{WallWebHorizSpacing}";
		}
		default:
			return "";
		case Section2DCategory.Beam:
		{
			string value2 = ((BeamTopAddLeftCount > 0 || BeamTopAddRightCount > 0) ? $"+{Math.Max(BeamTopAddLeftCount, BeamTopAddRightCount)}Ø{BeamTopAddDia}" : "");
			string value3 = ((BeamBotAddMidCount <= 0) ? "" : $"+{BeamBotAddMidCount}Ø{BeamBotAddDia}");
			return $"T:{BeamTopMainCount}Ø{BeamTopMainDia}{value2} | D:{BeamBotMainCount}Ø{BeamBotMainDia}{value3} | Đ:Ø{BeamStirrupDia}a{BeamStirrupSupportSpacing}/{BeamStirrupMidSpacing}";
		}
		case Section2DCategory.Column:
		{
			int value = Math.Max(4, 2 * (ColBarsX + ColBarsY) - 4);
			return $"{value}Ø{ColCornerDia} ({ColBarsX}x{ColBarsY}) | Đai Ø{ColTieDia}a{ColTieSpacing}";
		}
		}
	}

	internal static bool L8jyEIwoSykQ9wuvSZSO()
	{
		return ABDqhAwoypcZcytm7oj4 == null;
	}
}
