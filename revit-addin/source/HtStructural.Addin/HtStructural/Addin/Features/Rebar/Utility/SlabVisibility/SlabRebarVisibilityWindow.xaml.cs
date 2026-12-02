using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.SlabVisibility;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class SlabRebarVisibilityWindow : BaseWindow, IComponentConnector
{
	private readonly Document CCFWFUvhWn;

	private readonly View f7FWYrUxp6;

	private readonly Dictionary<string, List<ElementId>> IWpWdSq6Fc;

	private readonly ObservableCollection<SlabRebarLayerItem> bOAWpBYqiA;

	private readonly object fUDWtK6Kve;

	private bool Qg7WzEDSfI;

	private static object EW1boRh7Jo6Xx9AOEkAo;

	public SlabRebarVisibilityWindow(Document document_1, View view_1, Dictionary<string, List<ElementId>> dictionary_1, Dictionary<string, bool> dictionary_2)
	{
		InitializeComponent();
		CCFWFUvhWn = document_1;
		f7FWYrUxp6 = view_1;
		IWpWdSq6Fc = dictionary_1;
		bOAWpBYqiA = new ObservableCollection<SlabRebarLayerItem>();
		foreach (KeyValuePair<string, List<ElementId>> item in dictionary_1.OrderBy((KeyValuePair<string, List<ElementId>> x) => x.Key))
		{
			string layerName = ((!string.IsNullOrEmpty(item.Key)) ? item.Key : "(Khong co Comment)");
			SlabRebarLayerItem slabRebarLayerItem = new SlabRebarLayerItem
			{
				LayerName = layerName,
				IsVisible = (!dictionary_2.ContainsKey(item.Key) || dictionary_2[item.Key]),
				ElementIds = item.Value,
				CountText = $"Tong cong {item.Value.Count} thanh thep",
				CountBadgeText = $"{item.Value.Count} thanh"
			};
			slabRebarLayerItem.PropertyChanged += LUIWgb3VQ2;
			bOAWpBYqiA.Add(slabRebarLayerItem);
		}
		fUDWtK6Kve = CollectionViewSource.GetDefaultView(bOAWpBYqiA);
		((ICollectionView)fUDWtK6Kve).Filter = MLFWq8RNe7;
		((ItemsControl)LstLayers).ItemsSource = (IEnumerable)fUDWtK6Kve;
		W1AWKo3jmA();
		Activate();
	}

	private bool MLFWq8RNe7(object object_3)
	{
		object obj;
		if (object_3 is SlabRebarLayerItem slabRebarLayerItem)
		{
			object txtSearch = TxtSearch;
			if (txtSearch != null)
			{
				string text = ((TextBox)txtSearch).Text;
				if (text == null)
				{
					obj = null;
				}
				else
				{
					obj = text.Trim();
					if (obj != null)
					{
						goto IL_0023;
					}
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_0023;
		}
		return false;
		IL_0023:
		string value = (string)obj;
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		return slabRebarLayerItem.LayerName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private void LUIWgb3VQ2(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible")
		{
			W1AWKo3jmA();
		}
	}

	private void qoCWab8KgE(object sender, TextChangedEventArgs e)
	{
		object obj = fUDWtK6Kve;
		if (obj != null)
		{
			((ICollectionView)obj).Refresh();
		}
	}

	private void W1AWKo3jmA()
	{
		int count = bOAWpBYqiA.Count;
		int value = Enumerable.Count(bOAWpBYqiA, (SlabRebarLayerItem x) => x.IsVisible);
		int value2 = bOAWpBYqiA.Where((SlabRebarLayerItem x) => x.IsVisible).Sum((SlabRebarLayerItem x) => x.ElementIds.Count);
		TxtSummary.Text = $"Da chon {value}/{count} lop thep ({value2} thanh)";
	}

	private void Yh9WEPS0W6(object sender, RoutedEventArgs e)
	{
		foreach (SlabRebarLayerItem item in ((IEnumerable)fUDWtK6Kve).OfType<SlabRebarLayerItem>())
		{
			item.IsVisible = true;
		}
		W1AWKo3jmA();
	}

	private void lTLW4JgoVB(object sender, RoutedEventArgs e)
	{
		foreach (SlabRebarLayerItem item in ((IEnumerable)fUDWtK6Kve).OfType<SlabRebarLayerItem>())
		{
			item.IsVisible = false;
		}
		W1AWKo3jmA();
	}

	private void xDaWoVQraD(object sender, RoutedEventArgs e)
	{
		try
		{
			if (MessageBox.Show("Ban co muon dong bo Comments cua cac thanh thep san cu tu U/V sang X/Y khong?\n(Vi du: 'Lop duoi U' -> 'Lop duoi X', 'Lop tren V' -> 'Lop tren Y')", "Xac nhan dong bo", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
			int num = 0;
			using (Transaction transaction = new Transaction(CCFWFUvhWn, "Dong bo Comments Thep San U/V -> X/Y"))
			{
				transaction.Start();
				foreach (KeyValuePair<string, List<ElementId>> item in IWpWdSq6Fc)
				{
					foreach (ElementId item2 in item.Value)
					{
						Element element = CCFWFUvhWn.GetElement(item2);
						if (element == null)
						{
							continue;
						}
						Parameter parameter = element.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter != null && !parameter.IsReadOnly)
						{
							string obj = parameter.AsString() ?? string.Empty;
							string text = SlabRebarVisibilityCommand.kTrUREFGkTw(obj);
							if (!string.Equals(obj, text, StringComparison.OrdinalIgnoreCase))
							{
								parameter.Set(text);
								num++;
							}
						}
					}
				}
				transaction.Commit();
			}
			MessageBox.Show($"Da dong bo thanh cong {num} thanh thep sang chuan X/Y.\nCua so se dong de ban co the mo lai voi du lieu moi.", Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void pwHWkB0Tqk(object sender, RoutedEventArgs e)
	{
		try
		{
			using (Transaction transaction = new Transaction(CCFWFUvhWn, "Toggle Slab Rebar Visibility"))
			{
				transaction.Start();
				foreach (SlabRebarLayerItem bOAWpBYqium in bOAWpBYqiA)
				{
					foreach (ElementId elementId in bOAWpBYqium.ElementIds)
					{
						Element element = CCFWFUvhWn.GetElement(elementId);
						if (element == null)
						{
							continue;
						}
						if (!bOAWpBYqium.IsVisible)
						{
							if (!element.IsHidden(f7FWYrUxp6) && element.CanBeHidden(f7FWYrUxp6))
							{
								f7FWYrUxp6.HideElements(new ElementId[1] { elementId });
							}
						}
						else if (element.IsHidden(f7FWYrUxp6))
						{
							f7FWYrUxp6.UnhideElements(new ElementId[1] { elementId });
						}
					}
				}
				transaction.Commit();
			}
			MessageBox.Show($"Da cap nhat hien thi cho {bOAWpBYqiA.Count} lop thep.", Strings.Common_Dialog_Result, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void z2nWAZZaGP(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool vtykSMh7DBJFAu8LVu0m()
	{
		return EW1boRh7Jo6Xx9AOEkAo == null;
	}
}
