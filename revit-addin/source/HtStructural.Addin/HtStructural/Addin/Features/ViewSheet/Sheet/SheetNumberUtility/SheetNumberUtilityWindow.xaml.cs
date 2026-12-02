using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetNumberUtility;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class SheetNumberUtilityWindow : BaseWindow, IComponentConnector
{
	private sealed class sufXj7TayIRAKQSyQdWF : ObservableObject
	{
		private bool? MCoTaWlFTDY = false;

		[CompilerGenerated]
		private readonly string q3JTa8Aqm27;

		[CompilerGenerated]
		private readonly bool zI7Ta5XLiNt;

		[CompilerGenerated]
		private readonly ObservableCollection<XOQ9IeTaOtg0p0MXfd2b> GJVTauUUpGy;

		[CompilerGenerated]
		private readonly ObservableCollection<sufXj7TayIRAKQSyQdWF> O27Ta1TtmUk;

		[CompilerGenerated]
		private sufXj7TayIRAKQSyQdWF? tbnTa7dS7g7;

		internal static object GFPL6yrG3c4Eul86nTgl;

		public string GroupName
		{
			[CompilerGenerated]
			get
			{
				return q3JTa8Aqm27;
			}
		}

		public bool IsLevel1
		{
			[CompilerGenerated]
			get
			{
				return zI7Ta5XLiNt;
			}
		}

		public ObservableCollection<XOQ9IeTaOtg0p0MXfd2b> Sheets
		{
			[CompilerGenerated]
			get
			{
				return GJVTauUUpGy;
			}
		}

		public ObservableCollection<sufXj7TayIRAKQSyQdWF> SubGroups
		{
			[CompilerGenerated]
			get
			{
				return O27Ta1TtmUk;
			}
		}

		public sufXj7TayIRAKQSyQdWF? ParentGroup
		{
			[CompilerGenerated]
			get
			{
				return tbnTa7dS7g7;
			}
			[CompilerGenerated]
			set
			{
				tbnTa7dS7g7 = value;
			}
		}

		public IEnumerable<object> Children => SubGroups.Cast<object>().Concat(Sheets.Cast<object>());

		public int SheetCount => Sheets.Count + SubGroups.Sum((sufXj7TayIRAKQSyQdWF sg) => sg.SheetCount);

		public bool? IsSelected
		{
			get
			{
				return MCoTaWlFTDY;
			}
			set
			{
				if (MCoTaWlFTDY == value)
				{
					return;
				}
				MCoTaWlFTDY = value;
				OnPropertyChanged("IsSelected");
				if (!value.HasValue)
				{
					return;
				}
				foreach (XOQ9IeTaOtg0p0MXfd2b sheet in Sheets)
				{
					sheet.qSMTaqksMe0(value.Value);
				}
				foreach (sufXj7TayIRAKQSyQdWF subGroup in SubGroups)
				{
					subGroup.IsSelected = value;
				}
			}
		}

		public sufXj7TayIRAKQSyQdWF(string string_1, bool bool_1 = false)
		{
			q3JTa8Aqm27 = string_1;
			zI7Ta5XLiNt = bool_1;
			GJVTauUUpGy = new ObservableCollection<XOQ9IeTaOtg0p0MXfd2b>();
			O27Ta1TtmUk = new ObservableCollection<sufXj7TayIRAKQSyQdWF>();
		}

		public void jhUTaSfp5sN()
		{
			if (Sheets.Cast<object>().Concat(SubGroups).ToList()
				.Count == 0)
			{
				MCoTaWlFTDY = false;
				OnPropertyChanged("IsSelected");
				return;
			}
			bool num = Sheets.All((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected) && SubGroups.All((sufXj7TayIRAKQSyQdWF sg) => sg.IsSelected == true);
			bool flag = Sheets.Any((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected) || SubGroups.Any((sufXj7TayIRAKQSyQdWF sg) => sg.IsSelected != false);
			bool? flag2;
			if (num)
			{
				flag2 = true;
			}
			else
			{
				flag2 = ((!flag) ? new bool?(false) : ((bool?)null));
			}
			if (MCoTaWlFTDY != flag2)
			{
				MCoTaWlFTDY = flag2;
				OnPropertyChanged("IsSelected");
			}
			ParentGroup?.jhUTaSfp5sN();
		}

		internal static bool c9EDsrrGZIHrlhLiSBKS()
		{
			return GFPL6yrG3c4Eul86nTgl == null;
		}
	}

	private sealed class XOQ9IeTaOtg0p0MXfd2b : ObservableObject
	{
		private bool SK4Tag87Koh;

		private string bAfTaav8AJr = string.Empty;

		private string TAFTaKPXBmJ = string.Empty;

		[CompilerGenerated]
		private readonly ViewSheet ps7TaEN3vxi;

		[CompilerGenerated]
		private readonly sufXj7TayIRAKQSyQdWF qU6Ta4lNHtM;

		[CompilerGenerated]
		private readonly string b9UTaoJlwWS;

		[CompilerGenerated]
		private readonly string utWTakeQgLM;

		internal static object nr4DKArGRbgiF4oZIUoF;

		public ViewSheet Sheet
		{
			[CompilerGenerated]
			get
			{
				return ps7TaEN3vxi;
			}
		}

		public sufXj7TayIRAKQSyQdWF ParentGroup
		{
			[CompilerGenerated]
			get
			{
				return qU6Ta4lNHtM;
			}
		}

		public string Number
		{
			[CompilerGenerated]
			get
			{
				return b9UTaoJlwWS;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return utWTakeQgLM;
			}
		}

		public IEnumerable<object> Children => Enumerable.Empty<object>();

		public string NewNumber
		{
			get
			{
				return bAfTaav8AJr;
			}
			set
			{
				if (!(bAfTaav8AJr == value))
				{
					bAfTaav8AJr = value ?? string.Empty;
					OnPropertyChanged("NewNumber");
				}
			}
		}

		public string NewName
		{
			get
			{
				return TAFTaKPXBmJ;
			}
			set
			{
				if (!(TAFTaKPXBmJ == value))
				{
					TAFTaKPXBmJ = value ?? string.Empty;
					OnPropertyChanged("NewName");
				}
			}
		}

		public bool IsSelected
		{
			get
			{
				return SK4Tag87Koh;
			}
			set
			{
				if (SK4Tag87Koh != value)
				{
					SK4Tag87Koh = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public XOQ9IeTaOtg0p0MXfd2b(ViewSheet viewSheet_1, sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF_1)
		{
			ps7TaEN3vxi = viewSheet_1;
			qU6Ta4lNHtM = sufXj7TayIRAKQSyQdWF_1;
			b9UTaoJlwWS = viewSheet_1.SheetNumber;
			utWTakeQgLM = viewSheet_1.Name;
		}

		public void qSMTaqksMe0(bool bool_1)
		{
			if (SK4Tag87Koh != bool_1)
			{
				SK4Tag87Koh = bool_1;
				OnPropertyChanged("IsSelected");
			}
		}

		internal static bool uROTgarGJ6aVYrub00v7()
		{
			return nr4DKArGRbgiF4oZIUoF == null;
		}
	}

	private sealed class TCXJ1JTaAGDBL5pgTrQo : IComparer<string>
	{
		public static readonly TCXJ1JTaAGDBL5pgTrQo Instance;

		internal static object aXh3aArGbGCqGxWchh7c;

		public int Compare(string? x, string? y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y != null)
			{
				int num = 0;
				int num2 = 0;
				int num3;
				while (true)
				{
					if (num >= x.Length || num2 >= y.Length)
					{
						return x.Length.CompareTo(y.Length);
					}
					if (!char.IsDigit(x[num]) || !char.IsDigit(y[num2]))
					{
						num3 = char.ToUpperInvariant(x[num]).CompareTo(char.ToUpperInvariant(y[num2]));
						if (num3 != 0)
						{
							break;
						}
						num++;
						num2++;
						continue;
					}
					int num4 = 0;
					int num5 = 0;
					while (num < x.Length && char.IsDigit(x[num]))
					{
						num4 = num4 * 10 + (x[num++] - 48);
					}
					while (num2 < y.Length && char.IsDigit(y[num2]))
					{
						num5 = num5 * 10 + (y[num2++] - 48);
					}
					if (num4 == num5)
					{
						continue;
					}
					return num4.CompareTo(num5);
				}
				return num3;
			}
			return 1;
		}

		static TCXJ1JTaAGDBL5pgTrQo()
		{
			Instance = new TCXJ1JTaAGDBL5pgTrQo();
		}

		internal static bool LP7ffCrGvsTNnRZeblwd()
		{
			return aXh3aArGbGCqGxWchh7c == null;
		}
	}

	private readonly UIApplication Edhg4GKGFm;

	private readonly Document XR1gojOIrZ;

	private readonly string DE5gktUFi0;

	private ObservableCollection<sufXj7TayIRAKQSyQdWF> mpXgALFxQj = new ObservableCollection<sufXj7TayIRAKQSyQdWF>();

	private List<string> KG2gFNIjWP = new List<string>();

	private bool LrOgY5J8gj = true;

	private bool U0EgddVrkZ;

	private static object uaoZ7MhOppUflfCSgkIM;

	public SheetNumberUtilityWindow(UIApplication uiapplication_1)
	{
		Edhg4GKGFm = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		UIDocument activeUIDocument = Edhg4GKGFm.ActiveUIDocument;
		object obj;
		if (activeUIDocument != null)
		{
			obj = activeUIDocument.Document;
			if (obj != null)
			{
				XR1gojOIrZ = (Document)obj;
				InitializeComponent();
				DE5gktUFi0 = Path.Combine(Path.GetTempPath(), "HtStructural_SheetNumberUtility_log.txt");
				lNjgbHsrwH();
				agvgBxQsJ1();
				LrOgY5J8gj = false;
				return;
			}
		}
		else
		{
			obj = null;
		}
		throw new InvalidOperationException("No active document.");
	}

	private void lNjgbHsrwH()
	{
		try
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(XR1gojOIrZ).OfClass(typeof(ViewSheet))
				where !s.IsPlaceholder
				select s).Take(50).ToList())
			{
				foreach (Parameter parameter in item.Parameters)
				{
					if (parameter.Definition == null || parameter.StorageType != StorageType.String)
					{
						continue;
					}
					string name = parameter.Definition.Name;
					if (!string.IsNullOrWhiteSpace(name))
					{
						string value = parameter.AsString();
						if (!dictionary.ContainsKey(name))
						{
							dictionary[name] = 0;
						}
						if (!string.IsNullOrWhiteSpace(value))
						{
							dictionary[name]++;
						}
					}
				}
			}
			KG2gFNIjWP = (from kvp in dictionary
				orderby kvp.Value descending, kvp.Key
				select kvp.Key).ToList();
			List<string> list = new List<string> { "(Không sử dụng)" };
			list.AddRange(KG2gFNIjWP);
			((ItemsControl)group_parameter_level1_combobox).ItemsSource = KG2gFNIjWP;
			((ItemsControl)group_parameter_level2_combobox).ItemsSource = list;
			if (KG2gFNIjWP.Count > 0)
			{
				((Selector)group_parameter_level1_combobox).SelectedIndex = 0;
			}
			((Selector)group_parameter_level2_combobox).SelectedIndex = 0;
		}
		catch (Exception value2)
		{
			W3dgECNQej($"LoadAvailableParameters: {value2}");
		}
	}

	private void dgsgvY7PoT(object sender, RoutedEventArgs e)
	{
		agvgBxQsJ1();
	}

	private void agvgBxQsJ1()
	{
		try
		{
			string parameterName = null;
			string text = null;
			if (((System.Windows.Controls.Primitives.ToggleButton)enable_custom_grouping_checkbox).IsChecked == true)
			{
				parameterName = ((Selector)group_parameter_level1_combobox).SelectedItem as string;
				string text2 = ((Selector)group_parameter_level2_combobox).SelectedItem as string;
				if (text2 != "(Không sử dụng)")
				{
					text = text2;
				}
			}
			List<ViewSheet> list = (from ViewSheet s in new FilteredElementCollector(XR1gojOIrZ).OfClass(typeof(ViewSheet))
				where !s.IsPlaceholder
				select s).OrderBy((ViewSheet s) => s.SheetNumber, StringComparer.OrdinalIgnoreCase).ToList();
			mpXgALFxQj = new ObservableCollection<sufXj7TayIRAKQSyQdWF>();
			if (!string.IsNullOrEmpty(text))
			{
				Dictionary<string, Dictionary<string, List<ViewSheet>>> dictionary = new Dictionary<string, Dictionary<string, List<ViewSheet>>>(StringComparer.OrdinalIgnoreCase);
				foreach (ViewSheet item3 in list)
				{
					string key = C7VgGHovVH(item3, parameterName);
					string key2 = C7VgGHovVH(item3, text);
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new Dictionary<string, List<ViewSheet>>(StringComparer.OrdinalIgnoreCase);
					}
					if (!dictionary[key].ContainsKey(key2))
					{
						dictionary[key][key2] = new List<ViewSheet>();
					}
					dictionary[key][key2].Add(item3);
				}
				foreach (KeyValuePair<string, Dictionary<string, List<ViewSheet>>> item4 in dictionary.OrderBy((KeyValuePair<string, Dictionary<string, List<ViewSheet>>> g) => g.Key, StringComparer.OrdinalIgnoreCase))
				{
					sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF2 = new sufXj7TayIRAKQSyQdWF(item4.Key, bool_1: true);
					foreach (KeyValuePair<string, List<ViewSheet>> item5 in item4.Value.OrderBy((KeyValuePair<string, List<ViewSheet>> g) => g.Key, StringComparer.OrdinalIgnoreCase))
					{
						sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF3 = new sufXj7TayIRAKQSyQdWF(item5.Key);
						sufXj7TayIRAKQSyQdWF3.ParentGroup = sufXj7TayIRAKQSyQdWF2;
						foreach (ViewSheet item6 in item5.Value.OrderBy((ViewSheet s) => s.SheetNumber, TCXJ1JTaAGDBL5pgTrQo.Instance))
						{
							XOQ9IeTaOtg0p0MXfd2b item = new XOQ9IeTaOtg0p0MXfd2b(item6, sufXj7TayIRAKQSyQdWF3);
							sufXj7TayIRAKQSyQdWF3.Sheets.Add(item);
						}
						sufXj7TayIRAKQSyQdWF2.SubGroups.Add(sufXj7TayIRAKQSyQdWF3);
					}
					mpXgALFxQj.Add(sufXj7TayIRAKQSyQdWF2);
				}
				int value = dictionary.Values.Sum((Dictionary<string, List<ViewSheet>> g) => g.Count);
				total_count_text.Text = $"({list.Count} sheets, {dictionary.Count} L1, {value} L2)";
			}
			else
			{
				Dictionary<string, List<ViewSheet>> dictionary2 = new Dictionary<string, List<ViewSheet>>(StringComparer.OrdinalIgnoreCase);
				foreach (ViewSheet item7 in list)
				{
					string key3 = C7VgGHovVH(item7, parameterName);
					if (!dictionary2.ContainsKey(key3))
					{
						dictionary2[key3] = new List<ViewSheet>();
					}
					dictionary2[key3].Add(item7);
				}
				foreach (KeyValuePair<string, List<ViewSheet>> item8 in dictionary2.OrderBy((KeyValuePair<string, List<ViewSheet>> g) => g.Key, StringComparer.OrdinalIgnoreCase))
				{
					sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF4 = new sufXj7TayIRAKQSyQdWF(item8.Key, bool_1: true);
					foreach (ViewSheet item9 in item8.Value.OrderBy((ViewSheet s) => s.SheetNumber, TCXJ1JTaAGDBL5pgTrQo.Instance))
					{
						XOQ9IeTaOtg0p0MXfd2b item2 = new XOQ9IeTaOtg0p0MXfd2b(item9, sufXj7TayIRAKQSyQdWF4);
						sufXj7TayIRAKQSyQdWF4.Sheets.Add(item2);
					}
					mpXgALFxQj.Add(sufXj7TayIRAKQSyQdWF4);
				}
				total_count_text.Text = $"({list.Count} sheets, {dictionary2.Count} nhóm)";
			}
			((ItemsControl)sheets_treeview).ItemsSource = mpXgALFxQj;
		}
		catch (Exception value2)
		{
			W3dgECNQej($"RefreshSheetGroups: {value2}");
			TaskDialog.Show(Strings.Common_Dialog_Error, "Không thể tạo nhóm sheets.");
		}
	}

	private string C7VgGHovVH(ViewSheet viewSheet_0, string? parameterName)
	{
		if (string.IsNullOrEmpty(parameterName))
		{
			return "Tất cả Sheets";
		}
		Parameter parameter = viewSheet_0.LookupParameter(parameterName);
		if (parameter != null)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
			return "<Chưa phân loại>";
		}
		return "<Chưa phân loại>";
	}

	private void c5Kgh3gdHS(object sender, RoutedEventArgs e)
	{
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)header_checkbox).IsChecked == true;
		foreach (sufXj7TayIRAKQSyQdWF item in mpXgALFxQj)
		{
			item.IsSelected = valueOrDefault;
		}
	}

	private void PLfgw9KvHc(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox { DataContext: sufXj7TayIRAKQSyQdWF { IsSelected: var isSelected } dataContext })
		{
			bool valueOrDefault = isSelected == true;
			foreach (XOQ9IeTaOtg0p0MXfd2b sheet in dataContext.Sheets)
			{
				sheet.IsSelected = valueOrDefault;
			}
		}
		y5og60v8qy();
	}

	private void hfQgQ5TXFN(object sender, RoutedEventArgs e)
	{
		if (sender is CheckBox { DataContext: XOQ9IeTaOtg0p0MXfd2b dataContext })
		{
			dataContext.ParentGroup.jhUTaSfp5sN();
		}
		y5og60v8qy();
	}

	private void y5og60v8qy()
	{
		List<XOQ9IeTaOtg0p0MXfd2b> list = mpXgALFxQj.SelectMany((sufXj7TayIRAKQSyQdWF g) => g.Sheets).ToList();
		bool num = list.Count > 0 && list.All((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected);
		bool flag = list.Any((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected);
		if (num)
		{
			((System.Windows.Controls.Primitives.ToggleButton)header_checkbox).IsChecked = true;
		}
		else if (flag)
		{
			((System.Windows.Controls.Primitives.ToggleButton)header_checkbox).IsChecked = null;
		}
		else
		{
			((System.Windows.Controls.Primitives.ToggleButton)header_checkbox).IsChecked = false;
		}
	}

	private void dFvgrwbKKX(object sender, RoutedEventArgs e)
	{
		if (!LrOgY5J8gj)
		{
			Bfvg7dGr1u();
			if (((System.Windows.Controls.Primitives.ToggleButton)numbering_mode_radio).IsChecked == true)
			{
				mqtgIy1dSq();
			}
			else if (((System.Windows.Controls.Primitives.ToggleButton)replace_mode_radio).IsChecked == true)
			{
				Onyg5DM4MI();
			}
		}
	}

	private void SVhgXQqevG(object sender, RoutedEventArgs e)
	{
		if (!LrOgY5J8gj)
		{
			agvgBxQsJ1();
		}
	}

	private void IGPg0flNvP(object sender, SelectionChangedEventArgs e)
	{
		if (!LrOgY5J8gj)
		{
			agvgBxQsJ1();
		}
	}

	private void Udvg2TVTbC(object sender, RoutedEventArgs e)
	{
		if (!LrOgY5J8gj && ((System.Windows.Controls.Primitives.ToggleButton)numbering_mode_radio).IsChecked == true)
		{
			mqtgIy1dSq();
		}
	}

	private void iPggf5dw36(object sender, TextChangedEventArgs e)
	{
		if (!LrOgY5J8gj && ((System.Windows.Controls.Primitives.ToggleButton)numbering_mode_radio).IsChecked == true)
		{
			mqtgIy1dSq();
		}
	}

	private void mqtgIy1dSq()
	{
		Bfvg7dGr1u();
		if (!int.TryParse(((System.Windows.Controls.TextBox)start_number_textbox).Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			result = 1;
		}
		if (!int.TryParse(((System.Windows.Controls.TextBox)length_textbox).Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			result2 = 1;
		}
		result2 = Math.Max(result2, 0);
		string string_ = ((System.Windows.Controls.TextBox)prefix_textbox).Text ?? string.Empty;
		string string_2 = ((System.Windows.Controls.TextBox)suffix_textbox).Text ?? string.Empty;
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)restart_per_group_checkbox).IsChecked == true;
		int int_ = result;
		foreach (sufXj7TayIRAKQSyQdWF item in mpXgALFxQj)
		{
			lrugyvV3hb(item, string_, string_2, ref int_, result, result2, valueOrDefault);
		}
	}

	private void lrugyvV3hb(sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF_0, string string_1, string string_2, ref int int_0, int int_1, int int_2, bool bool_3)
	{
		if (bool_3 && sufXj7TayIRAKQSyQdWF_0.IsLevel1)
		{
			int_0 = int_1;
		}
		foreach (sufXj7TayIRAKQSyQdWF subGroup in sufXj7TayIRAKQSyQdWF_0.SubGroups)
		{
			if (bool_3)
			{
				int_0 = int_1;
			}
			foreach (XOQ9IeTaOtg0p0MXfd2b item in subGroup.Sheets.Where((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected))
			{
				item.NewNumber = wWkgKkMSBw(string_1, string_2, int_0++, int_2);
			}
		}
		foreach (XOQ9IeTaOtg0p0MXfd2b item2 in sufXj7TayIRAKQSyQdWF_0.Sheets.Where((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected))
		{
			item2.NewNumber = wWkgKkMSBw(string_1, string_2, int_0++, int_2);
		}
	}

	private void uRcgS1Ge7W(object sender, RoutedEventArgs e)
	{
		if (!LrOgY5J8gj && ((System.Windows.Controls.Primitives.ToggleButton)replace_mode_radio).IsChecked == true)
		{
			Onyg5DM4MI();
		}
	}

	private void gWbgWPHlm3(object sender, TextChangedEventArgs e)
	{
		if (!LrOgY5J8gj && ((System.Windows.Controls.Primitives.ToggleButton)replace_mode_radio).IsChecked == true)
		{
			Onyg5DM4MI();
		}
	}

	private void qHng8GySTU(object sender, SelectionChangedEventArgs e)
	{
		if (!LrOgY5J8gj && ((System.Windows.Controls.Primitives.ToggleButton)replace_mode_radio).IsChecked == true)
		{
			Onyg5DM4MI();
		}
	}

	private void Onyg5DM4MI()
	{
		nwkgq4d7g1();
		string text = ((System.Windows.Controls.TextBox)find_textbox).Text ?? string.Empty;
		string string_ = ((System.Windows.Controls.TextBox)replace_textbox).Text ?? string.Empty;
		bool bool_ = ((Selector)replace_target_combobox).SelectedIndex == 0;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		foreach (sufXj7TayIRAKQSyQdWF item in mpXgALFxQj)
		{
			IsTgu5w2tR(item, text, string_, bool_);
		}
	}

	private void IsTgu5w2tR(sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF_0, string string_1, string string_2, bool bool_3)
	{
		foreach (sufXj7TayIRAKQSyQdWF subGroup in sufXj7TayIRAKQSyQdWF_0.SubGroups)
		{
			foreach (XOQ9IeTaOtg0p0MXfd2b item in subGroup.Sheets.Where((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected))
			{
				r40g1pPLH6(item, string_1, string_2, bool_3);
			}
		}
		foreach (XOQ9IeTaOtg0p0MXfd2b item2 in sufXj7TayIRAKQSyQdWF_0.Sheets.Where((XOQ9IeTaOtg0p0MXfd2b s) => s.IsSelected))
		{
			r40g1pPLH6(item2, string_1, string_2, bool_3);
		}
	}

	private void r40g1pPLH6(XOQ9IeTaOtg0p0MXfd2b xoq9IeTaOtg0p0MXfd2b_0, string string_1, string string_2, bool bool_3)
	{
		if (!bool_3)
		{
			xoq9IeTaOtg0p0MXfd2b_0.NewName = (xoq9IeTaOtg0p0MXfd2b_0.Name ?? string.Empty).Replace(string_1, string_2);
		}
		else
		{
			xoq9IeTaOtg0p0MXfd2b_0.NewNumber = (xoq9IeTaOtg0p0MXfd2b_0.Number ?? string.Empty).Replace(string_1, string_2);
		}
	}

	private void Bfvg7dGr1u()
	{
		foreach (sufXj7TayIRAKQSyQdWF item in mpXgALFxQj)
		{
			IlcgOHIhFN(item);
		}
	}

	private void IlcgOHIhFN(sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF_0)
	{
		foreach (sufXj7TayIRAKQSyQdWF subGroup in sufXj7TayIRAKQSyQdWF_0.SubGroups)
		{
			foreach (XOQ9IeTaOtg0p0MXfd2b sheet in subGroup.Sheets)
			{
				sheet.NewNumber = string.Empty;
				sheet.NewName = string.Empty;
			}
		}
		foreach (XOQ9IeTaOtg0p0MXfd2b sheet2 in sufXj7TayIRAKQSyQdWF_0.Sheets)
		{
			sheet2.NewNumber = string.Empty;
			sheet2.NewName = string.Empty;
		}
	}

	private void nwkgq4d7g1()
	{
		bool bool_ = ((Selector)replace_target_combobox).SelectedIndex == 0;
		foreach (sufXj7TayIRAKQSyQdWF item in mpXgALFxQj)
		{
			zZIggG884W(item, bool_);
		}
	}

	private void zZIggG884W(sufXj7TayIRAKQSyQdWF sufXj7TayIRAKQSyQdWF_0, bool bool_3)
	{
		foreach (sufXj7TayIRAKQSyQdWF subGroup in sufXj7TayIRAKQSyQdWF_0.SubGroups)
		{
			foreach (XOQ9IeTaOtg0p0MXfd2b sheet in subGroup.Sheets)
			{
				if (!bool_3)
				{
					sheet.NewName = string.Empty;
				}
				else
				{
					sheet.NewNumber = string.Empty;
				}
			}
		}
		foreach (XOQ9IeTaOtg0p0MXfd2b sheet2 in sufXj7TayIRAKQSyQdWF_0.Sheets)
		{
			if (bool_3)
			{
				sheet2.NewNumber = string.Empty;
			}
			else
			{
				sheet2.NewName = string.Empty;
			}
		}
	}

	private void eNbgaIZHc5(object sender, RoutedEventArgs e)
	{
		List<XOQ9IeTaOtg0p0MXfd2b> list = (from s in mpXgALFxQj.SelectMany((sufXj7TayIRAKQSyQdWF g) => g.Sheets.Concat(g.SubGroups.SelectMany((sufXj7TayIRAKQSyQdWF sg) => sg.Sheets)))
			where !string.IsNullOrEmpty(s.NewNumber) || !string.IsNullOrEmpty(s.NewName)
			select s).ToList();
		if (list.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Không có thay đổi nào để áp dụng. Vui lòng tạo xem trước trước.");
			return;
		}
		Transaction transaction = new Transaction(XR1gojOIrZ, "Cập nhật số hiệu và tên Sheet");
		try
		{
			transaction.Start();
			foreach (XOQ9IeTaOtg0p0MXfd2b item in list)
			{
				if (!string.IsNullOrEmpty(item.NewNumber))
				{
					Parameter parameter = ((Element)item.Sheet).get_Parameter(BuiltInParameter.SHEET_NUMBER);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(item.NewNumber);
					}
				}
				if (!string.IsNullOrEmpty(item.NewName))
				{
					Parameter parameter2 = ((Element)item.Sheet).get_Parameter(BuiltInParameter.SHEET_NAME);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(item.NewName);
					}
				}
			}
			transaction.Commit();
			DialogResult = true;
			Close();
			TaskDialog.Show(Strings.Common_Dialog_Completed, $"Đã cập nhật thành công {list.Count} sheets.");
		}
		catch (Exception value)
		{
			if (transaction.HasStarted())
			{
				transaction.RollBack();
			}
			W3dgECNQej($"ApplyButton_Click: {value}");
			TaskDialog.Show(Strings.Common_Dialog_Error, "Có lỗi xảy ra khi áp dụng thay đổi.");
		}
	}

	private static string wWkgKkMSBw(string string_1, string string_2, int int_0, int int_1)
	{
		string text = ((int_1 <= 0) ? "G" : ("D" + int_1.ToString(CultureInfo.InvariantCulture)));
		string text2 = int_0.ToString(text, CultureInfo.InvariantCulture);
		return string_1 + text2 + string_2;
	}

	private void W3dgECNQej(string string_1)
	{
		try
		{
			File.AppendAllText(DE5gktUFi0, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}{Environment.NewLine}");
		}
		catch
		{
		}
	}


	internal static bool gnZSEPhOtPvwWQtvoNBB()
	{
		return uaoZ7MhOppUflfCSgkIM == null;
	}
}
