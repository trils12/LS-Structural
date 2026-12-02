using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility.TagMultiRebar;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class TagMultiRebarViewModel : ObservableObject
{
	private class gVEK9mZIa5Ad5Fc2fAVr : IFamilyLoadOptions
	{
		private static object kaWUSJXSq29jdA9IZEvX;

		public bool OnFamilyFound(bool bool_0, out bool bool_1)
		{
			bool_1 = true;
			return true;
		}

		public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
		{
			familySource_0 = FamilySource.Family;
			bool_1 = true;
			return true;
		}

		internal static bool QpROsvXSgx5YMlExn5kb()
		{
			return kaWUSJXSq29jdA9IZEvX == null;
		}
	}

	private class QohsGHZIKnTcMJqpBEhO : ISelectionFilter
	{
		private static object W8LNpnXSK6xYvOeagEQ7;

		public bool AllowElement(Element element_0)
		{
			if (element_0 is Rebar)
			{
				return true;
			}
			if (!(element_0 is Wall))
			{
				if (element_0.Category != null && element_0.Category.Id == new ElementId(BuiltInCategory.OST_StructuralFraming))
				{
					return true;
				}
				return false;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool f49GNiXSEu4lhMVu3cO3()
		{
			return W8LNpnXSK6xYvOeagEQ7 == null;
		}
	}

	private readonly UIDocument MejUVLMX0Go;

	private readonly Document zxeUVC1f9IO;

	private readonly object spsUViLhGwh;

	private readonly object Rj5UVee3uhu;

	private MultiReferenceAnnotationType pIUUVlJ97lk;

	private Element qTKUVMIDxs2;

	private bool NX7UV9HH7yn = true;

	private bool J5KUVx62rSs;

	private Type iF8UVmZ3yyC;

	private Type kpRUVjbddK8;

	private object OHxUVNNKuBW;

	private double tcTUVc4Se8m = 200.0;

	private double AXfUVTSevKL = 50.0;

	private double y6oUV3olbV4;

	[CompilerGenerated]
	private ObservableCollection<MultiReferenceAnnotationType> R5dUVZKnhrr;

	[CompilerGenerated]
	private ObservableCollection<Element> rK7UVPOhSHn;

	private DimensionType hYtUVRl7VJM;

	private bool FXxUVJoVhPG = true;

	private bool OHXUVDp9ajF = true;

	private bool YpQUVbHYaK7 = true;

	private bool oglUVvgTIs1 = true;

	private bool OaeUVBIjGHE = true;

	private double aGDUVGR27GI = 350.0;

	[CompilerGenerated]
	private ObservableCollection<DimensionType> lQiUVh0KU93;

	[CompilerGenerated]
	private readonly ICommand QSDUVwD6O7m;

	[CompilerGenerated]
	private readonly ICommand v6AUVQaHisj;

	[CompilerGenerated]
	private readonly ICommand GTlUV6blvVd;

	[CompilerGenerated]
	private readonly ICommand nP1UVrhdUuH;

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> L2qUVXAca1a;

	private FamilySymbol jZjUV0XDQBL;

	private FamilySymbol OZYUV29AU6C;

	private FamilySymbol IRGUVfcihaq;

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> bXZUVIJhPYl;

	private FamilySymbol HlNUVyiCIOO;

	private bool LZOUVS2oQrQ;

	private FamilySymbol CkYUVW5sWQW;

	private double muSUV8KKqom = 100.0;

	private double N8RUV5GS780 = 100.0;

	private double xPOUVurWKkD;

	private double YYHUV101E2N;

	private double EvWUV7m5uuH;

	private double yMyUVOh0UIS;

	private double LHoUVqL4vQP;

	private double PfZUVgaZwaY = 100.0;

	private bool r05UVafa1uO;

	[CompilerGenerated]
	private ObservableCollection<string> kNQUVK2NgaK = new ObservableCollection<string>();

	private string cDVUVEfMRmP = "Default";

	private bool emJUV4RpWwx;

	[CompilerGenerated]
	private ICommand hMuUVoXtgH0;

	[CompilerGenerated]
	private ICommand zvhUVkgHFsx;

	private static object mLAJrswcIbIrCQce8XYY;

	public bool IsAutoTag
	{
		get
		{
			return NX7UV9HH7yn;
		}
		set
		{
			NX7UV9HH7yn = value;
			OnPropertyChanged("IsAutoTag");
		}
	}

	public ObservableCollection<MultiReferenceAnnotationType> AnnotationTypes
	{
		[CompilerGenerated]
		get
		{
			return R5dUVZKnhrr;
		}
		[CompilerGenerated]
		set
		{
			R5dUVZKnhrr = value;
		}
	}

	public ObservableCollection<Element> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return rK7UVPOhSHn;
		}
		[CompilerGenerated]
		set
		{
			rK7UVPOhSHn = value;
		}
	}

	public MultiReferenceAnnotationType SelectedAnnotationType
	{
		get
		{
			return pIUUVlJ97lk;
		}
		set
		{
			pIUUVlJ97lk = value;
			OnPropertyChanged("SelectedAnnotationType");
		}
	}

	public Element SelectedBendingDetailType
	{
		get
		{
			return qTKUVMIDxs2;
		}
		set
		{
			qTKUVMIDxs2 = value;
			OnPropertyChanged("SelectedBendingDetailType");
		}
	}

	public bool IsBendingDetailSupported
	{
		get
		{
			return J5KUVx62rSs;
		}
		set
		{
			J5KUVx62rSs = value;
			OnPropertyChanged("IsBendingDetailSupported");
		}
	}

	public double OffsetFromBar
	{
		get
		{
			return tcTUVc4Se8m;
		}
		set
		{
			tcTUVc4Se8m = value;
			OnPropertyChanged("OffsetFromBar");
		}
	}

	public double PositionAlongBar
	{
		get
		{
			return AXfUVTSevKL;
		}
		set
		{
			AXfUVTSevKL = value;
			OnPropertyChanged("PositionAlongBar");
		}
	}

	public double TagShiftFromDim
	{
		get
		{
			return y6oUV3olbV4;
		}
		set
		{
			y6oUV3olbV4 = value;
			OnPropertyChanged("TagShiftFromDim");
		}
	}

	public ObservableCollection<DimensionType> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return lQiUVh0KU93;
		}
		[CompilerGenerated]
		set
		{
			lQiUVh0KU93 = value;
		}
	}

	public DimensionType SelectedDimensionType
	{
		get
		{
			return hYtUVRl7VJM;
		}
		set
		{
			hYtUVRl7VJM = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public bool PlaceBDSide1
	{
		get
		{
			return FXxUVJoVhPG;
		}
		set
		{
			FXxUVJoVhPG = value;
			OnPropertyChanged("PlaceBDSide1");
		}
	}

	public bool PlaceBDMiddle
	{
		get
		{
			return OHXUVDp9ajF;
		}
		set
		{
			OHXUVDp9ajF = value;
			OnPropertyChanged("PlaceBDMiddle");
		}
	}

	public bool PlaceBDSide2
	{
		get
		{
			return YpQUVbHYaK7;
		}
		set
		{
			YpQUVbHYaK7 = value;
			OnPropertyChanged("PlaceBDSide2");
		}
	}

	public bool PlaceDimSide1
	{
		get
		{
			return oglUVvgTIs1;
		}
		set
		{
			oglUVvgTIs1 = value;
			OnPropertyChanged("PlaceDimSide1");
		}
	}

	public bool PlaceDimSide2
	{
		get
		{
			return OaeUVBIjGHE;
		}
		set
		{
			OaeUVBIjGHE = value;
			OnPropertyChanged("PlaceDimSide2");
		}
	}

	public double BDOffset
	{
		get
		{
			return aGDUVGR27GI;
		}
		set
		{
			aGDUVGR27GI = value;
			OnPropertyChanged("BDOffset");
		}
	}

	public ICommand PickAndTagCommand
	{
		[CompilerGenerated]
		get
		{
			return QSDUVwD6O7m;
		}
	}

	public ICommand PickAndDimCommand
	{
		[CompilerGenerated]
		get
		{
			return v6AUVQaHisj;
		}
	}

	public ICommand PickAndPlaceSlabRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return GTlUV6blvVd;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return nP1UVrhdUuH;
		}
	}

	public ObservableCollection<FamilySymbol> DetailItemTypes
	{
		[CompilerGenerated]
		get
		{
			return L2qUVXAca1a;
		}
		[CompilerGenerated]
		set
		{
			L2qUVXAca1a = value;
		}
	}

	public ObservableCollection<FamilySymbol> SlabRebarTagTypes
	{
		[CompilerGenerated]
		get
		{
			return bXZUVIJhPYl;
		}
		[CompilerGenerated]
		set
		{
			bXZUVIJhPYl = value;
		}
	}

	public bool IsSlab2LayerMode
	{
		get
		{
			return LZOUVS2oQrQ;
		}
		set
		{
			LZOUVS2oQrQ = value;
			OnPropertyChanged("IsSlab2LayerMode");
		}
	}

	public FamilySymbol SelectedSlab2LayerFamily
	{
		get
		{
			return CkYUVW5sWQW;
		}
		set
		{
			CkYUVW5sWQW = value;
			OnPropertyChanged("SelectedSlab2LayerFamily");
		}
	}

	public double DefaultHookLength
	{
		get
		{
			return muSUV8KKqom;
		}
		set
		{
			muSUV8KKqom = value;
			OnPropertyChanged("DefaultHookLength");
		}
	}

	public double DefaultYDistance
	{
		get
		{
			return N8RUV5GS780;
		}
		set
		{
			N8RUV5GS780 = value;
			OnPropertyChanged("DefaultYDistance");
		}
	}

	public FamilySymbol SelectedSlabBottomFamily
	{
		get
		{
			return jZjUV0XDQBL;
		}
		set
		{
			jZjUV0XDQBL = value;
			OnPropertyChanged("SelectedSlabBottomFamily");
		}
	}

	public FamilySymbol SelectedSlabTopFamily
	{
		get
		{
			return OZYUV29AU6C;
		}
		set
		{
			OZYUV29AU6C = value;
			OnPropertyChanged("SelectedSlabTopFamily");
		}
	}

	public FamilySymbol SelectedSlabHatFamily
	{
		get
		{
			return IRGUVfcihaq;
		}
		set
		{
			IRGUVfcihaq = value;
			OnPropertyChanged("SelectedSlabHatFamily");
		}
	}

	public FamilySymbol SelectedSlabTagType
	{
		get
		{
			return HlNUVyiCIOO;
		}
		set
		{
			HlNUVyiCIOO = value;
			OnPropertyChanged("SelectedSlabTagType");
		}
	}

	public double Slab2DOffsetX
	{
		get
		{
			return xPOUVurWKkD;
		}
		set
		{
			xPOUVurWKkD = value;
			OnPropertyChanged("Slab2DOffsetX");
		}
	}

	public double Slab2DOffsetY
	{
		get
		{
			return YYHUV101E2N;
		}
		set
		{
			YYHUV101E2N = value;
			OnPropertyChanged("Slab2DOffsetY");
		}
	}

	public double TagOffsetX
	{
		get
		{
			return EvWUV7m5uuH;
		}
		set
		{
			EvWUV7m5uuH = value;
			OnPropertyChanged("TagOffsetX");
		}
	}

	public double TagOffsetY
	{
		get
		{
			return yMyUVOh0UIS;
		}
		set
		{
			yMyUVOh0UIS = value;
			OnPropertyChanged("TagOffsetY");
		}
	}

	public double DimOffsetFromCenter
	{
		get
		{
			return LHoUVqL4vQP;
		}
		set
		{
			LHoUVqL4vQP = value;
			OnPropertyChanged("DimOffsetFromCenter");
		}
	}

	public double MinTagOffsetBuffer
	{
		get
		{
			return PfZUVgaZwaY;
		}
		set
		{
			PfZUVgaZwaY = value;
			OnPropertyChanged("MinTagOffsetBuffer");
		}
	}

	public bool IsAutoDimension
	{
		get
		{
			return r05UVafa1uO;
		}
		set
		{
			r05UVafa1uO = value;
			OnPropertyChanged("IsAutoDimension");
		}
	}

	public ObservableCollection<string> SavedSlabConfigs
	{
		[CompilerGenerated]
		get
		{
			return kNQUVK2NgaK;
		}
		[CompilerGenerated]
		set
		{
			kNQUVK2NgaK = value;
		}
	}

	public string SelectedSlabConfigName
	{
		get
		{
			return cDVUVEfMRmP;
		}
		set
		{
			if (cDVUVEfMRmP != value)
			{
				cDVUVEfMRmP = value;
				OnPropertyChanged("SelectedSlabConfigName");
				if (!emJUV4RpWwx && !string.IsNullOrEmpty(value))
				{
					kL5Hz9NsptG(value);
				}
			}
		}
	}

	public ICommand SaveSlabConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return hMuUVoXtgH0;
		}
		[CompilerGenerated]
		private set
		{
			hMuUVoXtgH0 = value;
		}
	}

	public ICommand DeleteSlabConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return zvhUVkgHFsx;
		}
		[CompilerGenerated]
		private set
		{
			zvhUVkgHFsx = value;
		}
	}

	public TagMultiRebarViewModel(UIDocument uidocument_1, Window window_0)
	{
		MejUVLMX0Go = uidocument_1;
		zxeUVC1f9IO = uidocument_1.Document;
		spsUViLhGwh = window_0;
		if (string.IsNullOrEmpty(LogHelper.SFNndHM4qyH()))
		{
			LogHelper.Initialize("E:\\00_HT Structural", "TagMultiRebar.log");
		}
		QJUHzeno6am();
		mT5HzcZeA1V();
		QSDUVwD6O7m = new TagMultiRebarRelayCommand(dESHz8K3UsO);
		v6AUVQaHisj = new TagMultiRebarRelayCommand(hQFHzRt7as8);
		GTlUV6blvVd = new TagMultiRebarRelayCommand(XM0Hz5ypwCf);
		nP1UVrhdUuH = new TagMultiRebarRelayCommand(JUAHzPQqcYu);
		SaveSlabConfigCommand = new TagMultiRebarRelayCommand(QUDHzjFhUW3);
		DeleteSlabConfigCommand = new TagMultiRebarRelayCommand(bFrHzNypsjB);
	}

	private void QJUHzeno6am()
	{
		TagMultiRebarSettings tagMultiRebarSettings = TagMultiRebarSettings.Load();
		tcTUVc4Se8m = tagMultiRebarSettings.OffsetFromBar;
		AXfUVTSevKL = tagMultiRebarSettings.PositionAlongBar;
		y6oUV3olbV4 = tagMultiRebarSettings.TagShiftFromDim;
		FXxUVJoVhPG = tagMultiRebarSettings.PlaceBDSide1;
		OHXUVDp9ajF = tagMultiRebarSettings.PlaceBDMiddle;
		YpQUVbHYaK7 = tagMultiRebarSettings.PlaceBDSide2;
		oglUVvgTIs1 = tagMultiRebarSettings.PlaceDimSide1;
		OaeUVBIjGHE = tagMultiRebarSettings.PlaceDimSide2;
		aGDUVGR27GI = tagMultiRebarSettings.BDOffset;
	}

	private void YY7Hzl3snQc()
	{
		TagMultiRebarSettings tagMultiRebarSettings = new TagMultiRebarSettings
		{
			OffsetFromBar = OffsetFromBar,
			PositionAlongBar = PositionAlongBar,
			TagShiftFromDim = TagShiftFromDim
		};
		MultiReferenceAnnotationType selectedAnnotationType = SelectedAnnotationType;
		object obj;
		if (selectedAnnotationType != null)
		{
			obj = selectedAnnotationType.Name;
			if (obj != null)
			{
				goto IL_0041;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0041;
		IL_0117:
		object obj2;
		tagMultiRebarSettings.SlabRebarTagTypeName = (string)obj2;
		tagMultiRebarSettings.Slab2DOffsetX = Slab2DOffsetX;
		tagMultiRebarSettings.Slab2DOffsetY = Slab2DOffsetY;
		tagMultiRebarSettings.TagOffsetX = TagOffsetX;
		tagMultiRebarSettings.TagOffsetY = TagOffsetY;
		tagMultiRebarSettings.DimOffsetFromCenter = DimOffsetFromCenter;
		tagMultiRebarSettings.IsAutoDimension = IsAutoDimension;
		tagMultiRebarSettings.IsSlab2LayerMode = IsSlab2LayerMode;
		FamilySymbol selectedSlab2LayerFamily = SelectedSlab2LayerFamily;
		object obj3;
		if (selectedSlab2LayerFamily != null)
		{
			obj3 = selectedSlab2LayerFamily.Name;
			if (obj3 != null)
			{
				goto IL_01d9;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_01d9;
		IL_00dd:
		object obj4;
		tagMultiRebarSettings.SlabTopFamilyName = (string)obj4;
		FamilySymbol selectedSlabHatFamily = SelectedSlabHatFamily;
		object obj5;
		if (selectedSlabHatFamily == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = selectedSlabHatFamily.Name;
			if (obj5 != null)
			{
				goto IL_00f7;
			}
		}
		obj5 = "";
		goto IL_00f7;
		IL_005b:
		object obj6;
		tagMultiRebarSettings.SelectedDimTypeName = (string)obj6;
		tagMultiRebarSettings.PlaceBDSide1 = PlaceBDSide1;
		tagMultiRebarSettings.PlaceBDMiddle = PlaceBDMiddle;
		tagMultiRebarSettings.PlaceBDSide2 = PlaceBDSide2;
		tagMultiRebarSettings.PlaceDimSide1 = PlaceDimSide1;
		tagMultiRebarSettings.PlaceDimSide2 = PlaceDimSide2;
		tagMultiRebarSettings.BDOffset = BDOffset;
		FamilySymbol selectedSlabBottomFamily = SelectedSlabBottomFamily;
		object obj7;
		if (selectedSlabBottomFamily == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = selectedSlabBottomFamily.Name;
			if (obj7 != null)
			{
				goto IL_00bd;
			}
		}
		obj7 = "";
		goto IL_00bd;
		IL_0041:
		tagMultiRebarSettings.SelectedTypeName = (string)obj;
		DimensionType selectedDimensionType = SelectedDimensionType;
		if (selectedDimensionType == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedDimensionType.Name;
			if (obj6 != null)
			{
				goto IL_005b;
			}
		}
		obj6 = "";
		goto IL_005b;
		IL_00f7:
		tagMultiRebarSettings.SlabHatFamilyName = (string)obj5;
		FamilySymbol selectedSlabTagType = SelectedSlabTagType;
		if (selectedSlabTagType != null)
		{
			obj2 = selectedSlabTagType.Name;
			if (obj2 != null)
			{
				goto IL_0117;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_0117;
		IL_00bd:
		tagMultiRebarSettings.SlabBottomFamilyName = (string)obj7;
		FamilySymbol selectedSlabTopFamily = SelectedSlabTopFamily;
		if (selectedSlabTopFamily != null)
		{
			obj4 = selectedSlabTopFamily.Name;
			if (obj4 != null)
			{
				goto IL_00dd;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_00dd;
		IL_01d9:
		tagMultiRebarSettings.Slab2LayerFamilyName = (string)obj3;
		tagMultiRebarSettings.DefaultHookLength = DefaultHookLength;
		tagMultiRebarSettings.DefaultYDistance = DefaultYDistance;
		tagMultiRebarSettings.IsAutoTag = IsAutoTag;
		tagMultiRebarSettings.MinTagOffsetBuffer = MinTagOffsetBuffer;
		tagMultiRebarSettings.LastSlabConfigName = SelectedSlabConfigName;
		tagMultiRebarSettings.Save();
	}

	private void hE6HzMBA5YF()
	{
		emJUV4RpWwx = true;
		try
		{
			string text = cDVUVEfMRmP;
			SavedSlabConfigs.Clear();
			List<string> allSlabConfigNames = TagMultiRebarSettings.GetAllSlabConfigNames();
			if (allSlabConfigNames != null)
			{
				foreach (string item in allSlabConfigNames)
				{
					SavedSlabConfigs.Add(item);
				}
			}
			if (string.IsNullOrEmpty(text) || !SavedSlabConfigs.Contains(text))
			{
				cDVUVEfMRmP = "Default";
			}
			else
			{
				cDVUVEfMRmP = text;
			}
			OnPropertyChanged("SelectedSlabConfigName");
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("RefreshSlabConfigList Error: " + ex.Message);
			if (SavedSlabConfigs.Count == 0)
			{
				SavedSlabConfigs.Add("Default");
			}
			cDVUVEfMRmP = "Default";
		}
		finally
		{
			emJUV4RpWwx = false;
		}
	}

	private void kL5Hz9NsptG(string string_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(string_1))
			{
				TagMultiRebarSettings tagMultiRebarSettings = TagMultiRebarSettings.LoadSlabConfig(string_1);
				if (tagMultiRebarSettings != null)
				{
					LLoHzxTaVlw(tagMultiRebarSettings);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("LoadSlabConfigFromProfile Error: " + ex.Message);
		}
	}

	private void LLoHzxTaVlw(TagMultiRebarSettings tagMultiRebarSettings_0)
	{
		try
		{
			IsSlab2LayerMode = tagMultiRebarSettings_0.IsSlab2LayerMode;
			IsAutoDimension = tagMultiRebarSettings_0.IsAutoDimension;
			IsAutoTag = tagMultiRebarSettings_0.IsAutoTag;
			TagOffsetX = tagMultiRebarSettings_0.TagOffsetX;
			TagOffsetY = tagMultiRebarSettings_0.TagOffsetY;
			Slab2DOffsetX = tagMultiRebarSettings_0.Slab2DOffsetX;
			Slab2DOffsetY = tagMultiRebarSettings_0.Slab2DOffsetY;
			DimOffsetFromCenter = tagMultiRebarSettings_0.DimOffsetFromCenter;
			DefaultHookLength = tagMultiRebarSettings_0.DefaultHookLength;
			DefaultYDistance = tagMultiRebarSettings_0.DefaultYDistance;
			MinTagOffsetBuffer = tagMultiRebarSettings_0.MinTagOffsetBuffer;
			if (DetailItemTypes != null && DetailItemTypes.Count > 0)
			{
				if (!string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabBottomFamilyName))
				{
					SelectedSlabBottomFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == tagMultiRebarSettings_0.SlabBottomFamilyName || x.Family?.Name == tagMultiRebarSettings_0.SlabBottomFamilyName) ?? SelectedSlabBottomFamily;
				}
				if (!string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabTopFamilyName))
				{
					SelectedSlabTopFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == tagMultiRebarSettings_0.SlabTopFamilyName || x.Family?.Name == tagMultiRebarSettings_0.SlabTopFamilyName) ?? SelectedSlabTopFamily;
				}
				if (!string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabHatFamilyName))
				{
					SelectedSlabHatFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == tagMultiRebarSettings_0.SlabHatFamilyName || x.Family?.Name == tagMultiRebarSettings_0.SlabHatFamilyName) ?? SelectedSlabHatFamily;
				}
				if (!string.IsNullOrEmpty(tagMultiRebarSettings_0.Slab2LayerFamilyName))
				{
					SelectedSlab2LayerFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == tagMultiRebarSettings_0.Slab2LayerFamilyName || x.Family?.Name == tagMultiRebarSettings_0.Slab2LayerFamilyName) ?? SelectedSlab2LayerFamily;
				}
			}
			if (SlabRebarTagTypes != null && SlabRebarTagTypes.Count > 0 && !string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabRebarTagTypeName))
			{
				SelectedSlabTagType = SlabRebarTagTypes.FirstOrDefault((FamilySymbol x) => x.Name == tagMultiRebarSettings_0.SlabRebarTagTypeName) ?? SelectedSlabTagType;
			}
			if (DimensionTypes != null && DimensionTypes.Count > 0 && !string.IsNullOrEmpty(tagMultiRebarSettings_0.SelectedDimTypeName))
			{
				SelectedDimensionType = DimensionTypes.FirstOrDefault((DimensionType x) => x.Name == tagMultiRebarSettings_0.SelectedDimTypeName) ?? SelectedDimensionType;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("ApplySlabConfigToUI Error: " + ex.Message);
		}
	}

	private TagMultiRebarSettings BNcHzmb8FSd()
	{
		TagMultiRebarSettings tagMultiRebarSettings = new TagMultiRebarSettings
		{
			IsSlab2LayerMode = IsSlab2LayerMode,
			IsAutoDimension = IsAutoDimension,
			IsAutoTag = IsAutoTag,
			TagOffsetX = TagOffsetX,
			TagOffsetY = TagOffsetY,
			Slab2DOffsetX = Slab2DOffsetX,
			Slab2DOffsetY = Slab2DOffsetY,
			DimOffsetFromCenter = DimOffsetFromCenter,
			DefaultHookLength = DefaultHookLength,
			DefaultYDistance = DefaultYDistance,
			MinTagOffsetBuffer = MinTagOffsetBuffer
		};
		FamilySymbol selectedSlabBottomFamily = SelectedSlabBottomFamily;
		object obj;
		if (selectedSlabBottomFamily != null)
		{
			obj = selectedSlabBottomFamily.Name;
			if (obj != null)
			{
				goto IL_00a1;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_00a1;
		IL_00f5:
		object obj2;
		tagMultiRebarSettings.Slab2LayerFamilyName = (string)obj2;
		FamilySymbol selectedSlabTagType = SelectedSlabTagType;
		object obj3;
		if (selectedSlabTagType == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedSlabTagType.Name;
			if (obj3 != null)
			{
				goto IL_010c;
			}
		}
		obj3 = "";
		goto IL_010c;
		IL_00bb:
		object obj4;
		tagMultiRebarSettings.SlabTopFamilyName = (string)obj4;
		FamilySymbol selectedSlabHatFamily = SelectedSlabHatFamily;
		object obj5;
		if (selectedSlabHatFamily != null)
		{
			obj5 = selectedSlabHatFamily.Name;
			if (obj5 != null)
			{
				goto IL_00d8;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_00d8;
		IL_015b:
		object obj6;
		tagMultiRebarSettings.SelectedDimTypeName = (string)obj6;
		return tagMultiRebarSettings;
		IL_00a1:
		tagMultiRebarSettings.SlabBottomFamilyName = (string)obj;
		FamilySymbol selectedSlabTopFamily = SelectedSlabTopFamily;
		if (selectedSlabTopFamily != null)
		{
			obj4 = selectedSlabTopFamily.Name;
			if (obj4 != null)
			{
				goto IL_00bb;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "";
		goto IL_00bb;
		IL_00d8:
		tagMultiRebarSettings.SlabHatFamilyName = (string)obj5;
		FamilySymbol selectedSlab2LayerFamily = SelectedSlab2LayerFamily;
		if (selectedSlab2LayerFamily != null)
		{
			obj2 = selectedSlab2LayerFamily.Name;
			if (obj2 != null)
			{
				goto IL_00f5;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_00f5;
		IL_010c:
		tagMultiRebarSettings.SlabRebarTagTypeName = (string)obj3;
		DimensionType selectedDimensionType = SelectedDimensionType;
		if (selectedDimensionType != null)
		{
			obj6 = selectedDimensionType.Name;
			if (obj6 != null)
			{
				goto IL_015b;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "";
		goto IL_015b;
	}

	private void QUDHzjFhUW3(object object_5)
	{
		if (!string.IsNullOrWhiteSpace(SelectedSlabConfigName))
		{
			BNcHzmb8FSd().SaveSlabConfig(SelectedSlabConfigName);
			hE6HzMBA5YF();
			MessageBox.Show("Đã lưu cấu hình '" + SelectedSlabConfigName + "'.", Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_PleaseEnterConfigName, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void bFrHzNypsjB(object object_5)
	{
		if (string.IsNullOrEmpty(SelectedSlabConfigName) || SelectedSlabConfigName == "Default")
		{
			MessageBox.Show(Strings.Common_Msg_CannotDeleteDefault, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (MessageBox.Show("Bạn có chắc muốn xóa cấu hình '" + SelectedSlabConfigName + "'?", Strings.Common_Msg_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes && TagMultiRebarSettings.DeleteSlabConfig(SelectedSlabConfigName))
		{
			SelectedSlabConfigName = "Default";
			hE6HzMBA5YF();
			MessageBox.Show("Đã xóa cấu hình.", Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void mT5HzcZeA1V()
	{
		TagMultiRebarSettings tagMultiRebarSettings = TagMultiRebarSettings.Load();
		OffsetFromBar = tagMultiRebarSettings.OffsetFromBar;
		PositionAlongBar = tagMultiRebarSettings.PositionAlongBar;
		TagShiftFromDim = tagMultiRebarSettings.TagShiftFromDim;
		PlaceBDSide1 = tagMultiRebarSettings.PlaceBDSide1;
		PlaceBDMiddle = tagMultiRebarSettings.PlaceBDMiddle;
		PlaceBDSide2 = tagMultiRebarSettings.PlaceBDSide2;
		PlaceDimSide1 = tagMultiRebarSettings.PlaceDimSide1;
		PlaceDimSide2 = tagMultiRebarSettings.PlaceDimSide2;
		IsAutoDimension = tagMultiRebarSettings.IsAutoDimension;
		BDOffset = tagMultiRebarSettings.BDOffset;
		Slab2DOffsetX = tagMultiRebarSettings.Slab2DOffsetX;
		Slab2DOffsetX = tagMultiRebarSettings.Slab2DOffsetX;
		Slab2DOffsetY = tagMultiRebarSettings.Slab2DOffsetY;
		DimOffsetFromCenter = tagMultiRebarSettings.DimOffsetFromCenter;
		TagOffsetX = tagMultiRebarSettings.TagOffsetX;
		TagOffsetX = tagMultiRebarSettings.TagOffsetX;
		TagOffsetY = tagMultiRebarSettings.TagOffsetY;
		IsSlab2LayerMode = tagMultiRebarSettings.IsSlab2LayerMode;
		DefaultHookLength = tagMultiRebarSettings.DefaultHookLength;
		DefaultYDistance = tagMultiRebarSettings.DefaultYDistance;
		List<MultiReferenceAnnotationType> list = (from MultiReferenceAnnotationType x in new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(MultiReferenceAnnotationType))
			orderby x.Name
			select x).ToList();
		AnnotationTypes = new ObservableCollection<MultiReferenceAnnotationType>(list);
		string hP7ZItiFCyw = tagMultiRebarSettings.SelectedTypeName;
		SelectedAnnotationType = AnnotationTypes.FirstOrDefault((MultiReferenceAnnotationType x) => x.Name == hP7ZItiFCyw) ?? AnnotationTypes.FirstOrDefault();
		List<DimensionType> list2 = (from DimensionType x in new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		DimensionTypes = new ObservableCollection<DimensionType>(list2);
		string dc1ZIzR3Uim = tagMultiRebarSettings.SelectedDimTypeName;
		SelectedDimensionType = DimensionTypes.FirstOrDefault((DimensionType x) => x.Name == dc1ZIzR3Uim) ?? DimensionTypes.FirstOrDefault();
		BendingDetailTypes = new ObservableCollection<Element>();
		if (kpRUVjbddK8 == null || iF8UVmZ3yyC == null)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					if (kpRUVjbddK8 == null)
					{
						kpRUVjbddK8 = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
					}
					if (iF8UVmZ3yyC == null)
					{
						iF8UVmZ3yyC = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetail");
					}
				}
				catch
				{
				}
			}
		}
		if (iF8UVmZ3yyC != null && (MethodInfo?)OHxUVNNKuBW == null)
		{
			OHxUVNNKuBW = iF8UVmZ3yyC.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6);
		}
		if (kpRUVjbddK8 != null)
		{
			IsBendingDetailSupported = true;
			LogHelper.Log("Đã tìm thấy Class: " + kpRUVjbddK8.FullName + ". Bắt đầu quét Type...");
			List<Element> list3 = new FilteredElementCollector(zxeUVC1f9IO).OfClass(kpRUVjbddK8).ToList();
			LogHelper.Log($"Quét theo Class: {list3.Count} types.");
			if (list3.Count == 0)
			{
				LogHelper.Log("Không tìm thấy Type nào! Đang quét thủ công toàn bộ ElementType...");
				list3 = new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(ElementType)).ToList().Where((Element x) =>
				{
					try
					{
						return x.GetType().Name.Contains("BendingDetailType");
					}
					catch
					{
						return false;
					}
				})
					.ToList();
				LogHelper.Log($"Quét thủ công theo tên class: {list3.Count} types.");
			}
			foreach (Element item2 in list3)
			{
				BendingDetailTypes.Add(item2);
			}
			if (BendingDetailTypes.Count == 0 && kpRUVjbddK8 != null)
			{
				try
				{
					MethodInfo method = kpRUVjbddK8.GetMethod("CreateSchematic", BindingFlags.Static | BindingFlags.Public);
					if (method != null)
					{
						using Transaction transaction = new Transaction(zxeUVC1f9IO, "Create Schematic BD Type");
						transaction.Start();
						if (method.Invoke(null, new object[1] { zxeUVC1f9IO }) is Element item)
						{
							BendingDetailTypes.Add(item);
							LogHelper.Log("Đã tự động tạo mới một Schematic BendingDetailType.");
						}
						transaction.Commit();
					}
				}
				catch
				{
				}
			}
			if (BendingDetailTypes.Count <= 0)
			{
				LogHelper.Log("CẢNH BÁO: Không tìm thấy bất kỳ BendingDetailType nào trong Project. Bạn đã load family này chưa?");
			}
			else
			{
				Element element = null;
				foreach (Element bendingDetailType in BendingDetailTypes)
				{
					try
					{
						PropertyInfo property = bendingDetailType.GetType().GetProperty("DisplayMode");
						if (property != null)
						{
							int num2 = (int)property.GetValue(bendingDetailType);
							LogHelper.Log("Type: " + bendingDetailType.Name + ", DisplayMode: " + ((num2 != 1) ? "Realistic" : "Schematic"));
							if (num2 == 1 && element == null)
							{
								element = bendingDetailType;
							}
						}
					}
					catch
					{
					}
				}
				SelectedBendingDetailType = element ?? BendingDetailTypes.FirstOrDefault();
				LogHelper.Log($"Nạp thành công {BendingDetailTypes.Count} Bending Detail Types. Đã chọn mặc định: {SelectedBendingDetailType.Name}");
			}
		}
		else
		{
			IsBendingDetailSupported = false;
			LogHelper.Log("LỖI: Không tìm thấy Class RebarBendingDetailType.");
		}
		a9tHz3Pat61(tagMultiRebarSettings);
		xsRHzTypwgm(tagMultiRebarSettings);
		hE6HzMBA5YF();
		if (!string.IsNullOrEmpty(tagMultiRebarSettings.LastSlabConfigName) && tagMultiRebarSettings.LastSlabConfigName != "Default")
		{
			emJUV4RpWwx = true;
			cDVUVEfMRmP = tagMultiRebarSettings.LastSlabConfigName;
			OnPropertyChanged("SelectedSlabConfigName");
			emJUV4RpWwx = false;
			kL5Hz9NsptG(tagMultiRebarSettings.LastSlabConfigName);
		}
	}

	private void xsRHzTypwgm(TagMultiRebarSettings tagMultiRebarSettings_0)
	{
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		SlabRebarTagTypes = new ObservableCollection<FamilySymbol>(list);
		string aW1ZynarIWl = tagMultiRebarSettings_0.SlabRebarTagTypeName;
		SelectedSlabTagType = SlabRebarTagTypes.FirstOrDefault((FamilySymbol x) => x.Name == aW1ZynarIWl) ?? SlabRebarTagTypes.FirstOrDefault();
	}

	private void a9tHz3Pat61(TagMultiRebarSettings tagMultiRebarSettings_0)
	{
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		DetailItemTypes = new ObservableCollection<FamilySymbol>(list);
		string text = Ee3HzZ0wBX0();
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			LogHelper.Log("WARNING: Could not find FamilyThepSan folder.");
		}
		else
		{
			LogHelper.Log("Found Slab Family Folder: " + text);
			string[] files = Directory.GetFiles(text, "*.rfa");
			using Transaction transaction = new Transaction(zxeUVC1f9IO, "Load Slab Rebar Families");
			transaction.Start();
			gVEK9mZIa5Ad5Fc2fAVr familyLoadOptions = new gVEK9mZIa5Ad5Fc2fAVr();
			string[] array = files;
			foreach (string text2 in array)
			{
				string RqJZyjKtZv5 = Path.GetFileNameWithoutExtension(text2);
				if (DetailItemTypes.Any((FamilySymbol x) => x.Name == RqJZyjKtZv5 || x.Family.Name == RqJZyjKtZv5))
				{
					continue;
				}
				try
				{
					if (!zxeUVC1f9IO.LoadFamily(text2, familyLoadOptions, out var family))
					{
						continue;
					}
					LogHelper.Log("Loaded family: " + family.Name);
					foreach (FamilySymbol item in from id in family.GetFamilySymbolIds()
						select zxeUVC1f9IO.GetElement(id) as FamilySymbol)
					{
						if (item != null)
						{
							DetailItemTypes.Add(item);
						}
					}
				}
				catch (Exception ex)
				{
					LogHelper.dJPnYzDI6v1("Failed to load family " + RqJZyjKtZv5 + ": " + ex.Message);
				}
			}
			transaction.Commit();
		}
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		DetailItemTypes = new ObservableCollection<FamilySymbol>(list2);
		string UG4ZyeqHilc = (string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabBottomFamilyName) ? "HT_ThepSan_LopDuoi" : tagMultiRebarSettings_0.SlabBottomFamilyName);
		string VVmZylHk4gu = ((!string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabTopFamilyName)) ? tagMultiRebarSettings_0.SlabTopFamilyName : "HT_ThepSan_LopTren");
		string XMhZyM6SNIu = ((!string.IsNullOrEmpty(tagMultiRebarSettings_0.SlabHatFamilyName)) ? tagMultiRebarSettings_0.SlabHatFamilyName : "HT_ThepSan_LopTren");
		string ufXZy9FtXav = (string.IsNullOrEmpty(tagMultiRebarSettings_0.Slab2LayerFamilyName) ? "HT_ThepSan_2Lop" : tagMultiRebarSettings_0.Slab2LayerFamilyName);
		SelectedSlabBottomFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == UG4ZyeqHilc || x.Family.Name == UG4ZyeqHilc) ?? DetailItemTypes.FirstOrDefault();
		SelectedSlabTopFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == VVmZylHk4gu || x.Family.Name == VVmZylHk4gu) ?? DetailItemTypes.FirstOrDefault();
		SelectedSlabHatFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == XMhZyM6SNIu || x.Family.Name == XMhZyM6SNIu) ?? DetailItemTypes.FirstOrDefault();
		SelectedSlab2LayerFamily = DetailItemTypes.FirstOrDefault((FamilySymbol x) => x.Name == ufXZy9FtXav || x.Family.Name == ufXZy9FtXav) ?? DetailItemTypes.FirstOrDefault();
	}

	private string Ee3HzZ0wBX0()
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (string.IsNullOrEmpty(location))
			{
				return null;
			}
			string directoryName = Path.GetDirectoryName(location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return null;
			}
			string text = Path.Combine(directoryName, "Family", "04_FamilyThepSan");
			if (Directory.Exists(text))
			{
				return text;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
			for (int i = 0; i < 5; i++)
			{
				if (directoryInfo == null)
				{
					break;
				}
				if (string.IsNullOrEmpty(directoryInfo.FullName))
				{
					break;
				}
				string text2 = Path.Combine(directoryInfo.FullName, "Family", "04_FamilyThepSan");
				if (Directory.Exists(text2))
				{
					return text2;
				}
				directoryInfo = directoryInfo.Parent;
			}
			string text3 = "f:\\00_HtCode\\HtStructural\\Family\\04_FamilyThepSan";
			if (Directory.Exists(text3))
			{
				return text3;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("FindFamilyFolder Error: " + ex.Message);
		}
		return null;
	}

	private void JUAHzPQqcYu(object object_5)
	{
		YY7Hzl3snQc();
		((Window)spsUViLhGwh).Close();
	}

	private void hQFHzRt7as8(object object_5)
	{
		if (SelectedDimensionType == null)
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectDimType, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		((UIElement)spsUViLhGwh).Visibility = System.Windows.Visibility.Collapsed;
		try
		{
			while (true)
			{
				try
				{
					IList<Reference> list = MejUVLMX0Go.Selection.PickObjects(ObjectType.Element, new QohsGHZIKnTcMJqpBEhO(), "Quét chọn Thép + Dầm + Tường để định vị");
					if (list == null || list.Count == 0)
					{
						break;
					}
					List<Element> source = list.Select((Reference reference_0) => zxeUVC1f9IO.GetElement(reference_0.ElementId)).ToList();
					List<Rebar> list2 = (from x in source.OfType<Rebar>()
						group x by x.Id into g
						select g.First()).ToList();
					List<Element> list_ = source.Where((Element e) => !(e is Rebar)).ToList();
					if (list2.Any())
					{
						int num = 0;
						foreach (Rebar item2 in list2)
						{
							using Transaction transaction = new Transaction(zxeUVC1f9IO, "HT: Dim Individual");
							FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
							failureHandlingOptions.SetFailuresPreprocessor(new TagMultiRebarFailuresPreprocessor());
							transaction.SetFailureHandlingOptions(failureHandlingOptions);
							transaction.Start();
							try
							{
								(Curve, XYZ) tuple = JARHzqZRr5V(item2, zxeUVC1f9IO.ActiveView);
								if (tuple.Item1 != null)
								{
									XYZ item = tuple.Item2;
									if (PlaceBDMiddle || PlaceDimSide1 || PlaceDimSide2)
									{
										tCWHzJCdcx8(item2, tuple.Item1, item, list_);
									}
									num++;
								}
								transaction.Commit();
							}
							catch (Exception ex)
							{
								if (transaction.GetStatus() == TransactionStatus.Started)
								{
									transaction.RollBack();
								}
								LogHelper.dJPnYzDI6v1(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
							}
						}
						LogHelper.Log($"Đã hoàn thành định vị cho {num} thanh thép.");
						YY7Hzl3snQc();
					}
					else
					{
						MessageBox.Show(Strings.Common_Msg_PleaseSelectRebar, Strings.Common_Dialog_Notice);
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			((Window)spsUViLhGwh).Close();
		}
	}

	private void tCWHzJCdcx8(Rebar rebar_0, Curve curve_0, XYZ xyz_0, List<Element> list_0)
	{
		View activeView = zxeUVC1f9IO.ActiveView;
		if (activeView == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(activeView);
		XYZ xYZ = ((boundingBoxXYZ == null) ? curve_0.Evaluate(0.5, normalized: true) : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0));
		(curve_0.GetEndPoint(1) - curve_0.GetEndPoint(0)).GetLength();
		XYZ xYZ2 = xYZ;
		XYZ xYZ3 = new XYZ(0.0 - xyz_0.Y, xyz_0.X, 0.0);
		xYZ3 = (xYZ3.IsZeroLength() ? activeView.RightDirection : xYZ3.Normalize());
		double z = 0.0;
		bool flag = activeView is ViewPlan;
		XYZ xYZ4 = new XYZ(xYZ2.X + xYZ3.X * (BDOffset / 304.8), xYZ2.Y + xYZ3.Y * (BDOffset / 304.8), z);
		Element element = null;
		if ((PlaceBDMiddle & flag) && iF8UVmZ3yyC != null && (MethodInfo?)OHxUVNNKuBW != null)
		{
			Element element2 = SelectedBendingDetailType ?? BendingDetailTypes.FirstOrDefault();
			if (element2 != null)
			{
				int num = ((rebar_0.NumberOfBarPositions > 1) ? (rebar_0.NumberOfBarPositions / 2) : 0);
				try
				{
					object[] parameters = new object[7] { zxeUVC1f9IO, activeView.Id, rebar_0.Id, num, element2, xYZ4, 0.0 };
					element = ((MethodBase)OHxUVNNKuBW).Invoke((object?)null, parameters) as Element;
				}
				catch
				{
				}
			}
		}
		try
		{
			rebar_0.SetUnobscuredInView(activeView, unobscured: false);
			rebar_0.SetPresentationMode(activeView, RebarPresentationMode.Middle);
		}
		catch
		{
		}
		zxeUVC1f9IO.Regenerate();
		if (element != null)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = activeView
			};
			GeometryElement geometryElement = element.get_Geometry(options);
			if (geometryElement != null)
			{
				double num2 = double.MinValue;
				double num3 = double.MaxValue;
				foreach (GeometryObject item in geometryElement)
				{
					if (!(item is Curve { Reference: not null, Length: >0.001 } curve) || Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize().DotProduct(xyz_0)) >= 0.15)
					{
						continue;
					}
					for (int i = 0; i < 2; i++)
					{
						Reference endPointReference = curve.GetEndPointReference(i);
						if (endPointReference != null)
						{
							double num4 = (curve.GetEndPoint(i) - xYZ4).DotProduct(xyz_0);
							if (!(num4 <= num2))
							{
								num2 = num4;
							}
							if (num4 < num3)
							{
								num3 = num4;
							}
						}
					}
				}
			}
		}
		if (list_0 == null || !list_0.Any())
		{
			new FilteredElementCollector(zxeUVC1f9IO).WherePasses(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralFraming,
				BuiltInCategory.OST_Walls
			})).WhereElementIsNotElementType().ToElements()
				.ToList();
		}
	}

	private void U2aHzDqQW4W(Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, Reference reference_0, List<Element> list_0, XYZ xyz_3)
	{
		XYZ xYZ = new XYZ(xyz_1.X, xyz_1.Y, 0.0).Normalize();
		Reference reference = null;
		double num = double.MaxValue;
		foreach (Element item in list_0)
		{
			Reference reference2 = VCaHzbHTrC0(item, xYZ);
			if (reference2 != null && item.GetGeometryObjectFromReference(reference2) is Face face)
			{
				XYZ xYZ2 = face.Evaluate(new UV(0.5, 0.5));
				double num2 = (xYZ2 - xyz_0).DotProduct(xYZ);
				if (num2 > 0.0 && num2 < num && num2 < 30.0)
				{
					num = num2;
					reference = reference2;
				}
			}
		}
		if (reference == null)
		{
			return;
		}
		Reference reference3 = reference_0;
		if (reference3 == null)
		{
			reference3 = DhBHzvl0ekp(rebar_0, xYZ, out var _);
		}
		PlanarFace planarFace = zxeUVC1f9IO.GetElement(reference.ElementId).GetGeometryObjectFromReference(reference) as PlanarFace;
		if (planarFace == null)
		{
			return;
		}
		XYZ faceNormal = planarFace.FaceNormal;
		XYZ xYZ3 = new XYZ(Math.Round(faceNormal.X, 6), Math.Round(faceNormal.Y, 6), 0.0);
		if (xYZ3.IsZeroLength())
		{
			xYZ3 = new XYZ(faceNormal.X, faceNormal.Y, 1E-06);
		}
		xYZ3 = xYZ3.Normalize();
		XYZ viewDirection = zxeUVC1f9IO.ActiveView.ViewDirection;
		XYZ xYZ4 = xYZ3.CrossProduct(viewDirection);
		if (xYZ4.IsZeroLength())
		{
			xYZ4 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0);
		}
		xYZ4 = new XYZ(Math.Round(xYZ4.X, 6), Math.Round(xYZ4.Y, 6), 0.0).Normalize();
		LogHelper.Log($"--- DEBUG DIM Rebar: {rebar_0.Id} ---");
		LogHelper.Log($"Face Normal: {faceNormal}, Rounded SearchDir: {xYZ3}");
		LogHelper.Log($"Rounded Dim Line Dir: {xYZ4}");
		Line line = Line.CreateUnbound(xyz_2 + xyz_3 * (BDOffset / 304.8), xYZ4);
		ReferenceArray referenceArray = new ReferenceArray();
		referenceArray.Append(reference3);
		referenceArray.Append(reference);
		try
		{
			zxeUVC1f9IO.Create.NewDimension(zxeUVC1f9IO.ActiveView, line, referenceArray, SelectedDimensionType);
		}
		catch (Exception ex)
		{
			LogHelper.Log("Failed dimensioning: " + ex.Message);
		}
	}

	private Reference VCaHzbHTrC0(Element element_1, XYZ xyz_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = zxeUVC1f9IO.ActiveView
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		if (xYZ.IsZeroLength())
		{
			return null;
		}
		xYZ = xYZ.Normalize();
		Reference result = null;
		double num = 0.0;
		foreach (GeometryObject item in geometryElement)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				foreach (Face face3 in solid.Faces)
				{
					if (face3.Reference == null || !(face3 is PlanarFace planarFace))
					{
						continue;
					}
					XYZ xYZ2 = new XYZ(planarFace.FaceNormal.X, planarFace.FaceNormal.Y, 0.0);
					if (!xYZ2.IsZeroLength())
					{
						xYZ2 = xYZ2.Normalize();
						double num2 = Math.Abs(xYZ2.DotProduct(xYZ));
						if (num2 > num && num2 > 0.999)
						{
							num = num2;
							result = face3.Reference;
						}
					}
				}
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry(geometryInstance.Transform))
				{
					if (!(item2 is Solid { Volume: >0.0 } solid2))
					{
						continue;
					}
					foreach (Face face4 in solid2.Faces)
					{
						if (face4.Reference == null || !(face4 is PlanarFace planarFace2))
						{
							continue;
						}
						XYZ xYZ3 = new XYZ(planarFace2.FaceNormal.X, planarFace2.FaceNormal.Y, 0.0);
						if (!xYZ3.IsZeroLength())
						{
							xYZ3 = xYZ3.Normalize();
							double num3 = Math.Abs(xYZ3.DotProduct(xYZ));
							if (num3 > num && num3 > 0.999)
							{
								num = num3;
								result = face4.Reference;
							}
						}
					}
				}
			}
		}
		return result;
	}

	private Reference DhBHzvl0ekp(Rebar rebar_0, XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_1 = null;
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = zxeUVC1f9IO.ActiveView
		};
		GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		xYZ = ((!xYZ.IsZeroLength()) ? xYZ.Normalize() : new XYZ(1.0, 0.0, 0.0));
		Reference reference = null;
		double num = double.MinValue;
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face.Reference == null || !(face is PlanarFace planarFace))
				{
					continue;
				}
				XYZ xYZ2 = new XYZ(planarFace.FaceNormal.X, planarFace.FaceNormal.Y, 0.0);
				if (xYZ2.IsZeroLength())
				{
					continue;
				}
				xYZ2 = xYZ2.Normalize();
				if (Math.Abs(xYZ2.DotProduct(xYZ)) > 0.7)
				{
					BoundingBoxUV boundingBox = planarFace.GetBoundingBox();
					UV uV = new UV((boundingBox.Min.U + boundingBox.Max.U) / 2.0, (boundingBox.Min.V + boundingBox.Max.V) / 2.0);
					XYZ xYZ3 = planarFace.Evaluate(uV);
					double num2 = new XYZ(xYZ3.X, xYZ3.Y, 0.0).DotProduct(xYZ);
					if (num2 > num)
					{
						num = num2;
						reference = face.Reference;
						xyz_1 = xYZ3;
					}
				}
			}
		}
		if (reference == null)
		{
			return U0PHzBwbXF8(rebar_0, xyz_0, out xyz_1);
		}
		return reference;
	}

	private Reference U0PHzBwbXF8(Rebar rebar_0, XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_1 = null;
		Reference reference = null;
		double num = double.MinValue;
		IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
		if (centerlineCurves != null && centerlineCurves.Count != 0)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = zxeUVC1f9IO.ActiveView,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement == null)
			{
				return M85HzwcLOaT(rebar_0, xyz_0, out xyz_1);
			}
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			xYZ = (xYZ.IsZeroLength() ? new XYZ(1.0, 0.0, 0.0) : xYZ.Normalize());
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Curve { Reference: not null } curve)
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					double num2 = new XYZ(endPoint.X, endPoint.Y, 0.0).DotProduct(xYZ);
					double num3 = new XYZ(endPoint2.X, endPoint2.Y, 0.0).DotProduct(xYZ);
					if (!(num2 <= num))
					{
						num = num2;
						xyz_1 = endPoint;
						reference = curve.Reference;
					}
					if (num3 > num)
					{
						num = num3;
						xyz_1 = endPoint2;
						reference = curve.Reference;
					}
				}
			}
			if (reference == null)
			{
				return M85HzwcLOaT(rebar_0, xyz_0, out xyz_1);
			}
			return reference;
		}
		LogHelper.Log($"Không lấy được centerline curves cho thép {rebar_0.Id}");
		return M85HzwcLOaT(rebar_0, xyz_0, out xyz_1);
	}

	private ElementId shBHzGwRCCB()
	{
		List<TextNoteType> source = new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().ToList();
		TextNoteType? textNoteType = source.FirstOrDefault((TextNoteType t) => t.Name.Contains("2.0") || t.Name.Contains("2.5"));
		if (textNoteType == null)
		{
			textNoteType = source.FirstOrDefault((TextNoteType t) => t.Name.ToLower().Contains("arial"));
			if (textNoteType != null)
			{
				if (textNoteType != null)
				{
					goto IL_0079;
				}
			}
			else
			{
				textNoteType = source.FirstOrDefault();
				if (textNoteType != null)
				{
					goto IL_0079;
				}
			}
		}
		else if (textNoteType != null)
		{
			goto IL_0079;
		}
		object obj = null;
		goto IL_0088;
		IL_0079:
		obj = textNoteType.Id;
		if (obj == null)
		{
			goto IL_0088;
		}
		goto IL_009c;
		IL_009c:
		return (ElementId)obj;
		IL_0088:
		obj = ElementId.InvalidElementId;
		goto IL_009c;
	}

	private XYZ xUHHzhcARwa(Element element_1)
	{
		if (element_1.Location is LocationCurve { Curve: var curve } && curve != null)
		{
			XYZ xYZ = curve.GetEndPoint(1) - curve.GetEndPoint(0);
			if (!xYZ.IsZeroLength())
			{
				return xYZ.Normalize();
			}
		}
		if (!(element_1 is Wall { Orientation: { } orientation }) || orientation.IsZeroLength())
		{
			BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				if (num <= num2)
				{
					return XYZ.BasisY;
				}
				return XYZ.BasisX;
			}
			return null;
		}
		return new XYZ(0.0 - orientation.Y, orientation.X, 0.0).Normalize();
	}

	private Reference M85HzwcLOaT(Rebar rebar_0, XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_1 = null;
		Reference reference = null;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
		if (boundingBoxXYZ == null)
		{
			boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
		}
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			xYZ = (xYZ.IsZeroLength() ? new XYZ(1.0, 0.0, 0.0) : xYZ.Normalize());
			double x = ((xYZ.X <= 0.0) ? boundingBoxXYZ.Min.X : boundingBoxXYZ.Max.X);
			double y = ((xYZ.Y <= 0.0) ? boundingBoxXYZ.Min.Y : boundingBoxXYZ.Max.Y);
			double z = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
			xyz_1 = new XYZ(x, y, z);
			Options options = new Options
			{
				ComputeReferences = true,
				View = zxeUVC1f9IO.ActiveView,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement == null)
			{
				LogHelper.Log($"Không lấy được geometry của thép {rebar_0.Id}.");
				return null;
			}
			double num = double.MaxValue;
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Curve { Reference: not null } curve))
				{
					if (item is Solid { Volume: not (<=0.0) } solid)
					{
						foreach (Face face in solid.Faces)
						{
							if (face.Reference != null)
							{
								BoundingBoxUV boundingBox = face.GetBoundingBox();
								UV uV = new UV((boundingBox.Min.U + boundingBox.Max.U) / 2.0, (boundingBox.Min.V + boundingBox.Max.V) / 2.0);
								double num2 = face.Evaluate(uV).DistanceTo(xyz_1);
								if (num2 < num)
								{
									num = num2;
									reference = face.Reference;
								}
							}
						}
					}
					else
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							continue;
						}
						foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry(geometryInstance.Transform))
						{
							if (item2 is Curve { Reference: not null } curve2)
							{
								double num3 = curve2.GetEndPoint(0).DistanceTo(xyz_1);
								if (!(num3 >= num))
								{
									num = num3;
									reference = curve2.Reference;
								}
								num3 = curve2.GetEndPoint(1).DistanceTo(xyz_1);
								if (num3 < num)
								{
									num = num3;
									reference = curve2.Reference;
								}
							}
						}
					}
				}
				else
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					double num4 = endPoint.DistanceTo(xyz_1);
					double num5 = endPoint2.DistanceTo(xyz_1);
					if (!(num4 >= num))
					{
						num = num4;
						reference = curve.Reference;
						xyz_1 = endPoint;
					}
					if (num5 < num)
					{
						num = num5;
						reference = curve.Reference;
						xyz_1 = endPoint2;
					}
				}
			}
			if (reference != null)
			{
				LogHelper.Log($"Tìm thấy reference thép tại extremePoint={xyz_1}.");
			}
			else
			{
				LogHelper.Log($"Không tìm thấy reference cho thép {rebar_0.Id}.");
			}
			return reference;
		}
		LogHelper.Log($"Không lấy được BoundingBox của thép {rebar_0.Id}.");
		return null;
	}

	private void IKUHzQELJCG(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0, ref double double_12, ref XYZ xyz_1, ref Reference reference_0)
	{
		foreach (GeometryObject item in ienumerable_0)
		{
			if (!(item is Curve { Reference: not null } curve))
			{
				if (!(item is Solid { Volume: >0.0 } solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						IKUHzQELJCG(geometryInstance.GetInstanceGeometry(geometryInstance.Transform), xyz_0, ref double_12, ref xyz_1, ref reference_0);
					}
				}
				else
				{
					F4nHzrWI4co(solid, xyz_0, ref reference_0, ref double_12, ref xyz_1);
				}
			}
			else
			{
				wPNHz6JXpbf(curve, xyz_0, ref double_12, ref xyz_1, ref reference_0);
			}
		}
	}

	private void wPNHz6JXpbf(Curve curve_0, XYZ xyz_0, ref double double_12, ref XYZ xyz_1, ref Reference reference_0)
	{
		XYZ xYZ = curve_0.GetEndPoint(1) - curve_0.GetEndPoint(0);
		if (xYZ.IsZeroLength())
		{
			return;
		}
		xYZ = xYZ.Normalize();
		bool flag = Math.Abs(xYZ.Z) > 0.8;
		for (int i = 0; i < 2; i++)
		{
			XYZ endPoint = curve_0.GetEndPoint(i);
			double num = endPoint.DotProduct(xyz_0);
			double num2 = ((!flag) ? 0.0 : 0.1);
			if (!(num + num2 <= double_12))
			{
				double_12 = num + num2;
				xyz_1 = endPoint;
				reference_0 = curve_0.Reference;
			}
		}
	}

	private void F4nHzrWI4co(Solid solid_0, XYZ xyz_0, ref Reference reference_0, ref double double_12, ref XYZ xyz_1)
	{
		foreach (Face face in solid_0.Faces)
		{
			if (face.Reference != null && face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_0)) > 0.99)
			{
				XYZ xYZ = planarFace.Evaluate(new UV(0.5, 0.5));
				double num = xYZ.DotProduct(xyz_0);
				if (num > double_12)
				{
					double_12 = num;
					reference_0 = planarFace.Reference;
					xyz_1 = xYZ;
				}
			}
		}
	}

	private Reference LYxHzXFvwVb(Element element_1, XYZ xyz_0, XYZ xyz_1)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = zxeUVC1f9IO.ActiveView
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (!(geometryElement == null))
		{
			return ABwHz2EQG1i(geometryElement, xyz_0, xyz_1);
		}
		return null;
	}

	private Reference oEXHz0UvYUg(Element element_1, XYZ xyz_0)
	{
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = zxeUVC1f9IO.ActiveView
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		foreach (GeometryObject item in geometryElement)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry(geometryInstance.Transform))
				{
					if (!(item2 is Solid { Volume: >0.0 } solid2))
					{
						continue;
					}
					foreach (Face face4 in solid2.Faces)
					{
						if (face4.Reference != null)
						{
							return face4.Reference;
						}
					}
				}
				continue;
			}
			foreach (Face face5 in solid.Faces)
			{
				if (face5.Reference != null && face5 is PlanarFace planarFace && !(Math.Abs(planarFace.FaceNormal.DotProduct(xyz_0)) <= 0.7))
				{
					return face5.Reference;
				}
			}
			foreach (Face face6 in solid.Faces)
			{
				if (face6.Reference != null)
				{
					return face6.Reference;
				}
			}
		}
		return null;
	}

	private Reference ABwHz2EQG1i(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0, XYZ xyz_1)
	{
		Reference result = null;
		double num = double.MaxValue;
		foreach (GeometryObject item in ienumerable_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					Reference reference = ABwHz2EQG1i(geometryInstance.GetInstanceGeometry(geometryInstance.Transform), xyz_0, xyz_1);
					if (reference != null)
					{
						return reference;
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face.Reference == null || !(face is PlanarFace planarFace) || !(Math.Abs(planarFace.FaceNormal.DotProduct(xyz_1)) > 0.7))
				{
					continue;
				}
				double num2;
				try
				{
					IntersectionResult intersectionResult = planarFace.Project(xyz_0);
					if (intersectionResult == null)
					{
						BoundingBoxUV boundingBox = planarFace.GetBoundingBox();
						UV uV = new UV((boundingBox.Min.U + boundingBox.Max.U) / 2.0, (boundingBox.Min.V + boundingBox.Max.V) / 2.0);
						XYZ source = planarFace.Evaluate(uV);
						num2 = xyz_0.DistanceTo(source);
					}
					else
					{
						num2 = intersectionResult.Distance;
					}
				}
				catch
				{
					num2 = xyz_0.DistanceTo(planarFace.Origin);
				}
				if (num2 < num)
				{
					num = num2;
					result = face.Reference;
				}
			}
		}
		return result;
	}

	private Reference lmTHzfwJcPS(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0, double double_12)
	{
		foreach (GeometryObject item in ienumerable_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					Reference reference = lmTHzfwJcPS(geometryInstance.GetInstanceGeometry(geometryInstance.Transform), xyz_0, double_12);
					if (reference != null)
					{
						return reference;
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face.Reference != null && face is PlanarFace planarFace && planarFace.FaceNormal.DotProduct(xyz_0) > 0.95 && !(Math.Abs(((xyz_0.X == 0.0) ? planarFace.Origin.Y : planarFace.Origin.X) - double_12) >= 0.1))
				{
					return face.Reference;
				}
			}
		}
		return null;
	}

	private Reference SIXHzIHtv9H(Element element_1, XYZ xyz_0, XYZ xyz_1)
	{
		if (element_1 == null)
		{
			return null;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			IncludeNonVisibleObjects = true,
			View = zxeUVC1f9IO.ActiveView
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (geometryElement == null)
		{
			return null;
		}
		Reference reference = L9hHzSNu4sG(geometryElement, xyz_0, xyz_1);
		if (reference != null)
		{
			return reference;
		}
		return FC0Hzyt2cvq(geometryElement, xyz_0);
	}

	private Reference FC0Hzyt2cvq(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0)
	{
		if (ienumerable_0 != null)
		{
			Reference result = null;
			double num = double.MaxValue;
			{
				foreach (GeometryObject item in ienumerable_0)
				{
					if (!(item is Solid { Volume: >0.0 } solid))
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							if (item is Curve { Reference: not null } curve)
							{
								double num2 = curve.Distance(xyz_0);
								if (num2 < num)
								{
									num = num2;
									result = curve.Reference;
								}
							}
						}
						else
						{
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry(geometryInstance.Transform);
							Reference reference = FC0Hzyt2cvq(instanceGeometry, xyz_0);
							if (reference != null && reference.ElementId != ElementId.InvalidElementId)
							{
								return reference;
							}
						}
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference != null)
						{
							double distance = face.Project(xyz_0).Distance;
							if (distance < num)
							{
								num = distance;
								result = face.Reference;
							}
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private Reference L9hHzSNu4sG(IEnumerable<GeometryObject> ienumerable_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (ienumerable_0 != null)
		{
			Reference result = null;
			double num = -1.0;
			{
				foreach (GeometryObject item in ienumerable_0)
				{
					if (!(item is Solid { Volume: >0.0 } solid))
					{
						if (item is GeometryInstance geometryInstance)
						{
							Reference reference = L9hHzSNu4sG(geometryInstance.GetInstanceGeometry(geometryInstance.Transform), xyz_0, xyz_1);
							if (reference != null)
							{
								return reference;
							}
						}
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference != null && face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.1)
						{
							double num2 = planarFace.FaceNormal.DotProduct(xyz_1);
							if (num2 > 0.9 && num2 > num && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_0 - planarFace.Origin)) < 0.2)
							{
								num = num2;
								result = face.Reference;
							}
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private View3D By6HzWqTTIj()
	{
		return new FilteredElementCollector(zxeUVC1f9IO).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate);
	}

	private void dESHz8K3UsO(object object_5)
	{
		if (SelectedAnnotationType == null)
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectAnnotation, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		((UIElement)spsUViLhGwh).Visibility = System.Windows.Visibility.Collapsed;
		try
		{
			while (true)
			{
				try
				{
					IList<Reference> list = MejUVLMX0Go.Selection.PickObjects(ObjectType.Element, new QohsGHZIKnTcMJqpBEhO(), "Quét chọn thép (Chỉ chọn được thép Maximum Spacing)");
					if (list == null || list.Count == 0)
					{
						break;
					}
					List<ElementId> list2 = list.Select((Reference r) => r.ElementId).ToList();
					using (Transaction transaction = new Transaction(zxeUVC1f9IO, "HT: Tag Multi Rebar"))
					{
						transaction.Start();
						foreach (ElementId item in list2)
						{
							if (zxeUVC1f9IO.GetElement(item) is Rebar rebar_)
							{
								a18Hz7uLV8J(rebar_);
							}
						}
						transaction.Commit();
					}
					YY7Hzl3snQc();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
		}
		catch (Exception ex2)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			((Window)spsUViLhGwh).Close();
		}
	}

	private void XM0Hz5ypwCf(object object_5)
	{
		if (SelectedAnnotationType == null)
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectAnnotationTag, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		((UIElement)spsUViLhGwh).Visibility = System.Windows.Visibility.Collapsed;
		try
		{
			while (true)
			{
				try
				{
					IList<Reference> list = MejUVLMX0Go.Selection.PickObjects(ObjectType.Element, new QohsGHZIKnTcMJqpBEhO(), "Quét chọn thép sàn để đặt Family 2D");
					if (list == null || list.Count == 0)
					{
						break;
					}
					if (!IsSlab2LayerMode)
					{
						using Transaction transaction = new Transaction(zxeUVC1f9IO, "HT: Place Slab Rebar 2D");
						transaction.Start();
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						foreach (Reference item in list)
						{
							if (!(zxeUVC1f9IO.GetElement(item) is Rebar rebar))
							{
								continue;
							}
							Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
							object obj;
							if (parameter != null)
							{
								obj = parameter.AsString();
								if (obj != null)
								{
									goto IL_00bb;
								}
							}
							else
							{
								obj = null;
							}
							obj = "";
							goto IL_00bb;
							IL_00bb:
							string text = (string)obj;
							string text2 = text.ToLower();
							FamilySymbol familySymbol = null;
							if (!text2.Contains("lớp dưới"))
							{
								if (!text2.Contains("lớp trên"))
								{
									if (text2.Contains("mũ"))
									{
										familySymbol = SelectedSlabHatFamily;
									}
								}
								else
								{
									familySymbol = SelectedSlabTopFamily;
								}
							}
							else
							{
								familySymbol = SelectedSlabBottomFamily;
							}
							if (familySymbol == null)
							{
								num2++;
								LogHelper.Log($"SKIP: Rebar {rebar.Id} Comments='{text}' không khớp từ khóa.");
								goto IL_0163;
							}
							try
							{
								if (!familySymbol.IsActive)
								{
									familySymbol.Activate();
								}
								string text3 = rebar.Id.ToString();
								ElementId id = rebar.Id;
								foreach (IndependentTag item2 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
								{
									try
									{
										if (item2.GetTaggedLocalElementIds().Contains(id))
										{
											zxeUVC1f9IO.Delete(item2.Id);
										}
									}
									catch
									{
									}
								}
								foreach (Dimension item3 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(Dimension)).Cast<Dimension>().ToList())
								{
									try
									{
										ReferenceArray references = item3.References;
										if (references == null)
										{
											continue;
										}
										foreach (Reference item4 in references)
										{
											if (item4.ElementId == id)
											{
												zxeUVC1f9IO.Delete(item3.Id);
												break;
											}
										}
									}
									catch
									{
									}
								}
								IList<Element> list2 = new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType().ToElements();
								List<ElementId> JowZycuDhEy = new List<ElementId>();
								foreach (Element item5 in list2)
								{
									Parameter parameter2 = item5.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
									if (parameter2 != null && parameter2.AsString() == text3)
									{
										JowZycuDhEy.Add(item5.Id);
									}
								}
								if (JowZycuDhEy.Count > 0)
								{
									foreach (IndependentTag item6 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
									{
										try
										{
											if (item6.GetTaggedLocalElementIds().Any((ElementId item) => JowZycuDhEy.Contains(item)))
											{
												zxeUVC1f9IO.Delete(item6.Id);
											}
										}
										catch
										{
										}
									}
									foreach (Dimension item7 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(Dimension)).Cast<Dimension>().ToList())
									{
										try
										{
											ReferenceArray references2 = item7.References;
											if (references2 == null)
											{
												continue;
											}
											foreach (Reference item8 in references2)
											{
												if (JowZycuDhEy.Contains(item8.ElementId))
												{
													zxeUVC1f9IO.Delete(item7.Id);
													break;
												}
											}
										}
										catch
										{
										}
									}
									foreach (ElementId item9 in JowZycuDhEy)
									{
										try
										{
											zxeUVC1f9IO.Delete(item9);
										}
										catch
										{
										}
									}
								}
								double num4 = 0.0;
								double num5 = 0.0;
								if (rebar.IsRebarShapeDriven())
								{
									RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
									num5 = shapeDrivenAccessor.ArrayLength;
									IList<Curve> list3 = shapeDrivenAccessor.ComputeDrivingCurves();
									if (list3 != null)
									{
										double num6 = 0.0;
										foreach (Curve item10 in list3)
										{
											if (item10 is Line line)
											{
												XYZ endPoint = line.GetEndPoint(0);
												XYZ endPoint2 = line.GetEndPoint(1);
												double length = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0).GetLength();
												num6 += length;
											}
											else if (item10 is Arc)
											{
												if (Math.Abs(item10.ComputeDerivatives(0.5, normalized: true).BasisZ.Z) <= 0.9)
												{
													XYZ endPoint3 = item10.GetEndPoint(0);
													XYZ endPoint4 = item10.GetEndPoint(1);
													double length2 = new XYZ(endPoint4.X - endPoint3.X, endPoint4.Y - endPoint3.Y, 0.0).GetLength();
													num6 += length2;
												}
												else
												{
													num6 += item10.Length;
												}
											}
											else
											{
												num6 += item10.Length;
											}
										}
										num4 = num6;
									}
								}
								double double_ = num4 / 2.0;
								double num7 = num5 / 2.0;
								BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar).get_BoundingBox(zxeUVC1f9IO.ActiveView);
								XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
								XYZ xYZ2 = XYZ.BasisX;
								XYZ xYZ3 = XYZ.BasisX;
								double num8 = 0.0;
								bool flag = false;
								XYZ viewDirection = zxeUVC1f9IO.ActiveView.ViewDirection;
								XYZ rightDirection = zxeUVC1f9IO.ActiveView.RightDirection;
								if (IsSlab2LayerMode)
								{
									continue;
								}
								if (!(num4 <= 0.0))
								{
									IList<Curve> list4 = rebar.GetShapeDrivenAccessor().ComputeDrivingCurves();
									if (list4 != null && list4.Count > 0)
									{
										Curve curve = null;
										double num9 = -1.0;
										foreach (Curve item11 in list4)
										{
											if (item11.Length > num9)
											{
												num9 = item11.Length;
												curve = item11;
											}
										}
										if (curve != null)
										{
											XYZ endPoint5 = curve.GetEndPoint(0);
											xYZ2 = curve.GetEndPoint(1) - endPoint5;
											if (!xYZ2.IsZeroLength())
											{
												xYZ3 = xYZ2 - xYZ2.DotProduct(viewDirection) * viewDirection;
												if (!xYZ3.IsZeroLength())
												{
													xYZ3 = xYZ3.Normalize();
													flag = true;
												}
											}
										}
									}
								}
								FamilyInstance familyInstance = zxeUVC1f9IO.Create.NewFamilyInstance(xYZ, familySymbol, zxeUVC1f9IO.ActiveView);
								((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(text3);
								if (flag)
								{
									num8 = rightDirection.AngleTo(xYZ3);
									if (rightDirection.CrossProduct(xYZ3).DotProduct(viewDirection) < 0.0)
									{
										num8 = 0.0 - num8;
									}
									if (num8 <= Math.PI / 2.0)
									{
										if (!(num8 > -Math.PI / 2.0))
										{
											num8 += Math.PI;
										}
									}
									else
									{
										num8 -= Math.PI;
									}
									if (Math.Abs(num8) > 0.001)
									{
										Line axis = Line.CreateBound(xYZ, xYZ + viewDirection);
										ElementTransformUtils.RotateElement(zxeUVC1f9IO, familyInstance.Id, axis, num8);
									}
								}
								double double_2 = num7;
								double double_3 = num7;
								JcyHzuhUhP6(familyInstance, "L1", double_);
								JcyHzuhUhP6(familyInstance, "L2", double_);
								JcyHzuhUhP6(familyInstance, "S1", double_2);
								JcyHzuhUhP6(familyInstance, "S2", double_3);
								if (IsAutoDimension)
								{
									oQSHzKZ3Ly6(rebar, familyInstance, xYZ2, viewDirection);
								}
								num++;
								goto IL_0163;
							}
							catch (Exception ex)
							{
								num3++;
								LogHelper.dJPnYzDI6v1($"Failed to place 2D family for {rebar.Id}: {ex.Message}");
								goto IL_0163;
							}
							IL_0163:
							x3IHz1wB6MJ(rebar, item);
						}
						transaction.Commit();
						YY7Hzl3snQc();
						MessageBox.Show($"Hoàn tất!\n- Đã đặt: {num}\n- Bỏ qua (sai comment): {num2}\n- Lỗi: {num3}", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}
					else
					{
						cFmHzFqirvk(list);
						YY7Hzl3snQc();
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			((Window)spsUViLhGwh).Close();
		}
	}

	private void JcyHzuhUhP6(Element element_1, string string_1, double double_12)
	{
		Parameter parameter = element_1.LookupParameter(string_1);
		if (parameter != null && !parameter.IsReadOnly)
		{
			parameter.Set(double_12);
		}
	}

	private void x3IHz1wB6MJ(Rebar rebar_0, Reference reference_0, double double_12 = 1.0, XYZ xyz_0 = null)
	{
		if (SelectedSlabTagType == null)
		{
			return;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			XYZ zero = XYZ.Zero;
			zero = ((xyz_0 != null) ? xyz_0 : ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0));
			XYZ pnt = zero;
			try
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				if (centerlineCurves.Count > 0)
				{
					XYZ endPoint = centerlineCurves[0].GetEndPoint(0);
					XYZ xYZ = (centerlineCurves[0].GetEndPoint(1) - endPoint).Normalize();
					XYZ viewDirection = zxeUVC1f9IO.ActiveView.ViewDirection;
					XYZ xYZ2 = xYZ.CrossProduct(viewDirection).Normalize();
					double num = Slab2DOffsetY;
					if (Math.Abs(double_12) > 0.1)
					{
						double num2 = DefaultYDistance + MinTagOffsetBuffer;
						if (num < num2)
						{
							num = num2;
						}
					}
					double num3 = num / 304.8 * double_12;
					pnt += xYZ2 * num3;
				}
			}
			catch
			{
			}
			IndependentTag independentTag = null;
			string value = "";
			Reference reference = null;
			if (rebar_0.LayoutRule == RebarLayoutRule.Single)
			{
				reference = new Reference(rebar_0);
			}
			else
			{
				try
				{
					dynamic subelements = ((dynamic)rebar_0).GetSubelements();
					if (subelements != null)
					{
						{
							IEnumerator enumerator = ((IEnumerable)subelements).GetEnumerator();
							try
							{
								if (enumerator.MoveNext())
								{
									dynamic current = enumerator.Current;
									reference = current.GetReference();
								}
							}
							finally
							{
								IDisposable disposable = enumerator as IDisposable;
								if (disposable != null)
								{
									disposable.Dispose();
								}
							}
						}
					}
				}
				catch
				{
				}
				if (reference == null)
				{
					reference = reference_0;
				}
			}
			if (reference == null)
			{
				reference = new Reference(rebar_0);
			}
			TagOrientation tagOrientation = TagOrientation.Horizontal;
			double num4 = 0.0;
			try
			{
				IList<Curve> centerlineCurves2 = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				if (centerlineCurves2 != null && centerlineCurves2.Count > 0)
				{
					Curve curve = null;
					double num5 = -1.0;
					foreach (Curve item in centerlineCurves2)
					{
						if (item.Length > num5)
						{
							num5 = item.Length;
							curve = item;
						}
					}
					if (curve != null)
					{
						XYZ endPoint2 = curve.GetEndPoint(0);
						XYZ xYZ3 = curve.GetEndPoint(1) - endPoint2;
						if (!xYZ3.IsZeroLength())
						{
							XYZ viewDirection2 = zxeUVC1f9IO.ActiveView.ViewDirection;
							XYZ rightDirection = zxeUVC1f9IO.ActiveView.RightDirection;
							XYZ xYZ4 = xYZ3 - xYZ3.DotProduct(viewDirection2) * viewDirection2;
							if (!xYZ4.IsZeroLength())
							{
								xYZ4 = xYZ4.Normalize();
								double num6 = rightDirection.AngleTo(xYZ4);
								if (!(rightDirection.CrossProduct(xYZ4).DotProduct(viewDirection2) >= 0.0))
								{
									num6 = 0.0 - num6;
								}
								if (num6 <= Math.PI / 2.0)
								{
									if (!(num6 > -Math.PI / 2.0))
									{
										num6 += Math.PI;
									}
								}
								else
								{
									num6 -= Math.PI;
								}
								if (Math.Abs(num6) > 0.001)
								{
									num4 = num6;
								}
								XYZ xYZ5 = xYZ4;
								if (xYZ5.DotProduct(rightDirection) >= -0.01)
								{
									if (!(Math.Abs(xYZ5.DotProduct(rightDirection)) >= 0.01))
									{
										XYZ upDirection = zxeUVC1f9IO.ActiveView.UpDirection;
										if (xYZ5.DotProduct(upDirection) < -0.01)
										{
											xYZ5 = -xYZ5;
										}
									}
								}
								else
								{
									xYZ5 = -xYZ5;
								}
								XYZ xYZ6 = xYZ5.CrossProduct(viewDirection2).Normalize();
								double num7 = TagOffsetX / 304.8;
								double num8 = TagOffsetY / 304.8;
								pnt += xYZ5 * num7;
								pnt += xYZ6 * num8;
							}
						}
					}
				}
			}
			catch
			{
			}
			try
			{
				independentTag = IndependentTag.Create(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, tagOrientation, pnt);
				if (independentTag != null && !(Math.Abs(num4) <= 0.001))
				{
					try
					{
						zxeUVC1f9IO.Regenerate();
						XYZ tagHeadPosition = independentTag.TagHeadPosition;
						XYZ viewDirection3 = zxeUVC1f9IO.ActiveView.ViewDirection;
						Line axis = Line.CreateBound(tagHeadPosition, tagHeadPosition + viewDirection3);
						ElementTransformUtils.RotateElement(zxeUVC1f9IO, independentTag.Id, axis, num4);
					}
					catch (Exception ex)
					{
						LogHelper.dJPnYzDI6v1("Tag Rotation Failed: " + ex.Message);
					}
				}
			}
			catch (Exception ex2)
			{
				value = ex2.Message;
			}
			if (independentTag == null)
			{
				LogHelper.dJPnYzDI6v1($"Tag failed for {rebar_0.Id}: {value}");
				return;
			}
			try
			{
				independentTag.ChangeTypeId(SelectedSlabTagType.Id);
			}
			catch
			{
			}
		}
		catch (Exception ex3)
		{
			LogHelper.dJPnYzDI6v1($"Simple Tag creation failed for rebar {rebar_0.Id}: {ex3.Message}");
		}
	}

	private void a18Hz7uLV8J(Rebar rebar_0)
	{
		try
		{
			(Curve, XYZ) tuple = JARHzqZRr5V(rebar_0, zxeUVC1f9IO.ActiveView);
			if (!(tuple.Item1 != null))
			{
				return;
			}
			try
			{
				rebar_0.SetUnobscuredInView(zxeUVC1f9IO.ActiveView, unobscured: false);
				rebar_0.SetPresentationMode(zxeUVC1f9IO.ActiveView, RebarPresentationMode.Middle);
			}
			catch
			{
			}
			XYZ item = tuple.Item2;
			XYZ viewDirection = zxeUVC1f9IO.ActiveView.ViewDirection;
			XYZ xYZ = item.CrossProduct(viewDirection);
			xYZ = ((!xYZ.IsZeroLength()) ? xYZ.Normalize() : zxeUVC1f9IO.ActiveView.RightDirection);
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
			XYZ xYZ2 = ((boundingBoxXYZ != null) ? ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0) : tuple.Item1.Evaluate(0.5, normalized: true));
			double num = (Math.Min(Math.Max(PositionAlongBar, 0.0), 100.0) - 50.0) / 100.0;
			XYZ endPoint = tuple.Item1.GetEndPoint(0);
			double length = (tuple.Item1.GetEndPoint(1) - endPoint).GetLength();
			XYZ xYZ3 = xYZ2 + item * (num * length);
			double num2 = OffsetFromBar / 304.8;
			XYZ xYZ4 = xYZ3 + xYZ * num2;
			double num3 = TagShiftFromDim / 304.8;
			XYZ tagHeadPosition = xYZ4 + item * num3;
			MultiReferenceAnnotationOptions multiReferenceAnnotationOptions = new MultiReferenceAnnotationOptions(SelectedAnnotationType);
			KF0HzOGmgFa(multiReferenceAnnotationOptions, new List<ElementId> { rebar_0.Id });
			multiReferenceAnnotationOptions.DimensionLineDirection = xYZ;
			multiReferenceAnnotationOptions.DimensionPlaneNormal = viewDirection;
			multiReferenceAnnotationOptions.DimensionLineOrigin = xYZ4;
			multiReferenceAnnotationOptions.TagHasLeader = false;
			multiReferenceAnnotationOptions.TagHeadPosition = tagHeadPosition;
			MultiReferenceAnnotation multiReferenceAnnotation = MultiReferenceAnnotation.Create(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id, multiReferenceAnnotationOptions);
			if (multiReferenceAnnotation != null && multiReferenceAnnotation.TagId != ElementId.InvalidElementId && zxeUVC1f9IO.GetElement(multiReferenceAnnotation.TagId) is IndependentTag independentTag)
			{
				double num4 = Math.Abs(item.DotProduct(zxeUVC1f9IO.ActiveView.UpDirection));
				double num5 = Math.Abs(item.DotProduct(zxeUVC1f9IO.ActiveView.RightDirection));
				if (num4 <= num5)
				{
					independentTag.TagOrientation = TagOrientation.Horizontal;
				}
				else
				{
					independentTag.TagOrientation = TagOrientation.Vertical;
				}
				independentTag.HasLeader = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1($"Tag creation failed for rebar {rebar_0.Id}: {ex.Message}");
		}
	}

	private void KF0HzOGmgFa(MultiReferenceAnnotationOptions multiReferenceAnnotationOptions_0, List<ElementId> list_0)
	{
		Type type = multiReferenceAnnotationOptions_0.GetType();
		MethodInfo method = type.GetMethod("SetElementsToDimension");
		if (!(method != null))
		{
			PropertyInfo property = type.GetProperty("ElementsToTag");
			if (property != null)
			{
				try
				{
					property.SetValue(multiReferenceAnnotationOptions_0, list_0);
					return;
				}
				catch
				{
					return;
				}
			}
			MethodInfo method2 = type.GetMethod("SetElements");
			if (method2 != null)
			{
				method2.Invoke(multiReferenceAnnotationOptions_0, new object[1] { list_0 });
			}
		}
		else
		{
			method.Invoke(multiReferenceAnnotationOptions_0, new object[1] { list_0 });
		}
	}

	private (Curve, XYZ) JARHzqZRr5V(Rebar rebar_0, View view_0)
	{
		try
		{
			XYZ viewDirection = view_0.ViewDirection;
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			Curve item = null;
			XYZ item2 = XYZ.Zero;
			double num = -1.0;
			foreach (Curve item3 in centerlineCurves)
			{
				XYZ xYZ = item3.GetEndPoint(1) - item3.GetEndPoint(0);
				XYZ xYZ2 = xYZ - xYZ.DotProduct(viewDirection) * viewDirection;
				double length = xYZ2.GetLength();
				if (length > num)
				{
					num = length;
					item2 = xYZ2.Normalize();
					item = item3;
				}
			}
			return (item, item2);
		}
		catch
		{
			return (null, XYZ.Zero);
		}
	}

	private List<Line> dZAHzgbo0bs(FamilyInstance familyInstance_0)
	{
		List<Line> list = new List<Line>();
		try
		{
			Options options = new Options();
			options.ComputeReferences = true;
			options.View = zxeUVC1f9IO.ActiveView;
			options.IncludeNonVisibleObjects = true;
			GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
			if (geometryElement == null)
			{
				return list;
			}
			TXJHzaDyEm9(geometryElement, list, Transform.Identity);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Error getting geometric lines: " + ex.Message);
		}
		return list;
	}

	private void TXJHzaDyEm9(GeometryElement geometryElement_0, List<Line> list_0, Transform transform_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Curve { Length: >0.1 } curve))
			{
				if (item is GeometryInstance geometryInstance)
				{
					Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
					TXJHzaDyEm9(geometryInstance.GetSymbolGeometry(), list_0, transform_1);
				}
			}
			else if (curve is Line line)
			{
				list_0.Add(line.CreateTransformed(transform_0) as Line);
			}
		}
	}

	private void oQSHzKZ3Ly6(Rebar rebar_0, FamilyInstance familyInstance_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (!IsAutoDimension || SelectedDimensionType == null || familyInstance_0 == null)
		{
			return;
		}
		try
		{
			XYZ xYZ = XYZ.Zero;
			if (familyInstance_0.Location is LocationPoint locationPoint)
			{
				xYZ = locationPoint.Point;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
				if (xYZ.IsZeroLength() || xYZ.DistanceTo(xYZ2) > 20.0)
				{
					LogHelper.Log($"[DEBUG_DIM] Logical Origin {xYZ} (BBox {xYZ2}) seems suspicious.");
				}
			}
			XYZ xYZ3 = XYZ.Zero;
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
			if (boundingBoxXYZ2 != null)
			{
				xYZ3 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
			}
			bool flag = false;
			if (xYZ.IsZeroLength() && !xYZ3.IsZeroLength())
			{
				LogHelper.Log($"[DEBUG_DIM] Origin is Zero. Assuming Local Coords. Teleporting to Rebar Center: {xYZ3}");
				xYZ = xYZ3;
				flag = true;
			}
			XYZ basisX = familyInstance_0.GetTransform().BasisX;
			List<Line> list = dZAHzgbo0bs(familyInstance_0);
			LogHelper.Log($"[DEBUG_DIM] Found {list.Count} Visual Lines in 2D Symbol {familyInstance_0.Id}. Processing Loop...");
			if (flag && list.Count > 0)
			{
				List<Line> list2 = new List<Line>();
				Transform transform = Transform.CreateTranslation(xYZ3);
				foreach (Line item3 in list)
				{
					list2.Add(item3.CreateTransformed(transform) as Line);
				}
				list = list2;
				LogHelper.Log($"[DEBUG_DIM] Teleported {list.Count} lines from Origin to Rebar Center.");
			}
			if (list.Count == 0)
			{
				list.Add(Line.CreateUnbound(xYZ, basisX));
			}
			double num = 0.0;
			double num2 = 0.0;
			Parameter parameter = familyInstance_0.LookupParameter("S1");
			if (parameter == null)
			{
				parameter = familyInstance_0.Symbol.LookupParameter("S1");
			}
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				num = parameter.AsDouble();
			}
			Parameter parameter2 = familyInstance_0.LookupParameter("S2");
			if (parameter2 == null)
			{
				parameter2 = familyInstance_0.Symbol.LookupParameter("S2");
			}
			if (parameter2 != null && parameter2.StorageType == StorageType.Double)
			{
				num2 = parameter2.AsDouble();
			}
			LogHelper.Log($"[DEBUG_DIM] Retrieved S1: {num}, S2: {num2}. (Param Objects found: {parameter != null}/{parameter2 != null})");
			XYZ xYZ4 = xYZ;
			BoundingBoxXYZ boundingBoxXYZ3 = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
			if (boundingBoxXYZ3 != null)
			{
				xYZ4 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
			}
			XYZ xYZ5 = XYZ.Zero;
			bool flag2 = false;
			List<(Line, double, XYZ)> list3 = new List<(Line, double, XYZ)>();
			foreach (Line item4 in list)
			{
				if (Math.Abs((item4.GetEndPoint(1) - item4.GetEndPoint(0)).Normalize().DotProduct(basisX)) > 0.95)
				{
					XYZ xYZ6 = (item4.GetEndPoint(0) + item4.GetEndPoint(1)) / 2.0 - xYZ;
					XYZ xYZ7 = basisX.CrossProduct(xyz_1).Normalize();
					if (xYZ7.IsZeroLength())
					{
						xYZ7 = new XYZ(0.0, 1.0, 0.0);
					}
					double num3 = xYZ6.DotProduct(xYZ7);
					XYZ item = xYZ7 * num3;
					list3.Add((item4, Math.Abs(num3), item));
				}
			}
			if (list3.Count > 0)
			{
				List<IGrouping<double, (Line, double, XYZ)>> list4 = list3.GroupBy(((Line Line, double Offset, XYZ Center) x) => Math.Round(x.Offset, 3)).ToList();
				foreach (IGrouping<double, (Line, double, XYZ)> item5 in list4)
				{
					LogHelper.Log($"[DEBUG_DIM] Candidate Group: Offset {item5.Key}ft, Count {item5.Count()}, AvgCenter {item5.First().Item3}");
				}
				IGrouping<double, (Line, double, XYZ)> grouping = list4.OrderByDescending((IGrouping<double, (Line Line, double Offset, XYZ Center)> g) => g.Key).First();
				xYZ5 = grouping.First().Item3;
				flag2 = true;
				LogHelper.Log($"[DEBUG_DIM] Visual Alignment Selected: Offset {grouping.Key}ft. Vector: {xYZ5}");
			}
			double num4 = num + num2;
			if (num4 <= 0.01)
			{
				if (flag2)
				{
					IGrouping<double, (Line, double, XYZ)> grouping2 = list3.GroupBy(((Line Line, double Offset, XYZ Center) x) => Math.Round(x.Offset, 3)).OrderBy((IGrouping<double, (Line Line, double Offset, XYZ Center)> g) => g.Key).First();
					list = grouping2.Select(((Line Line, double Offset, XYZ Center) x) => x.Line).ToList();
					LogHelper.Log($"[DEBUG_DIM] Fallback to Visual Lines: Selected {list.Count} lines at Offset {grouping2.Key}ft.");
				}
			}
			else
			{
				double num5 = (num2 - num) / 2.0;
				XYZ xYZ8 = xYZ + basisX * num5;
				if (flag2 && xYZ5.GetLength() > 0.01)
				{
					xYZ8 += xYZ5;
					LogHelper.Log($"[DEBUG_DIM] Applied Visual Offset to Center: {xYZ8}");
				}
				XYZ xYZ9 = xYZ8 - basisX * (num4 / 2.0);
				XYZ xYZ10 = xYZ8 + basisX * (num4 / 2.0);
				if (xYZ9.DistanceTo(xYZ10) > 0.01)
				{
					Line item2 = Line.CreateBound(xYZ9, xYZ10);
					list = new List<Line> { item2 };
				}
			}
			int num6 = 0;
			foreach (Line item6 in list)
			{
				num6++;
				XYZ endPoint = item6.GetEndPoint(0);
				XYZ endPoint2 = item6.GetEndPoint(1);
				XYZ xYZ11 = (endPoint + endPoint2) / 2.0;
				XYZ xYZ12 = (endPoint2 - endPoint).Normalize();
				if (item6.Length < 0.5)
				{
					continue;
				}
				LogHelper.Log($"[DEBUG_DIM] Processing Line #{num6}: Len={item6.Length} Center={xYZ11}");
				XYZ TxJZyZc73xm = xYZ11;
				XYZ XDiZy3BPDYK = xYZ12;
				XYZ xYZ13 = xYZ4 - basisX * num;
				XYZ xYZ14 = xYZ4 + basisX * num2;
				Line NNhZyPp0Ujb = Line.CreateBound(xYZ13, xYZ14);
				XYZ xYZ15 = new XYZ(Math.Min(xYZ13.X, xYZ14.X), Math.Min(xYZ13.Y, xYZ14.Y), Math.Min(xYZ13.Z, xYZ14.Z));
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(maximumPoint: new XYZ(Math.Max(xYZ13.X, xYZ14.X), Math.Max(xYZ13.Y, xYZ14.Y), Math.Max(xYZ13.Z, xYZ14.Z)) + new XYZ(1.0, 1.0, 1.0), minimumPoint: xYZ15 - new XYZ(1.0, 1.0, 1.0)));
				IList<Element> list5 = new FilteredElementCollector(zxeUVC1f9IO).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter).WhereElementIsNotElementType()
					.ToElements();
				List<(Reference, double, int)> list6 = new List<(Reference, double, int)>();
				double num7 = (num2 - num) / 2.0;
				double num8 = CGfUVnBZnFg(xYZ4 + basisX * num7);
				Reference reference = yMnHzoId0NM(familyInstance_0, FamilyInstanceReferenceType.Left);
				Reference reference2 = yMnHzoId0NM(familyInstance_0, FamilyInstanceReferenceType.Right);
				if (reference != null)
				{
					list6.Add((reference, num8 - num4 / 2.0, 1));
				}
				if (reference2 != null)
				{
					list6.Add((reference2, num8 + num4 / 2.0, 1));
				}
				double val = CGfUVnBZnFg(endPoint);
				double val2 = CGfUVnBZnFg(endPoint2);
				double num9 = Math.Min(val, val2);
				double num10 = Math.Max(val, val2);
				foreach (Element item7 in list5)
				{
					if (!CCuHzAA8U9h(item7, NNhZyPp0Ujb, out var reference_, out var reference_2))
					{
						continue;
					}
					List<(Reference, double, double)> MLLZyRmPvHw = new List<(Reference, double, double)>();
					RGuUVsxLv6g(reference_);
					RGuUVsxLv6g(reference_2);
					if (MLLZyRmPvHw.Count <= 0)
					{
						continue;
					}
					bool flag3 = false;
					if (MLLZyRmPvHw.Count >= 2)
					{
						double num11 = MLLZyRmPvHw.Min(((Reference Ref, double Pos, double DistToCenter) x) => x.Pos);
						double num12 = MLLZyRmPvHw.Max(((Reference Ref, double Pos, double DistToCenter) x) => x.Pos);
						if (!(num9 >= num11 + 0.05) && num10 > num12 - 0.05)
						{
							flag3 = true;
							LogHelper.Log("[DEBUG_DIM] Hat Bar Logic: Visual Line passes through Beam. Keeping Beam Width.");
						}
					}
					if (flag3)
					{
						foreach (var item8 in MLLZyRmPvHw)
						{
							list6.Add((item8.Item1, item8.Item2, 10));
						}
					}
					else
					{
						(Reference, double, double) tuple = MLLZyRmPvHw.OrderBy(((Reference Ref, double Pos, double DistToCenter) x) => x.DistToCenter).First();
						list6.Add((tuple.Item1, tuple.Item2, 10));
					}
					void RGuUVsxLv6g(Reference reference3)
					{
						if (reference3 != null && zxeUVC1f9IO.GetElement(reference3).GetGeometryObjectFromReference(reference3) is Face face && face.Intersect(NNhZyPp0Ujb, out var results) == SetComparisonResult.Overlap && results != null && !results.IsEmpty)
						{
							double num22 = CGfUVnBZnFg(results.get_Item(0).XYZPoint);
							MLLZyRmPvHw.Add((reference3, num22, Math.Abs(num22)));
						}
					}
				}
				try
				{
					if (list6.Count == 0)
					{
						continue;
					}
					list6 = list6.OrderBy(((Reference Ref, double Pos, int Priority) x) => x.Pos).ToList();
					List<(Reference, double, int)> list7 = new List<(Reference, double, int)>();
					if (list6.Count > 0)
					{
						list7.Add(list6[0]);
						for (int num13 = 1; num13 < list6.Count; num13++)
						{
							if (list6[num13].Item1 == null)
							{
								continue;
							}
							(Reference, double, int) tuple2 = list7[list7.Count - 1];
							if (Math.Abs(list6[num13].Item2 - tuple2.Item2) <= 0.01)
							{
								if (list6[num13].Item3 > tuple2.Item3)
								{
									list7[list7.Count - 1] = list6[num13];
								}
							}
							else
							{
								list7.Add(list6[num13]);
							}
						}
					}
					list6 = list7;
					double num14 = 75.0 / 254.0;
					bool flag4 = true;
					int num15 = 0;
					while (flag4 && num15 < 20 && list6.Count > 1)
					{
						flag4 = false;
						num15++;
						for (int num16 = 0; num16 < list6.Count - 1; num16++)
						{
							double num17 = list6[num16 + 1].Item2 - list6[num16].Item2;
							if (!(num17 >= num14))
							{
								(Reference, double, int) tuple3 = list6[num16];
								(Reference, double, int) tuple4 = list6[num16 + 1];
								int num18 = -1;
								if (tuple3.Item3 < tuple4.Item3)
								{
									num18 = num16;
								}
								else if (tuple3.Item3 > tuple4.Item3)
								{
									num18 = num16 + 1;
								}
								else
								{
									num18 = ((tuple3.Item3 == 10) ? (num16 + 1) : (num16 + 1));
								}
								if (num18 != -1)
								{
									LogHelper.Log($"[DEBUG_DIM] Removing Ref at {list6[num18].Item2:F3} (Priority {list6[num18].Item3}) to fix small gap {num17 * 304.8:F0}mm");
									list6.RemoveAt(num18);
									flag4 = true;
									break;
								}
							}
						}
					}
					ReferenceArray referenceArray = new ReferenceArray();
					if (list6.Count > 0)
					{
						referenceArray.Append(list6[0].Item1);
						for (int num19 = 1; num19 < list6.Count - 1; num19++)
						{
							referenceArray.Append(list6[num19].Item1);
						}
						if (list6.Count > 1)
						{
							referenceArray.Append(list6[list6.Count - 1].Item1);
						}
					}
					if (referenceArray.Size <= 1)
					{
						continue;
					}
					if (SelectedDimensionType != null)
					{
						XYZ xYZ16 = XDiZy3BPDYK.CrossProduct(xyz_1);
						if (xYZ16.IsZeroLength())
						{
							xYZ16 = new XYZ(1.0, 0.0, 0.0);
						}
						xYZ16 = xYZ16.Normalize();
						if (Math.Abs(DimOffsetFromCenter) > 0.001)
						{
							double num20 = DimOffsetFromCenter / 304.8;
							TxJZyZc73xm += xYZ16 * num20;
						}
						if (zxeUVC1f9IO.ActiveView.SketchPlane != null)
						{
							Plane plane = zxeUVC1f9IO.ActiveView.SketchPlane.GetPlane();
							double num21 = (TxJZyZc73xm - plane.Origin).DotProduct(plane.Normal);
							TxJZyZc73xm -= num21 * plane.Normal;
						}
						Line line = Line.CreateUnbound(TxJZyZc73xm, XDiZy3BPDYK);
						try
						{
							zxeUVC1f9IO.Create.NewDimension(zxeUVC1f9IO.ActiveView, line, referenceArray, SelectedDimensionType);
							LogHelper.Log($"[DEBUG_DIM] SUCCESS: Dim Created at {TxJZyZc73xm} with {referenceArray.Size} refs");
						}
						catch (Exception ex)
						{
							LogHelper.dJPnYzDI6v1("Dim Creation Failed: " + ex.Message);
						}
					}
					else
					{
						LogHelper.dJPnYzDI6v1("SelectedDimensionType is NULL.");
					}
				}
				catch (Exception value)
				{
					LogHelper.dJPnYzDI6v1($"[FILTER_ERROR] Error in logic: {value}");
				}
				double CGfUVnBZnFg(XYZ xYZ17)
				{
					return XDiZy3BPDYK.DotProduct(xYZ17 - TxJZyZc73xm);
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1($"Auto-Dim failed for 2D Family {familyInstance_0.Id}: {ex2.Message}");
		}
	}

	private Line c7DHzEsBJGJ(FamilyInstance familyInstance_0)
	{
		try
		{
			Options options = new Options();
			options.ComputeReferences = true;
			options.View = zxeUVC1f9IO.ActiveView;
			options.IncludeNonVisibleObjects = true;
			GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			Line line_ = null;
			double double_ = -1.0;
			JKLHz4lBPl1(geometryElement, ref line_, ref double_);
			return line_;
		}
		catch
		{
			return null;
		}
	}

	private void JKLHz4lBPl1(GeometryElement geometryElement_0, ref Line line_0, ref double double_12)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Line line)
			{
				if (line.Length > double_12)
				{
					double_12 = line.Length;
					line_0 = line;
				}
			}
			else if (item is GeometryInstance geometryInstance)
			{
				JKLHz4lBPl1(geometryInstance.GetInstanceGeometry(), ref line_0, ref double_12);
			}
		}
	}

	private Reference yMnHzoId0NM(FamilyInstance familyInstance_0, FamilyInstanceReferenceType familyInstanceReferenceType_0)
	{
		try
		{
			IList<Reference> references = familyInstance_0.GetReferences(familyInstanceReferenceType_0);
			if (references != null && references.Count > 0)
			{
				LogHelper.Log($"Found FamRef {familyInstanceReferenceType_0}: {references[0].ConvertToStableRepresentation(zxeUVC1f9IO)}");
				return references[0];
			}
		}
		catch
		{
		}
		return null;
	}

	private bool SY5HzkCGiNr(FamilyInstance familyInstance_0, XYZ xyz_0, out Reference reference_0, out Reference reference_1)
	{
		reference_0 = null;
		reference_1 = null;
		try
		{
			reference_0 = familyInstance_0.GetReferences(FamilyInstanceReferenceType.Left)?.FirstOrDefault();
			reference_1 = familyInstance_0.GetReferences(FamilyInstanceReferenceType.Right)?.FirstOrDefault();
			if (reference_0 != null && reference_1 != null)
			{
				LogHelper.Log("Got standard Left/Right references.");
				return true;
			}
		}
		catch
		{
		}
		string[] array = new string[5] { "Left Edge Reference", "Left", "L", "Start", "Trai" };
		string[] array2 = new string[5] { "Right Edge Reference", "Right", "R", "End", "Phai" };
		try
		{
			string[] array3 = array;
			foreach (string text in array3)
			{
				Reference referenceByName = familyInstance_0.GetReferenceByName(text);
				if (referenceByName != null)
				{
					reference_0 = referenceByName;
					LogHelper.Log("Found Left Ref by Name: " + text);
					break;
				}
			}
			array3 = array2;
			foreach (string text2 in array3)
			{
				Reference referenceByName2 = familyInstance_0.GetReferenceByName(text2);
				if (referenceByName2 != null)
				{
					reference_1 = referenceByName2;
					LogHelper.Log("Found Right Ref by Name: " + text2);
					break;
				}
			}
			if (reference_0 != null && reference_1 != null)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("Name Search Error: " + ex.Message);
		}
		LogHelper.Log("Standard/Name Refs failed. Searching Geometry Lines...");
		Options options = new Options();
		options.ComputeReferences = true;
		options.View = zxeUVC1f9IO.ActiveView;
		GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
		if (!(geometryElement == null))
		{
			List<Reference> list = new List<Reference>();
			List<double> list2 = new List<double>();
			Reference reference = null;
			Reference reference2 = null;
			double num = -1.0;
			XYZ point = (familyInstance_0.Location as LocationPoint).Point;
			foreach (GeometryObject item2 in geometryElement)
			{
				if (!(item2 is Line { Reference: not null } line))
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				double length = line.Length;
				double value = xYZ.DotProduct(xyz_0);
				if (Math.Abs(value) >= 0.1)
				{
					if (Math.Abs(value) > 0.9 && length > num)
					{
						try
						{
							reference = line.GetEndPointReference(0);
							reference2 = line.GetEndPointReference(1);
							num = length;
						}
						catch
						{
						}
					}
				}
				else
				{
					list.Add(line.Reference);
					double item = ((endPoint + endPoint2) / 2.0 - point).DotProduct(xyz_0);
					list2.Add(item);
				}
			}
			if (list.Count >= 2)
			{
				double num2 = double.MaxValue;
				double num3 = double.MinValue;
				int num4 = -1;
				int num5 = -1;
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2[j] < num2)
					{
						num2 = list2[j];
						num4 = j;
					}
					if (list2[j] > num3)
					{
						num3 = list2[j];
						num5 = j;
					}
				}
				if (num4 != -1 && num5 != -1 && num4 != num5)
				{
					reference_0 = list[num4];
					reference_1 = list[num5];
					LogHelper.Log($"Found Geometry Lines (Hooks): Min={num2}, Max={num3}");
					return true;
				}
			}
			if (reference == null || reference2 == null)
			{
				LogHelper.Log($"Geometry Search failed. Found {list.Count} perpendicular lines. Main Line found: {reference != null}");
				if (list.Count >= 2)
				{
					double num6 = double.MaxValue;
					double num7 = double.MinValue;
					int num8 = -1;
					int num9 = -1;
					for (int k = 0; k < list2.Count; k++)
					{
						if (list2[k] < num6)
						{
							num6 = list2[k];
							num8 = k;
						}
						if (list2[k] > num7)
						{
							num7 = list2[k];
							num9 = k;
						}
					}
					if (num8 != -1 && num9 != -1 && num8 != num9)
					{
						reference_0 = list[num8];
						reference_1 = list[num9];
						LogHelper.Log($"Found Geometry Lines: Min={num6}, Max={num7}");
						return true;
					}
				}
				LogHelper.Log($"Geometry Search failed. Found {list.Count} perpendicular lines.");
				return false;
			}
			reference_0 = reference;
			reference_1 = reference2;
			LogHelper.Log($"Found Geometry Main Line Ends. Len={num}");
			return true;
		}
		LogHelper.Log("Geometry is null.");
		return false;
	}

	private bool CCuHzAA8U9h(Element element_1, Curve curve_0, out Reference reference_0, out Reference reference_1)
	{
		reference_0 = null;
		reference_1 = null;
		Options options = new Options();
		options.ComputeReferences = true;
		options.DetailLevel = ViewDetailLevel.Fine;
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (!(geometryElement == null))
		{
			Solid solid = null;
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid { Volume: >0.0 } solid2))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
					{
						if (item2 is Solid { Volume: not (<=0.0) } solid3)
						{
							solid = solid3;
							break;
						}
					}
					continue;
				}
				solid = solid2;
				break;
			}
			if (solid == null)
			{
				return false;
			}
			XYZ endPoint = curve_0.GetEndPoint(0);
			XYZ source = (curve_0.GetEndPoint(1) - endPoint).Normalize();
			List<Reference> list = new List<Reference>();
			foreach (Face face in solid.Faces)
			{
				if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.DotProduct(source)) > 0.9)
				{
					list.Add(face.Reference);
				}
			}
			if (list.Count < 2)
			{
				return false;
			}
			reference_0 = list[0];
			reference_1 = list[1];
			return true;
		}
		return false;
	}

	private void cFmHzFqirvk(IList<Reference> ilist_0)
	{
		if (SelectedSlab2LayerFamily != null)
		{
			try
			{
				if (!SelectedSlab2LayerFamily.IsActive)
				{
					using Transaction transaction = new Transaction(zxeUVC1f9IO, "Activate Family");
					transaction.Start();
					SelectedSlab2LayerFamily.Activate();
					transaction.Commit();
				}
				List<Rebar> list = (from reference_0 in ilist_0
					select zxeUVC1f9IO.GetElement(reference_0) as Rebar into x
					where x != null
					select x).ToList();
				List<List<Rebar>> list2 = new List<List<Rebar>>();
				foreach (Rebar item in list)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(zxeUVC1f9IO.ActiveView);
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
						XYZ source = new XYZ(xYZ.X, xYZ.Y, 0.0);
						bool flag = false;
						foreach (List<Rebar> item2 in list2)
						{
							BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2.First()).get_BoundingBox(zxeUVC1f9IO.ActiveView);
							XYZ xYZ2 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
							if (!(new XYZ(xYZ2.X, xYZ2.Y, 0.0).DistanceTo(source) >= 0.5))
							{
								item2.Add(item);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list2.Add(new List<Rebar> { item });
						}
					}
				}
				using Transaction transaction2 = new Transaction(zxeUVC1f9IO, "HT: Place 2-Layer Slab Tag");
				transaction2.Start();
				foreach (List<Rebar> item3 in list2)
				{
					Rebar rebar = null;
					Rebar rebar2 = null;
					if (item3.Count != 1)
					{
						List<Rebar> source2 = item3.OrderBy((Rebar rebar_0) => nyAHzYaijQA(rebar_0)).ToList();
						rebar2 = source2.First();
						rebar = source2.Last();
					}
					else
					{
						Rebar rebar3 = item3[0];
						if (rebar3.IsRebarShapeDriven() && rebar3.LayoutRule == RebarLayoutRule.Single)
						{
							continue;
						}
						rebar2 = rebar3;
					}
					Rebar rebar4 = rebar ?? rebar2;
					BoundingBoxXYZ boundingBoxXYZ3 = ((Element)rebar4).get_BoundingBox(zxeUVC1f9IO.ActiveView);
					XYZ xYZ3 = (boundingBoxXYZ3.Min + boundingBoxXYZ3.Max) / 2.0;
					XYZ xYZ4 = a1eHzdVZVnr(rebar4);
					double num = 0.0;
					if (!xYZ4.IsZeroLength())
					{
						num = xYZ4.AngleTo(XYZ.BasisX);
						num = Math.Atan2(xYZ4.Y, xYZ4.X);
					}
					double num2 = M7ZHzpJOCwD(rebar4);
					double num3 = h2EHztVv5tY(rebar4);
					double double_ = Math.Max(num2 / 2.0, 125.0 / 762.0);
					double double_2 = Math.Max(num2 / 2.0, 125.0 / 762.0);
					double double_3 = Math.Max(num3 / 2.0, 125.0 / 762.0);
					double double_4 = Math.Max(num3 / 2.0, 125.0 / 762.0);
					double double_5 = DefaultYDistance / 304.8;
					if (rebar == null)
					{
					}
					double double_6 = D01HzzmxJ8F(rebar4, 0);
					double double_7 = D01HzzmxJ8F(rebar4, 1);
					XYZ xYZ5 = xYZ3;
					if (rebar != null && rebar2 != null)
					{
						BoundingBoxXYZ boundingBoxXYZ4 = ((Element)rebar).get_BoundingBox(zxeUVC1f9IO.ActiveView);
						BoundingBoxXYZ boundingBoxXYZ5 = ((Element)rebar2).get_BoundingBox(zxeUVC1f9IO.ActiveView);
						XYZ xYZ6 = (boundingBoxXYZ4.Min + boundingBoxXYZ4.Max) / 2.0;
						XYZ xYZ7 = (boundingBoxXYZ5.Min + boundingBoxXYZ5.Max) / 2.0;
						xYZ5 = (xYZ6 + xYZ7) / 2.0;
					}
					XYZ vec = new XYZ(Slab2DOffsetX / 304.8, Slab2DOffsetY / 304.8, 0.0);
					vec = Transform.CreateRotationAtPoint(XYZ.BasisZ, num, XYZ.Zero).OfVector(vec);
					XYZ xYZ8 = xYZ5 + vec;
					string text = rebar4.Id.ToString();
					ElementId id = rebar4.Id;
					foreach (IndependentTag item4 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
					{
						try
						{
							if (item4.GetTaggedLocalElementIds().Contains(id))
							{
								zxeUVC1f9IO.Delete(item4.Id);
							}
						}
						catch
						{
						}
					}
					if (rebar != null && rebar.Id != id)
					{
						foreach (IndependentTag item5 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
						{
							try
							{
								if (item5.GetTaggedLocalElementIds().Contains(rebar.Id))
								{
									zxeUVC1f9IO.Delete(item5.Id);
								}
							}
							catch
							{
							}
						}
					}
					if (rebar2 != null && rebar2.Id != id && (rebar == null || rebar2.Id != rebar.Id))
					{
						foreach (IndependentTag item6 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
						{
							try
							{
								if (item6.GetTaggedLocalElementIds().Contains(rebar2.Id))
								{
									zxeUVC1f9IO.Delete(item6.Id);
								}
							}
							catch
							{
							}
						}
					}
					IList<Element> list3 = new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType().ToElements();
					List<ElementId> sI6ZyD9aD3k = new List<ElementId>();
					foreach (Element item7 in list3)
					{
						Parameter parameter = item7.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter != null && parameter.AsString() == text)
						{
							sI6ZyD9aD3k.Add(item7.Id);
						}
					}
					if (sI6ZyD9aD3k.Count > 0)
					{
						foreach (IndependentTag item8 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
						{
							try
							{
								if (item8.GetTaggedLocalElementIds().Any((ElementId item) => sI6ZyD9aD3k.Contains(item)))
								{
									zxeUVC1f9IO.Delete(item8.Id);
								}
							}
							catch
							{
							}
						}
						foreach (Dimension item9 in new FilteredElementCollector(zxeUVC1f9IO, zxeUVC1f9IO.ActiveView.Id).OfClass(typeof(Dimension)).Cast<Dimension>().ToList())
						{
							try
							{
								ReferenceArray references = item9.References;
								if (references != null)
								{
									foreach (Reference item10 in references)
									{
										if (sI6ZyD9aD3k.Contains(item10.ElementId))
										{
											zxeUVC1f9IO.Delete(item9.Id);
											break;
										}
									}
								}
							}
							catch
							{
							}
						}
						foreach (ElementId item11 in sI6ZyD9aD3k)
						{
							try
							{
								zxeUVC1f9IO.Delete(item11);
							}
							catch
							{
							}
						}
					}
					FamilyInstance familyInstance = zxeUVC1f9IO.Create.NewFamilyInstance(xYZ8, SelectedSlab2LayerFamily, zxeUVC1f9IO.ActiveView);
					if (!(Math.Abs(num) <= 0.001))
					{
						Line axis = Line.CreateBound(xYZ8, xYZ8 + XYZ.BasisZ);
						ElementTransformUtils.RotateElement(zxeUVC1f9IO, familyInstance.Id, axis, num);
					}
					JcyHzuhUhP6(familyInstance, "L1", double_);
					JcyHzuhUhP6(familyInstance, "L2", double_2);
					JcyHzuhUhP6(familyInstance, "S1", double_3);
					JcyHzuhUhP6(familyInstance, "S2", double_4);
					JcyHzuhUhP6(familyInstance, "Dai_MocThep_Trai", double_6);
					JcyHzuhUhP6(familyInstance, "Dai_MocThep_Phai", double_7);
					JcyHzuhUhP6(familyInstance, "y", double_5);
					string value = rebar4.Id.ToString();
					((Element)familyInstance).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS).Set(value);
					if (IsAutoTag)
					{
						if (rebar != null)
						{
							x3IHz1wB6MJ(rebar, new Reference(rebar), 1.0, xYZ5);
						}
						if (rebar2 != null && rebar2.Id != rebar?.Id)
						{
							x3IHz1wB6MJ(rebar2, new Reference(rebar2), -1.0, xYZ5);
						}
					}
				}
				transaction2.Commit();
				return;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1($"Lỗi 2-Layer Slab: {ex}");
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
				return;
			}
		}
		MessageBox.Show(Strings.Common_Msg_NotSelectedFamily2Layer, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
	}

	private double nyAHzYaijQA(Rebar rebar_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(zxeUVC1f9IO.ActiveView);
		return (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0;
	}

	private XYZ a1eHzdVZVnr(Rebar rebar_0)
	{
		if (rebar_0.IsRebarShapeDriven())
		{
			foreach (Curve item in rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves())
			{
				if (!(item.Length <= 1.0))
				{
					return (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize();
				}
			}
		}
		return XYZ.BasisX;
	}

	private double M7ZHzpJOCwD(Rebar rebar_0)
	{
		double num = 0.0;
		if (rebar_0.IsRebarShapeDriven())
		{
			foreach (Curve item in rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves())
			{
				IList<XYZ> list = item.Tessellate();
				for (int i = 0; i < list.Count - 1; i++)
				{
					XYZ xYZ = new XYZ(list[i].X, list[i].Y, 0.0);
					XYZ source = new XYZ(list[i + 1].X, list[i + 1].Y, 0.0);
					num += xYZ.DistanceTo(source);
				}
			}
		}
		return num;
	}

	private double h2EHztVv5tY(Rebar rebar_0)
	{
		if (rebar_0.IsRebarShapeDriven())
		{
			if (rebar_0.LayoutRule != RebarLayoutRule.Single)
			{
				return rebar_0.GetShapeDrivenAccessor().ArrayLength;
			}
			return 0.0;
		}
		return 0.0;
	}

	private double D01HzzmxJ8F(Rebar rebar_0, int int_0)
	{
		rebar_0.GetTypeId();
		_ = ((int_0 == 0) ? rebar_0.GetHookTypeId(0) : rebar_0.GetHookTypeId(1)) != ElementId.InvalidElementId;
		return DefaultHookLength / 304.8;
	}

	[CompilerGenerated]
	private Element WHJUVVAYGx0(Reference reference_0)
	{
		return zxeUVC1f9IO.GetElement(reference_0.ElementId);
	}

	[CompilerGenerated]
	private Rebar G43UVH8v2dF(Reference reference_0)
	{
		return zxeUVC1f9IO.GetElement(reference_0) as Rebar;
	}

	[CompilerGenerated]
	private double UekUVUaS9NX(Rebar rebar_0)
	{
		return nyAHzYaijQA(rebar_0);
	}

	internal static bool jD7wRewcyuXstL0oUU9a()
	{
		return mLAJrswcIbIrCQce8XYY == null;
	}
}
