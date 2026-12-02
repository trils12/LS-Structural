using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class BatchInsertViewsWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private readonly UIApplication DsXnVnWpRSb;

	private readonly Document w5qnVsIW9Ei;

	private List<BatchInsertViewItem> sR4nVHxLdIq = new List<BatchInsertViewItem>();

	private ObservableCollection<BatchInsertViewItem> wdsnVULLu5n = new ObservableCollection<BatchInsertViewItem>();

	private List<BatchInsertNamedItem> cuVnVLtndQh = new List<BatchInsertNamedItem>();

	private List<BatchInsertViewportItem> n87nVCCKZEv = new List<BatchInsertViewportItem>();

	private HashSet<string> t4WnVii6diN = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private List<ViewSheet> PIPnVemDx6i = new List<ViewSheet>();

	private Dictionary<ElementId, List<View>> enrnVlQ8qfe = new Dictionary<ElementId, List<View>>();

	private Dictionary<ElementId, List<View>> OdvnVMedRas = new Dictionary<ElementId, List<View>>();

	private List<SheetTreeNode> gbcnV916ORF = new List<SheetTreeNode>();

	private ObservableCollection<SheetTreeNode> LuRnVx2Jv0F = new ObservableCollection<SheetTreeNode>();

	private readonly ExternalEvent z7knVmxBo5N;

	private readonly BatchInsertViewsHandler f6AnVjX8TOl;

	private DispatcherTimer mienVNxBMsN;

	private bool c21nVcyxQ5r;

	internal static object p9hoSvhgITKJ43K2b9Is;

	public BatchInsertViewsWindow(UIApplication uiapplication_1)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		InitializeComponent();
		DsXnVnWpRSb = uiapplication_1;
		w5qnVsIW9Ei = uiapplication_1.ActiveUIDocument.Document;
		f6AnVjX8TOl = new BatchInsertViewsHandler();
		z7knVmxBo5N = ExternalEvent.Create(f6AnVjX8TOl);
		mienVNxBMsN = new DispatcherTimer();
		mienVNxBMsN.Interval = TimeSpan.FromMilliseconds(300.0);
		mienVNxBMsN.Tick += lgdzBZGeug;
		rtJzPiBh7c();
		RrQzRTYp9n();
	}

	protected override void OnClosed(EventArgs e)
	{
		z7knVmxBo5N?.Dispose();
		base.OnClosed(e);
	}

	private void rtJzPiBh7c()
	{
		sR4nVHxLdIq.Clear();
		t4WnVii6diN.Clear();
		cuVnVLtndQh.Clear();
		n87nVCCKZEv.Clear();
		PIPnVemDx6i.Clear();
		enrnVlQ8qfe.Clear();
		PIPnVemDx6i = new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().ToList();
		Dictionary<ElementId, string> dictionary = new Dictionary<ElementId, string>();
		foreach (ViewSheet item4 in PIPnVemDx6i)
		{
			if (!string.IsNullOrEmpty(item4.SheetNumber))
			{
				t4WnVii6diN.Add(item4.SheetNumber);
				dictionary[item4.Id] = item4.SheetNumber;
			}
		}
		List<View> source = (from View v in new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(View))
			where !v.IsTemplate && (v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.Elevation || v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail || v.ViewType == ViewType.Schedule || v.ViewType == ViewType.DraftingView || v.ViewType == ViewType.Legend)
			select v).ToList();
		source = (from v in source
			orderby v.GenLevel?.Elevation ?? double.MinValue, v.Name
			select v).ToList();
		Dictionary<ElementId, string> dictionary2 = new Dictionary<ElementId, string>();
		foreach (Viewport item5 in new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(Viewport)).Cast<Viewport>().ToList())
		{
			ElementId viewId = item5.ViewId;
			ElementId sheetId = item5.SheetId;
			if (!(viewId != ElementId.InvalidElementId) || !(sheetId != ElementId.InvalidElementId) || !dictionary.TryGetValue(sheetId, out var value))
			{
				continue;
			}
			dictionary2[viewId] = value;
			if (w5qnVsIW9Ei.GetElement(viewId) is View item)
			{
				if (!enrnVlQ8qfe.TryGetValue(sheetId, out var value2))
				{
					value2 = new List<View>();
					enrnVlQ8qfe[sheetId] = value2;
				}
				value2.Add(item);
			}
		}
		foreach (ScheduleSheetInstance item6 in new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(ScheduleSheetInstance)).Cast<ScheduleSheetInstance>().ToList())
		{
			ElementId scheduleId = item6.ScheduleId;
			ElementId ownerViewId = item6.OwnerViewId;
			if (!(scheduleId != null) || !(scheduleId != ElementId.InvalidElementId) || !(ownerViewId != ElementId.InvalidElementId) || !dictionary.TryGetValue(ownerViewId, out var value3))
			{
				continue;
			}
			dictionary2[scheduleId] = value3;
			if (w5qnVsIW9Ei.GetElement(scheduleId) is View item2)
			{
				if (!enrnVlQ8qfe.TryGetValue(ownerViewId, out var value4))
				{
					value4 = new List<View>();
					enrnVlQ8qfe[ownerViewId] = value4;
				}
				value4.Add(item2);
			}
		}
		foreach (View item7 in source)
		{
			string placedSheetNumber = "";
			if (dictionary2.TryGetValue(item7.Id, out var value5))
			{
				placedSheetNumber = value5;
			}
			BatchInsertViewItem item3 = new BatchInsertViewItem(item7)
			{
				PlacedSheetNumber = placedSheetNumber
			};
			sR4nVHxLdIq.Add(item3);
		}
		FQkzyxjTeY();
		wdsnVULLu5n = new ObservableCollection<BatchInsertViewItem>();
		((ItemsControl)views_datagrid).ItemsSource = wdsnVULLu5n;
		foreach (FamilySymbol item8 in (from FamilySymbol tb in new FilteredElementCollector(w5qnVsIW9Ei).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType()
			orderby tb.Name
			select tb).ToList())
		{
			string string_ = ((!string.IsNullOrEmpty(item8.FamilyName)) ? (item8.FamilyName + ": " + item8.Name) : item8.Name);
			cuVnVLtndQh.Add(new BatchInsertNamedItem(item8.Id, string_));
		}
	}

	private void RrQzRTYp9n()
	{
		((ItemsControl)titleblock_combobox).ItemsSource = cuVnVLtndQh;
		if (cuVnVLtndQh.Count > 0)
		{
			if (DsXnVnWpRSb.ActiveUIDocument.ActiveView is ViewSheet element_)
			{
				ElementId JsTTATDnh9m = tWezF6XP0e(element_);
				BatchInsertNamedItem batchInsertNamedItem = cuVnVLtndQh.FirstOrDefault((BatchInsertNamedItem item) => item.Id == JsTTATDnh9m);
				if (batchInsertNamedItem != null)
				{
					((Selector)titleblock_combobox).SelectedItem = batchInsertNamedItem;
				}
				else
				{
					((Selector)titleblock_combobox).SelectedIndex = 0;
				}
			}
			else
			{
				((Selector)titleblock_combobox).SelectedIndex = 0;
			}
		}
		((ItemsControl)viewport_align_combobox).Items.Add("Cân giữa Khung tên");
		((ItemsControl)viewport_align_combobox).Items.Add("Gốc tọa độ Sheet (XYZ.Zero)");
		((ItemsControl)viewport_align_combobox).Items.Add("Đồng bộ với Viewport tham chiếu");
		((Selector)viewport_align_combobox).SelectedIndex = 0;
		((ItemsControl)viewtype_combobox).Items.Add("Mặt bằng (Mặc định)");
		((ItemsControl)viewtype_combobox).Items.Add("Mặt đứng");
		((ItemsControl)viewtype_combobox).Items.Add("Mặt cắt & Chi tiết");
		((ItemsControl)viewtype_combobox).Items.Add("Bảng thống kê");
		((ItemsControl)viewtype_combobox).Items.Add("Drafting View & Legend");
		((ItemsControl)viewtype_combobox).Items.Add("Tất cả view");
		((Selector)viewtype_combobox).SelectedIndex = 0;
		D69zfo8nK0();
	}

	private static string NormalizeString(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return "";
		}
		return new string(Wg6zJKnVu3(input.ToLowerInvariant()).Where(char.IsLetterOrDigit).ToArray());
	}

	private static string Wg6zJKnVu3(string string_0)
	{
		string[] array = new string[67]
		{
			"á", "à", "ả", "ã", "ạ", "â", "ấ", "ầ", "ẩ", "ẫ",
			"ậ", "ă", "ắ", "ằ", "ẳ", "ẵ", "ặ", "đ", "é", "è",
			"ẻ", "ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ", "í",
			"ì", "ỉ", "ĩ", "ị", "ó", "ò", "ỏ", "õ", "ọ", "ô",
			"ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ",
			"ợ", "ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử",
			"ữ", "ự", "ý", "ỳ", "ỷ", "ỹ", "ỵ"
		};
		string[] array2 = new string[67]
		{
			"a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
			"a", "a", "a", "a", "a", "a", "a", "d", "e", "e",
			"e", "e", "e", "e", "e", "e", "e", "e", "e", "i",
			"i", "i", "i", "i", "ó", "ò", "ỏ", "õ", "ọ", "ô",
			"ố", "ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ",
			"ợ", "u", "u", "u", "u", "u", "u", "u", "u", "u",
			"u", "u", "y", "y", "y", "y", "y"
		};
		for (int i = 0; i < array.Length; i++)
		{
			string_0 = string_0.Replace(array[i], array2[i]);
			string_0 = string_0.Replace(array[i].ToUpper(), array2[i].ToUpper());
		}
		return string_0;
	}

	private static string JVjzDbul3I(object object_2, object object_3, object object_4)
	{
		string text = ((string)object_2 + "|" + (string)object_3 + "|" + (string)object_4).ToLowerInvariant();
		if (text.Contains("mai") || text.Contains("roof") || text.Contains("top"))
		{
			return "mai";
		}
		if (text.Contains("mong") || text.Contains("foundation") || text.Contains("footing") || text.Contains("base"))
		{
			return "mong";
		}
		if (!text.Contains("ham") && !text.Contains("basement"))
		{
			if (text.Contains("lung") || text.Contains("mezzanine"))
			{
				return "lung";
			}
			Match match = Regex.Match(text, "(?:tang|t|l|floor|story)?([0-9]+)");
			if (!match.Success)
			{
				return "";
			}
			return match.Groups[1].Value;
		}
		return "ham";
	}

	private static string aY1zbbJUxk(string string_0)
	{
		string text = JVjzDbul3I(NormalizeString(string_0), "", "");
		switch (text)
		{
		case "mong":
			return "MONG";
		case "mai":
			return "M";
		case "lung":
			return "LUNG";
		default:
			if (string.IsNullOrEmpty(text))
			{
				return string_0;
			}
			return "T" + text;
		case "ham":
			return "HAM";
		}
	}

	private void WACzvRiSRm(object sender, TextChangedEventArgs e)
	{
		if (mienVNxBMsN != null)
		{
			mienVNxBMsN.Stop();
			mienVNxBMsN.Start();
		}
	}

	private void lgdzBZGeug(object sender, EventArgs e)
	{
		mienVNxBMsN.Stop();
		D69zfo8nK0();
		FQkzyxjTeY();
	}

	private void p5OzGq4gfs(object sender, SelectionChangedEventArgs e)
	{
		if (search_textbox != null && viewtype_combobox != null)
		{
			D69zfo8nK0();
		}
	}

	private void WODzh41DGq(object sender, RoutedEventArgs e)
	{
		if (search_textbox != null && views_datagrid != null)
		{
			D69zfo8nK0();
		}
	}

	private void JZ0zwCrw6f(object sender, RoutedEventArgs e)
	{
		if (search_textbox != null && views_datagrid != null)
		{
			D69zfo8nK0();
		}
	}

	private void u2gzQHslfd(object sender, RoutedEventArgs e)
	{
		if (search_textbox != null && sheets_treeview != null)
		{
			FQkzyxjTeY();
		}
	}

	private void Xc8z6JXEZN(object sender, RoutedEventArgs e)
	{
		if (search_textbox != null && sheets_treeview != null)
		{
			FQkzyxjTeY();
		}
	}

	private void A6JzrGZMio(object sender, SelectionChangedEventArgs e)
	{
		if (ref_viewport_label != null && ref_viewport_combobox != null)
		{
			if (((Selector)viewport_align_combobox).SelectedIndex != 2)
			{
				((UIElement)ref_viewport_label).Visibility = System.Windows.Visibility.Collapsed;
				((UIElement)ref_viewport_combobox).Visibility = System.Windows.Visibility.Collapsed;
			}
			else
			{
				((UIElement)ref_viewport_label).Visibility = System.Windows.Visibility.Visible;
				((UIElement)ref_viewport_combobox).Visibility = System.Windows.Visibility.Visible;
				xCDzXGLkFX();
			}
		}
	}

	private void xCDzXGLkFX()
	{
		if (n87nVCCKZEv.Count > 0)
		{
			return;
		}
		List<Viewport> list = new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(Viewport)).Cast<Viewport>().ToList();
		List<BatchInsertViewportItem> list2 = new List<BatchInsertViewportItem>();
		foreach (Viewport item in list)
		{
			ViewSheet viewSheet = w5qnVsIW9Ei.GetElement(item.SheetId) as ViewSheet;
			View view = w5qnVsIW9Ei.GetElement(item.ViewId) as View;
			if (viewSheet != null && view != null)
			{
				string string_ = viewSheet.SheetNumber + " - " + view.Name;
				list2.Add(new BatchInsertViewportItem(item, string_));
			}
		}
		n87nVCCKZEv = list2.OrderBy((BatchInsertViewportItem item) => item.DisplayName).ToList();
		((ItemsControl)ref_viewport_combobox).ItemsSource = n87nVCCKZEv;
	}

	private void FHmz0XILvG(object sender, RoutedEventArgs e)
	{
		foreach (BatchInsertViewItem item in wdsnVULLu5n)
		{
			item.IsSelected = true;
		}
		OV5zIhU9qQ();
	}

	private void Rsgz2dJb3a(object sender, RoutedEventArgs e)
	{
		foreach (BatchInsertViewItem item in wdsnVULLu5n)
		{
			item.IsSelected = false;
		}
		OV5zIhU9qQ();
	}

	private void D69zfo8nK0()
	{
		if (w5qnVsIW9Ei == null || search_textbox == null || viewtype_combobox == null || hide_placed_checkbox == null || views_datagrid == null || sR4nVHxLdIq.Count == 0)
		{
			return;
		}
		string HF6TAZWnbVE = NormalizeString(((System.Windows.Controls.TextBox)search_textbox).Text);
		int mp1TAPuEldf = ((Selector)viewtype_combobox).SelectedIndex;
		bool y9wTARKkY55 = ((System.Windows.Controls.Primitives.ToggleButton)hide_placed_checkbox).IsChecked == true;
		HashSet<ElementId> YWrTAJoZXv3 = new HashSet<ElementId>();
		foreach (List<View> value in OdvnVMedRas.Values)
		{
			foreach (View item in value)
			{
				YWrTAJoZXv3.Add(item.Id);
			}
		}
		foreach (SheetTreeNode item2 in gbcnV916ORF)
		{
			foreach (SheetTreeNode child in item2.Children)
			{
				if (child.View != null)
				{
					YWrTAJoZXv3.Add(child.View.Id);
				}
			}
		}
		List<BatchInsertViewItem> list = sR4nVHxLdIq.Where((BatchInsertViewItem item) =>
		{
			if (!string.IsNullOrEmpty(HF6TAZWnbVE) && !NormalizeString(item.ViewName).Contains(HF6TAZWnbVE))
			{
				return false;
			}
			if (mp1TAPuEldf == 0)
			{
				if (item.View.ViewType != ViewType.FloorPlan && item.View.ViewType != ViewType.EngineeringPlan)
				{
					return false;
				}
			}
			else if (mp1TAPuEldf == 1)
			{
				if (item.View.ViewType != ViewType.Elevation)
				{
					return false;
				}
			}
			else if (mp1TAPuEldf != 2)
			{
				if (mp1TAPuEldf != 3)
				{
					if (mp1TAPuEldf == 4 && item.View.ViewType != ViewType.DraftingView && item.View.ViewType != ViewType.Legend)
					{
						return false;
					}
				}
				else if (item.View.ViewType != ViewType.Schedule)
				{
					return false;
				}
			}
			else if (item.View.ViewType != ViewType.Section && item.View.ViewType != ViewType.Detail)
			{
				return false;
			}
			return (!y9wTARKkY55 || (!item.IsPlacedOnSheet && !YWrTAJoZXv3.Contains(item.View.Id))) ? true : false;
		}).ToList();
		wdsnVULLu5n.Clear();
		foreach (BatchInsertViewItem item3 in list)
		{
			wdsnVULLu5n.Add(item3);
		}
		OV5zIhU9qQ();
	}

	private void OV5zIhU9qQ()
	{
		int value = Enumerable.Count(sR4nVHxLdIq, (BatchInsertViewItem item) => item.IsSelected);
		status_textblock.Text = $"Đã chọn: {value} / {wdsnVULLu5n.Count} view";
	}

	private void FQkzyxjTeY()
	{
		if (w5qnVsIW9Ei == null || search_textbox == null || only_empty_sheets_checkbox == null || sheets_treeview == null)
		{
			return;
		}
		LuRnVx2Jv0F.Clear();
		string c5xTABdTV1R = NormalizeString(((System.Windows.Controls.TextBox)search_textbox).Text);
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)only_empty_sheets_checkbox).IsChecked == true;
		List<ViewSheet> source = PIPnVemDx6i.Where((ViewSheet s) => !s.IsPlaceholder).ToList();
		if (valueOrDefault)
		{
			source = source.Where((ViewSheet s) => mtQzApDZYQ(s)).ToList();
		}
		if (!string.IsNullOrEmpty(c5xTABdTV1R))
		{
			source = source.Where((ViewSheet s) => NormalizeString(s.SheetNumber).Contains(c5xTABdTV1R) || NormalizeString(s.Name).Contains(c5xTABdTV1R)).ToList();
		}
		source = source.OrderBy((ViewSheet s) => s.SheetNumber).ToList();
		foreach (IGrouping<string, ViewSheet> item in from s in source
			group s by JeCzSka0bo(s.SheetNumber))
		{
			SheetTreeNode sheetTreeNode = new SheetTreeNode
			{
				Id = "FOLDER_" + item.Key,
				DisplayName = "\ud83d\udcc1 NHÓM " + item.Key.ToUpper(),
				Type = NodeType.Folder,
				IsExpanded = true
			};
			foreach (ViewSheet jScTAwC018o in item)
			{
				bool flag = gbcnV916ORF.Any((SheetTreeNode p) => p.ParentSheetId == jScTAwC018o.Id);
				bool flag2 = OdvnVMedRas.ContainsKey(jScTAwC018o.Id);
				bool hasExistingViews = enrnVlQ8qfe.TryGetValue(jScTAwC018o.Id, out var value) && value.Count > 0;
				SheetTreeNode sheetTreeNode2 = new SheetTreeNode
				{
					Id = "SHEET_" + jScTAwC018o.Id.ToString(),
					DisplayName = "\ud83d\udcc4 " + jScTAwC018o.SheetNumber + " - " + jScTAwC018o.Name,
					Type = NodeType.Sheet,
					Sheet = jScTAwC018o,
					IsExpanded = (flag | flag2),
					HasExistingViews = hasExistingViews
				};
				HashSet<ElementId> hashSet = new HashSet<ElementId>();
				if (enrnVlQ8qfe.TryGetValue(jScTAwC018o.Id, out var value2))
				{
					foreach (View item2 in value2)
					{
						if (!item2.IsTemplate && (item2.ViewType == ViewType.FloorPlan || item2.ViewType == ViewType.EngineeringPlan || item2.ViewType == ViewType.Elevation || item2.ViewType == ViewType.Section || item2.ViewType == ViewType.Detail || item2.ViewType == ViewType.Schedule || item2.ViewType == ViewType.DraftingView || item2.ViewType == ViewType.Legend))
						{
							sheetTreeNode2.Children.Add(new SheetTreeNode
							{
								Id = "VIEW_PLACED_" + item2.Id.ToString(),
								DisplayName = "\ud83d\udc41\ufe0f " + item2.Name,
								Type = NodeType.AssignedView,
								View = item2,
								Sheet = jScTAwC018o
							});
							hashSet.Add(item2.Id);
						}
					}
				}
				if (OdvnVMedRas.TryGetValue(jScTAwC018o.Id, out var value3))
				{
					foreach (View item3 in value3)
					{
						if (!hashSet.Contains(item3.Id))
						{
							sheetTreeNode2.Children.Add(new SheetTreeNode
							{
								Id = "VIEW_ASSIGN_" + item3.Id.ToString(),
								DisplayName = "\ud83d\udc41\ufe0f " + item3.Name,
								Type = NodeType.AssignedView,
								View = item3,
								Sheet = jScTAwC018o
							});
							hashSet.Add(item3.Id);
						}
					}
				}
				sheetTreeNode.Children.Add(sheetTreeNode2);
				foreach (SheetTreeNode item4 in gbcnV916ORF.Where((SheetTreeNode p) => p.ParentSheetId == jScTAwC018o.Id).ToList())
				{
					sheetTreeNode.Children.Add(item4);
				}
			}
			LuRnVx2Jv0F.Add(sheetTreeNode);
		}
		((ItemsControl)sheets_treeview).ItemsSource = LuRnVx2Jv0F;
	}

	private static string JeCzSka0bo(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return "OTHER";
		}
		int i;
		for (i = 0; i < string_0.Length && (char.IsLetter(string_0[i]) || string_0[i] == '-' || string_0[i] == '_'); i++)
		{
		}
		if (i != 0)
		{
			string text = string_0.Substring(0, i).Trim('-', '_');
			if (!string.IsNullOrEmpty(text))
			{
				return text.ToUpperInvariant();
			}
			return "BẢN VẼ";
		}
		return "BẢN VẼ";
	}

	private void XgezWd1UEQ(object sender, RoutedEventArgs e)
	{
		List<BatchInsertViewItem> list = wdsnVULLu5n.Where((BatchInsertViewItem v) => v.IsSelected).ToList();
		if (list.Count != 0)
		{
			if (!(((TreeView)sheets_treeview).SelectedItem is SheetTreeNode sheetTreeNode))
			{
				TaskDialog.Show("Thông báo", "Vui lòng chọn một Sheet đề xuất (màu xanh \ud83c\udd95) hoặc một Sheet có sẵn trên cây bên phải để gán.");
				return;
			}
			foreach (BatchInsertViewItem item in list)
			{
				n1Jz500uNe(item.View);
				item.IsSelected = false;
			}
			if (sheetTreeNode.Type != NodeType.ProposedNewSheet)
			{
				if (sheetTreeNode.Type == NodeType.Sheet && sheetTreeNode.Sheet != null)
				{
					ViewSheet sheet = sheetTreeNode.Sheet;
					if (!OdvnVMedRas.ContainsKey(sheet.Id))
					{
						OdvnVMedRas[sheet.Id] = new List<View>();
					}
					foreach (BatchInsertViewItem item2 in list)
					{
						OdvnVMedRas[sheet.Id].Add(item2.View);
					}
				}
			}
			else
			{
				foreach (BatchInsertViewItem item3 in list)
				{
					sheetTreeNode.Children.Add(new SheetTreeNode
					{
						Id = "VIEW_" + item3.View.Id.ToString(),
						DisplayName = "\ud83d\udc41\ufe0f " + item3.View.Name,
						Type = NodeType.AssignedView,
						View = item3.View
					});
				}
			}
			FQkzyxjTeY();
			D69zfo8nK0();
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một view mặt bằng ở bảng bên trái.");
		}
	}

	private void vWQz8itHel(object sender, RoutedEventArgs e)
	{
		SheetTreeNode EH8TA6PuOXC = ((TreeView)sheets_treeview).SelectedItem as SheetTreeNode;
		if (EH8TA6PuOXC == null)
		{
			return;
		}
		if (EH8TA6PuOXC.Type != NodeType.ProposedNewSheet)
		{
			if (EH8TA6PuOXC.Type != NodeType.AssignedView || EH8TA6PuOXC.View == null)
			{
				if (EH8TA6PuOXC.Type == NodeType.Sheet && EH8TA6PuOXC.Sheet != null)
				{
					ElementId id = EH8TA6PuOXC.Sheet.Id;
					if (OdvnVMedRas.ContainsKey(id))
					{
						OdvnVMedRas.Remove(id);
					}
					FQkzyxjTeY();
					D69zfo8nK0();
				}
				return;
			}
			if (EH8TA6PuOXC.Sheet == null)
			{
				SheetTreeNode sheetTreeNode = gbcnV916ORF.FirstOrDefault((SheetTreeNode p) => p.Children.Contains(EH8TA6PuOXC));
				if (sheetTreeNode != null)
				{
					sheetTreeNode.Children.Remove(EH8TA6PuOXC);
					if (sheetTreeNode.Children.Count == 0)
					{
						gbcnV916ORF.Remove(sheetTreeNode);
					}
				}
			}
			else
			{
				ElementId id2 = EH8TA6PuOXC.Sheet.Id;
				if (OdvnVMedRas.ContainsKey(id2))
				{
					OdvnVMedRas[id2].Remove(EH8TA6PuOXC.View);
					if (OdvnVMedRas[id2].Count == 0)
					{
						OdvnVMedRas.Remove(id2);
					}
				}
			}
			FQkzyxjTeY();
			D69zfo8nK0();
		}
		else
		{
			gbcnV916ORF.Remove(EH8TA6PuOXC);
			FQkzyxjTeY();
			D69zfo8nK0();
		}
	}

	private void n1Jz500uNe(View view_0)
	{
		List<ElementId> list = new List<ElementId>();
		foreach (KeyValuePair<ElementId, List<View>> odvnVMedRa in OdvnVMedRas)
		{
			if (odvnVMedRa.Value.Contains(view_0))
			{
				odvnVMedRa.Value.Remove(view_0);
				if (odvnVMedRa.Value.Count == 0)
				{
					list.Add(odvnVMedRa.Key);
				}
			}
		}
		foreach (ElementId item in list)
		{
			OdvnVMedRas.Remove(item);
		}
		List<SheetTreeNode> list2 = new List<SheetTreeNode>();
		foreach (SheetTreeNode item2 in gbcnV916ORF)
		{
			SheetTreeNode sheetTreeNode = item2.Children.FirstOrDefault((SheetTreeNode c) => c.View != null && c.View.Id == view_0.Id);
			if (sheetTreeNode != null)
			{
				item2.Children.Remove(sheetTreeNode);
				if (item2.Children.Count == 0)
				{
					list2.Add(item2);
				}
			}
		}
		foreach (SheetTreeNode item3 in list2)
		{
			gbcnV916ORF.Remove(item3);
		}
	}

	private void ajizuEitq8(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.ContextMenu contextMenu))
		{
			return;
		}
		if (((TreeView)sheets_treeview).SelectedItem is SheetTreeNode { Type: not NodeType.Folder } sheetTreeNode)
		{
			{
				foreach (object item in (IEnumerable)contextMenu.Items)
				{
					if (!(item is System.Windows.Controls.MenuItem menuItem))
					{
						continue;
					}
					if (!(menuItem.Name == "create_proposed_sheet_menuitem"))
					{
						if (menuItem.Name == "delete_proposed_sheet_menuitem")
						{
							menuItem.Visibility = ((sheetTreeNode.Type != NodeType.ProposedNewSheet) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
						}
					}
					else
					{
						menuItem.Visibility = ((sheetTreeNode.Type != NodeType.Sheet) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
					}
				}
				return;
			}
		}
		contextMenu.IsOpen = false;
	}

	private void GCoz1VlPlI(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is TextBlock { DataContext: BatchInsertViewItem { View: not null } dataContext }))
		{
			return;
		}
		View DAWTAfGmx5F = dataContext.View;
		f6AnVjX8TOl.glanVgFW1RT((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				activeUIDocument.ActiveView = DAWTAfGmx5F;
			}
		});
		z7knVmxBo5N.Raise();
	}

	private void jCnz7Hnk9B(object sender, MouseButtonEventArgs e)
	{
		if (!(sender is TextBlock { DataContext: SheetTreeNode dataContext }))
		{
			return;
		}
		View VvgTAyOAVHW = null;
		if (dataContext.Type != NodeType.Sheet || dataContext.Sheet == null)
		{
			if (dataContext.Type == NodeType.AssignedView && dataContext.View != null)
			{
				VvgTAyOAVHW = dataContext.View;
			}
		}
		else
		{
			VvgTAyOAVHW = dataContext.Sheet;
		}
		if (VvgTAyOAVHW == null)
		{
			return;
		}
		f6AnVjX8TOl.glanVgFW1RT((UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				activeUIDocument.ActiveView = VvgTAyOAVHW;
			}
		});
		z7knVmxBo5N.Raise();
	}

	private void fhkzOMHwwT(object sender, MouseButtonEventArgs e)
	{
		if (sender is TreeViewItem treeViewItem)
		{
			treeViewItem.IsSelected = true;
			treeViewItem.Focus();
			e.Handled = false;
		}
	}

	private string iW4zqOT6Cl(string string_0)
	{
		char c = 'a';
		string BvxTAWKKOTM;
		while (true)
		{
			if (c <= 'z')
			{
				BvxTAWKKOTM = string_0 + c;
				bool flag = gbcnV916ORF.Any((SheetTreeNode p) => p.SheetNumber.Equals(BvxTAWKKOTM, StringComparison.OrdinalIgnoreCase));
				if (!t4WnVii6diN.Contains(BvxTAWKKOTM) && !flag)
				{
					break;
				}
				c = (char)(c + 1);
				continue;
			}
			return string_0 + "_" + Guid.NewGuid().ToString().Substring(0, 4);
		}
		return BvxTAWKKOTM;
	}

	private void it7zg3l2XR(object sender, RoutedEventArgs e)
	{
		if (((TreeView)sheets_treeview).SelectedItem is SheetTreeNode { Type: NodeType.Sheet, Sheet: not null, Sheet: var sheet })
		{
			string sheetNumber = iW4zqOT6Cl(sheet.SheetNumber);
			string name = sheet.Name;
			SheetTreeNode item = new SheetTreeNode
			{
				Id = "PROPOSED_" + Guid.NewGuid(),
				Type = NodeType.ProposedNewSheet,
				SheetNumber = sheetNumber,
				SheetName = name,
				TemplateSheetId = sheet.Id,
				ParentSheetId = sheet.Id,
				IsExpanded = true
			};
			gbcnV916ORF.Add(item);
			FQkzyxjTeY();
		}
	}

	private void QoqzaCCliW(object sender, RoutedEventArgs e)
	{
		if (((TreeView)sheets_treeview).SelectedItem is SheetTreeNode { Type: NodeType.ProposedNewSheet } sheetTreeNode)
		{
			gbcnV916ORF.Remove(sheetTreeNode);
			FQkzyxjTeY();
			D69zfo8nK0();
		}
	}

	private void D3bzKx25Hv(object sender, RoutedEventArgs e)
	{
		List<(View, ViewSheet)> mL9TAu3t0lJ = new List<(View, ViewSheet)>();
		foreach (KeyValuePair<ElementId, List<View>> odvnVMedRa in OdvnVMedRas)
		{
			if (!(w5qnVsIW9Ei.GetElement(odvnVMedRa.Key) is ViewSheet item))
			{
				continue;
			}
			foreach (View item2 in odvnVMedRa.Value)
			{
				mL9TAu3t0lJ.Add((item2, item));
			}
		}
		List<SheetTreeNode> VSSTAOoiyoW = gbcnV916ORF.Where((SheetTreeNode p) => p.Children.Count > 0).ToList();
		if (mL9TAu3t0lJ.Count != 0 || VSSTAOoiyoW.Count != 0)
		{
			if (((Selector)titleblock_combobox).SelectedItem is BatchInsertNamedItem batchInsertNamedItem)
			{
				int jWMTA1cBiPv = ((Selector)viewport_align_combobox).SelectedIndex;
				ElementId Cs7TA5LJ4Um = ElementId.InvalidElementId;
				if (jWMTA1cBiPv == 2)
				{
					if (!(((Selector)ref_viewport_combobox).SelectedItem is BatchInsertViewportItem xIWa2EnVG25BFYPasaE10))
					{
						TaskDialog.Show("Lỗi", "Vui lòng chọn Viewport tham chiếu để đồng bộ tọa độ.");
						return;
					}
					Cs7TA5LJ4Um = xIWa2EnVG25BFYPasaE10.Viewport.Id;
				}
				ElementId GVVTAqKQ983 = batchInsertNamedItem.Id;
				f6AnVjX8TOl.glanVgFW1RT((UIApplication uiapp) =>
				{
					UIDocument activeUIDocument = uiapp.ActiveUIDocument;
					if (activeUIDocument != null)
					{
						Document document = activeUIDocument.Document;
						int dCaTAa1VLJT = 0;
						int XXnTAKggMCf = 0;
						List<string> iKDTAEoph6b = new List<string>();
						Viewport viewport = ((Cs7TA5LJ4Um != ElementId.InvalidElementId) ? (document.GetElement(Cs7TA5LJ4Um) as Viewport) : null);
						using (TransactionGroup transactionGroup = new TransactionGroup(document, "Batch Insert Views to Sheets"))
						{
							transactionGroup.Start();
							foreach (var item3 in mL9TAu3t0lJ)
							{
								using Transaction transaction = new Transaction(document, "Insert viewport to existing sheet");
								transaction.Start();
								try
								{
									View view = document.GetElement(item3.Item1.Id) as View;
									ViewSheet viewSheet = document.GetElement(item3.Item2.Id) as ViewSheet;
									if (view != null && viewSheet != null)
									{
										if (!string.IsNullOrEmpty(((Element)view).get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NUMBER)?.AsString()))
										{
											ElementId id = view.Duplicate(ViewDuplicateOption.Duplicate);
											view = document.GetElement(id) as View;
										}
										XYZ xyz_ = XYZ.Zero;
										if (jWMTA1cBiPv == 0)
										{
											xyz_ = D8czpgkkCm(viewSheet);
										}
										else if (jWMTA1cBiPv == 2 && viewport != null)
										{
											xyz_ = viewport.GetBoxCenter();
										}
										MlDnVV2I4xh(document, viewSheet.Id, view, xyz_);
										transaction.Commit();
										dCaTAa1VLJT++;
									}
								}
								catch (Exception ex)
								{
									transaction.RollBack();
									iKDTAEoph6b.Add(item3.Item1.Name + " (Lỗi: " + ex.Message + ")");
								}
							}
							foreach (SheetTreeNode item4 in VSSTAOoiyoW)
							{
								using Transaction transaction2 = new Transaction(document, "Create proposed sheet and insert view");
								transaction2.Start();
								try
								{
									ViewSheet viewSheet2 = ViewSheet.Create(document, GVVTAqKQ983);
									viewSheet2.SheetNumber = item4.SheetNumber.Trim();
									viewSheet2.Name = item4.SheetName.Trim();
									XXnTAKggMCf++;
									if (item4.TemplateSheetId != null && document.GetElement(item4.TemplateSheetId) is ViewSheet viewSheet_)
									{
										lFozo20Acq(viewSheet_, viewSheet2);
										Ifvzz1jsnB(viewSheet_, viewSheet2);
									}
									foreach (SheetTreeNode child in item4.Children)
									{
										if (child.View != null)
										{
											View view2 = document.GetElement(child.View.Id) as View;
											if (view2 != null)
											{
												if (!string.IsNullOrEmpty(((Element)view2).get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NUMBER)?.AsString()))
												{
													ElementId id2 = view2.Duplicate(ViewDuplicateOption.Duplicate);
													view2 = document.GetElement(id2) as View;
												}
												XYZ xyz_2 = XYZ.Zero;
												if (jWMTA1cBiPv != 0)
												{
													if (jWMTA1cBiPv == 2 && viewport != null)
													{
														xyz_2 = viewport.GetBoxCenter();
													}
												}
												else
												{
													xyz_2 = D8czpgkkCm(viewSheet2);
												}
												MlDnVV2I4xh(document, viewSheet2.Id, view2, xyz_2);
												if (item4.TemplateSheetId == null)
												{
													ht9ztb1Gp9(view2, viewSheet2);
												}
												dCaTAa1VLJT++;
											}
										}
									}
									transaction2.Commit();
								}
								catch (Exception ex2)
								{
									transaction2.RollBack();
									iKDTAEoph6b.Add($"Sheet {item4.SheetNumber} (Lỗi: {ex2.Message})");
								}
							}
							transactionGroup.Assimilate();
						}
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							rtJzPiBh7c();
							gbcnV916ORF.Clear();
							OdvnVMedRas.Clear();
							FQkzyxjTeY();
							D69zfo8nK0();
							string text = $"Hoàn tất: Đã chèn thành công {dCaTAa1VLJT} view (Tạo mới {XXnTAKggMCf} sheet).";
							if (iKDTAEoph6b.Count > 0)
							{
								text += $"{Environment.NewLine}{Environment.NewLine}Bỏ qua:{Environment.NewLine}- {string.Join(Environment.NewLine + "- ", iKDTAEoph6b)}";
							}
							TaskDialog.Show("Thông báo", text);
						}));
					}
				});
				z7knVmxBo5N.Raise();
			}
			else
			{
				TaskDialog.Show("Lỗi", "Vui lòng chọn Khung tên (Title Block).");
			}
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng gán View vào Sheet ở bảng phải để thực hiện.");
		}
	}

	private void am2zEeNixQ(object sender, RoutedEventArgs e)
	{
		rtJzPiBh7c();
		OV5zIhU9qQ();
	}

	private void enNz4ILKE1(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void lFozo20Acq(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
	{
		if (viewSheet_0 == null || viewSheet_1 == null)
		{
			return;
		}
		foreach (Parameter parameter3 in viewSheet_0.Parameters)
		{
			if (parameter3.Definition == null || parameter3.IsReadOnly || !parameter3.HasValue)
			{
				continue;
			}
			string name = parameter3.Definition.Name;
			if (name.Equals("Sheet Number", StringComparison.OrdinalIgnoreCase) || name.Equals("Sheet Name", StringComparison.OrdinalIgnoreCase) || name.Equals("Approved By", StringComparison.OrdinalIgnoreCase) || name.Equals("Designed By", StringComparison.OrdinalIgnoreCase) || name.Equals("Checked By", StringComparison.OrdinalIgnoreCase) || name.Equals("Drawn By", StringComparison.OrdinalIgnoreCase) || name.Equals("Sheet Issue Date", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Parameter parameter2 = ((Element)viewSheet_1).get_Parameter(parameter3.Definition);
			if (parameter2 == null || parameter2.IsReadOnly)
			{
				continue;
			}
			try
			{
				switch (parameter3.StorageType)
				{
				case StorageType.ElementId:
					parameter2.Set(parameter3.AsElementId());
					break;
				case StorageType.Integer:
					parameter2.Set(parameter3.AsInteger());
					break;
				case StorageType.Double:
					parameter2.Set(parameter3.AsDouble());
					break;
				case StorageType.String:
					parameter2.Set(parameter3.AsString());
					break;
				}
			}
			catch
			{
			}
		}
	}

	private ViewSheet MhSzk9x8uu()
	{
		if (((TreeView)sheets_treeview)?.SelectedItem is SheetTreeNode sheetTreeNode)
		{
			if (sheetTreeNode.Type == NodeType.Sheet && sheetTreeNode.Sheet != null)
			{
				return sheetTreeNode.Sheet;
			}
			if (sheetTreeNode.Type == NodeType.AssignedView && sheetTreeNode.Sheet != null)
			{
				return sheetTreeNode.Sheet;
			}
		}
		if (!(DsXnVnWpRSb.ActiveUIDocument.ActiveView is ViewSheet result))
		{
			return new FilteredElementCollector(w5qnVsIW9Ei).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => !s.IsPlaceholder);
		}
		return result;
	}

	private bool mtQzApDZYQ(ViewSheet viewSheet_0)
	{
		if (enrnVlQ8qfe.TryGetValue(viewSheet_0.Id, out var value))
		{
			foreach (View item in value)
			{
				if (item.ViewType == ViewType.FloorPlan || item.ViewType == ViewType.EngineeringPlan)
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	private static ElementId tWezF6XP0e(Element element_0)
	{
		FamilyInstance familyInstance = new FilteredElementCollector(element_0.Document, element_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.FirstOrDefault();
		if (familyInstance != null)
		{
			return familyInstance.GetTypeId();
		}
		return ElementId.InvalidElementId;
	}

	private static (string, string, int) ydGzY7Dnup(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			int num = string_0.Length - 1;
			while (num >= 0 && char.IsDigit(string_0[num]))
			{
				num--;
			}
			string item = string_0.Substring(0, num + 1);
			string text = string_0.Substring(num + 1);
			int result = 1;
			if (string.IsNullOrEmpty(text))
			{
				text = "01";
			}
			else
			{
				int.TryParse(text, out result);
			}
			return (item, text, result);
		}
		return ("", "01", 1);
	}

	private string OCnzd3CE3M(string string_0, int int_0, int int_1)
	{
		int num = int_0;
		string gXrTAkwZH4N;
		while (true)
		{
			gXrTAkwZH4N = string_0 + num.ToString(new string('0', int_1));
			bool flag = gbcnV916ORF.Any((SheetTreeNode p) => p.SheetNumber.Equals(gXrTAkwZH4N, StringComparison.OrdinalIgnoreCase));
			if (!t4WnVii6diN.Contains(gXrTAkwZH4N) && !flag)
			{
				break;
			}
			num++;
		}
		return gXrTAkwZH4N;
	}

	private XYZ D8czpgkkCm(ViewSheet viewSheet_0)
	{
		FamilyInstance familyInstance = new FilteredElementCollector(w5qnVsIW9Ei, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.FirstOrDefault();
		if (familyInstance != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)viewSheet_0);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
			}
		}
		return XYZ.Zero;
	}

	private void ht9ztb1Gp9(View view_0, ViewSheet viewSheet_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (Parameter parameter3 in view_0.Parameters)
		{
			if (parameter3.Definition != null && parameter3.StorageType == StorageType.String && parameter3.HasValue)
			{
				dictionary[parameter3.Definition.Name] = parameter3.AsString();
			}
		}
		foreach (Parameter parameter4 in viewSheet_0.Parameters)
		{
			if (parameter4.Definition != null && parameter4.StorageType == StorageType.String && !parameter4.IsReadOnly && dictionary.TryGetValue(parameter4.Definition.Name, out var value))
			{
				parameter4.Set(value);
			}
		}
	}

	private void Ifvzz1jsnB(ViewSheet viewSheet_0, ViewSheet viewSheet_1)
	{
		if (viewSheet_0 == null || viewSheet_1 == null)
		{
			return;
		}
		FamilyInstance familyInstance = new FilteredElementCollector(w5qnVsIW9Ei, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.FirstOrDefault();
		FamilyInstance familyInstance2 = new FilteredElementCollector(w5qnVsIW9Ei, viewSheet_1.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().Cast<FamilyInstance>()
			.FirstOrDefault();
		if (familyInstance == null || familyInstance2 == null)
		{
			return;
		}
		LocationPoint locationPoint = familyInstance.Location as LocationPoint;
		LocationPoint locationPoint2 = familyInstance2.Location as LocationPoint;
		if (locationPoint == null || locationPoint2 == null)
		{
			return;
		}
		XYZ xYZ = locationPoint.Point - locationPoint2.Point;
		if (xYZ.IsZeroLength())
		{
			return;
		}
		try
		{
			ElementTransformUtils.MoveElement(w5qnVsIW9Ei, familyInstance2.Id, xYZ);
		}
		catch
		{
		}
	}

	private void MlDnVV2I4xh(Document document_1, ElementId elementId_0, View view_0, XYZ xyz_0)
	{
		if (view_0 is ViewSchedule)
		{
			ScheduleSheetInstance.Create(document_1, elementId_0, view_0.Id, xyz_0);
		}
		else
		{
			Viewport.Create(document_1, elementId_0, view_0.Id, xyz_0);
		}
	}


	internal static bool OT6SOohgy8Ns04wDORbN()
	{
		return p9hoSvhgITKJ43K2b9Is == null;
	}
}
