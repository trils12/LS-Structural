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
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows.ModelFoundation;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Foundation.Main;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ModelFoundationWindow : BaseWindow, IComponentConnector
{
	private sealed class KQC6IjTYS3ZunirbkUsY : ISelectionFilter
	{
		internal static object F9NpMBr0vipQc5b6nacb;

		public bool AllowElement(Element element_0)
		{
			if (element_0.Category.Id.bqynAg4Pog4() == -2001330)
			{
				return true;
			}
			return element_0.Category.Id.bqynAg4Pog4() == -2000100;
		}

		public bool AllowReference(Autodesk.Revit.DB.Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool GLK6bZr0BqLiYftYeA7N()
		{
			return F9NpMBr0vipQc5b6nacb == null;
		}
	}

	private readonly UIDocument K3kn9GMB4ch;

	private readonly Document hXAn9h0FgCH;

	private readonly ModelFoundationHandler piIn9w3Uyu0;

	private readonly ExternalEvent I4wn9QBjvkB;

	private bool SFkn96JLEmS = true;

	private bool Epun9rsYD7l;

	private double AsLn9X14uAG = 125.0 / 127.0;

	private ModelFoundationSettings fLOn90oQpEb;

	private string KkIn92kkpj7 = "Bottom";

	private string CIin9fTYdol = "Middle";

	private double cmBn9IqGUeN;

	private double ofWn9yAB8Qw;

	private bool wKbn9S4htxD;

	private List<(double, double)> BUan9W1BiCP = new List<(double, double)>();

	private bool Qbmn989WPA9;

	internal static object hP1jhqha8Ft8LFHe88sy;

	public ModelFoundationWindow(UIDocument uidocument_1)
	{
		try
		{
			K3kn9GMB4ch = uidocument_1 ?? throw new ArgumentNullException("uiDoc");
			Document document = uidocument_1.Document;
			if (document != null)
			{
				hXAn9h0FgCH = document;
				piIn9w3Uyu0 = new ModelFoundationHandler(this);
				I4wn9QBjvkB = ExternalEvent.Create(piIn9w3Uyu0);
				InitializeComponent();
				fLOn90oQpEb = ModelFoundationSettings.Load();
				Nu9nM1b8r7d();
				Loaded += (object sender, RoutedEventArgs e) =>
				{
					try
					{
						avynMF2Ga8s();
						switch (Kh5n9mu832Y())
						{
						default:
							if (spPileCountInput != null)
							{
								((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Collapsed;
							}
							if (spOffsetOptions != null)
							{
								((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Visible;
							}
							if (txtGuide2 != null)
							{
								txtGuide2.Text = "• Khoảng cách A tự động tính = 3*D, nhập B (mép cọc-đài)";
							}
							if (txtGuide3 != null)
							{
								txtGuide3.Text = "• Chọn loại cọc, tham số D, loại đài móng và Level";
							}
							break;
						case 11:
							if (spPileCountInput != null)
							{
								((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Visible;
							}
							if (spOffsetOptions != null)
							{
								((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Collapsed;
							}
							if (txtGuide2 != null)
							{
								txtGuide2.Text = "• Nhập số cọc X, Y. Khoảng cách A tự động tính = 3*D";
							}
							if (txtGuide3 != null)
							{
								txtGuide3.Text = "• Nhập B (mép cọc-đài), chọn loại cọc, tham số D, loại đài móng và Level";
							}
							break;
						case 7:
							if (spPileCountInput != null)
							{
								((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Collapsed;
							}
							if (spOffsetOptions != null)
							{
								((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Collapsed;
							}
							if (txtGuide2 != null)
							{
								txtGuide2.Text = "• Khoảng cách A tự động tính = 3*D, nhập B (mép cọc-đài)";
							}
							if (txtGuide3 != null)
							{
								txtGuide3.Text = "• Chọn loại cọc, tham số D, loại đài móng và Level";
							}
							break;
						}
						RLOnM4dlOl5();
					}
					catch (Exception ex2)
					{
						MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					}
				};
				if (txtA != null)
				{
					((TextBoxBase)txtA).TextChanged += MI8nMgiIKYE;
				}
				if (txtB != null)
				{
					((TextBoxBase)txtB).TextChanged += (object sender, TextChangedEventArgs e) =>
					{
						if (!wKbn9S4htxD)
						{
							syanMK3jl7i();
						}
						RLOnM4dlOl5();
					};
				}
				if (txtRotation != null)
				{
					((TextBoxBase)txtRotation).TextChanged += (object sender, TextChangedEventArgs e) =>
					{
						RLOnM4dlOl5();
					};
				}
				if (txtD != null)
				{
					((TextBoxBase)txtD).TextChanged += STmnMaLWo90;
				}
				if (txtOffsetPileToEdgeX != null)
				{
					((TextBoxBase)txtOffsetPileToEdgeX).TextChanged += (object sender, TextChangedEventArgs e) =>
					{
						RLOnM4dlOl5();
					};
				}
				if (txtOffsetPileToEdgeY != null)
				{
					((TextBoxBase)txtOffsetPileToEdgeY).TextChanged += (object sender, TextChangedEventArgs e) =>
					{
						RLOnM4dlOl5();
					};
				}
				if (btnSaveSettings != null)
				{
					((ButtonBase)btnSaveSettings).Click += vWcnMIWBfFY;
				}
				if (btnCreate != null)
				{
					((ButtonBase)btnCreate).Click += kv6nMpdt0Jp;
				}
				if (btnCancel != null)
				{
					((ButtonBase)btnCancel).Click += (object sender, RoutedEventArgs e) =>
					{
						Close();
					};
				}
				return;
			}
			throw new ArgumentNullException("Document");
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), "Lỗi nghiêm trọng", MessageBoxButton.OK, MessageBoxImage.Hand);
			throw;
		}
	}

	private void vWcnMIWBfFY(object sender, RoutedEventArgs e)
	{
		try
		{
			TnvnMYFFmD6();
			MessageBox.Show(this, Strings.Common_Msg_SavedSuccessfully, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void mJ0nMyI0DQw(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (Kh5n9mu832Y() != 11)
			{
				if (spPileCountInput != null)
				{
					((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Collapsed;
				}
				if (spOffsetOptions != null)
				{
					((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Visible;
				}
				if (cbEdge != null && ((Selector)cbEdge).SelectedIndex < 0)
				{
					((Selector)cbEdge).SelectedIndex = 0;
				}
				if (txtGuide2 != null)
				{
					txtGuide2.Text = "• Khoảng cách A tự động tính = 3*D, nhập B (mép cọc-đài)";
				}
				if (txtGuide3 != null)
				{
					txtGuide3.Text = "• Chọn loại cọc, tham số D, loại đài móng và Level";
				}
			}
			else
			{
				if (spPileCountInput != null)
				{
					((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Visible;
				}
				if (spOffsetOptions != null)
				{
					((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Visible;
				}
				if (txtGuide2 != null)
				{
					txtGuide2.Text = "• Nhập số cọc X, Y. Khoảng cách A tự động tính = 3*D";
				}
				if (txtGuide3 != null)
				{
					txtGuide3.Text = "• Nhập B (mép cọc-đài), chọn loại cọc, tham số D, loại đài móng và Level";
				}
			}
			RLOnM4dlOl5();
		}
		catch (Exception)
		{
		}
	}

	private void wN0nMSGQHwB(object sender, RoutedEventArgs e)
	{
		wKbn9S4htxD = ((System.Windows.Controls.Primitives.ToggleButton)chkOffsetMode)?.IsChecked.GetValueOrDefault() ?? false;
		if (gridOffsetControls != null)
		{
			((UIElement)gridOffsetControls).IsEnabled = wKbn9S4htxD;
		}
		if (!wKbn9S4htxD)
		{
			syanMK3jl7i();
		}
		else
		{
			JURnM52Ua7V();
		}
		RLOnM4dlOl5();
	}

	private void OYVnMW5CcAK(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)cbEdge)?.SelectedItem is ComboBoxItem { Tag: string tag })
		{
			KkIn92kkpj7 = tag;
			CIin9fTYdol = "Middle";
			JURnM52Ua7V();
			RLOnM4dlOl5();
		}
	}

	private void BkSnM8u9X9l(object sender, RoutedEventArgs e)
	{
		object obj = rbPositionLeft;
		if (obj == null || ((System.Windows.Controls.Primitives.ToggleButton)obj).IsChecked != true)
		{
			object obj2 = rbPositionMiddle;
			if (obj2 != null && ((System.Windows.Controls.Primitives.ToggleButton)obj2).IsChecked == true)
			{
				CIin9fTYdol = "Middle";
			}
			else
			{
				object obj3 = rbPositionRight;
				if (obj3 != null && ((System.Windows.Controls.Primitives.ToggleButton)obj3).IsChecked == true)
				{
					CIin9fTYdol = ((KkIn92kkpj7 == "Left" || KkIn92kkpj7 == "Right") ? "Top" : "Right");
				}
			}
		}
		else
		{
			CIin9fTYdol = ((KkIn92kkpj7 == "Left" || KkIn92kkpj7 == "Right") ? "Bottom" : "Left");
		}
		RLOnM4dlOl5();
	}

	private void JURnM52Ua7V()
	{
		if (rbPositionLeft == null || rbPositionMiddle == null || rbPositionRight == null)
		{
			return;
		}
		if (KkIn92kkpj7 == "Left" || KkIn92kkpj7 == "Right")
		{
			((ContentControl)rbPositionLeft).Content = "Dưới";
			((ContentControl)rbPositionMiddle).Content = "Giữa";
			((ContentControl)rbPositionRight).Content = "Trên";
		}
		else
		{
			((ContentControl)rbPositionLeft).Content = "Trái";
			((ContentControl)rbPositionMiddle).Content = "Giữa";
			((ContentControl)rbPositionRight).Content = "Phải";
		}
		if (CIin9fTYdol == "Middle")
		{
			((System.Windows.Controls.Primitives.ToggleButton)rbPositionMiddle).IsChecked = true;
		}
		else if (!(CIin9fTYdol == "Left") && !(CIin9fTYdol == "Bottom"))
		{
			if (CIin9fTYdol == "Right" || CIin9fTYdol == "Top")
			{
				((System.Windows.Controls.Primitives.ToggleButton)rbPositionRight).IsChecked = true;
			}
		}
		else
		{
			((System.Windows.Controls.Primitives.ToggleButton)rbPositionLeft).IsChecked = true;
		}
	}

	private void fnHnMucLdnF(object sender, TextChangedEventArgs e)
	{
		RLOnM4dlOl5();
	}

	private void Nu9nM1b8r7d()
	{
		try
		{
			List<ElementDisplayItem<FamilySymbol>> list = (from sym in new FilteredElementCollector(hXAn9h0FgCH).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType().OfType<FamilySymbol>()
				where BbknMoeHn29(sym)
				orderby sym.FamilyName, sym.Name
				select new ElementDisplayItem<FamilySymbol>(uTMnMkDsmVT(sym), sym)).ToList();
			((ItemsControl)cbPileType).ItemsSource = list;
			if (list.Count > 0)
			{
				((Selector)cbPileType).SelectedIndex = 0;
			}
			List<ElementDisplayItem<FloorType>> list2 = yWrnMA78M6T();
			((ItemsControl)cbFoundationType).ItemsSource = list2;
			if (list2.Count > 0)
			{
				((Selector)cbFoundationType).SelectedIndex = 0;
			}
			((ItemsControl)cbBlindingType).ItemsSource = list2;
			if (list2.Count > 0)
			{
				((Selector)cbBlindingType).SelectedIndex = 0;
			}
			List<ElementDisplayItem<Level>> list3 = (from level in new FilteredElementCollector(hXAn9h0FgCH).OfClass(typeof(Level)).OfType<Level>()
				orderby level.Elevation
				select new ElementDisplayItem<Level>(level.Name ?? $"ID {level.Id.bqynAg4Pog4()}", level)).ToList();
			((ItemsControl)cbLevel).ItemsSource = list3;
			if (list3.Count > 0)
			{
				ydknMqvmcpD();
			}
		}
		catch (Exception)
		{
		}
	}

	private void tj7nM7Q4FCT(object sender, SelectionChangedEventArgs e)
	{
		eujnMEb4Dbq();
		RLOnM4dlOl5();
	}

	private void cXenMOJ3Mhd(object sender, SelectionChangedEventArgs e)
	{
		if (sender == cbPileType)
		{
			ydknMqvmcpD();
			eujnMEb4Dbq();
		}
		RLOnM4dlOl5();
	}

	private void ydknMqvmcpD()
	{
		((ItemsControl)cbDiameterParam).ItemsSource = null;
		if (!(((Selector)cbPileType).SelectedItem is ElementDisplayItem<FamilySymbol> { Element: var element }))
		{
			return;
		}
		Document document = element.Document;
		List<FoundationParameterItem> list = new List<FoundationParameterItem>();
		foreach (Parameter parameter in element.Parameters)
		{
			if (parameter.StorageType == StorageType.Double && parameter.Definition != null)
			{
				list.Add(new FoundationParameterItem
				{
					Name = parameter.Definition.Name,
					IsInstance = false,
					ParameterName = parameter.Definition.Name,
					TypeParam = parameter
				});
			}
		}
		try
		{
			if (element.Family != null)
			{
				using Document document2 = document.EditFamily(element.Family);
				foreach (FamilyParameter GoTTY1RT1km in document2.FamilyManager.Parameters)
				{
					if (GoTTY1RT1km.StorageType == StorageType.Double && GoTTY1RT1km.Definition != null && !list.Any((FoundationParameterItem item) => item.ParameterName.Equals(GoTTY1RT1km.Definition.Name, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(new FoundationParameterItem
						{
							Name = GoTTY1RT1km.Definition.Name + " (Instance)",
							IsInstance = true,
							ParameterName = GoTTY1RT1km.Definition.Name,
							FamilyParam = GoTTY1RT1km
						});
					}
				}
			}
		}
		catch (Exception)
		{
		}
		List<FoundationParameterItem> list2 = list.OrderBy((FoundationParameterItem p) => p.Name).ToList();
		((ItemsControl)cbDiameterParam).ItemsSource = list2;
		string[] A2cTY5JSrWo = new string[6] { "D", "Diameter", "b", "B", "Width", "Radius" };
		FoundationParameterItem foundationParameterItem = list2.FirstOrDefault((FoundationParameterItem p) => A2cTY5JSrWo.Any((string n) => p.ParameterName.Equals(n, StringComparison.OrdinalIgnoreCase)));
		if (foundationParameterItem == null)
		{
			foundationParameterItem = list2.FirstOrDefault((FoundationParameterItem p) => A2cTY5JSrWo.Any((string n) => p.ParameterName.IndexOf(n, StringComparison.OrdinalIgnoreCase) >= 0));
		}
		if (foundationParameterItem != null)
		{
			((Selector)cbDiameterParam).SelectedItem = foundationParameterItem;
		}
		else if (list2.Count > 0)
		{
			((Selector)cbDiameterParam).SelectedIndex = 0;
		}
	}

	private void MI8nMgiIKYE(object sender, TextChangedEventArgs e)
	{
		if (!Epun9rsYD7l)
		{
			RLOnM4dlOl5();
		}
	}

	private void STmnMaLWo90(object sender, TextChangedEventArgs e)
	{
		if (!Epun9rsYD7l && LKen93eICZd(((System.Windows.Controls.TextBox)txtD).Text, out var double_) && double_ > 0.0)
		{
			AsLn9X14uAG = double_ * 0.0032808398950131233;
			double valueMm = 3.0 * double_;
			Epun9rsYD7l = true;
			SetText((System.Windows.Controls.TextBox)txtA, valueMm);
			Epun9rsYD7l = false;
			if (!wKbn9S4htxD)
			{
				syanMK3jl7i();
			}
			RLOnM4dlOl5();
		}
	}

	private void syanMK3jl7i()
	{
		if (txtOffsetPileToEdgeX != null && txtOffsetPileToEdgeY != null && !Epun9rsYD7l)
		{
			double double_ = 300.0;
			if (txtB != null)
			{
				LKen93eICZd(((System.Windows.Controls.TextBox)txtB).Text, out double_);
			}
			double value = AsLn9X14uAG * 304.8 / 2.0 + double_;
			Epun9rsYD7l = true;
			string text = Math.Round(value, 0).ToString();
			((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX).Text = text;
			((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY).Text = text;
			Epun9rsYD7l = false;
		}
	}

	private void eujnMEb4Dbq()
	{
		double num = 0.0;
		object selectedItem = ((Selector)cbDiameterParam).SelectedItem;
		FoundationParameterItem PT6TYgM4MBt = selectedItem as FoundationParameterItem;
		if (PT6TYgM4MBt != null)
		{
			if (PT6TYgM4MBt.IsInstance || PT6TYgM4MBt.TypeParam == null || !PT6TYgM4MBt.TypeParam.HasValue)
			{
				if (PT6TYgM4MBt.IsInstance && ((Selector)cbPileType).SelectedItem is ElementDisplayItem<FamilySymbol> elementDisplayItem2)
				{
					FamilySymbol meqTYK6BbJ3 = elementDisplayItem2.Element;
					FamilyInstance familyInstance = new FilteredElementCollector(hXAn9h0FgCH).OfCategory(BuiltInCategory.OST_StructuralFoundation).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>()
						.FirstOrDefault((FamilyInstance inst) => inst.GetTypeId() == meqTYK6BbJ3.Id);
					if (familyInstance != null)
					{
						Parameter parameter = familyInstance.LookupParameter(PT6TYgM4MBt.ParameterName);
						if (parameter != null && parameter.HasValue)
						{
							num = parameter.AsDouble();
						}
					}
					if (num <= 0.0 && meqTYK6BbJ3.Family != null)
					{
						try
						{
							using Document document = hXAn9h0FgCH.EditFamily(meqTYK6BbJ3.Family);
							FamilyManager familyManager = document.FamilyManager;
							FamilyType familyType = null;
							foreach (FamilyType type in familyManager.Types)
							{
								if (type.Name == meqTYK6BbJ3.Name)
								{
									familyType = type;
									break;
								}
							}
							if (familyType != null)
							{
								FamilyParameter familyParameter = familyManager.Parameters.Cast<FamilyParameter>().FirstOrDefault((FamilyParameter p) => p.Definition.Name.Equals(PT6TYgM4MBt.ParameterName, StringComparison.OrdinalIgnoreCase));
								if (familyParameter != null && familyType.HasValue(familyParameter))
								{
									double? num2 = familyType.AsDouble(familyParameter);
									if (num2.HasValue)
									{
										num = num2.Value;
									}
								}
							}
						}
						catch (Exception)
						{
						}
					}
				}
			}
			else
			{
				num = PT6TYgM4MBt.TypeParam.AsDouble();
			}
		}
		if (!(num > 0.0))
		{
			num = QQInMdcioc4((((Selector)cbPileType).SelectedItem as ElementDisplayItem<FamilySymbol>)?.Element);
		}
		if (num > 0.0)
		{
			AsLn9X14uAG = num;
			Epun9rsYD7l = true;
			SetText((System.Windows.Controls.TextBox)txtD, num * 304.8);
			Epun9rsYD7l = false;
			if (!wKbn9S4htxD)
			{
				syanMK3jl7i();
			}
		}
	}

	private void RLOnM4dlOl5()
	{
		try
		{
			if (!LKen93eICZd(((System.Windows.Controls.TextBox)txtD).Text, out var double_) || double_ <= 0.0)
			{
				AsLn9X14uAG = 125.0 / 127.0;
			}
			else
			{
				AsLn9X14uAG = double_ * 0.0032808398950131233;
			}
			double num = AsLn9X14uAG * 304.8;
			double num2 = 3.0 * num;
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtA).Text, out var double_2))
			{
				if (Math.Abs(double_2 - num2) > 1.0)
				{
					Epun9rsYD7l = true;
					SetText((System.Windows.Controls.TextBox)txtA, num2);
					Epun9rsYD7l = false;
					SFkn96JLEmS = true;
				}
			}
			else
			{
				SetText((System.Windows.Controls.TextBox)txtA, num2);
				SFkn96JLEmS = true;
			}
			MSun9nPKp83();
		}
		catch
		{
		}
	}

	private static bool BbknMoeHn29(object object_2)
	{
		if (object_2 == null)
		{
			return false;
		}
		Category category = ((Element)object_2).Category;
		if (category == null || category.Id?.bqynAg4Pog4() != -2001300)
		{
			string text = ((ElementType)object_2).FamilyName ?? string.Empty;
			string text2 = ((Element)object_2).Name ?? string.Empty;
			if (text.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("coc", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("coc", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private static string uTMnMkDsmVT(object object_2)
	{
		if (object_2 == null)
		{
			return "Unknown";
		}
		string text = ((ElementType)object_2).FamilyName ?? string.Empty;
		string text2 = ((Element)object_2).Name ?? string.Empty;
		if (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(text2))
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				return text2;
			}
			if (string.IsNullOrWhiteSpace(text2))
			{
				return text;
			}
			return text + " : " + text2;
		}
		return $"ID {((Element)object_2).Id.bqynAg4Pog4()}";
	}

	private List<ElementDisplayItem<FloorType>> yWrnMA78M6T()
	{
		return (from ft in new FilteredElementCollector(hXAn9h0FgCH).OfClass(typeof(FloorType)).OfType<FloorType>().Where((FloorType ft) =>
			{
				try
				{
					return ft.IsFoundationSlab;
				}
				catch
				{
					if (ft.Category?.Id?.bqynAg4Pog4() == -2001300)
					{
						return true;
					}
					string obj2 = ft.Name ?? string.Empty;
					string text = ft.FamilyName ?? string.Empty;
					if (obj2.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Foundation Slab", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					return false;
				}
			})
			orderby ft.Name
			select new ElementDisplayItem<FloorType>(ft.Name ?? $"ID {ft.Id.bqynAg4Pog4()}", ft)).ToList();
	}

	private void avynMF2Ga8s()
	{
		try
		{
			if (fLOn90oQpEb == null)
			{
				fLOn90oQpEb = ModelFoundationSettings.Load();
			}
			SetText((System.Windows.Controls.TextBox)txtA, fLOn90oQpEb.LastA);
			SetText((System.Windows.Controls.TextBox)txtB, fLOn90oQpEb.LastB);
			SetText((System.Windows.Controls.TextBox)txtRotation, fLOn90oQpEb.LastRotation);
			SetText(txtBlindingOffset, fLOn90oQpEb.LastBlindingOffset);
			if (fLOn90oQpEb.LastLayoutId > 0 && fLOn90oQpEb.LastLayoutId <= 11)
			{
				foreach (ComboBoxItem item in (IEnumerable)((ItemsControl)cbLayout).Items)
				{
					if (item.Tag != null && int.TryParse(item.Tag.ToString(), out var result) && result == fLOn90oQpEb.LastLayoutId)
					{
						((Selector)cbLayout).SelectedItem = item;
						break;
					}
				}
			}
			SetText((System.Windows.Controls.TextBox)txtPileCountX, fLOn90oQpEb.LastPileCountX);
			SetText((System.Windows.Controls.TextBox)txtPileCountY, fLOn90oQpEb.LastPileCountY);
			if (fLOn90oQpEb.LastOffsetPileToEdgeX <= 0.0)
			{
				syanMK3jl7i();
			}
			else
			{
				SetText((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX, fLOn90oQpEb.LastOffsetPileToEdgeX);
			}
			if (fLOn90oQpEb.LastOffsetPileToEdgeY <= 0.0)
			{
				syanMK3jl7i();
			}
			else
			{
				SetText((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY, fLOn90oQpEb.LastOffsetPileToEdgeY);
			}
			bool flag = false;
			if (!string.IsNullOrEmpty(fLOn90oQpEb.LastPileTypeId))
			{
				foreach (ElementDisplayItem<FamilySymbol> item2 in (IEnumerable)((ItemsControl)cbPileType).Items)
				{
					if (item2.Element.Id.ToString() == fLOn90oQpEb.LastPileTypeId)
					{
						((Selector)cbPileType).SelectedItem = item2;
						ydknMqvmcpD();
						flag = true;
						break;
					}
				}
			}
			if (!flag && ((Selector)cbPileType).SelectedItem != null)
			{
				ydknMqvmcpD();
			}
			if (!string.IsNullOrEmpty(fLOn90oQpEb.LastDiameterParamName) && ((ItemsControl)cbDiameterParam).ItemsSource is IEnumerable<FoundationParameterItem> enumerable)
			{
				foreach (FoundationParameterItem item3 in enumerable)
				{
					if (item3.Name == fLOn90oQpEb.LastDiameterParamName)
					{
						((Selector)cbDiameterParam).SelectedItem = item3;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(fLOn90oQpEb.LastFoundationTypeId))
			{
				foreach (ElementDisplayItem<FloorType> item4 in (IEnumerable)((ItemsControl)cbFoundationType).Items)
				{
					if (item4.Element.Id.ToString() == fLOn90oQpEb.LastFoundationTypeId)
					{
						((Selector)cbFoundationType).SelectedItem = item4;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(fLOn90oQpEb.LastBlindingTypeId))
			{
				foreach (ElementDisplayItem<FloorType> item5 in (IEnumerable)((ItemsControl)cbBlindingType).Items)
				{
					if (item5.Element.Id.ToString() == fLOn90oQpEb.LastBlindingTypeId)
					{
						((Selector)cbBlindingType).SelectedItem = item5;
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(fLOn90oQpEb.LastLevelId))
			{
				foreach (ElementDisplayItem<Level> item6 in (IEnumerable)((ItemsControl)cbLevel).Items)
				{
					if (item6.Element.Id.ToString() == fLOn90oQpEb.LastLevelId)
					{
						((Selector)cbLevel).SelectedItem = item6;
						break;
					}
				}
			}
			if (!wKbn9S4htxD)
			{
				syanMK3jl7i();
			}
		}
		catch
		{
		}
	}

	private void TnvnMYFFmD6()
	{
		try
		{
			if (fLOn90oQpEb == null)
			{
				fLOn90oQpEb = new ModelFoundationSettings();
			}
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtA).Text, out var double_))
			{
				fLOn90oQpEb.LastA = double_;
			}
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtB).Text, out var double_2))
			{
				fLOn90oQpEb.LastB = double_2;
			}
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtRotation).Text, out var double_3))
			{
				fLOn90oQpEb.LastRotation = double_3;
			}
			if (LKen93eICZd(txtBlindingOffset.Text, out var double_4))
			{
				fLOn90oQpEb.LastBlindingOffset = double_4;
			}
			int lastLayoutId = Kh5n9mu832Y();
			fLOn90oQpEb.LastLayoutId = lastLayoutId;
			if (((Selector)cbPileType).SelectedItem is ElementDisplayItem<FamilySymbol> elementDisplayItem2)
			{
				fLOn90oQpEb.LastPileTypeId = elementDisplayItem2.Element.Id.ToString();
			}
			if (((Selector)cbFoundationType).SelectedItem is ElementDisplayItem<FloorType> elementDisplayItem3)
			{
				fLOn90oQpEb.LastFoundationTypeId = elementDisplayItem3.Element.Id.ToString();
			}
			if (((Selector)cbBlindingType).SelectedItem is ElementDisplayItem<FloorType> elementDisplayItem4)
			{
				fLOn90oQpEb.LastBlindingTypeId = elementDisplayItem4.Element.Id.ToString();
			}
			if (((Selector)cbLevel).SelectedItem is ElementDisplayItem<Level> elementDisplayItem5)
			{
				fLOn90oQpEb.LastLevelId = elementDisplayItem5.Element.Id.ToString();
			}
			if (((Selector)cbDiameterParam).SelectedItem is FoundationParameterItem foundationParameterItem)
			{
				fLOn90oQpEb.LastDiameterParamName = foundationParameterItem.Name;
			}
			if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountX).Text, out var result) && result > 0)
			{
				fLOn90oQpEb.LastPileCountX = result;
			}
			if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountY).Text, out var result2) && result2 > 0)
			{
				fLOn90oQpEb.LastPileCountY = result2;
			}
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX).Text, out var double_5))
			{
				fLOn90oQpEb.LastOffsetPileToEdgeX = double_5;
			}
			if (LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY).Text, out var double_6))
			{
				fLOn90oQpEb.LastOffsetPileToEdgeY = double_6;
			}
			fLOn90oQpEb.Save();
		}
		catch (Exception ex)
		{
			throw new Exception(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), ex);
		}
	}

	private static double QQInMdcioc4(Element? element_0)
	{
		if (element_0 != null)
		{
			BuiltInParameter[] array = new BuiltInParameter[3]
			{
				BuiltInParameter.STRUCTURAL_FOUNDATION_WIDTH,
				BuiltInParameter.STRUCTURAL_FOUNDATION_LENGTH,
				BuiltInParameter.STRUCTURAL_BEND_DIR_ANGLE
			};
			int num = 0;
			double num2;
			while (true)
			{
				if (num < array.Length)
				{
					BuiltInParameter parameterId = array[num];
					Parameter parameter = element_0.get_Parameter(parameterId);
					if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
					{
						num2 = parameter.AsDouble();
						if (num2 > 0.0)
						{
							break;
						}
					}
					num++;
					continue;
				}
				string[] array2 = new string[5] { "D", "Diameter", "b", "B", "Width" };
				num = 0;
				double num3;
				while (true)
				{
					if (num < array2.Length)
					{
						string name = array2[num];
						Parameter parameter2 = element_0.LookupParameter(name);
						if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.HasValue)
						{
							num3 = parameter2.AsDouble();
							if (num3 > 0.0)
							{
								break;
							}
						}
						num++;
						continue;
					}
					return 0.0;
				}
				return num3;
			}
			return num2;
		}
		return 0.0;
	}

	private void SetText(System.Windows.Controls.TextBox box, double valueMm)
	{
		try
		{
			Epun9rsYD7l = true;
			box.Text = Math.Round(valueMm).ToString("0", CultureInfo.InvariantCulture);
		}
		finally
		{
			Epun9rsYD7l = false;
		}
	}

	private void SetText(System.Windows.Controls.TextBox box, int value)
	{
		try
		{
			Epun9rsYD7l = true;
			box.Text = value.ToString(CultureInfo.InvariantCulture);
		}
		finally
		{
			Epun9rsYD7l = false;
		}
	}

	private void kv6nMpdt0Jp(object sender, RoutedEventArgs e)
	{
		if (!LKen93eICZd(((System.Windows.Controls.TextBox)txtA).Text, out var _) || !LKen93eICZd(((System.Windows.Controls.TextBox)txtB).Text, out var _) || !LKen93eICZd(((System.Windows.Controls.TextBox)txtRotation).Text, out var _))
		{
			MessageBox.Show(this, Strings.Common_Msg_EnterValidABAngle, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		ElementDisplayItem<FamilySymbol> obj = ((Selector)cbPileType).SelectedItem as ElementDisplayItem<FamilySymbol>;
		ElementDisplayItem<FloorType> elementDisplayItem2 = ((Selector)cbFoundationType).SelectedItem as ElementDisplayItem<FloorType>;
		ElementDisplayItem<Level> elementDisplayItem3 = ((Selector)cbLevel).SelectedItem as ElementDisplayItem<Level>;
		if (obj != null && elementDisplayItem2 != null && elementDisplayItem3 != null)
		{
			TnvnMYFFmD6();
			I4wn9QBjvkB.Raise();
		}
		else
		{
			MessageBox.Show(this, Strings.Common_Msg_SelectPileAndLevel, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void Fr3nMtDInkT(UIApplication uiapplication_0)
	{
		UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
		Document document = activeUIDocument?.Document;
		if (activeUIDocument == null || document == null)
		{
			MessageBox.Show(this, Strings.Common_Msg_InvalidDocument, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		else
		{
			if (!LKen93eICZd(((System.Windows.Controls.TextBox)txtA).Text, out var double_) || !LKen93eICZd(((System.Windows.Controls.TextBox)txtB).Text, out var double_2) || !LKen93eICZd(((System.Windows.Controls.TextBox)txtRotation).Text, out var double_3))
			{
				return;
			}
			double double_4 = double_ * 0.0032808398950131233;
			double double_5 = double_2 * 0.0032808398950131233;
			double double_6 = V5Wn9ZsF1HY(double_3);
			if (AsLn9X14uAG <= 0.0)
			{
				AsLn9X14uAG = 125.0 / 127.0;
			}
			int num = Kh5n9mu832Y();
			ElementDisplayItem<FamilySymbol> elementDisplayItem2 = ((Selector)cbPileType).SelectedItem as ElementDisplayItem<FamilySymbol>;
			ElementDisplayItem<FloorType> elementDisplayItem3 = ((Selector)cbFoundationType).SelectedItem as ElementDisplayItem<FloorType>;
			ElementDisplayItem<FloorType> elementDisplayItem4 = ((Selector)cbBlindingType).SelectedItem as ElementDisplayItem<FloorType>;
			ElementDisplayItem<Level> elementDisplayItem5 = ((Selector)cbLevel).SelectedItem as ElementDisplayItem<Level>;
			if (elementDisplayItem2 == null || elementDisplayItem3 == null || elementDisplayItem5 == null)
			{
				return;
			}
			double double_7 = 0.0;
			if (elementDisplayItem4 != null && LKen93eICZd(txtBlindingOffset.Text, out var double_8))
			{
				double_7 = double_8 * 0.0032808398950131233;
			}
			double double_9 = D3Tn9j7IyR0(elementDisplayItem3.Element);
			Hide();
			IList<Autodesk.Revit.DB.Reference> BW8TYoP12t6;
			try
			{
				SelectionPromptBanner.Show("CHỌN CỘT ĐẶT MÓNG", "Chọn một hoặc nhiều cột để đặt đài móng", "Nhấn ESC hoặc Finish để hoàn tất");
				BW8TYoP12t6 = activeUIDocument.Selection.PickObjects(ObjectType.Element, new KQC6IjTYS3ZunirbkUsY(), "Chọn một hoặc nhiều cột kết cấu");
			}
			catch (OperationCanceledException)
			{
				Show();
				return;
			}
			catch (Exception ex2)
			{
				Show();
				MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				SelectionPromptBanner.kgo9bEPQU1();
			}
			if (BW8TYoP12t6 != null && BW8TYoP12t6.Count != 0)
			{
				if (wKbn9S4htxD && BW8TYoP12t6.Count > 0 && document.GetElement(BW8TYoP12t6[0]) is FamilyInstance familyInstance_)
				{
					(double, double)? tuple = KCmn9P6c0v4(familyInstance_);
					if (tuple.HasValue)
					{
						double ObPTYkBxP3e = tuple.Value.Item1 * 304.8;
						double HkxTYAUPCHw = tuple.Value.Item2 * 304.8;
						if (Math.Abs(ObPTYkBxP3e - HkxTYAUPCHw) >= 1.0)
						{
							cmBn9IqGUeN = tuple.Value.Item1;
							ofWn9yAB8Qw = tuple.Value.Item2;
							((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
							{
								if (lblColumnSize != null)
								{
									if (BW8TYoP12t6.Count <= 1)
									{
										((ContentControl)lblColumnSize).Content = $"{Math.Round(ObPTYkBxP3e):0} x {Math.Round(HkxTYAUPCHw):0} mm";
									}
									else
									{
										((ContentControl)lblColumnSize).Content = $"{Math.Round(ObPTYkBxP3e):0} x {Math.Round(HkxTYAUPCHw):0} mm (Cột đầu tiên - áp dụng cho tất cả cột)";
									}
									((System.Windows.Controls.Control)lblColumnSize).Foreground = Brushes.Black;
								}
							}));
						}
					}
				}
				FamilySymbol element = elementDisplayItem2.Element;
				FloorType element2 = elementDisplayItem3.Element;
				Level element3 = elementDisplayItem5.Element;
				int num2 = 0;
				List<string> list = new List<string>();
				Show();
				Activate();
				Focus();
				if (!document.IsModifiable)
				{
					using (Transaction transaction = new Transaction(document, $"Tạo móng cho {BW8TYoP12t6.Count} cột"))
					{
						try
						{
							transaction.Start();
							if (!element.IsActive)
							{
								element.Activate();
								document.Regenerate();
							}
							foreach (Autodesk.Revit.DB.Reference item in BW8TYoP12t6)
							{
								if (document.GetElement(item) is FamilyInstance { Location: LocationPoint location } familyInstance)
								{
									if (wKbn9S4htxD && num >= 1 && num <= 11)
									{
										(double, double)? tuple2 = KCmn9P6c0v4(familyInstance);
										if (tuple2.HasValue)
										{
											double num3 = cmBn9IqGUeN;
											double num4 = ofWn9yAB8Qw;
											cmBn9IqGUeN = tuple2.Value.Item1;
											ofWn9yAB8Qw = tuple2.Value.Item2;
											if (U3XnMzxahsJ(document, familyInstance, location.Point, num, double_4, double_5, AsLn9X14uAG, element, element2, elementDisplayItem4?.Element, double_7, element3, double_9, double_6))
											{
												num2++;
											}
											else
											{
												list.Add(familyInstance.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
											}
											cmBn9IqGUeN = num3;
											ofWn9yAB8Qw = num4;
											continue;
										}
									}
									if (U3XnMzxahsJ(document, familyInstance, location.Point, num, double_4, double_5, AsLn9X14uAG, element, element2, elementDisplayItem4?.Element, double_7, element3, double_9, double_6))
									{
										num2++;
									}
									else
									{
										list.Add(familyInstance.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
									}
								}
								else
								{
									list.Add(item.ElementId.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture));
								}
							}
							if (num2 != 0)
							{
								transaction.Commit();
							}
							else
							{
								transaction.RollBack();
							}
						}
						catch (Exception ex3)
						{
							if (transaction.HasStarted())
							{
								transaction.RollBack();
							}
							MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
							return;
						}
					}
					OKPn9xE3tVP(num2, list);
				}
				else
				{
					MessageBox.Show(this, "Document đang trong transaction khác. Vui lòng đợi transaction hiện tại kết thúc.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				Show();
			}
		}
	}

	private bool U3XnMzxahsJ(Document document_1, FamilyInstance familyInstance_0, XYZ xyz_0, int int_0, double double_3, double double_4, double double_5, FamilySymbol familySymbol_0, FloorType floorType_0, FloorType floorType_1, double double_6, Level level_0, double double_7, double double_8)
	{
		try
		{
			int int_1 = 2;
			int int_2 = 2;
			if (int_0 == 11)
			{
				if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountX).Text, out var result) && result > 0)
				{
					int_1 = result;
				}
				if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountY).Text, out var result2) && result2 > 0)
				{
					int_2 = result2;
				}
			}
			bool flag = wKbn9S4htxD;
			string kkIn92kkpj = KkIn92kkpj7;
			string cIin9fTYdol = CIin9fTYdol;
			double? nullable_ = null;
			double? nullable_2 = null;
			if (flag && LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX).Text, out var double_9) && double_9 > 0.0)
			{
				nullable_ = double_9 * 0.0032808398950131233;
			}
			if (flag && LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY).Text, out var double_10) && double_10 > 0.0)
			{
				nullable_2 = double_10 * 0.0032808398950131233;
			}
			var (list, list2) = jpon9VL0hqG(int_0, double_3, double_4, double_5, int_1, int_2, flag, kkIn92kkpj, cIin9fTYdol, nullable_, nullable_2);
			if (wKbn9S4htxD && int_0 >= 1 && int_0 <= 11)
			{
				(double, double)? tuple2 = KCmn9P6c0v4(familyInstance_0);
				if (!tuple2.HasValue)
				{
					return false;
				}
				double item = tuple2.Value.Item1;
				double item2 = tuple2.Value.Item2;
				double num = item * 304.8;
				double num2 = item2 * 304.8;
				if (Math.Abs(num - num2) < 1.0)
				{
					return false;
				}
				(double, double) tuple3 = f3Fn9TEX8e6(item, item2, double_8);
				double item3 = tuple3.Item1;
				double item4 = tuple3.Item2;
				(double, double) tuple4 = nnBn9iQKrC6(KkIn92kkpj7, CIin9fTYdol, item3, item4, list, int_0);
				double item5 = tuple4.Item1;
				double item6 = tuple4.Item2;
				(double, double) tuple5 = IlAn9cZvuWh(item5, item6, double_8);
				xyz_0 = xyz_0.Add(new XYZ(tuple5.Item1, tuple5.Item2, 0.0));
			}
			if (list.Count >= 3)
			{
				if (list.Count >= 3)
				{
					List<XYZ> list3 = (from pt in list.Select(((double X, double Y) pt) => new XYZ(pt.X, pt.Y, 0.0)).ToList()
						select Fe8n9Ng4n0x(pt, xyz_0, double_8)).ToList();
					CurveLoop curveLoop = new CurveLoop();
					for (int num3 = 0; num3 < list3.Count; num3++)
					{
						XYZ endpoint = list3[num3];
						XYZ endpoint2 = list3[(num3 + 1) % list3.Count];
						curveLoop.Append(Autodesk.Revit.DB.Line.CreateBound(endpoint, endpoint2));
					}
					List<CurveLoop> profile = new List<CurveLoop> { curveLoop };
					Floor floor = Floor.Create(document_1, profile, floorType_0.Id, level_0.Id);
					if (floor == null)
					{
						return false;
					}
					Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(1);
					}
					Floor floor2 = null;
					if (floorType_1 != null && double_6 > 0.0)
					{
						try
						{
							CurveLoop curveLoop2 = null;
							try
							{
								curveLoop2 = CurveLoop.CreateViaOffset(curveLoop, double_6, XYZ.BasisZ);
								double exactLength = curveLoop.GetExactLength();
								if (curveLoop2.GetExactLength() < exactLength)
								{
									curveLoop2 = CurveLoop.CreateViaOffset(curveLoop, 0.0 - double_6, XYZ.BasisZ);
								}
							}
							catch
							{
								try
								{
									curveLoop2 = CurveLoop.CreateViaOffset(curveLoop, 0.0 - double_6, XYZ.BasisZ);
									double exactLength2 = curveLoop.GetExactLength();
									if (curveLoop2.GetExactLength() < exactLength2)
									{
										curveLoop2 = null;
									}
								}
								catch
								{
									curveLoop2 = null;
								}
							}
							if (curveLoop2 == null)
							{
								List<XYZ> list4 = new List<XYZ>();
								for (int num4 = 0; num4 < list3.Count; num4++)
								{
									XYZ xYZ = list3[num4];
									int index = (num4 - 1 + list3.Count) % list3.Count;
									int index2 = (num4 + 1) % list3.Count;
									XYZ xYZ2 = list3[index];
									XYZ xYZ3 = list3[index2];
									XYZ xYZ4 = xYZ - xYZ2;
									XYZ xYZ5 = xYZ3 - xYZ;
									XYZ xYZ6 = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0).Normalize();
									XYZ xYZ7 = new XYZ(0.0 - xYZ5.Y, xYZ5.X, 0.0).Normalize();
									XYZ xYZ8 = (xYZ6 + xYZ7).Normalize();
									list4.Add(xYZ + xYZ8 * double_6);
								}
								curveLoop2 = new CurveLoop();
								for (int num5 = 0; num5 < list4.Count; num5++)
								{
									XYZ endpoint3 = list4[num5];
									XYZ endpoint4 = list4[(num5 + 1) % list4.Count];
									curveLoop2.Append(Autodesk.Revit.DB.Line.CreateBound(endpoint3, endpoint4));
								}
							}
							if (curveLoop2 != null)
							{
								List<CurveLoop> profile2 = new List<CurveLoop> { curveLoop2 };
								floor2 = Floor.Create(document_1, profile2, floorType_1.Id, level_0.Id);
								if (floor2 != null)
								{
									Parameter parameter2 = ((Element)floor2).get_Parameter(BuiltInParameter.FLOOR_PARAM_IS_STRUCTURAL);
									if (parameter2 != null && !parameter2.IsReadOnly)
									{
										parameter2.Set(1);
									}
									Parameter parameter3 = ((Element)floor2).get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM);
									if (parameter3 != null && !parameter3.IsReadOnly)
									{
										parameter3.Set(0.0 - double_7);
									}
								}
							}
						}
						catch
						{
						}
					}
					XYZ source = new XYZ(0.0, 0.0, 0.0 - double_7);
					int num6 = 0;
					foreach (var item9 in list2)
					{
						double item7 = item9.Item1;
						double item8 = item9.Item2;
						(double, double) tuple6 = IlAn9cZvuWh(item7, item8, double_8);
						XYZ location = xyz_0.Add(new XYZ(tuple6.Item1, tuple6.Item2, 0.0)).Add(source);
						FamilyInstance familyInstance = document_1.Create.NewFamilyInstance(location, familySymbol_0, level_0, StructuralType.Footing);
						if (familyInstance == null)
						{
							continue;
						}
						num6++;
						if (((Selector)cbDiameterParam).SelectedItem is FoundationParameterItem { IsInstance: not false } foundationParameterItem)
						{
							Parameter parameter4 = familyInstance.LookupParameter(foundationParameterItem.ParameterName);
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(double_5);
							}
						}
					}
					return floor != null || num6 > 0;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private static (List<(double, double)>, List<(double, double)>) jpon9VL0hqG(int int_0, double double_3, double double_4, double double_5, int int_1 = 2, int int_2 = 2, bool bool_5 = false, string string_2 = "Bottom", string string_3 = "Middle", double? nullable_0 = null, double? nullable_1 = null)
	{
		List<(double, double)> list = new List<(double, double)>();
		List<(double, double)> list2 = new List<(double, double)>();
		double num = double_5 / 2.0;
		double num2 = double_3 / 2.0;
		double num4;
		double num5;
		double num6;
		double num3 = (num4 = (num5 = (num6 = num + double_4)));
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		if (bool_5)
		{
			switch (string_2)
			{
			case "Left":
				flag = true;
				break;
			case "Right":
				flag2 = true;
				break;
			case "Top":
				flag3 = true;
				break;
			case "Bottom":
				flag4 = true;
				break;
			}
			switch (string_3)
			{
			case "Left":
				flag = true;
				break;
			case "Right":
				flag2 = true;
				break;
			case "Bottom":
				flag4 = true;
				break;
			case "Top":
				flag3 = true;
				break;
			}
		}
		if (flag && nullable_0.HasValue)
		{
			num6 = nullable_0.Value;
		}
		if (flag2 && nullable_0.HasValue)
		{
			num5 = nullable_0.Value;
		}
		if (flag3 && nullable_1.HasValue)
		{
			num4 = nullable_1.Value;
		}
		if (flag4 && nullable_1.HasValue)
		{
			num3 = nullable_1.Value;
		}
		switch (int_0)
		{
		case 11:
		{
			if (int_1 < 1)
			{
				int_1 = 1;
			}
			if (int_2 < 1)
			{
				int_2 = 1;
			}
			double num62 = (double)(-(int_1 - 1)) * double_3 / 2.0;
			double num63 = (double)(-(int_2 - 1)) * double_3 / 2.0;
			for (int i = 0; i < int_1; i++)
			{
				for (int j = 0; j < int_2; j++)
				{
					double item24 = num62 + (double)i * double_3;
					double item25 = num63 + (double)j * double_3;
					list.Add((item24, item25));
				}
			}
			double num64 = (double)(int_1 - 1) * double_3;
			double num65 = (double)(int_2 - 1) * double_3;
			double item26 = num62 - num6;
			double item27 = num62 + num64 + num5;
			double item28 = num63 - num3;
			double item29 = num63 + num65 + num4;
			list2.Add((item26, item28));
			list2.Add((item27, item28));
			list2.Add((item27, item29));
			list2.Add((item26, item29));
			break;
		}
		default:
			list.Add((0.0, 0.0));
			list2.Add((0.0 - num6, 0.0 - num3));
			list2.Add((num5, 0.0 - num3));
			list2.Add((num5, num4));
			list2.Add((0.0 - num6, num4));
			break;
		case 1:
			list.Add((0.0, 0.0));
			list2.Add((0.0 - num6, 0.0 - num3));
			list2.Add((num5, 0.0 - num3));
			list2.Add((num5, num4));
			list2.Add((0.0 - num6, num4));
			break;
		case 2:
			list.Add((0.0, num2));
			list.Add((0.0, 0.0 - num2));
			list2.Add((0.0 - num6, 0.0 - num2 - num3));
			list2.Add((num5, 0.0 - num2 - num3));
			list2.Add((num5, num2 + num4));
			list2.Add((0.0 - num6, num2 + num4));
			break;
		case 3:
			list.Add((0.0, double_3));
			list.Add((0.0, 0.0));
			list.Add((0.0, 0.0 - double_3));
			list2.Add((0.0 - num6, 0.0 - double_3 - num3));
			list2.Add((num5, 0.0 - double_3 - num3));
			list2.Add((num5, double_3 + num4));
			list2.Add((0.0 - num6, double_3 + num4));
			break;
		case 4:
		{
			double num57 = double_3 * Math.Sqrt(3.0) / 2.0;
			double num58 = (0.0 - num57) / 3.0;
			double num59 = 2.0 * num57 / 3.0;
			list.Add((num58, double_3 / 2.0));
			list.Add((num58, (0.0 - double_3) / 2.0));
			list.Add((num59, 0.0));
			double item19 = num58 - num6;
			double item20 = double_3 / 2.0 + num4;
			double item21 = (0.0 - double_3) / 2.0 - num3;
			double item22 = num59 + num5;
			double num60 = num5;
			double num61 = num60 / Math.Sqrt(3.0);
			double item23 = num59 - double_3 * Math.Sqrt(3.0) / 2.0 + num60 * (2.0 - Math.Sqrt(3.0));
			list2.Add((item19, item20));
			list2.Add((item23, item20));
			list2.Add((item22, num61));
			list2.Add((item22, 0.0 - num61));
			list2.Add((item23, item21));
			list2.Add((item19, item21));
			break;
		}
		case 5:
		{
			list.Add((0.0 - num2, num2));
			list.Add((0.0 - num2, 0.0 - num2));
			list.Add((num2, 0.0 - num2));
			double item15 = 0.0 - num2 - num6;
			double item16 = num2 + num5;
			double item17 = 0.0 - num2 - num3;
			double item18 = num2 + num4;
			double num56 = (num4 + num5) / 2.0 * (Math.Sqrt(2.0) - 1.0) - num2;
			list2.Add((item15, item18));
			list2.Add((num56, item18));
			list2.Add((item16, num56));
			list2.Add((item16, item17));
			list2.Add((item15, item17));
			break;
		}
		case 6:
			list.Add((0.0 - num2, num2));
			list.Add((num2, num2));
			list.Add((0.0 - num2, 0.0 - num2));
			list.Add((num2, 0.0 - num2));
			list2.Add((0.0 - num2 - num6, 0.0 - num2 - num3));
			list2.Add((num2 + num5, 0.0 - num2 - num3));
			list2.Add((num2 + num5, num2 + num4));
			list2.Add((0.0 - num2 - num6, num2 + num4));
			break;
		case 7:
		{
			double num55 = double_3 / Math.Sqrt(2.0);
			list.Add((0.0 - num55, num55));
			list.Add((num55, num55));
			list.Add((0.0, 0.0));
			list.Add((0.0 - num55, 0.0 - num55));
			list.Add((num55, 0.0 - num55));
			list2.Add((0.0 - num55 - num6, 0.0 - num55 - num3));
			list2.Add((num55 + num5, 0.0 - num55 - num3));
			list2.Add((num55 + num5, num55 + num4));
			list2.Add((0.0 - num55 - num6, num55 + num4));
			break;
		}
		case 8:
		{
			list.Add((0.0 - num2, double_3));
			list.Add((0.0 - num2, 0.0));
			list.Add((0.0 - num2, 0.0 - double_3));
			list.Add((num2, 0.0));
			double item10 = 0.0 - num2 - num6;
			double num32 = num2 + num5;
			double num33 = double_3 + num4;
			double num34 = 0.0 - double_3 - num3;
			double num35 = 0.0 - double_3;
			double num36 = 0.0 - num35;
			double num37 = Math.Sqrt(num36 * num36 + double_3 * double_3);
			double num38 = num36 / num37;
			double num39 = double_3 / num37;
			double num40 = (0.0 - num2 + num2) / 2.0;
			double num41 = (double_3 + 0.0) / 2.0;
			double num42 = num40 + num5 * num38;
			double num43 = num41 + num5 * num39;
			double num44 = num35 / double_3;
			double item11 = num42 + (num33 - num43) / num44;
			double item12 = num43 + num44 * (num32 - num42);
			double num45 = 0.0 - (0.0 - double_3);
			double num46 = 0.0 - double_3;
			double num47 = Math.Sqrt(num45 * num45 + num46 * num46);
			double num48 = num45 / num47;
			double num49 = num46 / num47;
			double num50 = (0.0 - num2 + num2) / 2.0;
			double num51 = (0.0 - double_3 + 0.0) / 2.0;
			double num52 = num50 + num5 * num48;
			double num53 = num51 + num5 * num49;
			double num54 = num45 / double_3;
			double item13 = num52 + (num34 - num53) / num54;
			double item14 = num53 + num54 * (num32 - num52);
			list2.Add((item10, num33));
			list2.Add((item11, num33));
			list2.Add((num32, item12));
			list2.Add((num32, item14));
			list2.Add((item13, num34));
			list2.Add((item10, num34));
			break;
		}
		case 9:
		{
			list.Add((0.0 - double_3, num2));
			list.Add((0.0, num2));
			list.Add((double_3, num2));
			list.Add((0.0 - double_3, 0.0 - num2));
			list.Add((0.0, 0.0 - num2));
			list.Add((double_3, 0.0 - num2));
			double item6 = 0.0 - double_3 - num6;
			double item7 = double_3 + num5;
			double item8 = num2 + num4;
			double item9 = 0.0 - num2 - num3;
			list2.Add((item6, item9));
			list2.Add((item7, item9));
			list2.Add((item7, item8));
			list2.Add((item6, item8));
			break;
		}
		case 10:
		{
			list.Add((0.0 - num2, double_3));
			list.Add((0.0 - num2, 0.0));
			list.Add((0.0 - num2, 0.0 - double_3));
			double num7 = double_3 / 2.0;
			double num8 = (0.0 - double_3) / 2.0;
			list.Add((num2, num7));
			list.Add((num2, num8));
			double item = 0.0 - num2 - num6;
			double num9 = num2 + num5;
			double num10 = double_3 + num4;
			double num11 = 0.0 - double_3 - num3;
			double num12 = num7 - double_3;
			Math.Sqrt(double_3 * double_3 + num12 * num12);
			double num13 = 0.0 - num12;
			double num14 = Math.Sqrt(num13 * num13 + double_3 * double_3);
			double num15 = num13 / num14;
			double num16 = double_3 / num14;
			double num17 = (0.0 - num2 + num2) / 2.0;
			double num18 = (double_3 + num7) / 2.0;
			double num19 = num17 + num5 * num15;
			double num20 = num18 + num5 * num16;
			double num21 = num12 / double_3;
			double item2 = num19 + (num10 - num20) / num21;
			double item3 = num20 + num21 * (num9 - num19);
			double num22 = num8 - (0.0 - double_3);
			double num23 = 0.0 - double_3;
			double num24 = Math.Sqrt(num22 * num22 + num23 * num23);
			double num25 = num22 / num24;
			double num26 = num23 / num24;
			double num27 = (0.0 - num2 + num2) / 2.0;
			double num28 = (0.0 - double_3 + num8) / 2.0;
			double num29 = num27 + num5 * num25;
			double num30 = num28 + num5 * num26;
			double num31 = num22 / double_3;
			double item4 = num29 + (num11 - num30) / num31;
			double item5 = num30 + num31 * (num9 - num29);
			list2.Add((item, num10));
			list2.Add((item2, num10));
			list2.Add((num9, item3));
			list2.Add((num9, item5));
			list2.Add((item4, num11));
			list2.Add((item, num11));
			break;
		}
		}
		return (list2, list);
	}

	private void MSun9nPKp83()
	{
		//IL_07ff: Unknown result type (might be due to invalid IL or missing references)
		if (previewCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)previewCanvas).Children.Clear();
		double num = ((FrameworkElement)previewCanvas).ActualWidth;
		double num2 = ((FrameworkElement)previewCanvas).ActualHeight;
		if (num <= 0.0 || num2 <= 0.0)
		{
			num2 = 400.0;
			num = 400.0;
		}
		double num3 = num - 60.0 - 20.0;
		double num4 = num2 - 20.0 - 40.0;
		double double_ = ((!LKen93eICZd(((System.Windows.Controls.TextBox)txtA).Text, out var double_2)) ? 2.952755905511811 : (double_2 * 0.0032808398950131233));
		double double_3 = ((!LKen93eICZd(((System.Windows.Controls.TextBox)txtB).Text, out var double_4)) ? (125.0 / 127.0) : (double_4 * 0.0032808398950131233));
		double num5 = ((!LKen93eICZd(((System.Windows.Controls.TextBox)txtRotation).Text, out var double_5)) ? 0.0 : double_5);
		double num6 = V5Wn9ZsF1HY(num5);
		if (!(AsLn9X14uAG > 0.0))
		{
			AsLn9X14uAG = 125.0 / 127.0;
		}
		int num7 = Kh5n9mu832Y();
		int int_ = 2;
		int int_2 = 2;
		if (num7 == 11)
		{
			if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountX).Text, out var result) && result > 0)
			{
				int_ = result;
			}
			if (int.TryParse(((System.Windows.Controls.TextBox)txtPileCountY).Text, out var result2) && result2 > 0)
			{
				int_2 = result2;
			}
		}
		bool flag = ((System.Windows.Controls.Primitives.ToggleButton)chkOffsetMode)?.IsChecked.GetValueOrDefault() ?? false;
		string kkIn92kkpj = KkIn92kkpj7;
		string cIin9fTYdol = CIin9fTYdol;
		double? nullable_ = null;
		double? nullable_2 = null;
		if (flag && LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX).Text, out var double_6) && !(double_6 <= 0.0))
		{
			nullable_ = double_6 * 0.0032808398950131233;
		}
		if (flag && LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY).Text, out var double_7) && double_7 > 0.0)
		{
			nullable_2 = double_7 * 0.0032808398950131233;
		}
		(List<(double, double)>, List<(double, double)>) tuple = jpon9VL0hqG(num7, double_, double_3, AsLn9X14uAG, int_, int_2, flag, kkIn92kkpj, cIin9fTYdol, nullable_, nullable_2);
		var (list, _) = tuple;
		if (list.Count == 0)
		{
			return;
		}
		double num8 = list.Min(((double X, double Y) p) => p.X);
		double num9 = list.Max(((double X, double Y) p) => p.X);
		double num10 = list.Min(((double X, double Y) p) => p.Y);
		double num11 = list.Max(((double X, double Y) p) => p.Y);
		double num12 = num9 - num8;
		double num13 = num11 - num10;
		if (!(num12 > 0.0) || !(num13 > 0.0))
		{
			return;
		}
		double val = num3 / (num12 * 1.5);
		double val2 = num4 / (num13 * 1.5);
		double num14 = Math.Min(val, val2);
		if (num14 <= 0.0)
		{
			return;
		}
		double num15 = 60.0 + num3 / 2.0;
		double num16 = 20.0 + num4 / 2.0;
		Polygon polygon = new Polygon
		{
			Fill = Brushes.LightGray,
			Stroke = Brushes.Black,
			StrokeThickness = 1.0
		};
		foreach (var item3 in list)
		{
			(double, double) tuple3 = IlAn9cZvuWh(item3.Item1, item3.Item2, num6);
			double num17 = num15 + tuple3.Item1 * num14;
			double num18 = num16 - tuple3.Item2 * num14;
			polygon.Points.Add(new Point(num17, num18));
		}
		((System.Windows.Controls.Panel)previewCanvas).Children.Add(polygon);
		BUan9W1BiCP.Clear();
		if (wKbn9S4htxD && num7 >= 1 && num7 <= 11)
		{
			ULsn9UeRI3p(list, num15, num16, num14, num6, num12, num13);
			if (!(cmBn9IqGUeN <= 0.0) && ofWn9yAB8Qw > 0.0)
			{
				k61n9M85O5J(list, num15, num16, num14, num6, num7, num8, num9, num10, num11);
			}
		}
		double num19 = AsLn9X14uAG * num14;
		foreach (var item4 in tuple.Item2)
		{
			double item = item4.Item1;
			double item2 = item4.Item2;
			(double, double) tuple4 = IlAn9cZvuWh(item, item2, num6);
			double num20 = num15 + tuple4.Item1 * num14;
			double num21 = num16 - tuple4.Item2 * num14;
			System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
			{
				Width = num19,
				Height = num19,
				Fill = Brushes.Navy
			};
			Canvas.SetLeft(element, num20 - num19 / 2.0);
			Canvas.SetTop(element, num21 - num19 / 2.0);
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(element);
		}
		double num22 = num12 * num14;
		double num23 = num13 * num14;
		double num24 = num15 - num22 / 2.0;
		double double_8 = num15 + num22 / 2.0;
		double double_9 = num16 - num23 / 2.0;
		double num25 = num16 + num23 / 2.0;
		if (!(Math.Abs(num5) >= 0.1))
		{
			kXen9Hd9wMt(num24, num25 + 25.0, double_8, num25 + 25.0, $"{num12 * 304.8:0}", bool_5: true);
			kXen9Hd9wMt(num24 - 40.0, double_9, num24 - 40.0, num25, $"{num13 * 304.8:0}", bool_5: false);
		}
		if (!wKbn9S4htxD || num7 < 1 || num7 > 11 || tuple.Item2.Count <= 0)
		{
			return;
		}
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		switch (kkIn92kkpj)
		{
		case "Right":
			flag3 = true;
			break;
		case "Bottom":
			flag5 = true;
			break;
		case "Top":
			flag4 = true;
			break;
		case "Left":
			flag2 = true;
			break;
		}
		switch (CIin9fTYdol)
		{
		case "Bottom":
			flag5 = true;
			break;
		case "Left":
			flag2 = true;
			break;
		case "Right":
			flag3 = true;
			break;
		case "Top":
			flag4 = true;
			break;
		}
		LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeX).Text, out var double_10);
		LKen93eICZd(((System.Windows.Controls.TextBox)txtOffsetPileToEdgeY).Text, out var double_11);
		if (flag2)
		{
			(double, double) tuple5 = tuple.Item2.OrderBy(((double X, double Y) p) => p.X).First();
			(double, double) tuple6 = IlAn9cZvuWh(tuple5.Item1, tuple5.Item2, num6);
			(double, double) tuple7 = IlAn9cZvuWh(num8, tuple5.Item2, num6);
			double double_12 = num15 + tuple6.Item1 * num14;
			double double_13 = num16 - tuple6.Item2 * num14;
			double double_14 = num15 + tuple7.Item1 * num14;
			double double_15 = num16 - tuple7.Item2 * num14;
			ox2n9sZwcSF(double_12, double_13, double_14, double_15, $"{double_10:0}", Brushes.Red);
		}
		if (flag3)
		{
			(double, double) tuple8 = tuple.Item2.OrderByDescending(((double X, double Y) p) => p.X).First();
			(double, double) tuple9 = IlAn9cZvuWh(tuple8.Item1, tuple8.Item2, num6);
			(double, double) tuple10 = IlAn9cZvuWh(num9, tuple8.Item2, num6);
			double double_16 = num15 + tuple9.Item1 * num14;
			double double_17 = num16 - tuple9.Item2 * num14;
			double double_18 = num15 + tuple10.Item1 * num14;
			double double_19 = num16 - tuple10.Item2 * num14;
			ox2n9sZwcSF(double_16, double_17, double_18, double_19, $"{double_10:0}", Brushes.Red);
		}
		if (flag5)
		{
			(double, double) tuple11 = tuple.Item2.OrderBy(((double X, double Y) p) => p.Y).First();
			(double, double) tuple12 = IlAn9cZvuWh(tuple11.Item1, tuple11.Item2, num6);
			(double, double) tuple13 = IlAn9cZvuWh(tuple11.Item1, num10, num6);
			double double_20 = num15 + tuple12.Item1 * num14;
			double double_21 = num16 - tuple12.Item2 * num14;
			double double_22 = num15 + tuple13.Item1 * num14;
			double double_23 = num16 - tuple13.Item2 * num14;
			ox2n9sZwcSF(double_20, double_21, double_22, double_23, $"{double_11:0}", Brushes.Red);
		}
		if (flag4)
		{
			(double, double) tuple14 = tuple.Item2.OrderByDescending(((double X, double Y) p) => p.Y).First();
			(double, double) tuple15 = IlAn9cZvuWh(tuple14.Item1, tuple14.Item2, num6);
			(double, double) tuple16 = IlAn9cZvuWh(tuple14.Item1, num11, num6);
			double double_24 = num15 + tuple15.Item1 * num14;
			double double_25 = num16 - tuple15.Item2 * num14;
			double double_26 = num15 + tuple16.Item1 * num14;
			double double_27 = num16 - tuple16.Item2 * num14;
			ox2n9sZwcSF(double_24, double_25, double_26, double_27, $"{double_11:0}", Brushes.Red);
		}
	}

	private void ox2n9sZwcSF(double double_3, double double_4, double double_5, double double_6, string string_2, Brush brush_0)
	{
		System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
		line.X1 = double_3;
		line.Y1 = double_4;
		line.X2 = double_5;
		line.Y2 = double_6;
		line.Stroke = brush_0;
		line.StrokeThickness = 1.2;
		line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
		System.Windows.Shapes.Line element = line;
		((System.Windows.Controls.Panel)previewCanvas).Children.Add(element);
		double num = double_5 - double_3;
		double num2 = double_6 - double_4;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 > 0.1)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = double_3 - num4 * 4.0,
				Y1 = double_4 - num5 * 4.0,
				X2 = double_3 + num4 * 4.0,
				Y2 = double_4 + num5 * 4.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(element2);
			System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
			{
				X1 = double_5 - num4 * 4.0,
				Y1 = double_6 - num5 * 4.0,
				X2 = double_5 + num4 * 4.0,
				Y2 = double_6 + num5 * 4.0,
				Stroke = brush_0,
				StrokeThickness = 1.2
			};
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(element3);
		}
		TextBlock element4 = new TextBlock
		{
			Text = string_2,
			Foreground = brush_0,
			FontWeight = FontWeights.Bold,
			FontSize = 9.0,
			Background = Brushes.White
		};
		double num6 = (double_3 + double_5) / 2.0;
		double num7 = (double_4 + double_6) / 2.0;
		Canvas.SetLeft(element4, num6 - 8.0);
		Canvas.SetTop(element4, num7 - 6.0);
		((System.Windows.Controls.Panel)previewCanvas).Children.Add(element4);
	}

	private void kXen9Hd9wMt(double double_3, double double_4, double double_5, double double_6, string string_2, bool bool_5)
	{
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_3,
			Y1 = double_4,
			X2 = double_5,
			Y2 = double_6,
			Stroke = Brushes.DimGray,
			StrokeThickness = 1.0
		};
		((System.Windows.Controls.Panel)previewCanvas).Children.Add(element);
		Size desiredSize;
		if (!bool_5)
		{
			Xwyn9903uNG(double_3 - 3.0, double_4, double_3 + 3.0, double_4);
			Xwyn9903uNG(double_5 - 3.0, double_6, double_5 + 3.0, double_6);
			TextBlock textBlock = new TextBlock
			{
				Text = string_2,
				Foreground = Brushes.DimGray,
				FontWeight = FontWeights.Bold
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, double_3 - desiredSize.Width - 5.0);
			double num = (double_4 + double_6) / 2.0;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, num - desiredSize.Height / 2.0);
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(textBlock);
		}
		else
		{
			Xwyn9903uNG(double_3, double_4 - 3.0, double_3, double_4 + 3.0);
			Xwyn9903uNG(double_5, double_6 - 3.0, double_5, double_6 + 3.0);
			TextBlock textBlock2 = new TextBlock
			{
				Text = string_2,
				Foreground = Brushes.DimGray,
				FontWeight = FontWeights.Bold
			};
			textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double num2 = (double_3 + double_5) / 2.0;
			desiredSize = textBlock2.DesiredSize;
			Canvas.SetLeft(textBlock2, num2 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock2, double_4 - 15.0);
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(textBlock2);
		}
	}

	private void ULsn9UeRI3p(List<(double, double)> list_1, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (list_1.Count >= 3)
		{
			double num = list_1.Min(((double X, double Y) p) => p.X);
			double num2 = list_1.Max(((double X, double Y) p) => p.X);
			double num3 = list_1.Min(((double X, double Y) p) => p.Y);
			double num4 = list_1.Max(((double X, double Y) p) => p.Y);
			double num5;
			double num6;
			double num7;
			double num8;
			if (Math.Abs(double_6) >= 0.01)
			{
				num5 = num;
				num6 = num2;
				num7 = num3;
				num8 = num4;
			}
			else
			{
				num5 = num;
				num6 = num2;
				num7 = num3;
				num8 = num4;
			}
			double item;
			double item2;
			double item3;
			double item4;
			double item5;
			double item6;
			switch (KkIn92kkpj7)
			{
			default:
				return;
			case "Bottom":
				item = num5;
				item2 = num7;
				item3 = (num5 + num6) / 2.0;
				item4 = num7;
				item5 = num6;
				item6 = num7;
				break;
			case "Top":
				item = num5;
				item2 = num8;
				item3 = (num5 + num6) / 2.0;
				item4 = num8;
				item5 = num6;
				item6 = num8;
				break;
			case "Left":
				item = num5;
				item2 = num7;
				item3 = num5;
				item4 = (num7 + num8) / 2.0;
				item5 = num5;
				item6 = num8;
				break;
			case "Right":
				item = num6;
				item2 = num7;
				item3 = num6;
				item4 = (num7 + num8) / 2.0;
				item5 = num6;
				item6 = num8;
				break;
			}
			string[] array = ((!(KkIn92kkpj7 == "Left") && !(KkIn92kkpj7 == "Right")) ? new string[3] { "Left", "Middle", "Right" } : new string[3] { "Bottom", "Middle", "Top" });
			(double, double, string)[] array2 = new (double, double, string)[3]
			{
				(item, item2, array[0]),
				(item3, item4, array[1]),
				(item5, item6, array[2])
			};
			SolidColorBrush red = Brushes.Red;
			SolidColorBrush blue = Brushes.Blue;
			(double, double, string)[] array3 = array2;
			for (int num9 = 0; num9 < array3.Length; num9++)
			{
				(double, double, string) tuple = array3[num9];
				double item7 = tuple.Item1;
				double item8 = tuple.Item2;
				string item9 = tuple.Item3;
				(double, double) tuple2 = IlAn9cZvuWh(item7, item8, double_6);
				double num10 = double_3 + tuple2.Item1 * double_5;
				double num11 = double_4 - tuple2.Item2 * double_5;
				BUan9W1BiCP.Add((num10, num11));
				bool flag = CIin9fTYdol == item9;
				System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
				{
					Width = 16.0,
					Height = 16.0,
					Fill = ((!flag) ? blue : red),
					Stroke = Brushes.White,
					StrokeThickness = 2.0
				};
				Canvas.SetLeft(element, num10 - 8.0);
				Canvas.SetTop(element, num11 - 8.0);
				((System.Windows.Controls.Panel)previewCanvas).Children.Add(element);
				string text;
				if (!(KkIn92kkpj7 == "Left") && !(KkIn92kkpj7 == "Right"))
				{
					if (item9 == "Left")
					{
						text = "Trái";
					}
					else
					{
						text = ((!(item9 == "Middle")) ? "Phải" : "Giữa");
					}
				}
				else if (item9 == "Bottom")
				{
					text = "Dưới";
				}
				else
				{
					text = ((!(item9 == "Middle")) ? "Trên" : "Giữa");
				}
				TextBlock element2 = new TextBlock
				{
					Text = text,
					FontSize = 10.0,
					Foreground = ((!flag) ? Brushes.Blue : Brushes.Red),
					FontWeight = ((!flag) ? FontWeights.Normal : FontWeights.Bold)
				};
				Canvas.SetLeft(element2, num10 + 8.0 + 2.0);
				Canvas.SetTop(element2, num11 - 8.0);
				((System.Windows.Controls.Panel)previewCanvas).Children.Add(element2);
			}
		}
	}

	private void Btnn9LchUu5(object sender, MouseButtonEventArgs e)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!wKbn9S4htxD || BUan9W1BiCP.Count < 3)
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)previewCanvas);
		int num = 0;
		while (true)
		{
			if (num < BUan9W1BiCP.Count)
			{
				(double, double) tuple = BUan9W1BiCP[num];
				double num2 = position.X - tuple.Item1;
				double num3 = position.Y - tuple.Item2;
				if (!(Math.Sqrt(num2 * num2 + num3 * num3) <= 15.0))
				{
					num++;
					continue;
				}
				break;
			}
			return;
		}
		if (!(KkIn92kkpj7 == "Left") && !(KkIn92kkpj7 == "Right"))
		{
			ref string cIin9fTYdol = ref CIin9fTYdol;
			string text;
			if (num != 0)
			{
				text = ((num != 1) ? "Right" : "Middle");
			}
			else
			{
				text = "Left";
			}
			cIin9fTYdol = text;
		}
		else
		{
			ref string cIin9fTYdol2 = ref CIin9fTYdol;
			string text2;
			if (num != 0)
			{
				text2 = ((num != 1) ? "Top" : "Middle");
			}
			else
			{
				text2 = "Bottom";
			}
			cIin9fTYdol2 = text2;
		}
		JURnM52Ua7V();
		RLOnM4dlOl5();
	}

	private (double, double) cHGn9C9wxy3(string string_2, string string_3, double double_3, double double_4, double double_5, double double_6)
	{
		double double_7 = (0.0 - double_5) / 2.0;
		double double_8 = double_5 / 2.0;
		double double_9 = (0.0 - double_6) / 2.0;
		double double_10 = double_6 / 2.0;
		return gfqn9lWN2wM(string_2, string_3, double_3, double_4, double_7, double_8, double_9, double_10);
	}

	private (double, double) nnBn9iQKrC6(string string_2, string string_3, double double_3, double double_4, List<(double, double)> list_1, int int_0)
	{
		if (!(double_3 > 0.0) || double_4 <= 0.0 || list_1 == null || list_1.Count < 3)
		{
			return (0.0, 0.0);
		}
		if (int_0 != 4 && int_0 != 5 && int_0 != 8 && int_0 != 10)
		{
			double double_5 = list_1.Min(((double X, double Y) p) => p.X);
			double double_6 = list_1.Max(((double X, double Y) p) => p.X);
			double double_7 = list_1.Min(((double X, double Y) p) => p.Y);
			double double_8 = list_1.Max(((double X, double Y) p) => p.Y);
			var (num, num2) = gfqn9lWN2wM(string_2, string_3, double_3, double_4, double_5, double_6, double_7, double_8);
			return (0.0 - num, 0.0 - num2);
		}
		return RtGn9evf1ym(string_2, string_3, double_3, double_4, list_1);
	}

	private (double, double) RtGn9evf1ym(string string_2, string string_3, double double_3, double double_4, List<(double, double)> list_1)
	{
		if (!(double_3 > 0.0) || double_4 <= 0.0 || list_1 == null || list_1.Count < 3)
		{
			return (0.0, 0.0);
		}
		double num = double_3 / 2.0;
		double num2 = double_4 / 2.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		List<(double, double)> list = new List<(double, double)>();
		switch (string_2)
		{
		case "Bottom":
		{
			double p7RTdnHhA7i = list_1.Min(((double X, double Y) pt) => pt.Y);
			list = list_1.Where(((double X, double Y) p) => Math.Abs(p.Y - p7RTdnHhA7i) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list4 = list_1.OrderBy(((double X, double Y) p) => p.Y).ToList();
				double xWPTdCef1gP = list4[0].Item2;
				list = list4.Where(((double X, double Y) p) => Math.Abs(p.Y - xWPTdCef1gP) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.X).ToList();
			if (!(string_3 == "Left"))
			{
				if (!(string_3 == "Right"))
				{
					num5 = list.Average(((double X, double Y) p) => p.X);
					num6 = p7RTdnHhA7i;
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Top":
		{
			double go8TdsY6Xl0 = list_1.Max(((double X, double Y) pt) => pt.Y);
			list = list_1.Where(((double X, double Y) p) => Math.Abs(p.Y - go8TdsY6Xl0) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list5 = list_1.OrderByDescending(((double X, double Y) p) => p.Y).ToList();
				double Pl2Tden876j = list5[0].Item2;
				list = list5.Where(((double X, double Y) p) => Math.Abs(p.Y - Pl2Tden876j) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.X).ToList();
			if (!(string_3 == "Left"))
			{
				if (!(string_3 == "Right"))
				{
					num5 = list.Average(((double X, double Y) p) => p.X);
					num6 = go8TdsY6Xl0;
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Left":
		{
			double nrjTdH2Shvm = list_1.Min(((double X, double Y) pt) => pt.X);
			list = list_1.Where(((double X, double Y) p) => Math.Abs(p.X - nrjTdH2Shvm) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list3 = list_1.OrderBy(((double X, double Y) p) => p.X).ToList();
				double gJiTdMQ3SBd = list3[0].Item1;
				list = list3.Where(((double X, double Y) p) => Math.Abs(p.X - gJiTdMQ3SBd) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.Y).ToList();
			if (!(string_3 == "Bottom"))
			{
				if (!(string_3 == "Top"))
				{
					num5 = nrjTdH2Shvm;
					num6 = list.Average(((double X, double Y) p) => p.Y);
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		case "Right":
		{
			double Ym0TdUQKHv3 = list_1.Max(((double X, double Y) pt) => pt.X);
			list = list_1.Where(((double X, double Y) p) => Math.Abs(p.X - Ym0TdUQKHv3) < 0.001).ToList();
			if (list.Count == 0)
			{
				List<(double, double)> list2 = list_1.OrderByDescending(((double X, double Y) p) => p.X).ToList();
				double awGTdxbAhhX = list2[0].Item1;
				list = list2.Where(((double X, double Y) p) => Math.Abs(p.X - awGTdxbAhhX) < 0.01).ToList();
			}
			list = list.OrderBy(((double X, double Y) p) => p.Y).ToList();
			if (!(string_3 == "Bottom"))
			{
				if (!(string_3 == "Top"))
				{
					num5 = Ym0TdUQKHv3;
					num6 = list.Average(((double X, double Y) p) => p.Y);
				}
				else
				{
					(num5, num6) = list[list.Count - 1];
				}
			}
			else
			{
				(num5, num6) = list[0];
			}
			break;
		}
		}
		switch (string_2)
		{
		case "Bottom":
			switch (string_3)
			{
			case "Middle":
				num4 = num6 + num2;
				break;
			case "Left":
				num3 = num5 + num;
				num4 = num6 + num2;
				break;
			case "Right":
				num3 = num5 - num;
				num4 = num6 + num2;
				break;
			}
			break;
		case "Top":
			switch (string_3)
			{
			case "Right":
				num3 = num5 - num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num4 = num6 - num2;
				break;
			case "Left":
				num3 = num5 + num;
				num4 = num6 - num2;
				break;
			}
			break;
		case "Left":
			switch (string_3)
			{
			case "Top":
				num3 = num5 + num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num3 = num5 + num;
				break;
			case "Bottom":
				num3 = num5 + num;
				num4 = num6 + num2;
				break;
			}
			break;
		case "Right":
			switch (string_3)
			{
			case "Top":
				num3 = num5 - num;
				num4 = num6 - num2;
				break;
			case "Middle":
				num3 = num5 - num;
				break;
			case "Bottom":
				num3 = num5 - num;
				num4 = num6 + num2;
				break;
			}
			break;
		}
		return (0.0 - num3, 0.0 - num4);
	}

	private (double, double) gfqn9lWN2wM(string string_2, string string_3, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		if (!(double_3 > 0.0) || !(double_4 > 0.0))
		{
			return (0.0, 0.0);
		}
		double num = double_3 / 2.0;
		double num2 = double_4 / 2.0;
		double item = 0.0;
		double item2 = 0.0;
		switch (string_2)
		{
		case "Bottom":
			switch (string_3)
			{
			case "Middle":
				item2 = double_7 + num2;
				break;
			case "Left":
				item = double_5 + num;
				item2 = double_7 + num2;
				break;
			case "Right":
				item = double_6 - num;
				item2 = double_7 + num2;
				break;
			}
			break;
		case "Top":
			switch (string_3)
			{
			case "Right":
				item = double_6 - num;
				item2 = double_8 - num2;
				break;
			case "Middle":
				item2 = double_8 - num2;
				break;
			case "Left":
				item = double_5 + num;
				item2 = double_8 - num2;
				break;
			}
			break;
		case "Left":
			switch (string_3)
			{
			case "Top":
				item = double_5 + num;
				item2 = double_8 - num2;
				break;
			case "Middle":
				item = double_5 + num;
				break;
			case "Bottom":
				item = double_5 + num;
				item2 = double_7 + num2;
				break;
			}
			break;
		case "Right":
			switch (string_3)
			{
			case "Top":
				item = double_6 - num;
				item2 = double_8 - num2;
				break;
			case "Middle":
				item = double_6 - num;
				break;
			case "Bottom":
				item = double_6 - num;
				item2 = double_7 + num2;
				break;
			}
			break;
		}
		return (item, item2);
	}

	private void k61n9M85O5J(List<(double, double)> list_1, double double_3, double double_4, double double_5, double double_6, int int_0, double double_7, double double_8, double double_9, double double_10)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		if (cmBn9IqGUeN > 0.0 && !(ofWn9yAB8Qw <= 0.0) && list_1 != null && list_1.Count >= 3)
		{
			double num = 0.0;
			double num2 = 0.0;
			if (wKbn9S4htxD)
			{
				(double, double) tuple = nnBn9iQKrC6(KkIn92kkpj7, CIin9fTYdol, cmBn9IqGUeN, ofWn9yAB8Qw, list_1, int_0);
				double item = tuple.Item1;
				double item2 = tuple.Item2;
				num = item;
				num2 = item2;
			}
			double num3 = cmBn9IqGUeN / 2.0;
			double num4 = ofWn9yAB8Qw / 2.0;
			(double, double)[] array = new (double, double)[4]
			{
				(0.0 - num3 - num, 0.0 - num4 - num2),
				(num3 - num, 0.0 - num4 - num2),
				(num3 - num, num4 - num2),
				(0.0 - num3 - num, num4 - num2)
			};
			Polygon polygon = new Polygon();
			polygon.Fill = Brushes.Transparent;
			polygon.Stroke = Brushes.Red;
			polygon.StrokeThickness = 2.0;
			polygon.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			Polygon polygon2 = polygon;
			(double, double)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(double, double) tuple2 = array2[i];
				double item3 = tuple2.Item1;
				double item4 = tuple2.Item2;
				(double, double) tuple3 = IlAn9cZvuWh(item3, item4, double_6);
				double num5 = double_3 + tuple3.Item1 * double_5;
				double num6 = double_4 - tuple3.Item2 * double_5;
				polygon2.Points.Add(new Point(num5, num6));
			}
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(polygon2);
			double a = cmBn9IqGUeN * 304.8;
			double a2 = ofWn9yAB8Qw * 304.8;
			string text = $"{Math.Round(a):0} x {Math.Round(a2):0} mm";
			TextBlock textBlock = new TextBlock
			{
				Text = text,
				FontSize = 11.0,
				Foreground = Brushes.Red,
				FontWeight = FontWeights.Bold,
				Background = Brushes.White
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double num7 = double_3 + num * double_5 * Math.Cos(double_6);
			Size desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num7 - desiredSize.Width / 2.0);
			Canvas.SetTop(textBlock, double_4 - num2 * double_5 * Math.Sin(double_6) - 20.0);
			((System.Windows.Controls.Panel)previewCanvas).Children.Add(textBlock);
		}
	}

	private void Xwyn9903uNG(double double_3, double double_4, double double_5, double double_6)
	{
		System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
		{
			X1 = double_3,
			Y1 = double_4,
			X2 = double_5,
			Y2 = double_6,
			Stroke = Brushes.DimGray,
			StrokeThickness = 1.0
		};
		((System.Windows.Controls.Panel)previewCanvas).Children.Add(element);
	}

	private void OKPn9xE3tVP(int int_0, List<string> list_1)
	{
		Show();
		if (int_0 <= 0 || list_1.Count != 0)
		{
			if (int_0 <= 0)
			{
				MessageBox.Show(this, "Không thể tạo đài móng nào.\nVui lòng kiểm tra Family cọc, Level và loại đài móng.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			string value = string.Join(", ", list_1.Take(10));
			MessageBox.Show(this, $"Đã tạo thành công {int_0} đài móng.\nCột lỗi ({list_1.Count}): {value}", "Hoàn thành (một phần)", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			MessageBox.Show(this, $"Đã tạo thành công {int_0} đài móng.", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private int Kh5n9mu832Y()
	{
		if (!(((Selector)cbLayout).SelectedItem is ComboBoxItem { Tag: var tag }) || !int.TryParse(tag?.ToString(), out var result))
		{
			return 1;
		}
		return result;
	}

	private double D3Tn9j7IyR0(FloorType floorType_0)
	{
		Parameter parameter = ((Element)floorType_0).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
		try
		{
			CompoundStructure compoundStructure = floorType_0.GetCompoundStructure();
			if (compoundStructure != null)
			{
				return compoundStructure.GetWidth();
			}
		}
		catch
		{
		}
		if (parameter != null && parameter.HasValue)
		{
			return parameter.AsDouble();
		}
		return 0.0;
	}

	private static XYZ Fe8n9Ng4n0x(XYZ xyz_0, XYZ xyz_1, double double_3)
	{
		double num = xyz_0.X * Math.Cos(double_3) - xyz_0.Y * Math.Sin(double_3);
		double num2 = xyz_0.X * Math.Sin(double_3) + xyz_0.Y * Math.Cos(double_3);
		return new XYZ(xyz_1.X + num, xyz_1.Y + num2, xyz_1.Z);
	}

	private static (double, double) IlAn9cZvuWh(double double_3, double double_4, double double_5)
	{
		double item = double_3 * Math.Cos(double_5) - double_4 * Math.Sin(double_5);
		double item2 = double_3 * Math.Sin(double_5) + double_4 * Math.Cos(double_5);
		return (item, item2);
	}

	private static (double, double) f3Fn9TEX8e6(double double_3, double double_4, double double_5)
	{
		double num = double_5 * 180.0 / Math.PI;
		num %= 360.0;
		if (!(num >= 0.0))
		{
			num += 360.0;
		}
		if (!(Math.Abs(num) >= 1.0) || !(Math.Abs(num - 180.0) >= 1.0))
		{
			return (double_4, double_3);
		}
		return (double_3, double_4);
	}

	private static bool LKen93eICZd(string? string_2, out double double_3)
	{
		if (!double.TryParse(string_2, NumberStyles.Float, CultureInfo.InvariantCulture, out double_3))
		{
			return double.TryParse(string_2, NumberStyles.Float, CultureInfo.CurrentCulture, out double_3);
		}
		return true;
	}

	private static double V5Wn9ZsF1HY(double double_3)
	{
		return double_3 * Math.PI / 180.0;
	}

	private (double, double)? KCmn9P6c0v4(FamilyInstance familyInstance_0)
	{
		try
		{
			if (familyInstance_0 != null)
			{
				Element element = hXAn9h0FgCH.GetElement(familyInstance_0.GetTypeId());
				if (element != null)
				{
					double? num = null;
					double? num2 = null;
					Parameter parameter = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
					if (parameter != null && parameter.HasValue)
					{
						num = parameter.AsDouble();
					}
					Parameter parameter2 = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
					if (parameter2 != null && parameter2.HasValue)
					{
						num2 = parameter2.AsDouble();
					}
					if (!num.HasValue || !num2.HasValue)
					{
						Parameter parameter3 = element.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_DIAMETER);
						if (parameter3 != null && parameter3.HasValue)
						{
							double value = parameter3.AsDouble();
							num = value;
							num2 = value;
						}
					}
					if (!num.HasValue)
					{
						string[] array = new string[5] { "Width", "B", "b", "W", "w" };
						foreach (string name in array)
						{
							Parameter parameter4 = element.LookupParameter(name);
							if (parameter4 != null && parameter4.StorageType == StorageType.Double && parameter4.HasValue)
							{
								num = parameter4.AsDouble();
								break;
							}
						}
					}
					if (!num2.HasValue)
					{
						string[] array = new string[6] { "Depth", "H", "h", "D", "d", "Height" };
						foreach (string name2 in array)
						{
							Parameter parameter5 = element.LookupParameter(name2);
							if (parameter5 != null && parameter5.StorageType == StorageType.Double && parameter5.HasValue)
							{
								num2 = parameter5.AsDouble();
								break;
							}
						}
					}
					if (!num.HasValue || !num2.HasValue)
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance_0).get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							double num3 = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
							double num4 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
							if (!num.HasValue && num3 > 0.0)
							{
								num = num3;
							}
							if (!num2.HasValue && num4 > 0.0)
							{
								num2 = num4;
							}
						}
					}
					if (!num.HasValue || !num2.HasValue || !(num.Value > 0.0) || !(num2.Value > 0.0))
					{
						return null;
					}
					return (num.Value, num2.Value);
				}
				return null;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}


	[CompilerGenerated]
	private void Habn9Rvt9KO(object sender, RoutedEventArgs e)
	{
		try
		{
			avynMF2Ga8s();
			switch (Kh5n9mu832Y())
			{
			default:
				if (spPileCountInput != null)
				{
					((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Collapsed;
				}
				if (spOffsetOptions != null)
				{
					((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Visible;
				}
				if (txtGuide2 != null)
				{
					txtGuide2.Text = "• Khoảng cách A tự động tính = 3*D, nhập B (mép cọc-đài)";
				}
				if (txtGuide3 != null)
				{
					txtGuide3.Text = "• Chọn loại cọc, tham số D, loại đài móng và Level";
				}
				break;
			case 11:
				if (spPileCountInput != null)
				{
					((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Visible;
				}
				if (spOffsetOptions != null)
				{
					((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Collapsed;
				}
				if (txtGuide2 != null)
				{
					txtGuide2.Text = "• Nhập số cọc X, Y. Khoảng cách A tự động tính = 3*D";
				}
				if (txtGuide3 != null)
				{
					txtGuide3.Text = "• Nhập B (mép cọc-đài), chọn loại cọc, tham số D, loại đài móng và Level";
				}
				break;
			case 7:
				if (spPileCountInput != null)
				{
					((UIElement)spPileCountInput).Visibility = System.Windows.Visibility.Collapsed;
				}
				if (spOffsetOptions != null)
				{
					((UIElement)spOffsetOptions).Visibility = System.Windows.Visibility.Collapsed;
				}
				if (txtGuide2 != null)
				{
					txtGuide2.Text = "• Khoảng cách A tự động tính = 3*D, nhập B (mép cọc-đài)";
				}
				if (txtGuide3 != null)
				{
					txtGuide3.Text = "• Chọn loại cọc, tham số D, loại đài móng và Level";
				}
				break;
			}
			RLOnM4dlOl5();
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	[CompilerGenerated]
	private void hkhn9JocpR6(object sender, TextChangedEventArgs e)
	{
		if (!wKbn9S4htxD)
		{
			syanMK3jl7i();
		}
		RLOnM4dlOl5();
	}

	[CompilerGenerated]
	private void GNFn9DG9Quu(object sender, TextChangedEventArgs e)
	{
		RLOnM4dlOl5();
	}

	[CompilerGenerated]
	private void SGUn9bFYq8A(object sender, TextChangedEventArgs e)
	{
		RLOnM4dlOl5();
	}

	[CompilerGenerated]
	private void faOn9vK5IMv(object sender, TextChangedEventArgs e)
	{
		RLOnM4dlOl5();
	}

	[CompilerGenerated]
	private void q4mn9B0KY3U(object sender, RoutedEventArgs e)
	{
		Close();
	}

	internal static bool f7CbyXha5xJ5roXRsMvc()
	{
		return hP1jhqha8Ft8LFHe88sy == null;
	}
}
