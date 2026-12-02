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
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Numbering.SheetNumbering;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SheetNumberingWindow : BaseWindow, IComponentConnector
{
	private struct wtdivtToD6lhqbnYmrXn(Element element_1, string string_1)
	{
		[CompilerGenerated]
		private readonly Element OqQTobgn162 = element_1;

		[CompilerGenerated]
		private readonly string WVeTovNUFZg = string_1;

		internal static object yAQ2sfrQSwFVLq0Mhf5e;

		public readonly Element Element
		{
			[CompilerGenerated]
			get
			{
				return OqQTobgn162;
			}
		}

		public readonly string Value
		{
			[CompilerGenerated]
			get
			{
				return WVeTovNUFZg;
			}
		}

		public ElementId ElementId => Element.Id;

		internal static bool wgNvxirQWqVpENv87mJ4()
		{
			return yAQ2sfrQSwFVLq0Mhf5e == null;
		}
	}

	private readonly UIApplication RtOALqrUpx;

	private readonly UIDocument IXQACshNSS;

	private readonly Document nsmAiHyt84;

	private readonly string CiAAeQcbgg;

	private bool B88AlbC0YK;

	[CompilerGenerated]
	private ObservableCollection<SheetNumberingItem> G7qAMuFDiU;

	private bool wrPA99BkOR;

	internal static object SSLl7YhqYudrlAf14XBu;

	public ObservableCollection<SheetNumberingItem> SheetRows
	{
		[CompilerGenerated]
		get
		{
			return G7qAMuFDiU;
		}
		[CompilerGenerated]
		set
		{
			G7qAMuFDiU = value;
		}
	}

	public SheetNumberingWindow(UIApplication uiapplication_1)
	{
		RtOALqrUpx = uiapplication_1;
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		if (activeUIDocument != null)
		{
			IXQACshNSS = activeUIDocument;
			nsmAiHyt84 = IXQACshNSS.Document;
			InitializeComponent();
			CiAAeQcbgg = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? AppContext.BaseDirectory, "SheetNumbering_error_log.txt");
			lpEAsHcK2t();
			if (!HXTkqWV0TI())
			{
				DialogResult = false;
				Close();
			}
			else
			{
				hBEkgr35Up();
			}
			return;
		}
		throw new InvalidOperationException("ActiveUIDocument is null.");
	}

	private bool HXTkqWV0TI()
	{
		if (nsmAiHyt84.ActiveView is ViewSchedule)
		{
			return true;
		}
		TaskDialog.Show("Error", "Please open a sheet schedule before running this tool.");
		return false;
	}

	private void hBEkgr35Up()
	{
		B88AlbC0YK = true;
		ViewSchedule viewSchedule_ = (ViewSchedule)nsmAiHyt84.ActiveView;
		List<Element> list = S2ok4WWVZP(viewSchedule_);
		if (list.Count == 0)
		{
			((UIElement)ok_button).IsEnabled = false;
			TaskDialog.Show("Notice", "The current schedule does not contain any sheets.");
			Close();
			return;
		}
		Element element = list[0];
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		SortedSet<string> sortedSet2 = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (Parameter parameter in element.Parameters)
		{
			string text = parameter.Definition?.Name;
			if (text != null)
			{
				sortedSet2.Add(text);
				if (!parameter.IsReadOnly)
				{
					sortedSet.Add(text);
				}
			}
		}
		((ItemsControl)param_name_combobox).ItemsSource = new ObservableCollection<string>(sortedSet);
		((ItemsControl)sort_param_combobox).ItemsSource = new ObservableCollection<string>(sortedSet2);
		if (sortedSet.Contains("STT"))
		{
			((Selector)param_name_combobox).SelectedItem = "STT";
		}
		else if (((ItemsControl)param_name_combobox).Items.Count > 0)
		{
			((Selector)param_name_combobox).SelectedIndex = 0;
		}
		if (!sortedSet2.Contains("Sheet Number"))
		{
			if (((ItemsControl)sort_param_combobox).Items.Count > 0)
			{
				((Selector)sort_param_combobox).SelectedIndex = 0;
			}
		}
		else
		{
			((Selector)sort_param_combobox).SelectedItem = "Sheet Number";
		}
		B88AlbC0YK = false;
		hxLkEU2A2s();
	}

	private void bgvka3Lg5X(object sender, RoutedEventArgs e)
	{
		if (!B88AlbC0YK)
		{
			hxLkEU2A2s();
		}
	}

	private void Ns8kK6gLeo(object sender, SelectionChangedEventArgs e)
	{
		if (!B88AlbC0YK)
		{
			hxLkEU2A2s();
		}
	}

	private void hxLkEU2A2s()
	{
		try
		{
			ViewSchedule viewSchedule_ = (ViewSchedule)nsmAiHyt84.ActiveView;
			List<Element> list = S2ok4WWVZP(viewSchedule_);
			if (list.Count == 0)
			{
				return;
			}
			if (((System.Windows.Controls.Primitives.ToggleButton)sort_checkbox).IsChecked == true)
			{
				object selectedItem = ((Selector)sort_param_combobox).SelectedItem;
				string F19ToGma54X = selectedItem as string;
				if (F19ToGma54X != null && !string.IsNullOrWhiteSpace(F19ToGma54X))
				{
					try
					{
						list = list.OrderBy((Element el) => GWkAV9btEL(el.LookupParameter(F19ToGma54X))).ToList();
					}
					catch (Exception value)
					{
						gFxAHVHmFi($"Sorting failed: {value}");
					}
				}
			}
			List<wtdivtToD6lhqbnYmrXn> list_;
			if (((System.Windows.Controls.Primitives.ToggleButton)rb_group).IsChecked != true)
			{
				list_ = cNFkFRq0cf(list);
			}
			else if (!ActkYZRJKs(viewSchedule_, list, out list_))
			{
				list_ = cNFkFRq0cf(list);
			}
			ObservableCollection<SheetNumberingItem> observableCollection = new ObservableCollection<SheetNumberingItem>();
			for (int num = 0; num < list.Count; num++)
			{
				string string_ = ((num >= list_.Count) ? (num + 1).ToString() : list_[num].Value);
				observableCollection.Add(new SheetNumberingItem(list[num], string_));
			}
			SheetRows = observableCollection;
			((ItemsControl)SheetExcelGrid).ItemsSource = SheetRows;
		}
		catch (Exception value2)
		{
			gFxAHVHmFi($"RefreshPreviewGrid failed: {value2}");
		}
	}

	private List<Element> S2ok4WWVZP(ViewSchedule viewSchedule_0)
	{
		List<Element> list = new List<Element>();
		IList<Element> collection = new FilteredElementCollector(nsmAiHyt84, viewSchedule_0.Id).WhereElementIsNotElementType().ToElements();
		list.AddRange(collection);
		if (viewSchedule_0.Definition.IncludeLinkedFiles)
		{
			foreach (RevitLinkInstance item in new FilteredElementCollector(nsmAiHyt84).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>())
			{
				try
				{
					Document linkDocument = item.GetLinkDocument();
					if (linkDocument != null)
					{
						IList<Element> collection2 = new FilteredElementCollector(linkDocument).OfCategory(BuiltInCategory.OST_Sheets).WhereElementIsNotElementType().ToElements();
						list.AddRange(collection2);
					}
				}
				catch (Exception ex)
				{
					gFxAHVHmFi("Failed to access link '" + item.Name + "': " + ex.Message);
				}
			}
		}
		return list;
	}

	private void cSokob4VBN(object sender, RoutedEventArgs e)
	{
		try
		{
			if (((Selector)param_name_combobox).SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
			{
				if (SheetRows == null || SheetRows.Count == 0)
				{
					Close();
					return;
				}
				SheetFormulaEvaluator sheetFormulaEvaluator = new SheetFormulaEvaluator();
				List<wtdivtToD6lhqbnYmrXn> list = new List<wtdivtToD6lhqbnYmrXn>();
				foreach (SheetNumberingItem sheetRow in SheetRows)
				{
					string valueToFill = sheetRow.ValueToFill;
					string string_ = valueToFill;
					if (!string.IsNullOrEmpty(valueToFill) && valueToFill.StartsWith("="))
					{
						object obj = sheetFormulaEvaluator.Evaluate(valueToFill, sheetRow, nsmAiHyt84, (string string_2) =>
						{
							int num = RyNkk0iJWN(string_2);
							if (num >= 0 && num < SheetRows.Count)
							{
								string valueToFill2 = SheetRows[num].ValueToFill;
								if (!string.IsNullOrEmpty(valueToFill2) && !valueToFill2.StartsWith("="))
								{
									if (double.TryParse(valueToFill2, out var result))
									{
										return result;
									}
									return valueToFill2;
								}
							}
							return 0.0;
						});
						if (!(obj is double d))
						{
							if (obj != null)
							{
								string_ = obj.ToString();
							}
						}
						else if (!double.IsNaN(d))
						{
							string_ = d.ToString(CultureInfo.InvariantCulture);
						}
					}
					list.Add(new wtdivtToD6lhqbnYmrXn(sheetRow.Element, string_));
				}
				int value = BX0kdPO4yO(list, text);
				DialogResult = true;
				Close();
				TaskDialog.Show("Completed", $"Updated {value} sheet(s).");
			}
			else
			{
				TaskDialog.Show("Warning", "Select a parameter to populate.");
			}
		}
		catch (Exception ex)
		{
			gFxAHVHmFi(ex.ToString());
			TaskDialog.Show("Fatal Error", "An unexpected error occurred. Please review SheetNumbering_error_log.txt.");
			Close();
		}
	}

	private int RyNkk0iJWN(string string_1)
	{
		Match match = Regex.Match(string_1, "\\d+$");
		if (!match.Success || !int.TryParse(match.Value, out var result))
		{
			return -1;
		}
		return result - 1;
	}

	private void ni8kA5nDcg(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private List<wtdivtToD6lhqbnYmrXn> cNFkFRq0cf(IReadOnlyList<Element> ireadOnlyList_0)
	{
		List<wtdivtToD6lhqbnYmrXn> list = new List<wtdivtToD6lhqbnYmrXn>(ireadOnlyList_0.Count);
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			string string_ = (i + 1).ToString(CultureInfo.InvariantCulture);
			list.Add(new wtdivtToD6lhqbnYmrXn(ireadOnlyList_0[i], string_));
		}
		return list;
	}

	private bool ActkYZRJKs(ViewSchedule viewSchedule_0, List<Element> list_0, out List<wtdivtToD6lhqbnYmrXn> list_1)
	{
		list_1 = new List<wtdivtToD6lhqbnYmrXn>();
		IList<ScheduleSortGroupField> sortGroupFields = viewSchedule_0.Definition.GetSortGroupFields();
		if (sortGroupFields == null || sortGroupFields.Count == 0)
		{
			TaskDialog.Show("Error", "The schedule does not have grouping configured.");
			return false;
		}
		ScheduleFieldId fieldId = sortGroupFields[0].FieldId;
		string lgoTowwVEWD = null;
		for (int i = 0; i < viewSchedule_0.Definition.GetFieldCount(); i++)
		{
			ScheduleField field = viewSchedule_0.Definition.GetField(i);
			if (field.FieldId?.XtDnA4tf2qx() == fieldId.XtDnA4tf2qx())
			{
				ElementId parameterId = field.ParameterId;
				if (!(parameterId != null) || !(parameterId != ElementId.InvalidElementId))
				{
					lgoTowwVEWD = field.GetName();
				}
				else
				{
					lgoTowwVEWD = nsmAiHyt84.GetElement(parameterId)?.Name;
				}
				break;
			}
		}
		if (!string.IsNullOrWhiteSpace(lgoTowwVEWD))
		{
			List<Element> list = list_0.OrderBy((Element el) => DEmAnrSpQn(el.LookupParameter(lgoTowwVEWD))).ToList();
			string b = null;
			int num = 1;
			foreach (Element item in list)
			{
				string text = DEmAnrSpQn(item.LookupParameter(lgoTowwVEWD));
				if (!string.Equals(text, b, StringComparison.Ordinal))
				{
					num = 1;
					b = text;
				}
				list_1.Add(new wtdivtToD6lhqbnYmrXn(item, num.ToString(CultureInfo.InvariantCulture)));
				num++;
			}
			return true;
		}
		TaskDialog.Show("Error", "Unable to determine the group parameter.");
		return false;
	}

	private int BX0kdPO4yO(List<wtdivtToD6lhqbnYmrXn> list_0, string string_1)
	{
		if (list_0.Count != 0)
		{
			string pbrToXFRmjq = nsmAiHyt84.PathName;
			if (string.IsNullOrEmpty(pbrToXFRmjq))
			{
				pbrToXFRmjq = nsmAiHyt84.Title;
			}
			Dictionary<string, List<wtdivtToD6lhqbnYmrXn>> dictionary = (from t in list_0
				group t by TFbktLgGvE(t.Element.Document)).ToDictionary((IGrouping<string, wtdivtToD6lhqbnYmrXn> g) => g.Key, (IGrouping<string, wtdivtToD6lhqbnYmrXn> g) => g.ToList(), StringComparer.OrdinalIgnoreCase);
			Dictionary<string, RevitLinkInstance> dictionary2 = (from li in new FilteredElementCollector(nsmAiHyt84).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>().ToList()
				select (Instance: li, LinkDoc: li.GetLinkDocument()) into pair
				where pair.LinkDoc != null
				select pair).ToDictionary(((RevitLinkInstance Instance, Document LinkDoc) pair) => hW7kzW8sqb(pair.LinkDoc), ((RevitLinkInstance Instance, Document LinkDoc) pair) => pair.Instance, StringComparer.OrdinalIgnoreCase);
			List<string> list = new List<string>();
			int num = 0;
			if (dictionary.Keys.Any((string path) => !string.Equals(path, pbrToXFRmjq, StringComparison.OrdinalIgnoreCase)))
			{
				TaskDialog.Show("Notice", "Linked models will be opened, modified, saved, and then reloaded. This may take a moment.");
			}
			foreach (KeyValuePair<string, List<wtdivtToD6lhqbnYmrXn>> item in dictionary)
			{
				string key = item.Key;
				List<wtdivtToD6lhqbnYmrXn> value = item.Value;
				bool flag = string.Equals(key, pbrToXFRmjq, StringComparison.OrdinalIgnoreCase);
				Document document = null;
				try
				{
					document = ((!flag) ? E2PkpMAHNQ(key) : nsmAiHyt84);
					if (document != null)
					{
						using (Transaction transaction = new Transaction(document, "Renumber Schedule"))
						{
							transaction.Start();
							foreach (wtdivtToD6lhqbnYmrXn item2 in value)
							{
								Element element = document.GetElement(item2.ElementId);
								if (element != null)
								{
									Parameter parameter = element.LookupParameter(string_1);
									if (parameter != null && !parameter.IsReadOnly)
									{
										parameter.Set(item2.Value);
										num++;
									}
								}
							}
							transaction.Commit();
						}
						if (!flag)
						{
							document.Close(saveModified: true);
							list.Add(key);
						}
					}
					else
					{
						gFxAHVHmFi("Unable to open document '" + key + "'.");
					}
				}
				catch (Exception value2)
				{
					gFxAHVHmFi($"Failed to process '{key}': {value2}");
					if (!flag)
					{
						document?.Close(saveModified: false);
					}
				}
			}
			if (list.Count > 0)
			{
				TaskDialog.Show("Notice", "Reloading linked models with updated numbering...");
				foreach (string item3 in list)
				{
					if (dictionary2.TryGetValue(item3, out var value3))
					{
						try
						{
							(nsmAiHyt84.GetElement(value3.GetTypeId()) as RevitLinkType)?.Reload();
						}
						catch (Exception ex)
						{
							gFxAHVHmFi("Failed to reload link '" + value3.Name + "': " + ex.Message);
						}
					}
				}
			}
			return num;
		}
		return 0;
	}

	private Document? E2PkpMAHNQ(string string_1)
	{
		try
		{
			return RtOALqrUpx.Application.OpenDocumentFile(string_1);
		}
		catch (Exception ex)
		{
			gFxAHVHmFi("OpenDocumentFile failed for '" + string_1 + "': " + ex.Message);
			return null;
		}
	}

	private string TFbktLgGvE(Document document_1)
	{
		string text = hW7kzW8sqb(document_1);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return document_1.Title;
	}

	private static string hW7kzW8sqb(Document document_1)
	{
		if (document_1.IsWorkshared)
		{
			return ModelPathUtils.ConvertModelPathToUserVisiblePath(document_1.GetWorksharingCentralModelPath());
		}
		return document_1.PathName;
	}

	private static IComparable GWkAV9btEL(Parameter? parameter)
	{
		if (parameter == null || !parameter.HasValue)
		{
			return string.Empty;
		}
		return parameter.StorageType switch
		{
			StorageType.Integer => (IComparable)parameter.AsInteger(), 
			StorageType.ElementId => parameter.AsElementId()?.bqynAg4Pog4() ?? int.MinValue, 
			StorageType.Double => parameter.AsDouble(), 
			StorageType.String => parameter.AsString() ?? string.Empty, 
			_ => string.Empty, 
		};
	}

	private static string DEmAnrSpQn(Parameter? parameter)
	{
		if (parameter == null || !parameter.HasValue)
		{
			return string.Empty;
		}
		object obj;
		switch (parameter.StorageType)
		{
		case StorageType.ElementId:
		{
			ElementId elementId = parameter.AsElementId();
			if ((object)elementId != null)
			{
				obj = elementId.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture);
				if (obj != null)
				{
					goto IL_0035;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0035;
		}
		case StorageType.Double:
			return parameter.AsDouble().ToString(CultureInfo.InvariantCulture);
		default:
			return string.Empty;
		case StorageType.Integer:
			return parameter.AsInteger().ToString(CultureInfo.InvariantCulture);
		case StorageType.String:
			{
				return parameter.AsString() ?? string.Empty;
			}
			IL_0035:
			return (string)obj;
		}
	}

	private void lpEAsHcK2t()
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(CiAAeQcbgg) ?? AppContext.BaseDirectory);
			if (!File.Exists(CiAAeQcbgg))
			{
				File.WriteAllText(CiAAeQcbgg, "Sheet schedule numbering log\n================================\n");
			}
		}
		catch
		{
		}
	}

	private void gFxAHVHmFi(string string_1)
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter(CiAAeQcbgg, append: true);
			streamWriter.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_1}");
		}
		catch
		{
		}
	}


	[CompilerGenerated]
	private object TZnAUWflTV(string string_1)
	{
		int num = RyNkk0iJWN(string_1);
		if (num >= 0 && num < SheetRows.Count)
		{
			string valueToFill = SheetRows[num].ValueToFill;
			if (!string.IsNullOrEmpty(valueToFill) && !valueToFill.StartsWith("="))
			{
				if (double.TryParse(valueToFill, out var result))
				{
					return result;
				}
				return valueToFill;
			}
		}
		return 0.0;
	}

	internal static bool jXcX1fhqdtikER9mh6q1()
	{
		return SSLl7YhqYudrlAf14XBu == null;
	}
}
