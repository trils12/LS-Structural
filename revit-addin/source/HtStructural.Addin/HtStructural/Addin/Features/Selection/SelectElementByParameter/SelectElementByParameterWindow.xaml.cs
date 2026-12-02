using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Selection.SelectElementByParameter;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SelectElementByParameterWindow : BaseWindow, IComponentConnector
{
	public class Q1ru1MTgsvFkqses2JlB
	{
		[CompilerGenerated]
		private string AMITgHGDyTk;

		[CompilerGenerated]
		private SolidColorBrush qvfTgUkS0pm;

		internal static object bI7J1jrvWrOYmptJk4UG;

		public string Value
		{
			[CompilerGenerated]
			get
			{
				return AMITgHGDyTk;
			}
			[CompilerGenerated]
			set
			{
				AMITgHGDyTk = value;
			}
		}

		public SolidColorBrush PreviewBrush
		{
			[CompilerGenerated]
			get
			{
				return qvfTgUkS0pm;
			}
			[CompilerGenerated]
			set
			{
				qvfTgUkS0pm = value;
			}
		}

		internal static bool rtkCVnrv80Wgw6duVY18()
		{
			return bI7J1jrvWrOYmptJk4UG == null;
		}
	}

	private UIApplication mTT1KisG9I;

	private Document ax51E6KOnj;

	private UIDocument e0x14Rxwjo;

	private List<string> iHa1otqsOs = new List<string>();

	private System.Windows.Media.Color vTi1kOY8Vy = Colors.Red;

	private readonly SelectElementByParameterHandler sQy1AIjT39;

	private readonly ExternalEvent NDX1F0FgWY;

	private bool jdi1YuB92g;

	private static object d17cBSh7zsKKRWcg8JlN;

	public SelectElementByParameterWindow(UIApplication uiapplication_1, SelectElementByParameterHandler selectElementByParameterHandler_1, ExternalEvent externalEvent_1)
	{
		InitializeComponent();
		mTT1KisG9I = uiapplication_1;
		e0x14Rxwjo = uiapplication_1.ActiveUIDocument;
		ax51E6KOnj = e0x14Rxwjo.Document;
		sQy1AIjT39 = selectElementByParameterHandler_1;
		NDX1F0FgWY = externalEvent_1;
		((Selector)SelectionTypeCombo).SelectionChanged += hFj1hxIy6s;
		((Selector)CategoryCombo).SelectionChanged += lvP1w6CrfJ;
		((Selector)ParameterCombo).SelectionChanged += zIO1XD7vnO;
		((TextBoxBase)SearchTextBox).TextChanged += Vwd10HWGy0;
		((ButtonBase)FindParameterValuesButton).Click += rRc1f4E4gN;
		((ButtonBase)SelectAllButton).Click += zPw1S0mAAd;
		((ButtonBase)ClearAllButton).Click += plB1WutlMR;
		((Selector)ParameterValueListBox).SelectionChanged += u7j1IopgLH;
		((ButtonBase)ApplyColorButton).Click += vHv17tycsJ;
		((ButtonBase)IsolateButton).Click += dhJ1u9U8LZ;
		((ButtonBase)ResetViewButton).Click += diH11uFPmS;
		((ButtonBase)OkButton).Click += RxP1g8dKip;
		uSE1vc4Cin();
		Obq1Bpyr3T();
	}

	private void uSE1vc4Cin()
	{
		IOrderedEnumerable<Element> orderedEnumerable = from l in new FilteredElementCollector(ax51E6KOnj).OfClass(typeof(Level)).ToElements()
			orderby ((Level)l).Elevation
			select l;
		((ItemsControl)LevelCombo).Items.Clear();
		foreach (Element item in orderedEnumerable)
		{
			((ItemsControl)LevelCombo).Items.Add(item.Name);
		}
		if (((ItemsControl)LevelCombo).Items.Count > 0)
		{
			((Selector)LevelCombo).SelectedIndex = 0;
		}
	}

	private void Obq1Bpyr3T()
	{
		try
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Element item in new FilteredElementCollector(ax51E6KOnj, ax51E6KOnj.ActiveView.Id).WhereElementIsNotElementType())
			{
				if (item.Category != null && !string.IsNullOrEmpty(item.Category.Name))
				{
					hashSet.Add(item.Category.Name);
				}
			}
			((ItemsControl)CategoryCombo).Items.Clear();
			((ItemsControl)CategoryCombo).Items.Add("All Categories");
			foreach (string item2 in hashSet.OrderBy((string c) => c))
			{
				((ItemsControl)CategoryCombo).Items.Add(item2);
			}
			if (((ItemsControl)CategoryCombo).Items.Count > 0)
			{
				((Selector)CategoryCombo).SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error populating categories: " + ex.Message);
		}
	}

	private Dictionary<string, Category> pE21GJln2p()
	{
		Dictionary<string, Category> dictionary = new Dictionary<string, Category>();
		foreach (Category category in ax51E6KOnj.Settings.Categories)
		{
			try
			{
				if (category.AllowsBoundParameters)
				{
					dictionary[category.Name] = category;
				}
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private void hFj1hxIy6s(object sender, SelectionChangedEventArgs e)
	{
		int selectedIndex = ((Selector)SelectionTypeCombo).SelectedIndex;
		LevelSelectionPanel.Visibility = ((selectedIndex != 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
	}

	private void lvP1w6CrfJ(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)CategoryCombo).SelectedItem != null)
		{
			string string_ = ((Selector)CategoryCombo).SelectedItem.ToString();
			pFB1QeaXa7(string_);
		}
	}

	private void pFB1QeaXa7(string string_0)
	{
		try
		{
			((ItemsControl)ParameterCombo).Items.Clear();
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Element item in ui416eo25B(string_0))
			{
				foreach (Parameter parameter in item.Parameters)
				{
					if (parameter.Definition != null && !string.IsNullOrEmpty(parameter.Definition.Name))
					{
						hashSet.Add(parameter.Definition.Name);
					}
				}
			}
			foreach (string item2 in hashSet.OrderBy((string p) => p))
			{
				((ItemsControl)ParameterCombo).Items.Add(item2);
			}
			if (((ItemsControl)ParameterCombo).Items.Count > 0)
			{
				((Selector)ParameterCombo).SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error populating parameters: " + ex.Message);
		}
	}

	private List<Element> ui416eo25B(string string_0)
	{
		List<Element> list = new List<Element>();
		try
		{
			int selectedIndex = ((Selector)SelectionTypeCombo).SelectedIndex;
			FilteredElementCollector filteredElementCollector = null;
			switch (selectedIndex)
			{
			case 3:
				filteredElementCollector = new FilteredElementCollector(ax51E6KOnj);
				goto default;
			default:
				if (filteredElementCollector == null)
				{
					if (selectedIndex == 2 && string_0 != "All Categories")
					{
						list = list.Where((Element e) => e.Category != null && e.Category.Name == string_0).ToList();
					}
					break;
				}
				filteredElementCollector = filteredElementCollector.WhereElementIsNotElementType();
				if (string_0 != "All Categories")
				{
					Dictionary<string, Category> dictionary = pE21GJln2p();
					if (dictionary.ContainsKey(string_0))
					{
						Category category = dictionary[string_0];
						filteredElementCollector = filteredElementCollector.OfCategoryId(category.Id);
					}
				}
				list.AddRange(filteredElementCollector.ToElements());
				break;
			case 0:
				filteredElementCollector = new FilteredElementCollector(ax51E6KOnj, ax51E6KOnj.ActiveView.Id);
				goto default;
			case 1:
			{
				string text = ((Selector)LevelCombo).SelectedItem?.ToString();
				if (!string.IsNullOrEmpty(text) && wg91rhWIAZ(text) != null)
				{
					filteredElementCollector = new FilteredElementCollector(ax51E6KOnj).WhereElementIsNotElementType();
					List<Element> list2 = new List<Element>();
					foreach (Element item in filteredElementCollector.ToElements())
					{
						Parameter parameter = item.get_Parameter(BuiltInParameter.LEVEL_PARAM);
						if (parameter == null || parameter.AsValueString() != text)
						{
							parameter = item.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM);
						}
						if (parameter == null || parameter.AsValueString() != text)
						{
							parameter = item.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
						}
						if (parameter != null && parameter.AsValueString() == text)
						{
							list2.Add(item);
						}
					}
					return list2;
				}
				goto default;
			}
			case 2:
			{
				ICollection<ElementId> elementIds = e0x14Rxwjo.Selection.GetElementIds();
				list.AddRange(elementIds.Select((ElementId id) => ax51E6KOnj.GetElement(id)));
				goto default;
			}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error getting elements: " + ex.Message);
		}
		return list;
	}

	private Level wg91rhWIAZ(string string_0)
	{
		return new FilteredElementCollector(ax51E6KOnj).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => l.Name == string_0);
	}

	private void zIO1XD7vnO(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			string name;
			object obj;
			if (((Selector)ParameterCombo).SelectedItem != null)
			{
				name = ((Selector)ParameterCombo).SelectedItem.ToString();
				object selectedItem = ((Selector)CategoryCombo).SelectedItem;
				if (selectedItem != null)
				{
					obj = selectedItem.ToString();
					if (obj != null)
					{
						goto IL_0042;
					}
				}
				else
				{
					obj = null;
				}
				obj = "All Categories";
				goto IL_0042;
			}
			((ItemsControl)ParameterValueListBox).Items.Clear();
			iHa1otqsOs.Clear();
			KaL1yB3KN5();
			return;
			IL_0042:
			string string_ = (string)obj;
			List<Element> list = ui416eo25B(string_);
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Element item in list)
			{
				Parameter parameter = item.LookupParameter(name);
				if (parameter == null || !parameter.HasValue)
				{
					continue;
				}
				string text = null;
				try
				{
					text = parameter.AsValueString();
					if (string.IsNullOrEmpty(text) && parameter.StorageType == StorageType.String)
					{
						text = parameter.AsString();
					}
				}
				catch
				{
					object obj3;
					if (parameter.StorageType != StorageType.String)
					{
						if (parameter.StorageType != StorageType.Integer)
						{
							if (parameter.StorageType != StorageType.Double)
							{
								if (parameter.StorageType == StorageType.ElementId)
								{
									ElementId elementId = parameter.AsElementId();
									if (elementId != null && elementId != ElementId.InvalidElementId)
									{
										Element element = ax51E6KOnj.GetElement(elementId);
										if (element == null)
										{
											obj3 = null;
										}
										else
										{
											obj3 = element.Name;
											if (obj3 != null)
											{
												goto IL_0127;
											}
										}
										obj3 = elementId.ToString();
										goto IL_0127;
									}
								}
							}
							else
							{
								text = parameter.AsDouble().ToString();
							}
						}
						else
						{
							text = parameter.AsInteger().ToString();
						}
					}
					else
					{
						text = parameter.AsString();
					}
					goto end_IL_00a5;
					IL_0127:
					text = (string)obj3;
					end_IL_00a5:;
				}
				if (!string.IsNullOrEmpty(text))
				{
					hashSet.Add(text);
				}
			}
			iHa1otqsOs = hashSet.OrderBy((string v) => v).ToList();
			k1x12EMDkk();
			KaL1yB3KN5();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Vwd10HWGy0(object sender, TextChangedEventArgs e)
	{
	}

	private void k1x12EMDkk()
	{
		((ItemsControl)ParameterValueListBox).Items.Clear();
		string text = ((System.Windows.Controls.TextBox)SearchTextBox).Text;
		object obj;
		if (text == null)
		{
			obj = null;
		}
		else
		{
			obj = text.ToLower();
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		obj = "";
		goto IL_0030;
		IL_0030:
		string m2NTgxPvSPZ = (string)obj;
		List<string> list = ((!string.IsNullOrWhiteSpace(m2NTgxPvSPZ)) ? iHa1otqsOs.Where((string v) => v.ToLower().Contains(m2NTgxPvSPZ)).ToList() : iHa1otqsOs);
		new Random(42);
		for (int num = 0; num < list.Count; num++)
		{
			double double_ = (double)num * 137.508 % 360.0;
			double double_2 = 0.7 + (double)(num % 3) * 0.1;
			double double_3 = 0.5 + (double)(num % 2) * 0.1;
			YfB1O9ZnSf(double_, double_2, double_3, out var byte_, out var byte_2, out var byte_3);
			SolidColorBrush previewBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte_, byte_2, byte_3));
			((ItemsControl)ParameterValueListBox).Items.Add(new Q1ru1MTgsvFkqses2JlB
			{
				Value = list[num],
				PreviewBrush = previewBrush
			});
		}
	}

	private void rRc1f4E4gN(object sender, RoutedEventArgs e)
	{
		k1x12EMDkk();
		KaL1yB3KN5();
	}

	private void u7j1IopgLH(object sender, SelectionChangedEventArgs e)
	{
		KaL1yB3KN5();
	}

	private void KaL1yB3KN5()
	{
		try
		{
			int count = ((ListBox)ParameterValueListBox).SelectedItems.Count;
			SelectedCountText.Text = count.ToString();
		}
		catch
		{
			SelectedCountText.Text = "0";
		}
	}

	private void zPw1S0mAAd(object sender, RoutedEventArgs e)
	{
		try
		{
			((ListBox)ParameterValueListBox).SelectAll();
			KaL1yB3KN5();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void plB1WutlMR(object sender, RoutedEventArgs e)
	{
		try
		{
			((ListBox)ParameterValueListBox).UnselectAll();
			KaL1yB3KN5();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<Element> I2P18BTSRg()
	{
		try
		{
			string text = ((Selector)CategoryCombo).SelectedItem?.ToString();
			string text2 = ((Selector)ParameterCombo).SelectedItem?.ToString();
			ComboBoxItem obj = ((Selector)FilterRuleCombo).SelectedItem as ComboBoxItem;
			object obj2;
			if (obj != null)
			{
				obj2 = obj.Content.ToString();
				if (obj2 != null)
				{
					goto IL_004b;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "equals";
			goto IL_004b;
			IL_004b:
			string string_ = (string)obj2;
			List<string> list = (from Q1ru1MTgsvFkqses2JlB item in ((ListBox)ParameterValueListBox).SelectedItems
				select item.Value).ToList();
			if (!string.IsNullOrEmpty(text))
			{
				List<Element> list2 = ui416eo25B(text);
				if (!string.IsNullOrEmpty(text2) && list.Any())
				{
					List<Element> list3 = new List<Element>();
					foreach (Element item in list2)
					{
						Parameter parameter = item.LookupParameter(text2);
						if (parameter == null || !parameter.HasValue)
						{
							continue;
						}
						foreach (string item2 in list)
						{
							if (lox15UiuRj(parameter, string_, item2))
							{
								list3.Add(item);
								break;
							}
						}
					}
					list2 = list3;
				}
				return list2;
			}
			return new List<Element>();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			return new List<Element>();
		}
	}

	private bool lox15UiuRj(Parameter parameter_0, string string_0, string string_1)
	{
		try
		{
			string text = null;
			try
			{
				text = parameter_0.AsValueString();
				if (string.IsNullOrEmpty(text) && parameter_0.StorageType == StorageType.String)
				{
					text = parameter_0.AsString();
				}
			}
			catch
			{
				object obj2;
				if (parameter_0.StorageType != StorageType.String)
				{
					if (parameter_0.StorageType != StorageType.Integer)
					{
						if (parameter_0.StorageType != StorageType.Double)
						{
							if (parameter_0.StorageType == StorageType.ElementId)
							{
								ElementId elementId = parameter_0.AsElementId();
								if (elementId != null && elementId != ElementId.InvalidElementId)
								{
									Element element = ax51E6KOnj.GetElement(elementId);
									if (element != null)
									{
										obj2 = element.Name;
										if (obj2 != null)
										{
											goto IL_007a;
										}
									}
									else
									{
										obj2 = null;
									}
									obj2 = elementId.ToString();
									goto IL_007a;
								}
							}
						}
						else
						{
							text = parameter_0.AsDouble().ToString();
						}
					}
					else
					{
						text = parameter_0.AsInteger().ToString();
					}
				}
				else
				{
					text = parameter_0.AsString();
				}
				goto end_IL_0027;
				IL_007a:
				text = (string)obj2;
				end_IL_0027:;
			}
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			text = text.ToLower();
			string_1 = string_1.ToLower();
			if (string_0 != null)
			{
				double result;
				double result2;
				switch (string_0.Length)
				{
				case 16:
					if (!(string_0 == "does not contain"))
					{
						break;
					}
					return !text.Contains(string_1);
				case 24:
					if (!(string_0 == "is less than or equal to"))
					{
						break;
					}
					if (!double.TryParse(text, out result) || !double.TryParse(string_1, out result2))
					{
						return false;
					}
					return result <= result2;
				case 15:
					if (!(string_0 == "is greater than"))
					{
						break;
					}
					if (!double.TryParse(text, out result) || !double.TryParse(string_1, out result2))
					{
						return false;
					}
					return result > result2;
				case 27:
					if (!(string_0 == "is greater than or equal to"))
					{
						break;
					}
					if (double.TryParse(text, out result) && double.TryParse(string_1, out result2))
					{
						return result >= result2;
					}
					return false;
				case 9:
					if (!(string_0 == "ends with"))
					{
						break;
					}
					return text.EndsWith(string_1);
				case 14:
					if (!(string_0 == "does not equal"))
					{
						break;
					}
					return text != string_1;
				case 6:
					if (!(string_0 == "equals"))
					{
						break;
					}
					return text == string_1;
				case 12:
					if (!(string_0 == "is less than"))
					{
						break;
					}
					if (!double.TryParse(text, out result) || !double.TryParse(string_1, out result2))
					{
						return false;
					}
					return result < result2;
				case 8:
					if (!(string_0 == "contains"))
					{
						break;
					}
					return text.Contains(string_1);
				case 11:
					if (!(string_0 == "begins with"))
					{
						break;
					}
					return text.StartsWith(string_1);
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private void dhJ1u9U8LZ(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> source = I2P18BTSRg();
			if (!source.Any())
			{
				MessageBox.Show("Không có đối tượng nào để cô lập.\nVui lòng chọn category, parameter và giá trị.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			List<ElementId> ppsTgcUOWta = source.Select((Element el) => el.Id).ToList();
			sQy1AIjT39.r0hc9YA4m0((UIApplication uiApp) =>
			{
				Document document = uiApp.ActiveUIDocument?.Document;
				UIDocument activeUIDocument = uiApp.ActiveUIDocument;
				if (document != null && activeUIDocument != null)
				{
					using (Transaction transaction = new Transaction(document, "Isolate Elements"))
					{
						transaction.Start();
						activeUIDocument.ActiveView.IsolateElementsTemporary(ppsTgcUOWta);
						transaction.Commit();
					}
					activeUIDocument.Selection.SetElementIds(ppsTgcUOWta);
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_IsolatedCount, ppsTgcUOWta.Count), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}));
				}
			});
			NDX1F0FgWY.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void diH11uFPmS(object sender, RoutedEventArgs e)
	{
		try
		{
			sQy1AIjT39.r0hc9YA4m0((UIApplication uiapplication_1) =>
			{
				Document document = uiapplication_1.ActiveUIDocument?.Document;
				UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
				if (document != null && activeUIDocument != null)
				{
					using (Transaction transaction = new Transaction(document, "Reset View"))
					{
						transaction.Start();
						activeUIDocument.ActiveView.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
						transaction.Commit();
					}
					activeUIDocument.Selection.SetElementIds(new List<ElementId>());
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show(Strings.Common_Msg_ResetView, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}));
				}
			});
			NDX1F0FgWY.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void vHv17tycsJ(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> elements = I2P18BTSRg();
			if (!elements.Any())
			{
				MessageBox.Show("Không có đối tượng nào để gán màu.\nVui lòng chọn category, parameter và giá trị.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string XorTgRnB4Ro = ((Selector)ParameterCombo).SelectedItem?.ToString();
			Dictionary<string, System.Windows.Media.Color> dictionary = ((ItemsControl)ParameterValueListBox).Items.Cast<Q1ru1MTgsvFkqses2JlB>().ToDictionary((Q1ru1MTgsvFkqses2JlB item) => item.Value, (Q1ru1MTgsvFkqses2JlB item) => item.PreviewBrush.Color);
			List<IGrouping<string, Element>> kZ5TgJmuR7F = elements.GroupBy((Element el) =>
			{
				if (string.IsNullOrEmpty(XorTgRnB4Ro))
				{
					return "N/A";
				}
				Parameter parameter = el.LookupParameter(XorTgRnB4Ro);
				return (parameter != null) ? (parameter.AsValueString() ?? parameter.AsString() ?? "N/A") : "N/A";
			}).ToList();
			Random random = new Random();
			Dictionary<string, Autodesk.Revit.DB.Color> xaXTgDHsOmY = new Dictionary<string, Autodesk.Revit.DB.Color>();
			foreach (IGrouping<string, Element> item in kZ5TgJmuR7F)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					System.Windows.Media.Color color = dictionary[item.Key];
					xaXTgDHsOmY[item.Key] = new Autodesk.Revit.DB.Color(color.R, color.G, color.B);
				}
				else
				{
					int num = random.Next(0, 360);
					YfB1O9ZnSf(num, 0.7, 0.5, out var byte_, out var byte_2, out var byte_3);
					xaXTgDHsOmY[item.Key] = new Autodesk.Revit.DB.Color(byte_, byte_2, byte_3);
				}
			}
			sQy1AIjT39.r0hc9YA4m0((UIApplication uiApp) =>
			{
				Document document = uiApp.ActiveUIDocument?.Document;
				UIDocument activeUIDocument = uiApp.ActiveUIDocument;
				if (document != null && activeUIDocument != null)
				{
					View activeView = activeUIDocument.ActiveView;
					ElementId elementId = ElementId.InvalidElementId;
					try
					{
						FillPatternElement? fillPatternElement = (from FillPatternElement fp in new FilteredElementCollector(document).OfClass(typeof(FillPatternElement))
							where fp.GetFillPattern().Target == FillPatternTarget.Drafting && fp.GetFillPattern().IsSolidFill
							select fp).FirstOrDefault();
						object obj;
						if (fillPatternElement == null)
						{
							obj = null;
						}
						else
						{
							obj = fillPatternElement.Id;
							if (obj != null)
							{
								goto IL_0095;
							}
						}
						obj = ElementId.InvalidElementId;
						goto IL_0095;
						IL_0095:
						elementId = (ElementId)obj;
					}
					catch
					{
					}
					using (Transaction transaction = new Transaction(document, "Apply Random Color to Elements"))
					{
						transaction.Start();
						foreach (IGrouping<string, Element> item2 in kZ5TgJmuR7F)
						{
							Autodesk.Revit.DB.Color color2 = xaXTgDHsOmY[item2.Key];
							OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
							overrideGraphicSettings.SetProjectionLineColor(color2);
							overrideGraphicSettings.SetCutLineColor(color2);
							if (!(elementId != ElementId.InvalidElementId))
							{
								overrideGraphicSettings.SetSurfaceForegroundPatternColor(color2);
								overrideGraphicSettings.SetCutForegroundPatternColor(color2);
							}
							else
							{
								overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
								overrideGraphicSettings.SetSurfaceForegroundPatternColor(color2);
								overrideGraphicSettings.SetSurfaceForegroundPatternVisible(fillPatternVisible: true);
								overrideGraphicSettings.SetCutForegroundPatternId(elementId);
								overrideGraphicSettings.SetCutForegroundPatternColor(color2);
								overrideGraphicSettings.SetCutForegroundPatternVisible(fillPatternVisible: true);
							}
							foreach (Element item3 in item2)
							{
								activeView.SetElementOverrides(item3.Id, overrideGraphicSettings);
							}
						}
						transaction.Commit();
					}
					List<ElementId> qSTTgvykHVO = elements.Select((Element el) => el.Id).ToList();
					activeUIDocument.Selection.SetElementIds(qSTTgvykHVO);
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_AssignedColorCount, qSTTgvykHVO.Count), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}));
				}
			});
			NDX1F0FgWY.Raise();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void YfB1O9ZnSf(double double_0, double double_1, double double_2, out byte byte_0, out byte byte_1, out byte byte_2)
	{
		double num = (1.0 - Math.Abs(2.0 * double_2 - 1.0)) * double_1;
		double num2 = num * (1.0 - Math.Abs(double_0 / 60.0 % 2.0 - 1.0));
		double num3 = double_2 - num / 2.0;
		double num4;
		double num5;
		double num6;
		if (double_0 >= 60.0)
		{
			if (double_0 >= 120.0)
			{
				if (double_0 >= 180.0)
				{
					if (double_0 >= 240.0)
					{
						if (double_0 >= 300.0)
						{
							num4 = num;
							num5 = 0.0;
							num6 = num2;
						}
						else
						{
							num4 = num2;
							num5 = 0.0;
							num6 = num;
						}
					}
					else
					{
						num4 = 0.0;
						num5 = num2;
						num6 = num;
					}
				}
				else
				{
					num4 = 0.0;
					num5 = num;
					num6 = num2;
				}
			}
			else
			{
				num4 = num2;
				num5 = num;
				num6 = 0.0;
			}
		}
		else
		{
			num4 = num;
			num5 = num2;
			num6 = 0.0;
		}
		byte_0 = (byte)Math.Round((num4 + num3) * 255.0);
		byte_1 = (byte)Math.Round((num5 + num3) * 255.0);
		byte_2 = (byte)Math.Round((num6 + num3) * 255.0);
	}

	private ElementId B3F1qdfw6d()
	{
		try
		{
			FillPatternElement? fillPatternElement = (from FillPatternElement fp in new FilteredElementCollector(ax51E6KOnj).OfClass(typeof(FillPatternElement))
				where fp.GetFillPattern().Target == FillPatternTarget.Drafting && fp.GetFillPattern().IsSolidFill
				select fp).FirstOrDefault();
			object obj;
			if (fillPatternElement != null)
			{
				obj = fillPatternElement.Id;
				if (obj != null)
				{
					goto IL_005e;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_005e;
			IL_005e:
			return (ElementId)obj;
		}
		catch
		{
			return ElementId.InvalidElementId;
		}
	}

	private void RxP1g8dKip(object sender, RoutedEventArgs e)
	{
		try
		{
			List<Element> source = I2P18BTSRg();
			if (source.Any())
			{
				List<ElementId> nNQTgwZs4j7 = source.Select((Element el) => el.Id).ToList();
				sQy1AIjT39.r0hc9YA4m0((UIApplication uiApp) =>
				{
					UIDocument activeUIDocument = uiApp.ActiveUIDocument;
					if (activeUIDocument != null)
					{
						activeUIDocument.Selection.SetElementIds(nNQTgwZs4j7);
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							MessageBox.Show($"Đã chọn {nNQTgwZs4j7.Count} đối tượng", Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
							Close();
						}));
					}
				});
				NDX1F0FgWY.Raise();
			}
			else
			{
				MessageBox.Show("Không có đối tượng nào để chọn.\nVui lòng chọn category, parameter và giá trị.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}


	[CompilerGenerated]
	private void vbh1aGWcBA(UIApplication uiapplication_1)
	{
		Document document = uiapplication_1.ActiveUIDocument?.Document;
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (document != null && activeUIDocument != null)
		{
			using (Transaction transaction = new Transaction(document, "Reset View"))
			{
				transaction.Start();
				activeUIDocument.ActiveView.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
				transaction.Commit();
			}
			activeUIDocument.Selection.SetElementIds(new List<ElementId>());
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				MessageBox.Show(Strings.Common_Msg_ResetView, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}));
		}
	}

	internal static bool FOXLDkhOV18uPAmWEpcp()
	{
		return d17cBSh7zsKKRWcg8JlN == null;
	}
}
