using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class MbCtMongCocViewModel : ObservableObject
{
	private UIDocument EKdi7wbdJRj;

	private Document xuEi7QbTCmf;

	private MbCtMongCocSettings tKJi76LnVW5;

	private readonly MbCtMongCocHandler caEi7rmWJUi;

	private readonly ExternalEvent Hbmi7XlYyfj;

	[CompilerGenerated]
	private Action TOCi70a1nEO;

	[CompilerGenerated]
	private ICommand pV2i72YZWci;

	[CompilerGenerated]
	private ICommand I7gi7fpkJHB;

	[CompilerGenerated]
	private ICommand Poui7IBqvEE;

	[CompilerGenerated]
	private ICommand INVi7yEYjIK;

	[CompilerGenerated]
	private ICommand JO5i7SryUQS;

	[CompilerGenerated]
	private ICommand tgDi7W35jph;

	[CompilerGenerated]
	private ICommand wb3i78ejfpD;

	[CompilerGenerated]
	private ICommand UXLi75lutKR;

	[CompilerGenerated]
	private ICommand Giei7uJuVfk;

	[CompilerGenerated]
	private ICommand ptri71Dl3gA;

	[CompilerGenerated]
	private ICommand slfi77wwlIY;

	[CompilerGenerated]
	private ICommand DpPi7OqU6Ew;

	[CompilerGenerated]
	private ICommand niAi7qIOA6l;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> GLci7g2VnXl;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> xafi7a3AE9H;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> TV1i7KTZHAU;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> M5xi7EmYC5m;

	[CompilerGenerated]
	private ObservableCollection<string> a2ai74Q1fdN = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> r6wi7oFKeXP = new ObservableCollection<string>();

	private ElementDisplayItem<ViewFamilyType> ixIi7kLiR9e;

	[CompilerGenerated]
	private ObservableCollection<string> bvqi7AiK5Fn = new ObservableCollection<string>();

	private string MxBi7F5TKgp;

	private bool tkBi7YNK6eS;

	[CompilerGenerated]
	private Action<MbCtPreviewModel> gxii7drcy9K;

	private ElementDisplayItem<DimensionType> fYAi7pJKqwm;

	private ElementDisplayItem<FamilySymbol> TGpi7toOu1s;

	private ElementDisplayItem<FamilySymbol> vori7zn9S8K;

	private ElementDisplayItem<FamilySymbol> vpciOVtSVGZ;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<Element>> hxUiOnW1h3Q;

	private ElementDisplayItem<Element> q77iOsUV7am;

	[CompilerGenerated]
	private ObservableCollection<string> pHbiOHUo0eh;

	[CompilerGenerated]
	private ObservableCollection<string> CYtiOUF7Dlw = new ObservableCollection<string>();

	private bool mEhiOLjouoE;

	private string vljiOCRfML6;

	private string gpqiOijMOQ5 = "Default";

	private string UJPiOe2js16;

	private static object Odi3lLQUQ961KM9VRH3U;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return TOCi70a1nEO;
		}
		[CompilerGenerated]
		set
		{
			TOCi70a1nEO = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return pV2i72YZWci;
		}
		[CompilerGenerated]
		private set
		{
			pV2i72YZWci = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return I7gi7fpkJHB;
		}
		[CompilerGenerated]
		private set
		{
			I7gi7fpkJHB = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return Poui7IBqvEE;
		}
		[CompilerGenerated]
		private set
		{
			Poui7IBqvEE = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return INVi7yEYjIK;
		}
		[CompilerGenerated]
		private set
		{
			INVi7yEYjIK = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return JO5i7SryUQS;
		}
		[CompilerGenerated]
		private set
		{
			JO5i7SryUQS = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return tgDi7W35jph;
		}
		[CompilerGenerated]
		private set
		{
			tgDi7W35jph = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return wb3i78ejfpD;
		}
		[CompilerGenerated]
		private set
		{
			wb3i78ejfpD = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return UXLi75lutKR;
		}
		[CompilerGenerated]
		private set
		{
			UXLi75lutKR = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return Giei7uJuVfk;
		}
		[CompilerGenerated]
		private set
		{
			Giei7uJuVfk = value;
		}
	}

	public ICommand ScanViewCommand
	{
		[CompilerGenerated]
		get
		{
			return ptri71Dl3gA;
		}
		[CompilerGenerated]
		private set
		{
			ptri71Dl3gA = value;
		}
	}

	public ICommand PickBdTopColorCommand
	{
		[CompilerGenerated]
		get
		{
			return slfi77wwlIY;
		}
		[CompilerGenerated]
		private set
		{
			slfi77wwlIY = value;
		}
	}

	public ICommand PickBdBottomColorCommand
	{
		[CompilerGenerated]
		get
		{
			return DpPi7OqU6Ew;
		}
		[CompilerGenerated]
		private set
		{
			DpPi7OqU6Ew = value;
		}
	}

	public ICommand PickEdgeCommand
	{
		[CompilerGenerated]
		get
		{
			return niAi7qIOA6l;
		}
		[CompilerGenerated]
		private set
		{
			niAi7qIOA6l = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return GLci7g2VnXl;
		}
		[CompilerGenerated]
		set
		{
			GLci7g2VnXl = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return xafi7a3AE9H;
		}
		[CompilerGenerated]
		set
		{
			xafi7a3AE9H = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> DetailFamilies
	{
		[CompilerGenerated]
		get
		{
			return TV1i7KTZHAU;
		}
		[CompilerGenerated]
		set
		{
			TV1i7KTZHAU = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> PlanViewFamilyTypes
	{
		[CompilerGenerated]
		get
		{
			return M5xi7EmYC5m;
		}
		[CompilerGenerated]
		set
		{
			M5xi7EmYC5m = value;
		}
	}

	public ObservableCollection<string> PlanViewTemplateNames
	{
		[CompilerGenerated]
		get
		{
			return a2ai74Q1fdN;
		}
		[CompilerGenerated]
		set
		{
			a2ai74Q1fdN = value;
		}
	}

	public ObservableCollection<string> TopPlanViewTemplateNames
	{
		[CompilerGenerated]
		get
		{
			return r6wi7oFKeXP;
		}
		[CompilerGenerated]
		set
		{
			r6wi7oFKeXP = value;
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedPlanViewFamilyType
	{
		get
		{
			return ixIi7kLiR9e;
		}
		set
		{
			ixIi7kLiR9e = value;
			OnPropertyChanged("SelectedPlanViewFamilyType");
		}
	}

	public bool IsSplitTopBottomPlanViews
	{
		get
		{
			return tKJi76LnVW5.IsSplitTopBottomPlanViews;
		}
		set
		{
			tKJi76LnVW5.IsSplitTopBottomPlanViews = value;
			OnPropertyChanged("IsSplitTopBottomPlanViews");
		}
	}

	public string SelectedBottomViewTemplateName
	{
		get
		{
			if (!string.IsNullOrEmpty(tKJi76LnVW5.SelectedBottomViewTemplateName))
			{
				return tKJi76LnVW5.SelectedBottomViewTemplateName;
			}
			return "<Không áp dụng>";
		}
		set
		{
			tKJi76LnVW5.SelectedBottomViewTemplateName = ((value == "<Không áp dụng>") ? "" : (value ?? ""));
			OnPropertyChanged("SelectedBottomViewTemplateName");
		}
	}

	public string SelectedTopViewTemplateName
	{
		get
		{
			if (!string.IsNullOrEmpty(tKJi76LnVW5.SelectedTopViewTemplateName))
			{
				return tKJi76LnVW5.SelectedTopViewTemplateName;
			}
			return "<Giống MB Lớp Dưới>";
		}
		set
		{
			tKJi76LnVW5.SelectedTopViewTemplateName = ((value == "<Giống MB Lớp Dưới>") ? "" : (value ?? ""));
			OnPropertyChanged("SelectedTopViewTemplateName");
		}
	}

	public ObservableCollection<string> FoundationTypeNames
	{
		[CompilerGenerated]
		get
		{
			return bvqi7AiK5Fn;
		}
		[CompilerGenerated]
		set
		{
			bvqi7AiK5Fn = value;
		}
	}

	public string SelectedFoundationTypeName
	{
		get
		{
			return MxBi7F5TKgp;
		}
		set
		{
			MxBi7F5TKgp = value;
			OnPropertyChanged("SelectedFoundationTypeName");
			tKJi76LnVW5.SelectedFoundationTypeName = value;
			R66i14dxr7y();
		}
	}

	public bool IsTopLayerPreview
	{
		get
		{
			return tkBi7YNK6eS;
		}
		set
		{
			tkBi7YNK6eS = value;
			OnPropertyChanged("IsTopLayerPreview");
			R66i14dxr7y();
		}
	}

	public Action<MbCtPreviewModel> OnPreviewDataUpdated
	{
		[CompilerGenerated]
		get
		{
			return gxii7drcy9K;
		}
		[CompilerGenerated]
		set
		{
			gxii7drcy9K = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return fYAi7pJKqwm;
		}
		set
		{
			fYAi7pJKqwm = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedMainTagType
	{
		get
		{
			return TGpi7toOu1s;
		}
		set
		{
			TGpi7toOu1s = value;
			OnPropertyChanged("SelectedMainTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSecondaryTagType
	{
		get
		{
			return vori7zn9S8K;
		}
		set
		{
			vori7zn9S8K = value;
			OnPropertyChanged("SelectedSecondaryTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineFamily
	{
		get
		{
			return vpciOVtSVGZ;
		}
		set
		{
			vpciOVtSVGZ = value;
			OnPropertyChanged("SelectedBreakLineFamily");
		}
	}

	public ObservableCollection<ElementDisplayItem<Element>> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return hxUiOnW1h3Q;
		}
		[CompilerGenerated]
		set
		{
			hxUiOnW1h3Q = value;
		}
	}

	public ElementDisplayItem<Element> SelectedBdType
	{
		get
		{
			return q77iOsUV7am;
		}
		set
		{
			q77iOsUV7am = value;
			OnPropertyChanged("SelectedBdType");
		}
	}

	public bool IsCreateOuterDim
	{
		get
		{
			return tKJi76LnVW5.IsCreateOuterDim;
		}
		set
		{
			tKJi76LnVW5.IsCreateOuterDim = value;
			OnPropertyChanged("IsCreateOuterDim");
		}
	}

	public bool IsCreateGridDim
	{
		get
		{
			return tKJi76LnVW5.IsCreateGridDim;
		}
		set
		{
			tKJi76LnVW5.IsCreateGridDim = value;
			OnPropertyChanged("IsCreateGridDim");
		}
	}

	public bool IsCreatePileDim
	{
		get
		{
			return tKJi76LnVW5.IsCreatePileDim;
		}
		set
		{
			tKJi76LnVW5.IsCreatePileDim = value;
			OnPropertyChanged("IsCreatePileDim");
		}
	}

	public bool IsCreateGridDimTopRight
	{
		get
		{
			return tKJi76LnVW5.IsCreateGridDimTopRight;
		}
		set
		{
			tKJi76LnVW5.IsCreateGridDimTopRight = value;
			OnPropertyChanged("IsCreateGridDimTopRight");
		}
	}

	public bool IsAutoRotateDim
	{
		get
		{
			return tKJi76LnVW5.IsAutoRotateDim;
		}
		set
		{
			tKJi76LnVW5.IsAutoRotateDim = value;
			OnPropertyChanged("IsAutoRotateDim");
			OnPropertyChanged("IsManualPickVisible");
		}
	}

	public bool IsManualPickVisible => !tKJi76LnVW5.IsAutoRotateDim;

	public string PickedEdgeDirectionText
	{
		get
		{
			double manualDirectionX = tKJi76LnVW5.ManualDirectionX;
			double manualDirectionY = tKJi76LnVW5.ManualDirectionY;
			if (Math.Abs(manualDirectionX - 1.0) >= 0.01 || !(Math.Abs(manualDirectionY) < 0.01))
			{
				double value = Math.Atan2(manualDirectionY, manualDirectionX) * 180.0 / Math.PI;
				return $"{value:F1}°";
			}
			return "Chưa chọn";
		}
	}

	public double GridDimOffsetBottom
	{
		get
		{
			return tKJi76LnVW5.GridDimOffsetBottom;
		}
		set
		{
			tKJi76LnVW5.GridDimOffsetBottom = value;
			OnPropertyChanged("GridDimOffsetBottom");
		}
	}

	public double GridDimOffsetLeft
	{
		get
		{
			return tKJi76LnVW5.GridDimOffsetLeft;
		}
		set
		{
			tKJi76LnVW5.GridDimOffsetLeft = value;
			OnPropertyChanged("GridDimOffsetLeft");
		}
	}

	public double PileDimOffsetTop
	{
		get
		{
			return tKJi76LnVW5.PileDimOffsetTop;
		}
		set
		{
			tKJi76LnVW5.PileDimOffsetTop = value;
			OnPropertyChanged("PileDimOffsetTop");
		}
	}

	public double PileDimOffsetRight
	{
		get
		{
			return tKJi76LnVW5.PileDimOffsetRight;
		}
		set
		{
			tKJi76LnVW5.PileDimOffsetRight = value;
			OnPropertyChanged("PileDimOffsetRight");
		}
	}

	public bool IsTagBottomXRebar
	{
		get
		{
			return tKJi76LnVW5.IsTagBottomXRebar;
		}
		set
		{
			tKJi76LnVW5.IsTagBottomXRebar = value;
			OnPropertyChanged("IsTagBottomXRebar");
		}
	}

	public bool IsTagBottomYRebar
	{
		get
		{
			return tKJi76LnVW5.IsTagBottomYRebar;
		}
		set
		{
			tKJi76LnVW5.IsTagBottomYRebar = value;
			OnPropertyChanged("IsTagBottomYRebar");
		}
	}

	public bool IsTagTopXRebar
	{
		get
		{
			return tKJi76LnVW5.IsTagTopXRebar;
		}
		set
		{
			tKJi76LnVW5.IsTagTopXRebar = value;
			OnPropertyChanged("IsTagTopXRebar");
		}
	}

	public bool IsTagTopYRebar
	{
		get
		{
			return tKJi76LnVW5.IsTagTopYRebar;
		}
		set
		{
			tKJi76LnVW5.IsTagTopYRebar = value;
			OnPropertyChanged("IsTagTopYRebar");
		}
	}

	public double TagOffsetFromEdge
	{
		get
		{
			return tKJi76LnVW5.TagOffsetFromEdge;
		}
		set
		{
			tKJi76LnVW5.TagOffsetFromEdge = value;
			OnPropertyChanged("TagOffsetFromEdge");
		}
	}

	public double TagShiftAlongX
	{
		get
		{
			return tKJi76LnVW5.TagShiftAlongX;
		}
		set
		{
			tKJi76LnVW5.TagShiftAlongX = value;
			OnPropertyChanged("TagShiftAlongX");
		}
	}

	public double TagShiftAlongY
	{
		get
		{
			return tKJi76LnVW5.TagShiftAlongY;
		}
		set
		{
			tKJi76LnVW5.TagShiftAlongY = value;
			OnPropertyChanged("TagShiftAlongY");
		}
	}

	public bool IsCreateBendingDetail
	{
		get
		{
			return tKJi76LnVW5.IsCreateBendingDetail;
		}
		set
		{
			tKJi76LnVW5.IsCreateBendingDetail = value;
			OnPropertyChanged("IsCreateBendingDetail");
		}
	}

	public double BdOffsetFromEdge
	{
		get
		{
			return tKJi76LnVW5.BdOffsetFromEdge;
		}
		set
		{
			tKJi76LnVW5.BdOffsetFromEdge = value;
			OnPropertyChanged("BdOffsetFromEdge");
		}
	}

	public double BdShiftAlongX
	{
		get
		{
			return tKJi76LnVW5.BdShiftAlongX;
		}
		set
		{
			tKJi76LnVW5.BdShiftAlongX = value;
			OnPropertyChanged("BdShiftAlongX");
		}
	}

	public double BdShiftAlongY
	{
		get
		{
			return tKJi76LnVW5.BdShiftAlongY;
		}
		set
		{
			tKJi76LnVW5.BdShiftAlongY = value;
			OnPropertyChanged("BdShiftAlongY");
		}
	}

	public double BdOffsetTopX
	{
		get
		{
			return tKJi76LnVW5.BdOffsetTopX;
		}
		set
		{
			tKJi76LnVW5.BdOffsetTopX = value;
			OnPropertyChanged("BdOffsetTopX");
		}
	}

	public double BdOffsetBottomX
	{
		get
		{
			return tKJi76LnVW5.BdOffsetBottomX;
		}
		set
		{
			tKJi76LnVW5.BdOffsetBottomX = value;
			OnPropertyChanged("BdOffsetBottomX");
		}
	}

	public double BdOffsetTopY
	{
		get
		{
			return tKJi76LnVW5.BdOffsetTopY;
		}
		set
		{
			tKJi76LnVW5.BdOffsetTopY = value;
			OnPropertyChanged("BdOffsetTopY");
		}
	}

	public double BdOffsetBottomY
	{
		get
		{
			return tKJi76LnVW5.BdOffsetBottomY;
		}
		set
		{
			tKJi76LnVW5.BdOffsetBottomY = value;
			OnPropertyChanged("BdOffsetBottomY");
		}
	}

	public bool IsBdOverrideEnabled
	{
		get
		{
			return tKJi76LnVW5.IsBdOverrideEnabled;
		}
		set
		{
			tKJi76LnVW5.IsBdOverrideEnabled = value;
			OnPropertyChanged("IsBdOverrideEnabled");
		}
	}

	public string BdTopPatternName
	{
		get
		{
			return tKJi76LnVW5.BdTopPatternName;
		}
		set
		{
			tKJi76LnVW5.BdTopPatternName = value;
			OnPropertyChanged("BdTopPatternName");
		}
	}

	public byte BdTopColorR
	{
		get
		{
			return tKJi76LnVW5.BdTopColorR;
		}
		set
		{
			tKJi76LnVW5.BdTopColorR = value;
			OnPropertyChanged("BdTopColorR");
			OnPropertyChanged("BdTopColorBrush");
		}
	}

	public byte BdTopColorG
	{
		get
		{
			return tKJi76LnVW5.BdTopColorG;
		}
		set
		{
			tKJi76LnVW5.BdTopColorG = value;
			OnPropertyChanged("BdTopColorG");
			OnPropertyChanged("BdTopColorBrush");
		}
	}

	public byte BdTopColorB
	{
		get
		{
			return tKJi76LnVW5.BdTopColorB;
		}
		set
		{
			tKJi76LnVW5.BdTopColorB = value;
			OnPropertyChanged("BdTopColorB");
			OnPropertyChanged("BdTopColorBrush");
		}
	}

	public int BdTopWeight
	{
		get
		{
			return tKJi76LnVW5.BdTopWeight;
		}
		set
		{
			tKJi76LnVW5.BdTopWeight = value;
			OnPropertyChanged("BdTopWeight");
		}
	}

	public SolidColorBrush BdTopColorBrush => new SolidColorBrush(System.Windows.Media.Color.FromRgb(BdTopColorR, BdTopColorG, BdTopColorB));

	public string BdBottomPatternName
	{
		get
		{
			return tKJi76LnVW5.BdBottomPatternName;
		}
		set
		{
			tKJi76LnVW5.BdBottomPatternName = value;
			OnPropertyChanged("BdBottomPatternName");
		}
	}

	public byte BdBottomColorR
	{
		get
		{
			return tKJi76LnVW5.BdBottomColorR;
		}
		set
		{
			tKJi76LnVW5.BdBottomColorR = value;
			OnPropertyChanged("BdBottomColorR");
			OnPropertyChanged("BdBottomColorBrush");
		}
	}

	public byte BdBottomColorG
	{
		get
		{
			return tKJi76LnVW5.BdBottomColorG;
		}
		set
		{
			tKJi76LnVW5.BdBottomColorG = value;
			OnPropertyChanged("BdBottomColorG");
			OnPropertyChanged("BdBottomColorBrush");
		}
	}

	public byte BdBottomColorB
	{
		get
		{
			return tKJi76LnVW5.BdBottomColorB;
		}
		set
		{
			tKJi76LnVW5.BdBottomColorB = value;
			OnPropertyChanged("BdBottomColorB");
			OnPropertyChanged("BdBottomColorBrush");
		}
	}

	public int BdBottomWeight
	{
		get
		{
			return tKJi76LnVW5.BdBottomWeight;
		}
		set
		{
			tKJi76LnVW5.BdBottomWeight = value;
			OnPropertyChanged("BdBottomWeight");
		}
	}

	public SolidColorBrush BdBottomColorBrush => new SolidColorBrush(System.Windows.Media.Color.FromRgb(BdBottomColorR, BdBottomColorG, BdBottomColorB));

	public ObservableCollection<string> LinePatternNames
	{
		[CompilerGenerated]
		get
		{
			return pHbiOHUo0eh;
		}
		[CompilerGenerated]
		set
		{
			pHbiOHUo0eh = value;
		}
	}

	public List<int> LineWeights => new List<int>
	{
		-1, 1, 2, 3, 4, 5, 6, 7, 8, 9,
		10, 11, 12, 13, 14, 15, 16
	};

	public string BottomXComment
	{
		get
		{
			return tKJi76LnVW5.BottomXComment;
		}
		set
		{
			tKJi76LnVW5.BottomXComment = value;
			OnPropertyChanged("BottomXComment");
		}
	}

	public string BottomYComment
	{
		get
		{
			return tKJi76LnVW5.BottomYComment;
		}
		set
		{
			tKJi76LnVW5.BottomYComment = value;
			OnPropertyChanged("BottomYComment");
		}
	}

	public string TopXComment
	{
		get
		{
			return tKJi76LnVW5.TopXComment;
		}
		set
		{
			tKJi76LnVW5.TopXComment = value;
			OnPropertyChanged("TopXComment");
		}
	}

	public string TopYComment
	{
		get
		{
			return tKJi76LnVW5.TopYComment;
		}
		set
		{
			tKJi76LnVW5.TopYComment = value;
			OnPropertyChanged("TopYComment");
		}
	}

	public string StirrupComment
	{
		get
		{
			return tKJi76LnVW5.StirrupComment;
		}
		set
		{
			tKJi76LnVW5.StirrupComment = value;
			OnPropertyChanged("StirrupComment");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return tKJi76LnVW5.IsCreateBreakLine;
		}
		set
		{
			tKJi76LnVW5.IsCreateBreakLine = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public double BreakLineOffset
	{
		get
		{
			return tKJi76LnVW5.BreakLineOffset;
		}
		set
		{
			tKJi76LnVW5.BreakLineOffset = value;
			OnPropertyChanged("BreakLineOffset");
		}
	}

	public bool CleanupTags
	{
		get
		{
			return tKJi76LnVW5.CleanupTags;
		}
		set
		{
			tKJi76LnVW5.CleanupTags = value;
			OnPropertyChanged("CleanupTags");
		}
	}

	public bool CleanupDimensions
	{
		get
		{
			return tKJi76LnVW5.CleanupDimensions;
		}
		set
		{
			tKJi76LnVW5.CleanupDimensions = value;
			OnPropertyChanged("CleanupDimensions");
		}
	}

	public bool CleanupDetailLines
	{
		get
		{
			return tKJi76LnVW5.CleanupDetailLines;
		}
		set
		{
			tKJi76LnVW5.CleanupDetailLines = value;
			OnPropertyChanged("CleanupDetailLines");
		}
	}

	public bool CleanupDetailComponents
	{
		get
		{
			return tKJi76LnVW5.CleanupDetailComponents;
		}
		set
		{
			tKJi76LnVW5.CleanupDetailComponents = value;
			OnPropertyChanged("CleanupDetailComponents");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return CYtiOUF7Dlw;
		}
		[CompilerGenerated]
		set
		{
			CYtiOUF7Dlw = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return vljiOCRfML6;
		}
		set
		{
			if (!(vljiOCRfML6 != value))
			{
				return;
			}
			vljiOCRfML6 = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!mEhiOLjouoE && File.Exists(VDli1FqCFpO(value)))
				{
					nTCi7ClmSRh();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return gpqiOijMOQ5;
		}
		set
		{
			bool flag = gpqiOijMOQ5 != value;
			if (flag)
			{
				gpqiOijMOQ5 = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (vljiOCRfML6 != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (vljiOCRfML6 != value)
			{
				SelectedConfigItem = value;
			}
			if (flag && !mEhiOLjouoE && !string.IsNullOrEmpty(value) && File.Exists(VDli1FqCFpO(value)) && !SavedConfigs.Contains(value))
			{
				nTCi7ClmSRh();
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return UJPiOe2js16;
		}
		set
		{
			UJPiOe2js16 = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public MbCtMongCocViewModel(UIDocument uidocument_1)
	{
		EKdi7wbdJRj = uidocument_1;
		xuEi7QbTCmf = uidocument_1.Document;
		agHi1Y1AnvX();
		qJ3i7LhZ6ZO();
		TuNi1dJEbcO();
		nTCi7ClmSRh();
		caEi7rmWJUi = new MbCtMongCocHandler(this);
		try
		{
			Hbmi7XlYyfj = ExternalEvent.Create(caEi7rmWJUi);
		}
		catch
		{
		}
		IUUi1EtskWf();
	}

	private void IUUi1EtskWf()
	{
		ExecuteCommand = new RelayCommand(mkKi7xsV1pl);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(zCAi7lP9Xni);
		AddConfigCommand = new RelayCommand(m9Vi1zNNox0);
		DeleteConfigCommand = new RelayCommand(x85i7V6PBUT);
		ImportConfigCommand = new RelayCommand(W1Hi7nMKZT6);
		ExportConfigCommand = new RelayCommand(tPSi7ssMnNn);
		MoveUpCommand = new RelayCommand(g4Xi7HSYE8o);
		MoveDownCommand = new RelayCommand(AM1i7UOJ8Q2);
		ScanViewCommand = new RelayCommand(imdi7mbkNqv);
		PickBdTopColorCommand = new RelayCommand(tm7i1omN0LK);
		PickBdBottomColorCommand = new RelayCommand(eUIi1kFR9QA);
		PickEdgeCommand = new RelayCommand(zNRi7c6gydj);
	}

	public void R66i14dxr7y()
	{
		if (caEi7rmWJUi != null && Hbmi7XlYyfj != null)
		{
			caEi7rmWJUi.Request = MbCtMongCocRequestId.ExtractPreview;
			Hbmi7XlYyfj?.Raise();
		}
	}

	private void tm7i1omN0LK(object object_2)
	{
		ColorDialog colorDialog = new ColorDialog
		{
			Color = System.Drawing.Color.FromArgb(BdTopColorR, BdTopColorG, BdTopColorB),
			FullOpen = true
		};
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			BdTopColorR = colorDialog.Color.R;
			BdTopColorG = colorDialog.Color.G;
			BdTopColorB = colorDialog.Color.B;
		}
	}

	private void eUIi1kFR9QA(object object_2)
	{
		ColorDialog colorDialog = new ColorDialog
		{
			Color = System.Drawing.Color.FromArgb(BdBottomColorR, BdBottomColorG, BdBottomColorB),
			FullOpen = true
		};
		if (colorDialog.ShowDialog() == DialogResult.OK)
		{
			BdBottomColorR = colorDialog.Color.R;
			BdBottomColorG = colorDialog.Color.G;
			BdBottomColorB = colorDialog.Color.B;
		}
	}

	private string Ggwi1APssRf()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "MbCtMongCoc");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string VDli1FqCFpO(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			string_4 = "Default";
		}
		return Path.Combine(Ggwi1APssRf(), string_4 + ".json");
	}

	private void agHi1Y1AnvX()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "MbCtMongCoc"), "machine.json");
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

	private void TuNi1dJEbcO()
	{
		mEhiOLjouoE = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = Ggwi1APssRf();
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
			if (!string.IsNullOrEmpty(selectedConfigName) && SavedConfigs.Contains(selectedConfigName))
			{
				SelectedConfigName = selectedConfigName;
			}
			else if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
		}
		finally
		{
			mEhiOLjouoE = false;
		}
	}

	private bool ByTi1pQYIPu(string string_4)
	{
		try
		{
			string path = VDli1FqCFpO(string_4);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(tKJi76LnVW5, Formatting.Indented);
			File.WriteAllText(path, contents);
			return true;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private MbCtMongCocSettings MLpi1tFYDSj(string string_4)
	{
		try
		{
			string path = VDli1FqCFpO(string_4);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<MbCtMongCocSettings>(File.ReadAllText(path)) ?? new MbCtMongCocSettings();
			}
		}
		catch
		{
		}
		return new MbCtMongCocSettings();
	}

	private void m9Vi1zNNox0(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName) && !(SelectedConfigName == "Default"))
		{
			if (SavedConfigs.Contains(SelectedConfigName))
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_TemplateExists, SelectedConfigName));
				return;
			}
			Rrxi7eqZfMo();
			if (ByTi1pQYIPu(SelectedConfigName))
			{
				if (!SavedConfigs.Contains(SelectedConfigName))
				{
					SavedConfigs.Add(SelectedConfigName);
				}
				mEhiOLjouoE = true;
				SelectedConfigItem = SelectedConfigName;
				mEhiOLjouoE = false;
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
			}
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateName);
		}
	}

	private void x85i7V6PBUT(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", Strings.Common_Msg_CannotDeleteDefaultConfig);
			return;
		}
		string path = VDli1FqCFpO(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			TuNi1dJEbcO();
			SelectedConfigName = "Default";
		}
	}

	private void W1Hi7nMKZT6(object object_2)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Import Template";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
				File.Copy(openFileDialog.FileName, VDli1FqCFpO(fileNameWithoutExtension), overwrite: true);
				TuNi1dJEbcO();
				SelectedConfigName = fileNameWithoutExtension;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void tPSi7ssMnNn(object object_2)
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
				string text = VDli1FqCFpO(SelectedConfigName);
				if (!File.Exists(text))
				{
					zCAi7lP9Xni(null);
					text = VDli1FqCFpO(SelectedConfigName);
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

	private void g4Xi7HSYE8o(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				mEhiOLjouoE = true;
				SavedConfigs.Move(num, num - 1);
				mEhiOLjouoE = false;
			}
		}
	}

	private void AM1i7UOJ8Q2(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				mEhiOLjouoE = true;
				SavedConfigs.Move(num, num + 1);
				mEhiOLjouoE = false;
			}
		}
	}

	private void qJ3i7LhZ6ZO()
	{
		IOrderedEnumerable<DimensionType> source = from DimensionType x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x;
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source2 = from FamilySymbol x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x;
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source3 = from FamilySymbol x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.FamilyName + " : " + x.Name
			select x;
		DetailFamilies = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source3.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.FamilyName + " : " + x.Name, x)));
		try
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					type = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
				}
				catch
				{
				}
				if (type != null)
				{
					break;
				}
			}
			if (!(type != null))
			{
				BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
			}
			else
			{
				IOrderedEnumerable<Element> source4 = from x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(type)
					orderby x.Name
					select x;
				BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>(source4.Select((Element x) => new ElementDisplayItem<Element>(x.Name, x)));
			}
		}
		catch
		{
			BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
		}
		List<string> list = (from LinePatternElement x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(LinePatternElement))
			orderby x.Name
			select x.Name).ToList();
		list.Insert(0, "Solid");
		list.Insert(0, "");
		LinePatternNames = new ObservableCollection<string>(list);
		IOrderedEnumerable<ViewFamilyType> source5 = from ViewFamilyType x in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.StructuralPlan || x.ViewFamily == ViewFamily.FloorPlan || x.ViewFamily == ViewFamily.Detail
			orderby x.ViewFamily == ViewFamily.StructuralPlan descending, x.Name
			select x;
		PlanViewFamilyTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source5.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		List<string> list2 = (from Autodesk.Revit.DB.View v in new FilteredElementCollector(xuEi7QbTCmf).OfClass(typeof(Autodesk.Revit.DB.View))
			where v.IsTemplate && (v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.CeilingPlan || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Section)
			orderby v.Name
			select v.Name).ToList();
		PlanViewTemplateNames.Clear();
		PlanViewTemplateNames.Add("<Không áp dụng>");
		TopPlanViewTemplateNames.Clear();
		TopPlanViewTemplateNames.Add("<Giống MB Lớp Dưới>");
		TopPlanViewTemplateNames.Add("<Không áp dụng>");
		foreach (string item in list2)
		{
			PlanViewTemplateNames.Add(item);
			TopPlanViewTemplateNames.Add(item);
		}
	}

	private void nTCi7ClmSRh()
	{
		tKJi76LnVW5 = MLpi1tFYDSj(SelectedConfigName);
		ebhi7iZRjbg();
	}

	private void ebhi7iZRjbg()
	{
		OnPropertyChanged("IsCreateOuterDim");
		OnPropertyChanged("IsCreateGridDimTopRight");
		OnPropertyChanged("IsAutoRotateDim");
		OnPropertyChanged("IsCreateGridDim");
		OnPropertyChanged("IsCreatePileDim");
		OnPropertyChanged("GridDimOffsetBottom");
		OnPropertyChanged("GridDimOffsetLeft");
		OnPropertyChanged("PileDimOffsetTop");
		OnPropertyChanged("PileDimOffsetRight");
		OnPropertyChanged("IsTagBottomXRebar");
		OnPropertyChanged("IsTagBottomYRebar");
		OnPropertyChanged("IsTagTopXRebar");
		OnPropertyChanged("IsTagTopYRebar");
		OnPropertyChanged("TagOffsetFromEdge");
		OnPropertyChanged("TagShiftAlongX");
		OnPropertyChanged("TagShiftAlongY");
		OnPropertyChanged("IsCreateBendingDetail");
		OnPropertyChanged("BdOffsetTopX");
		OnPropertyChanged("BdOffsetBottomX");
		OnPropertyChanged("BdOffsetTopY");
		OnPropertyChanged("BdOffsetBottomY");
		OnPropertyChanged("IsBdOverrideEnabled");
		OnPropertyChanged("BdTopPatternName");
		OnPropertyChanged("BdTopColorR");
		OnPropertyChanged("BdTopColorG");
		OnPropertyChanged("BdTopColorB");
		OnPropertyChanged("BdTopWeight");
		OnPropertyChanged("BdTopColorBrush");
		OnPropertyChanged("BdBottomPatternName");
		OnPropertyChanged("BdBottomColorR");
		OnPropertyChanged("BdBottomColorG");
		OnPropertyChanged("BdBottomColorB");
		OnPropertyChanged("BdBottomWeight");
		OnPropertyChanged("BdBottomColorBrush");
		OnPropertyChanged("BottomXComment");
		OnPropertyChanged("BottomYComment");
		OnPropertyChanged("TopXComment");
		OnPropertyChanged("TopYComment");
		OnPropertyChanged("StirrupComment");
		OnPropertyChanged("IsCreateBreakLine");
		OnPropertyChanged("BreakLineOffset");
		OnPropertyChanged("CleanupTags");
		OnPropertyChanged("CleanupDimensions");
		OnPropertyChanged("CleanupDetailLines");
		OnPropertyChanged("CleanupDetailComponents");
		OnPropertyChanged("IsSplitTopBottomPlanViews");
		OnPropertyChanged("SelectedBottomViewTemplateName");
		OnPropertyChanged("SelectedTopViewTemplateName");
		if (PlanViewFamilyTypes != null && PlanViewFamilyTypes.Any())
		{
			SelectedPlanViewFamilyType = PlanViewFamilyTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> elementDisplayItem_6) => elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedPlanViewFamilyTypeName) ?? PlanViewFamilyTypes.First();
		}
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_6) => elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedDimTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedMainTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_6) => elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedMainTagTypeName) ?? TagTypes.First();
			SelectedSecondaryTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_6) => elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedSecondaryTagTypeName) ?? TagTypes.First();
		}
		if (DetailFamilies != null && DetailFamilies.Any())
		{
			string c96R7OjuVEK = tKJi76LnVW5.BreakLineFamilyName;
			string breakLineFamilyTypeName = tKJi76LnVW5.BreakLineFamilyTypeName;
			string OrMR77h8KAG = ((!string.IsNullOrEmpty(breakLineFamilyTypeName)) ? (c96R7OjuVEK + " : " + breakLineFamilyTypeName) : "");
			SelectedBreakLineFamily = DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == OrMR77h8KAG) ?? DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.StartsWith(c96R7OjuVEK ?? "")) ?? DetailFamilies.FirstOrDefault();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			SelectedBdType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_6) => elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedBdTypeName) ?? BendingDetailTypes.FirstOrDefault();
		}
		if (FoundationTypeNames == null || !FoundationTypeNames.Contains(tKJi76LnVW5.SelectedFoundationTypeName))
		{
			MxBi7F5TKgp = string.Empty;
			tKJi76LnVW5.SelectedFoundationTypeName = string.Empty;
			OnPropertyChanged("SelectedFoundationTypeName");
		}
	}

	private void Rrxi7eqZfMo()
	{
		MbCtMongCocSettings mbCtMongCocSettings = tKJi76LnVW5;
		ElementDisplayItem<ViewFamilyType> selectedPlanViewFamilyType = SelectedPlanViewFamilyType;
		object obj;
		if (selectedPlanViewFamilyType != null)
		{
			obj = selectedPlanViewFamilyType.DisplayName;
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
		IL_00ed:
		MbCtMongCocSettings mbCtMongCocSettings2;
		object obj2;
		mbCtMongCocSettings2.SelectedBdTypeName = (string)obj2;
		return;
		IL_001d:
		mbCtMongCocSettings.SelectedPlanViewFamilyTypeName = (string)obj;
		tKJi76LnVW5.SelectedDimTypeName = SelectedDimensionType?.DisplayName;
		tKJi76LnVW5.SelectedMainTagTypeName = SelectedMainTagType?.DisplayName;
		tKJi76LnVW5.SelectedSecondaryTagTypeName = SelectedSecondaryTagType?.DisplayName;
		FamilySymbol familySymbol = SelectedBreakLineFamily?.Element;
		if (familySymbol != null)
		{
			tKJi76LnVW5.BreakLineFamilyName = familySymbol.FamilyName;
			tKJi76LnVW5.BreakLineFamilyTypeName = familySymbol.Name;
		}
		mbCtMongCocSettings2 = tKJi76LnVW5;
		ElementDisplayItem<Element> selectedBdType = SelectedBdType;
		if (selectedBdType != null)
		{
			obj2 = selectedBdType.DisplayName;
			if (obj2 != null)
			{
				goto IL_00ed;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_00ed;
	}

	private void zCAi7lP9Xni(object object_2)
	{
		Rrxi7eqZfMo();
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		if (ByTi1pQYIPu(SelectedConfigName))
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
			zCAi7lP9Xni(null);
		}
		catch
		{
		}
		CloseAction?.Invoke();
	}

	public void m6ri7Mfn4EI(string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_4))
		{
			string_4 = "Default";
		}
		TuNi1dJEbcO();
		if (SavedConfigs.Contains(string_4))
		{
			SelectedConfigItem = string_4;
		}
		else
		{
			SelectedConfigName = string_4;
		}
	}

	public void cDji79ERpoR()
	{
		try
		{
			zCAi7lP9Xni(null);
		}
		catch
		{
		}
	}

	private void mkKi7xsV1pl(object object_2)
	{
		zCAi7lP9Xni(null);
		caEi7rmWJUi.Request = MbCtMongCocRequestId.Execute;
		Hbmi7XlYyfj?.Raise();
	}

	private void imdi7mbkNqv(object object_2)
	{
		caEi7rmWJUi.Request = MbCtMongCocRequestId.ScanView;
		Hbmi7XlYyfj?.Raise();
	}

	private static bool TQki7jaSbIR(Document document_1, Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		string text = element_0.Name ?? "";
		Element element = document_1.GetElement(element_0.GetTypeId());
		object obj;
		if (element == null)
		{
			obj = null;
		}
		else
		{
			obj = element.Name;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		obj = "";
		goto IL_0026;
		IL_0026:
		string text2 = (string)obj;
		return text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) < 0 && text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) < 0;
	}

	public void nbVi7NHbw0h(UIDocument uidocument_1)
	{
		EKdi7wbdJRj = uidocument_1;
		xuEi7QbTCmf = uidocument_1.Document;
		try
		{
			Autodesk.Revit.DB.View activeView = xuEi7QbTCmf.ActiveView;
			List<Autodesk.Revit.DB.View> list = new List<Autodesk.Revit.DB.View>();
			if (activeView is ViewSheet viewSheet)
			{
				List<ElementId> list2 = (from elementId_0 in uidocument_1.Selection.GetElementIds()
					where xuEi7QbTCmf.GetElement(elementId_0) is Viewport
					select elementId_0).ToList();
				foreach (ElementId item in list2.Any() ? list2 : viewSheet.GetAllViewports().ToList())
				{
					Autodesk.Revit.DB.View view = ((xuEi7QbTCmf.GetElement(item) is Viewport viewport) ? (xuEi7QbTCmf.GetElement(viewport.ViewId) as Autodesk.Revit.DB.View) : null);
					if (view is ViewPlan || view is ViewSection || view is ViewDrafting)
					{
						list.Add(view);
					}
				}
			}
			else if (activeView != null)
			{
				list.Add(activeView);
			}
			List<string> emOR7gsnedi = new List<string>();
			foreach (Autodesk.Revit.DB.View kx5R7EZf5ep in list)
			{
				IEnumerable<string> collection = from e in new FilteredElementCollector(xuEi7QbTCmf, kx5R7EZf5ep.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
					where e.get_BoundingBox(kx5R7EZf5ep) != null && TQki7jaSbIR(xuEi7QbTCmf, e)
					select e.Name;
				emOR7gsnedi.AddRange(collection);
			}
			emOR7gsnedi = (from n in emOR7gsnedi.Distinct()
				orderby n
				select n).ToList();
			((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				FoundationTypeNames.Clear();
				foreach (string item2 in emOR7gsnedi)
				{
					FoundationTypeNames.Add(item2);
				}
				if (!FoundationTypeNames.Any())
				{
					SelectedFoundationTypeName = string.Empty;
				}
				else if (string.IsNullOrEmpty(tKJi76LnVW5.SelectedFoundationTypeName) || !FoundationTypeNames.Contains(tKJi76LnVW5.SelectedFoundationTypeName))
				{
					SelectedFoundationTypeName = FoundationTypeNames.First();
				}
				else
				{
					SelectedFoundationTypeName = tKJi76LnVW5.SelectedFoundationTypeName;
				}
			}));
			EDMi7ZHWiEY(uidocument_1);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, "Lỗi quét View: " + ex.Message);
		}
	}

	private void zNRi7c6gydj(object object_2)
	{
		caEi7rmWJUi.Request = MbCtMongCocRequestId.PickEdge;
		Hbmi7XlYyfj?.Raise();
	}

	public void rLDi7TO6qvw(UIDocument uidocument_1)
	{
		try
		{
			Reference reference = uidocument_1.Selection.PickObject(ObjectType.Edge, "Chọn 1 cạnh móng làm phương chính dim");
			Edge edge = uidocument_1.Document.GetElement(reference).GetGeometryObjectFromReference(reference) as Edge;
			if (edge == null)
			{
				return;
			}
			Curve curve = edge.AsCurve();
			if (curve == null)
			{
				return;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ xYZ = (curve.GetEndPoint(1) - endPoint).Normalize();
			XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
			if (!(xYZ2.GetLength() >= 0.001))
			{
				return;
			}
			xYZ2 = xYZ2.Normalize();
			tKJi76LnVW5.ManualDirectionX = xYZ2.X;
			tKJi76LnVW5.ManualDirectionY = xYZ2.Y;
			System.Windows.Application current = System.Windows.Application.Current;
			if (current != null)
			{
				((DispatcherObject)current).Dispatcher.Invoke((Action)(() =>
				{
					OnPropertyChanged("PickedEdgeDirectionText");
				}));
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, "Lỗi pick cạnh: " + ex2.Message);
		}
	}

	public void d9ji73pE8GD(UIDocument uidocument_1)
	{
		EKdi7wbdJRj = uidocument_1;
		xuEi7QbTCmf = uidocument_1.Document;
		try
		{
			MbCtMongCocAnnotator mbCtMongCocAnnotator2 = new MbCtMongCocAnnotator(EKdi7wbdJRj, tKJi76LnVW5);
			Autodesk.Revit.DB.View activeView = xuEi7QbTCmf.ActiveView;
			if (activeView is ViewPlan || activeView is ViewDrafting || activeView is ViewSection)
			{
				mbCtMongCocAnnotator2.XOxiu239SWK(activeView);
			}
			else if (activeView is ViewSheet viewSheet)
			{
				List<Autodesk.Revit.DB.View> list = new List<Autodesk.Revit.DB.View>();
				List<ElementId> list2 = (from elementId_0 in uidocument_1.Selection.GetElementIds()
					where xuEi7QbTCmf.GetElement(elementId_0) is Viewport
					select elementId_0).ToList();
				bool flag;
				foreach (ElementId item in (!(flag = list2.Any())) ? viewSheet.GetAllViewports().ToList() : list2)
				{
					if (xuEi7QbTCmf.GetElement(item) is Viewport viewport && xuEi7QbTCmf.GetElement(viewport.ViewId) is Autodesk.Revit.DB.View view && (view is ViewPlan || view is ViewSection || view is ViewDrafting) && (flag || view.ViewDirection == null || !(Math.Abs(view.ViewDirection.Z) < 0.5)) && (new FilteredElementCollector(xuEi7QbTCmf, view.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
						.Any((Element element_0) => TQki7jaSbIR(xuEi7QbTCmf, element_0)) || flag))
					{
						list.Add(view);
					}
				}
				if (list.Count != 0)
				{
					using (TransactionGroup transactionGroup = new TransactionGroup(xuEi7QbTCmf, "Auto MBCT Móng Cọc"))
					{
						transactionGroup.Start();
						foreach (Autodesk.Revit.DB.View item2 in list)
						{
							mbCtMongCocAnnotator2.XOxiu239SWK(item2);
						}
						transactionGroup.Assimilate();
						return;
					}
				}
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Warning, "Sheet này không có Plan View hoặc Detail View chứa mặt bằng móng nào.");
			}
			else
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Warning, "Vui lòng mở Plan View hoặc Detail View chứa mặt bằng móng.");
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	public void EDMi7ZHWiEY(UIDocument uidocument_1)
	{
		if (uidocument_1 == null)
		{
			return;
		}
		EKdi7wbdJRj = uidocument_1;
		xuEi7QbTCmf = uidocument_1.Document;
		try
		{
			MbCtMongCocAnnotator mbCtMongCocAnnotator2 = new MbCtMongCocAnnotator(EKdi7wbdJRj, tKJi76LnVW5);
			Autodesk.Revit.DB.View view = xuEi7QbTCmf.ActiveView;
			if (view is ViewSheet viewSheet)
			{
				foreach (ElementId allViewport in viewSheet.GetAllViewports())
				{
					if (xuEi7QbTCmf.GetElement(allViewport) is Viewport viewport)
					{
						Autodesk.Revit.DB.View view2 = xuEi7QbTCmf.GetElement(viewport.ViewId) as Autodesk.Revit.DB.View;
						if (view2 is ViewPlan || view2 is ViewSection)
						{
							view = view2;
							break;
						}
					}
				}
			}
			if (!(view is ViewPlan) && !(view is ViewDrafting) && !(view is ViewSection))
			{
				return;
			}
			MbCtPreviewModel IZDR7A2AX6j = mbCtMongCocAnnotator2.J9li1XCfrC0(view, SelectedFoundationTypeName, IsTopLayerPreview);
			if (IZDR7A2AX6j == null)
			{
				return;
			}
			System.Windows.Application current2 = System.Windows.Application.Current;
			if (current2 != null)
			{
				((DispatcherObject)current2).Dispatcher.Invoke((Action)(() =>
				{
					OnPreviewDataUpdated?.Invoke(IZDR7A2AX6j);
				}));
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool YYUi7PQkfda(ElementDisplayItem<ViewFamilyType> elementDisplayItem_6)
	{
		return elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedPlanViewFamilyTypeName;
	}

	[CompilerGenerated]
	private bool TWri7RO2OC5(ElementDisplayItem<DimensionType> elementDisplayItem_6)
	{
		return elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedDimTypeName;
	}

	[CompilerGenerated]
	private bool Wiai7J0L97v(ElementDisplayItem<FamilySymbol> elementDisplayItem_6)
	{
		return elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedMainTagTypeName;
	}

	[CompilerGenerated]
	private bool scoi7DaYmxr(ElementDisplayItem<FamilySymbol> elementDisplayItem_6)
	{
		return elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedSecondaryTagTypeName;
	}

	[CompilerGenerated]
	private bool hmUi7bSfwkI(ElementDisplayItem<Element> elementDisplayItem_6)
	{
		return elementDisplayItem_6.DisplayName == tKJi76LnVW5.SelectedBdTypeName;
	}

	[CompilerGenerated]
	private bool Rw4i7vVC1Jl(ElementId elementId_0)
	{
		return xuEi7QbTCmf.GetElement(elementId_0) is Viewport;
	}

	[CompilerGenerated]
	private void puui7BMjEKq()
	{
		OnPropertyChanged("PickedEdgeDirectionText");
	}

	[CompilerGenerated]
	private bool pqsi7GttSay(ElementId elementId_0)
	{
		return xuEi7QbTCmf.GetElement(elementId_0) is Viewport;
	}

	[CompilerGenerated]
	private bool JvMi7hLmSvY(Element element_0)
	{
		return TQki7jaSbIR(xuEi7QbTCmf, element_0);
	}

	internal static bool yncNsVQU6hCFSFiadgii()
	{
		return Odi3lLQUQ961KM9VRH3U == null;
	}
}
