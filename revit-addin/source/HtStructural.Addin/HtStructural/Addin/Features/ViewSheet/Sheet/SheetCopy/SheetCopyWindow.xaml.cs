using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

using Parameter = Autodesk.Revit.DB.Parameter;
using View = Autodesk.Revit.DB.View;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class SheetCopyWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication AGfqfJFWsc;

	private readonly Document S5BqI8O9PD;

	private readonly List<ViewSheet> vByqy5USna;

	private readonly HashSet<string> eWYqS89dda;

	private readonly ObservableCollection<SheetCopyTreeNode> AUnqWEn5VZ = new ObservableCollection<SheetCopyTreeNode>();

	private readonly List<string> sTsq80ydmV = new List<string>();

	[CompilerGenerated]
	private bool zxlq5ZaMvR = true;

	[CompilerGenerated]
	private SheetCopyOptions? QcPqunhbBL;

	private bool cyEq1yobxA;

	internal static object JDspivhO2nNrN5VZCTqD;

	public bool WasCancelled
	{
		[CompilerGenerated]
		get
		{
			return zxlq5ZaMvR;
		}
		[CompilerGenerated]
		private set
		{
			zxlq5ZaMvR = value;
		}
	}

	public SheetCopyOptions? ResultOptions
	{
		[CompilerGenerated]
		get
		{
			return QcPqunhbBL;
		}
		[CompilerGenerated]
		private set
		{
			QcPqunhbBL = value;
		}
	}

	public SheetCopyWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		AGfqfJFWsc = uiapplication_1;
		S5BqI8O9PD = uiapplication_1.ActiveUIDocument.Document;
		vByqy5USna = wXtqPRevyX();
		eWYqS89dda = SWXqRGgpPE();
		JbTqJnpEn2();
		q51qDrdXXV();
		jwHqbvlABX();
		kfJqvq1PZw(vByqy5USna);
		((ItemsControl)sheets_treeview).ItemsSource = AUnqWEn5VZ;
		((System.Windows.Controls.TextBox)search_box).Text = "Tìm kiếm…";
		((System.Windows.Controls.Control)search_box).Foreground = Brushes.Gray;
	}

	private List<ViewSheet> wXtqPRevyX()
	{
		return (from ViewSheet s in new FilteredElementCollector(S5BqI8O9PD).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder
			select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private HashSet<string> SWXqRGgpPE()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (View item in new FilteredElementCollector(S5BqI8O9PD).OfClass(typeof(View)))
		{
			string name = item.Name;
			if (!string.IsNullOrEmpty(name))
			{
				hashSet.Add(name);
			}
		}
		return hashSet;
	}

	private void JbTqJnpEn2()
	{
		List<string> list = new List<string> { "<Theo nhóm Browser hiện tại>", "<Không phân nhóm>" };
		ViewSheet viewSheet = vByqy5USna.FirstOrDefault();
		if (viewSheet != null)
		{
			foreach (Parameter parameter in viewSheet.Parameters)
			{
				if (parameter.Definition != null && parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
				{
					list.Add(parameter.Definition.Name);
				}
			}
		}
		sTsq80ydmV.Clear();
		sTsq80ydmV.AddRange(list);
		((ItemsControl)grouping_param_combobox).ItemsSource = sTsq80ydmV;
		((Selector)grouping_param_combobox).SelectedIndex = 0;
	}

	private void q51qDrdXXV()
	{
		List<SheetCopyTitleBlockItem> list = new List<SheetCopyTitleBlockItem>
		{
			new SheetCopyTitleBlockItem(ElementId.InvalidElementId, "Giữ nguyên (như sheet gốc)")
		};
		foreach (FamilySymbol item in new FilteredElementCollector(S5BqI8O9PD).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().Cast<FamilySymbol>()
			.OrderBy((FamilySymbol tb) => tb.Name, StringComparer.OrdinalIgnoreCase))
		{
			list.Add(new SheetCopyTitleBlockItem(item.Id, item.Name));
		}
		((ItemsControl)titleblock_combobox).ItemsSource = list;
		((Selector)titleblock_combobox).SelectedIndex = 0;
	}

	private void jwHqbvlABX()
	{
		List<ViewDuplicateOptionItem> itemsSource = new List<ViewDuplicateOptionItem>
		{
			new ViewDuplicateOptionItem("Không sao chép Views", null),
			new ViewDuplicateOptionItem("Duplicate", ViewDuplicateOption.Duplicate),
			new ViewDuplicateOptionItem("Duplicate with Detailing", ViewDuplicateOption.WithDetailing),
			new ViewDuplicateOptionItem("Duplicate as Dependent", ViewDuplicateOption.AsDependent)
		};
		((ItemsControl)view_duplication_mode_combobox).ItemsSource = itemsSource;
		((ItemsControl)view_duplication_mode_combobox).DisplayMemberPath = "Name";
		((Selector)view_duplication_mode_combobox).SelectedIndex = 2;
	}

	private void kfJqvq1PZw(IEnumerable<ViewSheet> ienumerable_0)
	{
		AUnqWEn5VZ.Clear();
		string text = ((Selector)grouping_param_combobox).SelectedItem as string;
		string text2;
		if (text == "<Theo nhóm Browser hiện tại>")
		{
			text2 = KaOqBBAV5y();
		}
		else
		{
			text2 = ((!(text == "<Không phân nhóm>")) ? text : null);
		}
		string text3 = text2;
		Dictionary<string, SheetCopyGroupNode> dictionary = new Dictionary<string, SheetCopyGroupNode>(StringComparer.OrdinalIgnoreCase);
		foreach (ViewSheet item in ienumerable_0)
		{
			string text4 = "Tất cả bản vẽ";
			if (!string.IsNullOrEmpty(text3))
			{
				Parameter parameter = item.LookupParameter(text3);
				if (parameter != null && parameter.HasValue)
				{
					string text5 = parameter.AsString();
					text4 = ((!string.IsNullOrWhiteSpace(text5)) ? text5 : "(Trống)");
				}
			}
			if (!dictionary.TryGetValue(text4, out var value))
			{
				value = (dictionary[text4] = new SheetCopyGroupNode(text4));
				AUnqWEn5VZ.Add(value);
			}
			value.Children.Add(new SheetCopySheetNode(item, value));
		}
	}

	private string? KaOqBBAV5y()
	{
		try
		{
			BrowserOrganization currentBrowserOrganizationForSheets = BrowserOrganization.GetCurrentBrowserOrganizationForSheets(S5BqI8O9PD);
			if (currentBrowserOrganizationForSheets == null)
			{
				return null;
			}
			object obj = currentBrowserOrganizationForSheets.GetType().GetProperty("Definition", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(currentBrowserOrganizationForSheets);
			if (obj == null)
			{
				return null;
			}
			MethodInfo method = obj.GetType().GetMethod("GetSortOrder", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null);
			if (!(method == null))
			{
				if (method.Invoke(obj, null) is IEnumerable enumerable)
				{
					object obj2 = null;
					{
						IEnumerator enumerator = enumerable.GetEnumerator();
						try
						{
							if (enumerator.MoveNext())
							{
								obj2 = enumerator.Current;
							}
						}
						finally
						{
							IDisposable disposable = enumerator as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
					if (obj2 == null)
					{
						return null;
					}
					object obj3 = obj2.GetType().GetProperty("FieldType", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj2);
					if (obj3 == null || !string.Equals(obj3.ToString(), "Parameter", StringComparison.OrdinalIgnoreCase))
					{
						return null;
					}
					if (!(obj2.GetType().GetProperty("ParameterId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(obj2) is ElementId id))
					{
						return null;
					}
					return (S5BqI8O9PD.GetElement(id) as ParameterElement)?.Name;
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

	private IEnumerable<ViewSheet> sU9qGr3SRo()
	{
		string text = ((System.Windows.Controls.TextBox)search_box).Text;
		if (string.IsNullOrWhiteSpace(text) || text.Equals("Tìm kiếm…", StringComparison.Ordinal))
		{
			return vByqy5USna;
		}
		string HchTaIrXEDK = text.Trim();
		return vByqy5USna.Where((ViewSheet sheet) => sheet.SheetNumber.IndexOf(HchTaIrXEDK, StringComparison.OrdinalIgnoreCase) >= 0 || sheet.Name.IndexOf(HchTaIrXEDK, StringComparison.OrdinalIgnoreCase) >= 0);
	}

	private void hDGqhG80Y6(object sender, SelectionChangedEventArgs e)
	{
		if (IsLoaded)
		{
			kfJqvq1PZw(sU9qGr3SRo());
		}
	}

	private void bn0qwj10NK(object sender, RoutedEventArgs e)
	{
		kfJqvq1PZw(sU9qGr3SRo());
	}

	private void vneqQlrQDQ(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6)
		{
			kfJqvq1PZw(sU9qGr3SRo());
		}
	}

	private void peeq6C6iqr(object sender, RoutedEventArgs e)
	{
		if (((System.Windows.Controls.TextBox)search_box).Text == "Tìm kiếm…")
		{
			((System.Windows.Controls.TextBox)search_box).Text = string.Empty;
			((System.Windows.Controls.Control)search_box).Foreground = Brushes.Black;
		}
	}

	private void wKCqrRiJOa(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)search_box).Text))
		{
			((System.Windows.Controls.TextBox)search_box).Text = "Tìm kiếm…";
			((System.Windows.Controls.Control)search_box).Foreground = Brushes.Gray;
		}
	}

	private void APrqXAU1NI(object sender, RoutedEventArgs e)
	{
		List<ViewSheet> list = oHtq046ycR().ToList();
		if (list.Count == 0)
		{
			MessageBox.Show("Vui lòng chọn ít nhất một sheet.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		if (!rRmq2g5Fko(global_copy_count_textbox.Text, out var int_))
		{
			MessageBox.Show("Số lượng bản sao không hợp lệ.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		string numberSuffix = number_suffix_textbox.Text ?? string.Empty;
		string nameSuffix = name_suffix_textbox.Text ?? string.Empty;
		if (((Selector)titleblock_combobox).SelectedItem is SheetCopyTitleBlockItem sheetCopyTitleBlockItem)
		{
			ViewDuplicateOption? viewDuplicationMode = (((Selector)view_duplication_mode_combobox).SelectedItem as ViewDuplicateOptionItem)?.Value;
			ResultOptions = new SheetCopyOptions
			{
				SourceSheets = list,
				CopyCount = int_,
				NumberSuffix = numberSuffix,
				NameSuffix = nameSuffix,
				TitleBlockTypeId = sheetCopyTitleBlockItem.Id,
				ViewDuplicationMode = viewDuplicationMode,
				CopySchedules = (((System.Windows.Controls.Primitives.ToggleButton)copy_schedules_checkbox).IsChecked == true),
				DuplicateSchedules = (((System.Windows.Controls.Primitives.ToggleButton)duplicate_schedules_checkbox).IsChecked == true),
				CopyLegends = (((System.Windows.Controls.Primitives.ToggleButton)copy_legends_checkbox).IsChecked == true),
				DuplicateLegends = (((System.Windows.Controls.Primitives.ToggleButton)duplicate_legends_checkbox).IsChecked == true),
				CopyAnnotations = (((System.Windows.Controls.Primitives.ToggleButton)copy_annotations_checkbox).IsChecked == true)
			};
			WasCancelled = false;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn Title Block.", Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private IEnumerable<ViewSheet> oHtq046ycR()
	{
		foreach (SheetCopyTreeNode item in AUnqWEn5VZ)
		{
			foreach (SheetCopySheetNode item2 in item.oX5hBWNsIdh())
			{
				yield return item2.Sheet;
			}
		}
	}

	private static bool rRmq2g5Fko(string? string_0, out int int_0)
	{
		int_0 = 0;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			if (!int.TryParse(string_0, NumberStyles.Integer, CultureInfo.CurrentCulture, out int_0) && !int.TryParse(string_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out int_0))
			{
				return false;
			}
			return int_0 > 0;
		}
		return false;
	}


	internal static bool rD1muHhOfNU9e895Yn89()
	{
		return JDspivhO2nNrN5VZCTqD == null;
	}
}
