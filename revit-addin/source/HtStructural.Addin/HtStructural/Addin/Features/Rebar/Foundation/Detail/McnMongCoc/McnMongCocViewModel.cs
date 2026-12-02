using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class McnMongCocViewModel : ObservableObject
{
	private UIDocument j5miwNHrbO2;

	private Document rX7iwcyrG57;

	private McnMongCocSettings YpaiwTwBsla;

	private readonly McnMongCocHandler hJRiw3MusHG;

	private readonly ExternalEvent SuniwZasYcR;

	[CompilerGenerated]
	private Action vWHiwPZXxMl;

	[CompilerGenerated]
	private ICommand joViwRRwLL8;

	[CompilerGenerated]
	private ICommand ULWiwJvvJpF;

	[CompilerGenerated]
	private ICommand dQwiwDK0vcp;

	[CompilerGenerated]
	private ICommand o02iwbeZ4Xs;

	[CompilerGenerated]
	private ICommand RQ0iwvDb3sk;

	[CompilerGenerated]
	private ICommand ImPiwB1ub1d;

	[CompilerGenerated]
	private ICommand wnfiwGJ10UJ;

	[CompilerGenerated]
	private ICommand Leuiwhdx54L;

	[CompilerGenerated]
	private ICommand cpMiwwhAa3H;

	[CompilerGenerated]
	private ICommand MxRiwQELBx4;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> mtjiw6ClTes;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> nbuiwrMRkVo;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> oWPiwXCXxqt;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> Bn2iw0psGRw;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> BQRiw2nfS3G;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> Eiciwfi6DMh;

	[CompilerGenerated]
	private ObservableCollection<string> i1ViwIBPEgW = new ObservableCollection<string>();

	private ElementDisplayItem<ViewFamilyType> Qr9iwyNRBLN;

	[CompilerGenerated]
	private ObservableCollection<string> pNHiwS95iJC = new ObservableCollection<string>();

	private string IZjiwWI3QUC;

	private ElementDisplayItem<DimensionType> Tx1iw8x8qLc;

	private ElementDisplayItem<FamilySymbol> SEHiw5SwqcH;

	private ElementDisplayItem<FamilySymbol> MoUiwuj3CQc;

	private ElementDisplayItem<FamilySymbol> bUgiw1PvvGo;

	private ElementDisplayItem<FamilySymbol> J8Riw7XivAf;

	private ElementDisplayItem<FamilySymbol> acXiwO0ofN1;

	private ElementDisplayItem<SpotDimensionType> u2miwqV3662;

	private ElementDisplayItem<FamilySymbol> YJDiwgLTR2l;

	private ElementDisplayItem<FamilySymbol> Mqoiwa9CVp7;

	[CompilerGenerated]
	private ObservableCollection<string> zODiwKscl69 = new ObservableCollection<string>();

	private bool amhiwExy4mc;

	private string vStiw4QJsxV;

	private string O80iwowWIdZ = "Default";

	private string M9DiwkogwMG;

	private static object wWadGNQnEOyP0BkJku6I;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return vWHiwPZXxMl;
		}
		[CompilerGenerated]
		set
		{
			vWHiwPZXxMl = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return joViwRRwLL8;
		}
		[CompilerGenerated]
		private set
		{
			joViwRRwLL8 = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return ULWiwJvvJpF;
		}
		[CompilerGenerated]
		private set
		{
			ULWiwJvvJpF = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return dQwiwDK0vcp;
		}
		[CompilerGenerated]
		private set
		{
			dQwiwDK0vcp = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return o02iwbeZ4Xs;
		}
		[CompilerGenerated]
		private set
		{
			o02iwbeZ4Xs = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return RQ0iwvDb3sk;
		}
		[CompilerGenerated]
		private set
		{
			RQ0iwvDb3sk = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return ImPiwB1ub1d;
		}
		[CompilerGenerated]
		private set
		{
			ImPiwB1ub1d = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return wnfiwGJ10UJ;
		}
		[CompilerGenerated]
		private set
		{
			wnfiwGJ10UJ = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return Leuiwhdx54L;
		}
		[CompilerGenerated]
		private set
		{
			Leuiwhdx54L = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return cpMiwwhAa3H;
		}
		[CompilerGenerated]
		private set
		{
			cpMiwwhAa3H = value;
		}
	}

	public ICommand ScanViewCommand
	{
		[CompilerGenerated]
		get
		{
			return MxRiwQELBx4;
		}
		[CompilerGenerated]
		private set
		{
			MxRiwQELBx4 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return mtjiw6ClTes;
		}
		[CompilerGenerated]
		set
		{
			mtjiw6ClTes = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return nbuiwrMRkVo;
		}
		[CompilerGenerated]
		set
		{
			nbuiwrMRkVo = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return oWPiwXCXxqt;
		}
		[CompilerGenerated]
		set
		{
			oWPiwXCXxqt = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> DetailFamilies
	{
		[CompilerGenerated]
		get
		{
			return Bn2iw0psGRw;
		}
		[CompilerGenerated]
		set
		{
			Bn2iw0psGRw = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return BQRiw2nfS3G;
		}
		[CompilerGenerated]
		set
		{
			BQRiw2nfS3G = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> SectionViewFamilyTypes
	{
		[CompilerGenerated]
		get
		{
			return Eiciwfi6DMh;
		}
		[CompilerGenerated]
		set
		{
			Eiciwfi6DMh = value;
		}
	}

	public ObservableCollection<string> SectionViewTemplateNames
	{
		[CompilerGenerated]
		get
		{
			return i1ViwIBPEgW;
		}
		[CompilerGenerated]
		set
		{
			i1ViwIBPEgW = value;
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedSectionViewFamilyType
	{
		get
		{
			return Qr9iwyNRBLN;
		}
		set
		{
			Qr9iwyNRBLN = value;
			OnPropertyChanged("SelectedSectionViewFamilyType");
		}
	}

	public string SelectedSectionViewTemplateName
	{
		get
		{
			if (string.IsNullOrEmpty(YpaiwTwBsla.SelectedSectionViewTemplateName))
			{
				return "<Không áp dụng>";
			}
			return YpaiwTwBsla.SelectedSectionViewTemplateName;
		}
		set
		{
			YpaiwTwBsla.SelectedSectionViewTemplateName = ((!(value == "<Không áp dụng>")) ? (value ?? "") : "");
			OnPropertyChanged("SelectedSectionViewTemplateName");
		}
	}

	public ObservableCollection<string> FoundationTypeNames
	{
		[CompilerGenerated]
		get
		{
			return pNHiwS95iJC;
		}
		[CompilerGenerated]
		set
		{
			pNHiwS95iJC = value;
		}
	}

	public string SelectedFoundationTypeName
	{
		get
		{
			return IZjiwWI3QUC;
		}
		set
		{
			IZjiwWI3QUC = value;
			OnPropertyChanged("SelectedFoundationTypeName");
			YpaiwTwBsla.SelectedFoundationTypeName = ((value == "(Tự động nhận diện)") ? null : value);
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return Tx1iw8x8qLc;
		}
		set
		{
			Tx1iw8x8qLc = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedMainTagType
	{
		get
		{
			return SEHiw5SwqcH;
		}
		set
		{
			SEHiw5SwqcH = value;
			OnPropertyChanged("SelectedMainTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedLeftTagType
	{
		get
		{
			return MoUiwuj3CQc;
		}
		set
		{
			MoUiwuj3CQc = value;
			OnPropertyChanged("SelectedLeftTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedRightTagType
	{
		get
		{
			return bUgiw1PvvGo;
		}
		set
		{
			bUgiw1PvvGo = value;
			OnPropertyChanged("SelectedRightTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSideTagType
	{
		get
		{
			return J8Riw7XivAf;
		}
		set
		{
			J8Riw7XivAf = value;
			OnPropertyChanged("SelectedSideTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedVerticalTagType
	{
		get
		{
			return acXiwO0ofN1;
		}
		set
		{
			acXiwO0ofN1 = value;
			OnPropertyChanged("SelectedVerticalTagType");
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return u2miwqV3662;
		}
		set
		{
			u2miwqV3662 = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineFamily
	{
		get
		{
			return YJDiwgLTR2l;
		}
		set
		{
			YJDiwgLTR2l = value;
			OnPropertyChanged("SelectedBreakLineFamily");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedPileFamily
	{
		get
		{
			return Mqoiwa9CVp7;
		}
		set
		{
			Mqoiwa9CVp7 = value;
			OnPropertyChanged("SelectedPileFamily");
		}
	}

	public bool IsCreateDimHeight
	{
		get
		{
			return YpaiwTwBsla.IsCreateDimHeight;
		}
		set
		{
			YpaiwTwBsla.IsCreateDimHeight = value;
			OnPropertyChanged("IsCreateDimHeight");
		}
	}

	public bool IsCreateDimBottom
	{
		get
		{
			return YpaiwTwBsla.IsCreateDimBottom;
		}
		set
		{
			YpaiwTwBsla.IsCreateDimBottom = value;
			OnPropertyChanged("IsCreateDimBottom");
		}
	}

	public double DimOffsetHeight
	{
		get
		{
			return YpaiwTwBsla.DimOffsetHeight;
		}
		set
		{
			YpaiwTwBsla.DimOffsetHeight = value;
			OnPropertyChanged("DimOffsetHeight");
		}
	}

	public double DimOffsetBottom
	{
		get
		{
			return YpaiwTwBsla.DimOffsetBottom;
		}
		set
		{
			YpaiwTwBsla.DimOffsetBottom = value;
			OnPropertyChanged("DimOffsetBottom");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return YpaiwTwBsla.IsCreateSpotElevation;
		}
		set
		{
			YpaiwTwBsla.IsCreateSpotElevation = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public double ElevationOffsetX
	{
		get
		{
			return YpaiwTwBsla.ElevationOffsetX;
		}
		set
		{
			YpaiwTwBsla.ElevationOffsetX = value;
			OnPropertyChanged("ElevationOffsetX");
		}
	}

	public int TagOptionMode
	{
		get
		{
			return YpaiwTwBsla.TagOptionMode;
		}
		set
		{
			YpaiwTwBsla.TagOptionMode = value;
			OnPropertyChanged("TagOptionMode");
			OnPropertyChanged("IsTagOption1");
			OnPropertyChanged("IsTagOption2");
		}
	}

	public bool IsTagOption1
	{
		get
		{
			return YpaiwTwBsla.TagOptionMode == 0;
		}
		set
		{
			if (value)
			{
				TagOptionMode = 0;
			}
		}
	}

	public bool IsTagOption2
	{
		get
		{
			return YpaiwTwBsla.TagOptionMode == 1;
		}
		set
		{
			if (value)
			{
				TagOptionMode = 1;
			}
		}
	}

	public bool IsTagTopRebar
	{
		get
		{
			return YpaiwTwBsla.IsTagTopRebar;
		}
		set
		{
			YpaiwTwBsla.IsTagTopRebar = value;
			OnPropertyChanged("IsTagTopRebar");
		}
	}

	public bool IsTagBottomRebar
	{
		get
		{
			return YpaiwTwBsla.IsTagBottomRebar;
		}
		set
		{
			YpaiwTwBsla.IsTagBottomRebar = value;
			OnPropertyChanged("IsTagBottomRebar");
		}
	}

	public bool IsTagSideRebar
	{
		get
		{
			return YpaiwTwBsla.IsTagSideRebar;
		}
		set
		{
			YpaiwTwBsla.IsTagSideRebar = value;
			OnPropertyChanged("IsTagSideRebar");
		}
	}

	public bool IsTagVerticalRebar
	{
		get
		{
			return YpaiwTwBsla.IsTagVerticalRebar;
		}
		set
		{
			YpaiwTwBsla.IsTagVerticalRebar = value;
			OnPropertyChanged("IsTagVerticalRebar");
		}
	}

	public double TagOffsetX
	{
		get
		{
			return YpaiwTwBsla.TagOffsetX;
		}
		set
		{
			YpaiwTwBsla.TagOffsetX = value;
			OnPropertyChanged("TagOffsetX");
		}
	}

	public double TagStepY
	{
		get
		{
			return YpaiwTwBsla.TagStepY;
		}
		set
		{
			YpaiwTwBsla.TagStepY = value;
			OnPropertyChanged("TagStepY");
		}
	}

	public double TagTopParallelOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagTopParallelOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagTopParallelOffsetY = value;
			OnPropertyChanged("TagTopParallelOffsetY");
		}
	}

	public double TagTopDotOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagTopDotOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagTopDotOffsetY = value;
			OnPropertyChanged("TagTopDotOffsetY");
		}
	}

	public double TagBotParallelOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagBotParallelOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagBotParallelOffsetY = value;
			OnPropertyChanged("TagBotParallelOffsetY");
		}
	}

	public double TagBotDotOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagBotDotOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagBotDotOffsetY = value;
			OnPropertyChanged("TagBotDotOffsetY");
		}
	}

	public double TagSideOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagSideOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagSideOffsetY = value;
			OnPropertyChanged("TagSideOffsetY");
		}
	}

	public double TagVerticalOffsetY
	{
		get
		{
			return YpaiwTwBsla.TagVerticalOffsetY;
		}
		set
		{
			YpaiwTwBsla.TagVerticalOffsetY = value;
			OnPropertyChanged("TagVerticalOffsetY");
		}
	}

	public double TagVerticalOffsetX
	{
		get
		{
			return YpaiwTwBsla.TagVerticalOffsetX;
		}
		set
		{
			YpaiwTwBsla.TagVerticalOffsetX = value;
			OnPropertyChanged("TagVerticalOffsetX");
		}
	}

	public double TopTagOffsetMM
	{
		get
		{
			return YpaiwTwBsla.TopTagOffsetMM;
		}
		set
		{
			YpaiwTwBsla.TopTagOffsetMM = value;
			OnPropertyChanged("TopTagOffsetMM");
		}
	}

	public double BottomTagOffsetMM
	{
		get
		{
			return YpaiwTwBsla.BottomTagOffsetMM;
		}
		set
		{
			YpaiwTwBsla.BottomTagOffsetMM = value;
			OnPropertyChanged("BottomTagOffsetMM");
		}
	}

	public double ShoulderLengthMM
	{
		get
		{
			return YpaiwTwBsla.ShoulderLengthMM;
		}
		set
		{
			YpaiwTwBsla.ShoulderLengthMM = value;
			OnPropertyChanged("ShoulderLengthMM");
		}
	}

	public double LongitudinalTagShiftMM
	{
		get
		{
			return YpaiwTwBsla.LongitudinalTagShiftMM;
		}
		set
		{
			YpaiwTwBsla.LongitudinalTagShiftMM = value;
			OnPropertyChanged("LongitudinalTagShiftMM");
		}
	}

	public string TopLayerComment
	{
		get
		{
			return YpaiwTwBsla.TopLayerComment;
		}
		set
		{
			YpaiwTwBsla.TopLayerComment = value;
			OnPropertyChanged("TopLayerComment");
		}
	}

	public string BottomLayerComment
	{
		get
		{
			return YpaiwTwBsla.BottomLayerComment;
		}
		set
		{
			YpaiwTwBsla.BottomLayerComment = value;
			OnPropertyChanged("BottomLayerComment");
		}
	}

	public string SideHorizontalLayerComment
	{
		get
		{
			return YpaiwTwBsla.SideHorizontalLayerComment;
		}
		set
		{
			YpaiwTwBsla.SideHorizontalLayerComment = value;
			OnPropertyChanged("SideHorizontalLayerComment");
		}
	}

	public string SideVerticalLayerComment
	{
		get
		{
			return YpaiwTwBsla.SideVerticalLayerComment;
		}
		set
		{
			YpaiwTwBsla.SideVerticalLayerComment = value;
			OnPropertyChanged("SideVerticalLayerComment");
		}
	}

	public string ConstructionLayerComment
	{
		get
		{
			return YpaiwTwBsla.ConstructionLayerComment;
		}
		set
		{
			YpaiwTwBsla.ConstructionLayerComment = value;
			OnPropertyChanged("ConstructionLayerComment");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return YpaiwTwBsla.IsCreateBreakLine;
		}
		set
		{
			YpaiwTwBsla.IsCreateBreakLine = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public double BreakLineColumnOffset
	{
		get
		{
			return YpaiwTwBsla.BreakLineColumnOffset;
		}
		set
		{
			YpaiwTwBsla.BreakLineColumnOffset = value;
			OnPropertyChanged("BreakLineColumnOffset");
		}
	}

	public double BreakLineBeamOffset
	{
		get
		{
			return YpaiwTwBsla.BreakLineBeamOffset;
		}
		set
		{
			YpaiwTwBsla.BreakLineBeamOffset = value;
			OnPropertyChanged("BreakLineBeamOffset");
		}
	}

	public bool IsCreateBreakLineSlab
	{
		get
		{
			return YpaiwTwBsla.IsCreateBreakLineSlab;
		}
		set
		{
			YpaiwTwBsla.IsCreateBreakLineSlab = value;
			OnPropertyChanged("IsCreateBreakLineSlab");
		}
	}

	public double BreakLineSlabOffset
	{
		get
		{
			return YpaiwTwBsla.BreakLineSlabOffset;
		}
		set
		{
			YpaiwTwBsla.BreakLineSlabOffset = value;
			OnPropertyChanged("BreakLineSlabOffset");
		}
	}

	public bool IsPlace2DPile
	{
		get
		{
			return YpaiwTwBsla.IsPlace2DPile;
		}
		set
		{
			YpaiwTwBsla.IsPlace2DPile = value;
			OnPropertyChanged("IsPlace2DPile");
		}
	}

	public double PileMaxWidth
	{
		get
		{
			return YpaiwTwBsla.PileMaxWidth;
		}
		set
		{
			YpaiwTwBsla.PileMaxWidth = value;
			OnPropertyChanged("PileMaxWidth");
		}
	}

	public bool CleanupTags
	{
		get
		{
			return YpaiwTwBsla.CleanupTags;
		}
		set
		{
			YpaiwTwBsla.CleanupTags = value;
			OnPropertyChanged("CleanupTags");
		}
	}

	public bool CleanupDimensions
	{
		get
		{
			return YpaiwTwBsla.CleanupDimensions;
		}
		set
		{
			YpaiwTwBsla.CleanupDimensions = value;
			OnPropertyChanged("CleanupDimensions");
		}
	}

	public bool CleanupDetailLines
	{
		get
		{
			return YpaiwTwBsla.CleanupDetailLines;
		}
		set
		{
			YpaiwTwBsla.CleanupDetailLines = value;
			OnPropertyChanged("CleanupDetailLines");
		}
	}

	public bool CleanupDetailComponents
	{
		get
		{
			return YpaiwTwBsla.CleanupDetailComponents;
		}
		set
		{
			YpaiwTwBsla.CleanupDetailComponents = value;
			OnPropertyChanged("CleanupDetailComponents");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return zODiwKscl69;
		}
		[CompilerGenerated]
		set
		{
			zODiwKscl69 = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return vStiw4QJsxV;
		}
		set
		{
			if (!(vStiw4QJsxV != value))
			{
				return;
			}
			vStiw4QJsxV = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!amhiwExy4mc && File.Exists(Anyih72rLoi(value)))
				{
					atIihYR6VWt();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return O80iwowWIdZ;
		}
		set
		{
			bool flag = O80iwowWIdZ != value;
			if (flag)
			{
				O80iwowWIdZ = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (vStiw4QJsxV != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (vStiw4QJsxV != value)
			{
				SelectedConfigItem = value;
			}
			if (flag && !amhiwExy4mc && !string.IsNullOrEmpty(value) && File.Exists(Anyih72rLoi(value)) && !SavedConfigs.Contains(value))
			{
				atIihYR6VWt();
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return M9DiwkogwMG;
		}
		set
		{
			M9DiwkogwMG = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public McnMongCocViewModel(UIDocument uidocument_1)
	{
		j5miwNHrbO2 = uidocument_1;
		rX7iwcyrG57 = uidocument_1.Document;
		Ql1ihOgeZ33();
		L5qihFAqTqH();
		B1iihq81Wig();
		atIihYR6VWt();
		hJRiw3MusHG = new McnMongCocHandler(this);
		try
		{
			SuniwZasYcR = ExternalEvent.Create(hJRiw3MusHG);
		}
		catch
		{
		}
		AArihu65XN5();
		try
		{
			tWViwLMrMUq(uidocument_1, bool_1: true);
		}
		catch
		{
		}
	}

	private void AArihu65XN5()
	{
		ExecuteCommand = new RelayCommand(juiiwnVJYI7);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(QB6iht43yBc);
		AddConfigCommand = new RelayCommand(mgJihKrHu6T);
		DeleteConfigCommand = new RelayCommand(loeihEZgYUB);
		ImportConfigCommand = new RelayCommand(SwWih4sYaEF);
		ExportConfigCommand = new RelayCommand(VkYihomOCRf);
		MoveUpCommand = new RelayCommand(l6KihkRG9QL);
		MoveDownCommand = new RelayCommand(fuJihAkfWLn);
		ScanViewCommand = new RelayCommand(oRCiwH0aQWh);
	}

	private string WYAih1QoLEV()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string Anyih72rLoi(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			string_4 = "Default";
		}
		return Path.Combine(WYAih1QoLEV(), string_4 + ".json");
	}

	private void Ql1ihOgeZ33()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongCoc"), "machine.json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path);
				var anonymousTypeObject = new
				{
					ConfigFolderPath = ""
				};
				var anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
				if (!string.IsNullOrEmpty(anon.ConfigFolderPath) && Directory.Exists(anon.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
	}

	private void B1iihq81Wig()
	{
		amhiwExy4mc = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = WYAih1QoLEV();
			if (Directory.Exists(path))
			{
				foreach (string item in from f in Directory.GetFiles(path, "*.json")
					where !Path.GetFileName(f).Equals("machine.json", StringComparison.OrdinalIgnoreCase)
					select f)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(item));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigName) || !SavedConfigs.Contains(selectedConfigName))
			{
				if (string.IsNullOrEmpty(SelectedConfigName))
				{
					SelectedConfigName = "Default";
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		finally
		{
			amhiwExy4mc = false;
		}
	}

	private bool Fj1ihgetCOL(string string_4)
	{
		try
		{
			string path = Anyih72rLoi(string_4);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(YpaiwTwBsla, Formatting.Indented);
			File.WriteAllText(path, contents);
			return true;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private McnMongCocSettings paQihaLcQ4V(string string_4)
	{
		try
		{
			string path = Anyih72rLoi(string_4);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<McnMongCocSettings>(File.ReadAllText(path)) ?? new McnMongCocSettings();
			}
		}
		catch
		{
		}
		return new McnMongCocSettings();
	}

	private void mgJihKrHu6T(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateName);
		}
		else if (!SavedConfigs.Contains(SelectedConfigName))
		{
			GAvihpo92r5();
			if (Fj1ihgetCOL(SelectedConfigName))
			{
				if (!SavedConfigs.Contains(SelectedConfigName))
				{
					SavedConfigs.Add(SelectedConfigName);
				}
				amhiwExy4mc = true;
				SelectedConfigItem = SelectedConfigName;
				amhiwExy4mc = false;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_TemplateExists, SelectedConfigName));
		}
	}

	private void loeihEZgYUB(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", Strings.Common_Msg_CannotDeleteDefaultConfig);
			return;
		}
		string path = Anyih72rLoi(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			B1iihq81Wig();
			SelectedConfigName = "Default";
		}
	}

	private void SwWih4sYaEF(object object_2)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Import Template";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
				File.Copy(openFileDialog.FileName, Anyih72rLoi(fileNameWithoutExtension), overwrite: true);
				B1iihq81Wig();
				SelectedConfigName = fileNameWithoutExtension;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void VkYihomOCRf(object object_2)
	{
		try
		{
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				return;
			}
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "JSON Files (*.json)|*.json";
			saveFileDialog.FileName = SelectedConfigName + ".json";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string text = Anyih72rLoi(SelectedConfigName);
				if (!File.Exists(text))
				{
					QB6iht43yBc(null);
					text = Anyih72rLoi(SelectedConfigName);
				}
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void l6KihkRG9QL(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				amhiwExy4mc = true;
				SavedConfigs.Move(num, num - 1);
				amhiwExy4mc = false;
			}
		}
	}

	private void fuJihAkfWLn(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				amhiwExy4mc = true;
				SavedConfigs.Move(num, num + 1);
				amhiwExy4mc = false;
			}
		}
	}

	private void L5qihFAqTqH()
	{
		IOrderedEnumerable<DimensionType> source = from DimensionType x in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x;
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source2 = from FamilySymbol x in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x;
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		Category category = rX7iwcyrG57.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			IOrderedEnumerable<GraphicsStyle> source3 = from Category c in category.SubCategories
				select c.GetGraphicsStyle(GraphicsStyleType.Projection) into gs
				where gs != null
				orderby gs.Name
				select gs;
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source3.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		}
		else
		{
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>();
		}
		IOrderedEnumerable<SpotDimensionType> source4 = from SpotDimensionType x in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x;
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>(source4.Select((SpotDimensionType x) => new ElementDisplayItem<SpotDimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source5 = from FamilySymbol x in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.FamilyName + " : " + x.Name
			select x;
		DetailFamilies = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source5.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.FamilyName + " : " + x.Name, x)));
		IOrderedEnumerable<ViewFamilyType> source6 = from ViewFamilyType x in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail
			orderby x.ViewFamily == ViewFamily.Section descending, x.Name
			select x;
		SectionViewFamilyTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source6.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		List<string> list = (from v in new FilteredElementCollector(rX7iwcyrG57).OfClass(typeof(Autodesk.Revit.DB.View)).Cast<Autodesk.Revit.DB.View>().Where((Autodesk.Revit.DB.View v) =>
			{
				if (!v.IsTemplate)
				{
					return false;
				}
				return v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Elevation;
			})
			orderby v.Name
			select v.Name).ToList();
		SectionViewTemplateNames.Clear();
		SectionViewTemplateNames.Add("<Không áp dụng>");
		foreach (string item in list)
		{
			SectionViewTemplateNames.Add(item);
		}
	}

	private void atIihYR6VWt()
	{
		YpaiwTwBsla = paQihaLcQ4V(SelectedConfigName);
		PorihdufF3p();
	}

	private void PorihdufF3p()
	{
		OnPropertyChanged("IsCreateDimHeight");
		OnPropertyChanged("IsCreateDimBottom");
		OnPropertyChanged("DimOffsetHeight");
		OnPropertyChanged("DimOffsetBottom");
		OnPropertyChanged("IsCreateSpotElevation");
		OnPropertyChanged("ElevationOffsetX");
		OnPropertyChanged("TagOptionMode");
		OnPropertyChanged("IsTagOption1");
		OnPropertyChanged("IsTagOption2");
		OnPropertyChanged("IsTagTopRebar");
		OnPropertyChanged("IsTagBottomRebar");
		OnPropertyChanged("IsTagSideRebar");
		OnPropertyChanged("IsTagVerticalRebar");
		OnPropertyChanged("TagOffsetX");
		OnPropertyChanged("TagStepY");
		OnPropertyChanged("TagTopParallelOffsetY");
		OnPropertyChanged("TagTopDotOffsetY");
		OnPropertyChanged("TagBotParallelOffsetY");
		OnPropertyChanged("TagBotDotOffsetY");
		OnPropertyChanged("TagSideOffsetY");
		OnPropertyChanged("TagVerticalOffsetY");
		OnPropertyChanged("TagVerticalOffsetX");
		OnPropertyChanged("TopTagOffsetMM");
		OnPropertyChanged("BottomTagOffsetMM");
		OnPropertyChanged("ShoulderLengthMM");
		OnPropertyChanged("LongitudinalTagShiftMM");
		OnPropertyChanged("TopLayerComment");
		OnPropertyChanged("BottomLayerComment");
		OnPropertyChanged("SideHorizontalLayerComment");
		OnPropertyChanged("SideVerticalLayerComment");
		OnPropertyChanged("ConstructionLayerComment");
		OnPropertyChanged("IsCreateBreakLine");
		OnPropertyChanged("BreakLineColumnOffset");
		OnPropertyChanged("BreakLineBeamOffset");
		OnPropertyChanged("IsCreateBreakLineSlab");
		OnPropertyChanged("BreakLineSlabOffset");
		OnPropertyChanged("IsPlace2DPile");
		OnPropertyChanged("PileMaxWidth");
		OnPropertyChanged("CleanupTags");
		OnPropertyChanged("CleanupDimensions");
		OnPropertyChanged("CleanupDetailLines");
		OnPropertyChanged("CleanupDetailComponents");
		OnPropertyChanged("SelectedSectionViewTemplateName");
		if (SectionViewFamilyTypes != null && SectionViewFamilyTypes.Any())
		{
			SelectedSectionViewFamilyType = SectionViewFamilyTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSectionViewFamilyTypeName) ?? SectionViewFamilyTypes.First();
		}
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedDimTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedMainTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedMainTagTypeName) ?? TagTypes.First();
			SelectedLeftTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedLeftTagTypeName) ?? TagTypes.First();
			SelectedRightTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedRightTagTypeName) ?? TagTypes.First();
			SelectedSideTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSideTagTypeName) ?? TagTypes.First();
			SelectedVerticalTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedVerticalTagTypeName) ?? TagTypes.First();
		}
		if (SpotElevationTypes != null && SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> elementDisplayItem_10) => elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSpotElevationTypeName) ?? SpotElevationTypes.First();
		}
		if (DetailFamilies != null && DetailFamilies.Any())
		{
			string w7KR04yQxMj = YpaiwTwBsla.BreakLineFamilyName;
			string breakLineFamilyTypeName = YpaiwTwBsla.BreakLineFamilyTypeName;
			string INtR0Etn7FH = (string.IsNullOrEmpty(breakLineFamilyTypeName) ? "" : (w7KR04yQxMj + " : " + breakLineFamilyTypeName));
			SelectedBreakLineFamily = DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == INtR0Etn7FH) ?? DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.StartsWith(w7KR04yQxMj ?? "")) ?? DetailFamilies.FirstOrDefault();
			string IahR0kwENqu = YpaiwTwBsla.PileFamilyName;
			string pileFamilyTypeName = YpaiwTwBsla.PileFamilyTypeName;
			string iKoR0omqOyr = ((!string.IsNullOrEmpty(pileFamilyTypeName)) ? (IahR0kwENqu + " : " + pileFamilyTypeName) : "");
			SelectedPileFamily = DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == iKoR0omqOyr) ?? DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.StartsWith(IahR0kwENqu ?? "")) ?? DetailFamilies.FirstOrDefault();
		}
	}

	private void GAvihpo92r5()
	{
		McnMongCocSettings ypaiwTwBsla = YpaiwTwBsla;
		ElementDisplayItem<ViewFamilyType> selectedSectionViewFamilyType = SelectedSectionViewFamilyType;
		object obj;
		if (selectedSectionViewFamilyType != null)
		{
			obj = selectedSectionViewFamilyType.DisplayName;
			if (obj != null)
			{
				goto IL_001d;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_001d;
		IL_001d:
		ypaiwTwBsla.SelectedSectionViewFamilyTypeName = (string)obj;
		YpaiwTwBsla.SelectedDimTypeName = SelectedDimensionType?.DisplayName;
		YpaiwTwBsla.SelectedMainTagTypeName = SelectedMainTagType?.DisplayName;
		YpaiwTwBsla.SelectedLeftTagTypeName = SelectedLeftTagType?.DisplayName;
		YpaiwTwBsla.SelectedRightTagTypeName = SelectedRightTagType?.DisplayName;
		YpaiwTwBsla.SelectedSideTagTypeName = SelectedSideTagType?.DisplayName;
		YpaiwTwBsla.SelectedVerticalTagTypeName = SelectedVerticalTagType?.DisplayName;
		YpaiwTwBsla.SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName;
		FamilySymbol familySymbol = SelectedBreakLineFamily?.Element;
		if (familySymbol != null)
		{
			YpaiwTwBsla.BreakLineFamilyName = familySymbol.FamilyName;
			YpaiwTwBsla.BreakLineFamilyTypeName = familySymbol.Name;
		}
		FamilySymbol familySymbol2 = SelectedPileFamily?.Element;
		if (familySymbol2 != null)
		{
			YpaiwTwBsla.PileFamilyName = familySymbol2.FamilyName;
			YpaiwTwBsla.PileFamilyTypeName = familySymbol2.Name;
		}
	}

	private void QB6iht43yBc(object object_2)
	{
		GAvihpo92r5();
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		if (Fj1ihgetCOL(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
	}

	private void Close(object obj)
	{
		try
		{
			QB6iht43yBc(null);
		}
		catch
		{
		}
		CloseAction?.Invoke();
	}

	public void i27ihz84SAM(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			string_4 = "Default";
		}
		B1iihq81Wig();
		if (SavedConfigs.Contains(string_4))
		{
			SelectedConfigItem = string_4;
		}
		else
		{
			SelectedConfigName = string_4;
		}
	}

	public void f7XiwVO3nbb()
	{
		try
		{
			QB6iht43yBc(null);
		}
		catch
		{
		}
	}

	private void juiiwnVJYI7(object object_2)
	{
		QB6iht43yBc(null);
		hJRiw3MusHG.Request = McnMongCocRequestId.Execute;
		SuniwZasYcR?.Raise();
	}

	public void jFiiwsFOnLW(UIDocument uidocument_1)
	{
		j5miwNHrbO2 = uidocument_1;
		rX7iwcyrG57 = uidocument_1.Document;
		try
		{
			McnMongCocAnnotator ptwLISiGKCofAy6EX3t3 = new McnMongCocAnnotator(j5miwNHrbO2, YpaiwTwBsla);
			if (rX7iwcyrG57.ActiveView is ViewSheet viewSheet)
			{
				List<ViewSection> list = new List<ViewSection>();
				foreach (ElementId allViewport in viewSheet.GetAllViewports())
				{
					if (rX7iwcyrG57.GetElement(allViewport) is Viewport viewport && rX7iwcyrG57.GetElement(viewport.ViewId) is ViewSection item)
					{
						list.Add(item);
					}
				}
				if (list.Count != 0)
				{
					foreach (ViewSection item2 in list)
					{
						ptwLISiGKCofAy6EX3t3.I1jiG4QAMWi(item2);
					}
					return;
				}
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Warning, "Sheet này không có Section View nào.");
			}
			else
			{
				ptwLISiGKCofAy6EX3t3.I1jiG4QAMWi();
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	private void oRCiwH0aQWh(object object_2)
	{
		hJRiw3MusHG.Request = McnMongCocRequestId.ScanView;
		SuniwZasYcR?.Raise();
	}

	public void BNbiwUaydkP(UIDocument uidocument_1)
	{
		tWViwLMrMUq(uidocument_1, bool_1: false);
	}

	public void tWViwLMrMUq(UIDocument uidocument_1, bool bool_1)
	{
		j5miwNHrbO2 = uidocument_1;
		rX7iwcyrG57 = uidocument_1.Document;
		try
		{
			List<Autodesk.Revit.DB.View> list = (from elementId_0 in uidocument_1.Selection.GetElementIds()
				select rX7iwcyrG57.GetElement(elementId_0) into e
				where e is Autodesk.Revit.DB.View view3 && !view3.IsTemplate
				select e).Cast<Autodesk.Revit.DB.View>().ToList();
			List<Autodesk.Revit.DB.View> list2 = new List<Autodesk.Revit.DB.View>();
			foreach (Autodesk.Revit.DB.View item in list)
			{
				if (item is ViewSheet viewSheet)
				{
					foreach (ElementId allViewport in viewSheet.GetAllViewports())
					{
						if (rX7iwcyrG57.GetElement(allViewport) is Viewport viewport && rX7iwcyrG57.GetElement(viewport.ViewId) is Autodesk.Revit.DB.View { IsTemplate: false } view)
						{
							list2.Add(view);
						}
					}
				}
				else
				{
					list2.Add(item);
				}
			}
			if (list2.Count == 0 && rX7iwcyrG57.ActiveView != null)
			{
				Autodesk.Revit.DB.View activeView = rX7iwcyrG57.ActiveView;
				if (activeView is ViewSheet viewSheet2)
				{
					foreach (ElementId allViewport2 in viewSheet2.GetAllViewports())
					{
						if (rX7iwcyrG57.GetElement(allViewport2) is Viewport viewport2 && rX7iwcyrG57.GetElement(viewport2.ViewId) is Autodesk.Revit.DB.View { IsTemplate: false } view2)
						{
							list2.Add(view2);
						}
					}
				}
				else
				{
					list2.Add(activeView);
				}
			}
			if (list2.Count == 0)
			{
				if (!bool_1)
				{
					Autodesk.Revit.UI.TaskDialog.Show("Scan View", "Vui lòng chọn ít nhất 1 View / Sheet trong Project Browser trước khi Scan.");
				}
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Autodesk.Revit.DB.View item2 in list2)
			{
				foreach (Element item3 in new FilteredElementCollector(rX7iwcyrG57, item2.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements())
				{
					McnMongCocAnnotator.FUdiGk1aGrx(rX7iwcyrG57, item3, out var string_, out var string_2);
					if (!McnMongCocAnnotator.lTriGAyR1yp(string_, string_2) && !string.IsNullOrEmpty(string_))
					{
						hashSet.Add(string_);
					}
				}
			}
			List<string> Rb9R0FiyOAt = hashSet.OrderBy((string n) => n).ToList();
			System.Windows.Application current6 = System.Windows.Application.Current;
			if (current6 != null)
			{
				Dispatcher dispatcher = ((DispatcherObject)current6).Dispatcher;
				if (dispatcher != null)
				{
					dispatcher.Invoke((Action)(() =>
					{
						FoundationTypeNames.Clear();
						FoundationTypeNames.Add("(Tự động nhận diện)");
						foreach (string item4 in Rb9R0FiyOAt)
						{
							FoundationTypeNames.Add(item4);
						}
						if (string.IsNullOrEmpty(YpaiwTwBsla.SelectedFoundationTypeName) || !Rb9R0FiyOAt.Contains(YpaiwTwBsla.SelectedFoundationTypeName))
						{
							SelectedFoundationTypeName = "(Tự động nhận diện)";
						}
						else
						{
							SelectedFoundationTypeName = YpaiwTwBsla.SelectedFoundationTypeName;
						}
					}));
				}
			}
			if (!bool_1)
			{
				string value = string.Join(", ", list2.Select((Autodesk.Revit.DB.View v) => v.Name));
				Autodesk.Revit.UI.TaskDialog.Show("Scan View", $"Đã quét {list2.Count} view ({value})\nTìm thấy {Rb9R0FiyOAt.Count} loại móng:\n{string.Join("\n", Rb9R0FiyOAt)}");
			}
		}
		catch (Exception ex)
		{
			if (!bool_1)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private bool iEGiwCxlWDm(ElementDisplayItem<ViewFamilyType> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSectionViewFamilyTypeName;
	}

	[CompilerGenerated]
	private bool rjDiwi89tNi(ElementDisplayItem<DimensionType> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedDimTypeName;
	}

	[CompilerGenerated]
	private bool xYwiweUhPay(ElementDisplayItem<FamilySymbol> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedMainTagTypeName;
	}

	[CompilerGenerated]
	private bool iDIiwlws8gW(ElementDisplayItem<FamilySymbol> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedLeftTagTypeName;
	}

	[CompilerGenerated]
	private bool Nq6iwMgYOIp(ElementDisplayItem<FamilySymbol> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedRightTagTypeName;
	}

	[CompilerGenerated]
	private bool oHKiw9I1EnO(ElementDisplayItem<FamilySymbol> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSideTagTypeName;
	}

	[CompilerGenerated]
	private bool Cq2iwxxupZV(ElementDisplayItem<FamilySymbol> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedVerticalTagTypeName;
	}

	[CompilerGenerated]
	private bool djSiwmXAKQy(ElementDisplayItem<SpotDimensionType> elementDisplayItem_10)
	{
		return elementDisplayItem_10.DisplayName == YpaiwTwBsla.SelectedSpotElevationTypeName;
	}

	[CompilerGenerated]
	private Element uI4iwj5TBT7(ElementId elementId_0)
	{
		return rX7iwcyrG57.GetElement(elementId_0);
	}

	internal static bool qRSn7gQn4W1d8TG6Xh2Q()
	{
		return wWadGNQnEOyP0BkJku6I == null;
	}
}
