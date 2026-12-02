using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Localization;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Slab;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class StairDetailingViewModel : ObservableObject
{
	private sealed class Rc4UWYZ0JOqpVXY47qBS
	{
		[CompilerGenerated]
		private StairLandingBeam e7jZ0Do7Tas;

		[CompilerGenerated]
		private Element zfGZ0bKLcR5;

		[CompilerGenerated]
		private double DbVZ0vYte3s;

		[CompilerGenerated]
		private double ydaZ0Banm83;

		[CompilerGenerated]
		private double yc9Z0GSBNrV;

		[CompilerGenerated]
		private double ox9Z0hZy2PL;

		[CompilerGenerated]
		private double XSXZ0wmqKU9;

		[CompilerGenerated]
		private double cAnZ0Q0pBB4;

		[CompilerGenerated]
		private double dNNZ06AfmjO;

		private static object FKsGbkXfoBt2OZCXXXCU;

		public StairLandingBeam Beam
		{
			[CompilerGenerated]
			get
			{
				return e7jZ0Do7Tas;
			}
			[CompilerGenerated]
			set
			{
				e7jZ0Do7Tas = value;
			}
		}

		public Element ProjectBeam
		{
			[CompilerGenerated]
			get
			{
				return zfGZ0bKLcR5;
			}
			[CompilerGenerated]
			set
			{
				zfGZ0bKLcR5 = value;
			}
		}

		public double EdgeStationFeet
		{
			[CompilerGenerated]
			get
			{
				return DbVZ0vYte3s;
			}
			[CompilerGenerated]
			set
			{
				DbVZ0vYte3s = value;
			}
		}

		public double OuterStationFeet
		{
			[CompilerGenerated]
			get
			{
				return ydaZ0Banm83;
			}
			[CompilerGenerated]
			set
			{
				ydaZ0Banm83 = value;
			}
		}

		public double TopElevationFeet
		{
			[CompilerGenerated]
			get
			{
				return yc9Z0GSBNrV;
			}
			[CompilerGenerated]
			set
			{
				yc9Z0GSBNrV = value;
			}
		}

		public double BottomElevationFeet
		{
			[CompilerGenerated]
			get
			{
				return ox9Z0hZy2PL;
			}
			[CompilerGenerated]
			set
			{
				ox9Z0hZy2PL = value;
			}
		}

		public double BeamProfileStationMm
		{
			[CompilerGenerated]
			get
			{
				return XSXZ0wmqKU9;
			}
			[CompilerGenerated]
			set
			{
				XSXZ0wmqKU9 = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return cAnZ0Q0pBB4;
			}
			[CompilerGenerated]
			set
			{
				cAnZ0Q0pBB4 = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return dNNZ06AfmjO;
			}
			[CompilerGenerated]
			set
			{
				dNNZ06AfmjO = value;
			}
		}

		public bool IsProjectBeam => ProjectBeam != null;

		internal static bool l8lpyAXfk2TT4LqiP8Ku()
		{
			return FKsGbkXfoBt2OZCXXXCU == null;
		}
	}

	private class wFVXmfZ0r8UvDDuIuc3P : IEqualityComparer<XYZ>
	{
		private double DbkZ0XHFNG6;

		internal static object oFwXh9XfFImots9YWEpv;

		public wFVXmfZ0r8UvDDuIuc3P(double double_1)
		{
			DbkZ0XHFNG6 = double_1;
		}

		public bool Equals(XYZ x, XYZ y)
		{
			return x.DistanceTo(y) < DbkZ0XHFNG6;
		}

		public int GetHashCode(XYZ obj)
		{
			return 0;
		}

		internal static bool V5sENvXfYdMjgnKZvJ43()
		{
			return oFwXh9XfFImots9YWEpv == null;
		}
	}

	private sealed class pHUMrbZ00mcNg8V5PnoX
	{
		public StairRebarSegment OuaZ0IJOijE;

		public XYZ U;

		public XYZ V;

		public double na5Z0yuBP4q;

		public double ltlZ0SAXH5v;

		public double CehZ0WjtgXr;

		public double T1;

		public double Z;

		internal static object yJXjcyXfpWWFb92uNGk8;

		public double Length => ltlZ0SAXH5v - na5Z0yuBP4q;

		public XYZ eGUZ02JTMn9(double double_3, double double_4)
		{
			return U * double_3 + V * double_4;
		}

		public bool T9JZ0fBR40V(XYZ xyz_0, double double_3)
		{
			XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
			double num = xYZ.DotProduct(U);
			double num2 = xYZ.DotProduct(V);
			if (num < na5Z0yuBP4q - double_3 || !(num <= ltlZ0SAXH5v + double_3) || !(num2 >= CehZ0WjtgXr - double_3))
			{
				return false;
			}
			return num2 <= T1 + double_3;
		}

		public IEnumerable<XYZ> Corners()
		{
			yield return eGUZ02JTMn9(na5Z0yuBP4q, CehZ0WjtgXr);
			yield return eGUZ02JTMn9(ltlZ0SAXH5v, CehZ0WjtgXr);
			yield return eGUZ02JTMn9(ltlZ0SAXH5v, T1);
			yield return eGUZ02JTMn9(na5Z0yuBP4q, T1);
		}

		internal static bool o6MyLaXfttlaRc01mlVI()
		{
			return yJXjcyXfpWWFb92uNGk8 == null;
		}
	}

	private enum CanvasDragKind
	{
		None,
		Bar,
		TrimStart,
		TrimEnd
	}

	private sealed class K6WcK5Z08SRoESBRUffE
	{
		public CanvasDragKind Kind;

		public Point rTXZ05JuTig;

		public StairRebarLine Rebar;

		public int FT9Z0uLLcv7;

		public XYZ NSLZ016YAyl;

		public double lK6Z07tWD9F;

		public StairRebarSegment lscZ0O7C4aR;

		public Curve VteZ0q8ON5R;

		public XYZ SyrZ0gwAwYv;

		public double V3SZ0a2UwIV;

		public double HokZ0K0OEtU;

		private static object F8rDpaXIHoOZ8IvGqoBU;

		internal static bool HH3ws8XIU1F4MykjR715()
		{
			return F8rDpaXIHoOZ8IvGqoBU == null;
		}
	}

	private Autodesk.Revit.DB.Transform HCIHFAh6h8R;

	private static readonly Brush WG2HFFsHJJm;

	private int OTZHFYdFSkL = -1;

	private StairSectionInfo KhpHFdpmont;

	private StairRebarLine xjMHFp85jJr;

	private System.Windows.Point? Kq5HFtjiPG5;

	private System.Windows.Rect? DNeHFzb4IJK;

	private readonly Document T8FHYVx6KNK;

	private readonly UIDocument qLwHYnh7fFv;

	private readonly object mCeHYs6wqI3;

	private readonly StairDetailingExternalEventHandler SPaHYHSBBXc;

	private object SJXHYUliBAr;

	private object D8rHYLackZe;

	private bool gaNHYCk0fr6;

	[CompilerGenerated]
	private bool LHOHYitRHJe;

	[CompilerGenerated]
	private bool fuvHYeNIVak;

	[CompilerGenerated]
	private bool BJOHYlejk33;

	[CompilerGenerated]
	private bool EBOHYMAFOCt;

	[CompilerGenerated]
	private bool jk0HY9a4MiO;

	[CompilerGenerated]
	private bool JsYHYxapgvg;

	[CompilerGenerated]
	private ElementId NT2HYmA6QGG;

	private StairGeometryInfo fT0HYjwjijg = new StairGeometryInfo();

	private bool hULHYNOBVpi;

	private bool pW7HYcBt5Yv = true;

	private bool OryHYTSTwex = true;

	private bool HmQHY3pY6mg = true;

	[CompilerGenerated]
	private ObservableCollection<string> HgOHYZnLKHi = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<StairNamedElementItem> vGoHYPGfRDb = new ObservableCollection<StairNamedElementItem>();

	private StairNamedElementItem XwXHYRcHIIY;

	[CompilerGenerated]
	private BeamRelayCommand phFHYJU3I2F;

	[CompilerGenerated]
	private BeamRelayCommand L5bHYD8DaE2;

	[CompilerGenerated]
	private BeamRelayCommand J94HYb6eIiI;

	[CompilerGenerated]
	private BeamRelayCommand nkuHYvuyoCE;

	[CompilerGenerated]
	private BeamRelayCommand CrMHYB8WisK;

	[CompilerGenerated]
	private BeamRelayCommand AarHYGhOE6J;

	[CompilerGenerated]
	private BeamRelayCommand K52HYhd6PeE;

	[CompilerGenerated]
	private BeamRelayCommand pfTHYwlj9ZE;

	[CompilerGenerated]
	private BeamRelayCommand fl3HYQhkCYk;

	private ObservableCollection<StairRebarSegmentItem> iVKHY6L9qja = new ObservableCollection<StairRebarSegmentItem>();

	private ObservableCollection<StairRebarLine> XrQHYrRx6mv = new ObservableCollection<StairRebarLine>();

	private ObservableCollection<StairRebarSegment> vncHYXneAt6 = new ObservableCollection<StairRebarSegment>();

	private List<XYZ> vkOHY0ESRKy = new List<XYZ>();

	[CompilerGenerated]
	private ICollectionView PWFHY22biis;

	[CompilerGenerated]
	private ICollectionView zDHHYfsFdZM;

	private StairSectionInfo tmIHYIIBPe2;

	private StairRebarLine eHGHYyJpyb6;

	private readonly ObservableCollection<StairRebarSegmentEditItem> LGSHYSL0PqQ = new ObservableCollection<StairRebarSegmentEditItem>();

	private double zuBHYWPEuV8;

	[CompilerGenerated]
	private BeamRelayCommand HbYHY8KKA8w;

	[CompilerGenerated]
	private BeamRelayCommand lxoHY5q2aq9;

	[CompilerGenerated]
	private BeamRelayCommand t5vHYuBmJ5x;

	[CompilerGenerated]
	private BeamRelayCommand gIOHY14v75X;

	[CompilerGenerated]
	private BeamRelayCommand wAEHY7RkQUI;

	private readonly Dictionary<string, StairRebarOverride> e8LHYOnnA28 = new Dictionary<string, StairRebarOverride>();

	private string TguHYqegvsa;

	[CompilerGenerated]
	private readonly ICommand vHXHYgNAH2A;

	private bool mbMHYaeIOkg = true;

	private string MK7HYK3wBlL = "";

	private List<XYZ> s2SHYEVNEpt = new List<XYZ>();

	private List<XYZ> TKDHY451NsA = new List<XYZ>();

	private static string bfXHYoKKajR;

	private bool DtpHYk46O14 = true;

	[CompilerGenerated]
	private BeamRelayCommand nlXHYAiFFjH;

	private bool d6gHYFcV2Qu;

	private bool rglHYYWNsnm = true;

	private bool fH5HYdCqcqh;

	private Model3D zeoHYpMXPaC;

	private string aUxHYtTADFo = "";

	private static readonly System.Windows.Media.Color ONWHYzFiADF;

	private static readonly System.Windows.Media.Color xNNHdVSjL4g;

	private static readonly System.Windows.Media.Color oBJHdnnWApY;

	private static readonly System.Windows.Media.Color jKvHdscNyDD;

	private static readonly System.Windows.Media.Color SDEHdHBgu3C;

	private static readonly System.Windows.Media.Color VgYHdU1Y5ja;

	private static readonly System.Windows.Media.Color CDgHdLuN7yw;

	private static readonly System.Windows.Media.Color gJFHdCbwRC2;

	private static readonly System.Windows.Media.Color O3eHdiWsy3X;

	private K6WcK5Z08SRoESBRUffE IZMHdePPr1w;

	private StairSectionInfo wKZHdltiLnZ;

	private double VSuHdMZdkxQ = 1.0;

	private double KrvHd95s1ru;

	private double YfwHdx4v2Au;

	private StairRebarSegment ctcHdmbcV1V;

	[CompilerGenerated]
	private BeamRelayCommand NVJHdjUWA5g;

	[CompilerGenerated]
	private BeamRelayCommand ND5HdNNA48n;

	private static readonly System.Windows.Media.Color[] H5THdcN48jw;

	private static readonly System.Windows.Media.Color JCUHdT0nV2d;

	private static readonly System.Windows.Media.Color ttBHd3Z7Dgy;

	private bool selHdZyZHVR = true;

	[CompilerGenerated]
	private readonly int[] h1cHdPxev6a = new int[3] { 1, 2, 3 };

	private static object BX6eh1wNt8G43yC4dpF0;

	public StairDetailingModel Model => (StairDetailingModel)mCeHYs6wqI3;

	public bool ShouldPickFromSection
	{
		[CompilerGenerated]
		get
		{
			return LHOHYitRHJe;
		}
		[CompilerGenerated]
		set
		{
			LHOHYitRHJe = value;
		}
	}

	public bool ShouldCreateRebar
	{
		[CompilerGenerated]
		get
		{
			return fuvHYeNIVak;
		}
		[CompilerGenerated]
		set
		{
			fuvHYeNIVak = value;
		}
	}

	public bool ShouldSwitchView
	{
		[CompilerGenerated]
		get
		{
			return BJOHYlejk33;
		}
		[CompilerGenerated]
		set
		{
			BJOHYlejk33 = value;
		}
	}

	public bool ShouldAutoScan
	{
		[CompilerGenerated]
		get
		{
			return EBOHYMAFOCt;
		}
		[CompilerGenerated]
		set
		{
			EBOHYMAFOCt = value;
		}
	}

	public bool ShouldPickWidth
	{
		[CompilerGenerated]
		get
		{
			return jk0HY9a4MiO;
		}
		[CompilerGenerated]
		set
		{
			jk0HY9a4MiO = value;
		}
	}

	public bool ShouldPickStairEdges
	{
		[CompilerGenerated]
		get
		{
			return JsYHYxapgvg;
		}
		[CompilerGenerated]
		set
		{
			JsYHYxapgvg = value;
		}
	}

	public ElementId TargetViewId
	{
		[CompilerGenerated]
		get
		{
			return NT2HYmA6QGG;
		}
		[CompilerGenerated]
		set
		{
			NT2HYmA6QGG = value;
		}
	}

	public StairGeometryInfo GeometryInfo => fT0HYjwjijg;

	public bool ShowOutlineDim
	{
		get
		{
			return hULHYNOBVpi;
		}
		set
		{
			hULHYNOBVpi = value;
			OnPropertyChanged("ShowOutlineDim");
			UpdateCanvas();
		}
	}

	public bool ShowLongitudinalRebar
	{
		get
		{
			return pW7HYcBt5Yv;
		}
		set
		{
			pW7HYcBt5Yv = value;
			OnPropertyChanged("ShowLongitudinalRebar");
			UpdateCanvas();
		}
	}

	public bool ShowDistributionRebar
	{
		get
		{
			return OryHYTSTwex;
		}
		set
		{
			OryHYTSTwex = value;
			OnPropertyChanged("ShowDistributionRebar");
			UpdateCanvas();
		}
	}

	public bool ShowSupportBeams
	{
		get
		{
			return HmQHY3pY6mg;
		}
		set
		{
			HmQHY3pY6mg = value;
			OnPropertyChanged("ShowSupportBeams");
			UpdateCanvas();
		}
	}

	public ObservableCollection<string> BarDiameters
	{
		[CompilerGenerated]
		get
		{
			return HgOHYZnLKHi;
		}
		[CompilerGenerated]
		set
		{
			HgOHYZnLKHi = value;
		}
	}

	public ObservableCollection<StairNamedElementItem> AvailableViews
	{
		[CompilerGenerated]
		get
		{
			return vGoHYPGfRDb;
		}
		[CompilerGenerated]
		set
		{
			vGoHYPGfRDb = value;
		}
	}

	public StairNamedElementItem SelectedView
	{
		get
		{
			return XwXHYRcHIIY;
		}
		set
		{
			XwXHYRcHIIY = value;
			OnPropertyChanged("SelectedView");
		}
	}

	public BeamRelayCommand PickFromSectionViewCommand
	{
		[CompilerGenerated]
		get
		{
			return phFHYJU3I2F;
		}
		[CompilerGenerated]
		set
		{
			phFHYJU3I2F = value;
		}
	}

	public BeamRelayCommand ClearSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return L5bHYD8DaE2;
		}
		[CompilerGenerated]
		set
		{
			L5bHYD8DaE2 = value;
		}
	}

	public BeamRelayCommand SwitchViewCommand
	{
		[CompilerGenerated]
		get
		{
			return J94HYb6eIiI;
		}
		[CompilerGenerated]
		set
		{
			J94HYb6eIiI = value;
		}
	}

	public BeamRelayCommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return nkuHYvuyoCE;
		}
		[CompilerGenerated]
		set
		{
			nkuHYvuyoCE = value;
		}
	}

	public BeamRelayCommand DeletePickedSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return CrMHYB8WisK;
		}
		[CompilerGenerated]
		set
		{
			CrMHYB8WisK = value;
		}
	}

	public BeamRelayCommand AutoScanViewCommand
	{
		[CompilerGenerated]
		get
		{
			return AarHYGhOE6J;
		}
		[CompilerGenerated]
		set
		{
			AarHYGhOE6J = value;
		}
	}

	public BeamRelayCommand PickStairEdgesCommand
	{
		[CompilerGenerated]
		get
		{
			return K52HYhd6PeE;
		}
		[CompilerGenerated]
		set
		{
			K52HYhd6PeE = value;
		}
	}

	public BeamRelayCommand DeleteRebarItemCommand
	{
		[CompilerGenerated]
		get
		{
			return pfTHYwlj9ZE;
		}
		[CompilerGenerated]
		set
		{
			pfTHYwlj9ZE = value;
		}
	}

	public BeamRelayCommand PickWidthCommand
	{
		[CompilerGenerated]
		get
		{
			return fl3HYQhkCYk;
		}
		[CompilerGenerated]
		set
		{
			fl3HYQhkCYk = value;
		}
	}

	public ObservableCollection<StairRebarSegmentItem> RebarItems => iVKHY6L9qja;

	public ObservableCollection<StairRebarLine> LongitudinalRebarList => XrQHYrRx6mv;

	public ObservableCollection<StairRebarSegment> DistributionSegments => vncHYXneAt6;

	public ICollectionView DistSegmentsView
	{
		[CompilerGenerated]
		get
		{
			return PWFHY22biis;
		}
		[CompilerGenerated]
		private set
		{
			PWFHY22biis = value;
		}
	}

	public ICollectionView LonRebarView
	{
		[CompilerGenerated]
		get
		{
			return zDHHYfsFdZM;
		}
		[CompilerGenerated]
		private set
		{
			zDHHYfsFdZM = value;
		}
	}

	public StairSectionInfo SelectedSection
	{
		get
		{
			return tmIHYIIBPe2;
		}
		set
		{
			tmIHYIIBPe2 = value;
			UpdateCanvas();
			ICollectionView distSegmentsView = DistSegmentsView;
			if (distSegmentsView != null)
			{
				distSegmentsView.Refresh();
			}
			ICollectionView lonRebarView = LonRebarView;
			if (lonRebarView != null)
			{
				lonRebarView.Refresh();
			}
			OnPropertyChanged("SelectedSection");
		}
	}

	public StairRebarLine SelectedRebar
	{
		get
		{
			return eHGHYyJpyb6;
		}
		set
		{
			eHGHYyJpyb6 = value;
			OnPropertyChanged("SelectedRebar");
			OnPropertyChanged("HasSelectedRebar");
			UpdateCanvas();
		}
	}

	public bool HasSelectedRebar => eHGHYyJpyb6 != null;

	public ObservableCollection<StairRebarSegmentEditItem> SelectedRebarSegments => LGSHYSL0PqQ;

	public double SelectedRebarTotalMm
	{
		get
		{
			return zuBHYWPEuV8;
		}
		private set
		{
			zuBHYWPEuV8 = value;
			OnPropertyChanged("SelectedRebarTotalMm");
		}
	}

	public BeamRelayCommand ResetSelectedRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return HbYHY8KKA8w;
		}
		[CompilerGenerated]
		private set
		{
			HbYHY8KKA8w = value;
		}
	}

	public BeamRelayCommand FlipSelectedBendCommand
	{
		[CompilerGenerated]
		get
		{
			return lxoHY5q2aq9;
		}
		[CompilerGenerated]
		private set
		{
			lxoHY5q2aq9 = value;
		}
	}

	public BeamRelayCommand ApplyToGroupCommand
	{
		[CompilerGenerated]
		get
		{
			return t5vHYuBmJ5x;
		}
		[CompilerGenerated]
		private set
		{
			t5vHYuBmJ5x = value;
		}
	}

	public BeamRelayCommand ResetAllOverridesCommand
	{
		[CompilerGenerated]
		get
		{
			return gIOHY14v75X;
		}
		[CompilerGenerated]
		private set
		{
			gIOHY14v75X = value;
		}
	}

	public BeamRelayCommand ResetViewCommand
	{
		[CompilerGenerated]
		get
		{
			return wAEHY7RkQUI;
		}
		[CompilerGenerated]
		private set
		{
			wAEHY7RkQUI = value;
		}
	}

	public ICommand FlipZBendCommand
	{
		[CompilerGenerated]
		get
		{
			return vHXHYgNAH2A;
		}
	}

	public bool ShowOnlyViewsOnSheet
	{
		get
		{
			return mbMHYaeIOkg;
		}
		set
		{
			mbMHYaeIOkg = value;
			zIjHk52NvAD();
			OnPropertyChanged("ShowOnlyViewsOnSheet");
		}
	}

	public string ViewFilterText
	{
		get
		{
			return MK7HYK3wBlL;
		}
		set
		{
			MK7HYK3wBlL = value;
			zIjHk52NvAD();
			OnPropertyChanged("ViewFilterText");
		}
	}

	public bool AutoLinkLandings
	{
		get
		{
			return DtpHYk46O14;
		}
		set
		{
			if (DtpHYk46O14 != value)
			{
				DtpHYk46O14 = value;
				OnPropertyChanged("AutoLinkLandings");
				m7KHAyfCTqC();
				UpdateCanvas();
			}
		}
	}

	public BeamRelayCommand ReapplyLandingLinksCommand
	{
		[CompilerGenerated]
		get
		{
			return nlXHYAiFFjH;
		}
		[CompilerGenerated]
		private set
		{
			nlXHYAiFFjH = value;
		}
	}

	public bool Is3DMode
	{
		get
		{
			return d6gHYFcV2Qu;
		}
		set
		{
			if (d6gHYFcV2Qu != value)
			{
				d6gHYFcV2Qu = value;
				OnPropertyChanged("Is3DMode");
				if (value)
				{
					NgBHA8T8t6H();
				}
			}
		}
	}

	public bool Show3DConcrete
	{
		get
		{
			return rglHYYWNsnm;
		}
		set
		{
			if (rglHYYWNsnm != value)
			{
				rglHYYWNsnm = value;
				OnPropertyChanged("Show3DConcrete");
				if (d6gHYFcV2Qu)
				{
					NgBHA8T8t6H();
				}
			}
		}
	}

	public bool Focus3DSelectedSection
	{
		get
		{
			return fH5HYdCqcqh;
		}
		set
		{
			if (fH5HYdCqcqh != value)
			{
				fH5HYdCqcqh = value;
				OnPropertyChanged("Focus3DSelectedSection");
				if (d6gHYFcV2Qu)
				{
					NgBHA8T8t6H();
				}
			}
		}
	}

	public Model3D Stair3DScene
	{
		get
		{
			return zeoHYpMXPaC;
		}
		private set
		{
			zeoHYpMXPaC = value;
			OnPropertyChanged("Stair3DScene");
		}
	}

	public string Stair3DInfo
	{
		get
		{
			return aUxHYtTADFo;
		}
		private set
		{
			aUxHYtTADFo = value;
			OnPropertyChanged("Stair3DInfo");
		}
	}

	public bool IsCanvasDragging => IZMHdePPr1w != null;

	public StairRebarSegment SelectedDistSegment
	{
		get
		{
			return ctcHdmbcV1V;
		}
		set
		{
			if (ctcHdmbcV1V != value)
			{
				ctcHdmbcV1V = value;
				OnPropertyChanged("SelectedDistSegment");
				OnPropertyChanged("HasSelectedDistSegment");
				UpdateCanvas();
			}
		}
	}

	public bool HasSelectedDistSegment => ctcHdmbcV1V != null;

	public BeamRelayCommand ResetDistTrimCommand
	{
		[CompilerGenerated]
		get
		{
			return NVJHdjUWA5g;
		}
		[CompilerGenerated]
		private set
		{
			NVJHdjUWA5g = value;
		}
	}

	public BeamRelayCommand ApplyDistTrimToLayerCommand
	{
		[CompilerGenerated]
		get
		{
			return ND5HdNNA48n;
		}
		[CompilerGenerated]
		private set
		{
			ND5HdNNA48n = value;
		}
	}

	public bool ColorPerBar
	{
		get
		{
			return selHdZyZHVR;
		}
		set
		{
			if (selHdZyZHVR != value)
			{
				selHdZyZHVR = value;
				OnPropertyChanged("ColorPerBar");
				OVVHFn6Bsa5();
				UpdateCanvas();
			}
		}
	}

	public int[] TreadBarCountOptions
	{
		[CompilerGenerated]
		get
		{
			return h1cHdPxev6a;
		}
	}

	internal bool IsZigzagStair
	{
		get
		{
			object obj = mCeHYs6wqI3;
			if (obj == null || ((StairDetailingModel)obj).CurrentStair?.IsZigzag != true)
			{
				object obj2 = mCeHYs6wqI3;
				if (obj2 != null)
				{
					return ((StairDetailingModel)obj2).CurrentStair?.HtSource?.Layout?.IsZigzag == true;
				}
				return false;
			}
			return true;
		}
	}

	internal int fIXHooABSR2(StairFamilyContext stairFamilyContext_0, out string string_4)
	{
		string_4 = string.Empty;
		List<string> list = new List<string>();
		if (stairFamilyContext_0 == null || !stairFamilyContext_0.HasImportedPlan)
		{
			string_4 = "Cau thang nay khong co du lieu mat bang, hay pick tay nhu cu.";
			return 0;
		}
		StairLayout layout = stairFamilyContext_0.Layout;
		StairImportedPlan plan = stairFamilyContext_0.Plan;
		Autodesk.Revit.DB.Transform transform_ = stairFamilyContext_0.ToProject ?? Autodesk.Revit.DB.Transform.Identity;
		double actualRiserMm = layout.ActualRiserMm;
		double treadFinishMm = layout.TreadFinishMm;
		List<StairFamilyBuilder.hRrNpwheo5JIujDZ56OR> list2 = StairFlightProfileFacade.hlTcFFqXJiF(plan, actualRiserMm, treadFinishMm, out var list_, out var _, out var list_3);
		if (list2 != null && list2.Count != 0)
		{
			string text = ES9HoYS030B(layout);
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
			}
			HH6HodEUD03(layout);
			List<Element> ienumerable_ = o8cHop5YYT4(stairFamilyContext_0);
			int num = 0;
			foreach (StairFamilyBuilder.hRrNpwheo5JIujDZ56OR item in list2)
			{
				StairSectionInfo stairSectionInfo = dhrHkNyAayX(layout, plan, item, transform_, actualRiserMm, treadFinishMm, ((StairDetailingModel)mCeHYs6wqI3).SideCover, GeometryInfo.Sections.Count, ienumerable_);
				if (stairSectionInfo != null)
				{
					GeometryInfo.Sections.Add(stairSectionInfo);
					num++;
					if (item.FirstInterval == 0 && !stairSectionInfo.HasStartSupportAnchor)
					{
						list.Add($"Dau ve {item.FirstInterval + 1}..{item.FirstInterval + item.StepCount} " + "khong co dam goi trong du lieu Family; tool dung tai dau ve, khong tu sinh ban san.");
					}
					if (item.FirstInterval + item.StepCount >= plan.IntervalCount && !stairSectionInfo.HasEndSupportAnchor)
					{
						list.Add($"Cuoi ve {item.FirstInterval + 1}..{item.FirstInterval + item.StepCount} " + "khong co dam goi trong du lieu Family; tool dung tai dau ve, khong tu sinh ban san.");
					}
				}
			}
			if (list_3 != null && list_3.Count > 0)
			{
				foreach (Tuple<int, int> item2 in list_3)
				{
					list.Add($"Ve cong khoang {item2.Item1 + 1}..{item2.Item2 + 1} chua tu dung duoc, hay pick tay.");
				}
			}
			if (list_ != null && list_.Count > 0)
			{
				foreach (Tuple<int, int> item3 in list_)
				{
					list.Add($"Doan khoi tu do khoang {item3.Item1 + 1}..{item3.Item2 + 1} chua tu dung duoc.");
				}
			}
			if (num > 0)
			{
				HCIHFAh6h8R = stairFamilyContext_0.Instance?.GetTotalTransform();
				SelectedSection = GeometryInfo.Sections.LastOrDefault();
				eMnHkgSd3BH();
			}
			string_4 = ((num <= 0) ? ("Khong dung duoc mat cat nao. " + string.Join(" ", list)) : ($"Da dung {num} mat cat tu Family." + ((list.Count <= 0) ? string.Empty : (" " + string.Join(" ", list)))));
			return num;
		}
		string_4 = "Khong tach duoc ve lang tru nao tu mat bang, hay pick tay.";
		return 0;
	}

	internal string F0IHokL13PQ()
	{
		if (!(((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair?.StairElement is FamilyInstance familyInstance) || HCIHFAh6h8R == null)
		{
			return string.Empty;
		}
		Autodesk.Revit.DB.Transform totalTransform = familyInstance.GetTotalTransform();
		if (totalTransform != null)
		{
			Autodesk.Revit.DB.Transform EnpZfrYranL = totalTransform.Multiply(HCIHFAh6h8R.Inverse);
			if (EnpZfrYranL.IsIdentity)
			{
				return string.Empty;
			}
			if (!EnpZfrYranL.IsConformal)
			{
				return "Thang da bi bien dang, khong keo mat cat theo duoc. Hay dong tool va chon lai.";
			}
			foreach (StairSectionInfo section in fT0HYjwjijg.Sections)
			{
				section.PickedStartPoint = Y86HoApkpjR(EnpZfrYranL, section.PickedStartPoint);
				section.PickedEndPoint = Y86HoApkpjR(EnpZfrYranL, section.PickedEndPoint);
				section.WidthEdgeStart = Y86HoApkpjR(EnpZfrYranL, section.WidthEdgeStart);
				section.WidthEdgeEnd = Y86HoApkpjR(EnpZfrYranL, section.WidthEdgeEnd);
				section.WidthCenterPoint = Y86HoApkpjR(EnpZfrYranL, section.WidthCenterPoint);
				for (int i = 0; i < section.PickedPoints.Count; i++)
				{
					section.PickedPoints[i] = Y86HoApkpjR(EnpZfrYranL, section.PickedPoints[i]);
				}
				if (section.Profiles != null)
				{
					section.Profiles = section.Profiles.Select((Curve c) => c.CreateTransformed(EnpZfrYranL)).ToList();
				}
				if (section.SupportBeamProfiles != null)
				{
					section.SupportBeamProfiles = section.SupportBeamProfiles.Select((Curve c) => c.CreateTransformed(EnpZfrYranL)).ToList();
				}
				section.ViewUp = JEYHoFb7VhA(EnpZfrYranL, section.ViewUp);
				section.ViewRight = JEYHoFb7VhA(EnpZfrYranL, section.ViewRight);
				if (section.ViewRight != null && section.ViewUp != null)
				{
					XYZ xYZ = section.ViewRight.CrossProduct(section.ViewUp);
					if (xYZ.GetLength() > 1E-09)
					{
						section.ViewNormal = xYZ.Normalize();
					}
				}
				if (section.ViewNormal != null && section.PickedPoints.Count > 0)
				{
					section.CuttingPlane = Plane.CreateByNormalAndOrigin(section.ViewNormal, section.PickedPoints[0]);
				}
			}
			HCIHFAh6h8R = totalTransform;
			eMnHkgSd3BH();
			XYZ origin = EnpZfrYranL.Origin;
			string text = string.Format(CultureInfo.InvariantCulture, "Thang da doi cho ke tu luc mo tool - da keo mat cat chay theo ({0:F0},{1:F0},{2:F0})mm.", origin.X * 304.8, origin.Y * 304.8, origin.Z * 304.8);
			StairFamilyBuilder.kUscKQ7a3Ri("[THEP AUTO] " + text);
			return text;
		}
		return string.Empty;
	}

	private static XYZ Y86HoApkpjR(Autodesk.Revit.DB.Transform transform_1, XYZ xyz_0)
	{
		if (xyz_0 != null)
		{
			return transform_1.OfPoint(xyz_0);
		}
		return null;
	}

	private static XYZ JEYHoFb7VhA(Autodesk.Revit.DB.Transform transform_1, XYZ xyz_0)
	{
		if (xyz_0 == null)
		{
			return null;
		}
		XYZ xYZ = transform_1.OfVector(xyz_0);
		if (!(xYZ.GetLength() >= 1E-09))
		{
			return xyz_0;
		}
		return xYZ.Normalize();
	}

	private string ES9HoYS030B(StairLayout stairLayout_0)
	{
		if (stairLayout_0?.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0)
		{
			return string.Empty;
		}
		double num = (from beam in stairLayout_0.LandingBeams
			where beam != null && beam.WidthMm > 1.0
			select beam.WidthMm).DefaultIfEmpty(stairLayout_0.LandingBeamWidthMm).Max();
		if (!(num <= 1.0))
		{
			double num2 = Math.Max(0.0, num - ((StairDetailingModel)mCeHYs6wqI3).SideCover);
			if (!(num2 > 1.0) || ((StairDetailingModel)mCeHYs6wqI3).CurrentStair == null)
			{
				return string.Empty;
			}
			((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorLength = num2;
			return $"Neo goi lay theo dam chieu nghi: {num:F0} - {((StairDetailingModel)mCeHYs6wqI3).SideCover:F0} = {num2:F0}mm.";
		}
		return string.Empty;
	}

	private static void HH6HodEUD03(StairLayout stairLayout_0)
	{
		object obj;
		if (stairLayout_0 != null)
		{
			obj = stairLayout_0.LandingBeams;
			if (obj != null)
			{
				goto IL_0015;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<StairLandingBeam>();
		goto IL_0015;
		IL_0015:
		List<StairLandingBeam> list = (List<StairLandingBeam>)obj;
		StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "[THEP AUTO] DAM TRONG DESIGN DATA: {0}", list.Count));
		for (int i = 0; i < list.Count; i++)
		{
			StairLandingBeam stairLandingBeam = list[i];
			if (stairLandingBeam != null)
			{
				StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    dam #{0}: ({1:F0},{2:F0})->({3:F0},{4:F0}), {5:F0}x{6:F0}, profile={7}", i + 1, stairLandingBeam.Start.X, stairLandingBeam.Start.Y, stairLandingBeam.End.X, stairLandingBeam.End.Y, stairLandingBeam.WidthMm, stairLandingBeam.HeightMm, stairLandingBeam.TopProfile?.Count ?? 0));
			}
			else
			{
				StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    dam #{0}: null", i + 1));
			}
		}
	}

	private static List<Element> o8cHop5YYT4(StairFamilyContext stairFamilyContext_0)
	{
		List<Element> result = new List<Element>();
		Document document = stairFamilyContext_0?.Document;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)stairFamilyContext_0?.Instance)?.get_BoundingBox((View)null);
		if (document == null || boundingBoxXYZ == null)
		{
			return result;
		}
		double num = UnitUtils.ConvertToInternalUnits(2000.0, UnitTypeId.Millimeters);
		Outline outline = new Outline(boundingBoxXYZ.Min - new XYZ(num, num, num), boundingBoxXYZ.Max + new XYZ(num, num, num));
		result = (from element in new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().WherePasses(new BoundingBoxIntersectsFilter(outline))
				.ToElements()
			where element?.Location is LocationCurve && element.get_BoundingBox((View)null) != null
			select element).ToList();
		StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "[THEP AUTO] DAM KET CAU GAN THANG: {0}", result.Count));
		foreach (Element item in result)
		{
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    project dam id={0}, ten={1}", item.Id.bqynAg4Pog4(), item.Name ?? string.Empty));
		}
		return result;
	}

	internal static bool PevHotXvhHa(double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (double.IsNaN(double_4) || double.IsInfinity(double_4) || double.IsNaN(double_5) || double.IsInfinity(double_5) || double.IsNaN(double_6) || double.IsInfinity(double_6) || double.IsNaN(double_7) || double.IsInfinity(double_7) || double.IsNaN(double_8) || double.IsInfinity(double_8) || double_4 <= double_5 || double_6 <= double_7 || !(double_8 >= 0.0))
		{
			return false;
		}
		if (Math.Abs(double_4 - double_6) > double_8 || !(double_4 >= double_7 - 20.0))
		{
			return false;
		}
		return double_5 <= double_6 + 20.0;
	}

	private static Rc4UWYZ0JOqpVXY47qBS XFLHozWSkVT(StairLayout stairLayout_0, StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, double double_4, bool bool_17, double double_5, double double_6, double double_7)
	{
		if (stairLayout_0?.LandingBeams == null || stairLayout_0.LandingBeams.Count == 0)
		{
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    KHONG NHAN DAM ve {0}..{1} {2}: design data khong co dam", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, bool_17 ? "dau" : "cuoi"));
			return null;
		}
		double num = hRrNpwheo5JIujDZ56OR_0.Origin.X * 304.8;
		double num2 = hRrNpwheo5JIujDZ56OR_0.Origin.Y * 304.8;
		double x = hRrNpwheo5JIujDZ56OR_0.Direction.X;
		double y = hRrNpwheo5JIujDZ56OR_0.Direction.Y;
		double x2 = hRrNpwheo5JIujDZ56OR_0.WidthVector.X;
		double y2 = hRrNpwheo5JIujDZ56OR_0.WidthVector.Y;
		double num3 = hRrNpwheo5JIujDZ56OR_0.Stations[0] * 304.8;
		double num4 = hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] * 304.8;
		double num5 = (bool_17 ? (num3 - Math.Max(0.0, double_4) * 304.8) : (num4 + Math.Max(0.0, double_4) * 304.8));
		double num6 = hRrNpwheo5JIujDZ56OR_0.WidthInternal * 304.8 / 2.0;
		StairLandingBeam stairLandingBeam = null;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = double.MaxValue;
		List<string> list = new List<string>();
		int num10 = 0;
		foreach (StairLandingBeam landingBeam in stairLayout_0.LandingBeams)
		{
			num10++;
			if (landingBeam != null && landingBeam.IsValid && landingBeam.WidthMm > 1.0)
			{
				double num11 = (landingBeam.End.X - landingBeam.Start.X) / landingBeam.LengthMm;
				double num12 = (landingBeam.End.Y - landingBeam.Start.Y) / landingBeam.LengthMm;
				if (Math.Abs(num11 * x + num12 * y) <= 0.45)
				{
					double val = (landingBeam.Start.X - num) * x2 + (landingBeam.Start.Y - num2) * y2;
					double val2 = (landingBeam.End.X - num) * x2 + (landingBeam.End.Y - num2) * y2;
					double num13 = Math.Min(val, val2) - landingBeam.WidthMm;
					double num14 = Math.Max(val, val2) + landingBeam.WidthMm;
					if (!(num6 >= num13) || num6 > num14)
					{
						list.Add($"#{num10}:khong-cat-tim-be-rong");
						continue;
					}
					double num15 = num + x2 * num6;
					double num16 = num2 + y2 * num6;
					double num17 = num11 * y - num12 * x;
					if (!(Math.Abs(num17) < 1E-06))
					{
						double num18 = ((num15 - landingBeam.Start.X) * y - (num16 - landingBeam.Start.Y) * x) / num17;
						if (num18 >= 0.0 - landingBeam.WidthMm && !(num18 > landingBeam.LengthMm + landingBeam.WidthMm))
						{
							num18 = Math.Max(0.0, Math.Min(landingBeam.LengthMm, num18));
							double num19 = landingBeam.Start.X + num11 * num18;
							double num20 = landingBeam.Start.Y + num12 * num18;
							double num21 = (num19 - num) * x + (num20 - num2) * y;
							double num22 = Math.Max(100.0, landingBeam.WidthMm);
							if (!bool_17 || !(num21 > num3 + num22))
							{
								if (bool_17 || !(num21 < num4 - num22))
								{
									double num23 = Math.Abs(num21 - num5);
									double num24 = Math.Max(stairLayout_0.LandingDepthMm + landingBeam.WidthMm * 2.0, hRrNpwheo5JIujDZ56OR_0.WidthInternal * 304.8 + landingBeam.WidthMm);
									if (num23 <= num24)
									{
										double num25 = StairLandingBeam.EvaluateProfile(landingBeam.BuildTopPolyline(), num18);
										double num26 = StairLandingBeam.EvaluateProfile(landingBeam.BuildBottomPolyline(), num18);
										if (PevHotXvhHa(num25, num26, double_5 * 304.8, double_6 * 304.8, double_7))
										{
											if (!(num23 >= num9))
											{
												num9 = num23;
												stairLandingBeam = landingBeam;
												num7 = num21;
												num8 = num18;
											}
											continue;
										}
										StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    LOAI DAM FAMILY ve {0}..{1} {2}: #{3}, sai-cot, dam={4:F1}/{5:F1}, ban={6:F1}/{7:F1}mm", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, (!bool_17) ? "cuoi" : "dau", num10, num25, num26, double_5 * 304.8, double_6 * 304.8));
										list.Add($"#{num10}:sai-cot");
									}
									else
									{
										list.Add(string.Format(CultureInfo.InvariantCulture, "#{0}:qua-xa-{1:F0}mm", num10, num23));
									}
								}
								else
								{
									list.Add($"#{num10}:nam-truoc-cuoi-ve");
								}
							}
							else
							{
								list.Add($"#{num10}:nam-sau-dau-ve");
							}
						}
						else
						{
							list.Add($"#{num10}:giao-ngoai-chieu-dai");
						}
					}
					else
					{
						list.Add($"#{num10}:khong-co-giao-diem");
					}
				}
				else
				{
					list.Add($"#{num10}:song-song-ve");
				}
			}
			else
			{
				list.Add($"#{num10}:khong-hop-le");
			}
		}
		if (stairLandingBeam == null)
		{
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    KHONG NHAN DAM ve {0}..{1} {2}: {3}", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, bool_17 ? "dau" : "cuoi", (list.Count != 0) ? string.Join(", ", list) : "design data khong co dam"));
			return null;
		}
		double value = stairLandingBeam.OutwardX * x + stairLandingBeam.OutwardY * y;
		if (Math.Abs(value) >= 0.5)
		{
			value = (bool_17 ? (0.0 - Math.Abs(value)) : Math.Abs(value));
		}
		else
		{
			value = (bool_17 ? (-1.0) : 1.0);
		}
		List<StairPlanPoint> line = stairLandingBeam.BuildTopPolyline();
		List<StairPlanPoint> line2 = stairLandingBeam.BuildBottomPolyline();
		double num27 = StairLandingBeam.EvaluateProfile(line, num8);
		double num28 = StairLandingBeam.EvaluateProfile(line2, num8);
		StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    NHAN DAM FAMILY ve {0}..{1} {2}: #{3}, cao={4:F1}/{5:F1}, cot-ban={6:F1}mm", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, (!bool_17) ? "cuoi" : "dau", stairLayout_0.LandingBeams.IndexOf(stairLandingBeam) + 1, num27, num28, double_5 * 304.8));
		return new Rc4UWYZ0JOqpVXY47qBS
		{
			Beam = stairLandingBeam,
			EdgeStationFeet = num7 / 304.8,
			OuterStationFeet = (num7 + value * stairLandingBeam.WidthMm) / 304.8,
			TopElevationFeet = num27 / 304.8,
			BottomElevationFeet = num28 / 304.8,
			BeamProfileStationMm = num8,
			WidthMm = stairLandingBeam.WidthMm,
			HeightMm = stairLandingBeam.HeightMm
		};
	}

	private static Rc4UWYZ0JOqpVXY47qBS eEtHkVfXUXK(IEnumerable<Element> ienumerable_0, StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, StairFlightProfile stairFlightProfile_0, Autodesk.Revit.DB.Transform transform_1, XYZ xyz_0, double double_4, bool bool_17, double double_5, double double_6, double double_7)
	{
		if (ienumerable_0 == null || stairFlightProfile_0 == null || transform_1 == null)
		{
			return null;
		}
		XYZ source = transform_1.OfVector(hRrNpwheo5JIujDZ56OR_0.Direction).Normalize();
		XYZ source2 = transform_1.OfVector(hRrNpwheo5JIujDZ56OR_0.WidthVector).Normalize();
		XYZ source3 = transform_1.OfVector(XYZ.BasisZ).Normalize();
		XYZ xYZ = transform_1.OfPoint(stairFlightProfile_0.QrRcF14SC3c(0.0, 0.0) + xyz_0);
		double num = hRrNpwheo5JIujDZ56OR_0.Stations[0];
		double num2 = hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount];
		double num3 = ((!bool_17) ? (num2 + Math.Max(0.0, double_4)) : (num - Math.Max(0.0, double_4)));
		Rc4UWYZ0JOqpVXY47qBS rc4UWYZ0JOqpVXY47qBS = null;
		double num4 = double.MaxValue;
		List<string> list = new List<string>();
		foreach (Element item in ienumerable_0)
		{
			long num5 = item.Id.bqynAg4Pog4();
			Curve curve = (item.Location as LocationCurve)?.Curve;
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (curve == null || boundingBoxXYZ == null)
			{
				list.Add($"{num5}:khong-co-truc-hop-le");
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ2 = endPoint2 - endPoint;
			if (xYZ2.GetLength() >= 1E-06)
			{
				xYZ2 = xYZ2.Normalize();
				if (Math.Abs(xYZ2.DotProduct(source)) <= 0.6)
				{
					double num6 = (endPoint - xYZ).DotProduct(source2);
					double num7 = (endPoint2 - xYZ).DotProduct(source2) - num6;
					if (Math.Abs(num7) >= 1E-06)
					{
						double num8 = (0.0 - num6) / num7;
						if (!(num8 >= -0.05) || !(num8 <= 1.05))
						{
							list.Add($"{num5}:giao-ngoai-chieu-dai");
							continue;
						}
						double num9 = double.MaxValue;
						double num10 = double.MinValue;
						double num11 = double.MaxValue;
						double num12 = double.MinValue;
						Autodesk.Revit.DB.Transform transform = boundingBoxXYZ.Transform ?? Autodesk.Revit.DB.Transform.Identity;
						for (int i = 0; i <= 1; i++)
						{
							for (int j = 0; j <= 1; j++)
							{
								for (int k = 0; k <= 1; k++)
								{
									XYZ point = new XYZ((i != 0) ? boundingBoxXYZ.Max.X : boundingBoxXYZ.Min.X, (j != 0) ? boundingBoxXYZ.Max.Y : boundingBoxXYZ.Min.Y, (k != 0) ? boundingBoxXYZ.Max.Z : boundingBoxXYZ.Min.Z);
									XYZ xYZ3 = transform.OfPoint(point) - xYZ;
									double val = xYZ3.DotProduct(source);
									double val2 = xYZ3.DotProduct(source3);
									num9 = Math.Min(num9, val);
									num10 = Math.Max(num10, val);
									num11 = Math.Min(num11, val2);
									num12 = Math.Max(num12, val2);
								}
							}
						}
						double num13 = ((!bool_17) ? num9 : num10);
						double num14 = ((!bool_17) ? num10 : num9);
						double num15 = UnitUtils.ConvertToInternalUnits(100.0, UnitTypeId.Millimeters);
						if (!bool_17 || !(num13 > num + num15))
						{
							if (bool_17 || !(num13 < num2 - num15))
							{
								double num16 = Math.Abs(num13 - num3);
								double num17 = Math.Abs(num14 - num13) * 304.8;
								double num18 = Math.Abs(num12 - num11) * 304.8;
								double num19 = Math.Max(2000.0, num17 * 2.0);
								if (num16 * 304.8 <= num19)
								{
									if (PevHotXvhHa(num12 * 304.8, num11 * 304.8, double_5 * 304.8, double_6 * 304.8, double_7))
									{
										if (!(num16 >= num4) && !(num17 < 20.0) && !(num18 < 50.0))
										{
											num4 = num16;
											rc4UWYZ0JOqpVXY47qBS = new Rc4UWYZ0JOqpVXY47qBS
											{
												ProjectBeam = item,
												EdgeStationFeet = num13,
												OuterStationFeet = num14,
												TopElevationFeet = num12,
												BottomElevationFeet = num11,
												WidthMm = num17,
												HeightMm = num18
											};
										}
									}
									else
									{
										StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    LOAI DAM PROJECT ve {0}..{1} {2}: id={3}, sai-cot, dam={4:F1}/{5:F1}, ban={6:F1}/{7:F1}mm", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, (!bool_17) ? "cuoi" : "dau", num5, num12 * 304.8, num11 * 304.8, double_5 * 304.8, double_6 * 304.8));
										list.Add($"{num5}:sai-cot");
									}
								}
								else
								{
									list.Add(string.Format(CultureInfo.InvariantCulture, "{0}:qua-xa-{1:F0}mm", num5, num16 * 304.8));
								}
							}
							else
							{
								list.Add($"{num5}:nam-truoc-cuoi-ve");
							}
						}
						else
						{
							list.Add($"{num5}:nam-sau-dau-ve");
						}
					}
					else
					{
						list.Add($"{num5}:khong-cat-mat-cat");
					}
				}
				else
				{
					list.Add($"{num5}:song-song-ve");
				}
			}
			else
			{
				list.Add($"{num5}:truc-rong");
			}
		}
		if (rc4UWYZ0JOqpVXY47qBS != null)
		{
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    NHAN DAM PROJECT ve {0}..{1} {2}: id={3}, tram={4:F0}, {5:F0}x{6:F0}", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, (!bool_17) ? "cuoi" : "dau", rc4UWYZ0JOqpVXY47qBS.ProjectBeam.Id.bqynAg4Pog4(), rc4UWYZ0JOqpVXY47qBS.EdgeStationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS.WidthMm, rc4UWYZ0JOqpVXY47qBS.HeightMm));
		}
		else
		{
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    KHONG NHAN DAM PROJECT ve {0}..{1} {2}: {3}", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, (!bool_17) ? "cuoi" : "dau", (list.Count != 0) ? string.Join(", ", list) : "khong co dam gan thang"));
		}
		return rc4UWYZ0JOqpVXY47qBS;
	}

	private static List<Curve> U6nHknB40xT(StairFlightProfile stairFlightProfile_0, Autodesk.Revit.DB.Transform transform_1, XYZ xyz_0, Rc4UWYZ0JOqpVXY47qBS rc4UWYZ0JOqpVXY47qBS_0)
	{
		List<Curve> list = new List<Curve>();
		if (stairFlightProfile_0 == null || rc4UWYZ0JOqpVXY47qBS_0 == null)
		{
			return list;
		}
		double topElevationFeet = rc4UWYZ0JOqpVXY47qBS_0.TopElevationFeet;
		double bottomElevationFeet = rc4UWYZ0JOqpVXY47qBS_0.BottomElevationFeet;
		XYZ xYZ = transform_1.OfPoint(stairFlightProfile_0.QrRcF14SC3c(rc4UWYZ0JOqpVXY47qBS_0.EdgeStationFeet, topElevationFeet) + xyz_0);
		XYZ xYZ2 = transform_1.OfPoint(stairFlightProfile_0.QrRcF14SC3c(rc4UWYZ0JOqpVXY47qBS_0.OuterStationFeet, topElevationFeet) + xyz_0);
		XYZ xYZ3 = transform_1.OfPoint(stairFlightProfile_0.QrRcF14SC3c(rc4UWYZ0JOqpVXY47qBS_0.OuterStationFeet, bottomElevationFeet) + xyz_0);
		XYZ xYZ4 = transform_1.OfPoint(stairFlightProfile_0.QrRcF14SC3c(rc4UWYZ0JOqpVXY47qBS_0.EdgeStationFeet, bottomElevationFeet) + xyz_0);
		m5pHkjU4vDs(list, xYZ, xYZ2);
		m5pHkjU4vDs(list, xYZ2, xYZ3);
		m5pHkjU4vDs(list, xYZ3, xYZ4);
		m5pHkjU4vDs(list, xYZ4, xYZ);
		return list;
	}

	private static double D5xHksoZuT4(StairImportedPlan stairImportedPlan_0, StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, int int_2, bool bool_17, double double_4, out int int_3, out int int_4)
	{
		int_3 = -1;
		int_4 = -1;
		if (stairImportedPlan_0 == null || int_2 < 0 || int_2 >= stairImportedPlan_0.IntervalCount)
		{
			return 0.0;
		}
		if (stairImportedPlan_0.IsFlatInterval(int_2))
		{
			double flatIntervalStructureTopMm = stairImportedPlan_0.GetFlatIntervalStructureTopMm(int_2, double_4);
			int_3 = int_2;
			while (int_3 > 0 && stairImportedPlan_0.IsFlatInterval(int_3 - 1) && !(Math.Abs(stairImportedPlan_0.GetFlatIntervalStructureTopMm(int_3 - 1, double_4) - flatIntervalStructureTopMm) > 2.0))
			{
				int_3--;
			}
			int_4 = int_2;
			while (int_4 + 1 < stairImportedPlan_0.IntervalCount && stairImportedPlan_0.IsFlatInterval(int_4 + 1) && !(Math.Abs(stairImportedPlan_0.GetFlatIntervalStructureTopMm(int_4 + 1, double_4) - flatIntervalStructureTopMm) > 2.0))
			{
				int_4++;
			}
			double num = hRrNpwheo5JIujDZ56OR_0.Origin.X * 304.8;
			double num2 = hRrNpwheo5JIujDZ56OR_0.Origin.Y * 304.8;
			double x = hRrNpwheo5JIujDZ56OR_0.Direction.X;
			double y = hRrNpwheo5JIujDZ56OR_0.Direction.Y;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			for (int i = int_3; i <= int_4; i++)
			{
				IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(i);
				if (intervalPolygon == null)
				{
					continue;
				}
				foreach (StairPlanPoint item in intervalPolygon)
				{
					double num5 = (item.X - num) * x + (item.Y - num2) * y;
					if (!(num5 >= num3))
					{
						num3 = num5;
					}
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
			}
			if (num3 != double.MaxValue && num4 != double.MinValue)
			{
				double num6 = hRrNpwheo5JIujDZ56OR_0.Stations[0] * 304.8;
				double num7 = hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] * 304.8;
				double num8 = ((!bool_17) ? (num4 - num7) : (num6 - num3));
				if (!(num8 <= 1.0))
				{
					return num8 / 304.8;
				}
				return 0.0;
			}
			return 0.0;
		}
		return 0.0;
	}

	private static double? LrcHkHVHptT(StairImportedPlan stairImportedPlan_0, StairLayout stairLayout_0, int int_2, double double_4, double double_5)
	{
		if (stairImportedPlan_0 == null || int_2 < 0 || int_2 >= stairImportedPlan_0.IntervalCount)
		{
			return null;
		}
		if (stairImportedPlan_0.IsFlatInterval(int_2))
		{
			return (stairImportedPlan_0.GetFlatIntervalStructureTopMm(int_2, double_4) - double_5 - stairLayout_0.MortarThicknessMm) / 304.8;
		}
		return null;
	}

	private static List<double[]> Xe0HkUDUdHr(List<double[]> list_3, double double_4, double? nullable_2, double double_5, double? nullable_3)
	{
		List<double[]> list = new List<double[]>();
		if (list_3 == null || list_3.Count == 0)
		{
			return list;
		}
		double[] array = list_3[0];
		if (!double.IsNaN(double_4) && array[0] - double_4 > 0.0033)
		{
			double num = nullable_2 ?? array[1];
			list.Add(new double[2] { double_4, num });
			if (Math.Abs(num - array[1]) > 0.0033)
			{
				list.Add(new double[2]
				{
					array[0],
					num
				});
			}
		}
		list.AddRange(list_3);
		double[] array2 = list_3[list_3.Count - 1];
		if (!double.IsNaN(double_5) && double_5 - array2[0] > 0.0033)
		{
			double num2 = nullable_3 ?? array2[1];
			if (!(Math.Abs(num2 - array2[1]) <= 0.0033))
			{
				list.Add(new double[2]
				{
					array2[0],
					num2
				});
			}
			list.Add(new double[2] { double_5, num2 });
		}
		return list;
	}

	private static void zrmHkLgIucI(StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, StairFlightProfile stairFlightProfile_0, List<double[]> list_3, List<double[]> list_4, double double_4, double double_5, double? nullable_2, double? nullable_3)
	{
		try
		{
			string text = $"ve {hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1}..{hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount}";
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "[THEP AUTO] {0} | keo dai truoc {1:F0} (dinh CN {2}) | sau {3:F0} (dinh CN {4})", text, double_4 * 304.8, (!nullable_2.HasValue) ? "-" : (nullable_2.Value * 304.8).ToString("F1", CultureInfo.InvariantCulture), double_5 * 304.8, (!nullable_3.HasValue) ? "-" : (nullable_3.Value * 304.8).ToString("F1", CultureInfo.InvariantCulture)));
			StairFamilyBuilder.kUscKQ7a3Ri("    goc  day: " + FG2HkCV7dOb(stairFlightProfile_0.BottomLine));
			StairFamilyBuilder.kUscKQ7a3Ri("    goc  dinh: " + FG2HkCV7dOb(stairFlightProfile_0.TopLine) + " || tail: " + FG2HkCV7dOb(stairFlightProfile_0.TopTail));
			StairFamilyBuilder.kUscKQ7a3Ri("    cuoi day: " + FG2HkCV7dOb(list_3));
			StairFamilyBuilder.kUscKQ7a3Ri("    cuoi dinh: " + FG2HkCV7dOb(list_4));
		}
		catch
		{
		}
	}

	private static string FG2HkCV7dOb(List<double[]> list_3)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return "(rong)";
		}
		return string.Join(" ", list_3.Select((double[] point) => string.Format(CultureInfo.InvariantCulture, "({0:F0}|{1:F1})", point[0] * 304.8, point[1] * 304.8)));
	}

	private static List<double[]> Xo0HkiV53Sq(StairFlightProfile stairFlightProfile_0, List<double[]> list_3, double? nullable_2, double? nullable_3)
	{
		double[] N2sZ0tsZ6l3 = stairFlightProfile_0.TopLine[0];
		double[] array = stairFlightProfile_0.TopLine[stairFlightProfile_0.TopLine.Count - 1];
		double num = array[0] - N2sZ0tsZ6l3[0];
		double kiTZ0z2wC8s = ((Math.Abs(num) >= 1E-09) ? ((array[1] - N2sZ0tsZ6l3[1]) / num) : 0.0);
		Func<double, double> func = (double s) => N2sZ0tsZ6l3[1] + kiTZ0z2wC8s * (s - N2sZ0tsZ6l3[0]);
		double num2 = N2sZ0tsZ6l3[0];
		double num3 = array[0];
		List<double[]> list = new List<double[]>(list_3.Count);
		for (int num4 = 0; num4 < list_3.Count; num4++)
		{
			double num5 = list_3[num4][0];
			bool flag = num4 + 1 < list_3.Count && Math.Abs(list_3[num4 + 1][0] - num5) < 0.0033;
			bool flag2 = num4 > 0 && Math.Abs(list_3[num4 - 1][0] - num5) < 0.0033;
			double num6;
			if (num5 >= num2 - 0.0033 && !((Math.Abs(num5 - num2) < 0.0033) & flag))
			{
				num6 = ((num5 <= num3 + 0.0033 && !((Math.Abs(num5 - num3) < 0.0033) & flag2)) ? func(num5) : (nullable_3 ?? func(num5)));
			}
			else
			{
				num6 = nullable_2 ?? func(num5);
			}
			list.Add(new double[2] { num5, num6 });
		}
		return list;
	}

	private static List<double[]> zV4HkehR1Ix(List<double[]> list_3)
	{
		if (list_3 == null || list_3.Count < 4)
		{
			return list_3;
		}
		for (int i = 0; i + 3 < list_3.Count; i++)
		{
			double[] array = list_3[i];
			double[] array2 = list_3[i + 1];
			double[] array3 = list_3[i + 2];
			double[] array4 = list_3[i + 3];
			if (Math.Abs(array[1] - array2[1]) >= 0.0033 || !(Math.Abs(array2[0] - array3[0]) < 0.0033) || !(array3[1] - array2[1] > 0.0033) || array4[0] - array3[0] < 0.0033)
			{
				continue;
			}
			double num = (array4[1] - array3[1]) / (array4[0] - array3[0]);
			double num2 = array3[1] - num * (array3[0] - array[0]);
			if (!(num2 <= array[1] + 0.0033))
			{
				List<double[]> list = new List<double[]>();
				for (int j = 0; j <= i; j++)
				{
					list.Add(list_3[j]);
				}
				list.Add(new double[2]
				{
					array[0],
					num2
				});
				for (int k = i + 3; k < list_3.Count; k++)
				{
					list.Add(list_3[k]);
				}
				return list;
			}
		}
		return list_3;
	}

	private static List<double[]> DEPHkl9xLqC(List<double[]> list_3)
	{
		if (list_3 == null || list_3.Count < 3)
		{
			return list_3;
		}
		List<double[]> list = new List<double[]> { list_3[0] };
		for (int i = 1; i + 1 < list_3.Count; i++)
		{
			double[] array = list[list.Count - 1];
			double[] array2 = list_3[i];
			double[] array3 = list_3[i + 1];
			double num = array2[0] - array[0];
			double num2 = array2[1] - array[1];
			double num3 = array3[0] - array2[0];
			double num4 = array3[1] - array2[1];
			double num5 = Math.Sqrt(num * num + num2 * num2);
			double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 1E-09 && !(num6 < 1E-09))
			{
				double value = (num * num4 - num2 * num3) / (num5 * num6);
				double num7 = (num * num3 + num2 * num4) / (num5 * num6);
				if (Math.Abs(value) >= 0.001 || !(num7 > 0.0))
				{
					list.Add(array2);
				}
			}
		}
		list.Add(list_3[list_3.Count - 1]);
		return list;
	}

	private static List<double[]> GLiHkMQZV8T(List<double[]> list_3)
	{
		List<double[]> list = new List<double[]>();
		foreach (double[] item in list_3)
		{
			if (list.Count > 0)
			{
				double[] array = list[list.Count - 1];
				if (Math.Abs(array[0] - item[0]) < 0.001 && Math.Abs(array[1] - item[1]) < 0.001)
				{
					continue;
				}
			}
			list.Add(item);
		}
		return list;
	}

	private static List<double[]> RCvHk9GtCR9(List<double[]> list_3, List<double[]> list_4)
	{
		List<double[]> list = new List<double[]>(list_4.Count);
		foreach (double[] item in list_4)
		{
			list.Add(new double[2]
			{
				item[0],
				HE4Hkxjmh6k(list_3, item[0])
			});
		}
		return list;
	}

	private static double HE4Hkxjmh6k(List<double[]> list_3, double double_4)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return 0.0;
		}
		if (double_4 > list_3[0][0])
		{
			if (double_4 < list_3[list_3.Count - 1][0])
			{
				double num = double.NaN;
				for (int i = 0; i + 1 < list_3.Count; i++)
				{
					double num2 = list_3[i][0];
					double num3 = list_3[i + 1][0];
					if (double_4 >= num2 - 1E-09 && !(double_4 > num3 + 1E-09))
					{
						double num4 = ((num3 - num2 >= 1E-09) ? (list_3[i][1] + (list_3[i + 1][1] - list_3[i][1]) * (double_4 - num2) / (num3 - num2)) : Math.Max(list_3[i][1], list_3[i + 1][1]));
						if (double.IsNaN(num) || num4 > num)
						{
							num = num4;
						}
					}
				}
				if (double.IsNaN(num))
				{
					return list_3[list_3.Count - 1][1];
				}
				return num;
			}
			return list_3[list_3.Count - 1][1];
		}
		return list_3[0][1];
	}

	private static void fgjHkmCZ4Sn(List<Curve> list_3, List<XYZ> list_4)
	{
		for (int i = 0; i + 1 < list_4.Count; i++)
		{
			m5pHkjU4vDs(list_3, list_4[i], list_4[i + 1]);
		}
	}

	private static void m5pHkjU4vDs(List<Curve> list_3, XYZ xyz_0, XYZ xyz_1)
	{
		if (xyz_0 != null && xyz_1 != null && xyz_0.DistanceTo(xyz_1) >= 0.0033)
		{
			list_3.Add(Autodesk.Revit.DB.Line.CreateBound(xyz_0, xyz_1));
		}
	}

	private static StairSectionInfo dhrHkNyAayX(StairLayout stairLayout_0, StairImportedPlan stairImportedPlan_0, StairFamilyBuilder.hRrNpwheo5JIujDZ56OR hRrNpwheo5JIujDZ56OR_0, Autodesk.Revit.DB.Transform transform_1, double double_4, double double_5, double double_6, int int_2, IEnumerable<Element> ienumerable_0)
	{
		StairFlightProfile stairFlightProfile = StairFlightProfileFacade.QqtcFdoyG1e(stairLayout_0, hRrNpwheo5JIujDZ56OR_0, stairImportedPlan_0, double_4, double_5);
		if (stairFlightProfile == null || !stairFlightProfile.IsValid)
		{
			return null;
		}
		XYZ xYZ = transform_1.OfVector(hRrNpwheo5JIujDZ56OR_0.Direction);
		XYZ xYZ2 = transform_1.OfVector(XYZ.BasisZ);
		if (!(xYZ.GetLength() >= 1E-09) || !(xYZ2.GetLength() >= 1E-09))
		{
			return null;
		}
		xYZ = xYZ.Normalize();
		xYZ2 = xYZ2.Normalize();
		XYZ xYZ3 = xYZ.CrossProduct(xYZ2);
		XYZ nDQZ2q0M5o4;
		if (xYZ3.GetLength() >= 1E-09)
		{
			xYZ3 = xYZ3.Normalize();
			int num = hRrNpwheo5JIujDZ56OR_0.FirstInterval - 1;
			int num2 = hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount;
			double num3 = D5xHksoZuT4(stairImportedPlan_0, hRrNpwheo5JIujDZ56OR_0, num, bool_17: true, double_4, out var int_3, out var int_4);
			double num4 = D5xHksoZuT4(stairImportedPlan_0, hRrNpwheo5JIujDZ56OR_0, num2, bool_17: false, double_4, out var int_5, out var int_6);
			double num5 = stairLayout_0.WaistThicknessMm / 304.8;
			double? num6 = LrcHkHVHptT(stairImportedPlan_0, stairLayout_0, num, double_4, double_5);
			double? num7 = LrcHkHVHptT(stairImportedPlan_0, stairLayout_0, num2, double_4, double_5);
			double double_7 = num6 ?? stairFlightProfile.TopLine[0][1];
			List<double[]> list = ((stairFlightProfile.TopTail.Count <= 0) ? stairFlightProfile.TopLine : stairFlightProfile.TopTail);
			double double_8 = num7 ?? list[list.Count - 1][1];
			double double_9 = ((!num6.HasValue) ? stairFlightProfile.BottomLine[0][1] : (num6.Value - num5));
			double double_10 = ((!num7.HasValue) ? stairFlightProfile.BottomLine[stairFlightProfile.BottomLine.Count - 1][1] : (num7.Value - num5));
			double double_11 = Math.Max(stairLayout_0.WaistThicknessMm, Math.Abs(double_4)) + 20.0;
			Rc4UWYZ0JOqpVXY47qBS rc4UWYZ0JOqpVXY47qBS = XFLHozWSkVT(stairLayout_0, hRrNpwheo5JIujDZ56OR_0, num3, bool_17: true, double_7, double_9, double_11);
			Rc4UWYZ0JOqpVXY47qBS rc4UWYZ0JOqpVXY47qBS2 = XFLHozWSkVT(stairLayout_0, hRrNpwheo5JIujDZ56OR_0, num4, bool_17: false, double_8, double_10, double_11);
			nDQZ2q0M5o4 = hRrNpwheo5JIujDZ56OR_0.WidthVector * (hRrNpwheo5JIujDZ56OR_0.WidthInternal / 2.0);
			if (rc4UWYZ0JOqpVXY47qBS == null)
			{
				rc4UWYZ0JOqpVXY47qBS = eEtHkVfXUXK(ienumerable_0, hRrNpwheo5JIujDZ56OR_0, stairFlightProfile, transform_1, nDQZ2q0M5o4, num3, bool_17: true, double_7, double_9, double_11);
			}
			if (rc4UWYZ0JOqpVXY47qBS2 == null)
			{
				rc4UWYZ0JOqpVXY47qBS2 = eEtHkVfXUXK(ienumerable_0, hRrNpwheo5JIujDZ56OR_0, stairFlightProfile, transform_1, nDQZ2q0M5o4, num4, bool_17: false, double_8, double_10, double_11);
			}
			if (rc4UWYZ0JOqpVXY47qBS != null && num3 <= 1E-06)
			{
				double num8 = Math.Abs(hRrNpwheo5JIujDZ56OR_0.Stations[0] - rc4UWYZ0JOqpVXY47qBS.EdgeStationFeet) * 304.8;
				if (num8 > Math.Max(300.0, rc4UWYZ0JOqpVXY47qBS.WidthMm))
				{
					StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    BO DAM ve {0}..{1} dau: cach chan ve {2:F0}mm, khong co chieu nghi -> khong keo dai", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, num8));
					rc4UWYZ0JOqpVXY47qBS = null;
				}
			}
			if (rc4UWYZ0JOqpVXY47qBS2 != null && num4 <= 1E-06)
			{
				double num9 = Math.Abs(rc4UWYZ0JOqpVXY47qBS2.EdgeStationFeet - hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount]) * 304.8;
				if (num9 > Math.Max(300.0, rc4UWYZ0JOqpVXY47qBS2.WidthMm))
				{
					StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    BO DAM ve {0}..{1} cuoi: cach dau ve {2:F0}mm, khong co chieu nghi -> khong keo dai", hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1, hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount, num9));
					rc4UWYZ0JOqpVXY47qBS2 = null;
				}
			}
			bool flag = num < 0 && num3 <= 1E-06 && rc4UWYZ0JOqpVXY47qBS == null;
			double num10 = ((num3 <= 0.0) ? double.NaN : (hRrNpwheo5JIujDZ56OR_0.Stations[0] - num3));
			double num11 = ((num4 <= 0.0) ? double.NaN : (hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] + num4));
			if (rc4UWYZ0JOqpVXY47qBS != null && num3 <= 1E-06)
			{
				num10 = rc4UWYZ0JOqpVXY47qBS.EdgeStationFeet;
			}
			if (rc4UWYZ0JOqpVXY47qBS2 != null && num4 <= 1E-06)
			{
				num11 = rc4UWYZ0JOqpVXY47qBS2.EdgeStationFeet;
			}
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    DAM GOI: dau={0} | cuoi={1}", (rc4UWYZ0JOqpVXY47qBS != null) ? string.Format(CultureInfo.InvariantCulture, "tram {0:F0}, doc dam {1:F0}, cao {2:F1}/{3:F1}, {4:F0}x{5:F0}", rc4UWYZ0JOqpVXY47qBS.EdgeStationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS.BeamProfileStationMm, rc4UWYZ0JOqpVXY47qBS.TopElevationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS.BottomElevationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS.WidthMm, rc4UWYZ0JOqpVXY47qBS.HeightMm) : "khong", (rc4UWYZ0JOqpVXY47qBS2 != null) ? string.Format(CultureInfo.InvariantCulture, "tram {0:F0}, doc dam {1:F0}, cao {2:F1}/{3:F1}, {4:F0}x{5:F0}", rc4UWYZ0JOqpVXY47qBS2.EdgeStationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS2.BeamProfileStationMm, rc4UWYZ0JOqpVXY47qBS2.TopElevationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS2.BottomElevationFeet * 304.8, rc4UWYZ0JOqpVXY47qBS2.WidthMm, rc4UWYZ0JOqpVXY47qBS2.HeightMm) : "khong"));
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    NHOM CHIEU NGHI: dau={0} ({1:F0}mm) | cuoi={2} ({3:F0}mm)", (int_3 < 0) ? "khong" : string.Format(CultureInfo.InvariantCulture, "{0}..{1}", int_3 + 1, int_4 + 1), num3 * 304.8, (int_5 < 0) ? "khong" : string.Format(CultureInfo.InvariantCulture, "{0}..{1}", int_5 + 1, int_6 + 1), num4 * 304.8));
			StairFamilyBuilder.kUscKQ7a3Ri(string.Format(CultureInfo.InvariantCulture, "    KEO DAI: tram ve [{0:F0}..{1:F0}] | dich truoc {2} | dich sau {3}", hRrNpwheo5JIujDZ56OR_0.Stations[0] * 304.8, hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] * 304.8, (!double.IsNaN(num10)) ? (num10 * 304.8).ToString("F0", CultureInfo.InvariantCulture) : "-", (!double.IsNaN(num11)) ? (num11 * 304.8).ToString("F0", CultureInfo.InvariantCulture) : "-"));
			double? nullable_ = ((!num6.HasValue) ? ((double?)null) : new double?(num6.Value - num5));
			double? nullable_2 = ((!num7.HasValue) ? ((double?)null) : new double?(num7.Value - num5));
			List<double[]> list2 = GLiHkMQZV8T(Xe0HkUDUdHr(stairFlightProfile.BottomLine, num10, nullable_, num11, nullable_2));
			if (list2.Count >= 2)
			{
				List<double[]> list3 = new List<double[]>(stairFlightProfile.TopLine);
				list3.AddRange(stairFlightProfile.TopTail);
				List<double[]> list4 = Xe0HkUDUdHr(list3, num10, num6, num11, num7);
				zrmHkLgIucI(hRrNpwheo5JIujDZ56OR_0, stairFlightProfile, list2, list4, num3, num4, num6, num7);
				StairFamilyBuilder.kUscKQ7a3Ri("    MOC pick truoc loc: " + FG2HkCV7dOb(list2));
				StairFamilyBuilder.kUscKQ7a3Ri("    MOC pick sau loc : " + FG2HkCV7dOb(DEPHkl9xLqC(list2)));
				List<Curve> list5 = new List<Curve>();
				list5.AddRange(U6nHknB40xT(stairFlightProfile, transform_1, nDQZ2q0M5o4, rc4UWYZ0JOqpVXY47qBS));
				list5.AddRange(U6nHknB40xT(stairFlightProfile, transform_1, nDQZ2q0M5o4, rc4UWYZ0JOqpVXY47qBS2));
				List<XYZ> list6 = new List<XYZ>();
				foreach (double[] item2 in list2)
				{
					list6.Add(transform_1.OfPoint(stairFlightProfile.QrRcF14SC3c(item2[0], item2[1]) + nDQZ2q0M5o4));
				}
				List<XYZ> list7 = new List<XYZ>();
				foreach (double[] item3 in DEPHkl9xLqC(list2))
				{
					list7.Add(transform_1.OfPoint(stairFlightProfile.QrRcF14SC3c(item3[0], item3[1]) + nDQZ2q0M5o4));
				}
				if (list7.Count >= 2)
				{
					List<XYZ> list8 = new List<XYZ>();
					foreach (double[] item4 in GLiHkMQZV8T(list4))
					{
						XYZ item = transform_1.OfPoint(stairFlightProfile.QrRcF14SC3c(item4[0], item4[1]) + nDQZ2q0M5o4);
						list8.Add(item);
					}
					List<Curve> list9 = new List<Curve>();
					if (!stairLayout_0.IsZigzag)
					{
						fgjHkmCZ4Sn(list9, list6);
						fgjHkmCZ4Sn(list9, list8);
						if (list8.Count >= 2 && list6.Count >= 2)
						{
							m5pHkjU4vDs(list9, list6[0], list8[0]);
							m5pHkjU4vDs(list9, list6[list6.Count - 1], list8[list8.Count - 1]);
						}
					}
					else
					{
						double num12 = ((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm) / 304.8;
						double num13 = num12;
						double num14 = Math.Max(0.0, stairLayout_0.MortarThicknessMm) / 304.8;
						double num15 = double_4 / 304.8;
						double num16 = ((hRrNpwheo5JIujDZ56OR_0.StepCount <= 0) ? (625.0 / 762.0) : ((hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] - hRrNpwheo5JIujDZ56OR_0.Stations[0]) / (double)hRrNpwheo5JIujDZ56OR_0.StepCount));
						double num17 = ((double)hRrNpwheo5JIujDZ56OR_0.FirstInterval * double_4 - double_5) / 304.8;
						int stepCount = hRrNpwheo5JIujDZ56OR_0.StepCount;
						bool flag2 = num2 >= stairImportedPlan_0.IntervalCount;
						double num18 = ((num3 <= 0.0) ? 0.0 : num3);
						double num19;
						if (num4 <= 0.0)
						{
							num19 = ((rc4UWYZ0JOqpVXY47qBS2 == null) ? 0.0 : 1.1482939632545932);
						}
						else
						{
							num19 = num4;
						}
						List<XYZ> list10 = new List<XYZ>();
						if (num18 <= 0.01)
						{
							list10.Add(R4KHFjqP8mU(0.0, num17));
						}
						else
						{
							list10.Add(R4KHFjqP8mU(0.0 - num18, num17 - num14));
							list10.Add(R4KHFjqP8mU(0.0, num17 - num14));
						}
						for (int i = 0; i < stepCount; i++)
						{
							double double_12 = (double)i * num16;
							double double_13 = (double)(i + 1) * num16;
							double double_14 = num17 + (double)(i + 1) * num15;
							list10.Add(R4KHFjqP8mU(double_12, double_14));
							list10.Add(R4KHFjqP8mU(double_13, double_14));
						}
						double num20 = (double)stepCount * num16;
						List<XYZ> list11 = new List<XYZ>();
						if (!flag2)
						{
							double num21 = num17 + (double)(stepCount + 1) * num15 - num14;
							list10.Add(R4KHFjqP8mU(num20, num21));
							double double_15 = num20 + num19;
							if (!(num19 <= 0.01))
							{
								list10.Add(R4KHFjqP8mU(double_15, num21));
							}
							double double_16 = num21 - num13;
							if (!(num19 <= 0.01))
							{
								list11.Add(R4KHFjqP8mU(double_15, double_16));
							}
							list11.Add(R4KHFjqP8mU(num20 + num12, double_16));
							double double_17 = num17 + (double)stepCount * num15 - num12;
							list11.Add(R4KHFjqP8mU(num20 + num12, double_17));
						}
						else
						{
							double num22 = num17 + (double)stepCount * num15;
							double double_18 = num20 + num19;
							if (!(num19 <= 0.01))
							{
								list10.Add(R4KHFjqP8mU(double_18, num22));
							}
							list11.Add(R4KHFjqP8mU(double_18, num22 - num12));
						}
						for (int num23 = stepCount - 1; num23 >= 0; num23--)
						{
							double double_19 = (double)num23 * num16 + num12;
							double double_20 = num17 + (double)(num23 + 1) * num15 - num12;
							double double_21 = num17 + (double)num23 * num15 - num12;
							list11.Add(R4KHFjqP8mU(double_19, double_20));
							list11.Add(R4KHFjqP8mU(double_19, double_21));
						}
						double double_22 = num17 - num12;
						list11.Add(R4KHFjqP8mU(0.0, double_22));
						if (!(num18 <= 0.01))
						{
							double double_23 = num17 - num14 - num13;
							list11.Add(R4KHFjqP8mU(0.0, double_23));
							list11.Add(R4KHFjqP8mU(0.0 - num18, double_23));
						}
						fgjHkmCZ4Sn(list9, list10);
						fgjHkmCZ4Sn(list9, list11);
						if (list10.Count >= 2 && list11.Count >= 2)
						{
							m5pHkjU4vDs(list9, list10[0], list11[list11.Count - 1]);
							m5pHkjU4vDs(list9, list10[list10.Count - 1], list11[0]);
						}
					}
					XYZ xYZ4 = transform_1.OfPoint(hRrNpwheo5JIujDZ56OR_0.Origin);
					XYZ xYZ5 = transform_1.OfPoint(hRrNpwheo5JIujDZ56OR_0.Origin + hRrNpwheo5JIujDZ56OR_0.WidthVector * hRrNpwheo5JIujDZ56OR_0.WidthInternal);
					if (!((xYZ5 - xYZ4).DotProduct(xYZ3) >= 0.0))
					{
						XYZ xYZ6 = xYZ4;
						xYZ4 = xYZ5;
						xYZ5 = xYZ6;
					}
					return new StairSectionInfo
					{
						Index = int_2,
						ViewName = $"HT-Auto ve {hRrNpwheo5JIujDZ56OR_0.FirstInterval + 1}..{hRrNpwheo5JIujDZ56OR_0.FirstInterval + hRrNpwheo5JIujDZ56OR_0.StepCount} (3-Seg)",
						PickedStartPoint = list7[0],
						PickedEndPoint = list7[list7.Count - 1],
						ViewNormal = xYZ3,
						ViewRight = xYZ,
						ViewUp = xYZ2,
						CuttingPlane = Plane.CreateByNormalAndOrigin(xYZ3, list7[0]),
						Profiles = list9,
						SupportBeamProfiles = list5,
						PickedPoints = list7,
						Width = hRrNpwheo5JIujDZ56OR_0.WidthInternal * 304.8,
						WidthEdgeStart = xYZ4,
						WidthEdgeEnd = xYZ5,
						WidthCenterPoint = (xYZ4 + xYZ5) / 2.0,
						HasStartSupportAnchor = ((rc4UWYZ0JOqpVXY47qBS != null) | flag),
						HasEndSupportAnchor = (rc4UWYZ0JOqpVXY47qBS2 != null),
						StartSupportAnchorLengthMm = ((rc4UWYZ0JOqpVXY47qBS != null) ? new double?(Math.Max(0.0, rc4UWYZ0JOqpVXY47qBS.WidthMm - double_6)) : ((double?)null)),
						EndSupportAnchorLengthMm = ((rc4UWYZ0JOqpVXY47qBS2 != null) ? new double?(Math.Max(0.0, rc4UWYZ0JOqpVXY47qBS2.WidthMm - double_6)) : ((double?)null)),
						StartAnchorVerticalDownOnly = flag,
						EndAnchorForceDown = (rc4UWYZ0JOqpVXY47qBS2 != null && rc4UWYZ0JOqpVXY47qBS2.IsProjectBeam && num2 >= stairImportedPlan_0.IntervalCount),
						IsZigzag = stairLayout_0.IsZigzag,
						FlightFirstInterval = hRrNpwheo5JIujDZ56OR_0.FirstInterval,
						StepCount = hRrNpwheo5JIujDZ56OR_0.StepCount,
						StepTreadMm = ((hRrNpwheo5JIujDZ56OR_0.StepCount <= 0) ? 250.0 : ((hRrNpwheo5JIujDZ56OR_0.Stations[hRrNpwheo5JIujDZ56OR_0.StepCount] - hRrNpwheo5JIujDZ56OR_0.Stations[0]) * 304.8 / (double)hRrNpwheo5JIujDZ56OR_0.StepCount)),
						StepRiserMm = double_4,
						BaseElevationMm = (double)hRrNpwheo5JIujDZ56OR_0.FirstInterval * double_4 - double_5,
						ZigzagThicknessMm = ((stairLayout_0.ZigzagThicknessMm <= 0.0) ? 100.0 : stairLayout_0.ZigzagThicknessMm),
						LandingDepthMm = ((stairLayout_0.LandingDepthMm <= 0.0) ? 1200.0 : stairLayout_0.LandingDepthMm),
						IsLastFlight = (num2 >= stairImportedPlan_0.IntervalCount),
						FlightOrigin = transform_1.OfPoint(hRrNpwheo5JIujDZ56OR_0.Origin + nDQZ2q0M5o4),
						FlightDirection = xYZ,
						FlightWidthVector = xYZ3.CrossProduct(xYZ2).Normalize()
					};
				}
				return null;
			}
			return null;
		}
		return null;
		XYZ R4KHFjqP8mU(double num24, double num25)
		{
			XYZ xYZ7 = hRrNpwheo5JIujDZ56OR_0.Origin + hRrNpwheo5JIujDZ56OR_0.Direction * num24 + XYZ.BasisZ * num25;
			return transform_1.OfPoint(xYZ7 + nDQZ2q0M5o4);
		}
	}

	private static Brush uQ9HkcCLO52(byte byte_0, byte byte_1, byte byte_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte_0, byte_1, byte_2));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private void pFtHkTHAmWc()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (fT0HYjwjijg.Sections.Any())
		{
			StairDetailingWindow stairDetailingWindow2 = D8rHYLackZe as StairDetailingWindow;
			if ((OTZHFYdFSkL != fT0HYjwjijg.Sections.Count || KhpHFdpmont != SelectedSection) && stairDetailingWindow2 != null)
			{
				stairDetailingWindow2.epBsfLexmb1.Matrix = Matrix.Identity;
				xjMHFp85jJr = null;
			}
			OTZHFYdFSkL = fT0HYjwjijg.Sections.Count;
			KhpHFdpmont = SelectedSection;
			Kq5HFtjiPG5 = null;
			DNeHFzb4IJK = null;
			double double_ = ((((FrameworkElement)SJXHYUliBAr).ActualWidth <= 0.0) ? 800.0 : ((FrameworkElement)SJXHYUliBAr).ActualWidth);
			double double_2 = ((((FrameworkElement)SJXHYUliBAr).ActualHeight <= 0.0) ? 400.0 : ((FrameworkElement)SJXHYUliBAr).ActualHeight);
			wKZHdltiLnZ = null;
			if (SelectedSection != null)
			{
				vcFHkRBbDrG(SelectedSection, double_, double_2);
			}
			else
			{
				YjLHkJpp4sq(double_, double_2);
			}
			P0JHAkchNvT();
			QnQHAdal6jl();
			fylHk3v60yZ(stairDetailingWindow2, double_, double_2);
		}
	}

	private void fylHk3v60yZ(StairDetailingWindow stairDetailingWindow_0, double double_4, double double_5)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		if (stairDetailingWindow_0 != null && eHGHYyJpyb6 != null && xjMHFp85jJr != eHGHYyJpyb6)
		{
			xjMHFp85jJr = eHGHYyJpyb6;
			if (Kq5HFtjiPG5.HasValue && DNeHFzb4IJK.HasValue)
			{
				Rect value = DNeHFzb4IJK.Value;
				double num = Math.Max(1.0, value.Width + 120.0);
				double num2 = Math.Max(1.0, value.Height + 120.0);
				double val = Math.Min(double_4 * 0.82 / num, double_5 * 0.74 / num2);
				val = Math.Max(1.0, Math.Min(1.8, val));
				Matrix identity = Matrix.Identity;
				double num3 = val;
				double num4 = val;
				Point value2 = Kq5HFtjiPG5.Value;
				double x = value2.X;
				value2 = Kq5HFtjiPG5.Value;
				identity.ScaleAt(num3, num4, x, value2.Y);
				Point val2 = identity.Transform(Kq5HFtjiPG5.Value);
				identity.Translate(double_4 / 2.0 - val2.X, double_5 / 2.0 - val2.Y);
				stairDetailingWindow_0.epBsfLexmb1.Matrix = identity;
			}
		}
	}

	private void XSlHkZAH7CZ(StairSectionInfo stairSectionInfo_3, XYZ xyz_0, XYZ xyz_1, double double_4, double double_5, double double_6)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (stairSectionInfo_3?.PickedPoints != null && stairSectionInfo_3.PickedPoints.Count != 0)
		{
			for (int i = 0; i < stairSectionInfo_3.PickedPoints.Count; i++)
			{
				Point val = zIKHAV0CO9U(stairSectionInfo_3.PickedPoints[i], stairSectionInfo_3.PickedStartPoint, xyz_0, xyz_1);
				double num = val.X * double_4 + double_5;
				double num2 = double_6 - val.Y * double_4;
				System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
				{
					Width = 9.0,
					Height = 9.0,
					Stroke = Brushes.White,
					StrokeThickness = 1.4,
					Fill = Brushes.Transparent
				};
				Canvas.SetLeft(element, num - 4.5);
				Canvas.SetTop(element, num2 - 4.5);
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
				TextBlock element2 = new TextBlock
				{
					Text = i.ToString(),
					Foreground = Brushes.White,
					FontSize = 10.0
				};
				Canvas.SetLeft(element2, num + 6.0);
				Canvas.SetTop(element2, num2 - 14.0);
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element2);
			}
		}
	}

	private void GYUHkPrqYkF(StairSectionInfo stairSectionInfo_3, XYZ xyz_0, XYZ xyz_1, double double_4, double double_5, double double_6)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (stairSectionInfo_3?.Profiles == null)
		{
			return;
		}
		foreach (Curve profile in stairSectionInfo_3.Profiles)
		{
			double num = profile.Length * 304.8;
			if (!(num < 20.0))
			{
				Point val = zIKHAV0CO9U(profile.GetEndPoint(0), stairSectionInfo_3.PickedStartPoint, xyz_0, xyz_1);
				Point val2 = zIKHAV0CO9U(profile.GetEndPoint(1), stairSectionInfo_3.PickedStartPoint, xyz_0, xyz_1);
				double num2 = (val.X + val2.X) / 2.0 * double_4 + double_5;
				double num3 = double_6 - (val.Y + val2.Y) / 2.0 * double_4;
				TextBlock element = new TextBlock
				{
					Text = num.ToString("F0"),
					Foreground = Brushes.Gold,
					FontSize = 11.0,
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(170, 0, 0, 0))
				};
				Canvas.SetLeft(element, num2 + 3.0);
				Canvas.SetTop(element, num3 - 16.0);
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
			}
		}
	}

	private void vcFHkRBbDrG(StairSectionInfo stairSectionInfo_3, double double_4, double double_5)
	{
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (!stairSectionInfo_3.Profiles.Any())
		{
			return;
		}
		XYZ FfFZIlyu5Fr = stairSectionInfo_3.ViewRight ?? XYZ.BasisX;
		XYZ rAJZIMIRiDu = stairSectionInfo_3.ViewUp ?? XYZ.BasisZ;
		List<Curve> list = stairSectionInfo_3.SupportBeamProfiles ?? new List<Curve>();
		List<Point> source = stairSectionInfo_3.Profiles.SelectMany((Curve c) => new XYZ[2]
		{
			c.GetEndPoint(0),
			c.GetEndPoint(1)
		}).Select((XYZ p) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return zIKHAV0CO9U(p, stairSectionInfo_3.PickedStartPoint, FfFZIlyu5Fr, rAJZIMIRiDu);
		}).ToList();
		double num = source.Min((Point p) => p.X);
		double num2 = source.Max((Point p) => p.X);
		double num3 = source.Min((Point p) => p.Y);
		double num4 = source.Max((Point p) => p.Y);
		double num5 = num2 - num;
		double num6 = num4 - num3;
		double num7 = Math.Min((double_4 - 100.0) / num5, (double_5 - 100.0) / num6);
		if (double.IsInfinity(num7) || double.IsNaN(num7))
		{
			num7 = 1.0;
		}
		double num8 = (double_4 - num5 * num7) / 2.0 - num * num7;
		double num9 = (double_5 + num6 * num7) / 2.0 + num3 * num7;
		wKZHdltiLnZ = stairSectionInfo_3;
		VSuHdMZdkxQ = num7;
		KrvHd95s1ru = num8;
		YfwHdx4v2Au = num9;
		foreach (Curve profile in stairSectionInfo_3.Profiles)
		{
			Point val = zIKHAV0CO9U(profile.GetEndPoint(0), stairSectionInfo_3.PickedStartPoint, FfFZIlyu5Fr, rAJZIMIRiDu);
			Point val2 = zIKHAV0CO9U(profile.GetEndPoint(1), stairSectionInfo_3.PickedStartPoint, FfFZIlyu5Fr, rAJZIMIRiDu);
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = val.X * num7 + num8,
				Y1 = num9 - val.Y * num7,
				X2 = val2.X * num7 + num8,
				Y2 = num9 - val2.Y * num7,
				Stroke = Brushes.Gold,
				StrokeThickness = 1.6,
				Opacity = ((SelectedRebar != null) ? 0.55 : 0.9)
			};
			((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
		}
		IEnumerable<Curve> enumerable;
		if (!ShowSupportBeams)
		{
			enumerable = Enumerable.Empty<Curve>();
		}
		else
		{
			IEnumerable<Curve> enumerable2 = list;
			enumerable = enumerable2;
		}
		foreach (Curve item in enumerable)
		{
			Point val3 = zIKHAV0CO9U(item.GetEndPoint(0), stairSectionInfo_3.PickedStartPoint, FfFZIlyu5Fr, rAJZIMIRiDu);
			Point val4 = zIKHAV0CO9U(item.GetEndPoint(1), stairSectionInfo_3.PickedStartPoint, FfFZIlyu5Fr, rAJZIMIRiDu);
			((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
			{
				X1 = val3.X * num7 + num8,
				Y1 = num9 - val3.Y * num7,
				X2 = val4.X * num7 + num8,
				Y2 = num9 - val4.Y * num7,
				Stroke = Brushes.DarkOrange,
				StrokeThickness = 2.2,
				Opacity = ((SelectedRebar == null) ? 0.95 : 0.58)
			});
		}
		if (SelectedRebar == null || ShowOutlineDim)
		{
			XSlHkZAH7CZ(stairSectionInfo_3, FfFZIlyu5Fr, rAJZIMIRiDu, num7, num8, num9);
		}
		if (ShowOutlineDim)
		{
			GYUHkPrqYkF(stairSectionInfo_3, FfFZIlyu5Fr, rAJZIMIRiDu, num7, num8, num9);
		}
		List<(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double)> list2 = new List<(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double)>();
		double val5 = stairSectionInfo_3.PickedStartPoint.DotProduct(FfFZIlyu5Fr);
		double val6 = stairSectionInfo_3.PickedEndPoint.DotProduct(FfFZIlyu5Fr);
		list2.Add((stairSectionInfo_3, stairSectionInfo_3.Profiles.ToList(), list.ToList(), 0.0, 0.0, Math.Min(val5, val6), Math.Max(val5, val6)));
		vuBHkDHIM7c(list2, num7, num8, num9);
	}

	private void YjLHkJpp4sq(double double_4, double double_5)
	{
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		XYZ pickedStartPoint = fT0HYjwjijg.Sections[0].PickedStartPoint;
		List<Point> list = new List<Point>();
		double num = 0.0;
		List<(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double)> list2 = new List<(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double)>();
		foreach (StairSectionInfo AQPZIRYC4qj in fT0HYjwjijg.Sections)
		{
			if (!AQPZIRYC4qj.Profiles.Any())
			{
				continue;
			}
			XYZ oRtZIJXQqFJ = AQPZIRYC4qj.ViewRight ?? XYZ.BasisX;
			XYZ Iw4ZIDKZosU = AQPZIRYC4qj.ViewUp ?? XYZ.BasisZ;
			double num2 = AQPZIRYC4qj.PickedStartPoint.Z - pickedStartPoint.Z;
			double val = AQPZIRYC4qj.PickedStartPoint.DotProduct(oRtZIJXQqFJ);
			double val2 = AQPZIRYC4qj.PickedEndPoint.DotProduct(oRtZIJXQqFJ);
			double num3 = Math.Min(val, val2);
			double num4 = Math.Max(val, val2);
			List<Curve> list3 = new List<Curve>();
			foreach (Curve profile in AQPZIRYC4qj.Profiles)
			{
				double val3 = profile.GetEndPoint(0).DotProduct(oRtZIJXQqFJ);
				double val4 = profile.GetEndPoint(1).DotProduct(oRtZIJXQqFJ);
				if (Math.Max(val3, val4) >= num3 - 0.01 && Math.Min(val3, val4) <= num4 + 0.01)
				{
					list3.Add(profile);
				}
			}
			if (!list3.Any())
			{
				continue;
			}
			List<Curve> item = (AQPZIRYC4qj.SupportBeamProfiles ?? new List<Curve>()).ToList();
			List<Point> list4 = list3.SelectMany((Curve c) => new XYZ[2]
			{
				c.GetEndPoint(0),
				c.GetEndPoint(1)
			}).Select((XYZ p) =>
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				return zIKHAV0CO9U(p, AQPZIRYC4qj.PickedStartPoint, oRtZIJXQqFJ, Iw4ZIDKZosU);
			}).ToList();
			double num5 = list4.Min((Point p) => p.X);
			double num6 = list4.Max((Point p) => p.X);
			double num7 = num - num5;
			list2.Add((AQPZIRYC4qj, list3, item, num7, num2, num3, num4));
			foreach (Point item3 in list4)
			{
				Point current2 = item3;
				list.Add(new Point(current2.X + num7, current2.Y + num2));
			}
			num += num6 - num5;
		}
		if (!list.Any())
		{
			return;
		}
		double num8 = list.Min((Point p) => p.X);
		double num9 = list.Max((Point p) => p.X);
		double num10 = list.Min((Point p) => p.Y);
		double num11 = list.Max((Point p) => p.Y);
		double num12 = Math.Min((double_4 - 100.0) / (num9 - num8), (double_5 - 100.0) / (num11 - num10));
		if (double.IsInfinity(num12) || double.IsNaN(num12))
		{
			num12 = 1.0;
		}
		double num13 = (double_4 - (num9 - num8) * num12) / 2.0 - num8 * num12;
		double num14 = (double_5 + (num11 - num10) * num12) / 2.0 + num10 * num12;
		foreach (var item4 in list2)
		{
			XYZ xyz_ = item4.Item1.ViewRight ?? XYZ.BasisX;
			XYZ xyz_2 = item4.Item1.ViewUp ?? XYZ.BasisZ;
			foreach (Curve item5 in item4.Item2)
			{
				Point val5 = zIKHAV0CO9U(item5.GetEndPoint(0), item4.Item1.PickedStartPoint, xyz_, xyz_2);
				Point val6 = zIKHAV0CO9U(item5.GetEndPoint(1), item4.Item1.PickedStartPoint, xyz_, xyz_2);
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = (val5.X + item4.Item4) * num12 + num13,
					Y1 = num14 - (val5.Y + item4.Item5) * num12,
					X2 = (val6.X + item4.Item4) * num12 + num13,
					Y2 = num14 - (val6.Y + item4.Item5) * num12,
					Stroke = Brushes.Gold,
					StrokeThickness = 1.4,
					Opacity = ((SelectedRebar == null) ? 0.85 : 0.5)
				};
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
			}
			IEnumerable<Curve> enumerable;
			if (!ShowSupportBeams)
			{
				enumerable = Enumerable.Empty<Curve>();
			}
			else
			{
				IEnumerable<Curve> item2 = item4.Item3;
				enumerable = item2;
			}
			foreach (Curve item6 in enumerable)
			{
				Point val7 = zIKHAV0CO9U(item6.GetEndPoint(0), item4.Item1.PickedStartPoint, xyz_, xyz_2);
				Point val8 = zIKHAV0CO9U(item6.GetEndPoint(1), item4.Item1.PickedStartPoint, xyz_, xyz_2);
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
				{
					X1 = (val7.X + item4.Item4) * num12 + num13,
					Y1 = num14 - (val7.Y + item4.Item5) * num12,
					X2 = (val8.X + item4.Item4) * num12 + num13,
					Y2 = num14 - (val8.Y + item4.Item5) * num12,
					Stroke = Brushes.DarkOrange,
					StrokeThickness = 2.0,
					Opacity = ((SelectedRebar == null) ? 0.95 : 0.55)
				});
			}
		}
		vuBHkDHIM7c(list2, num12, num13, num14);
	}

	private void vuBHkDHIM7c(List<(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double)> list_3, double double_4, double double_5, double double_6)
	{
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Unknown result type (might be due to invalid IL or missing references)
		//IL_0957: Unknown result type (might be due to invalid IL or missing references)
		//IL_095a: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0837: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		if (!list_3.Any())
		{
			return;
		}
		VseHk1Q4aC4();
		T5yHk74OUQq();
		int num = 1;
		int num2 = 1;
		vJHHANGd4fA($"DrawRebarPreviewUnrolled: _longitudinalRebarList count = {XrQHYrRx6mv.Count}");
		foreach (StairRebarLine rebar in XrQHYrRx6mv)
		{
			vJHHANGd4fA($"  Rebar: IsEnabled={rebar.IsEnabled}, SectionIndex={rebar.SectionIndex}, Curves count={rebar.Curves?.Count ?? 0}, IsTop={rebar.IsTop}");
			if (!rebar.IsEnabled || rebar.Curves == null || !rebar.Curves.Any() || qofHFHLCHPq(rebar.SectionIndex))
			{
				continue;
			}
			(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double) qh9ZIB9uOV1 = list_3.FirstOrDefault(((StairSectionInfo section, List<Curve> clippedCurves, List<Curve> beamCurves, double xShift, double yShift, double minX, double maxX) di) => di.section.Index == rebar.SectionIndex);
			XYZ tmGZIGFyJ3J;
			XYZ LpiZIhskyHP;
			if (qh9ZIB9uOV1.Item1 != null)
			{
				tmGZIGFyJ3J = qh9ZIB9uOV1.Item1.ViewRight ?? XYZ.BasisX;
				LpiZIhskyHP = qh9ZIB9uOV1.Item1.ViewUp ?? XYZ.BasisZ;
				bool flag = rebar == SelectedRebar;
				if (!ShowLongitudinalRebar && !flag)
				{
					continue;
				}
				Brush brush = ((!flag) ? iPrHFV3IE2n(rebar) : WG2HFFsHJJm);
				int num3 = ((!rebar.IsTop) ? num2++ : num++);
				List<Curve> list = QpmHkwe0kAo(rebar);
				List<Point> list2 = ((!flag) ? null : new List<Point>());
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					Curve curve = list[num4];
					Point val = GTdHFNrpOIR(curve.GetEndPoint(0));
					Point val2 = GTdHFNrpOIR(curve.GetEndPoint(1));
					double num5 = val.X * double_4 + double_5;
					double num6 = double_6 - val.Y * double_4;
					double num7 = val2.X * double_4 + double_5;
					double num8 = double_6 - val2.Y * double_4;
					if (flag)
					{
						list2.Add(new Point(num5, num6));
						list2.Add(new Point(num7, num8));
					}
					vJHHANGd4fA($"    Curve[{num4}]: 3D_S={U5aHAcDVjwi(curve.GetEndPoint(0))}, 3D_E={U5aHAcDVjwi(curve.GetEndPoint(1))}");
					vJHHANGd4fA($"              Canvas_S=({num5:F3},{num6:F3}), Canvas_E=({num7:F3},{num8:F3})");
					if (flag)
					{
						((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
						{
							X1 = num5,
							Y1 = num6,
							X2 = num7,
							Y2 = num8,
							Stroke = Brushes.Black,
							StrokeThickness = 6.5,
							Opacity = 0.75
						});
					}
					((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = num5,
						Y1 = num6,
						X2 = num7,
						Y2 = num8,
						Stroke = brush,
						StrokeThickness = ((!flag) ? 2.0 : 3.6),
						StrokeDashArray = null,
						Opacity = ((!((SelectedRebar == null) | flag)) ? 0.28 : 1.0)
					});
					lDfHA4NyVWM(rebar, num4, num5, num6, num7, num8);
					if (flag)
					{
						double num9 = Math.Atan2(num8 - num6, num7 - num5) * 180.0 / Math.PI;
						if (!(num9 <= 90.0))
						{
							num9 -= 180.0;
						}
						if (!(num9 >= -90.0))
						{
							num9 += 180.0;
						}
						double num10 = num7 - num5;
						double num11 = num8 - num6;
						double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
						double num13 = ((num12 <= 1E-06) ? 0.0 : ((0.0 - num11) / num12));
						double num14 = ((num12 <= 1E-06) ? (-1.0) : (num10 / num12));
						if (!(num14 <= 0.0))
						{
							num13 = 0.0 - num13;
							num14 = 0.0 - num14;
						}
						TextBlock element = new TextBlock
						{
							Text = $"{curve.Length * 304.8:F0}",
							Foreground = WG2HFFsHJJm,
							FontSize = 9.0,
							FontWeight = FontWeights.Bold,
							Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
							Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(185, 15, 18, 24)),
							RenderTransformOrigin = new Point(0.5, 0.5),
							RenderTransform = new RotateTransform(num9)
						};
						Canvas.SetLeft(element, (num5 + num7) / 2.0 + num13 * 12.0 - 12.0);
						Canvas.SetTop(element, (num6 + num8) / 2.0 + num14 * 12.0 - 7.0);
						((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
					}
				}
				if (flag && list.Count > 0)
				{
					Point point_ = GTdHFNrpOIR(list[0].GetEndPoint(0));
					Point point_2 = GTdHFNrpOIR(list[list.Count - 1].GetEndPoint(1));
					LruHkbHclxU(point_, double_4, double_5, double_6, "Đ");
					LruHkbHclxU(point_2, double_4, double_5, double_6, "C");
					Kq5HFtjiPG5 = new Point((point_.X + point_2.X) / 2.0 * double_4 + double_5, double_6 - (point_.Y + point_2.Y) / 2.0 * double_4);
					if (list2.Count > 0)
					{
						double num15 = list2.Min((Point p) => p.X);
						double num16 = list2.Max((Point p) => p.X);
						double num17 = list2.Min((Point p) => p.Y);
						double num18 = list2.Max((Point p) => p.Y);
						DNeHFzb4IJK = new Rect(num15, num17, Math.Max(1.0, num16 - num15), Math.Max(1.0, num18 - num17));
					}
				}
				if (list.Any())
				{
					Curve curve2 = list.OrderByDescending((Curve c) => c.Length).First();
					Point val3 = zIKHAV0CO9U(curve2.Evaluate(0.5, normalized: true), qh9ZIB9uOV1.Item1.PickedStartPoint, tmGZIGFyJ3J, LpiZIhskyHP);
					Point val4 = new Point(val3.X + qh9ZIB9uOV1.Item4, val3.Y + qh9ZIB9uOV1.Item5);
					TextBlock element2 = new TextBlock
					{
						Text = num3.ToString(),
						Foreground = brush,
						FontSize = 10.0,
						FontWeight = FontWeights.Bold,
						Opacity = ((!((SelectedRebar == null) | flag)) ? 0.25 : 1.0)
					};
					Canvas.SetLeft(element2, val4.X * double_4 + double_5 + 5.0);
					Canvas.SetTop(element2, double_6 - val4.Y * double_4 - 15.0);
					((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element2);
				}
			}
			else
			{
				vJHHANGd4fA($"    itemDraw.section is NULL for SectionIndex={rebar.SectionIndex}!");
			}
			Point GTdHFNrpOIR(XYZ xyz_0)
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				Point val5 = zIKHAV0CO9U(xyz_0, qh9ZIB9uOV1.Item1.PickedStartPoint, tmGZIGFyJ3J, LpiZIhskyHP);
				return new Point(val5.X + qh9ZIB9uOV1.Item4, val5.Y + qh9ZIB9uOV1.Item5);
			}
		}
		foreach (var item in list_3)
		{
			(StairSectionInfo, List<Curve>, List<Curve>, double, double, double, double) L5OZIQCA37q = item;
			XYZ djCZI6lmVbQ = L5OZIQCA37q.Item1.ViewRight ?? XYZ.BasisX;
			XYZ DA4ZIr1E5io = L5OZIQCA37q.Item1.ViewUp ?? XYZ.BasisZ;
			Func<XYZ, Point> func_ = (XYZ pt) =>
			{
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				Point val5 = zIKHAV0CO9U(pt, L5OZIQCA37q.Item1.PickedStartPoint, djCZI6lmVbQ, DA4ZIr1E5io);
				return new Point(val5.X + L5OZIQCA37q.Item4, val5.Y + L5OZIQCA37q.Item5);
			};
			if (!vqfHFUI1GP7(L5OZIQCA37q.Item1))
			{
				yqTHAt7QBTQ(L5OZIQCA37q.Item1, func_, double_4, double_5, double_6);
			}
			else
			{
				d3xHFxrnF0E(L5OZIQCA37q.Item1, func_, double_4, double_5, double_6);
			}
		}
	}

	private void LruHkbHclxU(Point point_0, double double_4, double double_5, double double_6, string string_4)
	{
		double num = point_0.X * double_4 + double_5;
		double num2 = double_6 - point_0.Y * double_4;
		System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
		{
			Width = 8.0,
			Height = 8.0,
			Fill = WG2HFFsHJJm,
			Stroke = Brushes.Black,
			StrokeThickness = 1.0
		};
		Canvas.SetLeft(element, num - 4.0);
		Canvas.SetTop(element, num2 - 4.0);
		((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
		TextBlock element2 = new TextBlock
		{
			Text = string_4,
			Foreground = WG2HFFsHJJm,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element2, num + 6.0);
		Canvas.SetTop(element2, num2 - 16.0);
		((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element2);
	}

	private void YroHkvQnZ4g(Point point_0, Point point_1, Brush brush_1, double double_4, double double_5, double double_6, bool bool_17, double double_7, double double_8, double double_9, StairRebarSegment stairRebarSegment_1 = null)
	{
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		double num = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarSpacing / 304.8;
		double num2 = Math.Sqrt(Math.Pow(point_1.X - point_0.X, 2.0) + Math.Pow(point_1.Y - point_0.Y, 2.0));
		int num3 = Math.Max(1, (int)Math.Ceiling(num2 / num - 1E-06));
		bool flag = stairRebarSegment_1 != null && stairRebarSegment_1 == ctcHdmbcV1V;
		double num4 = point_1.X - point_0.X;
		double num5 = point_1.Y - point_0.Y;
		double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
		double num7 = (0.0 - num5) / num6;
		double num8 = num4 / num6;
		double num9 = 0.5 * double_7 + 0.5 * double_8;
		if (!(Math.Abs(num5) > 0.8 * num6))
		{
			if (!bool_17)
			{
				if (!(num8 >= 0.0))
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
			}
			else if (num8 > 0.0)
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
		}
		else if (bool_17)
		{
			if (num7 > 0.0)
			{
				num7 = 0.0 - num7;
				num8 = 0.0 - num8;
			}
		}
		else if (num7 < 0.0)
		{
			num7 = 0.0 - num7;
			num8 = 0.0 - num8;
		}
		for (int i = 0; i <= num3; i++)
		{
			double num10 = (double)i / (double)num3;
			Point val = new Point(point_0.X + num4 * num10 + num7 * num9, point_0.Y + num5 * num10 + num8 * num9);
			double num11 = ((!flag) ? 5.5 : 7.5);
			System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
			{
				Width = num11,
				Height = num11,
				Fill = Brushes.Magenta,
				Stroke = (flag ? Brushes.Yellow : Brushes.Black),
				StrokeThickness = ((!flag) ? 0.8 : 1.4),
				Opacity = (flag ? 1.0 : double_9)
			};
			if (stairRebarSegment_1 != null)
			{
				ellipse.Cursor = Cursors.Hand;
				ellipse.ToolTip = stairRebarSegment_1.SegmentName + " - " + stairRebarSegment_1.Layer + ": bấm để chọn, rồi kéo 2 nút vuông ở hai đầu để chỉnh phạm vi rải";
				ellipse.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
				{
					e.Handled = true;
					SelectedDistSegment = stairRebarSegment_1;
				};
			}
			Canvas.SetLeft(ellipse, val.X * double_4 + double_5 - num11 / 2.0);
			Canvas.SetTop(ellipse, double_6 - val.Y * double_4 - num11 / 2.0);
			((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(ellipse);
		}
	}

	private (double, double, bool) OetHkBkUaiE(Point point_0, Point point_1, List<(Point, Point)> list_3)
	{
		double num = point_1.X - point_0.X;
		double num2 = point_1.Y - point_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.0001)
		{
			double double_ = (point_0.X + point_1.X) / 2.0;
			double double_2 = (point_0.Y + point_1.Y) / 2.0;
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = num2 / num3;
			double num7 = (0.0 - num) / num3;
			double num8 = 2.0;
			double num9 = Q5hHkGpoSAD(double_, double_2, num4, num5, list_3, num8);
			double num10 = Q5hHkGpoSAD(double_, double_2, num6, num7, list_3, num8);
			bool flag = false;
			flag = (!(num9 >= num8) && num10 >= num8) || ((num10 >= num8 || !(num9 >= num8)) && !(num9 >= num10));
			double item = ((!flag) ? num6 : num4);
			double num11 = ((!flag) ? num7 : num5);
			bool item2 = num11 < 0.0;
			return (item, num11, item2);
		}
		return (0.0, 0.0, false);
	}

	private double Q5hHkGpoSAD(double double_4, double double_5, double double_6, double double_7, List<(Point, Point)> list_3, double double_8)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MaxValue;
		foreach (var item in list_3)
		{
			Point val = item.Item1;
			double x = val.X;
			val = item.Item1;
			double y = val.Y;
			val = item.Item2;
			double x2 = val.X;
			val = item.Item2;
			double y2 = val.Y;
			double num2 = double_4 + double_6;
			double num3 = double_5 + double_7;
			double num4 = (x - x2) * (double_5 - num3) - (y - y2) * (double_4 - num2);
			if (!(Math.Abs(num4) < 1E-06))
			{
				double num5 = ((x - double_4) * (double_5 - num3) - (y - double_5) * (double_4 - num2)) / num4;
				double num6 = (0.0 - ((x - x2) * (y - double_5) - (y - y2) * (x - double_4))) / num4;
				if (num5 >= 0.0 && num5 <= 1.0 && num6 > 0.001 && num6 < num)
				{
					num = num6;
				}
			}
		}
		return num;
	}

	public List<XYZ> MXXHkhUH5Sc()
	{
		return vkOHY0ESRKy;
	}

	private List<Curve> QpmHkwe0kAo(StairRebarLine stairRebarLine_2)
	{
		List<Curve> list = TPVHkQlMMPu(stairRebarLine_2);
		if (list.Count != 0)
		{
			return (from c in StairCurveHelper.k6THttDdk6s(list, stairRebarLine_2.SegmentOffsetsMm, stairRebarLine_2.ViewNormal, stairRebarLine_2.ViewUp)
				select StairCurveHelper.MBBHtzm6YOL(c, stairRebarLine_2.bgXHpDZyJSt())).ToList();
		}
		return list;
	}

	private List<Curve> TPVHkQlMMPu(StairRebarLine stairRebarLine_2)
	{
		if (stairRebarLine_2?.Curves == null || ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair == null)
		{
			return new List<Curve>();
		}
		List<Curve> ilist_ = stairRebarLine_2.t0tHpZZmRmE();
		bool isAnchorBendFlipped = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.IsAnchorBendFlipped;
		return StairCurveHelper.QQPHzVJThVG(ilist_, stairRebarLine_2.HasStartAnchor, stairRebarLine_2.HasEndAnchor, stairRebarLine_2.IsTop, stairRebarLine_2.t2gHpvZ1had(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorLength) / 304.8, stairRebarLine_2.yU5HpBhlZx0(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorLength) / 304.8, stairRebarLine_2.Vb0HpGZEPLt(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorBendLength) / 304.8, stairRebarLine_2.LenAdjustStart / 304.8, stairRebarLine_2.LenAdjustEnd / 304.8, isAnchorBendFlipped ^ stairRebarLine_2.BendFlipStart, isAnchorBendFlipped ^ stairRebarLine_2.BendFlipEnd, stairRebarLine_2.StartAnchorVerticalDownOnly, stairRebarLine_2.EndAnchorForceDown);
	}

	internal XYZ znZHk6FxDje(StairRebarLine stairRebarLine_2, Curve curve_0)
	{
		object obj;
		if (stairRebarLine_2 != null)
		{
			obj = stairRebarLine_2.bgXHpDZyJSt();
			if (obj != null)
			{
				goto IL_0012;
			}
		}
		else
		{
			obj = null;
		}
		obj = XYZ.Zero;
		goto IL_0012;
		IL_0012:
		XYZ xYZ = (XYZ)obj;
		if (stairRebarLine_2 == null || curve_0 == null)
		{
			return xYZ;
		}
		if (stairRebarLine_2.AutoRawOffsetsMm.Count > 0 && stairRebarLine_2.Curves != null)
		{
			XYZ xYZ2 = curve_0.Evaluate(0.5, normalized: true);
			XYZ source = (curve_0.GetEndPoint(1) - curve_0.GetEndPoint(0)).Normalize();
			for (int i = 0; i < stairRebarLine_2.Curves.Count; i++)
			{
				if (!stairRebarLine_2.AutoRawOffsetsMm.TryGetValue(i, out var value))
				{
					continue;
				}
				XYZ endPoint = stairRebarLine_2.Curves[i].GetEndPoint(0);
				XYZ xYZ3 = (stairRebarLine_2.Curves[i].GetEndPoint(1) - endPoint).Normalize();
				if (xYZ3.CrossProduct(source).GetLength() <= 0.001)
				{
					XYZ xYZ4 = xYZ2 - endPoint;
					if (!((xYZ4 - xYZ3 * xYZ4.DotProduct(xYZ3)).GetLength() > 5.0 / 762.0))
					{
						xYZ += StairCurveHelper.K2xHtponyQG(xYZ3, stairRebarLine_2.ViewNormal, stairRebarLine_2.ViewUp) * (value / 304.8);
						break;
					}
				}
			}
		}
		if (stairRebarLine_2.SegmentOffsetsMm.Count != 0)
		{
			XYZ xYZ5 = curve_0.Evaluate(0.5, normalized: true);
			XYZ source2 = (curve_0.GetEndPoint(1) - curve_0.GetEndPoint(0)).Normalize();
			List<Curve> list = TPVHkQlMMPu(stairRebarLine_2);
			for (int j = 0; j < list.Count; j++)
			{
				double num = stairRebarLine_2.VdWHpP1Ony2(j);
				if (!(Math.Abs(num) >= 1E-06))
				{
					continue;
				}
				XYZ endPoint2 = list[j].GetEndPoint(0);
				XYZ xYZ6 = (list[j].GetEndPoint(1) - endPoint2).Normalize();
				if (!(xYZ6.CrossProduct(source2).GetLength() > 0.001))
				{
					XYZ xYZ7 = xYZ5 - endPoint2;
					if (!((xYZ7 - xYZ6 * xYZ7.DotProduct(xYZ6)).GetLength() > 5.0 / 762.0))
					{
						return xYZ + StairCurveHelper.K2xHtponyQG(xYZ6, stairRebarLine_2.ViewNormal, stairRebarLine_2.ViewUp) * (num / 304.8);
					}
				}
			}
			return xYZ;
		}
		return xYZ;
	}

	private void n50Hkr2JGBi()
	{
		LGSHYSL0PqQ.Clear();
		double num = 0.0;
		StairRebarLine o1jZ0kDfDbC = eHGHYyJpyb6;
		object obj;
		if (o1jZ0kDfDbC != null)
		{
			StairSectionInfo? stairSectionInfo = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == o1jZ0kDfDbC.SectionIndex);
			if (stairSectionInfo == null)
			{
				obj = null;
			}
			else
			{
				obj = stairSectionInfo.ViewUp;
				if (obj != null)
				{
					goto IL_021a;
				}
			}
			obj = XYZ.BasisZ;
			goto IL_021a;
		}
		goto IL_0495;
		IL_021a:
		XYZ source = (XYZ)obj;
		List<Curve> list = TPVHkQlMMPu(o1jZ0kDfDbC);
		List<Curve> list2 = QpmHkwe0kAo(o1jZ0kDfDbC);
		bool flag = list2.Count == list.Count;
		double anchorLength = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorLength;
		double num2 = o1jZ0kDfDbC.Vb0HpGZEPLt(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorBendLength) / 304.8;
		bool flag2 = (o1jZ0kDfDbC.HasStartAnchor && !(o1jZ0kDfDbC.t2gHpvZ1had(anchorLength) <= 1E-06)) || o1jZ0kDfDbC.LenAdjustStart > 1E-06;
		bool flag3 = (o1jZ0kDfDbC.HasEndAnchor && !(o1jZ0kDfDbC.yU5HpBhlZx0(anchorLength) <= 1E-06)) || o1jZ0kDfDbC.LenAdjustEnd > 1E-06;
		bool num3 = !(num2 <= 0.01) || (o1jZ0kDfDbC.StartAnchorVerticalDownOnly && o1jZ0kDfDbC.t2gHpvZ1had(anchorLength) / 304.8 > 0.01);
		bool flag4 = (num3 & flag2) && list.Count > o1jZ0kDfDbC.Curves.Count;
		bool flag5 = (num3 & flag3) && list.Count > o1jZ0kDfDbC.Curves.Count + (flag4 ? 1 : 0);
		int num4 = (flag4 ? 1 : 0);
		int num5 = list.Count - 1 - (flag5 ? 1 : 0);
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			Curve curve = list[num6];
			double num7 = ((!flag) ? curve : list2[num6]).Length * 304.8;
			double num8 = Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize().DotProduct(source));
			string text;
			if (num8 >= 0.1)
			{
				text = ((!(num8 <= 0.8)) ? "Đứng" : "Xiên");
			}
			else
			{
				text = "Ngang";
			}
			string string_ = text;
			RebarSegmentEditKind rebarSegmentEditKind_ = RebarSegmentEditKind.None;
			string string_2 = "Theo hình học cầu thang; không chỉnh trực tiếp.";
			if (flag4 && num6 == 0)
			{
				string_ = "Bẻ Z đầu";
				rebarSegmentEditKind_ = RebarSegmentEditKind.Bend;
				string_2 = "Chỉnh chiều dài Bẻ Z của thanh; áp dụng cho các đầu có bẻ.";
			}
			else if (!flag5 || num6 != list.Count - 1)
			{
				if (num6 == num4 && num4 < num5)
				{
					string_ = (o1jZ0kDfDbC.HasStartAnchor ? ("Neo đầu · " + text) : ("Đầu · " + text));
					rebarSegmentEditKind_ = RebarSegmentEditKind.AdjustStart;
					string_2 = "Chỉnh chiều dài đoạn đầu; quy đổi sang hiệu chỉnh Dài đầu.";
				}
				else if (num6 == num5 && num4 < num5)
				{
					string_ = (o1jZ0kDfDbC.HasEndAnchor ? ("Neo cuối · " + text) : ("Cuối · " + text));
					rebarSegmentEditKind_ = RebarSegmentEditKind.AdjustEnd;
					string_2 = "Chỉnh chiều dài đoạn cuối; quy đổi sang hiệu chỉnh Dài cuối.";
				}
			}
			else
			{
				string_ = "Bẻ Z cuối";
				rebarSegmentEditKind_ = RebarSegmentEditKind.Bend;
				string_2 = "Chỉnh chiều dài Bẻ Z của thanh; áp dụng cho các đầu có bẻ.";
			}
			StairRebarSegmentEditItem stairRebarSegmentEditItem = new StairRebarSegmentEditItem(num6 + 1, string_, num7, rebarSegmentEditKind_, string_2);
			stairRebarSegmentEditItem.LengthCommitted = GQYHkXj5jch;
			stairRebarSegmentEditItem.aWfHtLvtX2B(o1jZ0kDfDbC.VdWHpP1Ony2(num6));
			stairRebarSegmentEditItem.OffsetHint = ((num8 <= 0.8) ? "Dịch đoạn vuông góc (mm): + = lên, − = xuống" : "Dịch đoạn ĐỨNG sang ngang (mm): + = sang phải, − = sang trái");
			StairRebarLine Nm0Z0YUP1Nv = o1jZ0kDfDbC;
			stairRebarSegmentEditItem.OffsetCommitted = (StairRebarSegmentEditItem seg, double mm) =>
			{
				Nm0Z0YUP1Nv.nP9HpRAP1oa(seg.Index - 1, mm);
				nnLHk0B58V0(Nm0Z0YUP1Nv);
			};
			LGSHYSL0PqQ.Add(stairRebarSegmentEditItem);
			num += num7;
		}
		goto IL_0495;
		IL_0495:
		SelectedRebarTotalMm = num;
	}

	private void GQYHkXj5jch(StairRebarSegmentEditItem stairRebarSegmentEditItem_0, double double_4, double double_5)
	{
		StairRebarLine stairRebarLine = eHGHYyJpyb6;
		if (stairRebarLine == null || stairRebarSegmentEditItem_0 == null || !stairRebarSegmentEditItem_0.IsEditable)
		{
			return;
		}
		if (!double.IsNaN(double_5) && !double.IsInfinity(double_5) && !(double_5 < 1.0))
		{
			StairRebarOverride stairRebarOverride2 = stairRebarLine.CTSHpQHFa2j();
			double num = double_5 - double_4;
			switch (stairRebarSegmentEditItem_0.EditKind)
			{
			default:
				return;
			case RebarSegmentEditKind.Bend:
				stairRebarOverride2.BendLength = double_5;
				break;
			case RebarSegmentEditKind.AdjustStart:
				stairRebarOverride2.LenAdjustStart += num;
				break;
			case RebarSegmentEditKind.AdjustEnd:
				stairRebarOverride2.LenAdjustEnd += num;
				break;
			}
			stairRebarLine.tcuHpwU3R1L(stairRebarOverride2);
			nnLHk0B58V0(stairRebarLine);
			UpdateCanvas();
		}
		else
		{
			stairRebarSegmentEditItem_0.SgdHtCbnboa(double_4);
		}
	}

	private void nnLHk0B58V0(StairRebarLine stairRebarLine_2)
	{
		if (stairRebarLine_2 != null)
		{
			if (!stairRebarLine_2.HasManualOverride)
			{
				e8LHYOnnA28.Remove(stairRebarLine_2.OverrideKey);
			}
			else
			{
				e8LHYOnnA28[stairRebarLine_2.OverrideKey] = stairRebarLine_2.CTSHpQHFa2j();
			}
		}
	}

	private void vJfHk2Fb70H()
	{
		foreach (StairRebarLine item in XrQHYrRx6mv)
		{
			if (e8LHYOnnA28.TryGetValue(item.OverrideKey, out var value))
			{
				item.tcuHpwU3R1L(value);
			}
		}
		if (!string.IsNullOrEmpty(TguHYqegvsa))
		{
			StairRebarLine stairRebarLine = XrQHYrRx6mv.FirstOrDefault((StairRebarLine stairRebarLine_2) => stairRebarLine_2.OverrideKey == TguHYqegvsa);
			TguHYqegvsa = null;
			if (stairRebarLine != null)
			{
				eHGHYyJpyb6 = stairRebarLine;
				OnPropertyChanged("SelectedRebar");
				OnPropertyChanged("HasSelectedRebar");
			}
		}
	}

	private double CMYHkfryMJF(int int_2, bool bool_17, int int_3)
	{
		string key = $"{int_2}_{((!bool_17) ? "Bot" : "Top")}_{int_3}";
		if (!e8LHYOnnA28.TryGetValue(key, out var value) || !value.NeoLength.HasValue)
		{
			return ((StairDetailingModel)mCeHYs6wqI3).NeoLength;
		}
		return value.NeoLength.Value;
	}

	public StairDetailingViewModel(UIDocument uidocument_1, StairDetailingModel stairDetailingModel_0, StairDetailingExternalEventHandler stairDetailingExternalEventHandler_1)
	{
		qLwHYnh7fFv = uidocument_1;
		T8FHYVx6KNK = uidocument_1.Document;
		mCeHYs6wqI3 = stairDetailingModel_0;
		SPaHYHSBBXc = stairDetailingExternalEventHandler_1;
		epaHku0ZB77();
		zIjHk52NvAD();
		PickFromSectionViewCommand = new BeamRelayCommand((object object_5) =>
		{
			((Window)D8rHYLackZe)?.Hide();
			SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
			{
				try
				{
					UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
					Document document = activeUIDocument.Document;
					View W8IZ2nIKnrH = activeUIDocument.ActiveView;
					if (W8IZ2nIKnrH.ViewType == ViewType.Section || W8IZ2nIKnrH.ViewType == ViewType.Elevation || W8IZ2nIKnrH.ViewType == ViewType.Detail)
					{
						using (Transaction transaction = new Transaction(document, "Set Work Plane for Picking"))
						{
							transaction.Start();
							Plane plane = Plane.CreateByNormalAndOrigin(W8IZ2nIKnrH.ViewDirection, W8IZ2nIKnrH.Origin);
							SketchPlane sketchPlane = SketchPlane.Create(document, plane);
							W8IZ2nIKnrH.SketchPlane = sketchPlane;
							transaction.Commit();
						}
						List<XYZ> DevZ2sT5C74 = new List<XYZ>();
						int num = 1;
						try
						{
							SelectionPromptBanner.Show("VẼ THÉP CẦU THANG - CHỌN ĐIỂM", "Click liên tiếp các điểm dọc theo ĐƯỜNG ĐÁY (THỚ DƯỚI) từ đầu đến cuối.", "Nhấn ESC để hoàn tất. CHÚ Ý: KHÔNG pick vòng quanh toàn bộ đường bao sàn.");
							while (true)
							{
								XYZ item = activeUIDocument.Selection.PickPoint($"Chọn điểm {num} trên đường đáy bản thang (Nhấn ESC để kết thúc)");
								DevZ2sT5C74.Add(item);
								num++;
							}
						}
						catch (Autodesk.Revit.Exceptions.OperationCanceledException)
						{
						}
						finally
						{
							SelectionPromptBanner.kgo9bEPQU1();
						}
						if (DevZ2sT5C74.Count < 2)
						{
							TaskDialog.Show("HT Structural", "Vui lòng chọn ít nhất 2 điểm để tạo bản thang.");
						}
						else
						{
							object d8rHYLackZe = D8rHYLackZe;
							if (d8rHYLackZe != null)
							{
								((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
								{
									NBSHAhORPKU(DevZ2sT5C74, W8IZ2nIKnrH);
								}));
							}
						}
					}
					else
					{
						TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				catch (Exception ex3)
				{
					TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorSelectPoint + ex3.Message);
				}
				finally
				{
					object d8rHYLackZe2 = D8rHYLackZe;
					if (d8rHYLackZe2 != null)
					{
						((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
						{
							((Window)D8rHYLackZe).Show();
							((Window)D8rHYLackZe).Activate();
						}));
					}
				}
			});
		});
		ClearSectionsCommand = new BeamRelayCommand((object object_5) =>
		{
			fT0HYjwjijg.Sections.Clear();
			iVKHY6L9qja.Clear();
			vkOHY0ESRKy.Clear();
			vncHYXneAt6.Clear();
			UpdateCanvas();
		});
		SwitchViewCommand = new BeamRelayCommand((object object_5) =>
		{
			if (SelectedView != null)
			{
				SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
				{
					try
					{
						UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
						if (activeUIDocument.Document.GetElement(SelectedView.Id) is View activeView)
						{
							activeUIDocument.ActiveView = activeView;
						}
					}
					catch (Exception ex)
					{
						TaskDialog.Show("HT Error", "Không thể chuyển view: " + ex.Message);
					}
				});
			}
		});
		CreateCommand = new BeamRelayCommand((object object_5) =>
		{
			SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
			{
				try
				{
					Document document = uiapplication_0.ActiveUIDocument.Document;
					if (Model.CurrentStair != null)
					{
						string text = F0IHokL13PQ();
						if (!string.IsNullOrEmpty(text))
						{
							TaskDialog.Show("HT Structural", text);
						}
						StairDetailingCommand.jVjURv1lcyw(document, this, Model.CurrentStair);
						object d8rHYLackZe = D8rHYLackZe;
						if (d8rHYLackZe != null)
						{
							((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
							{
								((Window)D8rHYLackZe).Close();
							}));
						}
					}
				}
				catch (Exception ex)
				{
					TaskDialog.Show("HT Error", "Lỗi khi tạo thép: " + ex.Message);
				}
			});
		});
		DeletePickedSectionCommand = new BeamRelayCommand((object object_5) =>
		{
			if (SelectedSection != null)
			{
				fT0HYjwjijg.Sections.Remove(SelectedSection);
				for (int i = 0; i < fT0HYjwjijg.Sections.Count; i++)
				{
					fT0HYjwjijg.Sections[i].Index = i;
				}
				eMnHkgSd3BH();
			}
		});
		DeleteRebarItemCommand = new BeamRelayCommand((object object_5) =>
		{
			if (object_5 is StairRebarSegmentItem item)
			{
				iVKHY6L9qja.Remove(item);
				UpdateCanvas();
			}
		});
		AutoScanViewCommand = new BeamRelayCommand((object object_5) =>
		{
			SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
			{
				try
				{
					UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
					Document W0vZ2Ly5sEe = activeUIDocument.Document;
					View P0qZ2C8qxPq = activeUIDocument.ActiveView;
					object d8rHYLackZe = D8rHYLackZe;
					if (d8rHYLackZe != null)
					{
						((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
						{
							((object)null).nV4URIOG2yN(W0vZ2Ly5sEe, this, P0qZ2C8qxPq);
						}));
					}
				}
				catch (Exception ex)
				{
					TaskDialog.Show("HT Error", "Lỗi khi quét tự động: " + ex.Message);
				}
			});
		});
		PickWidthCommand = new BeamRelayCommand((object object_5) =>
		{
			if (SelectedSection == null)
			{
				TaskDialog.Show("HT Structural", "Vui lòng chọn một section trong danh sách trước khi pick bề rộng.");
			}
			else
			{
				((Window)D8rHYLackZe)?.Hide();
				SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
				{
					try
					{
						UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
						StairInfo currentStair = Model.CurrentStair;
						if (currentStair != null)
						{
							StairDetailingCommand.oWLURrek2yl(activeUIDocument, currentStair.StairElement);
							Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Edge, "Chọn cạnh bề rộng vế thang");
							Edge edge = currentStair.StairElement.GetGeometryObjectFromReference(reference) as Edge;
							if (edge != null)
							{
								Curve curve = edge.AsCurve();
								XYZ TYOZ29XUHh6 = curve.GetEndPoint(0);
								XYZ lSKZ2xmgPRf = curve.GetEndPoint(1);
								double eiSZ2lfeIUL = TYOZ29XUHh6.DistanceTo(lSKZ2xmgPRf) * 304.8;
								XYZ nvRZ2MjpHbJ = (TYOZ29XUHh6 + lSKZ2xmgPRf) / 2.0;
								object d8rHYLackZe = D8rHYLackZe;
								if (d8rHYLackZe != null)
								{
									((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
									{
										SelectedSection.Width = eiSZ2lfeIUL;
										SelectedSection.WidthCenterPoint = nvRZ2MjpHbJ;
										SelectedSection.WidthEdgeStart = TYOZ29XUHh6;
										SelectedSection.WidthEdgeEnd = lSKZ2xmgPRf;
										eMnHkgSd3BH();
										TaskDialog.Show("HT Structural", $"Đã xác định bề rộng cho {SelectedSection.Name}: {eiSZ2lfeIUL:F0} mm");
									}));
								}
							}
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					catch (Exception ex2)
					{
						TaskDialog.Show("HT Error", "Lỗi khi pick: " + ex2.Message);
					}
					finally
					{
						object d8rHYLackZe2 = D8rHYLackZe;
						if (d8rHYLackZe2 != null)
						{
							((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
							{
								((Window)D8rHYLackZe).Show();
								((Window)D8rHYLackZe).Activate();
							}));
						}
					}
				});
			}
		});
		PickStairEdgesCommand = new BeamRelayCommand((object object_5) =>
		{
			((Window)D8rHYLackZe)?.Hide();
			SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
			{
				try
				{
					UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
					Document document = activeUIDocument.Document;
					View rS0Z2cPnYRP = activeUIDocument.ActiveView;
					StairInfo currentStair = Model.CurrentStair;
					if (currentStair != null)
					{
						if (rS0Z2cPnYRP.ViewType == ViewType.Section || rS0Z2cPnYRP.ViewType == ViewType.Elevation || rS0Z2cPnYRP.ViewType == ViewType.Detail)
						{
							using (Transaction transaction = new Transaction(document, "Set Work Plane for Point Picking"))
							{
								transaction.Start();
								Plane plane = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
								SketchPlane sketchPlane = SketchPlane.Create(document, plane);
								rS0Z2cPnYRP.SketchPlane = sketchPlane;
								transaction.Commit();
							}
							TaskDialog.Show("HT Structural", "Pick 4 điểm trên bản thang (lớp dưới) để xác định 3 đoạn:\n• Điểm 1: Góc trái chiếu nghỉ\n• Điểm 2: Góc phải chiếu nghỉ (= góc dưới đứng)\n• Điểm 3: Góc trên đứng (= góc dưới bản xiên)\n• Điểm 4: Góc trên bản xiên\n\nTool sẽ tự động quét hình học để tạo cả 2 lớp thép.");
							XYZ MtoZ2bM1Vrt = activeUIDocument.Selection.PickPoint("Pick điểm 1 - Góc trái chiếu nghỉ");
							XYZ Tt2Z2vhLLFP = activeUIDocument.Selection.PickPoint("Pick điểm 2 - Góc phải chiếu nghỉ");
							XYZ SMyZ2BPeZHo = activeUIDocument.Selection.PickPoint("Pick điểm 3 - Góc trên đứng");
							XYZ y0cZ2GK6APT = activeUIDocument.Selection.PickPoint("Pick điểm 4 - Góc trên bản xiên");
							List<Curve> list = new List<Curve>
							{
								Autodesk.Revit.DB.Line.CreateBound(MtoZ2bM1Vrt, Tt2Z2vhLLFP),
								Autodesk.Revit.DB.Line.CreateBound(Tt2Z2vhLLFP, SMyZ2BPeZHo),
								Autodesk.Revit.DB.Line.CreateBound(SMyZ2BPeZHo, y0cZ2GK6APT)
							};
							Plane IEsZ2Ja4KfT = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
							XYZ[] source = new XYZ[4] { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT };
							double Np9Z2PjgLyy = source.Min((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
							double JfdZ2RehF5O = source.Max((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
							List<Curve> list2 = uWdHkYM2x5m(currentStair.StairElement, IEsZ2Ja4KfT);
							List<Curve> LLtZ2D1NUir;
							if (list2 == null || list2.Count < 6)
							{
								StairInfo currentStair2 = Model.CurrentStair;
								double num = ((currentStair2 == null) ? 0.5 : (currentStair2.Thickness / 304.8));
								LLtZ2D1NUir = new List<Curve>();
								List<(XYZ, XYZ, XYZ)> list3 = new List<(XYZ, XYZ, XYZ)>();
								foreach (Curve item2 in list)
								{
									XYZ xYZ = (item2.GetEndPoint(1) - item2.GetEndPoint(0)).Normalize();
									XYZ xYZ2 = ((!(Math.Abs(xYZ.DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num) : (rS0Z2cPnYRP.UpDirection * num));
									list3.Add((item2.GetEndPoint(0) + xYZ2, item2.GetEndPoint(1) + xYZ2, xYZ));
								}
								for (int num2 = 0; num2 < list3.Count - 1; num2++)
								{
									(XYZ, XYZ, XYZ) tuple = list3[num2];
									(XYZ, XYZ, XYZ) tuple2 = list3[num2 + 1];
									XYZ xYZ3 = arUHF2N5NBJ(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
									if (xYZ3 != null)
									{
										list3[num2] = (tuple.Item1, xYZ3, tuple.Item3);
										list3[num2 + 1] = (xYZ3, tuple2.Item2, tuple2.Item3);
									}
								}
								for (int num3 = 0; num3 < list.Count; num3++)
								{
									LLtZ2D1NUir.Add(list[num3]);
									(XYZ, XYZ, XYZ) tuple3 = list3[num3];
									if (tuple3.Item1.DistanceTo(tuple3.Item2) > 0.01)
									{
										LLtZ2D1NUir.Add(Autodesk.Revit.DB.Line.CreateBound(tuple3.Item1, tuple3.Item2));
									}
								}
							}
							else
							{
								LLtZ2D1NUir = list2.Where((Curve c) =>
								{
									double num6 = (c.GetEndPoint(0).DotProduct(rS0Z2cPnYRP.RightDirection) + c.GetEndPoint(1).DotProduct(rS0Z2cPnYRP.RightDirection)) / 2.0;
									return !(num6 < Np9Z2PjgLyy - 0.5) && num6 <= JfdZ2RehF5O + 0.5;
								}).ToList();
								if (LLtZ2D1NUir.Count < 4)
								{
									LLtZ2D1NUir = new List<Curve>(list);
									StairInfo currentStair3 = Model.CurrentStair;
									double num4 = ((currentStair3 != null) ? (currentStair3.Thickness / 304.8) : 0.5);
									foreach (Curve item3 in list)
									{
										XYZ xYZ4 = ((!(Math.Abs((item3.GetEndPoint(1) - item3.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num4) : (rS0Z2cPnYRP.UpDirection * num4));
										Autodesk.Revit.DB.Line item = Autodesk.Revit.DB.Line.CreateBound(item3.GetEndPoint(0) + xYZ4, item3.GetEndPoint(1) + xYZ4);
										LLtZ2D1NUir.Add(item);
									}
								}
							}
							List<string> m4qZ2hiVdFd = new List<string>();
							foreach (Curve item4 in list)
							{
								double num5 = Math.Abs((item4.GetEndPoint(1) - item4.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection));
								if (num5 >= 0.1)
								{
									if (num5 <= 0.9)
									{
										m4qZ2hiVdFd.Add("Sloped");
									}
									else
									{
										m4qZ2hiVdFd.Add("Vertical");
									}
								}
								else
								{
									m4qZ2hiVdFd.Add("Landing");
								}
							}
							object d8rHYLackZe = D8rHYLackZe;
							if (d8rHYLackZe != null)
							{
								((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
								{
									StairSectionInfo stairSectionInfo = new StairSectionInfo
									{
										Index = GeometryInfo.Sections.Count,
										ViewName = rS0Z2cPnYRP.Name + " (3-Seg)",
										PickedStartPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (Np9Z2PjgLyy - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
										PickedEndPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (JfdZ2RehF5O - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
										ViewNormal = rS0Z2cPnYRP.ViewDirection,
										ViewRight = rS0Z2cPnYRP.RightDirection,
										ViewUp = rS0Z2cPnYRP.UpDirection,
										CuttingPlane = IEsZ2Ja4KfT,
										Profiles = LLtZ2D1NUir,
										PickedPoints = new List<XYZ> { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT }
									};
									GeometryInfo.Sections.Add(stairSectionInfo);
									SelectedSection = stairSectionInfo;
									eMnHkgSd3BH();
									string value = string.Join(" → ", m4qZ2hiVdFd);
									TaskDialog.Show("HT Structural", $"Đã thêm section 3 đoạn: {value}\nTổng số curves: {LLtZ2D1NUir.Count} (cả lớp trên và dưới)");
								}));
							}
						}
						else
						{
							TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex2.Message);
				}
				finally
				{
					object d8rHYLackZe2 = D8rHYLackZe;
					if (d8rHYLackZe2 != null)
					{
						((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
						{
							((Window)D8rHYLackZe).Show();
							((Window)D8rHYLackZe).Activate();
						}));
					}
				}
			});
		});
		((ObservableObject)mCeHYs6wqI3).PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "SideCover" || e.PropertyName == "NeoLength")
			{
				eMnHkgSd3BH();
			}
			else if (!(e.PropertyName == "CurrentStair"))
			{
				UpdateCanvas();
			}
			else
			{
				xMyHkSuYwno();
				UpdateCanvas();
			}
		};
		xMyHkSuYwno();
		if (fT0HYjwjijg.Sections.Any())
		{
			eMnHkgSd3BH();
		}
		DistSegmentsView = CollectionViewSource.GetDefaultView(DistributionSegments);
		DistSegmentsView.Filter = (object object_5) =>
		{
			if (SelectedSection == null)
			{
				return true;
			}
			return !(object_5 is StairRebarSegment stairRebarSegment2) || stairRebarSegment2.SectionIndex == SelectedSection.Index;
		};
		LonRebarView = CollectionViewSource.GetDefaultView(LongitudinalRebarList);
		LonRebarView.Filter = (object object_5) => SelectedSection == null || !(object_5 is StairRebarLine stairRebarLine) || stairRebarLine.SectionIndex == SelectedSection.Index;
		vHXHYgNAH2A = new BeamRelayCommand((object object_5) =>
		{
			eMnHkgSd3BH();
		});
		LhNHAQPXT9j();
		fgCHAOk3iV4();
		ResetSelectedRebarCommand = new BeamRelayCommand((object object_5) =>
		{
			StairRebarLine selectedRebar = SelectedRebar;
			if (selectedRebar != null)
			{
				selectedRebar.tcuHpwU3R1L(null);
				e8LHYOnnA28.Remove(selectedRebar.OverrideKey);
				UpdateCanvas();
			}
		});
		FlipSelectedBendCommand = new BeamRelayCommand((object object_5) =>
		{
			StairRebarLine selectedRebar = SelectedRebar;
			if (selectedRebar != null)
			{
				StairRebarOverride stairRebarOverride2 = selectedRebar.CTSHpQHFa2j();
				stairRebarOverride2.BendFlipStart = !stairRebarOverride2.BendFlipStart;
				stairRebarOverride2.BendFlipEnd = !stairRebarOverride2.BendFlipEnd;
				selectedRebar.tcuHpwU3R1L(stairRebarOverride2);
				nnLHk0B58V0(selectedRebar);
				UpdateCanvas();
			}
		});
		ApplyToGroupCommand = new BeamRelayCommand((object object_5) =>
		{
			StairRebarLine TbIZ26Hn8jA = SelectedRebar;
			if (TbIZ26Hn8jA != null)
			{
				StairRebarOverride mNMScOHt3Ve0XK8RmmRl_ = TbIZ26Hn8jA.CTSHpQHFa2j();
				foreach (StairRebarLine item5 in XrQHYrRx6mv.Where((StairRebarLine x) => x.SectionIndex == TbIZ26Hn8jA.SectionIndex && x.IsTop == TbIZ26Hn8jA.IsTop))
				{
					if (item5 != TbIZ26Hn8jA)
					{
						item5.tcuHpwU3R1L(mNMScOHt3Ve0XK8RmmRl_);
						nnLHk0B58V0(item5);
					}
				}
				UpdateCanvas();
			}
		});
		ResetViewCommand = new BeamRelayCommand((object object_5) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (D8rHYLackZe is StairDetailingWindow stairDetailingWindow2)
			{
				if (Is3DMode)
				{
					stairDetailingWindow2.Stair3DView?.rGSiFX2lXQY();
				}
				else
				{
					stairDetailingWindow2.epBsfLexmb1.Matrix = Matrix.Identity;
					xjMHFp85jJr = null;
				}
			}
		});
		ResetAllOverridesCommand = new BeamRelayCommand((object object_5) =>
		{
			e8LHYOnnA28.Clear();
			foreach (StairRebarLine item6 in XrQHYrRx6mv)
			{
				item6.tcuHpwU3R1L(null);
			}
			UpdateCanvas();
		});
	}

	private void WodHkIkf5hd()
	{
		foreach (StairSectionInfo section in fT0HYjwjijg.Sections)
		{
			section.PropertyChanged -= mfUHkyNYl81;
			section.PropertyChanged += mfUHkyNYl81;
		}
	}

	private void mfUHkyNYl81(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "HasSupportAnchor")
		{
			eMnHkgSd3BH();
		}
	}

	private void xMyHkSuYwno()
	{
		if (((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair != null)
		{
			((StairDetailingModel)mCeHYs6wqI3).CurrentStair.PropertyChanged -= ImfHkWdc68Y;
			((StairDetailingModel)mCeHYs6wqI3).CurrentStair.PropertyChanged += ImfHkWdc68Y;
		}
	}

	private void ImfHkWdc68Y(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsAnchorBendFlipped")
		{
			vJHHANGd4fA($"Property Changed: IsAnchorBendFlipped = {((StairDetailingModel)mCeHYs6wqI3).CurrentStair.IsAnchorBendFlipped}");
			eMnHkgSd3BH();
		}
		else if (e.PropertyName == "AnchorLength" || e.PropertyName == "AnchorBendLength" || e.PropertyName == "TreadBarDiameter" || e.PropertyName == "TreadBarCount")
		{
			UpdateCanvas();
		}
	}

	private void x6iHk8WD4qw()
	{
		if (SelectedSection == null)
		{
			return;
		}
		int index = SelectedSection.Index;
		fT0HYjwjijg.Sections.Remove(SelectedSection);
		for (int i = 0; i < fT0HYjwjijg.Sections.Count; i++)
		{
			fT0HYjwjijg.Sections[i].Index = i;
		}
		for (int num = vncHYXneAt6.Count - 1; num >= 0; num--)
		{
			StairRebarSegment stairRebarSegment2 = vncHYXneAt6[num];
			if (stairRebarSegment2.SectionIndex != index)
			{
				if (stairRebarSegment2.SectionIndex > index)
				{
					stairRebarSegment2.SectionIndex--;
				}
			}
			else
			{
				vncHYXneAt6.RemoveAt(num);
			}
		}
		eMnHkgSd3BH();
	}

	private void zIjHk52NvAD()
	{
		List<ElementId> list = (from uv in qLwHYnh7fFv.GetOpenUIViews()
			select uv.ViewId into elementId_1
			where T8FHYVx6KNK.GetElement(elementId_1) is ViewSheet
			select elementId_1).ToList();
		List<StairNamedElementItem> list2;
		if (list.Any() && ShowOnlyViewsOnSheet)
		{
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (ElementId item in list)
			{
				if (!(T8FHYVx6KNK.GetElement(item) is ViewSheet viewSheet))
				{
					continue;
				}
				foreach (ElementId allPlacedView in viewSheet.GetAllPlacedViews())
				{
					hashSet.Add(allPlacedView);
				}
			}
			list2 = (from v in hashSet.Select((ElementId elementId_1) => T8FHYVx6KNK.GetElement(elementId_1) as View).Where((View v) =>
				{
					if (v == null || v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.Section || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Detail;
				})
				orderby v.Name
				select new StairNamedElementItem
				{
					Name = v.Name,
					Id = v.Id
				}).ToList();
		}
		else
		{
			list2 = (from v in new FilteredElementCollector(T8FHYVx6KNK).OfClass(typeof(View)).Cast<View>().Where((View v) =>
				{
					if (v.IsTemplate)
					{
						return false;
					}
					return v.ViewType == ViewType.Section || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Detail;
				})
				orderby v.Name
				select new StairNamedElementItem
				{
					Name = v.Name,
					Id = v.Id
				}).ToList();
		}
		if (!string.IsNullOrWhiteSpace(ViewFilterText))
		{
			list2 = list2.Where((StairNamedElementItem stairNamedElementItem_1) => stairNamedElementItem_1.Name.ToLower().Contains(ViewFilterText.ToLower())).ToList();
		}
		AvailableViews.Clear();
		foreach (StairNamedElementItem item2 in list2)
		{
			AvailableViews.Add(item2);
		}
	}

	private void epaHku0ZB77()
	{
		List<RebarBarType> list = (from RebarBarType t in new FilteredElementCollector(T8FHYVx6KNK).OfClass(typeof(RebarBarType))
			orderby StairRebarUtils.uegntidW0Fn(t), t.Name
			select t).ToList();
		BarDiameters.Clear();
		foreach (RebarBarType item2 in list)
		{
			if (!BarDiameters.Contains(item2.Name))
			{
				BarDiameters.Add(item2.Name);
			}
		}
		if (!BarDiameters.Any())
		{
			string[] array = new string[12]
			{
				"D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25",
				"D28", "D32"
			};
			foreach (string item in array)
			{
				BarDiameters.Add(item);
			}
		}
		if (((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair == null)
		{
			return;
		}
		if (!BarDiameters.Contains(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.MainBarDiameter))
		{
			RebarBarType rebarBarType = StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.MainBarDiameter);
			if (rebarBarType == null || !BarDiameters.Contains(rebarBarType.Name))
			{
				if (BarDiameters.Any())
				{
					((StairDetailingModel)mCeHYs6wqI3).CurrentStair.MainBarDiameter = BarDiameters.FirstOrDefault((string b) => b.Contains("12")) ?? BarDiameters[0];
				}
			}
			else
			{
				((StairDetailingModel)mCeHYs6wqI3).CurrentStair.MainBarDiameter = rebarBarType.Name;
			}
		}
		if (!BarDiameters.Contains(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarDiameter))
		{
			RebarBarType rebarBarType2 = StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarDiameter);
			if (rebarBarType2 != null && BarDiameters.Contains(rebarBarType2.Name))
			{
				((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarDiameter = rebarBarType2.Name;
			}
			else if (BarDiameters.Any())
			{
				((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarDiameter = BarDiameters.FirstOrDefault((string b) => b.Contains("10") || b.Contains("8")) ?? BarDiameters[0];
			}
		}
		if (BarDiameters.Contains(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.TreadBarDiameter))
		{
			return;
		}
		RebarBarType rebarBarType3 = StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.TreadBarDiameter);
		if (rebarBarType3 == null || !BarDiameters.Contains(rebarBarType3.Name))
		{
			if (BarDiameters.Any())
			{
				((StairDetailingModel)mCeHYs6wqI3).CurrentStair.TreadBarDiameter = BarDiameters.FirstOrDefault((string b) => b.Contains("8")) ?? BarDiameters[0];
			}
		}
		else
		{
			((StairDetailingModel)mCeHYs6wqI3).CurrentStair.TreadBarDiameter = rebarBarType3.Name;
		}
	}

	public double VseHk1Q4aC4()
	{
		return StairRebarUtils.oZAnteLNVcf(StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair?.MainBarDiameter), 5.0 / 127.0);
	}

	public double T5yHk74OUQq()
	{
		return StairRebarUtils.oZAnteLNVcf(StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair?.DistBarDiameter), 25.0 / 762.0);
	}

	public void NtXHkORPFGs(Canvas canvas_0, Window window_0)
	{
		SJXHYUliBAr = canvas_0;
		D8rHYLackZe = window_0;
		brxHAqygZsm(canvas_0);
		UpdateCanvas();
	}

	public void znFHkqR8mou(XYZ xyz_0, XYZ xyz_1, View view_0)
	{
		if (xyz_0.DistanceTo(xyz_1) >= 0.01)
		{
			StairSectionInfo stairSectionInfo = new StairSectionInfo
			{
				Index = fT0HYjwjijg.Sections.Count,
				ViewName = view_0.Name,
				PickedStartPoint = xyz_0,
				PickedEndPoint = xyz_1,
				ViewNormal = view_0.ViewDirection,
				ViewRight = view_0.RightDirection,
				ViewUp = view_0.UpDirection,
				CuttingPlane = Plane.CreateByNormalAndOrigin(view_0.ViewDirection, xyz_0)
			};
			Element element = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair?.StairElement;
			if (element != null)
			{
				stairSectionInfo.Profiles = uWdHkYM2x5m(element, stairSectionInfo.CuttingPlane, xyz_0, xyz_1, view_0.RightDirection);
			}
			fT0HYjwjijg.Sections.Add(stairSectionInfo);
			SelectedSection = stairSectionInfo;
			eMnHkgSd3BH();
		}
	}

	public void UpdateCanvas()
	{
		if (SJXHYUliBAr != null && !gaNHYCk0fr6)
		{
			n50Hkr2JGBi();
			((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Clear();
			if (Is3DMode)
			{
				NgBHA8T8t6H();
			}
			if (fT0HYjwjijg.HasPickedSection)
			{
				pFtHkTHAmWc();
			}
		}
	}

	public void eMnHkgSd3BH()
	{
		gaNHYCk0fr6 = true;
		try
		{
			Mg8HAT3EfEf();
			bxnHkKSLFoI();
		}
		finally
		{
			gaNHYCk0fr6 = false;
		}
		UpdateCanvas();
	}

	internal bool iXtHka3wuJf(int int_2, bool bool_17, Curve curve_0)
	{
		return diYHA27aokA(int_2, bool_17, curve_0)?.IsEnabled ?? false;
	}

	private void bxnHkKSLFoI()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (StairRebarLine item2 in XrQHYrRx6mv)
		{
			if (item2.Curves == null || qofHFHLCHPq(item2.SectionIndex))
			{
				continue;
			}
			foreach (Curve curf in item2.Curves)
			{
				if (!(curf.Length < 125.0 / 381.0))
				{
					hashSet.Add(COhHA0vKVEl(item2.SectionIndex, voCHA6ZZHuF(item2.SectionIndex, curf), item2.IsTop));
				}
			}
		}
		for (int num = vncHYXneAt6.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(vncHYXneAt6[num].UniqueKey))
			{
				vncHYXneAt6.RemoveAt(num);
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(vncHYXneAt6.Select((StairRebarSegment s) => s.UniqueKey));
		foreach (StairRebarLine item3 in XrQHYrRx6mv)
		{
			if (item3.Curves == null || !item3.Curves.Any() || qofHFHLCHPq(item3.SectionIndex))
			{
				continue;
			}
			foreach (Curve curf2 in item3.Curves)
			{
				if (!(curf2.Length < 125.0 / 381.0))
				{
					string text = voCHA6ZZHuF(item3.SectionIndex, curf2);
					string item = COhHA0vKVEl(item3.SectionIndex, text, item3.IsTop);
					if (!hashSet2.Contains(item))
					{
						vncHYXneAt6.Add(new StairRebarSegment
						{
							SectionIndex = item3.SectionIndex,
							SegmentType = text,
							IsTop = item3.IsTop,
							ReferenceCurve = curf2,
							SectionName = item3.SectionName,
							OnChanged = UpdateCanvas
						});
						hashSet2.Add(item);
					}
				}
			}
		}
		m7KHAyfCTqC();
	}

	public void MIIHkEtF4E2()
	{
		XrQHYrRx6mv.Clear();
		foreach (StairRebarLine item in wxIHAeQU6GK())
		{
			XrQHYrRx6mv.Add(item);
		}
		OnPropertyChanged("LongitudinalRebarList");
	}

	public void vmGHk4asHQr()
	{
		fT0HYjwjijg.Clear();
		iVKHY6L9qja.Clear();
		vkOHY0ESRKy.Clear();
		UpdateCanvas();
	}

	private bool PWlHkocKOIC(XYZ xyz_0)
	{
		if (!s2SHYEVNEpt.Any() || !TKDHY451NsA.Any())
		{
			return false;
		}
		XYZ viewRight = fT0HYjwjijg.Sections[0].ViewRight;
		XYZ viewUp = fT0HYjwjijg.Sections[0].ViewUp;
		double double_ = xyz_0.DotProduct(viewRight);
		double num = xyz_0.DotProduct(viewUp);
		double num2 = G5UHkkTIsZD(s2SHYEVNEpt, double_, viewRight, viewUp);
		double num3 = G5UHkkTIsZD(TKDHY451NsA, double_, viewRight, viewUp);
		if (num > num2 + 0.001)
		{
			return false;
		}
		return num >= num3 - 0.001;
	}

	private double G5UHkkTIsZD(List<XYZ> list_3, double double_4, XYZ xyz_0, XYZ xyz_1)
	{
		if (list_3.Count >= 2)
		{
			if (double_4 > list_3[0].DotProduct(xyz_0))
			{
				if (double_4 < list_3.Last().DotProduct(xyz_0))
				{
					for (int i = 0; i < list_3.Count - 1; i++)
					{
						double num = list_3[i].DotProduct(xyz_0);
						double num2 = list_3[i + 1].DotProduct(xyz_0);
						if (!(double_4 < num) && double_4 <= num2)
						{
							double num3 = (double_4 - num) / (num2 - num);
							return list_3[i].DotProduct(xyz_1) * (1.0 - num3) + list_3[i + 1].DotProduct(xyz_1) * num3;
						}
					}
					return 0.0;
				}
				return list_3.Last().DotProduct(xyz_1);
			}
			return list_3[0].DotProduct(xyz_1);
		}
		return 0.0;
	}

	private XYZ lRrHkAK9dUH(XYZ xyz_0, XYZ xyz_1)
	{
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		double num = xyz_0.DistanceTo(xyz_1);
		XYZ result = xyz_0;
		for (double num2 = 0.0; num2 <= num; num2 += 0.01)
		{
			XYZ xYZ2 = xyz_0 + xYZ * num2;
			if (!PWlHkocKOIC(xYZ2))
			{
				break;
			}
			result = xYZ2;
		}
		return result;
	}

	private XYZ BM8HkFjIpmH(Autodesk.Revit.DB.Line line_0, Autodesk.Revit.DB.Line line_1)
	{
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ xYZ = line_0.GetEndPoint(1) - endPoint;
		XYZ endPoint2 = line_1.GetEndPoint(0);
		XYZ source = line_1.GetEndPoint(1) - endPoint2;
		XYZ xYZ2 = xYZ.CrossProduct(source);
		if (xYZ2.GetLength() >= 1E-06)
		{
			double num = (endPoint2 - endPoint).CrossProduct(source).DotProduct(xYZ2) / xYZ2.DotProduct(xYZ2);
			return endPoint + num * xYZ;
		}
		return null;
	}

	public List<Curve> uWdHkYM2x5m(Element element_0, Plane plane_0, XYZ xyz_0 = null, XYZ xyz_1 = null, XYZ xyz_2 = null)
	{
		List<Curve> list = new List<Curve>();
		List<Solid> list2 = O16HkpjTnAA(element_0);
		if (list2.Any())
		{
			bool flag = xyz_0 != null && xyz_1 != null && xyz_2 != null;
			double num = 0.0;
			double num2 = 0.0;
			if (flag)
			{
				num = Math.Min(xyz_0.DotProduct(xyz_2), xyz_1.DotProduct(xyz_2)) - 0.5;
				num2 = Math.Max(xyz_0.DotProduct(xyz_2), xyz_1.DotProduct(xyz_2)) + 0.5;
			}
			{
				foreach (Solid item in list2)
				{
					foreach (Face face in item.Faces)
					{
						if (!(face is PlanarFace planarFace) || !(Math.Abs(Math.Abs(planarFace.FaceNormal.DotProduct(plane_0.Normal)) - 1.0) < 0.001) || !(Math.Abs(planarFace.FaceNormal.DotProduct(planarFace.Origin - plane_0.Origin)) < 0.005))
						{
							List<XYZ> list3 = new List<XYZ>();
							foreach (CurveLoop edgesAsCurveLoop in face.GetEdgesAsCurveLoops())
							{
								foreach (Curve item2 in edgesAsCurveLoop)
								{
									double num3 = Math.Abs(plane_0.Normal.DotProduct(item2.GetEndPoint(0) - plane_0.Origin));
									double num4 = Math.Abs(plane_0.Normal.DotProduct(item2.GetEndPoint(1) - plane_0.Origin));
									if (num3 >= 0.005 || !(num4 < 0.005))
									{
										XYZ xYZ = r78HkdEQvgS(item2, plane_0);
										if (xYZ != null)
										{
											list3.Add(xYZ);
										}
									}
									else if (flag)
									{
										double num5 = item2.GetEndPoint(0).DotProduct(xyz_2);
										if (num5 > num && num5 < num2)
										{
											list.Add(item2);
										}
									}
									else
									{
										list.Add(item2);
									}
								}
							}
							if (list3.Count < 2)
							{
								continue;
							}
							XYZ QW5Z20AUiTq = ((plane_0.Normal.CrossProduct(XYZ.BasisZ).GetLength() >= 0.1) ? plane_0.Normal.CrossProduct(XYZ.BasisZ) : plane_0.Normal.CrossProduct(XYZ.BasisX));
							List<XYZ> list4 = (from p in list3.Distinct(new wFVXmfZ0r8UvDDuIuc3P(0.001))
								orderby p.DotProduct(QW5Z20AUiTq)
								select p).ToList();
							for (int num6 = 0; num6 < list4.Count - 1; num6 += 2)
							{
								if (!flag)
								{
									list.Add(Autodesk.Revit.DB.Line.CreateBound(list4[num6], list4[num6 + 1]));
									continue;
								}
								double num7 = ((list4[num6] + list4[num6 + 1]) / 2.0).DotProduct(xyz_2);
								if (num7 > num && num7 < num2)
								{
									list.Add(Autodesk.Revit.DB.Line.CreateBound(list4[num6], list4[num6 + 1]));
								}
							}
							continue;
						}
						foreach (CurveLoop edgesAsCurveLoop2 in planarFace.GetEdgesAsCurveLoops())
						{
							foreach (Curve item3 in edgesAsCurveLoop2)
							{
								if (flag)
								{
									double num8 = item3.GetEndPoint(0).DotProduct(xyz_2);
									double num9 = item3.GetEndPoint(1).DotProduct(xyz_2);
									if ((!(num8 <= num) && num8 < num2) || (num9 > num && num9 < num2))
									{
										list.Add(item3);
									}
								}
								else
								{
									list.Add(item3);
								}
							}
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private XYZ r78HkdEQvgS(Curve curve_0, Plane plane_0)
	{
		if (curve_0 is Autodesk.Revit.DB.Line line)
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ xYZ = line.GetEndPoint(1) - endPoint;
			double num = plane_0.Normal.DotProduct(xYZ);
			if (!(Math.Abs(num) >= 1E-06))
			{
				return null;
			}
			double num2 = plane_0.Normal.DotProduct(plane_0.Origin - endPoint) / num;
			if (!(num2 < -0.001) && num2 <= 1.001)
			{
				return endPoint + num2 * xYZ;
			}
		}
		return null;
	}

	private List<Solid> O16HkpjTnAA(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		Options options_ = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			ComputeReferences = true
		};
		if (element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2000120 && element_0 is Stairs stairs)
		{
			foreach (ElementId stairsRun in stairs.GetStairsRuns())
			{
				list.AddRange(dYmHktyB42U(stairsRun, options_));
			}
			foreach (ElementId stairsLanding in stairs.GetStairsLandings())
			{
				list.AddRange(dYmHktyB42U(stairsLanding, options_));
			}
			foreach (ElementId stairsSupport in stairs.GetStairsSupports())
			{
				list.AddRange(dYmHktyB42U(stairsSupport, options_));
			}
		}
		if (!list.Any())
		{
			list.AddRange(SlabGeometryHelper.V9KnF9ORWXd(element_0));
		}
		return list.Where((Solid s) =>
		{
			if (!(s != null))
			{
				return false;
			}
			return s.Volume > 1E-06 || s.Faces.Size > 0;
		}).ToList();
	}

	private List<Solid> dYmHktyB42U(ElementId elementId_1, Options options_0)
	{
		Element element = T8FHYVx6KNK.GetElement(elementId_1);
		if (element != null)
		{
			GeometryElement geometryElement_ = element.get_Geometry(options_0);
			return sNPHkz7CZAF(geometryElement_);
		}
		return new List<Solid>();
	}

	private List<Solid> sNPHkz7CZAF(GeometryElement geometryElement_0)
	{
		List<Solid> list = new List<Solid>();
		if (!(geometryElement_0 == null))
		{
			foreach (GeometryObject item in geometryElement_0)
			{
				if (!(item is Solid { Volume: >1E-09 } solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						list.AddRange(sNPHkz7CZAF(geometryInstance.GetInstanceGeometry()));
					}
				}
				else
				{
					list.Add(solid);
				}
			}
			return list;
		}
		return list;
	}

	private Point zIKHAV0CO9U(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		XYZ xYZ = xyz_0 - xyz_1;
		return new Point(xYZ.DotProduct(xyz_2), xYZ.DotProduct(xyz_3));
	}

	private void XeSHAncQVeS(List<(XYZ, XYZ, bool, bool, double)> list_3, double double_4, bool bool_17, XYZ xyz_0, XYZ xyz_1, List<(Point, Point)> list_4, double double_5, int int_2, ref int int_3, XYZ xyz_2, XYZ xyz_3)
	{
		if (list_3.Count < 2)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < list_3.Count; i++)
		{
			if (!(Math.Abs((list_3[i].Item2 - list_3[i].Item1).Normalize().DotProduct(xyz_1)) <= 0.8))
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return;
		}
		List<(XYZ, XYZ, bool, bool, double)> source = list_3.Take(num).ToList();
		(XYZ, XYZ, bool, bool, double) tuple = list_3[num];
		List<(XYZ, XYZ, bool, bool, double)> list = list_3.Skip(num + 1).ToList();
		if (source.Any())
		{
			double num2 = 125.0 / 762.0;
			XYZ xYZ = (tuple.Item2 - tuple.Item1).Normalize();
			XYZ item = tuple.Item2 - xYZ * num2;
			(XYZ, XYZ, bool, bool, double) item2 = (tuple.Item1, item, tuple.Item3, tuple.Item4, tuple.Item5);
			List<(XYZ, XYZ, bool, bool, double)> list2 = source.ToList();
			list2.Add(item2);
			List<XYZ> list3 = VaIHAsfhEhO(list2, double_4, bool_17, xyz_0, xyz_1, list_4, xyz_2, xyz_3);
			if (list3.Count >= 2)
			{
				XYZ xYZ2 = list3.Last();
				XYZ xYZ3 = xyz_0;
				if (list.Any())
				{
					XYZ item3 = list[0].Item1;
					XYZ item4 = list[0].Item2;
					xYZ3 = ((!(xYZ2.DistanceTo(item3) >= xYZ2.DistanceTo(item4))) ? (item4 - item3).Normalize() : (item3 - item4).Normalize());
				}
				XYZ item5 = xYZ2 + xYZ3 * double_5;
				list3.Add(item5);
				StairRebarSegmentItem stairRebarSegmentItem = G20HAD8JBbK(list3, bool_17, ref int_3);
				stairRebarSegmentItem.SectionIndex = int_2;
				iVKHY6L9qja.Add(stairRebarSegmentItem);
			}
		}
		if (!list.Any())
		{
			return;
		}
		double num3 = 125.0 / 762.0;
		XYZ xYZ4 = (tuple.Item2 - tuple.Item1).Normalize();
		XYZ item6 = tuple.Item1 - xYZ4 * num3;
		(XYZ, XYZ, bool, bool, double) item7 = (item6, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5);
		List<(XYZ, XYZ, bool, bool, double)> list4 = new List<(XYZ, XYZ, bool, bool, double)>();
		list4.Add(item7);
		list4.AddRange(list);
		List<XYZ> list5 = VaIHAsfhEhO(list4, double_4, bool_17, xyz_0, xyz_1, list_4, xyz_2, xyz_3);
		if (list5.Count >= 2)
		{
			XYZ xYZ5 = list5.First();
			XYZ xYZ6 = -xyz_0;
			if (source.Any())
			{
				XYZ item8 = source.Last().Item1;
				XYZ item9 = source.Last().Item2;
				xYZ6 = ((!(xYZ5.DistanceTo(item8) >= xYZ5.DistanceTo(item9))) ? (item9 - item8).Normalize() : (item8 - item9).Normalize());
			}
			XYZ item10 = xYZ5 + xYZ6 * double_5;
			list5.Insert(0, item10);
			StairRebarSegmentItem stairRebarSegmentItem2 = G20HAD8JBbK(list5, bool_17, ref int_3);
			stairRebarSegmentItem2.SectionIndex = int_2;
			iVKHY6L9qja.Add(stairRebarSegmentItem2);
		}
	}

	private List<XYZ> VaIHAsfhEhO(List<(XYZ, XYZ, bool, bool, double)> list_3, double double_4, bool bool_17, XYZ xyz_0, XYZ xyz_1, List<(Point, Point)> list_4, XYZ xyz_2, XYZ xyz_3)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		List<XYZ> list = new List<XYZ>();
		if (list_3.Any())
		{
			List<(XYZ, XYZ, XYZ)> list2 = new List<(XYZ, XYZ, XYZ)>();
			foreach (var item3 in list_3)
			{
				XYZ xYZ = (item3.Item2 - item3.Item1).Normalize();
				XYZ xYZ2 = (item3.Item1 + item3.Item2) / 2.0;
				Point val = new Point((xYZ2 - xyz_3).DotProduct(xyz_0), (xYZ2 - xyz_3).DotProduct(xyz_1));
				XYZ xYZ3 = xYZ.CrossProduct(xyz_2).Normalize();
				double num = xYZ3.DotProduct(xyz_0);
				double num2 = xYZ3.DotProduct(xyz_1);
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 >= 0.001))
				{
					num3 = 1.0;
				}
				double num4 = num / num3;
				double num5 = num2 / num3;
				double num6 = 0.0 - num4;
				double num7 = 0.0 - num5;
				double double_5 = 2.0;
				double num8 = icCHAH2USHS(val.X, val.Y, num4, num5, list_4, double_5);
				double num9 = icCHAH2USHS(val.X, val.Y, num6, num7, list_4, double_5);
				bool flag = num8 < num9;
				double num10 = ((!flag) ? num6 : num4);
				double num11 = ((!flag) ? num7 : num5);
				XYZ xYZ4 = (xyz_0 * num10 + xyz_1 * num11).Normalize() * double_4;
				XYZ item = item3.Item1 + xYZ4;
				XYZ item2 = item3.Item2 + xYZ4;
				list2.Add((item, item2, xYZ));
			}
			if (list2.Any())
			{
				list.Add(list2[0].Item1);
				for (int i = 0; i < list2.Count - 1; i++)
				{
					(XYZ, XYZ, XYZ) tuple = list2[i];
					(XYZ, XYZ, XYZ) tuple2 = list2[i + 1];
					XYZ xYZ5 = HnlHAUWyCGx(tuple.Item2, tuple.Item3, tuple2.Item1, tuple2.Item3);
					if (xYZ5 == null)
					{
						list.Add(tuple.Item2);
					}
					else
					{
						list.Add(xYZ5);
					}
				}
				list.Add(list2.Last().Item2);
				return list;
			}
			return list;
		}
		return list;
	}

	private double icCHAH2USHS(double double_4, double double_5, double double_6, double double_7, List<(Point, Point)> list_3, double double_8)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		double num = double.MaxValue;
		foreach (var item in list_3)
		{
			Point val = item.Item1;
			double x = val.X;
			val = item.Item1;
			double y = val.Y;
			val = item.Item2;
			double x2 = val.X;
			val = item.Item2;
			double y2 = val.Y;
			double num2 = double_4 + double_6;
			double num3 = double_5 + double_7;
			double num4 = (x - x2) * (double_5 - num3) - (y - y2) * (double_4 - num2);
			if (!(Math.Abs(num4) < 1E-06))
			{
				double num5 = ((x - double_4) * (double_5 - num3) - (y - double_5) * (double_4 - num2)) / num4;
				double num6 = (0.0 - ((x - x2) * (y - double_5) - (y - y2) * (x - double_4))) / num4;
				if (num5 >= 0.0 && num5 <= 1.0 && num6 > 0.001 && num6 < num)
				{
					num = num6;
				}
			}
		}
		return num;
	}

	private XYZ HnlHAUWyCGx(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		XYZ xYZ = xyz_1.CrossProduct(xyz_3);
		double length = xYZ.GetLength();
		if (length >= 1E-06)
		{
			double num = (xyz_2 - xyz_0).CrossProduct(xyz_3).DotProduct(xYZ) / (length * length);
			return xyz_0 + xyz_1 * num;
		}
		return null;
	}

	private List<(XYZ, XYZ, bool, bool, double)> yheHALFBmFX(List<(XYZ, XYZ, bool, bool, double)> list_3, XYZ xyz_0)
	{
		if (list_3.Count > 1)
		{
			List<(XYZ, XYZ, bool, bool, double)> list = new List<(XYZ, XYZ, bool, bool, double)>();
			List<(XYZ, XYZ, bool, bool, double)> list2 = new List<(XYZ, XYZ, bool, bool, double)>(list_3);
			(XYZ, XYZ, bool, bool, double) item = list2.OrderBy(((XYZ p1, XYZ p2, bool isTop, bool isLanding, double midX) c) => c.midX).First();
			list2.Remove(item);
			if (!(item.Item1.DotProduct(xyz_0) <= item.Item2.DotProduct(xyz_0)))
			{
				item = (item.Item2, item.Item1, item.Item3, item.Item4, item.Item5);
			}
			list.Add(item);
			while (list2.Any())
			{
				XYZ item2 = list.Last().Item2;
				(XYZ, XYZ, bool, bool, double) item3 = default;
				double num = double.MaxValue;
				bool flag = false;
				foreach (var item4 in list2)
				{
					double num2 = item4.Item1.DistanceTo(item2);
					double num3 = item4.Item2.DistanceTo(item2);
					if (!(num2 >= num))
					{
						item3 = item4;
						num = num2;
						flag = false;
					}
					if (num3 < num)
					{
						item3 = item4;
						num = num3;
						flag = true;
					}
				}
				if (item3.Item1 == null)
				{
					break;
				}
				list2.Remove(item3);
				if (flag)
				{
					item3 = (item3.Item2, item3.Item1, item3.Item3, item3.Item4, item3.Item5);
				}
				list.Add(item3);
			}
			return list;
		}
		return list_3;
	}

	private List<List<XYZ>> pmWHACtmwja(List<(XYZ, XYZ, bool, bool, double)> list_3, XYZ xyz_0)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		if (list_3.Any())
		{
			List<XYZ> list2 = new List<XYZ>();
			list2.Add(list_3[0].Item1);
			list2.Add(list_3[0].Item2);
			XYZ xYZ = (list_3[0].Item2 - list_3[0].Item1).Normalize();
			for (int i = 1; i < list_3.Count; i++)
			{
				(XYZ, XYZ, bool, bool, double) tuple = list_3[i];
				XYZ xYZ2 = (tuple.Item2 - tuple.Item1).Normalize();
				if (!(Math.Abs(xYZ.DotProduct(xYZ2)) >= 0.998))
				{
					if (list2.Count >= 2)
					{
						list.Add(list2.OrderBy((XYZ p) => p.DotProduct(xyz_0)).ToList());
					}
					list2 = new List<XYZ>();
				}
				if (list2.Count == 0)
				{
					list2.Add(tuple.Item1);
				}
				list2.Add(tuple.Item2);
				xYZ = xYZ2;
			}
			if (list2.Count >= 2)
			{
				list.Add(list2.OrderBy((XYZ p) => p.DotProduct(xyz_0)).ToList());
			}
			return list;
		}
		return list;
	}

	private void x4aHAijUxWN(List<XYZ> list_3, double double_4, double double_5, bool bool_17, List<Curve> list_4)
	{
		if (list_3.Count < 2)
		{
			return;
		}
		XYZ xYZ = fT0HYjwjijg.Sections[0].ViewUp ?? XYZ.BasisZ;
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item2 in list_3)
		{
			XYZ item = ((!bool_17) ? (item2 + xYZ * double_4) : (item2 - xYZ * double_4));
			list.Add(item);
		}
		if (list.Count < 2)
		{
			return;
		}
		List<Autodesk.Revit.DB.Line> list2 = new List<Autodesk.Revit.DB.Line>();
		for (int i = 0; i < list.Count - 1; i++)
		{
			XYZ xYZ2 = list[i];
			XYZ xYZ3 = list[i + 1];
			if (xYZ2.DistanceTo(xYZ3) >= 0.001)
			{
				list2.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ2, xYZ3));
			}
		}
		if (!list2.Any())
		{
			return;
		}
		double num = 5.0 / 127.0;
		List<Autodesk.Revit.DB.Line> list3 = new List<Autodesk.Revit.DB.Line>();
		for (int j = 0; j < list2.Count; j++)
		{
			Autodesk.Revit.DB.Line line = list2[j];
			if (j <= 0)
			{
				list3.Add(line);
				continue;
			}
			Autodesk.Revit.DB.Line line2 = list3.Last();
			XYZ xYZ4 = (line2.GetEndPoint(1) - line2.GetEndPoint(0)).Normalize();
			XYZ source = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
			if (!(xYZ4.DotProduct(source) < 0.95))
			{
				XYZ xYZ5 = BM8HkFjIpmH(line2, line);
				if (xYZ5 == null)
				{
					list3.Add(line);
					continue;
				}
				list3[list3.Count - 1] = Autodesk.Revit.DB.Line.CreateBound(line2.GetEndPoint(0), xYZ5);
				list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ5, line.GetEndPoint(1)));
				continue;
			}
			XYZ xYZ6 = BM8HkFjIpmH(line2, line);
			if (xYZ6 == null)
			{
				list3.Add(line);
				continue;
			}
			XYZ xYZ7 = xYZ6 + xYZ4 * num;
			list3[list3.Count - 1] = Autodesk.Revit.DB.Line.CreateBound(line2.GetEndPoint(0), xYZ7);
			XYZ xYZ8 = ((!bool_17) ? xYZ : (xYZ * -1.0));
			XYZ xYZ9 = xYZ7 + xYZ8 * double_5;
			if (!(xYZ7.DistanceTo(xYZ9) <= 0.01))
			{
				list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ7, xYZ9));
			}
			list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ6, line.GetEndPoint(1)));
		}
		foreach (Autodesk.Revit.DB.Line item3 in list3)
		{
			list_4.Add(item3);
		}
	}

	public List<StairRebarLine> wxIHAeQU6GK()
	{
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		List<StairRebarLine> list = new List<StairRebarLine>();
		if (fT0HYjwjijg.Sections.Any())
		{
			double num = ((StairDetailingModel)mCeHYs6wqI3).SideCover / 304.8;
			double num2 = ((StairDetailingModel)mCeHYs6wqI3).BottomCover / 304.8;
			double num3 = VseHk1Q4aC4();
			T5yHk74OUQq();
			int num4 = 0;
			{
				foreach (StairSectionInfo LhtZ25SwENN in fT0HYjwjijg.Sections)
				{
					num4++;
					if (!LhtZ25SwENN.Profiles.Any())
					{
						continue;
					}
					XYZ viewNormal = LhtZ25SwENN.ViewNormal ?? XYZ.BasisY;
					XYZ D4UZ2uHnawC = LhtZ25SwENN.ViewRight ?? XYZ.BasisX;
					XYZ aIFZ21Ibt0Y = LhtZ25SwENN.ViewUp ?? XYZ.BasisZ;
					double val = LhtZ25SwENN.PickedStartPoint.DotProduct(D4UZ2uHnawC);
					double val2 = LhtZ25SwENN.PickedEndPoint.DotProduct(D4UZ2uHnawC);
					double num5 = Math.Min(val, val2);
					double num6 = Math.Max(val, val2);
					List<Curve> list2 = new List<Curve>();
					foreach (Curve profile in LhtZ25SwENN.Profiles)
					{
						double val3 = profile.GetEndPoint(0).DotProduct(D4UZ2uHnawC);
						double val4 = profile.GetEndPoint(1).DotProduct(D4UZ2uHnawC);
						if (Math.Max(val3, val4) >= num5 - 0.01 && Math.Min(val3, val4) <= num6 + 0.01)
						{
							list2.Add(profile);
						}
					}
					if (!list2.Any())
					{
						continue;
					}
					List<(Point, Point)> list_ = list2.Select((Curve c) =>
					{
						//IL_0024: Unknown result type (might be due to invalid IL or missing references)
						//IL_004d: Unknown result type (might be due to invalid IL or missing references)
						//IL_0052: Unknown result type (might be due to invalid IL or missing references)
						//IL_0053: Unknown result type (might be due to invalid IL or missing references)
						Point item = zIKHAV0CO9U(c.GetEndPoint(0), LhtZ25SwENN.PickedStartPoint, D4UZ2uHnawC, aIFZ21Ibt0Y);
						Point item2 = zIKHAV0CO9U(c.GetEndPoint(1), LhtZ25SwENN.PickedStartPoint, D4UZ2uHnawC, aIFZ21Ibt0Y);
						return (item, item2);
					}).ToList();
					List<Curve> list3 = list2.Where((Curve c) =>
					{
						XYZ xYZ2 = (c.GetEndPoint(1) - c.GetEndPoint(0)).Normalize();
						return !(c.Length <= 0.05) && Math.Abs(xYZ2.DotProduct(aIFZ21Ibt0Y)) < 0.8;
					}).ToList();
					if (!list3.Any())
					{
						continue;
					}
					double num7 = list3.Average((Curve c) => c.Evaluate(0.5, normalized: true).DotProduct(aIFZ21Ibt0Y));
					foreach (Curve item3 in list3)
					{
						bool flag = item3.Evaluate(0.5, normalized: true).DotProduct(aIFZ21Ibt0Y) > num7;
						bool isLanding = Math.Abs((item3.GetEndPoint(1) - item3.GetEndPoint(0)).Normalize().DotProduct(aIFZ21Ibt0Y)) < 0.1;
						Point point_ = zIKHAV0CO9U(item3.GetEndPoint(0), LhtZ25SwENN.PickedStartPoint, D4UZ2uHnawC, aIFZ21Ibt0Y);
						Point point_2 = zIKHAV0CO9U(item3.GetEndPoint(1), LhtZ25SwENN.PickedStartPoint, D4UZ2uHnawC, aIFZ21Ibt0Y);
						var (num8, num9, _) = OetHkBkUaiE(point_, point_2, list_);
						if (num8 == 0.0 && num9 == 0.0)
						{
							continue;
						}
						XYZ xYZ = (D4UZ2uHnawC * num8 + aIFZ21Ibt0Y * num9).Normalize();
						double num10 = ((!flag) ? num2 : num) + 0.5 * num3;
						XYZ endPoint = item3.GetEndPoint(0);
						XYZ endPoint2 = item3.GetEndPoint(1);
						XYZ endpoint = endPoint + xYZ * num10;
						XYZ endpoint2 = endPoint2 + xYZ * num10;
						try
						{
							Autodesk.Revit.DB.Line line = Autodesk.Revit.DB.Line.CreateBound(endpoint, endpoint2);
							if (line != null && line.Length > 0.1)
							{
								list.Add(new StairRebarLine
								{
									Curves = new List<Curve> { line },
									IsTop = flag,
									IsLanding = isLanding,
									ViewNormal = viewNormal,
									ViewUp = LhtZ25SwENN.ViewUp,
									SectionIndex = num4,
									SectionWidth = LhtZ25SwENN.Width,
									SectionWidthCenter = LhtZ25SwENN.WidthCenterPoint,
									SectionName = LhtZ25SwENN.Name,
									IsEnabled = true
								});
							}
						}
						catch
						{
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private Autodesk.Revit.DB.Line O8RHAlfPVuH(Curve curve_0, double double_4, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		try
		{
			XYZ endPoint = curve_0.GetEndPoint(0);
			XYZ endPoint2 = curve_0.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize().CrossProduct(xyz_2);
			xYZ = ((!(xYZ.GetLength() >= 0.001)) ? xyz_1 : xYZ.Normalize());
			XYZ xYZ2 = curve_0.Evaluate(0.5, normalized: true);
			double num = (((xyz_0 - xYZ2).DotProduct(xYZ) <= 0.0) ? (0.0 - double_4) : double_4);
			XYZ xYZ3 = xYZ * num;
			XYZ endpoint = endPoint + xYZ3;
			XYZ endpoint2 = endPoint2 + xYZ3;
			return Autodesk.Revit.DB.Line.CreateBound(endpoint, endpoint2);
		}
		catch
		{
			return null;
		}
	}

	public List<XYZ> YDZHAM1LShn()
	{
		List<XYZ> list = new List<XYZ>();
		List<StairRebarLine> list2 = wxIHAeQU6GK();
		double num = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarSpacing / 304.8;
		foreach (StairRebarLine item2 in list2)
		{
			if (item2.Curves == null || !item2.Curves.Any())
			{
				continue;
			}
			foreach (Curve curf in item2.Curves)
			{
				double length = curf.Length;
				int num2 = Math.Max(1, (int)(length / num));
				for (int i = 0; i <= num2; i++)
				{
					double parameter = (double)i / (double)num2;
					XYZ item = curf.Evaluate(parameter, normalized: true);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<Curve> ztwHA9NDvQc(StairRebarSegmentItem stairRebarSegmentItem_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (stairRebarSegmentItem_0.BaseCurves.Any())
		{
			List<Curve> list = new List<Curve>();
			double double_ = CMYHkfryMJF(stairRebarSegmentItem_0.SectionIndex, stairRebarSegmentItem_0.Layer == "Trên", stairRebarSegmentItem_0.OrdinalInGroup) / 304.8;
			double double_2 = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.AnchorBendLength / 304.8;
			bool isAnchorBendFlipped = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.IsAnchorBendFlipped;
			double num = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.Thickness / 304.8;
			double num2 = ((StairDetailingModel)mCeHYs6wqI3).SideCover / 304.8;
			double num3 = ((StairDetailingModel)mCeHYs6wqI3).BottomCover / 304.8;
			double double_3 = num - num2 - num3;
			for (int i = 0; i < stairRebarSegmentItem_0.BaseCurves.Count; i++)
			{
				Curve curve = stairRebarSegmentItem_0.BaseCurves[i];
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ = (endPoint2 - endPoint).Normalize();
				XYZ xYZ2 = endPoint + xYZ * (stairRebarSegmentItem_0.LenAdjustStart / 304.8);
				XYZ xYZ3 = endPoint2 + xYZ * (stairRebarSegmentItem_0.LenAdjustEnd / 304.8);
				if (!(xYZ2.DistanceTo(xYZ3) <= 0.003))
				{
					list.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ2, xYZ3));
				}
			}
			return NNJHAjmZiZX(list, double_, double_2, isAnchorBendFlipped, double_3, stairRebarSegmentItem_0, xyz_0, xyz_1);
		}
		return new List<Curve>();
	}

	private Curve vyNHAxb9n5b(XYZ xyz_0, XYZ xyz_1)
	{
		if (xyz_0.DistanceTo(xyz_1) >= 0.003)
		{
			return Autodesk.Revit.DB.Line.CreateBound(xyz_0, xyz_1);
		}
		return null;
	}

	private XYZ pImHAm8ZUxS(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		XYZ xYZ = xyz_2 - xyz_0;
		XYZ xYZ2 = xyz_1.CrossProduct(xyz_3);
		if (xYZ2.GetLength() >= 1E-06)
		{
			double num = xYZ.CrossProduct(xyz_3).DotProduct(xYZ2) / xYZ2.DotProduct(xYZ2);
			return xyz_0 + xyz_1 * num;
		}
		return null;
	}

	private List<Curve> NNJHAjmZiZX(List<Curve> list_3, double double_4, double double_5, bool bool_17, double double_6, StairRebarSegmentItem stairRebarSegmentItem_0, XYZ xyz_0, XYZ xyz_1)
	{
		List<Curve> list = new List<Curve>(list_3);
		if (list.Any())
		{
			try
			{
				bool flag;
				if (flag = stairRebarSegmentItem_0.Layer == "Trên")
				{
					_ = -xyz_1;
				}
				XYZ xYZ = ((!flag) ? xyz_1 : (-xyz_1));
				if (bool_17)
				{
					xYZ = -xYZ;
				}
				double num = Math.Max(double_6, 125.0 / 762.0);
				if (stairRebarSegmentItem_0.HasStartAnchor)
				{
					XYZ endPoint = list[0].GetEndPoint(0);
					XYZ endPoint2 = list[0].GetEndPoint(1);
					XYZ xYZ2 = (endPoint2 - endPoint).Normalize();
					if (stairRebarSegmentItem_0.SegmentIndex != 1)
					{
						XYZ xYZ3 = endPoint - xYZ2 * double_4;
						if (!(double_5 <= 0.01))
						{
							XYZ xyz_2 = xYZ3 + xYZ * double_5;
							Curve curve = vyNHAxb9n5b(xyz_2, xYZ3);
							if (curve != null)
							{
								list.Insert(0, curve);
							}
						}
						Curve curve2 = vyNHAxb9n5b(xYZ3, endPoint2);
						if (curve2 != null)
						{
							if (double_5 <= 0.01)
							{
								list[0] = curve2;
							}
							else
							{
								list[1] = curve2;
							}
						}
					}
					else
					{
						XYZ xyz_3 = -xYZ2;
						XYZ xYZ4 = ((stairRebarSegmentItem_0.NeighborDirection != null && !stairRebarSegmentItem_0.NeighborDirection.IsZeroLength()) ? (-stairRebarSegmentItem_0.NeighborDirection) : (-xYZ2));
						double num2 = xYZ4.DotProduct(xyz_0);
						XYZ xYZ5 = ((0.0 - xYZ4.DotProduct(xyz_1)) * xyz_0 + num2 * xyz_1).Normalize();
						if (!(xYZ5.DotProduct(xyz_1) >= 0.0))
						{
							xYZ5 = -xYZ5;
						}
						XYZ xYZ6 = ((!flag) ? xYZ5 : (-xYZ5)) * num;
						XYZ xYZ7 = pImHAm8ZUxS(endPoint, xyz_3, endPoint + xYZ6, xYZ4);
						if (xYZ7 == null || endPoint.DistanceTo(xYZ7) > 3.0 * num)
						{
							xYZ7 = endPoint + xYZ6;
						}
						XYZ xyz_4 = xYZ7 + xYZ4 * double_4;
						Curve curve3 = vyNHAxb9n5b(xYZ7, endPoint2);
						if (curve3 != null)
						{
							list[0] = curve3;
						}
						Curve curve4 = vyNHAxb9n5b(xyz_4, xYZ7);
						if (curve4 != null)
						{
							list.Insert(0, curve4);
						}
					}
				}
				if (stairRebarSegmentItem_0.HasEndAnchor)
				{
					XYZ endPoint3 = list.Last().GetEndPoint(1);
					XYZ endPoint4 = list.Last().GetEndPoint(0);
					XYZ xYZ8 = (endPoint3 - endPoint4).Normalize();
					if (stairRebarSegmentItem_0.SegmentIndex != 999)
					{
						XYZ xYZ9 = endPoint3 + xYZ8 * double_4;
						Curve curve5 = vyNHAxb9n5b(endPoint4, xYZ9);
						if (curve5 != null)
						{
							list[list.Count - 1] = curve5;
						}
						if (double_5 > 0.01)
						{
							XYZ xyz_5 = xYZ9 + xYZ * double_5;
							Curve curve6 = vyNHAxb9n5b(xYZ9, xyz_5);
							if (curve6 != null)
							{
								list.Add(curve6);
							}
						}
					}
					else
					{
						XYZ xyz_6 = xYZ8;
						XYZ xYZ10 = ((stairRebarSegmentItem_0.NeighborDirection != null && !stairRebarSegmentItem_0.NeighborDirection.IsZeroLength()) ? stairRebarSegmentItem_0.NeighborDirection : xYZ8);
						double num3 = xYZ10.DotProduct(xyz_0);
						XYZ xYZ11 = ((0.0 - xYZ10.DotProduct(xyz_1)) * xyz_0 + num3 * xyz_1).Normalize();
						if (!(xYZ11.DotProduct(xyz_1) >= 0.0))
						{
							xYZ11 = -xYZ11;
						}
						XYZ xYZ12 = ((!flag) ? xYZ11 : (-xYZ11)) * num;
						XYZ xYZ13 = pImHAm8ZUxS(endPoint3, xyz_6, endPoint3 + xYZ12, xYZ10);
						if (xYZ13 == null || endPoint3.DistanceTo(xYZ13) > 3.0 * num)
						{
							xYZ13 = endPoint3 + xYZ12;
						}
						XYZ xyz_7 = xYZ13 + xYZ10 * double_4;
						Curve curve7 = vyNHAxb9n5b(endPoint4, xYZ13);
						if (curve7 != null)
						{
							list[list.Count - 1] = curve7;
						}
						Curve curve8 = vyNHAxb9n5b(xYZ13, xyz_7);
						if (curve8 != null)
						{
							list.Add(curve8);
						}
					}
				}
			}
			catch
			{
				return new List<Curve>(list_3);
			}
			return list;
		}
		return list;
	}

	private void vJHHANGd4fA(string string_4)
	{
		try
		{
			string directoryName = System.IO.Path.GetDirectoryName(bfXHYoKKajR);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			File.AppendAllText(bfXHYoKKajR, $"[{DateTime.Now:HH:mm:ss}] {string_4}\n");
		}
		catch
		{
		}
	}

	private string U5aHAcDVjwi(XYZ xyz_0)
	{
		if (xyz_0 != null)
		{
			return $"({xyz_0.X:F3},{xyz_0.Y:F3},{xyz_0.Z:F3})";
		}
		return "null";
	}

	private void Mg8HAT3EfEf()
	{
		//IL_061e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			File.WriteAllText(bfXHYoKKajR, $"=== GenerateRebarPaths Start: {DateTime.Now} ===\n");
		}
		catch
		{
		}
		WodHkIkf5hd();
		eHGHYyJpyb6 = null;
		OnPropertyChanged("SelectedRebar");
		OnPropertyChanged("HasSelectedRebar");
		XrQHYrRx6mv.Clear();
		vkOHY0ESRKy.Clear();
		s2SHYEVNEpt.Clear();
		TKDHY451NsA.Clear();
		if (fT0HYjwjijg.Sections.Any())
		{
			vJHHANGd4fA($"Total sections: {fT0HYjwjijg.Sections.Count}");
			foreach (StairSectionInfo section in fT0HYjwjijg.Sections)
			{
				vJHHANGd4fA($"  Section[{section.Index}]: ViewNormal={U5aHAcDVjwi(section.ViewNormal)}, ViewRight={U5aHAcDVjwi(section.ViewRight)}, ViewUp={U5aHAcDVjwi(section.ViewUp)}");
				vJHHANGd4fA("    PickedStart=" + U5aHAcDVjwi(section.PickedStartPoint) + ", PickedEnd=" + U5aHAcDVjwi(section.PickedEndPoint));
				vJHHANGd4fA($"    Profiles count: {section.Profiles?.Count ?? 0}");
			}
			double num = ((StairDetailingModel)mCeHYs6wqI3).TopCover / 304.8;
			double num2 = ((StairDetailingModel)mCeHYs6wqI3).BottomCover / 304.8;
			iVKHY6L9qja.Clear();
			int int_ = 1;
			foreach (StairSectionInfo section2 in fT0HYjwjijg.Sections)
			{
				StairSectionInfo L4tZ2acJIjb = section2;
				vJHHANGd4fA($"\n--- Processing Section[{L4tZ2acJIjb.Index}] ---");
				List<List<XYZ>> list = new List<List<XYZ>>();
				List<List<XYZ>> list2 = new List<List<XYZ>>();
				XYZ NCOZ2kGludK = L4tZ2acJIjb.ViewRight ?? XYZ.BasisX;
				XYZ e77Z2oC8eBF = L4tZ2acJIjb.ViewUp ?? XYZ.BasisZ;
				string viewName = L4tZ2acJIjb.ViewName;
				if (viewName == null || !viewName.Contains("(3-Seg)"))
				{
					List<(Curve, bool, double, double)> list3 = L4tZ2acJIjb.Profiles.Where((Curve c) => c.Length >= 0.05).Select((Curve c) =>
					{
						bool item3 = Math.Abs((c.GetEndPoint(1) - c.GetEndPoint(0)).Normalize().DotProduct(e77Z2oC8eBF)) >= 0.8;
						double item4 = (c.GetEndPoint(0).DotProduct(NCOZ2kGludK) + c.GetEndPoint(1).DotProduct(NCOZ2kGludK)) / 2.0;
						double item5 = Math.Abs(c.GetEndPoint(1).DotProduct(e77Z2oC8eBF) - c.GetEndPoint(0).DotProduct(e77Z2oC8eBF));
						return (c, item3, item4, item5);
					}).OrderBy(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.midX)
						.ToList();
					bool flag = false;
					if (list3.Count >= 3)
					{
						double jSZZfisIa9v = list3.Min(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.midX);
						double jv7ZflpflRq = list3.Max(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.midX);
						double aGTZfe8K4eb = 0.3;
						double T1rZfCbAsgK = ((StairDetailingModel)mCeHYs6wqI3).MinVerticalHeight / 304.8;
						flag = list3.Any(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.isVertical && x.zHeight >= T1rZfCbAsgK && x.midX > jSZZfisIa9v + aGTZfe8K4eb && x.midX < jv7ZflpflRq - aGTZfe8K4eb);
					}
					double vEZZfnk8bnM = ((StairDetailingModel)mCeHYs6wqI3).MinVerticalHeight / 304.8;
					List<Curve> list4 = ((!flag) ? list3.Where(((Curve curve, bool isVertical, double midX, double zHeight) x) => !x.isVertical).Select(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.curve).ToList() : list3.Where(((Curve curve, bool isVertical, double midX, double zHeight) x) => !x.isVertical || x.zHeight >= vEZZfnk8bnM).Select(((Curve curve, bool isVertical, double midX, double zHeight) x) => x.curve).ToList());
					if (!list4.Any())
					{
						continue;
					}
					double val = L4tZ2acJIjb.PickedStartPoint.DotProduct(NCOZ2kGludK);
					double val2 = L4tZ2acJIjb.PickedEndPoint.DotProduct(NCOZ2kGludK);
					double VEYZfsokmgy = Math.Min(val, val2);
					double KPlZfHO5EnH = Math.Max(val, val2);
					List<Curve> list5 = L4tZ2acJIjb.Profiles.Where((Curve c) =>
					{
						double val4 = c.GetEndPoint(0).DotProduct(NCOZ2kGludK);
						double val5 = c.GetEndPoint(1).DotProduct(NCOZ2kGludK);
						return !(Math.Max(val4, val5) < VEYZfsokmgy - 0.01) && Math.Min(val4, val5) <= KPlZfHO5EnH + 0.01;
					}).ToList();
					vJHHANGd4fA($"  Clipping: range=[{VEYZfsokmgy:F3}, {KPlZfHO5EnH:F3}], clippedForBoundary count: {list5.Count}");
					List<(Point, Point)> list6 = list5.Select((Curve c) =>
					{
						//IL_002e: Unknown result type (might be due to invalid IL or missing references)
						//IL_0061: Unknown result type (might be due to invalid IL or missing references)
						//IL_0066: Unknown result type (might be due to invalid IL or missing references)
						//IL_0067: Unknown result type (might be due to invalid IL or missing references)
						Point item3 = zIKHAV0CO9U(c.GetEndPoint(0), L4tZ2acJIjb.PickedStartPoint, NCOZ2kGludK, e77Z2oC8eBF);
						Point item4 = zIKHAV0CO9U(c.GetEndPoint(1), L4tZ2acJIjb.PickedStartPoint, NCOZ2kGludK, e77Z2oC8eBF);
						return (item3, item4);
					}).ToList();
					vJHHANGd4fA($"  boundarySegments count: {list6.Count}");
					List<(XYZ, XYZ, bool, bool, double)> list7 = new List<(XYZ, XYZ, bool, bool, double)>();
					int num3 = 0;
					int num4 = 0;
					foreach (Curve item6 in list4)
					{
						num3++;
						XYZ xYZ = item6.GetEndPoint(0);
						XYZ xYZ2 = item6.GetEndPoint(1);
						Point point_ = zIKHAV0CO9U(xYZ, L4tZ2acJIjb.PickedStartPoint, NCOZ2kGludK, e77Z2oC8eBF);
						Point point_2 = zIKHAV0CO9U(xYZ2, L4tZ2acJIjb.PickedStartPoint, NCOZ2kGludK, e77Z2oC8eBF);
						var (num5, num6, flag2) = OetHkBkUaiE(point_, point_2, list6);
						if (num5 != 0.0 || num6 != 0.0)
						{
							if (!(xYZ.DotProduct(NCOZ2kGludK) <= xYZ2.DotProduct(NCOZ2kGludK)))
							{
								XYZ xYZ3 = xYZ;
								xYZ = xYZ2;
								xYZ2 = xYZ3;
							}
							double num7 = Math.Abs((xYZ2 - xYZ).Normalize().DotProduct(e77Z2oC8eBF));
							bool item = num7 < 0.1;
							if ((num7 > 0.8) & flag)
							{
								flag2 = !flag2;
							}
							double item2 = (xYZ.DotProduct(NCOZ2kGludK) + xYZ2.DotProduct(NCOZ2kGludK)) / 2.0;
							list7.Add((xYZ, xYZ2, flag2, item, item2));
							if (flag2)
							{
								s2SHYEVNEpt.Add(xYZ);
								s2SHYEVNEpt.Add(xYZ2);
							}
							else
							{
								TKDHY451NsA.Add(xYZ);
								TKDHY451NsA.Add(xYZ2);
							}
						}
						else
						{
							num4++;
							vJHHANGd4fA($"    Curve[{num3}] SKIPPED: ray-cast returned (0,0). p1_2d=({point_.X:F3},{point_.Y:F3}), p2_2d=({point_2.X:F3},{point_2.Y:F3})");
						}
					}
					List<(XYZ, XYZ, bool, bool, double)> list8 = list7.Where(((XYZ p1, XYZ p2, bool isTop, bool isLanding, double midX) c) => c.isTop).ToList();
					List<(XYZ, XYZ, bool, bool, double)> list9 = list7.Where(((XYZ p1, XYZ p2, bool isTop, bool isLanding, double midX) c) => !c.isTop).ToList();
					vJHHANGd4fA($"  validCurves: {list4.Count}, skippedByRayCast: {num4}");
					vJHHANGd4fA($"  curveDataList: {list7.Count} (top={list8.Count}, bot={list9.Count})");
					List<(XYZ, XYZ, bool, bool, double)> list10 = yheHALFBmFX(list8, NCOZ2kGludK);
					List<(XYZ, XYZ, bool, bool, double)> list11 = yheHALFBmFX(list9, NCOZ2kGludK);
					vJHHANGd4fA($"  topChained: {list10.Count}, botChained: {list11.Count}");
					List<List<XYZ>> list12 = pmWHACtmwja(list10, NCOZ2kGludK);
					List<List<XYZ>> list13 = pmWHACtmwja(list11, NCOZ2kGludK);
					foreach (List<XYZ> item7 in list12)
					{
						list.Add(item7);
					}
					foreach (List<XYZ> item8 in list13)
					{
						list2.Add(item8);
					}
					int index = L4tZ2acJIjb.Index;
					if (list.Any())
					{
						C1UHAZ2JuG6(list, num, bool_17: true, NCOZ2kGludK, e77Z2oC8eBF, ref int_, index);
					}
					if (list2.Any())
					{
						C1UHAZ2JuG6(list2, num2, bool_17: false, NCOZ2kGludK, e77Z2oC8eBF, ref int_, index);
					}
					continue;
				}
				if (!L4tZ2acJIjb.IsZigzag)
				{
					StairInfo currentStair = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair;
					if (currentStair == null || !currentStair.IsZigzag)
					{
						if (L4tZ2acJIjb.PickedPoints == null || L4tZ2acJIjb.PickedPoints.Count < 2)
						{
							continue;
						}
						int index2 = L4tZ2acJIjb.Index;
						double num8 = (((StairDetailingModel)mCeHYs6wqI3).CurrentStair?.Thickness ?? 150.0) / 304.8;
						List<XYZ> list14 = new List<XYZ>(L4tZ2acJIjb.PickedPoints);
						List<Curve> list15 = new List<Curve>();
						for (int num9 = 0; num9 < list14.Count - 1; num9++)
						{
							if (!(list14[num9].DistanceTo(list14[num9 + 1]) <= 0.001))
							{
								list15.Add(Autodesk.Revit.DB.Line.CreateBound(list14[num9], list14[num9 + 1]));
							}
						}
						List<XYZ> list16 = new List<XYZ>();
						if (L4tZ2acJIjb.TopPointsOverride == null || L4tZ2acJIjb.TopPointsOverride.Count < 2)
						{
							List<Curve> list17 = vDhHAwdAhMP(list15, num8, NCOZ2kGludK, e77Z2oC8eBF);
							if (list17.Any())
							{
								list16.Add(list17[0].GetEndPoint(0));
								for (int num10 = 0; num10 < list17.Count; num10++)
								{
									list16.Add(list17[num10].GetEndPoint(1));
								}
							}
							else
							{
								foreach (XYZ item9 in list14)
								{
									list16.Add(item9 + e77Z2oC8eBF * num8);
								}
							}
						}
						else
						{
							list16.AddRange(L4tZ2acJIjb.TopPointsOverride);
						}
						TKDHY451NsA.Clear();
						foreach (XYZ item10 in list14)
						{
							TKDHY451NsA.Add(item10);
						}
						s2SHYEVNEpt.Clear();
						foreach (XYZ item11 in list16)
						{
							s2SHYEVNEpt.Add(item11);
						}
						List<XYZ> list18 = lRGHAPIcR5w(list14, num2, NCOZ2kGludK, e77Z2oC8eBF, bool_17: false);
						List<XYZ> list19 = lRGHAPIcR5w(list16, num, NCOZ2kGludK, e77Z2oC8eBF, bool_17: true);
						List<StairRebarSegmentItem> list20 = Wh6HARfYL9d(list19, bool_17: true, list18, num8, num, num2, NCOZ2kGludK, e77Z2oC8eBF, index2, ref int_);
						List<StairRebarSegmentItem> list21 = Wh6HARfYL9d(list18, bool_17: false, list19, num8, num, num2, NCOZ2kGludK, e77Z2oC8eBF, index2, ref int_);
						foreach (StairRebarSegmentItem item12 in list20)
						{
							iVKHY6L9qja.Add(item12);
						}
						foreach (StairRebarSegmentItem item13 in list21)
						{
							iVKHY6L9qja.Add(item13);
						}
						continue;
					}
				}
				_ = L4tZ2acJIjb.Index;
				int num11 = ((L4tZ2acJIjb.StepCount > 0) ? L4tZ2acJIjb.StepCount : 10);
				double num12 = ((L4tZ2acJIjb.StepTreadMm <= 0.0) ? (625.0 / 762.0) : (L4tZ2acJIjb.StepTreadMm / 304.8));
				double num13 = ((L4tZ2acJIjb.StepRiserMm <= 0.0) ? (425.0 / 762.0) : (L4tZ2acJIjb.StepRiserMm / 304.8));
				double num14 = L4tZ2acJIjb.BaseElevationMm / 304.8;
				double num15 = ((L4tZ2acJIjb.ZigzagThicknessMm <= 0.0) ? 100.0 : L4tZ2acJIjb.ZigzagThicknessMm) / 304.8;
				StairInfo currentStair2 = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair;
				double num16 = ((currentStair2 != null && currentStair2.Thickness > 0.0) ? ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.Thickness : 150.0) / 304.8;
				double num17 = num2;
				double val3 = (((StairDetailingModel)mCeHYs6wqI3).CurrentStair?.AnchorLength ?? 170.0) / 304.8;
				XYZ xYZ4 = L4tZ2acJIjb.FlightDirection ?? NCOZ2kGludK;
				XYZ NJoZ2FVc9xM = L4tZ2acJIjb.ViewUp ?? e77Z2oC8eBF;
				XYZ xYZ5 = L4tZ2acJIjb.FlightOrigin ?? L4tZ2acJIjb.PickedStartPoint;
				List<Curve> list22 = new List<Curve>();
				for (int num18 = 0; num18 < num11; num18++)
				{
					double num19 = (double)num18 * num12 + num17;
					double num20 = (double)(num18 + 1) * num12 + num15 - num17;
					double num21 = num14 + (double)(num18 + 1) * num13 - num15 + num17;
					double num22 = num14 + (double)(num18 + 1) * num13 - num17;
					if (!(num20 - num19 <= 0.02) && num22 - num21 > 0.02)
					{
						XYZ xYZ6 = xYZ5 + xYZ4 * num19 + NJoZ2FVc9xM * (num22 - num14);
						XYZ xYZ7 = xYZ5 + xYZ4 * num20 + NJoZ2FVc9xM * (num22 - num14);
						XYZ xYZ8 = xYZ5 + xYZ4 * num20 + NJoZ2FVc9xM * (num21 - num14);
						XYZ xYZ9 = xYZ5 + xYZ4 * num19 + NJoZ2FVc9xM * (num21 - num14);
						list22.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ6, xYZ7));
						list22.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ7, xYZ8));
						list22.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ8, xYZ9));
						list22.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ9, xYZ6));
					}
				}
				List<Curve> list23 = new List<Curve>();
				for (int num23 = 0; num23 < num11; num23++)
				{
					double num24 = (double)num23 * num12 + num17;
					double num25 = (double)num23 * num12 + num15 - num17;
					double num26 = num14 + (double)num23 * num13 - num15 + num17;
					double num27 = num14 + (double)(num23 + 1) * num13 - num17;
					if (!(num25 - num24 <= 0.02) && num27 - num26 > 0.02)
					{
						XYZ xYZ10 = xYZ5 + xYZ4 * num24 + NJoZ2FVc9xM * (num26 - num14);
						XYZ xYZ11 = xYZ5 + xYZ4 * num24 + NJoZ2FVc9xM * (num27 - num14);
						XYZ xYZ12 = xYZ5 + xYZ4 * num25 + NJoZ2FVc9xM * (num27 - num14);
						XYZ xYZ13 = xYZ5 + xYZ4 * num25 + NJoZ2FVc9xM * (num26 - num14);
						list23.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ10, xYZ11));
						list23.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ11, xYZ12));
						list23.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ12, xYZ13));
						list23.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ13, xYZ10));
					}
				}
				List<Curve> list24 = new List<Curve>();
				List<Curve> list25 = new List<Curve>();
				double num28 = num14 + (double)(num11 + 1) * num13 - num17;
				double num29 = num14 + (double)(num11 + 1) * num13 - num16 + num17;
				if (L4tZ2acJIjb.IsLastFlight)
				{
					double num30 = Math.Min(val3, 1.1482939632545932);
					double num31 = (double)num11 * num12 - num17;
					double num32 = (double)num11 * num12 + num30;
					XYZ endpoint = xYZ5 + xYZ4 * num31 + NJoZ2FVc9xM * (num28 - num14);
					XYZ xYZ14 = xYZ5 + xYZ4 * num32 + NJoZ2FVc9xM * (num28 - num14);
					XYZ endpoint2 = xYZ14 - NJoZ2FVc9xM * Math.Min(val3, 625.0 / 762.0);
					list24.Add(Autodesk.Revit.DB.Line.CreateBound(endpoint, xYZ14));
					list24.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ14, endpoint2));
					XYZ endpoint3 = xYZ5 + xYZ4 * num31 + NJoZ2FVc9xM * (num29 - num14);
					XYZ xYZ15 = xYZ5 + xYZ4 * num32 + NJoZ2FVc9xM * (num29 - num14);
					XYZ endpoint4 = xYZ15 + NJoZ2FVc9xM * Math.Min(val3, 0.49212598425196846);
					list25.Add(Autodesk.Revit.DB.Line.CreateBound(endpoint3, xYZ15));
					list25.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ15, endpoint4));
				}
				else
				{
					double num33 = ((!(L4tZ2acJIjb.LandingDepthMm <= 0.0)) ? L4tZ2acJIjb.LandingDepthMm : 1200.0) / 304.8;
					double num34 = (double)num11 * num12 - num17;
					double num35 = (double)num11 * num12 + num33 - num17;
					XYZ endpoint5 = xYZ5 + xYZ4 * num34 + NJoZ2FVc9xM * (num28 - num14);
					XYZ xYZ16 = xYZ5 + xYZ4 * num35 + NJoZ2FVc9xM * (num28 - num14);
					XYZ endpoint6 = xYZ16 - NJoZ2FVc9xM * Math.Min(val3, num16 - 2.0 * num17);
					list24.Add(Autodesk.Revit.DB.Line.CreateBound(endpoint5, xYZ16));
					list24.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ16, endpoint6));
					XYZ endpoint7 = xYZ5 + xYZ4 * num34 + NJoZ2FVc9xM * (num29 - num14);
					XYZ xYZ17 = xYZ5 + xYZ4 * num35 + NJoZ2FVc9xM * (num29 - num14);
					XYZ endpoint8 = xYZ17 + NJoZ2FVc9xM * Math.Min(val3, num16 - 2.0 * num17);
					list25.Add(Autodesk.Revit.DB.Line.CreateBound(endpoint7, xYZ17));
					list25.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ17, endpoint8));
				}
				if (list22.Any())
				{
					XrQHYrRx6mv.Add(x89Z2gGtMXZ(list22, isTop: true, isLanding: false, "Đai mặt bậc (Tread Stirrups)", 1));
				}
				if (list23.Any())
				{
					XrQHYrRx6mv.Add(x89Z2gGtMXZ(list23, isTop: false, isLanding: false, "Đai cổ bậc (Riser Stirrups)", 2));
				}
				if (list24.Any() && !L4tZ2acJIjb.IsLastFlight)
				{
					XrQHYrRx6mv.Add(x89Z2gGtMXZ(list24, isTop: true, isLanding: true, L4tZ2acJIjb.IsLastFlight ? "Neo đỉnh dầm - Trên" : "Chiếu nghỉ - Trên", 3));
				}
				if (list25.Any() && !L4tZ2acJIjb.IsLastFlight)
				{
					XrQHYrRx6mv.Add(x89Z2gGtMXZ(list25, isTop: false, isLanding: true, L4tZ2acJIjb.IsLastFlight ? "Neo đỉnh dầm - Dưới" : "Chiếu nghỉ - Dưới", 4));
				}
				StairRebarLine x89Z2gGtMXZ(List<Curve> curves, bool isTop, bool isLanding, string name, int ordinal)
				{
					StairRebarLine vT6Z2pw8SkU = new StairRebarLine
					{
						Curves = curves,
						IsTop = isTop,
						IsLanding = isLanding,
						CustomName = name,
						ViewNormal = L4tZ2acJIjb.ViewNormal,
						ViewUp = NJoZ2FVc9xM,
						SectionIndex = L4tZ2acJIjb.Index,
						OrdinalInGroup = ordinal,
						SectionWidth = L4tZ2acJIjb.Width,
						SectionWidthCenter = L4tZ2acJIjb.WidthCenterPoint,
						WidthEdgeStart = L4tZ2acJIjb.WidthEdgeStart,
						WidthEdgeEnd = L4tZ2acJIjb.WidthEdgeEnd,
						HasStartAnchor = false,
						HasEndAnchor = false,
						IsEnabled = true
					};
					vT6Z2pw8SkU.OnChanged = () =>
					{
						nnLHk0B58V0(vT6Z2pw8SkU);
						UpdateCanvas();
					};
					vT6Z2pw8SkU.OnGeometryChanged = () =>
					{
						nnLHk0B58V0(vT6Z2pw8SkU);
						TguHYqegvsa = vT6Z2pw8SkU.OverrideKey;
						eMnHkgSd3BH();
					};
					return vT6Z2pw8SkU;
				}
			}
			vJHHANGd4fA("\n=== Creating StairRebarData from _rebarItems ===");
			vJHHANGd4fA($"Total _rebarItems: {iVKHY6L9qja.Count}");
			XYZ xYZ18 = (fT0HYjwjijg.Sections.Any() ? fT0HYjwjijg.Sections[0].ViewRight : XYZ.BasisX);
			XYZ xYZ19 = (fT0HYjwjijg.Sections.Any() ? fT0HYjwjijg.Sections[0].ViewUp : XYZ.BasisZ);
			int num36 = 0;
			int num37 = 0;
			foreach (StairRebarSegmentItem FsOZfx35DRJ in iVKHY6L9qja)
			{
				num36++;
				StairSectionInfo? stairSectionInfo = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == FsOZfx35DRJ.SectionIndex);
				object obj2;
				if (stairSectionInfo == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = stairSectionInfo.ViewRight;
					if (obj2 != null)
					{
						goto IL_1acf;
					}
				}
				obj2 = xYZ18;
				goto IL_1acf;
				IL_1adc:
				object obj3;
				XYZ xyz_ = (XYZ)obj3;
				XYZ xyz_2;
				List<Curve> list26 = ztwHA9NDvQc(FsOZfx35DRJ, xyz_2, xyz_);
				if (list26.Any())
				{
					XYZ dDIZfTCsxEm = list26[0].Evaluate(0.5, normalized: true);
					List<StairSectionInfo> source = fT0HYjwjijg.Sections.Where((StairSectionInfo s) => s.HasPickedWidth).ToList();
					StairSectionInfo stairSectionInfo2 = (source.Any() ? source.OrderBy((StairSectionInfo s) => (s.WidthCenterPoint == null) ? double.MaxValue : dDIZfTCsxEm.DistanceTo(s.WidthCenterPoint)).First() : fT0HYjwjijg.Sections.FirstOrDefault());
					if (stairSectionInfo2 != null)
					{
						StairSectionInfo stairSectionInfo3 = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == FsOZfx35DRJ.SectionIndex) ?? stairSectionInfo2;
						StairSectionInfo stairSectionInfo4 = ((!stairSectionInfo3.HasPickedWidth) ? stairSectionInfo2 : stairSectionInfo3);
						StairRebarLine KnTZf3syPcv = new StairRebarLine
						{
							Curves = list26,
							IsTop = (FsOZfx35DRJ.Layer == "Trên"),
							IsLanding = (Math.Abs((list26[0].GetEndPoint(1) - list26[0].GetEndPoint(0)).Normalize().DotProduct(XYZ.BasisZ)) < 0.1),
							ViewNormal = stairSectionInfo3.ViewNormal,
							ViewUp = stairSectionInfo3.ViewUp,
							SectionIndex = FsOZfx35DRJ.SectionIndex,
							OrdinalInGroup = FsOZfx35DRJ.OrdinalInGroup,
							SectionWidth = stairSectionInfo4.Width,
							SectionWidthCenter = stairSectionInfo4.WidthCenterPoint,
							WidthEdgeStart = stairSectionInfo4.WidthEdgeStart,
							WidthEdgeEnd = stairSectionInfo4.WidthEdgeEnd,
							StartSupportAnchorLengthMm = stairSectionInfo3.StartSupportAnchorLengthMm,
							EndSupportAnchorLengthMm = stairSectionInfo3.EndSupportAnchorLengthMm,
							StartAnchorVerticalDownOnly = stairSectionInfo3.StartAnchorVerticalDownOnly,
							EndAnchorForceDown = stairSectionInfo3.EndAnchorForceDown,
							IsEnabled = true
						};
						KnTZf3syPcv.OnChanged = () =>
						{
							nnLHk0B58V0(KnTZf3syPcv);
							UpdateCanvas();
						};
						KnTZf3syPcv.OnGeometryChanged = () =>
						{
							nnLHk0B58V0(KnTZf3syPcv);
							TguHYqegvsa = KnTZf3syPcv.OverrideKey;
							eMnHkgSd3BH();
						};
						XrQHYrRx6mv.Add(KnTZf3syPcv);
						vJHHANGd4fA($"  Item[{num36}] ADDED: SectionIndex={FsOZfx35DRJ.SectionIndex}, curves={list26.Count}, isTop={KnTZf3syPcv.IsTop}");
					}
				}
				else
				{
					num37++;
					vJHHANGd4fA($"  Item[{num36}] SKIPPED: no curves. SectionIndex={FsOZfx35DRJ.SectionIndex}");
				}
				continue;
				IL_1acf:
				xyz_2 = (XYZ)obj2;
				if (stairSectionInfo == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = stairSectionInfo.ViewUp;
					if (obj3 != null)
					{
						goto IL_1adc;
					}
				}
				obj3 = xYZ19;
				goto IL_1adc;
			}
			foreach (var WftZfRCXKeA in (from r in XrQHYrRx6mv
				group r by new { r.SectionIndex, r.IsTop }).ToList())
			{
				List<StairRebarLine> list27 = WftZfRCXKeA.ToList();
				if (!list27.Any())
				{
					continue;
				}
				StairSectionInfo stairSectionInfo5 = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == WftZfRCXKeA.Key.SectionIndex);
				int num38;
				int num39;
				if (stairSectionInfo5 != null && !stairSectionInfo5.HasSupportAnchor)
				{
					num38 = 0;
				}
				else
				{
					num38 = ((!vqfHFUI1GP7(stairSectionInfo5)) ? 1 : 0);
					if (num38 != 0)
					{
						num39 = ((stairSectionInfo5?.HasStartSupportAnchor ?? true) ? 1 : 0);
						goto IL_1f08;
					}
				}
				num39 = 0;
				goto IL_1f08;
				IL_1f08:
				bool flag3 = (byte)num39 != 0;
				bool flag4 = num38 != 0 && (stairSectionInfo5?.HasEndSupportAnchor ?? true);
				for (int num40 = 0; num40 < list27.Count; num40++)
				{
					list27[num40].HasStartAnchor = (num40 == 0) & flag3;
					list27[num40].HasEndAnchor = (num40 == list27.Count - 1) & flag4;
				}
			}
			vJfHk2Fb70H();
			OVVHFn6Bsa5();
			vJHHANGd4fA("\n=== Summary ===");
			vJHHANGd4fA($"_rebarItems total: {iVKHY6L9qja.Count}, skippedNoCurves: {num37}");
			vJHHANGd4fA($"_longitudinalRebarList final count: {XrQHYrRx6mv.Count}");
			int fBMZfDaMicm;
			for (fBMZfDaMicm = 0; fBMZfDaMicm < fT0HYjwjijg.Sections.Count; fBMZfDaMicm++)
			{
				int value = Enumerable.Count(XrQHYrRx6mv, (StairRebarLine r) => r.SectionIndex == fBMZfDaMicm);
				vJHHANGd4fA($"  Section[{fBMZfDaMicm}] rebars: {value}");
			}
			double double_ = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarSpacing / 304.8;
			double double_2 = VseHk1Q4aC4();
			{
				foreach (StairRebarLine item14 in XrQHYrRx6mv)
				{
					XYZ xyz_3 = item14.ViewUp ?? XYZ.BasisZ;
					XYZ xyz_4 = item14.ViewNormal ?? XYZ.BasisY;
					ahlHA3HWcwk(item14.Curves, double_, vkOHY0ESRKy, item14.IsTop, xyz_3, xyz_4, double_2);
				}
				return;
			}
		}
		vJHHANGd4fA("No sections found. Exiting.");
	}

	private void ahlHA3HWcwk(List<Curve> list_3, double double_4, List<XYZ> list_4, bool bool_17, XYZ xyz_0, XYZ xyz_1, double double_5)
	{
		double xDpZfv9vZJU = 1.6404199475065615;
		List<Curve> list = list_3.Where((Curve c) => c.Length >= xDpZfv9vZJU).ToList();
		XYZ xYZ = xyz_0.CrossProduct(xyz_1).Normalize();
		foreach (Curve item in list)
		{
			XYZ xYZ2 = (item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize();
			double num = xYZ2.DotProduct(xYZ);
			double num2 = xYZ2.DotProduct(xyz_0);
			XYZ xYZ3 = ((0.0 - num2) * xYZ + num * xyz_0).Normalize();
			if (!(xYZ3.DotProduct(xyz_0) >= 0.0))
			{
				xYZ3 = -xYZ3;
			}
			XYZ xYZ4 = ((Math.Abs(num2) > 0.8) ? (((!bool_17) ? xYZ : (-xYZ)) * double_5) : (((!bool_17) ? xYZ3 : (-xYZ3)) * double_5));
			double length = item.Length;
			int num3 = Math.Max(1, (int)(length / double_4));
			for (int num4 = 0; num4 <= num3; num4++)
			{
				list_4.Add(item.Evaluate((double)num4 / (double)num3, normalized: true) + xYZ4);
			}
		}
	}

	private void C1UHAZ2JuG6(List<List<XYZ>> list_3, double double_4, bool bool_17, XYZ xyz_0, XYZ xyz_1, ref int int_2, int int_3 = 0)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		foreach (List<XYZ> item in list_3)
		{
			if (item.Count >= 2)
			{
				list.Add(jT1HAboPlx4(item, double_4, xyz_0, xyz_1, bool_17));
			}
		}
		if (!list.Any())
		{
			return;
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			List<XYZ> list2 = list[i];
			List<XYZ> list3 = list[i + 1];
			XYZ xYZ = list2[list2.Count - 2];
			XYZ xYZ2 = list2.Last();
			XYZ xYZ3 = list3[0];
			XYZ xYZ4 = list3[1];
			XYZ xYZ5 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ6 = (xYZ4 - xYZ3).Normalize();
			if (xYZ5.DistanceTo(xYZ6) >= 0.001)
			{
				XYZ xYZ7 = pImHAm8ZUxS(xYZ, xYZ5, xYZ3, xYZ6);
				if (xYZ7 != null && xYZ7.DistanceTo(xYZ2) < 2.0)
				{
					list2[list2.Count - 1] = xYZ7;
					list3[0] = xYZ7;
				}
			}
		}
		List<XYZ> list4 = new List<XYZ>();
		bool flag = false;
		XYZ neighborDirection = null;
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			List<XYZ> list5 = list[j];
			if (list4.Any())
			{
				XYZ xYZ8 = list4[list4.Count - 2];
				XYZ xYZ9 = list4.Last();
				XYZ xYZ10 = list5[1];
				XYZ xYZ11 = (xYZ9 - xYZ8).Normalize();
				XYZ xYZ12 = (xYZ10 - list5[0]).Normalize();
				double num2 = xYZ11.DotProduct(xyz_0) * xYZ12.DotProduct(xyz_1) - xYZ11.DotProduct(xyz_1) * xYZ12.DotProduct(xyz_0);
				if (bool_17 ? (num2 > 0.05) : (num2 < -0.05))
				{
					StairRebarSegmentItem stairRebarSegmentItem = G20HAD8JBbK(list4, bool_17, ref int_2);
					stairRebarSegmentItem.SectionIndex = int_3;
					stairRebarSegmentItem.OrdinalInGroup = num++;
					stairRebarSegmentItem.SegmentIndex = 999;
					stairRebarSegmentItem.HasStartAnchor = flag;
					stairRebarSegmentItem.HasEndAnchor = true;
					stairRebarSegmentItem.NeighborDirection = xYZ12;
					iVKHY6L9qja.Add(stairRebarSegmentItem);
					list4 = new List<XYZ>();
					flag = true;
					neighborDirection = xYZ11;
				}
			}
			if (list4.Any())
			{
				list4.AddRange(list5.Skip(1));
			}
			else
			{
				list4.AddRange(list5);
			}
		}
		if (list4.Count >= 2)
		{
			StairRebarSegmentItem stairRebarSegmentItem2 = G20HAD8JBbK(list4, bool_17, ref int_2);
			stairRebarSegmentItem2.HasStartAnchor = flag;
			stairRebarSegmentItem2.SectionIndex = int_3;
			stairRebarSegmentItem2.OrdinalInGroup = num++;
			if (flag)
			{
				stairRebarSegmentItem2.SegmentIndex = 1;
				stairRebarSegmentItem2.NeighborDirection = neighborDirection;
			}
			iVKHY6L9qja.Add(stairRebarSegmentItem2);
		}
	}

	private List<XYZ> lRGHAPIcR5w(List<XYZ> list_3, double double_4, XYZ xyz_0, XYZ xyz_1, bool bool_17)
	{
		if (list_3.Count >= 2)
		{
			List<XYZ> list = new List<XYZ>();
			List<(XYZ, XYZ, XYZ)> list2 = new List<(XYZ, XYZ, XYZ)>();
			for (int i = 0; i < list_3.Count - 1; i++)
			{
				XYZ xYZ = list_3[i];
				XYZ xYZ2 = list_3[i + 1];
				XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
				double num = xYZ3.DotProduct(xyz_0);
				double num2 = xYZ3.DotProduct(xyz_1);
				XYZ xYZ4 = ((0.0 - num2) * xyz_0 + num * xyz_1).Normalize();
				if (!(xYZ4.DotProduct(xyz_1) >= 0.0))
				{
					xYZ4 = -xYZ4;
				}
				if (Math.Abs(num2) <= 0.8)
				{
					double num3 = ((!bool_17) ? double_4 : (0.0 - double_4));
					list2.Add((xYZ + xYZ4 * num3, xYZ2 + xYZ4 * num3, xYZ3));
					continue;
				}
				XYZ xYZ5 = -xyz_0;
				XYZ xYZ6 = ((xYZ.DotProduct(xyz_1) >= xYZ2.DotProduct(xyz_1)) ? xYZ2 : xYZ);
				int num4 = ((xYZ.DotProduct(xyz_1) >= xYZ2.DotProduct(xyz_1)) ? (i + 1) : i);
				int num5 = ((num4 != i) ? (i + 2) : (i - 1));
				if (num5 < 0 || num5 >= list_3.Count)
				{
					int num6 = ((num4 != i) ? (i - 1) : (i + 2));
					if (num6 >= 0 && num6 < list_3.Count)
					{
						XYZ xYZ7 = ((num4 != i) ? xYZ : xYZ2);
						double num7 = (list_3[num6] - xYZ7).DotProduct(xyz_0);
						if (num7 <= 0.001)
						{
							if (num7 < -0.001)
							{
								xYZ5 = -xyz_0;
							}
						}
						else
						{
							xYZ5 = xyz_0;
						}
					}
				}
				else
				{
					double num8 = (list_3[num5] - xYZ6).DotProduct(xyz_0);
					if (num8 <= 0.001)
					{
						if (num8 < -0.001)
						{
							xYZ5 = xyz_0;
						}
					}
					else
					{
						xYZ5 = -xyz_0;
					}
				}
				double num9 = (bool_17 ? double_4 : (0.0 - double_4));
				list2.Add((xYZ + xYZ5 * num9, xYZ2 + xYZ5 * num9, xYZ3));
			}
			list.Add(list2[0].Item1);
			for (int j = 0; j < list2.Count - 1; j++)
			{
				(XYZ, XYZ, XYZ) tuple = list2[j];
				(XYZ, XYZ, XYZ) tuple2 = list2[j + 1];
				if (tuple.Item3.DistanceTo(tuple2.Item3) >= 0.001)
				{
					XYZ xYZ8 = pImHAm8ZUxS(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
					if (xYZ8 == null || !(xYZ8.DistanceTo(tuple.Item2) < 1.0))
					{
						list.Add(tuple.Item2);
					}
					else
					{
						list.Add(xYZ8);
					}
				}
				else
				{
					list.Add(tuple.Item2);
				}
			}
			list.Add(list2.Last().Item2);
			return list;
		}
		return list_3;
	}

	private List<StairRebarSegmentItem> Wh6HARfYL9d(List<XYZ> list_3, bool bool_17, List<XYZ> list_4, double double_4, double double_5, double double_6, XYZ xyz_0, XYZ xyz_1, int int_2, ref int int_3)
	{
		List<StairRebarSegmentItem> list = new List<StairRebarSegmentItem>();
		if (list_3.Count >= 2)
		{
			if (list_4 != null && list_4.Count > 0 && list_4.Count < list_3.Count)
			{
				List<XYZ> list2 = new List<XYZ>(list_4);
				while (list2.Count < list_3.Count)
				{
					list2.Add(list_4[list_4.Count - 1]);
				}
				list_4 = list2;
			}
			int count = list_3.Count;
			vJHHANGd4fA($"  GenerateSplitRebarItems sec{int_2} {((!bool_17) ? "DUOI" : "TREN")}: {count} diem, doi dien {list_4?.Count ?? 0} diem");
			List<XYZ> list3 = new List<XYZ>();
			bool flag = false;
			for (int i = 0; i < count - 1; i++)
			{
				if (!flag)
				{
					list3.Add(list_3[i]);
				}
				flag = false;
				if (i >= count - 2)
				{
					continue;
				}
				XYZ xYZ = list_3[i];
				XYZ xYZ2 = list_3[i + 1];
				XYZ xYZ3 = list_3[i + 2];
				XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
				XYZ xYZ5 = (xYZ3 - xYZ2).Normalize();
				double num = xYZ4.DotProduct(xyz_0) * xYZ5.DotProduct(xyz_1) - xYZ4.DotProduct(xyz_1) * xYZ5.DotProduct(xyz_0);
				bool flag2 = ((!bool_17) ? (num < -0.05) : (num > 0.05));
				vJHHANGd4fA($"    KINK sec{int_2} {((!bool_17) ? "DUOI" : "TREN")} moc #{i + 1}: [{((num <= 0.0) ? "mat tren LOI / mat duoi LOM" : "mat tren LOM / mat duoi LOI")}] kink=({xYZ2.DotProduct(xyz_0) * 304.8:F0},{xYZ2.DotProduct(xyz_1) * 304.8:F0}) v1=({xYZ4.DotProduct(xyz_0):F3},{xYZ4.DotProduct(xyz_1):F3}) v2=({xYZ5.DotProduct(xyz_0):F3},{xYZ5.DotProduct(xyz_1):F3}) cross={num:F3} -> {((!flag2) ? "lien tuc" : "CAT")}");
				if (!flag2)
				{
					continue;
				}
				double num2 = CMYHkfryMJF(int_2, bool_17, list.Count) / 304.8;
				list3.Add(xYZ2);
				XYZ xYZ6 = pImHAm8ZUxS(xYZ2, xYZ4, list_4[i + 2], xYZ5);
				if (xYZ6 == null || xYZ2.DistanceTo(xYZ6) > 3.0)
				{
					xYZ6 = xYZ2 + (list_4[i + 1] - xYZ2);
				}
				if (!(Math.Abs(xYZ5.DotProduct(xyz_1)) >= 0.8) || i + 3 >= list_4.Count)
				{
					XYZ item = xYZ6 + xYZ5 * num2;
					list3.Add(xYZ6);
					list3.Add(item);
				}
				else
				{
					double num3 = list_4[i + 2].DistanceTo(xYZ6);
					if (num2 <= num3)
					{
						XYZ item2 = xYZ6 + xYZ5 * num2;
						list3.Add(xYZ6);
						list3.Add(item2);
					}
					else
					{
						XYZ xYZ7 = list_4[i + 2];
						XYZ xYZ8 = (list_4[i + 3] - list_4[i + 2]).Normalize();
						XYZ item3 = xYZ7 + xYZ8 * num2;
						list3.Add(xYZ6);
						list3.Add(xYZ7);
						list3.Add(item3);
					}
				}
				StairRebarSegmentItem stairRebarSegmentItem = G20HAD8JBbK(EYoHAG0wqgD(list3), bool_17, ref int_3);
				stairRebarSegmentItem.SectionIndex = int_2;
				stairRebarSegmentItem.OrdinalInGroup = list.Count;
				stairRebarSegmentItem.HasStartAnchor = false;
				stairRebarSegmentItem.HasEndAnchor = false;
				list.Add(stairRebarSegmentItem);
				list3 = new List<XYZ>();
				double num4 = CMYHkfryMJF(int_2, bool_17, list.Count) / 304.8;
				XYZ xYZ9 = pImHAm8ZUxS(list_3[i + 2], -xYZ5, list_4[i], xYZ4);
				if (xYZ9 == null || xYZ2.DistanceTo(xYZ9) > 3.0)
				{
					xYZ9 = list_4[i + 1];
				}
				if (!(Math.Abs(xYZ4.DotProduct(xyz_1)) >= 0.8) || i - 1 < 0)
				{
					XYZ item4 = xYZ9 - xYZ4 * num4;
					list3.Add(item4);
					list3.Add(xYZ9);
				}
				else
				{
					double num5 = xYZ9.DistanceTo(list_4[i]);
					if (num4 <= num5)
					{
						XYZ item5 = xYZ9 - xYZ4 * num4;
						list3.Add(item5);
						list3.Add(xYZ9);
					}
					else
					{
						XYZ xYZ10 = list_4[i];
						XYZ xYZ11 = (list_4[i] - list_4[i - 1]).Normalize();
						XYZ item6 = xYZ10 - xYZ11 * num4;
						list3.Add(item6);
						list3.Add(xYZ10);
						list3.Add(xYZ9);
					}
				}
				flag = true;
			}
			list3.Add(list_3.Last());
			if (list3.Count >= 2)
			{
				StairRebarSegmentItem stairRebarSegmentItem2 = G20HAD8JBbK(EYoHAG0wqgD(list3), bool_17, ref int_3);
				stairRebarSegmentItem2.SectionIndex = int_2;
				stairRebarSegmentItem2.OrdinalInGroup = list.Count;
				stairRebarSegmentItem2.HasStartAnchor = false;
				stairRebarSegmentItem2.HasEndAnchor = false;
				list.Add(stairRebarSegmentItem2);
			}
			return list;
		}
		return list;
	}

	private List<XYZ> ufBHAJtxt7f(List<XYZ> list_3, XYZ xyz_0, XYZ xyz_1, double double_4, double double_5)
	{
		List<XYZ> list = new List<XYZ>();
		if (list_3.Count >= 2)
		{
			for (int i = 0; i < list_3.Count - 1; i += 2)
			{
				XYZ xYZ = list_3[i];
				XYZ xYZ2 = list_3[i + 1];
				if (!(xYZ.DotProduct(xyz_0) <= xYZ2.DotProduct(xyz_0)))
				{
					XYZ xYZ3 = xYZ;
					xYZ = xYZ2;
					xYZ2 = xYZ3;
				}
				double num = xYZ.DotProduct(xyz_0);
				double num2 = xYZ2.DotProduct(xyz_0);
				if (!(num2 >= double_4) || num > double_5)
				{
					continue;
				}
				XYZ xYZ4 = xYZ2 - xYZ;
				if (xYZ4.GetLength() < 0.001)
				{
					continue;
				}
				xYZ4 = xYZ4.Normalize();
				double num3 = xYZ4.DotProduct(xyz_0);
				if (Math.Abs(num3) >= 0.001)
				{
					if (!(num >= double_4))
					{
						double num4 = (double_4 - num) / num3;
						xYZ += xYZ4 * num4;
					}
					if (!(num2 <= double_5))
					{
						double num5 = (num2 - double_5) / num3;
						xYZ2 -= xYZ4 * num5;
					}
					list.Add(xYZ);
					list.Add(xYZ2);
				}
				else
				{
					list.Add(xYZ);
					list.Add(xYZ2);
				}
			}
			return list;
		}
		return list;
	}

	private StairRebarSegmentItem G20HAD8JBbK(List<XYZ> list_3, bool bool_17, ref int int_2)
	{
		StairRebarSegmentItem stairRebarSegmentItem = new StairRebarSegmentItem
		{
			Id = int_2++.ToString(),
			Layer = ((!bool_17) ? "Dưới" : "Trên")
		};
		for (int i = 0; i < list_3.Count - 1; i++)
		{
			if (!(list_3[i].DistanceTo(list_3[i + 1]) <= 0.001))
			{
				stairRebarSegmentItem.BaseCurves.Add(Autodesk.Revit.DB.Line.CreateBound(list_3[i], list_3[i + 1]));
			}
		}
		return stairRebarSegmentItem;
	}

	private List<XYZ> jT1HAboPlx4(List<XYZ> list_3, double double_4, XYZ xyz_0, XYZ xyz_1, bool bool_17 = false)
	{
		if (list_3.Count >= 2)
		{
			List<XYZ> list = new List<XYZ>();
			List<(XYZ, XYZ, XYZ)> list2 = new List<(XYZ, XYZ, XYZ)>();
			for (int i = 0; i < list_3.Count - 1; i++)
			{
				XYZ xYZ = list_3[i];
				XYZ xYZ2 = list_3[i + 1];
				XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
				double num = xYZ3.DotProduct(xyz_0);
				double num2 = xYZ3.DotProduct(xyz_1);
				XYZ xYZ4 = ((0.0 - num2) * xyz_0 + num * xyz_1).Normalize();
				if (Math.Abs(num2) <= 0.8)
				{
					if (!(xYZ4.DotProduct(xyz_1) >= 0.0))
					{
						xYZ4 = -xYZ4;
					}
					double num3 = ((!bool_17) ? double_4 : (0.0 - double_4));
					list2.Add((xYZ + xYZ4 * num3, xYZ2 + xYZ4 * num3, xYZ3));
					continue;
				}
				XYZ xYZ5 = -xyz_0;
				XYZ xYZ6 = ((xYZ.DotProduct(xyz_1) >= xYZ2.DotProduct(xyz_1)) ? xYZ2 : xYZ);
				int num4 = ((xYZ.DotProduct(xyz_1) >= xYZ2.DotProduct(xyz_1)) ? (i + 1) : i);
				int num5 = ((num4 != i) ? (i + 2) : (i - 1));
				if (num5 < 0 || num5 >= list_3.Count)
				{
					int num6 = ((num4 != i) ? (i - 1) : (i + 2));
					if (num6 >= 0 && num6 < list_3.Count)
					{
						XYZ xYZ7 = ((num4 != i) ? xYZ : xYZ2);
						double num7 = (list_3[num6] - xYZ7).DotProduct(xyz_0);
						if (num7 <= 0.001)
						{
							if (num7 < -0.001)
							{
								xYZ5 = -xyz_0;
							}
						}
						else
						{
							xYZ5 = xyz_0;
						}
					}
				}
				else
				{
					double num8 = (list_3[num5] - xYZ6).DotProduct(xyz_0);
					if (num8 <= 0.001)
					{
						if (num8 < -0.001)
						{
							xYZ5 = xyz_0;
						}
					}
					else
					{
						xYZ5 = -xyz_0;
					}
				}
				double num9 = (bool_17 ? double_4 : (0.0 - double_4));
				list2.Add((xYZ + xYZ5 * num9, xYZ2 + xYZ5 * num9, xYZ3));
			}
			list.Add(list2[0].Item1);
			for (int j = 0; j < list2.Count - 1; j++)
			{
				(XYZ, XYZ, XYZ) tuple = list2[j];
				(XYZ, XYZ, XYZ) tuple2 = list2[j + 1];
				if (tuple.Item3.DistanceTo(tuple2.Item3) >= 0.001)
				{
					XYZ xYZ8 = pImHAm8ZUxS(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
					if (xYZ8 == null || !(xYZ8.DistanceTo(tuple.Item2) < 1.0))
					{
						list.Add(tuple.Item2);
					}
					else
					{
						list.Add(xYZ8);
					}
				}
				else
				{
					list.Add(tuple.Item2);
				}
			}
			list.Add(list2.Last().Item2);
			return EYoHAG0wqgD(list);
		}
		return list_3;
	}

	private List<Autodesk.Revit.DB.Line> flEHAvo9f4v(List<XYZ> list_3)
	{
		List<Autodesk.Revit.DB.Line> list = new List<Autodesk.Revit.DB.Line>();
		for (int i = 0; i < list_3.Count - 1; i++)
		{
			if (!(list_3[i].DistanceTo(list_3[i + 1]) <= 0.001))
			{
				list.Add(Autodesk.Revit.DB.Line.CreateBound(list_3[i], list_3[i + 1]));
			}
		}
		return list;
	}

	private List<XYZ> XtaHAB2gDRo(List<Curve> list_3, XYZ xyz_0)
	{
		if (list_3.Any())
		{
			List<Curve> list = list_3.OrderBy((Curve e) => e.Evaluate(0.5, normalized: true).DotProduct(xyz_0)).ToList();
			List<XYZ> list2 = new List<XYZ>();
			{
				foreach (Curve item in list)
				{
					XYZ xYZ = item.GetEndPoint(0);
					XYZ xYZ2 = item.GetEndPoint(1);
					if (!(xYZ.DotProduct(xyz_0) <= xYZ2.DotProduct(xyz_0)))
					{
						XYZ xYZ3 = xYZ;
						xYZ = xYZ2;
						xYZ2 = xYZ3;
					}
					if (list2.Count <= 0)
					{
						list2.Add(xYZ);
					}
					else if (list2.Last().DistanceTo(xYZ) > 0.01)
					{
						list2.Add(xYZ);
					}
					list2.Add(xYZ2);
				}
				return list2;
			}
		}
		return new List<XYZ>();
	}

	private List<XYZ> EYoHAG0wqgD(List<XYZ> list_3)
	{
		if (list_3.Count >= 3)
		{
			List<XYZ> list = new List<XYZ> { list_3[0] };
			for (int i = 1; i < list_3.Count - 1; i++)
			{
				XYZ xYZ = (list_3[i] - list_3[i - 1]).Normalize();
				XYZ source = (list_3[i + 1] - list_3[i]).Normalize();
				if (!(xYZ.DistanceTo(source) <= 0.01))
				{
					list.Add(list_3[i]);
				}
			}
			list.Add(list_3.Last());
			return list;
		}
		return list_3;
	}

	public void NBSHAhORPKU(List<XYZ> list_3, View view_0)
	{
		if (list_3.Count < 2)
		{
			return;
		}
		XYZ viewDirection = view_0.ViewDirection;
		XYZ origin = view_0.Origin;
		for (int i = 0; i < list_3.Count; i++)
		{
			XYZ xYZ = list_3[i];
			double num = (xYZ - origin).DotProduct(viewDirection);
			list_3[i] = xYZ - viewDirection * num;
		}
		XYZ hSdZfwZnVgj = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		double num2 = (((StairDetailingModel)mCeHYs6wqI3).CurrentStair?.Thickness ?? 150.0) / 304.8;
		if (!(list_3.First().DotProduct(hSdZfwZnVgj) <= list_3.Last().DotProduct(hSdZfwZnVgj)))
		{
			list_3.Reverse();
		}
		List<Curve> list = new List<Curve>();
		for (int j = 0; j < list_3.Count - 1; j++)
		{
			if (!(list_3[j].DistanceTo(list_3[j + 1]) <= 0.001))
			{
				list.Add(Autodesk.Revit.DB.Line.CreateBound(list_3[j], list_3[j + 1]));
			}
		}
		if (!list.Any())
		{
			return;
		}
		List<Curve> list2 = vDhHAwdAhMP(list, num2, hSdZfwZnVgj, upDirection);
		List<Curve> list3 = new List<Curve>();
		for (int k = 0; k < list.Count; k++)
		{
			list3.Add(list[k]);
			if (k >= list2.Count)
			{
				XYZ endPoint = list[k].GetEndPoint(0);
				XYZ endPoint2 = list[k].GetEndPoint(1);
				XYZ xYZ2 = (endPoint2 - endPoint).Normalize();
				double num3 = xYZ2.DotProduct(hSdZfwZnVgj);
				double num4 = xYZ2.DotProduct(upDirection);
				XYZ xYZ3 = ((0.0 - num4) * hSdZfwZnVgj + num3 * upDirection).Normalize();
				if (!(xYZ3.DotProduct(upDirection) >= 0.0))
				{
					xYZ3 = -xYZ3;
				}
				XYZ xYZ4 = ((Math.Abs(num4) <= 0.8) ? (xYZ3 * num2) : (-xYZ3 * num2));
				list3.Add(Autodesk.Revit.DB.Line.CreateBound(endPoint + xYZ4, endPoint2 + xYZ4));
			}
			else
			{
				list3.Add(list2[k]);
			}
		}
		List<XYZ> source = list_3.OrderBy((XYZ p) => p.DotProduct(hSdZfwZnVgj)).ToList();
		XYZ pickedStartPoint = source.First();
		XYZ pickedEndPoint = source.Last();
		StairSectionInfo stairSectionInfo = new StairSectionInfo
		{
			Index = fT0HYjwjijg.Sections.Count,
			ViewName = view_0.Name + " (3-Seg)",
			PickedStartPoint = pickedStartPoint,
			PickedEndPoint = pickedEndPoint,
			ViewNormal = view_0.ViewDirection,
			ViewRight = hSdZfwZnVgj,
			ViewUp = upDirection,
			CuttingPlane = Plane.CreateByNormalAndOrigin(view_0.ViewDirection, list_3.First()),
			Profiles = list3,
			PickedPoints = new List<XYZ>(list_3)
		};
		fT0HYjwjijg.Sections.Add(stairSectionInfo);
		SelectedSection = stairSectionInfo;
		eMnHkgSd3BH();
	}

	private List<Curve> vDhHAwdAhMP(List<Curve> list_3, double double_4, XYZ xyz_0, XYZ xyz_1)
	{
		List<Curve> list = new List<Curve>();
		List<(XYZ, XYZ, XYZ)> list2 = new List<(XYZ, XYZ, XYZ)>();
		foreach (Curve item in list_3)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			double num = xYZ.DotProduct(xyz_0);
			double num2 = xYZ.DotProduct(xyz_1);
			XYZ xYZ2 = ((0.0 - num2) * xyz_0 + num * xyz_1).Normalize();
			XYZ xYZ3 = ((!(Math.Abs(num2) <= 0.8)) ? (xYZ2 * double_4) : (((xYZ2.DotProduct(xyz_1) >= 0.0) ? xYZ2 : (-xYZ2)) * double_4));
			list2.Add((endPoint + xYZ3, endPoint2 + xYZ3, xYZ));
		}
		for (int i = 0; i < list2.Count - 1; i++)
		{
			(XYZ, XYZ, XYZ) tuple = list2[i];
			(XYZ, XYZ, XYZ) tuple2 = list2[i + 1];
			XYZ xYZ4 = pImHAm8ZUxS(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
			if (xYZ4 != null && xYZ4.DistanceTo(tuple.Item2) < 3.0)
			{
				list2[i] = (tuple.Item1, xYZ4, tuple.Item3);
				list2[i + 1] = (xYZ4, tuple2.Item2, tuple2.Item3);
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			(XYZ, XYZ, XYZ) tuple3 = list2[j];
			if (!(tuple3.Item1.DistanceTo(tuple3.Item2) <= 0.001))
			{
				list.Add(Autodesk.Revit.DB.Line.CreateBound(tuple3.Item1, tuple3.Item2));
			}
		}
		return list;
	}

	private void LhNHAQPXT9j()
	{
		ReapplyLandingLinksCommand = new BeamRelayCommand((object object_5) =>
		{
			foreach (StairRebarSegment item in vncHYXneAt6)
			{
				item.Eh2HtWoStSv();
			}
			m7KHAyfCTqC();
			UpdateCanvas();
		});
	}

	internal string voCHA6ZZHuF(int int_2, Curve curve_0)
	{
		double num = Math.Abs((curve_0.GetEndPoint(1) - curve_0.GetEndPoint(0)).Normalize().DotProduct(XYZ.BasisZ));
		if (num <= 0.8)
		{
			if (num < 0.1)
			{
				if (!U5RHAXkmhAG(int_2, out var double_, out var double_2) || !(double_2 - double_ >= 1.6404199475065617))
				{
					return "Chiếu nghỉ";
				}
				if (!(curve_0.Evaluate(0.5, normalized: true).Z >= (double_ + double_2) / 2.0))
				{
					return "Chiếu nghỉ dưới";
				}
				return "Chiếu nghỉ trên";
			}
			return "Xiên";
		}
		return "Đứng";
	}

	internal static bool g0oHArYSvMu(string string_4)
	{
		return string_4?.StartsWith("Chiếu nghỉ", StringComparison.Ordinal) ?? false;
	}

	private bool U5RHAXkmhAG(int int_2, out double double_4, out double double_5)
	{
		double num = 0.0;
		double_5 = 0.0;
		double_4 = num;
		StairSectionInfo stairSectionInfo = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == int_2);
		IEnumerable<Curve> enumerable;
		if (stairSectionInfo?.Profiles == null || stairSectionInfo.Profiles.Count <= 0)
		{
			enumerable = XrQHYrRx6mv.Where((StairRebarLine r) => r.SectionIndex == int_2 && r.Curves != null).SelectMany((StairRebarLine r) => r.Curves);
		}
		else
		{
			IEnumerable<Curve> profiles = stairSectionInfo.Profiles;
			enumerable = profiles;
		}
		bool flag = false;
		foreach (Curve item in enumerable)
		{
			XYZ[] array = new XYZ[2]
			{
				item.GetEndPoint(0),
				item.GetEndPoint(1)
			};
			foreach (XYZ xYZ in array)
			{
				if (flag)
				{
					double_4 = Math.Min(double_4, xYZ.Z);
					double_5 = Math.Max(double_5, xYZ.Z);
				}
				else
				{
					double_4 = (double_5 = xYZ.Z);
					flag = true;
				}
			}
		}
		return flag;
	}

	internal static string COhHA0vKVEl(int int_2, string string_4, bool bool_17)
	{
		return $"{int_2}_{string_4}_{(bool_17 ? "Top" : "Bot")}";
	}

	internal StairRebarSegment diYHA27aokA(int int_2, bool bool_17, Curve curve_0)
	{
		string jU3ZfS9N7A0 = COhHA0vKVEl(int_2, voCHA6ZZHuF(int_2, curve_0), bool_17);
		return vncHYXneAt6.FirstOrDefault((StairRebarSegment s) => s.UniqueKey == jU3ZfS9N7A0);
	}

	private static XYZ Horizontal(XYZ v)
	{
		if (v != null)
		{
			XYZ xYZ = new XYZ(v.X, v.Y, 0.0);
			if (!(xYZ.GetLength() >= 1E-06))
			{
				return null;
			}
			return xYZ.Normalize();
		}
		return null;
	}

	private pHUMrbZ00mcNg8V5PnoX A8QHAf5ac0h(StairRebarSegment stairRebarSegment_1)
	{
		List<StairRebarLine> list = XrQHYrRx6mv.Where((StairRebarLine r) => r.SectionIndex == stairRebarSegment_1.SectionIndex && r.IsTop == stairRebarSegment_1.IsTop && r.Curves != null).ToList();
		List<Curve> list2 = new List<Curve>();
		StairRebarLine stairRebarLine = null;
		foreach (StairRebarLine item in list)
		{
			foreach (Curve curf in item.Curves)
			{
				if (!(curf.Length < 125.0 / 381.0) && !(voCHA6ZZHuF(item.SectionIndex, curf) != stairRebarSegment_1.SegmentType))
				{
					list2.Add(curf);
					if (stairRebarLine == null)
					{
						stairRebarLine = item;
					}
				}
			}
		}
		if (list2.Count == 0 || stairRebarLine == null)
		{
			return null;
		}
		XYZ p1yZf16tmIh = Horizontal(list2.OrderByDescending((Curve c) => c.Length).First().GetEndPoint(1) - list2.OrderByDescending((Curve c) => c.Length).First().GetEndPoint(0));
		if (p1yZf16tmIh == null)
		{
			return null;
		}
		XYZ xYZ2;
		double num;
		XYZ xYZ;
		if (stairRebarLine.WidthEdgeStart == null || stairRebarLine.WidthEdgeEnd == null || !(stairRebarLine.WidthEdgeStart.DistanceTo(stairRebarLine.WidthEdgeEnd) > 0.001))
		{
			xYZ = Horizontal(stairRebarLine.ViewNormal);
			xYZ2 = stairRebarLine.SectionWidthCenter ?? list2[0].Evaluate(0.5, normalized: true);
			num = stairRebarLine.SectionWidth / 304.8 / 2.0;
		}
		else
		{
			xYZ = Horizontal(stairRebarLine.WidthEdgeEnd - stairRebarLine.WidthEdgeStart);
			xYZ2 = (stairRebarLine.WidthEdgeStart + stairRebarLine.WidthEdgeEnd) / 2.0;
			num = stairRebarLine.WidthEdgeStart.DistanceTo(stairRebarLine.WidthEdgeEnd) / 2.0;
		}
		if (xYZ == null)
		{
			xYZ = Horizontal(XYZ.BasisZ.CrossProduct(p1yZf16tmIh));
		}
		if (xYZ == null)
		{
			return null;
		}
		xYZ = Horizontal(xYZ - p1yZf16tmIh * xYZ.DotProduct(p1yZf16tmIh)) ?? Horizontal(XYZ.BasisZ.CrossProduct(p1yZf16tmIh));
		List<XYZ> source = list2.SelectMany((Curve c) => new XYZ[2]
		{
			c.GetEndPoint(0),
			c.GetEndPoint(1)
		}).ToList();
		double num2 = new XYZ(xYZ2.X, xYZ2.Y, 0.0).DotProduct(xYZ);
		return new pHUMrbZ00mcNg8V5PnoX
		{
			OuaZ0IJOijE = stairRebarSegment_1,
			U = p1yZf16tmIh,
			V = xYZ,
			na5Z0yuBP4q = source.Min((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(p1yZf16tmIh)),
			ltlZ0SAXH5v = source.Max((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(p1yZf16tmIh)),
			CehZ0WjtgXr = num2 - num,
			T1 = num2 + num,
			Z = list2.Average((Curve c) => c.Evaluate(0.5, normalized: true).Z)
		};
	}

	private static double Coverage(pHUMrbZ00mcNg8V5PnoX a, pHUMrbZ00mcNg8V5PnoX b)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 9; i++)
		{
			double double_ = a.na5Z0yuBP4q + (a.ltlZ0SAXH5v - a.na5Z0yuBP4q) * ((double)i + 0.5) / 9.0;
			for (int j = 0; j < 5; j++)
			{
				double double_2 = a.CehZ0WjtgXr + (a.T1 - a.CehZ0WjtgXr) * ((double)j + 0.5) / 5.0;
				num2++;
				if (b.T9JZ0fBR40V(a.eGUZ02JTMn9(double_, double_2), 0.09842519685039369))
				{
					num++;
				}
			}
		}
		if (num2 != 0)
		{
			return (double)num / (double)num2;
		}
		return 0.0;
	}

	private static (double, double) w17HAISmE8T(pHUMrbZ00mcNg8V5PnoX pHUMrbZ00mcNg8V5PnoX_0, XYZ xyz_0)
	{
		List<double> source = (from p in pHUMrbZ00mcNg8V5PnoX_0.Corners()
			select p.DotProduct(xyz_0)).ToList();
		return (source.Min(), source.Max());
	}

	private static string SectionLabel(int sectionIndex)
	{
		return $"Lần {sectionIndex + 1}";
	}

	private void m7KHAyfCTqC()
	{
		foreach (StairRebarSegment item in vncHYXneAt6)
		{
			item.qAXHtISEqbk();
		}
		foreach (StairRebarLine item2 in XrQHYrRx6mv)
		{
			item2.StRHpTC3pfj();
		}
		List<(StairRebarSegment, int)> list = new List<(StairRebarSegment, int)>();
		List<pHUMrbZ00mcNg8V5PnoX> list2 = (from f in vncHYXneAt6.Where((StairRebarSegment s) => g0oHArYSvMu(s.SegmentType)).Select(A8QHAf5ac0h)
			where f != null && f.Length > 0.001
			select f).ToList();
		foreach (pHUMrbZ00mcNg8V5PnoX item3 in list2)
		{
			foreach (pHUMrbZ00mcNg8V5PnoX item4 in list2)
			{
				if (item3 == item4 || item3.OuaZ0IJOijE.SectionIndex == item4.OuaZ0IJOijE.SectionIndex || item3.OuaZ0IJOijE.IsTop != item4.OuaZ0IJOijE.IsTop || Math.Abs(item3.Z - item4.Z) > 125.0 / 381.0 || Math.Abs(item3.U.DotProduct(item4.U)) > 0.3)
				{
					continue;
				}
				double num = Coverage(item3, item4);
				if (num >= 0.5)
				{
					item3.OuaZ0IJOijE.oBnHtyASa8u(LandingLinkKind.CrossedByMainBars, item4.OuaZ0IJOijE.SectionIndex, "⨯ " + SectionLabel(item4.OuaZ0IJOijE.SectionIndex), $"Chiếu nghỉ dùng chung với {SectionLabel(item4.OuaZ0IJOijE.SectionIndex)} (vế vuông góc, phủ {num:P0}).\nThép chủ của {SectionLabel(item4.OuaZ0IJOijE.SectionIndex)} chạy ngang qua ô này nên đóng vai trò thép phân bố → tự tắt thép chấm.");
					if (item3.OuaZ0IJOijE.SectionIndex > item4.OuaZ0IJOijE.SectionIndex)
					{
						list.Add((item3.OuaZ0IJOijE, item4.OuaZ0IJOijE.SectionIndex));
					}
					break;
				}
			}
		}
		List<pHUMrbZ00mcNg8V5PnoX> list3 = list2.Where((pHUMrbZ00mcNg8V5PnoX f) => f.OuaZ0IJOijE.LinkKind == LandingLinkKind.None).ToList();
		Dictionary<pHUMrbZ00mcNg8V5PnoX, List<pHUMrbZ00mcNg8V5PnoX>> dictionary = new Dictionary<pHUMrbZ00mcNg8V5PnoX, List<pHUMrbZ00mcNg8V5PnoX>>();
		foreach (pHUMrbZ00mcNg8V5PnoX item5 in list3)
		{
			dictionary[item5] = new List<pHUMrbZ00mcNg8V5PnoX> { item5 };
		}
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			for (int num3 = num2 + 1; num3 < list3.Count; num3++)
			{
				pHUMrbZ00mcNg8V5PnoX pHUMrbZ00mcNg8V5PnoX2 = list3[num2];
				pHUMrbZ00mcNg8V5PnoX pHUMrbZ00mcNg8V5PnoX3 = list3[num3];
				if (pHUMrbZ00mcNg8V5PnoX2.OuaZ0IJOijE.SectionIndex == pHUMrbZ00mcNg8V5PnoX3.OuaZ0IJOijE.SectionIndex || pHUMrbZ00mcNg8V5PnoX2.OuaZ0IJOijE.IsTop != pHUMrbZ00mcNg8V5PnoX3.OuaZ0IJOijE.IsTop || Math.Abs(pHUMrbZ00mcNg8V5PnoX2.Z - pHUMrbZ00mcNg8V5PnoX3.Z) > 125.0 / 381.0 || Math.Abs(pHUMrbZ00mcNg8V5PnoX2.U.DotProduct(pHUMrbZ00mcNg8V5PnoX3.U)) < 0.9)
				{
					continue;
				}
				(double, double) tuple = w17HAISmE8T(pHUMrbZ00mcNg8V5PnoX3, pHUMrbZ00mcNg8V5PnoX2.U);
				double num4 = Math.Min(pHUMrbZ00mcNg8V5PnoX2.ltlZ0SAXH5v, tuple.Item2) - Math.Max(pHUMrbZ00mcNg8V5PnoX2.na5Z0yuBP4q, tuple.Item1);
				double num5 = Math.Min(pHUMrbZ00mcNg8V5PnoX2.Length, tuple.Item2 - tuple.Item1);
				if (num5 < 1E-06 || num4 / num5 < 0.5)
				{
					continue;
				}
				(double, double) tuple2 = w17HAISmE8T(pHUMrbZ00mcNg8V5PnoX3, pHUMrbZ00mcNg8V5PnoX2.V);
				if (Math.Max(tuple2.Item1 - pHUMrbZ00mcNg8V5PnoX2.T1, pHUMrbZ00mcNg8V5PnoX2.CehZ0WjtgXr - tuple2.Item2) > 1.6404199475065617)
				{
					continue;
				}
				List<pHUMrbZ00mcNg8V5PnoX> list4 = dictionary[pHUMrbZ00mcNg8V5PnoX2];
				List<pHUMrbZ00mcNg8V5PnoX> list5 = dictionary[pHUMrbZ00mcNg8V5PnoX3];
				if (list4 == list5)
				{
					continue;
				}
				list4.AddRange(list5);
				foreach (pHUMrbZ00mcNg8V5PnoX item6 in list5)
				{
					dictionary[item6] = list4;
				}
			}
		}
		foreach (List<pHUMrbZ00mcNg8V5PnoX> item7 in from g in dictionary.Values.Distinct()
			where g.Count > 1
			select g)
		{
			pHUMrbZ00mcNg8V5PnoX eFJZfgmIIWP = item7.OrderBy((pHUMrbZ00mcNg8V5PnoX f) => f.OuaZ0IJOijE.SectionIndex).First();
			List<pHUMrbZ00mcNg8V5PnoX> list6 = item7.Where((pHUMrbZ00mcNg8V5PnoX f) => f != eFJZfgmIIWP).ToList();
			double num6 = eFJZfgmIIWP.CehZ0WjtgXr;
			double num7 = eFJZfgmIIWP.T1;
			foreach (pHUMrbZ00mcNg8V5PnoX item8 in list6)
			{
				(double, double) tuple3 = w17HAISmE8T(item8, eFJZfgmIIWP.V);
				num6 = Math.Min(num6, tuple3.Item1);
				num7 = Math.Max(num7, tuple3.Item2);
			}
			string text = string.Join(", ", list6.Select((pHUMrbZ00mcNg8V5PnoX m) => SectionLabel(m.OuaZ0IJOijE.SectionIndex)).Distinct());
			eFJZfgmIIWP.OuaZ0IJOijE.oBnHtyASa8u(LandingLinkKind.MergedOwner, eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex, "⇔ " + text, $"Chiếu nghỉ dùng chung với {text} (vế song song).\nThép chấm của ô này chạy suốt {(num7 - num6) * 304.8:F0}mm phủ cả các vế, các vế kia tự tắt.");
			eFJZfgmIIWP.OuaZ0IJOijE.MergedSpan = new StairDirectionRange
			{
				Dir = eFJZfgmIIWP.V,
				SMin = num6,
				SMax = num7
			};
			foreach (pHUMrbZ00mcNg8V5PnoX item9 in list6)
			{
				if (!(Coverage(item9, eFJZfgmIIWP) < 0.5))
				{
					list.Add((item9.OuaZ0IJOijE, eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex));
				}
				item9.OuaZ0IJOijE.oBnHtyASa8u(LandingLinkKind.MergedInto, eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex, "→ " + SectionLabel(eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex), $"Chiếu nghỉ dùng chung với {SectionLabel(eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex)} (vế song song).\nThép chấm đã gộp vào {SectionLabel(eFJZfgmIIWP.OuaZ0IJOijE.SectionIndex)} thành thanh chạy suốt → tự tắt ở đây.");
			}
		}
		if (DtpHYk46O14 && list.Count > 0)
		{
			b97HASFhMD0(list);
		}
		foreach (StairRebarSegment item10 in vncHYXneAt6)
		{
			bool flag = DtpHYk46O14 && (item10.LinkKind == LandingLinkKind.CrossedByMainBars || item10.LinkKind == LandingLinkKind.MergedInto);
			if (!item10.IsUserOverridden)
			{
				item10.UhjHtSBbItr(!flag);
			}
		}
	}

	private void b97HASFhMD0(List<(StairRebarSegment, int)> list_3)
	{
		double num = VseHk1Q4aC4() * 304.8;
		if (!(num >= 1.0))
		{
			return;
		}
		foreach (var item in list_3)
		{
			var (ascZfKTLgfm, sectionIndex) = item;
			foreach (StairRebarLine item2 in XrQHYrRx6mv.Where((StairRebarLine x) => x.SectionIndex == ascZfKTLgfm.SectionIndex && x.IsTop == ascZfKTLgfm.IsTop && x.Curves != null))
			{
				for (int num2 = 0; num2 < item2.Curves.Count; num2++)
				{
					Curve curve = item2.Curves[num2];
					if (curve.Length >= 125.0 / 381.0 && !(voCHA6ZZHuF(item2.SectionIndex, curve) != ascZfKTLgfm.SegmentType))
					{
						XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
						XYZ source = StairCurveHelper.K2xHtponyQG(xYZ, item2.ViewNormal, item2.ViewUp);
						XYZ xYZ2 = EqMHApY0xlp(item2.SectionIndex, curve.Evaluate(0.5, normalized: true), xYZ);
						double num3;
						if (xYZ2 != null)
						{
							num3 = Math.Sign(xYZ2.DotProduct(source));
						}
						else
						{
							num3 = ((!item2.IsTop) ? 1.0 : (-1.0));
						}
						if (num3 == 0.0)
						{
							num3 = ((!item2.IsTop) ? 1.0 : (-1.0));
						}
						item2.fmyHp38HxnV(num2, num3 * num);
					}
				}
			}
			ascZfKTLgfm.oBnHtyASa8u(ascZfKTLgfm.LinkKind, ascZfKTLgfm.LinkedSectionIndex, ascZfKTLgfm.LinkNote + " ↧", ascZfKTLgfm.LinkTooltip + $"\nThép chủ lớp này lùi vào trong 1Ø ({num:F0}mm) để nằm sát, không đè thép chủ {SectionLabel(sectionIndex)}.");
		}
	}

	internal StairDirectionRange eCMHAWb8PX1(StairRebarSegment stairRebarSegment_1)
	{
		if (!DtpHYk46O14 || stairRebarSegment_1 == null || stairRebarSegment_1.LinkKind != LandingLinkKind.MergedOwner)
		{
			return null;
		}
		return stairRebarSegment_1.MergedSpan;
	}

	private static System.Windows.Media.Color Dim(System.Windows.Media.Color c, bool dim)
	{
		if (!dim)
		{
			return c;
		}
		return System.Windows.Media.Color.FromArgb(c.A, (byte)((double)(int)c.R + (double)(O3eHdiWsy3X.R - c.R) * 0.62), (byte)((double)(int)c.G + (double)(O3eHdiWsy3X.G - c.G) * 0.62), (byte)((double)(int)c.B + (double)(O3eHdiWsy3X.B - c.B) * 0.62));
	}

	private static Point3D P3(XYZ p)
	{
		return new Point3D(p.X * 304.8, p.Y * 304.8, p.Z * 304.8);
	}

	private static IEnumerable<(XYZ a, XYZ b)> Segments(Curve c)
	{
		if (!(c is Autodesk.Revit.DB.Line))
		{
			IList<XYZ> pts;
			try
			{
				pts = c.Tessellate();
			}
			catch
			{
				pts = new List<XYZ>
				{
					c.GetEndPoint(0),
					c.GetEndPoint(1)
				};
			}
			for (int i = 0; i + 1 < pts.Count; i++)
			{
				yield return (a: pts[i], b: pts[i + 1]);
			}
		}
		else
		{
			yield return (a: c.GetEndPoint(0), b: c.GetEndPoint(1));
		}
	}

	internal void NgBHA8T8t6H()
	{
		try
		{
			Stair3DScene = Bm6HA5D8u4O(out var string_);
			Stair3DInfo = string_;
		}
		catch (Exception ex)
		{
			vJHHANGd4fA($"Rebuild3DScene loi: {ex}");
			Stair3DInfo = "Lỗi dựng 3D: " + ex.Message;
		}
	}

	private Model3D Bm6HA5D8u4O(out string string_4)
	{
		string_4 = "";
		if (!fT0HYjwjijg.Sections.Any() || ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair == null)
		{
			return null;
		}
		StairInfo currentStair = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair;
		double num = ((StairDetailingModel)mCeHYs6wqI3).SideCover / 304.8;
		List<XYZ> list = fT0HYjwjijg.Sections.SelectMany((StairSectionInfo s) => s.Profiles ?? new List<Curve>()).SelectMany((Curve c) => new XYZ[2]
		{
			c.GetEndPoint(0),
			c.GetEndPoint(1)
		}).Concat(XrQHYrRx6mv.Where((StairRebarLine r) => r.Curves != null).SelectMany((StairRebarLine r) => r.Curves).SelectMany((Curve c) => new XYZ[2]
		{
			c.GetEndPoint(0),
			c.GetEndPoint(1)
		}))
			.ToList();
		if (list.Count != 0)
		{
			XYZ p = new XYZ((list.Min((XYZ xYZ5) => xYZ5.X) + list.Max((XYZ xYZ5) => xYZ5.X)) / 2.0, (list.Min((XYZ xYZ5) => xYZ5.Y) + list.Max((XYZ xYZ5) => xYZ5.Y)) / 2.0, (list.Min((XYZ xYZ5) => xYZ5.Z) + list.Max((XYZ xYZ5) => xYZ5.Z)) / 2.0);
			Stair3DPreviewBuilder stair3DPreviewBuilder2 = new Stair3DPreviewBuilder
			{
				Offset = (Vector3D)P3(p)
			};
			int? nullable_ = ((!fH5HYdCqcqh) ? ((int?)null) : SelectedSection?.Index);
			double num2 = VseHk1Q4aC4();
			double num3 = T5yHk74OUQq();
			double num4 = Math.Max(num2 * 304.8 / 2.0, 4.0);
			double num5 = Math.Max(num3 * 304.8 / 2.0, 3.5);
			foreach (StairSectionInfo section in fT0HYjwjijg.Sections)
			{
				bool flag = nullable_.HasValue && nullable_.Value != section.Index;
				if (mPNHA1aQnld(section, out var xyz_, out var double_, out var double_2))
				{
					if (rglHYYWNsnm && section.Profiles != null)
					{
						L8uHA7uSeX2(stair3DPreviewBuilder2, section.Profiles, xyz_, double_, double_2, Dim(SDEHdHBgu3C, flag), Dim(VgYHdU1Y5ja, flag), flag ? 2.0 : 3.0);
					}
					if (ShowSupportBeams && section.SupportBeamProfiles != null && section.SupportBeamProfiles.Any())
					{
						L8uHA7uSeX2(stair3DPreviewBuilder2, section.SupportBeamProfiles, xyz_, double_, double_2, Dim(CDgHdLuN7yw, flag), Dim(gJFHdCbwRC2, flag), flag ? 2.0 : 3.0);
					}
				}
			}
			int int_ = 0;
			double num6 = Math.Max(currentStair.MainBarSpacing, 10.0) / 304.8;
			foreach (StairRebarLine item in XrQHYrRx6mv)
			{
				if (!item.IsEnabled || item.Curves == null || !item.Curves.Any() || qofHFHLCHPq(item.SectionIndex))
				{
					continue;
				}
				bool flag2 = item == SelectedRebar;
				if (!ShowLongitudinalRebar && !flag2)
				{
					continue;
				}
				bool dim = nullable_.HasValue && nullable_.Value != item.SectionIndex && !flag2;
				System.Windows.Media.Color color_ = ((!flag2) ? Dim(CRUHAzHOTNe(item), dim) : jKvHdscNyDD);
				double double_3 = ((!flag2) ? num4 : (num4 * 1.6));
				List<Curve> list2 = QpmHkwe0kAo(item);
				if (!list2.Any() || !okRHAuItGPg(item, num, out var xyz_2, out var xyz_3, out var double_4))
				{
					continue;
				}
				double num7 = item.Curves[0].Evaluate(0.5, normalized: true).DotProduct(xyz_2);
				double num8 = xyz_3.DotProduct(xyz_2) - num7;
				int num9 = ((!(double_4 <= 1E-06)) ? Math.Max(1, (int)Math.Ceiling(double_4 / num6 - 1E-06)) : 0);
				double num10 = ((num9 <= 0) ? 0.0 : (double_4 / (double)num9));
				for (int num11 = 0; num11 <= num9; num11++)
				{
					XYZ xYZ = xyz_2 * (num8 + (double)num11 * num10);
					foreach (Curve item2 in list2)
					{
						foreach (var (xYZ2, xYZ3) in Segments(item2))
						{
							stair3DPreviewBuilder2.XTpiFRB1wED(P3(xYZ2 + xYZ), P3(xYZ3 + xYZ), double_3, color_);
						}
					}
					int_++;
				}
			}
			int int_2 = 0;
			if (ShowDistributionRebar)
			{
				double num12 = Math.Max(currentStair.DistBarSpacing, 10.0) / 304.8;
				foreach (IGrouping<int, StairRebarLine> item3 in from r in XrQHYrRx6mv
					where !qofHFHLCHPq(r.SectionIndex)
					group r by r.SectionIndex)
				{
					bool dim2 = nullable_.HasValue && nullable_.Value != item3.Key;
					System.Windows.Media.Color color_2 = Dim(oBJHdnnWApY, dim2);
					foreach (StairRebarPathInfo item4 in StairSegmentClipHelper.eJtiFcoKDyw(this, item3.ToList(), num, num2, num3))
					{
						int num13 = Math.Max(1, (int)Math.Ceiling(item4.PathLength / num12 - 1E-06));
						for (int num14 = 0; num14 <= num13; num14++)
						{
							XYZ xYZ4 = item4.PathDir * (item4.PathLength * (double)num14 / (double)num13);
							stair3DPreviewBuilder2.XTpiFRB1wED(P3(item4.P1 + xYZ4), P3(item4.P2 + xYZ4), num5, color_2, 6);
							int_2++;
						}
					}
				}
			}
			if (fT0HYjwjijg.Sections.Any((StairSectionInfo stairSectionInfo_3) => vqfHFUI1GP7(stairSectionInfo_3)))
			{
				qrdHFmNgZAe(stair3DPreviewBuilder2, num4, num5, nullable_, ref int_, ref int_2);
			}
			int num15 = Enumerable.Count(vncHYXneAt6, (StairRebarSegment s) => s.IsLinked);
			string_4 = $"Thép dọc: {int_} thanh · Thép chấm: {int_2} thanh" + ((num15 <= 0) ? "" : $" · Chiếu nghỉ liên kết: {num15} đoạn");
			if (stair3DPreviewBuilder2.IsEmpty)
			{
				return null;
			}
			return stair3DPreviewBuilder2.fHdiFDcuUsY();
		}
		return null;
	}

	private bool okRHAuItGPg(StairRebarLine stairRebarLine_2, double double_4, out XYZ xyz_0, out XYZ xyz_1, out double double_5)
	{
		xyz_0 = null;
		xyz_1 = null;
		double_5 = stairRebarLine_2.SectionWidth / 304.8 - 2.0 * double_4;
		if (stairRebarLine_2.WidthEdgeStart == null || stairRebarLine_2.WidthEdgeEnd == null || !(stairRebarLine_2.WidthEdgeStart.DistanceTo(stairRebarLine_2.WidthEdgeEnd) > 1E-06))
		{
			xyz_0 = stairRebarLine_2.ViewNormal ?? XYZ.BasisY;
			XYZ xYZ = stairRebarLine_2.SectionWidthCenter;
			if (xYZ == null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = ((StairDetailingModel)mCeHYs6wqI3).CurrentStair?.StairElement?.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					}
				}
				catch
				{
				}
			}
			if (xYZ == null)
			{
				xYZ = stairRebarLine_2.Curves[0].Evaluate(0.5, normalized: true);
			}
			xyz_1 = xYZ - xyz_0 * (double_5 / 2.0);
			return true;
		}
		xyz_0 = (stairRebarLine_2.WidthEdgeEnd - stairRebarLine_2.WidthEdgeStart).Normalize();
		xyz_1 = stairRebarLine_2.WidthEdgeStart + xyz_0 * double_4;
		double_5 = stairRebarLine_2.WidthEdgeStart.DistanceTo(stairRebarLine_2.WidthEdgeEnd) - 2.0 * double_4;
		return true;
	}

	private static bool mPNHA1aQnld(StairSectionInfo stairSectionInfo_3, out XYZ xyz_0, out double double_4, out double double_5)
	{
		xyz_0 = null;
		double num = 0.0;
		double_5 = 0.0;
		double_4 = num;
		if (stairSectionInfo_3.WidthEdgeStart == null || stairSectionInfo_3.WidthEdgeEnd == null || !(stairSectionInfo_3.WidthEdgeStart.DistanceTo(stairSectionInfo_3.WidthEdgeEnd) > 1E-06))
		{
			xyz_0 = stairSectionInfo_3.ViewNormal ?? XYZ.BasisY;
			XYZ xYZ = stairSectionInfo_3.WidthCenterPoint ?? stairSectionInfo_3.PickedStartPoint;
			if (xYZ != null)
			{
				double num2 = stairSectionInfo_3.Width / 304.8 / 2.0;
				double_4 = xYZ.DotProduct(xyz_0) - num2;
				double_5 = xYZ.DotProduct(xyz_0) + num2;
				return true;
			}
			return false;
		}
		xyz_0 = (stairSectionInfo_3.WidthEdgeEnd - stairSectionInfo_3.WidthEdgeStart).Normalize();
		double_4 = stairSectionInfo_3.WidthEdgeStart.DotProduct(xyz_0);
		double_5 = stairSectionInfo_3.WidthEdgeEnd.DotProduct(xyz_0);
		return true;
	}

	private static void L8uHA7uSeX2(Stair3DPreviewBuilder stair3DPreviewBuilder_0, IEnumerable<Curve> ienumerable_0, XYZ xyz_0, double double_4, double double_5, System.Windows.Media.Color color_12, System.Windows.Media.Color color_13, double double_6)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (Curve item3 in ienumerable_0)
		{
			foreach (var item4 in Segments(item3))
			{
				XYZ item = item4.a;
				XYZ item2 = item4.b;
				XYZ p = ankHF47VRC5(item, double_4);
				XYZ p2 = ankHF47VRC5(item2, double_4);
				XYZ p3 = ankHF47VRC5(item2, double_5);
				XYZ p4 = ankHF47VRC5(item, double_5);
				stair3DPreviewBuilder_0.ppAiFJowiuC(P3(p), P3(p2), P3(p3), P3(p4), color_12);
				stair3DPreviewBuilder_0.XTpiFRB1wED(P3(p), P3(p2), double_6, color_13, 4);
				stair3DPreviewBuilder_0.XTpiFRB1wED(P3(p4), P3(p3), double_6, color_13, 4);
			}
			list.Add(item3.GetEndPoint(0));
		}
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ p5 in list)
		{
			if (!list2.Any((XYZ q) => q.DistanceTo(p5) < 0.001))
			{
				list2.Add(p5);
				stair3DPreviewBuilder_0.XTpiFRB1wED(P3(ankHF47VRC5(p5, double_4)), P3(ankHF47VRC5(p5, double_5)), double_6 * 0.8, color_13, 4);
			}
		}
		XYZ ankHF47VRC5(XYZ xYZ, double num)
		{
			return xYZ + xyz_0 * (num - xYZ.DotProduct(xyz_0));
		}
	}

	private void fgCHAOk3iV4()
	{
		ResetDistTrimCommand = new BeamRelayCommand((object object_5) =>
		{
			ctcHdmbcV1V?.lO2Ht2HLiwa(0.0, 0.0);
		});
		ApplyDistTrimToLayerCommand = new BeamRelayCommand((object object_5) =>
		{
			StairRebarSegment xDEZfA5bAY5 = ctcHdmbcV1V;
			if (xDEZfA5bAY5 == null)
			{
				return;
			}
			foreach (StairRebarSegment item in vncHYXneAt6.Where((StairRebarSegment x) => x.SectionIndex == xDEZfA5bAY5.SectionIndex && x.SegmentType == xDEZfA5bAY5.SegmentType && x != xDEZfA5bAY5))
			{
				item.lO2Ht2HLiwa(xDEZfA5bAY5.TrimStartMm, xDEZfA5bAY5.TrimEndMm);
			}
		});
	}

	private void brxHAqygZsm(Canvas canvas_0)
	{
		if (canvas_0 != null)
		{
			canvas_0.LostMouseCapture -= HgZHAgWDjRh;
			canvas_0.LostMouseCapture += HgZHAgWDjRh;
		}
	}

	private void HgZHAgWDjRh(object sender, MouseEventArgs e)
	{
		if (IZMHdePPr1w != null)
		{
			K6WcK5Z08SRoESBRUffE iZMHdePPr1w = IZMHdePPr1w;
			IZMHdePPr1w = null;
			if (iZMHdePPr1w.Kind == CanvasDragKind.Bar)
			{
				nnLHk0B58V0(iZMHdePPr1w.Rebar);
			}
			UpdateCanvas();
		}
	}

	public bool NhmHAajxLU7()
	{
		K6WcK5Z08SRoESBRUffE iZMHdePPr1w = IZMHdePPr1w;
		if (iZMHdePPr1w == null)
		{
			if (ctcHdmbcV1V != null || SelectedRebar != null)
			{
				ctcHdmbcV1V = null;
				OnPropertyChanged("SelectedDistSegment");
				OnPropertyChanged("HasSelectedDistSegment");
				xjMHFp85jJr = null;
				SelectedRebar = null;
				if (SelectedRebar == null)
				{
					UpdateCanvas();
				}
				return true;
			}
			return false;
		}
		IZMHdePPr1w = null;
		if (iZMHdePPr1w.Kind != CanvasDragKind.Bar)
		{
			iZMHdePPr1w.lscZ0O7C4aR.lO2Ht2HLiwa(iZMHdePPr1w.V3SZ0a2UwIV, iZMHdePPr1w.HokZ0K0OEtU);
		}
		else
		{
			iZMHdePPr1w.Rebar.nP9HpRAP1oa(iZMHdePPr1w.FT9Z0uLLcv7, iZMHdePPr1w.lK6Z07tWD9F);
			nnLHk0B58V0(iZMHdePPr1w.Rebar);
		}
		((UIElement)SJXHYUliBAr)?.ReleaseMouseCapture();
		UpdateCanvas();
		return true;
	}

	private Point HrbHAKMnTW8(Point point_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return new Point((point_0.X - KrvHd95s1ru) / VSuHdMZdkxQ, (YfwHdx4v2Au - point_0.Y) / VSuHdMZdkxQ);
	}

	private Point BlsHAEvRg4Z(XYZ xyz_0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		StairSectionInfo stairSectionInfo = wKZHdltiLnZ;
		return zIKHAV0CO9U(xyz_0, stairSectionInfo.PickedStartPoint, stairSectionInfo.ViewRight ?? XYZ.BasisX, stairSectionInfo.ViewUp ?? XYZ.BasisZ);
	}

	private void lDfHA4NyVWM(StairRebarLine stairRebarLine_2, int int_2, double double_4, double double_5, double double_6, double double_7)
	{
		if (wKZHdltiLnZ == null || SJXHYUliBAr == null)
		{
			return;
		}
		bool flag = Math.Abs(double_6 - double_4) < 0.35 * Math.Abs(double_7 - double_5);
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
		{
			X1 = double_4,
			Y1 = double_5,
			X2 = double_6,
			Y2 = double_7,
			Stroke = Brushes.Transparent,
			StrokeThickness = 10.0,
			Cursor = ((!flag) ? Cursors.SizeNS : Cursors.SizeWE),
			ToolTip = (flag ? $"Đoạn #{int_2 + 1}: kéo để dịch đoạn đứng sang trái/phải (đoạn kề tự nối theo)" : $"Đoạn #{int_2 + 1}: kéo để dịch đoạn lên/xuống (đoạn kề tự nối theo)")
		};
		line.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			if (e.ClickCount <= 1)
			{
				e.Handled = true;
				eISHAoprhmp(stairRebarLine_2, int_2, e.GetPosition((IInputElement)SJXHYUliBAr));
			}
		};
		((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(line);
	}

	private void eISHAoprhmp(StairRebarLine stairRebarLine_2, int int_2, Point point_0)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (stairRebarLine_2 == null || wKZHdltiLnZ == null)
		{
			return;
		}
		List<Curve> list = TPVHkQlMMPu(stairRebarLine_2);
		if (int_2 >= 0 && int_2 < list.Count)
		{
			xjMHFp85jJr = stairRebarLine_2;
			if (SelectedRebar != stairRebarLine_2)
			{
				SelectedRebar = stairRebarLine_2;
			}
			Curve curve = list[int_2];
			XYZ xyz_ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			IZMHdePPr1w = new K6WcK5Z08SRoESBRUffE
			{
				Kind = CanvasDragKind.Bar,
				rTXZ05JuTig = point_0,
				Rebar = stairRebarLine_2,
				FT9Z0uLLcv7 = int_2,
				NSLZ016YAyl = StairCurveHelper.K2xHtponyQG(xyz_, stairRebarLine_2.ViewNormal, stairRebarLine_2.ViewUp),
				lK6Z07tWD9F = stairRebarLine_2.VdWHpP1Ony2(int_2)
			};
			((UIElement)SJXHYUliBAr).CaptureMouse();
		}
	}

	private void P0JHAkchNvT()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		StairRebarSegment OQ9ZfzdXBtr = ctcHdmbcV1V;
		StairSectionInfo stairSectionInfo = wKZHdltiLnZ;
		if (OQ9ZfzdXBtr == null || stairSectionInfo == null || OQ9ZfzdXBtr.SectionIndex != stairSectionInfo.Index || !OQ9ZfzdXBtr.IsEnabled || !ShowDistributionRebar)
		{
			return;
		}
		foreach (StairRebarLine item in XrQHYrRx6mv.Where((StairRebarLine x) => x.SectionIndex == OQ9ZfzdXBtr.SectionIndex && x.IsTop == OQ9ZfzdXBtr.IsTop && x.IsEnabled && x.Curves != null))
		{
			foreach (Curve curf in item.Curves)
			{
				if (curf.Length < 125.0 / 381.0)
				{
					continue;
				}
				XYZ xYZ = znZHk6FxDje(item, curf);
				if (diYHA27aokA(item.SectionIndex, item.IsTop, curf) == OQ9ZfzdXBtr)
				{
					Point val = BlsHAEvRg4Z(curf.GetEndPoint(0) + xYZ);
					Point val2 = BlsHAEvRg4Z(curf.GetEndPoint(1) + xYZ);
					((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val.X * VSuHdMZdkxQ + KrvHd95s1ru,
						Y1 = YfwHdx4v2Au - val.Y * VSuHdMZdkxQ,
						X2 = val2.X * VSuHdMZdkxQ + KrvHd95s1ru,
						Y2 = YfwHdx4v2Au - val2.Y * VSuHdMZdkxQ,
						Stroke = Brushes.Yellow,
						StrokeThickness = 5.0,
						Opacity = 0.18,
						IsHitTestVisible = false
					});
					if (OQ9ZfzdXBtr.FcuHtfkOy1Y(curf, out var xyz_, out var xyz_2))
					{
						mEgHAALaUb8(OQ9ZfzdXBtr, curf, xYZ, BlsHAEvRg4Z(xyz_ + xYZ), bool_17: true);
						mEgHAALaUb8(OQ9ZfzdXBtr, curf, xYZ, BlsHAEvRg4Z(xyz_2 + xYZ), bool_17: false);
					}
				}
			}
		}
	}

	private void mEgHAALaUb8(StairRebarSegment stairRebarSegment_1, Curve curve_0, XYZ xyz_0, Point point_0, bool bool_17)
	{
		System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
		{
			Width = 10.0,
			Height = 10.0,
			Fill = Brushes.White,
			Stroke = Brushes.Magenta,
			StrokeThickness = 2.0,
			Cursor = Cursors.SizeWE,
			ToolTip = (bool_17 ? $"Kéo để bỏ bớt ĐẦU dải thép chấm (đang bỏ {stairRebarSegment_1.TrimStartMm:F0}mm)" : $"Kéo để bỏ bớt CUỐI dải thép chấm (đang bỏ {stairRebarSegment_1.TrimEndMm:F0}mm)")
		};
		Canvas.SetLeft(rectangle, point_0.X * VSuHdMZdkxQ + KrvHd95s1ru - 5.0);
		Canvas.SetTop(rectangle, YfwHdx4v2Au - point_0.Y * VSuHdMZdkxQ - 5.0);
		rectangle.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			e.Handled = true;
			IZMHdePPr1w = new K6WcK5Z08SRoESBRUffE
			{
				Kind = (bool_17 ? CanvasDragKind.TrimStart : CanvasDragKind.TrimEnd),
				rTXZ05JuTig = e.GetPosition((IInputElement)SJXHYUliBAr),
				lscZ0O7C4aR = stairRebarSegment_1,
				VteZ0q8ON5R = curve_0,
				SyrZ0gwAwYv = xyz_0,
				V3SZ0a2UwIV = stairRebarSegment_1.TrimStartMm,
				HokZ0K0OEtU = stairRebarSegment_1.TrimEndMm
			};
			((UIElement)SJXHYUliBAr).CaptureMouse();
		};
		((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(rectangle);
	}

	public void sgNHAFbecX1(Point point_0, ModifierKeys modifierKeys_0)
	{
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		K6WcK5Z08SRoESBRUffE iZMHdePPr1w = IZMHdePPr1w;
		if (iZMHdePPr1w == null || wKZHdltiLnZ == null || !(VSuHdMZdkxQ > 0.0))
		{
			return;
		}
		if (iZMHdePPr1w.Kind == CanvasDragKind.Bar)
		{
			XYZ source = wKZHdltiLnZ.ViewRight ?? XYZ.BasisX;
			XYZ source2 = wKZHdltiLnZ.ViewUp ?? XYZ.BasisZ;
			double num = iZMHdePPr1w.NSLZ016YAyl.DotProduct(source);
			double num2 = iZMHdePPr1w.NSLZ016YAyl.DotProduct(source2);
			double num3 = num * num + num2 * num2;
			if (num3 >= 1E-09)
			{
				double num4 = (point_0.X - iZMHdePPr1w.rTXZ05JuTig.X) / VSuHdMZdkxQ;
				double num5 = (0.0 - (point_0.Y - iZMHdePPr1w.rTXZ05JuTig.Y)) / VSuHdMZdkxQ;
				double num6 = (num4 * num + num5 * num2) / num3 * 304.8;
				iZMHdePPr1w.Rebar.nP9HpRAP1oa(iZMHdePPr1w.FT9Z0uLLcv7, Math.Round(iZMHdePPr1w.lK6Z07tWD9F + num6));
			}
			return;
		}
		Point val = BlsHAEvRg4Z(iZMHdePPr1w.VteZ0q8ON5R.GetEndPoint(0) + iZMHdePPr1w.SyrZ0gwAwYv);
		Point val2 = BlsHAEvRg4Z(iZMHdePPr1w.VteZ0q8ON5R.GetEndPoint(1) + iZMHdePPr1w.SyrZ0gwAwYv);
		double num7 = val2.X - val.X;
		double num8 = val2.Y - val.Y;
		double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
		if (num9 >= 1E-09)
		{
			Point val3 = HrbHAKMnTW8(point_0);
			double num10 = ((val3.X - val.X) * num7 + (val3.Y - val.Y) * num8) / num9;
			double num11 = num9 * 304.8;
			double num12 = iZMHdePPr1w.lscZ0O7C4aR.TrimStartMm;
			double num13 = iZMHdePPr1w.lscZ0O7C4aR.TrimEndMm;
			if (iZMHdePPr1w.Kind != CanvasDragKind.TrimStart)
			{
				num13 = Math.Max(0.0, Math.Min(num11 - num12 - 30.0, num11 - num10 * 304.8));
			}
			else
			{
				num12 = Math.Max(0.0, Math.Min(num11 - num13 - 30.0, num10 * 304.8));
			}
			iZMHdePPr1w.lscZ0O7C4aR.lO2Ht2HLiwa(Math.Round(num12 / 5.0) * 5.0, Math.Round(num13 / 5.0) * 5.0);
		}
	}

	public void MUNHAYJO2c8()
	{
		if (IZMHdePPr1w != null)
		{
			K6WcK5Z08SRoESBRUffE iZMHdePPr1w = IZMHdePPr1w;
			IZMHdePPr1w = null;
			if (iZMHdePPr1w.Kind == CanvasDragKind.Bar)
			{
				nnLHk0B58V0(iZMHdePPr1w.Rebar);
			}
			((UIElement)SJXHYUliBAr)?.ReleaseMouseCapture();
			UpdateCanvas();
		}
	}

	private void QnQHAdal6jl()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		K6WcK5Z08SRoESBRUffE iZMHdePPr1w = IZMHdePPr1w;
		if (iZMHdePPr1w != null && SJXHYUliBAr != null)
		{
			string text = ((iZMHdePPr1w.Kind != CanvasDragKind.Bar) ? $"Bỏ đầu {iZMHdePPr1w.lscZ0O7C4aR.TrimStartMm:F0} · bỏ cuối {iZMHdePPr1w.lscZ0O7C4aR.TrimEndMm:F0} mm" : $"Đoạn #{iZMHdePPr1w.FT9Z0uLLcv7 + 1} dịch ⟂ {iZMHdePPr1w.Rebar.VdWHpP1Ony2(iZMHdePPr1w.FT9Z0uLLcv7):+0;-0;0} mm");
			Point position = Mouse.GetPosition((IInputElement)SJXHYUliBAr);
			TextBlock element = new TextBlock
			{
				Text = text,
				Foreground = Brushes.White,
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				Padding = new Thickness(5.0, 2.0, 5.0, 2.0),
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(215, 20, 24, 32)),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, position.X + 14.0);
			Canvas.SetTop(element, position.Y + 14.0);
			((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
		}
	}

	internal XYZ EqMHApY0xlp(int int_2, XYZ xyz_0, XYZ xyz_1)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		StairSectionInfo stairSectionInfo = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == int_2);
		if (stairSectionInfo?.Profiles == null || stairSectionInfo.Profiles.Count == 0 || xyz_0 == null || xyz_1 == null)
		{
			return null;
		}
		XYZ xYZ = stairSectionInfo.ViewRight ?? XYZ.BasisX;
		XYZ xYZ2 = stairSectionInfo.ViewUp ?? XYZ.BasisZ;
		XYZ xyz_2 = stairSectionInfo.PickedStartPoint ?? xyz_0;
		List<(Point, Point)> list = new List<(Point, Point)>();
		foreach (Curve profile in stairSectionInfo.Profiles)
		{
			list.Add((zIKHAV0CO9U(profile.GetEndPoint(0), xyz_2, xYZ, xYZ2), zIKHAV0CO9U(profile.GetEndPoint(1), xyz_2, xYZ, xYZ2)));
		}
		Point val = zIKHAV0CO9U(xyz_0, xyz_2, xYZ, xYZ2);
		double num = xyz_1.DotProduct(xYZ);
		double num2 = xyz_1.DotProduct(xYZ2);
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-09)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = Q5hHkGpoSAD(val.X, val.Y, num4, num5, list, 10.0);
			double num7 = Q5hHkGpoSAD(val.X, val.Y, 0.0 - num4, 0.0 - num5, list, 10.0);
			bool flag = num6 < 1000000.0;
			bool flag2 = num7 < 1000000.0;
			int num8;
			if (!(flag & flag2))
			{
				if (flag)
				{
					num8 = 1;
				}
				else
				{
					if (!flag2)
					{
						return null;
					}
					num8 = -1;
				}
			}
			else
			{
				num8 = ((!(num6 < num7)) ? 1 : (-1));
			}
			XYZ xYZ3 = (xYZ * num4 + xYZ2 * num5) * num8;
			if (!(xYZ3.GetLength() >= 1E-09))
			{
				return null;
			}
			return xYZ3.Normalize();
		}
		return null;
	}

	private void yqTHAt7QBTQ(StairSectionInfo stairSectionInfo_3, Func<XYZ, Point> func_0, double double_4, double double_5, double double_6)
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		if (!ShowDistributionRebar || stairSectionInfo_3 == null || ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair == null)
		{
			return;
		}
		List<StairRebarLine> list = XrQHYrRx6mv.Where((StairRebarLine r) => r.SectionIndex == stairSectionInfo_3.Index).ToList();
		if (list.Count == 0)
		{
			return;
		}
		double double_7 = ((StairDetailingModel)mCeHYs6wqI3).SideCover / 304.8;
		double num = Math.Max(((StairDetailingModel)mCeHYs6wqI3).CurrentStair.DistBarSpacing, 10.0) / 304.8;
		List<StairRebarPathInfo> list2;
		try
		{
			list2 = StairSegmentClipHelper.eJtiFcoKDyw(this, list, double_7, VseHk1Q4aC4(), T5yHk74OUQq());
		}
		catch (Exception ex)
		{
			vJHHANGd4fA("DrawSectionDistDots loi: " + ex.Message);
			return;
		}
		foreach (StairRebarPathInfo item in list2)
		{
			StairRebarSegment yydZITbjS0l = item.Segment;
			bool flag = yydZITbjS0l != null && yydZITbjS0l == ctcHdmbcV1V;
			bool flag2 = SelectedRebar != null && item.Source != SelectedRebar;
			double opacity;
			if (flag)
			{
				opacity = 1.0;
			}
			else
			{
				opacity = ((!flag2) ? 1.0 : 0.22);
			}
			double num2 = ((!flag) ? 5.5 : 7.5);
			int num3 = Math.Max(1, (int)Math.Ceiling(item.PathLength / num - 1E-06));
			for (int num4 = 0; num4 <= num3; num4++)
			{
				XYZ arg = item.P1 + item.PathDir * (item.PathLength * (double)num4 / (double)num3);
				Point val = func_0(arg);
				System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
				{
					Width = num2,
					Height = num2,
					Fill = Brushes.Magenta,
					Stroke = ((!flag) ? Brushes.Black : Brushes.Yellow),
					StrokeThickness = ((!flag) ? 0.8 : 1.4),
					Opacity = opacity
				};
				if (yydZITbjS0l != null)
				{
					ellipse.Cursor = Cursors.Hand;
					ellipse.ToolTip = yydZITbjS0l.SegmentName + " - " + yydZITbjS0l.Layer + ": bấm để chọn, rồi kéo 2 nút vuông ở hai đầu để chỉnh phạm vi rải";
					ellipse.MouseLeftButtonDown += (object sender, MouseButtonEventArgs e) =>
					{
						e.Handled = true;
						SelectedDistSegment = yydZITbjS0l;
					};
				}
				Canvas.SetLeft(ellipse, val.X * double_4 + double_5 - num2 / 2.0);
				Canvas.SetTop(ellipse, double_6 - val.Y * double_4 - num2 / 2.0);
				((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(ellipse);
			}
		}
	}

	internal System.Windows.Media.Color CRUHAzHOTNe(StairRebarLine stairRebarLine_2)
	{
		if (stairRebarLine_2 == null)
		{
			return ttBHd3Z7Dgy;
		}
		if (!selHdZyZHVR)
		{
			if (stairRebarLine_2.IsTop)
			{
				return JCUHdT0nV2d;
			}
			return ttBHd3Z7Dgy;
		}
		int num = 0;
		foreach (StairRebarLine item in XrQHYrRx6mv)
		{
			if (item.SectionIndex == stairRebarLine_2.SectionIndex)
			{
				if (item == stairRebarLine_2)
				{
					break;
				}
				num++;
			}
		}
		return H5THdcN48jw[num % H5THdcN48jw.Length];
	}

	internal Brush iPrHFV3IE2n(StairRebarLine stairRebarLine_2)
	{
		object obj;
		if (stairRebarLine_2 != null)
		{
			obj = stairRebarLine_2.BarBrush;
			if (obj != null)
			{
				goto IL_001e;
			}
		}
		else
		{
			obj = null;
		}
		obj = new SolidColorBrush(CRUHAzHOTNe(stairRebarLine_2));
		goto IL_001e;
		IL_001e:
		return (Brush)obj;
	}

	private void OVVHFn6Bsa5()
	{
		foreach (StairRebarLine item in XrQHYrRx6mv.ToList())
		{
			SolidColorBrush solidColorBrush = new SolidColorBrush(CRUHAzHOTNe(item));
			((Freezable)solidColorBrush).Freeze();
			item.BarBrush = solidColorBrush;
		}
	}

	public double IBVHFsVUuuj()
	{
		return StairRebarUtils.oZAnteLNVcf(StairRebarUtils.qolntMdKUT6(T8FHYVx6KNK, ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair?.TreadBarDiameter), 10.0 / 381.0);
	}

	internal bool qofHFHLCHPq(int int_2)
	{
		StairSectionInfo ejoqVIHdWcbCWM2FeW1G_ = fT0HYjwjijg.Sections.FirstOrDefault((StairSectionInfo s) => s.Index == int_2);
		return vqfHFUI1GP7(ejoqVIHdWcbCWM2FeW1G_);
	}

	internal bool vqfHFUI1GP7(StairSectionInfo stairSectionInfo_3)
	{
		if (stairSectionInfo_3 != null)
		{
			string viewName = stairSectionInfo_3.ViewName;
			if (viewName != null && viewName.Contains("(3-Seg)"))
			{
				if (!stairSectionInfo_3.IsZigzag)
				{
					object obj = mCeHYs6wqI3;
					if (obj == null)
					{
						return false;
					}
					return ((StairDetailingModel)obj).CurrentStair?.IsZigzag == true;
				}
				return true;
			}
		}
		return false;
	}

	private List<StairZigzagRebarSet> gDdHFL0um9e()
	{
		StairInfo stairInfo2 = ((StairDetailingModel)mCeHYs6wqI3)?.CurrentStair;
		if (stairInfo2 != null)
		{
			try
			{
				return StairZigzagRebarBuilder.q02iYMGXfdI(stairInfo2, stairInfo2.HtSource, ((StairDetailingModel)mCeHYs6wqI3).SideCover, ((StairDetailingModel)mCeHYs6wqI3).TopCover, VseHk1Q4aC4(), T5yHk74OUQq(), mXyHFey0Hxn, stairInfo2.TreadBarCount, IBVHFsVUuuj());
			}
			catch (Exception ex)
			{
				vJHHANGd4fA("GetZigzagSets loi: " + ex.Message);
				return new List<StairZigzagRebarSet>();
			}
		}
		return new List<StairZigzagRebarSet>();
	}

	private StairSectionInfo jbaHFC5F11p(StairZigzagRebarSet e5Yx4GiFFcfxZ7jyRXE6_0)
	{
		return yTqHFixB4xr(e5Yx4GiFFcfxZ7jyRXE6_0.FrameIndex, e5Yx4GiFFcfxZ7jyRXE6_0.FirstInterval);
	}

	private StairSectionInfo yTqHFixB4xr(int int_2, int int_3)
	{
		List<StairSectionInfo> list = fT0HYjwjijg.Sections.Where((StairSectionInfo s) => vqfHFUI1GP7(s)).ToList();
		StairSectionInfo stairSectionInfo = list.FirstOrDefault((StairSectionInfo s) => s.FlightFirstInterval == int_3);
		if (stairSectionInfo == null)
		{
			if (int_2 < 0 || int_2 >= list.Count)
			{
				return null;
			}
			stairSectionInfo = list[int_2];
		}
		return stairSectionInfo;
	}

	internal IList<Curve> mXyHFey0Hxn(int int_2, int int_3)
	{
		return yTqHFixB4xr(int_2, int_3)?.Profiles;
	}

	private StairRebarLine uqZHFlZaYYf(StairZigzagRebarSet e5Yx4GiFFcfxZ7jyRXE6_0)
	{
		if (e5Yx4GiFFcfxZ7jyRXE6_0.ListOrdinal <= 0)
		{
			return null;
		}
		StairSectionInfo r3oZI8EU68j = jbaHFC5F11p(e5Yx4GiFFcfxZ7jyRXE6_0);
		if (r3oZI8EU68j != null)
		{
			return XrQHYrRx6mv.FirstOrDefault((StairRebarLine r) => r.SectionIndex == r3oZI8EU68j.Index && r.OrdinalInGroup == e5Yx4GiFFcfxZ7jyRXE6_0.ListOrdinal);
		}
		return null;
	}

	internal bool GTWHFMaAAPA(StairZigzagRebarSet e5Yx4GiFFcfxZ7jyRXE6_0)
	{
		if (e5Yx4GiFFcfxZ7jyRXE6_0.Kind != ZigzagSetKind.CornerBar)
		{
			return uqZHFlZaYYf(e5Yx4GiFFcfxZ7jyRXE6_0)?.IsEnabled ?? true;
		}
		StairSectionInfo BYEZI1rV6he = jbaHFC5F11p(e5Yx4GiFFcfxZ7jyRXE6_0);
		if (BYEZI1rV6he == null)
		{
			return true;
		}
		List<StairRebarLine> list = XrQHYrRx6mv.Where((StairRebarLine r) =>
		{
			if (r.SectionIndex != BYEZI1rV6he.Index)
			{
				return false;
			}
			return r.OrdinalInGroup == 1 || r.OrdinalInGroup == 2;
		}).ToList();
		if (list.Count == 0)
		{
			return true;
		}
		return list.Any((StairRebarLine r) => r.IsEnabled);
	}

	private System.Windows.Media.Color i9WHF9hZU81(StairZigzagRebarSet e5Yx4GiFFcfxZ7jyRXE6_0, out bool bool_17)
	{
		StairRebarLine stairRebarLine = uqZHFlZaYYf(e5Yx4GiFFcfxZ7jyRXE6_0);
		bool_17 = stairRebarLine != null && stairRebarLine == SelectedRebar;
		if (e5Yx4GiFFcfxZ7jyRXE6_0.UsesDistType)
		{
			return Colors.Magenta;
		}
		if (stairRebarLine == null)
		{
			return Colors.DeepSkyBlue;
		}
		return CRUHAzHOTNe(stairRebarLine);
	}

	private void d3xHFxrnF0E(StairSectionInfo stairSectionInfo_3, Func<XYZ, Point> func_0, double double_4, double double_5, double double_6)
	{
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		foreach (StairZigzagRebarSet item in gDdHFL0um9e())
		{
			if (jbaHFC5F11p(item) != stairSectionInfo_3 || !GTWHFMaAAPA(item))
			{
				continue;
			}
			System.Windows.Media.Color color = i9WHF9hZU81(item, out var bool_);
			bool flag = SelectedRebar != null && !bool_;
			if (item.Kind != ZigzagSetKind.CornerBar && item.Kind != ZigzagSetKind.TreadBar && item.Kind != ZigzagSetKind.LandingDistTop && item.Kind != ZigzagSetKind.LandingDistBot)
			{
				if (!ShowLongitudinalRebar && !bool_)
				{
					continue;
				}
				SolidColorBrush solidColorBrush = new SolidColorBrush((!bool_) ? color : System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 127));
				((Freezable)solidColorBrush).Freeze();
				foreach (Curve curf in item.Curves)
				{
					Point val = func_0(curf.GetEndPoint(0));
					Point val2 = func_0(curf.GetEndPoint(1));
					((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(new System.Windows.Shapes.Line
					{
						X1 = val.X * double_4 + double_5,
						Y1 = double_6 - val.Y * double_4,
						X2 = val2.X * double_4 + double_5,
						Y2 = double_6 - val2.Y * double_4,
						Stroke = solidColorBrush,
						StrokeThickness = ((!bool_) ? 2.0 : 3.2),
						Opacity = ((!flag) ? 1.0 : 0.28),
						IsHitTestVisible = false
					});
				}
			}
			else
			{
				if (!ShowDistributionRebar)
				{
					continue;
				}
				foreach (XYZ item2 in item.Y62iFdwLCf8())
				{
					Point val3 = func_0(item.Curves[0].GetEndPoint(0) + item2);
					double num;
					if (item.Kind == ZigzagSetKind.CornerBar)
					{
						num = 6.0;
					}
					else
					{
						num = ((item.Kind != ZigzagSetKind.TreadBar) ? 5.5 : 5.0);
					}
					System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
					{
						Width = num,
						Height = num,
						Fill = Brushes.Magenta,
						Stroke = Brushes.Black,
						StrokeThickness = 0.8,
						Opacity = ((!flag) ? 1.0 : 0.3),
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element, val3.X * double_4 + double_5 - num / 2.0);
					Canvas.SetTop(element, double_6 - val3.Y * double_4 - num / 2.0);
					((System.Windows.Controls.Panel)SJXHYUliBAr).Children.Add(element);
				}
			}
		}
	}

	private void qrdHFmNgZAe(Stair3DPreviewBuilder stair3DPreviewBuilder_0, double double_4, double double_5, int? nullable_2, ref int int_2, ref int int_3)
	{
		foreach (StairZigzagRebarSet item in gDdHFL0um9e())
		{
			if (!GTWHFMaAAPA(item))
			{
				continue;
			}
			StairSectionInfo stairSectionInfo = jbaHFC5F11p(item);
			System.Windows.Media.Color c = i9WHF9hZU81(item, out var bool_);
			bool dim = nullable_2.HasValue && stairSectionInfo != null && nullable_2.Value != stairSectionInfo.Index && !bool_;
			if ((item.UsesDistType && !ShowDistributionRebar) || (!item.UsesDistType && !ShowLongitudinalRebar && !bool_))
			{
				continue;
			}
			System.Windows.Media.Color color_ = ((!bool_) ? Dim(c, dim) : System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 127));
			double double_6;
			if (item.DiameterFt <= 1E-06)
			{
				if (item.UsesDistType)
				{
					double_6 = double_5;
				}
				else
				{
					double_6 = ((!bool_) ? double_4 : (double_4 * 1.6));
				}
			}
			else
			{
				double_6 = Math.Max(item.DiameterFt * 304.8 / 2.0, 3.0);
			}
			foreach (XYZ item2 in item.Y62iFdwLCf8())
			{
				foreach (Curve curf in item.Curves)
				{
					stair3DPreviewBuilder_0.XTpiFRB1wED(P3(curf.GetEndPoint(0) + item2), P3(curf.GetEndPoint(1) + item2), double_6, color_, (!item.UsesDistType) ? 8 : 6);
				}
				if (!item.UsesDistType)
				{
					int_2++;
				}
				else
				{
					int_3++;
				}
			}
		}
	}

	static StairDetailingViewModel()
	{
		WG2HFFsHJJm = uQ9HkcCLO52(0, byte.MaxValue, 127);
		bfXHYoKKajR = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "stair_rebar_debug.log");
		ONWHYzFiADF = Colors.OrangeRed;
		xNNHdVSjL4g = Colors.DeepSkyBlue;
		oBJHdnnWApY = Colors.Magenta;
		jKvHdscNyDD = System.Windows.Media.Color.FromRgb(0, byte.MaxValue, 127);
		SDEHdHBgu3C = System.Windows.Media.Color.FromArgb(46, 216, 200, 138);
		VgYHdU1Y5ja = Colors.Gold;
		CDgHdLuN7yw = System.Windows.Media.Color.FromArgb(60, byte.MaxValue, 140, 0);
		gJFHdCbwRC2 = Colors.DarkOrange;
		O3eHdiWsy3X = System.Windows.Media.Color.FromRgb(30, 33, 40);
		H5THdcN48jw = new System.Windows.Media.Color[10]
		{
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 82, 82),
			System.Windows.Media.Color.FromRgb(64, 169, byte.MaxValue),
			System.Windows.Media.Color.FromRgb(179, 136, byte.MaxValue),
			System.Windows.Media.Color.FromRgb(77, 225, 232),
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 138, 184),
			System.Windows.Media.Color.FromRgb(242, 242, 242),
			System.Windows.Media.Color.FromRgb(178, 224, 90),
			System.Windows.Media.Color.FromRgb(140, 158, byte.MaxValue),
			System.Windows.Media.Color.FromRgb(byte.MaxValue, 160, 112),
			System.Windows.Media.Color.FromRgb(192, 122, 106)
		};
		JCUHdT0nV2d = Colors.OrangeRed;
		ttBHd3Z7Dgy = Colors.DeepSkyBlue;
	}

	[CompilerGenerated]
	private bool oH8HFcccTRu(StairRebarLine stairRebarLine_2)
	{
		return stairRebarLine_2.OverrideKey == TguHYqegvsa;
	}

	[CompilerGenerated]
	private void a4tHFTeRbar(object object_5)
	{
		((Window)D8rHYLackZe)?.Hide();
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				Document document = activeUIDocument.Document;
				View W8IZ2nIKnrH = activeUIDocument.ActiveView;
				if (W8IZ2nIKnrH.ViewType == ViewType.Section || W8IZ2nIKnrH.ViewType == ViewType.Elevation || W8IZ2nIKnrH.ViewType == ViewType.Detail)
				{
					using (Transaction transaction = new Transaction(document, "Set Work Plane for Picking"))
					{
						transaction.Start();
						Plane plane = Plane.CreateByNormalAndOrigin(W8IZ2nIKnrH.ViewDirection, W8IZ2nIKnrH.Origin);
						SketchPlane sketchPlane = SketchPlane.Create(document, plane);
						W8IZ2nIKnrH.SketchPlane = sketchPlane;
						transaction.Commit();
					}
					List<XYZ> DevZ2sT5C74 = new List<XYZ>();
					int num = 1;
					try
					{
						SelectionPromptBanner.Show("VẼ THÉP CẦU THANG - CHỌN ĐIỂM", "Click liên tiếp các điểm dọc theo ĐƯỜNG ĐÁY (THỚ DƯỚI) từ đầu đến cuối.", "Nhấn ESC để hoàn tất. CHÚ Ý: KHÔNG pick vòng quanh toàn bộ đường bao sàn.");
						while (true)
						{
							XYZ item = activeUIDocument.Selection.PickPoint($"Chọn điểm {num} trên đường đáy bản thang (Nhấn ESC để kết thúc)");
							DevZ2sT5C74.Add(item);
							num++;
						}
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
					}
					if (DevZ2sT5C74.Count < 2)
					{
						TaskDialog.Show("HT Structural", "Vui lòng chọn ít nhất 2 điểm để tạo bản thang.");
					}
					else
					{
						object d8rHYLackZe = D8rHYLackZe;
						if (d8rHYLackZe != null)
						{
							((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
							{
								NBSHAhORPKU(DevZ2sT5C74, W8IZ2nIKnrH);
							}));
						}
					}
				}
				else
				{
					TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex3)
			{
				TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorSelectPoint + ex3.Message);
			}
			finally
			{
				object d8rHYLackZe2 = D8rHYLackZe;
				if (d8rHYLackZe2 != null)
				{
					((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
					{
						((Window)D8rHYLackZe).Show();
						((Window)D8rHYLackZe).Activate();
					}));
				}
			}
		});
	}

	[CompilerGenerated]
	private void PJ3HF3o9VvM(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			View W8IZ2nIKnrH = activeUIDocument.ActiveView;
			if (W8IZ2nIKnrH.ViewType == ViewType.Section || W8IZ2nIKnrH.ViewType == ViewType.Elevation || W8IZ2nIKnrH.ViewType == ViewType.Detail)
			{
				using (Transaction transaction = new Transaction(document, "Set Work Plane for Picking"))
				{
					transaction.Start();
					Plane plane = Plane.CreateByNormalAndOrigin(W8IZ2nIKnrH.ViewDirection, W8IZ2nIKnrH.Origin);
					SketchPlane sketchPlane = SketchPlane.Create(document, plane);
					W8IZ2nIKnrH.SketchPlane = sketchPlane;
					transaction.Commit();
				}
				List<XYZ> DevZ2sT5C74 = new List<XYZ>();
				int num = 1;
				try
				{
					SelectionPromptBanner.Show("VẼ THÉP CẦU THANG - CHỌN ĐIỂM", "Click liên tiếp các điểm dọc theo ĐƯỜNG ĐÁY (THỚ DƯỚI) từ đầu đến cuối.", "Nhấn ESC để hoàn tất. CHÚ Ý: KHÔNG pick vòng quanh toàn bộ đường bao sàn.");
					while (true)
					{
						XYZ item = activeUIDocument.Selection.PickPoint($"Chọn điểm {num} trên đường đáy bản thang (Nhấn ESC để kết thúc)");
						DevZ2sT5C74.Add(item);
						num++;
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (DevZ2sT5C74.Count < 2)
				{
					TaskDialog.Show("HT Structural", "Vui lòng chọn ít nhất 2 điểm để tạo bản thang.");
					return;
				}
				object d8rHYLackZe = D8rHYLackZe;
				if (d8rHYLackZe != null)
				{
					((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
					{
						NBSHAhORPKU(DevZ2sT5C74, W8IZ2nIKnrH);
					}));
				}
			}
			else
			{
				TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorSelectPoint + ex3.Message);
		}
		finally
		{
			object d8rHYLackZe2 = D8rHYLackZe;
			if (d8rHYLackZe2 != null)
			{
				((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
				{
					((Window)D8rHYLackZe).Show();
					((Window)D8rHYLackZe).Activate();
				}));
			}
		}
	}

	[CompilerGenerated]
	private void k8aHFZbvRCU()
	{
		((Window)D8rHYLackZe).Show();
		((Window)D8rHYLackZe).Activate();
	}

	[CompilerGenerated]
	private void tuwHFPeMZx9(object object_5)
	{
		fT0HYjwjijg.Sections.Clear();
		iVKHY6L9qja.Clear();
		vkOHY0ESRKy.Clear();
		vncHYXneAt6.Clear();
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void GjIHFR4GKsO(object object_5)
	{
		if (SelectedView == null)
		{
			return;
		}
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				if (activeUIDocument.Document.GetElement(SelectedView.Id) is View activeView)
				{
					activeUIDocument.ActiveView = activeView;
				}
			}
			catch (Exception ex)
			{
				TaskDialog.Show("HT Error", "Không thể chuyển view: " + ex.Message);
			}
		});
	}

	[CompilerGenerated]
	private void shxHFJMmf7g(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument.Document.GetElement(SelectedView.Id) is View activeView)
			{
				activeUIDocument.ActiveView = activeView;
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Error", "Không thể chuyển view: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void SJoHFDnP17U(object object_5)
	{
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				Document document = uiapplication_0.ActiveUIDocument.Document;
				if (Model.CurrentStair != null)
				{
					string text = F0IHokL13PQ();
					if (!string.IsNullOrEmpty(text))
					{
						TaskDialog.Show("HT Structural", text);
					}
					StairDetailingCommand.jVjURv1lcyw(document, this, Model.CurrentStair);
					object d8rHYLackZe = D8rHYLackZe;
					if (d8rHYLackZe != null)
					{
						((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
						{
							((Window)D8rHYLackZe).Close();
						}));
					}
				}
			}
			catch (Exception ex)
			{
				TaskDialog.Show("HT Error", "Lỗi khi tạo thép: " + ex.Message);
			}
		});
	}

	[CompilerGenerated]
	private void c1bHFbATs4L(UIApplication uiapplication_0)
	{
		try
		{
			Document document = uiapplication_0.ActiveUIDocument.Document;
			if (Model.CurrentStair == null)
			{
				return;
			}
			string text = F0IHokL13PQ();
			if (!string.IsNullOrEmpty(text))
			{
				TaskDialog.Show("HT Structural", text);
			}
			StairDetailingCommand.jVjURv1lcyw(document, this, Model.CurrentStair);
			object d8rHYLackZe = D8rHYLackZe;
			if (d8rHYLackZe != null)
			{
				((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
				{
					((Window)D8rHYLackZe).Close();
				}));
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Error", "Lỗi khi tạo thép: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void FecHFvGqA9T()
	{
		((Window)D8rHYLackZe).Close();
	}

	[CompilerGenerated]
	private void oeUHFBnB97t(object object_5)
	{
		if (SelectedSection != null)
		{
			fT0HYjwjijg.Sections.Remove(SelectedSection);
			for (int i = 0; i < fT0HYjwjijg.Sections.Count; i++)
			{
				fT0HYjwjijg.Sections[i].Index = i;
			}
			eMnHkgSd3BH();
		}
	}

	[CompilerGenerated]
	private void ITVHFGFBdMg(object object_5)
	{
		if (object_5 is StairRebarSegmentItem item)
		{
			iVKHY6L9qja.Remove(item);
			UpdateCanvas();
		}
	}

	[CompilerGenerated]
	private void HvTHFhy1Vc8(object object_5)
	{
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				Document W0vZ2Ly5sEe = activeUIDocument.Document;
				View P0qZ2C8qxPq = activeUIDocument.ActiveView;
				object d8rHYLackZe = D8rHYLackZe;
				if (d8rHYLackZe != null)
				{
					((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
					{
						((object)null).nV4URIOG2yN(W0vZ2Ly5sEe, this, P0qZ2C8qxPq);
					}));
				}
			}
			catch (Exception ex)
			{
				TaskDialog.Show("HT Error", "Lỗi khi quét tự động: " + ex.Message);
			}
		});
	}

	[CompilerGenerated]
	private void wlAHFw8V3Uj(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document W0vZ2Ly5sEe = activeUIDocument.Document;
			View P0qZ2C8qxPq = activeUIDocument.ActiveView;
			object d8rHYLackZe = D8rHYLackZe;
			if (d8rHYLackZe != null)
			{
				((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
				{
					((object)null).nV4URIOG2yN(W0vZ2Ly5sEe, this, P0qZ2C8qxPq);
				}));
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("HT Error", "Lỗi khi quét tự động: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void uBPHFQ4kLwl(object object_5)
	{
		if (SelectedSection == null)
		{
			TaskDialog.Show("HT Structural", "Vui lòng chọn một section trong danh sách trước khi pick bề rộng.");
			return;
		}
		((Window)D8rHYLackZe)?.Hide();
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				StairInfo currentStair = Model.CurrentStair;
				if (currentStair != null)
				{
					StairDetailingCommand.oWLURrek2yl(activeUIDocument, currentStair.StairElement);
					Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Edge, "Chọn cạnh bề rộng vế thang");
					Edge edge = currentStair.StairElement.GetGeometryObjectFromReference(reference) as Edge;
					if (edge != null)
					{
						Curve curve = edge.AsCurve();
						XYZ TYOZ29XUHh6 = curve.GetEndPoint(0);
						XYZ lSKZ2xmgPRf = curve.GetEndPoint(1);
						double eiSZ2lfeIUL = TYOZ29XUHh6.DistanceTo(lSKZ2xmgPRf) * 304.8;
						XYZ nvRZ2MjpHbJ = (TYOZ29XUHh6 + lSKZ2xmgPRf) / 2.0;
						object d8rHYLackZe = D8rHYLackZe;
						if (d8rHYLackZe != null)
						{
							((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
							{
								SelectedSection.Width = eiSZ2lfeIUL;
								SelectedSection.WidthCenterPoint = nvRZ2MjpHbJ;
								SelectedSection.WidthEdgeStart = TYOZ29XUHh6;
								SelectedSection.WidthEdgeEnd = lSKZ2xmgPRf;
								eMnHkgSd3BH();
								TaskDialog.Show("HT Structural", $"Đã xác định bề rộng cho {SelectedSection.Name}: {eiSZ2lfeIUL:F0} mm");
							}));
						}
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				TaskDialog.Show("HT Error", "Lỗi khi pick: " + ex2.Message);
			}
			finally
			{
				object d8rHYLackZe2 = D8rHYLackZe;
				if (d8rHYLackZe2 != null)
				{
					((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
					{
						((Window)D8rHYLackZe).Show();
						((Window)D8rHYLackZe).Activate();
					}));
				}
			}
		});
	}

	[CompilerGenerated]
	private void WZCHF6iILrB(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			StairInfo currentStair = Model.CurrentStair;
			if (currentStair == null)
			{
				return;
			}
			StairDetailingCommand.oWLURrek2yl(activeUIDocument, currentStair.StairElement);
			Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Edge, "Chọn cạnh bề rộng vế thang");
			Edge edge = currentStair.StairElement.GetGeometryObjectFromReference(reference) as Edge;
			if (!(edge != null))
			{
				return;
			}
			Curve curve = edge.AsCurve();
			XYZ TYOZ29XUHh6 = curve.GetEndPoint(0);
			XYZ lSKZ2xmgPRf = curve.GetEndPoint(1);
			double eiSZ2lfeIUL = TYOZ29XUHh6.DistanceTo(lSKZ2xmgPRf) * 304.8;
			XYZ nvRZ2MjpHbJ = (TYOZ29XUHh6 + lSKZ2xmgPRf) / 2.0;
			object d8rHYLackZe = D8rHYLackZe;
			if (d8rHYLackZe != null)
			{
				((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
				{
					SelectedSection.Width = eiSZ2lfeIUL;
					SelectedSection.WidthCenterPoint = nvRZ2MjpHbJ;
					SelectedSection.WidthEdgeStart = TYOZ29XUHh6;
					SelectedSection.WidthEdgeEnd = lSKZ2xmgPRf;
					eMnHkgSd3BH();
					TaskDialog.Show("HT Structural", $"Đã xác định bề rộng cho {SelectedSection.Name}: {eiSZ2lfeIUL:F0} mm");
				}));
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("HT Error", "Lỗi khi pick: " + ex2.Message);
		}
		finally
		{
			object d8rHYLackZe2 = D8rHYLackZe;
			if (d8rHYLackZe2 != null)
			{
				((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
				{
					((Window)D8rHYLackZe).Show();
					((Window)D8rHYLackZe).Activate();
				}));
			}
		}
	}

	[CompilerGenerated]
	private void nYaHFrULTdU()
	{
		((Window)D8rHYLackZe).Show();
		((Window)D8rHYLackZe).Activate();
	}

	[CompilerGenerated]
	private void UDyHFXR83yU(object object_5)
	{
		((Window)D8rHYLackZe)?.Hide();
		SPaHYHSBBXc.qYgiAdsCPFA((UIApplication uiapplication_0) =>
		{
			try
			{
				UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
				Document document = activeUIDocument.Document;
				View rS0Z2cPnYRP = activeUIDocument.ActiveView;
				StairInfo currentStair = Model.CurrentStair;
				if (currentStair != null)
				{
					if (rS0Z2cPnYRP.ViewType == ViewType.Section || rS0Z2cPnYRP.ViewType == ViewType.Elevation || rS0Z2cPnYRP.ViewType == ViewType.Detail)
					{
						using (Transaction transaction = new Transaction(document, "Set Work Plane for Point Picking"))
						{
							transaction.Start();
							Plane plane = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
							SketchPlane sketchPlane = SketchPlane.Create(document, plane);
							rS0Z2cPnYRP.SketchPlane = sketchPlane;
							transaction.Commit();
						}
						TaskDialog.Show("HT Structural", "Pick 4 điểm trên bản thang (lớp dưới) để xác định 3 đoạn:\n• Điểm 1: Góc trái chiếu nghỉ\n• Điểm 2: Góc phải chiếu nghỉ (= góc dưới đứng)\n• Điểm 3: Góc trên đứng (= góc dưới bản xiên)\n• Điểm 4: Góc trên bản xiên\n\nTool sẽ tự động quét hình học để tạo cả 2 lớp thép.");
						XYZ MtoZ2bM1Vrt = activeUIDocument.Selection.PickPoint("Pick điểm 1 - Góc trái chiếu nghỉ");
						XYZ Tt2Z2vhLLFP = activeUIDocument.Selection.PickPoint("Pick điểm 2 - Góc phải chiếu nghỉ");
						XYZ SMyZ2BPeZHo = activeUIDocument.Selection.PickPoint("Pick điểm 3 - Góc trên đứng");
						XYZ y0cZ2GK6APT = activeUIDocument.Selection.PickPoint("Pick điểm 4 - Góc trên bản xiên");
						List<Curve> list = new List<Curve>
						{
							Autodesk.Revit.DB.Line.CreateBound(MtoZ2bM1Vrt, Tt2Z2vhLLFP),
							Autodesk.Revit.DB.Line.CreateBound(Tt2Z2vhLLFP, SMyZ2BPeZHo),
							Autodesk.Revit.DB.Line.CreateBound(SMyZ2BPeZHo, y0cZ2GK6APT)
						};
						Plane IEsZ2Ja4KfT = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
						XYZ[] source = new XYZ[4] { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT };
						double Np9Z2PjgLyy = source.Min((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
						double JfdZ2RehF5O = source.Max((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
						List<Curve> list2 = uWdHkYM2x5m(currentStair.StairElement, IEsZ2Ja4KfT);
						List<Curve> LLtZ2D1NUir;
						if (list2 == null || list2.Count < 6)
						{
							StairInfo currentStair2 = Model.CurrentStair;
							double num = ((currentStair2 == null) ? 0.5 : (currentStair2.Thickness / 304.8));
							LLtZ2D1NUir = new List<Curve>();
							List<(XYZ, XYZ, XYZ)> list3 = new List<(XYZ, XYZ, XYZ)>();
							foreach (Curve item2 in list)
							{
								XYZ xYZ = (item2.GetEndPoint(1) - item2.GetEndPoint(0)).Normalize();
								XYZ xYZ2 = ((!(Math.Abs(xYZ.DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num) : (rS0Z2cPnYRP.UpDirection * num));
								list3.Add((item2.GetEndPoint(0) + xYZ2, item2.GetEndPoint(1) + xYZ2, xYZ));
							}
							for (int num2 = 0; num2 < list3.Count - 1; num2++)
							{
								(XYZ, XYZ, XYZ) tuple = list3[num2];
								(XYZ, XYZ, XYZ) tuple2 = list3[num2 + 1];
								XYZ xYZ3 = arUHF2N5NBJ(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
								if (xYZ3 != null)
								{
									list3[num2] = (tuple.Item1, xYZ3, tuple.Item3);
									list3[num2 + 1] = (xYZ3, tuple2.Item2, tuple2.Item3);
								}
							}
							for (int num3 = 0; num3 < list.Count; num3++)
							{
								LLtZ2D1NUir.Add(list[num3]);
								(XYZ, XYZ, XYZ) tuple3 = list3[num3];
								if (tuple3.Item1.DistanceTo(tuple3.Item2) > 0.01)
								{
									LLtZ2D1NUir.Add(Autodesk.Revit.DB.Line.CreateBound(tuple3.Item1, tuple3.Item2));
								}
							}
						}
						else
						{
							LLtZ2D1NUir = list2.Where((Curve c) =>
							{
								double num6 = (c.GetEndPoint(0).DotProduct(rS0Z2cPnYRP.RightDirection) + c.GetEndPoint(1).DotProduct(rS0Z2cPnYRP.RightDirection)) / 2.0;
								return !(num6 < Np9Z2PjgLyy - 0.5) && num6 <= JfdZ2RehF5O + 0.5;
							}).ToList();
							if (LLtZ2D1NUir.Count < 4)
							{
								LLtZ2D1NUir = new List<Curve>(list);
								StairInfo currentStair3 = Model.CurrentStair;
								double num4 = ((currentStair3 != null) ? (currentStair3.Thickness / 304.8) : 0.5);
								foreach (Curve item3 in list)
								{
									XYZ xYZ4 = ((!(Math.Abs((item3.GetEndPoint(1) - item3.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num4) : (rS0Z2cPnYRP.UpDirection * num4));
									Autodesk.Revit.DB.Line item = Autodesk.Revit.DB.Line.CreateBound(item3.GetEndPoint(0) + xYZ4, item3.GetEndPoint(1) + xYZ4);
									LLtZ2D1NUir.Add(item);
								}
							}
						}
						List<string> m4qZ2hiVdFd = new List<string>();
						foreach (Curve item4 in list)
						{
							double num5 = Math.Abs((item4.GetEndPoint(1) - item4.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection));
							if (num5 >= 0.1)
							{
								if (num5 <= 0.9)
								{
									m4qZ2hiVdFd.Add("Sloped");
								}
								else
								{
									m4qZ2hiVdFd.Add("Vertical");
								}
							}
							else
							{
								m4qZ2hiVdFd.Add("Landing");
							}
						}
						object d8rHYLackZe = D8rHYLackZe;
						if (d8rHYLackZe != null)
						{
							((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
							{
								StairSectionInfo stairSectionInfo = new StairSectionInfo
								{
									Index = GeometryInfo.Sections.Count,
									ViewName = rS0Z2cPnYRP.Name + " (3-Seg)",
									PickedStartPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (Np9Z2PjgLyy - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
									PickedEndPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (JfdZ2RehF5O - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
									ViewNormal = rS0Z2cPnYRP.ViewDirection,
									ViewRight = rS0Z2cPnYRP.RightDirection,
									ViewUp = rS0Z2cPnYRP.UpDirection,
									CuttingPlane = IEsZ2Ja4KfT,
									Profiles = LLtZ2D1NUir,
									PickedPoints = new List<XYZ> { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT }
								};
								GeometryInfo.Sections.Add(stairSectionInfo);
								SelectedSection = stairSectionInfo;
								eMnHkgSd3BH();
								string value = string.Join(" → ", m4qZ2hiVdFd);
								TaskDialog.Show("HT Structural", $"Đã thêm section 3 đoạn: {value}\nTổng số curves: {LLtZ2D1NUir.Count} (cả lớp trên và dưới)");
							}));
						}
					}
					else
					{
						TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
					}
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			catch (Exception ex2)
			{
				TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex2.Message);
			}
			finally
			{
				object d8rHYLackZe2 = D8rHYLackZe;
				if (d8rHYLackZe2 != null)
				{
					((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
					{
						((Window)D8rHYLackZe).Show();
						((Window)D8rHYLackZe).Activate();
					}));
				}
			}
		});
	}

	[CompilerGenerated]
	private void Yk3HF0Jt42o(UIApplication uiapplication_0)
	{
		try
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			View rS0Z2cPnYRP = activeUIDocument.ActiveView;
			StairInfo currentStair = Model.CurrentStair;
			if (currentStair == null)
			{
				return;
			}
			if (rS0Z2cPnYRP.ViewType == ViewType.Section || rS0Z2cPnYRP.ViewType == ViewType.Elevation || rS0Z2cPnYRP.ViewType == ViewType.Detail)
			{
				using (Transaction transaction = new Transaction(document, "Set Work Plane for Point Picking"))
				{
					transaction.Start();
					Plane plane = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
					SketchPlane sketchPlane = SketchPlane.Create(document, plane);
					rS0Z2cPnYRP.SketchPlane = sketchPlane;
					transaction.Commit();
				}
				TaskDialog.Show("HT Structural", "Pick 4 điểm trên bản thang (lớp dưới) để xác định 3 đoạn:\n• Điểm 1: Góc trái chiếu nghỉ\n• Điểm 2: Góc phải chiếu nghỉ (= góc dưới đứng)\n• Điểm 3: Góc trên đứng (= góc dưới bản xiên)\n• Điểm 4: Góc trên bản xiên\n\nTool sẽ tự động quét hình học để tạo cả 2 lớp thép.");
				XYZ MtoZ2bM1Vrt = activeUIDocument.Selection.PickPoint("Pick điểm 1 - Góc trái chiếu nghỉ");
				XYZ Tt2Z2vhLLFP = activeUIDocument.Selection.PickPoint("Pick điểm 2 - Góc phải chiếu nghỉ");
				XYZ SMyZ2BPeZHo = activeUIDocument.Selection.PickPoint("Pick điểm 3 - Góc trên đứng");
				XYZ y0cZ2GK6APT = activeUIDocument.Selection.PickPoint("Pick điểm 4 - Góc trên bản xiên");
				List<Curve> list = new List<Curve>
				{
					Autodesk.Revit.DB.Line.CreateBound(MtoZ2bM1Vrt, Tt2Z2vhLLFP),
					Autodesk.Revit.DB.Line.CreateBound(Tt2Z2vhLLFP, SMyZ2BPeZHo),
					Autodesk.Revit.DB.Line.CreateBound(SMyZ2BPeZHo, y0cZ2GK6APT)
				};
				Plane IEsZ2Ja4KfT = Plane.CreateByNormalAndOrigin(rS0Z2cPnYRP.ViewDirection, rS0Z2cPnYRP.Origin);
				XYZ[] source = new XYZ[4] { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT };
				double Np9Z2PjgLyy = source.Min((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
				double JfdZ2RehF5O = source.Max((XYZ p) => p.DotProduct(rS0Z2cPnYRP.RightDirection));
				List<Curve> list2 = uWdHkYM2x5m(currentStair.StairElement, IEsZ2Ja4KfT);
				List<Curve> LLtZ2D1NUir;
				if (list2 == null || list2.Count < 6)
				{
					StairInfo currentStair2 = Model.CurrentStair;
					double num = ((currentStair2 == null) ? 0.5 : (currentStair2.Thickness / 304.8));
					LLtZ2D1NUir = new List<Curve>();
					List<(XYZ, XYZ, XYZ)> list3 = new List<(XYZ, XYZ, XYZ)>();
					foreach (Curve item2 in list)
					{
						XYZ xYZ = (item2.GetEndPoint(1) - item2.GetEndPoint(0)).Normalize();
						XYZ xYZ2 = ((!(Math.Abs(xYZ.DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num) : (rS0Z2cPnYRP.UpDirection * num));
						list3.Add((item2.GetEndPoint(0) + xYZ2, item2.GetEndPoint(1) + xYZ2, xYZ));
					}
					for (int num2 = 0; num2 < list3.Count - 1; num2++)
					{
						(XYZ, XYZ, XYZ) tuple = list3[num2];
						(XYZ, XYZ, XYZ) tuple2 = list3[num2 + 1];
						XYZ xYZ3 = arUHF2N5NBJ(tuple.Item1, tuple.Item3, tuple2.Item1, tuple2.Item3);
						if (xYZ3 != null)
						{
							list3[num2] = (tuple.Item1, xYZ3, tuple.Item3);
							list3[num2 + 1] = (xYZ3, tuple2.Item2, tuple2.Item3);
						}
					}
					for (int num3 = 0; num3 < list.Count; num3++)
					{
						LLtZ2D1NUir.Add(list[num3]);
						(XYZ, XYZ, XYZ) tuple3 = list3[num3];
						if (tuple3.Item1.DistanceTo(tuple3.Item2) > 0.01)
						{
							LLtZ2D1NUir.Add(Autodesk.Revit.DB.Line.CreateBound(tuple3.Item1, tuple3.Item2));
						}
					}
				}
				else
				{
					LLtZ2D1NUir = list2.Where((Curve c) =>
					{
						double num6 = (c.GetEndPoint(0).DotProduct(rS0Z2cPnYRP.RightDirection) + c.GetEndPoint(1).DotProduct(rS0Z2cPnYRP.RightDirection)) / 2.0;
						return !(num6 < Np9Z2PjgLyy - 0.5) && num6 <= JfdZ2RehF5O + 0.5;
					}).ToList();
					if (LLtZ2D1NUir.Count < 4)
					{
						LLtZ2D1NUir = new List<Curve>(list);
						StairInfo currentStair3 = Model.CurrentStair;
						double num4 = ((currentStair3 != null) ? (currentStair3.Thickness / 304.8) : 0.5);
						foreach (Curve item3 in list)
						{
							XYZ xYZ4 = ((!(Math.Abs((item3.GetEndPoint(1) - item3.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection)) <= 0.8)) ? (rS0Z2cPnYRP.RightDirection * num4) : (rS0Z2cPnYRP.UpDirection * num4));
							Autodesk.Revit.DB.Line item = Autodesk.Revit.DB.Line.CreateBound(item3.GetEndPoint(0) + xYZ4, item3.GetEndPoint(1) + xYZ4);
							LLtZ2D1NUir.Add(item);
						}
					}
				}
				List<string> m4qZ2hiVdFd = new List<string>();
				foreach (Curve item4 in list)
				{
					double num5 = Math.Abs((item4.GetEndPoint(1) - item4.GetEndPoint(0)).Normalize().DotProduct(rS0Z2cPnYRP.UpDirection));
					if (num5 >= 0.1)
					{
						if (num5 <= 0.9)
						{
							m4qZ2hiVdFd.Add("Sloped");
						}
						else
						{
							m4qZ2hiVdFd.Add("Vertical");
						}
					}
					else
					{
						m4qZ2hiVdFd.Add("Landing");
					}
				}
				object d8rHYLackZe = D8rHYLackZe;
				if (d8rHYLackZe != null)
				{
					((DispatcherObject)d8rHYLackZe).Dispatcher.Invoke((Action)(() =>
					{
						StairSectionInfo stairSectionInfo = new StairSectionInfo
						{
							Index = GeometryInfo.Sections.Count,
							ViewName = rS0Z2cPnYRP.Name + " (3-Seg)",
							PickedStartPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (Np9Z2PjgLyy - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
							PickedEndPoint = rS0Z2cPnYRP.Origin + rS0Z2cPnYRP.RightDirection * (JfdZ2RehF5O - rS0Z2cPnYRP.Origin.DotProduct(rS0Z2cPnYRP.RightDirection)),
							ViewNormal = rS0Z2cPnYRP.ViewDirection,
							ViewRight = rS0Z2cPnYRP.RightDirection,
							ViewUp = rS0Z2cPnYRP.UpDirection,
							CuttingPlane = IEsZ2Ja4KfT,
							Profiles = LLtZ2D1NUir,
							PickedPoints = new List<XYZ> { MtoZ2bM1Vrt, Tt2Z2vhLLFP, SMyZ2BPeZHo, y0cZ2GK6APT }
						};
						GeometryInfo.Sections.Add(stairSectionInfo);
						SelectedSection = stairSectionInfo;
						eMnHkgSd3BH();
						string value = string.Join(" → ", m4qZ2hiVdFd);
						TaskDialog.Show("HT Structural", $"Đã thêm section 3 đoạn: {value}\nTổng số curves: {LLtZ2D1NUir.Count} (cả lớp trên và dưới)");
					}));
				}
			}
			else
			{
				TaskDialog.Show("HT Structural", Strings.Common_Msg_PleaseOpenSectionView);
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("HT Error", Strings.Common_Msg_ErrorPrefix + ": " + ex2.Message);
		}
		finally
		{
			object d8rHYLackZe2 = D8rHYLackZe;
			if (d8rHYLackZe2 != null)
			{
				((DispatcherObject)d8rHYLackZe2).Dispatcher.Invoke((Action)(() =>
				{
					((Window)D8rHYLackZe).Show();
					((Window)D8rHYLackZe).Activate();
				}));
			}
		}
	}

	[CompilerGenerated]
	internal static XYZ arUHF2N5NBJ(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double z = xyz_1.Z;
		double x2 = xyz_3.X;
		double y2 = xyz_3.Y;
		double z2 = xyz_3.Z;
		double num = xyz_2.X - xyz_0.X;
		double num2 = xyz_2.Y - xyz_0.Y;
		double num3 = xyz_2.Z - xyz_0.Z;
		double num4 = x * y2 - y * x2;
		if (Math.Abs(num4) >= 1E-10)
		{
			return xyz_0 + xyz_1 * ((num * y2 - num2 * x2) / num4);
		}
		num4 = x * z2 - z * x2;
		if (!(Math.Abs(num4) >= 1E-10))
		{
			num4 = y * z2 - z * y2;
			if (!(Math.Abs(num4) >= 1E-10))
			{
				return null;
			}
			return xyz_0 + xyz_1 * ((num2 * z2 - num3 * y2) / num4);
		}
		return xyz_0 + xyz_1 * ((num * z2 - num3 * x2) / num4);
	}

	[CompilerGenerated]
	private void RmiHFfq83gl()
	{
		((Window)D8rHYLackZe).Show();
		((Window)D8rHYLackZe).Activate();
	}

	[CompilerGenerated]
	private void nDOHFImAFZd(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SideCover" || e.PropertyName == "NeoLength")
		{
			eMnHkgSd3BH();
			return;
		}
		if (!(e.PropertyName == "CurrentStair"))
		{
			UpdateCanvas();
			return;
		}
		xMyHkSuYwno();
		UpdateCanvas();
	}

	[CompilerGenerated]
	private bool tnHHFyvpIYc(object object_5)
	{
		if (SelectedSection == null)
		{
			return true;
		}
		if (object_5 is StairRebarSegment stairRebarSegment2)
		{
			return stairRebarSegment2.SectionIndex == SelectedSection.Index;
		}
		return true;
	}

	[CompilerGenerated]
	private bool OBXHFS8BNc5(object object_5)
	{
		if (SelectedSection != null)
		{
			if (object_5 is StairRebarLine stairRebarLine)
			{
				return stairRebarLine.SectionIndex == SelectedSection.Index;
			}
			return true;
		}
		return true;
	}

	[CompilerGenerated]
	private void O9SHFW51Dgv(object object_5)
	{
		eMnHkgSd3BH();
	}

	[CompilerGenerated]
	private void TXuHF8ZVcGD(object object_5)
	{
		StairRebarLine selectedRebar = SelectedRebar;
		if (selectedRebar != null)
		{
			selectedRebar.tcuHpwU3R1L(null);
			e8LHYOnnA28.Remove(selectedRebar.OverrideKey);
			UpdateCanvas();
		}
	}

	[CompilerGenerated]
	private void oYnHF5RffEp(object object_5)
	{
		StairRebarLine selectedRebar = SelectedRebar;
		if (selectedRebar != null)
		{
			StairRebarOverride stairRebarOverride2 = selectedRebar.CTSHpQHFa2j();
			stairRebarOverride2.BendFlipStart = !stairRebarOverride2.BendFlipStart;
			stairRebarOverride2.BendFlipEnd = !stairRebarOverride2.BendFlipEnd;
			selectedRebar.tcuHpwU3R1L(stairRebarOverride2);
			nnLHk0B58V0(selectedRebar);
			UpdateCanvas();
		}
	}

	[CompilerGenerated]
	private void mVNHFuZuMQ0(object object_5)
	{
		StairRebarLine TbIZ26Hn8jA = SelectedRebar;
		if (TbIZ26Hn8jA == null)
		{
			return;
		}
		StairRebarOverride mNMScOHt3Ve0XK8RmmRl_ = TbIZ26Hn8jA.CTSHpQHFa2j();
		foreach (StairRebarLine item in XrQHYrRx6mv.Where((StairRebarLine x) => x.SectionIndex == TbIZ26Hn8jA.SectionIndex && x.IsTop == TbIZ26Hn8jA.IsTop))
		{
			if (item != TbIZ26Hn8jA)
			{
				item.tcuHpwU3R1L(mNMScOHt3Ve0XK8RmmRl_);
				nnLHk0B58V0(item);
			}
		}
		UpdateCanvas();
	}

	[CompilerGenerated]
	private void LNNHF12KOfw(object object_5)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (D8rHYLackZe is StairDetailingWindow stairDetailingWindow2)
		{
			if (Is3DMode)
			{
				stairDetailingWindow2.Stair3DView?.rGSiFX2lXQY();
				return;
			}
			stairDetailingWindow2.epBsfLexmb1.Matrix = Matrix.Identity;
			xjMHFp85jJr = null;
		}
	}

	[CompilerGenerated]
	private void vEEHF7dniAe(object object_5)
	{
		e8LHYOnnA28.Clear();
		foreach (StairRebarLine item in XrQHYrRx6mv)
		{
			item.tcuHpwU3R1L(null);
		}
		UpdateCanvas();
	}

	[CompilerGenerated]
	private bool XrFHFOkLJvV(ElementId elementId_1)
	{
		return T8FHYVx6KNK.GetElement(elementId_1) is ViewSheet;
	}

	[CompilerGenerated]
	private View kvFHFqGUVeZ(ElementId elementId_1)
	{
		return T8FHYVx6KNK.GetElement(elementId_1) as View;
	}

	[CompilerGenerated]
	private bool jBlHFg3dPEV(StairNamedElementItem stairNamedElementItem_1)
	{
		return stairNamedElementItem_1.Name.ToLower().Contains(ViewFilterText.ToLower());
	}

	[CompilerGenerated]
	private void sGtHFa46Wfr(object object_5)
	{
		foreach (StairRebarSegment item in vncHYXneAt6)
		{
			item.Eh2HtWoStSv();
		}
		m7KHAyfCTqC();
		UpdateCanvas();
	}

	[CompilerGenerated]
	private bool RQCHFKaxaiQ(StairRebarLine stairRebarLine_2)
	{
		return !qofHFHLCHPq(stairRebarLine_2.SectionIndex);
	}

	[CompilerGenerated]
	private bool t7DHFEaQPAc(StairSectionInfo stairSectionInfo_3)
	{
		return vqfHFUI1GP7(stairSectionInfo_3);
	}

	[CompilerGenerated]
	private void C64HFopu5sv(object object_5)
	{
		ctcHdmbcV1V?.lO2Ht2HLiwa(0.0, 0.0);
	}

	[CompilerGenerated]
	private void CvWHFkLlv9k(object object_5)
	{
		StairRebarSegment xDEZfA5bAY5 = ctcHdmbcV1V;
		if (xDEZfA5bAY5 == null)
		{
			return;
		}
		foreach (StairRebarSegment item in vncHYXneAt6.Where((StairRebarSegment x) => x.SectionIndex == xDEZfA5bAY5.SectionIndex && x.SegmentType == xDEZfA5bAY5.SegmentType && x != xDEZfA5bAY5))
		{
			item.lO2Ht2HLiwa(xDEZfA5bAY5.TrimStartMm, xDEZfA5bAY5.TrimEndMm);
		}
	}

	internal static bool zAfIBjwNzUh4VOvyVRO9()
	{
		return BX6eh1wNt8G43yC4dpF0 == null;
	}
}
