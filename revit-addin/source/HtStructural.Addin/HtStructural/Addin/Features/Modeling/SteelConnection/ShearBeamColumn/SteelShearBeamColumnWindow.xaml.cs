using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamColumn;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SteelShearBeamColumnWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera bO6nss7CKWR;
	private UIApplication pawnn8xNrIT;

	private SteelShearBeamColumnHandler mZPnn5X0tsR;

	private ExternalEvent r6HnnuPjkBq;

	private object tD8nn1bNRmY;

	private object dBQnn7C8kHm;

	private bool UABnnOhk1Ko;

	private double xO7nnqMGpie = 300.0;

	private double BgLnngs4TcT = 300.0;

	private double sOUnnamTQJP = 15.0;

	private double GOonnKEaRwS = 10.0;

	private double Bn7nnE0C9cy = 300.0;

	private double tvKnn47KquC = 150.0;

	private double gDJnnoV4K6h = 10.0;

	private double GENnnkXVTGR = 6.0;

	private double DBYnnAXJTZb = 45.0;

	private double G8YnnFaoFaJ = 30.0;

	private double l0TnnYhk94h = 1000.0;

	private double uE8nndQKYkc;

	private double xDRnnpJU3rK;

	private Point pO1nnt6yhUH;

	private bool SbynnzEkeCw;

	private bool r5PnsVeJMaT;

	private readonly List<ConnectionPreviewDimension> gZTnsnrmNic = new List<ConnectionPreviewDimension>();

	private bool iqNnsU9NWxg;

	private static object Stb5omhgdsg2PqsCq87A;

	public SteelShearBeamColumnWindow(UIApplication uiapplication_1, SteelShearBeamColumnHandler steelShearBeamColumnHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		InitializeComponent();
		pawnn8xNrIT = uiapplication_1;
		mZPnn5X0tsR = steelShearBeamColumnHandler_1;
		r6HnnuPjkBq = externalEvent_1;
		tD8nn1bNRmY = familyInstance_0;
		dBQnn7C8kHm = familyInstance_1;
		sUunV4bUC1N();
		DoBnVdvSiUT();
		r5PnsVeJMaT = true;
		cknnnBkp5Ly();
	}

	private void sUunV4bUC1N()
	{
		try
		{
			((Selector)ConnectionTypeComboBox).SelectedIndex = 0;
			LocationCurve locationCurve = ((Element)dBQnn7C8kHm).Location as LocationCurve;
			XYZ xYZ = ((locationCurve != null) ? locationCurve.Curve.GetEndPoint(0) : XYZ.Zero);
			XYZ xYZ2 = ((locationCurve != null) ? locationCurve.Curve.GetEndPoint(1) : XYZ.Zero);
			XYZ xYZ3 = UgZnVkYJLnM((Element)tD8nn1bNRmY);
			XYZ xYZ4 = new XYZ(xYZ3.X, xYZ3.Y, (xYZ.Z + xYZ2.Z) / 2.0);
			XYZ xyz_ = ((Instance)tD8nn1bNRmY).GetTransform().BasisZ.Normalize();
			(double, double, double, double, double, XYZ, XYZ, XYZ) tuple = SteelShearBeamColumnService.MPIsMdjExQc(tD8nn1bNRmY, xYZ4, xyz_);
			(xO7nnqMGpie, BgLnngs4TcT, sOUnnamTQJP, GOonnKEaRwS, _, _, _, _) = tuple;
			if (tuple.Item8 != null && tuple.Item8.DistanceTo(XYZ.Zero) > 0.001)
			{
				xYZ4 = tuple.Item8;
			}
			double num = xYZ.DistanceTo(xYZ4);
			double num2 = xYZ2.DistanceTo(xYZ4);
			XYZ xyz_2 = ((num >= num2) ? xYZ2 : xYZ);
			XYZ xyz_3 = ((num >= num2) ? (xYZ - xYZ2).Normalize() : (xYZ2 - xYZ).Normalize());
			(Bn7nnE0C9cy, tvKnn47KquC, gDJnnoV4K6h, GENnnkXVTGR, _, _, _, _) = SteelShearBeamColumnService.ey9sMY4ZhFu(dBQnn7C8kHm, xyz_2, xyz_3);
			PrimaryNameTextBlock.Text = $"Cột chính: {((Element)tD8nn1bNRmY).Name} (ID: {((Element)tD8nn1bNRmY).Id}) [H={Math.Round(xO7nnqMGpie)}x{Math.Round(BgLnngs4TcT)}]";
			SecondaryNameTextBlock.Text = $"Dầm phụ: {((Element)dBQnn7C8kHm).Name} (ID: {((Element)dBQnn7C8kHm).Id}) [H={Math.Round(Bn7nnE0C9cy)}x{Math.Round(tvKnn47KquC)}]";
			bool flag = SteelElementProperties.GetSteelElementProperties((Element)tD8nn1bNRmY) != null;
			bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)dBQnn7C8kHm) != null;
			if (!flag || !flag2)
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			ONWnVAWdmfM();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc tiet dien: ", ex);
		}
	}

	private void GYnnVoKKP1n(object sender, RoutedEventArgs e)
	{
		if (r5PnsVeJMaT)
		{
			cknnnBkp5Ly();
		}
	}

	private static XYZ UgZnVkYJLnM(Element element_0)
	{
		if (!(element_0.Location is LocationPoint locationPoint))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return XYZ.Zero;
			}
			return (boundingBoxXYZ.Max + boundingBoxXYZ.Min) / 2.0;
		}
		return locationPoint.Point;
	}

	private void ONWnVAWdmfM()
	{
		try
		{
			SteelShearBeamColumnConfig steelShearBeamColumnConfig = SteelShearBeamColumnConfigStorage.KOkTH4Z4s7b((Element)dBQnn7C8kHm, ((Element)tD8nn1bNRmY).Id.ToString());
			if (steelShearBeamColumnConfig == null)
			{
				steelShearBeamColumnConfig = SteelShearBeamColumnConfigStorage.XOWTHFGmNCm();
			}
			if (steelShearBeamColumnConfig != null)
			{
				QH9nVF3aUjW(steelShearBeamColumnConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh: ", ex);
		}
	}

	private void QH9nVF3aUjW(SteelShearBeamColumnConfig steelShearBeamColumnConfig_0)
	{
		if (steelShearBeamColumnConfig_0 == null)
		{
			return;
		}
		try
		{
			UABnnOhk1Ko = true;
			((Selector)ConnectionTypeComboBox).SelectedIndex = (int)steelShearBeamColumnConfig_0.ConnectionType;
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = steelShearBeamColumnConfig_0.PlateThickness.ToString();
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = steelShearBeamColumnConfig_0.PlateWidth.ToString();
			((System.Windows.Controls.TextBox)PlateLengthTextBox).Text = steelShearBeamColumnConfig_0.PlateLength.ToString();
			((System.Windows.Controls.TextBox)ExtTopTextBox).Text = steelShearBeamColumnConfig_0.ExtTop.ToString();
			((System.Windows.Controls.TextBox)ExtBottomTextBox).Text = steelShearBeamColumnConfig_0.ExtBottom.ToString();
			((System.Windows.Controls.TextBox)PlateChamferTextBox).Text = steelShearBeamColumnConfig_0.PlateChamfer.ToString();
			jaVnnVCO84a((System.Windows.Controls.ComboBox)BoltStandardComboBox, steelShearBeamColumnConfig_0.BoltStandard);
			jaVnnVCO84a((System.Windows.Controls.ComboBox)BoltGradeComboBox, steelShearBeamColumnConfig_0.BoltGrade);
			jaVnnVCO84a((System.Windows.Controls.ComboBox)BoltDiameterComboBox, steelShearBeamColumnConfig_0.BoltDiameter);
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = steelShearBeamColumnConfig_0.BoltGauge.ToString();
			((System.Windows.Controls.TextBox)BoltRowSpacingsTextBox).Text = steelShearBeamColumnConfig_0.BoltRowSpacingsText;
			((System.Windows.Controls.TextBox)BoltEdgeTopTextBox).Text = steelShearBeamColumnConfig_0.BoltEdgeTop.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked = steelShearBeamColumnConfig_0.IsInverted;
			((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text = steelShearBeamColumnConfig_0.WeldThicknessWeb.ToString();
			((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text = steelShearBeamColumnConfig_0.WeldThicknessFlange.ToString();
			if (!steelShearBeamColumnConfig_0.IsBuiltUpSection)
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi dien thong so UI: ", ex);
		}
		finally
		{
			UABnnOhk1Ko = false;
		}
	}

	private SteelShearBeamColumnConfig OumnVYT41Gr()
	{
		string text = ((System.Windows.Controls.TextBox)BoltRowSpacingsTextBox).Text.Trim();
		int boltRows = Math.Max(1, JbknnWHvpYv(text).Count + 1);
		SteelShearBeamColumnConfig steelShearBeamColumnConfig = new SteelShearBeamColumnConfig
		{
			PrimaryId = ((Element)tD8nn1bNRmY).Id.ToString(),
			SecondaryId = ((Element)dBQnn7C8kHm).Id.ToString(),
			ConnectionType = (BeamColumnShearConnectionType)((Selector)ConnectionTypeComboBox).SelectedIndex,
			PlateThickness = IGEnVtDZ5mA((System.Windows.Controls.TextBox)PlateThicknessTextBox, 10.0),
			PlateWidth = IGEnVtDZ5mA((System.Windows.Controls.TextBox)PlateWidthTextBox, 100.0),
			PlateLength = IGEnVtDZ5mA((System.Windows.Controls.TextBox)PlateLengthTextBox, 200.0),
			ExtTop = IGEnVtDZ5mA((System.Windows.Controls.TextBox)ExtTopTextBox, 10.0),
			ExtBottom = IGEnVtDZ5mA((System.Windows.Controls.TextBox)ExtBottomTextBox, 10.0),
			PlateChamfer = IGEnVtDZ5mA((System.Windows.Controls.TextBox)PlateChamferTextBox, 15.0)
		};
		ComboBoxItem obj = ((Selector)BoltStandardComboBox).SelectedItem as ComboBoxItem;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			object content = obj.Content;
			if (content == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = content.ToString();
				if (obj2 != null)
				{
					goto IL_0126;
				}
			}
		}
		obj2 = "ASTM A325";
		goto IL_0126;
		IL_0126:
		steelShearBeamColumnConfig.BoltStandard = (string)obj2;
		ComboBoxItem obj3 = ((Selector)BoltGradeComboBox).SelectedItem as ComboBoxItem;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			object content2 = obj3.Content;
			if (content2 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = content2.ToString();
				if (obj4 != null)
				{
					goto IL_0148;
				}
			}
		}
		obj4 = "8.8";
		goto IL_0148;
		IL_01ac:
		object obj5;
		steelShearBeamColumnConfig.BoltDiameter = (string)obj5;
		steelShearBeamColumnConfig.BoltGauge = IGEnVtDZ5mA((System.Windows.Controls.TextBox)BoltGaugeTextBox, 50.0);
		steelShearBeamColumnConfig.BoltRows = boltRows;
		steelShearBeamColumnConfig.BoltRowSpacingsText = text;
		steelShearBeamColumnConfig.BoltEdgeTop = IGEnVtDZ5mA((System.Windows.Controls.TextBox)BoltEdgeTopTextBox, 40.0);
		steelShearBeamColumnConfig.IsInverted = ((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked == true;
		steelShearBeamColumnConfig.WeldThicknessWeb = IGEnVtDZ5mA((System.Windows.Controls.TextBox)WeldThicknessWebTextBox, 6.0);
		steelShearBeamColumnConfig.WeldThicknessFlange = IGEnVtDZ5mA((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox, 8.0);
		steelShearBeamColumnConfig.IsBuiltUpSection = ((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked == true;
		return steelShearBeamColumnConfig;
		IL_0148:
		steelShearBeamColumnConfig.BoltGrade = (string)obj4;
		ComboBoxItem obj6 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
		if (obj6 == null)
		{
			obj5 = null;
		}
		else
		{
			object content3 = obj6.Content;
			if (content3 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = content3.ToString();
				if (obj5 != null)
				{
					goto IL_01ac;
				}
			}
		}
		obj5 = "M20";
		goto IL_01ac;
	}

	private void DoBnVdvSiUT()
	{
		try
		{
			UABnnOhk1Ko = true;
			((ItemsControl)PresetComboBox).Items.Clear();
			foreach (string item in SteelShearBeamColumnConfigStorage.HfTTHz9VKMV())
			{
				((ItemsControl)PresetComboBox).Items.Add(item);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi cap nhat presets: ", ex);
		}
		finally
		{
			UABnnOhk1Ko = false;
		}
	}

	private double? BtrnVpSlYGA(FamilySymbol familySymbol_0, string[] string_0)
	{
		foreach (string name in string_0)
		{
			Parameter parameter = familySymbol_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		return null;
	}

	private double IGEnVtDZ5mA(System.Windows.Controls.TextBox textBox_0, double double_13)
	{
		if (double.TryParse(textBox_0.Text, out var result))
		{
			return result;
		}
		return double_13;
	}

	private int bnpnVzNnlcX(System.Windows.Controls.TextBox textBox_0, int int_0)
	{
		if (int.TryParse(textBox_0.Text, out var result))
		{
			return result;
		}
		return int_0;
	}

	private void jaVnnVCO84a(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		foreach (ComboBoxItem item in (IEnumerable)comboBox_0.Items)
		{
			if (item.Content?.ToString() == string_0)
			{
				comboBox_0.SelectedItem = item;
				break;
			}
		}
	}

	private void pcYnnnGaAYu(object sender, SelectionChangedEventArgs e)
	{
		if (TabMenuListBox != null && PlatePanel != null && BoltPanel != null && WeldPanel != null)
		{
			((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Collapsed;
			switch (((Selector)TabMenuListBox).SelectedIndex)
			{
			case 1:
				((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 2:
				((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 0:
				((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Visible;
				break;
			}
		}
	}

	private void NTennsxrkb4(object sender, SelectionChangedEventArgs e)
	{
		cknnnBkp5Ly();
	}

	private void jEQnnHaCnGO(object sender, SelectionChangedEventArgs e)
	{
		if (UABnnOhk1Ko)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			SteelShearBeamColumnConfig steelShearBeamColumnConfig = SteelShearBeamColumnConfigStorage.zrATHtnV3qC(text);
			if (steelShearBeamColumnConfig != null)
			{
				QH9nVF3aUjW(steelShearBeamColumnConfig);
				cknnnBkp5Ly();
			}
		}
	}

	private void K2tnnUNjf9p(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Vui long nhap ten preset muon luu.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SteelShearBeamColumnConfig object_ = OumnVYT41Gr();
		SteelShearBeamColumnConfigStorage.OuGTHdtpq6A(text, object_);
		DoBnVdvSiUT();
		jaVnnVCO84a((System.Windows.Controls.ComboBox)PresetComboBox, text);
		NewPresetNameTextBox.Text = "";
		MessageBox.Show("Da luu preset thanh cong!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void J9AnnLVBESk(object sender, RoutedEventArgs e)
	{
		string text = ((Selector)PresetComboBox).SelectedItem?.ToString();
		if (!string.IsNullOrEmpty(text) && MessageBox.Show("Ban co thuc su muon xoa preset '" + text + "'?", "HtStructural", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SteelShearBeamColumnConfigStorage.XffTHpHhdvO(text);
			DoBnVdvSiUT();
			cknnnBkp5Ly();
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (r5PnsVeJMaT)
		{
			cknnnBkp5Ly();
		}
	}

	private void NkInnCH6VW2(object sender, SelectionChangedEventArgs e)
	{
		if (r5PnsVeJMaT)
		{
			cknnnBkp5Ly();
		}
	}

	private void uqRnnihsYJu(object sender, RoutedEventArgs e)
	{
		if (r5PnsVeJMaT)
		{
			cknnnBkp5Ly();
		}
	}

	private void fo9nneCXx9k(object sender, RoutedEventArgs e)
	{
		cknnnBkp5Ly();
	}

	private void i8rnnlydmEQ(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (r5PnsVeJMaT)
		{
			if (TransparencyText != null)
			{
				TransparencyText.Text = $"Trong suốt: {Math.Round(((RangeBase)TransparencySlider).Value)}%";
			}
			cknnnBkp5Ly();
		}
	}

	private void ymKnnMGnSTb(object sender, RoutedEventArgs e)
	{
		DBYnnAXJTZb = 45.0;
		G8YnnFaoFaJ = 30.0;
		uE8nndQKYkc = 0.0;
		xDRnnpJU3rK = 0.0;
		KJInnGNkUci();
	}

	private void vW7nn9qgAXO(object sender, RoutedEventArgs e)
	{
		DBYnnAXJTZb = 0.0;
		G8YnnFaoFaJ = 0.0;
		uE8nndQKYkc = 0.0;
		xDRnnpJU3rK = 0.0;
		KJInnGNkUci();
	}

	private void kOJnnxQ5qgN(object sender, RoutedEventArgs e)
	{
		DBYnnAXJTZb = 90.0;
		G8YnnFaoFaJ = 0.0;
		uE8nndQKYkc = 0.0;
		xDRnnpJU3rK = 0.0;
		KJInnGNkUci();
	}

	private void xKennmJ0o63(object sender, RoutedEventArgs e)
	{
		DBYnnAXJTZb = 0.0;
		G8YnnFaoFaJ = 89.9;
		uE8nndQKYkc = 0.0;
		xDRnnpJU3rK = 0.0;
		KJInnGNkUci();
	}

	private void KE9nnjamDe3(object sender, RoutedEventArgs e)
	{
		DBYnnAXJTZb = 45.0;
		G8YnnFaoFaJ = 30.0;
		l0TnnYhk94h = 1000.0;
		uE8nndQKYkc = 0.0;
		xDRnnpJU3rK = 0.0;
		KJInnGNkUci();
	}

	private void NFqnnNQTpMg(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			l0TnnYhk94h = Math.Min(6000.0, l0TnnYhk94h * 1.1);
		}
		else
		{
			l0TnnYhk94h = Math.Max(150.0, l0TnnYhk94h * 0.9);
		}
		KJInnGNkUci();
	}

	private void Igmnnca5gSa(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SbynnzEkeCw = true;
		pO1nnt6yhUH = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void rhfnnT6Kj94(object sender, MouseButtonEventArgs e)
	{
		SbynnzEkeCw = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void D0vnn3wavdU(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (SbynnzEkeCw)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num = position.X - pO1nnt6yhUH.X;
			double num2 = position.Y - pO1nnt6yhUH.Y;
			pO1nnt6yhUH = position;
			if (Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119) || e.MiddleButton == MouseButtonState.Pressed)
			{
				uE8nndQKYkc += num * 1.5;
				xDRnnpJU3rK += num2 * 1.5;
			}
			else
			{
				DBYnnAXJTZb = (DBYnnAXJTZb - num * 0.5) % 360.0;
				G8YnnFaoFaJ = Math.Max(-85.0, Math.Min(85.0, G8YnnFaoFaJ - num2 * 0.5));
			}
			KJInnGNkUci();
		}
	}

	private void r3GnnZCiP7f(object sender, SizeChangedEventArgs e)
	{
		cknnnBkp5Ly();
	}

	public void nZfnnP60xLC()
	{
		Hide();
		MessageBox.Show("Vui long thuc thi lai command tren Ribbon de chon lai cau kien.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		Close();
	}

	private void j9BnnRYaTom(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void J2qnnJLvxw3(object sender, RoutedEventArgs e)
	{
		nZfnnP60xLC();
	}

	private void UiynnD8FMLC(object sender, RoutedEventArgs e)
	{
		ONWnVAWdmfM();
		cknnnBkp5Ly();
		MessageBox.Show("Da sao chep cau hinh luu tren dam phu vao UI!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void Xh8nnbYB8xE(object sender, RoutedEventArgs e)
	{
		SteelShearBeamColumnConfig RoITAYcBj32 = OumnVYT41Gr();
		SteelShearBeamColumnConfigStorage.fihTHAaaeua(RoITAYcBj32);
		mZPnn5X0tsR.T5GTlR1tug((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument.Document;
			SteelShearBeamColumnConfig steelShearBeamColumnConfig = SteelShearBeamColumnConfigStorage.KOkTH4Z4s7b((Element)dBQnn7C8kHm, ((Element)tD8nn1bNRmY).Id.ToString());
			object obj;
			if (steelShearBeamColumnConfig == null)
			{
				obj = null;
			}
			else
			{
				obj = steelShearBeamColumnConfig.CreatedHandles;
				if (obj != null)
				{
					goto IL_003e;
				}
			}
			obj = new List<string>();
			goto IL_003e;
			IL_003e:
			List<string> list_ = (List<string>)obj;
			bool bool_;
			if (!(bool_ = RoITAYcBj32.IsBuiltUpSection))
			{
				bool flag = SteelElementProperties.GetSteelElementProperties((Element)tD8nn1bNRmY) != null;
				bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)dBQnn7C8kHm) != null;
				if (!flag || !flag2)
				{
					bool_ = true;
				}
			}
			if (SteelShearBeamColumnService.tD2sMF6XUf2(document, (Element)tD8nn1bNRmY, (Element)dBQnn7C8kHm, RoITAYcBj32, list_, out var list_2, bool_))
			{
				RoITAYcBj32.CreatedHandles = list_2;
				SteelShearBeamColumnConfigStorage.eYNTHEJSIr6((Element)dBQnn7C8kHm, RoITAYcBj32);
				MessageBox.Show("Đã dựng hình liên kết chịu cắt thành công!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("Dựng hình liên kết chịu cắt thất bại: " + SteelShearBeamColumnService.LastErrorMessage, "HtStructural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		});
		r6HnnuPjkBq.Raise();
	}

	private void SKXnnvd7mpD(object sender, RoutedEventArgs e)
	{
		SteelShearBeamColumnConfig w1fTAt78f7S = OumnVYT41Gr();
		Hide();
		try
		{
			UIDocument activeUIDocument = pawnn8xNrIT.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			SelectionPromptBanner.Show("Dựng Hàng Loạt", "Quét chọn nhiều dầm phụ cần tạo liên kết chịu cắt...");
			IList<Autodesk.Revit.DB.Reference> aBOTAzHxEJA = activeUIDocument.Selection.PickObjects(ObjectType.Element, new ShearSecondaryBeamSelectionFilter(((Element)tD8nn1bNRmY).Id), "Quét chọn các dầm phụ chịu cắt.");
			if (aBOTAzHxEJA != null && aBOTAzHxEJA.Count != 0)
			{
				mZPnn5X0tsR.T5GTlR1tug((UIApplication app) =>
				{
					Document document = app.ActiveUIDocument.Document;
					int num = 0;
					int num2 = 0;
					foreach (Autodesk.Revit.DB.Reference item in aBOTAzHxEJA)
					{
						if (!(document.GetElement(item) is FamilyInstance familyInstance))
						{
							continue;
						}
						SteelShearBeamColumnConfig steelShearBeamColumnConfig = SteelShearBeamColumnConfigStorage.KOkTH4Z4s7b(familyInstance, ((Element)tD8nn1bNRmY).Id.ToString());
						object obj;
						if (steelShearBeamColumnConfig != null)
						{
							obj = steelShearBeamColumnConfig.CreatedHandles;
							if (obj != null)
							{
								goto IL_0061;
							}
						}
						else
						{
							obj = null;
						}
						obj = new List<string>();
						goto IL_0061;
						IL_0061:
						List<string> list_ = (List<string>)obj;
						bool bool_;
						if (!(bool_ = w1fTAt78f7S.IsBuiltUpSection))
						{
							bool flag = SteelElementProperties.GetSteelElementProperties((Element)tD8nn1bNRmY) != null;
							bool flag2 = SteelElementProperties.GetSteelElementProperties(familyInstance) != null;
							if (!flag || !flag2)
							{
								bool_ = true;
							}
						}
						if (!SteelShearBeamColumnService.tD2sMF6XUf2(document, (Element)tD8nn1bNRmY, familyInstance, w1fTAt78f7S, list_, out var list_2, bool_))
						{
							num2++;
						}
						else
						{
							SteelShearBeamColumnConfig steelShearBeamColumnConfig_ = new SteelShearBeamColumnConfig
							{
								PrimaryId = ((Element)tD8nn1bNRmY).Id.ToString(),
								SecondaryId = familyInstance.Id.ToString(),
								ConnectionType = w1fTAt78f7S.ConnectionType,
								PlateThickness = w1fTAt78f7S.PlateThickness,
								PlateWidth = w1fTAt78f7S.PlateWidth,
								PlateLength = w1fTAt78f7S.PlateLength,
								ExtTop = w1fTAt78f7S.ExtTop,
								ExtBottom = w1fTAt78f7S.ExtBottom,
								BoltStandard = w1fTAt78f7S.BoltStandard,
								BoltGrade = w1fTAt78f7S.BoltGrade,
								BoltDiameter = w1fTAt78f7S.BoltDiameter,
								BoltGauge = w1fTAt78f7S.BoltGauge,
								BoltRows = w1fTAt78f7S.BoltRows,
								BoltRowSpacingsText = w1fTAt78f7S.BoltRowSpacingsText,
								BoltEdgeTop = w1fTAt78f7S.BoltEdgeTop,
								IsInverted = w1fTAt78f7S.IsInverted,
								WeldThicknessWeb = w1fTAt78f7S.WeldThicknessWeb,
								WeldThicknessFlange = w1fTAt78f7S.WeldThicknessFlange,
								IsBuiltUpSection = w1fTAt78f7S.IsBuiltUpSection,
								CreatedHandles = list_2
							};
							SteelShearBeamColumnConfigStorage.eYNTHEJSIr6(familyInstance, steelShearBeamColumnConfig_);
							num++;
						}
					}
					MessageBox.Show($"Hoàn tất dựng hàng loạt liên kết chịu cắt:\n- Thành công: {num}\n- Thất bại: {num2}", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				});
				r6HnnuPjkBq.Raise();
			}
			else
			{
				Show();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Show();
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void cknnnBkp5Ly()
	{
		//IL_177a: Unknown result type (might be due to invalid IL or missing references)
		//IL_178d: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_17b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Unknown result type (might be due to invalid IL or missing references)
		//IL_1051: Unknown result type (might be due to invalid IL or missing references)
		//IL_1061: Unknown result type (might be due to invalid IL or missing references)
		if (!r5PnsVeJMaT || kvGnsHeYmno == null)
		{
			return;
		}
		SteelShearBeamColumnConfig steelShearBeamColumnConfig = OumnVYT41Gr();
		if (steelShearBeamColumnConfig == null)
		{
			return;
		}
		if (PreviewTitleTextBlock != null)
		{
			PreviewTitleTextBlock.Text = "BẢN VẼ PHÁC HỌA LIÊN KẾT CHỊU CẮT DẦM - CỘT (PHỐI CẢNH 3D)";
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(110, 110, 110)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), new Vector3D(-1.0, 1.0, -1.5)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(140, 140, 150), new Vector3D(1.0, -1.0, 1.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(90, 90, 100), new Vector3D(0.0, 0.0, -1.0)));
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		DiffuseMaterial material_ = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 220, 38, 38)));
		DiffuseMaterial material_2 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 37, 99, 235)));
		DiffuseMaterial material_3 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 51, 65, 85)));
		DiffuseMaterial material_4 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 119, 6)));
		EmissiveMaterial emissiveMaterial = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)));
		Model3DGroup model3DGroup2 = new Model3DGroup();
		Model3DGroup model3DGroup3 = new Model3DGroup();
		Model3DGroup model3DGroup4 = new Model3DGroup();
		Model3DGroup model3DGroup5 = new Model3DGroup();
		Model3DGroup model3DGroup6 = new Model3DGroup();
		double num2 = xO7nnqMGpie;
		double bgLnngs4TcT = BgLnngs4TcT;
		double num3 = sOUnnamTQJP;
		double gOonnKEaRwS = GOonnKEaRwS;
		Kh6nnXFRe8x(model3DGroup2, (0.0 - num2) / 2.0, (0.0 - num2) / 2.0 + num3, (0.0 - bgLnngs4TcT) / 2.0, bgLnngs4TcT / 2.0, -400.0, 400.0, material_);
		mlbnnIxajHl(model3DGroup6, new Point3D((0.0 - num2) / 2.0, (0.0 - bgLnngs4TcT) / 2.0, -400.0), new Point3D((0.0 - num2) / 2.0, (0.0 - bgLnngs4TcT) / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D((0.0 - num2) / 2.0, bgLnngs4TcT / 2.0, -400.0), new Point3D((0.0 - num2) / 2.0, bgLnngs4TcT / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D((0.0 - num2) / 2.0 + num3, (0.0 - bgLnngs4TcT) / 2.0, -400.0), new Point3D((0.0 - num2) / 2.0 + num3, (0.0 - bgLnngs4TcT) / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D((0.0 - num2) / 2.0 + num3, bgLnngs4TcT / 2.0, -400.0), new Point3D((0.0 - num2) / 2.0 + num3, bgLnngs4TcT / 2.0, 400.0), emissiveMaterial);
		Kh6nnXFRe8x(model3DGroup2, num2 / 2.0 - num3, num2 / 2.0, (0.0 - bgLnngs4TcT) / 2.0, bgLnngs4TcT / 2.0, -400.0, 400.0, material_);
		mlbnnIxajHl(model3DGroup6, new Point3D(num2 / 2.0, (0.0 - bgLnngs4TcT) / 2.0, -400.0), new Point3D(num2 / 2.0, (0.0 - bgLnngs4TcT) / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D(num2 / 2.0, bgLnngs4TcT / 2.0, -400.0), new Point3D(num2 / 2.0, bgLnngs4TcT / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D(num2 / 2.0 - num3, (0.0 - bgLnngs4TcT) / 2.0, -400.0), new Point3D(num2 / 2.0 - num3, (0.0 - bgLnngs4TcT) / 2.0, 400.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D(num2 / 2.0 - num3, bgLnngs4TcT / 2.0, -400.0), new Point3D(num2 / 2.0 - num3, bgLnngs4TcT / 2.0, 400.0), emissiveMaterial);
		Kh6nnXFRe8x(model3DGroup2, (0.0 - num2) / 2.0 + num3, num2 / 2.0 - num3, (0.0 - gOonnKEaRwS) / 2.0, gOonnKEaRwS / 2.0, -400.0, 400.0, material_);
		bool flag = steelShearBeamColumnConfig.ConnectionType == BeamColumnShearConnectionType.FinPlate;
		double num4 = num2 / 2.0 + (flag ? 10.0 : steelShearBeamColumnConfig.PlateThickness);
		double num5 = num4 + 350.0;
		double bn7nnE0C9cy = Bn7nnE0C9cy;
		double num6 = tvKnn47KquC;
		double num7 = gDJnnoV4K6h;
		double gENnnkXVTGR = GENnnkXVTGR;
		Kh6nnXFRe8x(model3DGroup3, num4, num5, (0.0 - num6) / 2.0, num6 / 2.0, bn7nnE0C9cy / 2.0 - num7, bn7nnE0C9cy / 2.0, material_2);
		mlbnnIxajHl(model3DGroup6, new Point3D(num4, (0.0 - num6) / 2.0, bn7nnE0C9cy / 2.0), new Point3D(num5, (0.0 - num6) / 2.0, bn7nnE0C9cy / 2.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D(num4, num6 / 2.0, bn7nnE0C9cy / 2.0), new Point3D(num5, num6 / 2.0, bn7nnE0C9cy / 2.0), emissiveMaterial);
		Kh6nnXFRe8x(model3DGroup3, num4, num5, (0.0 - num6) / 2.0, num6 / 2.0, (0.0 - bn7nnE0C9cy) / 2.0, (0.0 - bn7nnE0C9cy) / 2.0 + num7, material_2);
		mlbnnIxajHl(model3DGroup6, new Point3D(num4, (0.0 - num6) / 2.0, (0.0 - bn7nnE0C9cy) / 2.0), new Point3D(num5, (0.0 - num6) / 2.0, (0.0 - bn7nnE0C9cy) / 2.0), emissiveMaterial);
		mlbnnIxajHl(model3DGroup6, new Point3D(num4, num6 / 2.0, (0.0 - bn7nnE0C9cy) / 2.0), new Point3D(num5, num6 / 2.0, (0.0 - bn7nnE0C9cy) / 2.0), emissiveMaterial);
		Kh6nnXFRe8x(model3DGroup3, num4, num5, (0.0 - gENnnkXVTGR) / 2.0, gENnnkXVTGR / 2.0, (0.0 - bn7nnE0C9cy) / 2.0 + num7, bn7nnE0C9cy / 2.0 - num7, material_2);
		double plateLength = steelShearBeamColumnConfig.PlateLength;
		double num8 = (steelShearBeamColumnConfig.ExtTop - steelShearBeamColumnConfig.ExtBottom) / 2.0;
		double num9 = plateLength / 2.0 + num8;
		double num10 = (0.0 - plateLength) / 2.0 + num8;
		double double_ = 20.0;
		if (double.TryParse(steelShearBeamColumnConfig.BoltDiameter?.Replace("M", ""), out var result))
		{
			double_ = result;
		}
		List<double> list = TpTnnSn8CJy(steelShearBeamColumnConfig.BoltRowSpacingsText, steelShearBeamColumnConfig.BoltRows);
		if (flag)
		{
			double num11 = num2 / 2.0;
			double num12 = num11 + steelShearBeamColumnConfig.PlateWidth;
			double num13 = gENnnkXVTGR / 2.0;
			double num14 = num13 + steelShearBeamColumnConfig.PlateThickness;
			double plateThickness = steelShearBeamColumnConfig.PlateThickness;
			double num15 = Math.Max(0.0, Math.Min(steelShearBeamColumnConfig.PlateChamfer, Math.Min(steelShearBeamColumnConfig.PlateWidth, plateLength) / 3.0));
			List<Point> list2 = new List<Point>();
			if (num15 <= 0.0)
			{
				list2.Add(new Point(num11, num10));
				list2.Add(new Point(num12, num10));
				list2.Add(new Point(num12, num9));
				list2.Add(new Point(num11, num9));
			}
			else
			{
				list2.Add(new Point(num11, num10));
				list2.Add(new Point(num12 - num15, num10));
				list2.Add(new Point(num12, num10 + num15));
				list2.Add(new Point(num12, num9 - num15));
				list2.Add(new Point(num12 - num15, num9));
				list2.Add(new Point(num11, num9));
			}
			Point3D point3D_ = new Point3D(0.0, num13 + plateThickness / 2.0, 0.0);
			HZ4nnrhwhKK(model3DGroup4, model3DGroup6, list2, plateThickness, point3D_, new Vector3D(1.0, 0.0, 0.0), new Vector3D(0.0, 0.0, 1.0), new Vector3D(0.0, 1.0, 0.0), material_3, emissiveMaterial);
			double double_2 = steelShearBeamColumnConfig.PlateThickness + gENnnkXVTGR;
			double x = num11 + steelShearBeamColumnConfig.BoltGauge;
			double num16 = num9 - steelShearBeamColumnConfig.BoltEdgeTop;
			double y = (num13 + num14) / 2.0;
			for (int i = 0; i < steelShearBeamColumnConfig.BoltRows; i++)
			{
				double z = num16;
				eAynn07fWCB(model3DGroup5, model3DGroup6, new Point3D(x, y, z), new Vector3D(0.0, 1.0, 0.0), new Vector3D(1.0, 0.0, 0.0), new Vector3D(0.0, 0.0, 1.0), double_, double_2, material_4, emissiveMaterial);
				if (i < steelShearBeamColumnConfig.BoltRows - 1)
				{
					double num17;
					if (i < list.Count)
					{
						num17 = list[i];
					}
					else
					{
						num17 = ((list.Count > 0) ? list.Last() : 60.0);
					}
					num16 -= num17;
				}
			}
		}
		else
		{
			double num18 = num2 / 2.0;
			double num19 = num18 + steelShearBeamColumnConfig.PlateThickness;
			Kh6nnXFRe8x(model3DGroup4, num18, num19, (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0, steelShearBeamColumnConfig.PlateWidth / 2.0, num10, num9, material_3);
			mlbnnIxajHl(model3DGroup6, new Point3D(num19, (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0, num9), new Point3D(num19, steelShearBeamColumnConfig.PlateWidth / 2.0, num9), emissiveMaterial);
			mlbnnIxajHl(model3DGroup6, new Point3D(num19, steelShearBeamColumnConfig.PlateWidth / 2.0, num9), new Point3D(num19, steelShearBeamColumnConfig.PlateWidth / 2.0, num10), emissiveMaterial);
			mlbnnIxajHl(model3DGroup6, new Point3D(num19, steelShearBeamColumnConfig.PlateWidth / 2.0, num10), new Point3D(num19, (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0, num10), emissiveMaterial);
			mlbnnIxajHl(model3DGroup6, new Point3D(num19, (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0, num10), new Point3D(num19, (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0, num9), emissiveMaterial);
			double double_3 = steelShearBeamColumnConfig.PlateThickness + num3;
			double num20 = num9 - steelShearBeamColumnConfig.BoltEdgeTop;
			double x2 = (num18 + num19) / 2.0;
			for (int j = 0; j < steelShearBeamColumnConfig.BoltRows; j++)
			{
				double z2 = num20;
				double y2 = (0.0 - steelShearBeamColumnConfig.BoltGauge) / 2.0;
				double y3 = steelShearBeamColumnConfig.BoltGauge / 2.0;
				eAynn07fWCB(model3DGroup5, model3DGroup6, new Point3D(x2, y2, z2), new Vector3D(1.0, 0.0, 0.0), new Vector3D(0.0, 1.0, 0.0), new Vector3D(0.0, 0.0, 1.0), double_, double_3, material_4, emissiveMaterial);
				eAynn07fWCB(model3DGroup5, model3DGroup6, new Point3D(x2, y3, z2), new Vector3D(1.0, 0.0, 0.0), new Vector3D(0.0, 1.0, 0.0), new Vector3D(0.0, 0.0, 1.0), double_, double_3, material_4, emissiveMaterial);
				if (j < steelShearBeamColumnConfig.BoltRows - 1)
				{
					double num21;
					if (j < list.Count)
					{
						num21 = list[j];
					}
					else
					{
						num21 = ((list.Count <= 0) ? 60.0 : list.Last());
					}
					num20 -= num21;
				}
			}
		}
		gZTnsnrmNic.Clear();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
		{
			if (flag)
			{
				double num22 = num2 / 2.0;
				double x3 = num22 + steelShearBeamColumnConfig.PlateWidth;
				double y4 = gENnnkXVTGR / 2.0 + steelShearBeamColumnConfig.PlateThickness;
				if (steelShearBeamColumnConfig.BoltRows > 0)
				{
					double num23 = num9 - steelShearBeamColumnConfig.BoltEdgeTop;
					e3ZnnwqO9wm(point3D_1: new Point3D(x3, y4, num9), point3D_0: new Point3D(x3, y4, num23), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_13: 55.0, string_0: $"e1 = {Math.Round(steelShearBeamColumnConfig.BoltEdgeTop)}");
					if (steelShearBeamColumnConfig.BoltRows > 1)
					{
						double num24 = num23;
						for (int k = 0; k < steelShearBeamColumnConfig.BoltRows - 1; k++)
						{
							double num25;
							if (k < list.Count)
							{
								num25 = list[k];
							}
							else
							{
								num25 = ((list.Count <= 0) ? 60.0 : list.Last());
							}
							double num26 = num24 - num25;
							e3ZnnwqO9wm(point3D_1: new Point3D(x3, y4, num24), point3D_0: new Point3D(x3, y4, num26), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_13: 55.0, string_0: $"{Math.Round(num25)}");
							num24 = num26;
						}
					}
				}
				Point3D point3D_2 = new Point3D(x3, y4, num9);
				e3ZnnwqO9wm(point3D_0: new Point3D(x3, y4, num10), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, point3D_1: point3D_2, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_13: 120.0, string_0: $"Lp = {Math.Round(plateLength)}");
				if (!(steelShearBeamColumnConfig.BoltGauge <= 5.0))
				{
					e3ZnnwqO9wm(point3D_0: new Point3D(num22, y4, num9), point3D_1: new Point3D(num22 + steelShearBeamColumnConfig.BoltGauge, y4, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 55.0, string_0: $"g = {steelShearBeamColumnConfig.BoltGauge}");
				}
				e3ZnnwqO9wm(point3D_0: new Point3D(num22, y4, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, point3D_1: point3D_2, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 115.0, string_0: $"Bp = {Math.Round(steelShearBeamColumnConfig.PlateWidth)}");
				e3ZnnwqO9wm(point3D_0: new Point3D(x3, gENnnkXVTGR / 2.0, num9), point3D_1: new Point3D(x3, y4, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_13: 60.0, string_0: $"tp = {steelShearBeamColumnConfig.PlateThickness}");
			}
			else
			{
				double x4 = num2 / 2.0 + steelShearBeamColumnConfig.PlateThickness;
				double y5 = (0.0 - steelShearBeamColumnConfig.PlateWidth) / 2.0;
				double y6 = steelShearBeamColumnConfig.PlateWidth / 2.0;
				if (steelShearBeamColumnConfig.BoltGauge > 5.0)
				{
					e3ZnnwqO9wm(point3D_0: new Point3D(x4, (0.0 - steelShearBeamColumnConfig.BoltGauge) / 2.0, num9), point3D_1: new Point3D(x4, steelShearBeamColumnConfig.BoltGauge / 2.0, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 55.0, string_0: $"g = {steelShearBeamColumnConfig.BoltGauge}");
				}
				Point3D point3D_3 = new Point3D(x4, y6, num9);
				e3ZnnwqO9wm(point3D_0: new Point3D(x4, y5, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, point3D_1: point3D_3, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 115.0, string_0: $"Bp = {Math.Round(steelShearBeamColumnConfig.PlateWidth)}");
				e3ZnnwqO9wm(point3D_0: new Point3D(x4, y6, num10), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, point3D_1: point3D_3, vector3D_0: new Vector3D(0.0, 1.0, 0.0), double_13: 120.0, string_0: $"Lp = {Math.Round(plateLength)}");
				e3ZnnwqO9wm(point3D_0: new Point3D(num2 / 2.0, y6, num9), point3D_1: new Point3D(x4, y6, num9), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 60.0, string_0: $"tp = {steelShearBeamColumnConfig.PlateThickness}");
			}
			e3ZnnwqO9wm(point3D_0: new Point3D((0.0 - num2) / 2.0, (0.0 - bgLnngs4TcT) / 2.0, 400.0), point3D_1: new Point3D(num2 / 2.0, (0.0 - bgLnngs4TcT) / 2.0, 400.0), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_13: 50.0, string_0: $"Hc = {Math.Round(num2)}");
			e3ZnnwqO9wm(point3D_0: new Point3D(num5, (0.0 - num6) / 2.0, (0.0 - bn7nnE0C9cy) / 2.0), point3D_1: new Point3D(num5, (0.0 - num6) / 2.0, bn7nnE0C9cy / 2.0), meshGeometry3D_0: meshGeometry3D, list_1: gZTnsnrmNic, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_13: 50.0, string_0: $"Hb = {Math.Round(bn7nnE0C9cy)}");
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			EmissiveMaterial material = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)));
			GeometryModel3D value = new GeometryModel3D(meshGeometry3D, material);
			model3DGroup6.Children.Add(value);
		}
		model3DGroup.Children.Add(model3DGroup2);
		model3DGroup.Children.Add(model3DGroup3);
		model3DGroup.Children.Add(model3DGroup4);
		model3DGroup.Children.Add(model3DGroup5);
		model3DGroup.Children.Add(model3DGroup6);
		if (kvGnsHeYmno != null)
		{
			kvGnsHeYmno.Content = model3DGroup;
		}
		KJInnGNkUci();
	}

	private void KJInnGNkUci()
	{
		if (bO6nss7CKWR != null)
		{
			double num = DBYnnAXJTZb * Math.PI / 180.0;
			double num2 = G8YnnFaoFaJ * Math.PI / 180.0;
			double num3 = l0TnnYhk94h * Math.Cos(num2) * Math.Sin(num);
			double num4 = (0.0 - l0TnnYhk94h) * Math.Cos(num2) * Math.Cos(num);
			double num5 = l0TnnYhk94h * Math.Sin(num2);
			Point3D point3D = new Point3D(uE8nndQKYkc, xDRnnpJU3rK, 0.0);
			Point3D position = new Point3D(point3D.X + num3, point3D.Y + num4, point3D.Z + num5);
			((ProjectionCamera)bO6nss7CKWR).Position = position;
			((ProjectionCamera)bO6nss7CKWR).LookDirection = new Vector3D(point3D.X - position.X, point3D.Y - position.Y, point3D.Z - position.Z);
			((ProjectionCamera)bO6nss7CKWR).UpDirection = new Vector3D(0.0, 0.0, 1.0);
			((OrthographicCamera)bO6nss7CKWR).Width = l0TnnYhk94h;
			xbennQ9cKmP();
		}
	}

	public static System.Windows.Point? SSVnnhBGFQO(Point3D point3D_0, object object_5, double double_13, double double_14)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_5 == null || double_13 <= 0.0 || !(double_14 > 0.0))
		{
			return null;
		}
		Vector3D lookDirection = ((ProjectionCamera)object_5).LookDirection;
		if (lookDirection.Length >= 1E-06)
		{
			lookDirection.Normalize();
			Vector3D vector = ((ProjectionCamera)object_5).UpDirection;
			if (!(vector.Length >= 1E-06))
			{
				vector = new Vector3D(0.0, 0.0, 1.0);
			}
			vector.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, vector);
			if (vector3D.Length >= 1E-06)
			{
				vector3D.Normalize();
				vector = Vector3D.CrossProduct(vector3D, lookDirection);
				vector.Normalize();
				Vector3D vector2 = point3D_0 - ((ProjectionCamera)object_5).Position;
				double num = Vector3D.DotProduct(vector2, vector3D);
				double num2 = Vector3D.DotProduct(vector2, vector);
				double num3 = ((OrthographicCamera)object_5).Width;
				if (!(num3 > 0.0))
				{
					num3 = 1000.0;
				}
				double num4 = num3 * (double_14 / double_13);
				double num5 = (num / num3 + 0.5) * double_13;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_14;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private static void e3ZnnwqO9wm(MeshGeometry3D meshGeometry3D_0, List<ConnectionPreviewDimension> list_1, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_13, string string_0)
	{
		if (vector3D_0.Length <= 0.0001)
		{
			vector3D_0 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_0.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_0 * double_13;
		Point3D point3D2 = point3D_1 + vector3D_0 * double_13;
		KoGnny2ch5r(meshGeometry3D_0, point3D, point3D2, 1.2);
		KoGnny2ch5r(meshGeometry3D_0, point3D_0, point3D + vector3D_0 * 15.0, 0.6);
		KoGnny2ch5r(meshGeometry3D_0, point3D_1, point3D2 + vector3D_0 * 15.0, 0.6);
		Vector3D vector3D = point3D2 - point3D;
		if (!(vector3D.Length <= 0.0001))
		{
			vector3D.Normalize();
		}
		Vector3D vector3D2 = vector3D + vector3D_0;
		if (vector3D2.Length > 0.0001)
		{
			vector3D2.Normalize();
		}
		KoGnny2ch5r(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0, 1.5);
		KoGnny2ch5r(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0, 1.5);
		Point3D point3D3 = new Point3D((point3D.X + point3D2.X) / 2.0, (point3D.Y + point3D2.Y) / 2.0, (point3D.Z + point3D2.Z) / 2.0);
		list_1.Add(new ConnectionPreviewDimension
		{
			Point3D = point3D3,
			P1 = point3D,
			P2 = point3D2,
			OffsetDir = vector3D_0,
			Text = string_0
		});
	}

	private void xbennQ9cKmP()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || bO6nss7CKWR == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		tRRnn63RaCc((Canvas)PreviewCanvas);
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked != true)
		{
			return;
		}
		double num = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double num2 = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!(num > 0.0) || num2 <= 0.0)
		{
			if (!(((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: >0.0, ActualHeight: >0.0 } frameworkElement))
			{
				num = 600.0;
				num2 = 500.0;
			}
			else
			{
				num = frameworkElement.ActualWidth;
				num2 = frameworkElement.ActualHeight;
			}
		}
		foreach (ConnectionPreviewDimension item in gZTnsnrmNic)
		{
			System.Windows.Point? val = SSVnnhBGFQO(item.Point3D, bO6nss7CKWR, num, num2);
			System.Windows.Point? val2 = SSVnnhBGFQO(item.P1, bO6nss7CKWR, num, num2);
			System.Windows.Point? val3 = SSVnnhBGFQO(item.P2, bO6nss7CKWR, num, num2);
			if (!val.HasValue || !val2.HasValue || !val3.HasValue)
			{
				continue;
			}
			Point value = val3.Value;
			double x = value.X;
			value = val2.Value;
			double num3 = x - value.X;
			value = val3.Value;
			double y = value.Y;
			value = val2.Value;
			double num4 = y - value.Y;
			double num5 = Math.Atan2(num4, num3) * 180.0 / Math.PI;
			if (num5 <= 90.0)
			{
				if (num5 < -90.0)
				{
					num5 += 180.0;
				}
			}
			else
			{
				num5 -= 180.0;
			}
			double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
			double num7 = 0.0;
			double num8 = -1.0;
			if (num6 > 0.001)
			{
				num7 = (0.0 - num4) / num6;
				num8 = num3 / num6;
				if (num8 > 0.0)
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
			}
			double num9 = 9.0;
			value = val.Value;
			double num10 = value.X + num7 * num9;
			value = val.Value;
			double num11 = value.Y + num8 * num9;
			TextBlock textBlock = new TextBlock
			{
				Text = item.Text,
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num5)
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			Size desiredSize = textBlock.DesiredSize;
			double width = desiredSize.Width;
			desiredSize = textBlock.DesiredSize;
			double height = desiredSize.Height;
			Canvas.SetLeft(textBlock, num10 - width / 2.0);
			Canvas.SetTop(textBlock, num11 - height / 2.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(textBlock);
		}
	}

	private void tRRnn63RaCc(Canvas canvas_0)
	{
		StackPanel LW4TFnuYeGy = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = LW4TFnuYeGy,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		Action<string, string, System.Windows.Media.Color> action = (string title, string profileInfo, System.Windows.Media.Color color) =>
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 2.5, 0.0, 2.5)
			};
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = 12.0,
				Height = 12.0,
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
				StrokeThickness = 1.0,
				RadiusX = 2.0,
				RadiusY = 2.0,
				Margin = new Thickness(0.0, 2.0, 7.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top
			};
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			TextBlock element3 = new TextBlock
			{
				Text = title,
				FontSize = 10.5,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)),
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel2.Children.Add(element3);
			if (!string.IsNullOrEmpty(profileInfo))
			{
				TextBlock element4 = new TextBlock
				{
					Text = profileInfo,
					FontSize = 9.5,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
					Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
				};
				stackPanel2.Children.Add(element4);
			}
			stackPanel.Children.Add(element2);
			stackPanel.Children.Add(stackPanel2);
			LW4TFnuYeGy.Children.Add(stackPanel);
		};
		string text = ((tD8nn1bNRmY != null) ? $"{((Element)tD8nn1bNRmY).Name} (ID: {((Element)tD8nn1bNRmY).Id})" : "Column");
		action(arg2: $"H={Math.Round(xO7nnqMGpie)} × B={Math.Round(BgLnngs4TcT)} (tf={sOUnnamTQJP}, tw={GOonnKEaRwS})", arg1: "Cột đỡ: " + text, arg3: System.Windows.Media.Color.FromRgb(220, 38, 38));
		string text2 = ((dBQnn7C8kHm == null) ? "Secondary" : $"{((Element)dBQnn7C8kHm).Name} (ID: {((Element)dBQnn7C8kHm).Id})");
		action(arg2: $"H={Math.Round(Bn7nnE0C9cy)} × B={Math.Round(tvKnn47KquC)} (tf={gDJnnoV4K6h}, tw={GENnnkXVTGR})", arg1: "Dầm phụ: " + text2, arg3: System.Windows.Media.Color.FromRgb(37, 99, 235));
		action("Bản mã chịu cắt (Plate)", "", System.Windows.Media.Color.FromRgb(51, 65, 85));
		action("Bu lông liên kết", "", System.Windows.Media.Color.FromRgb(217, 119, 6));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	private void HZ4nnrhwhKK(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, List<Point> list_1, double double_13, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count < 3 || !(double_13 > 0.0))
		{
			return;
		}
		int count = list_1.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_13 / 2.0;
		Point3D[] array = new Point3D[2 * count];
		for (int i = 0; i < count; i++)
		{
			Point val = list_1[i];
			array[i] = point3D_0 + vector3D_0 * val.X + vector3D_1 * val.Y - vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[i]);
		}
		for (int j = 0; j < count; j++)
		{
			Point val2 = list_1[j];
			array[count + j] = point3D_0 + vector3D_0 * val2.X + vector3D_1 * val2.Y + vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[count + j]);
		}
		for (int k = 1; k < count - 1; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
		}
		for (int l = 1; l < count - 1; l++)
		{
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count + l);
			meshGeometry3D.TriangleIndices.Add(count + l + 1);
		}
		for (int m = 0; m < count; m++)
		{
			int num2 = (m + 1) % count;
			meshGeometry3D.TriangleIndices.Add(m);
			meshGeometry3D.TriangleIndices.Add(num2);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(m);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(count + m);
		}
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0)
		{
			BackMaterial = material_0
		});
		if (model3DGroup_1 != null && material_1 != null)
		{
			for (int n = 0; n < count; n++)
			{
				int num3 = (n + 1) % count;
				mlbnnIxajHl(model3DGroup_1, array[n], array[num3], material_1, 1.2);
				mlbnnIxajHl(model3DGroup_1, array[count + n], array[count + num3], material_1, 1.2);
				mlbnnIxajHl(model3DGroup_1, array[n], array[count + n], material_1, 1.2);
			}
		}
	}

	private void Kh6nnXFRe8x(Model3DGroup model3DGroup_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, System.Windows.Media.Media3D.Material material_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[8]
		{
			new Point3D(double_13, double_15, double_17),
			new Point3D(double_14, double_15, double_17),
			new Point3D(double_14, double_16, double_17),
			new Point3D(double_13, double_16, double_17),
			new Point3D(double_13, double_15, double_18),
			new Point3D(double_14, double_15, double_18),
			new Point3D(double_14, double_16, double_18),
			new Point3D(double_13, double_16, double_18)
		};
		foreach (Point3D value in array)
		{
			meshGeometry3D.Positions.Add(value);
		}
		int[][] array2 = new int[6][]
		{
			new int[4] { 3, 2, 1, 0 },
			new int[4] { 4, 5, 6, 7 },
			new int[4] { 0, 1, 5, 4 },
			new int[4] { 1, 2, 6, 5 },
			new int[4] { 2, 3, 7, 6 },
			new int[4] { 3, 0, 4, 7 }
		};
		foreach (int[] array3 in array2)
		{
			meshGeometry3D.TriangleIndices.Add(array3[0]);
			meshGeometry3D.TriangleIndices.Add(array3[1]);
			meshGeometry3D.TriangleIndices.Add(array3[2]);
			meshGeometry3D.TriangleIndices.Add(array3[0]);
			meshGeometry3D.TriangleIndices.Add(array3[2]);
			meshGeometry3D.TriangleIndices.Add(array3[3]);
		}
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0)
		{
			BackMaterial = material_0
		});
	}

	private void eAynn07fWCB(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, double double_13, double double_14, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		vector3D_0.Normalize();
		vector3D_1.Normalize();
		vector3D_2.Normalize();
		double num = double_13 * 0.9;
		double num2 = double_13 * 0.65;
		double double_15 = double_13 * 0.5;
		double double_16 = double_14 + num2 * 1.8;
		double num3 = double_13 * 0.8;
		double num4 = 3.0;
		Point3D point3D_1 = point3D_0 + vector3D_0 * (double_14 / 2.0 + num4 + num2 / 2.0);
		M8enn2uZIxM(model3DGroup_0, model3DGroup_1, point3D_1, vector3D_0, vector3D_1, vector3D_2, num, num2, material_0, material_1);
		Point3D point3D_2 = point3D_0 + vector3D_0 * (double_14 / 2.0 + 1.5);
		wB7nnfIoaoi(model3DGroup_0, point3D_2, vector3D_0, num * 1.05, num4, material_0);
		Point3D point3D_3 = point3D_0 - vector3D_0 * (double_14 / 2.0 + num3 + num4 + 5.0);
		wB7nnfIoaoi(model3DGroup_0, point3D_3, vector3D_0, double_15, double_16, material_0);
		Point3D point3D_4 = point3D_0 - vector3D_0 * (double_14 / 2.0 + 1.5);
		wB7nnfIoaoi(model3DGroup_0, point3D_4, vector3D_0, num * 1.05, num4, material_0);
		Point3D point3D_5 = point3D_0 - vector3D_0 * (double_14 / 2.0 + num4 + num3 / 2.0);
		M8enn2uZIxM(model3DGroup_0, model3DGroup_1, point3D_5, vector3D_0, vector3D_1, vector3D_2, num, num3, material_0, material_1);
	}

	private void M8enn2uZIxM(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, double double_13, double double_14, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			Vector3D vector3D = vector3D_1 * (double_13 * Math.Cos(num)) + vector3D_2 * (double_13 * Math.Sin(num));
			array[i] = point3D_0 + vector3D_0 * (double_14 / 2.0) + vector3D;
			array2[i] = point3D_0 - vector3D_0 * (double_14 / 2.0) + vector3D;
		}
		int count = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0 + vector3D_0 * (double_14 / 2.0));
		int count2 = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0 - vector3D_0 * (double_14 / 2.0));
		int count3 = meshGeometry3D.Positions.Count;
		for (int j = 0; j < 6; j++)
		{
			meshGeometry3D.Positions.Add(array[j]);
		}
		int count4 = meshGeometry3D.Positions.Count;
		for (int k = 0; k < 6; k++)
		{
			meshGeometry3D.Positions.Add(array2[k]);
		}
		for (int l = 0; l < 6; l++)
		{
			int num2 = (l + 1) % 6;
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count3 + l);
			meshGeometry3D.TriangleIndices.Add(count3 + num2);
			meshGeometry3D.TriangleIndices.Add(count2);
			meshGeometry3D.TriangleIndices.Add(count4 + num2);
			meshGeometry3D.TriangleIndices.Add(count4 + l);
			meshGeometry3D.TriangleIndices.Add(count3 + l);
			meshGeometry3D.TriangleIndices.Add(count4 + l);
			meshGeometry3D.TriangleIndices.Add(count4 + num2);
			meshGeometry3D.TriangleIndices.Add(count3 + l);
			meshGeometry3D.TriangleIndices.Add(count4 + num2);
			meshGeometry3D.TriangleIndices.Add(count3 + num2);
			mlbnnIxajHl(model3DGroup_1, array[l], array[num2], material_1);
			mlbnnIxajHl(model3DGroup_1, array2[l], array2[num2], material_1);
			mlbnnIxajHl(model3DGroup_1, array[l], array2[l], material_1);
		}
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0)
		{
			BackMaterial = material_0
		});
	}

	private void wB7nnfIoaoi(Model3DGroup model3DGroup_0, Point3D point3D_0, Vector3D vector3D_0, double double_13, double double_14, System.Windows.Media.Media3D.Material material_0, int int_0 = 12)
	{
		vector3D_0.Normalize();
		Vector3D vector = ((Math.Abs(vector3D_0.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
		Vector3D vector3D = Vector3D.CrossProduct(vector3D_0, vector);
		vector3D.Normalize();
		vector = Vector3D.CrossProduct(vector3D, vector3D_0);
		vector.Normalize();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D point3D = point3D_0 + vector3D_0 * double_14;
		int count = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0);
		int count2 = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D);
		int count3 = meshGeometry3D.Positions.Count;
		for (int i = 0; i < int_0; i++)
		{
			double num = (double)i * 2.0 * Math.PI / (double)int_0;
			Vector3D vector3D2 = vector3D * (double_13 * Math.Cos(num)) + vector * (double_13 * Math.Sin(num));
			meshGeometry3D.Positions.Add(point3D_0 + vector3D2);
		}
		int count4 = meshGeometry3D.Positions.Count;
		for (int j = 0; j < int_0; j++)
		{
			double num2 = (double)j * 2.0 * Math.PI / (double)int_0;
			Vector3D vector3D3 = vector3D * (double_13 * Math.Cos(num2)) + vector * (double_13 * Math.Sin(num2));
			meshGeometry3D.Positions.Add(point3D + vector3D3);
		}
		for (int k = 0; k < int_0; k++)
		{
			int num3 = (k + 1) % int_0;
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count3 + num3);
			meshGeometry3D.TriangleIndices.Add(count3 + k);
			meshGeometry3D.TriangleIndices.Add(count2);
			meshGeometry3D.TriangleIndices.Add(count4 + k);
			meshGeometry3D.TriangleIndices.Add(count4 + num3);
			meshGeometry3D.TriangleIndices.Add(count3 + k);
			meshGeometry3D.TriangleIndices.Add(count3 + num3);
			meshGeometry3D.TriangleIndices.Add(count4 + num3);
			meshGeometry3D.TriangleIndices.Add(count3 + k);
			meshGeometry3D.TriangleIndices.Add(count4 + num3);
			meshGeometry3D.TriangleIndices.Add(count4 + k);
		}
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0)
		{
			BackMaterial = material_0
		});
	}

	private void mlbnnIxajHl(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, System.Windows.Media.Media3D.Material material_0, double double_13 = 1.0)
	{
		Vector3D vector3D = point3D_1 - point3D_0;
		if (vector3D.Length >= 0.0001)
		{
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			double num = double_13 / 2.0;
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			Point3D[] array = new Point3D[8]
			{
				point3D_0 - vector3D2 * num - vector * num,
				point3D_0 + vector3D2 * num - vector * num,
				point3D_0 + vector3D2 * num + vector * num,
				point3D_0 - vector3D2 * num + vector * num,
				point3D_1 - vector3D2 * num - vector * num,
				point3D_1 + vector3D2 * num - vector * num,
				point3D_1 + vector3D2 * num + vector * num,
				point3D_1 - vector3D2 * num + vector * num
			};
			foreach (Point3D value in array)
			{
				meshGeometry3D.Positions.Add(value);
			}
			int[][] array2 = new int[4][]
			{
				new int[4] { 0, 1, 5, 4 },
				new int[4] { 1, 2, 6, 5 },
				new int[4] { 2, 3, 7, 6 },
				new int[4] { 3, 0, 4, 7 }
			};
			foreach (int[] array3 in array2)
			{
				meshGeometry3D.TriangleIndices.Add(array3[0]);
				meshGeometry3D.TriangleIndices.Add(array3[1]);
				meshGeometry3D.TriangleIndices.Add(array3[2]);
				meshGeometry3D.TriangleIndices.Add(array3[0]);
				meshGeometry3D.TriangleIndices.Add(array3[2]);
				meshGeometry3D.TriangleIndices.Add(array3[3]);
			}
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0));
		}
	}

	private static void KoGnny2ch5r(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_13 = 1.6)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(0.0, 1.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			vector3D *= double_13 / 2.0;
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			vector3D2 *= double_13 / 2.0;
			int count = meshGeometry3D_0.Positions.Count;
			meshGeometry3D_0.Positions.Add(point3D_0 - vector3D);
			meshGeometry3D_0.Positions.Add(point3D_0 + vector3D);
			meshGeometry3D_0.Positions.Add(point3D_1 + vector3D);
			meshGeometry3D_0.Positions.Add(point3D_1 - vector3D);
			meshGeometry3D_0.Positions.Add(point3D_0 - vector3D2);
			meshGeometry3D_0.Positions.Add(point3D_0 + vector3D2);
			meshGeometry3D_0.Positions.Add(point3D_1 + vector3D2);
			meshGeometry3D_0.Positions.Add(point3D_1 - vector3D2);
			int[] array = new int[24]
			{
				0, 1, 2, 0, 2, 3, 2, 1, 0, 3,
				2, 0, 4, 5, 6, 4, 6, 7, 6, 5,
				4, 7, 6, 4
			};
			foreach (int num in array)
			{
				meshGeometry3D_0.TriangleIndices.Add(count + num);
			}
		}
	}

	private List<double> TpTnnSn8CJy(string string_0, int int_0)
	{
		List<double> list = JbknnWHvpYv(string_0);
		if (list.Count == 0)
		{
			list.Add(60.0);
		}
		return list;
	}

	public static List<double> JbknnWHvpYv(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[3] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains('*'))
				{
					if (double.TryParse(text, out var result))
					{
						list.Add(result);
					}
					continue;
				}
				string[] array2 = text.Split('*');
				if (array2.Length == 2 && int.TryParse(array2[0], out var result2) && double.TryParse(array2[1], out var result3))
				{
					for (int j = 0; j < result2; j++)
					{
						list.Add(result3);
					}
				}
			}
			return list;
		}
		return list;
	}


	internal static bool hAOlfOhgpuCCANkdCosc()
	{
		return Stb5omhgdsg2PqsCq87A == null;
	}
}
