using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Windows;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Selection.SelectElement2D;

public partial class SelectElement2DWindow : BaseWindow, IComponentConnector
{
	private struct y0YvbLTqqVmsh3jiw0xe
	{
		public bool gwRTqg4BDyy;

		public bool EtoTqaQjCoY;

		public bool Keynotes;

		public bool l2tTqKMcrEs;

		public bool JV2TqEw6kve;

		public bool w5oTq4rv1E1;

		public bool QqKTqohHydQ;

		public bool fNDTqkVut2U;

		public bool hNkTqAdFYHa;

		public bool cN3TqFC6hiB;

		public bool peVTqYbRtWQ;

		public bool tU6TqdCgqOK;

		public bool gvrTqp7sPMW;

		public bool BDKTqtcd9v2;
	}

	private readonly UIDocument tYl1lPNaht;

	private readonly Document z9B1MrxUle;

	private readonly ElementId aj019evgaE = ElementIdCompat.pgWnAK5KghJ(-2005029L);

	private readonly ElementId O1I1xVomrE = ElementIdCompat.pgWnAK5KghJ(-2002000L);

	private readonly ElementId AZL1mZpWn9 = ElementIdCompat.pgWnAK5KghJ(-2000051L);

	private readonly ElementId KCB1jXJxsF = ElementIdCompat.pgWnAK5KghJ(-2000190L);

	private readonly ElementId Ov31NqddTg = ElementIdCompat.pgWnAK5KghJ(-2000194L);

	private readonly ElementId LBW1cvu6R0 = ElementIdCompat.pgWnAK5KghJ(-2000077L);

	private readonly bool Xpa1TBf2sb;

	private readonly Type? Sfu13L5829;

	private readonly IReadOnlyList<CheckBox> qPR1Z3wPQD;

	private readonly MethodInfo? OmP1PcQ3HX;

	private bool iPx1Rp1h7n;

	private bool chK1JrlQUY;

	private static object vEfkrVh7dANsSMZ0xDJu;

	public SelectElement2DWindow(UIDocument uidocument_1, bool bool_4, Type? multiRebarAnnotationType)
	{
		tYl1lPNaht = uidocument_1 ?? throw new System.ArgumentNullException("uiDocument");
		z9B1MrxUle = tYl1lPNaht.Document ?? throw new System.InvalidOperationException("Document is null.");
		Xpa1TBf2sb = bool_4;
		Sfu13L5829 = multiRebarAnnotationType;
		OmP1PcQ3HX = uFyuo2AU1G();
		InitializeComponent();
		qPR1Z3wPQD = new CheckBox[14]
		{
			(CheckBox)DimsCheckBox,
			(CheckBox)SpotDimensionsCheckBox,
			(CheckBox)TextNotesCheckBox,
			(CheckBox)KeynotesCheckBox,
			(CheckBox)TagsCheckBox,
			(CheckBox)MultiRebarCheckBox,
			(CheckBox)RebarDetailsCheckBox,
			(CheckBox)DetailItemsCheckBox,
			(CheckBox)BreakLinesCheckBox,
			(CheckBox)SymbolsCheckBox,
			(CheckBox)DetailLinesCheckBox,
			(CheckBox)InsulationLinesCheckBox,
			(CheckBox)FilledRegionsCheckBox,
			(CheckBox)MaskingRegionsCheckBox
		};
		vTEukvmASM();
		ArSuApuI52();
	}

	private static MethodInfo? uFyuo2AU1G()
	{
		try
		{
			Type type = null;
			type = typeof(Document).Assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (type == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					try
					{
						string fullName = assembly.FullName;
						if (fullName != null && fullName.StartsWith("RevitAPI", StringComparison.OrdinalIgnoreCase))
						{
							type = assembly.GetType("Autodesk.Revit.DB.Structure.RebarBendingDetail");
							if (type != null)
							{
								break;
							}
						}
					}
					catch
					{
					}
				}
			}
			if (type != null)
			{
				return type.GetMethod("IsBendingDetail", BindingFlags.Static | BindingFlags.Public);
			}
		}
		catch
		{
		}
		return null;
	}

	private void vTEukvmASM()
	{
		if (!Xpa1TBf2sb)
		{
			((UIElement)MultiRebarCheckBox).IsEnabled = false;
			((System.Windows.Controls.Primitives.ToggleButton)MultiRebarCheckBox).IsChecked = false;
			((ContentControl)MultiRebarCheckBox).Content = $"{((ContentControl)MultiRebarCheckBox).Content} (Yeu cau Revit 2017+)";
		}
		else
		{
			((UIElement)MultiRebarCheckBox).IsEnabled = true;
		}
	}

	private void ArSuApuI52()
	{
		iPx1Rp1h7n = true;
		try
		{
			List<string> list = SelectElement2DConfigStorage.vnRuWSPjJO();
			((ItemsControl)ConfigListBox).ItemsSource = list;
			string text = SelectElement2DConfigStorage.OoBu1riBHf();
			if (!list.Contains(text))
			{
				text = list.FirstOrDefault() ?? "Mặc Định";
			}
			((Selector)ConfigListBox).SelectedItem = text;
			ConfigInputTextBox.Text = text;
			StatusTextBlock.Text = "Đang dùng cấu hình: " + text;
			MPKuFdVPZp(SelectElement2DConfigStorage.AZcu8vQXDT(text));
		}
		finally
		{
			iPx1Rp1h7n = false;
		}
	}

	private void MPKuFdVPZp(SelectElement2DConfig selectElement2DConfig_0)
	{
		if (selectElement2DConfig_0 != null)
		{
			((System.Windows.Controls.Primitives.ToggleButton)DimsCheckBox).IsChecked = selectElement2DConfig_0.Dims;
			((System.Windows.Controls.Primitives.ToggleButton)SpotDimensionsCheckBox).IsChecked = selectElement2DConfig_0.SpotDimensions;
			((System.Windows.Controls.Primitives.ToggleButton)TextNotesCheckBox).IsChecked = selectElement2DConfig_0.TextNotes;
			((System.Windows.Controls.Primitives.ToggleButton)KeynotesCheckBox).IsChecked = selectElement2DConfig_0.Keynotes;
			((System.Windows.Controls.Primitives.ToggleButton)TagsCheckBox).IsChecked = selectElement2DConfig_0.Tags;
			if (Xpa1TBf2sb)
			{
				((System.Windows.Controls.Primitives.ToggleButton)MultiRebarCheckBox).IsChecked = selectElement2DConfig_0.MultiRebar;
			}
			((System.Windows.Controls.Primitives.ToggleButton)RebarDetailsCheckBox).IsChecked = selectElement2DConfig_0.RebarDetails;
			((System.Windows.Controls.Primitives.ToggleButton)DetailItemsCheckBox).IsChecked = selectElement2DConfig_0.DetailItems;
			((System.Windows.Controls.Primitives.ToggleButton)BreakLinesCheckBox).IsChecked = selectElement2DConfig_0.BreakLines;
			((System.Windows.Controls.Primitives.ToggleButton)SymbolsCheckBox).IsChecked = selectElement2DConfig_0.Symbols;
			((System.Windows.Controls.Primitives.ToggleButton)DetailLinesCheckBox).IsChecked = selectElement2DConfig_0.DetailLines;
			((System.Windows.Controls.Primitives.ToggleButton)InsulationLinesCheckBox).IsChecked = selectElement2DConfig_0.InsulationLines;
			((System.Windows.Controls.Primitives.ToggleButton)FilledRegionsCheckBox).IsChecked = selectElement2DConfig_0.FilledRegions;
			((System.Windows.Controls.Primitives.ToggleButton)MaskingRegionsCheckBox).IsChecked = selectElement2DConfig_0.MaskingRegions;
		}
	}

	private SelectElement2DConfig UvcuYgjAPD()
	{
		return new SelectElement2DConfig
		{
			Dims = (((System.Windows.Controls.Primitives.ToggleButton)DimsCheckBox).IsChecked == true),
			SpotDimensions = (((System.Windows.Controls.Primitives.ToggleButton)SpotDimensionsCheckBox).IsChecked == true),
			TextNotes = (((System.Windows.Controls.Primitives.ToggleButton)TextNotesCheckBox).IsChecked == true),
			Keynotes = (((System.Windows.Controls.Primitives.ToggleButton)KeynotesCheckBox).IsChecked == true),
			Tags = (((System.Windows.Controls.Primitives.ToggleButton)TagsCheckBox).IsChecked == true),
			MultiRebar = (((UIElement)MultiRebarCheckBox).IsEnabled && ((System.Windows.Controls.Primitives.ToggleButton)MultiRebarCheckBox).IsChecked == true),
			RebarDetails = (((System.Windows.Controls.Primitives.ToggleButton)RebarDetailsCheckBox).IsChecked == true),
			DetailItems = (((System.Windows.Controls.Primitives.ToggleButton)DetailItemsCheckBox).IsChecked == true),
			BreakLines = (((System.Windows.Controls.Primitives.ToggleButton)BreakLinesCheckBox).IsChecked == true),
			Symbols = (((System.Windows.Controls.Primitives.ToggleButton)SymbolsCheckBox).IsChecked == true),
			DetailLines = (((System.Windows.Controls.Primitives.ToggleButton)DetailLinesCheckBox).IsChecked == true),
			InsulationLines = (((System.Windows.Controls.Primitives.ToggleButton)InsulationLinesCheckBox).IsChecked == true),
			FilledRegions = (((System.Windows.Controls.Primitives.ToggleButton)FilledRegionsCheckBox).IsChecked == true),
			MaskingRegions = (((System.Windows.Controls.Primitives.ToggleButton)MaskingRegionsCheckBox).IsChecked == true)
		};
	}

	private void XXludIyO3r(object sender, SelectionChangedEventArgs e)
	{
		if (!iPx1Rp1h7n && ((Selector)ConfigListBox).SelectedItem is string text && !string.IsNullOrWhiteSpace(text))
		{
			ConfigInputTextBox.Text = text;
			StatusTextBlock.Text = "Đang dùng cấu hình: " + text;
			SelectElement2DConfig selectElement2DConfig_ = SelectElement2DConfigStorage.AZcu8vQXDT(text);
			MPKuFdVPZp(selectElement2DConfig_);
		}
	}

	private void MF1up6tLZh(object sender, RoutedEventArgs e)
	{
		string text = ConfigInputTextBox.Text?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			MessageBox.Show("Vui long nhap ten cau hinh.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			return;
		}
		SelectElement2DConfig object_ = UvcuYgjAPD();
		if (SelectElement2DConfigStorage.K2bu51d94T(text, object_))
		{
			SelectElement2DConfigStorage.uudu7dVxDd(text);
			iPx1Rp1h7n = true;
			try
			{
				List<string> itemsSource = SelectElement2DConfigStorage.vnRuWSPjJO();
				((ItemsControl)ConfigListBox).ItemsSource = itemsSource;
				((Selector)ConfigListBox).SelectedItem = text;
				StatusTextBlock.Text = "Đang dùng cấu hình: " + text;
			}
			finally
			{
				iPx1Rp1h7n = false;
			}
			MessageBox.Show("Da luu cau hinh '" + text + "' thanh cong!", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void DDVutoGGV5(object sender, RoutedEventArgs e)
	{
		string text = (((Selector)ConfigListBox).SelectedItem as string) ?? ConfigInputTextBox.Text?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		if (string.Equals(text, "Mặc Định", StringComparison.OrdinalIgnoreCase))
		{
			MessageBox.Show("Khong the xoa cau hinh Mac Dinh.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (MessageBox.Show("Ban co chac chan muon xoa cau hinh '" + text + "'?", Strings.Common_Dialog_Notice, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			SelectElement2DConfigStorage.BtyuuWF3lR(text);
			iPx1Rp1h7n = true;
			try
			{
				List<string> itemsSource = SelectElement2DConfigStorage.vnRuWSPjJO();
				((ItemsControl)ConfigListBox).ItemsSource = itemsSource;
				string text2 = "Mặc Định";
				((Selector)ConfigListBox).SelectedItem = text2;
				ConfigInputTextBox.Text = text2;
				StatusTextBlock.Text = "Đang dùng cấu hình: " + text2;
				MPKuFdVPZp(SelectElement2DConfigStorage.AZcu8vQXDT(text2));
				SelectElement2DConfigStorage.uudu7dVxDd(text2);
			}
			finally
			{
				iPx1Rp1h7n = false;
			}
		}
	}

	private void xwtuzGBPqU(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OvB1VS0F6D(object sender, RoutedEventArgs e)
	{
		foreach (CheckBox item in qPR1Z3wPQD)
		{
			if (item.IsEnabled)
			{
				item.IsChecked = true;
			}
		}
	}

	private void sYu1n8fibt(object sender, RoutedEventArgs e)
	{
		foreach (CheckBox item in qPR1Z3wPQD)
		{
			if (item.IsEnabled)
			{
				item.IsChecked = false;
			}
		}
	}

	private void IiM1sKG4G5(object sender, RoutedEventArgs e)
	{
		if (qPR1Z3wPQD.Any((CheckBox cb) => cb.IsChecked == true && cb.IsEnabled))
		{
			string text = ConfigInputTextBox.Text?.Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = ((Selector)ConfigListBox).SelectedItem as string;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				SelectElement2DConfigStorage.K2bu51d94T(text, UvcuYgjAPD());
				SelectElement2DConfigStorage.uudu7dVxDd(text);
			}
			y0YvbLTqqVmsh3jiw0xe WRaTgnQb2VH = new y0YvbLTqqVmsh3jiw0xe
			{
				gwRTqg4BDyy = (((System.Windows.Controls.Primitives.ToggleButton)DimsCheckBox).IsChecked == true),
				EtoTqaQjCoY = (((System.Windows.Controls.Primitives.ToggleButton)TextNotesCheckBox).IsChecked == true),
				Keynotes = (((System.Windows.Controls.Primitives.ToggleButton)KeynotesCheckBox).IsChecked == true),
				l2tTqKMcrEs = (((System.Windows.Controls.Primitives.ToggleButton)TagsCheckBox).IsChecked == true),
				JV2TqEw6kve = (((System.Windows.Controls.Primitives.ToggleButton)SymbolsCheckBox).IsChecked == true),
				w5oTq4rv1E1 = (((System.Windows.Controls.Primitives.ToggleButton)DetailItemsCheckBox).IsChecked == true),
				QqKTqohHydQ = (((UIElement)MultiRebarCheckBox).IsEnabled && ((System.Windows.Controls.Primitives.ToggleButton)MultiRebarCheckBox).IsChecked == true),
				fNDTqkVut2U = (((System.Windows.Controls.Primitives.ToggleButton)RebarDetailsCheckBox).IsChecked == true),
				hNkTqAdFYHa = (((System.Windows.Controls.Primitives.ToggleButton)DetailLinesCheckBox).IsChecked == true),
				cN3TqFC6hiB = (((System.Windows.Controls.Primitives.ToggleButton)FilledRegionsCheckBox).IsChecked == true),
				peVTqYbRtWQ = (((System.Windows.Controls.Primitives.ToggleButton)MaskingRegionsCheckBox).IsChecked == true),
				tU6TqdCgqOK = (((System.Windows.Controls.Primitives.ToggleButton)SpotDimensionsCheckBox).IsChecked == true),
				gvrTqp7sPMW = (((System.Windows.Controls.Primitives.ToggleButton)InsulationLinesCheckBox).IsChecked == true),
				BDKTqtcd9v2 = (((System.Windows.Controls.Primitives.ToggleButton)BreakLinesCheckBox).IsChecked == true)
			};
			Hide();
			IList<Element> list;
			try
			{
				MatchFunctionSelectionFilter selectionFilter = new MatchFunctionSelectionFilter((Element element_) => c7N1HK6SuL(element_, WRaTgnQb2VH));
				list = tYl1lPNaht.Selection.PickElementsByRectangle(selectionFilter, "Keo chu nhat de quet cac doi tuong 2D");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				Close();
				return;
			}
			catch (Exception)
			{
				Close();
				return;
			}
			HashSet<int> hashSet = new HashSet<int>();
			List<ElementId> list2 = new List<ElementId>(list.Count);
			foreach (Element item2 in list)
			{
				if (item2 != null)
				{
					int item = item2.Id.bqynAg4Pog4();
					if (hashSet.Add(item))
					{
						list2.Add(item2.Id);
					}
				}
			}
			if (list2.Count > 0)
			{
				tYl1lPNaht.Selection.SetElementIds(list2);
			}
			Close();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn ít nhất một loại đối tượng để quét.", Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private bool c7N1HK6SuL(Element element_0, y0YvbLTqqVmsh3jiw0xe y0YvbLTqqVmsh3jiw0xe_0)
	{
		if (element_0 != null)
		{
			string name = element_0.GetType().Name;
			Category category = element_0.Category;
			ElementId elementId = category?.Id;
			if (!(name == "SpotDimension"))
			{
				if (y0YvbLTqqVmsh3jiw0xe_0.gwRTqg4BDyy && element_0 is Dimension)
				{
					return true;
				}
				if (y0YvbLTqqVmsh3jiw0xe_0.EtoTqaQjCoY && element_0 is TextNote)
				{
					return true;
				}
				if (!cN51U7RQYo(element_0, elementId, category, name))
				{
					if (element_0 is IndependentTag)
					{
						return y0YvbLTqqVmsh3jiw0xe_0.l2tTqKMcrEs;
					}
					if (!y0YvbLTqqVmsh3jiw0xe_0.hNkTqAdFYHa || !(element_0 is DetailLine))
					{
						if (element_0 is FamilyInstance familyInstance && elementId != null)
						{
							ElementId elementId2 = elementId;
							CategoryType categoryType = category.CategoryType;
							if (elementId2 == O1I1xVomrE)
							{
								if (y0YvbLTqqVmsh3jiw0xe_0.BDKTqtcd9v2)
								{
									string name2 = familyInstance.Name;
									if (name2 != null && name2.Length >= 5 && name2.IndexOf("Break", StringComparison.OrdinalIgnoreCase) >= 0)
									{
										return true;
									}
								}
								if (y0YvbLTqqVmsh3jiw0xe_0.w5oTq4rv1E1)
								{
									return true;
								}
							}
							if (y0YvbLTqqVmsh3jiw0xe_0.JV2TqEw6kve && categoryType == CategoryType.Annotation && elementId2 != O1I1xVomrE)
							{
								return true;
							}
						}
						if (y0YvbLTqqVmsh3jiw0xe_0.QqKTqohHydQ)
						{
							if (name.IndexOf("MultiRebar", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								return true;
							}
							if (Sfu13L5829 != null && Sfu13L5829.IsInstanceOfType(element_0))
							{
								return true;
							}
							if (category != null)
							{
								string name3 = category.Name;
								if (name3 != null && (name3.IndexOf("Multi-Rebar", StringComparison.OrdinalIgnoreCase) >= 0 || name3.IndexOf("MultiRebar", StringComparison.OrdinalIgnoreCase) >= 0))
								{
									return true;
								}
							}
						}
						if (elementId != null)
						{
							if (y0YvbLTqqVmsh3jiw0xe_0.Keynotes && elementId == aj019evgaE)
							{
								return true;
							}
							if (y0YvbLTqqVmsh3jiw0xe_0.cN3TqFC6hiB && elementId == KCB1jXJxsF)
							{
								return true;
							}
							if (y0YvbLTqqVmsh3jiw0xe_0.peVTqYbRtWQ && elementId == Ov31NqddTg)
							{
								return true;
							}
							if (y0YvbLTqqVmsh3jiw0xe_0.gvrTqp7sPMW && elementId == LBW1cvu6R0)
							{
								return true;
							}
						}
						return false;
					}
					return true;
				}
				return y0YvbLTqqVmsh3jiw0xe_0.fNDTqkVut2U;
			}
			return y0YvbLTqqVmsh3jiw0xe_0.tU6TqdCgqOK;
		}
		return false;
	}

	private bool cN51U7RQYo(Element element_0, ElementId? categoryId, Category? category, string string_0)
	{
		if (OmP1PcQ3HX != null)
		{
			try
			{
				object obj = OmP1PcQ3HX.Invoke(null, new object[1] { element_0 });
				int num;
				bool flag = default;
				if (!(obj is bool))
				{
					num = 0;
				}
				else
				{
					flag = (bool)obj;
					num = 1;
				}
				if (((uint)num & (flag ? 1u : 0u)) != 0)
				{
					return true;
				}
			}
			catch
			{
			}
		}
		if (categoryId != null)
		{
			int num2 = categoryId.bqynAg4Pog4();
			if (num2 == -2009004 || num2 == -2009620 || num2 == -2001104)
			{
				return true;
			}
			if (Enum.TryParse<BuiltInCategory>("OST_RebarBendingDetail", out var result) && num2 == (int)result)
			{
				return true;
			}
		}
		if (category != null)
		{
			string name = category.Name;
			if (!string.IsNullOrEmpty(name) && (name.IndexOf("Bending Detail", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("BendingDetail", StringComparison.OrdinalIgnoreCase) >= 0))
			{
				return true;
			}
		}
		if (string_0.IndexOf("RebarBendingDetail", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("BendingDetail", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		try
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId)
			{
				Element element = z9B1MrxUle.GetElement(typeId);
				if (element != null)
				{
					string name2 = element.GetType().Name;
					if (name2.IndexOf("RebarBendingDetail", StringComparison.OrdinalIgnoreCase) >= 0 || name2.IndexOf("BendingDetail", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
					if (element.Category?.Name != null && element.Category.Name.IndexOf("Bending Detail", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool m771LKIo7o(Element element_0)
	{
		y0YvbLTqqVmsh3jiw0xe y0YvbLTqqVmsh3jiw0xe_ = new y0YvbLTqqVmsh3jiw0xe
		{
			gwRTqg4BDyy = (((System.Windows.Controls.Primitives.ToggleButton)DimsCheckBox).IsChecked == true),
			EtoTqaQjCoY = (((System.Windows.Controls.Primitives.ToggleButton)TextNotesCheckBox).IsChecked == true),
			Keynotes = (((System.Windows.Controls.Primitives.ToggleButton)KeynotesCheckBox).IsChecked == true),
			l2tTqKMcrEs = (((System.Windows.Controls.Primitives.ToggleButton)TagsCheckBox).IsChecked == true),
			JV2TqEw6kve = (((System.Windows.Controls.Primitives.ToggleButton)SymbolsCheckBox).IsChecked == true),
			w5oTq4rv1E1 = (((System.Windows.Controls.Primitives.ToggleButton)DetailItemsCheckBox).IsChecked == true),
			QqKTqohHydQ = (((UIElement)MultiRebarCheckBox).IsEnabled && ((System.Windows.Controls.Primitives.ToggleButton)MultiRebarCheckBox).IsChecked == true),
			fNDTqkVut2U = (((System.Windows.Controls.Primitives.ToggleButton)RebarDetailsCheckBox).IsChecked == true),
			hNkTqAdFYHa = (((System.Windows.Controls.Primitives.ToggleButton)DetailLinesCheckBox).IsChecked == true),
			cN3TqFC6hiB = (((System.Windows.Controls.Primitives.ToggleButton)FilledRegionsCheckBox).IsChecked == true),
			peVTqYbRtWQ = (((System.Windows.Controls.Primitives.ToggleButton)MaskingRegionsCheckBox).IsChecked == true),
			tU6TqdCgqOK = (((System.Windows.Controls.Primitives.ToggleButton)SpotDimensionsCheckBox).IsChecked == true),
			gvrTqp7sPMW = (((System.Windows.Controls.Primitives.ToggleButton)InsulationLinesCheckBox).IsChecked == true),
			BDKTqtcd9v2 = (((System.Windows.Controls.Primitives.ToggleButton)BreakLinesCheckBox).IsChecked == true)
		};
		return c7N1HK6SuL(element_0, y0YvbLTqqVmsh3jiw0xe_);
	}

	private bool AWG1CVjTA0(IndependentTag independentTag_0)
	{
		try
		{
			ICollection<LinkElementId> taggedElementIds = independentTag_0.GetTaggedElementIds();
			if (taggedElementIds == null || taggedElementIds.Count == 0)
			{
				return false;
			}
			foreach (LinkElementId item in taggedElementIds)
			{
				ElementId hostElementId = item.HostElementId;
				if (hostElementId != ElementId.InvalidElementId)
				{
					Element element = z9B1MrxUle.GetElement(hostElementId);
					if (element != null && element.Category?.Name != null && element.Category.Name.IndexOf("Rebar", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private bool Bc61iAQGLH(IndependentTag independentTag_0)
	{
		return AWG1CVjTA0(independentTag_0);
	}

	private Element? kpt1eDgXEg(LinkElementId linkElementId_0)
	{
		if (!(linkElementId_0 == null))
		{
			ElementId hostElementId = linkElementId_0.HostElementId;
			if (hostElementId != ElementId.InvalidElementId)
			{
				return z9B1MrxUle.GetElement(hostElementId);
			}
			ElementId linkedElementId = linkElementId_0.LinkedElementId;
			if (linkedElementId != ElementId.InvalidElementId)
			{
				return (z9B1MrxUle.GetElement(linkElementId_0.LinkInstanceId) as RevitLinkInstance)?.GetLinkDocument()?.GetElement(linkedElementId);
			}
			return null;
		}
		return null;
	}


	internal static bool IVRLCih7pGsPvecJ2jb3()
	{
		return vEfkrVh7dANsSMZ0xDJu == null;
	}
}
