using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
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
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

public partial class SteelCoverPlateSpliceWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera aIhpEMTErl;
	private readonly UIApplication PIGpv38mnC;

	private readonly SteelCoverPlateSpliceHandler gTKpB64yR6;

	private readonly ExternalEvent BukpG2RMbJ;

	private object nnvphCkgv1;

	private object KhhpweSjcG;

	private double N7YpQcJKkr = 300.0;

	private double CUIp6al9Dp = 150.0;

	private double fiuprapgYu = 9.0;

	private double SkZpXmJJZ7 = 6.5;

	private double TYEp0BI6gY = 300.0;

	private double Nkdp2kkL15 = 150.0;

	private double F2wpf1OSp4 = 9.0;

	private double il8pIMcjhd = 6.5;

	private double uqOpyD2R8C = 45.0;

	private double LCBpS6VXeN = 30.0;

	private double tn3pWN2pRU = 1.0;

	private double uYxp857HMX;

	private double Qksp5alVkG;

	private Point yOJpuwK1ib;

	private bool XBmp1mZYFM;

	private bool Catp7kQp1B;

	private readonly List<ConnectionPreviewDimension> ED9pOgtXHL = new List<ConnectionPreviewDimension>();

	private bool oFYpqIYNMN;

	private bool XYJpgDNWEN;

	private List<Solid> e7ZpaRKoHT = new List<Solid>();

	private List<Solid> Ya1pKCLPWU = new List<Solid>();

	private bool MVupkI9Y8t;

	internal static object LgqRpmhghkLvPLuPIqdB;

	public SteelCoverPlateSpliceWindow(UIApplication uiapplication_1, SteelCoverPlateSpliceHandler steelCoverPlateSpliceHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		InitializeComponent();
		PIGpv38mnC = uiapplication_1;
		gTKpB64yR6 = steelCoverPlateSpliceHandler_1;
		BukpG2RMbJ = externalEvent_1;
		nnvphCkgv1 = familyInstance_0;
		KhhpweSjcG = familyInstance_1;
		o77dr5uWuP();
		LoadPresets();
		SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = SteelCoverPlateSpliceStorage.OIwTH6qepQ4();
		if (steelCoverPlateSpliceConfig == null)
		{
			SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig_ = new SteelCoverPlateSpliceConfig();
			PJ9dSB89Ed(steelCoverPlateSpliceConfig_);
		}
		else
		{
			PJ9dSB89Ed(steelCoverPlateSpliceConfig);
		}
		oFYpqIYNMN = true;
		vGDd7BYRBn();
		ssedYDr1e7();
	}

	private void o77dr5uWuP()
	{
		try
		{
			if (nnvphCkgv1 == null || KhhpweSjcG == null)
			{
				return;
			}
			e7ZpaRKoHT = SteelCoverPlateSpliceService.fissMDrp7SO((Element)nnvphCkgv1);
			Ya1pKCLPWU = SteelCoverPlateSpliceService.fissMDrp7SO((Element)KhhpweSjcG);
			string value = ((Element)nnvphCkgv1).Name;
			if (((FamilyInstance)nnvphCkgv1).Symbol != null && ((FamilyInstance)nnvphCkgv1).Symbol.Family != null)
			{
				value = ((FamilyInstance)nnvphCkgv1).Symbol.Family.Name + " - " + ((FamilyInstance)nnvphCkgv1).Symbol.Name;
			}
			string value2 = ((Element)KhhpweSjcG).Name;
			if (((FamilyInstance)KhhpweSjcG).Symbol != null && ((FamilyInstance)KhhpweSjcG).Symbol.Family != null)
			{
				value2 = ((FamilyInstance)KhhpweSjcG).Symbol.Family.Name + " - " + ((FamilyInstance)KhhpweSjcG).Symbol.Name;
			}
			if (Member1NameTextBlock != null)
			{
				Member1NameTextBlock.Text = $"Cấu kiện 1: {value} (ID: {((Element)nnvphCkgv1).Id.bqynAg4Pog4()})";
			}
			if (Member2NameTextBlock != null)
			{
				Member2NameTextBlock.Text = $"Cấu kiện 2: {value2} (ID: {((Element)KhhpweSjcG).Id.bqynAg4Pog4()})";
			}
			if (SteelCoverPlateSpliceService.rNPsMvLXyLN((Element)nnvphCkgv1, e7ZpaRKoHT, out var xyz_, out var xyz_2, out var _, out var _) & SteelCoverPlateSpliceService.rNPsMvLXyLN((Element)KhhpweSjcG, Ya1pKCLPWU, out var xyz_4, out var xyz_5, out var _, out var _))
			{
				XYZ source = SteelCoverPlateSpliceService.QF8sMBQgdg9(xyz_, xyz_2, xyz_4, xyz_5);
				XYZ xYZ = ((xyz_.DistanceTo(source) >= xyz_2.DistanceTo(source)) ? xyz_2 : xyz_);
				XYZ xYZ2 = (((xYZ != xyz_) ? xyz_ : xyz_2) - xYZ).Normalize();
				XYZ xYZ3 = ((xyz_4.DistanceTo(source) >= xyz_5.DistanceTo(source)) ? xyz_5 : xyz_4);
				XYZ xYZ4 = (((xYZ3 != xyz_4) ? xyz_4 : xyz_5) - xYZ3).Normalize();
				(double, double, double, double, double) tuple = SteelCoverPlateSpliceService.itEsM6qePmP(nnvphCkgv1, xYZ, xYZ2, ((FamilyInstance)nnvphCkgv1).Symbol);
				N7YpQcJKkr = tuple.Item1;
				CUIp6al9Dp = tuple.Item2;
				fiuprapgYu = tuple.Item3;
				SkZpXmJJZ7 = tuple.Item4;
				(double, double, double, double, double) tuple2 = SteelCoverPlateSpliceService.itEsM6qePmP(KhhpweSjcG, xYZ3, xYZ4, ((FamilyInstance)KhhpweSjcG).Symbol);
				TYEp0BI6gY = tuple2.Item1;
				Nkdp2kkL15 = tuple2.Item2;
				F2wpf1OSp4 = tuple2.Item3;
				il8pIMcjhd = tuple2.Item4;
				double num = 0.0 - Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ2.Z)));
				double num2 = 0.0 - Math.Asin(Math.Max(-1.0, Math.Min(1.0, xYZ4.Z)));
				double value3 = num * 180.0 / Math.PI;
				double value4 = num2 * 180.0 / Math.PI;
				double value5 = Math.Tan(num) * 100.0;
				double value6 = Math.Tan(num2) * 100.0;
				double value7 = Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ2.DotProduct(xYZ4)))) * 180.0 / Math.PI;
				if (Member1SlopeTextBlock != null)
				{
					Member1SlopeTextBlock.Text = $"Độ dốc CK 1: {value5:F1}% ({value3:F2}°)";
				}
				if (Member2SlopeTextBlock != null)
				{
					Member2SlopeTextBlock.Text = $"Độ dốc CK 2: {value6:F1}% ({value4:F2}°)";
				}
				if (JointAngleTextBlock != null)
				{
					JointAngleTextBlock.Text = $"Góc kẹp mối nối: {value7:F2}°";
				}
			}
			SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = SteelCoverPlateSpliceStorage.vBITHwyfRX0((Element)nnvphCkgv1, ((Element)KhhpweSjcG).Id.bqynAg4Pog4().ToString());
			if (steelCoverPlateSpliceConfig != null)
			{
				PJ9dSB89Ed(steelCoverPlateSpliceConfig);
				return;
			}
			double num3 = Math.Max(N7YpQcJKkr, TYEp0BI6gY);
			double num4 = Math.Max(CUIp6al9Dp, Nkdp2kkL15);
			double num5 = Math.Max(fiuprapgYu, F2wpf1OSp4);
			if (num4 > 30.0 && TopFlangeWidthTextBox != null && (string.IsNullOrEmpty(((System.Windows.Controls.TextBox)TopFlangeWidthTextBox).Text) || ((System.Windows.Controls.TextBox)TopFlangeWidthTextBox).Text == "150"))
			{
				((System.Windows.Controls.TextBox)TopFlangeWidthTextBox).Text = Math.Round(num4).ToString();
			}
			if (num3 > 50.0 && WebPlateHeightTextBox != null && (string.IsNullOrEmpty(((System.Windows.Controls.TextBox)WebPlateHeightTextBox).Text) || ((System.Windows.Controls.TextBox)WebPlateHeightTextBox).Text == "220"))
			{
				double num6 = Math.Round(num3 - 2.0 * num5 - 30.0);
				if (num6 > 50.0)
				{
					((System.Windows.Controls.TextBox)WebPlateHeightTextBox).Text = num6.ToString();
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc thong tin cau kien: ", ex);
		}
	}

	public void zEcdX7q945()
	{
		Hide();
		try
		{
			SelectionPromptBanner.Show("Nối Dầm / Cột (Bản Kẹp)", "Chon cau kien thep 1 (Framing / Column)...");
			Autodesk.Revit.DB.Reference reference = PIGpv38mnC.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Chon cau kien thep 1");
			if (reference != null)
			{
				nnvphCkgv1 = PIGpv38mnC.ActiveUIDocument.Document.GetElement(reference) as FamilyInstance;
			}
			SelectionPromptBanner.Show("Nối Dầm / Cột (Bản Kẹp)", "Chon cau kien thep 2 doi dau (Framing / Column)...");
			Autodesk.Revit.DB.Reference reference2 = PIGpv38mnC.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Chon cau kien thep 2 doi dau");
			if (reference2 != null)
			{
				KhhpweSjcG = PIGpv38mnC.ActiveUIDocument.Document.GetElement(reference2) as FamilyInstance;
			}
			o77dr5uWuP();
			ssedYDr1e7();
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Nguoi dung huy chon: " + ex.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void LoadPresets()
	{
		try
		{
			((Selector)PresetComboBox).SelectionChanged -= DUqd2krvRL;
			((ItemsControl)PresetComboBox).Items.Clear();
			string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelCoverPlateSplice");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
				cDXd0Pc4wN(text);
			}
			string[] files = Directory.GetFiles(text, "*.json");
			if (files.Length == 0)
			{
				cDXd0Pc4wN(text);
				files = Directory.GetFiles(text, "*.json");
			}
			string[] array = files;
			for (int i = 0; i < array.Length; i++)
			{
				string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(array[i]);
				if (fileNameWithoutExtension != "_last_used")
				{
					((ItemsControl)PresetComboBox).Items.Add(fileNameWithoutExtension);
				}
			}
			((Selector)PresetComboBox).SelectionChanged += DUqd2krvRL;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc Presets: ", ex);
		}
	}

	private void cDXd0Pc4wN(string string_0)
	{
		try
		{
			SteelCoverPlateSpliceConfig value = new SteelCoverPlateSpliceConfig
			{
				Clearance = 10.0,
				TopFlangePlateThickness = 12.0,
				TopFlangePlateWidth = 150.0,
				TopFlangePlateLength = 420.0,
				BottomFlangePlateThickness = 12.0,
				BottomFlangePlateWidth = 150.0,
				BottomFlangePlateLength = 420.0,
				WebPlateThickness = 10.0,
				WebPlateHeight = 220.0,
				WebPlateLength = 420.0,
				FlangeBoltColsPerSide = 2,
				FlangeBoltSpacingX = 113.0,
				FlangeBoltEdgeX = 40.0,
				FlangeBoltCenterGap = 114.0,
				FlangeBoltGauge = 75.0,
				WebBoltColsPerSide = 1,
				WebBoltSpacingX = 170.0,
				WebBoltEdgeX = 40.0,
				WebBoltCenterGap = 170.0,
				WebBoltNumRows = 4,
				WebBoltSpacingY = 46.67
			};
			File.WriteAllText(System.IO.Path.Combine(string_0, "Dầm I300 - 4 Tấm Kẹp (Tiêu Chuẩn).json"), JsonConvert.SerializeObject(value, Formatting.Indented), Encoding.UTF8);
			SteelCoverPlateSpliceConfig value2 = new SteelCoverPlateSpliceConfig
			{
				Clearance = 10.0,
				TopFlangePlateThickness = 10.0,
				TopFlangePlateWidth = 100.0,
				TopFlangePlateLength = 360.0,
				BottomFlangePlateThickness = 10.0,
				BottomFlangePlateWidth = 100.0,
				BottomFlangePlateLength = 360.0,
				WebPlateThickness = 8.0,
				WebPlateHeight = 140.0,
				WebPlateLength = 360.0,
				FlangeBoltColsPerSide = 2,
				FlangeBoltSpacingX = 90.0,
				FlangeBoltEdgeX = 40.0,
				FlangeBoltCenterGap = 100.0,
				FlangeBoltGauge = 50.0,
				WebBoltColsPerSide = 1,
				WebBoltSpacingX = 140.0,
				WebBoltEdgeX = 40.0,
				WebBoltCenterGap = 140.0,
				WebBoltNumRows = 3,
				WebBoltSpacingY = 40.0
			};
			File.WriteAllText(System.IO.Path.Combine(string_0, "Dầm I200 - 4 Tấm Kẹp.json"), JsonConvert.SerializeObject(value2, Formatting.Indented), Encoding.UTF8);
			SteelCoverPlateSpliceConfig value3 = new SteelCoverPlateSpliceConfig
			{
				Clearance = 10.0,
				TopFlangePlateThickness = 16.0,
				TopFlangePlateWidth = 300.0,
				TopFlangePlateLength = 480.0,
				BottomFlangePlateThickness = 16.0,
				BottomFlangePlateWidth = 300.0,
				BottomFlangePlateLength = 480.0,
				WebPlateThickness = 12.0,
				WebPlateHeight = 250.0,
				WebPlateLength = 480.0,
				FlangeBoltColsPerSide = 2,
				FlangeBoltSpacingX = 130.0,
				FlangeBoltEdgeX = 50.0,
				FlangeBoltCenterGap = 120.0,
				FlangeBoltGauge = 150.0,
				FlangeBoltNumRows = 2,
				WebBoltColsPerSide = 2,
				WebBoltSpacingX = 100.0,
				WebBoltEdgeX = 40.0,
				WebBoltCenterGap = 120.0,
				WebBoltNumRows = 4,
				WebBoltSpacingY = 60.0
			};
			File.WriteAllText(System.IO.Path.Combine(string_0, "Nối Cột H300 - Cường Độ Cao.json"), JsonConvert.SerializeObject(value3, Formatting.Indented), Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void DUqd2krvRL(object sender, SelectionChangedEventArgs e)
	{
		if (PresetComboBox == null || ((Selector)PresetComboBox).SelectedItem == null)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem.ToString();
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelCoverPlateSplice", text + ".json");
			if (File.Exists(path))
			{
				SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = JsonConvert.DeserializeObject<SteelCoverPlateSpliceConfig>(File.ReadAllText(path, Encoding.UTF8));
				if (steelCoverPlateSpliceConfig != null)
				{
					PJ9dSB89Ed(steelCoverPlateSpliceConfig);
					ssedYDr1e7();
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load preset: ", ex);
		}
	}

	private void fCbdfIfGn7(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Vui lòng nhập tên mẫu thiết lập cần lưu.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			SteelCoverPlateSpliceConfig value = RgYdyiLBIL();
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelCoverPlateSplice", text + ".json");
			string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
			LoadPresets();
			((Selector)PresetComboBox).SelectedItem = text;
			NewPresetNameTextBox.Text = "";
			MessageBox.Show("Đã lưu mẫu thiết lập '" + text + "' thành công.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu preset: ", ex);
		}
	}

	private void HI6dIkjNTO(object sender, RoutedEventArgs e)
	{
		if (((Selector)PresetComboBox).SelectedItem != null)
		{
			string text = ((Selector)PresetComboBox).SelectedItem.ToString();
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa mẫu '" + text + "' không?", "HT-Structural", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
			{
				return;
			}
			try
			{
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
				string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelCoverPlateSplice", text + ".json");
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				LoadPresets();
				ssedYDr1e7();
				return;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi xoa preset: ", ex);
				return;
			}
		}
		MessageBox.Show("Vui lòng chọn mẫu thiết lập cần xóa.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	public SteelCoverPlateSpliceConfig RgYdyiLBIL()
	{
		SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = new SteelCoverPlateSpliceConfig
		{
			Clearance = ((ClearanceTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)ClearanceTextBox).Text, out var result)) ? result : 10.0)
		};
		ComboBoxItem obj = ((Selector)AlignmentModeComboBox)?.SelectedItem as ComboBoxItem;
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			object tag = obj.Tag;
			if (tag != null)
			{
				obj2 = tag.ToString();
				if (obj2 != null)
				{
					goto IL_0056;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		obj2 = "TopFlange";
		goto IL_0056;
		IL_02c6:
		object obj3;
		steelCoverPlateSpliceConfig.FlangeConnectionType = (string)obj3;
		steelCoverPlateSpliceConfig.FlangeWeldSize = ((FlangeWeldSizeTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)FlangeWeldSizeTextBox).Text, out var result2)) ? result2 : 6.0);
		ComboBoxItem obj4 = ((Selector)WebConnectionTypeComboBox)?.SelectedItem as ComboBoxItem;
		object obj5;
		if (obj4 != null)
		{
			object tag2 = obj4.Tag;
			if (tag2 == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = tag2.ToString();
				if (obj5 != null)
				{
					goto IL_0327;
				}
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "Bolted";
		goto IL_0327;
		IL_0327:
		steelCoverPlateSpliceConfig.WebConnectionType = (string)obj5;
		steelCoverPlateSpliceConfig.WebWeldSize = ((WebWeldSizeTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebWeldSizeTextBox).Text, out var result3)) ? result3 : 6.0);
		steelCoverPlateSpliceConfig.InnerFlangePlatesEnabled = ((System.Windows.Controls.Primitives.ToggleButton)InnerFlangePlatesEnabledCheckBox)?.IsChecked == true;
		steelCoverPlateSpliceConfig.InnerFlangePlateThickness = ((InnerFlangeThicknessTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)InnerFlangeThicknessTextBox).Text, out var result4)) ? 10.0 : result4);
		steelCoverPlateSpliceConfig.InnerFlangePlateWidth = ((InnerFlangeWidthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)InnerFlangeWidthTextBox).Text, out var result5)) ? result5 : 60.0);
		steelCoverPlateSpliceConfig.InnerFlangePlateLength = ((InnerFlangeLengthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)InnerFlangeLengthTextBox).Text, out var result6)) ? result6 : 420.0);
		ComboBoxItem obj6 = ((Selector)FlangeBoltStandardComboBox)?.SelectedItem as ComboBoxItem;
		object obj7;
		if (obj6 == null)
		{
			obj7 = null;
		}
		else
		{
			object content = obj6.Content;
			if (content != null)
			{
				obj7 = content.ToString();
				if (obj7 != null)
				{
					goto IL_0404;
				}
			}
			else
			{
				obj7 = null;
			}
		}
		obj7 = "ASTM A325";
		goto IL_0404;
		IL_042f:
		object obj8;
		steelCoverPlateSpliceConfig.FlangeBoltDiameter = (string)obj8;
		ComboBoxItem obj9 = ((Selector)FlangeBoltGradeComboBox)?.SelectedItem as ComboBoxItem;
		object obj10;
		if (obj9 != null)
		{
			object content2 = obj9.Content;
			if (content2 != null)
			{
				obj10 = content2.ToString();
				if (obj10 != null)
				{
					goto IL_0467;
				}
			}
			else
			{
				obj10 = null;
			}
		}
		else
		{
			obj10 = null;
		}
		obj10 = "10.9";
		goto IL_0467;
		IL_05af:
		object obj11;
		steelCoverPlateSpliceConfig.WebBoltDiameter = (string)obj11;
		steelCoverPlateSpliceConfig.WebBoltInverted = ((System.Windows.Controls.Primitives.ToggleButton)WebBoltInvertedCheckBox)?.IsChecked == true;
		steelCoverPlateSpliceConfig.WebBoltColsPerSide = ((WebBoltColsPerSideTextBox == null || !int.TryParse(((System.Windows.Controls.TextBox)WebBoltColsPerSideTextBox).Text, out var result7)) ? 1 : Math.Max(1, result7));
		steelCoverPlateSpliceConfig.WebBoltSpacingX = ((WebBoltSpacingXTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebBoltSpacingXTextBox).Text, out var result8)) ? result8 : 170.0);
		steelCoverPlateSpliceConfig.WebBoltEdgeX = ((WebBoltEdgeXTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebBoltEdgeXTextBox).Text, out var result9)) ? result9 : 40.0);
		steelCoverPlateSpliceConfig.WebBoltCenterGap = ((WebBoltCenterGapTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)WebBoltCenterGapTextBox).Text, out var result10)) ? 170.0 : result10);
		steelCoverPlateSpliceConfig.WebBoltNumRows = ((WebBoltNumRowsTextBox != null && int.TryParse(((System.Windows.Controls.TextBox)WebBoltNumRowsTextBox).Text, out var result11)) ? Math.Max(1, result11) : 4);
		steelCoverPlateSpliceConfig.WebBoltSpacingY = ((WebBoltSpacingYTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebBoltSpacingYTextBox).Text, out var result12)) ? result12 : 46.67);
		return steelCoverPlateSpliceConfig;
		IL_0404:
		steelCoverPlateSpliceConfig.FlangeBoltType = (string)obj7;
		ComboBoxItem obj12 = ((Selector)FlangeBoltDiameterComboBox)?.SelectedItem as ComboBoxItem;
		if (obj12 == null)
		{
			obj8 = null;
		}
		else
		{
			object content3 = obj12.Content;
			if (content3 != null)
			{
				obj8 = content3.ToString();
				if (obj8 != null)
				{
					goto IL_042f;
				}
			}
			else
			{
				obj8 = null;
			}
		}
		obj8 = "M20";
		goto IL_042f;
		IL_0467:
		steelCoverPlateSpliceConfig.FlangeBoltGrade = (string)obj10;
		steelCoverPlateSpliceConfig.FlangeBoltInverted = ((System.Windows.Controls.Primitives.ToggleButton)FlangeBoltInvertedCheckBox)?.IsChecked == true;
		steelCoverPlateSpliceConfig.FlangeBoltColsPerSide = ((FlangeBoltColsPerSideTextBox != null && int.TryParse(((System.Windows.Controls.TextBox)FlangeBoltColsPerSideTextBox).Text, out var result13)) ? Math.Max(1, result13) : 2);
		steelCoverPlateSpliceConfig.FlangeBoltSpacingX = ((FlangeBoltSpacingXTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)FlangeBoltSpacingXTextBox).Text, out var result14)) ? result14 : 113.0);
		steelCoverPlateSpliceConfig.FlangeBoltEdgeX = ((FlangeBoltEdgeXTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)FlangeBoltEdgeXTextBox).Text, out var result15)) ? result15 : 40.0);
		steelCoverPlateSpliceConfig.FlangeBoltCenterGap = ((FlangeBoltCenterGapTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)FlangeBoltCenterGapTextBox).Text, out var result16)) ? result16 : 114.0);
		steelCoverPlateSpliceConfig.FlangeBoltGauge = ((FlangeBoltGaugeTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)FlangeBoltGaugeTextBox).Text, out var result17)) ? result17 : 75.0);
		steelCoverPlateSpliceConfig.FlangeBoltNumRows = (((((Selector)FlangeBoltNumRowsComboBox)?.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "4") ? 4 : 2);
		steelCoverPlateSpliceConfig.SyncWebBoltsWithFlange = ((System.Windows.Controls.Primitives.ToggleButton)SyncWebBoltsCheckBox)?.IsChecked ?? true;
		ComboBoxItem obj13 = ((Selector)WebBoltDiameterComboBox)?.SelectedItem as ComboBoxItem;
		if (obj13 != null)
		{
			object content4 = obj13.Content;
			if (content4 == null)
			{
				obj11 = null;
			}
			else
			{
				obj11 = content4.ToString();
				if (obj11 != null)
				{
					goto IL_05af;
				}
			}
		}
		else
		{
			obj11 = null;
		}
		obj11 = "M20";
		goto IL_05af;
		IL_0056:
		steelCoverPlateSpliceConfig.AlignmentMode = (string)obj2;
		steelCoverPlateSpliceConfig.IsCutGeometry = ((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox)?.IsChecked ?? true;
		steelCoverPlateSpliceConfig.TopFlangePlateEnabled = ((System.Windows.Controls.Primitives.ToggleButton)TopFlangePlateEnabledCheckBox)?.IsChecked ?? true;
		steelCoverPlateSpliceConfig.TopFlangePlateThickness = ((TopFlangeThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)TopFlangeThicknessTextBox).Text, out var result18)) ? result18 : 12.0);
		steelCoverPlateSpliceConfig.TopFlangePlateWidth = ((TopFlangeWidthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)TopFlangeWidthTextBox).Text, out var result19)) ? result19 : 150.0);
		steelCoverPlateSpliceConfig.TopFlangePlateLength = ((TopFlangeLengthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)TopFlangeLengthTextBox).Text, out var result20)) ? result20 : 420.0);
		steelCoverPlateSpliceConfig.BottomFlangePlateEnabled = ((System.Windows.Controls.Primitives.ToggleButton)BottomFlangePlateEnabledCheckBox)?.IsChecked ?? true;
		steelCoverPlateSpliceConfig.SyncBottomFlangeWithTop = ((System.Windows.Controls.Primitives.ToggleButton)SyncBottomFlangeCheckBox)?.IsChecked ?? true;
		steelCoverPlateSpliceConfig.BottomFlangePlateThickness = ((BottomFlangeThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)BottomFlangeThicknessTextBox).Text, out var result21)) ? result21 : 12.0);
		steelCoverPlateSpliceConfig.BottomFlangePlateWidth = ((BottomFlangeWidthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)BottomFlangeWidthTextBox).Text, out var result22)) ? result22 : 150.0);
		steelCoverPlateSpliceConfig.BottomFlangePlateLength = ((BottomFlangeLengthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)BottomFlangeLengthTextBox).Text, out var result23)) ? result23 : 420.0);
		steelCoverPlateSpliceConfig.WebPlatesEnabled = ((System.Windows.Controls.Primitives.ToggleButton)WebPlatesEnabledCheckBox)?.IsChecked ?? true;
		ComboBoxItem obj14 = ((Selector)WebPlateSideComboBox)?.SelectedItem as ComboBoxItem;
		object obj15;
		if (obj14 == null)
		{
			obj15 = null;
		}
		else
		{
			object tag3 = obj14.Tag;
			if (tag3 != null)
			{
				obj15 = tag3.ToString();
				if (obj15 != null)
				{
					goto IL_0201;
				}
			}
			else
			{
				obj15 = null;
			}
		}
		obj15 = "Both";
		goto IL_0201;
		IL_0201:
		steelCoverPlateSpliceConfig.WebPlateSide = (string)obj15;
		steelCoverPlateSpliceConfig.WebPlateThickness = ((WebPlateThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebPlateThicknessTextBox).Text, out var result24)) ? result24 : 10.0);
		steelCoverPlateSpliceConfig.WebPlateHeight = ((WebPlateHeightTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebPlateHeightTextBox).Text, out var result25)) ? result25 : 220.0);
		steelCoverPlateSpliceConfig.WebPlateLength = ((WebPlateLengthTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)WebPlateLengthTextBox).Text, out var result26)) ? 420.0 : result26);
		steelCoverPlateSpliceConfig.WebPlateOffsetY = ((WebPlateOffsetYTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WebPlateOffsetYTextBox).Text, out var result27)) ? result27 : 0.0);
		ComboBoxItem obj16 = ((Selector)FlangeConnectionTypeComboBox)?.SelectedItem as ComboBoxItem;
		if (obj16 != null)
		{
			object tag4 = obj16.Tag;
			if (tag4 != null)
			{
				obj3 = tag4.ToString();
				if (obj3 != null)
				{
					goto IL_02c6;
				}
			}
			else
			{
				obj3 = null;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "Bolted";
		goto IL_02c6;
	}

	private void PJ9dSB89Ed(SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig_0)
	{
		if (steelCoverPlateSpliceConfig_0 == null)
		{
			return;
		}
		if (ClearanceTextBox != null)
		{
			((System.Windows.Controls.TextBox)ClearanceTextBox).Text = steelCoverPlateSpliceConfig_0.Clearance.ToString();
		}
		if (AlignmentModeComboBox != null)
		{
			N1udue3gIQ((System.Windows.Controls.ComboBox)AlignmentModeComboBox, steelCoverPlateSpliceConfig_0.AlignmentMode);
		}
		if (CutGeometryCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.IsCutGeometry;
		}
		if (FlangeConnectionTypeComboBox != null)
		{
			N1udue3gIQ((System.Windows.Controls.ComboBox)FlangeConnectionTypeComboBox, steelCoverPlateSpliceConfig_0.FlangeConnectionType);
		}
		if (FlangeWeldSizeTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeWeldSizeTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeWeldSize.ToString();
		}
		if (TopFlangePlateEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)TopFlangePlateEnabledCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled;
		}
		if (TopFlangeThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)TopFlangeThicknessTextBox).Text = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness.ToString();
		}
		if (TopFlangeWidthTextBox != null)
		{
			((System.Windows.Controls.TextBox)TopFlangeWidthTextBox).Text = steelCoverPlateSpliceConfig_0.TopFlangePlateWidth.ToString();
		}
		if (TopFlangeLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)TopFlangeLengthTextBox).Text = steelCoverPlateSpliceConfig_0.TopFlangePlateLength.ToString();
		}
		if (BottomFlangePlateEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)BottomFlangePlateEnabledCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.BottomFlangePlateEnabled;
		}
		if (SyncBottomFlangeCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)SyncBottomFlangeCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop;
		}
		if (BottomFlangeThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)BottomFlangeThicknessTextBox).Text = steelCoverPlateSpliceConfig_0.BottomFlangePlateThickness.ToString();
		}
		if (BottomFlangeWidthTextBox != null)
		{
			((System.Windows.Controls.TextBox)BottomFlangeWidthTextBox).Text = steelCoverPlateSpliceConfig_0.BottomFlangePlateWidth.ToString();
		}
		if (BottomFlangeLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)BottomFlangeLengthTextBox).Text = steelCoverPlateSpliceConfig_0.BottomFlangePlateLength.ToString();
		}
		if (WebConnectionTypeComboBox != null)
		{
			N1udue3gIQ((System.Windows.Controls.ComboBox)WebConnectionTypeComboBox, steelCoverPlateSpliceConfig_0.WebConnectionType);
		}
		if (WebWeldSizeTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebWeldSizeTextBox).Text = steelCoverPlateSpliceConfig_0.WebWeldSize.ToString();
		}
		if (WebPlatesEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)WebPlatesEnabledCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.WebPlatesEnabled;
		}
		if (WebPlateSideComboBox != null)
		{
			N1udue3gIQ((System.Windows.Controls.ComboBox)WebPlateSideComboBox, steelCoverPlateSpliceConfig_0.WebPlateSide);
		}
		if (WebPlateThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebPlateThicknessTextBox).Text = steelCoverPlateSpliceConfig_0.WebPlateThickness.ToString();
		}
		if (WebPlateHeightTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebPlateHeightTextBox).Text = steelCoverPlateSpliceConfig_0.WebPlateHeight.ToString();
		}
		if (WebPlateLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebPlateLengthTextBox).Text = steelCoverPlateSpliceConfig_0.WebPlateLength.ToString();
		}
		if (WebPlateOffsetYTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebPlateOffsetYTextBox).Text = steelCoverPlateSpliceConfig_0.WebPlateOffsetY.ToString();
		}
		if (InnerFlangePlatesEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)InnerFlangePlatesEnabledCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled;
		}
		if (InnerFlangeThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)InnerFlangeThicknessTextBox).Text = steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness.ToString();
		}
		if (InnerFlangeWidthTextBox != null)
		{
			((System.Windows.Controls.TextBox)InnerFlangeWidthTextBox).Text = steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth.ToString();
		}
		if (InnerFlangeLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)InnerFlangeLengthTextBox).Text = steelCoverPlateSpliceConfig_0.InnerFlangePlateLength.ToString();
		}
		XYJpgDNWEN = true;
		try
		{
			if (FlangeBoltStandardComboBox != null)
			{
				k54d11gm7u((System.Windows.Controls.ComboBox)FlangeBoltStandardComboBox, steelCoverPlateSpliceConfig_0.FlangeBoltType);
			}
			vGDd7BYRBn();
			if (FlangeBoltDiameterComboBox != null)
			{
				k54d11gm7u((System.Windows.Controls.ComboBox)FlangeBoltDiameterComboBox, steelCoverPlateSpliceConfig_0.FlangeBoltDiameter);
			}
			if (FlangeBoltGradeComboBox != null)
			{
				k54d11gm7u((System.Windows.Controls.ComboBox)FlangeBoltGradeComboBox, steelCoverPlateSpliceConfig_0.FlangeBoltGrade);
			}
			if (WebBoltDiameterComboBox != null)
			{
				k54d11gm7u((System.Windows.Controls.ComboBox)WebBoltDiameterComboBox, steelCoverPlateSpliceConfig_0.WebBoltDiameter);
			}
		}
		finally
		{
			XYJpgDNWEN = false;
		}
		if (FlangeBoltInvertedCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)FlangeBoltInvertedCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.FlangeBoltInverted;
		}
		if (FlangeBoltColsPerSideTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeBoltColsPerSideTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeBoltColsPerSide.ToString();
		}
		if (FlangeBoltSpacingXTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeBoltSpacingXTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeBoltSpacingX.ToString();
		}
		if (FlangeBoltEdgeXTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeBoltEdgeXTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeBoltEdgeX.ToString();
		}
		if (FlangeBoltCenterGapTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeBoltCenterGapTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeBoltCenterGap.ToString();
		}
		if (FlangeBoltGaugeTextBox != null)
		{
			((System.Windows.Controls.TextBox)FlangeBoltGaugeTextBox).Text = steelCoverPlateSpliceConfig_0.FlangeBoltGauge.ToString();
		}
		if (FlangeBoltNumRowsComboBox != null)
		{
			N1udue3gIQ((System.Windows.Controls.ComboBox)FlangeBoltNumRowsComboBox, steelCoverPlateSpliceConfig_0.FlangeBoltNumRows.ToString());
		}
		if (SyncWebBoltsCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)SyncWebBoltsCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.SyncWebBoltsWithFlange;
		}
		if (WebBoltInvertedCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)WebBoltInvertedCheckBox).IsChecked = steelCoverPlateSpliceConfig_0.WebBoltInverted;
		}
		if (WebBoltColsPerSideTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltColsPerSideTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltColsPerSide.ToString();
		}
		if (WebBoltSpacingXTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltSpacingXTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltSpacingX.ToString();
		}
		if (WebBoltEdgeXTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltEdgeXTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltEdgeX.ToString();
		}
		if (WebBoltCenterGapTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltCenterGapTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltCenterGap.ToString();
		}
		if (WebBoltNumRowsTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltNumRowsTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltNumRows.ToString();
		}
		if (WebBoltSpacingYTextBox != null)
		{
			((System.Windows.Controls.TextBox)WebBoltSpacingYTextBox).Text = steelCoverPlateSpliceConfig_0.WebBoltSpacingY.ToString();
		}
		ArAdONukRC();
		Ehtd5qLx2W();
	}

	private void xkvdWWG1Nf(object sender, SelectionChangedEventArgs e)
	{
		Ehtd5qLx2W();
		ssedYDr1e7();
	}

	private void YIfd8E5iRC(object sender, SelectionChangedEventArgs e)
	{
		Ehtd5qLx2W();
		ssedYDr1e7();
	}

	private void Ehtd5qLx2W()
	{
		ComboBoxItem obj = ((Selector)FlangeConnectionTypeComboBox)?.SelectedItem as ComboBoxItem;
		object obj2;
		if (obj != null)
		{
			object tag = obj.Tag;
			if (tag != null)
			{
				obj2 = tag.ToString();
				if (obj2 != null)
				{
					goto IL_0033;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "Bolted";
		goto IL_0033;
		IL_0033:
		string text = (string)obj2;
		bool flag = text == "Welded" || text == "Both";
		if (FlangeWeldSizeTitle != null)
		{
			((UIElement)FlangeWeldSizeTitle).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		if (FlangeWeldSizeTextBox != null)
		{
			((UIElement)FlangeWeldSizeTextBox).Visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		ComboBoxItem obj3 = ((Selector)WebConnectionTypeComboBox)?.SelectedItem as ComboBoxItem;
		object obj4;
		if (obj3 == null)
		{
			obj4 = null;
		}
		else
		{
			object tag2 = obj3.Tag;
			if (tag2 == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = tag2.ToString();
				if (obj4 != null)
				{
					goto IL_0087;
				}
			}
		}
		obj4 = "Bolted";
		goto IL_0087;
		IL_0087:
		string text2 = (string)obj4;
		bool flag2 = text2 == "Welded" || text2 == "Both";
		if (WebWeldSizeTitle != null)
		{
			((UIElement)WebWeldSizeTitle).Visibility = ((!flag2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
		if (WebWeldSizeTextBox != null)
		{
			((UIElement)WebWeldSizeTextBox).Visibility = ((!flag2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void N1udue3gIQ(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (comboBox_0 == null || comboBox_0.Items == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)comboBox_0.Items)
		{
			if (item is ComboBoxItem { Tag: var tag } comboBoxItem && tag?.ToString() == string_0)
			{
				comboBox_0.SelectedItem = comboBoxItem;
				break;
			}
		}
	}

	private void k54d11gm7u(System.Windows.Controls.ComboBox comboBox_0, string string_0)
	{
		if (comboBox_0 == null || comboBox_0.Items == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)comboBox_0.Items)
		{
			if (item is ComboBoxItem { Content: var content } comboBoxItem && content?.ToString() == string_0)
			{
				comboBox_0.SelectedItem = comboBoxItem;
				break;
			}
		}
	}

	private void vGDd7BYRBn()
	{
		if (!oFYpqIYNMN || XYJpgDNWEN || FlangeBoltDiameterComboBox == null)
		{
			return;
		}
		ComboBoxItem obj = ((Selector)FlangeBoltDiameterComboBox).SelectedItem as ComboBoxItem;
		object obj2;
		if (obj != null)
		{
			object content = obj.Content;
			if (content != null)
			{
				obj2 = content.ToString();
				if (obj2 != null)
				{
					goto IL_004d;
				}
			}
			else
			{
				obj2 = null;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "M20";
		goto IL_004d;
		IL_004d:
		string string_ = (string)obj2;
		ComboBoxItem obj3 = ((Selector)WebBoltDiameterComboBox)?.SelectedItem as ComboBoxItem;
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
					goto IL_007f;
				}
			}
		}
		else
		{
			obj4 = null;
		}
		obj4 = "M20";
		goto IL_007f;
		IL_007f:
		string string_2 = (string)obj4;
		XYJpgDNWEN = true;
		try
		{
			((ItemsControl)FlangeBoltDiameterComboBox).Items.Clear();
			if (WebBoltDiameterComboBox != null)
			{
				((ItemsControl)WebBoltDiameterComboBox).Items.Clear();
			}
			string[] array = new string[7] { "M16", "M20", "M22", "M24", "M27", "M30", "M36" };
			foreach (string content3 in array)
			{
				((ItemsControl)FlangeBoltDiameterComboBox).Items.Add(new ComboBoxItem
				{
					Content = content3
				});
				if (WebBoltDiameterComboBox != null)
				{
					((ItemsControl)WebBoltDiameterComboBox).Items.Add(new ComboBoxItem
					{
						Content = content3
					});
				}
			}
			k54d11gm7u((System.Windows.Controls.ComboBox)FlangeBoltDiameterComboBox, string_);
			if (((Selector)FlangeBoltDiameterComboBox).SelectedIndex < 0 && ((ItemsControl)FlangeBoltDiameterComboBox).Items.Count > 0)
			{
				((Selector)FlangeBoltDiameterComboBox).SelectedIndex = 1;
			}
			if (WebBoltDiameterComboBox != null)
			{
				k54d11gm7u((System.Windows.Controls.ComboBox)WebBoltDiameterComboBox, string_2);
				if (((Selector)WebBoltDiameterComboBox).SelectedIndex < 0 && ((ItemsControl)WebBoltDiameterComboBox).Items.Count > 0)
				{
					((Selector)WebBoltDiameterComboBox).SelectedIndex = 1;
				}
			}
		}
		finally
		{
			XYJpgDNWEN = false;
		}
	}

	private void ArAdONukRC()
	{
		System.Windows.Visibility visibility = ((((System.Windows.Controls.Primitives.ToggleButton)SyncBottomFlangeCheckBox)?.IsChecked ?? true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (BotFlangeThicknessTitle != null)
		{
			((UIElement)BotFlangeThicknessTitle).Visibility = visibility;
		}
		if (BottomFlangeThicknessTextBox != null)
		{
			((UIElement)BottomFlangeThicknessTextBox).Visibility = visibility;
		}
		if (BotFlangeWidthTitle != null)
		{
			((UIElement)BotFlangeWidthTitle).Visibility = visibility;
		}
		if (BottomFlangeWidthTextBox != null)
		{
			((UIElement)BottomFlangeWidthTextBox).Visibility = visibility;
		}
		if (BotFlangeLengthTitle != null)
		{
			((UIElement)BotFlangeLengthTitle).Visibility = visibility;
		}
		if (BottomFlangeLengthTextBox != null)
		{
			((UIElement)BottomFlangeLengthTextBox).Visibility = visibility;
		}
		System.Windows.Visibility visibility2 = ((((System.Windows.Controls.Primitives.ToggleButton)SyncWebBoltsCheckBox)?.IsChecked ?? true) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (WebBoltDiaTitle != null)
		{
			((UIElement)WebBoltDiaTitle).Visibility = visibility2;
		}
		if (WebBoltDiameterComboBox != null)
		{
			((UIElement)WebBoltDiameterComboBox).Visibility = visibility2;
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void tyudqTRrU9(object sender, SelectionChangedEventArgs e)
	{
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void CoYdgsOi0x(object sender, RoutedEventArgs e)
	{
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void foAdaW6jyZ(object sender, RoutedEventArgs e)
	{
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void YspdKDJWVM(object sender, SelectionChangedEventArgs e)
	{
		if (oFYpqIYNMN)
		{
			vGDd7BYRBn();
			ssedYDr1e7();
		}
	}

	private void ahUdEDqikg(object sender, RoutedEventArgs e)
	{
		ArAdONukRC();
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void R52d4psp0k(object sender, RoutedEventArgs e)
	{
		ArAdONukRC();
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void mrZdo768bo(object sender, SelectionChangedEventArgs e)
	{
		if (TabMenuListBox != null && OverviewPanel != null && FlangePlatesPanel != null && WebPlatesPanel != null && FlangeBoltsPanel != null && WebBoltsPanel != null && InnerPlatesPanel != null)
		{
			((UIElement)OverviewPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)FlangePlatesPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WebPlatesPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)FlangeBoltsPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)WebBoltsPanel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)InnerPlatesPanel).Visibility = System.Windows.Visibility.Collapsed;
			switch (((Selector)TabMenuListBox).SelectedIndex)
			{
			case 0:
				((UIElement)OverviewPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 5:
				((UIElement)InnerPlatesPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 3:
				((UIElement)FlangeBoltsPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 4:
				((UIElement)WebBoltsPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 2:
				((UIElement)WebPlatesPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			case 1:
				((UIElement)FlangePlatesPanel).Visibility = System.Windows.Visibility.Visible;
				break;
			}
		}
	}

	private void Sq9dkCKOsB(object sender, RoutedEventArgs e)
	{
		ssedYDr1e7();
	}

	private void Q6pdApd2gl(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (TransparencyText != null)
		{
			TransparencyText.Text = $"Trong suốt: {Math.Round(e.NewValue)}%";
		}
		if (oFYpqIYNMN)
		{
			ssedYDr1e7();
		}
	}

	private void c0fdFe51Un(object sender, SizeChangedEventArgs e)
	{
		ssedYDr1e7();
	}

	private void ssedYDr1e7()
	{
		SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig_ = RgYdyiLBIL();
		double double_ = ((FrameworkElement)ViewportContainer)?.ActualWidth ?? 800.0;
		double double_2 = ((FrameworkElement)ViewportContainer)?.ActualHeight ?? 600.0;
		xNlddw4UCy(double_, double_2, steelCoverPlateSpliceConfig_);
	}

	private void xNlddw4UCy(double double_12, double double_13, SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig_0)
	{
		if (m4VpoJhqLf == null || aIhpEMTErl == null)
		{
			return;
		}
		m4VpoJhqLf.Children.Clear();
		ED9pOgtXHL.Clear();
		double num = uqOpyD2R8C * Math.PI / 180.0;
		double num2 = LCBpS6VXeN * Math.PI / 180.0;
		double num3 = 1200.0 / tn3pWN2pRU;
		double num4 = num3 * Math.Cos(num2) * Math.Cos(num);
		double num5 = num3 * Math.Cos(num2) * Math.Sin(num);
		double num6 = num3 * Math.Sin(num2);
		((ProjectionCamera)aIhpEMTErl).Position = new Point3D(num4, num5, num6);
		((ProjectionCamera)aIhpEMTErl).LookDirection = new Vector3D(0.0 - num4, 0.0 - num5, 0.0 - num6);
		((ProjectionCamera)aIhpEMTErl).UpDirection = new Vector3D(0.0, 0.0, 1.0);
		((OrthographicCamera)aIhpEMTErl).Width = 900.0 / tn3pWN2pRU;
		m4VpoJhqLf.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(130, 130, 135)));
		m4VpoJhqLf.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(240, 240, 240), new Vector3D(-1.0, -1.8, -2.5)));
		m4VpoJhqLf.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(120, 120, 130), new Vector3D(1.5, 1.2, 1.0)));
		m4VpoJhqLf.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(80, 80, 90), new Vector3D(0.0, 0.0, -1.0)));
		byte a = (byte)(255.0 * (1.0 - (((RangeBase)TransparencySlider)?.Value ?? 0.0) / 100.0));
		MaterialGroup material = L9PdpU04uT(System.Windows.Media.Color.FromArgb(a, 37, 99, 235));
		MaterialGroup material2 = L9PdpU04uT(System.Windows.Media.Color.FromArgb(a, 220, 38, 38));
		MaterialGroup material3 = L9PdpU04uT(System.Windows.Media.Color.FromArgb(byte.MaxValue, 34, 197, 94));
		MaterialGroup material4 = L9PdpU04uT(System.Windows.Media.Color.FromArgb(byte.MaxValue, 234, 179, 8));
		MaterialGroup material5 = L9PdpU04uT(System.Windows.Media.Color.FromArgb(byte.MaxValue, 245, 158, 11));
		MaterialGroup material6 = L9PdpU04uT(System.Windows.Media.Color.FromRgb(217, 70, 239));
		DiffuseMaterial material7 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		DiffuseMaterial material8 = new DiffuseMaterial(new SolidColorBrush(System.Windows.Media.Color.FromRgb(20, 26, 38)));
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		double num7 = Math.Max(N7YpQcJKkr, TYEp0BI6gY);
		double num8 = Math.Max(CUIp6al9Dp, Nkdp2kkL15);
		double num9 = Math.Max(fiuprapgYu, F2wpf1OSp4);
		double num10 = Math.Max(SkZpXmJJZ7, il8pIMcjhd);
		double num11 = Math.Max(0.0, steelCoverPlateSpliceConfig_0.Clearance / 2.0);
		double num12 = 400.0;
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		n7cdzHHsCg(meshGeometry3D3, -400.0 - num11, 0.0 - num11, num7, num8, num9, num10, meshGeometry3D);
		m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D3, material));
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		n7cdzHHsCg(meshGeometry3D4, num11, num12 + num11, num7, num8, num9, num10, meshGeometry3D);
		m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D4, material2));
		bool flag = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
		bool flag2 = steelCoverPlateSpliceConfig_0.FlangeConnectionType != "Welded";
		bool flag3 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
		bool flag4 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Welded";
		bool flag5 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Bolted";
		bool flag6 = steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Bolted" || steelCoverPlateSpliceConfig_0.FlangeConnectionType == "Both";
		if (steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded")
		{
			_ = 1;
		}
		else
			_ = steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
		bool flag7 = steelCoverPlateSpliceConfig_0.WebConnectionType != "Welded";
		bool flag8 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded" || steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
		bool flag9 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Welded";
		bool flag10 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Bolted";
		bool flag11 = steelCoverPlateSpliceConfig_0.WebConnectionType == "Bolted" || steelCoverPlateSpliceConfig_0.WebConnectionType == "Both";
		if (steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled)
		{
			double topFlangePlateLength = steelCoverPlateSpliceConfig_0.TopFlangePlateLength;
			double num13 = ((steelCoverPlateSpliceConfig_0.TopFlangePlateWidth <= 10.0) ? num8 : steelCoverPlateSpliceConfig_0.TopFlangePlateWidth);
			double topFlangePlateThickness = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness;
			MeshGeometry3D meshGeometry3D5 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D5, (0.0 - topFlangePlateLength) / 2.0, topFlangePlateLength / 2.0, (0.0 - num13) / 2.0, num13 / 2.0, num7 / 2.0, num7 / 2.0 + topFlangePlateThickness, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D5, material3));
			double z = num7 / 2.0;
			if (flag3)
			{
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - topFlangePlateLength) / 2.0, (0.0 - num13) / 2.0, z), new Point3D(0.0 - num11, (0.0 - num13) / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - topFlangePlateLength) / 2.0, num13 / 2.0, z), new Point3D(0.0 - num11, num13 / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - topFlangePlateLength) / 2.0, (0.0 - num13) / 2.0, z), new Point3D((0.0 - topFlangePlateLength) / 2.0, num13 / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
			}
			if (flag4)
			{
				QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, (0.0 - num13) / 2.0, z), new Point3D(topFlangePlateLength / 2.0, (0.0 - num13) / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, num13 / 2.0, z), new Point3D(topFlangePlateLength / 2.0, num13 / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D(topFlangePlateLength / 2.0, (0.0 - num13) / 2.0, z), new Point3D(topFlangePlateLength / 2.0, num13 / 2.0, z), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
			}
		}
		if (steelCoverPlateSpliceConfig_0.BottomFlangePlateEnabled)
		{
			double num14 = (steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop ? steelCoverPlateSpliceConfig_0.TopFlangePlateLength : steelCoverPlateSpliceConfig_0.BottomFlangePlateLength);
			double num15 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateWidth : steelCoverPlateSpliceConfig_0.TopFlangePlateWidth);
			if (!(num15 > 10.0))
			{
				num15 = num8;
			}
			double num16 = ((!steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop) ? steelCoverPlateSpliceConfig_0.BottomFlangePlateThickness : steelCoverPlateSpliceConfig_0.TopFlangePlateThickness);
			MeshGeometry3D meshGeometry3D6 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D6, (0.0 - num14) / 2.0, num14 / 2.0, (0.0 - num15) / 2.0, num15 / 2.0, (0.0 - num7) / 2.0 - num16, (0.0 - num7) / 2.0, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D6, material3));
			double z2 = (0.0 - num7) / 2.0;
			if (flag3)
			{
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - num14) / 2.0, (0.0 - num15) / 2.0, z2), new Point3D(0.0 - num11, (0.0 - num15) / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - num14) / 2.0, num15 / 2.0, z2), new Point3D(0.0 - num11, num15 / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - num14) / 2.0, (0.0 - num15) / 2.0, z2), new Point3D((0.0 - num14) / 2.0, num15 / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
			}
			if (flag4)
			{
				QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, (0.0 - num15) / 2.0, z2), new Point3D(num14 / 2.0, (0.0 - num15) / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, num15 / 2.0, z2), new Point3D(num14 / 2.0, num15 / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				QVadtg7Wdk(meshGeometry3D2, new Point3D(num14 / 2.0, (0.0 - num15) / 2.0, z2), new Point3D(num14 / 2.0, num15 / 2.0, z2), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
			}
		}
		if (steelCoverPlateSpliceConfig_0.WebPlatesEnabled)
		{
			double webPlateLength = steelCoverPlateSpliceConfig_0.WebPlateLength;
			double num17 = ((steelCoverPlateSpliceConfig_0.WebPlateHeight <= 10.0) ? (num7 - 2.0 * num9 - 20.0) : steelCoverPlateSpliceConfig_0.WebPlateHeight);
			double webPlateThickness = steelCoverPlateSpliceConfig_0.WebPlateThickness;
			double webPlateOffsetY = steelCoverPlateSpliceConfig_0.WebPlateOffsetY;
			if (steelCoverPlateSpliceConfig_0.WebPlateSide == "Both" || steelCoverPlateSpliceConfig_0.WebPlateSide == "Left")
			{
				MeshGeometry3D meshGeometry3D7 = new MeshGeometry3D();
				wngpVrVT47(meshGeometry3D7, (0.0 - webPlateLength) / 2.0, webPlateLength / 2.0, (0.0 - num10) / 2.0 - webPlateThickness, (0.0 - num10) / 2.0, (0.0 - num17) / 2.0 + webPlateOffsetY, num17 / 2.0 + webPlateOffsetY, meshGeometry3D);
				m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D7, material3));
				double y = (0.0 - num10) / 2.0;
				if (flag8)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(0.0 - num11, y, (0.0 - num17) / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y, num17 / 2.0 + webPlateOffsetY), new Point3D(0.0 - num11, y, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D((0.0 - webPlateLength) / 2.0, y, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
				}
				if (flag9)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, y, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y, (0.0 - num17) / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, y, num17 / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(webPlateLength / 2.0, y, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
				}
			}
			if (steelCoverPlateSpliceConfig_0.WebPlateSide == "Both" || steelCoverPlateSpliceConfig_0.WebPlateSide == "Right")
			{
				MeshGeometry3D meshGeometry3D8 = new MeshGeometry3D();
				wngpVrVT47(meshGeometry3D8, (0.0 - webPlateLength) / 2.0, webPlateLength / 2.0, num10 / 2.0, num10 / 2.0 + webPlateThickness, (0.0 - num17) / 2.0 + webPlateOffsetY, num17 / 2.0 + webPlateOffsetY, meshGeometry3D);
				m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D8, material3));
				double y2 = num10 / 2.0;
				if (flag8)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(0.0 - num11, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y2, num17 / 2.0 + webPlateOffsetY), new Point3D(0.0 - num11, y2, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - webPlateLength) / 2.0, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D((0.0 - webPlateLength) / 2.0, y2, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
				}
				if (flag9)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, y2, num17 / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y2, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(webPlateLength / 2.0, y2, (0.0 - num17) / 2.0 + webPlateOffsetY), new Point3D(webPlateLength / 2.0, y2, num17 / 2.0 + webPlateOffsetY), steelCoverPlateSpliceConfig_0.WebWeldSize);
				}
			}
		}
		if (steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled)
		{
			double innerFlangePlateLength = steelCoverPlateSpliceConfig_0.InnerFlangePlateLength;
			double num18 = ((steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth <= 10.0) ? ((num8 - num10 - 20.0) / 2.0) : steelCoverPlateSpliceConfig_0.InnerFlangePlateWidth);
			double innerFlangePlateThickness = steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness;
			MeshGeometry3D meshGeometry3D9 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D9, (0.0 - innerFlangePlateLength) / 2.0, innerFlangePlateLength / 2.0, (0.0 - num10) / 2.0 - num18 - 5.0, (0.0 - num10) / 2.0 - 5.0, num7 / 2.0 - num9 - innerFlangePlateThickness, num7 / 2.0 - num9, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D9, material4));
			MeshGeometry3D meshGeometry3D10 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D10, (0.0 - innerFlangePlateLength) / 2.0, innerFlangePlateLength / 2.0, num10 / 2.0 + 5.0, num10 / 2.0 + num18 + 5.0, num7 / 2.0 - num9 - innerFlangePlateThickness, num7 / 2.0 - num9, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D10, material4));
			MeshGeometry3D meshGeometry3D11 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D11, (0.0 - innerFlangePlateLength) / 2.0, innerFlangePlateLength / 2.0, (0.0 - num10) / 2.0 - num18 - 5.0, (0.0 - num10) / 2.0 - 5.0, (0.0 - num7) / 2.0 + num9, (0.0 - num7) / 2.0 + num9 + innerFlangePlateThickness, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D11, material4));
			MeshGeometry3D meshGeometry3D12 = new MeshGeometry3D();
			wngpVrVT47(meshGeometry3D12, (0.0 - innerFlangePlateLength) / 2.0, innerFlangePlateLength / 2.0, num10 / 2.0 + 5.0, num10 / 2.0 + num18 + 5.0, (0.0 - num7) / 2.0 + num9, (0.0 - num7) / 2.0 + num9 + innerFlangePlateThickness, meshGeometry3D);
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D12, material4));
			if (flag)
			{
				double z3 = num7 / 2.0 - num9;
				double z4 = (0.0 - num7) / 2.0 + num9;
				if (flag3)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - innerFlangePlateLength) / 2.0, (0.0 - num10) / 2.0 - 5.0, z3), new Point3D(0.0 - num11, (0.0 - num10) / 2.0 - 5.0, z3), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - innerFlangePlateLength) / 2.0, num10 / 2.0 + 5.0, z3), new Point3D(0.0 - num11, num10 / 2.0 + 5.0, z3), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - innerFlangePlateLength) / 2.0, (0.0 - num10) / 2.0 - 5.0, z4), new Point3D(0.0 - num11, (0.0 - num10) / 2.0 - 5.0, z4), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D((0.0 - innerFlangePlateLength) / 2.0, num10 / 2.0 + 5.0, z4), new Point3D(0.0 - num11, num10 / 2.0 + 5.0, z4), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				}
				if (flag4)
				{
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, (0.0 - num10) / 2.0 - 5.0, z3), new Point3D(innerFlangePlateLength / 2.0, (0.0 - num10) / 2.0 - 5.0, z3), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, num10 / 2.0 + 5.0, z3), new Point3D(innerFlangePlateLength / 2.0, num10 / 2.0 + 5.0, z3), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, (0.0 - num10) / 2.0 - 5.0, z4), new Point3D(innerFlangePlateLength / 2.0, (0.0 - num10) / 2.0 - 5.0, z4), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
					QVadtg7Wdk(meshGeometry3D2, new Point3D(num11, num10 / 2.0 + 5.0, z4), new Point3D(innerFlangePlateLength / 2.0, num10 / 2.0 + 5.0, z4), steelCoverPlateSpliceConfig_0.FlangeWeldSize);
				}
			}
		}
		MeshGeometry3D meshGeometry3D13 = new MeshGeometry3D();
		List<double> list = new List<double>();
		if (flag2)
		{
			double num19 = steelCoverPlateSpliceConfig_0.FlangeBoltCenterGap / 2.0;
			for (int i = 0; i < steelCoverPlateSpliceConfig_0.FlangeBoltColsPerSide; i++)
			{
				if (flag5)
				{
					list.Add(0.0 - num19 - (double)i * steelCoverPlateSpliceConfig_0.FlangeBoltSpacingX);
				}
				if (flag6)
				{
					list.Add(num19 + (double)i * steelCoverPlateSpliceConfig_0.FlangeBoltSpacingX);
				}
			}
			list = list.Distinct().ToList();
			List<double> list2 = new List<double>();
			if (steelCoverPlateSpliceConfig_0.FlangeBoltNumRows == 2)
			{
				list2.Add((0.0 - steelCoverPlateSpliceConfig_0.FlangeBoltGauge) / 2.0);
				list2.Add(steelCoverPlateSpliceConfig_0.FlangeBoltGauge / 2.0);
			}
			else if (steelCoverPlateSpliceConfig_0.FlangeBoltNumRows != 4)
			{
				list2.Add(0.0);
			}
			else
			{
				double flangeBoltGauge = steelCoverPlateSpliceConfig_0.FlangeBoltGauge;
				double num20 = steelCoverPlateSpliceConfig_0.FlangeBoltGauge + 50.0;
				list2.Add((0.0 - num20) / 2.0);
				list2.Add((0.0 - flangeBoltGauge) / 2.0);
				list2.Add(flangeBoltGauge / 2.0);
				list2.Add(num20 / 2.0);
			}
			if (steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled)
			{
				double topFlangePlateThickness2 = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness;
				double num21 = topFlangePlateThickness2 + num9;
				if (steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled)
				{
					num21 += steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness;
				}
				foreach (double item in list)
				{
					foreach (double item2 in list2)
					{
						g5apHxtkuj(meshGeometry3D13, new Point3D(item, item2, num7 / 2.0 + topFlangePlateThickness2), new Vector3D(0.0, 0.0, -1.0), num21);
					}
				}
			}
			if (steelCoverPlateSpliceConfig_0.BottomFlangePlateEnabled)
			{
				double num22 = (steelCoverPlateSpliceConfig_0.SyncBottomFlangeWithTop ? steelCoverPlateSpliceConfig_0.TopFlangePlateThickness : steelCoverPlateSpliceConfig_0.BottomFlangePlateThickness);
				double num23 = num22 + num9;
				if (steelCoverPlateSpliceConfig_0.InnerFlangePlatesEnabled)
				{
					num23 += steelCoverPlateSpliceConfig_0.InnerFlangePlateThickness;
				}
				foreach (double item3 in list)
				{
					foreach (double item4 in list2)
					{
						g5apHxtkuj(meshGeometry3D13, new Point3D(item3, item4, (0.0 - num7) / 2.0 - num22), new Vector3D(0.0, 0.0, 1.0), num23);
					}
				}
			}
		}
		if (steelCoverPlateSpliceConfig_0.WebPlatesEnabled & flag7)
		{
			List<double> list3 = new List<double>();
			double num24 = steelCoverPlateSpliceConfig_0.WebBoltCenterGap / 2.0;
			for (int j = 0; j < steelCoverPlateSpliceConfig_0.WebBoltColsPerSide; j++)
			{
				if (flag10)
				{
					list3.Add(0.0 - num24 - (double)j * steelCoverPlateSpliceConfig_0.WebBoltSpacingX);
				}
				if (flag11)
				{
					list3.Add(num24 + (double)j * steelCoverPlateSpliceConfig_0.WebBoltSpacingX);
				}
			}
			list3 = list3.Distinct().ToList();
			int num25 = Math.Max(1, steelCoverPlateSpliceConfig_0.WebBoltNumRows);
			double num26 = steelCoverPlateSpliceConfig_0.WebBoltSpacingY;
			if (!(num26 > 5.0))
			{
				num26 = (((steelCoverPlateSpliceConfig_0.WebPlateHeight <= 10.0) ? (num7 - 2.0 * num9 - 20.0) : steelCoverPlateSpliceConfig_0.WebPlateHeight) - 2.0 * steelCoverPlateSpliceConfig_0.WebBoltEdgeY) / (double)Math.Max(1, num25 - 1);
			}
			List<double> list4 = new List<double>();
			for (int k = 0; k < num25; k++)
			{
				list4.Add((0.0 - (double)(num25 - 1) * num26) / 2.0 + (double)k * num26 + steelCoverPlateSpliceConfig_0.WebPlateOffsetY);
			}
			double webPlateThickness2 = steelCoverPlateSpliceConfig_0.WebPlateThickness;
			double double_14 = webPlateThickness2 + num10 + ((steelCoverPlateSpliceConfig_0.WebPlateSide == "Both") ? webPlateThickness2 : 0.0);
			foreach (double item5 in list3)
			{
				foreach (double item6 in list4)
				{
					g5apHxtkuj(meshGeometry3D13, new Point3D(item5, (0.0 - num10) / 2.0 - webPlateThickness2, item6), new Vector3D(0.0, 1.0, 0.0), double_14);
				}
			}
		}
		if (meshGeometry3D13.Positions.Count > 0)
		{
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D13, material5));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D2, material6));
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D, material8));
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ShowDimensionsCheckBox)?.IsChecked ?? true)
		{
			MeshGeometry3D meshGeometry3D14 = new MeshGeometry3D();
			if (steelCoverPlateSpliceConfig_0.Clearance > 0.0)
			{
				UrMpL358hh(meshGeometry3D14, ED9pOgtXHL, new Point3D(0.0 - num11, 0.0, num7 / 2.0 + 30.0), new Point3D(num11, 0.0, num7 / 2.0 + 30.0), new Vector3D(0.0, 0.0, 1.0), 15.0, $"Khe hở {steelCoverPlateSpliceConfig_0.Clearance} mm");
			}
			if (steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled)
			{
				double topFlangePlateLength2 = steelCoverPlateSpliceConfig_0.TopFlangePlateLength;
				double topFlangePlateThickness3 = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness;
				UrMpL358hh(meshGeometry3D14, ED9pOgtXHL, new Point3D((0.0 - topFlangePlateLength2) / 2.0, (0.0 - num8) / 2.0, num7 / 2.0 + topFlangePlateThickness3), new Point3D(topFlangePlateLength2 / 2.0, (0.0 - num8) / 2.0, num7 / 2.0 + topFlangePlateThickness3), new Vector3D(0.0, -1.0, 0.0), 40.0, $"L={topFlangePlateLength2} mm");
				UrMpL358hh(meshGeometry3D14, ED9pOgtXHL, new Point3D((0.0 - topFlangePlateLength2) / 2.0, (0.0 - steelCoverPlateSpliceConfig_0.TopFlangePlateWidth) / 2.0, num7 / 2.0 + topFlangePlateThickness3), new Point3D((0.0 - topFlangePlateLength2) / 2.0, steelCoverPlateSpliceConfig_0.TopFlangePlateWidth / 2.0, num7 / 2.0 + topFlangePlateThickness3), new Vector3D(-1.0, 0.0, 0.0), 30.0, $"B={steelCoverPlateSpliceConfig_0.TopFlangePlateWidth} mm");
			}
			if (steelCoverPlateSpliceConfig_0.WebPlatesEnabled)
			{
				double webPlateLength2 = steelCoverPlateSpliceConfig_0.WebPlateLength;
				double num27 = ((steelCoverPlateSpliceConfig_0.WebPlateHeight <= 10.0) ? (num7 - 2.0 * num9 - 20.0) : steelCoverPlateSpliceConfig_0.WebPlateHeight);
				double webPlateOffsetY2 = steelCoverPlateSpliceConfig_0.WebPlateOffsetY;
				UrMpL358hh(meshGeometry3D14, ED9pOgtXHL, new Point3D(webPlateLength2 / 2.0, num10 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness, (0.0 - num27) / 2.0 + webPlateOffsetY2), new Point3D(webPlateLength2 / 2.0, num10 / 2.0 + steelCoverPlateSpliceConfig_0.WebPlateThickness, num27 / 2.0 + webPlateOffsetY2), new Vector3D(1.0, 0.0, 0.0), 35.0, $"H={num27} mm");
			}
			if (steelCoverPlateSpliceConfig_0.TopFlangePlateEnabled && steelCoverPlateSpliceConfig_0.FlangeBoltNumRows == 2)
			{
				double topFlangePlateThickness4 = steelCoverPlateSpliceConfig_0.TopFlangePlateThickness;
				double x = ((list.Count <= 0) ? 0.0 : list[0]);
				UrMpL358hh(meshGeometry3D14, ED9pOgtXHL, new Point3D(x, (0.0 - steelCoverPlateSpliceConfig_0.FlangeBoltGauge) / 2.0, num7 / 2.0 + topFlangePlateThickness4), new Point3D(x, steelCoverPlateSpliceConfig_0.FlangeBoltGauge / 2.0, num7 / 2.0 + topFlangePlateThickness4), new Vector3D(0.0, 0.0, 1.0), 25.0, $"w={steelCoverPlateSpliceConfig_0.FlangeBoltGauge}");
			}
			m4VpoJhqLf.Children.Add(new GeometryModel3D(meshGeometry3D14, material7));
		}
		avHpilITaV();
	}

	private static MaterialGroup L9PdpU04uT(System.Windows.Media.Color color_0)
	{
		return new MaterialGroup
		{
			Children = 
			{
				(System.Windows.Media.Media3D.Material)new DiffuseMaterial(new SolidColorBrush(color_0)),
				(System.Windows.Media.Media3D.Material)new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(45, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0)
			}
		};
	}

	private static void QVadtg7Wdk(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_12)
	{
		double double_13 = Math.Max(2.5, Math.Min(6.0, double_12));
		h0wpU6aKXW(meshGeometry3D_0, point3D_0, point3D_1, double_13);
	}

	private static void n7cdzHHsCg(MeshGeometry3D meshGeometry3D_0, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, MeshGeometry3D? edgeLinesMesh = null)
	{
		wngpVrVT47(meshGeometry3D_0, double_12, double_13, (0.0 - double_15) / 2.0, double_15 / 2.0, double_14 / 2.0 - double_16, double_14 / 2.0, edgeLinesMesh);
		wngpVrVT47(meshGeometry3D_0, double_12, double_13, (0.0 - double_17) / 2.0, double_17 / 2.0, (0.0 - double_14) / 2.0 + double_16, double_14 / 2.0 - double_16, edgeLinesMesh);
		wngpVrVT47(meshGeometry3D_0, double_12, double_13, (0.0 - double_15) / 2.0, double_15 / 2.0, (0.0 - double_14) / 2.0, (0.0 - double_14) / 2.0 + double_16, edgeLinesMesh);
	}

	private static void wngpVrVT47(MeshGeometry3D meshGeometry3D_0, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, MeshGeometry3D? edgeLinesMesh = null)
	{
		Point3D point3D = new Point3D(double_12, double_14, double_16);
		Point3D point3D2 = new Point3D(double_13, double_14, double_16);
		Point3D point3D3 = new Point3D(double_13, double_15, double_16);
		Point3D point3D4 = new Point3D(double_12, double_15, double_16);
		Point3D point3D5 = new Point3D(double_12, double_14, double_17);
		Point3D point3D6 = new Point3D(double_13, double_14, double_17);
		Point3D point3D7 = new Point3D(double_13, double_15, double_17);
		Point3D point3D8 = new Point3D(double_12, double_15, double_17);
		Action<Point3D, Point3D, Point3D, Point3D> action = (Point3D a, Point3D b, Point3D c, Point3D d) =>
		{
			int count = meshGeometry3D_0.Positions.Count;
			meshGeometry3D_0.Positions.Add(a);
			meshGeometry3D_0.Positions.Add(b);
			meshGeometry3D_0.Positions.Add(c);
			meshGeometry3D_0.Positions.Add(d);
			meshGeometry3D_0.TriangleIndices.Add(count);
			meshGeometry3D_0.TriangleIndices.Add(count + 1);
			meshGeometry3D_0.TriangleIndices.Add(count + 2);
			meshGeometry3D_0.TriangleIndices.Add(count);
			meshGeometry3D_0.TriangleIndices.Add(count + 2);
			meshGeometry3D_0.TriangleIndices.Add(count + 3);
		};
		action(point3D, point3D4, point3D3, point3D2);
		action(point3D5, point3D6, point3D7, point3D8);
		action(point3D, point3D2, point3D6, point3D5);
		action(point3D3, point3D4, point3D8, point3D7);
		action(point3D, point3D5, point3D8, point3D4);
		action(point3D2, point3D3, point3D7, point3D6);
		if (edgeLinesMesh != null)
		{
			double double_18 = 0.9;
			h0wpU6aKXW(edgeLinesMesh, point3D, point3D2, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D2, point3D3, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D3, point3D4, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D4, point3D, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D5, point3D6, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D6, point3D7, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D7, point3D8, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D8, point3D5, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D, point3D5, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D2, point3D6, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D3, point3D7, double_18);
			h0wpU6aKXW(edgeLinesMesh, point3D4, point3D8, double_18);
		}
	}

	private static void hOtpnIGQTN(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Vector3D vector3D_0, double double_12, double double_13)
	{
		vector3D_0.Normalize();
		Vector3D vector3D = ((Math.Abs(vector3D_0.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : Vector3D.CrossProduct(vector3D_0, new Vector3D(0.0, 0.0, 1.0)));
		vector3D.Normalize();
		Vector3D vector3D2 = Vector3D.CrossProduct(vector3D_0, vector3D);
		int num = 6;
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < num; i++)
		{
			double num2 = (double)i * 2.0 * Math.PI / (double)num;
			Vector3D vector3D3 = (vector3D * Math.Cos(num2) + vector3D2 * Math.Sin(num2)) * double_12;
			array[i] = point3D_0 + vector3D3;
			array2[i] = point3D_0 + vector3D3 + vector3D_0 * double_13;
		}
		int count = meshGeometry3D_0.Positions.Count;
		for (int j = 0; j < num; j++)
		{
			meshGeometry3D_0.Positions.Add(array[j]);
		}
		for (int k = 0; k < num; k++)
		{
			meshGeometry3D_0.Positions.Add(array2[k]);
		}
		for (int l = 0; l < num; l++)
		{
			int num3 = (l + 1) % num;
			meshGeometry3D_0.TriangleIndices.Add(count + l);
			meshGeometry3D_0.TriangleIndices.Add(count + num3);
			meshGeometry3D_0.TriangleIndices.Add(count + num + num3);
			meshGeometry3D_0.TriangleIndices.Add(count + l);
			meshGeometry3D_0.TriangleIndices.Add(count + num + num3);
			meshGeometry3D_0.TriangleIndices.Add(count + num + l);
		}
		int count2 = meshGeometry3D_0.Positions.Count;
		meshGeometry3D_0.Positions.Add(point3D_0 + vector3D_0 * double_13);
		for (int m = 0; m < num; m++)
		{
			int num4 = (m + 1) % num;
			meshGeometry3D_0.TriangleIndices.Add(count2);
			meshGeometry3D_0.TriangleIndices.Add(count + num + m);
			meshGeometry3D_0.TriangleIndices.Add(count + num + num4);
		}
	}

	private static void d0hpsU3NE6(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Vector3D vector3D_0, double double_12, double double_13, int int_0 = 10)
	{
		if (vector3D_0.Length >= 0.0001)
		{
			vector3D_0.Normalize();
			Vector3D vector3D = ((Math.Abs(vector3D_0.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : Vector3D.CrossProduct(vector3D_0, new Vector3D(0.0, 0.0, 1.0)));
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D_0, vector3D);
			Point3D[] array = new Point3D[int_0];
			Point3D[] array2 = new Point3D[int_0];
			for (int i = 0; i < int_0; i++)
			{
				double num = (double)i * 2.0 * Math.PI / (double)int_0;
				Vector3D vector3D3 = (vector3D * Math.Cos(num) + vector3D2 * Math.Sin(num)) * double_12;
				array[i] = point3D_0 + vector3D3;
				array2[i] = point3D_0 + vector3D3 + vector3D_0 * double_13;
			}
			int count = meshGeometry3D_0.Positions.Count;
			for (int j = 0; j < int_0; j++)
			{
				meshGeometry3D_0.Positions.Add(array[j]);
			}
			for (int k = 0; k < int_0; k++)
			{
				meshGeometry3D_0.Positions.Add(array2[k]);
			}
			for (int l = 0; l < int_0; l++)
			{
				int num2 = (l + 1) % int_0;
				meshGeometry3D_0.TriangleIndices.Add(count + l);
				meshGeometry3D_0.TriangleIndices.Add(count + num2);
				meshGeometry3D_0.TriangleIndices.Add(count + int_0 + num2);
				meshGeometry3D_0.TriangleIndices.Add(count + l);
				meshGeometry3D_0.TriangleIndices.Add(count + int_0 + num2);
				meshGeometry3D_0.TriangleIndices.Add(count + int_0 + l);
			}
		}
	}

	private static void g5apHxtkuj(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Vector3D vector3D_0, double double_12, double double_13 = 8.5, double double_14 = 6.0, double double_15 = 7.5)
	{
		if (vector3D_0.Length >= 0.0001)
		{
			vector3D_0.Normalize();
			hOtpnIGQTN(meshGeometry3D_0, point3D_0, -vector3D_0, double_13 * 1.5, double_14);
			d0hpsU3NE6(meshGeometry3D_0, point3D_0, vector3D_0, double_13 * 0.9, double_12 + double_15 + 2.0);
			Point3D point3D_1 = point3D_0 + vector3D_0 * double_12;
			hOtpnIGQTN(meshGeometry3D_0, point3D_1, vector3D_0, double_13 * 1.5, double_15);
		}
	}

	private static void h0wpU6aKXW(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_12)
	{
		Vector3D vector = point3D_1 - point3D_0;
		if (vector.Length >= 0.0001)
		{
			vector.Normalize();
			Vector3D vector3D = ((Math.Abs(vector.Z) >= 0.9) ? new Vector3D(1.0, 0.0, 0.0) : Vector3D.CrossProduct(vector, new Vector3D(0.0, 0.0, 1.0)));
			vector3D.Normalize();
			Vector3D vector3D2 = Vector3D.CrossProduct(vector, vector3D);
			Vector3D vector3D3 = vector3D * double_12 / 2.0;
			Vector3D vector3D4 = vector3D2 * double_12 / 2.0;
			int count = meshGeometry3D_0.Positions.Count;
			meshGeometry3D_0.Positions.Add(point3D_0 - vector3D3 - vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_0 + vector3D3 - vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_0 + vector3D3 + vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_0 - vector3D3 + vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_1 - vector3D3 - vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_1 + vector3D3 - vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_1 + vector3D3 + vector3D4);
			meshGeometry3D_0.Positions.Add(point3D_1 - vector3D3 + vector3D4);
			int[] array = new int[24]
			{
				0, 1, 5, 0, 5, 4, 1, 2, 6, 1,
				6, 5, 2, 3, 7, 2, 7, 6, 3, 0,
				4, 3, 4, 7
			};
			foreach (int num in array)
			{
				meshGeometry3D_0.TriangleIndices.Add(count + num);
			}
		}
	}

	private static void UrMpL358hh(MeshGeometry3D meshGeometry3D_0, List<ConnectionPreviewDimension> list_3, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_12, string string_0)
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
		h0wpU6aKXW(meshGeometry3D_0, point3D, point3D2, 1.2);
		h0wpU6aKXW(meshGeometry3D_0, point3D_0, point3D + vector3D_0 * 10.0, 0.6);
		h0wpU6aKXW(meshGeometry3D_0, point3D_1, point3D2 + vector3D_0 * 10.0, 0.6);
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
		h0wpU6aKXW(meshGeometry3D_0, point3D - vector3D2 * 7.0, point3D + vector3D2 * 7.0, 1.5);
		h0wpU6aKXW(meshGeometry3D_0, point3D2 - vector3D2 * 7.0, point3D2 + vector3D2 * 7.0, 1.5);
		Point3D point3D3 = new Point3D((point3D.X + point3D2.X) / 2.0, (point3D.Y + point3D2.Y) / 2.0, (point3D.Z + point3D2.Z) / 2.0);
		list_3.Add(new ConnectionPreviewDimension
		{
			Point3D = point3D3,
			P1 = point3D,
			P2 = point3D2,
			OffsetDir = vector3D_0,
			Text = string_0
		});
	}

	public static System.Windows.Point? DJ5pCZPchH(Point3D point3D_0, object object_5, double double_12, double double_13)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_5 == null || double_12 <= 0.0 || !(double_13 > 0.0))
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
				double num4 = num3 * (double_13 / double_12);
				double num5 = (num / num3 + 0.5) * double_12;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_13;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private void avHpilITaV()
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || aIhpEMTErl == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		rH9peOg52C((Canvas)PreviewCanvas);
		if (!(((System.Windows.Controls.Primitives.ToggleButton)ShowDimensionsCheckBox)?.IsChecked ?? true))
		{
			return;
		}
		double double_ = ((FrameworkElement)ViewportContainer)?.ActualWidth ?? 800.0;
		double double_2 = ((FrameworkElement)ViewportContainer)?.ActualHeight ?? 600.0;
		foreach (ConnectionPreviewDimension item in ED9pOgtXHL)
		{
			System.Windows.Point? val = DJ5pCZPchH(item.Point3D, aIhpEMTErl, double_, double_2);
			if (val.HasValue)
			{
				TextBlock child = new TextBlock
				{
					Text = item.Text,
					FontSize = 10.5,
					FontWeight = FontWeights.Bold,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 15, 23, 42)),
					Padding = new Thickness(4.0, 1.5, 4.0, 1.5)
				};
				Border border = new Border
				{
					Child = child,
					BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 130, 246)),
					BorderThickness = new Thickness(1.0),
					CornerRadius = new CornerRadius(3.0)
				};
				border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Point value = val.Value;
				double x = value.X;
				Size desiredSize = border.DesiredSize;
				Canvas.SetLeft(border, x - desiredSize.Width / 2.0);
				value = val.Value;
				double y = value.Y;
				desiredSize = border.DesiredSize;
				Canvas.SetTop(border, y - desiredSize.Height / 2.0);
				((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(border);
			}
		}
	}

	private void rH9peOg52C(Canvas canvas_0)
	{
		StackPanel kKrTkYWn0pQ = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = kKrTkYWn0pQ,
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
			kKrTkYWn0pQ.Children.Add(stackPanel);
		};
		string text = ((nnvphCkgv1 != null) ? $"{((Element)nnvphCkgv1).Name} (ID: {((Element)nnvphCkgv1).Id.bqynAg4Pog4()})" : "Cấu kiện 1");
		string arg = $"H={Math.Round(N7YpQcJKkr)} × B={Math.Round(CUIp6al9Dp)} (tf={fiuprapgYu}, tw={SkZpXmJJZ7})";
		action("Cấu kiện 1: " + text, arg, System.Windows.Media.Color.FromRgb(37, 99, 235));
		string text2 = ((KhhpweSjcG == null) ? "Cấu kiện 2" : $"{((Element)KhhpweSjcG).Name} (ID: {((Element)KhhpweSjcG).Id.bqynAg4Pog4()})");
		string arg2 = $"H={Math.Round(TYEp0BI6gY)} × B={Math.Round(Nkdp2kkL15)} (tf={F2wpf1OSp4}, tw={il8pIMcjhd})";
		action("Cấu kiện 2: " + text2, arg2, System.Windows.Media.Color.FromRgb(220, 38, 38));
		action("Bản kẹp nối (4 tấm)", "2 Cánh + 2 Bụng", System.Windows.Media.Color.FromRgb(34, 197, 94));
		SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = RgYdyiLBIL();
		if (steelCoverPlateSpliceConfig.InnerFlangePlatesEnabled)
		{
			action("Bản kẹp trong cánh (4 tấm)", $"t={steelCoverPlateSpliceConfig.InnerFlangePlateThickness} w={steelCoverPlateSpliceConfig.InnerFlangePlateWidth}", System.Windows.Media.Color.FromRgb(234, 179, 8));
		}
		if (steelCoverPlateSpliceConfig.FlangeConnectionType != "Welded" || steelCoverPlateSpliceConfig.WebConnectionType != "Welded")
		{
			action("Bu lông liên kết", steelCoverPlateSpliceConfig.FlangeBoltDiameter + " " + steelCoverPlateSpliceConfig.FlangeBoltType, System.Windows.Media.Color.FromRgb(245, 158, 11));
		}
		if (steelCoverPlateSpliceConfig.FlangeConnectionType == "Welded" || steelCoverPlateSpliceConfig.FlangeConnectionType == "Both" || steelCoverPlateSpliceConfig.WebConnectionType == "Welded" || steelCoverPlateSpliceConfig.WebConnectionType == "Both")
		{
			double value = Math.Max(steelCoverPlateSpliceConfig.FlangeWeldSize, steelCoverPlateSpliceConfig.WebWeldSize);
			action("Đường hàn góc liên kết", $"aw={value} mm", System.Windows.Media.Color.FromRgb(217, 70, 239));
		}
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	private void xXtplTvlBe(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Catp7kQp1B = true;
		yOJpuwK1ib = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
	}

	private void kK8pMpr64V(object sender, MouseButtonEventArgs e)
	{
		Catp7kQp1B = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
	}

	private void XYZp9MVmVk(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		XBmp1mZYFM = true;
		yOJpuwK1ib = e.GetPosition((IInputElement)ViewportContainer);
		((UIElement)ViewportContainer).CaptureMouse();
	}

	private void ve2pxF17o6(object sender, MouseButtonEventArgs e)
	{
		XBmp1mZYFM = false;
		((UIElement)ViewportContainer).ReleaseMouseCapture();
	}

	private void ISEpmP8DlS(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!Catp7kQp1B && !XBmp1mZYFM)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)ViewportContainer);
		Vector val = position - yOJpuwK1ib;
		yOJpuwK1ib = position;
		if (!Catp7kQp1B)
		{
			if (XBmp1mZYFM)
			{
				uYxp857HMX += val.X;
				Qksp5alVkG += val.Y;
				ssedYDr1e7();
			}
			return;
		}
		uqOpyD2R8C += val.X * 0.5;
		LCBpS6VXeN -= val.Y * 0.5;
		if (LCBpS6VXeN > 89.0)
		{
			LCBpS6VXeN = 89.0;
		}
		if (!(LCBpS6VXeN >= -89.0))
		{
			LCBpS6VXeN = -89.0;
		}
		ssedYDr1e7();
	}

	private void LPgpjUPepc(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			tn3pWN2pRU /= 1.15;
		}
		else
		{
			tn3pWN2pRU *= 1.15;
		}
		if (!(tn3pWN2pRU >= 0.2))
		{
			tn3pWN2pRU = 0.2;
		}
		if (tn3pWN2pRU > 5.0)
		{
			tn3pWN2pRU = 5.0;
		}
		ssedYDr1e7();
	}

	private void QI9pNt6aJE(object sender, RoutedEventArgs e)
	{
		uqOpyD2R8C = 45.0;
		LCBpS6VXeN = 30.0;
		uYxp857HMX = 0.0;
		Qksp5alVkG = 0.0;
		ssedYDr1e7();
	}

	private void UH3pcS7HY2(object sender, RoutedEventArgs e)
	{
		uqOpyD2R8C = 0.0;
		LCBpS6VXeN = 0.0;
		uYxp857HMX = 0.0;
		Qksp5alVkG = 0.0;
		ssedYDr1e7();
	}

	private void TOdpTpw93H(object sender, RoutedEventArgs e)
	{
		uqOpyD2R8C = 0.0;
		LCBpS6VXeN = 89.0;
		uYxp857HMX = 0.0;
		Qksp5alVkG = 0.0;
		ssedYDr1e7();
	}

	private void SuWp388xWq(object sender, RoutedEventArgs e)
	{
		uqOpyD2R8C = 90.0;
		LCBpS6VXeN = 0.0;
		uYxp857HMX = 0.0;
		Qksp5alVkG = 0.0;
		ssedYDr1e7();
	}

	private void pg7pZF8HNX(object sender, RoutedEventArgs e)
	{
		uqOpyD2R8C = 45.0;
		LCBpS6VXeN = 30.0;
		tn3pWN2pRU = 1.0;
		uYxp857HMX = 0.0;
		Qksp5alVkG = 0.0;
		if (TransparencySlider != null)
		{
			((RangeBase)TransparencySlider).Value = 0.0;
		}
		ssedYDr1e7();
	}

	private void AyVpP7JdUc(object sender, RoutedEventArgs e)
	{
		SteelCoverPlateSpliceConfig MrITkzsNxhK = RgYdyiLBIL();
		Document jh7Tkp0nHrt = PIGpv38mnC.ActiveUIDocument.Document;
		SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = SteelCoverPlateSpliceStorage.vBITHwyfRX0((Element)nnvphCkgv1, ((Element)KhhpweSjcG).Id.bqynAg4Pog4().ToString());
		object obj;
		if (steelCoverPlateSpliceConfig == null)
		{
			obj = null;
		}
		else
		{
			obj = steelCoverPlateSpliceConfig.CreatedHandles;
			if (obj != null)
			{
				goto IL_0069;
			}
		}
		obj = new List<string>();
		goto IL_0069;
		IL_0069:
		List<string> PgHTAVWphtv = (List<string>)obj;
		gTKpB64yR6.fjITn0pfoL((UIApplication app) =>
		{
			if (!SteelCoverPlateSpliceService.cWJsMZAEyZH(jh7Tkp0nHrt, (Element)nnvphCkgv1, (Element)KhhpweSjcG, MrITkzsNxhK, PgHTAVWphtv, out var list_))
			{
				TaskDialog.Show("Lỗi Dựng Hình", (!string.IsNullOrEmpty(SteelCoverPlateSpliceService.LastErrorMessage)) ? SteelCoverPlateSpliceService.LastErrorMessage : "Không thể dựng liên kết.");
			}
			else
			{
				TaskDialog.Show("HT-Structural", $"Dựng liên kết nối bản kẹp thành công ({list_.Count} đối tượng thép).");
			}
		});
		BukpG2RMbJ.Raise();
	}

	private void cGopRUOtI3(object sender, RoutedEventArgs e)
	{
		SteelCoverPlateSpliceConfig W8XTAHjnhqV = RgYdyiLBIL();
		Hide();
		try
		{
			SelectionPromptBanner.Show("Dựng Nối Bản Kẹp Hàng Loạt", "Quét chọn các cặp dầm / cột thép cần tạo liên kết nối...");
			IList<Autodesk.Revit.DB.Reference> list = PIGpv38mnC.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Quét chọn các cấu kiện dầm/cột cần tạo liên kết");
			if (list == null || list.Count < 2)
			{
				TaskDialog.Show("HT-Structural", "Vui lòng chọn ít nhất 2 cấu kiện để tạo liên kết.");
				return;
			}
			Document rM4TAUNKDOF = PIGpv38mnC.ActiveUIDocument.Document;
			List<FamilyInstance> MioTALboBxe = (from r in list
				select rM4TAUNKDOF.GetElement(r) as FamilyInstance into m
				where m != null
				select m).ToList();
			gTKpB64yR6.fjITn0pfoL((UIApplication app) =>
			{
				int num = 0;
				for (int i = 0; i < MioTALboBxe.Count; i++)
				{
					for (int j = i + 1; j < MioTALboBxe.Count; j++)
					{
						FamilyInstance familyInstance = MioTALboBxe[i];
						FamilyInstance familyInstance2 = MioTALboBxe[j];
						if (familyInstance == null || familyInstance2 == null)
						{
							continue;
						}
						List<Solid> list_ = SteelCoverPlateSpliceService.fissMDrp7SO(familyInstance);
						List<Solid> list_2 = SteelCoverPlateSpliceService.fissMDrp7SO(familyInstance2);
						if (!SteelCoverPlateSpliceService.rNPsMvLXyLN(familyInstance, list_, out var xyz_, out var xyz_2, out var xyz_3, out var double_) || !SteelCoverPlateSpliceService.rNPsMvLXyLN(familyInstance2, list_2, out var xyz_4, out var xyz_5, out xyz_3, out double_))
						{
							continue;
						}
						XYZ source = SteelCoverPlateSpliceService.QF8sMBQgdg9(xyz_, xyz_2, xyz_4, xyz_5);
						double num2 = Math.Min(xyz_.DistanceTo(source), xyz_2.DistanceTo(source));
						double num3 = Math.Min(xyz_4.DistanceTo(source), xyz_5.DistanceTo(source));
						if (!(num2 < 1.5) || !(num3 < 1.5))
						{
							continue;
						}
						SteelCoverPlateSpliceConfig? steelCoverPlateSpliceConfig = SteelCoverPlateSpliceStorage.vBITHwyfRX0(familyInstance, familyInstance2.Id.bqynAg4Pog4().ToString());
						object obj;
						if (steelCoverPlateSpliceConfig == null)
						{
							obj = null;
						}
						else
						{
							obj = steelCoverPlateSpliceConfig.CreatedHandles;
							if (obj != null)
							{
								goto IL_00d1;
							}
						}
						obj = new List<string>();
						goto IL_00d1;
						IL_00d1:
						List<string> list_3 = (List<string>)obj;
						if (SteelCoverPlateSpliceService.cWJsMZAEyZH(rM4TAUNKDOF, familyInstance, familyInstance2, W8XTAHjnhqV, list_3, out var _))
						{
							num++;
						}
					}
				}
				TaskDialog.Show("HT-Structural", $"Đã hoàn thành dựng hàng loạt {num} mối nối bản kẹp.");
			});
			BukpG2RMbJ.Raise();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi khi dung hang loat: ", ex2);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void NrgpJw8G46(object sender, RoutedEventArgs e)
	{
		Hide();
		try
		{
			SelectionPromptBanner.Show("Sao Chép Mẫu Mối Nối", "Chọn 1 cấu kiện đã có liên kết nối bản kẹp để sao chép thông số...");
			Autodesk.Revit.DB.Reference reference = PIGpv38mnC.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new CoverPlateSpliceMemberSelectionFilter(), "Chọn cấu kiện có liên kết nối bản kẹp");
			if (reference != null)
			{
				SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = SteelCoverPlateSpliceStorage.vBITHwyfRX0(PIGpv38mnC.ActiveUIDocument.Document.GetElement(reference), "");
				if (steelCoverPlateSpliceConfig == null)
				{
					TaskDialog.Show("HT-Structural", "Cấu kiện được chọn chưa có dữ liệu lưu trữ liên kết nối bản kẹp.");
					return;
				}
				PJ9dSB89Ed(steelCoverPlateSpliceConfig);
				ssedYDr1e7();
				TaskDialog.Show("HT-Structural", "Đã nạp thành công thông số từ mối nối được chọn.");
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			LogHelper.dJPnYzDI6v1("Loi khi sao chep mau: ", ex2);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void tUbpD9sDlG(object sender, RoutedEventArgs e)
	{
		zEcdX7q945();
	}

	private void HATpbqXeAT(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool G1Im1QhgwwP0m2XnZvNe()
	{
		return LgqRpmhghkLvPLuPIqdB == null;
	}
}
