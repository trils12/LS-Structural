using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Handlers;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.Services;
using HtStructural.Addin.Features.Modeling.SteelStair.SolidModel;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SteelStairDesignerWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera yk8ea7eUF59;
	private sealed class jt3NtOJMW4DjnVVdhJVc
	{
		[CompilerGenerated]
		private string A7RJM8icdOD;

		[CompilerGenerated]
		private SteelStairProfileReference OQJJM50XIuO;

		[CompilerGenerated]
		private pCJa2pJM13AiTqUCAqmP SjBJMuZ6ay1;

		internal static object ui1dck2q82CHOgXQn3Lr;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return A7RJM8icdOD;
			}
			[CompilerGenerated]
			set
			{
				A7RJM8icdOD = value;
			}
		}

		public SteelStairProfileReference Reference
		{
			[CompilerGenerated]
			get
			{
				return OQJJM50XIuO;
			}
			[CompilerGenerated]
			set
			{
				OQJJM50XIuO = value;
			}
		}

		public pCJa2pJM13AiTqUCAqmP Section
		{
			[CompilerGenerated]
			get
			{
				return SjBJMuZ6ay1;
			}
			[CompilerGenerated]
			set
			{
				SjBJMuZ6ay1 = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool vKYRDW2q5bdXeyrHVq6i()
		{
			return ui1dck2q82CHOgXQn3Lr == null;
		}
	}

	private enum PreviewSectionKind
	{
		Rectangle,
		IShape,
		Channel,
		Hollow
	}

	private sealed class pCJa2pJM13AiTqUCAqmP
	{
		[CompilerGenerated]
		private PreviewSectionKind euRJM7FcT2m;

		[CompilerGenerated]
		private double isjJMOIPW1X;

		[CompilerGenerated]
		private double WtjJMquZGBf;

		[CompilerGenerated]
		private double gJMJMgZm3WF;

		[CompilerGenerated]
		private double FybJMa0evqY;

		private static object U1fxZB2qqL0rPTuvyDMB;

		public PreviewSectionKind Kind
		{
			[CompilerGenerated]
			get
			{
				return euRJM7FcT2m;
			}
			[CompilerGenerated]
			set
			{
				euRJM7FcT2m = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return isjJMOIPW1X;
			}
			[CompilerGenerated]
			set
			{
				isjJMOIPW1X = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return WtjJMquZGBf;
			}
			[CompilerGenerated]
			set
			{
				WtjJMquZGBf = value;
			}
		}

		public double WebThicknessMm
		{
			[CompilerGenerated]
			get
			{
				return gJMJMgZm3WF;
			}
			[CompilerGenerated]
			set
			{
				gJMJMgZm3WF = value;
			}
		}

		public double FlangeThicknessMm
		{
			[CompilerGenerated]
			get
			{
				return FybJMa0evqY;
			}
			[CompilerGenerated]
			set
			{
				FybJMa0evqY = value;
			}
		}

		internal static bool iedsml2qgXu259xK9tF5()
		{
			return U1fxZB2qqL0rPTuvyDMB == null;
		}
	}

	private sealed class QNiENuJMKBjqDrh9EU4Y
	{
		[CompilerGenerated]
		private int JDpJMEbNmve;

		[CompilerGenerated]
		private string PJ8JM4QNPj8;

		private static object ypgiqd2qKlRQ8njK2toy;

		public int StoryIndex
		{
			[CompilerGenerated]
			get
			{
				return JDpJMEbNmve;
			}
			[CompilerGenerated]
			set
			{
				JDpJMEbNmve = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return PJ8JM4QNPj8;
			}
			[CompilerGenerated]
			set
			{
				PJ8JM4QNPj8 = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool O1u0GD2qEjpnFkvBxG7w()
		{
			return ypgiqd2qKlRQ8njK2toy == null;
		}
	}

	private sealed class E79CxGJMotXS1lo1n7jg
	{
		[CompilerGenerated]
		private int iT7JMkLnA40;

		[CompilerGenerated]
		private string fJNJMAVZDmH;

		private static object WE2WJr2qohVIPawXXnEi;

		public int FlightIndex
		{
			[CompilerGenerated]
			get
			{
				return iT7JMkLnA40;
			}
			[CompilerGenerated]
			set
			{
				iT7JMkLnA40 = value;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return fJNJMAVZDmH;
			}
			[CompilerGenerated]
			set
			{
				fJNJMAVZDmH = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool mWfbmQ2qkltofPnrhil4()
		{
			return WE2WJr2qohVIPawXXnEi == null;
		}
	}

	private sealed class YisRAvJMF5nJ7Awfwdwa<T>
	{
		[CompilerGenerated]
		private T OTWJMpgPnxD;

		[CompilerGenerated]
		private string FtTJMtoVWt8;

		internal static object XG28Vm2qF76tPRjdVlCA;

		public T Value
		{
			[CompilerGenerated]
			get
			{
				return OTWJMpgPnxD;
			}
			[CompilerGenerated]
			set
			{
				OTWJMpgPnxD = value;
			}
		}

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return FtTJMtoVWt8;
			}
			[CompilerGenerated]
			set
			{
				FtTJMtoVWt8 = value;
			}
		}

		public override string ToString()
		{
			return Text;
		}

		internal static bool gDS6kS2qYAEbnIGUp7sc()
		{
			return XG28Vm2qF76tPRjdVlCA == null;
		}
	}

	private sealed class AJvBkvJMzokt4cjAsYyr
	{
		[CompilerGenerated]
		private string FLPJ9VZKIHU;

		[CompilerGenerated]
		private string WtZJ9nQPFsc;

		internal static object r8y01N2qprA4SsFpUjHw;

		public string Key
		{
			[CompilerGenerated]
			get
			{
				return FLPJ9VZKIHU;
			}
			[CompilerGenerated]
			set
			{
				FLPJ9VZKIHU = value;
			}
		}

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return WtZJ9nQPFsc;
			}
			[CompilerGenerated]
			set
			{
				WtZJ9nQPFsc = value;
			}
		}

		public override string ToString()
		{
			return Text;
		}

		internal static bool r2vveo2qtJ7UBBjNtku5()
		{
			return r8y01N2qprA4SsFpUjHw == null;
		}
	}

	private sealed class xI8QJRJ9s1cA6ssETWxB
	{
		[CompilerGenerated]
		private string aXEJ9HtZFwb;

		[CompilerGenerated]
		private string KYlJ9Uhrfrr;

		internal static object mGYUrX2gVfeVUDKbpC6f;

		public string DesignId
		{
			[CompilerGenerated]
			get
			{
				return aXEJ9HtZFwb;
			}
			[CompilerGenerated]
			set
			{
				aXEJ9HtZFwb = value;
			}
		}

		public string Text
		{
			[CompilerGenerated]
			get
			{
				return KYlJ9Uhrfrr;
			}
			[CompilerGenerated]
			set
			{
				KYlJ9Uhrfrr = value;
			}
		}

		public override string ToString()
		{
			return Text;
		}

		internal static bool QrnCrr2gnoV80xDHvWLr()
		{
			return mGYUrX2gVfeVUDKbpC6f == null;
		}
	}

	private sealed class E356hjJ9LEFKnIhNEf1V
	{
		[CompilerGenerated]
		private string ENTJ9Cs2mPJ;

		[CompilerGenerated]
		private ProfileDefinition CtJJ9ibZKhc;

		internal static object jG4wh42gHL6Fn6HH0DEG;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return ENTJ9Cs2mPJ;
			}
			[CompilerGenerated]
			set
			{
				ENTJ9Cs2mPJ = value;
			}
		}

		public ProfileDefinition Definition
		{
			[CompilerGenerated]
			get
			{
				return CtJJ9ibZKhc;
			}
			[CompilerGenerated]
			set
			{
				CtJJ9ibZKhc = value;
			}
		}

		public override string ToString()
		{
			return DisplayName;
		}

		internal static bool DhviiZ2gUx4ta9Z0aB7I()
		{
			return jG4wh42gHL6Fn6HH0DEG == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public double iJ0JxYtM23v;

		public double aFQJxdbJes0;

		public double FLyJxpHUtsI;

		public SteelStairDesignerWindow St4JxtuiGwJ;

		public double jc6JxzupI9v;

		public double eNvJmVTcnHr;

		public int b0AJmnG1esx;

		private static _003C_003Ec__DisplayClass45_0 S6LEEI2auqCHag1iyL4k;

		internal Point z1rJxkkGmyx(double x, double y)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			return new Point(iJ0JxYtM23v + x * aFQJxdbJes0, FLyJxpHUtsI + (St4JxtuiGwJ.UoxeaMHqOYS.TotalWidthMm - y) * aFQJxdbJes0);
		}

		internal bool lDtJxAokL38(StairPlateGeometry plate)
		{
			if (plate.TopZ < jc6JxzupI9v - 1.0)
			{
				return false;
			}
			return plate.TopZ <= eNvJmVTcnHr + 1.0;
		}

		internal bool YDdJxFih4Va(StairMemberLine member)
		{
			if (member.Role != SteelStairMemberRole.Stringer)
			{
				return false;
			}
			return member.StoryIndex == b0AJmnG1esx;
		}

		internal static bool pvYahR2a1tkOIacIKDvB()
		{
			return S6LEEI2auqCHag1iyL4k == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public E79CxGJMotXS1lo1n7jg nyDJmZ6FLNs;

		public string sAfJmPpuZ3E;

		public double ziwJmRAoJsX;

		public double lsrJmJoSDgA;

		public double y3SJmDK7IVx;

		public double Md6JmbYuNl8;

		public double RcSJmvLCLIJ;

		public SteelStairDesignerWindow i7NJmBk0yNK;

		public double bhLJmG8JKsr;

		public Func<StairMemberLine, bool> zwBJmhxOVvK;

		internal static _003C_003Ec__DisplayClass51_0 IrToId2aahumB8r19qBq;

		internal bool a7mJm9XCTAI(StairFlightGeometry item)
		{
			return item.FlightIndex == nyDJmZ6FLNs.FlightIndex;
		}

		internal bool pmTJmxKV5OP(StairMemberLine member)
		{
			if (member.Role != SteelStairMemberRole.Stringer || member.FlightIndex != nyDJmZ6FLNs.FlightIndex)
			{
				return false;
			}
			return !string.IsNullOrWhiteSpace(member.ContinuousPathId);
		}

		internal bool KVjJmmnv6Nf(StairMemberLine member)
		{
			return member.ContinuousPathId == sAfJmPpuZ3E;
		}

		internal bool zcwJmjkS422(StairPlateGeometry plate)
		{
			if (plate.Role != SteelStairPlateRole.Tread)
			{
				return false;
			}
			return plate.FlightIndex == nyDJmZ6FLNs.FlightIndex;
		}

		internal bool OejJmNFk698(StairPlateGeometry plate)
		{
			if (plate.Role != SteelStairPlateRole.Landing)
			{
				return false;
			}
			if (Math.Abs(plate.TopZ - ziwJmRAoJsX) < 1.0)
			{
				return true;
			}
			return Math.Abs(plate.TopZ - lsrJmJoSDgA) < 1.0;
		}

		internal Point wkhJmci0PgQ(double x, double z)
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			return new Point(y3SJmDK7IVx + (x - Md6JmbYuNl8) * RcSJmvLCLIJ, ((FrameworkElement)i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - y3SJmDK7IVx - (z - bhLJmG8JKsr) * RcSJmvLCLIJ);
		}

		internal bool Kd0JmTQdT1b(StairMemberLine member)
		{
			if (member.Role != SteelStairMemberRole.LandingBeam || !(Math.Abs(member.End.Y - member.Start.Y) > 1.0))
			{
				return false;
			}
			if (Math.Abs(member.Start.Z - ziwJmRAoJsX) >= 1.0)
			{
				return Math.Abs(member.Start.Z - lsrJmJoSDgA) < 1.0;
			}
			return true;
		}

		internal bool qAFJm3aNou5(StairMemberLine item)
		{
			return item.FlightIndex == nyDJmZ6FLNs.FlightIndex;
		}

		internal static bool EynDVc2aKYw8Qwvhrd5Q()
		{
			return IrToId2aahumB8r19qBq == null;
		}
	}

	private readonly Document IDGeaVIqb3n;

	private readonly List<SteelStairLevel> UuYeanYTEJV = new List<SteelStairLevel>();

	private readonly SteelStairHandler zC5easT16F3;

	private readonly ExternalEvent XCCeaH9lH8C;

	private string lhleaUQ2hna = Guid.NewGuid().ToString("N");

	private bool pmxeaLZ53Zi;

	private double xFGeaCRM3pa;

	private double R8xeaiB4DSe;

	private double c17eae0n9PN;

	private SteelStairDesign NaWealQSpXN;

	private SteelStairGeometry UoxeaMHqOYS;

	private double qUeea9oufYd = 35.0;

	private double ImweaxeNRQA = 28.0;

	private double BY4eamS5ERf = 1.0;

	private double qMEeajexInN = 6000.0;

	private Point3D CgLeaNChbhB;

	private bool oupeac7sZ0I;

	private bool S4FeaTOjeRg;

	private Point EIwea3tE1XT;

	private bool T2XeaZlKiXL;

	private bool P4weaP65ZLL;

	private SteelStairDrawingSettings g7SeaReAhq5 = new SteelStairDrawingSettings();

	private List<StairViewEdit> GG5eaJOiaxn = new List<StairViewEdit>();

	private bool oxeeaDPf7Lh;

	private SoftwareViewport3D WHoeabiPCpt;

	private StairSolidModel p04eavHas8y;

	private SteelStairConstructionSettings Y3eeaBpPC5X = new SteelStairConstructionSettings();

	private bool CcUeaGvSOWw;

	private StairDrawingCanvas gWXeahMVrBy;

	private StairDrawingCanvas KCseaw0wC0c;

	private StairDrawingCanvas UiYeaQ2RrI0;

	private StairDrawingCanvas KKnea6p5rvs;

	private StairDrawingSet WN2ear8OHFa;

	private List<StairSheetPage> wXHeaXPi2Xw = new List<StairSheetPage>();

	private DispatcherTimer hrwea0U2OYh;

	private int KFWea2tUiD7;

	private bool A5peafMJerf;

	private bool q7qeaIjsvs5;

	private readonly StairViewEditUndoStack B7VeayA78BW = new StairViewEditUndoStack();

	private List<SteelStairDesign> peteaSdXbNj = new List<SteelStairDesign>();

	private string uxbeaW8ZIfG;

	private bool aKSea8Oeirb;

	private bool oiEea5eMTpb;

	private bool A8xeauprFhQ;

	private bool vKgea1j8Owc;

	private bool gPweaOB68YK;

	private static object RyJBGHQZEVW8Tgr75hJ0;

	private string CustomProfileCategory => ((((Selector)CustomProfileCategoryCombo)?.SelectedItem as ComboBoxItem)?.Tag as string) ?? "BOX_RECT";

	private SteelStairProfileTarget CustomProfileTarget
	{
		get
		{
			if (!Enum.TryParse<SteelStairProfileTarget>((((Selector)CustomProfileTargetCombo)?.SelectedItem as ComboBoxItem)?.Tag as string, out var result))
			{
				return SteelStairProfileTarget.Stringer;
			}
			return result;
		}
	}

	private void OKoeOsV7Isr()
	{
		zC5easT16F3.SketchImported = (SteelStairStairSketchData steelStairStairSketchData_0, string string_2) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				WxkeqVb5A2P();
				PageOU9EyRh(steelStairStairSketchData_0, string_2);
			}));
		};
	}

	private void EdFeOH6teod(object sender, RoutedEventArgs e)
	{
		try
		{
			zC5easT16F3.Mode = SteelStairHandlerMode.ImportSketch;
			l8Ceq9skUui("Chọn cầu thang sơ bộ (Stairs) hoặc nét tim vế trong Revit.", StatusLevel.Info);
			KuleOz6B6Xl();
		}
		catch (Exception ex)
		{
			l8Ceq9skUui(ex.Message, StatusLevel.Error);
		}
	}

	private void PageOU9EyRh(SteelStairStairSketchData steelStairStairSketchData_0, string string_2)
	{
		if (steelStairStairSketchData_0 == null)
		{
			l8Ceq9skUui(string_2 ?? "Đã hủy lấy thang sơ bộ.", StatusLevel.Info);
			return;
		}
		SteelStairDesign steelStairDesign_;
		try
		{
			steelStairDesign_ = NrneONX17sR();
		}
		catch
		{
			steelStairDesign_ = new SteelStairDesign
			{
				StartOnLeft = (((System.Windows.Controls.Primitives.ToggleButton)StartLeftCheck).IsChecked == true)
			};
		}
		StairSketchImportResult stairSketchImportResult = StairSketchInterpreter.r3vedhXPnMg(steelStairStairSketchData_0, steelStairDesign_);
		if (string.IsNullOrEmpty(stairSketchImportResult.Error))
		{
			List<string> list = new List<string>();
			aKSea8Oeirb = true;
			try
			{
				if (stairSketchImportResult.BaseLevel != null && stairSketchImportResult.TopLevel != null)
				{
					SteelStairLevel steelStairLevel = w12egrVd5q8(stairSketchImportResult.BaseLevel);
					SteelStairLevel steelStairLevel2 = w12egrVd5q8(stairSketchImportResult.TopLevel);
					if (steelStairLevel != null && steelStairLevel2 != null && steelStairLevel2.ElevationMm > steelStairLevel.ElevationMm)
					{
						((Selector)BaseLevelCombo).SelectedItem = steelStairLevel;
						((Selector)TopLevelCombo).SelectedItem = steelStairLevel2;
						list.Add("Level " + steelStairLevel.Name + " → " + steelStairLevel2.Name);
					}
				}
				CJEeOLPluvF(WidthBox, stairSketchImportResult.WidthMm, "rộng vế", list);
				CJEeOLPluvF(FlightGapBox, stairSketchImportResult.GapMm, "khe", list);
				CJEeOLPluvF(RunBox, stairSketchImportResult.RunMm, "chiều bằng vế", list);
				CJEeOLPluvF(LandingBox, stairSketchImportResult.LandingMm, "sâu chiếu nghỉ", list);
				CJEeOLPluvF(RiserBox, stairSketchImportResult.RiserMm, "cổ bậc", list);
				((System.Windows.Controls.Primitives.ToggleButton)StartLeftCheck).IsChecked = stairSketchImportResult.StartOnLeft;
				list.Add("chiếu nghỉ tầng " + ((!stairSketchImportResult.StartOnLeft) ? "phải" : "trái"));
				pmxeaLZ53Zi = true;
				xFGeaCRM3pa = stairSketchImportResult.OriginXMm / 304.8;
				R8xeaiB4DSe = stairSketchImportResult.OriginYMm / 304.8;
				c17eae0n9PN = stairSketchImportResult.RotationRad;
				PlacementText.Text = "Điểm đặt lấy từ thang sơ bộ (" + steelStairStairSketchData_0.SourceName + "). Góc hướng: " + (c17eae0n9PN * 180.0 / Math.PI).ToString("N1") + "°";
				PlacementText.Foreground = fspeOAWGI3k("SuccessBrush", Brushes.SeaGreen);
			}
			finally
			{
				aKSea8Oeirb = false;
			}
			XBneOT0eoEd();
			string text = "Đã lấy thang sơ bộ từ " + ((steelStairStairSketchData_0.Source == "Stairs") ? ("Stairs \"" + steelStairStairSketchData_0.SourceName + "\"") : "nét tim vế") + ":\n• " + string.Join(", ", list) + "\n• " + string.Join("\n• ", stairSketchImportResult.Notes);
			if (stairSketchImportResult.Warnings.Count > 0)
			{
				text = text + "\n\nLưu ý:\n• " + string.Join("\n• ", stairSketchImportResult.Warnings.Distinct());
			}
			l8Ceq9skUui("Đã lấy thang sơ bộ: " + string.Join(", ", list) + ".", (stairSketchImportResult.Warnings.Count <= 0) ? StatusLevel.Success : StatusLevel.Warning);
			MessageBox.Show(text, "Lấy thang sơ bộ từ Revit", MessageBoxButton.OK, (stairSketchImportResult.Warnings.Count <= 0) ? MessageBoxImage.Asterisk : MessageBoxImage.Exclamation);
		}
		else
		{
			l8Ceq9skUui(stairSketchImportResult.Error, StatusLevel.Warning);
			MessageBox.Show(stairSketchImportResult.Error, "Lấy thang sơ bộ", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private static void CJEeOLPluvF(LabeledTextBox labeledTextBox_0, double? nullable_0, string string_2, List<string> list_4)
	{
		if (labeledTextBox_0 != null && nullable_0.HasValue)
		{
			string text = ngQegQ7iRnn(nullable_0.Value);
			if (labeledTextBox_0.Text != text)
			{
				list_4.Add(string_2 + " " + text);
			}
			labeledTextBox_0.Text = text;
		}
	}

	public SteelStairDesignerWindow(UIApplication uiapplication_0, string string_2 = null)
	{
		InitializeComponent();
		oS8eqmihLOo();
		object obj;
		if (uiapplication_0 == null)
		{
			obj = null;
		}
		else
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				obj = null;
			}
			else
			{
				obj = activeUIDocument.Document;
				if (obj != null)
				{
					IDGeaVIqb3n = (Document)obj;
					zC5easT16F3 = new SteelStairHandler();
					XCCeaH9lH8C = ExternalEvent.Create(zC5easT16F3);
					zC5easT16F3.PlacementCompleted = (StairPlacementResult stairPlacementResult_0) =>
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							WxkeqVb5A2P();
							TNNeOdSyRiV(stairPlacementResult_0);
						}));
					};
					zC5easT16F3.GenerationCompleted = (bool bool_15, StairGenerationResult stairGenerationResult_0, string string_3) =>
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							OuveOpVH71m(bool_15, stairGenerationResult_0, string_3);
						}));
					};
					zC5easT16F3.ProfileCreated = (bool bool_15, StairProfileTypeResult stairProfileTypeResult_0, string string_3) =>
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							wbmeqbEFbRH(bool_15, stairProfileTypeResult_0, string_3);
						}));
					};
					zC5easT16F3.DetailProfilePicked = (SteelStairDetailProfileTarget steelStairDetailProfileTarget_0, DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0) =>
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							WxkeqVb5A2P();
							eNeeg5U6C3c(steelStairDetailProfileTarget_0, a8AYOMlVERNDKH3YYci3_0);
						}));
					};
					kP2eqXH8sfJ();
					OKoeOsV7Isr();
					wHdeqyEiJW1();
					vO9eq5QWhr3();
					Cm3eqKJwAhD();
					Vo3eOCVYIDI();
					zyheOigcCr9();
					C3ueg2PPjxQ();
					xSdegMdNye8(string_2);
					Loaded += (object sender, RoutedEventArgs e) =>
					{
						XBneOT0eoEd();
					};
					Closed += etgeqxHocNp;
					return;
				}
			}
		}
		throw new InvalidOperationException("Không có Project Revit đang mở.");
	}

	private void Vo3eOCVYIDI()
	{
		UuYeanYTEJV.AddRange(from Level level in new FilteredElementCollector(IDGeaVIqb3n).OfClass(typeof(Level))
			orderby level.Elevation
			select new SteelStairLevel
			{
				UniqueId = level.UniqueId,
				Name = level.Name,
				ElevationMm = UnitUtils.ConvertFromInternalUnits(level.Elevation, UnitTypeId.Millimeters)
			});
		((ItemsControl)BaseLevelCombo).ItemsSource = UuYeanYTEJV;
		((ItemsControl)TopLevelCombo).ItemsSource = UuYeanYTEJV;
		if (UuYeanYTEJV.Count > 0)
		{
			((Selector)BaseLevelCombo).SelectedIndex = 0;
		}
		if (UuYeanYTEJV.Count > 1)
		{
			((Selector)TopLevelCombo).SelectedIndex = UuYeanYTEJV.Count - 1;
		}
	}

	private void zyheOigcCr9(string string_2 = null, SteelStairProfileTarget? nullable_0 = null)
	{
		string text = (((Selector)ColumnProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc)?.Reference?.UniqueId;
		string text2 = (((Selector)BeamProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc)?.Reference?.UniqueId;
		string text3 = (((Selector)StringerProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc)?.Reference?.UniqueId;
		List<jt3NtOJMW4DjnVVdhJVc> second = ECQeOM7eZrZ(BuiltInCategory.OST_StructuralColumns);
		List<jt3NtOJMW4DjnVVdhJVc> second2 = ECQeOM7eZrZ(BuiltInCategory.OST_StructuralFraming);
		List<jt3NtOJMW4DjnVVdhJVc> list = mQneOlknbrp(SteelStairCatalogUse.Column).Concat(second).ToList();
		List<jt3NtOJMW4DjnVVdhJVc> list2 = mQneOlknbrp(SteelStairCatalogUse.Beam).Concat(second2).ToList();
		List<jt3NtOJMW4DjnVVdhJVc> list3 = mQneOlknbrp(SteelStairCatalogUse.Stringer).Concat(second2).ToList();
		((ItemsControl)ColumnProfileCombo).ItemsSource = list;
		((ItemsControl)BeamProfileCombo).ItemsSource = list2;
		((ItemsControl)StringerProfileCombo).ItemsSource = list3;
		NMleOeCq7rB((Selector)ColumnProfileCombo, list, (nullable_0 != SteelStairProfileTarget.Column) ? (text ?? ("HTCAT:" + StairProfileCatalog.gqXepHArteN(SteelStairCatalogUse.Column))) : string_2, "H", "I", "BOX", "HỘP");
		NMleOeCq7rB((Selector)BeamProfileCombo, list2, (nullable_0 != SteelStairProfileTarget.LandingBeam) ? (text2 ?? ("HTCAT:" + StairProfileCatalog.gqXepHArteN(SteelStairCatalogUse.Beam))) : string_2, "I", "H");
		NMleOeCq7rB((Selector)StringerProfileCombo, list3, (nullable_0 != SteelStairProfileTarget.Stringer) ? (text3 ?? ("HTCAT:" + StairProfileCatalog.gqXepHArteN(SteelStairCatalogUse.Stringer))) : string_2, "U", "C", "CHANNEL");
	}

	private static void NMleOeCq7rB(Selector selector_0, IList<jt3NtOJMW4DjnVVdhJVc> ilist_0, string string_2, params string[] fallbackTokens)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			int num = ilist_0.ToList().FindIndex((jt3NtOJMW4DjnVVdhJVc choice) => string.Equals(choice.Reference?.UniqueId, string_2, StringComparison.Ordinal));
			if (num >= 0)
			{
				selector_0.SelectedIndex = num;
				return;
			}
		}
		Iw2eOjqPPdB(selector_0, ilist_0, fallbackTokens);
	}

	private static IEnumerable<jt3NtOJMW4DjnVVdhJVc> mQneOlknbrp(SteelStairCatalogUse steelStairCatalogUse_0)
	{
		foreach (SteelStairProfileReference item in StairProfileCatalog.lbkepUttJdD(steelStairCatalogUse_0))
		{
			yield return new jt3NtOJMW4DjnVVdhJVc
			{
				DisplayName = "[Mẫu] " + item.TypeName,
				Reference = item,
				Section = new pCJa2pJM13AiTqUCAqmP
				{
					Kind = kPDeO9O6IgD(item.SectionKind, PreviewSectionKind.Rectangle),
					WidthMm = item.SectionWidthMm,
					HeightMm = item.SectionHeightMm,
					WebThicknessMm = item.WebThicknessMm,
					FlangeThicknessMm = item.FlangeThicknessMm
				}
			};
		}
	}

	private List<jt3NtOJMW4DjnVVdhJVc> ECQeOM7eZrZ(BuiltInCategory builtInCategory_0)
	{
		return (from FamilySymbol symbol in new FilteredElementCollector(IDGeaVIqb3n).OfCategory(builtInCategory_0).OfClass(typeof(FamilySymbol)).WhereElementIsElementType()
			orderby symbol.FamilyName, symbol.Name
			select symbol).Select((FamilySymbol symbol) =>
		{
			pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP2 = Ia5eOx6YTqd(symbol);
			SteelStairProfileReference steelStairProfileReference = StairProfileSectionReader.FABed4JkMp0(symbol);
			pCJa2pJM13AiTqUCAqmP2.Kind = kPDeO9O6IgD(steelStairProfileReference.SectionKind, pCJa2pJM13AiTqUCAqmP2.Kind);
			pCJa2pJM13AiTqUCAqmP2.WidthMm = Math.Max(10.0, steelStairProfileReference.SectionWidthMm);
			pCJa2pJM13AiTqUCAqmP2.HeightMm = Math.Max(10.0, steelStairProfileReference.SectionHeightMm);
			return new jt3NtOJMW4DjnVVdhJVc
			{
				DisplayName = symbol.FamilyName + " : " + symbol.Name,
				Reference = steelStairProfileReference,
				Section = pCJa2pJM13AiTqUCAqmP2
			};
		}).ToList();
	}

	private static PreviewSectionKind kPDeO9O6IgD(SteelStairSectionKind steelStairSectionKind_0, PreviewSectionKind previewSectionKind_0)
	{
		switch (steelStairSectionKind_0)
		{
		case SteelStairSectionKind.Hollow:
		case SteelStairSectionKind.Pipe:
			return PreviewSectionKind.Hollow;
		default:
			return previewSectionKind_0;
		case SteelStairSectionKind.IShape:
			return PreviewSectionKind.IShape;
		case SteelStairSectionKind.Channel:
			return PreviewSectionKind.Channel;
		case SteelStairSectionKind.Rectangle:
			return previewSectionKind_0;
		}
	}

	private static pCJa2pJM13AiTqUCAqmP Ia5eOx6YTqd(object object_4)
	{
		double num = RHCeOm2f4VY((Element)object_4, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, 100.0);
		double num2 = RHCeOm2f4VY((Element)object_4, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, num);
		object obj;
		if (object_4 == null)
		{
			obj = null;
		}
		else
		{
			obj = ((ElementType)object_4).FamilyName;
			if (obj != null)
			{
				goto IL_0037;
			}
		}
		obj = string.Empty;
		goto IL_0037;
		IL_004a:
		object obj2;
		string text = ((string?)obj + " " + (string?)obj2).ToUpperInvariant();
		PreviewSectionKind previewSectionKind = PreviewSectionKind.Rectangle;
		if (text.Contains("HSS") || text.Contains("HOLLOW") || text.Contains("BOX") || text.Contains("HỘP"))
		{
			previewSectionKind = PreviewSectionKind.Hollow;
		}
		else if (!text.Contains("CHANNEL") && !text.Contains("C SHAPE") && !text.Contains("C-") && !text.Contains("U-"))
		{
			if (text.Contains("I SHAPE") || text.Contains("WIDE FLANGE") || text.Contains("HEA") || text.Contains("HEB"))
			{
				previewSectionKind = PreviewSectionKind.IShape;
			}
		}
		else
		{
			previewSectionKind = PreviewSectionKind.Channel;
		}
		double val = RHCeOm2f4VY((Element)object_4, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_WEBTHICKNESS, Math.Max(4.0, num * 0.08));
		double val2 = RHCeOm2f4VY((Element)object_4, BuiltInParameter.STRUCTURAL_SECTION_ISHAPE_FLANGETHICKNESS, Math.Max(5.0, num2 * 0.07));
		if (previewSectionKind == PreviewSectionKind.Hollow)
		{
			val2 = (val = RHCeOm2f4VY((Element)object_4, BuiltInParameter.STRUCTURAL_SECTION_PIPESTANDARD_WALLNOMINALTHICKNESS, Math.Max(4.0, Math.Min(num, num2) * 0.06)));
		}
		return new pCJa2pJM13AiTqUCAqmP
		{
			Kind = previewSectionKind,
			WidthMm = Math.Max(10.0, num),
			HeightMm = Math.Max(10.0, num2),
			WebThicknessMm = Math.Min(Math.Max(2.0, val), Math.Max(2.0, num * 0.45)),
			FlangeThicknessMm = Math.Min(Math.Max(2.0, val2), Math.Max(2.0, num2 * 0.45))
		};
		IL_0037:
		if (object_4 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = ((Element)object_4).Name;
			if (obj2 != null)
			{
				goto IL_004a;
			}
		}
		obj2 = string.Empty;
		goto IL_004a;
	}

	private static double RHCeOm2f4VY(Element element_0, BuiltInParameter builtInParameter_0, double double_7)
	{
		Parameter parameter = element_0?.get_Parameter(builtInParameter_0);
		if (parameter == null || parameter.StorageType != StorageType.Double || !(parameter.AsDouble() > 1E-09))
		{
			return double_7;
		}
		return UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
	}

	private static void Iw2eOjqPPdB(Selector selector_0, IList<jt3NtOJMW4DjnVVdhJVc> ilist_0, params string[] tokens)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			if (num >= 0)
			{
				break;
			}
			string jsNJx8j3Ho9 = ilist_0[i].DisplayName ?? string.Empty;
			if (tokens.Any((string token) => jsNJx8j3Ho9.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0))
			{
				num = i;
			}
		}
		selector_0.SelectedIndex = ((num >= 0) ? num : 0);
	}

	private SteelStairDesign NrneONX17sR()
	{
		k5feq7OcbJe();
		SteelStairLevel tHTJxuq5LuR = ((Selector)BaseLevelCombo).SelectedItem as SteelStairLevel;
		SteelStairLevel CJsJx1tOTwV = ((Selector)TopLevelCombo).SelectedItem as SteelStairLevel;
		if (tHTJxuq5LuR != null && CJsJx1tOTwV != null && CJsJx1tOTwV.ElevationMm > tHTJxuq5LuR.ElevationMm)
		{
			SteelStairDesign steelStairDesign = new SteelStairDesign
			{
				DesignId = lhleaUQ2hna,
				Name = (string.IsNullOrWhiteSpace(DesignNameBox.Text) ? "Cầu thang thép" : DesignNameBox.Text.Trim()),
				Levels = UuYeanYTEJV.Where((SteelStairLevel level) => !(level.ElevationMm < tHTJxuq5LuR.ElevationMm - 0.1) && level.ElevationMm <= CJsJx1tOTwV.ElevationMm + 0.1).ToList(),
				StairWidthMm = RiQeOcbwBAp(WidthBox.Text, "Rộng mỗi vế"),
				FlightGapMm = RiQeOcbwBAp(FlightGapBox.Text, "Khe giữa hai vế"),
				FlightRunMm = RiQeOcbwBAp(RunBox.Text, "Chiếu bằng vế"),
				LandingDepthMm = RiQeOcbwBAp(LandingBox.Text, "Sâu chiếu nghỉ"),
				PreferredRiserMm = RiQeOcbwBAp(RiserBox.Text, "Cổ bậc mục tiêu"),
				StringerInsetMm = RiQeOcbwBAp(StringerInsetBox.Text, "Lùi xương khỏi mép"),
				TreadPlateThicknessMm = RiQeOcbwBAp(TreadThicknessBox.Text, "Dày tấm bậc"),
				LandingPlateThicknessMm = RiQeOcbwBAp(LandingThicknessBox.Text, "Dày tấm chiếu nghỉ"),
				StartOnLeft = (((System.Windows.Controls.Primitives.ToggleButton)StartLeftCheck).IsChecked == true),
				CreateColumns = (((System.Windows.Controls.Primitives.ToggleButton)CreateColumnsCheck).IsChecked == true),
				CreateTreadsAndLandings = (((System.Windows.Controls.Primitives.ToggleButton)CreatePlatesCheck).IsChecked == true),
				CreateRailing = (((System.Windows.Controls.Primitives.ToggleButton)CreateRailingCheck).IsChecked == true),
				RailingHeightMm = RiQeOcbwBAp(RailingHeightBox.Text, "Cao lan can"),
				RailingPostSpacingMm = RiQeOcbwBAp(RailingSpacingBox.Text, "Bước trụ lan can"),
				RailingBarSizeMm = RiQeOcbwBAp(RailingSizeBox.Text, "Cỡ thanh lan can"),
				RailingPostProfile = YVaegIcwuR9((Selector)RailingPostProfileCombo),
				HandrailProfile = YVaegIcwuR9((Selector)HandrailProfileCombo),
				TreadProfile = YVaegIcwuR9((Selector)TreadProfileCombo),
				RailingPostProfileRotationDeg = RiQeOcbwBAp(((System.Windows.Controls.TextBox)RailingPostRotationBox).Text, "Góc xoay profile trụ lan can"),
				HandrailProfileRotationDeg = RiQeOcbwBAp(((System.Windows.Controls.TextBox)HandrailRotationBox).Text, "Góc xoay profile tay vịn"),
				TreadProfileRotationDeg = RiQeOcbwBAp(((System.Windows.Controls.TextBox)TreadRotationBox).Text, "Góc xoay profile bậc"),
				MirrorRailingPostProfile = (((System.Windows.Controls.Primitives.ToggleButton)MirrorRailingPostProfileCheck).IsChecked == true),
				MirrorHandrailProfile = (((System.Windows.Controls.Primitives.ToggleButton)MirrorHandrailProfileCheck).IsChecked == true),
				MirrorTreadProfile = (((System.Windows.Controls.Primitives.ToggleButton)MirrorTreadProfileCheck).IsChecked == true),
				ColumnProfile = SelectedProfile((Selector)ColumnProfileCombo),
				LandingBeamProfile = SelectedProfile((Selector)BeamProfileCombo),
				StringerProfile = SelectedProfile((Selector)StringerProfileCombo),
				Construction = Y3eeaBpPC5X,
				Drawing = g7SeaReAhq5,
				ViewEdits = GG5eaJOiaxn,
				RevitModelMode = SteelStairRevitModelMode.DirectShape,
				Placement = new SteelStairPlacementInfo
				{
					HasPlacement = pmxeaLZ53Zi,
					OriginXInternal = xFGeaCRM3pa,
					OriginYInternal = R8xeaiB4DSe,
					RotationRad = c17eae0n9PN
				}
			};
			string text = steelStairDesign.Validate();
			if (!string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException(text);
			}
			return steelStairDesign;
		}
		throw new InvalidOperationException("Level kết thúc phải nằm cao hơn Level bắt đầu.");
	}

	private static SteelStairProfileReference SelectedProfile(Selector comboBox)
	{
		jt3NtOJMW4DjnVVdhJVc jt3NtOJMW4DjnVVdhJVc2 = comboBox.SelectedItem as jt3NtOJMW4DjnVVdhJVc;
		if (jt3NtOJMW4DjnVVdhJVc2?.Reference != null)
		{
			return new SteelStairProfileReference
			{
				UniqueId = jt3NtOJMW4DjnVVdhJVc2.Reference.UniqueId,
				FamilyName = jt3NtOJMW4DjnVVdhJVc2.Reference.FamilyName,
				TypeName = jt3NtOJMW4DjnVVdhJVc2.Reference.TypeName,
				SectionWidthMm = jt3NtOJMW4DjnVVdhJVc2.Reference.SectionWidthMm,
				SectionHeightMm = jt3NtOJMW4DjnVVdhJVc2.Reference.SectionHeightMm,
				SectionKind = jt3NtOJMW4DjnVVdhJVc2.Reference.SectionKind,
				WebThicknessMm = jt3NtOJMW4DjnVVdhJVc2.Reference.WebThicknessMm,
				FlangeThicknessMm = jt3NtOJMW4DjnVVdhJVc2.Reference.FlangeThicknessMm
			};
		}
		return new SteelStairProfileReference();
	}

	private static double RiQeOcbwBAp(string string_2, string string_3)
	{
		if (!double.TryParse(string_2, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(string_2, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			throw new InvalidOperationException(string_3 + " không phải là số hợp lệ.");
		}
		return result;
	}

	private void XBneOT0eoEd()
	{
		if (!IsLoaded || PreviewCanvas == null || aKSea8Oeirb)
		{
			return;
		}
		try
		{
			SteelStairDesign steelStairDesign = (NaWealQSpXN = NrneONX17sR());
			UoxeaMHqOYS = StairGeometryBuilder.tpXeAB1eYI9(steelStairDesign);
			oA8eO39sML5(steelStairDesign, UoxeaMHqOYS);
			G0weO0CfCdk(UoxeaMHqOYS);
			AICeqSotGee(steelStairDesign, UoxeaMHqOYS);
			vnAeqd35nyl();
			HijeOPa53v0();
			zbleOBNRkGe();
			zvYeOYrMpCW(steelStairDesign, UoxeaMHqOYS);
			CgoeqOjUSc3(steelStairDesign, UoxeaMHqOYS);
			l8Ceq9skUui("Hình học hợp lệ. Sẵn sàng chọn điểm đặt.", StatusLevel.Success);
		}
		catch (Exception ex)
		{
			UoxeaMHqOYS = null;
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Clear();
			((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Clear();
			SummaryText.Text = ex.Message;
			l8Ceq9skUui(ex.Message, StatusLevel.Warning);
		}
	}

	private void oA8eO39sML5(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1)
	{
		int val = (((Selector)PlanStoryCombo).SelectedItem as QNiENuJMKBjqDrh9EU4Y)?.StoryIndex ?? 0;
		int LjGJxavZcgY = (((Selector)SectionFlightCombo).SelectedItem as E79CxGJMotXS1lo1n7jg)?.FlightIndex ?? 0;
		List<QNiENuJMKBjqDrh9EU4Y> list = new List<QNiENuJMKBjqDrh9EU4Y>();
		for (int i = 0; i + 1 < steelStairDesign_1.Levels.Count; i++)
		{
			list.Add(new QNiENuJMKBjqDrh9EU4Y
			{
				StoryIndex = i,
				DisplayName = $"Tầng {i + 1}: {steelStairDesign_1.Levels[i].Name} → {steelStairDesign_1.Levels[i + 1].Name}"
			});
		}
		((ItemsControl)PlanStoryCombo).ItemsSource = list;
		((Selector)PlanStoryCombo).SelectedIndex = ((list.Count != 0) ? Math.Max(0, Math.Min(list.Count - 1, val)) : (-1));
		List<E79CxGJMotXS1lo1n7jg> list2 = steelStairGeometry_1.Flights.OrderBy((StairFlightGeometry item) => item.FlightIndex).Select((StairFlightGeometry item) =>
		{
			List<StairMemberLine> list3 = steelStairGeometry_1.StructuralMembers.Where((StairMemberLine member) => member.Role == SteelStairMemberRole.Stringer && member.FlightIndex == item.FlightIndex).ToList();
			string value = ((list3.Count == 0) ? "?" : cSZeOZfCGum(steelStairDesign_1, list3.Min((StairMemberLine member) => Math.Min(member.Start.Z, member.End.Z))));
			string value2 = ((list3.Count == 0) ? "?" : cSZeOZfCGum(steelStairDesign_1, list3.Max((StairMemberLine member) => Math.Max(member.Start.Z, member.End.Z))));
			return new E79CxGJMotXS1lo1n7jg
			{
				FlightIndex = item.FlightIndex,
				DisplayName = $"Tầng {item.StoryIndex + 1} · Vế {item.FlightIndex % 2 + 1}: {value} → {value2}"
			};
		}).ToList();
		((ItemsControl)SectionFlightCombo).ItemsSource = list2;
		int val2 = list2.FindIndex((E79CxGJMotXS1lo1n7jg item) => item.FlightIndex == LjGJxavZcgY);
		((Selector)SectionFlightCombo).SelectedIndex = ((list2.Count != 0) ? Math.Max(0, val2) : (-1));
	}

	private static string cSZeOZfCGum(SteelStairDesign steelStairDesign_1, double double_7)
	{
		double num = steelStairDesign_1.Levels.Min((SteelStairLevel level) => level.ElevationMm);
		double xuOJxowsycc = num + double_7;
		SteelStairLevel steelStairLevel = steelStairDesign_1.Levels.FirstOrDefault((SteelStairLevel item) => Math.Abs(item.ElevationMm - xuOJxowsycc) < 1.0);
		if (steelStairLevel != null)
		{
			return steelStairLevel.Name;
		}
		return $"+{double_7:N0}";
	}

	private void HijeOPa53v0()
	{
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals38 = new _003C_003Ec__DisplayClass45_0();
		CS_0024_003C_003E8__locals38.St4JxtuiGwJ = this;
		if (PlanPreviewCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Clear();
		if (NaWealQSpXN == null || UoxeaMHqOYS == null || !(((FrameworkElement)PlanPreviewCanvas).ActualWidth >= 20.0) || !(((Selector)PlanStoryCombo).SelectedItem is QNiENuJMKBjqDrh9EU4Y qNiENuJMKBjqDrh9EU4Y) || qNiENuJMKBjqDrh9EU4Y.StoryIndex + 1 >= NaWealQSpXN.Levels.Count)
		{
			return;
		}
		CS_0024_003C_003E8__locals38.b0AJmnG1esx = qNiENuJMKBjqDrh9EU4Y.StoryIndex;
		double num = NaWealQSpXN.Levels.Min((SteelStairLevel level) => level.ElevationMm);
		CS_0024_003C_003E8__locals38.jc6JxzupI9v = NaWealQSpXN.Levels[CS_0024_003C_003E8__locals38.b0AJmnG1esx].ElevationMm - num;
		CS_0024_003C_003E8__locals38.eNvJmVTcnHr = NaWealQSpXN.Levels[CS_0024_003C_003E8__locals38.b0AJmnG1esx + 1].ElevationMm - num;
		CS_0024_003C_003E8__locals38.aFQJxdbJes0 = Math.Min((((FrameworkElement)PlanPreviewCanvas).ActualWidth - 108.0) / Math.Max(1.0, UoxeaMHqOYS.TotalLengthMm), (((FrameworkElement)PlanPreviewCanvas).ActualHeight - 108.0) / Math.Max(1.0, UoxeaMHqOYS.TotalWidthMm));
		CS_0024_003C_003E8__locals38.aFQJxdbJes0 = Math.Max(0.01, CS_0024_003C_003E8__locals38.aFQJxdbJes0);
		double num2 = UoxeaMHqOYS.TotalLengthMm * CS_0024_003C_003E8__locals38.aFQJxdbJes0;
		double num3 = UoxeaMHqOYS.TotalWidthMm * CS_0024_003C_003E8__locals38.aFQJxdbJes0;
		CS_0024_003C_003E8__locals38.iJ0JxYtM23v = (((FrameworkElement)PlanPreviewCanvas).ActualWidth - num2) / 2.0;
		CS_0024_003C_003E8__locals38.FLyJxpHUtsI = (((FrameworkElement)PlanPreviewCanvas).ActualHeight - num3) / 2.0;
		foreach (StairPlateGeometry item in UoxeaMHqOYS.Plates.Where((StairPlateGeometry plate) => !(plate.TopZ < CS_0024_003C_003E8__locals38.jc6JxzupI9v - 1.0) && plate.TopZ <= CS_0024_003C_003E8__locals38.eNvJmVTcnHr + 1.0))
		{
			Polygon polygon = new Polygon
			{
				Stroke = ((item.Role != SteelStairPlateRole.Landing) ? fspeOAWGI3k("BorderBrush", Brushes.Gray) : fspeOAWGI3k("AccentBrush", Brushes.SteelBlue)),
				Fill = ((item.Role != SteelStairPlateRole.Landing) ? fspeOAWGI3k("PanelBgBrush", Brushes.Transparent) : fspeOAWGI3k("AccentVeryLightBrush", Brushes.Transparent)),
				StrokeThickness = ((item.Role != SteelStairPlateRole.Landing) ? 0.7 : 1.8),
				Opacity = 0.9
			};
			polygon.Points.Add(CS_0024_003C_003E8__locals38.z1rJxkkGmyx(item.MinX, item.MinY));
			polygon.Points.Add(CS_0024_003C_003E8__locals38.z1rJxkkGmyx(item.MaxX, item.MinY));
			polygon.Points.Add(CS_0024_003C_003E8__locals38.z1rJxkkGmyx(item.MaxX, item.MaxY));
			polygon.Points.Add(CS_0024_003C_003E8__locals38.z1rJxkkGmyx(item.MinX, item.MaxY));
			((System.Windows.Controls.Panel)PlanPreviewCanvas).Children.Add(polygon);
			if (item.Role == SteelStairPlateRole.Landing)
			{
				Point point_ = CS_0024_003C_003E8__locals38.z1rJxkkGmyx((item.MinX + item.MaxX) / 2.0, (item.MinY + item.MaxY) / 2.0);
				m7ZeOXI5URM((System.Windows.Controls.Panel)PlanPreviewCanvas, $"+{item.TopZ:N0}", point_, fspeOAWGI3k("TextPrimaryBrush", Brushes.White), 11.0, bool_15: true);
			}
		}
		foreach (StairMemberLine item2 in UoxeaMHqOYS.StructuralMembers.OrderBy((StairMemberLine item) => (item.Role == SteelStairMemberRole.Column) ? 1 : 0))
		{
			if (item2.StoryIndex != CS_0024_003C_003E8__locals38.b0AJmnG1esx && item2.Role != SteelStairMemberRole.Column && (item2.Role != SteelStairMemberRole.LandingBeam || !(item2.Start.Z >= CS_0024_003C_003E8__locals38.jc6JxzupI9v - 1.0) || !(item2.Start.Z <= CS_0024_003C_003E8__locals38.eNvJmVTcnHr + 1.0)))
			{
				continue;
			}
			double double_ = lWSeOfY3GdD(item2);
			HsKeORPb7ek((System.Windows.Controls.Panel)PlanPreviewCanvas, item2, FBZeO2LqU96(item2.Role), (double x, double num5) =>
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals38.iJ0JxYtM23v + x * CS_0024_003C_003E8__locals38.aFQJxdbJes0, CS_0024_003C_003E8__locals38.FLyJxpHUtsI + (CS_0024_003C_003E8__locals38.St4JxtuiGwJ.UoxeaMHqOYS.TotalWidthMm - num5) * CS_0024_003C_003E8__locals38.aFQJxdbJes0);
			}, xVZeOkbp3Mf(item2.Role), double_);
			object showPlanBeamLabelsCheck = ShowPlanBeamLabelsCheck;
			if (showPlanBeamLabelsCheck != null && ((System.Windows.Controls.Primitives.ToggleButton)showPlanBeamLabelsCheck).IsChecked == true && (item2.Role == SteelStairMemberRole.LandingBeam || item2.Role == SteelStairMemberRole.Stringer))
			{
				a4LeOJLNjY4((Canvas)PlanPreviewCanvas, item2, (double x, double num5) =>
				{
					//IL_002f: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals38.iJ0JxYtM23v + x * CS_0024_003C_003E8__locals38.aFQJxdbJes0, CS_0024_003C_003E8__locals38.FLyJxpHUtsI + (CS_0024_003C_003E8__locals38.St4JxtuiGwJ.UoxeaMHqOYS.TotalWidthMm - num5) * CS_0024_003C_003E8__locals38.aFQJxdbJes0);
				}, Kl5eODOmqCJ(item2.Role), XPMeObSIqnQ());
			}
		}
		List<IGrouping<int, StairMemberLine>> list = (from member in UoxeaMHqOYS.StructuralMembers
			where member.Role == SteelStairMemberRole.Stringer && member.StoryIndex == CS_0024_003C_003E8__locals38.b0AJmnG1esx
			group member by member.FlightIndex into @group
			orderby @group.Key
			select @group).ToList();
		int num4 = 1;
		foreach (IGrouping<int, StairMemberLine> item3 in list)
		{
			StairMemberLine stairMemberLine = item3.OrderByDescending((StairMemberLine member) => Math.Abs(member.End.Z - member.Start.Z)).First();
			bool flag = num4 == 2;
			double y = item3.Average((StairMemberLine member) => (member.Start.Y + member.End.Y) / 2.0);
			Point point_2 = CS_0024_003C_003E8__locals38.z1rJxkkGmyx(stairMemberLine.Start.X, y);
			Point point_3 = CS_0024_003C_003E8__locals38.z1rJxkkGmyx(stairMemberLine.End.X, y);
			IFreOroiHSV((System.Windows.Controls.Panel)PlanPreviewCanvas, point_2, point_3, flag ? fspeOAWGI3k("AccentBrush", Brushes.SteelBlue) : fspeOAWGI3k("PrimaryBrush", Brushes.Teal), $"Vế {num4} · LÊN", flag ? new DoubleCollection { 8.0, 5.0 } : null);
			if (num4 == 1)
			{
				m7ZeOXI5URM((System.Windows.Controls.Panel)PlanPreviewCanvas, (CS_0024_003C_003E8__locals38.b0AJmnG1esx != 0) ? "CHIẾU TẦNG" : "CHÂN THANG ĐÁY", new Point(point_2.X, point_2.Y + 22.0), (CS_0024_003C_003E8__locals38.b0AJmnG1esx == 0) ? fspeOAWGI3k("WarningBrush", Brushes.DarkOrange) : fspeOAWGI3k("AccentBrush", Brushes.SteelBlue), 11.0, bool_15: true);
			}
			num4++;
		}
		m7ZeOXI5URM((System.Windows.Controls.Panel)PlanPreviewCanvas, $"{qNiENuJMKBjqDrh9EU4Y.DisplayName}   |   Khung {UoxeaMHqOYS.TotalLengthMm:N0} × {UoxeaMHqOYS.TotalWidthMm:N0} mm", new Point(12.0, 10.0), fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 11.0, bool_15: false);
	}

	private static void HsKeORPb7ek(System.Windows.Controls.Panel panel_0, StairMemberLine stairMemberLine_0, pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_0, Func<double, double, Point> func_0, Brush brush_0, double double_7)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		double num = stairMemberLine_0.End.X - stairMemberLine_0.Start.X;
		double num2 = stairMemberLine_0.End.Y - stairMemberLine_0.Start.Y;
		double num3 = stairMemberLine_0.End.Z - stairMemberLine_0.Start.Z;
		double num4 = Math.Sqrt(num * num + num2 * num2);
		if (num4 >= 1E-06)
		{
			double num5 = num / num4;
			double num6 = num2 / num4;
			double num7 = 0.0 - num6;
			double num8 = num5;
			double num9 = pCJa2pJM13AiTqUCAqmP_0.WidthMm / 2.0;
			double num10 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
			double num11 = ((num10 >= 1E-06) ? (pCJa2pJM13AiTqUCAqmP_0.HeightMm * Math.Abs(num3) / num10 / 2.0) : 0.0);
			Polygon polygon = new Polygon
			{
				Fill = brush_0,
				Stroke = brush_0,
				StrokeThickness = 0.8,
				Opacity = 0.82
			};
			polygon.Points.Add(func_0(stairMemberLine_0.Start.X - num5 * num11 - num7 * num9, stairMemberLine_0.Start.Y - num6 * num11 - num8 * num9));
			polygon.Points.Add(func_0(stairMemberLine_0.Start.X - num5 * num11 + num7 * num9, stairMemberLine_0.Start.Y - num6 * num11 + num8 * num9));
			polygon.Points.Add(func_0(stairMemberLine_0.End.X + num5 * num11 + num7 * num9, stairMemberLine_0.End.Y + num6 * num11 + num8 * num9));
			polygon.Points.Add(func_0(stairMemberLine_0.End.X + num5 * num11 - num7 * num9, stairMemberLine_0.End.Y + num6 * num11 - num8 * num9));
			panel_0.Children.Add(polygon);
		}
		else
		{
			double double_8 = ((Math.Abs(double_7) <= 0.5) ? 1.0 : double_7);
			double double_9 = 0.0;
			double double_10 = 0.0;
			double double_11 = ((Math.Abs(double_7) <= 0.5) ? 1.0 : double_7);
			O7QeOvHnRyx((Canvas)panel_0, pCJa2pJM13AiTqUCAqmP_0, stairMemberLine_0.Start.X, stairMemberLine_0.Start.Y, double_8, double_9, double_10, double_11, func_0, brush_0);
		}
	}

	private void a4LeOJLNjY4(Canvas canvas_0, StairMemberLine stairMemberLine_0, Func<double, double, Point> func_0, string string_2, double double_7)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(string_2))
		{
			return;
		}
		Point val = func_0(stairMemberLine_0.Start.X, stairMemberLine_0.Start.Y);
		Point val2 = func_0(stairMemberLine_0.End.X, stairMemberLine_0.End.Y);
		double num = val2.X - val.X;
		double num2 = val2.Y - val.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= Math.Max(45.0, double_7 * 4.0))
		{
			double num4 = Math.Atan2(num2, num) * 180.0 / Math.PI;
			if (!(num4 <= 90.0))
			{
				num4 -= 180.0;
			}
			if (!(num4 >= -90.0))
			{
				num4 += 180.0;
			}
			double num5 = Math.Max(7.0, double_7 * 0.65);
			double num6 = (0.0 - num2) / num3;
			double num7 = num / num3;
			TextBlock child = new TextBlock
			{
				Text = string_2,
				FontSize = double_7,
				FontWeight = FontWeights.SemiBold,
				Foreground = ((stairMemberLine_0.Role != SteelStairMemberRole.LandingBeam) ? fspeOAWGI3k("PrimaryBrush", Brushes.Teal) : fspeOAWGI3k("TextPrimaryBrush", Brushes.White))
			};
			Border border = new Border
			{
				Background = fspeOAWGI3k("CanvasBgBrush", Brushes.Black),
				Padding = new Thickness(2.0, 0.0, 2.0, 0.0),
				Child = child,
				Opacity = 0.94,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num4)
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Point val3 = new Point((val.X + val2.X) / 2.0 + num6 * num5, (val.Y + val2.Y) / 2.0 + num7 * num5);
			double x = val3.X;
			Size desiredSize = border.DesiredSize;
			Canvas.SetLeft(border, x - desiredSize.Width / 2.0);
			double y = val3.Y;
			desiredSize = border.DesiredSize;
			Canvas.SetTop(border, y - desiredSize.Height / 2.0);
			System.Windows.Controls.Panel.SetZIndex(border, 20);
			canvas_0.Children.Add(border);
		}
	}

	private string Kl5eODOmqCJ(SteelStairMemberRole steelStairMemberRole_0)
	{
		jt3NtOJMW4DjnVVdhJVc jt3NtOJMW4DjnVVdhJVc2 = ((steelStairMemberRole_0 != SteelStairMemberRole.Stringer) ? (((Selector)BeamProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc) : (((Selector)StringerProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc));
		object obj;
		if (jt3NtOJMW4DjnVVdhJVc2 == null)
		{
			obj = null;
		}
		else
		{
			SteelStairProfileReference reference = jt3NtOJMW4DjnVVdhJVc2.Reference;
			if (reference == null)
			{
				obj = null;
			}
			else
			{
				obj = reference.TypeName;
				if (obj != null)
				{
					goto IL_0025;
				}
			}
		}
		obj = jt3NtOJMW4DjnVVdhJVc2?.DisplayName;
		goto IL_0025;
		IL_0025:
		string text = (string)obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		if (steelStairMemberRole_0 == SteelStairMemberRole.Stringer)
		{
			return "XƯƠNG · " + text;
		}
		return "DẦM CN · " + text;
	}

	private double XPMeObSIqnQ()
	{
		if (!double.TryParse(((System.Windows.Controls.TextBox)PlanLabelSizeBox)?.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(((System.Windows.Controls.TextBox)PlanLabelSizeBox)?.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			result = 12.0;
		}
		return Math.Max(8.0, Math.Min(36.0, result));
	}

	private static void O7QeOvHnRyx(Canvas canvas_0, pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_0, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, Func<double, double, Point> func_0, Brush brush_0)
	{
		double widthMm = pCJa2pJM13AiTqUCAqmP_0.WidthMm;
		double heightMm = pCJa2pJM13AiTqUCAqmP_0.HeightMm;
		double num = Math.Min(pCJa2pJM13AiTqUCAqmP_0.WebThicknessMm, widthMm);
		double num2 = Math.Min(pCJa2pJM13AiTqUCAqmP_0.FlangeThicknessMm, heightMm);
		if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.IShape)
		{
			if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Channel)
			{
				if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Hollow)
				{
					XCZegKcsTZL(0.0, 0.0, widthMm, heightMm);
					return;
				}
				XCZegKcsTZL((0.0 - (widthMm - num)) / 2.0, 0.0, num, heightMm);
				XCZegKcsTZL((widthMm - num) / 2.0, 0.0, num, heightMm);
				XCZegKcsTZL(0.0, (0.0 - (heightMm - num2)) / 2.0, Math.Max(2.0, widthMm - 2.0 * num), num2);
				XCZegKcsTZL(0.0, (heightMm - num2) / 2.0, Math.Max(2.0, widthMm - 2.0 * num), num2);
			}
			else
			{
				XCZegKcsTZL((0.0 - (widthMm - num)) / 2.0, 0.0, num, heightMm);
				XCZegKcsTZL(0.0, (0.0 - (heightMm - num2)) / 2.0, widthMm, num2);
				XCZegKcsTZL(0.0, (heightMm - num2) / 2.0, widthMm, num2);
			}
		}
		else
		{
			XCZegKcsTZL(0.0, 0.0, num, Math.Max(2.0, heightMm - 2.0 * num2));
			XCZegKcsTZL(0.0, (0.0 - (heightMm - num2)) / 2.0, widthMm, num2);
			XCZegKcsTZL(0.0, (heightMm - num2) / 2.0, widthMm, num2);
		}
		void XCZegKcsTZL(double num7, double num8, double num4, double num6)
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			double num3 = num4 / 2.0;
			double num5 = num6 / 2.0;
			Polygon polygon = new Polygon
			{
				Fill = brush_0,
				Stroke = brush_0,
				StrokeThickness = 0.7,
				Opacity = 0.9
			};
			Point[] array = new Point[4]
			{
				new Point(num7 - num3, num8 - num5),
				new Point(num7 + num3, num8 - num5),
				new Point(num7 + num3, num8 + num5),
				new Point(num7 - num3, num8 + num5)
			};
			for (int i = 0; i < array.Length; i++)
			{
				Point val = array[i];
				polygon.Points.Add(func_0(double_7 + double_9 * val.X + double_11 * val.Y, double_8 + double_10 * val.X + double_12 * val.Y));
			}
			canvas_0.Children.Add(polygon);
		}
	}

	private void zbleOBNRkGe()
	{
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass51_0 CS_0024_003C_003E8__locals93 = new _003C_003Ec__DisplayClass51_0();
		CS_0024_003C_003E8__locals93.i7NJmBk0yNK = this;
		((System.Windows.Controls.Panel)SectionPreviewCanvas).Children.Clear();
		if (NaWealQSpXN == null || UoxeaMHqOYS == null || ((FrameworkElement)SectionPreviewCanvas).ActualWidth < 20.0)
		{
			return;
		}
		CS_0024_003C_003E8__locals93.nyDJmZ6FLNs = ((Selector)SectionFlightCombo).SelectedItem as E79CxGJMotXS1lo1n7jg;
		if (CS_0024_003C_003E8__locals93.nyDJmZ6FLNs == null)
		{
			return;
		}
		StairFlightGeometry stairFlightGeometry = UoxeaMHqOYS.Flights.FirstOrDefault((StairFlightGeometry item) => item.FlightIndex == CS_0024_003C_003E8__locals93.nyDJmZ6FLNs.FlightIndex);
		List<StairMemberLine> source = UoxeaMHqOYS.StructuralMembers.Where((StairMemberLine member) => member.Role == SteelStairMemberRole.Stringer && member.FlightIndex == CS_0024_003C_003E8__locals93.nyDJmZ6FLNs.FlightIndex && !string.IsNullOrWhiteSpace(member.ContinuousPathId)).ToList();
		CS_0024_003C_003E8__locals93.sAfJmPpuZ3E = source.Select((StairMemberLine member) => member.ContinuousPathId).FirstOrDefault();
		List<StairMemberLine> list = (from member in source
			where member.ContinuousPathId == CS_0024_003C_003E8__locals93.sAfJmPpuZ3E
			orderby member.SegmentIndex
			select member).ToList();
		if (stairFlightGeometry == null || list.Count == 0)
		{
			return;
		}
		StairMemberLine stairMemberLine = list.OrderByDescending((StairMemberLine member) => Math.Abs(member.End.Z - member.Start.Z)).First();
		CS_0024_003C_003E8__locals93.ziwJmRAoJsX = list.Min((StairMemberLine member) => Math.Min(member.Start.Z, member.End.Z));
		CS_0024_003C_003E8__locals93.lsrJmJoSDgA = list.Max((StairMemberLine member) => Math.Max(member.Start.Z, member.End.Z));
		List<StairPlateGeometry> list2 = (from plate in UoxeaMHqOYS.Plates
			where plate.Role == SteelStairPlateRole.Tread && plate.FlightIndex == CS_0024_003C_003E8__locals93.nyDJmZ6FLNs.FlightIndex
			orderby plate.StepIndex
			select plate).ToList();
		List<StairPlateGeometry> list3 = UoxeaMHqOYS.Plates.Where((StairPlateGeometry plate) =>
		{
			if (plate.Role != SteelStairPlateRole.Landing)
			{
				return false;
			}
			return Math.Abs(plate.TopZ - CS_0024_003C_003E8__locals93.ziwJmRAoJsX) < 1.0 || Math.Abs(plate.TopZ - CS_0024_003C_003E8__locals93.lsrJmJoSDgA) < 1.0;
		}).ToList();
		List<StairPlateGeometry> list4 = list3.Concat(list2).ToList();
		pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP2 = FBZeO2LqU96(SteelStairMemberRole.Column);
		List<StairMemberLine> list5 = (from member in UoxeaMHqOYS.StructuralMembers
			where member.Role == SteelStairMemberRole.Column
			group member by member.Start.X.ToString("N3", CultureInfo.InvariantCulture) into @group
			select @group.First()).ToList();
		double num = list.Min((StairMemberLine member) => Math.Min(member.Start.X, member.End.X));
		double num2 = list.Max((StairMemberLine member) => Math.Max(member.Start.X, member.End.X));
		CS_0024_003C_003E8__locals93.Md6JmbYuNl8 = ((list4.Count <= 0) ? num : Math.Min(num, list4.Min((StairPlateGeometry plate) => plate.MinX)));
		double num3 = ((list4.Count <= 0) ? num2 : Math.Max(num2, list4.Max((StairPlateGeometry plate) => plate.MaxX)));
		if (list5.Count > 0)
		{
			CS_0024_003C_003E8__locals93.Md6JmbYuNl8 = Math.Min(CS_0024_003C_003E8__locals93.Md6JmbYuNl8, list5.Min((StairMemberLine member) => member.Start.X) - pCJa2pJM13AiTqUCAqmP2.WidthMm / 2.0);
			num3 = Math.Max(num3, list5.Max((StairMemberLine member) => member.Start.X) + pCJa2pJM13AiTqUCAqmP2.WidthMm / 2.0);
		}
		CS_0024_003C_003E8__locals93.bhLJmG8JKsr = CS_0024_003C_003E8__locals93.ziwJmRAoJsX - 350.0;
		double num4 = CS_0024_003C_003E8__locals93.lsrJmJoSDgA + NaWealQSpXN.RailingHeightMm + 250.0;
		CS_0024_003C_003E8__locals93.y3SJmDK7IVx = 50.0;
		CS_0024_003C_003E8__locals93.RcSJmvLCLIJ = Math.Min((((FrameworkElement)SectionPreviewCanvas).ActualWidth - CS_0024_003C_003E8__locals93.y3SJmDK7IVx * 2.0) / Math.Max(1.0, num3 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8), (((FrameworkElement)SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx * 2.0) / Math.Max(1.0, num4 - CS_0024_003C_003E8__locals93.bhLJmG8JKsr));
		CS_0024_003C_003E8__locals93.RcSJmvLCLIJ = Math.Max(0.01, CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
		foreach (StairPlateGeometry item in list3)
		{
			gSyeOGCK4nd((System.Windows.Controls.Panel)SectionPreviewCanvas, item, (double num6, double z) =>
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
			}, fspeOAWGI3k("AccentBrush", Brushes.SteelBlue), 2.0);
		}
		foreach (StairPlateGeometry item2 in list2)
		{
			if (NaWealQSpXN.TreadProfile?.CurveLoops == null || NaWealQSpXN.TreadProfile.CurveLoops.Count <= 0)
			{
				gSyeOGCK4nd((System.Windows.Controls.Panel)SectionPreviewCanvas, item2, (double num6, double z) =>
				{
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
				}, fspeOAWGI3k("BorderBrush", Brushes.Gray), 1.0);
			}
			else
			{
				jC3eOhqtUm7((System.Windows.Controls.Panel)SectionPreviewCanvas, item2, NaWealQSpXN, (double num6, double z) =>
				{
					//IL_003d: Unknown result type (might be due to invalid IL or missing references)
					return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
				}, fspeOAWGI3k("BorderBrush", Brushes.Gray));
			}
		}
		foreach (StairMemberLine item3 in list5)
		{
			LKyeOwI1nRJ((System.Windows.Controls.Panel)SectionPreviewCanvas, item3.Start, item3.End, pCJa2pJM13AiTqUCAqmP2.WidthMm, (double num6, double z) =>
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
			}, fspeOAWGI3k("InfoBrush", Brushes.SteelBlue));
		}
		pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_ = FBZeO2LqU96(SteelStairMemberRole.LandingBeam);
		foreach (StairMemberLine item4 in (from member in UoxeaMHqOYS.StructuralMembers.Where((StairMemberLine member) =>
			{
				if (member.Role != SteelStairMemberRole.LandingBeam || !(Math.Abs(member.End.Y - member.Start.Y) > 1.0))
				{
					return false;
				}
				return !(Math.Abs(member.Start.Z - CS_0024_003C_003E8__locals93.ziwJmRAoJsX) >= 1.0) || Math.Abs(member.Start.Z - CS_0024_003C_003E8__locals93.lsrJmJoSDgA) < 1.0;
			})
			group member by $"{member.Start.X:N3}|{member.Start.Z:N3}" into @group
			select @group.First()).ToList())
		{
			naLeO60VC6l((Canvas)SectionPreviewCanvas, pCJa2pJM13AiTqUCAqmP_, item4.Start.X, item4.Start.Z, (double num6, double z) =>
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
			}, fspeOAWGI3k("BorderDarkBrush", Brushes.Gray));
		}
		pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP3 = FBZeO2LqU96(SteelStairMemberRole.Stringer);
		foreach (StairMemberLine item5 in list)
		{
			LKyeOwI1nRJ((System.Windows.Controls.Panel)SectionPreviewCanvas, item5.Start, item5.End, pCJa2pJM13AiTqUCAqmP3.HeightMm, (double num6, double z) =>
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
			}, fspeOAWGI3k("PrimaryBrush", Brushes.Teal));
		}
		foreach (StairMemberLine item6 in UoxeaMHqOYS.RailingMembers.Where((StairMemberLine item) => item.FlightIndex == CS_0024_003C_003E8__locals93.nyDJmZ6FLNs.FlightIndex))
		{
			ProfileDefinition profileDefinition = ((item6.Role != SteelStairMemberRole.RailingPost) ? NaWealQSpXN.HandrailProfile : NaWealQSpXN.RailingPostProfile);
			double val = ((profileDefinition == null) ? NaWealQSpXN.RailingBarSizeMm : Math.Max(profileDefinition.Width, profileDefinition.Height));
			LKyeOwI1nRJ((System.Windows.Controls.Panel)SectionPreviewCanvas, item6.Start, item6.End, Math.Max(10.0, val), (double num6, double z) =>
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				return new Point(CS_0024_003C_003E8__locals93.y3SJmDK7IVx + (num6 - CS_0024_003C_003E8__locals93.Md6JmbYuNl8) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ, ((FrameworkElement)CS_0024_003C_003E8__locals93.i7NJmBk0yNK.SectionPreviewCanvas).ActualHeight - CS_0024_003C_003E8__locals93.y3SJmDK7IVx - (z - CS_0024_003C_003E8__locals93.bhLJmG8JKsr) * CS_0024_003C_003E8__locals93.RcSJmvLCLIJ);
			}, fspeOAWGI3k("SuccessBrush", Brushes.SeaGreen));
		}
		dJ2eOQ6Cxxs((Canvas)SectionPreviewCanvas, pCJa2pJM13AiTqUCAqmP3, fspeOAWGI3k("PrimaryBrush", Brushes.Teal));
		Point point_ = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(stairMemberLine.Start.X, stairMemberLine.Start.Z + 180.0);
		Point point_2 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(stairMemberLine.End.X, stairMemberLine.End.Z + 180.0);
		IFreOroiHSV((System.Windows.Controls.Panel)SectionPreviewCanvas, point_, point_2, fspeOAWGI3k("CoralAccentBrush", Brushes.OrangeRed), "HƯỚNG LÊN", null);
		string text;
		if (stairFlightGeometry.StartsAtBaseFoot)
		{
			text = "CHÂN THANG TẦNG DƯỚI CÙNG";
		}
		else
		{
			text = ((stairFlightGeometry.FlightIndex % 2 == 0) ? "CHIẾU TẦNG · CHÂN THANG TẦNG TRÊN" : "CHIẾU NGHỈ · ĐỔI VẾ");
		}
		Point point_3 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(list[0].Start.X, CS_0024_003C_003E8__locals93.ziwJmRAoJsX - 120.0);
		m7ZeOXI5URM((System.Windows.Controls.Panel)SectionPreviewCanvas, text, point_3, (!stairFlightGeometry.StartsAtBaseFoot) ? fspeOAWGI3k("AccentBrush", Brushes.SteelBlue) : fspeOAWGI3k("WarningBrush", Brushes.DarkOrange), 11.0, bool_15: true);
		Point point_4 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(stairMemberLine.Start.X, CS_0024_003C_003E8__locals93.bhLJmG8JKsr + 120.0);
		Point point_5 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(stairMemberLine.End.X, CS_0024_003C_003E8__locals93.bhLJmG8JKsr + 120.0);
		Qr5eOF3ohBU((System.Windows.Controls.Panel)SectionPreviewCanvas, point_4, point_5, fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 1.0);
		m7ZeOXI5URM((System.Windows.Controls.Panel)SectionPreviewCanvas, $"L = {NaWealQSpXN.FlightRunMm:N0} mm", new Point((point_4.X + point_5.X) / 2.0, point_4.Y - 20.0), fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 11.0, bool_15: true);
		double value = CS_0024_003C_003E8__locals93.lsrJmJoSDgA - CS_0024_003C_003E8__locals93.ziwJmRAoJsX;
		double num5 = Math.Abs(stairMemberLine.End.Z - stairMemberLine.Start.Z);
		double val2 = Math.Abs(stairMemberLine.End.X - stairMemberLine.Start.X);
		double x = num - 180.0;
		Point point_6 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(x, CS_0024_003C_003E8__locals93.ziwJmRAoJsX);
		Point point_7 = CS_0024_003C_003E8__locals93.wkhJmci0PgQ(x, CS_0024_003C_003E8__locals93.lsrJmJoSDgA);
		Qr5eOF3ohBU((System.Windows.Controls.Panel)SectionPreviewCanvas, point_6, point_7, fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 1.0);
		m7ZeOXI5URM((System.Windows.Controls.Panel)SectionPreviewCanvas, $"H = {value:N0} mm", new Point(point_6.X + 6.0, (point_6.Y + point_7.Y) / 2.0), fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 11.0, bool_15: false);
		SectionSummaryText.Text = $"{text}  •  {CS_0024_003C_003E8__locals93.nyDJmZ6FLNs.DisplayName}  •  {stairFlightGeometry.RiserCount} cổ bậc × {stairFlightGeometry.ActualRiserMm:N1} mm  •  {stairFlightGeometry.TreadCount} mặt bậc × {stairFlightGeometry.ActualTreadMm:N1} mm  •  Dốc dầm {num5 / Math.Max(1.0, val2):N3}";
	}

	private static void gSyeOGCK4nd(System.Windows.Controls.Panel panel_0, StairPlateGeometry stairPlateGeometry_0, Func<double, double, Point> func_0, Brush brush_0, double double_7)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Polygon polygon = new Polygon
		{
			Stroke = brush_0,
			Fill = Brushes.Transparent,
			StrokeThickness = double_7
		};
		polygon.Points.Add(func_0(stairPlateGeometry_0.MinX, stairPlateGeometry_0.TopZ));
		polygon.Points.Add(func_0(stairPlateGeometry_0.MaxX, stairPlateGeometry_0.TopZ));
		polygon.Points.Add(func_0(stairPlateGeometry_0.MaxX, stairPlateGeometry_0.TopZ - stairPlateGeometry_0.ThicknessMm));
		polygon.Points.Add(func_0(stairPlateGeometry_0.MinX, stairPlateGeometry_0.TopZ - stairPlateGeometry_0.ThicknessMm));
		panel_0.Children.Add(polygon);
	}

	private static void jC3eOhqtUm7(System.Windows.Controls.Panel panel_0, StairPlateGeometry stairPlateGeometry_0, SteelStairDesign steelStairDesign_1, Func<double, double, Point> func_0, Brush brush_0)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		ProfileDefinition treadProfile = steelStairDesign_1.TreadProfile;
		double num = ((stairPlateGeometry_0.FlightIndex % 2 == 0 != steelStairDesign_1.StartOnLeft) ? (-1.0) : 1.0);
		double num2 = (stairPlateGeometry_0.MinX + stairPlateGeometry_0.MaxX) / 2.0;
		ProfileCurveLoopHelper.qRblnHgW8Vb(treadProfile, steelStairDesign_1.TreadProfileRotationDeg, steelStairDesign_1.MirrorTreadProfile, out var _, out var _, out var _, out var double_4);
		double num3 = stairPlateGeometry_0.TopZ - double_4;
		double num4 = steelStairDesign_1.TreadProfileRotationDeg * Math.PI / 180.0;
		double num5 = Math.Cos(num4);
		double num6 = Math.Sin(num4);
		double num7 = ((!steelStairDesign_1.MirrorTreadProfile) ? 1.0 : (-1.0));
		foreach (List<ProfilePointMm> item in ProfileCurveLoopHelper.AmTlnsHvqOl(treadProfile))
		{
			Polygon polygon = new Polygon
			{
				Stroke = brush_0,
				Fill = Brushes.Transparent,
				StrokeThickness = 1.0
			};
			foreach (ProfilePointMm item2 in item)
			{
				double num8 = num7 * item2.Xmm;
				double num9 = num8 * num5 - item2.Ymm * num6;
				double num10 = num8 * num6 + item2.Ymm * num5;
				polygon.Points.Add(func_0(num2 + num * num9, num3 + num10));
			}
			panel_0.Children.Add(polygon);
		}
	}

	private static void LKyeOwI1nRJ(System.Windows.Controls.Panel panel_0, SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairStairPoint3 steelStairStairPoint3_1, double double_7, Func<double, double, Point> func_0, Brush brush_0)
	{
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		double num = steelStairStairPoint3_1.X - steelStairStairPoint3_0.X;
		double num2 = steelStairStairPoint3_1.Z - steelStairStairPoint3_0.Z;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 1E-06))
		{
			return;
		}
		if (Math.Abs(num) >= 1E-06)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			if (!(num5 >= 0.0))
			{
				num4 = 0.0 - num4;
				num5 = 0.0 - num5;
			}
			Polygon polygon = new Polygon
			{
				Fill = brush_0,
				Stroke = brush_0,
				StrokeThickness = 1.0,
				Opacity = 0.88
			};
			polygon.Points.Add(func_0(steelStairStairPoint3_0.X, steelStairStairPoint3_0.Z));
			polygon.Points.Add(func_0(steelStairStairPoint3_1.X, steelStairStairPoint3_1.Z));
			polygon.Points.Add(func_0(steelStairStairPoint3_1.X - num4 * double_7, steelStairStairPoint3_1.Z - num5 * double_7));
			polygon.Points.Add(func_0(steelStairStairPoint3_0.X - num4 * double_7, steelStairStairPoint3_0.Z - num5 * double_7));
			panel_0.Children.Add(polygon);
		}
		else
		{
			Polygon polygon2 = new Polygon
			{
				Fill = brush_0,
				Stroke = brush_0,
				StrokeThickness = 1.0,
				Opacity = 0.88
			};
			polygon2.Points.Add(func_0(steelStairStairPoint3_0.X - double_7 / 2.0, steelStairStairPoint3_0.Z));
			polygon2.Points.Add(func_0(steelStairStairPoint3_0.X + double_7 / 2.0, steelStairStairPoint3_0.Z));
			polygon2.Points.Add(func_0(steelStairStairPoint3_1.X + double_7 / 2.0, steelStairStairPoint3_1.Z));
			polygon2.Points.Add(func_0(steelStairStairPoint3_1.X - double_7 / 2.0, steelStairStairPoint3_1.Z));
			panel_0.Children.Add(polygon2);
		}
	}

	private static void dJ2eOQ6Cxxs(Canvas canvas_0, pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_0, Brush brush_0)
	{
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		double num = 92.0 / Math.Max(pCJa2pJM13AiTqUCAqmP_0.WidthMm, pCJa2pJM13AiTqUCAqmP_0.HeightMm);
		double num2 = pCJa2pJM13AiTqUCAqmP_0.WidthMm * num;
		double num3 = pCJa2pJM13AiTqUCAqmP_0.HeightMm * num;
		double num4 = Math.Max(2.0, pCJa2pJM13AiTqUCAqmP_0.WebThicknessMm * num);
		double num5 = Math.Max(2.0, pCJa2pJM13AiTqUCAqmP_0.FlangeThicknessMm * num);
		double left = Math.Max(12.0, canvas_0.ActualWidth - num2 - 28.0);
		double top = 18.0;
		if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.IShape)
		{
			if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Channel)
			{
				if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Hollow)
				{
					LEBegEyJxl6(0.0, 0.0, num2, num3);
				}
				else
				{
					LEBegEyJxl6(0.0, 0.0, num4, num3);
					LEBegEyJxl6(num2 - num4, 0.0, num4, num3);
					LEBegEyJxl6(num4, 0.0, num2 - 2.0 * num4, num5);
					LEBegEyJxl6(num4, num3 - num5, num2 - 2.0 * num4, num5);
				}
			}
			else
			{
				LEBegEyJxl6(0.0, 0.0, num4, num3);
				LEBegEyJxl6(0.0, 0.0, num2, num5);
				LEBegEyJxl6(0.0, num3 - num5, num2, num5);
			}
		}
		else
		{
			LEBegEyJxl6((num2 - num4) / 2.0, num5, num4, num3 - 2.0 * num5);
			LEBegEyJxl6(0.0, 0.0, num2, num5);
			LEBegEyJxl6(0.0, num3 - num5, num2, num5);
		}
		m7ZeOXI5URM(canvas_0, $"{pCJa2pJM13AiTqUCAqmP_0.WidthMm:N0} × {pCJa2pJM13AiTqUCAqmP_0.HeightMm:N0} mm", new Point(left + num2 / 2.0, top + num3 + 13.0), brush_0, 10.0, bool_15: true);
		void LEBegEyJxl6(double double_7, double double_8, double double_9, double double_10)
		{
			System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
			{
				Width = Math.Max(1.0, double_9),
				Height = Math.Max(1.0, double_10),
				Fill = brush_0,
				Opacity = 0.9
			};
			Canvas.SetLeft(element, left + double_7);
			Canvas.SetTop(element, top + double_8);
			canvas_0.Children.Add(element);
		}
	}

	private static void naLeO60VC6l(Canvas canvas_0, pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_0, double double_7, double double_8, Func<double, double, Point> func_0, Brush brush_0)
	{
		double widthMm = pCJa2pJM13AiTqUCAqmP_0.WidthMm;
		double heightMm = pCJa2pJM13AiTqUCAqmP_0.HeightMm;
		double webThicknessMm = pCJa2pJM13AiTqUCAqmP_0.WebThicknessMm;
		double flangeThicknessMm = pCJa2pJM13AiTqUCAqmP_0.FlangeThicknessMm;
		double num = double_7 - widthMm / 2.0;
		double num2 = double_7 + widthMm / 2.0;
		double num3 = double_8 - heightMm;
		if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.IShape)
		{
			if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Channel)
			{
				if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Hollow)
				{
					aKZeg4Bryl5(num, num2, num3, double_8);
					return;
				}
				aKZeg4Bryl5(num, num + webThicknessMm, num3, double_8);
				aKZeg4Bryl5(num2 - webThicknessMm, num2, num3, double_8);
				aKZeg4Bryl5(num + webThicknessMm, num2 - webThicknessMm, double_8 - flangeThicknessMm, double_8);
				aKZeg4Bryl5(num + webThicknessMm, num2 - webThicknessMm, num3, num3 + flangeThicknessMm);
			}
			else
			{
				aKZeg4Bryl5(num, num + webThicknessMm, num3, double_8);
				aKZeg4Bryl5(num, num2, double_8 - flangeThicknessMm, double_8);
				aKZeg4Bryl5(num, num2, num3, num3 + flangeThicknessMm);
			}
		}
		else
		{
			aKZeg4Bryl5(double_7 - webThicknessMm / 2.0, double_7 + webThicknessMm / 2.0, num3 + flangeThicknessMm, double_8 - flangeThicknessMm);
			aKZeg4Bryl5(num, num2, double_8 - flangeThicknessMm, double_8);
			aKZeg4Bryl5(num, num2, num3, num3 + flangeThicknessMm);
		}
		void aKZeg4Bryl5(double arg, double arg3, double arg4, double arg2)
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			Polygon polygon = new Polygon
			{
				Fill = brush_0,
				Stroke = brush_0,
				StrokeThickness = 0.8,
				Opacity = 0.9
			};
			polygon.Points.Add(func_0(arg, arg2));
			polygon.Points.Add(func_0(arg3, arg2));
			polygon.Points.Add(func_0(arg3, arg4));
			polygon.Points.Add(func_0(arg, arg4));
			canvas_0.Children.Add(polygon);
		}
	}

	private static void IFreOroiHSV(System.Windows.Controls.Panel panel_0, Point point_1, Point point_2, Brush brush_0, string string_2, DoubleCollection doubleCollection_0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		Qr5eOF3ohBU(panel_0, point_1, point_2, brush_0, 2.2, doubleCollection_0);
		double num = point_2.X - point_1.X;
		double num2 = point_2.Y - point_1.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1.0)
		{
			double num4 = num / num3;
			double num5 = num2 / num3;
			Point point_3 = new Point(point_1.X + num * 0.72, point_1.Y + num2 * 0.72);
			double num6 = 11.0;
			Point point_4 = new Point(point_3.X - num4 * num6 - num5 * num6 * 0.55, point_3.Y - num5 * num6 + num4 * num6 * 0.55);
			Point point_5 = new Point(point_3.X - num4 * num6 + num5 * num6 * 0.55, point_3.Y - num5 * num6 - num4 * num6 * 0.55);
			Qr5eOF3ohBU(panel_0, point_3, point_4, brush_0, 2.2);
			Qr5eOF3ohBU(panel_0, point_3, point_5, brush_0, 2.2);
			m7ZeOXI5URM(panel_0, string_2, new Point((point_1.X + point_2.X) / 2.0, (point_1.Y + point_2.Y) / 2.0 - 22.0), brush_0, 11.0, bool_15: true);
		}
	}

	private static void m7ZeOXI5URM(System.Windows.Controls.Panel panel_0, string string_2, Point point_1, Brush brush_0, double double_7, bool bool_15)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = string_2,
			Foreground = brush_0,
			FontSize = double_7,
			FontWeight = FontWeights.SemiBold
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		double length;
		Size desiredSize;
		if (!bool_15)
		{
			length = point_1.X;
		}
		else
		{
			double x = point_1.X;
			desiredSize = textBlock.DesiredSize;
			length = x - desiredSize.Width / 2.0;
		}
		Canvas.SetLeft(textBlock, length);
		double length2;
		if (!bool_15)
		{
			length2 = point_1.Y;
		}
		else
		{
			double y = point_1.Y;
			desiredSize = textBlock.DesiredSize;
			length2 = y - desiredSize.Height / 2.0;
		}
		Canvas.SetTop(textBlock, length2);
		panel_0.Children.Add(textBlock);
	}

	private void G0weO0CfCdk(SteelStairGeometry steelStairGeometry_1)
	{
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		PreviewViewport.Children.Clear();
		if (steelStairGeometry_1 == null || !(((FrameworkElement)PreviewCanvas).ActualWidth >= 20.0) || !(((FrameworkElement)PreviewCanvas).ActualHeight >= 20.0))
		{
			return;
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(105, 105, 115)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(235, 235, 240), new Vector3D(-0.5, -0.4, -1.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(95, 110, 125), new Vector3D(0.7, 0.2, -0.3)));
		foreach (StairMemberLine structuralMember in steelStairGeometry_1.StructuralMembers)
		{
			pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP2 = FBZeO2LqU96(structuralMember.Role);
			System.Windows.Media.Color color_;
			if (structuralMember.Role != SteelStairMemberRole.Column)
			{
				color_ = ((structuralMember.Role == SteelStairMemberRole.Stringer) ? System.Windows.Media.Color.FromRgb(0, 151, 167) : System.Windows.Media.Color.FromRgb(125, 132, 145));
			}
			else
			{
				color_ = System.Windows.Media.Color.FromRgb(55, 142, 196);
			}
			bool flag = Math.Abs(structuralMember.End.X - structuralMember.Start.X) < 1E-06 && Math.Abs(structuralMember.End.Y - structuralMember.Start.Y) < 1E-06;
			double double_ = (((structuralMember.Role == SteelStairMemberRole.Column) | flag) ? 0.0 : ((0.0 - pCJa2pJM13AiTqUCAqmP2.HeightMm) / 2.0));
			double double_2 = lWSeOfY3GdD(structuralMember);
			QpaeOIEFxIf(model3DGroup, structuralMember.Start, structuralMember.End, pCJa2pJM13AiTqUCAqmP2, color_, double_, double_2);
		}
		foreach (StairMemberLine railingMember in steelStairGeometry_1.RailingMembers)
		{
			ProfileDefinition profileDefinition = ((railingMember.Role != SteelStairMemberRole.RailingPost) ? NaWealQSpXN.HandrailProfile : NaWealQSpXN.RailingPostProfile);
			if (profileDefinition?.CurveLoops == null || profileDefinition.CurveLoops.Count <= 0)
			{
				pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_ = new pCJa2pJM13AiTqUCAqmP
				{
					Kind = PreviewSectionKind.Rectangle,
					WidthMm = Math.Max(10.0, NaWealQSpXN.RailingBarSizeMm),
					HeightMm = Math.Max(10.0, NaWealQSpXN.RailingBarSizeMm),
					WebThicknessMm = NaWealQSpXN.RailingBarSizeMm,
					FlangeThicknessMm = NaWealQSpXN.RailingBarSizeMm
				};
				QpaeOIEFxIf(model3DGroup, railingMember.Start, railingMember.End, pCJa2pJM13AiTqUCAqmP_, System.Windows.Media.Color.FromRgb(55, 155, 92));
			}
			else
			{
				y4eeOSXSKiq(model3DGroup, railingMember.Start, railingMember.End, profileDefinition, System.Windows.Media.Color.FromRgb(55, 155, 92), (railingMember.Role != SteelStairMemberRole.RailingPost) ? NaWealQSpXN.HandrailProfileRotationDeg : NaWealQSpXN.RailingPostProfileRotationDeg, (railingMember.Role != SteelStairMemberRole.RailingPost) ? NaWealQSpXN.MirrorHandrailProfile : NaWealQSpXN.MirrorRailingPostProfile);
			}
		}
		foreach (StairPlateGeometry plate in steelStairGeometry_1.Plates)
		{
			if (plate.Role != SteelStairPlateRole.Tread || NaWealQSpXN.TreadProfile?.CurveLoops == null || NaWealQSpXN.TreadProfile.CurveLoops.Count <= 0)
			{
				rmMeOuGOwRN(model3DGroup, plate.MinX, plate.MaxX, plate.MinY, plate.MaxY, plate.TopZ - plate.ThicknessMm, plate.TopZ, (plate.Role != SteelStairPlateRole.Landing) ? System.Windows.Media.Color.FromRgb(145, 151, 164) : System.Windows.Media.Color.FromRgb(105, 112, 128));
			}
			else
			{
				qcUeOWQcP6P(model3DGroup, plate, NaWealQSpXN);
			}
		}
		PreviewViewport.Children.Add(new ModelVisual3D
		{
			Content = model3DGroup
		});
		double num = 0.0 - Math.Max(200.0, FBZeO2LqU96(SteelStairMemberRole.Column).HeightMm / 2.0);
		double num2 = steelStairGeometry_1.TotalHeightMm + (NaWealQSpXN.CreateRailing ? NaWealQSpXN.RailingHeightMm : 0.0);
		CgLeaNChbhB = new Point3D(steelStairGeometry_1.TotalLengthMm / 2.0, steelStairGeometry_1.TotalWidthMm / 2.0, (num + num2) / 2.0);
		double totalLengthMm = steelStairGeometry_1.TotalLengthMm;
		double totalWidthMm = steelStairGeometry_1.TotalWidthMm;
		double num3 = num2 - num;
		qMEeajexInN = Math.Max(1000.0, Math.Sqrt(totalLengthMm * totalLengthMm + totalWidthMm * totalWidthMm + num3 * num3) * 1.18);
		PtReO7NLOkh();
	}

	private pCJa2pJM13AiTqUCAqmP FBZeO2LqU96(SteelStairMemberRole steelStairMemberRole_0)
	{
		object obj;
		if (steelStairMemberRole_0 == SteelStairMemberRole.Column)
		{
			obj = ((Selector)ColumnProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc;
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else if (steelStairMemberRole_0 != SteelStairMemberRole.Stringer)
		{
			obj = ((Selector)BeamProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc;
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = ((Selector)StringerProfileCombo).SelectedItem as jt3NtOJMW4DjnVVdhJVc;
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		object obj2 = null;
		goto IL_0021;
		IL_0019:
		obj2 = ((jt3NtOJMW4DjnVVdhJVc)obj).Section;
		if (obj2 == null)
		{
			goto IL_0021;
		}
		goto IL_009e;
		IL_009e:
		return (pCJa2pJM13AiTqUCAqmP)obj2;
		IL_0021:
		obj2 = new pCJa2pJM13AiTqUCAqmP
		{
			Kind = PreviewSectionKind.Rectangle,
			WidthMm = 100.0,
			HeightMm = 150.0,
			WebThicknessMm = 8.0,
			FlangeThicknessMm = 10.0
		};
		goto IL_009e;
	}

	private static double lWSeOfY3GdD(StairMemberLine stairMemberLine_0)
	{
		if (stairMemberLine_0 == null || (stairMemberLine_0.Role != SteelStairMemberRole.Stringer && stairMemberLine_0.Role != SteelStairMemberRole.LandingBeam))
		{
			return 0.0;
		}
		if (!stairMemberLine_0.MirrorSection)
		{
			return 1.0;
		}
		return -1.0;
	}

	private static void QpaeOIEFxIf(Model3DGroup model3DGroup_0, SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairStairPoint3 steelStairStairPoint3_1, pCJa2pJM13AiTqUCAqmP pCJa2pJM13AiTqUCAqmP_0, System.Windows.Media.Color color_0, double double_7 = 0.0, double double_8 = 0.0)
	{
		double widthMm = pCJa2pJM13AiTqUCAqmP_0.WidthMm;
		double heightMm = pCJa2pJM13AiTqUCAqmP_0.HeightMm;
		double num = Math.Min(pCJa2pJM13AiTqUCAqmP_0.WebThicknessMm, widthMm);
		double num2 = Math.Min(pCJa2pJM13AiTqUCAqmP_0.FlangeThicknessMm, heightMm);
		if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.IShape)
		{
			if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Channel)
			{
				if (pCJa2pJM13AiTqUCAqmP_0.Kind != PreviewSectionKind.Hollow)
				{
					A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7, widthMm, heightMm, color_0, double_8);
					return;
				}
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, (0.0 - (widthMm - num)) / 2.0, double_7, num, heightMm, color_0, double_8);
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, (widthMm - num) / 2.0, double_7, num, heightMm, color_0, double_8);
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 - (heightMm - num2) / 2.0, Math.Max(2.0, widthMm - 2.0 * num), num2, color_0, double_8);
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 + (heightMm - num2) / 2.0, Math.Max(2.0, widthMm - 2.0 * num), num2, color_0, double_8);
			}
			else
			{
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, (0.0 - (widthMm - num)) / 2.0, double_7, num, heightMm, color_0, double_8);
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 - (heightMm - num2) / 2.0, widthMm, num2, color_0, double_8);
				A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 + (heightMm - num2) / 2.0, widthMm, num2, color_0, double_8);
			}
		}
		else
		{
			A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7, num, Math.Max(2.0, heightMm - 2.0 * num2), color_0, double_8);
			A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 - (heightMm - num2) / 2.0, widthMm, num2, color_0, double_8);
			A6LeOytHo4E(model3DGroup_0, steelStairStairPoint3_0, steelStairStairPoint3_1, 0.0, double_7 + (heightMm - num2) / 2.0, widthMm, num2, color_0, double_8);
		}
	}

	private static void A6LeOytHo4E(Model3DGroup model3DGroup_0, SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairStairPoint3 steelStairStairPoint3_1, double double_7, double double_8, double double_9, double double_10, System.Windows.Media.Color color_0, double double_11)
	{
		Point3D point3D = new Point3D(steelStairStairPoint3_0.X, steelStairStairPoint3_0.Y, steelStairStairPoint3_0.Z);
		Point3D point3D2 = new Point3D(steelStairStairPoint3_1.X, steelStairStairPoint3_1.Y, steelStairStairPoint3_1.Z);
		Vector3D vector3D = point3D2 - point3D;
		if (!(vector3D.Length >= 1E-06))
		{
			return;
		}
		vector3D.Normalize();
		Vector3D vector3D2;
		Vector3D vector3D3;
		if (Math.Abs(double_11) <= 0.5)
		{
			vector3D2 = new Vector3D(0.0, 0.0, 1.0);
			vector3D2 -= Vector3D.DotProduct(vector3D2, vector3D) * vector3D;
			if (!(vector3D2.Length >= 1E-06))
			{
				vector3D2 = new Vector3D(0.0, 1.0, 0.0);
			}
			vector3D2.Normalize();
			vector3D3 = Vector3D.CrossProduct(vector3D, vector3D2);
			vector3D3.Normalize();
		}
		else if (!(Math.Abs(vector3D.Z) <= 0.999))
		{
			vector3D3 = new Vector3D(0.0, double_11, 0.0);
			vector3D2 = Vector3D.CrossProduct(vector3D, vector3D3);
			if (!(vector3D2.Length >= 1E-06))
			{
				return;
			}
			vector3D2.Normalize();
		}
		else
		{
			vector3D3 = new Vector3D(0.0, double_11, 0.0);
			vector3D2 = new Vector3D(0.0, 0.0, 1.0);
			vector3D2 -= Vector3D.DotProduct(vector3D2, vector3D) * vector3D;
			if (!(vector3D2.Length >= 1E-06))
			{
				return;
			}
			vector3D2.Normalize();
		}
		Vector3D vector3D4 = vector3D3 * double_7 + vector3D2 * double_8;
		Vector3D vector3D5 = vector3D3 * (double_9 / 2.0);
		Vector3D vector3D6 = vector3D2 * (double_10 / 2.0);
		M41eO1f1rA9(model3DGroup_0, new Point3D[8]
		{
			point3D + vector3D4 - vector3D5 - vector3D6,
			point3D + vector3D4 + vector3D5 - vector3D6,
			point3D + vector3D4 + vector3D5 + vector3D6,
			point3D + vector3D4 - vector3D5 + vector3D6,
			point3D2 + vector3D4 - vector3D5 - vector3D6,
			point3D2 + vector3D4 + vector3D5 - vector3D6,
			point3D2 + vector3D4 + vector3D5 + vector3D6,
			point3D2 + vector3D4 - vector3D5 + vector3D6
		}, color_0);
	}

	private static void y4eeOSXSKiq(Model3DGroup model3DGroup_0, SteelStairStairPoint3 steelStairStairPoint3_0, SteelStairStairPoint3 steelStairStairPoint3_1, ProfileDefinition profileDefinition_0, System.Windows.Media.Color color_0, double double_7, bool bool_15)
	{
		Point3D point3D = new Point3D(steelStairStairPoint3_0.X, steelStairStairPoint3_0.Y, steelStairStairPoint3_0.Z);
		Point3D point3D2 = new Point3D(steelStairStairPoint3_1.X, steelStairStairPoint3_1.Y, steelStairStairPoint3_1.Z);
		Vector3D vector3D = point3D2 - point3D;
		if (vector3D.Length >= 1E-06)
		{
			vector3D.Normalize();
			Vector3D vector3D_;
			Vector3D vector3D_2;
			if (Math.Abs(vector3D.Z) <= 0.999)
			{
				vector3D_ = new Vector3D(0.0, 0.0, 1.0);
				vector3D_ -= Vector3D.DotProduct(vector3D_, vector3D) * vector3D;
				vector3D_.Normalize();
				vector3D_2 = Vector3D.CrossProduct(vector3D_, vector3D);
				vector3D_2.Normalize();
			}
			else
			{
				vector3D_2 = new Vector3D(1.0, 0.0, 0.0);
				vector3D_ = Vector3D.CrossProduct(vector3D, vector3D_2);
				vector3D_.Normalize();
			}
			gQ9eO8DAZJp(ref vector3D_2, ref vector3D_, double_7, bool_15);
			ihkeO5e1Lps(model3DGroup_0, point3D, point3D2, vector3D_2, vector3D_, profileDefinition_0, color_0);
		}
	}

	private static void qcUeOWQcP6P(Model3DGroup model3DGroup_0, StairPlateGeometry stairPlateGeometry_0, SteelStairDesign steelStairDesign_1)
	{
		ProfileDefinition treadProfile = steelStairDesign_1.TreadProfile;
		double x = ((stairPlateGeometry_0.FlightIndex % 2 == 0 != steelStairDesign_1.StartOnLeft) ? (-1.0) : 1.0);
		double x2 = (stairPlateGeometry_0.MinX + stairPlateGeometry_0.MaxX) / 2.0;
		ProfileCurveLoopHelper.qRblnHgW8Vb(treadProfile, steelStairDesign_1.TreadProfileRotationDeg, steelStairDesign_1.MirrorTreadProfile, out var _, out var _, out var _, out var double_4);
		double z = stairPlateGeometry_0.TopZ - double_4;
		Point3D point3D_ = new Point3D(x2, stairPlateGeometry_0.MinY, z);
		Point3D point3D_2 = new Point3D(x2, stairPlateGeometry_0.MaxY, z);
		Vector3D vector3D_ = new Vector3D(x, 0.0, 0.0);
		Vector3D vector3D_2 = new Vector3D(0.0, 0.0, 1.0);
		gQ9eO8DAZJp(ref vector3D_, ref vector3D_2, steelStairDesign_1.TreadProfileRotationDeg, steelStairDesign_1.MirrorTreadProfile);
		ihkeO5e1Lps(model3DGroup_0, point3D_, point3D_2, vector3D_, vector3D_2, treadProfile, System.Windows.Media.Color.FromRgb(145, 151, 164));
	}

	private static void gQ9eO8DAZJp(ref Vector3D vector3D_0, ref Vector3D vector3D_1, double double_7, bool bool_15)
	{
		double num = double_7 * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = ((!bool_15) ? 1.0 : (-1.0));
		Vector3D vector3D = vector3D_0;
		Vector3D vector3D2 = vector3D_1;
		vector3D_0 = (vector3D * num2 + vector3D2 * num3) * num4;
		vector3D_1 = vector3D * (0.0 - num3) + vector3D2 * num2;
	}

	private static void ihkeO5e1Lps(Model3DGroup model3DGroup_0, Point3D point3D_1, Point3D point3D_2, Vector3D vector3D_0, Vector3D vector3D_1, ProfileDefinition profileDefinition_0, System.Windows.Media.Color color_0)
	{
		List<List<ProfilePointMm>> list = ProfileCurveLoopHelper.AmTlnsHvqOl(profileDefinition_0);
		if (list.Count == 0)
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		foreach (List<ProfilePointMm> item in list)
		{
			int count = item.Count;
			if (count < 3)
			{
				continue;
			}
			int count2 = meshGeometry3D.Positions.Count;
			foreach (ProfilePointMm item2 in item)
			{
				Vector3D vector3D = vector3D_0 * item2.Xmm + vector3D_1 * item2.Ymm;
				meshGeometry3D.Positions.Add(point3D_1 + vector3D);
				meshGeometry3D.Positions.Add(point3D_2 + vector3D);
			}
			for (int i = 0; i < count; i++)
			{
				int num = (i + 1) % count;
				int num2 = count2 + i * 2;
				int num3 = count2 + num * 2;
				meshGeometry3D.TriangleIndices.Add(num2);
				meshGeometry3D.TriangleIndices.Add(num3);
				meshGeometry3D.TriangleIndices.Add(num2 + 1);
				meshGeometry3D.TriangleIndices.Add(num2 + 1);
				meshGeometry3D.TriangleIndices.Add(num3);
				meshGeometry3D.TriangleIndices.Add(num3 + 1);
			}
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(215, 220, 225)), 18.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
	}

	private static void rmMeOuGOwRN(Model3DGroup model3DGroup_0, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, System.Windows.Media.Color color_0)
	{
		M41eO1f1rA9(model3DGroup_0, new Point3D[8]
		{
			new Point3D(double_7, double_9, double_11),
			new Point3D(double_8, double_9, double_11),
			new Point3D(double_8, double_10, double_11),
			new Point3D(double_7, double_10, double_11),
			new Point3D(double_7, double_9, double_12),
			new Point3D(double_8, double_9, double_12),
			new Point3D(double_8, double_10, double_12),
			new Point3D(double_7, double_10, double_12)
		}, color_0);
	}

	private static void M41eO1f1rA9(Model3DGroup model3DGroup_0, IReadOnlyList<Point3D> ireadOnlyList_0, System.Windows.Media.Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		foreach (Point3D item in ireadOnlyList_0)
		{
			meshGeometry3D.Positions.Add(item);
		}
		int[] array = new int[36]
		{
			0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
			6, 7, 0, 1, 5, 0, 5, 4, 1, 2,
			6, 1, 6, 5, 2, 3, 7, 2, 7, 6,
			3, 0, 4, 3, 4, 7
		};
		foreach (int value in array)
		{
			meshGeometry3D.TriangleIndices.Add(value);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(215, 220, 225)), 18.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
	}

	private void PtReO7NLOkh()
	{
		if (yk8ea7eUF59 != null)
		{
			double num = qUeea9oufYd * Math.PI / 180.0;
			double num2 = ImweaxeNRQA * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D(num3 * Math.Cos(num), num3 * Math.Sin(num), Math.Sin(num2));
			if (!(vector3D.Length >= 1E-06))
			{
				vector3D = new Vector3D(1.0, 1.0, 1.0);
			}
			vector3D.Normalize();
			double num4 = Math.Max(2000.0, qMEeajexInN * 2.5);
			((ProjectionCamera)yk8ea7eUF59).Position = CgLeaNChbhB + vector3D * num4;
			((ProjectionCamera)yk8ea7eUF59).LookDirection = CgLeaNChbhB - ((ProjectionCamera)yk8ea7eUF59).Position;
			((ProjectionCamera)yk8ea7eUF59).UpDirection = ((Math.Abs(Vector3D.DotProduct(vector3D, new Vector3D(0.0, 0.0, 1.0))) <= 0.97) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(0.0, 1.0, 0.0));
			((OrthographicCamera)yk8ea7eUF59).Width = Math.Max(100.0, qMEeajexInN / Math.Max(0.08, BY4eamS5ERf));
			((ProjectionCamera)yk8ea7eUF59).NearPlaneDistance = 1.0;
			((ProjectionCamera)yk8ea7eUF59).FarPlaneDistance = num4 * 5.0;
		}
	}

	private void hdceOOPo5Ad(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		oupeac7sZ0I = true;
		EIwea3tE1XT = e.GetPosition((IInputElement)PreviewCanvas);
		((UIElement)PreviewCanvas).CaptureMouse();
	}

	private void BKueOqYextI(object sender, MouseButtonEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			oupeac7sZ0I = (Keyboard.Modifiers & (ModifierKeys)4) == (ModifierKeys)4;
			S4FeaTOjeRg = !oupeac7sZ0I;
			EIwea3tE1XT = e.GetPosition((IInputElement)PreviewCanvas);
			((UIElement)PreviewCanvas).CaptureMouse();
			e.Handled = true;
		}
	}

	private void ST9eOgOd8NI(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!oupeac7sZ0I && !S4FeaTOjeRg)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		Vector val = position - EIwea3tE1XT;
		EIwea3tE1XT = position;
		if (oupeac7sZ0I)
		{
			qUeea9oufYd -= val.X * 0.45;
			ImweaxeNRQA = Math.Max(-89.0, Math.Min(89.0, ImweaxeNRQA + val.Y * 0.45));
		}
		else
		{
			Vector3D lookDirection = ((ProjectionCamera)yk8ea7eUF59).LookDirection;
			if (lookDirection.Length < 1E-06)
			{
				return;
			}
			lookDirection.Normalize();
			Vector3D upDirection = ((ProjectionCamera)yk8ea7eUF59).UpDirection;
			upDirection.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, upDirection);
			vector3D.Normalize();
			double num = ((OrthographicCamera)yk8ea7eUF59).Width / Math.Max(1.0, ((FrameworkElement)PreviewCanvas).ActualWidth);
			CgLeaNChbhB += vector3D * ((0.0 - val.X) * num) + upDirection * (val.Y * num);
		}
		PtReO7NLOkh();
	}

	private void b81eOafWw6I(object sender, MouseButtonEventArgs e)
	{
		if (oupeac7sZ0I)
		{
			oupeac7sZ0I = false;
			if (!S4FeaTOjeRg)
			{
				((UIElement)PreviewCanvas).ReleaseMouseCapture();
			}
		}
	}

	private void bHheOKbTD7J(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			oupeac7sZ0I = false;
			S4FeaTOjeRg = false;
			((UIElement)PreviewCanvas).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void HhGeOExd6u2(object sender, MouseWheelEventArgs e)
	{
		BY4eamS5ERf *= ((e.Delta <= 0) ? 0.8928571428571428 : 1.12);
		BY4eamS5ERf = Math.Max(0.12, Math.Min(12.0, BY4eamS5ERf));
		PtReO7NLOkh();
		e.Handled = true;
	}

	private void RbKeO4Co2rw(object sender, RoutedEventArgs e)
	{
		qUeea9oufYd = 35.0;
		ImweaxeNRQA = 28.0;
		BY4eamS5ERf = 1.0;
		if (UoxeaMHqOYS != null)
		{
			CgLeaNChbhB = new Point3D(UoxeaMHqOYS.TotalLengthMm / 2.0, UoxeaMHqOYS.TotalWidthMm / 2.0, (UoxeaMHqOYS.TotalHeightMm + (NaWealQSpXN?.RailingHeightMm ?? 0.0)) / 2.0);
		}
		PtReO7NLOkh();
		K3Zeq8uSEUL(bool_15: false);
	}

	private void MhjeOo3eXnf(object sender, RoutedEventArgs e)
	{
		qUeea9oufYd = -90.0;
		ImweaxeNRQA = 0.0;
		BY4eamS5ERf = 1.0;
		PtReO7NLOkh();
		K3Zeq8uSEUL(bool_15: true);
	}

	private Brush xVZeOkbp3Mf(SteelStairMemberRole steelStairMemberRole_0)
	{
		return steelStairMemberRole_0 switch
		{
			SteelStairMemberRole.Stringer => fspeOAWGI3k("PrimaryBrush", Brushes.Teal), 
			SteelStairMemberRole.Column => fspeOAWGI3k("InfoBrush", Brushes.SteelBlue), 
			SteelStairMemberRole.LandingBeam => fspeOAWGI3k("TextPrimaryBrush", Brushes.White), 
			_ => fspeOAWGI3k("TextSecondaryBrush", Brushes.LightGray), 
		};
	}

	private Brush fspeOAWGI3k(string string_2, Brush brush_0)
	{
		return (TryFindResource(string_2) as Brush) ?? brush_0;
	}

	private static void Qr5eOF3ohBU(System.Windows.Controls.Panel panel_0, Point point_1, Point point_2, Brush brush_0, double double_7, DoubleCollection doubleCollection_0 = null)
	{
		panel_0.Children.Add(new System.Windows.Shapes.Line
		{
			X1 = point_1.X,
			Y1 = point_1.Y,
			X2 = point_2.X,
			Y2 = point_2.Y,
			Stroke = brush_0,
			StrokeThickness = double_7,
			StrokeDashArray = doubleCollection_0,
			StrokeStartLineCap = PenLineCap.Round,
			StrokeEndLineCap = PenLineCap.Round
		});
	}

	private void zvYeOYrMpCW(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1)
	{
		int value = steelStairDesign_1.Levels.Count - 1;
		string value2 = ((steelStairGeometry_1.Flights.Count != 0) ? $"{steelStairGeometry_1.Flights.Min((StairFlightGeometry item) => item.ActualTreadMm):N0}–{steelStairGeometry_1.Flights.Max((StairFlightGeometry item) => item.ActualTreadMm):N0} mm" : "-");
		string value3 = ((steelStairGeometry_1.Flights.Count != 0) ? $"{steelStairGeometry_1.Flights.Min((StairFlightGeometry item) => item.ActualRiserMm):N1}–{steelStairGeometry_1.Flights.Max((StairFlightGeometry item) => item.ActualRiserMm):N1} mm" : "-");
		SummaryText.Text = $"Số tầng: {value}\nSố vế: {steelStairGeometry_1.Flights.Count}\nCao tổng: {steelStairGeometry_1.TotalHeightMm:N0} mm\nKích thước khung: {steelStairGeometry_1.TotalLengthMm:N0} × {steelStairGeometry_1.TotalWidthMm:N0} mm\nCổ bậc thực: {value3}\nMặt bậc thực: {value2}\nThanh kết cấu: {steelStairGeometry_1.StructuralMembers.Count}\nTấm/bậc: {steelStairGeometry_1.Plates.Count}\nThanh lan can: {steelStairGeometry_1.RailingMembers.Count}";
	}

	private void TNNeOdSyRiV(StairPlacementResult stairPlacementResult_0)
	{
		if (stairPlacementResult_0 != null)
		{
			pmxeaLZ53Zi = true;
			xFGeaCRM3pa = stairPlacementResult_0.OriginXInternal;
			R8xeaiB4DSe = stairPlacementResult_0.OriginYInternal;
			c17eae0n9PN = stairPlacementResult_0.RotationRad;
			PlacementText.Text = $"Đã chọn điểm đặt. Góc hướng: {c17eae0n9PN * 180.0 / Math.PI:N1}°";
			PlacementText.Foreground = fspeOAWGI3k("SuccessBrush", Brushes.SeaGreen);
			l8Ceq9skUui("Đã nhận điểm đặt và hướng cầu thang.", StatusLevel.Success);
		}
		else
		{
			l8Ceq9skUui("Đã hủy chọn điểm đặt.", StatusLevel.Info);
		}
	}

	private void OuveOpVH71m(bool bool_15, StairGenerationResult stairGenerationResult_0, string string_2)
	{
		((UIElement)GenerateButton).IsEnabled = true;
		l8Ceq9skUui(string_2, bool_15 ? StatusLevel.Success : StatusLevel.Error);
		if (stairGenerationResult_0 != null && stairGenerationResult_0.PlacementUpdated)
		{
			pmxeaLZ53Zi = true;
			xFGeaCRM3pa = stairGenerationResult_0.OriginXInternal;
			R8xeaiB4DSe = stairGenerationResult_0.OriginYInternal;
			c17eae0n9PN = stairGenerationResult_0.RotationRad;
			PlacementText.Text = $"Điểm đặt theo Group đã di chuyển. Góc hướng: {c17eae0n9PN * 180.0 / Math.PI:N1}°";
			PlacementText.Foreground = fspeOAWGI3k("SuccessBrush", Brushes.SeaGreen);
		}
		if (!bool_15)
		{
			MessageBox.Show(string_2, "Cầu thang thép", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SteelStairDesign design = zC5easT16F3.Design;
		if (design != null)
		{
			zN1egG9aHSB(design);
			uxbeaW8ZIfG = SteelStairSessionSerializer.xwleFYkgF0y(design);
			HEwegxWLrAp("Đã lưu phiên cùng mô hình" + D0geg9QWMZ6(design) + ".");
		}
		MessageBox.Show(string_2, "Cầu thang thép", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void ph5eOtHOnug(object sender, RoutedEventArgs e)
	{
		zC5easT16F3.Mode = SteelStairHandlerMode.PickPlacement;
		l8Ceq9skUui("Chọn hai điểm trong Revit để xác định vị trí và hướng.", StatusLevel.Info);
		KuleOz6B6Xl();
	}

	private void KuleOz6B6Xl()
	{
		try
		{
			T2XeaZlKiXL = true;
			Hide();
			if (XCCeaH9lH8C.Raise() != ExternalEventRequest.Accepted)
			{
				throw new InvalidOperationException("Revit chưa sẵn sàng nhận thao tác chọn. Hãy thử lại.");
			}
		}
		catch
		{
			WxkeqVb5A2P();
			throw;
		}
	}

	private void WxkeqVb5A2P()
	{
		if (T2XeaZlKiXL)
		{
			T2XeaZlKiXL = false;
			Show();
			if (WindowState == WindowState.Minimized)
			{
				WindowState = WindowState.Normal;
			}
			Activate();
		}
	}

	private void ShSeqnO3NrQ(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!pmxeaLZ53Zi)
			{
				throw new InvalidOperationException("Hãy chọn điểm đặt và hướng trong Revit trước khi tạo mô hình.");
			}
			SteelStairDesign steelStairDesign = NrneONX17sR();
			steelStairDesign.SavedAtUtc = DateTime.UtcNow;
			SteelStairGeometry geometry = StairGeometryBuilder.tpXeAB1eYI9(steelStairDesign);
			zC5easT16F3.Mode = SteelStairHandlerMode.Generate;
			zC5easT16F3.Design = steelStairDesign;
			zC5easT16F3.Geometry = geometry;
			zC5easT16F3.SolidModel = null;
			zC5easT16F3.OriginXInternal = xFGeaCRM3pa;
			zC5easT16F3.OriginYInternal = R8xeaiB4DSe;
			zC5easT16F3.RotationRad = c17eae0n9PN;
			((UIElement)GenerateButton).IsEnabled = false;
			l8Ceq9skUui("Đang tạo/cập nhật mô hình cầu thang thép...", StatusLevel.Info);
			XCCeaH9lH8C.Raise();
		}
		catch (Exception ex)
		{
			l8Ceq9skUui(ex.Message, StatusLevel.Warning);
			MessageBox.Show(ex.Message, "Cầu thang thép", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void UHTeqsj5TB9(object sender, RoutedEventArgs e)
	{
		XBneOT0eoEd();
	}

	private void EwUeqH77Ocd(object sender, SizeChangedEventArgs e)
	{
		XBneOT0eoEd();
	}

	private void zYPeqUXshX1(object sender, SizeChangedEventArgs e)
	{
		HijeOPa53v0();
	}

	private void HVFeqLSfybf(object sender, SizeChangedEventArgs e)
	{
		zbleOBNRkGe();
	}

	private void b3ueqCUY53v(object sender, SelectionChangedEventArgs e)
	{
		HijeOPa53v0();
	}

	private void XdheqinRBLq(object sender, RoutedEventArgs e)
	{
		HijeOPa53v0();
	}

	private void JW9eqe0QU6k(object sender, TextChangedEventArgs e)
	{
		HijeOPa53v0();
	}

	private void abkeqlj3ILl(object sender, SelectionChangedEventArgs e)
	{
		zbleOBNRkGe();
	}

	private void V9oeqMJMeSj(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded && e.OriginalSource == MainPreviewTabs)
		{
			G0weO0CfCdk(UoxeaMHqOYS);
			HijeOPa53v0();
			zbleOBNRkGe();
		}
	}

	private void Input_Changed(object sender, RoutedEventArgs e)
	{
		XBneOT0eoEd();
	}

	private void l8Ceq9skUui(string string_2, StatusLevel statusLevel_0)
	{
		StatusFooter.StatusText = string_2;
		StatusFooter.StatusType = statusLevel_0;
	}

	private void etgeqxHocNp(object sender, EventArgs e)
	{
		try
		{
			XCCeaH9lH8C.Dispose();
		}
		catch
		{
		}
	}

	private void oS8eqmihLOo()
	{
		((Selector)CustomProfileTargetCombo).SelectedIndex = 2;
		((Selector)CustomProfileCategoryCombo).SelectedIndex = 0;
		OWNeqZTL15Y();
	}

	private void KxyeqjcAp6U(object sender, SelectionChangedEventArgs e)
	{
		Ev4eqRQVhIC();
	}

	private void VlfeqN9dhMP(object sender, SelectionChangedEventArgs e)
	{
		OWNeqZTL15Y();
	}

	private void RMBeqcBDHDq(object sender, RoutedEventArgs e)
	{
		pGSeqPFsGGl();
		KKHeqvGHJVd();
	}

	private void n9seqTZG6Ue(object sender, TextChangedEventArgs e)
	{
	}

	private void atFeq3IcZgS(object sender, SizeChangedEventArgs e)
	{
		KKHeqvGHJVd();
	}

	private void OWNeqZTL15Y()
	{
		if (CustomHeightLabel != null)
		{
			string customProfileCategory = CustomProfileCategory;
			bool flag = customProfileCategory == "PIPE_ROUND";
			bool flag2 = LcteqGRtyQv(customProfileCategory);
			bool flag3 = customProfileCategory == "LL_DOUBLE_ANGLE";
			CustomHeightLabel.Text = ((!flag) ? "Chiều cao h (mm)" : "Đường kính D (mm)");
			CustomWidthLabel.Text = (flag ? "Không dùng cho ống" : "Chiều rộng b (mm)");
			((UIElement)CustomWidthBox).IsEnabled = !flag;
			TextBlock customWebLabel = CustomWebLabel;
			string text;
			if ((customProfileCategory == "BOX_RECT") | flag)
			{
				text = "Dày thành t (mm)";
			}
			else
			{
				text = (((customProfileCategory == "L_ANGLE") | flag3) ? "Dày cánh t (mm)" : "Dày bụng tw (mm)");
			}
			customWebLabel.Text = text;
			((UIElement)CustomFlangePanel).Visibility = ((!flag2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)CustomGapPanel).Visibility = ((!flag3) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			pGSeqPFsGGl();
			Ev4eqRQVhIC();
			KKHeqvGHJVd();
		}
	}

	private void pGSeqPFsGGl()
	{
		if (CustomProfileNameBox != null)
		{
			object customAutoNameCheck = CustomAutoNameCheck;
			if (customAutoNameCheck != null && ((System.Windows.Controls.Primitives.ToggleButton)customAutoNameCheck).IsChecked == true)
			{
				double double_ = xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomHeightBox, 100.0);
				double double_2 = xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomWidthBox, double_);
				double double_3 = xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomWebBox, 3.2);
				double double_4 = xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomFlangeBox, 3.2);
				double double_5 = xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomGapBox, 8.0);
				string text = CustomProfileCategory switch
				{
					"LL_DOUBLE_ANGLE" => $"2L{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_3)}-h{Vcpegot2HT5(double_5)}", 
					"C_CHANNEL" => $"C{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_3)}x{Vcpegot2HT5(double_4)}", 
					"H_BEAM" => $"H{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_3)}x{Vcpegot2HT5(double_4)}", 
					"L_ANGLE" => $"L{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_3)}", 
					"PIPE_ROUND" => "ỐNG D" + Vcpegot2HT5(double_) + "x" + Vcpegot2HT5(double_3), 
					"I_BEAM" => $"I{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_3)}x{Vcpegot2HT5(double_4)}", 
					_ => $"HỘP {Vcpegot2HT5(double_2)}x{Vcpegot2HT5(double_)}x{Vcpegot2HT5(double_3)}", 
				};
				P4weaP65ZLL = true;
				((System.Windows.Controls.TextBox)CustomProfileNameBox).Text = text;
				P4weaP65ZLL = false;
			}
		}
	}

	private void Ev4eqRQVhIC()
	{
		if (CustomFamilyHintText != null)
		{
			string value = ((CustomProfileTarget != SteelStairProfileTarget.Column) ? "Structural Framing" : "Structural Column");
			string value2 = CustomProfileCategory switch
			{
				"BOX_RECT" => "HSS / SHS / RHS", 
				"C_CHANNEL" => "C/U Channel", 
				"LL_DOUBLE_ANGLE" => "Double Angle", 
				"PIPE_ROUND" => "CHS / Pipe", 
				"L_ANGLE" => "L-Angle", 
				_ => "I/H/Wide Flange", 
			};
			CustomFamilyHintText.Text = $"Family nền cần có: {value} - {value2}. Tool sẽ nhân bản Type, không sửa Type gốc.";
		}
	}

	private void i11eqJ6QpRP(object sender, RoutedEventArgs e)
	{
		try
		{
			StairProfileTypeRequest customProfileRequest = new StairProfileTypeRequest
			{
				Target = CustomProfileTarget,
				Category = CustomProfileCategory,
				Name = ((System.Windows.Controls.TextBox)CustomProfileNameBox).Text?.Trim(),
				HeightMm = RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomHeightBox).Text, "Chiều cao tiết diện"),
				WidthMm = ((CustomProfileCategory == "PIPE_ROUND") ? RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomHeightBox).Text, "Đường kính tiết diện") : RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomWidthBox).Text, "Chiều rộng tiết diện")),
				WebThicknessMm = RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomWebBox).Text, "Chiều dày tiết diện"),
				FlangeThicknessMm = ((!LcteqGRtyQv(CustomProfileCategory)) ? 0.0 : RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomFlangeBox).Text, "Chiều dày cánh")),
				GapMm = ((CustomProfileCategory == "LL_DOUBLE_ANGLE") ? RiQeOcbwBAp(((System.Windows.Controls.TextBox)CustomGapBox).Text, "Khoảng hở thép góc kép") : 0.0),
				PreferredBaseSymbolUniqueId = sq3eqDklVBt()?.UniqueId,
				SaveToLibrary = (((System.Windows.Controls.Primitives.ToggleButton)CustomSaveLibraryCheck).IsChecked == true)
			};
			zC5easT16F3.Mode = SteelStairHandlerMode.CreateProfile;
			zC5easT16F3.CustomProfileRequest = customProfileRequest;
			((UIElement)CreateProfileButton).IsEnabled = false;
			l8Ceq9skUui("Đang tạo Family Type tiết diện mới...", StatusLevel.Info);
			XCCeaH9lH8C.Raise();
		}
		catch (Exception ex)
		{
			l8Ceq9skUui(ex.Message, StatusLevel.Warning);
			MessageBox.Show(ex.Message, "Thêm tiết diện thép", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private SteelStairProfileReference sq3eqDklVBt()
	{
		return CustomProfileTarget switch
		{
			SteelStairProfileTarget.LandingBeam => SelectedProfile((Selector)BeamProfileCombo), 
			SteelStairProfileTarget.Column => SelectedProfile((Selector)ColumnProfileCombo), 
			_ => SelectedProfile((Selector)StringerProfileCombo), 
		};
	}

	private void wbmeqbEFbRH(bool bool_15, StairProfileTypeResult stairProfileTypeResult_0, string string_2)
	{
		((UIElement)CreateProfileButton).IsEnabled = true;
		bool flag = bool_15 && !string.IsNullOrWhiteSpace(stairProfileTypeResult_0?.Warning);
		l8Ceq9skUui(string_2, (!bool_15) ? StatusLevel.Error : ((!flag) ? StatusLevel.Success : StatusLevel.Warning));
		if (bool_15 && stairProfileTypeResult_0 != null)
		{
			zyheOigcCr9(stairProfileTypeResult_0.UniqueId, stairProfileTypeResult_0.Target);
			XBneOT0eoEd();
		}
		MessageBox.Show(string_2, "Thêm tiết diện thép", MessageBoxButton.OK, (bool_15 && !flag) ? MessageBoxImage.Asterisk : MessageBoxImage.Exclamation);
	}

	private void KKHeqvGHJVd()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		Canvas customProfileCanvas = (Canvas)CustomProfileCanvas;
		if (customProfileCanvas != null && customProfileCanvas.ActualWidth >= 40.0 && !(customProfileCanvas.ActualHeight < 40.0))
		{
			customProfileCanvas.Children.Clear();
			double num = Math.Max(1.0, xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomHeightBox, 100.0));
			double num2 = ((!(CustomProfileCategory == "PIPE_ROUND")) ? Math.Max(1.0, xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomWidthBox, 100.0)) : num);
			double num3 = Math.Max(1.0, xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomWebBox, 3.2));
			double num4 = Math.Max(1.0, xRkeqBIC0jU((System.Windows.Controls.TextBox)CustomFlangeBox, num3));
			double num5 = Math.Min(customProfileCanvas.ActualWidth - 74.0, 128.0);
			double num6 = Math.Min(val2: Math.Min(customProfileCanvas.ActualHeight - 32.0, 94.0) / num, val1: num5 / num2);
			double num7 = num2 * num6;
			double num8 = num * num6;
			double num9 = Math.Max(3.0, Math.Min(num3 * num6, Math.Min(num7, num8) * 0.42));
			double num10 = Math.Max(3.0, Math.Min(num4 * num6, num8 * 0.42));
			double num11 = (customProfileCanvas.ActualWidth - num7) * 0.5;
			double num12 = (customProfileCanvas.ActualHeight - num8) * 0.5;
			Brush brush_ = fspeOAWGI3k("AccentVeryLightBrush", Brushes.DimGray);
			Brush brush_2 = fspeOAWGI3k("PrimaryBrush", Brushes.Teal);
			switch (CustomProfileCategory)
			{
			default:
				gCqeqw1CJeP(customProfileCanvas, num11, num12, num7, num8, num9, brush_, brush_2);
				break;
			case "H_BEAM":
			case "I_BEAM":
				uBfeqhf1TjT(customProfileCanvas, num11, num12, num7, num10, brush_, brush_2);
				uBfeqhf1TjT(customProfileCanvas, num11 + (num7 - num9) * 0.5, num12 + num10, num9, num8 - 2.0 * num10, brush_, brush_2);
				uBfeqhf1TjT(customProfileCanvas, num11, num12 + num8 - num10, num7, num10, brush_, brush_2);
				break;
			case "PIPE_ROUND":
				pPweqQqBVsx(customProfileCanvas, num11, num12, num7, num8, num9, brush_, brush_2);
				break;
			case "L_ANGLE":
				fTYeq62wMxu(customProfileCanvas, brush_, brush_2, new Point[6]
				{
					new Point(num11, num12),
					new Point(num11 + num9, num12),
					new Point(num11 + num9, num12 + num8 - num9),
					new Point(num11 + num7, num12 + num8 - num9),
					new Point(num11 + num7, num12 + num8),
					new Point(num11, num12 + num8)
				});
				break;
			case "C_CHANNEL":
				fTYeq62wMxu(customProfileCanvas, brush_, brush_2, new Point[8]
				{
					new Point(num11, num12),
					new Point(num11 + num7, num12),
					new Point(num11 + num7, num12 + num10),
					new Point(num11 + num9, num12 + num10),
					new Point(num11 + num9, num12 + num8 - num10),
					new Point(num11 + num7, num12 + num8 - num10),
					new Point(num11 + num7, num12 + num8),
					new Point(num11, num12 + num8)
				});
				break;
			case "LL_DOUBLE_ANGLE":
			{
				double num13 = (num7 - 8.0) * 0.5;
				fTYeq62wMxu(customProfileCanvas, brush_, brush_2, new Point[6]
				{
					new Point(num11, num12),
					new Point(num11 + num9, num12),
					new Point(num11 + num9, num12 + num8 - num9),
					new Point(num11 + num13, num12 + num8 - num9),
					new Point(num11 + num13, num12 + num8),
					new Point(num11, num12 + num8)
				});
				fTYeq62wMxu(customProfileCanvas, brush_, brush_2, new Point[6]
				{
					new Point(num11 + num7 - num9, num12),
					new Point(num11 + num7, num12),
					new Point(num11 + num7, num12 + num8),
					new Point(num11 + num7 - num13, num12 + num8),
					new Point(num11 + num7 - num13, num12 + num8 - num9),
					new Point(num11 + num7 - num9, num12 + num8 - num9)
				});
				break;
			}
			}
			KM8eqrGOvmU(customProfileCanvas, $"h = {num:0.##}", 6.0, (customProfileCanvas.ActualHeight - 16.0) * 0.5);
			KM8eqrGOvmU(customProfileCanvas, $"b = {num2:0.##}", (customProfileCanvas.ActualWidth - 60.0) * 0.5, customProfileCanvas.ActualHeight - 18.0);
		}
	}

	private static double xRkeqBIC0jU(System.Windows.Controls.TextBox textBox_0, double double_7)
	{
		if (textBox_0 == null)
		{
			return double_7;
		}
		if (!double.TryParse(textBox_0.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(textBox_0.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return double_7;
		}
		return result;
	}

	private static bool LcteqGRtyQv(string string_2)
	{
		if (string_2 == "C_CHANNEL" || string_2 == "H_BEAM")
		{
			return true;
		}
		return string_2 == "I_BEAM";
	}

	private static void uBfeqhf1TjT(System.Windows.Controls.Panel panel_0, double double_7, double double_8, double double_9, double double_10, Brush brush_0, Brush brush_1)
	{
		System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
		{
			Width = Math.Max(0.0, double_9),
			Height = Math.Max(0.0, double_10),
			Fill = brush_0,
			Stroke = brush_1,
			StrokeThickness = 1.5
		};
		Canvas.SetLeft(element, double_7);
		Canvas.SetTop(element, double_8);
		panel_0.Children.Add(element);
	}

	private static void gCqeqw1CJeP(System.Windows.Controls.Panel panel_0, double double_7, double double_8, double double_9, double double_10, double double_11, Brush brush_0, Brush brush_1)
	{
		uBfeqhf1TjT(panel_0, double_7, double_8, double_9, double_11, brush_0, brush_1);
		uBfeqhf1TjT(panel_0, double_7, double_8 + double_10 - double_11, double_9, double_11, brush_0, brush_1);
		uBfeqhf1TjT(panel_0, double_7, double_8 + double_11, double_11, double_10 - 2.0 * double_11, brush_0, brush_1);
		uBfeqhf1TjT(panel_0, double_7 + double_9 - double_11, double_8 + double_11, double_11, double_10 - 2.0 * double_11, brush_0, brush_1);
	}

	private static void pPweqQqBVsx(System.Windows.Controls.Panel panel_0, double double_7, double double_8, double double_9, double double_10, double double_11, Brush brush_0, Brush brush_1)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		GeometryGroup geometryGroup = new GeometryGroup
		{
			FillRule = FillRule.EvenOdd
		};
		geometryGroup.Children.Add(new EllipseGeometry(new Rect(double_7, double_8, double_9, double_10)));
		geometryGroup.Children.Add(new EllipseGeometry(new Rect(double_7 + double_11, double_8 + double_11, Math.Max(1.0, double_9 - 2.0 * double_11), Math.Max(1.0, double_10 - 2.0 * double_11))));
		panel_0.Children.Add(new System.Windows.Shapes.Path
		{
			Data = geometryGroup,
			Fill = brush_0,
			Stroke = brush_1,
			StrokeThickness = 1.5
		});
	}

	private static void fTYeq62wMxu(System.Windows.Controls.Panel panel_0, Brush brush_0, Brush brush_1, object object_4)
	{
		panel_0.Children.Add(new Polygon
		{
			Points = new PointCollection((IEnumerable<Point>)object_4),
			Fill = brush_0,
			Stroke = brush_1,
			StrokeThickness = 1.5,
			StrokeLineJoin = PenLineJoin.Round
		});
	}

	private void KM8eqrGOvmU(Canvas canvas_0, string string_2, double double_7, double double_8)
	{
		TextBlock element = new TextBlock
		{
			Text = string_2,
			Foreground = fspeOAWGI3k("WarningBrush", Brushes.Goldenrod),
			FontSize = 10.0
		};
		Canvas.SetLeft(element, double_7);
		Canvas.SetTop(element, double_8);
		canvas_0.Children.Add(element);
	}

	private void kP2eqXH8sfJ()
	{
		zC5easT16F3.DraftingCompleted = (bool bool_15, string string_2) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				aUReqfmbxN0(bool_15, string_2);
			}));
		};
	}

	private List<StairSheetPage> TLleq0bmM4I(out SteelStairDesign steelStairDesign_1, out StairDrawingSet stairDrawingSet_1)
	{
		steelStairDesign_1 = NrneONX17sR();
		SteelStairGeometry xlh0y4etWF3SsBxwM2yx_ = StairGeometryBuilder.tpXeAB1eYI9(steelStairDesign_1);
		stairDrawingSet_1 = StairDrawingSetBuilder.OSHe5zFJmik(steelStairDesign_1, xlh0y4etWF3SsBxwM2yx_);
		return StairSheetLayoutEngine.A5jeuhwivXS(stairDrawingSet_1, steelStairDesign_1);
	}

	private void tN6eq2kcGIh(object sender, RoutedEventArgs e)
	{
		if (oxeeaDPf7Lh)
		{
			return;
		}
		try
		{
			List<StairSheetPage> list = TLleq0bmM4I(out var steelStairDesign_, out var locjpbe8AFknFbvfNChq_);
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Không dựng được hình chiếu nào để xuất.");
			}
			zC5easT16F3.Mode = SteelStairHandlerMode.ExportDrafting;
			zC5easT16F3.Design = steelStairDesign_;
			zC5easT16F3.DraftingPages = list;
			oxeeaDPf7Lh = true;
			if (ExportRevit2DButton != null)
			{
				((UIElement)ExportRevit2DButton).IsEnabled = false;
			}
			string value = ((locjpbe8AFknFbvfNChq_.Warnings.Count <= 0) ? string.Empty : (" Lưu ý: " + string.Join(" ", locjpbe8AFknFbvfNChq_.Warnings)));
			l8Ceq9skUui($"Đang xuất {list.Count} tờ bản vẽ sang Revit Drafting View...{value}", StatusLevel.Info);
			XCCeaH9lH8C.Raise();
		}
		catch (Exception ex)
		{
			oxeeaDPf7Lh = false;
			if (ExportRevit2DButton != null)
			{
				((UIElement)ExportRevit2DButton).IsEnabled = true;
			}
			l8Ceq9skUui(ex.Message, StatusLevel.Warning);
			MessageBox.Show(ex.Message, "Xuất bản vẽ Revit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void aUReqfmbxN0(bool bool_15, string string_2)
	{
		oxeeaDPf7Lh = false;
		if (ExportRevit2DButton != null)
		{
			((UIElement)ExportRevit2DButton).IsEnabled = true;
		}
		l8Ceq9skUui(string_2, bool_15 ? StatusLevel.Success : StatusLevel.Error);
		MessageBox.Show(string_2, "Xuất bản vẽ Revit", MessageBoxButton.OK, (!bool_15) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
	}

	private void SXieqI3KjXc(object sender, RoutedEventArgs e)
	{
		try
		{
			List<StairSheetPage> list = TLleq0bmM4I(out var steelStairDesign_, out var locjpbe8AFknFbvfNChq_);
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Không dựng được hình chiếu nào để xuất.");
			}
			string text = SteelStairAutoCadExporter.DmUeu1Aws32(list, steelStairDesign_.Name);
			if (locjpbe8AFknFbvfNChq_.Warnings.Count > 0)
			{
				text = text + " Lưu ý: " + string.Join(" ", locjpbe8AFknFbvfNChq_.Warnings);
			}
			l8Ceq9skUui(text, StatusLevel.Success);
		}
		catch (Exception ex)
		{
			l8Ceq9skUui("Không xuất được AutoCAD: " + ex.Message, StatusLevel.Warning);
			MessageBox.Show("Không xuất được AutoCAD: " + ex.Message, "Xuất AutoCAD", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void wHdeqyEiJW1()
	{
		if (SolidViewportHost != null)
		{
			WHoeabiPCpt = new SoftwareViewport3D();
			WHoeabiPCpt.PartPicked += d6oeqWiUas2;
			((Decorator)SolidViewportHost).Child = WHoeabiPCpt;
		}
	}

	private void AICeqSotGee(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1)
	{
		p04eavHas8y = null;
		try
		{
			p04eavHas8y = StairSolidModelBuilder.YMveoZlSj5t(steelStairDesign_1, steelStairGeometry_1);
			WHoeabiPCpt?.U9TTloFwl5I(p04eavHas8y.CyQe475PJKO(), string.Empty);
			VFXeqqddGM4(p04eavHas8y.Warnings);
			if (SolidModelInfoText != null)
			{
				int num = Enumerable.Count(p04eavHas8y.Parts, (StairPart p) => p.Role == StairPartRole.Bolt || p.Role == StairPartRole.AnchorBolt);
				int num2 = p04eavHas8y.Parts.Select((StairPart p) => p.Mark).Distinct().Count();
				int num3 = p04eavHas8y.Joints.Select((StairJoint j) => j.Mark).Distinct().Count();
				SolidModelInfoText.Text = string.Format(CultureInfo.CurrentCulture, "Mô hình khối: {0} chi tiết ({1} số hiệu) · {2} bu lông · {3} loại liên kết · {4:N0} kg", p04eavHas8y.Parts.Count, num2, num, num3, p04eavHas8y.TotalMassKg);
			}
		}
		catch (Exception ex)
		{
			if (SolidModelInfoText != null)
			{
				SolidModelInfoText.Text = "Không dựng được mô hình khối: " + ex.Message;
			}
		}
	}

	private void d6oeqWiUas2(string string_2)
	{
		StairPart vV6J9TMOeu3 = p04eavHas8y?.Find(string_2);
		if (vV6J9TMOeu3 == null)
		{
			return;
		}
		WHoeabiPCpt?.jB3TlkIDnqo(string_2);
		object obj;
		if (!string.IsNullOrEmpty(vV6J9TMOeu3.JointId))
		{
			StairJoint? stairJoint = p04eavHas8y.Joints.FirstOrDefault((StairJoint j) => j.Id == vV6J9TMOeu3.JointId);
			if (stairJoint != null)
			{
				obj = stairJoint.Mark;
				if (obj != null)
				{
					goto IL_0081;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0081;
		}
		string text = string.Empty;
		goto IL_0086;
		IL_0086:
		string text2 = text;
		if (SolidModelInfoText != null)
		{
			SolidModelInfoText.Text = string.Format(CultureInfo.CurrentCulture, "{0} - {1} {2} · L = {3:N0} mm · {4:N1} kg{5}", vV6J9TMOeu3.Mark, vV6J9TMOeu3.Name, vV6J9TMOeu3.Spec, vV6J9TMOeu3.LengthMm, vV6J9TMOeu3.MassKg, text2);
		}
		return;
		IL_0081:
		text = " · " + (string?)obj;
		goto IL_0086;
	}

	private void K3Zeq8uSEUL(bool bool_15)
	{
		if (WHoeabiPCpt != null)
		{
			if (bool_15)
			{
				WHoeabiPCpt.zxsTlFouIJP("front");
			}
			WHoeabiPCpt.jJDTlAtjKqx();
		}
	}

	private void vO9eq5QWhr3()
	{
		Fill(LandingSupportKindCombo, Y3eeaBpPC5X.LandingSupportKind, (StairLandingSupportKind.Columns, "4 cột tại 4 góc"), (StairLandingSupportKind.WallSideA, "Áp tường BTCT cạnh A + 2 cột cạnh B"), (StairLandingSupportKind.WallAtEnd, "Tường BTCT ở đầu chiếu nghỉ (không cột)"));
		Fill(StringerLandingKindCombo, Y3eeaBpPC5X.StringerLandingKind, (StairStringerLandingKind.Supported, "Tựa vào dầm đỡ chiếu nghỉ"), (StairStringerLandingKind.Kinked, "Gãy khúc liên tục thành dầm chiếu nghỉ"));
		Fill(KinkJointKindCombo, w97equuJJUk(Y3eeaBpPC5X), (5, "Gãy đứng tại mép chiếu nghỉ: xiên - đứng - ngang (cùng tiết diện, nối vát)"), (0, "Ghép vát 2 đoạn - hàn ngấu"), (1, "Bẻ gập liền - cắt khấc V, cánh ngoài liền"), (2, "Uốn cong liền R=1000 (máy uốn)"), (3, "Uốn cong liền R=1500 (máy uốn)"), (4, "Uốn cong liền R=2000 (máy uốn)"));
		Fill(SupportBeamKindCombo, Y3eeaBpPC5X.SupportBeamKind, (StairSupportBeamKind.Rolled, "Thép hình (theo tiết diện dầm)"), (StairSupportBeamKind.BentL, "Thép tấm chấn L (gối đỡ dầm khung)"));
		Fill(FrameBeamKindCombo, Y3eeaBpPC5X.FrameBeamKind, (StairFrameBeamKind.Rolled, "Thép hình (theo tiết diện dầm)"), (StairFrameBeamKind.BentL, "Thép chấn L (cánh trên đỡ sàn)"), (StairFrameBeamKind.BentC, "Thép chấn C"));
		Fill(FrameEndKindCombo, Y3eeaBpPC5X.FrameEndKind, (StairFrameEndKind.EndPlate, "Bản mã đầu dầm"), (StairFrameEndKind.BentCleat, "Ke L gập bắt bu lông"));
		Fill(StringerTopKindCombo, Y3eeaBpPC5X.StringerTopKind, (StairStringerTopKind.FinPlate, "Bản mã bụng (hàn dầm đỡ)"), (StairStringerTopKind.EndPlate, "Bản mã đầu xương"), (StairStringerTopKind.BentCleatSingle, "1 ke L gập"), (StairStringerTopKind.BentCleatDouble, "2 ke L gập"));
		Fill(StringerSeatKindCombo, Y3eeaBpPC5X.StringerSeatKind, (StairStringerSeatKind.SeatOnFlange, "Bản đế tựa cánh dầm"), (StairStringerSeatKind.BentSeat, "Gối L gập"), (StairStringerSeatKind.EndPlate, "Bản mã đầu xương"));
		Fill(TreadKindCombo, Y3eeaBpPC5X.TreadKind, (StairTreadKind.FlatPlate, "Tấm phẳng (nhám/gân) + thép góc đỡ"), (StairTreadKind.BentNosing, "Tấm chấn L mũi bậc"), (StairTreadKind.PlateWithRiser, "Bậc + cổ bậc chấn liền (Z)"), (StairTreadKind.Grating, "Grating bản đầu bắt bu lông"), (StairTreadKind.ConcretePan, "Khay chấn U đổ bê tông"));
		Fill(TreadPositionCombo, Y3eeaBpPC5X.TreadPosition, (StairTreadPosition.BetweenStringers, "Giữa 2 xương - thép góc hàn bụng xương"), (StairTreadPosition.OnTopBrackets, "Đặt trên xương - ke tam giác (xương gãy đúng mép chiếu nghỉ)"));
		Fill(SpliceKindCombo, Y3eeaBpPC5X.ColumnSpliceEveryStories, (0, "Cột liền suốt (không nối)"), (1, "Nối mỗi tầng (+1.0 m trên sàn)"), (2, "Nối mỗi 2 tầng (+1.0 m trên sàn)"));
		Fill(BracingKindCombo, Y3eeaBpPC5X.BracingKind, (StairBracingKind.None, "Không giằng"), (StairBracingKind.LongSides, "Chữ X thép dẹt - 2 mặt dọc ngoài"));
		Fill(FootKindCombo, Y3eeaBpPC5X.FootKind, (StairFootKind.CastInAnchors, "Bản đế + bu lông neo chờ"), (StairFootKind.ChemAnchors, "Bản đế + bu lông hóa chất (BTCT có sẵn)"), (StairFootKind.EmbedPlate, "Bản mã chôn sẵn - hàn chân xương"));
		Fill(FloorTieKindCombo, Y3eeaBpPC5X.FloorLandingTieKind, (StairFloorLandingTieKind.FrameOnly, "Chỉ tựa khung cột thang"), (StairFloorLandingTieKind.SlabEdgeSeat, "Gối thép góc lên mép sàn BTCT"));
		int current = ((!Y3eeaBpPC5X.HandrailRoundTube) ? 2 : ((Y3eeaBpPC5X.HandrailTubeDiameterMm > 45.0) ? 1 : 0));
		Fill(HandrailKindCombo, current, (0, "Ống tròn Ø42.2x2"), (1, "Ống tròn Ø48.6x2.3"), (2, "Hộp vuông theo cỡ thanh lan can"));
		Fill(RailingPostMountCombo, Y3eeaBpPC5X.RailingPostMount, (StairRailingPostMount.SideMounted, "Hàn hông xương / dầm (bản mã đứng)"), (StairRailingPostMount.OnTop, "Đứng trên xương / bản đế trên sàn"));
		Fill(InnerRailingCombo, Y3eeaBpPC5X.InnerRailingKind, (StairInnerRailingKind.CenterPosts, "1 hàng trụ giữa khe - 2 tay vịn"), (StairInnerRailingKind.PerFlight, "Mỗi vế 1 lan can riêng"));
		Fill(RailingInfillCombo, Y3eeaBpPC5X.RailingInfillKind, (StairRailingInfillKind.Rails, "2 thanh ngang song song tay vịn"), (StairRailingInfillKind.Balusters, "Song đứng khe hở 100 + thanh dưới"), (StairRailingInfillKind.None, "Không (chỉ trụ + tay vịn)"));
		Fill(ToePlateCombo, Y3eeaBpPC5X.ToePlate, (true, "Có - FB100x5"), (false, "Không"));
		Fill(CodeWidthCaseCombo, Y3eeaBpPC5X.CodeWidthCase, ((IEnumerable<(double, string)>)StairCodeChecker.WliepJva8Bk).Select(((double widthMm, string text) c, int i) => (i: i, text: c.text)).ToArray());
		((System.Windows.Controls.TextBox)BentThicknessBox).Text = Format(Y3eeaBpPC5X.BentThicknessMm);
		((System.Windows.Controls.TextBox)SupportBentWidthBox).Text = Format(Y3eeaBpPC5X.SupportBentWidthMm);
		((System.Windows.Controls.TextBox)BentCleatBox).Text = Format(Y3eeaBpPC5X.BentCleatLegMm) + "/" + Format(Y3eeaBpPC5X.BentCleatThicknessMm);
		if (KinkJointKindCombo != null)
		{
			((UIElement)KinkJointKindCombo).IsEnabled = Y3eeaBpPC5X.StringerLandingKind == StairStringerLandingKind.Kinked;
		}
		CcUeaGvSOWw = true;
	}

	private static int w97equuJJUk(SteelStairConstructionSettings steelStairConstructionSettings_1)
	{
		if (steelStairConstructionSettings_1.KinkJointKind != StairKinkJointKind.VerticalStep)
		{
			if (steelStairConstructionSettings_1.KinkJointKind != StairKinkJointKind.MiterWeld)
			{
				if (steelStairConstructionSettings_1.KinkJointKind != StairKinkJointKind.NotchBend)
				{
					if (!(steelStairConstructionSettings_1.KinkBendRadiusMm < 1750.0))
					{
						return 4;
					}
					if (steelStairConstructionSettings_1.KinkBendRadiusMm >= 1250.0)
					{
						return 3;
					}
					return 2;
				}
				return 1;
			}
			return 0;
		}
		return 5;
	}

	private static void Fill<T>(object combo, T current, params (T value, string text)[] items)
	{
		if (combo != null)
		{
			((ItemsControl)combo).Items.Clear();
			foreach ((T, string) tuple in items)
			{
				ItemCollection items2 = ((ItemsControl)combo).Items;
				YisRAvJMF5nJ7Awfwdwa<T> yisRAvJMF5nJ7Awfwdwa = new YisRAvJMF5nJ7Awfwdwa<T>();
				(yisRAvJMF5nJ7Awfwdwa.Value, yisRAvJMF5nJ7Awfwdwa.Text) = tuple;
				items2.Add(yisRAvJMF5nJ7Awfwdwa);
			}
			((Selector)combo).SelectedIndex = Math.Max(0, Array.FindIndex(items, ((T value, string text) item) => EqualityComparer<T>.Default.Equals(item.value, current)));
		}
	}

	private static T Selected<T>(Selector combo, T fallback)
	{
		if (combo?.SelectedItem is YisRAvJMF5nJ7Awfwdwa<T> yisRAvJMF5nJ7Awfwdwa)
		{
			return yisRAvJMF5nJ7Awfwdwa.Value;
		}
		return fallback;
	}

	private static string Format(double value)
	{
		return value.ToString("0.#", CultureInfo.InvariantCulture);
	}

	private static double Muoeq1ATNpC(string string_2, double double_7)
	{
		if (double.TryParse((string_2 ?? string.Empty).Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && !(result <= 0.0))
		{
			return result;
		}
		return double_7;
	}

	private void k5feq7OcbJe()
	{
		if (CcUeaGvSOWw)
		{
			SteelStairConstructionSettings y3eeaBpPC5X = Y3eeaBpPC5X;
			y3eeaBpPC5X.LandingSupportKind = Selected((Selector)LandingSupportKindCombo, y3eeaBpPC5X.LandingSupportKind);
			y3eeaBpPC5X.StringerLandingKind = Selected((Selector)StringerLandingKindCombo, y3eeaBpPC5X.StringerLandingKind);
			int num = Selected((Selector)KinkJointKindCombo, w97equuJJUk(y3eeaBpPC5X));
			y3eeaBpPC5X.KinkJointKind = ((num == 5) ? StairKinkJointKind.VerticalStep : ((num > 0) ? ((num == 1) ? StairKinkJointKind.NotchBend : StairKinkJointKind.RadiusBend) : StairKinkJointKind.MiterWeld));
			if (num >= 2 && num <= 4)
			{
				SteelStairConstructionSettings steelStairConstructionSettings = y3eeaBpPC5X;
				double kinkBendRadiusMm;
				if (num == 2)
				{
					kinkBendRadiusMm = 1000.0;
				}
				else
				{
					kinkBendRadiusMm = ((num != 3) ? 2000.0 : 1500.0);
				}
				steelStairConstructionSettings.KinkBendRadiusMm = kinkBendRadiusMm;
			}
			y3eeaBpPC5X.SupportBeamKind = Selected((Selector)SupportBeamKindCombo, y3eeaBpPC5X.SupportBeamKind);
			y3eeaBpPC5X.FrameBeamKind = Selected((Selector)FrameBeamKindCombo, y3eeaBpPC5X.FrameBeamKind);
			y3eeaBpPC5X.FrameEndKind = Selected((Selector)FrameEndKindCombo, y3eeaBpPC5X.FrameEndKind);
			y3eeaBpPC5X.StringerTopKind = Selected((Selector)StringerTopKindCombo, y3eeaBpPC5X.StringerTopKind);
			y3eeaBpPC5X.StringerSeatKind = Selected((Selector)StringerSeatKindCombo, y3eeaBpPC5X.StringerSeatKind);
			y3eeaBpPC5X.TreadKind = Selected((Selector)TreadKindCombo, y3eeaBpPC5X.TreadKind);
			y3eeaBpPC5X.TreadPosition = Selected((Selector)TreadPositionCombo, y3eeaBpPC5X.TreadPosition);
			y3eeaBpPC5X.ColumnSpliceEveryStories = Selected((Selector)SpliceKindCombo, y3eeaBpPC5X.ColumnSpliceEveryStories);
			y3eeaBpPC5X.BracingKind = Selected((Selector)BracingKindCombo, y3eeaBpPC5X.BracingKind);
			y3eeaBpPC5X.FootKind = Selected((Selector)FootKindCombo, y3eeaBpPC5X.FootKind);
			y3eeaBpPC5X.FloorLandingTieKind = Selected((Selector)FloorTieKindCombo, y3eeaBpPC5X.FloorLandingTieKind);
			int num2 = Selected((Selector)HandrailKindCombo, y3eeaBpPC5X.HandrailRoundTube ? ((y3eeaBpPC5X.HandrailTubeDiameterMm > 45.0) ? 1 : 0) : 2);
			y3eeaBpPC5X.HandrailRoundTube = num2 != 2;
			if (num2 == 0)
			{
				y3eeaBpPC5X.HandrailTubeDiameterMm = 42.2;
				y3eeaBpPC5X.HandrailTubeThicknessMm = 2.0;
			}
			if (num2 == 1)
			{
				y3eeaBpPC5X.HandrailTubeDiameterMm = 48.6;
				y3eeaBpPC5X.HandrailTubeThicknessMm = 2.3;
			}
			y3eeaBpPC5X.RailingInfillKind = Selected((Selector)RailingInfillCombo, y3eeaBpPC5X.RailingInfillKind);
			y3eeaBpPC5X.RailingPostMount = Selected((Selector)RailingPostMountCombo, y3eeaBpPC5X.RailingPostMount);
			y3eeaBpPC5X.InnerRailingKind = Selected((Selector)InnerRailingCombo, y3eeaBpPC5X.InnerRailingKind);
			y3eeaBpPC5X.ToePlate = Selected((Selector)ToePlateCombo, y3eeaBpPC5X.ToePlate);
			y3eeaBpPC5X.CodeWidthCase = Selected((Selector)CodeWidthCaseCombo, y3eeaBpPC5X.CodeWidthCase);
			y3eeaBpPC5X.BentThicknessMm = Math.Max(2.0, Math.Min(25.0, Muoeq1ATNpC(((System.Windows.Controls.TextBox)BentThicknessBox).Text, y3eeaBpPC5X.BentThicknessMm)));
			y3eeaBpPC5X.SupportBentWidthMm = Math.Max(50.0, Math.Min(400.0, Muoeq1ATNpC(((System.Windows.Controls.TextBox)SupportBentWidthBox).Text, y3eeaBpPC5X.SupportBentWidthMm)));
			string[] array = (((System.Windows.Controls.TextBox)BentCleatBox).Text ?? string.Empty).Split('/', 'x', 'X');
			if (array.Length != 0)
			{
				y3eeaBpPC5X.BentCleatLegMm = Math.Max(50.0, Math.Min(200.0, Muoeq1ATNpC(array[0], y3eeaBpPC5X.BentCleatLegMm)));
			}
			if (array.Length > 1)
			{
				y3eeaBpPC5X.BentCleatThicknessMm = Math.Max(4.0, Math.Min(20.0, Muoeq1ATNpC(array[1], y3eeaBpPC5X.BentCleatThicknessMm)));
			}
		}
	}

	private void CgoeqOjUSc3(SteelStairDesign steelStairDesign_1, SteelStairGeometry steelStairGeometry_1)
	{
		if (CodeCheckText != null)
		{
			List<StairCodeCheckItem> list = StairCodeChecker.NARepPsighD(steelStairDesign_1, steelStairGeometry_1);
			CodeCheckText.Text = StairCodeChecker.Format(list);
			if (TryFindResource((!list.All((StairCodeCheckItem i) => i.Ok)) ? "WarningBrush" : "SuccessBrush") is Brush foreground)
			{
				CodeCheckText.Foreground = foreground;
			}
		}
	}

	private void VFXeqqddGM4(IEnumerable<string> ienumerable_0)
	{
		if (ConnectionWarningText == null)
		{
			return;
		}
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.Where((string w) => !string.IsNullOrWhiteSpace(w)).Distinct().ToList();
			if (obj != null)
			{
				goto IL_0029;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<string>();
		goto IL_0029;
		IL_0029:
		List<string> list = (List<string>)obj;
		ConnectionWarningText.Text = ((list.Count != 0) ? ("• " + string.Join(Environment.NewLine + "• ", list)) : string.Empty);
	}

	private void cL6eqgkWg6r(object sender, SelectionChangedEventArgs e)
	{
		if (!CcUeaGvSOWw)
		{
			return;
		}
		bool flag = Selected((Selector)StringerLandingKindCombo, StairStringerLandingKind.Supported) == StairStringerLandingKind.Kinked;
		UIElement[] array = new UIElement[3]
		{
			(UIElement)SupportBeamKindCombo,
			(UIElement)StringerTopKindCombo,
			(UIElement)StringerSeatKindCombo
		};
		foreach (UIElement uIElement in array)
		{
			if (uIElement != null)
			{
				uIElement.IsEnabled = !flag;
			}
		}
		if (KinkJointKindCombo != null)
		{
			((UIElement)KinkJointKindCombo).IsEnabled = flag;
		}
		XBneOT0eoEd();
	}

	private void lTQeqatZyGu(object sender, RoutedEventArgs e)
	{
		if (CcUeaGvSOWw)
		{
			XBneOT0eoEd();
		}
	}

	private void Cm3eqKJwAhD()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		gWXeahMVrBy = b5meqE4PoFg(PlanDrawingHost, "Đang dựng mặt bằng từ mô hình khối...", bool_15: true);
		KCseaw0wC0c = b5meqE4PoFg(SectionDrawingHost, "Đang dựng mặt cắt từ mô hình khối...", bool_15: true);
		UiYeaQ2RrI0 = b5meqE4PoFg(DetailDrawingHost, "Đang dựng hình chi tiết...", bool_15: true);
		KKnea6p5rvs = b5meqE4PoFg(SheetDrawingHost, "Đang dàn trang...", bool_15: false);
		hrwea0U2OYh = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(350.0)
		};
		hrwea0U2OYh.Tick += (object? sender, EventArgs e) =>
		{
			hrwea0U2OYh.Stop();
			ktFeqpTWUeM();
		};
		if (PlanStoryCombo != null)
		{
			((Selector)PlanStoryCombo).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				j5uegsstBLC();
			};
		}
		if (SectionFlightCombo != null)
		{
			((Selector)SectionFlightCombo).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
			{
				gOJegHCMcUl();
			};
		}
	}

	private StairDrawingCanvas b5meqE4PoFg(Border border_2, string string_2, bool bool_15)
	{
		if (border_2 != null)
		{
			StairDrawingCanvas stairDrawingCanvas2 = new StairDrawingCanvas
			{
				EmptyText = string_2
			};
			border_2.Child = new StairDrawingToolbarPanel(stairDrawingCanvas2, bool_15);
			if (bool_15)
			{
				stairDrawingCanvas2.EditProvider = (string b) => GG5eaJOiaxn.FirstOrDefault((StairViewEdit item) => string.Equals(item.ViewKey, b, StringComparison.Ordinal));
				stairDrawingCanvas2.LevelTextProvider = N7WeqYF9YjB;
				stairDrawingCanvas2.EditRequested += EWKeq4QQvun;
				stairDrawingCanvas2.KeysOfKind = (StairViewKind stairViewKind_0) =>
				{
					StairDrawingSet wN2ear8OHFa = WN2ear8OHFa;
					object obj;
					if (wN2ear8OHFa != null)
					{
						obj = (from v in wN2ear8OHFa.Views
							where v.Kind == stairViewKind_0
							select v.Key).ToList();
						if (obj != null)
						{
							goto IL_0066;
						}
					}
					else
					{
						obj = null;
					}
					obj = new List<string>();
					goto IL_0066;
					IL_0066:
					return (IEnumerable<string>)obj;
				};
				stairDrawingCanvas2.UndoRequested += (object? sender, EventArgs e) =>
				{
					Yo0eqoH2oRP();
				};
				stairDrawingCanvas2.RedoRequested += (object? sender, EventArgs e) =>
				{
					JuQeqktk0r6();
				};
			}
			return stairDrawingCanvas2;
		}
		return null;
	}

	private void EWKeq4QQvun(object object_4, StairViewEditRequestedEventArgs stairViewEditRequestedEventArgs_0)
	{
		if (stairViewEditRequestedEventArgs_0 == null || stairViewEditRequestedEventArgs_0.Apply == null || string.IsNullOrEmpty(stairViewEditRequestedEventArgs_0.ViewKey))
		{
			return;
		}
		List<string> WsJJ9BiGQxi = new List<string> { stairViewEditRequestedEventArgs_0.ViewKey };
		WsJJ9BiGQxi.AddRange(stairViewEditRequestedEventArgs_0.ExtraEditKeys.Where((string k) => !WsJJ9BiGQxi.Contains(k)));
		List<string> Mv6J9GPI832 = new List<string>(WsJJ9BiGQxi);
		Mv6J9GPI832.AddRange(stairViewEditRequestedEventArgs_0.ExtraRebuildKeys.Where((string k) => !Mv6J9GPI832.Contains(k)));
		string text = string.Join("\n", Mv6J9GPI832);
		B7VeayA78BW.nxDe7TPn46J(GG5eaJOiaxn, text);
		foreach (string item in WsJJ9BiGQxi)
		{
			stairViewEditRequestedEventArgs_0.Apply(StairAnnotationEditHelper.rbIe7mO246H(GG5eaJOiaxn, item));
		}
		StairAnnotationEditHelper.MXee7xigXoA(GG5eaJOiaxn);
		Tv5eqFQJVm7(text, stairViewEditRequestedEventArgs_0.Description + " · Ctrl+Z: hoàn tác");
	}

	private void Yo0eqoH2oRP()
	{
		string text = B7VeayA78BW.Undo(GG5eaJOiaxn);
		if (text != null)
		{
			nbFeqA5Yhqr();
			Tv5eqFQJVm7(text, "Đã hoàn tác chỉnh sửa bản vẽ.");
		}
		else
		{
			l8Ceq9skUui("Không còn thao tác để hoàn tác.", StatusLevel.Info);
		}
	}

	private void JuQeqktk0r6()
	{
		string text = B7VeayA78BW.Redo(GG5eaJOiaxn);
		if (text == null)
		{
			l8Ceq9skUui("Không còn thao tác để làm lại.", StatusLevel.Info);
			return;
		}
		nbFeqA5Yhqr();
		Tv5eqFQJVm7(text, "Đã làm lại chỉnh sửa bản vẽ.");
	}

	private void nbFeqA5Yhqr()
	{
		StairDrawingCanvas[] array = new StairDrawingCanvas[3] { gWXeahMVrBy, KCseaw0wC0c, UiYeaQ2RrI0 };
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.g5feKV4tcnh();
		}
	}

	private void Tv5eqFQJVm7(string string_2, string string_3)
	{
		if (NaWealQSpXN == null)
		{
			return;
		}
		int count = GG5eaJOiaxn.Count;
		l8Ceq9skUui(string_3 + ((count <= 0) ? string.Empty : (" · " + count + " hình chiếu có chỉnh sửa tay")), StatusLevel.Info);
		DispatcherTimer val = hrwea0U2OYh;
		if (val != null)
		{
			val.Stop();
		}
		int yKXJ92wKW02 = ++KFWea2tUiD7;
		StairDrawingSet MngJ9Q0bLsr = WN2ear8OHFa;
		SteelStairDesign iD2J9rjQB6q = NaWealQSpXN;
		SteelStairGeometry O1WJ9XAdFwD = UoxeaMHqOYS;
		StairSolidModel model = p04eavHas8y;
		if (!A5peafMJerf && MngJ9Q0bLsr != null && O1WJ9XAdFwD != null && model != null && !string.IsNullOrEmpty(string_2))
		{
			iD2J9rjQB6q.ViewEdits = StairAnnotationEditHelper.mJPe7jHqJac(GG5eaJOiaxn);
			A5peafMJerf = true;
			Task.Run(() =>
			{
				StairDrawingSet stairDrawingSet = MngJ9Q0bLsr.coRe8YKI8UD();
				foreach (string item in string_2.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Distinct())
				{
					if (!StairDrawingSetBuilder.XxmeuVJhWyi(stairDrawingSet, iD2J9rjQB6q, O1WJ9XAdFwD, model, item))
					{
						return (Tuple<StairDrawingSet, List<StairSheetPage>>)null;
					}
				}
				return Tuple.Create(stairDrawingSet, StairSheetLayoutEngine.A5jeuhwivXS(stairDrawingSet, iD2J9rjQB6q));
			}).ContinueWith((Task<Tuple<StairDrawingSet, List<StairSheetPage>>> task) => ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				A5peafMJerf = false;
				if (yKXJ92wKW02 == KFWea2tUiD7)
				{
					if (task.IsFaulted || task.Result == null)
					{
						ktFeqpTWUeM();
					}
					else
					{
						WN2ear8OHFa = task.Result.Item1;
						wXHeaXPi2Xw = task.Result.Item2;
						G3deqzrNJpc();
					}
				}
				else
				{
					DispatcherTimer val2 = hrwea0U2OYh;
					if (val2 != null)
					{
						val2.Start();
					}
				}
			}), Array.Empty<object>()));
		}
		else
		{
			ktFeqpTWUeM();
		}
	}

	private string N7WeqYF9YjB(StairDrawingView gofOiBe8fRvqOlKSW217_0, double double_7)
	{
		if (gofOiBe8fRvqOlKSW217_0 == null || UoxeaMHqOYS == null)
		{
			return string.Empty;
		}
		if (gofOiBe8fRvqOlKSW217_0.Kind == StairViewKind.FlightSection || gofOiBe8fRvqOlKSW217_0.Kind == StairViewKind.CrossSection || gofOiBe8fRvqOlKSW217_0.Kind == StairViewKind.Elevation)
		{
			double num = (UoxeaMHqOYS.BaseElevationMm + Math.Round(double_7)) / 1000.0;
			if (Math.Abs(num) >= 0.0005)
			{
				return ((num <= 0.0) ? "-" : "+") + Math.Abs(num).ToString("0.000", CultureInfo.InvariantCulture);
			}
			return "±0.000";
		}
		return string.Empty;
	}

	private void vnAeqd35nyl()
	{
		if (hrwea0U2OYh != null)
		{
			KFWea2tUiD7++;
			hrwea0U2OYh.Stop();
			hrwea0U2OYh.Start();
		}
	}

	private void ktFeqpTWUeM()
	{
		if (A5peafMJerf)
		{
			hrwea0U2OYh.Start();
			return;
		}
		SteelStairDesign tFPJ98c07td = NaWealQSpXN;
		SteelStairGeometry Us8J95LJsuo = UoxeaMHqOYS;
		StairSolidModel model = p04eavHas8y;
		if (tFPJ98c07td == null || Us8J95LJsuo == null || model == null)
		{
			return;
		}
		tFPJ98c07td.ViewEdits = StairAnnotationEditHelper.mJPe7jHqJac(GG5eaJOiaxn);
		int CPYJ91SQGyE = KFWea2tUiD7;
		A5peafMJerf = true;
		XTIeqtaNj7J("Đang dựng bản vẽ 2D từ mô hình khối...");
		Task.Run(() =>
		{
			StairDrawingSet stairDrawingSet = StairDrawingSetBuilder.OSHe5zFJmik(tFPJ98c07td, Us8J95LJsuo, model);
			List<StairSheetPage> item = StairSheetLayoutEngine.A5jeuhwivXS(stairDrawingSet, tFPJ98c07td);
			return Tuple.Create(stairDrawingSet, item);
		}).ContinueWith((Task<Tuple<StairDrawingSet, List<StairSheetPage>>> task) => ((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			A5peafMJerf = false;
			if (!task.IsFaulted)
			{
				if (CPYJ91SQGyE == KFWea2tUiD7)
				{
					WN2ear8OHFa = task.Result.Item1;
					wXHeaXPi2Xw = task.Result.Item2;
					G3deqzrNJpc();
				}
				else
				{
					hrwea0U2OYh.Start();
				}
				return;
			}
			AggregateException? exception = task.Exception;
			object obj;
			if (exception == null)
			{
				obj = null;
			}
			else
			{
				obj = exception.GetBaseException().Message;
				if (obj != null)
				{
					goto IL_00a8;
				}
			}
			obj = "lỗi không xác định";
			goto IL_00a8;
			IL_00a8:
			string text = (string)obj;
			XTIeqtaNj7J("Không dựng được bản vẽ: " + text);
		}), Array.Empty<object>()));
	}

	private void XTIeqtaNj7J(string string_2)
	{
		if (DetailInfoText != null && WN2ear8OHFa == null)
		{
			DetailInfoText.Text = string_2;
		}
		if (SheetInfoText != null && WN2ear8OHFa == null)
		{
			SheetInfoText.Text = string_2;
		}
		if (WN2ear8OHFa != null && SheetInfoText != null && string_2.StartsWith("Không", StringComparison.Ordinal))
		{
			SheetInfoText.Text = string_2;
		}
	}

	private void G3deqzrNJpc()
	{
		q7qeaIjsvs5 = true;
		try
		{
			string zfVJ9aidYSd = (((Selector)DetailViewCombo)?.SelectedItem as AJvBkvJMzokt4cjAsYyr)?.Key;
			List<AJvBkvJMzokt4cjAsYyr> list = (from v in WN2ear8OHFa.Views
				where v.Kind != StairViewKind.Plan && v.Kind != StairViewKind.FlightSection
				select new AJvBkvJMzokt4cjAsYyr
				{
					Key = v.Key,
					Text = v.DisplayName + "  (1:" + v.Scale.ToString(CultureInfo.InvariantCulture) + ")"
				}).ToList();
			foreach (AJvBkvJMzokt4cjAsYyr item in list.Where((AJvBkvJMzokt4cjAsYyr c) => c.Key.StartsWith("BOM", StringComparison.Ordinal)))
			{
				item.Text = item.Text.Replace("  (1:1)", string.Empty);
			}
			if (DetailViewCombo != null)
			{
				((ItemsControl)DetailViewCombo).ItemsSource = list;
				int val = list.FindIndex((AJvBkvJMzokt4cjAsYyr c) => c.Key == zfVJ9aidYSd);
				((Selector)DetailViewCombo).SelectedIndex = ((list.Count == 0) ? (-1) : Math.Max(0, val));
			}
			int val2 = ((Selector)SheetPageCombo)?.SelectedIndex ?? 0;
			List<AJvBkvJMzokt4cjAsYyr> list2 = wXHeaXPi2Xw.Select((StairSheetPage p) => new AJvBkvJMzokt4cjAsYyr
			{
				Key = p.Index.ToString(CultureInfo.InvariantCulture),
				Text = "Tờ " + p.Index + "/" + p.Count + ": " + XGpegVoe5vB(p.Title, 70)
			}).ToList();
			if (SheetPageCombo != null)
			{
				((ItemsControl)SheetPageCombo).ItemsSource = list2;
				((Selector)SheetPageCombo).SelectedIndex = ((list2.Count != 0) ? Math.Max(0, Math.Min(list2.Count - 1, val2)) : (-1));
			}
		}
		finally
		{
			q7qeaIjsvs5 = false;
		}
		j5uegsstBLC(bool_15: true);
		gOJegHCMcUl(bool_15: true);
		byZegUHVmsN(bool_15: true);
		WEuegLtr134(bool_15: true);
	}

	private static string XGpegVoe5vB(string string_2, int int_1)
	{
		string_2 = string_2 ?? string.Empty;
		if (string_2.Length <= int_1)
		{
			return string_2;
		}
		return string_2.Substring(0, int_1 - 1) + "…";
	}

	private StairDrawingView Bh1egnNKpi1(string string_2)
	{
		return WN2ear8OHFa?.Views.FirstOrDefault((StairDrawingView v) => v.Key == string_2);
	}

	private static void Show(StairDrawingCanvas preview, StairDrawingView view, bool keepView, string missing)
	{
		if (preview != null)
		{
			if (view != null)
			{
				preview.hsOeKHm4aVc(view, keepView);
				return;
			}
			preview.EmptyText = missing;
			preview.hsOeKHm4aVc(null, bool_6: false);
		}
	}

	private void j5uegsstBLC(bool bool_15 = false)
	{
		if (WN2ear8OHFa != null)
		{
			int int_ = (((Selector)PlanStoryCombo)?.SelectedItem as QNiENuJMKBjqDrh9EU4Y)?.StoryIndex ?? 0;
			StairDrawingView stairDrawingView = Bh1egnNKpi1(StairPlanViewBuilder.PQ8e51N0blb(int_));
			Show(gWXeahMVrBy, stairDrawingView, bool_15, "Không có mặt bằng cho tầng này (kiểm tra thiết lập bản vẽ).");
			if (PlanDrawingInfoText != null && stairDrawingView != null)
			{
				PlanDrawingInfoText.Text = stairDrawingView.DisplayName + " · TL 1:" + stairDrawingView.Scale + " · Con lăn: zoom · Kéo vùng trống: di chuyển · Kéo dim/chữ/tag/LK: dời vị trí · Nhấp đúp chữ: sửa · Chuột phải: menu · Ctrl+Z/Y";
			}
		}
	}

	private void gOJegHCMcUl(bool bool_15 = false)
	{
		if (WN2ear8OHFa != null)
		{
			int int_ = (((Selector)SectionFlightCombo)?.SelectedItem as E79CxGJMotXS1lo1n7jg)?.FlightIndex ?? 0;
			Show(KCseaw0wC0c, Bh1egnNKpi1(StairSectionViewBuilder.A6ue5E5bAii(int_)), bool_15, "Không có mặt cắt cho vế này.");
		}
	}

	private void byZegUHVmsN(bool bool_15 = false)
	{
		if (WN2ear8OHFa == null)
		{
			return;
		}
		string text = (((Selector)DetailViewCombo)?.SelectedItem as AJvBkvJMzokt4cjAsYyr)?.Key;
		StairDrawingView view = ((text == null) ? null : Bh1egnNKpi1(text));
		Show(UiYeaQ2RrI0, view, bool_15, "Chọn hình cần xem.");
		if (DetailInfoText != null)
		{
			int num = Enumerable.Count(WN2ear8OHFa.Views, (StairDrawingView v) => v.Kind == StairViewKind.Detail);
			string text2 = ((WN2ear8OHFa.Warnings.Count > 0) ? (" · Lưu ý: " + string.Join(" ", WN2ear8OHFa.Warnings)) : string.Empty);
			DetailInfoText.Text = num + " hình chi tiết liên kết · " + WN2ear8OHFa.Views.Count + " hình chiếu" + text2;
		}
	}

	private void WEuegLtr134(bool bool_15 = false)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (KKnea6p5rvs == null)
		{
			return;
		}
		int num = ((Selector)SheetPageCombo)?.SelectedIndex ?? (-1);
		if (num < 0 || num >= wXHeaXPi2Xw.Count)
		{
			KKnea6p5rvs.EmptyText = "Chưa có tờ bản vẽ.";
			KKnea6p5rvs.VveeaaFmMIr(null, Rect.Empty, 1.0);
			return;
		}
		StairSheetPage stairSheetPage = wXHeaXPi2Xw[num];
		Rect val = new Rect(0.0, 0.0, stairSheetPage.FrameWidth, stairSheetPage.FrameHeight);
		SteelStairDesign naWealQSpXN = NaWealQSpXN;
		object obj;
		if (naWealQSpXN != null)
		{
			obj = naWealQSpXN.Drawing;
			if (obj != null)
			{
				goto IL_00b1;
			}
		}
		else
		{
			obj = null;
		}
		obj = new SteelStairDrawingSettings();
		goto IL_00b1;
		IL_00b1:
		SteelStairDrawingSettings steelStairDrawingSettings = (SteelStairDrawingSettings)obj;
		string string_ = (steelStairDrawingSettings.SheetPrefix ?? "KC-CT-") + stairSheetPage.Index.ToString("00", CultureInfo.InvariantCulture) + "   " + XGpegVoe5vB(stairSheetPage.Title, 110);
		KKnea6p5rvs.VveeaaFmMIr(stairSheetPage.Scene, val, stairSheetPage.FrameScale, val, string_, stairSheetPage.FrameScale, bool_15);
		if (SheetInfoText != null)
		{
			SheetInfoText.Text = string.Format(CultureInfo.CurrentCulture, "{0} tờ {1} · khung 1:{2} · {3} hình chiếu trên tờ này · Nút \"Xuất Revit 2D\" / \"Xuất CAD\" xuất đúng các tờ này", wXHeaXPi2Xw.Count, steelStairDrawingSettings.Paper, stairSheetPage.FrameScale, stairSheetPage.Placements.Count);
		}
	}

	private void uTfegCECOog(object sender, SelectionChangedEventArgs e)
	{
		if (!q7qeaIjsvs5)
		{
			byZegUHVmsN();
		}
	}

	private void itOegi87ZnN(object sender, SelectionChangedEventArgs e)
	{
		if (!q7qeaIjsvs5)
		{
			WEuegLtr134();
		}
	}

	private void ereegeiU5BN(object sender, RoutedEventArgs e)
	{
		if (SheetPageCombo != null && ((Selector)SheetPageCombo).SelectedIndex > 0)
		{
			((Selector)SheetPageCombo).SelectedIndex--;
		}
	}

	private void woVegl0uhR2(object sender, RoutedEventArgs e)
	{
		if (SheetPageCombo != null && ((Selector)SheetPageCombo).SelectedIndex < wXHeaXPi2Xw.Count - 1)
		{
			((Selector)SheetPageCombo).SelectedIndex++;
		}
	}

	private void xSdegMdNye8(string string_2)
	{
		zC5easT16F3.SessionSaved = (bool ok, string message, SteelStairDesign design) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				vhhegB4VmIC(ok, message, design);
			}));
		};
		Closing += YaWegh4nj4Q;
		try
		{
			peteaSdXbNj = SteelStairDesignStorage.URjeFqC266i(IDGeaVIqb3n);
		}
		catch (Exception ex)
		{
			peteaSdXbNj = new List<SteelStairDesign>();
			try
			{
				LogHelper.Log("Loi doc phien cau thang thep: " + ex);
			}
			catch
			{
			}
		}
		SteelStairDesign steelStairDesign = ((!string.IsNullOrWhiteSpace(string_2)) ? peteaSdXbNj.FirstOrDefault((SteelStairDesign d) => d.DesignId == string_2) : peteaSdXbNj.FirstOrDefault());
		h0oegm2rC5K(steelStairDesign?.DesignId);
		if (steelStairDesign != null)
		{
			VDFegweSm1q(SteelStairSessionSerializer.ERweFF476lg(steelStairDesign));
			bool flag = !string.IsNullOrWhiteSpace(string_2);
			HEwegxWLrAp((flag ? "Đã mở phiên của cầu thang đang chọn: " : "Đã mở phiên gần nhất: ") + steelStairDesign.Name + D0geg9QWMZ6(steelStairDesign) + ". Bấm \"Mới\" để làm cầu thang khác.");
		}
		else
		{
			HEwegxWLrAp((peteaSdXbNj.Count == 0) ? "Dự án chưa có phiên nào. Bấm \"Lưu\" để lưu phiên này vào file Revit." : string.Empty);
		}
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
			{
				uxbeaW8ZIfG = JMhegNiUiZd();
			}), (DispatcherPriority)2, Array.Empty<object>());
		};
	}

	private static string D0geg9QWMZ6(SteelStairDesign steelStairDesign_1)
	{
		if (steelStairDesign_1 != null && steelStairDesign_1.SavedAtUtc.HasValue)
		{
			return " (lưu " + steelStairDesign_1.SavedAtUtc.Value.ToLocalTime().ToString("dd/MM HH:mm", CultureInfo.InvariantCulture) + ")";
		}
		return string.Empty;
	}

	private void HEwegxWLrAp(string string_2)
	{
		if (SessionInfoText != null)
		{
			SessionInfoText.Text = string_2 ?? string.Empty;
		}
	}

	private void h0oegm2rC5K(string string_2)
	{
		if (SessionCombo == null)
		{
			return;
		}
		vKgea1j8Owc = true;
		try
		{
			List<xI8QJRJ9s1cA6ssETWxB> list = peteaSdXbNj.Select((SteelStairDesign d) => new xI8QJRJ9s1cA6ssETWxB
			{
				DesignId = d.DesignId,
				Text = d.Name + PP6egj9ZSel(d) + D0geg9QWMZ6(d)
			}).ToList();
			((ItemsControl)SessionCombo).ItemsSource = list;
			int val = list.FindIndex((xI8QJRJ9s1cA6ssETWxB i) => i.DesignId == (string_2 ?? lhleaUQ2hna));
			((Selector)SessionCombo).SelectedIndex = ((list.Count != 0) ? Math.Max(0, val) : (-1));
		}
		finally
		{
			vKgea1j8Owc = false;
		}
	}

	private static string PP6egj9ZSel(SteelStairDesign steelStairDesign_1)
	{
		if (steelStairDesign_1.Levels != null && steelStairDesign_1.Levels.Count >= 2)
		{
			List<SteelStairLevel> source = steelStairDesign_1.Levels.OrderBy((SteelStairLevel l) => l.ElevationMm).ToList();
			return " · " + source.First().Name + " → " + source.Last().Name;
		}
		return string.Empty;
	}

	private string JMhegNiUiZd()
	{
		try
		{
			return SteelStairSessionSerializer.xwleFYkgF0y(NrneONX17sR());
		}
		catch
		{
			return null;
		}
	}

	private bool CmSegcpFqJA()
	{
		string text = JMhegNiUiZd();
		if (text == null)
		{
			return false;
		}
		return !string.Equals(text, uxbeaW8ZIfG, StringComparison.Ordinal);
	}

	private bool aNvegTO24Ji(string string_2)
	{
		if (!CmSegcpFqJA())
		{
			return true;
		}
		return MessageBox.Show("Phiên hiện tại có thay đổi chưa lưu vào dự án.\n\nVẫn " + string_2 + " và bỏ các thay đổi này?", "Phiên làm việc", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
	}

	private void pqLeg35qojG(object sender, RoutedEventArgs e)
	{
		i9fegv5cSDN(bool_15: false);
	}

	private void ETjegZHl9ka(object sender, RoutedEventArgs e)
	{
		string Q9GJxCJlBh0 = (((Selector)SessionCombo)?.SelectedItem as xI8QJRJ9s1cA6ssETWxB)?.DesignId;
		SteelStairDesign steelStairDesign = peteaSdXbNj.FirstOrDefault((SteelStairDesign d) => d.DesignId == Q9GJxCJlBh0);
		if (steelStairDesign != null)
		{
			if (aNvegTO24Ji("mở phiên khác"))
			{
				VDFegweSm1q(SteelStairSessionSerializer.ERweFF476lg(steelStairDesign));
				uxbeaW8ZIfG = JMhegNiUiZd();
				HEwegxWLrAp("Đã mở phiên " + steelStairDesign.Name + D0geg9QWMZ6(steelStairDesign) + ".");
				l8Ceq9skUui("Đã mở phiên " + steelStairDesign.Name + ".", StatusLevel.Success);
			}
		}
		else
		{
			l8Ceq9skUui("Chọn một phiên đã lưu trong danh sách.", StatusLevel.Warning);
		}
	}

	private void IdcegPgS5DB(object sender, RoutedEventArgs e)
	{
		if (aNvegTO24Ji("tạo phiên mới"))
		{
			lhleaUQ2hna = Guid.NewGuid().ToString("N");
			GG5eaJOiaxn.Clear();
			B7VeayA78BW.Clear();
			pmxeaLZ53Zi = false;
			if (PlacementText != null)
			{
				PlacementText.Text = "Chưa chọn điểm đặt trong Revit.";
				PlacementText.Foreground = fspeOAWGI3k("WarningBrush", Brushes.DarkOrange);
			}
			DesignNameBox.Text = "Cầu thang thép mới";
			uxbeaW8ZIfG = null;
			h0oegm2rC5K(null);
			if (SessionCombo != null)
			{
				((Selector)SessionCombo).SelectedIndex = -1;
			}
			XBneOT0eoEd();
			HEwegxWLrAp("Phiên mới (chưa lưu) - giữ thông số hiện tại làm điểm bắt đầu, đã xóa chỉnh sửa bản vẽ và điểm đặt.");
		}
	}

	private void FN3egR9pGYa(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelStairDesign steelStairDesign = NrneONX17sR();
			steelStairDesign.ViewEdits = StairAnnotationEditHelper.mJPe7jHqJac(GG5eaJOiaxn);
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = "Xuất phiên cầu thang thép",
				Filter = "Phiên cầu thang thép (*.json)|*.json",
				FileName = nkZegbAi8G3(steelStairDesign.Name) + ".htstair.json",
				AddExtension = true,
				DefaultExt = ".json"
			};
			if (saveFileDialog.ShowDialog(this) == true)
			{
				steelStairDesign.SavedAtUtc = DateTime.UtcNow;
				SteelStairSessionSerializer.WhSeFdijMXY(saveFileDialog.FileName, steelStairDesign);
				l8Ceq9skUui("Đã xuất phiên ra " + saveFileDialog.FileName, StatusLevel.Success);
			}
		}
		catch (Exception ex)
		{
			l8Ceq9skUui("Không xuất được phiên: " + ex.Message, StatusLevel.Warning);
			MessageBox.Show(ex.Message, "Xuất phiên", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void NifegJXhVO9(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!aNvegTO24Ji("nhập phiên từ file"))
			{
				return;
			}
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Nhập phiên cầu thang thép",
				Filter = "Phiên cầu thang thép (*.json)|*.json|Tất cả (*.*)|*.*"
			};
			if (openFileDialog.ShowDialog(this) == true)
			{
				SteelStairDesign vMSJxepRjOU = SteelStairSessionSerializer.VWgeFp2Gs1E(openFileDialog.FileName);
				string text = string.Empty;
				if (peteaSdXbNj.Any((SteelStairDesign d) => d.DesignId == vMSJxepRjOU.DesignId))
				{
					vMSJxepRjOU.DesignId = Guid.NewGuid().ToString("N");
					vMSJxepRjOU.Name += " (bản sao)";
					text = " Dự án đã có phiên cùng mã nên nhập thành bản sao.";
				}
				vMSJxepRjOU.Placement = new SteelStairPlacementInfo();
				List<string> list = VDFegweSm1q(vMSJxepRjOU);
				uxbeaW8ZIfG = null;
				h0oegm2rC5K(null);
				HEwegxWLrAp("Đã nhập phiên từ " + System.IO.Path.GetFileName(openFileDialog.FileName) + " (chưa lưu vào dự án)." + text + ((list.Count > 0) ? (" Lưu ý: " + string.Join(" ", list)) : string.Empty));
				l8Ceq9skUui("Đã nhập phiên " + vMSJxepRjOU.Name + ". Chọn lại điểm đặt trước khi tạo mô hình.", StatusLevel.Success);
			}
		}
		catch (Exception ex)
		{
			l8Ceq9skUui("Không nhập được phiên: " + ex.Message, StatusLevel.Warning);
			MessageBox.Show(ex.Message, "Nhập phiên", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void zx5egDiMDtT(object sender, SelectionChangedEventArgs e)
	{
		if (!vKgea1j8Owc)
		{
			string text = (((Selector)SessionCombo)?.SelectedItem as xI8QJRJ9s1cA6ssETWxB)?.DesignId;
			if (text != null && text != lhleaUQ2hna)
			{
				HEwegxWLrAp("Bấm \"Mở\" để nạp phiên đã chọn.");
			}
		}
	}

	private static string nkZegbAi8G3(string string_2)
	{
		string text = (string.IsNullOrWhiteSpace(string_2) ? "CauThangThep" : string_2.Trim());
		char[] invalidFileNameChars = System.IO.Path.GetInvalidFileNameChars();
		foreach (char oldChar in invalidFileNameChars)
		{
			text = text.Replace(oldChar, '_');
		}
		return text;
	}

	private bool i9fegv5cSDN(bool bool_15)
	{
		SteelStairDesign object_;
		try
		{
			object_ = NrneONX17sR();
		}
		catch (Exception ex)
		{
			l8Ceq9skUui("Chưa lưu được phiên: " + ex.Message, StatusLevel.Warning);
			MessageBox.Show("Chưa lưu được phiên vì thông số chưa hợp lệ:\n" + ex.Message, "Phiên làm việc", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		object_ = SteelStairSessionSerializer.ERweFF476lg(object_);
		object_.SavedAtUtc = DateTime.UtcNow;
		zC5easT16F3.Mode = SteelStairHandlerMode.SaveSession;
		zC5easT16F3.Design = object_;
		oiEea5eMTpb = bool_15;
		l8Ceq9skUui("Đang lưu phiên vào dự án Revit...", StatusLevel.Info);
		if (XCCeaH9lH8C.Raise() != ExternalEventRequest.Accepted)
		{
			oiEea5eMTpb = false;
			l8Ceq9skUui("Revit đang bận, chưa lưu được phiên. Thử lại sau.", StatusLevel.Warning);
			return false;
		}
		return true;
	}

	private void vhhegB4VmIC(bool bool_15, string string_2, SteelStairDesign steelStairDesign_1)
	{
		l8Ceq9skUui(string_2, bool_15 ? StatusLevel.Success : StatusLevel.Error);
		if (!bool_15)
		{
			oiEea5eMTpb = false;
			MessageBox.Show(string_2, "Phiên làm việc", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		zN1egG9aHSB(steelStairDesign_1);
		uxbeaW8ZIfG = SteelStairSessionSerializer.xwleFYkgF0y(steelStairDesign_1);
		HEwegxWLrAp("Đã lưu vào dự án" + D0geg9QWMZ6(steelStairDesign_1) + ".");
		if (oiEea5eMTpb)
		{
			oiEea5eMTpb = false;
			A8xeauprFhQ = true;
			Close();
		}
	}

	private void zN1egG9aHSB(SteelStairDesign steelStairDesign_1)
	{
		if (steelStairDesign_1 != null)
		{
			peteaSdXbNj.RemoveAll((SteelStairDesign d) => d.DesignId == steelStairDesign_1.DesignId);
			peteaSdXbNj.Insert(0, SteelStairSessionSerializer.ERweFF476lg(steelStairDesign_1));
			h0oegm2rC5K(steelStairDesign_1.DesignId);
		}
	}

	private void YaWegh4nj4Q(object sender, CancelEventArgs e)
	{
		if (!A8xeauprFhQ && !T2XeaZlKiXL && CmSegcpFqJA())
		{
			switch (MessageBox.Show("Phiên làm việc có thay đổi chưa lưu vào dự án.\n\nLưu trước khi đóng?", "Cầu thang thép", MessageBoxButton.YesNoCancel, MessageBoxImage.Question))
			{
			case MessageBoxResult.Yes:
				e.Cancel = true;
				i9fegv5cSDN(bool_15: true);
				break;
			case MessageBoxResult.Cancel:
				e.Cancel = true;
				break;
			}
		}
	}

	private List<string> VDFegweSm1q(SteelStairDesign steelStairDesign_1)
	{
		List<string> list = new List<string>();
		if (steelStairDesign_1 != null)
		{
			aKSea8Oeirb = true;
			try
			{
				lhleaUQ2hna = ((!string.IsNullOrWhiteSpace(steelStairDesign_1.DesignId)) ? steelStairDesign_1.DesignId : Guid.NewGuid().ToString("N"));
				DesignNameBox.Text = steelStairDesign_1.Name ?? string.Empty;
				S0qeg6tu30H(steelStairDesign_1.Levels, list);
				WidthBox.Text = ngQegQ7iRnn(steelStairDesign_1.StairWidthMm);
				FlightGapBox.Text = ngQegQ7iRnn(steelStairDesign_1.FlightGapMm);
				RunBox.Text = ngQegQ7iRnn(steelStairDesign_1.FlightRunMm);
				LandingBox.Text = ngQegQ7iRnn(steelStairDesign_1.LandingDepthMm);
				RiserBox.Text = ngQegQ7iRnn(steelStairDesign_1.PreferredRiserMm);
				StringerInsetBox.Text = ngQegQ7iRnn(steelStairDesign_1.StringerInsetMm);
				TreadThicknessBox.Text = ngQegQ7iRnn(steelStairDesign_1.TreadPlateThicknessMm);
				LandingThicknessBox.Text = ngQegQ7iRnn(steelStairDesign_1.LandingPlateThicknessMm);
				((System.Windows.Controls.Primitives.ToggleButton)StartLeftCheck).IsChecked = steelStairDesign_1.StartOnLeft;
				((System.Windows.Controls.Primitives.ToggleButton)CreateColumnsCheck).IsChecked = steelStairDesign_1.CreateColumns;
				((System.Windows.Controls.Primitives.ToggleButton)CreatePlatesCheck).IsChecked = steelStairDesign_1.CreateTreadsAndLandings;
				((System.Windows.Controls.Primitives.ToggleButton)CreateRailingCheck).IsChecked = steelStairDesign_1.CreateRailing;
				RailingHeightBox.Text = ngQegQ7iRnn(steelStairDesign_1.RailingHeightMm);
				RailingSpacingBox.Text = ngQegQ7iRnn(steelStairDesign_1.RailingPostSpacingMm);
				RailingSizeBox.Text = ngQegQ7iRnn(steelStairDesign_1.RailingBarSizeMm);
				((System.Windows.Controls.TextBox)RailingPostRotationBox).Text = ngQegQ7iRnn(steelStairDesign_1.RailingPostProfileRotationDeg);
				((System.Windows.Controls.TextBox)HandrailRotationBox).Text = ngQegQ7iRnn(steelStairDesign_1.HandrailProfileRotationDeg);
				((System.Windows.Controls.TextBox)TreadRotationBox).Text = ngQegQ7iRnn(steelStairDesign_1.TreadProfileRotationDeg);
				((System.Windows.Controls.Primitives.ToggleButton)MirrorRailingPostProfileCheck).IsChecked = steelStairDesign_1.MirrorRailingPostProfile;
				((System.Windows.Controls.Primitives.ToggleButton)MirrorHandrailProfileCheck).IsChecked = steelStairDesign_1.MirrorHandrailProfile;
				((System.Windows.Controls.Primitives.ToggleButton)MirrorTreadProfileCheck).IsChecked = steelStairDesign_1.MirrorTreadProfile;
				uUoegXUnqnR(ColumnProfileCombo, steelStairDesign_1.ColumnProfile, "cột", list);
				uUoegXUnqnR(BeamProfileCombo, steelStairDesign_1.LandingBeamProfile, "dầm chiếu nghỉ", list);
				uUoegXUnqnR(StringerProfileCombo, steelStairDesign_1.StringerProfile, "xương thang", list);
				MPYeg0vexvg(RailingPostProfileCombo, steelStairDesign_1.RailingPostProfile);
				MPYeg0vexvg(HandrailProfileCombo, steelStairDesign_1.HandrailProfile);
				MPYeg0vexvg(TreadProfileCombo, steelStairDesign_1.TreadProfile);
				Y3eeaBpPC5X = steelStairDesign_1.Construction ?? new SteelStairConstructionSettings();
				CcUeaGvSOWw = false;
				vO9eq5QWhr3();
				bool flag = Y3eeaBpPC5X.StringerLandingKind == StairStringerLandingKind.Kinked;
				UIElement[] array = new UIElement[3]
				{
					(UIElement)SupportBeamKindCombo,
					(UIElement)StringerTopKindCombo,
					(UIElement)StringerSeatKindCombo
				};
				foreach (UIElement uIElement in array)
				{
					if (uIElement != null)
					{
						uIElement.IsEnabled = !flag;
					}
				}
				g7SeaReAhq5 = steelStairDesign_1.Drawing ?? new SteelStairDrawingSettings();
				GG5eaJOiaxn.Clear();
				if (steelStairDesign_1.ViewEdits != null)
				{
					GG5eaJOiaxn.AddRange(StairAnnotationEditHelper.mJPe7jHqJac(steelStairDesign_1.ViewEdits));
				}
				B7VeayA78BW.Clear();
				SteelStairPlacementInfo steelStairPlacementInfo = steelStairDesign_1.Placement ?? new SteelStairPlacementInfo();
				pmxeaLZ53Zi = steelStairPlacementInfo.HasPlacement;
				xFGeaCRM3pa = steelStairPlacementInfo.OriginXInternal;
				R8xeaiB4DSe = steelStairPlacementInfo.OriginYInternal;
				c17eae0n9PN = steelStairPlacementInfo.RotationRad;
				if (PlacementText != null)
				{
					PlacementText.Text = ((!pmxeaLZ53Zi) ? "Chưa chọn điểm đặt trong Revit." : $"Điểm đặt theo phiên đã lưu. Góc hướng: {c17eae0n9PN * 180.0 / Math.PI:N1}°");
					PlacementText.Foreground = ((!pmxeaLZ53Zi) ? fspeOAWGI3k("WarningBrush", Brushes.DarkOrange) : fspeOAWGI3k("SuccessBrush", Brushes.SeaGreen));
				}
			}
			finally
			{
				aKSea8Oeirb = false;
			}
			if (IsLoaded)
			{
				XBneOT0eoEd();
			}
			if (list.Count > 0)
			{
				l8Ceq9skUui("Mở phiên - lưu ý: " + string.Join(" ", list), StatusLevel.Warning);
			}
			return list;
		}
		return list;
	}

	private static string ngQegQ7iRnn(double double_7)
	{
		return double_7.ToString("0.###", CultureInfo.InvariantCulture);
	}

	private void S0qeg6tu30H(List<SteelStairLevel> list_4, List<string> list_5)
	{
		if (list_4 != null && list_4.Count >= 2 && UuYeanYTEJV.Count >= 2)
		{
			List<SteelStairLevel> source = list_4.OrderBy((SteelStairLevel l) => l.ElevationMm).ToList();
			SteelStairLevel steelStairLevel = w12egrVd5q8(source.First());
			SteelStairLevel steelStairLevel2 = w12egrVd5q8(source.Last());
			if (steelStairLevel == null || steelStairLevel2 == null)
			{
				list_5.Add("Không tìm thấy Level " + ((steelStairLevel != null) ? source.Last().Name : source.First().Name) + " trong dự án.");
				return;
			}
			((Selector)BaseLevelCombo).SelectedItem = steelStairLevel;
			((Selector)TopLevelCombo).SelectedItem = steelStairLevel2;
		}
	}

	private SteelStairLevel w12egrVd5q8(SteelStairLevel steelStairLevel_0)
	{
		return UuYeanYTEJV.FirstOrDefault((SteelStairLevel l) => !string.IsNullOrEmpty(steelStairLevel_0.UniqueId) && l.UniqueId == steelStairLevel_0.UniqueId) ?? UuYeanYTEJV.FirstOrDefault((SteelStairLevel l) => string.Equals(l.Name, steelStairLevel_0.Name, StringComparison.OrdinalIgnoreCase)) ?? UuYeanYTEJV.FirstOrDefault((SteelStairLevel l) => Math.Abs(l.ElevationMm - steelStairLevel_0.ElevationMm) < 1.0);
	}

	private static void uUoegXUnqnR(object object_4, SteelStairProfileReference steelStairProfileReference_0, object object_5, List<string> list_4)
	{
		if (object_4 == null || steelStairProfileReference_0 == null || !steelStairProfileReference_0.IsValid)
		{
			return;
		}
		IEnumerable<jt3NtOJMW4DjnVVdhJVc> obj = ((ItemsControl)object_4).ItemsSource as IEnumerable<jt3NtOJMW4DjnVVdhJVc>;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.ToList();
			if (obj2 != null)
			{
				goto IL_003c;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<jt3NtOJMW4DjnVVdhJVc>();
		goto IL_003c;
		IL_003c:
		List<jt3NtOJMW4DjnVVdhJVc> list = (List<jt3NtOJMW4DjnVVdhJVc>)obj2;
		int num = list.FindIndex((jt3NtOJMW4DjnVVdhJVc c) => !string.IsNullOrEmpty(steelStairProfileReference_0.UniqueId) && string.Equals(c.Reference?.UniqueId, steelStairProfileReference_0.UniqueId, StringComparison.Ordinal));
		if (num < 0)
		{
			num = list.FindIndex((jt3NtOJMW4DjnVVdhJVc c) => c.Reference != null && string.Equals(c.Reference.FamilyName, steelStairProfileReference_0.FamilyName, StringComparison.OrdinalIgnoreCase) && string.Equals(c.Reference.TypeName, steelStairProfileReference_0.TypeName, StringComparison.OrdinalIgnoreCase));
		}
		if (num < 0)
		{
			num = list.FindIndex((jt3NtOJMW4DjnVVdhJVc c) => c.Reference != null && !string.IsNullOrEmpty(steelStairProfileReference_0.TypeName) && string.Equals(c.Reference.TypeName, steelStairProfileReference_0.TypeName, StringComparison.OrdinalIgnoreCase));
		}
		if (num < 0)
		{
			list_4.Add("Không có tiết diện " + (string)object_5 + " \"" + steelStairProfileReference_0?.ToString() + "\" trong dự án - giữ lựa chọn hiện tại.");
		}
		else
		{
			((Selector)object_4).SelectedIndex = num;
		}
	}

	private static void MPYeg0vexvg(object object_4, ProfileDefinition profileDefinition_0)
	{
		if (object_4 == null)
		{
			return;
		}
		IEnumerable<E356hjJ9LEFKnIhNEf1V> obj = ((ItemsControl)object_4).ItemsSource as IEnumerable<E356hjJ9LEFKnIhNEf1V>;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.ToList();
			if (obj2 != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = new List<E356hjJ9LEFKnIhNEf1V>();
		goto IL_0026;
		IL_0026:
		List<E356hjJ9LEFKnIhNEf1V> list = (List<E356hjJ9LEFKnIhNEf1V>)obj2;
		if (profileDefinition_0 != null)
		{
			int num = list.FindIndex((E356hjJ9LEFKnIhNEf1V i) => i.Definition != null && string.Equals(i.Definition.Name, profileDefinition_0.Name, StringComparison.Ordinal));
			if (num < 0)
			{
				list.Add(new E356hjJ9LEFKnIhNEf1V
				{
					DisplayName = profileDefinition_0.Name + "  [phiên đã lưu]",
					Definition = profileDefinition_0
				});
				((ItemsControl)object_4).ItemsSource = list;
				num = list.Count - 1;
			}
			((Selector)object_4).SelectedIndex = num;
		}
		else
		{
			((Selector)object_4).SelectedIndex = ((list.Count <= 0) ? (-1) : 0);
		}
	}

	private void C3ueg2PPjxQ()
	{
		List<E356hjJ9LEFKnIhNEf1V> list = new List<E356hjJ9LEFKnIhNEf1V>
		{
			new E356hjJ9LEFKnIhNEf1V
			{
				DisplayName = "Mặc định",
				Definition = null
			}
		};
		foreach (ProfileDefinition item in new CustomProfileRepository().o6jezY95HSp())
		{
			sOVegfBXdJn(item);
			if (item.CurveLoops != null && item.CurveLoops.Count != 0)
			{
				list.Add(new E356hjJ9LEFKnIhNEf1V
				{
					DisplayName = item.Name + "  [" + item.Category + "]",
					Definition = item
				});
			}
		}
		((ItemsControl)RailingPostProfileCombo).ItemsSource = list.ToList();
		((ItemsControl)HandrailProfileCombo).ItemsSource = list.ToList();
		((ItemsControl)TreadProfileCombo).ItemsSource = list.ToList();
		((Selector)RailingPostProfileCombo).SelectedIndex = 0;
		((Selector)HandrailProfileCombo).SelectedIndex = 0;
		((Selector)TreadProfileCombo).SelectedIndex = 0;
	}

	private static void sOVegfBXdJn(ProfileDefinition profileDefinition_0)
	{
		if (profileDefinition_0 == null || (profileDefinition_0.CurveLoops != null && profileDefinition_0.CurveLoops.Count > 0) || !ProfileFamilyCreator.DGClVeCsA0G(profileDefinition_0.Category))
		{
			return;
		}
		try
		{
			IList<Curve> ilist_ = ProfileFamilyCreator.E7GlVVZETFb(profileDefinition_0);
			profileDefinition_0.CurveLoops = ProfileCurveLoopHelper.nUAlVzYnmSP(ilist_, out var _);
		}
		catch
		{
			profileDefinition_0.CurveLoops = new List<ProfileCurveLoopDefinition>();
		}
	}

	private static ProfileDefinition YVaegIcwuR9(Selector selector_0)
	{
		return (selector_0?.SelectedItem as E356hjJ9LEFKnIhNEf1V)?.Definition;
	}

	private void lPxegyceJLV(object sender, RoutedEventArgs e)
	{
		dNqeg8qqBrZ(SteelStairDetailProfileTarget.RailingPost);
	}

	private void nWFegSa55Kn(object sender, RoutedEventArgs e)
	{
		dNqeg8qqBrZ(SteelStairDetailProfileTarget.Handrail);
	}

	private void ekWegWbnu5I(object sender, RoutedEventArgs e)
	{
		dNqeg8qqBrZ(SteelStairDetailProfileTarget.Tread);
	}

	private void dNqeg8qqBrZ(SteelStairDetailProfileTarget steelStairDetailProfileTarget_0)
	{
		zC5easT16F3.Mode = SteelStairHandlerMode.PickDetailProfile;
		zC5easT16F3.DetailProfileTarget = steelStairDetailProfileTarget_0;
		l8Ceq9skUui("Quét các Detail Line tạo thành đường bao kín trong View Revit.", StatusLevel.Info);
		KuleOz6B6Xl();
	}

	private void eNeeg5U6C3c(SteelStairDetailProfileTarget steelStairDetailProfileTarget_0, DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0)
	{
		object obj;
		if (a8AYOMlVERNDKH3YYci3_0 == null || !a8AYOMlVERNDKH3YYci3_0.IsValid || a8AYOMlVERNDKH3YYci3_0.Definition == null)
		{
			if (a8AYOMlVERNDKH3YYci3_0 != null)
			{
				obj = a8AYOMlVERNDKH3YYci3_0.ErrorMessage;
				if (obj != null)
				{
					goto IL_001c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Không nhận được profile từ Detail Line.";
			goto IL_001c;
		}
		ProfileDefinition definition = a8AYOMlVERNDKH3YYci3_0.Definition;
		definition.Name = steelStairDetailProfileTarget_0.ToString() + "_" + DateTime.Now.ToString("HHmmss");
		object obj2;
		if (steelStairDetailProfileTarget_0 != SteelStairDetailProfileTarget.RailingPost)
		{
			obj2 = ((steelStairDetailProfileTarget_0 != SteelStairDetailProfileTarget.Handrail) ? TreadProfileCombo : HandrailProfileCombo);
		}
		else
		{
			obj2 = RailingPostProfileCombo;
		}
		IEnumerable<E356hjJ9LEFKnIhNEf1V> obj3 = ((ItemsControl)obj2).ItemsSource as IEnumerable<E356hjJ9LEFKnIhNEf1V>;
		object obj4;
		if (obj3 != null)
		{
			obj4 = obj3.ToList();
			if (obj4 != null)
			{
				goto IL_00c9;
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = new List<E356hjJ9LEFKnIhNEf1V>();
		goto IL_00c9;
		IL_001c:
		string text = (string)obj;
		FabricationProfileStatusText.Text = text;
		l8Ceq9skUui(text, StatusLevel.Warning);
		return;
		IL_00c9:
		List<E356hjJ9LEFKnIhNEf1V> list = (List<E356hjJ9LEFKnIhNEf1V>)obj4;
		list.Add(new E356hjJ9LEFKnIhNEf1V
		{
			DisplayName = definition.Name + "  [Detail Line]",
			Definition = definition
		});
		((ItemsControl)obj2).ItemsSource = list;
		((Selector)obj2).SelectedIndex = list.Count - 1;
		FabricationProfileStatusText.Text = $"Đã nhận {definition.Name}: {definition.Width:N1} × {definition.Height:N1} mm.";
		l8Ceq9skUui("Đã nhận profile Detail Line và cập nhật preview.", StatusLevel.Success);
		XBneOT0eoEd();
	}

	private void vBneguZ97Nm(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded)
		{
			XBneOT0eoEd();
		}
	}


	[CompilerGenerated]
	private void KI0eg12KxOG(SteelStairStairSketchData steelStairStairSketchData_0, string string_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WxkeqVb5A2P();
			PageOU9EyRh(steelStairStairSketchData_0, string_2);
		}));
	}

	[CompilerGenerated]
	private void dwUeg7kkYWO(StairPlacementResult stairPlacementResult_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WxkeqVb5A2P();
			TNNeOdSyRiV(stairPlacementResult_0);
		}));
	}

	[CompilerGenerated]
	private void N8megOmKhGB(bool bool_15, StairGenerationResult stairGenerationResult_0, string string_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			OuveOpVH71m(bool_15, stairGenerationResult_0, string_2);
		}));
	}

	[CompilerGenerated]
	private void elcegqnobI8(bool bool_15, StairProfileTypeResult stairProfileTypeResult_0, string string_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			wbmeqbEFbRH(bool_15, stairProfileTypeResult_0, string_2);
		}));
	}

	[CompilerGenerated]
	private void mDYeggTtJ2f(SteelStairDetailProfileTarget steelStairDetailProfileTarget_0, DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			WxkeqVb5A2P();
			eNeeg5U6C3c(steelStairDetailProfileTarget_0, a8AYOMlVERNDKH3YYci3_0);
		}));
	}

	[CompilerGenerated]
	private void vMyegapkqTG(object sender, RoutedEventArgs e)
	{
		XBneOT0eoEd();
	}

	[CompilerGenerated]
	internal static string Vcpegot2HT5(double double_7)
	{
		return double_7.ToString("0.##", CultureInfo.InvariantCulture);
	}

	[CompilerGenerated]
	private void CBpegkX6Jti(bool bool_15, string string_2)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			aUReqfmbxN0(bool_15, string_2);
		}));
	}

	[CompilerGenerated]
	private void Ph0egAAEesc(object? sender, EventArgs e)
	{
		hrwea0U2OYh.Stop();
		ktFeqpTWUeM();
	}

	[CompilerGenerated]
	private void TcfegFwu6Z5(object sender, SelectionChangedEventArgs e)
	{
		j5uegsstBLC();
	}

	[CompilerGenerated]
	private void RGqegYMIqXh(object sender, SelectionChangedEventArgs e)
	{
		gOJegHCMcUl();
	}

	[CompilerGenerated]
	private StairViewEdit yocegdWpx8T(string string_2)
	{
		return GG5eaJOiaxn.FirstOrDefault((StairViewEdit item) => string.Equals(item.ViewKey, string_2, StringComparison.Ordinal));
	}

	[CompilerGenerated]
	private IEnumerable<string> eaRegpHCpvE(StairViewKind stairViewKind_0)
	{
		StairDrawingSet wN2ear8OHFa = WN2ear8OHFa;
		object obj;
		if (wN2ear8OHFa != null)
		{
			obj = (from v in wN2ear8OHFa.Views
				where v.Kind == stairViewKind_0
				select v.Key).ToList();
			if (obj != null)
			{
				goto IL_0066;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<string>();
		goto IL_0066;
		IL_0066:
		return (IEnumerable<string>)obj;
	}

	[CompilerGenerated]
	private void Bm8egtXqDTY(object? sender, EventArgs e)
	{
		Yo0eqoH2oRP();
	}

	[CompilerGenerated]
	private void AIyegzVHqaj(object? sender, EventArgs e)
	{
		JuQeqktk0r6();
	}

	internal static bool nkRCpFQZ42ue3XKFRSs3()
	{
		return RyJBGHQZEVW8Tgr75hJ0 == null;
	}
}
