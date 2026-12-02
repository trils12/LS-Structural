using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace HtStructural.Addin.Features.Modeling.SteelConnection.FrontPlateSplice;

public partial class SteelFrontPlateSpliceWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera g2vnU1rW1vF;
	private readonly UIApplication XOanU3yQhle;

	private readonly SteelFrontPlateSpliceHandler KjUnUZNg3o2;

	private readonly ExternalEvent KPinUPnK8uV;

	private object stHnURGmXH3;

	private object kTrnUJ0eTE7;

	private double hqjnUD51JXs = 300.0;

	private double DmRnUb6E685 = 150.0;

	private double WCynUvYMOi0 = 10.0;

	private double n1ynUB5p31F = 6.0;

	private double WI6nUGfrUU8 = 300.0;

	private double a17nUhC4MUS = 150.0;

	private double KD1nUw492BK = 10.0;

	private double GBynUQg0hsH = 6.0;

	private double HF3nU6CeSKH = 45.0;

	private double RPmnUrFE0D4 = 30.0;

	private double DRPnUXJJX3S = 1.0;

	private double fCvnU04XKKY;

	private double vRlnU2nQdso;

	private Point CIynUfn4E6c;

	private bool f7GnUIYh9ru;

	private bool tuPnUydoTo3;

	private readonly List<ConnectionPreviewDimension> dqZnUShpQbs = new List<ConnectionPreviewDimension>();

	private bool Mp5nUWPgBgJ;

	private bool phWnU8F7aLt;

	private List<Solid> gbRnU5Gn8Pj = new List<Solid>();

	private List<Solid> WcGnUuy6x3I = new List<Solid>();

	private bool arqnUOqgBAa;

	private static object VYatSXhaLeq7RUJoom3r;

	public SteelFrontPlateSpliceWindow(UIApplication uiapplication_1, SteelFrontPlateSpliceHandler steelFrontPlateSpliceHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0, FamilyInstance familyInstance_1)
	{
		InitializeComponent();
		XOanU3yQhle = uiapplication_1;
		KjUnUZNg3o2 = steelFrontPlateSpliceHandler_1;
		KPinUPnK8uV = externalEvent_1;
		stHnURGmXH3 = familyInstance_0;
		kTrnUJ0eTE7 = familyInstance_1;
		jPxnHvM7LdR();
		LoadPresets();
		SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig = SteelFrontPlateSpliceConfigStorage.hB9THDKxeQ8();
		if (steelFrontPlateSpliceConfig == null)
		{
			SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_ = new SteelFrontPlateSpliceConfig();
			jJYnH64n4m3(steelFrontPlateSpliceConfig_);
		}
		else
		{
			jJYnH64n4m3(steelFrontPlateSpliceConfig);
		}
		Mp5nUWPgBgJ = true;
		pvhnH0NgiKS();
		C2FnHuO1f8P();
	}

	private void jPxnHvM7LdR()
	{
		try
		{
			if (stHnURGmXH3 == null || kTrnUJ0eTE7 == null)
			{
				return;
			}
			gbRnU5Gn8Pj = SteelFrontPlateSpliceService.LqPsMxU1lgo((Element)stHnURGmXH3);
			WcGnUuy6x3I = SteelFrontPlateSpliceService.LqPsMxU1lgo((Element)kTrnUJ0eTE7);
			string name = ((Element)stHnURGmXH3).Name;
			if (((FamilyInstance)stHnURGmXH3).Symbol != null && ((FamilyInstance)stHnURGmXH3).Symbol.Family != null)
			{
				name = ((FamilyInstance)stHnURGmXH3).Symbol.Family.Name;
			}
			string name2 = ((Element)kTrnUJ0eTE7).Name;
			if (((FamilyInstance)kTrnUJ0eTE7).Symbol != null && ((FamilyInstance)kTrnUJ0eTE7).Symbol.Family != null)
			{
				name2 = ((FamilyInstance)kTrnUJ0eTE7).Symbol.Family.Name;
			}
			if (Beam1NameTextBlock != null)
			{
				Beam1NameTextBlock.Text = $"Dầm 1: {name} (ID: {((Element)stHnURGmXH3).Id.bqynAg4Pog4()})";
			}
			if (Beam2NameTextBlock != null)
			{
				Beam2NameTextBlock.Text = $"Dầm 2: {name2} (ID: {((Element)kTrnUJ0eTE7).Id.bqynAg4Pog4()})";
			}
			if (!(SteelFrontPlateSpliceService.Xp0sMCEX95t(stHnURGmXH3, gbRnU5Gn8Pj, out var xyz_, out var xyz_2, out var _, out var _) & SteelFrontPlateSpliceService.Xp0sMCEX95t(kTrnUJ0eTE7, WcGnUuy6x3I, out var xyz_4, out var xyz_5, out var _, out var _)))
			{
				(hqjnUD51JXs, DmRnUb6E685, WCynUvYMOi0, n1ynUB5p31F, _) = SteelFrontPlateSpliceService.suYslptO2rS((Element?)stHnURGmXH3, ((FamilyInstance)stHnURGmXH3).Symbol);
				(WI6nUGfrUU8, a17nUhC4MUS, KD1nUw492BK, GBynUQg0hsH, _) = SteelFrontPlateSpliceService.suYslptO2rS((Element?)kTrnUJ0eTE7, ((FamilyInstance)kTrnUJ0eTE7).Symbol);
			}
			else
			{
				XYZ source = SteelFrontPlateSpliceService.iinsMHZqLEM(xyz_, xyz_2, xyz_4, xyz_5);
				XYZ xYZ = ((xyz_.DistanceTo(source) >= xyz_2.DistanceTo(source)) ? xyz_2 : xyz_);
				XYZ xYZ2 = (((xYZ != xyz_) ? xyz_ : xyz_2) - xYZ).Normalize();
				XYZ xYZ3 = ((xyz_4.DistanceTo(source) >= xyz_5.DistanceTo(source)) ? xyz_5 : xyz_4);
				XYZ xYZ4 = (((xYZ3 != xyz_4) ? xyz_4 : xyz_5) - xYZ3).Normalize();
				(double, double, double, double, double) tuple3 = SteelFrontPlateSpliceService.dq2sM9lwAH5(stHnURGmXH3, xYZ, xYZ2);
				hqjnUD51JXs = tuple3.Item1;
				DmRnUb6E685 = tuple3.Item2;
				WCynUvYMOi0 = tuple3.Item3;
				n1ynUB5p31F = tuple3.Item4;
				(double, double, double, double, double) tuple4 = SteelFrontPlateSpliceService.dq2sM9lwAH5(kTrnUJ0eTE7, xYZ3, xYZ4);
				WI6nUGfrUU8 = tuple4.Item1;
				a17nUhC4MUS = tuple4.Item2;
				KD1nUw492BK = tuple4.Item3;
				GBynUQg0hsH = tuple4.Item4;
				double num = 0.0 - Math.Asin(xYZ2.Z);
				double num2 = 0.0 - Math.Asin(xYZ4.Z);
				double value = num * 180.0 / Math.PI;
				double value2 = num2 * 180.0 / Math.PI;
				double value3 = Math.Tan(num) * 100.0;
				double value4 = Math.Tan(num2) * 100.0;
				double value5 = Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ2.DotProduct(xYZ4)))) * 180.0 / Math.PI;
				if (Beam1SlopeTextBlock != null)
				{
					Beam1SlopeTextBlock.Text = $"Độ dốc Dầm 1: {value3:F1}% ({value:F2}°)";
				}
				if (Beam2SlopeTextBlock != null)
				{
					Beam2SlopeTextBlock.Text = $"Độ dốc Dầm 2: {value4:F1}% ({value2:F2}°)";
				}
				if (JointAngleTextBlock != null)
				{
					JointAngleTextBlock.Text = $"Góc kẹp đỉnh dầm/kèo: {value5:F2}°";
				}
			}
			SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig = SteelFrontPlateSpliceConfigStorage.RpATHZRxKWA((Element)stHnURGmXH3, ((Element)kTrnUJ0eTE7).Id.bqynAg4Pog4().ToString());
			if (steelFrontPlateSpliceConfig == null)
			{
				double num3 = Math.Max(hqjnUD51JXs, WI6nUGfrUU8);
				double num4 = Math.Max(DmRnUb6E685, a17nUhC4MUS);
				if (!(num3 <= 50.0) && PlateHeightTextBox != null && (string.IsNullOrEmpty(((System.Windows.Controls.TextBox)PlateHeightTextBox).Text) || ((System.Windows.Controls.TextBox)PlateHeightTextBox).Text == "495" || ((System.Windows.Controls.TextBox)PlateHeightTextBox).Text == "500"))
				{
					((System.Windows.Controls.TextBox)PlateHeightTextBox).Text = Math.Round(num3).ToString();
				}
				if (num4 > 50.0 && PlateWidthTextBox != null && (string.IsNullOrEmpty(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text) || ((System.Windows.Controls.TextBox)PlateWidthTextBox).Text == "490" || ((System.Windows.Controls.TextBox)PlateWidthTextBox).Text == "220"))
				{
					((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = Math.Round(num4 + 20.0).ToString();
				}
			}
			else
			{
				jJYnH64n4m3(steelFrontPlateSpliceConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc tiet dien damben window: ", ex);
		}
	}

	public void MrQnHBJl0mM()
	{
		Hide();
		try
		{
			SelectionPromptBanner.Show("Mặt Bích Đối Đầu", "Chon dam thep 1 (Structural Framing)...");
			Autodesk.Revit.DB.Reference reference = XOanU3yQhle.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon dam thep 1");
			if (reference != null)
			{
				stHnURGmXH3 = XOanU3yQhle.ActiveUIDocument.Document.GetElement(reference) as FamilyInstance;
			}
			SelectionPromptBanner.Show("Mặt Bích Đối Đầu", "Chon dam thep 2 (Structural Framing)...");
			Autodesk.Revit.DB.Reference reference2 = XOanU3yQhle.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon dam thep 2 doi dau");
			if (reference2 != null)
			{
				kTrnUJ0eTE7 = XOanU3yQhle.ActiveUIDocument.Document.GetElement(reference2) as FamilyInstance;
			}
			jPxnHvM7LdR();
			C2FnHuO1f8P();
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Nguoi dung huy chon hoac loi chon: " + ex.Message);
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
			((Selector)PresetComboBox).SelectionChanged -= exvnHGDPhch;
			((ItemsControl)PresetComboBox).Items.Clear();
			string path = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelFrontPlateSplice");
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			string[] files = Directory.GetFiles(path, "*.json");
			for (int i = 0; i < files.Length; i++)
			{
				string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(files[i]);
				((ItemsControl)PresetComboBox).Items.Add(fileNameWithoutExtension);
			}
			((Selector)PresetComboBox).SelectionChanged += exvnHGDPhch;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc Presets: ", ex);
		}
	}

	private void exvnHGDPhch(object sender, SelectionChangedEventArgs e)
	{
		if (PresetComboBox == null || ((Selector)PresetComboBox).SelectedItem == null)
		{
			return;
		}
		string text = ((Selector)PresetComboBox).SelectedItem.ToString();
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelFrontPlateSplice", text + ".json");
			if (File.Exists(path))
			{
				SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig = JsonConvert.DeserializeObject<SteelFrontPlateSpliceConfig>(File.ReadAllText(path, Encoding.UTF8));
				if (steelFrontPlateSpliceConfig != null)
				{
					jJYnH64n4m3(steelFrontPlateSpliceConfig);
					C2FnHuO1f8P();
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load preset: ", ex);
		}
	}

	private void r0AnHhrQiDU(object sender, RoutedEventArgs e)
	{
		string text = NewPresetNameTextBox.Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				SteelFrontPlateSpliceConfig value = darnHQc7t4b();
				string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
				string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelFrontPlateSplice", text + ".json");
				string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
				File.WriteAllText(path, contents, Encoding.UTF8);
				LoadPresets();
				((Selector)PresetComboBox).SelectedItem = text;
				NewPresetNameTextBox.Text = "";
				MessageBox.Show("Da luu mau thiet lap '" + text + "' thanh cong.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi luu preset: ", ex);
				return;
			}
		}
		MessageBox.Show("Vui long nhap ten mau thiet lap can luu.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void CZjnHwiXPqI(object sender, RoutedEventArgs e)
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
				string path = System.IO.Path.Combine(folderPath, "HtStructural", "Presets", "SteelFrontPlateSplice", text + ".json");
				if (File.Exists(path))
				{
					File.Delete(path);
				}
				LoadPresets();
				C2FnHuO1f8P();
				return;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi xoa preset: ", ex);
				return;
			}
		}
		MessageBox.Show("Vui long chon mau thiet lap can xoa.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private SteelFrontPlateSpliceConfig darnHQc7t4b()
	{
		SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig = new SteelFrontPlateSpliceConfig();
		object obj = stHnURGmXH3;
		object obj2;
		if (obj != null)
		{
			ElementId id = ((Element)obj).Id;
			if ((object)id != null)
			{
				obj2 = id.bqynAg4Pog4().ToString();
				if (obj2 != null)
				{
					goto IL_0031;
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
		obj2 = "";
		goto IL_0031;
		IL_02f7:
		object obj3;
		steelFrontPlateSpliceConfig.BoltAssembly = (string)obj3;
		steelFrontPlateSpliceConfig.IsInverted = ((System.Windows.Controls.Primitives.ToggleButton)BoltInvertedCheckBox)?.IsChecked == true;
		steelFrontPlateSpliceConfig.BoltNumPerSide = ((BoltNumPerSideTextBox == null || !int.TryParse(((System.Windows.Controls.TextBox)BoltNumPerSideTextBox).Text, out var result)) ? 1 : result);
		steelFrontPlateSpliceConfig.BoltGauge = ((BoltGaugeTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text, out var result2)) ? result2 : 120.0);
		steelFrontPlateSpliceConfig.BoltIntermediate = ((BoltIntermediateTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)BoltIntermediateTextBox).Text, out var result3)) ? result3 : 50.0);
		object obj4;
		if (BoltDistanceFromComboBox == null || !(((Selector)BoltDistanceFromComboBox).SelectedItem is ComboBoxItem { Tag: var tag }))
		{
			obj4 = "Top";
		}
		else
		{
			if (tag == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = tag.ToString();
				if (obj4 != null)
				{
					goto IL_03a2;
				}
			}
			obj4 = "Top";
		}
		goto IL_03a2;
		IL_03a2:
		steelFrontPlateSpliceConfig.BoltDistanceFrom = (string)obj4;
		steelFrontPlateSpliceConfig.BoltDistToPrevious = ((System.Windows.Controls.Primitives.ToggleButton)BoltDistToPreviousCheckBox)?.IsChecked ?? true;
		steelFrontPlateSpliceConfig.BoltGroup1Lines = ((Group1LinesTextBox != null && int.TryParse(Group1LinesTextBox.Text, out var result4)) ? result4 : 2);
		steelFrontPlateSpliceConfig.BoltGroup1Start = ((Group1StartTextBox != null && double.TryParse(Group1StartTextBox.Text, out var result5)) ? result5 : 60.0);
		steelFrontPlateSpliceConfig.BoltGroup1Interm = ((Group1IntermTextBox != null && double.TryParse(Group1IntermTextBox.Text, out var result6)) ? result6 : 345.0);
		steelFrontPlateSpliceConfig.BoltGroup2Lines = ((Group2LinesTextBox != null && int.TryParse(Group2LinesTextBox.Text, out var result7)) ? result7 : 0);
		steelFrontPlateSpliceConfig.BoltGroup2Start = ((Group2StartTextBox != null && double.TryParse(Group2StartTextBox.Text, out var result8)) ? result8 : 60.0);
		steelFrontPlateSpliceConfig.BoltGroup2Interm = ((Group2IntermTextBox != null && double.TryParse(Group2IntermTextBox.Text, out var result9)) ? result9 : 345.0);
		steelFrontPlateSpliceConfig.BoltGroup3Lines = ((Group3LinesTextBox != null && int.TryParse(Group3LinesTextBox.Text, out var result10)) ? result10 : 0);
		steelFrontPlateSpliceConfig.BoltGroup3Start = ((Group3StartTextBox != null && double.TryParse(Group3StartTextBox.Text, out var result11)) ? result11 : 60.0);
		steelFrontPlateSpliceConfig.BoltGroup3Interm = ((Group3IntermTextBox != null && double.TryParse(Group3IntermTextBox.Text, out var result12)) ? result12 : 345.0);
		object boltSpacingsTopTextBox = BoltSpacingsTopTextBox;
		object obj5;
		if (boltSpacingsTopTextBox != null)
		{
			obj5 = ((System.Windows.Controls.TextBox)boltSpacingsTopTextBox).Text;
			if (obj5 != null)
			{
				goto IL_052e;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "60";
		goto IL_052e;
		IL_052e:
		steelFrontPlateSpliceConfig.BoltSpacingsTop = (string)obj5;
		object boltSpacingsBottomTextBox = BoltSpacingsBottomTextBox;
		object obj6;
		if (boltSpacingsBottomTextBox != null)
		{
			obj6 = ((System.Windows.Controls.TextBox)boltSpacingsBottomTextBox).Text;
			if (obj6 != null)
			{
				goto IL_054f;
			}
		}
		else
		{
			obj6 = null;
		}
		obj6 = "60";
		goto IL_054f;
		IL_0177:
		object obj7;
		steelFrontPlateSpliceConfig.PlateDimensionsType = (string)obj7;
		steelFrontPlateSpliceConfig.PlateWidth = ((PlateWidthTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)PlateWidthTextBox).Text, out var result13)) ? 490.0 : result13);
		steelFrontPlateSpliceConfig.PlateHeight = ((PlateHeightTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)PlateHeightTextBox).Text, out var result14)) ? result14 : 495.0);
		steelFrontPlateSpliceConfig.ProjectionTop = ((ProjTopTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)ProjTopTextBox).Text, out var result15)) ? result15 : 8.0);
		steelFrontPlateSpliceConfig.ProjectionBottom = ((ProjBotTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)ProjBotTextBox).Text, out var result16)) ? result16 : 8.0);
		steelFrontPlateSpliceConfig.ProjectionLeft = ((ProjLeftTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)ProjLeftTextBox).Text, out var result17)) ? 15.0 : result17);
		steelFrontPlateSpliceConfig.ProjectionRight = ((ProjRightTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)ProjRightTextBox).Text, out var result18)) ? result18 : 15.0);
		object obj8;
		if (BoltDiameterComboBox == null || !(((Selector)BoltDiameterComboBox).SelectedItem is ComboBoxItem { Content: var content }))
		{
			obj8 = "M20";
		}
		else
		{
			if (content == null)
			{
				obj8 = null;
			}
			else
			{
				obj8 = content.ToString();
				if (obj8 != null)
				{
					goto IL_025e;
				}
			}
			obj8 = "M20";
		}
		goto IL_025e;
		IL_0109:
		object obj9;
		steelFrontPlateSpliceConfig.AlignmentMode = (string)obj9;
		steelFrontPlateSpliceConfig.IsCutGeometry = ((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox)?.IsChecked ?? true;
		steelFrontPlateSpliceConfig.PlateThickness = ((PlateThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text, out var result19)) ? result19 : 15.0);
		if (PlateDimensionTypeComboBox == null || !(((Selector)PlateDimensionTypeComboBox).SelectedItem is ComboBoxItem { Tag: var tag2 }))
		{
			obj7 = "Total - centered";
		}
		else
		{
			if (tag2 == null)
			{
				obj7 = null;
			}
			else
			{
				obj7 = tag2.ToString();
				if (obj7 != null)
				{
					goto IL_0177;
				}
			}
			obj7 = "Total - centered";
		}
		goto IL_0177;
		IL_0031:
		steelFrontPlateSpliceConfig.Beam1Id = (string)obj2;
		object obj10 = kTrnUJ0eTE7;
		object obj11;
		if (obj10 != null)
		{
			ElementId id2 = ((Element)obj10).Id;
			if ((object)id2 == null)
			{
				obj11 = null;
			}
			else
			{
				obj11 = id2.bqynAg4Pog4().ToString();
				if (obj11 != null)
				{
					goto IL_0056;
				}
			}
		}
		else
		{
			obj11 = null;
		}
		obj11 = "";
		goto IL_0056;
		IL_028b:
		object obj12;
		steelFrontPlateSpliceConfig.BoltType = (string)obj12;
		object obj13;
		if (BoltGradeComboBox != null && ((Selector)BoltGradeComboBox).SelectedItem is ComboBoxItem { Content: var content2 })
		{
			if (content2 == null)
			{
				obj13 = null;
			}
			else
			{
				obj13 = content2.ToString();
				if (obj13 != null)
				{
					goto IL_02cb;
				}
			}
			obj13 = "10.9";
		}
		else
		{
			obj13 = "10.9";
		}
		goto IL_02cb;
		IL_054f:
		steelFrontPlateSpliceConfig.BoltSpacingsBottom = (string)obj6;
		object boltSpacingsInsideTextBox = BoltSpacingsInsideTextBox;
		object obj14;
		if (boltSpacingsInsideTextBox != null)
		{
			obj14 = ((System.Windows.Controls.TextBox)boltSpacingsInsideTextBox).Text;
			if (obj14 != null)
			{
				goto IL_0570;
			}
		}
		else
		{
			obj14 = null;
		}
		obj14 = "100 150 100";
		goto IL_0570;
		IL_00c4:
		object obj15;
		steelFrontPlateSpliceConfig.Orientation = (string)obj15;
		steelFrontPlateSpliceConfig.CorrectionAngle = ((CorrectionAngleTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)CorrectionAngleTextBox).Text, out var result20)) ? result20 : 0.0);
		if (AlignmentModeComboBox == null || !(((Selector)AlignmentModeComboBox).SelectedItem is ComboBoxItem { Tag: var tag3 }))
		{
			obj9 = "TopFlange";
		}
		else
		{
			if (tag3 == null)
			{
				obj9 = null;
			}
			else
			{
				obj9 = tag3.ToString();
				if (obj9 != null)
				{
					goto IL_0109;
				}
			}
			obj9 = "TopFlange";
		}
		goto IL_0109;
		IL_0570:
		steelFrontPlateSpliceConfig.BoltSpacingsInside = (string)obj14;
		steelFrontPlateSpliceConfig.StiffenerTopEnabled = ((System.Windows.Controls.Primitives.ToggleButton)StiffenerTopEnabledCheckBox)?.IsChecked == true;
		steelFrontPlateSpliceConfig.StiffenerTopHeight = ((StiffenerTopHeightTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerTopHeightTextBox).Text, out var result21)) ? result21 : 150.0);
		steelFrontPlateSpliceConfig.StiffenerTopLength = ((StiffenerTopLengthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerTopLengthTextBox).Text, out var result22)) ? result22 : 150.0);
		steelFrontPlateSpliceConfig.StiffenerTopThickness = ((StiffenerTopThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerTopThicknessTextBox).Text, out var result23)) ? result23 : 10.0);
		steelFrontPlateSpliceConfig.StiffenerTopInnerChamfer = ((StiffenerTopInnerChamferTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerTopInnerChamferTextBox).Text, out var result24)) ? result24 : 15.0);
		steelFrontPlateSpliceConfig.StiffenerBottomEnabled = ((System.Windows.Controls.Primitives.ToggleButton)StiffenerBottomEnabledCheckBox)?.IsChecked == true;
		steelFrontPlateSpliceConfig.StiffenerBottomHeight = ((StiffenerBottomHeightTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerBottomHeightTextBox).Text, out var result25)) ? result25 : 150.0);
		steelFrontPlateSpliceConfig.StiffenerBottomLength = ((StiffenerBottomLengthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerBottomLengthTextBox).Text, out var result26)) ? result26 : 150.0);
		steelFrontPlateSpliceConfig.StiffenerBottomThickness = ((StiffenerBottomThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerBottomThicknessTextBox).Text, out var result27)) ? result27 : 10.0);
		steelFrontPlateSpliceConfig.StiffenerBottomInnerChamfer = ((StiffenerBottomInnerChamferTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)StiffenerBottomInnerChamferTextBox).Text, out var result28)) ? 15.0 : result28);
		steelFrontPlateSpliceConfig.StiffenerWebEnabled = ((System.Windows.Controls.Primitives.ToggleButton)StiffenerWebEnabledCheckBox)?.IsChecked == true;
		steelFrontPlateSpliceConfig.StiffenerWebLength = ((StiffenerWebLengthTextBox == null || !double.TryParse(((System.Windows.Controls.TextBox)StiffenerWebLengthTextBox).Text, out var result29)) ? 150.0 : result29);
		steelFrontPlateSpliceConfig.StiffenerWebWidth = ((StiffenerWebWidthTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerWebWidthTextBox).Text, out var result30)) ? result30 : 100.0);
		steelFrontPlateSpliceConfig.StiffenerWebThickness = ((StiffenerWebThicknessTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerWebThicknessTextBox).Text, out var result31)) ? result31 : 10.0);
		steelFrontPlateSpliceConfig.StiffenerWebInnerChamfer = ((StiffenerWebInnerChamferTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerWebInnerChamferTextBox).Text, out var result32)) ? result32 : 15.0);
		steelFrontPlateSpliceConfig.StiffenerWebOuterChamfer = ((StiffenerWebOuterChamferTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)StiffenerWebOuterChamferTextBox).Text, out var result33)) ? result33 : 15.0);
		steelFrontPlateSpliceConfig.WeldThicknessWeb = ((WeldThicknessWebTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text, out var result34)) ? result34 : 6.0);
		steelFrontPlateSpliceConfig.WeldThicknessFlange = ((WeldThicknessFlangeTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text, out var result35)) ? result35 : 8.0);
		return steelFrontPlateSpliceConfig;
		IL_02cb:
		steelFrontPlateSpliceConfig.BoltGrade = (string)obj13;
		object boltAssemblyTextBox = BoltAssemblyTextBox;
		if (boltAssemblyTextBox != null)
		{
			string text = ((System.Windows.Controls.TextBox)boltAssemblyTextBox).Text;
			if (text != null)
			{
				obj3 = text.Trim();
				if (obj3 != null)
				{
					goto IL_02f7;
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
		obj3 = "NaW";
		goto IL_02f7;
		IL_0056:
		steelFrontPlateSpliceConfig.Beam2Id = (string)obj11;
		steelFrontPlateSpliceConfig.Clearance = ((ClearanceTextBox != null && double.TryParse(((System.Windows.Controls.TextBox)ClearanceTextBox).Text, out var result36)) ? result36 : 0.0);
		if (OrientationComboBox != null && ((Selector)OrientationComboBox).SelectedItem is ComboBoxItem { Tag: var tag4 })
		{
			if (tag4 == null)
			{
				obj15 = null;
			}
			else
			{
				obj15 = tag4.ToString();
				if (obj15 != null)
				{
					goto IL_00c4;
				}
			}
			obj15 = "bisector";
		}
		else
		{
			obj15 = "bisector";
		}
		goto IL_00c4;
		IL_025e:
		steelFrontPlateSpliceConfig.BoltDiameter = (string)obj8;
		if (BoltStandardComboBox == null || !(((Selector)BoltStandardComboBox).SelectedItem is ComboBoxItem { Content: var content3 }))
		{
			obj12 = "ASTM A325";
		}
		else
		{
			if (content3 == null)
			{
				obj12 = null;
			}
			else
			{
				obj12 = content3.ToString();
				if (obj12 != null)
				{
					goto IL_028b;
				}
			}
			obj12 = "ASTM A325";
		}
		goto IL_028b;
	}

	private void jJYnH64n4m3(SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		if (steelFrontPlateSpliceConfig_0 == null)
		{
			return;
		}
		if (ClearanceTextBox != null)
		{
			((System.Windows.Controls.TextBox)ClearanceTextBox).Text = steelFrontPlateSpliceConfig_0.Clearance.ToString();
		}
		if (OrientationComboBox != null)
		{
			ubtnHrk7IJX((System.Windows.Controls.ComboBox)OrientationComboBox, steelFrontPlateSpliceConfig_0.Orientation);
		}
		if (CorrectionAngleTextBox != null)
		{
			((System.Windows.Controls.TextBox)CorrectionAngleTextBox).Text = steelFrontPlateSpliceConfig_0.CorrectionAngle.ToString();
		}
		if (AlignmentModeComboBox != null)
		{
			ubtnHrk7IJX((System.Windows.Controls.ComboBox)AlignmentModeComboBox, steelFrontPlateSpliceConfig_0.AlignmentMode);
		}
		if (CutGeometryCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)CutGeometryCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.IsCutGeometry;
		}
		if (PlateThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)PlateThicknessTextBox).Text = steelFrontPlateSpliceConfig_0.PlateThickness.ToString();
		}
		if (PlateDimensionTypeComboBox != null)
		{
			ubtnHrk7IJX((System.Windows.Controls.ComboBox)PlateDimensionTypeComboBox, steelFrontPlateSpliceConfig_0.PlateDimensionsType);
		}
		if (PlateWidthTextBox != null)
		{
			((System.Windows.Controls.TextBox)PlateWidthTextBox).Text = steelFrontPlateSpliceConfig_0.PlateWidth.ToString();
		}
		if (PlateHeightTextBox != null)
		{
			((System.Windows.Controls.TextBox)PlateHeightTextBox).Text = steelFrontPlateSpliceConfig_0.PlateHeight.ToString();
		}
		if (ProjTopTextBox != null)
		{
			((System.Windows.Controls.TextBox)ProjTopTextBox).Text = steelFrontPlateSpliceConfig_0.ProjectionTop.ToString();
		}
		if (ProjBotTextBox != null)
		{
			((System.Windows.Controls.TextBox)ProjBotTextBox).Text = steelFrontPlateSpliceConfig_0.ProjectionBottom.ToString();
		}
		if (ProjLeftTextBox != null)
		{
			((System.Windows.Controls.TextBox)ProjLeftTextBox).Text = steelFrontPlateSpliceConfig_0.ProjectionLeft.ToString();
		}
		if (ProjRightTextBox != null)
		{
			((System.Windows.Controls.TextBox)ProjRightTextBox).Text = steelFrontPlateSpliceConfig_0.ProjectionRight.ToString();
		}
		phWnU8F7aLt = true;
		try
		{
			if (BoltStandardComboBox != null)
			{
				evPnHXJmPQk((System.Windows.Controls.ComboBox)BoltStandardComboBox, steelFrontPlateSpliceConfig_0.BoltType);
			}
			pvhnH0NgiKS();
			string text = steelFrontPlateSpliceConfig_0.BoltDiameter;
			switch (text)
			{
			case "5/8 inch":
				text = "M16";
				break;
			case "7/8 inch":
				text = "M22";
				break;
			case "3/4 inch":
				text = "M20";
				break;
			}
			if (BoltDiameterComboBox != null)
			{
				evPnHXJmPQk((System.Windows.Controls.ComboBox)BoltDiameterComboBox, text);
			}
			if (BoltGradeComboBox != null)
			{
				evPnHXJmPQk((System.Windows.Controls.ComboBox)BoltGradeComboBox, steelFrontPlateSpliceConfig_0.BoltGrade);
			}
		}
		finally
		{
			phWnU8F7aLt = false;
		}
		if (BoltAssemblyTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltAssemblyTextBox).Text = steelFrontPlateSpliceConfig_0.BoltAssembly;
		}
		if (BoltInvertedCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)BoltInvertedCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.IsInverted;
		}
		if (BoltNumPerSideTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltNumPerSideTextBox).Text = steelFrontPlateSpliceConfig_0.BoltNumPerSide.ToString();
		}
		if (BoltGaugeTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltGaugeTextBox).Text = steelFrontPlateSpliceConfig_0.BoltGauge.ToString();
		}
		if (BoltIntermediateTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltIntermediateTextBox).Text = steelFrontPlateSpliceConfig_0.BoltIntermediate.ToString();
		}
		if (BoltDistanceFromComboBox != null)
		{
			ubtnHrk7IJX((System.Windows.Controls.ComboBox)BoltDistanceFromComboBox, steelFrontPlateSpliceConfig_0.BoltDistanceFrom);
		}
		if (BoltDistToPreviousCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)BoltDistToPreviousCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.BoltDistToPrevious;
		}
		if (Group1LinesTextBox != null)
		{
			Group1LinesTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup1Lines.ToString();
		}
		if (Group1StartTextBox != null)
		{
			Group1StartTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup1Start.ToString();
		}
		if (Group1IntermTextBox != null)
		{
			Group1IntermTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup1Interm.ToString();
		}
		if (Group2LinesTextBox != null)
		{
			Group2LinesTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup2Lines.ToString();
		}
		if (Group2StartTextBox != null)
		{
			Group2StartTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup2Start.ToString();
		}
		if (Group2IntermTextBox != null)
		{
			Group2IntermTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup2Interm.ToString();
		}
		if (Group3LinesTextBox != null)
		{
			Group3LinesTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup3Lines.ToString();
		}
		if (Group3StartTextBox != null)
		{
			Group3StartTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup3Start.ToString();
		}
		if (Group3IntermTextBox != null)
		{
			Group3IntermTextBox.Text = steelFrontPlateSpliceConfig_0.BoltGroup3Interm.ToString();
		}
		if (WeldThicknessWebTextBox != null)
		{
			((System.Windows.Controls.TextBox)WeldThicknessWebTextBox).Text = steelFrontPlateSpliceConfig_0.WeldThicknessWeb.ToString();
		}
		if (WeldThicknessFlangeTextBox != null)
		{
			((System.Windows.Controls.TextBox)WeldThicknessFlangeTextBox).Text = steelFrontPlateSpliceConfig_0.WeldThicknessFlange.ToString();
		}
		if (BoltSpacingsTopTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltSpacingsTopTextBox).Text = steelFrontPlateSpliceConfig_0.BoltSpacingsTop;
		}
		if (BoltSpacingsBottomTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltSpacingsBottomTextBox).Text = steelFrontPlateSpliceConfig_0.BoltSpacingsBottom;
		}
		if (BoltSpacingsInsideTextBox != null)
		{
			((System.Windows.Controls.TextBox)BoltSpacingsInsideTextBox).Text = steelFrontPlateSpliceConfig_0.BoltSpacingsInside;
		}
		if (StiffenerTopEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)StiffenerTopEnabledCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.StiffenerTopEnabled;
		}
		if (StiffenerTopHeightTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerTopHeightTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerTopHeight.ToString();
		}
		if (StiffenerTopLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerTopLengthTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerTopLength.ToString();
		}
		if (StiffenerTopThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerTopThicknessTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerTopThickness.ToString();
		}
		if (StiffenerTopInnerChamferTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerTopInnerChamferTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer.ToString();
		}
		if (StiffenerBottomEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)StiffenerBottomEnabledCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.StiffenerBottomEnabled;
		}
		if (StiffenerBottomHeightTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerBottomHeightTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerBottomHeight.ToString();
		}
		if (StiffenerBottomLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerBottomLengthTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerBottomLength.ToString();
		}
		if (StiffenerBottomThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerBottomThicknessTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerBottomThickness.ToString();
		}
		if (StiffenerBottomInnerChamferTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerBottomInnerChamferTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer.ToString();
		}
		if (StiffenerWebEnabledCheckBox != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)StiffenerWebEnabledCheckBox).IsChecked = steelFrontPlateSpliceConfig_0.StiffenerWebEnabled;
		}
		if (StiffenerWebWidthTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerWebWidthTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerWebWidth.ToString();
		}
		if (StiffenerWebLengthTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerWebLengthTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerWebLength.ToString();
		}
		if (StiffenerWebThicknessTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerWebThicknessTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerWebThickness.ToString();
		}
		if (StiffenerWebInnerChamferTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerWebInnerChamferTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerWebInnerChamfer.ToString();
		}
		if (StiffenerWebOuterChamferTextBox != null)
		{
			((System.Windows.Controls.TextBox)StiffenerWebOuterChamferTextBox).Text = steelFrontPlateSpliceConfig_0.StiffenerWebOuterChamfer.ToString();
		}
		INmnHfrCMjb(steelFrontPlateSpliceConfig_0.PlateDimensionsType);
	}

	private void ubtnHrk7IJX(System.Windows.Controls.ComboBox comboBox_0, string string_0)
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

	private void evPnHXJmPQk(System.Windows.Controls.ComboBox comboBox_0, string string_0)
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

	private void pvhnH0NgiKS()
	{
		if (!Mp5nUWPgBgJ || phWnU8F7aLt || BoltStandardComboBox == null || BoltDiameterComboBox == null)
		{
			return;
		}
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
					goto IL_0037;
				}
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "ASTM A325";
		goto IL_0037;
		IL_0057:
		object obj3;
		string text = (string)obj3;
		phWnU8F7aLt = true;
		string text2;
		try
		{
			((ItemsControl)BoltDiameterComboBox).Items.Clear();
			List<string> list = new List<string>();
			if (text2 == "AnchorM")
			{
				list.AddRange(new string[5] { "M16", "M20", "M24", "M30", "M36" });
			}
			else if (!(text2 == "Anchor"))
			{
				list.AddRange(new string[7] { "M16", "M20", "M22", "M24", "M27", "M30", "M36" });
			}
			else
			{
				list.AddRange(new string[5] { "M16", "M20", "M24", "M27", "M30" });
			}
			foreach (string item in list)
			{
				((ItemsControl)BoltDiameterComboBox).Items.Add(new ComboBoxItem
				{
					Content = item
				});
			}
			bool flag = false;
			for (int i = 0; i < ((ItemsControl)BoltDiameterComboBox).Items.Count; i++)
			{
				if ((((ItemsControl)BoltDiameterComboBox).Items[i] as ComboBoxItem)?.Content?.ToString() == text)
				{
					((Selector)BoltDiameterComboBox).SelectedIndex = i;
					flag = true;
					break;
				}
			}
			if (!flag && ((ItemsControl)BoltDiameterComboBox).Items.Count > 0)
			{
				((Selector)BoltDiameterComboBox).SelectedIndex = 0;
			}
			return;
		}
		finally
		{
			phWnU8F7aLt = false;
		}
		IL_0037:
		text2 = (string)obj2;
		ComboBoxItem obj4 = ((Selector)BoltDiameterComboBox).SelectedItem as ComboBoxItem;
		if (obj4 == null)
		{
			obj3 = null;
		}
		else
		{
			object content2 = obj4.Content;
			if (content2 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = content2.ToString();
				if (obj3 != null)
				{
					goto IL_0057;
				}
			}
		}
		obj3 = "M20";
		goto IL_0057;
	}

	private void bAAnH2ZJa1R(object sender, SelectionChangedEventArgs e)
	{
		if (PlateDimensionTypeComboBox == null || !(((Selector)PlateDimensionTypeComboBox).SelectedItem is ComboBoxItem { Tag: var tag }))
		{
			return;
		}
		object obj;
		if (tag == null)
		{
			obj = null;
		}
		else
		{
			obj = tag.ToString();
			if (obj != null)
			{
				goto IL_0038;
			}
		}
		obj = "Total - centered";
		goto IL_0038;
		IL_0038:
		string string_ = (string)obj;
		INmnHfrCMjb(string_);
		if (Mp5nUWPgBgJ)
		{
			C2FnHuO1f8P();
		}
	}

	private void INmnHfrCMjb(string string_0)
	{
		bool flag = string_0 == "Projection";
		System.Windows.Visibility visibility = ((!flag) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		System.Windows.Visibility visibility2 = (flag ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		if (PlateWidthTitle != null)
		{
			((UIElement)PlateWidthTitle).Visibility = visibility2;
		}
		if (PlateWidthTextBox != null)
		{
			((UIElement)PlateWidthTextBox).Visibility = visibility2;
		}
		if (PlateHeightTitle != null)
		{
			((UIElement)PlateHeightTitle).Visibility = visibility2;
		}
		if (PlateHeightTextBox != null)
		{
			((UIElement)PlateHeightTextBox).Visibility = visibility2;
		}
		if (ProjTopTitle != null)
		{
			((UIElement)ProjTopTitle).Visibility = visibility;
		}
		if (ProjTopTextBox != null)
		{
			((UIElement)ProjTopTextBox).Visibility = visibility;
		}
		if (ProjBotTitle != null)
		{
			((UIElement)ProjBotTitle).Visibility = visibility;
		}
		if (ProjBotTextBox != null)
		{
			((UIElement)ProjBotTextBox).Visibility = visibility;
		}
		if (ProjLeftRightTitle != null)
		{
			((UIElement)ProjLeftRightTitle).Visibility = visibility;
		}
		if (ProjLeftRightGrid != null)
		{
			((UIElement)ProjLeftRightGrid).Visibility = visibility;
		}
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (Mp5nUWPgBgJ)
		{
			C2FnHuO1f8P();
		}
	}

	private void LqwnHItOxq9(object sender, SelectionChangedEventArgs e)
	{
		if (Mp5nUWPgBgJ)
		{
			if (sender == BoltStandardComboBox)
			{
				pvhnH0NgiKS();
			}
			C2FnHuO1f8P();
		}
	}

	private void GeinHyCOtyb(object sender, RoutedEventArgs e)
	{
		if (Mp5nUWPgBgJ)
		{
			C2FnHuO1f8P();
		}
	}

	private void rprnHSDYw9s(object sender, RoutedEventArgs e)
	{
		if (Mp5nUWPgBgJ)
		{
			C2FnHuO1f8P();
		}
	}

	private void aYInHWBFE1j(object sender, SelectionChangedEventArgs e)
	{
		if (TabMenuListBox == null || PlatePanel == null || BoltPanel == null || StiffenerPanel == null || WeldPanel == null)
		{
			return;
		}
		((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Collapsed;
		if (((Selector)TabMenuListBox).SelectedIndex == 0)
		{
			((UIElement)PlatePanel).Visibility = System.Windows.Visibility.Visible;
		}
		else if (((Selector)TabMenuListBox).SelectedIndex != 1)
		{
			if (((Selector)TabMenuListBox).SelectedIndex != 2)
			{
				if (((Selector)TabMenuListBox).SelectedIndex == 3)
				{
					((UIElement)WeldPanel).Visibility = System.Windows.Visibility.Visible;
				}
			}
			else
			{
				((UIElement)StiffenerPanel).Visibility = System.Windows.Visibility.Visible;
			}
		}
		else
		{
			((UIElement)BoltPanel).Visibility = System.Windows.Visibility.Visible;
		}
	}

	private void UVWnH81JNUx(object sender, RoutedEventArgs e)
	{
		C2FnHuO1f8P();
	}

	private void fAYnH50uJY5(object sender, SizeChangedEventArgs e)
	{
		C2FnHuO1f8P();
	}

	private void C2FnHuO1f8P()
	{
		SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_ = darnHQc7t4b();
		double double_ = ((FrameworkElement)ViewportContainer)?.ActualWidth ?? 800.0;
		double double_2 = ((FrameworkElement)ViewportContainer)?.ActualHeight ?? 600.0;
		m4wnHFVewdr(double_, double_2, steelFrontPlateSpliceConfig_);
	}

	private void MPEnH16rHrx(Canvas canvas_0, bool bool_5, bool bool_6, bool bool_7)
	{
		StackPanel YxoTFKQ8WIP = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = YxoTFKQ8WIP,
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
			YxoTFKQ8WIP.Children.Add(stackPanel);
		};
		action("Bản mã đối đầu", "", System.Windows.Media.Color.FromRgb(51, 65, 85));
		string text = ((stHnURGmXH3 != null) ? $"{((Element)stHnURGmXH3).Name} (ID: {((Element)stHnURGmXH3).Id.bqynAg4Pog4()})" : "Beam 1");
		string arg = $"H={Math.Round(hqjnUD51JXs)} × B={Math.Round(DmRnUb6E685)} (tf={WCynUvYMOi0}, tw={n1ynUB5p31F})";
		action("Dầm thép 1: " + text, arg, System.Windows.Media.Color.FromRgb(37, 99, 235));
		string text2 = ((kTrnUJ0eTE7 != null) ? $"{((Element)kTrnUJ0eTE7).Name} (ID: {((Element)kTrnUJ0eTE7).Id.bqynAg4Pog4()})" : "Beam 2");
		string arg2 = $"H={Math.Round(WI6nUGfrUU8)} × B={Math.Round(a17nUhC4MUS)} (tf={KD1nUw492BK}, tw={GBynUQg0hsH})";
		action("Dầm thép 2: " + text2, arg2, System.Windows.Media.Color.FromRgb(220, 38, 38));
		if (bool_5 | bool_6)
		{
			action("Sườn cánh", "", System.Windows.Media.Color.FromRgb(5, 150, 105));
		}
		if (bool_7)
		{
			action("Sườn bụng", "", System.Windows.Media.Color.FromRgb(124, 58, 237));
		}
		action("Bu lông liên kết", "", System.Windows.Media.Color.FromRgb(217, 119, 6));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	public static System.Windows.Point? PFMnH70GGLm(Point3D point3D_0, object object_5, double double_13, double double_14)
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

	private static void zWmnHOB5RnB(MeshGeometry3D meshGeometry3D_0, List<ConnectionPreviewDimension> list_3, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, double double_13, string string_0)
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
		WCGnUVZM9FD(meshGeometry3D_0, point3D, point3D2, 1.2);
		WCGnUVZM9FD(meshGeometry3D_0, point3D_0, point3D + vector3D_0 * 12.0, 0.6);
		WCGnUVZM9FD(meshGeometry3D_0, point3D_1, point3D2 + vector3D_0 * 12.0, 0.6);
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
		WCGnUVZM9FD(meshGeometry3D_0, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0, 1.5);
		WCGnUVZM9FD(meshGeometry3D_0, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0, 1.5);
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

	private void bBLnHqX4sej(SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || g2vnU1rW1vF == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		MPEnH16rHrx((Canvas)PreviewCanvas, steelFrontPlateSpliceConfig_0.StiffenerTopEnabled, steelFrontPlateSpliceConfig_0.StiffenerBottomEnabled, steelFrontPlateSpliceConfig_0.StiffenerWebEnabled);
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
		foreach (ConnectionPreviewDimension dqZnUShpQb in dqZnUShpQbs)
		{
			System.Windows.Point? val = PFMnH70GGLm(dqZnUShpQb.Point3D, g2vnU1rW1vF, num, num2);
			System.Windows.Point? val2 = PFMnH70GGLm(dqZnUShpQb.P1, g2vnU1rW1vF, num, num2);
			System.Windows.Point? val3 = PFMnH70GGLm(dqZnUShpQb.P2, g2vnU1rW1vF, num, num2);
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
				Text = dqZnUShpQb.Text,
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

	private void cAYnHg6vIxh(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (Mp5nUWPgBgJ)
		{
			if (TransparencyText != null)
			{
				TransparencyText.Text = $"Trong suốt: {Math.Round(((RangeBase)TransparencySlider).Value)}%";
			}
			C2FnHuO1f8P();
		}
	}

	private void EybnHaOXUxj(object sender, RoutedEventArgs e)
	{
		HF3nU6CeSKH = 45.0;
		RPmnUrFE0D4 = 30.0;
		fCvnU04XKKY = 0.0;
		vRlnU2nQdso = 0.0;
		n1bnUCX9I6j();
	}

	private void tjYnHKr17OP(object sender, RoutedEventArgs e)
	{
		HF3nU6CeSKH = 0.0;
		RPmnUrFE0D4 = 0.0;
		fCvnU04XKKY = 0.0;
		vRlnU2nQdso = 0.0;
		n1bnUCX9I6j();
	}

	private void CH5nHEXefix(object sender, RoutedEventArgs e)
	{
		HF3nU6CeSKH = 90.0;
		RPmnUrFE0D4 = 0.0;
		fCvnU04XKKY = 0.0;
		vRlnU2nQdso = 0.0;
		n1bnUCX9I6j();
	}

	private void DbdnH4bEHBD(object sender, RoutedEventArgs e)
	{
		HF3nU6CeSKH = 0.0;
		RPmnUrFE0D4 = 89.9;
		fCvnU04XKKY = 0.0;
		vRlnU2nQdso = 0.0;
		n1bnUCX9I6j();
	}

	private void DK3nHoO6VaW(object sender, RoutedEventArgs e)
	{
		HF3nU6CeSKH = 45.0;
		RPmnUrFE0D4 = 30.0;
		DRPnUXJJX3S = 1.0;
		fCvnU04XKKY = 0.0;
		vRlnU2nQdso = 0.0;
		n1bnUCX9I6j();
	}

	private static List<double> rHQnHk9MAuN(double double_13, SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		List<double> list = new List<double>();
		List<double> list2 = hQ4nHABJnIW(steelFrontPlateSpliceConfig_0.BoltSpacingsTop);
		double num = double_13 / 2.0;
		foreach (double item in list2)
		{
			num += item;
			list.Add(num);
		}
		List<double> list3 = hQ4nHABJnIW(steelFrontPlateSpliceConfig_0.BoltSpacingsBottom);
		double num2 = (0.0 - double_13) / 2.0;
		foreach (double item2 in list3)
		{
			num2 -= item2;
			list.Add(num2);
		}
		List<double> list4 = hQ4nHABJnIW(steelFrontPlateSpliceConfig_0.BoltSpacingsInside);
		double num3 = double_13 / 2.0;
		foreach (double item3 in list4)
		{
			num3 -= item3;
			list.Add(num3);
		}
		return list;
	}

	private static List<double> hQ4nHABJnIW(string string_0)
	{
		List<double> list = new List<double>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Trim().Split(new char[3] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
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

	private void m4wnHFVewdr(double double_13, double double_14, SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		//IL_1649: Unknown result type (might be due to invalid IL or missing references)
		//IL_171c: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1789: Unknown result type (might be due to invalid IL or missing references)
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_111f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e03: Unknown result type (might be due to invalid IL or missing references)
		PreviewTitleTextBlock.Text = "BẢN VẼ PHÁC HỌA LIÊN KẾT (PHỐI CẢNH 3D)";
		Model3DGroup model3DGroup = new Model3DGroup();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(180, 185, 195)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(100, 105, 115), new Vector3D(-1.0, -1.5, -2.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(70, 75, 85), new Vector3D(1.0, 1.5, 2.0)));
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color color2 = System.Windows.Media.Color.FromArgb(a, 220, 38, 38);
		System.Windows.Media.Color color_ = System.Windows.Media.Color.FromArgb(a, 51, 65, 85);
		System.Windows.Media.Color color_2 = System.Windows.Media.Color.FromArgb(a, 5, 150, 105);
		System.Windows.Media.Color color_3 = System.Windows.Media.Color.FromArgb(a, 124, 58, 237);
		System.Windows.Media.Color color_4 = System.Windows.Media.Color.FromRgb(217, 119, 6);
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		double plateThickness = steelFrontPlateSpliceConfig_0.PlateThickness;
		double clearance = steelFrontPlateSpliceConfig_0.Clearance;
		XYZ xYZ = XYZ.Zero;
		XYZ xYZ2 = -XYZ.BasisX;
		XYZ xYZ3 = XYZ.BasisX;
		if (stHnURGmXH3 != null && kTrnUJ0eTE7 != null && (SteelFrontPlateSpliceService.Xp0sMCEX95t(stHnURGmXH3, gbRnU5Gn8Pj, out var xyz_, out var xyz_2, out var _, out var _) & SteelFrontPlateSpliceService.Xp0sMCEX95t(kTrnUJ0eTE7, WcGnUuy6x3I, out var xyz_4, out var xyz_5, out var _, out var _)))
		{
			xYZ = SteelFrontPlateSpliceService.iinsMHZqLEM(xyz_, xyz_2, xyz_4, xyz_5);
			XYZ xYZ4 = ((xyz_.DistanceTo(xYZ) >= xyz_2.DistanceTo(xYZ)) ? xyz_2 : xyz_);
			XYZ xYZ5 = ((xYZ4 == xyz_) ? xyz_2 : xyz_);
			XYZ xYZ6 = ((!(xyz_4.DistanceTo(xYZ) >= xyz_5.DistanceTo(xYZ))) ? xyz_4 : xyz_5);
			XYZ xYZ7 = ((xYZ6 != xyz_4) ? xyz_4 : xyz_5);
			xYZ2 = (xYZ5 - xYZ4).Normalize();
			xYZ3 = (xYZ7 - xYZ6).Normalize();
			Math.Asin(xYZ2.Z);
			Math.Asin(xYZ3.Z);
		}
		XYZ xYZ8 = (xYZ3 - xYZ2).Normalize();
		if (!(steelFrontPlateSpliceConfig_0.Orientation == "perpendicular"))
		{
			if (!(steelFrontPlateSpliceConfig_0.Orientation == "perpendicular to beam 2"))
			{
				if (steelFrontPlateSpliceConfig_0.Orientation == "vertical")
				{
					XYZ xYZ9 = new XYZ(xYZ3.X - xYZ2.X, xYZ3.Y - xYZ2.Y, 0.0);
					if (xYZ9.GetLength() > 0.001)
					{
						xYZ8 = xYZ9.Normalize();
					}
				}
			}
			else
			{
				xYZ8 = xYZ3;
			}
		}
		else
		{
			xYZ8 = -xYZ2;
		}
		XYZ xYZ10 = xYZ8.CrossProduct(XYZ.BasisZ);
		if (!(xYZ10.GetLength() >= 0.001))
		{
			xYZ10 = XYZ.BasisX;
		}
		xYZ10 = xYZ10.Normalize();
		XYZ xYZ11 = xYZ10.CrossProduct(xYZ8).Normalize();
		if (!(xYZ11.Z >= 0.0))
		{
			xYZ11 = -xYZ11;
			xYZ10 = -xYZ10;
		}
		double num2 = plateThickness + clearance / 2.0;
		MeshGeometry3D meshGeometry3D3 = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D4 = new MeshGeometry3D();
		double double_17 = (0.0 - hqjnUD51JXs) / 2.0;
		double double_18 = hqjnUD51JXs / 2.0;
		double double_19 = (0.0 - WI6nUGfrUU8) / 2.0;
		double double_20 = WI6nUGfrUU8 / 2.0;
		bool flag = false;
		bool flag2 = false;
		if (gbRnU5Gn8Pj != null && gbRnU5Gn8Pj.Count > 0)
		{
			flag = wlHnHYHQNf1(gbRnU5Gn8Pj, xYZ, xYZ10, xYZ8, xYZ11, bool_5: true, num2, 1200.0, meshGeometry3D3, meshGeometry3D, out double_17, out double_18);
		}
		if (WcGnUuy6x3I != null && WcGnUuy6x3I.Count > 0)
		{
			flag2 = wlHnHYHQNf1(WcGnUuy6x3I, xYZ, xYZ10, xYZ8, xYZ11, bool_5: false, num2, 1200.0, meshGeometry3D4, meshGeometry3D, out double_19, out double_20);
		}
		Vector3D vector3D = new Vector3D(1.0, 0.0, 0.0);
		Vector3D vector3D2 = new Vector3D(0.0, 1.0, 0.0);
		Vector3D vector3D3 = new Vector3D(0.0, 0.0, 1.0);
		if (!flag)
		{
			double double_21 = 400.0;
			Point3D point3D_ = new Point3D(0.0, 0.0 - num2, 0.0);
			Vector3D vector3D_ = new Vector3D(0.0, -1.0, 0.0);
			VHonUHvyygo(model3DGroup, (0.0 - DmRnUb6E685) / 2.0, DmRnUb6E685 / 2.0, 0.0, double_21, hqjnUD51JXs / 2.0 - WCynUvYMOi0, hqjnUD51JXs / 2.0, point3D_, vector3D, vector3D_, vector3D3, color, meshGeometry3D);
			VHonUHvyygo(model3DGroup, (0.0 - DmRnUb6E685) / 2.0, DmRnUb6E685 / 2.0, 0.0, double_21, (0.0 - hqjnUD51JXs) / 2.0, (0.0 - hqjnUD51JXs) / 2.0 + WCynUvYMOi0, point3D_, vector3D, vector3D_, vector3D3, color, meshGeometry3D);
			VHonUHvyygo(model3DGroup, (0.0 - n1ynUB5p31F) / 2.0, n1ynUB5p31F / 2.0, 0.0, double_21, (0.0 - hqjnUD51JXs) / 2.0 + WCynUvYMOi0, hqjnUD51JXs / 2.0 - WCynUvYMOi0, point3D_, vector3D, vector3D_, vector3D3, color, meshGeometry3D);
		}
		else
		{
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D3, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
		if (flag2)
		{
			MaterialGroup materialGroup2 = new MaterialGroup();
			materialGroup2.Children.Add(new DiffuseMaterial(new SolidColorBrush(color2)));
			materialGroup2.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D4, materialGroup2)
			{
				BackMaterial = materialGroup2
			});
		}
		else
		{
			double double_22 = 400.0;
			Point3D point3D_2 = new Point3D(0.0, num2, 0.0);
			Vector3D vector3D_2 = new Vector3D(0.0, 1.0, 0.0);
			VHonUHvyygo(model3DGroup, (0.0 - a17nUhC4MUS) / 2.0, a17nUhC4MUS / 2.0, 0.0, double_22, WI6nUGfrUU8 / 2.0 - KD1nUw492BK, WI6nUGfrUU8 / 2.0, point3D_2, vector3D, vector3D_2, vector3D3, color2, meshGeometry3D);
			VHonUHvyygo(model3DGroup, (0.0 - a17nUhC4MUS) / 2.0, a17nUhC4MUS / 2.0, 0.0, double_22, (0.0 - WI6nUGfrUU8) / 2.0, (0.0 - WI6nUGfrUU8) / 2.0 + KD1nUw492BK, point3D_2, vector3D, vector3D_2, vector3D3, color2, meshGeometry3D);
			VHonUHvyygo(model3DGroup, (0.0 - GBynUQg0hsH) / 2.0, GBynUQg0hsH / 2.0, 0.0, double_22, (0.0 - WI6nUGfrUU8) / 2.0 + KD1nUw492BK, WI6nUGfrUU8 / 2.0 - KD1nUw492BK, point3D_2, vector3D, vector3D_2, vector3D3, color2, meshGeometry3D);
		}
		double num3 = Math.Max(double_18, double_20);
		double num4 = Math.Min(double_17, double_19);
		double num5 = num3 - num4;
		if (!(num5 >= 50.0))
		{
			num5 = Math.Max(hqjnUD51JXs, WI6nUGfrUU8);
		}
		double num6 = (DmRnUb6E685 + a17nUhC4MUS) / 2.0;
		double num7 = steelFrontPlateSpliceConfig_0.PlateHeight;
		double num8 = steelFrontPlateSpliceConfig_0.PlateWidth;
		if (steelFrontPlateSpliceConfig_0.PlateDimensionsType == "Projection")
		{
			num8 = num6 + steelFrontPlateSpliceConfig_0.ProjectionLeft + steelFrontPlateSpliceConfig_0.ProjectionRight;
			num7 = num5 + steelFrontPlateSpliceConfig_0.ProjectionTop + steelFrontPlateSpliceConfig_0.ProjectionBottom;
		}
		double z = (num3 + num4) / 2.0;
		if (steelFrontPlateSpliceConfig_0.PlateDimensionsType == "Projection")
		{
			z = (num3 + num4) / 2.0 + (steelFrontPlateSpliceConfig_0.ProjectionTop - steelFrontPlateSpliceConfig_0.ProjectionBottom) / 2.0;
		}
		else if (steelFrontPlateSpliceConfig_0.AlignmentMode == "TopFlange")
		{
			z = num3 - num7 / 2.0;
		}
		else if (steelFrontPlateSpliceConfig_0.AlignmentMode == "BottomFlange")
		{
			z = num4 + num7 / 2.0;
		}
		Point3D point3D = new Point3D(0.0, 0.0 - (clearance / 2.0 + plateThickness / 2.0), z);
		Point3D point3D2 = new Point3D(0.0, clearance / 2.0 + plateThickness / 2.0, z);
		VHonUHvyygo(model3DGroup, (0.0 - num8) / 2.0, num8 / 2.0, (0.0 - plateThickness) / 2.0, plateThickness / 2.0, (0.0 - num7) / 2.0, num7 / 2.0, point3D, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
		VHonUHvyygo(model3DGroup, (0.0 - num8) / 2.0, num8 / 2.0, (0.0 - plateThickness) / 2.0, plateThickness / 2.0, (0.0 - num7) / 2.0, num7 / 2.0, point3D2, vector3D, vector3D2, vector3D3, color_, meshGeometry3D);
		if (steelFrontPlateSpliceConfig_0.StiffenerTopEnabled)
		{
			double stiffenerTopThickness = steelFrontPlateSpliceConfig_0.StiffenerTopThickness;
			double stiffenerTopLength = steelFrontPlateSpliceConfig_0.StiffenerTopLength;
			double stiffenerTopHeight = steelFrontPlateSpliceConfig_0.StiffenerTopHeight;
			double stiffenerTopInnerChamfer = steelFrontPlateSpliceConfig_0.StiffenerTopInnerChamfer;
			if (stiffenerTopInnerChamfer <= 0.0)
			{
				bSAnUsTl7h0(model3DGroup, new Point3D[6]
				{
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2, double_18),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2, double_18 + stiffenerTopHeight),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2 - stiffenerTopLength, double_18),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2, double_18),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2, double_18 + stiffenerTopHeight),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2 - stiffenerTopLength, double_18)
				}, color_2, meshGeometry3D);
			}
			else
			{
				Ir7nUnsQZbj(model3DGroup, new Point3D[8]
				{
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2 - stiffenerTopInnerChamfer, double_18),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2 - stiffenerTopLength, double_18),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2, double_18 + stiffenerTopHeight),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, 0.0 - num2, double_18 + stiffenerTopInnerChamfer),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2 - stiffenerTopInnerChamfer, double_18),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2 - stiffenerTopLength, double_18),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2, double_18 + stiffenerTopHeight),
					new Point3D(stiffenerTopThickness / 2.0, 0.0 - num2, double_18 + stiffenerTopInnerChamfer)
				}, color_2, meshGeometry3D);
			}
			if (stiffenerTopInnerChamfer <= 0.0)
			{
				bSAnUsTl7h0(model3DGroup, new Point3D[6]
				{
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2, double_20),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2, double_20 + stiffenerTopHeight),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2 + stiffenerTopLength, double_20),
					new Point3D(stiffenerTopThickness / 2.0, num2, double_20),
					new Point3D(stiffenerTopThickness / 2.0, num2, double_20 + stiffenerTopHeight),
					new Point3D(stiffenerTopThickness / 2.0, num2 + stiffenerTopLength, double_20)
				}, color_2, meshGeometry3D);
			}
			else
			{
				Ir7nUnsQZbj(model3DGroup, new Point3D[8]
				{
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2 + stiffenerTopInnerChamfer, double_20),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2 + stiffenerTopLength, double_20),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2, double_20 + stiffenerTopHeight),
					new Point3D((0.0 - stiffenerTopThickness) / 2.0, num2, double_20 + stiffenerTopInnerChamfer),
					new Point3D(stiffenerTopThickness / 2.0, num2 + stiffenerTopInnerChamfer, double_20),
					new Point3D(stiffenerTopThickness / 2.0, num2 + stiffenerTopLength, double_20),
					new Point3D(stiffenerTopThickness / 2.0, num2, double_20 + stiffenerTopHeight),
					new Point3D(stiffenerTopThickness / 2.0, num2, double_20 + stiffenerTopInnerChamfer)
				}, color_2, meshGeometry3D);
			}
		}
		if (steelFrontPlateSpliceConfig_0.StiffenerBottomEnabled)
		{
			double stiffenerBottomThickness = steelFrontPlateSpliceConfig_0.StiffenerBottomThickness;
			double stiffenerBottomLength = steelFrontPlateSpliceConfig_0.StiffenerBottomLength;
			double stiffenerBottomHeight = steelFrontPlateSpliceConfig_0.StiffenerBottomHeight;
			double stiffenerBottomInnerChamfer = steelFrontPlateSpliceConfig_0.StiffenerBottomInnerChamfer;
			if (stiffenerBottomInnerChamfer > 0.0)
			{
				Ir7nUnsQZbj(model3DGroup, new Point3D[8]
				{
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2 - stiffenerBottomInnerChamfer, double_17),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2 - stiffenerBottomLength, double_17),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2, double_17 - stiffenerBottomHeight),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2, double_17 - stiffenerBottomInnerChamfer),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2 - stiffenerBottomInnerChamfer, double_17),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2 - stiffenerBottomLength, double_17),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2, double_17 - stiffenerBottomHeight),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2, double_17 - stiffenerBottomInnerChamfer)
				}, color_2, meshGeometry3D);
			}
			else
			{
				bSAnUsTl7h0(model3DGroup, new Point3D[6]
				{
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2, double_17),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2, double_17 - stiffenerBottomHeight),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, 0.0 - num2 - stiffenerBottomLength, double_17),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2, double_17),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2, double_17 - stiffenerBottomHeight),
					new Point3D(stiffenerBottomThickness / 2.0, 0.0 - num2 - stiffenerBottomLength, double_17)
				}, color_2, meshGeometry3D);
			}
			if (!(stiffenerBottomInnerChamfer > 0.0))
			{
				bSAnUsTl7h0(model3DGroup, new Point3D[6]
				{
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2, double_19),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2, double_19 - stiffenerBottomHeight),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2 + stiffenerBottomLength, double_19),
					new Point3D(stiffenerBottomThickness / 2.0, num2, double_19),
					new Point3D(stiffenerBottomThickness / 2.0, num2, double_19 - stiffenerBottomHeight),
					new Point3D(stiffenerBottomThickness / 2.0, num2 + stiffenerBottomLength, double_19)
				}, color_2, meshGeometry3D);
			}
			else
			{
				Ir7nUnsQZbj(model3DGroup, new Point3D[8]
				{
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2 + stiffenerBottomInnerChamfer, double_19),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2 + stiffenerBottomLength, double_19),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2, double_19 - stiffenerBottomHeight),
					new Point3D((0.0 - stiffenerBottomThickness) / 2.0, num2, double_19 - stiffenerBottomInnerChamfer),
					new Point3D(stiffenerBottomThickness / 2.0, num2 + stiffenerBottomInnerChamfer, double_19),
					new Point3D(stiffenerBottomThickness / 2.0, num2 + stiffenerBottomLength, double_19),
					new Point3D(stiffenerBottomThickness / 2.0, num2, double_19 - stiffenerBottomHeight),
					new Point3D(stiffenerBottomThickness / 2.0, num2, double_19 - stiffenerBottomInnerChamfer)
				}, color_2, meshGeometry3D);
			}
		}
		if (steelFrontPlateSpliceConfig_0.StiffenerWebEnabled && steelFrontPlateSpliceConfig_0.StiffenerWebThickness > 0.0 && steelFrontPlateSpliceConfig_0.StiffenerWebLength > 0.0 && steelFrontPlateSpliceConfig_0.StiffenerWebWidth > 0.0)
		{
			double stiffenerWebThickness = steelFrontPlateSpliceConfig_0.StiffenerWebThickness;
			double stiffenerWebLength = steelFrontPlateSpliceConfig_0.StiffenerWebLength;
			double stiffenerWebWidth = steelFrontPlateSpliceConfig_0.StiffenerWebWidth;
			double num9 = Math.Max(0.0, Math.Min(steelFrontPlateSpliceConfig_0.StiffenerWebInnerChamfer, Math.Min(stiffenerWebLength, stiffenerWebWidth) - 5.0));
			double num10 = Math.Max(0.0, Math.Min(steelFrontPlateSpliceConfig_0.StiffenerWebOuterChamfer, Math.Min(stiffenerWebLength, stiffenerWebWidth)));
			double z2 = (double_18 + double_17) / 2.0;
			double z3 = (double_20 + double_19) / 2.0;
			List<Point> list = new List<Point>();
			if (!(num9 > 0.0))
			{
				list.Add(new Point(0.0, 0.0));
			}
			else
			{
				list.Add(new Point(num9, 0.0));
			}
			list.Add(new Point(stiffenerWebLength, 0.0));
			if (num10 < Math.Min(stiffenerWebLength, stiffenerWebWidth) - 0.001)
			{
				if (num10 <= 0.0)
				{
					list.Add(new Point(stiffenerWebLength, stiffenerWebWidth));
				}
				else
				{
					list.Add(new Point(stiffenerWebLength, stiffenerWebWidth - num10));
					list.Add(new Point(stiffenerWebLength - num10, stiffenerWebWidth));
				}
				list.Add(new Point(0.0, stiffenerWebWidth));
			}
			else
			{
				list.Add(new Point(0.0, stiffenerWebWidth));
			}
			if (!(num9 <= 0.0))
			{
				list.Add(new Point(0.0, num9));
			}
			List<Point> list2 = new List<Point>();
			foreach (Point item in list)
			{
				Point current = item;
				list2.Add(new Point(current.X, 0.0 - current.Y));
			}
			Vector3D vector3D_3 = new Vector3D(0.0, -1.0, 0.0);
			Point3D point3D_3 = new Point3D(n1ynUB5p31F / 2.0, 0.0 - num2, z2);
			Point3D point3D_4 = new Point3D((0.0 - n1ynUB5p31F) / 2.0, 0.0 - num2, z2);
			gSonUUyeFC3(model3DGroup, list, stiffenerWebThickness, point3D_3, vector3D_3, vector3D, vector3D3, color_3, meshGeometry3D);
			gSonUUyeFC3(model3DGroup, list2, stiffenerWebThickness, point3D_4, vector3D_3, vector3D, vector3D3, color_3, meshGeometry3D);
			Vector3D vector3D_4 = new Vector3D(0.0, 1.0, 0.0);
			Point3D point3D_5 = new Point3D(GBynUQg0hsH / 2.0, num2, z3);
			Point3D point3D_6 = new Point3D((0.0 - GBynUQg0hsH) / 2.0, num2, z3);
			gSonUUyeFC3(model3DGroup, list, stiffenerWebThickness, point3D_5, vector3D_4, vector3D, vector3D3, color_3, meshGeometry3D);
			gSonUUyeFC3(model3DGroup, list2, stiffenerWebThickness, point3D_6, vector3D_4, vector3D, vector3D3, color_3, meshGeometry3D);
		}
		double result = 20.0;
		if (!string.IsNullOrEmpty(steelFrontPlateSpliceConfig_0.BoltDiameter))
		{
			if (steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("3/4"))
			{
				result = 19.05;
			}
			else if (steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("5/8"))
			{
				result = 15.875;
			}
			else if (steelFrontPlateSpliceConfig_0.BoltDiameter.Contains("7/8"))
			{
				result = 22.225;
			}
			else if (steelFrontPlateSpliceConfig_0.BoltDiameter.StartsWith("M") || steelFrontPlateSpliceConfig_0.BoltDiameter.StartsWith("m"))
			{
				double.TryParse(steelFrontPlateSpliceConfig_0.BoltDiameter.Substring(1), out result);
			}
		}
		if (!(result > 0.0))
		{
			result = 20.0;
		}
		List<double> list3 = SteelFrontPlateSpliceService.NlYsMsEFCZA(num3, num4, steelFrontPlateSpliceConfig_0);
		List<double> list4 = new List<double>();
		double boltGauge = steelFrontPlateSpliceConfig_0.BoltGauge;
		double boltIntermediate = steelFrontPlateSpliceConfig_0.BoltIntermediate;
		for (int i = 0; i < steelFrontPlateSpliceConfig_0.BoltNumPerSide; i++)
		{
			list4.Add(boltGauge / 2.0 + (double)i * boltIntermediate);
			list4.Add((0.0 - boltGauge) / 2.0 - (double)i * boltIntermediate);
		}
		list4 = list4.Distinct().ToList();
		foreach (double item2 in list4)
		{
			foreach (double item3 in list3)
			{
				Point3D point3D_7 = new Point3D(item2, 0.0, item3);
				DmenHpfD6Uf(model3DGroup, point3D_7, result, plateThickness, clearance, vector3D, vector3D2, vector3D3, color_4, meshGeometry3D);
			}
		}
		dqZnUShpQbs.Clear();
		object showDimensionsCheckBox = ShowDimensionsCheckBox;
		if (showDimensionsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimensionsCheckBox).IsChecked == true)
		{
			Point3D point3D_8 = point3D + vector3D * (num8 / 2.0) + vector3D3 * (num7 / 2.0);
			Point3D point3D3 = point3D - vector3D * (num8 / 2.0) + vector3D3 * (num7 / 2.0);
			zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D3, point3D_8, vector3D3, 65.0, $"B = {Math.Round(num8)}");
			if (list4.Count >= 2)
			{
				double num11 = list4.Min();
				double num12 = list4.Max();
				Point3D point3D_9 = point3D + vector3D * num11 - vector3D3 * (num7 / 2.0);
				Point3D point3D_10 = point3D + vector3D * num12 - vector3D3 * (num7 / 2.0);
				zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D_9, point3D_10, -vector3D3, 55.0, $"g = {steelFrontPlateSpliceConfig_0.BoltGauge}");
			}
			if (list3.Count > 1)
			{
				List<double> list5 = list3.OrderByDescending((double result2) => result2).ToList();
				for (int num13 = 0; num13 < list5.Count - 1; num13++)
				{
					double num14 = list5[num13];
					double num15 = list5[num13 + 1];
					double num16 = Math.Abs(num14 - num15);
					if (num16 > 1.0)
					{
						Point3D point3D_11 = new Point3D(0.0, 0.0 - (clearance / 2.0 + plateThickness / 2.0), num14) - vector3D * (num8 / 2.0);
						Point3D point3D_12 = new Point3D(0.0, 0.0 - (clearance / 2.0 + plateThickness / 2.0), num15) - vector3D * (num8 / 2.0);
						zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D_12, point3D_11, -vector3D, 55.0, $"{Math.Round(num16)}");
					}
				}
			}
			Point3D point3D_13 = point3D - vector3D * (num8 / 2.0) - vector3D3 * (num7 / 2.0);
			zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D_13, point3D3, -vector3D, 120.0, $"H = {Math.Round(num7)}");
			Point3D point3D_14 = point3D + vector3D * (num8 / 2.0) + vector3D3 * (num7 / 2.0) - vector3D2 * (plateThickness / 2.0);
			Point3D point3D4 = point3D + vector3D * (num8 / 2.0) + vector3D3 * (num7 / 2.0) + vector3D2 * (plateThickness / 2.0);
			zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D_14, point3D4, vector3D, 50.0, $"t = {plateThickness}");
			if (!(clearance <= 0.5))
			{
				Point3D point3D_15 = point3D2 + vector3D * (num8 / 2.0) + vector3D3 * (num7 / 2.0) - vector3D2 * (plateThickness / 2.0);
				zWmnHOB5RnB(meshGeometry3D2, dqZnUShpQbs, point3D4, point3D_15, vector3D, 100.0, $"c = {clearance}");
			}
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
		if (oqVnU78QPjd != null)
		{
			oqVnU78QPjd.Content = model3DGroup;
		}
		n1bnUCX9I6j();
	}

	private static bool wlHnHYHQNf1(List<Solid> list_3, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, bool bool_5, double double_13, double double_14, MeshGeometry3D meshGeometry3D_0, MeshGeometry3D meshGeometry3D_1, out double double_15, out double double_16)
	{
		double_15 = double.MaxValue;
		double_16 = double.MinValue;
		bool flag = false;
		double double_17 = 0.0;
		if (!bool_5)
		{
			double num = double.MaxValue;
			foreach (Solid item in list_3)
			{
				if (item == null || item.Faces == null || item.Faces.IsEmpty || item.Volume < 1E-06)
				{
					continue;
				}
				foreach (Edge edge in item.Edges)
				{
					IList<XYZ> list = edge.Tessellate();
					if (list == null)
					{
						continue;
					}
					foreach (XYZ item2 in list)
					{
						double num2 = (item2 - xyz_0).DotProduct(xyz_2) * 304.8;
						if (num2 < num)
						{
							num = num2;
						}
					}
				}
			}
			if (!(num >= double.MaxValue))
			{
				double_17 = num;
			}
		}
		else
		{
			double num3 = double.MinValue;
			foreach (Solid item3 in list_3)
			{
				if (item3 == null || item3.Faces == null || item3.Faces.IsEmpty || item3.Volume < 1E-06)
				{
					continue;
				}
				foreach (Edge edge2 in item3.Edges)
				{
					IList<XYZ> list2 = edge2.Tessellate();
					if (list2 == null)
					{
						continue;
					}
					foreach (XYZ item4 in list2)
					{
						double num4 = (item4 - xyz_0).DotProduct(xyz_2) * 304.8;
						if (num4 > num3)
						{
							num3 = num4;
						}
					}
				}
			}
			if (num3 > double.MinValue)
			{
				double_17 = num3;
			}
		}
		foreach (Solid item5 in list_3)
		{
			if (item5 == null || item5.Faces == null || item5.Faces.IsEmpty || item5.Volume < 1E-06)
			{
				continue;
			}
			foreach (Face face in item5.Faces)
			{
				Mesh mesh = face.Triangulate();
				if (mesh == null)
				{
					continue;
				}
				for (int i = 0; i < mesh.NumTriangles; i++)
				{
					MeshTriangle meshTriangle = mesh.get_Triangle(i);
					XYZ xyz_4 = meshTriangle.get_Vertex(0);
					XYZ xyz_5 = meshTriangle.get_Vertex(1);
					XYZ xyz_6 = meshTriangle.get_Vertex(2);
					Point3D value = vZwnHd2FNA4(xyz_4, xyz_0, xyz_1, xyz_2, xyz_3, bool_5, double_13, double_17);
					Point3D value2 = vZwnHd2FNA4(xyz_5, xyz_0, xyz_1, xyz_2, xyz_3, bool_5, double_13, double_17);
					Point3D value3 = vZwnHd2FNA4(xyz_6, xyz_0, xyz_1, xyz_2, xyz_3, bool_5, double_13, double_17);
					if (!bool_5)
					{
						if (value.Y > double_14 + double_13 && value2.Y > double_14 + double_13 && value3.Y > double_14 + double_13)
						{
							continue;
						}
					}
					else if (value.Y < 0.0 - double_14 - double_13 && value2.Y < 0.0 - double_14 - double_13 && value3.Y < 0.0 - double_14 - double_13)
					{
						continue;
					}
					if (!bool_5 || !(value.Y > 0.0 - double_13 - 60.0))
					{
						if (!bool_5 && value.Y < double_13 + 60.0)
						{
							double_15 = Math.Min(double_15, value.Z);
							double_16 = Math.Max(double_16, value.Z);
						}
					}
					else
					{
						double_15 = Math.Min(double_15, value.Z);
						double_16 = Math.Max(double_16, value.Z);
					}
					int count = meshGeometry3D_0.Positions.Count;
					meshGeometry3D_0.Positions.Add(value);
					meshGeometry3D_0.Positions.Add(value2);
					meshGeometry3D_0.Positions.Add(value3);
					meshGeometry3D_0.TriangleIndices.Add(count);
					meshGeometry3D_0.TriangleIndices.Add(count + 1);
					meshGeometry3D_0.TriangleIndices.Add(count + 2);
					flag = true;
				}
			}
			foreach (Edge edge3 in item5.Edges)
			{
				IList<XYZ> list3 = edge3.Tessellate();
				if (list3 == null || list3.Count < 2)
				{
					continue;
				}
				for (int j = 0; j < list3.Count - 1; j++)
				{
					Point3D point3D_ = vZwnHd2FNA4(list3[j], xyz_0, xyz_1, xyz_2, xyz_3, bool_5, double_13, double_17);
					Point3D point3D_2 = vZwnHd2FNA4(list3[j + 1], xyz_0, xyz_1, xyz_2, xyz_3, bool_5, double_13, double_17);
					if (!bool_5)
					{
						if (point3D_.Y > double_14 + double_13 + 50.0 && point3D_2.Y > double_14 + double_13 + 50.0)
						{
							continue;
						}
					}
					else if (point3D_.Y < 0.0 - double_14 - double_13 - 50.0 && point3D_2.Y < 0.0 - double_14 - double_13 - 50.0)
					{
						continue;
					}
					WCGnUVZM9FD(meshGeometry3D_1, point3D_, point3D_2, 1.2);
				}
			}
		}
		if (!flag || !(double_15 <= double_16))
		{
			double_15 = -250.0;
			double_16 = 250.0;
		}
		return flag;
	}

	private static Point3D vZwnHd2FNA4(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, bool bool_5, double double_13, double double_14)
	{
		XYZ xYZ = xyz_0 - xyz_1;
		double x = xYZ.DotProduct(xyz_2) * 304.8;
		double num = xYZ.DotProduct(xyz_3) * 304.8;
		double z = xYZ.DotProduct(xyz_4) * 304.8;
		double y;
		if (!bool_5)
		{
			double val = num - double_14;
			y = Math.Max(0.0, val) + double_13;
		}
		else
		{
			double val2 = num - double_14;
			y = Math.Min(0.0, val2) - double_13;
		}
		return new Point3D(x, y, z);
	}

	private static void DmenHpfD6Uf(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_13, double double_14, double double_15, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		double double_16 = double_13 / 2.0;
		double double_17 = double_13 * 0.92;
		double num = double_13 * 0.65;
		double num2 = double_13 * 0.8;
		double num3 = 3.5;
		double double_18 = double_13 * 1.05;
		double num4 = 0.0 - (double_15 / 2.0 + double_14);
		double num5 = double_15 / 2.0 + double_14;
		VN4nHtooHdv(model3DGroup_0, point3D_0, double_17, num4 - num, num4, vector3D_0, vector3D_1, vector3D_2, color_0, lineMesh);
		System.Windows.Media.Color color_1 = System.Windows.Media.Color.FromRgb(148, 163, 184);
		gyMnHzU5apA(model3DGroup_0, point3D_0, double_18, num5, num5 + num3, 12, vector3D_0, vector3D_1, vector3D_2, color_1);
		VN4nHtooHdv(model3DGroup_0, point3D_0, double_17, num5 + num3, num5 + num3 + num2, vector3D_0, vector3D_1, vector3D_2, color_0, lineMesh);
		double double_19 = num5 + num3 + num2 + 6.0;
		gyMnHzU5apA(model3DGroup_0, point3D_0, double_16, num4, double_19, 12, vector3D_0, vector3D_1, vector3D_2, color_0);
	}

	private static void VN4nHtooHdv(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_13, double double_14, double double_15, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[6];
		Point3D[] array2 = new Point3D[6];
		for (int i = 0; i < 6; i++)
		{
			double num = (double)i * Math.PI / 3.0;
			double x = double_13 * Math.Cos(num);
			double z = double_13 * Math.Sin(num);
			array[i] = UPInULPY9AJ(new Point3D(x, double_14, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
			array2[i] = UPInULPY9AJ(new Point3D(x, double_15, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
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
				WCGnUVZM9FD(lineMesh, array[n], array[num3], 1.2);
				WCGnUVZM9FD(lineMesh, array2[n], array2[num3], 1.2);
				WCGnUVZM9FD(lineMesh, array[n], array2[n], 1.2);
			}
		}
	}

	private static void gyMnHzU5apA(Model3DGroup model3DGroup_0, Point3D point3D_0, double double_13, double double_14, double double_15, int int_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[int_0];
		Point3D[] array2 = new Point3D[int_0];
		for (int i = 0; i < int_0; i++)
		{
			double num = (double)i * 2.0 * Math.PI / (double)int_0;
			double x = double_13 * Math.Cos(num);
			double z = double_13 * Math.Sin(num);
			array[i] = UPInULPY9AJ(new Point3D(x, double_14, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
			array2[i] = UPInULPY9AJ(new Point3D(x, double_15, z), point3D_0, vector3D_0, vector3D_1, vector3D_2);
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

	private static void WCGnUVZM9FD(MeshGeometry3D meshGeometry3D_0, Point3D point3D_0, Point3D point3D_1, double double_13 = 1.6)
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

	private static void Ir7nUnsQZbj(Model3DGroup model3DGroup_0, IReadOnlyList<Point3D> ireadOnlyList_0, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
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
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null && ireadOnlyList_0.Count >= 8)
		{
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[0], ireadOnlyList_0[1]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[1], ireadOnlyList_0[2]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[2], ireadOnlyList_0[3]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[3], ireadOnlyList_0[0]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[4], ireadOnlyList_0[5]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[5], ireadOnlyList_0[6]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[6], ireadOnlyList_0[7]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[7], ireadOnlyList_0[4]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[0], ireadOnlyList_0[4]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[1], ireadOnlyList_0[5]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[2], ireadOnlyList_0[6]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[3], ireadOnlyList_0[7]);
		}
	}

	private static void bSAnUsTl7h0(Model3DGroup model3DGroup_0, IReadOnlyList<Point3D> ireadOnlyList_0, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		foreach (Point3D item in ireadOnlyList_0)
		{
			meshGeometry3D.Positions.Add(item);
		}
		int[] array = new int[24]
		{
			0, 1, 2, 3, 5, 4, 0, 3, 4, 0,
			4, 1, 1, 4, 5, 1, 5, 2, 2, 5,
			3, 2, 3, 0
		};
		foreach (int value in array)
		{
			meshGeometry3D.TriangleIndices.Add(value);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		if (lineMesh != null && ireadOnlyList_0.Count >= 6)
		{
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[0], ireadOnlyList_0[1]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[1], ireadOnlyList_0[2]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[2], ireadOnlyList_0[0]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[3], ireadOnlyList_0[4]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[4], ireadOnlyList_0[5]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[5], ireadOnlyList_0[3]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[0], ireadOnlyList_0[3]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[1], ireadOnlyList_0[4]);
			WCGnUVZM9FD(lineMesh, ireadOnlyList_0[2], ireadOnlyList_0[5]);
		}
	}

	private static void VHonUHvyygo(Model3DGroup model3DGroup_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		Ir7nUnsQZbj(model3DGroup_0, new Point3D[8]
		{
			UPInULPY9AJ(new Point3D(double_13, double_15, double_17), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_14, double_15, double_17), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_14, double_16, double_17), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_13, double_16, double_17), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_13, double_15, double_18), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_14, double_15, double_18), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_14, double_16, double_18), point3D_0, vector3D_0, vector3D_1, vector3D_2),
			UPInULPY9AJ(new Point3D(double_13, double_16, double_18), point3D_0, vector3D_0, vector3D_1, vector3D_2)
		}, color_0, lineMesh);
	}

	private static void gSonUUyeFC3(Model3DGroup model3DGroup_0, List<Point> list_3, double double_13, Point3D point3D_0, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2, System.Windows.Media.Color color_0, MeshGeometry3D? lineMesh = null)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (list_3 == null || list_3.Count < 3 || !(double_13 > 0.0))
		{
			return;
		}
		int count = list_3.Count;
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		double num = double_13 / 2.0;
		Point3D[] array = new Point3D[2 * count];
		for (int i = 0; i < count; i++)
		{
			Point val = list_3[i];
			array[i] = point3D_0 + vector3D_0 * val.X + vector3D_1 * val.Y - vector3D_2 * num;
			meshGeometry3D.Positions.Add(array[i]);
		}
		for (int j = 0; j < count; j++)
		{
			Point val2 = list_3[j];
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
				WCGnUVZM9FD(lineMesh, array[n], array[num3]);
				WCGnUVZM9FD(lineMesh, array[count + n], array[count + num3]);
				WCGnUVZM9FD(lineMesh, array[n], array[count + n]);
			}
		}
	}

	private static Point3D UPInULPY9AJ(Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_0, Vector3D vector3D_1, Vector3D vector3D_2)
	{
		return new Point3D(point3D_1.X + point3D_0.X * vector3D_0.X + point3D_0.Y * vector3D_1.X + point3D_0.Z * vector3D_2.X, point3D_1.Y + point3D_0.X * vector3D_0.Y + point3D_0.Y * vector3D_1.Y + point3D_0.Z * vector3D_2.Y, point3D_1.Z + point3D_0.X * vector3D_0.Z + point3D_0.Y * vector3D_1.Z + point3D_0.Z * vector3D_2.Z);
	}

	private void n1bnUCX9I6j()
	{
		if (g2vnU1rW1vF != null)
		{
			double num = HF3nU6CeSKH * Math.PI / 180.0;
			double num2 = RPmnUrFE0D4 * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			Vector3D vector3D = new Vector3D(num3 * Math.Sin(num), (0.0 - num3) * Math.Cos(num), Math.Sin(num2));
			if (vector3D.Length < 1E-06)
			{
				vector3D = new Vector3D(1.0, -1.0, 1.0);
			}
			vector3D.Normalize();
			double num4 = 3000.0;
			Point3D point3D = new Point3D(fCvnU04XKKY, 0.0, vRlnU2nQdso);
			((ProjectionCamera)g2vnU1rW1vF).Position = point3D + vector3D * num4;
			((ProjectionCamera)g2vnU1rW1vF).LookDirection = point3D - ((ProjectionCamera)g2vnU1rW1vF).Position;
			((ProjectionCamera)g2vnU1rW1vF).UpDirection = ((Math.Abs(Vector3D.DotProduct(vector3D, new Vector3D(0.0, 0.0, 1.0))) <= 0.97) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(0.0, 1.0, 0.0));
			double num5 = 1100.0;
			((OrthographicCamera)g2vnU1rW1vF).Width = Math.Max(50.0, num5 / Math.Max(0.08, DRPnUXJJX3S));
			((ProjectionCamera)g2vnU1rW1vF).NearPlaneDistance = 1.0;
			((ProjectionCamera)g2vnU1rW1vF).FarPlaneDistance = num4 * 5.0;
			bBLnHqX4sej(darnHQc7t4b());
		}
	}

	private void wkCnUi282Is(object sender, MouseWheelEventArgs e)
	{
		double num = ((e.Delta <= 0) ? 0.87 : 1.15);
		DRPnUXJJX3S *= num;
		DRPnUXJJX3S = Math.Min(10.0, Math.Max(0.1, DRPnUXJJX3S));
		n1bnUCX9I6j();
	}

	private void fC3nUefd8DA(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CIynUfn4E6c = e.GetPosition(this);
		if (Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119) || e.ChangedButton == MouseButton.Middle)
		{
			f7GnUIYh9ru = true;
		}
		else
		{
			tuPnUydoTo3 = true;
		}
		if (sender is UIElement uIElement)
		{
			uIElement.CaptureMouse();
		}
	}

	private void AvnnUl96S3e(object sender, MouseButtonEventArgs e)
	{
		f7GnUIYh9ru = false;
		tuPnUydoTo3 = false;
		if (sender is UIElement uIElement)
		{
			uIElement.ReleaseMouseCapture();
		}
	}

	private void fP5nUM76fJu(object sender, MouseEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (tuPnUydoTo3)
		{
			Point position = e.GetPosition(this);
			double num = position.X - CIynUfn4E6c.X;
			double num2 = position.Y - CIynUfn4E6c.Y;
			CIynUfn4E6c = position;
			HF3nU6CeSKH += num * 0.5;
			RPmnUrFE0D4 -= num2 * 0.5;
			RPmnUrFE0D4 = Math.Min(89.0, Math.Max(-89.0, RPmnUrFE0D4));
			n1bnUCX9I6j();
		}
		else if (f7GnUIYh9ru)
		{
			Point position2 = e.GetPosition(this);
			double num3 = position2.X - CIynUfn4E6c.X;
			double num4 = position2.Y - CIynUfn4E6c.Y;
			CIynUfn4E6c = position2;
			fCvnU04XKKY += num3 * 2.0;
			vRlnU2nQdso -= num4 * 2.0;
			n1bnUCX9I6j();
		}
	}

	private void SEUnU91oshv(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelFrontPlateSpliceConfig ecHTFoutHZj = darnHQc7t4b();
			SteelFrontPlateSpliceConfigStorage.s1wTHJFDd6P(ecHTFoutHZj);
			KjUnUZNg3o2.kgGcpqej0y((UIApplication app) =>
			{
				Document document = app.ActiveUIDocument.Document;
				FamilyInstance element_ = (FamilyInstance)((document.GetElement(((Element)stHnURGmXH3).Id) as FamilyInstance) ?? stHnURGmXH3);
				FamilyInstance To0TFAobBwF = (FamilyInstance)((document.GetElement(((Element)kTrnUJ0eTE7).Id) as FamilyInstance) ?? kTrnUJ0eTE7);
				SteelFrontPlateSpliceConfig? steelFrontPlateSpliceConfig = SteelFrontPlateSpliceConfigStorage.A5yTHPw6AwD(element_).FirstOrDefault((SteelFrontPlateSpliceConfig c) => c.Beam2Id == To0TFAobBwF.Id.bqynAg4Pog4().ToString());
				object obj;
				if (steelFrontPlateSpliceConfig == null)
				{
					obj = null;
				}
				else
				{
					obj = steelFrontPlateSpliceConfig.CreatedHandles;
					if (obj != null)
					{
						goto IL_008f;
					}
				}
				obj = new List<string>();
				goto IL_008f;
				IL_008f:
				List<string> list_ = (List<string>)obj;
				if (!SteelFrontPlateSpliceService.PpbslYqgRwT(document, element_, To0TFAobBwF, ecHTFoutHZj, list_, out var list_2))
				{
					MessageBox.Show("Tao lien ket that bai: " + SteelFrontPlateSpliceService.LastErrorMessage, "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Hand);
				}
				else
				{
					ecHTFoutHZj.CreatedHandles = list_2;
					SteelFrontPlateSpliceConfigStorage.vTITH386TRI(element_, ecHTFoutHZj);
				}
			});
			KPinUPnK8uV.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi gui hanh dong dung hinh: " + ex.Message, "HT-Structural");
		}
	}

	private void OWonUx8kPYD(object sender, RoutedEventArgs e)
	{
		try
		{
			SteelFrontPlateSpliceConfig duoTFYp3Du9 = darnHQc7t4b();
			Hide();
			KjUnUZNg3o2.kgGcpqej0y((UIApplication app) =>
			{
				UIDocument activeUIDocument = app.ActiveUIDocument;
				Document hyLTFpoSixy = activeUIDocument.Document;
				SelectionPromptBanner.Show("Dựng hàng loạt", "Quét chọn nhiều dầm thép để gán liên kết đối đầu tự động...");
				IList<Autodesk.Revit.DB.Reference> list;
				try
				{
					list = activeUIDocument.Selection.PickObjects(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Quét chọn các dầm thép cần gán liên kết");
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					return;
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				if (list == null || list.Count < 2)
				{
					MessageBox.Show("Vui long chon it nhat 2 dam thep doi dau nhau.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					List<FamilyInstance> list2 = (from r in list
						select hyLTFpoSixy.GetElement(r) as FamilyInstance into b
						where b != null
						select b).ToList();
					int num = 0;
					for (int num2 = 0; num2 < list2.Count; num2++)
					{
						for (int num3 = num2 + 1; num3 < list2.Count; num3++)
						{
							FamilyInstance familyInstance = list2[num2];
							FamilyInstance familyInstance2 = list2[num3];
							List<Solid> solids = SteelFrontPlateSpliceService.LqPsMxU1lgo(familyInstance);
							List<Solid> solids2 = SteelFrontPlateSpliceService.LqPsMxU1lgo(familyInstance2);
							bool flag = SteelFrontPlateSpliceService.Xp0sMCEX95t(familyInstance, solids, out var xyz_, out var xyz_2, out var xyz_3, out var double_);
							bool flag2 = SteelFrontPlateSpliceService.Xp0sMCEX95t(familyInstance2, solids2, out var xyz_4, out var xyz_5, out xyz_3, out double_);
							if (!flag || !flag2)
							{
								continue;
							}
							double val = xyz_.DistanceTo(xyz_4);
							double val2 = xyz_.DistanceTo(xyz_5);
							double val3 = xyz_2.DistanceTo(xyz_4);
							if (!(Math.Min(val2: Math.Min(val3, xyz_2.DistanceTo(xyz_5)), val1: Math.Min(val, val2)) * 304.8 < 800.0))
							{
								continue;
							}
							SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig = SteelFrontPlateSpliceConfigStorage.RpATHZRxKWA(familyInstance, familyInstance2.Id.bqynAg4Pog4().ToString());
							object obj;
							if (steelFrontPlateSpliceConfig == null)
							{
								obj = null;
							}
							else
							{
								obj = steelFrontPlateSpliceConfig.CreatedHandles;
								if (obj != null)
								{
									goto IL_01d1;
								}
							}
							obj = new List<string>();
							goto IL_01d1;
							IL_01d1:
							List<string> list_ = (List<string>)obj;
							SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig2 = JsonConvert.DeserializeObject<SteelFrontPlateSpliceConfig>(JsonConvert.SerializeObject(duoTFYp3Du9));
							steelFrontPlateSpliceConfig2.Beam1Id = familyInstance.Id.bqynAg4Pog4().ToString();
							steelFrontPlateSpliceConfig2.Beam2Id = familyInstance2.Id.bqynAg4Pog4().ToString();
							if (SteelFrontPlateSpliceService.PpbslYqgRwT(hyLTFpoSixy, familyInstance, familyInstance2, steelFrontPlateSpliceConfig2, list_, out var list_2))
							{
								steelFrontPlateSpliceConfig2.CreatedHandles = list_2;
								SteelFrontPlateSpliceConfigStorage.vTITH386TRI(familyInstance, steelFrontPlateSpliceConfig2);
								num++;
							}
						}
					}
					MessageBox.Show($"Hoan thanh tao {num} lien ket mat bich doi dau.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
			});
			KPinUPnK8uV.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi dung hang loat: " + ex.Message, "HT-Structural");
		}
		finally
		{
			Show();
		}
	}

	private void XJbnUm8Anjg(object sender, RoutedEventArgs e)
	{
		try
		{
			Hide();
			KjUnUZNg3o2.kgGcpqej0y((UIApplication uiapplication_1) =>
			{
				UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
				Document document = activeUIDocument.Document;
				SelectionPromptBanner.Show("Sao Chép Mẫu", "Chon mot dầm da co lien ket doi dau de lay thong so...");
				try
				{
					Autodesk.Revit.DB.Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon dầm lay thong so");
					if (reference != null && document.GetElement(reference) is FamilyInstance element_)
					{
						List<SteelFrontPlateSpliceConfig> list = SteelFrontPlateSpliceConfigStorage.A5yTHPw6AwD(element_);
						if (list != null && list.Count > 0)
						{
							jJYnH64n4m3(list[0]);
							C2FnHuO1f8P();
							MessageBox.Show("Da sao chep thong so thanh cong.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						else
						{
							MessageBox.Show("Dam duoc chon khong co du lieu lien ket doi dau.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
			});
			KPinUPnK8uV.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi copy thong so: " + ex.Message, "HT-Structural");
		}
		finally
		{
			Show();
		}
	}

	private void OwSnUjxu9gq(object sender, RoutedEventArgs e)
	{
		MrQnHBJl0mM();
	}

	private void poTnUNtmL27(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private XYZ LLcnUc9sDR3(Curve curve_0, Curve curve_1)
	{
		return SteelFrontPlateSpliceService.rLesMU87pEK(curve_0, curve_1);
	}


	[CompilerGenerated]
	private void oK3nUTO3slF(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		SelectionPromptBanner.Show("Sao Chép Mẫu", "Chon mot dầm da co lien ket doi dau de lay thong so...");
		try
		{
			Autodesk.Revit.DB.Reference reference = activeUIDocument.Selection.PickObject(ObjectType.Element, new FrontPlateSpliceBeamSelectionFilter(), "Chon dầm lay thong so");
			if (reference != null && document.GetElement(reference) is FamilyInstance element_)
			{
				List<SteelFrontPlateSpliceConfig> list = SteelFrontPlateSpliceConfigStorage.A5yTHPw6AwD(element_);
				if (list != null && list.Count > 0)
				{
					jJYnH64n4m3(list[0]);
					C2FnHuO1f8P();
					MessageBox.Show("Da sao chep thong so thanh cong.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Dam duoc chon khong co du lieu lien ket doi dau.", "HT-Structural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
		}
	}

	internal static bool YIMeuIhaCMTGL7cipWiI()
	{
		return VYatSXhaLeq7RUJoom3r == null;
	}
}
