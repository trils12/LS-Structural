using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Utility.SelectByCategory;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public partial class SelectRebarByCategoryWindow : BaseWindow, IComponentConnector
{
	private UIDocument xDbWLSrSTm;

	private Document BN8WC2ImFX;

	private readonly SelectRebarByCategoryHandler BA7Wixnye8;

	private readonly ExternalEvent jG5WefBptq;

	private List<RebarSelectionInfo> fDgWlOjfA2 = new List<RebarSelectionInfo>();

	private Dictionary<string, List<string>> ExrWM9TkX1 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private readonly ElementId Jr3W9JjPpE = new ElementId(BuiltInCategory.OST_StructuralColumns);

	private readonly ElementId MdxWx0FegE = new ElementId(BuiltInCategory.OST_StructuralFraming);

	private readonly ElementId aeEWm4PwoC = new ElementId(BuiltInCategory.OST_Floors);

	private readonly ElementId Am6Wjc46Fv = new ElementId(BuiltInCategory.OST_StructuralFoundation);

	private readonly ElementId qRGWNgM4cW = new ElementId(BuiltInCategory.OST_Walls);

	private readonly ElementId HgQWcS8rbi = new ElementId(BuiltInCategory.OST_GenericModel);

	private List<SelectableCategoryItem> UF1WTigyGP = new List<SelectableCategoryItem>();

	private List<SelectableCategoryItem> YNdW3QTm3Y = new List<SelectableCategoryItem>();

	private bool oPmWZKyQ3k;

	private bool xnKWPL1kDs;

	internal static object HnIxdih7iKgd3U6Kltu3;

	public SelectRebarByCategoryWindow(UIDocument uidocument_1)
	{
		xDbWLSrSTm = uidocument_1 ?? throw new System.ArgumentNullException("uiDocument");
		BN8WC2ImFX = uidocument_1.Document;
		InitializeComponent();
		BA7Wixnye8 = new SelectRebarByCategoryHandler();
		jG5WefBptq = ExternalEvent.Create(BA7Wixnye8);
		yIeS1rmCwt();
		hnkWneHf4n();
	}

	private void A3eSuHaGby()
	{
		try
		{
			List<ElementId> list = KcjWVLaCJy();
			List<RebarSelectionInfo> list2 = new List<RebarSelectionInfo>();
			if (list.Count <= 0)
			{
				list2 = fDgWlOjfA2;
			}
			else
			{
				HashSet<int> hashSet = list.Select((ElementId c) => c.bqynAg4Pog4()).ToHashSet();
				foreach (RebarSelectionInfo item in fDgWlOjfA2)
				{
					if (hashSet.Contains(item.HostCategoryIdValue))
					{
						list2.Add(item);
					}
				}
			}
			HashSet<string> g4GTqVywIRL = (from i in UF1WTigyGP
				where i.IsSelected
				select i.Value.ToString()).ToHashSet();
			List<RebarSelectionInfo> list3 = (from r in list2
				where !string.IsNullOrEmpty(r.BarTypeName)
				group r by r.BarTypeName into g
				select g.First() into r
				orderby r.BarTypeNominalDiameterMm
				select r).ToList();
			if (list3.Count == 0)
			{
				list3 = (from r in fDgWlOjfA2
					where !string.IsNullOrEmpty(r.BarTypeName)
					group r by r.BarTypeName into g
					select g.First() into r
					orderby r.BarTypeNominalDiameterMm
					select r).ToList();
			}
			UF1WTigyGP = list3.Select((RebarSelectionInfo t) =>
			{
				string name = $"{t.BarTypeName} (d{Math.Round(t.BarTypeNominalDiameterMm, 1)} mm)";
				bool isSelected = g4GTqVywIRL.Contains(t.BarTypeName);
				return new SelectableCategoryItem
				{
					Name = name,
					Value = t.BarTypeName,
					IsSelected = isSelected
				};
			}).ToList();
			((ItemsControl)DiameterListBox).ItemsSource = null;
			((ItemsControl)DiameterListBox).ItemsSource = UF1WTigyGP;
			HashSet<string> Yo8TqnmgYZ2 = (from i in YNdW3QTm3Y
				where i.IsSelected
				select i.Value.ToString()).ToHashSet();
			List<string> list4 = (from s in (from r in list2
					select r.ShapeName into s
					where !string.IsNullOrEmpty(s)
					select s).Distinct()
				orderby s
				select s).ToList();
			if (list4.Count == 0)
			{
				list4 = (from s in (from r in fDgWlOjfA2
						select r.ShapeName into s
						where !string.IsNullOrEmpty(s)
						select s).Distinct()
					orderby s
					select s).ToList();
			}
			YNdW3QTm3Y = list4.Select((string s) =>
			{
				bool isSelected = Yo8TqnmgYZ2.Contains(s);
				return new SelectableCategoryItem
				{
					Name = s,
					Value = s,
					IsSelected = isSelected
				};
			}).ToList();
			((ItemsControl)ShapeListBox).ItemsSource = null;
			((ItemsControl)ShapeListBox).ItemsSource = YNdW3QTm3Y;
			List<string> list5 = (from p in (from r in list2
					select r.Partition into p
					where !string.IsNullOrEmpty(p)
					select p).Distinct()
				orderby p
				select p).ToList();
			if (list5.Count == 0)
			{
				list5 = (from p in (from r in fDgWlOjfA2
						select r.Partition into p
						where !string.IsNullOrEmpty(p)
						select p).Distinct()
					orderby p
					select p).ToList();
			}
			string text = ((System.Windows.Controls.ComboBox)PartitionComboBox).Text;
			((ItemsControl)PartitionComboBox).ItemsSource = null;
			((ItemsControl)PartitionComboBox).ItemsSource = list5;
			((System.Windows.Controls.ComboBox)PartitionComboBox).Text = text;
		}
		catch (Exception)
		{
		}
	}

	private void yIeS1rmCwt()
	{
		try
		{
			List<Rebar> list = new FilteredElementCollector(BN8WC2ImFX).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			fDgWlOjfA2 = new List<RebarSelectionInfo>();
			ExrWM9TkX1 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			Dictionary<ElementId, (string, double)> dictionary = new Dictionary<ElementId, (string, double)>();
			Dictionary<ElementId, string> dictionary2 = new Dictionary<ElementId, string>();
			using (List<Rebar>.Enumerator enumerator = list.GetEnumerator())
			{
				RebarSelectionInfo trRO1LWh3xOgr6YNGS11;
				for (; enumerator.MoveNext(); fDgWlOjfA2.Add(trRO1LWh3xOgr6YNGS11))
				{
					Rebar current = enumerator.Current;
					RebarSelectionInfo trRO1LWh3xOgr6YNGS10 = new RebarSelectionInfo
					{
						Id = current.Id
					};
					Parameter parameter = current.LookupParameter("Partition");
					object obj;
					if (parameter == null)
					{
						obj = null;
					}
					else
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_0096;
						}
					}
					obj = "";
					goto IL_0096;
					IL_0096:
					trRO1LWh3xOgr6YNGS10.Partition = (string)obj;
					trRO1LWh3xOgr6YNGS10.OwnerViewId = current.OwnerViewId;
					trRO1LWh3xOgr6YNGS11 = trRO1LWh3xOgr6YNGS10;
					foreach (Parameter parameter7 in current.Parameters)
					{
						if (parameter7.HasValue)
						{
							string string_ = MKySYaHhuT(parameter7);
							OOXWHW9B2Z(parameter7.Definition.Name, string_);
						}
					}
					ElementId typeId = current.GetTypeId();
					if (dictionary.TryGetValue(typeId, out var value))
					{
						(trRO1LWh3xOgr6YNGS11.BarTypeName, trRO1LWh3xOgr6YNGS11.BarTypeNominalDiameterMm) = value;
					}
					else if (BN8WC2ImFX.GetElement(typeId) is RebarBarType rebarBarType)
					{
						double num = UnitUtils.ConvertFromInternalUnits(rebarBarType.XyyndMBU1Rg(), UnitTypeId.Millimeters);
						dictionary[typeId] = (rebarBarType.Name, num);
						trRO1LWh3xOgr6YNGS11.BarTypeName = rebarBarType.Name;
						trRO1LWh3xOgr6YNGS11.BarTypeNominalDiameterMm = num;
						foreach (Parameter parameter8 in rebarBarType.Parameters)
						{
							if (parameter8.HasValue)
							{
								string string_2 = MKySYaHhuT(parameter8);
								OOXWHW9B2Z(parameter8.Definition.Name, string_2);
							}
						}
					}
					string shapeName = "";
					if (!current.CanBeMatchedWithMultipleShapes())
					{
						ElementId shapeId = current.GetShapeId();
						if (!dictionary2.TryGetValue(shapeId, out var value2))
						{
							if (BN8WC2ImFX.GetElement(shapeId) is RebarShape rebarShape)
							{
								dictionary2[shapeId] = rebarShape.Name;
								shapeName = rebarShape.Name;
							}
						}
						else
						{
							shapeName = value2;
						}
					}
					else
					{
						shapeName = "Free Form";
					}
					trRO1LWh3xOgr6YNGS11.ShapeName = shapeName;
					int num2 = current.LookupParameter("Rebar Number")?.AsInteger() ?? 0;
					if (num2 == 0)
					{
						Parameter parameter4 = ((Element)current).get_Parameter(BuiltInParameter.REBAR_NUMBER);
						if (parameter4 != null)
						{
							num2 = parameter4.AsInteger();
						}
					}
					trRO1LWh3xOgr6YNGS11.RebarNumber = num2;
					double num3 = current.LookupParameter("Bar Length")?.AsDouble() ?? current.LookupParameter("Length")?.AsDouble() ?? 0.0;
					if (num3 == 0.0)
					{
						Parameter parameter5 = ((Element)current).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
						if (parameter5 != null)
						{
							num3 = parameter5.AsDouble();
						}
					}
					trRO1LWh3xOgr6YNGS11.BarLength = num3;
					ElementId hostId = current.GetHostId();
					if (!(hostId != null) || !(hostId != ElementId.InvalidElementId))
					{
						continue;
					}
					Element element = BN8WC2ImFX.GetElement(hostId);
					if (element == null || element.Category == null)
					{
						continue;
					}
					trRO1LWh3xOgr6YNGS11.HostCategoryIdValue = element.Category.Id.bqynAg4Pog4();
					Parameter parameter6 = element.LookupParameter("Mark");
					object obj2;
					if (parameter6 != null)
					{
						obj2 = parameter6.AsString();
						if (obj2 != null)
						{
							goto IL_03e8;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
					goto IL_03e8;
					IL_03e8:
					trRO1LWh3xOgr6YNGS11.HostMark = (string)obj2;
					trRO1LWh3xOgr6YNGS11.HostName = element.Name;
				}
			}
			((ItemsControl)ParamNameComboBox).ItemsSource = ExrWM9TkX1.Keys.OrderBy((string k) => k).ToList();
		}
		catch (Exception)
		{
		}
	}

	private void xGBS7A10Rb(object sender, SelectionChangedEventArgs e)
	{
		h1bSqgcHp9();
	}

	private void otmSO4QvoU(object sender, TextChangedEventArgs e)
	{
		h1bSqgcHp9();
	}

	private void h1bSqgcHp9()
	{
		string text = ((System.Windows.Controls.ComboBox)ParamNameComboBox).Text.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			if (ExrWM9TkX1.TryGetValue(text, out var value))
			{
				((ItemsControl)ParamValueComboBox).ItemsSource = value.OrderBy((string v) => v).ToList();
			}
			else
			{
				((ItemsControl)ParamValueComboBox).ItemsSource = null;
			}
		}
		else
		{
			((ItemsControl)ParamValueComboBox).ItemsSource = null;
		}
	}

	private void BA3SgVYpLb(object sender, TextChangedEventArgs e)
	{
		if (oPmWZKyQ3k)
		{
			return;
		}
		string KhhTqHbiuNj = ((System.Windows.Controls.ComboBox)ParamValueComboBox).Text;
		string text = ((System.Windows.Controls.ComboBox)ParamNameComboBox).Text.Trim();
		if (!string.IsNullOrEmpty(text) && ExrWM9TkX1.TryGetValue(text, out var value))
		{
			List<string> itemsSource = (from v in value
				where v.IndexOf(KhhTqHbiuNj, StringComparison.OrdinalIgnoreCase) >= 0
				orderby v
				select v).ToList();
			oPmWZKyQ3k = true;
			((ItemsControl)ParamValueComboBox).ItemsSource = itemsSource;
			oPmWZKyQ3k = false;
			((System.Windows.Controls.ComboBox)ParamValueComboBox).IsDropDownOpen = true;
		}
	}

	private void PMlSaAvGKQ(object sender, RoutedEventArgs e)
	{
		if (!oPmWZKyQ3k)
		{
			A3eSuHaGby();
		}
	}

	private void JXmSKw6YgZ(object sender, RoutedEventArgs e)
	{
		oPmWZKyQ3k = true;
		q5rS4drVYg(bool_3: true);
		oPmWZKyQ3k = false;
		A3eSuHaGby();
	}

	private void nH8SES3XTT(object sender, RoutedEventArgs e)
	{
		oPmWZKyQ3k = true;
		q5rS4drVYg(bool_3: false);
		oPmWZKyQ3k = false;
		A3eSuHaGby();
	}

	private void q5rS4drVYg(bool bool_3)
	{
		((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = bool_3;
		((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = bool_3;
		((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = bool_3;
		((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = bool_3;
		((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = bool_3;
		((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = bool_3;
	}

	private void DUKSoMhwuo(object sender, RoutedEventArgs e)
	{
		List<ElementId> oYHTqemWOtK = KcjWVLaCJy();
		if (oYHTqemWOtK.Count != 0)
		{
			FsRWsFp28Q();
			bool cFtTqlEngPI = ((Selector)ScopeComboBox).SelectedIndex == 2;
			if (cFtTqlEngPI)
			{
				Hide();
			}
			BA7Wixnye8.FrBWuOh2hK((UIApplication app) =>
			{
				try
				{
					xDbWLSrSTm = app.ActiveUIDocument;
					BN8WC2ImFX = xDbWLSrSTm.Document;
					List<Rebar> list = cKsSAx9TJt();
					if (list.Count != 0)
					{
						List<Rebar> list2 = MvGSFFTSih(list, oYHTqemWOtK);
						if (list2.Count == 0)
						{
							TaskDialog.Show(Strings.Common_Dialog_Notice, "Khong tim thay thanh thep nao thoa man cac dieu kien loc.");
						}
						else
						{
							List<ElementId> list3 = list2.Select((Rebar r) => r.Id).ToList();
							xDbWLSrSTm.Selection.SetElementIds(list3);
							if (((System.Windows.Controls.Primitives.ToggleButton)EnableDisplayActionCheckBox).IsChecked == true)
							{
								HB7SdhhiB5(list3);
							}
							yIeS1rmCwt();
							((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
							{
								A3eSuHaGby();
							}));
						}
					}
					else
					{
						TaskDialog.Show(Strings.Common_Dialog_Notice, "Khong tim thay thanh thep nao trong pham vi da chon.");
					}
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					TaskDialog.Show("Loi", "Da xay ra loi: " + ex2.Message);
				}
				finally
				{
					if (cFtTqlEngPI)
					{
						((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
						{
							Show();
						}));
					}
				}
			});
			jG5WefBptq.Raise();
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseSelectCategory);
		}
	}

	private void JVESkc1FPF(object sender, RoutedEventArgs e)
	{
		BA7Wixnye8.FrBWuOh2hK((UIApplication uiapplication_0) =>
		{
			try
			{
				xDbWLSrSTm = uiapplication_0.ActiveUIDocument;
				BN8WC2ImFX = xDbWLSrSTm.Document;
				List<ElementId> list = new FilteredElementCollector(BN8WC2ImFX, BN8WC2ImFX.ActiveView.Id).OfClass(typeof(Rebar)).ToElementIds().ToList();
				if (list.Count != 0)
				{
					using (Transaction transaction = new Transaction(BN8WC2ImFX, "Reset Rebars Override Color"))
					{
						transaction.Start();
						OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
						foreach (ElementId item in list)
						{
							try
							{
								BN8WC2ImFX.ActiveView.SetElementOverrides(item, overrideGraphicSettings);
							}
							catch
							{
							}
						}
						transaction.Commit();
						return;
					}
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Khong tim thay thanh thep nao trong View hien tai de reset.");
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi", "Da xay ra loi khi reset mau: " + ex.Message);
			}
		});
		jG5WefBptq.Raise();
	}

	private List<Rebar> cKsSAx9TJt()
	{
		int selectedIndex = ((Selector)ScopeComboBox).SelectedIndex;
		List<Rebar> list = new List<Rebar>();
		switch (selectedIndex)
		{
		case 3:
			foreach (ElementId elementId in xDbWLSrSTm.Selection.GetElementIds())
			{
				Element element = BN8WC2ImFX.GetElement(elementId);
				if (element == null)
				{
					continue;
				}
				if (!(element is Rebar item))
				{
					RebarHostData rebarHostData = RebarHostData.GetRebarHostData(element);
					if (rebarHostData != null)
					{
						list.AddRange(rebarHostData.GetRebarsInHost());
					}
				}
				else
				{
					list.Add(item);
				}
			}
			break;
		case 0:
			list = new FilteredElementCollector(BN8WC2ImFX).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			break;
		case 1:
			list = new FilteredElementCollector(BN8WC2ImFX, BN8WC2ImFX.ActiveView.Id).OfClass(typeof(Rebar)).Cast<Rebar>().ToList();
			break;
		case 2:
		{
			RebarOnlySelectionFilter selectionFilter = new RebarOnlySelectionFilter();
			list = xDbWLSrSTm.Selection.PickElementsByRectangle(selectionFilter, "Keo chu nhat de quet chon cac thanh thep").Cast<Rebar>().ToList();
			break;
		}
		}
		return list;
	}

	private List<Rebar> MvGSFFTSih(List<Rebar> list_3, List<ElementId> list_4)
	{
		List<Rebar> list = new List<Rebar>();
		string text = HostMarkTextBox.Text.Trim();
		bool flag = !string.IsNullOrEmpty(text);
		bool valueOrDefault = ((System.Windows.Controls.Primitives.ToggleButton)EnableAdvancedFilterCheckBox).IsChecked == true;
		HashSet<string> hashSet = (from i in UF1WTigyGP
			where i.IsSelected
			select i.Value.ToString()).ToHashSet();
		bool flag2 = valueOrDefault && hashSet.Count > 0;
		HashSet<string> hashSet2 = (from i in YNdW3QTm3Y
			where i.IsSelected
			select i.Value.ToString()).ToHashSet();
		bool flag3 = valueOrDefault && hashSet2.Count > 0;
		string text2 = ((System.Windows.Controls.ComboBox)PartitionComboBox).Text.Trim();
		bool flag4 = valueOrDefault && !string.IsNullOrEmpty(text2);
		string string_ = RebarNumberTextBox.Text.Trim();
		HashSet<int> hashSet3 = ((!valueOrDefault) ? new HashSet<int>() : ASISpFPOxZ(string_));
		bool flag5 = valueOrDefault && hashSet3.Count > 0;
		bool flag6 = valueOrDefault && ((System.Windows.Controls.Primitives.ToggleButton)EnableLengthCheckBox).IsChecked == true;
		double num = 0.0;
		double num2 = double.MaxValue;
		if (flag6)
		{
			if (double.TryParse(MinLengthTextBox.Text.Trim(), out var result))
			{
				num = UnitUtils.ConvertToInternalUnits(result, UnitTypeId.Millimeters);
			}
			if (double.TryParse(MaxLengthTextBox.Text.Trim(), out var result2))
			{
				num2 = UnitUtils.ConvertToInternalUnits(result2, UnitTypeId.Millimeters);
			}
		}
		string text3 = ((System.Windows.Controls.ComboBox)ParamNameComboBox).Text.Trim();
		string text4 = ((System.Windows.Controls.ComboBox)ParamValueComboBox).Text.Trim();
		bool flag7 = valueOrDefault && !string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4);
		foreach (Rebar item in list_3)
		{
			ElementId hostId = item.GetHostId();
			if (hostId == null || hostId == ElementId.InvalidElementId)
			{
				continue;
			}
			Element element = BN8WC2ImFX.GetElement(hostId);
			if (element == null || element.Category == null)
			{
				continue;
			}
			int num3 = element.Category.Id.bqynAg4Pog4();
			bool flag8 = false;
			foreach (ElementId item2 in list_4)
			{
				if (item2.bqynAg4Pog4() == num3)
				{
					flag8 = true;
					break;
				}
			}
			if (!flag8)
			{
				continue;
			}
			if (!flag)
			{
				goto IL_01f2;
			}
			Parameter parameter = element.LookupParameter("Mark");
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_024d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_024d;
			IL_01f2:
			if (flag2 && (!(BN8WC2ImFX.GetElement(item.GetTypeId()) is RebarBarType rebarBarType) || !hashSet.Contains(rebarBarType.Name)))
			{
				continue;
			}
			if (flag3)
			{
				string text5 = "";
				if (!item.CanBeMatchedWithMultipleShapes())
				{
					ElementId shapeId = item.GetShapeId();
					if (BN8WC2ImFX.GetElement(shapeId) is RebarShape rebarShape)
					{
						text5 = rebarShape.Name;
					}
				}
				else
				{
					text5 = "Free Form";
				}
				if (string.IsNullOrEmpty(text5) || !hashSet2.Contains(text5))
				{
					continue;
				}
			}
			if (!flag4)
			{
				goto IL_0207;
			}
			Parameter parameter2 = item.LookupParameter("Partition");
			object obj2;
			if (parameter2 != null)
			{
				obj2 = parameter2.AsString();
				if (obj2 != null)
				{
					goto IL_032e;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_032e;
			IL_0207:
			if (flag5)
			{
				int num4 = item.LookupParameter("Rebar Number")?.AsInteger() ?? 0;
				if (num4 == 0)
				{
					Parameter parameter3 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter3 != null)
					{
						num4 = parameter3.AsInteger();
					}
				}
				if (!hashSet3.Contains(num4))
				{
					continue;
				}
			}
			if (flag6)
			{
				double num5 = item.LookupParameter("Bar Length")?.AsDouble() ?? item.LookupParameter("Length")?.AsDouble() ?? 0.0;
				if (num5 == 0.0)
				{
					Parameter parameter4 = ((Element)item).get_Parameter(BuiltInParameter.REBAR_ELEM_LENGTH);
					if (parameter4 != null)
					{
						num5 = parameter4.AsDouble();
					}
				}
				if (num5 < num || num5 > num2)
				{
					continue;
				}
			}
			if (flag7)
			{
				Parameter parameter5 = item.LookupParameter(text3);
				if (parameter5 == null && BN8WC2ImFX.GetElement(item.GetTypeId()) is RebarBarType rebarBarType2)
				{
					parameter5 = rebarBarType2.LookupParameter(text3);
				}
				if (parameter5 == null)
				{
					continue;
				}
				string string_2 = MKySYaHhuT(parameter5);
				if (!Re2Sz61A3c(string_2, text4))
				{
					continue;
				}
			}
			list.Add(item);
			continue;
			IL_032e:
			string string_3 = (string)obj2;
			if (!Re2Sz61A3c(string_3, text2))
			{
				continue;
			}
			goto IL_0207;
			IL_024d:
			string string_4 = (string)obj;
			string name = element.Name;
			if (!Re2Sz61A3c(string_4, text) && !Re2Sz61A3c(name, text))
			{
				continue;
			}
			goto IL_01f2;
		}
		return list;
	}

	private string MKySYaHhuT(Parameter parameter_0)
	{
		if (parameter_0 == null)
		{
			return "";
		}
		switch (parameter_0.StorageType)
		{
		default:
			return "";
		case StorageType.String:
			return parameter_0.AsString() ?? "";
		case StorageType.ElementId:
		{
			ElementId elementId = parameter_0.AsElementId();
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				Element element = BN8WC2ImFX.GetElement(elementId);
				if (element != null)
				{
					return element.Name;
				}
			}
			return elementId.bqynAg4Pog4().ToString();
		}
		case StorageType.Double:
			return parameter_0.AsValueString() ?? parameter_0.AsDouble().ToString();
		case StorageType.Integer:
			return parameter_0.AsInteger().ToString();
		}
	}

	private void HB7SdhhiB5(List<ElementId> list_3)
	{
		if (((System.Windows.Controls.Primitives.ToggleButton)IsolateCheckBox).IsChecked == true)
		{
			using Transaction transaction = new Transaction(BN8WC2ImFX, "Isolate Rebars");
			transaction.Start();
			try
			{
				BN8WC2ImFX.ActiveView.IsolateElementsTemporary(list_3);
			}
			catch (Exception)
			{
			}
			transaction.Commit();
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ShowSolid3DCheckBox).IsChecked == true && BN8WC2ImFX.ActiveView is View3D view3D)
		{
			using Transaction transaction2 = new Transaction(BN8WC2ImFX, "Set View Fine Detail");
			transaction2.Start();
			view3D.DetailLevel = ViewDetailLevel.Fine;
			transaction2.Commit();
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)ColorOverrideCheckBox).IsChecked != true || ((Selector)ColorComboBox).SelectedIndex < 0)
		{
			return;
		}
		Color color = ((Selector)ColorComboBox).SelectedIndex switch
		{
			5 => new Color(160, 32, 240), 
			0 => new Color(byte.MaxValue, 0, 0), 
			1 => new Color(0, 180, 0), 
			2 => new Color(0, 0, byte.MaxValue), 
			3 => new Color(byte.MaxValue, 215, 0), 
			4 => new Color(byte.MaxValue, 120, 0), 
			_ => new Color(byte.MaxValue, 0, 0), 
		};
		using Transaction transaction3 = new Transaction(BN8WC2ImFX, "Override Color Rebars");
		transaction3.Start();
		OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
		overrideGraphicSettings.SetProjectionLineColor(color);
		overrideGraphicSettings.SetProjectionLineWeight(6);
		overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
		FillPatternElement fillPatternElement = new FilteredElementCollector(BN8WC2ImFX).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement fp) => fp.GetFillPattern().IsSolidFill);
		if (fillPatternElement != null)
		{
			overrideGraphicSettings.SetSurfaceForegroundPatternId(fillPatternElement.Id);
			overrideGraphicSettings.SetCutForegroundPatternId(fillPatternElement.Id);
			overrideGraphicSettings.SetCutForegroundPatternColor(color);
		}
		foreach (ElementId item in list_3)
		{
			try
			{
				BN8WC2ImFX.ActiveView.SetElementOverrides(item, overrideGraphicSettings);
			}
			catch
			{
			}
		}
		transaction3.Commit();
	}

	private HashSet<int> ASISpFPOxZ(string string_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (!text.Contains("-"))
				{
					if (int.TryParse(text, out var result))
					{
						hashSet.Add(result);
					}
					continue;
				}
				string[] array2 = text.Split('-');
				if (array2.Length == 2 && int.TryParse(array2[0].Trim(), out var result2) && int.TryParse(array2[1].Trim(), out var result3))
				{
					for (int j = Math.Min(result2, result3); j <= Math.Max(result2, result3); j++)
					{
						hashSet.Add(j);
					}
				}
			}
			return hashSet;
		}
		return hashSet;
	}

	private bool fFGStcyXJu(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return true;
		}
		if (string.IsNullOrEmpty(string_0))
		{
			return false;
		}
		string pattern = "^" + Regex.Escape(string_1).Replace("\\*", ".*").Replace("\\?", ".") + "$";
		return Regex.IsMatch(string_0, pattern, RegexOptions.IgnoreCase);
	}

	private bool Re2Sz61A3c(string string_0, string string_1)
	{
		if (string.IsNullOrWhiteSpace(string_1))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			string[] array = string_1.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (fFGStcyXJu(string_0, text.Trim()))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private List<ElementId> KcjWVLaCJy()
	{
		List<ElementId> list = new List<ElementId>();
		if (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true)
		{
			list.Add(Jr3W9JjPpE);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true)
		{
			list.Add(MdxWx0FegE);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true)
		{
			list.Add(aeEWm4PwoC);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true)
		{
			list.Add(Am6Wjc46Fv);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true)
		{
			list.Add(qRGWNgM4cW);
		}
		if (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true)
		{
			list.Add(HgQWcS8rbi);
		}
		return list;
	}

	private void hnkWneHf4n()
	{
		try
		{
			oPmWZKyQ3k = true;
			SelectRebarByCategorySettings selectRebarByCategorySettings = SelectRebarByCategorySettings.Load();
			((Selector)ScopeComboBox).SelectedIndex = ((selectRebarByCategorySettings.ScopeIndex < 0 || selectRebarByCategorySettings.ScopeIndex > 3) ? 1 : selectRebarByCategorySettings.ScopeIndex);
			((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked = selectRebarByCategorySettings.Columns;
			((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked = selectRebarByCategorySettings.Walls;
			((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked = selectRebarByCategorySettings.Framing;
			((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked = selectRebarByCategorySettings.Floors;
			((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked = selectRebarByCategorySettings.Foundations;
			((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked = selectRebarByCategorySettings.Generic;
			HostMarkTextBox.Text = selectRebarByCategorySettings.HostMarkPattern ?? "";
			((System.Windows.Controls.Primitives.ToggleButton)EnableAdvancedFilterCheckBox).IsChecked = selectRebarByCategorySettings.UseAdvancedFilter;
			((System.Windows.Controls.ComboBox)PartitionComboBox).Text = selectRebarByCategorySettings.PartitionPattern ?? "";
			RebarNumberTextBox.Text = selectRebarByCategorySettings.RebarNumberPattern ?? "";
			((System.Windows.Controls.ComboBox)ParamNameComboBox).Text = selectRebarByCategorySettings.ParamName ?? "";
			((System.Windows.Controls.ComboBox)ParamValueComboBox).Text = selectRebarByCategorySettings.ParamValue ?? "";
			((System.Windows.Controls.Primitives.ToggleButton)EnableLengthCheckBox).IsChecked = selectRebarByCategorySettings.UseLengthFilter;
			MinLengthTextBox.Text = selectRebarByCategorySettings.MinLengthMm.ToString();
			MaxLengthTextBox.Text = selectRebarByCategorySettings.MaxLengthMm.ToString();
			((System.Windows.Controls.Primitives.ToggleButton)EnableDisplayActionCheckBox).IsChecked = selectRebarByCategorySettings.UseDisplayAction;
			((System.Windows.Controls.Primitives.ToggleButton)IsolateCheckBox).IsChecked = selectRebarByCategorySettings.Isolate;
			((System.Windows.Controls.Primitives.ToggleButton)ShowSolid3DCheckBox).IsChecked = selectRebarByCategorySettings.ShowSolid3D;
			((System.Windows.Controls.Primitives.ToggleButton)ColorOverrideCheckBox).IsChecked = selectRebarByCategorySettings.ColorOverrideEnabled;
			((Selector)ColorComboBox).SelectedIndex = ((selectRebarByCategorySettings.SelectedColorIndex >= 0 && selectRebarByCategorySettings.SelectedColorIndex <= 5) ? selectRebarByCategorySettings.SelectedColorIndex : 0);
			oPmWZKyQ3k = false;
			A3eSuHaGby();
			if (selectRebarByCategorySettings.SelectedDiameters != null && selectRebarByCategorySettings.SelectedDiameters.Count > 0)
			{
				HashSet<string> hashSet = selectRebarByCategorySettings.SelectedDiameters.ToHashSet();
				foreach (SelectableCategoryItem item in UF1WTigyGP)
				{
					if (hashSet.Contains(item.Value.ToString()))
					{
						item.IsSelected = true;
					}
				}
			}
			if (selectRebarByCategorySettings.SelectedShapes == null || selectRebarByCategorySettings.SelectedShapes.Count <= 0)
			{
				return;
			}
			HashSet<string> hashSet2 = selectRebarByCategorySettings.SelectedShapes.ToHashSet();
			foreach (SelectableCategoryItem item2 in YNdW3QTm3Y)
			{
				if (hashSet2.Contains(item2.Value.ToString()))
				{
					item2.IsSelected = true;
				}
			}
		}
		catch (Exception)
		{
			oPmWZKyQ3k = false;
		}
	}

	private void FsRWsFp28Q()
	{
		try
		{
			SelectRebarByCategorySettings selectRebarByCategorySettings = new SelectRebarByCategorySettings
			{
				ScopeIndex = ((Selector)ScopeComboBox).SelectedIndex,
				Columns = (((System.Windows.Controls.Primitives.ToggleButton)ColumnsCheckBox).IsChecked == true),
				Walls = (((System.Windows.Controls.Primitives.ToggleButton)WallsCheckBox).IsChecked == true),
				Framing = (((System.Windows.Controls.Primitives.ToggleButton)FramingCheckBox).IsChecked == true),
				Floors = (((System.Windows.Controls.Primitives.ToggleButton)FloorsCheckBox).IsChecked == true),
				Foundations = (((System.Windows.Controls.Primitives.ToggleButton)FoundationsCheckBox).IsChecked == true),
				Generic = (((System.Windows.Controls.Primitives.ToggleButton)GenericCheckBox).IsChecked == true),
				HostMarkPattern = HostMarkTextBox.Text,
				UseAdvancedFilter = (((System.Windows.Controls.Primitives.ToggleButton)EnableAdvancedFilterCheckBox).IsChecked == true),
				SelectedDiameters = (from i in UF1WTigyGP
					where i.IsSelected
					select i.Value.ToString()).ToList(),
				SelectedShapes = (from i in YNdW3QTm3Y
					where i.IsSelected
					select i.Value.ToString()).ToList(),
				PartitionPattern = ((System.Windows.Controls.ComboBox)PartitionComboBox).Text,
				RebarNumberPattern = RebarNumberTextBox.Text,
				ParamName = ((System.Windows.Controls.ComboBox)ParamNameComboBox).Text,
				ParamValue = ((System.Windows.Controls.ComboBox)ParamValueComboBox).Text,
				UseLengthFilter = (((System.Windows.Controls.Primitives.ToggleButton)EnableLengthCheckBox).IsChecked == true),
				UseDisplayAction = (((System.Windows.Controls.Primitives.ToggleButton)EnableDisplayActionCheckBox).IsChecked == true),
				Isolate = (((System.Windows.Controls.Primitives.ToggleButton)IsolateCheckBox).IsChecked == true),
				ShowSolid3D = (((System.Windows.Controls.Primitives.ToggleButton)ShowSolid3DCheckBox).IsChecked == true),
				ColorOverrideEnabled = (((System.Windows.Controls.Primitives.ToggleButton)ColorOverrideCheckBox).IsChecked == true),
				SelectedColorIndex = ((Selector)ColorComboBox).SelectedIndex
			};
			if (double.TryParse(MinLengthTextBox.Text.Trim(), out var result))
			{
				selectRebarByCategorySettings.MinLengthMm = result;
			}
			if (double.TryParse(MaxLengthTextBox.Text.Trim(), out var result2))
			{
				selectRebarByCategorySettings.MaxLengthMm = result2;
			}
			selectRebarByCategorySettings.Save();
		}
		catch (Exception)
		{
		}
	}


	[CompilerGenerated]
	private void OOXWHW9B2Z(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_0) && !string.IsNullOrEmpty(string_1))
		{
			if (!ExrWM9TkX1.TryGetValue(string_0, out var value))
			{
				value = new List<string>();
				ExrWM9TkX1[string_0] = value;
			}
			if (!value.Contains(string_1))
			{
				value.Add(string_1);
			}
		}
	}

	[CompilerGenerated]
	private void uPtWUHaICu(UIApplication uiapplication_0)
	{
		try
		{
			xDbWLSrSTm = uiapplication_0.ActiveUIDocument;
			BN8WC2ImFX = xDbWLSrSTm.Document;
			List<ElementId> list = new FilteredElementCollector(BN8WC2ImFX, BN8WC2ImFX.ActiveView.Id).OfClass(typeof(Rebar)).ToElementIds().ToList();
			if (list.Count != 0)
			{
				using (Transaction transaction = new Transaction(BN8WC2ImFX, "Reset Rebars Override Color"))
				{
					transaction.Start();
					OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
					foreach (ElementId item in list)
					{
						try
						{
							BN8WC2ImFX.ActiveView.SetElementOverrides(item, overrideGraphicSettings);
						}
						catch
						{
						}
					}
					transaction.Commit();
					return;
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Khong tim thay thanh thep nao trong View hien tai de reset.");
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Da xay ra loi khi reset mau: " + ex.Message);
		}
	}

	internal static bool svaFoOh7eHe5bwwuOmjf()
	{
		return HnIxdih7iKgd3U6Kltu3 == null;
	}
}
