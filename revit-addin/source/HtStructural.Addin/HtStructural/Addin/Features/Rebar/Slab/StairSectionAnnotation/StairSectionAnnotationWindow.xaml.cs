using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class StairSectionAnnotationWindow : BaseWindow, IComponentConnector
{
	private readonly Document zMaiAe5SocK;

	private readonly Element phAiAlP9Z2K;

	private readonly ViewSection UcDiAMwqtid;

	private readonly StairSectionAnnotator yiFiA9E8fOK;

	private StairAnnotScene M1LiAxB2TxI;

	private double YKoiAm9Zwuj = 1.0;

	private Point pK3iAjiPCAL = new Point(0.0, 0.0);

	private bool q2tiANueGLa;

	private Point cyDiAcOdF6u;

	private bool j47iATMb47l;

	[CompilerGenerated]
	private StairSectionAnnotationSettings RVoiA3WY05E;

	private static readonly object CaeiAZ7kM2O;

	private static readonly object cwjiAPbGaQA;

	private static readonly object NxBiARdAheo;

	private static readonly object WXbiAJY46V5;

	private static readonly object SVpiADVChP1;

	private static readonly object zPXiAbH1e6x;

	private static readonly SolidColorBrush fJSiAvBIiNn;

	private static readonly object zj9iABRyaE0;

	private static readonly object wqDiAGHRRRY;

	private static readonly object BfjiAh8ePie;

	private static readonly object XQ9iAws3ZqQ;

	private static readonly object WFviAQ9AOac;

	private static readonly object X4giA6aJjVR;

	private static readonly SolidColorBrush bo3iArhIptb;

	private static readonly object FZgiAXTF23e;

	private static readonly object GJDiA0q0PpD;

	private static readonly object J1FiA2oGhrf;

	private readonly Dictionary<string, StairTagOverride> U6PiAf0QBS1 = new Dictionary<string, StairTagOverride>(StringComparer.OrdinalIgnoreCase);

	private StairAnnotTag VEciAI9aKSo;

	private StairAnnotTag YAxiAygGoif;

	private Point bQ5iASvyeRK;

	private Point PAXiAWpdLLm;

	private Point ciPiA87gko1;

	private Rect N9aiA5UIOtp;

	private bool nNsiAu6cWVn;

	private bool FaSiA1eRwa5;

	private bool bytiA7piCJq;

	private static object GfMNZAQC2lwGKEHNFQG9;

	internal StairSectionAnnotationSettings Settings
	{
		[CompilerGenerated]
		get
		{
			return RVoiA3WY05E;
		}
		[CompilerGenerated]
		private set
		{
			RVoiA3WY05E = value;
		}
	}

	public StairSectionAnnotationWindow(Document document_1, Element element_1 = null)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		zMaiAe5SocK = document_1 ?? throw new ArgumentNullException("document");
		phAiAlP9Z2K = element_1;
		UcDiAMwqtid = document_1.ActiveView as ViewSection;
		yiFiA9E8fOK = new StairSectionAnnotator(zMaiAe5SocK);
		InitializeComponent();
		YanikIu0KyP();
		PnUikysAZL8();
		tqtikfPJRlP();
		j47iATMb47l = true;
	}

	private void tqtikfPJRlP()
	{
		if (phAiAlP9Z2K == null)
		{
			return;
		}
		string name = phAiAlP9Z2K.Name;
		long value = phAiAlP9Z2K.Id.bqynAg4Pog4();
		if (HostInfoTextBlock != null)
		{
			HostInfoTextBlock.Text = $"Đã nhận bản thang: {name} (ID: {value}). Tool tự gom toàn bộ nhóm thép HT_Stair_* / HT_Stair3D_* có cùng HostId để dim và ghi chú.";
		}
		double num = 0.0;
		double num2 = 0.0;
		if (phAiAlP9Z2K is FamilyInstance { Symbol: not null } familyInstance)
		{
			if (StairDesignDataSerializer.jQEc40UXqlH(familyInstance.Symbol, out var vhuFOwTVNoCaN7jEGYxK_, out var _) && vhuFOwTVNoCaN7jEGYxK_ != null)
			{
				if (!(vhuFOwTVNoCaN7jEGYxK_.TreadMm <= 0.0))
				{
					num = vhuFOwTVNoCaN7jEGYxK_.TreadMm;
				}
				if (vhuFOwTVNoCaN7jEGYxK_.PreferredRiserMm > 0.0)
				{
					num2 = vhuFOwTVNoCaN7jEGYxK_.PreferredRiserMm;
				}
			}
			if (!(num > 0.0))
			{
				Parameter parameter = familyInstance.Symbol.LookupParameter("HT_Tread_Depth") ?? familyInstance.LookupParameter("HT_Tread_Depth");
				if (parameter != null && parameter.HasValue)
				{
					num = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				}
			}
			if (num2 <= 0.0)
			{
				Parameter parameter2 = familyInstance.Symbol.LookupParameter("HT_Riser_Height") ?? familyInstance.LookupParameter("HT_Riser_Height");
				if (parameter2 != null && parameter2.HasValue)
				{
					num2 = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
				}
			}
		}
		if (!(num <= 0.0) && TreadBox != null && (string.IsNullOrWhiteSpace(((TextBox)TreadBox).Text) || ((TextBox)TreadBox).Text == "250"))
		{
			((TextBox)TreadBox).Text = num.ToString("0.##", CultureInfo.InvariantCulture);
		}
		if (!(num2 <= 0.0) && RiserBox != null && (string.IsNullOrWhiteSpace(((TextBox)RiserBox).Text) || ((TextBox)RiserBox).Text == "175"))
		{
			((TextBox)RiserBox).Text = num2.ToString("0.##", CultureInfo.InvariantCulture);
		}
	}

	private void YanikIu0KyP()
	{
		((ItemsControl)DimensionTypeCombo).ItemsSource = (from DimensionType type in new FilteredElementCollector(zMaiAe5SocK).OfClass(typeof(DimensionType))
			where type.StyleType == DimensionStyleType.Linear
			select type).OrderBy((DimensionType type) => type.Name, StringComparer.CurrentCultureIgnoreCase).Select(t51ikWNVgTE).ToList();
		((ItemsControl)SpotTypeCombo).ItemsSource = new FilteredElementCollector(zMaiAe5SocK).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().OrderBy((SpotDimensionType type) => type.Name, StringComparer.CurrentCultureIgnoreCase)
			.Select(t51ikWNVgTE)
			.ToList();
		((ItemsControl)RebarTagTypeCombo).ItemsSource = (from type in new FilteredElementCollector(zMaiAe5SocK).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
				.OrderBy((FamilySymbol type) => type.FamilyName, StringComparer.CurrentCultureIgnoreCase)
				.ThenBy((FamilySymbol type) => type.Name, StringComparer.CurrentCultureIgnoreCase)
			select new StairAnnotTypeItem
			{
				Id = type.Id,
				Name = type.FamilyName + ": " + type.Name
			}).ToList();
		((ItemsControl)TextNoteTypeCombo).ItemsSource = new FilteredElementCollector(zMaiAe5SocK).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().OrderBy((TextNoteType type) => type.Name, StringComparer.CurrentCultureIgnoreCase)
			.Select(t51ikWNVgTE)
			.ToList();
	}

	private void PnUikysAZL8()
	{
		StairSectionAnnotationSettings stairSectionAnnotationSettings = StairSectionAnnotationSettings.Load();
		zwcikSTmxsK(DimensionTypeCombo, stairSectionAnnotationSettings.DimensionTypeName);
		zwcikSTmxsK(SpotTypeCombo, stairSectionAnnotationSettings.SpotElevationTypeName);
		zwcikSTmxsK(RebarTagTypeCombo, stairSectionAnnotationSettings.RebarTagTypeName);
		zwcikSTmxsK(TextNoteTypeCombo, stairSectionAnnotationSettings.TextNoteTypeName);
		if (!(stairSectionAnnotationSettings.DimensionOffsetPaperMm <= 0.0))
		{
			((TextBox)DimensionOffsetBox).Text = stairSectionAnnotationSettings.DimensionOffsetPaperMm.ToString("0.##", CultureInfo.InvariantCulture);
		}
		if (!(stairSectionAnnotationSettings.TagOffsetPaperMm <= 0.0))
		{
			((TextBox)TagOffsetBox).Text = stairSectionAnnotationSettings.TagOffsetPaperMm.ToString("0.##", CultureInfo.InvariantCulture);
		}
		if (!(stairSectionAnnotationSettings.TreadMm <= 0.0))
		{
			((TextBox)TreadBox).Text = stairSectionAnnotationSettings.TreadMm.ToString("0.##", CultureInfo.InvariantCulture);
		}
		if (stairSectionAnnotationSettings.RiserMm > 0.0)
		{
			((TextBox)RiserBox).Text = stairSectionAnnotationSettings.RiserMm.ToString("0.##", CultureInfo.InvariantCulture);
		}
		((ToggleButton)OverallDimensionsCheckBox).IsChecked = stairSectionAnnotationSettings.AddOverallDimensions;
		((ToggleButton)StepDimensionsCheckBox).IsChecked = false;
		((ToggleButton)SpotElevationsCheckBox).IsChecked = stairSectionAnnotationSettings.AddSpotElevations;
		((ToggleButton)RebarTagsCheckBox).IsChecked = stairSectionAnnotationSettings.AddRebarTags;
		((ToggleButton)ConstructionNoteCheckBox).IsChecked = stairSectionAnnotationSettings.AddConstructionNote;
		((ToggleButton)ReplaceExistingCheckBox).IsChecked = stairSectionAnnotationSettings.ReplaceExistingAnnotations;
	}

	private static void zwcikSTmxsK(object object_17, string string_0)
	{
		if (object_17 == null || ((ItemsControl)object_17).Items.Count == 0)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			foreach (StairAnnotTypeItem item in (IEnumerable)((ItemsControl)object_17).Items)
			{
				if (string.Equals(item.Name, string_0, StringComparison.OrdinalIgnoreCase))
				{
					((Selector)object_17).SelectedItem = item;
					return;
				}
			}
		}
		if (((Selector)object_17).SelectedIndex < 0 && ((ItemsControl)object_17).Items.Count > 0)
		{
			((Selector)object_17).SelectedIndex = 0;
		}
	}

	private static StairAnnotTypeItem t51ikWNVgTE(Element element_1)
	{
		return new StairAnnotTypeItem
		{
			Id = element_1.Id,
			Name = element_1.Name
		};
	}

	private StairSectionAnnotationSettings MwPik84DPPq()
	{
		AS6iAivCboq(((TextBox)DimensionOffsetBox)?.Text, out var double_, 10.0);
		AS6iAivCboq(((TextBox)TagOffsetBox)?.Text, out var double_2, 8.0);
		AS6iAivCboq(((TextBox)TreadBox)?.Text, out var double_3, 280.0);
		AS6iAivCboq(((TextBox)RiserBox)?.Text, out var double_4, 171.4);
		StairSectionAnnotationSettings stairSectionAnnotationSettings = new StairSectionAnnotationSettings
		{
			DimensionTypeId = SelectedId((Selector)DimensionTypeCombo)
		};
		StairAnnotTypeItem obj = ((Selector)DimensionTypeCombo)?.SelectedItem as StairAnnotTypeItem;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = obj.Name;
			if (obj2 != null)
			{
				goto IL_00c0;
			}
		}
		obj2 = string.Empty;
		goto IL_00c0;
		IL_00c0:
		stairSectionAnnotationSettings.DimensionTypeName = (string)obj2;
		stairSectionAnnotationSettings.SpotElevationTypeId = SelectedId((Selector)SpotTypeCombo);
		StairAnnotTypeItem obj3 = ((Selector)SpotTypeCombo)?.SelectedItem as StairAnnotTypeItem;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = obj3.Name;
			if (obj4 != null)
			{
				goto IL_00fb;
			}
		}
		obj4 = string.Empty;
		goto IL_00fb;
		IL_00fb:
		stairSectionAnnotationSettings.SpotElevationTypeName = (string)obj4;
		stairSectionAnnotationSettings.RebarTagTypeId = SelectedId((Selector)RebarTagTypeCombo);
		StairAnnotTypeItem obj5 = ((Selector)RebarTagTypeCombo)?.SelectedItem as StairAnnotTypeItem;
		object obj6;
		if (obj5 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = obj5.Name;
			if (obj6 != null)
			{
				goto IL_0133;
			}
		}
		obj6 = string.Empty;
		goto IL_0133;
		IL_0133:
		stairSectionAnnotationSettings.RebarTagTypeName = (string)obj6;
		stairSectionAnnotationSettings.TextNoteTypeId = SelectedId((Selector)TextNoteTypeCombo);
		StairAnnotTypeItem obj7 = ((Selector)TextNoteTypeCombo)?.SelectedItem as StairAnnotTypeItem;
		object obj8;
		if (obj7 != null)
		{
			obj8 = obj7.Name;
			if (obj8 != null)
			{
				goto IL_0171;
			}
		}
		else
		{
			obj8 = null;
		}
		obj8 = string.Empty;
		goto IL_0171;
		IL_0171:
		stairSectionAnnotationSettings.TextNoteTypeName = (string)obj8;
		stairSectionAnnotationSettings.DimensionOffsetPaperMm = double_;
		stairSectionAnnotationSettings.TagOffsetPaperMm = double_2;
		stairSectionAnnotationSettings.TreadMm = double_3;
		stairSectionAnnotationSettings.RiserMm = double_4;
		stairSectionAnnotationSettings.AddOverallDimensions = ((ToggleButton)OverallDimensionsCheckBox)?.IsChecked ?? true;
		stairSectionAnnotationSettings.AddStepDimensions = false;
		stairSectionAnnotationSettings.AddSpotElevations = ((ToggleButton)SpotElevationsCheckBox)?.IsChecked ?? true;
		stairSectionAnnotationSettings.AddRebarTags = ((ToggleButton)RebarTagsCheckBox)?.IsChecked ?? true;
		stairSectionAnnotationSettings.AddConstructionNote = ((ToggleButton)ConstructionNoteCheckBox)?.IsChecked == true;
		stairSectionAnnotationSettings.ReplaceExistingAnnotations = ((ToggleButton)ReplaceExistingCheckBox)?.IsChecked ?? true;
		StairSectionAnnotationSettings stairSectionAnnotationSettings2 = stairSectionAnnotationSettings;
		foreach (KeyValuePair<string, StairTagOverride> item in U6PiAf0QBS1)
		{
			stairSectionAnnotationSettings2.TagOverrides[item.Key] = item.Value;
		}
		return stairSectionAnnotationSettings2;
	}

	private void aYtik5Z3A58(object sender, RoutedEventArgs e)
	{
		if (j47iATMb47l && MainTabControl != null && ((Selector)MainTabControl).SelectedIndex == 1)
		{
			iwyikqW9NRC(bool_6: false);
		}
	}

	private void IKqikuc12Me(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source == MainTabControl && ((Selector)MainTabControl).SelectedIndex == 1)
		{
			OAHikOhEJon();
		}
	}

	private void cppik10uSOK(object sender, RoutedEventArgs e)
	{
		OAHikOhEJon();
	}

	private static SolidColorBrush p3Qik7qkaZf(byte byte_0, byte byte_1, byte byte_2, byte byte_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte_0, byte_1, byte_2, byte_3));
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	private void OAHikOhEJon()
	{
		iwyikqW9NRC(bool_6: true);
	}

	private void iwyikqW9NRC(bool bool_6)
	{
		if (UcDiAMwqtid == null || phAiAlP9Z2K == null)
		{
			return;
		}
		StairSectionAnnotationSettings stairSectionAnnotationSettings_ = MwPik84DPPq();
		Mouse.OverrideCursor = Cursors.Wait;
		try
		{
			M1LiAxB2TxI = yiFiA9E8fOK.zldikmhYjfp(UcDiAMwqtid, phAiAlP9Z2K, stairSectionAnnotationSettings_);
		}
		catch (Exception ex)
		{
			M1LiAxB2TxI = new StairAnnotScene
			{
				Message = "Lỗi xem trước: " + ex.Message
			};
		}
		finally
		{
			Mouse.OverrideCursor = null;
		}
		YAxiAygGoif = null;
		VEciAI9aKSo = null;
		if (!bool_6 && FaSiA1eRwa5)
		{
			giQikoIPcd8();
		}
		else
		{
			jQoikaESuMI();
		}
		V3KikgtAyN5();
	}

	private void V3KikgtAyN5()
	{
		if (PreviewHintText != null)
		{
			string text = ((M1LiAxB2TxI != null && M1LiAxB2TxI.IsLive) ? "Đồng bộ với lệnh · Kéo nhãn tag để đặt lại · Chuột phải vào tag: về vị trí tự động · Cuộn: Zoom · Kéo nền: Pan" : "Cuộn chuột để Zoom, kéo nền để Pan");
			if (U6PiAf0QBS1.Count > 0)
			{
				text = "Đã chỉnh tay " + U6PiAf0QBS1.Count + " tag · " + text;
			}
			if (!string.IsNullOrWhiteSpace(M1LiAxB2TxI?.Message))
			{
				text = M1LiAxB2TxI.Message + "  ·  " + text;
			}
			((TextBlock)PreviewHintText).Text = text;
			((FrameworkElement)PreviewHintText).ToolTip = text;
		}
	}

	private void jQoikaESuMI()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || M1LiAxB2TxI == null)
		{
			return;
		}
		Rect val = M1LiAxB2TxI.Bounds;
		if (!(val.Width > 0.0))
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (actualWidth > 20.0 && !(actualHeight <= 20.0))
		{
			val = M1LiAxB2TxI.Bounds;
			double num = val.Left;
			val = M1LiAxB2TxI.Bounds;
			double num2 = val.Right;
			val = M1LiAxB2TxI.Bounds;
			double num3 = val.Top;
			val = M1LiAxB2TxI.Bounds;
			double num4 = val.Bottom;
			val = M1LiAxB2TxI.CropBounds;
			if (val.Width > 0.0)
			{
				double val2 = num;
				val = M1LiAxB2TxI.CropBounds;
				num = Math.Min(val2, val.Left);
				double val3 = num2;
				val = M1LiAxB2TxI.CropBounds;
				num2 = Math.Max(val3, val.Right);
				double val4 = num3;
				val = M1LiAxB2TxI.CropBounds;
				num3 = Math.Min(val4, val.Top);
				double val5 = num4;
				val = M1LiAxB2TxI.CropBounds;
				num4 = Math.Max(val5, val.Bottom);
			}
			if (!(M1LiAxB2TxI.PaperMm <= 0.0))
			{
				num4 += M1LiAxB2TxI.PaperMm * 10.0;
			}
			double num5 = num2 - num;
			double num6 = num4 - num3;
			if (num5 > 0.0 && num6 > 0.0)
			{
				double val6 = (actualWidth - 60.0) / num5;
				double val7 = (actualHeight - 60.0) / num6;
				YKoiAm9Zwuj = Math.Min(val6, val7);
				double num7 = (num + num2) * 0.5;
				double num8 = (num3 + num4) * 0.5;
				pK3iAjiPCAL = new Point(actualWidth * 0.5 - num7 * YKoiAm9Zwuj, actualHeight * 0.5 + num8 * YKoiAm9Zwuj);
				FaSiA1eRwa5 = true;
				giQikoIPcd8();
			}
		}
	}

	private Point dAmikKTblNA(double double_1, double double_2)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return new Point(double_1 * YKoiAm9Zwuj + pK3iAjiPCAL.X, (0.0 - double_2) * YKoiAm9Zwuj + pK3iAjiPCAL.Y);
	}

	private double d19ikEy57Rn(double double_1, double double_2, double double_3)
	{
		double val = ((M1LiAxB2TxI == null || M1LiAxB2TxI.PaperMm <= 0.0) ? (double_1 * 3.0) : (double_1 * M1LiAxB2TxI.PaperMm * YKoiAm9Zwuj));
		return Math.Max(double_2, Math.Min(double_3, val));
	}

	private Rect Pkwik4bJMRj(Rect rect_1)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Point val = dAmikKTblNA(rect_1.Left, rect_1.Top);
		Point val2 = dAmikKTblNA(rect_1.Right, rect_1.Bottom);
		return new Rect(val, val2);
	}

	private void AddLine(Point a, Point b, Brush brush, double thickness, DoubleCollection dash = null)
	{
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line
		{
			X1 = a.X,
			Y1 = a.Y,
			X2 = b.X,
			Y2 = b.Y,
			Stroke = brush,
			StrokeThickness = thickness,
			IsHitTestVisible = false
		};
		if (dash != null)
		{
			line.StrokeDashArray = dash;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(line);
	}

	private TextBlock AddText(string text, double fontSize, Brush brush, double centerX, double centerY, double rotate = 0.0, FontWeight? weight = null, string anchor = "center")
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		TextBlock textBlock = new TextBlock
		{
			Text = (text ?? string.Empty),
			FontSize = Math.Max(4.0, fontSize),
			Foreground = brush,
			FontWeight = (weight ?? FontWeights.Normal),
			IsHitTestVisible = false
		};
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double width = desiredSize.Width;
		desiredSize = textBlock.DesiredSize;
		double height = desiredSize.Height;
		double length = ((!(anchor == "left")) ? (centerX - width * 0.5) : centerX);
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, centerY - height * 0.5);
		if (Math.Abs(rotate) > 1E-06)
		{
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
			textBlock.RenderTransform = new RotateTransform(rotate);
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(textBlock);
		return textBlock;
	}

	private void giQikoIPcd8()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0895: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0663: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_075e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0763: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || M1LiAxB2TxI == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		double num = d19ikEy57Rn(4.0, 7.0, 40.0);
		DoubleCollection dash = new DoubleCollection { 8.0, 3.0, 2.0, 3.0 };
		foreach (StairAnnotGrid grid in M1LiAxB2TxI.Grids)
		{
			Point a = dAmikKTblNA(grid.U, grid.TopV);
			Point b = dAmikKTblNA(grid.U, grid.BotV);
			AddLine(a, b, (Brush)CaeiAZ7kM2O, 1.0, dash);
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = num * 2.0,
				Height = num * 2.0,
				Fill = (Brush)cwjiAPbGaQA,
				Stroke = (Brush)NxBiARdAheo,
				StrokeThickness = 1.0,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, a.X - num);
			Canvas.SetTop(element, a.Y - num * 2.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element);
			AddText(grid.Name, num * 1.1, (Brush)WXbiAJY46V5, a.X, a.Y - num);
		}
		Rect cropBounds = M1LiAxB2TxI.CropBounds;
		if (!(cropBounds.Width <= 0.0))
		{
			Rect val = Pkwik4bJMRj(M1LiAxB2TxI.CropBounds);
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = val.Width,
				Height = val.Height,
				Stroke = (Brush)SVpiADVChP1,
				StrokeThickness = 1.0,
				StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element2, val.Left);
			Canvas.SetTop(element2, val.Top);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element2);
		}
		Point val2;
		foreach (List<Point> polygon in M1LiAxB2TxI.Polygons)
		{
			if (polygon.Count >= 2)
			{
				val2 = polygon[0];
				double x = val2.X;
				val2 = polygon[0];
				Point a2 = dAmikKTblNA(x, val2.Y);
				val2 = polygon[1];
				double x2 = val2.X;
				val2 = polygon[1];
				AddLine(a2, dAmikKTblNA(x2, val2.Y), (Brush)zPXiAbH1e6x, 1.4);
			}
		}
		foreach (StairAnnotRebarItem rebar in M1LiAxB2TxI.Rebars)
		{
			if (rebar.Points == null || rebar.Points.Count < 2)
			{
				continue;
			}
			Polyline polyline = new Polyline
			{
				Stroke = (Brush)(rebar.IsTop ? fJSiAvBIiNn : zj9iABRyaE0),
				StrokeThickness = 1.6,
				StrokeLineJoin = PenLineJoin.Round,
				IsHitTestVisible = false
			};
			foreach (Point point in rebar.Points)
			{
				Point current4 = point;
				polyline.Points.Add(dAmikKTblNA(current4.X, current4.Y));
			}
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(polyline);
		}
		double num2 = d19ikEy57Rn(0.5, 1.5, 5.0);
		foreach (Point dot in M1LiAxB2TxI.Dots)
		{
			Point current5 = dot;
			Point val3 = dAmikKTblNA(current5.X, current5.Y);
			System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
			{
				Width = num2 * 2.0,
				Height = num2 * 2.0,
				Fill = (Brush)wqDiAGHRRRY,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element3, val3.X - num2);
			Canvas.SetTop(element3, val3.Y - num2);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element3);
		}
		double num3 = d19ikEy57Rn(2.5, 7.0, 60.0);
		double num4 = d19ikEy57Rn(1.2, 3.0, 14.0);
		foreach (StairAnnotDimension B51R475lpY0 in M1LiAxB2TxI.Dimensions)
		{
			if (B51R475lpY0.Coordinates == null || B51R475lpY0.Coordinates.Count < 2)
			{
				continue;
			}
			List<double> list = B51R475lpY0.Coordinates.OrderBy((double result) => result).ToList();
			Func<double, Point> func = (double c) =>
			{
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				return B51R475lpY0.IsHorizontal ? dAmikKTblNA(c, B51R475lpY0.LineCoordinate) : dAmikKTblNA(B51R475lpY0.LineCoordinate, c);
			};
			AddLine(func(list.First()), func(list.Last()), (Brush)BfjiAh8ePie, 1.0);
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				Point val4 = func(list[num5]);
				if (B51R475lpY0.IsHorizontal)
				{
					AddLine(new Point(val4.X, val4.Y - num4 * 1.6), new Point(val4.X, val4.Y + num4), (Brush)BfjiAh8ePie, 0.8);
				}
				else
				{
					AddLine(new Point(val4.X - num4, val4.Y), new Point(val4.X + num4 * 1.6, val4.Y), (Brush)BfjiAh8ePie, 0.8);
				}
				AddLine(new Point(val4.X - num4 * 0.7, val4.Y + num4 * 0.7), new Point(val4.X + num4 * 0.7, val4.Y - num4 * 0.7), (Brush)BfjiAh8ePie, 1.4);
				if (num5 != list.Count - 1)
				{
					string text = Math.Round(UnitUtils.ConvertFromInternalUnits(list[num5 + 1] - list[num5], UnitTypeId.Millimeters)).ToString(CultureInfo.InvariantCulture);
					Point val5 = func((list[num5] + list[num5 + 1]) * 0.5);
					if (B51R475lpY0.IsHorizontal)
					{
						AddText(text, num3, (Brush)XQ9iAws3ZqQ, val5.X, val5.Y - num3 * 0.75);
					}
					else
					{
						AddText(text, num3, (Brush)XQ9iAws3ZqQ, val5.X - num3 * 0.75, val5.Y, -90.0);
					}
				}
			}
		}
		double num6 = d19ikEy57Rn(2.2, 5.0, 24.0);
		foreach (StairAnnotSpotElevation spotElevation in M1LiAxB2TxI.SpotElevations)
		{
			val2 = spotElevation.Point;
			double x3 = val2.X;
			val2 = spotElevation.Point;
			Point a3 = dAmikKTblNA(x3, val2.Y);
			double leaderU = spotElevation.LeaderU;
			val2 = spotElevation.Point;
			Point b2 = dAmikKTblNA(leaderU, val2.Y);
			AddLine(a3, b2, (Brush)X4giA6aJjVR, 0.8);
			Polygon element4 = new Polygon
			{
				Fill = (Brush)WFviAQ9AOac,
				IsHitTestVisible = false,
				Points = new PointCollection
				{
					new Point(b2.X, b2.Y),
					new Point(b2.X - num6 * 0.6, b2.Y - num6),
					new Point(b2.X + num6 * 0.6, b2.Y - num6)
				}
			};
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element4);
			AddText(spotElevation.Text, num3, (Brush)WFviAQ9AOac, b2.X, b2.Y - num6 - num3 * 0.7, 0.0, FontWeights.SemiBold);
		}
		foreach (StairAnnotNote note in M1LiAxB2TxI.Notes)
		{
			Rect val6 = Pkwik4bJMRj(note.Rect);
			AddText(note.Text, Math.Max(6.0, val6.Height * 0.72), (Brush)J1FiA2oGhrf, val6.Left, val6.Top + val6.Height * 0.5, 0.0, null, "left");
		}
		foreach (StairAnnotTag tag in M1LiAxB2TxI.Tags)
		{
			gTRikkhbpEC(tag);
		}
	}

	private void gTRikkhbpEC(StairAnnotTag stairAnnotTag_2)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		Rect val = Pkwik4bJMRj(stairAnnotTag_2.LabelRect);
		Point elbow = stairAnnotTag_2.Elbow;
		double x = elbow.X;
		elbow = stairAnnotTag_2.Elbow;
		Point val2 = dAmikKTblNA(x, elbow.Y);
		if (stairAnnotTag_2 == YAxiAygGoif || stairAnnotTag_2 == VEciAI9aKSo)
		{
			System.Windows.Shapes.Rectangle element = new System.Windows.Shapes.Rectangle
			{
				Width = val.Width + 6.0,
				Height = val.Height + 6.0,
				Fill = (Brush)GJDiA0q0PpD,
				Stroke = (Brush)BfjiAh8ePie,
				StrokeThickness = 1.0,
				RadiusX = 3.0,
				RadiusY = 3.0,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element, val.Left - 3.0);
			Canvas.SetTop(element, val.Top - 3.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element);
		}
		Brush brush = (Brush)(stairAnnotTag_2.IsOverridden ? FZgiAXTF23e : X4giA6aJjVR);
		foreach (Point target in stairAnnotTag_2.Targets)
		{
			Point current = target;
			AddLine(dAmikKTblNA(current.X, current.Y), val2, brush, 1.0);
		}
		double num;
		if (val2.X >= val.Left)
		{
			num = ((!(val2.X <= val.Right)) ? val.Right : val2.X);
		}
		else
		{
			num = val.Left;
		}
		if (!(Math.Abs(num - val2.X) <= 0.5))
		{
			AddLine(val2, new Point(num, val2.Y), brush, 1.0);
		}
		double num2 = Math.Max(6.0, val.Height);
		double num3 = num2 * 0.46;
		double num4 = val.Left + num3 + 1.0;
		double num5 = val.Top + val.Height * 0.5;
		System.Windows.Shapes.Ellipse element2 = new System.Windows.Shapes.Ellipse
		{
			Width = num3 * 2.0,
			Height = num3 * 2.0,
			Stroke = (Brush)((!stairAnnotTag_2.IsOverridden) ? bo3iArhIptb : FZgiAXTF23e),
			StrokeThickness = ((!stairAnnotTag_2.IsOverridden) ? 1.0 : 1.6),
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element2, num4 - num3);
		Canvas.SetTop(element2, num5 - num3);
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element2);
		double fontSize = Math.Max(5.0, num2 * 0.5);
		AddText(stairAnnotTag_2.TagNumber, fontSize, (Brush)WXbiAJY46V5, num4, num5);
		AddText(stairAnnotTag_2.TagSpec, fontSize, (Brush)XQ9iAws3ZqQ, num4 + num3 + 2.0, num5, 0.0, null, "left");
	}

	private StairAnnotTag MSCikAtLkZv(Point point_5)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (M1LiAxB2TxI != null)
		{
			for (int num = M1LiAxB2TxI.Tags.Count - 1; num >= 0; num--)
			{
				StairAnnotTag stairAnnotTag2 = M1LiAxB2TxI.Tags[num];
				Rect val = Pkwik4bJMRj(stairAnnotTag2.LabelRect);
				val.Inflate(4.0, 4.0);
				if (val.Contains(point_5))
				{
					return stairAnnotTag2;
				}
			}
			return null;
		}
		return null;
	}

	private Point ehvikF96Fc0(StairAnnotTag stairAnnotTag_2, double double_1)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Point target = stairAnnotTag_2.Target;
		double num = ciPiA87gko1.X - target.X;
		double num2 = ciPiA87gko1.Y - target.Y;
		if (Math.Abs(num2) >= 1E-09)
		{
			return new Point(target.X + num * (double_1 - target.Y) / num2, double_1);
		}
		return new Point(ciPiA87gko1.X, double_1);
	}

	private void w1fikY4lMHt(object sender, MouseWheelEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? 0.87 : 1.15);
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		double num2 = Math.Max(0.001, Math.Min(5000.0, YKoiAm9Zwuj * num));
		pK3iAjiPCAL.X = position.X - (position.X - pK3iAjiPCAL.X) * (num2 / YKoiAm9Zwuj);
		pK3iAjiPCAL.Y = position.Y - (position.Y - pK3iAjiPCAL.Y) * (num2 / YKoiAm9Zwuj);
		YKoiAm9Zwuj = num2;
		giQikoIPcd8();
	}

	private void yO4ikdG6wDW(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		if (e.ChangedButton != MouseButton.Right)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				StairAnnotTag stairAnnotTag2 = MSCikAtLkZv(position);
				if (stairAnnotTag2 != null)
				{
					VEciAI9aKSo = stairAnnotTag2;
					bQ5iASvyeRK = position;
					PAXiAWpdLLm = stairAnnotTag2.Head;
					ciPiA87gko1 = stairAnnotTag2.Elbow;
					N9aiA5UIOtp = stairAnnotTag2.LabelRect;
					nNsiAu6cWVn = false;
					((UIElement)PreviewCanvas).CaptureMouse();
					giQikoIPcd8();
					return;
				}
			}
			if (e.ChangedButton == MouseButton.Left || e.ChangedButton == MouseButton.Middle)
			{
				q2tiANueGLa = true;
				cyDiAcOdF6u = position;
				((UIElement)PreviewCanvas).CaptureMouse();
			}
		}
		else
		{
			StairAnnotTag stairAnnotTag3 = MSCikAtLkZv(position);
			if (stairAnnotTag3 != null && U6PiAf0QBS1.Remove(stairAnnotTag3.Key))
			{
				iwyikqW9NRC(bool_6: false);
			}
		}
	}

	private void kTkikp5C0Lw(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		if (VEciAI9aKSo != null)
		{
			double num = position.X - bQ5iASvyeRK.X;
			double num2 = position.Y - bQ5iASvyeRK.Y;
			if (!(Math.Abs(num) + Math.Abs(num2) <= 2.0))
			{
				nNsiAu6cWVn = true;
			}
			double num3 = num / YKoiAm9Zwuj;
			double num4 = (0.0 - num2) / YKoiAm9Zwuj;
			VEciAI9aKSo.Head = new Point(PAXiAWpdLLm.X + num3, PAXiAWpdLLm.Y + num4);
			Rect n9aiA5UIOtp = N9aiA5UIOtp;
			n9aiA5UIOtp.Offset(num3, num4);
			VEciAI9aKSo.LabelRect = n9aiA5UIOtp;
			Point head = VEciAI9aKSo.Head;
			double double_ = head.Y + (ciPiA87gko1.Y - PAXiAWpdLLm.Y);
			VEciAI9aKSo.Elbow = ehvikF96Fc0(VEciAI9aKSo, double_);
			VEciAI9aKSo.IsOverridden = true;
			giQikoIPcd8();
		}
		else if (!q2tiANueGLa)
		{
			StairAnnotTag stairAnnotTag2 = MSCikAtLkZv(position);
			if (stairAnnotTag2 != YAxiAygGoif)
			{
				YAxiAygGoif = stairAnnotTag2;
				((FrameworkElement)PreviewCanvas).Cursor = ((stairAnnotTag2 == null) ? null : Cursors.SizeAll);
				giQikoIPcd8();
			}
		}
		else
		{
			ref Point reference = ref pK3iAjiPCAL;
			reference.X += position.X - cyDiAcOdF6u.X;
			ref Point reference2 = ref pK3iAjiPCAL;
			reference2.Y += position.Y - cyDiAcOdF6u.Y;
			cyDiAcOdF6u = position;
			giQikoIPcd8();
		}
	}

	private void QhtiktQgB8X(object sender, MouseButtonEventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (VEciAI9aKSo == null)
		{
			if (q2tiANueGLa)
			{
				q2tiANueGLa = false;
				((UIElement)PreviewCanvas).ReleaseMouseCapture();
			}
			return;
		}
		StairAnnotTag vEciAI9aKSo = VEciAI9aKSo;
		VEciAI9aKSo = null;
		((UIElement)PreviewCanvas).ReleaseMouseCapture();
		if (nNsiAu6cWVn && !string.IsNullOrEmpty(vEciAI9aKSo.Key))
		{
			Dictionary<string, StairTagOverride> u6PiAf0QBS = U6PiAf0QBS1;
			string key = vEciAI9aKSo.Key;
			StairTagOverride stairTagOverride = new StairTagOverride();
			Point val = vEciAI9aKSo.Head;
			stairTagOverride.HeadU = val.X;
			val = vEciAI9aKSo.Head;
			stairTagOverride.HeadV = val.Y;
			val = vEciAI9aKSo.Elbow;
			stairTagOverride.ElbowU = val.X;
			val = vEciAI9aKSo.Elbow;
			stairTagOverride.ElbowV = val.Y;
			val = vEciAI9aKSo.Target;
			stairTagOverride.TargetU = val.X;
			val = vEciAI9aKSo.Target;
			stairTagOverride.TargetV = val.Y;
			u6PiAf0QBS[key] = stairTagOverride;
			iwyikqW9NRC(bool_6: false);
		}
		else
		{
			giQikoIPcd8();
		}
	}

	private void IxKikzjRfDS(object sender, SizeChangedEventArgs e)
	{
		if (j47iATMb47l && MainTabControl != null && ((Selector)MainTabControl).SelectedIndex == 1)
		{
			jQoikaESuMI();
		}
	}

	private void NOpiAVYQlFC(object sender, RoutedEventArgs e)
	{
		jQoikaESuMI();
	}

	private void rWpiAnPWvID(object sender, RoutedEventArgs e)
	{
		if (U6PiAf0QBS1.Count != 0)
		{
			U6PiAf0QBS1.Clear();
			iwyikqW9NRC(bool_6: false);
		}
	}

	private void rpxiAsRuKyR(object sender, RoutedEventArgs e)
	{
		QYXiAU4dg9r(1.25);
	}

	private void w0fiAHgZqxh(object sender, RoutedEventArgs e)
	{
		QYXiAU4dg9r(0.8);
	}

	private void QYXiAU4dg9r(double double_1)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas != null)
		{
			Point val = new Point(((FrameworkElement)PreviewCanvas).ActualWidth * 0.5, ((FrameworkElement)PreviewCanvas).ActualHeight * 0.5);
			double num = YKoiAm9Zwuj * double_1;
			pK3iAjiPCAL.X = val.X - (val.X - pK3iAjiPCAL.X) * (num / YKoiAm9Zwuj);
			pK3iAjiPCAL.Y = val.Y - (val.Y - pK3iAjiPCAL.Y) * (num / YKoiAm9Zwuj);
			YKoiAm9Zwuj = num;
			giQikoIPcd8();
		}
	}

	private void RXZiALCN3aP(object sender, RoutedEventArgs e)
	{
		if (!AS6iAivCboq(((TextBox)DimensionOffsetBox).Text, out var _) || !AS6iAivCboq(((TextBox)TagOffsetBox).Text, out var _) || !AS6iAivCboq(((TextBox)TreadBox).Text, out var _) || !AS6iAivCboq(((TextBox)RiserBox).Text, out var _))
		{
			MessageBox.Show(this, "Các khoảng cách và kích thước bậc phải là số dương.", "HT Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		Settings = MwPik84DPPq();
		Settings.Save();
		DialogResult = true;
		Close();
	}

	private void Vm7iACNEgKH(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private static ElementId SelectedId(Selector comboBox)
	{
		StairAnnotTypeItem obj = comboBox?.SelectedItem as StairAnnotTypeItem;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.Id;
			if (obj2 != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_0026;
		IL_0026:
		return (ElementId)obj2;
	}

	private static bool AS6iAivCboq(string string_0, out double double_1, double double_2 = 0.0)
	{
		if (!double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out double_1) || !(double_1 > 0.0))
		{
			if (!double.TryParse(string_0, NumberStyles.Float, CultureInfo.CurrentCulture, out double_1) || double_1 <= 0.0)
			{
				double_1 = double_2;
				return double_2 > 0.0;
			}
			return true;
		}
		return true;
	}


	static StairSectionAnnotationWindow()
	{
		CaeiAZ7kM2O = p3Qik7qkaZf(byte.MaxValue, 110, 110, 110);
		cwjiAPbGaQA = p3Qik7qkaZf(byte.MaxValue, 35, 38, 44);
		NxBiARdAheo = p3Qik7qkaZf(byte.MaxValue, 208, 208, 208);
		WXbiAJY46V5 = p3Qik7qkaZf(byte.MaxValue, byte.MaxValue, 107, 107);
		SVpiADVChP1 = p3Qik7qkaZf(byte.MaxValue, byte.MaxValue, 136, 0);
		zPXiAbH1e6x = p3Qik7qkaZf(byte.MaxValue, 208, 208, 208);
		fJSiAvBIiNn = p3Qik7qkaZf(byte.MaxValue, byte.MaxValue, 107, 107);
		zj9iABRyaE0 = p3Qik7qkaZf(byte.MaxValue, 0, 210, byte.MaxValue);
		wqDiAGHRRRY = p3Qik7qkaZf(byte.MaxValue, 235, 235, 235);
		BfjiAh8ePie = p3Qik7qkaZf(byte.MaxValue, 74, 159, 229);
		XQ9iAws3ZqQ = p3Qik7qkaZf(byte.MaxValue, 235, 235, 235);
		WFviAQ9AOac = p3Qik7qkaZf(byte.MaxValue, byte.MaxValue, 204, 0);
		X4giA6aJjVR = p3Qik7qkaZf(byte.MaxValue, 190, 190, 190);
		bo3iArhIptb = p3Qik7qkaZf(byte.MaxValue, 220, 220, 220);
		FZgiAXTF23e = p3Qik7qkaZf(byte.MaxValue, byte.MaxValue, 176, 32);
		GJDiA0q0PpD = p3Qik7qkaZf(60, 74, 159, 229);
		J1FiA2oGhrf = p3Qik7qkaZf(byte.MaxValue, 230, 230, 230);
	}

	internal static bool XgIjbSQCfk4KSqLW8QMG()
	{
		return GfMNZAQC2lwGKEHNFQG9 == null;
	}
}
