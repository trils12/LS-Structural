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
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.MomentEndPlate;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SteelMomentEndPlateWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera ncsnH3qPJeG;
	private UIApplication iZ8nsYZVdmT;

	private SteelMomentEndPlateHandler DDmnsdMcZm2;

	private ExternalEvent rfZnspl5UPJ;

	private object LuinstrYjuu;

	private object lyVnszs5vqM;

	private bool b11nHVYmYWy;

	private double FrEnHngpCoH = 300.0;

	private double XvPnHsZmFbi = 300.0;

	private double qYCnHH71RSe = 15.0;

	private double LZynHU5lKT8 = 10.0;

	private double ySqnHLEQKbZ = 300.0;

	private double LhlnHCBN4Wo = 150.0;

	private double oSCnHiYZWCx = 10.0;

	private double GJDnHe8bHMk = 6.0;

	private double ku8nHlteVA8 = 45.0;

	private double txnnHMs2ywX = 30.0;

	private double vSGnH9Pkqco = 1000.0;

	private double hYrnHxc2jJg;

	private double LSCnHmE1Crx;

	private Point E2BnHjvst77;

	private bool najnHNVEK27;

	private bool LLinHcte3I7;

	private readonly List<ConnectionPreviewDimension> BLBnHTb8lKi = new List<ConnectionPreviewDimension>();

	private bool KwPnHPgVqCp;

	private static object KPBTayhgzVNuuFC91WJS;

	public SteelMomentEndPlateWindow(UIApplication uiapplication_1, SteelMomentEndPlateHandler steelMomentEndPlateHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		InitializeComponent();
		iZ8nsYZVdmT = uiapplication_1;
		DDmnsdMcZm2 = steelMomentEndPlateHandler_1;
		rfZnspl5UPJ = externalEvent_1;
		LuinstrYjuu = familyInstance_0;
		lyVnszs5vqM = familyInstance_1;
		dhUnsiTubsS();
		egcnsxfbAZG();
		LLinHcte3I7 = true;
		vvwnsZy66YR();
	}

	private void dhUnsiTubsS()
	{
		try
		{
			ColumnNameTextBlock.Text = "Cot: " + ((Element)LuinstrYjuu).Name + " (ID: " + ((Element)LuinstrYjuu).Id.ToString() + ")";
			BeamNameTextBlock.Text = "Dam: " + ((Element)lyVnszs5vqM).Name + " (ID: " + ((Element)lyVnszs5vqM).Id.ToString() + ")";
			LocationCurve locationCurve = ((Element)lyVnszs5vqM).Location as LocationCurve;
			XYZ xYZ = ((locationCurve != null) ? locationCurve.Curve.GetEndPoint(0) : XYZ.Zero);
			XYZ xYZ2 = ((locationCurve != null) ? locationCurve.Curve.GetEndPoint(1) : XYZ.Zero);
			XYZ xYZ3 = faFnsFASuFJ((FamilyInstance)LuinstrYjuu);
			XYZ xYZ4 = new XYZ(xYZ3.X, xYZ3.Y, (xYZ.Z + xYZ2.Z) / 2.0);
			XYZ xyz_ = ((Instance)LuinstrYjuu).GetTransform().BasisZ.Normalize();
			(double, double, double, double, double, XYZ, XYZ, XYZ) tuple = SteelMomentEndPlateService.qJYsl7mNOPc(LuinstrYjuu, xYZ4, xyz_);
			(FrEnHngpCoH, XvPnHsZmFbi, qYCnHH71RSe, LZynHU5lKT8, _, _, _, _) = tuple;
			if (tuple.Item8 != null && !(tuple.Item8.DistanceTo(XYZ.Zero) <= 0.001))
			{
				xYZ4 = tuple.Item8;
			}
			double num = xYZ.DistanceTo(xYZ4);
			double num2 = xYZ2.DistanceTo(xYZ4);
			XYZ xyz_2 = ((num >= num2) ? xYZ2 : xYZ);
			XYZ xyz_3 = ((num >= num2) ? (xYZ - xYZ2).Normalize() : (xYZ2 - xYZ).Normalize());
			(double, double, double, double, double, XYZ, XYZ, XYZ) tuple3 = SteelMomentEndPlateService.Nc0sl1TDBhK(lyVnszs5vqM, xyz_2, xyz_3);
			ySqnHLEQKbZ = tuple3.Item1;
			LhlnHCBN4Wo = tuple3.Item2;
			oSCnHiYZWCx = tuple3.Item3;
			GJDnHe8bHMk = tuple3.Item4;
			bool flag = SteelElementProperties.GetSteelElementProperties((Element)LuinstrYjuu) != null;
			bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)lyVnszs5vqM) != null;
			if (!flag || !flag2)
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			PL9nslGkCw9();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc tiet dien cot/dam: ", ex);
		}
	}

	private void YKKnseYxoAY(object sender, RoutedEventArgs e)
	{
		if (LLinHcte3I7)
		{
			vvwnsZy66YR();
		}
	}

	private void PL9nslGkCw9()
	{
		try
		{
			SteelMomentEndPlateConfig steelMomentEndPlateConfig = SteelMomentEndPlateConfigStorage.nGqTHU7kZRP((Element)lyVnszs5vqM, ((Element)LuinstrYjuu).Id.ToString());
			if (steelMomentEndPlateConfig == null)
			{
				steelMomentEndPlateConfig = SteelMomentEndPlateConfigStorage.lNjTHeIUiIJ();
			}
			if (steelMomentEndPlateConfig != null)
			{
				WSlnsM9NV7p(steelMomentEndPlateConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh: ", ex);
		}
	}

	private void WSlnsM9NV7p(SteelMomentEndPlateConfig steelMomentEndPlateConfig_0)
	{
		if (steelMomentEndPlateConfig_0 == null)
		{
			return;
		}
		try
		{
			if (!steelMomentEndPlateConfig_0.IsBuiltUpSection)
			{
				((System.Windows.Controls.Primitives.ToggleButton)RolledSteelRadio).IsChecked = true;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked = true;
			}
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = steelMomentEndPlateConfig_0.PlateThickness.ToString();
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = steelMomentEndPlateConfig_0.PlateWidth.ToString();
			((System.Windows.Controls.TextBox)ExtTopTextBox).Text = steelMomentEndPlateConfig_0.ExtTop.ToString();
			((System.Windows.Controls.TextBox)ExtBottomTextBox).Text = steelMomentEndPlateConfig_0.ExtBottom.ToString();
			BXKnsc4RCid((System.Windows.Controls.ComboBox)BoltStandardComboBox, steelMomentEndPlateConfig_0.BoltStandard);
			BXKnsc4RCid((System.Windows.Controls.ComboBox)BoltGradeComboBox, steelMomentEndPlateConfig_0.BoltGrade);
			BXKnsc4RCid((System.Windows.Controls.ComboBox)BoltDiameterComboBox, steelMomentEndPlateConfig_0.BoltDiameter);
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = steelMomentEndPlateConfig_0.BoltGauge.ToString();
			((System.Windows.Controls.TextBox)SpacingsYTopOutTextBox).Text = steelMomentEndPlateConfig_0.SpacingsYTopOutText;
			((System.Windows.Controls.TextBox)SpacingsYTopInTextBox).Text = steelMomentEndPlateConfig_0.SpacingsYTopInText;
			((System.Windows.Controls.TextBox)SpacingsYBottomInTextBox).Text = steelMomentEndPlateConfig_0.SpacingsYBottomInText;
			((System.Windows.Controls.TextBox)SpacingsYBottomOutTextBox).Text = steelMomentEndPlateConfig_0.SpacingsYBottomOutText;
			((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text = steelMomentEndPlateConfig_0.WeldThicknessFlange.ToString();
			((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text = steelMomentEndPlateConfig_0.WeldThicknessWeb.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)HasStiffenerCheckBox).IsChecked = steelMomentEndPlateConfig_0.HasStiffener;
			((System.Windows.Controls.TextBox)StiffenerThicknessTextBox).Text = steelMomentEndPlateConfig_0.StiffenerThickness.ToString();
			((System.Windows.Controls.TextBox)StiffenerLengthTextBox).Text = steelMomentEndPlateConfig_0.StiffenerLength.ToString();
			((System.Windows.Controls.TextBox)StiffenerHeightTextBox).Text = steelMomentEndPlateConfig_0.StiffenerHeight.ToString();
			((System.Windows.Controls.TextBox)StiffenerSpacingsXTextBox).Text = steelMomentEndPlateConfig_0.StiffenerSpacingsX;
			((System.Windows.Controls.Primitives.ToggleButton)HasContinuityPlatesCheckBox).IsChecked = steelMomentEndPlateConfig_0.HasContinuityPlates;
			((System.Windows.Controls.TextBox)ContinuityThicknessTextBox).Text = steelMomentEndPlateConfig_0.ContinuityThickness.ToString();
			((System.Windows.Controls.TextBox)ContinuityChamferTextBox).Text = steelMomentEndPlateConfig_0.ContinuityChamfer.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)HasBeamWebStiffenerCheckBox).IsChecked = steelMomentEndPlateConfig_0.HasBeamWebStiffener;
			((System.Windows.Controls.TextBox)BeamWebStiffenerThicknessTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerThk.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerChamferTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerChamfer.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferXTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerOuterChamferX.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferYTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerOuterChamferY.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerLengthTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerLength.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerWidthTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerWidth.ToString();
			((System.Windows.Controls.TextBox)BeamWebStiffenerSpacingsZTextBox).Text = steelMomentEndPlateConfig_0.BeamWebStiffenerSpacingsZ;
			((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked = steelMomentEndPlateConfig_0.IsInverted;
			Mwyns185SZj(null, null);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi dien thong so len UI: ", ex);
		}
	}

	private SteelMomentEndPlateConfig? pZGns9E24EQ()
	{
		try
		{
			double result2;
			double result3;
			double result4;
			object obj2;
			if (double.TryParse(((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text, out var result) && result > 0.0)
			{
				if (double.TryParse(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text, out result2) && result2 > 0.0)
				{
					if (!double.TryParse(((System.Windows.Controls.TextBox)ExtTopTextBox).Text, out result3) || !(result3 >= 0.0))
					{
						TaskDialog.Show("Loi", "Do nho canh tren khong hop le.");
						return null;
					}
					if (double.TryParse(((System.Windows.Controls.TextBox)ExtBottomTextBox).Text, out result4) && result4 >= 0.0)
					{
						ComboBoxItem obj = ((Selector)BoltStandardComboBox).SelectedItem as ComboBoxItem;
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
									goto IL_02eb;
								}
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "ASTM A325";
						goto IL_02eb;
					}
					TaskDialog.Show("Loi", "Do nho canh duoi khong hop le.");
					return null;
				}
				TaskDialog.Show("Loi", "Chieu rong ban ma phai la so duong.");
				return null;
			}
			TaskDialog.Show("Loi", "Chieu day ban ma phai la so duong.");
			return null;
			IL_0317:
			object obj3;
			string boltGrade = (string)obj3;
			ComboBoxItem obj4 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
			object obj5;
			if (obj4 != null)
			{
				object content2 = obj4.Content;
				if (content2 != null)
				{
					obj5 = content2.ToString();
					if (obj5 != null)
					{
						goto IL_0345;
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
			goto IL_0345;
			IL_0140:
			SteelMomentEndPlateConfig steelMomentEndPlateConfig;
			object obj6;
			steelMomentEndPlateConfig.ColumnId = (string)obj6;
			object obj7 = lyVnszs5vqM;
			object obj8;
			if (obj7 != null)
			{
				obj8 = ((Element)obj7).Id.ToString();
				if (obj8 != null)
				{
					goto IL_0162;
				}
			}
			else
			{
				obj8 = null;
			}
			obj8 = "";
			goto IL_0162;
			IL_0162:
			steelMomentEndPlateConfig.BeamId = (string)obj8;
			steelMomentEndPlateConfig.PlateThickness = result;
			steelMomentEndPlateConfig.PlateWidth = result2;
			steelMomentEndPlateConfig.ExtTop = result3;
			steelMomentEndPlateConfig.ExtBottom = result4;
			string boltStandard;
			steelMomentEndPlateConfig.BoltStandard = boltStandard;
			steelMomentEndPlateConfig.BoltGrade = boltGrade;
			string boltDiameter;
			steelMomentEndPlateConfig.BoltDiameter = boltDiameter;
			double result5;
			steelMomentEndPlateConfig.BoltGauge = result5;
			steelMomentEndPlateConfig.SpacingsYTopOutText = ((System.Windows.Controls.TextBox)SpacingsYTopOutTextBox).Text;
			steelMomentEndPlateConfig.SpacingsYTopInText = ((System.Windows.Controls.TextBox)SpacingsYTopInTextBox).Text;
			steelMomentEndPlateConfig.SpacingsYBottomInText = ((System.Windows.Controls.TextBox)SpacingsYBottomInTextBox).Text;
			steelMomentEndPlateConfig.SpacingsYBottomOutText = ((System.Windows.Controls.TextBox)SpacingsYBottomOutTextBox).Text;
			double result6;
			steelMomentEndPlateConfig.WeldThicknessFlange = result6;
			double result7;
			steelMomentEndPlateConfig.WeldThicknessWeb = result7;
			bool valueOrDefault;
			steelMomentEndPlateConfig.HasStiffener = valueOrDefault;
			double result8;
			steelMomentEndPlateConfig.StiffenerThickness = result8;
			double result9;
			steelMomentEndPlateConfig.StiffenerLength = result9;
			double result10;
			steelMomentEndPlateConfig.StiffenerHeight = result10;
			steelMomentEndPlateConfig.StiffenerSpacingsX = ((System.Windows.Controls.TextBox)StiffenerSpacingsXTextBox).Text;
			bool valueOrDefault2;
			steelMomentEndPlateConfig.HasContinuityPlates = valueOrDefault2;
			double result11;
			steelMomentEndPlateConfig.ContinuityThickness = result11;
			double result12;
			steelMomentEndPlateConfig.ContinuityChamfer = result12;
			bool valueOrDefault3;
			steelMomentEndPlateConfig.HasBeamWebStiffener = valueOrDefault3;
			double result13;
			steelMomentEndPlateConfig.BeamWebStiffenerThk = result13;
			double result14;
			steelMomentEndPlateConfig.BeamWebStiffenerChamfer = result14;
			double result15;
			steelMomentEndPlateConfig.BeamWebStiffenerOuterChamferX = result15;
			double result16;
			steelMomentEndPlateConfig.BeamWebStiffenerOuterChamferY = result16;
			double result17;
			steelMomentEndPlateConfig.BeamWebStiffenerLength = result17;
			double result18;
			steelMomentEndPlateConfig.BeamWebStiffenerWidth = result18;
			steelMomentEndPlateConfig.BeamWebStiffenerSpacingsZ = ((System.Windows.Controls.TextBox)BeamWebStiffenerSpacingsZTextBox).Text;
			bool valueOrDefault4;
			steelMomentEndPlateConfig.IsInverted = valueOrDefault4;
			steelMomentEndPlateConfig.IsBuiltUpSection = ((System.Windows.Controls.Primitives.ToggleButton)BuiltUpSteelRadio).IsChecked == true;
			return steelMomentEndPlateConfig;
			IL_0345:
			boltDiameter = (string)obj5;
			if (double.TryParse(((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text, out result5) && result5 > 0.0)
			{
				if (double.TryParse(((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text, out result6) && result6 > 0.0)
				{
					if (double.TryParse(((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text, out result7) && result7 > 0.0)
					{
						valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)HasStiffenerCheckBox).IsChecked == true;
						result8 = 0.0;
						result9 = 0.0;
						result10 = 0.0;
						if (valueOrDefault)
						{
							if (!double.TryParse(((System.Windows.Controls.TextBox)StiffenerThicknessTextBox).Text, out result8) || !(result8 > 0.0))
							{
								TaskDialog.Show("Loi", "Chieu day suon gia cuong phai la so duong.");
								return null;
							}
							if (!double.TryParse(((System.Windows.Controls.TextBox)StiffenerLengthTextBox).Text, out result9) || result9 <= 0.0)
							{
								TaskDialog.Show("Loi", "Chieu dai suon gia cuong phai la so duong.");
								return null;
							}
							if (!double.TryParse(((System.Windows.Controls.TextBox)StiffenerHeightTextBox).Text, out result10) || result10 <= 0.0)
							{
								TaskDialog.Show("Loi", "Chieu cao suon gia cuong phai la so duong.");
								return null;
							}
						}
						valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)HasContinuityPlatesCheckBox).IsChecked == true;
						result11 = 0.0;
						result12 = 15.0;
						if (valueOrDefault2)
						{
							if (!double.TryParse(((System.Windows.Controls.TextBox)ContinuityThicknessTextBox).Text, out result11) || result11 <= 0.0)
							{
								TaskDialog.Show("Loi", "Chieu day tam gia cuong bung cot phai la so duong.");
								return null;
							}
							double.TryParse(((System.Windows.Controls.TextBox)ContinuityChamferTextBox).Text, out result12);
						}
						valueOrDefault3 = ((System.Windows.Controls.Primitives.ToggleButton)HasBeamWebStiffenerCheckBox).IsChecked == true;
						result13 = 0.0;
						result14 = 15.0;
						result15 = 15.0;
						result16 = 15.0;
						result17 = 150.0;
						result18 = 70.0;
						if (valueOrDefault3)
						{
							if (!double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerThicknessTextBox).Text, out result13) || result13 <= 0.0)
							{
								TaskDialog.Show("Loi", "Chieu day suon gia cuong bung dam phai la so duong.");
								return null;
							}
							if (!double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerLengthTextBox).Text, out result17) || !(result17 > 0.0))
							{
								TaskDialog.Show("Loi", "Chieu dai suon gia cuong bung dam hb phai la so duong.");
								return null;
							}
							if (!double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerWidthTextBox).Text, out result18) || !(result18 > 0.0))
							{
								TaskDialog.Show("Loi", "Chieu rong suon gia cuong bung dam lb phai la so duong.");
								return null;
							}
							double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerChamferTextBox).Text, out result14);
							double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferXTextBox).Text, out result15);
							double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferYTextBox).Text, out result16);
						}
						valueOrDefault4 = ((System.Windows.Controls.Primitives.ToggleButton)InvertBoltCheckBox).IsChecked == true;
						steelMomentEndPlateConfig = new SteelMomentEndPlateConfig();
						object luinstrYjuu = LuinstrYjuu;
						if (luinstrYjuu != null)
						{
							obj6 = ((Element)luinstrYjuu).Id.ToString();
							if (obj6 != null)
							{
								goto IL_0140;
							}
						}
						else
						{
							obj6 = null;
						}
						obj6 = "";
						goto IL_0140;
					}
					TaskDialog.Show("Loi", "Co duong han bung phai la so duong.");
					return null;
				}
				TaskDialog.Show("Loi", "Co duong han canh phai la so duong.");
				return null;
			}
			TaskDialog.Show("Loi", "Khoang cach ngang g cua bu long phai la so duong.");
			return null;
			IL_02eb:
			boltStandard = (string)obj2;
			ComboBoxItem obj9 = ((Selector)BoltGradeComboBox).SelectedItem as ComboBoxItem;
			if (obj9 != null)
			{
				object content3 = obj9.Content;
				if (content3 == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = content3.ToString();
					if (obj3 != null)
					{
						goto IL_0317;
					}
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "A325";
			goto IL_0317;
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Loi doc thong so UI: " + ex.Message);
			return null;
		}
	}

	private void egcnsxfbAZG()
	{
		b11nHVYmYWy = true;
		try
		{
			((ItemsControl)PresetComboBox).Items.Clear();
			foreach (string item in SteelMomentEndPlateConfigStorage.sT0THmm4Rf2())
			{
				((ItemsControl)PresetComboBox).Items.Add(item);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi refresh danh sach preset: ", ex);
		}
		finally
		{
			b11nHVYmYWy = false;
		}
	}

	private void Seqnsm9YLKu(object sender, SelectionChangedEventArgs e)
	{
		if (b11nHVYmYWy)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem as string;
		if (!string.IsNullOrEmpty(text))
		{
			SteelMomentEndPlateConfig steelMomentEndPlateConfig = SteelMomentEndPlateConfigStorage.tJ6THxav5p1(text);
			if (steelMomentEndPlateConfig != null)
			{
				WSlnsM9NV7p(steelMomentEndPlateConfig);
				vvwnsZy66YR();
			}
		}
	}

	private void sBAnsjcIPvh(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0016;
			}
		}
		obj = "";
		goto IL_0016;
		IL_0016:
		string text2 = (string)obj;
		if (!string.IsNullOrEmpty(text2))
		{
			SteelMomentEndPlateConfig steelMomentEndPlateConfig = pZGns9E24EQ();
			if (steelMomentEndPlateConfig != null)
			{
				SteelMomentEndPlateConfigStorage.gNmTHMmRM92(text2, steelMomentEndPlateConfig);
				egcnsxfbAZG();
				b11nHVYmYWy = true;
				((Selector)PresetComboBox).SelectedItem = text2;
				b11nHVYmYWy = false;
				NewPresetNameTextBox.Text = "";
				TaskDialog.Show("Thanh Cong", "Da luu mau thiet lap '" + text2 + "' thanh cong!");
			}
		}
		else
		{
			TaskDialog.Show("Loi", "Vui long nhap ten mau thiet lap de luu.");
		}
	}

	private void x70nsN0O3T9(object sender, RoutedEventArgs e)
	{
		string text = ((Selector)PresetComboBox).SelectedItem as string;
		if (!string.IsNullOrEmpty(text))
		{
			SteelMomentEndPlateConfigStorage.wR1TH9BnOCt(text);
			egcnsxfbAZG();
			TaskDialog.Show("Thanh Cong", "Da xoa mau thiet lap '" + text + "'!");
		}
		else
		{
			TaskDialog.Show("Thong Bao", "Vui long chon mau thiet lap can xoa.");
		}
	}

	private void BXKnsc4RCid(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (comboBox_0 == null || string.IsNullOrEmpty(string_0))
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

	private double? XIUnsTJtX14(FamilySymbol familySymbol_0, string[] string_0)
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

	public void K5pns31uWao()
	{
		try
		{
			UIDocument activeUIDocument = iZ8nsYZVdmT.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Hide();
			FamilyInstance familyInstance = null;
			try
			{
				SelectionPromptBanner.Show("Mặt Bích Mô-men", "Chon cot thep (Structural Column) de lam cot lien ket...");
				Autodesk.Revit.DB.Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new StructuralColumnSelectionFilter(), "Chon cot thep.");
				if (reference != null)
				{
					familyInstance = activeUIDocument.Document.GetElement(reference) as FamilyInstance;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (familyInstance != null)
			{
				FamilyInstance familyInstance2 = null;
				try
				{
					SelectionPromptBanner.Show("Mặt Bích Mô-men", "Chon dam thep (Structural Framing) de lien ket vao canh cot...");
					Autodesk.Revit.DB.Reference reference2 = activeUIDocument.Selection.PickObject(ObjectType.Element, new MomentEndPlateBeamSelectionFilter(), "Chon dam thep.");
					if (reference2 != null)
					{
						familyInstance2 = activeUIDocument.Document.GetElement(reference2) as FamilyInstance;
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (familyInstance2 != null)
				{
					LuinstrYjuu = familyInstance;
					lyVnszs5vqM = familyInstance2;
					dhUnsiTubsS();
					vvwnsZy66YR();
					Show();
				}
				else
				{
					Show();
				}
			}
			else
			{
				Show();
			}
		}
		catch (Exception ex3)
		{
			TaskDialog.Show("Loi", "Co loi khi chon lai: " + ex3.Message);
			Show();
		}
	}

	private void vvwnsZy66YR()
	{
		if (!LLinHcte3I7 || NJEnHZ54Yr5 == null)
		{
			return;
		}
		double.TryParse(((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text, out var result);
		double.TryParse(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text, out var result2);
		double.TryParse(((System.Windows.Controls.TextBox)ExtTopTextBox).Text, out var result3);
		double.TryParse(((System.Windows.Controls.TextBox)ExtBottomTextBox).Text, out var result4);
		double.TryParse(((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text, out var result5);
		List<double> list = hOUnsWrB4eU(((System.Windows.Controls.TextBox)SpacingsYTopOutTextBox).Text);
		List<double> list2 = hOUnsWrB4eU(((System.Windows.Controls.TextBox)SpacingsYTopInTextBox).Text);
		List<double> list3 = hOUnsWrB4eU(((System.Windows.Controls.TextBox)SpacingsYBottomInTextBox).Text);
		List<double> list4 = hOUnsWrB4eU(((System.Windows.Controls.TextBox)SpacingsYBottomOutTextBox).Text);
		List<double> list5 = new List<double>();
		double num = ySqnHLEQKbZ / 2.0;
		double num2 = 0.0;
		foreach (double item in list)
		{
			num2 += item;
			list5.Add(num + num2);
		}
		num2 = 0.0;
		foreach (double item2 in list2)
		{
			num2 += item2;
			list5.Add(num - num2);
		}
		num = (0.0 - ySqnHLEQKbZ) / 2.0;
		num2 = 0.0;
		foreach (double item3 in list3)
		{
			num2 += item3;
			list5.Add(num + num2);
		}
		num2 = 0.0;
		foreach (double item4 in list4)
		{
			num2 += item4;
			list5.Add(num - num2);
		}
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)HasStiffenerCheckBox).IsChecked == true;
		double result6 = 0.0;
		double result7 = 0.0;
		double result8 = 0.0;
		List<double> list_ = new List<double> { 0.0 };
		if (valueOrDefault)
		{
			double.TryParse(((System.Windows.Controls.TextBox)StiffenerThicknessTextBox).Text, out result6);
			double.TryParse(((System.Windows.Controls.TextBox)StiffenerLengthTextBox).Text, out result7);
			double.TryParse(((System.Windows.Controls.TextBox)StiffenerHeightTextBox).Text, out result8);
			list_ = zhins8D83K8(((System.Windows.Controls.TextBox)StiffenerSpacingsXTextBox).Text);
		}
		bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)HasContinuityPlatesCheckBox).IsChecked == true;
		double result9 = 0.0;
		double result10 = 15.0;
		if (valueOrDefault2)
		{
			double.TryParse(((System.Windows.Controls.TextBox)ContinuityThicknessTextBox).Text, out result9);
			double.TryParse(((System.Windows.Controls.TextBox)ContinuityChamferTextBox).Text, out result10);
		}
		bool valueOrDefault3 = ((System.Windows.Controls.Primitives.ToggleButton)HasBeamWebStiffenerCheckBox).IsChecked == true;
		double result11 = 0.0;
		double result12 = 15.0;
		double result13 = 15.0;
		double result14 = 15.0;
		double result15 = 150.0;
		double result16 = 70.0;
		List<double> list_2 = new List<double> { 0.0 };
		if (valueOrDefault3)
		{
			double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerThicknessTextBox).Text, out result11);
			double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerChamferTextBox).Text, out result12);
			double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferXTextBox).Text, out result13);
			double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerOuterChamferYTextBox).Text, out result14);
			if (!double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerLengthTextBox).Text, out result15) || result15 <= 0.0)
			{
				result15 = 150.0;
			}
			if (!double.TryParse(((System.Windows.Controls.TextBox)BeamWebStiffenerWidthTextBox).Text, out result16) || !(result16 > 0.0))
			{
				result16 = 70.0;
			}
			list_2 = zhins8D83K8(((System.Windows.Controls.TextBox)BeamWebStiffenerSpacingsZTextBox).Text);
		}
		yFBnsPdSvUK(result2, result, result3, result4, result5, list5, valueOrDefault, result6, result7, result8, list_, valueOrDefault2, result9, result10, valueOrDefault3, result11, result12, result13, result14, result15, result16, list_2);
	}

	private void yFBnsPdSvUK(double double_12, double double_13, double double_14, double double_15, double double_16, List<double> list_1, bool bool_5, double double_17, double double_18, double double_19, List<double> list_2, bool bool_6, double double_20, double double_21, bool bool_7, double double_22, double double_23, double double_24, double double_25, double double_26, double double_27, List<double> list_3)
	{
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0609: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_082d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Unknown result type (might be due to invalid IL or missing references)
		//IL_0809: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		if (NJEnHZ54Yr5 == null)
		{
			return;
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(150, 150, 150)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(200, 200, 200), new Vector3D(-1.0, -1.5, -2.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(100, 100, 100), new Vector3D(1.0, 1.5, 1.0)));
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		System.Windows.Media.Color color_ = System.Windows.Media.Color.FromArgb(a, 51, 65, 85);
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color color_3 = System.Windows.Media.Color.FromArgb(a, 220, 38, 38);
		System.Windows.Media.Color color_4 = System.Windows.Media.Color.FromArgb(a, 5, 150, 105);
		System.Windows.Media.Color color_5 = System.Windows.Media.Color.FromArgb(a, 124, 58, 237);
		System.Windows.Media.Color color_6 = System.Windows.Media.Color.FromRgb(217, 119, 6);
		Vector3D vector3D = new Vector3D(1.0, 0.0, 0.0);
		Vector3D vector3D2 = new Vector3D(0.0, 1.0, 0.0);
		Vector3D vector3D3 = new Vector3D(0.0, 0.0, 1.0);
		double num2 = ySqnHLEQKbZ + double_14 + double_15;
		double num3 = (ySqnHLEQKbZ / 2.0 + double_14 - double_15 - ySqnHLEQKbZ / 2.0) / 2.0;
		double double_28 = 600.0;
		double y = 0.0 - double_13 - qYCnHH71RSe / 2.0;
		double y2 = 0.0 - double_13 - FrEnHngpCoH + qYCnHH71RSe / 2.0;
		double y3 = 0.0 - double_13 - FrEnHngpCoH / 2.0;
		double num4 = FrEnHngpCoH - 2.0 * qYCnHH71RSe;
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y, 0.0), XvPnHsZmFbi, qYCnHH71RSe, double_28, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y2, 0.0), XvPnHsZmFbi, qYCnHH71RSe, double_28, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y3, 0.0), LZynHU5lKT8, num4, double_28, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, (0.0 - double_13) / 2.0, num3), double_12, double_13, num2, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
		double double_29 = 450.0;
		double y4 = 225.0;
		double num5 = ySqnHLEQKbZ / 2.0 - oSCnHiYZWCx / 2.0;
		double num6 = (0.0 - ySqnHLEQKbZ) / 2.0 + oSCnHiYZWCx / 2.0;
		double double_30 = ySqnHLEQKbZ - 2.0 * oSCnHiYZWCx;
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y4, num5), LhlnHCBN4Wo, double_29, oSCnHiYZWCx, vector3D, vector3D2, vector3D3, color_2, meshGeometry3D);
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y4, num6), LhlnHCBN4Wo, double_29, oSCnHiYZWCx, vector3D, vector3D2, vector3D3, color_2, meshGeometry3D);
		R4ZnsDcgQGb(model3DGroup, new Point3D(0.0, y4, 0.0), GJDnHe8bHMk, double_29, double_30, vector3D, vector3D2, vector3D3, color_2, meshGeometry3D);
		if (bool_5 && double_17 > 0.0 && double_18 > 0.0)
		{
			double num7 = ((double_19 <= 0.0) ? double_14 : double_19);
			double num8 = ((double_19 <= 0.0) ? double_15 : double_19);
			foreach (double item in list_2)
			{
				if (!(num7 <= 0.0))
				{
					List<Point> list_4 = new List<Point>
					{
						new Point(0.0, 0.0),
						new Point(double_18, 0.0),
						new Point(0.0, num7)
					};
					Point3D point3D_ = new Point3D(item, 0.0, ySqnHLEQKbZ / 2.0);
					u0Qnsb3Gu2y(model3DGroup, list_4, double_17, point3D_, vector3D2, vector3D3, vector3D, color_4, meshGeometry3D);
				}
				if (num8 > 0.0)
				{
					List<Point> list_5 = new List<Point>
					{
						new Point(0.0, 0.0),
						new Point(double_18, 0.0),
						new Point(0.0, 0.0 - num8)
					};
					Point3D point3D_2 = new Point3D(item, 0.0, (0.0 - ySqnHLEQKbZ) / 2.0);
					u0Qnsb3Gu2y(model3DGroup, list_5, double_17, point3D_2, vector3D2, vector3D3, vector3D, color_4, meshGeometry3D);
				}
			}
		}
		if (bool_7 && double_22 > 0.0 && double_26 > 0.0 && double_27 > 0.0)
		{
			double num9 = Math.Max(0.0, Math.Min(double_23, Math.Min(double_26, double_27) - 5.0));
			double num10 = Math.Max(0.0, Math.Min(double_24, double_26));
			double num11 = Math.Max(0.0, Math.Min(double_25, double_27));
			if (!(num10 >= 1.0) || num11 < 1.0)
			{
				num10 = 0.0;
				num11 = 0.0;
			}
			List<Point> list = new List<Point>();
			if (num9 <= 0.0)
			{
				list.Add(new Point(0.0, 0.0));
			}
			else
			{
				list.Add(new Point(num9, 0.0));
			}
			list.Add(new Point(double_26, 0.0));
			if (num10 <= 0.0 || !(num11 > 0.0))
			{
				list.Add(new Point(double_26, double_27));
			}
			else
			{
				if (!(double_27 - num11 <= 0.1))
				{
					list.Add(new Point(double_26, double_27 - num11));
				}
				if (double_26 - num10 > 0.1)
				{
					list.Add(new Point(double_26 - num10, double_27));
				}
			}
			list.Add(new Point(0.0, double_27));
			if (!(num9 <= 0.0))
			{
				list.Add(new Point(0.0, num9));
			}
			List<Point> list2 = new List<Point>();
			foreach (Point item2 in list)
			{
				Point current2 = item2;
				if (list2.Count != 0)
				{
					double x = current2.X;
					Point val = list2[list2.Count - 1];
					if (!(Math.Abs(x - val.X) > 0.1))
					{
						double y5 = current2.Y;
						val = list2[list2.Count - 1];
						if (!(Math.Abs(y5 - val.Y) > 0.1))
						{
							continue;
						}
					}
				}
				list2.Add(current2);
			}
			if (list2.Count > 2)
			{
				Point val2 = list2[0];
				Point val3 = list2[list2.Count - 1];
				if (Math.Abs(val2.X - val3.X) <= 0.1 && Math.Abs(val2.Y - val3.Y) <= 0.1)
				{
					list2.RemoveAt(list2.Count - 1);
				}
			}
			List<Point> list3 = new List<Point>();
			foreach (Point item3 in list2)
			{
				Point current3 = item3;
				list3.Add(new Point(current3.X, 0.0 - current3.Y));
			}
			foreach (double item4 in list_3)
			{
				Point3D point3D_3 = new Point3D(GJDnHe8bHMk / 2.0, 0.0, item4);
				u0Qnsb3Gu2y(model3DGroup, list2, double_22, point3D_3, vector3D2, vector3D, vector3D3, color_5, meshGeometry3D);
				Point3D point3D_4 = new Point3D((0.0 - GJDnHe8bHMk) / 2.0, 0.0, item4);
				u0Qnsb3Gu2y(model3DGroup, list3, double_22, point3D_4, vector3D2, vector3D, vector3D3, color_5, meshGeometry3D);
			}
		}
		if (bool_6 && double_20 > 0.0)
		{
			double num12 = (XvPnHsZmFbi - LZynHU5lKT8) / 2.0;
			double num13 = Math.Max(0.0, Math.Min(double_21, Math.Min(num4, num12) / 3.0));
			double[] array = new double[2] { num5, num6 };
			foreach (double z in array)
			{
				List<Point> list4 = new List<Point>();
				if (num13 <= 0.0)
				{
					list4.Add(new Point(0.0, (0.0 - num4) / 2.0));
					list4.Add(new Point(num12, (0.0 - num4) / 2.0));
					list4.Add(new Point(num12, num4 / 2.0));
					list4.Add(new Point(0.0, num4 / 2.0));
				}
				else
				{
					list4.Add(new Point(num13, (0.0 - num4) / 2.0));
					list4.Add(new Point(num12, (0.0 - num4) / 2.0));
					list4.Add(new Point(num12, num4 / 2.0));
					list4.Add(new Point(num13, num4 / 2.0));
					list4.Add(new Point(0.0, num4 / 2.0 - num13));
					list4.Add(new Point(0.0, (0.0 - num4) / 2.0 + num13));
				}
				Point3D point3D_5 = new Point3D(LZynHU5lKT8 / 2.0, y3, z);
				u0Qnsb3Gu2y(model3DGroup, list4, double_20, point3D_5, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
				List<Point> list5 = new List<Point>();
				if (num13 <= 0.0)
				{
					list5.Add(new Point(0.0, (0.0 - num4) / 2.0));
					list5.Add(new Point(0.0 - num12, (0.0 - num4) / 2.0));
					list5.Add(new Point(0.0 - num12, num4 / 2.0));
					list5.Add(new Point(0.0, num4 / 2.0));
				}
				else
				{
					list5.Add(new Point(0.0 - num13, (0.0 - num4) / 2.0));
					list5.Add(new Point(0.0 - num12, (0.0 - num4) / 2.0));
					list5.Add(new Point(0.0 - num12, num4 / 2.0));
					list5.Add(new Point(0.0 - num13, num4 / 2.0));
					list5.Add(new Point(0.0, num4 / 2.0 - num13));
					list5.Add(new Point(0.0, (0.0 - num4) / 2.0 + num13));
				}
				Point3D point3D_6 = new Point3D((0.0 - LZynHU5lKT8) / 2.0, y3, z);
				u0Qnsb3Gu2y(model3DGroup, list5, double_20, point3D_6, vector3D, vector3D2, vector3D3, color_3, meshGeometry3D);
			}
		}
		double double_31 = 20.0;
		if (BoltDiameterComboBox != null && ((Selector)BoltDiameterComboBox).SelectedItem is ComboBoxItem { Content: not null } comboBoxItem && double.TryParse(new string((comboBoxItem.Content.ToString() ?? "").Where(char.IsDigit).ToArray()), out var result) && result > 0.0)
		{
			double_31 = result;
		}
		if (list_1 != null && list_1.Count > 0)
		{
			foreach (double item5 in list_1)
			{
				double x2 = 0.0 - double_16 / 2.0;
				double x3 = double_16 / 2.0;
				m9QnsJwtGrV(model3DGroup, new Point3D(x2, (0.0 - double_13) / 2.0, item5), double_31, double_13 + qYCnHH71RSe, 0.0, vector3D, vector3D2, vector3D3, color_6, meshGeometry3D);
				m9QnsJwtGrV(model3DGroup, new Point3D(x3, (0.0 - double_13) / 2.0, item5), double_31, double_13 + qYCnHH71RSe, 0.0, vector3D, vector3D2, vector3D3, color_6, meshGeometry3D);
			}
		}
		BLBnHTb8lKi.Clear();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
		{
			Point3D point3D_7 = new Point3D(double_12 / 2.0, 0.0, num3 + num2 / 2.0);
			Point3D point3D = new Point3D((0.0 - double_12) / 2.0, 0.0, num3 + num2 / 2.0);
			uSIns6e0oIU(meshGeometry3D2, BLBnHTb8lKi, point3D, point3D_7, vector3D3, 65.0, $"B = {Math.Round(double_12)}");
			if (!(double_16 <= 10.0))
			{
				uSIns6e0oIU(point3D_0: new Point3D((0.0 - double_16) / 2.0, 0.0, num3 - num2 / 2.0), point3D_1: new Point3D(double_16 / 2.0, 0.0, num3 - num2 / 2.0), meshGeometry3D_0: meshGeometry3D2, list_1: BLBnHTb8lKi, vector3D_0: -vector3D3, double_12: 55.0, string_0: $"g = {double_16}");
			}
			if (list_1 != null && list_1.Count > 1)
			{
				List<double> list6 = (from result2 in list_1.Distinct()
					orderby result2 descending
					select result2).ToList();
				for (int num14 = 0; num14 < list6.Count - 1; num14++)
				{
					double num15 = list6[num14];
					double num16 = list6[num14 + 1];
					double num17 = Math.Abs(num15 - num16);
					if (!(num17 <= 1.0))
					{
						uSIns6e0oIU(point3D_1: new Point3D((0.0 - double_12) / 2.0, 0.0, num15), point3D_0: new Point3D((0.0 - double_12) / 2.0, 0.0, num16), meshGeometry3D_0: meshGeometry3D2, list_1: BLBnHTb8lKi, vector3D_0: -vector3D, double_12: 55.0, string_0: $"{Math.Round(num17)}");
					}
				}
			}
			uSIns6e0oIU(point3D_0: new Point3D((0.0 - double_12) / 2.0, 0.0, num3 - num2 / 2.0), meshGeometry3D_0: meshGeometry3D2, list_1: BLBnHTb8lKi, point3D_1: point3D, vector3D_0: -vector3D, double_12: 120.0, string_0: $"L = {Math.Round(num2)}");
			uSIns6e0oIU(point3D_1: new Point3D(double_12 / 2.0, 0.0, num3 + num2 / 2.0), point3D_0: new Point3D(double_12 / 2.0, 0.0 - double_13, num3 + num2 / 2.0), meshGeometry3D_0: meshGeometry3D2, list_1: BLBnHTb8lKi, vector3D_0: vector3D, double_12: 50.0, string_0: $"t = {double_13}");
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			EmissiveMaterial material = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(56, 189, 248)));
			GeometryModel3D value = new GeometryModel3D(meshGeometry3D2, material);
			model3DGroup.Children.Add(value);
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			EmissiveMaterial material2 = new EmissiveMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)));
			GeometryModel3D value2 = new GeometryModel3D(meshGeometry3D, material2);
			model3DGroup.Children.Add(value2);
		}
		NJEnHZ54Yr5.Content = model3DGroup;
		HxQnsRFBBBk();
	}

	private void HxQnsRFBBBk()
	{
		if (ncsnH3qPJeG != null)
		{
			double num = ku8nHlteVA8 * Math.PI / 180.0;
			double num2 = txnnHMs2ywX * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D(num3 * Math.Sin(num), (0.0 - num3) * Math.Cos(num), Math.Sin(num2));
			if (!(vector3D.Length >= 1E-06))
			{
				vector3D = new Vector3D(1.0, -1.0, 1.0);
			}
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) <= 0.99) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(0.0, 1.0, 0.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			double num4 = vSGnH9Pkqco;
			Point3D point3D = new Point3D(0.0, 0.0, 0.0) + vector3D2 * (0.0 - hYrnHxc2jJg) + vector * (0.0 - LSCnHmE1Crx);
			Point3D point3D2 = point3D + vector3D * num4;
			((ProjectionCamera)ncsnH3qPJeG).Position = point3D2;
			((ProjectionCamera)ncsnH3qPJeG).LookDirection = point3D - point3D2;
			((ProjectionCamera)ncsnH3qPJeG).UpDirection = vector;
			((OrthographicCamera)ncsnH3qPJeG).Width = num4;
			bHonsr3ujLZ();
		}
	}

	private static void m9QnsJwtGrV(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		double double_15 = double_12 / 2.0;
		double double_16 = double_12 * 0.92;
		double num = double_12 * 0.65;
		double num2 = double_12 * 0.8;
		double num3 = 3.5;
		double double_17 = double_12 * 1.05;
		double num4 = 0.0 - double_13 / 2.0;
		double num5 = double_13 / 2.0;
		aw7nsv6STer(model3DGroup_0, point3D_0, double_16, num4 - num, num4, vector3D_0, vector3D_1, vector3D_2, color_0, lineMesh);
		System.Windows.Media.Color color_1 = System.Windows.Media.Color.FromRgb(148, 163, 184);
		Q9gnsBH900q(model3DGroup_0, point3D_0, double_17, num5, num5 + num3, 12, vector3D_0, vector3D_1, vector3D_2, color_1);
		aw7nsv6STer(model3DGroup_0, point3D_0, double_16, num5 + num3, num5 + num3 + num2, vector3D_0, vector3D_1, vector3D_2, color_0, lineMesh);
		double double_18 = num5 + num3 + num2 + 6.0;
		Q9gnsBH900q(model3DGroup_0, point3D_0, double_15, num4, double_18, 12, vector3D_0, vector3D_1, vector3D_2, color_0);
	}

	private static void R4ZnsDcgQGb(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_12 / 2.0;
		double num2 = double_13 / 2.0;
		double num3 = double_14 / 2.0;
		Point3D[] array = new Point3D[8]
		{
			new Point3D(0.0 - num, 0.0 - num2, 0.0 - num3),
			new Point3D(num, 0.0 - num2, 0.0 - num3),
			new Point3D(num, num2, 0.0 - num3),
			new Point3D(0.0 - num, num2, 0.0 - num3),
			new Point3D(0.0 - num, 0.0 - num2, num3),
			new Point3D(num, 0.0 - num2, num3),
			new Point3D(num, num2, num3),
			new Point3D(0.0 - num, num2, num3)
		};
		Point3D[] array2 = new Point3D[8];
		for (int i = 0; i < 8; i++)
		{
			array2[i] = UsfnshxUPPR(array[i], point3D_0, vector3D_0, vector3D_1, vector3D_2);
			meshGeometry3D.Positions.Add(array2[i]);
		}
		int[][] array3 = new int[6][]
		{
			new int[4] { 0, 1, 2, 3 },
			new int[4] { 4, 7, 6, 5 },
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
				UFZnsGX2LVO(lineMesh, array2[array5[0]], array2[array5[1]], 1.6);
			}
		}
	}

	private static void u0Qnsb3Gu2y(Model3DGroup model3DGroup_0, List<Point> list_1, double double_12, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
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
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null)
		{
			for (int n = 0; n < count; n++)
			{
				int num3 = (n + 1) % count;
				UFZnsGX2LVO(lineMesh, array[n], array[num3], 1.6);
				UFZnsGX2LVO(lineMesh, array[count + n], array[count + num3], 1.6);
				UFZnsGX2LVO(lineMesh, array[n], array[count + n], 1.6);
			}
		}
	}

	private static void aw7nsv6STer(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			double x = double_12 * Math.Cos(num);
			double z = double_12 * Math.Sin(num);
			array[i] = UsfnshxUPPR(new Point3D(x, double_13, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
			array2[i] = UsfnshxUPPR(new Point3D(x, double_14, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
		}
		Point3D[] array3 = array;
		foreach (Point3D value in array3)
		{
			meshGeometry3D.Positions.Add(value);
		}
		array3 = array2;
		foreach (Point3D value2 in array3)
		{
			meshGeometry3D.Positions.Add(value2);
		}
		for (int k = 1; k < 5; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
		}
		for (int l = 1; l < 5; l++)
		{
			meshGeometry3D.TriangleIndices.Add(6);
			meshGeometry3D.TriangleIndices.Add(6 + l);
			meshGeometry3D.TriangleIndices.Add(6 + l + 1);
		}
		for (int m = 0; m < 6; m++)
		{
			int num2 = (m + 1) % 6;
			int value3 = m;
			int value4 = num2;
			int value5 = m + 6;
			int value6 = num2 + 6;
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value4);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value5);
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
			for (int n = 0; n < 6; n++)
			{
				int num3 = (n + 1) % 6;
				UFZnsGX2LVO(lineMesh, array[n], array[num3], 1.2);
				UFZnsGX2LVO(lineMesh, array2[n], array2[num3], 1.2);
				UFZnsGX2LVO(lineMesh, array[n], array2[n], 1.2);
			}
		}
	}

	private static void Q9gnsBH900q(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_12, double double_13, double double_14, int int_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[int_0];
		Point3D[] array2 = new Point3D[int_0];
		for (int i = 0; i < int_0; i++)
		{
			double num = (double)i * 2.0 * Math.PI / (double)int_0;
			double x = double_12 * Math.Cos(num);
			double z = double_12 * Math.Sin(num);
			array[i] = UsfnshxUPPR(new Point3D(x, double_13, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
			array2[i] = UsfnshxUPPR(new Point3D(x, double_14, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
		}
		Point3D[] array3 = array;
		foreach (Point3D value in array3)
		{
			meshGeometry3D.Positions.Add(value);
		}
		array3 = array2;
		foreach (Point3D value2 in array3)
		{
			meshGeometry3D.Positions.Add(value2);
		}
		for (int k = 1; k < int_0 - 1; k++)
		{
			meshGeometry3D.TriangleIndices.Add(0);
			meshGeometry3D.TriangleIndices.Add(k + 1);
			meshGeometry3D.TriangleIndices.Add(k);
		}
		for (int l = 1; l < int_0 - 1; l++)
		{
			meshGeometry3D.TriangleIndices.Add(int_0);
			meshGeometry3D.TriangleIndices.Add(int_0 + l);
			meshGeometry3D.TriangleIndices.Add(int_0 + l + 1);
		}
		for (int m = 0; m < int_0; m++)
		{
			int num2 = (m + 1) % int_0;
			int value3 = m;
			int value4 = num2;
			int value5 = m + int_0;
			int value6 = num2 + int_0;
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value4);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value3);
			meshGeometry3D.TriangleIndices.Add(value6);
			meshGeometry3D.TriangleIndices.Add(value5);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
	}

	private static void UFZnsGX2LVO(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_12)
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

	private static Point3D UsfnshxUPPR(Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2)
	{
		return point3D_1 + vector3D_0 * point3D_0.X + vector3D_1 * point3D_0.Y + vector3D_2 * point3D_0.Z;
	}

	private void XO4nswWbBlP(Canvas canvas_0, bool bool_5, bool bool_6)
	{
		StackPanel abpTFU93isr = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = abpTFU93isr,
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
			abpTFU93isr.Children.Add(stackPanel);
		};
		string text = ((LuinstrYjuu != null) ? $"{((Element)LuinstrYjuu).Name} (ID: {((Element)LuinstrYjuu).Id})" : "Column");
		string arg = $"H={Math.Round(FrEnHngpCoH)} × B={Math.Round(XvPnHsZmFbi)} (tf={qYCnHH71RSe}, tw={LZynHU5lKT8})";
		action("Cột đỡ: " + text, arg, System.Windows.Media.Color.FromRgb(220, 38, 38));
		string text2 = ((lyVnszs5vqM == null) ? "Beam" : $"{((Element)lyVnszs5vqM).Name} (ID: {((Element)lyVnszs5vqM).Id})");
		string arg2 = $"H={Math.Round(ySqnHLEQKbZ)} × B={Math.Round(LhlnHCBN4Wo)} (tf={oSCnHiYZWCx}, tw={GJDnHe8bHMk})";
		action("Dầm thép: " + text2, arg2, System.Windows.Media.Color.FromRgb(37, 99, 235));
		action("Bản mã đầu dầm", "", System.Windows.Media.Color.FromRgb(30, 41, 59));
		if (bool_5)
		{
			action("Sườn đầu dầm", "", System.Windows.Media.Color.FromRgb(5, 150, 105));
		}
		if (bool_6)
		{
			action("Sườn bụng", "", System.Windows.Media.Color.FromRgb(124, 58, 237));
		}
		action("Bu lông liên kết", "", System.Windows.Media.Color.FromRgb(217, 119, 6));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	public static System.Windows.Point? lK1nsQJmVPS(Point3D point3D_0, object object_4, double double_12, double double_13)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_4 == null || double_12 <= 0.0 || !(double_13 > 0.0))
		{
			return null;
		}
		Vector3D lookDirection = ((ProjectionCamera)object_4).LookDirection;
		if (lookDirection.Length >= 1E-06)
		{
			lookDirection.Normalize();
			Vector3D vector = ((ProjectionCamera)object_4).UpDirection;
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
				Vector3D vector2 = point3D_0 - ((ProjectionCamera)object_4).Position;
				double num = Vector3D.DotProduct(vector2, vector3D);
				double num2 = Vector3D.DotProduct(vector2, vector);
				double num3 = ((OrthographicCamera)object_4).Width;
				if (!(num3 > 0.0))
				{
					num3 = 1000.0;
				}
				double num4 = num3 * (double_13 / double_12);
				double num5 = (num / num3 + 0.5) * double_12;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_13;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private static void uSIns6e0oIU(MeshGeometry3D meshGeometry3D_0, List<ConnectionPreviewDimension> list_1, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_12, string string_0)
	{
		if (vector3D_0.Length <= 0.0001)
		{
			vector3D_0 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_0.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_0 * double_12;
		Point3D point3D2 = point3D_1 + vector3D_0 * double_12;
		UFZnsGX2LVO(meshGeometry3D_0, point3D, point3D2, 1.2);
		UFZnsGX2LVO(meshGeometry3D_0, point3D_0, point3D + vector3D_0 * 12.0, 0.6);
		UFZnsGX2LVO(meshGeometry3D_0, point3D_1, point3D2 + vector3D_0 * 12.0, 0.6);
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
		UFZnsGX2LVO(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0, 1.5);
		UFZnsGX2LVO(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0, 1.5);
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

	private void bHonsr3ujLZ()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || ncsnH3qPJeG == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		bool bool_ = ((System.Windows.Controls.Primitives.ToggleButton)HasStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		bool bool_2 = ((System.Windows.Controls.Primitives.ToggleButton)HasBeamWebStiffenerCheckBox)?.IsChecked.GetValueOrDefault() ?? false;
		XO4nswWbBlP((Canvas)PreviewCanvas, bool_, bool_2);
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
		foreach (ConnectionPreviewDimension item in BLBnHTb8lKi)
		{
			System.Windows.Point? val = lK1nsQJmVPS(item.Point3D, ncsnH3qPJeG, num, num2);
			System.Windows.Point? val2 = lK1nsQJmVPS(item.P1, ncsnH3qPJeG, num, num2);
			System.Windows.Point? val3 = lK1nsQJmVPS(item.P2, ncsnH3qPJeG, num, num2);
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

	private void bRYnsXYXq5e(object sender, RoutedEventArgs e)
	{
		vvwnsZy66YR();
	}

	private void TLnns0Jptri(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (LLinHcte3I7)
		{
			if (TransparencyText != null)
			{
				TransparencyText.Text = $"Trong suốt: {Math.Round(((RangeBase)TransparencySlider).Value)}%";
			}
			vvwnsZy66YR();
		}
	}

	private void klZns2u0CkW(object sender, RoutedEventArgs e)
	{
		ku8nHlteVA8 = 45.0;
		txnnHMs2ywX = 30.0;
		hYrnHxc2jJg = 0.0;
		LSCnHmE1Crx = 0.0;
		HxQnsRFBBBk();
	}

	private void YmRnsf7GgoJ(object sender, RoutedEventArgs e)
	{
		ku8nHlteVA8 = 0.0;
		txnnHMs2ywX = 0.0;
		hYrnHxc2jJg = 0.0;
		LSCnHmE1Crx = 0.0;
		HxQnsRFBBBk();
	}

	private void HW8nsIpt7OE(object sender, RoutedEventArgs e)
	{
		ku8nHlteVA8 = 90.0;
		txnnHMs2ywX = 0.0;
		hYrnHxc2jJg = 0.0;
		LSCnHmE1Crx = 0.0;
		HxQnsRFBBBk();
	}

	private void PAunsyOhQpP(object sender, RoutedEventArgs e)
	{
		ku8nHlteVA8 = 0.0;
		txnnHMs2ywX = 89.9;
		hYrnHxc2jJg = 0.0;
		LSCnHmE1Crx = 0.0;
		HxQnsRFBBBk();
	}

	private void uMqnsSwBfMk(object sender, RoutedEventArgs e)
	{
		ku8nHlteVA8 = 45.0;
		txnnHMs2ywX = 30.0;
		vSGnH9Pkqco = 1000.0;
		hYrnHxc2jJg = 0.0;
		LSCnHmE1Crx = 0.0;
		HxQnsRFBBBk();
	}

	private List<double> hOUnsWrB4eU(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[3] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!text.Contains("*"))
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

	private List<double> zhins8D83K8(string string_0)
	{
		List<double> list = hOUnsWrB4eU(string_0);
		if (list.Count != 0)
		{
			double num = list.Sum();
			List<double> list2 = new List<double>();
			double num2 = (0.0 - num) / 2.0;
			list2.Add(num2);
			{
				foreach (double item in list)
				{
					num2 += item;
					list2.Add(num2);
				}
				return list2;
			}
		}
		return new List<double> { 0.0 };
	}

	private void g1nns5h9YX0(object sender, SelectionChangedEventArgs e)
	{
		if (EndPlatePanel != null && BoltPanel != null && StiffenerPanel != null && ColumnStiffenerPanel != null && WeldPanel != null)
		{
			((UIElement)EndPlatePanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)ColumnStiffenerPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Collapsed;
			switch (((Selector)TabMenuListBox).SelectedIndex)
			{
			case 3:
				((UIElement)ColumnStiffenerPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 4:
				((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 2:
				((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 1:
				((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 0:
				((UIElement)EndPlatePanel).Visibility = System.Windows.Visibility.Visible;
				break;
			}
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (LLinHcte3I7)
		{
			vvwnsZy66YR();
		}
	}

	private void WRCnsu7r39H(object sender, SelectionChangedEventArgs e)
	{
		if (LLinHcte3I7)
		{
			vvwnsZy66YR();
		}
	}

	private void Mwyns185SZj(object sender, RoutedEventArgs e)
	{
		if (LLinHcte3I7)
		{
			if (StiffenerGrid != null && HasStiffenerCheckBox != null)
			{
				((UIElement)StiffenerGrid).Visibility = ((((System.Windows.Controls.Primitives.ToggleButton)HasStiffenerCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (BeamWebStiffenerGrid != null && HasBeamWebStiffenerCheckBox != null)
			{
				((UIElement)BeamWebStiffenerGrid).Visibility = ((((System.Windows.Controls.Primitives.ToggleButton)HasBeamWebStiffenerCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			if (ColumnStiffenerGrid != null && HasContinuityPlatesCheckBox != null)
			{
				((UIElement)ColumnStiffenerGrid).Visibility = ((((System.Windows.Controls.Primitives.ToggleButton)HasContinuityPlatesCheckBox).IsChecked != true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			}
			vvwnsZy66YR();
		}
	}

	private void tBGns7HBjSG(object sender, SizeChangedEventArgs e)
	{
		vvwnsZy66YR();
	}

	private void yOSnsOmsEW2(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			vSGnH9Pkqco = Math.Min(6000.0, vSGnH9Pkqco * 1.1);
		}
		else
		{
			vSGnH9Pkqco = Math.Max(150.0, vSGnH9Pkqco * 0.9);
		}
		HxQnsRFBBBk();
	}

	private void QQXnsq8XDyH(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		najnHNVEK27 = true;
		E2BnHjvst77 = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void ofqnsgFSd3B(object sender, MouseButtonEventArgs e)
	{
		najnHNVEK27 = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void CM3nsaGy4m2(object sender, MouseEventArgs e)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if (najnHNVEK27)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num = position.X - E2BnHjvst77.X;
			double num2 = position.Y - E2BnHjvst77.Y;
			E2BnHjvst77 = position;
			if (!Keyboard.IsKeyDown((Key)118) && !Keyboard.IsKeyDown((Key)119) && e.MiddleButton != MouseButtonState.Pressed)
			{
				ku8nHlteVA8 += num * 0.5;
				txnnHMs2ywX = Math.Max(-85.0, Math.Min(85.0, txnnHMs2ywX + num2 * 0.5));
			}
			else
			{
				hYrnHxc2jJg += num * 1.5;
				LSCnHmE1Crx += num2 * 1.5;
			}
			HxQnsRFBBBk();
		}
	}

	private void HqMnsKSGLEF(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void e3ansE9wFQw(object sender, RoutedEventArgs e)
	{
		K5pns31uWao();
	}

	private void ELPns47N4eJ(object sender, RoutedEventArgs e)
	{
		try
		{
			UIDocument activeUIDocument = iZ8nsYZVdmT.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Hide();
			FamilyInstance familyInstance = null;
			try
			{
				SelectionPromptBanner.Show("Sao Chép Mẫu", "Chon dam thep co lien ket (Structural Framing) de sao chep thong so...");
				Autodesk.Revit.DB.Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new MomentEndPlateBeamSelectionFilter(), "Chon dam thep co lien ket.");
				if (reference != null)
				{
					familyInstance = activeUIDocument.Document.GetElement(reference) as FamilyInstance;
				}
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (familyInstance != null)
			{
				List<SteelMomentEndPlateConfig> list = SteelMomentEndPlateConfigStorage.FYFTHLRLPs1(familyInstance);
				if (list == null || list.Count <= 0)
				{
					TaskDialog.Show("Thong Bao", "Dam duoc chon khong chua thong tin cau hinh lien ket nao.");
				}
				else
				{
					SteelMomentEndPlateConfig steelMomentEndPlateConfig_ = list.First();
					WSlnsM9NV7p(steelMomentEndPlateConfig_);
					vvwnsZy66YR();
					TaskDialog.Show("Thanh Cong", "Da sao chep thong so tu lien ket duoc chon!");
				}
			}
			Show();
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi khi sao chep thong so: " + ex2.Message);
			Show();
		}
	}

	private void TRgnsobgNVw(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelMomentEndPlateConfig BmwTFiKcsO4 = pZGns9E24EQ();
			if (BmwTFiKcsO4 == null)
			{
				return;
			}
			double OuvTFeSlRp6 = ySqnHLEQKbZ + BmwTFiKcsO4.ExtTop + BmwTFiKcsO4.ExtBottom;
			double FWnTFlMT15W = double.Parse(BmwTFiKcsO4.BoltDiameter.Replace("M", ""));
			List<double> bZtTFMqYCar = hOUnsWrB4eU(BmwTFiKcsO4.SpacingsYTopOutText);
			List<double> xYYTF9K14vl = hOUnsWrB4eU(BmwTFiKcsO4.SpacingsYTopInText);
			List<double> cZaTFxWTGyB = hOUnsWrB4eU(BmwTFiKcsO4.SpacingsYBottomInText);
			List<double> TvvTFmEe66L = hOUnsWrB4eU(BmwTFiKcsO4.SpacingsYBottomOutText);
			List<double> YINTFjsxaVa = (BmwTFiKcsO4.HasStiffener ? zhins8D83K8(BmwTFiKcsO4.StiffenerSpacingsX) : new List<double> { 0.0 });
			List<double> v4eTFNYjaiU = (BmwTFiKcsO4.HasBeamWebStiffener ? zhins8D83K8(BmwTFiKcsO4.BeamWebStiffenerSpacingsZ) : new List<double> { 0.0 });
			List<string> pwOTFcgM1UP = null;
			SteelMomentEndPlateConfig steelMomentEndPlateConfig = SteelMomentEndPlateConfigStorage.nGqTHU7kZRP((Element)lyVnszs5vqM, ((Element)LuinstrYjuu).Id.ToString());
			if (steelMomentEndPlateConfig != null)
			{
				pwOTFcgM1UP = steelMomentEndPlateConfig.CreatedHandles;
			}
			DDmnsdMcZm2.rqicAGdije((UIApplication app) =>
			{
				bool bool_;
				if (!(bool_ = BmwTFiKcsO4.IsBuiltUpSection))
				{
					bool flag = SteelElementProperties.GetSteelElementProperties((Element)LuinstrYjuu) != null;
					bool flag2 = SteelElementProperties.GetSteelElementProperties((Element)lyVnszs5vqM) != null;
					if (!flag || !flag2)
					{
						bool_ = true;
					}
				}
				if (!SteelMomentEndPlateService.tXQslyLZbAb(app.ActiveUIDocument.Document, (Element)LuinstrYjuu, (Element)lyVnszs5vqM, BmwTFiKcsO4.PlateThickness, BmwTFiKcsO4.PlateWidth, OuvTFeSlRp6, BmwTFiKcsO4.ExtTop, BmwTFiKcsO4.ExtBottom, BmwTFiKcsO4.BoltStandard, BmwTFiKcsO4.BoltGrade, FWnTFlMT15W, BmwTFiKcsO4.BoltGauge, bZtTFMqYCar, xYYTF9K14vl, cZaTFxWTGyB, TvvTFmEe66L, BmwTFiKcsO4.WeldThicknessFlange, BmwTFiKcsO4.WeldThicknessWeb, BmwTFiKcsO4.HasStiffener, BmwTFiKcsO4.StiffenerThickness, BmwTFiKcsO4.StiffenerLength, BmwTFiKcsO4.StiffenerHeight, YINTFjsxaVa, BmwTFiKcsO4.HasContinuityPlates, BmwTFiKcsO4.ContinuityThickness, BmwTFiKcsO4.ContinuityChamfer, BmwTFiKcsO4.HasBeamWebStiffener, BmwTFiKcsO4.BeamWebStiffenerThk, BmwTFiKcsO4.BeamWebStiffenerChamfer, BmwTFiKcsO4.BeamWebStiffenerOuterChamferX, BmwTFiKcsO4.BeamWebStiffenerOuterChamferY, BmwTFiKcsO4.BeamWebStiffenerLength, BmwTFiKcsO4.BeamWebStiffenerWidth, v4eTFNYjaiU, BmwTFiKcsO4.IsInverted, pwOTFcgM1UP, out var list_, bool_))
				{
					string text = SteelMomentEndPlateService.LastErrorMessage;
					if (string.IsNullOrEmpty(text))
					{
						text = "Loi he thong hoac loi Advance Steel khong xac dinh.";
					}
					TaskDialog.Show("Loi", "Loi khi dung hinh lien ket:\n\n" + text + "\n\nVui long kiem tra file log de biet chi tiet.");
				}
				else
				{
					BmwTFiKcsO4.CreatedHandles = list_;
					BmwTFiKcsO4.ColumnId = ((Element)LuinstrYjuu).Id.ToString();
					BmwTFiKcsO4.BeamId = ((Element)lyVnszs5vqM).Id.ToString();
					SteelMomentEndPlateConfigStorage.loaTHHSgktn((Element)lyVnszs5vqM, BmwTFiKcsO4);
					SteelMomentEndPlateConfigStorage.rZ3THiMOteK(BmwTFiKcsO4);
					TaskDialog.Show("Thanh Cong", "Da tao mo hinh lien ket mat bich chiu mo-men thanh cong!");
					Close();
				}
			});
			rfZnspl5UPJ.Raise();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Co loi xay ra: " + ex.Message);
		}
	}

	private void qiUnskVhPLh(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelMomentEndPlateConfig x4mTFJOOcxb = pZGns9E24EQ();
			if (x4mTFJOOcxb == null)
			{
				return;
			}
			UIDocument activeUIDocument = iZ8nsYZVdmT.ActiveUIDocument;
			if (activeUIDocument == null)
			{
				return;
			}
			Hide();
			IList<Autodesk.Revit.DB.Reference> list = null;
			try
			{
				SelectionPromptBanner.Show("Dung Hang Loat", "Quet chon danh sach cot va dam thep tren man hinh...");
				list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new MomentEndPlateMemberSelectionFilter(), "Quet chon danh sach cot va dam thep.");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (list == null || list.Count == 0)
			{
				Show();
				return;
			}
			List<FamilyInstance> list2 = new List<FamilyInstance>();
			List<FamilyInstance> list3 = new List<FamilyInstance>();
			foreach (Autodesk.Revit.DB.Reference item4 in list)
			{
				Element element = activeUIDocument.Document.GetElement(item4);
				if (element is FamilyInstance item)
				{
					switch (element.Category.Id.bqynAg4Pog4())
					{
					case -2001320:
						list3.Add(item);
						break;
					case -2001330:
						list2.Add(item);
						break;
					}
				}
			}
			List<Tuple<FamilyInstance, FamilyInstance>> pblTFZgtuQD = EUansAZLiNy(list2, list3);
			if (pblTFZgtuQD.Count != 0)
			{
				double eg2TFPpRUyR = x4mTFJOOcxb.ExtTop;
				double SvaTFRCKbSU = x4mTFJOOcxb.ExtBottom;
				string jq6TFDiZf6C = x4mTFJOOcxb.BoltStandard;
				string wtETFbXoU6d = x4mTFJOOcxb.BoltGrade;
				string vJ1TFg1G30X = x4mTFJOOcxb.BoltDiameter;
				double jqcTFviX0hv = double.Parse(vJ1TFg1G30X.Replace("M", ""));
				double QcjTFBEabhR = x4mTFJOOcxb.BoltGauge;
				List<double> kV8TFGskBPF = hOUnsWrB4eU(x4mTFJOOcxb.SpacingsYTopOutText);
				List<double> de4TFhVgWhL = hOUnsWrB4eU(x4mTFJOOcxb.SpacingsYTopInText);
				List<double> weNTFwFgLwF = hOUnsWrB4eU(x4mTFJOOcxb.SpacingsYBottomInText);
				List<double> l0QTFQLvcmb = hOUnsWrB4eU(x4mTFJOOcxb.SpacingsYBottomOutText);
				bool UoJTF6b7M9i = x4mTFJOOcxb.HasStiffener;
				double vrZTFrqxiHc = x4mTFJOOcxb.StiffenerThickness;
				double Hf1TFX5dA0m = x4mTFJOOcxb.StiffenerLength;
				double qjOTF0nD2xh = x4mTFJOOcxb.StiffenerHeight;
				List<double> F6pTF2H9UKS = ((!UoJTF6b7M9i) ? new List<double> { 0.0 } : zhins8D83K8(x4mTFJOOcxb.StiffenerSpacingsX));
				bool bP2TFfbY1N5 = x4mTFJOOcxb.HasContinuityPlates;
				double J18TFIJwf8B = x4mTFJOOcxb.ContinuityThickness;
				double fuxTFyqdQgd = x4mTFJOOcxb.ContinuityChamfer;
				bool Ts2TFSKNGPJ = x4mTFJOOcxb.HasBeamWebStiffener;
				double QTBTFWkVDWs = x4mTFJOOcxb.BeamWebStiffenerThk;
				double LgDTF86JxSC = x4mTFJOOcxb.BeamWebStiffenerChamfer;
				double GdmTF5URX1K = x4mTFJOOcxb.BeamWebStiffenerOuterChamferX;
				double TxKTFuAbHlK = x4mTFJOOcxb.BeamWebStiffenerOuterChamferY;
				double O2tTF1bY83a = x4mTFJOOcxb.BeamWebStiffenerLength;
				double oOITF7Ki05Y = x4mTFJOOcxb.BeamWebStiffenerWidth;
				List<double> yByTFOkpSoW = ((!Ts2TFSKNGPJ) ? new List<double> { 0.0 } : zhins8D83K8(x4mTFJOOcxb.BeamWebStiffenerSpacingsZ));
				bool VwKTFqiZDfV = x4mTFJOOcxb.IsInverted;
				DDmnsdMcZm2.rqicAGdije((UIApplication app) =>
				{
					Document document = app.ActiveUIDocument.Document;
					int num = 0;
					int num2 = 0;
					List<string> list4 = new List<string>();
					foreach (Tuple<FamilyInstance, FamilyInstance> item5 in pblTFZgtuQD)
					{
						FamilyInstance item2 = item5.Item1;
						FamilyInstance item3 = item5.Item2;
						try
						{
							double num3 = 300.0;
							FamilySymbol symbol = item3.Symbol;
							if (symbol != null)
							{
								num3 = XIUnsTJtX14(symbol, new string[6] { "h", "Height", "BeamHeight", "BeamH", "Depth", "d" }) ?? 300.0;
							}
							double double_ = num3 + eg2TFPpRUyR + SvaTFRCKbSU;
							List<string> list_ = null;
							SteelMomentEndPlateConfig steelMomentEndPlateConfig = SteelMomentEndPlateConfigStorage.nGqTHU7kZRP(item3, item2.Id.ToString());
							if (steelMomentEndPlateConfig != null)
							{
								list_ = steelMomentEndPlateConfig.CreatedHandles;
							}
							bool flag;
							if (!(flag = x4mTFJOOcxb.IsBuiltUpSection))
							{
								bool flag2 = SteelElementProperties.GetSteelElementProperties(item2) != null;
								bool flag3 = SteelElementProperties.GetSteelElementProperties(item3) != null;
								if (!flag2 || !flag3)
								{
									flag = true;
								}
							}
							if (!SteelMomentEndPlateService.tXQslyLZbAb(document, item2, item3, x4mTFJOOcxb.PlateThickness, x4mTFJOOcxb.PlateWidth, double_, eg2TFPpRUyR, SvaTFRCKbSU, jq6TFDiZf6C, wtETFbXoU6d, jqcTFviX0hv, QcjTFBEabhR, kV8TFGskBPF, de4TFhVgWhL, weNTFwFgLwF, l0QTFQLvcmb, x4mTFJOOcxb.WeldThicknessFlange, x4mTFJOOcxb.WeldThicknessWeb, UoJTF6b7M9i, vrZTFrqxiHc, Hf1TFX5dA0m, qjOTF0nD2xh, F6pTF2H9UKS, bP2TFfbY1N5, J18TFIJwf8B, fuxTFyqdQgd, Ts2TFSKNGPJ, QTBTFWkVDWs, LgDTF86JxSC, GdmTF5URX1K, TxKTFuAbHlK, O2tTF1bY83a, oOITF7Ki05Y, yByTFOkpSoW, VwKTFqiZDfV, list_, out var list_2, flag))
							{
								num2++;
								string value = SteelMomentEndPlateService.LastErrorMessage;
								if (string.IsNullOrEmpty(value))
								{
									value = "Loi Advance Steel khong xac dinh.";
								}
								list4.Add($"Nut giao giua Cot {item2.Id} va Dam {item3.Id}: {value}");
							}
							else
							{
								SteelMomentEndPlateConfig steelMomentEndPlateConfig_ = new SteelMomentEndPlateConfig
								{
									ColumnId = item2.Id.ToString(),
									BeamId = item3.Id.ToString(),
									CreatedHandles = list_2,
									IsBuiltUpSection = flag,
									PlateThickness = x4mTFJOOcxb.PlateThickness,
									PlateWidth = x4mTFJOOcxb.PlateWidth,
									ExtTop = eg2TFPpRUyR,
									ExtBottom = SvaTFRCKbSU,
									BoltStandard = jq6TFDiZf6C,
									BoltGrade = wtETFbXoU6d,
									BoltDiameter = vJ1TFg1G30X,
									BoltGauge = QcjTFBEabhR,
									SpacingsYTopOutText = x4mTFJOOcxb.SpacingsYTopOutText,
									SpacingsYTopInText = x4mTFJOOcxb.SpacingsYTopInText,
									SpacingsYBottomInText = x4mTFJOOcxb.SpacingsYBottomInText,
									SpacingsYBottomOutText = x4mTFJOOcxb.SpacingsYBottomOutText,
									WeldThicknessFlange = x4mTFJOOcxb.WeldThicknessFlange,
									WeldThicknessWeb = x4mTFJOOcxb.WeldThicknessWeb,
									HasStiffener = UoJTF6b7M9i,
									StiffenerThickness = vrZTFrqxiHc,
									StiffenerLength = Hf1TFX5dA0m,
									StiffenerHeight = qjOTF0nD2xh,
									StiffenerSpacingsX = x4mTFJOOcxb.StiffenerSpacingsX,
									HasContinuityPlates = bP2TFfbY1N5,
									ContinuityThickness = J18TFIJwf8B,
									ContinuityChamfer = fuxTFyqdQgd,
									HasBeamWebStiffener = Ts2TFSKNGPJ,
									BeamWebStiffenerThk = QTBTFWkVDWs,
									BeamWebStiffenerChamfer = LgDTF86JxSC,
									BeamWebStiffenerOuterChamferX = GdmTF5URX1K,
									BeamWebStiffenerOuterChamferY = TxKTFuAbHlK,
									BeamWebStiffenerLength = O2tTF1bY83a,
									BeamWebStiffenerWidth = oOITF7Ki05Y,
									BeamWebStiffenerSpacingsZ = x4mTFJOOcxb.BeamWebStiffenerSpacingsZ,
									IsInverted = VwKTFqiZDfV
								};
								SteelMomentEndPlateConfigStorage.loaTHHSgktn(item3, steelMomentEndPlateConfig_);
								num++;
							}
						}
						catch (Exception ex3)
						{
							num2++;
							list4.Add($"Nut giao giua Cot {item2.Id} va Dam {item3.Id}: {ex3.Message}");
						}
					}
					string text = $"Da hoan tat dung hang loat:\n- Thanh cong: {num} lien ket.\n- That bai: {num2} lien ket.";
					if (list4.Count > 0)
					{
						text = text + "\n\nChi tiet loi:\n" + string.Join("\n", list4.Take(5));
						if (list4.Count > 5)
						{
							text += $"\n... va {list4.Count - 5} loi khac.";
						}
					}
					TaskDialog.Show("Ket Qua Dung Hang Loat", text);
					Close();
				});
				rfZnspl5UPJ.Raise();
			}
			else
			{
				TaskDialog.Show("Thong Bao", "Khong tim thay nut giao cot-dam thep nao phu hop trong danh sach da chon (khoang cach 2D < 2.5 feet).");
				Show();
			}
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Loi", "Co loi xay ra trong qua trinh dung hang loat: " + ex2.Message);
			Show();
		}
	}

	private List<Tuple<FamilyInstance, FamilyInstance>> EUansAZLiNy(List<FamilyInstance> list_1, List<FamilyInstance> list_2)
	{
		List<Tuple<FamilyInstance, FamilyInstance>> list = new List<Tuple<FamilyInstance, FamilyInstance>>();
		foreach (FamilyInstance item in list_2)
		{
			if (!(item.Location is LocationCurve locationCurve))
			{
				continue;
			}
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			XYZ xYZ = new XYZ(endPoint.X, endPoint.Y, 0.0);
			XYZ xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
			FamilyInstance familyInstance = null;
			double num = 2.5;
			FamilyInstance familyInstance2 = null;
			double num2 = 2.5;
			foreach (FamilyInstance item2 in list_1)
			{
				XYZ xYZ3 = faFnsFASuFJ(item2);
				XYZ source = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
				double num3 = xYZ.DistanceTo(source);
				double num4 = xYZ2.DistanceTo(source);
				if (!(num3 >= num))
				{
					num = num3;
					familyInstance = item2;
				}
				if (num4 < num2)
				{
					num2 = num4;
					familyInstance2 = item2;
				}
			}
			if (familyInstance != null)
			{
				list.Add(Tuple.Create(familyInstance, item));
			}
			if (familyInstance2 != null && familyInstance2 != familyInstance)
			{
				list.Add(Tuple.Create(familyInstance2, item));
			}
		}
		return list;
	}

	private XYZ faFnsFASuFJ(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0.Location is LocationPoint locationPoint)
		{
			return locationPoint.Point;
		}
		if (!(familyInstance_0.Location is LocationCurve locationCurve))
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return XYZ.Zero;
			}
			return (boundingBoxXYZ.Max + boundingBoxXYZ.Min) / 2.0;
		}
		return (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0;
	}


	internal static bool iHdKUohaVxYTYKXhw5s9()
	{
		return KPBTayhgzVNuuFC91WJS == null;
	}
}
