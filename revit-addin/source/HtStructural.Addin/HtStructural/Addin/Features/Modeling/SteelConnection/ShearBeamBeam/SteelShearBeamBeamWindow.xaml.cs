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

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ShearBeamBeam;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SteelShearBeamBeamWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera fTZzNM7326;
	private UIApplication AC9t4flSPa;

	private SteelShearBeamBeamHandler q0Gto7v8D0;

	private ExternalEvent ajmtkOVETA;

	private object PPatAmyq31;

	private object e77tFdNSZc;

	private bool xUQtYtgFNe;

	private double zKrtdBBxNP = 300.0;

	private double qqftpsKuQp = 300.0;

	private double byqttUV8tl = 15.0;

	private double ffItzRAqWg = 10.0;

	private double DhPzVb6Bgw = 300.0;

	private double a3wznUZxJ8 = 150.0;

	private double Mdvzsi4Vgi = 10.0;

	private double OXUzHGB2ru = 6.0;

	private double ushzU4cFDW;

	private double gtCzLvnYJE;

	private double dk2zCOejUk = 45.0;

	private double VGMziWKJH0 = 30.0;

	private double QvezelLUXw = 1000.0;

	private double Kifzl4f4u5;

	private double UdnzMO6eDa;

	private Point klSz97GuXQ;

	private bool OVlzxhxBld;

	private bool v2kzmAOKgC;

	private readonly List<ConnectionPreviewDimension> upozjrAhka = new List<ConnectionPreviewDimension>();

	private bool VVdzTuw443;

	internal static object OSOHcHhg0XFuJKTjXf4B;

	public SteelShearBeamBeamWindow(UIApplication uiapplication_1, SteelShearBeamBeamHandler steelShearBeamBeamHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		InitializeComponent();
		AC9t4flSPa = uiapplication_1;
		q0Gto7v8D0 = steelShearBeamBeamHandler_1;
		ajmtkOVETA = externalEvent_1;
		PPatAmyq31 = familyInstance_0;
		e77tFdNSZc = familyInstance_1;
		iqtppBGRnH();
		b4atL89NNP();
		v2kzmAOKgC = true;
		u20tfdJin0();
	}

	private void iqtppBGRnH()
	{
		try
		{
			((Selector)ConnectionTypeComboBox).SelectedIndex = 0;
			LocationCurve locationCurve = ((Element)PPatAmyq31).Location as LocationCurve;
			LocationCurve locationCurve2 = ((Element)e77tFdNSZc).Location as LocationCurve;
			XYZ xYZ = XYZ.Zero;
			if (locationCurve != null && locationCurve2 != null)
			{
				xYZ = kLltC3lCsr(locationCurve.Curve, locationCurve2.Curve);
			}
			XYZ xyz_ = ((locationCurve != null) ? (locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize() : XYZ.BasisX);
			(double, double, double, double, double, XYZ, XYZ, XYZ) tuple = SteelShearBeamBeamService.JfUsMOiZFbR(PPatAmyq31, xYZ, xyz_);
			zKrtdBBxNP = tuple.Item1;
			qqftpsKuQp = tuple.Item2;
			byqttUV8tl = tuple.Item3;
			ffItzRAqWg = tuple.Item4;
			XYZ xYZ2 = ((locationCurve2 != null) ? locationCurve2.Curve.GetEndPoint(0) : XYZ.Zero);
			XYZ xYZ3 = ((locationCurve2 == null) ? XYZ.Zero : locationCurve2.Curve.GetEndPoint(1));
			double num = xYZ2.DistanceTo(xYZ);
			double num2 = xYZ3.DistanceTo(xYZ);
			XYZ xyz_2 = ((num >= num2) ? xYZ3 : xYZ2);
			XYZ xyz_3 = ((num >= num2) ? (xYZ2 - xYZ3).Normalize() : (xYZ3 - xYZ2).Normalize());
			(DhPzVb6Bgw, a3wznUZxJ8, Mdvzsi4Vgi, OXUzHGB2ru, _, _, _, _) = SteelShearBeamBeamService.JfUsMOiZFbR(e77tFdNSZc, xyz_2, xyz_3);
			PrimaryNameTextBlock.Text = $"Dầm chính: {((Element)PPatAmyq31).Name} (ID: {((Element)PPatAmyq31).Id}) [H={Math.Round(zKrtdBBxNP)}x{Math.Round(qqftpsKuQp)}]";
			SecondaryNameTextBlock.Text = $"Dầm phụ: {((Element)e77tFdNSZc).Name} (ID: {((Element)e77tFdNSZc).Id}) [H={Math.Round(DhPzVb6Bgw)}x{Math.Round(a3wznUZxJ8)}]";
			bool flag = SteelElementProperties.GetSteelElementProperties((Element)PPatAmyq31) != null;
			bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)e77tFdNSZc) != null;
			if (!flag || !flag2)
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			sfTtVKljRO();
			uPKtnelDZh();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc tiet dien: ", ex);
		}
	}

	private void DQ9ptD3pZp(object sender, RoutedEventArgs e)
	{
		if (v2kzmAOKgC)
		{
			u20tfdJin0();
		}
	}

	private double KQQpzsBc6n(FamilyInstance familyInstance_0, double double_14)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = ((Element)familyInstance_0).get_Parameter(BuiltInParameter.Z_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				int num2 = parameter.AsInteger();
				if (num2 != 0)
				{
					if (num2 == 2)
					{
						num = double_14 / 2.0;
					}
				}
				else
				{
					num = (0.0 - double_14) / 2.0;
				}
			}
			Parameter parameter2 = null;
			string[] array = new string[4] { "z Offset Value", "z_OFFSET_VALUE", "z Offset", "Z Offset Value" };
			foreach (string name in array)
			{
				parameter2 = familyInstance_0.LookupParameter(name);
				if (parameter2 != null)
				{
					break;
				}
			}
			if (parameter2 != null && parameter2.HasValue)
			{
				num += parameter2.AsDouble() * 304.8;
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi doc vertical justification/offset: " + ex.Message);
		}
		return num;
	}

	private void sfTtVKljRO()
	{
		try
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			LocationCurve locationCurve = ((Element)PPatAmyq31).Location as LocationCurve;
			LocationCurve locationCurve2 = ((Element)e77tFdNSZc).Location as LocationCurve;
			if (locationCurve != null && locationCurve2 != null)
			{
				XYZ xYZ = (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0;
				XYZ endPoint = locationCurve2.Curve.GetEndPoint(0);
				XYZ endPoint2 = locationCurve2.Curve.GetEndPoint(1);
				XYZ source = new XYZ(xYZ.X, xYZ.Y, (endPoint.Z + endPoint2.Z) / 2.0);
				double num4 = endPoint.DistanceTo(source);
				double num5 = endPoint2.DistanceTo(source);
				XYZ xYZ2 = kLltC3lCsr(locationCurve.Curve, locationCurve2.Curve);
				double z = xYZ.Z;
				IntersectionResult intersectionResult = locationCurve.Curve.Project(xYZ2);
				if (intersectionResult != null)
				{
					z = intersectionResult.XYZPoint.Z;
				}
				num = (xYZ2.Z - z) * 304.8;
				num2 = KQQpzsBc6n((FamilyInstance)e77tFdNSZc, DhPzVb6Bgw);
				if (num4 >= num5)
				{
					Parameter parameter = null;
					string[] array = new string[3] { "End z Offset Value", "End Level Offset", "End_z_Offset_Value" };
					foreach (string name in array)
					{
						parameter = ((Element)e77tFdNSZc).LookupParameter(name);
						if (parameter != null)
						{
							break;
						}
					}
					if (parameter != null && parameter.HasValue)
					{
						num2 += parameter.AsDouble() * 304.8;
					}
				}
				else
				{
					Parameter parameter2 = null;
					string[] array = new string[3] { "Start z Offset Value", "Start Level Offset", "Start_z_Offset_Value" };
					foreach (string name2 in array)
					{
						parameter2 = ((Element)e77tFdNSZc).LookupParameter(name2);
						if (parameter2 != null)
						{
							break;
						}
					}
					if (parameter2 != null && parameter2.HasValue)
					{
						num2 += parameter2.AsDouble() * 304.8;
					}
				}
				num3 = KQQpzsBc6n((FamilyInstance)PPatAmyq31, zKrtdBBxNP);
			}
			gtCzLvnYJE = num + num2 - num3;
			LogHelper.Log($"CalculateRelativeZ: _relativeZ = {gtCzLvnYJE} mm");
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("CalculateRelativeZ that bai: " + ex.Message);
			gtCzLvnYJE = 0.0;
		}
	}

	private void uPKtnelDZh()
	{
		try
		{
			SteelShearBeamBeamConfig steelShearBeamBeamConfig = SteelShearBeamBeamConfigStorage.nwoTHIEdyKe((Element)e77tFdNSZc, ((Element)PPatAmyq31).Id.ToString());
			if (steelShearBeamBeamConfig == null)
			{
				steelShearBeamBeamConfig = SteelShearBeamBeamConfigStorage.btRTH8TTec6();
			}
			if (steelShearBeamBeamConfig != null)
			{
				QBItHN5x7t(steelShearBeamBeamConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh: ", ex);
		}
	}

	private void aXTtsGNGo6(object sender, RoutedEventArgs e)
	{
		if (v2kzmAOKgC)
		{
			u20tfdJin0();
		}
	}

	private void QBItHN5x7t(SteelShearBeamBeamConfig steelShearBeamBeamConfig_0)
	{
		if (steelShearBeamBeamConfig_0 == null)
		{
			return;
		}
		try
		{
			xUQtYtgFNe = true;
			((Selector)ConnectionTypeComboBox).SelectedIndex = 0;
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = steelShearBeamBeamConfig_0.PlateThickness.ToString();
			((System.Windows.Controls.TextBox)PlateWidthInsideTextBox).Text = steelShearBeamBeamConfig_0.PlateWidthInside.ToString();
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = steelShearBeamBeamConfig_0.PlateWidth.ToString();
			((System.Windows.Controls.TextBox)PlateLengthTextBox).Text = steelShearBeamBeamConfig_0.PlateLength.ToString();
			((System.Windows.Controls.TextBox)ExtTopTextBox).Text = steelShearBeamBeamConfig_0.ExtTop.ToString();
			((System.Windows.Controls.TextBox)ExtBottomTextBox).Text = steelShearBeamBeamConfig_0.ExtBottom.ToString();
			((System.Windows.Controls.TextBox)ClearanceTopTextBox).Text = steelShearBeamBeamConfig_0.ClearanceTop.ToString();
			((System.Windows.Controls.TextBox)ClearanceBottomTextBox).Text = steelShearBeamBeamConfig_0.ClearanceBottom.ToString();
			((System.Windows.Controls.TextBox)PlateChamferTextBox).Text = steelShearBeamBeamConfig_0.PlateChamfer.ToString();
			EYotMSI99s((System.Windows.Controls.ComboBox)BoltStandardComboBox, steelShearBeamBeamConfig_0.BoltStandard);
			EYotMSI99s((System.Windows.Controls.ComboBox)BoltGradeComboBox, steelShearBeamBeamConfig_0.BoltGrade);
			EYotMSI99s((System.Windows.Controls.ComboBox)BoltDiameterComboBox, steelShearBeamBeamConfig_0.BoltDiameter);
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = steelShearBeamBeamConfig_0.BoltGauge.ToString();
			((System.Windows.Controls.TextBox)BoltRowSpacingsTextBox).Text = steelShearBeamBeamConfig_0.BoltRowSpacingsText;
			((System.Windows.Controls.TextBox)BoltEdgeTopTextBox).Text = steelShearBeamBeamConfig_0.BoltEdgeTop.ToString();
			((System.Windows.Controls.TextBox)BoltColumnsTextBox).Text = steelShearBeamBeamConfig_0.BoltColumns.ToString();
			((System.Windows.Controls.TextBox)BoltColumnSpacingTextBox).Text = steelShearBeamBeamConfig_0.BoltColumnSpacing.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked = steelShearBeamBeamConfig_0.IsInverted;
			((System.Windows.Controls.TextBox)NotchLengthTextBox).Text = steelShearBeamBeamConfig_0.NotchLength.ToString();
			((System.Windows.Controls.TextBox)NotchDepthTextBox).Text = steelShearBeamBeamConfig_0.NotchDepth.ToString();
			((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text = steelShearBeamBeamConfig_0.WeldThicknessWeb.ToString();
			((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text = steelShearBeamBeamConfig_0.WeldThicknessFlange.ToString();
			if (steelShearBeamBeamConfig_0.IsBuiltUpSection)
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			if (!steelShearBeamBeamConfig_0.IsPlateOnRightSide)
			{
				((System.Windows.Controls.Primitives.ToggleButton)PlateLeftRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)PlateRightRadio).IsChecked = true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi dien thong so UI: ", ex);
		}
		finally
		{
			xUQtYtgFNe = false;
		}
	}

	private SteelShearBeamBeamConfig ARLtUrL1tB()
	{
		string text = ((System.Windows.Controls.TextBox)BoltRowSpacingsTextBox).Text.Trim();
		int boltRows = Math.Max(1, uq9tEbI1I1(text).Count + 1);
		SteelShearBeamBeamConfig steelShearBeamBeamConfig = new SteelShearBeamBeamConfig
		{
			PrimaryId = ((Element)PPatAmyq31).Id.ToString(),
			SecondaryId = ((Element)e77tFdNSZc).Id.ToString(),
			ConnectionType = (BeamBeamShearConnectionType)((Selector)ConnectionTypeComboBox).SelectedIndex,
			PlateThickness = w4hte2NCRT((System.Windows.Controls.TextBox)PlateThicknessTextBox, 10.0),
			PlateWidthInside = w4hte2NCRT((System.Windows.Controls.TextBox)PlateWidthInsideTextBox, 0.0),
			PlateWidth = w4hte2NCRT((System.Windows.Controls.TextBox)PlateWidthTextBox, 100.0),
			PlateLength = w4hte2NCRT((System.Windows.Controls.TextBox)PlateLengthTextBox, 200.0),
			ExtTop = w4hte2NCRT((System.Windows.Controls.TextBox)ExtTopTextBox, 10.0),
			ExtBottom = w4hte2NCRT((System.Windows.Controls.TextBox)ExtBottomTextBox, 10.0),
			ClearanceTop = w4hte2NCRT((System.Windows.Controls.TextBox)ClearanceTopTextBox, 0.0),
			ClearanceBottom = w4hte2NCRT((System.Windows.Controls.TextBox)ClearanceBottomTextBox, 0.0),
			PlateChamfer = w4hte2NCRT((System.Windows.Controls.TextBox)PlateChamferTextBox, 15.0),
			IsPlateOnRightSide = (((System.Windows.Controls.Primitives.ToggleButton)PlateRightRadio).IsChecked == true)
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
			if (content != null)
			{
				obj2 = content.ToString();
				if (obj2 != null)
				{
					goto IL_0190;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		obj2 = "ASTM A325";
		goto IL_0190;
		IL_0190:
		steelShearBeamBeamConfig.BoltStandard = (string)obj2;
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
					goto IL_01b2;
				}
			}
		}
		obj4 = "8.8";
		goto IL_01b2;
		IL_0218:
		object obj5;
		steelShearBeamBeamConfig.BoltDiameter = (string)obj5;
		steelShearBeamBeamConfig.BoltGauge = w4hte2NCRT((System.Windows.Controls.TextBox)BoltGaugeTextBox, 50.0);
		steelShearBeamBeamConfig.BoltRows = boltRows;
		steelShearBeamBeamConfig.BoltRowSpacingsText = text;
		steelShearBeamBeamConfig.BoltEdgeTop = w4hte2NCRT((System.Windows.Controls.TextBox)BoltEdgeTopTextBox, 40.0);
		steelShearBeamBeamConfig.BoltColumns = DUJtlFwOsl((System.Windows.Controls.TextBox)BoltColumnsTextBox, 1);
		steelShearBeamBeamConfig.BoltColumnSpacing = w4hte2NCRT((System.Windows.Controls.TextBox)BoltColumnSpacingTextBox, 50.0);
		steelShearBeamBeamConfig.IsInverted = ((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked == true;
		steelShearBeamBeamConfig.NotchLength = w4hte2NCRT((System.Windows.Controls.TextBox)NotchLengthTextBox, 100.0);
		steelShearBeamBeamConfig.NotchDepth = w4hte2NCRT((System.Windows.Controls.TextBox)NotchDepthTextBox, 40.0);
		steelShearBeamBeamConfig.WeldThicknessWeb = w4hte2NCRT((System.Windows.Controls.TextBox)WeldThicknessWebTextBox, 6.0);
		steelShearBeamBeamConfig.WeldThicknessFlange = w4hte2NCRT((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox, 8.0);
		steelShearBeamBeamConfig.IsBuiltUpSection = ((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked == true;
		return steelShearBeamBeamConfig;
		IL_01b2:
		steelShearBeamBeamConfig.BoltGrade = (string)obj4;
		ComboBoxItem obj6 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
		if (obj6 != null)
		{
			object content3 = obj6.Content;
			if (content3 != null)
			{
				obj5 = content3.ToString();
				if (obj5 != null)
				{
					goto IL_0218;
				}
			}
			else
			{
				obj5 = null;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "M20";
		goto IL_0218;
	}

	private void b4atL89NNP()
	{
		try
		{
			xUQtYtgFNe = true;
			((ItemsControl)PresetComboBox).Items.Clear();
			foreach (string item in SteelShearBeamBeamConfigStorage.Sg9THO4btOE())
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
			xUQtYtgFNe = false;
		}
	}

	private XYZ kLltC3lCsr(Curve curve_0, Curve curve_1)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		XYZ endPoint3 = curve_1.GetEndPoint(0);
		XYZ endPoint4 = curve_1.GetEndPoint(1);
		double x = endPoint.X;
		double y = endPoint.Y;
		double x2 = endPoint2.X;
		double y2 = endPoint2.Y;
		double x3 = endPoint3.X;
		double y3 = endPoint3.Y;
		double x4 = endPoint4.X;
		double y4 = endPoint4.Y;
		double num = (x - x2) * (y3 - y4) - (y - y2) * (x3 - x4);
		if (Math.Abs(num) <= 1E-06)
		{
			XYZ source = (endPoint + endPoint2) / 2.0;
			XYZ xYZ = ((endPoint3.DistanceTo(source) >= endPoint4.DistanceTo(source)) ? endPoint4 : endPoint3);
			IntersectionResult intersectionResult = curve_0.Project(xYZ);
			if (intersectionResult == null)
			{
				return xYZ;
			}
			return intersectionResult.XYZPoint;
		}
		double num2 = ((x * y2 - y * x2) * (x3 - x4) - (x - x2) * (x3 * y4 - y3 * x4)) / num;
		double num3 = ((x * y2 - y * x2) * (y3 - y4) - (y - y2) * (x3 * y4 - y3 * x4)) / num;
		double num4 = x4 - x3;
		double num5 = y4 - y3;
		double num6 = 0.0;
		num6 = ((Math.Abs(num4) > Math.Abs(num5)) ? ((num2 - x3) / num4) : ((num3 - y3) / num5));
		XYZ xYZ2 = endPoint4 - endPoint3;
		return endPoint3 + num6 * xYZ2;
	}

	private double? nTOti2gFlU(FamilySymbol familySymbol_0, string[] string_0)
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

	private double w4hte2NCRT(System.Windows.Controls.TextBox textBox_0, double double_14)
	{
		if (double.TryParse(textBox_0.Text, out var result))
		{
			return result;
		}
		return double_14;
	}

	private int DUJtlFwOsl(System.Windows.Controls.TextBox textBox_0, int int_0)
	{
		if (int.TryParse(textBox_0.Text, out var result))
		{
			return result;
		}
		return int_0;
	}

	private void EYotMSI99s(System.Windows.Controls.ComboBox comboBox_0, string string_0)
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

	private void UNct9QQVCG(object sender, SelectionChangedEventArgs e)
	{
		if (TabMenuListBox != null && PlatePanel != null && BoltPanel != null && NotchPanel != null && WeldPanel != null)
		{
			((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)NotchPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Collapsed;
			switch (((Selector)TabMenuListBox).SelectedIndex)
			{
			case 2:
				((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 1:
				((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 0:
				((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Visible;
				break;
			}
		}
	}

	private void OGntxYvD6U(object sender, SelectionChangedEventArgs e)
	{
		if (ConnectionTypeComboBox != null && NotchPanel != null && NotchWarningTextBlock != null)
		{
			if (((Selector)ConnectionTypeComboBox).SelectedIndex != 0)
			{
				NotchWarningTextBlock.Text = "* Lưu ý: Không áp dụng vát Notch đối với phương án B (Shear End Plate).";
				NotchWarningTextBlock.Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 140, 0));
			}
			else
			{
				NotchWarningTextBlock.Text = "* Phương án A (Fin Plate) hỗ trợ vát đầu dầm (Notch) cánh trên để tránh va chạm cánh dầm chính.";
				NotchWarningTextBlock.Foreground = Brushes.LightGreen;
			}
			u20tfdJin0();
		}
	}

	private void h8etmxAebv(object sender, SelectionChangedEventArgs e)
	{
		if (xUQtYtgFNe)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			SteelShearBeamBeamConfig steelShearBeamBeamConfig = SteelShearBeamBeamConfigStorage.eJqTH7o3g6d(text);
			if (steelShearBeamBeamConfig != null)
			{
				QBItHN5x7t(steelShearBeamBeamConfig);
				u20tfdJin0();
			}
		}
	}

	private void qkrtjwoR1c(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Vui long nhap ten preset muon luu.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SteelShearBeamBeamConfig object_ = ARLtUrL1tB();
		SteelShearBeamBeamConfigStorage.vrTTHuQihCs(text, object_);
		b4atL89NNP();
		EYotMSI99s((System.Windows.Controls.ComboBox)PresetComboBox, text);
		NewPresetNameTextBox.Text = "";
		MessageBox.Show("Da luu preset thanh cong!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void gYRtNjVsTd(object sender, RoutedEventArgs e)
	{
		string text = ((Selector)PresetComboBox).SelectedItem?.ToString();
		if (!string.IsNullOrEmpty(text) && MessageBox.Show("Ban co thuc su muon xoa preset '" + text + "'?", "HtStructural", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SteelShearBeamBeamConfigStorage.DxkTH16s75B(text);
			b4atL89NNP();
			u20tfdJin0();
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (v2kzmAOKgC)
		{
			u20tfdJin0();
		}
	}

	private void XTNtcwBgKi(object sender, SelectionChangedEventArgs e)
	{
		if (v2kzmAOKgC)
		{
			u20tfdJin0();
		}
	}

	private void MmftTSy21T(object sender, RoutedEventArgs e)
	{
		if (v2kzmAOKgC)
		{
			u20tfdJin0();
		}
	}

	private void xMVt3hLQ99(object sender, RoutedEventArgs e)
	{
		u20tfdJin0();
	}

	private void bqStZqyu44(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (v2kzmAOKgC)
		{
			if (TransparencyText != null)
			{
				TransparencyText.Text = $"Trong suốt: {Math.Round(((RangeBase)TransparencySlider).Value)}%";
			}
			u20tfdJin0();
		}
	}

	private void sastPUFTwd(object sender, RoutedEventArgs e)
	{
		dk2zCOejUk = 45.0;
		VGMziWKJH0 = 30.0;
		Kifzl4f4u5 = 0.0;
		UdnzMO6eDa = 0.0;
		xdetyRB9iQ();
	}

	private void RK6tRK8Bw0(object sender, RoutedEventArgs e)
	{
		dk2zCOejUk = 0.0;
		VGMziWKJH0 = 0.0;
		Kifzl4f4u5 = 0.0;
		UdnzMO6eDa = 0.0;
		xdetyRB9iQ();
	}

	private void OrCtJJQo79(object sender, RoutedEventArgs e)
	{
		dk2zCOejUk = 90.0;
		VGMziWKJH0 = 0.0;
		Kifzl4f4u5 = 0.0;
		UdnzMO6eDa = 0.0;
		xdetyRB9iQ();
	}

	private void O4FtDem19x(object sender, RoutedEventArgs e)
	{
		dk2zCOejUk = 0.0;
		VGMziWKJH0 = 89.9;
		Kifzl4f4u5 = 0.0;
		UdnzMO6eDa = 0.0;
		xdetyRB9iQ();
	}

	private void fGWtbAivhq(object sender, RoutedEventArgs e)
	{
		dk2zCOejUk = 45.0;
		VGMziWKJH0 = 30.0;
		QvezelLUXw = 1000.0;
		Kifzl4f4u5 = 0.0;
		UdnzMO6eDa = 0.0;
		xdetyRB9iQ();
	}

	private void OY5tvnVc6o(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			QvezelLUXw = Math.Min(6000.0, QvezelLUXw * 1.1);
		}
		else
		{
			QvezelLUXw = Math.Max(150.0, QvezelLUXw * 0.9);
		}
		xdetyRB9iQ();
	}

	private void dp1tBQfp73(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		OVlzxhxBld = true;
		klSz97GuXQ = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void JY3tG42FKX(object sender, MouseButtonEventArgs e)
	{
		OVlzxhxBld = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void gkTthfAgwc(object sender, MouseEventArgs e)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (OVlzxhxBld)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num = position.X - klSz97GuXQ.X;
			double num2 = position.Y - klSz97GuXQ.Y;
			klSz97GuXQ = position;
			if (!Keyboard.IsKeyDown((Key)118) && !Keyboard.IsKeyDown((Key)119) && e.MiddleButton != MouseButtonState.Pressed)
			{
				dk2zCOejUk = (dk2zCOejUk - num * 0.5) % 360.0;
				VGMziWKJH0 = Math.Max(-85.0, Math.Min(85.0, VGMziWKJH0 - num2 * 0.5));
			}
			else
			{
				Kifzl4f4u5 += num * 1.5;
				UdnzMO6eDa += num2 * 1.5;
			}
			xdetyRB9iQ();
		}
	}

	private void KSVtwfsOvk(object sender, SizeChangedEventArgs e)
	{
		u20tfdJin0();
	}

	public void VhPtQHSvIA()
	{
		Hide();
		MessageBox.Show("Vui long thuc thi lai command tren Ribbon de chon lai cau kien.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		Close();
	}

	private void QFft68YE0C(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void UgatraI4he(object sender, RoutedEventArgs e)
	{
		VhPtQHSvIA();
	}

	private void GQ6tXNmuNO(object sender, RoutedEventArgs e)
	{
		uPKtnelDZh();
		u20tfdJin0();
		MessageBox.Show("Da sao chep cau hinh luu tren dam phu vao UI!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void UXWt0ZgEkc(object sender, RoutedEventArgs e)
	{
		SteelShearBeamBeamConfig yXxTAePX5wB = ARLtUrL1tB();
		SteelShearBeamBeamConfigStorage.NWQTHWEbmXy(yXxTAePX5wB);
		q0Gto7v8D0.smlTLyVhUk((UIApplication app) =>
		{
			Document document = app.ActiveUIDocument.Document;
			SteelShearBeamBeamConfig steelShearBeamBeamConfig = SteelShearBeamBeamConfigStorage.nwoTHIEdyKe((Element)e77tFdNSZc, ((Element)PPatAmyq31).Id.ToString());
			object obj;
			if (steelShearBeamBeamConfig == null)
			{
				obj = null;
			}
			else
			{
				obj = steelShearBeamBeamConfig.CreatedHandles;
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
			if (!(bool_ = yXxTAePX5wB.IsBuiltUpSection))
			{
				bool flag = SteelElementProperties.GetSteelElementProperties((Element)PPatAmyq31) != null;
				bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)e77tFdNSZc) != null;
				if (!flag || !flag2)
				{
					bool_ = true;
				}
			}
			if (!SteelShearBeamBeamService.UPDsMyPE3W8(document, PPatAmyq31, e77tFdNSZc, yXxTAePX5wB, list_, out var list_2, bool_))
			{
				MessageBox.Show("Dựng hình liên kết chịu cắt thất bại: " + SteelShearBeamBeamService.LastErrorMessage, "HtStructural", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else
			{
				yXxTAePX5wB.CreatedHandles = list_2;
				SteelShearBeamBeamConfigStorage.FJATHfxCY1y((Element)e77tFdNSZc, yXxTAePX5wB);
				MessageBox.Show("Đã dựng hình liên kết chịu cắt thành công!", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		});
		ajmtkOVETA.Raise();
	}

	private void b4ft20t1rN(object sender, RoutedEventArgs e)
	{
		SteelShearBeamBeamConfig icvTA9OrlAv = ARLtUrL1tB();
		Hide();
		try
		{
			UIDocument activeUIDocument = AC9t4flSPa.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			SelectionPromptBanner.Show("Dựng Hàng Loạt", "Quét chọn nhiều dầm phụ cần tạo liên kết chịu cắt...");
			IList<Autodesk.Revit.DB.Reference> rXRTAxbpPVJ = activeUIDocument.Selection.PickObjects(ObjectType.Element, new ShearSecondaryBeamSelectionFilter(((Element)PPatAmyq31).Id), "Quét chọn các dầm phụ chịu cắt.");
			if (rXRTAxbpPVJ == null || rXRTAxbpPVJ.Count == 0)
			{
				Show();
				return;
			}
			q0Gto7v8D0.smlTLyVhUk((UIApplication app) =>
			{
				Document document = app.ActiveUIDocument.Document;
				int num = 0;
				int num2 = 0;
				foreach (Autodesk.Revit.DB.Reference item in rXRTAxbpPVJ)
				{
					if (!(document.GetElement(item) is FamilyInstance familyInstance))
					{
						continue;
					}
					SteelShearBeamBeamConfig steelShearBeamBeamConfig = SteelShearBeamBeamConfigStorage.nwoTHIEdyKe(familyInstance, ((Element)PPatAmyq31).Id.ToString());
					object obj;
					if (steelShearBeamBeamConfig == null)
					{
						obj = null;
					}
					else
					{
						obj = steelShearBeamBeamConfig.CreatedHandles;
						if (obj != null)
						{
							goto IL_006a;
						}
					}
					obj = new List<string>();
					goto IL_006a;
					IL_006a:
					List<string> list_ = (List<string>)obj;
					bool bool_;
					if (!(bool_ = icvTA9OrlAv.IsBuiltUpSection))
					{
						bool flag = SteelElementProperties.GetSteelElementProperties((Element)PPatAmyq31) != null;
						bool flag2 = SteelElementProperties.GetSteelElementProperties(familyInstance) != null;
						if (!flag || !flag2)
						{
							bool_ = true;
						}
					}
					if (!SteelShearBeamBeamService.UPDsMyPE3W8(document, PPatAmyq31, familyInstance, icvTA9OrlAv, list_, out var list_2, bool_))
					{
						num2++;
					}
					else
					{
						SteelShearBeamBeamConfig steelShearBeamBeamConfig_ = new SteelShearBeamBeamConfig
						{
							PrimaryId = ((Element)PPatAmyq31).Id.ToString(),
							SecondaryId = familyInstance.Id.ToString(),
							ConnectionType = icvTA9OrlAv.ConnectionType,
							PlateThickness = icvTA9OrlAv.PlateThickness,
							PlateWidthInside = icvTA9OrlAv.PlateWidthInside,
							PlateWidth = icvTA9OrlAv.PlateWidth,
							PlateLength = icvTA9OrlAv.PlateLength,
							ExtTop = icvTA9OrlAv.ExtTop,
							ExtBottom = icvTA9OrlAv.ExtBottom,
							ClearanceTop = icvTA9OrlAv.ClearanceTop,
							ClearanceBottom = icvTA9OrlAv.ClearanceBottom,
							PlateChamfer = icvTA9OrlAv.PlateChamfer,
							BoltStandard = icvTA9OrlAv.BoltStandard,
							BoltGrade = icvTA9OrlAv.BoltGrade,
							BoltDiameter = icvTA9OrlAv.BoltDiameter,
							BoltGauge = icvTA9OrlAv.BoltGauge,
							BoltRows = icvTA9OrlAv.BoltRows,
							BoltRowSpacingsText = icvTA9OrlAv.BoltRowSpacingsText,
							BoltEdgeTop = icvTA9OrlAv.BoltEdgeTop,
							BoltColumns = icvTA9OrlAv.BoltColumns,
							BoltColumnSpacing = icvTA9OrlAv.BoltColumnSpacing,
							IsInverted = icvTA9OrlAv.IsInverted,
							NotchLength = icvTA9OrlAv.NotchLength,
							NotchDepth = icvTA9OrlAv.NotchDepth,
							WeldThicknessWeb = icvTA9OrlAv.WeldThicknessWeb,
							WeldThicknessFlange = icvTA9OrlAv.WeldThicknessFlange,
							IsBuiltUpSection = icvTA9OrlAv.IsBuiltUpSection,
							CreatedHandles = list_2
						};
						SteelShearBeamBeamConfigStorage.FJATHfxCY1y(familyInstance, steelShearBeamBeamConfig_);
						num++;
					}
				}
				MessageBox.Show($"Hoàn tất dựng hàng loạt liên kết chịu cắt:\n- Thành công: {num}\n- Thất bại: {num2}", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			});
			ajmtkOVETA.Raise();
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

	private void u20tfdJin0()
	{
		if (v2kzmAOKgC && AbEzcobbeN != null)
		{
			SteelShearBeamBeamConfig steelShearBeamBeamConfig = ARLtUrL1tB();
			if (steelShearBeamBeamConfig != null)
			{
				sYotIOVCJw(steelShearBeamBeamConfig);
			}
		}
	}

	private void sYotIOVCJw(SteelShearBeamBeamConfig steelShearBeamBeamConfig_0)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		if (steelShearBeamBeamConfig_0 == null || AbEzcobbeN == null)
		{
			return;
		}
		if (PreviewTitleTextBlock != null)
		{
			PreviewTitleTextBlock.Text = "BẢN VẼ PHÁC HỌA LIÊN KẾT CHỊU CẮT DẦM - DẦM (PHỐI CẢNH 3D)";
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(110, 110, 110)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), new Vector3D(-1.0, 1.0, -1.5)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(140, 140, 150), new Vector3D(1.0, -1.0, 1.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(90, 90, 100), new Vector3D(0.0, 0.0, -1.0)));
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		DiffuseMaterial material_ = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 37, 99, 235)));
		DiffuseMaterial material_2 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 220, 38, 38)));
		DiffuseMaterial material_3 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, 51, 65, 85)));
		DiffuseMaterial material_4 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(217, 119, 6)));
		EmissiveMaterial emissiveMaterial = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)));
		Model3DGroup model3DGroup2 = new Model3DGroup();
		Model3DGroup model3DGroup3 = new Model3DGroup();
		Model3DGroup model3DGroup4 = new Model3DGroup();
		Model3DGroup model3DGroup5 = new Model3DGroup();
		Model3DGroup model3DGroup6 = new Model3DGroup();
		double num2 = zKrtdBBxNP;
		double num3 = qqftpsKuQp;
		double num4 = byqttUV8tl;
		double num5 = ffItzRAqWg;
		ihft14XqTk(model3DGroup2, -400.0, 400.0, (0.0 - num3) / 2.0, num3 / 2.0, num2 / 2.0 - num4, num2 / 2.0, material_);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, (0.0 - num3) / 2.0, num2 / 2.0), new Point3D(400.0, (0.0 - num3) / 2.0, num2 / 2.0), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, num3 / 2.0, num2 / 2.0), new Point3D(400.0, num3 / 2.0, num2 / 2.0), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, (0.0 - num3) / 2.0, num2 / 2.0 - num4), new Point3D(400.0, (0.0 - num3) / 2.0, num2 / 2.0 - num4), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, num3 / 2.0, num2 / 2.0 - num4), new Point3D(400.0, num3 / 2.0, num2 / 2.0 - num4), emissiveMaterial);
		ihft14XqTk(model3DGroup2, -400.0, 400.0, (0.0 - num3) / 2.0, num3 / 2.0, (0.0 - num2) / 2.0, (0.0 - num2) / 2.0 + num4, material_);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, (0.0 - num3) / 2.0, (0.0 - num2) / 2.0), new Point3D(400.0, (0.0 - num3) / 2.0, (0.0 - num2) / 2.0), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, num3 / 2.0, (0.0 - num2) / 2.0), new Point3D(400.0, num3 / 2.0, (0.0 - num2) / 2.0), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, (0.0 - num3) / 2.0, (0.0 - num2) / 2.0 + num4), new Point3D(400.0, (0.0 - num3) / 2.0, (0.0 - num2) / 2.0 + num4), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(-400.0, num3 / 2.0, (0.0 - num2) / 2.0 + num4), new Point3D(400.0, num3 / 2.0, (0.0 - num2) / 2.0 + num4), emissiveMaterial);
		ihft14XqTk(model3DGroup2, -400.0, 400.0, (0.0 - num5) / 2.0, num5 / 2.0, (0.0 - num2) / 2.0 + num4, num2 / 2.0 - num4, material_);
		double num6 = num3 / 2.0 + 10.0;
		double num7 = num6 + 350.0;
		double dhPzVb6Bgw = DhPzVb6Bgw;
		double num8 = a3wznUZxJ8;
		double mdvzsi4Vgi = Mdvzsi4Vgi;
		double oXUzHGB2ru = OXUzHGB2ru;
		ihft14XqTk(model3DGroup3, (0.0 - num8) / 2.0, num8 / 2.0, num6, num7, dhPzVb6Bgw / 2.0 - mdvzsi4Vgi + gtCzLvnYJE, dhPzVb6Bgw / 2.0 + gtCzLvnYJE, material_2);
		nWetgxCg42(model3DGroup6, new Point3D((0.0 - num8) / 2.0, num6, dhPzVb6Bgw / 2.0 + gtCzLvnYJE), new Point3D((0.0 - num8) / 2.0, num7, dhPzVb6Bgw / 2.0 + gtCzLvnYJE), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(num8 / 2.0, num6, dhPzVb6Bgw / 2.0 + gtCzLvnYJE), new Point3D(num8 / 2.0, num7, dhPzVb6Bgw / 2.0 + gtCzLvnYJE), emissiveMaterial);
		ihft14XqTk(model3DGroup3, (0.0 - num8) / 2.0, num8 / 2.0, num6, num7, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE, (0.0 - dhPzVb6Bgw) / 2.0 + mdvzsi4Vgi + gtCzLvnYJE, material_2);
		nWetgxCg42(model3DGroup6, new Point3D((0.0 - num8) / 2.0, num6, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE), new Point3D((0.0 - num8) / 2.0, num7, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE), emissiveMaterial);
		nWetgxCg42(model3DGroup6, new Point3D(num8 / 2.0, num6, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE), new Point3D(num8 / 2.0, num7, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE), emissiveMaterial);
		ihft14XqTk(model3DGroup3, (0.0 - oXUzHGB2ru) / 2.0, oXUzHGB2ru / 2.0, num6, num7, (0.0 - dhPzVb6Bgw) / 2.0 + mdvzsi4Vgi + gtCzLvnYJE, dhPzVb6Bgw / 2.0 - mdvzsi4Vgi + gtCzLvnYJE, material_2);
		double num9 = num2 - 2.0 * num4;
		double num10 = num9 / 2.0;
		double num11 = (0.0 - num9) / 2.0;
		double plateLength = steelShearBeamBeamConfig_0.PlateLength;
		double num12 = (steelShearBeamBeamConfig_0.ExtTop - steelShearBeamBeamConfig_0.ExtBottom) / 2.0;
		double num13 = plateLength / 2.0 + num12 + gtCzLvnYJE;
		double num14 = (0.0 - plateLength) / 2.0 + num12 + gtCzLvnYJE;
		double num15 = num5 / 2.0;
		double num16 = steelShearBeamBeamConfig_0.PlateWidthInside;
		if (num16 <= 0.0)
		{
			num16 = (num3 - num5) / 2.0;
		}
		double num17 = num16 + steelShearBeamBeamConfig_0.PlateWidth;
		double num18 = num15 + num17;
		double num19 = num15 + num16;
		double num20 = (steelShearBeamBeamConfig_0.IsPlateOnRightSide ? 1.0 : (-1.0));
		double num21 = ((num20 <= 0.0) ? ((0.0 - oXUzHGB2ru) / 2.0 - steelShearBeamBeamConfig_0.PlateThickness) : (oXUzHGB2ru / 2.0));
		double num22 = ((num20 <= 0.0) ? ((0.0 - oXUzHGB2ru) / 2.0) : (oXUzHGB2ru / 2.0 + steelShearBeamBeamConfig_0.PlateThickness));
		double plateThickness = steelShearBeamBeamConfig_0.PlateThickness;
		double num23 = Math.Max(0.0, Math.Min(steelShearBeamBeamConfig_0.PlateChamfer, Math.Min(steelShearBeamBeamConfig_0.PlateWidth, plateLength) / 3.0));
		if (!(num19 <= num15))
		{
			double num24 = Math.Min(num19, num18);
			ihft14XqTk(model3DGroup4, num21, num22, num15, num24, num11, num10, material_3);
			double x = ((num20 <= 0.0) ? num21 : num22);
			nWetgxCg42(model3DGroup6, new Point3D(x, num15, num10), new Point3D(x, num24, num10), emissiveMaterial);
			nWetgxCg42(model3DGroup6, new Point3D(x, num15, num11), new Point3D(x, num24, num11), emissiveMaterial);
		}
		if (num18 > num19)
		{
			double num25 = Math.Max(num19, num15);
			List<Point> list = new List<Point>();
			if (!(num23 > 0.0))
			{
				list.Add(new Point(num25, num14));
				list.Add(new Point(num18, num14));
				list.Add(new Point(num18, num13));
				list.Add(new Point(num25, num13));
			}
			else
			{
				list.Add(new Point(num25, num14));
				list.Add(new Point(num18 - num23, num14));
				list.Add(new Point(num18, num14 + num23));
				list.Add(new Point(num18, num13 - num23));
				list.Add(new Point(num18 - num23, num13));
				list.Add(new Point(num25, num13));
			}
			Point3D point3D_ = new Point3D((num21 + num22) / 2.0, 0.0, 0.0);
			wiatuD4wIT(model3DGroup4, model3DGroup6, list, plateThickness, point3D_, new Vector3D(0.0, 1.0, 0.0), new Vector3D(0.0, 0.0, 1.0), new Vector3D(num20, 0.0, 0.0), material_3, emissiveMaterial);
		}
		List<double> list2 = oKGtKXIciO(steelShearBeamBeamConfig_0.BoltRowSpacingsText, steelShearBeamBeamConfig_0.BoltRows);
		double double_ = 20.0;
		if (double.TryParse(steelShearBeamBeamConfig_0.BoltDiameter?.Replace("M", ""), out var result))
		{
			double_ = result;
		}
		double double_2 = steelShearBeamBeamConfig_0.PlateThickness + oXUzHGB2ru;
		for (int i = 0; i < steelShearBeamBeamConfig_0.BoltColumns; i++)
		{
			double num26 = num13 - steelShearBeamBeamConfig_0.BoltEdgeTop;
			double y = num18 - (steelShearBeamBeamConfig_0.BoltGauge + (double)i * steelShearBeamBeamConfig_0.BoltColumnSpacing);
			for (int j = 0; j < steelShearBeamBeamConfig_0.BoltRows; j++)
			{
				double z = num26;
				double x2 = (num21 + num22) / 2.0;
				I9Dt752XYS(model3DGroup5, model3DGroup6, new Point3D(x2, y, z), new Vector3D(num20, 0.0, 0.0), new Vector3D(0.0, 1.0, 0.0), new Vector3D(0.0, 0.0, 1.0), double_, double_2, material_4, emissiveMaterial);
				if (j < steelShearBeamBeamConfig_0.BoltRows - 1)
				{
					double num27;
					if (j < list2.Count)
					{
						num27 = list2[j];
					}
					else
					{
						num27 = ((list2.Count > 0) ? list2.Last() : 60.0);
					}
					num26 -= num27;
				}
			}
		}
		upozjrAhka.Clear();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
		{
			if (steelShearBeamBeamConfig_0.BoltRows > 0)
			{
				double num28 = num13 - steelShearBeamBeamConfig_0.BoltEdgeTop;
				xwItWKg3xe(point3D_1: new Point3D(num22, num18, num13), point3D_0: new Point3D(num22, num18, num28), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(0.0, 1.0, 0.0), double_14: 55.0, string_0: $"e1 = {Math.Round(steelShearBeamBeamConfig_0.BoltEdgeTop)}");
				if (steelShearBeamBeamConfig_0.BoltRows > 1)
				{
					double num29 = num28;
					for (int k = 0; k < steelShearBeamBeamConfig_0.BoltRows - 1; k++)
					{
						double num30;
						if (k < list2.Count)
						{
							num30 = list2[k];
						}
						else
						{
							num30 = ((list2.Count <= 0) ? 60.0 : list2.Last());
						}
						double num31 = num29 - num30;
						xwItWKg3xe(point3D_1: new Point3D(num22, num18, num29), point3D_0: new Point3D(num22, num18, num31), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(0.0, 1.0, 0.0), double_14: 55.0, string_0: $"{Math.Round(num30)}");
						num29 = num31;
					}
				}
			}
			Point3D point3D_2 = new Point3D(num22, num18, num13);
			xwItWKg3xe(point3D_0: new Point3D(num22, num18, num14), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, point3D_1: point3D_2, vector3D_0: new Vector3D(0.0, 1.0, 0.0), double_14: 120.0, string_0: $"Lp = {Math.Round(plateLength)}");
			if (!(steelShearBeamBeamConfig_0.BoltGauge <= 5.0))
			{
				xwItWKg3xe(point3D_0: new Point3D(num22, num18 - steelShearBeamBeamConfig_0.BoltGauge, num13), point3D_1: new Point3D(num22, num18, num13), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_14: 55.0, string_0: $"g = {steelShearBeamBeamConfig_0.BoltGauge}");
			}
			xwItWKg3xe(point3D_0: new Point3D(num22, num15 + num16, num13), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, point3D_1: point3D_2, vector3D_0: new Vector3D(0.0, 0.0, 1.0), double_14: 115.0, string_0: $"Bp = {Math.Round(steelShearBeamBeamConfig_0.PlateWidth)}");
			xwItWKg3xe(point3D_0: new Point3D(num21, num18, num13), point3D_1: new Point3D(num22, num18, num13), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(0.0, 1.0, 0.0), double_14: 60.0, string_0: $"tp = {steelShearBeamBeamConfig_0.PlateThickness}");
			xwItWKg3xe(point3D_1: new Point3D(400.0, 0.0, num2 / 2.0), point3D_0: new Point3D(400.0, 0.0, (0.0 - num2) / 2.0), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_14: 50.0, string_0: $"H1 = {Math.Round(num2)}");
			xwItWKg3xe(point3D_1: new Point3D(num8 / 2.0, num7, dhPzVb6Bgw / 2.0 + gtCzLvnYJE), point3D_0: new Point3D(num8 / 2.0, num7, (0.0 - dhPzVb6Bgw) / 2.0 + gtCzLvnYJE), meshGeometry3D_0: meshGeometry3D, list_0: upozjrAhka, vector3D_0: new Vector3D(1.0, 0.0, 0.0), double_14: 50.0, string_0: $"H2 = {Math.Round(dhPzVb6Bgw)}");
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
		if (AbEzcobbeN != null)
		{
			AbEzcobbeN.Content = model3DGroup;
		}
		xdetyRB9iQ();
	}

	private void xdetyRB9iQ()
	{
		if (fTZzNM7326 != null)
		{
			double num = dk2zCOejUk * Math.PI / 180.0;
			double num2 = VGMziWKJH0 * Math.PI / 180.0;
			double num3 = QvezelLUXw * Math.Cos(num2) * Math.Sin(num);
			double num4 = (0.0 - QvezelLUXw) * Math.Cos(num2) * Math.Cos(num);
			double num5 = QvezelLUXw * Math.Sin(num2);
			Point3D point3D = new Point3D(Kifzl4f4u5, UdnzMO6eDa, 0.0);
			Point3D position = new Point3D(point3D.X + num3, point3D.Y + num4, point3D.Z + num5);
			((ProjectionCamera)fTZzNM7326).Position = position;
			((ProjectionCamera)fTZzNM7326).LookDirection = new Vector3D(point3D.X - position.X, point3D.Y - position.Y, point3D.Z - position.Z);
			((ProjectionCamera)fTZzNM7326).UpDirection = new Vector3D(0.0, 0.0, 1.0);
			((OrthographicCamera)fTZzNM7326).Width = QvezelLUXw;
			k4qt84RUWE();
		}
	}

	public static System.Windows.Point? ci7tSb4FD2(Point3D point3D_0, object object_5, double double_14, double double_15)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_5 == null || double_14 <= 0.0 || !(double_15 > 0.0))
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
				double num4 = num3 * (double_15 / double_14);
				double num5 = (num / num3 + 0.5) * double_14;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_15;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private static void xwItWKg3xe(MeshGeometry3D meshGeometry3D_0, List<ConnectionPreviewDimension> list_0, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_14, string string_0)
	{
		if (vector3D_0.Length <= 0.0001)
		{
			vector3D_0 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_0.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_0 * double_14;
		Point3D point3D2 = point3D_1 + vector3D_0 * double_14;
		Fjdta3SQOP(meshGeometry3D_0, point3D, point3D2, 1.2);
		Fjdta3SQOP(meshGeometry3D_0, point3D_0, point3D + vector3D_0 * 15.0, 0.6);
		Fjdta3SQOP(meshGeometry3D_0, point3D_1, point3D2 + vector3D_0 * 15.0, 0.6);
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
		Fjdta3SQOP(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0, 1.5);
		Fjdta3SQOP(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0, 1.5);
		Point3D point3D3 = new Point3D((point3D.X + point3D2.X) / 2.0, (point3D.Y + point3D2.Y) / 2.0, (point3D.Z + point3D2.Z) / 2.0);
		list_0.Add(new ConnectionPreviewDimension
		{
			Point3D = point3D3,
			P1 = point3D,
			P2 = point3D2,
			OffsetDir = vector3D_0,
			Text = string_0
		});
	}

	private void k4qt84RUWE()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || fTZzNM7326 == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		YjMt5FTnma((Canvas)PreviewCanvas);
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked != true)
		{
			return;
		}
		double num = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double num2 = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (num <= 0.0 || num2 <= 0.0)
		{
			if (((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: not (<=0.0), ActualHeight: >0.0 } frameworkElement)
			{
				num = frameworkElement.ActualWidth;
				num2 = frameworkElement.ActualHeight;
			}
			else
			{
				num = 600.0;
				num2 = 500.0;
			}
		}
		foreach (ConnectionPreviewDimension item in upozjrAhka)
		{
			System.Windows.Point? val = ci7tSb4FD2(item.Point3D, fTZzNM7326, num, num2);
			System.Windows.Point? val2 = ci7tSb4FD2(item.P1, fTZzNM7326, num, num2);
			System.Windows.Point? val3 = ci7tSb4FD2(item.P2, fTZzNM7326, num, num2);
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

	private void YjMt5FTnma(Canvas canvas_0)
	{
		StackPanel dEnTAjfFurt = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = dEnTAjfFurt,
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
			dEnTAjfFurt.Children.Add(stackPanel);
		};
		string text = ((PPatAmyq31 != null) ? $"{((Element)PPatAmyq31).Name} (ID: {((Element)PPatAmyq31).Id})" : "Primary");
		action(arg2: $"H={Math.Round(zKrtdBBxNP)} × B={Math.Round(qqftpsKuQp)} (tf={byqttUV8tl}, tw={ffItzRAqWg})", arg1: "Dầm chính: " + text, arg3: System.Windows.Media.Color.FromRgb(37, 99, 235));
		string text2 = ((e77tFdNSZc == null) ? "Secondary" : $"{((Element)e77tFdNSZc).Name} (ID: {((Element)e77tFdNSZc).Id})");
		action(arg2: $"H={Math.Round(DhPzVb6Bgw)} × B={Math.Round(a3wznUZxJ8)} (tf={Mdvzsi4Vgi}, tw={OXUzHGB2ru})", arg1: "Dầm phụ: " + text2, arg3: System.Windows.Media.Color.FromRgb(220, 38, 38));
		action("Bản mã chịu cắt (Fin Plate)", "", System.Windows.Media.Color.FromRgb(51, 65, 85));
		action("Bu lông liên kết", "", System.Windows.Media.Color.FromRgb(217, 119, 6));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	private void wiatuD4wIT(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, List<Point> list_0, double double_14, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (list_0 == null || list_0.Count < 3 || !(double_14 > 0.0))
		{
			return;
		}
		int count = list_0.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_14 / 2.0;
		Point3D[] array = new Point3D[2 * count];
		for (int i = 0; i < count; i++)
		{
			Point val = list_0[i];
			array[i] = point3D_0 + vector3D_0 * val.X + vector3D_1 * val.Y - vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[i]);
		}
		for (int j = 0; j < count; j++)
		{
			Point val2 = list_0[j];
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
				nWetgxCg42(model3DGroup_1, array[n], array[num3], material_1, 1.2);
				nWetgxCg42(model3DGroup_1, array[count + n], array[count + num3], material_1, 1.2);
				nWetgxCg42(model3DGroup_1, array[n], array[count + n], material_1, 1.2);
			}
		}
	}

	private void ihft14XqTk(Model3DGroup model3DGroup_0, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, System.Windows.Media.Media3D.Material material_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[8]
		{
			new Point3D(double_14, double_16, double_18),
			new Point3D(double_15, double_16, double_18),
			new Point3D(double_15, double_17, double_18),
			new Point3D(double_14, double_17, double_18),
			new Point3D(double_14, double_16, double_19),
			new Point3D(double_15, double_16, double_19),
			new Point3D(double_15, double_17, double_19),
			new Point3D(double_14, double_17, double_19)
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

	private void I9Dt752XYS(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, double double_14, double double_15, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		vector3D_0.Normalize();
		vector3D_1.Normalize();
		vector3D_2.Normalize();
		double num = double_14 * 0.9;
		double num2 = double_14 * 0.65;
		double double_16 = double_14 * 0.5;
		double double_17 = double_15 + num2 * 1.8;
		double num3 = double_14 * 0.8;
		double num4 = 3.0;
		Point3D point3D_1 = point3D_0 + vector3D_0 * (double_15 / 2.0 + num4 + num2 / 2.0);
		e96tOTZ9lh(model3DGroup_0, model3DGroup_1, point3D_1, vector3D_0, vector3D_1, vector3D_2, num, num2, material_0, material_1);
		Point3D point3D_2 = point3D_0 + vector3D_0 * (double_15 / 2.0 + 1.5);
		NJbtqGSr8d(model3DGroup_0, point3D_2, vector3D_0, num * 1.05, num4, material_0);
		Point3D point3D_3 = point3D_0 - vector3D_0 * (double_15 / 2.0 + num3 + num4 + 5.0);
		NJbtqGSr8d(model3DGroup_0, point3D_3, vector3D_0, double_16, double_17, material_0);
		Point3D point3D_4 = point3D_0 - vector3D_0 * (double_15 / 2.0 + 1.5);
		NJbtqGSr8d(model3DGroup_0, point3D_4, vector3D_0, num * 1.05, num4, material_0);
		Point3D point3D_5 = point3D_0 - vector3D_0 * (double_15 / 2.0 + num4 + num3 / 2.0);
		e96tOTZ9lh(model3DGroup_0, model3DGroup_1, point3D_5, vector3D_0, vector3D_1, vector3D_2, num, num3, material_0, material_1);
	}

	private void e96tOTZ9lh(Model3DGroup model3DGroup_0, Model3DGroup model3DGroup_1, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, double double_14, double double_15, System.Windows.Media.Media3D.Material material_0, System.Windows.Media.Media3D.Material material_1)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			Vector3D vector3D = vector3D_1 * (double_14 * Math.Cos(num)) + vector3D_2 * (double_14 * Math.Sin(num));
			array[i] = point3D_0 + vector3D_0 * (double_15 / 2.0) + vector3D;
			array2[i] = point3D_0 - vector3D_0 * (double_15 / 2.0) + vector3D;
		}
		int count = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0 + vector3D_0 * (double_15 / 2.0));
		int count2 = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0 - vector3D_0 * (double_15 / 2.0));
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
			nWetgxCg42(model3DGroup_1, array[l], array[num2], material_1);
			nWetgxCg42(model3DGroup_1, array2[l], array2[num2], material_1);
			nWetgxCg42(model3DGroup_1, array[l], array2[l], material_1);
		}
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, material_0)
		{
			BackMaterial = material_0
		});
	}

	private void NJbtqGSr8d(Model3DGroup model3DGroup_0, Point3D point3D_0, Vector3D vector3D_0, double double_14, double double_15, System.Windows.Media.Media3D.Material material_0, int int_0 = 12)
	{
		vector3D_0.Normalize();
		Vector3D vector = ((Math.Abs(vector3D_0.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
		Vector3D vector3D = Vector3D.CrossProduct(vector3D_0, vector);
		vector3D.Normalize();
		vector = Vector3D.CrossProduct(vector3D, vector3D_0);
		vector.Normalize();
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D point3D = point3D_0 + vector3D_0 * double_15;
		int count = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D_0);
		int count2 = meshGeometry3D.Positions.Count;
		meshGeometry3D.Positions.Add(point3D);
		int count3 = meshGeometry3D.Positions.Count;
		for (int i = 0; i < int_0; i++)
		{
			double num = (double)i * 2.0 * Math.PI / (double)int_0;
			Vector3D vector3D2 = vector3D * (double_14 * Math.Cos(num)) + vector * (double_14 * Math.Sin(num));
			meshGeometry3D.Positions.Add(point3D_0 + vector3D2);
		}
		int count4 = meshGeometry3D.Positions.Count;
		for (int j = 0; j < int_0; j++)
		{
			double num2 = (double)j * 2.0 * Math.PI / (double)int_0;
			Vector3D vector3D3 = vector3D * (double_14 * Math.Cos(num2)) + vector * (double_14 * Math.Sin(num2));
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

	private void nWetgxCg42(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, System.Windows.Media.Media3D.Material material_0, double double_14 = 1.0)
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
			double num = double_14 / 2.0;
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

	private static void Fjdta3SQOP(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_14 = 1.6)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			vector3D *= double_14 / 2.0;
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			vector3D2 *= double_14 / 2.0;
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

	private List<double> oKGtKXIciO(string string_0, int int_0)
	{
		List<double> list = uq9tEbI1I1(string_0);
		if (list.Count == 0)
		{
			list.Add(60.0);
		}
		return list;
	}

	public static List<double> uq9tEbI1I1(string string_0)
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


	internal static bool n8VpPLhg2EQJdBTTJlZm()
	{
		return OSOHcHhg0XFuJKTjXf4B == null;
	}
}
