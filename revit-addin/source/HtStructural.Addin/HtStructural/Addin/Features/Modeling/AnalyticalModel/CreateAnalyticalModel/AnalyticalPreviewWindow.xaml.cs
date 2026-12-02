#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Core;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public partial class AnalyticalPreviewWindow : BaseWindow, IComponentConnector
{
	private enum EditMode
	{
		None,
		DrawPanel,
		SplitSlab,
		DrawBeam,
		OffsetBeam,
		DragBeam,
		MovePanel,
		DragPanelEdge,
		MoveBeam,
		CopyBeam
	}

	private enum PanelDrawMode
	{
		Rectangle,
		Polygon
	}

	public enum SnapType
	{
		None,
		Grid,
		GridLine,
		Column,
		Endpoint,
		Midpoint,
		Perpendicular,
		Nearest,
		Intersection
	}

	private class VBrWK3vYIdYh9CpnB0gW
	{
		[CompilerGenerated]
		private List<AnalyticalPreviewFrame> m8ovYysitrM;

		[CompilerGenerated]
		private List<AnalyticalPreviewArea> uPsvYSGMguS;

		private static object r5pAF7IjQi9l2fyDlPSH;

		public List<AnalyticalPreviewFrame> Members
		{
			[CompilerGenerated]
			get
			{
				return m8ovYysitrM;
			}
			[CompilerGenerated]
			set
			{
				m8ovYysitrM = value;
			}
		}

		public List<AnalyticalPreviewArea> Panels
		{
			[CompilerGenerated]
			get
			{
				return uPsvYSGMguS;
			}
			[CompilerGenerated]
			set
			{
				uPsvYSGMguS = value;
			}
		}

		internal static bool mieiOuIj6etZb13CX1bO()
		{
			return r5pAF7IjQi9l2fyDlPSH == null;
		}
	}

	private class o2fNt9vYW0QXA2G8pk5k
	{
		public XYZ P;

		public List<hkMY2dvY83GXuOqI0jDG> Edges = new List<hkMY2dvY83GXuOqI0jDG>();

		private static object KxiBBpIjXAp487g77yUS;

		internal static bool N9BhfHIj02EqXJAwYVah()
		{
			return KxiBBpIjXAp487g77yUS == null;
		}
	}

	private class hkMY2dvY83GXuOqI0jDG
	{
		public o2fNt9vYW0QXA2G8pk5k QSvvY5J924V;

		public o2fNt9vYW0QXA2G8pk5k End;

		public double Angle;

		public hkMY2dvY83GXuOqI0jDG eScvYuO58Dt;

		public object z70vY1W0gc8;

		public bool nkivY72m5Fe;

		private static object MOgG0qIjfhqrsrUkheqg;

		internal static bool JXLXtcIjI39JADLuJpcA()
		{
			return MOgG0qIjfhqrsrUkheqg == null;
		}
	}

	private struct oCmd36vYOZeoL63bbZGX(XYZ xyz_1, XYZ xyz_2)
	{
		public XYZ P1 = xyz_1;

		public XYZ PANvYqI6ZVS = xyz_2;

		private static object IW2HJVIjS5D9XtaXqao7;

		internal static bool xAZeVcIjWK727bWk7jJT()
		{
			return IW2HJVIjS5D9XtaXqao7 == null;
		}
	}

	private sealed class fXC48pvYg3OgmHkTWRhs
	{
		public XYZ Point;

		public SnapType Type;

		public double Distance;

		private static object iDiMxrIj5ghU9fgDDE3G;

		internal static bool S7rPV1IjuoVifDLk9aCe()
		{
			return iDiMxrIj5ghU9fgDDE3G == null;
		}
	}

	private readonly UIDocument CsQjimjRKae;

	private readonly Document Hr3jijBlUOj;

	private readonly List<AnalyticalPreviewFrame> BawjiNh0XS1;

	private readonly List<AnalyticalPreviewArea> zT6jickwuw6;

	private readonly List<AnalyticalPreviewGrid> veIjiT3A97L;

	private readonly List<AnalyticalPreviewStory> PUFji3JCP2E;

	private AnalyticalCreationOptions UQwjiZRUoZy;

	private readonly AnalyticalPreviewHandler FLnjiP9GrgN;

	private readonly ExternalEvent xcwjiRn5Ryo;

	private AnalyticalPreviewStory aS0jiJwxQyR;

	private AnalyticalPreviewGrid R4rjiDI5gKs;

	private List<AnalyticalPreviewGrid> DrujibxVf5O;

	private object tW0jivmNgcQ;

	private readonly List<AnalyticalPreviewElement> ih9jiBYvFUZ = new List<AnalyticalPreviewElement>();

	private double sL0jiGPw6uK;

	private double Vsdjihg4bMP;

	private double RgHjiwd0oys;

	private double jCGjiQGvwOi;

	private double UJeji6cgZtD = 1.0;

	private double aNgjir44MLd = 9.0;

	private double IR2jiXxPJWp = 35.0;

	private double gVSji0MAFQ6 = 45.0;

	private Point VyHji2b3vE5;

	private bool zWWjif7saOy;

	private bool QjGjiIx9eZ7;

	private bool MoEjiyjeppb;

	private EditMode ypQjiSDGW5C;

	private object uXhjiWAuCgW;

	private XYZ XWkji8hEaXi;

	private XYZ iOmji5jkX8i;

	private readonly List<AnalyticalPreviewFrame> tl5jiutJshG = new List<AnalyticalPreviewFrame>();

	private XYZ G2jji1S6BPg;

	private XYZ DH6ji7Li0j5;

	private object CfSjiOagaYD;

	private int kCIjiq7ARKN = -1;

	private int J2ijigCHVAL = -1;

	private XYZ hyajia7nXgZ;

	private XYZ WcPjiK5pjxQ;

	private bool LB8jiEnZGqD;

	private int xOOji4hIIe8 = -1;

	private object WurjioCglmH;

	private XYZ MsGjik0tL4Z;

	private PanelDrawMode gipjiAk9dmM = PanelDrawMode.Polygon;

	private SnapType ToOjiFYr546;

	private XYZ FGbjiYxQL55;

	private object PYijidj6IFE;

	private XYZ bnfjipsetY6;

	private XYZ swejitw7Sue;

	private List<XYZ> usDjizxubpO = new List<XYZ>();

	private object QFpjeVi2Rsb;

	private Stack<VBrWK3vYIdYh9CpnB0gW> Jq7jen2cBo2 = new Stack<VBrWK3vYIdYh9CpnB0gW>();

	private List<FamilySymbol> KM2jeslH0tZ;

	private List<Autodesk.Revit.DB.Material> op9jeH0w5k9;

	private List<ElementTypeFilterItem> wVWjeU4siMh = new List<ElementTypeFilterItem>();

	private List<LevelSelectionItem> xGMjeLE41cw;

	private static readonly Brush Y3fjeCa22E2;

	private static readonly Pen T62jeiu8TLo;

	private static readonly Pen W9jjeeOEHol;

	private static readonly Brush llcjelKsQNX;

	private static readonly Brush UCfjeMdw8ZI;

	private static readonly Pen bgyje9iDpZG;

	private static readonly object Br5jexKhK9D;

	private static readonly object wVojem1QbZ3;

	private static readonly object wK1jejBEWbW;

	private static readonly object AJOjeNDXJlD;

	private static readonly Brush RDFjecZAwVu;

	private static readonly Brush Xi4jeTFrSuA;

	private static readonly object Qmoje3cDHgv;

	private static readonly object G0mjeZ5mOpB;

	private static readonly object uY3jePNTiqw;

	private static readonly Brush tB2jeRdLpMB;

	private static readonly object o6XjeJgJdRx;

	private static readonly Brush dLZjeDOEMQe;

	private static readonly object sTnjeb7hgwX;

	private static readonly Brush d48jev3MXXM;

	private static readonly object cEsjeBfLxmj;

	private static readonly Pen Nx5jeGpPq88;

	private static readonly Brush elNjehp34Nd;

	private static readonly Brush Y4PjewfNiuA;

	private static readonly Brush SWVjeQLH7D0;

	private static readonly object Ekxje6XcQlq;

	private static readonly Pen hKDjerkTUky;

	private static readonly Pen HQLjeXK0e7F;

	private static readonly Brush N6Tje0lvkun;

	private static readonly Pen Stjje2mGwbP;

	private static readonly Brush N6rjefPid5F;

	private double SEVjeIftBG7;

	private double n9bjeyGxQ3F;

	private AnalyticalPreviewFrame HIhjeS3PSrt;

	private AnalyticalPreviewGrid sQCjeWVCFSJ;

	private double OUZje83Yt1l;

	private XYZ KnIje5iPBRf;

	private XYZ VPLjeuYYE4H = XYZ.Zero;

	private XYZ NO9je1DjfCu = XYZ.Zero;

	private XYZ o2Jje7CswPA;

	private XYZ IAXjeOnXdV5;

	private int Vyrjeqkfycn;

	private readonly List<Point3D[]> Ur1jegfHBpG = new List<Point3D[]>();

	private readonly Dictionary<Point3D[], BuiltInCategory> ibejea37bgT = new Dictionary<Point3D[], BuiltInCategory>();

	private readonly Dictionary<long, Tuple<double, double>> OwyjeKeo1In = new Dictionary<long, Tuple<double, double>>();

	private int SyEjeElfYiS;

	private object dOLje4WB8Ae;

	private string t9fjeoMLDLB;

	private bool kVVjekVfvxs;

	private Point FNEjeAMRmZM;

	private Point zQOjeFqZ93x;

	private static readonly Pen TJcjeYyYHDi;

	private static readonly SolidColorBrush TaZjedJ7vT8;

	private static readonly Pen ci4jepXxsWL;

	private static readonly SolidColorBrush qRYjetdGdKl;

	private static readonly SolidColorBrush ITDjezM6dPM;

	private static readonly Pen HN9jlVa8U16;

	private static readonly SolidColorBrush JH7jlnITH9I;

	private static readonly Pen QIMjlsjAjTA;

	private readonly List<AnalyticalPreviewArea> SgGjlH2Av0d = new List<AnalyticalPreviewArea>();

	private readonly Dictionary<AnalyticalPreviewArea, List<XYZ>> WvxjlUC31Xk = new Dictionary<AnalyticalPreviewArea, List<XYZ>>();

	private readonly Dictionary<AnalyticalPreviewArea, List<XYZ>> kGqjlLFjcTr = new Dictionary<AnalyticalPreviewArea, List<XYZ>>();

	private object dNGjlCYb3nc;

	private int IPLjliBUJ0O = -1;

	private object VGQjleh0mhS;

	private string IxmjllprrCo;

	private string EijjlM0FRuk;

	private string O6qjl9plnuO;

	private double tdmjlxEyFm2 = 310.0;

	private double LxNjlmo1gRG = 320.0;

	private bool kwdjlN15XLm;

	internal static object kIDhMe6XM2HJq9dKhL3w;

	public AnalyticalPreviewWindow(UIDocument uidocument_1)
	{
		InitializeComponent();
		CsQjimjRKae = uidocument_1 ?? throw new System.ArgumentNullException("uiDoc");
		Hr3jijBlUOj = uidocument_1.Document;
		FLnjiP9GrgN = new AnalyticalPreviewHandler(this);
		xcwjiRn5Ryo = ExternalEvent.Create(FLnjiP9GrgN);
		BawjiNh0XS1 = new List<AnalyticalPreviewFrame>();
		zT6jickwuw6 = new List<AnalyticalPreviewArea>();
		veIjiT3A97L = new List<AnalyticalPreviewGrid>();
		PUFji3JCP2E = new List<AnalyticalPreviewStory>();
		UQwjiZRUoZy = new AnalyticalCreationOptions();
		PreviewKeyDown += (object sender, KeyEventArgs e) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and I4
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Invalid comparison between Unknown and I4
			if ((int)e.Key == 92 || (int)e.Key == 97 || ((int)e.Key == 3 && ypQjiSDGW5C != EditMode.None))
			{
				cdVjCcFfL81(e);
			}
		};
		NKSjLagPfbY();
		RPIjHArJ0dv();
		aS0jiJwxQyR = PUFji3JCP2E.FirstOrDefault((AnalyticalPreviewStory s) => !s.IsBase) ?? PUFji3JCP2E.FirstOrDefault();
		DrujibxVf5O = (from g in veIjiT3A97L
			orderby g.Direction, g.Coordinate
			select g).ToList();
		R4rjiDI5gKs = DrujibxVf5O.FirstOrDefault();
		q7yjHdfBZmd();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			if (UQwjiZRUoZy.ScopeMode != ScopeMode.PickOnModel || (UQwjiZRUoZy.PickedElementIds != null && UQwjiZRUoZy.PickedElementIds.Count != 0))
			{
				FLnjiP9GrgN.Request = AnalyticalPreviewRequestId.DryRunRecalculate;
				xcwjiRn5Ryo.Raise();
			}
			else
			{
				((TextBlock)TxtStatus).Text = "Chọn cấu kiện và nhấn Áp Dụng để chạy tính toán.";
			}
		};
	}

	private void RPIjHArJ0dv()
	{
		KM2jeslH0tZ = (from FamilySymbol s in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(FamilySymbol))
			where s.Category?.Id.bqynAg4Pog4() == -2001330L || s.Category?.Id.bqynAg4Pog4() == -2001320L
			orderby s.Name
			select s).ToList();
		var itemsSource = KM2jeslH0tZ.Select((FamilySymbol s) => new
		{
			Id = s.Id,
			MaterialName = s.Name
		}).ToList();
		((ItemsControl)CbSections).ItemsSource = itemsSource;
		((Selector)CbSections).SelectedValuePath = "Id";
		op9jeH0w5k9 = (from Autodesk.Revit.DB.Material m in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(Autodesk.Revit.DB.Material))
			where m.StructuralAssetId != ElementId.InvalidElementId
			orderby m.Name
			select m).ToList();
		var itemsSource2 = op9jeH0w5k9.Select((Autodesk.Revit.DB.Material m) => new
		{
			Id = m.Id,
			MaterialName = m.Name
		}).ToList();
		((ItemsControl)CbMaterials).ItemsSource = itemsSource2;
		((Selector)CbMaterials).SelectedValuePath = "Id";
		((ItemsControl)CbOptMaterials).ItemsSource = itemsSource2;
		((Selector)CbOptMaterials).SelectedValuePath = "Id";
		List<Level> list = (from Level l in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(Level))
			orderby l.ProjectElevation
			select l).ToList();
		xGMjeLE41cw = new List<LevelSelectionItem>();
		PUFji3JCP2E.Clear();
		if (list.Count > 0)
		{
			double projectElevation = list[0].ProjectElevation;
			PUFji3JCP2E.Add(new AnalyticalPreviewStory
			{
				Name = "Base",
				Elevation = Math.Round(projectElevation * 0.3048, 4),
				Height = 0.0,
				IsBase = true
			});
			for (int num = 0; num < list.Count; num++)
			{
				Level level = list[num];
				LevelSelectionItem item = new LevelSelectionItem
				{
					LevelId = level.Id,
					LevelName = level.Name,
					Elevation = level.ProjectElevation,
					IsSelected = true
				};
				xGMjeLE41cw.Add(item);
				double value = ((num != 0) ? ((level.ProjectElevation - list[num - 1].ProjectElevation) * 0.3048) : 0.0);
				PUFji3JCP2E.Add(new AnalyticalPreviewStory
				{
					Name = level.Name,
					Elevation = Math.Round(level.ProjectElevation * 0.3048, 4),
					Height = Math.Round(value, 4),
					IsBase = false
				});
			}
		}
		((ItemsControl)LstOptLevels).ItemsSource = xGMjeLE41cw;
		wVWjeU4siMh = CKkjUWsCHwC();
		CollectionView collectionView = (CollectionView)(object)CollectionViewSource.GetDefaultView(wVWjeU4siMh);
		if (collectionView != null)
		{
			collectionView.GroupDescriptions.Clear();
			collectionView.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("CategoryName"));
			((ItemsControl)LstTypeFilters).ItemsSource = collectionView;
		}
		veIjiT3A97L.Clear();
		foreach (Autodesk.Revit.DB.Grid item2 in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList())
		{
			if (item2.Curve is Autodesk.Revit.DB.Line line)
			{
				double num2 = 0.0;
				string text = "X";
				if (Math.Abs(line.Direction.X) >= Math.Abs(line.Direction.Y))
				{
					text = "Y";
					num2 = line.GetEndPoint(0).Y * 0.3048;
				}
				else
				{
					text = "X";
					num2 = line.GetEndPoint(0).X * 0.3048;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				veIjiT3A97L.Add(new AnalyticalPreviewGrid
				{
					Name = item2.Name,
					Direction = text,
					Coordinate = Math.Round(num2, 4),
					StartX = endPoint.X * 0.3048,
					StartY = endPoint.Y * 0.3048,
					EndX = endPoint2.X * 0.3048,
					EndY = endPoint2.Y * 0.3048
				});
			}
		}
		CQ9jHF4003n();
	}

	private void CQ9jHF4003n()
	{
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptColumns).IsChecked = UQwjiZRUoZy.IncludeColumns;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptWalls).IsChecked = UQwjiZRUoZy.IncludeWalls;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptBeams).IsChecked = UQwjiZRUoZy.IncludeBeams;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptFloors).IsChecked = UQwjiZRUoZy.IncludeFloors;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptFoundations).IsChecked = UQwjiZRUoZy.IncludeFoundations;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked = UQwjiZRUoZy.IncludePiles;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptDeleteExisting).IsChecked = UQwjiZRUoZy.DeleteExisting;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptAssociatePhysical).IsChecked = UQwjiZRUoZy.AssociatePhysical;
		((System.Windows.Controls.Primitives.ToggleButton)ChkPreserveElevation).IsChecked = UQwjiZRUoZy.PreserveElevation;
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptOnlyMissing).IsChecked = UQwjiZRUoZy.OnlyMissing;
		((Selector)CbOptMaterials).SelectedValue = UQwjiZRUoZy.OverrideMaterialId;
		TxtOptCurvedSegments.Text = UQwjiZRUoZy.CurvedBeamSegments.ToString();
		TxtOptColGrid.Text = Math.Round(UQwjiZRUoZy.ColumnGridTolerance * 304.8, 0).ToString();
		TxtOptBeamGrid.Text = Math.Round(UQwjiZRUoZy.BeamGridTolerance * 304.8, 0).ToString();
		TxtOptBeamLevel.Text = Math.Round(UQwjiZRUoZy.BeamLevelTolerance * 304.8, 0).ToString();
		TxtOptBeamCol.Text = Math.Round(UQwjiZRUoZy.BeamColumnTolerance * 304.8, 0).ToString();
		TxtOptBeamBeam.Text = Math.Round(UQwjiZRUoZy.BeamBeamTolerance * 304.8, 0).ToString();
		TxtOptFloorBeam.Text = Math.Round(UQwjiZRUoZy.FloorBeamTolerance * 304.8, 0).ToString();
		TxtOptFloorLevel.Text = Math.Round(UQwjiZRUoZy.FloorLevelTolerance * 304.8, 0).ToString();
		TxtOptColLevel.Text = Math.Round(UQwjiZRUoZy.ColumnLevelTolerance * 304.8, 0).ToString();
		TxtOptWallGrid.Text = Math.Round(UQwjiZRUoZy.WallGridTolerance * 304.8, 0).ToString();
		TxtOptWallLevel.Text = Math.Round(UQwjiZRUoZy.WallLevelTolerance * 304.8, 0).ToString();
		((System.Windows.Controls.Primitives.ToggleButton)ChkOptProcessIntersections).IsChecked = UQwjiZRUoZy.ProcessBeamIntersections;
		TxtOptBeamExtend.Text = Math.Round(UQwjiZRUoZy.BeamExtendTolerance * 304.8, 0).ToString();
		TxtOptBeamTrim.Text = Math.Round(UQwjiZRUoZy.BeamTrimTolerance * 304.8, 0).ToString();
		if (UQwjiZRUoZy.ScopeMode == ScopeMode.EntireModel)
		{
			((System.Windows.Controls.Primitives.ToggleButton)RadioEntireModel).IsChecked = true;
		}
		else if (UQwjiZRUoZy.ScopeMode != ScopeMode.ByLevel)
		{
			if (UQwjiZRUoZy.ScopeMode == ScopeMode.PickOnModel)
			{
				((System.Windows.Controls.Primitives.ToggleButton)RadioPickOnModel).IsChecked = true;
			}
		}
		else
		{
			((System.Windows.Controls.Primitives.ToggleButton)RadioByLevel).IsChecked = true;
		}
		if (UQwjiZRUoZy.SelectedLevelIds == null || xGMjeLE41cw == null)
		{
			return;
		}
		foreach (LevelSelectionItem item in xGMjeLE41cw)
		{
			item.IsSelected = UQwjiZRUoZy.SelectedLevelIds.Contains(item.LevelId);
		}
	}

	public void OtAjHYsNK3P(string string_3)
	{
		((TextBlock)TxtStatus).Text = string_3;
	}

	private void q7yjHdfBZmd()
	{
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			if (((Selector)CbViewMode).SelectedIndex == 1 && R4rjiDI5gKs != null)
			{
				TxtStoryName.Text = "TRỤC " + R4rjiDI5gKs.Name;
			}
		}
		else if (aS0jiJwxQyR != null)
		{
			TxtStoryName.Text = "TẦNG " + aS0jiJwxQyR.Name;
		}
	}

	private static T whdjHpUEYLQ<T>(T gparam_0) where T : Freezable
	{
		if (((Freezable)gparam_0).CanFreeze)
		{
			((Freezable)gparam_0).Freeze();
		}
		return gparam_0;
	}

	private void t6XjUVaN6Vx()
	{
		if (!(((FrameworkElement)CanvasContainer).ActualWidth > 0.0) || ((FrameworkElement)CanvasContainer).ActualHeight <= 0.0)
		{
			return;
		}
		for (int num = ((System.Windows.Controls.Panel)PlanCanvas).Children.Count - 1; num >= 0; num--)
		{
			if (((System.Windows.Controls.Panel)PlanCanvas).Children[num] != FastCanvas)
			{
				((System.Windows.Controls.Panel)PlanCanvas).Children.RemoveAt(num);
			}
		}
		TKtjUerBnjN();
		FastCanvas.QwnjHqhg1Bk((DrawingContext drawingContext_0) =>
		{
			e3BjCvitH55(drawingContext_0);
			if (((Selector)CbViewMode).SelectedIndex != 1)
			{
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked == true)
				{
					Ir0jUUtQDhG(drawingContext_0);
				}
				fprjUL23JWk(drawingContext_0);
				ochjUC1BvFn(drawingContext_0);
				N0JjChEhOlZ(drawingContext_0);
				if (((Selector)CbViewMode).SelectedIndex == 0 && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked == true)
				{
					NvejLt8F0AK(drawingContext_0);
				}
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowConnCheck).IsChecked == true)
				{
					E2VjCVSMTM5();
				}
			}
			else
			{
				rKNjLYjouXv();
			}
		});
		FastCanvas.V7qjHgKOgrm((DrawingContext drawingContext_0) =>
		{
			if ((ypQjiSDGW5C == EditMode.DrawPanel || ypQjiSDGW5C == EditMode.DrawBeam || ypQjiSDGW5C == EditMode.SplitSlab) && usDjizxubpO.Count > 0)
			{
				RDbjUjF023H();
			}
			Me4jUD3AU8W();
			h7PjUi5ZOLv(drawingContext_0);
			c8XjCZ1rYki(drawingContext_0);
			MyijCExOIAI(drawingContext_0);
			WHSjCQZAiMm(drawingContext_0);
		});
	}

	private bool F7MjUn0brcx(IEnumerable<Point> ienumerable_0)
	{
		double actualWidth = ((FrameworkElement)CanvasContainer).ActualWidth;
		double actualHeight = ((FrameworkElement)CanvasContainer).ActualHeight;
		if (!(actualWidth > 0.0) || !(actualHeight > 0.0))
		{
			return false;
		}
		double num = 100.0;
		double num2 = ienumerable_0.Min((Point p) => p.X);
		double num3 = ienumerable_0.Max((Point p) => p.X);
		double num4 = ienumerable_0.Min((Point p) => p.Y);
		double num5 = ienumerable_0.Max((Point p) => p.Y);
		if (!(num3 >= 0.0 - num) || num2 > actualWidth + num || num5 < 0.0 - num || !(num4 <= actualHeight + num))
		{
			return true;
		}
		return false;
	}

	private void cajjUslZ817(DrawingContext drawingContext_0, string string_3, double double_12, double double_13, Brush brush_13, double double_14 = 0.0)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_3))
		{
			System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(string_3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), aNgjir44MLd, brush_13, 1.0);
			if (Math.Abs(double_14) <= 0.001)
			{
				drawingContext_0.DrawText(formattedText, new Point(double_12 - formattedText.Width / 2.0, double_13 - formattedText.Height / 2.0));
				return;
			}
			drawingContext_0.PushTransform(new RotateTransform(double_14, double_12, double_13));
			drawingContext_0.DrawText(formattedText, new Point(double_12 - formattedText.Width / 2.0, double_13 - formattedText.Height / 2.0));
			drawingContext_0.Pop();
		}
	}

	private void hNcjUHZT6Ju(DrawingContext drawingContext_0, string string_3, double double_12, double double_13)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		double num = 12.0;
		drawingContext_0.DrawEllipse(UCfjeMdw8ZI, bgyje9iDpZG, new Point(double_12, double_13), num, num);
		System.Windows.Media.FormattedText formattedText = new System.Windows.Media.FormattedText(string_3, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), 10.0, llcjelKsQNX, 1.0);
		drawingContext_0.DrawText(formattedText, new Point(double_12 - formattedText.Width / 2.0, double_13 - formattedText.Height / 2.0));
	}

	private void Ir0jUUtQDhG(DrawingContext drawingContext_0)
	{
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		double z = ((PUFji3JCP2E.Count <= 0) ? 0.0 : PUFji3JCP2E.Min((AnalyticalPreviewStory s) => s.Elevation));
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			double x = (from g in veIjiT3A97L
				where g.Direction == "X"
				select g.Coordinate).DefaultIfEmpty(-10.0).Min();
			double x2 = (from g in veIjiT3A97L
				where g.Direction == "X"
				select g.Coordinate).DefaultIfEmpty(10.0).Max();
			double y = (from g in veIjiT3A97L
				where g.Direction == "Y"
				select g.Coordinate).DefaultIfEmpty(-10.0).Min();
			double y2 = (from g in veIjiT3A97L
				where g.Direction == "Y"
				select g.Coordinate).DefaultIfEmpty(10.0).Max();
			{
				foreach (AnalyticalPreviewGrid item in veIjiT3A97L)
				{
					if (!(item.Direction == "X"))
					{
						Point val = Project(x, item.Coordinate, z);
						Point val2 = Project(x2, item.Coordinate, z);
						if (!F7MjUn0brcx(new Point[2] { val, val2 }))
						{
							drawingContext_0.DrawLine(W9jjeeOEHol, val, val2);
						}
					}
					else
					{
						Point val3 = Project(item.Coordinate, y, z);
						Point val4 = Project(item.Coordinate, y2, z);
						if (!F7MjUn0brcx(new Point[2] { val3, val4 }))
						{
							drawingContext_0.DrawLine(W9jjeeOEHol, val3, val4);
						}
					}
				}
				return;
			}
		}
		foreach (AnalyticalPreviewGrid item2 in veIjiT3A97L)
		{
			if (!(item2.Direction == "X"))
			{
				Point val5 = Project(sL0jiGPw6uK, item2.Coordinate, 0.0);
				Point val6 = Project(Vsdjihg4bMP, item2.Coordinate, 0.0);
				if (!F7MjUn0brcx(new Point[2] { val5, val6 }))
				{
					drawingContext_0.DrawLine(T62jeiu8TLo, val5, val6);
					hNcjUHZT6Ju(drawingContext_0, item2.Name, val5.X - 20.0, val5.Y);
					hNcjUHZT6Ju(drawingContext_0, item2.Name, val6.X + 20.0, val6.Y);
				}
			}
			else
			{
				Point val7 = Project(item2.Coordinate, RgHjiwd0oys, 0.0);
				Point val8 = Project(item2.Coordinate, jCGjiQGvwOi, 0.0);
				if (!F7MjUn0brcx(new Point[2] { val7, val8 }))
				{
					drawingContext_0.DrawLine(T62jeiu8TLo, val7, val8);
					hNcjUHZT6Ju(drawingContext_0, item2.Name, val7.X, val7.Y + 20.0);
					hNcjUHZT6Ju(drawingContext_0, item2.Name, val8.X, val8.Y - 20.0);
				}
			}
		}
	}

	private void fprjUL23JWk(DrawingContext drawingContext_0)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		double X0HvY4cxf4O = aS0jiJwxQyR?.Elevation ?? 0.0;
		double iFNvYovIXRU = 0.001;
		foreach (AnalyticalPreviewArea item in zT6jickwuw6)
		{
			if (item.Points.Count < 3 || (((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked != true && item.AreaType == "Wall") || (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked != true && item.AreaType != "Wall") || (((Selector)CbViewMode).SelectedIndex == 0 && !item.Points.Any((XYZ pt) => Math.Abs(pt.Z - X0HvY4cxf4O) < iFNvYovIXRU)))
			{
				continue;
			}
			List<Point> list;
			if (((Selector)CbViewMode).SelectedIndex != 0 || !(item.AreaType == "Wall"))
			{
				list = item.Points.Select((XYZ pt) =>
				{
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					return Project(pt.X, pt.Y, pt.Z);
				}).ToList();
			}
			else
			{
				double num = 0.0;
				XYZ xYZ = null;
				XYZ xYZ2 = null;
				if (item.Points != null && item.Points.Count >= 2)
				{
					for (int num2 = 0; num2 < item.Points.Count; num2++)
					{
						for (int num3 = num2 + 1; num3 < item.Points.Count; num3++)
						{
							double num4 = Math.Sqrt(Math.Pow(item.Points[num2].X - item.Points[num3].X, 2.0) + Math.Pow(item.Points[num2].Y - item.Points[num3].Y, 2.0));
							if (!(num4 <= num))
							{
								num = num4;
								xYZ = item.Points[num2];
								xYZ2 = item.Points[num3];
							}
						}
					}
				}
				if (!(num <= 0.001) && xYZ != null && xYZ2 != null)
				{
					double num5 = xYZ2.X - xYZ.X;
					double num6 = xYZ2.Y - xYZ.Y;
					double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
					double num8 = num5 / num7;
					double num9 = 0.0 - num6 / num7;
					double num10 = num8;
					double thickness = item.Thickness;
					XYZ xYZ3 = new XYZ(xYZ.X + num9 * (thickness / 2.0), xYZ.Y + num10 * (thickness / 2.0), xYZ.Z);
					XYZ xYZ4 = new XYZ(xYZ2.X + num9 * (thickness / 2.0), xYZ2.Y + num10 * (thickness / 2.0), xYZ2.Z);
					XYZ xYZ5 = new XYZ(xYZ2.X - num9 * (thickness / 2.0), xYZ2.Y - num10 * (thickness / 2.0), xYZ2.Z);
					XYZ xYZ6 = new XYZ(xYZ.X - num9 * (thickness / 2.0), xYZ.Y - num10 * (thickness / 2.0), xYZ.Z);
					list = new List<Point>
					{
						Project(xYZ3.X, xYZ3.Y, xYZ3.Z),
						Project(xYZ4.X, xYZ4.Y, xYZ4.Z),
						Project(xYZ5.X, xYZ5.Y, xYZ5.Z),
						Project(xYZ6.X, xYZ6.Y, xYZ6.Z)
					};
				}
				else
				{
					list = item.Points.Select((XYZ pt) =>
					{
						//IL_0018: Unknown result type (might be due to invalid IL or missing references)
						return Project(pt.X, pt.Y, pt.Z);
					}).ToList();
				}
			}
			if (F7MjUn0brcx(list))
			{
				continue;
			}
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(list[0], isFilled: true, isClosed: true);
				streamGeometryContext.PolyLineTo(list.Skip(1).ToList(), isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			Brush brush;
			if (item.IsSelected)
			{
				brush = (Brush)((item.AreaType == "Wall") ? G0mjeZ5mOpB : Qmoje3cDHgv);
			}
			else
			{
				brush = (Brush)((item.AreaType == "Wall") ? wK1jejBEWbW : Br5jexKhK9D);
			}
			Pen pen;
			if (item.IsSelected)
			{
				pen = (Pen)uY3jePNTiqw;
			}
			else
			{
				pen = (Pen)((!(item.AreaType == "Wall")) ? wVojem1QbZ3 : AJOjeNDXJlD);
			}
			drawingContext_0.DrawGeometry(brush, pen, streamGeometry);
			if (!(item.AreaType == "Wall") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectWall).IsChecked != true || !(UJeji6cgZtD > 0.05))
			{
				if (item.AreaType != "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectSlab).IsChecked == true && UJeji6cgZtD > 0.05)
				{
					double x = item.Points.Average((XYZ pt) => pt.X);
					double y = item.Points.Average((XYZ pt) => pt.Y);
					double z = item.Points.Average((XYZ pt) => pt.Z);
					Point val = Project(x, y, z);
					cajjUslZ817(drawingContext_0, $"S{Math.Round(item.Thickness * 1000.0, 0)}", val.X, val.Y, RDFjecZAwVu);
				}
				continue;
			}
			double num11 = 0.0;
			XYZ xYZ7 = null;
			XYZ xYZ8 = null;
			if (item.Points != null && item.Points.Count >= 2)
			{
				for (int num12 = 0; num12 < item.Points.Count; num12++)
				{
					for (int num13 = num12 + 1; num13 < item.Points.Count; num13++)
					{
						double num14 = Math.Sqrt(Math.Pow(item.Points[num12].X - item.Points[num13].X, 2.0) + Math.Pow(item.Points[num12].Y - item.Points[num13].Y, 2.0));
						if (!(num14 <= num11))
						{
							num11 = num14;
							xYZ7 = item.Points[num12];
							xYZ8 = item.Points[num13];
						}
					}
				}
			}
			double value = Math.Round(item.Thickness * 1000.0, 0);
			string string_ = $"W{value}";
			double x2 = item.Points.Average((XYZ pt) => pt.X);
			double y2 = item.Points.Average((XYZ pt) => pt.Y);
			double z2 = item.Points.Average((XYZ pt) => pt.Z);
			Point val2 = Project(x2, y2, z2);
			double num15 = 0.0;
			if (xYZ7 != null && xYZ8 != null)
			{
				Point val3 = Project(xYZ7.X, xYZ7.Y, xYZ7.Z);
				Point val4 = Project(xYZ8.X, xYZ8.Y, xYZ8.Z);
				double num16 = val4.X - val3.X;
				double num17 = val4.Y - val3.Y;
				if (Math.Sqrt(num16 * num16 + num17 * num17) > 0.001)
				{
					num15 = Math.Atan2(num17, num16) * 180.0 / Math.PI;
					if (!(num15 <= 90.0))
					{
						num15 -= 180.0;
					}
					else if (num15 < -90.0)
					{
						num15 += 180.0;
					}
				}
			}
			cajjUslZ817(drawingContext_0, string_, val2.X, val2.Y, Xi4jeTFrSuA, num15);
		}
	}

	private void ochjUC1BvFn(DrawingContext drawingContext_0)
	{
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0797: Unknown result type (might be due to invalid IL or missing references)
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		double num = aS0jiJwxQyR?.Elevation ?? 0.0;
		double num2 = 0.001;
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			if (((Selector)CbViewMode).SelectedIndex == 0)
			{
				if ((item.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked != true) || (item.FrameType == "Beam" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked != true) || (item.FrameType == "Pile" && ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked != true))
				{
					continue;
				}
				if (item.FrameType == "Pile")
				{
					if (Math.Abs(item.Z1 - num) < num2)
					{
						Point center = Project(item.X1, item.Y1, item.Z1);
						Brush brush = (Brush)((!item.IsSelected) ? Ekxje6XcQlq : d48jev3MXXM);
						drawingContext_0.DrawEllipse(brush, Nx5jeGpPq88, center, 6.0, 6.0);
						if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked == true && UJeji6cgZtD > 0.05)
						{
							cajjUslZ817(drawingContext_0, "Kz=2500", center.X + 15.0, center.Y + 10.0, brush);
						}
					}
					continue;
				}
				if (!(item.FrameType == "Column"))
				{
					if (Math.Abs(item.Z1 - num) >= num2 && !(Math.Abs(item.Z2 - num) < num2))
					{
						continue;
					}
				}
				else
				{
					double num3 = Math.Min(item.Z1, item.Z2);
					double num4 = Math.Max(item.Z1, item.Z2);
					bool flag = Math.Abs(num4 - num) < 0.05;
					bool flag2 = !(num3 >= num - 0.05) && num4 > num + 0.05;
					bool flag3 = false;
					if (!flag && !flag2)
					{
						List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where((AnalyticalPreviewFrame fr) => fr.FrameType == "Column").ToList();
						if (list.Count > 0)
						{
							double num5 = list.Min((AnalyticalPreviewFrame fr) => Math.Min(fr.Z1, fr.Z2));
							if (Math.Abs(num3 - num) < 0.05 && Math.Abs(num - num5) < 0.05)
							{
								flag3 = true;
							}
						}
					}
					if (!flag && !flag2 && !flag3)
					{
						continue;
					}
				}
				if (!(item.FrameType == "Column"))
				{
					Point val = Project(item.X1, item.Y1, item.Z1);
					Point val2 = Project(item.X2, item.Y2, item.Z2);
					if (F7MjUn0brcx(new Point[2] { val, val2 }))
					{
						continue;
					}
					Pen pen = (Pen)((!item.IsSelected) ? o6XjeJgJdRx : cEsjeBfLxmj);
					drawingContext_0.DrawLine(pen, val, val2);
					if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectBeam).IsChecked != true || !(UJeji6cgZtD > 0.05))
					{
						continue;
					}
					double num6 = val2.X - val.X;
					double num7 = val2.Y - val.Y;
					double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
					double num9 = 0.0;
					double num10 = 0.0;
					double num11 = -1.0;
					if (!(num8 <= 0.001))
					{
						num9 = Math.Atan2(num7, num6) * 180.0 / Math.PI;
						if (!(num9 <= 90.0))
						{
							num9 -= 180.0;
						}
						else if (num9 < -90.0)
						{
							num9 += 180.0;
						}
						num10 = (0.0 - num7) / num8;
						num11 = num6 / num8;
					}
					if (!(num11 <= 0.0) || (Math.Abs(num11) < 0.001 && num10 > 0.0))
					{
						num10 = 0.0 - num10;
						num11 = 0.0 - num11;
					}
					double num12 = 8.0;
					Point val3 = new Point((val.X + val2.X) / 2.0 + num10 * num12, (val.Y + val2.Y) / 2.0 + num11 * num12);
					cajjUslZ817(drawingContext_0, item.SectionName, val3.X, val3.Y, tB2jeRdLpMB, num9);
				}
				else
				{
					Point center2 = Project(item.X1, item.Y1, item.Z1);
					double val4 = item.Width * UJeji6cgZtD;
					double val5 = item.Height * UJeji6cgZtD;
					val4 = Math.Max(val4, 4.0);
					val5 = Math.Max(val5, 4.0);
					Brush brush2;
					if (item.IsSelected)
					{
						brush2 = d48jev3MXXM;
					}
					else
					{
						brush2 = (item.WasGridSnapped ? Y4PjewfNiuA : dLZjeDOEMQe);
					}
					Pen pen2 = (Pen)((!item.IsSelected) ? null : cEsjeBfLxmj);
					if (!(Math.Abs(item.Rotation) <= 0.001))
					{
						drawingContext_0.PushTransform(new RotateTransform(0.0 - item.Rotation, center2.X, center2.Y));
					}
					if (!(item.SectionShape == "Circle"))
					{
						drawingContext_0.DrawRectangle(brush2, pen2, new Rect(center2.X - val4 / 2.0, center2.Y - val5 / 2.0, val4, val5));
					}
					else
					{
						drawingContext_0.DrawEllipse(brush2, pen2, center2, val4 / 2.0, val4 / 2.0);
					}
					if (Math.Abs(item.Rotation) > 0.001)
					{
						drawingContext_0.Pop();
					}
					if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked == true && UJeji6cgZtD > 0.05)
					{
						cajjUslZ817(drawingContext_0, item.WasGridSnapped ? "GRID" : item.SectionName, center2.X + 15.0, center2.Y, brush2, -90.0);
					}
				}
			}
			else
			{
				if (!fnyjCGrNHPq(item))
				{
					continue;
				}
				Point val6 = Project(item.X1, item.Y1, item.Z1);
				Point val7 = Project(item.X2, item.Y2, item.Z2);
				if (F7MjUn0brcx(new Point[2] { val6, val7 }))
				{
					continue;
				}
				Pen pen3;
				if (item.IsSelected)
				{
					pen3 = (Pen)cEsjeBfLxmj;
				}
				else
				{
					pen3 = (Pen)((!(item.FrameType == "Column")) ? o6XjeJgJdRx : sTnjeb7hgwX);
				}
				drawingContext_0.DrawLine(pen3, val6, val7);
				if (!((!(item.FrameType == "Column")) ? (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectBeam).IsChecked == true) : (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked == true)) || string.IsNullOrWhiteSpace(item.SectionName))
				{
					continue;
				}
				double num13 = val7.X - val6.X;
				double num14 = val7.Y - val6.Y;
				double num15 = Math.Sqrt(num13 * num13 + num14 * num14);
				double num16 = 0.0;
				double num17 = 0.0;
				double num18 = -1.0;
				if (!(num15 <= 0.001))
				{
					num16 = Math.Atan2(num14, num13) * 180.0 / Math.PI;
					if (num16 <= 90.0)
					{
						if (num16 < -90.0)
						{
							num16 += 180.0;
						}
					}
					else
					{
						num16 -= 180.0;
					}
					num17 = (0.0 - num14) / num15;
					num18 = num13 / num15;
				}
				if (!(num17 >= 0.0) || (Math.Abs(num17) < 0.001 && !(num18 >= 0.0)))
				{
					num17 = 0.0 - num17;
					num18 = 0.0 - num18;
				}
				double num19 = ((!(item.FrameType == "Column")) ? 8.0 : 12.0);
				double double_ = (val6.X + val7.X) / 2.0 + num17 * num19;
				double double_2 = (val6.Y + val7.Y) / 2.0 + num18 * num19;
				cajjUslZ817(drawingContext_0, item.SectionName, double_, double_2, (!(item.FrameType == "Column")) ? tB2jeRdLpMB : dLZjeDOEMQe, num16);
			}
		}
	}

	private void h7PjUi5ZOLv(DrawingContext drawingContext_0)
	{
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0926: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053d: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		if (ypQjiSDGW5C == EditMode.DragBeam && ((Selector)CbViewMode).SelectedIndex == 0)
		{
			foreach (AnalyticalPreviewFrame item in BawjiNh0XS1.Where((AnalyticalPreviewFrame analyticalPreviewFrame) => analyticalPreviewFrame.IsSelected && analyticalPreviewFrame.FrameType == "Beam"))
			{
				Point center = Project(item.X1, item.Y1, item.Z1);
				Point center2 = Project(item.X2, item.Y2, item.Z2);
				drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, center, 5.0, 5.0);
				drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, center2, 5.0, 5.0);
			}
		}
		AnalyticalPreviewArea analyticalPreviewArea;
		if (ypQjiSDGW5C == EditMode.MovePanel)
		{
			analyticalPreviewArea = (AnalyticalPreviewArea)uXhjiWAuCgW;
		}
		else
		{
			analyticalPreviewArea = (AnalyticalPreviewArea)((ypQjiSDGW5C == EditMode.DragPanelEdge) ? CfSjiOagaYD : null);
		}
		if (analyticalPreviewArea != null && ((Selector)CbViewMode).SelectedIndex == 0)
		{
			foreach (XYZ point3 in analyticalPreviewArea.Points)
			{
				Point center3 = Project(point3.X, point3.Y, point3.Z);
				drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, center3, 5.0, 5.0);
			}
			for (int num = 0; num < analyticalPreviewArea.Points.Count; num++)
			{
				XYZ xYZ = analyticalPreviewArea.Points[num];
				XYZ xYZ2 = analyticalPreviewArea.Points[(num + 1) % analyticalPreviewArea.Points.Count];
				XYZ xYZ3 = new XYZ((xYZ.X + xYZ2.X) / 2.0, (xYZ.Y + xYZ2.Y) / 2.0, (xYZ.Z + xYZ2.Z) / 2.0);
				Point center4 = Project(xYZ3.X, xYZ3.Y, xYZ3.Z);
				drawingContext_0.DrawEllipse(Y4PjewfNiuA, Nx5jeGpPq88, center4, 4.0, 4.0);
			}
		}
		if (((Selector)CbViewMode).SelectedIndex == 0 && MsGjik0tL4Z != null)
		{
			Point val = Project(MsGjik0tL4Z.X, MsGjik0tL4Z.Y, MsGjik0tL4Z.Z);
			drawingContext_0.DrawRectangle(SWVjeQLH7D0, Nx5jeGpPq88, new Rect(val.X - 5.0, val.Y - 5.0, 10.0, 10.0));
		}
		if ((ypQjiSDGW5C == EditMode.MoveBeam || ypQjiSDGW5C == EditMode.CopyBeam) && ((Selector)CbViewMode).SelectedIndex == 0)
		{
			if (G2jji1S6BPg == null)
			{
				if (tl5jiutJshG.Count > 0)
				{
					foreach (AnalyticalPreviewFrame item2 in tl5jiutJshG)
					{
						Point center5 = Project(item2.X1, item2.Y1, item2.Z1);
						Point center6 = Project(item2.X2, item2.Y2, item2.Z2);
						Point center7 = Project((item2.X1 + item2.X2) / 2.0, (item2.Y1 + item2.Y2) / 2.0, (item2.Z1 + item2.Z2) / 2.0);
						drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, center5, 4.0, 4.0);
						drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, center6, 4.0, 4.0);
						drawingContext_0.DrawEllipse(Y4PjewfNiuA, Nx5jeGpPq88, center7, 3.5, 3.5);
					}
				}
			}
			else
			{
				Point val2 = Project(G2jji1S6BPg.X, G2jji1S6BPg.Y, G2jji1S6BPg.Z);
				drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, val2, 5.0, 5.0);
				drawingContext_0.DrawEllipse(null, hKDjerkTUky, val2, 8.0, 8.0);
				if (DH6ji7Li0j5 != null)
				{
					Point val3 = Project(DH6ji7Li0j5.X, DH6ji7Li0j5.Y, DH6ji7Li0j5.Z);
					drawingContext_0.DrawLine(hKDjerkTUky, val2, val3);
					drawingContext_0.DrawEllipse(SWVjeQLH7D0, Nx5jeGpPq88, val3, 4.0, 4.0);
					XYZ xYZ4 = DH6ji7Li0j5 - G2jji1S6BPg;
					foreach (AnalyticalPreviewFrame item3 in tl5jiutJshG)
					{
						Point point = Project(item3.X1 + xYZ4.X, item3.Y1 + xYZ4.Y, item3.Z1 + xYZ4.Z);
						Point point2 = Project(item3.X2 + xYZ4.X, item3.Y2 + xYZ4.Y, item3.Z2 + xYZ4.Z);
						drawingContext_0.DrawLine(HQLjeXK0e7F, point, point2);
						double double_ = (point.X + point2.X) / 2.0;
						double num2 = (point.Y + point2.Y) / 2.0;
						cajjUslZ817(drawingContext_0, item3.SectionName, double_, num2 - 8.0, N6rjefPid5F);
					}
					double num3 = Math.Round(Math.Sqrt(xYZ4.X * xYZ4.X + xYZ4.Y * xYZ4.Y) * 1000.0, 0);
					if (!(num3 <= 1.0))
					{
						double double_2 = (val2.X + val3.X) / 2.0;
						double num4 = (val2.Y + val3.Y) / 2.0;
						double x = val3.X - val2.X;
						double num5 = Math.Atan2(val3.Y - val2.Y, x) * 180.0 / Math.PI;
						if (!(num5 <= 90.0))
						{
							num5 -= 180.0;
						}
						else if (num5 < -90.0)
						{
							num5 += 180.0;
						}
						string string_ = $"{num3} mm";
						cajjUslZ817(drawingContext_0, string_, double_2, num4 - 10.0, N6rjefPid5F, num5);
					}
				}
			}
		}
		if (ypQjiSDGW5C != EditMode.MovePanel || ((Selector)CbViewMode).SelectedIndex != 0 || uXhjiWAuCgW == null || XWkji8hEaXi == null)
		{
			return;
		}
		Point val4 = Project(XWkji8hEaXi.X, XWkji8hEaXi.Y, XWkji8hEaXi.Z);
		drawingContext_0.DrawEllipse(elNjehp34Nd, Nx5jeGpPq88, val4, 5.0, 5.0);
		drawingContext_0.DrawEllipse(null, hKDjerkTUky, val4, 8.0, 8.0);
		if (iOmji5jkX8i == null)
		{
			return;
		}
		Point val5 = Project(iOmji5jkX8i.X, iOmji5jkX8i.Y, iOmji5jkX8i.Z);
		drawingContext_0.DrawLine(hKDjerkTUky, val4, val5);
		drawingContext_0.DrawEllipse(SWVjeQLH7D0, Nx5jeGpPq88, val5, 4.0, 4.0);
		XYZ oM0vYtKRw0K = iOmji5jkX8i - XWkji8hEaXi;
		List<Point> list = ((AnalyticalPreviewArea)uXhjiWAuCgW).Points.Select((XYZ pt) =>
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			return Project(pt.X + oM0vYtKRw0K.X, pt.Y + oM0vYtKRw0K.Y, pt.Z + oM0vYtKRw0K.Z);
		}).ToList();
		if (list.Count >= 3)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(list[0], isFilled: true, isClosed: true);
				for (int num6 = 1; num6 < list.Count; num6++)
				{
					streamGeometryContext.LineTo(list[num6], isStroked: true, isSmoothJoin: false);
				}
			}
			((Freezable)streamGeometry).Freeze();
			drawingContext_0.DrawGeometry(N6Tje0lvkun, Stjje2mGwbP, streamGeometry);
		}
		double num7 = Math.Round(Math.Sqrt(oM0vYtKRw0K.X * oM0vYtKRw0K.X + oM0vYtKRw0K.Y * oM0vYtKRw0K.Y) * 1000.0, 0);
		if (!(num7 > 1.0))
		{
			return;
		}
		double double_3 = (val4.X + val5.X) / 2.0;
		double num8 = (val4.Y + val5.Y) / 2.0;
		double x2 = val5.X - val4.X;
		double num9 = Math.Atan2(val5.Y - val4.Y, x2) * 180.0 / Math.PI;
		if (num9 <= 90.0)
		{
			if (!(num9 >= -90.0))
			{
				num9 += 180.0;
			}
		}
		else
		{
			num9 -= 180.0;
		}
		string string_2 = $"{num7} mm";
		cajjUslZ817(drawingContext_0, string_2, double_3, num8 - 10.0, N6rjefPid5F, num9);
	}

	private void TKtjUerBnjN()
	{
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			((UIElement)BorderStoryNav).Visibility = System.Windows.Visibility.Visible;
			double sKGvdseNDbC = aS0jiJwxQyR?.Elevation ?? 0.0;
			double uSPvdH4fyu2 = 0.001;
			List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => !(Math.Abs(m.Z1 - sKGvdseNDbC) >= uSPvdH4fyu2) || Math.Abs(m.Z2 - sKGvdseNDbC) < uSPvdH4fyu2).ToList();
			List<AnalyticalPreviewArea> list2 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(pt.Z - sKGvdseNDbC) < uSPvdH4fyu2)).ToList();
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			if (list.Count > 0 || list2.Count > 0)
			{
				foreach (AnalyticalPreviewFrame item in list)
				{
					num = Math.Min(num, Math.Min(item.X1, item.X2));
					num2 = Math.Max(num2, Math.Max(item.X1, item.X2));
					num3 = Math.Min(num3, Math.Min(item.Y1, item.Y2));
					num4 = Math.Max(num4, Math.Max(item.Y1, item.Y2));
				}
				foreach (AnalyticalPreviewArea item2 in list2)
				{
					foreach (XYZ point in item2.Points)
					{
						num = Math.Min(num, point.X);
						num2 = Math.Max(num2, point.X);
						num3 = Math.Min(num3, point.Y);
						num4 = Math.Max(num4, point.Y);
					}
				}
			}
			else
			{
				if (veIjiT3A97L.Count > 0)
				{
					foreach (AnalyticalPreviewGrid item3 in veIjiT3A97L)
					{
						if (!(item3.Direction == "X"))
						{
							num3 = Math.Min(num3, item3.Coordinate);
							num4 = Math.Max(num4, item3.Coordinate);
						}
						else
						{
							num = Math.Min(num, item3.Coordinate);
							num2 = Math.Max(num2, item3.Coordinate);
						}
					}
				}
				if (BawjiNh0XS1.Count > 0 || zT6jickwuw6.Count > 0)
				{
					foreach (AnalyticalPreviewFrame item4 in BawjiNh0XS1)
					{
						num = Math.Min(num, Math.Min(item4.X1, item4.X2));
						num2 = Math.Max(num2, Math.Max(item4.X1, item4.X2));
						num3 = Math.Min(num3, Math.Min(item4.Y1, item4.Y2));
						num4 = Math.Max(num4, Math.Max(item4.Y1, item4.Y2));
					}
					foreach (AnalyticalPreviewArea item5 in zT6jickwuw6)
					{
						foreach (XYZ point2 in item5.Points)
						{
							num = Math.Min(num, point2.X);
							num2 = Math.Max(num2, point2.X);
							num3 = Math.Min(num3, point2.Y);
							num4 = Math.Max(num4, point2.Y);
						}
					}
				}
			}
			if (num == double.MaxValue || num2 == double.MinValue)
			{
				num = -10.0;
				num2 = 10.0;
				num3 = -10.0;
				num4 = 10.0;
			}
			double num5 = 2.0;
			sL0jiGPw6uK = num - num5;
			Vsdjihg4bMP = num2 + num5;
			RgHjiwd0oys = num3 - num5;
			jCGjiQGvwOi = num4 + num5;
			return;
		}
		if (((Selector)CbViewMode).SelectedIndex == 1)
		{
			((UIElement)BorderStoryNav).Visibility = System.Windows.Visibility.Visible;
			if (R4rjiDI5gKs != null)
			{
				double ge4vdMIyTdi = R4rjiDI5gKs.Coordinate;
				bool nlUvdlPsZjI = R4rjiDI5gKs.Direction == "Y";
				double s5mvd9ZnPdj = 0.3;
				List<AnalyticalPreviewFrame> list3 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) =>
				{
					if (!nlUvdlPsZjI)
					{
						if (Math.Abs(m.X1 - ge4vdMIyTdi) >= s5mvd9ZnPdj)
						{
							return false;
						}
						return Math.Abs(m.X2 - ge4vdMIyTdi) < s5mvd9ZnPdj;
					}
					return !(Math.Abs(m.Y1 - ge4vdMIyTdi) >= s5mvd9ZnPdj) && Math.Abs(m.Y2 - ge4vdMIyTdi) < s5mvd9ZnPdj;
				}).ToList();
				List<AnalyticalPreviewArea> list4 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs((nlUvdlPsZjI ? pt.Y : pt.X) - ge4vdMIyTdi) < s5mvd9ZnPdj)).ToList();
				double num6 = double.MaxValue;
				double num7 = double.MinValue;
				double num8 = double.MaxValue;
				double num9 = double.MinValue;
				foreach (AnalyticalPreviewFrame item6 in list3)
				{
					double val = (nlUvdlPsZjI ? item6.X1 : item6.Y1);
					double val2 = (nlUvdlPsZjI ? item6.X2 : item6.Y2);
					num6 = Math.Min(num6, Math.Min(val, val2));
					num7 = Math.Max(num7, Math.Max(val, val2));
					num8 = Math.Min(num8, Math.Min(item6.Z1, item6.Z2));
					num9 = Math.Max(num9, Math.Max(item6.Z1, item6.Z2));
				}
				foreach (AnalyticalPreviewArea item7 in list4)
				{
					foreach (XYZ point3 in item7.Points)
					{
						double val3 = (nlUvdlPsZjI ? point3.X : point3.Y);
						num6 = Math.Min(num6, val3);
						num7 = Math.Max(num7, val3);
						num8 = Math.Min(num8, point3.Z);
						num9 = Math.Max(num9, point3.Z);
					}
				}
				string dTTvdxEE14v = (nlUvdlPsZjI ? "X" : "Y");
				foreach (AnalyticalPreviewGrid item8 in veIjiT3A97L.Where((AnalyticalPreviewGrid g) => g.Direction == dTTvdxEE14v).ToList())
				{
					num6 = Math.Min(num6, item8.Coordinate);
					num7 = Math.Max(num7, item8.Coordinate);
				}
				if (PUFji3JCP2E.Count > 0)
				{
					foreach (AnalyticalPreviewStory item9 in PUFji3JCP2E)
					{
						num8 = Math.Min(num8, item9.Elevation);
						num9 = Math.Max(num9, item9.Elevation);
					}
				}
				if (num6 == double.MaxValue || num8 == double.MaxValue)
				{
					num6 = -10.0;
					num7 = 10.0;
					num8 = -10.0;
					num9 = 10.0;
				}
				double num10 = 2.0;
				double num11 = 2.0;
				sL0jiGPw6uK = num6 - num10;
				Vsdjihg4bMP = num7 + num10;
				RgHjiwd0oys = num8 - num11;
				jCGjiQGvwOi = num9 + num11;
			}
			else
			{
				sL0jiGPw6uK = -10.0;
				Vsdjihg4bMP = 10.0;
				RgHjiwd0oys = -10.0;
				jCGjiQGvwOi = 10.0;
			}
			return;
		}
		((UIElement)BorderStoryNav).Visibility = System.Windows.Visibility.Collapsed;
		OZRjUlgREhD(out var double_, out var double_2, out var double_3);
		List<XYZ> list5 = new List<XYZ>();
		foreach (AnalyticalPreviewFrame item10 in BawjiNh0XS1)
		{
			list5.Add(new XYZ(item10.X1, item10.Y1, item10.Z1));
			list5.Add(new XYZ(item10.X2, item10.Y2, item10.Z2));
		}
		foreach (AnalyticalPreviewArea item11 in zT6jickwuw6)
		{
			list5.AddRange(item11.Points);
		}
		if (list5.Count != 0)
		{
			double num12 = 0.0;
			foreach (XYZ item12 in list5)
			{
				double num13 = Math.Sqrt(Math.Pow(item12.X - double_, 2.0) + Math.Pow(item12.Y - double_2, 2.0) + Math.Pow(item12.Z - double_3, 2.0));
				if (num13 > num12)
				{
					num12 = num13;
				}
			}
			double num14 = num12 * 1.15;
			sL0jiGPw6uK = 0.0 - num14;
			Vsdjihg4bMP = num14;
			RgHjiwd0oys = 0.0 - num14;
			jCGjiQGvwOi = num14;
		}
		else
		{
			sL0jiGPw6uK = -10.0;
			Vsdjihg4bMP = 10.0;
			RgHjiwd0oys = -10.0;
			jCGjiQGvwOi = 10.0;
		}
	}

	private void OZRjUlgREhD(out double double_12, out double double_13, out double double_14)
	{
		double_12 = 0.0;
		double_13 = 0.0;
		double_14 = 0.0;
		List<XYZ> list = new List<XYZ>();
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			list.Add(new XYZ(item.X1, item.Y1, item.Z1));
			list.Add(new XYZ(item.X2, item.Y2, item.Z2));
		}
		foreach (AnalyticalPreviewArea item2 in zT6jickwuw6)
		{
			list.AddRange(item2.Points);
		}
		if (list.Count > 0)
		{
			double_12 = list.Average((XYZ p) => p.X);
			double_13 = list.Average((XYZ p) => p.Y);
			double_14 = list.Average((XYZ p) => p.Z);
		}
		NO9je1DjfCu = new XYZ(double_12, double_13, double_14);
	}

	private Point Project(double x, double y, double z)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			if (((Selector)CbViewMode).SelectedIndex != 1)
			{
				double x2 = NO9je1DjfCu.X;
				double y2 = NO9je1DjfCu.Y;
				double z2 = NO9je1DjfCu.Z;
				double double_ = x - x2;
				double double_2 = y - y2;
				double double_3 = z - z2;
				Tuple<double, double> tuple = GridSnapHelper.lCejlRMjLPn(double_, double_2, double_3, gVSji0MAFQ6, IR2jiXxPJWp);
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				double num = 40.0 + (item - sL0jiGPw6uK) * UJeji6cgZtD + SEVjeIftBG7;
				double num2 = 40.0 + (jCGjiQGvwOi - item2) * UJeji6cgZtD + n9bjeyGxQ3F;
				return new Point(num, num2);
			}
			double num3 = ((R4rjiDI5gKs?.Direction == "Y") ? x : y);
			double num4 = 40.0 + (num3 - sL0jiGPw6uK) * UJeji6cgZtD + SEVjeIftBG7;
			double num5 = 40.0 + (jCGjiQGvwOi - z) * UJeji6cgZtD + n9bjeyGxQ3F;
			return new Point(num4, num5);
		}
		double num6 = 40.0 + (x - sL0jiGPw6uK) * UJeji6cgZtD + SEVjeIftBG7;
		double num7 = 40.0 + (jCGjiQGvwOi - y) * UJeji6cgZtD + n9bjeyGxQ3F;
		return new Point(num6, num7);
	}

	private void pYqjUMHgb1v()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 226, 226, 233));
		DoubleCollection strokeDashArray = new DoubleCollection(new double[2] { 4.0, 4.0 });
		double z = ((PUFji3JCP2E.Count <= 0) ? 0.0 : PUFji3JCP2E.Min((AnalyticalPreviewStory s) => s.Elevation));
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			Point val = Project(0.0, RgHjiwd0oys, 0.0);
			double y = val.Y;
			val = Project(0.0, jCGjiQGvwOi, 0.0);
			double y2 = val.Y;
			val = Project(sL0jiGPw6uK, 0.0, 0.0);
			double x = val.X;
			val = Project(Vsdjihg4bMP, 0.0, 0.0);
			double x2 = val.X;
			{
				foreach (AnalyticalPreviewGrid item in veIjiT3A97L)
				{
					if (item.Direction == "X")
					{
						val = Project(item.Coordinate, 0.0, 0.0);
						double x3 = val.X;
						System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
						{
							X1 = x3,
							Y1 = y + 50.0,
							X2 = x3,
							Y2 = y2 - 50.0,
							Stroke = stroke,
							StrokeThickness = 0.8 / num,
							StrokeDashArray = strokeDashArray,
							IsHitTestVisible = false
						};
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
						HqmjU9RUvrL(item.Name, x3, y + 50.0);
						HqmjU9RUvrL(item.Name, x3, y2 - 50.0);
					}
					else
					{
						val = Project(0.0, item.Coordinate, 0.0);
						double y3 = val.Y;
						System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
						{
							X1 = x - 50.0,
							Y1 = y3,
							X2 = x2 + 50.0,
							Y2 = y3,
							Stroke = stroke,
							StrokeThickness = 0.8 / num,
							StrokeDashArray = strokeDashArray,
							IsHitTestVisible = false
						};
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
						HqmjU9RUvrL(item.Name, x - 50.0, y3);
						HqmjU9RUvrL(item.Name, x2 + 50.0, y3);
					}
				}
				return;
			}
		}
		double x4 = (from g in veIjiT3A97L
			where g.Direction == "X"
			select g.Coordinate).DefaultIfEmpty(-10.0).Min();
		double x5 = (from g in veIjiT3A97L
			where g.Direction == "X"
			select g.Coordinate).DefaultIfEmpty(10.0).Max();
		double y4 = (from g in veIjiT3A97L
			where g.Direction == "Y"
			select g.Coordinate).DefaultIfEmpty(-10.0).Min();
		double y5 = (from g in veIjiT3A97L
			where g.Direction == "Y"
			select g.Coordinate).DefaultIfEmpty(10.0).Max();
		foreach (AnalyticalPreviewGrid item2 in veIjiT3A97L)
		{
			if (item2.Direction == "X")
			{
				Point val2 = Project(item2.Coordinate, y4, z);
				Point val3 = Project(item2.Coordinate, y5, z);
				System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
				{
					X1 = val2.X,
					Y1 = val2.Y,
					X2 = val3.X,
					Y2 = val3.Y,
					Stroke = stroke,
					StrokeThickness = 0.5 / num,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
			}
			else
			{
				Point val4 = Project(x4, item2.Coordinate, z);
				Point val5 = Project(x5, item2.Coordinate, z);
				System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
				{
					X1 = val4.X,
					Y1 = val4.Y,
					X2 = val5.X,
					Y2 = val5.Y,
					Stroke = stroke,
					StrokeThickness = 0.5 / num,
					StrokeDashArray = strokeDashArray,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
			}
		}
	}

	private void HqmjU9RUvrL(string string_3, double double_12, double double_13)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (num <= 0.0)
		{
			num = 1.0;
		}
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 24.0 / num,
			Height = 24.0 / num,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 140, 160)),
			StrokeThickness = 1.0 / num,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 22, 22, 24)),
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_12 - 12.0 / num);
		Canvas.SetTop(element, double_13 - 12.0 / num);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		TextBlock textBlock = new TextBlock
		{
			Text = string_3,
			FontSize = 10.0 / num,
			Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 140, 160)),
			FontWeight = FontWeights.SemiBold,
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		Canvas.SetLeft(textBlock, double_12 - desiredSize.Width / 2.0);
		desiredSize = textBlock.DesiredSize;
		Canvas.SetTop(textBlock, double_13 - desiredSize.Height / 2.0);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(textBlock);
	}

	private void XwqjUxThatd()
	{
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_072e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		double kg4vdN4oYvp = aS0jiJwxQyR?.Elevation ?? 0.0;
		double wdxvdcMhwD5 = 0.001;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, 74, 159, 229));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 74, 159, 229));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, 150, 150, 160));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 150, 150, 160));
		SolidColorBrush brush_ = new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 200, byte.MaxValue));
		SolidColorBrush brush_2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(210, 210, 220));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Colors.Orange)
		{
			Opacity = 0.9
		};
		SolidColorBrush solidColorBrush6 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, 165, 0));
		SolidColorBrush solidColorBrush7 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, byte.MaxValue, 120, 0));
		foreach (AnalyticalPreviewArea item in zT6jickwuw6)
		{
			if (item.Points.Count < 3 || (((Selector)CbViewMode).SelectedIndex == 0 && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked != true && item.AreaType == "Wall") || (((Selector)CbViewMode).SelectedIndex == 0 && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked != true && item.AreaType != "Wall") || (((Selector)CbViewMode).SelectedIndex == 0 && !item.Points.Any((XYZ pt) => Math.Abs(pt.Z - kg4vdN4oYvp) < wdxvdcMhwD5)))
			{
				continue;
			}
			Polygon polygon = new Polygon
			{
				Fill = (item.IsSelected ? ((item.AreaType == "Wall") ? solidColorBrush7 : solidColorBrush6) : ((!(item.AreaType == "Wall")) ? solidColorBrush : solidColorBrush3)),
				Stroke = (item.IsSelected ? solidColorBrush5 : ((item.AreaType == "Wall") ? solidColorBrush4 : solidColorBrush2)),
				StrokeThickness = (item.IsSelected ? 2.5 : 1.2) / num,
				IsHitTestVisible = false
			};
			foreach (XYZ point in item.Points)
			{
				polygon.Points.Add(Project(point.X, point.Y, point.Z));
			}
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
			if (!(item.AreaType == "Wall") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectWall).IsChecked != true)
			{
				if (item.AreaType != "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectSlab).IsChecked == true)
				{
					double x = item.Points.Average((XYZ pt) => pt.X);
					double y = item.Points.Average((XYZ pt) => pt.Y);
					double z = item.Points.Average((XYZ pt) => pt.Z);
					Point val = Project(x, y, z);
					QSqjLpWFrX0($"S{Math.Round(item.Thickness * 1000.0, 0)}", val.X, val.Y, brush_);
				}
			}
			else
			{
				double x2 = item.Points.Average((XYZ pt) => pt.X);
				double y2 = item.Points.Average((XYZ pt) => pt.Y);
				double z2 = item.Points.Average((XYZ pt) => pt.Z);
				Point val2 = Project(x2, y2, z2);
				QSqjLpWFrX0($"W{Math.Round(item.Thickness * 1000.0, 0)}", val2.X, val2.Y, brush_2);
			}
		}
		Polygon polygon2;
		System.Windows.Shapes.Line line;
		if (ypQjiSDGW5C == EditMode.MovePanel && uXhjiWAuCgW != null && XWkji8hEaXi != null && iOmji5jkX8i != null)
		{
			XYZ xYZ = iOmji5jkX8i - XWkji8hEaXi;
			polygon2 = new Polygon();
			polygon2.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, 165, 0));
			polygon2.Stroke = Brushes.Orange;
			polygon2.StrokeThickness = 1.5 / num;
			polygon2.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
			polygon2.IsHitTestVisible = false;
			Polygon polygon3 = polygon2;
			foreach (XYZ point2 in ((AnalyticalPreviewArea)uXhjiWAuCgW).Points)
			{
				polygon3.Points.Add(Project(point2.X + xYZ.X, point2.Y + xYZ.Y, point2.Z + xYZ.Z));
			}
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon3);
			Point val3 = Project(XWkji8hEaXi.X, XWkji8hEaXi.Y, XWkji8hEaXi.Z);
			Point val4 = Project(iOmji5jkX8i.X, iOmji5jkX8i.Y, iOmji5jkX8i.Z);
			line = new System.Windows.Shapes.Line();
			line.X1 = val3.X;
			line.Y1 = val3.Y;
			line.X2 = val4.X;
			line.Y2 = val4.Y;
			line.Stroke = Brushes.Orange;
			line.StrokeThickness = 1.5 / num;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			line.IsHitTestVisible = false;
			System.Windows.Shapes.Line element = line;
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
		AnalyticalPreviewArea analyticalPreviewArea;
		if (ypQjiSDGW5C == EditMode.MovePanel)
		{
			analyticalPreviewArea = (AnalyticalPreviewArea)uXhjiWAuCgW;
		}
		else
		{
			analyticalPreviewArea = (AnalyticalPreviewArea)((ypQjiSDGW5C != EditMode.DragPanelEdge) ? null : CfSjiOagaYD);
		}
		if (analyticalPreviewArea != null && ((Selector)CbViewMode).SelectedIndex == 0)
		{
			foreach (XYZ point3 in analyticalPreviewArea.Points)
			{
				Point val5 = Project(point3.X, point3.Y, point3.Z);
				System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
				{
					Width = 10.0 / num,
					Height = 10.0 / num,
					Fill = Brushes.Yellow,
					Stroke = Brushes.Black,
					StrokeThickness = 1.0 / num,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element2, val5.X - 5.0 / num);
				Canvas.SetTop(element2, val5.Y - 5.0 / num);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			}
			for (int num2 = 0; num2 < analyticalPreviewArea.Points.Count; num2++)
			{
				XYZ xYZ2 = analyticalPreviewArea.Points[num2];
				XYZ xYZ3 = analyticalPreviewArea.Points[(num2 + 1) % analyticalPreviewArea.Points.Count];
				XYZ xYZ4 = new XYZ((xYZ2.X + xYZ3.X) / 2.0, (xYZ2.Y + xYZ3.Y) / 2.0, (xYZ2.Z + xYZ3.Z) / 2.0);
				Point val6 = Project(xYZ4.X, xYZ4.Y, xYZ4.Z);
				System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
				{
					Width = 8.0 / num,
					Height = 8.0 / num,
					Fill = Brushes.Orange,
					Stroke = Brushes.Black,
					StrokeThickness = 1.0 / num,
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element3, val6.X - 4.0 / num);
				Canvas.SetTop(element3, val6.Y - 4.0 / num);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
			}
		}
		if (ypQjiSDGW5C != EditMode.DragPanelEdge || CfSjiOagaYD == null)
		{
			return;
		}
		int num3 = ((kCIjiq7ARKN != -1) ? kCIjiq7ARKN : J2ijigCHVAL);
		if (num3 != -1 && num3 < ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count)
		{
			XYZ xYZ5 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[num3];
			XYZ xYZ6 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[(num3 + 1) % ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count];
			Point val7 = Project(xYZ5.X, xYZ5.Y, xYZ5.Z);
			Point val8 = Project(xYZ6.X, xYZ6.Y, xYZ6.Z);
			System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
			{
				X1 = val7.X,
				Y1 = val7.Y,
				X2 = val8.X,
				Y2 = val8.Y,
				Stroke = ((kCIjiq7ARKN == -1) ? Brushes.Orange : Brushes.OrangeRed),
				StrokeThickness = ((kCIjiq7ARKN == -1) ? 2.0 : 3.5) / num,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
		}
		if (kCIjiq7ARKN == -1 || hyajia7nXgZ == null || WcPjiK5pjxQ == null)
		{
			return;
		}
		XYZ xYZ7 = WcPjiK5pjxQ - hyajia7nXgZ;
		polygon2 = new Polygon();
		polygon2.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, 69, 0));
		polygon2.Stroke = Brushes.OrangeRed;
		polygon2.StrokeThickness = 1.5 / num;
		polygon2.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
		polygon2.IsHitTestVisible = false;
		Polygon polygon4 = polygon2;
		int count = ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count;
		int num4 = kCIjiq7ARKN;
		int num5 = (num4 + 1) % count;
		for (int num6 = 0; num6 < count; num6++)
		{
			XYZ xYZ8 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[num6];
			if (num6 == num4 || num6 == num5)
			{
				polygon4.Points.Add(Project(xYZ8.X + xYZ7.X, xYZ8.Y + xYZ7.Y, xYZ8.Z + xYZ7.Z));
			}
			else
			{
				polygon4.Points.Add(Project(xYZ8.X, xYZ8.Y, xYZ8.Z));
			}
		}
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon4);
		Point val9 = Project(hyajia7nXgZ.X, hyajia7nXgZ.Y, hyajia7nXgZ.Z);
		Point val10 = Project(WcPjiK5pjxQ.X, WcPjiK5pjxQ.Y, WcPjiK5pjxQ.Z);
		line = new System.Windows.Shapes.Line();
		line.X1 = val9.X;
		line.Y1 = val9.Y;
		line.X2 = val10.X;
		line.Y2 = val10.Y;
		line.Stroke = Brushes.OrangeRed;
		line.StrokeThickness = 1.5 / num;
		line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
		line.IsHitTestVisible = false;
		System.Windows.Shapes.Line element5 = line;
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
	}

	private void RjPjUmPkIxY()
	{
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		double num2 = aS0jiJwxQyR?.Elevation ?? 0.0;
		double num3 = 0.001;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(Colors.Orange);
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			if (((Selector)CbViewMode).SelectedIndex != 0)
			{
				if ((item.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked != true) || (item.FrameType == "Beam" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked != true) || (item.FrameType == "Pile" && ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked != true))
				{
					continue;
				}
				if (!(item.FrameType == "Pile"))
				{
					Point val = Project(item.X1, item.Y1, item.Z1);
					Point val2 = Project(item.X2, item.Y2, item.Z2);
					System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
					{
						X1 = val.X,
						Y1 = val.Y,
						X2 = val2.X,
						Y2 = val2.Y,
						Stroke = (item.IsSelected ? solidColorBrush3 : ((!(item.FrameType == "Column")) ? solidColorBrush : solidColorBrush2)),
						StrokeThickness = (item.IsSelected ? 3.0 : ((!(item.FrameType == "Column")) ? 1.8 : 2.5)) / num,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
					if (!(item.FrameType == "Column") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked != true)
					{
						if (!(item.FrameType == "Beam") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectBeam).IsChecked != true)
						{
							continue;
						}
						double num4 = val2.X - val.X;
						double num5 = val2.Y - val.Y;
						double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
						double num7 = 0.0;
						double num8 = 0.0;
						double num9 = -1.0;
						if (!(num6 <= 0.001))
						{
							num7 = Math.Atan2(num5, num4) * 180.0 / Math.PI;
							if (!(num7 > 90.0))
							{
								if (num7 < -90.0)
								{
									num7 += 180.0;
								}
							}
							else
							{
								num7 -= 180.0;
							}
							num8 = (0.0 - num5) / num6;
							num9 = num4 / num6;
						}
						if (!(num9 <= 0.0))
						{
							num8 = 0.0 - num8;
							num9 = 0.0 - num9;
						}
						double double_ = (val.X + val2.X) / 2.0 + num8 * 8.0;
						double double_2 = (val.Y + val2.Y) / 2.0 + num9 * 8.0;
						QSqjLpWFrX0(item.SectionName, double_, double_2, solidColorBrush, num7);
						continue;
					}
					double num10 = val2.X - val.X;
					double num11 = val2.Y - val.Y;
					double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
					double num13 = 0.0;
					double num14 = 1.0;
					double num15 = 0.0;
					if (num12 > 0.001)
					{
						num13 = Math.Atan2(num11, num10) * 180.0 / Math.PI;
						if (num13 <= 90.0)
						{
							if (num13 < -90.0)
							{
								num13 += 180.0;
							}
						}
						else
						{
							num13 -= 180.0;
						}
						num14 = (0.0 - num11) / num12;
						num15 = num10 / num12;
					}
					if (!(num14 >= 0.0))
					{
						num14 = 0.0 - num14;
						num15 = 0.0 - num15;
					}
					double double_3 = (val.X + val2.X) / 2.0 + num14 * 12.0;
					double double_4 = (val.Y + val2.Y) / 2.0 + num15 * 12.0;
					QSqjLpWFrX0(item.SectionName, double_3, double_4, solidColorBrush2, num13);
				}
				else
				{
					Point val3 = Project(item.X1, item.Y1, item.Z1);
					SolidColorBrush brush_ = (item.IsSelected ? solidColorBrush3 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54)));
					cIljCiPRxbJ(val3.X, val3.Y, brush_);
				}
			}
			else
			{
				if ((item.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked != true) || (item.FrameType == "Beam" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked != true) || (item.FrameType == "Pile" && ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked != true))
				{
					continue;
				}
				if (!(item.FrameType == "Pile"))
				{
					if (item.FrameType == "Column")
					{
						double num16 = Math.Min(item.Z1, item.Z2);
						double num17 = Math.Max(item.Z1, item.Z2);
						bool flag = Math.Abs(num17 - num2) < 0.05;
						bool flag2 = !(num16 >= num2 - 0.05) && num17 > num2 + 0.05;
						bool flag3 = false;
						if (!flag && !flag2)
						{
							List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where((AnalyticalPreviewFrame fr) => fr.FrameType == "Column").ToList();
							if (list.Count > 0)
							{
								double num18 = list.Min((AnalyticalPreviewFrame fr) => Math.Min(fr.Z1, fr.Z2));
								if (Math.Abs(num16 - num2) < 0.05 && Math.Abs(num2 - num18) < 0.05)
								{
									flag3 = true;
								}
							}
						}
						if (!flag && !flag2 && !flag3)
						{
							continue;
						}
					}
					else if (Math.Abs(item.Z1 - num2) >= num3 && !(Math.Abs(item.Z2 - num2) < num3))
					{
						continue;
					}
					if (!(item.FrameType == "Column"))
					{
						Point val4 = Project(item.X1, item.Y1, item.Z1);
						Point val5 = Project(item.X2, item.Y2, item.Z2);
						System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
						{
							X1 = val4.X,
							Y1 = val4.Y,
							X2 = val5.X,
							Y2 = val5.Y,
							Stroke = (item.IsSelected ? solidColorBrush3 : solidColorBrush),
							StrokeThickness = (item.IsSelected ? 3.0 : 1.8) / num,
							IsHitTestVisible = false
						};
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
						if (item.IsSelected && ypQjiSDGW5C == EditMode.DragBeam && ((Selector)CbViewMode).SelectedIndex == 0)
						{
							System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
							{
								Width = 10.0 / num,
								Height = 10.0 / num,
								Fill = Brushes.Yellow,
								Stroke = Brushes.Black,
								StrokeThickness = 1.0 / num,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element3, val4.X - 5.0 / num);
							Canvas.SetTop(element3, val4.Y - 5.0 / num);
							((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
							System.Windows.Shapes.Ellipse element4 = new System.Windows.Shapes.Ellipse
							{
								Width = 10.0 / num,
								Height = 10.0 / num,
								Fill = Brushes.Yellow,
								Stroke = Brushes.Black,
								StrokeThickness = 1.0 / num,
								IsHitTestVisible = false
							};
							Canvas.SetLeft(element4, val5.X - 5.0 / num);
							Canvas.SetTop(element4, val5.Y - 5.0 / num);
							((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
						}
						if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectBeam).IsChecked != true)
						{
							continue;
						}
						double num19 = val5.X - val4.X;
						double num20 = val5.Y - val4.Y;
						double num21 = Math.Sqrt(num19 * num19 + num20 * num20);
						double num22 = 0.0;
						double num23 = 0.0;
						double num24 = -1.0;
						if (!(num21 <= 0.001))
						{
							num22 = Math.Atan2(num20, num19) * 180.0 / Math.PI;
							if (!(num22 <= 90.0))
							{
								num22 -= 180.0;
							}
							else if (num22 < -90.0)
							{
								num22 += 180.0;
							}
							num23 = (0.0 - num20) / num21;
							num24 = num19 / num21;
						}
						if (!(num24 <= 0.0))
						{
							num23 = 0.0 - num23;
							num24 = 0.0 - num24;
						}
						double double_5 = (val4.X + val5.X) / 2.0 + num23 * 8.0;
						double double_6 = (val4.Y + val5.Y) / 2.0 + num24 * 8.0;
						QSqjLpWFrX0(item.SectionName, double_5, double_6, solidColorBrush, num22);
					}
					else
					{
						Point val6 = Project(item.X1, item.Y1, item.Z1);
						double val7 = item.Width * UJeji6cgZtD;
						double val8 = item.Height * UJeji6cgZtD;
						val7 = Math.Max(val7, 4.0);
						val8 = Math.Max(val8, 4.0);
						Shape shape = ((item.SectionShape == "Circle") ? ((Shape)new System.Windows.Shapes.Ellipse
						{
							Width = val7,
							Height = val7,
							Fill = ((!item.IsSelected) ? solidColorBrush2 : solidColorBrush3),
							Stroke = (item.IsSelected ? solidColorBrush3 : Brushes.Transparent),
							StrokeThickness = 1.0 / num,
							IsHitTestVisible = false
						}) : ((Shape)new System.Windows.Shapes.Rectangle
						{
							Width = val7,
							Height = val8,
							Fill = (item.IsSelected ? solidColorBrush3 : solidColorBrush2),
							Stroke = (item.IsSelected ? solidColorBrush3 : Brushes.Transparent),
							StrokeThickness = 1.0 / num,
							IsHitTestVisible = false
						}));
						if (!(Math.Abs(item.Rotation) <= 0.001))
						{
							shape.RenderTransform = new RotateTransform(0.0 - item.Rotation);
							shape.RenderTransformOrigin = new Point(0.5, 0.5);
						}
						Canvas.SetLeft(shape, val6.X - val7 / 2.0);
						Canvas.SetTop(shape, val6.Y - ((!(item.SectionShape == "Circle")) ? val8 : val7) / 2.0);
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(shape);
						if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked == true)
						{
							QSqjLpWFrX0(item.SectionName, val6.X + 15.0, val6.Y, solidColorBrush2, -90.0);
						}
					}
				}
				else if (Math.Abs(item.Z1 - num2) < num3)
				{
					Point val9 = Project(item.X1, item.Y1, item.Z1);
					SolidColorBrush brush_2 = ((!item.IsSelected) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54)) : solidColorBrush3);
					cIljCiPRxbJ(val9.X, val9.Y, brush_2);
					if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked == true)
					{
						QSqjLpWFrX0("Kz=2500", val9.X + 15.0, val9.Y + 10.0, brush_2);
					}
				}
			}
		}
	}

	private void RDbjUjF023H()
	{
		//IL_0ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b21: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc9: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		if (ypQjiSDGW5C == EditMode.OffsetBeam && PYijidj6IFE != null && bnfjipsetY6 != null && swejitw7Sue != null)
		{
			Point val = Project(bnfjipsetY6.X, bnfjipsetY6.Y, bnfjipsetY6.Z);
			Point val2 = Project(swejitw7Sue.X, swejitw7Sue.Y, swejitw7Sue.Z);
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			line.X1 = val.X;
			line.Y1 = val.Y;
			line.X2 = val2.X;
			line.Y2 = val2.Y;
			line.Stroke = Brushes.Red;
			line.StrokeThickness = 1.8 / num;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
			line.IsHitTestVisible = false;
			System.Windows.Shapes.Line element = line;
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
		if (usDjizxubpO.Count > 0)
		{
			for (int i = 0; i < usDjizxubpO.Count - 1; i++)
			{
				Point val3 = Project(usDjizxubpO[i].X, usDjizxubpO[i].Y, usDjizxubpO[i].Z);
				Point val4 = Project(usDjizxubpO[i + 1].X, usDjizxubpO[i + 1].Y, usDjizxubpO[i + 1].Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val3.X;
				line.Y1 = val3.Y;
				line.X2 = val4.X;
				line.Y2 = val4.Y;
				line.Stroke = Brushes.Red;
				line.StrokeThickness = 1.5 / num;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element2 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
			}
		}
		if (FGbjiYxQL55 == null)
		{
			return;
		}
		if (ypQjiSDGW5C != EditMode.DrawPanel)
		{
			if (ypQjiSDGW5C != EditMode.SplitSlab || usDjizxubpO.Count != 1)
			{
				if (ypQjiSDGW5C == EditMode.DrawBeam && usDjizxubpO.Count == 1)
				{
					Point val5 = Project(usDjizxubpO[0].X, usDjizxubpO[0].Y, usDjizxubpO[0].Z);
					Point val6 = Project(FGbjiYxQL55.X, FGbjiYxQL55.Y, FGbjiYxQL55.Z);
					System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
					line.X1 = val5.X;
					line.Y1 = val5.Y;
					line.X2 = val6.X;
					line.Y2 = val6.Y;
					line.Stroke = Brushes.Red;
					line.StrokeThickness = 1.5 / num;
					line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
					line.IsHitTestVisible = false;
					System.Windows.Shapes.Line element3 = line;
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
				}
			}
			else
			{
				Point val7 = Project(usDjizxubpO[0].X, usDjizxubpO[0].Y, usDjizxubpO[0].Z);
				Point val8 = Project(FGbjiYxQL55.X, FGbjiYxQL55.Y, FGbjiYxQL55.Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val7.X;
				line.Y1 = val7.Y;
				line.X2 = val8.X;
				line.Y2 = val8.Y;
				line.Stroke = Brushes.Red;
				line.StrokeThickness = 1.5 / num;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element4 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
			}
		}
		else if (gipjiAk9dmM != PanelDrawMode.Rectangle || usDjizxubpO.Count != 1)
		{
			if (gipjiAk9dmM == PanelDrawMode.Polygon && usDjizxubpO.Count >= 1)
			{
				Point val9 = Project(usDjizxubpO[usDjizxubpO.Count - 1].X, usDjizxubpO[usDjizxubpO.Count - 1].Y, usDjizxubpO[usDjizxubpO.Count - 1].Z);
				Point val10 = Project(FGbjiYxQL55.X, FGbjiYxQL55.Y, FGbjiYxQL55.Z);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = val9.X;
				line.Y1 = val9.Y;
				line.X2 = val10.X;
				line.Y2 = val10.Y;
				line.Stroke = Brushes.Red;
				line.StrokeThickness = 1.5 / num;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element5 = line;
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
				if (usDjizxubpO.Count >= 2)
				{
					Point val11 = Project(usDjizxubpO[0].X, usDjizxubpO[0].Y, usDjizxubpO[0].Z);
					line = new System.Windows.Shapes.Line();
					line.X1 = val10.X;
					line.Y1 = val10.Y;
					line.X2 = val11.X;
					line.Y2 = val11.Y;
					line.Stroke = Brushes.Orange;
					line.StrokeThickness = 1.0 / num;
					line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
					line.IsHitTestVisible = false;
					System.Windows.Shapes.Line element6 = line;
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element6);
				}
			}
		}
		else
		{
			Point val12 = Project(usDjizxubpO[0].X, usDjizxubpO[0].Y, usDjizxubpO[0].Z);
			Point val13 = Project(FGbjiYxQL55.X, FGbjiYxQL55.Y, FGbjiYxQL55.Z);
			double num2 = Math.Min(val12.X, val13.X);
			double num3 = Math.Max(val12.X, val13.X);
			double num4 = Math.Min(val12.Y, val13.Y);
			double num5 = Math.Max(val12.Y, val13.Y);
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle();
			rectangle.Width = num3 - num2;
			rectangle.Height = num5 - num4;
			rectangle.Stroke = Brushes.Red;
			rectangle.StrokeThickness = 1.5 / num;
			rectangle.StrokeDashArray = new DoubleCollection(new double[2] { 2.0, 2.0 });
			rectangle.IsHitTestVisible = false;
			System.Windows.Shapes.Rectangle element7 = rectangle;
			Canvas.SetLeft(element7, num2);
			Canvas.SetTop(element7, num4);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element7);
		}
		if ((ypQjiSDGW5C != EditMode.DrawPanel && ypQjiSDGW5C != EditMode.SplitSlab && ypQjiSDGW5C != EditMode.DrawBeam && ypQjiSDGW5C != EditMode.OffsetBeam && ypQjiSDGW5C != EditMode.MovePanel && ypQjiSDGW5C != EditMode.DragPanelEdge) || FGbjiYxQL55 == null || ToOjiFYr546 == SnapType.None)
		{
			return;
		}
		Point val14 = Project(FGbjiYxQL55.X, FGbjiYxQL55.Y, FGbjiYxQL55.Z);
		double num6 = 12.0 / num;
		if (ToOjiFYr546 != SnapType.Midpoint)
		{
			if (ToOjiFYr546 != SnapType.Perpendicular)
			{
				if (ToOjiFYr546 != SnapType.Nearest)
				{
					System.Windows.Shapes.Ellipse element8 = new System.Windows.Shapes.Ellipse
					{
						Width = num6,
						Height = num6,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = 1.8 / num,
						Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
						IsHitTestVisible = false
					};
					Canvas.SetLeft(element8, val14.X - num6 / 2.0);
					Canvas.SetTop(element8, val14.Y - num6 / 2.0);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element8);
				}
				else
				{
					System.Windows.Shapes.Line element9 = new System.Windows.Shapes.Line
					{
						X1 = val14.X - num6 / 2.0,
						Y1 = val14.Y - num6 / 2.0,
						X2 = val14.X + num6 / 2.0,
						Y2 = val14.Y + num6 / 2.0,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = 1.8 / num,
						IsHitTestVisible = false
					};
					System.Windows.Shapes.Line element10 = new System.Windows.Shapes.Line
					{
						X1 = val14.X - num6 / 2.0,
						Y1 = val14.Y + num6 / 2.0,
						X2 = val14.X + num6 / 2.0,
						Y2 = val14.Y - num6 / 2.0,
						Stroke = Brushes.LimeGreen,
						StrokeThickness = 1.8 / num,
						IsHitTestVisible = false
					};
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element9);
					((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element10);
				}
			}
			else
			{
				System.Windows.Shapes.Rectangle element11 = new System.Windows.Shapes.Rectangle
				{
					Width = num6,
					Height = num6,
					Stroke = Brushes.LimeGreen,
					StrokeThickness = 1.8 / num,
					Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
					IsHitTestVisible = false
				};
				Canvas.SetLeft(element11, val14.X - num6 / 2.0);
				Canvas.SetTop(element11, val14.Y - num6 / 2.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element11);
			}
		}
		else
		{
			Polygon polygon = new Polygon
			{
				Stroke = Brushes.LimeGreen,
				StrokeThickness = 1.8 / num,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, 0, byte.MaxValue, 0)),
				IsHitTestVisible = false
			};
			polygon.Points.Add(new Point(val14.X, val14.Y - num6 / 2.0));
			polygon.Points.Add(new Point(val14.X - num6 / 2.0, val14.Y + num6 / 2.0));
			polygon.Points.Add(new Point(val14.X + num6 / 2.0, val14.Y + num6 / 2.0));
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
		}
	}

	private void c7ZjUNrlQqL(object sender, MouseWheelEventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? 0.8 : 1.25);
		double num2 = UJeji6cgZtD * num;
		if (num2 >= 0.001 && num2 <= 10000.0)
		{
			Point position = e.GetPosition((IInputElement)PlanCanvas);
			SEVjeIftBG7 = position.X - 40.0 - (position.X - 40.0 - SEVjeIftBG7) * num;
			n9bjeyGxQ3F = position.Y - 40.0 - (position.Y - 40.0 - n9bjeyGxQ3F) * num;
			UJeji6cgZtD = num2;
			CanvasScaleTransform.ScaleX = 1.0;
			CanvasScaleTransform.ScaleY = 1.0;
			GEYjljLAbnT.X = 0.0;
			GEYjljLAbnT.Y = 0.0;
			t6XjUVaN6Vx();
		}
	}

	private void WTYjUcwYXp7(object sender, MouseButtonEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)CanvasContainer).Focus();
		Point position = e.GetPosition((IInputElement)PlanCanvas);
		if (((Selector)CbViewMode).SelectedIndex == 0 && ypQjiSDGW5C == EditMode.DragBeam && tW0jivmNgcQ is AnalyticalPreviewFrame { FrameType: "Beam" } analyticalPreviewFrame)
		{
			Point val = Project(analyticalPreviewFrame.X1, analyticalPreviewFrame.Y1, analyticalPreviewFrame.Z1);
			Point val2 = Project(analyticalPreviewFrame.X2, analyticalPreviewFrame.Y2, analyticalPreviewFrame.Z2);
			double num = Math.Sqrt(Math.Pow(position.X - val.X, 2.0) + Math.Pow(position.Y - val.Y, 2.0));
			double num2 = Math.Sqrt(Math.Pow(position.X - val2.X, 2.0) + Math.Pow(position.Y - val2.Y, 2.0));
			if (!(num > 10.0) || num2 <= 10.0)
			{
				bJjjLy8WGLA();
				LB8jiEnZGqD = true;
				xOOji4hIIe8 = ((!(num >= num2)) ? 1 : 2);
				WurjioCglmH = analyticalPreviewFrame;
				zWWjif7saOy = false;
				QjGjiIx9eZ7 = true;
				((UIElement)sender).CaptureMouse();
				e.Handled = true;
				return;
			}
		}
		zWWjif7saOy = false;
		QjGjiIx9eZ7 = false;
		VyHji2b3vE5 = e.GetPosition((UIElement)sender);
		FNEjeAMRmZM = position;
		zQOjeFqZ93x = position;
		kVVjekVfvxs = false;
		((UIElement)sender).CaptureMouse();
	}

	private void MDsjUTxH4SZ(object sender, MouseButtonEventArgs e)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		if (!LB8jiEnZGqD)
		{
			zWWjif7saOy = false;
			((UIElement)sender).ReleaseMouseCapture();
			if (kVVjekVfvxs)
			{
				kVVjekVfvxs = false;
				Point position = e.GetPosition((IInputElement)PlanCanvas);
				double num = Math.Min(FNEjeAMRmZM.X, position.X);
				double num2 = Math.Max(FNEjeAMRmZM.X, position.X);
				double num3 = Math.Min(FNEjeAMRmZM.Y, position.Y);
				double num4 = Math.Max(FNEjeAMRmZM.Y, position.Y);
				double num5 = num2 - num;
				double num6 = num4 - num3;
				if (!(num5 < 5.0) && num6 >= 5.0)
				{
					bool bool_ = position.X >= FNEjeAMRmZM.X;
					bool bool_2 = (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)0 || (Keyboard.Modifiers & (ModifierKeys)4) > 0;
					Rect rect_ = new Rect(num, num3, num5, num6);
					eGVjC61jlv0(rect_, bool_, bool_2);
					e.Handled = true;
					return;
				}
				t6XjUVaN6Vx();
			}
			if (QjGjiIx9eZ7)
			{
				return;
			}
			Point position2 = e.GetPosition((IInputElement)PlanCanvas);
			if (oUFjC7Lsefx(position2))
			{
				return;
			}
			if (ypQjiSDGW5C == EditMode.DrawPanel || ypQjiSDGW5C == EditMode.DrawBeam || ypQjiSDGW5C == EditMode.SplitSlab)
			{
				j5YjL2IkWFK(position2);
			}
			else if (ypQjiSDGW5C != EditMode.OffsetBeam)
			{
				if (ypQjiSDGW5C == EditMode.MovePanel || ypQjiSDGW5C == EditMode.DragPanelEdge)
				{
					D75jUZCn6O0(position2);
				}
				else if (ypQjiSDGW5C != EditMode.MoveBeam && ypQjiSDGW5C != EditMode.CopyBeam)
				{
					qLWjU16S9Jm(position2);
				}
				else
				{
					bMWjUPhGBV0(position2);
				}
			}
			else
			{
				f26jU3H2k8q();
			}
		}
		else
		{
			LB8jiEnZGqD = false;
			WurjioCglmH = null;
			xOOji4hIIe8 = -1;
			MsGjik0tL4Z = null;
			((UIElement)sender).ReleaseMouseCapture();
			if (tW0jivmNgcQ != null)
			{
				iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
			}
			xisjLo7Jfr5();
			t6XjUVaN6Vx();
			((TextBlock)TxtStatus).Text = "Đã thay đổi chiều dài dầm.";
			e.Handled = true;
		}
	}

	private void f26jU3H2k8q()
	{
		if (PYijidj6IFE != null && bnfjipsetY6 != null && swejitw7Sue != null)
		{
			bJjjLy8WGLA();
			AnalyticalPreviewFrame item = new AnalyticalPreviewFrame
			{
				Id = Guid.NewGuid().ToString(),
				PhysicalId = ElementId.InvalidElementId,
				Category = ((AnalyticalPreviewElement)PYijidj6IFE).Category,
				Name = ((AnalyticalPreviewElement)PYijidj6IFE).Name + " (Offset)",
				SectionTypeId = ((AnalyticalPreviewElement)PYijidj6IFE).SectionTypeId,
				SectionName = ((AnalyticalPreviewElement)PYijidj6IFE).SectionName,
				MaterialName = ((AnalyticalPreviewElement)PYijidj6IFE).MaterialName,
				OverrideMaterialId = ((AnalyticalPreviewElement)PYijidj6IFE).OverrideMaterialId,
				LevelName = ((AnalyticalPreviewElement)PYijidj6IFE).LevelName,
				LevelElevation = ((AnalyticalPreviewElement)PYijidj6IFE).LevelElevation,
				FrameType = "Beam",
				X1 = bnfjipsetY6.X,
				Y1 = bnfjipsetY6.Y,
				Z1 = bnfjipsetY6.Z,
				X2 = swejitw7Sue.X,
				Y2 = swejitw7Sue.Y,
				Z2 = swejitw7Sue.Z,
				Rotation = ((AnalyticalPreviewFrame)PYijidj6IFE).Rotation,
				StructuralRole = ((AnalyticalPreviewFrame)PYijidj6IFE).StructuralRole,
				Width = ((AnalyticalPreviewFrame)PYijidj6IFE).Width,
				Height = ((AnalyticalPreviewFrame)PYijidj6IFE).Height
			};
			BawjiNh0XS1.Add(item);
			xisjLo7Jfr5();
			t6XjUVaN6Vx();
			((TextBlock)TxtStatus).Text = "Đã offset tạo dầm mới song song thành công. Tiếp tục chọn dầm để offset tiếp.";
		}
	}

	private void D75jUZCn6O0(Point point_3)
	{
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		double x = (point_3.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
		double y = jCGjiQGvwOi - (point_3.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
		double z = aS0jiJwxQyR?.Elevation ?? 0.0;
		XYZ xyz_ = new XYZ(x, y, z);
		XYZ xYZ = VRfjC3nAqSK(xyz_);
		if (ypQjiSDGW5C != EditMode.MovePanel)
		{
			if (ypQjiSDGW5C != EditMode.DragPanelEdge)
			{
				return;
			}
			if (CfSjiOagaYD == null)
			{
				AnalyticalPreviewArea analyticalPreviewArea = MoujURZ8Hw4(point_3);
				if (analyticalPreviewArea != null)
				{
					CfSjiOagaYD = analyticalPreviewArea;
					tW0jivmNgcQ = analyticalPreviewArea;
					((AnalyticalPreviewElement)CfSjiOagaYD).IsSelected = true;
					iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
					((TextBlock)TxtStatus).Text = "Đã chọn Sàn. Vui lòng click chọn CẠNH cần kéo tịnh tiến.";
					t6XjUVaN6Vx();
				}
				else
				{
					((TextBlock)TxtStatus).Text = "Không tìm thấy sàn nào tại vị trí click. Vui lòng click chọn lại.";
				}
				return;
			}
			if (kCIjiq7ARKN == -1)
			{
				int num = Y3bjUJxL2ak((AnalyticalPreviewArea)CfSjiOagaYD, point_3);
				if (num != -1)
				{
					kCIjiq7ARKN = num;
					((TextBlock)TxtStatus).Text = "Đã chọn Cạnh " + kCIjiq7ARKN + ". Click chọn ĐIỂM CƠ SỞ để bắt đầu kéo.";
					t6XjUVaN6Vx();
				}
				return;
			}
			if (hyajia7nXgZ != null)
			{
				XYZ xYZ2 = xYZ - hyajia7nXgZ;
				XYZ xYZ3 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[kCIjiq7ARKN];
				XYZ xYZ4 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[(kCIjiq7ARKN + 1) % ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count];
				double num2 = xYZ4.X - xYZ3.X;
				double num3 = xYZ4.Y - xYZ3.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 > 0.0001)
				{
					double num5 = (0.0 - num3) / num4;
					double num6 = num2 / num4;
					double num7 = xYZ2.X * num5 + xYZ2.Y * num6;
					xYZ2 = new XYZ(num5 * num7, num6 * num7, 0.0);
				}
				bJjjLy8WGLA();
				int count = ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count;
				int num8 = kCIjiq7ARKN;
				int index = (num8 + 1) % count;
				((AnalyticalPreviewArea)CfSjiOagaYD).Points[num8] = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[num8] + xYZ2;
				((AnalyticalPreviewArea)CfSjiOagaYD).Points[index] = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[index] + xYZ2;
				kCIjiq7ARKN = -1;
				hyajia7nXgZ = null;
				WcPjiK5pjxQ = null;
				FGbjiYxQL55 = null;
				xisjLo7Jfr5();
				t6XjUVaN6Vx();
				((TextBlock)TxtStatus).Text = "Đã kéo tịnh tiến cạnh sàn thành công. Rê chuột và click chọn cạnh mới để tiếp tục.";
				return;
			}
			XYZ xYZ5 = null;
			double num9 = double.MaxValue;
			double num10 = 15.0;
			for (int i = 0; i < ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count; i++)
			{
				XYZ xYZ6 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[i];
				Point val = Project(xYZ6.X, xYZ6.Y, xYZ6.Z);
				double num11 = rtajLV9Ocg5(point_3.X, point_3.Y, val.X, val.Y);
				if (num11 < num9 && !(num11 > num10))
				{
					num9 = num11;
					xYZ5 = xYZ6;
				}
			}
			for (int j = 0; j < ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count; j++)
			{
				XYZ xYZ7 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[j];
				XYZ xYZ8 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[(j + 1) % ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count];
				XYZ xYZ9 = new XYZ((xYZ7.X + xYZ8.X) / 2.0, (xYZ7.Y + xYZ8.Y) / 2.0, (xYZ7.Z + xYZ8.Z) / 2.0);
				Point val2 = Project(xYZ9.X, xYZ9.Y, xYZ9.Z);
				double num12 = rtajLV9Ocg5(point_3.X, point_3.Y, val2.X, val2.Y);
				if (num12 < num9 && num12 <= num10)
				{
					num9 = num12;
					xYZ5 = xYZ9;
				}
			}
			if (xYZ5 == null)
			{
				hyajia7nXgZ = xYZ;
			}
			else
			{
				hyajia7nXgZ = xYZ5;
			}
			((TextBlock)TxtStatus).Text = "Đã chọn điểm cơ sở. Click chọn ĐIỂM ĐÍCH để tịnh tiến cạnh.";
			t6XjUVaN6Vx();
		}
		else if (uXhjiWAuCgW != null)
		{
			if (XWkji8hEaXi == null)
			{
				XWkji8hEaXi = xYZ;
				((TextBlock)TxtStatus).Text = "Đã chọn điểm cơ sở. Click chọn ĐIỂM ĐÍCH để di chuyển sàn (Giữ Shift hoặc bật F8 để khóa phương X/Y).";
				t6XjUVaN6Vx();
				return;
			}
			XYZ xYZ10 = xYZ;
			XYZ xYZ11 = xYZ10 - XWkji8hEaXi;
			if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4) || (ChkOrtho != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked == true))
			{
				xYZ10 = ((!(Math.Abs(xYZ11.X) >= Math.Abs(xYZ11.Y))) ? new XYZ(XWkji8hEaXi.X, xYZ10.Y, XWkji8hEaXi.Z) : new XYZ(xYZ10.X, XWkji8hEaXi.Y, XWkji8hEaXi.Z));
			}
			XYZ xYZ12 = xYZ10 - XWkji8hEaXi;
			bJjjLy8WGLA();
			for (int k = 0; k < ((AnalyticalPreviewArea)uXhjiWAuCgW).Points.Count; k++)
			{
				((AnalyticalPreviewArea)uXhjiWAuCgW).Points[k] = ((AnalyticalPreviewArea)uXhjiWAuCgW).Points[k] + xYZ12;
			}
			XWkji8hEaXi = null;
			iOmji5jkX8i = null;
			FGbjiYxQL55 = null;
			xisjLo7Jfr5();
			t6XjUVaN6Vx();
			((TextBlock)TxtStatus).Text = "Đã di chuyển sàn thành công. Có thể click chọn điểm cơ sở mới để tiếp tục di chuyển.";
		}
		else
		{
			AnalyticalPreviewArea analyticalPreviewArea2 = MoujURZ8Hw4(point_3);
			if (analyticalPreviewArea2 == null)
			{
				((TextBlock)TxtStatus).Text = "Không tìm thấy sàn nào tại vị trí click. Vui lòng click chọn lại.";
				return;
			}
			uXhjiWAuCgW = analyticalPreviewArea2;
			tW0jivmNgcQ = analyticalPreviewArea2;
			((AnalyticalPreviewElement)uXhjiWAuCgW).IsSelected = true;
			iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
			((TextBlock)TxtStatus).Text = "Đã chọn Sàn. Click chọn ĐIỂM CƠ SỞ (ở góc hoặc trung điểm cạnh sàn) để bắt đầu di chuyển.";
			t6XjUVaN6Vx();
		}
	}

	private void bMWjUPhGBV0(Point point_3)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		double x = (point_3.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
		double y = jCGjiQGvwOi - (point_3.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
		double z = aS0jiJwxQyR?.Elevation ?? 0.0;
		XYZ xyz_ = new XYZ(x, y, z);
		XYZ xYZ = VRfjC3nAqSK(xyz_);
		if (tl5jiutJshG.Count == 0)
		{
			qLWjU16S9Jm(point_3);
			List<AnalyticalPreviewFrame> list = (from m in ih9jiBYvFUZ.OfType<AnalyticalPreviewFrame>()
				where m.FrameType == "Beam"
				select m).ToList();
			if (list.Count == 0 && tW0jivmNgcQ is AnalyticalPreviewFrame { FrameType: "Beam" } analyticalPreviewFrame)
			{
				list.Add(analyticalPreviewFrame);
			}
			if (list.Count <= 0)
			{
				((TextBlock)TxtStatus).Text = "Không tìm thấy dầm tại vị trí click. Vui lòng click chọn dầm.";
				return;
			}
			tl5jiutJshG.Clear();
			tl5jiutJshG.AddRange(list);
			foreach (AnalyticalPreviewFrame item2 in tl5jiutJshG)
			{
				item2.IsSelected = true;
			}
			((TextBlock)TxtStatus).Text = $"Đã chọn {tl5jiutJshG.Count} dầm. Click chọn ĐIỂM CƠ SỞ (Base point) trên màn hình.";
			t6XjUVaN6Vx();
			return;
		}
		if (G2jji1S6BPg != null)
		{
			XYZ xYZ2 = DH6ji7Li0j5 ?? xYZ;
			XYZ xYZ3 = xYZ2 - G2jji1S6BPg;
			double num = Math.Sqrt(xYZ3.X * xYZ3.X + xYZ3.Y * xYZ3.Y);
			if (num >= 0.001)
			{
				bJjjLy8WGLA();
				if (ypQjiSDGW5C != EditMode.MoveBeam)
				{
					if (ypQjiSDGW5C != EditMode.CopyBeam)
					{
						return;
					}
					List<AnalyticalPreviewFrame> list2 = new List<AnalyticalPreviewFrame>();
					foreach (AnalyticalPreviewFrame item3 in tl5jiutJshG)
					{
						AnalyticalPreviewFrame item = new AnalyticalPreviewFrame
						{
							Id = Guid.NewGuid().ToString(),
							PhysicalId = ElementId.InvalidElementId,
							Category = item3.Category,
							Name = item3.Name,
							SectionTypeId = item3.SectionTypeId,
							SectionName = item3.SectionName,
							MaterialName = item3.MaterialName,
							OverrideMaterialId = item3.OverrideMaterialId,
							LevelName = item3.LevelName,
							LevelElevation = item3.LevelElevation,
							FrameType = "Beam",
							X1 = item3.X1 + xYZ3.X,
							Y1 = item3.Y1 + xYZ3.Y,
							Z1 = item3.Z1,
							X2 = item3.X2 + xYZ3.X,
							Y2 = item3.Y2 + xYZ3.Y,
							Z2 = item3.Z2,
							Rotation = item3.Rotation,
							StructuralRole = item3.StructuralRole,
							Width = item3.Width,
							Height = item3.Height
						};
						list2.Add(item);
					}
					BawjiNh0XS1.AddRange(list2);
					int count = list2.Count;
					double value = Math.Round(num * 1000.0, 0);
					G2jji1S6BPg = xYZ2;
					DH6ji7Li0j5 = xYZ2;
					xisjLo7Jfr5();
					t6XjUVaN6Vx();
					((TextBlock)TxtStatus).Text = $"Đã sao chép {count} dầm ({value} mm). Tiếp tục click để copy tiếp, hoặc nhấn Esc để hoàn tất.";
					return;
				}
				foreach (AnalyticalPreviewFrame item4 in tl5jiutJshG)
				{
					item4.X1 += xYZ3.X;
					item4.Y1 += xYZ3.Y;
					item4.X2 += xYZ3.X;
					item4.Y2 += xYZ3.Y;
				}
				int count2 = tl5jiutJshG.Count;
				double value2 = Math.Round(num * 1000.0, 0);
				myHjUuCRhOX();
				xisjLo7Jfr5();
				t6XjUVaN6Vx();
				((TextBlock)TxtStatus).Text = $"Đã di chuyển thành công {count2} dầm một khoảng {value2} mm.";
			}
			else
			{
				((TextBlock)TxtStatus).Text = "Điểm đích trùng điểm cơ sở. Vui lòng click chọn điểm đích khác.";
			}
			return;
		}
		XYZ xYZ4 = null;
		double num2 = double.MaxValue;
		double num3 = 15.0;
		foreach (AnalyticalPreviewFrame item5 in tl5jiutJshG)
		{
			Point val = Project(item5.X1, item5.Y1, item5.Z1);
			Point val2 = Project(item5.X2, item5.Y2, item5.Z2);
			Point val3 = Project((item5.X1 + item5.X2) / 2.0, (item5.Y1 + item5.Y2) / 2.0, (item5.Z1 + item5.Z2) / 2.0);
			double num4 = rtajLV9Ocg5(point_3.X, point_3.Y, val.X, val.Y);
			double num5 = rtajLV9Ocg5(point_3.X, point_3.Y, val2.X, val2.Y);
			double num6 = rtajLV9Ocg5(point_3.X, point_3.Y, val3.X, val3.Y);
			if (num4 < num2 && num4 <= num3)
			{
				num2 = num4;
				xYZ4 = new XYZ(item5.X1, item5.Y1, item5.Z1);
			}
			if (num5 < num2 && num5 <= num3)
			{
				num2 = num5;
				xYZ4 = new XYZ(item5.X2, item5.Y2, item5.Z2);
			}
			if (num6 < num2 && num6 <= num3)
			{
				num2 = num6;
				xYZ4 = new XYZ((item5.X1 + item5.X2) / 2.0, (item5.Y1 + item5.Y2) / 2.0, (item5.Z1 + item5.Z2) / 2.0);
			}
		}
		G2jji1S6BPg = xYZ4 ?? xYZ;
		DH6ji7Li0j5 = G2jji1S6BPg;
		FGbjiYxQL55 = G2jji1S6BPg;
		string text = ((ypQjiSDGW5C != EditMode.MoveBeam) ? "sao chép" : "di chuyển");
		((TextBlock)TxtStatus).Text = "Đã chọn điểm cơ sở. Click chọn ĐIỂM ĐÍCH để " + text + " (Giữ Shift để khóa phương X/Y). Nhấn Esc để hủy.";
		t6XjUVaN6Vx();
	}

	private AnalyticalPreviewArea MoujURZ8Hw4(Point point_3)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		double num = 15.0;
		double num2 = double.MaxValue;
		AnalyticalPreviewArea result = null;
		double UOPvdRJNEkX = aS0jiJwxQyR?.Elevation ?? 0.0;
		double PoHvdJO1Jgp = 0.001;
		List<AnalyticalPreviewArea> list = zT6jickwuw6;
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			list = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(pt.Z - UOPvdRJNEkX) < PoHvdJO1Jgp)).ToList();
		}
		foreach (AnalyticalPreviewArea item in list)
		{
			if ((item.AreaType == "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked != true) || (item.AreaType != "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked != true))
			{
				continue;
			}
			List<Point> list2 = item.Points.Select((XYZ pt) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				return Project(pt.X, pt.Y, pt.Z);
			}).ToList();
			bool flag = l6fjUOHt7rn(point_3, list2);
			double num3 = double.MaxValue;
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				Point point_4 = list2[num4];
				Point point_5 = list2[(num4 + 1) % list2.Count];
				num3 = Math.Min(num3, dLVjU7Myu4u(point_3, point_4, point_5));
			}
			if (flag || num3 <= num)
			{
				double num5 = ((!flag) ? num3 : 0.0);
				if (num5 < num2)
				{
					num2 = num5;
					result = item;
				}
			}
		}
		return result;
	}

	private int Y3bjUJxL2ak(AnalyticalPreviewArea analyticalPreviewArea_0, Point point_3)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (analyticalPreviewArea_0 == null || analyticalPreviewArea_0.Points.Count < 2)
		{
			return -1;
		}
		double num = double.MaxValue;
		int result = -1;
		for (int i = 0; i < analyticalPreviewArea_0.Points.Count; i++)
		{
			XYZ xYZ = analyticalPreviewArea_0.Points[i];
			XYZ xYZ2 = analyticalPreviewArea_0.Points[(i + 1) % analyticalPreviewArea_0.Points.Count];
			Point point_4 = Project(xYZ.X, xYZ.Y, xYZ.Z);
			Point point_5 = Project(xYZ2.X, xYZ2.Y, xYZ2.Z);
			double num2 = dLVjU7Myu4u(point_3, point_4, point_5);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private void Me4jUD3AU8W()
	{
		//IL_0611: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0711: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)BorderTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
		HIhjeS3PSrt = null;
		sQCjeWVCFSJ = null;
		OUZje83Yt1l = 0.0;
		KnIje5iPBRf = null;
		if ((ChkShowTempDims != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowTempDims).IsChecked == false) || ((Selector)CbViewMode).SelectedIndex != 0 || ypQjiSDGW5C != EditMode.None || !(tW0jivmNgcQ is AnalyticalPreviewFrame analyticalPreviewFrame) || analyticalPreviewFrame.FrameType != "Beam")
		{
			return;
		}
		double num = aS0jiJwxQyR?.Elevation ?? 0.0;
		if (!(Math.Abs(analyticalPreviewFrame.Z1 - num) <= 0.001))
		{
			return;
		}
		double num2 = analyticalPreviewFrame.X2 - analyticalPreviewFrame.X1;
		double num3 = analyticalPreviewFrame.Y2 - analyticalPreviewFrame.Y1;
		if (!(Math.Sqrt(num2 * num2 + num3 * num3) >= 0.01))
		{
			return;
		}
		double num4 = Math.Atan2(num3, num2) * 180.0 / Math.PI;
		if (!(num4 >= 0.0))
		{
			num4 += 360.0;
		}
		XYZ xYZ = new XYZ((analyticalPreviewFrame.X1 + analyticalPreviewFrame.X2) / 2.0, (analyticalPreviewFrame.Y1 + analyticalPreviewFrame.Y2) / 2.0, analyticalPreviewFrame.Z1);
		double num5 = 8.0;
		XYZ xYZ2 = null;
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			if (!(item.FrameType == "Beam") || !(item.Id != analyticalPreviewFrame.Id) || !(Math.Abs(item.Z1 - analyticalPreviewFrame.Z1) < 0.05))
			{
				continue;
			}
			double num6 = item.X2 - item.X1;
			double num7 = item.Y2 - item.Y1;
			if (Math.Sqrt(num6 * num6 + num7 * num7) < 0.01)
			{
				continue;
			}
			double num8 = Math.Atan2(num7, num6) * 180.0 / Math.PI;
			if (!(num8 >= 0.0))
			{
				num8 += 360.0;
			}
			double num9 = Math.Abs(num4 - num8);
			if (!(num9 <= 180.0))
			{
				num9 = 360.0 - num9;
			}
			if (num9 >= 5.0 && !(Math.Abs(num9 - 180.0) < 5.0))
			{
				continue;
			}
			XYZ xYZ3 = jPXjLPb8rdL(xYZ, new XYZ(item.X1, item.Y1, item.Z1), new XYZ(item.X2, item.Y2, item.Z2));
			double num10 = num6 * num6 + num7 * num7;
			double num11 = 0.5;
			if (!(num10 <= 1E-06))
			{
				num11 = ((xYZ.X - item.X1) * num6 + (xYZ.Y - item.Y1) * num7) / num10;
			}
			if (num11 >= -0.01 && num11 <= 1.01)
			{
				double num12 = rtajLV9Ocg5(xYZ.X, xYZ.Y, xYZ3.X, xYZ3.Y);
				if (num12 > 0.05 && num12 < num5)
				{
					num5 = num12;
					xYZ2 = xYZ3;
					HIhjeS3PSrt = item;
					sQCjeWVCFSJ = null;
				}
			}
		}
		foreach (AnalyticalPreviewGrid item2 in veIjiT3A97L)
		{
			double num13 = ((item2.Direction == "X") ? 90 : 0);
			double num14 = Math.Abs(num4 - num13);
			if (!(num14 <= 180.0))
			{
				num14 = 360.0 - num14;
			}
			if (num14 >= 5.0 && !(Math.Abs(num14 - 180.0) < 5.0))
			{
				continue;
			}
			XYZ xYZ4 = null;
			xYZ4 = ((item2.Direction == "X") ? new XYZ(item2.Coordinate, xYZ.Y, xYZ.Z) : new XYZ(xYZ.X, item2.Coordinate, xYZ.Z));
			bool flag = false;
			bool flag2 = false;
			foreach (AnalyticalPreviewFrame item3 in BawjiNh0XS1)
			{
				if (!(item3.FrameType == "Beam") || !(Math.Abs(item3.Z1 - analyticalPreviewFrame.Z1) < 0.05) || !(((item2.Direction == "X") ? Math.Abs(item3.X1 - item2.Coordinate) : Math.Abs(item3.Y1 - item2.Coordinate)) < 0.05))
				{
					continue;
				}
				flag = true;
				if (!(item2.Direction == "X"))
				{
					double num15 = Math.Min(item3.X1, item3.X2);
					double num16 = Math.Max(item3.X1, item3.X2);
					if (xYZ4.X >= num15 - 0.01 && !(xYZ4.X > num16 + 0.01))
					{
						flag2 = true;
						break;
					}
				}
				else
				{
					double num17 = Math.Min(item3.Y1, item3.Y2);
					double num18 = Math.Max(item3.Y1, item3.Y2);
					if (xYZ4.Y >= num17 - 0.01 && xYZ4.Y <= num18 + 0.01)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag || flag2)
			{
				double num19 = rtajLV9Ocg5(xYZ.X, xYZ.Y, xYZ4.X, xYZ4.Y);
				if (num19 > 0.05 && num19 < num5)
				{
					num5 = num19;
					xYZ2 = xYZ4;
					sQCjeWVCFSJ = item2;
					HIhjeS3PSrt = null;
				}
			}
		}
		if (xYZ2 == null)
		{
			return;
		}
		OUZje83Yt1l = num5;
		double num20 = xYZ.X - xYZ2.X;
		double num21 = xYZ.Y - xYZ2.Y;
		double num22 = Math.Sqrt(num20 * num20 + num21 * num21);
		if (!(num22 <= 0.001))
		{
			KnIje5iPBRf = new XYZ(num20 / num22, num21 / num22, 0.0);
		}
		Point val = Project(xYZ.X, xYZ.Y, xYZ.Z);
		Point val2 = Project(xYZ2.X, xYZ2.Y, xYZ2.Z);
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
		line.X1 = val.X;
		line.Y1 = val.Y;
		line.X2 = val2.X;
		line.Y2 = val2.Y;
		line.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		line.StrokeThickness = 1.2;
		line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		line.IsHitTestVisible = false;
		System.Windows.Shapes.Line element = line;
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		G8AjUbBhTSI(val, val2);
		G8AjUbBhTSI(val2, val);
		try
		{
			Point val3 = ((UIElement)PlanCanvas).TranslatePoint(val, (UIElement)CanvasContainer);
			Point val4 = ((UIElement)PlanCanvas).TranslatePoint(val2, (UIElement)CanvasContainer);
			double num23 = val4.X - val3.X;
			double num24 = val4.Y - val3.Y;
			double num25 = Math.Sqrt(num23 * num23 + num24 * num24);
			Point val5 = new Point((val3.X + val4.X) / 2.0, (val3.Y + val4.Y) / 2.0);
			double num26 = 0.0;
			if (num25 > 0.001)
			{
				double num27 = num23 / num25;
				double num28 = 0.0 - num24 / num25;
				double num29 = num27;
				double num30 = 18.0;
				if (!(num29 <= 0.0))
				{
					num28 = 0.0 - num28;
					num29 = 0.0 - num29;
				}
				val5.X += num28 * num30;
				val5.Y += num29 * num30;
				num26 = Math.Atan2(num24, num23) * 180.0 / Math.PI;
				if (num26 <= 90.0 || !(num26 <= 270.0))
				{
					if (num26 < -90.0 && num26 >= -270.0)
					{
						num26 += 180.0;
					}
				}
				else
				{
					num26 -= 180.0;
				}
			}
			((FrameworkElement)BorderTempDimInput).Width = 65.0;
			((FrameworkElement)BorderTempDimInput).Height = 22.0;
			((FrameworkElement)BorderTempDimInput).Margin = new Thickness(val5.X - 32.5, val5.Y - 11.0, 0.0, 0.0);
			((System.Windows.Controls.TextBox)TxtTempDimInput).Text = Math.Round(OUZje83Yt1l * 1000.0, 0).ToString();
			((UIElement)BorderTempDimInput).RenderTransformOrigin = new Point(0.5, 0.5);
			((UIElement)BorderTempDimInput).RenderTransform = new RotateTransform(num26);
			((UIElement)BorderTempDimInput).Visibility = System.Windows.Visibility.Visible;
		}
		catch
		{
		}
	}

	private void G8AjUbBhTSI(Point point_3, Point point_4)
	{
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		double num2 = point_4.X - point_3.X;
		double num3 = point_4.Y - point_3.Y;
		double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
		if (num4 >= 0.001)
		{
			double num5 = (0.0 - num3) / num4;
			double num6 = num2 / num4;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = point_3.X - num5 * 4.0 / num - num2 / num4 * 2.0 / num,
				Y1 = point_3.Y - num6 * 4.0 / num - num3 / num4 * 2.0 / num,
				X2 = point_3.X + num5 * 4.0 / num + num2 / num4 * 2.0 / num,
				Y2 = point_3.Y + num6 * 4.0 / num + num3 / num4 * 2.0 / num,
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)),
				StrokeThickness = 1.5 / num,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		}
	}

	private void Im4jUvcifuG(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6)
		{
			if ((int)e.Key == 13)
			{
				MoEjiyjeppb = true;
				((UIElement)BorderTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
				t6XjUVaN6Vx();
				MoEjiyjeppb = false;
				e.Handled = true;
			}
		}
		else
		{
			eoSjUGvhXwj();
			e.Handled = true;
		}
	}

	private void COVjUB5V95x(object sender, RoutedEventArgs e)
	{
		if (!MoEjiyjeppb)
		{
			eoSjUGvhXwj();
			return;
		}
		((UIElement)BorderTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
		t6XjUVaN6Vx();
	}

	private void eoSjUGvhXwj()
	{
		if (((UIElement)BorderTempDimInput).Visibility != System.Windows.Visibility.Visible || !(tW0jivmNgcQ is AnalyticalPreviewFrame analyticalPreviewFrame) || analyticalPreviewFrame.FrameType != "Beam" || KnIje5iPBRf == null || !(OUZje83Yt1l > 0.001))
		{
			return;
		}
		if (double.TryParse(((System.Windows.Controls.TextBox)TxtTempDimInput).Text, out var result))
		{
			double num = result / 1000.0 - OUZje83Yt1l;
			if (!(Math.Abs(num) <= 0.001))
			{
				bJjjLy8WGLA();
				double num2 = KnIje5iPBRf.X * num;
				double num3 = KnIje5iPBRf.Y * num;
				analyticalPreviewFrame.X1 += num2;
				analyticalPreviewFrame.Y1 += num3;
				analyticalPreviewFrame.X2 += num2;
				analyticalPreviewFrame.Y2 += num3;
				((UIElement)BorderTempDimInput).Visibility = System.Windows.Visibility.Collapsed;
				t6XjUVaN6Vx();
				((TextBlock)TxtStatus).Text = $"Đã điều chỉnh dầm dịch chuyển một khoảng {Math.Round(num * 1000.0, 0)} mm.";
			}
		}
		else
		{
			MessageBox.Show("Vui lòng nhập một số nguyên khoảng cách (mm) hợp lệ.", "Lỗi nhập liệu");
		}
	}

	private void MlWjUhnH8XS(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1518: Unknown result type (might be due to invalid IL or missing references)
		//IL_151a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1526: Unknown result type (might be due to invalid IL or missing references)
		//IL_1527: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1023: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((UIElement)sender);
		Vector val = position - VyHji2b3vE5;
		if (kVVjekVfvxs)
		{
			zQOjeFqZ93x = e.GetPosition((IInputElement)PlanCanvas);
			t6XjUVaN6Vx();
			VyHji2b3vE5 = position;
			return;
		}
		if (!kVVjekVfvxs && e.LeftButton == MouseButtonState.Pressed && !LB8jiEnZGqD && !zWWjif7saOy && ypQjiSDGW5C == EditMode.None && ((Selector)CbViewMode).SelectedIndex == 0)
		{
			Point position2 = e.GetPosition((IInputElement)PlanCanvas);
			Vector val2 = position2 - FNEjeAMRmZM;
			if (val2.Length > 4.0)
			{
				kVVjekVfvxs = true;
				QjGjiIx9eZ7 = true;
				zQOjeFqZ93x = position2;
				t6XjUVaN6Vx();
				VyHji2b3vE5 = position;
				return;
			}
		}
		if (LB8jiEnZGqD && WurjioCglmH != null)
		{
			Point position3 = e.GetPosition((IInputElement)PlanCanvas);
			double x = (position3.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
			double y = jCGjiQGvwOi - (position3.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
			double num = aS0jiJwxQyR?.Elevation ?? 0.0;
			XYZ xYZ = new XYZ(x, y, num);
			XYZ xYZ2 = new XYZ(((AnalyticalPreviewFrame)WurjioCglmH).X1, ((AnalyticalPreviewFrame)WurjioCglmH).Y1, ((AnalyticalPreviewFrame)WurjioCglmH).Z1);
			XYZ xYZ3 = new XYZ(((AnalyticalPreviewFrame)WurjioCglmH).X2, ((AnalyticalPreviewFrame)WurjioCglmH).Y2, ((AnalyticalPreviewFrame)WurjioCglmH).Z2);
			XYZ xYZ4 = new XYZ(xYZ3.X - xYZ2.X, xYZ3.Y - xYZ2.Y, 0.0);
			if (xYZ4.GetLength() > 0.01)
			{
				XYZ xYZ5 = xYZ4.Normalize();
				XYZ xYZ6;
				if (xOOji4hIIe8 != 1)
				{
					double num2 = (xYZ - xYZ2).DotProduct(xYZ5);
					xYZ6 = xYZ2 + num2 * xYZ5;
					xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, xYZ3.Z);
				}
				else
				{
					double num3 = (xYZ - xYZ3).DotProduct(xYZ5);
					xYZ6 = xYZ3 + num3 * xYZ5;
					xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, xYZ2.Z);
				}
				MsGjik0tL4Z = null;
				double num4 = UQwjiZRUoZy.BeamBeamTolerance * 0.3048;
				double num5 = double.MaxValue;
				XYZ xYZ7 = null;
				XYZ xYZ8 = ((xOOji4hIIe8 != 1) ? xYZ2 : xYZ3);
				foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
				{
					if (!(item.FrameType == "Beam") || !(item.Id != ((AnalyticalPreviewElement)WurjioCglmH).Id) || !(Math.Abs(item.Z1 - num) < 0.001) || !(Math.Abs(item.Z2 - num) < 0.001))
					{
						continue;
					}
					XYZ xYZ9 = new XYZ(item.X1, item.Y1, item.Z1);
					XYZ xYZ10 = new XYZ(item.X2, item.Y2, item.Z2);
					XYZ xYZ11 = new XYZ(xYZ10.X - xYZ9.X, xYZ10.Y - xYZ9.Y, 0.0);
					double length = xYZ11.GetLength();
					if (length < 0.01)
					{
						continue;
					}
					XYZ xYZ12 = xYZ11.Normalize();
					if (Math.Abs(xYZ5.DotProduct(xYZ12)) > 0.9)
					{
						continue;
					}
					XYZ xYZ13 = pZ8jUqFN3Sg(xYZ8, xYZ5, xYZ9, xYZ12);
					if (xYZ13 == null)
					{
						continue;
					}
					double num6 = (xYZ13 - xYZ9).DotProduct(xYZ12);
					double num7 = UQwjiZRUoZy.BeamBeamTolerance * 0.3048;
					if (num6 >= 0.0 - num7 && num6 <= length + num7)
					{
						double num8 = Math.Sqrt(Math.Pow(xYZ6.X - xYZ13.X, 2.0) + Math.Pow(xYZ6.Y - xYZ13.Y, 2.0));
						if (num8 < num5 && num8 <= num4)
						{
							num5 = num8;
							xYZ7 = xYZ13;
						}
					}
				}
				foreach (AnalyticalPreviewGrid item2 in veIjiT3A97L)
				{
					if (!(item2.Direction == "X"))
					{
						if (item2.Direction == "Y" && Math.Abs(xYZ5.Y) > 0.01)
						{
							double num9 = (item2.Coordinate - xYZ8.Y) / xYZ5.Y;
							XYZ xYZ14 = xYZ8 + num9 * xYZ5;
							double num10 = rtajLV9Ocg5(xYZ.X, xYZ.Y, xYZ14.X, xYZ14.Y);
							if (num10 < num5 && num10 <= num4)
							{
								num5 = num10;
								xYZ7 = xYZ14;
							}
						}
					}
					else if (Math.Abs(xYZ5.X) > 0.01)
					{
						double num11 = (item2.Coordinate - xYZ8.X) / xYZ5.X;
						XYZ xYZ15 = xYZ8 + num11 * xYZ5;
						double num12 = rtajLV9Ocg5(xYZ.X, xYZ.Y, xYZ15.X, xYZ15.Y);
						if (num12 < num5 && num12 <= num4)
						{
							num5 = num12;
							xYZ7 = xYZ15;
						}
					}
				}
				SnapType toOjiFYr = ToOjiFYr546;
				XYZ xYZ16 = VRfjC3nAqSK(xYZ);
				SnapType toOjiFYr2 = ToOjiFYr546;
				ToOjiFYr546 = toOjiFYr;
				if (xYZ16 != null && toOjiFYr2 != SnapType.None)
				{
					double num13 = (xYZ16 - xYZ8).DotProduct(xYZ5);
					XYZ xYZ17 = xYZ8 + num13 * xYZ5;
					double num14 = rtajLV9Ocg5(xYZ.X, xYZ.Y, xYZ17.X, xYZ17.Y);
					if (!(num14 >= num5) && num14 <= num4)
					{
						num5 = num14;
						xYZ7 = xYZ17;
					}
				}
				if (xYZ7 != null)
				{
					xYZ6 = (MsGjik0tL4Z = new XYZ(xYZ7.X, xYZ7.Y, xYZ6.Z));
				}
				if (xOOji4hIIe8 != 1)
				{
					((AnalyticalPreviewFrame)WurjioCglmH).X2 = xYZ6.X;
					((AnalyticalPreviewFrame)WurjioCglmH).Y2 = xYZ6.Y;
					((AnalyticalPreviewFrame)WurjioCglmH).Z2 = xYZ6.Z;
				}
				else
				{
					((AnalyticalPreviewFrame)WurjioCglmH).X1 = xYZ6.X;
					((AnalyticalPreviewFrame)WurjioCglmH).Y1 = xYZ6.Y;
					((AnalyticalPreviewFrame)WurjioCglmH).Z1 = xYZ6.Z;
				}
			}
			t6XjUVaN6Vx();
			e.Handled = true;
			VyHji2b3vE5 = position;
			return;
		}
		if (zWWjif7saOy && val.Length > 0.0)
		{
			QjGjiIx9eZ7 = true;
			if (((Selector)CbViewMode).SelectedIndex != 2 || (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)0)
			{
				SEVjeIftBG7 += val.X;
				n9bjeyGxQ3F += val.Y;
				CanvasScaleTransform.ScaleX = 1.0;
				CanvasScaleTransform.ScaleY = 1.0;
				GEYjljLAbnT.X = 0.0;
				GEYjljLAbnT.Y = 0.0;
				t6XjUVaN6Vx();
			}
			else
			{
				Point val3 = Project(VPLjeuYYE4H.X, VPLjeuYYE4H.Y, VPLjeuYYE4H.Z);
				gVSji0MAFQ6 += val.X * 0.5;
				IR2jiXxPJWp = Math.Max(-89.5, Math.Min(89.5, IR2jiXxPJWp + val.Y * 0.5));
				Point val4 = Project(VPLjeuYYE4H.X, VPLjeuYYE4H.Y, VPLjeuYYE4H.Z);
				SEVjeIftBG7 += val3.X - val4.X;
				n9bjeyGxQ3F += val3.Y - val4.Y;
				t6XjUVaN6Vx();
			}
		}
		if (!zWWjif7saOy)
		{
			if ((ypQjiSDGW5C != EditMode.DrawPanel && ypQjiSDGW5C != EditMode.SplitSlab && ypQjiSDGW5C != EditMode.DrawBeam) || ((Selector)CbViewMode).SelectedIndex != 0)
			{
				if (ypQjiSDGW5C == EditMode.MovePanel && ((Selector)CbViewMode).SelectedIndex == 0)
				{
					Point position4 = e.GetPosition((IInputElement)PlanCanvas);
					double x2 = (position4.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
					double y2 = jCGjiQGvwOi - (position4.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
					double z = aS0jiJwxQyR?.Elevation ?? 0.0;
					XYZ xyz_ = new XYZ(x2, y2, z);
					if (uXhjiWAuCgW == null)
					{
						iOmji5jkX8i = null;
						FGbjiYxQL55 = null;
						ToOjiFYr546 = SnapType.None;
					}
					else if (XWkji8hEaXi == null)
					{
						FGbjiYxQL55 = VRfjC3nAqSK(xyz_);
						iOmji5jkX8i = null;
					}
					else
					{
						XYZ xYZ18 = VRfjC3nAqSK(xyz_);
						XYZ xYZ19 = xYZ18 - XWkji8hEaXi;
						if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4) || (ChkOrtho != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked == true))
						{
							xYZ18 = ((Math.Abs(xYZ19.X) >= Math.Abs(xYZ19.Y)) ? new XYZ(xYZ18.X, XWkji8hEaXi.Y, XWkji8hEaXi.Z) : new XYZ(XWkji8hEaXi.X, xYZ18.Y, XWkji8hEaXi.Z));
						}
						iOmji5jkX8i = xYZ18;
						FGbjiYxQL55 = iOmji5jkX8i;
					}
					t6XjUVaN6Vx();
				}
				else if (ypQjiSDGW5C == EditMode.DragPanelEdge && ((Selector)CbViewMode).SelectedIndex == 0)
				{
					Point position5 = e.GetPosition((IInputElement)PlanCanvas);
					double x3 = (position5.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
					double y3 = jCGjiQGvwOi - (position5.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
					double z2 = aS0jiJwxQyR?.Elevation ?? 0.0;
					XYZ xyz_2 = new XYZ(x3, y3, z2);
					if (CfSjiOagaYD != null)
					{
						Point position6 = e.GetPosition((IInputElement)PlanCanvas);
						if (kCIjiq7ARKN == -1)
						{
							J2ijigCHVAL = Y3bjUJxL2ak((AnalyticalPreviewArea)CfSjiOagaYD, position6);
							FGbjiYxQL55 = null;
						}
						else
						{
							J2ijigCHVAL = -1;
							if (hyajia7nXgZ == null)
							{
								XYZ xYZ20 = null;
								double num15 = double.MaxValue;
								double num16 = 15.0;
								for (int i = 0; i < ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count; i++)
								{
									XYZ xYZ21 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[i];
									Point val5 = Project(xYZ21.X, xYZ21.Y, xYZ21.Z);
									double num17 = rtajLV9Ocg5(position5.X, position5.Y, val5.X, val5.Y);
									if (!(num17 >= num15) && num17 <= num16)
									{
										num15 = num17;
										xYZ20 = xYZ21;
									}
								}
								for (int j = 0; j < ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count; j++)
								{
									XYZ xYZ22 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[j];
									XYZ xYZ23 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[(j + 1) % ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count];
									XYZ xYZ24 = new XYZ((xYZ22.X + xYZ23.X) / 2.0, (xYZ22.Y + xYZ23.Y) / 2.0, (xYZ22.Z + xYZ23.Z) / 2.0);
									Point val6 = Project(xYZ24.X, xYZ24.Y, xYZ24.Z);
									double num18 = rtajLV9Ocg5(position5.X, position5.Y, val6.X, val6.Y);
									if (num18 < num15 && !(num18 > num16))
									{
										num15 = num18;
										xYZ20 = xYZ24;
									}
								}
								if (xYZ20 == null)
								{
									FGbjiYxQL55 = null;
									ToOjiFYr546 = SnapType.None;
								}
								else
								{
									FGbjiYxQL55 = xYZ20;
									ToOjiFYr546 = SnapType.Endpoint;
								}
								WcPjiK5pjxQ = null;
							}
							else
							{
								XYZ xYZ25 = VRfjC3nAqSK(xyz_2);
								XYZ xYZ26 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[kCIjiq7ARKN];
								XYZ xYZ27 = ((AnalyticalPreviewArea)CfSjiOagaYD).Points[(kCIjiq7ARKN + 1) % ((AnalyticalPreviewArea)CfSjiOagaYD).Points.Count];
								double num19 = xYZ27.X - xYZ26.X;
								double num20 = xYZ27.Y - xYZ26.Y;
								double num21 = Math.Sqrt(num19 * num19 + num20 * num20);
								if (!(num21 > 0.0001))
								{
									WcPjiK5pjxQ = xYZ25;
								}
								else
								{
									double num22 = (0.0 - num20) / num21;
									double num23 = num19 / num21;
									XYZ xYZ28 = xYZ25 - hyajia7nXgZ;
									double num24 = xYZ28.X * num22 + xYZ28.Y * num23;
									WcPjiK5pjxQ = new XYZ(hyajia7nXgZ.X + num22 * num24, hyajia7nXgZ.Y + num23 * num24, hyajia7nXgZ.Z);
								}
								FGbjiYxQL55 = WcPjiK5pjxQ;
							}
						}
					}
					else
					{
						J2ijigCHVAL = -1;
						FGbjiYxQL55 = null;
					}
					t6XjUVaN6Vx();
				}
				else if ((ypQjiSDGW5C == EditMode.MoveBeam || ypQjiSDGW5C == EditMode.CopyBeam) && ((Selector)CbViewMode).SelectedIndex == 0)
				{
					Point position7 = e.GetPosition((IInputElement)PlanCanvas);
					double x4 = (position7.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
					double y4 = jCGjiQGvwOi - (position7.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
					double z3 = aS0jiJwxQyR?.Elevation ?? 0.0;
					XYZ xyz_3 = new XYZ(x4, y4, z3);
					if (G2jji1S6BPg != null)
					{
						XYZ xYZ29 = VRfjC3nAqSK(xyz_3);
						XYZ xYZ30 = xYZ29 - G2jji1S6BPg;
						if (((Enum)Keyboard.Modifiers).HasFlag((Enum)(object)(ModifierKeys)4) || (ChkOrtho != null && ((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked == true))
						{
							xYZ29 = ((!(Math.Abs(xYZ30.X) >= Math.Abs(xYZ30.Y))) ? new XYZ(G2jji1S6BPg.X, xYZ29.Y, G2jji1S6BPg.Z) : new XYZ(xYZ29.X, G2jji1S6BPg.Y, G2jji1S6BPg.Z));
						}
						DH6ji7Li0j5 = xYZ29;
						FGbjiYxQL55 = DH6ji7Li0j5;
					}
					else
					{
						FGbjiYxQL55 = VRfjC3nAqSK(xyz_3);
					}
					t6XjUVaN6Vx();
				}
				else if (ypQjiSDGW5C == EditMode.OffsetBeam && ((Selector)CbViewMode).SelectedIndex == 0)
				{
					Point position8 = e.GetPosition((IInputElement)PlanCanvas);
					double x5 = (position8.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
					double y5 = jCGjiQGvwOi - (position8.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
					double num25 = aS0jiJwxQyR?.Elevation ?? 0.0;
					XYZ xYZ31 = new XYZ(x5, y5, num25);
					double num26 = 20.0 / UJeji6cgZtD;
					AnalyticalPreviewFrame analyticalPreviewFrame = null;
					double num27 = double.MaxValue;
					foreach (AnalyticalPreviewFrame item3 in BawjiNh0XS1)
					{
						if (item3.FrameType == "Beam" && Math.Abs(item3.Z1 - num25) < 0.001)
						{
							double num28 = fCajLnrB7pB(xYZ31, new XYZ(item3.X1, item3.Y1, item3.Z1), new XYZ(item3.X2, item3.Y2, item3.Z2));
							if (num28 < num27 && num28 <= num26)
							{
								num27 = num28;
								analyticalPreviewFrame = item3;
							}
						}
					}
					if (analyticalPreviewFrame == null)
					{
						PYijidj6IFE = null;
						bnfjipsetY6 = null;
						swejitw7Sue = null;
					}
					else
					{
						PYijidj6IFE = analyticalPreviewFrame;
						double num29 = 1.0;
						if (double.TryParse(TxtOffsetDistance.Text, out var result))
						{
							num29 = result / 1000.0;
						}
						double num30 = analyticalPreviewFrame.X2 - analyticalPreviewFrame.X1;
						double num31 = analyticalPreviewFrame.Y2 - analyticalPreviewFrame.Y1;
						double num32 = Math.Sqrt(num30 * num30 + num31 * num31);
						if (num32 > 0.001)
						{
							double num33 = (0.0 - num31) / num32;
							double num34 = num30 / num32;
							double num35 = (analyticalPreviewFrame.X1 + analyticalPreviewFrame.X2) / 2.0;
							double num36 = (analyticalPreviewFrame.Y1 + analyticalPreviewFrame.Y2) / 2.0;
							double num37 = xYZ31.X - num35;
							double num38 = xYZ31.Y - num36;
							if (!(num37 * num33 + num38 * num34 >= 0.0))
							{
								num33 = 0.0 - num33;
								num34 = 0.0 - num34;
							}
							bnfjipsetY6 = new XYZ(analyticalPreviewFrame.X1 + num33 * num29, analyticalPreviewFrame.Y1 + num34 * num29, analyticalPreviewFrame.Z1);
							swejitw7Sue = new XYZ(analyticalPreviewFrame.X2 + num33 * num29, analyticalPreviewFrame.Y2 + num34 * num29, analyticalPreviewFrame.Z2);
						}
					}
					t6XjUVaN6Vx();
				}
			}
			else
			{
				Point position9 = e.GetPosition((IInputElement)PlanCanvas);
				double x6 = (position9.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
				double y6 = jCGjiQGvwOi - (position9.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
				double z4 = aS0jiJwxQyR?.Elevation ?? 0.0;
				XYZ xyz_4 = new XYZ(x6, y6, z4);
				FGbjiYxQL55 = VRfjC3nAqSK(xyz_4);
				t6XjUVaN6Vx();
			}
			VyHji2b3vE5 = position;
		}
		else
		{
			VyHji2b3vE5 = position;
		}
	}

	private void hO5jUwZkqDQ(object sender, SizeChangedEventArgs e)
	{
		t6XjUVaN6Vx();
	}

	private void khJjUQoHHns(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded)
		{
			N67jUfG7eXI();
			t6XjUVaN6Vx();
		}
	}

	private void CiGjU6b3yE6(object sender, RoutedEventArgs e)
	{
		if (IsLoaded)
		{
			t6XjUVaN6Vx();
		}
	}

	private void HVbjUrldvUL(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TxtLabelFontSize != null)
		{
			TxtLabelFontSize.Text = e.NewValue.ToString("F1");
		}
		aNgjir44MLd = e.NewValue;
		if (IsLoaded)
		{
			t6XjUVaN6Vx();
		}
	}

	private void hFkjUXXGqne(object sender, RoutedEventArgs e)
	{
		N67jUfG7eXI();
		t6XjUVaN6Vx();
	}

	private void jqvjU0cIAue(object sender, RoutedEventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		double num = 1.25;
		double num2 = ((((FrameworkElement)CanvasContainer).ActualWidth <= 0.0) ? 600.0 : ((FrameworkElement)CanvasContainer).ActualWidth);
		double num3 = ((((FrameworkElement)CanvasContainer).ActualHeight <= 0.0) ? 500.0 : ((FrameworkElement)CanvasContainer).ActualHeight);
		Point val = new Point(num2 / 2.0, num3 / 2.0);
		SEVjeIftBG7 = val.X - 40.0 - (val.X - 40.0 - SEVjeIftBG7) * num;
		n9bjeyGxQ3F = val.Y - 40.0 - (val.Y - 40.0 - n9bjeyGxQ3F) * num;
		UJeji6cgZtD *= num;
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		GEYjljLAbnT.X = 0.0;
		GEYjljLAbnT.Y = 0.0;
		t6XjUVaN6Vx();
	}

	private void gsrjU2EgXAt(object sender, RoutedEventArgs e)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.8;
		double num2 = ((((FrameworkElement)CanvasContainer).ActualWidth <= 0.0) ? 600.0 : ((FrameworkElement)CanvasContainer).ActualWidth);
		double num3 = ((((FrameworkElement)CanvasContainer).ActualHeight <= 0.0) ? 500.0 : ((FrameworkElement)CanvasContainer).ActualHeight);
		Point val = new Point(num2 / 2.0, num3 / 2.0);
		SEVjeIftBG7 = val.X - 40.0 - (val.X - 40.0 - SEVjeIftBG7) * num;
		n9bjeyGxQ3F = val.Y - 40.0 - (val.Y - 40.0 - n9bjeyGxQ3F) * num;
		UJeji6cgZtD *= num;
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		GEYjljLAbnT.X = 0.0;
		GEYjljLAbnT.Y = 0.0;
		t6XjUVaN6Vx();
	}

	private void N67jUfG7eXI()
	{
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		GEYjljLAbnT.X = 0.0;
		GEYjljLAbnT.Y = 0.0;
		TKtjUerBnjN();
		double num = ((FrameworkElement)CanvasContainer).ActualWidth;
		double num2 = ((FrameworkElement)CanvasContainer).ActualHeight;
		if (!(num > 0.0))
		{
			num = 600.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 500.0;
		}
		double num3 = Vsdjihg4bMP - sL0jiGPw6uK;
		double num4 = jCGjiQGvwOi - RgHjiwd0oys;
		if (!(num3 > 0.001))
		{
			num3 = 10.0;
		}
		if (!(num4 > 0.001))
		{
			num4 = 10.0;
		}
		double val = (num - 80.0) / num3;
		double val2 = (num2 - 80.0) / num4;
		UJeji6cgZtD = Math.Min(val, val2);
		if (UJeji6cgZtD <= 0.001)
		{
			UJeji6cgZtD = 10.0;
		}
		SEVjeIftBG7 = num / 2.0 - 40.0 - num3 / 2.0 * UJeji6cgZtD;
		n9bjeyGxQ3F = num2 / 2.0 - 40.0 - num4 / 2.0 * UJeji6cgZtD;
	}

	private void qsbjUI6Egfy(object sender, RoutedEventArgs e)
	{
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			if (((Selector)CbViewMode).SelectedIndex == 1 && DrujibxVf5O != null && DrujibxVf5O.Count != 0)
			{
				int num = DrujibxVf5O.IndexOf(R4rjiDI5gKs);
				if (num >= 0 && num < DrujibxVf5O.Count - 1)
				{
					R4rjiDI5gKs = DrujibxVf5O[num + 1];
					q7yjHdfBZmd();
					N67jUfG7eXI();
					t6XjUVaN6Vx();
				}
			}
		}
		else if (PUFji3JCP2E.Count != 0)
		{
			int num2 = PUFji3JCP2E.IndexOf(aS0jiJwxQyR);
			if (num2 >= 0 && num2 < PUFji3JCP2E.Count - 1)
			{
				aS0jiJwxQyR = PUFji3JCP2E[num2 + 1];
				q7yjHdfBZmd();
				N67jUfG7eXI();
				t6XjUVaN6Vx();
			}
		}
	}

	private void Kr4jUyDI5Ah(object sender, RoutedEventArgs e)
	{
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			if (((Selector)CbViewMode).SelectedIndex == 1 && DrujibxVf5O != null && DrujibxVf5O.Count != 0)
			{
				int num = DrujibxVf5O.IndexOf(R4rjiDI5gKs);
				if (num > 0)
				{
					R4rjiDI5gKs = DrujibxVf5O[num - 1];
					q7yjHdfBZmd();
					N67jUfG7eXI();
					t6XjUVaN6Vx();
				}
			}
		}
		else if (PUFji3JCP2E.Count != 0)
		{
			int num2 = PUFji3JCP2E.IndexOf(aS0jiJwxQyR);
			if (num2 > 0)
			{
				aS0jiJwxQyR = PUFji3JCP2E[num2 - 1];
				q7yjHdfBZmd();
				N67jUfG7eXI();
				t6XjUVaN6Vx();
			}
		}
	}

	private (double, double, string) UZRjUSyj16b(ElementId elementId_0, ElementId elementId_1, string string_3)
	{
		double item = 0.2;
		double item2 = 0.2;
		string item3 = "Rectangle";
		if (elementId_0 != ElementId.InvalidElementId)
		{
			try
			{
				if (Hr3jijBlUOj.GetElement(elementId_0) is FamilySymbol familySymbol)
				{
					bool flag = false;
					string text = familySymbol.FamilyName.ToLower();
					string text2 = familySymbol.Name.ToLower();
					if (text.Contains("tron") || text.Contains("tròn") || text.Contains("circular") || text.Contains("round") || text.Contains("circle") || text.Contains("ellipse"))
					{
						flag = true;
					}
					else if (text2.Contains("tron") || text2.Contains("tròn") || text2.Contains("circular") || text2.Contains("round") || text2.Contains("circle"))
					{
						flag = true;
					}
					else if (Regex.IsMatch(familySymbol.Name, "^(D|d|Ø|ø|O|o)\\d+"))
					{
						flag = true;
					}
					if (flag)
					{
						double num = 0.0;
						string[] array = new string[18]
						{
							"Diameter", "d", "D", "r", "Radius", "Đường kính", "b", "Width", "B", "w",
							"Width/Diameter", "Bề rộng", "Rộng", "h", "Height", "H", "Chiều cao", "Cao"
						};
						foreach (string name in array)
						{
							Parameter parameter = familySymbol.LookupParameter(name);
							if (parameter != null && parameter.HasValue)
							{
								double num2 = parameter.AsDouble() * 0.3048;
								if (num2 > 0.0)
								{
									num = num2;
									break;
								}
							}
						}
						if (!(num > 0.0))
						{
							Parameter parameter2 = ((Element)familySymbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
							if (parameter2 != null && parameter2.HasValue)
							{
								num = parameter2.AsDouble() * 0.3048;
							}
						}
						if (!(num > 0.0))
						{
							Match match = Regex.Match(familySymbol.Name, "\\d+");
							if (match.Success && double.TryParse(match.Value, out var result))
							{
								if (!(result >= 100.0))
								{
									result *= 10.0;
								}
								num = result / 1000.0;
							}
						}
						if (num > 0.0)
						{
							return (num, num, "Circle");
						}
					}
					double num3 = 0.0;
					double num4 = 0.0;
					Parameter parameter3 = familySymbol.LookupParameter("Width") ?? familySymbol.LookupParameter("b") ?? familySymbol.LookupParameter("B") ?? familySymbol.LookupParameter("Bề rộng") ?? familySymbol.LookupParameter("Rộng");
					if (parameter3 != null && parameter3.HasValue)
					{
						num3 = parameter3.AsDouble() * 0.3048;
					}
					Parameter parameter4 = familySymbol.LookupParameter("Height") ?? familySymbol.LookupParameter("Depth") ?? familySymbol.LookupParameter("h") ?? familySymbol.LookupParameter("H") ?? familySymbol.LookupParameter("Chiều cao") ?? familySymbol.LookupParameter("Cao");
					if (parameter4 != null && parameter4.HasValue)
					{
						num4 = parameter4.AsDouble() * 0.3048;
					}
					if (!(num3 <= 0.0) && num4 > 0.0)
					{
						return (num3, num4, "Rectangle");
					}
					Parameter parameter5 = familySymbol.LookupParameter("Diameter") ?? familySymbol.LookupParameter("d") ?? familySymbol.LookupParameter("D") ?? familySymbol.LookupParameter("Đường kính");
					if (parameter5 != null && parameter5.HasValue)
					{
						double num5 = parameter5.AsDouble() * 0.3048;
						if (num5 > 0.0)
						{
							return (num5, num5, "Circle");
						}
					}
				}
			}
			catch
			{
			}
		}
		if (elementId_1 != ElementId.InvalidElementId)
		{
			try
			{
				Element element = Hr3jijBlUOj.GetElement(elementId_1);
				if (element != null)
				{
					double num6 = 0.0;
					double num7 = 0.0;
					Parameter parameter6 = element.LookupParameter("Width") ?? element.LookupParameter("b") ?? element.LookupParameter("B") ?? element.LookupParameter("Bề rộng") ?? element.LookupParameter("Rộng");
					if (parameter6 != null && parameter6.HasValue)
					{
						num6 = parameter6.AsDouble() * 0.3048;
					}
					Parameter parameter7 = element.LookupParameter("Height") ?? element.LookupParameter("Depth") ?? element.LookupParameter("h") ?? element.LookupParameter("H") ?? element.LookupParameter("Chiều cao") ?? element.LookupParameter("Cao");
					if (parameter7 != null && parameter7.HasValue)
					{
						num7 = parameter7.AsDouble() * 0.3048;
					}
					if (!(num6 <= 0.0) && num7 > 0.0)
					{
						return (num6, num7, "Rectangle");
					}
					Parameter parameter8 = element.LookupParameter("Diameter") ?? element.LookupParameter("d") ?? element.LookupParameter("D") ?? element.LookupParameter("Đường kính");
					if (parameter8 != null && parameter8.HasValue)
					{
						double num8 = parameter8.AsDouble() * 0.3048;
						if (num8 > 0.0)
						{
							return (num8, num8, "Circle");
						}
					}
				}
			}
			catch
			{
			}
		}
		if (!string.IsNullOrEmpty(string_3))
		{
			Match match2 = Regex.Match(string_3, "(\\d+)\\s*[xX*/\\u00D7]\\s*(\\d+)");
			if (match2.Success && double.TryParse(match2.Groups[1].Value, out var result2) && double.TryParse(match2.Groups[2].Value, out var result3))
			{
				if (!(result2 >= 100.0))
				{
					result2 *= 10.0;
				}
				if (result3 < 100.0)
				{
					result3 *= 10.0;
				}
				return (result2 / 1000.0, result3 / 1000.0, "Rectangle");
			}
			Match match3 = Regex.Match(string_3, "(?i)\\b(d|c|circle|circular)\\s*(\\d+)");
			if (match3.Success && double.TryParse(match3.Groups[2].Value, out var result4))
			{
				if (!(result4 >= 100.0))
				{
					result4 *= 10.0;
				}
				return (result4 / 1000.0, result4 / 1000.0, "Circle");
			}
		}
		return (item, item2, item3);
	}

	private List<ElementTypeFilterItem> CKkjUWsCHwC()
	{
		List<ElementTypeFilterItem> list = new List<ElementTypeFilterItem>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (BuiltInCategory item in new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_Floors,
			BuiltInCategory.OST_StructuralFoundation
		})
		{
			IList<Element> list2 = new FilteredElementCollector(Hr3jijBlUOj).OfCategory(item).WhereElementIsNotElementType().ToElements();
			string text = IyljU8oc7jQ(item);
			foreach (Element item2 in list2)
			{
				ElementId typeId = item2.GetTypeId();
				if (typeId == ElementId.InvalidElementId || hashSet.Contains(typeId))
				{
					continue;
				}
				hashSet.Add(typeId);
				Element element = Hr3jijBlUOj.GetElement(typeId);
				if (element == null)
				{
					continue;
				}
				string name = element.Name;
				string text2 = "";
				object obj;
				if (!(element is FamilySymbol familySymbol))
				{
					Category category = element.Category;
					if (category != null)
					{
						obj = category.Name;
						if (obj != null)
						{
							goto IL_0119;
						}
					}
					else
					{
						obj = null;
					}
					obj = "";
					goto IL_0119;
				}
				text2 = familySymbol.FamilyName;
				goto IL_011b;
				IL_011b:
				bool flag = false;
				string text3 = (name + " " + text2).ToLower();
				string categoryName = text;
				if (item == BuiltInCategory.OST_StructuralFoundation)
				{
					if (text3.Contains("lót") || text3.Contains("lot") || text3.Contains("lean"))
					{
						flag = true;
					}
					else if ((text3.Contains("coc") || text3.Contains("cọc") || text3.Contains("pile")) && !text3.Contains("đài") && !text3.Contains("dai") && !text3.Contains("móng") && !text3.Contains("mong") && !text3.Contains("cap") && !text3.Contains("footing"))
					{
						categoryName = "Cọc (Pile)";
					}
				}
				list.Add(new ElementTypeFilterItem
				{
					CategoryName = categoryName,
					FamilyName = text2,
					TypeName = name,
					TypeId = typeId,
					IsSelected = !flag
				});
				continue;
				IL_0119:
				text2 = (string)obj;
				goto IL_011b;
			}
		}
		return (from x in list
			orderby x.CategoryName, x.FamilyName, x.TypeName
			select x).ToList();
	}

	private string IyljU8oc7jQ(BuiltInCategory builtInCategory_0)
	{
		return builtInCategory_0 switch
		{
			BuiltInCategory.OST_StructuralColumns => "Cột (Column)", 
			BuiltInCategory.OST_Walls => "Vách (Wall)", 
			BuiltInCategory.OST_StructuralFraming => "Dầm (Beam)", 
			BuiltInCategory.OST_StructuralFoundation => "Móng (Foundation)", 
			BuiltInCategory.OST_Floors => "Sàn (Floor)", 
			_ => builtInCategory_0.ToString(), 
		};
	}

	private void xNujU5lXmX8()
	{
		try
		{
			((FrameworkElement)BtnSplitSlab).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnCreatePanel).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnDrawBeam).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnOffsetBeam).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnMoveBeam).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnCopyBeam).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnDragBeam).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnMovePanel).Style = (Style)FindResource("ToolButtonStyle");
			((FrameworkElement)BtnDragPanelEdge).Style = (Style)FindResource("ToolButtonStyle");
			if (ypQjiSDGW5C != EditMode.SplitSlab)
			{
				if (ypQjiSDGW5C != EditMode.DrawPanel)
				{
					if (ypQjiSDGW5C != EditMode.DrawBeam)
					{
						if (ypQjiSDGW5C != EditMode.OffsetBeam)
						{
							if (ypQjiSDGW5C != EditMode.MoveBeam)
							{
								if (ypQjiSDGW5C != EditMode.CopyBeam)
								{
									if (ypQjiSDGW5C != EditMode.DragBeam)
									{
										if (ypQjiSDGW5C != EditMode.MovePanel)
										{
											if (ypQjiSDGW5C == EditMode.DragPanelEdge)
											{
												((FrameworkElement)BtnDragPanelEdge).Style = (Style)FindResource("ToolButtonActiveStyle");
											}
										}
										else
										{
											((FrameworkElement)BtnMovePanel).Style = (Style)FindResource("ToolButtonActiveStyle");
										}
									}
									else
									{
										((FrameworkElement)BtnDragBeam).Style = (Style)FindResource("ToolButtonActiveStyle");
									}
								}
								else
								{
									((FrameworkElement)BtnCopyBeam).Style = (Style)FindResource("ToolButtonActiveStyle");
								}
							}
							else
							{
								((FrameworkElement)BtnMoveBeam).Style = (Style)FindResource("ToolButtonActiveStyle");
							}
						}
						else
						{
							((FrameworkElement)BtnOffsetBeam).Style = (Style)FindResource("ToolButtonActiveStyle");
						}
					}
					else
					{
						((FrameworkElement)BtnDrawBeam).Style = (Style)FindResource("ToolButtonActiveStyle");
					}
				}
				else
				{
					((FrameworkElement)BtnCreatePanel).Style = (Style)FindResource("ToolButtonActiveStyle");
				}
			}
			else
			{
				((FrameworkElement)BtnSplitSlab).Style = (Style)FindResource("ToolButtonActiveStyle");
			}
		}
		catch
		{
		}
	}

	private void myHjUuCRhOX()
	{
		gqwjCIiIZKh();
		ypQjiSDGW5C = EditMode.None;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		tl5jiutJshG.Clear();
		G2jji1S6BPg = null;
		DH6ji7Li0j5 = null;
		PYijidj6IFE = null;
		bnfjipsetY6 = null;
		swejitw7Sue = null;
		uXhjiWAuCgW = null;
		XWkji8hEaXi = null;
		iOmji5jkX8i = null;
		CfSjiOagaYD = null;
		kCIjiq7ARKN = -1;
		hyajia7nXgZ = null;
		WcPjiK5pjxQ = null;
		((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)BorderSplitSlabConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
	}

	private void qLWjU16S9Jm(Point point_3)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (int)Keyboard.Modifiers == 2 || (int)Keyboard.Modifiers == 4;
		double num = 15.0;
		double num2 = double.MaxValue;
		AnalyticalPreviewElement analyticalPreviewElement = null;
		double F5ZvdQhRnSU = aS0jiJwxQyR?.Elevation ?? 0.0;
		double qWtvd6Mfv31 = 0.001;
		List<AnalyticalPreviewFrame> list = BawjiNh0XS1;
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			list = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => !(Math.Abs(m.Z1 - F5ZvdQhRnSU) >= qWtvd6Mfv31) || Math.Abs(m.Z2 - F5ZvdQhRnSU) < qWtvd6Mfv31).ToList();
		}
		else if (((Selector)CbViewMode).SelectedIndex == 1)
		{
			if (R4rjiDI5gKs == null)
			{
				return;
			}
			double FAjvdIgseQT = R4rjiDI5gKs.Coordinate;
			bool nv9vdfn3OjD = R4rjiDI5gKs.Direction == "Y";
			list = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) =>
			{
				if (!nv9vdfn3OjD)
				{
					if (!(Math.Abs(m.X1 - FAjvdIgseQT) >= 0.3))
					{
						return Math.Abs(m.X2 - FAjvdIgseQT) < 0.3;
					}
					return false;
				}
				return !(Math.Abs(m.Y1 - FAjvdIgseQT) >= 0.3) && Math.Abs(m.Y2 - FAjvdIgseQT) < 0.3;
			}).ToList();
		}
		foreach (AnalyticalPreviewFrame item in list)
		{
			if ((item.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked != true) || (item.FrameType == "Beam" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked != true))
			{
				continue;
			}
			Point point_4 = Project(item.X1, item.Y1, item.Z1);
			Point point_5 = Project(item.X2, item.Y2, item.Z2);
			if (!(item.FrameType == "Column") || ((Selector)CbViewMode).SelectedIndex != 0)
			{
				double num3 = dLVjU7Myu4u(point_3, point_4, point_5);
				if (num3 < num2 && num3 <= num)
				{
					num2 = num3;
					analyticalPreviewElement = item;
				}
			}
			else
			{
				double num4 = Math.Sqrt(Math.Pow(point_3.X - point_4.X, 2.0) + Math.Pow(point_3.Y - point_4.Y, 2.0));
				if (num4 < num2 && num4 <= num)
				{
					num2 = num4;
					analyticalPreviewElement = item;
				}
			}
		}
		List<AnalyticalPreviewArea> list2 = zT6jickwuw6;
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			list2 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(pt.Z - F5ZvdQhRnSU) < qWtvd6Mfv31)).ToList();
		}
		else if (((Selector)CbViewMode).SelectedIndex == 1)
		{
			if (R4rjiDI5gKs == null)
			{
				return;
			}
			double qJYvd8nEHR5 = R4rjiDI5gKs.Coordinate;
			bool ruxvdWBVQvZ = R4rjiDI5gKs.Direction == "Y";
			list2 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(((!ruxvdWBVQvZ) ? pt.X : pt.Y) - qJYvd8nEHR5) < 0.3)).ToList();
		}
		foreach (AnalyticalPreviewArea item2 in list2)
		{
			if ((item2.AreaType == "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked != true) || (item2.AreaType != "Wall" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked != true))
			{
				continue;
			}
			List<Point> list3 = item2.Points.Select((XYZ pt) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				return Project(pt.X, pt.Y, pt.Z);
			}).ToList();
			bool flag2 = l6fjUOHt7rn(point_3, list3);
			double num5 = double.MaxValue;
			for (int num6 = 0; num6 < list3.Count; num6++)
			{
				Point point_6 = list3[num6];
				Point point_7 = list3[(num6 + 1) % list3.Count];
				num5 = Math.Min(num5, dLVjU7Myu4u(point_3, point_6, point_7));
			}
			if (flag2 || num5 <= num)
			{
				double num7 = ((!flag2) ? num5 : 0.0);
				if (num7 < num2)
				{
					num2 = num7;
					analyticalPreviewElement = item2;
				}
			}
		}
		if (analyticalPreviewElement == null)
		{
			if (!flag)
			{
				foreach (AnalyticalPreviewFrame item3 in BawjiNh0XS1)
				{
					item3.IsSelected = false;
				}
				foreach (AnalyticalPreviewArea item4 in zT6jickwuw6)
				{
					item4.IsSelected = false;
				}
				ih9jiBYvFUZ.Clear();
				tW0jivmNgcQ = null;
				dpPjUaJHG3S();
			}
		}
		else
		{
			if (flag)
			{
				if (!analyticalPreviewElement.IsSelected)
				{
					analyticalPreviewElement.IsSelected = true;
					ih9jiBYvFUZ.Add(analyticalPreviewElement);
					tW0jivmNgcQ = analyticalPreviewElement;
				}
				else
				{
					analyticalPreviewElement.IsSelected = false;
					ih9jiBYvFUZ.Remove(analyticalPreviewElement);
					if (tW0jivmNgcQ == analyticalPreviewElement)
					{
						tW0jivmNgcQ = ih9jiBYvFUZ.LastOrDefault();
					}
				}
			}
			else
			{
				foreach (AnalyticalPreviewFrame item5 in BawjiNh0XS1)
				{
					item5.IsSelected = false;
				}
				foreach (AnalyticalPreviewArea item6 in zT6jickwuw6)
				{
					item6.IsSelected = false;
				}
				ih9jiBYvFUZ.Clear();
				analyticalPreviewElement.IsSelected = true;
				ih9jiBYvFUZ.Add(analyticalPreviewElement);
				tW0jivmNgcQ = analyticalPreviewElement;
			}
			if (ih9jiBYvFUZ.Count <= 1)
			{
				if (tW0jivmNgcQ != null)
				{
					iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
				}
				else
				{
					dpPjUaJHG3S();
				}
			}
			else
			{
				mpEjU4Zx647();
			}
		}
		t6XjUVaN6Vx();
	}

	private double dLVjU7Myu4u(Point point_3, Point point_4, Point point_5)
	{
		double num = point_5.X - point_4.X;
		double num2 = point_5.Y - point_4.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((point_3.X - point_4.X) * num + (point_3.Y - point_4.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double num4 = point_4.X + val * num;
			double num5 = point_4.Y + val * num2;
			return Math.Sqrt(Math.Pow(point_3.X - num4, 2.0) + Math.Pow(point_3.Y - num5, 2.0));
		}
		return Math.Sqrt(Math.Pow(point_3.X - point_4.X, 2.0) + Math.Pow(point_3.Y - point_4.Y, 2.0));
	}

	private bool l6fjUOHt7rn(Point point_3, List<Point> list_13)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (list_13.Count >= 3)
		{
			bool flag = false;
			int num = 0;
			int index = list_13.Count - 1;
			while (num < list_13.Count)
			{
				Point val = list_13[num];
				bool flag2 = val.Y > point_3.Y;
				val = list_13[index];
				if (flag2 != val.Y > point_3.Y)
				{
					double x = point_3.X;
					val = list_13[index];
					double x2 = val.X;
					val = list_13[num];
					double num2 = x2 - val.X;
					double y = point_3.Y;
					val = list_13[num];
					double num3 = num2 * (y - val.Y);
					val = list_13[index];
					double y2 = val.Y;
					val = list_13[num];
					double num4 = num3 / (y2 - val.Y);
					val = list_13[num];
					if (x < num4 + val.X)
					{
						flag = !flag;
					}
				}
				index = num++;
			}
			return flag;
		}
		return false;
	}

	private XYZ pZ8jUqFN3Sg(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17, XYZ xyz_18)
	{
		double num = xyz_16.X * xyz_18.Y - xyz_16.Y * xyz_18.X;
		if (Math.Abs(num) >= 1E-10)
		{
			double num2 = xyz_17.X - xyz_15.X;
			double num3 = xyz_17.Y - xyz_15.Y;
			double num4 = (num2 * xyz_18.Y - num3 * xyz_18.X) / num;
			return new XYZ(xyz_15.X + num4 * xyz_16.X, xyz_15.Y + num4 * xyz_16.Y, xyz_15.Z);
		}
		return null;
	}

	private void iBmjUgCqitW(AnalyticalPreviewElement analyticalPreviewElement_0)
	{
		((UIElement)TxtNoSelection).Visibility = System.Windows.Visibility.Collapsed;
		if (PanelBatchProperties != null)
		{
			((UIElement)PanelBatchProperties).Visibility = System.Windows.Visibility.Collapsed;
		}
		((UIElement)PanelProperties).Visibility = System.Windows.Visibility.Visible;
		TxtRevitId.Text = ((!(analyticalPreviewElement_0.PhysicalId != ElementId.InvalidElementId)) ? "Tạo Mới" : analyticalPreviewElement_0.PhysicalId.bqynAg4Pog4().ToString());
		TxtLevel.Text = analyticalPreviewElement_0.LevelName ?? "Base";
		if (!(analyticalPreviewElement_0 is AnalyticalPreviewFrame analyticalPreviewFrame))
		{
			if (analyticalPreviewElement_0 is AnalyticalPreviewArea analyticalPreviewArea)
			{
				System.Windows.Controls.TextBox txtElemType = TxtElemType;
				string text;
				if (analyticalPreviewArea.AreaType == "Wall")
				{
					text = "Vách (Wall)";
				}
				else
				{
					text = ((analyticalPreviewArea.AreaType == "Foundation") ? "Móng (Foundation)" : "Sàn (Floor)");
				}
				txtElemType.Text = text;
				TxtGeometryInfo.Text = $"{Math.Round(analyticalPreviewArea.Area, 1)} m²";
				((UIElement)LblSection).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)CbSections).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)LblThickness).Visibility = System.Windows.Visibility.Visible;
				((UIElement)TxtThickness).Visibility = System.Windows.Visibility.Visible;
				((System.Windows.Controls.TextBox)TxtThickness).Text = Math.Round(analyticalPreviewArea.Thickness * 1000.0, 0).ToString();
				((UIElement)LblRotation).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)TxtRotation).Visibility = System.Windows.Visibility.Collapsed;
			}
		}
		else
		{
			TxtElemType.Text = ((!(analyticalPreviewFrame.FrameType == "Column")) ? "Dầm (Beam)" : "Cột (Column)");
			TxtGeometryInfo.Text = $"{Math.Round(analyticalPreviewFrame.Length, 2)} m";
			((UIElement)LblSection).Visibility = System.Windows.Visibility.Visible;
			((UIElement)CbSections).Visibility = System.Windows.Visibility.Visible;
			((Selector)CbSections).SelectedValue = analyticalPreviewFrame.SectionTypeId;
			((UIElement)LblThickness).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)TxtThickness).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)LblRotation).Visibility = System.Windows.Visibility.Visible;
			((UIElement)TxtRotation).Visibility = System.Windows.Visibility.Visible;
			((System.Windows.Controls.TextBox)TxtRotation).Text = Math.Round(analyticalPreviewFrame.Rotation, 1).ToString();
		}
		((Selector)CbMaterials).SelectedValue = analyticalPreviewElement_0.OverrideMaterialId;
	}

	private void dpPjUaJHG3S()
	{
		((UIElement)TxtNoSelection).Visibility = System.Windows.Visibility.Visible;
		((UIElement)PanelProperties).Visibility = System.Windows.Visibility.Collapsed;
		if (PanelBatchProperties != null)
		{
			((UIElement)PanelBatchProperties).Visibility = System.Windows.Visibility.Collapsed;
		}
	}

	private void zgmjUKxk6Ly(object sender, RoutedEventArgs e)
	{
		if (tW0jivmNgcQ == null)
		{
			return;
		}
		bJjjLy8WGLA();
		if (((Selector)CbMaterials).SelectedValue == null)
		{
			goto IL_006e;
		}
		((AnalyticalPreviewElement)tW0jivmNgcQ).OverrideMaterialId = (ElementId)((Selector)CbMaterials).SelectedValue;
		Autodesk.Revit.DB.Material material = op9jeH0w5k9.FirstOrDefault((Autodesk.Revit.DB.Material material2) => material2.Id == ((AnalyticalPreviewElement)tW0jivmNgcQ).OverrideMaterialId);
		object obj = tW0jivmNgcQ;
		object obj2;
		if (material != null)
		{
			obj2 = material.Name;
			if (obj2 != null)
			{
				goto IL_015b;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_015b;
		IL_015b:
		((AnalyticalPreviewElement)obj).MaterialName = (string)obj2;
		goto IL_006e;
		IL_006e:
		AnalyticalPreviewElement analyticalPreviewElement = (AnalyticalPreviewElement)tW0jivmNgcQ;
		AnalyticalPreviewFrame m = analyticalPreviewElement as AnalyticalPreviewFrame;
		if (m == null)
		{
			if (tW0jivmNgcQ is AnalyticalPreviewArea analyticalPreviewArea && double.TryParse(((System.Windows.Controls.TextBox)TxtThickness).Text, out var result))
			{
				analyticalPreviewArea.Thickness = result / 1000.0;
			}
			goto IL_018f;
		}
		if (((Selector)CbSections).SelectedValue == null)
		{
			goto IL_0046;
		}
		m.SectionTypeId = (ElementId)((Selector)CbSections).SelectedValue;
		FamilySymbol familySymbol = KM2jeslH0tZ.FirstOrDefault((FamilySymbol s) => s.Id == m.SectionTypeId);
		AnalyticalPreviewFrame analyticalPreviewFrame = m;
		object obj3;
		if (familySymbol == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = familySymbol.Name;
			if (obj3 != null)
			{
				goto IL_00ed;
			}
		}
		obj3 = "";
		goto IL_00ed;
		IL_0046:
		if (double.TryParse(((System.Windows.Controls.TextBox)TxtRotation).Text, out var result2))
		{
			m.Rotation = result2;
		}
		goto IL_018f;
		IL_018f:
		iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		MessageBox.Show("Đã cập nhật thuộc tính thành công trong bộ nhớ.");
		return;
		IL_00ed:
		analyticalPreviewFrame.SectionName = (string)obj3;
		goto IL_0046;
	}

	private void WiTjUE7YcmJ(object sender, RoutedEventArgs e)
	{
		if (ih9jiBYvFUZ.Count == 0 && tW0jivmNgcQ == null)
		{
			return;
		}
		bJjjLy8WGLA();
		List<AnalyticalPreviewElement> list = ih9jiBYvFUZ.ToList();
		if (tW0jivmNgcQ != null && !list.Contains((AnalyticalPreviewElement)tW0jivmNgcQ))
		{
			list.Add((AnalyticalPreviewElement)tW0jivmNgcQ);
		}
		foreach (AnalyticalPreviewElement item3 in list)
		{
			if (!(item3 is AnalyticalPreviewFrame item))
			{
				if (item3 is AnalyticalPreviewArea item2)
				{
					zT6jickwuw6.Remove(item2);
				}
			}
			else
			{
				BawjiNh0XS1.Remove(item);
			}
		}
		ih9jiBYvFUZ.Clear();
		tW0jivmNgcQ = null;
		dpPjUaJHG3S();
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã xóa {list.Count} cấu kiện khỏi bộ nhớ preview.";
	}

	private void mpEjU4Zx647()
	{
		((UIElement)TxtNoSelection).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)PanelProperties).Visibility = System.Windows.Visibility.Collapsed;
		if (PanelBatchProperties == null)
		{
			return;
		}
		((UIElement)PanelBatchProperties).Visibility = System.Windows.Visibility.Visible;
		int value = ih9jiBYvFUZ.OfType<AnalyticalPreviewFrame>().Count((AnalyticalPreviewFrame m) => m.FrameType == "Beam");
		int value2 = ih9jiBYvFUZ.OfType<AnalyticalPreviewFrame>().Count((AnalyticalPreviewFrame m) => m.FrameType == "Column");
		int value3 = ih9jiBYvFUZ.OfType<AnalyticalPreviewArea>().Count((AnalyticalPreviewArea p) => p.AreaType != "Wall");
		int value4 = ih9jiBYvFUZ.OfType<AnalyticalPreviewArea>().Count((AnalyticalPreviewArea p) => p.AreaType == "Wall");
		TxtBatchTitle.Text = $"ĐÃ CHỌN {ih9jiBYvFUZ.Count} CẤU KIỆN";
		TxtBatchBreakdown.Text = $"Dầm: {value} | Cột: {value2} | Sàn: {value3} | Vách: {value4}";
		if (CbBatchSections != null && ((ItemsControl)CbBatchSections).ItemsSource != KM2jeslH0tZ)
		{
			((ItemsControl)CbBatchSections).ItemsSource = KM2jeslH0tZ;
			if (((Selector)CbBatchSections).SelectedIndex < 0 && KM2jeslH0tZ.Count > 0)
			{
				((Selector)CbBatchSections).SelectedIndex = 0;
			}
		}
		if (CbBatchMaterials != null && ((ItemsControl)CbBatchMaterials).ItemsSource != op9jeH0w5k9)
		{
			((ItemsControl)CbBatchMaterials).ItemsSource = op9jeH0w5k9;
			if (((Selector)CbBatchMaterials).SelectedIndex < 0 && op9jeH0w5k9.Count > 0)
			{
				((Selector)CbBatchMaterials).SelectedIndex = 0;
			}
		}
	}

	private void B01jUo9DwQ1(object sender, RoutedEventArgs e)
	{
		if (ChkFilterCol != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterCol).IsChecked = true;
		}
		if (ChkFilterBeam != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterBeam).IsChecked = true;
		}
		if (ChkFilterSlab != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterSlab).IsChecked = true;
		}
		if (ChkFilterWall != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterWall).IsChecked = true;
		}
	}

	private void L7QjUkla8Ot(object sender, RoutedEventArgs e)
	{
		if (ChkFilterCol != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterCol).IsChecked = false;
		}
		if (ChkFilterBeam != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterBeam).IsChecked = false;
		}
		if (ChkFilterSlab != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterSlab).IsChecked = false;
		}
		if (ChkFilterWall != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)ChkFilterWall).IsChecked = false;
		}
	}

	private void U2WjUA48TXK(object sender, RoutedEventArgs e)
	{
		AnalyticalPreviewFrame analyticalPreviewFrame = null;
		if (ih9jiBYvFUZ.Count == 0)
		{
			return;
		}
		bJjjLy8WGLA();
		object chkBatchSection = ChkBatchSection;
		bool flag = chkBatchSection != null && ((System.Windows.Controls.Primitives.ToggleButton)chkBatchSection).IsChecked == true && ((Selector)CbBatchSections)?.SelectedValue != null;
		object chkBatchThickness = ChkBatchThickness;
		bool flag2 = chkBatchThickness != null && ((System.Windows.Controls.Primitives.ToggleButton)chkBatchThickness).IsChecked == true && double.TryParse(TxtBatchThickness?.Text, out var result);
		double result2 = 150.0;
		if (flag2 && TxtBatchThickness != null)
		{
			double.TryParse(TxtBatchThickness.Text, out result2);
		}
		object chkBatchRotation = ChkBatchRotation;
		bool flag3 = chkBatchRotation != null && ((System.Windows.Controls.Primitives.ToggleButton)chkBatchRotation).IsChecked == true && double.TryParse(TxtBatchRotation?.Text, out result);
		double result3 = 0.0;
		if (flag3 && TxtBatchRotation != null)
		{
			double.TryParse(TxtBatchRotation.Text, out result3);
		}
		object chkBatchMaterial = ChkBatchMaterial;
		bool flag4 = chkBatchMaterial != null && ((System.Windows.Controls.Primitives.ToggleButton)chkBatchMaterial).IsChecked == true && ((Selector)CbBatchMaterials)?.SelectedValue != null;
		ElementId oykvdgF2QTA = ((!flag) ? null : ((ElementId)((Selector)CbBatchSections).SelectedValue));
		FamilySymbol familySymbol = (flag ? KM2jeslH0tZ.FirstOrDefault((FamilySymbol s) => s.Id == oykvdgF2QTA) : null);
		ElementId I5ivda47kId = ((!flag4) ? null : ((ElementId)((Selector)CbBatchMaterials).SelectedValue));
		Autodesk.Revit.DB.Material material = ((!flag4) ? null : op9jeH0w5k9.FirstOrDefault((Autodesk.Revit.DB.Material m) => m.Id == I5ivda47kId));
		foreach (AnalyticalPreviewElement item in ih9jiBYvFUZ)
		{
			if (!flag4 || !(I5ivda47kId != null))
			{
				goto IL_012a;
			}
			item.OverrideMaterialId = I5ivda47kId;
			object obj;
			if (material != null)
			{
				obj = material.Name;
				if (obj != null)
				{
					goto IL_0192;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0192;
			IL_01f0:
			object obj2;
			analyticalPreviewFrame.SectionName = (string)obj2;
			goto IL_0199;
			IL_012a:
			if ((analyticalPreviewFrame = item as AnalyticalPreviewFrame) == null)
			{
				if (item is AnalyticalPreviewArea analyticalPreviewArea && flag2)
				{
					analyticalPreviewArea.Thickness = result2 / 1000.0;
				}
				continue;
			}
			if (!flag || !(oykvdgF2QTA != null))
			{
				goto IL_0199;
			}
			analyticalPreviewFrame.SectionTypeId = oykvdgF2QTA;
			if (familySymbol != null)
			{
				obj2 = familySymbol.Name;
				if (obj2 != null)
				{
					goto IL_01f0;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_01f0;
			IL_0192:
			item.MaterialName = (string)obj;
			goto IL_012a;
			IL_0199:
			if (flag3 && analyticalPreviewFrame.FrameType == "Column")
			{
				analyticalPreviewFrame.Rotation = result3;
			}
		}
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		MessageBox.Show($"Đã cập nhật thuộc tính hàng loạt cho {ih9jiBYvFUZ.Count} cấu kiện.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void FCwjUFxynRl(object sender, RoutedEventArgs e)
	{
		if (ih9jiBYvFUZ.Count == 0 || MessageBox.Show($"Bạn có chắc chắn muốn xóa {ih9jiBYvFUZ.Count} cấu kiện đã chọn không?", "Xác nhận xóa hàng loạt", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		bJjjLy8WGLA();
		List<AnalyticalPreviewElement> list = ih9jiBYvFUZ.ToList();
		foreach (AnalyticalPreviewElement item3 in list)
		{
			if (item3 is AnalyticalPreviewFrame item)
			{
				BawjiNh0XS1.Remove(item);
			}
			else if (item3 is AnalyticalPreviewArea item2)
			{
				zT6jickwuw6.Remove(item2);
			}
		}
		ih9jiBYvFUZ.Clear();
		tW0jivmNgcQ = null;
		dpPjUaJHG3S();
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã xóa {list.Count} cấu kiện khỏi mô hình.";
	}

	private void GeIjUYB7sPb(object sender, RoutedEventArgs e)
	{
		T3kjUdOYfVm(bool_6: true);
	}

	private void T3kjUdOYfVm(bool bool_6)
	{
		List<AnalyticalPreviewIssue> list = new List<AnalyticalPreviewIssue>();
		List<AnalyticalPreviewFrame> list2 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Column").ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			AnalyticalPreviewFrame analyticalPreviewFrame = list2[num];
			for (int num2 = num + 1; num2 < list2.Count; num2++)
			{
				AnalyticalPreviewFrame analyticalPreviewFrame2 = list2[num2];
				if (!(rtajLV9Ocg5(analyticalPreviewFrame.X1, analyticalPreviewFrame.Y1, analyticalPreviewFrame2.X1, analyticalPreviewFrame2.Y1) >= 0.05))
				{
					double num3 = Math.Max(Math.Min(analyticalPreviewFrame.Z1, analyticalPreviewFrame.Z2), Math.Min(analyticalPreviewFrame2.Z1, analyticalPreviewFrame2.Z2));
					double num4 = Math.Min(Math.Max(analyticalPreviewFrame.Z1, analyticalPreviewFrame.Z2), Math.Max(analyticalPreviewFrame2.Z1, analyticalPreviewFrame2.Z2)) - num3;
					if (num4 > 0.1)
					{
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewFrame.PhysicalIdDisplay,
							CategoryName = "Cột",
							Name = analyticalPreviewFrame.Name,
							LevelName = analyticalPreviewFrame.LevelName,
							ErrorDescription = $"Trùng vị trí đứng với Cột [{analyticalPreviewFrame2.PhysicalIdDisplay}] (Đè {Math.Round(num4 * 1000.0, 0)} mm)",
							ElementRef = analyticalPreviewFrame
						});
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewFrame2.PhysicalIdDisplay,
							CategoryName = "Cột",
							Name = analyticalPreviewFrame2.Name,
							LevelName = analyticalPreviewFrame2.LevelName,
							ErrorDescription = $"Trùng vị trí đứng với Cột [{analyticalPreviewFrame.PhysicalIdDisplay}] (Đè {Math.Round(num4 * 1000.0, 0)} mm)",
							ElementRef = analyticalPreviewFrame2
						});
					}
				}
			}
		}
		List<AnalyticalPreviewFrame> list3 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam").ToList();
		for (int num5 = 0; num5 < list3.Count; num5++)
		{
			AnalyticalPreviewFrame analyticalPreviewFrame3 = list3[num5];
			XYZ xYZ = new XYZ(analyticalPreviewFrame3.X1, analyticalPreviewFrame3.Y1, analyticalPreviewFrame3.Z1);
			XYZ xYZ2 = new XYZ(analyticalPreviewFrame3.X2, analyticalPreviewFrame3.Y2, analyticalPreviewFrame3.Z2);
			XYZ xYZ3 = xYZ2 - xYZ;
			if (!(xYZ3.GetLength() >= 0.01))
			{
				continue;
			}
			XYZ xYZ4 = xYZ3.Normalize();
			for (int num6 = num5 + 1; num6 < list3.Count; num6++)
			{
				AnalyticalPreviewFrame analyticalPreviewFrame4 = list3[num6];
				double num7 = (analyticalPreviewFrame3.Z1 + analyticalPreviewFrame3.Z2) / 2.0;
				double num8 = (analyticalPreviewFrame4.Z1 + analyticalPreviewFrame4.Z2) / 2.0;
				if (Math.Abs(num7 - num8) > 0.1)
				{
					continue;
				}
				XYZ xYZ5 = new XYZ(analyticalPreviewFrame4.X1, analyticalPreviewFrame4.Y1, analyticalPreviewFrame4.Z1);
				XYZ xYZ6 = new XYZ(analyticalPreviewFrame4.X2, analyticalPreviewFrame4.Y2, analyticalPreviewFrame4.Z2);
				XYZ xYZ7 = xYZ6 - xYZ5;
				if (xYZ7.GetLength() < 0.01)
				{
					continue;
				}
				XYZ source = xYZ7.Normalize();
				if (!(Math.Abs(xYZ4.DotProduct(source)) >= 0.98))
				{
					continue;
				}
				XYZ xYZ8 = xYZ5 - xYZ;
				XYZ xYZ9 = xYZ6 - xYZ;
				XYZ source2 = new XYZ(xYZ4.X, xYZ4.Y, 0.0).Normalize();
				double num9 = Math.Abs(new XYZ(xYZ8.X, xYZ8.Y, 0.0).CrossProduct(source2).Z);
				double num10 = Math.Abs(new XYZ(xYZ9.X, xYZ9.Y, 0.0).CrossProduct(source2).Z);
				if (num9 < 0.05 && num10 < 0.05)
				{
					double val = xYZ.DotProduct(xYZ4);
					double val2 = xYZ2.DotProduct(xYZ4);
					double val3 = Math.Min(val, val2);
					double val4 = Math.Max(val, val2);
					double val5 = xYZ5.DotProduct(xYZ4);
					double val6 = xYZ6.DotProduct(xYZ4);
					double val7 = Math.Min(val5, val6);
					double val8 = Math.Max(val5, val6);
					double num11 = Math.Min(val4, val8) - Math.Max(val3, val7);
					if (num11 > 0.1)
					{
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewFrame3.PhysicalIdDisplay,
							CategoryName = "Dầm",
							Name = analyticalPreviewFrame3.Name,
							LevelName = analyticalPreviewFrame3.LevelName,
							ErrorDescription = $"Đè dọc trục với Dầm [{analyticalPreviewFrame4.PhysicalIdDisplay}] (Trùng {Math.Round(num11 * 1000.0, 0)} mm)",
							ElementRef = analyticalPreviewFrame3
						});
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewFrame4.PhysicalIdDisplay,
							CategoryName = "Dầm",
							Name = analyticalPreviewFrame4.Name,
							LevelName = analyticalPreviewFrame4.LevelName,
							ErrorDescription = $"Đè dọc trục với Dầm [{analyticalPreviewFrame3.PhysicalIdDisplay}] (Trùng {Math.Round(num11 * 1000.0, 0)} mm)",
							ElementRef = analyticalPreviewFrame4
						});
					}
				}
			}
		}
		foreach (AnalyticalPreviewFrame item in list3)
		{
			double num12 = Distance(item.X1, item.Y1, item.Z1, item.X2, item.Y2, item.Z2);
			if (num12 < 0.05)
			{
				list.Add(new AnalyticalPreviewIssue
				{
					Id = item.PhysicalIdDisplay,
					CategoryName = "Dầm",
					Name = item.Name,
					LevelName = item.LevelName,
					ErrorDescription = $"Chiều dài quá ngắn ({Math.Round(num12 * 1000.0, 1)} mm < 50 mm, nghi ngờ nét vẽ dư/lỗi)",
					ElementRef = item
				});
			}
		}
		for (int num13 = 0; num13 < zT6jickwuw6.Count; num13++)
		{
			AnalyticalPreviewArea analyticalPreviewArea = zT6jickwuw6[num13];
			XYZ xYZ10 = GssjUp1QQsX(analyticalPreviewArea);
			for (int num14 = num13 + 1; num14 < zT6jickwuw6.Count; num14++)
			{
				AnalyticalPreviewArea analyticalPreviewArea2 = zT6jickwuw6[num14];
				if (analyticalPreviewArea.AreaType != analyticalPreviewArea2.AreaType)
				{
					continue;
				}
				XYZ xYZ11 = GssjUp1QQsX(analyticalPreviewArea2);
				if (!(xYZ10.DistanceTo(xYZ11) < 0.05))
				{
					if (!(analyticalPreviewArea.AreaType == "Floor") || !(Math.Abs(xYZ10.Z - xYZ11.Z) < 0.1))
					{
						continue;
					}
					bool flag = false;
					foreach (XYZ point in analyticalPreviewArea.Points)
					{
						if (b99jLs5SFiP(point, analyticalPreviewArea2.Points) && !(zG3jLHVBg8I(point, analyticalPreviewArea2.Points) <= 0.01))
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						foreach (XYZ point2 in analyticalPreviewArea2.Points)
						{
							if (b99jLs5SFiP(point2, analyticalPreviewArea.Points) && !(zG3jLHVBg8I(point2, analyticalPreviewArea.Points) <= 0.01))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewArea.PhysicalIdDisplay,
							CategoryName = "Sàn",
							Name = analyticalPreviewArea.Name,
							LevelName = analyticalPreviewArea.LevelName,
							ErrorDescription = "Đè lên diện tích Sàn [" + analyticalPreviewArea2.PhysicalIdDisplay + "] (Lỗi chập sàn chồng lấn nhau)",
							ElementRef = analyticalPreviewArea
						});
						list.Add(new AnalyticalPreviewIssue
						{
							Id = analyticalPreviewArea2.PhysicalIdDisplay,
							CategoryName = "Sàn",
							Name = analyticalPreviewArea2.Name,
							LevelName = analyticalPreviewArea2.LevelName,
							ErrorDescription = "Đè lên diện tích Sàn [" + analyticalPreviewArea.PhysicalIdDisplay + "] (Lỗi chập sàn chồng lấn nhau)",
							ElementRef = analyticalPreviewArea2
						});
					}
				}
				else
				{
					list.Add(new AnalyticalPreviewIssue
					{
						Id = analyticalPreviewArea.PhysicalIdDisplay,
						CategoryName = ((analyticalPreviewArea.AreaType == "Wall") ? "Vách" : "Sàn"),
						Name = analyticalPreviewArea.Name,
						LevelName = analyticalPreviewArea.LevelName,
						ErrorDescription = $"Trùng khít vị trí với {((!(analyticalPreviewArea2.AreaType == "Wall")) ? "Sàn" : "Vách")} [{analyticalPreviewArea2.PhysicalIdDisplay}]",
						ElementRef = analyticalPreviewArea
					});
					list.Add(new AnalyticalPreviewIssue
					{
						Id = analyticalPreviewArea2.PhysicalIdDisplay,
						CategoryName = ((!(analyticalPreviewArea2.AreaType == "Wall")) ? "Sàn" : "Vách"),
						Name = analyticalPreviewArea2.Name,
						LevelName = analyticalPreviewArea2.LevelName,
						ErrorDescription = $"Trùng khít vị trí với {((!(analyticalPreviewArea.AreaType == "Wall")) ? "Sàn" : "Vách")} [{analyticalPreviewArea.PhysicalIdDisplay}]",
						ElementRef = analyticalPreviewArea2
					});
				}
			}
		}
		((ItemsControl)GridDuplicates).ItemsSource = list;
		if (bool_6)
		{
			if (list.Count <= 0)
			{
				((TextBlock)TxtStatus).Text = "Khong tim thay cau kien trung lap nao!";
				MessageBox.Show("Không tìm thấy cấu kiện trùng lặp nào!", "Kết Quả", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			((Selector)LeftTabControl).SelectedItem = TabDuplicates;
			((TextBlock)TxtStatus).Text = $"Tim thay {list.Count} cau kien trung lap/de nhau!";
			MessageBox.Show($"Tìm thấy {list.Count} cấu kiện trùng lặp/đè nhau!\nĐã chuyển sang tab 'Trùng Lặp' để kiểm tra.", "Kết Quả", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (list.Count > 0)
		{
			((TextBlock)TxtStatus).Text = $"Tim thay {list.Count} cau kien trung lap/de nhau!";
		}
		else
		{
			((TextBlock)TxtStatus).Text = "Khong con cau kien trung lap nao.";
		}
	}

	private XYZ GssjUp1QQsX(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (analyticalPreviewArea_0.Points == null || analyticalPreviewArea_0.Points.Count == 0)
		{
			return XYZ.Zero;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		foreach (XYZ point in analyticalPreviewArea_0.Points)
		{
			num += point.X;
			num2 += point.Y;
			num3 += point.Z;
		}
		return new XYZ(num / (double)analyticalPreviewArea_0.Points.Count, num2 / (double)analyticalPreviewArea_0.Points.Count, num3 / (double)analyticalPreviewArea_0.Points.Count);
	}

	private void lO5jUtPl2rX(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)GridDuplicates).SelectedItem is AnalyticalPreviewIssue analyticalPreviewIssue))
		{
			return;
		}
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			item.IsSelected = false;
		}
		foreach (AnalyticalPreviewArea item2 in zT6jickwuw6)
		{
			item2.IsSelected = false;
		}
		ih9jiBYvFUZ.Clear();
		tW0jivmNgcQ = analyticalPreviewIssue.ElementRef;
		if (tW0jivmNgcQ != null)
		{
			((AnalyticalPreviewElement)tW0jivmNgcQ).IsSelected = true;
			ih9jiBYvFUZ.Add((AnalyticalPreviewElement)tW0jivmNgcQ);
		}
		iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
		WWMjLUVVoM3((AnalyticalPreviewElement)tW0jivmNgcQ);
		t6XjUVaN6Vx();
	}

	private void OROjUznXxwU(object sender, RoutedEventArgs e)
	{
		if (((Selector)GridDuplicates).SelectedItem is AnalyticalPreviewIssue analyticalPreviewIssue)
		{
			if (MessageBox.Show($"Bạn có chắc chắn muốn xóa cấu kiện trùng [{analyticalPreviewIssue.Id}] ({analyticalPreviewIssue.Name}) không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				bJjjLy8WGLA();
				bool flag = false;
				if (analyticalPreviewIssue.ElementRef is AnalyticalPreviewFrame item)
				{
					flag = BawjiNh0XS1.Remove(item);
				}
				else if (analyticalPreviewIssue.ElementRef is AnalyticalPreviewArea item2)
				{
					flag = zT6jickwuw6.Remove(item2);
				}
				if (flag)
				{
					((TextBlock)TxtStatus).Text = "Da xoa cau kien trung ID: " + analyticalPreviewIssue.Id;
					tW0jivmNgcQ = null;
					xisjLo7Jfr5();
					T3kjUdOYfVm(bool_6: false);
					t6XjUVaN6Vx();
				}
			}
		}
		else
		{
			MessageBox.Show("Vui lòng chọn một cấu kiện trùng trong danh sách để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private double Distance(double x1, double y1, double z1, double x2, double y2, double z2)
	{
		return Math.Sqrt(Math.Pow(x1 - x2, 2.0) + Math.Pow(y1 - y2, 2.0) + Math.Pow(z1 - z2, 2.0));
	}

	private double rtajLV9Ocg5(double double_12, double double_13, double double_14, double double_15)
	{
		return Math.Sqrt(Math.Pow(double_12 - double_14, 2.0) + Math.Pow(double_13 - double_15, 2.0));
	}

	private double fCajLnrB7pB(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17)
	{
		double num = xyz_17.X - xyz_16.X;
		double num2 = xyz_17.Y - xyz_16.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double val = ((xyz_15.X - xyz_16.X) * num + (xyz_15.Y - xyz_16.Y) * num2) / num3;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double double_ = xyz_16.X + val * num;
			double double_2 = xyz_16.Y + val * num2;
			return rtajLV9Ocg5(xyz_15.X, xyz_15.Y, double_, double_2);
		}
		return rtajLV9Ocg5(xyz_15.X, xyz_15.Y, xyz_16.X, xyz_16.Y);
	}

	private bool b99jLs5SFiP(XYZ xyz_15, List<XYZ> list_13)
	{
		if (list_13 == null || list_13.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = list_13.Count - 1;
		while (num < list_13.Count)
		{
			if (list_13[num].Y > xyz_15.Y != list_13[index].Y > xyz_15.Y && xyz_15.X < (list_13[index].X - list_13[num].X) * (xyz_15.Y - list_13[num].Y) / (list_13[index].Y - list_13[num].Y) + list_13[num].X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private double zG3jLHVBg8I(XYZ xyz_15, List<XYZ> list_13)
	{
		if (list_13 == null || list_13.Count == 0)
		{
			return double.MaxValue;
		}
		double num = double.MaxValue;
		for (int i = 0; i < list_13.Count; i++)
		{
			XYZ xyz_16 = list_13[i];
			XYZ xyz_17 = list_13[(i + 1) % list_13.Count];
			double num2 = fCajLnrB7pB(xyz_15, xyz_16, xyz_17);
			if (!(num2 >= num))
			{
				num = num2;
			}
		}
		return num;
	}

	private void WWMjLUVVoM3(AnalyticalPreviewElement analyticalPreviewElement_0)
	{
		if (analyticalPreviewElement_0 == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(analyticalPreviewElement_0.LevelName) && PUFji3JCP2E != null && PUFji3JCP2E.Count > 0)
		{
			double JBbvdEFE58V;
			if (analyticalPreviewElement_0 is AnalyticalPreviewFrame analyticalPreviewFrame)
			{
				JBbvdEFE58V = Math.Max(analyticalPreviewFrame.Z1, analyticalPreviewFrame.Z2);
			}
			else
			{
				JBbvdEFE58V = ((analyticalPreviewElement_0 is AnalyticalPreviewArea analyticalPreviewArea && analyticalPreviewArea.Points.Count > 0) ? analyticalPreviewArea.Points[0].Z : analyticalPreviewElement_0.LevelElevation);
			}
			AnalyticalPreviewStory analyticalPreviewStory = PUFji3JCP2E.OrderBy((AnalyticalPreviewStory s) => Math.Abs(s.Elevation - JBbvdEFE58V)).FirstOrDefault();
			if (analyticalPreviewStory != null && analyticalPreviewStory != aS0jiJwxQyR)
			{
				aS0jiJwxQyR = analyticalPreviewStory;
				q7yjHdfBZmd();
			}
		}
		double double_ = 0.0;
		double double_2 = 0.0;
		if (!(analyticalPreviewElement_0 is AnalyticalPreviewFrame analyticalPreviewFrame2))
		{
			if (analyticalPreviewElement_0 is AnalyticalPreviewArea mjdtikjHUm6nHCgdHRoh_)
			{
				XYZ xYZ = GssjUp1QQsX(mjdtikjHUm6nHCgdHRoh_);
				double_ = xYZ.X;
				double_2 = xYZ.Y;
			}
		}
		else
		{
			double_ = (analyticalPreviewFrame2.X1 + analyticalPreviewFrame2.X2) / 2.0;
			double_2 = (analyticalPreviewFrame2.Y1 + analyticalPreviewFrame2.Y2) / 2.0;
		}
		zJSjLL073vF(double_, double_2, 12.0);
	}

	private void zJSjLL073vF(double double_12, double double_13, double double_14 = 6.0)
	{
		if (((Selector)CbViewMode).SelectedIndex != 0)
		{
			((Selector)CbViewMode).SelectedIndex = 0;
		}
		TKtjUerBnjN();
		double num = ((FrameworkElement)CanvasContainer).ActualWidth;
		double num2 = ((FrameworkElement)CanvasContainer).ActualHeight;
		if (!(num > 0.0))
		{
			num = 600.0;
		}
		if (num2 <= 0.0)
		{
			num2 = 500.0;
		}
		UJeji6cgZtD = double_14;
		SEVjeIftBG7 = num / 2.0 - 40.0 - (double_12 - sL0jiGPw6uK) * double_14;
		n9bjeyGxQ3F = num2 / 2.0 - 40.0 - (jCGjiQGvwOi - double_13) * double_14;
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		GEYjljLAbnT.X = 0.0;
		GEYjljLAbnT.Y = 0.0;
		t6XjUVaN6Vx();
	}

	private void k0gjLC7UucS(object sender, RoutedEventArgs e)
	{
		bJjjLy8WGLA();
		BKTjLOEsimQ();
		double double_ = Math.Max(0.5, UQwjiZRUoZy.BeamExtendTolerance * 0.3048);
		int num = 0;
		List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam" && m.IsSelected).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Vui lòng chọn ít nhất một dầm để thực hiện Extend/Trim.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		List<AnalyticalPreviewFrame> list2 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam").ToList();
		double W0SvdopuSUR = aS0jiJwxQyR?.Elevation ?? 0.0;
		double ksOvdktCl2d = 0.001;
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			list2 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) =>
			{
				if (!(m.FrameType == "Beam"))
				{
					return false;
				}
				return Math.Abs(m.Z1 - W0SvdopuSUR) < ksOvdktCl2d || Math.Abs(m.Z2 - W0SvdopuSUR) < ksOvdktCl2d;
			}).ToList();
		}
		else if (((Selector)CbViewMode).SelectedIndex == 1 && R4rjiDI5gKs != null)
		{
			double vfcvdYtv6p9 = R4rjiDI5gKs.Coordinate;
			bool x2IvdF8mfiy = R4rjiDI5gKs.Direction == "Y";
			list2 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) =>
			{
				if (!(m.FrameType == "Beam"))
				{
					return false;
				}
				if (!x2IvdF8mfiy)
				{
					if (Math.Abs(m.X1 - vfcvdYtv6p9) >= 0.3)
					{
						return false;
					}
					return Math.Abs(m.X2 - vfcvdYtv6p9) < 0.3;
				}
				return Math.Abs(m.Y1 - vfcvdYtv6p9) < 0.3 && Math.Abs(m.Y2 - vfcvdYtv6p9) < 0.3;
			}).ToList();
		}
		List<AnalyticalPreviewFrame> list3 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Column").ToList();
		List<AnalyticalPreviewArea> list4 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Wall").ToList();
		foreach (AnalyticalPreviewFrame item in list)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (AnalyticalPreviewFrame item2 in list2)
			{
				if (!(item2.Id == item.Id))
				{
					if (!(Distance(item.X1, item.Y1, item.Z1, item2.X1, item2.Y1, item2.Z1) >= 0.01) || Distance(item.X1, item.Y1, item.Z1, item2.X2, item2.Y2, item2.Z2) < 0.01)
					{
						flag = true;
					}
					if (!(Distance(item.X2, item.Y2, item.Z2, item2.X1, item2.Y1, item2.Z1) >= 0.01) || Distance(item.X2, item.Y2, item.Z2, item2.X2, item2.Y2, item2.Z2) < 0.01)
					{
						flag2 = true;
					}
				}
			}
			foreach (AnalyticalPreviewFrame item3 in list3)
			{
				if (!(Distance(item.X1, item.Y1, item.Z1, item3.X1, item3.Y1, item3.Z1) >= 0.01) || Distance(item.X1, item.Y1, item.Z1, item3.X2, item3.Y2, item3.Z2) < 0.01)
				{
					flag = true;
				}
				if (!(Distance(item.X2, item.Y2, item.Z2, item3.X1, item3.Y1, item3.Z1) >= 0.01) || Distance(item.X2, item.Y2, item.Z2, item3.X2, item3.Y2, item3.Z2) < 0.01)
				{
					flag2 = true;
				}
			}
			foreach (AnalyticalPreviewArea item4 in list4)
			{
				foreach (XYZ point in item4.Points)
				{
					if (!(Distance(item.X1, item.Y1, item.Z1, point.X, point.Y, point.Z) >= 0.01))
					{
						flag = true;
					}
					if (Distance(item.X2, item.Y2, item.Z2, point.X, point.Y, point.Z) < 0.01)
					{
						flag2 = true;
					}
				}
			}
			bool flag3 = !flag;
			bool flag4 = !flag2;
			if (flag3)
			{
				XYZ xYZ = Pw3jLiRV7dZ(item.X1, item.Y1, item.Z1, item.X1 - item.X2, item.Y1 - item.Y2, list2, item.Id, double_);
				if (xYZ != null)
				{
					item.X1 = xYZ.X;
					item.Y1 = xYZ.Y;
					item.Z1 = xYZ.Z;
					num++;
				}
			}
			if (flag4)
			{
				XYZ xYZ2 = Pw3jLiRV7dZ(item.X2, item.Y2, item.Z2, item.X2 - item.X1, item.Y2 - item.Y1, list2, item.Id, double_);
				if (xYZ2 != null)
				{
					item.X2 = xYZ2.X;
					item.Y2 = xYZ2.Y;
					item.Z2 = xYZ2.Z;
					num++;
				}
			}
		}
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã Extend/Trim thành công {num} đầu dầm tự do.";
		MessageBox.Show($"Đã Extend/Trim thành công {num} đầu dầm tự do vào các thanh giao nhau.", "Hoàn tất");
	}

	private XYZ Pw3jLiRV7dZ(double double_12, double double_13, double double_14, double double_15, double double_16, List<AnalyticalPreviewFrame> list_13, string string_3, double double_17)
	{
		double num = Math.Sqrt(double_15 * double_15 + double_16 * double_16);
		if (num >= 1E-05)
		{
			double_15 /= num;
			double_16 /= num;
			XYZ result = null;
			double num2 = double.MaxValue;
			{
				foreach (AnalyticalPreviewFrame item in list_13)
				{
					if (item.Id == string_3)
					{
						continue;
					}
					double x = item.X1;
					double y = item.Y1;
					double x2 = item.X2;
					double y2 = item.Y2;
					double num3 = x2 - x;
					double num4 = y2 - y;
					double num5 = double_15 * num4 - double_16 * num3;
					if (Math.Abs(num5) < 1E-06)
					{
						continue;
					}
					double num6 = ((x - double_12) * num4 - (y - double_13) * num3) / num5;
					double num7 = ((x - double_12) * double_16 - (y - double_13) * double_15) / num5;
					if (num7 >= -0.01 && num7 <= 1.01)
					{
						double num8 = Math.Abs(num6);
						if (num8 <= double_17 && num8 < num2)
						{
							num2 = num8;
							result = new XYZ(double_12 + num6 * double_15, double_13 + num6 * double_16, double_14);
						}
					}
				}
				return result;
			}
		}
		return null;
	}

	private void kWGjLeg2UwH(object sender, RoutedEventArgs e)
	{
		bJjjLy8WGLA();
		int num = 0;
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1.Where((AnalyticalPreviewFrame analyticalPreviewFrame_1) =>
		{
			if (!(analyticalPreviewFrame_1.FrameType == "Beam"))
			{
				return false;
			}
			return analyticalPreviewFrame_1.IsSelected || !BawjiNh0XS1.Any((AnalyticalPreviewFrame x) => x.IsSelected);
		}).ToList())
		{
			double num2 = item.X2 - item.X1;
			double num3 = item.Y2 - item.Y1;
			_ = item.Z2;
			_ = item.Z1;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 < 0.1)
			{
				continue;
			}
			double num5 = Math.Abs(num2 / num4);
			if (num5 <= 0.99)
			{
				if (num5 < 0.1)
				{
					item.X2 = item.X1;
					item.Z2 = item.Z1;
					num++;
				}
			}
			else
			{
				item.Y2 = item.Y1;
				item.Z2 = item.Z1;
				num++;
			}
		}
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã căn thẳng vuông góc {num} dầm.";
		MessageBox.Show($"Đã nắn thẳng thành công {num} cấu kiện theo phương song song lưới trục.", "Hoàn tất");
	}

	private void JcwjLlxPnff(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.SplitSlab)
		{
			myHjUuCRhOX();
			ypQjiSDGW5C = EditMode.SplitSlab;
			((UIElement)BorderSplitSlabConfig).Visibility = System.Windows.Visibility.Visible;
			((TextBlock)TxtStatus).Text = "Nhấp 2 điểm trên canvas để tạo đường chia cắt các sàn (hoặc chia tất cả sàn đi qua nếu không chọn sàn nào).";
		}
		else
		{
			myHjUuCRhOX();
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ chia sàn.";
		}
		xNujU5lXmX8();
		t6XjUVaN6Vx();
	}

	private void QNPjLMym1hB(object sender, RoutedEventArgs e)
	{
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((TextBlock)TxtStatus).Text = "Nhấp 2 điểm trên canvas để tạo đường chia cắt các sàn (hoặc chia tất cả sàn đi qua nếu không chọn sàn nào).";
		t6XjUVaN6Vx();
	}

	private void DgSjL9gCH5m(object sender, RoutedEventArgs e)
	{
		BpHjL3tKYSk();
	}

	private void KO9jLxr3WtV(object sender, RoutedEventArgs e)
	{
		myHjUuCRhOX();
		((TextBlock)TxtStatus).Text = "Đã hủy chia sàn.";
		t6XjUVaN6Vx();
	}

	private void N36jLmRBG7g(XYZ xyz_15, XYZ xyz_16)
	{
		bJjjLy8WGLA();
		List<AnalyticalPreviewArea> list = zT6jickwuw6.Where((AnalyticalPreviewArea analyticalPreviewArea_0) =>
		{
			if (!(analyticalPreviewArea_0.AreaType != "Wall"))
			{
				return false;
			}
			return analyticalPreviewArea_0.IsSelected || !zT6jickwuw6.Any((AnalyticalPreviewArea analyticalPreviewArea) => analyticalPreviewArea.IsSelected && analyticalPreviewArea.AreaType != "Wall");
		}).ToList();
		if (list.Count != 0)
		{
			List<AnalyticalPreviewArea> list2 = new List<AnalyticalPreviewArea>();
			List<AnalyticalPreviewArea> list3 = new List<AnalyticalPreviewArea>();
			foreach (AnalyticalPreviewArea item4 in list)
			{
				if (item4.Points == null || item4.Points.Count < 3)
				{
					continue;
				}
				double num = 0.0 - (xyz_16.Y - xyz_15.Y);
				double num2 = xyz_16.X - xyz_15.X;
				double num3 = Math.Sqrt(num * num + num2 * num2);
				if (!(num3 >= 1E-05))
				{
					continue;
				}
				num /= num3;
				num2 /= num3;
				double num4 = num * xyz_15.X + num2 * xyz_15.Y;
				List<XYZ> list4 = new List<XYZ>();
				List<XYZ> list5 = new List<XYZ>();
				int count = item4.Points.Count;
				double num5 = 0.005;
				for (int num6 = 0; num6 < count; num6++)
				{
					XYZ xYZ = item4.Points[num6];
					XYZ xYZ2 = item4.Points[(num6 + 1) % count];
					double num7 = num * xYZ.X + num2 * xYZ.Y - num4;
					double num8 = num * xYZ2.X + num2 * xYZ2.Y - num4;
					if (!(Math.Abs(num7) >= num5))
					{
						num7 = 0.0;
					}
					if (!(Math.Abs(num8) >= num5))
					{
						num8 = 0.0;
					}
					if (num7 <= 0.0)
					{
						if (num7 >= 0.0)
						{
							list4.Add(xYZ);
							list5.Add(xYZ);
						}
						else
						{
							list5.Add(xYZ);
						}
					}
					else
					{
						list4.Add(xYZ);
					}
					if ((num7 > 0.0 && !(num8 >= 0.0)) || (!(num7 >= 0.0) && num8 > 0.0))
					{
						double num9 = num7 / (num7 - num8);
						double x = xYZ.X + num9 * (xYZ2.X - xYZ.X);
						double y = xYZ.Y + num9 * (xYZ2.Y - xYZ.Y);
						XYZ item = new XYZ(x, y, xYZ.Z);
						list4.Add(item);
						list5.Add(item);
					}
				}
				list4 = UvkjLjYghOY(list4);
				list5 = UvkjLjYghOY(list5);
				if (list4.Count >= 3 && list5.Count >= 3)
				{
					list3.Add(item4);
					AnalyticalPreviewArea item2 = new AnalyticalPreviewArea
					{
						Id = Guid.NewGuid().ToString(),
						PhysicalId = item4.PhysicalId,
						Name = item4.Name + "_A",
						AreaType = item4.AreaType,
						Thickness = item4.Thickness,
						StructuralRole = item4.StructuralRole,
						LevelName = item4.LevelName,
						LevelElevation = item4.LevelElevation,
						OverrideMaterialId = item4.OverrideMaterialId,
						Points = list4
					};
					AnalyticalPreviewArea item3 = new AnalyticalPreviewArea
					{
						Id = Guid.NewGuid().ToString(),
						PhysicalId = item4.PhysicalId,
						Name = item4.Name + "_B",
						AreaType = item4.AreaType,
						Thickness = item4.Thickness,
						StructuralRole = item4.StructuralRole,
						LevelName = item4.LevelName,
						LevelElevation = item4.LevelElevation,
						OverrideMaterialId = item4.OverrideMaterialId,
						Points = list5
					};
					list2.Add(item2);
					list2.Add(item3);
				}
			}
			if (list2.Count <= 0)
			{
				MessageBox.Show("Đường cắt vẽ qua không cắt đôi được sàn nào đã chọn.", "Thông báo");
			}
			else
			{
				foreach (AnalyticalPreviewArea item5 in list3)
				{
					zT6jickwuw6.Remove(item5);
				}
				zT6jickwuw6.AddRange(list2);
				((TextBlock)TxtStatus).Text = $"Đã chia {list3.Count} sàn thành {list2.Count} sàn nhỏ.";
				xisjLo7Jfr5();
				MessageBox.Show($"Đã chia thành công {list3.Count} sàn thành {list2.Count} phân đoạn sàn mới.", "Hoàn tất");
			}
			myHjUuCRhOX();
			t6XjUVaN6Vx();
		}
		else
		{
			MessageBox.Show("Không có sàn nào để chia.", "Thông báo");
			myHjUuCRhOX();
			t6XjUVaN6Vx();
		}
	}

	private List<XYZ> UvkjLjYghOY(List<XYZ> list_13)
	{
		List<XYZ> list = new List<XYZ>();
		double num = 0.005;
		foreach (XYZ item in list_13)
		{
			if (list.Count != 0)
			{
				if (list[list.Count - 1].DistanceTo(item) > num)
				{
					list.Add(item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		if (list.Count > 1 && list[0].DistanceTo(list[list.Count - 1]) <= num)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private bool LRNjLNsZDJF(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17, XYZ xyz_18, out XYZ xyz_19)
	{
		xyz_19 = null;
		double num = (xyz_15.X - xyz_16.X) * (xyz_17.Y - xyz_18.Y) - (xyz_15.Y - xyz_16.Y) * (xyz_17.X - xyz_18.X);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((xyz_15.X - xyz_17.X) * (xyz_17.Y - xyz_18.Y) - (xyz_15.Y - xyz_17.Y) * (xyz_17.X - xyz_18.X)) / num;
			double num3 = (0.0 - ((xyz_15.X - xyz_16.X) * (xyz_15.Y - xyz_17.Y) - (xyz_15.Y - xyz_16.Y) * (xyz_15.X - xyz_17.X))) / num;
			if (num2 < -0.0001 || !(num2 <= 1.0001) || !(num3 >= -0.0001) || !(num3 <= 1.0001))
			{
				return false;
			}
			num2 = Math.Max(0.0, Math.Min(1.0, num2));
			double x = xyz_15.X + num2 * (xyz_16.X - xyz_15.X);
			double y = xyz_15.Y + num2 * (xyz_16.Y - xyz_15.Y);
			xyz_19 = new XYZ(x, y, 0.0);
			return true;
		}
		return false;
	}

	private List<XYZ> j3BjLch1viH(List<XYZ> list_13)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item in list_13)
		{
			if (list.Count <= 0 || !(list.Last().DistanceTo(item) < 0.005))
			{
				if (list.Count < 2 || !(list[list.Count - 2].DistanceTo(item) < 0.005))
				{
					list.Add(item);
				}
				else
				{
					list.RemoveAt(list.Count - 1);
				}
			}
		}
		bool flag = true;
		while (flag && list.Count >= 3)
		{
			flag = false;
			if (!(list[list.Count - 1].DistanceTo(list[1]) >= 0.005) && list[0].DistanceTo(list[list.Count - 2]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				list.RemoveAt(0);
				flag = true;
			}
			if (list[0].DistanceTo(list[list.Count - 1]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				flag = true;
			}
		}
		if (list.Count >= 3)
		{
			List<XYZ> list2 = new List<XYZ>();
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = list[(i - 1 + list.Count) % list.Count];
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
				XYZ source = (xYZ3 - xYZ2).Normalize();
				if (!(Math.Abs(xYZ4.DotProduct(source)) >= 0.999))
				{
					list2.Add(xYZ2);
				}
			}
			list = list2;
		}
		return list;
	}

	private List<List<XYZ>> jxWjLTwTRu8(List<XYZ> list_13)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item in list_13)
		{
			int num = -1;
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(list2[i].DistanceTo(item) >= 0.005))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				list2.Add(item);
				continue;
			}
			List<XYZ> list3 = new List<XYZ>();
			for (int j = num; j < list2.Count; j++)
			{
				list3.Add(list2[j]);
			}
			if (list3.Count >= 3)
			{
				list.Add(list3);
			}
			list2.RemoveRange(num + 1, list2.Count - num - 1);
		}
		if (list2.Count >= 3)
		{
			list.Add(list2);
		}
		return list;
	}

	private void BpHjL3tKYSk()
	{
		bJjjLy8WGLA();
		List<AnalyticalPreviewArea> list = zT6jickwuw6.Where((AnalyticalPreviewArea analyticalPreviewArea_0) =>
		{
			if (!(analyticalPreviewArea_0.AreaType != "Wall"))
			{
				return false;
			}
			return analyticalPreviewArea_0.IsSelected || !zT6jickwuw6.Any((AnalyticalPreviewArea x) => x.IsSelected && x.AreaType != "Wall");
		}).ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Không có sàn nào để chia.", "Thông báo");
			myHjUuCRhOX();
			t6XjUVaN6Vx();
			return;
		}
		int num = 0;
		int num2 = 0;
		List<AnalyticalPreviewArea> list2 = new List<AnalyticalPreviewArea>();
		List<AnalyticalPreviewArea> list3 = new List<AnalyticalPreviewArea>();
		foreach (AnalyticalPreviewArea item2 in list)
		{
			if (item2.Points == null || item2.Points.Count < 3)
			{
				continue;
			}
			List<oCmd36vYOZeoL63bbZGX> list4 = new List<oCmd36vYOZeoL63bbZGX>();
			int count = item2.Points.Count;
			List<XYZ> list5 = new List<XYZ>();
			for (int num3 = 0; num3 < count; num3++)
			{
				XYZ xYZ = new XYZ(item2.Points[num3].X, item2.Points[num3].Y, 0.0);
				XYZ xyz_ = new XYZ(item2.Points[(num3 + 1) % count].X, item2.Points[(num3 + 1) % count].Y, 0.0);
				list4.Add(new oCmd36vYOZeoL63bbZGX(xYZ, xyz_));
				list5.Add(xYZ);
			}
			double qfGvdzQCfca = item2.Points[0].Z;
			if (item2.Points.Any((XYZ p) => Math.Abs(p.Z - qfGvdzQCfca) > 0.001))
			{
				continue;
			}
			foreach (AnalyticalPreviewFrame item3 in BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam" && Math.Abs(m.Z1 - qfGvdzQCfca) < 0.001 && Math.Abs(m.Z2 - qfGvdzQCfca) < 0.001).ToList())
			{
				XYZ xYZ2 = new XYZ(item3.X1, item3.Y1, 0.0);
				XYZ xYZ3 = new XYZ(item3.X2, item3.Y2, 0.0);
				if (xYZ2.DistanceTo(xYZ3) > 0.0001)
				{
					list4.Add(new oCmd36vYOZeoL63bbZGX(xYZ2, xYZ3));
				}
			}
			List<oCmd36vYOZeoL63bbZGX> list6 = new List<oCmd36vYOZeoL63bbZGX>();
			for (int num4 = 0; num4 < list4.Count; num4++)
			{
				oCmd36vYOZeoL63bbZGX fhZvps8HXYy = list4[num4];
				List<XYZ> list7 = new List<XYZ> { fhZvps8HXYy.P1, fhZvps8HXYy.PANvYqI6ZVS };
				for (int num5 = 0; num5 < list4.Count; num5++)
				{
					if (num4 != num5)
					{
						oCmd36vYOZeoL63bbZGX oCmd36vYOZeoL63bbZGX2 = list4[num5];
						if (LRNjLNsZDJF(fhZvps8HXYy.P1, fhZvps8HXYy.PANvYqI6ZVS, oCmd36vYOZeoL63bbZGX2.P1, oCmd36vYOZeoL63bbZGX2.PANvYqI6ZVS, out var xyz_2))
						{
							list7.Add(xyz_2);
						}
					}
				}
				list7 = list7.OrderBy((XYZ pt) => pt.DistanceTo(fhZvps8HXYy.P1)).ToList();
				List<XYZ> list8 = new List<XYZ>();
				foreach (XYZ CPZvpUitJpx in list7)
				{
					if (!list8.Any((XYZ cp) => cp.DistanceTo(CPZvpUitJpx) < 0.005))
					{
						list8.Add(CPZvpUitJpx);
					}
				}
				for (int num6 = 0; num6 < list8.Count - 1; num6++)
				{
					if (!(list8[num6].DistanceTo(list8[num6 + 1]) <= 0.005))
					{
						list6.Add(new oCmd36vYOZeoL63bbZGX(list8[num6], list8[num6 + 1]));
					}
				}
			}
			List<oCmd36vYOZeoL63bbZGX> list9 = new List<oCmd36vYOZeoL63bbZGX>();
			foreach (oCmd36vYOZeoL63bbZGX item4 in list6)
			{
				bool flag = false;
				foreach (oCmd36vYOZeoL63bbZGX item5 in list9)
				{
					if ((!(item4.P1.DistanceTo(item5.P1) >= 0.005) && item4.PANvYqI6ZVS.DistanceTo(item5.PANvYqI6ZVS) < 0.005) || (item4.P1.DistanceTo(item5.PANvYqI6ZVS) < 0.005 && !(item4.PANvYqI6ZVS.DistanceTo(item5.P1) >= 0.005)))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list9.Add(item4);
				}
			}
			List<o2fNt9vYW0QXA2G8pk5k> list10 = new List<o2fNt9vYW0QXA2G8pk5k>();
			foreach (oCmd36vYOZeoL63bbZGX DK1vpiF2QJf in list9)
			{
				o2fNt9vYW0QXA2G8pk5k o2fNt9vYW0QXA2G8pk5k2 = list10.FirstOrDefault((o2fNt9vYW0QXA2G8pk5k n) => n.P.DistanceTo(DK1vpiF2QJf.P1) < 0.005);
				if (o2fNt9vYW0QXA2G8pk5k2 == null)
				{
					o2fNt9vYW0QXA2G8pk5k2 = new o2fNt9vYW0QXA2G8pk5k
					{
						P = DK1vpiF2QJf.P1
					};
					list10.Add(o2fNt9vYW0QXA2G8pk5k2);
				}
				o2fNt9vYW0QXA2G8pk5k o2fNt9vYW0QXA2G8pk5k3 = list10.FirstOrDefault((o2fNt9vYW0QXA2G8pk5k n) => n.P.DistanceTo(DK1vpiF2QJf.PANvYqI6ZVS) < 0.005);
				if (o2fNt9vYW0QXA2G8pk5k3 == null)
				{
					o2fNt9vYW0QXA2G8pk5k3 = new o2fNt9vYW0QXA2G8pk5k
					{
						P = DK1vpiF2QJf.PANvYqI6ZVS
					};
					list10.Add(o2fNt9vYW0QXA2G8pk5k3);
				}
				hkMY2dvY83GXuOqI0jDG hkMY2dvY83GXuOqI0jDG2 = new hkMY2dvY83GXuOqI0jDG
				{
					QSvvY5J924V = o2fNt9vYW0QXA2G8pk5k2,
					End = o2fNt9vYW0QXA2G8pk5k3,
					Angle = Math.Atan2(DK1vpiF2QJf.PANvYqI6ZVS.Y - DK1vpiF2QJf.P1.Y, DK1vpiF2QJf.PANvYqI6ZVS.X - DK1vpiF2QJf.P1.X)
				};
				hkMY2dvY83GXuOqI0jDG hkMY2dvY83GXuOqI0jDG3 = (hkMY2dvY83GXuOqI0jDG2.eScvYuO58Dt = new hkMY2dvY83GXuOqI0jDG
				{
					QSvvY5J924V = o2fNt9vYW0QXA2G8pk5k3,
					End = o2fNt9vYW0QXA2G8pk5k2,
					Angle = Math.Atan2(DK1vpiF2QJf.P1.Y - DK1vpiF2QJf.PANvYqI6ZVS.Y, DK1vpiF2QJf.P1.X - DK1vpiF2QJf.PANvYqI6ZVS.X)
				});
				hkMY2dvY83GXuOqI0jDG3.eScvYuO58Dt = hkMY2dvY83GXuOqI0jDG2;
				o2fNt9vYW0QXA2G8pk5k2.Edges.Add(hkMY2dvY83GXuOqI0jDG2);
				o2fNt9vYW0QXA2G8pk5k3.Edges.Add(hkMY2dvY83GXuOqI0jDG3);
			}
			foreach (o2fNt9vYW0QXA2G8pk5k item6 in list10)
			{
				item6.Edges.Sort((hkMY2dvY83GXuOqI0jDG a, hkMY2dvY83GXuOqI0jDG b) => a.Angle.CompareTo(b.Angle));
			}
			foreach (o2fNt9vYW0QXA2G8pk5k item7 in list10)
			{
				for (int num7 = 0; num7 < item7.Edges.Count; num7++)
				{
					hkMY2dvY83GXuOqI0jDG hkMY2dvY83GXuOqI0jDG4 = item7.Edges[num7];
					int num8 = hkMY2dvY83GXuOqI0jDG4.End.Edges.IndexOf(hkMY2dvY83GXuOqI0jDG4.eScvYuO58Dt);
					if (num8 != -1)
					{
						hkMY2dvY83GXuOqI0jDG4.z70vY1W0gc8 = hkMY2dvY83GXuOqI0jDG4.End.Edges[(num8 + 1) % hkMY2dvY83GXuOqI0jDG4.End.Edges.Count];
					}
				}
			}
			List<List<XYZ>> list11 = new List<List<XYZ>>();
			foreach (o2fNt9vYW0QXA2G8pk5k item8 in list10)
			{
				foreach (hkMY2dvY83GXuOqI0jDG edge in item8.Edges)
				{
					if (edge.nkivY72m5Fe)
					{
						continue;
					}
					List<XYZ> list12 = new List<XYZ>();
					hkMY2dvY83GXuOqI0jDG hkMY2dvY83GXuOqI0jDG5 = edge;
					while (hkMY2dvY83GXuOqI0jDG5 != null && !hkMY2dvY83GXuOqI0jDG5.nkivY72m5Fe)
					{
						hkMY2dvY83GXuOqI0jDG5.nkivY72m5Fe = true;
						list12.Add(hkMY2dvY83GXuOqI0jDG5.QSvvY5J924V.P);
						hkMY2dvY83GXuOqI0jDG5 = (hkMY2dvY83GXuOqI0jDG)hkMY2dvY83GXuOqI0jDG5.z70vY1W0gc8;
					}
					if (list12.Count >= 3)
					{
						double num9 = 0.0;
						for (int num10 = 0; num10 < list12.Count; num10++)
						{
							XYZ xYZ4 = list12[num10];
							XYZ xYZ5 = list12[(num10 + 1) % list12.Count];
							num9 += (xYZ5.X - xYZ4.X) * (xYZ5.Y + xYZ4.Y);
						}
						if (num9 > 0.0001)
						{
							list11.Add(list12);
						}
					}
				}
			}
			List<List<XYZ>> list13 = new List<List<XYZ>>();
			foreach (List<XYZ> item9 in list11)
			{
				XYZ zero = XYZ.Zero;
				foreach (XYZ item10 in item9)
				{
					zero += item10;
				}
				zero /= (double)item9.Count;
				bool flag2 = false;
				int num11 = 0;
				int index = list5.Count - 1;
				while (num11 < list5.Count)
				{
					if (list5[num11].Y > zero.Y != list5[index].Y > zero.Y && zero.X < (list5[index].X - list5[num11].X) * (zero.Y - list5[num11].Y) / (list5[index].Y - list5[num11].Y) + list5[num11].X)
					{
						flag2 = !flag2;
					}
					index = num11++;
				}
				if (flag2)
				{
					list13.Add(item9);
				}
			}
			if (list13.Count <= 1)
			{
				continue;
			}
			list2.Add(item2);
			num++;
			int num12 = 65;
			foreach (List<XYZ> item11 in list13)
			{
				List<XYZ> list_ = j3BjLch1viH(item11);
				foreach (List<XYZ> item12 in jxWjLTwTRu8(list_))
				{
					if (item12.Count >= 3)
					{
						List<XYZ> points = item12.Select((XYZ p) => new XYZ(p.X, p.Y, qfGvdzQCfca)).ToList();
						AnalyticalPreviewArea item = new AnalyticalPreviewArea
						{
							Id = Guid.NewGuid().ToString(),
							PhysicalId = item2.PhysicalId,
							Name = item2.Name + "_" + (char)num12,
							AreaType = item2.AreaType,
							Thickness = item2.Thickness,
							StructuralRole = item2.StructuralRole,
							LevelName = item2.LevelName,
							LevelElevation = item2.LevelElevation,
							OverrideMaterialId = item2.OverrideMaterialId,
							Points = points
						};
						list3.Add(item);
						num2++;
					}
				}
				num12++;
			}
		}
		if (list3.Count > 0)
		{
			foreach (AnalyticalPreviewArea item13 in list2)
			{
				zT6jickwuw6.Remove(item13);
			}
			zT6jickwuw6.AddRange(list3);
			((TextBlock)TxtStatus).Text = $"Đã tự động chia {num} sàn thành {num2} sàn lọt lòng dầm.";
			xisjLo7Jfr5();
			MessageBox.Show($"Đã tự động chia thành công {num} sàn thành {num2} ô sàn mới lọt lòng dầm.", "Hoàn tất");
		}
		else
		{
			MessageBox.Show("Không tìm thấy ô sàn nào có dầm băng qua để chia tự động.", "Thông báo");
		}
		myHjUuCRhOX();
		t6XjUVaN6Vx();
	}

	private XYZ qJ3jLZCOiqb(AnalyticalPreviewFrame analyticalPreviewFrame_1, AnalyticalPreviewFrame analyticalPreviewFrame_2, XYZ xyz_15)
	{
		double x = analyticalPreviewFrame_1.X1;
		double y = analyticalPreviewFrame_1.Y1;
		double x2 = analyticalPreviewFrame_1.X2;
		double y2 = analyticalPreviewFrame_1.Y2;
		double x3 = analyticalPreviewFrame_2.X1;
		double y3 = analyticalPreviewFrame_2.Y1;
		double x4 = analyticalPreviewFrame_2.X2;
		double y4 = analyticalPreviewFrame_2.Y2;
		double num = 0.0 - (y2 - y);
		double num2 = x2 - x;
		double num3 = num * x + num2 * y;
		double num4 = 0.0 - (y4 - y3);
		double num5 = x4 - x3;
		double num6 = num4 * x3 + num5 * y3;
		double num7 = num * num5 - num4 * num2;
		if (Math.Abs(num7) >= 1E-05)
		{
			double x5 = (num3 * num5 - num6 * num2) / num7;
			double y5 = (num * num6 - num4 * num3) / num7;
			return new XYZ(x5, y5, xyz_15.Z);
		}
		return null;
	}

	private XYZ jPXjLPb8rdL(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17)
	{
		double num = xyz_17.X - xyz_16.X;
		double num2 = xyz_17.Y - xyz_16.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = ((xyz_15.X - xyz_16.X) * num + (xyz_15.Y - xyz_16.Y) * num2) / num3;
			return new XYZ(xyz_16.X + num4 * num, xyz_16.Y + num4 * num2, xyz_15.Z);
		}
		return xyz_16;
	}

	private void E2fjLRMQ9pD(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.DrawBeam)
		{
			ypQjiSDGW5C = EditMode.DrawBeam;
			usDjizxubpO.Clear();
			FGbjiYxQL55 = null;
			ElementId selectedValue = ElementId.InvalidElementId;
			if (!(((Selector)CbSections).SelectedValue is ElementId elementId))
			{
				FamilySymbol familySymbol = KM2jeslH0tZ.FirstOrDefault((FamilySymbol s) => s.Category?.Id.bqynAg4Pog4() == -2001320L);
				if (familySymbol != null)
				{
					selectedValue = familySymbol.Id;
				}
			}
			else
			{
				selectedValue = elementId;
			}
			ElementId selectedValue2 = ElementId.InvalidElementId;
			if (((Selector)CbOptMaterials).SelectedValue is ElementId elementId2)
			{
				selectedValue2 = elementId2;
			}
			var itemsSource = (from s in KM2jeslH0tZ
				where s.Category?.Id.bqynAg4Pog4() == -2001320L
				select new
				{
					Id = s.Id,
					MaterialName = s.Name
				}).ToList();
			((ItemsControl)CbDrawBeamSection).ItemsSource = itemsSource;
			((Selector)CbDrawBeamSection).SelectedValuePath = "Id";
			((Selector)CbDrawBeamSection).SelectedValue = selectedValue;
			var itemsSource2 = op9jeH0w5k9.Select((Autodesk.Revit.DB.Material m) => new
			{
				Id = m.Id,
				MaterialName = m.Name
			}).ToList();
			((ItemsControl)CbDrawBeamMaterial).ItemsSource = itemsSource2;
			((Selector)CbDrawBeamMaterial).SelectedValuePath = "Id";
			((Selector)CbDrawBeamMaterial).SelectedValue = selectedValue2;
			((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Visible;
			((TextBlock)TxtStatus).Text = "Nhấp điểm đầu tiên trên canvas để vẽ dầm. Nhấp điểm thứ hai để hoàn tất.";
			xNujU5lXmX8();
			t6XjUVaN6Vx();
		}
		else
		{
			EQnjLJyZplj(null, null);
		}
	}

	private void EQnjLJyZplj(object sender, RoutedEventArgs e)
	{
		ypQjiSDGW5C = EditMode.None;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = "Đã hủy vẽ dầm.";
	}

	private void gKWjLDYWMfx(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.OffsetBeam)
		{
			ypQjiSDGW5C = EditMode.OffsetBeam;
			usDjizxubpO.Clear();
			FGbjiYxQL55 = null;
			((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Visible;
			((TextBlock)TxtStatus).Text = "Di chuột gần một dầm, di chuyển chuột sang một bên để xem trước và click để offset dầm.";
			xNujU5lXmX8();
			t6XjUVaN6Vx();
		}
		else
		{
			fdDjLbu3k81(null, null);
		}
	}

	private void fdDjLbu3k81(object sender, RoutedEventArgs e)
	{
		ypQjiSDGW5C = EditMode.None;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = "Đã hủy offset dầm.";
	}

	private void hZ9jLvVXIPS(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.MoveBeam)
		{
			myHjUuCRhOX();
			ypQjiSDGW5C = EditMode.MoveBeam;
			List<AnalyticalPreviewFrame> list = (from m in ih9jiBYvFUZ.OfType<AnalyticalPreviewFrame>()
				where m.FrameType == "Beam"
				select m).ToList();
			if (list.Count == 0 && tW0jivmNgcQ is AnalyticalPreviewFrame { FrameType: "Beam" } analyticalPreviewFrame)
			{
				list.Add(analyticalPreviewFrame);
			}
			if (list.Count > 0)
			{
				tl5jiutJshG.Clear();
				tl5jiutJshG.AddRange(list);
				foreach (AnalyticalPreviewFrame item in tl5jiutJshG)
				{
					item.IsSelected = true;
				}
				((TextBlock)TxtStatus).Text = $"Đã chọn {tl5jiutJshG.Count} dầm. Click chọn ĐIỂM CƠ SỞ (Base point) trên màn hình.";
			}
			else
			{
				((TextBlock)TxtStatus).Text = "Chế độ di chuyển dầm đã bật. Click chọn dầm cần di chuyển (hoặc giữ Shift/Ctrl để chọn nhiều dầm).";
			}
			xNujU5lXmX8();
			t6XjUVaN6Vx();
		}
		else
		{
			myHjUuCRhOX();
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ di chuyển dầm.";
			t6XjUVaN6Vx();
		}
	}

	private void F3xjLBdp0lp(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.CopyBeam)
		{
			myHjUuCRhOX();
			ypQjiSDGW5C = EditMode.CopyBeam;
			List<AnalyticalPreviewFrame> list = (from m in ih9jiBYvFUZ.OfType<AnalyticalPreviewFrame>()
				where m.FrameType == "Beam"
				select m).ToList();
			if (list.Count == 0 && tW0jivmNgcQ is AnalyticalPreviewFrame { FrameType: "Beam" } analyticalPreviewFrame)
			{
				list.Add(analyticalPreviewFrame);
			}
			if (list.Count <= 0)
			{
				((TextBlock)TxtStatus).Text = "Chế độ sao chép dầm đã bật. Click chọn dầm cần sao chép (hoặc giữ Shift/Ctrl để chọn nhiều dầm).";
			}
			else
			{
				tl5jiutJshG.Clear();
				tl5jiutJshG.AddRange(list);
				foreach (AnalyticalPreviewFrame item in tl5jiutJshG)
				{
					item.IsSelected = true;
				}
				((TextBlock)TxtStatus).Text = $"Đã chọn {tl5jiutJshG.Count} dầm. Click chọn ĐIỂM CƠ SỞ (Base point) trên màn hình.";
			}
			xNujU5lXmX8();
			t6XjUVaN6Vx();
		}
		else
		{
			myHjUuCRhOX();
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ sao chép dầm.";
			t6XjUVaN6Vx();
		}
	}

	private void dK6jLGr95kK(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.DragBeam)
		{
			ypQjiSDGW5C = EditMode.DragBeam;
			((TextBlock)TxtStatus).Text = "Chế độ co kéo dầm dọc trục đã bật. Chọn dầm và kéo thả các điểm tròn vàng ở hai đầu.";
		}
		else
		{
			ypQjiSDGW5C = EditMode.None;
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ co kéo dầm.";
		}
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((UIElement)BorderDrawBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)BorderOffsetBeamConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
		t6XjUVaN6Vx();
	}

	private void rqnjLhPmHT4(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.MovePanel)
		{
			myHjUuCRhOX();
			ypQjiSDGW5C = EditMode.MovePanel;
			AnalyticalPreviewArea analyticalPreviewArea = ih9jiBYvFUZ.OfType<AnalyticalPreviewArea>().LastOrDefault() ?? (tW0jivmNgcQ as AnalyticalPreviewArea) ?? zT6jickwuw6.FirstOrDefault((AnalyticalPreviewArea p) => p.IsSelected);
			if (analyticalPreviewArea != null)
			{
				uXhjiWAuCgW = analyticalPreviewArea;
				analyticalPreviewArea.IsSelected = true;
				((TextBlock)TxtStatus).Text = "Đã chọn sàn (" + analyticalPreviewArea.Name + "). Click chọn ĐIỂM CƠ SỞ (ở góc hoặc trung điểm) để bắt đầu di chuyển.";
			}
			else
			{
				((TextBlock)TxtStatus).Text = "Chế độ di chuyển sàn đã bật. Vui lòng click chọn Sàn cần di chuyển.";
			}
		}
		else
		{
			myHjUuCRhOX();
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ di chuyển sàn.";
		}
		xNujU5lXmX8();
		t6XjUVaN6Vx();
	}

	private void ulXjLwcZ3l0(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.DragPanelEdge)
		{
			myHjUuCRhOX();
			ypQjiSDGW5C = EditMode.DragPanelEdge;
			((TextBlock)TxtStatus).Text = "Chế độ kéo biên sàn đã bật. Vui lòng click chọn Sàn để bắt đầu.";
		}
		else
		{
			myHjUuCRhOX();
			((TextBlock)TxtStatus).Text = "Đã tắt chế độ kéo biên sàn.";
		}
		t6XjUVaN6Vx();
	}

	private void pSTjLQRgiot(object sender, RoutedEventArgs e)
	{
		bJjjLy8WGLA();
		double num = 0.3;
		int num2 = 0;
		for (int i = 0; i < BawjiNh0XS1.Count; i++)
		{
			AnalyticalPreviewFrame analyticalPreviewFrame = BawjiNh0XS1[i];
			for (int j = i + 1; j < BawjiNh0XS1.Count; j++)
			{
				AnalyticalPreviewFrame analyticalPreviewFrame2 = BawjiNh0XS1[j];
				if (!(analyticalPreviewFrame.FrameType == "Column") || !(analyticalPreviewFrame2.FrameType == "Column"))
				{
					double num3 = Distance(analyticalPreviewFrame.X1, analyticalPreviewFrame.Y1, analyticalPreviewFrame.Z1, analyticalPreviewFrame2.X1, analyticalPreviewFrame2.Y1, analyticalPreviewFrame2.Z1);
					if (!(num3 <= 0.001) && num3 <= num && Math.Abs(analyticalPreviewFrame.Z1 - analyticalPreviewFrame2.Z1) < 0.001)
					{
						XYZ xYZ = OQmjL6ChivI(analyticalPreviewFrame, analyticalPreviewFrame2, bool_6: true, bool_7: true);
						analyticalPreviewFrame.X1 = xYZ.X;
						analyticalPreviewFrame.Y1 = xYZ.Y;
						analyticalPreviewFrame.Z1 = xYZ.Z;
						analyticalPreviewFrame2.X1 = xYZ.X;
						analyticalPreviewFrame2.Y1 = xYZ.Y;
						analyticalPreviewFrame2.Z1 = xYZ.Z;
						num2++;
					}
					double num4 = Distance(analyticalPreviewFrame.X1, analyticalPreviewFrame.Y1, analyticalPreviewFrame.Z1, analyticalPreviewFrame2.X2, analyticalPreviewFrame2.Y2, analyticalPreviewFrame2.Z2);
					if (!(num4 <= 0.001) && num4 <= num && Math.Abs(analyticalPreviewFrame.Z1 - analyticalPreviewFrame2.Z2) < 0.001)
					{
						XYZ xYZ2 = OQmjL6ChivI(analyticalPreviewFrame, analyticalPreviewFrame2, bool_6: true, bool_7: false);
						analyticalPreviewFrame.X1 = xYZ2.X;
						analyticalPreviewFrame.Y1 = xYZ2.Y;
						analyticalPreviewFrame.Z1 = xYZ2.Z;
						analyticalPreviewFrame2.X2 = xYZ2.X;
						analyticalPreviewFrame2.Y2 = xYZ2.Y;
						analyticalPreviewFrame2.Z2 = xYZ2.Z;
						num2++;
					}
					double num5 = Distance(analyticalPreviewFrame.X2, analyticalPreviewFrame.Y2, analyticalPreviewFrame.Z2, analyticalPreviewFrame2.X1, analyticalPreviewFrame2.Y1, analyticalPreviewFrame2.Z1);
					if (num5 > 0.001 && num5 <= num && Math.Abs(analyticalPreviewFrame.Z2 - analyticalPreviewFrame2.Z1) < 0.001)
					{
						XYZ xYZ3 = OQmjL6ChivI(analyticalPreviewFrame, analyticalPreviewFrame2, bool_6: false, bool_7: true);
						analyticalPreviewFrame.X2 = xYZ3.X;
						analyticalPreviewFrame.Y2 = xYZ3.Y;
						analyticalPreviewFrame.Z2 = xYZ3.Z;
						analyticalPreviewFrame2.X1 = xYZ3.X;
						analyticalPreviewFrame2.Y1 = xYZ3.Y;
						analyticalPreviewFrame2.Z1 = xYZ3.Z;
						num2++;
					}
					double num6 = Distance(analyticalPreviewFrame.X2, analyticalPreviewFrame.Y2, analyticalPreviewFrame.Z2, analyticalPreviewFrame2.X2, analyticalPreviewFrame2.Y2, analyticalPreviewFrame2.Z2);
					if (num6 > 0.001 && num6 <= num && Math.Abs(analyticalPreviewFrame.Z2 - analyticalPreviewFrame2.Z2) < 0.001)
					{
						XYZ xYZ4 = OQmjL6ChivI(analyticalPreviewFrame, analyticalPreviewFrame2, bool_6: false, bool_7: false);
						analyticalPreviewFrame.X2 = xYZ4.X;
						analyticalPreviewFrame.Y2 = xYZ4.Y;
						analyticalPreviewFrame.Z2 = xYZ4.Z;
						analyticalPreviewFrame2.X2 = xYZ4.X;
						analyticalPreviewFrame2.Y2 = xYZ4.Y;
						analyticalPreviewFrame2.Z2 = xYZ4.Z;
						num2++;
					}
				}
			}
		}
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã gom nối trùng khớp {num2} nút liên kết.";
		MessageBox.Show($"Đã gom nối thành công {num2} nút dầm/cột trùng khớp.", "Hoàn tất");
	}

	private XYZ OQmjL6ChivI(AnalyticalPreviewFrame analyticalPreviewFrame_1, AnalyticalPreviewFrame analyticalPreviewFrame_2, bool bool_6, bool bool_7)
	{
		if (analyticalPreviewFrame_1.FrameType == "Column")
		{
			if (bool_6)
			{
				return new XYZ(analyticalPreviewFrame_1.X1, analyticalPreviewFrame_1.Y1, analyticalPreviewFrame_1.Z1);
			}
			return new XYZ(analyticalPreviewFrame_1.X2, analyticalPreviewFrame_1.Y2, analyticalPreviewFrame_1.Z2);
		}
		if (!(analyticalPreviewFrame_2.FrameType == "Column"))
		{
			double num = ((!bool_6) ? analyticalPreviewFrame_1.X2 : analyticalPreviewFrame_1.X1);
			double num2 = (bool_6 ? analyticalPreviewFrame_1.Y1 : analyticalPreviewFrame_1.Y2);
			double num3 = (bool_6 ? analyticalPreviewFrame_1.Z1 : analyticalPreviewFrame_1.Z2);
			double num4 = ((!bool_7) ? analyticalPreviewFrame_2.X2 : analyticalPreviewFrame_2.X1);
			double num5 = (bool_7 ? analyticalPreviewFrame_2.Y1 : analyticalPreviewFrame_2.Y2);
			return new XYZ(z: (num3 + ((!bool_7) ? analyticalPreviewFrame_2.Z2 : analyticalPreviewFrame_2.Z1)) / 2.0, x: (num + num4) / 2.0, y: (num2 + num5) / 2.0);
		}
		if (bool_7)
		{
			return new XYZ(analyticalPreviewFrame_2.X1, analyticalPreviewFrame_2.Y1, analyticalPreviewFrame_2.Z1);
		}
		return new XYZ(analyticalPreviewFrame_2.X2, analyticalPreviewFrame_2.Y2, analyticalPreviewFrame_2.Z2);
	}

	private void V31jLrIom6G(object sender, RoutedEventArgs e)
	{
		if (ypQjiSDGW5C != EditMode.DrawPanel)
		{
			if (sender is Button placementTarget)
			{
				System.Windows.Controls.ContextMenu contextMenu = new System.Windows.Controls.ContextMenu();
				System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem
				{
					Header = "Vẽ sàn hình chữ nhật (2 góc chéo)"
				};
				menuItem.Click += (object obj, RoutedEventArgs e2) =>
				{
					fb7jLXjhTcG(PanelDrawMode.Rectangle);
				};
				System.Windows.Controls.MenuItem menuItem2 = new System.Windows.Controls.MenuItem
				{
					Header = "Vẽ sàn đa giác (Click từng điểm)"
				};
				menuItem2.Click += (object obj, RoutedEventArgs e2) =>
				{
					fb7jLXjhTcG(PanelDrawMode.Polygon);
				};
				contextMenu.Items.Add(menuItem);
				contextMenu.Items.Add(menuItem2);
				contextMenu.PlacementTarget = placementTarget;
				contextMenu.Placement = PlacementMode.Bottom;
				contextMenu.IsOpen = true;
			}
		}
		else
		{
			Be7jL080r1C(null, null);
		}
	}

	private void fb7jLXjhTcG(PanelDrawMode panelDrawMode_1)
	{
		ypQjiSDGW5C = EditMode.DrawPanel;
		gipjiAk9dmM = panelDrawMode_1;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		ElementId selectedValue = ElementId.InvalidElementId;
		if (((Selector)CbOptMaterials).SelectedValue is ElementId elementId)
		{
			selectedValue = elementId;
		}
		var itemsSource = op9jeH0w5k9.Select((Autodesk.Revit.DB.Material m) => new
		{
			Id = m.Id,
			MaterialName = m.Name
		}).ToList();
		((ItemsControl)CbDrawMaterial).ItemsSource = itemsSource;
		((Selector)CbDrawMaterial).SelectedValuePath = "Id";
		((Selector)CbDrawMaterial).SelectedValue = selectedValue;
		TxtDrawThickness.Text = "150";
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Visible;
		TxtDrawModeTitle.Text = ((panelDrawMode_1 == PanelDrawMode.Rectangle) ? "ĐANG VẼ SÀN CHỮ NHẬT:" : "ĐANG VẼ SÀN ĐA GIÁC:");
		if (panelDrawMode_1 != PanelDrawMode.Rectangle)
		{
			((TextBlock)TxtStatus).Text = "Nhấp các điểm trên canvas để vẽ sàn đa giác. Bấm Enter để khép kín.";
		}
		else
		{
			((TextBlock)TxtStatus).Text = "Nhấp điểm góc thứ nhất để bắt đầu vẽ sàn hình chữ nhật.";
		}
		xNujU5lXmX8();
		t6XjUVaN6Vx();
	}

	private void Be7jL080r1C(object sender, RoutedEventArgs e)
	{
		ypQjiSDGW5C = EditMode.None;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = "Đã hủy vẽ sàn.";
	}

	private void j5YjL2IkWFK(Point point_3)
	{
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			double x = (point_3.X - 40.0 - SEVjeIftBG7) / UJeji6cgZtD + sL0jiGPw6uK;
			double y = jCGjiQGvwOi - (point_3.Y - 40.0 - n9bjeyGxQ3F) / UJeji6cgZtD;
			double z = aS0jiJwxQyR?.Elevation ?? 0.0;
			XYZ xyz_ = new XYZ(x, y, z);
			xyz_ = VRfjC3nAqSK(xyz_);
			if (ypQjiSDGW5C != EditMode.DrawBeam)
			{
				if (ypQjiSDGW5C != EditMode.SplitSlab)
				{
					if (ypQjiSDGW5C != EditMode.DrawPanel || gipjiAk9dmM != PanelDrawMode.Rectangle)
					{
						if (usDjizxubpO.Count >= 3)
						{
							XYZ xYZ = usDjizxubpO[0];
							if (Distance(xyz_.X, xyz_.Y, xyz_.Z, xYZ.X, xYZ.Y, xYZ.Z) * UJeji6cgZtD < 12.0)
							{
								K3PjLIBaX0N();
								return;
							}
						}
						usDjizxubpO.Add(xyz_);
						t6XjUVaN6Vx();
					}
					else if (usDjizxubpO.Count == 0)
					{
						usDjizxubpO.Add(xyz_);
						((TextBlock)TxtStatus).Text = "Nhấp điểm góc thứ hai để hoàn tất sàn hình chữ nhật.";
						t6XjUVaN6Vx();
					}
					else if (usDjizxubpO.Count == 1)
					{
						XYZ xYZ2 = usDjizxubpO[0];
						XYZ xYZ3 = xyz_;
						usDjizxubpO.Clear();
						usDjizxubpO.Add(new XYZ(xYZ2.X, xYZ2.Y, z));
						usDjizxubpO.Add(new XYZ(xYZ3.X, xYZ2.Y, z));
						usDjizxubpO.Add(new XYZ(xYZ3.X, xYZ3.Y, z));
						usDjizxubpO.Add(new XYZ(xYZ2.X, xYZ3.Y, z));
						K3PjLIBaX0N();
					}
				}
				else
				{
					usDjizxubpO.Add(xyz_);
					t6XjUVaN6Vx();
					if (usDjizxubpO.Count == 2)
					{
						N36jLmRBG7g(usDjizxubpO[0], usDjizxubpO[1]);
					}
				}
			}
			else if (usDjizxubpO.Count == 0)
			{
				usDjizxubpO.Add(xyz_);
				((TextBlock)TxtStatus).Text = "Nhấp điểm thứ hai để hoàn tất vẽ dầm.";
				t6XjUVaN6Vx();
			}
			else if (usDjizxubpO.Count == 1)
			{
				CP4jLfODnlf(xyz_);
			}
		}
		else
		{
			MessageBox.Show("Vui lòng chuyển sang Chế Độ Mặt Bằng để thao tác.", "Thông báo");
			ypQjiSDGW5C = EditMode.None;
			xNujU5lXmX8();
		}
	}

	private void CP4jLfODnlf(XYZ xyz_15)
	{
		if (usDjizxubpO.Count == 0)
		{
			return;
		}
		XYZ xYZ;
		double levelElevation;
		ElementId BvIvpMZ5kov;
		string text;
		object obj;
		if (xyz_15 != null && !(xyz_15.DistanceTo(usDjizxubpO[0]) < 0.001))
		{
			bJjjLy8WGLA();
			xYZ = usDjizxubpO[0];
			levelElevation = aS0jiJwxQyR?.Elevation ?? 0.0;
			BvIvpMZ5kov = ElementId.InvalidElementId;
			text = "";
			if (!(((Selector)CbDrawBeamSection).SelectedValue is ElementId elementId))
			{
				goto IL_0068;
			}
			BvIvpMZ5kov = elementId;
			FamilySymbol? familySymbol = KM2jeslH0tZ.FirstOrDefault((FamilySymbol s) => s.Id == BvIvpMZ5kov);
			if (familySymbol == null)
			{
				obj = null;
			}
			else
			{
				obj = familySymbol.Name;
				if (obj != null)
				{
					goto IL_0267;
				}
			}
			obj = "";
			goto IL_0267;
		}
		((TextBlock)TxtStatus).Text = "Hai đầu dầm phải cách nhau ít nhất 1 mm.";
		return;
		IL_0169:
		AnalyticalPreviewFrame analyticalPreviewFrame;
		object obj2;
		analyticalPreviewFrame.LevelName = (string)obj2;
		analyticalPreviewFrame.LevelElevation = levelElevation;
		analyticalPreviewFrame.FrameType = "Beam";
		analyticalPreviewFrame.X1 = xYZ.X;
		analyticalPreviewFrame.Y1 = xYZ.Y;
		analyticalPreviewFrame.Z1 = xYZ.Z;
		analyticalPreviewFrame.X2 = xyz_15.X;
		analyticalPreviewFrame.Y2 = xyz_15.Y;
		analyticalPreviewFrame.Z2 = xyz_15.Z;
		analyticalPreviewFrame.Rotation = 0.0;
		analyticalPreviewFrame.StructuralRole = AnalyticalStructuralRole.StructuralRoleBeam;
		double item;
		analyticalPreviewFrame.Width = item;
		double item2;
		analyticalPreviewFrame.Height = item2;
		string item3;
		analyticalPreviewFrame.SectionShape = item3;
		AnalyticalPreviewFrame item4 = analyticalPreviewFrame;
		BawjiNh0XS1.Add(item4);
		usDjizxubpO.Clear();
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = "Đã tạo dầm mới. Nhấp điểm đầu tiên để tiếp tục vẽ dầm tiếp theo.";
		return;
		IL_00bd:
		(double, double, string) tuple = UZRjUSyj16b(BvIvpMZ5kov, ElementId.InvalidElementId, text);
		item = tuple.Item1;
		item2 = tuple.Item2;
		item3 = tuple.Item3;
		string materialName;
		ElementId msivp9k7I7A;
		analyticalPreviewFrame = new AnalyticalPreviewFrame
		{
			Id = Guid.NewGuid().ToString(),
			PhysicalId = ElementId.InvalidElementId,
			Category = BuiltInCategory.OST_StructuralFraming,
			Name = "Dầm Vẽ Tay",
			SectionTypeId = BvIvpMZ5kov,
			SectionName = text,
			MaterialName = materialName,
			OverrideMaterialId = msivp9k7I7A
		};
		AnalyticalPreviewStory analyticalPreviewStory = aS0jiJwxQyR;
		if (analyticalPreviewStory == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = analyticalPreviewStory.Name;
			if (obj2 != null)
			{
				goto IL_0169;
			}
		}
		obj2 = "Tầng Vẽ";
		goto IL_0169;
		IL_00bc:
		object obj3;
		materialName = (string)obj3;
		goto IL_00bd;
		IL_0068:
		msivp9k7I7A = ElementId.InvalidElementId;
		materialName = "";
		if (((Selector)CbDrawBeamMaterial).SelectedValue is ElementId elementId2)
		{
			msivp9k7I7A = elementId2;
			Autodesk.Revit.DB.Material? material = op9jeH0w5k9.FirstOrDefault((Autodesk.Revit.DB.Material m) => m.Id == msivp9k7I7A);
			if (material != null)
			{
				obj3 = material.Name;
				if (obj3 != null)
				{
					goto IL_00bc;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_00bc;
		}
		goto IL_00bd;
		IL_0267:
		text = (string)obj;
		goto IL_0068;
	}

	private void K3PjLIBaX0N()
	{
		bJjjLy8WGLA();
		double thickness;
		ElementId m1NvpmSRv9M;
		string materialName;
		object obj;
		if (usDjizxubpO.Count >= 3)
		{
			thickness = 0.15;
			if (double.TryParse(TxtDrawThickness.Text, out var result))
			{
				thickness = result / 1000.0;
			}
			m1NvpmSRv9M = ElementId.InvalidElementId;
			materialName = "";
			if (((Selector)CbDrawMaterial).SelectedValue is ElementId elementId)
			{
				m1NvpmSRv9M = elementId;
				Autodesk.Revit.DB.Material? material = op9jeH0w5k9.FirstOrDefault((Autodesk.Revit.DB.Material m) => m.Id == m1NvpmSRv9M);
				if (material != null)
				{
					obj = material.Name;
					if (obj != null)
					{
						goto IL_009e;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_009e;
			}
			goto IL_009f;
		}
		ypQjiSDGW5C = EditMode.None;
		usDjizxubpO.Clear();
		FGbjiYxQL55 = null;
		((UIElement)BorderDrawPanelConfig).Visibility = System.Windows.Visibility.Collapsed;
		xNujU5lXmX8();
		t6XjUVaN6Vx();
		return;
		IL_009e:
		materialName = (string)obj;
		goto IL_009f;
		IL_0105:
		AnalyticalPreviewArea analyticalPreviewArea;
		object obj2;
		analyticalPreviewArea.LevelName = (string)obj2;
		analyticalPreviewArea.LevelElevation = aS0jiJwxQyR?.Elevation ?? 0.0;
		analyticalPreviewArea.Points = new List<XYZ>(usDjizxubpO);
		analyticalPreviewArea.OverrideMaterialId = m1NvpmSRv9M;
		analyticalPreviewArea.MaterialName = materialName;
		AnalyticalPreviewArea item = analyticalPreviewArea;
		zT6jickwuw6.Add(item);
		usDjizxubpO.Clear();
		xisjLo7Jfr5();
		t6XjUVaN6Vx();
		if (gipjiAk9dmM == PanelDrawMode.Rectangle)
		{
			((TextBlock)TxtStatus).Text = "Đã tạo sàn mới. Nhấp điểm góc thứ nhất để tiếp tục vẽ sàn hình chữ nhật.";
		}
		else
		{
			((TextBlock)TxtStatus).Text = "Đã tạo sàn mới. Nhấp các điểm để tiếp tục vẽ sàn đa giác mới (Enter để khép kín).";
		}
		return;
		IL_009f:
		analyticalPreviewArea = new AnalyticalPreviewArea
		{
			Id = Guid.NewGuid().ToString(),
			PhysicalId = ElementId.InvalidElementId,
			Name = "Sàn Vẽ Tay",
			AreaType = "Slab",
			Thickness = thickness,
			StructuralRole = AnalyticalStructuralRole.StructuralRoleFloor
		};
		AnalyticalPreviewStory analyticalPreviewStory = aS0jiJwxQyR;
		if (analyticalPreviewStory == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = analyticalPreviewStory.Name;
			if (obj2 != null)
			{
				goto IL_0105;
			}
		}
		obj2 = "Tầng Vẽ";
		goto IL_0105;
	}

	private void bJjjLy8WGLA()
	{
		VBrWK3vYIdYh9CpnB0gW item = new VBrWK3vYIdYh9CpnB0gW
		{
			Members = BawjiNh0XS1.Select((AnalyticalPreviewFrame m) => new AnalyticalPreviewFrame
			{
				Id = m.Id,
				PhysicalId = m.PhysicalId,
				Category = m.Category,
				Name = m.Name,
				SectionTypeId = m.SectionTypeId,
				SectionName = m.SectionName,
				MaterialName = m.MaterialName,
				OverrideMaterialId = m.OverrideMaterialId,
				IsSelected = m.IsSelected,
				LevelName = m.LevelName,
				LevelElevation = m.LevelElevation,
				FrameType = m.FrameType,
				X1 = m.X1,
				Y1 = m.Y1,
				Z1 = m.Z1,
				X2 = m.X2,
				Y2 = m.Y2,
				Z2 = m.Z2,
				Rotation = m.Rotation,
				StructuralRole = m.StructuralRole,
				Width = m.Width,
				Height = m.Height
			}).ToList(),
			Panels = zT6jickwuw6.Select((AnalyticalPreviewArea p) => new AnalyticalPreviewArea
			{
				Id = p.Id,
				PhysicalId = p.PhysicalId,
				Category = p.Category,
				Name = p.Name,
				Thickness = p.Thickness,
				OverrideMaterialId = p.OverrideMaterialId,
				MaterialName = p.MaterialName,
				IsSelected = p.IsSelected,
				LevelName = p.LevelName,
				LevelElevation = p.LevelElevation,
				AreaType = p.AreaType,
				StructuralRole = p.StructuralRole,
				Points = p.Points.Select((XYZ pt) => new XYZ(pt.X, pt.Y, pt.Z)).ToList()
			}).ToList()
		};
		Jq7jen2cBo2.Push(item);
	}

	private void qEHjLSDQED0()
	{
		if (Jq7jen2cBo2.Count != 0)
		{
			gqwjCIiIZKh();
			VBrWK3vYIdYh9CpnB0gW vBrWK3vYIdYh9CpnB0gW = Jq7jen2cBo2.Pop();
			BawjiNh0XS1.Clear();
			BawjiNh0XS1.AddRange(vBrWK3vYIdYh9CpnB0gW.Members);
			zT6jickwuw6.Clear();
			zT6jickwuw6.AddRange(vBrWK3vYIdYh9CpnB0gW.Panels);
			ih9jiBYvFUZ.Clear();
			tW0jivmNgcQ = null;
			foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
			{
				if (item.IsSelected)
				{
					ih9jiBYvFUZ.Add(item);
					tW0jivmNgcQ = item;
				}
			}
			foreach (AnalyticalPreviewArea item2 in zT6jickwuw6)
			{
				if (item2.IsSelected)
				{
					ih9jiBYvFUZ.Add(item2);
					tW0jivmNgcQ = item2;
				}
			}
			if (tW0jivmNgcQ == null)
			{
				dpPjUaJHG3S();
			}
			else
			{
				iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
			}
			xisjLo7Jfr5();
			t6XjUVaN6Vx();
			((TextBlock)TxtStatus).Text = "Đã Undo thao tác trước đó.";
		}
		else
		{
			MessageBox.Show("Không có thao tác nào để Undo.", "Thông báo");
		}
	}

	private void dcHjLWRuNcx(object sender, RoutedEventArgs e)
	{
		qEHjLSDQED0();
	}

	private void DhgjL8v5PE7(object sender, SelectionChangedEventArgs e)
	{
		if (!(sender is DataGrid { SelectedItem: AnalyticalPreviewElement selectedItem }))
		{
			return;
		}
		foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
		{
			item.IsSelected = false;
		}
		foreach (AnalyticalPreviewArea item2 in zT6jickwuw6)
		{
			item2.IsSelected = false;
		}
		ih9jiBYvFUZ.Clear();
		tW0jivmNgcQ = selectedItem;
		((AnalyticalPreviewElement)tW0jivmNgcQ).IsSelected = true;
		ih9jiBYvFUZ.Add((AnalyticalPreviewElement)tW0jivmNgcQ);
		iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
		t6XjUVaN6Vx();
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Invalid comparison between Unknown and I4
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Invalid comparison between Unknown and I4
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((((UIElement)BorderAlignmentConfig).Visibility == System.Windows.Visibility.Visible && Keyboard.FocusedElement is System.Windows.Controls.TextBox && (int)e.Key != 13) || cdVjCcFfL81(e))
		{
			return;
		}
		if ((int)e.Key != 32 || tW0jivmNgcQ == null)
		{
			if ((int)e.Key != 69 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
			{
				if ((int)e.Key == 13)
				{
					if (((UIElement)BorderAlignmentConfig).Visibility == System.Windows.Visibility.Visible)
					{
						gqwjCIiIZKh();
						t6XjUVaN6Vx();
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.DrawPanel)
					{
						Be7jL080r1C(null, null);
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.SplitSlab)
					{
						ypQjiSDGW5C = EditMode.None;
						usDjizxubpO.Clear();
						FGbjiYxQL55 = null;
						xNujU5lXmX8();
						t6XjUVaN6Vx();
						((TextBlock)TxtStatus).Text = "Đã hủy chia sàn.";
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.DrawBeam)
					{
						EQnjLJyZplj(null, null);
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.OffsetBeam)
					{
						fdDjLbu3k81(null, null);
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.MovePanel)
					{
						myHjUuCRhOX();
						((TextBlock)TxtStatus).Text = "Đã hủy di chuyển sàn.";
						t6XjUVaN6Vx();
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.DragPanelEdge)
					{
						myHjUuCRhOX();
						((TextBlock)TxtStatus).Text = "Đã hủy kéo biên sàn.";
						t6XjUVaN6Vx();
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.MoveBeam)
					{
						myHjUuCRhOX();
						((TextBlock)TxtStatus).Text = "Đã hủy di chuyển dầm.";
						t6XjUVaN6Vx();
						e.Handled = true;
						return;
					}
					if (ypQjiSDGW5C == EditMode.CopyBeam)
					{
						myHjUuCRhOX();
						((TextBlock)TxtStatus).Text = "Đã kết thúc sao chép dầm.";
						t6XjUVaN6Vx();
						e.Handled = true;
						return;
					}
				}
				if (ypQjiSDGW5C != EditMode.DrawPanel || (int)e.Key != 6)
				{
					if (ypQjiSDGW5C != EditMode.SplitSlab || usDjizxubpO.Count < 2)
					{
						if (ypQjiSDGW5C == EditMode.CopyBeam && (int)e.Key == 6)
						{
							myHjUuCRhOX();
							((TextBlock)TxtStatus).Text = "Đã hoàn tất sao chép dầm.";
							t6XjUVaN6Vx();
							e.Handled = true;
						}
					}
					else
					{
						N36jLmRBG7g(usDjizxubpO[0], usDjizxubpO[1]);
						e.Handled = true;
					}
				}
				else
				{
					K3PjLIBaX0N();
					e.Handled = true;
				}
			}
			else
			{
				qEHjLSDQED0();
				e.Handled = true;
			}
		}
		else
		{
			WiTjUE7YcmJ(null, null);
			e.Handled = true;
		}
	}

	private void CVGjL5S7Yc6(object sender, RoutedEventArgs e)
	{
		if (JIcjLqmDucX())
		{
			FLnjiP9GrgN.Request = AnalyticalPreviewRequestId.SaveToRevit;
			xcwjiRn5Ryo.Raise();
		}
	}

	public void PVTjLutnNIq()
	{
		try
		{
			((TextBlock)TxtStatus).Text = "Đang lưu sơ đồ tính vào Revit...";
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			List<(ElementId, CurveLoop)> list = new List<(ElementId, CurveLoop)>();
			List<(ElementId, ElementId)> list2 = new List<(ElementId, ElementId)>();
			using (Transaction transaction = new Transaction(Hr3jijBlUOj, "Dựng Sơ Đồ Tính Đã Chỉnh Sửa"))
			{
				transaction.Start();
				AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(Hr3jijBlUOj);
				if (UQwjiZRUoZy.DeleteExisting)
				{
					foreach (ElementId item in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(AnalyticalElement)).WhereElementIsNotElementType().ToElementIds())
					{
						if (item != ElementId.InvalidElementId)
						{
							try
							{
								Hr3jijBlUOj.Delete(item);
							}
							catch
							{
							}
						}
					}
					foreach (ElementId item2 in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(BoundaryConditions)).WhereElementIsNotElementType().ToElementIds())
					{
						if (item2 != ElementId.InvalidElementId)
						{
							try
							{
								Hr3jijBlUOj.Delete(item2);
							}
							catch
							{
							}
						}
					}
				}
				foreach (AnalyticalPreviewFrame item3 in BawjiNh0XS1)
				{
					if (item3.FrameType == "Pile")
					{
						continue;
					}
					try
					{
						XYZ xYZ = new XYZ(item3.X1 / 0.3048, item3.Y1 / 0.3048, item3.Z1 / 0.3048);
						XYZ xYZ2 = new XYZ(item3.X2 / 0.3048, item3.Y2 / 0.3048, item3.Z2 / 0.3048);
						if (!(xYZ.DistanceTo(xYZ2) >= 0.01))
						{
							continue;
						}
						Curve curve = Autodesk.Revit.DB.Line.CreateBound(xYZ, xYZ2);
						AnalyticalMember analyticalMember = AnalyticalMember.Create(Hr3jijBlUOj, curve);
						if (analyticalMember == null)
						{
							continue;
						}
						if (item3.PhysicalId != ElementId.InvalidElementId)
						{
							Element element = Hr3jijBlUOj.GetElement(item3.PhysicalId);
							if (element != null && element.LevelId != ElementId.InvalidElementId)
							{
								EeHjCCnBmZh(analyticalMember, element.LevelId);
							}
						}
						analyticalMember.StructuralRole = item3.StructuralRole;
						if (item3.SectionTypeId != ElementId.InvalidElementId)
						{
							try
							{
								analyticalMember.SectionTypeId = item3.SectionTypeId;
							}
							catch
							{
							}
						}
						try
						{
							analyticalMember.CrossSectionRotation = item3.Rotation * Math.PI / 180.0;
						}
						catch
						{
						}
						ElementId elementId = ((!(UQwjiZRUoZy.OverrideMaterialId != null) || !(UQwjiZRUoZy.OverrideMaterialId != ElementId.InvalidElementId)) ? item3.OverrideMaterialId : UQwjiZRUoZy.OverrideMaterialId);
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							((Element)analyticalMember).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM)?.Set(elementId);
						}
						if (UQwjiZRUoZy.AssociatePhysical && item3.PhysicalId != ElementId.InvalidElementId)
						{
							list2.Add((analyticalMember.Id, item3.PhysicalId));
						}
						num++;
					}
					catch (Exception ex)
					{
						num4++;
						Trace.WriteLine("[SaveRevit] Member error: " + ex.Message);
					}
				}
				foreach (AnalyticalPreviewArea item4 in zT6jickwuw6)
				{
					try
					{
						if (item4.Points.Count < 3)
						{
							continue;
						}
						CurveLoop curveLoop = new CurveLoop();
						for (int i = 0; i < item4.Points.Count; i++)
						{
							XYZ xYZ3 = new XYZ(item4.Points[i].X / 0.3048, item4.Points[i].Y / 0.3048, item4.Points[i].Z / 0.3048);
							XYZ xYZ4 = new XYZ(item4.Points[(i + 1) % item4.Points.Count].X / 0.3048, item4.Points[(i + 1) % item4.Points.Count].Y / 0.3048, item4.Points[(i + 1) % item4.Points.Count].Z / 0.3048);
							if (!(xYZ3.DistanceTo(xYZ4) <= 0.001))
							{
								curveLoop.Append(Autodesk.Revit.DB.Line.CreateBound(xYZ3, xYZ4));
							}
						}
						if (curveLoop.IsOpen())
						{
							continue;
						}
						AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(Hr3jijBlUOj, curveLoop);
						if (analyticalPanel == null)
						{
							continue;
						}
						list.Add((analyticalPanel.Id, curveLoop));
						if (item4.PhysicalId != ElementId.InvalidElementId)
						{
							Element element2 = Hr3jijBlUOj.GetElement(item4.PhysicalId);
							if (element2 != null && element2.LevelId != ElementId.InvalidElementId)
							{
								EeHjCCnBmZh(analyticalPanel, element2.LevelId);
							}
						}
						analyticalPanel.StructuralRole = item4.StructuralRole;
						try
						{
							analyticalPanel.Thickness = item4.Thickness / 0.3048;
						}
						catch
						{
						}
						ElementId elementId2 = ((UQwjiZRUoZy.OverrideMaterialId != null && UQwjiZRUoZy.OverrideMaterialId != ElementId.InvalidElementId) ? UQwjiZRUoZy.OverrideMaterialId : item4.OverrideMaterialId);
						if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
						{
							((Element)analyticalPanel).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM)?.Set(elementId2);
						}
						if (UQwjiZRUoZy.AssociatePhysical && item4.PhysicalId != ElementId.InvalidElementId)
						{
							list2.Add((analyticalPanel.Id, item4.PhysicalId));
						}
						num2++;
					}
					catch (Exception ex2)
					{
						num4++;
						Trace.WriteLine("[SaveRevit] Panel error: " + ex2.Message);
					}
				}
				if (UQwjiZRUoZy.AssociatePhysical && list2.Any())
				{
					foreach (IGrouping<ElementId, (ElementId, ElementId)> item5 in list2.GroupBy(((ElementId AnalyticalId, ElementId PhysicalId) x) => x.PhysicalId).Where((IGrouping<ElementId, (ElementId AnalyticalId, ElementId PhysicalId)> g) => g.Key != ElementId.InvalidElementId))
					{
						try
						{
							HashSet<ElementId> analyticalElementIds = new HashSet<ElementId>(item5.Select(((ElementId AnalyticalId, ElementId PhysicalId) x) => x.AnalyticalId));
							HashSet<ElementId> physicalElementIds = new HashSet<ElementId> { item5.Key };
							analyticalToPhysicalAssociationManager.AddAssociation(analyticalElementIds, physicalElementIds);
						}
						catch (Exception ex3)
						{
							Trace.WriteLine($"[SaveRevit] Bulk association failed for physical {item5.Key}: {ex3.Message}");
						}
					}
				}
				foreach (AnalyticalPreviewFrame item6 in BawjiNh0XS1)
				{
					if (item6.FrameType != "Pile")
					{
						continue;
					}
					try
					{
						XYZ xYZ5 = new XYZ(item6.X1 / 0.3048, item6.Y1 / 0.3048, item6.Z1 / 0.3048);
						ElementId elementId3 = ElementId.InvalidElementId;
						foreach (var item7 in list)
						{
							if (RqtjCexTntP(xYZ5, item7.Item2))
							{
								(elementId3, _) = item7;
								break;
							}
						}
						if (elementId3 == ElementId.InvalidElementId)
						{
							double num5 = double.MaxValue;
							foreach (var item8 in list)
							{
								double num6 = JlVjClwDbfE(xYZ5, item8.Item2);
								if (num6 < num5)
								{
									num5 = num6;
									(elementId3, _) = item8;
								}
							}
							if (num5 > 5.0)
							{
								elementId3 = ElementId.InvalidElementId;
							}
						}
						if (elementId3 == ElementId.InvalidElementId)
						{
							continue;
						}
						double z_TranslationSpringModulus = 762000.0;
						BoundaryConditions boundaryConditions = null;
						if (Hr3jijBlUOj.GetElement(elementId3) is AnalyticalPanel analyticalPanel2)
						{
							Autodesk.Revit.DB.Reference reference = null;
							XYZ xYZ6 = null;
							CurveLoop outerContour = analyticalPanel2.GetOuterContour();
							if (outerContour != null)
							{
								foreach (Curve item9 in outerContour)
								{
									try
									{
										AnalyticalModelSelector selector = new AnalyticalModelSelector(item9, AnalyticalCurveSelector.StartPoint);
										reference = analyticalPanel2.GetReference(selector);
										if (reference == null)
										{
											continue;
										}
										xYZ6 = item9.GetEndPoint(0);
										break;
									}
									catch
									{
									}
								}
							}
							if (reference != null)
							{
								boundaryConditions = Hr3jijBlUOj.Create.NewPointBoundaryConditions(reference, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Spring, z_TranslationSpringModulus, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0, TranslationRotationValue.Release, 0.0);
								if (boundaryConditions != null && xYZ6 != null)
								{
									XYZ xYZ7 = xYZ5 - xYZ6;
									if (xYZ7.GetLength() > 0.001)
									{
										ElementTransformUtils.MoveElement(Hr3jijBlUOj, boundaryConditions.Id, xYZ7);
									}
								}
							}
						}
						if (boundaryConditions == null)
						{
							continue;
						}
						num3++;
						if (UQwjiZRUoZy.AssociatePhysical && item6.PhysicalId != ElementId.InvalidElementId)
						{
							try
							{
								analyticalToPhysicalAssociationManager.AddAssociation(boundaryConditions.Id, item6.PhysicalId);
							}
							catch
							{
							}
						}
					}
					catch (Exception ex4)
					{
						num4++;
						Trace.WriteLine("[SaveRevit] Pile error: " + ex4.Message);
					}
				}
				transaction.Commit();
			}
			MessageBox.Show($"Hoàn thành đồng bộ sơ đồ tính vào Revit!\n• Đã tạo {num} Analytical Members.\n• Đã tạo {num2} Analytical Panels.\n• Đã tạo {num3} Point Boundary Conditions.\n• Gặp {num4} lỗi trong quá trình dựng mô hình.", "Đồng bộ thành công");
			((TextBlock)TxtStatus).Text = "Đã đồng bộ sơ đồ tính vào Revit.";
		}
		catch (Exception ex5)
		{
			MessageBox.Show("Có lỗi xảy ra khi lưu vào Revit: " + ex5.Message, "Lỗi");
			((TextBlock)TxtStatus).Text = "Lỗi khi lưu vào Revit.";
		}
	}

	private void AQNjL134TDy(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void LxojL7vwPfj(object sender, RoutedEventArgs e)
	{
		try
		{
			if (JIcjLqmDucX())
			{
				TuYjLKqiRLT();
				FLnjiP9GrgN.Request = AnalyticalPreviewRequestId.DryRunRecalculate;
				xcwjiRn5Ryo.Raise();
			}
		}
		catch (Exception ex)
		{
			((TextBlock)TxtStatus).Text = "Loi tinh toan lai: " + ex.Message;
			MessageBox.Show("Loi tinh toan lai: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void BKTjLOEsimQ()
	{
		if (double.TryParse(TxtOptColGrid.Text, out var result))
		{
			UQwjiZRUoZy.ColumnGridTolerance = result / 304.8;
		}
		if (double.TryParse(TxtOptBeamGrid.Text, out var result2))
		{
			UQwjiZRUoZy.BeamGridTolerance = result2 / 304.8;
		}
		if (double.TryParse(TxtOptBeamLevel.Text, out var result3))
		{
			UQwjiZRUoZy.BeamLevelTolerance = result3 / 304.8;
		}
		if (double.TryParse(TxtOptBeamCol.Text, out var result4))
		{
			UQwjiZRUoZy.BeamColumnTolerance = result4 / 304.8;
		}
		if (double.TryParse(TxtOptBeamBeam.Text, out var result5))
		{
			UQwjiZRUoZy.BeamBeamTolerance = result5 / 304.8;
		}
		if (double.TryParse(TxtOptFloorBeam.Text, out var result6))
		{
			UQwjiZRUoZy.FloorBeamTolerance = result6 / 304.8;
		}
		if (double.TryParse(TxtOptFloorLevel.Text, out var result7))
		{
			UQwjiZRUoZy.FloorLevelTolerance = result7 / 304.8;
		}
		if (double.TryParse(TxtOptColLevel.Text, out var result8))
		{
			UQwjiZRUoZy.ColumnLevelTolerance = result8 / 304.8;
		}
		if (double.TryParse(TxtOptWallGrid.Text, out var result9))
		{
			UQwjiZRUoZy.WallGridTolerance = result9 / 304.8;
		}
		if (double.TryParse(TxtOptWallLevel.Text, out var result10))
		{
			UQwjiZRUoZy.WallLevelTolerance = result10 / 304.8;
		}
		if (double.TryParse(TxtOptBeamExtend.Text, out var result11))
		{
			UQwjiZRUoZy.BeamExtendTolerance = result11 / 304.8;
		}
		if (double.TryParse(TxtOptBeamTrim.Text, out var result12))
		{
			UQwjiZRUoZy.BeamTrimTolerance = result12 / 304.8;
		}
	}

	private bool JIcjLqmDucX()
	{
		UQwjiZRUoZy.PreserveElevation = ((System.Windows.Controls.Primitives.ToggleButton)ChkPreserveElevation).IsChecked == true;
		UQwjiZRUoZy.IncludeColumns = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptColumns).IsChecked == true;
		UQwjiZRUoZy.IncludeWalls = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptWalls).IsChecked == true;
		UQwjiZRUoZy.IncludeBeams = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptBeams).IsChecked == true;
		UQwjiZRUoZy.IncludeFloors = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptFloors).IsChecked == true;
		UQwjiZRUoZy.IncludeFoundations = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptFoundations).IsChecked == true;
		UQwjiZRUoZy.IncludePiles = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked == true;
		UQwjiZRUoZy.AllowedTypeIds = new HashSet<ElementId>();
		if (wVWjeU4siMh != null)
		{
			foreach (ElementTypeFilterItem item in wVWjeU4siMh)
			{
				if (item.IsSelected)
				{
					UQwjiZRUoZy.AllowedTypeIds.Add(item.TypeId);
				}
			}
		}
		UQwjiZRUoZy.DeleteExisting = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptDeleteExisting).IsChecked == true;
		UQwjiZRUoZy.AssociatePhysical = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptAssociatePhysical).IsChecked == true;
		UQwjiZRUoZy.OnlyMissing = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptOnlyMissing).IsChecked == true;
		if (((Selector)CbOptMaterials).SelectedValue != null)
		{
			UQwjiZRUoZy.OverrideMaterialId = (ElementId)((Selector)CbOptMaterials).SelectedValue;
		}
		else
		{
			UQwjiZRUoZy.OverrideMaterialId = ElementId.InvalidElementId;
		}
		if (int.TryParse(TxtOptCurvedSegments.Text, out var result))
		{
			UQwjiZRUoZy.CurvedBeamSegments = result;
		}
		if (double.TryParse(TxtOptColGrid.Text, out var result2))
		{
			UQwjiZRUoZy.ColumnGridTolerance = result2 / 304.8;
		}
		if (double.TryParse(TxtOptBeamGrid.Text, out var result3))
		{
			UQwjiZRUoZy.BeamGridTolerance = result3 / 304.8;
		}
		if (double.TryParse(TxtOptBeamLevel.Text, out var result4))
		{
			UQwjiZRUoZy.BeamLevelTolerance = result4 / 304.8;
		}
		if (double.TryParse(TxtOptBeamCol.Text, out var result5))
		{
			UQwjiZRUoZy.BeamColumnTolerance = result5 / 304.8;
		}
		if (double.TryParse(TxtOptBeamBeam.Text, out var result6))
		{
			UQwjiZRUoZy.BeamBeamTolerance = result6 / 304.8;
		}
		if (double.TryParse(TxtOptFloorBeam.Text, out var result7))
		{
			UQwjiZRUoZy.FloorBeamTolerance = result7 / 304.8;
		}
		if (double.TryParse(TxtOptFloorLevel.Text, out var result8))
		{
			UQwjiZRUoZy.FloorLevelTolerance = result8 / 304.8;
		}
		if (double.TryParse(TxtOptColLevel.Text, out var result9))
		{
			UQwjiZRUoZy.ColumnLevelTolerance = result9 / 304.8;
		}
		if (double.TryParse(TxtOptWallGrid.Text, out var result10))
		{
			UQwjiZRUoZy.WallGridTolerance = result10 / 304.8;
		}
		if (double.TryParse(TxtOptWallLevel.Text, out var result11))
		{
			UQwjiZRUoZy.WallLevelTolerance = result11 / 304.8;
		}
		UQwjiZRUoZy.ProcessBeamIntersections = ((System.Windows.Controls.Primitives.ToggleButton)ChkOptProcessIntersections).IsChecked == true;
		if (double.TryParse(TxtOptBeamExtend.Text, out var result12))
		{
			UQwjiZRUoZy.BeamExtendTolerance = result12 / 304.8;
		}
		if (double.TryParse(TxtOptBeamTrim.Text, out var result13))
		{
			UQwjiZRUoZy.BeamTrimTolerance = result13 / 304.8;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)RadioEntireModel).IsChecked == true)
		{
			UQwjiZRUoZy.ScopeMode = ScopeMode.EntireModel;
			UQwjiZRUoZy.SelectedLevelIds = null;
			UQwjiZRUoZy.PickedElementIds = null;
		}
		else if (((System.Windows.Controls.Primitives.ToggleButton)RadioByLevel).IsChecked == true)
		{
			UQwjiZRUoZy.ScopeMode = ScopeMode.ByLevel;
			UQwjiZRUoZy.SelectedLevelIds = (from l in xGMjeLE41cw
				where l.IsSelected
				select l.LevelId).ToList();
			UQwjiZRUoZy.PickedElementIds = null;
			if (UQwjiZRUoZy.SelectedLevelIds.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn ít nhất một tầng để tính toán.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return false;
			}
		}
		else if (((System.Windows.Controls.Primitives.ToggleButton)RadioPickOnModel).IsChecked == true)
		{
			UQwjiZRUoZy.ScopeMode = ScopeMode.PickOnModel;
			UQwjiZRUoZy.SelectedLevelIds = null;
			if (UQwjiZRUoZy.PickedElementIds == null || UQwjiZRUoZy.PickedElementIds.Count == 0)
			{
				MessageBox.Show("Vui lòng click nút 'Quét Cấu Kiện...' ở tab Thiết Lập để quét chọn cấu kiện trên mô hình Revit trước khi áp dụng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return false;
			}
		}
		return true;
	}

	private string YusjLgkXNMg()
	{
		string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return System.IO.Path.Combine(text, "AnalyticalSettings.json");
	}

	private void NKSjLagPfbY()
	{
		try
		{
			string path = YusjLgkXNMg();
			if (File.Exists(path))
			{
				AnalyticalModelSettings analyticalModelSettings = JsonConvert.DeserializeObject<AnalyticalModelSettings>(File.ReadAllText(path, Encoding.UTF8));
				if (analyticalModelSettings != null)
				{
					UQwjiZRUoZy.IncludeColumns = analyticalModelSettings.IncludeColumns;
					UQwjiZRUoZy.IncludeWalls = analyticalModelSettings.IncludeWalls;
					UQwjiZRUoZy.IncludeBeams = analyticalModelSettings.IncludeBeams;
					UQwjiZRUoZy.IncludeFloors = analyticalModelSettings.IncludeFloors;
					UQwjiZRUoZy.IncludeFoundations = analyticalModelSettings.IncludeFoundations;
					UQwjiZRUoZy.IncludePiles = analyticalModelSettings.IncludePiles;
					UQwjiZRUoZy.ScopeMode = analyticalModelSettings.ScopeMode;
					UQwjiZRUoZy.DeleteExisting = analyticalModelSettings.DeleteExisting;
					UQwjiZRUoZy.AssociatePhysical = analyticalModelSettings.AssociatePhysical;
					UQwjiZRUoZy.OnlyMissing = analyticalModelSettings.OnlyMissing;
					UQwjiZRUoZy.ColumnGridTolerance = ((analyticalModelSettings.ColumnGridTolerance >= 15.0) ? (analyticalModelSettings.ColumnGridTolerance / 304.8) : analyticalModelSettings.ColumnGridTolerance);
					UQwjiZRUoZy.BeamColumnTolerance = ((analyticalModelSettings.BeamColumnTolerance >= 15.0) ? (analyticalModelSettings.BeamColumnTolerance / 304.8) : analyticalModelSettings.BeamColumnTolerance);
					UQwjiZRUoZy.FloorBeamTolerance = ((analyticalModelSettings.FloorBeamTolerance >= 15.0) ? (analyticalModelSettings.FloorBeamTolerance / 304.8) : analyticalModelSettings.FloorBeamTolerance);
					UQwjiZRUoZy.PreserveElevation = analyticalModelSettings.PreserveElevation;
					UQwjiZRUoZy.FloorLevelTolerance = ((analyticalModelSettings.FloorLevelTolerance >= 15.0) ? (analyticalModelSettings.FloorLevelTolerance / 304.8) : analyticalModelSettings.FloorLevelTolerance);
					UQwjiZRUoZy.ColumnLevelTolerance = ((analyticalModelSettings.ColumnLevelTolerance >= 15.0) ? (analyticalModelSettings.ColumnLevelTolerance / 304.8) : analyticalModelSettings.ColumnLevelTolerance);
					UQwjiZRUoZy.BeamLevelTolerance = ((analyticalModelSettings.BeamLevelTolerance >= 15.0) ? (analyticalModelSettings.BeamLevelTolerance / 304.8) : analyticalModelSettings.BeamLevelTolerance);
					UQwjiZRUoZy.BeamGridTolerance = ((analyticalModelSettings.BeamGridTolerance >= 15.0) ? (analyticalModelSettings.BeamGridTolerance / 304.8) : analyticalModelSettings.BeamGridTolerance);
					UQwjiZRUoZy.BeamBeamTolerance = ((analyticalModelSettings.BeamBeamTolerance >= 15.0) ? (analyticalModelSettings.BeamBeamTolerance / 304.8) : analyticalModelSettings.BeamBeamTolerance);
					UQwjiZRUoZy.FloorGridTolerance = ((analyticalModelSettings.FloorGridTolerance >= 15.0) ? (analyticalModelSettings.FloorGridTolerance / 304.8) : analyticalModelSettings.FloorGridTolerance);
					UQwjiZRUoZy.FloorFloorTolerance = ((analyticalModelSettings.FloorFloorTolerance >= 15.0) ? (analyticalModelSettings.FloorFloorTolerance / 304.8) : analyticalModelSettings.FloorFloorTolerance);
					UQwjiZRUoZy.FoundationGridTolerance = ((analyticalModelSettings.FoundationGridTolerance >= 15.0) ? (analyticalModelSettings.FoundationGridTolerance / 304.8) : analyticalModelSettings.FoundationGridTolerance);
					UQwjiZRUoZy.FoundationLevelTolerance = ((analyticalModelSettings.FoundationLevelTolerance >= 15.0) ? (analyticalModelSettings.FoundationLevelTolerance / 304.8) : analyticalModelSettings.FoundationLevelTolerance);
					UQwjiZRUoZy.WallGridTolerance = ((analyticalModelSettings.WallGridTolerance >= 15.0) ? (analyticalModelSettings.WallGridTolerance / 304.8) : analyticalModelSettings.WallGridTolerance);
					UQwjiZRUoZy.WallLevelTolerance = ((analyticalModelSettings.WallLevelTolerance >= 15.0) ? (analyticalModelSettings.WallLevelTolerance / 304.8) : analyticalModelSettings.WallLevelTolerance);
					UQwjiZRUoZy.ProcessBeamIntersections = analyticalModelSettings.ProcessBeamIntersections;
					UQwjiZRUoZy.BeamExtendTolerance = ((analyticalModelSettings.BeamExtendTolerance >= 15.0) ? (analyticalModelSettings.BeamExtendTolerance / 304.8) : analyticalModelSettings.BeamExtendTolerance);
					UQwjiZRUoZy.BeamTrimTolerance = ((analyticalModelSettings.BeamTrimTolerance >= 15.0) ? (analyticalModelSettings.BeamTrimTolerance / 304.8) : analyticalModelSettings.BeamTrimTolerance);
					UQwjiZRUoZy.CurvedBeamSegments = analyticalModelSettings.CurvedBeamSegments;
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[Settings] Load error: " + ex.Message);
		}
		UQwjiZRUoZy.IncludeColumns = true;
		UQwjiZRUoZy.IncludeWalls = true;
		UQwjiZRUoZy.IncludeBeams = true;
		UQwjiZRUoZy.IncludeFloors = true;
		UQwjiZRUoZy.IncludeFoundations = true;
		UQwjiZRUoZy.IncludePiles = false;
		UQwjiZRUoZy.ScopeMode = ScopeMode.EntireModel;
		UQwjiZRUoZy.DeleteExisting = true;
		UQwjiZRUoZy.AssociatePhysical = true;
		UQwjiZRUoZy.OnlyMissing = false;
		UQwjiZRUoZy.ColumnGridTolerance = 1.6404199475065617;
		UQwjiZRUoZy.ColumnLevelTolerance = 1.6404199475065617;
		UQwjiZRUoZy.BeamGridTolerance = 0.9842519685039369;
		UQwjiZRUoZy.BeamLevelTolerance = 1.6404199475065617;
		UQwjiZRUoZy.BeamColumnTolerance = 1.6404199475065617;
		UQwjiZRUoZy.BeamBeamTolerance = 0.9842519685039369;
		UQwjiZRUoZy.FloorLevelTolerance = 1.6404199475065617;
		UQwjiZRUoZy.FloorBeamTolerance = 0.9842519685039369;
		UQwjiZRUoZy.FloorGridTolerance = 250.0 / 381.0;
		UQwjiZRUoZy.FloorFloorTolerance = 250.0 / 381.0;
		UQwjiZRUoZy.FoundationGridTolerance = 250.0 / 381.0;
		UQwjiZRUoZy.FoundationLevelTolerance = 1.6404199475065617;
		UQwjiZRUoZy.WallGridTolerance = 250.0 / 381.0;
		UQwjiZRUoZy.WallLevelTolerance = 1.6404199475065617;
		UQwjiZRUoZy.ProcessBeamIntersections = true;
		UQwjiZRUoZy.BeamExtendTolerance = 1.9685039370078738;
		UQwjiZRUoZy.BeamTrimTolerance = 1.9685039370078738;
		UQwjiZRUoZy.CurvedBeamSegments = 8;
	}

	private void TuYjLKqiRLT()
	{
		try
		{
			AnalyticalModelSettings value = new AnalyticalModelSettings
			{
				IncludeColumns = UQwjiZRUoZy.IncludeColumns,
				IncludeWalls = UQwjiZRUoZy.IncludeWalls,
				IncludeBeams = UQwjiZRUoZy.IncludeBeams,
				IncludeFloors = UQwjiZRUoZy.IncludeFloors,
				IncludeFoundations = UQwjiZRUoZy.IncludeFoundations,
				IncludePiles = UQwjiZRUoZy.IncludePiles,
				ScopeMode = UQwjiZRUoZy.ScopeMode,
				DeleteExisting = UQwjiZRUoZy.DeleteExisting,
				AssociatePhysical = UQwjiZRUoZy.AssociatePhysical,
				OnlyMissing = UQwjiZRUoZy.OnlyMissing,
				ColumnGridTolerance = UQwjiZRUoZy.ColumnGridTolerance * 304.8,
				BeamColumnTolerance = UQwjiZRUoZy.BeamColumnTolerance * 304.8,
				FloorBeamTolerance = UQwjiZRUoZy.FloorBeamTolerance * 304.8,
				PreserveElevation = UQwjiZRUoZy.PreserveElevation,
				FloorLevelTolerance = UQwjiZRUoZy.FloorLevelTolerance * 304.8,
				ColumnLevelTolerance = UQwjiZRUoZy.ColumnLevelTolerance * 304.8,
				BeamLevelTolerance = UQwjiZRUoZy.BeamLevelTolerance * 304.8,
				BeamGridTolerance = UQwjiZRUoZy.BeamGridTolerance * 304.8,
				BeamBeamTolerance = UQwjiZRUoZy.BeamBeamTolerance * 304.8,
				FloorGridTolerance = UQwjiZRUoZy.FloorGridTolerance * 304.8,
				FloorFloorTolerance = UQwjiZRUoZy.FloorFloorTolerance * 304.8,
				FoundationGridTolerance = UQwjiZRUoZy.FoundationGridTolerance * 304.8,
				FoundationLevelTolerance = UQwjiZRUoZy.FoundationLevelTolerance * 304.8,
				WallGridTolerance = UQwjiZRUoZy.WallGridTolerance * 304.8,
				WallLevelTolerance = UQwjiZRUoZy.WallLevelTolerance * 304.8,
				ProcessBeamIntersections = UQwjiZRUoZy.ProcessBeamIntersections,
				BeamExtendTolerance = UQwjiZRUoZy.BeamExtendTolerance * 304.8,
				BeamTrimTolerance = UQwjiZRUoZy.BeamTrimTolerance * 304.8,
				CurvedBeamSegments = UQwjiZRUoZy.CurvedBeamSegments
			};
			string path = YusjLgkXNMg();
			string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[Settings] Save error: " + ex.Message);
		}
	}

	private void htWjLEeRQf2(object sender, RoutedEventArgs e)
	{
		if (!IsLoaded)
		{
			return;
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)RadioEntireModel).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)RadioByLevel).IsChecked == true)
			{
				((UIElement)BorderLevelList).Visibility = System.Windows.Visibility.Visible;
				((UIElement)BtnPickElements).Visibility = System.Windows.Visibility.Collapsed;
			}
			else if (((System.Windows.Controls.Primitives.ToggleButton)RadioPickOnModel).IsChecked == true)
			{
				((UIElement)BorderLevelList).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)BtnPickElements).Visibility = System.Windows.Visibility.Visible;
			}
		}
		else
		{
			((UIElement)BorderLevelList).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)BtnPickElements).Visibility = System.Windows.Visibility.Collapsed;
		}
	}

	private void Cu7jL4unoZ9(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded && e.OriginalSource == LeftTabControl && (((Selector)LeftTabControl).SelectedIndex == 2 || ((Selector)LeftTabControl).SelectedIndex == 3))
		{
			xisjLo7Jfr5();
		}
	}

	private void xisjLo7Jfr5()
	{
		K7qjCxnIU6j();
		try
		{
			if (BawjiNh0XS1 == null)
			{
				return;
			}
			((ItemsControl)GridColumns).ItemsSource = null;
			((ItemsControl)GridColumns).ItemsSource = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Column").ToList();
			((ItemsControl)GridBeams).ItemsSource = null;
			((ItemsControl)GridBeams).ItemsSource = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam").ToList();
			if (zT6jickwuw6 != null)
			{
				((ItemsControl)GridSlabs).ItemsSource = null;
				((ItemsControl)GridSlabs).ItemsSource = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Slab").ToList();
				((ItemsControl)GridWalls).ItemsSource = null;
				((ItemsControl)GridWalls).ItemsSource = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Wall").ToList();
				((ItemsControl)GridFoundations).ItemsSource = null;
				((ItemsControl)GridFoundations).ItemsSource = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Foundation").ToList();
			}
			else
			{
				((ItemsControl)GridSlabs).ItemsSource = null;
				((ItemsControl)GridWalls).ItemsSource = null;
				((ItemsControl)GridFoundations).ItemsSource = null;
			}
			((ItemsControl)GridPiles).ItemsSource = null;
			((ItemsControl)GridPiles).ItemsSource = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Pile").ToList();
		}
		catch (Exception ex)
		{
			Trace.WriteLine("RefreshDataGrids failed: " + ex.Message);
		}
	}

	private void TSpjLktAAuK(object sender, RoutedEventArgs e)
	{
		FLnjiP9GrgN.Request = AnalyticalPreviewRequestId.PickElements;
		xcwjiRn5Ryo.Raise();
	}

	public void GjgjLADkpro(UIDocument uidocument_1)
	{
		((System.Windows.Controls.Primitives.ToggleButton)RadioPickOnModel).IsChecked = true;
		bool flag = false;
		if (UQwjiZRUoZy.PickedElementIds != null && UQwjiZRUoZy.PickedElementIds.Count > 0)
		{
			MessageBoxResult messageBoxResult = MessageBox.Show($"Bạn đang có {UQwjiZRUoZy.PickedElementIds.Count} cấu kiện đã chọn.\nBạn có muốn cộng dồn thêm cấu kiện mới quét vào danh sách hiện tại không?\n\n• Chọn Yes: Cộng dồn thêm cấu kiện mới.\n• Chọn No: Xoá danh sách cũ và chỉ lấy các cấu kiện mới quét.", "Quét chọn cấu kiện", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
			if (messageBoxResult == MessageBoxResult.Cancel)
			{
				((TextBlock)TxtStatus).Text = "Đã huỷ thao tác quét.";
				return;
			}
			flag = messageBoxResult == MessageBoxResult.Yes;
		}
		WindowState = WindowState.Minimized;
		SelectionPromptBanner.Show("QUÉT CHỌN CẤU KIỆN", "Hãy quét chọn các cấu kiện trên màn hình Revit.", "Nhấn Finish (hoặc Cancel/ESC) trên thanh tùy chọn Revit để hoàn tất");
		bool flag2 = false;
		try
		{
			List<ElementId> list = (from r in uidocument_1.Selection.PickObjects(ObjectType.Element, "Quet chon cac cau kien tren mo hinh Revit.")
				select r.ElementId).ToList();
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
				handler.AppendLiteral("=== Danh Sach Cau Kien Quet Chon (");
				handler.AppendFormatted(list.Count);
				handler.AppendLiteral(" phan tu) ===");
				stringBuilder3.AppendLine(ref handler);
				foreach (ElementId item in list)
				{
					Element element = Hr3jijBlUOj.GetElement(item);
					if (element == null)
					{
						continue;
					}
					Category category = element.Category;
					object obj;
					if (category == null)
					{
						obj = null;
					}
					else
					{
						obj = category.Name;
						if (obj != null)
						{
							goto IL_010a;
						}
					}
					obj = "NoCategory";
					goto IL_010a;
					IL_010a:
					string value = (string)obj;
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 3, stringBuilder2);
					handler.AppendLiteral("- ElemId: ");
					handler.AppendFormatted(item);
					handler.AppendLiteral(", Category: ");
					handler.AppendFormatted(value);
					handler.AppendLiteral(", Name: ");
					handler.AppendFormatted(element.Name);
					stringBuilder4.AppendLine(ref handler);
				}
				File.WriteAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_selection_log.txt", stringBuilder.ToString());
			}
			catch
			{
			}
			if (!flag || UQwjiZRUoZy.PickedElementIds == null)
			{
				UQwjiZRUoZy.PickedElementIds = new List<ElementId>();
			}
			int num = 0;
			foreach (ElementId item2 in list)
			{
				if (item2 != ElementId.InvalidElementId && !UQwjiZRUoZy.PickedElementIds.Contains(item2))
				{
					UQwjiZRUoZy.PickedElementIds.Add(item2);
					num++;
				}
			}
			((TextBlock)TxtStatus).Text = (flag ? $"Đã quét chọn thêm {num} cấu kiện. Tổng cộng: {UQwjiZRUoZy.PickedElementIds.Count} cấu kiện." : $"Đã quét chọn mới {list.Count} cấu kiện.");
			flag2 = true;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			((TextBlock)TxtStatus).Text = "Da huy thao tac quet.";
		}
		catch (Exception ex2)
		{
			MessageBox.Show("Loi khi quet: " + ex2.Message, "Loi");
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			WindowState = WindowState.Normal;
			Activate();
			if (flag2 && UQwjiZRUoZy.PickedElementIds != null && UQwjiZRUoZy.PickedElementIds.Count > 0)
			{
				JIcjLqmDucX();
				SAejLFmYlWm();
			}
		}
	}

	public void SAejLFmYlWm()
	{
		gqwjCIiIZKh();
		try
		{
			Jq7jen2cBo2.Clear();
			((TextBlock)TxtStatus).Text = "Dang tinh toan so do tinh...";
			HashSet<ElementId> hashSet = new HashSet<ElementId>(new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(AnalyticalElement)).ToElementIds());
			HashSet<ElementId> hashSet2 = new HashSet<ElementId>(new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(BoundaryConditions)).ToElementIds());
			List<AnalyticalPreviewFrame> list = new List<AnalyticalPreviewFrame>();
			UQwjiZRUoZy.PreserveElevation = ((System.Windows.Controls.Primitives.ToggleButton)ChkPreserveElevation).IsChecked == true;
			SkpjCJHfOnp();
			List<AnalyticalPreviewArea> list2 = new List<AnalyticalPreviewArea>();
			AnalyticalCreationResult analyticalCreationResult2 = null;
			using (TransactionGroup transactionGroup = new TransactionGroup(Hr3jijBlUOj, "Recalculate Analytical"))
			{
				transactionGroup.Start();
				analyticalCreationResult2 = new AnalyticalModelCreationService(Hr3jijBlUOj).AxCjnZfSyXZ(UQwjiZRUoZy);
				List<Element> list3 = new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(AnalyticalElement)).WhereElementIsNotElementType().ToList();
				List<Element> list4 = new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(BoundaryConditions)).WhereElementIsNotElementType().ToList();
				AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(Hr3jijBlUOj);
				foreach (Element item in list3)
				{
					if (hashSet.Contains(item.Id))
					{
						continue;
					}
					Level level;
					AnalyticalPreviewArea analyticalPreviewArea;
					object obj;
					if (!(item is AnalyticalMember analyticalMember))
					{
						if (!(item is AnalyticalPanel analyticalPanel))
						{
							continue;
						}
						CurveLoop outerContour = analyticalPanel.GetOuterContour();
						if (outerContour == null)
						{
							continue;
						}
						List<XYZ> list5 = new List<XYZ>();
						foreach (Curve item2 in outerContour)
						{
							list5.Add(new XYZ(item2.GetEndPoint(0).X * 0.3048, item2.GetEndPoint(0).Y * 0.3048, item2.GetEndPoint(0).Z * 0.3048));
						}
						ElementId elementId = ElementId.InvalidElementId;
						if (analyticalToPhysicalAssociationManager.HasAssociation(analyticalPanel.Id))
						{
							ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(analyticalPanel.Id);
							if (associatedElementIds.Count > 0)
							{
								elementId = associatedElementIds.First();
							}
						}
						Parameter parameter = ((Element)analyticalPanel).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
						ElementId elementId2 = ((parameter == null || !parameter.HasValue) ? ElementId.InvalidElementId : parameter.AsElementId());
						string materialName = ((!(elementId2 != ElementId.InvalidElementId)) ? "" : Hr3jijBlUOj.GetElement(elementId2)?.Name);
						level = gfcjC9fqm2f(elementId, analyticalPanel);
						analyticalPreviewArea = new AnalyticalPreviewArea
						{
							Id = Guid.NewGuid().ToString(),
							PhysicalId = elementId,
							Category = BuiltInCategory.OST_AnalyticalPanel,
							Name = ((!(elementId != ElementId.InvalidElementId)) ? analyticalPanel.Name : Hr3jijBlUOj.GetElement(elementId)?.Name),
							Thickness = analyticalPanel.Thickness * 0.3048,
							StructuralRole = analyticalPanel.StructuralRole,
							Points = list5,
							AreaType = ((analyticalPanel.StructuralRole == AnalyticalStructuralRole.StructuralRoleWall) ? "Wall" : ((elementId != ElementId.InvalidElementId && Hr3jijBlUOj.GetElement(elementId)?.Category?.Id.bqynAg4Pog4() == -2001300L) ? "Foundation" : "Slab")),
							OverrideMaterialId = elementId2,
							MaterialName = materialName
						};
						if (level != null)
						{
							obj = level.Name;
							if (obj != null)
							{
								goto IL_0346;
							}
						}
						else
						{
							obj = null;
						}
						obj = "Base";
						goto IL_0346;
					}
					Curve curve = analyticalMember.GetCurve();
					if (!(curve != null))
					{
						continue;
					}
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					ElementId elementId3 = ElementId.InvalidElementId;
					if (analyticalToPhysicalAssociationManager.HasAssociation(analyticalMember.Id))
					{
						ISet<ElementId> associatedElementIds2 = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(analyticalMember.Id);
						if (associatedElementIds2.Count > 0)
						{
							elementId3 = associatedElementIds2.First();
						}
					}
					Parameter parameter2 = ((Element)analyticalMember).get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
					ElementId elementId4 = ((parameter2 == null || !parameter2.HasValue) ? ElementId.InvalidElementId : parameter2.AsElementId());
					string materialName2 = ((!(elementId4 != ElementId.InvalidElementId)) ? "" : Hr3jijBlUOj.GetElement(elementId4)?.Name);
					string text = ((!(analyticalMember.SectionTypeId != ElementId.InvalidElementId)) ? "" : Hr3jijBlUOj.GetElement(analyticalMember.SectionTypeId)?.Name);
					(double, double, string) tuple = ((analyticalMember.StructuralRole != AnalyticalStructuralRole.StructuralRoleColumn) ? (0.2, 0.2, "Rectangle") : UZRjUSyj16b(analyticalMember.SectionTypeId, elementId3, text));
					Level level2 = gfcjC9fqm2f(elementId3, analyticalMember);
					bool wasGridSnapped = false;
					if (elementId3 != ElementId.InvalidElementId && analyticalMember.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn)
					{
						XYZ xYZ = (Hr3jijBlUOj.GetElement(elementId3)?.Location as LocationPoint)?.Point;
						wasGridSnapped = xYZ != null && Math.Sqrt(Math.Pow(xYZ.X - endPoint.X, 2.0) + Math.Pow(xYZ.Y - endPoint.Y, 2.0)) > 0.00328084;
					}
					AnalyticalPreviewFrame analyticalPreviewFrame = new AnalyticalPreviewFrame
					{
						Id = Guid.NewGuid().ToString(),
						PhysicalId = elementId3,
						Category = BuiltInCategory.OST_AnalyticalMember,
						Name = ((!(elementId3 != ElementId.InvalidElementId)) ? (string.IsNullOrEmpty(text) ? analyticalMember.Name : text) : Hr3jijBlUOj.GetElement(elementId3)?.Name),
						Rotation = analyticalMember.CrossSectionRotation * 180.0 / Math.PI,
						SectionTypeId = analyticalMember.SectionTypeId,
						SectionName = text,
						StructuralRole = analyticalMember.StructuralRole,
						X1 = endPoint.X * 0.3048,
						Y1 = endPoint.Y * 0.3048,
						Z1 = endPoint.Z * 0.3048,
						X2 = endPoint2.X * 0.3048,
						Y2 = endPoint2.Y * 0.3048,
						Z2 = endPoint2.Z * 0.3048,
						FrameType = ((analyticalMember.StructuralRole != AnalyticalStructuralRole.StructuralRoleColumn) ? "Beam" : "Column"),
						Width = tuple.Item1,
						Height = tuple.Item2,
						SectionShape = tuple.Item3,
						OverrideMaterialId = elementId4,
						MaterialName = materialName2
					};
					object obj2;
					if (level2 == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = level2.Name;
						if (obj2 != null)
						{
							goto IL_059d;
						}
					}
					obj2 = "Base";
					goto IL_059d;
					IL_0346:
					analyticalPreviewArea.LevelName = (string)obj;
					analyticalPreviewArea.LevelElevation = (level?.ProjectElevation ?? 0.0) * 0.3048;
					list2.Add(analyticalPreviewArea);
					continue;
					IL_059d:
					analyticalPreviewFrame.LevelName = (string)obj2;
					analyticalPreviewFrame.LevelElevation = (level2?.ProjectElevation ?? 0.0) * 0.3048;
					analyticalPreviewFrame.WasGridSnapped = wasGridSnapped;
					list.Add(analyticalPreviewFrame);
				}
				foreach (Element item3 in list4)
				{
					if (hashSet2.Contains(item3.Id) || !(item3 is BoundaryConditions boundaryConditions) || boundaryConditions.GetBoundaryConditionsType() != BoundaryConditionsType.Point)
					{
						continue;
					}
					XYZ point = boundaryConditions.Point;
					ElementId elementId5 = ElementId.InvalidElementId;
					if (analyticalToPhysicalAssociationManager.HasAssociation(item3.Id))
					{
						ISet<ElementId> associatedElementIds3 = analyticalToPhysicalAssociationManager.GetAssociatedElementIds(item3.Id);
						if (associatedElementIds3.Count > 0)
						{
							elementId5 = associatedElementIds3.First();
						}
					}
					list.Add(new AnalyticalPreviewFrame
					{
						Id = Guid.NewGuid().ToString(),
						PhysicalId = elementId5,
						Category = BuiltInCategory.OST_BoundaryConditions,
						Name = ((!(elementId5 != ElementId.InvalidElementId)) ? item3.Name : Hr3jijBlUOj.GetElement(elementId5)?.Name),
						FrameType = "Pile",
						X1 = point.X * 0.3048,
						Y1 = point.Y * 0.3048,
						Z1 = point.Z * 0.3048,
						X2 = point.X * 0.3048,
						Y2 = point.Y * 0.3048,
						Z2 = point.Z * 0.3048,
						LevelName = ((!(item3.LevelId != ElementId.InvalidElementId)) ? "Base" : Hr3jijBlUOj.GetElement(item3.LevelId)?.Name),
						LevelElevation = ((!(item3.LevelId != ElementId.InvalidElementId)) ? 0.0 : (((Level)Hr3jijBlUOj.GetElement(item3.LevelId)).ProjectElevation * 0.3048))
					});
				}
				transactionGroup.RollBack();
			}
			BawjiNh0XS1.Clear();
			BawjiNh0XS1.AddRange(list);
			zT6jickwuw6.Clear();
			zT6jickwuw6.AddRange(list2);
			uC3jCwd6FOV();
			K7qjCxnIU6j();
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				AnalyticalPreviewStory analyticalPreviewStory = aS0jiJwxQyR;
				object obj3;
				if (analyticalPreviewStory == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = analyticalPreviewStory.Name;
					if (obj3 != null)
					{
						goto IL_0bb9;
					}
				}
				obj3 = "None";
				goto IL_0bb9;
				IL_0bb9:
				string text2 = (string)obj3;
				stringBuilder.AppendLine("Selected Story: " + text2 + ", Elev: " + (aS0jiJwxQyR?.Elevation ?? 0.0));
				stringBuilder.AppendLine("Total panels found: " + list2.Count);
				foreach (AnalyticalPreviewArea item4 in list2)
				{
					stringBuilder.AppendLine("- Panel: " + item4.Name + ", AreaType: " + item4.AreaType + ", LevelName: " + item4.LevelName + ", LevelElev: " + item4.LevelElevation);
					if (item4.Points == null || item4.Points.Count <= 0)
					{
						continue;
					}
					List<string> list6 = new List<string>();
					foreach (XYZ point2 in item4.Points)
					{
						list6.Add(point2.Z.ToString("F3"));
					}
					stringBuilder.AppendLine("  Points Z: " + string.Join(", ", list6));
				}
				stringBuilder.AppendLine("Errors Count: " + analyticalCreationResult2.Errors.Count);
				foreach (string error in analyticalCreationResult2.Errors)
				{
					stringBuilder.AppendLine("  Err: " + error);
				}
				foreach (string warning in analyticalCreationResult2.Warnings)
				{
					stringBuilder.AppendLine("  Warning: " + warning);
				}
				File.WriteAllText("f:\\00_HtCode\\HtStructural\\src\\HtStructural.Addin\\diagnostic_log_window.txt", stringBuilder.ToString());
			}
			catch
			{
			}
			tW0jivmNgcQ = null;
			dpPjUaJHG3S();
			TKtjUerBnjN();
			N67jUfG7eXI();
			t6XjUVaN6Vx();
			xisjLo7Jfr5();
			((TextBlock)TxtStatus).Text = $"Đã nạp {BawjiNh0XS1.Count} thanh, {zT6jickwuw6.Count} tấm, {Enumerable.Count(PUFji3JCP2E, (AnalyticalPreviewStory s) => s.IsVirtual)} tầng ảo." + ((analyticalCreationResult2.Errors.Count <= 0) ? "" : $" {analyticalCreationResult2.Errors.Count} lỗi tạo mô hình.") + ((analyticalCreationResult2.Warnings.Count <= 0) ? "" : $" {analyticalCreationResult2.Warnings.Count} cảnh báo biên sàn.") + ((SyEjeElfYiS <= 0) ? "" : " Lớp vật lý chưa đầy đủ: có hình học bị bỏ qua hoặc vượt giới hạn hiển thị.");
			if (analyticalCreationResult2.Errors.Count > 0 || analyticalCreationResult2.Warnings.Count > 0)
			{
				string text3 = string.Join(Environment.NewLine, analyticalCreationResult2.Errors.Concat(analyticalCreationResult2.Warnings));
				((FrameworkElement)TxtStatus).ToolTip = text3;
				MessageBox.Show(text3, "Kết quả tạo sơ đồ tính", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			((TextBlock)TxtStatus).Text = "Loi tinh toan: " + ex.Message;
			MessageBox.Show("Loi tinh toan: " + ex.Message, "Loi");
		}
	}

	private void rKNjLYjouXv()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df3: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_060f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		if (R4rjiDI5gKs == null)
		{
			return;
		}
		SolidColorBrush stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 226, 226, 233));
		DoubleCollection strokeDashArray = new DoubleCollection(new double[2] { 4.0, 4.0 });
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 200, 220));
		double z = ((PUFji3JCP2E.Count <= 0) ? 0.0 : PUFji3JCP2E.Min((AnalyticalPreviewStory s) => s.Elevation));
		double z2 = ((PUFji3JCP2E.Count <= 0) ? 10.0 : PUFji3JCP2E.Max((AnalyticalPreviewStory s) => s.Elevation));
		Point val;
		foreach (AnalyticalPreviewStory item in PUFji3JCP2E)
		{
			val = Project(0.0, 0.0, item.Elevation);
			double y = val.Y;
			val = Project(sL0jiGPw6uK, 0.0, 0.0);
			double x = val.X;
			val = Project(Vsdjihg4bMP, 0.0, 0.0);
			double x2 = val.X;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = x - 20.0,
				Y1 = y,
				X2 = x2 + 20.0,
				Y2 = y,
				Stroke = stroke,
				StrokeThickness = 0.6,
				StrokeDashArray = strokeDashArray,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
			TextBlock element2 = new TextBlock
			{
				Text = $"{item.Name} ({((item.Elevation < 0.0) ? "" : "+")}{item.Elevation.ToString("F3")}m)",
				FontSize = 9.0,
				Foreground = solidColorBrush,
				FontWeight = FontWeights.SemiBold,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element2, x2 + 25.0);
			Canvas.SetTop(element2, y - 6.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
		}
		string qyyvpZB6Zsi = ((!(R4rjiDI5gKs.Direction == "X")) ? "X" : "Y");
		List<AnalyticalPreviewGrid> list = (from g in veIjiT3A97L
			where g.Direction == qyyvpZB6Zsi
			orderby g.Coordinate
			select g).ToList();
		foreach (AnalyticalPreviewGrid item2 in list)
		{
			val = Project(item2.Coordinate, 0.0, 0.0);
			double x3 = val.X;
			val = Project(0.0, 0.0, z2);
			double y2 = val.Y;
			val = Project(0.0, 0.0, z);
			double y3 = val.Y;
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = x3,
				Y1 = y2 - 20.0,
				X2 = x3,
				Y2 = y3 + 10.0,
				Stroke = stroke,
				StrokeThickness = 0.6,
				StrokeDashArray = strokeDashArray,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element3);
			HqmjU9RUvrL(item2.Name, x3, y2 - 20.0);
		}
		double RKEvpJM6Txl = 0.3;
		double KynvpRiDD5r = R4rjiDI5gKs.Coordinate;
		bool qOfvpPVjZBd = R4rjiDI5gKs.Direction == "Y";
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
		SolidColorBrush fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, 150, 150, 160));
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 150, 150, 160));
		SolidColorBrush solidColorBrush5 = new SolidColorBrush(Colors.Orange);
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked == true)
		{
			foreach (AnalyticalPreviewArea item3 in zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Wall" && p.Points.All((XYZ pt) => Math.Abs((qOfvpPVjZBd ? pt.Y : pt.X) - KynvpRiDD5r) < RKEvpJM6Txl)).ToList())
			{
				Polygon polygon = new Polygon
				{
					Fill = fill,
					Stroke = (item3.IsSelected ? solidColorBrush5 : solidColorBrush4),
					StrokeThickness = ((!item3.IsSelected) ? 1.2 : 2.5),
					IsHitTestVisible = false
				};
				foreach (XYZ point in item3.Points)
				{
					polygon.Points.Add(Project(point.X, point.Y, point.Z));
				}
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(polygon);
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectWall).IsChecked == true)
				{
					double x4 = item3.Points.Average((XYZ pt) => pt.X);
					double y4 = item3.Points.Average((XYZ pt) => pt.Y);
					double z3 = item3.Points.Average((XYZ pt) => pt.Z);
					Point val2 = Project(x4, y4, z3);
					QSqjLpWFrX0($"W{Math.Round(item3.Thickness * 1000.0, 0)}", val2.X, val2.Y, solidColorBrush);
				}
			}
		}
		foreach (AnalyticalPreviewFrame item4 in BawjiNh0XS1)
		{
			if ((item4.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked != true) || (item4.FrameType == "Beam" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked != true) || (item4.FrameType == "Pile" && ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked != true))
			{
				continue;
			}
			bool num;
			if (qOfvpPVjZBd)
			{
				if (Math.Abs(item4.Y1 - KynvpRiDD5r) >= RKEvpJM6Txl)
				{
					continue;
				}
				num = Math.Abs(item4.Y2 - KynvpRiDD5r) < RKEvpJM6Txl;
			}
			else
			{
				if (!(Math.Abs(item4.X1 - KynvpRiDD5r) < RKEvpJM6Txl))
				{
					continue;
				}
				num = Math.Abs(item4.X2 - KynvpRiDD5r) < RKEvpJM6Txl;
			}
			if (!num)
			{
				continue;
			}
			if (!(item4.FrameType == "Pile"))
			{
				Point val3 = Project(item4.X1, item4.Y1, item4.Z1);
				Point val4 = Project(item4.X2, item4.Y2, item4.Z2);
				System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
				{
					X1 = val3.X,
					Y1 = val3.Y,
					X2 = val4.X,
					Y2 = val4.Y,
					Stroke = (item4.IsSelected ? solidColorBrush5 : ((!(item4.FrameType == "Column")) ? solidColorBrush2 : solidColorBrush3)),
					StrokeThickness = (item4.IsSelected ? 3.0 : ((item4.FrameType == "Column") ? 2.5 : 1.8)),
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element4);
				if (!(item4.FrameType == "Column") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectCol).IsChecked != true)
				{
					if (!(item4.FrameType == "Beam") || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectBeam).IsChecked != true)
					{
						continue;
					}
					double num2 = val4.X - val3.X;
					double num3 = val4.Y - val3.Y;
					double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
					double num5 = 0.0;
					double num6 = 0.0;
					double num7 = -1.0;
					if (!(num4 <= 0.001))
					{
						num5 = Math.Atan2(num3, num2) * 180.0 / Math.PI;
						if (!(num5 > 90.0))
						{
							if (!(num5 >= -90.0))
							{
								num5 += 180.0;
							}
						}
						else
						{
							num5 -= 180.0;
						}
						num6 = (0.0 - num3) / num4;
						num7 = num2 / num4;
					}
					if (!(num7 <= 0.0))
					{
						num6 = 0.0 - num6;
						num7 = 0.0 - num7;
					}
					double double_ = (val3.X + val4.X) / 2.0 + num6 * 8.0;
					double double_2 = (val3.Y + val4.Y) / 2.0 + num7 * 8.0;
					QSqjLpWFrX0(item4.SectionName, double_, double_2, solidColorBrush2, num5);
				}
				else
				{
					QSqjLpWFrX0(item4.SectionName, (val3.X + val4.X) / 2.0 + 15.0, (val3.Y + val4.Y) / 2.0, solidColorBrush3, -90.0);
				}
			}
			else
			{
				Point val5 = Project(item4.X1, item4.Y1, item4.Z1);
				SolidColorBrush brush_ = (item4.IsSelected ? solidColorBrush5 : new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54)));
				cIljCiPRxbJ(val5.X, val5.Y, brush_);
			}
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked == true)
		{
			SolidColorBrush solidColorBrush6 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229));
			foreach (AnalyticalPreviewArea item5 in zT6jickwuw6)
			{
				if (item5.AreaType == "Wall")
				{
					continue;
				}
				List<XYZ> list2 = item5.Points.Where((XYZ pt) => Math.Abs(((!qOfvpPVjZBd) ? pt.X : pt.Y) - KynvpRiDD5r) < RKEvpJM6Txl).ToList();
				if (list2.Count < 2)
				{
					continue;
				}
				list2 = list2.OrderBy((XYZ pt) => (!qOfvpPVjZBd) ? pt.Y : pt.X).ToList();
				Point val6 = Project(list2[0].X, list2[0].Y, list2[0].Z);
				Point val7 = Project(list2[list2.Count - 1].X, list2[list2.Count - 1].Y, list2[list2.Count - 1].Z);
				System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
				{
					X1 = val6.X,
					Y1 = val6.Y,
					X2 = val7.X,
					Y2 = val7.Y,
					Stroke = ((!item5.IsSelected) ? solidColorBrush6 : solidColorBrush5),
					StrokeThickness = 2.5,
					IsHitTestVisible = false
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element5);
				if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSectSlab).IsChecked == true)
				{
					double x5 = list2.Average((XYZ pt) => pt.X);
					double y5 = list2.Average((XYZ pt) => pt.Y);
					double z4 = list2.Average((XYZ pt) => pt.Z);
					Point val8 = Project(x5, y5, z4);
					QSqjLpWFrX0($"S{Math.Round(item5.Thickness * 1000.0, 0)}", val8.X, val8.Y - 12.0, new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 200, byte.MaxValue)));
				}
			}
		}
		dRejLdc1dvK(list);
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowConnCheck).IsChecked == true)
		{
			E2VjCVSMTM5();
		}
	}

	private void dRejLdc1dvK(List<AnalyticalPreviewGrid> list_13)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 226, 226, 233));
		SolidColorBrush foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 200, 220));
		double z = ((PUFji3JCP2E.Count <= 0) ? 0.0 : PUFji3JCP2E.Min((AnalyticalPreviewStory s) => s.Elevation));
		if (PUFji3JCP2E.Count > 0)
		{
			PUFji3JCP2E.Max((AnalyticalPreviewStory s) => s.Elevation);
		}
		Point val = Project(sL0jiGPw6uK, 0.0, 0.0);
		double x = val.X;
		val = Project(0.0, 0.0, z);
		double y = val.Y;
		double num = x - 45.0;
		List<AnalyticalPreviewStory> list = PUFji3JCP2E.OrderBy((AnalyticalPreviewStory s) => s.Elevation).ToList();
		Size desiredSize;
		if (list.Count >= 2)
		{
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				val = Project(0.0, 0.0, list[num2].Elevation);
				double y2 = val.Y;
				val = Project(0.0, 0.0, list[num2 + 1].Elevation);
				double y3 = val.Y;
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num,
					Y1 = y2,
					X2 = num,
					Y2 = y3,
					Stroke = solidColorBrush,
					StrokeThickness = 0.8
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
				ReEjLz0KnyS(num, y2, solidColorBrush);
				ReEjLz0KnyS(num, y3, solidColorBrush);
				int num3 = (int)Math.Round((list[num2 + 1].Elevation - list[num2].Elevation) * 1000.0, 0);
				TextBlock textBlock = new TextBlock
				{
					Text = num3.ToString(),
					FontSize = 9.0,
					Foreground = foreground,
					FontWeight = FontWeights.SemiBold,
					IsHitTestVisible = false
				};
				TransformGroup transformGroup = new TransformGroup();
				transformGroup.Children.Add(new RotateTransform(-90.0));
				textBlock.LayoutTransform = transformGroup;
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(textBlock, num - 14.0);
				double num4 = (y2 + y3) / 2.0;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, num4 - desiredSize.Height / 2.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(textBlock);
			}
		}
		double num5 = y + 40.0;
		if (list_13.Count >= 2)
		{
			for (int num6 = 0; num6 < list_13.Count - 1; num6++)
			{
				val = Project(list_13[num6].Coordinate, 0.0, 0.0);
				double x2 = val.X;
				val = Project(list_13[num6 + 1].Coordinate, 0.0, 0.0);
				double x3 = val.X;
				System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
				{
					X1 = x2,
					Y1 = num5,
					X2 = x3,
					Y2 = num5,
					Stroke = solidColorBrush,
					StrokeThickness = 0.8
				};
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
				ReEjLz0KnyS(x2, num5, solidColorBrush);
				ReEjLz0KnyS(x3, num5, solidColorBrush);
				int num7 = (int)Math.Round((list_13[num6 + 1].Coordinate - list_13[num6].Coordinate) * 1000.0, 0);
				TextBlock textBlock2 = new TextBlock
				{
					Text = num7.ToString(),
					FontSize = 9.0,
					Foreground = foreground,
					FontWeight = FontWeights.SemiBold,
					IsHitTestVisible = false
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double num8 = (x2 + x3) / 2.0;
				desiredSize = textBlock2.DesiredSize;
				Canvas.SetLeft(textBlock2, num8 - desiredSize.Width / 2.0);
				Canvas.SetTop(textBlock2, num5 - 14.0);
				((System.Windows.Controls.Panel)PlanCanvas).Children.Add(textBlock2);
			}
		}
	}

	private void QSqjLpWFrX0(string string_3, double double_12, double double_13, Brush brush_13, double double_14 = 0.0)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(string_3))
		{
			double num = CanvasScaleTransform.ScaleX;
			if (!(num > 0.001))
			{
				num = 1.0;
			}
			TextBlock textBlock = new TextBlock
			{
				Text = string_3,
				FontSize = aNgjir44MLd / num,
				Foreground = brush_13,
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 22, 22, 24)),
				Padding = new Thickness(2.0 / num, 1.0 / num, 2.0 / num, 1.0 / num),
				IsHitTestVisible = false
			};
			if (!(Math.Abs(double_14) <= 0.1))
			{
				RotateTransform layoutTransform = new RotateTransform(double_14);
				textBlock.LayoutTransform = layoutTransform;
			}
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_12 - desiredSize.Width / 2.0);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, double_13 - desiredSize.Height / 2.0);
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(textBlock);
		}
	}

	private void NvejLt8F0AK(DrawingContext drawingContext_0)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (((Selector)CbViewMode).SelectedIndex != 0 || ((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked != true)
		{
			return;
		}
		List<AnalyticalPreviewGrid> list = (from g in veIjiT3A97L
			where g.Direction == "X"
			orderby g.Coordinate
			select g).ToList();
		List<AnalyticalPreviewGrid> list2 = (from g in veIjiT3A97L
			where g.Direction == "Y"
			orderby g.Coordinate
			select g).ToList();
		Point val2;
		if (list.Count >= 2)
		{
			Point val = Project(0.0, jCGjiQGvwOi, 0.0);
			double num = val.Y - 35.0;
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				val2 = Project(list[num2].Coordinate, 0.0, 0.0);
				double x = val2.X;
				val2 = Project(list[num2 + 1].Coordinate, 0.0, 0.0);
				double x2 = val2.X;
				if (Math.Abs(x2 - x) >= 8.0)
				{
					drawingContext_0.DrawLine(T62jeiu8TLo, new Point(x, num), new Point(x2, num));
					drawingContext_0.DrawLine(T62jeiu8TLo, new Point(x - 3.0, num + 3.0), new Point(x + 3.0, num - 3.0));
					drawingContext_0.DrawLine(T62jeiu8TLo, new Point(x2 - 3.0, num + 3.0), new Point(x2 + 3.0, num - 3.0));
					cajjUslZ817(drawingContext_0, ((int)Math.Round((list[num2 + 1].Coordinate - list[num2].Coordinate) * 1000.0, 0)).ToString(), (x + x2) / 2.0, num - 10.0, RDFjecZAwVu);
				}
			}
		}
		if (list2.Count < 2)
		{
			return;
		}
		Point val3 = Project(sL0jiGPw6uK, 0.0, 0.0);
		double num3 = val3.X - 35.0;
		for (int num4 = 0; num4 < list2.Count - 1; num4++)
		{
			val2 = Project(0.0, list2[num4].Coordinate, 0.0);
			double y = val2.Y;
			val2 = Project(0.0, list2[num4 + 1].Coordinate, 0.0);
			double y2 = val2.Y;
			if (Math.Abs(y2 - y) >= 8.0)
			{
				drawingContext_0.DrawLine(T62jeiu8TLo, new Point(num3, y), new Point(num3, y2));
				drawingContext_0.DrawLine(T62jeiu8TLo, new Point(num3 - 3.0, y + 3.0), new Point(num3 + 3.0, y - 3.0));
				drawingContext_0.DrawLine(T62jeiu8TLo, new Point(num3 - 3.0, y2 + 3.0), new Point(num3 + 3.0, y2 - 3.0));
				cajjUslZ817(drawingContext_0, ((int)Math.Round((list2[num4 + 1].Coordinate - list2[num4].Coordinate) * 1000.0, 0)).ToString(), num3 - 12.0, (y + y2) / 2.0, RDFjecZAwVu, -90.0);
			}
		}
	}

	private void ReEjLz0KnyS(double double_12, double double_13, Brush brush_13)
	{
		double num = CanvasScaleTransform.ScaleX;
		if (num <= 0.001)
		{
			num = 1.0;
		}
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_12 - 3.0 / num,
			Y1 = double_13 + 3.0 / num,
			X2 = double_12 + 3.0 / num,
			Y2 = double_13 - 3.0 / num,
			Stroke = brush_13,
			StrokeThickness = 1.0 / num,
			IsHitTestVisible = false
		};
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
	}

	private void E2VjCVSMTM5()
	{
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_124b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1250: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		BKTjLOEsimQ();
		double dfQvpr19gN8 = aS0jiJwxQyR?.Elevation ?? 0.0;
		double ndGvpXtHxkD = 0.001;
		double BMHvp23sNW0 = 1E-05;
		double num2 = UQwjiZRUoZy.BeamColumnTolerance * 0.3048;
		double num3 = UQwjiZRUoZy.BeamBeamTolerance * 0.3048;
		double KqFvpfCKeuS = UQwjiZRUoZy.FloorBeamTolerance * 0.3048;
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 91, 91));
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(Colors.Orange);
		List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam").ToList();
		List<AnalyticalPreviewFrame> list2 = BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Column").ToList();
		List<AnalyticalPreviewArea> list3 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType != "Wall").ToList();
		List<AnalyticalPreviewArea> list4 = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.AreaType == "Wall").ToList();
		if (((Selector)CbViewMode).SelectedIndex == 0)
		{
			list = list.Where((AnalyticalPreviewFrame m) => !(Math.Abs(m.Z1 - dfQvpr19gN8) >= ndGvpXtHxkD) || Math.Abs(m.Z2 - dfQvpr19gN8) < ndGvpXtHxkD).ToList();
			list2 = list2.Where((AnalyticalPreviewFrame m) => !(Math.Abs(m.Z1 - dfQvpr19gN8) >= ndGvpXtHxkD) || Math.Abs(m.Z2 - dfQvpr19gN8) < ndGvpXtHxkD).ToList();
			list3 = list3.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(pt.Z - dfQvpr19gN8) < ndGvpXtHxkD)).ToList();
			list4 = list4.Where((AnalyticalPreviewArea p) => p.Points.Any((XYZ pt) => Math.Abs(pt.Z - dfQvpr19gN8) < ndGvpXtHxkD)).ToList();
		}
		List<XYZ> list5 = new List<XYZ>();
		foreach (AnalyticalPreviewFrame item in list)
		{
			list5.Add(new XYZ(item.X1, item.Y1, item.Z1));
			list5.Add(new XYZ(item.X2, item.Y2, item.Z2));
		}
		foreach (AnalyticalPreviewFrame item2 in list2)
		{
			list5.Add(new XYZ(item2.X1, item2.Y1, item2.Z1));
			list5.Add(new XYZ(item2.X2, item2.Y2, item2.Z2));
		}
		foreach (AnalyticalPreviewArea item3 in list4)
		{
			foreach (XYZ point in item3.Points)
			{
				list5.Add(point);
			}
		}
		foreach (AnalyticalPreviewFrame FZYvp8mUEU8 in list)
		{
			bool flag = false;
			if (Enumerable.Count(list5, (XYZ n) => !(rtajLV9Ocg5(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, n.X, n.Y) >= BMHvp23sNW0) && Math.Abs(FZYvp8mUEU8.Z1 - n.Z) < 0.5) <= 1)
			{
				foreach (AnalyticalPreviewFrame item4 in list)
				{
					if (!(item4.Id == FZYvp8mUEU8.Id))
					{
						double num4 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, FZYvp8mUEU8.Z1), new XYZ(item4.X1, item4.Y1, item4.Z1), new XYZ(item4.X2, item4.Y2, item4.Z2));
						double num5 = (item4.Z1 + item4.Z2) / 2.0;
						if (num4 < BMHvp23sNW0 && !(Math.Abs(FZYvp8mUEU8.Z1 - num5) >= 0.5))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					foreach (AnalyticalPreviewArea item5 in list4)
					{
						for (int num6 = 0; num6 < item5.Points.Count; num6++)
						{
							XYZ xYZ = item5.Points[num6];
							XYZ xYZ2 = item5.Points[(num6 + 1) % item5.Points.Count];
							double num7 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, FZYvp8mUEU8.Z1), xYZ, xYZ2);
							double num8 = (xYZ.Z + xYZ2.Z) / 2.0;
							if (!(num7 >= BMHvp23sNW0) && Math.Abs(FZYvp8mUEU8.Z1 - num8) < 0.5)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				bool flag2 = false;
				foreach (AnalyticalPreviewFrame item6 in list2)
				{
					double num9 = rtajLV9Ocg5(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, item6.X1, item6.Y1);
					if (num9 > BMHvp23sNW0 && num9 <= num2 && !(Math.Abs(FZYvp8mUEU8.Z1 - item6.Z1) >= 0.5))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					foreach (AnalyticalPreviewFrame item7 in list)
					{
						if (!(item7.Id == FZYvp8mUEU8.Id))
						{
							double val = rtajLV9Ocg5(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, item7.X1, item7.Y1);
							double val2 = rtajLV9Ocg5(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, item7.X2, item7.Y2);
							double val3 = Math.Min(val, val2);
							double val4 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, FZYvp8mUEU8.Z1), new XYZ(item7.X1, item7.Y1, item7.Z1), new XYZ(item7.X2, item7.Y2, item7.Z2));
							double num10 = Math.Min(val3, val4);
							double num11 = (item7.Z1 + item7.Z2) / 2.0;
							if (num10 > BMHvp23sNW0 && num10 <= num3 && !(Math.Abs(FZYvp8mUEU8.Z1 - num11) >= 0.5))
							{
								flag2 = true;
								break;
							}
						}
					}
				}
				if (flag2)
				{
					Point val5 = Project(FZYvp8mUEU8.X1, FZYvp8mUEU8.Y1, FZYvp8mUEU8.Z1);
					O8fjCLodLYi(val5.X, val5.Y, solidColorBrush, "Nút hở (Đầu dầm chưa liên kết với cấu kiện khác)");
				}
			}
			bool flag3 = false;
			if (Enumerable.Count(list5, (XYZ n) => !(rtajLV9Ocg5(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, n.X, n.Y) >= BMHvp23sNW0) && Math.Abs(FZYvp8mUEU8.Z2 - n.Z) < 0.5) <= 1)
			{
				foreach (AnalyticalPreviewFrame item8 in list)
				{
					if (!(item8.Id == FZYvp8mUEU8.Id))
					{
						double num12 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, FZYvp8mUEU8.Z2), new XYZ(item8.X1, item8.Y1, item8.Z1), new XYZ(item8.X2, item8.Y2, item8.Z2));
						double num13 = (item8.Z1 + item8.Z2) / 2.0;
						if (num12 < BMHvp23sNW0 && !(Math.Abs(FZYvp8mUEU8.Z2 - num13) >= 0.5))
						{
							flag3 = true;
							break;
						}
					}
				}
				if (!flag3)
				{
					foreach (AnalyticalPreviewArea item9 in list4)
					{
						for (int num14 = 0; num14 < item9.Points.Count; num14++)
						{
							XYZ xYZ3 = item9.Points[num14];
							XYZ xYZ4 = item9.Points[(num14 + 1) % item9.Points.Count];
							double num15 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, FZYvp8mUEU8.Z2), xYZ3, xYZ4);
							double num16 = (xYZ3.Z + xYZ4.Z) / 2.0;
							if (!(num15 >= BMHvp23sNW0) && Math.Abs(FZYvp8mUEU8.Z2 - num16) < 0.5)
							{
								flag3 = true;
								break;
							}
						}
						if (flag3)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag3 = true;
			}
			if (flag3)
			{
				continue;
			}
			bool flag4 = false;
			foreach (AnalyticalPreviewFrame item10 in list2)
			{
				double num17 = rtajLV9Ocg5(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, item10.X1, item10.Y1);
				if (num17 > BMHvp23sNW0 && num17 <= num2 && !(Math.Abs(FZYvp8mUEU8.Z2 - item10.Z1) >= 0.5))
				{
					flag4 = true;
					break;
				}
			}
			if (!flag4)
			{
				foreach (AnalyticalPreviewFrame item11 in list)
				{
					if (!(item11.Id == FZYvp8mUEU8.Id))
					{
						double val6 = rtajLV9Ocg5(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, item11.X1, item11.Y1);
						double val7 = rtajLV9Ocg5(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, item11.X2, item11.Y2);
						double val8 = Math.Min(val6, val7);
						double val9 = fCajLnrB7pB(new XYZ(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, FZYvp8mUEU8.Z2), new XYZ(item11.X1, item11.Y1, item11.Z1), new XYZ(item11.X2, item11.Y2, item11.Z2));
						double num18 = Math.Min(val8, val9);
						double num19 = (item11.Z1 + item11.Z2) / 2.0;
						if (num18 > BMHvp23sNW0 && num18 <= num3 && !(Math.Abs(FZYvp8mUEU8.Z2 - num19) >= 0.5))
						{
							flag4 = true;
							break;
						}
					}
				}
			}
			if (flag4)
			{
				Point val10 = Project(FZYvp8mUEU8.X2, FZYvp8mUEU8.Y2, FZYvp8mUEU8.Z2);
				O8fjCLodLYi(val10.X, val10.Y, solidColorBrush, "Nút hở (Đầu dầm chưa liên kết với cấu kiện khác)");
			}
		}
		foreach (AnalyticalPreviewArea item12 in list3)
		{
			foreach (XYZ mCVvp1Dbnp4 in item12.Points)
			{
				if (Enumerable.Count(list5, (XYZ n) => !(rtajLV9Ocg5(mCVvp1Dbnp4.X, mCVvp1Dbnp4.Y, n.X, n.Y) >= BMHvp23sNW0) && Math.Abs(mCVvp1Dbnp4.Z - n.Z) < 0.5) != 0)
				{
					continue;
				}
				bool flag5 = false;
				foreach (XYZ item13 in list5)
				{
					double num20 = rtajLV9Ocg5(mCVvp1Dbnp4.X, mCVvp1Dbnp4.Y, item13.X, item13.Y);
					if (num20 > BMHvp23sNW0 && num20 <= KqFvpfCKeuS && !(Math.Abs(mCVvp1Dbnp4.Z - item13.Z) >= 0.5))
					{
						flag5 = true;
						break;
					}
				}
				if (flag5)
				{
					Point val11 = Project(mCVvp1Dbnp4.X, mCVvp1Dbnp4.Y, mCVvp1Dbnp4.Z);
					O8fjCLodLYi(val11.X, val11.Y, solidColorBrush2, "Đỉnh sàn hở (Góc sàn chưa liên kết dầm hoặc cột)");
				}
			}
			for (int num21 = 0; num21 < item12.Points.Count; num21++)
			{
				XYZ c = item12.Points[num21];
				XYZ d = item12.Points[(num21 + 1) % item12.Points.Count];
				bool flag6 = false;
				double num22 = double.MaxValue;
				foreach (AnalyticalPreviewArea item14 in list4)
				{
					if (Enumerable.Count(item14.Points, (XYZ pt) =>
					{
						if (!(rtajLV9Ocg5(pt.X, pt.Y, c.X, c.Y) >= BMHvp23sNW0) && !(Math.Abs(pt.Z - c.Z) >= 0.5))
						{
							return true;
						}
						return !(rtajLV9Ocg5(pt.X, pt.Y, d.X, d.Y) >= BMHvp23sNW0) && Math.Abs(pt.Z - d.Z) < 0.5;
					}) < 2)
					{
						if (Enumerable.Count(item14.Points, (XYZ pt) => (!(rtajLV9Ocg5(pt.X, pt.Y, c.X, c.Y) >= KqFvpfCKeuS) && !(Math.Abs(pt.Z - c.Z) >= 0.5)) || (!(rtajLV9Ocg5(pt.X, pt.Y, d.X, d.Y) >= KqFvpfCKeuS) && Math.Abs(pt.Z - d.Z) < 0.5)) >= 2)
						{
							double num23 = (vgPjCs5RKAk(item14.Points[0], c, d) + vgPjCs5RKAk(item14.Points[item14.Points.Count - 1], c, d)) / 2.0;
							if (num23 < num22)
							{
								num22 = num23;
							}
						}
						continue;
					}
					flag6 = true;
					break;
				}
				if (!flag6)
				{
					double num24 = Distance(c.X, c.Y, c.Z, d.X, d.Y, d.Z);
					if (num24 > 0.05)
					{
						foreach (AnalyticalPreviewFrame item15 in list)
						{
							XYZ xYZ5 = new XYZ(item15.X1, item15.Y1, item15.Z1);
							XYZ xYZ6 = new XYZ(item15.X2, item15.Y2, item15.Z2);
							double num25 = vgPjCs5RKAk(xYZ5, c, d);
							double num26 = vgPjCs5RKAk(xYZ6, c, d);
							double num27 = (num25 + num26) / 2.0;
							double num28 = uyLjCUQHNYp(xYZ5 - c, d - c);
							double num29 = uyLjCUQHNYp(xYZ6 - c, d - c);
							double val12 = num28 / (num24 * num24);
							double val13 = num29 / (num24 * num24);
							double num30 = Math.Min(val12, val13);
							if (Math.Max(val12, val13) > 0.1 && num30 < 0.9)
							{
								if (!(num27 >= BMHvp23sNW0) && Math.Abs(xYZ5.Z - c.Z) < 0.5)
								{
									flag6 = true;
									break;
								}
								if (num27 <= KqFvpfCKeuS && Math.Abs(xYZ5.Z - c.Z) < 0.5 && num27 < num22)
								{
									num22 = num27;
								}
							}
						}
					}
				}
				if (!flag6)
				{
					Point val14 = Project(c.X, c.Y, c.Z);
					Point val15 = Project(d.X, d.Y, d.Z);
					if (!(num22 <= KqFvpfCKeuS))
					{
						System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
						line.X1 = val14.X;
						line.Y1 = val14.Y;
						line.X2 = val15.X;
						line.Y2 = val15.Y;
						line.Stroke = solidColorBrush;
						line.StrokeThickness = 3.5 / num;
						line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 2.0 });
						line.IsHitTestVisible = true;
						line.ToolTip = "Biên sàn tự do (Cạnh sàn chưa có dầm hoặc vách đỡ)";
						line.Cursor = Cursors.Help;
						System.Windows.Shapes.Line element = line;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
					}
					else
					{
						System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
						line.X1 = val14.X;
						line.Y1 = val14.Y;
						line.X2 = val15.X;
						line.Y2 = val15.Y;
						line.Stroke = solidColorBrush2;
						line.StrokeThickness = 3.5 / num;
						line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 2.0 });
						line.IsHitTestVisible = true;
						line.ToolTip = $"Cạnh sàn chưa liên kết khít dầm (Hở {Math.Round(num22 * 1000.0, 1)} mm)";
						line.Cursor = Cursors.Help;
						System.Windows.Shapes.Line element2 = line;
						((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
					}
				}
			}
		}
	}

	private bool Pa9jCnHQEUu(XYZ xyz_15, XYZ xyz_16, List<AnalyticalPreviewFrame> list_13, List<AnalyticalPreviewArea> list_14)
	{
		double num = Distance(xyz_15.X, xyz_15.Y, xyz_15.Z, xyz_16.X, xyz_16.Y, xyz_16.Z);
		if (num >= 0.1)
		{
			foreach (AnalyticalPreviewFrame item in list_13)
			{
				XYZ xYZ = new XYZ(item.X1, item.Y1, item.Z1);
				XYZ xYZ2 = new XYZ(item.X2, item.Y2, item.Z2);
				double num2 = vgPjCs5RKAk(xYZ, xyz_15, xyz_16);
				double num3 = vgPjCs5RKAk(xYZ2, xyz_15, xyz_16);
				if (num2 < 0.05 && num3 < 0.05)
				{
					double num4 = uyLjCUQHNYp(xYZ - xyz_15, xyz_16 - xyz_15);
					double num5 = uyLjCUQHNYp(xYZ2 - xyz_15, xyz_16 - xyz_15);
					double val = num4 / (num * num);
					double val2 = num5 / (num * num);
					double num6 = Math.Min(val, val2);
					if (Math.Max(val, val2) > 0.1 && !(num6 >= 0.9))
					{
						return true;
					}
				}
			}
			foreach (AnalyticalPreviewArea item2 in list_14)
			{
				if (Enumerable.Count(item2.Points, (XYZ pt) => !(Distance(pt.X, pt.Y, pt.Z, xyz_15.X, xyz_15.Y, xyz_15.Z) >= 0.05) || Distance(pt.X, pt.Y, pt.Z, xyz_16.X, xyz_16.Y, xyz_16.Z) < 0.05) >= 2)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	private double vgPjCs5RKAk(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17)
	{
		double num = xyz_17.X - xyz_16.X;
		double num2 = xyz_17.Y - xyz_16.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = ((xyz_15.X - xyz_16.X) * num + (xyz_15.Y - xyz_16.Y) * num2) / num3;
			double num5 = xyz_16.X + num4 * num;
			double num6 = xyz_16.Y + num4 * num2;
			return Math.Sqrt(Math.Pow(xyz_15.X - num5, 2.0) + Math.Pow(xyz_15.Y - num6, 2.0));
		}
		return Distance(xyz_15.X, xyz_15.Y, xyz_15.Z, xyz_16.X, xyz_16.Y, xyz_16.Z);
	}

	private double WlHjCH2u0PY(XYZ xyz_15, XYZ xyz_16, XYZ xyz_17)
	{
		double num = xyz_17.X - xyz_16.X;
		double num2 = xyz_17.Y - xyz_16.Y;
		double num3 = xyz_17.Z - xyz_16.Z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 >= 1E-06)
		{
			double val = ((xyz_15.X - xyz_16.X) * num + (xyz_15.Y - xyz_16.Y) * num2 + (xyz_15.Z - xyz_16.Z) * num3) / num4;
			val = Math.Max(0.0, Math.Min(1.0, val));
			double x = xyz_16.X + val * num;
			double y = xyz_16.Y + val * num2;
			double z = xyz_16.Z + val * num3;
			return Distance(xyz_15.X, xyz_15.Y, xyz_15.Z, x, y, z);
		}
		return Distance(xyz_15.X, xyz_15.Y, xyz_15.Z, xyz_16.X, xyz_16.Y, xyz_16.Z);
	}

	private double uyLjCUQHNYp(XYZ xyz_15, XYZ xyz_16)
	{
		return xyz_15.X * xyz_16.X + xyz_15.Y * xyz_16.Y;
	}

	private void O8fjCLodLYi(double double_12, double double_13, Brush brush_13, string string_3)
	{
		double num = CanvasScaleTransform.ScaleX;
		if (num <= 0.001)
		{
			num = 1.0;
		}
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 8.0 / num,
			Height = 8.0 / num,
			Fill = brush_13,
			Stroke = Brushes.White,
			StrokeThickness = 1.0 / num,
			ToolTip = string_3,
			Cursor = Cursors.Help
		};
		Canvas.SetLeft(element, double_12 - 4.0 / num);
		Canvas.SetTop(element, double_13 - 4.0 / num);
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
	}

	private void EeHjCCnBmZh(Element element_0, ElementId elementId_0)
	{
		if (element_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.LEVEL_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(elementId_0);
				return;
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("[SetLevel] Set LEVEL_PARAM failed: " + ex.Message);
		}
		try
		{
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(elementId_0);
				return;
			}
		}
		catch (Exception ex2)
		{
			Trace.WriteLine("[SetLevel] Set FAMILY_LEVEL_PARAM failed: " + ex2.Message);
		}
		try
		{
			Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
			if (parameter3 != null && !parameter3.IsReadOnly)
			{
				parameter3.Set(elementId_0);
			}
		}
		catch (Exception ex3)
		{
			Trace.WriteLine("[SetLevel] Set FAMILY_BASE_LEVEL_PARAM failed: " + ex3.Message);
		}
	}

	private void cIljCiPRxbJ(double double_12, double double_13, Brush brush_13)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		double num = CanvasScaleTransform.ScaleX;
		if (!(num > 0.001))
		{
			num = 1.0;
		}
		System.Windows.Shapes.Path path = new System.Windows.Shapes.Path
		{
			Stroke = brush_13,
			StrokeThickness = 1.5 / num,
			IsHitTestVisible = false
		};
		PathGeometry pathGeometry = new PathGeometry();
		PathFigure pathFigure = new PathFigure
		{
			StartPoint = new Point(double_12, double_13)
		};
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12, double_13 + 4.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12 - 5.0 / num, double_13 + 6.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12 + 5.0 / num, double_13 + 8.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12 - 5.0 / num, double_13 + 10.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12 + 5.0 / num, double_13 + 12.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12, double_13 + 14.0 / num), isStroked: true));
		pathFigure.Segments.Add(new System.Windows.Media.LineSegment(new Point(double_12, double_13 + 18.0 / num), isStroked: true));
		pathGeometry.Figures.Add(pathFigure);
		path.Data = pathGeometry;
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(path);
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_12 - 8.0 / num,
			Y1 = double_13 + 18.0 / num,
			X2 = double_12 + 8.0 / num,
			Y2 = double_13 + 18.0 / num,
			Stroke = brush_13,
			StrokeThickness = 1.5 / num,
			IsHitTestVisible = false
		};
		((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element);
		for (int i = -6; i <= 6; i += 4)
		{
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = double_12 + (double)i / num,
				Y1 = double_13 + 18.0 / num,
				X2 = double_12 + (double)(i - 3) / num,
				Y2 = double_13 + 22.0 / num,
				Stroke = brush_13,
				StrokeThickness = 1.0 / num,
				IsHitTestVisible = false
			};
			((System.Windows.Controls.Panel)PlanCanvas).Children.Add(element2);
		}
	}

	private bool RqtjCexTntP(XYZ xyz_15, CurveLoop curveLoop_0)
	{
		if (curveLoop_0 != null)
		{
			int num = 0;
			double x = xyz_15.X;
			double y = xyz_15.Y;
			foreach (Curve item in curveLoop_0)
			{
				XYZ endPoint = item.GetEndPoint(0);
				XYZ endPoint2 = item.GetEndPoint(1);
				double x2 = endPoint.X;
				double y2 = endPoint.Y;
				double x3 = endPoint2.X;
				double y3 = endPoint2.Y;
				if (y2 > y != y3 > y && x < (x3 - x2) * (y - y2) / (y3 - y2) + x2)
				{
					num++;
				}
			}
			return num % 2 != 0;
		}
		return false;
	}

	private double JlVjClwDbfE(XYZ xyz_15, CurveLoop curveLoop_0)
	{
		double num = double.MaxValue;
		foreach (Curve item in curveLoop_0)
		{
			XYZ endPoint = item.GetEndPoint(0);
			XYZ endPoint2 = item.GetEndPoint(1);
			double num2 = fCajLnrB7pB(xyz_15, endPoint, endPoint2);
			if (num2 < num)
			{
				num = num2;
			}
		}
		return num;
	}

	public bool hpljCMQvQAe(Document document_1)
	{
		if (Hr3jijBlUOj.IsValidObject)
		{
			return document_1.Equals(Hr3jijBlUOj);
		}
		return false;
	}

	private Level gfcjC9fqm2f(ElementId elementId_0, Element element_0)
	{
		Element element = ((!(elementId_0 != ElementId.InvalidElementId)) ? null : Hr3jijBlUOj.GetElement(elementId_0));
		if (element != null)
		{
			Parameter parameter = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
			Level level = ((parameter == null || !parameter.HasValue) ? null : (Hr3jijBlUOj.GetElement(parameter.AsElementId()) as Level));
			if (level != null)
			{
				return level;
			}
			if (Hr3jijBlUOj.GetElement(element.LevelId) is Level result)
			{
				return result;
			}
		}
		return Hr3jijBlUOj.GetElement(element_0.LevelId) as Level;
	}

	private void K7qjCxnIU6j()
	{
		double mmsvpA5LUpt = aS0jiJwxQyR?.Elevation ?? 0.0;
		PUFji3JCP2E.RemoveAll((AnalyticalPreviewStory s) => s.IsVirtual);
		IOrderedEnumerable<double> ienumerable_ = from z in BawjiNh0XS1.Where((AnalyticalPreviewFrame m) => m.FrameType == "Beam").SelectMany((AnalyticalPreviewFrame m) => new double[2] { m.Z1, m.Z2 }).Concat(from p in zT6jickwuw6
				where p.AreaType != "Wall" && p.Points.Count > 0 && p.Points.All((XYZ v) => Math.Abs(v.Z - p.Points[0].Z) < 0.001)
				select p.Points[0].Z)
			orderby z
			select z;
		using (List<double>.Enumerator enumerator = GridSnapHelper.LWVjlPt6XQ3(PUFji3JCP2E.Select((AnalyticalPreviewStory s) => s.Elevation), ienumerable_, 0.001).GetEnumerator())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
			object obj2;
			double value;
			AnalyticalPreviewStory analyticalPreviewStory2;
			double uFuvptgicnx;
			List<AnalyticalPreviewStory> pUFji3JCP2E;
			for (; enumerator.MoveNext(); defaultInterpolatedStringHandler.AppendFormatted((string?)obj2), defaultInterpolatedStringHandler.AppendLiteral(" "), defaultInterpolatedStringHandler.AppendFormatted(value, "+0;-0;0"), defaultInterpolatedStringHandler.AppendLiteral(" mm [ảo]"), analyticalPreviewStory2.Name = defaultInterpolatedStringHandler.ToStringAndClear(), analyticalPreviewStory2.Elevation = uFuvptgicnx, analyticalPreviewStory2.IsVirtual = true, pUFji3JCP2E.Add(analyticalPreviewStory2))
			{
				uFuvptgicnx = enumerator.Current;
				AnalyticalPreviewFrame? analyticalPreviewFrame = BawjiNh0XS1.FirstOrDefault((AnalyticalPreviewFrame m) =>
				{
					if (!(m.FrameType == "Beam"))
					{
						return false;
					}
					return Math.Abs(m.Z1 - uFuvptgicnx) < 0.001 || Math.Abs(m.Z2 - uFuvptgicnx) < 0.001;
				});
				object obj;
				if (analyticalPreviewFrame != null)
				{
					obj = analyticalPreviewFrame.LevelName;
					if (obj != null)
					{
						goto IL_0152;
					}
				}
				else
				{
					obj = null;
				}
				obj = zT6jickwuw6.FirstOrDefault((AnalyticalPreviewArea p) => p.Points.Any((XYZ v) => Math.Abs(v.Z - uFuvptgicnx) < 0.001))?.LevelName;
				goto IL_0152;
				IL_0152:
				string BXMvtnslTcU = (string)obj;
				AnalyticalPreviewStory analyticalPreviewStory = PUFji3JCP2E.FirstOrDefault((AnalyticalPreviewStory s) => !s.IsVirtual && !s.IsBase && s.Name == BXMvtnslTcU);
				value = (uFuvptgicnx - (analyticalPreviewStory?.Elevation ?? 0.0)) * 1000.0;
				pUFji3JCP2E = PUFji3JCP2E;
				analyticalPreviewStory2 = new AnalyticalPreviewStory();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
				if (analyticalPreviewStory == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = analyticalPreviewStory.Name;
					if (obj2 != null)
					{
						continue;
					}
				}
				obj2 = "Cao độ";
			}
		}
		PUFji3JCP2E.Sort((AnalyticalPreviewStory a, AnalyticalPreviewStory b) => a.Elevation.CompareTo(b.Elevation));
		for (int num = 1; num < PUFji3JCP2E.Count; num++)
		{
			PUFji3JCP2E[num].Height = PUFji3JCP2E[num].Elevation - PUFji3JCP2E[num - 1].Elevation;
		}
		aS0jiJwxQyR = PUFji3JCP2E.OrderBy((AnalyticalPreviewStory s) => Math.Abs(s.Elevation - mmsvpA5LUpt)).FirstOrDefault();
		q7yjHdfBZmd();
	}

	private void NENjCm6fWJH(object sender, MouseButtonEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Middle)
		{
			return;
		}
		if (e.ClickCount != 2)
		{
			zWWjif7saOy = true;
			QjGjiIx9eZ7 = true;
			VyHji2b3vE5 = e.GetPosition((UIElement)sender);
			OZRjUlgREhD(out var double_, out var double_2, out var double_3);
			VPLjeuYYE4H = new XYZ(double_, double_2, double_3);
			if (tW0jivmNgcQ is AnalyticalPreviewFrame analyticalPreviewFrame)
			{
				VPLjeuYYE4H = new XYZ((analyticalPreviewFrame.X1 + analyticalPreviewFrame.X2) / 2.0, (analyticalPreviewFrame.Y1 + analyticalPreviewFrame.Y2) / 2.0, (analyticalPreviewFrame.Z1 + analyticalPreviewFrame.Z2) / 2.0);
			}
			else if (tW0jivmNgcQ is AnalyticalPreviewArea analyticalPreviewArea && analyticalPreviewArea.Points.Count > 0)
			{
				VPLjeuYYE4H = new XYZ(analyticalPreviewArea.Points.Average((XYZ v) => v.X), analyticalPreviewArea.Points.Average((XYZ v) => v.Y), analyticalPreviewArea.Points.Average((XYZ v) => v.Z));
			}
			((UIElement)sender).CaptureMouse();
			e.Handled = true;
		}
		else
		{
			N67jUfG7eXI();
			e.Handled = true;
		}
	}

	private void zDbjCjvLQNC(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			zWWjif7saOy = false;
			((UIElement)sender).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void HAqjCNOU2qR(object sender, MouseEventArgs e)
	{
		zWWjif7saOy = false;
		LB8jiEnZGqD = false;
	}

	private bool cdVjCcFfL81(KeyEventArgs keyEventArgs_0)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		if (!keyEventArgs_0.Handled)
		{
			if (!(Keyboard.FocusedElement is System.Windows.Controls.TextBox) || (int)keyEventArgs_0.Key == 13)
			{
				if ((int)keyEventArgs_0.Key != 92)
				{
					if ((int)keyEventArgs_0.Key != 97)
					{
						if ((int)keyEventArgs_0.Key != 98 || ChkSnapGrid == null)
						{
							if ((int)keyEventArgs_0.Key != 3 || ypQjiSDGW5C == EditMode.None || o2Jje7CswPA == null)
							{
								if ((int)keyEventArgs_0.Key != 6 || ypQjiSDGW5C != EditMode.DrawBeam || usDjizxubpO.Count != 1 || FGbjiYxQL55 == null)
								{
									if ((int)keyEventArgs_0.Key != 13 || usDjizxubpO.Count <= 0 || (ypQjiSDGW5C != EditMode.DrawBeam && ypQjiSDGW5C != EditMode.DrawPanel && ypQjiSDGW5C != EditMode.SplitSlab))
									{
										if ((int)keyEventArgs_0.Key != 13 || ypQjiSDGW5C != EditMode.MovePanel || XWkji8hEaXi == null)
										{
											return false;
										}
										XWkji8hEaXi = null;
										iOmji5jkX8i = null;
										((TextBlock)TxtStatus).Text = "Đã hủy điểm cơ sở. Click chọn lại ĐIỂM CƠ SỞ để di chuyển sàn.";
										t6XjUVaN6Vx();
										keyEventArgs_0.Handled = true;
										return true;
									}
									usDjizxubpO.Clear();
									FGbjiYxQL55 = null;
									IAXjeOnXdV5 = null;
									ToOjiFYr546 = SnapType.None;
									((TextBlock)TxtStatus).Text = "Đã hủy bước vẽ. Chọn điểm đầu mới hoặc nhấn Esc lần nữa để thoát lệnh.";
									t6XjUVaN6Vx();
									keyEventArgs_0.Handled = true;
									return true;
								}
								CP4jLfODnlf(FGbjiYxQL55);
								keyEventArgs_0.Handled = true;
								return true;
							}
							Vyrjeqkfycn++;
						}
						else
						{
							((System.Windows.Controls.Primitives.ToggleButton)ChkSnapGrid).IsChecked = ((System.Windows.Controls.Primitives.ToggleButton)ChkSnapGrid).IsChecked != true;
						}
					}
					else
					{
						((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked = ((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked != true;
					}
				}
				else
				{
					((System.Windows.Controls.Primitives.ToggleButton)ChkObjectSnap).IsChecked = ((System.Windows.Controls.Primitives.ToggleButton)ChkObjectSnap).IsChecked != true;
				}
				if (o2Jje7CswPA != null)
				{
					FGbjiYxQL55 = VRfjC3nAqSK(o2Jje7CswPA);
				}
				t6XjUVaN6Vx();
				keyEventArgs_0.Handled = true;
				return true;
			}
			return true;
		}
		return true;
	}

	private void PsejCTKITw4(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key != 6)
		{
			return;
		}
		e.Handled = true;
		if (usDjizxubpO.Count != 1 || FGbjiYxQL55 == null || !double.TryParse(((System.Windows.Controls.TextBox)TxtBeamLength).Text, out var result) || double.IsNaN(result) || double.IsInfinity(result) || !(result > 1.0))
		{
			((TextBlock)TxtStatus).Text = "Chọn điểm đầu, rê chuột định hướng rồi nhập chiều dài lớn hơn 1 mm.";
			return;
		}
		XYZ xYZ = FGbjiYxQL55 - usDjizxubpO[0];
		if (xYZ.GetLength() >= 1E-08)
		{
			CP4jLfODnlf(usDjizxubpO[0] + xYZ.Normalize() * (result / 1000.0));
			((System.Windows.Controls.TextBox)TxtBeamLength).Clear();
			((UIElement)CanvasContainer).Focus();
			Keyboard.ClearFocus();
		}
	}

	private XYZ VRfjC3nAqSK(XYZ xyz_15)
	{
		if (o2Jje7CswPA == null || !((xyz_15 - o2Jje7CswPA).GetLength() * UJeji6cgZtD <= 3.0))
		{
			Vyrjeqkfycn = 0;
		}
		o2Jje7CswPA = xyz_15;
		ToOjiFYr546 = SnapType.None;
		XYZ PQxvtUoWRRV = xyz_15;
		XYZ AI6vtiNKoDg = usDjizxubpO.LastOrDefault() ?? XWkji8hEaXi;
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked == true && AI6vtiNKoDg != null)
		{
			PQxvtUoWRRV = ((Math.Abs(PQxvtUoWRRV.X - AI6vtiNKoDg.X) < Math.Abs(PQxvtUoWRRV.Y - AI6vtiNKoDg.Y)) ? new XYZ(AI6vtiNKoDg.X, PQxvtUoWRRV.Y, PQxvtUoWRRV.Z) : new XYZ(PQxvtUoWRRV.X, AI6vtiNKoDg.Y, PQxvtUoWRRV.Z));
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkObjectSnap).IsChecked != true)
		{
			return IAXjeOnXdV5 = PQxvtUoWRRV;
		}
		double pk7vtCIStb6 = 12.0 / Math.Max(UJeji6cgZtD, 1E-08);
		List<fXC48pvYg3OgmHkTWRhs> v7YvtedCVuh = new List<fXC48pvYg3OgmHkTWRhs>();
		Action<XYZ, SnapType> action = (XYZ p, SnapType type) =>
		{
			if (GridSnapHelper.ek4jlZyYHql(p.Z, PQxvtUoWRRV.Z, 0.001))
			{
				double num13 = rtajLV9Ocg5(PQxvtUoWRRV.X, PQxvtUoWRRV.Y, p.X, p.Y);
				if (num13 <= pk7vtCIStb6 && (((System.Windows.Controls.Primitives.ToggleButton)ChkOrtho).IsChecked != true || AI6vtiNKoDg == null || !(Math.Min(Math.Abs(p.X - AI6vtiNKoDg.X), Math.Abs(p.Y - AI6vtiNKoDg.Y)) > 1E-07)) && !v7YvtedCVuh.Any((fXC48pvYg3OgmHkTWRhs c) => c.Type == type && c.Point.DistanceTo(p) < 1E-07))
				{
					v7YvtedCVuh.Add(new fXC48pvYg3OgmHkTWRhs
					{
						Point = p,
						Type = type,
						Distance = num13
					});
				}
			}
		};
		List<Tuple<XYZ, XYZ>> list = new List<Tuple<XYZ, XYZ>>();
		foreach (AnalyticalPreviewFrame item5 in BawjiNh0XS1)
		{
			if (LB8jiEnZGqD && item5 == WurjioCglmH)
			{
				continue;
			}
			if (item5.FrameType == "Column" && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked == true)
			{
				if (PQxvtUoWRRV.Z < Math.Min(item5.Z1, item5.Z2) - 0.001 || PQxvtUoWRRV.Z > Math.Max(item5.Z1, item5.Z2) + 0.001)
				{
					continue;
				}
				double num = ((Math.Abs(item5.Z2 - item5.Z1) >= 1E-09) ? ((PQxvtUoWRRV.Z - item5.Z1) / (item5.Z2 - item5.Z1)) : 0.0);
				action(new XYZ(item5.X1 + num * (item5.X2 - item5.X1), item5.Y1 + num * (item5.Y2 - item5.Y1), PQxvtUoWRRV.Z), SnapType.Column);
			}
			if (!(item5.FrameType != "Beam") && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked == true)
			{
				XYZ xYZ = new XYZ(item5.X1, item5.Y1, item5.Z1);
				XYZ xYZ2 = new XYZ(item5.X2, item5.Y2, item5.Z2);
				action(xYZ, SnapType.Endpoint);
				action(xYZ2, SnapType.Endpoint);
				action((xYZ + xYZ2) / 2.0, SnapType.Midpoint);
				if (Math.Abs(xYZ.Z - PQxvtUoWRRV.Z) < 0.001 && Math.Abs(xYZ2.Z - PQxvtUoWRRV.Z) < 0.001)
				{
					list.Add(Tuple.Create(xYZ, xYZ2));
				}
			}
		}
		foreach (AnalyticalPreviewArea item6 in zT6jickwuw6)
		{
			if ((item6 == uXhjiWAuCgW && XWkji8hEaXi != null) || item6 == CfSjiOagaYD || ((item6.AreaType == "Wall") ? (((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked != true) : (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked != true)))
			{
				continue;
			}
			for (int num2 = 0; num2 < item6.Points.Count; num2++)
			{
				XYZ xYZ3 = item6.Points[num2];
				XYZ xYZ4 = item6.Points[(num2 + 1) % item6.Points.Count];
				action(xYZ3, SnapType.Endpoint);
				action((xYZ3 + xYZ4) / 2.0, SnapType.Midpoint);
				if (!(Math.Abs(xYZ3.Z - PQxvtUoWRRV.Z) >= 0.001) && Math.Abs(xYZ4.Z - PQxvtUoWRRV.Z) < 0.001)
				{
					list.Add(Tuple.Create(xYZ3, xYZ4));
				}
			}
		}
		foreach (XYZ item7 in usDjizxubpO)
		{
			action(item7, SnapType.Endpoint);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked == true && (ChkSnapGrid == null || ((System.Windows.Controls.Primitives.ToggleButton)ChkSnapGrid).IsChecked == true))
		{
			List<AnalyticalPreviewGrid> list2 = veIjiT3A97L.Where((AnalyticalPreviewGrid g) => g.Direction == "X").ToList();
			List<AnalyticalPreviewGrid> list3 = veIjiT3A97L.Where((AnalyticalPreviewGrid g) => g.Direction == "Y").ToList();
			foreach (AnalyticalPreviewGrid item8 in list2)
			{
				if (Math.Abs(item8.Coordinate - PQxvtUoWRRV.X) > pk7vtCIStb6)
				{
					continue;
				}
				foreach (AnalyticalPreviewGrid item9 in list3)
				{
					if (!(Math.Abs(item9.Coordinate - PQxvtUoWRRV.Y) > pk7vtCIStb6))
					{
						action(new XYZ(item8.Coordinate, item9.Coordinate, PQxvtUoWRRV.Z), SnapType.Grid);
					}
				}
			}
			for (int num3 = 0; num3 < veIjiT3A97L.Count; num3++)
			{
				AnalyticalPreviewGrid analyticalPreviewGrid2 = veIjiT3A97L[num3];
				if (!(Math.Abs(analyticalPreviewGrid2.EndX - analyticalPreviewGrid2.StartX) >= 1E-06) && Math.Abs(analyticalPreviewGrid2.EndY - analyticalPreviewGrid2.StartY) < 1E-06)
				{
					continue;
				}
				for (int num4 = num3 + 1; num4 < veIjiT3A97L.Count; num4++)
				{
					AnalyticalPreviewGrid analyticalPreviewGrid3 = veIjiT3A97L[num4];
					if ((Math.Abs(analyticalPreviewGrid3.EndX - analyticalPreviewGrid3.StartX) >= 1E-06 || !(Math.Abs(analyticalPreviewGrid3.EndY - analyticalPreviewGrid3.StartY) < 1E-06)) && GridSnapHelper.bQXjlJMTuJD(analyticalPreviewGrid2.StartX, analyticalPreviewGrid2.StartY, analyticalPreviewGrid2.EndX, analyticalPreviewGrid2.EndY, analyticalPreviewGrid3.StartX, analyticalPreviewGrid3.StartY, analyticalPreviewGrid3.EndX, analyticalPreviewGrid3.EndY, out var double_, out var double_2) && rtajLV9Ocg5(PQxvtUoWRRV.X, PQxvtUoWRRV.Y, double_, double_2) <= pk7vtCIStb6)
					{
						action(new XYZ(double_, double_2, PQxvtUoWRRV.Z), SnapType.Grid);
					}
				}
			}
			foreach (AnalyticalPreviewGrid item10 in veIjiT3A97L)
			{
				if (!(item10.Direction == "X") || !(Math.Abs(item10.Coordinate - PQxvtUoWRRV.X) <= pk7vtCIStb6))
				{
					if (!(item10.Direction == "Y") || !(Math.Abs(item10.Coordinate - PQxvtUoWRRV.Y) <= pk7vtCIStb6))
					{
						if (Math.Abs(item10.EndX - item10.StartX) <= 1E-06 && !(Math.Abs(item10.EndY - item10.StartY) > 1E-06))
						{
							continue;
						}
						double num5 = item10.EndX - item10.StartX;
						double num6 = item10.EndY - item10.StartY;
						double num7 = num5 * num5 + num6 * num6;
						if (num7 > 1E-08)
						{
							double val = ((PQxvtUoWRRV.X - item10.StartX) * num5 + (PQxvtUoWRRV.Y - item10.StartY) * num6) / num7;
							XYZ xYZ5 = new XYZ(item10.StartX + Math.Max(0.0, Math.Min(1.0, val)) * num5, item10.StartY + Math.Max(0.0, Math.Min(1.0, val)) * num6, PQxvtUoWRRV.Z);
							if (rtajLV9Ocg5(PQxvtUoWRRV.X, PQxvtUoWRRV.Y, xYZ5.X, xYZ5.Y) <= pk7vtCIStb6)
							{
								action(xYZ5, SnapType.GridLine);
							}
						}
					}
					else
					{
						action(new XYZ(PQxvtUoWRRV.X, item10.Coordinate, PQxvtUoWRRV.Z), SnapType.GridLine);
					}
				}
				else
				{
					action(new XYZ(item10.Coordinate, PQxvtUoWRRV.Y, PQxvtUoWRRV.Z), SnapType.GridLine);
				}
			}
		}
		List<Tuple<XYZ, XYZ>> list4 = list.Where((Tuple<XYZ, XYZ> s) => !(PQxvtUoWRRV.X < Math.Min(s.Item1.X, s.Item2.X) - pk7vtCIStb6) && PQxvtUoWRRV.X <= Math.Max(s.Item1.X, s.Item2.X) + pk7vtCIStb6 && PQxvtUoWRRV.Y >= Math.Min(s.Item1.Y, s.Item2.Y) - pk7vtCIStb6 && PQxvtUoWRRV.Y <= Math.Max(s.Item1.Y, s.Item2.Y) + pk7vtCIStb6).ToList();
		for (int num8 = 0; num8 < list4.Count; num8++)
		{
			XYZ item = list4[num8].Item1;
			XYZ item2 = list4[num8].Item2;
			double num9 = item2.X - item.X;
			double num10 = item2.Y - item.Y;
			double num11 = num9 * num9 + num10 * num10;
			if (!(num11 >= 1E-12))
			{
				continue;
			}
			double val2 = ((PQxvtUoWRRV.X - item.X) * num9 + (PQxvtUoWRRV.Y - item.Y) * num10) / num11;
			action(item + Math.Max(0.0, Math.Min(1.0, val2)) * (item2 - item), SnapType.Nearest);
			if (AI6vtiNKoDg != null)
			{
				val2 = ((AI6vtiNKoDg.X - item.X) * num9 + (AI6vtiNKoDg.Y - item.Y) * num10) / num11;
				if (val2 >= 0.0 && val2 <= 1.0)
				{
					action(item + val2 * (item2 - item), SnapType.Perpendicular);
				}
			}
			for (int num12 = num8 + 1; num12 < list4.Count; num12++)
			{
				XYZ item3 = list4[num12].Item1;
				XYZ item4 = list4[num12].Item2;
				if (GridSnapHelper.bQXjlJMTuJD(item.X, item.Y, item2.X, item2.Y, item3.X, item3.Y, item4.X, item4.Y, out var double_3, out var double_4))
				{
					action(new XYZ(double_3, double_4, PQxvtUoWRRV.Z), SnapType.Intersection);
				}
			}
		}
		List<fXC48pvYg3OgmHkTWRhs> list5 = (from c in v7YvtedCVuh
			orderby crkjiUErTxx(c.Type), c.Distance
			select c).ToList();
		if (list5.Count != 0)
		{
			fXC48pvYg3OgmHkTWRhs fXC48pvYg3OgmHkTWRhs2 = list5[Vyrjeqkfycn % list5.Count];
			ToOjiFYr546 = fXC48pvYg3OgmHkTWRhs2.Type;
			return IAXjeOnXdV5 = fXC48pvYg3OgmHkTWRhs2.Point;
		}
		return IAXjeOnXdV5 = PQxvtUoWRRV;
	}

	private void c8XjCZ1rYki(DrawingContext drawingContext_0)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (ypQjiSDGW5C != EditMode.None && ToOjiFYr546 != SnapType.None && IAXjeOnXdV5 != null && !zWWjif7saOy)
		{
			Point val = Project(IAXjeOnXdV5.X, IAXjeOnXdV5.Y, IAXjeOnXdV5.Z);
			drawingContext_0.DrawRectangle(null, new Pen(Brushes.LimeGreen, 1.5), new Rect(val.X - 5.0, val.Y - 5.0, 10.0, 10.0));
			cajjUslZ817(drawingContext_0, ToOjiFYr546 switch
			{
				SnapType.Column => "Tim cột", 
				SnapType.Intersection => "Giao điểm", 
				SnapType.Endpoint => "Đầu mút", 
				SnapType.Midpoint => "Trung điểm", 
				SnapType.Grid => "Giao trục", 
				SnapType.GridLine => "Đường trục", 
				SnapType.Perpendicular => "Vuông góc", 
				_ => "Gần nhất", 
			}, val.X + 45.0, val.Y - 15.0, Brushes.LimeGreen);
		}
	}

	private void LtpjCPSSGFd(object sender, RoutedEventArgs e)
	{
		if (BawjiNh0XS1 != null && IsLoaded)
		{
			t6XjUVaN6Vx();
		}
	}

	private void ck2jCRAcQOC(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (BawjiNh0XS1 != null && IsLoaded)
		{
			t6XjUVaN6Vx();
		}
	}

	private void SkpjCJHfOnp()
	{
		Ur1jegfHBpG.Clear();
		ibejea37bgT.Clear();
		OwyjeKeo1In.Clear();
		dOLje4WB8Ae = null;
		t9fjeoMLDLB = null;
		SyEjeElfYiS = 0;
		using Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Coarse,
			ComputeReferences = false
		};
		foreach (Element item in new AnalyticalModelCreationService(Hr3jijBlUOj).zoHjnRm3VyN(UQwjiZRUoZy))
		{
			if (Ur1jegfHBpG.Count < 200000)
			{
				try
				{
					int count = Ur1jegfHBpG.Count;
					using (GeometryElement geometryElement_ = item.get_Geometry(options))
					{
						UVUjCDk8eV5(geometryElement_, Autodesk.Revit.DB.Transform.Identity);
					}
					double num = double.PositiveInfinity;
					double num2 = double.NegativeInfinity;
					for (int i = count; i < Ur1jegfHBpG.Count; i++)
					{
						ibejea37bgT[Ur1jegfHBpG[i]] = (BuiltInCategory)item.Category.Id.bqynAg4Pog4();
						Point3D[] array = Ur1jegfHBpG[i];
						for (int j = 0; j < array.Length; j++)
						{
							Point3D point3D = array[j];
							num = Math.Min(num, point3D.Z);
							num2 = Math.Max(num2, point3D.Z);
						}
					}
					if (num <= num2)
					{
						OwyjeKeo1In[item.Id.bqynAg4Pog4()] = Tuple.Create(num, num2);
					}
				}
				catch (Exception ex)
				{
					SyEjeElfYiS++;
					Trace.WriteLine("Physical preview: " + item.Id?.ToString() + " " + ex.Message);
				}
			}
			else
			{
				SyEjeElfYiS++;
			}
		}
	}

	private void UVUjCDk8eV5(GeometryElement geometryElement_0, Autodesk.Revit.DB.Transform transform_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (Ur1jegfHBpG.Count >= 200000)
			{
				SyEjeElfYiS++;
				break;
			}
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Solid solid) || solid.Faces.Size <= 0)
				{
					if (item is Mesh mesh_)
					{
						miGjCb7lOUh(mesh_, transform_0);
					}
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					using Mesh mesh_2 = face.Triangulate();
					miGjCb7lOUh(mesh_2, transform_0);
				}
			}
			else
			{
				using GeometryElement geometryElement_1 = geometryInstance.GetSymbolGeometry();
				UVUjCDk8eV5(geometryElement_1, transform_0.Multiply(geometryInstance.Transform));
			}
		}
	}

	private void miGjCb7lOUh(Mesh mesh_0, Autodesk.Revit.DB.Transform transform_0)
	{
		int num = 0;
		while (true)
		{
			if (num < mesh_0.NumTriangles)
			{
				if (Ur1jegfHBpG.Count >= 200000)
				{
					break;
				}
				MeshTriangle meshTriangle = mesh_0.get_Triangle(num);
				Point3D[] array = new Point3D[3];
				for (int i = 0; i < 3; i++)
				{
					XYZ xYZ = transform_0.OfPoint(meshTriangle.get_Vertex(i));
					array[i] = new Point3D(UnitUtils.ConvertFromInternalUnits(xYZ.X, UnitTypeId.Meters), UnitUtils.ConvertFromInternalUnits(xYZ.Y, UnitTypeId.Meters), UnitUtils.ConvertFromInternalUnits(xYZ.Z, UnitTypeId.Meters));
				}
				Ur1jegfHBpG.Add(array);
				num++;
				continue;
			}
			return;
		}
		SyEjeElfYiS++;
	}

	private void e3BjCvitH55(DrawingContext drawingContext_0)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalOverlay).IsChecked != true)
		{
			return;
		}
		double num = aS0jiJwxQyR?.Elevation ?? 0.0;
		string text = $"{((Selector)CbViewMode).SelectedIndex}|{R4rjiDI5gKs?.Direction}|{num:R}|{UJeji6cgZtD:R}|{sL0jiGPw6uK:R}|{jCGjiQGvwOi:R}|{SEVjeIftBG7:R}|{n9bjeyGxQ3F:R}|{IR2jiXxPJWp:R}|{gVSji0MAFQ6:R}|{NO9je1DjfCu}|{((RangeBase)PhysicalOpacity).Value:R}|{((FrameworkElement)CanvasContainer).ActualWidth:R}|{((FrameworkElement)CanvasContainer).ActualHeight:R}";
		text += $"|{((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalBeam).IsChecked}|{((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalFloor).IsChecked}|{((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalColumn).IsChecked}|{((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalWall).IsChecked}|{((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalFoundation).IsChecked}";
		if (dOLje4WB8Ae != null && text == t9fjeoMLDLB)
		{
			drawingContext_0.DrawDrawing((Drawing)dOLje4WB8Ae);
			return;
		}
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			drawingContext.PushOpacity(((RangeBase)PhysicalOpacity).Value);
			foreach (Point3D[] item in Ur1jegfHBpG)
			{
				if (!ibejea37bgT.TryGetValue(item, out var value) || !nrtjCBnvCCa(value) || (((Selector)CbViewMode).SelectedIndex == 0 && (item.Max((Point3D p) => p.Z) < num - 0.5 || item.Min((Point3D p) => p.Z) > num + 0.001)))
				{
					continue;
				}
				Point[] array = item.Select((Point3D point3D_0) =>
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					return Project(point3D_0.X, point3D_0.Y, point3D_0.Z);
				}).ToArray();
				if (!F7MjUn0brcx(array))
				{
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						streamGeometryContext.BeginFigure(array[0], isFilled: true, isClosed: true);
						streamGeometryContext.LineTo(array[1], isStroked: true, isSmoothJoin: false);
						streamGeometryContext.LineTo(array[2], isStroked: true, isSmoothJoin: false);
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext.DrawGeometry(Brushes.LightGray, null, streamGeometry);
				}
			}
			drawingContext.Pop();
		}
		((Freezable)drawingGroup).Freeze();
		dOLje4WB8Ae = drawingGroup;
		t9fjeoMLDLB = text;
		drawingContext_0.DrawDrawing(drawingGroup);
	}

	private bool nrtjCBnvCCa(BuiltInCategory builtInCategory_0)
	{
		return builtInCategory_0 switch
		{
			BuiltInCategory.OST_StructuralFoundation => ((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalFoundation).IsChecked == true, 
			BuiltInCategory.OST_Walls => ((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalWall).IsChecked == true, 
			BuiltInCategory.OST_Floors => ((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalFloor).IsChecked == true, 
			BuiltInCategory.OST_StructuralColumns => ((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalColumn).IsChecked == true, 
			BuiltInCategory.OST_StructuralFraming => ((System.Windows.Controls.Primitives.ToggleButton)ChkPhysicalBeam).IsChecked == true, 
			_ => false, 
		};
	}

	private bool fnyjCGrNHPq(AnalyticalPreviewFrame analyticalPreviewFrame_1)
	{
		if (analyticalPreviewFrame_1.FrameType == "Column")
		{
			return ((System.Windows.Controls.Primitives.ToggleButton)ChkShowColumns).IsChecked == true;
		}
		if (!(analyticalPreviewFrame_1.FrameType == "Pile"))
		{
			return ((System.Windows.Controls.Primitives.ToggleButton)ChkShowBeams).IsChecked == true;
		}
		return ((System.Windows.Controls.Primitives.ToggleButton)ChkOptPiles).IsChecked == true;
	}

	private void N0JjChEhOlZ(DrawingContext drawingContext_0)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowNodes).IsChecked != true)
		{
			return;
		}
		List<AnalyticalPreviewFrame> list = BawjiNh0XS1.Where(fnyjCGrNHPq).ToList();
		List<AnalyticalPreviewArea> list2 = zT6jickwuw6.Where((AnalyticalPreviewArea analyticalPreviewArea_0) => (!(analyticalPreviewArea_0.AreaType == "Wall")) ? (((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked == true) : (((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked == true)).ToList();
		List<XYZ> list3 = new List<XYZ>();
		foreach (AnalyticalPreviewFrame item in list)
		{
			list3.Add(new XYZ(item.X1, item.Y1, item.Z1));
			list3.Add(new XYZ(item.X2, item.Y2, item.Z2));
		}
		foreach (AnalyticalPreviewArea item2 in list2)
		{
			foreach (XYZ point in item2.Points)
			{
				list3.Add(point);
			}
		}
		if (list3.Count == 0)
		{
			return;
		}
		List<XYZ> list4 = new List<XYZ>();
		foreach (XYZ item3 in list3)
		{
			bool flag = false;
			for (int num = 0; num < list4.Count; num++)
			{
				if (!(item3.DistanceTo(list4[num]) >= 0.015))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list4.Add(item3);
			}
		}
		double num2 = aS0jiJwxQyR?.Elevation ?? 0.0;
		bool flag2 = ((Selector)CbViewMode).SelectedIndex == 0;
		foreach (XYZ NaWvtxUcV7g in list4)
		{
			if (flag2 && Math.Abs(NaWvtxUcV7g.Z - num2) >= 0.001)
			{
				continue;
			}
			Point val = Project(NaWvtxUcV7g.X, NaWvtxUcV7g.Y, NaWvtxUcV7g.Z);
			if (F7MjUn0brcx(new Point[1] { val }))
			{
				continue;
			}
			int num3 = 0;
			foreach (AnalyticalPreviewFrame item4 in list)
			{
				XYZ xYZ = new XYZ(item4.X1, item4.Y1, item4.Z1);
				XYZ xYZ2 = new XYZ(item4.X2, item4.Y2, item4.Z2);
				if (!(NaWvtxUcV7g.DistanceTo(xYZ) >= 0.015) || NaWvtxUcV7g.DistanceTo(xYZ2) < 0.015)
				{
					num3++;
				}
				else if (WlHjCH2u0PY(NaWvtxUcV7g, xYZ, xYZ2) < 0.015)
				{
					num3++;
				}
			}
			foreach (AnalyticalPreviewArea item5 in list2)
			{
				if (!item5.Points.Any((XYZ pt) => NaWvtxUcV7g.DistanceTo(pt) < 0.015))
				{
					for (int num4 = 0; num4 < item5.Points.Count; num4++)
					{
						XYZ xyz_ = item5.Points[num4];
						XYZ xyz_2 = item5.Points[(num4 + 1) % item5.Points.Count];
						if (!(WlHjCH2u0PY(NaWvtxUcV7g, xyz_, xyz_2) >= 0.015))
						{
							num3++;
							break;
						}
					}
				}
				else
				{
					num3++;
				}
			}
			bool flag3 = num3 >= 2;
			Brush brush = ((!flag3) ? JH7jlnITH9I : ITDjezM6dPM);
			Pen pen = ((!flag3) ? QIMjlsjAjTA : HN9jlVa8U16);
			drawingContext_0.DrawEllipse(brush, pen, val, 4.5, 4.5);
		}
	}

	private void uC3jCwd6FOV()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Func<double, string> mm = (double num) => (num * 1000.0).ToString("F3", CultureInfo.InvariantCulture);
			Func<double, string> func = (double value2) => mm(UnitUtils.ConvertFromInternalUnits(value2, UnitTypeId.Meters));
			stringBuilder.AppendLine("Document=" + Hr3jijBlUOj.Title + " Time=" + DateTime.Now.ToString("O"));
			stringBuilder.AppendLine("All values in mm. Physical/analytical Z use model coordinates; Level.Elevation may use another datum.");
			foreach (Level item in new FilteredElementCollector(Hr3jijBlUOj).OfClass(typeof(Level)))
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(33, 5, stringBuilder2);
				handler.AppendLiteral("LEVEL ");
				handler.AppendFormatted(item.Id.bqynAg4Pog4());
				handler.AppendLiteral(" ");
				handler.AppendFormatted(item.Name);
				handler.AppendLiteral(": displayed=");
				handler.AppendFormatted(func(item.Elevation));
				handler.AppendLiteral(" model=");
				handler.AppendFormatted(func(item.ProjectElevation));
				handler.AppendLiteral(" delta=");
				handler.AppendFormatted(func(item.ProjectElevation - item.Elevation));
				stringBuilder3.AppendLine(ref handler);
			}
			foreach (IGrouping<int, AnalyticalPreviewElement> item2 in from e in BawjiNh0XS1.Cast<AnalyticalPreviewElement>().Concat(zT6jickwuw6)
				where e.PhysicalId != ElementId.InvalidElementId
				group e by e.PhysicalId.bqynAg4Pog4())
			{
				AnalyticalPreviewElement analyticalPreviewElement = item2.First();
				Element element = Hr3jijBlUOj.GetElement(analyticalPreviewElement.PhysicalId);
				List<double> list = item2.SelectMany((AnalyticalPreviewElement e) => (e is AnalyticalPreviewFrame analyticalPreviewFrame) ? new double[2] { analyticalPreviewFrame.Z1, analyticalPreviewFrame.Z2 } : ((AnalyticalPreviewArea)e).Points.Select((XYZ p) => p.Z)).ToList();
				if (element == null || list.Count == 0)
				{
					continue;
				}
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(25, 4, stringBuilder2);
				handler.AppendLiteral("ELEMENT ");
				handler.AppendFormatted(item2.Key);
				handler.AppendLiteral(" ");
				handler.AppendFormatted(element.Name);
				handler.AppendLiteral(": analytical=[");
				handler.AppendFormatted(mm(list.Min()));
				handler.AppendLiteral(",");
				handler.AppendFormatted(mm(list.Max()));
				handler.AppendLiteral("]");
				stringBuilder4.Append(ref handler);
				if (OwyjeKeo1In.TryGetValue(item2.Key, out var value))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(17, 2, stringBuilder2);
					handler.AppendLiteral(" physicalMesh=[");
					handler.AppendFormatted(mm(value.Item1));
					handler.AppendLiteral(",");
					handler.AppendFormatted(mm(value.Item2));
					handler.AppendLiteral("]");
					stringBuilder5.Append(ref handler);
				}
				if (element.Location is LocationCurve locationCurve)
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 2, stringBuilder2);
					handler.AppendLiteral(" locationCurve=[");
					handler.AppendFormatted(func(locationCurve.Curve.GetEndPoint(0).Z));
					handler.AppendLiteral(",");
					handler.AppendFormatted(func(locationCurve.Curve.GetEndPoint(1).Z));
					handler.AppendLiteral("]");
					stringBuilder6.Append(ref handler);
				}
				if (element is Floor floor)
				{
					Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
					if (parameter != null && parameter.HasValue)
					{
						stringBuilder.Append(" floorOffset=" + func(parameter.AsDouble()));
					}
				}
				stringBuilder.AppendLine();
			}
			string text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HtStructural_AnalyticalElevation.log");
			File.WriteAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			((FrameworkElement)TxtStatus).ToolTip = text;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Elevation diagnostics: " + ex.Message);
		}
	}

	static AnalyticalPreviewWindow()
	{
		Y3fjeCa22E2 = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, 226, 226, 233)));
		T62jeiu8TLo = whdjHpUEYLQ(new Pen(Y3fjeCa22E2, 0.8)
		{
			DashStyle = new DashStyle(new double[2] { 4.0, 4.0 }, 0.0)
		});
		W9jjeeOEHol = whdjHpUEYLQ(new Pen(Y3fjeCa22E2, 0.5)
		{
			DashStyle = new DashStyle(new double[2] { 4.0, 4.0 }, 0.0)
		});
		llcjelKsQNX = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(120, 140, 160)));
		UCfjeMdw8ZI = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 22, 22, 24)));
		bgyje9iDpZG = whdjHpUEYLQ(new Pen(llcjelKsQNX, 1.0));
		Br5jexKhK9D = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(20, 74, 159, 229)));
		wVojem1QbZ3 = whdjHpUEYLQ(new Pen(new SolidColorBrush(System.Windows.Media.Color.FromArgb(80, 74, 159, 229)), 1.2));
		wK1jejBEWbW = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, 150, 150, 160)));
		AJOjeNDXJlD = whdjHpUEYLQ(new Pen(new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 150, 150, 160)), 1.2));
		RDFjecZAwVu = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 200, byte.MaxValue)));
		Xi4jeTFrSuA = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(210, 210, 220)));
		Qmoje3cDHgv = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, 165, 0)));
		G0mjeZ5mOpB = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(60, byte.MaxValue, 120, 0)));
		uY3jePNTiqw = whdjHpUEYLQ(new Pen(new SolidColorBrush(Colors.Orange)
		{
			Opacity = 0.9
		}, 2.5));
		tB2jeRdLpMB = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)));
		o6XjeJgJdRx = whdjHpUEYLQ(new Pen(tB2jeRdLpMB, 1.8));
		dLZjeDOEMQe = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80)));
		sTnjeb7hgwX = whdjHpUEYLQ(new Pen(dLZjeDOEMQe, 1.8));
		d48jev3MXXM = whdjHpUEYLQ(new SolidColorBrush(Colors.Orange));
		cEsjeBfLxmj = whdjHpUEYLQ(new Pen(d48jev3MXXM, 3.0));
		Nx5jeGpPq88 = whdjHpUEYLQ(new Pen(Brushes.Black, 1.0));
		elNjehp34Nd = whdjHpUEYLQ(new SolidColorBrush(Colors.Yellow));
		Y4PjewfNiuA = whdjHpUEYLQ(new SolidColorBrush(Colors.Orange));
		SWVjeQLH7D0 = whdjHpUEYLQ(new SolidColorBrush(Colors.LimeGreen));
		Ekxje6XcQlq = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54)));
		hKDjerkTUky = whdjHpUEYLQ(new Pen(new SolidColorBrush(Colors.Orange), 1.5)
		{
			DashStyle = DashStyles.Dash
		});
		HQLjeXK0e7F = whdjHpUEYLQ(new Pen(new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 74, 159, 229)), 2.2)
		{
			DashStyle = DashStyles.Dash
		});
		N6Tje0lvkun = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 74, 159, 229)));
		Stjje2mGwbP = whdjHpUEYLQ(new Pen(new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 74, 159, 229)), 2.0)
		{
			DashStyle = DashStyles.Dash
		});
		N6rjefPid5F = whdjHpUEYLQ(new SolidColorBrush(System.Windows.Media.Color.FromRgb(74, 159, 229)));
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, 59, 130, 246));
		((Freezable)solidColorBrush).Freeze();
		TaZjedJ7vT8 = solidColorBrush;
		Pen pen = new Pen(new SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 130, 246)), 1.5)
		{
			DashStyle = DashStyles.Solid
		};
		((Freezable)pen).Freeze();
		TJcjeYyYHDi = pen;
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(System.Windows.Media.Color.FromArgb(38, 34, 197, 94));
		((Freezable)solidColorBrush2).Freeze();
		qRYjetdGdKl = solidColorBrush2;
		Pen pen2 = new Pen(new SolidColorBrush(System.Windows.Media.Color.FromRgb(34, 197, 94)), 1.5)
		{
			DashStyle = new DashStyle(new double[2] { 4.0, 3.0 }, 0.0)
		};
		((Freezable)pen2).Freeze();
		ci4jepXxsWL = pen2;
		SolidColorBrush solidColorBrush3 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(82, 196, 26));
		((Freezable)solidColorBrush3).Freeze();
		ITDjezM6dPM = solidColorBrush3;
		Pen pen3 = new Pen(new SolidColorBrush(System.Windows.Media.Color.FromRgb(38, 115, 12)), 0.8);
		((Freezable)pen3).Freeze();
		HN9jlVa8U16 = pen3;
		SolidColorBrush solidColorBrush4 = new SolidColorBrush(System.Windows.Media.Color.FromRgb(245, 34, 45));
		((Freezable)solidColorBrush4).Freeze();
		JH7jlnITH9I = solidColorBrush4;
		Pen pen4 = new Pen(new SolidColorBrush(System.Windows.Media.Color.FromRgb(140, 20, 25)), 0.8);
		((Freezable)pen4).Freeze();
		QIMjlsjAjTA = pen4;
	}

	private void WHSjCQZAiMm(DrawingContext drawingContext_0)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!kVVjekVfvxs)
		{
			return;
		}
		double num = Math.Min(FNEjeAMRmZM.X, zQOjeFqZ93x.X);
		double num2 = Math.Max(FNEjeAMRmZM.X, zQOjeFqZ93x.X);
		double num3 = Math.Min(FNEjeAMRmZM.Y, zQOjeFqZ93x.Y);
		double num4 = Math.Max(FNEjeAMRmZM.Y, zQOjeFqZ93x.Y);
		double num5 = num2 - num;
		double num6 = num4 - num3;
		if (num5 >= 1.0 && num6 >= 1.0)
		{
			Rect rectangle = new Rect(num, num3, num5, num6);
			if (zQOjeFqZ93x.X >= FNEjeAMRmZM.X)
			{
				drawingContext_0.DrawRectangle(TaZjedJ7vT8, TJcjeYyYHDi, rectangle);
			}
			else
			{
				drawingContext_0.DrawRectangle(qRYjetdGdKl, ci4jepXxsWL, rectangle);
			}
		}
	}

	private void eGVjC61jlv0(Rect rect_0, bool bool_6, bool bool_7)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		bool num = ((System.Windows.Controls.Primitives.ToggleButton)ChkFilterCol)?.IsChecked.GetValueOrDefault() ?? false;
		bool flag = ((System.Windows.Controls.Primitives.ToggleButton)ChkFilterBeam)?.IsChecked.GetValueOrDefault() ?? false;
		bool flag2 = ((System.Windows.Controls.Primitives.ToggleButton)ChkFilterSlab)?.IsChecked.GetValueOrDefault() ?? false;
		bool flag3 = ((System.Windows.Controls.Primitives.ToggleButton)ChkFilterWall)?.IsChecked.GetValueOrDefault() ?? false;
		double fFkvtZQZOyX = aS0jiJwxQyR?.Elevation ?? 0.0;
		double A3KvtP6FXWf = 0.001;
		List<AnalyticalPreviewElement> list = new List<AnalyticalPreviewElement>();
		bool flag4 = ((Selector)CbViewMode).SelectedIndex == 0;
		if (num)
		{
			foreach (AnalyticalPreviewFrame item in BawjiNh0XS1)
			{
				if (item.FrameType != "Column")
				{
					continue;
				}
				if (flag4)
				{
					double num2 = Math.Min(item.Z1, item.Z2);
					double num3 = Math.Max(item.Z1, item.Z2);
					bool flag5 = Math.Abs(num3 - fFkvtZQZOyX) < 0.05;
					bool flag6 = !(num2 >= fFkvtZQZOyX - 0.05) && num3 > fFkvtZQZOyX + 0.05;
					if (!flag5 && !flag6)
					{
						continue;
					}
				}
				Point val = Project(item.X1, item.Y1, item.Z1);
				double num4 = Math.Max(item.Width * UJeji6cgZtD, 6.0);
				double num5 = Math.Max(item.Height * UJeji6cgZtD, 6.0);
				Rect val2 = new Rect(val.X - num4 / 2.0, val.Y - num5 / 2.0, num4, num5);
				if (bool_6 ? rect_0.Contains(val2) : rect_0.IntersectsWith(val2))
				{
					list.Add(item);
				}
			}
		}
		if (flag)
		{
			foreach (AnalyticalPreviewFrame item2 in BawjiNh0XS1)
			{
				if (!(item2.FrameType != "Beam") && (!flag4 || !(Math.Abs(item2.Z1 - fFkvtZQZOyX) >= A3KvtP6FXWf) || Math.Abs(item2.Z2 - fFkvtZQZOyX) < A3KvtP6FXWf))
				{
					Point val3 = Project(item2.X1, item2.Y1, item2.Z1);
					Point val4 = Project(item2.X2, item2.Y2, item2.Z2);
					bool flag7 = rect_0.Contains(val3);
					bool flag8 = rect_0.Contains(val4);
					if ((!bool_6) ? ((flag7 | flag8) || naejCrgMoES(val3, val4, rect_0)) : (flag7 & flag8))
					{
						list.Add(item2);
					}
				}
			}
		}
		foreach (AnalyticalPreviewArea item3 in zT6jickwuw6)
		{
			if ((item3.AreaType == "Wall" && !flag3) || (item3.AreaType != "Wall" && !flag2) || item3.Points.Count < 3)
			{
				continue;
			}
			if (flag4)
			{
				if (item3.AreaType == "Wall")
				{
					double num6 = item3.Points.Min((XYZ pt) => pt.Z);
					double num7 = item3.Points.Max((XYZ pt) => pt.Z);
					if (!(num6 <= fFkvtZQZOyX + A3KvtP6FXWf) || !(num7 >= fFkvtZQZOyX - A3KvtP6FXWf))
					{
						continue;
					}
				}
				else if (!item3.Points.Any((XYZ pt) => Math.Abs(pt.Z - fFkvtZQZOyX) < A3KvtP6FXWf))
				{
					continue;
				}
			}
			List<Point> list2 = item3.Points.Select((XYZ pt) =>
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				return Project(pt.X, pt.Y, pt.Z);
			}).ToList();
			bool flag9 = list2.All((Point pt) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return rect_0.Contains(pt);
			});
			if ((!bool_6) ? (list2.Any((Point pt) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return rect_0.Contains(pt);
			}) || xVejC0BUbHs(list2, rect_0) || l6fjUOHt7rn(new Point(rect_0.X + rect_0.Width / 2.0, rect_0.Y + rect_0.Height / 2.0), list2)) : flag9)
			{
				list.Add(item3);
			}
		}
		if (!bool_7)
		{
			foreach (AnalyticalPreviewFrame item4 in BawjiNh0XS1)
			{
				item4.IsSelected = false;
			}
			foreach (AnalyticalPreviewArea item5 in zT6jickwuw6)
			{
				item5.IsSelected = false;
			}
			ih9jiBYvFUZ.Clear();
		}
		foreach (AnalyticalPreviewElement item6 in list)
		{
			item6.IsSelected = true;
			if (!ih9jiBYvFUZ.Contains(item6))
			{
				ih9jiBYvFUZ.Add(item6);
			}
		}
		tW0jivmNgcQ = ih9jiBYvFUZ.LastOrDefault();
		if (ih9jiBYvFUZ.Count <= 1)
		{
			if (ih9jiBYvFUZ.Count != 1)
			{
				dpPjUaJHG3S();
			}
			else
			{
				iBmjUgCqitW((AnalyticalPreviewElement)tW0jivmNgcQ);
			}
		}
		else
		{
			mpEjU4Zx647();
		}
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Da quet chon {ih9jiBYvFUZ.Count} cau kien ({((!bool_6) ? "Crossing" : "Window")}).";
	}

	private static bool naejCrgMoES(Point point_3, Point point_4, Rect rect_0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(rect_0.Left, rect_0.Top);
		Point val2 = new Point(rect_0.Right, rect_0.Top);
		Point val3 = new Point(rect_0.Right, rect_0.Bottom);
		Point val4 = new Point(rect_0.Left, rect_0.Bottom);
		if (xoJjCX4SZ3H(point_3, point_4, val, val2) || xoJjCX4SZ3H(point_3, point_4, val2, val3) || xoJjCX4SZ3H(point_3, point_4, val3, val4))
		{
			return true;
		}
		return xoJjCX4SZ3H(point_3, point_4, val4, val);
	}

	private static bool xoJjCX4SZ3H(Point point_3, Point point_4, Point point_5, Point point_6)
	{
		double num = (point_6.Y - point_5.Y) * (point_4.X - point_3.X) - (point_6.X - point_5.X) * (point_4.Y - point_3.Y);
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = ((point_6.X - point_5.X) * (point_3.Y - point_5.Y) - (point_6.Y - point_5.Y) * (point_3.X - point_5.X)) / num;
			double num3 = ((point_4.X - point_3.X) * (point_3.Y - point_5.Y) - (point_4.Y - point_3.Y) * (point_3.X - point_5.X)) / num;
			if (num2 < 0.0 || !(num2 <= 1.0) || !(num3 >= 0.0))
			{
				return false;
			}
			return num3 <= 1.0;
		}
		return false;
	}

	private static bool xVejC0BUbHs(List<Point> list_13, Rect rect_0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(rect_0.Left, rect_0.Top);
		Point val2 = new Point(rect_0.Right, rect_0.Top);
		Point val3 = new Point(rect_0.Right, rect_0.Bottom);
		Point val4 = new Point(rect_0.Left, rect_0.Bottom);
		for (int i = 0; i < list_13.Count; i++)
		{
			Point point_ = list_13[i];
			Point point_2 = list_13[(i + 1) % list_13.Count];
			if (xoJjCX4SZ3H(point_, point_2, val, val2) || xoJjCX4SZ3H(point_, point_2, val2, val3) || xoJjCX4SZ3H(point_, point_2, val3, val4) || xoJjCX4SZ3H(point_, point_2, val4, val))
			{
				return true;
			}
		}
		return false;
	}

	private static bool ndyjC2LCKtU(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (analyticalPreviewArea_0?.Points != null && analyticalPreviewArea_0.Points.Count == 4)
		{
			int num = 0;
			while (true)
			{
				if (num < 4)
				{
					XYZ xYZ = analyticalPreviewArea_0.Points[num];
					XYZ xYZ2 = analyticalPreviewArea_0.Points[(num + 1) % 4];
					double num2 = Math.Abs(xYZ2.X - xYZ.X);
					double num3 = Math.Abs(xYZ2.Y - xYZ.Y);
					if (!(num2 <= 0.02) && num3 > 0.02)
					{
						break;
					}
					num++;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private void RscjCf2n86b(object sender, RoutedEventArgs e)
	{
		List<AnalyticalPreviewArea> list = zT6jickwuw6.Where((AnalyticalPreviewArea p) => p.IsSelected && p.AreaType == "Slab").ToList();
		if (list.Count != 0)
		{
			myHjUuCRhOX();
			SgGjlH2Av0d.AddRange(list);
			BKTjLOEsimQ();
			TxtAlignXY.Text = (UQwjiZRUoZy.FloorBeamTolerance * 304.8).ToString("0.###", CultureInfo.CurrentCulture);
			TxtAlignZ.Text = (UQwjiZRUoZy.FloorLevelTolerance * 304.8).ToString("0.###", CultureInfo.CurrentCulture);
			TxtAlignOffset.Text = "0";
			if (CbAlignmentMode != null)
			{
				bool selectedIndex = list.Any((AnalyticalPreviewArea s) => !ndyjC2LCKtU(s));
				((Selector)CbAlignmentMode).SelectedIndex = (selectedIndex ? 1 : 0);
			}
			((UIElement)BorderAlignmentConfig).Visibility = System.Windows.Visibility.Visible;
			kKjjCyF8ZPR();
			t6XjUVaN6Vx();
		}
		else
		{
			MessageBox.Show("Chọn ít nhất một sàn trên sơ đồ rồi bấm Align Panel.", "Căn cạnh sàn");
		}
	}

	private void gqwjCIiIZKh()
	{
		SgGjlH2Av0d.Clear();
		WvxjlUC31Xk.Clear();
		kGqjlLFjcTr.Clear();
		dNGjlCYb3nc = null;
		IPLjliBUJ0O = -1;
		VGQjleh0mhS = null;
		IxmjllprrCo = null;
		EijjlM0FRuk = null;
		if (BorderAlignmentConfig != null)
		{
			((UIElement)BorderAlignmentConfig).Visibility = System.Windows.Visibility.Collapsed;
		}
	}

	private void kKjjCyF8ZPR()
	{
		if (TxtAlignmentScope != null)
		{
			WvxjlUC31Xk.Clear();
			kGqjlLFjcTr.Clear();
			int num = ((Selector)CbAlignmentMode)?.SelectedIndex ?? 0;
			if (num < 0)
			{
				num = 0;
			}
			string text;
			if (num == 1)
			{
				text = "Đa giác & Ô chéo";
			}
			else
			{
				text = ((num != 2) ? "Căn cạnh song song" : "Ôm khít khung dầm");
			}
			string text2 = ((dNGjlCYb3nc != null) ? ("Sàn " + ((AnalyticalPreviewElement)dNGjlCYb3nc).PhysicalIdDisplay + ((num == 0) ? $", cạnh {IPLjliBUJ0O + 1}" : "")) : $"{SgGjlH2Av0d.Count} sàn");
			TxtAlignmentScope.Text = "[" + text + "] " + text2 + ((VGQjleh0mhS == null) ? " · Dầm tự động" : (" · Dầm " + ((AnalyticalPreviewElement)VGQjleh0mhS).PhysicalIdDisplay + " / " + ((AnalyticalPreviewElement)VGQjleh0mhS).SectionName));
		}
	}

	private void xvTjCSnW5bx(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded && TxtAlignmentScope != null)
		{
			int num = ((Selector)CbAlignmentMode)?.SelectedIndex ?? 0;
			if (num < 0)
			{
				num = 0;
			}
			if (BtnPickAlignmentEdge != null)
			{
				((UIElement)BtnPickAlignmentEdge).Visibility = ((num != 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (BtnAllAlignmentEdges != null)
			{
				((UIElement)BtnAllAlignmentEdges).Visibility = ((num != 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			kKjjCyF8ZPR();
			t6XjUVaN6Vx();
		}
	}

	private void ticjCWOFxFs(object sender, RoutedEventArgs e)
	{
		IxmjllprrCo = "edge";
		((TextBlock)TxtStatus).Text = "Bấm một cạnh của sàn đã chọn trên canvas.";
	}

	private void NU9jC8Hq3qt(object sender, RoutedEventArgs e)
	{
		IxmjllprrCo = "beam";
		((TextBlock)TxtStatus).Text = "Bấm dầm chuẩn trên canvas; dung sai vẫn được áp dụng.";
	}

	private void taOjC56Zhto(object sender, RoutedEventArgs e)
	{
		dNGjlCYb3nc = null;
		IPLjliBUJ0O = -1;
		IxmjllprrCo = null;
		kKjjCyF8ZPR();
		t6XjUVaN6Vx();
	}

	private void lBcjCuPa6Yd(object sender, RoutedEventArgs e)
	{
		VGQjleh0mhS = null;
		IxmjllprrCo = null;
		kKjjCyF8ZPR();
		t6XjUVaN6Vx();
	}

	private static double H9RjC159ZIM(Point point_3, Point point_4, Point point_5)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_5 - point_4;
		double num = ((val.LengthSquared >= 1E-12) ? Math.Max(0.0, Math.Min(1.0, Vector.Multiply(point_3 - point_4, val) / val.LengthSquared)) : 0.0);
		Vector val2 = point_3 - (point_4 + num * val);
		return val2.Length;
	}

	private bool oUFjC7Lsefx(Point point_3)
	{
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)BorderAlignmentConfig).Visibility != System.Windows.Visibility.Visible)
		{
			return false;
		}
		if (IxmjllprrCo != null)
		{
			double num = 12.0;
			bool flag = false;
			if (!(IxmjllprrCo == "edge"))
			{
				foreach (AnalyticalPreviewFrame item in BawjiNh0XS1.Where((AnalyticalPreviewFrame analyticalPreviewFrame_1) => analyticalPreviewFrame_1.FrameType == "Beam" && fnyjCGrNHPq(analyticalPreviewFrame_1)))
				{
					if (((Selector)CbViewMode).SelectedIndex != 0 || Math.Abs(item.Z1 - (aS0jiJwxQyR?.Elevation ?? 0.0)) < 0.001 || !(Math.Abs(item.Z2 - (aS0jiJwxQyR?.Elevation ?? 0.0)) >= 0.001))
					{
						double num2 = H9RjC159ZIM(point_3, Project(item.X1, item.Y1, item.Z1), Project(item.X2, item.Y2, item.Z2));
						if (!(num2 >= num))
						{
							num = num2;
							VGQjleh0mhS = item;
							flag = true;
						}
					}
				}
			}
			else
			{
				foreach (AnalyticalPreviewArea item2 in SgGjlH2Av0d.Where((AnalyticalPreviewArea analyticalPreviewArea_0) => zT6jickwuw6.Contains(analyticalPreviewArea_0)))
				{
					if (((Selector)CbViewMode).SelectedIndex == 0 && !item2.Points.Any((XYZ xyz_15) => Math.Abs(xyz_15.Z - (aS0jiJwxQyR?.Elevation ?? 0.0)) < 0.001))
					{
						continue;
					}
					for (int num3 = 0; num3 < item2.Points.Count; num3++)
					{
						XYZ xYZ = item2.Points[num3];
						XYZ xYZ2 = item2.Points[(num3 + 1) % item2.Points.Count];
						double num4 = H9RjC159ZIM(point_3, Project(xYZ.X, xYZ.Y, xYZ.Z), Project(xYZ2.X, xYZ2.Y, xYZ2.Z));
						if (num4 < num)
						{
							num = num4;
							dNGjlCYb3nc = item2;
							IPLjliBUJ0O = num3;
							flag = true;
						}
					}
				}
			}
			if (flag)
			{
				IxmjllprrCo = null;
				kKjjCyF8ZPR();
				t6XjUVaN6Vx();
			}
			return true;
		}
		return true;
	}

	private string rRgjCONDBSL()
	{
		return $"{((Selector)CbAlignmentMode)?.SelectedIndex}|{TxtAlignXY.Text}|{TxtAlignZ.Text}|{TxtAlignOffset.Text}";
	}

	private string TsujCqb4CAW()
	{
		return string.Join(";", from m in BawjiNh0XS1
			where m.FrameType == "Beam"
			select $"{m.Id}|{m.X1:R}|{m.Y1:R}|{m.Z1:R}|{m.X2:R}|{m.Y2:R}|{m.Z2:R}");
	}

	private void Qi5jCgSOpV0(object sender, RoutedEventArgs e)
	{
		WvxjlUC31Xk.Clear();
		kGqjlLFjcTr.Clear();
		if (!double.TryParse(TxtAlignXY.Text, out var result) || !double.TryParse(TxtAlignZ.Text, out var result2) || !double.TryParse(TxtAlignOffset.Text, out var result3) || new double[3] { result, result2, result3 }.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)) || result < 0.0 || !(result2 >= 0.0))
		{
			((TextBlock)TxtStatus).Text = "Nhập dung sai không âm và khoảng lệch hợp lệ (mm).";
			t6XjUVaN6Vx();
			return;
		}
		int num = ((Selector)CbAlignmentMode)?.SelectedIndex ?? 0;
		List<double[][]> list = (from m in BawjiNh0XS1.Where((AnalyticalPreviewFrame analyticalPreviewFrame_1) =>
			{
				if (!(analyticalPreviewFrame_1.FrameType == "Beam"))
				{
					return false;
				}
				return VGQjleh0mhS == null || analyticalPreviewFrame_1 == VGQjleh0mhS;
			})
			select new double[2][]
			{
				new double[3] { m.X1, m.Y1, m.Z1 },
				new double[3] { m.X2, m.Y2, m.Z2 }
			}).ToList();
		List<double[]> ienumerable_ = (from m in BawjiNh0XS1
			where m.FrameType == "Column"
			select new double[3]
			{
				m.X1,
				m.Y1,
				Math.Max(m.Z1, m.Z2)
			}).ToList();
		List<string> list2 = new List<string>();
		int num2 = 0;
		foreach (AnalyticalPreviewArea item in SgGjlH2Av0d.Where((AnalyticalPreviewArea analyticalPreviewArea_0) => zT6jickwuw6.Contains(analyticalPreviewArea_0) && (dNGjlCYb3nc == null || analyticalPreviewArea_0 == dNGjlCYb3nc)))
		{
			try
			{
				double[][] array = item.Points.Select((XYZ p) => new double[3] { p.X, p.Y, p.Z }).ToArray();
				double[][] source;
				int int_;
				if (num == 1)
				{
					source = SlabBoundaryAligner.ecxjlhyEA34(array, list, ienumerable_, result / 1000.0, result2 / 1000.0, result3 / 1000.0, out int_);
				}
				else
				{
					source = ((num == 2) ? SlabBoundaryAligner.Bq5jlwnFi8G(array, list, ienumerable_, result / 1000.0, result2 / 1000.0, result3 / 1000.0, out int_) : SlabBoundaryAligner.Align(array, list, result / 1000.0, result2 / 1000.0, result3 / 1000.0, (dNGjlCYb3nc == null) ? (-1) : IPLjliBUJ0O, out int_));
				}
				if (int_ != 0)
				{
					WvxjlUC31Xk[item] = source.Select((double[] p) => new XYZ(p[0], p[1], p[2])).ToList();
					kGqjlLFjcTr[item] = item.Points.ToList();
					num2 += int_;
				}
			}
			catch (System.InvalidOperationException)
			{
				list2.Add(item.PhysicalIdDisplay);
			}
		}
		EijjlM0FRuk = rRgjCONDBSL();
		O6qjl9plnuO = TsujCqb4CAW();
		((TextBlock)TxtStatus).Text = $"Xem trước: {WvxjlUC31Xk.Count} sàn, {num2} {((num == 0) ? "cạnh" : "đỉnh/cạnh")} đổi vị trí.";
		if (list2.Count > 0)
		{
			object txtStatus = TxtStatus;
			((TextBlock)txtStatus).Text = ((TextBlock)txtStatus).Text + " Không áp dụng sàn " + string.Join(", ", list2.Distinct()) + ": biên không hợp lệ, góc dịch quá xa hoặc sàn dốc.";
		}
		if (num2 == 0 && list2.Count == 0)
		{
			((TextBlock)TxtStatus).Text += " Không có cạnh cần dịch hoặc không có dầm phù hợp trong dung sai.";
		}
		t6XjUVaN6Vx();
	}

	private void IoPjCaLA4sW(object sender, RoutedEventArgs e)
	{
		if (EijjlM0FRuk != rRgjCONDBSL() || O6qjl9plnuO != TsujCqb4CAW() || WvxjlUC31Xk.Count == 0)
		{
			((TextBlock)TxtStatus).Text = "Bấm Xem trước để kiểm tra phương án trước khi áp dụng.";
			return;
		}
		if (kGqjlLFjcTr.Any((KeyValuePair<AnalyticalPreviewArea, List<XYZ>> keyValuePair_0) => !zT6jickwuw6.Contains(keyValuePair_0.Key) || keyValuePair_0.Key.Points.Count != keyValuePair_0.Value.Count || keyValuePair_0.Key.Points.Where((XYZ p, int i) => p.DistanceTo(keyValuePair_0.Value[i]) > 1E-09).Any()))
		{
			WvxjlUC31Xk.Clear();
			((TextBlock)TxtStatus).Text = "Sơ đồ đã thay đổi; hãy Xem trước lại.";
			t6XjUVaN6Vx();
			return;
		}
		bJjjLy8WGLA();
		int count = WvxjlUC31Xk.Count;
		foreach (KeyValuePair<AnalyticalPreviewArea, List<XYZ>> item in WvxjlUC31Xk)
		{
			item.Key.Points = item.Value.ToList();
		}
		gqwjCIiIZKh();
		t6XjUVaN6Vx();
		((TextBlock)TxtStatus).Text = $"Đã căn {count} sàn trên sơ đồ. Có thể Undo; bấm Tạo mô hình khi muốn ghi vào Revit.";
	}

	private void iH5jCK0G8Nt(object sender, RoutedEventArgs e)
	{
		gqwjCIiIZKh();
		t6XjUVaN6Vx();
	}

	private void MyijCExOIAI(DrawingContext drawingContext_0)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)BorderAlignmentConfig).Visibility != System.Windows.Visibility.Visible)
		{
			return;
		}
		Action<List<XYZ>, Pen> action = (List<XYZ> points, Pen pen) =>
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			if (((Selector)CbViewMode).SelectedIndex != 0 || points.Any((XYZ p) => Math.Abs(p.Z - (aS0jiJwxQyR?.Elevation ?? 0.0)) < 0.001))
			{
				for (int num = 0; num < points.Count; num++)
				{
					XYZ xYZ3 = points[num];
					XYZ xYZ4 = points[(num + 1) % points.Count];
					drawingContext_0.DrawLine(pen, Project(xYZ3.X, xYZ3.Y, xYZ3.Z), Project(xYZ4.X, xYZ4.Y, xYZ4.Z));
				}
			}
		};
		Pen arg = new Pen(Brushes.Orange, 2.0)
		{
			DashStyle = DashStyles.Dash
		};
		Pen arg2 = new Pen(Brushes.LimeGreen, 2.0);
		foreach (KeyValuePair<AnalyticalPreviewArea, List<XYZ>> item in WvxjlUC31Xk)
		{
			action(kGqjlLFjcTr[item.Key], arg);
			action(item.Value, arg2);
		}
		if (dNGjlCYb3nc != null && IPLjliBUJ0O < ((AnalyticalPreviewArea)dNGjlCYb3nc).Points.Count)
		{
			XYZ xYZ = ((AnalyticalPreviewArea)dNGjlCYb3nc).Points[IPLjliBUJ0O];
			XYZ xYZ2 = ((AnalyticalPreviewArea)dNGjlCYb3nc).Points[(IPLjliBUJ0O + 1) % ((AnalyticalPreviewArea)dNGjlCYb3nc).Points.Count];
			Point val = Project(xYZ.X, xYZ.Y, xYZ.Z);
			Point val2 = Project(xYZ2.X, xYZ2.Y, xYZ2.Z);
			drawingContext_0.DrawLine(new Pen(Brushes.Gold, 3.0), val, val2);
			Vector val3 = val2 - val;
			if (val3.Length > 1.0)
			{
				val3.Normalize();
				Point val4 = val + (val2 - val) * 0.5;
				Vector val5 = new Vector(0.0 - val3.Y, val3.X);
				drawingContext_0.DrawLine(new Pen(Brushes.Gold, 2.0), val4, val4 - val3 * 10.0 + val5 * 5.0);
				drawingContext_0.DrawLine(new Pen(Brushes.Gold, 2.0), val4, val4 - val3 * 10.0 - val5 * 5.0);
			}
		}
		if (VGQjleh0mhS != null)
		{
			drawingContext_0.DrawLine(new Pen(Brushes.Magenta, 3.0), Project(((AnalyticalPreviewFrame)VGQjleh0mhS).X1, ((AnalyticalPreviewFrame)VGQjleh0mhS).Y1, ((AnalyticalPreviewFrame)VGQjleh0mhS).Z1), Project(((AnalyticalPreviewFrame)VGQjleh0mhS).X2, ((AnalyticalPreviewFrame)VGQjleh0mhS).Y2, ((AnalyticalPreviewFrame)VGQjleh0mhS).Z2));
		}
	}

	private void liXjC4GxG8s(object sender, RoutedEventArgs e)
	{
		if (!(ColLeftSidebar.ActualWidth <= 0.0))
		{
			tdmjlxEyFm2 = Math.Max(260.0, ColLeftSidebar.ActualWidth);
		}
		ColLeftSidebar.Width = new GridLength(0.0);
		if (ColLeftSplitter != null)
		{
			ColLeftSplitter.Width = new GridLength(0.0);
		}
		((UIElement)BtnExpandLeft).Visibility = System.Windows.Visibility.Visible;
	}

	private void pCajCooREBL(object sender, RoutedEventArgs e)
	{
		ColLeftSidebar.Width = new GridLength((tdmjlxEyFm2 <= 0.0) ? 310.0 : tdmjlxEyFm2);
		if (ColLeftSplitter != null)
		{
			ColLeftSplitter.Width = GridLength.Auto;
		}
		((UIElement)BtnExpandLeft).Visibility = System.Windows.Visibility.Collapsed;
	}

	private void OIwjCkbQbrO(object sender, RoutedEventArgs e)
	{
		if (!(ColRightPanel.ActualWidth <= 0.0))
		{
			LxNjlmo1gRG = Math.Max(260.0, ColRightPanel.ActualWidth);
		}
		ColRightPanel.Width = new GridLength(0.0);
		if (ColRightSplitter != null)
		{
			ColRightSplitter.Width = new GridLength(0.0);
		}
		((UIElement)BtnExpandRight).Visibility = System.Windows.Visibility.Visible;
	}

	private void fU5jCAebfZ0(object sender, RoutedEventArgs e)
	{
		ColRightPanel.Width = new GridLength((LxNjlmo1gRG <= 0.0) ? 320.0 : LxNjlmo1gRG);
		if (ColRightSplitter != null)
		{
			ColRightSplitter.Width = GridLength.Auto;
		}
		((UIElement)BtnExpandRight).Visibility = System.Windows.Visibility.Collapsed;
	}

	private void uSPjCFjA6jb(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (PanelProperties != null && ((UIElement)PanelProperties).Visibility == System.Windows.Visibility.Visible && RightTabControl != null && TabRightProperties != null)
		{
			((Selector)RightTabControl).SelectedItem = TabRightProperties;
		}
	}


	[CompilerGenerated]
	private void fovjCYGiEkH(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if ((int)e.Key == 92 || (int)e.Key == 97 || ((int)e.Key == 3 && ypQjiSDGW5C != EditMode.None))
		{
			cdVjCcFfL81(e);
		}
	}

	[CompilerGenerated]
	private void HyYjCdGfK3N(object sender, RoutedEventArgs e)
	{
		if (UQwjiZRUoZy.ScopeMode != ScopeMode.PickOnModel || (UQwjiZRUoZy.PickedElementIds != null && UQwjiZRUoZy.PickedElementIds.Count != 0))
		{
			FLnjiP9GrgN.Request = AnalyticalPreviewRequestId.DryRunRecalculate;
			xcwjiRn5Ryo.Raise();
		}
		else
		{
			((TextBlock)TxtStatus).Text = "Chọn cấu kiện và nhấn Áp Dụng để chạy tính toán.";
		}
	}

	[CompilerGenerated]
	private void vc9jCpWLguW(DrawingContext drawingContext_0)
	{
		e3BjCvitH55(drawingContext_0);
		if (((Selector)CbViewMode).SelectedIndex != 1)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked == true)
			{
				Ir0jUUtQDhG(drawingContext_0);
			}
			fprjUL23JWk(drawingContext_0);
			ochjUC1BvFn(drawingContext_0);
			N0JjChEhOlZ(drawingContext_0);
			if (((Selector)CbViewMode).SelectedIndex == 0 && ((System.Windows.Controls.Primitives.ToggleButton)ChkShowGrids).IsChecked == true)
			{
				NvejLt8F0AK(drawingContext_0);
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)ChkShowConnCheck).IsChecked == true)
			{
				E2VjCVSMTM5();
			}
		}
		else
		{
			rKNjLYjouXv();
		}
	}

	[CompilerGenerated]
	private void ay3jCt382s0(DrawingContext drawingContext_0)
	{
		if ((ypQjiSDGW5C == EditMode.DrawPanel || ypQjiSDGW5C == EditMode.DrawBeam || ypQjiSDGW5C == EditMode.SplitSlab) && usDjizxubpO.Count > 0)
		{
			RDbjUjF023H();
		}
		Me4jUD3AU8W();
		h7PjUi5ZOLv(drawingContext_0);
		c8XjCZ1rYki(drawingContext_0);
		MyijCExOIAI(drawingContext_0);
		WHSjCQZAiMm(drawingContext_0);
	}

	[CompilerGenerated]
	private bool mHHjCzGtrRr(AnalyticalPreviewFrame analyticalPreviewFrame_1)
	{
		if (analyticalPreviewFrame_1.FrameType == "Beam")
		{
			if (analyticalPreviewFrame_1.IsSelected)
			{
				return true;
			}
			return !BawjiNh0XS1.Any((AnalyticalPreviewFrame x) => x.IsSelected);
		}
		return false;
	}

	[CompilerGenerated]
	private bool gOsjiVJEPqU(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (!(analyticalPreviewArea_0.AreaType != "Wall"))
		{
			return false;
		}
		if (!analyticalPreviewArea_0.IsSelected)
		{
			return !zT6jickwuw6.Any((AnalyticalPreviewArea x) => x.IsSelected && x.AreaType != "Wall");
		}
		return true;
	}

	[CompilerGenerated]
	private bool EuGjiniiWB7(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (!(analyticalPreviewArea_0.AreaType != "Wall"))
		{
			return false;
		}
		if (analyticalPreviewArea_0.IsSelected)
		{
			return true;
		}
		return !zT6jickwuw6.Any((AnalyticalPreviewArea x) => x.IsSelected && x.AreaType != "Wall");
	}

	[CompilerGenerated]
	private void R0ejis25Kht(object sender, RoutedEventArgs e)
	{
		fb7jLXjhTcG(PanelDrawMode.Rectangle);
	}

	[CompilerGenerated]
	private void GWCjiHLraT2(object sender, RoutedEventArgs e)
	{
		fb7jLXjhTcG(PanelDrawMode.Polygon);
	}

	[CompilerGenerated]
	internal static int crkjiUErTxx(SnapType snapType_1)
	{
		return snapType_1 switch
		{
			SnapType.Intersection => 2, 
			SnapType.Grid => 0, 
			SnapType.Endpoint => 1, 
			SnapType.Midpoint => 3, 
			SnapType.Column => 4, 
			SnapType.Perpendicular => 5, 
			SnapType.GridLine => 6, 
			SnapType.Nearest => 7, 
			_ => 8, 
		};
	}

	[CompilerGenerated]
	private Point xVTjiLQITtM(Point3D point3D_0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		return Project(point3D_0.X, point3D_0.Y, point3D_0.Z);
	}

	[CompilerGenerated]
	private bool s2PjiCSaaxv(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (!(analyticalPreviewArea_0.AreaType == "Wall"))
		{
			return ((System.Windows.Controls.Primitives.ToggleButton)ChkShowSlabs).IsChecked == true;
		}
		return ((System.Windows.Controls.Primitives.ToggleButton)ChkShowWalls).IsChecked == true;
	}

	[CompilerGenerated]
	private bool VBujiiVFqGA(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		return zT6jickwuw6.Contains(analyticalPreviewArea_0);
	}

	[CompilerGenerated]
	private bool hXBjiev4VQT(XYZ xyz_15)
	{
		return Math.Abs(xyz_15.Z - (aS0jiJwxQyR?.Elevation ?? 0.0)) < 0.001;
	}

	[CompilerGenerated]
	private bool W3cjiluhFyx(AnalyticalPreviewFrame analyticalPreviewFrame_1)
	{
		if (analyticalPreviewFrame_1.FrameType == "Beam")
		{
			return fnyjCGrNHPq(analyticalPreviewFrame_1);
		}
		return false;
	}

	[CompilerGenerated]
	private bool WEbjiMnCdEO(AnalyticalPreviewFrame analyticalPreviewFrame_1)
	{
		if (!(analyticalPreviewFrame_1.FrameType == "Beam"))
		{
			return false;
		}
		if (VGQjleh0mhS == null)
		{
			return true;
		}
		return analyticalPreviewFrame_1 == VGQjleh0mhS;
	}

	[CompilerGenerated]
	private bool QGEji9qvmst(AnalyticalPreviewArea analyticalPreviewArea_0)
	{
		if (zT6jickwuw6.Contains(analyticalPreviewArea_0))
		{
			if (dNGjlCYb3nc != null)
			{
				return analyticalPreviewArea_0 == dNGjlCYb3nc;
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private bool XAMjix3DJCZ(KeyValuePair<AnalyticalPreviewArea, List<XYZ>> keyValuePair_0)
	{
		if (!zT6jickwuw6.Contains(keyValuePair_0.Key) || keyValuePair_0.Key.Points.Count != keyValuePair_0.Value.Count)
		{
			return true;
		}
		return keyValuePair_0.Key.Points.Where((XYZ p, int i) => p.DistanceTo(keyValuePair_0.Value[i]) > 1E-09).Any();
	}

	internal static bool jNU61E6X97NQDdnE64eg()
	{
		return kIDhMe6XM2HJq9dKhL3w == null;
	}
}
