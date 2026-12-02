using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.View.ViewCopy;

using View = Autodesk.Revit.DB.View;

public partial class ViewCopyWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication DJToSJ0Imr;

	private readonly Document e0aoWg4ERh;

	private readonly object JSLo8X5luo = Brushes.Gray;

	private readonly object zOlo5mvYaO = Brushes.Black;

	private readonly string d9Mou4enJc;

	private readonly Action n2ao1w5waP;

	private readonly List<ViewCopyViewGroup> DNwo78DoMF = new List<ViewCopyViewGroup>();

	private ObservableCollection<ViewCopyViewGroup> OiJoO1sWuw = new ObservableCollection<ViewCopyViewGroup>();

	private bool UwMoqqUorT;

	private static readonly MethodInfo? a8rogaRLJL;

	private static readonly MethodInfo? KWeoarWhuv;

	private static readonly MethodInfo? sApoKJGErs;

	private static readonly MethodInfo? jtyoEqtblH;

	private bool dT3o4u8EhH;

	private static object lPOiahhq5GqBh4GFyXC2;

	public ViewCopyWindow(UIApplication uiapplication_1)
	{
		DJToSJ0Imr = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		UIDocument activeUIDocument = DJToSJ0Imr.ActiveUIDocument;
		object obj;
		if (activeUIDocument == null)
		{
			obj = null;
		}
		else
		{
			obj = activeUIDocument.Document;
			if (obj != null)
			{
				e0aoWg4ERh = (Document)obj;
				InitializeComponent();
				d9Mou4enJc = Path.Combine(Path.GetTempPath(), "HtStructural_ViewCopy_log.txt");
				n2ao1w5waP = FQfowN5pnN;
				PPJoDICwvj();
				twnobKC8EG();
				FQfowN5pnN();
				return;
			}
		}
		throw new InvalidOperationException("No active document.");
	}

	private void PPJoDICwvj()
	{
		try
		{
			Dictionary<string, ViewCopyViewGroup> dictionary = new Dictionary<string, ViewCopyViewGroup>(StringComparer.OrdinalIgnoreCase);
			foreach (View item2 in new FilteredElementCollector(e0aoWg4ERh).OfClass(typeof(View)).Cast<View>())
			{
				if (item2 != null && !item2.IsTemplate && item2.ViewType != ViewType.DrawingSheet)
				{
					string text = item2.ViewType.ToString();
					if (!dictionary.TryGetValue(text, out var value))
					{
						value = new ViewCopyViewGroup(text);
						dictionary.Add(text, value);
					}
					ViewCopyViewItem item = new ViewCopyViewItem(item2, n2ao1w5waP);
					value.Children.Add(item);
				}
			}
			foreach (ViewCopyViewGroup value3 in dictionary.Values)
			{
				List<ViewCopyViewItem> list = value3.Children.OrderBy((ViewCopyViewItem c) => c.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
				value3.Children.Clear();
				foreach (ViewCopyViewItem item3 in list)
				{
					value3.Children.Add(item3);
				}
			}
			DNwo78DoMF.Clear();
			DNwo78DoMF.AddRange(dictionary.Values.OrderBy((ViewCopyViewGroup c) => c.Name, StringComparer.CurrentCultureIgnoreCase));
			OiJoO1sWuw = new ObservableCollection<ViewCopyViewGroup>(DNwo78DoMF);
			((ItemsControl)view_tree).ItemsSource = OiJoO1sWuw;
			((ContentControl)instruction_label).Content = ((OiJoO1sWuw.Count == 0) ? "Không tìm thấy View nào hợp lệ để sao chép." : string.Empty);
			((UIElement)rb_duplicate).IsEnabled = false;
			((UIElement)rb_with_detailing).IsEnabled = false;
			((UIElement)rb_as_dependent).IsEnabled = false;
		}
		catch (Exception value2)
		{
			tk5o0KEkMv($"InitializeViewData failed: {value2}");
			TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể tải danh sách View.");
			Close();
		}
	}

	private void twnobKC8EG()
	{
		UwMoqqUorT = true;
		((System.Windows.Controls.TextBox)search_textbox).Text = "Tìm kiếm...";
		((System.Windows.Controls.Control)search_textbox).Foreground = (Brush)JSLo8X5luo;
		UwMoqqUorT = false;
	}

	private void qLbovS1Dnm(object sender, RoutedEventArgs e)
	{
		if (((System.Windows.Controls.TextBox)search_textbox).Text == "Tìm kiếm...")
		{
			UwMoqqUorT = true;
			((System.Windows.Controls.TextBox)search_textbox).Text = string.Empty;
			((System.Windows.Controls.Control)search_textbox).Foreground = (Brush)zOlo5mvYaO;
			UwMoqqUorT = false;
		}
	}

	private void LqQoB0jsdU(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)search_textbox).Text))
		{
			UwMoqqUorT = true;
			((System.Windows.Controls.TextBox)search_textbox).Text = "Tìm kiếm...";
			((System.Windows.Controls.Control)search_textbox).Foreground = (Brush)JSLo8X5luo;
			UwMoqqUorT = false;
			ip2ohZRAST(string.Empty);
		}
	}

	private void GPRoGnyQSC(object sender, TextChangedEventArgs e)
	{
		if (IsLoaded && !UwMoqqUorT)
		{
			string text = ((System.Windows.Controls.TextBox)search_textbox).Text ?? string.Empty;
			if (!(text == "Tìm kiếm..."))
			{
				ip2ohZRAST(text);
			}
		}
	}

	private void ip2ohZRAST(string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			string_1 = string_1.Trim();
			ObservableCollection<ViewCopyViewGroup> observableCollection = new ObservableCollection<ViewCopyViewGroup>();
			foreach (ViewCopyViewGroup item in DNwo78DoMF)
			{
				List<ViewCopyViewItem> list = item.Children.Where((ViewCopyViewItem child) => !string.IsNullOrEmpty(child.Name) && child.Name.IndexOf(string_1, StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
				if (list.Count <= 0)
				{
					continue;
				}
				ViewCopyViewGroup viewCopyViewGroup = new ViewCopyViewGroup(item.Name);
				foreach (ViewCopyViewItem item2 in list)
				{
					viewCopyViewGroup.Children.Add(item2);
				}
				observableCollection.Add(viewCopyViewGroup);
			}
			((ItemsControl)view_tree).ItemsSource = observableCollection;
			((ContentControl)instruction_label).Content = ((observableCollection.Count == 0) ? "Không tìm thấy View phù hợp với từ khóa." : string.Empty);
		}
		else
		{
			((ItemsControl)view_tree).ItemsSource = OiJoO1sWuw;
			((ContentControl)instruction_label).Content = ((OiJoO1sWuw.Count != 0) ? string.Empty : "Không tìm thấy View nào hợp lệ để sao chép.");
		}
	}

	private void FQfowN5pnN()
	{
		List<View> list = nZ5oQqohGF();
		if (list.Count == 0)
		{
			((UIElement)rb_duplicate).IsEnabled = false;
			((UIElement)rb_with_detailing).IsEnabled = false;
			((UIElement)rb_as_dependent).IsEnabled = false;
		}
		else if (!list.Any((View v) => v.ViewType == ViewType.Schedule || v.ViewType == ViewType.Legend))
		{
			bool flag = list.All((View view_0) => CanBeDuplicated(view_0, ViewDuplicateOption.Duplicate));
			bool flag2 = list.All((View view_0) => CanBeDuplicated(view_0, ViewDuplicateOption.WithDetailing));
			bool flag3 = list.All((View view_0) => CanBeDuplicated(view_0, ViewDuplicateOption.AsDependent));
			((UIElement)rb_duplicate).IsEnabled = flag;
			((UIElement)rb_with_detailing).IsEnabled = flag2;
			((UIElement)rb_as_dependent).IsEnabled = flag3;
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked == true && !flag)
			{
				((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked = false;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_with_detailing).IsChecked == true && !flag2)
			{
				((System.Windows.Controls.Primitives.ToggleButton)rb_with_detailing).IsChecked = false;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_as_dependent).IsChecked == true && !flag3)
			{
				((System.Windows.Controls.Primitives.ToggleButton)rb_as_dependent).IsChecked = false;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked != true && ((System.Windows.Controls.Primitives.ToggleButton)rb_with_detailing).IsChecked != true && ((System.Windows.Controls.Primitives.ToggleButton)rb_as_dependent).IsChecked != true)
			{
				if (flag)
				{
					((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked = true;
				}
				else if (flag2)
				{
					((System.Windows.Controls.Primitives.ToggleButton)rb_with_detailing).IsChecked = true;
				}
				else if (flag3)
				{
					((System.Windows.Controls.Primitives.ToggleButton)rb_as_dependent).IsChecked = true;
				}
			}
		}
		else
		{
			bool flag4 = list.All((View view_0) => CanBeDuplicated(view_0, ViewDuplicateOption.Duplicate));
			((UIElement)rb_duplicate).IsEnabled = flag4;
			((UIElement)rb_with_detailing).IsEnabled = false;
			((UIElement)rb_as_dependent).IsEnabled = false;
			if (!flag4)
			{
				((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked = false;
			}
			else
			{
				((System.Windows.Controls.Primitives.ToggleButton)rb_duplicate).IsChecked = true;
			}
		}
	}

	private List<View> nZ5oQqohGF()
	{
		return (from child in DNwo78DoMF.SelectMany((ViewCopyViewGroup category) => category.Children)
			where child.IsSelected
			select child.View).ToList();
	}

	private bool CanBeDuplicated(View view, ViewDuplicateOption option)
	{
		if (view != null)
		{
			try
			{
				if (a8rogaRLJL != null && a8rogaRLJL.Invoke(view, new object[1] { option }) is bool result)
				{
					return result;
				}
				if (KWeoarWhuv != null && KWeoarWhuv.Invoke(null, new object[3] { e0aoWg4ERh, view.Id, option }) is bool result2)
				{
					return result2;
				}
				if (sApoKJGErs != null && sApoKJGErs.Invoke(null, new object[3] { e0aoWg4ERh, view.Id, option }) is bool result3)
				{
					return result3;
				}
				if (jtyoEqtblH != null)
				{
					object obj = jtyoEqtblH.Invoke(null, new object[2] { e0aoWg4ERh, view.Id });
					if (obj is bool && !(bool)obj)
					{
						return false;
					}
				}
			}
			catch
			{
			}
			return option switch
			{
				ViewDuplicateOption.WithDetailing => view.ViewType != ViewType.Schedule && view.ViewType != ViewType.Legend, 
				ViewDuplicateOption.AsDependent => view.ViewType == ViewType.FloorPlan || view.ViewType == ViewType.CeilingPlan || view.ViewType == ViewType.EngineeringPlan || view.ViewType == ViewType.AreaPlan || view.ViewType == ViewType.Section || view.ViewType == ViewType.Elevation || view.ViewType == ViewType.Detail, 
				ViewDuplicateOption.Duplicate => true, 
				_ => false, 
			};
		}
		return false;
	}

	private ViewDuplicateOption huvo6jDG83()
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)rb_with_detailing).IsChecked != true)
		{
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_as_dependent).IsChecked == true)
			{
				return ViewDuplicateOption.AsDependent;
			}
			return ViewDuplicateOption.Duplicate;
		}
		return ViewDuplicateOption.WithDetailing;
	}

	private bool uWJorPr5aQ(string string_1)
	{
		return new FilteredElementCollector(e0aoWg4ERh).OfClass(typeof(View)).Cast<View>().All((View v) => !string.Equals(v.Name, string_1, StringComparison.CurrentCultureIgnoreCase));
	}

	private void loAoX0FPHZ(object sender, RoutedEventArgs e)
	{
		try
		{
			List<View> list = nZ5oQqohGF();
			if (list.Count != 0)
			{
				string text = prefix_textbox.Text ?? string.Empty;
				string text2 = suffix_textbox.Text ?? string.Empty;
				ViewDuplicateOption duplicateOption = huvo6jDG83();
				int num = 0;
				Transaction transaction = new Transaction(e0aoWg4ERh, "HtStructural - Copy Views");
				try
				{
					transaction.Start();
					foreach (View item in list)
					{
						string text3 = text + item.Name + text2;
						string text4 = text3;
						int num2 = 1;
						while (!uWJorPr5aQ(text4))
						{
							text4 = string.Format(CultureInfo.CurrentCulture, "{0}_{1}", text3, num2++);
						}
						ElementId elementId = item.Duplicate(duplicateOption);
						if (!(elementId == ElementId.InvalidElementId) && e0aoWg4ERh.GetElement(elementId) is View view)
						{
							view.Name = text4;
							num++;
						}
					}
					transaction.Commit();
				}
				catch
				{
					if (transaction.HasStarted())
					{
						transaction.RollBack();
					}
					throw;
				}
				TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(CultureInfo.CurrentCulture, "Đã sao chép thành công {0} view.", num));
				DialogResult = true;
				Close();
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một View để sao chép.");
			}
		}
		catch (Exception ex)
		{
			tk5o0KEkMv($"CopyButton_Click failed: {ex}");
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void tk5o0KEkMv(string string_1)
	{
		try
		{
			File.AppendAllText(d9Mou4enJc, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}{Environment.NewLine}");
		}
		catch
		{
		}
	}


	static ViewCopyWindow()
	{
		a8rogaRLJL = typeof(View).GetMethod("CanBeDuplicated", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[1] { typeof(ViewDuplicateOption) }, null);
		KWeoarWhuv = typeof(View).GetMethod("CanDuplicateView", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
		{
			typeof(Document),
			typeof(ElementId),
			typeof(ViewDuplicateOption)
		}, null);
		sApoKJGErs = typeof(View).GetMethod("CanViewBeDuplicated", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[3]
		{
			typeof(Document),
			typeof(ElementId),
			typeof(ViewDuplicateOption)
		}, null);
		jtyoEqtblH = typeof(View).GetMethod("CanViewBeDuplicated", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
		{
			typeof(Document),
			typeof(ElementId)
		}, null);
	}

	[CompilerGenerated]
	private bool veLo2bF2ef(View view_0)
	{
		return CanBeDuplicated(view_0, ViewDuplicateOption.Duplicate);
	}

	[CompilerGenerated]
	private bool g1DofjTftq(View view_0)
	{
		return CanBeDuplicated(view_0, ViewDuplicateOption.Duplicate);
	}

	[CompilerGenerated]
	private bool kb0oISLShe(View view_0)
	{
		return CanBeDuplicated(view_0, ViewDuplicateOption.WithDetailing);
	}

	[CompilerGenerated]
	private bool GfnoylxXaN(View view_0)
	{
		return CanBeDuplicated(view_0, ViewDuplicateOption.AsDependent);
	}

	internal static bool Ni9qKUhqu4AFRaE9ntxl()
	{
		return lPOiahhq5GqBh4GFyXC2 == null;
	}
}
