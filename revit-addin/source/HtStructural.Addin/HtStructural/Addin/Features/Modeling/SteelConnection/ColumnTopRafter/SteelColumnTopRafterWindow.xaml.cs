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
using HtStructural.Addin.Features.Modeling.SteelConnection.BeamOverColumn;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.ColumnTopRafter;

public partial class SteelColumnTopRafterWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera K5MneE6s3rp;
	private class QuKmCTTYwcYtRykB5GcZ
	{
		public Point3D P1;

		public Point3D eXpTYQamfHM;

		public string Text = "";

		internal static object fepsO2r0MDKAo3qswZEJ;

		internal static bool wAqNWLr09Y7JE5PetVau()
		{
			return fepsO2r0MDKAo3qswZEJ == null;
		}
	}

	private readonly UIApplication ircneJDBS9O;

	private readonly UIDocument hugneDeA3I8;

	private readonly Document aoZnebhe1RP;

	private readonly ExternalEvent WagnevWGxJl;

	private readonly SteelColumnTopRafterHandler Hd7neB4qxhh;

	private FamilyInstance? zwGneGrhxr3;

	private FamilyInstance? ADDnehtEmVs;

	private FamilyInstance? rsCnewJUDI6;

	private SteelColumnTopRafterConfig GnPneQBlqDG = new SteelColumnTopRafterConfig();

	private Dictionary<string, SteelColumnTopRafterConfig> Ejene6f5V5K = new Dictionary<string, SteelColumnTopRafterConfig>();

	private double wgmnermlJHm = 350.0;

	private double AMjneX48iIV = 250.0;

	private double W62ne0CI1QE = 14.0;

	private double up6ne2FRnmT = 9.0;

	private double fB5nefL4wLj = 450.0;

	private double OWAneIegCRW = 200.0;

	private double mUaneyHTdqn = 12.0;

	private double n5wneSEIVIU = 8.0;

	private double MpVneWAFru6 = 10.0;

	private bool eo4ne8rMiw2;

	private bool kV1ne5o5TA6;

	private double O4jneu0fU40 = 45.0;

	private double Jkdne1HmwW0 = 30.0;

	private double p9Hne7IfbG9 = 1.0;

	private Point YelneOd1IxP;

	private bool dY3neqACdBw;

	private bool WuKnegjeGK8;

	private Vector3D ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);

	private readonly List<QuKmCTTYwcYtRykB5GcZ> baKneKNDQkY = new List<QuKmCTTYwcYtRykB5GcZ>();

	private bool KUcneorAwCu;

	internal static object oT3q0phaBL81rBIVU8Tn;

	public SteelColumnTopRafterWindow(UIApplication uiapplication_1, ExternalEvent externalEvent_1, SteelColumnTopRafterHandler steelColumnTopRafterHandler_1)
	{
		kV1ne5o5TA6 = true;
		InitializeComponent();
		kV1ne5o5TA6 = false;
		ircneJDBS9O = uiapplication_1;
		hugneDeA3I8 = uiapplication_1.ActiveUIDocument;
		aoZnebhe1RP = hugneDeA3I8?.Document;
		WagnevWGxJl = externalEvent_1;
		Hd7neB4qxhh = steelColumnTopRafterHandler_1;
		Xktni09RPxc();
		JJsni1yOyEM();
	}

	public void QlMnirn18tW(FamilyInstance familyInstance_2, FamilyInstance familyInstance_3, FamilyInstance? rafter2 = null)
	{
		zwGneGrhxr3 = familyInstance_2;
		ADDnehtEmVs = familyInstance_3;
		rsCnewJUDI6 = rafter2;
		IBqniXTI7yK();
		JJsni1yOyEM();
		xJHnejRVUEh();
	}

	private void IBqniXTI7yK()
	{
		XYZ probePoint = null;
		XYZ xYZ = null;
		if (zwGneGrhxr3 != null)
		{
			eo4ne8rMiw2 = SteelColumnTopRafterService.HgEs9hQktxg(aoZnebhe1RP, zwGneGrhxr3);
			List<Solid> list_ = SteelColumnTopRafterService.lw7s9vjjCyh(zwGneGrhxr3);
			Autodesk.Revit.DB.Transform totalTransform = zwGneGrhxr3.GetTotalTransform();
			xYZ = totalTransform.BasisZ.Normalize();
			SteelColumnTopRafterService.ea2s9Gur683(list_, totalTransform.Origin, totalTransform.BasisX.Normalize(), totalTransform.BasisY.Normalize(), xYZ, out var _, out var _, out var _, out var _, out var _, out var double_6);
			probePoint = totalTransform.Origin + xYZ * (double_6 / 304.8);
			(wgmnermlJHm, AMjneX48iIV, W62ne0CI1QE, up6ne2FRnmT) = SteelColumnTopRafterService.j8gs9D72vyX(zwGneGrhxr3, list_, probePoint, xYZ);
		}
		if (ADDnehtEmVs == null)
		{
			return;
		}
		List<Solid> list_2 = SteelColumnTopRafterService.lw7s9vjjCyh(ADDnehtEmVs);
		XYZ xYZ2 = null;
		if (ADDnehtEmVs.Location is LocationCurve locationCurve)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			xYZ2 = (locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize();
			MpVneWAFru6 = Math.Abs(Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ2.Z)))) * 180.0 / Math.PI;
			if (MpVneWAFru6 < 0.1)
			{
				MpVneWAFru6 = 10.0;
			}
		}
		(fB5nefL4wLj, OWAneIegCRW, mUaneyHTdqn, n5wneSEIVIU) = SteelColumnTopRafterService.j8gs9D72vyX(ADDnehtEmVs, list_2, probePoint, xYZ2);
	}

	private void Xktni09RPxc()
	{
		Ejene6f5V5K = SteelColumnTopRafterConfigStorage.LoadPresets();
		((ItemsControl)PresetComboBox).Items.Clear();
		foreach (string key in Ejene6f5V5K.Keys)
		{
			((ItemsControl)PresetComboBox).Items.Add(key);
		}
		if (((ItemsControl)PresetComboBox).Items.Count > 0)
		{
			((Selector)PresetComboBox).SelectedIndex = 0;
		}
	}

	private void CNSni2FToa0(object sender, SelectionChangedEventArgs e)
	{
		if (!kV1ne5o5TA6 && ((Selector)PresetComboBox).SelectedItem is string key && Ejene6f5V5K.ContainsKey(key))
		{
			GnPneQBlqDG = Ejene6f5V5K[key];
			vSBni8SeNKp();
			JJsni1yOyEM();
			xJHnejRVUEh();
		}
	}

	private void K5MnifuNk3P(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			djxni5t7J4J();
			Ejene6f5V5K[text] = GnPneQBlqDG;
			SteelColumnTopRafterConfigStorage.fcbTUiH3ot9(Ejene6f5V5K);
			Xktni09RPxc();
			((Selector)PresetComboBox).SelectedItem = text;
			TaskDialog.Show("HT-Structural", "Da luu thanh cong mau '" + text + "'.");
		}
		else
		{
			TaskDialog.Show("HT-Structural", "Vui long nhap ten Mau thiet lap moi.");
		}
	}

	private void PU8niIcxrsb(object sender, RoutedEventArgs e)
	{
		if (((Selector)PresetComboBox).SelectedItem is string key && Ejene6f5V5K.ContainsKey(key))
		{
			Ejene6f5V5K.Remove(key);
			SteelColumnTopRafterConfigStorage.fcbTUiH3ot9(Ejene6f5V5K);
			Xktni09RPxc();
		}
	}

	private void Gq8niyHDoXv(object sender, SelectionChangedEventArgs e)
	{
		if (!kV1ne5o5TA6 && ((Selector)JointTypeComboBox).SelectedItem is ComboBoxItem { Tag: var tag } && int.TryParse(tag?.ToString(), out var result))
		{
			GnPneQBlqDG.JointType = (ColumnTopRafterJointType)result;
			A7Qniur4dsW();
			JJsni1yOyEM();
			xJHnejRVUEh();
		}
	}

	private void e7bniSbUnAV(object sender, RoutedEventArgs e)
	{
		if (!kV1ne5o5TA6)
		{
			djxni5t7J4J();
			JJsni1yOyEM();
			xJHnejRVUEh();
		}
	}

	private void IQFniWOg8JI(object sender, RoutedEventArgs e)
	{
		if (!kV1ne5o5TA6)
		{
			djxni5t7J4J();
			xJHnejRVUEh();
		}
	}

	private void vSBni8SeNKp()
	{
		kV1ne5o5TA6 = true;
		try
		{
			((Selector)JointTypeComboBox).SelectedIndex = (int)(GnPneQBlqDG.JointType - 1);
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = GnPneQBlqDG.PlateThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = GnPneQBlqDG.PlateWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ProjectionTopTextBox).Text = GnPneQBlqDG.ProjectionTop.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ProjectionBottomTextBox).Text = GnPneQBlqDG.ProjectionBottom.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)ClearanceTextBox).Text = GnPneQBlqDG.Clearance.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)CapPlateThicknessTextBox).Text = GnPneQBlqDG.CapPlateThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)CapPlateWidthTextBox).Text = GnPneQBlqDG.CapPlateWidth.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)CapPlateLengthTextBox).Text = GnPneQBlqDG.CapPlateLength.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStopPlatesCheckBox).IsChecked = GnPneQBlqDG.HasFlangeStopPlates;
			((System.Windows.Controls.TextBox)StopPlateThicknessTextBox).Text = GnPneQBlqDG.StopPlateThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)StopPlateHeightTextBox).Text = GnPneQBlqDG.StopPlateHeight.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)StopPlateProjectionBelowTextBox).Text = GnPneQBlqDG.StopPlateProjectionBelow.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)StopPlateClearanceTextBox).Text = GnPneQBlqDG.StopPlateClearance.ToString(CultureInfo.InvariantCulture);
			r7UnePhq7VY((System.Windows.Controls.ComboBox)BoltDiameterComboBox, GnPneQBlqDG.BoltDiameter);
			r7UnePhq7VY((System.Windows.Controls.ComboBox)BoltGradeComboBox, GnPneQBlqDG.BoltGrade);
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = GnPneQBlqDG.BoltGauge.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)SpacingsYTopOutTextBox).Text = GnPneQBlqDG.SpacingsYTopOut;
			((System.Windows.Controls.TextBox)SpacingsYTopInTextBox).Text = GnPneQBlqDG.SpacingsYTopIn;
			((System.Windows.Controls.TextBox)SpacingsYBotInTextBox).Text = GnPneQBlqDG.SpacingsYBotIn;
			((System.Windows.Controls.TextBox)SpacingsYBotOutTextBox).Text = GnPneQBlqDG.SpacingsYBotOut;
			((System.Windows.Controls.TextBox)SpacingsXTextBox).Text = GnPneQBlqDG.SpacingsX;
			if (HasTriangularStiffenersCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)HasTriangularStiffenersCheckBox).IsChecked = GnPneQBlqDG.HasTriangularStiffeners;
			}
			if (TriangularStiffenerThicknessTextBox != null)
			{
				((System.Windows.Controls.TextBox)TriangularStiffenerThicknessTextBox).Text = GnPneQBlqDG.TriangularStiffenerThickness.ToString(CultureInfo.InvariantCulture);
			}
			if (TriangularStiffenerLengthTextBox != null)
			{
				((System.Windows.Controls.TextBox)TriangularStiffenerLengthTextBox).Text = GnPneQBlqDG.TriangularStiffenerLength.ToString(CultureInfo.InvariantCulture);
			}
			if (TriangularStiffenerHeightTextBox != null)
			{
				((System.Windows.Controls.TextBox)TriangularStiffenerHeightTextBox).Text = GnPneQBlqDG.TriangularStiffenerHeight.ToString(CultureInfo.InvariantCulture);
			}
			((System.Windows.Controls.Primitives.ToggleButton)HasColumnTransverseCheckBox).IsChecked = GnPneQBlqDG.HasColumnTransverseStiffener;
			((System.Windows.Controls.TextBox)ColumnTransverseThicknessTextBox).Text = GnPneQBlqDG.ColumnTransverseStiffenerThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)HasColumnDiagonalCheckBox).IsChecked = GnPneQBlqDG.HasColumnDiagonalStiffener;
			((System.Windows.Controls.TextBox)ColumnDiagonalThicknessTextBox).Text = GnPneQBlqDG.ColumnDiagonalStiffenerThickness.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.Primitives.ToggleButton)HasHaunchCheckBox).IsChecked = GnPneQBlqDG.HasHaunch;
			((System.Windows.Controls.TextBox)HaunchLengthTextBox).Text = GnPneQBlqDG.HaunchLength.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text = GnPneQBlqDG.WeldThicknessFlange.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text = GnPneQBlqDG.WeldThicknessWeb.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)DesignNTextBox).Text = GnPneQBlqDG.DesignAxialForceN.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)DesignVTextBox).Text = GnPneQBlqDG.DesignShearForceV.ToString(CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)DesignMTextBox).Text = GnPneQBlqDG.DesignMomentM.ToString(CultureInfo.InvariantCulture);
			A7Qniur4dsW();
		}
		finally
		{
			kV1ne5o5TA6 = false;
		}
	}

	private void djxni5t7J4J()
	{
		GnPneQBlqDG.PlateThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text, 20.0);
		GnPneQBlqDG.PlateWidth = MIxneZIsNy8(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text, 220.0);
		GnPneQBlqDG.ProjectionTop = MIxneZIsNy8(((System.Windows.Controls.TextBox)ProjectionTopTextBox).Text, 50.0);
		GnPneQBlqDG.ProjectionBottom = MIxneZIsNy8(((System.Windows.Controls.TextBox)ProjectionBottomTextBox).Text, 50.0);
		GnPneQBlqDG.Clearance = MIxneZIsNy8(((System.Windows.Controls.TextBox)ClearanceTextBox).Text, 0.0);
		GnPneQBlqDG.CapPlateThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)CapPlateThicknessTextBox).Text, 20.0);
		GnPneQBlqDG.CapPlateWidth = MIxneZIsNy8(((System.Windows.Controls.TextBox)CapPlateWidthTextBox).Text, 250.0);
		GnPneQBlqDG.CapPlateLength = MIxneZIsNy8(((System.Windows.Controls.TextBox)CapPlateLengthTextBox).Text, 450.0);
		GnPneQBlqDG.HasFlangeStopPlates = ((System.Windows.Controls.Primitives.ToggleButton)HasFlangeStopPlatesCheckBox).IsChecked ?? true;
		GnPneQBlqDG.StopPlateThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)StopPlateThicknessTextBox).Text, 12.0);
		GnPneQBlqDG.StopPlateHeight = MIxneZIsNy8(((System.Windows.Controls.TextBox)StopPlateHeightTextBox).Text, 200.0);
		GnPneQBlqDG.StopPlateProjectionBelow = MIxneZIsNy8(((System.Windows.Controls.TextBox)StopPlateProjectionBelowTextBox).Text, 80.0);
		GnPneQBlqDG.StopPlateClearance = MIxneZIsNy8(((System.Windows.Controls.TextBox)StopPlateClearanceTextBox).Text, 5.0);
		SteelColumnTopRafterConfig gnPneQBlqDG = GnPneQBlqDG;
		ComboBoxItem obj = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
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
					goto IL_0200;
				}
			}
		}
		obj2 = "M20";
		goto IL_0200;
		IL_0200:
		gnPneQBlqDG.BoltDiameter = (string)obj2;
		SteelColumnTopRafterConfig gnPneQBlqDG2 = GnPneQBlqDG;
		ComboBoxItem obj3 = ((Selector)BoltGradeComboBox).SelectedItem as ComboBoxItem;
		object obj4;
		if (obj3 != null)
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
					goto IL_0235;
				}
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "8.8";
		goto IL_0235;
		IL_0235:
		gnPneQBlqDG2.BoltGrade = (string)obj4;
		GnPneQBlqDG.BoltGauge = MIxneZIsNy8(((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text, 110.0);
		GnPneQBlqDG.SpacingsYTopOut = ((System.Windows.Controls.TextBox)SpacingsYTopOutTextBox).Text.Trim();
		GnPneQBlqDG.SpacingsYTopIn = ((System.Windows.Controls.TextBox)SpacingsYTopInTextBox).Text.Trim();
		GnPneQBlqDG.SpacingsYBotIn = ((System.Windows.Controls.TextBox)SpacingsYBotInTextBox).Text.Trim();
		GnPneQBlqDG.SpacingsYBotOut = ((System.Windows.Controls.TextBox)SpacingsYBotOutTextBox).Text.Trim();
		GnPneQBlqDG.SpacingsX = ((System.Windows.Controls.TextBox)SpacingsXTextBox).Text.Trim();
		if (HasTriangularStiffenersCheckBox != null)
		{
			GnPneQBlqDG.HasTriangularStiffeners = ((System.Windows.Controls.Primitives.ToggleButton)HasTriangularStiffenersCheckBox).IsChecked ?? true;
		}
		if (TriangularStiffenerThicknessTextBox != null)
		{
			GnPneQBlqDG.TriangularStiffenerThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)TriangularStiffenerThicknessTextBox).Text, 12.0);
		}
		if (TriangularStiffenerLengthTextBox != null)
		{
			GnPneQBlqDG.TriangularStiffenerLength = MIxneZIsNy8(((System.Windows.Controls.TextBox)TriangularStiffenerLengthTextBox).Text, 150.0);
		}
		if (TriangularStiffenerHeightTextBox != null)
		{
			GnPneQBlqDG.TriangularStiffenerHeight = MIxneZIsNy8(((System.Windows.Controls.TextBox)TriangularStiffenerHeightTextBox).Text, 150.0);
		}
		GnPneQBlqDG.HasColumnTransverseStiffener = ((System.Windows.Controls.Primitives.ToggleButton)HasColumnTransverseCheckBox).IsChecked ?? true;
		GnPneQBlqDG.ColumnTransverseStiffenerThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)ColumnTransverseThicknessTextBox).Text, 12.0);
		GnPneQBlqDG.HasColumnDiagonalStiffener = ((System.Windows.Controls.Primitives.ToggleButton)HasColumnDiagonalCheckBox).IsChecked ?? true;
		GnPneQBlqDG.ColumnDiagonalStiffenerThickness = MIxneZIsNy8(((System.Windows.Controls.TextBox)ColumnDiagonalThicknessTextBox).Text, 12.0);
		GnPneQBlqDG.HasHaunch = ((System.Windows.Controls.Primitives.ToggleButton)HasHaunchCheckBox).IsChecked ?? true;
		GnPneQBlqDG.HaunchLength = MIxneZIsNy8(((System.Windows.Controls.TextBox)HaunchLengthTextBox).Text, 600.0);
		GnPneQBlqDG.WeldThicknessFlange = MIxneZIsNy8(((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text, 8.0);
		GnPneQBlqDG.WeldThicknessWeb = MIxneZIsNy8(((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text, 6.0);
		GnPneQBlqDG.DesignAxialForceN = MIxneZIsNy8(((System.Windows.Controls.TextBox)DesignNTextBox).Text, 0.0);
		GnPneQBlqDG.DesignShearForceV = MIxneZIsNy8(((System.Windows.Controls.TextBox)DesignVTextBox).Text, 50.0);
		GnPneQBlqDG.DesignMomentM = MIxneZIsNy8(((System.Windows.Controls.TextBox)DesignMTextBox).Text, 80.0);
	}

	private void A7Qniur4dsW()
	{
		bool flag = GnPneQBlqDG.JointType == ColumnTopRafterJointType.HorizontalClampedSeat;
		if (FlangeStopPanel != null)
		{
			((UIElement)FlangeStopPanel).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		if (PlateSectionTitle != null)
		{
			PlateSectionTitle.Text = (flag ? "BẢN KẸP TRÊN - HÀN DẦM" : "MẶT BÍCH ĐẦU KÈO (END PLATE)");
		}
		if (PlateThicknessLabel != null)
		{
			PlateThicknessLabel.Text = ((!flag) ? "Bề Dày Bản Mã (mm):" : "Dày Bản Trên (mm):");
		}
		if (CapPlateSectionTitle != null)
		{
			CapPlateSectionTitle.Text = ((!flag) ? "BẢN NẮP ĐỈNH CỘT (CAP PLATE)" : "BẢN KẸP DƯỚI - HÀN CỘT");
		}
		if (CapPlateThicknessLabel != null)
		{
			CapPlateThicknessLabel.Text = ((!flag) ? "Bề Dày Nắp (mm):" : "Dày Bản Dưới (mm):");
		}
		if (CanvasTitleText != null)
		{
			switch (GnPneQBlqDG.JointType)
			{
			case ColumnTopRafterJointType.HorizontalClampedSeat:
				CanvasTitleText.Text = "PHỐI CẢNH 3D KÈO 01c - BẢN KẸP NGANG HÀN CHỤP";
				break;
			case ColumnTopRafterJointType.ColumnCapFlat:
				CanvasTitleText.Text = "PHỐI CẢNH 3D KÈO 01a - MẶT BÍCH ĐỈNH CỘT PHẲNG";
				break;
			case ColumnTopRafterJointType.RidgeMiddleColumn:
				CanvasTitleText.Text = "PHỐI CẢNH 3D KÈO 01b - NÚT ĐỈNH NÓC / CỘT GIỮA 2 KÈO";
				break;
			case ColumnTopRafterJointType.EaveSlopedEndPlate:
				CanvasTitleText.Text = "PHỐI CẢNH 3D KÈO 01 - NÁCH KHUNG XIÊN VÁT ĐỈNH CỘT";
				break;
			}
		}
	}

	private void JJsni1yOyEM()
	{
		if (WEVne4jfmW0 == null || K5MneE6s3rp == null)
		{
			return;
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(160, 165, 175)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(215, 220, 225), new Vector3D(-1.0, -1.8, -2.5)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(125, 130, 140), new Vector3D(1.5, 1.2, 1.0)));
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		baKneKNDQkY.Clear();
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		System.Windows.Media.Color color_ = (eo4ne8rMiw2 ? System.Windows.Media.Color.FromArgb(a, 148, 163, 184) : System.Windows.Media.Color.FromArgb(a, 234, 88, 12));
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromArgb(a, 13, 148, 136);
		System.Windows.Media.Color color_3 = System.Windows.Media.Color.FromArgb(a, 67, 56, 202);
		System.Windows.Media.Color color_4 = System.Windows.Media.Color.FromArgb(a, 126, 34, 206);
		System.Windows.Media.Color color_5 = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color.FromArgb(a, 88, 28, 135);
		System.Windows.Media.Color color_6 = System.Windows.Media.Color.FromArgb(a, 69, 26, 3);
		System.Windows.Media.Color color_7 = System.Windows.Media.Color.FromArgb(a, 34, 197, 94);
		System.Windows.Media.Color.FromArgb(a, 245, 158, 11);
		System.Windows.Media.Color color_8 = System.Windows.Media.Color.FromRgb(241, 245, 249);
		Vector3D vector3D = new Vector3D(1.0, 0.0, 0.0);
		Vector3D vector3D2 = new Vector3D(0.0, 1.0, 0.0);
		Vector3D vector3D3 = new Vector3D(0.0, 0.0, 1.0);
		double num2 = MpVneWAFru6 * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		Math.Tan(num2);
		double num5 = 650.0;
		if (GnPneQBlqDG.JointType == ColumnTopRafterJointType.ColumnCapFlat)
		{
			double num6 = ((!(GnPneQBlqDG.CapPlateThickness <= 0.0)) ? GnPneQBlqDG.CapPlateThickness : 20.0);
			double num7 = ((GnPneQBlqDG.PlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.PlateThickness);
			double num8 = Math.Max(0.0, GnPneQBlqDG.Clearance);
			double num9 = 80.0;
			double num10 = 60.0;
			double num11 = ((GnPneQBlqDG.CapPlateWidth <= 0.0) ? (Math.Max(AMjneX48iIV, OWAneIegCRW) + 80.0) : GnPneQBlqDG.CapPlateWidth);
			double num12 = ((GnPneQBlqDG.CapPlateLength <= 0.0) ? (wgmnermlJHm + num9 + num10) : GnPneQBlqDG.CapPlateLength);
			double num13 = (num10 - num9) / 2.0;
			double num14 = ((GnPneQBlqDG.PlateThickness <= 0.0) ? 16.0 : Math.Min(GnPneQBlqDG.PlateThickness, 20.0));
			double double_ = ((n5wneSEIVIU <= 0.0) ? 10.0 : n5wneSEIVIU);
			double num15 = fB5nefL4wLj / num3;
			double num16 = (fB5nefL4wLj - wgmnermlJHm * num4) / num3;
			if (!(num16 >= 80.0))
			{
				num16 = 80.0;
			}
			double y = (0.0 - wgmnermlJHm) / 2.0 + W62ne0CI1QE / 2.0;
			double y2 = wgmnermlJHm / 2.0 - W62ne0CI1QE / 2.0;
			double double_2 = Math.Max(10.0, wgmnermlJHm - 2.0 * W62ne0CI1QE);
			rofnighvRIs(model3DGroup, new Point3D(0.0, y, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			rofnighvRIs(model3DGroup, new Point3D(0.0, y2, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num5) / 2.0), up6ne2FRnmT, double_2, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			Point3D point3D_ = new Point3D(0.0, num13, (0.0 - num6) / 2.0);
			rofnighvRIs(model3DGroup, point3D_, num11, num12, num6, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			Point3D point3D_2 = new Point3D(0.0, num13, num8 + num7 / 2.0);
			rofnighvRIs(model3DGroup, point3D_2, num11, num12, num7, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			double num17 = num8 + num7;
			rofnighvRIs(model3DGroup, new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 + num14 / 2.0, num17 + num16 / 2.0), OWAneIegCRW, num14, num16, vector3D, vector3D2, vector3D3, color_4, meshGeometry3D);
			rofnighvRIs(model3DGroup, new Point3D(0.0, wgmnermlJHm / 2.0 - num14 / 2.0, num17 + num15 / 2.0), OWAneIegCRW, num14, num15, vector3D, vector3D2, vector3D3, color_4, meshGeometry3D);
			Point3D point3D_3 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 + num14, num17);
			Point3D point3D_4 = new Point3D(0.0, wgmnermlJHm / 2.0 - num14, num17);
			Point3D point3D_5 = new Point3D(0.0, wgmnermlJHm / 2.0 - num14, num17 + num15 - mUaneyHTdqn / num3);
			Point3D point3D_6 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 + num14, num17 + num16 - mUaneyHTdqn / num3);
			PBrniOaJO6n(model3DGroup, point3D_3, point3D_4, point3D_5, point3D_6, double_, vector3D, color_6, meshGeometry3D);
			double double_3 = wgmnermlJHm / num3;
			Vector3D vector3D_ = new Vector3D(0.0, num3, num4);
			Vector3D vector3D4 = new Vector3D(0.0, 0.0 - num4, num3);
			double z = num17 + (num16 + num15) / 2.0 - mUaneyHTdqn / 2.0 * num3;
			rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, z), OWAneIegCRW, double_3, mUaneyHTdqn, vector3D, vector3D_, vector3D4, color_5, meshGeometry3D);
			if (GnPneQBlqDG.HasTriangularStiffeners)
			{
				double double_4 = 12.0;
				double num18 = num9 * 0.8;
				double num19 = num16 * 0.75;
				Point3D point3D_7 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, num17);
				Point3D point3D_8 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 - num18, num17);
				Point3D point3D_9 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, num17 + num19);
				O0yni7SuEvQ(model3DGroup, point3D_7, point3D_8, point3D_9, double_4, vector3D, color_7, meshGeometry3D);
				Point3D point3D_10 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, 0.0 - num6);
				Point3D point3D_11 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 - num18, 0.0 - num6);
				Point3D point3D_12 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, 0.0 - num6 - num19);
				O0yni7SuEvQ(model3DGroup, point3D_10, point3D_11, point3D_12, double_4, vector3D, color_7, meshGeometry3D);
				Point3D point3D_13 = new Point3D(0.0, wgmnermlJHm / 2.0, 0.0 - num6);
				Point3D point3D_14 = new Point3D(0.0, wgmnermlJHm / 2.0 + num10 * 0.8, 0.0 - num6);
				Point3D point3D_15 = new Point3D(0.0, wgmnermlJHm / 2.0, 0.0 - num6 - num19);
				O0yni7SuEvQ(model3DGroup, point3D_13, point3D_14, point3D_15, double_4, vector3D, color_7, meshGeometry3D);
			}
			double double_5 = 750.0;
			double num20 = wgmnermlJHm / 2.0;
			double num21 = num17;
			Point3D point3D = new Point3D(0.0, num20 + 375.0 * num3, num21 + 375.0 * num4 + fB5nefL4wLj / 2.0 * num3);
			rofnighvRIs(model3DGroup, point3D + vector3D4 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, double_5, mUaneyHTdqn, vector3D, vector3D_, vector3D4, color_2, meshGeometry3D);
			rofnighvRIs(model3DGroup, point3D - vector3D4 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, double_5, mUaneyHTdqn, vector3D, vector3D_, vector3D4, color_2, meshGeometry3D);
			rofnighvRIs(model3DGroup, point3D, n5wneSEIVIU, double_5, fB5nefL4wLj - 2.0 * mUaneyHTdqn, vector3D, vector3D_, vector3D4, color_2, meshGeometry3D);
			double num22 = ((GnPneQBlqDG.BoltGauge <= 0.0) ? (OWAneIegCRW + 40.0) : GnPneQBlqDG.BoltGauge);
			double num23 = num11 - 50.0;
			double double_6 = MIxneZIsNy8(GnPneQBlqDG.BoltDiameter.Replace("M", ""), 20.0);
			double double_7 = num6 + num8 + num7;
			double y3 = (0.0 - wgmnermlJHm) / 2.0 - num9 * 0.55;
			Oe4niKGYVPV(model3DGroup, new Point3D((0.0 - num22) / 2.0, y3, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			Oe4niKGYVPV(model3DGroup, new Point3D(num22 / 2.0, y3, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			double y4 = (0.0 - wgmnermlJHm) * 0.25;
			double y5 = wgmnermlJHm * 0.25;
			Oe4niKGYVPV(model3DGroup, new Point3D((0.0 - num23) / 2.0, y4, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			Oe4niKGYVPV(model3DGroup, new Point3D(num23 / 2.0, y4, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			Oe4niKGYVPV(model3DGroup, new Point3D((0.0 - num23) / 2.0, y5, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			Oe4niKGYVPV(model3DGroup, new Point3D(num23 / 2.0, y5, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			double y6 = wgmnermlJHm / 2.0 + num10 * 0.55;
			Oe4niKGYVPV(model3DGroup, new Point3D((0.0 - num23) / 2.0, y6, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			Oe4niKGYVPV(model3DGroup, new Point3D(num23 / 2.0, y6, (num8 + num7 - num6) / 2.0), double_6, double_7, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			object showDimensionsCheckBox = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
			{
				vU9nikiitdT(point3D_1: new Point3D(num11 / 2.0, num13 + num12 / 2.0, num17), point3D_0: new Point3D((0.0 - num11) / 2.0, num13 + num12 / 2.0, num17), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, vector3D_1: vector3D3, double_12: 60.0, string_0: $"W = {Math.Round(num11)}");
				vU9nikiitdT(point3D_0: new Point3D((0.0 - num11) / 2.0, num13 - num12 / 2.0, 0.0), point3D_1: new Point3D((0.0 - num11) / 2.0, num13 + num12 / 2.0, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, vector3D_1: -vector3D, double_12: 80.0, string_0: $"L = {Math.Round(num12)}");
			}
		}
		else if (GnPneQBlqDG.JointType != ColumnTopRafterJointType.EaveSlopedEndPlate)
		{
			if (GnPneQBlqDG.JointType != ColumnTopRafterJointType.HorizontalClampedSeat)
			{
				double num24 = ((GnPneQBlqDG.CapPlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.CapPlateThickness);
				double num25 = ((GnPneQBlqDG.CapPlateWidth <= 0.0) ? 280.0 : GnPneQBlqDG.CapPlateWidth);
				double num26 = ((GnPneQBlqDG.CapPlateLength <= 0.0) ? 550.0 : GnPneQBlqDG.CapPlateLength);
				double y7 = (0.0 - wgmnermlJHm) / 2.0 + W62ne0CI1QE / 2.0;
				double y8 = wgmnermlJHm / 2.0 - W62ne0CI1QE / 2.0;
				double double_8 = Math.Max(10.0, wgmnermlJHm - 2.0 * W62ne0CI1QE);
				rofnighvRIs(model3DGroup, new Point3D(0.0, y7, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, y8, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num5) / 2.0), up6ne2FRnmT, double_8, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				Point3D point3D_16 = new Point3D(0.0, 0.0, num24 / 2.0);
				rofnighvRIs(model3DGroup, point3D_16, num25, num26, num24, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
				double double_9 = 650.0;
				Vector3D vector3D_2 = new Vector3D(0.0, Math.Cos(num2), Math.Sin(num2));
				Vector3D vector3D_3 = new Vector3D(0.0, 0.0 - Math.Sin(num2), Math.Cos(num2));
				Point3D point3D_17 = new Point3D(0.0, 325.0, num24 + fB5nefL4wLj / 2.0);
				rofnighvRIs(model3DGroup, point3D_17, OWAneIegCRW, double_9, fB5nefL4wLj, vector3D, vector3D_2, vector3D_3, color_2, meshGeometry3D);
				double num27 = ((GnPneQBlqDG.BoltGauge <= 0.0) ? 120.0 : GnPneQBlqDG.BoltGauge);
				double double_10 = MIxneZIsNy8(GnPneQBlqDG.BoltDiameter.Replace("M", ""), 20.0);
				List<double> list = GnPneQBlqDG.ParseSpacings(GnPneQBlqDG.SpacingsX);
				if (list.Count == 0)
				{
					list = new List<double> { 100.0, 150.0, 100.0 };
				}
				double num28 = (0.0 - list.Sum()) / 2.0;
				foreach (double item in list)
				{
					num28 += item;
					Point3D point3D_18 = new Point3D((0.0 - num27) / 2.0, num28, num24 / 2.0);
					Point3D point3D_19 = new Point3D(num27 / 2.0, num28, num24 / 2.0);
					Oe4niKGYVPV(model3DGroup, point3D_18, double_10, num24 + mUaneyHTdqn, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
					Oe4niKGYVPV(model3DGroup, point3D_19, double_10, num24 + mUaneyHTdqn, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
				}
				object showDimensionsCheckBox2 = ShowDimensionsCheckBox;
				if (showDimensionsCheckBox2 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox2).IsChecked == true)
				{
					Point3D point3D2 = new Point3D((0.0 - num25) / 2.0, num26 / 2.0, num24);
					vU9nikiitdT(point3D_1: new Point3D(num25 / 2.0, num26 / 2.0, num24), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, point3D_0: point3D2, vector3D_1: vector3D2, double_12: 60.0, string_0: $"W = {Math.Round(num25)}");
					vU9nikiitdT(point3D_0: new Point3D((0.0 - num25) / 2.0, (0.0 - num26) / 2.0, num24), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, point3D_1: point3D2, vector3D_1: -vector3D, double_12: 80.0, string_0: $"L = {Math.Round(num26)}");
				}
			}
			else
			{
				double num29 = ((GnPneQBlqDG.PlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.PlateThickness);
				double num30 = ((GnPneQBlqDG.CapPlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.CapPlateThickness);
				double num31 = ((GnPneQBlqDG.CapPlateWidth <= 0.0) ? Math.Max(AMjneX48iIV + 40.0, OWAneIegCRW + 40.0) : GnPneQBlqDG.CapPlateWidth);
				double num32 = ((GnPneQBlqDG.CapPlateLength <= 0.0) ? (wgmnermlJHm + 120.0) : GnPneQBlqDG.CapPlateLength);
				double num33 = Math.Max(0.0, GnPneQBlqDG.Clearance);
				double num34 = num30 + num33 + num29;
				System.Windows.Media.Color color_9 = System.Windows.Media.Color.FromArgb(a, 74, 222, 128);
				double y9 = (0.0 - wgmnermlJHm) / 2.0 + W62ne0CI1QE / 2.0;
				double y10 = wgmnermlJHm / 2.0 - W62ne0CI1QE / 2.0;
				double double_11 = Math.Max(10.0, wgmnermlJHm - 2.0 * W62ne0CI1QE);
				rofnighvRIs(model3DGroup, new Point3D(0.0, y9, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, y10, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num5) / 2.0), up6ne2FRnmT, double_11, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, num30 / 2.0), num31, num32, num30, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
				rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, num30 + num33 + num29 / 2.0), num31, num32, num29, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
				double num35 = ((GnPneQBlqDG.StopPlateThickness <= 0.0) ? 12.0 : GnPneQBlqDG.StopPlateThickness);
				if (GnPneQBlqDG.HasFlangeStopPlates)
				{
					double num36 = ((!(GnPneQBlqDG.StopPlateHeight <= 0.0)) ? GnPneQBlqDG.StopPlateHeight : 200.0);
					double num37 = Math.Max(0.0, GnPneQBlqDG.StopPlateProjectionBelow);
					double double_12 = Math.Max(AMjneX48iIV, num31) - 2.0 * Math.Max(0.0, GnPneQBlqDG.StopPlateClearance);
					double double_13 = num37 + num34 + num36;
					double z2 = (num34 + num36 - num37) / 2.0;
					rofnighvRIs(model3DGroup, new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 - num35 / 2.0, z2), double_12, num35, double_13, vector3D, vector3D2, vector3D3, color_9, meshGeometry3D);
					rofnighvRIs(model3DGroup, new Point3D(0.0, wgmnermlJHm / 2.0 + num35 / 2.0, z2), double_12, num35, double_13, vector3D, vector3D2, vector3D3, color_9, meshGeometry3D);
				}
				double num38 = 700.0;
				Vector3D vector3D5 = new Vector3D(0.0, Math.Cos(num2), Math.Sin(num2));
				Vector3D vector3D6 = new Vector3D(0.0, 0.0 - Math.Sin(num2), Math.Cos(num2));
				double y11 = wgmnermlJHm / 2.0 + ((!GnPneQBlqDG.HasFlangeStopPlates) ? 0.0 : num35);
				Point3D point3D3 = new Point3D(0.0, y11, num34) + vector3D5 * (num38 / 2.0) + vector3D6 * (fB5nefL4wLj / 2.0);
				rofnighvRIs(model3DGroup, point3D3 + vector3D6 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, num38, mUaneyHTdqn, vector3D, vector3D5, vector3D6, color_2, meshGeometry3D);
				rofnighvRIs(model3DGroup, point3D3 - vector3D6 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, num38, mUaneyHTdqn, vector3D, vector3D5, vector3D6, color_2, meshGeometry3D);
				rofnighvRIs(model3DGroup, point3D3, n5wneSEIVIU, num38, fB5nefL4wLj - 2.0 * mUaneyHTdqn, vector3D, vector3D5, vector3D6, color_2, meshGeometry3D);
				double num39 = ((GnPneQBlqDG.BoltGauge <= 0.0) ? 120.0 : GnPneQBlqDG.BoltGauge);
				double double_14 = MIxneZIsNy8(GnPneQBlqDG.BoltDiameter.Replace("M", ""), 20.0);
				List<double> list2 = GnPneQBlqDG.ParseSpacings(GnPneQBlqDG.SpacingsX);
				if (list2.Count == 0)
				{
					list2 = new List<double> { 70.0, 90.0, 90.0, 90.0, 70.0 };
				}
				double num40 = list2.Sum();
				List<double> list3 = new List<double> { (0.0 - num40) / 2.0 };
				foreach (double item2 in list2)
				{
					list3.Add(list3[list3.Count - 1] + item2);
				}
				foreach (double item3 in list3)
				{
					Oe4niKGYVPV(model3DGroup, new Point3D((0.0 - num39) / 2.0, item3, num30 + num33 / 2.0), double_14, num30 + num33 + num29, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
					Oe4niKGYVPV(model3DGroup, new Point3D(num39 / 2.0, item3, num30 + num33 / 2.0), double_14, num30 + num33 + num29, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
				}
				object showDimensionsCheckBox3 = ShowDimensionsCheckBox;
				if (showDimensionsCheckBox3 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox3).IsChecked == true)
				{
					vU9nikiitdT(meshGeometry3D2, baKneKNDQkY, new Point3D((0.0 - num31) / 2.0, num32 / 2.0, num34), new Point3D(num31 / 2.0, num32 / 2.0, num34), vector3D2, 60.0, $"B = {Math.Round(num31)}");
					vU9nikiitdT(meshGeometry3D2, baKneKNDQkY, new Point3D((0.0 - num31) / 2.0, (0.0 - num32) / 2.0, num34), new Point3D((0.0 - num31) / 2.0, num32 / 2.0, num34), -vector3D, 80.0, $"L = {Math.Round(num32)}");
					vU9nikiitdT(meshGeometry3D2, baKneKNDQkY, new Point3D((0.0 - num39) / 2.0, (0.0 - num32) / 2.0, num34), new Point3D(num39 / 2.0, (0.0 - num32) / 2.0, num34), -vector3D2, 50.0, $"g = {num39}");
				}
			}
		}
		else
		{
			double num41 = ((GnPneQBlqDG.PlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.PlateThickness);
			double num42 = ((GnPneQBlqDG.CapPlateThickness <= 0.0) ? 20.0 : GnPneQBlqDG.CapPlateThickness);
			double num43 = 80.0;
			double num44 = 60.0;
			double num45 = ((GnPneQBlqDG.PlateWidth <= 0.0) ? (Math.Max(AMjneX48iIV, OWAneIegCRW) + 40.0) : GnPneQBlqDG.PlateWidth);
			double num46 = wgmnermlJHm + num43 + num44;
			double num47 = (num44 - num43) / 2.0;
			double num48 = Math.Max(0.0, GnPneQBlqDG.Clearance);
			double y12 = (0.0 - wgmnermlJHm) / 2.0 + W62ne0CI1QE / 2.0;
			double y13 = wgmnermlJHm / 2.0 - W62ne0CI1QE / 2.0;
			double double_15 = Math.Max(10.0, wgmnermlJHm - 2.0 * W62ne0CI1QE);
			rofnighvRIs(model3DGroup, new Point3D(0.0, y12, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			rofnighvRIs(model3DGroup, new Point3D(0.0, y13, (0.0 - num5) / 2.0), AMjneX48iIV, W62ne0CI1QE, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			rofnighvRIs(model3DGroup, new Point3D(0.0, 0.0, (0.0 - num5) / 2.0), up6ne2FRnmT, double_15, num5, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
			Point3D point3D_20 = new Point3D(0.0, num47, num42 / 2.0);
			rofnighvRIs(model3DGroup, point3D_20, num45, num46, num42, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			Point3D point3D_21 = new Point3D(0.0, num47, num42 + num48 + num41 / 2.0);
			rofnighvRIs(model3DGroup, point3D_21, num45, num46, num41, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			double num49 = num42 + num48 + num41;
			double double_16 = 850.0;
			double num50 = (0.0 - wgmnermlJHm) / 2.0;
			double num51 = num49;
			Vector3D vector3D_4 = new Vector3D(0.0, num3, num4);
			Vector3D vector3D7 = new Vector3D(0.0, 0.0 - num4, num3);
			Point3D point3D4 = new Point3D(0.0, num50 + 425.0 * num3, num51 + 425.0 * num4 + fB5nefL4wLj / 2.0 * num3);
			rofnighvRIs(model3DGroup, point3D4 + vector3D7 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, double_16, mUaneyHTdqn, vector3D, vector3D_4, vector3D7, color_2, meshGeometry3D);
			rofnighvRIs(model3DGroup, point3D4 - vector3D7 * (fB5nefL4wLj / 2.0 - mUaneyHTdqn / 2.0), OWAneIegCRW, double_16, mUaneyHTdqn, vector3D, vector3D_4, vector3D7, color_2, meshGeometry3D);
			rofnighvRIs(model3DGroup, point3D4, n5wneSEIVIU, double_16, fB5nefL4wLj - 2.0 * mUaneyHTdqn, vector3D, vector3D_4, vector3D7, color_2, meshGeometry3D);
			if (GnPneQBlqDG.HasTriangularStiffeners)
			{
				double double_17 = ((!(GnPneQBlqDG.TriangularStiffenerThickness <= 0.0)) ? GnPneQBlqDG.TriangularStiffenerThickness : 12.0);
				double num52 = ((GnPneQBlqDG.TriangularStiffenerLength <= 0.0) ? 150.0 : GnPneQBlqDG.TriangularStiffenerLength);
				double num53 = fB5nefL4wLj;
				Point3D point3D_22 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, num49);
				Point3D point3D_23 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 - num52, num49);
				Point3D point3D_24 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, num49 + num53);
				O0yni7SuEvQ(model3DGroup, point3D_22, point3D_23, point3D_24, double_17, vector3D, color_7, meshGeometry3D);
				Point3D point3D_25 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, 0.0);
				Point3D point3D_26 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0 - num43 * 0.8, 0.0);
				Point3D point3D_27 = new Point3D(0.0, (0.0 - wgmnermlJHm) / 2.0, -120.0);
				O0yni7SuEvQ(model3DGroup, point3D_25, point3D_26, point3D_27, double_17, vector3D, color_7, meshGeometry3D);
				Point3D point3D_28 = new Point3D(0.0, wgmnermlJHm / 2.0, num49);
				Point3D point3D_29 = new Point3D(0.0, wgmnermlJHm / 2.0 + 80.0, num49);
				Point3D point3D_30 = new Point3D(0.0, wgmnermlJHm / 2.0, num49 + 80.0);
				O0yni7SuEvQ(model3DGroup, point3D_28, point3D_29, point3D_30, double_17, vector3D, color_7, meshGeometry3D);
			}
			double num54 = ((GnPneQBlqDG.BoltGauge <= 0.0) ? (OWAneIegCRW + 50.0) : GnPneQBlqDG.BoltGauge);
			double double_18 = MIxneZIsNy8(GnPneQBlqDG.BoltDiameter.Replace("M", ""), 20.0);
			double double_19 = num42 + num48 + num41;
			double num55 = (0.0 - wgmnermlJHm) / 2.0 + 40.0;
			double num56 = wgmnermlJHm / 2.0 - 40.0;
			double[] array = new double[2] { num55, num56 };
			foreach (double y14 in array)
			{
				Point3D point3D_31 = new Point3D((0.0 - num54) / 2.0, y14, (num42 + num48 + num41) / 2.0);
				Point3D point3D_32 = new Point3D(num54 / 2.0, y14, (num42 + num48 + num41) / 2.0);
				Oe4niKGYVPV(model3DGroup, point3D_31, double_18, double_19, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
				Oe4niKGYVPV(model3DGroup, point3D_32, double_18, double_19, vector3D, vector3D3, vector3D2, color_8, meshGeometry3D);
			}
			object showDimensionsCheckBox4 = ShowDimensionsCheckBox;
			if (showDimensionsCheckBox4 != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox4).IsChecked == true)
			{
				vU9nikiitdT(point3D_1: new Point3D(num45 / 2.0, num47 + num46 / 2.0, num49), point3D_0: new Point3D((0.0 - num45) / 2.0, num47 + num46 / 2.0, num49), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, vector3D_1: vector3D3, double_12: 60.0, string_0: $"B = {Math.Round(num45)}");
				vU9nikiitdT(point3D_0: new Point3D((0.0 - num45) / 2.0, num47 - num46 / 2.0, 0.0), point3D_1: new Point3D((0.0 - num45) / 2.0, num47 + num46 / 2.0, 0.0), meshGeometry3D_0: meshGeometry3D2, list_1: baKneKNDQkY, vector3D_1: -vector3D, double_12: 80.0, string_0: $"L = {Math.Round(num46)}");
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
		WEVne4jfmW0.Content = model3DGroup;
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private static void O0yni7SuEvQ(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, double double_12, Vector3D vector3D_1, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		if (double_12 > 0.0)
		{
			vector3D_1.Normalize();
			Vector3D vector3D = vector3D_1 * (double_12 / 2.0);
			Point3D point3D = point3D_0 - vector3D;
			Point3D point3D2 = point3D_1 - vector3D;
			Point3D point3D3 = point3D_2 - vector3D;
			Point3D point3D4 = point3D_0 + vector3D;
			Point3D point3D5 = point3D_1 + vector3D;
			Point3D point3D6 = point3D_2 + vector3D;
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			meshGeometry3D.Positions.Add(point3D);
			meshGeometry3D.Positions.Add(point3D2);
			meshGeometry3D.Positions.Add(point3D3);
			meshGeometry3D.Positions.Add(point3D4);
			meshGeometry3D.Positions.Add(point3D5);
			meshGeometry3D.Positions.Add(point3D6);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(5);
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			});
			if (lineMesh != null)
			{
				rnFnioQevJP(lineMesh, point3D, point3D2);
				rnFnioQevJP(lineMesh, point3D2, point3D3);
				rnFnioQevJP(lineMesh, point3D3, point3D);
				rnFnioQevJP(lineMesh, point3D4, point3D5);
				rnFnioQevJP(lineMesh, point3D5, point3D6);
				rnFnioQevJP(lineMesh, point3D6, point3D4);
				rnFnioQevJP(lineMesh, point3D, point3D4);
				rnFnioQevJP(lineMesh, point3D2, point3D5);
				rnFnioQevJP(lineMesh, point3D3, point3D6);
			}
		}
	}

	private static void PBrniOaJO6n(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, Point3D point3D_2, Point3D point3D_3, double double_12, Vector3D vector3D_1, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		if (double_12 > 0.0)
		{
			vector3D_1.Normalize();
			Vector3D vector3D = vector3D_1 * (double_12 / 2.0);
			Point3D point3D = point3D_0 - vector3D;
			Point3D point3D2 = point3D_1 - vector3D;
			Point3D point3D3 = point3D_2 - vector3D;
			Point3D point3D4 = point3D_3 - vector3D;
			Point3D point3D5 = point3D_0 + vector3D;
			Point3D point3D6 = point3D_1 + vector3D;
			Point3D point3D7 = point3D_2 + vector3D;
			Point3D point3D8 = point3D_3 + vector3D;
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			meshGeometry3D.Positions.Add(point3D);
			meshGeometry3D.Positions.Add(point3D2);
			meshGeometry3D.Positions.Add(point3D3);
			meshGeometry3D.Positions.Add(point3D4);
			meshGeometry3D.Positions.Add(point3D5);
			meshGeometry3D.Positions.Add(point3D6);
			meshGeometry3D.Positions.Add(point3D7);
			meshGeometry3D.Positions.Add(point3D8);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(7);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(1);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(5);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(7);
			meshGeometry3D.TriangleIndices.Add(2);
			meshGeometry3D.TriangleIndices.Add(7);
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(3);
			meshGeometry3D.TriangleIndices.Add(4);
			meshGeometry3D.TriangleIndices.Add(7);
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			});
			if (lineMesh != null)
			{
				rnFnioQevJP(lineMesh, point3D, point3D2);
				rnFnioQevJP(lineMesh, point3D2, point3D3);
				rnFnioQevJP(lineMesh, point3D3, point3D4);
				rnFnioQevJP(lineMesh, point3D4, point3D);
				rnFnioQevJP(lineMesh, point3D5, point3D6);
				rnFnioQevJP(lineMesh, point3D6, point3D7);
				rnFnioQevJP(lineMesh, point3D7, point3D8);
				rnFnioQevJP(lineMesh, point3D8, point3D5);
				rnFnioQevJP(lineMesh, point3D, point3D5);
				rnFnioQevJP(lineMesh, point3D2, point3D6);
				rnFnioQevJP(lineMesh, point3D3, point3D7);
				rnFnioQevJP(lineMesh, point3D4, point3D8);
			}
		}
	}

	private static void AsCniqe77Dy(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		double num = 15.0;
		List<Point> list_ = new List<Point>
		{
			new Point(num, 0.0),
			new Point(double_13 / 2.0, 0.0),
			new Point(double_13 / 2.0, double_12),
			new Point((0.0 - double_13) / 2.0, double_12),
			new Point((0.0 - double_13) / 2.0, 0.0),
			new Point(-15.0, 0.0)
		};
		Point3D point3D_1 = point3D_0 + vector3D_1 * 5.0;
		erTniaMJtg1(model3DGroup_0, list_, double_14, point3D_1, vector3D_3, vector3D_1, vector3D_2, color_0, lineMesh);
		Point3D point3D_2 = point3D_0 - vector3D_1 * 5.0;
		erTniaMJtg1(model3DGroup_0, list_, double_14, point3D_2, vector3D_3, -vector3D_1, vector3D_2, color_0, lineMesh);
	}

	private static void rofnighvRIs(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		if (!(double_12 > 0.0) || double_13 <= 0.0 || !(double_14 > 0.0))
		{
			return;
		}
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_12 / 2.0;
		double num2 = double_13 / 2.0;
		double num3 = double_14 / 2.0;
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
				rnFnioQevJP(lineMesh, array[array5[0]], array[array5[1]]);
			}
		}
	}

	private static void erTniaMJtg1(Model3DGroup model3DGroup_0, List<Point> list_1, double double_12, Point3D point3D_0, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (list_1 == null || list_1.Count < 3 || !(double_12 > 0.0))
		{
			return;
		}
		int count = list_1.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_12 / 2.0;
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
				rnFnioQevJP(lineMesh, array[m], array[num3]);
				rnFnioQevJP(lineMesh, array[count + m], array[count + num3]);
				rnFnioQevJP(lineMesh, array[m], array[count + m]);
			}
		}
	}

	private static void Oe4niKGYVPV(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		vector3D_1.Normalize();
		vector3D_2.Normalize();
		vector3D_3.Normalize();
		double double_14 = double_12 / 2.0;
		double double_15 = double_12 * 0.92;
		double num = double_12 * 0.65;
		double num2 = double_12 * 0.8;
		double num3 = Math.Max(3.0, double_12 * 0.18);
		double double_16 = double_12 * 1.05;
		double num4 = double_13 / 2.0;
		System.Windows.Media.Color color_1 = System.Windows.Media.Color.FromRgb(148, 163, 184);
		Point3D point3D_1 = point3D_0 - vector3D_2 * (num4 + num3 + num2 + 5.0);
		Point3D point3D_2 = point3D_0 + vector3D_2 * (num4 + num3);
		YZEni4dDjir(model3DGroup_0, point3D_1, point3D_2, double_14, color_0);
		YZEni4dDjir(model3DGroup_0, point3D_0 + vector3D_2 * num4, point3D_0 + vector3D_2 * (num4 + num3), double_16, color_1);
		cVKniEY2Tv8(model3DGroup_0, point3D_0, double_15, num4 + num3, num4 + num3 + num, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
		YZEni4dDjir(model3DGroup_0, point3D_0 - vector3D_2 * (num4 + num3), point3D_0 - vector3D_2 * num4, double_16, color_1);
		cVKniEY2Tv8(model3DGroup_0, point3D_0, double_15, 0.0 - num4 - num3 - num2, 0.0 - num4 - num3, vector3D_1, vector3D_2, vector3D_3, color_0, lineMesh);
	}

	private static void cVKniEY2Tv8(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_1, Vector3D vector3D_2, Vector3D vector3D_3, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			Vector3D vector3D = vector3D_1 * (double_12 * Math.Cos(num)) + vector3D_3 * (double_12 * Math.Sin(num));
			array[i] = point3D_0 + vector3D_2 * double_13 + vector3D;
			array2[i] = point3D_0 + vector3D_2 * double_14 + vector3D;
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
			int value2 = l;
			int value3 = num2;
			int value4 = l + 6;
			int value5 = num2 + 6;
			meshGeometry3D.TriangleIndices.Add(value2);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value5);
			meshGeometry3D.TriangleIndices.Add(value2);
			meshGeometry3D.TriangleIndices.Add(value5);
			meshGeometry3D.TriangleIndices.Add(value4);
		}
		DiffuseMaterial diffuseMaterial = new DiffuseMaterial(new SolidColorBrush(color_0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, diffuseMaterial)
		{
			BackMaterial = diffuseMaterial
		});
		if (lineMesh != null)
		{
			for (int m = 0; m < 6; m++)
			{
				int num3 = (m + 1) % 6;
				rnFnioQevJP(lineMesh, array[m], array[num3], 1.2);
				rnFnioQevJP(lineMesh, array2[m], array2[num3], 1.2);
				rnFnioQevJP(lineMesh, array[m], array2[m], 1.2);
			}
		}
	}

	private static void YZEni4dDjir(Model3DGroup model3DGroup_0, Point3D point3D_0, Point3D point3D_1, double double_12, System.Windows.Media.Color color_0, int int_0 = 12)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 1E-06)
		{
			vector.Normalize();
			Vector3D vector2 = ((Math.Abs(vector.Z) <= 0.9) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(1.0, 0.0, 0.0));
			Vector3D vector3D = Vector3D.CrossProduct(vector, vector2);
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			vector3D2.Normalize();
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			for (int i = 0; i < int_0; i++)
			{
				double num = (double)i * 2.0 * Math.PI / (double)int_0;
				Vector3D vector3D3 = vector3D * (double_12 * Math.Cos(num)) + vector3D2 * (double_12 * Math.Sin(num));
				meshGeometry3D.Positions.Add(point3D_0 + vector3D3);
				meshGeometry3D.Positions.Add(point3D_1 + vector3D3);
			}
			for (int j = 0; j < int_0; j++)
			{
				int num2 = (j + 1) % int_0;
				int value = j * 2;
				int value2 = j * 2 + 1;
				int value3 = num2 * 2;
				int value4 = num2 * 2 + 1;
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
			for (int k = 0; k < int_0; k++)
			{
				int num3 = (k + 1) % int_0;
				int value5 = k * 2;
				int value6 = num3 * 2;
				int value7 = k * 2 + 1;
				int value8 = num3 * 2 + 1;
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

	private static void rnFnioQevJP(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_12 = 1.5)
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
			double num = double_12 / 2.0;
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

	private static void vU9nikiitdT(MeshGeometry3D meshGeometry3D_0, List<QuKmCTTYwcYtRykB5GcZ> list_1, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_1, double double_12, string string_0)
	{
		if (vector3D_1.Length <= 0.0001)
		{
			vector3D_1 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_1.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_1 * double_12;
		Point3D point3D2 = point3D_1 + vector3D_1 * double_12;
		rnFnioQevJP(meshGeometry3D_0, point3D_0, point3D + vector3D_1 * 12.0, 0.6);
		rnFnioQevJP(meshGeometry3D_0, point3D_1, point3D2 + vector3D_1 * 12.0, 0.6);
		rnFnioQevJP(meshGeometry3D_0, point3D, point3D2, 1.2);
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
		rnFnioQevJP(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0);
		rnFnioQevJP(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0);
		list_1.Add(new QuKmCTTYwcYtRykB5GcZ
		{
			P1 = point3D,
			eXpTYQamfHM = point3D2,
			Text = string_0
		});
	}

	private void IuMniA6kM4k()
	{
		if (K5MneE6s3rp != null)
		{
			double num = O4jneu0fU40 * Math.PI / 180.0;
			double num2 = Jkdne1HmwW0 * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D(num3 * Math.Sin(num), (0.0 - num3) * Math.Cos(num), Math.Sin(num2));
			vector3D.Normalize();
			double num4 = 1200.0 / p9Hne7IfbG9;
			Point3D point3D = new Point3D(ywLnea3pAWC.X, ywLnea3pAWC.Y, ywLnea3pAWC.Z);
			((ProjectionCamera)K5MneE6s3rp).Position = point3D + vector3D * num4;
			((ProjectionCamera)K5MneE6s3rp).LookDirection = -vector3D;
			((ProjectionCamera)K5MneE6s3rp).UpDirection = new Vector3D(0.0, 0.0, 1.0);
			((OrthographicCamera)K5MneE6s3rp).Width = 1000.0 / p9Hne7IfbG9;
		}
	}

	private void fb8niFNVUwp()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || ViewportContainer == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		XMmniYav9ET();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked != true)
		{
			return;
		}
		double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (!(actualWidth >= 50.0) || !(actualHeight >= 50.0))
		{
			return;
		}
		foreach (QuKmCTTYwcYtRykB5GcZ item in baKneKNDQkY)
		{
			Point3D point3D_ = new Point3D((item.P1.X + item.eXpTYQamfHM.X) / 2.0, (item.P1.Y + item.eXpTYQamfHM.Y) / 2.0, (item.P1.Z + item.eXpTYQamfHM.Z) / 2.0);
			Point val = jp9nidYb4pp(point3D_, actualWidth, actualHeight);
			if (!(val.X < 0.0) && !(val.X > actualWidth) && !(val.Y < 0.0) && !(val.Y > actualHeight))
			{
				Border border = new Border
				{
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(190, 24, 24, 36)),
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

	private void XMmniYav9ET()
	{
		if (PreviewCanvas == null)
		{
			return;
		}
		StackPanel Kc5TYrJiJy6 = new StackPanel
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
			Kc5TYrJiJy6.Children.Add(stackPanel);
		};
		string value = ((zwGneGrhxr3 != null) ? $"{zwGneGrhxr3.Name} (ID: {zwGneGrhxr3.Id.bqynAg4Pog4()})" : "Chưa chọn cột");
		action("Cột thép", $"{value} | H={Math.Round(wgmnermlJHm)} × B={Math.Round(AMjneX48iIV)}", (!eo4ne8rMiw2) ? System.Windows.Media.Color.FromRgb(220, 38, 38) : System.Windows.Media.Color.FromRgb(148, 163, 184));
		string value2 = ((ADDnehtEmVs == null) ? "Chưa chọn kèo" : $"{ADDnehtEmVs.Name} (ID: {ADDnehtEmVs.Id.bqynAg4Pog4()})");
		string arg = $"{value2} | H={Math.Round(fB5nefL4wLj)} × B={Math.Round(OWAneIegCRW)} | Dốc {Math.Round(MpVneWAFru6, 1)}°";
		action("Kèo thép", arg, System.Windows.Media.Color.FromRgb(37, 99, 235));
		action(GnPneQBlqDG.JointType switch
		{
			ColumnTopRafterJointType.HorizontalClampedSeat => "KÈO 01c - BẢN KẸP NGANG", 
			ColumnTopRafterJointType.EaveSlopedEndPlate => "KÈO 01 - NÁCH KHUNG XIÊN VÁT", 
			ColumnTopRafterJointType.ColumnCapFlat => "KÈO 01a - MẶT BÍCH ĐỈNH CỘT PHẲNG", 
			ColumnTopRafterJointType.RidgeMiddleColumn => "KÈO 01b - NÚT ĐỈNH NÓC CỘT GIỮA", 
			_ => "LIÊN KẾT ĐỈNH CỘT - KÈO", 
		}, $"Bản mã {GnPneQBlqDG.CapPlateThickness}mm | 3 Sườn {GnPneQBlqDG.TriangularStiffenerThickness}mm", System.Windows.Media.Color.FromRgb(34, 197, 94));
		action("Bu lông liên kết", GnPneQBlqDG.BoltDiameter + " | 4 cặp (8 bu lông)", System.Windows.Media.Color.FromRgb(234, 179, 8));
		Border element = new Border
		{
			Child = Kc5TYrJiJy6,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(element);
	}

	private Point jp9nidYb4pp(Point3D point3D_0, double double_12, double double_13)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (K5MneE6s3rp != null)
		{
			Vector3D lookDirection = ((ProjectionCamera)K5MneE6s3rp).LookDirection;
			lookDirection.Normalize();
			Vector3D upDirection = ((ProjectionCamera)K5MneE6s3rp).UpDirection;
			upDirection.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, upDirection);
			vector3D.Normalize();
			Vector3D vector = Vector3D.CrossProduct(vector3D, lookDirection);
			vector.Normalize();
			Vector3D vector2 = point3D_0 - (((ProjectionCamera)K5MneE6s3rp).Position + lookDirection * 500.0);
			double num = Vector3D.DotProduct(vector2, vector3D);
			double num2 = Vector3D.DotProduct(vector2, vector);
			double width = ((OrthographicCamera)K5MneE6s3rp).Width;
			double num3 = width * (double_13 / double_12);
			double num4 = double_12 / 2.0 + num / width * double_12;
			double num5 = double_13 / 2.0 - num2 / num3 * double_13;
			return new Point(num4, num5);
		}
		return new Point(-100.0, -100.0);
	}

	private void i9SnipdRuCV(object sender, MouseWheelEventArgs e)
	{
		p9Hne7IfbG9 *= ((e.Delta <= 0) ? 0.85 : 1.15);
		p9Hne7IfbG9 = Math.Max(0.2, Math.Min(p9Hne7IfbG9, 5.0));
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void uwhnitGOCu0(object sender, MouseButtonEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (WuKnegjeGK8 = Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119));
		dY3neqACdBw = !flag;
		YelneOd1IxP = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
		((FrameworkElement)ViewportContainer).Cursor = (flag ? Cursors.SizeAll : Cursors.Hand);
		e.Handled = true;
	}

	private void tbXnizsoFf5(object sender, MouseButtonEventArgs e)
	{
		dY3neqACdBw = false;
		WuKnegjeGK8 = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		e.Handled = true;
	}

	private void v7xneVNLlRf(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		WuKnegjeGK8 = true;
		dY3neqACdBw = false;
		YelneOd1IxP = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.SizeAll;
		e.Handled = true;
	}

	private void LohnenA4Dg0(object sender, MouseButtonEventArgs e)
	{
		WuKnegjeGK8 = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
		((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		e.Handled = true;
	}

	private void Ay4nesdpm13(object sender, MouseButtonEventArgs e)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle)
		{
			WuKnegjeGK8 = true;
			dY3neqACdBw = false;
			YelneOd1IxP = e.GetPosition((IInputElement)ViewportContainer);
			((UIElement)ViewportContainer).CaptureMouse();
			((FrameworkElement)ViewportContainer).Cursor = Cursors.SizeAll;
			e.Handled = true;
		}
	}

	private void sHcneHmj070(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Middle)
		{
			WuKnegjeGK8 = false;
			((UIElement)ViewportContainer).ReleaseMouseCapture();
			((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	private void PZuneU9fVLS(object sender, MouseEventArgs e)
	{
		dY3neqACdBw = false;
		WuKnegjeGK8 = false;
		if (ViewportContainer != null)
		{
			((FrameworkElement)ViewportContainer).Cursor = Cursors.Arrow;
		}
	}

	private void i6kneLc8kYY(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!dY3neqACdBw && !WuKnegjeGK8)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)ViewportContainer);
		Vector val = position - YelneOd1IxP;
		YelneOd1IxP = position;
		if (!dY3neqACdBw)
		{
			if (WuKnegjeGK8)
			{
				double num = 1000.0 / p9Hne7IfbG9 / ((((FrameworkElement)ViewportContainer).ActualWidth <= 0.0) ? 800.0 : ((FrameworkElement)ViewportContainer).ActualWidth);
				Vector3D lookDirection = ((ProjectionCamera)K5MneE6s3rp).LookDirection;
				lookDirection.Normalize();
				Vector3D upDirection = ((ProjectionCamera)K5MneE6s3rp).UpDirection;
				upDirection.Normalize();
				Vector3D vector3D = Vector3D.CrossProduct(lookDirection, upDirection);
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, lookDirection);
				vector3D2.Normalize();
				ywLnea3pAWC -= vector3D * (val.X * num) - vector3D2 * (val.Y * num);
			}
		}
		else
		{
			O4jneu0fU40 += val.X * 0.4;
			Jkdne1HmwW0 += val.Y * 0.4;
			Jkdne1HmwW0 = Math.Max(-85.0, Math.Min(85.0, Jkdne1HmwW0));
		}
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void CAlneCHbM0m(object sender, RoutedEventArgs e)
	{
		O4jneu0fU40 = 45.0;
		Jkdne1HmwW0 = 30.0;
		ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void ySHnei3NOjT(object sender, RoutedEventArgs e)
	{
		O4jneu0fU40 = 0.0;
		Jkdne1HmwW0 = 0.0;
		ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void jTXneemsADE(object sender, RoutedEventArgs e)
	{
		O4jneu0fU40 = 90.0;
		Jkdne1HmwW0 = 0.0;
		ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void FJxnelXy98q(object sender, RoutedEventArgs e)
	{
		O4jneu0fU40 = 0.0;
		Jkdne1HmwW0 = 89.9;
		ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void dwvneM78Rvb(object sender, RoutedEventArgs e)
	{
		O4jneu0fU40 = 45.0;
		Jkdne1HmwW0 = 30.0;
		p9Hne7IfbG9 = 1.0;
		ywLnea3pAWC = new Vector3D(0.0, 0.0, 0.0);
		IuMniA6kM4k();
		fb8niFNVUwp();
	}

	private void u1Kne9lpMqy(object sender, RoutedEventArgs e)
	{
		fb8niFNVUwp();
	}

	private void uW7nexF941Y(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TransparencyText != null)
		{
			TransparencyText.Text = $"Trong suốt: {Math.Round(e.NewValue)}%";
		}
		JJsni1yOyEM();
	}

	private void CLTnemGad33(object sender, SizeChangedEventArgs e)
	{
		fb8niFNVUwp();
	}

	private void xJHnejRVUEh()
	{
		double designAxialForceN = GnPneQBlqDG.DesignAxialForceN;
		double designShearForceV = GnPneQBlqDG.DesignShearForceV;
		double designMomentM = GnPneQBlqDG.DesignMomentM;
		double num = 120.0;
		double double_ = (Math.Abs(designMomentM) / (fB5nefL4wLj * 0.00085 + 0.1) + Math.Max(0.0, 0.0 - designAxialForceN) / 4.0) / num;
		double num2 = 85.0;
		double double_2 = designShearForceV / 4.0 / num2;
		double double_3 = designMomentM * 0.008 / Math.Pow(GnPneQBlqDG.PlateThickness / 10.0, 2.0);
		double double_4 = designMomentM * 0.005 / (up6ne2FRnmT / 10.0);
		fVaneNskHAA(CalcBoltTensionText, "Kéo Bu Lông", double_);
		fVaneNskHAA(CalcBoltShearText, "Cắt Bu Lông", double_2);
		fVaneNskHAA(CalcPlateBendingText, "Uốn Bản Mã", double_3);
		fVaneNskHAA(CalcColumnWebText, "Bụng Cột", double_4);
	}

	private void fVaneNskHAA(TextBlock? label, string string_0, double double_12)
	{
		if (label != null)
		{
			string value = ((double_12 > 1.0) ? "KHÔNG ĐẠT" : "ĐẠT");
			string value2 = ((double_12 > 1.0) ? "#FF5252" : "#4CAF50");
			label.Text = $"• {string_0}: {double_12:F2} [{value}]";
			label.Foreground = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(value2));
		}
	}

	public void RwOnecjPD44()
	{
		try
		{
			SelectionPromptBanner.Show("Nút Đỉnh Cột - Kèo", "Chọn Cột Thép (Structural Column)...");
			Autodesk.Revit.DB.Reference reference = hugneDeA3I8.Selection.PickObject(ObjectType.Element, new StructuralColumnSelectionFilter(), "Chon mot cot thep.");
			if (reference != null)
			{
				zwGneGrhxr3 = aoZnebhe1RP.GetElement(reference) as FamilyInstance;
				SelectionPromptBanner.Show("Nút Đỉnh Cột - Kèo", "Chọn Kèo Thép 1 (Structural Framing)...");
				Autodesk.Revit.DB.Reference reference2 = hugneDeA3I8.Selection.PickObject(ObjectType.Element, new BeamOverColumnStructuralFramingSelectionFilter(), "Chon keo thep.");
				if (reference2 != null)
				{
					ADDnehtEmVs = aoZnebhe1RP.GetElement(reference2) as FamilyInstance;
					IBqniXTI7yK();
					JJsni1yOyEM();
					xJHnejRVUEh();
				}
			}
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

	private void UhXneToF17n(object sender, RoutedEventArgs e)
	{
		RwOnecjPD44();
	}

	private void AVNne3U9ZBN(object sender, RoutedEventArgs e)
	{
		if (zwGneGrhxr3 == null || ADDnehtEmVs == null)
		{
			TaskDialog.Show("HT-Structural", "Vui long chon Cot thep va Keo thep truoc khi ap dung.");
			RwOnecjPD44();
			return;
		}
		djxni5t7J4J();
		Hd7neB4qxhh.EhFTTrUoOm((UIApplication uiapplication_1) =>
		{
			if (!SteelColumnTopRafterService.B1as99AUWvg(uiapplication_1.ActiveUIDocument.Document, zwGneGrhxr3, ADDnehtEmVs, rsCnewJUDI6, GnPneQBlqDG, GnPneQBlqDG.CreatedHandles, out var list_))
			{
				TaskDialog.Show("HT-Structural", "Loi khi tao lien ket: " + SteelColumnTopRafterService.LastErrorMessage);
			}
			else
			{
				GnPneQBlqDG.CreatedHandles = list_;
				SteelColumnTopRafterConfigStorage.oByTUU4vsHb(zwGneGrhxr3, GnPneQBlqDG);
				TaskDialog.Show("HT-Structural", "Da tao thanh cong lien ket Nut Dinh Cot - Keo!");
			}
		});
		WagnevWGxJl.Raise();
	}

	private double MIxneZIsNy8(string string_0, double double_12)
	{
		if (double.TryParse(string_0, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return double_12;
	}

	private void r7UnePhq7VY(System.Windows.Controls.ComboBox comboBox_0, string string_0)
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
	private void eDqneR5I00B(UIApplication uiapplication_1)
	{
		if (!SteelColumnTopRafterService.B1as99AUWvg(uiapplication_1.ActiveUIDocument.Document, zwGneGrhxr3, ADDnehtEmVs, rsCnewJUDI6, GnPneQBlqDG, GnPneQBlqDG.CreatedHandles, out var list_))
		{
			TaskDialog.Show("HT-Structural", "Loi khi tao lien ket: " + SteelColumnTopRafterService.LastErrorMessage);
			return;
		}
		GnPneQBlqDG.CreatedHandles = list_;
		SteelColumnTopRafterConfigStorage.oByTUU4vsHb(zwGneGrhxr3, GnPneQBlqDG);
		TaskDialog.Show("HT-Structural", "Da tao thanh cong lien ket Nut Dinh Cot - Keo!");
	}

	internal static bool UXx5LQhaG2sDQaSajqZA()
	{
		return oT3q0phaBL81rBIVU8Tn == null;
	}
}
