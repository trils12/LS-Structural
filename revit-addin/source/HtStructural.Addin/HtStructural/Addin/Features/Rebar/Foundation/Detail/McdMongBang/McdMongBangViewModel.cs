using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using Microsoft.Win32;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McdMongBang;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class McdMongBangViewModel : ObservableObject
{
	public enum FoundationDetailType
	{
		MainFoundation,
		SecondaryFoundation
	}

	public class SRu3qgRSCd7uFRQZb63j : ISelectionFilter
	{
		internal static object MG1cZt2Pep0OYLAkwgCc;

		public bool AllowElement(Element element_0)
		{
			if (element_0?.Category == null)
			{
				return false;
			}
			BuiltInCategory builtInCategory = element_0.Category.BuiltInCategory;
			if (builtInCategory != BuiltInCategory.OST_StructuralColumns)
			{
				return builtInCategory == BuiltInCategory.OST_Columns;
			}
			return true;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool S25FqT2Plgpv63VsU6et()
		{
			return MG1cZt2Pep0OYLAkwgCc == null;
		}
	}

	public enum ManualGeometryType
	{
		Support,
		Span
	}

	public class kubtUXRSipcY7DW2HyYo : ObservableObject
	{
		[CompilerGenerated]
		private readonly Guid qKURSM1D2Gr = Guid.NewGuid();

		[CompilerGenerated]
		private ManualGeometryType HiIRS9im6gC;

		private bool yJsRSxMFxHy;

		private bool yMNRSmSAAhn;

		private bool se7RSjYKBDT = true;

		private bool gNORSNUnHOa = true;

		private bool SORRScASpvO = true;

		private double coYRST3YofI;

		[CompilerGenerated]
		private double xYtRS3HJTZJ;

		[CompilerGenerated]
		private double dc9RSZTsjW3;

		[CompilerGenerated]
		private double VbQRSPjLrb4;

		private string DJ0RSR5m7qy;

		internal static object fXaakR2Pjjom3I8B5STT;

		public Guid Id
		{
			[CompilerGenerated]
			get
			{
				return qKURSM1D2Gr;
			}
		}

		public ManualGeometryType Type
		{
			[CompilerGenerated]
			get
			{
				return HiIRS9im6gC;
			}
			[CompilerGenerated]
			set
			{
				HiIRS9im6gC = value;
			}
		}

		public bool IsSpan => Type == ManualGeometryType.Span;

		public bool IsOnlyTagMid
		{
			get
			{
				return yJsRSxMFxHy;
			}
			set
			{
				if (yJsRSxMFxHy != value)
				{
					yJsRSxMFxHy = value;
					OnPropertyChanged("IsOnlyTagMid");
					if (yJsRSxMFxHy && yMNRSmSAAhn)
					{
						IsNoTag = false;
					}
				}
			}
		}

		public bool IsNoTag
		{
			get
			{
				return yMNRSmSAAhn;
			}
			set
			{
				if (yMNRSmSAAhn != value)
				{
					yMNRSmSAAhn = value;
					OnPropertyChanged("IsNoTag");
					if (yMNRSmSAAhn && yJsRSxMFxHy)
					{
						IsOnlyTagMid = false;
					}
				}
			}
		}

		public bool IsSecLeft
		{
			get
			{
				return se7RSjYKBDT;
			}
			set
			{
				if (se7RSjYKBDT != value)
				{
					se7RSjYKBDT = value;
					OnPropertyChanged("IsSecLeft");
				}
			}
		}

		public bool IsSecMid
		{
			get
			{
				return gNORSNUnHOa;
			}
			set
			{
				if (gNORSNUnHOa != value)
				{
					gNORSNUnHOa = value;
					OnPropertyChanged("IsSecMid");
				}
			}
		}

		public bool IsSecRight
		{
			get
			{
				return SORRScASpvO;
			}
			set
			{
				if (SORRScASpvO != value)
				{
					SORRScASpvO = value;
					OnPropertyChanged("IsSecRight");
				}
			}
		}

		public int ActiveSectionCount => (IsSecLeft ? 1 : 0) + (IsSecMid ? 1 : 0) + (IsSecRight ? 1 : 0);

		public double ValueMM
		{
			get
			{
				return coYRST3YofI;
			}
			set
			{
				coYRST3YofI = value;
				OnPropertyChanged("ValueMM");
				kvBRSlDo2Fq();
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return xYtRS3HJTZJ;
			}
			[CompilerGenerated]
			set
			{
				xYtRS3HJTZJ = value;
			}
		}

		public double StartU
		{
			[CompilerGenerated]
			get
			{
				return dc9RSZTsjW3;
			}
			[CompilerGenerated]
			set
			{
				dc9RSZTsjW3 = value;
			}
		}

		public double EndU
		{
			[CompilerGenerated]
			get
			{
				return VbQRSPjLrb4;
			}
			[CompilerGenerated]
			set
			{
				VbQRSPjLrb4 = value;
			}
		}

		public string Description
		{
			get
			{
				return DJ0RSR5m7qy;
			}
			set
			{
				DJ0RSR5m7qy = value;
				OnPropertyChanged("Description");
			}
		}

		public void dktRSeAl6Eq(int int_0)
		{
			switch (int_0)
			{
			case 0:
				IsSecLeft = false;
				IsSecMid = false;
				IsSecRight = false;
				break;
			case 3:
				IsSecLeft = true;
				IsSecMid = true;
				IsSecRight = true;
				break;
			case 1:
				IsSecLeft = false;
				IsSecMid = true;
				IsSecRight = false;
				break;
			}
		}

		public kubtUXRSipcY7DW2HyYo(ManualGeometryType manualGeometryType_1, double double_4, double double_5, double double_6, double double_7, bool bool_5 = false, bool bool_6 = false)
		{
			Type = manualGeometryType_1;
			ValueMM = double_4;
			CenterU = double_5;
			StartU = double_6;
			EndU = double_7;
			yMNRSmSAAhn = bool_6;
			yJsRSxMFxHy = !yMNRSmSAAhn && (bool_5 || (manualGeometryType_1 == ManualGeometryType.Span && double_4 < 1500.0));
			if (manualGeometryType_1 == ManualGeometryType.Span)
			{
				if (yMNRSmSAAhn || !(double_4 >= 800.0))
				{
					se7RSjYKBDT = false;
					gNORSNUnHOa = false;
					SORRScASpvO = false;
				}
				else if (yJsRSxMFxHy || !(double_4 >= 1500.0))
				{
					se7RSjYKBDT = false;
					gNORSNUnHOa = true;
					SORRScASpvO = false;
				}
				else
				{
					se7RSjYKBDT = true;
					gNORSNUnHOa = true;
					SORRScASpvO = true;
				}
			}
			kvBRSlDo2Fq();
		}

		private void kvBRSlDo2Fq()
		{
			if (Type != ManualGeometryType.Support)
			{
				Description = $"Nhịp (Dài={ValueMM:F0})";
			}
			else
			{
				Description = $"Gối (Rộng={ValueMM:F0})";
			}
		}

		internal static bool UWjlZV2PNuu1wvfGEgI3()
		{
			return fXaakR2Pjjom3I8B5STT == null;
		}
	}

	private readonly FoundationSectionAutoDetailer EO2if070SO9;

	private readonly UIDocument A2Xif29TyWs;

	private readonly Document RvIiff5GSfs;

	[CompilerGenerated]
	private List<FamilyInstance> wZYifIZRxlk;

	private string dhCifyx1gC8 = "Sẵn sàng";

	private StatusLevel GI6ifSwPnSH;

	private AutoDimMongBangViewModel kybifWxwX2l;

	private McdMongBangHandler IHcif8fKUWF;

	private ExternalEvent MJDif5cxch9;

	[CompilerGenerated]
	private ICommand arUifug4U2y;

	[CompilerGenerated]
	private ICommand LS1if1Tt1dq;

	[CompilerGenerated]
	private ICommand LTCif7eMWX2;

	[CompilerGenerated]
	private ICommand xW7ifO0hwNm;

	[CompilerGenerated]
	private ICommand EknifqQZmPS;

	[CompilerGenerated]
	private ICommand UonifgyIanA;

	[CompilerGenerated]
	private ICommand lFXifaoG7n1;

	[CompilerGenerated]
	private ICommand EsLifKTR9Jj;

	[CompilerGenerated]
	private ICommand chNifEfEPKx;

	[CompilerGenerated]
	private ICommand GQdif44p0L8;

	[CompilerGenerated]
	private ICommand WSgifoQrDVu;

	[CompilerGenerated]
	private ICommand o95ifkwk646;

	[CompilerGenerated]
	private ICommand lqsifAci86S;

	[CompilerGenerated]
	private ICommand Rs8ifFM20ZP;

	[CompilerGenerated]
	private ICommand BN9ifYo8Fb5;

	[CompilerGenerated]
	private ICommand lgCifd7N9OK;

	[CompilerGenerated]
	private Action ebkifpD2NFH;

	[CompilerGenerated]
	private HashSet<ElementId> pkMifthTmis = new HashSet<ElementId>();

	[CompilerGenerated]
	private List<DimensionAnchorPoint> wtVifzdLD1Z;

	private string AF0iIVHHjXU = "";

	[CompilerGenerated]
	private ObservableCollection<string> zRfiIni10jg = new ObservableCollection<string>();

	private bool rgjiIsBX1YS;

	private string E8liIH2jA50;

	private string twkiIUH60Be;

	private string Oa4iILEJBg2;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> uwhiIC76Y5Z;

	private ElementDisplayItem<DimensionType> j3ciIiq70qa;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> HoKiIev7ESW;

	private ElementDisplayItem<FamilySymbol> sxjiIlnATNb;

	private ElementDisplayItem<FamilySymbol> WORiIMxL32Y;

	private ElementDisplayItem<FamilySymbol> KTpiI9rXTq5;

	private bool d3liIxIQJ24 = true;

	private double kxniIm0agQb = 2.5;

	private double AehiIjrqnUC = 5.5;

	private double Js4iINwTn8u = 6.5;

	private double lh7iIcyTOgt = 3.0;

	private double TC6iITlK0vQ = 12.0;

	private double xbviI3PGg0t = 1.75;

	private double uxoiIZ6XU5V = 300.0;

	private bool whxiIPUuWk1 = true;

	private bool X5QiIRihaD7 = true;

	private bool XERiIJ0OuCa = true;

	private bool G2ViIDb8xOs = true;

	private bool Og6iIb4vRDd = true;

	private bool w6niIv7RYZ0 = true;

	private double GXliIBhHOdv = 1420.0;

	private double GkjiIGFoXXw = 820.0;

	private double IMLiIhV1CJ1 = 1420.0;

	private double BU6iIwk4iVY = 600.0;

	private bool I7TiIQgexJj = true;

	private double BLZiI6hLPX9 = 600.0;

	private double dqviIrH2ukO = 1420.0;

	private double CAoiIXVdO8A;

	private double TwqiI0yCZXw = -1420.0;

	private double qVKiI2eQwfq = 610.0;

	private double suUiIfpkyuJ = 410.0;

	private double OIIiIIt0hZ0 = 620.0;

	private double wxDiIyZDStL = -620.0;

	private double iNEiIS4prX8 = 1010.0;

	private double QO7iIWCbMqD = -1010.0;

	private double ma8iI8OuX08 = 1420.0;

	private double TVQiI5bpWbJ = -1420.0;

	private double x1QiIuYsXq3;

	private double ultiI16Cnh1 = 350.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> VEriI7o3aDM;

	private ElementDisplayItem<FamilySymbol> w1hiIOb8QTM;

	private double CB9iIqRC8lS = 200.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> s3IiIgrcuYW;

	private ElementDisplayItem<SpotDimensionType> bEIiIasfTdO;

	private double xI4iIKaePTB = -500.0;

	private bool aTViIEjnIlb = true;

	private FoundationDetailType iGEiI4v0P6O;

	private bool FhaiIo9ax6I = true;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> xQZiIk6ZxF1;

	private ElementDisplayItem<GraphicsStyle> gEIiIAw43yM;

	private double mA1iIFbj0SY = 50.0;

	private int P6piIY8tl56;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewFamilyType>> hwmiIdna4up;

	private ElementDisplayItem<ViewFamilyType> PEZiIp0uiIf;

	private bool vd9iItKHXVw = true;

	private bool bDwiIzTtDbu = true;

	private bool uK2iyVfYcCs = true;

	private bool iEwiynAPLLJ = true;

	private bool lXXiysMNdto = true;

	private bool VJNiyHw3lRd = true;

	private double K0UiyUce3E7 = 0.25;

	private double bZdiyLVxEUG = 0.5;

	private double FHpiyCsLwnI = 0.75;

	private bool Y1fiyiYUERs;

	private double Unyiye4AH0g = 500.0;

	private double eyNiylJMZZX = 500.0;

	private double U9tiyMnRtGi = 150.0;

	private double B4Iiy9DWMBD = 150.0;

	private double VOmiyxxEUB4 = 150.0;

	private double m6viymIQaVW = 250.0;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewSheet>> e4ViyjaFIDx;

	private ElementDisplayItem<ViewSheet> C1YiyNwaDbj;

	private bool exciycPIUhx = true;

	private bool fNKiyTtfZc3 = true;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ElementType>> QxOiy3F4dGn;

	private ElementDisplayItem<ElementType> QZPiyZRcWYj;

	private double c3OiyPAhLIm = 30.0;

	private bool b1liyRuawtr;

	private bool q7oiyJaVODO;

	private bool nmeiyDA88RJ;

	private bool jP8iybqbOmn;

	[CompilerGenerated]
	private ObservableCollection<kubtUXRSipcY7DW2HyYo> aX1iyvXqr09 = new ObservableCollection<kubtUXRSipcY7DW2HyYo>();

	private static object oQyRoEQsdNwL9LoI42ey;

	public List<FamilyInstance> SelectedFoundations
	{
		[CompilerGenerated]
		get
		{
			return wZYifIZRxlk;
		}
		[CompilerGenerated]
		set
		{
			wZYifIZRxlk = value;
		}
	}

	public string StatusText
	{
		get
		{
			return dhCifyx1gC8;
		}
		set
		{
			dhCifyx1gC8 = value;
			OnPropertyChanged("StatusText");
		}
	}

	public StatusLevel StatusType
	{
		get
		{
			return GI6ifSwPnSH;
		}
		set
		{
			GI6ifSwPnSH = value;
			OnPropertyChanged("StatusType");
		}
	}

	public AutoDimMongBangViewModel McnConfig
	{
		get
		{
			return kybifWxwX2l;
		}
		set
		{
			kybifWxwX2l = value;
			OnPropertyChanged("McnConfig");
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return arUifug4U2y;
		}
		[CompilerGenerated]
		private set
		{
			arUifug4U2y = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return LS1if1Tt1dq;
		}
		[CompilerGenerated]
		private set
		{
			LS1if1Tt1dq = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return LTCif7eMWX2;
		}
		[CompilerGenerated]
		private set
		{
			LTCif7eMWX2 = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return xW7ifO0hwNm;
		}
		[CompilerGenerated]
		private set
		{
			xW7ifO0hwNm = value;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return EknifqQZmPS;
		}
		[CompilerGenerated]
		private set
		{
			EknifqQZmPS = value;
		}
	}

	public ICommand FilterSupportsCommand
	{
		[CompilerGenerated]
		get
		{
			return UonifgyIanA;
		}
		[CompilerGenerated]
		private set
		{
			UonifgyIanA = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return lFXifaoG7n1;
		}
		[CompilerGenerated]
		private set
		{
			lFXifaoG7n1 = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return EsLifKTR9Jj;
		}
		[CompilerGenerated]
		private set
		{
			EsLifKTR9Jj = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return chNifEfEPKx;
		}
		[CompilerGenerated]
		private set
		{
			chNifEfEPKx = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return GQdif44p0L8;
		}
		[CompilerGenerated]
		private set
		{
			GQdif44p0L8 = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return WSgifoQrDVu;
		}
		[CompilerGenerated]
		private set
		{
			WSgifoQrDVu = value;
		}
	}

	public ICommand PickSequentialCommand
	{
		[CompilerGenerated]
		get
		{
			return o95ifkwk646;
		}
		[CompilerGenerated]
		private set
		{
			o95ifkwk646 = value;
		}
	}

	public ICommand PickFoundationsCommand
	{
		[CompilerGenerated]
		get
		{
			return lqsifAci86S;
		}
		[CompilerGenerated]
		private set
		{
			lqsifAci86S = value;
		}
	}

	public ICommand RemoveManualItemCommand
	{
		[CompilerGenerated]
		get
		{
			return Rs8ifFM20ZP;
		}
		[CompilerGenerated]
		private set
		{
			Rs8ifFM20ZP = value;
		}
	}

	public ICommand ClearManualItemsCommand
	{
		[CompilerGenerated]
		get
		{
			return BN9ifYo8Fb5;
		}
		[CompilerGenerated]
		private set
		{
			BN9ifYo8Fb5 = value;
		}
	}

	public ICommand SetAllSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return lgCifd7N9OK;
		}
		[CompilerGenerated]
		private set
		{
			lgCifd7N9OK = value;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return ebkifpD2NFH;
		}
		[CompilerGenerated]
		set
		{
			ebkifpD2NFH = value;
		}
	}

	public HashSet<ElementId> SelectedSupportIds
	{
		[CompilerGenerated]
		get
		{
			return pkMifthTmis;
		}
		[CompilerGenerated]
		set
		{
			pkMifthTmis = value;
		}
	}

	public List<DimensionAnchorPoint> FilteredAnchors
	{
		[CompilerGenerated]
		get
		{
			return wtVifzdLD1Z;
		}
		[CompilerGenerated]
		set
		{
			wtVifzdLD1Z = value;
		}
	}

	public string FilterSupportStatus
	{
		get
		{
			return AF0iIVHHjXU;
		}
		set
		{
			AF0iIVHHjXU = value;
			OnPropertyChanged("FilterSupportStatus");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return zRfiIni10jg;
		}
		[CompilerGenerated]
		set
		{
			zRfiIni10jg = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return E8liIH2jA50;
		}
		set
		{
			if (!(E8liIH2jA50 != value))
			{
				return;
			}
			E8liIH2jA50 = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!rgjiIsBX1YS && File.Exists(n8difeMLDWb(value)))
				{
					lPjifT3cKI2();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return twkiIUH60Be;
		}
		set
		{
			bool flag = twkiIUH60Be != value;
			if (flag)
			{
				twkiIUH60Be = value;
				OnPropertyChanged("SelectedConfigName");
			}
			if (!SavedConfigs.Contains(value))
			{
				if (E8liIH2jA50 != null)
				{
					SelectedConfigItem = null;
				}
			}
			else if (E8liIH2jA50 != value)
			{
				SelectedConfigItem = value;
			}
			if (flag && !rgjiIsBX1YS && !string.IsNullOrEmpty(value) && File.Exists(n8difeMLDWb(value)) && !SavedConfigs.Contains(value))
			{
				lPjifT3cKI2();
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return Oa4iILEJBg2;
		}
		set
		{
			Oa4iILEJBg2 = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ICommand HelpCommand => new RelayCommand(AMFifP1eVnN);

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return uwhiIC76Y5Z;
		}
		[CompilerGenerated]
		set
		{
			uwhiIC76Y5Z = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return j3ciIiq70qa;
		}
		set
		{
			j3ciIiq70qa = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return HoKiIev7ESW;
		}
		[CompilerGenerated]
		set
		{
			HoKiIev7ESW = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagType
	{
		get
		{
			return sxjiIlnATNb;
		}
		set
		{
			sxjiIlnATNb = value;
			OnPropertyChanged("SelectedTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedTagTypeRight
	{
		get
		{
			return WORiIMxL32Y;
		}
		set
		{
			WORiIMxL32Y = value;
			OnPropertyChanged("SelectedTagTypeRight");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedStirrupTagType
	{
		get
		{
			return KTpiI9rXTq5;
		}
		set
		{
			KTpiI9rXTq5 = value;
			OnPropertyChanged("SelectedStirrupTagType");
		}
	}

	public bool IsAutoStacking
	{
		get
		{
			return d3liIxIQJ24;
		}
		set
		{
			d3liIxIQJ24 = value;
			OnPropertyChanged("IsAutoStacking");
		}
	}

	public double ModelGapPaper
	{
		get
		{
			return kxniIm0agQb;
		}
		set
		{
			kxniIm0agQb = value;
			OnPropertyChanged("ModelGapPaper");
		}
	}

	public double ModelTextHeightPaper
	{
		get
		{
			return AehiIjrqnUC;
		}
		set
		{
			AehiIjrqnUC = value;
			OnPropertyChanged("ModelTextHeightPaper");
		}
	}

	public double ModelDimGapPaper
	{
		get
		{
			return Js4iINwTn8u;
		}
		set
		{
			Js4iINwTn8u = value;
			OnPropertyChanged("ModelDimGapPaper");
		}
	}

	public double ModelDimOffsetPaper
	{
		get
		{
			return lh7iIcyTOgt;
		}
		set
		{
			lh7iIcyTOgt = value;
			OnPropertyChanged("ModelDimOffsetPaper");
		}
	}

	public double TagElbowLengthPaper
	{
		get
		{
			return TC6iITlK0vQ;
		}
		set
		{
			TC6iITlK0vQ = value;
			OnPropertyChanged("TagElbowLengthPaper");
		}
	}

	public double CutLengthPaper
	{
		get
		{
			return xbviI3PGg0t;
		}
		set
		{
			xbviI3PGg0t = value;
			OnPropertyChanged("CutLengthPaper");
		}
	}

	public double SupportTagOffsetRealMM
	{
		get
		{
			return uxoiIZ6XU5V;
		}
		set
		{
			uxoiIZ6XU5V = value;
			OnPropertyChanged("SupportTagOffsetRealMM");
		}
	}

	public bool IsCreateDim
	{
		get
		{
			return whxiIPUuWk1;
		}
		set
		{
			whxiIPUuWk1 = value;
			OnPropertyChanged("IsCreateDim");
		}
	}

	public bool IsCreateTagMainRebar
	{
		get
		{
			return X5QiIRihaD7;
		}
		set
		{
			X5QiIRihaD7 = value;
			OnPropertyChanged("IsCreateTagMainRebar");
		}
	}

	public bool IsCreateTagExtraRebar
	{
		get
		{
			return XERiIJ0OuCa;
		}
		set
		{
			XERiIJ0OuCa = value;
			OnPropertyChanged("IsCreateTagExtraRebar");
		}
	}

	public bool IsCreateTagStirrup
	{
		get
		{
			return G2ViIDb8xOs;
		}
		set
		{
			G2ViIDb8xOs = value;
			OnPropertyChanged("IsCreateTagStirrup");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return Og6iIb4vRDd;
		}
		set
		{
			Og6iIb4vRDd = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return w6niIv7RYZ0;
		}
		set
		{
			w6niIv7RYZ0 = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public double DimOffsetL1
	{
		get
		{
			return GXliIBhHOdv;
		}
		set
		{
			GXliIBhHOdv = value;
			OnPropertyChanged("DimOffsetL1");
		}
	}

	public double DimOffsetL2
	{
		get
		{
			return GkjiIGFoXXw;
		}
		set
		{
			GkjiIGFoXXw = value;
			OnPropertyChanged("DimOffsetL2");
		}
	}

	public double DimOffsetL3
	{
		get
		{
			return IMLiIhV1CJ1;
		}
		set
		{
			IMLiIhV1CJ1 = value;
			OnPropertyChanged("DimOffsetL3");
		}
	}

	public double FoundationHeightDimOffsetXMM
	{
		get
		{
			return BU6iIwk4iVY;
		}
		set
		{
			BU6iIwk4iVY = value;
			OnPropertyChanged("FoundationHeightDimOffsetXMM");
		}
	}

	public bool SkipMidZoneStirrups
	{
		get
		{
			return I7TiIQgexJj;
		}
		set
		{
			I7TiIQgexJj = value;
			OnPropertyChanged("SkipMidZoneStirrups");
		}
	}

	public double TagOffset
	{
		get
		{
			return BLZiI6hLPX9;
		}
		set
		{
			BLZiI6hLPX9 = value;
			OnPropertyChanged("TagOffset");
		}
	}

	public double TagOffsetX_Left
	{
		get
		{
			return dqviIrH2ukO;
		}
		set
		{
			dqviIrH2ukO = value;
			OnPropertyChanged("TagOffsetX_Left");
		}
	}

	public double TagOffsetX_Mid
	{
		get
		{
			return CAoiIXVdO8A;
		}
		set
		{
			CAoiIXVdO8A = value;
			OnPropertyChanged("TagOffsetX_Mid");
		}
	}

	public double TagOffsetX_Right
	{
		get
		{
			return TwqiI0yCZXw;
		}
		set
		{
			TwqiI0yCZXw = value;
			OnPropertyChanged("TagOffsetX_Right");
		}
	}

	public double SideBarTagOffsetY
	{
		get
		{
			return qVKiI2eQwfq;
		}
		set
		{
			qVKiI2eQwfq = value;
			OnPropertyChanged("SideBarTagOffsetY");
		}
	}

	public double TagShoulderLength
	{
		get
		{
			return suUiIfpkyuJ;
		}
		set
		{
			suUiIfpkyuJ = value;
			OnPropertyChanged("TagShoulderLength");
		}
	}

	public double MainTopOffsetY
	{
		get
		{
			return OIIiIIt0hZ0;
		}
		set
		{
			OIIiIIt0hZ0 = value;
			OnPropertyChanged("MainTopOffsetY");
		}
	}

	public double MainBottomOffsetY
	{
		get
		{
			return wxDiIyZDStL;
		}
		set
		{
			wxDiIyZDStL = value;
			OnPropertyChanged("MainBottomOffsetY");
		}
	}

	public double ExtraTopOffsetY
	{
		get
		{
			return iNEiIS4prX8;
		}
		set
		{
			iNEiIS4prX8 = value;
			OnPropertyChanged("ExtraTopOffsetY");
		}
	}

	public double ExtraBottomOffsetY
	{
		get
		{
			return QO7iIWCbMqD;
		}
		set
		{
			QO7iIWCbMqD = value;
			OnPropertyChanged("ExtraBottomOffsetY");
		}
	}

	public double SameLayerExtraTopOffsetY
	{
		get
		{
			return ma8iI8OuX08;
		}
		set
		{
			ma8iI8OuX08 = value;
			OnPropertyChanged("SameLayerExtraTopOffsetY");
		}
	}

	public double SameLayerExtraBottomOffsetY
	{
		get
		{
			return TVQiI5bpWbJ;
		}
		set
		{
			TVQiI5bpWbJ = value;
			OnPropertyChanged("SameLayerExtraBottomOffsetY");
		}
	}

	public double StirrupTagOffsetX
	{
		get
		{
			return x1QiIuYsXq3;
		}
		set
		{
			x1QiIuYsXq3 = value;
			OnPropertyChanged("StirrupTagOffsetX");
		}
	}

	public double StirrupTagOffsetY
	{
		get
		{
			return ultiI16Cnh1;
		}
		set
		{
			ultiI16Cnh1 = value;
			OnPropertyChanged("StirrupTagOffsetY");
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> BreakLineTypes
	{
		[CompilerGenerated]
		get
		{
			return VEriI7o3aDM;
		}
		[CompilerGenerated]
		set
		{
			VEriI7o3aDM = value;
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineType
	{
		get
		{
			return w1hiIOb8QTM;
		}
		set
		{
			w1hiIOb8QTM = value;
			OnPropertyChanged("SelectedBreakLineType");
		}
	}

	public double BreakLineOffsetMM
	{
		get
		{
			return CB9iIqRC8lS;
		}
		set
		{
			CB9iIqRC8lS = value;
			OnPropertyChanged("BreakLineOffsetMM");
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return s3IiIgrcuYW;
		}
		[CompilerGenerated]
		set
		{
			s3IiIgrcuYW = value;
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return bEIiIasfTdO;
		}
		set
		{
			bEIiIasfTdO = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public double SpotElevationOffsetXMM
	{
		get
		{
			return xI4iIKaePTB;
		}
		set
		{
			xI4iIKaePTB = value;
			OnPropertyChanged("SpotElevationOffsetXMM");
		}
	}

	public bool IsClear2D
	{
		get
		{
			return aTViIEjnIlb;
		}
		set
		{
			aTViIEjnIlb = value;
			OnPropertyChanged("IsClear2D");
		}
	}

	public FoundationDetailType SelectedFoundationDetailType
	{
		get
		{
			return iGEiI4v0P6O;
		}
		set
		{
			iGEiI4v0P6O = value;
			OnPropertyChanged("SelectedFoundationDetailType");
			OnPropertyChanged("IsMainFoundation");
			OnPropertyChanged("IsSecondaryFoundation");
		}
	}

	public bool IsMainFoundation
	{
		get
		{
			return SelectedFoundationDetailType == FoundationDetailType.MainFoundation;
		}
		set
		{
			if (value)
			{
				SelectedFoundationDetailType = FoundationDetailType.MainFoundation;
			}
		}
	}

	public bool IsSecondaryFoundation
	{
		get
		{
			return SelectedFoundationDetailType == FoundationDetailType.SecondaryFoundation;
		}
		set
		{
			if (value)
			{
				SelectedFoundationDetailType = FoundationDetailType.SecondaryFoundation;
			}
		}
	}

	public bool IsCreateRebarEndSymbol
	{
		get
		{
			return FhaiIo9ax6I;
		}
		set
		{
			FhaiIo9ax6I = value;
			OnPropertyChanged("IsCreateRebarEndSymbol");
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return xQZiIk6ZxF1;
		}
		[CompilerGenerated]
		set
		{
			xQZiIk6ZxF1 = value;
		}
	}

	public ElementDisplayItem<GraphicsStyle> SelectedRebarEndLineStyle
	{
		get
		{
			return gEIiIAw43yM;
		}
		set
		{
			gEIiIAw43yM = value;
			OnPropertyChanged("SelectedRebarEndLineStyle");
		}
	}

	public double RebarEndLineLengthMM
	{
		get
		{
			return mA1iIFbj0SY;
		}
		set
		{
			mA1iIFbj0SY = value;
			OnPropertyChanged("RebarEndLineLengthMM");
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return P6piIY8tl56;
		}
		set
		{
			P6piIY8tl56 = value;
			OnPropertyChanged("SelectedTabIndex");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewFamilyType>> SectionTypes
	{
		[CompilerGenerated]
		get
		{
			return hwmiIdna4up;
		}
		[CompilerGenerated]
		set
		{
			hwmiIdna4up = value;
		}
	}

	public ElementDisplayItem<ViewFamilyType> SelectedSectionType
	{
		get
		{
			return PEZiIp0uiIf;
		}
		set
		{
			PEZiIp0uiIf = value;
			OnPropertyChanged("SelectedSectionType");
		}
	}

	public bool IsCompareGeometry
	{
		get
		{
			return vd9iItKHXVw;
		}
		set
		{
			vd9iItKHXVw = value;
			OnPropertyChanged("IsCompareGeometry");
		}
	}

	public bool IsCompareMainRebar
	{
		get
		{
			return bDwiIzTtDbu;
		}
		set
		{
			bDwiIzTtDbu = value;
			OnPropertyChanged("IsCompareMainRebar");
		}
	}

	public bool IsCompareExtraRebar
	{
		get
		{
			return uK2iyVfYcCs;
		}
		set
		{
			uK2iyVfYcCs = value;
			OnPropertyChanged("IsCompareExtraRebar");
		}
	}

	public bool IsCompareStirrup
	{
		get
		{
			return iEwiynAPLLJ;
		}
		set
		{
			iEwiynAPLLJ = value;
			OnPropertyChanged("IsCompareStirrup");
		}
	}

	public bool IsCompareRebarNumber
	{
		get
		{
			return lXXiysMNdto;
		}
		set
		{
			lXXiysMNdto = value;
			OnPropertyChanged("IsCompareRebarNumber");
		}
	}

	public bool IsForceAllSections
	{
		get
		{
			return VJNiyHw3lRd;
		}
		set
		{
			VJNiyHw3lRd = value;
			OnPropertyChanged("IsForceAllSections");
		}
	}

	public double SectionRatio1
	{
		get
		{
			return K0UiyUce3E7;
		}
		set
		{
			K0UiyUce3E7 = value;
			OnPropertyChanged("SectionRatio1");
		}
	}

	public double SectionRatio2
	{
		get
		{
			return bZdiyLVxEUG;
		}
		set
		{
			bZdiyLVxEUG = value;
			OnPropertyChanged("SectionRatio2");
		}
	}

	public double SectionRatio3
	{
		get
		{
			return FHpiyCsLwnI;
		}
		set
		{
			FHpiyCsLwnI = value;
			OnPropertyChanged("SectionRatio3");
		}
	}

	public bool UseSectionDistanceMode
	{
		get
		{
			return Y1fiyiYUERs;
		}
		set
		{
			if (Y1fiyiYUERs != value)
			{
				Y1fiyiYUERs = value;
				OnPropertyChanged("UseSectionDistanceMode");
				OnPropertyChanged("UseRatioMode");
			}
		}
	}

	public bool UseRatioMode
	{
		get
		{
			return !Y1fiyiYUERs;
		}
		set
		{
			if (Y1fiyiYUERs == value)
			{
				Y1fiyiYUERs = !value;
				OnPropertyChanged("UseRatioMode");
				OnPropertyChanged("UseSectionDistanceMode");
			}
		}
	}

	public double SectionDistanceLeftMM
	{
		get
		{
			return Unyiye4AH0g;
		}
		set
		{
			Unyiye4AH0g = value;
			OnPropertyChanged("SectionDistanceLeftMM");
		}
	}

	public double SectionDistanceRightMM
	{
		get
		{
			return eyNiylJMZZX;
		}
		set
		{
			eyNiylJMZZX = value;
			OnPropertyChanged("SectionDistanceRightMM");
		}
	}

	public double SectionCropOffsetTop
	{
		get
		{
			return U9tiyMnRtGi;
		}
		set
		{
			U9tiyMnRtGi = value;
			OnPropertyChanged("SectionCropOffsetTop");
		}
	}

	public double SectionCropOffsetBottom
	{
		get
		{
			return B4Iiy9DWMBD;
		}
		set
		{
			B4Iiy9DWMBD = value;
			OnPropertyChanged("SectionCropOffsetBottom");
		}
	}

	public double SectionCropOffsetSide
	{
		get
		{
			return VOmiyxxEUB4;
		}
		set
		{
			VOmiyxxEUB4 = value;
			OnPropertyChanged("SectionCropOffsetSide");
		}
	}

	public double SectionFarClipOffset
	{
		get
		{
			return m6viymIQaVW;
		}
		set
		{
			m6viymIQaVW = value;
			OnPropertyChanged("SectionFarClipOffset");
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewSheet>> Sheets
	{
		[CompilerGenerated]
		get
		{
			return e4ViyjaFIDx;
		}
		[CompilerGenerated]
		set
		{
			e4ViyjaFIDx = value;
		}
	}

	public ElementDisplayItem<ViewSheet> SelectedSheet
	{
		get
		{
			return C1YiyNwaDbj;
		}
		set
		{
			C1YiyNwaDbj = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	public bool IsPlaceOnSheet
	{
		get
		{
			return exciycPIUhx;
		}
		set
		{
			exciycPIUhx = value;
			OnPropertyChanged("IsPlaceOnSheet");
		}
	}

	public bool IsAutoDetectSheet
	{
		get
		{
			return fNKiyTtfZc3;
		}
		set
		{
			fNKiyTtfZc3 = value;
			OnPropertyChanged("IsAutoDetectSheet");
		}
	}

	public ObservableCollection<ElementDisplayItem<ElementType>> ViewportTypes
	{
		[CompilerGenerated]
		get
		{
			return QxOiy3F4dGn;
		}
		[CompilerGenerated]
		set
		{
			QxOiy3F4dGn = value;
		}
	}

	public ElementDisplayItem<ElementType> SelectedViewportType
	{
		get
		{
			return QZPiyZRcWYj;
		}
		set
		{
			QZPiyZRcWYj = value;
			OnPropertyChanged("SelectedViewportType");
		}
	}

	public double ViewportLabelOffsetMM
	{
		get
		{
			return c3OiyPAhLIm;
		}
		set
		{
			c3OiyPAhLIm = value;
			OnPropertyChanged("ViewportLabelOffsetMM");
		}
	}

	public bool IsCreateMcnWithTag
	{
		get
		{
			return b1liyRuawtr;
		}
		set
		{
			b1liyRuawtr = value;
			OnPropertyChanged("IsCreateMcnWithTag");
		}
	}

	public bool IsShowSupportSelection
	{
		get
		{
			return q7oiyJaVODO;
		}
		set
		{
			q7oiyJaVODO = value;
			OnPropertyChanged("IsShowSupportSelection");
		}
	}

	public bool IsPriorityFoundationSupport
	{
		get
		{
			return nmeiyDA88RJ;
		}
		set
		{
			nmeiyDA88RJ = value;
			OnPropertyChanged("IsPriorityFoundationSupport");
		}
	}

	public bool IsUseManualGeometry
	{
		get
		{
			return jP8iybqbOmn;
		}
		set
		{
			jP8iybqbOmn = value;
			OnPropertyChanged("IsUseManualGeometry");
		}
	}

	public ObservableCollection<kubtUXRSipcY7DW2HyYo> ManualItems
	{
		[CompilerGenerated]
		get
		{
			return aX1iyvXqr09;
		}
		[CompilerGenerated]
		set
		{
			aX1iyvXqr09 = value;
		}
	}

	public void v8KifVVWKF4(string string_5, StatusLevel statusLevel_1 = StatusLevel.Info)
	{
		StatusText = string_5;
		StatusType = statusLevel_1;
	}

	public McdMongBangViewModel(UIDocument uidocument_1, List<FamilyInstance> list_2, List<Element> list_3 = null)
	{
		A2Xif29TyWs = uidocument_1;
		RvIiff5GSfs = uidocument_1.Document;
		SelectedFoundations = list_2;
		EO2if070SO9 = new FoundationSectionAutoDetailer();
		McnConfig = new AutoDimMongBangViewModel(RvIiff5GSfs);
		VPsifCNbb9u();
		Nq0iflM8Rn8();
		kXSifccBfCF();
		lPjifT3cKI2();
		IHcif8fKUWF = new McdMongBangHandler(this, EO2if070SO9);
		MJDif5cxch9 = ExternalEvent.Create(IHcif8fKUWF);
		IfQifn9BHZx();
		if (list_3 != null && list_3.Count > 0)
		{
			SelectedSupportIds = new HashSet<ElementId>(list_3.Select((Element e) => e.Id));
			RdHifDuw8T0(SelectedSupportIds);
		}
	}

	private void IfQifn9BHZx()
	{
		ExecuteCommand = new RelayCommand(YBgifZsIROf);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(WX2if3lw5tW);
		DeleteConfigCommand = new RelayCommand(wkNifMeGSkp);
		BrowseConfigFolderCommand = new RelayCommand(GBLifLCLsID);
		FilterSupportsCommand = new RelayCommand(IJUifRH0FKx);
		AddConfigCommand = new RelayCommand(waoif9ioRqt);
		ImportConfigCommand = new RelayCommand(rQvifxtiiMn);
		ExportConfigCommand = new RelayCommand(zdLifmtUmUp);
		MoveUpCommand = new RelayCommand(rDQifjpmutV);
		MoveDownCommand = new RelayCommand(LJJifNLkbsQ);
		PickSequentialCommand = new RelayCommand(R7bifG0viSW);
		PickFoundationsCommand = new RelayCommand(MexifhQAUWe);
		RemoveManualItemCommand = new RelayCommand(kHpifQVmmbv);
		ClearManualItemsCommand = new RelayCommand(F9aif6O7RAi);
		SetAllSectionsCommand = new RelayCommand(aSyifXRxYHo);
	}

	private static void NxWifssWn3E(object object_2)
	{
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	private void FKtifHmaHbY()
	{
		System.Windows.Application current = System.Windows.Application.Current;
		if (current == null)
		{
			return;
		}
		Dispatcher dispatcher = ((DispatcherObject)current).Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		dispatcher.Invoke((Action)(() =>
		{
			System.Windows.Application current2 = System.Windows.Application.Current;
			Window window = ((current2 != null) ? current2.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("MCD") ?? false;
					}
				}
				return true;
			}) : null);
			if (window != null)
			{
				window.Activate();
				window.Focus();
			}
		}));
	}

	private string ieMifURaaMh()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McdMongBang");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private void GBLifLCLsID(object object_2)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục lưu cấu hình";
		if (Directory.Exists(ConfigFolderPath))
		{
			folderBrowserDialog.SelectedPath = ConfigFolderPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			vivifidW7Ft();
			Nq0iflM8Rn8();
		}
	}

	private void VPsifCNbb9u()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McdMongBang"), "machine.json");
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

	private void vivifidW7Ft()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McdMongBang");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "machine.json");
			string contents = JsonSerializerHelper.McUnYeWLV6q(new { ConfigFolderPath });
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string n8difeMLDWb(string string_5)
	{
		if (string.IsNullOrEmpty(string_5))
		{
			string_5 = "Default";
		}
		return Path.Combine(ieMifURaaMh(), string_5 + ".json");
	}

	private void Nq0iflM8Rn8()
	{
		rgjiIsBX1YS = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = ieMifURaaMh();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				foreach (string path2 in files)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(path2));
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
			rgjiIsBX1YS = false;
		}
	}

	private void wkNifMeGSkp(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", "Cannot delete Default config.");
			return;
		}
		string path = n8difeMLDWb(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show("Confirm", "Delete configuration '" + SelectedConfigName + "'?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			Nq0iflM8Rn8();
			SelectedConfigName = "Default";
		}
	}

	private void waoif9ioRqt(object object_2)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateBeforeAdd);
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, "Template '" + SelectedConfigName + "' đã tồn tại. Bấm 'Cập Nhật' để lưu thay đổi.");
			return;
		}
		WX2if3lw5tW(null);
		Nq0iflM8Rn8();
		Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
	}

	private void rQvifxtiiMn(object object_2)
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "JSON Files (*.json)|*.json",
				Title = "Import Template"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				string fileName = openFileDialog.FileName;
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
				string text = n8difeMLDWb(fileNameWithoutExtension);
				string directoryName = Path.GetDirectoryName(text);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.Copy(fileName, text, overwrite: true);
				Nq0iflM8Rn8();
				twkiIUH60Be = fileNameWithoutExtension;
				E8liIH2jA50 = fileNameWithoutExtension;
				OnPropertyChanged("SelectedConfigName");
				OnPropertyChanged("SelectedConfigItem");
				lPjifT3cKI2();
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ImportedTemplate, fileNameWithoutExtension));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void zdLifmtUmUp(object object_2)
	{
		try
		{
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectTemplate);
				return;
			}
			WX2if3lw5tW(null);
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Filter = "JSON Files (*.json)|*.json",
				Title = "Export Template",
				FileName = SelectedConfigName + ".json"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				string text = n8difeMLDWb(SelectedConfigName);
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
					Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_ExportedTemplate, SelectedConfigName));
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void rDQifjpmutV(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				rgjiIsBX1YS = true;
				SavedConfigs.Move(num, num - 1);
				rgjiIsBX1YS = false;
			}
		}
	}

	private void LJJifNLkbsQ(object object_2)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				rgjiIsBX1YS = true;
				SavedConfigs.Move(num, num + 1);
				rgjiIsBX1YS = false;
			}
		}
	}

	private void kXSifccBfCF()
	{
		List<DimensionType> source = (from DimensionType x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x).ToList();
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		List<FamilySymbol> source2 = (from FamilySymbol x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x).ToList();
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		List<ViewFamilyType> source3 = (from ViewFamilyType x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(ViewFamilyType))
			where x.ViewFamily == ViewFamily.Detail
			orderby x.Name
			select x).ToList();
		SectionTypes = new ObservableCollection<ElementDisplayItem<ViewFamilyType>>(source3.Select((ViewFamilyType x) => new ElementDisplayItem<ViewFamilyType>(x.Name, x)));
		List<FamilySymbol> source4 = (from FamilySymbol x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.Name
			select x).ToList();
		BreakLineTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source4.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		List<SpotDimensionType> source5 = (from SpotDimensionType x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x).ToList();
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>(source5.Select((SpotDimensionType x) => new ElementDisplayItem<SpotDimensionType>(x.Name, x)));
		List<GraphicsStyle> source6 = (from x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().Where((GraphicsStyle gs) =>
			{
				if (gs.GraphicsStyleCategory.Id.Value == -2000051L)
				{
					return true;
				}
				return gs.GraphicsStyleCategory.Parent != null && gs.GraphicsStyleCategory.Parent.Id.Value == -2000051L;
			})
			orderby x.Name
			select x).ToList();
		LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source6.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		List<ViewSheet> source7 = (from ViewSheet x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(ViewSheet))
			orderby x.SheetNumber
			select x).ToList();
		Sheets = new ObservableCollection<ElementDisplayItem<ViewSheet>>(source7.Select((ViewSheet x) => new ElementDisplayItem<ViewSheet>(x.SheetNumber + " - " + x.Name, x)));
		List<ElementType> source8 = (from ElementType x in from x in new FilteredElementCollector(RvIiff5GSfs).OfClass(typeof(ElementType)).WhereElementIsElementType()
				where x.get_Parameter(BuiltInParameter.SYMBOL_FAMILY_NAME_PARAM)?.AsString() == "Viewport"
				select x
			orderby x.Name
			select x).ToList();
		ViewportTypes = new ObservableCollection<ElementDisplayItem<ElementType>>(source8.Select((ElementType x) => new ElementDisplayItem<ElementType>(x.Name, x)));
	}

	private void lPjifT3cKI2()
	{
		string path = n8difeMLDWb(SelectedConfigName);
		McdMongBangSettings oJARSrZhwDT = McdMongBangSettings.Load(path);
		IsAutoStacking = oJARSrZhwDT.IsAutoStacking;
		ModelGapPaper = ((oJARSrZhwDT.ModelGapPaper > 0.0) ? oJARSrZhwDT.ModelGapPaper : 2.5);
		ModelTextHeightPaper = ((oJARSrZhwDT.ModelTextHeightPaper > 0.0) ? oJARSrZhwDT.ModelTextHeightPaper : 5.5);
		ModelDimGapPaper = ((oJARSrZhwDT.ModelDimGapPaper > 0.0) ? oJARSrZhwDT.ModelDimGapPaper : 6.5);
		ModelDimOffsetPaper = ((oJARSrZhwDT.ModelDimOffsetPaper > 0.0) ? oJARSrZhwDT.ModelDimOffsetPaper : 3.0);
		TagElbowLengthPaper = ((oJARSrZhwDT.TagElbowLengthPaper > 0.0) ? oJARSrZhwDT.TagElbowLengthPaper : 12.0);
		CutLengthPaper = ((oJARSrZhwDT.CutLengthPaper > 0.0) ? oJARSrZhwDT.CutLengthPaper : 1.75);
		SupportTagOffsetRealMM = ((oJARSrZhwDT.SupportTagOffsetRealMM > 0.0) ? oJARSrZhwDT.SupportTagOffsetRealMM : 300.0);
		IsCreateDim = oJARSrZhwDT.IsCreateDim;
		IsCreateTagMainRebar = oJARSrZhwDT.IsCreateTagMainRebar;
		IsCreateTagExtraRebar = oJARSrZhwDT.IsCreateTagExtraRebar;
		IsCreateTagStirrup = oJARSrZhwDT.IsCreateTagStirrup;
		IsCreateSpotElevation = oJARSrZhwDT.IsCreateSpotElevation;
		IsCreateBreakLine = oJARSrZhwDT.IsCreateBreakLine;
		DimOffsetL1 = ((oJARSrZhwDT.DimOffsetL1 != 0.0) ? oJARSrZhwDT.DimOffsetL1 : 410.0);
		DimOffsetL2 = ((oJARSrZhwDT.DimOffsetL2 != 0.0) ? oJARSrZhwDT.DimOffsetL2 : 820.0);
		DimOffsetL3 = ((oJARSrZhwDT.DimOffsetL3 != 0.0) ? oJARSrZhwDT.DimOffsetL3 : 1200.0);
		FoundationHeightDimOffsetXMM = oJARSrZhwDT.FoundationHeightDimOffsetXMM;
		SkipMidZoneStirrups = oJARSrZhwDT.SkipMidZoneStirrups;
		TagOffsetX_Left = oJARSrZhwDT.TagOffsetX_Left;
		TagOffsetX_Mid = oJARSrZhwDT.TagOffsetX_Mid;
		TagOffsetX_Right = oJARSrZhwDT.TagOffsetX_Right;
		SideBarTagOffsetY = oJARSrZhwDT.SideBarTagOffsetY;
		TagShoulderLength = oJARSrZhwDT.TagShoulderLength;
		MainTopOffsetY = oJARSrZhwDT.MainTopOffsetY;
		MainBottomOffsetY = oJARSrZhwDT.MainBottomOffsetY;
		ExtraTopOffsetY = oJARSrZhwDT.ExtraTopOffsetY;
		ExtraBottomOffsetY = oJARSrZhwDT.ExtraBottomOffsetY;
		SameLayerExtraTopOffsetY = oJARSrZhwDT.SameLayerExtraTopOffsetY;
		SameLayerExtraBottomOffsetY = oJARSrZhwDT.SameLayerExtraBottomOffsetY;
		StirrupTagOffsetX = oJARSrZhwDT.StirrupTagOffsetX;
		StirrupTagOffsetY = ((oJARSrZhwDT.StirrupTagOffsetY != 0.0) ? oJARSrZhwDT.StirrupTagOffsetY : 410.0);
		IsCompareGeometry = oJARSrZhwDT.IsCompareGeometry;
		IsCompareMainRebar = oJARSrZhwDT.IsCompareMainRebar;
		IsCompareExtraRebar = oJARSrZhwDT.IsCompareExtraRebar;
		IsCompareStirrup = oJARSrZhwDT.IsCompareStirrup;
		IsCompareRebarNumber = oJARSrZhwDT.IsCompareRebarNumber;
		IsForceAllSections = oJARSrZhwDT.IsForceAllSections;
		SectionRatio1 = oJARSrZhwDT.SectionRatio1;
		SectionRatio2 = oJARSrZhwDT.SectionRatio2;
		SectionRatio3 = oJARSrZhwDT.SectionRatio3;
		UseSectionDistanceMode = oJARSrZhwDT.UseSectionDistanceMode;
		SectionDistanceLeftMM = oJARSrZhwDT.SectionDistanceLeftMM;
		SectionDistanceRightMM = oJARSrZhwDT.SectionDistanceRightMM;
		SectionCropOffsetTop = oJARSrZhwDT.SectionCropOffsetTop;
		SectionCropOffsetBottom = oJARSrZhwDT.SectionCropOffsetBottom;
		SectionCropOffsetSide = oJARSrZhwDT.SectionCropOffsetSide;
		SectionFarClipOffset = oJARSrZhwDT.SectionFarClipOffset;
		if (SectionTypes != null && SectionTypes.Any())
		{
			SelectedSectionType = SectionTypes.FirstOrDefault((ElementDisplayItem<ViewFamilyType> x) => x.DisplayName == oJARSrZhwDT.SelectedSectionTypeName) ?? SectionTypes.FirstOrDefault();
		}
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName == oJARSrZhwDT.SelectedDimensionTypeName) ?? DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> x) => x.DisplayName.Contains("BS - Linear 2.0mm F-0.8 Arial")) ?? DimensionTypes.FirstOrDefault();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == oJARSrZhwDT.SelectedTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
			SelectedTagTypeRight = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == oJARSrZhwDT.SelectedTagTypeName_Right) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_T_RT_SL&DK_BOT")) ?? TagTypes.FirstOrDefault();
			SelectedStirrupTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == oJARSrZhwDT.SelectedStirrupTagTypeName) ?? TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("A3_P_RT_DK&KC_MID")) ?? TagTypes.FirstOrDefault();
		}
		if (BreakLineTypes != null && BreakLineTypes.Any())
		{
			SelectedBreakLineType = BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == oJARSrZhwDT.SelectedBreakLineTypeName) ?? BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.Contains("1-20")) ?? BreakLineTypes.FirstOrDefault();
		}
		BreakLineOffsetMM = oJARSrZhwDT.BreakLineOffsetMM;
		if (SpotElevationTypes != null && SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName == oJARSrZhwDT.SelectedSpotElevationTypeName) ?? SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> x) => x.DisplayName.Contains("BS-2-Cao độ mặt đứng")) ?? SpotElevationTypes.FirstOrDefault();
		}
		SpotElevationOffsetXMM = oJARSrZhwDT.SpotElevationOffsetXMM;
		if (LineStyles != null && LineStyles.Any())
		{
			SelectedRebarEndLineStyle = LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName == oJARSrZhwDT.SelectedRebarEndLineStyleName) ?? LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName.Contains("<Thin Lines>")) ?? LineStyles.FirstOrDefault((ElementDisplayItem<GraphicsStyle> x) => x.DisplayName.Contains("Thin Lines")) ?? LineStyles.FirstOrDefault();
		}
		RebarEndLineLengthMM = oJARSrZhwDT.RebarEndLineLengthMM;
		IsCreateRebarEndSymbol = oJARSrZhwDT.IsCreateRebarEndSymbol;
		if (Sheets != null && Sheets.Any())
		{
			SelectedSheet = Sheets.FirstOrDefault((ElementDisplayItem<ViewSheet> x) => x.DisplayName == oJARSrZhwDT.SelectedSheetName) ?? Sheets.FirstOrDefault();
		}
		IsPlaceOnSheet = oJARSrZhwDT.IsPlaceOnSheet;
		IsAutoDetectSheet = oJARSrZhwDT.IsAutoDetectSheet;
		if (ViewportTypes != null && ViewportTypes.Any())
		{
			SelectedViewportType = ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName == oJARSrZhwDT.SelectedViewportTypeName) ?? ViewportTypes.FirstOrDefault((ElementDisplayItem<ElementType> x) => x.DisplayName.Contains("MC") || x.DisplayName.Contains("view")) ?? ViewportTypes.FirstOrDefault();
		}
		ViewportLabelOffsetMM = oJARSrZhwDT.ViewportLabelOffsetMM;
		IsCreateMcnWithTag = oJARSrZhwDT.IsCreateMcnWithTag;
		IsShowSupportSelection = oJARSrZhwDT.IsShowSupportSelection;
		IsPriorityFoundationSupport = oJARSrZhwDT.IsPriorityFoundationSupport;
		if (!string.IsNullOrEmpty(oJARSrZhwDT.SelectedMcnConfigName) && McnConfig != null)
		{
			McnConfig.SelectedConfigName = oJARSrZhwDT.SelectedMcnConfigName;
			McnConfig.SelectedConfigItem = oJARSrZhwDT.SelectedMcnConfigName;
		}
	}

	private void WX2if3lw5tW(object object_2)
	{
		try
		{
			McdMongBangSettings mcdMongBangSettings = new McdMongBangSettings
			{
				SelectedDimensionTypeName = SelectedDimensionType?.DisplayName,
				SelectedTagTypeName = SelectedTagType?.DisplayName,
				SelectedTagTypeName_Right = SelectedTagTypeRight?.DisplayName,
				SelectedStirrupTagTypeName = SelectedStirrupTagType?.DisplayName,
				IsAutoStacking = IsAutoStacking,
				ModelGapPaper = ModelGapPaper,
				ModelTextHeightPaper = ModelTextHeightPaper,
				ModelDimGapPaper = ModelDimGapPaper,
				ModelDimOffsetPaper = ModelDimOffsetPaper,
				TagElbowLengthPaper = TagElbowLengthPaper,
				CutLengthPaper = CutLengthPaper,
				SupportTagOffsetRealMM = SupportTagOffsetRealMM,
				IsCreateDim = IsCreateDim,
				IsCreateTagMainRebar = IsCreateTagMainRebar,
				IsCreateTagExtraRebar = IsCreateTagExtraRebar,
				IsCreateTagStirrup = IsCreateTagStirrup,
				IsCreateSpotElevation = IsCreateSpotElevation,
				IsCreateBreakLine = IsCreateBreakLine,
				DimOffsetL1 = DimOffsetL1,
				DimOffsetL2 = DimOffsetL2,
				DimOffsetL3 = DimOffsetL3,
				FoundationHeightDimOffsetXMM = FoundationHeightDimOffsetXMM,
				SkipMidZoneStirrups = SkipMidZoneStirrups,
				TagOffsetX_Left = TagOffsetX_Left,
				TagOffsetX_Mid = TagOffsetX_Mid,
				TagOffsetX_Right = TagOffsetX_Right,
				TagShoulderLength = TagShoulderLength,
				SideBarTagOffsetY = SideBarTagOffsetY,
				MainTopOffsetY = MainTopOffsetY,
				MainBottomOffsetY = MainBottomOffsetY,
				ExtraTopOffsetY = ExtraTopOffsetY,
				ExtraBottomOffsetY = ExtraBottomOffsetY,
				SameLayerExtraTopOffsetY = SameLayerExtraTopOffsetY,
				SameLayerExtraBottomOffsetY = SameLayerExtraBottomOffsetY,
				StirrupTagOffsetX = StirrupTagOffsetX,
				StirrupTagOffsetY = StirrupTagOffsetY,
				SelectedBreakLineTypeName = SelectedBreakLineType?.DisplayName,
				BreakLineOffsetMM = BreakLineOffsetMM,
				SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName,
				SpotElevationOffsetXMM = SpotElevationOffsetXMM,
				IsCreateRebarEndSymbol = IsCreateRebarEndSymbol,
				SelectedRebarEndLineStyleName = SelectedRebarEndLineStyle?.DisplayName,
				RebarEndLineLengthMM = RebarEndLineLengthMM,
				SelectedSectionTypeName = SelectedSectionType?.DisplayName,
				IsCompareGeometry = IsCompareGeometry,
				IsCompareMainRebar = IsCompareMainRebar,
				IsCompareExtraRebar = IsCompareExtraRebar,
				IsCompareStirrup = IsCompareStirrup,
				IsCompareRebarNumber = IsCompareRebarNumber,
				IsForceAllSections = IsForceAllSections,
				SectionRatio1 = SectionRatio1,
				SectionRatio2 = SectionRatio2,
				SectionRatio3 = SectionRatio3,
				UseSectionDistanceMode = UseSectionDistanceMode,
				SectionDistanceLeftMM = SectionDistanceLeftMM,
				SectionDistanceRightMM = SectionDistanceRightMM,
				SectionCropOffsetTop = SectionCropOffsetTop,
				SectionCropOffsetBottom = SectionCropOffsetBottom,
				SectionCropOffsetSide = SectionCropOffsetSide,
				SectionFarClipOffset = SectionFarClipOffset,
				IsPlaceOnSheet = IsPlaceOnSheet,
				IsAutoDetectSheet = IsAutoDetectSheet,
				SelectedSheetName = SelectedSheet?.DisplayName,
				SelectedViewportTypeName = SelectedViewportType?.DisplayName,
				ViewportLabelOffsetMM = ViewportLabelOffsetMM,
				IsCreateMcnWithTag = IsCreateMcnWithTag,
				IsShowSupportSelection = IsShowSupportSelection,
				IsPriorityFoundationSupport = IsPriorityFoundationSupport,
				SelectedMcnConfigName = McnConfig?.SelectedConfigName
			};
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				SelectedConfigName = "Default";
			}
			string path = n8difeMLDWb(SelectedConfigName);
			mcdMongBangSettings.Save(path);
			try
			{
				McnConfig?.SaveSettingsCommand?.Execute(null);
			}
			catch
			{
			}
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				Nq0iflM8Rn8();
			}
			if (object_2 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorSaveConfig + ex.Message);
		}
	}

	private void YBgifZsIROf(object object_2)
	{
		WX2if3lw5tW(null);
		IHcif8fKUWF.Request = RequestId.Execute;
		MJDif5cxch9.Raise();
	}

	private void AMFifP1eVnN(object object_2)
	{
		try
		{
			string text = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			if (!string.IsNullOrEmpty(executingAssembly.Location))
			{
				text = Path.GetDirectoryName(executingAssembly.Location);
			}
			if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(executingAssembly.CodeBase))
			{
				text = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(executingAssembly.CodeBase).Path));
			}
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = new string[2] { "McdMongBang_UserGuide.pdf", "McdMongBang_UserGuide.md" };
				string text2 = null;
				string path = Path.Combine("Features", "Annotation", "Dimension", "Foundation", "McdMongBang", "Resources");
				string text3 = Path.Combine(text, path);
				string text4 = Path.Combine(text, "Resources");
				string text5 = text;
				string[] array2 = array;
				foreach (string path2 in array2)
				{
					string text6 = Path.Combine(text3, path2);
					if (File.Exists(text6))
					{
						text2 = text6;
						break;
					}
					string text7 = Path.Combine(text4, path2);
					if (File.Exists(text7))
					{
						text2 = text7;
						break;
					}
					string text8 = Path.Combine(text5, path2);
					if (File.Exists(text8))
					{
						text2 = text8;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text2))
				{
					Process.Start(new ProcessStartInfo(text2)
					{
						UseShellExecute = true
					});
					return;
				}
				Autodesk.Revit.UI.TaskDialog.Show("Help", $"Không tìm thấy file hướng dẫn (.pdf hoặc .md).\nĐã tìm trong:\n{text3}\n{text4}\n{text5}");
			}
			else
			{
				Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_CannotDetermineToolDir);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorOpenGuide + ex.Message);
		}
	}

	private void IJUifRH0FKx(object object_2)
	{
		IHcif8fKUWF.Request = RequestId.FilterSupports;
		MJDif5cxch9.Raise();
	}

	public void WOHifJXhuch(UIDocument uidocument_1)
	{
		Document document = uidocument_1.Document;
		try
		{
			Autodesk.Revit.DB.View activeView = document.ActiveView;
			List<ElementId> list = (from a in McdMongBangSupportDetector.X5biSj8tN1C(document, activeView, SelectedFoundations)
				where a.IsSupport && a.eE0iS9YmV1u != null
				select a.eE0iS9YmV1u).Distinct().ToList();
			if (list.Count == 0)
			{
				FilterSupportStatus = "Không tìm thấy gối nào.";
				return;
			}
			List<ElementId> list2 = new List<ElementId>();
			foreach (ElementId item in list)
			{
				Element element = document.GetElement(item);
				if (element != null)
				{
					Category category = element.Category;
					if (category != null && (category.BuiltInCategory == BuiltInCategory.OST_StructuralColumns || category.BuiltInCategory == BuiltInCategory.OST_Columns))
					{
						list2.Add(item);
					}
				}
			}
			uidocument_1.Selection.SetElementIds(list);
			FilterSupportStatus = $"Da highlight {list.Count} goi. Dang cho chon...";
			try
			{
				SRu3qgRSCd7uFRQZb63j selectionFilter = new SRu3qgRSCd7uFRQZb63j();
				IList<Reference> list3 = uidocument_1.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chon cac goi cot muon GIU (nhan Finish hoac Esc khi xong)");
				SelectedSupportIds.Clear();
				foreach (Reference item2 in list3)
				{
					SelectedSupportIds.Add(item2.ElementId);
				}
				if (SelectedSupportIds.Count > 0)
				{
					RdHifDuw8T0(SelectedSupportIds);
					uidocument_1.Selection.SetElementIds(SelectedSupportIds.ToList());
					FilterSupportStatus = $"Da chon {SelectedSupportIds.Count}/{list.Count} goi. ({FilteredAnchors?.Count ?? 0} anchors)";
					FKtifHmaHbY();
				}
				else
				{
					FilteredAnchors = null;
					FilterSupportStatus = $"Khong chon goi nao. Su dung tat ca {list.Count} goi.";
					uidocument_1.Selection.SetElementIds(new List<ElementId>());
					FKtifHmaHbY();
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				FilterSupportStatus = "Da huy thao tac chon goi thu cong.";
				uidocument_1.Selection.SetElementIds(new List<ElementId>());
				FKtifHmaHbY();
			}
		}
		catch (Exception ex2)
		{
			Exception ex3 = ex2;
			System.Windows.Application current3 = System.Windows.Application.Current;
			if (((current3 == null) ? null : ((DispatcherObject)current3).Dispatcher) != null)
			{
				((DispatcherObject)System.Windows.Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					FilterSupportStatus = string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message);
				}));
			}
		}
	}

	public void RdHifDuw8T0(IEnumerable<ElementId> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		try
		{
			Autodesk.Revit.DB.View activeView = RvIiff5GSfs.ActiveView;
			List<DimensionAnchorPoint> list = new List<DimensionAnchorPoint>();
			foreach (ElementId item in ienumerable_0)
			{
				Element element = RvIiff5GSfs.GetElement(item);
				if (element != null)
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ min = boundingBoxXYZ.Min;
						XYZ max = boundingBoxXYZ.Max;
						double val = McdMongBangSupportDetector.W9CiS6khfB7(activeView, new XYZ(min.X, min.Y, (min.Z + max.Z) / 2.0));
						double val2 = McdMongBangSupportDetector.W9CiS6khfB7(activeView, new XYZ(max.X, max.Y, (min.Z + max.Z) / 2.0));
						double num = Math.Min(val, val2);
						double num2 = Math.Max(val, val2);
						list.Add(new DimensionAnchorPoint
						{
							U = num,
							IsSupport = true,
							eE0iS9YmV1u = item,
							rWniSMhIWx5 = new XYZ(num, 0.0, 0.0)
						});
						list.Add(new DimensionAnchorPoint
						{
							U = num2,
							IsSupport = true,
							eE0iS9YmV1u = item,
							rWniSMhIWx5 = new XYZ(num2, 0.0, 0.0)
						});
					}
				}
			}
			List<DimensionAnchorPoint> list2 = (from a in McdMongBangSupportDetector.X5biSj8tN1C(RvIiff5GSfs, activeView, SelectedFoundations)
				where !a.IsSupport
				select a).ToList();
			if (list2.Count > 0)
			{
				double D32RSfVtjTM = list2.Min((DimensionAnchorPoint a) => a.U);
				double HWhRSIvtv69 = list2.Max((DimensionAnchorPoint a) => a.U);
				list.AddRange(list2.Where((DimensionAnchorPoint a) => !(Math.Abs(a.U - D32RSfVtjTM) >= 0.1) || Math.Abs(a.U - HWhRSIvtv69) < 0.1));
			}
			FilteredAnchors = list.OrderBy((DimensionAnchorPoint a) => a.U).ToList();
			FilterSupportStatus = $"Da chon {SelectedSupportIds.Count} goi. ({FilteredAnchors.Count} anchors)";
			dNTifb8tf9e(FilteredAnchors);
		}
		catch (Exception ex)
		{
			FilterSupportStatus = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	private void dNTifb8tf9e(List<DimensionAnchorPoint> list_2)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return;
		}
		List<kubtUXRSipcY7DW2HyYo> list = new List<kubtUXRSipcY7DW2HyYo>();
		List<kubtUXRSipcY7DW2HyYo> list2 = new List<kubtUXRSipcY7DW2HyYo>();
		foreach (IGrouping<ElementId, DimensionAnchorPoint> item in from a in list_2.Where((DimensionAnchorPoint a) => a.IsSupport && a.eE0iS9YmV1u != null).ToList()
			group a by a.eE0iS9YmV1u)
		{
			List<double> source = item.Select((DimensionAnchorPoint a) => a.U).ToList();
			double num = source.Min();
			double num2 = source.Max();
			double double_ = (num + num2) / 2.0;
			double double_2 = Math.Abs(num2 - num) * 304.8;
			list2.Add(new kubtUXRSipcY7DW2HyYo(ManualGeometryType.Support, double_2, double_, num, num2));
		}
		list2 = list2.OrderBy((kubtUXRSipcY7DW2HyYo s) => s.CenterU).ToList();
		double num3 = list_2.Min((DimensionAnchorPoint a) => a.U);
		double num4 = list_2.Max((DimensionAnchorPoint a) => a.U);
		double num5 = num3;
		foreach (kubtUXRSipcY7DW2HyYo item2 in list2)
		{
			if (!(item2.StartU - num5 <= 0.05))
			{
				double num6 = num5;
				double startU = item2.StartU;
				double double_3 = (num6 + startU) / 2.0;
				double double_4 = (startU - num6) * 304.8;
				list.Add(new kubtUXRSipcY7DW2HyYo(ManualGeometryType.Span, double_4, double_3, num6, startU));
			}
			list.Add(item2);
			num5 = item2.EndU;
		}
		if (!(num4 - num5 <= 0.05))
		{
			double num7 = num5;
			double num8 = num4;
			double double_5 = (num7 + num8) / 2.0;
			double double_6 = (num8 - num7) * 304.8;
			list.Add(new kubtUXRSipcY7DW2HyYo(ManualGeometryType.Span, double_6, double_5, num7, num8));
		}
		ManualItems.Clear();
		foreach (kubtUXRSipcY7DW2HyYo item3 in list)
		{
			ManualItems.Add(item3);
		}
		IsUseManualGeometry = true;
	}

	private void DYpifvSlcYW(object object_2)
	{
		IHcif8fKUWF.Request = RequestId.PickSupport;
		MJDif5cxch9.Raise();
	}

	private void hiVifBTAbnq(object object_2)
	{
		IHcif8fKUWF.Request = RequestId.PickSpan;
		MJDif5cxch9.Raise();
	}

	private void R7bifG0viSW(object object_2)
	{
		IHcif8fKUWF.Request = RequestId.PickSequential;
		MJDif5cxch9.Raise();
	}

	private void MexifhQAUWe(object object_2)
	{
		IHcif8fKUWF.Request = RequestId.PickFoundations;
		MJDif5cxch9.Raise();
	}

	private void xxGifwM7Pcu(ManualGeometryType manualGeometryType_0, string string_5)
	{
		try
		{
			Window window = System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			});
			window?.Hide();
			XYZ xyz_ = A2Xif29TyWs.Selection.PickPoint("Pick điểm BẮT ĐẦU " + string_5);
			XYZ xyz_2 = A2Xif29TyWs.Selection.PickPoint("Pick điểm KẾT THÚC " + string_5);
			Autodesk.Revit.DB.View activeView = RvIiff5GSfs.ActiveView;
			double num = McdMongBangSupportDetector.W9CiS6khfB7(activeView, xyz_);
			double num2 = McdMongBangSupportDetector.W9CiS6khfB7(activeView, xyz_2);
			double double_ = Math.Abs(num - num2) * 304.8;
			double double_2 = (num + num2) / 2.0;
			kubtUXRSipcY7DW2HyYo item = new kubtUXRSipcY7DW2HyYo(manualGeometryType_0, double_, double_2, Math.Min(num, num2), Math.Max(num, num2));
			ManualItems.Add(item);
			hcXifrIHxDk();
			window?.Show();
			FKtifHmaHbY();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			})?.Show();
			FKtifHmaHbY();
		}
		catch (Exception ex2)
		{
			System.Windows.Application.Current.Windows.OfType<Window>().FirstOrDefault((Window w) =>
			{
				if (!w.IsActive)
				{
					string title = w.Title;
					if (title == null || !title.Contains("AutoDim"))
					{
						return w.Title?.Contains("Mcd") ?? false;
					}
				}
				return true;
			})?.Show();
			Autodesk.Revit.UI.TaskDialog.Show("Error", Strings.Common_Msg_ErrorPick + ex2.Message);
		}
	}

	private void kHpifQVmmbv(object object_2)
	{
		if (object_2 is kubtUXRSipcY7DW2HyYo item)
		{
			ManualItems.Remove(item);
		}
	}

	private void F9aif6O7RAi(object object_2)
	{
		ManualItems.Clear();
	}

	private void hcXifrIHxDk()
	{
		List<kubtUXRSipcY7DW2HyYo> list = ManualItems.OrderBy((kubtUXRSipcY7DW2HyYo x) => x.CenterU).ToList();
		ManualItems.Clear();
		foreach (kubtUXRSipcY7DW2HyYo item in list)
		{
			ManualItems.Add(item);
		}
	}

	private void aSyifXRxYHo(object object_2)
	{
		object obj;
		if (object_2 != null)
		{
			obj = object_2.ToString();
			if (obj != null)
			{
				goto IL_000c;
			}
		}
		else
		{
			obj = null;
		}
		obj = "3";
		goto IL_000c;
		IL_000c:
		string text = (string)obj;
		if (ManualItems == null)
		{
			return;
		}
		foreach (kubtUXRSipcY7DW2HyYo item in ManualItems.Where((kubtUXRSipcY7DW2HyYo i) => i.IsSpan))
		{
			switch (text)
			{
			case "1":
			case "Mid":
				item.dktRSeAl6Eq(1);
				break;
			case "3":
				item.dktRSeAl6Eq(3);
				break;
			case "0":
			case "None":
				item.dktRSeAl6Eq(0);
				break;
			}
		}
	}

	internal static bool X74ZnOQsp29Hc4qQRnch()
	{
		return oQyRoEQsdNwL9LoI42ey == null;
	}
}
