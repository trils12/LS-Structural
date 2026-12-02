using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Estimation.Quantity;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class RebarManagerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private class JrtEo4T6IaKaGwLYy6js
	{
		[CompilerGenerated]
		private string VnnT6yG8PXS = string.Empty;

		[CompilerGenerated]
		private string EldT6Sy5Bok = string.Empty;

		[CompilerGenerated]
		private string FZMT6Wa7lNf = string.Empty;

		private static object krg05GrZWxlVeQptHaO8;

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return VnnT6yG8PXS;
			}
			[CompilerGenerated]
			set
			{
				VnnT6yG8PXS = value;
			}
		}

		public string Section
		{
			[CompilerGenerated]
			get
			{
				return EldT6Sy5Bok;
			}
			[CompilerGenerated]
			set
			{
				EldT6Sy5Bok = value;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return FZMT6Wa7lNf;
			}
			[CompilerGenerated]
			set
			{
				FZMT6Wa7lNf = value;
			}
		}

		internal static bool AXOcWRrZ8G2m9GrKgLm6()
		{
			return krg05GrZWxlVeQptHaO8 == null;
		}
	}

	private static readonly SolidColorBrush wDTw41tfaB;

	private static readonly SolidColorBrush GquwoLGX6v;

	private readonly UIApplication DsbwkZ76HE;

	private readonly UIDocument e0VwAMfYne;

	private readonly Document nyywFLNY4j;

	private readonly IReadOnlyList<ElementId> wYFwYNWkwr;

	private readonly ObservableCollection<RebarManagerRow> eQawduJpSN = new ObservableCollection<RebarManagerRow>();

	private readonly Dictionary<ElementId, JrtEo4T6IaKaGwLYy6js> OXawpS5IJc = new Dictionary<ElementId, JrtEo4T6IaKaGwLYy6js>();

	private readonly Dictionary<ElementId, string> MyQwtvlxOM = new Dictionary<ElementId, string>();

	private bool beYwzHgbSV;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarFilterOption> JbnQVV7Y8V = new ObservableCollection<RebarFilterOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarFilterOption> IjLQn4OTy6 = new ObservableCollection<RebarFilterOption>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarFilterOption> NeFQsQJ9Vy = new ObservableCollection<RebarFilterOption>();

	private bool jJ2QHJoHec;

	private double sUJQUYBq0m = 18.0;

	private bool QMDQL77RWV;

	internal static object nBGVqDhuTXaJsLk9nAPM;

	public ObservableCollection<RebarFilterOption> CategoryFilters
	{
		[CompilerGenerated]
		get
		{
			return JbnQVV7Y8V;
		}
	}

	public ObservableCollection<RebarFilterOption> LevelFilters
	{
		[CompilerGenerated]
		get
		{
			return IjLQn4OTy6;
		}
	}

	public ObservableCollection<RebarFilterOption> HostFilters
	{
		[CompilerGenerated]
		get
		{
			return NeFQsQJ9Vy;
		}
	}

	public double DimFontSize
	{
		get
		{
			return sUJQUYBq0m;
		}
		set
		{
			if (Math.Abs(sUJQUYBq0m - value) > 0.001)
			{
				sUJQUYBq0m = value;
			}
		}
	}

	static RebarManagerWindow()
	{
		wDTw41tfaB = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#2D2D44"));
		GquwoLGX6v = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString("#353550"));
		((Freezable)wDTw41tfaB).Freeze();
		((Freezable)GquwoLGX6v).Freeze();
	}

	public RebarManagerWindow(UIApplication uiapplication_1, IReadOnlyList<ElementId> ireadOnlyList_1)
	{
		InitializeComponent();
		DsbwkZ76HE = uiapplication_1 ?? throw new ArgumentNullException("uiApp");
		e0VwAMfYne = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active document.");
		nyywFLNY4j = e0VwAMfYne.Document;
		wYFwYNWkwr = ireadOnlyList_1 ?? Array.Empty<ElementId>();
		((ItemsControl)rebarDataGrid).ItemsSource = eQawduJpSN;
		((ItemsControl)categoryFilterListBox).ItemsSource = CategoryFilters;
		((ItemsControl)levelFilterListBox).ItemsSource = LevelFilters;
		((ItemsControl)hostFilterListBox).ItemsSource = HostFilters;
		Loaded += Y4kweb92oc;
	}

	private void Y4kweb92oc(object sender, RoutedEventArgs e)
	{
		try
		{
			H0nw3rnNr1();
			if (OXawpS5IJc.Count == 0)
			{
				MessageBox.Show(Strings.Common_Msg_CannotReadElements, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
				Close();
				return;
			}
			List<Rebar> list = new FilteredElementCollector(nyywFLNY4j).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			HashSet<ElementId> hashSet = wYFwYNWkwr.ToHashSet();
			List<Rebar> list2 = new List<Rebar>();
			foreach (Rebar item in list)
			{
				try
				{
					ElementId hostId = item.GetHostId();
					if (hostId != ElementId.InvalidElementId && hashSet.Contains(hostId))
					{
						list2.Add(item);
					}
				}
				catch
				{
				}
			}
			if (list2.Count != 0)
			{
				x4IwlUQhUF(list2);
				List<RebarManagerRow> list_ = yH8wDgsdM0(list2);
				list_ = R66wbi7iWT(list_);
				foreach (RebarManagerRow item2 in list_)
				{
					eQawduJpSN.Add(item2);
				}
				beYwzHgbSV = true;
				Riuw5WatQg();
				hJdwMIFyqp();
				SRxwPXYJci();
				c0bwB5UthV();
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_NoRebarInSelection, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				Close();
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			Close();
		}
	}

	private void x4IwlUQhUF(List<Rebar> list_0)
	{
		HashSet<string> hashSet = new HashSet<string>();
		string[] array = new string[5] { "Số cấu kiện", "SO_LUONG_CAU_KIEN", "Host Count", "So_Luong_Cau_Kien", "Số lượng cấu kiện" };
		foreach (string item in array)
		{
			hashSet.Add(item);
		}
		if (list_0.Count > 0)
		{
			foreach (Rebar item2 in list_0.Take(10))
			{
				foreach (Parameter parameter in item2.Parameters)
				{
					if ((parameter.StorageType == StorageType.Integer || parameter.StorageType == StorageType.Double) && !string.IsNullOrEmpty(parameter.Definition.Name))
					{
						hashSet.Add(parameter.Definition.Name);
					}
				}
			}
		}
		((ItemsControl)paramSckComboBox).ItemsSource = hashSet.OrderBy((string n) => n).ToList();
		string text = hashSet.FirstOrDefault((string n) => n.Equals("Số cấu kiện", StringComparison.OrdinalIgnoreCase) || n.Equals("SO_LUONG_CAU_KIEN", StringComparison.OrdinalIgnoreCase) || n.Equals("Host Count", StringComparison.OrdinalIgnoreCase) || n.Equals("So_Luong_Cau_Kien", StringComparison.OrdinalIgnoreCase));
		if (text == null)
		{
			if (hashSet.Count > 0)
			{
				((Selector)paramSckComboBox).SelectedIndex = 0;
			}
		}
		else
		{
			((Selector)paramSckComboBox).SelectedItem = text;
		}
	}

	private void hJdwMIFyqp()
	{
		if (!beYwzHgbSV)
		{
			return;
		}
		int selectedIndex = ((Selector)sourceSckComboBox).SelectedIndex;
		if (selectedIndex < 0)
		{
			return;
		}
		if (selectedIndex != 2)
		{
			((UIElement)paramSckLabel).Visibility = System.Windows.Visibility.Collapsed;
			((UIElement)paramSckComboBox).Visibility = System.Windows.Visibility.Collapsed;
		}
		else
		{
			((UIElement)paramSckLabel).Visibility = System.Windows.Visibility.Visible;
			((UIElement)paramSckComboBox).Visibility = System.Windows.Visibility.Visible;
		}
		string text = ((Selector)paramSckComboBox).SelectedItem as string;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if (selectedIndex == 1)
		{
			List<string> list = new List<string>();
			foreach (ElementId item2 in wYFwYNWkwr)
			{
				Element element = nyywFLNY4j.GetElement(item2);
				if (element != null)
				{
					string item = TBdwTuNqfA(element);
					list.Add(item);
				}
			}
			foreach (string BHCT65f3OoJ in list.Distinct())
			{
				dictionary[BHCT65f3OoJ] = Enumerable.Count(list, (string m) => m == BHCT65f3OoJ);
			}
		}
		foreach (RebarManagerRow item3 in eQawduJpSN)
		{
			if (item3.GroupedRebarElements == null || item3.GroupedRebarElements.Count <= 0)
			{
				if (item3.RebarElement != null)
				{
					Parameter parameter = item3.RebarElement.LookupParameter("HT_KhoiLuongTong");
					if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.001)
					{
						Parameter parameter2 = item3.RebarElement.LookupParameter("HT_SoCK");
						Parameter parameter3 = item3.RebarElement.LookupParameter("HT_DaiTong");
						Parameter parameter4 = item3.RebarElement.LookupParameter("HT_KhoiLuong1CK");
						int num = ((parameter2 == null || !parameter2.HasValue) ? 1 : ((int)Math.Round(parameter2.AsDouble())));
						if (num <= 0)
						{
							num = 1;
						}
						double weight1Caukien = ((parameter4 != null && parameter4.HasValue) ? parameter4.AsDouble() : 0.0);
						double weightTotal = parameter.AsDouble();
						double num2 = ((parameter3 != null && parameter3.HasValue) ? (parameter3.AsDouble() * 304.8) : 0.0);
						item3.NumOfCaukien = num;
						item3.QtyPerCaukien = item3.RawQuantity;
						item3.Quantity = item3.RawQuantity * num;
						item3.RawTotalLength = num2;
						item3.TotalBarLength = (num2 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
						item3.BarLength = (item3.RawLength = num2 / (double)(item3.RawQuantity * num)).ToString("F1", CultureInfo.InvariantCulture);
						item3.Weight1Caukien = weight1Caukien;
						item3.WeightTotal = weightTotal;
						continue;
					}
				}
				int num4 = 1;
				if (selectedIndex != 0)
				{
					if (selectedIndex == 1)
					{
						num4 = ((!dictionary.TryGetValue(item3.HostMark, out var value)) ? 1 : ((value <= 0) ? 1 : value));
					}
					else if (selectedIndex == 2 && !string.IsNullOrEmpty(text) && item3.RebarElement != null)
					{
						try
						{
							Parameter parameter5 = item3.RebarElement.LookupParameter(text);
							if (parameter5 != null && parameter5.HasValue)
							{
								num4 = ((parameter5.StorageType != StorageType.Integer) ? ((int)Math.Round(parameter5.AsDouble())) : parameter5.AsInteger());
								if (num4 <= 0)
								{
									num4 = 1;
								}
							}
						}
						catch
						{
							num4 = 1;
						}
					}
				}
				else
				{
					num4 = 1;
				}
				item3.NumOfCaukien = num4;
				if (selectedIndex != 1)
				{
					item3.QtyPerCaukien = item3.RawQuantity;
					item3.Quantity = item3.QtyPerCaukien * num4;
				}
				else
				{
					item3.QtyPerCaukien = (int)Math.Round((double)item3.RawQuantity / (double)num4);
					if (item3.QtyPerCaukien <= 0)
					{
						item3.QtyPerCaukien = 1;
					}
					item3.Quantity = item3.QtyPerCaukien * num4;
				}
				double num5 = (item3.RawTotalLength = item3.RawLength * (double)item3.Quantity);
				item3.TotalBarLength = (num5 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
				double result = 0.0;
				double.TryParse(item3.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
				double num7 = W8MwwioQ2s(result);
				item3.Weight1Caukien = item3.RawLength * (double)item3.QtyPerCaukien / 1000.0 * num7;
				item3.WeightTotal = num5 / 1000.0 * num7;
				continue;
			}
			int num8 = 1;
			if (selectedIndex == 0)
			{
				num8 = 1;
			}
			else if (selectedIndex == 1)
			{
				num8 = ((!dictionary.TryGetValue(item3.HostMark, out var value2)) ? 1 : ((value2 <= 0) ? 1 : value2));
			}
			else if (selectedIndex == 2 && !string.IsNullOrEmpty(text))
			{
				try
				{
					Parameter parameter6 = item3.GroupedRebarElements.First().LookupParameter(text);
					if (parameter6 != null && parameter6.HasValue)
					{
						num8 = ((parameter6.StorageType == StorageType.Integer) ? parameter6.AsInteger() : ((int)Math.Round(parameter6.AsDouble())));
						if (num8 <= 0)
						{
							num8 = 1;
						}
					}
				}
				catch
				{
					num8 = 1;
				}
			}
			item3.NumOfCaukien = num8;
			double num9 = 0.0;
			double num10 = 0.0;
			double num11 = 0.0;
			int num12 = 0;
			int num13 = 0;
			double result2 = 0.0;
			double.TryParse(item3.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
			double num14 = W8MwwioQ2s(result2);
			foreach (Rebar groupedRebarElement in item3.GroupedRebarElements)
			{
				Parameter parameter7 = groupedRebarElement.LookupParameter("HT_KhoiLuongTong");
				Parameter parameter8 = groupedRebarElement.LookupParameter("HT_SoCK");
				Parameter parameter9 = groupedRebarElement.LookupParameter("HT_DaiTong");
				Parameter parameter10 = groupedRebarElement.LookupParameter("HT_KhoiLuong1CK");
				int num15 = 1;
				try
				{
					num15 = groupedRebarElement.Quantity;
				}
				catch
				{
				}
				double num16 = 0.0;
				try
				{
					Parameter parameter11 = groupedRebarElement.LookupParameter("Bar Length");
					if (parameter11 != null)
					{
						if (parameter11 != null)
						{
							goto IL_02ad;
						}
					}
					else
					{
						parameter11 = groupedRebarElement.LookupParameter("Length");
						if (parameter11 != null)
						{
							goto IL_02ad;
						}
					}
					double num17 = 0.0;
					goto IL_02d9;
					IL_02d9:
					num16 = num17;
					continue;
					IL_02ad:
					num17 = parameter11.AsDouble() * 304.8;
					goto IL_02d9;
				}
				catch
				{
				}
				if (parameter7 == null || !parameter7.HasValue || parameter7.AsDouble() <= 0.001)
				{
					int num18 = num15;
					if (selectedIndex == 1)
					{
						num18 = (int)Math.Round((double)num15 / (double)num8);
						if (num18 <= 0)
						{
							num18 = 1;
						}
					}
					int num19 = num18 * num8;
					double num20 = num16 * (double)num19;
					num11 += num20;
					num13 += num18;
					num12 += num19;
					num9 += num16 * (double)num18 / 1000.0 * num14;
					num10 += num20 / 1000.0 * num14;
				}
				else
				{
					int num21 = ((parameter8 == null || !parameter8.HasValue) ? 1 : ((int)Math.Round(parameter8.AsDouble())));
					if (num21 <= 0)
					{
						num21 = 1;
					}
					double num22 = ((parameter10 != null && parameter10.HasValue) ? parameter10.AsDouble() : 0.0);
					double num23 = parameter7.AsDouble();
					double num24 = ((parameter9 != null && parameter9.HasValue) ? (parameter9.AsDouble() * 304.8) : 0.0);
					num9 += num22;
					num10 += num23;
					num11 += num24;
					num13 += num15;
					num12 += num15 * num21;
				}
			}
			item3.QtyPerCaukien = num13;
			item3.Quantity = num12;
			item3.RawTotalLength = num11;
			item3.TotalBarLength = (num11 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
			item3.Weight1Caukien = num9;
			item3.WeightTotal = num10;
		}
		c0bwB5UthV();
	}

	private void VA7w9MuQmI(object sender, SelectionChangedEventArgs e)
	{
		hJdwMIFyqp();
	}

	private void AEdwxdswah(object sender, SelectionChangedEventArgs e)
	{
		hJdwMIFyqp();
	}

	private void bN1wm1DGTX(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox { DataContext: RebarManagerRow dataContext } textBox) || !int.TryParse(textBox.Text, out var result) || result <= 0)
		{
			return;
		}
		dataContext.NumOfCaukien = result;
		if (dataContext.GroupedRebarElements == null || dataContext.GroupedRebarElements.Count <= 0)
		{
			if (dataContext.RebarElement != null)
			{
				Parameter parameter = dataContext.RebarElement.LookupParameter("HT_KhoiLuongTong");
				if (parameter != null && parameter.HasValue && parameter.AsDouble() > 0.001)
				{
					Parameter parameter2 = dataContext.RebarElement.LookupParameter("HT_SoCK");
					Parameter parameter3 = dataContext.RebarElement.LookupParameter("HT_DaiTong");
					Parameter parameter4 = dataContext.RebarElement.LookupParameter("HT_KhoiLuong1CK");
					int num = ((parameter2 == null || !parameter2.HasValue) ? 1 : ((int)Math.Round(parameter2.AsDouble())));
					if (num <= 0)
					{
						num = 1;
					}
					double num2 = ((parameter4 == null || !parameter4.HasValue) ? 0.0 : parameter4.AsDouble());
					double num3 = ((parameter3 == null || !parameter3.HasValue) ? 0.0 : (parameter3.AsDouble() * 304.8)) / (double)(dataContext.RawQuantity * num);
					dataContext.QtyPerCaukien = dataContext.RawQuantity;
					dataContext.Quantity = dataContext.RawQuantity * result;
					double num4 = (dataContext.RawTotalLength = num3 * (double)dataContext.RawQuantity * (double)result);
					dataContext.TotalBarLength = (num4 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
					dataContext.Weight1Caukien = num2;
					dataContext.WeightTotal = num2 * (double)result;
					c0bwB5UthV();
					return;
				}
			}
			if (((Selector)sourceSckComboBox).SelectedIndex == 1)
			{
				dataContext.QtyPerCaukien = (int)Math.Round((double)dataContext.RawQuantity / (double)result);
				if (dataContext.QtyPerCaukien <= 0)
				{
					dataContext.QtyPerCaukien = 1;
				}
				dataContext.Quantity = dataContext.QtyPerCaukien * result;
			}
			else
			{
				dataContext.Quantity = dataContext.QtyPerCaukien * result;
			}
			double num6 = (dataContext.RawTotalLength = dataContext.RawLength * (double)dataContext.Quantity);
			dataContext.TotalBarLength = (num6 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
			double result2 = 0.0;
			double.TryParse(dataContext.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
			double num8 = W8MwwioQ2s(result2);
			dataContext.Weight1Caukien = dataContext.RawLength * (double)dataContext.QtyPerCaukien / 1000.0 * num8;
			dataContext.WeightTotal = num6 / 1000.0 * num8;
			c0bwB5UthV();
			return;
		}
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		int num12 = 0;
		int num13 = 0;
		double result3 = 0.0;
		double.TryParse(dataContext.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result3);
		double num14 = W8MwwioQ2s(result3);
		foreach (Rebar groupedRebarElement in dataContext.GroupedRebarElements)
		{
			Parameter parameter5 = groupedRebarElement.LookupParameter("HT_KhoiLuongTong");
			Parameter parameter6 = groupedRebarElement.LookupParameter("HT_SoCK");
			Parameter parameter7 = groupedRebarElement.LookupParameter("HT_DaiTong");
			Parameter parameter8 = groupedRebarElement.LookupParameter("HT_KhoiLuong1CK");
			int num15 = 1;
			try
			{
				num15 = groupedRebarElement.Quantity;
			}
			catch
			{
			}
			double num16 = 0.0;
			try
			{
				Parameter parameter9 = groupedRebarElement.LookupParameter("Bar Length");
				if (parameter9 == null)
				{
					parameter9 = groupedRebarElement.LookupParameter("Length");
					if (parameter9 == null)
					{
						goto IL_00b4;
					}
				}
				else if (parameter9 == null)
				{
					goto IL_00b4;
				}
				double num17 = parameter9.AsDouble() * 304.8;
				goto IL_00d2;
				IL_00d2:
				num16 = num17;
				continue;
				IL_00b4:
				num17 = 0.0;
				goto IL_00d2;
			}
			catch
			{
			}
			if (parameter5 == null || !parameter5.HasValue || !(parameter5.AsDouble() > 0.001))
			{
				int selectedIndex = ((Selector)sourceSckComboBox).SelectedIndex;
				int num18 = num15;
				if (selectedIndex == 1)
				{
					num18 = (int)Math.Round((double)num15 / (double)result);
					if (num18 <= 0)
					{
						num18 = 1;
					}
				}
				int num19 = num18 * result;
				double num20 = num16 * (double)num19;
				num11 += num20;
				num13 += num18;
				num12 += num19;
				num9 += num16 * (double)num18 / 1000.0 * num14;
				num10 += num20 / 1000.0 * num14;
			}
			else
			{
				int num21 = ((parameter6 == null || !parameter6.HasValue) ? 1 : ((int)Math.Round(parameter6.AsDouble())));
				if (num21 <= 0)
				{
					num21 = 1;
				}
				double num22 = ((parameter8 == null || !parameter8.HasValue) ? 0.0 : parameter8.AsDouble());
				double num23 = ((parameter7 != null && parameter7.HasValue) ? (parameter7.AsDouble() * 304.8) : 0.0) / (double)(num15 * num21);
				num13 += num15;
				num12 += num15 * result;
				double num24 = num23 * (double)num15 * (double)result;
				num11 += num24;
				num9 += num22;
				num10 += num22 * (double)result;
			}
		}
		dataContext.QtyPerCaukien = num13;
		dataContext.Quantity = num12;
		dataContext.RawTotalLength = num11;
		dataContext.TotalBarLength = (num11 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
		dataContext.Weight1Caukien = num9;
		dataContext.WeightTotal = num10;
		c0bwB5UthV();
	}

	private string Ltxwj2JnsA(Element element_0)
	{
		if (element_0 == null)
		{
			return "N/A";
		}
		ElementId levelId = element_0.LevelId;
		if (levelId != ElementId.InvalidElementId)
		{
			Element element = nyywFLNY4j.GetElement(levelId);
			if (element != null && !string.IsNullOrEmpty(element.Name))
			{
				return element.Name;
			}
		}
		BuiltInParameter[] array = new BuiltInParameter[5]
		{
			BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM,
			BuiltInParameter.FAMILY_BASE_LEVEL_PARAM,
			BuiltInParameter.SCHEDULE_LEVEL_PARAM,
			BuiltInParameter.LEVEL_PARAM,
			BuiltInParameter.WALL_BASE_CONSTRAINT
		};
		int num = 0;
		Element element2;
		while (true)
		{
			if (num < array.Length)
			{
				BuiltInParameter parameterId = array[num];
				Parameter parameter = element_0.get_Parameter(parameterId);
				if (parameter != null && parameter.HasValue)
				{
					ElementId elementId = parameter.AsElementId();
					if (elementId != ElementId.InvalidElementId)
					{
						element2 = nyywFLNY4j.GetElement(elementId);
						if (element2 != null && !string.IsNullOrEmpty(element2.Name))
						{
							break;
						}
					}
				}
				num++;
				continue;
			}
			return "N/A";
		}
		return element2.Name;
	}

	private string YoswN6LuNq(Rebar rebar_0, Element element_0)
	{
		if (rebar_0 != null)
		{
			try
			{
				Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					string text = parameter.AsString();
					if (!string.IsNullOrWhiteSpace(text))
					{
						return text;
					}
				}
			}
			catch
			{
			}
			try
			{
				Parameter parameter2 = rebar_0.LookupParameter("Partition") ?? rebar_0.LookupParameter("PARTITION");
				if (parameter2 != null && parameter2.HasValue)
				{
					string text2 = parameter2.AsString();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						return text2;
					}
				}
			}
			catch
			{
			}
			if (element_0 != null)
			{
				try
				{
					Parameter parameter3 = element_0.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
					if (parameter3 != null && parameter3.HasValue)
					{
						string text3 = parameter3.AsString();
						if (!string.IsNullOrWhiteSpace(text3))
						{
							return text3;
						}
					}
				}
				catch
				{
				}
				try
				{
					Parameter parameter4 = element_0.LookupParameter("Partition") ?? element_0.LookupParameter("PARTITION");
					if (parameter4 != null && parameter4.HasValue)
					{
						string text4 = parameter4.AsString();
						if (!string.IsNullOrWhiteSpace(text4))
						{
							return text4;
						}
					}
				}
				catch
				{
				}
				if (OXawpS5IJc.TryGetValue(element_0.Id, out var value) && !string.IsNullOrWhiteSpace(value.Mark) && value.Mark != "N/A")
				{
					return value.Mark;
				}
				try
				{
					Parameter parameter5 = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter5 != null && parameter5.HasValue)
					{
						string text5 = parameter5.AsString();
						if (!string.IsNullOrWhiteSpace(text5))
						{
							return text5;
						}
					}
				}
				catch
				{
				}
			}
			return "N/A";
		}
		return "N/A";
	}

	private string TYIwcsiqNR(Rebar rebar_0, Element element_0)
	{
		if (rebar_0 == null)
		{
			return "N/A";
		}
		string[] array = new string[7] { "Schedule Level", "Tầng", "Level", "TẦNG", "TẦNG CẤU KIỆN", "Tang", "Tang cau kien" };
		foreach (string name in array)
		{
			try
			{
				Parameter parameter = rebar_0.LookupParameter(name);
				if (parameter == null || !parameter.HasValue)
				{
					continue;
				}
				if (parameter.StorageType != StorageType.String)
				{
					if (parameter.StorageType != StorageType.ElementId)
					{
						continue;
					}
					ElementId elementId = parameter.AsElementId();
					if (elementId != ElementId.InvalidElementId)
					{
						Element element = nyywFLNY4j.GetElement(elementId);
						if (element != null && !string.IsNullOrEmpty(element.Name))
						{
							return element.Name;
						}
					}
					continue;
				}
				string text = parameter.AsString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text;
				}
			}
			catch
			{
			}
		}
		BuiltInParameter[] array2 = new BuiltInParameter[3]
		{
			BuiltInParameter.SCHEDULE_LEVEL_PARAM,
			BuiltInParameter.LEVEL_PARAM,
			BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM
		};
		foreach (BuiltInParameter parameterId in array2)
		{
			try
			{
				Parameter parameter2 = ((Element)rebar_0).get_Parameter(parameterId);
				if (parameter2 == null || !parameter2.HasValue)
				{
					continue;
				}
				ElementId elementId2 = parameter2.AsElementId();
				if (elementId2 != ElementId.InvalidElementId)
				{
					Element element2 = nyywFLNY4j.GetElement(elementId2);
					if (element2 != null && !string.IsNullOrEmpty(element2.Name))
					{
						return element2.Name;
					}
				}
			}
			catch
			{
			}
		}
		if (element_0 == null)
		{
			return "N/A";
		}
		return Ltxwj2JnsA(element_0);
	}

	private string TBdwTuNqfA(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				foreach (Rebar item in (from Rebar r in new FilteredElementCollector(nyywFLNY4j).OfClass(typeof(Rebar))
					where r.GetHostId() == element_0.Id
					select r).ToList())
				{
					string text = YoswN6LuNq(item, element_0);
					if (!string.IsNullOrWhiteSpace(text) && text != "N/A")
					{
						return text;
					}
				}
			}
			catch
			{
			}
			if (!OXawpS5IJc.TryGetValue(element_0.Id, out var value) || string.IsNullOrWhiteSpace(value.Mark) || !(value.Mark != "N/A"))
			{
				try
				{
					Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null && parameter.HasValue)
					{
						string text2 = parameter.AsString();
						if (!string.IsNullOrWhiteSpace(text2))
						{
							return text2;
						}
					}
				}
				catch
				{
				}
				return "N/A";
			}
			return value.Mark;
		}
		return "N/A";
	}

	private void H0nw3rnNr1()
	{
		foreach (ElementId item in wYFwYNWkwr)
		{
			Element element = nyywFLNY4j.GetElement(item);
			if (element == null)
			{
				continue;
			}
			Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			string mark = ((parameter != null && parameter.HasValue) ? parameter.AsString() : "N/A");
			string section = "N/A";
			Category category = element.Category;
			if (category != null)
			{
				int num = category.Id.bqynAg4Pog4();
				Element element2 = nyywFLNY4j.GetElement(element.GetTypeId());
				if (element2 != null)
				{
					if (num == -2001320 || num == -2001330)
					{
						Parameter parameter2 = element2.LookupParameter("b");
						Parameter parameter3 = element2.LookupParameter("h");
						if (parameter2 != null && parameter3 != null && parameter2.HasValue && parameter3.HasValue)
						{
							double value = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
							double value2 = UnitUtils.ConvertFromInternalUnits(parameter3.AsDouble(), UnitTypeId.Millimeters);
							section = $"{value:F0}x{value2:F0}";
						}
						else
						{
							parameter2 = element2.LookupParameter("Width") ?? element2.LookupParameter("B");
							parameter3 = element2.LookupParameter("Height") ?? element2.LookupParameter("H");
							if (parameter2 != null && parameter3 != null && parameter2.HasValue && parameter3.HasValue)
							{
								double value3 = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters);
								double value4 = UnitUtils.ConvertFromInternalUnits(parameter3.AsDouble(), UnitTypeId.Millimeters);
								section = $"{value3:F0}x{value4:F0}";
							}
						}
					}
					else if (num != -2000011)
					{
						if (num != -2000032)
						{
							if (num == -2000151)
							{
								Parameter parameter4 = element2.LookupParameter("b") ?? element2.LookupParameter("Width");
								Parameter parameter5 = element2.LookupParameter("h") ?? element2.LookupParameter("Height");
								if (parameter4 == null || parameter5 == null || !parameter4.HasValue || !parameter5.HasValue)
								{
									section = element2.Name;
								}
								else
								{
									double value5 = UnitUtils.ConvertFromInternalUnits(parameter4.AsDouble(), UnitTypeId.Millimeters);
									double value6 = UnitUtils.ConvertFromInternalUnits(parameter5.AsDouble(), UnitTypeId.Millimeters);
									section = $"{value5:F0}x{value6:F0}";
								}
							}
						}
						else
						{
							Parameter parameter6 = element2.LookupParameter("Thickness");
							if (parameter6 != null && parameter6.HasValue)
							{
								double value7 = UnitUtils.ConvertFromInternalUnits(parameter6.AsDouble(), UnitTypeId.Millimeters);
								section = $"Dày {value7:F0}";
							}
						}
					}
					else
					{
						Parameter parameter7 = element2.get_Parameter(BuiltInParameter.WALL_ATTR_WIDTH_PARAM);
						if (parameter7 != null && parameter7.HasValue)
						{
							double value8 = UnitUtils.ConvertFromInternalUnits(parameter7.AsDouble(), UnitTypeId.Millimeters);
							section = $"Dày {value8:F0}";
						}
					}
				}
			}
			string levelName = Ltxwj2JnsA(element);
			OXawpS5IJc[item] = new JrtEo4T6IaKaGwLYy6js
			{
				Mark = mark,
				Section = section,
				LevelName = levelName
			};
		}
	}

	private void UV8wZoF5Hk()
	{
		if (jJ2QHJoHec)
		{
			return;
		}
		jJ2QHJoHec = true;
		try
		{
			List<string> P4FT6KiwM5K = (from f in CategoryFilters
				where f.IsSelected
				select f.Name).ToList();
			List<string> K5UT6Ouxltx = (from f in LevelFilters
				where f.IsSelected
				select f.Name).ToList();
			List<string> qOAT6gfj2ar = (from f in HostFilters
				where f.IsSelected
				select f.Name).ToList();
			bool QCVT6apUIKw = P4FT6KiwM5K.Count > 0;
			bool Ug8T67mb74i = K5UT6Ouxltx.Count > 0;
			bool M9UT6q0rlqc = qOAT6gfj2ar.Count > 0;
			foreach (RebarFilterOption ioTT642UDEB in CategoryFilters)
			{
				ioTT642UDEB.IsVisible = eQawduJpSN.Any((RebarManagerRow item) => item.CategoryName == ioTT642UDEB.Name && (!Ug8T67mb74i || K5UT6Ouxltx.Contains(item.LevelName)) && (!M9UT6q0rlqc || qOAT6gfj2ar.Contains(item.HostMark)));
			}
			foreach (RebarFilterOption FD1T6AnkfBS in LevelFilters)
			{
				FD1T6AnkfBS.IsVisible = eQawduJpSN.Any((RebarManagerRow item) =>
				{
					if (!(item.LevelName == FD1T6AnkfBS.Name) || (QCVT6apUIKw && !P4FT6KiwM5K.Contains(item.CategoryName)))
					{
						return false;
					}
					return !M9UT6q0rlqc || qOAT6gfj2ar.Contains(item.HostMark);
				});
			}
			foreach (RebarFilterOption KfBT6d5kdHt in HostFilters)
			{
				KfBT6d5kdHt.IsVisible = eQawduJpSN.Any((RebarManagerRow item) =>
				{
					if (!(item.HostMark == KfBT6d5kdHt.Name) || (QCVT6apUIKw && !P4FT6KiwM5K.Contains(item.CategoryName)))
					{
						return false;
					}
					return !Ug8T67mb74i || K5UT6Ouxltx.Contains(item.LevelName);
				});
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
	}

	private void SRxwPXYJci()
	{
		CategoryFilters.Clear();
		LevelFilters.Clear();
		HostFilters.Clear();
		foreach (string item in from x in eQawduJpSN.Select((RebarManagerRow x) => x.CategoryName).Distinct()
			orderby x
			select x)
		{
			RebarFilterOption rebarFilterOption = new RebarFilterOption
			{
				Name = item,
				IsSelected = true
			};
			rebarFilterOption.PropertyChanged += DvxwRZ9XJN;
			CategoryFilters.Add(rebarFilterOption);
		}
		foreach (string item2 in from x in eQawduJpSN.Select((RebarManagerRow x) => x.LevelName).Distinct()
			orderby x
			select x)
		{
			RebarFilterOption rebarFilterOption2 = new RebarFilterOption
			{
				Name = item2,
				IsSelected = true
			};
			rebarFilterOption2.PropertyChanged += DvxwRZ9XJN;
			LevelFilters.Add(rebarFilterOption2);
		}
		foreach (string item3 in from x in eQawduJpSN.Select((RebarManagerRow x) => x.HostMark).Distinct()
			orderby x
			select x)
		{
			RebarFilterOption rebarFilterOption3 = new RebarFilterOption
			{
				Name = item3,
				IsSelected = true
			};
			rebarFilterOption3.PropertyChanged += DvxwRZ9XJN;
			HostFilters.Add(rebarFilterOption3);
		}
		UV8wZoF5Hk();
	}

	private void DvxwRZ9XJN(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected")
		{
			UV8wZoF5Hk();
			xiWwJDcJ4G();
		}
	}

	private void xiWwJDcJ4G()
	{
		if (!beYwzHgbSV)
		{
			return;
		}
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)rebarDataGrid).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		defaultView.Filter = (object object_2) =>
		{
			RebarManagerRow ld6TrnN5Wr6 = object_2 as RebarManagerRow;
			if (ld6TrnN5Wr6 != null)
			{
				bool num = !CategoryFilters.Any() || CategoryFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.CategoryName);
				bool flag = !LevelFilters.Any() || LevelFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.LevelName);
				bool flag2 = !HostFilters.Any() || HostFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.HostMark);
				return num & flag & flag2;
			}
			return false;
		};
		c0bwB5UthV();
	}

	private List<RebarManagerRow> yH8wDgsdM0(List<Rebar> list_0)
	{
		List<RebarManagerRow> list = new List<RebarManagerRow>();
		foreach (Rebar rebar in list_0)
		{
			ElementId hostId = rebar.GetHostId();
			if (hostId == ElementId.InvalidElementId)
			{
				continue;
			}
			Element element = nyywFLNY4j.GetElement(hostId);
			if (element == null)
			{
				continue;
			}
			string rebarNumber = "N/A";
			try
			{
				Parameter parameter = rebar.LookupParameter("Rebar Number");
				if (parameter != null && parameter.HasValue)
				{
					rebarNumber = parameter.AsString() ?? parameter.AsInteger().ToString();
				}
			}
			catch
			{
			}
			ElementId typeId = rebar.GetTypeId();
			RebarBarType rebarBarType = nyywFLNY4j.GetElement(typeId) as RebarBarType;
			string text = "N/A";
			if (rebarBarType != null)
			{
				try
				{
					Parameter parameter2 = ((Element)rebarBarType).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter2 != null && parameter2.HasValue)
					{
						text = UnitUtils.ConvertFromInternalUnits(parameter2.AsDouble(), UnitTypeId.Millimeters).ToString("F1", CultureInfo.InvariantCulture);
					}
				}
				catch
				{
					try
					{
						Parameter parameter3 = rebarBarType.LookupParameter("Bar Diameter");
						if (parameter3 != null && parameter3.HasValue)
						{
							text = UnitUtils.ConvertFromInternalUnits(parameter3.AsDouble(), UnitTypeId.Millimeters).ToString("F1", CultureInfo.InvariantCulture);
						}
					}
					catch
					{
					}
				}
			}
			int quantity = rebar.Quantity;
			string barLength = "N/A";
			double num = 0.0;
			try
			{
				Parameter parameter4 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
				if (parameter4 == null || !parameter4.HasValue)
				{
					try
					{
						IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
						if (centerlineCurves != null && centerlineCurves.Count > 0)
						{
							num = UnitUtils.ConvertFromInternalUnits(centerlineCurves.Sum((Curve c) => c.Length), UnitTypeId.Millimeters);
							barLength = num.ToString("F1", CultureInfo.InvariantCulture);
						}
					}
					catch
					{
					}
				}
				else
				{
					num = UnitUtils.ConvertFromInternalUnits(parameter4.AsDouble(), UnitTypeId.Millimeters);
					barLength = num.ToString("F1", CultureInfo.InvariantCulture);
				}
			}
			catch
			{
			}
			double num2 = num * (double)quantity;
			string totalBarLength = num2.ToString("F1", CultureInfo.InvariantCulture);
			ElementId shapeId = rebar.GetShapeId();
			string shape = "N/A";
			if (!(shapeId != ElementId.InvalidElementId))
			{
				goto IL_01f7;
			}
			Element element2 = nyywFLNY4j.GetElement(shapeId);
			object obj6;
			if (element2 != null)
			{
				obj6 = element2.Name;
				if (obj6 != null)
				{
					goto IL_0696;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = "N/A";
			goto IL_0696;
			IL_01f7:
			string hookAtStart = "None";
			string hookAtEnd = "None";
			try
			{
				ElementId hookTypeId = rebar.GetHookTypeId(0);
				if (hookTypeId != ElementId.InvalidElementId && nyywFLNY4j.GetElement(hookTypeId) is RebarHookType { Name: var text2 })
				{
					if (text2 == null)
					{
						text2 = "None";
					}
					hookAtStart = text2;
				}
				ElementId hookTypeId2 = rebar.GetHookTypeId(1);
				if (hookTypeId2 != ElementId.InvalidElementId && nyywFLNY4j.GetElement(hookTypeId2) is RebarHookType { Name: var text3 })
				{
					if (text3 == null)
					{
						text3 = "None";
					}
					hookAtEnd = text3;
				}
			}
			catch
			{
			}
			string spacing = "";
			try
			{
				Parameter parameter5 = rebar.LookupParameter("Spacing");
				if (parameter5 != null && parameter5.HasValue)
				{
					spacing = UnitUtils.ConvertFromInternalUnits(parameter5.AsDouble(), UnitTypeId.Millimeters).ToString("F1", CultureInfo.InvariantCulture);
				}
			}
			catch
			{
			}
			Func<string, string> func = (string dimName) =>
			{
				try
				{
					Parameter parameter10 = rebar.LookupParameter(dimName);
					if (parameter10 != null && parameter10.HasValue)
					{
						return UnitUtils.ConvertFromInternalUnits(parameter10.AsDouble(), UnitTypeId.Millimeters).ToString("F1", CultureInfo.InvariantCulture);
					}
				}
				catch
				{
				}
				return "0.0";
			};
			string categoryName = "Khác";
			if (element.Category != null)
			{
				int num3 = element.Category.Id.bqynAg4Pog4();
				if (num3 == -2001320)
				{
					categoryName = "Dầm";
				}
				else if (num3 == -2001330)
				{
					categoryName = "Cột";
				}
				else if (num3 == -2000011)
				{
					categoryName = "Vách";
				}
				else if (num3 == -2000032)
				{
					categoryName = "Sàn";
				}
				else if (num3 == -2001300)
				{
					categoryName = "Móng";
				}
				else
				{
					categoryName = ((num3 == -2000151) ? "Móng" : element.Category.Name);
				}
			}
			ImageSource shapeImage = null;
			try
			{
				shapeImage = RebarShapeImageRenderer.p78eC1kFr5p(rebar, bool_0: false, DimFontSize);
			}
			catch
			{
			}
			double result = 0.0;
			double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
			double num4 = W8MwwioQ2s(result);
			Parameter parameter6 = rebar.LookupParameter("HT_SoCK");
			Parameter parameter7 = rebar.LookupParameter("HT_DaiTong");
			Parameter parameter8 = rebar.LookupParameter("HT_KhoiLuong1CK");
			Parameter parameter9 = rebar.LookupParameter("HT_KhoiLuongTong");
			bool flag = parameter9 != null && parameter9.HasValue && parameter9.AsDouble() > 0.001;
			int num5 = 1;
			double num6 = 0.0;
			double num7 = 0.0;
			if (!flag)
			{
				num6 = num * (double)quantity / 1000.0 * num4;
				num7 = num2 / 1000.0 * num4;
			}
			else
			{
				num5 = ((parameter6 == null || !parameter6.HasValue) ? 1 : ((int)Math.Round(parameter6.AsDouble())));
				if (num5 <= 0)
				{
					num5 = 1;
				}
				num6 = ((parameter8 != null && parameter8.HasValue) ? parameter8.AsDouble() : 0.0);
				num7 = parameter9.AsDouble();
				num2 = ((parameter7 != null && parameter7.HasValue) ? (parameter7.AsDouble() * 304.8) : 0.0);
				totalBarLength = (num2 / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
				double num8 = num2 / (double)(quantity * num5);
				num = num8;
				barLength = num8.ToString("F1", CultureInfo.InvariantCulture);
			}
			string levelName = TYIwcsiqNR(rebar, element);
			string hostMark = YoswN6LuNq(rebar, element);
			list.Add(new RebarManagerRow
			{
				HostMark = hostMark,
				CategoryName = categoryName,
				LevelName = levelName,
				RebarNumber = rebarNumber,
				Diameter = text,
				Shape = shape,
				HookAtStart = hookAtStart,
				HookAtEnd = hookAtEnd,
				Quantity = ((!flag) ? quantity : (quantity * num5)),
				QtyPerCaukien = quantity,
				NumOfCaukien = num5,
				Spacing = spacing,
				BarLength = barLength,
				TotalBarLength = totalBarLength,
				Weight1Caukien = num6,
				WeightTotal = num7,
				A = func("A"),
				B = func("B"),
				C = func("C"),
				D = func("D"),
				E = func("E"),
				F = func("F"),
				G = func("G"),
				H = func("H"),
				J = func("J"),
				K = func("K"),
				O = func("O"),
				R = func("R"),
				RawQuantity = quantity,
				RawLength = num,
				RawTotalLength = num2,
				RebarElementId = rebar.Id,
				HostElementId = hostId,
				RebarElement = rebar,
				ShapeImage = shapeImage
			});
			continue;
			IL_0696:
			shape = (string)obj6;
			goto IL_01f7;
		}
		return list;
	}

	private List<RebarManagerRow> R66wbi7iWT(List<RebarManagerRow> list_0)
	{
		return (from x in list_0
			group x by new
			{
				x.CategoryName, x.LevelName, x.HostMark, x.RebarNumber, x.Diameter, x.Shape, x.HookAtStart, x.HookAtEnd, x.Spacing, x.BarLength,
				x.A, x.B, x.C, x.D, x.E, x.F, x.G, x.H, x.J, x.K,
				x.O, x.R
			}).Select(g =>
		{
			RebarManagerRow rebarManagerRow2 = g.First();
			List<Rebar> groupedRebarElements = (from x in g
				select x.RebarElement into e
				where e != null
				select e).Cast<Rebar>().ToList();
			RebarManagerRow rebarManagerRow3 = new RebarManagerRow
			{
				HostMark = g.Key.HostMark,
				CategoryName = g.Key.CategoryName,
				LevelName = rebarManagerRow2.LevelName,
				RebarNumber = g.Key.RebarNumber,
				Diameter = g.Key.Diameter,
				Shape = g.Key.Shape,
				HookAtStart = g.Key.HookAtStart,
				HookAtEnd = g.Key.HookAtEnd,
				Spacing = g.Key.Spacing,
				BarLength = g.Key.BarLength,
				A = g.Key.A,
				B = g.Key.B,
				C = g.Key.C,
				D = g.Key.D,
				E = g.Key.E,
				F = g.Key.F,
				G = g.Key.G,
				H = g.Key.H,
				J = g.Key.J,
				K = g.Key.K,
				O = g.Key.O,
				R = g.Key.R,
				NumOfCaukien = rebarManagerRow2.NumOfCaukien,
				RawQuantity = g.Sum((RebarManagerRow x) => x.RawQuantity),
				QtyPerCaukien = g.Sum((RebarManagerRow x) => x.QtyPerCaukien),
				Quantity = g.Sum((RebarManagerRow x) => x.Quantity),
				RawLength = rebarManagerRow2.RawLength,
				RawTotalLength = g.Sum((RebarManagerRow x) => x.RawTotalLength),
				Weight1Caukien = g.Sum((RebarManagerRow x) => x.Weight1Caukien),
				WeightTotal = g.Sum((RebarManagerRow x) => x.WeightTotal),
				RebarElementId = rebarManagerRow2.RebarElementId,
				HostElementId = rebarManagerRow2.HostElementId,
				RebarElement = rebarManagerRow2.RebarElement,
				ShapeImage = rebarManagerRow2.ShapeImage,
				GroupedRebarElements = groupedRebarElements
			};
			rebarManagerRow3.TotalBarLength = (rebarManagerRow3.RawTotalLength / 1000.0).ToString("F2", CultureInfo.InvariantCulture);
			return rebarManagerRow3;
		}).ToList();
	}

	private void cZpwvrEYw9()
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)rebarDataGrid).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		string text = string.Empty;
		bool flag = true;
		foreach (object item in (IEnumerable)defaultView)
		{
			if (item is RebarManagerRow rebarManagerRow2)
			{
				string text2 = rebarManagerRow2.LevelName + "_" + rebarManagerRow2.HostMark;
				if (text2 != text)
				{
					flag = !flag;
					text = text2;
				}
				rebarManagerRow2.RowBackground = (flag ? wDTw41tfaB : GquwoLGX6v);
			}
		}
	}

	private void c0bwB5UthV()
	{
		cZpwvrEYw9();
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)rebarDataGrid).ItemsSource);
		object obj;
		if (defaultView != null)
		{
			obj = ((IEnumerable)defaultView).Cast<RebarManagerRow>().ToList();
			if (obj != null)
			{
				goto IL_0035;
			}
		}
		else
		{
			obj = null;
		}
		obj = eQawduJpSN.ToList();
		goto IL_0035;
		IL_0035:
		List<RebarManagerRow> list = (List<RebarManagerRow>)obj;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		foreach (RebarManagerRow item in list)
		{
			double result = 0.0;
			double.TryParse(item.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
			double num7 = item.RawTotalLength / 1000.0;
			double weightTotal = item.WeightTotal;
			if (result > 10.0)
			{
				if (result > 18.0)
				{
					num3 += num7;
					num6 += weightTotal;
				}
				else
				{
					num2 += num7;
					num5 += weightTotal;
				}
			}
			else
			{
				num += num7;
				num4 += weightTotal;
			}
		}
		double num8 = num4 + num5 + num6;
		double totalLength = num + num2 + num3;
		len10TextBlock.Text = num.ToString("N1", CultureInfo.InvariantCulture);
		weight10TextBlock.Text = num4.ToString("N1", CultureInfo.InvariantCulture);
		pct10TextBlock.Text = ((num8 <= 0.001) ? "0.0%" : $"{num4 / num8 * 100.0:F1}%");
		len18TextBlock.Text = num2.ToString("N1", CultureInfo.InvariantCulture);
		weight18TextBlock.Text = num5.ToString("N1", CultureInfo.InvariantCulture);
		pct18TextBlock.Text = ((num8 <= 0.001) ? "0.0%" : $"{num5 / num8 * 100.0:F1}%");
		lenLargeTextBlock.Text = num3.ToString("N1", CultureInfo.InvariantCulture);
		weightLargeTextBlock.Text = num6.ToString("N1", CultureInfo.InvariantCulture);
		pctLargeTextBlock.Text = ((num8 <= 0.001) ? "0.0%" : $"{num6 / num8 * 100.0:F1}%");
		lenTotalTextBlock.Text = totalLength.ToString("N1", CultureInfo.InvariantCulture);
		weightTotalTextBlock.Text = num8.ToString("N1", CultureInfo.InvariantCulture);
		var list2 = (from g in list.GroupBy((RebarManagerRow x) =>
			{
				double.TryParse(x.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2);
				return result2;
			})
			select new
			{
				Diameter = g.Key,
				Length = g.Sum((RebarManagerRow x) => x.RawTotalLength) / 1000.0,
				Weight = g.Sum((RebarManagerRow x) => x.WeightTotal)
			} into x
			orderby x.Diameter
			select x).ToList();
		List<RebarDiameterSummary> list3 = new List<RebarDiameterSummary>();
		foreach (var item2 in list2)
		{
			list3.Add(new RebarDiameterSummary
			{
				DiameterName = $"d{item2.Diameter:G29}",
				TotalLength = item2.Length,
				TotalWeight = item2.Weight,
				Ratio = ((num8 <= 0.001) ? 0.0 : (item2.Weight / num8 * 100.0))
			});
		}
		list3.Add(new RebarDiameterSummary
		{
			DiameterName = "Tổng cộng",
			TotalLength = totalLength,
			TotalWeight = num8,
			Ratio = ((num8 <= 0.001) ? 0.0 : 100.0)
		});
		((ItemsControl)diameterSummaryDataGrid).ItemsSource = list3;
	}

	private void cw4wGRRo9C(object sender, RoutedEventArgs e)
	{
		try
		{
			List<RebarManagerRow> list = ((MultiSelector)rebarDataGrid).SelectedItems.Cast<RebarManagerRow>().ToList();
			if (list.Count != 0)
			{
				List<ElementId> list2 = list.Select((RebarManagerRow x) => x.RebarElementId).ToList();
				e0VwAMfYne.Selection.SetElementIds(list2);
				e0VwAMfYne.ShowElements(list2);
				MessageBox.Show(string.Format(Strings.Common_Msg_HighlightedRebar, list2.Count), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_SelectRowToHighlight, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void Fd6wh9p2vi(object sender, RoutedEventArgs e)
	{
		try
		{
			List<RebarManagerRow> list = ((MultiSelector)rebarDataGrid).SelectedItems.Cast<RebarManagerRow>().ToList();
			if (list.Count != 0)
			{
				List<ElementId> list2 = list.Select((RebarManagerRow x) => x.RebarElementId).ToList();
				e0VwAMfYne.Selection.SetElementIds(list2);
				e0VwAMfYne.ShowElements(list2);
				MessageBox.Show(string.Format(Strings.Common_Msg_ZoomedToRebar, list2.Count), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_SelectRowToZoom, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private static double W8MwwioQ2s(double double_1)
	{
		double num = Math.Round(double_1, 1);
		if (Math.Abs(num - 6.0) >= 0.1)
		{
			if (Math.Abs(num - 8.0) >= 0.1)
			{
				if (Math.Abs(num - 10.0) >= 0.1)
				{
					if (Math.Abs(num - 12.0) >= 0.1)
					{
						if (Math.Abs(num - 14.0) >= 0.1)
						{
							if (Math.Abs(num - 16.0) >= 0.1)
							{
								if (Math.Abs(num - 18.0) >= 0.1)
								{
									if (Math.Abs(num - 20.0) >= 0.1)
									{
										if (Math.Abs(num - 22.0) >= 0.1)
										{
											if (Math.Abs(num - 25.0) >= 0.1)
											{
												if (Math.Abs(num - 28.0) >= 0.1)
												{
													if (Math.Abs(num - 32.0) >= 0.1)
													{
														return 0.00617 * double_1 * double_1;
													}
													return 6.313;
												}
												return 4.834;
											}
											return 3.853;
										}
										return 2.984;
									}
									return 2.466;
								}
								return 2.0;
							}
							return 1.578;
						}
						return 1.208;
					}
					return 0.888;
				}
				return 0.617;
			}
			return 0.395;
		}
		return 0.222;
	}

	private static string F3bwQm6TEb(string string_0)
	{
		string[] array = new string[134]
		{
			"á", "à", "ả", "ã", "ạ", "ă", "ắ", "ằ", "ẳ", "ẵ",
			"ặ", "â", "ấ", "ầ", "ẩ", "ẫ", "ậ", "é", "è", "ẻ",
			"ẽ", "ẹ", "ê", "ế", "ề", "ể", "ễ", "ệ", "í", "ì",
			"ỉ", "ĩ", "ị", "ó", "ò", "ỏ", "õ", "ọ", "ô", "ố",
			"ồ", "ổ", "ỗ", "ộ", "ơ", "ớ", "ờ", "ở", "ỡ", "ợ",
			"ú", "ù", "ủ", "ũ", "ụ", "ư", "ứ", "ừ", "ử", "ữ",
			"ự", "ý", "ỳ", "ỷ", "ỹ", "ỵ", "đ", "Á", "À", "Ả",
			"Ã", "Ạ", "Ă", "Ắ", "Ằ", "Ẳ", "Ẵ", "Ặ", "Â", "Ấ",
			"Ầ", "Ẩ", "Ẫ", "Ậ", "É", "È", "Ẻ", "Ẽ", "Ẹ", "Ê",
			"Ế", "Ề", "Ể", "Ễ", "Ệ", "Í", "Ì", "Ỉ", "Ĩ", "Ị",
			"Ó", "Ò", "Ỏ", "Õ", "Ọ", "Ô", "Ố", "Ồ", "Ổ", "Ỗ",
			"Ộ", "Ơ", "Ớ", "Ờ", "Ở", "Ỡ", "Ợ", "Ú", "Ù", "Ủ",
			"Ũ", "Ụ", "Ư", "Ứ", "Ừ", "Ử", "Ữ", "Ự", "Ý", "Ỳ",
			"Ỷ", "Ỹ", "Ỵ", "Đ"
		};
		string[] array2 = new string[134]
		{
			"a", "a", "a", "a", "a", "a", "a", "a", "a", "a",
			"a", "a", "a", "a", "a", "a", "a", "e", "e", "e",
			"e", "e", "e", "e", "e", "e", "e", "e", "i", "i",
			"i", "i", "i", "o", "o", "o", "o", "o", "o", "o",
			"o", "o", "o", "o", "o", "o", "o", "o", "o", "o",
			"u", "u", "u", "u", "u", "u", "u", "u", "u", "u",
			"u", "y", "y", "y", "y", "y", "d", "A", "A", "A",
			"A", "A", "A", "A", "A", "A", "A", "A", "A", "A",
			"A", "A", "A", "A", "E", "E", "E", "E", "E", "E",
			"E", "E", "E", "E", "E", "I", "I", "I", "I", "I",
			"O", "O", "O", "O", "O", "O", "O", "O", "O", "O",
			"O", "O", "O", "O", "O", "O", "O", "U", "U", "U",
			"U", "U", "U", "U", "U", "U", "U", "U", "Y", "Y",
			"Y", "Y", "Y", "D"
		};
		for (int i = 0; i < array.Length; i++)
		{
			string_0 = string_0.Replace(array[i], array2[i]);
		}
		return string_0.ToUpper();
	}

	private static void xhjw6kkUPy(DrawingImage drawingImage_0, string string_0, int int_0 = 280, int int_1 = 150)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			Rect bounds = drawingImage_0.Drawing.Bounds;
			if (bounds.Width <= 0.0 || !(bounds.Height > 0.0))
			{
				double scaleX = (double)int_0 / 280.0;
				double scaleY = (double)int_1 / 150.0;
				drawingContext.PushTransform(new ScaleTransform(scaleX, scaleY));
				drawingContext.DrawDrawing(drawingImage_0.Drawing);
				drawingContext.Pop();
			}
			else
			{
				double num = 2.0;
				double num2 = (double)int_0 - 4.0;
				double num3 = (double)int_1 - 4.0;
				double val = num2 / bounds.Width;
				double val2 = num3 / bounds.Height;
				double num4 = Math.Min(val, val2);
				double offsetX = num - bounds.Left * num4 + (num2 - bounds.Width * num4) / 2.0;
				double offsetY = num - bounds.Top * num4 + (num3 - bounds.Height * num4) / 2.0;
				drawingContext.PushTransform(new TranslateTransform(offsetX, offsetY));
				drawingContext.PushTransform(new ScaleTransform(num4, num4));
				drawingContext.DrawDrawing(drawingImage_0.Drawing);
				drawingContext.Pop();
				drawingContext.Pop();
			}
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(int_0, int_1, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using FileStream stream = new FileStream(string_0, FileMode.Create, FileAccess.Write);
		pngBitmapEncoder.Save(stream);
	}

	private void PjHwrKTYSA(object sender, RoutedEventArgs e)
	{
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)rebarDataGrid).ItemsSource);
		object obj;
		if (defaultView == null)
		{
			obj = null;
		}
		else
		{
			obj = ((IEnumerable)defaultView).Cast<RebarManagerRow>().ToList();
			if (obj != null)
			{
				goto IL_0031;
			}
		}
		obj = eQawduJpSN.ToList();
		goto IL_0031;
		IL_0031:
		List<RebarManagerRow> source = (List<RebarManagerRow>)obj;
		if (source.Any())
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
				FileName = "Bang_Thong_Ke_Khoi_Luong_Thep.xlsx",
				Title = "Lưu file Excel thống kê"
			};
			if (saveFileDialog.ShowDialog(this) != true)
			{
				return;
			}
			dynamic val = null;
			dynamic val2 = null;
			List<string> Cl9TrUfH1RC = new List<string>();
			try
			{
				Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
				if (typeFromProgID == null)
				{
					throw new Exception("Microsoft Excel is not installed on this machine.");
				}
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				List<IGrouping<string, RebarManagerRow>> list = (from x in source
					group x by x.CategoryName).ToList();
				List<RebarExcelSheetInfo> list2 = new List<RebarExcelSheetInfo>();
				int num = 0;
				double RS0TrLxx1uS = 0.0;
				double JVLTriu0LwE = 0.0;
				double doqTrlfhKkx = 0.0;
				double wQATrCeiX3t = 0.0;
				double QowTre2AO3G = 0.0;
				double YKrTrMMmYcn = 0.0;
				foreach (IGrouping<string, RebarManagerRow> item in list)
				{
					num++;
					dynamic YLoTrxU00M8;
					if (num != 1)
					{
						YLoTrxU00M8 = val2.Worksheets.Add(After: val2.Worksheets[val2.Worksheets.Count]);
					}
					else
					{
						YLoTrxU00M8 = val2.Worksheets[1];
					}
					string text = F3bwQm6TEb(item.Key);
					if (text.Length > 30)
					{
						text = text.Substring(0, 30);
					}
					YLoTrxU00M8.Name = text;
					try
					{
						YLoTrxU00M8.Outline.SummaryRow = 0;
					}
					catch
					{
					}
					YLoTrxU00M8.Cells[1, 1] = "RB-KHỐI LƯỢNG THÉP - " + item.Key.ToUpper();
					YLoTrxU00M8.Range["A1", "J1"].Merge();
					YLoTrxU00M8.Range["A1"].Font.Bold = true;
					YLoTrxU00M8.Range["A1"].Font.Size = 14;
					YLoTrxU00M8.Range["A1"].HorizontalAlignment = 3;
					string[] vxITrmbgm9g = new string[10] { "SỐ CK", "SỐ HIỆU", "HÌNH DẠNG", "d (mm)", "SL 1 C.K", "SL T.BỘ", "L (mm)", "DÀI TỔNG (m)", "KL 1 C.K (kg)", "KL TỔNG (kg)" };
					int num2 = 3;
					for (int num3 = 0; num3 < vxITrmbgm9g.Length; num3++)
					{
						YLoTrxU00M8.Cells[num2, num3 + 1] = vxITrmbgm9g[num3];
					}
					dynamic val3 = YLoTrxU00M8.Range(YLoTrxU00M8.Cells[num2, 1], YLoTrxU00M8.Cells[num2, vxITrmbgm9g.Length]);
					val3.Font.Bold = true;
					val3.Font.Size = 11;
					val3.Interior.Color = 14277081;
					val3.HorizontalAlignment = 3;
					val3.Borders.LineStyle = 1;
					YLoTrxU00M8.Columns[1].ColumnWidth = 8;
					YLoTrxU00M8.Columns[2].ColumnWidth = 8;
					YLoTrxU00M8.Columns[3].ColumnWidth = 28;
					YLoTrxU00M8.Columns[4].ColumnWidth = 10;
					YLoTrxU00M8.Columns[5].ColumnWidth = 12;
					YLoTrxU00M8.Columns[6].ColumnWidth = 12;
					YLoTrxU00M8.Columns[7].ColumnWidth = 12;
					YLoTrxU00M8.Columns[8].ColumnWidth = 15;
					YLoTrxU00M8.Columns[9].ColumnWidth = 15;
					YLoTrxU00M8.Columns[10].ColumnWidth = 15;
					bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)sortByLevelCheckBox).IsChecked == true;
					List<LevelRebarSummary> list3 = new List<LevelRebarSummary>();
					int num4 = num2 + 1;
					Action<int, RebarManagerRow> action = (int row, RebarManagerRow item) =>
					{
						YLoTrxU00M8.Rows[row].RowHeight = 45;
						double result = 0.0;
						double.TryParse(item.Diameter, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
						double num22 = W8MwwioQ2s(result);
						double rawLength = item.RawLength;
						int qtyPerCaukien = item.QtyPerCaukien;
						int numOfCaukien = item.NumOfCaukien;
						double num23 = item.RawTotalLength / 1000.0;
						_ = item.Weight1Caukien;
						double weightTotal = item.WeightTotal;
						if (result > 10.0)
						{
							if (result > 18.0)
							{
								doqTrlfhKkx += weightTotal;
								YKrTrMMmYcn += num23;
							}
							else
							{
								JVLTriu0LwE += weightTotal;
								QowTre2AO3G += num23;
							}
						}
						else
						{
							RS0TrLxx1uS += weightTotal;
							wQATrCeiX3t += num23;
						}
						YLoTrxU00M8.Cells[row, 1] = numOfCaukien;
						YLoTrxU00M8.Cells[row, 2] = item.RebarNumber;
						YLoTrxU00M8.Cells[row, 4] = result;
						YLoTrxU00M8.Cells[row, 5] = qtyPerCaukien;
						YLoTrxU00M8.Cells[row, 6].Formula = $"=A{row}*E{row}";
						YLoTrxU00M8.Cells[row, 7] = Math.Round(rawLength);
						YLoTrxU00M8.Cells[row, 8].Formula = $"=F{row}*G{row}/1000";
						YLoTrxU00M8.Cells[row, 9].Formula = $"=E{row}*G{row}/1000*{num22.ToString("F4", CultureInfo.InvariantCulture)}";
						YLoTrxU00M8.Cells[row, 10].Formula = $"=A{row}*I{row}";
						YLoTrxU00M8.Cells[row, 8].NumberFormat = "0.0";
						YLoTrxU00M8.Cells[row, 9].NumberFormat = "0.0";
						YLoTrxU00M8.Cells[row, 10].NumberFormat = "0.0";
						dynamic val21 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[row, 1], YLoTrxU00M8.Cells[row, vxITrmbgm9g.Length]];
						val21.Borders.LineStyle = 1;
						val21.HorizontalAlignment = 3;
						val21.VerticalAlignment = 2;
						DrawingImage drawingImage = null;
						if (item.RebarElement != null)
						{
							drawingImage = RebarShapeImageRenderer.p78eC1kFr5p(item.RebarElement, bool_0: true, DimFontSize) as DrawingImage;
						}
						if (drawingImage == null && item.ShapeImage is DrawingImage drawingImage2)
						{
							drawingImage = drawingImage2;
						}
						if (drawingImage == null)
						{
							YLoTrxU00M8.Cells[row, 3] = item.Shape;
							return;
						}
						try
						{
							string text2 = Path.Combine(Path.GetTempPath(), $"ht_rebar_{Guid.NewGuid()}.png");
							xhjw6kkUPy(drawingImage, text2, 560, 300);
							Cl9TrUfH1RC.Add(text2);
							dynamic val22 = YLoTrxU00M8.Cells[row, 3];
							double num24 = (double)val22.Left;
							double num25 = (double)val22.Top;
							double num26 = (double)val22.Width;
							double num27 = (double)val22.Height;
							double num28 = 1.8666666666666667;
							double num29 = num26 / num27;
							double num30 = num26 - 4.0;
							double num31 = num27 - 4.0;
							if (num28 <= num29)
							{
								num30 = num31 * num28;
							}
							else
							{
								num31 = num30 / num28;
							}
							double num32 = num24 + (num26 - num30) / 2.0;
							double num33 = num25 + (num27 - num31) / 2.0;
							dynamic val23 = YLoTrxU00M8.Shapes;
							dynamic val24 = val23.AddPicture(text2, false, true, num32, num33, num30, num31);
							try
							{
								val24.Placement = 1;
							}
							catch
							{
							}
						}
						catch
						{
							YLoTrxU00M8.Cells[row, 3] = item.Shape;
						}
					};
					if (valueOrDefault)
					{
						foreach (IGrouping<string, RebarManagerRow> item2 in (from x in item
							orderby x.LevelName, x.HostMark, (!int.TryParse(x.RebarNumber, out var result)) ? int.MaxValue : result
							group x by x.LevelName).ToList())
						{
							List<int> list4 = new List<int>();
							List<(int, int)> list5 = new List<(int, int)>();
							YLoTrxU00M8.Cells[num4, 1] = F3bwQm6TEb(item2.Key);
							YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]].Merge();
							dynamic val4 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
							val4.Font.Bold = true;
							val4.Font.Size = 11;
							val4.Interior.Color = 14277081;
							val4.Borders.LineStyle = 1;
							num4++;
							int num5 = num4;
							foreach (IGrouping<string, RebarManagerRow> item3 in (from x in item2
								group x by x.HostMark).ToList())
							{
								YLoTrxU00M8.Cells[num4, 1] = item3.Key;
								YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]].Merge();
								dynamic val5 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
								val5.Font.Bold = true;
								val5.Font.Size = 11;
								val5.Interior.Color = 15724527;
								val5.Borders.LineStyle = 1;
								num4++;
								int num6 = num4;
								foreach (RebarManagerRow item4 in item3)
								{
									action(num4, item4);
									num4++;
								}
								int num7 = num4 - 1;
								if (num7 >= num6)
								{
									list5.Add((num6, num7));
								}
								YLoTrxU00M8.Rows[num4].RowHeight = 22;
								YLoTrxU00M8.Cells[num4, 2] = "TONG " + item3.Key;
								YLoTrxU00M8.Cells[num4, 5].Formula = $"=SUM(E{num6}:E{num7})";
								YLoTrxU00M8.Cells[num4, 6].Formula = $"=SUM(F{num6}:F{num7})";
								YLoTrxU00M8.Cells[num4, 8].Formula = $"=SUM(H{num6}:H{num7})";
								YLoTrxU00M8.Cells[num4, 9].Formula = $"=SUM(I{num6}:I{num7})";
								YLoTrxU00M8.Cells[num4, 10].Formula = $"=SUM(J{num6}:J{num7})";
								YLoTrxU00M8.Cells[num4, 8].NumberFormat = "0.0";
								YLoTrxU00M8.Cells[num4, 9].NumberFormat = "0.0";
								YLoTrxU00M8.Cells[num4, 10].NumberFormat = "0.0";
								dynamic val6 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
								val6.Font.Bold = true;
								val6.Interior.Color = 16250871;
								val6.Borders.LineStyle = 1;
								val6.HorizontalAlignment = 3;
								val6.VerticalAlignment = 2;
								list4.Add(num4);
								num4++;
								if (num7 >= num6)
								{
									try
									{
										dynamic val7 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num6, 1], YLoTrxU00M8.Cells[num7, 1]];
										val7.EntireRow.Group();
									}
									catch
									{
									}
								}
							}
							YLoTrxU00M8.Rows[num4].RowHeight = 24;
							YLoTrxU00M8.Cells[num4, 2] = "TONG " + F3bwQm6TEb(item2.Key);
							if (list4.Count > 0)
							{
								YLoTrxU00M8.Cells[num4, 6].Formula = "=" + string.Join("+", list4.Select((int r) => $"F{r}"));
								YLoTrxU00M8.Cells[num4, 8].Formula = "=" + string.Join("+", list4.Select((int r) => $"H{r}"));
								YLoTrxU00M8.Cells[num4, 9].Formula = "=" + string.Join("+", list4.Select((int r) => $"I{r}"));
								YLoTrxU00M8.Cells[num4, 10].Formula = "=" + string.Join("+", list4.Select((int r) => $"J{r}"));
							}
							else
							{
								YLoTrxU00M8.Cells[num4, 6] = 0;
								YLoTrxU00M8.Cells[num4, 8] = 0;
								YLoTrxU00M8.Cells[num4, 9] = 0;
								YLoTrxU00M8.Cells[num4, 10] = 0;
							}
							YLoTrxU00M8.Cells[num4, 8].NumberFormat = "0.0";
							YLoTrxU00M8.Cells[num4, 9].NumberFormat = "0.0";
							YLoTrxU00M8.Cells[num4, 10].NumberFormat = "0.0";
							dynamic val8 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
							val8.Font.Bold = true;
							val8.Interior.Color = 15066597;
							val8.Borders.LineStyle = 1;
							val8.HorizontalAlignment = 3;
							val8.VerticalAlignment = 2;
							List<string> rebarRanges = list5.Select(((int start, int end) rng) => $"J{rng.start}:J{rng.end}").ToList();
							list3.Add(new LevelRebarSummary
							{
								LevelName = F3bwQm6TEb(item2.Key),
								RebarRanges = rebarRanges
							});
							int num8 = num4;
							num4++;
							if (num8 >= num5)
							{
								try
								{
									dynamic val9 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num5, 1], YLoTrxU00M8.Cells[num8, 1]];
									val9.EntireRow.Group();
								}
								catch
								{
								}
							}
						}
					}
					else
					{
						foreach (IGrouping<string, RebarManagerRow> item5 in (from x in item
							orderby x.HostMark, int.TryParse(x.RebarNumber, out var result) ? result : int.MaxValue, x.RebarNumber
							group x by x.HostMark).ToList())
						{
							YLoTrxU00M8.Cells[num4, 1] = item5.Key;
							YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]].Merge();
							dynamic val10 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
							val10.Font.Bold = true;
							val10.Font.Size = 11;
							val10.Interior.Color = 15724527;
							val10.Borders.LineStyle = 1;
							num4++;
							int num9 = num4;
							foreach (RebarManagerRow item6 in item5)
							{
								action(num4, item6);
								num4++;
							}
							int num10 = num4 - 1;
							YLoTrxU00M8.Rows[num4].RowHeight = 22;
							YLoTrxU00M8.Cells[num4, 2] = "TONG " + item5.Key;
							YLoTrxU00M8.Cells[num4, 5].Formula = $"=SUM(E{num9}:E{num10})";
							YLoTrxU00M8.Cells[num4, 6].Formula = $"=SUM(F{num9}:F{num10})";
							YLoTrxU00M8.Cells[num4, 8].Formula = $"=SUM(H{num9}:H{num10})";
							YLoTrxU00M8.Cells[num4, 9].Formula = $"=SUM(I{num9}:I{num10})";
							YLoTrxU00M8.Cells[num4, 10].Formula = $"=SUM(J{num9}:J{num10})";
							YLoTrxU00M8.Cells[num4, 8].NumberFormat = "0.0";
							YLoTrxU00M8.Cells[num4, 9].NumberFormat = "0.0";
							YLoTrxU00M8.Cells[num4, 10].NumberFormat = "0.0";
							dynamic val11 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num4, 1], YLoTrxU00M8.Cells[num4, vxITrmbgm9g.Length]];
							val11.Font.Bold = true;
							val11.Interior.Color = 16250871;
							val11.Borders.LineStyle = 1;
							val11.HorizontalAlignment = 3;
							val11.VerticalAlignment = 2;
							num4++;
							if (num10 >= num9)
							{
								try
								{
									dynamic val12 = YLoTrxU00M8.Range[YLoTrxU00M8.Cells[num9, 1], YLoTrxU00M8.Cells[num10, 1]];
									val12.EntireRow.Group();
								}
								catch
								{
								}
							}
						}
					}
					list2.Add(new RebarExcelSheetInfo
					{
						CategoryName = item.Key,
						SheetName = text,
						LastDetailRow = num4 - 1,
						LevelSummaries = list3
					});
				}
				dynamic val13 = val2.Worksheets.Add(After: val2.Worksheets[val2.Worksheets.Count]);
				val13.Name = "TONG HOP";
				val13.Cells[1, 1] = "BẢNG TỔNG HỢP KHỐI LƯỢNG THÉP";
				val13.Range["A1", "J1"].Merge();
				val13.Range["A1"].Font.Bold = true;
				val13.Range["A1"].Font.Size = 14;
				val13.Range["A1"].HorizontalAlignment = 3;
				string[] array = new string[4] { "Nhóm Đường Kính", "Tổng Chiều Dài (m)", "Tổng Khối Lượng (Kg)", "Ghi Chú" };
				for (int num11 = 0; num11 < array.Length; num11++)
				{
					val13.Cells[3, num11 + 1] = array[num11];
				}
				dynamic val14 = val13.Range("A3", "D3");
				val14.Font.Bold = true;
				val14.Interior.Color = 14277081;
				val14.HorizontalAlignment = 3;
				val14.Borders.LineStyle = 1;
				val13.Cells[4, 1] = "Thép <= 10 mm (Thép cuộn, đai)";
				val13.Cells[4, 2] = wQATrCeiX3t;
				val13.Cells[4, 3] = RS0TrLxx1uS;
				val13.Cells[5, 1] = "Thép <= 18 mm (Thép thanh nhỏ và vừa)";
				val13.Cells[5, 2] = QowTre2AO3G;
				val13.Cells[5, 3] = JVLTriu0LwE;
				val13.Cells[6, 1] = "Thép > 18 mm (Thép thanh lớn)";
				val13.Cells[6, 2] = YKrTrMMmYcn;
				val13.Cells[6, 3] = doqTrlfhKkx;
				val13.Cells[7, 1] = "TỔNG CỘNG";
				val13.Cells[7, 2] = wQATrCeiX3t + QowTre2AO3G + YKrTrMMmYcn;
				val13.Cells[7, 3] = RS0TrLxx1uS + JVLTriu0LwE + doqTrlfhKkx;
				val13.Range("A7", "D7").Font.Bold = true;
				for (int num12 = 4; num12 <= 7; num12++)
				{
					val13.Cells[num12, 2].NumberFormat = "#,##0.0";
					val13.Cells[num12, 3].NumberFormat = "#,##0.0";
				}
				dynamic val15 = val13.Range("A4", "D7");
				val15.Borders.LineStyle = 1;
				val15.VerticalAlignment = 2;
				val13.Columns[1].ColumnWidth = 35;
				val13.Columns[2].ColumnWidth = 22;
				val13.Columns[3].ColumnWidth = 22;
				val13.Columns[4].ColumnWidth = 15;
				val13.Columns[5].ColumnWidth = 5;
				val13.Columns[6].ColumnWidth = 25;
				val13.Columns[7].ColumnWidth = 20;
				val13.Columns[8].ColumnWidth = 20;
				val13.Columns[9].ColumnWidth = 20;
				val13.Columns[10].ColumnWidth = 22;
				int num13 = 9;
				foreach (RebarExcelSheetInfo BQyTr3ftTSH in list2)
				{
					val13.Cells[num13, 1] = "TỔNG HỢP CHI TIẾT - " + BQyTr3ftTSH.CategoryName.ToUpper();
					val13.Range[val13.Cells[num13, 1], val13.Cells[num13, 10]].Merge();
					dynamic val16 = val13.Range[val13.Cells[num13, 1], val13.Cells[num13, 10]];
					val16.Font.Bold = true;
					val16.Font.Size = 11;
					val16.Interior.Color = 15066597;
					val16.Borders.LineStyle = 1;
					num13++;
					bool valueOrDefault2 = ((System.Windows.Controls.Primitives.ToggleButton)sortByLevelCheckBox).IsChecked == true;
					val13.Cells[num13, 1] = "Nhóm Đường Kính";
					val13.Cells[num13, 2] = "Tổng Chiều Dài (m)";
					val13.Cells[num13, 3] = "Tổng Khối Lượng (Kg)";
					val13.Cells[num13, 4] = "Ghi Chú";
					if (valueOrDefault2)
					{
						val13.Cells[num13, 6] = "Tầng";
						val13.Cells[num13, 7] = "Thép <= 10 (kg)";
						val13.Cells[num13, 8] = "Thép <= 18 (kg)";
						val13.Cells[num13, 9] = "Thép > 18 (kg)";
						val13.Cells[num13, 10] = "Tổng Cộng (kg)";
					}
					dynamic val17 = val13.Range[val13.Cells[num13, 1], val13.Cells[num13, 4]];
					val17.Font.Bold = true;
					val17.Interior.Color = 14277081;
					val17.Borders.LineStyle = 1;
					val17.HorizontalAlignment = 3;
					if (valueOrDefault2)
					{
						dynamic val18 = val13.Range[val13.Cells[num13, 6], val13.Cells[num13, 10]];
						val18.Font.Bold = true;
						val18.Interior.Color = 14277081;
						val18.Borders.LineStyle = 1;
						val18.HorizontalAlignment = 3;
					}
					int num14 = num13 + 1;
					num13++;
					val13.Cells[num14, 1] = "Thép <= 10 mm (Thép cuộn, đai)";
					val13.Cells[num14, 2].Formula = $"=SUMIF('{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \"<=10\", '{BQyTr3ftTSH.SheetName}'!H4:H{BQyTr3ftTSH.LastDetailRow})";
					val13.Cells[num14, 3].Formula = $"=SUMIF('{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \"<=10\", '{BQyTr3ftTSH.SheetName}'!J4:J{BQyTr3ftTSH.LastDetailRow})";
					val13.Cells[num14 + 1, 1] = "Thép <= 18 mm (Thép thanh nhỏ và vừa)";
					val13.Cells[num14 + 1, 2].Formula = $"=SUMIFS('{BQyTr3ftTSH.SheetName}'!H4:H{BQyTr3ftTSH.LastDetailRow}, '{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \">10\", '{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \"<=18\")";
					val13.Cells[num14 + 1, 3].Formula = $"=SUMIFS('{BQyTr3ftTSH.SheetName}'!J4:J{BQyTr3ftTSH.LastDetailRow}, '{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \">10\", '{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \"<=18\")";
					val13.Cells[num14 + 2, 1] = "Thép > 18 mm (Thép thanh lớn)";
					val13.Cells[num14 + 2, 2].Formula = $"=SUMIF('{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \">18\", '{BQyTr3ftTSH.SheetName}'!H4:H{BQyTr3ftTSH.LastDetailRow})";
					val13.Cells[num14 + 2, 3].Formula = $"=SUMIF('{BQyTr3ftTSH.SheetName}'!D4:D{BQyTr3ftTSH.LastDetailRow}, \">18\", '{BQyTr3ftTSH.SheetName}'!J4:J{BQyTr3ftTSH.LastDetailRow})";
					int num15 = num14 + 3;
					val13.Cells[num15, 1] = "TỔNG CỘNG";
					val13.Cells[num15, 2].Formula = $"=SUM(B{num14}:B{num14 + 2})";
					val13.Cells[num15, 3].Formula = $"=SUM(C{num14}:C{num14 + 2})";
					for (int num16 = num14; num16 <= num15; num16++)
					{
						val13.Cells[num16, 2].NumberFormat = "#,##0.0";
						val13.Cells[num16, 3].NumberFormat = "#,##0.0";
					}
					dynamic val19 = val13.Range[val13.Cells[num14, 1], val13.Cells[num15, 4]];
					val19.Borders.LineStyle = 1;
					val19.VerticalAlignment = 2;
					val13.Range[val13.Cells[num15, 1], val13.Cells[num15, 4]].Font.Bold = true;
					int num17 = num15;
					if (valueOrDefault2)
					{
						int count = BQyTr3ftTSH.LevelSummaries.Count;
						for (int num18 = 0; num18 < count; num18++)
						{
							LevelRebarSummary levelRebarSummary2 = BQyTr3ftTSH.LevelSummaries[num18];
							int num19 = num14 + num18;
							val13.Cells[num19, 6] = levelRebarSummary2.LevelName;
							if (levelRebarSummary2.RebarRanges.Count > 0)
							{
								val13.Cells[num19, 7].Formula = "=" + string.Join("+", levelRebarSummary2.RebarRanges.Select((string rg) => $"SUMIF('{BQyTr3ftTSH.SheetName}'!{rg.Replace("J", "D")}, \"<=10\", '{BQyTr3ftTSH.SheetName}'!{rg})"));
								val13.Cells[num19, 8].Formula = "=" + string.Join("+", levelRebarSummary2.RebarRanges.Select((string rg) => $"SUMIFS('{BQyTr3ftTSH.SheetName}'!{rg}, '{BQyTr3ftTSH.SheetName}'!{rg.Replace("J", "D")}, \">10\", '{BQyTr3ftTSH.SheetName}'!{rg.Replace("J", "D")}, \"<=18\")"));
								val13.Cells[num19, 9].Formula = "=" + string.Join("+", levelRebarSummary2.RebarRanges.Select((string rg) => $"SUMIF('{BQyTr3ftTSH.SheetName}'!{rg.Replace("J", "D")}, \">18\", '{BQyTr3ftTSH.SheetName}'!{rg})"));
							}
							else
							{
								val13.Cells[num19, 7] = 0;
								val13.Cells[num19, 8] = 0;
								val13.Cells[num19, 9] = 0;
							}
							val13.Cells[num19, 10].Formula = $"=SUM(G{num19}:I{num19})";
						}
						int num20 = num14 + count;
						val13.Cells[num20, 6] = "TỔNG CỘNG";
						val13.Cells[num20, 7].Formula = $"=SUM(G{num14}:G{num20 - 1})";
						val13.Cells[num20, 8].Formula = $"=SUM(H{num14}:H{num20 - 1})";
						val13.Cells[num20, 9].Formula = $"=SUM(I{num14}:I{num20 - 1})";
						val13.Cells[num20, 10].Formula = $"=SUM(J{num14}:J{num20 - 1})";
						for (int num21 = num14; num21 <= num20; num21++)
						{
							val13.Cells[num21, 7].NumberFormat = "#,##0.0";
							val13.Cells[num21, 8].NumberFormat = "#,##0.0";
							val13.Cells[num21, 9].NumberFormat = "#,##0.0";
							val13.Cells[num21, 10].NumberFormat = "#,##0.0";
						}
						dynamic val20 = val13.Range[val13.Cells[num14, 6], val13.Cells[num20, 10]];
						val20.Borders.LineStyle = 1;
						val20.VerticalAlignment = 2;
						val13.Range[val13.Cells[num20, 6], val13.Cells[num20, 10]].Font.Bold = true;
						num17 = Math.Max(num15, num20);
					}
					num13 = num17 + 3;
				}
				val2.SaveAs(saveFileDialog.FileName);
				MessageBox.Show("Xuất file thành công!" + Environment.NewLine + saveFileDialog.FileName, Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Xuất file thất bại:" + Environment.NewLine + ex.Message, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
			finally
			{
				if (val2 != null)
				{
					try
					{
						val2.Close(false);
					}
					catch
					{
					}
					Marshal.ReleaseComObject(val2);
				}
				if (val != null)
				{
					try
					{
						val.Quit();
					}
					catch
					{
					}
					Marshal.ReleaseComObject(val);
				}
				GC.Collect();
				GC.WaitForPendingFinalizers();
				foreach (string item7 in Cl9TrUfH1RC)
				{
					try
					{
						if (File.Exists(item7))
						{
							File.Delete(item7);
						}
					}
					catch
					{
					}
				}
			}
		}
		MessageBox.Show(Strings.Common_Msg_NoDataToProcess, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void xKawX07pbv(object sender, RoutedEventArgs e)
	{
		try
		{
			if (MyQwtvlxOM.Count != 0)
			{
				using (Transaction transaction = new Transaction(nyywFLNY4j, Strings.Common_Msg_ApplyRebarNumber))
				{
					transaction.Start();
					int num = 0;
					int num2 = 0;
					List<string> list = new List<string>();
					foreach (KeyValuePair<ElementId, string> item in MyQwtvlxOM)
					{
						try
						{
							bool flag;
							if (nyywFLNY4j.GetElement(item.Key) is Rebar rebar)
							{
								Parameter parameter = null;
								string[] array = new string[5] { "Rebar Number", "RebarNumber", "Rebar_Number", "Number", "Mark" };
								foreach (string name in array)
								{
									parameter = rebar.LookupParameter(name);
									if (parameter != null && !parameter.IsReadOnly)
									{
										break;
									}
								}
								if (parameter != null)
								{
									if (parameter.IsReadOnly)
									{
										num2++;
										list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: Parameter 'Rebar Number' chỉ đọc");
									}
									else
									{
										flag = false;
										if (parameter.StorageType == StorageType.String)
										{
											parameter.Set(item.Value);
											flag = true;
											goto IL_022c;
										}
										if (parameter.StorageType != StorageType.Integer)
										{
											try
											{
												parameter.Set(item.Value);
												flag = true;
											}
											catch (Exception ex)
											{
												num2++;
												list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: Không thể set giá trị '{item.Value}': {ex.Message}");
												continue;
											}
											goto IL_022c;
										}
										if (int.TryParse(item.Value, out var result))
										{
											parameter.Set(result);
											flag = true;
											goto IL_022c;
										}
										num2++;
										list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: Giá trị '{item.Value}' không phải số nguyên");
									}
								}
								else
								{
									num2++;
									list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: Không tìm thấy parameter 'Rebar Number'");
								}
							}
							else
							{
								num2++;
								list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: Không tìm thấy rebar");
							}
							continue;
							IL_022c:
							if (flag)
							{
								num++;
							}
						}
						catch (Exception ex2)
						{
							num2++;
							list.Add($"Rebar ID {item.Key.bqynAg4Pog4()}: {ex2.Message}");
						}
					}
					if (num > 0)
					{
						transaction.Commit();
						MyQwtvlxOM.Clear();
						try
						{
							List<Rebar> list2 = new List<Rebar>();
							foreach (Rebar item2 in new FilteredElementCollector(nyywFLNY4j).OfClass(typeof(Rebar)).Cast<Rebar>())
							{
								try
								{
									ElementId hostId = item2.GetHostId();
									if (hostId != ElementId.InvalidElementId && wYFwYNWkwr.Contains(hostId))
									{
										list2.Add(item2);
									}
								}
								catch
								{
								}
							}
							List<RebarManagerRow> list_ = yH8wDgsdM0(list2);
							list_ = R66wbi7iWT(list_);
							eQawduJpSN.Clear();
							foreach (RebarManagerRow item3 in list_)
							{
								eQawduJpSN.Add(item3);
							}
							Riuw5WatQg();
							nyywFLNY4j.Regenerate();
							e0VwAMfYne.RefreshActiveView();
						}
						catch (Exception)
						{
						}
						string text = string.Format(Strings.Common_Msg_AppliedChanges, num);
						if (num2 > 0)
						{
							text += $"\nCó {num2} thay đổi thất bại.";
							if (list.Count > 0 && list.Count <= 5)
							{
								text = text + "\n\nChi tiết:\n" + string.Join("\n", list);
							}
						}
						MessageBox.Show(text, Strings.Common_Dialog_Notice, MessageBoxButton.OK, (num2 > 0) ? MessageBoxImage.Exclamation : MessageBoxImage.Asterisk);
					}
					else
					{
						transaction.RollBack();
						string text2 = "Không thể áp dụng bất kỳ thay đổi nào.";
						if (list.Count > 0 && list.Count <= 10)
						{
							text2 = text2 + "\n\nChi tiết:\n" + string.Join("\n", list);
						}
						MessageBox.Show(text2, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
					}
					return;
				}
			}
			MessageBox.Show(Strings.Common_Msg_NoChangeToApply, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex4)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex4.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void eWlw00YNOl(object sender, RoutedEventArgs e)
	{
		if (MyQwtvlxOM.Count <= 0 || MessageBox.Show($"Có {MyQwtvlxOM.Count} thay đổi chưa được áp dụng vào Revit.\n\nBạn có muốn đóng cửa sổ mà không áp dụng?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.No)
		{
			Close();
		}
	}

	private void Hy5w2h7nhV(object sender, DataGridCellEditEndingEventArgs e)
	{
	}

	private void bNmwfAGayZ(object sender, RoutedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox { DataContext: RebarManagerRow dataContext } textBox))
		{
			return;
		}
		try
		{
			string text = textBox.Text.Trim();
			string rebarNumber = dataContext.RebarNumber;
			if (!(text != rebarNumber))
			{
				return;
			}
			if (nyywFLNY4j.GetElement(dataContext.RebarElementId) is Rebar rebar)
			{
				Parameter parameter = rebar.LookupParameter("Rebar Number");
				if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.Integer && !int.TryParse(text, out var _))
				{
					textBox.Text = rebarNumber;
					MessageBox.Show(Strings.Common_Msg_ValueMustBeInteger, Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Exclamation);
					return;
				}
			}
			MyQwtvlxOM[dataContext.RebarElementId] = text;
			dataContext.RebarNumber = text;
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void qlDwI8b6oo(object sender, RoutedEventArgs e)
	{
		try
		{
			List<RebarManagerRow> list = ((MultiSelector)rebarDataGrid).SelectedItems.Cast<RebarManagerRow>().ToList();
			if (list.Count == 0)
			{
				MessageBox.Show(Strings.Common_Msg_PleaseSelectRowToNumber, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			List<IGrouping<string, RebarManagerRow>> source = (from x in list
				group x by x.HostMark).ToList();
			int num = 1;
			using Transaction transaction = new Transaction(nyywFLNY4j, Strings.Common_Msg_NumberRebar);
			transaction.Start();
			foreach (IGrouping<string, RebarManagerRow> item in source.OrderBy((IGrouping<string, RebarManagerRow> g) => g.Key))
			{
				int num2 = num;
				foreach (RebarManagerRow item2 in from x in item
					orderby x.Shape, x.BarLength
					select x)
				{
					if (nyywFLNY4j.GetElement(item2.RebarElementId) is Rebar rebar)
					{
						Parameter parameter = rebar.LookupParameter("Rebar Number");
						if (parameter != null && !parameter.IsReadOnly)
						{
							if (parameter.StorageType != StorageType.String)
							{
								if (parameter.StorageType == StorageType.Integer)
								{
									parameter.Set(num2);
									item2.RebarNumber = num2.ToString();
								}
							}
							else
							{
								parameter.Set(num2.ToString());
								item2.RebarNumber = num2.ToString();
							}
						}
					}
					num2++;
				}
				num = num2;
			}
			transaction.Commit();
			MessageBox.Show(string.Format(Strings.Common_Msg_NumberedRebar, list.Count), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void eVrwyDyMq6(object sender, RoutedEventArgs e)
	{
		try
		{
			if (eQawduJpSN.Count != 0)
			{
				int count = eQawduJpSN.Count;
				var list = (from x in eQawduJpSN
					group x by new
					{
						x.CategoryName, x.LevelName, x.HostMark, x.RebarNumber, x.Diameter, x.Shape, x.HookAtStart, x.HookAtEnd, x.Spacing, x.BarLength,
						x.A, x.B, x.C, x.D, x.E, x.F, x.G, x.H, x.J, x.K,
						x.O, x.R
					} into g
					select new
					{
						Key = g.Key,
						Items = g.ToList(),
						TotalRawQty = g.Sum((RebarManagerRow x) => x.RawQuantity),
						FirstItem = g.First()
					}).ToList();
				eQawduJpSN.Clear();
				foreach (var item2 in from x in list
					orderby x.Key.LevelName, x.Key.HostMark, (!int.TryParse(x.Key.RebarNumber, out var result)) ? int.MaxValue : result, x.Key.RebarNumber
					select x)
				{
					RebarManagerRow item = new RebarManagerRow
					{
						HostMark = item2.Key.HostMark,
						CategoryName = item2.Key.CategoryName,
						LevelName = item2.FirstItem.LevelName,
						RebarNumber = item2.Key.RebarNumber,
						Diameter = item2.Key.Diameter,
						Shape = item2.Key.Shape,
						HookAtStart = item2.Key.HookAtStart,
						HookAtEnd = item2.Key.HookAtEnd,
						Spacing = item2.Key.Spacing,
						BarLength = item2.Key.BarLength,
						A = item2.Key.A,
						B = item2.Key.B,
						C = item2.Key.C,
						D = item2.Key.D,
						E = item2.Key.E,
						F = item2.Key.F,
						G = item2.Key.G,
						H = item2.Key.H,
						J = item2.Key.J,
						K = item2.Key.K,
						O = item2.Key.O,
						R = item2.Key.R,
						RawQuantity = item2.TotalRawQty,
						RawLength = item2.FirstItem.RawLength,
						RebarElementId = item2.FirstItem.RebarElementId,
						HostElementId = item2.FirstItem.HostElementId,
						RebarElement = item2.FirstItem.RebarElement,
						ShapeImage = item2.FirstItem.ShapeImage
					};
					eQawduJpSN.Add(item);
				}
				hJdwMIFyqp();
				SRxwPXYJci();
				MessageBox.Show(string.Format(Strings.Common_Msg_GroupedRebar, list.Count, count), Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show(Strings.Common_Msg_NoDataToGroup, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void aEGwSweiFe(object sender, TextChangedEventArgs e)
	{
		if (beYwzHgbSV && double.TryParse(((System.Windows.Controls.TextBox)dimFontSizeTextBox).Text, out var result) && !(result < 6.0) && result <= 36.0)
		{
			DimFontSize = result;
			RWTwW33UCX();
		}
	}

	private void RWTwW33UCX()
	{
		try
		{
			foreach (RebarManagerRow item in eQawduJpSN)
			{
				if (item.RebarElement != null)
				{
					item.ShapeImage = RebarShapeImageRenderer.p78eC1kFr5p(item.RebarElement, bool_0: false, DimFontSize);
				}
			}
		}
		catch
		{
		}
	}

	private void upKw8BBNa3(object sender, RoutedEventArgs e)
	{
		Riuw5WatQg();
	}

	private void Riuw5WatQg()
	{
		if (!beYwzHgbSV)
		{
			return;
		}
		List<RebarManagerRow> source = eQawduJpSN.ToList();
		eQawduJpSN.Clear();
		IOrderedEnumerable<RebarManagerRow> orderedEnumerable = ((((System.Windows.Controls.Primitives.ToggleButton)sortByLevelCheckBox).IsChecked == true) ? (from x in source
			orderby x.LevelName, x.HostMark, (!int.TryParse(x.RebarNumber, out var result)) ? int.MaxValue : result, x.RebarNumber
			select x) : (from x in source
			orderby x.HostMark, (!int.TryParse(x.RebarNumber, out var result)) ? int.MaxValue : result, x.RebarNumber
			select x));
		foreach (RebarManagerRow item in orderedEnumerable)
		{
			eQawduJpSN.Add(item);
		}
		c0bwB5UthV();
	}

	private void MTdwua3c6V(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption categoryFilter in CategoryFilters)
			{
				categoryFilter.IsSelected = true;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void qlZw1PKNH4(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption categoryFilter in CategoryFilters)
			{
				categoryFilter.IsSelected = false;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void NMVw7hPeer(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption levelFilter in LevelFilters)
			{
				levelFilter.IsSelected = true;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void oGkwOpwSrG(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption levelFilter in LevelFilters)
			{
				levelFilter.IsSelected = false;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void QLCwq1MbHO(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption hostFilter in HostFilters)
			{
				hostFilter.IsSelected = true;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void rw1wgsw9bd(object sender, RoutedEventArgs e)
	{
		jJ2QHJoHec = true;
		try
		{
			foreach (RebarFilterOption hostFilter in HostFilters)
			{
				hostFilter.IsSelected = false;
			}
		}
		finally
		{
			jJ2QHJoHec = false;
		}
		UV8wZoF5Hk();
		xiWwJDcJ4G();
	}

	private void iOawa0dvtf(object sender, TextChangedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox textBox))
		{
			return;
		}
		string EsHTrDgdlEF = textBox.Text.Trim().ToUpper();
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)levelFilterListBox).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(EsHTrDgdlEF))
		{
			defaultView.Filter = (object obj) => obj is RebarFilterOption rebarFilterOption && rebarFilterOption.Name.ToUpper().Contains(EsHTrDgdlEF);
		}
		else
		{
			defaultView.Filter = null;
		}
	}

	private void weUwKEcKHT(object sender, TextChangedEventArgs e)
	{
		if (!(sender is System.Windows.Controls.TextBox textBox))
		{
			return;
		}
		string pxcTrvWLtK7 = textBox.Text.Trim().ToUpper();
		ICollectionView defaultView = CollectionViewSource.GetDefaultView(((ItemsControl)hostFilterListBox).ItemsSource);
		if (defaultView == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(pxcTrvWLtK7))
		{
			defaultView.Filter = (object obj) => obj is RebarFilterOption rebarFilterOption && rebarFilterOption.Name.ToUpper().Contains(pxcTrvWLtK7);
		}
		else
		{
			defaultView.Filter = null;
		}
	}


	[CompilerGenerated]
	private bool O1pwEtr7Rf(object object_2)
	{
		RebarManagerRow ld6TrnN5Wr6 = object_2 as RebarManagerRow;
		if (ld6TrnN5Wr6 != null)
		{
			bool num = !CategoryFilters.Any() || CategoryFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.CategoryName);
			bool flag = !LevelFilters.Any() || LevelFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.LevelName);
			bool flag2 = !HostFilters.Any() || HostFilters.Any((RebarFilterOption f) => f.IsSelected && f.Name == ld6TrnN5Wr6.HostMark);
			return num & flag & flag2;
		}
		return false;
	}

	internal static bool oQvSjchu35wbIy76Gow9()
	{
		return nBGVqDhuTXaJsLk9nAPM == null;
	}
}
