using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class AssignConstructionCodeWindow : BaseWindow, IComponentConnector
{
	private sealed class h2eNRQTpp2cUxeBxbFTg
	{
		[CompilerGenerated]
		private readonly string vjLTptCZtjN;

		[CompilerGenerated]
		private readonly BuiltInCategory oPsTpzHQH7m;

		internal static object BgnZORrfY72Kv5KM4YNJ;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return vjLTptCZtjN;
			}
		}

		public BuiltInCategory BuiltInCategory
		{
			[CompilerGenerated]
			get
			{
				return oPsTpzHQH7m;
			}
		}

		public h2eNRQTpp2cUxeBxbFTg(string string_1, BuiltInCategory builtInCategory_1)
		{
			vjLTptCZtjN = string_1;
			oPsTpzHQH7m = builtInCategory_1;
		}

		internal static bool FlEeBOrfd7SoIgujVcSt()
		{
			return BgnZORrfY72Kv5KM4YNJ == null;
		}
	}

	private sealed class y7Ft7HTtVi4mBCdfcLIJ : INotifyPropertyChanged
	{
		private readonly Dictionary<string, string> HOpTtih0HDF = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private string KxpTteqONvJ = string.Empty;

		private string yMLTtlUD91M = string.Empty;

		private string LDcTtM3D3o7 = string.Empty;

		private string oRWTt96SGSV = "N/A";

		[CompilerGenerated]
		private readonly Element AQLTtxfdl5m;

		[CompilerGenerated]
		private readonly string WT3TtmTw2OB;

		[CompilerGenerated]
		private string d5XTtjlpGbN;

		[CompilerGenerated]
		private string HRETtNxuFfB;

		internal static object wWyhVRrftUDGUWUfY693;

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return AQLTtxfdl5m;
			}
		}

		public string IdText
		{
			[CompilerGenerated]
			get
			{
				return WT3TtmTw2OB;
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return d5XTtjlpGbN;
			}
			[CompilerGenerated]
			private set
			{
				d5XTtjlpGbN = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return HRETtNxuFfB;
			}
			[CompilerGenerated]
			private set
			{
				HRETtNxuFfB = value;
			}
		}

		public string TypeName
		{
			get
			{
				return oRWTt96SGSV;
			}
			private set
			{
				if (!string.Equals(oRWTt96SGSV, value, StringComparison.Ordinal))
				{
					oRWTt96SGSV = value ?? "N/A";
					HOpTtih0HDF["Type Name"] = oRWTt96SGSV;
					yjRTtCL4Dgp("TypeName");
				}
			}
		}

		public string MaHieu
		{
			get
			{
				return KxpTteqONvJ;
			}
			set
			{
				string text = value ?? string.Empty;
				if (!string.Equals(KxpTteqONvJ, text, StringComparison.Ordinal))
				{
					KxpTteqONvJ = text;
					HOpTtih0HDF["MaHieu_UI"] = text;
					yjRTtCL4Dgp("MaHieu");
				}
			}
		}

		public string TenCongTac
		{
			get
			{
				return yMLTtlUD91M;
			}
			set
			{
				string text = value ?? string.Empty;
				if (!string.Equals(yMLTtlUD91M, text, StringComparison.Ordinal))
				{
					yMLTtlUD91M = text;
					HOpTtih0HDF["TenCongTac_UI"] = text;
					yjRTtCL4Dgp("TenCongTac");
				}
			}
		}

		public string DonVi
		{
			get
			{
				return LDcTtM3D3o7;
			}
			set
			{
				string text = value ?? string.Empty;
				if (!string.Equals(LDcTtM3D3o7, text, StringComparison.Ordinal))
				{
					LDcTtM3D3o7 = text;
					HOpTtih0HDF["DonVi_UI"] = text;
					yjRTtCL4Dgp("DonVi");
				}
			}
		}

		public IDictionary<string, string> AllParams => HOpTtih0HDF;

		public event PropertyChangedEventHandler? PropertyChanged;

		public y7Ft7HTtVi4mBCdfcLIJ(Element element_1)
		{
			AQLTtxfdl5m = element_1 ?? throw new ArgumentNullException("element");
			Category category = element_1.Category;
			object obj;
			if (category == null)
			{
				obj = null;
			}
			else
			{
				obj = category.Name;
				if (obj != null)
				{
					goto IL_0077;
				}
			}
			obj = "N/A";
			goto IL_0077;
			IL_0077:
			Category = (string)obj;
			Mark = "---";
			WT3TtmTw2OB = element_1.Id.Value.ToString();
			MTYTtnFOSfG();
			jjATtHb3MSv();
		}

		private void MTYTtnFOSfG()
		{
			try
			{
				HOpTtih0HDF["Category"] = Category;
			}
			catch
			{
				Category = "Lỗi Category";
				HOpTtih0HDF["Category"] = Category;
			}
			try
			{
				Parameter parameter = Element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				if (parameter == null || !parameter.HasValue)
				{
					Mark = "---";
				}
				else
				{
					Mark = parameter.AsString() ?? "---";
				}
			}
			catch
			{
				Mark = "Lỗi Mark";
			}
			HOpTtih0HDF["Mark"] = Mark;
			TypeName = w8WTtspo9s5();
		}

		private string w8WTtspo9s5()
		{
			try
			{
				Element element = Element.Document.GetElement(Element.GetTypeId());
				if (element == null)
				{
					return "N/A";
				}
				Parameter parameter = element.get_Parameter(BuiltInParameter.SYMBOL_NAME_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
				}
				return element.Name ?? "N/A";
			}
			catch
			{
				return "Lỗi Type";
			}
		}

		private void jjATtHb3MSv()
		{
			try
			{
				foreach (Parameter parameter in Element.Parameters)
				{
					KLITtU5WR4T(parameter);
				}
			}
			catch
			{
			}
			try
			{
				Element element = Element.Document.GetElement(Element.GetTypeId());
				if (element == null)
				{
					return;
				}
				foreach (Parameter parameter2 in element.Parameters)
				{
					KLITtU5WR4T(parameter2);
				}
			}
			catch
			{
			}
		}

		private void KLITtU5WR4T(Parameter parameter_0)
		{
			if (parameter_0?.Definition == null)
			{
				return;
			}
			string name = parameter_0.Definition.Name;
			if (!string.IsNullOrWhiteSpace(name) && !HOpTtih0HDF.ContainsKey(name))
			{
				try
				{
					HOpTtih0HDF[name] = NiwTtLwEKpG(parameter_0);
				}
				catch
				{
					HOpTtih0HDF[name] = "Lỗi giá trị";
				}
			}
		}

		public string NiwTtLwEKpG(Parameter parameter_0)
		{
			if (parameter_0.StorageType != StorageType.String)
			{
				if (parameter_0.StorageType != StorageType.Integer)
				{
					if (parameter_0.StorageType != StorageType.Double)
					{
						if (parameter_0.StorageType != StorageType.ElementId)
						{
							return string.Empty;
						}
						ElementId elementId = parameter_0.AsElementId();
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							Element element = Element.Document.GetElement(elementId);
							if (element != null)
							{
								return element.Name ?? elementId.Value.ToString();
							}
							return elementId.Value.ToString();
						}
						return "None";
					}
					return Math.Round(parameter_0.AsDouble(), 3).ToString();
				}
				return parameter_0.AsInteger().ToString();
			}
			return parameter_0.AsString() ?? string.Empty;
		}

		private void yjRTtCL4Dgp(string string_7)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_7));
		}

		internal static bool gXycRurfzVKDB6jaCy1p()
		{
			return wWyhVRrftUDGUWUfY693 == null;
		}
	}

	private readonly UIApplication mUAncdXFSeR;

	private readonly UIDocument VTfncpLe8yr;

	private readonly Document S63nct6jy3m;

	private readonly AssignConstructionCodeHandler ahenczeptt1;

	private readonly ExternalEvent NgxnTVBhVhQ;

	private readonly ObservableCollection<h2eNRQTpp2cUxeBxbFTg> gXrnTnBbx9A = new ObservableCollection<h2eNRQTpp2cUxeBxbFTg>();

	private readonly ObservableCollection<y7Ft7HTtVi4mBCdfcLIJ> eEnnTsWmP24 = new ObservableCollection<y7Ft7HTtVi4mBCdfcLIJ>();

	private readonly DinhMucDataService KytnTHK9UY5;

	private readonly string YHynTUXCYlm;

	private bool idcnTLpPR9l;

	internal static object TvR0JqhKfMud82rB3AIR;

	public AssignConstructionCodeWindow(UIApplication uiapplication_1, AssignConstructionCodeHandler assignConstructionCodeHandler_0, ExternalEvent externalEvent_1)
	{
		mUAncdXFSeR = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		ahenczeptt1 = assignConstructionCodeHandler_0 ?? throw new ArgumentNullException("handler");
		NgxnTVBhVhQ = externalEvent_1 ?? throw new ArgumentNullException("externalEvent");
		VTfncpLe8yr = mUAncdXFSeR.ActiveUIDocument ?? throw new InvalidOperationException(Strings.Common_Msg_NoRevitDocOpen);
		S63nct6jy3m = VTfncpLe8yr.Document;
		KytnTHK9UY5 = DinhMucDataService.Instance;
		InitializeComponent();
		YHynTUXCYlm = Path.Combine(Path.GetTempPath(), "HtStructural_GanMaDinhMuc.log");
		((ItemsControl)CategoryListBox).ItemsSource = gXrnTnBbx9A;
		((ItemsControl)ElementsDataGrid).ItemsSource = eEnnTsWmP24;
		((ItemsControl)SearchResultsDataGrid).ItemsSource = KytnTHK9UY5.AllItems;
		CsvStatusTextBlock.Text = KytnTHK9UY5.Status;
		((ButtonBase)LoadElementsButton).Click += JWvncBQ6p1r;
		((ButtonBase)ApplyChangesButton).Click += e2qncXixdFc;
		((ButtonBase)LoadSharedParamsButton).Click += w0tncO2sUEU;
		((ButtonBase)AdminButton).Click += QVuncq4mMOY;
		((Selector)GroupParam1ComboBox).SelectionChanged += qtJnc6JFWKI;
		((Selector)GroupParam2ComboBox).SelectionChanged += qtJnc6JFWKI;
		((UIElement)SearchTextBox).GotFocus += A4FncfBZ7xg;
		((UIElement)SearchTextBox).LostFocus += nuPncInjncM;
		((TextBoxBase)SearchTextBox).TextChanged += a9tncy1qKOb;
		((System.Windows.Controls.TextBox)SearchTextBox).Text = "Gõ để tra cứu...";
		((System.Windows.Controls.Control)SearchTextBox).Foreground = Brushes.Gray;
		((DataGrid)SearchResultsDataGrid).ClipboardCopyMode = DataGridClipboardCopyMode.None;
		CommandManager.AddPreviewExecutedHandler((UIElement)SearchResultsDataGrid, OYOncbxnZHt);
		zs6nc1BalKS();
		Roxnc7H6xBL();
		((Selector)CategoryListBox).SelectionChanged += SHEncvULRff;
	}

	private void OYOncbxnZHt(object sender, ExecutedRoutedEventArgs e)
	{
		if (e.Command != ApplicationCommands.Copy && e.Command != ApplicationCommands.Cut && e.Command != ApplicationCommands.SelectAll)
		{
			return;
		}
		object originalSource = e.OriginalSource;
		DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
		while (true)
		{
			if (val != null)
			{
				if (val == SearchResultsDataGrid)
				{
					break;
				}
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			return;
		}
		e.Handled = true;
	}

	private void SHEncvULRff(object sender, SelectionChangedEventArgs e)
	{
		if (((ListBox)CategoryListBox).SelectedItems.Count > 0)
		{
			PZtncGNmiVT();
		}
	}

	private void JWvncBQ6p1r(object sender, RoutedEventArgs e)
	{
		PZtncGNmiVT();
	}

	private void PZtncGNmiVT()
	{
		if (((ListBox)CategoryListBox).SelectedItems.Count == 0)
		{
			return;
		}
		try
		{
			List<BuiltInCategory> list = (from x in ((ListBox)CategoryListBox).SelectedItems.OfType<h2eNRQTpp2cUxeBxbFTg>()
				select x.BuiltInCategory).ToList();
			if (list.Count == 0)
			{
				return;
			}
			ElementMulticategoryFilter filter = new ElementMulticategoryFilter(list);
			List<Element> list2 = new FilteredElementCollector(S63nct6jy3m, S63nct6jy3m.ActiveView.Id).WherePasses(filter).WhereElementIsNotElementType().ToList();
			eEnnTsWmP24.Clear();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Category", "Mark", "Type Name" };
			foreach (Element item in list2)
			{
				y7Ft7HTtVi4mBCdfcLIJ y7Ft7HTtVi4mBCdfcLIJ2 = new y7Ft7HTtVi4mBCdfcLIJ(item);
				eEnnTsWmP24.Add(y7Ft7HTtVi4mBCdfcLIJ2);
				foreach (string key in y7Ft7HTtVi4mBCdfcLIJ2.AllParams.Keys)
				{
					hashSet.Add(key);
				}
			}
			OPwnchwh9xA(hashSet);
			foreach (y7Ft7HTtVi4mBCdfcLIJ item2 in eEnnTsWmP24)
			{
				amPncwMaN2F(item2);
			}
			Log($"Đã tự động tải {list2.Count} đối tượng từ view hiện hành.");
		}
		catch (Exception ex)
		{
			Log($"Lỗi khi tải đối tượng: {ex}");
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void OPwnchwh9xA(IEnumerable<string> ienumerable_0)
	{
		List<string> itemsSource = ienumerable_0.Where((string p) => !string.IsNullOrWhiteSpace(p)).OrderBy((string p) => p, StringComparer.CurrentCultureIgnoreCase).ToList();
		string selectedItem = ((Selector)ParamMaComboBox).SelectedItem as string;
		string selectedItem2 = ((Selector)ParamTenComboBox).SelectedItem as string;
		string selectedItem3 = ((Selector)ParamDonViComboBox).SelectedItem as string;
		string selectedItem4 = ((Selector)GroupParam1ComboBox).SelectedItem as string;
		string selectedItem5 = ((Selector)GroupParam2ComboBox).SelectedItem as string;
		((ItemsControl)ParamMaComboBox).ItemsSource = itemsSource;
		((ItemsControl)ParamTenComboBox).ItemsSource = itemsSource;
		((ItemsControl)ParamDonViComboBox).ItemsSource = itemsSource;
		((ItemsControl)GroupParam1ComboBox).ItemsSource = itemsSource;
		((ItemsControl)GroupParam2ComboBox).ItemsSource = itemsSource;
		((Selector)ParamMaComboBox).SelectedItem = selectedItem;
		((Selector)ParamTenComboBox).SelectedItem = selectedItem2;
		((Selector)ParamDonViComboBox).SelectedItem = selectedItem3;
		((Selector)GroupParam1ComboBox).SelectedItem = selectedItem4;
		((Selector)GroupParam2ComboBox).SelectedItem = selectedItem5;
	}

	private void amPncwMaN2F(y7Ft7HTtVi4mBCdfcLIJ y7Ft7HTtVi4mBCdfcLIJ_0)
	{
		try
		{
			if (((Selector)ParamMaComboBox).SelectedItem is string string_)
			{
				y7Ft7HTtVi4mBCdfcLIJ_0.MaHieu = FDHncQMo3L6(y7Ft7HTtVi4mBCdfcLIJ_0, string_);
			}
			if (((Selector)ParamTenComboBox).SelectedItem is string string_2)
			{
				y7Ft7HTtVi4mBCdfcLIJ_0.TenCongTac = FDHncQMo3L6(y7Ft7HTtVi4mBCdfcLIJ_0, string_2);
			}
			if (((Selector)ParamDonViComboBox).SelectedItem is string string_3)
			{
				y7Ft7HTtVi4mBCdfcLIJ_0.DonVi = FDHncQMo3L6(y7Ft7HTtVi4mBCdfcLIJ_0, string_3);
			}
		}
		catch (Exception value)
		{
			Log($"Lỗi khi đọc giá trị cũ của Element {y7Ft7HTtVi4mBCdfcLIJ_0.IdText}: {value}");
		}
	}

	private string FDHncQMo3L6(y7Ft7HTtVi4mBCdfcLIJ y7Ft7HTtVi4mBCdfcLIJ_0, string string_1)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			if (!y7Ft7HTtVi4mBCdfcLIJ_0.AllParams.TryGetValue(string_1, out var value))
			{
				try
				{
					Parameter parameter = y7Ft7HTtVi4mBCdfcLIJ_0.Element.LookupParameter(string_1);
					if (parameter != null)
					{
						return y7Ft7HTtVi4mBCdfcLIJ_0.NiwTtLwEKpG(parameter);
					}
				}
				catch
				{
				}
				try
				{
					Element element = S63nct6jy3m.GetElement(y7Ft7HTtVi4mBCdfcLIJ_0.Element.GetTypeId());
					if (element != null)
					{
						Parameter parameter2 = element.LookupParameter(string_1);
						if (parameter2 != null)
						{
							return y7Ft7HTtVi4mBCdfcLIJ_0.NiwTtLwEKpG(parameter2);
						}
					}
				}
				catch
				{
				}
				return string.Empty;
			}
			return value ?? string.Empty;
		}
		return string.Empty;
	}

	private void qtJnc6JFWKI(object sender, SelectionChangedEventArgs e)
	{
		R8WncriLHgC();
	}

	private void R8WncriLHgC()
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)ElementsDataGrid).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		defaultView.GroupDescriptions.Clear();
		((ItemsControl)ElementsDataGrid).GroupStyle.Clear();
		if (((Selector)GroupParam1ComboBox).SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
		{
			defaultView.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("AllParams[" + text + "]"));
		}
		if (((Selector)GroupParam2ComboBox).SelectedItem is string text2 && !string.IsNullOrWhiteSpace(text2))
		{
			defaultView.GroupDescriptions.Add((GroupDescription)(object)new PropertyGroupDescription("AllParams[" + text2 + "]"));
		}
		if (defaultView.GroupDescriptions.Count > 0)
		{
			if (!(FindResource("GroupHeaderStyle") is Style containerStyle))
			{
				((ItemsControl)ElementsDataGrid).GroupStyle.Add(new GroupStyle());
				return;
			}
			((ItemsControl)ElementsDataGrid).GroupStyle.Add(new GroupStyle
			{
				ContainerStyle = containerStyle
			});
		}
	}

	private void e2qncXixdFc(object sender, RoutedEventArgs e)
	{
		if (!lo2nc2t69xy())
		{
			return;
		}
		List<y7Ft7HTtVi4mBCdfcLIJ> Cf6TtToR1QX = ((((MultiSelector)ElementsDataGrid).SelectedItems.Count <= 0) ? eEnnTsWmP24.ToList() : ((MultiSelector)ElementsDataGrid).SelectedItems.OfType<y7Ft7HTtVi4mBCdfcLIJ>().ToList());
		if (Cf6TtToR1QX.Count != 0)
		{
			string xRTTtZOIaGJ = (((Selector)ParamMaComboBox).SelectedItem as string) ?? string.Empty;
			string okhTtP4rwaG = (((Selector)ParamTenComboBox).SelectedItem as string) ?? string.Empty;
			string xZHTtRQF7YF = (((Selector)ParamDonViComboBox).SelectedItem as string) ?? string.Empty;
			ahenczeptt1.zJPNAYebYB((UIApplication uiApp) =>
			{
				Document document = uiApp.ActiveUIDocument?.Document;
				if (document == null)
				{
					return;
				}
				int UNWTtDDOT8u = 0;
				using Transaction transaction = new Transaction(document, Strings.Common_Msg_AssignDinhMuc);
				try
				{
					transaction.Start();
					foreach (y7Ft7HTtVi4mBCdfcLIJ item in Cf6TtToR1QX)
					{
						Element element = document.GetElement(item.Element.Id);
						if (element != null && (0u | (o6Unc0AaQgL(element, xRTTtZOIaGJ, item.MaHieu) ? 1u : 0u) | (o6Unc0AaQgL(element, okhTtP4rwaG, item.TenCongTac) ? 1u : 0u) | (o6Unc0AaQgL(element, xZHTtRQF7YF, item.DonVi) ? 1u : 0u)) != 0)
						{
							UNWTtDDOT8u++;
						}
					}
					transaction.Commit();
					try
					{
						document.Regenerate();
					}
					catch
					{
					}
					try
					{
						uiApp.ActiveUIDocument?.RefreshActiveView();
					}
					catch
					{
					}
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show($"Đã cập nhật thành công {UNWTtDDOT8u} đối tượng.", Strings.Common_Msg_Complete, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					}));
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					Exception ex3 = ex2;
					Log($"Lỗi khi áp dụng thay đổi: {ex3}");
					try
					{
						if (transaction.HasStarted())
						{
							transaction.RollBack();
						}
					}
					catch
					{
					}
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
					}));
				}
			});
			NgxnTVBhVhQ.Raise();
		}
		else
		{
			MessageBox.Show("Không có đối tượng nào để cập nhật.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private bool o6Unc0AaQgL(Element element_0, string string_1, string string_2)
	{
		if (element_0 != null && !string.IsNullOrWhiteSpace(string_1))
		{
			Parameter parameter = null;
			Element element = element_0;
			try
			{
				parameter = element_0.LookupParameter(string_1);
				if (parameter == null)
				{
					Element element2 = element_0.Document.GetElement(element_0.GetTypeId());
					if (element2 != null)
					{
						parameter = element2.LookupParameter(string_1);
						element = element2 ?? element_0;
					}
				}
			}
			catch
			{
				return false;
			}
			if (parameter != null)
			{
				if (parameter.IsReadOnly)
				{
					Log($"Parameter '{parameter.Definition.Name}' bị khóa trên Element {element_0.Id.Value}.");
					return false;
				}
				try
				{
					switch (parameter.StorageType)
					{
					case StorageType.ElementId:
					{
						if (long.TryParse(string_2, out var result2))
						{
							ElementId value = new ElementId(result2);
							return parameter.Set(value);
						}
						return false;
					}
					default:
						return false;
					case StorageType.Integer:
					{
						if (!int.TryParse(string_2, out var result))
						{
							return parameter.Set(0);
						}
						return parameter.Set(result);
					}
					case StorageType.Double:
					{
						if (!double.TryParse(string_2, out var result3))
						{
							return parameter.Set(0.0);
						}
						return parameter.Set(result3);
					}
					case StorageType.String:
						return parameter.Set(string_2 ?? string.Empty);
					}
				}
				catch (Exception value2)
				{
					Log($"Không thể set '{parameter.Definition.Name}' trên Element {element.Id.Value}: {value2}");
					return false;
				}
			}
			Log($"Không tìm thấy parameter '{string_1}' trên Element {element_0.Id.Value}.");
			return false;
		}
		return false;
	}

	private bool lo2nc2t69xy()
	{
		if (((Selector)ParamMaComboBox).SelectedItem == null || ((Selector)ParamTenComboBox).SelectedItem == null || ((Selector)ParamDonViComboBox).SelectedItem == null)
		{
			MessageBox.Show("Vui lòng chọn đủ 3 Parameter (Mã hiệu, Tên công tác, Đơn vị).", "Thiếu Parameter", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return false;
		}
		return true;
	}

	private void A4FncfBZ7xg(object sender, RoutedEventArgs e)
	{
		if (string.Equals(((System.Windows.Controls.TextBox)SearchTextBox).Text, "Gõ để tra cứu...", StringComparison.Ordinal))
		{
			((System.Windows.Controls.TextBox)SearchTextBox).Text = string.Empty;
			((System.Windows.Controls.Control)SearchTextBox).Foreground = Brushes.Black;
		}
	}

	private void nuPncInjncM(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)SearchTextBox).Text))
		{
			((System.Windows.Controls.TextBox)SearchTextBox).Text = "Gõ để tra cứu...";
			((System.Windows.Controls.Control)SearchTextBox).Foreground = Brushes.Gray;
			MGDncSHmL5i();
		}
	}

	private void a9tncy1qKOb(object sender, TextChangedEventArgs e)
	{
		if (!string.Equals(((System.Windows.Controls.TextBox)SearchTextBox).Text, "Gõ để tra cứu...", StringComparison.Ordinal))
		{
			((System.Windows.Controls.Control)SearchTextBox).Foreground = Brushes.Black;
			MGDncSHmL5i();
		}
	}

	private void MGDncSHmL5i()
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)SearchResultsDataGrid).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		string text = ((System.Windows.Controls.TextBox)SearchTextBox).Text ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text) || string.Equals(text, "Gõ để tra cứu...", StringComparison.Ordinal))
		{
			defaultView.Filter = null;
			defaultView.Refresh();
			return;
		}
		string Ws4TtBRx7qn = text.Trim().ToLowerInvariant();
		defaultView.Filter = (object item) =>
		{
			if (!(item is DinhMucItem { MaHieu: var maHieu } dinhMucItem))
			{
				return false;
			}
			return (maHieu != null && maHieu.ToLowerInvariant().Contains(Ws4TtBRx7qn)) || (dinhMucItem.TenCongTac?.ToLowerInvariant().Contains(Ws4TtBRx7qn) ?? false);
		};
		defaultView.Refresh();
	}

	private void bFtncW2NCV5(object sender, MouseButtonEventArgs e)
	{
		if (!(((Selector)SearchResultsDataGrid).SelectedItem is DinhMucItem dinhMucItem))
		{
			return;
		}
		List<y7Ft7HTtVi4mBCdfcLIJ> list = ((((MultiSelector)ElementsDataGrid).SelectedItems.Count > 0) ? ((MultiSelector)ElementsDataGrid).SelectedItems.OfType<y7Ft7HTtVi4mBCdfcLIJ>().ToList() : new List<y7Ft7HTtVi4mBCdfcLIJ>());
		if (list.Count != 0)
		{
			foreach (y7Ft7HTtVi4mBCdfcLIJ item in list)
			{
				item.MaHieu = dinhMucItem.MaHieu;
				item.TenCongTac = dinhMucItem.TenCongTac;
				item.DonVi = dinhMucItem.DonVi;
			}
			return;
		}
		MessageBox.Show("Vui lòng chọn ít nhất một dòng ở bảng bên trái.", "Chưa chọn đối tượng", MessageBoxButton.OK, MessageBoxImage.Exclamation);
	}

	private void Vrrnc8WNAMW(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		if ((int)e.Key != 46 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
		{
			if ((int)e.Key != 44 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
			{
				if ((int)e.Key != 65 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
				{
					if ((int)e.Key == 31 && (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
					{
						e.Handled = true;
					}
				}
				else
				{
					e.Handled = true;
				}
			}
			else
			{
				e.Handled = true;
			}
		}
		else
		{
			e.Handled = true;
		}
	}

	private void x1Nnc5bMu2r(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
	}

	private void JIvncu98xnP(object sender, ContextMenuEventArgs e)
	{
		e.Handled = true;
	}

	private void Log(string message)
	{
		try
		{
			File.AppendAllText(YHynTUXCYlm, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}", Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void zs6nc1BalKS()
	{
		gXrnTnBbx9A.Clear();
		h2eNRQTpp2cUxeBxbFTg[] array = new h2eNRQTpp2cUxeBxbFTg[7]
		{
			new h2eNRQTpp2cUxeBxbFTg("Structural Framing (Beams)", BuiltInCategory.OST_StructuralFraming),
			new h2eNRQTpp2cUxeBxbFTg("Structural Columns", BuiltInCategory.OST_StructuralColumns),
			new h2eNRQTpp2cUxeBxbFTg("Foundations", BuiltInCategory.OST_StructuralFoundation),
			new h2eNRQTpp2cUxeBxbFTg("Floors", BuiltInCategory.OST_Floors),
			new h2eNRQTpp2cUxeBxbFTg("Walls", BuiltInCategory.OST_Walls),
			new h2eNRQTpp2cUxeBxbFTg("Generic Models", BuiltInCategory.OST_GenericModel),
			new h2eNRQTpp2cUxeBxbFTg("Structural Rebar", BuiltInCategory.OST_Rebar)
		};
		foreach (h2eNRQTpp2cUxeBxbFTg item in array)
		{
			gXrnTnBbx9A.Add(item);
		}
	}

	private void Roxnc7H6xBL()
	{
	}

	private void w0tncO2sUEU(object sender, RoutedEventArgs e)
	{
		try
		{
			string wJ9TtwXN3tB = iCfncYia4Pn();
			if (string.IsNullOrEmpty(wJ9TtwXN3tB))
			{
				if (MessageBox.Show(Strings.Common_Msg_SharedParamNotFound, Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo) != MessageBoxResult.Yes)
				{
					return;
				}
				OpenFileDialog openFileDialog = new OpenFileDialog
				{
					Filter = "Text Files|*.txt"
				};
				if (openFileDialog.ShowDialog() != true)
				{
					return;
				}
				wJ9TtwXN3tB = openFileDialog.FileName;
			}
			if (!File.Exists(wJ9TtwXN3tB))
			{
				return;
			}
			ahenczeptt1.zJPNAYebYB((UIApplication uiApp) =>
			{
				try
				{
					Autodesk.Revit.ApplicationServices.Application application = uiApp.Application;
					Document document = uiApp.ActiveUIDocument?.Document;
					if (document != null)
					{
						application.SharedParametersFilename = wJ9TtwXN3tB;
						DefinitionFile definitionFile = application.OpenSharedParameterFile();
						if (definitionFile != null)
						{
							List<BuiltInCategory> list = new List<BuiltInCategory>
							{
								BuiltInCategory.OST_StructuralColumns,
								BuiltInCategory.OST_StructuralFraming,
								BuiltInCategory.OST_StructuralFoundation,
								BuiltInCategory.OST_Floors,
								BuiltInCategory.OST_Walls,
								BuiltInCategory.OST_GenericModel,
								BuiltInCategory.OST_Rebar
							};
							CategorySet categorySet = application.Create.NewCategorySet();
							foreach (BuiltInCategory item2 in list)
							{
								try
								{
									Category category = document.Settings.Categories.get_Item(item2);
									if (category != null)
									{
										categorySet.Insert(category);
									}
								}
								catch
								{
								}
							}
							if (!categorySet.IsEmpty)
							{
								Dictionary<string, ElementBinding> dictionary = new Dictionary<string, ElementBinding>(StringComparer.OrdinalIgnoreCase);
								BindingMap parameterBindings = document.ParameterBindings;
								DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
								while (definitionBindingMapIterator.MoveNext())
								{
									Definition key = definitionBindingMapIterator.Key;
									if (key != null && definitionBindingMapIterator.Current is ElementBinding value2)
									{
										dictionary[key.Name] = value2;
									}
								}
								List<ExternalDefinition> list2 = new List<ExternalDefinition>();
								DefinitionGroup definitionGroup = definitionFile.Groups.get_Item("DuToan");
								if (definitionGroup == null)
								{
									foreach (DefinitionGroup group in definitionFile.Groups)
									{
										if (group.Name.Equals("DuToan", StringComparison.OrdinalIgnoreCase))
										{
											definitionGroup = group;
											break;
										}
									}
								}
								if (definitionGroup != null)
								{
									foreach (Definition definition in definitionGroup.Definitions)
									{
										if (definition is ExternalDefinition item)
										{
											list2.Add(item);
										}
									}
								}
								else
								{
									Log("Group 'DuToan' not found.");
								}
								int qjRTt69acXX = 0;
								using Transaction transaction = new Transaction(document, "Bind DuToan Parameters");
								transaction.Start();
								try
								{
									Log($"Bind parameters from 'DuToan' to {categorySet.Size} categories...");
									foreach (ExternalDefinition item3 in list2)
									{
										if (K9Qnc41NZyo(item3, categorySet, application, parameterBindings, dictionary))
										{
											qjRTt69acXX++;
										}
									}
									transaction.Commit();
									document.Regenerate();
									((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
									{
										MessageBox.Show(string.Format(Strings.Common_Msg_AssignedParams, qjRTt69acXX), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
										PZtncGNmiVT();
									}));
									return;
								}
								catch (Exception ex)
								{
									Exception ex2 = ex;
									Exception ex3 = ex2;
									if (transaction.HasStarted())
									{
										transaction.RollBack();
									}
									Log($"Lỗi Transaction: {ex3}");
									if (!ex3.Message.Contains("Modification of the document is forbidden") && !ex3.Message.Contains("Document.IsModified"))
									{
										((DispatcherObject)this).Dispatcher.Invoke<MessageBoxResult>((Func<MessageBoxResult>)(() => MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message))));
									}
									return;
								}
							}
							Log("Không tìm thấy categories đích trong dự án.");
						}
					}
				}
				catch (Exception value3)
				{
					Log($"Lỗi SetAction: {value3}");
				}
			});
			NgxnTVBhVhQ.Raise();
		}
		catch (Exception value)
		{
			Log($"Lỗi button click: {value}");
		}
	}

	private void QVuncq4mMOY(object sender, RoutedEventArgs e)
	{
		try
		{
			eS3ncgLGdVK();
		}
		catch (Exception ex)
		{
			Log($"Lỗi khi mở cửa sổ Admin: {ex}");
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void eS3ncgLGdVK()
	{
		AdminDinhMucWindow adminDinhMucWindow2 = new AdminDinhMucWindow();
		adminDinhMucWindow2.Owner = this;
		adminDinhMucWindow2.ShowDialog();
		KytnTHK9UY5.pg5siedrLcX();
		((ItemsControl)SearchResultsDataGrid).ItemsSource = null;
		((ItemsControl)SearchResultsDataGrid).ItemsSource = KytnTHK9UY5.AllItems;
		CsvStatusTextBlock.Text = KytnTHK9UY5.Status;
	}

	private void yYtncawkV2r(object sender, RoutedEventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("HƯỚNG DẪN SỬ DỤNG TOOL GÁN MÃ ĐỊNH MỨC DỰ TOÁN");
		stringBuilder.AppendLine("==================================================");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("1. QUẢN LÝ CƠ SỞ DỮ LIỆU (ADMIN)");
		stringBuilder.AppendLine("- Nhấn nút 'Admin' (mật khẩu mặc định: HT-Structural@2025) để quản lý mã định mức.");
		stringBuilder.AppendLine("- Trong Admin: Có thể Thêm, Sửa, Xóa mã định mức.");
		stringBuilder.AppendLine("- Import CSV: Nhập dữ liệu từ file Excel/CSV bên ngoài.");
		stringBuilder.AppendLine("- Khôi phục Gốc: Xóa toàn bộ và nạp lại dữ liệu mặc định của phần mềm.");
		stringBuilder.AppendLine("- Xóa dữ liệu nhập: Chỉ xóa các mã do người dùng thêm vào, giữ lại mã gốc.");
		stringBuilder.AppendLine("- Xóa nhóm: Chuột phải vào danh sách nhóm bên trái để xóa toàn bộ mã trong nhóm đó.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("2. CẤU HÌNH PARAMETER");
		stringBuilder.AppendLine("- Chọn các Parameter tương ứng trong dự án để gán thông tin:");
		stringBuilder.AppendLine("  + Parameter Mã Hiệu (ví dụ: 'Mã Hiệu', 'Mark'...)");
		stringBuilder.AppendLine("  + Parameter Tên Công Tác (ví dụ: 'Comments', 'Description'...)");
		stringBuilder.AppendLine("  + Parameter Đơn Vị (ví dụ: 'Unit', 'Đơn vị'...)");
		stringBuilder.AppendLine("- Nhấn 'Load Shared Parameters' nếu dự án chưa có các tham số này.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("3. LỌC VÀ CHỌN ĐỐI TƯỢNG");
		stringBuilder.AppendLine("- Bước A: Chọn các Category (Loại đối tượng) cần gán trong danh sách bên trái.");
		stringBuilder.AppendLine("- Danh sách đối tượng sẽ tự động tải ở bảng giữa.");
		stringBuilder.AppendLine("- Có thể nhóm đối tượng theo các tham số (Nhóm cấp 1, Nhóm cấp 2) để dễ quản lý.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("4. TRA CỨU VÀ GÁN MÃ");
		stringBuilder.AppendLine("- Bước B: Tìm kiếm mã định mức ở bảng bên phải (gõ từ khóa vào ô tìm kiếm).");
		stringBuilder.AppendLine("- Chọn các đối tượng cần gán ở bảng giữa (giữ Ctrl hoặc Shift để chọn nhiều).");
		stringBuilder.AppendLine("- NHẤP ĐÚP chuột vào mã định mức ở bảng phải để gán cho các đối tượng đang chọn.");
		stringBuilder.AppendLine("- Thông tin Mã Hiệu, Tên Công Tác, Đơn Vị sẽ hiển thị ngay trên bảng danh sách đối tượng.");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("5. ÁP DỤNG VÀO REVIT");
		stringBuilder.AppendLine("- Sau khi gán xong, nhấn nút '3. Áp dụng thay đổi vào Revit' để lưu thông tin vào mô hình.");
		stringBuilder.AppendLine("- Tool sẽ thông báo số lượng đối tượng được cập nhật thành công.");
		MessageBox.Show(stringBuilder.ToString(), Strings.Common_Msg_UserGuide, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private int pF9ncKVOfbt(BindingMap bindingMap_0)
	{
		int num = 0;
		DefinitionBindingMapIterator definitionBindingMapIterator = bindingMap_0.ForwardIterator();
		while (definitionBindingMapIterator.MoveNext())
		{
			num++;
		}
		return num;
	}

	private void HvpncE2WWfe(Document document_1, ExternalDefinition externalDefinition_0, ExternalDefinition externalDefinition_1, ExternalDefinition externalDefinition_2, CategorySet categorySet_0)
	{
		try
		{
			BindingMap parameterBindings = document_1.ParameterBindings;
			ExternalDefinition[] array = new ExternalDefinition[3] { externalDefinition_0, externalDefinition_1, externalDefinition_2 };
			string[] array2 = new string[3] { "Mã Hiệu", "Tên Công Tác", "Đơn Vị" };
			for (int i = 0; i < array.Length; i++)
			{
				ExternalDefinition externalDefinition = array[i];
				if (externalDefinition == null)
				{
					continue;
				}
				DefinitionBindingMapIterator definitionBindingMapIterator = parameterBindings.ForwardIterator();
				bool flag = false;
				while (definitionBindingMapIterator.MoveNext())
				{
					Definition key = definitionBindingMapIterator.Key;
					if (key == null || !key.Name.Equals(externalDefinition.Name, StringComparison.OrdinalIgnoreCase) || !(definitionBindingMapIterator.Current is ElementBinding elementBinding))
					{
						continue;
					}
					flag = true;
					List<string> list = new List<string>();
					{
						IEnumerator enumerator = elementBinding.Categories.GetEnumerator();
						try
						{
							object obj;
							for (; enumerator.MoveNext(); list.Add((string)obj))
							{
								Category category = (Category)enumerator.Current;
								if (category == null)
								{
									obj = null;
								}
								else
								{
									obj = category.Name;
									if (obj != null)
									{
										continue;
									}
								}
								obj = "Unknown";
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
					List<string> list2 = new List<string>();
					{
						IEnumerator enumerator = categorySet_0.GetEnumerator();
						try
						{
							object obj2;
							for (; enumerator.MoveNext(); list2.Add((string)obj2))
							{
								Category category2 = (Category)enumerator.Current;
								if (category2 != null)
								{
									obj2 = category2.Name;
									if (obj2 != null)
									{
										continue;
									}
								}
								else
								{
									obj2 = null;
								}
								obj2 = "Unknown";
							}
						}
						finally
						{
							IDisposable disposable2 = enumerator as IDisposable;
							if (disposable2 != null)
							{
								disposable2.Dispose();
							}
						}
					}
					Log($"Verify: Parameter '{array2[i]}' đã được bind vào {elementBinding.Categories.Size} categories: {string.Join(", ", list)}");
					Log("Verify: Target categories: " + string.Join(", ", list2));
					bool flag2 = true;
					foreach (Category item in categorySet_0)
					{
						if (item != null && !GQxncAfVnpR(elementBinding.Categories, item))
						{
							flag2 = false;
							Log($"Verify: WARNING - Category '{item.Name}' chưa được bind vào parameter '{array2[i]}'");
						}
					}
					if (flag2)
					{
						Log("Verify: Tất cả target categories đã được bind vào parameter '" + array2[i] + "'");
					}
					break;
				}
				if (!flag)
				{
					Log("Verify: WARNING - Không tìm thấy binding cho parameter '" + array2[i] + "' sau khi commit!");
				}
			}
		}
		catch (Exception value)
		{
			Log($"VerifyBindingsAfterCommit error: {value}");
		}
	}

	private bool K9Qnc41NZyo(ExternalDefinition externalDefinition_0, CategorySet categorySet_0, Autodesk.Revit.ApplicationServices.Application application_0, BindingMap bindingMap_0, Dictionary<string, ElementBinding> dictionary_0)
	{
		if (externalDefinition_0 == null || categorySet_0 == null || categorySet_0.IsEmpty)
		{
			return false;
		}
		ElementBinding value = null;
		if (!dictionary_0.TryGetValue(externalDefinition_0.Name, out value))
		{
			InstanceBinding instanceBinding = application_0.Create.NewInstanceBinding(categorySet_0);
			bindingMap_0.Insert(externalDefinition_0, instanceBinding, GroupTypeId.IdentityData);
			dictionary_0[externalDefinition_0.Name] = instanceBinding;
			Log("CREATED: " + externalDefinition_0.Name);
			return true;
		}
		if (value != null)
		{
			CategorySet categorySet = application_0.Create.NewCategorySet();
			foreach (Category category2 in value.Categories)
			{
				categorySet.Insert(category2);
			}
			bool flag = false;
			foreach (Category item in categorySet_0)
			{
				if (!GQxncAfVnpR(categorySet, item))
				{
					categorySet.Insert(item);
					flag = true;
				}
			}
			if (flag)
			{
				ElementBinding elementBinding = ((value is TypeBinding) ? ((ElementBinding)application_0.Create.NewTypeBinding(categorySet)) : ((ElementBinding)application_0.Create.NewInstanceBinding(categorySet)));
				bindingMap_0.ReInsert(externalDefinition_0, elementBinding);
				dictionary_0[externalDefinition_0.Name] = elementBinding;
				Log("UPDATED: " + externalDefinition_0.Name);
				return true;
			}
			return false;
		}
		return false;
	}

	private static CategorySet o8DncoIpCHO(CategorySet categorySet_0, Autodesk.Revit.ApplicationServices.Application application_0)
	{
		CategorySet categorySet = application_0.Create.NewCategorySet();
		foreach (Category item in categorySet_0)
		{
			if (item != null && !GQxncAfVnpR(categorySet, item))
			{
				categorySet.Insert(item);
			}
		}
		return categorySet;
	}

	private static bool QgInckj8Ck1(CategorySet categorySet_0, CategorySet categorySet_1)
	{
		bool result = false;
		foreach (Category item in categorySet_1)
		{
			if (item != null && !GQxncAfVnpR(categorySet_0, item))
			{
				categorySet_0.Insert(item);
				result = true;
			}
		}
		return result;
	}

	private static bool GQxncAfVnpR(CategorySet categorySet_0, Category category_0)
	{
		if (categorySet_0 == null || category_0 == null)
		{
			return false;
		}
		foreach (Category item in categorySet_0)
		{
			if (item?.Id != null && category_0?.Id != null && item.Id == category_0.Id)
			{
				return true;
			}
		}
		return false;
	}

	private bool L63ncFiRrlt(CategorySet categorySet_0, Category category_0)
	{
		if (categorySet_0 == null || category_0 == null)
		{
			return false;
		}
		foreach (Category item in categorySet_0)
		{
			if (item?.Id != null && category_0?.Id != null && item.Id == category_0.Id)
			{
				Log($"CategorySetContains: Tìm thấy category '{category_0.Name}' (Id: {category_0.Id})");
				return true;
			}
		}
		Log($"CategorySetContains: Không tìm thấy category '{category_0?.Name}' (Id: {category_0?.Id}) trong set có {categorySet_0.Size} categories");
		return false;
	}

	private string iCfncYia4Pn()
	{
		List<string> list = new List<string>();
		try
		{
			string directoryName = Path.GetDirectoryName(typeof(AssignConstructionCodeWindow).Assembly.Location);
			if (!string.IsNullOrEmpty(directoryName))
			{
				list.Add(Path.Combine(directoryName, "Resources", "Dtxd", "HT_ShareParameter.txt"));
				string text = Directory.GetParent(directoryName)?.FullName;
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(Path.Combine(text, "Resources", "Dtxd", "HT_ShareParameter.txt"));
					list.Add(Path.Combine(text, "Contents", "Resources", "Dtxd", "HT_ShareParameter.txt"));
				}
				list.Add(Path.Combine(directoryName, "HT_ShareParameter.txt"));
			}
			string text2 = Path.Combine(directoryName ?? string.Empty, "Resources", "Dtxd");
			if (Directory.Exists(text2))
			{
				list.Add(Path.Combine(text2, "HT_ShareParameter.txt"));
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
			for (int i = 2019; i <= 2026; i++)
			{
				string item = Path.Combine(folderPath, "Autodesk", "Revit", "Addins", i.ToString(), "HT-Structural.bundle", "Contents", "Resources", "Dtxd", "HT_ShareParameter.txt");
				list.Add(item);
			}
			try
			{
				Assembly assembly = typeof(AssignConstructionCodeWindow).Assembly;
				string text3 = assembly.GetManifestResourceNames().FirstOrDefault((string name) => name.EndsWith("HT_ShareParameter.txt", StringComparison.OrdinalIgnoreCase));
				if (!string.IsNullOrEmpty(text3))
				{
					string text4 = Path.Combine(Path.GetTempPath(), "HT_ShareParameter.txt");
					using (Stream stream = assembly.GetManifestResourceStream(text3))
					{
						if (stream != null)
						{
							using FileStream destination = File.Create(text4);
							stream.CopyTo(destination);
						}
					}
					if (File.Exists(text4))
					{
						list.Add(text4);
					}
				}
			}
			catch
			{
			}
			foreach (string item2 in list)
			{
				if (!string.IsNullOrEmpty(item2) && File.Exists(item2))
				{
					Log("Tìm thấy shared parameter file tại: " + item2);
					return item2;
				}
			}
			Log($"Không tìm thấy shared parameter file. Đã kiểm tra {list.Count} vị trí.");
		}
		catch (Exception value)
		{
			Log($"Lỗi khi tìm shared parameter file: {value}");
		}
		return string.Empty;
	}


	internal static bool ByOxdZhKIEGxlhMpZPfb()
	{
		return TvR0JqhKfMud82rB3AIR == null;
	}
}
