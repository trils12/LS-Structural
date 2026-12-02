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
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;

public partial class SteelBeamOverColumnWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera Tx9nMrOwDXe;
	private class qqyFEqTYXqq3yfpfvPFj
	{
		public Point3D P1;

		public Point3D NrsTY0NHbIV;

		public string Text = "";

		internal static object PFywMUr0cSMPl4fB4kcj;

		internal static bool SMxbEMr0TigXnyp4LD1p()
		{
			return PFywMUr0cSMPl4fB4kcj == null;
		}
	}

	private readonly UIApplication F2Cnltp0LCP;

	private readonly UIDocument X4pnlzg3SbZ;

	private readonly Document tDwnMVbfQ6F;

	private readonly ExternalEvent i0XnMnFD9WP;

	private readonly SteelBeamOverColumnHandler djAnMs3Y13y;

	private FamilyInstance? wTynMHqsHO6;

	private FamilyInstance? aOUnMUCOwy6;

	private FamilyInstance? pvmnMLY2id6;

	private SteelBeamOverColumnConfig JjanMC6F3ar = new SteelBeamOverColumnConfig();

	private Dictionary<string, SteelBeamOverColumnConfig> GGrnMinqpnL = new Dictionary<string, SteelBeamOverColumnConfig>();

	private double g9UnMeVhZWP = 300.0;

	private double N5inMlNY9iL = 300.0;

	private double BLlnMMySVrQ = 15.0;

	private double LRsnM9PU9rh = 10.0;

	private double wHInMx5l2Eb = 350.0;

	private double IYcnMmL8DxS = 175.0;

	private double T50nMj4KS6s = 11.0;

	private double Pu4nMNIHpJa = 7.0;

	private double MqBnMcMmYGo = 350.0;

	private double HDQnMTIkRqV = 175.0;

	private double aiRnM3KBIR2 = 11.0;

	private double c7dnMZsAGDD = 7.0;

	private double cg1nMP8Twyn;

	private double O45nMRT04fe;

	private bool SjwnMJkMDqP;

	private bool AMvnMDmfeoo;

	private double TvwnMbyuPka = 45.0;

	private double bXOnMvqZvN5 = 30.0;

	private double YaSnMBBkDh8 = 1.0;

	private Point UkGnMGtPH78;

	private bool pl1nMhF79yg;

	private bool WMenMw3h6Um;

	private Vector3D PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);

	private readonly List<qqyFEqTYXqq3yfpfvPFj> QsbnM650hq8 = new List<qqyFEqTYXqq3yfpfvPFj>();

	private bool XuCnM0HitAE;

	private static object BXIIb0ha2RnGyXHOPuqb;

	public SteelBeamOverColumnWindow(UIApplication uiapplication_1, ExternalEvent externalEvent_1, SteelBeamOverColumnHandler steelBeamOverColumnHandler_1)
	{
		AMvnMDmfeoo = true;
		InitializeComponent();
		AMvnMDmfeoo = false;
		F2Cnltp0LCP = uiapplication_1;
		X4pnlzg3SbZ = uiapplication_1.ActiveUIDocument;
		tDwnMVbfQ6F = X4pnlzg3SbZ?.Document;
		i0XnMnFD9WP = externalEvent_1;
		djAnMs3Y13y = steelBeamOverColumnHandler_1;
		uawnls6okDd();
		qaNnl3XvRSd();
	}

	public void ymrnetfUu3V(FamilyInstance familyInstance_3, FamilyInstance familyInstance_4, FamilyInstance? beam2 = null)
	{
		wTynMHqsHO6 = familyInstance_3;
		aOUnMUCOwy6 = familyInstance_4;
		pvmnMLY2id6 = beam2;
		EiWnezAWcQZ();
		kvSnlxUbHAP();
		qaNnl3XvRSd();
		Aymnl47hmR5();
	}

	private void EiWnezAWcQZ()
	{
		if (wTynMHqsHO6 != null)
		{
			SjwnMJkMDqP = SteelColumnTopRafterService.HgEs9hQktxg(tDwnMVbfQ6F, wTynMHqsHO6);
			List<Solid> list_ = SteelColumnTopRafterService.lw7s9vjjCyh(wTynMHqsHO6);
			(g9UnMeVhZWP, N5inMlNY9iL, BLlnMMySVrQ, LRsnM9PU9rh) = SteelColumnTopRafterService.j8gs9D72vyX(wTynMHqsHO6, list_);
		}
		(double, double, double, double) tuple2;
		if (aOUnMUCOwy6 != null)
		{
			List<Solid> solids = SteelColumnTopRafterService.lw7s9vjjCyh(aOUnMUCOwy6);
			tuple2 = SteelBeamOverColumnService.lMKs9ykd6oF(aOUnMUCOwy6, solids);
			wHInMx5l2Eb = tuple2.Item1;
			IYcnMmL8DxS = tuple2.Item2;
			T50nMj4KS6s = tuple2.Item3;
			Pu4nMNIHpJa = tuple2.Item4;
			cg1nMP8Twyn = KONnlVKfBwi(aOUnMUCOwy6, wTynMHqsHO6);
			if (JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted)
			{
				JjanMC6F3ar.IsSlopedCap = Math.Abs(cg1nMP8Twyn) > 0.05;
			}
		}
		if (pvmnMLY2id6 == null)
		{
			O45nMRT04fe = 0.0;
			return;
		}
		List<Solid> solids2 = SteelColumnTopRafterService.lw7s9vjjCyh(pvmnMLY2id6);
		tuple2 = SteelBeamOverColumnService.lMKs9ykd6oF(pvmnMLY2id6, solids2);
		MqBnMcMmYGo = tuple2.Item1;
		HDQnMTIkRqV = tuple2.Item2;
		aiRnM3KBIR2 = tuple2.Item3;
		c7dnMZsAGDD = tuple2.Item4;
		O45nMRT04fe = KONnlVKfBwi(pvmnMLY2id6, wTynMHqsHO6);
	}

	private static double KONnlVKfBwi(Element element_0, FamilyInstance? column)
	{
		if (element_0.Location is LocationCurve locationCurve)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			XYZ source = geInlnKvk7u(column, (endPoint + endPoint2) * 0.5);
			XYZ xYZ = ((endPoint.DistanceTo(source) > endPoint2.DistanceTo(source)) ? endPoint2 : endPoint);
			XYZ xYZ2 = (xYZ.IsAlmostEqualTo(endPoint) ? endPoint2 : endPoint) - xYZ;
			if (xYZ2.GetLength() >= 1E-09)
			{
				return (0.0 - Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ2.Normalize().Z)))) * 180.0 / Math.PI;
			}
			return 0.0;
		}
		return 0.0;
	}

	private static XYZ geInlnKvk7u(FamilyInstance? element, object object_3)
	{
		if (!(element?.Location is LocationPoint locationPoint))
		{
			if (element?.Location is LocationCurve locationCurve)
			{
				return locationCurve.Curve.Evaluate(0.5, normalized: true);
			}
			return (XYZ)object_3;
		}
		return locationPoint.Point;
	}

	private void uawnls6okDd()
	{
		GGrnMinqpnL = SteelBeamOverColumnConfigStorage.LoadPresets();
		((ItemsControl)PresetComboBox).Items.Clear();
		foreach (string key in GGrnMinqpnL.Keys)
		{
			((ItemsControl)PresetComboBox).Items.Add(key);
		}
		if (((ItemsControl)PresetComboBox).Items.Count > 0)
		{
			((Selector)PresetComboBox).SelectedIndex = 0;
		}
	}

	private void BaKnlH8oxsM(object sender, SelectionChangedEventArgs e)
	{
		if (!AMvnMDmfeoo && ((Selector)PresetComboBox).SelectedItem is string key && GGrnMinqpnL.ContainsKey(key))
		{
			JjanMC6F3ar = GGrnMinqpnL[key];
			t6GnllLKICO();
			qaNnl3XvRSd();
			Aymnl47hmR5();
		}
	}

	private void z1XnlUhC7Se(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			TaskDialog.Show("HT-Structural", "Vui long nhap ten Mau thiet lap moi.");
			return;
		}
		kldnlNq5gTq();
		GGrnMinqpnL[text] = JjanMC6F3ar;
		SteelBeamOverColumnConfigStorage.wnlTUTnnSuF(GGrnMinqpnL);
		uawnls6okDd();
		((Selector)PresetComboBox).SelectedItem = text;
		TaskDialog.Show("HT-Structural", "Da luu thanh cong mau '" + text + "'.");
	}

	private void VNInlLjLT75(object sender, RoutedEventArgs e)
	{
		if (((Selector)PresetComboBox).SelectedItem is string key && GGrnMinqpnL.ContainsKey(key))
		{
			GGrnMinqpnL.Remove(key);
			SteelBeamOverColumnConfigStorage.wnlTUTnnSuF(GGrnMinqpnL);
			uawnls6okDd();
		}
	}

	private void XZFnlCT9HY6(object sender, SelectionChangedEventArgs e)
	{
		if (!AMvnMDmfeoo && ((Selector)JointModeComboBox).SelectedItem is ComboBoxItem { Tag: var tag } && int.TryParse(tag?.ToString(), out var result))
		{
			BeamOverColumnJointMode t9vTYfRcw65 = (BeamOverColumnJointMode)result;
			KeyValuePair<string, SteelBeamOverColumnConfig> keyValuePair = GGrnMinqpnL.FirstOrDefault((KeyValuePair<string, SteelBeamOverColumnConfig> x) => x.Value.JointMode == t9vTYfRcw65);
			if (!string.IsNullOrEmpty(keyValuePair.Key))
			{
				JjanMC6F3ar = keyValuePair.Value;
				AMvnMDmfeoo = true;
				((Selector)PresetComboBox).SelectedItem = keyValuePair.Key;
				AMvnMDmfeoo = false;
				t6GnllLKICO();
			}
			else
			{
				JjanMC6F3ar.JointMode = t9vTYfRcw65;
			}
			KlUnl9EolG2(JjanMC6F3ar.JointMode);
			kvSnlxUbHAP();
			qaNnl3XvRSd();
			Aymnl47hmR5();
		}
	}

	private void tKInli6T7vK(object sender, RoutedEventArgs e)
	{
		if (!AMvnMDmfeoo)
		{
			kldnlNq5gTq();
			DainlcfEAsd();
			SNYnlT6KoTa();
			qaNnl3XvRSd();
			Aymnl47hmR5();
		}
	}

	private void YCInleJWWel(object sender, RoutedEventArgs e)
	{
		if (!AMvnMDmfeoo)
		{
			kldnlNq5gTq();
			Aymnl47hmR5();
		}
	}

	private void t6GnllLKICO()
	{
		AMvnMDmfeoo = true;
		try
		{
			sTqnlMTNn9U(JjanMC6F3ar.JointMode);
			((System.Windows.Controls.TextBox)CapPlateThicknessTextBox).Text = JjanMC6F3ar.CapPlateThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)CapPlateWidthTextBox).Text = JjanMC6F3ar.CapPlateWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)CapPlateLengthTextBox).Text = JjanMC6F3ar.CapPlateLength.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked = JjanMC6F3ar.IsSlopedCap;
			((System.Windows.Controls.TextBox)FinPlateThicknessTextBox).Text = JjanMC6F3ar.FinPlateThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)FinPlateWidthTextBox).Text = JjanMC6F3ar.FinPlateWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)FinPlateHeightTextBox).Text = JjanMC6F3ar.FinPlateHeight.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ClearanceGapTextBox).Text = JjanMC6F3ar.ClearanceGap.ToString(CultureInfo.InvariantCulture);
			hninldAfi4c((System.Windows.Controls.ComboBox)BoltStandardComboBox, JjanMC6F3ar.BoltStandard);
			hninldAfi4c((System.Windows.Controls.ComboBox)BoltDiameterComboBox, JjanMC6F3ar.BoltDiameter);
			hninldAfi4c((System.Windows.Controls.ComboBox)BoltGradeComboBox, JjanMC6F3ar.BoltGrade);
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = JjanMC6F3ar.BoltGauge.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BoltPitchTextBox).Text = JjanMC6F3ar.BoltPitch.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)NumBoltRowsTextBox).Text = JjanMC6F3ar.NumBoltRows.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)IsSlottedHoleCheckBox).IsChecked = JjanMC6F3ar.IsSlottedHole;
			((System.Windows.Controls.Primitives.ToggleButton)HasColumnStiffenerCheckBox).IsChecked = JjanMC6F3ar.HasColumnStiffener;
			((System.Windows.Controls.TextBox)ColumnStiffenerThicknessTextBox).Text = JjanMC6F3ar.ColumnStiffenerThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)AutoColumnStiffenerSizeCheckBox).IsChecked = JjanMC6F3ar.AutoColumnWebStiffenerSize;
			((System.Windows.Controls.TextBox)ColumnStiffenerWidthTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ColumnStiffenerHeightTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerHeight.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ColumnStiffenerInnerChamferXTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerInnerChamferX.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ColumnStiffenerInnerChamferYTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerInnerChamferY.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ColumnStiffenerOuterChamferXTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerOuterChamferX.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ColumnStiffenerOuterChamferYTextBox).Text = JjanMC6F3ar.ColumnWebStiffenerOuterChamferY.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)HasBeamStiffenerCheckBox).IsChecked = JjanMC6F3ar.HasBeamStiffener;
			((System.Windows.Controls.TextBox)BeamStiffenerThicknessTextBox).Text = JjanMC6F3ar.BeamStiffenerThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)AutoBeamStiffenerSizeCheckBox).IsChecked = JjanMC6F3ar.AutoBeamWebStiffenerSize;
			((System.Windows.Controls.Primitives.ToggleButton)VerticalBeamStiffenerCheckBox).IsChecked = JjanMC6F3ar.KeepBeamWebStiffenersVertical;
			((System.Windows.Controls.TextBox)BeamStiffenerWidthTextBox).Text = JjanMC6F3ar.BeamWebStiffenerWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BeamStiffenerHeightTextBox).Text = JjanMC6F3ar.BeamWebStiffenerHeight.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BeamStiffenerInnerChamferXTextBox).Text = JjanMC6F3ar.BeamWebStiffenerInnerChamferX.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BeamStiffenerInnerChamferYTextBox).Text = JjanMC6F3ar.BeamWebStiffenerInnerChamferY.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BeamStiffenerOuterChamferXTextBox).Text = JjanMC6F3ar.BeamWebStiffenerOuterChamferX.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)BeamStiffenerOuterChamferYTextBox).Text = JjanMC6F3ar.BeamWebStiffenerOuterChamferY.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)DesignNTextBox).Text = JjanMC6F3ar.DesignAxialForceN.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)DesignVTextBox).Text = JjanMC6F3ar.DesignShearForceV.ToString(CultureInfo.InvariantCulture);
		}
		finally
		{
			AMvnMDmfeoo = false;
		}
		kvSnlxUbHAP();
	}

	private void sTqnlMTNn9U(BeamOverColumnJointMode beamOverColumnJointMode_0)
	{
		foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)JointModeComboBox).Items)
		{
			if (int.TryParse(item.Tag?.ToString(), out var result) && result == (int)beamOverColumnJointMode_0)
			{
				((Selector)JointModeComboBox).SelectedItem = item;
				return;
			}
		}
		((Selector)JointModeComboBox).SelectedIndex = 0;
		JjanMC6F3ar.JointMode = BeamOverColumnJointMode.Keo02RidgeFlangeBolted;
	}

	private void KlUnl9EolG2(BeamOverColumnJointMode beamOverColumnJointMode_0)
	{
		switch (beamOverColumnJointMode_0)
		{
		default:
			JjanMC6F3ar.IsSlopedCap = false;
			((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked = false;
			break;
		case BeamOverColumnJointMode.Keo02RidgeFlangeBolted:
			JjanMC6F3ar.IsSlopedCap = false;
			((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked = false;
			break;
		case BeamOverColumnJointMode.Keo02aSlopedFlangeBolted:
			JjanMC6F3ar.IsSlopedCap = Math.Abs(cg1nMP8Twyn) > 0.05;
			((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked = JjanMC6F3ar.IsSlopedCap;
			JjanMC6F3ar.NumBoltRows = 2;
			((System.Windows.Controls.TextBox)NumBoltRowsTextBox).Text = "2";
			JjanMC6F3ar.HasColumnWebStiffeners = false;
			((System.Windows.Controls.Primitives.ToggleButton)HasColumnStiffenerCheckBox).IsChecked = false;
			break;
		}
	}

	private void kvSnlxUbHAP()
	{
		if (JointModeComboBox != null)
		{
			bool flag = SWynlmLeFJ8(JjanMC6F3ar.JointMode);
			bool flag2 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03bDirectWebSeat;
			bool flag3 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02RidgeFlangeBolted;
			bool flag4 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted;
			bool flag5 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03WebPlate;
			bool flag6 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03aWebPlateOnCap;
			if (CapPlateSectionTitle != null)
			{
				TextBlock capPlateSectionTitle = CapPlateSectionTitle;
				string text;
				if (flag3)
				{
					text = "HAI BẢN NGANG XẾP CHỒNG TRÊN ĐỈNH CỘT (KÈO 02)";
				}
				else if (flag4)
				{
					text = "BẢN ĐẾ THEO MẶT CÁNH DƯỚI DẦM (KÈO 02a)";
				}
				else
				{
					text = ((!flag2) ? "BẢN NẮP ĐỈNH CỘT (CAP / BEARING PLATE)" : "KHÔNG DÙNG BẢN NẮP - CỘT CẮT DƯỚI DẦM (KÈO 03b)");
				}
				capPlateSectionTitle.Text = text;
			}
			if (FinPlateSectionTitle != null)
			{
				((UIElement)FinPlateSectionTitle).Opacity = ((!(flag3 | flag)) ? 0.45 : 1.0);
				object finPlateSectionTitle = FinPlateSectionTitle;
				string text2;
				if (flag3)
				{
					text2 = "HỘP BẢN MÃ GIỮA HAI KÈO: BẢN BỤNG + HAI BẢN CHẶN";
				}
				else if (flag2)
				{
					text2 = "BẢN MÃ ÁP BỤNG CỘT - DẦM XOAY 90° (KÈO 03b)";
				}
				else
				{
					text2 = ((!flag5) ? "HAI BẢN ĐỨNG CHỒNG MÍ BẮT BULÔNG (KÈO 03a)" : "BẢN MÃ ÁP BỤNG CỘT, LIÊN KẾT BẰNG BULÔNG (KÈO 03)");
				}
				((TextBlock)finPlateSectionTitle).Text = text2;
			}
			TextBlock capThicknessLabel = CapThicknessLabel;
			string text3;
			if (flag3)
			{
				text3 = "Dày Bản Ngang (mm):";
			}
			else
			{
				text3 = (flag4 ? "Dày Bản Đế (mm):" : "Bề Dày Bản Nắp (mm):");
			}
			capThicknessLabel.Text = text3;
			TextBlock capWidthLabel = CapWidthLabel;
			string text4;
			if (flag3)
			{
				text4 = "Rộng Hộp / Bản (mm):";
			}
			else
			{
				text4 = ((!flag4) ? "Bề Rộng Bản Nắp (mm):" : "Rộng Bản Đế (mm):");
			}
			capWidthLabel.Text = text4;
			TextBlock capLengthLabel = CapLengthLabel;
			string text5;
			if (flag3)
			{
				text5 = "Dài Hai Bản Đáy (mm):";
			}
			else
			{
				text5 = ((!flag4) ? "Chiều Dài Bản Nắp (mm):" : "Dài Bản Đế (mm):");
			}
			capLengthLabel.Text = text5;
			TextBlock finThicknessLabel = FinThicknessLabel;
			string text6;
			if (flag3)
			{
				text6 = "Dày Thành Hộp (mm):";
			}
			else
			{
				text6 = ((!(flag5 | flag2)) ? "Bề Dày Bản Đứng (mm):" : "Dày Bản Mã (mm):");
			}
			finThicknessLabel.Text = text6;
			TextBlock finWidthLabel = FinWidthLabel;
			string text7;
			if (flag3)
			{
				text7 = "Dài Hộp Theo H Cột (tự động):";
			}
			else
			{
				text7 = ((!(flag5 | flag2)) ? "Bề Rộng Bản Đứng (mm):" : "Rộng Bản Mã (mm):");
			}
			finWidthLabel.Text = text7;
			TextBlock finHeightLabel = FinHeightLabel;
			string text8;
			if (flag3)
			{
				text8 = "Cao Theo Dầm (tự động):";
			}
			else if (flag5 | flag2)
			{
				text8 = "Cao Bản Mã (mm):";
			}
			else
			{
				text8 = ((!flag6) ? "Chiều Cao Bản Đứng (mm):" : "Cao Cụm Chồng Mí (mm):");
			}
			finHeightLabel.Text = text8;
			((UIElement)FinPlateThicknessTextBox).IsEnabled = flag3 | flag;
			((UIElement)FinPlateWidthTextBox).IsEnabled = flag;
			((UIElement)FinPlateHeightTextBox).IsEnabled = flag;
			((UIElement)ClearanceGapPanel).Visibility = ((!(flag5 | flag2)) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)CapPlateThicknessTextBox).IsEnabled = !flag5 && !flag2;
			((UIElement)CapPlateWidthTextBox).IsEnabled = !flag5 && !flag2;
			((UIElement)CapPlateLengthTextBox).IsEnabled = !flag5 && !flag2;
			if (flag3)
			{
				bool aMvnMDmfeoo = AMvnMDmfeoo;
				AMvnMDmfeoo = true;
				((System.Windows.Controls.TextBox)FinPlateWidthTextBox).Text = Math.Round(g9UnMeVhZWP).ToString(CultureInfo.InvariantCulture);
				((System.Windows.Controls.TextBox)FinPlateHeightTextBox).Text = Math.Max(1.0, Math.Round(Math.Min(wHInMx5l2Eb, MqBnMcMmYGo) - JjanMC6F3ar.CapPlateThickness)).ToString(CultureInfo.InvariantCulture);
				AMvnMDmfeoo = aMvnMDmfeoo;
			}
			((ContentControl)IsSlopedCapCheckBox).Content = "Tự động theo độ dốc thực của dầm";
			((UIElement)IsSlopedCapCheckBox).IsEnabled = false;
			((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked = flag4 && Math.Abs(cg1nMP8Twyn) > 0.05;
			((UIElement)NumBoltRowsTextBox).IsEnabled = !flag4;
			if (flag4)
			{
				((System.Windows.Controls.TextBox)NumBoltRowsTextBox).Text = "2";
			}
			((UIElement)ColumnStiffenerGeometryPanel).Visibility = ((!flag3) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)BeamStiffenerGeometryPanel).Visibility = ((!flag4) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			DainlcfEAsd();
			SNYnlT6KoTa();
			CanvasTitleText.Text = pdcnlj8WBEy(JjanMC6F3ar.JointMode);
			((ContentControl)PickElementsBtn).Content = ((JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted) ? "Chọn Cột & Kèo" : "Chọn Cột & 2 Kèo");
		}
	}

	private static bool SWynlmLeFJ8(BeamOverColumnJointMode beamOverColumnJointMode_0)
	{
		if (beamOverColumnJointMode_0 == BeamOverColumnJointMode.Keo03WebPlate || beamOverColumnJointMode_0 == BeamOverColumnJointMode.Keo03aWebPlateOnCap)
		{
			return true;
		}
		return beamOverColumnJointMode_0 == BeamOverColumnJointMode.Keo03bDirectWebSeat;
	}

	private static string pdcnlj8WBEy(BeamOverColumnJointMode beamOverColumnJointMode_0)
	{
		return beamOverColumnJointMode_0 switch
		{
			BeamOverColumnJointMode.Keo03aWebPlateOnCap => "PHỐI CẢNH 3D KÈO 03a - TRỤ BẢN ĐỨNG CHỒNG MÍ", 
			BeamOverColumnJointMode.Keo02RidgeFlangeBolted => "PHỐI CẢNH 3D KÈO 02 - ĐỈNH NÓC BU LÔNG CÁNH", 
			BeamOverColumnJointMode.Keo02aSlopedFlangeBolted => "PHỐI CẢNH 3D KÈO 02a - KÈO LIÊN TỤC BU LÔNG CÁNH", 
			BeamOverColumnJointMode.Keo03WebPlate => "PHỐI CẢNH 3D KÈO 03 - BẢN MÃ BẮT BỤNG CỘT", 
			BeamOverColumnJointMode.Keo03bDirectWebSeat => "PHỐI CẢNH 3D KÈO 03b - BẢN MÃ BỤNG CỘT XOAY 90°", 
			_ => "PHỐI CẢNH 3D DẦM GÁC ĐỈNH CỘT", 
		};
	}

	private void kldnlNq5gTq()
	{
		JjanMC6F3ar.CapPlateThickness = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)CapPlateThicknessTextBox).Text, 20.0);
		JjanMC6F3ar.CapPlateWidth = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)CapPlateWidthTextBox).Text, 250.0);
		JjanMC6F3ar.CapPlateLength = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)CapPlateLengthTextBox).Text, 350.0);
		JjanMC6F3ar.IsSlopedCap = ((System.Windows.Controls.Primitives.ToggleButton)IsSlopedCapCheckBox).IsChecked ?? true;
		JjanMC6F3ar.FinPlateThickness = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)FinPlateThicknessTextBox).Text, 12.0);
		JjanMC6F3ar.FinPlateWidth = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)FinPlateWidthTextBox).Text, 160.0);
		JjanMC6F3ar.FinPlateHeight = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)FinPlateHeightTextBox).Text, 280.0);
		JjanMC6F3ar.ClearanceGap = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ClearanceGapTextBox).Text, 15.0);
		SteelBeamOverColumnConfig jjanMC6F3ar = JjanMC6F3ar;
		ComboBoxItem obj = ((Selector)BoltStandardComboBox).SelectedItem as ComboBoxItem;
		object obj2;
		if (obj != null)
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
					goto IL_0152;
				}
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "ASTM A325";
		goto IL_0152;
		IL_0152:
		jjanMC6F3ar.BoltStandard = (string)obj2;
		SteelBeamOverColumnConfig jjanMC6F3ar2 = JjanMC6F3ar;
		ComboBoxItem obj3 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			object content2 = obj3.Content;
			if (content2 != null)
			{
				obj4 = content2.ToString();
				if (obj4 != null)
				{
					goto IL_017c;
				}
			}
			else
			{
				obj4 = null;
			}
		}
		obj4 = "M20";
		goto IL_017c;
		IL_017c:
		jjanMC6F3ar2.BoltDiameter = (string)obj4;
		SteelBeamOverColumnConfig jjanMC6F3ar3 = JjanMC6F3ar;
		ComboBoxItem obj5 = ((Selector)BoltGradeComboBox).SelectedItem as ComboBoxItem;
		object obj6;
		if (obj5 == null)
		{
			obj6 = null;
		}
		else
		{
			object content3 = obj5.Content;
			if (content3 == null)
			{
				obj6 = null;
			}
			else
			{
				obj6 = content3.ToString();
				if (obj6 != null)
				{
					goto IL_01a6;
				}
			}
		}
		obj6 = "8.8";
		goto IL_01a6;
		IL_01a6:
		jjanMC6F3ar3.BoltGrade = (string)obj6;
		JjanMC6F3ar.BoltGauge = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text, 120.0);
		JjanMC6F3ar.BoltPitch = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BoltPitchTextBox).Text, 120.0);
		int.TryParse(((System.Windows.Controls.TextBox)NumBoltRowsTextBox).Text, out var result);
		JjanMC6F3ar.NumBoltRows = ((result <= 0) ? 3 : result);
		if (JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted)
		{
			JjanMC6F3ar.NumBoltRows = 2;
		}
		JjanMC6F3ar.IsSlottedHole = ((System.Windows.Controls.Primitives.ToggleButton)IsSlottedHoleCheckBox).IsChecked == true;
		JjanMC6F3ar.HasColumnStiffener = ((System.Windows.Controls.Primitives.ToggleButton)HasColumnStiffenerCheckBox).IsChecked ?? true;
		JjanMC6F3ar.ColumnStiffenerThickness = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerThicknessTextBox).Text, 12.0);
		JjanMC6F3ar.AutoColumnWebStiffenerSize = ((System.Windows.Controls.Primitives.ToggleButton)AutoColumnStiffenerSizeCheckBox).IsChecked ?? true;
		JjanMC6F3ar.ColumnWebStiffenerWidth = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerWidthTextBox).Text, 100.0);
		JjanMC6F3ar.ColumnWebStiffenerHeight = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerHeightTextBox).Text, 220.0);
		JjanMC6F3ar.ColumnWebStiffenerInnerChamferX = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerInnerChamferXTextBox).Text, 15.0);
		JjanMC6F3ar.ColumnWebStiffenerInnerChamferY = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerInnerChamferYTextBox).Text, 15.0);
		JjanMC6F3ar.ColumnWebStiffenerOuterChamferX = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerOuterChamferXTextBox).Text, 15.0);
		JjanMC6F3ar.ColumnWebStiffenerOuterChamferY = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)ColumnStiffenerOuterChamferYTextBox).Text, 15.0);
		JjanMC6F3ar.HasBeamStiffener = ((System.Windows.Controls.Primitives.ToggleButton)HasBeamStiffenerCheckBox).IsChecked ?? true;
		JjanMC6F3ar.BeamStiffenerThickness = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BeamStiffenerThicknessTextBox).Text, 10.0);
		JjanMC6F3ar.AutoBeamWebStiffenerSize = ((System.Windows.Controls.Primitives.ToggleButton)AutoBeamStiffenerSizeCheckBox).IsChecked ?? true;
		JjanMC6F3ar.KeepBeamWebStiffenersVertical = ((System.Windows.Controls.Primitives.ToggleButton)VerticalBeamStiffenerCheckBox).IsChecked ?? true;
		JjanMC6F3ar.BeamWebStiffenerWidth = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BeamStiffenerWidthTextBox).Text, 100.0);
		JjanMC6F3ar.BeamWebStiffenerHeight = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BeamStiffenerHeightTextBox).Text, 200.0);
		JjanMC6F3ar.BeamWebStiffenerInnerChamferX = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BeamStiffenerInnerChamferXTextBox).Text, 15.0);
		JjanMC6F3ar.BeamWebStiffenerInnerChamferY = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)BeamStiffenerInnerChamferYTextBox).Text, 15.0);
		JjanMC6F3ar.BeamWebStiffenerOuterChamferX = 0.0;
		JjanMC6F3ar.BeamWebStiffenerOuterChamferY = 0.0;
		JjanMC6F3ar.DesignAxialForceN = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)DesignNTextBox).Text, 120.0);
		JjanMC6F3ar.DesignShearForceV = WNtnlYQ5iT0(((System.Windows.Controls.TextBox)DesignVTextBox).Text, 35.0);
	}

	private void DainlcfEAsd()
	{
		if (AutoColumnStiffenerSizeCheckBox != null && ColumnStiffenerWidthTextBox != null)
		{
			bool flag = ((System.Windows.Controls.Primitives.ToggleButton)AutoColumnStiffenerSizeCheckBox).IsChecked ?? true;
			bool flag2 = ((System.Windows.Controls.Primitives.ToggleButton)HasColumnStiffenerCheckBox)?.IsChecked ?? true;
			if (flag)
			{
				bool aMvnMDmfeoo = AMvnMDmfeoo;
				AMvnMDmfeoo = true;
				((System.Windows.Controls.TextBox)ColumnStiffenerWidthTextBox).Text = Math.Max(20.0, (N5inMlNY9iL - LRsnM9PU9rh) / 2.0 - 5.0).ToString("0.#", CultureInfo.InvariantCulture);
				((System.Windows.Controls.TextBox)ColumnStiffenerHeightTextBox).Text = Math.Max(40.0, g9UnMeVhZWP - 2.0 * BLlnMMySVrQ).ToString("0.#", CultureInfo.InvariantCulture);
				AMvnMDmfeoo = aMvnMDmfeoo;
			}
			((UIElement)ColumnStiffenerWidthTextBox).IsEnabled = flag2 && !flag;
			((UIElement)ColumnStiffenerHeightTextBox).IsEnabled = flag2 && !flag;
			((UIElement)ColumnStiffenerInnerChamferXTextBox).IsEnabled = flag2;
			((UIElement)ColumnStiffenerInnerChamferYTextBox).IsEnabled = flag2;
			((UIElement)ColumnStiffenerOuterChamferXTextBox).IsEnabled = flag2;
			((UIElement)ColumnStiffenerOuterChamferYTextBox).IsEnabled = flag2;
		}
	}

	private void SNYnlT6KoTa()
	{
		if (AutoBeamStiffenerSizeCheckBox != null && BeamStiffenerWidthTextBox != null)
		{
			bool flag = ((System.Windows.Controls.Primitives.ToggleButton)AutoBeamStiffenerSizeCheckBox).IsChecked ?? true;
			bool flag2 = ((System.Windows.Controls.Primitives.ToggleButton)HasBeamStiffenerCheckBox)?.IsChecked ?? true;
			if (flag)
			{
				bool aMvnMDmfeoo = AMvnMDmfeoo;
				AMvnMDmfeoo = true;
				((System.Windows.Controls.TextBox)BeamStiffenerWidthTextBox).Text = Math.Max(20.0, (IYcnMmL8DxS - Pu4nMNIHpJa) / 2.0).ToString("0.#", CultureInfo.InvariantCulture);
				((System.Windows.Controls.TextBox)BeamStiffenerHeightTextBox).Text = Math.Max(20.0, wHInMx5l2Eb - 2.0 * T50nMj4KS6s).ToString("0.#", CultureInfo.InvariantCulture);
				AMvnMDmfeoo = aMvnMDmfeoo;
			}
			((UIElement)BeamStiffenerWidthTextBox).IsEnabled = flag2 && !flag;
			((UIElement)BeamStiffenerHeightTextBox).IsEnabled = flag2 && !flag;
			((UIElement)VerticalBeamStiffenerCheckBox).IsEnabled = flag2 && Math.Abs(cg1nMP8Twyn) > 0.05;
			((UIElement)BeamStiffenerInnerChamferXTextBox).IsEnabled = flag2;
			((UIElement)BeamStiffenerInnerChamferYTextBox).IsEnabled = flag2;
			((UIElement)BeamStiffenerOuterChamferXTextBox).IsEnabled = flag2;
			((UIElement)BeamStiffenerOuterChamferYTextBox).IsEnabled = flag2;
		}
	}

	private void qaNnl3XvRSd()
	{
		//IL_2056: Unknown result type (might be due to invalid IL or missing references)
		//IL_2070: Unknown result type (might be due to invalid IL or missing references)
		//IL_2089: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
		if (PEnnMX7EDrD == null || Tx9nMrOwDXe == null)
		{
			return;
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(150, 150, 150)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(220, 220, 220), new Vector3D(-1.0, -1.8, -2.5)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(120, 120, 130), new Vector3D(1.5, 1.2, 1.0)));
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		QsbnM650hq8.Clear();
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		System.Windows.Media.Color color_ = (SjwnMJkMDqP ? System.Windows.Media.Color.FromArgb(a, 148, 163, 184) : System.Windows.Media.Color.FromArgb(a, 220, 38, 38));
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color color_3 = System.Windows.Media.Color.FromArgb(a, 34, 197, 94);
		System.Windows.Media.Color color_4 = System.Windows.Media.Color.FromArgb(a, 124, 58, 237);
		System.Windows.Media.Color color_5 = System.Windows.Media.Color.FromArgb(a, 245, 158, 11);
		System.Windows.Media.Color color_6 = System.Windows.Media.Color.FromRgb(234, 179, 8);
		Vector3D vector3D = new Vector3D(1.0, 0.0, 0.0);
		Vector3D vector3D2 = new Vector3D(0.0, 1.0, 0.0);
		Vector3D vector3D3 = new Vector3D(0.0, 0.0, 1.0);
		bool flag = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02RidgeFlangeBolted;
		bool flag2 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted;
		bool flag3 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03WebPlate;
		bool flag4 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03aWebPlateOnCap;
		bool flag5 = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo03bDirectWebSeat;
		System.Windows.Media.Color color_7 = System.Windows.Media.Color.FromArgb(a, 74, 222, 128);
		if (flag)
		{
			color_ = System.Windows.Media.Color.FromArgb(a, 249, 115, 22);
			color_2 = System.Windows.Media.Color.FromArgb(a, 94, 133, 132);
			color_3 = System.Windows.Media.Color.FromArgb(a, 67, 56, 202);
			color_4 = System.Windows.Media.Color.FromArgb(a, 99, 102, 241);
		}
		double num2 = ((cg1nMP8Twyn <= 0.05) ? 0.0 : cg1nMP8Twyn);
		double num3 = ((!(flag | flag2 | flag3 | flag4 | flag5)) ? 0.0 : (num2 * Math.PI / 180.0));
		Vector3D vector3D4 = ((!flag5) ? new Vector3D(0.0, Math.Cos(num3), Math.Sin(num3)) : new Vector3D(Math.Cos(num3), 0.0, Math.Sin(num3)));
		Vector3D vector3D5 = (flag5 ? new Vector3D(0.0 - Math.Sin(num3), 0.0, Math.Cos(num3)) : new Vector3D(0.0, 0.0 - Math.Sin(num3), Math.Cos(num3)));
		double num4 = 600.0;
		double capPlateThickness = JjanMC6F3ar.CapPlateThickness;
		double num5 = ((JjanMC6F3ar.CapPlateWidth <= 0.0) ? 250.0 : JjanMC6F3ar.CapPlateWidth);
		double num6 = ((JjanMC6F3ar.CapPlateLength <= 0.0) ? 350.0 : JjanMC6F3ar.CapPlateLength);
		if (SjwnMJkMDqP)
		{
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num4) / 2.0), N5inMlNY9iL, g9UnMeVhZWP, num4, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			double double_ = 25.0;
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, -12.5), num5 + 40.0, num6 + 40.0, double_, vector3D, vector3D2, vector3D3, System.Windows.Media.Color.FromRgb(203, 213, 225), meshGeometry3D);
		}
		else
		{
			double num7 = (0.0 - g9UnMeVhZWP) / 2.0 + BLlnMMySVrQ / 2.0;
			double num8 = g9UnMeVhZWP / 2.0 - BLlnMMySVrQ / 2.0;
			double num9 = g9UnMeVhZWP - 2.0 * BLlnMMySVrQ;
			if (!flag2 || !(Math.Abs(num3) > 1E-06))
			{
				x4DnlbTikH4(model3DGroup, new Point3D(0.0, num7, (0.0 - num4) / 2.0), N5inMlNY9iL, BLlnMMySVrQ, num4, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				x4DnlbTikH4(model3DGroup, new Point3D(0.0, num8, (0.0 - num4) / 2.0), N5inMlNY9iL, BLlnMMySVrQ, num4, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num4) / 2.0), LRsnM9PU9rh, num9, num4, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			}
			else
			{
				ou9nlDksAlF(model3DGroup, 0.0, num7, N5inMlNY9iL, BLlnMMySVrQ, 0.0 - num4, num3, color_, meshGeometry3D);
				ou9nlDksAlF(model3DGroup, 0.0, num8, N5inMlNY9iL, BLlnMMySVrQ, 0.0 - num4, num3, color_, meshGeometry3D);
				ou9nlDksAlF(model3DGroup, 0.0, 0.0, LRsnM9PU9rh, num9, 0.0 - num4, num3, color_, meshGeometry3D);
			}
			if (JjanMC6F3ar.HasColumnStiffener & flag)
			{
				double columnStiffenerThickness = JjanMC6F3ar.ColumnStiffenerThickness;
				double num10 = Math.Max(20.0, (N5inMlNY9iL - LRsnM9PU9rh) / 2.0 - 5.0);
				double num11 = Math.Max(40.0, num9);
				double num12 = ((!JjanMC6F3ar.AutoColumnWebStiffenerSize) ? Math.Max(20.0, JjanMC6F3ar.ColumnWebStiffenerWidth) : num10);
				double num13 = (JjanMC6F3ar.AutoColumnWebStiffenerSize ? num11 : Math.Max(40.0, JjanMC6F3ar.ColumnWebStiffenerHeight));
				double z = ((!flag) ? (-60.0) : ((0.0 - num13) / 2.0));
				HhhnlPJSnaP(model3DGroup, new Point3D(0.0, 0.0, z), num12, num13, columnStiffenerThickness, JjanMC6F3ar.ColumnWebStiffenerInnerChamferX, JjanMC6F3ar.ColumnWebStiffenerInnerChamferY, JjanMC6F3ar.ColumnWebStiffenerOuterChamferX, JjanMC6F3ar.ColumnWebStiffenerOuterChamferY, LRsnM9PU9rh / 2.0, vector3D, vector3D2, vector3D3, color_5, meshGeometry3D);
				if (flag && ((System.Windows.Controls.Primitives.ToggleButton)ShowDimensionsCheckBox).IsChecked == true)
				{
					tYTnlQs92Tg(point3D_0: new Point3D(LRsnM9PU9rh / 2.0, 0.0, 0.0 - num13), point3D_1: new Point3D(LRsnM9PU9rh / 2.0, 0.0, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: -vector3D2, double_16: 55.0, string_0: $"Hs = {Math.Round(num13)}");
					tYTnlQs92Tg(point3D_0: new Point3D(LRsnM9PU9rh / 2.0, 0.0, 0.0 - num13), point3D_1: new Point3D(LRsnM9PU9rh / 2.0 + num12, 0.0, 0.0 - num13), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: -vector3D3, double_16: 45.0, string_0: $"Ws = {Math.Round(num12)}");
				}
			}
		}
		bool flag6 = flag2 | flag4;
		double num14;
		if (flag)
		{
			num14 = 2.0 * capPlateThickness;
		}
		else
		{
			num14 = (flag6 ? capPlateThickness : 0.0);
		}
		Vector3D vector3D_ = (flag2 ? vector3D4 : vector3D2);
		Vector3D vector3D6 = (flag2 ? vector3D5 : vector3D3);
		Point3D point3D = (flag2 ? (new Point3D(0.0, 0.0, 0.0) + vector3D6 * (num14 / 2.0)) : new Point3D(0.0, 0.0, num14 / 2.0));
		if (!flag && num14 > 0.0)
		{
			x4DnlbTikH4(model3DGroup, point3D, num5, num6, num14, vector3D, vector3D_, vector3D6, color_3, meshGeometry3D);
		}
		double num15 = 850.0;
		double num16 = wHInMx5l2Eb - 2.0 * T50nMj4KS6s;
		if (flag)
		{
			double num17 = num15 / 2.0;
			double num18 = ((JjanMC6F3ar.FinPlateThickness <= 0.0) ? 12.0 : JjanMC6F3ar.FinPlateThickness);
			double num19 = g9UnMeVhZWP;
			double num20 = Math.Max(1.0, Math.Min(wHInMx5l2Eb, MqBnMcMmYGo) - capPlateThickness);
			double num21 = num5;
			double n5inMlNY9iL = N5inMlNY9iL;
			double num22 = 2.0 * capPlateThickness;
			double z2 = num22 + num20 / 2.0;
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, capPlateThickness / 2.0), num21, num6, capPlateThickness, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, capPlateThickness * 1.5), num21, num6, capPlateThickness, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, z2), num18, num19, num20, vector3D, vector3D2, vector3D3, color_4, meshGeometry3D);
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, num19 / 2.0 - num18 / 2.0, z2), n5inMlNY9iL, num18, num20, vector3D, vector3D2, vector3D3, color_7, meshGeometry3D);
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0 - (num19 / 2.0 - num18 / 2.0), z2), n5inMlNY9iL, num18, num20, vector3D, vector3D2, vector3D3, color_7, meshGeometry3D);
			x4DnlbTikH4(model3DGroup, new Point3D(0.0, 0.0, num22 + num20 + capPlateThickness / 2.0), n5inMlNY9iL, num19, capPlateThickness, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			double num23 = num2 * Math.PI / 180.0;
			double num24 = ((O45nMRT04fe <= 0.05) ? 0.0 : O45nMRT04fe) * Math.PI / 180.0;
			Vector3D vector3D7 = new Vector3D(0.0, Math.Cos(num23), 0.0 - Math.Sin(num23));
			Vector3D vector3D8 = new Vector3D(0.0, Math.Sin(num23), Math.Cos(num23));
			Vector3D vector3D9 = new Vector3D(0.0, 0.0 - Math.Cos(num24), 0.0 - Math.Sin(num24));
			Vector3D vector3D10 = new Vector3D(0.0, 0.0 - Math.Sin(num24), Math.Cos(num24));
			double num25 = num19 / 2.0;
			Point3D point3D2 = new Point3D(0.0, num25, num14);
			Point3D point3D3 = new Point3D(0.0, 0.0 - num25, num14);
			Point3D point3D4 = point3D2 + vector3D8 * (wHInMx5l2Eb / 2.0);
			Point3D point3D5 = point3D3 + vector3D10 * (MqBnMcMmYGo / 2.0);
			h4lnlZThqNR(model3DGroup, point3D4 + vector3D7 * (num17 / 2.0), num17, wHInMx5l2Eb, IYcnMmL8DxS, T50nMj4KS6s, Pu4nMNIHpJa, vector3D, vector3D7, vector3D8, color_2, meshGeometry3D);
			h4lnlZThqNR(model3DGroup, point3D5 + vector3D9 * (num17 / 2.0), num17, MqBnMcMmYGo, HDQnMTIkRqV, aiRnM3KBIR2, c7dnMZsAGDD, vector3D, vector3D9, vector3D10, color_2, meshGeometry3D);
			Point3D point3D6 = point3D4;
			vector3D4 = vector3D2;
			vector3D5 = vector3D3;
			object showDimensionsCheckBox = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
			{
				tYTnlQs92Tg(point3D_0: new Point3D((0.0 - n5inMlNY9iL) / 2.0, (0.0 - num19) / 2.0, num22 + num20 + capPlateThickness), point3D_1: new Point3D((0.0 - n5inMlNY9iL) / 2.0, num19 / 2.0, num22 + num20 + capPlateThickness), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: -vector3D, double_16: 75.0, string_0: $"Lh = {Math.Round(num19)}");
				tYTnlQs92Tg(point3D_0: new Point3D((0.0 - n5inMlNY9iL) / 2.0, num19 / 2.0, num22 + num20 + capPlateThickness), point3D_1: new Point3D(n5inMlNY9iL / 2.0, num19 / 2.0, num22 + num20 + capPlateThickness), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: vector3D3, double_16: 65.0, string_0: $"Bc = {Math.Round(n5inMlNY9iL)}");
				tYTnlQs92Tg(point3D_0: new Point3D(n5inMlNY9iL / 2.0, (0.0 - num19) / 2.0, num22), point3D_1: new Point3D(n5inMlNY9iL / 2.0, (0.0 - num19) / 2.0, num22 + num20), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: vector3D, double_16: 75.0, string_0: $"Hh = {Math.Round(num20)}");
				tYTnlQs92Tg(point3D_0: new Point3D((0.0 - num21) / 2.0, (0.0 - num6) / 2.0, 0.0), point3D_1: new Point3D((0.0 - num21) / 2.0, (0.0 - num6) / 2.0, num14), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: -vector3D, double_16: 145.0, string_0: $"2×tđ = {Math.Round(num14)}");
				tYTnlQs92Tg(point3D_0: new Point3D(num21 / 2.0, (0.0 - num6) / 2.0, 0.0), point3D_1: new Point3D(num21 / 2.0, num6 / 2.0, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: vector3D, double_16: 145.0, string_0: $"Lđ = {Math.Round(num6)}");
				tYTnlQs92Tg(point3D_0: new Point3D(n5inMlNY9iL / 2.0, num19 / 2.0 - num18, num22 + num20), point3D_1: new Point3D(n5inMlNY9iL / 2.0, num19 / 2.0, num22 + num20), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: vector3D3, double_16: 115.0, string_0: $"tv = {Math.Round(num18)}");
			}
		}
		else
		{
			double z3;
			if (flag3 | flag5)
			{
				z3 = Math.Max(5.0, JjanMC6F3ar.ClearanceGap);
			}
			else
			{
				z3 = (flag4 ? (num14 + Math.Max(40.0, JjanMC6F3ar.FinPlateHeight)) : num14);
			}
			Point3D point3D6 = (flag2 ? (new Point3D(0.0, 0.0, 0.0) + vector3D5 * (num14 + wHInMx5l2Eb / 2.0)) : (new Point3D(0.0, 0.0, z3) + vector3D5 * (wHInMx5l2Eb / 2.0)));
			Vector3D vector3D_2 = (flag5 ? vector3D2 : vector3D);
			h4lnlZThqNR(model3DGroup, point3D6, num15, wHInMx5l2Eb, IYcnMmL8DxS, T50nMj4KS6s, Pu4nMNIHpJa, vector3D_2, vector3D4, vector3D5, color_2, meshGeometry3D);
		}
		if (JjanMC6F3ar.HasBeamStiffener & flag2)
		{
			double beamStiffenerThickness = JjanMC6F3ar.BeamStiffenerThickness;
			double num26 = Math.Max(20.0, (IYcnMmL8DxS - Pu4nMNIHpJa) / 2.0);
			double num27 = Math.Max(1E-06, Math.Abs(Vector3D.DotProduct(vector3D5, vector3D3)));
			bool flag7;
			Vector3D vector3D11 = ((!(flag7 = JjanMC6F3ar.KeepBeamWebStiffenersVertical && Math.Abs(num3) > 0.0009)) ? vector3D5 : vector3D3);
			Vector3D vector3D12 = ((!flag7) ? vector3D4 : vector3D2);
			double num28 = ((!flag7) ? Math.Max(20.0, num16) : Math.Max(20.0, num16 / num27));
			double num29 = (JjanMC6F3ar.AutoBeamWebStiffenerSize ? num26 : Math.Max(20.0, Math.Min(JjanMC6F3ar.BeamWebStiffenerWidth, num26)));
			double num30 = ((!JjanMC6F3ar.AutoBeamWebStiffenerSize) ? Math.Max(20.0, Math.Min(JjanMC6F3ar.BeamWebStiffenerHeight, num28)) : num28);
			double num31 = (num28 - num30) / 2.0;
			double num32 = Math.Max(1E-06, Math.Abs(Vector3D.DotProduct(vector3D4, vector3D2)));
			double num33 = g9UnMeVhZWP / 2.0 / num32;
			double[] array = new double[2]
			{
				0.0 - num33,
				num33
			};
			foreach (double num34 in array)
			{
				Point3D point3D7 = new Point3D(0.0, 0.0, 0.0) + vector3D4 * num34;
				double num35 = (flag7 ? ((num14 + T50nMj4KS6s) / num27) : (num14 + T50nMj4KS6s));
				Point3D point3D_ = point3D7 + vector3D11 * (num35 + num31) + vector3D11 * (num30 / 2.0);
				O23nlRSKb0A(model3DGroup, point3D_, num29, num30, beamStiffenerThickness, JjanMC6F3ar.BeamWebStiffenerInnerChamferX, JjanMC6F3ar.BeamWebStiffenerInnerChamferY, Pu4nMNIHpJa / 2.0, vector3D, vector3D12, vector3D11, color_5, meshGeometry3D);
			}
			object showDimensionsCheckBox2 = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox2 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox2).IsChecked == true)
			{
				Point3D point3D8 = new Point3D(0.0, 0.0, 0.0) + vector3D4 * num33;
				double num36 = ((!flag7) ? (num14 + T50nMj4KS6s) : ((num14 + T50nMj4KS6s) / num27));
				Point3D point3D9 = point3D8 + vector3D11 * (num36 + num31) + vector3D * (Pu4nMNIHpJa / 2.0);
				Point3D point3D_2 = point3D9 + vector3D11 * num30;
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D9, point3D_2, -vector3D12, 45.0, $"Hs = {Math.Round(num30)}");
				Point3D point3D_3 = point3D9 + vector3D * num29;
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D9, point3D_3, -vector3D11, 40.0, $"Ws = {Math.Round(num29)}");
				Point3D point3D_4 = new Point3D(0.0, 0.0, 0.0) - vector3D4 * num33 + vector3D11 * (num36 + num31 + num30);
				Point3D point3D_5 = new Point3D(0.0, 0.0, 0.0) + vector3D4 * num33 + vector3D11 * (num36 + num31 + num30);
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_4, point3D_5, vector3D, 70.0, $"Sc = {Math.Round(g9UnMeVhZWP)}");
			}
		}
		double num37 = ((JjanMC6F3ar.BoltGauge <= 0.0) ? 120.0 : JjanMC6F3ar.BoltGauge);
		double double_2 = WNtnlYQ5iT0(JjanMC6F3ar.BoltDiameter.Replace("M", ""), 20.0);
		if (flag3 | flag5)
		{
			double num38 = Math.Max(6.0, JjanMC6F3ar.FinPlateThickness);
			double val = Math.Max(60.0, g9UnMeVhZWP - 2.0 * BLlnMMySVrQ - 10.0);
			double num39 = Math.Max(60.0, Math.Min(JjanMC6F3ar.FinPlateWidth, val));
			double num40 = Math.Max(60.0, JjanMC6F3ar.FinPlateHeight);
			double num41 = Math.Max(5.0, JjanMC6F3ar.ClearanceGap);
			double num42 = Math.Max(40.0, num40 - num41);
			Point3D point3D10 = new Point3D(0.0, 0.0, num41 - num40 / 2.0);
			double num43 = LRsnM9PU9rh / 2.0 + num38 / 2.0;
			double num44 = (flag3 ? (Math.Tan(num3) * num39 / 2.0) : 0.0);
			List<Point> list_ = new List<Point>
			{
				new Point((0.0 - num39) / 2.0, 0.0 - num40),
				new Point(num39 / 2.0, 0.0 - num40),
				new Point(num39 / 2.0, num44),
				new Point((0.0 - num39) / 2.0, 0.0 - num44)
			};
			Point3D point3D_6 = new Point3D(num43, 0.0, num41);
			XYinlvyNPVy(model3DGroup, list_, num38, point3D_6, vector3D2, vector3D3, vector3D, color_4, meshGeometry3D);
			int num45 = Math.Max(1, JjanMC6F3ar.NumBoltRows);
			double num46 = ((JjanMC6F3ar.BoltPitch <= 0.0) ? 80.0 : JjanMC6F3ar.BoltPitch);
			if (num45 > 1)
			{
				num46 = Math.Min(num46, Math.Max(35.0, (num39 - 40.0) / (double)(num45 - 1)));
			}
			double num47 = Math.Max(25.0, Math.Min(num42 / 2.0, num42 - 20.0));
			for (int j = 0; j < num45; j++)
			{
				double y = ((double)j - (double)(num45 - 1) / 2.0) * num46;
				Point3D point3D_7 = new Point3D(num38 / 2.0, y, 0.0 - num47);
				SHQnlBN4PTg(model3DGroup, point3D_7, double_2, num38 + LRsnM9PU9rh, vector3D2, vector3D, vector3D3, color_6, meshGeometry3D);
			}
			object showDimensionsCheckBox3 = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox3 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox3).IsChecked == true)
			{
				Point3D point3D11 = point3D10 - vector3D2 * (num39 / 2.0) + vector3D * num43;
				Point3D point3D_8 = point3D10 + vector3D2 * (num39 / 2.0) + vector3D * num43;
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D11, point3D_8, vector3D3, 45.0, $"Wm = {Math.Round(num39)}");
				Point3D point3D_9 = point3D11 - vector3D3 * (num40 / 2.0);
				Point3D point3D_10 = point3D11 + vector3D3 * (num40 / 2.0);
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_9, point3D_10, -vector3D2, 45.0, $"Hm = {Math.Round(num40)}");
			}
		}
		else if (!flag4)
		{
			if (flag)
			{
				int num48 = Math.Max(1, JjanMC6F3ar.NumBoltRows);
				double num49 = ((!(JjanMC6F3ar.BoltPitch <= 0.0)) ? JjanMC6F3ar.BoltPitch : 70.0);
				for (int k = 0; k < num48; k++)
				{
					double y2 = ((double)k - (double)(num48 - 1) / 2.0) * num49;
					Point3D point3D_11 = new Point3D((0.0 - num37) / 2.0, y2, capPlateThickness);
					Point3D point3D_12 = new Point3D(num37 / 2.0, y2, capPlateThickness);
					SHQnlBN4PTg(model3DGroup, point3D_11, double_2, 2.0 * capPlateThickness, vector3D, vector3D3, vector3D2, color_6, meshGeometry3D);
					SHQnlBN4PTg(model3DGroup, point3D_12, double_2, 2.0 * capPlateThickness, vector3D, vector3D3, vector3D2, color_6, meshGeometry3D);
				}
				object showDimensionsCheckBox4 = ShowDimensionsCheckBox;
				if (showDimensionsCheckBox4 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox4).IsChecked == true && num37 > 10.0)
				{
					tYTnlQs92Tg(point3D_0: new Point3D((0.0 - num37) / 2.0, (0.0 - num6) / 2.0, 0.0), point3D_1: new Point3D(num37 / 2.0, (0.0 - num6) / 2.0, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: -vector3D2, double_16: 55.0, string_0: $"g = {Math.Round(num37)}");
					if (num48 > 1)
					{
						double num50 = (double)(-(num48 - 1)) * num49 / 2.0;
						tYTnlQs92Tg(point3D_0: new Point3D(num37 / 2.0, num50, 0.0), point3D_1: new Point3D(num37 / 2.0, num50 + num49, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: QsbnM650hq8, vector3D_1: vector3D, double_16: 55.0, string_0: $"p = {Math.Round(num49)}");
					}
				}
			}
			else if (flag2)
			{
				int num51 = 2;
				double num52 = ((JjanMC6F3ar.BoltPitch <= 0.0) ? 150.0 : JjanMC6F3ar.BoltPitch);
				Point3D point3D12 = new Point3D(0.0, 0.0, 0.0) + vector3D5 * ((num14 + T50nMj4KS6s) / 2.0);
				for (int l = 0; l < num51; l++)
				{
					double num53 = ((double)l - (double)(num51 - 1) / 2.0) * num52;
					Point3D point3D_13 = point3D12 + vector3D * ((0.0 - num37) / 2.0) + vector3D4 * num53;
					Point3D point3D_14 = point3D12 + vector3D * (num37 / 2.0) + vector3D4 * num53;
					SHQnlBN4PTg(model3DGroup, point3D_13, double_2, num14 + T50nMj4KS6s, vector3D, vector3D5, vector3D4, color_6, meshGeometry3D);
					SHQnlBN4PTg(model3DGroup, point3D_14, double_2, num14 + T50nMj4KS6s, vector3D, vector3D5, vector3D4, color_6, meshGeometry3D);
				}
				object showDimensionsCheckBox5 = ShowDimensionsCheckBox;
				if (showDimensionsCheckBox5 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox5).IsChecked == true)
				{
					Point3D point3D_15 = point3D12 + vector3D * (num37 / 2.0) - vector3D4 * (num52 / 2.0);
					Point3D point3D_16 = point3D12 + vector3D * (num37 / 2.0) + vector3D4 * (num52 / 2.0);
					tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_15, point3D_16, vector3D, 45.0, $"p = {Math.Round(num52)}");
				}
			}
		}
		else
		{
			double num54 = Math.Max(6.0, JjanMC6F3ar.FinPlateThickness);
			double num55 = Math.Max(60.0, JjanMC6F3ar.FinPlateWidth);
			double num56 = Math.Max(40.0, JjanMC6F3ar.FinPlateHeight);
			double num57 = Math.Max(40.0, Math.Min(num56, Math.Max(80.0, num56 * 0.72)));
			Point3D point3D13 = new Point3D(0.0, 0.0, num14 + num56 / 2.0);
			Point3D point3D_17 = new Point3D(num54 / 2.0, 0.0, num14 + num57 / 2.0);
			System.Windows.Media.Color color_8 = System.Windows.Media.Color.FromArgb(a, 76, 29, 149);
			x4DnlbTikH4(model3DGroup, point3D_17, num54, num55, num57, vector3D, vector3D2, vector3D3, color_8, meshGeometry3D);
			double num58 = Math.Tan(num3) * num55 / 2.0;
			List<Point> list_2 = new List<Point>
			{
				new Point((0.0 - num55) / 2.0, 0.0 - num57),
				new Point(num55 / 2.0, 0.0 - num57),
				new Point(num55 / 2.0, num58),
				new Point((0.0 - num55) / 2.0, 0.0 - num58)
			};
			Point3D point3D_18 = new Point3D((0.0 - num54) / 2.0, 0.0, num14 + num56);
			XYinlvyNPVy(model3DGroup, list_2, num54, point3D_18, vector3D2, vector3D3, vector3D, color_4, meshGeometry3D);
			int num59 = Math.Max(1, JjanMC6F3ar.NumBoltRows);
			double num60 = ((!(JjanMC6F3ar.BoltPitch <= 0.0)) ? JjanMC6F3ar.BoltPitch : 70.0);
			if (num59 > 1)
			{
				num60 = Math.Min(num60, Math.Max(35.0, (num55 - 40.0) / (double)(num59 - 1)));
			}
			for (int m = 0; m < num59; m++)
			{
				double num61 = ((double)m - (double)(num59 - 1) / 2.0) * num60;
				Point3D point3D_19 = point3D13 + vector3D2 * num61;
				SHQnlBN4PTg(model3DGroup, point3D_19, double_2, 2.0 * num54, vector3D2, vector3D, vector3D3, color_6, meshGeometry3D);
			}
			object showDimensionsCheckBox6 = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox6 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox6).IsChecked == true)
			{
				Point3D point3D_20 = point3D13 - vector3D2 * (num55 / 2.0) + vector3D * num54;
				Point3D point3D_21 = point3D13 + vector3D2 * (num55 / 2.0) + vector3D * num54;
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_20, point3D_21, vector3D3, 50.0, $"Wm = {Math.Round(num55)}");
				Point3D point3D14 = new Point3D(num54, (0.0 - num55) / 2.0, num14);
				Point3D point3D_22 = point3D14 + vector3D3 * num56;
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D14, point3D_22, -vector3D2, 50.0, $"Hn = {Math.Round(num56)}");
			}
		}
		if (!flag)
		{
			object showDimensionsCheckBox7 = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox7 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox7).IsChecked == true && !(num14 <= 0.0))
			{
				Point3D point3D_23 = point3D + vector3D * (num5 / 2.0) + vector3D4 * (num6 / 2.0);
				Point3D point3D15 = point3D - vector3D * (num5 / 2.0) + vector3D4 * (num6 / 2.0);
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D15, point3D_23, vector3D4, 60.0, $"W = {Math.Round(num5)}");
				Point3D point3D_24 = point3D - vector3D * (num5 / 2.0) - vector3D4 * (num6 / 2.0);
				tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_24, point3D15, -vector3D, 80.0, $"L = {Math.Round(num6)}");
				if (num37 > 10.0)
				{
					Point3D point3D_25 = point3D - vector3D * (num37 / 2.0) - vector3D4 * (num6 / 2.0);
					Point3D point3D_26 = point3D + vector3D * (num37 / 2.0) - vector3D4 * (num6 / 2.0);
					tYTnlQs92Tg(meshGeometry3D2, QsbnM650hq8, point3D_25, point3D_26, -vector3D4, 50.0, $"g = {num37}");
				}
			}
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			EmissiveMaterial material = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, material));
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			EmissiveMaterial material2 = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material2));
		}
		PEnnMX7EDrD.Content = model3DGroup;
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private static void h4lnlZThqNR(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, double double_18, double double_19, double double_20, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh)
	{
		double double_21 = Math.Max(1.0, double_17 - 2.0 * double_19);
		x4DnlbTikH4(model3DGroup_0, point3D_0 + vector3D_3 * (double_17 / 2.0 - double_19 / 2.0), double_18, double_16, double_19, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
		x4DnlbTikH4(model3DGroup_0, point3D_0 - vector3D_3 * (double_17 / 2.0 - double_19 / 2.0), double_18, double_16, double_19, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
		x4DnlbTikH4(model3DGroup_0, point3D_0, double_20, double_16, double_21, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
	}

	private static void HhhnlPJSnaP(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		double num = d5WnlJ3q2N8(double_19, double_17);
		double num2 = d5WnlJ3q2N8(double_20, double_16);
		double num3 = d5WnlJ3q2N8(double_21, double_17);
		double num4 = d5WnlJ3q2N8(double_22, double_16);
		List<Point> list = new List<Point>();
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(new Point(double_17 / 2.0, 0.0));
		}
		else
		{
			list.Add(new Point(double_17 / 2.0 - num, 0.0));
			list.Add(new Point(double_17 / 2.0, num2));
		}
		list.Add(new Point(double_17 / 2.0, double_16));
		if (num3 <= 0.1 || !(num4 > 0.1))
		{
			list.Add(new Point((0.0 - double_17) / 2.0, double_16));
		}
		else
		{
			list.Add(new Point((0.0 - double_17) / 2.0 + num3, double_16));
			list.Add(new Point((0.0 - double_17) / 2.0, double_16 - num4));
		}
		list.Add(new Point((0.0 - double_17) / 2.0, 0.0));
		Point3D point3D_1 = point3D_0 + vector3D_1 * double_23;
		XYinlvyNPVy(model3DGroup_0, list, double_18, point3D_1, vector3D_3, vector3D_1, vector3D_2, color_0, lineMesh);
		Point3D point3D_2 = point3D_0 - vector3D_1 * double_23;
		XYinlvyNPVy(model3DGroup_0, list, double_18, point3D_2, vector3D_3, -vector3D_1, vector3D_2, color_0, lineMesh);
	}

	private static void O23nlRSKb0A(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double num = d5WnlJ3q2N8(double_19, double_17);
		double num2 = d5WnlJ3q2N8(double_20, double_16);
		double num3 = (0.0 - double_17) / 2.0;
		double num4 = double_17 / 2.0;
		List<Point> list = new List<Point>();
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(new Point(num3, 0.0));
		}
		else
		{
			list.Add(new Point(num3 + num, 0.0));
			list.Add(new Point(num3, num2));
		}
		list.Add(new Point(num3, double_16));
		list.Add(new Point(num4, double_16));
		if (num <= 0.1 || !(num2 > 0.1))
		{
			list.Add(new Point(num4, 0.0));
		}
		else
		{
			list.Add(new Point(num4, num2));
			list.Add(new Point(num4 - num, 0.0));
		}
		Point3D point3D_1 = point3D_0 + vector3D_1 * double_21;
		XYinlvyNPVy(model3DGroup_0, list, double_18, point3D_1, vector3D_3, vector3D_1, vector3D_2, color_0, lineMesh);
		Point3D point3D_2 = point3D_0 - vector3D_1 * double_21;
		XYinlvyNPVy(model3DGroup_0, list, double_18, point3D_2, vector3D_3, -vector3D_1, vector3D_2, color_0, lineMesh);
	}

	private static double d5WnlJ3q2N8(double double_16, double double_17)
	{
		return Math.Max(0.0, Math.Min(double_16, Math.Max(0.0, double_17 - 1.0)));
	}

	private static void ou9nlDksAlF(Model3DGroup model3DGroup_0, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		if (!(double_18 > 0.0) || double_19 <= 0.0)
		{
			return;
		}
		double x = double_16 - double_18 / 2.0;
		double x2 = double_16 + double_18 / 2.0;
		double num = double_17 - double_19 / 2.0;
		double num2 = double_17 + double_19 / 2.0;
		double z = Math.Tan(double_21) * num;
		double z2 = Math.Tan(double_21) * num2;
		Point3D[] array = new Point3D[8]
		{
			new Point3D(x, num, double_20),
			new Point3D(x2, num, double_20),
			new Point3D(x2, num2, double_20),
			new Point3D(x, num2, double_20),
			new Point3D(x, num, z),
			new Point3D(x2, num, z),
			new Point3D(x2, num2, z2),
			new Point3D(x, num2, z2)
		};
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array2 = array;
		foreach (Point3D value in array2)
		{
			meshGeometry3D.Positions.Add(value);
		}
		int[][] array3 = new int[6][]
		{
			new int[4] { 0, 1, 2, 3 },
			new int[4] { 7, 6, 5, 4 },
			new int[4] { 0, 4, 5, 1 },
			new int[4] { 2, 6, 7, 3 },
			new int[4] { 0, 3, 7, 4 },
			new int[4] { 1, 5, 6, 2 }
		};
		foreach (int[] array4 in array3)
		{
			meshGeometry3D.TriangleIndices.Add(array4[0]);
			meshGeometry3D.TriangleIndices.Add(array4[1]);
			meshGeometry3D.TriangleIndices.Add(array4[2]);
			meshGeometry3D.TriangleIndices.Add(array4[0]);
			meshGeometry3D.TriangleIndices.Add(array4[2]);
			meshGeometry3D.TriangleIndices.Add(array4[3]);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null)
		{
			array3 = new int[12][]
			{
				new int[2] { 0, 1 },
				new int[2] { 1, 2 },
				new int[2] { 2, 3 },
				new int[2] { 3, 0 },
				new int[2] { 4, 5 },
				new int[2] { 5, 6 },
				new int[2] { 6, 7 },
				new int[2] { 7, 4 },
				new int[2] { 0, 4 },
				new int[2] { 1, 5 },
				new int[2] { 2, 6 },
				new int[2] { 3, 7 }
			};
			foreach (int[] array5 in array3)
			{
				FTqnlwYe7uA(lineMesh, array[array5[0]], array[array5[1]]);
			}
		}
	}

	private static void x4DnlbTikH4(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, double double_18, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		if (!(double_16 > 0.0) || double_17 <= 0.0 || double_18 <= 0.0)
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_16 / 2.0;
		double num2 = double_17 / 2.0;
		double num3 = double_18 / 2.0;
		Point3D[] array = new Point3D[8]
		{
			point3D_0 - vector3D_1 * num - vector3D_2 * num2 - vector3D_3 * num3,
			point3D_0 + vector3D_1 * num - vector3D_2 * num2 - vector3D_3 * num3,
			point3D_0 + vector3D_1 * num + vector3D_2 * num2 - vector3D_3 * num3,
			point3D_0 - vector3D_1 * num + vector3D_2 * num2 - vector3D_3 * num3,
			point3D_0 - vector3D_1 * num - vector3D_2 * num2 + vector3D_3 * num3,
			point3D_0 + vector3D_1 * num - vector3D_2 * num2 + vector3D_3 * num3,
			point3D_0 + vector3D_1 * num + vector3D_2 * num2 + vector3D_3 * num3,
			point3D_0 - vector3D_1 * num + vector3D_2 * num2 + vector3D_3 * num3
		};
		Point3D[] array2 = array;
		foreach (Point3D value in array2)
		{
			meshGeometry3D.Positions.Add(value);
		}
		int[][] array3 = new int[6][]
		{
			new int[4] { 0, 1, 2, 3 },
			new int[4] { 7, 6, 5, 4 },
			new int[4] { 0, 4, 5, 1 },
			new int[4] { 2, 6, 7, 3 },
			new int[4] { 0, 3, 7, 4 },
			new int[4] { 1, 5, 6, 2 }
		};
		foreach (int[] array4 in array3)
		{
			meshGeometry3D.TriangleIndices.Add(array4[0]);
			meshGeometry3D.TriangleIndices.Add(array4[1]);
			meshGeometry3D.TriangleIndices.Add(array4[2]);
			meshGeometry3D.TriangleIndices.Add(array4[0]);
			meshGeometry3D.TriangleIndices.Add(array4[2]);
			meshGeometry3D.TriangleIndices.Add(array4[3]);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null)
		{
			array3 = new int[12][]
			{
				new int[2] { 0, 1 },
				new int[2] { 1, 2 },
				new int[2] { 2, 3 },
				new int[2] { 3, 0 },
				new int[2] { 4, 5 },
				new int[2] { 5, 6 },
				new int[2] { 6, 7 },
				new int[2] { 7, 4 },
				new int[2] { 0, 4 },
				new int[2] { 1, 5 },
				new int[2] { 2, 6 },
				new int[2] { 3, 7 }
			};
			foreach (int[] array5 in array3)
			{
				FTqnlwYe7uA(lineMesh, array[array5[0]], array[array5[1]]);
			}
		}
	}

	private static void XYinlvyNPVy(Model3DGroup model3DGroup_0, List<Point> list_1, double double_16, Point3D point3D_0, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count < 3 || !(double_16 > 0.0))
		{
			return;
		}
		int count = list_1.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_16 / 2.0;
		Point3D[] array = new Point3D[2 * count];
		for (int i = 0; i < count; i++)
		{
			Point val = list_1[i];
			array[i] = point3D_0 + vector3D_1 * val.X + vector3D_2 * val.Y - vector3D_3 * num;
			meshGeometry3D.Positions.Add(array[i]);
		}
		for (int j = 0; j < count; j++)
		{
			Point val2 = list_1[j];
			array[count + j] = point3D_0 + vector3D_1 * val2.X + vector3D_2 * val2.Y + vector3D_3 * num;
			meshGeometry3D.Positions.Add(array[count + j]);
		}
		for (int k = 1; k < count - 1; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
			meshGeometry3D.TriangleIndices.Add(count);
			meshGeometry3D.TriangleIndices.Add(count + k);
			meshGeometry3D.TriangleIndices.Add(count + k + 1);
		}
		for (int l = 0; l < count; l++)
		{
			int num2 = (l + 1) % count;
			meshGeometry3D.TriangleIndices.Add(l);
			meshGeometry3D.TriangleIndices.Add(num2);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(l);
			meshGeometry3D.TriangleIndices.Add(count + num2);
			meshGeometry3D.TriangleIndices.Add(count + l);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null)
		{
			for (int m = 0; m < count; m++)
			{
				int num3 = (m + 1) % count;
				FTqnlwYe7uA(lineMesh, array[m], array[num3]);
				FTqnlwYe7uA(lineMesh, array[count + m], array[count + num3]);
				FTqnlwYe7uA(lineMesh, array[m], array[count + m]);
			}
		}
	}

	private static void SHQnlBN4PTg(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		vector3D_1.Normalize();
		vector3D_2.Normalize();
		vector3D_3.Normalize();
		double double_18 = double_16 / 2.0;
		double double_19 = double_16 * 0.92;
		double num = double_16 * 0.65;
		double num2 = double_16 * 0.8;
		double num3 = Math.Max(3.0, double_16 * 0.18);
		double double_20 = double_16 * 1.05;
		double num4 = double_17 / 2.0;
		System.Windows.Media.Color color_1 = System.Windows.Media.Color.FromRgb(148, 163, 184);
		Point3D point3D_1 = point3D_0 - vector3D_2 * (num4 + num3 + num2 + 5.0);
		Point3D point3D_2 = point3D_0 + vector3D_2 * (num4 + num3);
		P0mnlh3csXM(model3DGroup_0, point3D_1, point3D_2, double_18, color_0);
		P0mnlh3csXM(model3DGroup_0, point3D_0 + vector3D_2 * num4, point3D_0 + vector3D_2 * (num4 + num3), double_20, color_1);
		ChknlGFGnNN(model3DGroup_0, point3D_0, double_19, num4 + num3, num4 + num3 + num, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
		P0mnlh3csXM(model3DGroup_0, point3D_0 - vector3D_2 * (num4 + num3), point3D_0 - vector3D_2 * num4, double_20, color_1);
		ChknlGFGnNN(model3DGroup_0, point3D_0, double_19, 0.0 - num4 - num3 - num2, 0.0 - num4 - num3, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
	}

	private static void ChknlGFGnNN(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_16, double double_17, double double_18, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			Vector3D vector3D = vector3D_1 * (double_16 * Math.Cos(num)) + vector3D_3 * (double_16 * Math.Sin(num));
			array[i] = point3D_0 + vector3D_2 * double_17 + vector3D;
			array2[i] = point3D_0 + vector3D_2 * double_18 + vector3D;
			meshGeometry3D.Positions.Add(array[i]);
		}
		Point3D[] array3 = array2;
		foreach (Point3D value in array3)
		{
			meshGeometry3D.Positions.Add(value);
		}
		for (int k = 1; k < 5; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(6 + k);
			meshGeometry3D.TriangleIndices.Add(6 + k + 1);
		}
		for (int l = 0; l < 6; l++)
		{
			int num2 = (l + 1) % 6;
			meshGeometry3D.TriangleIndices.Add(l);
			meshGeometry3D.TriangleIndices.Add(num2);
			meshGeometry3D.TriangleIndices.Add(6 + num2);
			meshGeometry3D.TriangleIndices.Add(l);
			meshGeometry3D.TriangleIndices.Add(6 + num2);
			meshGeometry3D.TriangleIndices.Add(6 + l);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 30.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null)
		{
			for (int m = 0; m < 6; m++)
			{
				int num3 = (m + 1) % 6;
				FTqnlwYe7uA(lineMesh, array[m], array[num3], 1.2);
				FTqnlwYe7uA(lineMesh, array2[m], array2[num3], 1.2);
				FTqnlwYe7uA(lineMesh, array[m], array2[m], 1.2);
			}
		}
	}

	private static void P0mnlh3csXM(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, double double_16, System.Windows.Media.Color color_0)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 1E-06)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : new Vector3D(0.0, 0.0, 1.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			int num = 16;
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			for (int i = 0; i < num; i++)
			{
				double num2 = (double)i * 2.0 * Math.PI / (double)num;
				Vector3D vector3D3 = vector3D * (double_16 * Math.Cos(num2)) + vector3D2 * (double_16 * Math.Sin(num2));
				meshGeometry3D.Positions.Add(point3D_0 + vector3D3);
				meshGeometry3D.Positions.Add(point3D_1 + vector3D3);
			}
			for (int j = 0; j < num; j++)
			{
				int num3 = (j + 1) % num;
				int value = j * 2;
				int value2 = j * 2 + 1;
				int value3 = num3 * 2;
				int value4 = num3 * 2 + 1;
				meshGeometry3D.TriangleIndices.Add(value);
				meshGeometry3D.TriangleIndices.Add(value3);
				meshGeometry3D.TriangleIndices.Add(value2);
				meshGeometry3D.TriangleIndices.Add(value2);
				meshGeometry3D.TriangleIndices.Add(value3);
				meshGeometry3D.TriangleIndices.Add(value4);
			}
			int count = meshGeometry3D.Positions.Count;
			meshGeometry3D.Positions.Add(point3D_0);
			int count2 = meshGeometry3D.Positions.Count;
			meshGeometry3D.Positions.Add(point3D_1);
			for (int k = 0; k < num; k++)
			{
				int num4 = (k + 1) % num;
				int value5 = k * 2;
				int value6 = num4 * 2;
				int value7 = k * 2 + 1;
				int value8 = num4 * 2 + 1;
				meshGeometry3D.TriangleIndices.Add(count);
				meshGeometry3D.TriangleIndices.Add(value6);
				meshGeometry3D.TriangleIndices.Add(value5);
				meshGeometry3D.TriangleIndices.Add(count2);
				meshGeometry3D.TriangleIndices.Add(value7);
				meshGeometry3D.TriangleIndices.Add(value8);
			}
			DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial)
			{
				BackMaterial = diffuseMaterial
			});
		}
	}

	private static void FTqnlwYe7uA(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_16 = 1.5)
	{
		Vector3D vector3D = point3D_1 - point3D_0;
		if (vector3D.Length >= 1E-06)
		{
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) <= 0.9) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(1.0, 0.0, 0.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			double num = double_16 / 2.0;
			Vector3D vector3D3 = vector3D2 * num;
			Vector3D vector3D4 = vector * num;
			Point3D[] array = new Point3D[8]
			{
				point3D_0 - vector3D3 - vector3D4,
				point3D_0 + vector3D3 - vector3D4,
				point3D_0 + vector3D3 + vector3D4,
				point3D_0 - vector3D3 + vector3D4,
				point3D_1 - vector3D3 - vector3D4,
				point3D_1 + vector3D3 - vector3D4,
				point3D_1 + vector3D3 + vector3D4,
				point3D_1 - vector3D3 + vector3D4
			};
			int count = meshGeometry3D_0.Positions.Count;
			Point3D[] array2 = array;
			foreach (Point3D value in array2)
			{
				meshGeometry3D_0.Positions.Add(value);
			}
			int[][] array3 = new int[6][]
			{
				new int[4] { 0, 1, 2, 3 },
				new int[4] { 4, 7, 6, 5 },
				new int[4] { 0, 4, 5, 1 },
				new int[4] { 1, 5, 6, 2 },
				new int[4] { 2, 6, 7, 3 },
				new int[4] { 3, 7, 4, 0 }
			};
			foreach (int[] array4 in array3)
			{
				meshGeometry3D_0.TriangleIndices.Add(count + array4[0]);
				meshGeometry3D_0.TriangleIndices.Add(count + array4[1]);
				meshGeometry3D_0.TriangleIndices.Add(count + array4[2]);
				meshGeometry3D_0.TriangleIndices.Add(count + array4[0]);
				meshGeometry3D_0.TriangleIndices.Add(count + array4[2]);
				meshGeometry3D_0.TriangleIndices.Add(count + array4[3]);
			}
		}
	}

	private static void tYTnlQs92Tg(MeshGeometry3D meshGeometry3D_0, List<qqyFEqTYXqq3yfpfvPFj> list_1, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_1, double double_16, string string_0)
	{
		if (vector3D_1.Length <= 0.0001)
		{
			vector3D_1 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_1.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_1 * double_16;
		Point3D point3D2 = point3D_1 + vector3D_1 * double_16;
		FTqnlwYe7uA(meshGeometry3D_0, point3D_0, point3D + vector3D_1 * 12.0, 0.6);
		FTqnlwYe7uA(meshGeometry3D_0, point3D_1, point3D2 + vector3D_1 * 12.0, 0.6);
		FTqnlwYe7uA(meshGeometry3D_0, point3D, point3D2, 1.2);
		Vector3D vector3D = point3D2 - point3D;
		if (!(vector3D.Length <= 0.0001))
		{
			vector3D.Normalize();
		}
		Vector3D vector3D2 = vector3D + vector3D_1;
		if (vector3D2.Length > 0.0001)
		{
			vector3D2.Normalize();
		}
		FTqnlwYe7uA(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0);
		FTqnlwYe7uA(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0);
		list_1.Add(new qqyFEqTYXqq3yfpfvPFj
		{
			P1 = point3D,
			NrsTY0NHbIV = point3D2,
			Text = string_0
		});
	}

	private void dMLnl6Re621()
	{
		if (Tx9nMrOwDXe != null)
		{
			double num = TvwnMbyuPka * Math.PI / 180.0;
			double num2 = bXOnMvqZvN5 * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D(num3 * Math.Sin(num), (0.0 - num3) * Math.Cos(num), Math.Sin(num2));
			vector3D.Normalize();
			double num4 = 1200.0 / YaSnMBBkDh8;
			Point3D point3D = new Point3D(PVbnMQWUB8L.X, PVbnMQWUB8L.Y, PVbnMQWUB8L.Z);
			((ProjectionCamera)Tx9nMrOwDXe).Position = point3D + vector3D * num4;
			((ProjectionCamera)Tx9nMrOwDXe).LookDirection = -vector3D;
			((ProjectionCamera)Tx9nMrOwDXe).UpDirection = new Vector3D(0.0, 0.0, 1.0);
			((OrthographicCamera)Tx9nMrOwDXe).Width = 1000.0 / YaSnMBBkDh8;
		}
	}

	private void D2fnlrKaGf0()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || ViewportContainer == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		ReknlX9Hp9A();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked != true)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || actualHeight < 50.0)
		{
			return;
		}
		foreach (qqyFEqTYXqq3yfpfvPFj item in QsbnM650hq8)
		{
			Point3D point3D_ = new Point3D((item.P1.X + item.NrsTY0NHbIV.X) / 2.0, (item.P1.Y + item.NrsTY0NHbIV.Y) / 2.0, (item.P1.Z + item.NrsTY0NHbIV.Z) / 2.0);
			Point val = NJ8nl0dTidU(point3D_, actualWidth, actualHeight);
			if (!(val.X < 0.0) && !(val.X > actualWidth) && !(val.Y < 0.0) && !(val.Y > actualHeight))
			{
				Border border = new Border
				{
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(180, 24, 24, 36)),
					BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(3.0),
					Padding = new Thickness(4.0, 1.0, 4.0, 1.0)
				};
				TextBlock child = new TextBlock
				{
					Text = item.Text,
					FontSize = 10.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248))
				};
				border.Child = child;
				border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double x = val.X;
				Size desiredSize = border.DesiredSize;
				Canvas.SetLeft(border, x - desiredSize.Width / 2.0);
				double y = val.Y;
				desiredSize = border.DesiredSize;
				Canvas.SetTop(border, y - desiredSize.Height / 2.0);
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(border);
			}
		}
	}

	private void ReknlX9Hp9A()
	{
		if (PreviewCanvas == null)
		{
			return;
		}
		StackPanel KOOTYyjeED2 = new StackPanel
		{
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(205, 15, 23, 42))
		};
		Action<string, string, System.Windows.Media.Color> action = (string title, string detail, System.Windows.Media.Color color) =>
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
			};
			stackPanel.Children.Add(new System.Windows.Shapes.Rectangle
			{
				Width = 12.0,
				Height = 12.0,
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
				StrokeThickness = 1.0,
				Margin = new Thickness(0.0, 2.0, 7.0, 0.0)
			});
			StackPanel stackPanel2 = new StackPanel
			{
				Children = { (UIElement)new TextBlock
				{
					Text = title,
					FontSize = 10.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = Brushes.White
				} }
			};
			if (!string.IsNullOrWhiteSpace(detail))
			{
				stackPanel2.Children.Add(new TextBlock
				{
					Text = detail,
					FontSize = 9.5,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184))
				});
			}
			stackPanel.Children.Add(stackPanel2);
			KOOTYyjeED2.Children.Add(stackPanel);
		};
		string value = ((wTynMHqsHO6 == null) ? "Chưa chọn cột" : $"{wTynMHqsHO6.Name} (ID: {wTynMHqsHO6.Id.bqynAg4Pog4()})");
		action("Cột thép", $"{value} | H={Math.Round(g9UnMeVhZWP)} × B={Math.Round(N5inMlNY9iL)}", (JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted) ? System.Windows.Media.Color.FromRgb(220, 38, 38) : System.Windows.Media.Color.FromRgb(249, 115, 22));
		string value2 = ((aOUnMUCOwy6 != null) ? $"{aOUnMUCOwy6.Name} (ID: {aOUnMUCOwy6.Id.bqynAg4Pog4()})" : "Chưa chọn kèo");
		string text = $"{value2} | H={Math.Round(wHInMx5l2Eb)} × B={Math.Round(IYcnMmL8DxS)}";
		if (JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02RidgeFlangeBolted)
		{
			string text2 = ((pvmnMLY2id6 == null) ? "chưa chọn nhánh 2" : $"{pvmnMLY2id6.Name} (ID: {pvmnMLY2id6.Id.bqynAg4Pog4()}, H={Math.Round(MqBnMcMmYGo)} × B={Math.Round(HDQnMTIkRqV)})");
			text = text + " | Nhánh 2: " + text2;
		}
		action("Kèo thép", text, (JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted) ? System.Windows.Media.Color.FromRgb(37, 99, 235) : System.Windows.Media.Color.FromRgb(94, 133, 132));
		if (JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted)
		{
			action(pdcnlj8WBEy(JjanMC6F3ar.JointMode).Replace("PHỐI CẢNH 3D ", ""), "", System.Windows.Media.Color.FromRgb(34, 197, 94));
		}
		else
		{
			action("Bản đáy + bản nắp + bản bụng tim", "Màu tím", System.Windows.Media.Color.FromRgb(67, 56, 202));
			action("Hai bản chặn đầu kèo", "Màu xanh lá", System.Windows.Media.Color.FromRgb(74, 222, 128));
		}
		if (SWynlmLeFJ8(JjanMC6F3ar.JointMode))
		{
			action("Bản đứng / bản bụng liên kết", "", System.Windows.Media.Color.FromRgb(124, 58, 237));
		}
		action("Bu lông liên kết", $"{JjanMC6F3ar.BoltDiameter} | {JjanMC6F3ar.NumBoltRows} hàng", System.Windows.Media.Color.FromRgb(234, 179, 8));
		Border element = new Border
		{
			Child = KOOTYyjeED2,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element);
	}

	private Point NJ8nl0dTidU(Point3D point3D_0, double double_16, double double_17)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Tx9nMrOwDXe == null)
		{
			return new Point(-100.0, -100.0);
		}
		Vector3D lookDirection = ((ProjectionCamera)Tx9nMrOwDXe).LookDirection;
		lookDirection.Normalize();
		Vector3D upDirection = ((ProjectionCamera)Tx9nMrOwDXe).UpDirection;
		upDirection.Normalize();
		Vector3D vector3D = Vector3D.CrossProduct(lookDirection, upDirection);
		vector3D.Normalize();
		Vector3D vector = Vector3D.CrossProduct(vector3D, lookDirection);
		vector.Normalize();
		Vector3D vector2 = point3D_0 - (((ProjectionCamera)Tx9nMrOwDXe).Position + lookDirection * 500.0);
		double num = Vector3D.DotProduct(vector2, vector3D);
		double num2 = Vector3D.DotProduct(vector2, vector);
		double width = ((OrthographicCamera)Tx9nMrOwDXe).Width;
		double num3 = width * (double_17 / double_16);
		double num4 = double_16 / 2.0 + num / width * double_16;
		double num5 = double_17 / 2.0 - num2 / num3 * double_17;
		return new Point(num4, num5);
	}

	private void WmGnl2kqBPq(object sender, MouseWheelEventArgs e)
	{
		YaSnMBBkDh8 *= ((e.Delta <= 0) ? 0.85 : 1.15);
		YaSnMBBkDh8 = Math.Max(0.2, Math.Min(YaSnMBBkDh8, 5.0));
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void X81nlfu0m1i(object sender, MouseButtonEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (WMenMw3h6Um = Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119));
		pl1nMhF79yg = !flag;
		UkGnMGtPH78 = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
		((FrameworkElement)ViewportContainer).Cursor = (flag ? Cursors.SizeAll : Cursors.Hand);
		e.Handled = true;
	}

	private void xTYnlI47pX9(object sender, MouseButtonEventArgs e)
	{
		pl1nMhF79yg = false;
		WMenMw3h6Um = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		e.Handled = true;
	}

	private void pajnly3Eouy(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		WMenMw3h6Um = true;
		pl1nMhF79yg = false;
		UkGnMGtPH78 = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.SizeAll;
		e.Handled = true;
	}

	private void u65nlSi4EFG(object sender, MouseButtonEventArgs e)
	{
		WMenMw3h6Um = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		e.Handled = true;
	}

	private void dumnlWNcYGc(object sender, MouseButtonEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			WMenMw3h6Um = true;
			pl1nMhF79yg = false;
			UkGnMGtPH78 = e.GetPosition((IInputElement)ViewportContainer);
			((UIElement)ViewportContainer).CaptureMouse();
			((FrameworkElement)ViewportContainer).Cursor = Cursors.SizeAll;
			e.Handled = true;
		}
	}

	private void X35nl8O9OrT(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			WMenMw3h6Um = false;
			((UIElement)ViewportContainer).ReleaseMouseCapture();
			((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void TX2nl5UMhtT(object sender, MouseEventArgs e)
	{
		pl1nMhF79yg = false;
		WMenMw3h6Um = false;
		if (ViewportContainer != null)
		{
			((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		}
	}

	private void mtlnlugrRWt(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (pl1nMhF79yg || WMenMw3h6Um)
		{
			Point position = e.GetPosition((IInputElement)ViewportContainer);
			Vector val = position - UkGnMGtPH78;
			UkGnMGtPH78 = position;
			if (pl1nMhF79yg)
			{
				TvwnMbyuPka += val.X * 0.4;
				bXOnMvqZvN5 += val.Y * 0.4;
				bXOnMvqZvN5 = Math.Max(-85.0, Math.Min(85.0, bXOnMvqZvN5));
			}
			else if (WMenMw3h6Um)
			{
				double num = 1000.0 / YaSnMBBkDh8 / ((((FrameworkElement)ViewportContainer).ActualWidth <= 0.0) ? 800.0 : ((FrameworkElement)ViewportContainer).ActualWidth);
				Vector3D lookDirection = ((ProjectionCamera)Tx9nMrOwDXe).LookDirection;
				lookDirection.Normalize();
				Vector3D upDirection = ((ProjectionCamera)Tx9nMrOwDXe).UpDirection;
				upDirection.Normalize();
				Vector3D vector3D = Vector3D.CrossProduct(lookDirection, upDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, lookDirection);
				vector3D2.Normalize();
				PVbnMQWUB8L -= vector3D * (val.X * num) - vector3D2 * (val.Y * num);
			}
			dMLnl6Re621();
			D2fnlrKaGf0();
		}
	}

	private void cWynl1YSK9d(object sender, RoutedEventArgs e)
	{
		TvwnMbyuPka = 45.0;
		bXOnMvqZvN5 = 30.0;
		PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void yGJnl70slxx(object sender, RoutedEventArgs e)
	{
		TvwnMbyuPka = 0.0;
		bXOnMvqZvN5 = 0.0;
		PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void ghTnlOW0hiy(object sender, RoutedEventArgs e)
	{
		TvwnMbyuPka = 90.0;
		bXOnMvqZvN5 = 0.0;
		PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void bpEnlqG9ixa(object sender, RoutedEventArgs e)
	{
		TvwnMbyuPka = 0.0;
		bXOnMvqZvN5 = 85.0;
		PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void v0pnlgBemvX(object sender, RoutedEventArgs e)
	{
		TvwnMbyuPka = 45.0;
		bXOnMvqZvN5 = 30.0;
		YaSnMBBkDh8 = 1.0;
		PVbnMQWUB8L = new Vector3D(0.0, 0.0, 0.0);
		dMLnl6Re621();
		D2fnlrKaGf0();
	}

	private void Uu4nla9oAXm(object sender, RoutedEventArgs e)
	{
		D2fnlrKaGf0();
	}

	private void Wp7nlK75ly3(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TransparencyText != null)
		{
			TransparencyText.Text = $"Trong suốt: {Math.Round(e.NewValue)}%";
		}
		qaNnl3XvRSd();
	}

	private void x96nlEFPrBQ(object sender, SizeChangedEventArgs e)
	{
		D2fnlrKaGf0();
	}

	private void Aymnl47hmR5()
	{
		double designAxialForceN = JjanMC6F3ar.DesignAxialForceN;
		double designShearForceV = JjanMC6F3ar.DesignShearForceV;
		bool flag = JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02RidgeFlangeBolted || JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02aSlopedFlangeBolted;
		int num = Math.Max(1, JjanMC6F3ar.NumBoltRows * ((!flag) ? 1 : 2));
		double num2 = Math.Max(1.0, JjanMC6F3ar.CapPlateWidth * JjanMC6F3ar.CapPlateLength);
		double double_ = designAxialForceN * 1000.0 / (num2 * 14.5);
		double double_2 = designShearForceV / (double)num / 85.0;
		double double_3 = designAxialForceN * 1000.0 / Math.Max(1.0, LRsnM9PU9rh * (IYcnMmL8DxS + 50.0) * 210.0);
		J7Qnlo22fVv(CalcBearingText, (!flag && JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo03aWebPlateOnCap) ? "Ép Mặt Đỉnh Cột" : "Ép Mặt Bản Nắp", double_);
		J7Qnlo22fVv(CalcShearBoltText, "Cắt Bu Lông", double_2);
		J7Qnlo22fVv(CalcWebCripplingText, "Bụng Cột Chịu Nén", double_3);
	}

	private void J7Qnlo22fVv(TextBlock? label, string string_0, double double_16)
	{
		if (label != null)
		{
			string value = ((double_16 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
			string value2 = ((double_16 > 1.0) ? "#FF5252" : "#4CAF50");
			label.Text = $"• {string_0}: {double_16:F2} [{value}]";
			label.Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(value2));
		}
	}

	public void Ke0nlksuYMp()
	{
		try
		{
			SelectionPromptBanner.Show("Dầm Gác Đỉnh Cột", "Chọn cột thép...");
			Autodesk.Revit.DB.Reference reference = X4pnlzg3SbZ.Selection.PickObject(ObjectType.Element, new StructuralColumnSelectionFilter(), "Chon mot cot.");
			if (reference == null)
			{
				return;
			}
			wTynMHqsHO6 = tDwnMVbfQ6F.GetElement(reference) as FamilyInstance;
			SelectionPromptBanner.Show("Dầm Gác Đỉnh Cột", "Chọn Dầm / Kèo Thép gác qua đỉnh cột...");
			Autodesk.Revit.DB.Reference reference2 = X4pnlzg3SbZ.Selection.PickObject(ObjectType.Element, new BeamOverColumnStructuralFramingSelectionFilter(), "Chon dam/keo thep.");
			if (reference2 == null)
			{
				return;
			}
			aOUnMUCOwy6 = tDwnMVbfQ6F.GetElement(reference2) as FamilyInstance;
			pvmnMLY2id6 = null;
			if (JjanMC6F3ar.JointMode == BeamOverColumnJointMode.Keo02RidgeFlangeBolted)
			{
				SelectionPromptBanner.Show("Dầm Gác Đỉnh Cột", "Chọn nhánh kèo thép thứ hai tại đỉnh nóc...");
				Autodesk.Revit.DB.Reference reference3 = X4pnlzg3SbZ.Selection.PickObject(ObjectType.Element, new BeamOverColumnStructuralFramingSelectionFilter(), "Chon nhanh keo thep thu hai tai dinh noc.");
				if (reference3 == null)
				{
					return;
				}
				pvmnMLY2id6 = tDwnMVbfQ6F.GetElement(reference3) as FamilyInstance;
				if (pvmnMLY2id6 == null || pvmnMLY2id6.Id.bqynAg4Pog4() == aOUnMUCOwy6.Id.bqynAg4Pog4())
				{
					TaskDialog.Show("HT-Structural", "Kèo 02 cần hai nhánh kèo khác nhau tại đỉnh nóc.");
					pvmnMLY2id6 = null;
					return;
				}
			}
			EiWnezAWcQZ();
			qaNnl3XvRSd();
			Aymnl47hmR5();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi khi chon cau kien: ", ex2);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	private void G72nlAwNCOS(object sender, RoutedEventArgs e)
	{
		Ke0nlksuYMp();
	}

	private void Bk7nlFi1Qss(object sender, RoutedEventArgs e)
	{
		if (wTynMHqsHO6 == null || aOUnMUCOwy6 == null)
		{
			TaskDialog.Show("HT-Structural", "Vui long chon Cot va Dam thep truoc khi ap dung.");
			Ke0nlksuYMp();
			return;
		}
		SteelBeamOverColumnConfig jjanMC6F3ar;
		object obj;
		if (JjanMC6F3ar.JointMode != BeamOverColumnJointMode.Keo02RidgeFlangeBolted || pvmnMLY2id6 != null)
		{
			kldnlNq5gTq();
			JjanMC6F3ar.ColumnId = wTynMHqsHO6.Id.ToString();
			JjanMC6F3ar.BeamId = aOUnMUCOwy6.Id.ToString();
			jjanMC6F3ar = JjanMC6F3ar;
			FamilyInstance? familyInstance = pvmnMLY2id6;
			if (familyInstance == null)
			{
				obj = null;
			}
			else
			{
				obj = familyInstance.Id.ToString();
				if (obj != null)
				{
					goto IL_008c;
				}
			}
			obj = "";
			goto IL_008c;
		}
		TaskDialog.Show("HT-Structural", "Kèo 02 cần chọn cột và hai nhánh kèo tại đỉnh nóc.");
		Ke0nlksuYMp();
		return;
		IL_008c:
		jjanMC6F3ar.Beam2Id = (string)obj;
		djAnMs3Y13y.jkOTRYfgDc((UIApplication uiapplication_1) =>
		{
			if (SteelBeamOverColumnService.Thes90lgJb8(uiapplication_1.ActiveUIDocument.Document, wTynMHqsHO6, aOUnMUCOwy6, pvmnMLY2id6, JjanMC6F3ar, JjanMC6F3ar.CreatedHandles, out var list_))
			{
				JjanMC6F3ar.CreatedHandles = list_;
				SteelBeamOverColumnConfigStorage.FUlTUm6mRsn(wTynMHqsHO6, JjanMC6F3ar);
				TaskDialog.Show("HT-Structural", "Da tao thanh cong lien ket Dam Gac Dinh Cot!");
			}
			else
			{
				TaskDialog.Show("HT-Structural", "Loi khi tao lien ket: " + SteelBeamOverColumnService.LastErrorMessage);
			}
		});
		i0XnMnFD9WP.Raise();
	}

	private double WNtnlYQ5iT0(string string_0, double double_16)
	{
		if (double.TryParse(string_0, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return double_16;
	}

	private void hninldAfi4c(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (comboBox_0 == null)
		{
			return;
		}
		foreach (ComboBoxItem item in (IEnumerable)comboBox_0.Items)
		{
			if (string.Equals(item.Content?.ToString(), string_0, StringComparison.OrdinalIgnoreCase))
			{
				comboBox_0.SelectedItem = item;
				break;
			}
		}
	}


	[CompilerGenerated]
	private void UAPnlpW0Jpq(UIApplication uiapplication_1)
	{
		if (SteelBeamOverColumnService.Thes90lgJb8(uiapplication_1.ActiveUIDocument.Document, wTynMHqsHO6, aOUnMUCOwy6, pvmnMLY2id6, JjanMC6F3ar, JjanMC6F3ar.CreatedHandles, out var list_))
		{
			JjanMC6F3ar.CreatedHandles = list_;
			SteelBeamOverColumnConfigStorage.FUlTUm6mRsn(wTynMHqsHO6, JjanMC6F3ar);
			TaskDialog.Show("HT-Structural", "Da tao thanh cong lien ket Dam Gac Dinh Cot!");
		}
		else
		{
			TaskDialog.Show("HT-Structural", "Loi khi tao lien ket: " + SteelBeamOverColumnService.LastErrorMessage);
		}
	}

	internal static bool R4qqWWhafo4PmLjcK5Vl()
	{
		return BXIIb0ha2RnGyXHOPuqb == null;
	}
}
