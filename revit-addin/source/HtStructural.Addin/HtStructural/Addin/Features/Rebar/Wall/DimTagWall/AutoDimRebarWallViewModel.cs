using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

public class AutoDimRebarWallViewModel : INotifyPropertyChanged
{
	private UIDocument tn6CWA584gR;

	private Document iKiCWFmxc0n;

	private AutoDimRebarWallSettings BCXCWYFhnEs = new AutoDimRebarWallSettings();

	private readonly AutoDimRebarWallHandler Xx2CWdcin7j;

	private readonly ExternalEvent ovJCWpXGWOh;

	private bool OJ5CWtEupe1;

	[CompilerGenerated]
	private Action ANECWzYPgPF;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> Fm7C8VcmHTU;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> yhpC8nHVff4;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<Element>> aDYC8sgKMxe;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> W47C8HUNnNM;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> VgmC8UDEIBr;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<TextNoteType>> NXEC8LQCQ3n;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> YcaC8CMbVV8;

	private bool GHBC8ihBI2O;

	private ElementDisplayItem<ViewFamilyType> EK8C8eM5gqt;

	private ElementDisplayItem<DimensionType> IxBC8ljWm48;

	private ElementDisplayItem<FamilySymbol> oiNC8MwG821;

	private ElementDisplayItem<FamilySymbol> dG4C89JtMkD;

	private ElementDisplayItem<FamilySymbol> UBmC8xphraY;

	private ElementDisplayItem<Element> jKTC8mDl5mf;

	private ElementDisplayItem<GraphicsStyle> hajC8j4fjiX;

	private ElementDisplayItem<DimensionType> LpuC8NBiM3I;

	private ElementDisplayItem<FamilySymbol> FtZC8clLLMU;

	private ElementDisplayItem<Element> QyjC8T1MyQB;

	private ElementDisplayItem<FamilySymbol> fhLC83BsuAA;

	private ElementDisplayItem<FamilySymbol> gnvC8ZBKZwk;

	[CompilerGenerated]
	private ObservableCollection<string> RwqC8PQAYUJ = new ObservableCollection<string>();

	private string RDbC8REWkPg;

	private string f5hC8JO92R7 = "Default";

	private string TEQC8DkTtXW;

	[CompilerGenerated]
	private ICommand Qg2C8b7lRYO;

	[CompilerGenerated]
	private ICommand G7iC8vc8Hyr;

	[CompilerGenerated]
	private ICommand CDOC8BO5l3s;

	[CompilerGenerated]
	private ICommand mcWC8GZONY8;

	[CompilerGenerated]
	private ICommand XmnC8hNaSol;

	[CompilerGenerated]
	private ICommand EFXC8wCHqbt;

	[CompilerGenerated]
	private ICommand uXaC8QoyDvf;

	[CompilerGenerated]
	private ICommand LwPC86ScpYd;

	[CompilerGenerated]
	private ICommand iRxC8rqiTnP;

	[CompilerGenerated]
	private ICommand F3RC8X6CUWN;

	[CompilerGenerated]
	private ICommand Dv7C80keAHC;

	private static object OHw4bAwFyeaXuhnO95lY;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return ANECWzYPgPF;
		}
		[CompilerGenerated]
		set
		{
			ANECWzYPgPF = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return Fm7C8VcmHTU;
		}
		[CompilerGenerated]
		set
		{
			Fm7C8VcmHTU = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return yhpC8nHVff4;
		}
		[CompilerGenerated]
		set
		{
			yhpC8nHVff4 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<Element>> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return aDYC8sgKMxe;
		}
		[CompilerGenerated]
		set
		{
			aDYC8sgKMxe = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineFamilies
	{
		[CompilerGenerated]
		get
		{
			return W47C8HUNnNM;
		}
		[CompilerGenerated]
		set
		{
			W47C8HUNnNM = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return VgmC8UDEIBr;
		}
		[CompilerGenerated]
		set
		{
			VgmC8UDEIBr = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<TextNoteType>> TextTypes
	{
		[CompilerGenerated]
		get
		{
			return NXEC8LQCQ3n;
		}
		[CompilerGenerated]
		set
		{
			NXEC8LQCQ3n = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> SectionViewTypes
	{
		[CompilerGenerated]
		get
		{
			return YcaC8CMbVV8;
		}
		[CompilerGenerated]
		set
		{
			YcaC8CMbVV8 = value;
		}
	}

	public bool IsBendingDetailSupported
	{
		get
		{
			return GHBC8ihBI2O;
		}
		set
		{
			GHBC8ihBI2O = value;
			pnVCW6LQpyE("IsBendingDetailSupported");
		}
	}

	public bool McnIsCreateMcnView
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsCreateMcnView;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsCreateMcnView = value;
			pnVCW6LQpyE("McnIsCreateMcnView");
		}
	}

	public ElementDisplayItem<ViewFamilyType> McnSelectedSectionViewType
	{
		get
		{
			return EK8C8eM5gqt;
		}
		set
		{
			EK8C8eM5gqt = value;
			pnVCW6LQpyE("McnSelectedSectionViewType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedSectionViewTypeName = value.DisplayName;
			}
		}
	}

	public string McnViewNameRule
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnViewNameRule;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnViewNameRule = value;
			pnVCW6LQpyE("McnViewNameRule");
		}
	}

	public double McnOffsetFromBeamBottom
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnOffsetFromBeamBottom;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnOffsetFromBeamBottom = value;
			pnVCW6LQpyE("McnOffsetFromBeamBottom");
		}
	}

	public double McnCropViewDepth
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnCropViewDepth;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnCropViewDepth = value;
			pnVCW6LQpyE("McnCropViewDepth");
		}
	}

	public double McnCropMarginLeftRight
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnCropMarginLeftRight;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnCropMarginLeftRight = value;
			pnVCW6LQpyE("McnCropMarginLeftRight");
		}
	}

	public double McnCropMarginTop
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnCropMarginTop;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnCropMarginTop = value;
			pnVCW6LQpyE("McnCropMarginTop");
		}
	}

	public double McnCropMarginBottom
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.McnCropMarginBottom;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.McnCropMarginBottom = value;
			pnVCW6LQpyE("McnCropMarginBottom");
		}
	}

	public ElementDisplayItem<DimensionType> McnSelectedDimensionType
	{
		get
		{
			return IxBC8ljWm48;
		}
		set
		{
			IxBC8ljWm48 = value;
			pnVCW6LQpyE("McnSelectedDimensionType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedDimensionTypeName = value.DisplayName;
			}
		}
	}

	public double McnDimOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.DimOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.DimOffsetX = value;
			pnVCW6LQpyE("McnDimOffsetX");
		}
	}

	public double McnDimOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.DimOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.DimOffsetY = value;
			pnVCW6LQpyE("McnDimOffsetY");
		}
	}

	public bool McnIsTagMainBar
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsTagMainBar;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsTagMainBar = value;
			pnVCW6LQpyE("McnIsTagMainBar");
		}
	}

	public ElementDisplayItem<FamilySymbol> McnSelectedTagType
	{
		get
		{
			return oiNC8MwG821;
		}
		set
		{
			oiNC8MwG821 = value;
			pnVCW6LQpyE("McnSelectedTagType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedTagTypeName = value.DisplayName;
			}
		}
	}

	public double McnTagLeaderLength
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.TagLeaderLength;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.TagLeaderLength = value;
			pnVCW6LQpyE("McnTagLeaderLength");
		}
	}

	public double McnTagOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.TagOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.TagOffsetX = value;
			pnVCW6LQpyE("McnTagOffsetX");
		}
	}

	public double McnTagOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.TagOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.TagOffsetY = value;
			pnVCW6LQpyE("McnTagOffsetY");
		}
	}

	public bool McnIsTagStirrup
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsTagStirrup;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsTagStirrup = value;
			pnVCW6LQpyE("McnIsTagStirrup");
		}
	}

	public ElementDisplayItem<FamilySymbol> McnSelectedStirrupTagType
	{
		get
		{
			return dG4C89JtMkD;
		}
		set
		{
			dG4C89JtMkD = value;
			pnVCW6LQpyE("McnSelectedStirrupTagType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedStirrupTagTypeName = value.DisplayName;
			}
		}
	}

	public double McnStirrupTagOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.StirrupTagOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.StirrupTagOffsetX = value;
			pnVCW6LQpyE("McnStirrupTagOffsetX");
		}
	}

	public double McnStirrupTagOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.StirrupTagOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.StirrupTagOffsetY = value;
			pnVCW6LQpyE("McnStirrupTagOffsetY");
		}
	}

	public bool McnIsTagHook
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsTagHook;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsTagHook = value;
			pnVCW6LQpyE("McnIsTagHook");
		}
	}

	public ElementDisplayItem<FamilySymbol> McnSelectedHookTagType
	{
		get
		{
			return UBmC8xphraY;
		}
		set
		{
			UBmC8xphraY = value;
			pnVCW6LQpyE("McnSelectedHookTagType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedHookTagTypeName = value.DisplayName;
			}
		}
	}

	public double McnHookTagOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.HookTagOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.HookTagOffsetX = value;
			pnVCW6LQpyE("McnHookTagOffsetX");
		}
	}

	public double McnHookTagOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.HookTagOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.HookTagOffsetY = value;
			pnVCW6LQpyE("McnHookTagOffsetY");
		}
	}

	public bool McnIsCreateBendingDetail
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsCreateBendingDetail;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsCreateBendingDetail = value;
			pnVCW6LQpyE("McnIsCreateBendingDetail");
		}
	}

	public bool McnIsBendingDetailAbove
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.IsBendingDetailAbove;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.IsBendingDetailAbove = value;
			pnVCW6LQpyE("McnIsBendingDetailAbove");
		}
	}

	public double McnBendingDetailOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.BendingDetailOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.BendingDetailOffsetX = value;
			pnVCW6LQpyE("McnBendingDetailOffsetX");
		}
	}

	public double McnBendingDetailOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.BendingDetailOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.BendingDetailOffsetY = value;
			pnVCW6LQpyE("McnBendingDetailOffsetY");
		}
	}

	public ElementDisplayItem<Element> McnSelectedBendingDetailType
	{
		get
		{
			return jKTC8mDl5mf;
		}
		set
		{
			jKTC8mDl5mf = value;
			pnVCW6LQpyE("McnSelectedBendingDetailType");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedBendingDetailTypeName = value.DisplayName;
			}
		}
	}

	public ElementDisplayItem<GraphicsStyle> McnSelectedDetailLineStyle
	{
		get
		{
			return hajC8j4fjiX;
		}
		set
		{
			hajC8j4fjiX = value;
			pnVCW6LQpyE("McnSelectedDetailLineStyle");
			if (value != null)
			{
				BCXCWYFhnEs.McnSettings.SelectedDetailLineStyleName = value.DisplayName;
			}
		}
	}

	public double McnBoxOffsetLeftRight
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.BoxOffsetLeftRight;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.BoxOffsetLeftRight = value;
			pnVCW6LQpyE("McnBoxOffsetLeftRight");
		}
	}

	public double McnBoxOffsetBottom
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.BoxOffsetBottom;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.BoxOffsetBottom = value;
			pnVCW6LQpyE("McnBoxOffsetBottom");
		}
	}

	public double McnBoxOffsetTop
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.BoxOffsetTop;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.BoxOffsetTop = value;
			pnVCW6LQpyE("McnBoxOffsetTop");
		}
	}

	public bool McnCleanupTags
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.CleanupTags;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.CleanupTags = value;
			pnVCW6LQpyE("McnCleanupTags");
		}
	}

	public bool McnCleanupDimensions
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.CleanupDimensions;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.CleanupDimensions = value;
			pnVCW6LQpyE("McnCleanupDimensions");
		}
	}

	public bool McnCleanupBendingDetails
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.CleanupBendingDetails;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.CleanupBendingDetails = value;
			pnVCW6LQpyE("McnCleanupBendingDetails");
		}
	}

	public bool McnCleanupTextNotes
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.CleanupTextNotes;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.CleanupTextNotes = value;
			pnVCW6LQpyE("McnCleanupTextNotes");
		}
	}

	public bool McnCleanupDetailLines
	{
		get
		{
			return BCXCWYFhnEs.McnSettings.CleanupDetailLines;
		}
		set
		{
			BCXCWYFhnEs.McnSettings.CleanupDetailLines = value;
			pnVCW6LQpyE("McnCleanupDetailLines");
		}
	}

	public ElementDisplayItem<DimensionType> McdSelectedDimensionType
	{
		get
		{
			return LpuC8NBiM3I;
		}
		set
		{
			LpuC8NBiM3I = value;
			pnVCW6LQpyE("McdSelectedDimensionType");
			if (value != null)
			{
				BCXCWYFhnEs.McdSettings.SelectedDimensionTypeName = value.DisplayName;
			}
		}
	}

	public bool McdIsDimStirrupZone
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsDimStirrupZone;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsDimStirrupZone = value;
			BCXCWYFhnEs.McdSettings.IsDimLevelToLevel = value;
			pnVCW6LQpyE("McdIsDimStirrupZone");
			pnVCW6LQpyE("McdIsDimLevelToLevel");
		}
	}

	public double McdDimStirrupZoneOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.DimStirrupZoneOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.DimStirrupZoneOffsetX = value;
			pnVCW6LQpyE("McdDimStirrupZoneOffsetX");
		}
	}

	public bool McdIsDimLevelToLevel
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsDimLevelToLevel;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsDimLevelToLevel = value;
			pnVCW6LQpyE("McdIsDimLevelToLevel");
		}
	}

	public double McdDimLevelOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.DimLevelOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.DimLevelOffsetX = value;
			pnVCW6LQpyE("McdDimLevelOffsetX");
		}
	}

	public bool McdIsDimContinuousHeight
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsDimContinuousHeight;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsDimContinuousHeight = value;
			pnVCW6LQpyE("McdIsDimContinuousHeight");
		}
	}

	public double McdDimContinuousOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.DimContinuousOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.DimContinuousOffsetX = value;
			pnVCW6LQpyE("McdDimContinuousOffsetX");
		}
	}

	public bool McdIsTagStirrupZone
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsTagStirrupZone;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsTagStirrupZone = value;
			pnVCW6LQpyE("McdIsTagStirrupZone");
		}
	}

	public ElementDisplayItem<FamilySymbol> McdSelectedStirrupTagType
	{
		get
		{
			return FtZC8clLLMU;
		}
		set
		{
			FtZC8clLLMU = value;
			pnVCW6LQpyE("McdSelectedStirrupTagType");
			if (value != null)
			{
				BCXCWYFhnEs.McdSettings.SelectedStirrupTagTypeName = value.DisplayName;
			}
		}
	}

	public double McdStirrupTagOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.StirrupTagOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.StirrupTagOffsetX = value;
			pnVCW6LQpyE("McdStirrupTagOffsetX");
		}
	}

	public double McdStirrupTagOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.StirrupTagOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.StirrupTagOffsetY = value;
			pnVCW6LQpyE("McdStirrupTagOffsetY");
		}
	}

	public bool McdIsCreateBendingDetail
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsCreateBendingDetail;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsCreateBendingDetail = value;
			pnVCW6LQpyE("McdIsCreateBendingDetail");
		}
	}

	public ElementDisplayItem<Element> McdSelectedBendingDetailType
	{
		get
		{
			return QyjC8T1MyQB;
		}
		set
		{
			QyjC8T1MyQB = value;
			pnVCW6LQpyE("McdSelectedBendingDetailType");
			if (value != null)
			{
				BCXCWYFhnEs.McdSettings.SelectedBendingDetailTypeName = value.DisplayName;
			}
		}
	}

	public double McdBendingDetailOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.BendingDetailOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.BendingDetailOffsetX = value;
			pnVCW6LQpyE("McdBendingDetailOffsetX");
		}
	}

	public double McdBendingDetailSpacingX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.BendingDetailSpacingX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.BendingDetailSpacingX = value;
			pnVCW6LQpyE("McdBendingDetailSpacingX");
		}
	}

	public double McdBendingDetailSpacingY
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.BendingDetailSpacingY;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.BendingDetailSpacingY = value;
			pnVCW6LQpyE("McdBendingDetailSpacingY");
		}
	}

	public ElementDisplayItem<FamilySymbol> McdSelectedMainBarTagType
	{
		get
		{
			return fhLC83BsuAA;
		}
		set
		{
			fhLC83BsuAA = value;
			pnVCW6LQpyE("McdSelectedMainBarTagType");
			if (value != null)
			{
				BCXCWYFhnEs.McdSettings.SelectedMainBarTagTypeName = value.DisplayName;
			}
		}
	}

	public double McdMainBarTagOffsetX
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.MainBarTagOffsetX;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.MainBarTagOffsetX = value;
			pnVCW6LQpyE("McdMainBarTagOffsetX");
		}
	}

	public double McdMainBarTagOffsetY
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.MainBarTagOffsetY;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.MainBarTagOffsetY = value;
			pnVCW6LQpyE("McdMainBarTagOffsetY");
		}
	}

	public bool McdIsDrawBeamSlabLines
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsDrawBeamSlabLines;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsDrawBeamSlabLines = value;
			pnVCW6LQpyE("McdIsDrawBeamSlabLines");
		}
	}

	public ElementDisplayItem<FamilySymbol> McdSelectedBreakLineFamily
	{
		get
		{
			return gnvC8ZBKZwk;
		}
		set
		{
			gnvC8ZBKZwk = value;
			pnVCW6LQpyE("McdSelectedBreakLineFamily");
			if (value != null)
			{
				BCXCWYFhnEs.McdSettings.SelectedBreakLineFamilyName = value.DisplayName;
			}
		}
	}

	public double McdBreakLineOffset
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.BreakLineOffset;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.BreakLineOffset = value;
			pnVCW6LQpyE("McdBreakLineOffset");
		}
	}

	public bool McdIsDrawRebarEndSymbol
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.IsDrawRebarEndSymbol;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.IsDrawRebarEndSymbol = value;
			pnVCW6LQpyE("McdIsDrawRebarEndSymbol");
		}
	}

	public double McdRebarEndSymbolSize
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.RebarEndSymbolSize;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.RebarEndSymbolSize = value;
			pnVCW6LQpyE("McdRebarEndSymbolSize");
		}
	}

	public bool McdCleanupTags
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.CleanupTags;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.CleanupTags = value;
			pnVCW6LQpyE("McdCleanupTags");
		}
	}

	public bool McdCleanupDimensions
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.CleanupDimensions;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.CleanupDimensions = value;
			pnVCW6LQpyE("McdCleanupDimensions");
		}
	}

	public bool McdCleanupBendingDetails
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.CleanupBendingDetails;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.CleanupBendingDetails = value;
			pnVCW6LQpyE("McdCleanupBendingDetails");
		}
	}

	public bool McdCleanupTextNotes
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.CleanupTextNotes;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.CleanupTextNotes = value;
			pnVCW6LQpyE("McdCleanupTextNotes");
		}
	}

	public bool McdCleanupBreakLines
	{
		get
		{
			return BCXCWYFhnEs.McdSettings.CleanupBreakLines;
		}
		set
		{
			BCXCWYFhnEs.McdSettings.CleanupBreakLines = value;
			pnVCW6LQpyE("McdCleanupBreakLines");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return RwqC8PQAYUJ;
		}
		[CompilerGenerated]
		set
		{
			RwqC8PQAYUJ = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return RDbC8REWkPg;
		}
		set
		{
			if (!(RDbC8REWkPg != value))
			{
				return;
			}
			RDbC8REWkPg = value;
			pnVCW6LQpyE("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!OJ5CWtEupe1 && File.Exists(zVXCWxuZP4N(value)))
				{
					kyOCWb3hpC3();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return f5hC8JO92R7;
		}
		set
		{
			if (f5hC8JO92R7 != value)
			{
				f5hC8JO92R7 = value;
				pnVCW6LQpyE("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (RDbC8REWkPg != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (RDbC8REWkPg != value)
			{
				SelectedConfigItem = value;
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return TEQC8DkTtXW;
		}
		set
		{
			TEQC8DkTtXW = value;
			pnVCW6LQpyE("ConfigFolderPath");
		}
	}

	public ICommand ExecuteAllCommand
	{
		[CompilerGenerated]
		get
		{
			return Qg2C8b7lRYO;
		}
		[CompilerGenerated]
		private set
		{
			Qg2C8b7lRYO = value;
		}
	}

	public ICommand ExecuteMcnCommand
	{
		[CompilerGenerated]
		get
		{
			return G7iC8vc8Hyr;
		}
		[CompilerGenerated]
		private set
		{
			G7iC8vc8Hyr = value;
		}
	}

	public ICommand ExecuteMcdCommand
	{
		[CompilerGenerated]
		get
		{
			return CDOC8BO5l3s;
		}
		[CompilerGenerated]
		private set
		{
			CDOC8BO5l3s = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return mcWC8GZONY8;
		}
		[CompilerGenerated]
		private set
		{
			mcWC8GZONY8 = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return XmnC8hNaSol;
		}
		[CompilerGenerated]
		private set
		{
			XmnC8hNaSol = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return EFXC8wCHqbt;
		}
		[CompilerGenerated]
		private set
		{
			EFXC8wCHqbt = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return uXaC8QoyDvf;
		}
		[CompilerGenerated]
		private set
		{
			uXaC8QoyDvf = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return LwPC86ScpYd;
		}
		[CompilerGenerated]
		private set
		{
			LwPC86ScpYd = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return iRxC8rqiTnP;
		}
		[CompilerGenerated]
		private set
		{
			iRxC8rqiTnP = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return F3RC8X6CUWN;
		}
		[CompilerGenerated]
		private set
		{
			F3RC8X6CUWN = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return Dv7C80keAHC;
		}
		[CompilerGenerated]
		private set
		{
			Dv7C80keAHC = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public AutoDimRebarWallViewModel(UIDocument uidocument_1)
	{
		tn6CWA584gR = uidocument_1;
		iKiCWFmxc0n = uidocument_1.Document;
		vbqCWmXfwqr();
		wKjCWJS1cUA();
		lh9CWjEw22h();
		kyOCWb3hpC3();
		Xx2CWdcin7j = new AutoDimRebarWallHandler(this);
		ovJCWpXGWOh = ExternalEvent.Create(Xx2CWdcin7j);
		jm2CWMrtP3y();
	}

	private void jm2CWMrtP3y()
	{
		ExecuteAllCommand = new RelayCommand((object object_1) =>
		{
			h1dCWGbDQre(WallRequestId.ExecuteAll);
		});
		ExecuteMcnCommand = new RelayCommand((object object_1) =>
		{
			h1dCWGbDQre(WallRequestId.ExecuteMcn);
		});
		ExecuteMcdCommand = new RelayCommand((object object_1) =>
		{
			h1dCWGbDQre(WallRequestId.ExecuteMcd);
		});
		CloseCommand = new RelayCommand((object object_1) =>
		{
			CloseAction?.Invoke();
		});
		SaveSettingsCommand = new RelayCommand((object object_1) =>
		{
			P3GCWTqI9xj(null);
		});
		AddConfigCommand = new RelayCommand((object object_1) =>
		{
			aIBCWcerDvG(null);
		});
		DeleteConfigCommand = new RelayCommand((object object_1) =>
		{
			jNVCW3sbkws(null);
		});
		ImportConfigCommand = new RelayCommand((object object_1) =>
		{
			fsiCWZnKS6u(null);
		});
		ExportConfigCommand = new RelayCommand((object object_1) =>
		{
			zKDCWPHE6QT(null);
		});
		MoveUpCommand = new RelayCommand((object object_1) =>
		{
			jv5CWRrKSQn(-1);
		});
		MoveDownCommand = new RelayCommand((object object_1) =>
		{
			jv5CWRrKSQn(1);
		});
	}

	private string jZaCW9Nt4oI()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "AutoDimWall");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private string zVXCWxuZP4N(string string_3)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			string_3 = "Default";
		}
		return Path.Combine(jZaCW9Nt4oI(), string_3 + ".json");
	}

	private void vbqCWmXfwqr()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		ConfigFolderPath = Path.Combine(folderPath, "HtStructural", "AutoDimWall");
		string path = Path.Combine(ConfigFolderPath, "machine.json");
		try
		{
			if (File.Exists(path))
			{
				var anon = JsonConvert.DeserializeAnonymousType(File.ReadAllText(path), new
				{
					ConfigFolderPath = ""
				});
				if (!string.IsNullOrEmpty(anon?.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
		if (!Directory.Exists(ConfigFolderPath))
		{
			Directory.CreateDirectory(ConfigFolderPath);
		}
	}

	private void lh9CWjEw22h()
	{
		OJ5CWtEupe1 = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = jZaCW9Nt4oI();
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
				SelectedConfigName = "Default";
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
		}
		finally
		{
			OJ5CWtEupe1 = false;
		}
	}

	private bool dlCCWNFOa8w(string string_3)
	{
		try
		{
			string path = zVXCWxuZP4N(string_3);
			B4FCWBd80a2();
			string contents = JsonConvert.SerializeObject(BCXCWYFhnEs, Formatting.Indented);
			File.WriteAllText(path, contents);
			return true;
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Khong the luu template: " + ex.Message);
			return false;
		}
	}

	private void aIBCWcerDvG(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			TaskDialog.Show("Thong bao", "Vui long nhap ten template truoc khi them.");
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			TaskDialog.Show("Thong bao", "Template '" + SelectedConfigName + "' da ton tai. Bam 'Cap nhat' de luu.");
			return;
		}
		string selectedConfigName = SelectedConfigName;
		if (dlCCWNFOa8w(selectedConfigName))
		{
			if (!SavedConfigs.Contains(selectedConfigName))
			{
				SavedConfigs.Add(selectedConfigName);
			}
			OJ5CWtEupe1 = true;
			SelectedConfigItem = selectedConfigName;
			OJ5CWtEupe1 = false;
			TaskDialog.Show("Thong bao", "Da tao template '" + selectedConfigName + "' thanh cong.");
		}
	}

	private void P3GCWTqI9xj(object object_1)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && dlCCWNFOa8w(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			TaskDialog.Show("Thong bao", "Da cap nhat template: '" + SelectedConfigName + "'");
		}
	}

	private void jNVCW3sbkws(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedConfigItem) || SelectedConfigItem == "Default")
		{
			TaskDialog.Show("Canh bao", "Khong the xoa template Default.");
			return;
		}
		string selectedConfigItem = SelectedConfigItem;
		string path = zVXCWxuZP4N(selectedConfigItem);
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
		SavedConfigs.Remove(selectedConfigItem);
		SelectedConfigName = "Default";
		kyOCWb3hpC3();
	}

	private void fsiCWZnKS6u(object object_1)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "JSON|*.json",
			Title = "Import Config"
		};
		if (openFileDialog.ShowDialog() == true)
		{
			try
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
				string destFileName = zVXCWxuZP4N(fileNameWithoutExtension);
				File.Copy(openFileDialog.FileName, destFileName, overwrite: true);
				lh9CWjEw22h();
				SelectedConfigName = fileNameWithoutExtension;
				kyOCWb3hpC3();
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi", ex.Message);
			}
		}
	}

	private void zKDCWPHE6QT(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedConfigItem))
		{
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "JSON|*.json",
			FileName = SelectedConfigItem + ".json",
			Title = "Export Config"
		};
		if (saveFileDialog.ShowDialog() != true)
		{
			return;
		}
		try
		{
			string text = zVXCWxuZP4N(SelectedConfigItem);
			if (File.Exists(text))
			{
				File.Copy(text, saveFileDialog.FileName, overwrite: true);
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", ex.Message);
		}
	}

	private void jv5CWRrKSQn(int int_0)
	{
		if (!string.IsNullOrEmpty(SelectedConfigItem))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigItem);
			int num2 = num + int_0;
			if (num2 >= 0 && num2 < SavedConfigs.Count)
			{
				SavedConfigs.Move(num, num2);
			}
		}
	}

	private void wKjCWJS1cUA()
	{
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(from DimensionType d in new FilteredElementCollector(iKiCWFmxc0n).OfClass(typeof(DimensionType))
			where d.StyleType == DimensionStyleType.Linear
			orderby d.Name
			select new ElementDisplayItem<DimensionType>(d.Name, d));
		Category ufeR9h2o07a = iKiCWFmxc0n.Settings.Categories.get_Item(BuiltInCategory.OST_RebarTags);
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(from FamilySymbol fs in new FilteredElementCollector(iKiCWFmxc0n).OfClass(typeof(FamilySymbol))
			where fs.Category != null && fs.Category.Id == ufeR9h2o07a.Id
			orderby fs.Name
			select new ElementDisplayItem<FamilySymbol>(fs.Name, fs));
		TextTypes = new ObservableCollection<ElementDisplayItem<TextNoteType>>(from TextNoteType x in new FilteredElementCollector(iKiCWFmxc0n).OfClass(typeof(TextNoteType))
			orderby x.Name
			select new ElementDisplayItem<TextNoteType>(x.Name, x));
		Category category = iKiCWFmxc0n.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			IOrderedEnumerable<GraphicsStyle> source = from Category c in category.SubCategories
				select c.GetGraphicsStyle(GraphicsStyleType.Projection) into gs
				where gs != null
				orderby gs.Name
				select gs;
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		}
		else
		{
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>();
		}
		BreakLineFamilies = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(from FamilySymbol fs in new FilteredElementCollector(iKiCWFmxc0n).OfClass(typeof(FamilySymbol))
			where fs.Category != null && fs.Category.BuiltInCategory == BuiltInCategory.OST_DetailComponents && fs.Family.FamilyPlacementType == FamilyPlacementType.CurveBasedDetail
			select new ElementDisplayItem<FamilySymbol>(fs.FamilyName + ": " + fs.Name, fs));
		IOrderedEnumerable<ViewFamilyType> source2 = from ViewFamilyType x in new FilteredElementCollector(iKiCWFmxc0n).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail
			orderby x.Name
			select x;
		SectionViewTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source2.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		QU3CWDaqThX();
	}

	private void QU3CWDaqThX()
	{
		try
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					string name = assembly.GetName().Name;
					if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string location = assembly.Location;
					if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
					{
						Type type2 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
						if (type2 != null && type2.FullName == "Autodesk.Revit.DB.Structure.RebarBendingDetailType")
						{
							type = type2;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (type == null)
			{
				assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly2 in assemblies)
				{
					try
					{
						string name2 = assembly2.GetName().Name;
						if (string.IsNullOrEmpty(name2) || name2.Contains("Proxy") || name2.Contains("TestRunner"))
						{
							continue;
						}
						string location2 = assembly2.Location;
						if (string.IsNullOrEmpty(location2) || (location2.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location2.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0))
						{
							Type type3 = assembly2.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
							if (type3 != null && type3.FullName == "Autodesk.Revit.DB.Structure.RebarBendingDetailType")
							{
								type = type3;
								break;
							}
						}
					}
					catch
					{
					}
				}
			}
			if (type != null)
			{
				IsBendingDetailSupported = true;
				IList<Element> source = new FilteredElementCollector(iKiCWFmxc0n).OfClass(type).ToElements();
				BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>(source.Select((Element x) => new ElementDisplayItem<Element>(x.Name, x)));
			}
			else
			{
				IsBendingDetailSupported = false;
				BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error loading Bending Detail types", ex);
			IsBendingDetailSupported = false;
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
		}
	}

	private void kyOCWb3hpC3()
	{
		BCXCWYFhnEs = AutoDimRebarWallSettings.Load(zVXCWxuZP4N(SelectedConfigName));
		JomCWvj1GiN();
	}

	private void JomCWvj1GiN()
	{
		pnVCW6LQpyE("McnIsCreateMcnView");
		pnVCW6LQpyE("McnViewNameRule");
		pnVCW6LQpyE("McnOffsetFromBeamBottom");
		pnVCW6LQpyE("McnCropViewDepth");
		pnVCW6LQpyE("McnCropMarginLeftRight");
		pnVCW6LQpyE("McnCropMarginTop");
		pnVCW6LQpyE("McnCropMarginBottom");
		pnVCW6LQpyE("McnDimOffsetX");
		pnVCW6LQpyE("McnDimOffsetY");
		pnVCW6LQpyE("McnIsTagMainBar");
		pnVCW6LQpyE("McnTagLeaderLength");
		pnVCW6LQpyE("McnTagOffsetX");
		pnVCW6LQpyE("McnTagOffsetY");
		pnVCW6LQpyE("McnIsTagStirrup");
		pnVCW6LQpyE("McnStirrupTagOffsetX");
		pnVCW6LQpyE("McnStirrupTagOffsetY");
		pnVCW6LQpyE("McnIsTagHook");
		pnVCW6LQpyE("McnHookTagOffsetX");
		pnVCW6LQpyE("McnHookTagOffsetY");
		pnVCW6LQpyE("McnIsCreateBendingDetail");
		pnVCW6LQpyE("McnIsBendingDetailAbove");
		pnVCW6LQpyE("McnBendingDetailOffsetX");
		pnVCW6LQpyE("McnBendingDetailOffsetY");
		pnVCW6LQpyE("McnBoxOffsetLeftRight");
		pnVCW6LQpyE("McnBoxOffsetTop");
		pnVCW6LQpyE("McnBoxOffsetBottom");
		pnVCW6LQpyE("McnCleanupTags");
		pnVCW6LQpyE("McnCleanupDimensions");
		pnVCW6LQpyE("McnCleanupBendingDetails");
		pnVCW6LQpyE("McnCleanupTextNotes");
		pnVCW6LQpyE("McnCleanupDetailLines");
		if (SectionViewTypes != null && SectionViewTypes.Any())
		{
			McnSelectedSectionViewType = SectionViewTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedSectionViewTypeName) ?? SectionViewTypes.FirstOrDefault();
		}
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			McnSelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedDimensionTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			McnSelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedTagTypeName) ?? TagTypes.First();
			McnSelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedStirrupTagTypeName) ?? TagTypes.First();
			McnSelectedHookTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedHookTagTypeName) ?? TagTypes.First();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			McnSelectedBendingDetailType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedBendingDetailTypeName) ?? BendingDetailTypes.FirstOrDefault();
		}
		if (LineStyles != null && LineStyles.Any())
		{
			McnSelectedDetailLineStyle = LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedDetailLineStyleName) ?? LineStyles.FirstOrDefault();
		}
		pnVCW6LQpyE("McdIsDimStirrupZone");
		pnVCW6LQpyE("McdDimStirrupZoneOffsetX");
		pnVCW6LQpyE("McdIsDimLevelToLevel");
		pnVCW6LQpyE("McdDimLevelOffsetX");
		pnVCW6LQpyE("McdIsDimContinuousHeight");
		pnVCW6LQpyE("McdDimContinuousOffsetX");
		pnVCW6LQpyE("McdIsTagStirrupZone");
		pnVCW6LQpyE("McdStirrupTagOffsetX");
		pnVCW6LQpyE("McdStirrupTagOffsetY");
		pnVCW6LQpyE("McdIsCreateBendingDetail");
		pnVCW6LQpyE("McdBendingDetailOffsetX");
		pnVCW6LQpyE("McdBendingDetailSpacingX");
		pnVCW6LQpyE("McdBendingDetailSpacingY");
		pnVCW6LQpyE("McdMainBarTagOffsetX");
		pnVCW6LQpyE("McdMainBarTagOffsetY");
		pnVCW6LQpyE("McdIsDrawBeamSlabLines");
		pnVCW6LQpyE("McdBreakLineOffset");
		pnVCW6LQpyE("McdIsDrawRebarEndSymbol");
		pnVCW6LQpyE("McdRebarEndSymbolSize");
		pnVCW6LQpyE("McdCleanupTags");
		pnVCW6LQpyE("McdCleanupDimensions");
		pnVCW6LQpyE("McdCleanupBendingDetails");
		pnVCW6LQpyE("McdCleanupTextNotes");
		pnVCW6LQpyE("McdCleanupBreakLines");
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			McdSelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedDimensionTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			McdSelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedStirrupTagTypeName) ?? TagTypes.First();
			McdSelectedMainBarTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedMainBarTagTypeName) ?? TagTypes.First();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			McdSelectedBendingDetailType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedBendingDetailTypeName) ?? BendingDetailTypes.FirstOrDefault();
		}
		if (BreakLineFamilies != null && BreakLineFamilies.Any())
		{
			McdSelectedBreakLineFamily = BreakLineFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_12) => elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedBreakLineFamilyName) ?? BreakLineFamilies.FirstOrDefault();
		}
	}

	private void B4FCWBd80a2()
	{
		if (McnSelectedSectionViewType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedSectionViewTypeName = McnSelectedSectionViewType.DisplayName;
		}
		if (McnSelectedDimensionType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedDimensionTypeName = McnSelectedDimensionType.DisplayName;
		}
		if (McnSelectedTagType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedTagTypeName = McnSelectedTagType.DisplayName;
		}
		if (McnSelectedStirrupTagType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedStirrupTagTypeName = McnSelectedStirrupTagType.DisplayName;
		}
		if (McnSelectedHookTagType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedHookTagTypeName = McnSelectedHookTagType.DisplayName;
		}
		if (McnSelectedBendingDetailType != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedBendingDetailTypeName = McnSelectedBendingDetailType.DisplayName;
		}
		if (McnSelectedDetailLineStyle != null)
		{
			BCXCWYFhnEs.McnSettings.SelectedDetailLineStyleName = McnSelectedDetailLineStyle.DisplayName;
		}
		if (McdSelectedDimensionType != null)
		{
			BCXCWYFhnEs.McdSettings.SelectedDimensionTypeName = McdSelectedDimensionType.DisplayName;
		}
		if (McdSelectedStirrupTagType != null)
		{
			BCXCWYFhnEs.McdSettings.SelectedStirrupTagTypeName = McdSelectedStirrupTagType.DisplayName;
		}
		if (McdSelectedMainBarTagType != null)
		{
			BCXCWYFhnEs.McdSettings.SelectedMainBarTagTypeName = McdSelectedMainBarTagType.DisplayName;
		}
		if (McdSelectedBendingDetailType != null)
		{
			BCXCWYFhnEs.McdSettings.SelectedBendingDetailTypeName = McdSelectedBendingDetailType.DisplayName;
		}
		if (McdSelectedBreakLineFamily != null)
		{
			BCXCWYFhnEs.McdSettings.SelectedBreakLineFamilyName = McdSelectedBreakLineFamily.DisplayName;
		}
	}

	private void h1dCWGbDQre(WallRequestId wallRequestId_0)
	{
		B4FCWBd80a2();
		Xx2CWdcin7j.Request = wallRequestId_0;
		ovJCWpXGWOh.Raise();
	}

	public void B68CWhG1fAu(UIDocument uidocument_1)
	{
		tn6CWA584gR = uidocument_1;
		iKiCWFmxc0n = uidocument_1.Document;
		try
		{
			LogHelper.Initialize(null, $"AutoDimWallMcd_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			new AutoDimRebarMcdWallService(tn6CWA584gR, BCXCWYFhnEs.McdSettings).DmRC5QW9MFP();
			if (BCXCWYFhnEs.McnSettings.IsCreateMcnView)
			{
				LogHelper.Initialize(null, $"AutoDimWallMcn_{DateTime.Now:yyyyMMdd_HHmmss}.log");
				new AutoDimRebarMcnWallService(tn6CWA584gR, BCXCWYFhnEs.McnSettings).HN6C8OiUemn();
			}
		}
		catch (Exception ex)
		{
			string text = ex.ToString();
			LogHelper.dJPnYzDI6v1("Loi khi chay Ghi Chu Vach", ex);
			TaskDialog.Show("Loi", "Loi khi chay Ghi Chu Vach:\n" + ex.Message + "\n\nChi tiet:\n" + ((text.Length > 800) ? (text.Substring(0, 800) + "...") : text));
		}
	}

	public void vXJCWwKWV4X(UIDocument uidocument_1)
	{
		tn6CWA584gR = uidocument_1;
		iKiCWFmxc0n = uidocument_1.Document;
		try
		{
			LogHelper.Initialize(null, $"AutoDimWallMcn_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			new AutoDimRebarMcnWallService(tn6CWA584gR, BCXCWYFhnEs.McnSettings).HN6C8OiUemn();
		}
		catch (Exception ex)
		{
			string text = ex.ToString();
			LogHelper.dJPnYzDI6v1("Loi khi chay MCN Vach", ex);
			TaskDialog.Show("Loi", "Loi khi chay MCN Vach:\n" + ex.Message + "\n\nChi tiet:\n" + ((text.Length <= 800) ? text : (text.Substring(0, 800) + "...")));
		}
	}

	public void dM5CWQm0f97(UIDocument uidocument_1)
	{
		tn6CWA584gR = uidocument_1;
		iKiCWFmxc0n = uidocument_1.Document;
		try
		{
			LogHelper.Initialize(null, $"AutoDimWallMcd_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			new AutoDimRebarMcdWallService(tn6CWA584gR, BCXCWYFhnEs.McdSettings).DmRC5QW9MFP();
		}
		catch (Exception ex)
		{
			string text = ex.ToString();
			LogHelper.dJPnYzDI6v1("Loi khi chay MCD Vach", ex);
			TaskDialog.Show("Loi", "Loi khi chay MCD Vach:\n" + ex.Message + "\n\nChi tiet:\n" + ((text.Length <= 800) ? text : (text.Substring(0, 800) + "...")));
		}
	}

	protected void pnVCW6LQpyE([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	[CompilerGenerated]
	private void RUkCWrgUSh5(object object_1)
	{
		h1dCWGbDQre(WallRequestId.ExecuteAll);
	}

	[CompilerGenerated]
	private void vW6CWXydlcV(object object_1)
	{
		h1dCWGbDQre(WallRequestId.ExecuteMcn);
	}

	[CompilerGenerated]
	private void y7iCW0c6T58(object object_1)
	{
		h1dCWGbDQre(WallRequestId.ExecuteMcd);
	}

	[CompilerGenerated]
	private void UiLCW2Yof41(object object_1)
	{
		CloseAction?.Invoke();
	}

	[CompilerGenerated]
	private void pr3CWfsojED(object object_1)
	{
		P3GCWTqI9xj(null);
	}

	[CompilerGenerated]
	private void OCrCWIvF8VF(object object_1)
	{
		aIBCWcerDvG(null);
	}

	[CompilerGenerated]
	private void lVbCWyKpWA2(object object_1)
	{
		jNVCW3sbkws(null);
	}

	[CompilerGenerated]
	private void TonCWS6e6ib(object object_1)
	{
		fsiCWZnKS6u(null);
	}

	[CompilerGenerated]
	private void kHxCWWj8qFT(object object_1)
	{
		zKDCWPHE6QT(null);
	}

	[CompilerGenerated]
	private void kMFCW8aFE0N(object object_1)
	{
		jv5CWRrKSQn(-1);
	}

	[CompilerGenerated]
	private void AcbCW5FVkgu(object object_1)
	{
		jv5CWRrKSQn(1);
	}

	[CompilerGenerated]
	private bool ULGCWuRkVv1(ElementDisplayItem<ViewFamilyType> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedSectionViewTypeName;
	}

	[CompilerGenerated]
	private bool FU1CW11hZBX(ElementDisplayItem<DimensionType> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedDimensionTypeName;
	}

	[CompilerGenerated]
	private bool Q8lCW7y28I2(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedTagTypeName;
	}

	[CompilerGenerated]
	private bool BYgCWOS7d9C(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedStirrupTagTypeName;
	}

	[CompilerGenerated]
	private bool s79CWqXxGY3(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedHookTagTypeName;
	}

	[CompilerGenerated]
	private bool AqhCWgJ2ra7(ElementDisplayItem<Element> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool uLmCWaQqh8G(ElementDisplayItem<GraphicsStyle> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McnSettings.SelectedDetailLineStyleName;
	}

	[CompilerGenerated]
	private bool dsOCWKq80Iw(ElementDisplayItem<DimensionType> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedDimensionTypeName;
	}

	[CompilerGenerated]
	private bool K6dCWEd8wgu(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedStirrupTagTypeName;
	}

	[CompilerGenerated]
	private bool iPxCW4MAKjr(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedMainBarTagTypeName;
	}

	[CompilerGenerated]
	private bool UNTCWoua5aw(ElementDisplayItem<Element> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool AwFCWkjnFm3(ElementDisplayItem<FamilySymbol> elementDisplayItem_12)
	{
		return elementDisplayItem_12.DisplayName == BCXCWYFhnEs.McdSettings.SelectedBreakLineFamilyName;
	}

	internal static bool UOyV0fwFSfIIr3ojnNeR()
	{
		return OHw4bAwFyeaXuhnO95lY == null;
	}
}
