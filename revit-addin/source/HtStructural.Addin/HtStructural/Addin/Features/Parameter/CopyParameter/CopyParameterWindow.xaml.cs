using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.UI.Controls;
using HtStructural.Addin.Features.Setup.About;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Parameter.CopyParameter;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class CopyParameterWindow : BaseWindow, IComponentConnector
{
	private class oIX84OT1d7bD5yVwyVVK
	{
		[CompilerGenerated]
		private readonly Parameter GMDT1t1mBYw;

		[CompilerGenerated]
		private readonly Definition Px3T1zbV5tG;

		[CompilerGenerated]
		private readonly string rFwT7VaZ6C1;

		[CompilerGenerated]
		private readonly bool lPQT7nuVtvK;

		[CompilerGenerated]
		private readonly string SjET7sVqHgp;

		[CompilerGenerated]
		private readonly Category NFRT7Hk8YGL;

		[CompilerGenerated]
		private readonly string DyGT7UPcLue;

		private static object HkrEJPrJ4pQWqjdpE1fh;

		public Parameter Parameter
		{
			[CompilerGenerated]
			get
			{
				return GMDT1t1mBYw;
			}
		}

		public Definition Definition
		{
			[CompilerGenerated]
			get
			{
				return Px3T1zbV5tG;
			}
		}

		public string ValueString
		{
			[CompilerGenerated]
			get
			{
				return rFwT7VaZ6C1;
			}
		}

		public bool IsInstance
		{
			[CompilerGenerated]
			get
			{
				return lPQT7nuVtvK;
			}
		}

		public string TypeDisplay
		{
			[CompilerGenerated]
			get
			{
				return SjET7sVqHgp;
			}
		}

		public Category Category
		{
			[CompilerGenerated]
			get
			{
				return NFRT7Hk8YGL;
			}
		}

		public string CategoryName
		{
			[CompilerGenerated]
			get
			{
				return DyGT7UPcLue;
			}
		}

		public oIX84OT1d7bD5yVwyVVK(Parameter parameter_1, Document document_0, bool bool_1, Category category_1 = null)
		{
			GMDT1t1mBYw = parameter_1;
			Px3T1zbV5tG = parameter_1.Definition;
			lPQT7nuVtvK = bool_1;
			rFwT7VaZ6C1 = WPYT1pqUDVR(parameter_1, document_0);
			SjET7sVqHgp = (bool_1 ? "Instance" : "Type");
			NFRT7Hk8YGL = category_1;
			object obj;
			if (category_1 == null)
			{
				obj = null;
			}
			else
			{
				obj = category_1.Name;
				if (obj != null)
				{
					goto IL_0064;
				}
			}
			obj = string.Empty;
			goto IL_0064;
			IL_0064:
			DyGT7UPcLue = (string)obj;
		}

		private static string WPYT1pqUDVR(Parameter parameter_1, Document document_0)
		{
			try
			{
				if (parameter_1 != null)
				{
					switch (parameter_1.StorageType)
					{
					case StorageType.ElementId:
					{
						ElementId elementId = parameter_1.AsElementId();
						if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
						{
							Element element = document_0.GetElement(elementId);
							if (element != null)
							{
								try
								{
									object obj;
									if (element != null)
									{
										obj = element.Name;
										if (obj != null)
										{
											goto IL_017e;
										}
									}
									else
									{
										obj = null;
									}
									Parameter parameter = element.get_Parameter(BuiltInParameter.VIEW_NAME);
									if (parameter != null)
									{
										obj = parameter.AsString();
										if (obj != null)
										{
											goto IL_017e;
										}
									}
									else
									{
										obj = null;
									}
									obj = $"{element.Category?.Name} ({element.Id})";
									goto IL_017e;
									IL_017e:
									return (string)obj;
								}
								catch
								{
									return $"{element.Category?.Name} ({element.Id})";
								}
							}
							return $"<ID: {elementId}>";
						}
						return "<None>";
					}
					default:
						return "<None>";
					case StorageType.Integer:
						return parameter_1.AsInteger().ToString();
					case StorageType.Double:
						return (!string.IsNullOrEmpty(parameter_1.AsValueString())) ? parameter_1.AsValueString() : parameter_1.AsDouble().ToString();
					case StorageType.String:
						return (!string.IsNullOrEmpty(parameter_1.AsString())) ? parameter_1.AsString() : "<Empty>";
					}
				}
				return "<N/A>";
			}
			catch (Exception ex)
			{
				return "<Error: " + ex.Message + ">";
			}
		}

		internal static bool zTyy05rJogoForGUDgcf()
		{
			return HkrEJPrJ4pQWqjdpE1fh == null;
		}
	}

	private class aFm5byT7LPIQIW0npWaM
	{
		[CompilerGenerated]
		private string vAFT7CPp4Mx = string.Empty;

		[CompilerGenerated]
		private string xfTT7iAFqgu = string.Empty;

		[CompilerGenerated]
		private string mcRT7eGfgO4 = string.Empty;

		[CompilerGenerated]
		private string x4TT7letnJA = string.Empty;

		[CompilerGenerated]
		private string G7oT7MDIKAy = string.Empty;

		private static object fGK6u4rJAnJ9NmZ8JBhg;

		public string ElementIdDisplay
		{
			[CompilerGenerated]
			get
			{
				return vAFT7CPp4Mx;
			}
			[CompilerGenerated]
			set
			{
				vAFT7CPp4Mx = value;
			}
		}

		public string ElementNameDisplay
		{
			[CompilerGenerated]
			get
			{
				return xfTT7iAFqgu;
			}
			[CompilerGenerated]
			set
			{
				xfTT7iAFqgu = value;
			}
		}

		public string SourceValue
		{
			[CompilerGenerated]
			get
			{
				return mcRT7eGfgO4;
			}
			[CompilerGenerated]
			set
			{
				mcRT7eGfgO4 = value;
			}
		}

		public string DestOldValue
		{
			[CompilerGenerated]
			get
			{
				return x4TT7letnJA;
			}
			[CompilerGenerated]
			set
			{
				x4TT7letnJA = value;
			}
		}

		public string DestNewValue
		{
			[CompilerGenerated]
			get
			{
				return G7oT7MDIKAy;
			}
			[CompilerGenerated]
			set
			{
				G7oT7MDIKAy = value;
			}
		}

		internal static bool qEgvr0rJFvHfYxYbB7GA()
		{
			return fGK6u4rJAnJ9NmZ8JBhg == null;
		}
	}

	private readonly UIApplication AIOfqoEei2;

	private readonly UIDocument mc9fgoGn3n;

	private readonly Document BqUfahQyoG;

	private List<Category> t1KfKevbmm = new List<Category>();

	private List<oIX84OT1d7bD5yVwyVVK> scbfEkQEXA = new List<oIX84OT1d7bD5yVwyVVK>();

	private List<oIX84OT1d7bD5yVwyVVK> ekjf4k97RY = new List<oIX84OT1d7bD5yVwyVVK>();

	private Element? pVBfoaxUWy;

	private ElementType? z7bfkXRdeM;

	private Element? DFPfAO9fi9;

	private ElementType? qivfFDqRYa;

	private readonly Dictionary<FrameworkElement, string> G5cfYf3ur0 = new Dictionary<FrameworkElement, string>();

	private readonly string oLFfdqkKSr;

	private static readonly BuiltInCategory[] lvffpyq9Dd;

	private bool KASftvGL1A;

	private static object GUhyP6h17VZL8VrF6uBn;

	public CopyParameterWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		AIOfqoEei2 = uiapplication_1;
		mc9fgoGn3n = uiapplication_1.ActiveUIDocument;
		BqUfahQyoG = mc9fgoGn3n.Document;
		try
		{
			string path = Path.GetDirectoryName(typeof(CopyParameterWindow).Assembly.Location) ?? Environment.CurrentDirectory;
			oLFfdqkKSr = Path.Combine(path, "CopyParameter.log.txt");
			File.WriteAllText(oLFfdqkKSr, $"--- Log start: {DateTime.Now} ---{Environment.NewLine}");
		}
		catch
		{
			oLFfdqkKSr = Path.Combine(Path.GetTempPath(), "CopyParameter.log.txt");
		}
		G5cfYf3ur0[(FrameworkElement)txt_search_nguon] = "Search Parameter Nguồn...";
		G5cfYf3ur0[(FrameworkElement)txt_search_dich] = "Search Parameter Đích...";
		foreach (KeyValuePair<FrameworkElement, string> item in G5cfYf3ur0)
		{
			if (item.Key is System.Windows.Controls.TextBox textBox)
			{
				textBox.Text = item.Value;
				textBox.Foreground = UiThemeManager.Kk5MBJhYXl<Brush>("TextSecondaryBrush") ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(158, 158, 158));
			}
		}
	}

	private void Log(string msg)
	{
		try
		{
			File.AppendAllText(oLFfdqkKSr, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			Log("Window_Loaded start");
			Title = ((!(LanguageManager.CurrentLanguage == "vi")) ? "Copy Parameter" : "Sao chép Tham số");
			t1KfKevbmm.Clear();
			BuiltInCategory[] array = lvffpyq9Dd;
			foreach (BuiltInCategory categoryId in array)
			{
				Category category = Category.GetCategory(BqUfahQyoG, categoryId);
				if (category != null && new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsNotElementType().GetElementCount() > 0)
				{
					t1KfKevbmm.Add(category);
				}
			}
			t1KfKevbmm = t1KfKevbmm.OrderBy((Category c) => c.Name).ToList();
			((ItemsControl)cb_category_nguon).ItemsSource = t1KfKevbmm;
			((ItemsControl)cb_category_nguon).DisplayMemberPath = "Name";
			((ItemsControl)cb_category_dich).ItemsSource = t1KfKevbmm;
			((ItemsControl)cb_category_dich).DisplayMemberPath = "Name";
			if (t1KfKevbmm.Any())
			{
				Category selectedItem = t1KfKevbmm.FirstOrDefault((Category c) => c.Id.bqynAg4Pog4() == -2001320) ?? t1KfKevbmm.First();
				((Selector)cb_category_nguon).SelectedItem = selectedItem;
				((Selector)cb_category_dich).SelectedItem = selectedItem;
			}
			Log($"Loaded {t1KfKevbmm.Count} categories into ComboBoxes");
		}
		catch (Exception ex)
		{
			Log("Window_Loaded error: " + ex.Message);
			MessageBox.Show(Strings.Common_Msg_ErrorLoadCategories);
		}
	}

	private void SSJfXUlrAW(object sender, RoutedEventArgs e)
	{
		try
		{
			if (sender is System.Windows.Controls.TextBox textBox && G5cfYf3ur0.TryGetValue(textBox, out var value) && textBox.Text == value)
			{
				textBox.Text = string.Empty;
				textBox.Foreground = UiThemeManager.Kk5MBJhYXl<Brush>("TextPrimaryBrush") ?? Brushes.White;
			}
		}
		catch (Exception ex)
		{
			Log("Txt_search_GotFocus: " + ex.Message);
		}
	}

	private void RKKf05HWAO(object sender, RoutedEventArgs e)
	{
		try
		{
			if (sender is System.Windows.Controls.TextBox textBox && G5cfYf3ur0.TryGetValue(textBox, out var value) && string.IsNullOrWhiteSpace(textBox.Text))
			{
				textBox.Text = value;
				textBox.Foreground = UiThemeManager.Kk5MBJhYXl<Brush>("TextSecondaryBrush") ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(158, 158, 158));
			}
		}
		catch (Exception ex)
		{
			Log("Txt_search_LostFocus: " + ex.Message);
		}
	}

	private void ygmf2BrEAm(object sender, TextChangedEventArgs e)
	{
		try
		{
			if (sender is System.Windows.Controls.TextBox textBox && G5cfYf3ur0.TryGetValue(textBox, out var value) && textBox.Text == value)
			{
				return;
			}
			System.Windows.Controls.TextBox obj = sender as System.Windows.Controls.TextBox;
			object obj2;
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				string text = obj.Text;
				if (text == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = text.ToLower();
					if (obj2 != null)
					{
						goto IL_0029;
					}
				}
			}
			obj2 = string.Empty;
			goto IL_0029;
			IL_0029:
			string nXOT7xAxQCZ = (string)obj2;
			if (!scbfEkQEXA.Any())
			{
				return;
			}
			List<oIX84OT1d7bD5yVwyVVK> itemsSource = (from v in scbfEkQEXA
				where v.Definition?.Name != null && v.Definition.Name.ToLower().Contains(nXOT7xAxQCZ)
				orderby (!v.IsInstance) ? 1 : 0
				select v).ThenBy((oIX84OT1d7bD5yVwyVVK v) =>
			{
				Definition definition = v.Definition;
				object obj3;
				if (definition == null)
				{
					obj3 = null;
				}
				else
				{
					obj3 = definition.Name;
					if (obj3 != null)
					{
						goto IL_001b;
					}
				}
				obj3 = string.Empty;
				goto IL_001b;
				IL_001b:
				return (string)obj3;
			}).ToList();
			((ItemsControl)dg_param_nguon).ItemsSource = itemsSource;
		}
		catch (Exception ex)
		{
			Log("Txt_search_nguon_TextChanged: " + ex.Message);
		}
	}

	private void Q7gffYHLGk(object sender, TextChangedEventArgs e)
	{
		try
		{
			if (sender is System.Windows.Controls.TextBox textBox && G5cfYf3ur0.TryGetValue(textBox, out var value) && textBox.Text == value)
			{
				return;
			}
			System.Windows.Controls.TextBox obj = sender as System.Windows.Controls.TextBox;
			object obj2;
			if (obj != null)
			{
				string text = obj.Text;
				if (text != null)
				{
					obj2 = text.ToLower();
					if (obj2 != null)
					{
						goto IL_0047;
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
			obj2 = string.Empty;
			goto IL_0047;
			IL_0047:
			string ouGT7jhlUI8 = (string)obj2;
			if (!ekjf4k97RY.Any())
			{
				return;
			}
			List<oIX84OT1d7bD5yVwyVVK> itemsSource = (from v in ekjf4k97RY
				where v.Definition?.Name != null && v.Definition.Name.ToLower().Contains(ouGT7jhlUI8)
				orderby (!v.IsInstance) ? 1 : 0
				select v).ThenBy((oIX84OT1d7bD5yVwyVVK v) =>
			{
				Definition definition = v.Definition;
				object obj3;
				if (definition != null)
				{
					obj3 = definition.Name;
					if (obj3 != null)
					{
						goto IL_001d;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = string.Empty;
				goto IL_001d;
				IL_001d:
				return (string)obj3;
			}).ToList();
			((ItemsControl)dg_param_dich).ItemsSource = itemsSource;
		}
		catch (Exception ex)
		{
			Log("Txt_search_dich_TextChanged: " + ex.Message);
		}
	}

	private void NQofID18QC(object sender, RoutedEventArgs e)
	{
		try
		{
			bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)chk_cross_category).IsChecked == true;
			((UIElement)grid_category_dich).Visibility = ((!valueOrDefault) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			if (!valueOrDefault && ((Selector)cb_category_nguon).SelectedItem != null)
			{
				((Selector)cb_category_dich).SelectedItem = ((Selector)cb_category_nguon).SelectedItem;
			}
		}
		catch (Exception ex)
		{
			Log("Chk_cross_category_Click error: " + ex.Message);
		}
	}

	private void HbqfyBbbxx(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			((ItemsControl)dg_param_nguon).ItemsSource = null;
			scbfEkQEXA.Clear();
			pVBfoaxUWy = null;
			z7bfkXRdeM = null;
			if (G5cfYf3ur0.TryGetValue((FrameworkElement)txt_search_nguon, out var value))
			{
				((System.Windows.Controls.TextBox)txt_search_nguon).Text = value;
				((System.Windows.Controls.Control)txt_search_nguon).Foreground = Brushes.Gray;
			}
			Category iOqT7cYlqTC = ((Selector)cb_category_nguon).SelectedItem as Category;
			if (iOqT7cYlqTC == null)
			{
				return;
			}
			Log("Loading parameters for source category: " + iOqT7cYlqTC.Name);
			if (((System.Windows.Controls.Primitives.ToggleButton)chk_cross_category).IsChecked != true)
			{
				Category category = t1KfKevbmm.FirstOrDefault((Category c) => c.Id == iOqT7cYlqTC.Id);
				if (category != null && ((Selector)cb_category_dich).SelectedItem != category)
				{
					((Selector)cb_category_dich).SelectedItem = category;
				}
			}
			Dictionary<string, oIX84OT1d7bD5yVwyVVK> dictionary = new Dictionary<string, oIX84OT1d7bD5yVwyVVK>(StringComparer.OrdinalIgnoreCase);
			Element element = new FilteredElementCollector(BqUfahQyoG).OfCategoryId(iOqT7cYlqTC.Id).WhereElementIsNotElementType().FirstElement();
			if (element != null)
			{
				pVBfoaxUWy = element;
				foreach (Parameter parameter3 in element.Parameters)
				{
					try
					{
						if (parameter3 != null && parameter3.Definition != null)
						{
							string name = parameter3.Definition.Name;
							if (!dictionary.ContainsKey(name))
							{
								dictionary[name] = new oIX84OT1d7bD5yVwyVVK(parameter3, BqUfahQyoG, bool_1: true, iOqT7cYlqTC);
							}
						}
					}
					catch
					{
					}
				}
				ElementId typeId = element.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId && BqUfahQyoG.GetElement(typeId) is ElementType elementType)
				{
					z7bfkXRdeM = elementType;
					foreach (Parameter parameter4 in elementType.Parameters)
					{
						try
						{
							if (parameter4 != null && parameter4.Definition != null)
							{
								string name2 = parameter4.Definition.Name;
								if (!dictionary.ContainsKey(name2))
								{
									dictionary[name2] = new oIX84OT1d7bD5yVwyVVK(parameter4, BqUfahQyoG, bool_1: false, iOqT7cYlqTC);
								}
							}
						}
						catch
						{
						}
					}
				}
				scbfEkQEXA = dictionary.Values.OrderBy((oIX84OT1d7bD5yVwyVVK v) => (!v.IsInstance) ? 1 : 0).ThenBy((oIX84OT1d7bD5yVwyVVK v) =>
				{
					Definition definition = v.Definition;
					object obj3;
					if (definition == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = definition.Name;
						if (obj3 != null)
						{
							goto IL_001b;
						}
					}
					obj3 = string.Empty;
					goto IL_001b;
					IL_001b:
					return (string)obj3;
				}).ToList();
				((ItemsControl)dg_param_nguon).ItemsSource = scbfEkQEXA;
				Log($"Loaded {scbfEkQEXA.Count} source parameters ({Enumerable.Count(dictionary.Values, (oIX84OT1d7bD5yVwyVVK v) => v.IsInstance)} Instance, {Enumerable.Count(dictionary.Values, (oIX84OT1d7bD5yVwyVVK v) => !v.IsInstance)} Type)");
			}
			else
			{
				Log("No instance sample found for source category");
			}
		}
		catch (Exception ex)
		{
			Log("Cb_category_nguon_SelectionChanged error: " + ex.Message);
		}
	}

	private void TNCfSo9lvZ(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			((ItemsControl)dg_param_dich).ItemsSource = null;
			ekjf4k97RY.Clear();
			DFPfAO9fi9 = null;
			qivfFDqRYa = null;
			if (G5cfYf3ur0.TryGetValue((FrameworkElement)txt_search_dich, out var value))
			{
				((System.Windows.Controls.TextBox)txt_search_dich).Text = value;
				((System.Windows.Controls.Control)txt_search_dich).Foreground = Brushes.Gray;
			}
			if (!(((Selector)cb_category_dich).SelectedItem is Category category))
			{
				return;
			}
			Log("Loading parameters for destination category: " + category.Name);
			Dictionary<string, oIX84OT1d7bD5yVwyVVK> dictionary = new Dictionary<string, oIX84OT1d7bD5yVwyVVK>(StringComparer.OrdinalIgnoreCase);
			Element element = new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsNotElementType().FirstElement();
			if (element != null)
			{
				DFPfAO9fi9 = element;
				foreach (Parameter parameter3 in element.Parameters)
				{
					try
					{
						if (parameter3 != null && parameter3.Definition != null)
						{
							string name = parameter3.Definition.Name;
							if (!dictionary.ContainsKey(name))
							{
								dictionary[name] = new oIX84OT1d7bD5yVwyVVK(parameter3, BqUfahQyoG, bool_1: true, category);
							}
						}
					}
					catch
					{
					}
				}
				ElementId typeId = element.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId && BqUfahQyoG.GetElement(typeId) is ElementType elementType)
				{
					qivfFDqRYa = elementType;
					foreach (Parameter parameter4 in elementType.Parameters)
					{
						try
						{
							if (parameter4 != null && parameter4.Definition != null)
							{
								string name2 = parameter4.Definition.Name;
								if (!dictionary.ContainsKey(name2))
								{
									dictionary[name2] = new oIX84OT1d7bD5yVwyVVK(parameter4, BqUfahQyoG, bool_1: false, category);
								}
							}
						}
						catch
						{
						}
					}
				}
				ekjf4k97RY = dictionary.Values.OrderBy((oIX84OT1d7bD5yVwyVVK v) => (!v.IsInstance) ? 1 : 0).ThenBy((oIX84OT1d7bD5yVwyVVK v) =>
				{
					Definition definition = v.Definition;
					object obj3;
					if (definition == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = definition.Name;
						if (obj3 != null)
						{
							goto IL_001b;
						}
					}
					obj3 = string.Empty;
					goto IL_001b;
					IL_001b:
					return (string)obj3;
				}).ToList();
				((ItemsControl)dg_param_dich).ItemsSource = ekjf4k97RY;
				Log($"Loaded {ekjf4k97RY.Count} destination parameters ({Enumerable.Count(dictionary.Values, (oIX84OT1d7bD5yVwyVVK v) => v.IsInstance)} Instance, {Enumerable.Count(dictionary.Values, (oIX84OT1d7bD5yVwyVVK v) => !v.IsInstance)} Type)");
			}
			else
			{
				Log("No instance sample found for destination category");
			}
		}
		catch (Exception ex)
		{
			Log("Cb_category_dich_SelectionChanged error: " + ex.Message);
		}
	}

	private void OeefW9Gfwx(object sender, SelectionChangedEventArgs e)
	{
		try
		{
			if (((Selector)tc_main).SelectedItem == ti_preview)
			{
				TVpf8Td8QR();
			}
		}
		catch (Exception ex)
		{
			Log("Tc_main_SelectionChanged error: " + ex.Message);
		}
	}

	private void TVpf8Td8QR()
	{
		try
		{
			Log("UpdatePreviewTable start");
			((ItemsControl)dg_preview).ItemsSource = null;
			txt_preview_status.Text = "Dang tinh toan xem truoc...";
			Category category = ((Selector)cb_category_nguon).SelectedItem as Category;
			Category category2 = ((Selector)cb_category_dich).SelectedItem as Category;
			oIX84OT1d7bD5yVwyVVK oIX84OT1d7bD5yVwyVVK2 = ((Selector)dg_param_nguon).SelectedItem as oIX84OT1d7bD5yVwyVVK;
			oIX84OT1d7bD5yVwyVVK oIX84OT1d7bD5yVwyVVK3 = ((Selector)dg_param_dich).SelectedItem as oIX84OT1d7bD5yVwyVVK;
			if (category == null || category2 == null || oIX84OT1d7bD5yVwyVVK2 == null || oIX84OT1d7bD5yVwyVVK3 == null)
			{
				txt_preview_status.Text = "Vui long chon day du Category va Parameter o tab Thiet lap.";
				return;
			}
			string text = oIX84OT1d7bD5yVwyVVK2.Definition?.Name;
			string text2 = oIX84OT1d7bD5yVwyVVK3.Definition?.Name;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				List<aFm5byT7LPIQIW0npWaM> list = new List<aFm5byT7LPIQIW0npWaM>();
				if (!(category.Id == category2.Id) || oIX84OT1d7bD5yVwyVVK2.IsInstance != oIX84OT1d7bD5yVwyVVK3.IsInstance)
				{
					Parameter parameter = null;
					if (!oIX84OT1d7bD5yVwyVVK2.IsInstance)
					{
						if (z7bfkXRdeM != null)
						{
							parameter = z7bfkXRdeM.LookupParameter(text);
						}
					}
					else if (pVBfoaxUWy != null)
					{
						parameter = pVBfoaxUWy.LookupParameter(text);
					}
					string text3 = ((parameter == null || !parameter.HasValue) ? "<Trong>" : (amhfuHOy7P(parameter) ?? "<Trong>"));
					if (oIX84OT1d7bD5yVwyVVK3.IsInstance)
					{
						foreach (Element item in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category2.Id).WhereElementIsNotElementType().Take(50)
							.Cast<Element>()
							.ToList())
						{
							Parameter parameter2 = item.LookupParameter(text2);
							string destOldValue = ((parameter2 != null && parameter2.HasValue) ? (amhfuHOy7P(parameter2) ?? "<Trong>") : "<Trong>");
							list.Add(new aFm5byT7LPIQIW0npWaM
							{
								ElementIdDisplay = item.Id.ToString(),
								ElementNameDisplay = item.Name,
								SourceValue = text3 + " (Gia tri mau)",
								DestOldValue = destOldValue,
								DestNewValue = text3
							});
						}
					}
					else
					{
						foreach (Element item2 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category2.Id).WhereElementIsElementType().Take(50)
							.Cast<Element>()
							.ToList())
						{
							Parameter parameter3 = item2.LookupParameter(text2);
							string destOldValue2 = ((parameter3 != null && parameter3.HasValue) ? (amhfuHOy7P(parameter3) ?? "<Trong>") : "<Trong>");
							list.Add(new aFm5byT7LPIQIW0npWaM
							{
								ElementIdDisplay = item2.Id.ToString(),
								ElementNameDisplay = item2.Name,
								SourceValue = text3 + " (Gia tri mau)",
								DestOldValue = destOldValue2,
								DestNewValue = text3
							});
						}
					}
					txt_preview_status.Text = $"Xem truoc gia tri mau chung ({list.Count} doi tuong dich thuoc {category2.Name})";
				}
				else
				{
					if (!oIX84OT1d7bD5yVwyVVK2.IsInstance)
					{
						foreach (Element item3 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsElementType().Take(50)
							.Cast<Element>()
							.ToList())
						{
							Parameter parameter4 = item3.LookupParameter(text);
							Parameter parameter5 = item3.LookupParameter(text2);
							string text4 = ((parameter4 == null || !parameter4.HasValue) ? "<Trong>" : (amhfuHOy7P(parameter4) ?? "<Trong>"));
							string destOldValue3 = ((parameter5 != null && parameter5.HasValue) ? (amhfuHOy7P(parameter5) ?? "<Trong>") : "<Trong>");
							list.Add(new aFm5byT7LPIQIW0npWaM
							{
								ElementIdDisplay = item3.Id.ToString(),
								ElementNameDisplay = item3.Name,
								SourceValue = text4,
								DestOldValue = destOldValue3,
								DestNewValue = text4
							});
						}
					}
					else
					{
						foreach (Element item4 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsNotElementType().Take(50)
							.Cast<Element>()
							.ToList())
						{
							Parameter parameter6 = item4.LookupParameter(text);
							Parameter parameter7 = item4.LookupParameter(text2);
							string text5 = ((parameter6 != null && parameter6.HasValue) ? (amhfuHOy7P(parameter6) ?? "<Trong>") : "<Trong>");
							string destOldValue4 = ((parameter7 == null || !parameter7.HasValue) ? "<Trong>" : (amhfuHOy7P(parameter7) ?? "<Trong>"));
							list.Add(new aFm5byT7LPIQIW0npWaM
							{
								ElementIdDisplay = item4.Id.ToString(),
								ElementNameDisplay = item4.Name,
								SourceValue = text5,
								DestOldValue = destOldValue4,
								DestNewValue = text5
							});
						}
					}
					txt_preview_status.Text = $"Xem truoc 1-1 ({list.Count} doi tuong mau cua Category {category.Name})";
				}
				((ItemsControl)dg_preview).ItemsSource = list;
			}
			else
			{
				txt_preview_status.Text = "Ten parameter khong hop le.";
			}
		}
		catch (Exception ex)
		{
			Log("UpdatePreviewTable error: " + ex.Message);
			txt_preview_status.Text = "Loi khi tai bang xem truoc: " + ex.Message;
		}
	}

	private void rucf5eEVnl(object sender, RoutedEventArgs e)
	{
		try
		{
			Log("Btn_thuc_hien_Click start");
			Category category = ((Selector)cb_category_nguon).SelectedItem as Category;
			Category category2 = ((Selector)cb_category_dich).SelectedItem as Category;
			oIX84OT1d7bD5yVwyVVK oIX84OT1d7bD5yVwyVVK2 = ((Selector)dg_param_nguon).SelectedItem as oIX84OT1d7bD5yVwyVVK;
			oIX84OT1d7bD5yVwyVVK oIX84OT1d7bD5yVwyVVK3 = ((Selector)dg_param_dich).SelectedItem as oIX84OT1d7bD5yVwyVVK;
			if (category == null)
			{
				MessageBox.Show(Strings.Common_Msg_SelectSourceCategory);
			}
			else if (category2 != null)
			{
				if (pVBfoaxUWy != null || z7bfkXRdeM != null)
				{
					if (oIX84OT1d7bD5yVwyVVK2 != null)
					{
						if (oIX84OT1d7bD5yVwyVVK3 == null)
						{
							MessageBox.Show(Strings.Common_Msg_SelectDestParam);
							return;
						}
						string text = oIX84OT1d7bD5yVwyVVK2.Definition?.Name;
						string text2 = oIX84OT1d7bD5yVwyVVK3.Definition?.Name;
						if (string.Equals(text, text2, StringComparison.Ordinal))
						{
							MessageBox.Show(Strings.Common_Msg_ParamSrcDestMustDiff);
							return;
						}
						if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
						{
							MessageBox.Show(Strings.Common_Msg_InvalidParamName);
							return;
						}
						Log($"Executing copy from '{text}' to '{text2}'");
						int num = 0;
						using (Transaction transaction = new Transaction(BqUfahQyoG, $"Copy Parameter ({category.Name} -> {category2.Name})"))
						{
							transaction.Start();
							try
							{
								if (!(category.Id == category2.Id) || oIX84OT1d7bD5yVwyVVK2.IsInstance != oIX84OT1d7bD5yVwyVVK3.IsInstance)
								{
									Log("Executing general sample copy logic for entire project");
									Parameter parameter = null;
									if (!oIX84OT1d7bD5yVwyVVK2.IsInstance)
									{
										if (z7bfkXRdeM == null)
										{
											transaction.RollBack();
											MessageBox.Show(Strings.Common_Msg_NoSourceType);
											return;
										}
										parameter = z7bfkXRdeM.LookupParameter(text);
									}
									else
									{
										if (pVBfoaxUWy == null)
										{
											transaction.RollBack();
											MessageBox.Show(Strings.Common_Msg_NoSourceInstance);
											return;
										}
										parameter = pVBfoaxUWy.LookupParameter(text);
									}
									if (parameter == null || !parameter.HasValue)
									{
										transaction.RollBack();
										MessageBox.Show(Strings.Common_Msg_SourceParamNotExist);
										return;
									}
									string text3 = amhfuHOy7P(parameter);
									if (string.IsNullOrEmpty(text3))
									{
										transaction.RollBack();
										MessageBox.Show(Strings.Common_Msg_SourceValueEmpty);
										return;
									}
									Log("Source display value: '" + text3 + "'");
									if (!oIX84OT1d7bD5yVwyVVK3.IsInstance)
									{
										foreach (Element item in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category2.Id).WhereElementIsElementType().ToElements())
										{
											Parameter parameter2 = item.LookupParameter(text2);
											if (parameter2 != null && !parameter2.IsReadOnly && l3Uf70HAsy(parameter2, parameter, text3))
											{
												num++;
											}
										}
									}
									else
									{
										foreach (Element item2 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category2.Id).WhereElementIsNotElementType().ToElements())
										{
											Parameter parameter3 = item2.LookupParameter(text2);
											if (parameter3 != null && !parameter3.IsReadOnly && l3Uf70HAsy(parameter3, parameter, text3))
											{
												num++;
											}
										}
									}
								}
								else
								{
									Log("Executing 1-to-1 matching copy logic for entire project");
									if (oIX84OT1d7bD5yVwyVVK2.IsInstance)
									{
										foreach (Element item3 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsNotElementType().ToElements())
										{
											Parameter parameter4 = item3.LookupParameter(text);
											Parameter parameter5 = item3.LookupParameter(text2);
											if (parameter4 != null && parameter4.HasValue && parameter5 != null && !parameter5.IsReadOnly)
											{
												string text4 = amhfuHOy7P(parameter4);
												if (text4 != null && l3Uf70HAsy(parameter5, parameter4, text4))
												{
													num++;
												}
											}
										}
									}
									else
									{
										foreach (Element item4 in new FilteredElementCollector(BqUfahQyoG).OfCategoryId(category.Id).WhereElementIsElementType().ToElements())
										{
											Parameter parameter6 = item4.LookupParameter(text);
											Parameter parameter7 = item4.LookupParameter(text2);
											if (parameter6 != null && parameter6.HasValue && parameter7 != null && !parameter7.IsReadOnly)
											{
												string text5 = amhfuHOy7P(parameter6);
												if (text5 != null && l3Uf70HAsy(parameter7, parameter6, text5))
												{
													num++;
												}
											}
										}
									}
								}
							}
							catch (Exception ex)
							{
								Log("Transaction error: " + ex.Message);
								transaction.RollBack();
								MessageBox.Show(Strings.Common_Msg_ErrorCopyRollback);
								return;
							}
							transaction.Commit();
						}
						Log($"Copied {num} items");
						MessageBox.Show($"Đã copy thành công giá trị từ '{text}' (Category: {category.Name}) sang '{text2}' (Category: {category2.Name}) cho {num} đối tượng/kiểu.");
						Close();
					}
					else
					{
						MessageBox.Show(Strings.Common_Msg_SelectSourceParam);
					}
				}
				else
				{
					MessageBox.Show(Strings.Common_Msg_NoSampleElement);
				}
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_SelectDestCategory);
			}
		}
		catch (Exception ex2)
		{
			Log("Btn_thuc_hien_Click error: " + ex2.Message);
			MessageBox.Show(Strings.Common_Msg_ErrorGeneral);
		}
	}

	private static string? amhfuHOy7P(Parameter? parameter_0)
	{
		if (parameter_0 == null || !parameter_0.HasValue)
		{
			return null;
		}
		try
		{
			string text = parameter_0.AsValueString();
			if (string.IsNullOrEmpty(text))
			{
				if (parameter_0.StorageType != StorageType.Double)
				{
					return parameter_0.AsString();
				}
				return parameter_0.AsDouble().ToString();
			}
			return text;
		}
		catch
		{
			return null;
		}
	}

	private static double? g2Af1RRsXg(Parameter parameter_0, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			try
			{
				string text = string_1.Trim().ToLowerInvariant();
				Match match = Regex.Match(text, "([+-]?\\d*\\.?\\d+)");
				if (!match.Success)
				{
					return null;
				}
				if (!double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					return null;
				}
				ForgeTypeId forgeTypeId = parameter_0.Definition?.GetDataType();
				if (forgeTypeId == null)
				{
					return result;
				}
				bool flag = text.Contains("ft") || text.Contains("feet") || text.Contains("'");
				bool flag2 = text.Contains("mm") || text.Contains("millimeter");
				bool flag3 = text.Contains("m") && !text.Contains("mm");
				bool flag4 = text.Contains("cm");
				if (!(forgeTypeId == SpecTypeId.Length))
				{
					return result;
				}
				if (flag2)
				{
					return result / 304.8;
				}
				if (flag3)
				{
					return result * 3.28084;
				}
				if (flag4)
				{
					return result / 30.48;
				}
				if (!flag)
				{
					return parameter_0.AsDouble();
				}
				return result;
			}
			catch
			{
				try
				{
					if (parameter_0.StorageType == StorageType.Double)
					{
						return parameter_0.AsDouble();
					}
				}
				catch
				{
				}
				return null;
			}
		}
		return null;
	}

	private static bool l3Uf70HAsy(Parameter parameter_0, Parameter parameter_1, string string_1)
	{
		if (parameter_0 == null || parameter_1 == null || string.IsNullOrEmpty(string_1))
		{
			return false;
		}
		try
		{
			if (parameter_0.StorageType != StorageType.String)
			{
				if (parameter_0.StorageType != StorageType.Integer)
				{
					if (parameter_0.StorageType != StorageType.Double)
					{
						_ = parameter_0.StorageType;
						return false;
					}
					double? num = g2Af1RRsXg(parameter_1, string_1);
					if (num.HasValue)
					{
						return parameter_0.Set(num.Value);
					}
					if (!double.TryParse(string_1, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						return false;
					}
					return parameter_0.Set(result);
				}
				if (int.TryParse(string_1, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
				{
					return parameter_0.Set(result2);
				}
				return false;
			}
			return parameter_0.Set(string_1);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void ddRfOvcMrg(object sender, RoutedEventArgs e)
	{
		Close();
	}


	static CopyParameterWindow()
	{
		lvffpyq9Dd = new BuiltInCategory[11]
		{
			BuiltInCategory.OST_Walls,
			BuiltInCategory.OST_Floors,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_Doors,
			BuiltInCategory.OST_Windows,
			BuiltInCategory.OST_GenericModel,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Roofs,
			BuiltInCategory.OST_Stairs,
			BuiltInCategory.OST_Railings
		};
	}

	internal static bool dJ4Trmh1OmRxpo5ydBUJ()
	{
		return GUhyP6h17VZL8VrF6uBn == null;
	}
}
